// Squishdoku's drawings as SVG for UiPiece, copied from the app's components (units dp; text laid out as Chrome does,
// UiSvg / UiFont):
//   cushions, ✕, the red glow     src/squishdoku/RoomBoard.js (Cushion, XMark, RedGlow) on src/hop/Pieces.js cushionParts
//   the room title                src/crib/Hud.js RoomTitle (outlined SVG text with a gradient)
//   chips (Blitz)                 src/squishdoku/RegularGame.js styles (landscape, REDESIGN_V8), ui.js Chip
//   the score heads, timer bar    src/squishdoku/Hud.js ScoreRow, TimerBar; ui.js Head
//   hearts                        src/components/Hearts.js
//   a level's HUD (Unity's own)   since 2026-12-08 the user's minimal HUD (the top bar, round tools, the buddy on the
//                                 floor), not the app's columns
//   the buddy's speech bubble     src/squishdoku/Buddy.js
//   the LEVEL banner              RegularGame.js banner
// Positions are what Chrome lays out on the reference screen (tools/unity/squishdoku-test checks them).
using System;
using System.Collections.Generic;
using System.Globalization;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;

namespace SquishSquad.Games.Squishdoku
{
    public static class SdArt
    {
        public const string INK = "#5b3418", RING = "#6b4426", CRIB_INK = "#5b3a29";
        public const string Display = "Fredoka_700Bold", Heavy = "Nunito_800ExtraBold", Black = "Nunito_900Black";
        public static readonly string[] TIER_NAMES = { "EASY", "MEDIUM", "HARD", "EXPERT", "MASTER", "LEGEND" };
        public static readonly string[] TIER_COLORS = { "#3ddc97", "#5fb8ff", "#ff8a4a", "#e01e4a", "#8f3cf2", "#f5a300" };

        /// <summary>cushions.js: the nine patch colours, [edge shade, body, light].</summary>
        public static readonly string[][] PATCHES =
        {
            new[] { "#9a2a78", "#d64f9f", "#f39acb" }, new[] { "#1d6fa0", "#3c9fdc", "#94d2f7" }, new[] { "#b07a12", "#e5ad3a", "#fbd88a" },
            new[] { "#55309f", "#8460d8", "#bba2f2" }, new[] { "#1f7650", "#3aa774", "#8ad8ae" }, new[] { "#ad5428", "#e2804a", "#f7b892" },
            new[] { "#29489e", "#4c78da", "#9bb6f5" }, new[] { "#16767c", "#2ba7a6", "#86d8d2" }, new[] { "#a12d45", "#dc5a6c", "#f5a2ad" },
        };

        static string F(double v) => UiSvg.F(v);
        static string R(double v) => v.ToString("R", CultureInfo.InvariantCulture);
        static double JsRound(double v) => Math.Floor(v + 0.5);

        // RoomBoard.js colorOf: a patch's Jewel colour as a cushion (its body going to its deep edge, on a darker ring)
        static string Darker(string hex, double k)
        {
            int v = int.Parse(hex.Substring(1), NumberStyles.HexNumber);
            int Ch(int sh) => (int)JsRound(((v >> sh) & 255) * k);
            return $"rgb({Ch(16)},{Ch(8)},{Ch(0)})";
        }

        public static (string c1, string c2, string ring) ColorOf(int col)
        {
            var p = PATCHES[col % PATCHES.Length];
            return (p[1], p[0], Darker(p[0], 0.72));
        }

        // ---- the board (hop/Pieces.js cushionParts, RoomBoard.js) ---------------------------------------------------------
        const double GAP = 0.04;

