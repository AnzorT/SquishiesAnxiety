// `minute <dir> [seconds]`: Bubble Scrub from the press on its card, a frame every 1/30 s (f00000.svg...): BATHROOM GAMES at
// rest 1 s, the press, WHO NEEDS A BATH?, HOW TO PLAY as on its first time, BATH TIME, and a careful player's own touches
// (BathFlowView.Down / Move / Up): the tool the line asks for, rubbed on the dirt, the rinse, the next squishy.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using SquishSquad.Anim;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Bath;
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
        BootRig(); Clear(dir);
        Card.LoadXml = n => File.ReadAllText(Path.Combine(Res, "Cards", n + ".xml"));
        var seen = new HashSet<string>(); HowToOverlay.WasSeen = k => seen.Contains(k); HowToOverlay.MarkSeen = k => seen.Add(k);
        string rec = ""; var cl = new Dictionary<string, double>(Cl);
        var m = new Film { Dir = dir, Max = (int)(seconds * 30) }; m.Tk = new Ticker(m.Now); Ticker.Default = m.Tk;
        var v = new BathFlowView(W, H, Owned, () => m.Now)
        {
            Clean = k => cl.TryGetValue(k, out var c) ? c : 50, SetClean = (k, c) => cl[k] = c, StillSize = StillSizeOf,
            LoadRecord = () => rec, SaveRecord = s => rec = s, Tier = 3, Tub = 3,
        };
        m.V = v; v.Open(BathFlowView.Page.Games); var g = v.Play;
        m.Draw = () =>
        {
            var p = v.Pieces(); SyncRigs(p); RigHost.Frame(Film.Dt);
            g.ReadPoints(BathRigPoints.Read, BathRigPoints.Rest, BathRigPoints.HideShadow);
            return Compose(Solids(p), W, H);
        };
        (double x, double y) Scr(double sx, double sy) => ((sx + Num(g, "_cam")) * Num(g, "_k") + Num(g, "_ox"), sy * Num(g, "_k") + Num(g, "_oy"));
        void Tool(string id)
        {
            int i = BathArt.ToolIndex(id);
            double y = (double)typeof(BathPlay).GetMethod("ToolY", Any).Invoke(null, new object[] { i });
            var b = (Affine)typeof(BathPlay).GetMethod("Hud", Any).Invoke(g, new object[] { 1104.0, y, false });
            m.Tap(b.E, b.F, 8); if (g.Tool != id) throw new Exception("the tool " + id + " wasn't taken");
        }
        try
        {
            m.FirstTap(v.BoxOf("card").Value);
            m.HowTo(v.Help); m.Run(1100);
            while (true)
            {
                if (v.Now == BathFlowView.Page.Pick) { m.Say("picked: " + string.Join(", ", g.Picks)); m.Tap(v.BoxOf("go")); m.Say("BATH TIME"); }
                while (v.Now == BathFlowView.Page.Play)
                {
                    var (kind, tool) = g.TestJob(); var (cx, cy, cs) = g.TestCur();
                    if (g.TestClock.temp < 45 && Num(g, "_tempK") > 0) { var t = Scr(328, 312); m.Tap(t.x, t.y); continue; }
                    if (kind == null || cs <= 0) { m.Step(); continue; }
                    if (g.Tool != tool) { m.Run(200); Tool(tool); }
                    if (kind == "foam")
                    {
                        (double x, double y) At(int f) { var (x, y, s) = g.TestCur(); return Scr(x + Math.Sin(f * 0.2) * s * 0.34, y - s * (0.9 + 0.25 * Math.Sin(f * 0.1))); }
                        var a = At(0); m.Go(a.x, a.y, 7); m.Down(a.x, a.y);
                        for (int f = 0; f < 400 && g.TestRinse && g.TestCur().s > 0; f++) { a = At(f); m.Move(a.x, a.y); m.Step(); }
                        m.Up(); m.Off(); m.Say("rinsed");
                        continue;
                    }
                    List<(string kind, double x, double y, double hp)> Left() => g.TestSpots().Where(s => s.kind == kind && s.hp > 0).ToList();
                    var l = Left(); if (l.Count == 0) { m.Step(); continue; }
                    var p0 = Scr(l[0].x, l[0].y); m.Go(p0.x, p0.y, 7); m.Down(p0.x, p0.y);
                    double px = l[0].x, py = l[0].y;
                    for (int f = 0; f < 400 && (l = Left()).Count > 0; f++)
                    {
                        px += (l[0].x - px) * 0.35; py += (l[0].y - py) * 0.35;
                        var q = Scr(px + Math.Sin(f * 0.62) * 17, py + Math.Cos(f * 0.9) * 6); m.Move(q.x, q.y); m.Step();
                    }
                    m.Up(); m.Say(kind + " clean");
                }
                if (v.Now == BathFlowView.Page.Result) { m.Off(); m.Say("All clean!"); m.Run(4200); m.Tap(v.BoxOf("done")); m.Run(1500); }
            }
        }
        catch (FilmOver) { }
        Console.WriteLine($"minute: {m.N} frames, page {v.Now}, cleaned {g.Cleaned} in this bath, baths finished {v.Baths}; clean: {string.Join(", ", cl.Select(k => k.Key + " " + k.Value.ToString("0")))}");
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
