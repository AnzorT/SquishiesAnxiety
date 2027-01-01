// A minute of Air Hockey as Unity draws it, 30 frames a second (tools/unity/videos/render.mjs): the first card, HOW TO PLAY
// opened and closed, PLAY, a match against Mittens played through the screen's own touches (Down / Move) by a simple
// player: behind the puck, then through it at the far goal; back in front of its own goal when the puck is away.
//   dotnet run -c Release --project tools/unity/club-hockey-test -- video <dir> [seconds] [seed] [rival: straight into the match]
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Club.Hockey;

static partial class Program
{
    static int Video(string dir, double seconds, int seed, string rival = null)
    {
        BootRig(); Directory.CreateDirectory(dir);
        double now = 1000; string rec = ""; int coins = 0;
        var v = new HockeyFlowView(W, H, new[] { "mittens", "pina", "frybo", "kiwi", "bao" }, () => now) { StillSize = StillSizeOf, LoadRecord = () => rec, SaveRecord = s => rec = s, Coins = c => coins += c };
        var g = v.Play; var sim = g.Sim; g.TestDt = 1.0 / 60;
        var rnd = new Random(seed); sim.Rnd = () => rnd.NextDouble();
        double P(object o, string n) => Convert.ToDouble(o.GetType().GetField(n, BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static).GetValue(o));
        double gox = P(g, "_ox"), goy = P(g, "_oy"), gk = P(g, "_k");
        // the cards' stage px -> dp: read off the view's own mapping (InStage's inverse)
        double vk = P(v, "_kh"), vox = P(v, "_x0"), voy = P(v, "_y0");
        double fx = 0, fy = 0, fo = 0; bool held = false;
        void Down(double x, double y) { fx = x; fy = y; held = true; v.Down((float)x, (float)y); }
        void Up() { held = false; v.Up((float)fx, (float)fy); }
        void Move(double x, double y) { fx = x; fy = y; v.Move((float)x, (float)y); }
        IEnumerable Wait(double ms) { for (double t = 0; t < ms; t += 1000 / 60.0) yield return null; }
        IEnumerable Tap(double sx, double sy) { Down(vox + sx * vk, voy + sy * vk); foreach (var _ in Wait(140)) yield return null; Up(); }
        // where on the table the finger is, eased as a hand moves
        double tx = 110, ty = 300, hx = 110, hy = 300, aim = 300; int aimed = -1;
        IEnumerable Match()
        {
            while (sim.Now == HockeySim.St.Menu) yield return null;
            while (v.Now == HockeyFlowView.Page.Play)
            {
                var p = sim.Puck; const double Reach = HockeySim.PR + HockeySim.MR;
                if (sim.Now == HockeySim.St.Play && sim.PuckShow && p.X < 512)
                {
                    if (aimed != sim.Sc[0] + sim.Sc[1] || rnd.NextDouble() < 0.02) { aimed = sim.Sc[0] + sim.Sc[1]; aim = 300 + (rnd.NextDouble() - 0.5) * 150; }
                    double dx = 1000 - p.X, dy = aim - p.Y, d = Math.Sqrt(dx * dx + dy * dy); dx /= d; dy /= d;
                    double rx = p.X - sim.Me.X, ry = p.Y - sim.Me.Y, rd = Math.Max(1, Math.Sqrt(rx * rx + ry * ry));
                    double fast = -p.Vx;
                    if (fast > 420) { double t = Math.Max(0, (p.X - 130) / fast), y = p.Y + p.Vy * t; y = ((y % 1200) + 1200) % 1200; if (y > 600) y = 1200 - y; tx = 120; ty = Math.Max(180, Math.Min(420, y)); }
                    else if ((rx * dx + ry * dy) / rd > 0.9) { tx = p.X + dx * 70; ty = p.Y + dy * 70; }                                  // through it
                    else if (rx < 10) { tx = p.X - Reach - 40; ty = p.Y + (p.Y < 300 ? 70 : -70); }                                      // round behind it
                    else { tx = p.X - dx * (Reach + 26); ty = p.Y - dy * (Reach + 26); }
                }
                else { tx = 130; ty = 300 + (p.Y - 300) * 0.35; }
                double sp = 1500 / 60.0, mx = tx - hx, my = ty - hy, md = Math.Sqrt(mx * mx + my * my); double q = md > sp ? sp / md : 0.7; hx += mx * q; hy += my * q;
                hx = Math.Max(27, Math.Min(470, hx)); hy = Math.Max(27, Math.Min(573, hy));
                double dd = hx + HockeyArt.CB, sx = HockeyArt.SX0 + (hy - 300) * HockeyArt.F / dd, sy = HockeyArt.Y0 + HockeyArt.F * HockeyArt.CH / dd;
                double X = gox + sx * gk, Y = goy + sy * gk;
                if (!held) Down(X, Y); else Move(X, Y);
                yield return null;
            }
            if (held) Up();
        }
        IEnumerable Script()
        {
            if (rival != null) { g.PickRival(rival); foreach (var _ in Wait(200)) yield return null; v.TestPlay(); }
            else {
            foreach (var _ in Wait(1700)) yield return null;
            foreach (var _ in Tap(658, 430)) yield return null;               // HOW TO PLAY
            foreach (var _ in Wait(3200)) yield return null;
            double hw = P(v, "_howY"), hh = P(v, "_howH");
            foreach (var _ in Tap(585, hw + hh - 58)) yield return null;       // GOT IT
            foreach (var _ in Wait(700)) yield return null;
            foreach (var _ in Tap(490, 430)) yield return null;               // PLAY
            }
            while (true)
            {
                if (v.Now == HockeyFlowView.Page.Play) { hx = 110; hy = 300; foreach (var _ in Match()) yield return null; }
                foreach (var _ in Wait(4000)) yield return null;
                if (v.Now == HockeyFlowView.Page.End) foreach (var _ in Tap(528, 98.5 + 285)) yield return null;   // PLAY AGAIN
                yield return null;
            }
        }
        var run = Script().GetEnumerator(); int n = 0; var last = "";
        // VSKIP=a-b: those seconds of it left out (a long match's middle); VDRY=1: nothing drawn, its scores only
        var cut = Environment.GetEnvironmentVariable("VSKIP")?.Split('-'); double c0 = cut != null ? double.Parse(cut[0]) : -1, c1 = cut != null ? double.Parse(cut[1]) : -1; bool dry = Environment.GetEnvironmentVariable("VDRY") == "1";
        for (int f = 0; n < seconds * 30; f++)
        {
            now += 1000.0 / 60; run.MoveNext();
            var p = v.Pieces(); SyncRigs(p); g.AfterStep();   // (as Unity: Reach.cs)
            fo = held ? Math.Min(1, fo + 0.2) : Math.Max(0, fo - 0.12);
            bool skip = f / 60.0 >= c0 && f / 60.0 < c1;
            if (f % 2 == 0 && dry) n++;
            else if (f % 2 == 0 && !skip)
            {
                var svg = Compose(p, g.Batches, W, H);
                if (fo > 0) svg = svg.Substring(0, svg.Length - 6) + $"<circle cx=\"{F(fx)}\" cy=\"{F(fy)}\" r=\"18\" fill=\"#ffffff\" fill-opacity=\"{F(0.45 * fo)}\" stroke=\"#3a2a4a\" stroke-opacity=\"{F(0.5 * fo)}\" stroke-width=\"2\"/></svg>";
                File.WriteAllText(Path.Combine(dir, $"f{n++:00000}.svg"), svg);
            }
            if (!dry) RigHost.Frame(1000.0 / 60);
            var s = $"{v.Now} {sim.Now} {sim.Sc[0]}-{sim.Sc[1]}"; if (s != last) { Console.WriteLine($"{f / 60.0:0.0} s: {s}"); last = s; }
        }
        Console.WriteLine($"hockey: {n} frames, {sim.Sc[0]}-{sim.Sc[1]}, coins {coins}");
        return 0;
    }
}
