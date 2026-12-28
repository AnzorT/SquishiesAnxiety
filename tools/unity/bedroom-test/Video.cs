// `minute <dir> [seconds]`: Shh! Sleepover from the press on its card, a frame every 1/30 s (f00000.svg...): BEDROOM GAMES at
// rest 1 s, the press, WHO'S SLEEPING OVER?, the hub, PICK A DIFFICULTY, the night's card, and nights played by a careful
// player's own touches (SleepFlowView.Down / Up; BLITZ=1: Blitz's nights): holds, lets go a moment after the handle turns, taps the lamp and clock.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using SquishSquad.Anim;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Sleep;
using SquishSquad.Games.Shared;
using SquishSquad.Screens;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

static partial class Program
{
    static int Minute(string dir, double seconds)
    {
        BootRig(); Clear(dir); ResetRigs();
        Card.LoadXml = n => File.ReadAllText(Path.Combine(Res, "Cards", n + ".xml"));
        string rec = ""; var en = new Dictionary<string, double> { ["mittens"] = 42, ["bao"] = 55, ["mallow"] = 38, ["frybo"] = 71, ["biscuit"] = 64, ["poppy"] = 83 };
        var m = new Film { Dir = dir, Max = (int)(seconds * 30) }; m.Tk = new Ticker(m.Now); Ticker.Default = m.Tk;
        int coins = 0;
        var v = new SleepFlowView(W, H, en.Keys.ToArray(), () => m.Now)
        {
            Energy = k => en[k], Unlocked = true, Cap = 3, LoadRecord = () => rec, SaveRecord = s => rec = s, Coins = n => coins += n,
            Rested = (keys, gain) => { foreach (var k in keys) en[k] = Math.Min(100, en[k] + gain); },
        };
        m.V = v; v.Open(SleepFlowView.Page.Games);
        m.Draw = () => { var p = v.Pieces(); SyncRigs(p); RigHost.Frame(Film.Dt); return Compose(Solids(p), W, H); };
        try
        {
            m.FirstTap(v.BoxOf("card").Value); m.Run(1100);
            foreach (var k in new[] { "mittens", "mallow", "bao" }) if (!v.Picked.Contains(k)) { m.Tap(v.BoxOf("tile:" + k)); m.Run(150); }
            m.Run(500); m.Say("sleeping over: " + string.Join(", ", v.Picked)); m.Tap(v.BoxOf("go"));
            // (BLITZ=1: Blitz Mode, the nights back to back)
            if (Environment.GetEnvironmentVariable("BLITZ") == "1") { m.Run(1300); m.Tap(v.BoxOf("blitz")); }
            else { m.Run(1300); m.Tap(v.BoxOf("regular")); m.Run(1100); m.Tap(v.BoxOf("easy")); }
            while (true)
            {
                m.Run(3200); m.Tap(v.BoxOf("play")); var g = v.Game; m.Say($"PLAY: {g.Diff}"); m.Run(500);
                double hx = W * 0.5, hy = H * 0.9; int wait = 0; bool held = false;
                (double, double) St(double x, double y) => (x * Num(g, "_k") + Num(g, "_ox"), y * Num(g, "_k") + Num(g, "_oy"));
                void Let() { if (held) { m.Up(); held = false; } }
                while (v.Now == SleepFlowView.Page.Play)
                {
                    var G = g.G; var V = G.V;
                    // (what a careful player does, seen React frames late when it has to let go)
                    bool want = G.Freeze <= 0 && !(V != null && (V.Kind == "mama" || V.Kind == "tease" || V.Kind == "alarm") && (V.Ph == "handle" || V.Ph == "open" || V.Ph == "linger" || (V.Ph == "stop" && V.U > 200)));
                    if (G.Lamp || G.Ring > 0) { Let(); var (tx, ty) = G.Lamp ? St(310, 250) : St(352, 270); m.Tap(tx, ty, 5); continue; }
                    if (want && !held) { m.Go(hx, hy, 3); m.Down(hx, hy); held = true; wait = 0; }
                    else if (!want && held) { if (++wait > 4) { Let(); m.Off(); } }
                    else wait = 0;
                    m.Step();
                }
                held = false; m.Up(); m.Off();
                var o = v.Game.G; m.Say($"the night's over: {o.Over}, {v.Stars} stars, score {o.Score()}, perfect {o.St.Perfect}, close {o.St.Close}, safe {o.St.Safe}, caught {o.St.Caught}");
                m.Run(4500); bool up = v.Stars > 0 && v.BoxOf("harder").HasValue; m.Tap(up ? v.BoxOf("harder") : v.BoxOf("again"));
            }
        }
        catch (FilmOver) { }
        var e = v.Game?.G;
        Console.WriteLine($"minute: {m.N} frames, page {v.Now}" + (e == null ? "" : $", {v.Game.Diff}: hearts {e.Hearts}, score {e.Score()}, perfect {e.St.Perfect}, close {e.St.Close}, safe {e.St.Safe}, caught {e.St.Caught}"));
        return 0;
    }

