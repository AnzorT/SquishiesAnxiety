// Bubble Scrub's HOW TO PLAY as pictures (the user, 2026-12-16: "for the games that need it, make pictures, less text"):
// small bathroom scenes in the game's look, its own pieces (Resources/Bath: the mud, the messy hair, the sponge, the
// shampoo, the suds, the shower, the taps, the towel; BathArt's tools and tiles), the squishies' cut-outs sitting in a
// tub drawn as the game's (the far rim, the water, the suds over the near rim), and HowToArt's finger, arrows and
// sparkles. Two pages (2026-12-24, as it's washed now): who needs a bath, one tapped in the tub, SCRUB or SHAMPOO; then all
// of them washed at the same time, the rinse with the shower and the hot tap when the water's cold (a tub that holds only
// one: the rinse, the hot tap, and all clean on the towel). Every picture drawn once as its page comes in (OPTIMIZATION.md).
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

        /// <summary>The pages for a tub that holds `cap`.</summary>
        public static HowToStep[][] Pages(int cap = 3) => new[]
        {
            new[]
            {
                new HowToStep("Tap who needs a bath", PickPic),
                new HowToStep("Tap a squishy in the tub", TapPic),
                new HowToStep("Choose SCRUB or SHAMPOO", ChoosePic),
            },
            cap > 1 ? new[]
            {
                new HowToStep("Wash them at the same time!", TogetherPic),
                new HowToStep("Hold the shower to rinse them", RinseAllPic),
                new HowToStep("Cold water? Tap the hot tap", HotTapPic),
            }
            : new[]
            {
                new HowToStep("Hold the shower to rinse", RinsePic),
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

        // two in the tub: the muddy one tapped, its glow behind it, the arrow over it; the other waits
        static string TapPic(float w, float h) => Pic(w, h, s =>
        {
            float cx = 90, hw = 74, x = 66;
            Piece(s, "glow", x, 50, 100);
            TubBack(s, cx, hw);
            Sit(s, "mittens", "happy", 122, 44);
            var (top, ch) = Sit(s, "biscuit", "happy", x, 58);
            float face = top + FaceAt("biscuit") * ch;
            Piece(s, "mud-0", x - 15, face + 7, 19);
            Piece(s, "mud-2", x + 16, face + 5, 16);
            Piece(s, "mudsmall-1", x - 5, top + 0.14f * ch, 12);
            TubFront(s, cx, hw);
            Piece(s, "tapmark", x, top - 9, 17);
            HowToArt.Hand(s, x + 9, face + 4, 24, -12, true);
        });

        // the two buttons under the one picked, a finger on SCRUB
        static string ChoosePic(float w, float h) => Pic(w, h, s =>
        {
            float cx = 90;
            Piece(s, "glow", cx, 44, 100);
            TubBack(s, cx, 70);
            var (top, ch) = Sit(s, "mittens", "happy", cx, 54);
            Piece(s, "head-0", cx - 1, top + 0.16f * ch, 22);
            TubFront(s, cx, 70);
            for (int i = 0; i < 2; i++)
            {
                var b = BathArt.WashButton(i, false); float bw = 80, k = bw / b.w, x = i == 0 ? 7 : DW - 7 - bw;
                s.Raw($"<g transform=\"translate({F(x)} {F(80)}) scale({F(k)})\">{HowToArt.Nest(b.svg, "wb" + i + "-", 0, 0)}</g>");
            }
            HowToArt.Hand(s, 74, 103, 24, -12, true);
        });

        // (the lather the shampoo leaves: a dome of pink suds on its head pulled up into a swirl; `up`: how far, 0 a dome)
        static void Lather(UiSvg s, float cx, float y, float w, int up)
        {
            for (int row = 0; row <= up; row++)
            {
                int n = Math.Max(1, 4 - row); float ww = w * (1 - row * 0.27f), r = w * (0.62f - row * 0.06f);
                for (int i = 0; i < n; i++) Piece(s, "foam-p" + (row + i) % 4, cx + (n == 1 ? 1.5f : (i / (float)(n - 1) - 0.5f) * ww), y - row * w * 0.27f - (n > 1 && i > 0 && i < n - 1 ? 2 : 0), r);
            }
        }

        // ---- page 2 -------------------------------------------------------------------------------------------------------
        // three in the tub: one lathered by two hands, one scrubbed with the sponge, and a finger on the third already
        static string TogetherPic(float w, float h) => Pic(w, h, s =>
        {
            float cx = 90, hw = 80, xm = 42, xb = 90, xo = 139;
            Piece(s, "glow", xo, 52, 84);
            TubBack(s, cx, hw);
            var (tm, hm) = Sit(s, "mittens", "shampoo", xm, 42);
            var (to, ho) = Sit(s, "bao", "happy", xo, 50);
            var (tb, hb) = Sit(s, "biscuit", "scrub", xb, 50);
            Lather(s, xm, tm + 0.14f * hm, 26, 1);
            float fb = tb + FaceAt("biscuit") * hb, fo = to + FaceAt("bao") * ho;
            Piece(s, "foam-w0", xb - 13, tb + 0.16f * hb, 13); Piece(s, "foam-w3", xb - 3, tb + 0.1f * hb, 11); Piece(s, "foam-w1", xb - 20, fb + 8, 11);
            Piece(s, "mud-0", xo - 14, fo - 7, 14); Piece(s, "mudsmall-1", xo + 13, fo - 9, 10);
            TubFront(s, cx, hw);
            // the hands over them
            s.Open($"transform=\"translate({F(2 * (xm - 17))} 0) scale(-1 1)\""); Piece(s, "wash-hand", xm - 17, tm + 0.12f * hm, 25); s.Close();
            Piece(s, "wash-hand", xm + 17, tm + 0.12f * hm, 25);
            Piece(s, "wash-sponge", xb + 19, fb + 9, 32);
            Piece(s, "bubble", xm + 5, 15, 8); Piece(s, "bubble", xb - 6, 20, 6); Piece(s, "bubble", xb + 9, 11, 9);
            Piece(s, "tapmark", xo, to - 8, 16);
            HowToArt.Hand(s, xo + 7, fo + 4, 23, -12, true);
        });

        // the shower over one of them, the other's lather waiting for it
        static string RinseAllPic(float w, float h) => Pic(w, h, s =>
        {
            float cx = 90, hw = 74, xb = 62, xm = 122;
            TubBack(s, cx, hw);
            var (tm, hm) = Sit(s, "mittens", "happy", xm, 46);
            var (top, ch) = Sit(s, "bao", "rinse", xb, 60);
            float face = top + FaceAt("bao") * ch, fm = tm + FaceAt("mittens") * hm;
            Lather(s, xm, tm + 0.12f * hm, 29, 3);
            Piece(s, "foam-w1", xm - 15, fm + 9, 10); Piece(s, "foam-w2", xm + 15, fm + 8, 10);
            Lather(s, xb, top + 0.2f * ch, 24, 0);
            Piece(s, "foam-w1", xb + 20, face + 6, 11); Piece(s, "foam-w2", xb - 22, face + 7, 9);
            TubFront(s, cx, hw);
            Spray(s, xb + 4, 10, top);
        });

        // ---- (a tub for one) -------------------------------------------------------------------------------------------------------
        // the shower over the soapy one, washing the suds away, held
        static string RinsePic(float w, float h) => Pic(w, h, s =>
        {
            const string key = "bao";
            float cx = 84;
            TubBack(s, cx);
            var (top, ch) = Sit(s, key, "rinse", cx, 62);
            float face = top + FaceAt(key) * ch;
            Piece(s, "foam-w0", cx - 18, top + 0.3f * ch, 12);
            Piece(s, "foam-w3", cx - 6, top + 0.22f * ch, 10);
            Piece(s, "foam-w1", cx + 20, face + 6, 11);
            Piece(s, "foam-w2", cx - 22, face + 7, 9);
            TubFront(s, cx);
            Spray(s, cx + 6, 10, top);
        });

        // the spray from the shower head at (hx, hy) onto a head at `top` (a cone of water, drops off its sides), held
        static void Spray(UiSvg s, float hx, float hy, float top)
        {
            s.Raw($"<path d=\"M{F(hx - 4)} {F(hy + 6)}L{F(hx - 22)} {F(top + 14)}L{F(hx + 22)} {F(top + 14)}L{F(hx + 6)} {F(hy + 6)}Z\" fill=\"#d9f3fc\" fill-opacity=\"0.8\"/>");
            var d = new StringBuilder();
            for (int i = -2; i <= 2; i++) d.Append($"M{F(hx + 1 + i * 2)} {F(hy + 10)}L{F(hx + 1 + i * 8)} {F(top + 12)}");
            s.Raw($"<path d=\"{d}\" stroke=\"#5ab0d8\" stroke-width=\"1.8\" stroke-linecap=\"round\" stroke-dasharray=\"4 4\" fill=\"none\"/>");
            Piece(s, "drop", hx - 26, top + 20, 5);
            Piece(s, "drop", hx + 27, top + 16, 5);
            Piece(s, "shower-hand", hx + 6, hy, 24);
            HowToArt.Hand(s, hx + 16, hy + 10, 22, -40);
        }

        // the water's gone cold (the thermometer low and blue, a shiver): the finger on the hot tap, the steam rising
        static string HotTapPic(float w, float h) => Pic(w, h, s =>
        {
            const string key = "biscuit";
            float cx = 104;
            TubBack(s, cx);
            var (top, ch) = Sit(s, key, "shiver", cx + 8, 54);
            Piece(s, "ice-cap", cx + 8, top + 0.12f * ch, 34);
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
