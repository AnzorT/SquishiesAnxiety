// The squad's needs as the phone's own reminders (2026-12-08, the user: "implement the notifications thing regarding
// characters that need to eat, sleep or have a bath"): when the app goes to the background App/LocalReminders.cs arms
// them on the phone itself (Push.androidlib Needs.java: Android alarms, so they come with no internet and with the app
// closed), and takes them all back when the app comes to the front again. The rule, in plain C# (tools/unity/house-test
// `notify` prints plans for sample squads and checks them):
//   - the squad as MY HOUSE last saved it (HouseCreatures.SyncSave -> Capture: each one's key, name, h / c / e and the
//     moment), dropped at the away rates to now (HouseNeeds.After), as the house's next Load will drop them;
//   - for each need (hungry h, smelly c, sleepy e) the first squishy to fall under HouseNeeds.Low: HouseNeeds.NextLow,
//     push.need's rule (App/Reminders.cs) one need at a time; one already low is reminded PushFields.NeedLaterMs (an
//     hour) after the app is left, as push.need's is;
//   - in the order they fall due, at least GapMs (2 h) apart, moved into 9:00-21:59 there (PushFields.WakingAt, as
//     push.need), at most MaxADay (2) a day counting those already shown today (one more waits for 9 the next morning);
//   - the words are functions/reminders.js NEEDS': "Mittens is hungry! 🍎" / "Come feed the squad in the kitchen.",
//     "Mittens needs a bath 🛁", "Mittens is so sleepy 😴"; the name as its needName makes it.
// So at most three are armed at a time, and none shows while the game is open (they're cancelled when it comes back).
// No UnityEngine here.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SquishSquad.Backend;

namespace SquishSquad.House
{
    public static class NeedsPlan
    {
        /// <summary>At most this many a day (the phone's day), counting the ones already shown (reminders.js MAX_A_DAY).</summary>
        public const int MaxADay = 2;
        /// <summary>Two reminders at least this far apart (a hungry one and a sleepy one due together: 9:00 and 11:00).</summary>
        public const double GapMs = 2 * 3600e3;
        const double DayMs = 864e5;

        /// <summary>One of the squad as saved: its key, name and the three needs reminded of.</summary>
        public sealed class Member { public string Key, Name; public double H, C, E; }

        /// <summary>The squad's needs at a moment (At, ms since 1970), and whose house it is (Uid: "" offline): another
        /// account's squad is never reminded of.</summary>
        public sealed class Squad
        {
            public string Uid = "";
            public double At;
            /// <summary>The needs locked when it was saved (HouseNeeds.Locked, 2026-12-16): never reminded of.</summary>
            public string Locked = "";
            public readonly List<Member> List = new List<Member>();
        }

        /// <summary>One reminder: when (ms since 1970, UTC), which need, whose. Test: PerfLab needsoon's (no window, no
        /// daily count).</summary>
        public struct Alarm
        {
            public double At;
            public string Kind, Key, Name;
            public bool Test;
            public string Tag => NeedsPlan.Tag(Kind);
            public string Title => NeedsPlan.Title(Kind, Name, Key);
            public string Body => NeedsPlan.Body(Kind);
        }

        // ---- the squad, as MY HOUSE saves it ----
        /// <summary>The house's squad (HouseCreatures.Cs) copied into `into` at `nowMs` (its members reused).</summary>
        public static void Capture(Squad into, IList<HouseCreature> cs, double nowMs)
        {
            into.At = nowMs; into.Locked = HouseNeeds.Locked;
            int n = 0;
            foreach (var c in cs)
            {
                if (c?.N == null || string.IsNullOrEmpty(c.Key)) continue;
                if (n == into.List.Count) into.List.Add(new Member());
                var m = into.List[n++];
                m.Key = c.Key; m.Name = c.Name;
                m.H = Need(c.N, "h"); m.C = Need(c.N, "c"); m.E = Need(c.N, "e");
            }
            if (n < into.List.Count) into.List.RemoveRange(n, into.List.Count - n);
        }
        static double Need(IDictionary<string, double> n, string k) => n.TryGetValue(k, out var v) && !double.IsNaN(v) ? v : HouseNeeds.Start;

