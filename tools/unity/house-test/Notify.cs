// `notify` (2026-12-08): the squad's needs as the phone's own reminders (House/NeedsPlan.cs, armed by
// App/LocalReminders.cs through Push.androidlib's Needs.java), off Unity: the plan for sample squads left at different
// hours (each need's first squishy, 2 h apart, 9:00-21:59, two a day counting those already shown), its words (the
// server's, functions/reminders.js NEEDS), what crosses into Java (ASCII only) and back, the squad taken from MY HOUSE's
// save hook, and the house left open in the background (HouseCreatures.Away).
//   dotnet run -c Release --project tools/unity/house-test -- notify
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using SquishSquad.Backend;
using SquishSquad.House;

static class NotifyCheck
{
    static int _bad;
    static void Check(bool ok, string what) { if (!ok) _bad++; Console.WriteLine((ok ? "  ok  " : "  BAD ") + what); }
    const double H = 3600e3, Tz = 240;   // Tbilisi, UTC+4 (as `needs`): 16:00Z is 8 pm there
    static double At(string iso) => (DateTime.Parse(iso, null, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal) - new DateTime(1970, 1, 1)).TotalMilliseconds;
    static string Local(double ms) => new DateTime(1970, 1, 1).AddMilliseconds(ms + Tz * 60000).ToString("ddd MM-dd HH:mm", CultureInfo.InvariantCulture);

    public static int Run()
    {
        _bad = 0;
        var nowWas = HouseNeeds.NowMs;
        HouseNeeds.Ungated = true;   // (the fixtures' houses, none locked: Needs.cs Gated checks the locks)
        try { Plans(); Words(); Wire(); FromTheHouse(); }
        finally { HouseNeeds.NowMs = nowWas; HouseNeeds.Ungated = false; HouseNeeds.SetLocked(""); }
        Console.WriteLine(_bad == 0 ? "notify: all ok" : $"notify: {_bad} failed");
        return _bad;
    }

    static NeedsPlan.Squad Squad(double at, params (string key, string name, double h, double c, double e)[] ms)
    {
        var s = new NeedsPlan.Squad { Uid = "u1", At = at };
        foreach (var m in ms) s.List.Add(new NeedsPlan.Member { Key = m.key, Name = m.name, H = m.h, C = m.c, E = m.e });
        return s;
    }

    static List<NeedsPlan.Alarm> Show(string what, NeedsPlan.Squad s, double now, long shownDay = 0, int shownN = 0)
    {
        var plan = new List<NeedsPlan.Alarm>();
        NeedsPlan.Plan(s, now, Tz, shownDay, shownN, plan);
        Console.WriteLine($"  -- {what} (left {Local(now)} there{(shownN > 0 ? $", {shownN} shown that day" : "")}):");
        foreach (var a in plan) Console.WriteLine($"       {Local(a.At)}  [{a.Tag}] {a.Title} / {a.Body}");
        if (plan.Count == 0) Console.WriteLine("       (nothing)");
        return plan;
    }

    static bool Is(List<NeedsPlan.Alarm> p, int i, string iso, string kind, string key) => i < p.Count && p[i].At == At(iso) && p[i].Kind == kind && p[i].Key == key && !p[i].Test;

