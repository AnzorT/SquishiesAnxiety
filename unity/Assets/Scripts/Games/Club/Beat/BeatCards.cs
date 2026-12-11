// Drop the Beat's cards (2026-12-11, the sketch's page.html cards in the app's cream and gold over the room): the game's
// title, the veil, the card itself, WHO'S DANCING (the squad's tiles with their fun meters and pick badges, LET'S DANCE,
// the HOW TO PLAY link), HOW TO PLAY (four pictures, their moving parts apart: BeatFlowView moves them), the result (the
// pill, the words, the stars, the stats, the fun meters before and after, EDIT SONG / PLAY AGAIN). Every number here is
// where Chrome lays the sketch out (tools/unity/club-beat-test/layout.mjs: the stage at 1170 x 540, k = 1). Each piece
// is a BeatPic in stage px at K px a stage px. Pure C#.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SquishSquad.Ui;

namespace SquishSquad.Games.Club.Beat
{
    public static class BeatCards
    {
        const string Fr = BeatArt.Fr, Nu = BeatArt.Nu, BR2 = "#6e3c1b";
        static string F(double v) => BeatArt.F(v);
        static string RR(double x, double y, double w, double h, double r) => BeatArt.RR(x, y, w, h, Math.Min(r, Math.Min(w, h) / 2));

        /// <summary>CSS line box's baseline: the text's top at `top`, its line `lh` high.</summary>
        public static double Base(string font, double size, double lh, double top) => UiSvg.Baseline(new TextStyle { Font = font, Size = (float)size, LineHeight = (float)lh }, (float)top);
        /// <summary>Words broken into lines no wider than `w`.</summary>
        public static List<string> Wrap(string text, string font, double size, double w)
        {
            var o = new List<string>(); var line = new StringBuilder();
            foreach (var word in text.Split(' '))
            {
                string t = line.Length == 0 ? word : line + " " + word;
                if (line.Length > 0 && BeatArt.TextW(t, font, size) > w) { o.Add(line.ToString()); line.Clear(); line.Append(word); }
                else { line.Clear(); line.Append(t); }
            }
            if (line.Length > 0) o.Add(line.ToString());
            return o;
        }
        /// <summary>CSS filter grayscale(g) on a colour.</summary>
        public static string Grey(string hex, double g)
        {
            BeatArt.ParseHex(hex, out var r, out var gg, out var b);
            double l = 0.2126 * r + 0.7152 * gg + 0.0722 * b;
            int C(double c) => (int)Math.Round(c + (l - c) * g);
            return "#" + C(r).ToString("x2") + C(gg).ToString("x2") + C(b).ToString("x2");
        }

        // ---- the title (#ttl: rotated -3 degrees about its box's middle, a pink glow round the words) ----
        public static BeatPic Title(double k)
        {
            var p = new BeatArt.Pen(0, 0, 600, 200, k);
            double bx = 40, by = 34, bw = 520, bh = 64.4 + 12 + 23.4 * 3;
            p.S.Open($"transform=\"rotate(-3 {F(bx + bw / 2)} {F(by + 75.1)})\"");
            double y0 = Base(Fr, 70, 64.4, by);
            double w1 = BeatArt.TextW("Drop the ", Fr, 70, 1), w2 = BeatArt.TextW("Beat!", Fr, 70, 1);
            p.Def("<filter id=\"dbTg\" x=\"-30%\" y=\"-60%\" width=\"160%\" height=\"220%\"><feGaussianBlur stdDeviation=\"15\"/></filter>");
            p.S.Open("filter=\"url(#dbTg)\" opacity=\".67\"");
            p.Text("Drop the Beat!", bx, y0, Fr, 70, "#ff5fd0", 0, null, 0, 1);
            p.S.Close();
            p.Text("Drop the ", bx, y0, Fr, 70, "#fff", 0, "#2a1250", 17, 1);
            p.Text("Beat!", bx + w1, y0, Fr, 70, "#5ff0ff", 0, "#2a1250", 17, 1);
            var lines = Wrap("Build a song, hit PLAY: the squad dances and the crowd goes wild!", Nu, 18, 430);
            double top = by + 64.4 + 12;
            foreach (var l in lines) { p.Text(l, bx, Base(Nu, 18, 23.4, top), Nu, 18, "#fff", 0, "#2a1250", 8); top += 23.4; }
            p.S.Close();
            return p.Done();
        }

