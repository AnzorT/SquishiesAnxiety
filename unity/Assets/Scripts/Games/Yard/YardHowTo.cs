// The backyard games' HOW TO PLAY as pictures (2026-12-21, the user: "make the yard how to plays with pictures like the
// park"; 2026-12-22: "use images from the games themselves"): the park's card (Ui/Cards/HowToCard over
// Games/Shared/HowToOverlay), two pages of three pictures each. Each picture is a still of the game itself, cut from a
// round played by tools/unity/yard-test's stills mode (Resources/Yard/howto/<game>-<n>.jpg, 480 x 315), with a few marks
// over it where it needs them: the finger, an arrow, a cracked heart, a chip. The lines say what the old text list said,
// shorter. Every picture is drawn once as its page comes in (OPTIMIZATION.md); its texture is let go with the card
// (Pictures, YardScreen). Plain C#.
using System;
using System.Collections.Generic;
using System.Text;
using SquishSquad.Games.Park;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;

namespace SquishSquad.Games.Yard
{
    public static class YardHowTo
    {
        /// <summary>The yard game `id`'s pages; null for one without pictures.</summary>
        public static HowToStep[][] Pages(string id)
        {
            switch (id)
            {
                case "hoop": return new[]
                {
                    new[] { Step("A target slides across the hoop", id, 1, HoopTarget), Step("Tap when it turns green", id, 2, HoopTap), Step("Every ball in: 1 more basket!", id, 3, HoopSwish) },
                    new[] { Step("A miss: a heart gone", id, 4, HoopMiss), Step("In a row: on fire, and extra coins!", id, 5, HoopFire), Step("Every 3 baskets: a new spot", id, 6, HoopSpot) },
                };
                case "dunk": return new[]
                {
                    new[] { Step("Tap: throw the ball up", id, 1, DunkThrow), Step("Tap again: bounce it higher", id, 2, DunkBounce), Step("Drop it DOWN through the hoop", id, 3, DunkDrop) },
                    new[] { Step("Clean hoops: coins. 3 in a row: x2", id, 4, DunkCoins), Step("Touch the rim: the bounce decides", id, 5, DunkRim), Step("Hoops shrink and turn. 999 is gold!", id, 6, DunkGold) },
                };
                case "climb": return new[]
                {
                    new[] { Step("A target sweeps by the next hoop", id, 1, ClimbTarget), Step("Tap: the ball comes down there", id, 2, ClimbTap), Step("Every hoop: 2 coins", id, 3, ClimbCoins) },
                    new[] { Step("Middle: in! Near the rim: it bounces", id, 4, ClimbRim), Step("The target speeds up as you climb", id, 5, ClimbFast), Step("From 10, hoops slide: aim ahead!", id, 6, ClimbSlide) },
                };
                case "soccer": return new[]
                {
                    new[] { Step("Pull back, like a slingshot", id, 1, KickPull), Step("Further: higher. Sideways: aim", id, 2, KickAim), Step("Let go: run up and kick!", id, 3, KickKick) },
                    new[] { Step("The dotted line shows the way", id, 4, KickPath), Step("Saved or missed: a heart gone", id, 5, KickSaved), Step("Corners and top shots: bonus!", id, 6, KickCorner) },
                };
                case "hop": return new[]
                {
                    new[] { Step("Press the move as the ring closes", id, 1, HopRing), Step("Pink Hop: one square", id, 2, HopHop), Step("Blue Split: the double squares", id, 3, HopSplit) },
                    new[] { Step("Yellow Leap: over the stone", id, 4, HopLeap), Step("In a row: extra coins! A miss: a heart", id, 5, HopMiss), Step("The beat speeds up each lap", id, 6, HopLap) },
                };
                case "tramp": return new[]
                {
                    new[] { Step("Tap just as you land on the mat", id, 1, TrampLand), Step("Good taps: higher, and extra coins!", id, 2, TrampHigh), Step("No tap: the bounces get smaller", id, 3, TrampLow) },
                    new[] { Step("Tap in the air: twirl for coins", id, 4, TrampTwirl), Step("Finish the twirl before you land", id, 5, TrampFinish), Step("No tap or a wobble: a heart", id, 6, TrampMiss) },
                };
                case "slide": return new[]
                {
                    new[] { Step("Slide down the big backyard slide", id, 1, SlideDown), Step("Tap the arrows to change lanes", id, 2, SlideLanes), Step("Splashes and gold arrows: faster!", id, 3, SlideFast) },
                    new[] { Step("Buckets, sand and mud: slower", id, 4, SlideSlow), Step("Wooden bumps hop you over logs", id, 5, SlideBump), Step("Faster: a bigger splash at the end!", id, 6, SlideSplash) },
                };
                case "corn": return new[]
                {
                    new[] { Step("Pull back and let go to toss", id, 1, CornPull), Step("Further: farther. Sideways: aim", id, 2, CornAim), Step("On the board: 2 coins", id, 3, CornBoard) },
                    new[] { Step("In the hole: 6 coins!", id, 4, CornHole), Step("8 bags a round", id, 5, CornBags), Step("Watch the wind flag!", id, 6, CornWind) },
                };
                case "pong": return new[]
                {
                    new[] { Step("Slide your finger: run left and right", id, 1, PongRun), Step("Your squishy swings by itself", id, 2, PongSwing), Step("Hit with the edge to angle it", id, 3, PongEdge) },
                    new[] { Step("Miss the ball: they score", id, 4, PongMiss), Step("First to 7 wins!", id, 5, PongWin), Step("Long rallies pay extra coins", id, 6, PongRally) },
                };
            }
            return null;
        }

