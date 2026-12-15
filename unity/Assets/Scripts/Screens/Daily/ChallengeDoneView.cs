// "Challenge complete!" (2026-12-15, the user: "this animation will play no matter which screen we are ... in a
// transparent, do it like achievements"): the moment a daily challenge is done, over whatever screen is up, as the
// achievements' AchievementUnlockView is, and as pure C#: its pieces at any moment (ms since it began), App/DailyPopup
// puts them on screen. It takes no touches: the game under it goes on.
//   0     the screen dims, see-through (Scrim: the host's one-colour piece, OPTIMIZATION.md), a soft dark pool behind
//         the middle
//   120   the medal (gold with a star; the day's last: green with a trophy) pops out of nothing with a turn; a white
//         ring flashes out of it
//   200   the rays open behind it and keep turning, the golden halo pulses
//   400   confetti bursts out of it and falls; twinkles blink round it
//   450   "CHALLENGE COMPLETE!" (the last: "ALL CHALLENGES DONE!") springs in above it
//   650   the plaque rises in under it: the challenge, the day's pips, "n OF 6 DONE" (the last: where to claim)
//   780   the reward chip: the game's coin and "+100" (the last: "+500" from the chest)
//   end   everything shrinks and fades (the medal drifts up) in the last 400 ms
// Every picture is drawn once, when the moment is made (OPTIMIZATION.md): each frame only moves, turns, scales and
// fades them (the same piece objects every frame: no markup and no lists made per frame). Laid out in the design's
// 393-tall units (royal Stage), scaled to the phone once.
using System;
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Screens.Kit;

namespace SquishSquad.Screens
{
    /// <summary>All the day's challenges are done: the menu opens the Daily Challenges sheet the next time it's up, once,
    /// to claim the chest (MenuScreen.OpenDailyIfAsked; set by App/DailyProgress).</summary>
    public static class DailyNotice
    {
        public static bool ClaimAsked;
    }

    public sealed class ChallengeDoneView
    {
        public const double FULL = 3300, LAST = 4300, SHORT = 2600;
        const int CONFETTI = 18, TWINKLES = 6;
        const float MEDAL = 116;

        /// <summary>How long it lasts (ms).</summary>
        public readonly double Length;
        public readonly bool AllDone;
        public readonly float K, SW, SH;

        readonly List<ScreenPiece> _list = new List<ScreenPiece>();
        readonly ScreenPiece _dark, _rays, _halo, _flash, _medal, _head, _plaque, _chip;
        readonly ScreenPiece[] _confetti = new ScreenPiece[CONFETTI], _twinkles = new ScreenPiece[TWINKLES];
        readonly (double vx, double vy, double spin, double rot0)[] _fly = new (double, double, double, double)[CONFETTI];
        readonly Affine _sk, _si;
        readonly float _cx, _cy, _by;
        float _plaqueW, _plaqueH, _chipW, _chipH, _headW, _headH;

        static readonly string[] Colors = { "#ff6b8b", "#ffd23f", "#5fd6a6", "#5cc4ff", "#b98cff", "#ff9f45", "#ffffff" };

        /// <summary>`title` done (`coins` its reward), `done` of the day's `total` done with it; `shorter` when another
        /// is waiting.</summary>
        public ChallengeDoneView(string title, double coins, int done, int total, float screenW, float screenH, bool shorter = false)
        {
            AllDone = done >= total;
            Length = AllDone ? LAST : shorter ? SHORT : FULL;
            K = StageK(screenW, screenH);
            SW = screenW / K; SH = screenH / K;
            _sk = Affine.ScaleBy(K, K); _si = Affine.ScaleBy(1 / K, 1 / K);
            _cx = SW / 2; _cy = SH / 2 - 6; _by = _cy - 14;

            _dark = Add("d-dark", DarkSvg(), 420, 420, 0);
            _rays = Add("d-rays", Ui.Cards.CardArt.Rays(380, 9, 13, 0.75f, 0.12f, 0.7f, AllDone ? "#d8fff0" : "#fff3c4"), 380, 380, 0);
            _halo = Add("d-halo", HaloSvg(), 250, 250, 0);
            _flash = Add("d-flash", FlashSvg(), MEDAL, MEDAL, 0);
            _medal = Add("d-medal", MedalSvg(AllDone), MEDAL, MEDAL + 4, 6);
            for (int i = 0; i < TWINKLES; i++) _twinkles[i] = Add("d-tw" + i, TwinkleSvg(), 24, 24, 2);
            int seed = 23;
            foreach (char ch in title ?? "") seed = seed * 31 + ch;
            var rnd = new Random(seed & 0x7fffffff);
            for (int i = 0; i < CONFETTI; i++)
            {
                _confetti[i] = Add("d-c" + i, ConfettiSvg(i % 5, Colors[i % Colors.Length]), 16, 16, 2);
                double a = i * Math.PI * 2 / CONFETTI + (rnd.NextDouble() - 0.5) * 0.3, v = 230 + rnd.NextDouble() * 150;
                _fly[i] = (Math.Cos(a) * v * 1.25, Math.Sin(a) * v - 120, (rnd.NextDouble() - 0.5) * 900, rnd.NextDouble() * 360);
            }
            _head = Add("d-head", HeadSvg(AllDone, out _headW, out _headH), _headW, _headH, 6);
            _plaque = Add("d-plaque", PlaqueSvg(title ?? "", done, total, AllDone, out _plaqueW, out _plaqueH), _plaqueW, _plaqueH, 6);
            _chip = Add("d-chip", ChipSvg(AllDone ? Progression.CHEST_COINS : coins, out _chipW, out _chipH), _chipW, _chipH, 6);
        }

