// Squish Stack's HOW TO PLAY as pictures (the user, 2026-12-05; was src/stack/Cards.js RulesCard's text): small scenes
// drawn with the game's own pieces (StackArt: its cushions, the ★ badge, the GOAL card, the MOVES counter), its
// squishies' cut-outs stacked as the game stacks them (each sinking OVER into the one under it), on its page's
// orange. Two pages: lift, drop, never big on small; then the ★, the GOAL card, the moves for 3 ★. No UnityEngine here.
using System;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;

namespace SquishSquad.Games.Stack
{
    public static class StackHowTo
    {
        // every picture is drawn in this box, then fitted to the card's
        const float DW = 180, DH = 118;
        // three squishies, small to big (the game's sizes: the biggest twice the smallest)
        const string Small = "pip", Mid = "peachy", Big = "bao";
        const float SmallW = 22, MidW = 31, BigW = 40;
        // the three cushions' middles, their size, and where the squishies' feet go
        static readonly float[] Cx = { 34, 90, 146 };
        const float CushW = 52, CushH = 21, Surface = 92;

        public static HowToStep[][] Pages() => new[]
        {
            new[]
            {
                new HowToStep("Tap a cushion to lift the top one", LiftPic),
                new HowToStep("Tap another cushion to drop it", DropPic),
                new HowToStep("Never put big on small!", BigOnSmallPic),
            },
            new[]
            {
                new HowToStep("Stack everyone on the ★", StarPic),
                new HowToStep("Build the card's picture", GoalPic, "GOAL CARD"),
                new HowToStep("Stay within the moves for 3 ★", MovesPic, "MOVES"),
            },
        };

        static string F(double v) => UiSvg.F(v);

        // ---- the pieces ---------------------------------------------------------------------------------------------------
        // the game's page: its warm gradient, and the light rug the cushions sit on
        static string Pic(float w, float h, Action<UiSvg> draw, bool rug = true) =>
            HowToArt.Fit(w, h, DW, DH, s =>
            {
                s.Raw($"<defs><linearGradient id=\"stbg\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffd98e\"/><stop offset=\"0.55\" stop-color=\"#f3a95c\"/><stop offset=\"1\" stop-color=\"#d27c3e\"/></linearGradient></defs>");
                s.Raw($"<rect width=\"{F(w)}\" height=\"{F(h)}\" fill=\"url(#stbg)\"/>");
            }, s =>
            {
                if (rug) s.Box(4, Surface - 14, DW - 8, 40, new BoxStyle { Background = "rgba(255,255,255,0.18)", Radius = 999 });
                draw(s);
            });

        static int _n;

        /// <summary>Cushion i (its colour) centred on x, `w` wide, its top where the game puts it under the feet' line.</summary>
        static void Cushion(UiSvg s, float x, int i, float w = CushW, float h = CushH, float surface = Surface) =>
            s.Raw(HowToArt.Nest(StackArt.Cushion(w, h, i), $"sc{_n++}-", x - w / 2, surface - h * 0.4f));

        /// <summary>The game's halo behind a cushion: white where a squishy was lifted, gold where it's going.</summary>
        static void Halo(UiSvg s, float x, bool gold, float w = CushW, float h = CushH, float surface = Surface)
        {
            float top = surface - h * 0.4f;
            s.Box(x - w / 2 - 7, top - 6, w + 14, h + 14, new BoxStyle { Background = gold ? "rgba(255,224,69,0.85)" : "rgba(255,255,255,0.75)", Radius = 999 });
        }

        /// <summary>The ★ badge on a cushion's front, as the game puts it.</summary>
        static void StarOn(UiSvg s, float x, float size = 18, float h = CushH, float surface = Surface) =>
            s.Raw(StackArt.StarBadgeAt(x - size / 2, surface - h * 0.4f + h - size * 0.32f, size));

        /// <summary>A squishy with its feet at (x, feet); its top.</summary>
        static float Body(UiSvg s, string key, float x, float feet, float w, float deg = 0)
        {
            float ar = HowToArt.ArOf(key);
            HowToArt.Creature(s, "Stack/art/" + key, x, feet, w, ar, deg, false);
            return feet - w * ar;
        }

        /// <summary>A tower on x, bottom first, each sinking OVER into the one under it; where the next one's feet go.</summary>
        static float Tower(UiSvg s, float x, float feet, params (string key, float w)[] who)
        {
            foreach (var (key, w) in who)
            {
                float h = w * HowToArt.ArOf(key);
                Body(s, key, x, feet, w);
                feet -= h * (1 - StackArt.OVER);
            }
            return feet;
        }

        static float H(string key, float w) => w * HowToArt.ArOf(key);

        // ---- page 1 -------------------------------------------------------------------------------------------------------
        // where the small one hovers once lifted off the big one on the left cushion: its feet
        static float Lifted => Surface - H(Big, BigW) - 7;

        // the big one on the left cushion, the small one lifted up off it; the middle one on the right; a finger tapping
        static string LiftPic(float w, float h) => Pic(w, h, s =>
        {
            Halo(s, Cx[0], false);
            for (int i = 0; i < 3; i++) Cushion(s, Cx[i], i);
            Tower(s, Cx[2], Surface, (Mid, MidW));
            Tower(s, Cx[0], Surface, (Big, BigW));
            float top = Body(s, Small, Cx[0], Lifted, SmallW);
            HowToArt.Arrow(s, Cx[0] + 21, Lifted - 2, Cx[0] + 21, top - 4, HowToArt.Orange, false, 2.6f);
            HowToArt.Hand(s, Cx[0] + 14, Surface + 6, 24, -10, true);
        });

