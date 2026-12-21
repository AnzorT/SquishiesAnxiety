// The small wooden sign on top of each Game Park card (the user, 2026-12-21): a piece of the card's wood that comes up
// out of its frame's top edge, with "BEST SCORE" and the best carved into it, or "NOT SET YET" while the game has none.
// The sign's size never changes with its text (the user: "fixed, not dynamic"): a longer number is set smaller.
// Pure C#: the markup (UiSvg, in the card picture's px) and where the sign sits on the card; ParkCarousel draws each
// text once into a texture (OPTIMIZATION.md: drawn once, then moved with the card's layer).
using System;
using System.Collections.Generic;
using SquishSquad.Ui;

namespace SquishSquad.Menu
{
    public static class ParkPlaque
    {
        /// <summary>The sign's size, the card picture's px (the reference screen's: 2340 x 1080).</summary>
        public const int W = 360, H = 124;
        /// <summary>How far its bottom edge reaches down into the frame from the card's top edge, px (the frame's top
        /// border is 36 px: its light wood to 22, then the gold line).</summary>
        public const double Into = 22;
        /// <summary>How far it reaches above the card's top edge, px (the card's layer is made that much taller).</summary>
        public const double Above = H - Into;

        public const string NotSet = "NOT SET YET";

        // the card frame's own wood (cards/*.png: its outline, its light wood top to bottom) and the carving
        const string Outline = "#6b4426", WoodTop = "#f8dcae", WoodBottom = "#e2ad72";
        const string Cut = "#8a5530", CutLight = "#fff4de", CutDark = "#5a3518";

        static readonly Dictionary<string, string> Made = new Dictionary<string, string>();

        /// <summary>The sign for `best` (null or empty: NOT SET YET), W x H px; one markup per text.</summary>
        public static string Markup(string best)
        {
            string key = string.IsNullOrEmpty(best) ? "" : best;
            if (Made.TryGetValue(key, out var m)) return m;
            var s = new UiSvg(W, H);
            Paint(s, key);
            m = s.Markup;
            Made[key] = m;
            return m;
        }

        /// <summary>The sign drawn into `s` in px with its top-left at (0, 0) (a caller's group scales and places it: the
        /// Yard Games page's cards).</summary>
        public static void Paint(UiSvg s, string best)
        {
            string key = string.IsNullOrEmpty(best) ? "" : best;
            const float pad = 5, r = 24;
            float x = pad, y = pad, w = W - 2 * pad, h = H - 2 * pad;
            // a soft drop under it, the board with its outline, its top lit, a few lines of grain
            s.Box(x, y + 3, w, h, new BoxStyle { Background = "rgba(60,30,10,0.28)", Radius = r });
            s.Box(x, y, w, h, new BoxStyle { Gradient = new[] { WoodTop, WoodBottom }, Radius = r, BorderWidth = 4, BorderColor = Outline });
            s.Box(x + 10, y + 7, w - 20, 5, new BoxStyle { Background = "rgba(255,255,255,0.45)", Radius = 3 });
            s.Raw($"<g fill=\"none\" stroke=\"#c98f55\" stroke-opacity=\"0.45\" stroke-width=\"2\" stroke-linecap=\"round\">" +
                  $"<path d=\"M30 {UiSvg.F(H * 0.36)} C 90 {UiSvg.F(H * 0.31)} 140 {UiSvg.F(H * 0.40)} 200 {UiSvg.F(H * 0.35)}\"/>" +
                  $"<path d=\"M190 {UiSvg.F(H * 0.80)} C 240 {UiSvg.F(H * 0.75)} 290 {UiSvg.F(H * 0.83)} 332 {UiSvg.F(H * 0.78)}\"/>" +
                  $"<path d=\"M44 {UiSvg.F(H * 0.86)} C 80 {UiSvg.F(H * 0.83)} 110 {UiSvg.F(H * 0.88)} 140 {UiSvg.F(H * 0.85)}\"/></g>");
            // two nails, one each side
            foreach (float nx in new[] { 26f, W - 26f })
                s.Raw($"<circle cx=\"{UiSvg.F(nx)}\" cy=\"{UiSvg.F(H / 2f)}\" r=\"7\" fill=\"#b9824c\" stroke=\"{Outline}\" stroke-width=\"2.5\"/>" +
                      $"<circle cx=\"{UiSvg.F(nx - 2)}\" cy=\"{UiSvg.F(H / 2f - 2)}\" r=\"2.2\" fill=\"#f3d3a2\"/>");
            // the carving: the letters dark, a light edge below them and a dark one above (cut into the wood)
            float room = W - 2 * 46;
            var head = Carved(30, 3);
            s.Text("BEST SCORE", 0, 13, head, W, 0.5f);
            bool none = key.Length == 0;
            var big = Carved(none ? 36 : 56, none ? 2 : 1);
            string text = none ? NotSet : key;
            float tw = UiSvg.BoxWidth(text, big);
            if (tw > room) { big = Carved(big.Size * room / tw, big.LetterSpacing); }
            float lineTop = 13 + UiSvg.LineBox(head) - 2, left = H - 12 - lineTop;
            s.Text(text, 0, lineTop + Math.Max(0, (left - UiSvg.LineBox(big)) / 2), big, W, 0.5f);
        }

        static TextStyle Carved(float size, float spacing) => new TextStyle
        {
            Font = "Fredoka_700Bold", Size = size, Color = Cut, LetterSpacing = spacing,
            Shadows = new[] { new Shadow(CutLight, 0, 2.2f, 0), new Shadow(CutDark, 0, -1.4f, 0) },
        };

        /// <summary>The text a best shows: the number (12345 as "12,345"), or null for none.</summary>
        public static string Text(long best) => best > 0 ? best.ToString("#,0", System.Globalization.CultureInfo.InvariantCulture) : null;
    }
}
