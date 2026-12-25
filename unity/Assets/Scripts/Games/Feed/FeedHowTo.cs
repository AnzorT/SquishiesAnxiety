// Feed Squad's HOW TO PLAY as pictures (the user, 2026-12-16: "for the games that need it, make pictures, less text"):
// small kitchen scenes drawn with the game's own pieces (WHO'S HUNGRY?'s cards, the plates and their counts, the foods'
// own drawings, the Food bar as NeedArt draws it, the meal's +/- numbers), a squishy's cut-out and HowToArt's finger
// and arrows. Pages: pick who's hungry, drag a food to them, the bar fills; then favourites, yucky food, a plate run out
// and the house's CATALOG button; then the Catalog's Kitchen Food page itself (the user, 2026-12-17: "add the icon of the
// catalog where we say that they can buy in the catalog and the page so they see it": Resources/Feed/howto/catalog-food,
// the Catalog drawn off Unity by tools/unity/house-test foodcat, its right-hand page). Shown by
// Games/Shared/HowToOverlay from FeedFlowView. No UnityEngine here.
using System;
using System.Collections.Generic;
using System.Globalization;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;

namespace SquishSquad.Games.Feed
{
    public static class FeedHowTo
    {
        /// <summary>A Resources text file ("Feed/foods/apple"): the host's (Roster.ReadText; the tests read the file).
        /// null: the foods are drawn as plain dots.</summary>
        public static Func<string, string> ReadText;

        // every picture is drawn in this box, then fitted to the card's; the floor's line, where the feet go
        const float DW = 180, DH = 118, Floor = 100;
        const string Eater = "mittens", Other = "peachy";

        public static HowToStep[][] Pages() => new[]
        {
            new[]
            {
                new HowToStep("Pick a hungry squishy", PickPic),
                new HowToStep("Drag a food to feed them", DragPic),
                new HowToStep("Meals fill up the Food bar", BarPic),
            },
            new[]
            {
                new HowToStep("Favourites fill it the most!", FavPic),
                new HowToStep("Yucky food takes a bit off", YuckPic),
                new HowToStep("Run out? Tap CATALOG in the house", CountPic),
            },
            new[]
            {
                new HowToStep("Kitchen, Food: BUY a pack of 5", CatalogPic),
            },
        };

        /// <summary>The Catalog's Kitchen Food page (house-test foodcat's picture: the right-hand page's first card, its BUY,
        /// the Food tab).</summary>
        public const string CatalogShot = "Feed/howto/catalog-food";

        static string F(double v) => UiSvg.F(v);
        static string I(int v) => v.ToString(CultureInfo.InvariantCulture);

        // ---- the pieces ---------------------------------------------------------------------------------------------------
        // the game's kitchen, simply: the sage wall, the white tiles, the skirting, the terracotta floor (drawn past the
        // design box, so a picture of another shape shows no edge)
        static string Pic(float w, float h, Action<UiSvg> draw, bool dim = false) =>
            HowToArt.Fit(w, h, DW, DH, s => s.Box(0, 0, s.W, s.H, new BoxStyle { Background = "#b3c29e" }), s =>
            {
                s.Box(-60, -60, DW + 120, 90, new BoxStyle { Gradient = new[] { "#a9ba93", "#bccaa8" } });
                s.Box(-60, 30, DW + 120, 52, new BoxStyle { Background = "#f4f3ef" });
                var tiles = new System.Text.StringBuilder();
                for (int r = 0; r < 4; r++) tiles.Append($"M-60 {F(41 + r * 10)}H{F(DW + 60)}");
                for (int c = -6; c < 24; c++) { float x = c * 12 + (c % 2 == 0 ? 0 : 6); tiles.Append($"M{F(x)} 30L{F(x + 8)} 80"); }
                s.Raw($"<path d=\"{tiles}\" fill=\"none\" stroke=\"#e2e0d8\" stroke-width=\"0.9\"/>");
                s.Box(-60, 79, DW + 120, 5, new BoxStyle { Background = "#ffffff" });
                s.Box(-60, 84, DW + 120, 100, new BoxStyle { Gradient = new[] { "#d98361", "#c4613f" } });
                var grout = new System.Text.StringBuilder("M-60 96H240M-60 112H240");
                for (int c = -4; c < 12; c++) { float x = c * 26; grout.Append($"M{F(x + 4)} 84L{F(x)} 96M{F(x + 13)} 96L{F(x + 8)} 112M{F(x + 4)} 112L{F(x - 2)} 140"); }
                s.Raw($"<path d=\"{grout}\" fill=\"none\" stroke=\"#ecb593\" stroke-width=\"1.6\" stroke-linecap=\"round\"/>");
                // (WHO'S HUNGRY?'s dimmed kitchen: one shape, its colour's own alpha, no layer)
                if (dim) s.Box(-60, -60, DW + 120, DH + 120, new BoxStyle { Background = "rgba(42,20,8,0.58)" });
                draw(s);
            });