    // ---- the film: 30 frames a second, <dir>/f00000.svg..., the finger drawn where it touches (a white circle)
    sealed class FilmOver : Exception { }
    sealed class Film
    {
        public const double Dt = 1000.0 / 30;
        public string Dir; public int N, Max; public double Now = 1000; public Ticker Tk;
        public IScreenView V; public Func<string> Draw;   // (steps the view and the rig, gives the frame's SVG)
        public double Fx, Fy; double _o, _r = 26; bool _down, _near;
        public List<string> Log = new List<string>();
        public void Say(string s) { var t = $"{N / 30.0 - 1:0.0} s  {s}"; Log.Add(t); Console.WriteLine("  " + t); }
        public void Step()
        {
            if (N >= Max) throw new FilmOver();
            Now += Dt; Tk.Tick(Now);
            var svg = Draw();
            _o += ((_near || _down ? 1 : 0) - _o) * 0.35; _r += ((_down ? 18 : 26) - _r) * 0.5;
            if (_o > 0.03)
            {
                string I(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);
                int e = svg.LastIndexOf("</svg>", StringComparison.Ordinal);
                svg = svg.Substring(0, e) + $"<circle cx=\"{I(Fx)}\" cy=\"{I(Fy)}\" r=\"{I(_r)}\" fill=\"#ffffff\" fill-opacity=\"{I(0.5 * _o)}\" stroke=\"#3a2a4a\" stroke-opacity=\"{I(0.55 * _o)}\" stroke-width=\"2\"/></svg>";
            }
            File.WriteAllText(Path.Combine(Dir, $"f{N:00000}.svg"), svg); N++;
        }
        public void Run(double ms) { for (double t = 0; t < ms - 1; t += Dt) Step(); }
        public void Near(double x, double y) { if (_o < 0.1) { Fx = x; Fy = y; } _near = true; }
        // the finger to a point in the air, eased
        public void Go(double x, double y, int frames)
        {
            if (_o < 0.1) { Fx = x; Fy = y; _near = true; for (int i = 0; i < 5; i++) Step(); return; }
            double x0 = Fx, y0 = Fy; _near = true;
            for (int i = 1; i <= frames; i++) { double u = (double)i / frames, e = u * u * (3 - 2 * u); Fx = x0 + (x - x0) * e; Fy = y0 + (y - y0) * e; Step(); }
        }
        public void Down(double x, double y) { Fx = x; Fy = y; _down = _near = true; V.Down((float)x, (float)y); }
        public void Move(double x, double y) { Fx = x; Fy = y; V.Move((float)x, (float)y); }
        public void Up() { V.Up((float)Fx, (float)Fy); _down = false; }
        public void Off() { _near = false; }
        public void Tap(double x, double y, int go = 7) { Go(x, y, go); Down(x, y); for (int i = 0; i < 4; i++) Step(); Up(); Off(); Step(); }
        public void Tap((float x, float y, float w, float h)? b) { if (!b.HasValue) throw new Exception("nothing to tap at " + N); var c = b.Value; Tap(c.x + c.w / 2, c.y + c.h / 2); }
        /// <summary>The first press, exactly 1 s in: the finger comes down from 0.82 s.</summary>
        public void FirstTap((float x, float y, float w, float h) c)
        {
            double x = c.x + c.w / 2, y = c.y + c.h * 0.62;
            while (N < 24) Step();
            Near(x, y); while (N < 28) Step();
            Down(x, y); while (N < 31) Step();
            Up(); Off(); Say("the card pressed");
        }
        // HOW TO PLAY up by itself: read, its pages turned, GOT IT!
        public void HowTo(HowToOverlay h, double read = 2300)
        {
            for (int i = 0; i < 12 && !h.Open; i++) Step();
            if (!h.Open) return;
            Say("HOW TO PLAY"); Run(read);
            var st = System.Linq.Enumerable.FirstOrDefault(System.Linq.Enumerable.OfType<HowToSteps>(h.Card.Items));
            void Btn(CardButton b) { var p = b.Face.Transform.Apply(new Vec2(b.W / 2, b.H / 2)); Tap(p.X, p.Y); }
            for (int k = 1; st != null && k < st.Pages; k++) { Btn(System.Linq.Enumerable.ToList(st.Buttons)[1]); Run(1700); }
            foreach (var b in h.Card.Buttons) if (b.Look != null && b.Look.Label == "GOT IT!") { Btn(b); break; }
            Say("GOT IT!"); Run(350);
        }
    }
    // (a solid piece, HOW TO PLAY's dim: this harness's Compose draws only markup and pictures)
    static List<ScreenPiece> Solids(List<ScreenPiece> l)
    {
        var o = new List<ScreenPiece>(l.Count);
        foreach (var p in l) o.Add(p.Solid == null || p.Svg != null ? p : new ScreenPiece { Id = p.Id, Svg = $"<svg xmlns=\"http://www.w3.org/2000/svg\"><rect width=\"{p.W.ToString(CultureInfo.InvariantCulture)}\" height=\"{p.H.ToString(CultureInfo.InvariantCulture)}\" fill=\"{p.Solid}\"/></svg>", W = p.W, H = p.H, Transform = p.Transform, Opacity = p.Opacity, Clip = p.Clip });
        return o;
    }
    static void Clear(string dir) { Directory.CreateDirectory(dir); foreach (var f in Directory.GetFiles(dir, "f*.svg")) File.Delete(f); }
    static readonly System.Reflection.BindingFlags Any = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static;
    static double Num(object o, string f) => Convert.ToDouble(o.GetType().GetField(f, Any).GetValue(o));
}
