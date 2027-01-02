// The look of a Game Park card whose game isn't open yet (2027-01-01, the user: the planks stay, "just show a level as
// well to show at what level it unlocks"): the card's window dark behind two crossed boards, the house map's
// (map-template.html m.planks: the same wood and outline), and a wooden sign on them with a padlock and the level.
// Pure C#: the markup (UiSvg); ParkCarousel draws the boards once for all the cards and each level's sign once into
// textures, moved with the card's layer after that (OPTIMIZATION.md: drawn once, then moved).
using System;
using System.Collections.Generic;
using System.Globalization;
using SquishSquad.Ui;

namespace SquishSquad.Menu
{
    public static class ParkLock
    {
        /// <summary>The boards' picture, stretched over the card's window (half its size: soft wood needs no more).</summary>
        public const int W = 640, H = 360;
        /// <summary>The sign, the card picture's px.</summary>
        public const int SignW = 520, SignH = 168;
        public const string Boards = "lock:boards", Sign = "lock:sign:";

        const string Dark = "#4a2e1a", Wood = "#c9a06a", Light = "#e0bd8a", Grain = "#a87f4c";
        /// <summary>The dark over a locked game's picture (2027-01-01, the user: "show them in dark so people wont see the
        /// games"): nothing of it, its name neither, shows.</summary>
        public const string Night = "#0c0812";
        static string _boards;
        static readonly Dictionary<string, string> Made = new Dictionary<string, string>();

        /// <summary>The markup of a picture named `res` (Boards, or Sign + its text) and its size.</summary>
        public static string Markup(string res, out int w, out int h)
        {
            if (res == Boards) { w = W; h = H; return _boards ??= DrawBoards(); }
            w = SignW; h = SignH;
            if (!Made.TryGetValue(res, out var m)) Made[res] = m = DrawSign(res.Substring(Sign.Length));
            return m;
        }

        static string F(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);

        static string DrawBoards()
        {
            var s = new UiSvg(W, H);
            s.Raw($"<rect x=\"0\" y=\"0\" width=\"{W}\" height=\"{H}\" fill=\"{Night}\"/>");
            Board(s, 34, 92, 606, 232);
            Board(s, 34, 262, 606, 118);
            return s.Markup;
        }

        /// <summary>The same over a picture `w` x `h` dp with corners `r` (Blitz's on a game's hub): one markup, drawn once.</summary>
        public static string Over(float w, float h, float r, int level)
        {
            var s = new UiSvg(w, h);
            var clip = s.NewId("lk");
            s.Def($"<clipPath id=\"{clip}\"><path d=\"{UiSvg.RRect(0, 0, w, h, new[] { r, r, r, r })}\"/></clipPath>");
            s.Open($"clip-path=\"url(#{clip})\"");
            s.Raw($"<rect x=\"0\" y=\"0\" width=\"{F(w)}\" height=\"{F(h)}\" fill=\"{Night}\"/>");
            // (the boards at the park's own thickness for the height, crossing the whole width)
            double k = h / (double)H;
            s.Open($"transform=\"scale({k.ToString("0.#####", CultureInfo.InvariantCulture)})\"");
            double fw = w / k;
            Board(s, 34, 84, fw - 34, 244);
            Board(s, 34, 270, fw - 34, 110);
            s.Close(); s.Close();
            double sk = h * 0.36 / SignH;
            s.Open($"transform=\"translate({F((w - SignW * sk) / 2)} {F((h - SignH * sk) / 2)}) scale({sk.ToString("0.#####", CultureInfo.InvariantCulture)})\"");
            PaintSign(s, SignOf(level).Substring(Sign.Length));
            s.Close();
            return s.Markup;
        }

        // a board from one end to the other: a soft drop, the outline, the wood, its lit edge, two lines of grain, a nail each end
        static void Board(UiSvg s, double x0, double y0, double x1, double y1)
        {
            double len = Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0)), a = Math.Atan2(y1 - y0, x1 - x0) * 180 / Math.PI, cx = (x0 + x1) / 2, cy = (y0 + y1) / 2, hl = len / 2;
            string L(double y, string col, double sw, double inset, string more = "") => $"<path d=\"M{F(-hl + inset)} {F(y)} H{F(hl - inset)}\" stroke=\"{col}\" stroke-width=\"{F(sw)}\" stroke-linecap=\"round\" fill=\"none\"{more}/>";
            s.Raw($"<g transform=\"translate({F(cx)} {F(cy)}) rotate({F(a)})\">" +
                  L(7, "#1e120a", 58, 0, " stroke-opacity=\"0.3\"") + L(0, Dark, 58, 0) + L(0, Wood, 44, 0) + L(-15, Light, 8, 6) +
                  L(2, Grain, 2.5, 40, " stroke-opacity=\"0.6\"") + L(13, Grain, 2.5, 90, " stroke-opacity=\"0.6\"") +
                  Nail(-hl + 12) + Nail(hl - 12) + "</g>");
        }
        static string Nail(double x) => $"<circle cx=\"{F(x)}\" cy=\"0\" r=\"6\" fill=\"#8a6a4a\" stroke=\"{Dark}\" stroke-width=\"2.5\"/>";

