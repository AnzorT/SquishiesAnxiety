// The prototype's moments in Unity's drawing, for a side-by-side with the web prototype (proto.mjs plays the same
// scenes.json on prototypes/sleepover/index.html): each scene from a night of all five (the prototype's squad in its
// places: duchess, nibbles, mittens, biscuit, bao), the rules held still (SleepPlay.RulesOff) and the moment set by hand
// the way proto.mjs sets it (covers, the hold, Mama's visit, a caught), the director off and the moves started by hand
// (SleepPlay.Force), 16 ms frames; an SVG of the stage every `every` ms: <dir>/unity/<scene>-NNNN.svg (832 x 384 dp).
//   dotnet run -c Release --project tools/unity/bedroom-test -- scenes <dir> [scene,scene]
//   node tools/unity/bedroom-test/proto.mjs <dir> [scene,scene]          (the prototype's: <dir>/proto/<scene>-NNNN.png)
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Sleep;

static partial class Program
{
    static int Scenes(string dir, string[] only)
    {
        BootRig();
        var scenes = JsonNode.Parse(File.ReadAllText(Path.Combine(Repo, "tools/unity/bedroom-test/scenes.json"))).AsArray();
        string[] keys = { "duchess", "nibbles", "mittens", "biscuit", "bao" }; double[] dive = { 460, 320, 240, 380, 640 };
        var outDir = Path.Combine(dir, "unity"); Directory.CreateDirectory(outDir);
        foreach (var sc in scenes)
        {
            string name = (string)sc["name"];
            if (only != null && !only.Contains(name)) continue;
            foreach (var f in Directory.GetFiles(outDir, name + "-*.svg")) File.Delete(f);
            ResetRigs();
            var g = new SleepPlay(W, H) { ShowHud = false, RulesOff = true, DirectorOff = true };
            g.Seed(7);
            // a night of all five ("The Sleepy One", the prototype's LEVELS[3]), its LIGHTS OUT gone, the rigs mounted
            g.Begin(false, SleepDiff.Medium, keys, null, 1234, SleepLevels.At(3, SleepDiff.Medium));
            double now = 1000;
            for (int f = 0; f < 94; f++, now += 16) { var p0 = g.Frame(now); SyncRigs(p0); RigHost.Frame(16); }
            var G = g.G;
            bool hold = (bool)sc["hold"], letgo = !hold;
            G.Held = hold; g.Hold = hold; G.V = null; G.Freeze = 0; G.Events.Clear();
            var covers = sc["covers"].AsArray().Select(v => (double)v).ToArray();
            var hops = sc["hops"]?.AsArray().Select(v => (double)v).ToArray();
            for (int i = 0; i < 5; i++) g.TestPose(i, covers[i], hops != null ? hops[i] : double.NaN);
            var at = sc["at"].AsArray(); int done = 0, shot = 0; double t = 0;
            int ms = (int)sc["ms"], every = (int)sc["every"];
            for (int tt = 0; tt <= ms; tt += 16)
            {
                for (; done < at.Count && (double)at[done][0] <= t; done++)
                {
                    var a = at[done].AsArray(); string what = (string)a[1];
                    if (what == "move") g.Force((int)a[2], (string)a[3], (double)a[4], (int)a[5]);
                    else if (what == "letgo") { letgo = true; G.Held = false; g.Hold = false; }
                    else if (what == "visit")
                    {
                        G.V ??= new SleepVisit { Kind = (string)a[2], Side = 1, N = 3, P = 0, I = 0 };
                        G.V.Kind = (string)a[2]; G.V.Ph = (string)a[3]; G.V.U = 0; G.V.Dur = (double)a[4];
                    }
                    else if (what == "shut") G.Events.Add(new SleepEvent { Type = SleepEvent.Shut });
                    else if (what == "caught") { G.Freeze = 2100; G.Held = false; g.Hold = false; letgo = true; G.Events.Add(new SleepEvent { Type = SleepEvent.Caught, Why = (string)a[2], Key = (string)a[3] }); }
                }
                // the rules, by hand: covers going in (let go) or out (held), the visit's clock, the freeze's
                if (G.Freeze <= 0) for (int i = 0; i < 5; i++) { var q = G.Sq[i]; q.C = letgo ? Math.Min(1, q.C + 16 / dive[i]) : Math.Max(0, q.C - 16 / 170.0); }
                if (G.V != null) G.V.U += 16;
                if (G.Freeze > 0) { G.Freeze = Math.Max(0, G.Freeze - 16); if (G.Freeze <= 0) { foreach (var q in G.Sq) q.C = 1; G.V = null; } }
                t += 16; now += 16;
                var pieces = g.Frame(now);
                SyncRigs(pieces); RigHost.Frame(16);
                if (tt % every < 16)
                {
                    // (SL_ONLY=<piece id>: that piece alone, on white, and where its box is: a measuring aid)
                    var one = Environment.GetEnvironmentVariable("SL_ONLY");
                    var show = one == null ? pieces : pieces.Where(p => p.Id == one).ToList();
                    if (one != null) foreach (var p in show) { var m = p.Transform; Console.WriteLine($"{name}-{shot:0000} {one}: box ({m.E:0.0},{m.F:0.0}) .. ({m.A * 100 + m.C * 100 + m.E:0.0},{m.B * 100 + m.D * 100 + m.F:0.0})"); }
                    File.WriteAllText(Path.Combine(outDir, $"{name}-{shot++:0000}.svg"), Compose(show, W, H, one == null ? "#2b1a3a" : "#fff"));
                }
            }
            Console.WriteLine($"unity {name}: {shot} shots");
        }
        return 0;
    }
}
