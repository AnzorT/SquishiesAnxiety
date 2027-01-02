// Squish Time's HUD as the user remade it (2026-12-15, the HUD and polish list #21), drawn once per change, never per
// frame (OPTIMIZATION.md):
//   - the coins: a wooden plaque (Squishdoku's, SdArt.Plaque) with the coin and the player's whole balance; the coins
//     earned fly to it from the finger, one picture per coin (Coin), and the count goes up as each lands;
//   - the ×2 / ×3 / ×4 coin boosts (2027-01-02, the user: "on the right side of the screen, in a column", looking as the
//     button that doubles the coins): three gold pills with a TV (a rewarded ad); while one runs, a wooden plaque at the
//     bottom of the screen says which and how long is left (Timer: drawn once a boost; its bar and clock once a second);
//   (3D or 2D is picked before the screen opens: SquishPick.cs.)
// No UnityEngine: tools/unity/squish-test draws them with the reference rasteriser.
using System;
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;

namespace SquishSquad.Games.Squish
{
    public static class SquishPlayArt
    {
        const string WoodEdge = "rgb(107,68,38)";

        /// <summary>Squishdoku's wooden plaque (SdArt.Plaque: its shade 3 dp under it, the grain, the light top edge).</summary>
        public static void Plaque(UiSvg s, float x, float y, float w, float h, float r)
        {
            s.Box(x, y + 3, w, h, new BoxStyle { Background = WoodEdge, Radius = r });
            s.Box(x, y, w, h, new BoxStyle { Gradient = new[] { "rgb(248,220,174)", "rgb(217,160,102)", "rgb(168,110,58)" }, Radius = r, BorderWidth = 1.5f, BorderColor = WoodEdge });
            float fx = x + 3.5f, fy = y + 3.5f, fw = w - 7, fh = h - 7, fr = Math.Max(2, r - 3.5f);
            s.Box(fx, fy, fw, fh, new BoxStyle { Gradient = new[] { "rgb(242,204,152)", "rgb(222,170,112)", "rgb(196,140,82)" }, Radius = fr });
            var clip = s.NewId("pq");
            s.Def($"<clipPath id=\"{clip}\"><path d=\"{UiSvg.RRect(fx, fy, fw, fh, new[] { fr, fr, fr, fr })}\"/></clipPath>");
            s.Open($"clip-path=\"url(#{clip})\"");
            for (float px = fx + 34; px < fx + fw - 8; px += 46) s.Box(px, fy, 1.5f, fh, new BoxStyle { Background = "rgba(107,68,38,0.1)" });
            s.Box(fx, fy + fh * 0.84f, fw, fh * 0.16f, new BoxStyle { Gradient = new[] { "rgba(60,30,10,0)", "rgba(60,30,10,0.22)" } });
            s.Box(fx, fy, fw, 1.5f, new BoxStyle { Background = "rgba(255,255,255,0.55)" });
            s.Close();
        }

        // ---- the coins' plaque ----
        public const float PillH = 42, CoinSize = 32, CoinX = 5, CoinY = 3.5f, PillTextX = 47;
        /// <summary>The game's own coin (the cat coin of the menu's pill and the yard games' counters; the user, 2026-12-15:
        /// "the coin icon in the squish game isn't the same as in the normal game").</summary>
        public const string CoinHref = "Yard/game/coin";
        public static string Coin(float size) => new UiSvg(size, size).Image(CoinHref, 0, 0, size, size, "xMidYMid meet").Markup;
        static readonly TextStyle PillText = new TextStyle { Font = "Fredoka_700Bold", Size = 18, Color = "#5b3418" };

        /// <summary>The plaque with the balance (its coin is a picture of its own, so it can bump as coins land).</summary>
        public static string Pill(double coins, out float w)
        {
            string t = SquishHudArt.FmtNum(coins);
            w = (float)Math.Ceiling(Math.Max(100, PillTextX + UiSvg.Width(t, PillText) + 16));
            var s = new UiSvg(w, PillH);
            Plaque(s, 0, 0, w, PillH - 3, (PillH - 3) / 2);
            s.Text(t, PillTextX, (PillH - 3 - UiSvg.LineBox(PillText)) / 2, PillText);
            return s.Markup;
        }

