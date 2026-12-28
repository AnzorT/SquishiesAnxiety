// The squad's hands on the quilt, and a night on its own (2026-12-28), as frames.mjs draws them (<dir>/f-NNNN.svg):
//   dotnet run -c Release --project tools/unity/bedroom-test -- beds <dir> [keys]    every creature in bed, six at a time (or
//        `keys`): its hands' colour printed; checks: each has one, its own arms drawn while it's up and none in bed
//   dotnet run -c Release --project tools/unity/bedroom-test -- solo <dir> [key] [seconds]  a night on its own: the finger down
//        for `seconds`, let go, down again: 30 fps; prints the moves it made
//   ... moves <dir> [key]      a night on its own: its dance, every pillow move four frames apart
//   ... counts <dir> <6 keys>  the bed with one to six in it: a pillow each, asleep and up
//   ... fight <dir> [key]     the squad's fight: a row a move, twelve moments of each
//   ... squad <keys,comma> [seed]   the squad's fight by chance: the biggest step in a frame, a pillow in every paw
//   ... party <dir> <keys,comma> [seconds]   a night together, for a video
//   ... breaks <dir> [key]    let go in a throw, caught holding it: ten moments of each
//   ... pillow [keys]          the finger down and up at random, nights by the real rules too: one pillow in every frame, no jump;
//                              the frame's garbage (about 8 s a creature: give it some, a few at a time)
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Sleep;