        /// <summary>A cushion on cell (x, y) at height z, `k` of full size, as SVG elements relative to (ox, oy).</summary>
        public static string CushionParts(Board B, int x, int y, double z, double k, (string c1, string c2, string ring) c, string id, double ox, double oy)
        {
            double S = (1 - 2 * GAP) * k, cx = x + 0.5, cy = y + 0.5;
            double Rr(double d) => Math.Max(0.01, (S / 2 - d) * 0.42);
            string Rect(double d, double dv = 0) => B.RoundRect(cx - S / 2 + d, cy - S / 2 + d + dv, cx + S / 2 - d, cy + S / 2 - d + dv, Rr(d), z, ox, oy);
            var mid = B.Project(cx, cy + 0.03 * S, z);
            double px = mid.S, stroke = Math.Max(1.2, B.T * 0.032);
            return $"<defs><radialGradient id=\"{id}\" cx=\"50%\" cy=\"34%\" rx=\"70%\" ry=\"70%\"><stop offset=\"0\" stop-color=\"{c.c1}\"/><stop offset=\"1\" stop-color=\"{c.c2}\"/></radialGradient></defs>" +
                   $"<path d=\"{Rect(0, 0.06 * S)}\" fill=\"{c.ring}\"/>" +
                   $"<path d=\"{Rect(0)}\" fill=\"{c.ring}\"/>" +
                   $"<path d=\"{Rect(0.035 * S)}\" fill=\"#ffffff\"/>" +
                   $"<path d=\"{Rect(0.075 * S)}\" fill=\"url(#{id})\"/>" +
                   $"<path d=\"{Rect(0.17 * S)}\" fill=\"none\" stroke=\"rgba(255,255,255,0.75)\" stroke-width=\"{R(stroke)}\" stroke-dasharray=\"{R(stroke * 2.5)} {R(stroke * 2)}\"/>" +
                   $"<ellipse cx=\"{R(mid.X - ox)}\" cy=\"{R(mid.Y - oy)}\" rx=\"{R(0.065 * S * px)}\" ry=\"{R(0.055 * S * px * 0.8)}\" fill=\"{c.ring}\" opacity=\"0.45\"/>";
        }

        static string Svg(double w, double h, string inner) => $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(w)}\" height=\"{F(h)}\" viewBox=\"0 0 {F(w)} {F(h)}\" overflow=\"visible\">{inner}</svg>";

        /// <summary>RoomBoard.js Cushion: cell `cell`'s cushion in its box (cellBox z 0.02, pad 0.1).</summary>
        public static (string svg, Board.Box box) Cushion(Board B, int cell, int col)
        {
            int x = cell % B.W, y = cell / B.W;
            var box = B.CellBox(x, y, 0.02, 0.1);
            return (Svg(box.Width, box.Height, CushionParts(B, x, y, 0, 1, ColorOf(col), "sdk" + cell, box.Left, box.Top)), box);
        }

        /// <summary>RoomBoard.js XMark: a ✕ printed on a cushion, white with a brown edge.</summary>
        public static (string svg, Board.Box box) XMark(Board B, int cell)
        {
            int x = cell % B.W, y = cell / B.W;
            var box = B.CellBox(x, y, 0.02, 0.1);
            const double k = 0.2;
            var a = B.PolyPath(new[] { new[] { x + k + 0.04, y + k + 0.02 }, new[] { x + 1 - k - 0.04, y + 1 - k - 0.04 } }, 0.01, box.Left, box.Top);
            var b = B.PolyPath(new[] { new[] { x + 1 - k - 0.04, y + k + 0.02 }, new[] { x + k + 0.04, y + 1 - k - 0.04 } }, 0.01, box.Left, box.Top);
            double w = Math.Max(3, B.T * 0.1);
            return (Svg(box.Width, box.Height,
                $"<path d=\"{a} {b}\" stroke=\"{INK}\" stroke-width=\"{R(w + 3)}\" stroke-linecap=\"round\" fill=\"none\"/>" +
                $"<path d=\"{a} {b}\" stroke=\"#ffffff\" stroke-width=\"{R(w)}\" stroke-linecap=\"round\" fill=\"none\"/>"), box);
        }

