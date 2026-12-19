// Squish Time's HOW TO PLAY as pictures (the user, 2026-12-16: "for the games that need it, make pictures, less text"):
// small scenes on the game's sky (SquishSky's colours) with a squishy's cut-out, the game's own coin, coins' plaque
// (SquishPlayArt.Plaque), "+N" sticker and boost button, and HowToArt's finger, arrows and badges. One page: press and
// squish for coins, tap / hold, two fingers turn it (2D: the ×N boosts, as it can't turn).
// Shown by Games/Shared/HowToOverlay from SquishTime's "?" orb and on the first visit. No UnityEngine here.
using System;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;

namespace SquishSquad.Games.Squish
{
    public static class SquishHowTo
    {
        // every picture is drawn in this box, then fitted to the card's
        const float DW = 180, DH = 118;
        const string Pet = "Stack/art/mittens";
        static readonly float PetAr = HowToArt.ArOf("mittens");

        /// <summary>The pages (3D: the card turns with two fingers).</summary>
        public static HowToStep[][] Pages() => Pages(false);

        /// <summary>The pages for the 3D card or the 2D creature (which doesn't turn: the boosts instead).</summary>
        /// (2026-12-19, the user: "press and squish", not "press and rub"; the second page, the daily streak, Speed Squisher
        /// and growing up, wasn't about this game: gone)
        public static HowToStep[][] Pages(bool twoD) => new[]
        {
            new[]
            {
                new HowToStep("Press and squish it to earn coins", RubPic),
                new HowToStep("Tap: 1 coin. Hold: 2 coins", TapHoldPic),
                twoD ? new HowToStep("Watch a video: up to ×4 coins", BoostPic)
                     : new HowToStep("Two fingers turn it around", TurnPic),
            },
        };

        /// <summary>The HUD's "?" orb (HowToOverlay.HelpOrb, 62 x 66) drawn w x h dp.</summary>
        public static string Orb(float w, float h) =>
            new UiSvg(w, h).Raw(HowToArt.Nest(SquishSquad.Games.Shared.HowToOverlay.HelpOrb, "help-", 0, 0, $"scale({F(w / 62)})")).Markup;

        static string F(double v) => UiSvg.F(v);

        // ---- the pieces ---------------------------------------------------------------------------------------------------
        // the game's sky (SquishSky: blue at the top through sand to peach) with a soft glow in the middle
        static string Pic(float w, float h, Action<UiSvg> draw) =>
            HowToArt.Fit(w, h, DW, DH, s =>
            {
                s.Def("<linearGradient id=\"sqbg\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8fd0ff\"/><stop offset=\"0.38\" stop-color=\"#b9e2ff\"/><stop offset=\"0.68\" stop-color=\"#f3e6d6\"/><stop offset=\"1\" stop-color=\"#ffdcb4\"/></linearGradient>");
                s.Def("<radialGradient id=\"sqglow\" cx=\"0.5\" cy=\"0.5\" r=\"0.5\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.6\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></radialGradient>");
                s.Raw($"<rect width=\"{F(w)}\" height=\"{F(h)}\" fill=\"url(#sqbg)\"/>");
                s.Raw($"<ellipse cx=\"{F(w / 2)}\" cy=\"{F(h * 0.48)}\" rx=\"{F(w * 0.42)}\" ry=\"{F(h * 0.5)}\" fill=\"url(#sqglow)\"/>");
            }, draw);

        /// <summary>The squishy with its feet at (cx, bottom), `w` wide: standing, or given a `pose` (HowToArt.Pose:
        /// "press" squeezed under a finger, "squish" squashed flat, "turn" turning round, "happy" a jump for joy) in the
        /// middle of it; its top.</summary>
        static float Squishy(UiSvg s, float cx, float bottom, float w, float deg = 0, string pose = null)
        {
            if (pose != null) return HowToArt.Pose(s, "mittens-" + pose, cx, bottom, w, deg);
            HowToArt.Creature(s, Pet, cx, bottom, w, PetAr, deg);
            return bottom - w * PetAr;
        }

        /// <summary>The game's coin, `size` across, centred on (x, y).</summary>
        static void Coin(UiSvg s, float x, float y, float size) =>
            s.Image(SquishPlayArt.CoinHref, x - size / 2, y - size / 2, size, size, "xMidYMid meet");

        /// <summary>A gold "+N" sticker (the game's FloatingCoin), centred on (x, y).</summary>
        static void Sticker(UiSvg s, string text, float x, float y, float size = 17, string fill = "gold")
        {
            var t = new CardArt.Title(text, size, fill) { Outline = 2, LetterSpacing = 0 };
            t.Draw(s, x - t.W / 2, y - t.H / 2);
        }

        static readonly TextStyle PlaqueText = new TextStyle { Font = "Fredoka_700Bold", Size = 11, Color = "#5b3418" };