        /// <summary>A squishy's cut-out standing with its feet at (cx, feet), `w` wide, turned `deg`, or given a `pose`
        /// (HowToArt.Pose: "want" reaching for the food, "eat" mid-bite, "joy", "yuck"), doing that; the top of its head at
        /// rest (where its mouth is goes by that).</summary>
        static float Body(UiSvg s, string key, float cx, float feet, float w, float deg = 0, bool shadow = true, string pose = null)
        {
            float ar = HowToArt.ArOf(key);
            if (pose != null) HowToArt.Pose(s, key + "-" + pose, cx, feet, w, deg, shadow);
            else HowToArt.Creature(s, "Stack/art/" + key, cx, feet, w, ar, deg, shadow);
            return feet - w * ar;
        }

        // the foods' own drawings (Resources/Feed/foods/<food>.xml), read once
        static readonly Dictionary<string, (string vb, string inner, float w, float h)> Foods = new Dictionary<string, (string, string, float, float)>();
        static (string vb, string inner, float w, float h) FoodOf(string food)
        {
            if (Foods.TryGetValue(food, out var f)) return f;
            f = (null, null, 1, 1);
            var xml = ReadText?.Invoke("Feed/foods/" + food);
            if (!string.IsNullOrEmpty(xml))
            {
                int a = xml.IndexOf("viewBox=\"", StringComparison.Ordinal), b = a < 0 ? -1 : xml.IndexOf('"', a + 9);
                int open = xml.IndexOf('>'), close = xml.LastIndexOf("</svg>", StringComparison.Ordinal);
                if (a >= 0 && b > a && open > 0 && close > open)
                {
                    var vb = xml.Substring(a + 9, b - a - 9);
                    var p = vb.Split(' ');
                    if (p.Length == 4 && float.TryParse(p[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var w) && float.TryParse(p[3], NumberStyles.Float, CultureInfo.InvariantCulture, out var h))
                        f = (vb, xml.Substring(open + 1, close - open - 1), w, h);
                }
            }
            return Foods[food] = f;
        }

        /// <summary>A food centred on (x, y), its longer side `size`.</summary>
        static void Food(UiSvg s, string food, float x, float y, float size, float deg = 0)
        {
            var f = FoodOf(food);
            if (f.inner == null) { s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(size * 0.4)}\" fill=\"#ff8a3d\"/>"); return; }
            float k = size / Math.Max(f.w, f.h), w = f.w * k, h = f.h * k;
            if (deg != 0) s.Open($"transform=\"rotate({F(deg)} {F(x)} {F(y)})\"");
            s.Drawing(f.inner, x - w / 2, y - h / 2, w, h, f.vb);
            if (deg != 0) s.Close();
        }

        /// <summary>The platter (FeedView's: cream, the plates' track, the caramel band, the brown rim) round (cx, cy), the
        /// plates' ring `ring` across from it.</summary>
        static void Platter(UiSvg s, float cx, float cy, float ring)
        {
            float R = ring + 13 + 7;
            void Disc(float r, float dy, BoxStyle st) => s.Box(cx - r, cy + dy - r, 2 * r, 2 * r, st);
            Disc(R, 2, new BoxStyle { Background = "rgba(91,58,41,0.18)", Radius = 999 });
            Disc(R, 0, new BoxStyle { Gradient = new[] { "#fffdf8", "#f6ead8" }, Radius = 999 });
            Disc(ring + 16, 0, new BoxStyle { Radius = 999, BorderWidth = 32, BorderColor = "#f1e2cb" });
            Disc(R - 1.2f, 0, new BoxStyle { Radius = 999, BorderWidth = 4, BorderColor = "#e4bf93" });
            Disc(R, 0, new BoxStyle { Radius = 999, BorderWidth = 1.5f, BorderColor = "#c99b6d" });
        }

