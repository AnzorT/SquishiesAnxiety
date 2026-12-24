// The new way to wash (2026-12-24, Games/Bath/BathWash.cs), played by touches on the screen as a player's:
//   `wash`          its rules, checked (exit = how many failed)
//   `washall <keys>` each of these bathed alone;  `washalloc`  the garbage and the redraws a frame
//   `washstrip <dir> [squishy] [tub]`   pictures through SCRUB and SHAMPOO and the rinse, <dir>/s-*.svg, 0.35 s apart
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Bath;
using SquishSquad.Ui.Cards;
using SquishSquad.Ui.Screens;

static partial class Program
{
    // a bath to play: the view, its clock, a finger
    sealed class Bather
    {
        public BathFlowView V; public BathPlay G => V.Play; public double Now = 1000; public Dictionary<string, double> Cl; public Action<List<ScreenPiece>> Each; public Action<long, List<ScreenPiece>> Probe;
        public Bather(IList<string> who, Dictionary<string, double> cl, int tub, int tier = 2)
        {
            Cl = cl; string rec = "";
            V = new BathFlowView(W, H, who, () => Now)
            { Clean = k => Cl.TryGetValue(k, out var c) ? c : 50, SetClean = (k, c) => Cl[k] = c, StillSize = StillSizeOf, LoadRecord = () => rec, SaveRecord = s => rec = s, Tier = tier, Tub = tub, NoHelpYet = () => true };
            V.Open(BathFlowView.Page.Games);
        }
        public void Step(double ms = 33.3) { Now += ms; long g0 = GC.GetAllocatedBytesForCurrentThread(); var p = V.Pieces(); long g1 = GC.GetAllocatedBytesForCurrentThread(); Probe?.Invoke(g1 - g0, p); SyncRigs(p); RigHost.Frame(ms); G.ReadPoints(BathRigPoints.Read, BathRigPoints.Rest, BathRigPoints.HideShadow); Each?.Invoke(p); }
        public void Run(double ms) { for (double t = 0; t < ms; t += 33.3) Step(); }
        public bool Till(Func<bool> f, double ms = 12000) { for (double t = 0; t < ms; t += 33.3) { if (f()) return true; Step(); } return f(); }
        public void Tap(double x, double y) { V.Down((float)x, (float)y); Step(); Step(); V.Up((float)x, (float)y); Step(); }
        public void Start(params string[] who) { V.TestGo(BathFlowView.Page.Pick); Run(300); G.Picks.Clear(); G.Picks.AddRange(who); V.TestBath(); Till(() => G.TestSeat(-1) != null); }
        public void PickOne(int seat = -1) { Till(() => G.TestSeat(seat) != null); var s = G.TestSeat(seat).Value; var q = G.TestScreen(s.x, s.y); Tap(q.x, q.y); Till(() => G.Choosing, 3000); }
        public bool Press(int kind) { var b = G.ButtonBox(kind); if (b == null) return false; Tap(b.Value.x + b.Value.w / 2, b.Value.y + b.Value.h / 2); return G.TestWash.wash == kind; }
        public void Wash(int kind) { Till(() => G.Choosing); Press(kind); Till(() => G.TestWash.wash < 0); }
        // the shower held and swept over it
        public double Rinse(double ms = 12000)
        {
            double t = 0; bool down = false;
            for (; t < ms && G.TestRinse; t += 33.3)
            {
                var (x, y, s) = G.TestCur(); var q = G.TestScreen(x + Math.Sin(t / 330) * s * 0.36, y - s * (0.95 + 0.2 * Math.Sin(t / 700)));
                if (!down) { V.Down((float)q.x, (float)q.y); down = true; } else V.Move((float)q.x, (float)q.y);
                Step();
            }
            V.Up(0, 0); return t;
        }
        public void Whole(bool scrubFirst = true) { PickOne(); Wash(scrubFirst ? 0 : 1); Wash(scrubFirst ? 1 : 0); Rinse(); }
    }

