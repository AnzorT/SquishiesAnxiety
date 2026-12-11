// "Achievement unlocked!" (2026-12-11): the moment a badge is earned, over whatever screen is up, as pure C#: its pieces
// at any moment (ms since it began), AchievementUnlockHost puts them on screen. It takes no touches: the game under it
// goes on.
//   0     the screen dims (Scrim: the host's one-colour piece, OPTIMIZATION.md) and a soft dark pool fades in behind
//         the middle
//   120   the badge pops out of nothing (overshoots, settles) with a turn; a white flash of its shape rings out of it
//   200   the rays open behind it and keep turning, the golden halo pulses
//   400   confetti bursts out of it and falls; twinkles blink round it
//   450   "ACHIEVEMENT UNLOCKED!" springs in above it
//   650   the plaque with its title and its group's chip rises in under it
//   end   everything shrinks and fades (the badge drifts up) in the last 400 ms
// Every picture is drawn once, when the moment is made (OPTIMIZATION.md): each frame only moves, turns, scales and fades
// them (the pieces are the same objects every frame: no markup and no lists made per frame). Laid out in the design's
// 393-tall units (royal Stage), scaled to the phone once.
using System;
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Screens.Kit;

namespace SquishSquad.Screens
{
    public sealed class AchievementUnlockView
    {
        public const double FULL = 3300, SHORT = 2500;
        const int CONFETTI = 18, TWINKLES = 6;
        const float BADGE_SCALE = 1.12f;

        public readonly Achievement Entry;
        /// <summary>How long it lasts (ms): FULL, SHORT when more are waiting.</summary>
        public readonly double Length;
        public readonly float K, SW, SH;

        readonly List<ScreenPiece> _list = new List<ScreenPiece>();
        readonly ScreenPiece _dark, _rays, _halo, _flash, _badge, _head, _plaque, _chip;
        readonly ScreenPiece[] _confetti = new ScreenPiece[CONFETTI], _twinkles = new ScreenPiece[TWINKLES];
        readonly (double vx, double vy, double spin, double rot0)[] _fly = new (double, double, double, double)[CONFETTI];
        readonly Affine _sk, _si;
        readonly float _cx, _cy, _by;
        float _plaqueW, _plaqueH, _chipW, _chipH, _headW, _headH;

        static readonly string[] Colors = { "#ff6b8b", "#ffd23f", "#5fd6a6", "#5cc4ff", "#b98cff", "#ff9f45", "#ffffff" };

        /// <summary>`more`: how many others were earned with it and aren't shown one by one (its chip says "+N MORE").</summary>
        public AchievementUnlockView(Achievement e, float screenW, float screenH, double length = FULL, int more = 0)
        {
            Entry = e;
            Length = length;
            K = StageK(screenW, screenH);
            SW = screenW / K; SH = screenH / K;
            _sk = Affine.ScaleBy(K, K); _si = Affine.ScaleBy(1 / K, 1 / K);
            _cx = SW / 2; _cy = SH / 2 - 6; _by = _cy - 14;

            _dark = Add("u-dark", DarkSvg(), 420, 420, 0);
            _rays = Add("u-rays", Ui.Cards.CardArt.Rays(380, 9, 13, 0.75f, 0.12f, 0.7f, "#fff3c4"), 380, 380, 0);
            _halo = Add("u-halo", HaloSvg(), 250, 250, 0);
            _flash = Add("u-flash", BadgeArt.Flash(e.Group.Frame, BadgeArt.SLOT), BadgeArt.SLOT, BadgeArt.SLOT, 0);
            _badge = Add("u-badge", BadgeArt.Body(e, true, false), BadgeArt.SLOT, BadgeArt.SLOT + BadgeArt.LIP, 6);
            for (int i = 0; i < TWINKLES; i++) _twinkles[i] = Add("u-tw" + i, TwinkleSvg(), 24, 24, 2);
            int seed = 17;
            foreach (char ch in e.Key) seed = seed * 31 + ch;
            var rnd = new Random(seed & 0x7fffffff);
            for (int i = 0; i < CONFETTI; i++)
            {
                _confetti[i] = Add("u-c" + i, ConfettiSvg(i % 5, Colors[i % Colors.Length]), 16, 16, 2);
                double a = i * Math.PI * 2 / CONFETTI + (rnd.NextDouble() - 0.5) * 0.3, v = 230 + rnd.NextDouble() * 150;
                _fly[i] = (Math.Cos(a) * v * 1.25, Math.Sin(a) * v - 120, (rnd.NextDouble() - 0.5) * 900, rnd.NextDouble() * 360);
            }
            _head = Add("u-head", HeadSvg(out _headW, out _headH), _headW, _headH, 6);
            _plaque = Add("u-plaque", PlaqueSvg(e, out _plaqueW, out _plaqueH), _plaqueW, _plaqueH, 6);
            _chip = Add("u-chip", ChipSvg(e.Group, more, out _chipW, out _chipH), _chipW, _chipH, 6);
        }

