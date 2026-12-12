// Squishdoku's drawings as SVG for UiPiece, copied from the app's components (units dp; text laid out as Chrome does,
// UiSvg / UiFont):
//   cushions, ✕, the red glow     src/squishdoku/RoomBoard.js (Cushion, XMark, RedGlow) on src/hop/Pieces.js cushionParts
//   the room title                src/crib/Hud.js RoomTitle (outlined SVG text with a gradient)
//   chips, the glass panels       src/squishdoku/RegularGame.js styles (landscape, REDESIGN_V8), ui.js Chip
//   the score heads, timer bar    src/squishdoku/Hud.js ScoreRow, TimerBar, Marker; ui.js Head
//   hearts                        src/components/Hearts.js
//   the phase pill                src/crib/Hud.js PhasePill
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

        // ---- the left column (landscape) --------------------------------------------------------------------------------
        public const float LeftW = 236, RightW = 206;
        public const string GLASS = "rgba(91,58,41,0.75)";
        static readonly TextStyle SubText = new TextStyle { Font = Heavy, Size = 11, Color = "#ffffff", LetterSpacing = 0.6f, Shadows = new[] { new Shadow(CRIB_INK, 0, 1, 1.5f) } };
        public static readonly TextStyle ChipText = new TextStyle { Font = Display, Size = 11.5f, LetterSpacing = 0.5f, Color = "#ffffff" };
        // (2026-12-12: the line sits on the wooden plaque now, so it's dark: gold for the PERFECT run, brown after)
        static readonly TextStyle PerfectText = new TextStyle { Font = Display, Size = 10.5f, LetterSpacing = 0.6f, Color = "#9a4a00" };
        static readonly TextStyle LostText = new TextStyle { Font = Display, Size = 10.5f, LetterSpacing = 0.6f, Color = INK };
        static readonly TextStyle PhaseText = new TextStyle { Font = Black, Size = 11, LetterSpacing = 0.6f, Color = "#ffffff" };
        public static readonly TextStyle BarLabel = new TextStyle { Font = Display, Size = 13.5f, Color = "#ffffff", Shadows = new[] { new Shadow(CRIB_INK, 0, 1.2f, 1.5f) } };

        // where the left column's pieces are (dp from the screen's top-left): the header row 8 down, 62.891 tall (the
        // title 40.891 + its chips 24 - 2), the plaque 6 + 2 below it, the phase pill 6 below the plaque. On the plaque
        // (2026-12-12, the user: "instead of showing the 3 creatures next to the timer, present the hearts"): the row of
        // the three hearts and the stars still on offer, the line, the clock's bar with its star markers.
        public const float HeaderY = 8, TitleH = 40.891f, ChipsY = HeaderY + TitleH - 2;
        public const float CribX = 10, CribY = HeaderY + (TitleH - 2 + 24 - 52) / 2;   // centred in the header row
        public const float GlassX = 10, GlassY = HeaderY + TitleH - 2 + 24 + 6 + 2, GlassW = LeftW - 10;
        public const float RowY = GlassY + 3 + 7, RowH = 30;
        /// <summary>The hearts (28 dp, 4 apart), a divider, the stars on offer (22 dp, 3 apart), centred on the plaque.</summary>
        public const float HeartS = 28, HeartGap = 4, StarS = 22, StarGap = 3, Divider = 26;
        public const float RowW = 3 * HeartS + 2 * HeartGap + Divider + 3 * StarS + 2 * StarGap;
        public static float RowX => Card.Snap(GlassX + (GlassW - RowW) / 2);
        public static float HeartX(int i) => RowX + i * (HeartS + HeartGap);
        public static float StarX(int i) => RowX + 3 * HeartS + 2 * HeartGap + Divider + i * (StarS + StarGap);
        public static float StarY => RowY + (RowH - StarS) / 2;
        public static float HeartY => RowY + (RowH - HeartS) / 2;
        public static float PerfectY => RowY + RowH + 5;
        /// <summary>The plaque's line about the stars: one centred line, or wrapped (left-aligned) when it's too long.
        /// `mistake`: a mistake was made (1 ★); else, the PERFECT run gone, the clock decides.</summary>
        public static List<string> PerfectLines(bool perfect, bool mistake = false)
        {
            var t = perfect ? PerfectText : LostText;
            var line = perfect ? "NO MISTAKES + NO ✕ = PERFECT" : mistake ? "A MISTAKE: THIS ONE PAYS 1 ★" : "BEAT THE CLOCK TO KEEP YOUR ★";
            return UiSvg.BoxWidth(line, t) <= GlassW - 28 ? new List<string> { line } : CardArt.Wrap(line, t, GlassW - 28);
        }
        public static float BarY(bool perfect, bool mistake = false) => PerfectY + UiSvg.LineBox(PerfectText) * PerfectLines(perfect, mistake).Count + 22;
        public const float BarW = 196, BarH = 34;
        public static float BarX => GlassX + GlassW / 2 - BarW / 2;
        public static float GlassH(bool perfect, bool mistake = false) => BarY(perfect, mistake) + BarH + 7 + 3 - GlassY;
        public static float PhaseY(bool perfect, bool mistake = false) => GlassY + GlassH(perfect, mistake) + 6;

        public sealed class Left
        {
            public string Room, Phase, Sub;           // the room's name, the time of day (null: no pill), "LEVEL 12 · 5×5"
            public int Tier;
            public bool Head;                         // HEAD START's chip
            public bool Perfect;                      // NO MISTAKES + NO ✕ (or the clock decides)
            public bool Mistake;                      // a mistake was made (1 ★)
            public string Key => $"{Room}|{Phase}|{Sub}|{Tier}|{Head}|{Perfect}|{Mistake}";
        }

        /// <summary>The left column's still parts (the room title, the chips, the plaque, the empty hearts' and stars'
        /// places, its line of text, the time of day), 236 x h.</summary>
        public static string LeftColumn(Left d, float h) => LeftColumn(d, h, out _);

        /// <summary>`w`: its width, 236 unless the chips run on past the column (they do, over the board, with HEAD START).</summary>
        public static string LeftColumn(Left d, float h, out float w)
        {
            w = Math.Max(LeftW, ChipsEnd(d) + 2);
            var s = new UiSvg(w, h);
            RoomTitle(s, d.Room, 66, HeaderY);
            // the chips row: the level, the tier, HEAD START (alignItems centre, 5 apart, 24 tall)
            float x = 66;
            s.Text(d.Sub, x, ChipsY + (24 - UiSvg.LineBox(SubText)) / 2, SubText);
            x += UiSvg.BoxWidth(d.Sub, SubText) + 5;
            x += Chip(s, x, ChipsY, TIER_NAMES[d.Tier], TIER_COLORS[d.Tier]) + 5;
            if (d.Head) Chip(s, x, ChipsY, "HEAD START", "#ffb02e");
            // the plaque, and on it the row's empty places: three hearts, the divider, three stars
            Plaque(s, GlassX, GlassY, GlassW, GlassH(d.Perfect, d.Mistake), 20);
            for (int i = 0; i < 3; i++)
            {
                s.Drawing(HeartPath("rgba(91,52,24,0.28)", "rgba(255,255,255,0.7)"), HeartX(i), HeartY, HeartS, HeartS, "0 0 24 24");
                s.Drawing(StarPath("rgba(91,52,24,0.22)", "rgba(255,255,255,0.6)"), StarX(i), StarY, StarS, StarS, "0 0 24 24");
            }
            float dx = RowX + 3 * HeartS + 2 * HeartGap + Divider / 2 - 1;
            s.Box(dx, RowY + 3, 2, RowH - 6, new BoxStyle { Background = "rgba(91,52,24,0.25)", Radius = 1 });
            var pt = d.Perfect ? PerfectText : LostText;
            var lines = PerfectLines(d.Perfect, d.Mistake);
            if (lines.Count == 1) s.Text(lines[0], Card.Snap(GlassX + GlassW / 2 - UiSvg.BoxWidth(lines[0], pt) / 2), PerfectY, pt);
            else for (int i = 0; i < lines.Count; i++) s.Text(lines[i], GlassX + 14, PerfectY + i * UiSvg.LineBox(pt), pt);
            if (d.Phase != null) PhasePill(s, 10, PhaseY(d.Perfect, d.Mistake), d.Phase);
            return s.Markup;
        }

        // ---- the HUD's plaques (2026-12-12, the user: the timer bar "looks out of context when looking at it with the game
        // itself (also the background of the layer that it is in)"): the hub's wooden plaques (Hub.js's panels,
        // Resources/Squishdoku/panel-*.xml) in place of the brown glass: a dark lip under a warm rim, the planked face, a
        // shine along its top and a shade along its bottom. One pass: no layers, no filters (OPTIMIZATION.md); the face's
        // planks are cut to it with a clip-path ----------------------------------------------------------------------------
        public const string WOOD_EDGE = "rgb(107,68,38)";
        public static void Plaque(UiSvg s, float x, float y, float w, float h, float r)
        {
            s.Box(x, y + 3, w, h, new BoxStyle { Background = WOOD_EDGE, Radius = r });
            s.Box(x, y, w, h, new BoxStyle { Gradient = new[] { "rgb(248,220,174)", "rgb(217,160,102)", "rgb(168,110,58)" }, Radius = r, BorderWidth = 1.5f, BorderColor = WOOD_EDGE });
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

        // Hearts.js's heart and MapArt's star, as drawings in a 24 x 24 box
        public static string HeartPath(string fill, string stroke) => $"<path d=\"{HEART_D}\" fill=\"{fill}\" stroke=\"{stroke}\" stroke-width=\"2\" stroke-linejoin=\"round\"/>";
        public const string STAR_D = "M12 2.2 L14.9 8.6 L21.8 9.3 L16.6 14 L18.1 20.9 L12 17.4 L5.9 20.9 L7.4 14 L2.2 9.3 L9.1 8.6 Z";
        public static string StarPath(string fill, string stroke) => $"<path d=\"{STAR_D}\" fill=\"{fill}\" stroke=\"{stroke}\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/>";
        /// <summary>A star still on offer (gold, brown edge, a shine), `size` dp square.</summary>
        public static string Star(float size) =>
            new UiSvg(size, size).Drawing(StarPath("#ffd23a", "#b86200") + "<path d=\"M8.6 9.6 L10.4 6.2\" stroke=\"#fff6c2\" stroke-width=\"1.6\" stroke-linecap=\"round\" fill=\"none\"/>", 0, 0, size, size, "0 0 24 24").Markup;

        static float ChipsEnd(Left d)
        {
            float x = 66 + UiSvg.BoxWidth(d.Sub, SubText) + 5 + UiSvg.BoxWidth(TIER_NAMES[d.Tier], ChipText) + 22;
            if (d.Head) x += 5 + UiSvg.BoxWidth("HEAD START", ChipText) + 22;
            return x;
        }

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

        /// <summary>crib/Hud.js PhasePill: "● EVENING" on the brown glass.</summary>
        public static void PhasePill(UiSvg s, float x, float y, string phase)
        {
            var (label, sun, _) = Rooms.Phase(phase);
            float tw = UiSvg.BoxWidth(label, PhaseText), lh = UiSvg.LineBox(PhaseText);
            float w = 2 + 11 + 9 + 6 + tw + 11 + 2, h = 2 + 4 + lh + 4 + 2;
            s.Box(x, y, w, h, new BoxStyle { Background = GLASS, Radius = 999, BorderWidth = 2, BorderColor = "rgba(255,255,255,0.9)" });
            s.Box(x + 13, y + (h - 9) / 2, 9, 9, new BoxStyle { Background = sun, Radius = 5 });
            s.Text(label, x + 13 + 9 + 6, y + 6, PhaseText);
        }

        /// <summary>ui.js Head: a creature's still in a sticker circle, as its own piece (size x size).</summary>
        public static string Head(float size, string picture, string ring, string bg, bool dim = false)
        {
            var s = new UiSvg(size, size);
            CardArt.Head(s, 0, 0, size, picture, ring, bg, dim);
            return s.Markup;
        }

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

        /// <summary>The clock's bar (2026-12-12, the user: "update the style and texture of the progress bar, it looks out
        /// of context"): a strip of the board's own plush, a cushion's dark ring, white piping and a dark wooden groove,
        /// the fill a cushion's body (the emerald patch, going to the gold one, then the ruby one as time runs down: the
        /// cushions' PATCHES) with their white stitching along it and a soft shine on top, and the last seconds' red wash
        /// (`warn` its opacity). `w` (196) x 34, as before (Sort's level and Hop's Blitz draw theirs with it too).</summary>
        public static string Bar(double frac, double warn, float w = BarW)
        {
            var s = new UiSvg(w, BarH);
            const float gy = 9, gh = 16;
            float gx = 4.5f, gw = w - 9;
            s.Box(0, 6.5f, w, 24, new BoxStyle { Background = "rgba(60,30,10,0.35)", Radius = 999 });   // its drop
            s.Box(0, 4, w, 26, new BoxStyle { Background = RING, Radius = 999 });                         // the ring
            s.Box(2.25f, 6.25f, w - 4.5f, 21.5f, new BoxStyle { Background = "#ffffff", Radius = 999 });  // the piping
            s.Box(gx - 0.75f, gy - 0.75f, gw + 1.5f, gh + 1.5f, new BoxStyle { Background = RING, Radius = 999 });
            s.Box(gx, gy, gw, gh, new BoxStyle { Gradient = new[] { "rgb(84,50,26)", "rgb(122,78,44)" }, Radius = 999 });   // the groove
            var clip = s.NewId("bc");
            s.Def($"<clipPath id=\"{clip}\"><path d=\"{UiSvg.RRect(gx, gy, gw, gh, new[] { 996f, 996, 996, 996 })}\"/></clipPath>");
            s.Open($"clip-path=\"url(#{clip})\"");
            double f = Math.Max(0, Math.Min(1, frac));
            double gold = Clamp01((0.45 - frac) / 0.25), ruby = Clamp01((0.2 - frac) / 0.14);
            if (f > 0)
            {
                s.Open($"transform=\"translate({F(-gw * (1 - f))} 0)\"");
                s.Box(gx, gy, gw, gh, new BoxStyle { Gradient = new[] { PATCHES[4][2], PATCHES[4][1], PATCHES[4][0] }, Radius = 999 });
                if (gold > 0) s.Box(gx, gy, gw, gh, new BoxStyle { Gradient = new[] { PATCHES[2][2], PATCHES[2][1], PATCHES[2][0] }, Radius = 999, Opacity = (float)gold });
                if (ruby > 0) s.Box(gx, gy, gw, gh, new BoxStyle { Gradient = new[] { PATCHES[8][2], PATCHES[8][1], PATCHES[8][0] }, Radius = 999, Opacity = (float)ruby });
                // the stitching, a cushion's (1.2 dp dashes), and the shine
                if (gw * f > 16) s.Raw($"<path d=\"M{F(gx + 7)} {F(gy + gh * 0.66f)} H{F(gx + gw - 7)}\" stroke=\"rgba(255,255,255,0.75)\" stroke-width=\"1.2\" stroke-dasharray=\"3 2.4\" stroke-linecap=\"round\" fill=\"none\"/>");
                s.Box(gx + 6, gy + 2, gw - 12, 4.5f, new BoxStyle { Background = "rgba(255,255,255,0.5)", Radius = 9 });
                s.Close();
            }
            if (warn > 0) s.Box(gx, gy, gw, gh, new BoxStyle { Background = "rgba(255,40,80,0.4)", Opacity = (float)warn });
            s.Box(gx, gy, gw, 2.5f, new BoxStyle { Background = "rgba(40,20,6,0.25)" });   // the groove's shade under its lip
            s.Close();
            return s.Markup;
        }

        static readonly TextStyle BarWarnLabel = new TextStyle { Font = Display, Size = 13.5f, Color = "#fff2a8", Shadows = new[] { new Shadow("#8a0024", 0, 1.2f, 1.5f) } };

        /// <summary>The bar's label, centred on it (white with a dark edge, on the fill or the groove alike; pale gold in the
        /// last seconds).</summary>
        public static string BarText(string label, bool warn, float w = BarW)
        {
            var t = warn ? BarWarnLabel : BarLabel;
            float lw = UiSvg.BoxWidth(label, t), lh = UiSvg.LineBox(t);
            return new UiSvg(w, BarH).Text(label, Card.Snap(w / 2 - lw / 2), Card.Snap(4 + (26 - lh) / 2), t).Markup;
        }

        /// <summary>A star on a pin riding on the bar where `stars` ★ stop being on offer (2026-12-12: in place of the
        /// score creatures' heads), 24 x 34: the star 24 dp, its count in it, the pin under it.</summary>
        public static string StarMarker(int stars)
        {
            var s = new UiSvg(24, 34);
            s.Box(10.5f, 18, 3, 16, new BoxStyle { Background = "#ffffff", Radius = 2, BorderWidth = 0.8f, BorderColor = RING });
            s.Drawing(StarPath("#ffd23a", "#9a4a00"), 0, 0, 24, 24, "0 0 24 24");
            var t = new TextStyle { Font = Display, Size = 10, Color = "#7a3a00" };
            string n = stars.ToString(CultureInfo.InvariantCulture);
            s.Text(n, Card.Snap(12 - UiSvg.BoxWidth(n, t) / 2), Card.Snap(13 - UiSvg.LineBox(t) / 2), t);
            return s.Markup;
        }

        /// <summary>A heart still had, on the plaque (`size` dp): Hearts.js's heart, its edge dark, with a shine.</summary>
        public static string PlaqueHeart(float size) =>
            new UiSvg(size, size).Drawing(HeartPath("#ff4d7d", "#a3123f") + "<path d=\"M6.5 7 C7 5.6 8.2 5 9.2 5.2\" stroke=\"#ffd6e4\" stroke-width=\"1.8\" stroke-linecap=\"round\" fill=\"none\"/>", 0, 0, size, size, "0 0 24 24").Markup;

        /// <summary>The PERFECT run's glow behind the stars on offer (w x h, a horizontal fade).</summary>
        public static string Glow(float w, float h) =>
            new UiSvg(w, h).Box(0, 0, w, h, new BoxStyle { Gradient = new[] { "rgba(255,226,92,0)", "rgba(255,226,92,0.9)", "rgba(255,226,92,0)" }, GradientAngle = 90, Radius = 999 }).Markup;

        // ---- Hearts.js -------------------------------------------------------------------------------------------------
        const string HEART_D = "M12 21 C5 15.5 2 12 2 7.8 C2 4.6 4.4 2.5 7.2 2.5 C9.2 2.5 11 3.6 12 5.4 C13 3.6 14.8 2.5 16.8 2.5 C19.6 2.5 22 4.6 22 7.8 C22 12 19 15.5 12 21 Z";

        // ---- the right column: the buddy on its plaque, the two touches under it (2026-12-12, the user: "remove these
        // buttons i liked the idea there was in the instructions": no PLACE / MARK tools; a tap places, a hold marks ✕, and
        // the plaque closes up where the tools were) ------------------------------------------------------------------------
        public static readonly TextStyle HintText = new TextStyle { Font = Heavy, Size = 12, LineHeight = 15, Color = INK };
        public const float BuddySize = 104;
        public static readonly string[] HINT = { "Tap to place", "Hold to mark ✕" };

        /// <summary>Where the right column's pieces are on a screen w x h: the plaque, the buddy, the hint.</summary>
        public struct RightLayout { public float GX, GY, GW, GH, BuddyX, BuddyY, HintX, HintY, HintW; }

        public static RightLayout Right(float w, float h)
        {
            float hintW = 0;
            foreach (var l in HINT) hintW = Math.Max(hintW, UiSvg.BoxWidth(l, HintText));
            float inner = Math.Max(BuddySize, hintW);
            var r = new RightLayout { GW = 3.5f + 12 + inner + 12 + 3.5f, GH = 3.5f + 6 + BuddySize + 4 + HINT.Length * 15 + 9 + 3.5f, HintW = hintW };
            r.GX = Card.Snap(w - RightW + (RightW - r.GW) / 2);
            r.GY = h - 13 - r.GH;
            r.BuddyX = Card.Snap(r.GX + 15.5f + (inner - BuddySize) / 2);
            r.BuddyY = r.GY + 3.5f + 6;
            r.HintX = Card.Snap(r.GX + 15.5f + (inner - hintW) / 2);
            r.HintY = r.BuddyY + BuddySize + 4;
            return r;
        }

        /// <summary>The right column's still parts: the plaque, the hint (w x h, the screen).</summary>
        public static string RightColumn(RightLayout r, float w, float h)
        {
            var s = new UiSvg(w, h);
            Plaque(s, r.GX, r.GY, r.GW, r.GH, 22);   // (the buddy's floor shadow is SdBuddy's)
            for (int i = 0; i < HINT.Length; i++) s.Text(HINT[i], r.HintX, r.HintY + i * 15, HintText, r.HintW, 0.5f);
            return s.Markup;
        }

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
