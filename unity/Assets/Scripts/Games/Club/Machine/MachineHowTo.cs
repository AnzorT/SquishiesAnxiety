// Dance Machine's HOW TO PLAY as pictures (the user, 2026-12-16: "for the games that need it, make pictures, less text"):
// small scenes in the club's look, drawn with the game's own pieces (the lanes' colours, the round buttons and the arrows
// coming down onto them, the judgements' and banners' lettering, the result's ★, the mat, the crowd's stills) and the
// squishies' cut-outs. Two pages: the arrows and the buttons, PERFECT or MISS, a special move every 10 in a row; FEVER,
// the stars, 1 VS 1. Shown by Games/Shared/HowToOverlay from the "?" orb (MachineFlowView).
// Drawing (OPTIMIZATION.md): each picture drawn once as its page comes in; no filters, masks or group opacity in them (the
// buttons' and arrows' glow is a shape at a fill opacity, not a blur). No UnityEngine here.
using System;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;

namespace SquishSquad.Games.Club.Machine
{
    public static class MachineHowTo
    {
        // every picture is drawn in this box, then fitted to the card's; the floor's neon edge, the dancers' feet
        const float DW = 180, DH = 118, Floor = 82, Feet = 102;
        const string You = "mittens", Rival = "bao";

        public static HowToStep[][] Pages() => new[]
        {
            new[]
            {
                new HowToStep("Tap a button as its arrow lands", TapPic),
                new HowToStep("Spot on: PERFECT! Too late: MISS", TimingPic),
                new HowToStep("10 hits in a row: a special move", SpecialPic),
            },
            new[]
            {
                new HowToStep("Keep hitting: FEVER, points ×2", FeverPic),
                new HowToStep("The more you hit, the more ★", StarsPic),
                new HowToStep("1 VS 1: beat your rival's score", VersusPic),
            },
        };

        static string F(double v) => UiSvg.F(v);
        static int _n;

        // ---- the pieces ---------------------------------------------------------------------------------------------------
        static string Pic(float w, float h, Action<UiSvg> draw) => HowToArt.Fit(w, h, DW, DH, s => Club(s, w, h), draw);

        /// <summary>The club (Resources/Club/Machine/club.png's): the dark purple room, a few faint spotlights, the pink neon
        /// edge of the floor and its lines, over the whole picture.</summary>
        static void Club(UiSvg s, float w, float h)
        {
            float k = Math.Min(w / DW, h / DH), oy = (h - DH * k) / 2, fy = oy + Floor * k;
            s.Raw("<defs><linearGradient id=\"dmbg\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#0f0526\"/><stop offset=\"1\" stop-color=\"#2e1266\"/></linearGradient></defs>");
            s.Raw($"<rect width=\"{F(w)}\" height=\"{F(fy)}\" fill=\"url(#dmbg)\"/>");
            // (the spotlights: from the ceiling down to the floor, a shape each at a fill opacity)
            float[] lx = { 0.12f, 0.38f, 0.66f, 0.9f }; float[] dx = { 0.1f, 0.06f, -0.06f, -0.1f };
            for (int i = 0; i < lx.Length; i++)
            {
                float x0 = w * lx[i], x1 = w * (lx[i] + dx[i]), sp = 0.07f * w;
                s.Raw($"<path d=\"M{F(x0 - 2 * k)} 0 L{F(x0 + 2 * k)} 0 L{F(x1 + sp)} {F(fy)} L{F(x1 - sp)} {F(fy)}Z\" fill=\"{MachineArt.LC[i]}\" fill-opacity=\".1\"/>");
            }
            s.Raw($"<rect y=\"{F(fy)}\" width=\"{F(w)}\" height=\"{F(h - fy)}\" fill=\"#1d0a3e\"/>");
            // the floor's lines: across, and out from the middle (its perspective)
            string ln = $"stroke=\"#3d1a80\" stroke-width=\"{F(1.1 * k)}\"";
            foreach (var f in new[] { 0.3f, 0.7f }) s.Raw($"<path d=\"M0 {F(fy + (h - fy) * f)} H{F(w)}\" {ln}/>");
            for (int i = -4; i <= 4; i++) s.Raw($"<path d=\"M{F(w / 2 + i * 0.09f * w)} {F(fy)} L{F(w / 2 + i * 0.26f * w)} {F(h)}\" {ln}/>");
            s.Raw($"<rect y=\"{F(fy - 1.3 * k)}\" width=\"{F(w)}\" height=\"{F(2.6 * k)}\" fill=\"#ff3fb4\"/>");
        }