        public bool Over(double t) => t >= Length;

        /// <summary>The whole screen's dim at `t` (0 … 0.55 of SCRIM): the host draws it as one colour under the pieces.</summary>
        public const string SCRIM = "#1e0f05";
        public float Scrim(double t)
        {
            double exit = Clamp01((t - (Length - 400)) / 400);
            return (float)(0.55 * OutQuad(Clamp01(t / 300)) * (1 - OutQuad(exit)));
        }

        // ---- the pieces at a moment ----------------------------------------------------------------------------------
        /// <summary>The pieces `t` ms in (screen dp): the same objects every call, moved.</summary>
        public List<ScreenPiece> Pieces(double t)
        {
            double exit = Clamp01((t - (Length - 400)) / 400), keep = 1 - OutQuad(exit);

            // the dark pool and the rays
            double inDark = OutQuad(Clamp01(t / 250));
            Set(_dark, Centered(420, 420, _cx, _by, 1), (float)(inDark * keep));
            double inRays = Clamp01((t - 200) / 500);
            Set(_rays, Centered(380, 380, _cx, _by, 0.4 + 0.6 * OutBack(inRays, 1.4), t / 12000 * 360), (float)(OutQuad(inRays) * keep));
            double pulse = 0.5 + 0.5 * Math.Sin(t / 1000 * Math.PI * 2);
            double inHalo = Clamp01((t - 250) / 400);
            Set(_halo, Centered(250, 250, _cx, _by, (0.85 + 0.2 * pulse) * (0.6 + 0.4 * OutQuad(inHalo))), (float)((0.55 + 0.35 * pulse) * OutQuad(inHalo) * keep));

            // the badge: pops, settles, bobs; drifts up and shrinks at the end
            double pop = Clamp01((t - 120) / 520);
            double s = pop <= 0 ? 0 : OutBack(pop, 2.6) * (1 + 0.025 * Math.Sin(Math.Max(0, t - 640) / 320));
            s *= 1 - 0.35 * OutQuad(exit);
            double turn = -28 * (1 - OutCubic(pop));
            Set(_badge, Centered(BadgeArt.SLOT, BadgeArt.SLOT + BadgeArt.LIP, _cx, _by - 22 * OutQuad(exit), s * BADGE_SCALE, turn), (float)(pop > 0 ? keep : 0));

            // the flash: the badge's shape, white, ringing out as it lands
            double fl = Clamp01((t - 380) / 460);
            Set(_flash, Centered(BadgeArt.SLOT, BadgeArt.SLOT, _cx, _by, BADGE_SCALE * (1 + 0.9 * OutQuad(fl))), (float)(fl > 0 && fl < 1 ? 0.85 * (1 - fl) : 0));

            // the confetti: out of the badge, slowed by the air, falling
            double ct = (t - 400) / 1000.0;
            for (int i = 0; i < CONFETTI; i++)
            {
                if (ct <= 0) { Set(_confetti[i], Affine.Identity, 0); continue; }
                var f = _fly[i];
                const double drag = 2.1, g = 420;
                double e = 1 - Math.Exp(-drag * ct);
                double x = _cx + f.vx * e / drag, y = _by + (f.vy - g / drag) * e / drag + g * ct / drag;
                double fade = 1 - Clamp01((ct - 1.4) / 0.6);
                double grow = OutBack(Clamp01(ct / 0.18), 2);
                Set(_confetti[i], Centered(16, 16, (float)x, (float)y, grow, f.rot0 + f.spin * ct), (float)(fade * keep));
            }

            // the twinkles round the badge, each blinking in its turn
            for (int i = 0; i < TWINKLES; i++)
            {
                double a = -Math.PI / 2 + (i + 0.5) * Math.PI * 2 / TWINKLES, r = 92 + (i % 2) * 14;
                double tt = (t - 600 - i * 90) / 700;
                double blink = tt <= 0 ? 0 : 0.5 + 0.5 * Math.Sin(tt * Math.PI * 2 - Math.PI / 2);
                double sc = tt <= 0 ? 0 : 0.5 + 0.7 * blink;
                Set(_twinkles[i], Centered(24, 24, (float)(_cx + Math.Cos(a) * r * 1.25), (float)(_by + Math.Sin(a) * r), sc, tt * 90), (float)((tt <= 0 ? 0 : 0.35 + 0.65 * blink) * keep));
            }

            // the heading, the plaque and its chip
            double hd = Clamp01((t - 450) / 420);
            Set(_head, Centered(_headW, _headH, _cx, _cy - 134 + 14 * (1 - OutQuad(hd)) - 10 * OutQuad(exit), 0.3 + 0.7 * OutBack(hd, 2.2)), (float)(OutQuad(Clamp01(hd * 2)) * keep));
            double pl = Clamp01((t - 650) / 380);
            float py = _cy + 108;
            Set(_plaque, Centered(_plaqueW, _plaqueH, _cx, py + 26 * (1 - OutBack(pl, 1.6)) + 16 * OutQuad(exit), 1), (float)(OutQuad(pl) * keep));
            double cp = Clamp01((t - 780) / 380);
            Set(_chip, Centered(_chipW, _chipH, _cx, py + _plaqueH / 2 + 4 + 20 * (1 - OutBack(cp, 1.8)) + 16 * OutQuad(exit), 1), (float)(OutQuad(cp) * keep));
            return _list;
        }