        // ---- the plan ----
        /// <summary>The reminders for a squad left at `nowMs`, in the order they go out, into `into` (cleared first).
        /// tzMinutes: the phone's UTC offset (PushFields.TzOffsetMinutes); shownDay / shownN: the phone's day (Day) of the
        /// last reminders shown and how many that day (Needs.java counts them as it shows them).</summary>
        public static void Plan(Squad squad, double nowMs, double tzMinutes, long shownDay, int shownN, List<Alarm> into)
        {
            into.Clear();
            if (squad == null || squad.List.Count == 0) return;
            // the needs as they are now: dropped at the away rates since the house's save (as its next Load does)
            // (2026-12-22: slower for a house of more than HouseNeeds.FullPace)
            double pace = HouseNeeds.Pace(squad.List.Count), away = HouseNeeds.AwayMs(squad.At, nowMs) * pace;
            var list = new List<KeyValuePair<string, IDictionary<string, double>>>(squad.List.Count);
            foreach (var m in squad.List)
                list.Add(new KeyValuePair<string, IDictionary<string, double>>(m.Key, new Dictionary<string, double>
                {
                    ["h"] = HouseNeeds.After(m.H, "h", away), ["c"] = HouseNeeds.After(m.C, "c", away), ["e"] = HouseNeeds.After(m.E, "e", away),
                }));
            // each need's first squishy (push.need's rule, that need alone)
            foreach (var k in HouseNeeds.Shown)
            {
                if ((squad.Locked ?? "").IndexOf(k, StringComparison.Ordinal) >= 0) continue;   // (its game not open yet)
                var n = HouseNeeds.NextLow(list, nowMs, k, pace);
                if (!n.Any) continue;
                var a = new Alarm { At = n.Now ? nowMs + PushFields.NeedLaterMs : n.At, Kind = n.Kind, Key = n.Key, Name = NameOf(squad, n.Key) };
                // (in the order they fall due; a tie keeps hunger, clean, sleep)
                int i = into.Count;
                while (i > 0 && into[i - 1].At > a.At) i--;
                into.Insert(i, a);
            }
            // placed: GapMs after the one before, in the waking hours, MaxADay a day
            var count = new Dictionary<long, int>();
            if (shownN > 0) count[shownDay] = shownN;
            double prev = double.NaN;
            for (int i = 0; i < into.Count; i++)
            {
                var a = into[i];
                double t = double.IsNaN(prev) ? a.At : Math.Max(a.At, prev + GapMs);
                long day = 0;
                for (int guard = 0; guard < 8; guard++)
                {
                    t = Math.Floor(PushFields.WakingAt(t, tzMinutes));
                    day = Day(t, tzMinutes);
                    if (!count.TryGetValue(day, out var c) || c < MaxADay) break;
                    t = (day + 1) * DayMs - tzMinutes * 60000;   // that day's full: the next (WakingAt: its 9:00)
                }
                count[day] = (count.TryGetValue(day, out var was) ? was : 0) + 1;
                a.At = t; into[i] = a; prev = t;
            }
        }

        /// <summary>PerfLab needsoon=N: one more reminder N s after `nowMs` (the plan's first need's words, else the first
        /// squishy's hunger, else Mittens'), so one can be seen on the phone at once.</summary>
        public static Alarm Soon(Squad squad, List<Alarm> plan, double nowMs, double seconds)
        {
            var a = plan != null && plan.Count > 0 ? plan[0] : new Alarm { Kind = "h", Key = "mittens", Name = "Mittens" };
            if ((plan == null || plan.Count == 0) && squad != null && squad.List.Count > 0) { a.Key = squad.List[0].Key; a.Name = squad.List[0].Name; }
            a.At = Math.Floor(nowMs + seconds * 1000); a.Test = true;
            return a;
        }

        /// <summary>The phone's day of a moment: days since 1970 at that UTC offset (Needs.java's the same way).</summary>
        public static long Day(double ms, double tzMinutes) => (long)Math.Floor((ms + tzMinutes * 60000) / DayMs);

        static string NameOf(Squad s, string key) { foreach (var m in s.List) if (m.Key == key) return m.Name; return null; }

        // ---- the words (functions/reminders.js NEEDS, needName) ----
        /// <summary>The notification's tag: the server's message kind for it (a new one of a kind replaces the one shown).</summary>
        public static string Tag(string kind) => kind == "h" ? "hungry" : kind == "c" ? "smelly" : kind == "e" ? "sleepy" : "need";
        public static string Title(string kind, string name, string key)
        {
            string n = DisplayName(name, key);
            return kind == "h" ? n + " is hungry! 🍎" : kind == "c" ? n + " needs a bath 🛁" : kind == "e" ? n + " is so sleepy 😴" : n;
        }
        public static string Body(string kind) =>
            kind == "h" ? "Come feed the squad in the kitchen." : kind == "c" ? "Pop into the bathroom for a scrub." : kind == "e" ? "Time for a sleepover in the bedroom?" : "";

        /// <summary>reminders.js needName: the name (else the key), no control characters, trimmed, at most 24 characters,
        /// its first letter capital; "Your squishy" when there's nothing.</summary>
        public static string DisplayName(string name, string key)
        {
            string raw = !string.IsNullOrEmpty(name) && name.Trim().Length > 0 ? name : key ?? "";
            var sb = new StringBuilder(raw.Length);
            foreach (var ch in raw) if (ch >= 0x20) sb.Append(ch);
            string s = sb.ToString().Trim();
            if (s.Length > 24) s = s.Substring(0, 24);
            return s.Length == 0 ? "Your squishy" : char.ToUpperInvariant(s[0]) + s.Substring(1);
        }