        /// <summary>The veil behind a card (CSS .veil: dark toward the card; `full` the wide card's even dark).</summary>
        public static BeatPic Veil(bool full, double k)
        {
            var p = new BeatArt.Pen(0, 0, 1170, 540, k);
            if (full) p.Raw("<rect width=\"1170\" height=\"540\" fill=\"#0d0620\" fill-opacity=\".78\"/>");
            else p.Def("<linearGradient id=\"dbVl\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\".3\" stop-color=\"#0b0618\" stop-opacity=\"0\"/><stop offset=\".55\" stop-color=\"#1a0b33\" stop-opacity=\".8\"/><stop offset=\"1\" stop-color=\"#120826\"/></linearGradient>")
                .Raw("<rect width=\"1170\" height=\"540\" fill=\"url(#dbVl)\"/>");
            return p.Done();
        }

        /// <summary>The card (CSS .card: 496 high, the cream gradient, the brown border and its white inner line, the brown
        /// drop and a soft shadow) at x, 22, w wide.</summary>
        public static BeatPic Card(double x, double w, double k)
        {
            double y = 22, h = 496;
            var p = new BeatArt.Pen(x - 30, y - 10, w + 60, h + 75, k);
            p.Def("<linearGradient id=\"dbCd\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fffaf0\"/><stop offset=\"1\" stop-color=\"#f8e6c9\"/></linearGradient>" +
                "<filter id=\"dbCs2\" x=\"-20%\" y=\"-20%\" width=\"140%\" height=\"140%\"><feGaussianBlur stdDeviation=\"20\"/></filter>");
            p.Raw($"<path d=\"{RR(x, y + 26, w, h, 40)}\" fill=\"#000\" fill-opacity=\".44\" filter=\"url(#dbCs2)\"/>");
            p.Raw($"<path d=\"{RR(x, y + 14, w, h, 40)}\" fill=\"{BR2}\"/>");
            p.Raw($"<path d=\"{RR(x, y, w, h, 40)}\" fill=\"{BR2}\"/><path d=\"{RR(x + 5, y + 5, w - 10, h - 10, 35)}\" fill=\"#fff\"/><path d=\"{RR(x + 10, y + 10, w - 20, h - 20, 30)}\" fill=\"url(#dbCd)\"/>");
            return p.Done();
        }

        /// <summary>A card's heading (h2: Fredoka 32, gold, a thick brown edge), centred on cx, its line's top at `top`.</summary>
        public static void H2(BeatArt.Pen p, string text, double cx, double top, double size = 32) =>
            p.Text(text, cx, Base(Fr, size, size * 1.05, top), Fr, size, "#ffc531", 0.5, BR2, 9, 0.5);