    // ---- the rule ----
    static void Plans()
    {
        // left at 8 pm, everyone full: hungry 10 h on (6 am: at 9), sleepy 11.7 h (7:40: 2 h after, 11:00), smelly 15.6 h
        // (11:33, 2 h after 11:00 is 13:00, but that day has its two: 9 the morning after)
        double now = At("2026-12-08T16:00:00Z");
        var full = Squad(now, ("mittens", "Mittens", 100, 100, 100), ("pip", "Pip", 100, 100, 100));
        var p = Show("everyone full at 8 pm", full, now);
        Check(p.Count == 3 && Is(p, 0, "2026-12-09T05:00:00Z", "h", "mittens") && Is(p, 1, "2026-12-09T07:00:00Z", "e", "mittens") && Is(p, 2, "2026-12-10T05:00:00Z", "c", "mittens"),
            "full at 8 pm: hungry 9:00, sleepy 11:00 (2 h after), smelly 9:00 the day after (two a day)");

        // left at 2 pm: Mittens already hungry (an hour after leaving), Pip nearly smelly (15:07 -> 2 h after: 17:00),
        // Mittens sleepy at 22:20 (night: 9:00 the next morning)
        now = At("2026-12-08T10:00:00Z");
        var hungry = Squad(now, ("mittens", "Mittens", 20, 90, 80), ("pip", "Pip", 60, 35, 95));
        p = Show("Mittens hungry, Pip nearly smelly, at 2 pm", hungry, now);
        Check(p.Count == 3 && Is(p, 0, "2026-12-08T11:00:00Z", "h", "mittens") && Is(p, 1, "2026-12-08T13:00:00Z", "c", "pip") && Is(p, 2, "2026-12-09T05:00:00Z", "e", "mittens"),
            "already hungry: an hour after leaving (15:00); smelly 2 h after (17:00); sleepy at 22:20 moved to 9:00");
        Check(p[1].Title == "Pip needs a bath 🛁" && p[2].Title == "Mittens is so sleepy 😴", "each need names its own squishy");

        // the same, two already shown today: all from tomorrow, two a day
        long today = NeedsPlan.Day(now, Tz);
        p = Show("the same, two shown today already", hungry, now, today, 2);
        Check(p.Count == 3 && Is(p, 0, "2026-12-09T05:00:00Z", "h", "mittens") && Is(p, 1, "2026-12-09T07:00:00Z", "c", "pip") && Is(p, 2, "2026-12-10T05:00:00Z", "e", "mittens"),
            "two shown today: 9:00 and 11:00 tomorrow, the third the day after");
        p = Show("the same, one shown today", hungry, now, today, 1);
        Check(p.Count == 3 && Is(p, 0, "2026-12-08T11:00:00Z", "h", "mittens") && Is(p, 1, "2026-12-09T05:00:00Z", "c", "pip"), "one shown today: one more today, the next tomorrow at 9");
        p = Show("the same, two shown yesterday", hungry, now, today - 1, 2);
        Check(p.Count == 3 && Is(p, 0, "2026-12-08T11:00:00Z", "h", "mittens"), "yesterday's count doesn't hold today's back");

        // the squad as saved 6 hours ago (the house closed since): dropped at the away rates first. h 79 -> 37 now (1 h
        // to Low), c 100 -> 73, e 100 -> 64
        double saved = now - 6 * H;
        p = Show("saved 6 h before leaving (h 79 then)", Squad(saved, ("boba", "Boba", 79, 100, 100)), now);
        Check(p.Count == 3 && p[0].Kind == "h" && Math.Abs(p[0].At - (now + H)) < 1000, $"needs dropped since the save: hungry an hour on ({Local(p[0].At)})");

        // the lowest of the ones already low goes first (NextLow): two hungry, the hungrier named
        p = Show("two hungry", Squad(now, ("mittens", "Mittens", 25, 90, 90), ("jelli", "Jelli", 5, 90, 90)), now);
        Check(p.Count >= 1 && p[0].Key == "jelli" && p[0].Title == "Jelli is hungry! 🍎", "two already hungry: the hungrier one is named");

        // late evening: crossing at 21:30 stays, one at 22:00 goes to 9:00
        now = At("2026-12-08T15:00:00Z");   // 7 pm there
        p = Show("left at 7 pm, hungry at 21:30", Squad(now, ("pip", "Pip", 30 + 2.5 * 7, 100, 100)), now);
        Check(Is(p, 0, "2026-12-08T17:30:00Z", "h", "pip"), "21:30 there: as it is");
        p = Show("left at 7 pm, hungry at 22:00", Squad(now, ("pip", "Pip", 30 + 3 * 7, 100, 100)), now);
        Check(Is(p, 0, "2026-12-09T05:00:00Z", "h", "pip"), "22:00 there: 9:00 the next morning");

        // nobody: nothing
        p = Show("no squad seen", null, now);
        Check(p.Count == 0, "no squad: nothing armed");
        p = Show("an empty squad", Squad(now), now);
        Check(p.Count == 0, "an empty squad: nothing armed");

        // needsoon=N: one more, N s on, whatever the hour and the count
        var plan = new List<NeedsPlan.Alarm>(); NeedsPlan.Plan(hungry, now, Tz, 0, 0, plan);
        var soon = NeedsPlan.Soon(hungry, plan, now, 10);
        Check(soon.Test && soon.At == now + 10000 && soon.Title == plan[0].Title, $"needsoon=10: '{soon.Title}' 10 s on, marked test");
        soon = NeedsPlan.Soon(null, new List<NeedsPlan.Alarm>(), now, 5);
        Check(soon.Test && soon.Title == "Mittens is hungry! 🍎" && soon.At == now + 5000, "needsoon with no squad: Mittens hungry");
        soon = NeedsPlan.Soon(Squad(now, ("frybo", "Frybo", 100, 100, 100)), new List<NeedsPlan.Alarm>(), now, 5);
        Check(soon.Title == "Frybo is hungry! 🍎", "needsoon with nothing due: the squad's first one");

        Check(NeedsPlan.Day(At("2026-12-08T19:59:00Z"), Tz) + 1 == NeedsPlan.Day(At("2026-12-08T20:00:00Z"), Tz), "the phone's day turns at its midnight (20:00Z in Tbilisi)");
    }

