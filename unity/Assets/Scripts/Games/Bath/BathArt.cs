// Bubble Scrub's drawings (2026-12-08): the pieces the game draws over its bathroom picture, ported from the sketch's
// game.js markup (prototypes/bubble-scrub): the HUD (the name and its BATH n OF m tag, the CLEAN bar, the bathed
// count, the thermometer, the TAP! and GRAB IT! glows, the tools down the right and what each cleans, the step under the
// tub), the water over a squishy's middle, and the cards (who needs a bath, the result) in the app's look. The pictures
// the game only moves about (the tub, the shower, suds, dirt, drops...) are cut to Resources/Bath by
// tools/unity/bath-test/cut-art.mjs; Box gives each one's box. Everything is in the sketch's stage px (1170 x 540) unless
// it says dp. Pure C#.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SquishSquad.Games.Sleep;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;

namespace SquishSquad.Games.Bath
{
    public static class BathArt
    {
        public const double StageW = 1170, StageH = 540;
        public const string BR = "#4a2a18", BR2 = "#6e3c1b", INK = "#5a3320", Display = "Fredoka_700Bold", Body = "Nunito_800ExtraBold";
        public static string F(double v) => UiSvg.F(v);

        // ---- the pictures (Resources/Bath, cut-art.mjs: [x, y, w, h] in stage px; the small ones about their own 0, 0) ----
        static readonly Dictionary<string, double[]> Boxes = new Dictionary<string, double[]>
        {
            ["room"] = new double[] { 0, 0, 1170, 540 },
            ["tub-back"] = new double[] { 286, 296, 598, 68 }, ["tub-front"] = new double[] { 284, 318, 602, 204 },
            // the six tubs (2026-12-13, tools/unity/bath-test/tubs.mjs: each Primary Tub, wider the more it holds)
            ["tub-back-1"] = new double[] { 317, 296, 536, 68 }, ["tub-front-1"] = new double[] { 309, 296, 552, 226 },
            ["tub-back-2"] = new double[] { 299, 296, 572, 68 }, ["tub-front-2"] = new double[] { 291, 296, 588, 226 },
            ["tub-back-3"] = new double[] { 286, 296, 598, 68 }, ["tub-front-3"] = new double[] { 278, 296, 614, 226 },
            ["tub-back-4"] = new double[] { 261, 296, 648, 68 }, ["tub-front-4"] = new double[] { 253, 296, 664, 226 },
            ["tub-back-5"] = new double[] { 234, 296, 702, 68 }, ["tub-front-5"] = new double[] { 226, 296, 718, 226 },
            ["tub-back-6"] = new double[] { 199, 296, 772, 68 }, ["tub-front-6"] = new double[] { 191, 296, 788, 226 },
            ["taps"] = new double[] { 298, 262, 120, 74 }, ["shower"] = new double[] { 834, 144, 54, 162 }, ["shower-head"] = new double[] { 834, 118, 64, 64 },
            ["mat"] = new double[] { 28, 466, 288, 62 }, ["towel"] = new double[] { 884, 474, 174, 58 },
            ["foam"] = new double[] { -17, -17, 34, 34 }, ["mud"] = new double[] { -24, -24, 48, 48 }, ["ear"] = new double[] { -15, -15, 30, 30 },
            ["head"] = new double[] { -26, -26, 52, 44 }, ["mudsmall"] = new double[] { -13, -13, 26, 26 },
            ["stink"] = new double[] { -16, -50, 32, 36 }, ["tickle"] = new double[] { -40, -32, 80, 66 },
            ["spark"] = new double[] { -12, -12, 24, 24 }, ["drop"] = new double[] { -6, -9, 12, 16 }, ["wax"] = new double[] { -5, -5, 10, 10 },
            ["steam"] = new double[] { -12, -12, 24, 24 }, ["pop"] = new double[] { -12, -12, 24, 24 }, ["dripdot"] = new double[] { -4, -4, 8, 8 },
            ["ring-far"] = new double[] { -203, -19, 406, 20 }, ["ring-near"] = new double[] { -203, -1, 406, 20 },
            ["crown"] = new double[] { -52, -106, 72, 112 }, ["gel"] = new double[] { -12, -13, 24, 25 }, ["gloss"] = new double[] { -50, 0, 100, 100 },
            ["spray"] = new double[] { -74, 0, 148, 144 }, ["shower-hand"] = new double[] { -23, -33, 46, 46 }, ["hose-o"] = new double[] { -5, -5, 30, 10 }, ["hose-i"] = new double[] { -5, -5, 30, 10 },
            ["sponge"] = new double[] { -27, -19, 54, 38 }, ["bottle"] = new double[] { -22, -24, 44, 56 }, ["stream"] = new double[] { -6, -45, 12, 46 },
            ["swab"] = new double[] { -12, -10, 84, 20 },
        };
        /// <summary>A picture's box (its name without the tier's or the variant's number: "tub-front-3", "foam-w2" -> "tub-front",
        /// "foam").</summary>
        public static double[] Box(string name)
        {
            if (Boxes.TryGetValue(name, out var b)) return b;
            int i = name.LastIndexOf('-');
            if (i > 0 && Boxes.TryGetValue(name.Substring(0, i), out b)) return b;
            string t = name.TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9');
            if (t.EndsWith("-w") || t.EndsWith("-p")) t = t.Substring(0, t.Length - 2);
            return Boxes.TryGetValue(t, out b) ? b : new double[] { 0, 0, 10, 10 };
        }