        // ================================================================================================================
        // WHO'S DANCING
        // ================================================================================================================
        public const double PickX = 574, PickW = 572, InX = 611, InW = 498;
        public const string PickSub = "Up to six on the floor; the ones who need fun are picked for you. The rest of your squishies are the crowd.";
        /// <summary>The card's still words: the heading, the line under it, the HOW TO PLAY link (its line's top: noteTop).</summary>
        public static BeatPic PickHead(double noteTop, double k)
        {
            var p = new BeatArt.Pen(InX - 10, 40, InW + 20, noteTop + 30 - 40, k);
            H2(p, "WHO’S DANCING?", InX + InW / 2, 49);
            double top = 90.6;
            foreach (var l in Wrap(PickSub, Nu, 14, 478)) { p.Text(l, InX + InW / 2, Base(Nu, 14, 18.2, top), Nu, 14, "#7a4a2a", 0.5); top += 18.2; }
            double bl = Base(Nu, 12.5, 17.5, noteTop), lw = BeatArt.TextW("How to play", Nu, 12.5);
            p.Text("How to play", InX + InW / 2, bl, Nu, 12.5, "#b0369a", 0.5);
            p.Raw($"<rect x=\"{F(InX + InW / 2 - lw / 2)}\" y=\"{F(bl + 1.5)}\" width=\"{F(lw)}\" height=\"1.2\" fill=\"#b0369a\"/>");
            return p.Done();
        }
        /// <summary>The tiles' grid: `many` (more than 8 owned) six across, else four.</summary>
        public struct Grid { public double X0, Y0, W, H, Pitch, PitchY; public int Cols; public bool Many; }
        public static Grid GridOf(int owned)
        {
            bool many = owned > 8;
            return many ? new Grid { X0 = 613, Y0 = 139, W = 77, H = 99.9, Pitch = 83, PitchY = 105.9, Cols = 6, Many = true }
                        : new Grid { X0 = 611, Y0 = 137, W = 118.5, H = 117.6, Pitch = 126.5, PitchY = 125.6, Cols = 4, Many = false };
        }
        /// <summary>A squishy's tile (CSS .sq) in its own box (0, 0, g.W x g.H): its name, its fun meter, the pick badge (P1-P6
        /// in its dancer's colour) when picked (`pick` its order, -1: not). Its portrait is a piece of its own (PortraitBox).</summary>
        public static BeatPic Tile(Grid g, string name, double fun, int pick, double k)
        {
            var p = new BeatArt.Pen(-4, -4, g.W + 8, g.H + 8, k);
            bool on = pick >= 0;
            double w = g.W, h = g.H;
            if (on) p.Raw($"<path d=\"{RR(-3, -3, w + 6, h + 6, 21)}\" fill=\"#a5540c\"/><path d=\"{RR(0, 0, w, h, 18)}\" fill=\"#ffb01f\"/><path d=\"{RR(3, 3, w - 6, h - 6, 15)}\" fill=\"#fff4cc\"/>");
            else p.Raw($"<path d=\"{RR(0, 0, w, h, 18)}\" fill=\"#ecd3a8\"/><path d=\"{RR(2.5, 2.5, w - 5, h - 5, 15.5)}\" fill=\"#fff\"/>");
            double m = Math.Max(0, Math.Min(100, fun));
            string nm = name ?? "";
            double ns = g.Many ? 12.5 : 14, nTop = g.Many ? 50 : 64, nH = g.Many ? 15 : 17;
            // (the name's box is the font's content area: its baseline as Chrome's for a line of `nH`)
            p.Text(nm, w / 2, Base(Fr, ns, nH, nTop), Fr, ns, BR2, 0.5);
            double barY = g.Many ? 69.7 : 85.4, barW = w - 22;
            p.Raw($"<rect x=\"11\" y=\"{F(barY)}\" width=\"{F(barW)}\" height=\"8\" rx=\"4\" fill=\"#e9d9bf\"/>");
            if (m > 0) p.Raw($"<rect x=\"11\" y=\"{F(barY)}\" width=\"{F(barW * m / 100)}\" height=\"8\" rx=\"{F(Math.Min(4, barW * m / 200))}\" fill=\"{MeterCol(m)}\"/>");
            string pc = m >= 99.5 ? "Full of fun!" : Math.Round(m).ToString(CultureInfo.InvariantCulture) + "% fun";
            p.Text(pc, w / 2, Base(Nu, 11, 15, barY + 10), Nu, 11, "#9a6a44", 0.5);
            return p.Done();
        }
        /// <summary>A picked tile's badge (P1-P6 in its pick's colour, the tile's top right corner): over the portrait.</summary>
        public static BeatPic Badge(Grid g, int pick, double k)
        {
            double cx = g.W - 5 - 26;
            var p = new BeatArt.Pen(cx - 4, 1, 34, 30, k);
            p.Raw($"<path d=\"{RR(cx - 2.5, 2.5, 31, 27, 13.5)}\" fill=\"#fff\"/><path d=\"{RR(cx, 5, 26, 22, 11)}\" fill=\"{BeatStage.PCol[pick % 6]}\"/>");
            p.Text("P" + (pick + 1), cx + 13, Base(Fr, 13, 22, 5), Fr, 13, "#1a0b33", 0.5);
            return p.Done();
        }
        /// <summary>Where a tile's portrait goes in it (the sketch's .pic box: the rig's 0-100 box): x, y, side.</summary>
        public static (double x, double y, double s) PortraitBox(Grid g) => g.Many ? (15.5, 4, 46) : (29.25, 4, 60);
        public static string MeterCol(double m) => m < 30 ? "#e0533d" : m < 60 ? "#f0a020" : "#4cae5c";

