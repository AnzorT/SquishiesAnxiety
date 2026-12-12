// The achievements' own counters (2026-12-11): what the game does that no save keeps (a bath given in the house, a meal
// in the feeding game, a shell picked up, a room visited, a thing bought from the Catalog...), counted on the device,
// plus the device's other records the achievements read (Shh! Sleepover's sleepover.v1, the yard games' yardgames.v1,
// Bubble Scrub's bubblescrub.v1).
// Plain C#: the Unity side (AchievementUnlockHost) gives it its storage (PlayerPrefs "ach.counts.v1") and saves it at
// most once a second; the games and the house call it through their own callbacks (HouseCreatures.Did,
// FeedView.Ate, SleepFlowView.Finished, BathFlowView.Bathed), so their plain-C# files and tests don't depend on it.
//   Achieve.Add("feed.meals");  Achieve.Max("house.buys", 12);  Achieve.Flag("house.visit.beach");
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace SquishSquad.Screens
{
    public static class Achieve
    {
        /// <summary>The counters' text as stored (null: none yet), and where to store it. Set by the host.</summary>
        public static Func<string> Load;
        public static Action<string> Store;
        /// <summary>The device's game records the achievements read (null: none).</summary>
        public static Func<string> SleepRecord, YardRecord, BathRecord;

        /// <summary>A counter moved or a record changed: the host looks for newly done achievements.</summary>
        public static event Action Changed;

        static Dictionary<string, double> _c;
        static bool _dirty;

        static Dictionary<string, double> C
        {
            get
            {
                if (_c != null) return _c;
                // (kept only once there's storage to read: counted before that, it would have overwritten what's stored)
                var c = new Dictionary<string, double>();
                if (Load != null) _c = c;
                var s = Load?.Invoke();
                if (!string.IsNullOrEmpty(s))
                    foreach (var part in s.Split(';'))
                    {
                        int i = part.IndexOf('=');
                        if (i > 0 && double.TryParse(part.Substring(i + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out var v)) c[part.Substring(0, i)] = v;
                    }
                return c;
            }
        }

        public static double Get(string key) => C.TryGetValue(key, out var v) ? v : 0;
        public static IReadOnlyDictionary<string, double> Counters => C;

        public static void Add(string key, double n = 1) { if (n == 0) return; C[key] = Get(key) + n; Touch(); }
        public static void Max(string key, double v) { if (v <= Get(key)) return; C[key] = v; Touch(); }
        public static void Flag(string key) => Max(key, 1);
        /// <summary>A record the achievements read changed (Sleepover's, the yard games'): look again.</summary>
        public static void Poke() => Changed?.Invoke();

        static void Touch() { _dirty = true; Changed?.Invoke(); }

        /// <summary>Writes the counters if they changed (the host: at most once a second, and when the app pauses).</summary>
        public static void Flush()
        {
            if (!_dirty) return;
            _dirty = false;
            var sb = new StringBuilder();
            foreach (var kv in C) sb.Append(kv.Key).Append('=').Append(kv.Value.ToString("R", CultureInfo.InvariantCulture)).Append(';');
            Store?.Invoke(sb.ToString());
        }

        /// <summary>Forgets what was loaded (tests; a new account on the device).</summary>
        public static void Reset() { _c = null; _dirty = false; }

        // ---- the house's events (HouseCreatures.Did) ---------------------------------------------------------------------
        /// <summary>Something done in MY HOUSE: "act.&lt;mode&gt;" (a friend used a piece: bath, nap, cook...), "visit.&lt;room&gt;",
        /// "buy.&lt;room&gt;.&lt;tier&gt;", "reno", "vac", "tv", "movie", "kick", "shell", "fish", "surf", "water", "dj", "game".</summary>
        public static void House(string what)
        {
            if (string.IsNullOrEmpty(what)) return;
            if (what.StartsWith("act.", StringComparison.Ordinal))
            {
                var mode = what.Substring(4);
                var group = ActGroup(mode);
                if (group != null) Add("house." + group);
                return;
            }
            if (what.StartsWith("visit.", StringComparison.Ordinal)) { Flag("house." + what); return; }
            if (what.StartsWith("buy.", StringComparison.Ordinal))
            {
                // buy.<room>.<tier>
                var p = what.Split('.');
                Add("house.buys");
                if (p.Length > 1 && RoomKey(p[1]) is string rk) Flag("house.bought." + rk);
                if (p.Length > 2 && p[2] == "5") Flag("house.bought.legend");
                return;
            }
            Add("house." + what);
        }

        /// <summary>A Catalog row's room (LIV, KIT…) or a room's key as the house names it (AchievementList.HouseRooms).</summary>
        public static string RoomKey(string room)
        {
            switch ((room ?? "").ToUpperInvariant())
            {
                case "LIV": case "LIVING": return "living";
                case "KIT": case "KITCHEN": return "kitchen";
                case "BTH": case "BATHROOM": return "bathroom";
                case "BED": case "BEDROOM": return "bedroom";
                case "YRD": case "BACKYARD": case "YARD": return "backyard";
                case "CLB": case "DANCE": case "CLUB": return "dance";
                case "MOV": case "MOVIE": return "movie";
                case "BCH": case "BEACH": return "beach";
                default: return null;
            }
        }

        /// <summary>Which counted activity a use mode is (null: not one that's counted).</summary>
        public static string ActGroup(string mode)
        {
            switch (mode)
            {
                case "bath": case "shower": case "wash": case "brush": case "sauna": case "tub": return "bath";
                case "nap": return "nap";
                case "cook": case "grill": return "cook";
                case "dance": case "perform": return "dance";
                case "water": return "water";
                default: return null;
            }
        }

        // ---- what the achievements read --------------------------------------------------------------------------------
        /// <summary>Everything on the device the list reads: the counters and the records, parsed.</summary>
        public static AchLocal Local() => AchLocal.From(Counters, SleepRecord?.Invoke(), YardRecord?.Invoke(), BathRecord?.Invoke());
    }

    /// <summary>The device's side of the achievements: the counters, Sleepover's stars and best Blitz, the yard games'
    /// bests and plays.</summary>
    public sealed class AchLocal
    {
        public IReadOnlyDictionary<string, double> Counters = new Dictionary<string, double>();
        /// <summary>Shh! Sleepover: the best stars on Easy, Medium and Hard (0..3 each); Blitz's best score and the furthest
        /// night a run reached (1-based: 11 is past all ten).</summary>
        public readonly int[] SleepStars = new int[3];
        public int SleepBest, SleepNight;
        /// <summary>Bubble Scrub: baths given, and how many squishies have had one.</summary>
        public int Baths, BathSquad;
        public readonly Dictionary<string, int> YardBest = new Dictionary<string, int>(), YardPlays = new Dictionary<string, int>();

        public double N(string key) => Counters != null && Counters.TryGetValue(key, out var v) ? v : 0;

        static int Int(string v) => int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) ? Math.Max(0, n) : 0;
        static IEnumerable<(string k, string v)> Parts(string s)
        {
            if (string.IsNullOrEmpty(s)) yield break;
            foreach (var part in s.Split(';')) { int i = part.IndexOf('='); if (i > 0) yield return (part.Substring(0, i), part.Substring(i + 1)); }
        }

        public static AchLocal From(IReadOnlyDictionary<string, double> counters, string sleep, string yard, string bath = null)
        {
            var l = new AchLocal { Counters = counters ?? new Dictionary<string, double>() };
            // sleepover.v1: "r=<easy,medium,hard stars>;d=;b=<Blitz best>;n=<furthest night>;p=<squad>" (SleepFlowView.Record)
            foreach (var (k, v) in Parts(sleep))
            {
                if (k == "r") { var a = v.Split(','); for (int j = 0; j < a.Length && j < 3; j++) l.SleepStars[j] = Math.Min(3, Int(a[j])); }
                else if (k == "b") l.SleepBest = Int(v);
                else if (k == "n") l.SleepNight = Int(v);
            }
            // bubblescrub.v1: "n=<baths>;s=<tips seen>;w=<squishy>:<ms>,..." (BathFlowView's record)
            foreach (var (k, v) in Parts(bath))
            {
                if (k == "n") l.Baths = Int(v);
                else if (k == "w") foreach (var e in v.Split(',')) if (e.IndexOf(':') > 0) l.BathSquad++;
            }
            // yardgames.v1: { best: { id: n }, plays: { id: n }, player } (Games/Yard/YardSave)
            if (!string.IsNullOrEmpty(yard)) { ReadMap(yard, "best", l.YardBest); ReadMap(yard, "plays", l.YardPlays); }
            return l;
        }

        static readonly Regex Pair = new Regex("\"([^\"]+)\"\\s*:\\s*(-?[\\d.]+)");
        static void ReadMap(string json, string key, Dictionary<string, int> into)
        {
            int k = json.IndexOf("\"" + key + "\"", StringComparison.Ordinal);
            if (k < 0) return;
            int a = json.IndexOf('{', k), b = a < 0 ? -1 : json.IndexOf('}', a);
            if (a < 0 || b < 0) return;
            foreach (Match m in Pair.Matches(json.Substring(a + 1, b - a - 1)))
                if (double.TryParse(m.Groups[2].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var v)) into[m.Groups[1].Value] = (int)v;
        }
    }
}