        /// <summary>A plate (FeedView's: white, its brown rim and inner ring) `d` across, centred on (x, y).</summary>
        static void Plate(UiSvg s, float x, float y, float d)
        {
            s.Raw($"<ellipse cx=\"{F(x)}\" cy=\"{F(y + 1.6)}\" rx=\"{F(d / 2)}\" ry=\"{F(d / 2)}\" fill=\"#b48459\"/>");
            s.Box(x - d / 2, y - d / 2, d, d, new BoxStyle { Gradient = new[] { "#ffffff", "#f6efe4" }, Radius = 999, BorderWidth = 1.6f, BorderColor = "#c99b6d" });
            s.Box(x - d / 2 + 4, y - d / 2 + 4, d - 8, d - 8, new BoxStyle { Radius = 999, BorderWidth = 0.9f, BorderColor = "#eadccb" });
        }

        /// <summary>A plate's count, as the game shows it on the plate's bottom right: brown, red when none are left; n &lt;
        /// 0 the padlock (its fridge not bought).</summary>
        static void Count(UiSvg s, float x, float y, int n)
        {
            float h = 14;
            if (n < 0)
            {
                s.Box(x - h / 2, y - h / 2, h, h, new BoxStyle { Background = "#6b4a33", Radius = 999, BorderWidth = 1.3f, BorderColor = "#ffffff" });
                s.Raw($"<g transform=\"translate({F(x - h / 2 + 2.3)} {F(y - h / 2 + 2)}) scale(.4)\"><rect x=\"5\" y=\"11\" width=\"14\" height=\"10\" rx=\"2.5\" fill=\"#ffe9a8\"/><path d=\"M8 11V8a4 4 0 0 1 8 0v3\" fill=\"none\" stroke=\"#ffe9a8\" stroke-width=\"2.8\" stroke-linecap=\"round\"/></g>");
                return;
            }
            var st = new TextStyle { Font = FeedArt.Display, Size = 9.5f, Color = "#ffffff" };
            string t = I(n);
            float w = Math.Max(h, UiSvg.BoxWidth(t, st) + 7);
            s.Box(x - w / 2, y - h / 2, w, h, new BoxStyle { Background = n == 0 ? "#e0485a" : "#7a4a2a", Radius = 999, BorderWidth = 1.3f, BorderColor = "#ffffff" });
            s.Text(t, x - w / 2, y - UiSvg.LineBox(st) / 2, st, w, 0.5f);
        }

        /// <summary>A meal's number floating off the bar (FeedView's: "+22" green, "-5" red, white-edged), centred on (x, y).</summary>
        static void Gain(UiSvg s, float x, float y, int g, float size = 15)
        {
            string t = (g > 0 ? "+" : "-") + I(Math.Abs(g));   // (a plain "-": the font has no minus sign)
            string fill = g > 0 ? "#2f9e4f" : "#e0485a";
            var (svg, w, h) = FeedArt.Word(t, size, fill, "#ffffff", FeedArt.Display, 0.28f);
            s.Raw(HowToArt.Nest(svg, s.NewId("g") + "-", x - w / 2, y - h / 2));
        }