        // ---- the pieces, drawn once -----------------------------------------------------------------------------------
        /// <summary>A piece of `w` x `h` design units, its markup scaled to the phone once (Kit.Staged's way).</summary>
        ScreenPiece Add(string id, string markup, float w, float h, float margin)
        {
            int a = markup.IndexOf('>') + 1, b = markup.LastIndexOf("</svg>", StringComparison.Ordinal);
            float pw = w * K, ph = h * K;
            var p = new ScreenPiece
            {
                Id = id, W = pw, H = ph, Margin = margin * K, Opacity = 0,
                Svg = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(pw)}\" height=\"{F(ph)}\" viewBox=\"0 0 {F(pw)} {F(ph)}\" overflow=\"visible\"><g transform=\"scale({F(K)})\">{markup.Substring(a, b - a)}</g></svg>",
            };
            _list.Add(p);
            return p;
        }

        /// <summary>A w x h picture centred on (cx, cy), scaled and turned about its middle (design units).</summary>
        static Affine Centered(float w, float h, double cx, double cy, double scale, double deg = 0) =>
            Affine.Translate(cx - w / 2, cy - h / 2) * About(w, h, Affine.Rotate(deg) * Affine.ScaleBy(scale, scale));

        void Set(ScreenPiece p, Affine m, float opacity)
        {
            p.Transform = _sk * m * _si;
            p.Opacity = opacity <= 0.004f ? 0 : Math.Min(1, opacity);
        }

        static string _dark_, _halo_, _twinkle_;
        static readonly string[] Confetti = new string[5 * 7];

        static string DarkSvg()
        {
            if (_dark_ != null) return _dark_;
            var s = new UiSvg(420, 420);
            s.Def("<radialGradient id=\"pool\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#2a1608\" stop-opacity=\"0.62\"/><stop offset=\"0.55\" stop-color=\"#2a1608\" stop-opacity=\"0.4\"/><stop offset=\"1\" stop-color=\"#2a1608\" stop-opacity=\"0\"/></radialGradient>");
            s.Raw("<circle cx=\"210\" cy=\"210\" r=\"210\" fill=\"url(#pool)\"/>");
            return _dark_ = s.Markup;
        }

        static string HaloSvg()
        {
            if (_halo_ != null) return _halo_;
            var s = new UiSvg(250, 250);
            s.Def("<radialGradient id=\"halo\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.95\"/><stop offset=\"0.32\" stop-color=\"#ffe6a0\" stop-opacity=\"0.6\"/><stop offset=\"0.55\" stop-color=\"#ffa64a\" stop-opacity=\"0.28\"/><stop offset=\"0.75\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></radialGradient>");
            s.Raw("<circle cx=\"125\" cy=\"125\" r=\"125\" fill=\"url(#halo)\"/>");
            return _halo_ = s.Markup;
        }

        static string TwinkleSvg()
        {
            if (_twinkle_ != null) return _twinkle_;
            var s = new UiSvg(24, 24);
            var p = new Pen(s);
            p.Path($"M12 1 Q13.4 10.6 23 12 Q13.4 13.4 12 23 Q10.6 13.4 1 12 Q10.6 10.6 12 1 Z", "#fff8d6", "#ffb020", 1.4f).Flush();
            return _twinkle_ = s.Markup;
        }

