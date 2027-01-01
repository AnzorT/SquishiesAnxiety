// Squish Time's coins, sent once a visit is over (2027-01-02, the user): the squishEnd Cloud Function checks them against
// the time played and the video multipliers used (functions/squishPay.js) and adds them to the profile; coins that can't
// be are refused, and the player told only that something went wrong (CoinsRefused).
//
//   var v = data.BeginVisit(uid);  v.Tick(ms);  v.Boost(4);  v.Coins += 5;  data.EndVisit(v);
//
// A visit is kept in a file (VisitsDir) while it's played (KeepVisit, every few seconds, off the main thread) and until the
// server has answered: the app killed, or no network, and it goes the next time (SendVisits: at sign-in, and every
// RetryMs while one waits). The server pays a visit's id once, so one whose answer got lost is sent again safely.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace SquishSquad.Backend
{
    public sealed class SquishVisit
    {
        /// <summary>A longer visit is sent in parts this long (the server takes 35 minutes at most).</summary>
        public const double PartMs = 30 * 60 * 1000;

        public string Uid, Id = Firestore.NewId();
        public double Coins, Ms;
        internal readonly List<(int x, double ms)> Boosts = new List<(int, double)>();
        internal double KeptCoins;

        /// <summary>A frame played, with the multiplier running (1: none). A frame that took longer than a second (the app
        /// was away) counts as one second: nothing is earned in it.</summary>
        public void Tick(double ms, int boost)
        {
            ms = Math.Max(0, Math.Min(1000, ms));
            Ms += ms;
            if (boost <= 1) return;
            int n = Boosts.Count - 1;
            if (n < 0 || Boosts[n].x != boost) Boost(boost);
            n = Boosts.Count - 1;
            Boosts[n] = (boost, Boosts[n].ms + ms);
        }

        /// <summary>A video's multiplier begins (the same one again is another one).</summary>
        public void Boost(int x) => Boosts.Add((x, 0));

        internal Dictionary<string, object> ToMap() => new Dictionary<string, object>
        {
            ["id"] = Id, ["coins"] = Math.Floor(Coins), ["ms"] = Math.Ceiling(Ms),
            ["boosts"] = Boosts.Where(b => b.ms > 0).Select(b => (object)new Dictionary<string, object> { ["x"] = (double)b.x, ["ms"] = Math.Floor(b.ms) }).ToList(),
        };
    }

    public sealed partial class UserData
    {
        /// <summary>Where the visits wait (null: in memory only).</summary>
        public string VisitsDir;
        /// <summary>The server didn't take a visit's coins (on any thread).</summary>
        public Action CoinsRefused;
        public int RetryMs = 60000;

        readonly object visitsGate = new object();
        readonly List<Dictionary<string, object>> visits = new List<Dictionary<string, object>>();   // (over, not answered yet)
        string visitsUid;
        bool visitsRetry;
        Task visitsSending = Task.CompletedTask;

        public SquishVisit BeginVisit(string uid) { OpenVisits(uid); return new SquishVisit { Uid = uid }; }

        /// <summary>The visit being played, as it is now, into the file (if it has earned since).</summary>
        public void KeepVisit(SquishVisit v)
        {
            if (v == null || VisitsDir == null || v.Coins == v.KeptCoins) return;
            v.KeptCoins = v.Coins;
            var m = v.ToMap();
            Task.Run(() => { lock (visitsGate) if (visitsUid == v.Uid && visits.All(x => (string)x["id"] != v.Id)) WriteVisits(m); });
        }

        /// <summary>The visit is over: its coins shown on the profile at once, and sent.</summary>
        public Task EndVisit(SquishVisit v)
        {
            if (v == null || string.IsNullOrEmpty(v.Uid)) return Task.CompletedTask;
            // (he took back more than this part earned)
            if (v.Coins < 0) { AddCoinsLater(v.Uid, Math.Ceiling(v.Coins)); v.Coins = 0; }
            OpenVisits(v.Uid);
            if (Math.Floor(v.Coins) <= 0)
            {
                if (v.KeptCoins != 0) lock (visitsGate) WriteVisits(null);   // (kept with coins he has taken back since)
                return Task.CompletedTask;
            }
            lock (visitsGate) { visits.Add(v.ToMap()); WriteVisits(null); }
            var sent = SendVisits(v.Uid);
            double n = Math.Floor(v.Coins);
            // (shown till the answer is in; then the profile is read)
            if (feed != null && feed.Uid == v.Uid) _ = feed.Track(new Dictionary<string, object> { { "coins", Inc(n) }, { "totalEarned", Inc(n) } }, sent);
            return sent;
        }

        /// <summary>The visits waiting for this player (their file read the first time), one after the other. Never
        /// fails.</summary>
        public Task SendVisits(string uid)
        {
            OpenVisits(uid);
            lock (visitsGate)
            {
                if (visits.Count == 0) return visitsSending;
                var before = visitsSending;
                return visitsSending = Task.Run(() => SendThem(before, uid));
            }
        }

        async Task SendThem(Task before, string uid)
        {
            await before.ConfigureAwait(false);
            while (true)
            {
                Dictionary<string, object> v;
                lock (visitsGate)
                {
                    if (visitsUid != uid || visits.Count == 0) return;
                    v = visits[0];
                }
                try
                {
                    var r = await functions.CallMap(SquishEnd, v).ConfigureAwait(false);
                    if (r != null && r.TryGetValue("error", out var e) && e != null)
                    {
                        Log?.Invoke("squishEnd: not taken");
                        CoinsRefused?.Invoke();
                    }
                }
                catch (FunctionsException e) when (e.Status == 400)
                {
                    Log?.Invoke("squishEnd: " + e.Message);   // (it will never take this one: let go)
                }
                catch (Exception e)
                {
                    // (no network, the server busy or not there yet: kept, and tried again)
                    Log?.Invoke("squishEnd failed: " + e.Message);
                    lock (visitsGate) { if (visitsRetry) return; visitsRetry = true; }
                    _ = Again(uid);
                    return;
                }
                lock (visitsGate)
                {
                    if (visitsUid != uid) return;
                    visits.Remove(v);
                    WriteVisits(null);
                }
            }
        }

        async Task Again(string uid)
        {
            await Task.Delay(RetryMs).ConfigureAwait(false);
            int had;
            lock (visitsGate) { visitsRetry = false; if (visitsUid != uid) return; had = visits.Count; }
            await SendVisits(uid).ConfigureAwait(false);
            int left;
            lock (visitsGate) left = visitsUid == uid ? visits.Count : had;
            if (left < had && feed != null && feed.Uid == uid) await feed.Refresh().ConfigureAwait(false);
        }

        internal const string SquishEnd = "squishEnd";

        // what's done before a Cloud Function call: the coins just won in Squish Time are in, and what waits is saved
        internal async Task BeforeCall(string name)
        {
            if (name == SquishEnd) return;
            Task s;
            lock (visitsGate) s = visitsSending;
            await s.ConfigureAwait(false);
            await SendLater().ConfigureAwait(false);
        }

        // --- the file: { visits: [...] }, the one being played last ------------------------------------------------------

        string VisitsFile(string uid) => Path.Combine(VisitsDir, "squish-" + uid + ".json");

        void OpenVisits(string uid)
        {
            lock (visitsGate)
            {
                if (visitsUid == uid) return;
                visitsUid = uid;
                visits.Clear();
                if (VisitsDir == null) return;
                try
                {
                    var f = VisitsFile(uid);
                    if (!File.Exists(f)) f += ".new";   // (stopped between the two steps of WriteVisits)
                    if (File.Exists(f) && Json.Get(Json.TryParse(File.ReadAllText(f)), "visits") is List<object> l)
                        visits.AddRange(l.OfType<Dictionary<string, object>>().Where(v => v.TryGetValue("id", out var id) && id is string));
                }
                catch (Exception e) { Log?.Invoke("squish visits: " + e.Message); }
            }
        }

        // (`playing`: the visit not over yet, kept behind the others)
        void WriteVisits(Dictionary<string, object> playing)
        {
            if (VisitsDir == null) return;
            try
            {
                var f = VisitsFile(visitsUid);
                var all = new List<object>(visits);
                if (playing != null) all.Add(playing);
                if (all.Count == 0) { File.Delete(f); return; }
                // (whole or not at all: written beside it, then put in its place)
                File.WriteAllText(f + ".new", Json.Write(new Dictionary<string, object> { { "visits", all } }));
                File.Delete(f);
                File.Move(f + ".new", f);
            }
            catch (Exception e) { Log?.Invoke("squish visits: " + e.Message); }
        }
    }
}