        // ---- the boosts' column ----
        public const float AdW = 104, AdGap = 14, AdTv = 30;
        static readonly string[] AdWords = { "×2", "×3", "×4" };
        /// <summary>The i-th boost's label: its multiplier (the TV beside it says it's an ad).</summary>
        public static string AdLabel(int i) => AdWords[i];
        public static CardArt.ButtonLook AdLook(string label) => new CardArt.ButtonLook("coin", label, 22, 8, 8, AdW) { IconW = AdTv };
        /// <summary>The glow behind the one that's running, GlowPad round its button.</summary>
        public const float GlowPad = 10;
        public static string AdGlow(float w, float h)
        {
            var s = new UiSvg(w + 2 * GlowPad, h + 2 * GlowPad);
            s.Box(0, 0, w + 2 * GlowPad, h + 2 * GlowPad, new BoxStyle { Background = "rgba(255,240,140,0.35)", Radius = h });
            s.Box(5, 5, w + 2 * GlowPad - 10, h + 2 * GlowPad - 10, new BoxStyle { Background = "rgba(255,244,160,0.85)", Radius = h });
            return s.Markup;
        }

        // ---- the running boost's plaque ----
        public const float TimerW = 300, TimerH = 46, TimerBottom = 10, TimeX = 130, TimeW = 158;
        static readonly TextStyle TimeText = new TextStyle { Font = "Fredoka_700Bold", Size = 19, Color = "#5b3418" };
        /// <summary>"×3 COINS" on its wooden plaque (TimerW x TimerH + 4).</summary>
        public static string Timer(int i)
        {
            var s = new UiSvg(TimerW, TimerH + 4);
            Plaque(s, 0, 0, TimerW, TimerH, TimerH / 2);
            var t = new CardArt.Title(AdWords[i] + " COINS", 19, "gold") { Outline = 2.5f };
            s.Raw(Inner(t.Markup(), 16, (TimerH - t.H) / 2 - 1));
            return s.Markup;
        }
        /// <summary>The part that changes, a second at a time: the draining bar and "0:47" (TimeW x TimerH, TimeX along the plaque).</summary>
        public static string Time(int secs, int of = 60)
        {
            var s = new UiSvg(TimeW, TimerH);
            const float bx = 2, bw = 98;
            s.Box(bx, 16, bw, 13, new BoxStyle { Background = "rgba(70,40,15,0.55)", Radius = 6.5f });
            float f = Math.Max(0, Math.Min(1, secs / (float)of));
            if (f > 0) s.Box(bx + 2, 18, Math.Max(9, (bw - 4) * f), 9, new BoxStyle { Gradient = new[] { "#ffe680", "#ffb31a" }, Radius = 4.5f });
            s.Text($"{secs / 60}:{secs % 60:00}", 110, (TimerH - UiSvg.LineBox(TimeText)) / 2 - 1, TimeText);
            return s.Markup;
        }

        /// <summary>A boost's button (its lip and gold face; the TV is a picture of its own, rocking: Tv).</summary>
        public static string AdButton(CardArt.ButtonLook look)
        {
            var b = new UiSvg(look.RingW, look.H);
            b.Raw(Inner(look.LipMarkup(), 0, look.H - look.RingH));
            b.Raw(Inner(look.FaceMarkup(), 0, 0));
            return b.Markup;
        }

        /// <summary>The TV with its play mark (the park games' card's, AdRowItem.Tv), `size` dp square.</summary>
        public static string Tv(float size)
        {
            const string ring = "#8a4a00"; double k = size / 64.0;
            return new UiSvg(size, size).Raw($"<g transform=\"translate(0 {UiSvg.F((float)(0.13 * size))}) scale({UiSvg.F((float)k)})\"><path d=\"M22 6 L32 14 L42 4\" fill=\"none\" stroke=\"{ring}\" stroke-width=\"5\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>" +
                $"<rect x=\"3\" y=\"13\" width=\"58\" height=\"38\" rx=\"9\" fill=\"#ffffff\" stroke=\"{ring}\" stroke-width=\"5\"/><path d=\"M26 22 L42 32 L26 42 Z\" fill=\"#d88b29\" stroke=\"#d88b29\" stroke-width=\"3\" stroke-linejoin=\"round\"/></g>").Markup;
        }

        // ---- PLAY's question: 3D or 2D (SquishPick.cs) ----
        public const float PickW = 470, PickH = 272, TileW = 196, TileH = 170, TileGap = 22, TileY = 66, CloseSize = 36;
        /// <summary>The playroom for the 2D tile, w x h (the Unity side: Rooms.Svg's living room, all of it); null: a warm wall.</summary>
        public static Func<float, float, string> PlayroomSvg;

        /// <summary>The wooden card with its question.</summary>
        public static string PickPanel()
        {
            var s = new UiSvg(PickW, PickH);
            Plaque(s, 0, 0, PickW, PickH - 3, 26);
            var t = new CardArt.Title("HOW DO YOU WANT TO SQUISH?", 21, "gold") { Outline = 2.5f, LetterSpacing = 0.5f };
            s.Raw(Inner(t.Markup(), (PickW - t.W) / 2, 14));
            return s.Markup;
        }

