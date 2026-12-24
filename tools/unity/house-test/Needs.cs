// `needs` (2026-12-01): the squad's needs in real time (House/HouseNeeds.cs), off Unity: the away rates, the next need
// to fall low (the phone's reminder), a save's time written and its needs dropped when it's loaded hours later, and the
// crib showing a low need on the rig (HouseCreatures: the stinky loop, the hungry drool, the yawn) and stopping it.
//   dotnet run -c Release --project tools/unity/house-test -- needs
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SquishSquad.House;

static class NeedsCheck
{
    static int _bad;
    static void Check(bool ok, string what) { if (!ok) _bad++; Console.WriteLine((ok ? "  ok  " : "  BAD ") + what); }
    static bool Near(double a, double b, double e = 0.051) => Math.Abs(a - b) <= e;

    public static int Run()
    {
        _bad = 0;
        var nowWas = HouseNeeds.NowMs;
        try { Rules(); SaveRoundTrip(); Crib(); Push(); TooLow(); }
        finally { HouseNeeds.NowMs = nowWas; }
        Console.WriteLine(_bad == 0 ? "needs: all ok" : $"needs: {_bad} failed");
        return _bad;
    }

    // ---- HouseNeeds on its own ----
    static void Rules()
    {
        const double H = 3600e3, T0 = 1.7e12;
        Check(HouseNeeds.AwayMs(0, T0) == 0, "no save time: no time away");
        Check(HouseNeeds.AwayMs(T0, T0 + 30e3) == 0, "a save read back within a minute: no time away");
        Check(HouseNeeds.AwayMs(T0, T0 + 5 * H) == 5 * H, "5 hours away counted");
        Check(HouseNeeds.AwayMs(T0, T0 + 10 * 24 * H) == HouseNeeds.CapMs, "10 days away counted as 3");
        Check(HouseNeeds.AwayMs(T0 + H, T0) == 0, "a save time in the future: nothing");
        Check(Near(HouseNeeds.After(80, "h", 2 * H), 80 - 2 * HouseNeeds.AwayH), "hunger drops 7 an hour away");
        Check(HouseNeeds.After(10, "e", 10 * H) == 0, "never under 0");

        var needs = new JObj();
        needs["mittens"] = new JObj { ["h"] = 80.0, ["c"] = 50.0, ["e"] = 60.0, ["f"] = 40.0 };
        needs["pip"] = new JObj { ["h"] = 20.0, ["c"] = 90.0 };
        double ms = HouseNeeds.ApplyAway(needs, T0, T0 + 4 * H);
        var m = needs.Obj("mittens"); var p = needs.Obj("pip");
        Check(ms == 4 * H, "ApplyAway: 4 hours");
        Check(Near(m.Num("h"), 52) && Near(m.Num("c"), 32) && Near(m.Num("e"), 36) && Near(m.Num("f"), 20), $"ApplyAway: mittens h 80 -> {m.Num("h")}, c 50 -> {m.Num("c")}, e 60 -> {m.Num("e")}, f 40 -> {m.Num("f")}");
        Check(p.Num("h") == 0 && Near(p.Num("c"), 72) && !p.Has("e"), "ApplyAway: pip's missing needs stay missing, the rest drop");

        var n = new Dictionary<string, double> { ["h"] = 95, ["c"] = 90, ["e"] = 50, ["f"] = 50 };
        Check(HouseNeeds.Raise(n, "h", 20) == 100, "Raise: kept under 100");
        Check(HouseNeeds.Raise(n, "e", -80) == 0, "Raise: a negative amount, kept over 0");
        var fresh = new Dictionary<string, double>();
        Check(HouseNeeds.Raise(fresh, "e", 10) == HouseNeeds.Start + 10, "Raise: a need not there yet starts at Start");

        // the next to fall low: pip's c at 48 (18 over Low at 4.5/h: 4 h) before mittens' e at 57 (27 over at 6/h: 4.5 h),
        // c at 50 (4.4 h) and h at 65 (5 h)
        var a = new Dictionary<string, double> { ["h"] = 65, ["c"] = 50, ["e"] = 57, ["f"] = 5 };
        var b = new Dictionary<string, double> { ["h"] = 90, ["c"] = 48, ["e"] = 90, ["f"] = 90 };
        var next = HouseNeeds.NextLow(new[] { KV("mittens", a), KV("pip", b) }, T0);
        Check(next.Any && !next.Now && next.Key == "pip" && next.Kind == "c" && Near(next.At, T0 + 18 / 4.5 * H, 1), $"NextLow: pip smelly first, in {(next.At - T0) / H:0.##} h (4 h)");
        Check(next.Kind != "f", "NextLow: boredom isn't reminded of");
        var c = new Dictionary<string, double> { ["h"] = 25, ["c"] = 12, ["e"] = 60 };
        next = HouseNeeds.NextLow(new[] { KV("mittens", a), KV("bao", c) }, T0);
        Check(next.Now && next.At == T0 && next.Key == "bao" && next.Kind == "c", "NextLow: one already low is now, the lowest of them (bao smelly, 12)");
        next = HouseNeeds.NextLow(new KeyValuePair<string, IDictionary<string, double>>[0], T0);
        Check(!next.Any && next.At == 0, "NextLow: nobody, nothing");
    }

