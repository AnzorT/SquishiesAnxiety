// How the Characters page's buttons look (2027-01-01, the user: "make the buttons look really cool"): a rarity's is its
// card's own foil (pearl, sapphire, amethyst, gold) with its gem in a dark socket; a group's has its colours, a pattern of
// its own and its cards' emblem in a white medallion; All is the page's wood with a fan of cards. The name, and how many of
// them the player owns under it. The lit one stands up in a bright ring, with a little arrow to the cards.
// Each is drawn once (CharactersFilter).
using System;
using System.Collections.Generic;
using System.Text;
using SquishSquad.Ui;

namespace SquishSquad.Menu
{
    public static class CharactersButtons
    {
        sealed class Look
        {
            public string[] Face;              // top to bottom
            public string Edge, Ink, Words;    // the outline; the words' outline (null: none); the words
            public string Pattern;             // over the face
        }

        // (the rarities: tools/cards/creature-cards.js FOIL)
        static readonly Dictionary<string, Look> Looks = new Dictionary<string, Look>
        {
            ["all"] = new Look { Face = new[] { "#e0a05c", "#b9713a", "#8f4e24" }, Edge = "#4f2a12", Ink = "#4f2a12", Words = "#fff6e2", Pattern = "grain" },
            ["r0"] = new Look { Face = new[] { "#ffffff", "#efe4d8", "#c9b7a4" }, Edge = "#7d6350", Ink = null, Words = "#5a3e26", Pattern = "foil" },
            ["r1"] = new Look { Face = new[] { "#9ad4ff", "#3f92ee", "#2459bd" }, Edge = "#12306e", Ink = "#12306e", Words = "#ffffff", Pattern = "foil" },
            ["r2"] = new Look { Face = new[] { "#dcaeff", "#9246e4", "#5c22ae" }, Edge = "#30106a", Ink = "#30106a", Words = "#ffffff", Pattern = "stars" },
            ["r3"] = new Look { Face = new[] { "#fff0a0", "#ffc02e", "#dc8408" }, Edge = "#7a4204", Ink = "#7a4204", Words = "#ffffff", Pattern = "rays" },
            ["r4"] = new Look { Face = new[] { "#ffb3dd", "#ff7fc0", "#a468f0" }, Edge = "#6a2478", Ink = "#6a2478", Words = "#ffffff", Pattern = "stars" },
            ["snack"] = new Look { Face = new[] { "#ff8f7a", "#f0463c", "#bf2230" }, Edge = "#6e1018", Ink = "#6e1018", Words = "#ffffff", Pattern = "awning" },
            ["fruit"] = new Look { Face = new[] { "#b6ec6a", "#5fbf3a", "#2f8a2c" }, Edge = "#17501a", Ink = "#17501a", Words = "#ffffff", Pattern = "leaves" },
            ["pet"] = new Look { Face = new[] { "#ffc0d6", "#ff7fa9", "#d84a80" }, Edge = "#7a1e48", Ink = "#7a1e48", Words = "#ffffff", Pattern = "paws" },
            ["ocean"] = new Look { Face = new[] { "#8ef0ee", "#22b6c8", "#107e9c" }, Edge = "#08455c", Ink = "#08455c", Words = "#ffffff", Pattern = "dots" },
            ["forest"] = new Look { Face = new[] { "#a4cf7a", "#55924a", "#2f6438" }, Edge = "#173a20", Ink = "#173a20", Words = "#ffffff", Pattern = "leaves" },
            ["sky"] = new Look { Face = new[] { "#8fa8ff", "#4a5fd6", "#2c3796" }, Edge = "#151c56", Ink = "#151c56", Words = "#ffffff", Pattern = "stars" },
            ["dream"] = new Look { Face = new[] { "#ead0ff", "#b890f0", "#8660cc" }, Edge = "#45297e", Ink = "#45297e", Words = "#ffffff", Pattern = "stars" },
            ["bakery"] = new Look { Face = new[] { "#ffd9a8", "#eba058", "#c06e2c" }, Edge = "#6a3410", Ink = "#6a3410", Words = "#ffffff", Pattern = "dots" },
            ["heroes"] = new Look { Face = new[] { "#ff9a8a", "#d8324a", "#8e1638" }, Edge = "#4a0a22", Ink = "#4a0a22", Words = "#ffffff", Pattern = "foil" },
            ["elemental"] = new Look { Face = new[] { "#ffc46a", "#ff7a2a", "#cc4210" }, Edge = "#6e2006", Ink = "#6e2006", Words = "#ffffff", Pattern = "rays" },
            ["spooky"] = new Look { Face = new[] { "#b694e0", "#6c4a9e", "#40286c" }, Edge = "#20123e", Ink = "#20123e", Words = "#ffffff", Pattern = "dots" },
        };

