// Bubble Scrub's HOW TO PLAY as pictures (the user, 2026-12-16: "for the games that need it, make pictures, less text"):
// small bathroom scenes in the game's look, its own pieces (Resources/Bath: the mud, the messy hair, the sponge, the
// shampoo, the suds, the shower, the taps, the towel; BathArt's tools and tiles), the squishies' cut-outs sitting in a
// tub drawn as the game's (the far rim, the water, the suds over the near rim), and HowToArt's finger, arrows and
// sparkles. Two pages: who needs a bath, the sponge on the mud, the shampoo on stinky hair; then the rinse, the hot tap
// when the water's cold, and all clean on the towel. Every picture drawn once as its page comes in (OPTIMIZATION.md).
// No UnityEngine here.
using System;
using System.Text;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;

namespace SquishSquad.Games.Bath
{
    public static class BathHowTo
    {
        // every picture is drawn in this box, then fitted to the card's
        const float DW = 180, DH = 118;
        // the floor's line, the tub's rim (its middle's height) and half its width
        const float FloorY = 96, Rim = 72, Hw = 56;
        const string BR = BathArt.BR;

        public static HowToStep[][] Pages() => new[]
        {
            new[]
            {
                new HowToStep("Tap who needs a bath", PickPic),
                new HowToStep("Scrub the mud with the sponge", SpongePic),
                new HowToStep("Stinky hair? Use the shampoo", ShampooPic),
            },
            new[]
            {
                new HowToStep("Rinse off the suds with water", RinsePic),
                new HowToStep("Cold water? Tap the hot tap", HotTapPic),
                new HowToStep("All clean! Their meter fills up", TowelPic),
            },
        };

        static string F(double v) => UiSvg.F(v);

        // ---- the pieces ---------------------------------------------------------------------------------------------------
        // the bathroom: the mint tiled wall (its grout), the floor under it; or the WHO NEEDS A BATH? card's cream
        static string Pic(float w, float h, Action<UiSvg> draw, bool card = false) =>
            HowToArt.Fit(w, h, DW, DH, s =>
            {
                if (card) HowToArt.Bg(s, "#fffaf0", "#f8e6c9");
                else HowToArt.Bg(s, "#c8ecdf", "#a5d9c7");
            }, s =>
            {
                if (!card) Room(s);
                draw(s);
            });

        static void Room(UiSvg s)
        {
            // (the design box is fitted in the picture: the wall and the floor run past it to the picture's edges)
            var d = new StringBuilder();
            for (float y = -30, row = 0; y < FloorY; y += 11, row++)
            {
                d.Append("M-40 ").Append(F(y)).Append("H").Append(F(DW + 40));
                for (float x = -40 + (row % 2) * 11; x < DW + 40; x += 22) d.Append("M").Append(F(x)).Append(' ').Append(F(y)).Append("v11");
            }
            s.Raw($"<path d=\"{d}\" stroke=\"#ffffff\" stroke-opacity=\"0.45\" stroke-width=\"1.2\" fill=\"none\"/>");
            var fid = s.NewId("fl");
            s.Def($"<linearGradient id=\"{fid}\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ecebe6\"/><stop offset=\"1\" stop-color=\"#cfccc4\"/></linearGradient>");
            s.Raw($"<rect x=\"-40\" y=\"{F(FloorY)}\" width=\"{F(DW + 80)}\" height=\"60\" fill=\"url(#{fid})\"/>");
            s.Raw($"<rect x=\"-40\" y=\"{F(FloorY - 3)}\" width=\"{F(DW + 80)}\" height=\"4\" fill=\"#ffffff\"/>");
        }

        /// <summary>One of the game's pictures (Resources/Bath) `w` wide, its middle at (x, y), turned `deg`.</summary>
        static void Piece(UiSvg s, string name, float x, float y, float w, float deg = 0)
        {
            var b = BathArt.Box(name);
            float h = w * (float)(b[3] / b[2]);
            if (deg != 0) s.Open($"transform=\"rotate({F(deg)} {F(x)} {F(y)})\"");
            s.Image("Bath/" + name, x - w / 2, y - h / 2, w, h);
            if (deg != 0) s.Close();
        }