        /// <summary>RoomBoard.js RedGlow: the red glow round a cell a wrong creature was put on.</summary>
        public static (string svg, Board.Box box) RedGlow(Board B, int cell)
        {
            int x = cell % B.W, y = cell / B.W;
            var box = B.CellBox(x, y, 0, 0.16);
            var d = B.RoundRect(x - 0.03, y - 0.03, x + 1.03, y + 1.03, 0.26, 0, box.Left, box.Top);
            return (Svg(box.Width, box.Height, $"<path d=\"{d}\" fill=\"rgba(255,77,109,0.45)\" stroke=\"#ff4d6d\" stroke-width=\"{R(Math.Max(2.5, B.T * 0.06))}\"/>"), box);
        }

        /// <summary>hop/Pieces.js Piece's shadow: a soft ellipse under a creature's feet (w x h box).</summary>
        public static string Shadow(float w, float h, string shade) => new UiSvg(w, h).Box(0, 0, w, h, new BoxStyle { Background = shade, Radius = 999 }).Markup;

        // ---- the board's area (the screen minus the old columns' widths: the board stays where it was) and Blitz's header
        public const float LeftW = 236, RightW = 206;
        public const string GLASS = "rgba(91,58,41,0.75)";
        public static readonly TextStyle ChipText = new TextStyle { Font = Display, Size = 11.5f, LetterSpacing = 0.5f, Color = "#ffffff" };
        public static readonly TextStyle BarLabel = new TextStyle { Font = Display, Size = 13.5f, Color = INK };

        // the header row (Blitz's room title and chips; a level's crib button): 8 down, 62.891 tall (the title 40.891 + its
        // chips 24 - 2)
        public const float HeaderY = 8, TitleH = 40.891f;
        public const float CribX = 10, CribY = HeaderY + (TitleH - 2 + 24 - 52) / 2;   // centred in the header row
        public const float BarW = 196, BarH = 34;

        // ui.js Chip: 9 x 3 padding, a 2 dp white border; its width
        public static float Chip(UiSvg s, float x, float y, string text, string bg)
        {
            float w = UiSvg.BoxWidth(text, ChipText) + 18 + 4, h = UiSvg.LineBox(ChipText) + 6 + 4;
            s.Box(x, y + (24 - h) / 2, w, h, new BoxStyle { Background = bg, Radius = 999, BorderWidth = 2, BorderColor = "#ffffff" });
            s.Text(text, x + 2 + 9, y + (24 - h) / 2 + 2 + 3, ChipText);
            return w;
        }

        /// <summary>crib/Hud.js RoomTitle: Fredoka 26 in a cream-to-peach gradient inside a brown outline with a deeper
        /// drop, its &lt;svg&gt; (the text's width + 12 x 40.9) at (x, y).</summary>
        public static void RoomTitle(UiSvg s, string title, float x, float y)
        {
            const float size = 26, pad = 4;
            var font = UiFont.Get(Display);
            double k = size / (double)font.UnitsPerEm;
            float baseline = pad + size * 0.92f;
            double asc = Math.Round(font.Ascender * k), desc = Math.Round(-font.Descender * k);
            var id = s.NewId("rt");
            s.Def($"<linearGradient id=\"{id}\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" y1=\"{F(asc / k)}\" x2=\"0\" y2=\"{F(-desc / k)}\"><stop offset=\"0\" stop-color=\"#fffaf0\"/><stop offset=\"0.6\" stop-color=\"#ffe6b8\"/><stop offset=\"1\" stop-color=\"#ffcf80\"/></linearGradient>");
            string stroke = $"stroke=\"{CRIB_INK}\" stroke-width=\"{F(5 / k)}\" stroke-linejoin=\"round\"";
            s.Glyphs(title, x + pad, y + baseline + 3, Display, size, 0.5f, CRIB_INK, stroke);
            s.Glyphs(title, x + pad, y + baseline, Display, size, 0.5f, CRIB_INK, stroke);
            s.Glyphs(title, x + pad, y + baseline, Display, size, 0.5f, $"url(#{id})");
        }