        // ---- the tools (game.js TOOLS, ICON) ---------------------------------------------------------------------------
        public static readonly string[] ToolId = { "sponge", "shampoo", "swab", "rinse" };
        public static readonly string[] ToolName = { "SPONGE", "SHAMPOO", "EAR PICK", "WATER" };
        public static readonly string[] ToolKind = { "mud", "head", "ear", "foam" };
        public static int ToolIndex(string id) => Array.IndexOf(ToolId, id);
        public static readonly Dictionary<string, string> Icon = new Dictionary<string, string>
        {
            ["sponge"] = $"<rect x=\"-15\" y=\"-10\" width=\"30\" height=\"20\" rx=\"6\" fill=\"#ffe36e\" stroke=\"{BR}\" stroke-width=\"2.4\"/><rect x=\"-15\" y=\"4\" width=\"30\" height=\"6\" rx=\"3\" fill=\"#7fcf7a\" stroke=\"{BR}\" stroke-width=\"2\"/><circle cx=\"-6\" cy=\"-3\" r=\"1.8\" fill=\"#e0b53a\"/><circle cx=\"3\" cy=\"-5\" r=\"1.8\" fill=\"#e0b53a\"/><circle cx=\"8\" cy=\"0\" r=\"1.6\" fill=\"#e0b53a\"/>",
            ["shampoo"] = $"<rect x=\"-9\" y=\"-12\" width=\"18\" height=\"24\" rx=\"5\" fill=\"#ff9ec4\" stroke=\"{BR}\" stroke-width=\"2.4\"/><rect x=\"-4\" y=\"-18\" width=\"8\" height=\"7\" fill=\"#fff\" stroke=\"{BR}\" stroke-width=\"2\"/><circle cx=\"8\" cy=\"-16\" r=\"4\" fill=\"#fff\" stroke=\"#9fd8f0\" stroke-width=\"1.5\"/>",
            ["swab"] = $"<path d=\"M-12 10L12 -10\" stroke=\"#fff\" stroke-width=\"5\" stroke-linecap=\"round\"/><path d=\"M-12 10L12 -10\" stroke=\"{BR}\" stroke-width=\"1.4\"/><ellipse cx=\"-12\" cy=\"10\" rx=\"6\" ry=\"5\" fill=\"#fff\" stroke=\"{BR}\" stroke-width=\"2\"/><ellipse cx=\"12\" cy=\"-10\" rx=\"6\" ry=\"5\" fill=\"#fff\" stroke=\"{BR}\" stroke-width=\"2\"/>",
            ["rinse"] = $"<g transform=\"rotate(-30)\"><rect x=\"-4\" y=\"0\" width=\"8\" height=\"18\" rx=\"3\" fill=\"#dfe8ec\" stroke=\"{BR}\" stroke-width=\"2\"/><ellipse cy=\"-2\" rx=\"14\" ry=\"7\" fill=\"#dfe8ec\" stroke=\"{BR}\" stroke-width=\"2.2\"/></g><path d=\"M4 10v6M10 8v6M-2 12v6\" stroke=\"#5ab0d8\" stroke-width=\"2.6\" stroke-linecap=\"round\"/>",
        };
        public const string TubIcon = "<path d=\"M-11 -2h22q0 9-11 9t-11-9z\" fill=\"#fff\" stroke=\"#4a2a18\" stroke-width=\"2\"/><circle cx=\"-4\" cy=\"-6\" r=\"3\" fill=\"#bfe9fa\" stroke=\"#4a2a18\" stroke-width=\"1.2\"/><circle cx=\"3\" cy=\"-7\" r=\"2.4\" fill=\"#bfe9fa\" stroke=\"#4a2a18\" stroke-width=\"1.2\"/>";
        public const string Feather = "<path d=\"M-12 12C-6-2 2-10 12-14C10-4 2 6-10 12z\" fill=\"#ffd6e4\" stroke=\"#4a2a18\" stroke-width=\"2.2\" stroke-linejoin=\"round\"/><path d=\"M-12 12L6-6\" stroke=\"#4a2a18\" stroke-width=\"1.6\"/>";
        public const string Thermo = "<rect x=\"-5\" y=\"-15\" width=\"10\" height=\"22\" rx=\"5\" fill=\"#fff6e4\" stroke=\"#4a2a18\" stroke-width=\"2.2\"/><circle cy=\"9\" r=\"7\" fill=\"#5aa9ff\" stroke=\"#4a2a18\" stroke-width=\"2.2\"/><rect x=\"-2\" y=\"-4\" width=\"4\" height=\"12\" fill=\"#5aa9ff\"/>";

        static string Svg(double w, double h, string body, string defs = "") =>
            $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(w)}\" height=\"{F(h)}\" viewBox=\"0 0 {F(w)} {F(h)}\" overflow=\"visible\"><defs>{defs}</defs>{body}</svg>";

