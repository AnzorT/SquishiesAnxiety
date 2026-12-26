// The squad's needs in real time (2026-12-01, the user: "the characters, you need to take care of them"): h (hunger),
// c (clean) and e (energy / sleep), 0..100, per creature, in the house save's `needs` (HouseSave). While the
// house is open they drop at the page's own rates (HouseCreatures DECAY, per second); while it's closed they drop at
// the slower AWAY rates here, per hour, for the time since the house was last saved (its "nt", ms since 1970: written by
// HouseSave.ToJsonKeepingUnknown, read at HouseSave.Load; an old save without it isn't decayed). Under Low a creature
// shows it in the crib (HouseCreatures.NeedTick: the stinky loop, a hungry drool, a yawn) and the phone is reminded
// when the first one gets there (NextLow → App/Reminders.cs → push.need → functions/reminders.js; since 2026-12-08 by
// the phone itself, with no internet: NextLow per need → House/NeedsPlan.cs → App/LocalReminders.cs). The games raise
// them (Raise / HouseCreatures.RaiseNeed): the kitchen's feeding game h, the bath's game c, the bedroom's sleepover e;
// the play games lower two (2026-12-11, the user: "make so that the game playing reduce even more the eat and sleep
// meter"): a round of a yard game or a Dance Club game leaves each squishy who played it PlayH hungrier and PlayE
// sleepier. Only the games raise them (2026-12-12, the user: "the only way to increase the status of their food, sleep
// and bath is only by playing their specific minigames"): the house's pieces and the beach play their moves and raise
// nothing (HouseCreatures.HouseRaise).
// Plain C# (tools/unity/house-test `needs` checks it).
using System;
using System.Collections.Generic;

namespace SquishSquad.House
{
    public static class HouseNeeds
    {
        /// <summary>Under this a creature shows the need (the crib's animations, its "Hungry..." line, the reminder).</summary>
        public const double Low = 30, Max = 100;
        /// <summary>A creature with nothing saved yet (not one of the house's squad): where its needs start.</summary>
        public const double Start = 70;
        /// <summary>How much each need drops an hour while the house is closed.</summary>
        public const double AwayH = 7, AwayC = 4.5, AwayE = 6;
        /// <summary>What a finished round of a play game (the yard's, the Dance Club's) takes from each squishy who played it:
        /// food and sleep (on top of the time's own drop).</summary>
        public const double PlayH = 10, PlayE = 8;
        /// <summary>At most this much time away is counted (3 days): a long absence doesn't empty everything.</summary>
        public const double CapMs = 3 * 24 * 3600e3;
        /// <summary>Less than this since the last save counts as no time away (a save read back at once is the same).</summary>
        public const double MinAwayMs = 60e3;
        /// <summary>The save's key for when its needs were last brought up to date (ms since 1970, UTC).</summary>
        public const string TimeKey = "nt";

        /// <summary>The three needs in the save's order.</summary>
        public static readonly string[] Keys = { "h", "c", "e" };
        /// <summary>The ones the crib shows and the phone is reminded of: hungry, smelly, sleepy (all three).</summary>
        public static readonly string[] Shown = Keys;

        // ---- which needs are open (2026-12-16, TUTORIAL_PLAN "Need bars": a need shows, drops and is reminded of only once
        // the game that fills it is open: Food with Feed the Squad (a fridge), Bath with Bubble Scrub (a tub), Sleep with
        // Shh! Sleepover (a bed). Until then it stays full, off the card, and no reminder, the phone's or the server's
        // (that one is only ever sent the next low need the app worked out: NextLow), is made for it.) ----
        static string _locked = "";
        /// <summary>The needs locked now, as letters ("" none; "hce" a new house's before its fridge, tub and bed).</summary>
        public static string Locked => _locked;
        public static bool Open(string need) => _locked.IndexOf(need, StringComparison.Ordinal) < 0;
        /// <summary>This need stays full: locked, or Developer mode's Full needs is on (DevTools, 2026-12-26).</summary>
        public static bool Full(string need) => DevTools.FullNeeds || !Open(need);
        /// <summary>Sets them from the house (its load, a fridge / tub / bed bought or given).</summary>
        public static void Gate(HouseSave s)
        {
            if (Ungated) { _locked = ""; return; }
            if (s?.D == null) return;
            _locked = (HouseFood.FeedOpen(s) ? "" : "h") + (HouseBath.Open(s) ? "" : "c") + (HouseBedroom.SleepoverOpen(s) ? "" : "e");
        }
        /// <summary>A test of the needs' own rules on any house: none locked.</summary>
        public static bool Ungated;
        /// <summary>Sets them as letters (a test; the phone's kept squad: NeedsPlan.Read).</summary>
        public static void SetLocked(string locked) => _locked = locked ?? "";

        /// <summary>(2026-12-24, the user) The more live in the house, the slower each one's needs drop, open or away: up to
        /// FullPace of them as before, more share the same total, so 30 are about as much care as 4.</summary>
        public const int FullPace = 4;
        public static double Pace(int living) => living <= FullPace ? 1 : FullPace / (double)living;