        /// <summary>The Food bar (FeedView's meter: the cream pill, the apple, "Food", NeedArt's track) `w` wide at (x, y).</summary>
        static void Bar(UiSvg s, float x, float y, float w, int pc)
        {
            float h = 17;
            s.Box(x, y + 1.5f, w, h, new BoxStyle { Background = "#6b4426", Radius = 999 });
            s.Box(x, y, w, h, new BoxStyle { Background = "#fff6e2", Radius = 999, BorderWidth = 1.4f, BorderColor = "#6b4426" });
            s.Raw(NeedArt.Icon("h", x + 5, y + (h - 11) / 2, 11 / 16f));
            var st = new TextStyle { Font = "Fredoka_600SemiBold", Size = 8, Color = "#8a5a36" };
            s.Text("Food", x + 18, y + (h - UiSvg.LineBox(st)) / 2, st);
            float tx = x + 18 + UiSvg.BoxWidth("Food", st) + 5, th = 7.5f;
            NeedArt.Meter(s, tx, y + (h - th) / 2, x + w - 6 - tx, th, pc);
        }

        /// <summary>A heart `r` round centred on (x, y).</summary>
        static void Heart(UiSvg s, float x, float y, float r, string fill = "#ff4f8a", float deg = 0)
        {
            string d = $"M{F(x)} {F(y + r * 0.85)}C{F(x - r * 1.3)} {F(y)} {F(x - r * 0.9)} {F(y - r * 1.05)} {F(x)} {F(y - r * 0.4)}C{F(x + r * 0.9)} {F(y - r * 1.05)} {F(x + r * 1.3)} {F(y)} {F(x)} {F(y + r * 0.85)}Z";
            s.Raw($"<path d=\"{d}\"{(deg != 0 ? $" transform=\"rotate({F(deg)} {F(x)} {F(y)})\"" : "")} fill=\"{fill}\" stroke=\"#ffffff\" stroke-width=\"1.3\" stroke-linejoin=\"round\"/>");
        }

        /// <summary>WHO'S HUNGRY?'s card, small: cream, its picture on peach (red-rimmed when starving), the name, the pink
        /// food meter.</summary>
        static void Tile(UiSvg s, string key, string name, float x, float y, float v)
        {
            const float w = 50, h = 66;
            bool hungry = v < 30;
            s.Box(x, y + 2.5f, w, h - 2.5f, new BoxStyle { Background = FeedArt.BR2, Radius = 9 });
            s.Box(x, y, w, h - 2.5f, new BoxStyle { Gradient = new[] { "#fffaf0", "#f6e3c4" }, Radius = 9, BorderWidth = 1.5f, BorderColor = hungry ? "#e0485a" : FeedArt.BR2 });
            s.Box(x + 4, y + 4, w - 8, 35, new BoxStyle { Gradient = hungry ? new[] { "#ffb59a", "#ff7d6a" } : new[] { "#ffe9cc", "#ffcf9a" }, Radius = 6 });
            Body(s, key, x + w / 2, y + 37, 28, 0, false);
            var ns = new TextStyle { Font = FeedArt.Display, Size = 7.5f, Color = FeedArt.INK };
            s.Text(name, x, y + 40, ns, w, 0.5f);
            float mx = x + 6, my = y + 51, mw = w - 12, mh = 5;
            s.Box(mx, my, mw, mh, new BoxStyle { Background = "#f1e1cb", Radius = mh / 2, BorderWidth = 0.7f, BorderColor = "#d6b994" });
            s.Box(mx, my, Math.Max(mh, mw * v / 100), mh, new BoxStyle { Gradient = new[] { "#ffc2da", "#ff6b9d", "#ff4f8a" }, GradientStops = new[] { 0f, 0.55f, 1f }, Radius = mh / 2 });
        }

        // ---- page 1 -------------------------------------------------------------------------------------------------------
        // WHO'S HUNGRY?: two cards over the dimmed kitchen, the starving one tapped
        static string PickPic(float w, float h) => Pic(w, h, s =>
        {
            Tile(s, Eater, "Mittens", 34, 20, 14);
            Tile(s, Other, "Peachy", 96, 20, 78);
            HowToArt.Hand(s, 81, 50, 24, -10, true);
        }, true);

        // the squishy by the platter (2026-12-19: the foods ride a platter at the left edge, FeedView's), a fish lifted off
        // its plate and dragged to it
        static string DragPic(float w, float h) => Pic(w, h, s =>
        {
            const float cx = 112;
            Body(s, Eater, cx, Floor, 46, pose: "want");
            Platter(s, -22, 58, 58);
            Plate(s, 26, 26, 26); Food(s, "apple", 26, 25, 16);
            Plate(s, 36, 58, 26);
            Plate(s, 26, 90, 26); Food(s, "banana", 26, 89, 17);
            HowToArt.Arc(s, 42, 63, cx - 22, 60, 14, HowToArt.Orange, true, 2.4f);
            Food(s, "fish", 64, 46, 24, -12);
            HowToArt.Hand(s, 66, 52, 24, -16);
        });

        // the Food bar filling, its +14 floating off it, the squishy eating, sparkles
        static string BarPic(float w, float h) => Pic(w, h, s =>
        {
            Bar(s, 30, 9, 120, 72);
            HowToArt.Arrow(s, 120, 46, 120, 30, HowToArt.Green, false, 2.6f);
            Gain(s, 140, 38, 14);
            Body(s, Eater, 90, Floor, 46, pose: "eat");   // (the noodles in its paws, mid-bite)
            HowToArt.Sparkle(s, 58, 62, 6);
            HowToArt.Sparkle(s, 122, 54, 4.5f, "#ffffff");
        });

        // ---- page 2 -------------------------------------------------------------------------------------------------------
        // a favourite (Mittens': fish): hearts round it, +22
        static string FavPic(float w, float h) => Pic(w, h, s =>
        {
            float top = Body(s, Eater, 82, Floor, 48, pose: "joy");
            Food(s, "fish", 82, top + 38, 20, -8);
            Heart(s, 46, 42, 7, "#ff4f8a", -14);
            Heart(s, 122, 32, 8.5f, "#ff6b9d", 12);
            Heart(s, 52, 20, 5, "#ff6b9d", 8);
            HowToArt.Sparkle(s, 118, 62, 5);
            Gain(s, 144, 60, 22, 18);
        });

        // a food it doesn't want (Mittens': lemon): eaten all the same, a shiver, -5
        static string YuckPic(float w, float h) => Pic(w, h, s =>
        {
            float top = Body(s, Eater, 82, Floor, 48, -4, pose: "yuck");
            Food(s, "lemon", 96, top + 38, 24, 16);
            // the shiver: wobbly lines either side
            string wob(float x, float y, int dir) => $"M{F(x)} {F(y)}q{F(dir * 4)} 4 0 8q{F(-dir * 4)} 4 0 8";
            s.Raw($"<path d=\"{wob(46, 46, 1)}{wob(40, 52, 1)}{wob(122, 44, -1)}{wob(128, 50, -1)}\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"3.6\" stroke-linecap=\"round\"/>");
            s.Raw($"<path d=\"{wob(46, 46, 1)}{wob(40, 52, 1)}{wob(122, 44, -1)}{wob(128, 50, -1)}\" fill=\"none\" stroke=\"#7cb342\" stroke-width=\"2\" stroke-linecap=\"round\"/>");
            Gain(s, 144, 30, -5, 18);
        });

        // a plate run out (its red 0, greyed), an arrow to the house's CATALOG button, a finger on it
        static string CountPic(float w, float h) => Pic(w, h, s =>
        {
            const float py = 54, d = 40, px = 34;
            Plate(s, px, py, d);
            Food(s, "banana", px, py - 1, 26);
            s.Raw($"<circle cx=\"{F(px)}\" cy=\"{F(py)}\" r=\"{F(d / 2 - 2)}\" fill=\"rgba(255,250,242,0.45)\"/>");
            Count(s, px + d / 2 - 4, py + d / 2 - 4, 0);
            HowToArt.Arrow(s, px + d / 2 + 6, py, 98, py, HowToArt.Orange, true, 2.6f);
            CatalogButton(s, 110, 20, 0.95f);
            HowToArt.Hand(s, 148, 42, 22, -12, true);
        });

        /// <summary>The house drawer's CATALOG button (Resources/House/hud/panel.xml's: the catalog book, the chair on its
        /// cover, the coin, and its cream label) on a piece of the drawer's wood, its top left at (x, y), 58 x 66 at k 1.</summary>
        static void CatalogButton(UiSvg s, float x, float y, float k)
        {
            s.Open($"transform=\"translate({F(x)} {F(y)}) scale({F(k)})\"");
            s.Box(-4, -2, 66, 72, new BoxStyle { Background = "#6b4426", Radius = 12 });
            s.Box(-2, -2, 62, 68, new BoxStyle { Gradient = new[] { "#e6b47c", "#cf955a", "#b47a42" }, GradientStops = new[] { 0f, 0.55f, 1f }, Radius = 11 });
            s.Raw("<g transform=\"translate(4 0)\">"
                + "<path d=\"M12 7 H40 L44 10 V41 H16 L12 38 Z\" fill=\"#fff6e2\" stroke=\"#6b4426\" stroke-width=\"2\" stroke-linejoin=\"round\"/>"
                + "<path d=\"M41 12 V38 M43 13 V39\" stroke=\"#d8c8aa\" stroke-width=\"1\"/>"
                + "<rect x=\"8\" y=\"5\" width=\"30\" height=\"33\" rx=\"3\" fill=\"#6aa58f\" stroke=\"#6b4426\" stroke-width=\"2.2\"/>"
                + "<rect x=\"8\" y=\"5\" width=\"6\" height=\"33\" rx=\"2\" fill=\"#4f8a75\" stroke=\"#6b4426\" stroke-width=\"1.6\"/>"
                + "<path d=\"M18 8.5 H34\" stroke=\"#ffffff\" stroke-width=\"1.6\" stroke-linecap=\"round\" stroke-opacity=\"0.45\"/>"
                + "<rect x=\"18\" y=\"11\" width=\"15\" height=\"3.4\" rx=\"1.7\" fill=\"#fff6e2\"/>"
                + "<rect x=\"19\" y=\"18\" width=\"13\" height=\"7\" rx=\"3\" fill=\"#f2c255\" stroke=\"#6b4426\" stroke-width=\"1.5\"/>"
                + "<rect x=\"17\" y=\"23\" width=\"17\" height=\"7\" rx=\"2.5\" fill=\"#f2c255\" stroke=\"#6b4426\" stroke-width=\"1.5\"/>"
                + "<path d=\"M19.5 30 V32.5 M31.5 30 V32.5\" stroke=\"#6b4426\" stroke-width=\"1.6\" stroke-linecap=\"round\"/>"
                + "<circle cx=\"40\" cy=\"35\" r=\"7\" fill=\"#e2b14a\" stroke=\"#6b4426\" stroke-width=\"2\"/>"
                + "<circle cx=\"40\" cy=\"35\" r=\"4\" fill=\"none\" stroke=\"#fff0b8\" stroke-width=\"1.4\"/>"
                + "</g>");
            // the label: the brown rim, the cream pill, CATALOG
            s.Box(0, 45.5f, 58, 17.4f, new BoxStyle { Background = "#6b4426", Radius = 7.5f });
            s.Box(1.5f, 47, 55, 14.4f, new BoxStyle { Background = "#fff6e2", Radius = 6 });
            var st = new TextStyle { Font = FeedArt.Display, Size = 9.5f, Color = "#6b4426", LetterSpacing = 0.4f };
            s.Text("CATALOG", 0, 47 + (14.4f - UiSvg.LineBox(st)) / 2, st, 58, 0.5f);
            s.Close();
        }

        // ---- page 3 -------------------------------------------------------------------------------------------------------
        // the Catalog's Kitchen Food page as it is (a picture of it), a finger on a pack's BUY
        static string CatalogPic(float w, float h)
        {
            var s = new UiSvg(w, h);
            s.Image(CatalogShot, 0, 0, w, h, "xMidYMid slice");
            // (the picture is 598 x 419: the right-hand page's first card, its name, price and BUY (at (265, 270) of it),
            // and the Food tab under it; where the BUY lands here, the finger kept above the tab)
            float k = Math.Max(w / 598f, h / 419f), ox = (w - 598 * k) / 2, oy = (h - 419 * k) / 2;
            HowToArt.Hand(s, ox + 312 * k, oy + 262 * k, Math.Min(w, h) * 0.2f, -12, true);
            return s.Markup;
        }
    }
}