        /// <summary>The pictures game `id`'s pages draw (Resources paths): let go with the card.</summary>
        public static IEnumerable<string> Pictures(string id) { for (int n = 1; n <= 6; n++) yield return Still(id, n); }

        /// <summary>A still's picture: Resources/Yard/howto/&lt;game&gt;-&lt;n&gt;.</summary>
        public static string Still(string id, int n) => "Yard/howto/" + id + "-" + n;

        // every picture is the still filling a 180 x 118 box (its own shape), scaled to cover the card's picture and
        // centred; the marks are drawn in that box, over the still
        const float DW = 180, DH = 118;
        static string F(double v) => UiSvg.F(v);

        static HowToStep Step(string text, string id, int n, Action<UiSvg> marks) =>
            new HowToStep(text, (w, h) => Shot(w, h, Still(id, n), marks));

        static string Shot(float w, float h, string still, Action<UiSvg> marks)
        {
            var s = new UiSvg(w, h);
            var d = new UiSvg(DW, DH);
            d.Image(still, 0, 0, DW, DH, "none", 1);
            marks?.Invoke(d);
            float k = Math.Max(w / DW, h / DH);
            s.Raw(HowToArt.Nest(d.Markup, "d", (w - DW * k) / 2, (h - DH * k) / 2, $"scale({F(k)})"));
            return s.Markup;
        }

        // ---- the marks ---------------------------------------------------------------------------------------------------
        /// <summary>Two little arrows either side of (x, y): it slides to and fro.</summary>
        static void ToAndFro(UiSvg s, float x, float y, float gap, string color = HowToArt.Orange)
        {
            HowToArt.Arrow(s, x - gap, y, x - gap - 14, y, color, false, 2.4f);
            HowToArt.Arrow(s, x + gap, y, x + gap + 14, y, color, false, 2.4f);
        }

        /// <summary>The finger pulling back from (x0, y0) to (x1, y1): a dashed band, the finger at its end.</summary>
        static void Pull(UiSvg s, float x0, float y0, float x1, float y1)
        {
            s.Raw($"<path d=\"M{F(x0)} {F(y0)}L{F(x1)} {F(y1)}\" stroke=\"#ffffff\" stroke-width=\"4\" stroke-linecap=\"round\"/>");
            s.Raw($"<path d=\"M{F(x0)} {F(y0)}L{F(x1)} {F(y1)}\" stroke=\"{HowToArt.Brown}\" stroke-width=\"1.8\" stroke-dasharray=\"4 3\" stroke-linecap=\"round\"/>");
            HowToArt.Hand(s, x1, y1, 26, -8);
        }

        /// <summary>A music note at (x, y).</summary>
        static void Note(UiSvg s, float x, float y)
        {
            s.Raw($"<path d=\"M{F(x + 4)} {F(y + 8)}V{F(y - 6)}l8 -3v12\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"4\"/>");
            s.Raw($"<path d=\"M{F(x + 4)} {F(y + 8)}V{F(y - 6)}l8 -3v12\" fill=\"none\" stroke=\"{HowToArt.Brown}\" stroke-width=\"1.8\"/>");
            s.Raw($"<ellipse cx=\"{F(x + 1.5)}\" cy=\"{F(y + 8.5)}\" rx=\"3.4\" ry=\"2.6\" fill=\"{HowToArt.Brown}\" stroke=\"#ffffff\" stroke-width=\"1\"/><ellipse cx=\"{F(x + 9.5)}\" cy=\"{F(y + 5.5)}\" rx=\"3.4\" ry=\"2.6\" fill=\"{HowToArt.Brown}\" stroke=\"#ffffff\" stroke-width=\"1\"/>");
        }