        /// <summary>How far the lit button stands up, pu.</summary>
        public const double Up = 2;
        const float Spacing = 0.3f;

        static TextStyle Name(float size, string colour, string ink) => new TextStyle { Font = "Fredoka_700Bold", Size = size, LetterSpacing = Spacing, Color = colour, Shadows = Outline(ink, size * 0.085f) };
        static Shadow[] Outline(string ink, float o) => ink == null ? null : new[]
        {
            new Shadow(ink, 0, o * 1.5f, 0), new Shadow(ink, o, 0, 0), new Shadow(ink, -o, 0, 0), new Shadow(ink, 0, -o, 0),
            new Shadow(ink, o * .8f, o * .8f, 0), new Shadow(ink, -o * .8f, o * .8f, 0), new Shadow(ink, o * .8f, -o * .8f, 0), new Shadow(ink, -o * .8f, -o * .8f, 0),
        };

        /// <summary>A name's width, and what a button H high has round its name (pu).</summary>
        public static double TextW(string name, double size) => PageText.Width(name, Name((float)size, "#fff", null));
        public static double Around(double h) => h + 10;

        static string N(double v) => UiSvg.F(v);
        static string Circle(double x, double y, double r, string rest) => $"<circle cx=\"{N(x)}\" cy=\"{N(y)}\" r=\"{N(r)}\" {rest}/>";
        static string Path(string d, string rest) => $"<path d=\"{d}\" {rest}/>";
        static string RR(float x, float y, float w, float h, float r) => UiSvg.RRect(x, y, w, h, new[] { r, r, r, r });

        static string Gradient(UiSvg s, string id, string[] c)
        {
            id = s.NewId(id);
            var b = new StringBuilder($"<linearGradient id=\"{id}\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\">");
            for (int i = 0; i < c.Length; i++) b.Append($"<stop offset=\"{N(i / (c.Length - 1.0))}\" stop-color=\"{c[i]}\"/>");
            s.Def(b.Append("</linearGradient>").ToString());
            return $"fill=\"url(#{id})\"";
        }