        /// <summary>royal/Lettering.js (the menu's lettering): Ui/Cards/RoyalLettering, shared with the other games' hubs.</summary>
        public static (string svg, float w, float h) Lettering(string text, float size, string variant = "white") => RoyalLettering.Draw(text, size, variant);

        /// <summary>ui.js Head: a creature's still in a sticker circle, as its own piece (size x size).</summary>
        public static string Head(float size, string picture, string ring, string bg, bool dim = false)
        {
            var s = new UiSvg(size, size);
            CardArt.Head(s, 0, 0, size, picture, ring, bg, dim);
            return s.Markup;
        }

        /// <summary>Hud.js ScoreRow's glow: the gold band behind the heads (192 x 40, a horizontal fade).</summary>
        public static string Glow() =>
            new UiSvg(192, 40).Box(0, 0, 192, 40, new BoxStyle { Gradient = new[] { "rgba(255,226,92,0)", "rgba(255,226,92,0.85)", "rgba(255,226,92,0)" }, GradientAngle = 90, Radius = 999 }).Markup;

        /// <summary>(2026-11-29) Device pixels per dp the timer bars are shown at (each Unity host sets it; 0, the tests:
        /// the fill in 1900 steps, as before).</summary>
        public static float BarPx;

        /// <summary>(2026-11-29) How many steps a `w` wide bar's fill is drawn in: 1900 (a step moved the fill's edge a
        /// quarter of a device pixel, and each was a redraw: 10-30 a second), or with BarPx one a device pixel of the
        /// fill's width (never more than 1900): the edge within half a pixel of the 1900 steps' place, one pixel a step.</summary>
        public static double BarSteps(float w = BarW) => BarPx > 0 ? Math.Min(1900, Math.Max(1, Math.Round((w - 6) * BarPx))) : 1900;
        /// <summary>The step `frac` is drawn at (Bar's frac is the step / BarSteps): a bar is drawn again only when it or the
        /// warning's 1/50 step changes.</summary>
        public static long BarStep(double frac, float w = BarW) => (long)Math.Round(frac * BarSteps(w));

        /// <summary>Hud.js TimerBar under its label and markers: the track with the fill `frac` of the way, yellow then red as
        /// it runs down, and the last seconds' red wash (`warn` its opacity). `w` (196) x 34.</summary>
        public static string Bar(double frac, double warn, float w = BarW)
        {
            float inner = w - 6;
            var s = new UiSvg(w, BarH);
            var track = new BoxStyle { Background = "rgba(91,52,24,0.28)", Radius = 999 };
            s.Box(0, 6, w, 22, track);
            var clip = s.NewId("bc");
            s.Def($"<clipPath id=\"{clip}\"><path d=\"{UiSvg.RRect(3, 9, inner, 16, new[] { 996f, 996, 996, 996 })}\"/></clipPath>");
            s.Open($"clip-path=\"url(#{clip})\"");
            double f = Math.Max(0, Math.Min(1, frac));
            double shift = -inner * (1 - f);
            double yellow = Clamp01((0.45 - frac) / 0.25), red = Clamp01((0.2 - frac) / 0.14);
            if (f > 0)
            {
                s.Open($"transform=\"translate({F(shift)} 0)\"");
                s.Box(3, 9, inner, 16, new BoxStyle { Gradient = new[] { "#b8ffd9", "#3ddc97" } });
                if (yellow > 0) s.Box(3, 9, inner, 16, new BoxStyle { Gradient = new[] { "#fff3a0", "#ffc233" }, Opacity = (float)yellow });
                if (red > 0) s.Box(3, 9, inner, 16, new BoxStyle { Gradient = new[] { "#ffb3c0", "#ff4d6d" }, Opacity = (float)red });
                s.Box(9, 11, inner - 12, 5, new BoxStyle { Background = "rgba(255,255,255,0.55)", Radius = 9 });
                s.Close();
            }
            if (warn > 0) s.Box(3, 9, inner, 16, new BoxStyle { Background = "rgba(255,40,80,0.35)", Opacity = (float)warn });
            s.Close();
            s.Box(0, 6, w, 22, new BoxStyle { BorderWidth = 3, BorderColor = "#ffffff", Radius = 999 });
            return s.Markup;
        }

