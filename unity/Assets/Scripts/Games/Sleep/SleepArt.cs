// Shh! Sleepover's drawings (2026-12-01): the pieces the game draws over its bedroom picture (Resources/Sleep, cut from
// prototypes/sleepover at 2x), ported from the prototype's view.js / squad.js markup: the quilt as five quilted strips
// (each rises and falls on its own, as the prototype's five soft places do, without redrawing anything: a strip is
// moved), its front fold, the held pillows, a feather, the light under the door and the feet in it, the hall's glow,
// the lamp's, the dark at the edges, Mama Paws' nightcap and candle, the words that pop, and the HUD and the cards in
// the app's look. Everything is in the prototype's stage px (1170 x 540) unless it says dp; Scaled() wraps a drawing
// for a screen (its markup in dp, so the texture is drawn at the screen's own resolution). Pure C#.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SquishSquad.Ui;

namespace SquishSquad.Games.Sleep
{
    public static class SleepArt
    {
        public const double StageW = 1170, StageH = 540;
        public const string BR = "#4a2a18", BR2 = "#6e3c1b", INK = "#5a3320", Display = "Fredoka_700Bold", Body = "Nunito_800ExtraBold";
        // the door (view.js DX, DY, DW, DH) and the hinge on its right
        public const double DX = 952, DY = 86, DW = 146, DH = 209;
        // where the quilt's five soft places are (squad.js QX), its top up (everyone in) and down (rolled to the foot)
        public static readonly double[] QX = { 478, 560, 642, 722, 802 };
        public const double QuiltUp = 342, QuiltDown = 406;
        // a strip's edges: half way between two places (the outer ones the mattress's side at the quilt's top)
        public static readonly double[] QB = { 393, 519, 601, 682, 762, 887 };
        // the pillows' colours (view.js PC)
        public static readonly string[][] PC = { new[] { "#fffaf2", "#e9def5" }, new[] { "#ffe6f1", "#f6c9de" }, new[] { "#fff3c9", "#f2dd9a" }, new[] { "#e4f4ff", "#b9dcf5" }, new[] { "#e8f7dc", "#c5e3ae" } };
        public static readonly Dictionary<string, string> TierColor = new Dictionary<string, string> { ["EASY"] = "#4cae5c", ["MEDIUM"] = "#e59a1f", ["HARD"] = "#e0533d", ["EXPERT"] = "#d8402f", ["ENDLESS"] = "#8f63ea" };

        public static string F(double v) => UiSvg.F(v);
        static string Svg(double w, double h, string body, string defs = "") =>
            $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(w)}\" height=\"{F(h)}\" viewBox=\"0 0 {F(w)} {F(h)}\" overflow=\"visible\"><defs>{defs}</defs>{body}</svg>";

        /// <summary>A drawing in stage px (its box x0, y0, w, h) as an SVG `k` dp per stage px: (markup, w dp, h dp).</summary>
        public static (string svg, float w, float h) Scaled(string inner, double x0, double y0, double w, double h, double k, string defs = "")
        {
            float W = (float)Math.Ceiling(w * k), H = (float)Math.Ceiling(h * k);
            return (Svg(W, H, $"<g transform=\"scale({F(k)}) translate({F(-x0)} {F(-y0)})\">{inner}</g>", defs), W, H);
        }

