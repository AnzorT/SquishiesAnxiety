// The rival's paw on its mallet (2026-12-28, the user: "the enemy player's hand isn't 100% on the hockey joystick", "his head
// suddenly tilts up"): each rival with its mallet led round its half of the table as a match leads it (its corners, the
// goal's mouth, quick hits forward), the paw the rig drew against the knob's top every frame.
//   dotnet run -c Release --project tools/unity/club-hockey-test -- reach <dir> [rivals]
// Prints how far the paw is from the knob (stage px: the middle of the frames, the worst twentieth, the worst), and writes a
// shot of each place (shots.mjs draws them).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Club.Hockey;

static partial class Program
{
    static int Reach(string dir, string only)
    {
        BootRig(); Directory.CreateDirectory(dir); int bad = 0;
        foreach (var rv in HockeyArt.RIV)
        {
            if (only != null && !only.Split(',').Contains(rv.K)) continue;
            double now = 1000; Rigs.Clear();
            var v = new HockeyFlowView(W, H, new[] { "mittens", "pina", "frybo", "kiwi", "bao" }, () => now) { StillSize = StillSizeOf };
            var g = v.Play; var sim = g.Sim; g.TestDt = 1.0 / 60;
            double ox = 700, oy = 300; bool held = false; string shot = null; var err = new List<double>(); var play = new List<double>(); double pitch = 0; bool bot = false; int frame = 0;
            // the body's shake: a jump one way and back the next frame (stage px)
            double x1 = 0, y1 = 0, x2 = 0, y2 = 0; int seen = 0; var shake = new List<double>(); var mal = new List<double>(); var off = new List<double>(); double k1 = 0, k2 = 0;
            void Shake()
            {
                var m = g.RivalPiece.Transform; double s1 = H / 540.0, x = m.E / s1, y = m.F / s1;
                if (++seen > 3) { double a1 = x1 - x2, b1 = x - x1, a2 = y1 - y2, b2 = y - y1; shake.Add(Math.Max(a1 * b1 < 0 ? Math.Min(Math.Abs(a1), Math.Abs(b1)) : 0, a2 * b2 < 0 ? Math.Min(Math.Abs(a2), Math.Abs(b2)) : 0)); }
                off.Add(Math.Sqrt((sim.Op.X - g.OpSeen.X) * (sim.Op.X - g.OpSeen.X) + (sim.Op.Y - g.OpSeen.Y) * (sim.Op.Y - g.OpSeen.Y)));
                { double kx = HockeyArt.SX0 + (g.OpSeen.Y - HockeySim.CY) * HockeyArt.F / (g.OpSeen.X + HockeyArt.CB), a = k1 - k2, b = kx - k1; if (seen > 3) mal.Add(a * b < 0 ? Math.Min(Math.Abs(a), Math.Abs(b)) : 0); k2 = k1; k1 = kx; }
                x2 = x1; y2 = y1; x1 = x; y1 = y;
            }
            void Step()
            {
                now += 1000.0 / 60;
                if (held)
                {
                    // (led there: the match itself stands still)
                    sim.Now = HockeySim.St.Play; sim.PuckShow = true; sim.Puck.X = Math.Max(300, ox - 130); sim.Puck.Y = oy; sim.Puck.Vx = sim.Puck.Vy = 0;
                    double dx = ox - sim.Op.X, dy = oy - sim.Op.Y; sim.Op.X = ox; sim.Op.Y = oy; g.TestOp = (ox, oy, dx * 60, dy * 60);
                }
                if (bot) { Bot(sim, frame); frame++; }
                // (as a frame goes in Unity: the pieces placed, then the step's points read and its numbers handed over, the picture of
                // that step shown, the next step run)
                var p = v.Pieces(); SyncRigs(p); g.AfterStep();
                if (held || bot && sim.Now == HockeySim.St.Play && g.Mit.Grip > 0.97) { (bot ? play : err).Add(g.TestPawOff()); if (bot) Shake(); pitch = Math.Max(pitch, Math.Abs(g.Rig.Ext[HockeyRig.Pitch])); }
                if (shot != null) { File.WriteAllText(Path.Combine(dir, rv.K + "-" + shot + ".svg"), Compose(p, g.Batches, W, H)); shot = null; }
                RigHost.Frame(1000.0 / 60);
            }
            void Run(double ms) { for (double t = 0; t < ms; t += 1000.0 / 60) Step(); }
            v.TestGo(HockeyFlowView.Page.Start); g.PickRival(rv.K); Run(100); v.TestPlay(); Run(3500);
            held = true; ox = 910; oy = 300; Run(700); err.Clear();
            var stops = new (string n, double x, double y, double ms)[] { ("a-home", 910, 300, 500), ("b-left", 880, 130, 420), ("c-right", 880, 470, 520), ("d-hit", 560, 330, 170), ("e-forward", 560, 330, 500), ("f-back", 910, 300, 420), ("g-hit-left", 600, 120, 220), ("h-fwd-left", 600, 120, 400), ("i-fwd-right", 600, 480, 520) };
            foreach (var s in stops)
            {
                double x0 = ox, y0 = oy; int n = (int)(s.ms / (1000.0 / 60)), go = Math.Max(4, Math.Min(n, (int)(Math.Sqrt((s.x - x0) * (s.x - x0) + (s.y - y0) * (s.y - y0)) / 1900 * 60)));
                for (int i = 1; i <= n; i++) { double u = Math.Min(1, i / (double)go); ox = x0 + (s.x - x0) * u; oy = y0 + (s.y - y0) * u; if (i == n) shot = s.n; Step(); }
            }
            // and a match of its own, 25 s (the scripted finger of the other modes)
            held = false; g.TestOp = null; v.TestGo(HockeyFlowView.Page.Start); g.ToMenu(); g.PickRival(rv.K); Run(100); sim.Rnd = Lcg(11); bot = true; v.TestPlay(); Run(25000);
            var e = err.Where(z => !double.IsNaN(z)).OrderBy(z => z).ToList(); var q = play.Where(z => !double.IsNaN(z)).OrderBy(z => z).ToList();
            shake.Sort(); mal.Sort(); off.Sort(); double sh = shake[shake.Count * 99 / 100];
            bool ok = sh <= 1.6 * mal[mal.Count * 99 / 100] + 1.5 && e.Count > 0 && q.Count > 0 && e[e.Count * 95 / 100] <= 6 && q[q.Count * 95 / 100] <= 6 && pitch < 0.3; if (!ok) bad++;
            Console.WriteLine($"  {(ok ? "ok  " : "FAIL")} {rv.K,-8} paw off the knob: middle {e[e.Count / 2]:0.0}, 95 % {e[e.Count * 95 / 100]:0.0}, worst {e[e.Count - 1]:0.0} stage px; in a match {q[q.Count / 2]:0.0}, {q[q.Count * 95 / 100]:0.0}, {q[q.Count - 1]:0.0}; pitch up to {pitch:0.##}; the body's shake 99 % {sh:0.00}, worst {shake[shake.Count - 1]:0.0} (the mallet's own {mal[mal.Count * 99 / 100]:0.00}, {mal[mal.Count - 1]:0.0}; shown off the real one {off[off.Count / 2]:0.0}, 95 % {off[off.Count * 95 / 100]:0.0}, {off[off.Count - 1]:0.0})");
        }
        Console.WriteLine(bad == 0 ? "reach: all ok" : $"reach: {bad} FAILED");
        return bad == 0 ? 0 : 1;
    }

