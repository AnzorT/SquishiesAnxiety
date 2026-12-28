// The squad's hands on the quilt, and the party of one (2026-12-28), as frames.mjs draws them (<dir>/f-NNNN.svg):
//   dotnet run -c Release --project tools/unity/bedroom-test -- beds <dir> [keys]    every creature in bed, six at a time (or
//        `keys`): its hands' colour printed; checks: each has one, its own arms drawn while it's up and none in bed
//   dotnet run -c Release --project tools/unity/bedroom-test -- solo <dir> [key] [seconds]  a night on its own: the finger down
//        for `seconds`, let go, down again: 30 fps; prints the moves it made
//   dotnet run -c Release --project tools/unity/bedroom-test -- moves <dir> [key]    each party move, eight moments of it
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

    static int PartyMoves(string dir, string key)
    {
        BootRig(); Directory.CreateDirectory(dir);
        foreach (var f in Directory.GetFiles(dir, "f-*.svg")) File.Delete(f);
        int n = 0;
        foreach (var (move, dur) in new[] { ("guitar", 2.6), ("dance", 2.6), ("waltz", 2.8), ("flip", 1.15), ("juggle", 1.6) })
        {
            ResetRigs();
            var g = new SleepPlay(W, H) { RulesOff = true, ShowHud = false, DirectorOff = true }; double now = 1000;
            g.Begin(false, SleepDiff.Easy, new[] { key }, null, 7);
            g.G.Held = true; g.G.Sq[0].C = 0;
            List<SquishSquad.Ui.Screens.ScreenPiece> pc = null;
            void Run(double s) { for (double t = 0; t < s; t += 0.016, now += 16) { pc = g.Frame(now); SyncRigs(pc); RigHost.Frame(16); } }
            Run(1); g.Force(0, move, 1, -1);
            for (int i = 0; i < 8; i++) { Run(dur / 8.6); File.WriteAllText(Path.Combine(dir, $"f-{n++:0000}.svg"), Compose(pc, W, H)); }
        }
        return 0;
    }
}