        public bool Over(double t) => t >= Length;

        /// <summary>The whole screen's see-through dim at `t` (0 … 0.5 of SCRIM): the host draws it as one colour under
        /// the pieces.</summary>
        public const string SCRIM = "#1e0f05";
        public float Scrim(double t)
        {
            double exit = Clamp01((t - (Length - 400)) / 400);
            return (float)(0.5 * OutQuad(Clamp01(t / 300)) * (1 - OutQuad(exit)));
        }

        // ---- the pieces at a moment ----------------------------------------------------------------------------------
        /// <summary>The pieces `t` ms in (screen dp): the same objects every call, moved.</summary>
        public List<ScreenPiece> Pieces(double t)
        {
            double exit = Clamp01((t - (Length - 400)) / 400), keep = 1 - OutQuad(exit);

            double inDark = OutQuad(Clamp01(t / 250));
            Set(_dark, Centered(420, 420, _cx, _by, 1), (float)(inDark * keep));
            double inRays = Clamp01((t - 200) / 500);
            Set(_rays, Centered(380, 380, _cx, _by, 0.4 + 0.6 * OutBack(inRays, 1.4), t / 12000 * 360), (float)(OutQuad(inRays) * keep));
            double pulse = 0.5 + 0.5 * Math.Sin(t / 1000 * Math.PI * 2);
            double inHalo = Clamp01((t - 250) / 400);
            Set(_halo, Centered(250, 250, _cx, _by, (0.85 + 0.2 * pulse) * (0.6 + 0.4 * OutQuad(inHalo))), (float)((0.55 + 0.35 * pulse) * OutQuad(inHalo) * keep));

            // the medal: pops, settles, bobs; drifts up and shrinks at the end
            double pop = Clamp01((t - 120) / 520);
            double s = pop <= 0 ? 0 : OutBack(pop, 2.6) * (1 + 0.025 * Math.Sin(Math.Max(0, t - 640) / 320));
            s *= 1 - 0.35 * OutQuad(exit);
            double turn = -28 * (1 - OutCubic(pop));
            Set(_medal, Centered(MEDAL, MEDAL + 4, _cx, _by - 22 * OutQuad(exit), s, turn), (float)(pop > 0 ? keep : 0));

            double fl = Clamp01((t - 380) / 460);
            Set(_flash, Centered(MEDAL, MEDAL, _cx, _by, 1 + 0.9 * OutQuad(fl)), (float)(fl > 0 && fl < 1 ? 0.85 * (1 - fl) : 0));

            // the confetti: out of the medal, slowed by the air, falling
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
            float py = _cy + 104;
            Set(_plaque, Centered(_plaqueW, _plaqueH, _cx, py + 26 * (1 - OutBack(pl, 1.6)) + 16 * OutQuad(exit), 1), (float)(OutQuad(pl) * keep));
            double cp = Clamp01((t - 780) / 380);
            double cpop = 1 + 0.12 * Math.Sin(Clamp01((t - 1160) / 260) * Math.PI);   // (a bump as it lands)
            Set(_chip, Centered(_chipW, _chipH, _cx, py + _plaqueH / 2 + 6 + 20 * (1 - OutBack(cp, 1.8)) + 16 * OutQuad(exit), cpop), (float)(OutQuad(cp) * keep));
            return _list;
        }

        // ---- the pieces, drawn once -----------------------------------------------------------------------------------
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

