// The device's own game saves, kept on the account too (2026-12-19, the user: "make sure that the data being collected in
// the game is also being transferred to firebase and that the game is updated with the data that is in the firebase
// database, because some achievements were added up even though I already saw that I got them like 5 hours ago").
// Most of the game lives on the account already (the profile, the house: users/{uid}/crib/house6). These didn't: the
// achievements' own counters and which achievements were already shown (Screens/Achievements: PlayerPrefs only, so a
// reinstall, RESET's device half or another phone counted them from nothing and showed them again), and the house's
// and the park's game records. They're kept in users/{uid}/crib/saves = { data: { <name>: "<the device's text>" }, t }
// (crib/: the player's own, client-written, firestore.rules; RESET EVERYTHING deletes it with the rest of crib).
// A pass (App/SaveSyncHost: at sign-in, then when something changed, at most every five minutes, and as the app goes to the
// background) reads that document, merges each item with the device's, writes back to the device what it lacked and
// to the account what it lacked:
//   Counters  "key=n;..." (the achievements' counters): each counter's larger number
//   Set       "a,b,c" (the achievements already shown): both lists
//   PairMax   "score|level" (a park quick game's bests): each part's larger number
//   Newest    a game's record (its own JSON): the one changed last. A device whose copy changed since the last pass
//             sends it; one whose copy didn't takes the account's, but only on the first pass of a launch (nothing's
//             open then that would write its old copy back over it).
// No UnityEngine here.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace SquishSquad.Backend
{
    public static class SaveSync
    {
        public enum How { Counters, Set, PairMax, Newest }

        public sealed class Item
        {
            /// <summary>Its name in the account's document; the device's key ("{uid}": the player's id).</summary>
            public string Name, Key;
            public How How;
            public string KeyFor(string uid) => Key.Replace("{uid}", uid ?? "");
        }

        static Item I(string name, string key, How how) => new Item { Name = name, Key = key, How = how };

        public static readonly Item[] Items =
        {
            I("achCounts", "ach.counts.v1", How.Counters),
            I("achSeen", "ach.seen.v2.{uid}", How.Set),
            I("sleepover", "sleepover.v1", How.Newest),
            I("yardgames", "yardgames.v1", How.Newest),
            I("bubblescrub", "bubblescrub.v1", How.Newest),
            I("dropbeat", "dropbeat.v1", How.Newest),
            I("airhockey", "airhockey.best", How.Newest),
            I("houseMovies", "squish.house.movies", How.Newest),
            I("park_hug", "parkgames.v1.hug", How.PairMax), I("park_hug_n", "parkgames.v1.hug.count", How.PairMax),
            I("park_guess", "parkgames.v1.guess", How.PairMax), I("park_guess_n", "parkgames.v1.guess.count", How.PairMax),
            I("park_seesaw", "parkgames.v1.seesaw", How.PairMax), I("park_seesaw_n", "parkgames.v1.seesaw.count", How.PairMax),
            I("park_lift", "parkgames.v1.lift", How.PairMax), I("park_lift_n", "parkgames.v1.lift.count", How.PairMax),
            I("park_squeeze", "parkgames.v1.squeeze", How.PairMax), I("park_squeeze_n", "parkgames.v1.squeeze.count", How.PairMax),
        };

        /// <summary>(2026-12-19) The device's keys of the items kept once per device, not per player (all but the moments
        /// shown): another player signing in on the device lets them go (App/SaveSyncHost), so their first pass brings
        /// their own from their account and sends nothing of the last player's.</summary>
        public static IEnumerable<string> SharedKeys => Items.Where(i => !i.Key.Contains("{uid}")).Select(i => i.Key);

        /// <summary>Whether the device's shared copies are another player's: `owner` the player they were last kept for
        /// (null or "": none yet: a device from before owners were kept, its first player's), `uid` the player signing in.</summary>
        public static bool OthersOnDevice(string owner, string uid) => !string.IsNullOrEmpty(owner) && owner != uid;

        /// <summary>What a pass does: the device's keys to write (key → text), the account's names to write (name →
        /// text), and each item's text both sides now agree on (name → text; kept on the device for the next pass).</summary>
        public sealed class Plan
        {
            public readonly Dictionary<string, string> ToDevice = new Dictionary<string, string>();
            public readonly Dictionary<string, string> ToAccount = new Dictionary<string, string>();
            public readonly Dictionary<string, string> Agreed = new Dictionary<string, string>();
        }

        /// <summary>A pass's plan. `local`: name → the device's text (null or "": none); `bases`: name → what was agreed
        /// last time (null: never); `remote`: the account document's `data` (null: none yet); `takeNewest`: the
        /// launch's first pass (a Newest item the device didn't change is taken from the account).</summary>
        public static Plan Make(string uid, IDictionary<string, string> local, IDictionary<string, string> bases, IDictionary<string, object> remote, bool takeNewest)
        {
            var plan = new Plan();
            foreach (var it in Items)
            {
                string l = Val(local, it.Name), b = Val(bases, it.Name);
                string r = remote != null && remote.TryGetValue(it.Name, out var rv) && rv is string rs && rs.Length > 0 ? rs : null;
                string m;
                if (it.How == How.Newest)
                {
                    bool changedHere = l != null && l != b;
                    if (changedHere) m = l;
                    else if (r != null && r != l && !takeNewest) continue;   // (the account's is newer: taken next launch)
                    else m = r ?? l;
                }
                else m = Merge(it.How, l, r);
                if (m == null) continue;
                if (!Same(it.How, m, l)) plan.ToDevice[it.KeyFor(uid)] = m;
                if (!Same(it.How, m, r)) plan.ToAccount[it.Name] = m;
                plan.Agreed[it.Name] = m;
            }
            return plan;
        }

        static string Val(IDictionary<string, string> d, string k) => d != null && d.TryGetValue(k, out var v) && !string.IsNullOrEmpty(v) ? v : null;

        /// <summary>The two texts merged (null: neither has any).</summary>
        public static string Merge(How how, string a, string b)
        {
            if (string.IsNullOrEmpty(a)) return string.IsNullOrEmpty(b) ? null : how == How.Newest ? b : Merge(how, b, b);
            if (string.IsNullOrEmpty(b)) b = a;
            switch (how)
            {
                case How.Counters:
                {
                    var m = Counters(a);
                    foreach (var kv in Counters(b)) if (!m.TryGetValue(kv.Key, out var v) || kv.Value > v) m[kv.Key] = kv.Value;
                    var sb = new StringBuilder();
                    foreach (var kv in m.OrderBy(x => x.Key, StringComparer.Ordinal))
                        sb.Append(kv.Key).Append('=').Append(kv.Value.ToString("R", CultureInfo.InvariantCulture)).Append(';');
                    return sb.ToString();
                }
                case How.Set:
                    return string.Join(",", List(a).Union(List(b)).Distinct().OrderBy(x => x, StringComparer.Ordinal));
                case How.PairMax:
                {
                    var (s1, l1) = Pair(a); var (s2, l2) = Pair(b);
                    return Math.Max(s1, s2).ToString("R", CultureInfo.InvariantCulture) + "|" + Math.Max(l1, l2).ToString("R", CultureInfo.InvariantCulture);
                }
                default: return a;
            }
        }

        /// <summary>Whether two texts hold the same (their order aside).</summary>
        public static bool Same(How how, string a, string b)
        {
            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return string.IsNullOrEmpty(a) && string.IsNullOrEmpty(b);
            switch (how)
            {
                case How.Counters:
                {
                    var x = Counters(a); var y = Counters(b);
                    return x.Count == y.Count && x.All(kv => y.TryGetValue(kv.Key, out var v) && v == kv.Value);
                }
                case How.Set: return new HashSet<string>(List(a)).SetEquals(List(b));
                case How.PairMax: return Pair(a) == Pair(b);
                default: return a == b;
            }
        }

        static Dictionary<string, double> Counters(string s)
        {
            var c = new Dictionary<string, double>();
            foreach (var part in (s ?? "").Split(';'))
            {
                int i = part.IndexOf('=');
                if (i > 0 && double.TryParse(part.Substring(i + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out var v)) c[part.Substring(0, i)] = v;
            }
            return c;
        }

        static IEnumerable<string> List(string s) => (s ?? "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

        static (double, double) Pair(string s)
        {
            var p = (s ?? "").Split('|');
            double.TryParse(p[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var a);
            double b = 0;
            if (p.Length > 1) double.TryParse(p[1], NumberStyles.Float, CultureInfo.InvariantCulture, out b);
            return (a, b);
        }
    }
}