        // ---- too worn out to play (2026-12-24, the user: locked while its needs are under a mark or one of them is empty) ----
        /// <summary>The open needs' average under this: it can't play. One of them under Empty (it shows as 0): neither.</summary>
        public const double PlayMin = 30, Empty = 1;
        /// <summary>Why a creature can't play the yard games: its lowest open need ("h", "c", "e"), or null when it can.</summary>
        public static string CantPlay(Func<string, double> need)
        {
            double sum = 0, least = double.MaxValue; string low = null; int n = 0;
            foreach (var k in Keys) { if (!Open(k)) continue; double v = Clamp(need(k)); n++; sum += v; if (v < least) { least = v; low = k; } }
            return n > 0 && (least < Empty || sum / n < PlayMin) ? low : null;
        }
        /// <summary>What a locked game's tap says: why, and the game that helps.</summary>
        public static string PlayText(string name, string kind) => name + " is too " + Word(kind) + " to play. " +
            (kind == "h" ? "Feed them in the Kitchen!" : kind == "e" ? "Let them sleep in the Bedroom!" : "Wash them in the Bathroom!");

        /// <summary>The device clock, ms since 1970 UTC (a test sets its own).</summary>
        public static Func<double> NowMs = () => Math.Floor((DateTime.UtcNow - Epoch).TotalMilliseconds);
        static readonly DateTime Epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        /// <summary>How much `need` drops an hour while away (0 for an unknown one).</summary>
        public static double PerHour(string need) => need == "h" ? AwayH : need == "c" ? AwayC : need == "e" ? AwayE : 0;

        public static double Clamp(double v) => double.IsNaN(v) ? Start : Math.Max(0, Math.Min(Max, v));

        /// <summary>The time away counted between two moments (0 when there was no save time, or it's in the future).</summary>
        public static double AwayMs(double fromMs, double nowMs)
        {
            if (!(fromMs > 0) || nowMs - fromMs < MinAwayMs) return 0;
            return Math.Min(CapMs, nowMs - fromMs);
        }

        /// <summary>A value after `ms` away.</summary>
        public static double After(double v, string need, double ms) => Math.Max(0, v - PerHour(need) * ms / 3600e3);

        /// <summary>The save's needs (creature key → { h, c, e }) after the time away since `fromMs` (the save's "nt").
        /// Returns the time counted (ms). Nothing changes for a save without a time.</summary>
        public static double ApplyAway(JObj needs, double fromMs, double nowMs, double pace = 1)
        {
            double ms = AwayMs(fromMs, nowMs);
            if (needs == null || ms <= 0) return 0;
            foreach (var key in needs.Keys)
            {
                if (!(needs[key] is JObj n)) continue;
                foreach (var k in Keys) if (Full(k)) n[k] = Max; else if (n[k] is double v && !double.IsNaN(v)) n[k] = After(v, k, ms * pace);
            }
            return ms;
        }

        /// <summary>A need raised (or lowered, a negative amount) and kept in 0..100. Returns the new value.</summary>
        public static double Raise(IDictionary<string, double> n, string need, double amount)
        {
            double v = n.TryGetValue(need, out var was) ? was : Start;
            return n[need] = Clamp(v + amount);
        }

        /// <summary>The next need to fall under Low: when (ms since 1970, UTC; `nowMs` if one is already low), whose and
        /// which. None: Any is false (no creatures).</summary>
        public struct Next
        {
            public bool Any;
            public double At;
            public string Kind, Key;
            /// <summary>Already low now (its At is now).</summary>
            public bool Now;
        }

        /// <summary>When the next of h, c or e falls under Low at the away rates, from values as they are at `nowMs`.
        /// One already under Low is 'now' (the lowest of those first). Ties: hunger, then clean, then sleep.
        /// `only` (2026-12-08, House/NeedsPlan.cs: the phone's own reminders, one per need): that need alone.</summary>
        public static Next NextLow(IEnumerable<KeyValuePair<string, IDictionary<string, double>>> squad, double nowMs, string only = null, double pace = 1)
        {
            var best = new Next { At = double.MaxValue };
            double lowest = double.MaxValue;
            foreach (var kv in squad)
            {
                if (kv.Value == null) continue;
                foreach (var k in Shown)
                {
                    if (only != null && k != only || Full(k)) continue;
                    double v = kv.Value.TryGetValue(k, out var x) && !double.IsNaN(x) ? x : Start;
                    if (v < Low)
                    {
                        if (!best.Now || v < lowest) { best = new Next { Any = true, Now = true, At = nowMs, Kind = k, Key = kv.Key }; lowest = v; }
                        continue;
                    }
                    if (best.Now) continue;
                    double at = nowMs + (v - Low) / (PerHour(k) * pace) * 3600e3;
                    if (at < best.At) best = new Next { Any = true, At = at, Kind = k, Key = kv.Key };
                }
            }
            if (!best.Any) best.At = 0;
            return best;
        }

        /// <summary>What a need low says in the crib (HouseCreatures.NEEDLOW's) and the reminder's words for it.</summary>
        public static string Word(string kind) => kind == "h" ? "hungry" : kind == "c" ? "smelly" : kind == "e" ? "sleepy" : "";
    }
}