    // ---- the words: functions/reminders.js NEEDS and needName ----
    static void Words()
    {
        Check(NeedsPlan.Title("h", "Mittens", "mittens") == "Mittens is hungry! 🍎" && NeedsPlan.Body("h") == "Come feed the squad in the kitchen." && NeedsPlan.Tag("h") == "hungry", "hungry: reminders.js's words and kind");
        Check(NeedsPlan.Title("c", "Mittens", "mittens") == "Mittens needs a bath 🛁" && NeedsPlan.Body("c") == "Pop into the bathroom for a scrub." && NeedsPlan.Tag("c") == "smelly", "smelly: the same");
        Check(NeedsPlan.Title("e", "Mittens", "mittens") == "Mittens is so sleepy 😴" && NeedsPlan.Body("e") == "Time for a sleepover in the bedroom?" && NeedsPlan.Tag("e") == "sleepy", "sleepy: the same");
        Check(NeedsPlan.Title("h", "", "bao") == "Bao is hungry! 🍎", "no name: its key, capitalised (as the server's test)");
        Check(NeedsPlan.Title("h", null, null) == "Your squishy is hungry! 🍎", "nothing: Your squishy");
        Check(NeedsPlan.Title("h", "A\nvery long name for a squishy indeed", "x") == "Avery long name for a sq is hungry! 🍎", "control characters out, 24 characters (as the server's test)");
    }

    // ---- what goes to Java and back ----
    static void Wire()
    {
        double now = At("2026-12-08T10:00:00Z");
        var s = Squad(now, ("mittens", "Señor\tSquish 🍓", 20, 90, 80), ("pip", "Pip\\Pop", 60, 35, 95));
        var plan = new List<NeedsPlan.Alarm>(); NeedsPlan.Plan(s, now, Tz, 0, 0, plan);
        plan.Add(NeedsPlan.Soon(s, plan, now, 10));
        var enc = NeedsPlan.Encode(plan);
        Check(enc.All(ch => ch == '\n' || ch == '\t' || (ch >= 0x20 && ch <= 0x7e)), "Encode: ASCII only (the emoji and the ñ escaped)");
        var lines = enc.TrimEnd('\n').Split('\n');
        Check(lines.Length == plan.Count && lines.All(l => l.Split('\t').Length == 5), $"Encode: a line per reminder, 5 fields ({lines.Length})");
        Check(lines[0].StartsWith(((long)plan[0].At).ToString(CultureInfo.InvariantCulture) + "\thungry\tSe\\u00f1or"), "Encode: at, tag, title escaped (" + lines[0].Substring(0, Math.Min(60, lines[0].Length)) + "...)");
        Check(lines[^1].EndsWith("\t1") && lines[0].EndsWith("\t0"), "Encode: needsoon's marked test");
        Console.WriteLine("  encoded (Needs.schedule's plan):");
        foreach (var l in lines) Console.WriteLine("       " + l);
        // (for a check of Needs.java's side: its unesc on these lines gives the titles back)
        var outDir = Path.Combine(Program.Repo, "tools/unity/house-test/out");
        Directory.CreateDirectory(outDir);
        File.WriteAllText(Path.Combine(outDir, "notify-plan.txt"), enc);
        File.WriteAllText(Path.Combine(outDir, "notify-titles.txt"), string.Join("\n", plan.Select(a => a.Title + "\t" + a.Body)) + "\n", new System.Text.UTF8Encoding(false));

        var text = NeedsPlan.Write(s);
        Check(text.All(ch => ch == '\n' || ch == '\t' || (ch >= 0x20 && ch <= 0x7e)), "Write: ASCII only");
        var back = NeedsPlan.Read(text);
        Check(back != null && back.Uid == "u1" && back.At == now && back.List.Count == 2 && back.List[0].Name == "Señor\tSquish 🍓" && back.List[1].Name == "Pip\\Pop"
              && back.List[0].H == 20 && back.List[1].C == 35 && back.List[1].E == 95, "Write / Read: the squad back as it was (names with a tab, an emoji, a backslash)");
        Check(NeedsPlan.Read(null) == null && NeedsPlan.Read("") == null && NeedsPlan.Read("2\tu\t1\n") == null, "Read: nothing, or another version's: null");
        NeedsPlan.ReadState("20430\t1\n" + text, out var day, out var shown, out var kept);
        Check(day == 20430 && shown == 1 && kept == text, "ReadState: the day, the count, the kept squad");
        NeedsPlan.ReadState("20430\t2", out day, out shown, out kept);
        Check(day == 20430 && shown == 2 && kept == null, "ReadState: without the squad");
    }