        /// <summary>game.js outText: Fredoka with a thick dark edge, its middle at x (or its start), the baseline at y.</summary>
        static void Out(UiSvg s, string text, float x, float y, float size, string fill, string edge = BR, bool start = false)
        {
            var st = new TextStyle { Font = Display, Size = size };
            float w = UiSvg.BoxWidth(text, st), x0 = start ? x : x - w / 2;
            var f = UiFont.Get(Display);
            double k = (double)size / f.UnitsPerEm;
            s.Glyphs(text, x0, y, Display, size, 0, edge, $"stroke=\"{edge}\" stroke-width=\"{F(size * 0.28 / k)}\" stroke-linejoin=\"round\"");
            s.Glyphs(text, x0, y, Display, size, 0, fill);
        }

        // ---- the HUD (stage px, drawn once per what they show) ---------------------------------------------------------
        /// <summary>Who's in the tub and the BATH n OF m tag (game.js drawHud, its g at 92, 22): its box from 0, 0.</summary>
        public static (string svg, float w, float h) NameTag(string name, int n, int of)
        {
            var st = new TextStyle { Font = Display, Size = 30 };
            float w = Math.Max(UiSvg.BoxWidth(name, st) + 16, 116), h = 70;
            var s = new UiSvg(w, h);
            Out(s, name, 0, 30, 30, "#fff0c4", BR, true);
            string tag = "BATH " + n.ToString(CultureInfo.InvariantCulture) + " OF " + of.ToString(CultureInfo.InvariantCulture);
            s.Raw($"<rect x=\"0\" y=\"44\" width=\"112\" height=\"22\" rx=\"11\" fill=\"#fff\"/><rect x=\"2\" y=\"46\" width=\"108\" height=\"18\" rx=\"9\" fill=\"#ff8a3d\"/>");
            var ts = new TextStyle { Font = Display, Size = 12.5f, Color = "#fff", LetterSpacing = 0.6f };
            s.Text(tag, 0, 46 + (18 - UiSvg.LineBox(ts)) / 2, ts, 112, 0.5f);
            return (s.Markup, w, h);
        }

        public const float BarX = 440, BarW = 262;   // the CLEAN bar's place (game.js MX, MW)
        /// <summary>The CLEAN bar's word and its track (from x = BarX - 80, y = 14).</summary>
        public static (string svg, float w, float h) CleanTrack()
        {
            float w = BarW + 86, h = 42; var s = new UiSvg(w, h);
            float mx = 80;
            Out(s, "CLEAN", mx - 46, 30, 20, "#ffe27a");
            s.Raw($"<rect x=\"{F(mx)}\" y=\"6\" width=\"{F(BarW)}\" height=\"30\" rx=\"15\" fill=\"{BR}\"/><rect x=\"{F(mx + 2.5)}\" y=\"8.5\" width=\"{F(BarW - 5)}\" height=\"24\" rx=\"12\" fill=\"#8a5530\"/><rect x=\"{F(mx + 10)}\" y=\"13\" width=\"{F(BarW - 20)}\" height=\"15\" rx=\"7.5\" fill=\"{BR}\"/>");
            return (s.Markup, w, h);
        }
        /// <summary>The bar's fill at its fullest (BarW - 23 x 12): cut to its width by the piece's clip.</summary>
        public static (string svg, float w, float h) CleanFill()
        {
            float w = BarW - 23, h = 12;
            return (Svg(w, h, $"<rect x=\"0\" y=\"0\" width=\"{F(w)}\" height=\"{F(h)}\" rx=\"6\" fill=\"url(#cg)\"/>", "<linearGradient id=\"cg\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#c9f3ff\"/><stop offset=\"1\" stop-color=\"#3fb4e8\"/></linearGradient>"), w, h);
        }
        public static (string svg, float w, float h) CleanMark() => (Svg(3, 19, "<rect x=\"0\" y=\"0\" width=\"3\" height=\"19\" rx=\"1.5\" fill=\"#fff\" opacity=\".85\"/>"), 3, 19);
        /// <summary>A number in outlined white (the bar's percent), its middle at w / 2.</summary>
        public static (string svg, float w, float h) Small(string text, float size, string fill)
        {
            var st = new TextStyle { Font = Display, Size = size };
            float w = UiSvg.BoxWidth(text, st) + size, h = size * 1.5f; var s = new UiSvg(w, h);
            Out(s, text, w / 2, size * 1.05f, size, fill);
            return (s.Markup, w, h);
        }
        /// <summary>How many bathed of how many (game.js pillTxt with the tub), 112 x 38.</summary>
        public static (string svg, float w, float h) CountPill(int done, int of)
        {
            float w = 112, h = 38; var s = new UiSvg(w, h);
            s.Raw($"<rect x=\"0\" y=\"0\" width=\"{F(w)}\" height=\"38\" rx=\"19\" fill=\"{BR}\"/><rect x=\"3\" y=\"3\" width=\"{F(w - 6)}\" height=\"31\" rx=\"15.5\" fill=\"#fff6e4\"/><g transform=\"translate(20 18)\">{TubIcon}</g>");
            var st = new TextStyle { Font = Display, Size = 20, Color = INK };
            string t = done.ToString(CultureInfo.InvariantCulture) + " / " + of.ToString(CultureInfo.InvariantCulture);
            s.Text(t, 36, (35 - UiSvg.LineBox(st)) / 2, st, w - 44, 0.5f);
            return (s.Markup, w, h);
        }