        /// <summary>The bar's label, centred on it (red in the last seconds).</summary>
        public static string BarText(string label, bool warn, float w = BarW)
        {
            var t = warn ? new TextStyle { Font = Display, Size = 13.5f, Color = "#c4002b" } : BarLabel;
            float lw = UiSvg.BoxWidth(label, t), lh = UiSvg.LineBox(t);
            return new UiSvg(w, BarH).Text(label, Card.Snap(w / 2 - lw / 2), Card.Snap((BarH - lh) / 2), t).Markup;
        }

        /// <summary>(2026-12-08) A score time's tick on the top bar's clock: 3 x 14, white (it fades once its time is past).</summary>
        public static string Tick() => new UiSvg(3, 14).Box(0, 0, 3, 14, new BoxStyle { Background = "rgba(255,255,255,0.9)", Radius = 2 }).Markup;

        // ---- Hearts.js -------------------------------------------------------------------------------------------------
        const string HEART_D = "M12 21 C5 15.5 2 12 2 7.8 C2 4.6 4.4 2.5 7.2 2.5 C9.2 2.5 11 3.6 12 5.4 C13 3.6 14.8 2.5 16.8 2.5 C19.6 2.5 22 4.6 22 7.8 C22 12 19 15.5 12 21 Z";
        public static string HeartEmpty(float size, string empty) =>
            new UiSvg(size, size).Drawing($"<path d=\"{HEART_D}\" fill=\"{empty}\" stroke=\"#ffffff\" stroke-width=\"2\"/>", 0, 0, size, size, "0 0 24 24").Markup;
        public static string HeartFull(float size) =>
            new UiSvg(size, size).Drawing($"<path d=\"{HEART_D}\" fill=\"#ff4d7d\" stroke=\"#ffffff\" stroke-width=\"2\"/><path d=\"M6.5 7 C7 5.6 8.2 5 9.2 5.2\" stroke=\"#ffd6e4\" stroke-width=\"1.6\" stroke-linecap=\"round\" fill=\"none\"/>", 0, 0, size, size, "0 0 24 24").Markup;

        // ---- the minimal HUD (2026-12-08, the user: "the hud is too much confusing, we need to make it as minimal as possible";
        // the layout they approved in the artifact "Squishdoku HUD: minimal layout proposal") ----------------------------------
        // Top left the pause (the crib button, as before) and a small "LV n" tag; top centre one glass pill: the three score
        // creatures (each tumbles off when it's lost, its dim ghost stays), the clock (its ticks: the score times, once the
        // PERFECT run is gone) and, from level 46, the hearts; on the right edge PLACE and MARK, two round buttons; the buddy
        // on the floor bottom left, no panel. No room name, tier / HEAD START chips, time of day or lines of text.
        public const float TopHead = 32, TopHeadStep = 27, TopBarW = 176, PillH = 46, HeartSize = 18;
        /// <summary>The pill's top: its middle level with the crib button's face.</summary>
        public const float TopY = CribY + 24 - PillH / 2;
        static float HeadsW => TopHead + 2 * TopHeadStep;
        public static float PillW(int hearts) => 2 + 6 + HeadsW + 10 + TopBarW + (hearts > 0 ? 10 + hearts * HeartSize + (hearts - 1) * 2 : 0) + 8 + 2;
        /// <summary>The pill's left: centred over the board's area (areaX, areaW).</summary>
        public static float PillX(float areaX, float areaW, int hearts) => Card.Snap(areaX + (areaW - PillW(hearts)) / 2);
        public static float TopHeadX(float pillX, int i) => pillX + 2 + 6 + i * TopHeadStep;
        public const float TopHeadY = TopY + (PillH - TopHead) / 2;
        /// <summary>The clock's box (TopBarW x BarH: its 22 tall track in the middle).</summary>
        public static float TopBarX(float pillX) => pillX + 2 + 6 + HeadsW + 10;
        public const float TopBarY = TopY + PillH / 2 - BarH / 2;
        public static float TopHeartX(float pillX, int i) => TopBarX(pillX) + TopBarW + 10 + i * (HeartSize + 2);
        public const float TopHeartY = TopY + (PillH - HeartSize) / 2;

