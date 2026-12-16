// Dance Machine's art (2026-12-11, prototypes/dance-machine/demo.html): where the sketch's pictures go (cut by
// tools/unity/club-machine-test/cut-art.mjs into Resources/Club/Machine: their boxes in the sketch's stage px, 852 x 393),
// the cabinet's geometry (CLB-051 as a 1-player cabinet, cab.js: S0 1.4, its screen, its pad), and the pieces drawn in code
// once each and then only moved (OPTIMIZATION.md): the HUD's pills and orb, the CROWD HYPE bar, the FEVER pill, the four
// round buttons (lit and not), the lettering (judgements, banners, score, combo), the cabinet screen's lanes, receptors,
// arrows and words, the stars and confetti, the cards (the title card, PAUSED, the result). Each drawing is made at its
// size on screen (k: dp per stage px) and returned with where its CSS box's top-left is inside it (Ox, Oy).
// Pure C#.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SquishSquad.Ui;

namespace SquishSquad.Games.Club.Machine
{
    /// <summary>A drawing: its markup, its size (dp), where the box it stands for starts inside it (dp), that box's size.</summary>
    public sealed class MArt
    {
        public string Svg; public float W, H, Ox, Oy, Bw, Bh;
        /// <summary>The drawing's top-left in its own units, and its dp per unit: (u - X0) * K is where unit u is in it.</summary>
        public double X0, Y0, K = 1;
        /// <summary>The piece's own dp to the drawing's units (a piece's transform: units to the screen, then this).</summary>
        public SquishSquad.Vector.Affine Units => SquishSquad.Vector.Affine.Translate(X0, Y0) * SquishSquad.Vector.Affine.ScaleBy(1 / K, 1 / K);
    }

    public static class MachineArt
    {
        public const float StageW = 852, StageH = 393;
        public const string Font = "Baloo2_800ExtraBold", ScrFont = "Nunito_900Black", ScrFont2 = "Nunito_800ExtraBold";
        public const string Ink = "#2a0a5a";
        /// <summary>The lanes' colours (the real cabinet's: left pink, down blue, up green, right yellow), their dark, their turn.</summary>
        public static readonly string[] LC = { "#ff5fc8", "#5fb0ff", "#5fffb8", "#ffd85f" }, LC2 = { "#7a1a5c", "#1a4a8a", "#0f6a4a", "#8a6a10" };
        public static readonly double[] Rot = { -90, 180, 0, 90 };
        public const string ArrowPath = "M0 -2.8L2.8 0H1.2V2.8H-1.2V0H-2.8Z";
        public const string StarPath = "M0-1 .3-.3 1-.25.45.2.6 1 0 .55-.6 1-.45.2-1-.25-.3-.3Z";

        // ---- the cut pictures' boxes (art.json; the mat: cut from the old cabinet's picture, cab.png's bottom, 2026-12-11) ----
        public static readonly Dictionary<string, double[]> Boxes = new Dictionary<string, double[]>
        {
            ["club"] = new double[] { 0, 0, 852, 393 }, ["flash"] = new double[] { 0, 0, 852, 393 },
            ["mat"] = new double[] { 0, 0, 231, 90.667 },
            // (the lit panels: where they are on the mat, its top-left 0, 0)
            ["pad-0"] = new double[] { 60.67, 28.67, 34.67, 22.33 }, ["pad-1"] = new double[] { 98, 51.67, 34.67, 22.33 },
            ["pad-2"] = new double[] { 98, 5.67, 34.67, 22.33 }, ["pad-3"] = new double[] { 135.33, 28.67, 34.67, 22.33 },
        };
        /// <summary>The mat's base's middle across its picture, its top's y on the stage, where a dancer's feet go below its
        /// top (the pad's middle + 7, the sketch's).</summary>
        public const double MatCx = 115.67, MatTop = 293.33, MatFeet = 46.77;
        /// <summary>The mats' middles (stage x): one for SOLO, two side by side for 1 VS 1.</summary>
        public static readonly double[] MatSolo = { 426 }, MatVs = { 341, 511 };
        /// <summary>The floor line (stage y): the dancers' feet, and the crowd's (2026-12-11, the owner: the crowd on the same
        /// line as the dancers, as big).</summary>
        public const double Floor = MatTop + MatFeet;
        /// <summary>The FEVER beams: each one's box (stage px; it sways about its top middle), its swing period (s), its delay.</summary>
        public static readonly double[][] Beams =
        {
            new double[] { 0, 0, 120, 330, 0.75, 0 }, new double[] { 140, 0, 120, 330, 0.83, 0.47 }, new double[] { 270, 0, 120, 330, 0.91, 0.49 },
            new double[] { 580, 0, 120, 330, 0.99, 0.96 }, new double[] { 710, 0, 120, 330, 1.07, 0.78 },
        };
        public const double BeamTop = -10;   // (the beam's own top: its picture starts at the stage's top)

        /// <summary>The crowd (the mockup's six): key, feet x, feet y and rig size in the sketch (their stills were cut there),
        /// phase; each one's frames' box (stage px).</summary>
        public sealed class CrowdMember { public string Key; public double X, Y, K, Ph; public double[] Box; public bool Back; }
        public static readonly CrowdMember[] Crowd =
        {
            new CrowdMember { Key = "pina", X = 46, Y = 334, K = .42, Ph = 0, Box = new double[] { -23, 194, 146, 153 } },
            new CrowdMember { Key = "mallow", X = 128, Y = 326, K = .40, Ph = 1.3, Box = new double[] { 39, 197.5, 181.5, 137 } },
            new CrowdMember { Key = "poppy", X = 206, Y = 334, K = .42, Ph = 2.1, Box = new double[] { 122.5, 214.5, 172.5, 131 } },
            new CrowdMember { Key = "frybo", X = 648, Y = 334, K = .42, Ph = 0.7, Box = new double[] { 557, 192, 177, 155 } },
            new CrowdMember { Key = "bean", X = 724, Y = 326, K = .40, Ph = 1.9, Box = new double[] { 653.5, 206.5, 137.5, 132 } },
            new CrowdMember { Key = "kiwi", X = 796, Y = 334, K = .42, Ph = 0.4, Box = new double[] { 703, 196, 178, 148.5 } },
            // (2026-12-15, the user: three more each side) the back row, between and behind the front three: drawn first, BackK
            // of the front's size, BackLift higher; a little darker in their stills (the sketch's demo.html, cut-art --crowd-new)
            new CrowdMember { Key = "biscuit", X = 10, Y = 316, K = .36, Ph = 0.9, Box = new double[] { -54, 201.5, 128.5, 126 }, Back = true },
            new CrowdMember { Key = "ribbit", X = 90, Y = 316, K = .36, Ph = 2.4, Box = new double[] { 29.5, 204, 122.5, 123.5 }, Back = true },
            new CrowdMember { Key = "duchess", X = 166, Y = 316, K = .36, Ph = 0.2, Box = new double[] { 97, 194.5, 141, 130.5 }, Back = true },
            new CrowdMember { Key = "truffle", X = 686, Y = 316, K = .36, Ph = 1.6, Box = new double[] { 622.5, 195.5, 125.5, 132 }, Back = true },
            new CrowdMember { Key = "quill", X = 762, Y = 316, K = .36, Ph = 0.5, Box = new double[] { 701, 212, 117, 117 }, Back = true },
            new CrowdMember { Key = "mango", X = 842, Y = 316, K = .36, Ph = 2.7, Box = new double[] { 781, 211, 125.5, 116.5 }, Back = true },
        };
        public const double BackK = .36 / .42, BackLift = 38;
        /// <summary>The crowd's moods (dancing, cheering, "aww", FEVER): their frames' names, how many, over how many beats.</summary>
        public static readonly string[] MoodName = { "dance", "cheer", "aww", "fever" };
        public static readonly int[] MoodFrames = { 8, 4, 4, 8 };
        public static readonly double[] MoodBeats = { 2, 1, 1, 2 };

        // ---- the cabinet (2026-12-11, the owner: one big wide machine, its screen bigger and wider; CLB-051's look) ----------
        public const double S0 = 1.4;
        public const double CabL = 262, CabR = 590, CabTop = 74, CabBot = 298, PostW = 14, CapTop = 56;
        /// <summary>The point the cabinet pumps about (its bottom middle) on the stage.</summary>
        public const double OX = 426, OY = CabBot;
        /// <summary>Its screen on the stage (3.7 times the old one's area: 288 x 134 against 78 x 82).</summary>
        public const double ScrX = 282, ScrY = 122, ScrW = 288, ScrH = 134;
        // the screen's own layout: a set of four lanes (SOLO one in the middle; 1 VS 1 one each half), the receptors near the
        // top, the arrows coming up from below
        // (2026-12-15, the user: the arrows "centered in the middle, span them so they use most of the width": SOLO's set
        // 236 of the screen's 288 px, 1 VS 1's two as before; the arrows one size in both, as they were in 1 VS 1)
        public const double SetW = 130, SoloSetW = 236;
        public static double SetWOf(bool versus) => versus ? SetW : SoloSetW;
        public static double LaneW => SetW / 4; public static double LaneWOf(bool versus) => SetWOf(versus) / 4;
        public static double RecY => ScrH * 0.33; public static double ArrowBot => ScrH + 12;
        public static double ArrowSc => LaneW * 0.8 / 5.6;
        public static double SetCx(int set, bool versus) => versus ? ScrW * (set == 0 ? 0.25 : 0.75) : ScrW / 2;
        public static double LaneCx(int set, bool versus, int l) => SetCx(set, versus) - SetWOf(versus) / 2 + l * LaneWOf(versus) + LaneWOf(versus) / 2;