        public static (float x, float y) TileAt(int i) => (PickW / 2 - TileGap / 2 - TileW + i * (TileW + TileGap), TileY);
        public static (float x, float y) CloseAt => (PickW - CloseSize + 8, -10);

        /// <summary>A choice: its background (the sky for 3D, the playroom for 2D), the creature's picture (`pic` a
        /// Resources path, `frame` its place in a 0..1 box: Roster.PictureFrame) and its name on a band under it.</summary>
        public static string Tile(bool twoD, string pic, (float x, float y, float w, float h) frame)
        {
            float w = TileW, h = TileH, r = 18;
            var s = new UiSvg(w, h + 5);
            s.Box(0, 5, w, h, new BoxStyle { Background = "rgba(70,40,15,0.45)", Radius = r });
            var clip = s.NewId("tile");
            s.Def($"<clipPath id=\"{clip}\"><path d=\"{UiSvg.RRect(0, 0, w, h, new[] { r, r, r, r })}\"/></clipPath>");
            s.Open($"clip-path=\"url(#{clip})\"");
            string bg = twoD ? PlayroomSvg?.Invoke(w, h) : SquishSky.Svg(w, h);
            if (bg != null) s.Raw(Inner(bg, 0, 0));
            else s.Box(0, 0, w, h, new BoxStyle { Gradient = new[] { "#ffe9c9", "#f6cf9c" } });
            float band = 38, box = h - band - 6;
            if (pic != null) s.Image(pic, (w - box) / 2 + frame.x * box, 6 + frame.y * box, frame.w * box, frame.h * box, "none");
            s.Box(0, h - band, w, band, new BoxStyle { Gradient = new[] { "rgb(242,204,152)", "rgb(196,140,82)" } });
            s.Box(0, h - band, w, 1.5f, new BoxStyle { Background = "rgba(255,255,255,0.6)" });
            var t = new CardArt.Title(twoD ? "2D CHARACTER" : "3D CHARACTER", 17, "gold") { Outline = 2, LetterSpacing = 0.5f };
            s.Raw(Inner(t.Markup(), (w - t.W) / 2, h - band + (band - t.H) / 2 + 1));
            s.Close();
            s.Box(0, 0, w, h, new BoxStyle { Radius = r, BorderWidth = 3, BorderColor = "#ffffff" });
            return s.Markup;
        }

        // ---- Stress Squish resting (SquishAnger, 2026-12-19): the card instead of the question ----
        static readonly TextStyle AngryText = new TextStyle { Font = "Fredoka_700Bold", Size = 16, Color = "#5b3418" };
        public static readonly TextStyle AngryClockText = new TextStyle { Font = "Fredoka_700Bold", Size = 18, Color = "#ffffff", Shadows = new[] { new Shadow("#7a1410", 0, 1.5f, 0) } };
        public const float AngryPicX = 22, AngryPicY = 62, AngryPic = 150, AngryTextX = 192, AngryClockY = 206;

