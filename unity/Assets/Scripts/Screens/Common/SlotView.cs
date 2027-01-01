// A screen made of kept pieces, for a start-up or a one-off screen (copied out of Settings' Delete account, LeaveView, when the
// start of the game needed the same; 2027-01-01). Made for the phone (OPTIMIZATION.md): Pieces() makes no garbage. Every
// piece is kept by its id with its markup, and made again only when what it shows changes:
//   if (Stale("title", text)) Draw(TitleSvg(text));   Show(x, y, opacity, scale);
// Everything in the Stage's units: SH = 393 high, SW wide, K dp to one. Touches: Hit says what's under (x, y); a button shrinks
// while it's held (Press), and Tap does what it does.
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Screens.Kit;

namespace SquishSquad.Screens
{
    public abstract class SlotView : IScreenView
    {
        public readonly float K, SW, SH;
        /// <summary>The narrowest Stage the start's wood cards fit on (a squarer tablet: everything a little smaller, SH more).</summary>
        protected const float MIN_W = 660;
        protected readonly Ticker _t;
        protected string _pressed;

        /// <summary>`minW`: the Stage is made at least this wide, by drawing it smaller (0: 393 high, whatever its width).</summary>
        protected SlotView(float screenW, float screenH, Ticker ticker, float minW = 0)
        {
            _t = ticker;
            float wide = Math.Max(screenW, screenH);
            K = StageK(screenW, screenH);
            if (minW > 0) K = Math.Min(K, wide / minW);
            SW = wide / K; SH = Math.Min(screenW, screenH) / K;
        }

        public abstract List<ScreenPiece> Pieces();

        // ---- touches --------------------------------------------------------------------------------------------------
        protected abstract string Hit(float x, float y);
        protected virtual void Tap(string id) { }
        public virtual void Down(float x, float y) => _pressed = Hit(x / K, y / K);
        public virtual void Move(float x, float y) { if (_pressed != null && Hit(x / K, y / K) != _pressed) _pressed = null; }
        public virtual void Up(float x, float y)
        {
            var h = _pressed;
            _pressed = null;
            if (h != null && Hit(x / K, y / K) == h) Tap(h);
        }
        protected static bool In(Frame r, float x, float y, float slop = 4) => x >= r.X - slop && x < r.Right + slop && y >= r.Y - slop && y < r.Bottom + slop;
        // ---- the kept pieces ------------------------------------------------------------------------------------------
        protected sealed class Slot { public ScreenPiece P; public object A; public int B = int.MinValue; public float W, H; }
        protected readonly Dictionary<string, Slot> _slots = new Dictionary<string, Slot>();
        protected readonly List<ScreenPiece> _list = new List<ScreenPiece>(64);
        protected Slot _s;   // the one last asked about

        /// <summary>Whether the piece `id` has to be drawn (new, or for something else than `a`, `b`): then Draw it.</summary>
        protected bool Stale(string id, object a = null, int b = 0)
        {
            if (!_slots.TryGetValue(id, out _s)) _slots[id] = _s = new Slot { P = new ScreenPiece { Id = id } };
            if (_s.P.Svg != null && Equals(_s.A, a) && _s.B == b) return false;
            _s.A = a; _s.B = b;
            return true;
        }
        /// <summary>The asked-about piece's drawing, in the Stage's units, at the screen's scale.</summary>
        protected void Draw(UiSvg s, float margin = 6)
        {
            var m = s.Markup;
            int a = m.IndexOf('>') + 1, b = m.LastIndexOf("</svg>", StringComparison.Ordinal);
            _s.W = s.W; _s.H = s.H;
            _s.P.W = s.W * K; _s.P.H = s.H * K; _s.P.Margin = margin * K;
            _s.P.Svg = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(_s.P.W)}\" height=\"{F(_s.P.H)}\" viewBox=\"0 0 {F(_s.P.W)} {F(_s.P.H)}\" overflow=\"visible\"><g transform=\"scale({F(K)})\">{m.Substring(a, b - a)}</g></svg>";
        }
        /// <summary>Shows the asked-about piece at (x, y), `scale` about its middle.</summary>
        protected void Show(float x, float y, double opacity = 1, double scale = 1)
        {
            var p = _s.P;
            double w = p.W / 2.0, h = p.H / 2.0;
            p.Transform = Affine.Translate(x * K, y * K);
            if (scale != 1) p.Transform = p.Transform * Affine.Translate(w, h) * Affine.ScaleBy(scale, scale) * Affine.Translate(-w, -h);
            p.Opacity = (float)opacity;
            _list.Add(p);
        }
        protected double Press(string id) => _pressed == id ? 0.92 : 1;
        protected static string[] Ids(string pre, int n) { var o = new string[n]; for (int i = 0; i < n; i++) o[i] = pre + i; return o; }

        // ---- drawings they share --------------------------------------------------------------------------------------
        protected static void Title(UiSvg s, string text, float size, float y, float width)
        {
            var (w, _) = LetteringSize(text, size);
            Lettering(s, text, "gold", size, (width - w) / 2, y);
        }

        protected static UiSvg Button(string label, Frame at, string look, float size = 16)
        {
            var s = new UiSvg(at.W, at.H + 3);
            if (look == "red") DevDashboardView.RedButton(s, at.W, at.H, false);
            else Plaque(s, 0, 0, at.W, at.H, look, 15);
            var (lw, lh) = LetteringSize(label, size);
            if (look == "pearl") { var t = T(Display, size + 1, INK); s.Text(label, 0, (at.H - LH(t)) / 2 - 1, t, at.W, 0.5f); }
            else Lettering(s, label, look == "gold" ? "whiteB" : "white", size, (at.W - lw) / 2, (at.H - lh) / 2);
            return s;
        }

        static readonly TextStyle SayT = T(Display, 15, "#5b3a86");
        /// <summary>A speech bubble, its tail under it at `tail` of its width; a line each.</summary>
        protected static UiSvg BubbleSvg(string say, float tail = 0.5f)
        {
            var lines = say.Split('\n');
            float lh = LH(SayT), w = 0, h = 40 + (lines.Length - 1) * lh;
            foreach (var l in lines) w = Math.Max(w, W(l, SayT) + 34);
            var s = new UiSvg(w, h + 14);
            float c = w * tail;
            string d = UiSvg.RRect(1.5f, 1.5f, w - 3, h - 3, new[] { 18f, 18f, 18f, 18f });
            s.Raw($"<path d=\"{d}\" fill=\"#fff\" stroke=\"#5b3a86\" stroke-width=\"3\"/><path d=\"M{F(c - 9)} {F(h - 4)}L{F(c + 1)} {F(h + 11)}L{F(c + 9)} {F(h - 4)}z\" fill=\"#fff\" stroke=\"#5b3a86\" stroke-width=\"3\" stroke-linejoin=\"round\"/><path d=\"{d}\" fill=\"#fff\"/>");
            for (int i = 0; i < lines.Length; i++) s.Text(lines[i], 0, (40 - lh) / 2 - 0.5f + i * lh, SayT, w, 0.5f);
            return s;
        }
        /// <summary>How big something popping up is, `ms` after it began (past its size, then back); never 0.</summary>
        protected static double Pop(double ms)
        {
            double u = Math.Min(1, Math.Max(0, ms) / 260);
            return Math.Max(0.01, 1 + 1.9 * Math.Pow(u - 1, 3) + 0.9 * Math.Pow(u - 1, 2));
        }
    }
}
