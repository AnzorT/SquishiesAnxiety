// The profile's saves that wait (2027-01-01, the user: Firestore bills every write, and Squish Time made about three a
// squish): Later(uid, fields) keeps them on the phone, added up into one, and shows them on the profile at once. They go
// out as one write LaterMs after the first, or sooner with SendLater:
//   leaving Squish Time (whose coins go their own way: UserDataSquish.cs), the app going to the background (App/AppFlow), with any other write to the profile (in it, or
//   before it, so the order is kept) and before any Cloud Function call (FirebaseFunctions.Before: the server sees the coins the player does).
// No network: they're kept and sent with the next ones. (A write whose answer was lost may then land twice: a few coins.)
// The app killed without going to the background first: at most LaterMs of squishing is lost.
//
// And the coins' daily count: `earn` = { at, n }, n coins added since `at`, moved by every write that adds coins.
// firestore.rules checks it (countedCoins): at most dayCoins a day. Which of its two forms a write needs, the same day's or
// a new day's, is guessed from the last one seen and the other tried if the rules refuse it, so a phone's clock doesn't
// matter. Past the day's limit the write goes without its coins: a level's stars and XP are never lost to it.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SquishSquad.Backend
{
    public sealed partial class UserData
    {
        /// <summary>How long a save waits for others to go with it.</summary>
        public int LaterMs = LaterMsUsual;
        public const int LaterMsUsual = 60000;

        readonly object laterGate = new object();
        // (more than one only when two changes can't be added into one write: sent in order)
        readonly List<Dictionary<string, object>> later = new List<Dictionary<string, object>>();
        string laterUid;
        int laterRound;
        Task sending = Task.CompletedTask;
        TaskCompletionSource<Written> hold;   // (open while anything waits: the feed doesn't show an older copy over it)

        public void Later(string uid, IDictionary<string, object> fields)
        {
            if (string.IsNullOrEmpty(uid) || fields == null || fields.Count == 0) return;
            KeepLaterOf(uid);
            bool first;
            lock (laterGate)
            {
                laterUid = uid;
                first = later.Count == 0;
                if (first || !Add(later[later.Count - 1], fields)) later.Add(new Dictionary<string, object>(fields));
                if (hold == null && feed != null && feed.Uid == uid)
                {
                    hold = new TaskCompletionSource<Written>(TaskCreationOptions.RunContinuationsAsynchronously);
                    _ = feed.Track(null, hold.Task);
                }
            }
            if (feed != null && feed.Uid == uid) feed.Show(fields);
            // (the app going to the background: it may not get another minute)
            if (feed != null && feed.Paused) _ = SendLater();
            else if (first) _ = SendAfter();
        }

        async Task SendAfter()
        {
            int round;
            lock (laterGate) round = laterRound;
            await Task.Delay(LaterMs).ConfigureAwait(false);
            lock (laterGate) if (round != laterRound) return;   // (sent sooner)
            await SendLater().ConfigureAwait(false);
        }

        /// <summary>What's waiting goes out now. Done when it's landed (or kept for the next time); never fails.</summary>
        public Task SendLater()
        {
            lock (laterGate)
            {
                if (later.Count == 0) return sending;
                var list = later.ToArray();
                string uid = laterUid;
                var before = sending;
                later.Clear();
                laterRound++;
                // (off the main thread: the write is put together there too)
                return sending = Task.Run(() => Send(before, uid, list));
            }
        }

        async Task Send(Task before, string uid, Dictionary<string, object>[] list)
        {
            await before.ConfigureAwait(false);
            int i = 0;
            bool again = false;
            Written made = null;
            for (; i < list.Length && !again; i++)
                try { made = await Commit(uid, list[i]).ConfigureAwait(false); }
                catch (FirestoreException e) when (NoNetwork(e)) { again = true; i--; }
                catch (Exception e) { made = null; Log?.Invoke("the waiting saves failed: " + e.Message); }
            lock (laterGate)
            {
                if (again) PutBack(uid, list, i);
                else if (later.Count == 0) LetGo(made);
            }
        }

        static bool NoNetwork(FirestoreException e) => e.Status == 0 || e.Code == "unavailable";

        // what couldn't be sent waits again, in front of what came meanwhile
        void PutBack(string uid, Dictionary<string, object>[] list, int from)
        {
            lock (laterGate)
            {
                if (laterUid != null && laterUid != uid) return;
                var newer = later.ToArray();
                later.Clear();
                for (; from < list.Length; from++) later.Add(list[from]);
                foreach (var m in newer) if (!Add(later[later.Count - 1], m)) later.Add(m);
                laterUid = uid;
                laterRound++;
                _ = SendAfter();
            }
        }

        /// <summary>Another account, or none (signed out): what waited for the last one is dropped.</summary>
        public void KeepLaterOf(string uid)
        {
            lock (laterGate)
            {
                if (laterUid == null || laterUid == uid) return;
                laterUid = null;
                later.Clear();
                laterRound++;
                LetGo();
            }
        }

        // (`made`: the last write's answer, for the feed; null: it reads the document)
        void LetGo(Written made = null)
        {
            lock (laterGate) { hold?.TrySetResult(made); hold = null; }
        }

        // `more` added into `to`, the same as one written after the other; false (`to` as it was): they don't add up.
        static bool Add(Dictionary<string, object> to, IDictionary<string, object> more)
        {
            foreach (var kv in more)
            {
                if (to.TryGetValue(kv.Key, out var old) && kv.Value is FieldValue f && !AddsUp(old, f)) return false;
                foreach (var k in to.Keys)
                    if (k.StartsWith(kv.Key + ".", StringComparison.Ordinal) || kv.Key.StartsWith(k + ".", StringComparison.Ordinal)) return false;
            }
            foreach (var kv in more)
                to[kv.Key] = kv.Value is FieldValue f && to.TryGetValue(kv.Key, out var old) ? Sum(old, f) : kv.Value;
            return true;
        }

        static bool AddsUp(object old, FieldValue f) => f.Kind == FieldValue.Op.ArrayUnion ? old is FieldValue a && a.Kind == f.Kind :
            (f.Kind == FieldValue.Op.Increment || f.Kind == FieldValue.Op.Maximum) && (old is double || old is FieldValue o && o.Kind == f.Kind);

        static object Sum(object old, FieldValue f)
        {
            bool inc = f.Kind == FieldValue.Op.Increment;
            if (old is double d) return inc ? d + f.Amount : Math.Max(d, f.Amount);
            if (f.Kind == FieldValue.Op.ArrayUnion)
            {
                var all = new List<object>(((FieldValue)old).Elements);
                all.AddRange(f.Elements);
                return FieldValue.ArrayUnion(all.ToArray());
            }
            double a = ((FieldValue)old).Amount;
            return inc ? FieldValue.Increment(a + f.Amount) : FieldValue.Maximum(Math.Max(a, f.Amount));
        }

        // --- every write to the profile -----------------------------------------------------------------------------

        // What waits goes in the same write when the two add up to one, else first: the order the player made them in.
        async Task<Written> Write(string uid, IDictionary<string, object> fields)
        {
            Dictionary<string, object> both = null, waited = null;
            TaskCompletionSource<bool> done = null;
            Task before = null;
            lock (laterGate)
                if (later.Count == 1 && laterUid == uid && Add(both = new Dictionary<string, object>(later[0]), fields))
                {
                    waited = later[0];
                    later.Clear();
                    laterRound++;
                    before = sending;
                    done = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                    sending = done.Task;
                }
            if (waited == null)
            {
                await SendLater().ConfigureAwait(false);
                return await Commit(uid, fields).ConfigureAwait(false);
            }
            Written made = null;
            try
            {
                await before.ConfigureAwait(false);
                return made = await Commit(uid, both).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                PutBack(uid, new[] { waited }, 0);   // (kept; `fields` is the caller's to say sorry for)
                if (!(e is FirestoreException f) || NoNetwork(f)) throw;
            }
            finally
            {
                lock (laterGate) if (later.Count == 0) LetGo(made);
                done.TrySetResult(true);
            }
            // refused together: each on its own
            await SendLater().ConfigureAwait(false);
            return await Commit(uid, fields).ConfigureAwait(false);
        }

        string dayUid;
        DateTime dayAt;   // (the last day's count this phone began)

        async Task<Written> Commit(string uid, IDictionary<string, object> fields)
        {
            double gain = fields.TryGetValue("coins", out var c) && c is FieldValue f && f.Kind == FieldValue.Op.Increment ? f.Amount : 0;
            if (!(gain > 0)) return await fs.Update(UserPath(uid), fields).ConfigureAwait(false);
            bool fresh = DateTime.UtcNow - CountedFrom(uid) >= TimeSpan.FromHours(24);
            for (int i = 0; i < 2; i++, fresh = !fresh)
                try
                {
                    var all = new Dictionary<string, object>(fields);
                    if (fresh) all["earn"] = new Dictionary<string, object> { { "at", FieldValue.ServerTimestamp }, { "n", gain } };
                    else all["earn.n"] = Inc(gain);
                    var made = await fs.Update(UserPath(uid), all).ConfigureAwait(false);
                    if (fresh) { dayUid = uid; dayAt = DateTime.UtcNow; }
                    return made;
                }
                catch (FirestoreException e) when (e.Code == "permission-denied") { }
            Log?.Invoke("over the day's coins: " + gain + " not added");
            var rest = new Dictionary<string, object>(fields);
            rest.Remove("coins");
            rest.Remove("totalEarned");
            if (rest.Count > 0) await fs.Update(UserPath(uid), rest).ConfigureAwait(false);
            return null;   // (the feed reads what's there: the coins shown weren't added)
        }

        // when the count in use began (long ago: none yet)
        DateTime CountedFrom(string uid)
        {
            var at = dayUid == uid ? dayAt : DateTime.MinValue;
            var p = feed != null && feed.Uid == uid ? feed.Current : null;
            if (p != null && p.TryGetValue("earn", out var e) && e is IDictionary<string, object> m && m.TryGetValue("at", out var v) && v is DateTime t)
            {
                t = t.ToUniversalTime();
                if (t > at) at = t;
            }
            return at;
        }
    }
}
