// Squish Stack's drawings as SVG for UiPiece, copied from the app's components (src/stack/Pieces.js, the styles in
// src/stack/Game.js): the cushions, the star badge, the goal card, and the counter at the top in the middle (develop:
// MOVES n / par and the tier; Blitz: CLEARED, BEST and its rule). Positions are what Chrome lays out, checked by
// tools/unity/stack-test. Units are dp.
using System;
using System.Collections.Generic;
using System.Globalization;
using SquishSquad.Ui;

namespace SquishSquad.Games.Stack
{
    /// <summary>A squishy: its cut-out (Resources/Stack/art/&lt;file&gt;) and its height / width.</summary>
    public sealed class Squishy
    {
        public string Key, Picture;
        public float Ar;
        public float BodyH(float w) => w * Ar;   // a bundled cut-out is just the body (box 0, 0, 1, 1)
    }

    public static class StackArt
    {
        public const float OVER = 0.24f;
        public const string INK = "#5b3418";   // squishdoku/theme.js

        // ---- the tree stumps the squishies stack on (the user, 2026-12-12: "instead of the 3 platforms in different colors
        // make it a tree stump": the coloured cushions became cut stumps in the forest). Each stump keeps the cushion's
        // place: its box starts where the cushion's did (w wide; the cushion was h + a 5 dp lip tall), the squishies'
        // feet stand 0.4 h down it, on the cut face; the bark runs on below to its roots, BaseY. One wood each, so the
        // GOAL card's little stumps still tell them apart (what the cushions' colours did).
        public static readonly (string barkDark, string barkMid, string barkLight, string faceLight, string faceMid, string faceEdge, string ring)[] WOODS =
        {
            ("#3f2410", "#6e4421", "#94603a", "#fbe4b8", "#f1c98d", "#d8a15e", "#b07436"),   // oak
            ("#47200f", "#7c3b1c", "#a2552c", "#fde2c8", "#f4bf96", "#db9563", "#b8653a"),   // cedar
            ("#3d3026", "#6f5c4a", "#98826c", "#f7e9cc", "#e9d2a4", "#cdb07a", "#a88a52"),   // ash
            ("#2e1a0b", "#553218", "#74492a", "#f3d7a6", "#e3b77a", "#c48c4e", "#9c6a34"),   // walnut
        };

        const string STAR_D = "M12 2.2 L14.9 8.6 L21.8 9.3 L16.6 14 L18.1 20.9 L12 17.4 L5.9 20.9 L7.4 14 L2.2 9.3 L9.1 8.6 Z";
        static string F(double v) => UiSvg.F(v);

        /// <summary>A stump's box height (its roots and the shadow on the ground under the cushion's old box).</summary>
        public static float StumpH(float h) => h + 18;
        /// <summary>The room its side roots and shadow take past the box's sides (the piece's margin).</summary>
        public const float StumpMargin = 12;
        /// <summary>Where its roots meet the ground, from its box's top.</summary>
        public static float StumpBase(float h) => h + 12;
        /// <summary>Where the squishies' feet stand, from its box's top (the cushion's 0.4 h).</summary>
        public static float StumpFeet(float h) => h * 0.4f;
        /// <summary>The middle of the bark's front, from its box's top (the star badge goes there).</summary>
        public static float BarkMid(float w, float h) { var f = Face(w, h); return (f.cy + f.ry + StumpBase(h)) / 2; }
        // the cut face: an ellipse round the feet, seen from a little above
        static (float cx, float cy, float rx, float ry) Face(float w, float h)
        {
            float rx = w / 2 - 3;
            return (w / 2, h * 0.42f, rx, Math.Min(h * 0.36f, rx * 0.32f));
        }