        /// <summary>A big button (CSS .b: 62 high, the gold gradient, white inner line, brown ring and drop) in its own box
        /// (0, 0, w x 62); `alt` the cream one; `off` greyed (disabled).</summary>
        public static BeatPic Button(string text, double w, bool alt, bool off, double k)
        {
            var p = new BeatArt.Pen(-6, -6, w + 12, 62 + 20, k);
            string ring = alt ? BR2 : "#a5540c";
            string[] g = alt ? new[] { "#fffdf7", "#f3e3c8", "#f3e3c8" } : new[] { "#ffe36e", "#ffb01f", "#ff9f1a" };
            if (off) { ring = Grey(ring, 0.7); for (int i = 0; i < 3; i++) g[i] = Grey(g[i], 0.7); }
            p.Def($"<linearGradient id=\"dbBt\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"{g[0]}\"/><stop offset=\".6\" stop-color=\"{g[1]}\"/><stop offset=\"1\" stop-color=\"{g[2]}\"/></linearGradient>");
            if (off) p.S.Open("opacity=\".65\"");
            p.Raw($"<path d=\"{RR(-4, 4, w + 8, 62 + 8, 38)}\" fill=\"{ring}\"/><path d=\"{RR(-4, -4, w + 8, 70, 38)}\" fill=\"{ring}\"/>");
            p.Raw($"<path d=\"{RR(0, 0, w, 62, 31)}\" fill=\"#fff\"/><path d=\"{RR(4, 4, w - 8, 54, 27)}\" fill=\"url(#dbBt)\"/>");
            double size = alt ? 21 : 26;
            double bl = Base(Fr, size, size, (62 - size) / 2);
            if (alt) p.Text(text, w / 2, bl, Fr, size, ring, 0.5, null, 0, 1);
            else p.Text(text, w / 2, bl, Fr, size, "#fff", 0.5, off ? Grey("#a5540c", 0.7) : "#a5540c", 6, 1);
            if (off) p.S.Close();
            return p.Done();
        }

