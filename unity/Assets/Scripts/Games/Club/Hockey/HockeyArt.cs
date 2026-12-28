// Air Hockey's look (2026-12-11, prototypes/air-hockey/index.html): the camera (first person at our end of the table,
// looking down it: PXs / PYs), the five rivals (one per rarity: RIV, their arena's lights ARN, their table's lamp and
// LED colours TH, their rig's placement RG), our six mallet colours (COLS), the fans (CREW) and their poses' cells, and
// the drawings made here (the scoreboard, the big words, the YAY! bubble, a stuck puck's puff, the cards in the sketch's
// cream and gold). The pictures that only move (the rooms, the tables, the mallets, the fans...) are cut from the sketch
// (tools/unity/club-hockey-test/cut-art.mjs; HockeyArtData their boxes). Stage px (1170 x 540) unless it says dp.
// Pure C#.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SquishSquad.Games.Sleep;
using SquishSquad.Ui;

namespace SquishSquad.Games.Club.Hockey
{
    public static class HockeyArt
    {
        public const double StageW = 1170, StageH = 540;
        // ---- the camera (index.html): x along the table (a), y across (ac = y - CY), z up ----
        public const double F = 2250, CB = 1100, CH = 295, FAR_Y = 215, RZ = 26, RW = 44, HALF = 300, SX0 = 585;
        public const double Y0 = FAR_Y - F * CH / (CB + HockeySim.R);
        public const double KZ1 = 22.35;
        public static double PXs(double a, double ac) => SX0 + ac * F / (a + CB);
        public static double PYs(double a, double z) => Y0 + F * (CH - z) / (a + CB);
        public static double Sc(double a) => F / (a + CB);

        public const string BR = "#5a3320", BR2 = "#8a5a2b", Font = "Baloo2_800ExtraBold", Body = "Baloo2_700Bold";
        public static string Fm(double v) => UiSvg.F(v);