    // the game card's scene (2026-12-28, the user: "the game card also needs a new image with his head facing front and not up"): the
    // match itself at the card's window shape, Mittens going for the puck, face to the front, paw on the mallet; no words on it (the
    // scoreboard, the back button and the name on the sign left out)
    static int Poster(string dir)
    {
        BootRig(); Directory.CreateDirectory(dir); Rigs.Clear();
        const float PH = 540, PW = PH * 1268f / 715f; double now = 1000;
        var v = new HockeyFlowView(PW, PH, new[] { "mittens", "pina", "frybo", "kiwi", "bao" }, () => now) { StillSize = StillSizeOf };
        var g = v.Play; var sim = g.Sim; g.TestDt = 1.0 / 60; bool led = false; List<SquishSquad.Ui.Screens.ScreenPiece> p = null;
        void Run(double ms)
        {
            for (double t = 0; t < ms; t += 1000.0 / 60)
            {
                now += 1000.0 / 60;
                if (led) { sim.Now = HockeySim.St.Play; sim.PuckShow = true; sim.PuckFade = 1; sim.Puck.X = 505; sim.Puck.Y = 215; sim.Puck.Vx = sim.Puck.Vy = 0; sim.GoT = 0; sim.Me.X = 290; sim.Me.Y = 400; sim.Me.Vx = sim.Me.Vy = 0; sim.TgtX = 290; sim.TgtY = 400; }
                p = v.Pieces(); SyncRigs(p); g.AfterStep(); RigHost.Frame(1000.0 / 60);
            }
        }
        v.TestGo(HockeyFlowView.Page.Start); g.PickRival("mittens"); Run(100); v.TestPlay(); Run(3900);
        led = true; g.TestOp = (680, 270, 0, 0); Run(900);
        now += 1000.0 / 60; p = v.Pieces(); SyncRigs(p); g.AfterStep();
        foreach (var q in p) if (q.Id == "hkf back" || q.Id == "hk board" || q.Id.StartsWith("hk mq")) q.Opacity = 0;
        File.WriteAllText(Path.Combine(dir, "hockey.svg"), Compose(p, g.Batches, PW, PH));
        return 0;
    }
}