        /// <summary>The pill: the brown glass, a white edge (w x PillH).</summary>
        public static string Pill(float w) => new UiSvg(w, PillH).Box(0, 0, w, PillH, new BoxStyle { Background = GLASS, Radius = 999, BorderWidth = 2, BorderColor = "rgba(255,255,255,0.9)" }).Markup;

        static readonly TextStyle LvText = new TextStyle { Font = Display, Size = 14, LetterSpacing = 0.5f, Color = "#ffffff" };
        /// <summary>A small tag beside the pause ("LV n", Blitz's "BOARD n"), on the glass; its markup, width and height.</summary>
        public static (string svg, float w, float h) Tag(string t)
        {
            float w = 2 + 11 + UiSvg.BoxWidth(t, LvText) + 11 + 2, h = 2 + 3 + UiSvg.LineBox(LvText) + 3 + 2;
            var s = new UiSvg(w, h);
            s.Box(0, 0, w, h, new BoxStyle { Background = GLASS, Radius = 999, BorderWidth = 2, BorderColor = "rgba(255,255,255,0.9)" });
            s.Text(t, 2 + 11, 2 + 3, LvText);
            return (s.Markup, w, h);
        }
        public const float LevelTagX = CribX + 48 + 8;

        // the tools: two round buttons on the right edge, 12 apart, centred down the screen
        public const float ToolW = 66, ToolH = 66, ToolGap = 12, ToolLip = 4;
        public static float ToolX(float w) => w - 12 - ToolW;
        public static float ToolY(float h, int i) => Card.Snap((h - 2 * ToolH - ToolGap) / 2) + i * (ToolH + ToolGap);
        static readonly TextStyle ToolOn = new TextStyle { Font = Display, Size = 12, LetterSpacing = 0.4f, Color = "#ffffff", Shadows = new[] { new Shadow("#b4561a", 0, 1, 0) } };
        static readonly TextStyle ToolOff = new TextStyle { Font = Display, Size = 12, LetterSpacing = 0.4f, Color = INK };
        const string PAW = "<ellipse cx=\"12\" cy=\"15\" rx=\"6\" ry=\"5\"/><circle cx=\"4.5\" cy=\"8.5\" r=\"2.4\"/><circle cx=\"9\" cy=\"4\" r=\"2.4\"/><circle cx=\"15\" cy=\"4\" r=\"2.4\"/><circle cx=\"19.5\" cy=\"8.5\" r=\"2.4\"/>";

        /// <summary>A tool's face (ToolW x ToolH): PLACE (a paw) or MARK (✕), gold when it's the one picked, cream when not.</summary>
        public static string ToolFace(bool mark, bool on)
        {
            var s = new UiSvg(ToolW, ToolH);
            var face = on ? new BoxStyle { Gradient = new[] { "#ffc46b", "#f2831f" }, Radius = 22, BorderWidth = 3, BorderColor = "#ffffff" }
                : new BoxStyle { Background = "#fffaf0", Radius = 22, BorderWidth = 3, BorderColor = "#ffffff" };
            s.Box(0, 0, ToolW, ToolH, face);
            string ink = on ? "#ffffff" : INK;
            var t = on ? ToolOn : ToolOff;
            string label = mark ? "MARK" : "PLACE";
            float lh = UiSvg.LineBox(t), top = (ToolH - 22 - 2 - lh) / 2;
            string icon = mark ? $"<path d=\"M5 5 L17 17 M17 5 L5 17\" stroke=\"{ink}\" stroke-width=\"3.4\" stroke-linecap=\"round\" fill=\"none\"/>" : $"<g fill=\"{ink}\">{PAW}</g>";
            s.Drawing(icon, (ToolW - (mark ? 22 : 24)) / 2, top, mark ? 22 : 24, 22, mark ? "0 0 22 22" : "0 0 24 22");
            s.Text(label, 0, top + 22 + 2, t, ToolW, 0.5f);
            return s.Markup;
        }

