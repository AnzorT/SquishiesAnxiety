// A minute of Dance Machine as Unity draws it, 30 frames a second (tools/unity/videos/render.mjs): HOW TO PLAY as it opens
// by itself on the first visit, GOT IT!, SOLO PLAY, MEDIUM, a song danced through the round buttons' own touches (each note
// pressed a little early or late, as a person does, a few not at all), the result.
//   dotnet run -c Release --project tools/unity/club-machine-test -- video <dir> [seconds]
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using SquishSquad.Anim;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Club.Machine;
using SquishSquad.Games.Shared;
using SquishSquad.Vector;

static partial class Program
{
    static int Video(string dir, double seconds)
    {
        BootRig(); Directory.CreateDirectory(dir);
        double Kh = Math.Min(W / 852.0, H / 393.0);
        double Cx(double x) => W / 2 + (x - 426) * Kh; double Cy(double y) => H / 2 + (y - 196.5) * Kh; double Rx(double x) => W - (852 - x) * Kh; double Ty(double y) => y * Kh;
        var tk = new Ticker(100000); Ticker.Default = tk;
        var seen = new HashSet<string>(); HowToOverlay.WasSeen = k => seen.Contains(k); HowToOverlay.MarkSeen = k => seen.Add(k);
        var log = new List<string>();
        var v = new MachineFlowView(W, H, Squad, () => tk.Now) { StillSize = StillSizeOf, Sfx = (k, l) => { }, Synth = _ => { }, Coins = c => log.Add("coins +" + c), Xp = x => log.Add("xp +" + x) };
        v.Song = new ClockSong(() => tk.Now); v.Open();
        var fing = new List<(double x, double y, double o, bool on)>(new (double, double, double, bool)[6]);
        void Touch(int i, double x, double y, bool on) { v.Touch(i, (float)x, (float)y, on); fing[i] = (x, y, on ? 1 : fing[i].o, on); }
        IEnumerable Wait(double ms) { for (double t = 0; t < ms; t += 1000 / 60.0) yield return null; }
        IEnumerable Tap(double x, double y) { Touch(0, x, y, true); foreach (var _ in Wait(140)) yield return null; Touch(0, x, y, false); }
        double[] bs = { 12, 90, 692, 770 };
        double BX(int d) => d < 2 ? (bs[d] + 35) * Kh + (d == 1 ? 12 : 0) : W - (852 - bs[d] - 35) * Kh - (d == 2 ? 12 : 0); double BY = H - (393 - 313 - 35) * Kh;
        var rnd = new Random(11); var plan = new Dictionary<MachineGame.Note, double>(); var up = new double[4];
        double Gauss() => Math.Sqrt(-2 * Math.Log(1 - rnd.NextDouble())) * Math.Cos(2 * Math.PI * rnd.NextDouble());
        void Play()
        {
            double T = v.Song.Time;
            for (int d = 0; d < 4; d++) if (up[d] > 0 && T >= up[d]) { up[d] = 0; Touch(1 + d, BX(d), BY, false); }
            foreach (var n in v.Game.Notes)
            {
                if (!plan.TryGetValue(n, out var at)) plan[n] = at = rnd.NextDouble() < 0.03 ? double.PositiveInfinity : n.T + 0.034 * Gauss();
                if (T < at) continue;
                plan[n] = double.PositiveInfinity;
                if (up[n.L] > 0) Touch(1 + n.L, BX(n.L), BY, false);
                Touch(1 + n.L, BX(n.L), BY, true); up[n.L] = T + 0.09;
            }
        }
        IEnumerable Script()
        {
            foreach (var _ in Wait(3000)) yield return null;
            var b = v.HowTo.Card.Buttons.First(x => x.Look != null && x.Look.Label == "GOT IT!"); var q = b.Face.Transform.Apply(new Vec2(b.W / 2, b.H / 2));
            foreach (var _ in Tap(q.X, q.Y)) yield return null;
            foreach (var _ in Wait(1100)) yield return null;
            foreach (var _ in Tap(Cx(426), Cy(191))) yield return null;       // SOLO PLAY
            foreach (var _ in Wait(1300)) yield return null;
            while (true)
            {
                if (v.Now == MachineFlowView.Page.Solo) foreach (var _ in Tap(Rx(710), Ty(287))) yield return null;   // PLAY (MEDIUM picked)
                while (v.Now == MachineFlowView.Page.Play) { Play(); yield return null; }
                for (int d = 0; d < 4; d++) if (up[d] > 0) { up[d] = 0; Touch(1 + d, BX(d), BY, false); }
                if (v.Now == MachineFlowView.Page.Result)
                {
                    // PLAY AGAIN, where its piece is, after a look at the result
                    foreach (var _ in Wait(4300)) yield return null;
                    var ag = v.Pieces().Find(z => z.Id == "dm r again"); plan.Clear();
                    if (ag != null) { var c = ag.Transform.Apply(new Vec2(ag.W / 2, ag.H / 2)); foreach (var _ in Tap(c.X, c.Y)) yield return null; }
                }
                yield return null;
            }
        }
        var href = new Regex("href=\"(?!#|data:|file:|https?:)([^\"]+)\"");
        var run = Script().GetEnumerator(); int nf = 0; var last = "";
        for (int f = 0; nf < seconds * 30; f++)
        {
            tk.Tick(tk.Now + 1000 / 60.0); run.MoveNext();
            var p = v.Pieces(); SyncRigs(p);
            for (int i = 0; i < 6; i++) { var z = fing[i]; if (!z.on && z.o > 0) fing[i] = (z.x, z.y, Math.Max(0, z.o - 0.12), false); }
            if (f % 2 == 0)
            {
                var svg = href.Replace(Compose(p, W, H), m => PicFile(m.Groups[1].Value) is string s ? $"href=\"{s}\"" : m.Value);
                svg = svg.Substring(0, svg.Length - 6);
                foreach (var z in fing) if (z.o > 0) svg += $"<circle cx=\"{F(z.x)}\" cy=\"{F(z.y)}\" r=\"18\" fill=\"#ffffff\" fill-opacity=\"{F(0.5 * z.o)}\" stroke=\"#3a2a4a\" stroke-opacity=\"{F(0.55 * z.o)}\" stroke-width=\"2\"/>";
                File.WriteAllText(Path.Combine(dir, $"f{nf++:00000}.svg"), svg + "</svg>");
            }
            RigHost.Frame(1000 / 60.0);
            for (int i = 0; i < 2; i++) { var r = v.DancerRig(i); if (r != null && r.Mounted >= 0) RigHost.Gaze(r.Mounted, true, v.GazeX(i), v.GazeY(i)); }
            var st = $"{v.Now} howto {v.HowTo.Open} fever {v.Game.Fever}"; if (st != last || f % 600 == 0) { Console.WriteLine($"{nf / 30.0:0.0} s: {st}, score {v.Game.Score}, combo {v.Game.Combo}, hits {string.Join("/", v.Game.Hits)}"); last = st; }
        }
        Console.WriteLine($"machine: {nf} frames, score {v.Game.Score}, hits {string.Join("/", v.Game.Hits)} (PERFECT/GREAT/OK/MISS); {string.Join(", ", log)}");
        return 0;
    }
}