    static int WashTest()
    {
        BootRig(); Card.LoadXml = n => File.ReadAllText(Path.Combine(Res, "Cards", n + ".xml"));
        int bad = 0; void Check(bool ok, string what) { if (!ok) bad++; Console.WriteLine((ok ? "  ok   " : "  FAIL ") + what); }
        double Mud(BathPlay g) => g.TestSpots().Sum(s => s.hp);

        // 1. one squishy: pick, scrub, shampoo, the rinse is the player's
        var b = new Bather(Owned, new Dictionary<string, double>(Cl), 1); var p = b.G; b.Start("mittens"); b.Run(400);
        Check(!p.TestWash.picked && p.ButtonBox(0) == null, "in the tub: nobody picked, no buttons yet");
        double m0 = p.TestMeter(); b.Run(3000); Check(!p.TestWash.picked && p.TestMeter() == m0, "nothing washes by itself");
        b.PickOne(); Check(p.TestWash.picked && p.Choosing && p.ButtonBox(0) != null && p.ButtonBox(1) != null, "a tap picks it: SCRUB and SHAMPOO are up");
        { var bx = p.ButtonBox(0).Value; b.V.Down(bx.x + 5, bx.y + bx.h / 2); b.Step(); b.V.Move(bx.x - 60, bx.y); b.Step(); b.V.Up(bx.x - 60, bx.y); b.Step(); Check(p.TestWash.wash < 0, "a press slid off the button does nothing"); }
        Check(b.Press(0), "SCRUB starts the scrub"); Check(p.ButtonBox(0) == null, "no buttons while it's washed");
        double t0 = b.Now; int most = 0; b.Till(() => { most = Math.Max(most, p.TestSuds); return p.TestWash.wash < 0; });
        Check(p.TestSpots().Where(s => s.kind == "mud").All(s => s.hp <= 0) && p.TestSpots().Any(s => s.kind == "head" && s.hp > 0), $"the mud's gone, its hair still to do ({(b.Now - t0) / 1000:0.0} s, {most} suds)");
        double m1 = p.TestMeter(); Check(m1 > m0 + 0.2 && !p.TestRinse, $"the meter {m0:0.00} -> {m1:0.00}, no rinse yet");
        b.Till(() => p.Choosing); { var bx = p.ButtonBox(0).Value; b.Tap(bx.x + bx.w / 2, bx.y + bx.h / 2); Check(p.TestWash.wash < 0, "SCRUB again: done already, nothing"); }
        t0 = b.Now; Check(b.Press(1), "SHAMPOO starts"); b.Till(() => { most = Math.Max(most, p.TestSuds); return p.TestWash.wash < 0; });
        Check(Mud(p) <= 0 && p.TestRinse && Math.Abs(p.TestMeter() - 0.9) < 0.02, $"all of it gone, the meter {p.TestMeter():0.00}, time to rinse ({(b.Now - t0) / 1000:0.0} s, {most} suds at most of 84)");
        int suds = p.TestSuds; b.Run(9000); Check(p.TestRinse && p.TestSuds == suds, $"the shower's the player's: 9 s untouched, still {suds} suds");
        double r = b.Rinse(); Check(!p.TestRinse && b.Cl["mittens"] == 100, $"rinsed by hand in {r / 1000:0.0} s: 100 % clean"); Check(r > 700, "the rinse takes a few sweeps, not a touch");
        Check(b.Till(() => b.V.Now == BathFlowView.Page.Result), "All clean! comes up");

        // 2. three in the tub: the shampoo first, one at the side picked, one at a time, the cold water
        b = new Bather(Owned, new Dictionary<string, double>(Cl), 3); p = b.G; b.Start("mittens", "biscuit", "duchess"); b.Till(() => p.TestSeat(0) != null && p.TestSeat(1) != null); b.Run(500);
        string Key() => b.V.Play.TestKey; string first = Key();
        b.PickOne(0); Check(p.TestWash.picked && Key() != first, $"a tap on one at the side: it's the one washed ({first} -> {Key()})");
        string k = Key(); b.PickOne(1); Check(Key() != k && p.TestWash.picked, $"changed your mind before starting: {k} -> {Key()}"); k = Key();
        p.TestTemp(20); Check(!b.Press(1), "cold water: it won't start"); { var tap = p.TestTap(); b.Tap(tap.x, tap.y); } Check(p.TestClock.temp > 50, "the hot tap warms it"); b.Run(1300);
        double c0 = p.TestClock.temp; Check(b.Press(1), "SHAMPOO first"); b.Till(() => p.TestWash.wash < 0); Check(p.TestClock.temp >= c0 - 0.5, "the water doesn't cool while it's washed");
        b.Till(() => p.Choosing); b.Till(() => p.TestSeat(0) != null); { var s = p.TestSeat(0).Value; var q = p.TestScreen(s.x, s.y); b.Tap(q.x, q.y); } Check(Key() == k, "one begun is finished first");
        b.Wash(0); Check(p.TestRinse, "then the scrub, then the rinse"); b.Rinse();
        for (int i = 0; i < 2; i++) { b.Till(() => p.TestSeat(-1) != null && !p.TestWash.picked); p.TestTemp(80); b.Whole(i == 0); }
        Check(b.Till(() => b.V.Now == BathFlowView.Page.Result) && new[] { "mittens", "biscuit", "duchess" }.All(x => b.Cl[x] == 100), "all three bathed: " + string.Join(", ", b.Cl.Take(4).Select(x => x.Key + " " + x.Value)));

        // 3. left in the middle of it: what was washed is kept
        b = new Bather(Owned, new Dictionary<string, double>(Cl), 1); p = b.G; b.Start("biscuit"); b.PickOne(); b.Wash(0); b.V.Back(); b.Run(500);
        Check(b.V.Now != BathFlowView.Page.Play && b.Cl["biscuit"] > 45 && b.Cl["biscuit"] < 90, $"left after the scrub: biscuit's kept at {b.Cl["biscuit"]} % (from {Cl["biscuit"]})");
        Console.WriteLine(bad == 0 ? "wash: all ok" : "wash: " + bad + " failed");
        return bad;
    }