        /// <summary>A tree stump (w x StumpH(h)): a shadow on the ground, two roots out at the sides and one in front,
        /// the bark (darker at the edges, grooves down it), and the cut face: a bark rim round light wood with its growth
        /// rings, the pith a little off the middle, a crack, a tuft of moss. One pass: no filters, layers or masks.</summary>
        public static string Stump(float w, float h, int i)
        {
            var c = WOODS[i % WOODS.Length];
            float H = StumpH(h), yb = StumpBase(h);
            var (cx, cy, rx, ry) = Face(w, h);
            float flare = Math.Max(3, w * 0.05f), bx = rx + flare, by = Math.Max(4, ry * 0.55f);   // the base: wider, flatter
            var s = new UiSvg(w, H);
            string bark = s.NewId("stumpBark" + i), wood = s.NewId("stumpWood" + i);
            // (the bark's light across the trunk, the same for the roots in front of it: in the stump's own units)
            s.Def($"<linearGradient id=\"{bark}\" gradientUnits=\"userSpaceOnUse\" x1=\"{F(cx - bx)}\" y1=\"0\" x2=\"{F(cx + bx)}\" y2=\"0\"><stop offset=\"0\" stop-color=\"{c.barkDark}\"/><stop offset=\"0.2\" stop-color=\"{c.barkMid}\"/>" +
                  $"<stop offset=\"0.42\" stop-color=\"{c.barkLight}\"/><stop offset=\"0.72\" stop-color=\"{c.barkMid}\"/><stop offset=\"1\" stop-color=\"{c.barkDark}\"/></linearGradient>");
            s.Def($"<radialGradient id=\"{wood}\" cx=\"46%\" cy=\"44%\" r=\"60%\"><stop offset=\"0\" stop-color=\"{c.faceLight}\"/><stop offset=\"0.65\" stop-color=\"{c.faceMid}\"/><stop offset=\"1\" stop-color=\"{c.faceEdge}\"/></radialGradient>");
            // the shadow on the ground
            s.Raw($"<ellipse cx=\"{F(cx)}\" cy=\"{F(yb - 1)}\" rx=\"{F(Math.Min(bx + 6, w / 2 + 8))}\" ry=\"{F(Math.Max(3.5f, by * 0.8f))}\" fill=\"rgba(28,44,8,0.32)\"/>");
            // the side roots, behind the trunk: thick where they leave it, curling out onto the ground to a rounded tip
            float rh = Math.Max(4, h * 0.17f), yBase = yb - by;
            foreach (var side in new[] { -1, 1 })
            {
                float tip = cx + side * Math.Min(bx + rh * 1.7f, w / 2 + 8);
                s.Raw($"<path d=\"M{F(cx + side * (bx - rh * 0.4f))} {F(yBase - rh * 1.5f)} C{F(cx + side * (bx + rh * 0.4f))} {F(yBase - rh * 0.7f)} {F(cx + side * (bx + rh * 0.9f))} {F(yb - rh * 0.8f)} {F(tip)} {F(yb - rh * 0.25f)} " +
                      $"C{F(tip + side * rh * 0.45f)} {F(yb + 0.2f)} {F(tip - side * rh * 0.1f)} {F(yb + 1.3f)} {F(tip - side * rh * 0.7f)} {F(yb + 1.3f)} C{F(cx + side * (bx + rh * 0.3f))} {F(yb + 1.4f)} {F(cx + side * (bx - rh * 0.3f))} {F(yb + 0.9f)} {F(cx + side * (bx - rh * 1.4f))} {F(yb)} Z\" " +
                      $"fill=\"{c.barkMid}\" stroke=\"{c.barkDark}\" stroke-width=\"1.2\" stroke-linejoin=\"round\"/>");
            }
            // the trunk: down from the face's sides, flaring to the base, its front edge the base's near half
            const float K = 0.5523f;
            string trunk = $"M{F(cx - rx)} {F(cy)} C{F(cx - rx)} {F(cy + (yBase - cy) * 0.6f)} {F(cx - bx)} {F(yBase - (yBase - cy) * 0.25f)} {F(cx - bx)} {F(yBase)} " +
                           $"C{F(cx - bx)} {F(yBase + by * K)} {F(cx - bx * K)} {F(yb)} {F(cx)} {F(yb)} C{F(cx + bx * K)} {F(yb)} {F(cx + bx)} {F(yBase + by * K)} {F(cx + bx)} {F(yBase)} " +
                           $"C{F(cx + bx)} {F(yBase - (yBase - cy) * 0.25f)} {F(cx + rx)} {F(cy + (yBase - cy) * 0.6f)} {F(cx + rx)} {F(cy)} Z";
            s.Raw($"<path d=\"{trunk}\" fill=\"url(#{bark})\" stroke=\"{c.barkDark}\" stroke-width=\"1.4\" stroke-linejoin=\"round\"/>");
            // the bark's grooves: down the trunk's front, following its roundness, a little wavy
            int grooves = Math.Max(5, (int)(w / 13));
            for (int g = 0; g < grooves; g++)
            {
                double th = -1.25 + 2.5 * (g + 0.5) / grooves + ((g * 7 + i * 3) % 5 - 2) * 0.035;
                float sx = (float)Math.Sin(th), cs = (float)Math.Cos(th);
                float gx0 = cx + rx * sx, gy0 = cy + ry * cs + 2.5f;
                float gx1 = cx + bx * sx * 0.98f, gy1 = yBase + by * cs - 2.5f;
                if (gy1 - gy0 < 4) continue;
                float wob = ((g + i) % 2 == 0 ? 1 : -1) * Math.Min(1.8f, w / 70);
                s.Raw($"<path d=\"M{F(gx0)} {F(gy0)} C{F(gx0 + wob)} {F(gy0 + (gy1 - gy0) * 0.35f)} {F(gx1 - wob)} {F(gy0 + (gy1 - gy0) * 0.65f)} {F(gx1)} {F(gy1)}\" " +
                      $"fill=\"none\" stroke=\"{c.barkDark}\" stroke-opacity=\"0.6\" stroke-width=\"{F(Math.Max(1.1f, w / 95))}\" stroke-linecap=\"round\"/>");
                if (sx < -0.15f && sx > -0.85f)
                    s.Raw($"<path d=\"M{F(gx0 + 2)} {F(gy0 + 2)} C{F(gx0 + 2 + wob)} {F(gy0 + (gy1 - gy0) * 0.35f)} {F(gx1 + 2 - wob)} {F(gy0 + (gy1 - gy0) * 0.6f)} {F(gx1 + 2)} {F(gy1 - 3)}\" " +
                          "fill=\"none\" stroke=\"rgba(255,226,180,0.22)\" stroke-width=\"1\" stroke-linecap=\"round\"/>");
            }
            // the root in front: it grows out of the trunk (the same bark, no seam: outlined at its sides only), a little off
            // the middle, and spreads onto the ground
            float fx = cx + (i % 2 == 0 ? -1 : 1) * bx * 0.4f, fw = Math.Max(4.5f, w * 0.06f), yt = yb - by * 0.9f - fw * 1.8f;
            bool left = i % 2 == 0;
            float lx = fx - fw * (left ? 2.4f : 1.2f), rxr = fx + fw * (left ? 1.2f : 2.4f), ym = yt + (yb - yt) * 0.5f;
            string lSide = $"M{F(fx - fw * 0.4f)} {F(yt)} C{F(fx - fw * 0.45f)} {F(ym)} {F(lx + fw * 0.6f)} {F(yb - 0.4f)} {F(lx)} {F(yb + 1.2f)}";
            string rSide = $"M{F(fx + fw * 0.4f)} {F(yt)} C{F(fx + fw * 0.45f)} {F(ym)} {F(rxr - fw * 0.6f)} {F(yb - 0.4f)} {F(rxr)} {F(yb + 1.2f)}";
            s.Raw($"<path d=\"{lSide} Q{F(fx)} {F(yb + 2.6f)} {F(rxr)} {F(yb + 1.2f)} C{F(rxr - fw * 0.6f)} {F(yb - 0.4f)} {F(fx + fw * 0.45f)} {F(ym)} {F(fx + fw * 0.4f)} {F(yt)} Z\" fill=\"url(#{bark})\"/>");
            s.Raw($"<path d=\"{lSide} Q{F(fx)} {F(yb + 2.6f)} {F(rxr)} {F(yb + 1.2f)}\" fill=\"none\" stroke=\"{c.barkDark}\" stroke-width=\"1.2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
            s.Raw($"<path d=\"{rSide}\" fill=\"none\" stroke=\"{c.barkDark}\" stroke-width=\"1.2\" stroke-linecap=\"round\"/>");
            // the cut face: the bark's rim, then the wood inside it
            s.Raw($"<ellipse cx=\"{F(cx)}\" cy=\"{F(cy)}\" rx=\"{F(rx)}\" ry=\"{F(ry)}\" fill=\"{c.barkMid}\" stroke=\"{c.barkDark}\" stroke-width=\"1.4\"/>");
            float rim = Math.Max(2.5f, Math.Min(5, w / 28)), irx = rx - rim, iry = ry - rim * 0.62f;
            float icy = cy + rim * 0.18f;
            s.Raw($"<ellipse cx=\"{F(cx)}\" cy=\"{F(icy)}\" rx=\"{F(irx)}\" ry=\"{F(iry)}\" fill=\"url(#{wood})\"/>");
            // the growth rings round the pith (a little off the middle), closer together towards the bark
            float px = cx + (i % 2 == 0 ? 0.09f : -0.07f) * irx, py = icy + 0.12f * iry;
            int rings = irx > 40 ? 5 : irx > 25 ? 4 : 3;
            for (int k = rings; k >= 1; k--)
            {
                float f = (float)Math.Pow((double)k / (rings + 0.6), 0.85);
                float rcx = px + (cx - px) * f, rcy = py + (icy - py) * f;
                s.Raw($"<ellipse cx=\"{F(rcx)}\" cy=\"{F(rcy)}\" rx=\"{F(irx * f)}\" ry=\"{F(iry * f)}\" fill=\"none\" stroke=\"{c.ring}\" stroke-opacity=\"0.75\" stroke-width=\"{F(k == rings ? 1.4f : 1.1f)}\"/>");
            }
            s.Raw($"<ellipse cx=\"{F(px)}\" cy=\"{F(py)}\" rx=\"{F(Math.Max(1.2f, irx * 0.04f))}\" ry=\"{F(Math.Max(0.9f, iry * 0.07f))}\" fill=\"{c.ring}\"/>");
            // a crack from the pith out towards the front
            float ca = i % 2 == 0 ? 0.55f : 2.35f;
            float kx = px + (float)Math.Cos(ca) * irx * 0.78f, ky = py + (float)Math.Sin(ca) * iry * 0.78f;
            s.Raw($"<path d=\"M{F(px + (kx - px) * 0.18f)} {F(py + (ky - py) * 0.18f)} L{F(px + (kx - px) * 0.55f + 1.5f)} {F(py + (ky - py) * 0.55f - 0.6f)} L{F(kx)} {F(ky)}\" " +
                  $"fill=\"none\" stroke=\"{c.barkDark}\" stroke-opacity=\"0.55\" stroke-width=\"1.2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
            // light on the rim's far edge
            s.Raw($"<path d=\"M{F(cx - rx * 0.8f)} {F(cy - ry * 0.6f)} C{F(cx - rx * 0.45f)} {F(cy - ry * 1.02f)} {F(cx + rx * 0.45f)} {F(cy - ry * 1.02f)} {F(cx + rx * 0.8f)} {F(cy - ry * 0.6f)}\" " +
                  "fill=\"none\" stroke=\"rgba(255,236,200,0.35)\" stroke-width=\"1.2\" stroke-linecap=\"round\"/>");
            // a tuft of moss on the rim's front, to one side
            float mx = cx + (i % 2 == 0 ? 1 : -1) * rx * 0.62f, my = cy + ry * 0.72f, mr = Math.Max(2.4f, w / 38);
            s.Raw($"<circle cx=\"{F(mx - mr * 1.1f)}\" cy=\"{F(my + mr * 0.2f)}\" r=\"{F(mr * 0.85f)}\" fill=\"#5f9a2e\"/>");
            s.Raw($"<circle cx=\"{F(mx + mr * 0.9f)}\" cy=\"{F(my + mr * 0.25f)}\" r=\"{F(mr * 0.8f)}\" fill=\"#5f9a2e\"/>");
            s.Raw($"<circle cx=\"{F(mx)}\" cy=\"{F(my - mr * 0.15f)}\" r=\"{F(mr)}\" fill=\"#7cbf45\"/>");
            s.Raw($"<circle cx=\"{F(mx - mr * 0.3f)}\" cy=\"{F(my - mr * 0.45f)}\" r=\"{F(mr * 0.35f)}\" fill=\"#a8dc6a\"/>");
            return s.Markup;
        }

        /// <summary>A little stump for the GOAL card, in the 22 x 7 box its cushion had (bottom at y + 7).</summary>
        public static void MiniStump(UiSvg s, float x, float y, int i)
        {
            var c = WOODS[i % WOODS.Length];
            s.Raw($"<path d=\"M{F(x + 1)} {F(y + 2.2f)} L{F(x + 1)} {F(y + 5.6f)} Q{F(x + 11)} {F(y + 8.4f)} {F(x + 21)} {F(y + 5.6f)} L{F(x + 21)} {F(y + 2.2f)} Z\" fill=\"{c.barkMid}\" stroke=\"{c.barkDark}\" stroke-width=\"1\" stroke-linejoin=\"round\"/>");
            s.Raw($"<ellipse cx=\"{F(x + 11)}\" cy=\"{F(y + 2.2f)}\" rx=\"10\" ry=\"2.4\" fill=\"{c.faceMid}\" stroke=\"{c.barkDark}\" stroke-width=\"1\"/>");
            s.Raw($"<ellipse cx=\"{F(x + 11)}\" cy=\"{F(y + 2.3f)}\" rx=\"4.5\" ry=\"1.1\" fill=\"none\" stroke=\"{c.ring}\" stroke-width=\"0.7\"/>");
        }

        // Pieces.js StarBadge, as markup inside a `size` box at (x, y)
        public static string StarBadgeAt(float x, float y, float size) =>
            $"<svg x=\"{F(x)}\" y=\"{F(y)}\" width=\"{F(size)}\" height=\"{F(size)}\" viewBox=\"0 0 24 24\" overflow=\"visible\">" +
            $"<path d=\"{STAR_D}\" fill=\"#b86200\" transform=\"translate(0 1.4)\" stroke-linejoin=\"round\"/>" +
            $"<path d=\"{STAR_D}\" fill=\"#ffd23a\" stroke=\"#ffffff\" stroke-width=\"1.8\" stroke-linejoin=\"round\"/></svg>";

        public static string StarBadge(float size) => new UiSvg(size, size).Raw(StarBadgeAt(0, 0, size)).Markup;

        /// <summary>The two side columns (Game.js styles.side: as wide as each other, so the stumps sit in the middle).</summary>
        public const float SideW = 200;

        // ---- the counter at the top in the middle (the user, 2026-12-12: "alter the design of the widget with the 'medium'
        // and x/x thing they look strange, put the difficulty level at the left side of the screen next to the back button
        // like in the other games"; Blitz's: "match it to the one in squishdoku"): the tier went to the left, by the back
        // orb (Title); the counter is Squishdoku's HUD plaque (SdArt.Plaque, 2026-12-12: the hub's wooden panels in place
        // of the brown glass; wood suits the forest too) with two stats round a line, each a number over its label: a
        // level's MOVES | PAR (the moves in red past par), Blitz's CLEARED | BEST (NEW BEST! once beaten), and no
        // "1 MISTAKE = GAME OVER" (the user: the rules show as a card when a run starts instead). Hard drop shadows, no
        // blur: one pass, no filters, the plaque's planks cut to it with a clip-path (drawn in place).
        const string WOOD_EDGE = "rgb(107,68,38)";
        static readonly TextStyle StatNum = new TextStyle { Font = "Fredoka_700Bold", Size = 24, Color = INK, Shadows = new[] { new Shadow("rgba(255,244,222,0.9)", 0, 1.5f, 0) } };
        static readonly TextStyle StatOver = new TextStyle { Font = "Fredoka_700Bold", Size = 24, Color = "#d0103a", Shadows = new[] { new Shadow("rgba(255,244,222,0.9)", 0, 1.5f, 0) } };
        static readonly TextStyle StatGold = new TextStyle { Font = "Fredoka_700Bold", Size = 24, Color = "#ffd23a", Shadows = new[] { new Shadow("#8a3a0e", 0, 2, 0) } };
        static readonly TextStyle StatLabel = new TextStyle { Font = "Fredoka_700Bold", Size = 10, LetterSpacing = 1, Color = "#8a5a2b" };
        static readonly TextStyle StatGoldLabel = new TextStyle { Font = "Fredoka_700Bold", Size = 10, LetterSpacing = 1, Color = "#b85400" };

        public sealed class Counter
        {
            public bool Blitz;
            public int Moves, Par;              // a level: MOVES n (red past par), PAR n
            public int Cleared, Best;           // Blitz: CLEARED n, BEST n (NEW BEST! in gold once beaten)
            public bool Beat;
        }

        /// <summary>Where the stumps' area starts under the counter (6 dp down + the old counter's 47 / 46 dp: the play
        /// area keeps its place and size).</summary>
        public static float AreaTop(bool blitz) => 6 + (blitz ? 46 : 47);

        // the two stats: their texts and styles
        static (string a, string la, TextStyle na, TextStyle lsa, string b, string lb, TextStyle nb, TextStyle lsb) Stats(Counter d) => d.Blitz
            ? (d.Cleared.ToString(CultureInfo.InvariantCulture), "CLEARED", StatNum, StatLabel,
               d.Best.ToString(CultureInfo.InvariantCulture), d.Beat ? "NEW BEST!" : "BEST", d.Beat ? StatGold : StatNum, d.Beat ? StatGoldLabel : StatLabel)
            : (d.Moves.ToString(CultureInfo.InvariantCulture), "MOVES", d.Moves > d.Par ? StatOver : StatNum, StatLabel,
               d.Par.ToString(CultureInfo.InvariantCulture), "PAR", StatNum, StatLabel);

        // the plaque's rim (1.5 dp edge + 2 dp to its face) and the room in it; the lip 3 dp under it
        const float StatPadH = 16, StatGap = 12, Inset = 3.5f, PadV = 1, Lip = 3;
        static float StatW(string n, TextStyle nt, string l, TextStyle lt) => Math.Max(48, Math.Max(UiSvg.BoxWidth(n, nt), UiSvg.BoxWidth(l, lt)));
        static float StatH => UiSvg.LineBox(StatNum) + UiSvg.LineBox(StatLabel) - 5;

        /// <summary>The counter's box (its lip included).</summary>
        public static (float w, float h) CounterSize(Counter d)
        {
            var t = Stats(d);
            float w1 = StatW(t.a, t.na, t.la, t.lsa), w2 = StatW(t.b, t.nb, t.lb, t.lsb);
            return (2 * Inset + 2 * StatPadH + w1 + StatGap + 2 + StatGap + w2, 2 * Inset + 2 * PadV + StatH + Lip);
        }

        /// <summary>Squishdoku's HUD plaque (SdArt.Plaque, its copy): a dark lip under a warm rim, the planked face, a
        /// shine along its top and a shade along its bottom.</summary>
        public static void Plaque(UiSvg s, float x, float y, float w, float h, float r)
        {
            s.Box(x, y + Lip, w, h, new BoxStyle { Background = WOOD_EDGE, Radius = r });
            s.Box(x, y, w, h, new BoxStyle { Gradient = new[] { "rgb(248,220,174)", "rgb(217,160,102)", "rgb(168,110,58)" }, Radius = r, BorderWidth = 1.5f, BorderColor = WOOD_EDGE });
            float fx = x + Inset, fy = y + Inset, fw = w - 2 * Inset, fh = h - 2 * Inset, fr = Math.Max(2, r - Inset);
            s.Box(fx, fy, fw, fh, new BoxStyle { Gradient = new[] { "rgb(242,204,152)", "rgb(222,170,112)", "rgb(196,140,82)" }, Radius = fr });
            var clip = s.NewId("pq");
            s.Def($"<clipPath id=\"{clip}\"><path d=\"{UiSvg.RRect(fx, fy, fw, fh, new[] { fr, fr, fr, fr })}\"/></clipPath>");
            s.Open($"clip-path=\"url(#{clip})\"");
            for (float px = fx + 34; px < fx + fw - 8; px += 46) s.Box(px, fy, 1.5f, fh, new BoxStyle { Background = "rgba(107,68,38,0.1)" });
            s.Box(fx, fy + fh * 0.84f, fw, fh * 0.16f, new BoxStyle { Gradient = new[] { "rgba(60,30,10,0)", "rgba(60,30,10,0.22)" } });
            s.Box(fx, fy, fw, 1.5f, new BoxStyle { Background = "rgba(255,255,255,0.55)" });
            s.Close();
        }

        /// <summary>The counter: the plaque, the two stats round a line.</summary>
        public static string CounterSvg(Counter d)
        {
            var (w, h) = CounterSize(d);
            var t = Stats(d);
            var s = new UiSvg(w, h);
            Plaque(s, 0, 0, w, h - Lip, 16);
            float w1 = StatW(t.a, t.na, t.la, t.lsa), w2 = StatW(t.b, t.nb, t.lb, t.lsb);
            float x = Inset + StatPadH, y = Inset + PadV, nh = UiSvg.LineBox(t.na) - 5;
            s.Text(t.a, x, y, t.na, w1, 0.5f);
            s.Text(t.la, x, y + nh, t.lsa, w1, 0.5f);
            x += w1 + StatGap;
            s.Box(x, y + 6, 2, StatH - 12, new BoxStyle { Background = "rgba(91,52,24,0.25)", Radius = 1 });
            x += 2 + StatGap;
            s.Text(t.b, x, y, t.nb, w2, 0.5f);
            s.Text(t.lb, x, y + nh, t.lsb, w2, 0.5f);
            return s.Markup;
        }

        // ---- the title by the back orb (the other games' top bar: Squish Hop's / Sort's RoomTitle with the tier's chip
        // under it; Blitz: "Blitz Mode" and PUZZLE n under it, as Squishdoku's Blitz has BOARD n, in a chip of the same
        // shape: plain white words got lost over the forest's clouds) ------------------------------------------------------
        /// <summary>The title's box: RoomTitle's 40.89 tall svg, the chip's row (15 tall) 2 dp up into it.</summary>
        public const float TitleH = 40.890625f, TitleBoxH = TitleH - 2 + 15;
        static readonly TextStyle TierText = new TextStyle { Font = "Fredoka_700Bold", Size = 9.5f, LetterSpacing = 0.6f, Color = "#ffffff" };
        const string PUZZLE_CHIP = "#e8681c";

        /// <summary>The title ("Level 12", or "Blitz Mode") with the tier's chip (a level) or PUZZLE n (Blitz) under it:
        /// (markup, width), TitleBoxH tall.</summary>
        public static (string svg, float w) Title(string title, int tier, int puzzle = 0)
        {
            float tw = UiSvg.BoxWidth(title, new TextStyle { Font = "Fredoka_700Bold", Size = 26, LetterSpacing = 0.5f }) + 12;
            string under = puzzle > 0 ? "PUZZLE " + puzzle.ToString(CultureInfo.InvariantCulture) : Levels.TIER_NAMES[tier];
            float uw = UiSvg.BoxWidth(under, TierText) + 2 * 6 + 2 * 2;
            float w = Math.Max(tw, uw) + 4;
            var s = new UiSvg(w, TitleBoxH);
            SquishSquad.Games.Squishdoku.SdArt.RoomTitle(s, title, 0, 0);
            s.Box(0, TitleH - 2, uw, 15, new BoxStyle { Background = puzzle > 0 ? PUZZLE_CHIP : Levels.TIER_COLORS[tier], Radius = 999, BorderWidth = 2, BorderColor = "#ffffff" });
            s.Text(under, 2 + 6, TitleH - 2 + 2, TierText);
            return (s.Markup, w);
        }

        static readonly TextStyle GoalLabel = new TextStyle { Font = "Fredoka_700Bold", Size = 11f, LetterSpacing = 1.4f, Color = "#6b4426" };

        /// <summary>The goal plaque's width (118 until 2026-12-15: its squishies bigger now, easier to make out).</summary>
        public const float GoalW = 140;
        /// <summary>Pieces.js GoalCard on its own (GoalW wide): (markup, height).</summary>
        public static (string svg, float h) Goal(Squishy[] who, int[] goal, int k, int star)
        {
            var probe = new UiSvg(GoalW, 300);
            float h = GoalCard(probe, 0, 0, GoalW, who, goal, k, star);
            var s = new UiSvg(GoalW, h);
            GoalCard(s, 0, 0, GoalW, who, goal, k, star);
            return (s.Markup, h);
        }

        // Pieces.js GoalCard: each cushion with the squishies that end up on it, small. Returns its height.
        public static float GoalCard(UiSvg s, float x, float y, float width, Squishy[] who, int[] goal, int k, int star)
        {
            int n = who.Length;
            float ROOM = width * 0.6f;   // (the tallest column's room: 56 of 118 until 2026-12-15)
            Func<float, int, float> sized = (m, r) => m * (n == 1 ? 1 : 0.5f + 0.5f * r / (n - 1));
            Func<float, float> tallest = m =>
            {
                float best = 0;
                for (int p = 0; p < k; p++)
                {
                    float t = 0;
                    for (int r = 0; r < n; r++) if (goal[r] == p) t += who[r].BodyH(sized(m, r)) * (1 - OVER);
                    best = Math.Max(best, t);
                }
                return best;
            };
            float fit = Math.Min(width * 0.24f, (width - 14) / k - 4);
            float maxW = fit * Math.Min(1, ROOM / Math.Max(1, tallest(fit)));
            // columns: bottom to top the cushion (22 x 7), then its squishies biggest first, each sinking OVER into the last
            var colW = new float[k]; var colH = new float[k];
            for (int p = 0; p < k; p++)
            {
                colW[p] = 22; colH[p] = 7;
                for (int r = n - 1; r >= 0; r--)
                    if (goal[r] == p) { float w = sized(maxW, r); colW[p] = Math.Max(colW[p], w); colH[p] += who[r].BodyH(w) * (1 - OVER); }
            }
            float rowH = 0; foreach (var c in colH) rowH = Math.Max(rowH, c);
            // (2026-12-15, the user: "i don't like the goal widget, need to change it to match our style of the game"): the
            // counter's wooden plaque (Plaque, its lip under it), GOAL in the wood's ink and the stumps in a sunken tray
            float h = 3 + 2 + 12 + 4 + rowH + 6 + 3 + Lip;
            Plaque(s, x, y, width, h - Lip, 16);
            s.Text("GOAL", x + 3, y + 3 + 3, GoalLabel, width - 6, 0.5f);
            s.Box(x + 7, y + 3 + 2 + 12 + 2, width - 14, h - Lip - (3 + 2 + 12 + 2) - 6, new BoxStyle { Gradient = new[] { "rgb(196,140,86)", "rgb(212,158,102)", "rgb(220,168,112)" }, Radius = 10, BorderWidth = 1, BorderColor = "rgba(107,68,38,0.35)" });
            // justify-content: space-around in the 102 dp between the padding
            float innerX = x + 3 + 5, innerW = width - 6 - 10, used = 0;
            foreach (var c in colW) used += c;
            float around = (innerW - used) / k;
            float bottom = y + h - Lip - 3 - 6, cxp = innerX + around / 2;
            for (int p = 0; p < k; p++)
            {
                float mid = cxp + colW[p] / 2;
                // (its stump, in the wood it has on the board: 2026-12-12)
                MiniStump(s, mid - 11, bottom - 7, p);
                float yb = bottom - 7;
                for (int r = n - 1; r >= 0; r--)
                {
                    if (goal[r] != p) continue;
                    // (its marginBottom of -bh x OVER: it sinks that far into what's under it)
                    float w = sized(maxW, r), bh = who[r].BodyH(w), top = yb + bh * OVER - bh;
                    s.Image(who[r].Picture, mid - w / 2, top, w, bh);
                    yb = top;
                }
                if (star == p) s.Raw(StarBadgeAt(mid - 6, bottom + 9 - 12, 12));
                cxp += colW[p] + around;
            }
            return h;
        }
    }
}