        // ---- the quilt ------------------------------------------------------------------------------------------------------
        /// <summary>Strip i at its "up" place (top at QuiltUp): its box (x0, y0, w, h) in stage px and its drawing. Moved
        /// down by (QuiltDown - QuiltUp) * (1 - h) as its squishy comes out of bed.</summary>
        public static (string inner, double x0, double y0, double w, double h) QuiltStrip(int i)
        {
            double T = QuiltUp, xl = QB[i] - 1.5, xr = QB[i + 1] + 1.5, xc = QX[i];
            double sl = i == 0 ? 34 : 0, sr = i == 4 ? 34 : 0, B = 84;   // (the outer strips follow the mattress's sides)
            var s = new StringBuilder();
            string top = $"M{F(xl)} {F(T + 9)} Q{F(xc)} {F(T - 15)} {F(xr)} {F(T + 9)}";
            s.Append($"<path d=\"{top} L{F(xr + sr)} {F(T + B)} L{F(xl - sl)} {F(T + B)} Z\" fill=\"url(#ql)\"/>");
            // stars on it (the prototype's, in this strip's part)
            int[][] stars = { new[] { 0, 52 }, new[] { 30, 40 }, new[] { -28, 62 } };
            foreach (var st in stars) s.Append($"<path transform=\"translate({F(xc + st[0] * (xr - xl) / 90)} {F(T + st[1])}) scale(.62)\" d=\"M0-11l3 7 8 .6-6 5 2 8-7-4-7 4 2-8-6-5 8-.6z\" fill=\"#ffe27a\"/>");
            // its quilted channel (the stitching down its sides) and the puff's highlight
            s.Append($"<path d=\"M{F(xl + 4)} {F(T + 30)} L{F(xl - sl * 0.8 + 4)} {F(T + B)} M{F(xr - 4)} {F(T + 30)} L{F(xr + sr * 0.8 - 4)} {F(T + B)}\" stroke=\"#6150b8\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\" opacity=\".65\"/>");
            s.Append($"<path d=\"M{F(xc - 26)} {F(T + 44)} Q{F(xc)} {F(T + 20)} {F(xc + 26)} {F(T + 44)}\" stroke=\"#c9bdfb\" stroke-width=\"4.5\" fill=\"none\" stroke-linecap=\"round\" opacity=\".75\"/>");
            // the sheet turned down over its top (view.js q2: cream, B = 25 deep) and its stitch line
            s.Append($"<path d=\"{top} L{F(xr + sr * 0.27)} {F(T + 31)} Q{F(xc)} {F(T + 8)} {F(xl - sl * 0.27)} {F(T + 31)} Z\" fill=\"#fffaf2\" stroke=\"{BR}\" stroke-width=\"2.6\" stroke-linejoin=\"round\"/>");
            s.Append($"<path d=\"M{F(xl + 6)} {F(T + 21)} Q{F(xc)} {F(T + 0)} {F(xr - 6)} {F(T + 21)}\" stroke=\"#e6d8c2\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\"/>");
            // its outline: the top and the outer sides only (the inner seams are the stitching)
            s.Append($"<path d=\"{(i == 0 ? $"M{F(xl - sl)} {F(T + B)} L{F(xl)} {F(T + 9)} Q{F(xc)} {F(T - 15)} {F(xr)} {F(T + 9)}" : top)}{(i == 4 ? $" L{F(xr + sr)} {F(T + B)}" : "")}\" fill=\"none\" stroke=\"{BR}\" stroke-width=\"4\" stroke-linejoin=\"round\" stroke-linecap=\"round\"/>");
            double x0 = xl - sl - 4, y0 = T - 18;
            return (s.ToString(), x0, y0, xr + sr + 4 - x0, T + B + 4 - y0);
        }

        public const string QuiltDefs = "<linearGradient id=\"ql\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a898f4\"/><stop offset=\"1\" stop-color=\"#7a68d4\"/></linearGradient>";

        /// <summary>The quilt's front, hanging over the mattress's edge (view.js q1's scalloped hem): over the strips.</summary>
        public static (string inner, double x0, double y0, double w, double h) QuiltFront()
        {
            var s = new StringBuilder();
            s.Append("<path d=\"M350 420 L930 420 L936 446 Q948 478 924 484 Q880 470 840 486 Q780 470 730 488 Q660 472 600 488 Q540 470 480 486 Q420 470 356 484 Q334 478 346 446 Z\" fill=\"url(#qf)\" stroke=\"" + BR + "\" stroke-width=\"4\" stroke-linejoin=\"round\"/>");
            s.Append("<path d=\"M352 421 L928 421\" stroke=\"#b7a9f7\" stroke-width=\"3\" stroke-linecap=\"round\" opacity=\".8\"/>");
            foreach (var p in new[] { new[] { 820, 472 }, new[] { 400, 464 }, new[] { 580, 470 }, new[] { 740, 468 }, new[] { 890, 460 }, new[] { 660, 452 }, new[] { 480, 450 } })
                s.Append($"<path transform=\"translate({p[0]} {p[1]}) scale(.62)\" d=\"M0-11l3 7 8 .6-6 5 2 8-7-4-7 4 2-8-6-5 8-.6z\" fill=\"#ffe27a\"/>");
            foreach (var bx in new[] { 508, 598, 686, 780 }) s.Append($"<path d=\"M{bx} 424 Q{bx + 2} 452 {bx + 6} 476\" stroke=\"#6150b8\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\" opacity=\".55\"/>");
            return (s.ToString(), 330, 414, 630, 80);
        }
        public const string QuiltFrontDefs = "<linearGradient id=\"qf\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9586ee\"/><stop offset=\"1\" stop-color=\"#6c5ac6\"/></linearGradient>";

        // ---- the pillows, feathers -----------------------------------------------------------------------------------------
        /// <summary>A pillow held up (view.js pil), its middle at (0, 0), w x h: (inner, half box).</summary>
        public static string Pillow(int c, double w = 52, double h = 30)
        {
            string c0 = PC[c % PC.Length][0], c1 = PC[c % PC.Length][1];
            double a = w / 2, b = h / 2;
            string d = $"M{F(-a)} {F(-b)} Q0 {F(-b - 5)} {F(a)} {F(-b)} Q{F(a + 6)} 0 {F(a)} {F(b)} Q0 {F(b + 6)} {F(-a)} {F(b)} Q{F(-a - 6)} 0 {F(-a)} {F(-b)}Z";
            return $"<path d=\"{d}\" fill=\"{c0}\" stroke=\"{BR}\" stroke-width=\"2.6\" stroke-linejoin=\"round\"/>"
                + $"<path d=\"M{F(-a + w * .07)} {F(b - h * .11)} Q0 {F(b)} {F(a - w * .07)} {F(b - h * .11)} Q{F(a)} 2 {F(a - w * .05)} {F(-b + h * .15)} Q{F(a - w * .08)} {F(b / 2)} {F(-a + w * .07)} {F(b - h * .11)}\" fill=\"{c1}\" opacity=\".9\"/>";
        }