        /// <summary>A confetti piece: a strip, a dot, a star, a heart or a squiggle, in `color`.</summary>
        static string ConfettiSvg(int kind, string color)
        {
            int ci = Array.IndexOf(Colors, color), key = kind * 7 + Math.Max(0, ci);
            if (Confetti[key] != null) return Confetti[key];
            var s = new UiSvg(16, 16);
            var p = new Pen(s);
            string ink = color == "#ffffff" ? "#c9a27a" : Pen.Darken(color, 0.35);
            switch (kind)
            {
                case 0: p.Rect(5, 1, 6, 14, 2, color, ink, 1.2f); break;
                case 1: p.Circle(8, 8, 5.5, color, ink, 1.2f); break;
                case 2: p.Star(8, 8.4, 7.4, color, 0, 5, 0.48, 1.2f); break;
                case 3: p.Heart(8, 8.6, 7, color, 1.2f); break;
                default: p.Path("M2 10 Q5 3 8 8 T14 6", "none", color, 3.4f).Path("M2 10 Q5 3 8 8 T14 6", "none", ink, 0.9f); break;
            }
            p.Flush();
            return Confetti[key] = s.Markup;
        }

        static string HeadSvg(out float w, out float h)
        {
            const string text = "ACHIEVEMENT UNLOCKED!";
            var (lw, lh) = LetteringSize(text, 26);
            w = lw; h = lh;
            var s = new UiSvg(lw, lh);
            Lettering(s, text, "gold", 26, 0, 0);
            return s.Markup;
        }

        static readonly TextStyle DescText = T(Heavy, 12.5f, "#ffffff", 0, 0, Drop(INK, 1.5f));

        /// <summary>The plaque under the badge: the achievement's title, how it was earned.</summary>
        static string PlaqueSvg(Achievement e, out float w, out float h)
        {
            var (lw, lh) = LetteringSize(e.Title, 24);
            string desc = e.Desc;
            float dw = W(desc, DescText);
            if (dw > 360) { desc = Ellipsize(desc, DescText, 360); dw = 360; }
            w = Math.Max(240, Math.Max(lw, dw) + 44); h = 12 + lh + LH(DescText) + 12;
            var s = new UiSvg(w, h + 4);
            s.Box(0, 4, w, h, new BoxStyle { Radius = 18, Background = INK });
            s.Box(0, 0, w, h, new BoxStyle { Radius = 18, Gradient = new[] { "#b9824f", "#8a5630" }, BorderWidth = 2.5f, BorderColor = INK });
            s.Box(5, 4, w - 10, h * 0.42f, new BoxStyle { Radius = 14, Background = "rgba(255,255,255,0.12)" });
            Lettering(s, e.Title, "white", 24, (w - lw) / 2, 10);
            s.Text(desc, 0, 10 + lh - 2, DescText, w, 0.5f);
            h += 4;
            return s.Markup;
        }

        static readonly TextStyle ChipText = T(Black, 11.5f, "#ffffff", 1, 0, Drop(INK, 1.2f));

        static string ChipSvg(AchCat g, int more, out float w, out float h)
        {
            string label = g.Name.ToUpperInvariant() + (more > 0 ? $"  ·  +{more} MORE!" : "");
            float tw = W(label, ChipText), ch = 22;
            w = tw + 28; h = ch + 3;
            var s = new UiSvg(w, h);
            s.Box(0, 3, w, ch, new BoxStyle { Radius = ch / 2, Background = INK });
            s.Box(0, 0, w, ch, new BoxStyle { Radius = ch / 2, Gradient = new[] { Pen.Lighten(g.Color, 0.25), g.Color }, BorderWidth = 1.5f, BorderColor = INK });
            s.Text(label, 14, (ch - LH(ChipText)) / 2, ChipText);
            return s.Markup;
        }

        // ---- easing ----------------------------------------------------------------------------------------------------
        static double Clamp01(double v) => v < 0 ? 0 : v > 1 ? 1 : v;
        static double OutQuad(double u) => 1 - (1 - u) * (1 - u);
        static double OutCubic(double u) => 1 - Math.Pow(1 - u, 3);
        static double OutBack(double u, double o) { double v = u - 1; return 1 + v * v * ((o + 1) * v + o); }
    }
}