        // ---- our mallet's colours, the rivals ----
        public static readonly string[] COLS = { "#ff8fb8", "#8ee3b8", "#7cc4ff", "#ffd966", "#b79bff", "#ffa070" };
        public sealed class Rival
        {
            public string K, N, R, Rc;
            /// <summary>The arena's lights: two colours (rgb) or null (Tutti: the rainbow's 12), its chase, its speed.</summary>
            public byte[][] Pal; public string Mode; public double Spd;
            /// <summary>The goal lamp's colour (TH.lamp), the neon (TH.room.neon[0]) the marquee glows in.</summary>
            public byte[] Lamp, Neon;
            /// <summary>The rig's place (RG): its size, the rig point on the body anchor, an extra drop.</summary>
            public double S, Ax, Ay, Dy;
            /// <summary>The camera's clear colour under the room (TH.room.bg[1]).</summary>
            public byte[] Bg;
        }
        static byte[] Rgb(int r, int g, int b) => new[] { (byte)r, (byte)g, (byte)b };
        public static readonly Rival[] RIV =
        {
            new Rival { K = "mittens", N = "Mittens", R = "Common", Rc = "#9bb59a", Pal = new[] { Rgb(255, 190, 90), Rgb(255, 236, 170) }, Mode = "warm", Spd = 5,
                Lamp = Rgb(255, 180, 80), Neon = Rgb(255, 170, 90), S = 1, Ax = 50, Ay = 68.6, Dy = 0, Bg = Rgb(0x33, 0x20, 0x3a) },
            new Rival { K = "bao", N = "Bao", R = "Rare", Rc = "#4d96ff", Pal = new[] { Rgb(255, 70, 60), Rgb(255, 205, 90) }, Mode = "two", Spd = 11,
                Lamp = Rgb(255, 110, 90), Neon = Rgb(255, 110, 90), S = 1, Ax = 50, Ay = 68.6, Dy = -26, Bg = Rgb(0x40, 0x24, 0x1a) },
            new Rival { K = "peachy", N = "Peachy", R = "Epic", Rc = "#b565ff", Pal = new[] { Rgb(255, 105, 160), Rgb(170, 240, 120) }, Mode = "two", Spd = 15,
                Lamp = Rgb(255, 130, 150), Neon = Rgb(255, 120, 160), S = 1, Ax = 50, Ay = 68.6, Dy = -22, Bg = Rgb(0x4e, 0x1c, 0x3a) },
            new Rival { K = "ribbit", N = "Ribbit", R = "Legendary", Rc = "#ffae1a", Pal = new[] { Rgb(120, 255, 140), Rgb(80, 240, 240) }, Mode = "comet", Spd = 24,
                Lamp = Rgb(170, 255, 120), Neon = Rgb(120, 255, 150), S = .9, Ax = 50, Ay = 68.6, Dy = 2, Bg = Rgb(0x0b, 0x3b, 0x34) },
            new Rival { K = "tutti", N = "Tutti", R = "Rainbow", Rc = "#ff5fa2", Pal = null, Mode = "rain", Spd = 28,
                Lamp = Rgb(255, 150, 230), Neon = Rgb(255, 90, 200), S = 1.15, Ax = 50, Ay = 68.6, Dy = 0, Bg = Rgb(0x2a, 0x14, 0x56) },
        };
        public static Rival RivalOf(string k) { foreach (var r in RIV) if (r.K == k) return r; return RIV[0]; }
        public static byte[] Hex(string h)
        {
            int n = int.Parse(h.Substring(1), NumberStyles.HexNumber);
            return Rgb(n >> 16 & 255, n >> 8 & 255, n & 255);
        }
        /// <summary>hsl(h, 100%, l) as rgb.</summary>
        public static byte[] Hsl(double h, double l, double s = 1)
        {
            h = ((h % 360) + 360) % 360 / 360;
            double q = l < .5 ? l * (1 + s) : l + s - l * s, p = 2 * l - q;
            double C(double t) { if (t < 0) t += 1; if (t > 1) t -= 1; return t < 1.0 / 6 ? p + (q - p) * 6 * t : t < .5 ? q : t < 2.0 / 3 ? p + (q - p) * (2.0 / 3 - t) * 6 : p; }
            return Rgb((int)Math.Round(C(h + 1.0 / 3) * 255), (int)Math.Round(C(h) * 255), (int)Math.Round(C(h - 1.0 / 3) * 255));
        }
        public static string Css(byte[] c) => "rgb(" + c[0] + "," + c[1] + "," + c[2] + ")";

        // ---- the fans (CREW): where each stands, its size, its phase; their poses' cells (CPOSE / COFF) ----
        public sealed class Fan { public string K; public double X, S, Fy, Ph; }
        public static readonly Fan[] CREW =
        {
            new Fan { K = "pina", X = 135, S = 1.3, Fy = 188, Ph = 0 }, new Fan { K = "poppy", X = 250, S = 1.38, Fy = 197, Ph = .37 }, new Fan { K = "mallow", X = 365, S = 1.46, Fy = 206, Ph = .71 },
            new Fan { K = "frybo", X = 805, S = 1.46, Fy = 206, Ph = .2 }, new Fan { K = "bean", X = 920, S = 1.38, Fy = 197, Ph = .55 }, new Fan { K = "kiwi", X = 1035, S = 1.3, Fy = 188, Ph = .9 },
        };
        public enum Mood { Ready, Cheer, Excited, Yay, Sad }
        public static readonly int[] PoseN = { 1, 4, 4, 4, 2 }, PoseOff = { 0, 1, 5, 9, 13 };
        public static readonly double[] PoseFps = { 0, 8, 11, 9, 2.5 };
        public const int Cells = 15;
        static readonly string[,] CrowdNames = MakeCrowdNames();
        static string[,] MakeCrowdNames()
        {
            var n = new string[CREW.Length, Cells];
            for (int i = 0; i < CREW.Length; i++) for (int c = 0; c < Cells; c++) n[i, c] = Dir + "crowd-" + CREW[i].K + "-" + c;
            return n;
        }
        public static string CrowdCell(int fan, int cell) => CrowdNames[fan, cell];