        /// <summary>A round arrow button at (x, y), pointing left or right (Slide &amp; Splash's lane buttons).</summary>
        static void ArrowBtn(UiSvg s, float x, float y, bool right)
        {
            s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y + 1.4)}\" r=\"10\" fill=\"#a8501a\"/><circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"10\" fill=\"{HowToArt.Orange}\" stroke=\"#ffffff\" stroke-width=\"1.6\"/>");
            float d = right ? 1 : -1;
            s.Raw($"<path d=\"M{F(x - 2.5 * d)} {F(y - 4.5)}L{F(x + 2.5 * d)} {F(y)}L{F(x - 2.5 * d)} {F(y + 4.5)}\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.6\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
        }

        /// <summary>A scoreboard "a : b" centred on (x, y).</summary>
        static void Score(UiSvg s, float x, float y, string text)
        {
            s.Box(x - 28, y - 11, 56, 22, new BoxStyle { Background = "#3a2a1a", Radius = 5, BorderWidth = 1.6f, BorderColor = "#ffffff" });
            var t = CardArt.Style(CardArt.Display, 14, "#ffd23a");
            s.Text(text, x - 28, y - UiSvg.LineBox(t) / 2, t, 56, 0.5f);
        }

        static void Lost(UiSvg s, float x, float y) => ParkHowTo.Heart(s, x, y, 22, true);

        // ---- Hoop Shot (the hoop on the drive, the cat under it) ---------------------------------------------------------
        static void HoopTarget(UiSvg s) => ToAndFro(s, 80, 21, 9);
        static void HoopTap(UiSvg s) { HowToArt.Badge(s, 106, 12, true, 6); HowToArt.Hand(s, 128, 42, 28, -10, true); }
        static void HoopSwish(UiSvg s) { HowToArt.Chip(s, 140, 14, "+1", 10, HowToArt.Green); HowToArt.Sparkle(s, 112, 36, 5); HowToArt.Sparkle(s, 68, 30, 4); }
        static void HoopMiss(UiSvg s) { HowToArt.Badge(s, 132, 70, false, 7); Lost(s, 158, 92); }
        static void HoopFire(UiSvg s) { HowToArt.Chip(s, 140, 16, "ON FIRE!", 11, "#ff5a1f"); ParkHowTo.Coins(s, 140, 44, 8); HowToArt.Sparkle(s, 100, 46, 5); HowToArt.Sparkle(s, 78, 56, 4); }
        static void HoopSpot(UiSvg s)
        {
            HowToArt.Arrow(s, 106, 104, 150, 104, HowToArt.Orange, true, 2.6f);
            HowToArt.Chip(s, 140, 16, "3 BASKETS", 10, HowToArt.Green);
        }

        // ---- Bounce Dunk (the hoops on the pavement, passing by) ---------------------------------------------------------
        static void DunkThrow(UiSvg s) { HowToArt.Arrow(s, 70, 72, 72, 22, HowToArt.Orange, false, 2.6f); HowToArt.Hand(s, 104, 58, 28, -10, true); }
        static void DunkBounce(UiSvg s) { HowToArt.Arc(s, 30, 62, 58, 26, 14, HowToArt.Orange, true, 2.4f); HowToArt.Hand(s, 150, 84, 28, -10, true); }
        static void DunkDrop(UiSvg s) { HowToArt.Arrow(s, 82, 28, 82, 50, HowToArt.Green, false, 2.6f); HowToArt.Badge(s, 104, 36, true, 7); }
        static void DunkCoins(UiSvg s) { ParkHowTo.Coins(s, 140, 22, 7); HowToArt.Chip(s, 165, 10, "x2", 12, "#c02bd9"); }
        static void DunkRim(UiSvg s) { ParkHowTo.Bubble(s, 96, 18, "?"); HowToArt.Sparkle(s, 62, 58, 5, "#ffffff"); }
        static void DunkGold(UiSvg s) { HowToArt.Chip(s, 64, 12, "HOOP 999", 10, "#e09a12"); HowToArt.Sparkle(s, 100, 30, 5); HowToArt.Sparkle(s, 30, 34, 5); }

        // ---- Hoop Climb (the house's wall of hoops) ----------------------------------------------------------------------
        static void ClimbTarget(UiSvg s) => ToAndFro(s, 48, 64, 9);
        static void ClimbTap(UiSvg s) { HowToArt.Arc(s, 76, 50, 50, 60, 12, HowToArt.Orange, true, 2.2f); HowToArt.Hand(s, 112, 96, 26, -10, true); }
        static void ClimbCoins(UiSvg s) { ParkHowTo.Coins(s, 112, 46, 8); HowToArt.Chip(s, 112, 66, "+2", 12, "#e09a12"); }
        static void ClimbRim(UiSvg s) { HowToArt.Arc(s, 124, 50, 150, 40, 10, "#2f8ff0", true, 2.2f); HowToArt.Sparkle(s, 118, 60, 4, "#ffffff"); }
        static void ClimbFast(UiSvg s) => HowToArt.Lines(s, 138, 35, 180, 14, 3, "#ffffff", 5);
        static void ClimbSlide(UiSvg s) { HowToArt.Arrow(s, 116, 58, 146, 58, HowToArt.Orange, true, 2.4f); HowToArt.Chip(s, 140, 14, "FROM 10", 10, "#2f8ff0"); }

        // ---- Penalty Kick (the goal, the keeper, the cat behind the ball) ------------------------------------------------
        static void KickPull(UiSvg s) => Pull(s, 103, 98, 116, 110);
        static void KickAim(UiSvg s)
        {
            HowToArt.Arrow(s, 103, 90, 103, 62, "#2f8ff0", false, 2.6f);
            HowToArt.Arrow(s, 99, 94, 80, 84, HowToArt.Orange, false, 2.4f);
            HowToArt.Arrow(s, 107, 94, 126, 84, HowToArt.Orange, false, 2.4f);
        }
        static void KickKick(UiSvg s) { HowToArt.Lines(s, 112, 76, 260, 10, 3, "#ffffff", 4); HowToArt.Puff(s, 106, 102, 5); }
        static void KickPath(UiSvg s) => HowToArt.Hand(s, 114, 104, 24, -8);
        static void KickSaved(UiSvg s) { HowToArt.Badge(s, 132, 38, false, 7); Lost(s, 156, 64); }
        static void KickCorner(UiSvg s) { HowToArt.Chip(s, 140, 24, "BONUS!", 11, "#c02bd9"); HowToArt.Sparkle(s, 74, 32, 5); HowToArt.Sparkle(s, 90, 46, 4); }

        // ---- Hopscotch (the squares on the path, the ring over the next one) ---------------------------------------------
        const string Pink = "#ff5cc6", Blue = "#2f8ff0", Yellow = "#e8b10c";
        static void HopRing(UiSvg s) => HowToArt.Hand(s, 126, 44, 28, -10, true);
        static void HopHop(UiSvg s) => HowToArt.Arc(s, 108, 96, 100, 58, 10, Pink, true, 2.4f);
        static void HopSplit(UiSvg s) { HowToArt.Arrow(s, 84, 62, 68, 62, Blue, false, 2.4f); HowToArt.Arrow(s, 98, 62, 114, 62, Blue, false, 2.4f); }
        static void HopLeap(UiSvg s) { HowToArt.Arc(s, 74, 100, 104, 46, 22, Yellow, true, 2.4f); HowToArt.Chip(s, 140, 20, "LEAP", 11, Yellow); }
        static void HopMiss(UiSvg s) { Lost(s, 130, 30); HowToArt.Badge(s, 150, 18, false, 6); }
        static void HopLap(UiSvg s) { HowToArt.Chip(s, 146, 18, "LAP 2", 11, HowToArt.Orange); Note(s, 28, 28); Note(s, 44, 50); Note(s, 140, 52); }

        // ---- Bounce Up (the trampoline, the cat in the air) --------------------------------------------------------------
        static void TrampLand(UiSvg s) { HowToArt.Hand(s, 138, 40, 28, -10, true); HowToArt.Badge(s, 60, 26, true, 7); }
        static void TrampHigh(UiSvg s) => HowToArt.Arrow(s, 132, 96, 132, 24, HowToArt.Green, false, 2.8f);
        static void TrampLow(UiSvg s) => HowToArt.Arrow(s, 140, 24, 140, 76, HowToArt.Red, false, 2.8f);
        static void TrampTwirl(UiSvg s)
        {
            s.Raw($"<ellipse cx=\"90\" cy=\"66\" rx=\"22\" ry=\"7\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"4\"/>");
            s.Raw($"<ellipse cx=\"90\" cy=\"66\" rx=\"22\" ry=\"7\" fill=\"none\" stroke=\"{HowToArt.Orange}\" stroke-width=\"2.2\" stroke-dasharray=\"4 3\"/>");
            HowToArt.Chip(s, 140, 18, "TWIRL!", 11, "#c02bd9");
            HowToArt.Hand(s, 150, 50, 26, -10, true);
        }
        static void TrampFinish(UiSvg s) { HowToArt.Arrow(s, 112, 50, 112, 82, HowToArt.Orange, true, 2.4f); HowToArt.Badge(s, 130, 30, true, 7); }
        static void TrampMiss(UiSvg s) { Lost(s, 140, 30); HowToArt.Badge(s, 160, 18, false, 6); }

        // ---- Slide & Splash (the slide's run, and the pool at its end) ---------------------------------------------------
        static void SlideDown(UiSvg s) => HowToArt.Arrow(s, 90, 50, 150, 86, HowToArt.Orange, true, 2.6f);
        static void SlideLanes(UiSvg s) { ArrowBtn(s, 18, 100, false); ArrowBtn(s, 162, 100, true); HowToArt.Hand(s, 164, 104, 24, -10, true); }
        static void SlideFast(UiSvg s) { HowToArt.Lines(s, 22, 40, 200, 12, 3, "#ffffff", 5); HowToArt.Sparkle(s, 130, 40, 5); }
        static void SlideSlow(UiSvg s) { HowToArt.Badge(s, 110, 52, false, 7); HowToArt.Arrow(s, 52, 50, 76, 60, HowToArt.Red, true, 2.2f); }
        static void SlideBump(UiSvg s) => HowToArt.Arc(s, 56, 30, 112, 62, 16, HowToArt.Orange, true, 2.4f);
        static void SlideSplash(UiSvg s) => HowToArt.Chip(s, 150, 16, "SPLASH!", 11, "#2f8ff0");

        // ---- Cornhole (the board down the lawn, the flag by it) ----------------------------------------------------------
        static void CornPull(UiSvg s) => Pull(s, 71, 79, 56, 100);
        static void CornAim(UiSvg s)
        {
            HowToArt.Arrow(s, 76, 74, 92, 48, HowToArt.Green, false, 2.6f);
            HowToArt.Arrow(s, 70, 80, 50, 70, HowToArt.Orange, false, 2.4f);
            HowToArt.Arrow(s, 74, 80, 94, 72, HowToArt.Orange, false, 2.4f);
        }
        static void CornBoard(UiSvg s) => HowToArt.Chip(s, 92, 44, "+2", 13, HowToArt.Orange);
        static void CornHole(UiSvg s) { HowToArt.Arrow(s, 74, 30, 88, 52, HowToArt.Green, true, 2.4f); HowToArt.Chip(s, 122, 30, "+6", 13, HowToArt.Green); }
        static void CornBags(UiSvg s) => HowToArt.Chip(s, 136, 40, "8 BAGS", 11, HowToArt.Orange);
        static void CornWind(UiSvg s) { HowToArt.Lines(s, 150, 34, 180, 14, 3, "#ffffff", 6); HowToArt.Arrow(s, 160, 52, 132, 52, "#2f8ff0", true, 2.2f); }

        // ---- Ping-Pong (the table on the patio, the dog across it) -------------------------------------------------------
        static void PongRun(UiSvg s)
        {
            HowToArt.Hand(s, 58, 104, 26, -10);
            HowToArt.Arrow(s, 50, 96, 28, 96, "#2f8ff0", false, 2.4f);
            HowToArt.Arrow(s, 66, 96, 88, 96, "#2f8ff0", false, 2.4f);
        }
        static void PongSwing(UiSvg s) => HowToArt.Lines(s, 30, 88, 200, 10, 3, "#ffffff", 4);
        static void PongEdge(UiSvg s) => HowToArt.Arrow(s, 112, 78, 140, 48, "#2f8ff0", true, 2.4f);
        static void PongMiss(UiSvg s) { ParkHowTo.Bubble(s, 118, 30, "+1"); HowToArt.Badge(s, 160, 64, false, 7); }
        static void PongWin(UiSvg s) { Score(s, 90, 14, "7 : 4"); HowToArt.Star(s, 52, 16, 14); HowToArt.Star(s, 128, 16, 14); }
        static void PongRally(UiSvg s)
        {
            HowToArt.Arc(s, 138, 80, 98, 46, 14, "#ffffff", true, 1.8f);
            HowToArt.Arc(s, 98, 52, 134, 86, 4, "#ffffff", true, 1.8f);
            HowToArt.Chip(s, 60, 22, "RALLY!", 11, "#c02bd9");
        }
    }
}