        /// <summary>A pillow hugged to the mouth (2026-12-03): the prototype's own floppy pillow (squad.js pillow, at rest:
        /// puffed sides, its corners' tips, two seams, a shine), 43 x 27 in a creature's 0-100 box, centred on 0, 0 and
        /// lying along x, for RigHost.Hug (the rig draws it in its paws).</summary>
        public static string HugPillow(int c)
        {
            string c0 = PC[c % PC.Length][0], c1 = PC[c % PC.Length][1];
            const double L = 43, w = 27 / 2.0;
            double X(double u, double side) => side * w * (0.86 + 0.2 * Math.Sin(Math.PI * u));
            double Y(double u) => L / 2 - L * u;
            string P(double u, double side) => F(X(u, side)) + " " + F(Y(u));
            double tLx = X(1, -0.98), tRx = X(1, 0.98), tY = Y(1);
            string d0 = $"M{P(0, -0.96)} C{P(0.35, -1.22)} {P(0.7, -1.22)} {F(tLx - 1)} {F(tY)} Q0 {F(tY - 4.5)} {F(tRx + 1)} {F(tY)} C{P(0.7, 1.22)} {P(0.35, 1.22)} {P(0, 0.96)} Q0 {F(Y(0) + 4)} {P(0, -0.96)}Z";
            string d1 = $"M{P(0.04, 0.2)} Q{P(0.5, 0.62)} {P(0.96, 0.34)} L{F(tRx - 2)} {F(tY + 3)} Q{P(0.5, 1.16)} {P(0.04, 0.82)}Z";
            string d2 = $"M{P(0.16, -0.86)} Q{F(X(0.18, 0))} {F(Y(0.16) + 3)} {P(0.16, 0.86)}";
            string d3 = $"M{P(0.84, -0.86)} Q{F(X(0.82, 0))} {F(Y(0.84) - 3)} {P(0.84, 0.86)}";
            string d4 = $"M{P(0.4, -0.66)} Q{P(0.62, -0.78)} {P(0.84, -0.62)}";
            return $"<g transform=\"rotate(90)\"><path d=\"{d0}\" fill=\"{c0}\" stroke=\"{BR}\" stroke-width=\"1.9\" stroke-linejoin=\"round\"/>"
                + $"<path d=\"{d1}\" fill=\"{c1}\" opacity=\".95\"/>"
                + $"<path d=\"{d2}\" fill=\"none\" stroke=\"{c1}\" stroke-width=\"2.4\" stroke-linecap=\"round\"/>"
                + $"<path d=\"{d3}\" fill=\"none\" stroke=\"{c1}\" stroke-width=\"2.4\" stroke-linecap=\"round\"/>"
                + $"<path d=\"{d4}\" fill=\"none\" stroke=\"#fff\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\".9\"/></g>";
        }

        /// <summary>Trembling marks (2026-12-03): two short arcs each side of a scared squishy, `hw` out from its middle;
        /// box (-hw - 16, -18, 2 hw + 32, 36).</summary>
        public static string Tremble(double hw)
        {
            var sb = new StringBuilder();
            foreach (int sd in new[] { -1, 1 })
            {
                double a = sd * hw, b = sd * (hw + 8);
                sb.Append($"<path d=\"M{F(a)} -14Q{F(a + sd * 5)} 0 {F(a)} 14M{F(b)} -9Q{F(b + sd * 4)} 0 {F(b)} 9\" fill=\"none\" stroke=\"{BR}\" stroke-width=\"2.6\" stroke-linecap=\"round\" opacity=\".7\"/>");
            }
            return sb.ToString();
        }

        public const string Feather = "<path d=\"M0 14C-9 6-8-9 0-16C8-9 9 6 0 14Z\" fill=\"#fff\" stroke=\"#b9a6c9\" stroke-width=\"1.6\"/><path d=\"M0 18V-10M0 4l-4-4M0 0l4-4M0-4l-3-3\" stroke=\"#b9a6c9\" stroke-width=\"1.3\" fill=\"none\" stroke-linecap=\"round\"/>";

        // ---- the door's light and what walks in it ------------------------------------------------------------------------
        /// <summary>The light under the door (view.js `under`, without the feet): box (DX - 32, DY + DH - 8, DW + 64, 76).</summary>
        public static string UnderLight() =>
            $"<rect x=\"{F(DX + 2)}\" y=\"{F(DY + DH - 6)}\" width=\"{F(DW - 4)}\" height=\"7\" fill=\"#ffe27a\"/>"
            + $"<path d=\"M{F(DX)} {F(DY + DH)} H{F(DX + DW)} L{F(DX + DW + 30)} {F(DY + DH + 66)} H{F(DX - 30)} Z\" fill=\"url(#ul)\"/>";
        public const string UnderDefs = "<linearGradient id=\"ul\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0a0\" stop-opacity=\".95\"/><stop offset=\"1\" stop-color=\"#ffd95e\" stop-opacity=\"0\"/></linearGradient>"
            + "<linearGradient id=\"fs\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#5a3216\" stop-opacity=\".7\"/><stop offset=\"1\" stop-color=\"#5a3216\" stop-opacity=\"0\"/></linearGradient>";

