// The daily challenges' events from anywhere in the app (2026-12-15, the user: hook up the Crib's challenges and the
// bonus video): Squish Time's squishes and coins, the house's baths, meals, naps, dances, TV and play (House/
// HouseActions OnCare, the house's feeding, sleepover and yard games), and a bonus video watched to the end
// (Ui/AdHook.Earned). Each one moves today's progress as src/progression.js bumpDaily and is written as App.js noteDaily
// does (src/firebase/firestore.js bumpDaily: a Crib event also adds to cribCare, the Crib's achievements; squishes earn
// XP). A challenge it finishes shows the "Challenge Complete!" pop-up over whatever screen is up (DailyPopup); the last
// of the day's asks the menu to open Daily Challenges (DailyNotice.ClaimAsked).
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SquishSquad.Backend;
using SquishSquad.Games.Squish;
using SquishSquad.Menu;
using SquishSquad.Screens;
using UnityEngine;

namespace SquishSquad.App
{
    public static class DailyProgress
    {
        /// <summary>Challenges just finished: their titles, how many of the day's are done with them, of how many.</summary>
        public sealed class Done { public List<string> Titles; public int Count, Total; public bool All => Count >= Total; }

        /// <summary>Raised (on the main thread) when an event finishes one or more of today's challenges.</summary>
        public static event Action<Done> Completed;

        /// <summary>A bonus video watched to the end counts for "Watch 1 bonus video" (App.js handleAdWatched: only a
        /// real video, so not with Remove Ads; the games skip the video then and never call AdHook.Show).</summary>
        public static void Install() => Ui.AdHook.Earned = () => Note("ad");

        /// <summary>`n` more of event `ev` today, for the signed-in player (nothing offline). The bump, or null.</summary>
        public static SquishRules.Bump Note(string ev, double n = 1)
        {
            var p = CharactersPageLink.Get();
            return p == null ? null : Note(p.Fb, p.Uid, p.Profile, ev, n);
        }

        /// <summary>`n` more of event `ev` today for this player: the profile feed's copy if it has one (it holds this
        /// client's own writes at once, so bumps close together build on each other), else `profile`.
        /// `later`: saved with the others a little after (Squish Time's, one a squish: UserData.Later).</summary>
        public static SquishRules.Bump Note(FirebaseClient fb, string uid, IDictionary<string, object> profile, string ev, double n = 1, bool later = false)
        {
            if (fb == null || string.IsNullOrEmpty(uid) || string.IsNullOrEmpty(ev) || !(n > 0)) return null;
            var feed = fb.Data.Feed;
            var cur = feed != null && feed.Uid == uid && feed.Current != null ? feed.Current : profile;
            if (cur == null) return null;
            string date = SquishRules.TodayKey(DateTime.Now);
            var bump = SquishRules.BumpDaily(cur, ev, n, date);
            var update = new Dictionary<string, object> { ["daily"] = bump.Daily };
            if (bump.CribCare) update["cribCare"] = FieldValue.Increment(n);
            if (bump.Xp > 0) foreach (var kv in fb.Data.XpFields(cur, bump.Xp, SquishRules.LevelAfter(cur, bump.Xp))) update[kv.Key] = kv.Value;
            if (later) fb.Data.Later(uid, update);
            else Fire(fb.Data.UpdateProfile(uid, update), "bumpDaily " + ev);
            if (bump.Completed.Count > 0)
            {
                // (how many are done now: the rows with this bump in them)
                var next = new Dictionary<string, object>(cur) { ["daily"] = bump.Daily };
                var rows = SquishRules.DailyRows(next, date);
                int done = 0;
                foreach (var r in rows) if (r.Claimable || r.Claimed) done++;
                var d = new Done { Titles = bump.Completed, Count = done, Total = rows.Count };
                if (d.All) DailyNotice.ClaimAsked = true;   // (the menu opens Daily Challenges the next time it's up)
                Completed?.Invoke(d);
            }
            return bump;
        }

        static void Fire(Task t, string what) =>
            t?.ContinueWith(x => Debug.LogWarning($"[DailyProgress] {what} failed: {x.Exception?.GetBaseException().Message}"), TaskContinuationOptions.OnlyOnFaulted);
    }
}