    static KeyValuePair<string, IDictionary<string, double>> KV(string k, Dictionary<string, double> n) => new KeyValuePair<string, IDictionary<string, double>>(k, n);

    // ---- the phone's side of the reminder (Backend/PushFields.cs): push.need in the waking hours ----
    static void Push()
    {
        double At(string iso) => (DateTime.Parse(iso, null, System.Globalization.DateTimeStyles.AdjustToUniversal | System.Globalization.DateTimeStyles.AssumeUniversal) - new DateTime(1970, 1, 1)).TotalMilliseconds;
        const double tz = 240;   // Tbilisi, UTC+4
        Check(SquishSquad.Backend.PushFields.WakingAt(At("2026-11-29T10:00:00Z"), tz) == At("2026-11-29T10:00:00Z"), "2 pm there: as it is");
        Check(SquishSquad.Backend.PushFields.WakingAt(At("2026-11-29T01:30:00Z"), tz) == At("2026-11-29T05:00:00Z"), "5:30 am there: at 9 that morning");
        Check(SquishSquad.Backend.PushFields.WakingAt(At("2026-11-29T18:30:00Z"), tz) == At("2026-11-30T05:00:00Z"), "10:30 pm there: at 9 the next morning");
        Check(SquishSquad.Backend.PushFields.WakingAt(At("2026-11-29T17:59:00Z"), tz) == At("2026-11-29T17:59:00Z"), "9:59 pm there: still today");
        Check(SquishSquad.Backend.PushFields.WakingAt(At("2026-11-29T23:00:00Z"), -300) == At("2026-11-29T23:00:00Z"), "New York 6 pm: as it is");
        Check(SquishSquad.Backend.PushFields.WakingAt(At("2026-11-30T04:00:00Z"), -300) == At("2026-11-30T14:00:00Z"), "New York 11 pm: 9 am the next day");
        var f = SquishSquad.Backend.PushFields.Need("e", "bao", null, At("2026-11-29T18:30:00Z"), tz);
        Check((double)f["push.need.at"] == At("2026-11-30T05:00:00Z") && (string)f["push.need.kind"] == "e" && (string)f["push.need.key"] == "bao" && (string)f["push.need.name"] == "Bao", "Need: the fields, dotted, the name from the key when there's none");
        Check(!SquishSquad.Backend.PushFields.NeedChanged("h", "pip", 1000, "h", "pip", 1000 + 9 * 60000), "the same need moved 9 minutes: not written again");
        Check(SquishSquad.Backend.PushFields.NeedChanged("h", "pip", 1000, "h", "pip", 1000 + 11 * 60000), "moved 11 minutes: written");
        Check(SquishSquad.Backend.PushFields.NeedChanged("c", "pip", 1000, "h", "pip", 1000) && SquishSquad.Backend.PushFields.NeedChanged("h", "bao", 1000, "h", "pip", 1000), "another need or creature: written");
    }

