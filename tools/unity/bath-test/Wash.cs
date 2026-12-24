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
        public bool KeepWarm = true;   // (the water kept warm: the cold has its own check)
        public void Step(double ms = 33.3) { Now += ms; if (KeepWarm && G.TestClock.temp < 45) G.TestTemp(80); long g0 = GC.GetAllocatedBytesForCurrentThread(); var p = V.Pieces(); long g1 = GC.GetAllocatedBytesForCurrentThread(); Probe?.Invoke(g1 - g0, p); SyncRigs(p); RigHost.Frame(ms); G.ReadPoints(BathRigPoints.Read, BathRigPoints.Rest, BathRigPoints.HideShadow); Each?.Invoke(p); }
        public void Run(double ms) { for (double t = 0; t < ms; t += 33.3) Step(); }
        public bool Till(Func<bool> f, double ms = 12000) { for (double t = 0; t < ms; t += 33.3) { if (f()) return true; Step(); } return f(); }
        public void Tap(double x, double y) { V.Down((float)x, (float)y); Step(); Step(); V.Up((float)x, (float)y); Step(); }
        public void Start(params string[] who) { V.TestGo(BathFlowView.Page.Pick); Run(300); G.Picks.Clear(); G.Picks.AddRange(who); V.TestBath(); Till(() => G.TestSeat(-1) != null); }
        // (one at a time in turn: what's free and not picked yet)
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

        // 2. three in the tub, washed at once: each in its own seat, all the way
        b = new Bather(Owned, new Dictionary<string, double>(Cl), 3); p = b.G; b.Start("mittens", "biscuit", "duchess");
        { bool early = false; b.Till(() => { if (Enumerable.Range(0, 6).Count(i => p.TestSeat(i) != null) > p.TestAll().Count) early = true; return p.TestAll().Count == 3; }); Check(!early && b.V.Pieces().Count(x => x.Id.StartsWith("bs wash mark") && x.Opacity > 0) <= 3, "only the ones in the tub can be picked"); } b.Run(300);
        var at = p.TestAll().ToDictionary(a => a.key, a => a.x); bool moved = false; int busy = 0, mostPc = 0;
        b.Each = _ => { foreach (var a in p.TestAll()) if (Math.Abs(a.x - at[a.key]) > 0.01) moved = true; busy = Math.Max(busy, p.TestAll().Count(a => a.wash >= 0)); mostPc = Math.Max(mostPc, p.TestPieces); };
        b.PickOne(1); string k1 = p.TestKey; b.PickOne(2); Check(p.TestKey != k1 && p.Choosing, $"changed your mind before starting: {k1} -> {p.TestKey}");
        // the water gone cold: they freeze, an arm points at the hot tap, nothing else to do till it's tapped
        b.KeepWarm = false; p.TestTemp(82); double coldT = 0; while (p.TestClock.temp >= 35 && coldT < 200) { b.Step(); coldT += 0.0333; } Check(coldT > 30 && coldT < 50, $"three in the tub: cold after {coldT:0} s (it was 100)");
        b.Run(1500); { var (frz, ax, ay) = p.TestCold; var tap = p.TestTap(); var tip = p.TestScreen(ax, ay); double d = Math.Sqrt(Math.Pow(tip.x - tap.x, 2) + Math.Pow(tip.y - tap.y, 2));
            var ps = b.V.Pieces(); int blue = ps.Count(x => x.Rig != null && x.Rig.Cold > 0.95f), ice = ps.Count(x => x.Id.StartsWith("bs ice ") && x.Opacity > 0.9f), arm = ps.Count(x => x.Id == "bs point arm");
            Check(frz == 1 && blue == 3 && ice == 3, $"they freeze: {blue} blue, {ice} with ice on"); Check(arm == 1 && d < 30, $"the arm points at the hot tap ({d:0} dp from it)");
            Check(!p.Choosing && !b.Press(1) && p.TestSeat(0) != null, "cold water: SCRUB and SHAMPOO are away"); { var s0 = p.TestSeat(0).Value; var q0 = p.TestScreen(s0.x, s0.y); b.Tap(q0.x, q0.y); } Check(!p.Choosing && p.TestCold.frz == 1, "a tap on a squishy only says it's too cold");
            b.Tap(tap.x, tap.y); } Check(p.TestClock.temp > 70, "one tap on the hot tap warms it"); b.Run(1300);
        { var ps = b.V.Pieces(); Check(p.TestCold.frz == 0 && p.Choosing && !ps.Any(x => (x.Rig != null && x.Rig.Cold > 0) || x.Id == "bs point arm" || x.Id.StartsWith("bs frost") || x.Id.StartsWith("bs ice")), "warm again: no ice, no arm, SCRUB and SHAMPOO back"); }
        double c0 = p.TestClock.temp; Check(b.Press(1), "SHAMPOO on one"); b.Run(900);
        b.PickOne(0); Check(p.Choosing && p.TestAll().Any(a => a.seat == 2 && a.wash == 1), "another picked while the first's still being shampooed"); Check(b.Press(0), "SCRUB on it"); b.Run(500);
        b.PickOne(1); Check(b.Press(0), "and SCRUB on the third"); b.Run(300);
        Check(p.TestAll().Count(a => a.wash >= 0) == 3, "all three washed at once: " + string.Join(", ", p.TestAll().Select(a => a.key + (a.wash == 0 ? " scrub" : " shampoo"))));
        { var a = p.TestAll(); b.Run(1500); var c = p.TestAll(); Check(a.Zip(c, (x, y) => y.meter > x.meter + 0.02).All(x => x), "each one's own meter goes up"); }
        Check(p.TestClock.temp < c0 - 1, $"the water cools while they're washed ({c0:0} -> {p.TestClock.temp:0})");
        { double t1 = p.TestClock.temp; p.TestTemp(38); b.Run(2500); Check(p.TestAll().Any(a => a.wash >= 0) && p.TestClock.temp >= 35 && p.TestCold.frz == 0, $"but a wash is never cut off by the cold ({p.TestClock.temp:0})"); p.TestTemp(t1); b.KeepWarm = true; }
        // the other half of each, as they come free; one's rinsed while the others are still being washed
        bool both = false;
        b.Till(() =>
        {
            if (p.TestAll().Any(a => a.rinse) && p.TestAll().Any(a => a.wash >= 0)) both = true;
            if (p.Choosing) { b.Press(p.TestDone(0) ? 1 : 0); return false; }
            if (p.TestSeat(-1) != null) b.PickOne(); return p.TestAll().All(a => a.rinse);
        }, 40000);
        Check(p.TestAll().Count == 3 && p.TestAll().All(a => a.rinse), "all three soapy and ready for the shower at once" + (both ? " (one ready while others were still washed)" : "")); Check(busy == 3 && !moved, $"nobody left their seat ({busy} at once at most, {mostPc} suds in all at most)");
        b.Each = null; double rt = b.Rinse(30000); Check(!p.TestRinse, $"all rinsed ({rt / 1000:0.0} s)");
        Check(b.Till(() => b.V.Now == BathFlowView.Page.Result, 20000) && new[] { "mittens", "biscuit", "duchess" }.All(x => b.Cl[x] == 100), "all three bathed: " + string.Join(", ", b.Cl.Take(4).Select(x => x.Key + " " + x.Value)));

        // 2a. one rinsed while another's being scrubbed, and a third picked with the shower out
        b = new Bather(Owned, new Dictionary<string, double>(Cl), 3); p = b.G; b.Start("mittens", "biscuit", "duchess"); b.Till(() => p.TestAll().Count == 3); b.Run(300);
        b.PickOne(0); string kr = p.TestKey; b.Press(0); b.Till(() => p.Choosing); b.Press(1); b.Till(() => p.TestRinse);
        b.PickOne(1); Check(p.Choosing && b.Press(0), "with one ready for the shower another's still picked and scrubbed"); string ks = p.TestKey; b.Run(300);
        b.Rinse(); bool still = p.TestAll().Any(a => a.key == ks && a.wash == 0); Check(b.Cl[kr] == 100 && still, $"{kr} rinsed to {b.Cl[kr]} % while {ks} is still being scrubbed");
        b.Till(() => p.TestAll().All(a => a.key != kr)); b.PickOne(2); Check(p.Choosing && b.Press(1), "the third's shampooed while the first hops out");

        // 2b. the biggest tub, all six at once, as fast as a finger can
        b = new Bather(Owned, new Dictionary<string, double>(Cl), 6); p = b.G; b.Start(Owned.Take(6).ToArray()); b.Till(() => p.TestAll().Count == 6); busy = mostPc = 0;
        b.Each = _ => { p.TestTemp(80); busy = Math.Max(busy, p.TestAll().Count(a => a.wash >= 0)); mostPc = Math.Max(mostPc, p.TestPieces); };
        double low = 1; var each = b.Each; b.Each = ps => { each(ps); foreach (var a in p.TestAll()) if (a.key == "pip") low = Math.Min(low, a.meter); };
        for (int round = 0; round < 400 && b.V.Now == BathFlowView.Page.Play; round++) { if (p.Choosing) b.Press(p.TestDone(0) ? 1 : 0); else if (p.TestSeat(-1) != null) b.PickOne(); else if (p.TestAll().Any(a => a.wash >= 0)) b.Run(300); else if (p.TestRinse) b.Rinse(40000); else b.Run(500); }
        Check(b.Till(() => b.V.Now == BathFlowView.Page.Result, 20000) && Owned.Take(6).All(x => b.Cl[x] == 100), $"six in the tub all bathed ({busy} at once, {mostPc} suds at most of 290): " + string.Join(", ", b.Cl.Take(6).Select(x => x.Key + " " + x.Value)));

        Check(low >= 0.955, $"one that starts at 96 % never goes down ({low:0.00})");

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
        // the water cold, three then six in the tub
        foreach (int n in new[] { 3, 6 })
            for (int round = 0; round < 2; round++)
            {
                b = new Bather(Owned, new Dictionary<string, double>(Cl), n) { KeepWarm = false }; var g = b.G; part = n + " cold"; b.Start(Owned.Take(n).ToArray()); b.Till(() => g.TestAll().Count == n); b.Run(500);
                int most = 0; void P2(long bytes, List<ScreenPiece> ps)
                {
                    if (!tot.TryGetValue(part, out var a)) tot[part] = a = new long[5]; a[0]++; a[1] += bytes; a[2] = Math.Max(a[2], bytes); if (bytes > 2000) a[4]++;
                    foreach (var p in ps) if (p.Svg != null && (!seen.TryGetValue(p.Id, out var s) || !ReferenceEquals(s, p.Svg))) { seen[p.Id] = p.Svg; a[3]++; }
                    int c = 0; foreach (var p in ps) if (p.Opacity > 0) c++; most = Math.Max(most, c);
                }
                for (int go = 0; go < 2; go++) { g.TestTemp(20); b.Run(3000); if (go == 0) { var tap = g.TestTap(); b.Tap(tap.x, tap.y); b.Run(1500); foreach (var p in b.V.Pieces()) if (p.Svg != null) seen[p.Id] = p.Svg; if (round == 1) b.Probe = P2; } }
                b.Probe = null; if (round == 1) Console.WriteLine($"  {n} cold: {most} pieces at most");
            }
        // three, then six, all washed at once: what's drawn and moved a frame
        foreach (int n in new[] { 3, 6 })
        {
            b = new Bather(Owned, new Dictionary<string, double>(Cl), n); var g = b.G; part = n + " at once"; int most = 0; long sum = 0, fr = 0;
            Action<long, List<ScreenPiece>> probe = (bytes, ps) =>
            {
                if (!tot.TryGetValue(part, out var a)) tot[part] = a = new long[5]; a[0]++; a[1] += bytes; a[2] = Math.Max(a[2], bytes); if (bytes > 2000) a[4]++;
                foreach (var p in ps) if (p.Svg != null && (!seen.TryGetValue(p.Id, out var s) || !ReferenceEquals(s, p.Svg))) { seen[p.Id] = p.Svg; a[3]++; }
                int c = 0; foreach (var p in ps) if (p.Opacity > 0) c++; most = Math.Max(most, c); sum += c; fr++;
            };
            for (int round = 0; round < 2; round++)
            {
                b.Start(Owned.Take(n).ToArray()); b.Till(() => g.TestAll().Count == n); b.Probe = round == 0 ? null : probe;
                b.Till(() => { g.TestTemp(80); if (g.Choosing) b.Press(g.TestDone(0) ? 1 : 0); else if (g.TestSeat(-1) != null) b.PickOne(); return g.TestAll().All(a => a.rinse); }, 60000); b.Probe = null;
                if (round == 0) { b.V.Back(); b.Run(500); }
            }
            Console.WriteLine($"  {n} at once: {sum / Math.Max(1, fr)} pieces a frame, {most} at most");
        }
        foreach (var k in tot) Console.WriteLine($"  {k.Key,-9} {k.Value[0],4} frames, {k.Value[1] / 1024.0 / k.Value[0]:0.00} KB a frame (most {k.Value[2] / 1024.0:0.0}, {k.Value[4]} frames over 2 KB), {k.Value[3]} pieces drawn again in all ({(double)k.Value[3] / k.Value[0]:0.00} a frame)");
        return 0;
    }

    // the water gone cold and warmed again, n in the tub, every frame (30 a second): <dir>/fNNNNN.svg (videos/render.mjs)
    static int WashCold(string dir, int n)
    {
        BootRig(); Card.LoadXml = f => File.ReadAllText(Path.Combine(Res, "Cards", f + ".xml")); Directory.CreateDirectory(dir);
        var b = new Bather(Owned, new Dictionary<string, double>(Cl), n) { KeepWarm = false }; var g = b.G; b.Start(new[] { "mittens", "biscuit", "bao", "nibbles", "duchess", "mallow" }.Take(n).ToArray()); b.Till(() => g.TestAll().Count == n); b.Run(500);
        int f = 0; b.Each = ps => File.WriteAllText(Path.Combine(dir, $"f{f++:00000}.svg"), Compose(ps, W, H));
        b.PickOne(0); b.Run(500); g.TestTemp(43); b.Press(0); b.Run(400); b.PickOne(1); b.Run(400); b.Press(1); b.Till(() => g.TestCold.frz > 0, 14000); int at = f; b.Run(5200);
        var tap = g.TestTap(); b.Tap(tap.x, tap.y); b.Run(2600); Console.WriteLine($"{f} frames, cold from {at}"); return 0;
    }

    // the biggest tub, all six washed at once, drawn every 1.5 s: <dir>/s-NN.svg (to look at)
    static int WashCrowd(string dir)
    {
        BootRig(); Card.LoadXml = n => File.ReadAllText(Path.Combine(Res, "Cards", n + ".xml")); Directory.CreateDirectory(dir);
        var b = new Bather(Owned, new Dictionary<string, double>(Cl), 6); var g = b.G; b.Start(Owned.Take(6).ToArray()); b.Till(() => g.TestAll().Count == 6); double last = b.Now; int n = 0;
        b.Each = ps => { if (b.Now - last < 1500) return; last = b.Now; File.WriteAllText(Path.Combine(dir, $"s-{n++:00}.svg"), Compose(ps, W, H)); };
        b.Till(() => { g.TestTemp(80); if (g.Choosing) b.Press(g.TestDone(0) ? 1 : 0); else if (g.TestSeat(-1) != null) b.PickOne(); return g.TestAll().All(a => a.rinse); }, 60000);
        Console.WriteLine(n + " pictures"); return 0;
    }

    // the game card's scene (2026-12-24, the user: "update the style of the card ... to match what we currently have, no
    // huds"): three washed at once, Mittens tickled with the sponge, Biscuit lathered, Bao with the swirl; the game alone,
    // cut to the card's window (1268 x 715): <dir>/card.svg, then game-posters/render-svg.mjs and make-posters.py bath
    static int WashCard(string dir, double bao, double biscuit, double mittens)
    {
        BootRig(); Card.LoadXml = n => File.ReadAllText(Path.Combine(Res, "Cards", n + ".xml")); Directory.CreateDirectory(dir);
        var b = new Bather(Owned, new Dictionary<string, double>(Cl) { ["bao"] = 60, ["biscuit"] = 59, ["mittens"] = 40 }, 3); b.Start("mittens", "biscuit", "bao"); b.Till(() => b.G.TestAll().Count == 3); b.Run(400);
        // each started so that it's `bao`, `biscuit` and `mittens` s into its wash at the end (the scrub's or the shampoo's)
        double end = Math.Max(bao, Math.Max(biscuit, mittens)) + 1.5, t0 = b.Now / 1000;
        foreach (var (key, kind, at) in new[] { ("bao", 1, bao), ("biscuit", 1, biscuit), ("mittens", 0, mittens) }.OrderByDescending(a => a.Item3))
        {
            int seat = b.G.TestAll().First(a => a.key == key).seat; b.PickOne(seat); b.Till(() => b.Now / 1000 - t0 >= end - at - 0.07); b.Press(kind);
        }
        b.Till(() => b.Now / 1000 - t0 >= end);
        b.G.ShowHud = false; b.Now += 5; var ps = b.V.Pieces(); SyncRigs(ps); ps.RemoveAll(p => p.Id.StartsWith("bs pop"));
        var full = Compose(ps, W, H); const double x0 = 296, y0 = 60, w = 610, h = w * 715 / 1268; var p0 = b.G.TestScreen(x0, y0); var p1 = b.G.TestScreen(x0 + w, y0 + h);
        int i = full.IndexOf('>') + 1;
        File.WriteAllText(Path.Combine(dir, "card.svg"), $"<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"634\" height=\"357.5\" viewBox=\"{F(p0.x)} {F(p0.y)} {F(p1.x - p0.x)} {F(p1.y - p0.y)}\" preserveAspectRatio=\"xMidYMid slice\">" + full.Substring(i));
        Console.WriteLine(string.Join(", ", b.G.TestAll())); return 0;
    }
}