        // the lifted one over the left cushion, its hop onto the empty middle one (lit gold), a finger tapping there
        static string DropPic(float w, float h) => Pic(w, h, s =>
        {
            Halo(s, Cx[1], true);
            for (int i = 0; i < 3; i++) Cushion(s, Cx[i], i);
            Tower(s, Cx[2], Surface, (Mid, MidW));
            Tower(s, Cx[0], Surface, (Big, BigW));
            float top = Body(s, Small, Cx[0], Lifted, SmallW, 0);
            HowToArt.Arc(s, Cx[0] + 8, top + 2, Cx[1] - 2, Surface - 12, 16);
            HowToArt.Hand(s, Cx[1] + 14, Surface + 6, 24, -10, true);
        });

        // two cushions: small on big ✓, big on small ✗ (squashing it, a little dizzy)
        static string BigOnSmallPic(float w, float h) => Pic(w, h, s =>
        {
            float a = 50, b = 130;
            Cushion(s, a, 0, 56); Cushion(s, b, 1, 56);
            float ok = Tower(s, a, Surface, (Big, BigW), (Small, SmallW));
            float topOk = ok + H(Small, SmallW) * StackArt.OVER - H(Small, SmallW);
            HowToArt.Badge(s, a + 22, topOk + 2, true, 9);
            // the small one squashed flat under the big one, the big one tipping over
            float sh = H(Small, SmallW) * 0.7f, sw = SmallW * 1.2f;
            s.Image("Stack/art/" + Small, b - sw / 2, Surface - sh, sw, sh, "none");
            float feet = Surface - sh * (1 - StackArt.OVER);
            float topNo = Body(s, Big, b + 3, feet, BigW, 12);
            HowToArt.Badge(s, b + 26, topNo + 4, false, 9);
            HowToArt.Sparkle(s, b - 22, topNo + 6, 5, "#ffe045");
            HowToArt.Sparkle(s, b - 12, topNo - 4, 3.5f, "#ffffff");
        });

        // ---- page 2 -------------------------------------------------------------------------------------------------------
        // everyone stacked on the ★ cushion, sparkling
        static string StarPic(float w, float h) => Pic(w, h, s =>
        {
            Halo(s, Cx[1], true);
            for (int i = 0; i < 3; i++) Cushion(s, Cx[i], i);
            StarOn(s, Cx[1], 20);
            float top = Tower(s, Cx[1], Surface, (Big, BigW), (Mid, MidW), (Small, SmallW));
            top += H(Small, SmallW) * StackArt.OVER - H(Small, SmallW);
            HowToArt.Sparkle(s, Cx[1] - 30, top + 16, 6);
            HowToArt.Sparkle(s, Cx[1] + 28, top + 6, 5);
            HowToArt.Sparkle(s, Cx[1] + 36, top + 36, 3.5f, "#ffffff");
            HowToArt.Sparkle(s, Cx[1] - 38, top + 44, 3.5f, "#ffffff");
        });

        // the GOAL card at the top, the cushions below made the same: the middle one on the left, big and small on the right
        static string GoalPic(float w, float h) => Pic(w, h, s =>
        {
            var who = new[]
            {
                new Squishy { Key = Small, Picture = "Stack/art/" + Small, Ar = HowToArt.ArOf(Small) },
                new Squishy { Key = Mid, Picture = "Stack/art/" + Mid, Ar = HowToArt.ArOf(Mid) },
                new Squishy { Key = Big, Picture = "Stack/art/" + Big, Ar = HowToArt.ArOf(Big) },
            };
            var goal = new[] { 2, 0, 2 };
            for (int i = 0; i < 3; i++) Cushion(s, Cx[i], i);
            Tower(s, Cx[0], Surface, (Mid, MidW));
            float top = Tower(s, Cx[2], Surface, (Big, BigW), (Small, SmallW)) + H(Small, SmallW) * StackArt.OVER - H(Small, SmallW);
            HowToArt.Badge(s, Cx[2] + 24, top + 6, true, 8);
            var (card, ch) = StackArt.Goal(who, goal, 3, -1);
            float k = 0.74f, cw = 118 * k;
            s.Raw($"<rect x=\"{F(Cx[1] - cw / 2 + 1)}\" y=\"{F(4 + 2)}\" width=\"{F(cw)}\" height=\"{F(ch * k)}\" rx=\"{F(16 * k)}\" fill=\"rgba(120,60,20,0.25)\"/>");
            s.Raw(HowToArt.Nest(card, "gc-", Cx[1] - cw / 2, 4, $"scale({F(k)})"));
        });

        // the MOVES counter (5 of 7), and the three stars it's worth
        static string MovesPic(float w, float h) => Pic(w, h, s =>
        {
            var d = new StackArt.Counter { Moves = 5, Par = 7, Tier = 0 };
            var (cw, ch) = StackArt.CounterSize(d);
            float k = Math.Min(1, 150 / cw);
            s.Raw(HowToArt.Nest(StackArt.CounterSvg(d), "ct-", DW / 2 - cw * k / 2, 12, $"scale({F(k)})"));
            float y = 12 + ch * k + 34;
            HowToArt.Star(s, DW / 2 - 40, y + 6, 32);
            HowToArt.Star(s, DW / 2, y - 2, 38);
            HowToArt.Star(s, DW / 2 + 40, y + 6, 32);
            HowToArt.Sparkle(s, DW / 2 - 64, y - 14, 5, "#ffffff");
            HowToArt.Sparkle(s, DW / 2 + 64, y - 12, 6);
        }, false);
    }
}