static partial class Program
{
    // (no arms of their own, or only their body's points and tentacles, under the quilt)
    static readonly HashSet<string> Armless = new HashSet<string> { "bubbly", "jelli", "octo", "twinkle", "wishling" };
    static int Beds(string dir, string[] keys)
    {
        BootRig(); Directory.CreateDirectory(dir);
        foreach (var f in Directory.GetFiles(dir, "f-*.svg")) File.Delete(f);
        if (keys == null)
        {
            using var gz = new System.IO.Compression.GZipStream(File.OpenRead(Path.Combine(Res, "Rig/files.bytes")), System.IO.Compression.CompressionMode.Decompress);
            keys = System.Text.Json.Nodes.JsonNode.Parse(gz).AsObject().Select(k => k.Key.Split('/')).Where(p => p[0] == "export").Select(p => p[2]).Where(k => k != "mamapaws").ToArray();
        }
        int bad = 0, n = 0;
        for (int i = 0; i < keys.Length; i += 6)
        {
            ResetRigs(); double now = 1000;
            var six = keys.Skip(i).Take(6).ToList();
            var g = new SleepPlay(W, H) { RulesOff = true, ShowHud = false };
            g.Begin(false, SleepDiff.Easy, six, null, 7);
            List<SquishSquad.Ui.Screens.ScreenPiece> pc = null;
            void Run(int frames) { for (int f = 0; f < frames; f++, now += 33.3) { pc = g.Frame(now); SyncRigs(pc); RigHost.Frame(33.3); } }
            Run(40);
            File.WriteAllText(Path.Combine(dir, $"f-{n++:0000}.svg"), Compose(pc, W, H));
            var paws = pc.Where(p => p.Id.StartsWith("sl paws")).ToList();
            for (int k = 0; k < six.Count; k++)
            {
                var l = g.TestLink(k); int off = Off(k, six[k]);
                Console.WriteLine($"  {six[k],-16} {l.PawFill} line {l.PawLine}  arms off: {off}");
                if (!l.Ready || l.PawFill == null || off == 0 && !Armless.Contains(six[k])) { bad++; Console.WriteLine("  FAIL " + six[k]); }
            }
            if (paws.Count != six.Count) { bad++; Console.WriteLine($"  FAIL {paws.Count} pairs of hands for {six.Count}"); }
            // up for the party: all their own arms back, no hands on the quilt
            g.G.Held = true; for (int k = 0; k < six.Count; k++) g.TestPose(k, 0, 0.1);
            Run(12);
            for (int k = 0; k < six.Count; k++) if (Off(k, six[k]) != 0) { bad++; Console.WriteLine("  FAIL " + six[k] + ": arms still off at the party"); }
            if (pc.Any(p => p.Id.StartsWith("sl paws"))) { bad++; Console.WriteLine("  FAIL hands on the quilt at the party"); }
        }
        Console.WriteLine(bad == 0 ? $"beds: {keys.Length} creatures, all ok" : $"beds: {bad} FAILED");
        return bad == 0 ? 0 : 1;
    }
    // how many of its shapes are switched off by the game (its floor shadow and pillow aside)
    static int Off(int i, string key)
    {
        var s = RigHost.Svg(Rigs[$"sl cr {i} {key}"].Id); int n = 0;
        foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(s, "<[^>]*\\bdisplay=\"none\"[^>]*>")) if (!m.Value.Contains("data-lt=\"1\"") && !m.Value.Contains("#6a1b9a")) n++;
        return n;
    }

    static int SoloNight(string dir, string key, double secs)
    {
        BootRig(); Directory.CreateDirectory(dir);
        foreach (var f in Directory.GetFiles(dir, "f-*.svg")) File.Delete(f);
        var g = new SleepPlay(W, H) { RulesOff = true, ShowHud = false };
        g.Begin(false, SleepDiff.Easy, new[] { key }, null, 7);
        double now = 1000; int n = 0; string last = "";
        for (double t = 0; t < secs + 3; t += 1 / 30.0, now += 33.33)
        {
            bool up = t > 1 && t < secs + 1; double c = g.G.Sq[0].C;
            g.G.Held = up; g.G.Sq[0].C = Math.Max(0, Math.Min(1, c + (up ? -1 : 1) / 30.0 / (up ? 0.2 : 0.7)));
            var pc = g.Frame(now); SyncRigs(pc); RigHost.Frame(33.33);
            if (g.TestMove(0) != last) { last = g.TestMove(0); Console.WriteLine($"  {t:0.0} s {(last == "" ? "bouncing" : last)}"); }
            File.WriteAllText(Path.Combine(dir, $"f-{n++:0000}.svg"), Compose(pc, W, H));
        }
        Console.WriteLine($"solo: {n} frames"); return 0;
    }

    // a night on its own from the front, close: `every` frames of 30 a second from `from` s to `to` s; the pillow checked
    static int PartyMoves(string dir, string key)
    {
        BootRig(); Directory.CreateDirectory(dir);
        foreach (var f in Directory.GetFiles(dir, "f-*.svg")) File.Delete(f);
        int n = 0; ResetRigs();
        var g = new SleepPlay(W, H) { RulesOff = true, ShowHud = false }; double now = 1000;
        g.Begin(false, SleepDiff.Easy, new[] { key }, null, 7);
        for (int k = 0; k < 640; k++, now += 33.33)
        {
            bool up = k >= 30; double c = g.G.Sq[0].C;
            g.G.Held = up; g.G.Sq[0].C = Math.Max(0, Math.Min(1, c + (up ? -1 : 1) / 30.0 / (up ? 0.2 : 0.7)));
            var pc = g.Frame(now); SyncRigs(pc); RigHost.Frame(33.33);
            string m = g.TestMove(0);
            if (k >= 30 && (m != "dance" ? k % 4 == 0 : k % 34 == 0)) File.WriteAllText(Path.Combine(dir, $"f-{n++:0000}.svg"), Compose(pc, W, H));
        }
        Console.WriteLine($"moves: {n} frames"); return 0;
    }

    static string[] AllKeys()
    {
        using var gz = new System.IO.Compression.GZipStream(File.OpenRead(Path.Combine(Res, "Rig/files.bytes")), System.IO.Compression.CompressionMode.Decompress);
        return System.Text.Json.Nodes.JsonNode.Parse(gz).AsObject().Select(k => k.Key.Split('/')).Where(p => p[0] == "export").Select(p => p[2]).Where(k => k != "mamapaws").Distinct().ToArray();
    }

    // a night on its own by the real rules, the finger down and up at random (long, short, very fast): one pillow in every frame,
    // never two, never none, and never a jump
    static int PillowOne(string keysArg)
    {
        BootRig(); int bad = 0; var keys = keysArg != null ? keysArg.Split(',') : AllKeys();
        foreach (var key in keys)
        {
            ResetRigs(); double now = 1000; var rnd = new Random(key.Length * 31 + key[0]); int none = 0, two = 0, frames = 0, scares = 0; long bytes = 0; double big = 0; string where = "";
            (bool d, double x, double y, bool h, double hx, double hy, bool held) q = default; bool have = false, hold = false; double left = 0;
            for (int night = 0; night < 2; night++)
            {
                var g = new SleepPlay(W, H) { ShowHud = false, RulesOff = night == 0 }; g.Begin(false, SleepDiff.Easy, new[] { key }, null, 7 + night); have = false; g.Frame(now);
                for (int f = 0; f < 560 && g.G.Over == null; f++, now += 33.33)
                {
                    left -= 1 / 30.0; if (left <= 0) { hold = !hold; double r = rnd.NextDouble(); left = r < 0.35 ? 0.05 + rnd.NextDouble() * 0.3 : r < 0.6 ? 0.5 + rnd.NextDouble() * 2 : hold ? 3 + rnd.NextDouble() * 12 : 1; }
                    if (night == 0) g.G.Held = hold; else g.Hold = hold; if (g.G.Freeze > 0) scares++; if (night == 0) { double c = g.G.Sq[0].C; g.G.Sq[0].C = Math.Max(0, Math.Min(1, c + (hold ? -1 : 1) / 30.0 / (hold ? 0.2 : 0.7))); }
                    long m0 = GC.GetAllocatedBytesForCurrentThread(); var pc = g.Frame(now); long m1 = GC.GetAllocatedBytesForCurrentThread() - m0; bytes += m1; SyncRigs(pc);
                    // (HasG: what the rig showed as of the last step; the loose one of this frame goes with it)
                    var p = g.TestPillow(); RigHost.Frame(33.33); frames++;
                    if (have)
                    {
                        bool rig = p.Item4;
                        if (q.d && rig && Math.Abs(q.x - p.Item5) + Math.Abs(q.y - p.Item6) > 30) two++; if (!q.d && !rig) none++;
                        double px = q.d ? q.x : p.Item5, py = q.d ? q.y : p.Item6, nx = p.Item1 ? p.Item2 : p.Item5, ny = p.Item1 ? p.Item3 : p.Item6, dist = Math.Sqrt((nx - px) * (nx - px) + (ny - py) * (ny - py));
                        if (dist > big) { big = dist; where = $"night {night} frame {f} {g.TestMove(0)} {(q.d ? "loose" : "held")}>{(p.Item1 ? "loose" : "held")} {px:0},{py:0} > {nx:0},{ny:0}"; }
                    }
                    q = p; have = true;
                }
            }
            bool ok = none == 0 && two == 0 && big < 60; if (!ok) bad++;
            Console.WriteLine($"  {(ok ? "ok " : "BAD")} {key,-14} {frames} frames ({scares} caught), none {none}, two {two}, biggest step {big:0} ({where}), {bytes / Math.Max(1, frames)} bytes a frame");
        }
        Console.WriteLine(bad == 0 ? "pillow ok" : bad + " BAD"); return bad == 0 ? 0 : 1;
    }

    // the bed with one to six in it, a pillow each: asleep, then up
    static int Counts(string dir, string keysArg)
    {
        BootRig(); Directory.CreateDirectory(dir); var keys = keysArg.Split(',');
        for (int n = 1; n <= 6; n++)
        {
            ResetRigs(); double now = 1000; var g = new SleepPlay(W, H) { RulesOff = true, ShowHud = false }; g.Begin(false, SleepDiff.Easy, keys.Take(n).ToArray(), null, 7);
            for (int f = 0; f <= 60; f++, now += 33.33)
            {
                bool up = f > 40; g.G.Held = up; foreach (var q in g.G.Sq) q.C = Math.Max(0, Math.Min(1, q.C + (up ? -5 : 1) / 30.0));
                var pc = g.Frame(now); SyncRigs(pc); RigHost.Frame(33.33);
                if (f == 38 || f == 58) File.WriteAllText(Path.Combine(dir, $"f-{(n - 1) * 2 + (f == 58 ? 1 : 0):0000}.svg"), Compose(pc, W, H));
            }
        }
        return 0;
    }

    // broken off with the pillow in its paws: let go in a throw (row one), a parent at the door while it holds it (row two)
    static int Breaks(string dir, string key)
    {
        BootRig(); Directory.CreateDirectory(dir); int n = 0;
        for (int row = 0; row < 2; row++)
        {
            ResetRigs(); double now = 1000; var g = new SleepPlay(W, H) { RulesOff = true, ShowHud = false }; g.Begin(false, SleepDiff.Easy, new[] { key }, null, 7);
            int from = -1;
            for (int f = 0; f < 400 && n < 10 * (row + 1); f++, now += 33.33)
            {
                bool at = g.TestMove(0) == "throw"; if (from < 0 && at) from = f + (row == 0 ? 20 : 6);
                bool up = f > 30 && (row == 1 || from < 0 || f < from); g.G.Held = up; var q = g.G.Sq[0]; q.C = Math.Max(0, Math.Min(1, q.C + (up ? -5 : 1.4) / 30.0));
                if (row == 1 && from > 0 && f >= from) g.G.Freeze = Math.Max(1, 2100 - (f - from) * 33.33);
                var pc = g.Frame(now); SyncRigs(pc); RigHost.Frame(33.33);
                if (from > 0 && f >= from - 1 && (f - from + 1) % 3 == 0) File.WriteAllText(Path.Combine(dir, $"f-{n++:0000}.svg"), Compose(pc, W, H));
            }
        }
        return 0;
    }

    // the squad's fight, a row a move: waiting, then every move by itself, twelve moments of each (key: whose; the other: Mittens)
    static int Fight(string dir, string key)
    {
        BootRig(); Directory.CreateDirectory(dir); foreach (var f in Directory.GetFiles(dir, "f-*.svg")) File.Delete(f);
        int n = 0; ResetRigs(); double now = 1000;
        var g = new SleepPlay(W, H) { RulesOff = true, ShowHud = false, DirectorOff = true }; g.Begin(false, SleepDiff.Easy, new[] { key, "mittens" }, null, 7);
        List<SquishSquad.Ui.Screens.ScreenPiece> Go() { now += 33.33; var pc = g.Frame(now); SyncRigs(pc); RigHost.Frame(33.33); return pc; }
        for (int f = 0; f < 30; f++) Go();
        g.G.Held = true; foreach (var q in g.G.Sq) q.C = 0;
        for (int f = 0; f < 30; f++) Go();
        foreach (var (m, step) in new[] { ("", 3), ("swing", 2), ("slam", 3), ("toss", 3), ("whirl", 3), ("bump", 3), ("stagger", 2), ("plop", 3), ("reel", 2), ("duck", 2), ("laugh", 3) })
        {
            if (m != "") g.Force(0, m, m is "stagger" or "plop" or "reel" ? -1 : 1, m is "swing" or "slam" or "toss" or "whirl" or "bump" ? 1 : -1);
            for (int f = 0; f < 12 * step; f++) { var pc = Go(); if (f % step == 0) File.WriteAllText(Path.Combine(dir, $"f-{n++:0000}.svg"), Compose(pc, W, H)); }
            for (int f = 0; f < 12; f++) Go();
        }
        return 0;
    }

    // the squad's own fight by chance, two to six of them: the biggest step a body or a held pillow takes in a frame at 60 a second
    // (stage px; from paw to paw apart: frames right after a move begins), a pillow in everyone's paw, bytes a frame
    static int Squad(string keysArg, int seed)
    {
        BootRig(); var all = keysArg.Split(',');
        for (int n = 2; n <= Math.Min(6, all.Length); n++)
        {
            ResetRigs(); double now = 1000; var g = new SleepPlay(W, H) { RulesOff = true, ShowHud = false }; g.Begin(false, SleepDiff.Easy, all.Take(n).ToArray(), null, seed);
            g.G.Held = true; foreach (var q in g.G.Sq) q.C = 0;
            var cr = (System.Collections.IList)g.GetType().GetField("_cr", Any).GetValue(g); object F(object o, string f) => o.GetType().GetField(f, Any).GetValue(o); double D(object o, string f) => Convert.ToDouble(F(o, f));
            var was = new (double x, double y, double r)[n]; double body = 0, turn = 0, far = 0; string wb = ""; int none = 0, frames = 0; long bytes = 0; var moves = new HashSet<string>();
            for (int f = 0; f < 1500; f++, now += 1000 / 60.0)
            {
                long m0 = GC.GetAllocatedBytesForCurrentThread(); var pc = g.Frame(now); bytes += GC.GetAllocatedBytesForCurrentThread() - m0; frames++; SyncRigs(pc); RigHost.Frame(1000 / 60.0);
                for (int i = 0; i < n; i++)
                {
                    var c = cr[i]; double x = D(c, "Wx"), y = D(c, "Wy"), r = D(c, "Wr"); string mv = g.TestMove(i); moves.Add(mv);
                    if (f > 40)
                    {
                        double d = Math.Sqrt((x - was[i].x) * (x - was[i].x) + (y - was[i].y) * (y - was[i].y)), a = Math.Abs(r - was[i].r);
                        if (d > body) { body = d; wb = $"{mv} at {D(c, "MT"):0.00} s"; } if (a > turn) turn = a;
                        var L = F(c, "Link"); if (!(bool)F(L, "HasG")) { if (mv != "toss") none++; }
                        else far = Math.Max(far, Math.Min(Math.Abs(D(L, "GcX") - D(L, "LX")) + Math.Abs(D(L, "GcY") - D(L, "LY")), Math.Abs(D(L, "GcX") - D(L, "RX")) + Math.Abs(D(L, "GcY") - D(L, "RY"))));
                    }
                    was[i] = (x, y, r);
                }
            }
            Console.WriteLine($"  {n}: body {body:0.0} px a frame ({wb}), turn {turn:0.0} deg, no pillow {none}, bytes {bytes / frames}, pillow's middle to its paw at most {far:0} (of 100), moves {string.Join(" ", moves)}");
        }
        return 0;
    }

    // a night together, for a video: up and fighting, 30 frames a second
    static int Party(string dir, string keysArg, double seconds)
    {
        BootRig(); Directory.CreateDirectory(dir); foreach (var f in Directory.GetFiles(dir, "f-*.svg")) File.Delete(f);
        ResetRigs(); double now = 1000; var g = new SleepPlay(W, H) { RulesOff = true, ShowHud = false }; g.Begin(false, SleepDiff.Easy, keysArg.Split(','), null, 11);
        for (int f = 0; f < seconds * 30 + 30; f++, now += 1000 / 30.0)
        {
            bool up = f > 50; g.G.Held = up; foreach (var q in g.G.Sq) q.C = Math.Max(0, Math.Min(1, up ? q.C - 5 / 30.0 : 1));
            var pc = g.Frame(now); SyncRigs(pc); RigHost.Frame(1000 / 30.0);
            if (f >= 30) File.WriteAllText(Path.Combine(dir, $"f-{f - 30:0000}.svg"), Compose(pc, W, H));
        }
        return 0;
    }
}