        // ---- markup helpers ------------------------------------------------------------------------------------------------
        public static string F(double v) => UiSvg.F(v);
        static MArt Make(string inner, string defs, double x0, double y0, double w, double h, double k, double bx, double by, double bw, double bh)
        {
            float W = (float)Math.Ceiling(w * k), H = (float)Math.Ceiling(h * k);
            var svg = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(W)}\" height=\"{F(H)}\" viewBox=\"0 0 {F(W)} {F(H)}\" overflow=\"visible\"><defs>{defs}</defs><g transform=\"scale({F(k)}) translate({F(-x0)} {F(-y0)})\">{inner}</g></svg>";
            return new MArt { Svg = svg, W = W, H = H, Ox = (float)((bx - x0) * k), Oy = (float)((by - y0) * k), Bw = (float)(bw * k), Bh = (float)(bh * k), X0 = x0, Y0 = y0, K = k };
        }
        static int _id;
        static string Id(string p) => p + (++_id).ToString(CultureInfo.InvariantCulture);
        static string Blur(StringBuilder defs, double sd)
        {
            var id = Id("mb");
            defs.Append($"<filter id=\"{id}\" x=\"-60%\" y=\"-60%\" width=\"220%\" height=\"220%\"><feGaussianBlur stdDeviation=\"{F(sd)}\"/></filter>");
            return id;
        }
        static string LinGrad(StringBuilder defs, double x1, double y1, double x2, double y2, params (double o, string c, double a)[] st)
        {
            var id = Id("mg");
            defs.Append($"<linearGradient id=\"{id}\" gradientUnits=\"userSpaceOnUse\" x1=\"{F(x1)}\" y1=\"{F(y1)}\" x2=\"{F(x2)}\" y2=\"{F(y2)}\">");
            foreach (var s in st) defs.Append($"<stop offset=\"{F(s.o)}\" stop-color=\"{s.c}\"{(s.a < 1 ? $" stop-opacity=\"{F(s.a)}\"" : "")}/>");
            defs.Append("</linearGradient>");
            return id;
        }
        static string RR(double x, double y, double w, double h, double r) => UiSvg.RRect((float)x, (float)y, (float)w, (float)h, new[] { (float)r, (float)r, (float)r, (float)r });

        /// <summary>A CSS box: its glow (box-shadow 0 0 blur colour) and drop (0 dy 0 colour) under it, its top-to-bottom
        /// gradient, its border.</summary>
        static void Box(StringBuilder b, StringBuilder defs, double x, double y, double w, double h, double r, string top, string bottom, double border, string borderC,
            string glow = null, double glowBlur = 0, string drop = null, double dropY = 0, double glowSpread = 0)
        {
            if (glow != null) b.Append($"<path d=\"{RR(x - glowSpread, y - glowSpread, w + 2 * glowSpread, h + 2 * glowSpread, r + glowSpread)}\" fill=\"{glow}\" filter=\"url(#{Blur(defs, glowBlur / 2)})\"/>");
            if (drop != null) b.Append($"<path d=\"{RR(x, y + dropY, w, h, r)}\" fill=\"{drop}\"/>");
            var g = LinGrad(defs, 0, y, 0, y + h, (0, top, 1), (1, bottom, 1));
            b.Append($"<path d=\"{RR(x, y, w, h, r)}\" fill=\"url(#{g})\"/>");
            if (border > 0) b.Append($"<path d=\"{RR(x, y, w, h, r)} {RR(x + border, y + border, w - 2 * border, h - 2 * border, Math.Max(0, r - border))}\" fill-rule=\"evenodd\" fill=\"{borderC}\"/>");
        }

        /// <summary>A run of glyphs (UiSvg.Glyphs) with its glyph paths added to `defs` under ids of its own (each UiSvg
        /// names them gl0, gl1, ...: two runs in one drawing would share the ids, and the first one's glyphs would win).</summary>
        static string GlyphRun(string text, double x, double baseline, string font, double size, double ls, string col, string attrs, StringBuilder defs)
        {
            var u = new UiSvg(1, 1); u.Glyphs(text, (float)x, (float)baseline, font, (float)size, (float)ls, col, attrs);
            var m = u.Markup; int a = m.IndexOf("<defs>") + 6, e = m.IndexOf("</defs>");
            string pre = Id("q") + "_";
            defs.Append(m.Substring(a, e - a).Replace("id=\"gl", "id=\"" + pre + "gl"));
            return m.Substring(e + 7, m.LastIndexOf("</svg>") - e - 7).Replace("href=\"#gl", "href=\"#" + pre + "gl");
        }

        // ---- lettering -------------------------------------------------------------------------------------------------------
        /// <summary>A line of text as CSS draws it with -webkit-text-stroke (stroke under the fill, `edge` px wide in all) and a
        /// hard text-shadow `shadowY` below: its box (the line box, `lineH` high; 0: normal) starts at (Ox, Oy), Bw its width.</summary>
        public static MArt Word(string text, double size, string fill, string edge, double edgeW, double shadowY, string shadowC, double k, double ls = 0, double lineH = 0, string font = Font, double skew = 0, double opacity = 1, int layers = 3)
        {
            var f = UiFont.Get(font);
            var st = new TextStyle { Font = font, Size = (float)size, LetterSpacing = (float)ls, LineHeight = (float)lineH };
            double tw = UiSvg.Width(text, st), lh = lineH > 0 ? lineH : UiSvg.LineBox(st), bl = UiSvg.Baseline(st, 0);
            double pad = edgeW / 2 + 3 + Math.Tan(Math.Abs(skew) * Math.PI / 180) * size, gk = size / f.UnitsPerEm;
            var b = new StringBuilder(); var defs = new StringBuilder();
            string Run(string col, double dx, double dy, string attrs) => GlyphRun(text, dx, bl + dy, font, size, ls, col, attrs, defs);
            string strokeA(string c) => edgeW > 0 ? $"stroke=\"{c}\" stroke-width=\"{F(edgeW / gk)}\" stroke-linejoin=\"round\"" : null;
            string sk = skew != 0 ? $" transform=\"translate(0 {F(bl)}) skewX({F(-skew)}) translate(0 {F(-bl)})\"" : "";
            b.Append($"<g{sk}{(opacity < 1 ? $" opacity=\"{F(opacity)}\"" : "")}>");
            // (layers: 1 what's under the letters, their shadow and edge; 2 the letters; a line split into letters draws all
            //  their edges first, as CSS's paint-order does for the whole line)
            if ((layers & 1) != 0 && shadowY != 0 && shadowC != null) { if (edgeW > 0) b.Append(Run(shadowC, 0, shadowY, strokeA(shadowC))); b.Append(Run(shadowC, 0, shadowY, null)); }
            if ((layers & 1) != 0 && edgeW > 0) b.Append(Run(edge, 0, 0, strokeA(edge)));
            if ((layers & 2) != 0) b.Append(Run(fill, 0, 0, null));
            b.Append("</g>");
            return Make(b.ToString(), defs.ToString(), -pad, -pad, tw + 2 * pad, lh + 2 * pad + Math.Abs(shadowY), k, 0, 0, tw, lh);
        }

        // ---- the HUD (demo.html hudInit) -------------------------------------------------------------------------------------
        /// <summary>The round orb at the top left: the sketch's pause (two bars) or, on the cards, back (a chevron); `help`: the
        /// "?" at the top right (HOW TO PLAY, 2026-12-16).</summary>
        // (2026-12-15, the user: the back orb in the game screen's own look) a little BEAT STEP marquee: its purple glow, the
        // marquee's purple panel in a dark rim, a ring of gold bulbs, the glyph in the sign's gold with its pink neon glow
        public static MArt Orb(bool back, double k, bool help = false)
        {
            var b = new StringBuilder(); var d = new StringBuilder();
            b.Append($"<circle cx=\"20\" cy=\"20\" r=\"22\" fill=\"#b04dff\" opacity=\".55\" filter=\"url(#{Blur(d, 4)})\"/>");
            b.Append("<circle cx=\"20\" cy=\"23\" r=\"20\" fill=\"#12052e\" opacity=\".7\"/>");
            string mq = LinGrad(d, 4, 0, 30, 46, (0, "#8b34e6", 1), (0.5, "#4f17a8", 1), (1, "#2a0a66", 1));
            b.Append($"<circle cx=\"20\" cy=\"20\" r=\"19\" fill=\"url(#{mq})\" stroke=\"#1a0838\" stroke-width=\"2\"/>");
            b.Append("<circle cx=\"20\" cy=\"20\" r=\"12.2\" fill=\"#1a0640\" opacity=\".4\"/>");
            string blur = Blur(d, 1.2);
            for (int i = 0; i < 12; i++)
            {
                double a = i * Math.PI / 6, x = 20 + 15.6 * Math.Cos(a), y = 20 + 15.6 * Math.Sin(a);
                if (i % 2 == 0) b.Append($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"2.6\" fill=\"#ffd23f\" opacity=\".75\" filter=\"url(#{blur})\"/><circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"1.5\" fill=\"#fff8d0\"/>");
                else b.Append($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"1.3\" fill=\"#ffd8f0\" opacity=\".45\"/>");
            }
            string gold = LinGrad(d, 0, 12, 0, 28, (0, "#fff6b0", 1), (0.45, "#ffd23f", 1), (1, "#ff8a1a", 1)), neon = Blur(d, 1.6);
            // (the "?": its hook and its dot, a dot being a stroke of no length with round caps)
            string glyph = help ? "<path d=\"M15.4 15.6a4.7 4.7 0 1 1 6.9 4.1c-1.5.8-2.2 1.6-2.2 3.4M20.1 28.6v.01\" stroke=\"{0}\" stroke-width=\"{1}\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"{2}/>"
                : back ? "<path d=\"M23 13L16 20l7 7\" stroke=\"{0}\" stroke-width=\"{1}\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"{2}/>"
                                : "<path d=\"M16 13.5V26.5M24 13.5V26.5\" stroke=\"{0}\" stroke-width=\"{1}\" fill=\"none\" stroke-linecap=\"round\"{2}/>";
            b.Append(string.Format(glyph, "#ff3fb4", "7", $" opacity=\".9\" filter=\"url(#{neon})\""));
            b.Append(string.Format(glyph, "#5a0a3a", "5.6", ""));
            b.Append(string.Format(glyph, $"url(#{gold})", "3.6", ""));
            return Make(b.ToString(), d.ToString(), -12, -12, 64, 68, k, 0, 0, 40, 40);
        }

        /// <summary>The song's pill (a note and its name).</summary>
        public static MArt SongPill(string title, double k)
        {
            var st = new TextStyle { Font = Font, Size = 18, LetterSpacing = 0.5f };
            double tw = UiSvg.Width(title, st), w = 3 + 8 + 20 + 7 + tw + 14 + 3, h = 36;
            var b = new StringBuilder(); var d = new StringBuilder();
            Box(b, d, 0, 0, w, h, 18, "#ff5fc4", "#c71f8a", 3, "#fff", null, 0, "#7a0f55", 4);
            b.Append("<g transform=\"translate(11 7)\"><path d=\"M7 3 L18 1 V15 a4 3.4 0 1 1 -2.4 -3 V6 L9 7.2 V18 a4 3.4 0 1 1 -2.4-3Z\" fill=\"#fff\"/></g>");
            b.Append(Inner(Word(title, 18, "#fff", null, 0, 2, "rgba(0,0,0,.45)", 1, 0.5), 3 + 8 + 20 + 7, (h - UiSvg.LineBox(st)) / 2));
            return Make(b.ToString(), d.ToString(), -6, -6, w + 12, h + 16, k, 0, 0, w, h);
        }

        /// <summary>A small pill (MOVES, BATTLE): 28 high, purple, or gold when on.</summary>
        public static MArt SmPill(string text, bool on, double k, string icon = null)
        {
            var st = new TextStyle { Font = Font, Size = 13, LetterSpacing = 0.5f };
            double iw = icon != null ? 13 : 0, tw = UiSvg.Width(text, st), w = 3 + 12 + iw + tw + 12 + 3, h = 28;
            var b = new StringBuilder(); var d = new StringBuilder();
            if (on) Box(b, d, 0, 0, w, h, 14, "#ffd23f", "#ff9a1a", 3, "#fff", "#ffb000", 12, "#a85a00", 3);
            else Box(b, d, 0, 0, w, h, 14, "#6a4fe8", "#4328b8", 3, "#fff", null, 0, "#251470", 3);
            string col = on ? "#5a2a00" : "#fff";
            if (icon == "play") b.Append($"<path d=\"M16 9.5 L25 14 L16 18.5Z\" fill=\"{col}\"/>");
            else if (icon == "stop") b.Append($"<rect x=\"15.5\" y=\"9.5\" width=\"9\" height=\"9\" rx=\"1\" fill=\"{col}\"/>");
            b.Append(Inner(Word(text, 13, col, null, 0, on ? 0 : 2, on ? null : "rgba(0,0,0,.45)", 1, 0.5), 3 + 12 + iw, (h - UiSvg.LineBox(st)) / 2));
            return Make(b.ToString(), d.ToString(), -8, -8, w + 16, h + 16, k, 0, 0, w, h);
        }

        /// <summary>CROWD HYPE: the label and the bar's frame (its back, its border, its pink glow); the fill and the gloss
        /// over it are pieces of their own (HypeFill, HypeGloss). The bar's inside: 3, 19, 158 x 14 of the 228 x 42 box.</summary>
        public static MArt HypeFrame(double k)
        {
            var b = new StringBuilder(); var d = new StringBuilder();
            b.Append(Inner(Word("CROWD HYPE", 12, "#fff", null, 0, 2, Ink, 1, 1.5), 2, -2));
            Box(b, d, 0, 16, 164, 20, 12, "#1a0d38", "#1a0d38", 3, "#fff", "#ff3fb4", 12);
            return Make(b.ToString(), d.ToString(), -12, -12, 192, 64, k, 0, 0, 228, 42);
        }
        public static MArt HypeFill(double k)
        {
            var d = new StringBuilder();
            var g = LinGrad(d, 0, 0, 158, 0, (0, "#27e6ff", 1), (1 / 3.0, "#7dff3c", 1), (2 / 3.0, "#ffd23f", 1), (1, "#ff3fb4", 1));
            return Make($"<path d=\"{RR(0, 0, 158, 14, 10)}\" fill=\"url(#{g})\"/>", d.ToString(), 0, 0, 158, 14, k, 0, 0, 158, 14);
        }
        public static MArt HypeGloss(double k)
        {
            var d = new StringBuilder(); var b = new StringBuilder();
            var g = LinGrad(d, 0, 0, 0, 14, (0, "#fff", 0.4), (0.55, "#fff", 0));
            b.Append($"<path d=\"{RR(0, 0, 158, 14, 9)}\" fill=\"url(#{g})\"/>");
            foreach (var p in new[] { 0.25, 0.5, 0.75 }) b.Append($"<rect x=\"{F(158 * p)}\" y=\"0\" width=\"2\" height=\"14\" fill=\"#fff\" opacity=\".35\"/>");
            return Make(b.ToString(), d.ToString(), 0, 0, 158, 14, k, 0, 0, 158, 14);
        }
        /// <summary>The FEVER! pill: lit (in FEVER) or greyed (opacity .28, mostly grey).</summary>
        public static MArt FeverPill(bool on, double k, double bright = 1)
        {
            var b = new StringBuilder(); var d = new StringBuilder();
            // (lit: CSS's brightness(`bright`) as its pulse peaks; out: grayscale(.8))
            string G(string c) => on ? (bright != 1 ? Bright(c, bright) : c) : Grey(c, 0.8);
            Box(b, d, 0, 0, 64, 34, 17, G("#ffe27a"), G("#ff9a1a"), 3, "#fff", G("#ffb000"), 14);
            var st = new TextStyle { Font = Font, Size = 15 };
            var w = Word("FEVER!", 15, G("#7a2a00"), null, 0, 1, on ? "rgba(255,255,255,.53)" : "rgba(255,255,255,.4)", 1);
            b.Append(Inner(w, (64 - w.Bw) / 2, (34 - UiSvg.LineBox(st)) / 2));
            return Make($"<g opacity=\"{(on ? "1" : ".28")}\">{b}</g>", d.ToString(), -12, -12, 88, 58, k, 0, 0, 64, 34);
        }
        static string Grey(string hex, double amt)
        {
            int r = Convert.ToInt32(hex.Substring(1, 2), 16), g = Convert.ToInt32(hex.Substring(3, 2), 16), bl = Convert.ToInt32(hex.Substring(5, 2), 16);
            // CSS grayscale(amt): the luminance matrix blended with identity
            double a = 1 - amt;
            double R = (0.2126 + 0.7874 * a) * r + (0.7152 - 0.7152 * a) * g + (0.0722 - 0.0722 * a) * bl;
            double Gg = (0.2126 - 0.2126 * a) * r + (0.7152 + 0.2848 * a) * g + (0.0722 - 0.0722 * a) * bl;
            double B = (0.2126 - 0.2126 * a) * r + (0.7152 - 0.7152 * a) * g + (0.0722 + 0.9278 * a) * bl;
            return "#" + C2(R) + C2(Gg) + C2(B);
        }
        /// <summary>CSS brightness(1.7) then saturate(1.2) on a colour.</summary>
        static string Lit(string hex)
        {
            double r = Convert.ToInt32(hex.Substring(1, 2), 16) * 1.7, g = Convert.ToInt32(hex.Substring(3, 2), 16) * 1.7, b = Convert.ToInt32(hex.Substring(5, 2), 16) * 1.7;
            r = Math.Min(255, r); g = Math.Min(255, g); b = Math.Min(255, b);
            const double s = 1.2;
            double R = (0.213 + 0.787 * s) * r + (0.715 - 0.715 * s) * g + (0.072 - 0.072 * s) * b;
            double G = (0.213 - 0.213 * s) * r + (0.715 + 0.285 * s) * g + (0.072 - 0.072 * s) * b;
            double B = (0.213 - 0.213 * s) * r + (0.715 - 0.715 * s) * g + (0.072 + 0.928 * s) * b;
            return "#" + C2(R) + C2(G) + C2(B);
        }
        static string Bright(string hex, double f) =>
            "#" + C2(Convert.ToInt32(hex.Substring(1, 2), 16) * f) + C2(Convert.ToInt32(hex.Substring(3, 2), 16) * f) + C2(Convert.ToInt32(hex.Substring(5, 2), 16) * f);
        static string C2(double v) => ((int)Math.Max(0, Math.Min(255, Math.Round(v)))).ToString("x2");

        /// <summary>A round button (70 x 70): the lane's ring and glow, a glassy middle, the white arrow; `on`: pressed (brighter,
        /// a wider glow, a white inner glow; the press's squash is the piece's transform).</summary>
        /// <summary>The arrow on a round button, as big as the ones coming down onto it (FallSize; the user, 2026-12-15:
        /// "the arrows on the buttons are smaller than the arrows that reach them"; was 33).</summary>
        public const double BtnArrow = FallSize;
        public static MArt RoundButton(int d, bool on, double k)
        {
            var b = new StringBuilder(); var df = new StringBuilder();
            // pressed: CSS brightness(1.7) saturate(1.2) over the whole button, done on its colours (the app's SVG has no
            // feComponentTransfer; one filter layer fewer)
            string c = on ? Lit(LC[d]) : LC[d], c2 = on ? Lit(LC2[d]) : LC2[d], ink = on ? Lit("#0e0622") : "#0e0622";
            if (on) b.Append($"<circle cx=\"35\" cy=\"35\" r=\"40\" fill=\"{c}\" filter=\"url(#{Blur(df, 12)})\"/>");
            else b.Append($"<circle cx=\"35\" cy=\"35\" r=\"35\" fill=\"{c}\" filter=\"url(#{Blur(df, 6)})\"/>");
            var rg = Id("mr");
            df.Append($"<radialGradient id=\"{rg}\" gradientUnits=\"userSpaceOnUse\" cx=\"{F(4 + 0.38 * 62)}\" cy=\"{F(4 + 0.3 * 62)}\" r=\"57.97\"><stop offset=\"0\" stop-color=\"#fff\" stop-opacity=\".38\"/><stop offset=\".58\" stop-color=\"{c2}\"/><stop offset=\"1\" stop-color=\"{ink}\" stop-opacity=\".9\"/></radialGradient>");
            var clip = Id("mc");
            df.Append($"<clipPath id=\"{clip}\"><circle cx=\"35\" cy=\"35\" r=\"31\"/></clipPath>");
            string inner = $"<circle cx=\"35\" cy=\"35\" r=\"35\" fill=\"url(#{rg})\"/>"
                + $"<g clip-path=\"url(#{clip})\"><circle cx=\"35\" cy=\"35\" r=\"33\" fill=\"none\" stroke=\"{(on ? "#fff" : "rgba(255,255,255,.22)")}\" stroke-width=\"{(on ? 10 : 7)}\" filter=\"url(#{Blur(df, on ? 5 : 3.5)})\"/></g>"
                + $"<circle cx=\"35\" cy=\"35\" r=\"33\" fill=\"none\" stroke=\"{c}\" stroke-width=\"4\"/>"
                + $"<g transform=\"translate(35 36.2) scale({F(BtnArrow / 5.6)}) rotate({F(Rot[d])})\"><path d=\"{ArrowPath}\" fill=\"#000\" opacity=\".4\" transform=\"translate({F(Math.Sin(Rot[d] * Math.PI / 180) * 2 * 5.6 / BtnArrow)} {F(Math.Cos(Rot[d] * Math.PI / 180) * 2 * 5.6 / BtnArrow)})\"/></g>"
                + $"<g transform=\"translate(35 35) scale({F(BtnArrow / 5.6)}) rotate({F(Rot[d])})\"><path d=\"{ArrowPath}\" fill=\"#fff\" stroke=\"{c}\" stroke-width=\".3\" stroke-linejoin=\"round\"/></g>";
            if (on) b.Append(inner);
            else b.Append($"<g opacity=\".93\">{inner}</g>");
            return Make(b.ToString(), df.ToString(), -26, -26, 122, 122, k, 0, 0, 70, 70);
        }

        /// <summary>The MOVES strip's dots (nine, the current one gold), 260 wide.</summary>
        public static MArt Dots(int cur, int n, double k)
        {
            var b = new StringBuilder();
            double w = n * 18, x0 = (260 - w) / 2;
            for (int i = 0; i < n; i++) b.Append($"<circle cx=\"{F(x0 + i * 18 + 9)}\" cy=\"8\" r=\"5\" fill=\"{(i == cur ? "#ffd23f" : "rgba(255,255,255,.2)")}\" stroke=\"#fff\" stroke-width=\"2\"/>");
            return Make(b.ToString(), "", 0, 0, 260, 16, k, 0, 0, 260, 16);
        }

        // ---- the cards ----------------------------------------------------------------------------------------------------------
        /// <summary>A 4 x 4 square of a colour (stretched over the screen: the card's dim).</summary>
        /// <summary>The screen cracked (999,999: the user, 2026-12-15): jagged lines from a hit right of the middle, rings of
        /// short cracks round it and a few shards, in the stage's px (StageW x StageH), white over a dark edge; `tint` draws
        /// it all one colour (the glitch's cyan and magenta copies).</summary>
        public static MArt Crack(double k, string tint = null)
        {
            var b = new StringBuilder(); var r = new Random(999999);
            double cx = 470, cy = 168;
            string edge = tint ?? "rgba(20,6,40,.75)", line = tint ?? "#ffffff";
            var main = new StringBuilder(); var thin = new StringBuilder();
            int rays = 13;
            var tips = new List<(double x, double y)>();
            for (int i = 0; i < rays; i++)
            {
                double a = (i + r.NextDouble() * 0.6) * 2 * Math.PI / rays, len = 260 + r.NextDouble() * 420, x = cx, y = cy;
                main.Append($"M{F(x)} {F(y)}");
                int segs = 6 + r.Next(5);
                for (int s = 0; s < segs; s++)
                {
                    double l = len / segs, aa = a + (r.NextDouble() - 0.5) * 0.55;
                    x += Math.Cos(aa) * l; y += Math.Sin(aa) * l;
                    main.Append($"L{F(x)} {F(y)}");
                    tips.Add((x, y));
                    if (r.NextDouble() < 0.35)
                    {
                        double ba = aa + (r.NextDouble() < 0.5 ? 1 : -1) * (0.5 + r.NextDouble() * 0.7), bl = 20 + r.NextDouble() * 60;
                        thin.Append($"M{F(x)} {F(y)}L{F(x + Math.Cos(ba) * bl)} {F(y + Math.Sin(ba) * bl)}");
                    }
                }
            }
            // the rings round the hit: short cracks between the rays
            foreach (double rr in new[] { 22.0, 48, 86 })
            {
                double a0 = r.NextDouble();
                for (int i = 0; i < rays; i++)
                {
                    if (r.NextDouble() < 0.25) continue;
                    double a1 = (i + a0) * 2 * Math.PI / rays, a2 = a1 + 2 * Math.PI / rays * (0.6 + r.NextDouble() * 0.4), q = rr * (0.85 + r.NextDouble() * 0.3);
                    thin.Append($"M{F(cx + Math.Cos(a1) * q)} {F(cy + Math.Sin(a1) * q)}L{F(cx + Math.Cos(a2) * q * 1.05)} {F(cy + Math.Sin(a2) * q * 1.05)}");
                }
            }
            if (tint == null)
            {
                // the hit's frosted middle and a few shards catching the light
                b.Append($"<circle cx=\"{F(cx)}\" cy=\"{F(cy)}\" r=\"16\" fill=\"#ffffff\" fill-opacity=\".35\"/><circle cx=\"{F(cx)}\" cy=\"{F(cy)}\" r=\"7\" fill=\"#ffffff\" fill-opacity=\".7\"/>");
                for (int i = 0; i < 9; i++)
                {
                    double a = r.NextDouble() * 2 * Math.PI, d = 30 + r.NextDouble() * 120, sx = cx + Math.Cos(a) * d, sy = cy + Math.Sin(a) * d, s = 8 + r.NextDouble() * 14;
                    b.Append($"<path d=\"M{F(sx)} {F(sy)}l{F(s)} {F(s * 0.3)}l{F(-s * 0.4)} {F(s * 0.8)}z\" fill=\"#e8fbff\" fill-opacity=\".28\"/>");
                }
                b.Append($"<path d=\"{main}\" fill=\"none\" stroke=\"{edge}\" stroke-width=\"5\" stroke-linejoin=\"round\" stroke-linecap=\"round\"/>");
                b.Append($"<path d=\"{thin}\" fill=\"none\" stroke=\"{edge}\" stroke-width=\"3\" stroke-linecap=\"round\"/>");
            }
            b.Append($"<path d=\"{main}\" fill=\"none\" stroke=\"{line}\" stroke-width=\"2\" stroke-linejoin=\"round\" stroke-linecap=\"round\"/>");
            b.Append($"<path d=\"{thin}\" fill=\"none\" stroke=\"{line}\" stroke-opacity=\".8\" stroke-width=\"1.1\" stroke-linecap=\"round\"/>");
            return Make(b.ToString(), "", 0, 0, StageW, StageH, k, 0, 0, StageW, StageH);
        }
        public static MArt Solid(string color) => new MArt { Svg = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"4\" height=\"4\" viewBox=\"0 0 4 4\"><rect x=\"-1\" y=\"-1\" width=\"6\" height=\"6\" fill=\"{color}\"/></svg>", W = 4, H = 4, Bw = 4, Bh = 4, K = 1 };
        /// <summary>The card's big button (#ov .big): 50 high, green (play), pink (b3) or blue (b2); an icon before the label.</summary>
        public static MArt BigButton(string label, string kind, string icon, double k)
        {
            var st = new TextStyle { Font = Font, Size = 24 };
            double iw = icon == "play" ? 22 : icon == "swords" ? 30 : icon == "again" ? 26 : 0, tw = UiSvg.Width(label, st), w = 3 + 34 + iw + tw + 34 + 3, h = 50;
            var b = new StringBuilder(); var d = new StringBuilder();
            string top, bot, drop, glow = null, col, tsh;
            if (kind == "green") { top = "#7dff3c"; bot = "#27c01a"; drop = "#157a0a"; glow = "#7dff3c"; col = "#073a00"; tsh = null; }
            else if (kind == "pink") { top = "#ff7fd0"; bot = "#d02a95"; drop = "#7a0f55"; col = "#fff"; tsh = "#7a0f55"; }
            else { top = "#5fb0ff"; bot = "#2a6ae0"; drop = "#143a8a"; col = "#fff"; tsh = "#0a2a7a"; }
            Box(b, d, 0, 0, w, h, 22, top, bot, 3, "#fff", glow, 18, drop, 5);
            double ix = 3 + 34, cy = h / 2;
            if (icon == "play") b.Append($"<path d=\"M{F(ix + 1)} {F(cy - 9)} L{F(ix + 17)} {F(cy)} L{F(ix + 1)} {F(cy + 9)}Z\" fill=\"{col}\"/>");
            else if (icon == "swords")
                b.Append($"<g transform=\"translate({F(ix + 12)} {F(cy)})\" stroke=\"{col}\" stroke-width=\"2.6\" stroke-linecap=\"round\" fill=\"none\">"
                    + "<path d=\"M-9 -9 L7 7 M-9 9 L7 -7\"/><path d=\"M3 9 L9 3 M3 -9 L9 -3\" stroke-width=\"2.2\"/><path d=\"M7 7 L10 10 M7 -7 L10 -10\" stroke-width=\"3.4\"/></g>");
            else if (icon == "again")
                b.Append($"<g transform=\"translate({F(ix + 10)} {F(cy)})\" fill=\"none\" stroke=\"{col}\" stroke-width=\"3\" stroke-linecap=\"round\"><path d=\"M7 -5 A8.5 8.5 0 1 0 8.5 2\"/><path d=\"M8.4 -10 L7.4 -4.2 L1.8 -5.6\" stroke-linejoin=\"round\"/></g>");
            b.Append(Inner(Word(label, 24, col, null, 0, tsh != null ? 2 : 0, tsh, 1), ix + iw, (h - UiSvg.LineBox(st)) / 2));
            return Make(b.ToString(), d.ToString(), -14, -14, w + 28, h + 32, k, 0, 0, w, h);
        }
        /// <summary>The dancer's chip under the score (first card): "DANCER: <name>" and an arrow to the next.</summary>
        public static MArt DancerChip(string name, double k) => SmPill("DANCER: " + name.ToUpperInvariant() + "  ›", false, k, null);

        /// <summary>Lines of small text, centred in `w` (the card's help: 13 px, line height 1.35, 85 %).</summary>
        public static MArt Lines(string[] lines, double size, string color, double w, double k, double lh = 1.35, double opacity = 0.85, string edge = null, double edgeW = 0)
        {
            var b = new StringBuilder(); var d = new StringBuilder();
            double y = 0, L = size * lh;
            foreach (var line in lines)
            {
                var a = Word(line, size, color, edge, edgeW, 0, null, 1, 0, L);
                b.Append(Inner(a, (w - a.Bw) / 2, y));
                y += L;
            }
            return Make($"<g opacity=\"{F(opacity)}\">{b}</g>", d.ToString(), -4, -4, w + 8, y + 8, k, 0, 0, w, y);
        }

        /// <summary>The result's stars: three, `lit` gold (the rest dark).</summary>
        public static MArt Star(bool lit, double k)
        {
            string b = $"<g transform=\"translate(24 24) scale(22)\"><path d=\"{StarPath}\" fill=\"{(lit ? "#ffd23f" : "#3a2a6a")}\" stroke=\"{(lit ? Ink : "#1a0d38")}\" stroke-width=\".12\" stroke-linejoin=\"round\"/>"
                + (lit ? $"<path d=\"{StarPath}\" transform=\"scale(.55) translate(-.18 -.2)\" fill=\"#fff6b0\" opacity=\".7\"/>" : "") + "</g>";
            return Make(b, "", -2, -2, 52, 52, k, 0, 0, 48, 48);
        }

        // ---- the cabinet: drawn once, in stage px (its lit marquee bulbs a piece each beat, its mats and their lit panels
        //      the cut pictures) -------------------------------------------------------------------------------------------------
        public const double CabX0 = CabL - PostW - 10, CabY0 = CapTop - 10, CabW = CabR + PostW + 10 - CabX0, CabH = CabBot + 14 - CabY0;
        /// <summary>The marquee's box (stage px) and its bulbs' places.</summary>
        public const double MqX = 290, MqY = 82, MqW = 272, MqH = 32;
        static IEnumerable<(double x, double y)> Bulbs()
        {
            for (double x = MqX + 8; x <= MqX + MqW - 6; x += 13.2) { yield return (x, MqY + 3.6); yield return (x, MqY + MqH - 3.6); }
        }
        public static MArt Cabinet(double k)
        {
            var b = new StringBuilder(); var d = new StringBuilder();
            string body = LinGrad(d, 0, CabTop, 0, CabBot, (0, "#41444f", 1), (0.45, "#262830", 1), (1, "#131419", 1));
            string side = LinGrad(d, CabL, 0, CabR, 0, (0, "#000", 0.35), (0.06, "#000", 0), (0.94, "#000", 0), (1, "#000", 0.4));
            string mq = LinGrad(d, MqX, MqY, MqX + MqW * 0.4, MqY + MqH * 2.2, (0, "#8b34e6", 1), (0.5, "#4f17a8", 1), (1, "#2a0a66", 1));
            string gold = LinGrad(d, 0, MqY + 6, 0, MqY + 28, (0, "#fff6b0", 1), (0.45, "#ffd23f", 1), (1, "#ff8a1a", 1));
            string bez = LinGrad(d, 0, ScrY - 8, 0, ScrY + ScrH + 8, (0, "#30323a", 1), (1, "#0c0d11", 1));
            string pan = LinGrad(d, 0, 264, 0, 294, (0, "#454956", 1), (1, "#17191f", 1));
            // the floor's shadow, the body, its side shading, its hood
            b.Append($"<ellipse cx=\"426\" cy=\"{F(CabBot + 2)}\" rx=\"196\" ry=\"9\" fill=\"#000\" opacity=\".45\" filter=\"url(#{Blur(d, 4)})\"/>");
            b.Append($"<path d=\"{RR(CabL, CabTop, CabR - CabL, CabBot - CabTop + 4, 8)}\" fill=\"url(#{body})\" stroke=\"#0b0c10\" stroke-width=\"1.2\"/>");
            b.Append($"<path d=\"{RR(CabL, CabTop, CabR - CabL, CabBot - CabTop + 4, 8)}\" fill=\"url(#{side})\"/>");
            for (double y = CabTop + 16; y < CabBot; y += 9) b.Append($"<rect x=\"{F(CabL + 6)}\" y=\"{F(y)}\" width=\"{F(CabR - CabL - 12)}\" height=\".6\" fill=\"#fff\" opacity=\".035\"/>");
            b.Append($"<path d=\"{RR(CabL - 4, CabTop - 4, CabR - CabL + 8, 12, 5)}\" fill=\"#2b2d35\" stroke=\"#0b0c10\" stroke-width=\"1\"/><rect x=\"{F(CabL)}\" y=\"{F(CabTop - 3)}\" width=\"{F(CabR - CabL)}\" height=\"1.2\" fill=\"#8a8f9c\" opacity=\".7\"/>");
            // the marquee: its glow, its panel, its dim bulbs, BEAT STEP
            b.Append($"<path d=\"{RR(MqX - 3, MqY - 3, MqW + 6, MqH + 6, 8)}\" fill=\"#b04dff\" opacity=\".55\" filter=\"url(#{Blur(d, 5)})\"/>");
            b.Append($"<path d=\"{RR(MqX, MqY, MqW, MqH, 6)}\" fill=\"url(#{mq})\" stroke=\"#1a0838\" stroke-width=\"1.6\"/>");
            b.Append($"<rect x=\"{F(MqX + 4)}\" y=\"{F(MqY + 7.5)}\" width=\"{F(MqW - 8)}\" height=\"{F(MqH - 15)}\" rx=\"3\" fill=\"#1a0640\" opacity=\".35\"/>");
            foreach (var (x, y) in Bulbs()) b.Append($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"1.6\" fill=\"#ffd8f0\" opacity=\".38\"/>");
            var t = Word("BEAT STEP", 21, $"url(#{gold})", "#ff3fb4", 3.2, 1.6, "#5a0a3a", 1, 1.2, 0, Font, 10);
            b.Append(Inner(t, 426 - t.Bw / 2, MqY + (MqH - t.Bh) / 2 + 0.5));
            // the screen's bezel (the screen itself is drawn over it, ScrBack and the rest)
            b.Append($"<path d=\"{RR(ScrX - 8, ScrY - 6, ScrW + 16, ScrH + 12, 9)}\" fill=\"url(#{bez})\" stroke=\"#07080b\" stroke-width=\"1.2\"/>");
            b.Append($"<path d=\"{RR(ScrX - 3.5, ScrY - 2.5, ScrW + 7, ScrH + 5, 6)}\" fill=\"none\" stroke=\"#555a68\" stroke-width=\"1\"/>");
            // the control panel: its lamps, the speakers, the coin slot
            b.Append($"<path d=\"{RR(CabL + 10, 264, CabR - CabL - 20, 28, 5)}\" fill=\"url(#{pan})\" stroke=\"#0b0c10\" stroke-width=\"1\"/><rect x=\"{F(CabL + 13)}\" y=\"265\" width=\"{F(CabR - CabL - 26)}\" height=\"1\" fill=\"#9aa0ad\" opacity=\".5\"/>");
            foreach (var (x, c, r) in new[] { (292.0, "#ff5fc8", 4.2), (306.0, "#ffffff", 3.2), (546.0, "#ffffff", 3.2), (560.0, "#3ff0ff", 4.2) })
            {
                b.Append($"<circle cx=\"{F(x)}\" cy=\"278\" r=\"{F(r + 2.5)}\" fill=\"{c}\" opacity=\".45\" filter=\"url(#{Blur(d, 2)})\"/>");
                b.Append($"<circle cx=\"{F(x)}\" cy=\"278\" r=\"{F(r)}\" fill=\"{c}\" stroke=\"#0b0c10\" stroke-width=\".8\"/>");
            }
            foreach (var sx in new[] { 330.0, 462.0 })
            {
                b.Append($"<path d=\"{RR(sx, 269, 60, 18, 6)}\" fill=\"#0f1014\" stroke=\"#3a3d48\" stroke-width=\"1\"/>");
                for (double y = 272.5; y < 285; y += 3.2) b.Append($"<rect x=\"{F(sx + 5)}\" y=\"{F(y)}\" width=\"50\" height=\"1.3\" rx=\".6\" fill=\"#2c2f38\"/>");
            }
            b.Append("<rect x=\"416\" y=\"271\" width=\"20\" height=\"14\" rx=\"2\" fill=\"#15161b\" stroke=\"#3a3d48\" stroke-width=\".8\"/><rect x=\"421\" y=\"276.5\" width=\"10\" height=\"2.4\" rx=\"1\" fill=\"#ffd23f\"/>");
            // the posts: chrome, a neon tube, a glowing cap (pink left, cyan right)
            foreach (var (x, neon, capT, capB) in new[] { (CabL - PostW, "#ff5fc8", "#ffa8e0", "#b02a82"), (CabR, "#3ff0ff", "#b0fbff", "#1597aa") })
            {
                string chrome = LinGrad(d, x, 0, x + PostW, 0, (0, "#6d727e", 1), (0.35, "#eef0f4", 1), (0.7, "#9aa0ab", 1), (1, "#50545e", 1));
                b.Append($"<path d=\"{RR(x, CabTop - 6, PostW, CabBot - CabTop + 10, 4)}\" fill=\"url(#{chrome})\" stroke=\"#30333b\" stroke-width=\".8\"/>");
                b.Append($"<rect x=\"{F(x + PostW / 2 - 3.5)}\" y=\"{F(CabTop + 6)}\" width=\"7\" height=\"{F(CabBot - CabTop - 12)}\" rx=\"3.5\" fill=\"{neon}\" opacity=\".6\" filter=\"url(#{Blur(d, 3)})\"/>");
                b.Append($"<rect x=\"{F(x + PostW / 2 - 1.5)}\" y=\"{F(CabTop + 6)}\" width=\"3\" height=\"{F(CabBot - CabTop - 12)}\" rx=\"1.5\" fill=\"{neon}\"/>");
                b.Append($"<rect x=\"{F(x + PostW / 2 - 0.5)}\" y=\"{F(CabTop + 8)}\" width=\"1\" height=\"{F(CabBot - CabTop - 16)}\" fill=\"#fff\" opacity=\".7\"/>");
                string cg = LinGrad(d, 0, CapTop, 0, CapTop + 20, (0, capT, 1), (1, capB, 1));
                b.Append($"<circle cx=\"{F(x + PostW / 2)}\" cy=\"{F(CapTop + 9)}\" r=\"15\" fill=\"{neon}\" opacity=\".55\" filter=\"url(#{Blur(d, 6)})\"/>");
                b.Append($"<path d=\"{RR(x - 3, CapTop, PostW + 6, 20, 7)}\" fill=\"url(#{cg})\" stroke=\"#30333b\" stroke-width=\".8\"/>");
                b.Append($"<ellipse cx=\"{F(x + PostW / 2 - 2)}\" cy=\"{F(CapTop + 5)}\" rx=\"4.5\" ry=\"2.2\" fill=\"#fff\" opacity=\".6\"/>");
            }
            return Make(b.ToString(), d.ToString(), CabX0, CabY0, CabW, CabH, k, 0, 0, CabW, CabH);
        }
        /// <summary>The marquee's bulbs lit for beat `ph` (0..3: every fourth one), in the cabinet's box.</summary>
        public static MArt BulbsLit(int ph, double k)
        {
            var b = new StringBuilder(); var d = new StringBuilder(); int i = 0;
            string blur = Blur(d, 1.6);
            foreach (var (x, y) in Bulbs())
            {
                if (((i++ >> 1) & 3) != ph) continue;
                b.Append($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"3.4\" fill=\"#ffd23f\" opacity=\".8\" filter=\"url(#{blur})\"/><circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"1.9\" fill=\"#fff8d0\"/>");
            }
            return Make(b.ToString(), d.ToString(), MqX - 4, MqY - 4, MqW + 8, MqH + 8, k, 0, 0, MqW + 8, MqH + 8);
        }

        // ---- the cabinet's screen (drawScreen), in the screen's own px (ScrW x ScrH) -------------------------------------------
        public static MArt ScrBack(double k)
        {
            var d = new StringBuilder();
            var g = LinGrad(d, 0, 0, 0, ScrH, (0, "#14093a", 1), (0.55, "#3a1670", 1), (1, "#0b2a5a", 1));
            return Make($"<path d=\"{RR(0, 0, ScrW, ScrH, 5)}\" fill=\"url(#{g})\"/>", d.ToString(), 0, 0, ScrW, ScrH, k, 0, 0, ScrW, ScrH);
        }
        /// <summary>The sun's rays (eight thin wedges, 12 % white) about their middle, R across.</summary>
        public static MArt Rays(double k)
        {
            const double R = 175;
            var b = new StringBuilder("<path fill=\"#fff\" fill-opacity=\".1\" d=\"");
            for (int i = 0; i < 12; i++)
            {
                double a = i * Math.PI / 6;
                b.Append($"M0 0L{F(Math.Cos(a - 0.09) * R)} {F(Math.Sin(a - 0.09) * R)}L{F(Math.Cos(a + 0.09) * R)} {F(Math.Sin(a + 0.09) * R)}Z");
            }
            b.Append("\"/>");
            // (soft wedges: drawn at half the resolution, 1 MB instead of 3.7 on the A15)
            return Make(b.ToString(), "", -R, -R, 2 * R, 2 * R, k * 0.5, 0, 0, 2 * R, 2 * R);
        }
        /// <summary>The lanes of one set or two (1 VS 1): each tinted at 10 % from 12 % down, a line on its left at 40 %, the
        /// last line white at 30 %; between the two sets a dim divider.</summary>
        public static MArt Lanes(bool versus, double k)
        {
            var b = new StringBuilder();
            double y0 = ScrH * 0.16, h = ScrH - y0;
            for (int set = 0; set < (versus ? 2 : 1); set++)
            {
                for (int l = 0; l < 4; l++)
                {
                    double x = LaneCx(set, versus, l) - LaneWOf(versus) / 2;
                    b.Append($"<rect x=\"{F(x)}\" y=\"{F(y0)}\" width=\"{F(LaneWOf(versus))}\" height=\"{F(h)}\" fill=\"{LC[l]}\" fill-opacity=\".1\"/>");
                    b.Append($"<rect x=\"{F(x)}\" y=\"{F(y0)}\" width=\".8\" height=\"{F(h)}\" fill=\"{LC[l]}\" fill-opacity=\".4\"/>");
                }
                b.Append($"<rect x=\"{F(SetCx(set, versus) + SetWOf(versus) / 2)}\" y=\"{F(y0)}\" width=\".8\" height=\"{F(h)}\" fill=\"#fff\" fill-opacity=\".3\"/>");
            }
            if (versus) b.Append($"<rect x=\"{F(ScrW / 2 - 0.6)}\" y=\"{F(ScrH * 0.06)}\" width=\"1.2\" height=\"{F(ScrH * 0.88)}\" fill=\"#fff\" fill-opacity=\".18\"/>");
            return Make(b.ToString(), "", 0, 0, ScrW, ScrH, k, 0, 0, ScrW, ScrH);
        }
        /// <summary>One receptor's outline (light grey), centred: one size lit or not (till 2026-12-15 1.5 times as big while its pad
        /// was lit).</summary>
        public static MArt Receptor(int l, double k)
        {
            double sc = ArrowSc * 1.04;
            string b = $"<g transform=\"rotate({F(Rot[l])}) scale({F(sc)})\"><path d=\"{ArrowPath}\" fill=\"none\" stroke=\"#c9d0e8\" stroke-width=\".3\"/></g>";
            double r = 2.8 * sc + 1;
            return Make(b, "", -r, -r, 2 * r, 2 * r, k, 0, 0, 2 * r, 2 * r);
        }
        /// <summary>A receptor's glow when its pad is lit (white, and a wider faint one): shown at the panel's light. Centred.</summary>
        public static MArt Glow(int l, double k)
        {
            double sc = ArrowSc * 1.04;
            string b = $"<g transform=\"rotate({F(Rot[l])}) scale({F(sc)})\"><path d=\"{ArrowPath}\" fill=\"#fff\" fill-opacity=\".25\" transform=\"scale(1.5)\"/><path d=\"{ArrowPath}\" fill=\"#fff\" fill-opacity=\".9\"/></g>";
            double r = 2.8 * 1.5 * sc + 1;
            return Make(b, "", -r, -r, 2 * r, 2 * r, k, 0, 0, 2 * r, 2 * r);
        }
        /// <summary>An arrow coming up its lane (yours white-edged, the rival's pink-edged). Centred.</summary>
        public static MArt Arrow(int l, bool rival, double k)
        {
            double sc = ArrowSc;
            string b = $"<g transform=\"rotate({F(Rot[l])}) scale({F(sc)})\"><path d=\"{ArrowPath}\" fill=\"{LC[l]}\" stroke=\"{(rival ? "#ffb0e0" : "#fff")}\" stroke-width=\".45\"/></g>";
            double r = 2.8 * sc + 1.5;
            return Make(b, "", -r, -r, 2 * r, 2 * r, k, 0, 0, 2 * r, 2 * r);
        }
        /// <summary>The screen's words (canvas fillText, centred on x, `y` its baseline): Arial Black italic in the sketch,
        /// Nunito Black slanted here. Its box: (0, 0) = the baseline's middle.</summary>
        public static MArt ScrWord(string text, double size, string fill, string stroke, double strokeW, double k, bool bold = true, double opacity = 1, int layers = 3)
        {
            string font = bold ? ScrFont : ScrFont2;
            var st = new TextStyle { Font = font, Size = (float)size };
            var f = UiFont.Get(font);
            double tw = UiSvg.Width(text, st), gk = size / f.UnitsPerEm, pad = 2 + strokeW;
            var defs = new StringBuilder(); var b = new StringBuilder();
            string Run(string col, string attrs) => GlyphRun(text, -tw / 2, 0, font, size, 0, col, attrs, defs);
            b.Append($"<g transform=\"{(bold ? "skewX(-12)" : "")}\"{(opacity < 1 ? $" opacity=\"{F(opacity)}\"" : "")}>");
            if ((layers & 1) != 0 && stroke != null) b.Append(Run(stroke, $"stroke=\"{stroke}\" stroke-width=\"{F(strokeW / gk)}\" stroke-linejoin=\"round\""));
            if ((layers & 2) != 0) b.Append(Run(fill, null));
            b.Append("</g>");
            double asc = size * 1.0;
            return Make(b.ToString(), defs.ToString(), -tw / 2 - pad - size * 0.25, -asc - pad, tw + 2 * pad + size * 0.5, asc + size * 0.3 + 2 * pad, k, 0, 0, 0, 0);
        }
        /// <summary>The screen's black edge.</summary>
        public static MArt ScrFrame(double k) => Make($"<path d=\"{RR(0, 0, ScrW, ScrH, 5)} {RR(1.2, 1.2, ScrW - 2.4, ScrH - 2.4, 4)}\" fill-rule=\"evenodd\" fill=\"#0b0c10\"/>", "", 0, 0, ScrW, ScrH, k, 0, 0, ScrW, ScrH);

        // ---- the mat's LED arrows (2026-12-15, the user: "make the dance matress arrows be led turned on") -----------------
        /// <summary>One of the mat's four arrow panels as an LED board, lit: a dark glass tile over the baked one, the lane's
        /// arrow as a grid of lit dots with a soft glow behind; `hit` (stepped on): the tile washed in the lane's colour and
        /// the dots white-hot. Centred on the panel (pad-l's box middle), in stage units.</summary>
        public static MArt MatLed(int l, bool hit, double k)
        {
            double w = 34.67, h = 22.33, a = 17.5 / 5.6, pitch = 1.42, r = hit ? 0.62 : 0.56;
            var d = new StringBuilder(); var b = new StringBuilder();
            string c = LC[l], cl = Lit(LC[l]);
            b.Append($"<path d=\"{RR(-w / 2 + 1, -h / 2 + 1, w - 2, h - 2, 3)}\" fill=\"{(hit ? Bright(LC2[l], 1.25) : "#0d0818")}\" stroke=\"#05030a\" stroke-width=\".6\"/>");
            b.Append($"<path d=\"{RR(-w / 2 + 2, -h / 2 + 2, w - 4, 3, 1.5)}\" fill=\"#fff\" fill-opacity=\".07\"/>");
            b.Append($"<g transform=\"rotate({F(Rot[l])}) scale({F(a)})\"><path d=\"{ArrowPath}\" fill=\"{c}\" opacity=\"{(hit ? ".9" : ".6")}\" transform=\"scale(1.15)\" filter=\"url(#{Blur(d, 0.5)})\"/></g>");
            // the dots: a square grid in the arrow's own frame (up), kept if inside it, then turned to the lane
            double ca = Math.Cos(Rot[l] * Math.PI / 180), sa = Math.Sin(Rot[l] * Math.PI / 180), q = pitch / a;
            b.Append($"<g fill=\"{(hit ? "#fff" : cl)}\">");
            for (double y = -2.8 + q / 2; y < 2.8; y += q)
                for (double x = -2.8 + q / 2; x < 2.8; x += q)
                {
                    bool inside = y >= 0 ? Math.Abs(x) <= 1.2 : Math.Abs(x) <= y + 2.8;
                    if (!inside) continue;
                    double X = (x * ca - y * sa) * a, Y = (x * sa + y * ca) * a;
                    b.Append($"<circle cx=\"{F(X)}\" cy=\"{F(Y)}\" r=\"{F(r)}\"/>");
                }
            b.Append("</g>");
            return Make(b.ToString(), d.ToString(), -w / 2 - 2, -h / 2 - 2, w + 4, h + 4, k, 0, 0, w + 4, h + 4);
        }

        // ---- the falling arrows (2026-12-11, the owner: the arrows in the game too, from the top down onto the round buttons) --
        public const double FallSize = 46;   // (52 till 2026-12-15: one size with the buttons' arrows, BtnArrow)
        /// <summary>A falling arrow (FallSize across) in its lane's colour: a glow, a drop shadow, a white edge. Centred.</summary>
        public static MArt FallArrow(int l, double k)
        {
            var b = new StringBuilder(); var d = new StringBuilder();
            double sc = FallSize / 5.6;
            string g = LinGrad(d, 0, -2.8, 0, 2.8, (0, "#ffffff", 1), (0.3, LC[l], 1), (1, LC2[l], 1));
            string rot = $"rotate({F(Rot[l])})";
            b.Append($"<g transform=\"scale({F(sc)})\">");
            b.Append($"<g transform=\"{rot}\"><path d=\"{ArrowPath}\" fill=\"{LC[l]}\" opacity=\".55\" transform=\"scale(1.25)\" filter=\"url(#{Blur(d, 0.45)})\"/></g>");
            b.Append($"<g transform=\"translate(0 .32) {rot}\"><path d=\"{ArrowPath}\" fill=\"#0e0622\" opacity=\".45\"/></g>");
            b.Append($"<g transform=\"{rot}\"><path d=\"{ArrowPath}\" fill=\"url(#{g})\" stroke=\"#fff\" stroke-width=\".34\" stroke-linejoin=\"round\"/></g>");
            b.Append("</g>");
            double r = FallSize * 0.62;
            return Make(b.ToString(), d.ToString(), -r, -r, 2 * r, 2 * r, k, 0, 0, 2 * r, 2 * r);
        }
        /// <summary>A lane's track down to its button (`len` long, 58 wide, its top at 0): faint in the lane's colour, fuller near
        /// the button. Its box: x centred.</summary>
        public static MArt LaneTrack(int l, double len, double k)
        {
            var d = new StringBuilder();
            string g = LinGrad(d, 0, 0, 0, len, (0, LC[l], 0), (0.7, LC[l], 0.12), (1, LC[l], 0.26));
            string e = LinGrad(d, 0, 0, 0, len, (0, LC[l], 0), (1, LC[l], 0.55));
            string b = $"<path d=\"{RR(-29, 0, 58, len, 29)}\" fill=\"url(#{g})\"/><rect x=\"-29\" y=\"0\" width=\"1.4\" height=\"{F(len - 20)}\" fill=\"url(#{e})\"/><rect x=\"27.6\" y=\"0\" width=\"1.4\" height=\"{F(len - 20)}\" fill=\"url(#{e})\"/>";
            return Make(b, d.ToString(), -31, -2, 62, len + 4, k, 0, 0, 62, len + 4);
        }

        // ---- 1 VS 1's tug of war (the owner: your face left, the rival's right, the bars from the middle, the scores) ---------
        public const double TugW = 330, TugH = 18;
        public static MArt TugBack(double k)
        {
            var b = new StringBuilder(); var d = new StringBuilder();
            Box(b, d, 0, 0, TugW, TugH, TugH / 2, "#1a0d38", "#1a0d38", 3, "#fff", "#8f7bff", 12, "#0e0524", 3);
            return Make(b.ToString(), d.ToString(), -12, -12, TugW + 24, TugH + 28, k, 0, 0, TugW, TugH);
        }
        /// <summary>A side's fill (the bar's inside, 3 in from its edge): yours cyan to green, the rival's pink to orange.</summary>
        public static MArt TugFill(bool rival, double k)
        {
            var d = new StringBuilder(); double w = TugW - 6, h = TugH - 6;
            var g = rival ? LinGrad(d, 0, 0, w, 0, (0, "#ff9a1a", 1), (1, "#ff3fb4", 1)) : LinGrad(d, 0, 0, w, 0, (0, "#27e6ff", 1), (1, "#7dff3c", 1));
            var gl = LinGrad(d, 0, 0, 0, h, (0, "#fff", 0.45), (0.55, "#fff", 0));
            return Make($"<rect x=\"0\" y=\"0\" width=\"{F(w)}\" height=\"{F(h)}\" fill=\"url(#{g})\"/><rect x=\"0\" y=\"0\" width=\"{F(w)}\" height=\"{F(h)}\" fill=\"url(#{gl})\"/>", d.ToString(), 0, 0, w, h, k, 0, 0, w, h);
        }
        /// <summary>The split between the two fills: a white spark. Centred.</summary>
        public static MArt TugKnob(double k)
        {
            var d = new StringBuilder();
            string b = $"<circle r=\"11\" fill=\"#fff\" opacity=\".7\" filter=\"url(#{Blur(d, 3)})\"/><path d=\"M0 -10L3 -3L10 0L3 3L0 10L-3 3L-10 0L-3 -3Z\" fill=\"#fff\" stroke=\"{Ink}\" stroke-width=\"1.2\" stroke-linejoin=\"round\"/>";
            return Make(b, d.ToString(), -18, -18, 36, 36, k, 0, 0, 36, 36);
        }
        /// <summary>A face's ring (r 22) in a colour, the face (a still) shown inside it, cut to r 19. Centred.</summary>
        public static MArt FaceRing(string col, double k)
        {
            var b = new StringBuilder(); var d = new StringBuilder();
            var rg = Id("mfr");
            d.Append($"<radialGradient id=\"{rg}\" cx=\"50%\" cy=\"38%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"1\" stop-color=\"#cdb8ff\"/></radialGradient>");
            b.Append($"<circle r=\"26\" fill=\"{col}\" opacity=\".6\" filter=\"url(#{Blur(d, 4)})\"/><circle r=\"22\" fill=\"url(#{rg})\" stroke=\"#fff\" stroke-width=\"5\"/><circle r=\"22\" fill=\"none\" stroke=\"{col}\" stroke-width=\"2.6\"/>");
            return Make(b.ToString(), d.ToString(), -34, -34, 68, 68, k, 0, 0, 68, 68);
        }
        /// <summary>A face's rim drawn over the still (so the still sits inside the ring). Centred.</summary>
        public static MArt FaceRim(string col, double k) =>
            Make($"<circle r=\"21\" fill=\"none\" stroke=\"#fff\" stroke-width=\"3\"/><circle r=\"22.5\" fill=\"none\" stroke=\"{col}\" stroke-width=\"2.6\"/>", "", -26, -26, 52, 52, k, 0, 0, 52, 52);

        // ---- the pick wheels (the owner: a spinning list, top to bottom, at the left and the right) ---------------------------
        public const double TileW = 200, TileH = 60;
        /// <summary>A wheel's row: a dark glass card, the face's circle on its left (the still goes over it), the name, a line
        /// under it in its colour.</summary>
        public static MArt Tile(string name, string sub, string subCol, double k)
        {
            var b = new StringBuilder(); var d = new StringBuilder();
            Box(b, d, 0, 0, TileW, TileH, 20, "#3c1d7c", "#1c0a44", 2.5, "#8f7bff", null, 0, "#0b0420", 4);
            var rg = Id("mtr");
            d.Append($"<radialGradient id=\"{rg}\" cx=\"50%\" cy=\"38%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"1\" stop-color=\"#cdb8ff\"/></radialGradient>");
            b.Append($"<circle cx=\"32\" cy=\"30\" r=\"23\" fill=\"url(#{rg})\" stroke=\"#fff\" stroke-width=\"2\"/>");
            var n = Word(name, name.Length > 10 ? 16 : 19, "#fff", Ink, 4, 2, Ink, 1);
            b.Append(Inner(n, 62, sub != null ? 8 : (TileH - n.Bh) / 2));
            if (sub != null) { var s = Word(sub, 11, subCol, Ink, 3, 0, null, 1, 1); b.Append(Inner(s, 63, 35)); }
            return Make(b.ToString(), d.ToString(), -8, -8, TileW + 16, TileH + 20, k, 0, 0, TileW, TileH);
        }
        /// <summary>The wheel's middle: a gold ring round the picked row, glowing.</summary>
        public static MArt TileRing(double k)
        {
            var b = new StringBuilder(); var d = new StringBuilder();
            string ring = $"{RR(-5, -5, TileW + 10, TileH + 10, 25)} {RR(-1, -1, TileW + 2, TileH + 2, 21)}";
            b.Append($"<path d=\"{ring}\" fill-rule=\"evenodd\" fill=\"#ffd23f\" opacity=\".8\" filter=\"url(#{Blur(d, 4)})\"/><path d=\"{ring}\" fill-rule=\"evenodd\" fill=\"#ffd23f\" stroke=\"#a85a00\" stroke-width=\"1\"/>");
            return Make(b.ToString(), d.ToString(), -18, -18, TileW + 36, TileH + 36, k, 0, 0, TileW + 36, TileH + 36);
        }
        /// <summary>A wheel's end: the club's dark fading the rows out at its top (or bottom).</summary>
        public static MArt WheelFade(bool top, double h, double k)
        {
            var d = new StringBuilder();
            var g = top ? LinGrad(d, 0, 0, 0, h, (0, "#140a2c", 1), (1, "#140a2c", 0)) : LinGrad(d, 0, 0, 0, h, (0, "#140a2c", 0), (1, "#140a2c", 1));
            return Make($"<rect x=\"0\" y=\"0\" width=\"{F(TileW + 40)}\" height=\"{F(h)}\" fill=\"url(#{g})\"/>", d.ToString(), 0, 0, TileW + 40, h, k, 0, 0, TileW + 40, h);
        }
        /// <summary>A wheel's heading (YOU, RIVAL): small gold letters.</summary>
        public static MArt Label(string text, string col, double k) => Word(text, 15, col, Ink, 4, 2, Ink, k, 2);

        /// <summary>SOLO's difficulty: a 210 x 54 button, its colour by the chart, its name and what three stars pay under it;
        /// picked: a gold ring.</summary>
        public static MArt DiffButton(int chart, bool on, double k)
        {
            string[] label = { "EASY", "MEDIUM", "HARD" };
            var b = new StringBuilder(); var d = new StringBuilder();
            double w = 210, h = 54;
            string top, bot, drop, col, tsh;
            if (chart == 0) { top = "#7dff3c"; bot = "#27c01a"; drop = "#157a0a"; col = "#073a00"; tsh = null; }
            else if (chart == 1) { top = "#5fb0ff"; bot = "#2a6ae0"; drop = "#143a8a"; col = "#fff"; tsh = "#0a2a7a"; }
            else { top = "#ff7fd0"; bot = "#d02a95"; drop = "#7a0f55"; col = "#fff"; tsh = "#7a0f55"; }
            if (on) b.Append($"<path d=\"{RR(-5, -5, w + 10, h + 10, 25)}\" fill=\"#ffd23f\" opacity=\".85\" filter=\"url(#{Blur(d, 5)})\"/>");
            Box(b, d, 0, 0, w, h, 22, top, bot, on ? 4 : 3, on ? "#ffd23f" : "#fff", null, 0, drop, 5);
            if (!on) b.Append($"<path d=\"{RR(0, 0, w, h, 22)}\" fill=\"#140a2c\" opacity=\".35\"/>");
            var n = Word(label[chart], 21, col, null, 0, tsh != null ? 2 : 0, tsh, 1, 0.5);
            b.Append(Inner(n, (w - n.Bw) / 2, 3));
            var s = Word("UP TO +" + MachineRewards.MaxCoins(chart) + " COINS  +" + MachineRewards.MaxXp(chart) + " XP", 11.5, col, null, 0, 0, null, 1, 0.5, 0, ScrFont);
            b.Append(Inner(s, (w - s.Bw) / 2, 32));
            return Make(b.ToString(), d.ToString(), -14, -14, w + 28, h + 32, k, 0, 0, w, h);
        }
        /// <summary>Lettering in the cards' style, smaller (a line of facts: the rival's rung, what a win pays).</summary>
        public static MArt Fact(string text, string col, double size, double k) => Word(text, size, col, Ink, 4, 2, Ink, k, 0.5);

        // ---- stars and confetti (ptStep), 5 px, centred ----------------------------------------------------------------------
        public static MArt Particle(bool star, string color, double k)
        {
            string b = star ? $"<path d=\"{StarPath}\" transform=\"scale(5)\" fill=\"{color}\"/>" : $"<rect x=\"-2.5\" y=\"-2.5\" width=\"7\" height=\"4\" fill=\"{color}\"/>";
            return Make(b, "", -6, -6, 12, 12, k, 0, 0, 12, 12);
        }

        /// <summary>A drawing's inner markup placed at (x, y) (its box's top-left), its defs kept with it.</summary>
        public static string Inner(MArt a, double x, double y)
        {
            var s = a.Svg; int g = s.IndexOf("<defs>") + 6, e = s.IndexOf("</defs>");
            string defs = s.Substring(g, e - g), body = s.Substring(e + 7, s.LastIndexOf("</svg>") - e - 7);
            // (its own scale is 1 here: the words are made at k = 1 for this)
            return $"<defs>{defs}</defs><g transform=\"translate({F(x - a.Ox)} {F(y - a.Oy)})\">{body}</g>";
        }

        /// <summary>A number with thousands' commas (toLocaleString), and as the score's six digits (fmt: 004,590).</summary>
        public static string Commas(int n) => n.ToString("#,0", CultureInfo.InvariantCulture);
        /// <summary>The score as it counts up (no leading zeros, at most 999,999: the user, 2026-12-15).</summary>
        public static string ScoreUp(int n) => Commas(Math.Max(0, Math.Min(MachineGame.MaxScore, n)));
        public static string Score6(int n) { var s = Math.Max(0, n).ToString("000000", CultureInfo.InvariantCulture); return s.Length == 6 ? s.Substring(0, 3) + "," + s.Substring(3) : s; }
    }
}