        /// <summary>A foot (or a paw) in the gap under the door, its left at x = 0 on the gap's line, w wide: the dark in
        /// the gap and its shadow on the floor (view.js foot()).</summary>
        public static string Foot(double w) =>
            $"<rect x=\"0\" y=\"-6\" width=\"{F(w)}\" height=\"7\" fill=\"{BR}\"/><path d=\"M0 0h{F(w)}l5 66h{F(-w - 10)}z\" fill=\"url(#fs)\"/>";

        /// <summary>The hall's light spilling in when the door is open (view.js hallG), screen blend as a glow.</summary>
        public static string HallGlow() =>
            $"<path d=\"M{F(DX)} {F(DY + DH)} H{F(DX + DW)} L{F(DX + DW + 40)} 560 H{F(DX - 210)} Z\" fill=\"url(#cone)\" opacity=\".55\"/>"
            + $"<path d=\"M{F(DX)} {F(DY + 30)} V{F(DY + DH)} L640 470 L650 220 Z\" fill=\"url(#cone)\" opacity=\".35\"/>"
            + $"<circle cx=\"{F(DX + DW / 2)}\" cy=\"{F(DY + 120)}\" r=\"200\" fill=\"url(#dg)\"/>";
        public const string HallDefs = "<linearGradient id=\"cone\" x1=\"1\" y1=\"0\" x2=\"0\" y2=\".7\"><stop offset=\"0\" stop-color=\"#ffd97a\" stop-opacity=\".9\"/><stop offset=\".55\" stop-color=\"#ffc861\" stop-opacity=\".3\"/><stop offset=\"1\" stop-color=\"#ffc861\" stop-opacity=\"0\"/></linearGradient>"
            + "<radialGradient id=\"dg\"><stop offset=\"0\" stop-color=\"#ffe9a8\" stop-opacity=\".55\"/><stop offset=\"1\" stop-color=\"#ffd26a\" stop-opacity=\"0\"/></radialGradient>";

        /// <summary>The lamp's glow when it's on (view.js lampG).</summary>
        public const string LampGlow = "<circle cx=\"311\" cy=\"246\" r=\"130\" fill=\"url(#lg)\"/>";
        public const string LampDefs = "<radialGradient id=\"lg\"><stop offset=\"0\" stop-color=\"#fff3b8\" stop-opacity=\".8\"/><stop offset=\"1\" stop-color=\"#ffe9a0\" stop-opacity=\"0\"/></radialGradient>";

        /// <summary>The dark at the edges, closer as Mama comes nearer (view.js vig).</summary>
        public const string Vignette = "<rect x=\"0\" y=\"0\" width=\"1170\" height=\"540\" fill=\"url(#vg)\"/>";
        public const string VignetteDefs = "<radialGradient id=\"vg\" cx=\".5\" cy=\".52\" r=\".62\"><stop offset=\".62\" stop-color=\"#14082c\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#14082c\" stop-opacity=\".85\"/></radialGradient>";

        /// <summary>Mama Paws' nightcap (view.js cap), over her head: its box in her 192 px box (26, -42, 140, 100).</summary>
        public const string Nightcap = "<svg viewBox=\"-60 -60 140 100\" width=\"140\" height=\"100\" overflow=\"visible\"><g transform=\"rotate(-6) scale(.92)\"><path d=\"M-44 16 Q-34 -36 14 -46 Q62 -44 70 2 Q60 -14 42 -10 Q46 6 44 16Z\" fill=\"#8fb4f2\" stroke=\"#4a2a18\" stroke-width=\"3.2\" stroke-linejoin=\"round\"/><path d=\"M-30 -8q30-14 70-6M-12 -30q24-8 46 0\" stroke=\"#fff\" stroke-width=\"5\" fill=\"none\" opacity=\".8\"/><rect x=\"-50\" y=\"8\" width=\"100\" height=\"18\" rx=\"9\" fill=\"#fffaf2\" stroke=\"#4a2a18\" stroke-width=\"3.2\"/><circle cx=\"70\" cy=\"8\" r=\"11\" fill=\"#fffaf2\" stroke=\"#4a2a18\" stroke-width=\"3\"/></g></svg>";
        /// <summary>Her candle in a holder, its flame's middle at (0, -17), 1 px = 1.92 stage px (view.js candle).</summary>
        public const string Candle = "<circle cx=\"0\" cy=\"-17\" r=\"20\" fill=\"url(#cg)\"/><path d=\"M-9 1Q0 6 9 1L7 -2H-7Z\" fill=\"#e8b23a\" stroke=\"#4a2a18\" stroke-width=\"1.3\"/><circle cx=\"10.5\" cy=\"-1\" r=\"2.6\" fill=\"none\" stroke=\"#4a2a18\" stroke-width=\"1.4\"/><rect x=\"-3\" y=\"-12\" width=\"6\" height=\"11\" rx=\"1.4\" fill=\"#fff6e4\" stroke=\"#4a2a18\" stroke-width=\"1.2\"/><path d=\"M0 -22C4 -17 3.4 -13 0 -12.6C-3.4 -13 -4 -17 0 -22Z\" fill=\"#ffb32e\" stroke=\"#d9701a\" stroke-width=\".9\"/>";
        public const string CandleDefs = "<radialGradient id=\"cg\"><stop offset=\"0\" stop-color=\"#fff2b0\" stop-opacity=\".9\"/><stop offset=\"1\" stop-color=\"#ffd86a\" stop-opacity=\"0\"/></radialGradient>";