        // ---- the pictures (Resources/Club/Hockey) ----
        public const string Dir = "Club/Hockey/";
        public static double[] Box(string name) => HockeyArtData.Box.TryGetValue(name, out var b) ? b : new double[] { 0, 0, 10, 10 };
        /// <summary>The depth bucket nearest a depth a (Buckets: d = a + CB), within [lo, hi].</summary>
        public static int Bucket(double a, int lo, int hi)
        {
            double d = a + CB; int best = lo; double bd = double.MaxValue;
            for (int i = lo; i <= hi; i++) { double e = Math.Abs(Math.Log(d / HockeyArtData.Buckets[i])); if (e < bd) { bd = e; best = i; } }
            return best;
        }

        // ================================================================================================================
        // drawings (dp: `k` dp per stage px)
        // ================================================================================================================
        static string Svg(double w, double h, string body, string defs = "") =>
            $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{Fm(w)}\" height=\"{Fm(h)}\" viewBox=\"0 0 {Fm(w)} {Fm(h)}\" overflow=\"visible\"><defs>{defs}</defs>{body}</svg>";

        /// <summary>The back orb in the match's own look (2026-12-15, the user): a little scoreboard - its dark face in the gold
        /// frame, a ring of its dim lights, the chevron lit in its amber glow. 62 x 66, as the app's back orb.</summary>
        public static readonly string BackOrb = MakeBackOrb();
        static string MakeBackOrb()
        {
            var sb = new StringBuilder("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"62\" height=\"66\" viewBox=\"0 0 62 66\">");
            sb.Append("<defs><radialGradient id=\"bol\"><stop offset=\".35\" stop-color=\"#ffb21f\" stop-opacity=\".55\"/><stop offset=\"1\" stop-color=\"#ffb21f\" stop-opacity=\"0\"/></radialGradient></defs>");
            sb.Append("<circle cx=\"31\" cy=\"35\" r=\"30\" fill=\"#000\" fill-opacity=\".45\"/>");
            sb.Append("<circle cx=\"31\" cy=\"31\" r=\"28.5\" fill=\"#1a0e08\" stroke=\"#c9952c\" stroke-width=\"3\"/>");
            for (int i = 0; i < 16; i++)
            {
                double a = i * Math.PI / 8;
                sb.Append($"<circle cx=\"{Fm(31 + 22 * Math.Cos(a))}\" cy=\"{Fm(31 + 22 * Math.Sin(a))}\" r=\"2\" fill=\"#3a2410\"/>");
            }
            sb.Append("<circle cx=\"30\" cy=\"31\" r=\"17\" fill=\"url(#bol)\"/>");
            sb.Append("<path d=\"M35 21L25 31l10 10\" stroke=\"#ff9b00\" stroke-opacity=\".45\" stroke-width=\"9\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
            sb.Append("<path d=\"M35 21L25 31l10 10\" stroke=\"#ffb21f\" stroke-width=\"5\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
            sb.Append("<path d=\"M35 21L25 31l10 10\" stroke=\"#ffe2a0\" stroke-width=\"1.6\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
            return sb.Append("</svg>").ToString();
        }

        /// <summary>The scoreboard (display(): the dark box, 7 lights a side, the score in amber), its box at stage (88, 10).</summary>
        public static (string svg, float w, float h) Board(int me, int op, float k)
        {
            float w = (float)Math.Ceiling(300 * k), h = (float)Math.Ceiling(48 * k);
            var sb = new StringBuilder();
            sb.Append($"<g transform=\"scale({Fm(k)}) translate(-85 -7)\">");
            sb.Append("<rect x=\"88\" y=\"10\" width=\"294\" height=\"42\" rx=\"10\" fill=\"#1a0e08\" stroke=\"#c9952c\" stroke-width=\"3\"/>");
            for (int i = 0; i < HockeySim.WIN; i++)
                for (int s = 0; s < 2; s++)
                {
                    bool lit = i < (s == 0 ? me : op); double px = s == 1 ? 292 + i * 12 : 178 - i * 12;
                    if (lit) sb.Append($"<circle cx=\"{Fm(px)}\" cy=\"31\" r=\"8\" fill=\"url(#bdl)\"/>");
                    sb.Append($"<circle cx=\"{Fm(px)}\" cy=\"31\" r=\"4.5\" fill=\"{(lit ? "#ffb21f" : "#3a2410")}\"/>");
                }
            sb.Append("</g>");
            var s2 = new UiSvg(w, h);
            s2.Def("<radialGradient id=\"bdl\"><stop offset=\".45\" stop-color=\"#ffb21f\" stop-opacity=\".7\"/><stop offset=\"1\" stop-color=\"#ffb21f\" stop-opacity=\"0\"/></radialGradient>");
            s2.Raw(sb.ToString());
            // the score (Courier New in the sketch: the app has no such face, Baloo 2 in its amber glow)
            var st = new TextStyle { Font = Font, Size = 30 * k, Color = "#ffb21f", Shadows = new[] { new Shadow("#ff9b00", 0, 0, 7 * k) } };
            void Num(string t, double cx) { float tw = UiSvg.BoxWidth(t, st); s2.Text(t, (float)((cx - 85) * k - tw / 2), (float)(24 * k - UiSvg.LineBox(st) / 2), st); }
            Num(me.ToString(CultureInfo.InvariantCulture), 210); Num(":", 235); Num(op.ToString(CultureInfo.InvariantCulture), 260);
            return (s2.Markup, w, h);
        }

        /// <summary>bigText: the countdown, GO!, GOAL! (Baloo 2, a dark edge of size/8), as its own drawing `size` dp high.</summary>
        public static (string svg, float w, float h) Big(string text, float size, string fill) => SleepArt.Word(text, size, fill, BR, Font, 0.125f);

        /// <summary>The fans' YAY! bubble (bubble()): its tail's tip at the bottom-left, the box about (0, 0).</summary>
        public static (string svg, float w, float h, float ox, float oy) Yay(float k)
        {
            var st = new TextStyle { Font = Font, Size = 22 * k, Color = "#3a4f9a" };
            float tw = UiSvg.BoxWidth("YAY!", st) + 18 * k, pad = 4 * k, w = tw + 2 * pad, h = 44 * k + 2 * pad;
            float ox = w / 2, oy = 17 * k + pad;
            var s = new UiSvg(w, h);
            s.Raw($"<g transform=\"translate({Fm(ox)} {Fm(oy)}) scale({Fm(k)})\"><path d=\"{RoundRect(-tw / k / 2, -17, tw / k, 32, 14)}M-6 15L-10 25L5 15z\" fill=\"#fff8e6\" stroke=\"#3a4f9a\" stroke-width=\"3\" stroke-linejoin=\"round\"/><rect x=\"-9\" y=\"12\" width=\"16\" height=\"4.5\" fill=\"#fff8e6\"/></g>");
            s.Text("YAY!", ox - tw / 2, oy - 1 * k - UiSvg.LineBox(st) / 2, st, tw, 0.5f);
            return (s.Markup, w, h, ox, oy);
        }
        static string RoundRect(double x, double y, double w, double h, double r) =>
            $"M{Fm(x + r)} {Fm(y)}H{Fm(x + w - r)}A{Fm(r)} {Fm(r)} 0 0 1 {Fm(x + w)} {Fm(y + r)}V{Fm(y + h - r)}A{Fm(r)} {Fm(r)} 0 0 1 {Fm(x + w - r)} {Fm(y + h)}H{Fm(x + r)}A{Fm(r)} {Fm(r)} 0 0 1 {Fm(x)} {Fm(y + h - r)}V{Fm(y + r)}A{Fm(r)} {Fm(r)} 0 0 1 {Fm(x + r)} {Fm(y)}z";

        /// <summary>A stuck puck's puff (puffDraw): a white ring and a faint fill, a unit circle 100 x 100 (scaled to the
        /// ellipse each frame).</summary>
        public static (string svg, float w, float h) Puff() =>
            (Svg(100, 100, "<circle cx=\"50\" cy=\"50\" r=\"46\" fill=\"rgba(255,255,255,.35)\" stroke=\"#fff\" stroke-width=\"8\"/>"), 100, 100);

        /// <summary>The marquee's name in LED letters (mqSpr: the colour, its glow, a white shine), 310 x 38 stage px.</summary>
        public static (string svg, float w, float h) Marquee(string text, byte[] col, float k)
        {
            float w = (float)Math.Ceiling(310 * k), h = (float)Math.Ceiling(38 * k);
            var c = Css(col);
            var st = new TextStyle { Font = Font, Size = 27 * k, Color = c, LetterSpacing = 4 * k, Shadows = new[] { new Shadow(c, 0, 0, 8 * k), new Shadow(c, 0, 0, 4 * k) } };
            var sh = new TextStyle { Font = Font, Size = 27 * k, Color = "rgba(255,255,255,.55)", LetterSpacing = 4 * k };
            var s = new UiSvg(w, h);
            float top = (h - UiSvg.LineBox(st)) / 2 + 2 * k;
            s.Text(text, 2 * k, top, st, w, 0.5f);
            s.Text(text, 2 * k, top - 1 * k, sh, w, 0.5f);
            return (s.Markup, w, h);
        }

        // ---- the cards (the sketch's .card: cream, a white rim, a brown edge and lip; .gold and .alt buttons) ----
        public static void Card(UiSvg s, float x, float y, float w, float h, float k)
        {
            float r = 32 * k;
            s.Box(x, y + 8 * k, w, h, new BoxStyle { Background = "#6e3c1b", Radius = r, Shadows = new[] { new Shadow("rgba(0,0,0,0.62)", 0, 14 * k, 44 * k) } });
            s.Box(x, y, w, h, new BoxStyle { Gradient = new[] { "#fffaf0", "#fff4e0" }, Radius = r, BorderWidth = 5 * k, BorderColor = BR2 });
            s.Box(x + 5 * k, y + 5 * k, w - 10 * k, h - 10 * k, new BoxStyle { Radius = r - 5 * k, BorderWidth = 4 * k, BorderColor = "#ffffff" });
        }
        /// <summary>A button (.gold: PLAY; .alt: HOW TO PLAY, MENU), its box w x h at x, y (its lip under it).</summary>
        public static void Button(UiSvg s, string label, float x, float y, float w, float h, bool gold, float k)
        {
            float r = (gold ? 24 : 20) * k, lip = (gold ? 5 : 4) * k;
            string edge = gold ? "#b9770e" : BR2;
            s.Box(x, y + lip, w, h, new BoxStyle { Background = edge, Radius = r });
            if (gold) s.Box(x, y, w, h, new BoxStyle { Gradient = new[] { "#ffe27a", "#f2aa1c" }, Radius = r, BorderWidth = 3 * k, BorderColor = edge });
            else s.Box(x, y, w, h, new BoxStyle { Background = "#ffffff", Radius = r, BorderWidth = 3 * k, BorderColor = edge });
            var st = new TextStyle { Font = Font, Size = (gold ? 26 : 19) * k, Color = BR };
            s.Text(label, x, y + (h - UiSvg.LineBox(st)) / 2 + 1 * k, st, w, 0.5f);
        }
        public static float ButtonW(string label, bool gold, float k) =>
            UiSvg.BoxWidth(label, new TextStyle { Font = Font, Size = (gold ? 26 : 19) * k }) + (gold ? 66 : 42) * k;
        /// <summary>A line of text, its middle at cx (h1, p, h2: uppercase spaced, faded).</summary>
        public static void Line(UiSvg s, string text, float cx, float top, float size, float k, string font = Font, float spacing = 0, float opacity = 1, string color = BR)
        {
            var st = new TextStyle { Font = font, Size = size * k, Color = color, LetterSpacing = spacing * k, Opacity = opacity };
            float tw = UiSvg.BoxWidth(text, st);
            s.Text(text, cx - tw / 2, top, st);
        }
        public static string StarStr(int n) => new string('★', n) + new string('☆', 3 - n);
    }
}