        static Affine Centered(float w, float h, double cx, double cy, double scale, double deg = 0) =>
            Affine.Translate(cx - w / 2, cy - h / 2) * About(w, h, Affine.Rotate(deg) * Affine.ScaleBy(scale, scale));

        void Set(ScreenPiece p, Affine m, float opacity)
        {
            p.Transform = _sk * m * _si;
            p.Opacity = opacity <= 0.004f ? 0 : Math.Min(1, opacity);
        }

        static string _dark_, _halo_, _twinkle_, _flash_;
        static readonly string[] _medal_ = new string[2];
        static readonly string[] Confetti = new string[5 * 7];

        static string DarkSvg()
        {
            if (_dark_ != null) return _dark_;
            var s = new UiSvg(420, 420);
            s.Def("<radialGradient id=\"pool\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#2a1608\" stop-opacity=\"0.55\"/><stop offset=\"0.55\" stop-color=\"#2a1608\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"#2a1608\" stop-opacity=\"0\"/></radialGradient>");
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

        static string FlashSvg()
        {
            if (_flash_ != null) return _flash_;
            var s = new UiSvg(MEDAL, MEDAL);
            s.Raw($"<circle cx=\"{F(MEDAL / 2)}\" cy=\"{F(MEDAL / 2)}\" r=\"{F(MEDAL / 2 - 3)}\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"6\"/>");
            return _flash_ = s.Markup;
        }

        static string TwinkleSvg()
        {
            if (_twinkle_ != null) return _twinkle_;
            var s = new UiSvg(24, 24);
            var p = new Pen(s);
            p.Path("M12 1 Q13.4 10.6 23 12 Q13.4 13.4 12 23 Q10.6 13.4 1 12 Q10.6 10.6 12 1 Z", "#fff8d6", "#ffb020", 1.4f).Flush();
            return _twinkle_ = s.Markup;
        }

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

        /// <summary>The medal: gold with a white star (the day's last: green with a trophy cup), ink ring and lip.</summary>
        static string MedalSvg(bool all)
        {
            int k = all ? 1 : 0;
            if (_medal_[k] != null) return _medal_[k];
            const float m = MEDAL, r = MEDAL / 2;
            var s = new UiSvg(m, m + 4);
            s.Box(0, 5, m, m - 1, new BoxStyle { Radius = r, Background = INK });
            s.Box(0, 0, m, m, new BoxStyle { Radius = r, Background = INK });
            s.Box(4, 4, m - 8, m - 8, new BoxStyle { Radius = r - 4, Background = "#ffffff" });
            s.Box(9, 9, m - 18, m - 18, new BoxStyle { Radius = r - 9, Gradient = all ? new[] { "#d8fff0", "#4ee0b0", "#14a67c" } : new[] { "#fff6b8", "#ffd23a", "#f08c10" }, GradientStops = new[] { 0f, 0.5f, 1 } });
            s.Box(28, 15, m - 56, 16, new BoxStyle { Radius = 999, Background = "rgba(255,255,255,0.55)" });
            string d = all
                ? "M8 4h8v5a4 4 0 0 1-8 0Z M8 6H5a3 3 0 0 0 3 4 M16 6h3a3 3 0 0 1-3 4 M12 13v4 M8.5 20h7 M10 17h4v3h-4Z"
                : "M12 3.2l2.6 5.5 6 .8-4.4 4.1 1.1 5.9L12 16.6l-5.3 2.9 1.1-5.9-4.4-4.1 6-.8Z";
            var ink = all ? "#0d6a4c" : "#a04a00";
            s.Drawing($"<path d=\"{d}\" fill=\"{(all ? "none" : "#ffffff")}\" stroke=\"{ink}\" stroke-width=\"{(all ? 2.6 : 1.6)}\" stroke-linejoin=\"round\" stroke-linecap=\"round\" transform=\"translate(0 1.2)\"/>"
                + $"<path d=\"{d}\" fill=\"{(all ? "none" : "#ffffff")}\" stroke=\"{(all ? "#ffffff" : ink)}\" stroke-width=\"{(all ? 2.6 : 1.2)}\" stroke-linejoin=\"round\" stroke-linecap=\"round\"/>", 26, 26, m - 52, m - 52, "0 0 24 24");
            return _medal_[k] = s.Markup;
        }

        static string HeadSvg(bool all, out float w, out float h)
        {
            string text = all ? "ALL CHALLENGES DONE!" : "CHALLENGE COMPLETE!";
            var (lw, lh) = LetteringSize(text, 26);
            w = lw; h = lh;
            var s = new UiSvg(lw, lh);
            Lettering(s, text, "gold", 26, 0, 0);
            return s.Markup;
        }

        static readonly TextStyle DescText = T(Heavy, 12.5f, "#ffffff", 0, 0, Drop(INK, 1.5f));
        static readonly TextStyle CountText = T(Black, 10.5f, "#ffe9b8", 0.6f, 0, Drop(INK, 1.2f));

        /// <summary>The plaque under the medal: the challenge, the day's pips and how many are done (the day's last:
        /// where its coins are).</summary>
        static string PlaqueSvg(string title, int done, int total, bool all, out float w, out float h)
        {
            var (lw, lh) = LetteringSize(title, 22);
            if (lw > 380) { title = Ellipsize(title, T(Display, 22, "#ffffff"), 360); (lw, lh) = LetteringSize(title, 22); }
            string sub = all ? "Open Daily Challenges to claim your chest!" : $"{done} OF {total} DONE";
            var subStyle = all ? DescText : CountText;
            float pip = 12, gap = 5, pipsW = total * pip + (total - 1) * gap;
            float sw = W(sub, subStyle), rowW = all ? sw : pipsW + 10 + sw;
            w = Math.Max(250, Math.Max(lw, rowW) + 44); h = 12 + lh + 4 + Math.Max(pip, LH(subStyle)) + 12;
            var s = new UiSvg(w, h + 4);
            s.Box(0, 4, w, h, new BoxStyle { Radius = 18, Background = INK });
            s.Box(0, 0, w, h, new BoxStyle { Radius = 18, Gradient = new[] { "#b9824f", "#8a5630" }, BorderWidth = 2.5f, BorderColor = INK });
            s.Box(5, 4, w - 10, h * 0.42f, new BoxStyle { Radius = 14, Background = "rgba(255,255,255,0.12)" });
            Lettering(s, title, "white", 22, (w - lw) / 2, 10);
            float ry = 10 + lh + 4, rh = Math.Max(pip, LH(subStyle)), x = (w - rowW) / 2;
            if (!all)
            {
                for (int i = 0; i < total; i++)
                {
                    float px = x + i * (pip + gap);
                    s.Box(px, ry + (rh - pip) / 2, pip, pip, new BoxStyle { Radius = pip / 2, Background = INK });
                    s.Box(px + 1.6f, ry + (rh - pip) / 2 + 1.6f, pip - 3.2f, pip - 3.2f, new BoxStyle { Radius = pip / 2, Gradient = i < done ? new[] { "#fff3a0", "#ffc21a", "#e88a00" } : new[] { "#7a4a26", "#5e3618" } });
                }
                x += pipsW + 10;
            }
            s.Text(sub, x, ry + (rh - LH(subStyle)) / 2, subStyle);
            h += 4;
            return s.Markup;
        }

        static readonly TextStyle ChipText = T(Display, 19, "#ffffff", 0.3f, 0, new[] { new Shadow("#8a4a06", 0, 1.6f, 0), new Shadow("#8a4a06", 1.1f, 0, 0), new Shadow("#8a4a06", -1.1f, 0, 0), new Shadow("#8a4a06", 0, -1.1f, 0) });

        /// <summary>The reward: a gold pill with the game's coin and "+N".</summary>
        static string ChipSvg(double coins, out float w, out float h)
        {
            string label = "+" + Prof.JsStr(coins);
            float tw = W(label, ChipText), ch = 32;
            w = 34 + tw + 16; h = ch + 3;
            var s = new UiSvg(w, h);
            s.Box(0, 3, w, ch, new BoxStyle { Radius = ch / 2, Background = "#7a3a06" });
            s.Box(0, 0, w, ch, new BoxStyle { Radius = ch / 2, Background = "#7a3a06" });
            s.Box(2, 2, w - 4, ch - 4, new BoxStyle { Radius = ch / 2 - 2, Gradient = new[] { "#ffe58a", "#ffc23a", "#ef9512" }, GradientStops = new[] { 0f, 0.55f, 1 } });
            s.Box(10, 4, w - 20, 9, new BoxStyle { Radius = 999, Background = "rgba(255,255,255,0.45)" });
            s.Image(DailySheetView.CoinPic, 3, 2, 28, 28);
            s.Text(label, 34, (ch - LH(ChipText)) / 2, ChipText);
            return s.Markup;
        }

        static double Clamp01(double v) => v < 0 ? 0 : v > 1 ? 1 : v;
        static double OutQuad(double u) => 1 - (1 - u) * (1 - u);
        static double OutCubic(double u) => 1 - Math.Pow(1 - u, 3);
        static double OutBack(double u, double o) { double v = u - 1; return 1 + v * v * ((o + 1) * v + o); }
    }
}