        /// <summary>A hit's burst (view.js STARP), its middle at (0, 0), about 120 px across.</summary>
        public const string Burst = "<g transform=\"scale(.66)\"><path d=\"M0-50l12 24 24-18-4 30 32-2-24 20 26 18-32 2 6 30-24-18-14 26-12-28-26 16 6-30-32-4 26-18-24-22 32 2-4-30 24 18z\" fill=\"#ffd23d\" stroke=\"#4a2a18\" stroke-width=\"5\" stroke-linejoin=\"round\"/><path transform=\"scale(.66)\" d=\"M0-50l12 24 24-18-4 30 32-2-24 20 26 18-32 2 6 30-24-18-14 26-12-28-26 16 6-30-32-4 26-18-24-22 32 2-4-30 24 18z\" fill=\"#fff3b0\"/></g>";

        // ---- words ----------------------------------------------------------------------------------------------------------
        /// <summary>Outlined lettering (view.js `out` / the canvas words: Fredoka, a thick dark edge under the fill), as its
        /// own SVG `size` px high: (markup, w, h).</summary>
        public static (string svg, float w, float h) Word(string text, float size, string fill, string edge = BR, string font = Display, float edgeK = 0.3f)
        {
            var st = new TextStyle { Font = font, Size = size };
            float sw = size * edgeK;
            float w = (float)Math.Ceiling(UiSvg.BoxWidth(text, st) + sw * 2 + 4), h = (float)Math.Ceiling(size * 1.3 + sw);
            var f = UiFont.Get(font);
            double k = (double)size / f.UnitsPerEm;
            var s = new UiSvg(w, h);
            float x = sw + 2, y = size * 0.98f + sw / 2;
            s.Glyphs(text, x, y, font, size, 0, edge, $"stroke=\"{edge}\" stroke-width=\"{F(sw / k)}\" stroke-linejoin=\"round\"");
            s.Glyphs(text, x, y, font, size, 0, fill);
            return (s.Markup, w, h);
        }