        public static void Draw(UiSvg s, float x, float y, float w, float h, string look, string name, string count, float size, bool on)
        {
            if (look == null || !Looks.TryGetValue(look, out var k)) k = Looks["all"];
            const float R = 10, Line = 1.8f, Drop = 3;
            float top = on ? y - (float)Up : y, drop = on ? Drop + (float)Up : Drop;
            // the ring round the lit one, and its arrow to the cards
            if (on)
            {
                float mx = x + w / 2, ay = y + h + Drop;
                s.Raw(Path($"M{N(mx - 7)} {N(ay)}h14l-7 6.5z", $"fill=\"#fff6c8\" stroke=\"{k.Edge}\" stroke-width=\"1.4\" stroke-linejoin=\"round\""));
                s.Raw(Path(RR(x - 3.6f, top - 3.6f, w + 7.2f, h + drop + 7.2f, R + 3.6f), "fill=\"#ffe680\" fill-opacity=\"0.45\""));
                s.Raw(Path(RR(x - 2.1f, top - 2.1f, w + 4.2f, h + drop + 4.2f, R + 2.1f), "fill=\"#fffbe6\""));
            }
            // its thickness, its outline, its face
            s.Raw(Path(RR(x, top + drop, w, h, R), $"fill=\"{k.Edge}\""));
            s.Raw(Path(RR(x, top, w, h, R), $"fill=\"{k.Edge}\""));
            float fx = x + Line, fy = top + Line, fw = w - 2 * Line, fh = h - 2 * Line, fr = R - Line;
            string face = RR(fx, fy, fw, fh, fr);
            s.Raw(Path(face, Gradient(s, "f", k.Face)));
            string clip = s.NewId("c");
            s.Def($"<clipPath id=\"{clip}\">{Path(face, "")}</clipPath>");
            s.Open($"clip-path=\"url(#{clip})\"");
            s.Raw(Pattern(k.Pattern, fx, fy, fw, fh));
            // (the gloss over its upper half; the shade along its foot)
            s.Raw(Path($"M{N(fx)} {N(fy)}H{N(fx + fw)}V{N(fy + fh * .36)}Q{N(fx + fw / 2)} {N(fy + fh * .56)} {N(fx)} {N(fy + fh * .36)}Z", "fill=\"#ffffff\" fill-opacity=\"0.26\""));
            s.Raw(Path($"M{N(fx)} {N(fy + fh - 2.4)}H{N(fx + fw)}V{N(fy + fh)}H{N(fx)}Z", $"fill=\"{k.Edge}\" fill-opacity=\"0.28\""));
            s.Close();
            s.Raw(Path(RR(fx + .7f, fy + .7f, fw - 1.4f, fh - 1.4f, fr - .7f), "fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.6\" stroke-width=\"1.1\""));
            // the medallion
            float mr = h / 2 - 2.2f, cx = x + h / 2 + 1.6f, cy = top + h / 2;
            bool group = GroupEmblems.Of(look).Length > 0;
            s.Raw(Circle(cx, cy + 1, mr + .6, $"fill=\"{k.Edge}\""));
            s.Raw(Circle(cx, cy, mr, $"fill=\"{(look == "r3" || look == "r2" || look == "all" ? "#ffd65c" : "#ffffff")}\" stroke=\"{k.Edge}\" stroke-width=\"1.2\""));
            s.Raw(Circle(cx, cy, mr - 1.9, group ? "fill=\"#fffdf8\"" : Gradient(s, "m", new[] { k.Edge, k.Face[2] })));
            s.Raw($"<g transform=\"translate({N(cx)} {N(cy)}) scale({N((mr - 1.9) / 40 * (group ? 1.12 : 1))})\">{(group ? GroupEmblems.Of(look) : Gem(look))}</g>");
            // the name, and the count under it
            float left = cx + mr + 2, room = x + w - 5 - left, cs = Math.Min(9.5f, size * 0.76f);
            var ns = Name(size, k.Words, k.Ink);
            var ct = new TextStyle { Font = "Nunito_800ExtraBold", Size = cs, LetterSpacing = 0.3f, Color = k.Words, Shadows = Outline(k.Ink, 0.6f) };
            float nh = size * 0.74f, ch = cs * 0.72f, gap = 3.2f, all = nh + gap + ch, ty = top + (h - all) / 2;
            void Words(string t, TextStyle st, float cap, float capTop) => s.Text(t, left + (room - (float)PageText.Width(t, st)) / 2, capTop + cap - (UiSvg.Baseline(st, 0)), st);
            Words(name, ns, nh, ty);
            Words(count, ct, ch, ty + nh + gap);
        }

        // the face's own pattern (clipped to it)
        static string Pattern(string p, float x, float y, float w, float h)
        {
            var b = new StringBuilder();
            switch (p)
            {
                case "grain":
                    for (int i = 0; i < 3; i++) { double gy = y + h * (.3 + .25 * i); b.Append(Path($"M{N(x)} {N(gy)}q{N(w / 4)} {N(i % 2 == 0 ? 3 : -3)} {N(w / 2)} 0t{N(w / 2)} 0", "fill=\"none\" stroke=\"#5a2e12\" stroke-opacity=\"0.28\" stroke-width=\"1.1\"")); }
                    break;
                case "foil":
                    for (double q = x + h * .9; q < x + w + h; q += 27) b.Append(Path($"M{N(q)} {N(y)}h7l{N(-h * .6)} {N(h)}h-7z", "fill=\"#ffffff\" fill-opacity=\"0.34\"")).Append(Path($"M{N(q + 10)} {N(y)}h2l{N(-h * .6)} {N(h)}h-2z", "fill=\"#ffffff\" fill-opacity=\"0.26\""));
                    break;
                case "awning":
                    for (double q = x; q < x + w; q += 14) b.Append(Path($"M{N(q)} {N(y)}h7v{N(h)}h-7z", "fill=\"#ffffff\" fill-opacity=\"0.2\""));
                    break;
                case "rays":
                    { double cx = x + w / 2, cy = y + h * .6, r = w; for (int i = 0; i < 16; i += 1) { double a = i * Math.PI / 8 + .1, e = a + Math.PI / 16; b.Append(Path($"M{N(cx)} {N(cy)}L{N(cx + Math.Cos(a) * r)} {N(cy + Math.Sin(a) * r)}L{N(cx + Math.Cos(e) * r)} {N(cy + Math.Sin(e) * r)}Z", "fill=\"#ffffff\" fill-opacity=\"0.3\"")); } }
                    break;
                default:
                    int n = 0;
                    for (double q = x + h + 3; q < x + w; q += 11, n++)
                    {
                        double py = y + h * (n % 2 == 0 ? .2 : .82);
                        b.Append(p == "stars" ? Path(Star(q, py, n % 3 == 0 ? 3.4 : 2.3, .38), "fill=\"#ffffff\" fill-opacity=\"0.6\"")
                            : p == "leaves" ? Path($"M{N(q - 3.5)} {N(py + 1.5)}q1 -5.5 7 -4.5q.5 5.5 -7 4.5z", "fill=\"#ffffff\" fill-opacity=\"0.34\"")
                            : p == "paws" ? "<g fill=\"#ffffff\" fill-opacity=\"0.5\">" + $"<ellipse cx=\"{N(q)}\" cy=\"{N(py + 1)}\" rx=\"2.3\" ry=\"1.8\"/>" + Circle(q - 2.3, py - 1.2, .85, "") + Circle(q, py - 2.2, .85, "") + Circle(q + 2.3, py - 1.2, .85, "") + "</g>"
                            : Circle(q, py, n % 3 == 0 ? 2.4 : 1.6, "fill=\"#ffffff\" fill-opacity=\"0.34\""));
                    }
                    break;
            }
            return b.ToString();
        }

        static string Star(double x, double y, double r, double inner, int points = 4)
        {
            var b = new StringBuilder();
            for (int i = 0; i < points * 2; i++)
            {
                double a = -Math.PI / 2 + i * Math.PI / points, q = i % 2 == 0 ? r : r * inner;
                b.Append(i == 0 ? "M" : "L").Append(N(x + Math.Cos(a) * q)).Append(' ').Append(N(y + Math.Sin(a) * q));
            }
            return b.Append('Z').ToString();
        }

        // a rarity's gem, and All's cards, about 0, 0 in a socket of radius 40
        static string Gem(string look)
        {
            const string Glint = "fill=\"#ffffff\" fill-opacity=\"0.9\"";
            switch (look)
            {
                case "r0":   // a pearl
                    return Circle(0, 0, 26, "fill=\"#e6d8ca\" stroke=\"#6b5140\" stroke-width=\"4\"") + Circle(-2, -3, 20, "fill=\"#faf3ec\"") + "<ellipse cx=\"-9\" cy=\"-11\" rx=\"8\" ry=\"5.5\" transform=\"rotate(-35 -9 -11)\" fill=\"#ffffff\"/>" + Path("M-10 15Q6 20 16 6", "fill=\"none\" stroke=\"#ffd9e6\" stroke-width=\"4\" stroke-linecap=\"round\"");
                case "r1":   // a diamond
                    return Path("M-18 -22H18L31 -6L0 30L-31 -6Z", "fill=\"#4fb0ff\" stroke=\"#0e2a66\" stroke-width=\"4\" stroke-linejoin=\"round\"") + Path("M-18 -22L-11 -6L0 -22Z", "fill=\"#e6f7ff\"") + Path("M0 -22L11 -6H-11Z", "fill=\"#a8defF\"") + Path("M18 -22L11 -6L0 -22Z", "fill=\"#d2efff\"")
                        + Path("M-11 -6L0 30L-31 -6Z", "fill=\"#8ccdff\"") + Path("M11 -6L0 30L31 -6Z", "fill=\"#2579dc\"") + Path(Star(-14, -14, 9, .3), Glint);
                case "r2":   // a star cut from an amethyst
                    return Path(Star(0, 2, 33, .52, 5), "fill=\"#b45cff\" stroke=\"#240650\" stroke-width=\"4\" stroke-linejoin=\"round\"") + Path(Star(0, 2, 20, .52, 5), "fill=\"#e4b8ff\"") + Path(Star(0, 2, 10, .52, 5), "fill=\"#fbeeff\"") + Path(Star(-13, -11, 9, .3), Glint);
                case "r3":   // a crown
                    return Path("M-29 19L-32 -14L-15 0L0 -25L15 0L32 -14L29 19Q0 27 -29 19Z", "fill=\"#ffcb3a\" stroke=\"#5a2e02\" stroke-width=\"4\" stroke-linejoin=\"round\"") + Path("M-28 10Q0 18 28 10L29 19Q0 27 -29 19Z", "fill=\"#f09a12\"") + Circle(-32, -16, 5, "fill=\"#fff3b0\" stroke=\"#5a2e02\" stroke-width=\"2.5\"") + Circle(32, -16, 5, "fill=\"#fff3b0\" stroke=\"#5a2e02\" stroke-width=\"2.5\"")
                        + Circle(0, -27, 6, "fill=\"#ff5a6a\" stroke=\"#5a2e02\" stroke-width=\"2.5\"") + Path("M0 0L7 7L0 14L-7 7Z", "fill=\"#ff4a5e\" stroke=\"#7a1020\" stroke-width=\"2\"") + Path("M-22 -2L-19 9", "stroke=\"#fff6c8\" stroke-width=\"4\" stroke-linecap=\"round\"");
                case "r4":   // a rainbow
                    { var b = new StringBuilder(); string[] c = { "#ff6a7a", "#ffc23c", "#6cd86a", "#5cb4ff", "#b48aff" }; for (int i = 0; i < 5; i++) b.Append(Path($"M{N(-29 + i * 5.2)} 14A{N(29 - i * 5.2)} {N(29 - i * 5.2)} 0 0 1 {N(29 - i * 5.2)} 14", $"fill=\"none\" stroke=\"{c[i]}\" stroke-width=\"5.6\"")); return b + Circle(-20, 17, 9, "fill=\"#ffffff\"") + Circle(20, 17, 9, "fill=\"#ffffff\""); }
                default:     // three cards in a fan
                    return Card(-21, "#57a8ff", "-14 3") + Card(21, "#ffc23c", "14 3") + Card(0, "#ff7fa9", "0 -2") + Path(Star(0, -2, 10, .5, 5), "fill=\"#ffffff\"");
            }
        }
        static string Card(int turn, string colour, string at) => $"<g transform=\"translate({at}) rotate({turn})\">" + Path(RR(-13, -20, 26, 38, 5), $"fill=\"{colour}\" stroke=\"#3a1c0a\" stroke-width=\"3.5\"") + Path(RR(-9.5f, -16.5f, 19, 31, 3), "fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.75\" stroke-width=\"2.2\"") + "</g>";

        /// <summary>The shine that crosses the lit button: a soft slanted streak.</summary>
        public static void Shine(UiSvg s, float x, float y)
        {
            s.Raw(Path($"M{N(x + 16)} {N(y)}h10l-14 30h-10z", "fill=\"#ffffff\" fill-opacity=\"0.5\"") + Path($"M{N(x + 30)} {N(y)}h3l-14 30h-3z", "fill=\"#ffffff\" fill-opacity=\"0.4\""));
        }

        /// <summary>The rarity under the name, in its card's colours: its size (pu) and its drawing.</summary>
        public static (double w, double h) TagSize(string name) => (Math.Ceiling(PageText.Width(name.ToUpperInvariant(), Tag("#fff", null))) + 20, 15);
        static TextStyle Tag(string colour, string ink) => new TextStyle { Font = "Nunito_900Black", Size = 9, LetterSpacing = 0.7f, Color = colour, Shadows = Outline(ink, 0.6f) };
        public static void DrawTag(UiSvg s, float x, float y, int rar, string name)
        {
            var k = Looks["r" + rar]; var (w, h) = TagSize(name);
            var t = Tag(k.Words, k.Ink);
            s.Box(x, y, (float)w, (float)h, new BoxStyle { Gradient = k.Face, Radius = (float)h / 2, BorderWidth = 1.6f, BorderColor = k.Edge, Shadows = new[] { new Shadow(k.Edge, 0, 2, 0) } });
            s.Raw(Path($"M{N(x + h / 2)} {N(y + 3.2)}h{N(w - h)}", "stroke=\"#ffffff\" stroke-opacity=\"0.7\" stroke-width=\"1.4\" stroke-linecap=\"round\""));
            string up = name.ToUpperInvariant();
            s.Text(up, x + (float)(w - PageText.Width(up, t)) / 2, y + (float)(h - PageText.Line(t)) / 2, t);
        }
    }
}