        static string DrawSign(string text)
        {
            var s = new UiSvg(SignW, SignH);
            PaintSign(s, text);
            return s.Markup;
        }
        static void PaintSign(UiSvg s, string text)
        {
            const float p = 6, r = 34;
            s.Box(p, p + 6, SignW - 2 * p, SignH - 2 * p - 6, new BoxStyle { Background = "rgba(30,18,10,0.35)", Radius = r });
            s.Box(p, p, SignW - 2 * p, SignH - 2 * p - 6, new BoxStyle { Gradient = new[] { "#fff3d6", "#f4d7a0" }, Radius = r, BorderWidth = 7, BorderColor = Dark });
            s.Box(p + 20, p + 13, SignW - 2 * p - 40, 7, new BoxStyle { Background = "rgba(255,255,255,0.7)", Radius = 4 });
            // the padlock and the words, centred together
            var st = new TextStyle { Font = "Fredoka_700Bold", Size = 74, Color = "#8a4a06", LetterSpacing = 1.5f };
            const float lockW = 62, gap = 20;
            float room = SignW - 2 * 40, tw = UiSvg.BoxWidth(text, st);
            if (lockW + gap + tw > room) { st.Size *= (room - lockW - gap) / tw; tw = UiSvg.BoxWidth(text, st); }
            float x = (SignW - (lockW + gap + tw)) / 2, mid = (SignH - 6) / 2f;
            s.Raw(Padlock(x + lockW / 2, mid + 2));
            s.Text(text, x + lockW + gap, mid - UiSvg.LineBox(st) / 2, st);
        }

        /// <summary>The padlock (58 x 84 at `k` 1), its middle at x, y (CRIBFLUF's button till it opens has it too: HudArt.LockedTab).</summary>
        public static string Padlock(double x, double y, double k = 1) =>
            $"<g transform=\"translate({F(x)} {F(y)}) scale({k.ToString("0.####", CultureInfo.InvariantCulture)})\">" +
                  $"<path d=\"M-17 -6 V-21 A17 17 0 0 1 17 -21 V-6\" fill=\"none\" stroke=\"{Dark}\" stroke-width=\"15\"/><path d=\"M-17 -6 V-21 A17 17 0 0 1 17 -21 V-6\" fill=\"none\" stroke=\"#cfd6dc\" stroke-width=\"7\"/>" +
                  $"<rect x=\"-29\" y=\"-9\" width=\"58\" height=\"46\" rx=\"11\" fill=\"#ffc53a\" stroke=\"{Dark}\" stroke-width=\"5\"/><rect x=\"-22\" y=\"-3\" width=\"44\" height=\"8\" rx=\"4\" fill=\"#ffe596\"/>" +
                  $"<circle cx=\"0\" cy=\"13\" r=\"6\" fill=\"{Dark}\"/><rect x=\"-2.5\" y=\"14\" width=\"5\" height=\"13\" rx=\"2.5\" fill=\"{Dark}\"/></g>";

        /// <summary>The sign's picture for a level ("LEVEL 4"; Unlocks.Soon: "COMING SOON").</summary>
        public static string SignOf(int level) => Sign + (level >= Screens.Unlocks.Soon ? "COMING SOON" : "LEVEL " + level.ToString(CultureInfo.InvariantCulture));
    }
}