    // everyone who can be bathed gets through it, whatever their shape: each alone, both ways round
    static int WashAll(string[] keys)
    {
        BootRig(); Card.LoadXml = n => File.ReadAllText(Path.Combine(Res, "Cards", n + ".xml")); int bad = 0;
        foreach (var key in keys)
        {
            Rigs.Clear(); var b = new Bather(new[] { key }, new Dictionary<string, double> { [key] = 12 }, 1); b.Start(key); b.Whole(key.Length % 2 == 0);
            bool ok = b.Till(() => b.V.Now == BathFlowView.Page.Result) && b.Cl[key] == 100; if (!ok) bad++;
            Console.WriteLine((ok ? "  ok   " : "  FAIL ") + key);
        }
        return bad;
    }

    static int WashStrip(string dir, string key, int tub)
    {
        BootRig(); Card.LoadXml = n => File.ReadAllText(Path.Combine(Res, "Cards", n + ".xml")); Directory.CreateDirectory(dir);
        foreach (var f in Directory.GetFiles(dir, "s-*")) File.Delete(f);
        var b = new Bather(Owned.Contains(key) ? Owned : Owned.Append(key).ToArray(), new Dictionary<string, double>(Cl) { [key] = 10 }, tub);
        b.Start(new[] { key }.Concat(Owned.Where(x => x != key)).Take(tub).ToArray()); b.Run(900);
        List<ScreenPiece> last = null; b.Each = p => last = p; int n = 0; double next = 0; string part = "a-tap";
        void Snap() { File.WriteAllText(Path.Combine(dir, $"s-{n++:00}-{part}.svg"), Compose(last, W, H)); }
        b.Step(); Snap(); b.PickOne(); b.Run(500); part = "b-choose"; Snap();
        b.Each = p => { last = p; if (b.Now >= next) { next = b.Now + 350; Snap(); } };
        part = "c-scrub"; b.Press(0); b.Till(() => b.G.TestWash.wash < 0); part = "d-shampoo"; b.Till(() => b.G.Choosing); b.Press(1); b.Till(() => b.G.TestWash.wash < 0); part = "e-rinse"; b.Run(700); b.Rinse(); b.Run(1500);
        Console.WriteLine(n + " pictures in " + dir); return 0;
    }

    // what a frame costs the phone's collector and its drawing: the garbage our own code makes (Pieces, not the rigs) and
    // the pieces drawn again (their markup new), by part of the bath (OPTIMIZATION.md: none, each frame)
    static int WashAlloc()
    {
        BootRig(); Card.LoadXml = n => File.ReadAllText(Path.Combine(Res, "Cards", n + ".xml"));
        var b = new Bather(Owned, new Dictionary<string, double>(Cl) { ["mittens"] = 5 }, 3); var seen = new Dictionary<string, string>(); var tot = new Dictionary<string, long[]>(); string part = "";
        for (int round = 0; round < 2; round++)   // (the first: everything made once)
        {
            b.Cl["mittens"] = 5; b.Start("mittens", "biscuit", "duchess"); b.Run(1500); b.Probe = null; tot.Clear();
            b.Probe = (bytes, ps) =>
            {
                if (!tot.TryGetValue(part, out var a)) tot[part] = a = new long[5];
                a[0]++; a[1] += bytes; a[2] = Math.Max(a[2], bytes); if (bytes > 2000) a[4]++;
                foreach (var p in ps) if (p.Svg != null && (!seen.TryGetValue(p.Id, out var s) || !ReferenceEquals(s, p.Svg))) { seen[p.Id] = p.Svg; a[3]++; }
            };
            part = "waiting"; b.Run(2500); part = "choosing"; b.PickOne(); b.Run(1500); part = "scrub"; b.Press(0); b.Till(() => b.G.TestWash.wash < 0); part = "between"; b.Till(() => b.G.Choosing); b.Run(800);
            part = "shampoo"; b.Press(1); b.Till(() => b.G.TestWash.wash < 0); part = "rinse"; b.Run(1500); b.Rinse();
            b.Probe = null; b.V.Back(); b.Run(500);
        }
        foreach (var k in tot) Console.WriteLine($"  {k.Key,-9} {k.Value[0],4} frames, {k.Value[1] / 1024.0 / k.Value[0]:0.00} KB a frame (most {k.Value[2] / 1024.0:0.0}, {k.Value[4]} frames over 2 KB), {k.Value[3]} pieces drawn again in all ({(double)k.Value[3] / k.Value[0]:0.00} a frame)");
        return 0;
    }
}