        // the thermometer by the hot tap (game.js, its middle at 268, 246): the tube (drawn once), its column (cut to the
        // warmth by its clip) and bulb in the state's colour, and the word under it
        public static (string svg, float w, float h) ThermoTube() =>
            (Svg(32, 122, $"<rect x=\"2\" y=\"2\" width=\"28\" height=\"118\" rx=\"14\" fill=\"{BR}\"/><rect x=\"6\" y=\"6\" width=\"20\" height=\"110\" rx=\"10\" fill=\"#fff6e4\"/><rect x=\"6\" y=\"{F(6 + 110 * 0.62)}\" width=\"20\" height=\"2\" fill=\"#5aa9ff\"/>"), 32, 122);
        /// <summary>The column at its fullest (10 x 96, from the tube's middle 0 at its top) and the bulb, in one colour: box
        /// (-18, -60, 36, 120) about the thermometer's middle.</summary>
        public static (string svg, float w, float h) ThermoFill(string col) =>
            (Svg(36, 120, $"<rect x=\"13\" y=\"0\" width=\"10\" height=\"98\" rx=\"5\" fill=\"{col}\"/><circle cx=\"18\" cy=\"100\" r=\"16\" fill=\"{col}\" stroke=\"{BR}\" stroke-width=\"3\"/>"), 36, 120);

        /// <summary>The hot tap's glow when the water's cooling (game.js: a ring, an arrow, TAP!), about the tap at 0, 0:
        /// box (-40, -100, 80, 140).</summary>
        public static (string svg, float w, float h) TapGlow()
        {
            var s = new UiSvg(80, 140);
            s.Raw($"<g transform=\"translate(40 100)\"><circle r=\"28\" fill=\"#ffb08a\" fill-opacity=\".35\" stroke=\"#ff8a3d\" stroke-width=\"3.5\"/><g transform=\"translate(0 -54)\"><path d=\"M-8 -16h16v13h9l-17 17-17-17h9z\" fill=\"#ff8a3d\" stroke=\"{BR}\" stroke-width=\"2.6\" stroke-linejoin=\"round\"/></g></g>");
            Out(s, "TAP!", 40, 100 - 80, 17, "#ffe3cc");
            return (s.Markup, 80, 140);
        }
        /// <summary>The shower on its hook glowing when it's time to rinse (GRAB IT!), about the hook: box (-46, -76, 92, 116).</summary>
        public static (string svg, float w, float h) GrabGlow()
        {
            var s = new UiSvg(92, 116);
            s.Raw($"<circle cx=\"46\" cy=\"70\" r=\"34\" fill=\"#9fe0f8\" fill-opacity=\".35\" stroke=\"#3fa9dc\" stroke-width=\"3.5\"/>");
            Out(s, "GRAB IT!", 46, 76 - 54, 17, "#c9f3ff");
            return (s.Markup, 92, 116);
        }