        // ================================================================================================================
        // HOW TO PLAY (four pictures, viewBox 0 0 160 130 each, at 193 x 156.8 in the wide card)
        // ================================================================================================================
        public const double RulesX = 150, RulesW = 870, HowY = 137.6, HowW = 193, HowH = 156.8, HowK = 193.0 / 160;
        public static double HowX(int i) => 187 + i * 201;
        public static readonly string[] HowWords = { "Swipe, tap to hear", "Drag into a slot", "Pairs = bonus", "Press PLAY!" };
        static string HCard(double x, double y, string c, string t, double w = 40) =>
            $"<rect x=\"{F(x)}\" y=\"{F(y + 3)}\" width=\"{F(w)}\" height=\"46\" rx=\"8\" fill=\"#05030c\"/><rect x=\"{F(x)}\" y=\"{F(y)}\" width=\"{F(w)}\" height=\"46\" rx=\"8\" fill=\"{c}\" stroke=\"#fff\" stroke-opacity=\".5\" stroke-width=\"2\"/>" + Txt(t, x + w / 2, y + 31, 21, "#fff", "#3a1f10", 4);
        const string Hand = "<rect x=\"-6\" y=\"-4\" width=\"12\" height=\"30\" rx=\"6\" fill=\"#ffe3c2\" stroke=\"#7a4a2a\" stroke-width=\"2.4\"/><rect x=\"-11\" y=\"14\" width=\"22\" height=\"20\" rx=\"9\" fill=\"#ffe3c2\" stroke=\"#7a4a2a\" stroke-width=\"2.4\"/>";
        static string Sq(string c) => $"<ellipse rx=\"13\" ry=\"12\" fill=\"{c}\"/><circle cx=\"-4.5\" cy=\"-2\" r=\"2\" fill=\"#2a1250\"/><circle cx=\"4.5\" cy=\"-2\" r=\"2\" fill=\"#2a1250\"/><path d=\"M-4 4q4 4 8 0\" stroke=\"#2a1250\" stroke-width=\"1.8\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M-12 -2l-6-9M12 -2l6-9\" stroke=\"{c}\" stroke-width=\"4\" stroke-linecap=\"round\"/>";
        static string Slots8(int hl)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < 8; i++)
                sb.Append($"<rect x=\"{12 + (i % 4) * 36}\" y=\"{14 + (i / 4) * 30}\" width=\"32\" height=\"26\" rx=\"6\" fill=\"{(i == hl ? "#ff5fa8" : "#05030c")}\"{(i == hl ? " fill-opacity=\".33\"" : "")} stroke=\"{(i == hl ? "#fff" : "#6f6496")}\" stroke-width=\"2\"{(i == hl ? "" : " stroke-dasharray=\"4 3\"")}/>");
            return sb.ToString();
        }
        // (text in the pictures: glyphs, the sketch's <text> with paint-order stroke)
        static int _txt;
        static string Txt(string t, double x, double y, double size, string fill, string edge = null, double ew = 0)
        {
            var u = new UiSvg(1, 1);
            double w = BeatArt.TextW(t, Fr, size), x0 = x - w / 2;
            if (edge != null) { var f = UiFont.Get(Fr); double gk = size / f.UnitsPerEm; u.Glyphs(t, (float)x0, (float)y, Fr, (float)size, 0, edge, $"stroke=\"{edge}\" stroke-width=\"{F(ew / gk)}\" stroke-linejoin=\"round\""); }
            u.Glyphs(t, (float)x0, (float)y, Fr, (float)size, 0, fill);
            var m = u.Markup; int a = m.IndexOf("<defs>"), b = m.IndexOf("</defs>");
            string defs = m.Substring(a + 6, b - a - 6), body = m.Substring(b + 7, m.LastIndexOf("</svg>") - b - 7);
            // (each its own glyphs' ids: several of these in one picture)
            string pre = "tx" + (++_txt) + "-", o = (defs.Length > 0 ? "<defs>" + defs + "</defs>" : "") + body;
            return o.Replace("id=\"", "id=\"" + pre).Replace("href=\"#", "href=\"#" + pre).Replace("url(#", "url(#" + pre);
        }
        /// <summary>A picture's moving part: its markup (the picture's units), how it moves, and about where it scales.</summary>
        public sealed class Mover { public string Markup; public char Kind; public double Dx, Dy, Cx, Cy, Delay; }
        /// <summary>Picture i's still part (its frame, what doesn't move) and its moving parts (f: the finger's slide, CSS .fing;
        /// p: a pulse, .pulse; b: a bob, .bob).</summary>
        public static (string still, List<Mover> movers) How(int i)
        {
            var mv = new List<Mover>();
            string st;
            switch (i)
            {
                case 0:
                    st = HCard(10, 56, "#ff5fa8", "1A") + HCard(56, 56, "#3fe0ff", "2A") + HCard(102, 56, "#ffa53d", "3A") +
                         "<path d=\"M40 30l-12 8 12 8M120 30l12 8-12 8\" stroke=\"#fff\" stroke-width=\"5\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M63 38h34\" stroke=\"#ff9fe4\" stroke-width=\"4\" stroke-linecap=\"round\" stroke-dasharray=\"1 8\"/>" +
                         "<path d=\"M121 17h6l8-7v24l-8-7h-6z\" fill=\"#5dff8a\"/>";
                    mv.Add(new Mover { Markup = "<path d=\"M139 18a6 6 0 0 1 0 10M143 13a12 12 0 0 1 0 20\" stroke=\"#5dff8a\" stroke-width=\"2.6\" fill=\"none\" stroke-linecap=\"round\"/>", Kind = 'p', Cx = 143.5, Cy = 23 });
                    mv.Add(new Mover { Markup = $"<g transform=\"translate(86 78)\">{Hand}</g>", Kind = 'f', Dx = -40 });
                    break;
                case 1:
                    st = Slots8(5);
                    mv.Add(new Mover { Markup = HCard(10, 70, "#ff5fa8", "1A", 36), Kind = 'f', Dx = 70, Dy = -36 });
                    mv.Add(new Mover { Markup = $"<g transform=\"translate(34 92)\">{Hand}</g>", Kind = 'f', Dx = 70, Dy = -36 });
                    break;
                case 2:
                    st = "<path d=\"M44 40H116\" stroke=\"#ff5fa8\" stroke-width=\"16\" stroke-opacity=\".3\" stroke-linecap=\"round\"/><path d=\"M44 40H116\" stroke=\"#fff\" stroke-width=\"5\" stroke-linecap=\"round\"/><path d=\"M44 40H116\" stroke=\"#ff5fa8\" stroke-width=\"2.4\" stroke-linecap=\"round\"/>" +
                         HCard(18, 52, "#ff5fa8", "1A", 56) + HCard(86, 52, "#ff5fa8", "1B", 56) +
                         "<path d=\"M16 112l6 6 12-12\" stroke=\"#5dff8a\" stroke-width=\"5\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>";
                    mv.Add(new Mover { Markup = "<path d=\"M80 24l4 8 9 1-7 6 2 9-8-5-8 5 2-9-7-6 9-1z\" fill=\"#ffd23f\" stroke=\"#a5540c\" stroke-width=\"1.6\"/>", Kind = 'p', Cx = 80, Cy = 36 });
                    break;
                default:
                    st = "<path d=\"M30 0L10 90M80 0L80 90M130 0L150 90\" stroke=\"#ff5fd0\" stroke-opacity=\".18\" stroke-width=\"22\"/>";
                    mv.Add(new Mover { Markup = $"<g transform=\"translate(40 92)\">{Sq("#ff8fcf")}</g>", Kind = 'b', Delay = 0 });
                    mv.Add(new Mover { Markup = $"<g transform=\"translate(80 84)\">{Sq("#7ad8ff")}</g>", Kind = 'b', Delay = 0.15 });
                    mv.Add(new Mover { Markup = $"<g transform=\"translate(120 92)\">{Sq("#ffd23f")}</g>", Kind = 'b', Delay = 0.3 });
                    mv.Add(new Mover { Markup = "<rect x=\"52\" y=\"8\" width=\"56\" height=\"34\" rx=\"12\" fill=\"#5dff8a\" fill-opacity=\".25\" stroke=\"#5dff8a\" stroke-width=\"3\"/><path d=\"M69 16l16 9-16 9z\" fill=\"#5dff8a\"/>", Kind = 'p', Cx = 80, Cy = 25 });
                    break;
            }
            return (st, mv);
        }
        /// <summary>The HOW TO PLAY card's still part: its heading, the four pictures' frames and still parts, their words.</summary>
        public static BeatPic RulesHead(double k)
        {
            var p = new BeatArt.Pen(RulesX, 22, RulesW, 300, k);
            H2(p, "HOW TO PLAY", RulesX + RulesW / 2, 49);
            for (int i = 0; i < 4; i++)
            {
                double x = HowX(i);
                p.Raw($"<path d=\"{RR(x, HowY, HowW, HowH, 16)}\" fill=\"#4a2380\"/><path d=\"{RR(x + 3, HowY + 3, HowW - 6, HowH - 6, 13)}\" fill=\"#1a0b33\"/>");
                p.Raw($"<g transform=\"translate({F(x)} {F(HowY)}) scale({F(HowK)})\">{How(i).still}</g>");
                p.Text(HowWords[i], x + HowW / 2, Base(Fr, 17, 18.7, 300.4), Fr, 17, BR2, 0.5);
            }
            return p.Done();
        }
        /// <summary>A moving part on its own (the picture's units: 0 0 160 130).</summary>
        public static BeatPic HowPart(Mover m, double k) => new BeatArt.Pen(-30, -30, 220, 190, k).Raw(m.Markup).Done();

        // ================================================================================================================
        // the result
        // ================================================================================================================
        public sealed class ResultInfo
        {
            public int Clips, Seconds, Stars, Song, Hype, Joins, Clashes, Coins;
            public List<(string name, double before, double after)> Rows = new List<(string, double, double)>();
        }
        /// <summary>Its pieces' tops: the content's middle on the card (CSS .mid: a column, 6 apart, centred in 380).</summary>
        public static double ResultTop(int rows) { double afts = rows > 0 ? rows * 17 + (rows - 1) * 5 : 0, total = 23.8 + 33.3 + 46 + 57 + 20.3 + afts + 5 * 6 - (rows > 0 ? 0 : 6); return 49 + (380 - total) / 2; }
        /// <summary>The result's still part: the pill, the words, the empty stars' places, the stats, the line, the names and
        /// the meters' tracks.</summary>
        public static BeatPic ResultHead(ResultInfo r, double k)
        {
            var p = new BeatArt.Pen(InX - 10, 40, InW + 20, 390, k);
            double cx = InX + InW / 2, y = ResultTop(r.Rows.Count);
            string pill = r.Clips + " CLIPS · " + r.Seconds + " S";
            double pw = BeatArt.TextW(pill, Fr, 14, 0.8) + 28;
            p.Raw($"<path d=\"{RR(cx - pw / 2 - 2.5, y - 2.5, pw + 5, 28.8, 14.4)}\" fill=\"#fff\"/><path d=\"{RR(cx - pw / 2, y, pw, 23.8, 11.9)}\" fill=\"#7a4ad6\"/>");
            p.Text(pill, cx, Base(Fr, 14, 16.8, y + 3), Fr, 14, "#fff", 0.5, null, 0, 0.8);
            y += 23.8 + 6;
            string big = r.Stars >= 3 ? "Legendary song!" : r.Stars == 2 ? "Great song!" : "Nice song!";
            p.Text(big, cx, Base(Fr, 32, 33.28, y), Fr, 32, "#fff", 0.5, BR2, 11);
            y += 33.3 + 6 + 46 + 6;
            string[] lab = { "song", "hype", "clips" }; int[] val = { r.Song, r.Hype, r.Clips };
            for (int i = 0; i < 3; i++)
            {
                double x = InX + i * 168.65, w = 160.7;
                p.Raw($"<path d=\"{RR(x, y, w, 57, 16)}\" fill=\"#ecd3a8\"/><path d=\"{RR(x + 2.5, y + 2.5, w - 5, 52, 13.5)}\" fill=\"#fff\"/>");
                p.Text(val[i].ToString(CultureInfo.InvariantCulture), x + w / 2, Base(Fr, 24, 26.4, y + 8), Fr, 24, "#b0369a", 0.5);
                p.Text(lab[i], x + w / 2, Base(Nu, 13, 15.6, y + 34.4), Nu, 13, "#5a3320", 0.5);
            }
            y += 57 + 6;
            string tip = r.Joins + " pair" + (r.Joins == 1 ? "" : "s") + " joined · " + r.Clashes + " clash" + (r.Clashes == 1 ? "" : "es");
            string coins = r.Coins > 0 ? " · " : "", cw = r.Coins > 0 ? "+" + r.Coins + " coins!" : "";
            double tw = BeatArt.TextW(tip + coins, Nu, 15) + BeatArt.TextW(cw, Nu, 15), tx = cx - tw / 2, tb = Base(Nu, 15, 20.25, y);
            p.Text(tip + coins, tx, tb, Nu, 15, "#5a3320");
            if (cw.Length > 0) p.Text(cw, tx + BeatArt.TextW(tip + coins, Nu, 15), tb, Nu, 15, "#c26a0a");
            y += 20.3 + 6;
            foreach (var row in r.Rows)
            {
                p.Text(row.name, InX, Base(Fr, 17, 17, y), Fr, 17, BR2);
                p.Raw($"<path d=\"{RR(715, y + 0.5, 324, 16, 8)}\" fill=\"#d9bf96\"/><path d=\"{RR(717, y + 2.5, 320, 12, 6)}\" fill=\"#e9d9bf\"/>");
                double a = Math.Max(0, Math.Min(100, row.before)), b = Math.Max(0, Math.Min(100, row.after));
                string d = b > a + 0.5 ? "+" + Math.Round(b - a).ToString(CultureInfo.InvariantCulture) : "—";
                p.Text(d, 1109, Base(Fr, 17, 17, y), Fr, 17, "#3c9a4c", 1);
                y += 17 + 5;
            }
            return p.Done();
        }
        /// <summary>A meter's fill (its after width, its colour; cut to how far it's filled) and the darker part that was there before.</summary>
        public static BeatPic MeterFill(double after, double k) => new BeatArt.Pen(0, 0, 324, 16, k).Raw($"<path d=\"{RR(0, 0, 324, 16, 8)}\" fill=\"{MeterCol(after)}\"/>").Done();
        public static BeatPic MeterBefore(double before, double k)
        {
            double w = 324 * Math.Max(0, Math.Min(100, before)) / 100;
            return new BeatArt.Pen(0, 0, 324, 16, k).Raw(w > 0.5 ? $"<path d=\"M8 0H{F(w)}V16H8Q0 16 0 8Q0 0 8 0Z\" fill=\"#000\" fill-opacity=\".12\"/>" : "").Done();
        }
        /// <summary>A result star (46 px; its middle at 0, 0), gold or empty.</summary>
        public static BeatPic Star(bool on, double k) =>
            new BeatArt.Pen(-25, -25, 50, 50, k).Raw($"<g transform=\"scale({F(46.0 / 48)})\"><path d=\"M0 -21L6.2 -7L21 -6.6L9.4 3.1L13.5 18.2L0 9.5L-13.5 18.2L-9.4 3.1L-21 -6.6L-6.2 -7Z\" fill=\"{(on ? "#ffd23f" : "#e9d9bf")}\" stroke=\"{(on ? "#a5540c" : "#d9bf96")}\" stroke-width=\"3\" stroke-linejoin=\"round\"/></g>").Done();
        public static double StarsY(int rows) => ResultTop(rows) + 23.8 + 6 + 33.3 + 6;
        public static double MetersY(int rows) => StarsY(rows) + 46 + 6 + 57 + 6 + 20.3 + 6;

        /// <summary>Plain bars over the screen's edges past the stage (its letterbox), the page's colour.</summary>
        public static string Bar(double w, double h) => $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(w)}\" height=\"{F(h)}\" viewBox=\"0 0 {F(w)} {F(h)}\"><rect width=\"{F(w)}\" height=\"{F(h)}\" fill=\"#0b0618\"/></svg>";
    }
}