        // where a squishy's cut-out meets the water (its height down from its top), and its face's middle
        static float WaterAt(string key) => key == "bao" ? 0.86f : key == "mittens" ? 0.78f : 0.74f;
        static float FaceAt(string key) => key == "bao" ? 0.62f : key == "mittens" ? 0.47f : 0.42f;

        /// <summary>The tub's far half: its far rim and the water in it.</summary>
        static void TubBack(UiSvg s, float cx, float hw = Hw)
        {
            float ry = hw * 0.13f;
            s.Raw($"<ellipse cx=\"{F(cx)}\" cy=\"{F(Rim)}\" rx=\"{F(hw)}\" ry=\"{F(ry)}\" fill=\"#f6f3ec\" stroke=\"{BR}\" stroke-width=\"2.2\"/>");
            s.Raw($"<ellipse cx=\"{F(cx)}\" cy=\"{F(Rim + 0.6f)}\" rx=\"{F(hw - 5)}\" ry=\"{F(ry - 2.4f)}\" fill=\"#a9e0f5\"/>");
        }

        /// <summary>A squishy sitting in the tub at x, `w` wide (the water to its middle), in the middle of its bath move
        /// (`pose`, HowToArt.Pose: "scrub" its face, "shampoo" its head, "rinse" splashing, "shiver"); its top at rest and
        /// its height.</summary>
        static (float top, float h) Sit(UiSvg s, string key, string pose, float cx, float w, float deg = 0)
        {
            float ar = HowToArt.ArOf(key), h = w * ar, top = Rim + 1.5f - WaterAt(key) * h;
            HowToArt.Pose(s, key + "-" + pose, cx, top + h, w, deg, false);
            return (top, h);
        }

