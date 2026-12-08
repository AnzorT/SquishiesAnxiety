// The kitchen games' pages' pieces of art (FeedFlowView): the back orb, the gold button, outlined words, as the other
// rooms' games pages draw them (Games/Sleep/SleepArt's, copied so the feeding game builds without the Sleepover:
// tools/unity/feed-test). Pure C#, sizes in dp.
using System;
using System.Globalization;
using SquishSquad.Ui;

namespace SquishSquad.Games.Feed
{
    public static class FeedArt
    {
        public const string BR = "#4a2a18", BR2 = "#6e3c1b", INK = "#5a3320", Display = "Fredoka_700Bold", Body = "Nunito_800ExtraBold";
        static string F(double v) => UiSvg.F(v);

        /// <summary>The app's orange back orb, 62 x 66.</summary>
        public const string BackOrb = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"62\" height=\"66\" viewBox=\"0 0 62 66\"><circle cx=\"31\" cy=\"35\" r=\"31\" fill=\"#4a2a18\"/><circle cx=\"31\" cy=\"31\" r=\"31\" fill=\"#6e3c1b\"/><circle cx=\"31\" cy=\"31\" r=\"27.5\" fill=\"#fff\"/><circle cx=\"31\" cy=\"31\" r=\"24.5\" fill=\"#f98a37\"/><path d=\"M36 20L25 31l11 11\" stroke=\"#fff\" stroke-width=\"5\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></svg>";

        /// <summary>Outlined lettering (Fredoka, a thick dark edge under the fill), its own SVG `size` px high.</summary>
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

        /// <summary>The gold button (the games pages' PLAY), w x h, with its label.</summary>
        public static void Button(UiSvg s, string label, float x, float y, float w, float h)
        {
            string[] g = { "#ffe36e", "#ffb01f", "#ff9f1a" }; const string edge = "#a5540c";
            float r = h / 2, lip = Math.Max(3, h * 0.11f);
            s.Box(x, y + lip, w, h, new BoxStyle { Background = edge, Radius = r });
            s.Box(x, y, w, h, new BoxStyle { Gradient = g, Radius = r, BorderWidth = Math.Max(2.5f, h * 0.055f), BorderColor = edge });
            s.Box(x + 3.5f, y + 3.5f, w - 7, h - 7, new BoxStyle { Radius = r - 3.5f, BorderWidth = Math.Max(2, h * 0.05f), BorderColor = "rgba(255,255,255,0.9)" });
            float size = h * 0.42f;
            var (wd, ww, wh) = Word(label, size, "#fff", edge, Display, 0.26f);
            s.Drawing(Inner(wd), x + (w - ww) / 2, y + (h - wh) / 2 + size * 0.06f, ww, wh);
        }

        /// <summary>An &lt;svg&gt;'s inner markup, its ids made unique.</summary>
        public static string Inner(string svg)
        {
            int a = svg.IndexOf('>') + 1, b = svg.LastIndexOf("</svg>", StringComparison.Ordinal);
            if (a <= 0 || b < a) return svg;
            var inner = svg.Substring(a, b - a);
            int n = System.Threading.Interlocked.Increment(ref _uid);
            string pre = "fw" + n.ToString(CultureInfo.InvariantCulture) + "-";
            return inner.Replace("id=\"", "id=\"" + pre).Replace("href=\"#", "href=\"#" + pre).Replace("url(#", "url(#" + pre);
        }
        static int _uid;
    }
}