        /// <summary>A tool down the right (game.js drawTray: 64 x 90, its circle's middle at 32, 32): picked (gold ring), the
        /// one to use now (a glow), or idle (dimmed by its piece's opacity).</summary>
        public static (string svg, float w, float h) ToolButton(int i, bool sel, bool hot)
        {
            var s = new UiSvg(80, 104);
            s.Raw("<g transform=\"translate(40 38)\">");
            if (hot) s.Raw("<circle r=\"37\" fill=\"#9fe0f8\" opacity=\".6\"/>");
            s.Raw($"<circle r=\"{(sel ? 33 : 28)}\" fill=\"{(sel ? "#ffd23d" : BR)}\"/><circle r=\"{(sel ? 28 : 25)}\" fill=\"#fff6e4\"/><g transform=\"scale({(sel ? "1.35" : "1.12")})\">{Icon[ToolId[i]]}</g>");
            s.Raw("</g>");
            Out(s, ToolName[i], 40, 38 + (sel ? 47 : 44), sel ? 13 : 11.5f, sel ? "#ffe27a" : "#fff6e4");
            return (s.Markup, 80, 104);
        }

        /// <summary>Beside a tool, what it cleans on this one and how much is left ("MUD ×2"), or done (a green tick):
        /// right-aligned to x = w (its middle at h / 2).</summary>
        public static (string svg, float w, float h) ToolLabel(string what, int left, bool now)
        {
            bool done = left == 0;
            float pw = left > 0 ? (what == "SUDS" ? 64 : 82) : 76, h = 30;
            var s = new UiSvg(pw, h);
            if (!done)
            {
                s.Raw($"<rect x=\"0\" y=\"0\" width=\"{F(pw)}\" height=\"30\" rx=\"15\" fill=\"{(now ? "#e0702c" : BR)}\"/><rect x=\"2.5\" y=\"2.5\" width=\"{F(pw - 5)}\" height=\"25\" rx=\"12.5\" fill=\"{(now ? "#fff1d6" : "#fff6e4")}\"/>");
                string t = what + (left > 0 && what != "SUDS" ? " ×" + left.ToString(CultureInfo.InvariantCulture) : "");
                var st = new TextStyle { Font = Display, Size = 15, Color = now ? "#c2561a" : INK };
                s.Text(t, 0, (30 - UiSvg.LineBox(st)) / 2, st, pw, 0.5f);
            }
            else
            {
                s.Raw($"<rect x=\"0\" y=\"0\" width=\"{F(pw)}\" height=\"30\" rx=\"15\" fill=\"#2f7a3a\"/><rect x=\"2.5\" y=\"2.5\" width=\"{F(pw - 5)}\" height=\"25\" rx=\"12.5\" fill=\"#5cc06a\"/><path d=\"M12 15l5 5 9-10\" stroke=\"#fff\" stroke-width=\"3.6\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
                var st = new TextStyle { Font = Display, Size = 15, Color = "#fff" };
                s.Text(what, 26, (30 - UiSvg.LineBox(st)) / 2, st, pw - 30, 0.5f);
            }
            return (s.Markup, pw, h);
        }

        /// <summary>The step under the tub (game.js drawHud's bar: 470 wide, its icon in a circle, the tool's and the
        /// dirt's names in orange), its box from 0, 0.</summary>
        public static (string svg, float w, float h) GuideBar(string text, string icon)
        {
            var st = new TextStyle { Font = Body, Size = 18, Color = INK };
            var lines = WrapLines(text, 38);
            float W = 470, Hh = lines.Count > 1 ? 64 : 48;
            var s = new UiSvg(W, Hh);
            s.Raw($"<rect x=\"0\" y=\"0\" width=\"{F(W)}\" height=\"{F(Hh)}\" rx=\"22\" fill=\"{BR}\"/><rect x=\"3\" y=\"3\" width=\"{F(W - 6)}\" height=\"{F(Hh - 6)}\" rx=\"19\" fill=\"#fffaf0\"/><circle cx=\"34\" cy=\"{F(Hh / 2)}\" r=\"20\" fill=\"#ffe9b0\"/><g transform=\"translate(34 {F(Hh / 2)})\">{icon}</g>");
            float sp = UiSvg.BoxWidth("a a", st) - UiSvg.BoxWidth("aa", st), lh = 22;
            for (int li = 0; li < lines.Count; li++)
            {
                float y = (lines.Count > 1 ? 27 + li * lh : 31) - 18 * 0.95f, x = 64;
                foreach (var word in lines[li].Split(' '))
                {
                    if (word.Length == 0) continue;
                    bool caps = IsCaps(word);
                    var ws = caps ? new TextStyle { Font = Body, Size = 18, Color = "#e0702c" } : st;
                    s.Text(word, x, y, ws);
                    x += UiSvg.BoxWidth(word, ws) + sp;
                }
            }
            return (s.Markup, W, Hh);
        }
        // a word of three capitals or more (the tool's and the dirt's names), its punctuation included
        static bool IsCaps(string w)
        {
            int caps = 0; foreach (char c in w) { if (char.IsLower(c)) return false; if (char.IsUpper(c)) caps++; }
            return caps >= 3;
        }
        static List<string> WrapLines(string t, int n)
        {
            var o = new List<string>(); var l = new StringBuilder();
            foreach (var w in t.Split(' '))
            {
                if (l.Length > 0 && l.Length + 1 + w.Length > n) { o.Add(l.ToString()); l.Clear().Append(w); }
                else { if (l.Length > 0) l.Append(' '); l.Append(w); }
            }
            if (l.Length > 0) o.Add(l.ToString());
            return o;
        }

        // ---- the water over a squishy's middle (game.js drawWater, drawn once per squishy: it doesn't redraw) -------------
        /// <summary>Its waist hw stage px: the water's tint over its middle, the glinting waterline and the ring of foam (more
        /// of it the soapier: soap 0 or 1), about (0, WL): box (-hw * 1.3 - 14, -22, 2 hw * 1.3 + 28, 50).</summary>
        public static (string inner, double x0, double y0, double w, double h, string defs) Waist(double hw, double soap, int seed)
        {
            var s = new StringBuilder();
            s.Append($"<ellipse cx=\"0\" cy=\"13\" rx=\"{F(hw * 1.22)}\" ry=\"17\" fill=\"url(#bw)\"/>");
            var d = new StringBuilder($"M{F(-hw * 1.08)} 0");
            for (int i = 1; i <= 8; i++) { double xx = -hw * 1.08 + i * hw * 0.27, yy = 3.2 * Math.Sin(i / 8.0 * Math.PI) + 1.3 * Math.Sin(seed + i * 1.7); d.Append($"L{F(xx)} {F(yy)}"); }
            s.Append($"<path d=\"{d}\" fill=\"none\" stroke=\"#e8f8ff\" stroke-width=\"3.2\" stroke-linecap=\"round\" opacity=\".9\"/><path d=\"{d}\" fill=\"none\" stroke=\"#7cc8ec\" stroke-width=\"1.4\" opacity=\".7\" transform=\"translate(0 3.5)\"/>");
            int n = 7 + (int)Math.Round(soap * 7);
            for (int i = 0; i < n; i++)
            {
                double t = i / (double)(n - 1), side = Math.Abs(t - 0.5) * 2, xx = -hw * 1.12 + t * hw * 2.24, r = (4.5 + 3.5 * side + 3 * soap) * (0.8 + 0.4 * ((i * 37 % 10) / 10.0)), yy = 1.5 + 3 * Math.Sin(t * Math.PI) - r * 0.35 + Math.Sin(seed * 0.7 + i * 2.3) * 1.1;
                s.Append($"<circle cx=\"{F(xx)}\" cy=\"{F(yy)}\" r=\"{F(r)}\" fill=\"url(#bb)\" stroke=\"#a9d6ec\" stroke-width=\"1.1\"/><circle cx=\"{F(xx - r * 0.35)}\" cy=\"{F(yy - r * 0.38)}\" r=\"{F(r * 0.22)}\" fill=\"#fff\"/>");
            }
            double x0 = -hw * 1.3 - 14, w = 2 * hw * 1.3 + 28;
            return (s.ToString(), x0, -22, w, 50, WaistDefs);
        }
        const string WaistDefs = "<radialGradient id=\"bw\"><stop offset=\"0\" stop-color=\"#6fc0e8\" stop-opacity=\".62\"/><stop offset=\".7\" stop-color=\"#8fd2f0\" stop-opacity=\".45\"/><stop offset=\"1\" stop-color=\"#8fd2f0\" stop-opacity=\"0\"/></radialGradient>"
            + "<radialGradient id=\"bb\" cx=\".36\" cy=\".32\" r=\".75\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\".62\" stop-color=\"#f3fbff\"/><stop offset=\"1\" stop-color=\"#bfe3f5\"/></radialGradient>";

        // ---- the cards (dp) ----------------------------------------------------------------------------------------------
        /// <summary>The title over the room (page.html #ttl: "Bubble Scrub", Scrub in bubble blue, a line under it), `k` dp per
        /// stage px: (markup, w, h), turned -3 degrees by its piece.</summary>
        public static (string svg, float w, float h) Title(float k)
        {
            float size = 64 * k, sw = 17 * k * 0.5f;
            var st = new TextStyle { Font = Display, Size = size };
            string a = "Bubble ", b = "Scrub";
            float wa = UiSvg.BoxWidth(a, st), wb = UiSvg.BoxWidth(b, st);
            var sub = new TextStyle { Font = Body, Size = 18 * k, Color = "#fff" };
            string line = "Scrub, rinse, and fill up their clean meter!";
            float w = Math.Max(wa + wb, UiSvg.BoxWidth(line, sub)) + sw * 2 + 8, h = size * 1.05f + 18 * k * 1.6f + sw * 2 + 10 * k;
            var s = new UiSvg(w, h);
            var f = UiFont.Get(Display); double kk = (double)size / f.UnitsPerEm;
            float x = sw + 2, y = size * 0.92f + sw;
            s.Glyphs(a + b, x, y, Display, size, 0, BR, $"stroke=\"{BR}\" stroke-width=\"{F(sw * 2 / kk)}\" stroke-linejoin=\"round\"");
            s.Glyphs(a, x, y, Display, size, 0, "#fff");
            s.Glyphs(b, x + wa, y, Display, size, 0, "#9fe0f8");
            var fb = UiFont.Get(Body); double kb = (double)sub.Size / fb.UnitsPerEm;
            float y2 = y + 10 * k + sub.Size * 1.1f;
            s.Glyphs(line, x, y2, Body, sub.Size, 0, BR, $"stroke=\"{BR}\" stroke-width=\"{F(8 * k / kb)}\" stroke-linejoin=\"round\"");
            s.Glyphs(line, x, y2, Body, sub.Size, 0, "#fff");
            return (s.Markup, w, h);
        }

        /// <summary>The cream card (page.html .card: a white rim inside a brown edge, its lip under it), w x h dp.</summary>
        public static void Card(UiSvg s, float x, float y, float w, float h, float k)
        {
            float r = 40 * k;
            s.Box(x, y + 14 * k, w, h, new BoxStyle { Background = BR2, Radius = r, Shadows = new[] { new Shadow("rgba(0,0,0,0.45)", 0, 26 * k, 40 * k) } });
            s.Box(x, y, w, h, new BoxStyle { Gradient = new[] { "#fffaf0", "#f8e6c9" }, Radius = r, BorderWidth = 5 * k, BorderColor = BR2 });
            s.Box(x + 5 * k, y + 5 * k, w - 10 * k, h - 10 * k, new BoxStyle { Radius = r - 5 * k, BorderWidth = 5 * k, BorderColor = "#ffffff" });
        }

        /// <summary>A heading in the card's gold on brown (page.html .card h2), its middle at cx.</summary>
        public static void Heading(UiSvg s, string text, float cx, float y, float size)
        {
            var (wd, ww, wh) = SleepArt.Word(text, size, "#ffc531", BR2, Display, 0.28f);
            s.Drawing(SleepArt.Inner(wd), cx - ww / 2, y, ww, wh);
        }

        /// <summary>A squishy's tile (page.html .sq: white, its picture's place, its name, its clean meter and "n% clean";
        /// picked: cream, a gold ring and a tick; clean: faded), w x h dp: the picture itself is a piece of its own.</summary>
        public static (string svg, float w, float h) Tile(string name, double m, bool on, float w, float h, float k)
        {
            var s = new UiSvg(w, h);
            bool clean = m >= 0.95;
            float r = 18 * k;
            if (on) s.Box(0, 0, w, h, new BoxStyle { Background = "#a5540c", Radius = r + 3 * k });
            s.Box(on ? 3 * k : 0, on ? 3 * k : 0, on ? w - 6 * k : w, on ? h - 6 * k : h, new BoxStyle { Background = on ? "#fff4cc" : "#ffffff", Radius = on ? r - 1 * k : r, BorderWidth = (on ? 3 : 2.5f) * k, BorderColor = on ? "#ffb01f" : "#ecd3a8" });
            var ns = new TextStyle { Font = Display, Size = 14 * k, Color = BR2 };
            s.Text(name, 2 * k, 92 * k, ns, w - 4 * k, 0.5f);
            float bx = 8 * k, by = 112 * k, bw = w - 16 * k, bh = 9 * k;
            s.Box(bx, by, bw, bh, new BoxStyle { Background = "#e9d9bf", Radius = bh / 2 });
            float fw = (float)(bw * Math.Max(0, Math.Min(1, m)));
            if (fw > 0.5f) s.Box(bx, by, Math.Max(bh, fw), bh, new BoxStyle { Background = MeterColor(m), Radius = bh / 2 });
            var ps = new TextStyle { Font = "Nunito_800ExtraBold", Size = 11.5f * k, Color = "#9a6a44" };
            s.Text(clean ? "Clean!" : ((int)Math.Round(m * 100)).ToString(CultureInfo.InvariantCulture) + "% clean", 2 * k, 124 * k, ps, w - 4 * k, 0.5f);
            if (on)
            {
                float cx = w - 17 * k, cy = 17 * k;
                s.Raw($"<circle cx=\"{F(cx)}\" cy=\"{F(cy)}\" r=\"{F(12 * k)}\" fill=\"#4cae5c\" stroke=\"#fff\" stroke-width=\"{F(2.5 * k)}\"/><path d=\"M{F(cx - 5.5 * k)} {F(cy)}l{F(4 * k)} {F(4 * k)} {F(7 * k)}-{F(8 * k)}\" stroke=\"#fff\" stroke-width=\"{F(2.8 * k)}\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
            }
            return (s.Markup, w, h);
        }
        /// <summary>A tile's dirt over its picture (game.js tile: a smudge of mud per fifth it's dirty, the stink when very
        /// dirty), over a w x h dp picture box.</summary>
        public static (string svg, float w, float h) TileDirt(double m, float w, float h, float k)
        {
            var s = new UiSvg(w, h);
            bool clean = m >= 0.95; int nm = clean ? 0 : Math.Max(1, (int)Math.Round((1 - m) * 5));
            double[][] at = { new[] { -18.0, -3 }, new[] { 18.0, -3 }, new[] { 0.0, -15 }, new[] { -10.0, 9 }, new[] { 11.0, 9 } };
            var b = new StringBuilder();
            for (int i = 0; i < nm && i < at.Length; i++)
            {
                double x = w * 0.5 + at[i][0] * 0.8 * w / 100, y = h * 0.56 + at[i][1] * 0.8 * h / 100, r = 6 * w / 100 * 1.2;
                b.Append($"<ellipse cx=\"{F(x)}\" cy=\"{F(y)}\" rx=\"{F(r * 1.2)}\" ry=\"{F(r * 0.85)}\" fill=\"url(#td)\" opacity=\".75\"/><circle cx=\"{F(x + r * 1.1)}\" cy=\"{F(y - r * 0.8)}\" r=\"{F(r * 0.18)}\" fill=\"#7a4c26\" opacity=\".7\"/>");
            }
            if (m < 0.3) b.Append($"<path d=\"M{F(w * 0.41)} {F(h * 0.08)}q-4-5 0-10t0-10M{F(w * 0.59)} {F(h * 0.06)}q-4-5 0-10t0-10\" transform=\"scale(1)\" stroke=\"#8bc34a\" stroke-width=\"{F(2.6 * k)}\" fill=\"none\" stroke-linecap=\"round\"/>");
            s.Def("<radialGradient id=\"td\"><stop offset=\"0\" stop-color=\"#9a6a3c\"/><stop offset=\".5\" stop-color=\"#9a6a3c\" stop-opacity=\".85\"/><stop offset=\"1\" stop-color=\"#9a6a3c\" stop-opacity=\"0\"/></radialGradient>");
            s.Raw(b.ToString());
            return (s.Markup, w, h);
        }
        public static string MeterColor(double m) => m < 0.3 ? "#e0533d" : m < 0.6 ? "#f0a020" : "#4cae5c";

        /// <summary>The result's row for a squishy (page.html .aft: its name, its meter's track, the difference), w dp wide;
        /// the fill growing from where it was to where it is and the shade over where it was are pieces of their own
        /// (Bar: drawn once, cut by their Clip as they grow): (markup, w, h, the track's x, y, w, h).</summary>
        public static (string svg, float w, float h, float bx, float by, float bw, float bh) AfterRow(string name, double a, double b, float w, float k)
        {
            float h = 26 * k; var s = new UiSvg(w, h);
            var ns = new TextStyle { Font = Display, Size = 18 * k, Color = BR2 };
            s.Text(name, 0, (h - UiSvg.LineBox(ns)) / 2, ns, 92 * k);
            float bx = 104 * k, bw = w - 104 * k - 70 * k, by = (h - 18 * k) / 2, bh = 18 * k;
            s.Box(bx, by, bw, bh, new BoxStyle { Background = "#e9d9bf", Radius = bh / 2, BorderWidth = 2 * k, BorderColor = "#d9bf96" });
            var ds = new TextStyle { Font = Display, Size = 18 * k, Color = "#3c9a4c" };
            string d = b > a + 0.005 ? "+" + ((int)Math.Round((b - a) * 100)).ToString(CultureInfo.InvariantCulture) + "%" : "—";
            s.Text(d, w - 62 * k, (h - UiSvg.LineBox(ds)) / 2, ds, 62 * k, 1);
            return (s.Markup, w, h, bx, by, bw, bh);
        }

        /// <summary>A plain bar w x h dp in one colour, its ends round (the result's fill and shade).</summary>
        public static (string svg, float w, float h) Bar(float w, float h, string fill)
        {
            var s = new UiSvg(w, h);
            s.Box(0, 0, w, h, new BoxStyle { Background = fill, Radius = h / 2 });
            return (s.Markup, w, h);
        }

        /// <summary>The Bathroom Games page's card for Bubble Scrub (the Yard Games' card, games.js yardCard, in the bath's
        /// blue), 316 x 262 page units of `u` dp: its body (under the poster) and its top (the poster's frame, the name,
        /// the chip, PLAY).</summary>
        public static (string body, string top) GamesCard(float u, int baths)
        {
            float w = 316 * u, h = 262 * u;
            var b = new UiSvg(w, h);
            b.Box(0, 4 * u, w, h - 4 * u, new BoxStyle { Background = "#1d4f6e", Radius = 22 * u, Shadows = new[] { new Shadow("rgba(10,30,40,0.45)", 0, 8 * u, 14 * u) } });
            b.Box(0, 0, w, h - 4 * u, new BoxStyle { Gradient = new[] { "#a6e6f6", "#5cbde6", "#2f87bb" }, Radius = 22 * u, BorderWidth = 3 * u, BorderColor = "#1d5a80" });
            var stripes = new StringBuilder();
            for (float x = 14 * u; x < w - 10 * u; x += 13 * u) stripes.Append($"<rect x=\"{F(x)}\" y=\"{F(5 * u)}\" width=\"{F(5 * u)}\" height=\"{F(h - 14 * u)}\" fill=\"#ffffff\" opacity=\".06\"/>");
            b.Raw(stripes.ToString());
            b.Box(4 * u, 4 * u, w - 8 * u, h - 12 * u, new BoxStyle { Radius = 19 * u, BorderWidth = 2.5f * u, BorderColor = "rgba(235,250,255,0.6)" });
            var t = new UiSvg(w, h);
            float wx = 11 * u, wy = 11 * u, ww = 294 * u, wh = 146 * u, r = 14 * u;
            t.Raw($"<path d=\"M{F(wx - 2)} {F(wy - 2)}h{F(ww + 4)}v{F(wh + 4)}h{F(-ww - 4)}Z {UiSvg.RRect(wx, wy, ww, wh, new[] { r, r, r, r })}\" fill=\"#5cbde6\" fill-rule=\"evenodd\"/>");
            t.Box(wx - 3 * u, wy - 3 * u, ww + 6 * u, wh + 6 * u, new BoxStyle { Radius = r + 3 * u, BorderWidth = 4.5f * u, BorderColor = "#ffd76a" });
            t.Box(wx - 5 * u, wy - 5 * u, ww + 10 * u, wh + 10 * u, new BoxStyle { Radius = r + 5 * u, BorderWidth = 2 * u, BorderColor = "#5a3216" });
            t.Box(wx, wy, ww, wh, new BoxStyle { Radius = r, BorderWidth = 1.5f * u, BorderColor = "#5a3216" });
            var (nm, nw, nh) = RoyalLettering.Draw("Bubble Scrub", 18 * u, "white");
            t.Drawing(SleepArt.Inner(nm), 10 * u, 162 * u, nw, nh);
            string chip = baths > 0 ? "★ " + baths.ToString(CultureInfo.InvariantCulture) + (baths == 1 ? " bath" : " baths") : "New!";
            var cs = new TextStyle { Font = Body, Size = 10 * u, Color = "#fff6cf", LetterSpacing = 0.6f * u };
            float cw = UiSvg.BoxWidth(chip, cs) + 18 * u, chh = 18 * u, cx = w - 14 * u - cw, cy = 166 * u;
            t.Box(cx, cy, cw, chh, new BoxStyle { Background = "rgba(0,40,70,0.35)", Radius = chh / 2, BorderWidth = 1 * u, BorderColor = "rgba(255,236,170,0.6)" });
            t.Text(chip, cx, cy + (chh - UiSvg.LineBox(cs)) / 2, cs, cw, 0.5f);
            var its = new TextStyle { Font = "Nunito_700Bold", Size = 11 * u, Color = "#effbff", LetterSpacing = 0.4f * u };
            t.Text("Bathroom · the tub", 16 * u, 190 * u, its);
            SleepArt.Button(t, "PLAY", (w - 196 * u) / 2, 214 * u, 196 * u, 34 * u, "gold");
            return (b.Markup, t.Markup);
        }
    }
}