        // ---- to the phone and back (Needs.java) ----
        /// <summary>The plan as Needs.schedule takes it: a line each, "at \t tag \t title \t body \t test(0/1)", in ASCII
        /// (Esc).</summary>
        public static string Encode(List<Alarm> plan)
        {
            var sb = new StringBuilder();
            foreach (var a in plan)
                sb.Append(((long)a.At).ToString(CultureInfo.InvariantCulture)).Append('\t').Append(Esc(a.Tag)).Append('\t').Append(Esc(a.Title))
                  .Append('\t').Append(Esc(a.Body)).Append('\t').Append(a.Test ? '1' : '0').Append('\n');
            return sb.ToString();
        }

        /// <summary>The squad as the phone keeps it between runs (Needs.java's preferences): "1 \t uid \t at \t locked" (the
        /// locked needs' letters: 2026-12-16; an older text has none), then a line
        /// each "key \t name \t h \t c \t e".</summary>
        public static string Write(Squad s)
        {
            var sb = new StringBuilder("1\t").Append(Esc(s.Uid)).Append('\t').Append(Num(s.At)).Append('\t').Append(Esc(s.Locked ?? "")).Append('\n');
            foreach (var m in s.List)
                sb.Append(Esc(m.Key)).Append('\t').Append(Esc(m.Name)).Append('\t').Append(Num(m.H)).Append('\t').Append(Num(m.C)).Append('\t').Append(Num(m.E)).Append('\n');
            return sb.ToString();
        }

        /// <summary>Write's text read back (null: none, or not one this version wrote).</summary>
        public static Squad Read(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;
            var lines = text.Split('\n');
            var head = lines[0].Split('\t');
            if (head.Length < 3 || head[0] != "1" || !TryNum(head[2], out var at)) return null;
            var s = new Squad { Uid = Unesc(head[1]), At = at, Locked = head.Length > 3 ? Unesc(head[3]) : "" };
            for (int i = 1; i < lines.Length; i++)
            {
                var f = lines[i].Split('\t');
                if (f.Length < 5 || f[0].Length == 0) continue;
                if (!TryNum(f[2], out var h) || !TryNum(f[3], out var c) || !TryNum(f[4], out var e)) continue;
                s.List.Add(new Member { Key = Unesc(f[0]), Name = f[1].Length > 0 ? Unesc(f[1]) : null, H = h, C = c, E = e });
            }
            return s;
        }

        /// <summary>Needs.state's answer: "day \t shown" on the first line (what's been shown on the phone's last day of
        /// showing any), the kept squad (Write) after it, when asked for.</summary>
        public static void ReadState(string text, out long day, out int shown, out string squad)
        {
            day = 0; shown = 0; squad = null;
            if (string.IsNullOrEmpty(text)) return;
            int nl = text.IndexOf('\n');
            var head = (nl < 0 ? text : text.Substring(0, nl)).Split('\t');
            if (head.Length >= 2 && long.TryParse(head[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var d) && int.TryParse(head[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var n)) { day = d; shown = n; }
            if (nl >= 0 && nl + 1 < text.Length) squad = text.Substring(nl + 1);
        }

        /// <summary>For the log and the test: "hungry 'Mittens is hungry! 🍎' Tue 09:00, ..." in the phone's time.</summary>
        public static string Describe(List<Alarm> plan, double tzMinutes)
        {
            if (plan.Count == 0) return "nothing to remind of";
            var sb = new StringBuilder();
            foreach (var a in plan)
            {
                if (sb.Length > 0) sb.Append(", ");
                var local = new DateTime(1970, 1, 1).AddMilliseconds(a.At + tzMinutes * 60000);
                sb.Append(a.Tag).Append(" '").Append(a.Title).Append("' ").Append(local.ToString("ddd yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture));
                if (a.Test) sb.Append(" (needsoon)");
            }
            return sb.ToString();
        }

        // (only ASCII crosses into Java and back: the emoji, a name's other letters, tabs and line ends (they part the
        //  fields) and backslashes as \uXXXX, Needs.java's unesc. A character outside the BMP through JNI's "modified
        //  UTF-8" has crashed Unity apps before)
        static string Esc(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            bool plain = true;
            foreach (var ch in s) if (ch < 0x20 || ch > 0x7e || ch == '\\') { plain = false; break; }
            if (plain) return s;
            var sb = new StringBuilder(s.Length + 16);
            foreach (var ch in s)
                if (ch < 0x20 || ch > 0x7e || ch == '\\') sb.Append("\\u").Append(((int)ch).ToString("x4", CultureInfo.InvariantCulture));
                else sb.Append(ch);
            return sb.ToString();
        }
        static string Unesc(string s)
        {
            if (string.IsNullOrEmpty(s) || s.IndexOf('\\') < 0) return s;
            var sb = new StringBuilder(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '\\' && i + 5 < s.Length && s[i + 1] == 'u'
                    && int.TryParse(s.Substring(i + 2, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var code)) { sb.Append((char)code); i += 5; continue; }
                sb.Append(s[i]);
            }
            return sb.ToString();
        }
        static string Num(double v) => v.ToString("R", CultureInfo.InvariantCulture);
        static bool TryNum(string s, out double v) => double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v) && !double.IsNaN(v);
    }
}