        // ---- the HUD (dp) ---------------------------------------------------------------------------------------------------
        /// <summary>The fun bar (view.js hBar) `w` dp wide, filled `f` (0..1), its three stars lit as reached (40 %, 70 %,
        /// 100 %): one drawing (redrawn as the fill moves on by a step). Stars -1: Blitz's bar to the next night (a moon at
        /// its end, gold when full).</summary>
        public static (string svg, float w, float h) FunBar(float w, double f, int stars)
        {
            float h = 30, tx = 10, tw = w - 20;
            var s = new UiSvg(w + 8, h + 8);
            s.Def("<linearGradient id=\"fm\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffd86b\"/><stop offset=\".5\" stop-color=\"#ff8fb4\"/><stop offset=\"1\" stop-color=\"#ef5f95\"/></linearGradient>");
            s.Def("<linearGradient id=\"wd\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9693c\"/><stop offset=\"1\" stop-color=\"#7a4522\"/></linearGradient>");
            s.Raw($"<rect x=\"0\" y=\"0\" width=\"{F(w)}\" height=\"{F(h)}\" rx=\"{F(h / 2)}\" fill=\"{BR}\"/><rect x=\"2.5\" y=\"2.5\" width=\"{F(w - 5)}\" height=\"{F(h - 6)}\" rx=\"{F(h / 2 - 2.5)}\" fill=\"url(#wd)\"/>");
            s.Raw($"<rect x=\"{F(tx)}\" y=\"7\" width=\"{F(tw)}\" height=\"15\" rx=\"7.5\" fill=\"{BR}\"/>");
            double fw = Math.Max(0, Math.Min(1, f)) * (tw - 3);
            if (fw > 1)
            {
                s.Raw($"<rect x=\"{F(tx + 1.5)}\" y=\"8.5\" width=\"{F(Math.Max(12, fw))}\" height=\"12\" rx=\"6\" fill=\"url(#fm)\"/>");
                if (fw > 16) s.Raw($"<rect x=\"{F(tx + 6)}\" y=\"10\" width=\"{F(fw - 12)}\" height=\"3\" rx=\"1.5\" fill=\"#fff\" opacity=\".55\"/>");
            }
            // (Blitz, stars -1: the bar leads to the next night: a moon at its end, no stars)
            if (stars < 0)
            {
                double mx = tx + tw - 8;
                s.Raw($"<g transform=\"translate({F(mx)} 14.5)\"><circle r=\"13\" fill=\"{BR}\"/><path d=\"M3.5-9.5a10 10 0 1 0 6 13.2A8 8 0 0 1 3.5-9.5Z\" fill=\"{(f >= 1 ? "#ffe27a" : "#cfc4ec")}\" stroke=\"{BR}\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/></g>");
                return (s.Markup, w + 8, h + 8);
            }
            double[] at = { 0.4, 0.7, 1 };
            for (int i = 0; i < 3; i++)
            {
                double sx = tx + tw * at[i] - (i == 2 ? 10 : 0);
                s.Raw($"<path transform=\"translate({F(sx)} 14.5) scale(.95)\" d=\"M0-12l3.7 7.6 8.3 1.2-6 5.9 1.4 8.3L0 7.1l-7.4 3.9 1.4-8.3-6-5.9 8.3-1.2z\" fill=\"{(i < stars ? "#ffd23d" : "#9f8fb8")}\" stroke=\"{BR}\" stroke-width=\"2.4\" stroke-linejoin=\"round\"/>");
            }
            return (s.Markup, w + 8, h + 8);
        }

        /// <summary>The multiplier's badge (view.js hM): ×n in an orange disc.</summary>
        public static (string svg, float w, float h) MultBadge(int n, bool hot)
        {
            var s = new UiSvg(60, 60);
            s.Raw($"<circle cx=\"30\" cy=\"30\" r=\"27\" fill=\"{BR}\"/><circle cx=\"30\" cy=\"30\" r=\"23.5\" fill=\"{(hot ? "#ff6a3d" : "#c98a5a")}\"/><circle cx=\"30\" cy=\"30\" r=\"23.5\" fill=\"none\" stroke=\"#ffd23d\" stroke-width=\"4\"/>");
            var (wd, ww, wh) = Word("×" + n, 22, "#fff");
            s.Drawing(Inner(wd), 30 - ww / 2, 30 - wh / 2 + 1, ww, wh);
            return (s.Markup, 60, 60);
        }

        /// <summary>The hearts' pill (view.js hH): `max` hearts, `left` of them full.</summary>
        public static (string svg, float w, float h) Hearts(int left, int max)
        {
            float w = 30 + max * 28, h = 46;
            var s = new UiSvg(w, h);
            s.Raw($"<rect x=\"0\" y=\"0\" width=\"{F(w)}\" height=\"{F(h)}\" rx=\"23\" fill=\"{BR}\"/><rect x=\"3\" y=\"3\" width=\"{F(w - 6)}\" height=\"{F(h - 6)}\" rx=\"20\" fill=\"#fff6e4\"/>");
            for (int i = 0; i < max; i++)
                s.Raw($"<path transform=\"translate({F(29 + i * 28)} 22)\" d=\"M0 11l-10.5-10a6.6 6.6 0 0 1 10.5-8a6.6 6.6 0 0 1 10.5 8z\" fill=\"{(i < left ? "#ff4f6d" : "#d9c9bb")}\" stroke=\"{BR}\" stroke-width=\"2.6\" stroke-linejoin=\"round\"/>");
            return (s.Markup, w, h);
        }

        /// <summary>A pill with an icon (the clock, a coin, a feather) and a line: the clock's "0:24", Blitz's score.</summary>
        public static (string svg, float w, float h) Pill(string text, string icon, string color = INK, float minW = 106)
        {
            var st = new TextStyle { Font = Display, Size = 20, Color = color };
            float tw = UiSvg.BoxWidth(text, st), w = Math.Max(minW, tw + 52), h = 38;
            var s = new UiSvg(w, h);
            s.Raw($"<rect x=\"0\" y=\"0\" width=\"{F(w)}\" height=\"{F(h)}\" rx=\"19\" fill=\"{BR}\"/><rect x=\"3\" y=\"3\" width=\"{F(w - 6)}\" height=\"{F(h - 7)}\" rx=\"15.5\" fill=\"#fff6e4\"/>");
            s.Raw(icon);
            s.Text(text, 36, (h - 3 - UiSvg.LineBox(st)) / 2, st, w - 44, 0.5f);
            return (s.Markup, w, h);
        }
        public const string ClockIcon = "<circle cx=\"20\" cy=\"17.5\" r=\"9.5\" fill=\"#8fd0f2\" stroke=\"#4a2a18\" stroke-width=\"2.6\"/><path d=\"M20 17.5v-5.5M20 17.5l4 2\" stroke=\"#4a2a18\" stroke-width=\"2.2\" stroke-linecap=\"round\"/>";
        public const string StarIcon = "<path transform=\"translate(20 17.5) scale(.85)\" d=\"M0-12l3.7 7.6 8.3 1.2-6 5.9 1.4 8.3L0 7.1l-7.4 3.9 1.4-8.3-6-5.9 8.3-1.2z\" fill=\"#ffd23d\" stroke=\"#4a2a18\" stroke-width=\"2.4\" stroke-linejoin=\"round\"/>";
        public const string FeatherIcon = "<g transform=\"translate(20 18) rotate(24) scale(.72)\"><path d=\"M0 14C-9 6-8-9 0-16C8-9 9 6 0 14Z\" fill=\"#fff\" stroke=\"#8a6fb0\" stroke-width=\"2.4\"/><path d=\"M0 18V-10\" stroke=\"#8a6fb0\" stroke-width=\"2\"/></g>";

        /// <summary>The hold ring (view.js hHold): its two lines and colour by the state, 140 x 140 about its middle.</summary>
        public static (string svg, float w, float h) HoldRing(string l1, string l2, string col, bool dashed)
        {
            var s = new UiSvg(140, 140);
            s.Raw($"<circle cx=\"70\" cy=\"70\" r=\"64\" fill=\"none\" stroke=\"#fff\" stroke-width=\"5\" opacity=\".55\"{(dashed ? " stroke-dasharray=\"14 10\"" : "")}/>");
            s.Raw($"<circle cx=\"70\" cy=\"70\" r=\"46\" fill=\"{col}\" opacity=\".78\"/><circle cx=\"70\" cy=\"70\" r=\"46\" fill=\"none\" stroke=\"#fff\" stroke-width=\"4\"/>");
            var (a, aw, ah) = Word(l1, l1.Length > 5 ? 19 : 25, "#fff", BR, Display, 0.28f);
            var (b, bw, bh) = Word(l2, l2.Length > 9 ? 12 : 15, "#fff", BR, Display, 0.28f);
            s.Drawing(Inner(a), 70 - aw / 2, 70 - ah + 6, aw, ah);
            s.Drawing(Inner(b), 70 - bw / 2, 70 + 2, bw, bh);
            return (s.Markup, 140, 140);
        }

        /// <summary>The app's orange back orb (view.js orb), 62 x 66.</summary>
        public const string BackOrb = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"62\" height=\"66\" viewBox=\"0 0 62 66\"><circle cx=\"31\" cy=\"35\" r=\"31\" fill=\"#4a2a18\"/><circle cx=\"31\" cy=\"31\" r=\"31\" fill=\"#6e3c1b\"/><circle cx=\"31\" cy=\"31\" r=\"27.5\" fill=\"#fff\"/><circle cx=\"31\" cy=\"31\" r=\"24.5\" fill=\"#f98a37\"/><path d=\"M36 20L25 31l11 11\" stroke=\"#fff\" stroke-width=\"5\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></svg>";

        /// <summary>A small pill: LEVEL 3, HARD (view.js .pill), `h` high.</summary>
        public static void TagPill(UiSvg s, string text, float x, float y, string bg, float h = 20)
        {
            var st = new TextStyle { Font = Display, Size = h * 0.62f, Color = "#fff", LetterSpacing = 0.8f };
            float w = UiSvg.BoxWidth(text, st) + h * 1.1f;
            s.Box(x, y, w, h, new BoxStyle { Background = bg, Radius = h / 2, BorderWidth = 2.5f, BorderColor = "#fff" });
            s.Text(text, x, y + (h - UiSvg.LineBox(st)) / 2, st, w, 0.5f);
        }
        /// <summary>The picture pop-ups' arrow between two pictures (SleepFlowView: 1 › 2 › 3).</summary>
        public static (string svg, float w, float h) StripArrow() => (StripArrowSvg, 20, 30);
        const string StripArrowSvg = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"20\" height=\"30\" viewBox=\"0 0 20 30\"><path d=\"M5 4l11 11l-11 11\" fill=\"none\" stroke=\"#4a2a18\" stroke-width=\"9\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M5 4l11 11l-11 11\" fill=\"none\" stroke=\"#ffd76a\" stroke-width=\"5\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></svg>";
        public static float TagPillW(string text, float h = 20) => UiSvg.BoxWidth(text, new TextStyle { Font = Display, Size = h * 0.62f, LetterSpacing = 0.8f }) + h * 1.1f;

        // ---- buttons and cards (dp) ------------------------------------------------------------------------------------------
        /// <summary>The prototype's buttons (.b gold, .b.alt cream, .b.hot pink), w x h, with their label.</summary>
        public static void Button(UiSvg s, string label, float x, float y, float w, float h, string kind = "gold", bool off = false)
        {
            string[] g; string edge, text;
            switch (off ? "off" : kind)
            {
                case "cream": g = new[] { "#fffdf7", "#f3e3c8" }; edge = BR2; text = BR2; break;
                case "pink": g = new[] { "#ff9ec4", "#ef5f95" }; edge = "#8f2454"; text = "#fff"; break;
                case "purple": g = new[] { "#c9a2ff", "#8f63ea" }; edge = "#4b2a9c"; text = "#fff"; break;
                case "green": g = new[] { "#a6e58a", "#4cae5c" }; edge = "#2b6e33"; text = "#fff"; break;
                case "red": g = new[] { "#ffa08f", "#e0533d" }; edge = "#8a2417"; text = "#fff"; break;
                case "off": g = new[] { "#e9e1d6", "#c9bcab" }; edge = "#8c7b68"; text = "#fff"; break;
                default: g = new[] { "#ffe36e", "#ffb01f", "#ff9f1a" }; edge = "#a5540c"; text = "#fff"; break;
            }
            float r = h / 2, lip = Math.Max(3, h * 0.11f);
            s.Box(x, y + lip, w, h, new BoxStyle { Background = edge, Radius = r });
            s.Box(x, y, w, h, new BoxStyle { Gradient = g, Radius = r, BorderWidth = Math.Max(2.5f, h * 0.055f), BorderColor = edge });
            s.Box(x + 3.5f, y + 3.5f, w - 7, h - 7, new BoxStyle { Radius = r - 3.5f, BorderWidth = Math.Max(2, h * 0.05f), BorderColor = "rgba(255,255,255,0.9)" });
            float size = h * 0.42f;
            if (text == "#fff")
            {
                var (wd, ww, wh) = Word(label, size, "#fff", edge, Display, 0.26f);
                s.Drawing(Inner(wd), x + (w - ww) / 2, y + (h - wh) / 2 + size * 0.06f, ww, wh);
            }
            else
            {
                var st = new TextStyle { Font = Display, Size = size, Color = text, LetterSpacing = 0.6f };
                s.Text(label, x, y + (h - UiSvg.LineBox(st)) / 2, st, w, 0.5f);
            }
        }

        /// <summary>The prototype's card (.card: cream paper, a white rim, a brown edge and lip), w x h.</summary>
        public static void Card(UiSvg s, float x, float y, float w, float h, float r = 26)
        {
            s.Box(x, y + 9, w, h, new BoxStyle { Background = BR2, Radius = r, Shadows = new[] { new Shadow("rgba(20,8,30,0.45)", 0, 12, 24) } });
            s.Box(x, y, w, h, new BoxStyle { Gradient = new[] { "#fffaf0", "#f8e6c9" }, Radius = r, BorderWidth = 4, BorderColor = BR2 });
            s.Box(x + 4, y + 4, w - 8, h - 8, new BoxStyle { Radius = r - 4, BorderWidth = 3.5f, BorderColor = "#ffffff" });
        }

        /// <summary>A heading in the card's gold-on-brown (view.js .card h2).</summary>
        public static void Heading(UiSvg s, string text, float cx, float y, float size = 24)
        {
            var (wd, ww, wh) = Word(text, size, "#ffc531", BR2, Display, 0.36f);
            s.Drawing(Inner(wd), cx - ww / 2, y, ww, wh);
        }

        /// <summary>A line of text wrapped to `w`, its lines' tops from y: the bottom it reached.</summary>
        public static float Wrap(UiSvg s, string text, float x, float y, float w, TextStyle st, float align = 0, float lineH = 0)
        {
            float lh = lineH > 0 ? lineH : UiSvg.LineBox(st) * 1.05f;
            var words = text.Split(' ');
            var line = new StringBuilder();
            foreach (var word in words)
            {
                string tryL = line.Length == 0 ? word : line + " " + word;
                if (line.Length > 0 && UiSvg.BoxWidth(tryL, st) > w) { s.Text(line.ToString(), x, y, st, w, align); y += lh; line.Clear().Append(word); }
                else { line.Clear().Append(tryL); }
            }
            if (line.Length > 0) { s.Text(line.ToString(), x, y, st, w, align); y += lh; }
            return y;
        }

        /// <summary>An &lt;svg&gt;'s inner markup (its defs kept, ids made unique by `pre`).</summary>
        public static string Inner(string svg)
        {
            int a = svg.IndexOf('>') + 1, b = svg.LastIndexOf("</svg>", StringComparison.Ordinal);
            if (a <= 0 || b < a) return svg;
            var inner = svg.Substring(a, b - a);
            int n = System.Threading.Interlocked.Increment(ref _uid);
            string pre = "w" + n.ToString(CultureInfo.InvariantCulture) + "-";
            return inner.Replace("id=\"", "id=\"" + pre).Replace("href=\"#", "href=\"#" + pre).Replace("url(#", "url(#" + pre);
        }
        static int _uid;

        /// <summary>A meter (the squad's energy): a rounded track `w` x `h`, filled `v` (0..100), green / yellow / red.</summary>
        public static void Meter(UiSvg s, float x, float y, float w, float h, double v)
        {
            v = Math.Max(0, Math.Min(100, v));
            string[] c = v >= 60 ? new[] { "#b6f08a", "#4cae5c" } : v >= 30 ? new[] { "#ffe27a", "#f0a52c" } : new[] { "#ffb0a0", "#e0533d" };
            s.Box(x, y, w, h, new BoxStyle { Background = "#4a2a18", Radius = h / 2 });
            float fw = (float)((w - 3) * v / 100);
            if (fw > 0.5f) s.Box(x + 1.5f, y + 1.5f, Math.Max(h - 3, fw), h - 3, new BoxStyle { Gradient = c, Radius = (h - 3) / 2 });
        }
        public static string MeterColor(double v) => v >= 60 ? "#3c9a4c" : v >= 30 ? "#d98a1a" : "#d8402f";
    }
}