        // ---- page 1 -------------------------------------------------------------------------------------------------------
        // the finger pressed on its tummy rubbing side to side, a "+5" and coins flying to the plaque at the top left
        static string RubPic(float w, float h) => Pic(w, h, s =>
        {
            Squishy(s, 108, 112, 70, pose: "press");
            // the plaque with its coin and the balance (right of the picture's number)
            SquishPlayArt.Plaque(s, 34, 7, 62, 21, 10.5f);
            s.Text("1,250", 55, 7 + (21 - UiSvg.LineBox(PlaqueText)) / 2, PlaqueText);
            Coin(s, 43, 17, 18);
            float tx = 112, ty = 78;
            // the dent's ring round the fingertip, the rub both ways
            s.Raw($"<circle cx=\"{F(tx)}\" cy=\"{F(ty)}\" r=\"11\" fill=\"rgba(255,111,189,0.18)\" stroke=\"#ff6fbd\" stroke-width=\"2\"/>");
            HowToArt.Arrow(s, tx - 14, ty - 2, tx - 34, ty - 2, HowToArt.Orange, false, 2.6f);
            HowToArt.Arrow(s, tx + 14, ty - 2, tx + 34, ty - 2, HowToArt.Orange, false, 2.6f);
            HowToArt.Hand(s, tx, ty, 30, -12);
            // the coins on their way, along a curve from the finger up to the plaque's coin (under its number)
            float x0 = tx - 20, y0 = ty - 26, cx = 48, cy = 56, x2 = 43, y2 = 26;
            foreach (var (t, size) in new[] { (0.1f, 17f), (0.45f, 15f), (0.78f, 13f) })
            {
                float u = 1 - t;
                Coin(s, u * u * x0 + 2 * u * t * cx + t * t * x2, u * u * y0 + 2 * u * t * cy + t * t * y2, size);
            }
            Sticker(s, "+5", tx + 30, ty - 44);
        });

        // a tap (+1) on the left, a hold (+2, its ring filling) on the right
        static string TapHoldPic(float w, float h) => Pic(w, h, s =>
        {
            s.Raw("<path d=\"M90 10 L90 110\" stroke=\"#ffffff\" stroke-width=\"2\" stroke-dasharray=\"4 4\" stroke-linecap=\"round\"/>");
            float top = Squishy(s, 45, 112, 54, pose: "press");
            HowToArt.Hand(s, 50, 80, 26, -12, true);
            Sticker(s, "+1", 45, top - 6, 18);
            top = Squishy(s, 135, 112, 54, pose: "squish");
            // the hold: a ring round the fingertip, three quarters filled
            float hx = 140, hy = 80, r = 12;
            s.Raw($"<circle cx=\"{F(hx)}\" cy=\"{F(hy)}\" r=\"{F(r)}\" fill=\"rgba(255,255,255,0.35)\" stroke=\"#ffffff\" stroke-width=\"3.5\"/>");
            s.Raw($"<path d=\"M{F(hx)} {F(hy - r)} A{F(r)} {F(r)} 0 1 1 {F(hx - r)} {F(hy)}\" fill=\"none\" stroke=\"{HowToArt.Orange}\" stroke-width=\"3.5\" stroke-linecap=\"round\"/>");
            HowToArt.Hand(s, hx, hy, 26, -12);
            Sticker(s, "+2", 135, top - 6, 18);
        });

        // two fingers on it, the arrows going round it
        static string TurnPic(float w, float h) => Pic(w, h, s =>
        {
            HowToArt.Arc(s, 150, 40, 32, 46, 20, HowToArt.Orange, false, 2.8f);
            Squishy(s, 90, 110, 66, pose: "turn");
            HowToArt.Arc(s, 34, 96, 148, 90, -18, HowToArt.Orange, false, 2.8f);
            HowToArt.Hand(s, 72, 74, 26, -24, true);
            HowToArt.Hand(s, 110, 74, 26, 6, true);
        });

        // (2D) a boost's button with its TV, and the squishy paying three times the coins
        static string BoostPic(float w, float h) => Pic(w, h, s =>
        {
            // (the button smaller than the game's, right of the picture's number)
            var look = SquishPlayArt.AdLook(SquishPlayArt.AdLabel(1));
            float k = 0.8f, bx = DW - 8 - look.RingW * k, by = 8, sc = k;
            var (ix, iy) = look.IconAt(SquishPlayArt.AdTv);
            s.Raw(HowToArt.Nest(SquishPlayArt.AdButton(look), s.NewId("ad") + "-", bx, by, $"scale({F(sc)})"));
            s.Raw(HowToArt.Nest(SquishPlayArt.Tv(SquishPlayArt.AdTv), s.NewId("tv") + "-", bx + ix * k, by + iy * k, $"scale({F(sc)})"));
            float top = Squishy(s, 76, 114, 52, pose: "press");
            HowToArt.Hand(s, 82, 86, 24, -12, true);
            Coin(s, 120, top + 22, 16); Coin(s, 134, top + 12, 15); Coin(s, 146, top + 26, 14);
            Sticker(s, "+15", 136, top + 46, 17);
        });
    }
}