        /// <summary>The tub's near half: the suds on the water, the bowl, its foot and its shadow on the floor.</summary>
        static void TubFront(UiSvg s, float cx, float hw = Hw)
        {
            float ry = hw * 0.13f, depth = hw * 0.5f;
            s.Raw($"<ellipse cx=\"{F(cx)}\" cy=\"{F(Rim + depth + 6)}\" rx=\"{F(hw * 0.86f)}\" ry=\"4\" fill=\"rgba(60,90,80,0.18)\"/>");
            s.Raw($"<ellipse cx=\"{F(cx)}\" cy=\"{F(Rim + depth + 1.5f)}\" rx=\"{F(hw * 0.42f)}\" ry=\"3\" fill=\"#d9d2c4\" stroke=\"{BR}\" stroke-width=\"1.8\"/>");
            // the suds along the water, peeping over the near rim
            var b = new StringBuilder();
            for (int i = 0; ; i++)
            {
                float x = cx - hw + 9 + i * 7.2f;
                if (x > cx + hw - 8) break;
                float r = 3.4f + (i * 7 % 5) * 0.35f, y = Rim + 1.2f - (i % 2) * 1.4f;
                b.Append($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r)}\" fill=\"#ffffff\" stroke=\"#bfe3f2\" stroke-width=\"0.9\"/>");
            }
            s.Raw(b.ToString());
            var gid = s.NewId("tub");
            s.Def($"<linearGradient id=\"{gid}\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fbfaf6\"/><stop offset=\"1\" stop-color=\"#ddd6c9\"/></linearGradient>");
            string d = $"M{F(cx - hw)} {F(Rim)}C{F(cx - hw)} {F(Rim + depth * 0.8f)} {F(cx - hw * 0.55f)} {F(Rim + depth)} {F(cx)} {F(Rim + depth)}" +
                       $"C{F(cx + hw * 0.55f)} {F(Rim + depth)} {F(cx + hw)} {F(Rim + depth * 0.8f)} {F(cx + hw)} {F(Rim)}A{F(hw)} {F(ry)} 0 0 1 {F(cx - hw)} {F(Rim)}Z";
            s.Raw($"<path d=\"{d}\" fill=\"url(#{gid})\" stroke=\"{BR}\" stroke-width=\"2.2\" stroke-linejoin=\"round\"/>");
            s.Raw($"<ellipse cx=\"{F(cx - hw * 0.45f)}\" cy=\"{F(Rim + depth * 0.45f)}\" rx=\"{F(hw * 0.22f)}\" ry=\"{F(depth * 0.2f)}\" fill=\"rgba(255,255,255,0.7)\"/>");
        }

        /// <summary>The game's tools down the right (the sponge, the shampoo, the water), the one to use lit and the others
        /// dimmed, as the game shows them.</summary>
        static void Tools(UiSvg s, int lit)
        {
            string[] ids = { "sponge", "shampoo", "rinse" };
            for (int i = 0; i < 3; i++)
            {
                float x = 161, y = 28 + i * 31;
                string at = $"translate({F(x)} {F(y)})";
                if (i == lit)
                {
                    s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"16.5\" fill=\"#9fe0f8\" fill-opacity=\"0.75\"/><circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"14.5\" fill=\"#ffd23d\" stroke=\"{BR}\" stroke-width=\"1\"/><circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"12\" fill=\"#fff6e4\"/>");
                    s.Raw($"<g transform=\"{at} scale(0.62)\">{BathArt.Icon[ids[i]]}</g>");
                }
                else
                {
                    s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"12\" fill=\"{BR}\"/><circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"10.2\" fill=\"#fff6e4\"/>");
                    s.Raw($"<g transform=\"{at} scale(0.48)\">{BathArt.Icon[ids[i]]}</g>");
                    s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"12.5\" fill=\"#d8f0e8\" fill-opacity=\"0.5\"/>");
                }
            }
        }

        // ---- page 1 -------------------------------------------------------------------------------------------------------
        // WHO NEEDS A BATH?'s tiles: two muddy ones picked (the gold ring, the tick), a finger on one; the clean one faded
        static string PickPic(float w, float h) => Pic(w, h, s =>
        {
            const float k = 0.54f;
            float tw = (float)((494 - 4 * 8) / 5.0 * k), th = 145 * k, gap = 7, x0 = (DW - 3 * tw - 2 * gap) / 2, y0 = 32;
            var who = new[] { ("mittens", "Mittens", 0.22, true), ("biscuit", "Biscuit", 0.18, true), ("bao", "Bao", 1.0, false) };
            for (int i = 0; i < 3; i++)
            {
                var (key, name, m, on) = who[i];
                float x = x0 + i * (tw + gap), pb = 80 * k, px = x + (tw - pb) / 2, py = y0 + 6 * k;
                s.Raw(HowToArt.Nest(BathArt.Tile(name, m, on, tw, th, k).svg, $"t{i}-", x, y0));
                float ar = HowToArt.ArOf(key), cw = pb * 0.98f / Math.Max(1, ar);
                // (a clean one is faded, as the game fades its tile: its picture drawn at that opacity)
                s.Image("Stack/art/" + key, px + (pb - cw) / 2, py + pb - cw * ar, cw, cw * ar, "xMidYMax meet", m >= 0.95 ? 0.55f : 1);
                if (m < 0.95) s.Raw(HowToArt.Nest(BathArt.TileDirt(m, pb, pb, k).svg, $"d{i}-", px, py));
            }
            HowToArt.Hand(s, x0 + 1.62f * tw + gap, y0 + 30 * k, 22, -12, true);
        }, true);

        // the sponge rubbed on the mud (back and forth), the suds it makes; the SPONGE lit
        static string SpongePic(float w, float h) => Pic(w, h, s =>
        {
            const string key = "biscuit";
            float cx = 70;
            TubBack(s, cx);
            var (top, ch) = Sit(s, key, "scrub", cx, 60);
            float face = top + FaceAt(key) * ch;
            Piece(s, "mud-0", cx - 15, face + 7, 21);
            Piece(s, "mudsmall-1", cx - 5, top + 0.14f * ch, 13);
            Piece(s, "mud-2", cx + 16, face + 4, 19);
            // the suds round the spot being scrubbed
            Piece(s, "foam-w0", cx + 5, face + 12, 9);
            Piece(s, "foam-w2", cx + 27, face + 13, 8);
            Piece(s, "foam-w1", cx + 30, face - 4, 7);
            TubFront(s, cx);
            float sx = cx + 18, sy = face + 4;
            Piece(s, "sponge", sx, sy, 27, -14);
            HowToArt.Arrow(s, sx - 3, sy - 15, sx - 17, sy - 18, HowToArt.Orange, false, 2.2f);
            HowToArt.Arrow(s, sx + 3, sy - 15, sx + 17, sy - 12, HowToArt.Orange, false, 2.2f);
            HowToArt.Hand(s, sx + 6, sy + 6, 24, -8);
            Tools(s, 0);
        });

        // the shampoo squeezed over the messy, stinky hair, the pink suds on it; the SHAMPOO lit
        static string ShampooPic(float w, float h) => Pic(w, h, s =>
        {
            const string key = "mittens";
            float cx = 68;
            TubBack(s, cx);
            var (top, ch) = Sit(s, key, "shampoo", cx, 56);
            float head = top + 0.16f * ch;
            Piece(s, "head-0", cx - 1, head, 28);
            Piece(s, "stink", cx - 20, head - 6, 12);
            Piece(s, "stink", cx + 21, head - 8, 11);
            Piece(s, "foam-p0", cx + 9, head + 3, 9);
            Piece(s, "foam-p2", cx + 15, head - 3, 7);
            TubFront(s, cx);
            // the bottle upside down over the head, a blob of shampoo falling
            Piece(s, "gel", cx + 24, head - 10, 7);
            Piece(s, "bottle", cx + 30, head - 30, 19, 28);
            HowToArt.Hand(s, cx + 40, head - 22, 22, -30);
            Tools(s, 1);
        });

        // ---- page 2 -------------------------------------------------------------------------------------------------------
        // the shower over the soapy one, washing the suds away; the WATER lit
        static string RinsePic(float w, float h) => Pic(w, h, s =>
        {
            const string key = "bao";
            float cx = 68;
            TubBack(s, cx);
            var (top, ch) = Sit(s, key, "rinse", cx, 62);
            float face = top + FaceAt(key) * ch;
            Piece(s, "foam-w0", cx - 18, top + 0.3f * ch, 12);
            Piece(s, "foam-w3", cx - 6, top + 0.22f * ch, 10);
            Piece(s, "foam-w1", cx + 20, face + 6, 11);
            Piece(s, "foam-w2", cx - 22, face + 7, 9);
            TubFront(s, cx);
            // the spray from the shower head (a cone of water, drops off its sides)
            float hx = cx + 6, hy = 10;
            s.Raw($"<path d=\"M{F(hx - 4)} {F(hy + 6)}L{F(hx - 22)} {F(top + 14)}L{F(hx + 22)} {F(top + 14)}L{F(hx + 6)} {F(hy + 6)}Z\" fill=\"#d9f3fc\" fill-opacity=\"0.8\"/>");
            var d = new StringBuilder();
            for (int i = -2; i <= 2; i++) d.Append($"M{F(hx + 1 + i * 2)} {F(hy + 10)}L{F(hx + 1 + i * 8)} {F(top + 12)}");
            s.Raw($"<path d=\"{d}\" stroke=\"#5ab0d8\" stroke-width=\"1.8\" stroke-linecap=\"round\" stroke-dasharray=\"4 4\" fill=\"none\"/>");
            Piece(s, "drop", hx - 26, top + 20, 5);
            Piece(s, "drop", hx + 27, top + 16, 5);
            Piece(s, "shower-hand", hx + 6, hy, 24);
            HowToArt.Hand(s, hx + 16, hy + 10, 22, -40);
            Tools(s, 2);
        });

        // the water's gone cold (the thermometer low and blue, a shiver): the finger on the hot tap, the steam rising
        static string HotTapPic(float w, float h) => Pic(w, h, s =>
        {
            const string key = "biscuit";
            float cx = 104;
            TubBack(s, cx);
            var (top, ch) = Sit(s, key, "shiver", cx + 8, 54);
            TubFront(s, cx);
            // the shiver
            HowToArt.Lines(s, cx + 8 - 32, top + 0.4f * ch, 180, 7, 3, "#bfe9fa", 5);
            HowToArt.Lines(s, cx + 8 + 32, top + 0.4f * ch, 0, 7, 3, "#bfe9fa", 5);
            // the taps on the rim's left end (the H tap at a quarter of their width)
            float tw = 44, tht = tw * 74 / 120f, tx = cx - Hw - 2, ty = Rim + 3 - tht;
            s.Image("Bath/taps", tx, ty, tw, tht);
            float hx = tx + tw * 0.25f, hy = ty + tht * 0.68f;
            HowToArt.Puff(s, hx + 2, ty - 8, 7);
            HowToArt.Puff(s, hx + 10, ty - 20, 5);
            // the thermometer: low and blue, an arrow up beside it
            float mx = 22, mt = 34, mh = 46;
            s.Raw($"<rect x=\"{F(mx - 7)}\" y=\"{F(mt)}\" width=\"14\" height=\"{F(mh)}\" rx=\"7\" fill=\"{BR}\"/><rect x=\"{F(mx - 4.5f)}\" y=\"{F(mt + 2.5f)}\" width=\"9\" height=\"{F(mh - 5)}\" rx=\"4.5\" fill=\"#fff6e4\"/>");
            s.Raw($"<rect x=\"{F(mx - 2.2f)}\" y=\"{F(mt + mh - 16)}\" width=\"4.4\" height=\"14\" rx=\"2.2\" fill=\"#5aa9ff\"/><circle cx=\"{F(mx)}\" cy=\"{F(mt + mh + 3)}\" r=\"7.5\" fill=\"#5aa9ff\" stroke=\"{BR}\" stroke-width=\"2\"/>");
            HowToArt.Arrow(s, mx + 14, mt + mh - 4, mx + 14, mt + 6, HowToArt.Orange, false, 2.4f);
            HowToArt.Hand(s, hx, hy, 22, -12, true);
        });

        // out of the tub onto the towel, sparkling and waving; the CLEAN bar full over it
        static string TowelPic(float w, float h) => Pic(w, h, s =>
        {
            const string key = "mittens";
            float cx = 90;
            Piece(s, "towel", cx, FloorY + 7, 104);
            float bw = 48, bar = HowToArt.ArOf(key);
            HowToArt.Pose(s, key + "-happy", cx, FloorY + 8, bw, -4);   // (a jump for joy, clean)
            float top = FloorY + 8 - bw * bar;
            HowToArt.Sparkle(s, cx - 32, top + 12, 6, "#ffffff");
            HowToArt.Sparkle(s, cx + 31, top + 6, 7);
            HowToArt.Sparkle(s, cx + 38, top + 30, 4, "#ffffff");
            HowToArt.Sparkle(s, cx - 38, top + 36, 4.5f);
            // the CLEAN bar, full
            float x0 = 46, y0 = 8, wb = 92, hb = 14;
            var gid = s.NewId("cg");
            s.Def($"<linearGradient id=\"{gid}\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#c9f3ff\"/><stop offset=\"1\" stop-color=\"#3fb4e8\"/></linearGradient>");
            s.Raw($"<rect x=\"{F(x0)}\" y=\"{F(y0)}\" width=\"{F(wb)}\" height=\"{F(hb)}\" rx=\"{F(hb / 2)}\" fill=\"{BR}\"/><rect x=\"{F(x0 + 1.5f)}\" y=\"{F(y0 + 1.5f)}\" width=\"{F(wb - 3)}\" height=\"{F(hb - 3)}\" rx=\"{F(hb / 2 - 1.5f)}\" fill=\"#8a5530\"/>");
            s.Raw($"<rect x=\"{F(x0 + 3.5f)}\" y=\"{F(y0 + 3.5f)}\" width=\"{F(wb - 7)}\" height=\"{F(hb - 7)}\" rx=\"{F(hb / 2 - 3.5f)}\" fill=\"url(#{gid})\"/>");
            HowToArt.Badge(s, x0 + wb + 2, y0 + hb / 2, true, 9);
        });
    }
}