        /// <summary>A tool's lip: the face's shape in its darker colour, drawn ToolLip lower.</summary>
        public static string ToolLipSvg(bool on) => new UiSvg(ToolW, ToolH).Box(0, 0, ToolW, ToolH, new BoxStyle { Background = on ? "#b4561a" : "#c9a47c", Radius = 22 }).Markup;

        // the buddy: on the floor, bottom left (no panel)
        public const float BuddySize = 76, BuddyX = 30;
        public static float BuddyY(float h) => h - 18 - BuddySize;
        /// <summary>The buddy's floor shadow (BuddySize * 0.62 x BuddySize * 0.1).</summary>
        public static string BuddyShadow() => Shadow(BuddySize * 0.62f, BuddySize * 0.1f, "rgba(91,52,24,0.22)");

        /// <summary>Buddy.js's speech bubble (its box w x h, the tail hanging under it).</summary>
        public static (string svg, float w, float h) Bubble(string text, bool bad)
        {
            var t = new TextStyle { Font = Display, Size = 13, Color = bad ? "#e01e4a" : "#6b4426" };
            string edge = bad ? "#e01e4a" : "#6b4426", fill = bad ? "#fff0f3" : "#ffffff";
            float tw = UiSvg.BoxWidth(text, t), lh = UiSvg.LineBox(t);
            float w = Math.Max(54, tw + 20 + 5), h = lh + 6 + 5;
            var s = new UiSvg(w, h + 7);
            s.Box(0, 0, w, h, new BoxStyle { Background = fill, Radius = 14, BorderWidth = 2.5f, BorderColor = edge });
            // the tail: a 12 dp square with its right and bottom edges, turned 45° about its middle, 7 dp below
            s.Open($"transform=\"rotate(45 {F(w / 2)} {F(h + 1)})\"");
            s.Box(w / 2 - 6, h + 1 - 6, 12, 12, new BoxStyle { Background = fill, Borders = new[] { 0f, 2.5f, 2.5f, 0 }, BorderColor = edge });
            s.Close();
            s.Text(text, 2.5f, 2.5f + 3, t, w - 5, 0.5f);
            return (s.Markup, w, h);
        }

        // ---- the LEVEL banner -----------------------------------------------------------------------------------------
        static readonly TextStyle BannerText = new TextStyle { Font = Display, Size = 40, LetterSpacing = 2, Color = "#ffffff", Shadows = new[] { new Shadow(INK, 0, 4, 1) } };
        static readonly TextStyle BannerSub = new TextStyle { Font = Display, Size = 17, LetterSpacing = 1, Color = "#ffe08a", Shadows = new[] { new Shadow(INK, 0, 2, 1) } };

        public static (string svg, float w, float h) Banner(string text, string[] sub)
        {
            float w = UiSvg.BoxWidth(text, BannerText), h = UiSvg.LineBox(BannerText);
            if (sub != null) foreach (var l in sub) w = Math.Max(w, UiSvg.BoxWidth(l, BannerSub));
            float total = h + (sub != null ? 4 + sub.Length * UiSvg.LineBox(BannerSub) : 0);
            var s = new UiSvg(w, total);
            s.Text(text, 0, 0, BannerText);   // (no textAlign: left, when the line under it is wider)
            if (sub != null) for (int i = 0; i < sub.Length; i++) s.Text(sub[i], 0, h + 4 + i * UiSvg.LineBox(BannerSub), BannerSub, w, 0.5f);
            return (s.Markup, w, total);
        }

        static double Clamp01(double v) => Math.Max(0, Math.Min(1, v));
    }
}