        /// <summary>He's too angry to play: TOO MUCH SQUISHING!, his picture on a red glow with an anger mark, and why. The
        /// time left is a picture of its own (AngryClock).</summary>
        public static string AngryPanel(string name, string pic, (float x, float y, float w, float h) frame)
        {
            var s = new UiSvg(PickW, PickH);
            Plaque(s, 0, 0, PickW, PickH - 3, 26);
            var t = new CardArt.Title("TOO MUCH SQUISHING!", 24, "red") { Outline = 2.5f, LetterSpacing = 0.5f };
            s.Raw(Inner(t.Markup(), (PickW - t.W) / 2, 12));
            float b = AngryPic, px = AngryPicX, py = AngryPicY, cx = px + b / 2, cy = py + b / 2;
            var g = s.NewId("ag");
            s.Def($"<radialGradient id=\"{g}\" cx=\"0.5\" cy=\"0.5\" r=\"0.5\"><stop offset=\"0\" stop-color=\"#ff4a3a\" stop-opacity=\"0.85\"/><stop offset=\"0.6\" stop-color=\"#ff6a4d\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"#ff6a4d\" stop-opacity=\"0\"/></radialGradient>");
            s.Raw($"<circle cx=\"{UiSvg.F(cx)}\" cy=\"{UiSvg.F(cy)}\" r=\"{UiSvg.F(b * 0.56f)}\" fill=\"url(#{g})\"/>");
            if (pic != null) s.Image(pic, px + frame.x * b, py + frame.y * b, frame.w * b, frame.h * b, "none");
            AngerMark(s, px + b - 14, py + 18, 1.3f);
            AngerMark(s, px + 16, py + 40, 0.9f);
            float y = AngryPicY + 4, lh = UiSvg.LineBox(AngryText) + 3, w = PickW - AngryTextX - 22;
            foreach (var para in new[] { "You held " + name + " on one spot for too long.", name + " got really angry and kicked you out!", "Give " + name + " 5 minutes to calm down." })
            {
                foreach (var line in Wrap(para, AngryText, w)) { s.Text(line, AngryTextX, y, AngryText); y += lh; }
                y += 6;
            }
            return s.Markup;
        }

        /// <summary>The time left on a red pill: "Squish again in m:ss" (or that he's calm again), w x h out.</summary>
        public static string AngryClock(string text, out float w, out float h)
        {
            h = 34; w = (float)Math.Ceiling(UiSvg.Width(text, AngryClockText) + 36);
            var s = new UiSvg(w, h + 3);
            s.Box(0, 3, w, h, new BoxStyle { Background = "#6e0c0c", Radius = h / 2 });
            s.Box(0, 0, w, h, new BoxStyle { Gradient = new[] { "#e2453a", "#a51a16" }, Radius = h / 2, BorderWidth = 2, BorderColor = "#ffd6c8" });
            s.Text(text, 0, (h - UiSvg.LineBox(AngryClockText)) / 2, AngryClockText, w, 0.5f);
            h += 3;
            return s.Markup;
        }

        // the cartoon anger mark (four red brackets round a point), `k` its size
        static void AngerMark(UiSvg s, float x, float y, float k)
        {
            string P(float a, float b, float c, float d, float e, float f) => $"<path d=\"M{UiSvg.F(a)} {UiSvg.F(b)} Q{UiSvg.F(c)} {UiSvg.F(d)} {UiSvg.F(e)} {UiSvg.F(f)}\"/>";
            s.Raw($"<g transform=\"translate({UiSvg.F(x)} {UiSvg.F(y)}) scale({UiSvg.F(k)})\" fill=\"none\" stroke-linecap=\"round\">" +
                "<g stroke=\"#ffffff\" stroke-width=\"7\">" + P(-10, -3, -4, -4, -3, -10) + P(3, -10, 4, -4, 10, -3) + P(10, 3, 4, 4, 3, 10) + P(-3, 10, -4, 4, -10, 3) + "</g>" +
                "<g stroke=\"#e0201a\" stroke-width=\"4\">" + P(-10, -3, -4, -4, -3, -10) + P(3, -10, 4, -4, 10, -3) + P(10, 3, 4, 4, 3, 10) + P(-3, 10, -4, 4, -10, 3) + "</g></g>");
        }

        // words to lines no wider than `w`
        static List<string> Wrap(string text, TextStyle t, float w)
        {
            var o = new List<string>(); var line = "";
            foreach (var word in text.Split(' '))
            {
                var next = line.Length == 0 ? word : line + " " + word;
                if (line.Length > 0 && UiSvg.Width(next, t) > w) { o.Add(line); line = word; } else line = next;
            }
            if (line.Length > 0) o.Add(line);
            return o;
        }

        /// <summary>The card's ✕: a small wooden disc.</summary>
        public static string Close()
        {
            float d = CloseSize;
            var s = new UiSvg(d, d + 3);
            s.Box(0, 3, d, d, new BoxStyle { Background = WoodEdge, Radius = d / 2 });
            s.Box(0, 0, d, d, new BoxStyle { Gradient = new[] { "rgb(255,236,200)", "rgb(222,170,112)" }, Radius = d / 2, BorderWidth = 2, BorderColor = WoodEdge });
            float a = d * 0.32f, b = d - a;
            s.Raw($"<path d=\"M{UiSvg.F(a)} {UiSvg.F(a)} L{UiSvg.F(b)} {UiSvg.F(b)} M{UiSvg.F(b)} {UiSvg.F(a)} L{UiSvg.F(a)} {UiSvg.F(b)}\" stroke=\"{WoodEdge}\" stroke-width=\"3.5\" stroke-linecap=\"round\" fill=\"none\"/>");
            return s.Markup;
        }

        // an svg's insides moved to x, y (its own <svg> wrapper dropped)
        static string Inner(string svg, float x, float y)
        {
            int a = svg.IndexOf('>') + 1, b = svg.LastIndexOf("</svg>", StringComparison.Ordinal);
            return $"<g transform=\"translate({UiSvg.F(x)} {UiSvg.F(y)})\">" + svg.Substring(a, b - a) + "</g>";
        }
    }
}