    // ---- from MY HOUSE: the save hook's squad, and the house left open in the background ----
    static void FromTheHouse()
    {
        const double T0 = 1.7e12;
        HouseNeeds.NowMs = () => T0;
        var d = Program.Data();
        var fx = (JObj)HouseJson.Parse(File.ReadAllText(Path.Combine(Program.Repo, "tools/unity/house/fixtures", "lv12.json")));
        // (three owned: the house's squad is only the player's own since 2026-12-19, HouseSave.OwnedOnly)
        var hs = new HouseSave(d); hs.Load(fx["house"] as string, (int)fx.Obj("profile").Num("level"), new List<int> { 0, 1, 2 }, "living");
        var sim = new HouseCreatures(hs, new HouseWalk(File.ReadAllText(Path.Combine(Program.Res, "walk.json"))));
        sim.Init(0, "living");
        var squad = new NeedsPlan.Squad();
        HouseCreatures.SquadSaved = cs => NeedsPlan.Capture(squad, cs, HouseNeeds.NowMs());
        try
        {
            sim.SyncSave();
            Check(squad.At == T0 && squad.List.Count == sim.Cs.Count && squad.List.Count > 0
                  && squad.List.Select(m => m.Key).SequenceEqual(sim.Cs.Select(c => c.Key))
                  && squad.List.Zip(sim.Cs, (m, c) => m.H == c.N["h"] && m.C == c.N["c"] && m.E == c.N["e"] && m.Name == c.Name).All(x => x),
                $"SyncSave hands the whole squad over: {string.Join(", ", squad.List.Select(m => $"{m.Name} h {m.H:0} c {m.C:0} e {m.E:0}"))}");
            var plan = Show("the fixture's squad, left at that moment", squad, T0);
            Check(plan.Count > 0 && plan.All(a => a.At >= T0), "a plan from the house's own squad");
            sim.Cs.RemoveAt(sim.Cs.Count - 1);
            sim.SyncSave();
            Check(squad.List.Count == sim.Cs.Count, "a smaller squad next time: the copy shrinks with it");
        }
        finally { HouseCreatures.SquadSaved = null; }

        // left in the background with the house open for 2 hours: its needs drop as a closed house's
        var c0 = sim.Cs[0];
        foreach (var k in HouseNeeds.Keys) c0.N[k] = 80;
        sim.Away(2 * H);
        Check(Math.Abs(c0.N["h"] - (80 - 14)) < 1e-9 && Math.Abs(c0.N["c"] - (80 - 9)) < 1e-9 && Math.Abs(c0.N["e"] - (80 - 12)) < 1e-9,
            $"Away(2 h): h 80 -> {c0.N["h"]:0.#}, c -> {c0.N["c"]:0.#}, e -> {c0.N["e"]:0.#} (the away rates)");
        sim.Away(0);
        Check(Math.Abs(c0.N["h"] - 66) < 1e-9, "Away(0): nothing");

        // push.need marked local: the server leaves it to the phone
        var f = PushFields.Need("h", "pip", "Pip", T0, Tz, true);
        Check(f["push.need.local"] is bool b && b, "push.need.local written true when the phone reminds itself");
        Check(PushFields.Need("h", "pip", "Pip", T0, Tz)["push.need.local"] is bool b2 && !b2, "  and false otherwise");
    }
}