        /// <summary>A round button of lane d (the game's: the lane's ring, a glassy middle, the white arrow) centred on (x, y),
        /// `r` round; `lit`: pressed (a brighter glow, a white ring inside).</summary>
        static void Button(UiSvg s, int d, float x, float y, float r, bool lit = false)
        {
            string c = MachineArt.LC[d], g = s.NewId("rb");
            s.Def($"<radialGradient id=\"{g}\" gradientUnits=\"userSpaceOnUse\" cx=\"{F(x - 0.21f * r)}\" cy=\"{F(y - 0.35f * r)}\" r=\"{F(1.66f * r)}\"><stop offset=\"0\" stop-color=\"#fff\" stop-opacity=\".38\"/><stop offset=\".58\" stop-color=\"{MachineArt.LC2[d]}\"/><stop offset=\"1\" stop-color=\"#0e0622\"/></radialGradient>");
            s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r * (lit ? 1.32f : 1.16f))}\" fill=\"{c}\" fill-opacity=\"{(lit ? ".5" : ".28")}\"/>");
            s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r)}\" fill=\"url(#{g})\"/>");
            if (lit) s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r * 0.8f)}\" fill=\"none\" stroke=\"#fff\" stroke-opacity=\".75\" stroke-width=\"{F(r * 0.16f)}\"/>");
            s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r * 0.94f)}\" fill=\"none\" stroke=\"{c}\" stroke-width=\"{F(r * 0.12f)}\"/>");
            s.Raw($"<path d=\"{MachineArt.ArrowPath}\" transform=\"translate({F(x)} {F(y)}) scale({F(r * 1.31f / 5.6f)}) rotate({F(MachineArt.Rot[d])})\" fill=\"#fff\" stroke=\"{c}\" stroke-width=\".3\" stroke-linejoin=\"round\"/>");
        }

        /// <summary>An arrow of lane l coming down (the game's FallArrow: white at its tip to the lane's colour, a white edge, a
        /// soft glow), `size` across, centred on (x, y); `op`: faded (gone past its button).</summary>
        static void Arrow(UiSvg s, int l, float x, float y, float size, float op = 1)
        {
            string g = s.NewId("fa"), c = MachineArt.LC[l];
            s.Def($"<linearGradient id=\"{g}\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" y1=\"-2.8\" x2=\"0\" y2=\"2.8\"><stop offset=\"0\" stop-color=\"#fff\"/><stop offset=\".3\" stop-color=\"{c}\"/><stop offset=\"1\" stop-color=\"{MachineArt.LC2[l]}\"/></linearGradient>");
            string tr = $"translate({F(x)} {F(y)}) scale({F(size / 5.6f)}) rotate({F(MachineArt.Rot[l])})";
            string P(string rest) => $"<path d=\"{MachineArt.ArrowPath}\" transform=\"{tr}{rest}";
            s.Raw(P($" scale(1.3)\" fill=\"{c}\" fill-opacity=\"{F(0.3f * op)}\"/>"));
            s.Raw(P($"\" fill=\"url(#{g})\"{(op < 1 ? $" fill-opacity=\"{F(op)}\" stroke-opacity=\"{F(op)}\"" : "")} stroke=\"#fff\" stroke-width=\".34\" stroke-linejoin=\"round\"/>"));
        }

        /// <summary>A lane's track down to its button (the game's LaneTrack): faint at the top, fuller near the button.</summary>
        static void Track(UiSvg s, int l, float x, float top, float bot, float w)
        {
            string g = s.NewId("tr"), c = MachineArt.LC[l];
            s.Def($"<linearGradient id=\"{g}\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" y1=\"{F(top)}\" x2=\"0\" y2=\"{F(bot)}\"><stop offset=\"0\" stop-color=\"{c}\" stop-opacity=\"0\"/><stop offset=\".7\" stop-color=\"{c}\" stop-opacity=\".16\"/><stop offset=\"1\" stop-color=\"{c}\" stop-opacity=\".32\"/></linearGradient>");
            s.Raw($"<path d=\"{UiSvg.RRect(x - w / 2, top, w, bot - top, new[] { w / 2, w / 2, w / 2, w / 2 })}\" fill=\"url(#{g})\"/>");
        }

        /// <summary>The game's pop lettering (PERFECT!, SPIN!, FEVER!!: MachineArt.Word, ink edged), its box's middle on (x, y),
        /// turned `deg` (the pops' -6).</summary>
        static void Say(UiSvg s, string text, float x, float y, float size, string col, float deg = -6, string edge = MachineArt.Ink)
        {
            var a = MachineArt.Word(text, size, col, edge, size * 0.24, size * 0.13, edge, 1, 0, size);
            float mx = a.Ox + a.Bw / 2, my = a.Oy + a.Bh / 2;
            s.Raw(HowToArt.Nest(a.Svg, $"w{_n++}-", x - mx, y - my, deg != 0 ? $"rotate({F(deg)} {F(mx)} {F(my)})" : null));
        }

        /// <summary>The result's ★ (MachineArt.Star), `size` across, centred on (x, y).</summary>
        static void Star(UiSvg s, float x, float y, float size)
        {
            float k = size / 48;
            s.Raw(HowToArt.Nest(MachineArt.Star(true, 1).Svg, $"s{_n++}-", x - 26 * k, y - 26 * k, $"scale({F(k)})"));
        }

        /// <summary>A little star of confetti (the bursts'), `r` round.</summary>
        static void Bit(UiSvg s, float x, float y, float r, string col, float deg = 0) =>
            s.Raw($"<path d=\"{MachineArt.StarPath}\" transform=\"translate({F(x)} {F(y)}) rotate({F(deg)}) scale({F(r)})\" fill=\"{col}\"/>");

        /// <summary>The dance mat (the game's picture) centred on x, `w` wide, its middle panel (where the dancer stands) at `feet`.</summary>
        static void Mat(UiSvg s, float x, float feet, float w)
        {
            float h = w * 272f / 693f;
            s.Image("Club/Machine/mat", x - w / 2, feet - 0.516f * h, w, h);
        }

        /// <summary>A squishy's cut-out with its feet at (x, feet), `w` wide, turned `deg`; its shadow on the floor at `floor`.</summary>
        static float Dancer(UiSvg s, string key, float x, float feet, float w, float deg = 0, float floor = float.NaN)
        {
            float fl = float.IsNaN(floor) ? feet : floor, sh = float.IsNaN(floor) ? 1 : 0.75f;
            s.Raw($"<ellipse cx=\"{F(x)}\" cy=\"{F(fl - 0.5f)}\" rx=\"{F(w * 0.36f * sh)}\" ry=\"{F(w * 0.09f * sh)}\" fill=\"#07021a\" fill-opacity=\".5\"/>");
            float ar = HowToArt.ArOf(key);
            HowToArt.Creature(s, "Stack/art/" + key, x, feet, w, ar, deg, false);
            return feet - w * ar;
        }

        /// <summary>One of the crowd (its still in a mood: Resources/Club/Machine/crowd-*), its feet at (x, feet), `w` wide.</summary>
        static void Fan(UiSvg s, string frame, float pw, float ph, float x, float feet, float w)
        {
            float h = w * ph / pw;
            s.Image("Club/Machine/crowd-" + frame, x - w / 2, feet - h, w, h);
        }

        // ---- the pictures -------------------------------------------------------------------------------------------------
        // the four lanes as the game has them: LEFT and DOWN in the bottom-left corner, UP and RIGHT in the bottom-right,
        // each arrow coming down its lane; the LEFT one landing on its button, the finger on it
        static string TapPic(float w, float h) => Pic(w, h, s =>
        {
            float[] bx = { 18, 49, 131, 162 };
            const float by = 96, r = 13.5f, top = 4;
            Mat(s, 90, Feet - 4, 62);
            Dancer(s, You, 90, Feet - 4, 30);
            for (int l = 0; l < 4; l++) Track(s, l, bx[l], top, by + r, 25);
            for (int l = 0; l < 4; l++) Button(s, l, bx[l], by, r, l == 0);
            float[] ay = { by, 46, 22, 66 };
            for (int l = 1; l < 4; l++)
            {
                HowToArt.Lines(s, bx[l], ay[l] - 13, -90, 9, 3, "#ffffff", 5);
                Arrow(s, l, bx[l], ay[l], 19);
            }
            Arrow(s, 0, bx[0], by, 19);
            HowToArt.Hand(s, bx[0] + 8, by + 8, 22, -24, true);
        });

        // the same lane twice: on the left the arrow right on its button, PERFECT!; on the right one gone past it, MISS
        static string TimingPic(float w, float h) => Pic(w, h, s =>
        {
            const float by = 82, r = 16;
            s.Raw("<path d=\"M90 8 V112\" stroke=\"#ffffff\" stroke-opacity=\".22\" stroke-width=\"1.2\" stroke-dasharray=\"3 3\"/>");
            // spot on
            Track(s, 2, 45, 30, by + r, 30);
            Button(s, 2, 45, by, r, true);
            Arrow(s, 2, 45, by, 22);
            Say(s, "PERFECT!", 50, 31, 16, "#ffd23f");
            HowToArt.Sparkle(s, 18, 58, 5, "#fff6b0"); HowToArt.Sparkle(s, 73, 52, 4, "#ffffff"); HowToArt.Sparkle(s, 70, 98, 3.5f, "#5fffb8");
            Bit(s, 22, 98, 3.5f, MachineArt.LC[2], 15); Bit(s, 14, 76, 2.8f, "#ffd23f", -20);
            HowToArt.Badge(s, 67, by - 15, true, 7.5f);
            // too late: past its button, fading
            Track(s, 0, 135, 30, by + r, 30);
            Button(s, 0, 135, by, r);
            Arrow(s, 0, 135, by + 22, 22, 0.45f);
            Say(s, "MISS", 135, 31, 17, "#ff6a6a");
            HowToArt.Badge(s, 157, by - 15, false, 7.5f);
        });

        // every 10 hits in a row the dancer does a special (SPIN!, STAR JUMP!, SHIMMY!): it spins in the air, the banner up top
        static string SpecialPic(float w, float h) => Pic(w, h, s =>
        {
            Mat(s, 90, Feet, 80);
            // (the spin's arrow: its back half behind the dancer, its front half before)
            HowToArt.Arc(s, 120, 62, 60, 62, 9, "#5fb0ff", true, 2.4f);
            Dancer(s, You, 90, Feet - 12, 38, 14, Feet);
            HowToArt.Arc(s, 58, 70, 122, 70, -12, "#ff5fc8", false, 3);
            Say(s, "SPIN!", 90, 18, 22, "#ffd23f");
            HowToArt.Chip(s, 154, 20, "×10", 12, "#ff3fb4");
            string[] cs = { "#ffd23f", "#ff5fc8", "#5fb0ff", "#5fffb8" };
            float[][] bits = { new[] { 44f, 40, 4 }, new[] { 140, 46, 4.5f }, new[] { 30f, 64, 3 }, new[] { 152, 68, 3.5f }, new[] { 122f, 37, 3 }, new[] { 40f, 28, 3 } };
            for (int i = 0; i < bits.Length; i++) Bit(s, bits[i][0], bits[i][1], bits[i][2], cs[i % 4], i * 25);
            HowToArt.Sparkle(s, 150, 88, 4.5f); HowToArt.Sparkle(s, 30, 92, 3.5f, "#ffffff");
        });

        // hits fill the crowd's hype; full: FEVER (the beams, the crowd going wild), every hit's points doubled
        static string FeverPic(float w, float h) => Pic(w, h, s =>
        {
            // the FEVER beams over the club's own lights
            float[] bx = { 22, 70, 112, 160 };
            for (int i = 0; i < 4; i++)
            {
                float x1 = bx[i] + (i < 2 ? 14 : -14);
                s.Raw($"<path d=\"M{F(bx[i] - 2)} 0 L{F(bx[i] + 2)} 0 L{F(x1 + 15)} {F(Floor)} L{F(x1 - 15)} {F(Floor)}Z\" fill=\"{MachineArt.LC[(i + 1) % 4]}\" fill-opacity=\".24\"/>");
            }
            Fan(s, "kiwi-fever-0", 356, 296, 37, Feet + 8, 70);
            Fan(s, "mallow-fever-0", 362, 274, 144, Feet + 8, 70);
            Fan(s, "frybo-fever-0", 354, 310, 91, Feet + 13, 72);
            Say(s, "FEVER!!", 84, 21, 22, "#ff9a1a");
            HowToArt.Chip(s, 156, 21, "×2", 13, "#ff3fb4");
            HowToArt.Sparkle(s, 34, 40, 4f); HowToArt.Sparkle(s, 130, 6, 3.5f, "#ffffff");
        });

        // the song's end: ★ by how many notes you hit (and how well)
        static string StarsPic(float w, float h) => Pic(w, h, s =>
        {
            Mat(s, 90, Feet, 80);
            Dancer(s, You, 90, Feet - 6, 36, 0, Feet);
            Star(s, 50, 42, 30);
            Star(s, 130, 42, 30);
            Star(s, 90, 28, 38);
            HowToArt.Sparkle(s, 30, 46, 4.5f); HowToArt.Sparkle(s, 156, 22, 4.5f); HowToArt.Sparkle(s, 150, 70, 3.5f, "#ffffff"); HowToArt.Sparkle(s, 28, 70, 3.5f, "#ffffff");
        });

        // both on the mats at once, the same arrows; the tug of war up top: the bars meet where the scores say
        static string VersusPic(float w, float h) => Pic(w, h, s =>
        {
            Mat(s, 46, Feet, 74);
            Mat(s, 134, Feet, 74);
            Dancer(s, You, 46, Feet, 32);
            Dancer(s, Rival, 134, Feet, 38);
            // the bar: its back, your fill (cyan to green) from the left, the rival's (orange to pink) from the right
            const float x0 = 38, x1 = 166, y = 10, bh = 11, split = 116;
            string ga = s.NewId("tg"), gb = s.NewId("tg");
            s.Def($"<linearGradient id=\"{ga}\" gradientUnits=\"userSpaceOnUse\" x1=\"{F(x0)}\" y1=\"0\" x2=\"{F(x1)}\" y2=\"0\"><stop offset=\"0\" stop-color=\"#27e6ff\"/><stop offset=\"1\" stop-color=\"#7dff3c\"/></linearGradient>");
            s.Def($"<linearGradient id=\"{gb}\" gradientUnits=\"userSpaceOnUse\" x1=\"{F(x0)}\" y1=\"0\" x2=\"{F(x1)}\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ff9a1a\"/><stop offset=\"1\" stop-color=\"#ff3fb4\"/></linearGradient>");
            float rr = bh / 2;
            s.Raw($"<path d=\"{UiSvg.RRect(x0, y + 2, x1 - x0, bh, new[] { rr, rr, rr, rr })}\" fill=\"#0e0524\"/>");
            s.Raw($"<path d=\"{UiSvg.RRect(x0, y, x1 - x0, bh, new[] { rr, rr, rr, rr })}\" fill=\"#1a0d38\" stroke=\"#fff\" stroke-width=\"1.8\"/>");
            float ir = (bh - 3.6f) / 2;
            s.Raw($"<path d=\"{UiSvg.RRect(x0 + 1.8f, y + 1.8f, split - x0 - 1.8f, bh - 3.6f, new[] { ir, 0, 0, ir })}\" fill=\"url(#{ga})\"/>");
            s.Raw($"<path d=\"{UiSvg.RRect(split, y + 1.8f, x1 - 1.8f - split, bh - 3.6f, new[] { 0, ir, ir, 0 })}\" fill=\"url(#{gb})\"/>");
            s.Raw($"<path d=\"M{F(split)} {F(y + rr - 8)}L{F(split + 2.4f)} {F(y + rr - 2.4f)}L{F(split + 8)} {F(y + rr)}L{F(split + 2.4f)} {F(y + rr + 2.4f)}L{F(split)} {F(y + rr + 8)}L{F(split - 2.4f)} {F(y + rr + 2.4f)}L{F(split - 8)} {F(y + rr)}L{F(split - 2.4f)} {F(y + rr - 2.4f)}Z\" fill=\"#fff\" stroke=\"{MachineArt.Ink}\" stroke-width=\"1\" stroke-linejoin=\"round\"/>");
            // the scores under its ends, who's who over the dancers
            Say(s, "12,400", 58, 31, 11, "#9ff7ff", 0);
            Say(s, "9,800", 148, 31, 11, "#ffb0e0", 0);
            Say(s, "YOU", 46, 50, 11, "#3ff0ff", 0);
            Say(s, "RIVAL", 134, 50, 11, "#ff8fd6", 0);
            HowToArt.Badge(s, 66, 62, true, 7);
        });
    }
}