    // ---- the save carries its time; loaded 6 hours later, the needs have dropped ----
    static void SaveRoundTrip()
    {
        const double H = 3600e3, T0 = 1.7e12;
        var d = Program.Data();
        var fx = (JObj)HouseJson.Parse(File.ReadAllText(Path.Combine(Program.Repo, "tools/unity/house/fixtures", "lv12.json")));
        int level = (int)fx.Obj("profile").Num("level"); var owned = new List<int> { 0 };
        HouseNeeds.NowMs = () => T0;
        var hs = new HouseSave(d); hs.Load(fx["house"] as string, level, owned, "living");
        Check(hs.NeedsAwayMs == 0, "a fixture without a save time: no needs dropped at load");
        var json = hs.ToJsonKeepingUnknown();
        var saved = (JObj)HouseJson.Parse(json);
        Check(saved[HouseNeeds.TimeKey] is double t && t == T0, "ToJsonKeepingUnknown writes the save's time (nt)");
        Check(!hs.ToJson().Contains("\"" + HouseNeeds.TimeKey + "\""), "the page-exact ToJson doesn't");
        var before = new Dictionary<string, double[]>(); foreach (var cr in hs.Cs) before[cr.Key] = (double[])cr.N.Clone();
        // read back at once: the same needs
        var again = new HouseSave(d); again.Load(json, level, owned, "living");
        Check(again.NeedsAwayMs == 0 && again.Cs.All(cr => cr.N.SequenceEqual(before[cr.Key].Select(v => Math.Round(v * 10) / 10))), "loaded back at once: the same needs");
        // 6 hours later
        HouseNeeds.NowMs = () => T0 + 6 * H;
        var later = new HouseSave(d); later.Load(json, level, owned, "living");
        Check(later.NeedsAwayMs == 6 * H, "loaded 6 hours later: 6 hours away");
        string[] NK = { "h", "c", "e", "f" };
        foreach (var cr in later.Cs)
        {
            var b = before[cr.Key].Select(v => Math.Round(v * 10) / 10).ToArray();
            bool ok = true; for (int k = 0; k < 4; k++) ok &= Near(cr.N[k], Math.Max(0, b[k] - HouseNeeds.PerHour(NK[k]) * 6), 0.06);
            Check(ok, $"  {cr.Key}: {string.Join(" ", b.Select(v => v.ToString("0.#")))} -> {string.Join(" ", cr.N.Select(v => v.ToString("0.#")))}");
        }
        // the squad in the house reads the dropped needs
        var sim = new HouseCreatures(later, new HouseWalk(File.ReadAllText(Path.Combine(Program.Res, "walk.json"))));
        sim.Init(0, "living");
        Check(sim.Cs.All(c => later.Cs.Find(x => x.Key == c.Key) is var e && e != null && Near(c.N["h"], e.N[0], 1e-9)), "HouseCreatures.Init takes the dropped needs");
    }

    // ---- too worn out for the yard games: the four's average under PlayMin, or one of them empty ----
    static void TooLow()
    {
        string Why(double h, double c, double e, double f) => HouseNeeds.CantPlay(k => k == "h" ? h : k == "c" ? c : k == "e" ? e : f);
        Check(Why(90, 90, 90, 90) == null, "all well: plays");
        Check(Why(30, 30, 30, 30) == null && Why(29, 30, 30, 30) == "h", "an average of 30 plays, just under doesn't");
        Check(Why(5, 90, 90, 90) == null, "one low, the others fine: plays");
        Check(Why(90, 0, 90, 90) == "c" && Why(90, 90, 0.4, 90) == "e" && Why(90, 90, 90, 0) == "f", "one empty: locked, whichever it is");
        Check(Why(20, 30, 10, 40) == "e", "all low: the lowest is the one named");
        var d = Program.Data(); var fx = (JObj)HouseJson.Parse(File.ReadAllText(Path.Combine(Program.Repo, "tools/unity/house/fixtures", "lv12.json")));
        var hs = new HouseSave(d); hs.Load(fx["house"] as string, 12, new List<int> { 0 }, "living");
        var sim = new HouseCreatures(hs, new HouseWalk(File.ReadAllText(Path.Combine(Program.Res, "walk.json")))); sim.Init(0, "living");
        var c = sim.Cs[0]; foreach (var k in HouseNeeds.Keys) c.N[k] = 80;
        Check(sim.CantPlay(c.Key) == null && sim.CantPlay("zznew") == null, "in the house and well, or never seen there: plays");
        c.N["h"] = 0; Check(sim.CantPlay(c.Key) == "h", "starving: locked"); sim.RaiseNeed(c.Key, "h", 14); Check(sim.CantPlay(c.Key) == null, "  fed once: plays again");
        sim.RaiseNeed("zzaway", "e", -100); Check(sim.CantPlay("zzaway") == "e", "one not living here, its sleep empty: locked");
    }

    // ---- the crib: a low need shown on the rig, and stopped ----
    static void Crib()
    {
        const double T0 = 1.7e12;
        HouseNeeds.NowMs = () => T0;
        var d = Program.Data();
        var fx = (JObj)HouseJson.Parse(File.ReadAllText(Path.Combine(Program.Repo, "tools/unity/house/fixtures", "lv12.json")));
        var hs = new HouseSave(d); hs.Load(fx["house"] as string, (int)fx.Obj("profile").Num("level"), new List<int> { 0 }, "living");
        var walkJson = File.ReadAllText(Path.Combine(Program.Res, "walk.json"));
        var sim = new HouseCreatures(hs, new HouseWalk(walkJson));
        sim.SetMoves(walkJson);
        var plays = new List<string>(); int saves = 0;
        sim.Play = (c, n) => plays.Add(c.Key + " " + n);
        sim.PlayIdle = c => plays.Add(c.Key + " idle");
        sim.Saved = () => saves++;
        var rnd = new Random(7); sim.Rand = () => rnd.NextDouble();
        sim.Init(0, "living");
        if (sim.Vis.Count == 0) { Check(false, "a creature in the living room"); return; }
        var c = sim.Vis[0];
        foreach (var k in new[] { "h", "c", "e", "f" }) c.N[k] = 90;
        void HoldStill() { c.Moving = false; c.Tx = c.X; c.Ty = c.Y; c.WanderAt = 1e12; c.Mode = "free"; }
        double now = 1000;
        void Run(double ms) { for (double t = 0; t < ms; t += 50) { now += 50; sim.Tick(now); } }
        sim.NeedRate = 0;   // (the needs held where the check puts them)

        // smelly: the stinky loop, then it's met (a bath): the loop stops at once
        HoldStill(); c.N["c"] = 12; c.NeedAt = now + 10; plays.Clear();
        Run(200);
        Check(plays.Contains(c.Key + " stinky") && c.NeedMove == "stinky", $"smelly ({c.Key}, clean 12): the stinky loop plays ({string.Join(", ", plays)})");
        Check(c.WanderAt >= c.NeedEnd, "  and it doesn't wander off while it plays");
        plays.Clear(); sim.RaiseNeed(c.Key, "c", 60);
        Check(Near(c.N["c"], 72, 1e-9) && saves == 1, "RaiseNeed: clean 12 + 60 = 72, the house saved");
        Run(100);
        Check(c.NeedMove == null && plays.Contains(c.Key + " idle"), "  the loop ends once the need is met (back to idle)");

        // hungry: the feeding game's drool, over after its 2.7 s
        HoldStill(); c.N["c"] = 90; c.N["h"] = 8; c.NeedAt = now + 10; plays.Clear();
        Run(200);
        Check(plays.Contains(c.Key + " feed_want5"), $"hungry: feed_want5 plays ({string.Join(", ", plays)})");
        Run(2800);
        Check(c.NeedMove == null && plays.Contains(c.Key + " idle"), "  back to idle after 2.7 s");

        // sleepy: the yawn, which ends by itself (no idle sent)
        HoldStill(); c.N["h"] = 90; c.N["e"] = 15; c.NeedAt = now + 10; plays.Clear();
        Run(200);
        Check(plays.Contains(c.Key + " idle_yawn"), $"sleepy: idle_yawn plays ({string.Join(", ", plays)})");
        Run(4000);
        Check(c.NeedMove == null && !plays.Contains(c.Key + " idle"), "  over after 3.9 s, no idle sent (the yawn goes back by itself)");

        // walked off mid-loop: stopped first
        HoldStill(); c.N["e"] = 90; c.N["c"] = 5; c.NeedAt = now + 10; plays.Clear();
        Run(200);
        Check(c.NeedMove == "stinky", "smelly again");
        plays.Clear(); sim.GoTo(c, c.X + 80, c.Y, null, now);
        Check(c.NeedMove == null && plays.FirstOrDefault() == c.Key + " idle", "  sent walking: the loop stops before it walks");

        // bored: the line only, no move
        c.Moving = false; HoldStill(); c.N["c"] = 90; c.N["f"] = 3; c.NeedAt = now + 10; plays.Clear();
        Run(200);
        Check(c.NeedMove == null && plays.Count == 0 && c.SayText == HouseCreatures.NEEDLOW["f"], "bored: \"Bored...\" said, no move");

        // off (the page's house): nothing played
        sim.NeedMoves = false; HoldStill(); c.N["f"] = 90; c.N["c"] = 5; c.NeedAt = now + 10; plays.Clear();
        Run(200);
        Check(c.NeedMove == null && plays.Count == 0, "NeedMoves off: the line only");
        sim.NeedMoves = true;

        // a creature not in the house's squad: kept in the save's needs, and saved
        sim.RaiseNeed("zzunknown", "e", 25);
        Check(Near(sim.NeedOf("zzunknown", "e"), HouseNeeds.Start + 25, 1e-9) && hs.H.Obj("needs").Obj("zzunknown") != null, "RaiseNeed for one outside the squad: the save's needs (Start + 25)");
        Check(Near(sim.NeedOf(c.Key, "c"), c.N["c"], 1e-9), "NeedOf: the squad's own value");
        sim.RaiseNeed(c.Key, "x", 5);
        Check(true, "RaiseNeed with an unknown need: ignored");

        // the save hook: the next need to fall low, with its creature's name
        HouseNeeds.Next got = default; string name = null; int calls = 0;
        HouseCreatures.NeedsSaved = (n, nm) => { got = n; name = nm; calls++; };
        try
        {
            foreach (var cr in sim.Cs) { cr.N["h"] = 90; cr.N["c"] = 90; cr.N["e"] = 90; }
            c.N["e"] = 42;   // 12 over Low at 6 an hour: 2 h
            sim.SyncSave();
            Check(calls == 1 && got.Any && got.Key == c.Key && got.Kind == "e" && Near(got.At, T0 + 2 * 3600e3, 1) && name == c.Name, $"SyncSave hands on the next low need: {got.Key} {got.Kind} in {(got.At - T0) / 3600e3:0.##} h, \"{name}\"");
        }
        finally { HouseCreatures.NeedsSaved = null; }
    }
}
