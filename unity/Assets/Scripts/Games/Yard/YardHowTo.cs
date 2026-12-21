// The backyard games' HOW TO PLAY as pictures (2026-12-21, the user: "make the yard how to plays with pictures like the
// park"): the park's card (Ui/Cards/HowToCard over Games/Shared/HowToOverlay), two pages of three small scenes each, in the
// yard (sky, fence, grass), the squishies the rig's own poses (Resources/HowTo/poses), the park pictures' hearts, coins and
// tears (ParkHowTo). A heart lost is a squishy in tears, a reward a happy one. The lines say what the old text list said,
// shorter. Every picture is drawn once as its page comes in (OPTIMIZATION.md). Plain C#.
using System;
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
                    new[] { new HowToStep("A target slides across the hoop", HoopTarget), new HowToStep("Tap when it turns green", HoopTap), new HowToStep("Swish: 3. Rim or board: 2", HoopSwish) },
                    new[] { new HowToStep("A miss: a heart gone", HoopMiss), new HowToStep("3 in a row: you're on fire!", HoopFire), new HowToStep("Every 3 baskets: a new spot", HoopSpot) },
                };
                case "dunk": return new[]
                {
                    new[] { new HowToStep("Tap: throw the ball up", DunkThrow), new HowToStep("Tap again: bounce it higher", DunkBounce), new HowToStep("Drop it DOWN through the hoop", DunkDrop) },
                    new[] { new HowToStep("Clean hoops: coins. 3 in a row: x2", DunkCoins), new HowToStep("Touch the rim: the bounce decides", DunkRim), new HowToStep("Hoops shrink and turn. 999 is gold!", DunkGold) },
                };
                case "climb": return new[]
                {
                    new[] { new HowToStep("A target sweeps by the next hoop", ClimbTarget), new HowToStep("Tap: the ball comes down there", ClimbTap), new HowToStep("Every hoop: 2 coins", ClimbCoins) },
                    new[] { new HowToStep("Middle: swish. Near the rim: it bounces", ClimbRim), new HowToStep("The target speeds up as you climb", ClimbFast), new HowToStep("From 10, hoops slide: aim ahead!", ClimbSlide) },
                };
                case "soccer": return new[]
                {
                    new[] { new HowToStep("Pull back, like a slingshot", KickPull), new HowToStep("Further: higher. Sideways: aim", KickAim), new HowToStep("Let go: run up and kick!", KickKick) },
                    new[] { new HowToStep("The dotted line shows the way", KickPath), new HowToStep("Saved or missed: a heart gone", KickSaved), new HowToStep("Corners and top shots: bonus!", KickCorner) },
                };
                case "hop": return new[]
                {
                    new[] { new HowToStep("Press the move as the ring closes", HopRing), new HowToStep("Pink Hop: one square", HopHop), new HowToStep("Blue Split: the double squares", HopSplit) },
                    new[] { new HowToStep("Yellow Leap: over the stone", HopLeap), new HowToStep("Wrong move: a heart gone", HopMiss), new HowToStep("The beat speeds up each lap", HopLap) },
                };
                case "tramp": return new[]
                {
                    new[] { new HowToStep("Tap just as you land on the mat", TrampLand), new HowToStep("Good taps: higher bounces", TrampHigh), new HowToStep("No tap: the bounces get smaller", TrampLow) },
                    new[] { new HowToStep("Tap in the air: twirl for points", TrampTwirl), new HowToStep("Finish the twirl before you land", TrampFinish), new HowToStep("No tap or a wobble: a heart", TrampMiss) },
                };
                case "slide": return new[]
                {
                    new[] { new HowToStep("Slide down the big backyard slide", SlideDown), new HowToStep("Tap the arrows to change lanes", SlideLanes), new HowToStep("Splashes and gold arrows: faster!", SlideFast) },
                    new[] { new HowToStep("Buckets, sand and mud: slower", SlideSlow), new HowToStep("Wooden bumps hop you over logs", SlideBump), new HowToStep("Faster: a bigger splash at the end!", SlideSplash) },
                };
                case "corn": return new[]
                {
                    new[] { new HowToStep("Pull back and let go to toss", CornPull), new HowToStep("Further: farther. Sideways: aim", CornAim), new HowToStep("On the board: 1 point", CornBoard) },
                    new[] { new HowToStep("In the hole: 3 points!", CornHole), new HowToStep("8 bags a round", CornBags), new HowToStep("Watch the wind flag!", CornWind) },
                };
                case "pong": return new[]
                {
                    new[] { new HowToStep("Slide your finger: run left and right", PongRun), new HowToStep("Your squishy swings by itself", PongSwing), new HowToStep("Hit with the edge to angle it", PongEdge) },
                    new[] { new HowToStep("Miss the ball: they score", PongMiss), new HowToStep("First to 7 wins!", PongWin), new HowToStep("Long rallies score extra", PongRally) },
                };
            }
            return null;
        }

        // every picture is drawn in this box (the grass from Floor down), then fitted to the card's
        const float DW = 180, DH = 118, Floor = 100;
        static string F(double v) => UiSvg.F(v);
        const string Me = "mittens";   // (the player: the yard's own cat)

        // ---- the yard ------------------------------------------------------------------------------------------------------
        /// <summary>A yard scene: the sky, the fence (unless `fence` is false), the grass from `floor` down.</summary>
        static string Yard(float w, float h, Action<UiSvg> draw, bool fence = true, float floor = Floor) =>
            HowToArt.Fit(w, h, DW, DH, s => HowToArt.Bg(s, "#bfe6ff", "#eaf8ff"), s =>
            {
                if (fence) Fence(s, floor - 30, floor);
                var id = s.NewId("gr");
                s.Def($"<linearGradient id=\"{id}\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#7cc96b\"/><stop offset=\"1\" stop-color=\"#4f9e43\"/></linearGradient>");
                s.Raw($"<rect x=\"-60\" y=\"{F(floor)}\" width=\"{F(DW + 120)}\" height=\"80\" fill=\"url(#{id})\"/>");
                s.Raw($"<rect x=\"-60\" y=\"{F(floor - 1.5)}\" width=\"{F(DW + 120)}\" height=\"2.5\" fill=\"#ffffff\" fill-opacity=\"0.45\"/>");
                draw(s);
            });

        /// <summary>The yard's picket fence from `top` to `bottom`, past the box's edges.</summary>
        static void Fence(UiSvg s, float top, float bottom)
        {
            var d = new StringBuilder();
            for (float x = -54; x < DW + 54; x += 13) d.Append($"M{F(x)} {F(bottom)}V{F(top + 4)}l4.5 -4.5l4.5 4.5V{F(bottom)}z");
            s.Raw($"<rect x=\"-60\" y=\"{F(top + 8)}\" width=\"{F(DW + 120)}\" height=\"4\" fill=\"#d9b98a\"/>");
            s.Raw($"<rect x=\"-60\" y=\"{F(bottom - 10)}\" width=\"{F(DW + 120)}\" height=\"4\" fill=\"#d9b98a\"/>");
            s.Raw($"<path d=\"{d}\" fill=\"#f6e6c8\" stroke=\"#c9a27a\" stroke-width=\"1\"/>");
        }

        // ---- the little things -----------------------------------------------------------------------------------------------
        /// <summary>A basketball `r` round at (x, y); `fire`: flames behind it.</summary>
        static void Ball(UiSvg s, float x, float y, float r, bool fire = false, string fill = "#ff8a3d")
        {
            if (fire)
            {
                s.Raw($"<path d=\"M{F(x - r)} {F(y)} Q{F(x - r * 1.6)} {F(y + r * 1.8)} {F(x - r * 0.2)} {F(y + r * 2.6)} Q{F(x + r * 0.1)} {F(y + r * 1.6)} {F(x + r * 0.6)} {F(y + r * 2.9)} Q{F(x + r * 1.7)} {F(y + r * 1.4)} {F(x + r)} {F(y)}z\" fill=\"#ff5a1f\" stroke=\"#ffffff\" stroke-width=\"1.2\"/>");
                s.Raw($"<path d=\"M{F(x - r * 0.6)} {F(y)} Q{F(x - r * 0.8)} {F(y + r * 1.4)} {F(x)} {F(y + r * 1.9)} Q{F(x + r * 0.9)} {F(y + r * 1.2)} {F(x + r * 0.6)} {F(y)}z\" fill=\"#ffd23a\"/>");
            }
            s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r)}\" fill=\"{fill}\" stroke=\"#8a3f12\" stroke-width=\"1.2\"/>");
            s.Raw($"<path d=\"M{F(x - r)} {F(y)}H{F(x + r)}M{F(x)} {F(y - r)}V{F(y + r)}M{F(x - r * 0.7)} {F(y - r * 0.7)}Q{F(x - r * 0.1)} {F(y)} {F(x - r * 0.7)} {F(y + r * 0.7)}M{F(x + r * 0.7)} {F(y - r * 0.7)}Q{F(x + r * 0.1)} {F(y)} {F(x + r * 0.7)} {F(y + r * 0.7)}\" fill=\"none\" stroke=\"#8a3f12\" stroke-width=\"0.9\"/>");
            s.Raw($"<ellipse cx=\"{F(x - r * 0.35)}\" cy=\"{F(y - r * 0.4)}\" rx=\"{F(r * 0.3)}\" ry=\"{F(r * 0.18)}\" fill=\"#ffffff\" fill-opacity=\"0.55\"/>");
        }

        /// <summary>A football `r` round at (x, y).</summary>
        static void Football(UiSvg s, float x, float y, float r)
        {
            s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r)}\" fill=\"#ffffff\" stroke=\"#3a3a4a\" stroke-width=\"1.2\"/>");
            s.Raw($"<path d=\"M{F(x)} {F(y - r * 0.42)} l{F(r * 0.4)} {F(r * 0.3)} l{F(-r * 0.15)} {F(r * 0.47)} h{F(-r * 0.5)} l{F(-r * 0.15)} {F(-r * 0.47)}z\" fill=\"#3a3a4a\"/>");
            foreach (var (dx, dy) in new[] { (0f, -1f), (0.95f, -0.3f), (0.6f, 0.8f), (-0.6f, 0.8f), (-0.95f, -0.3f) })
                s.Raw($"<circle cx=\"{F(x + dx * r * 0.92)}\" cy=\"{F(y + dy * r * 0.92)}\" r=\"{F(r * 0.22)}\" fill=\"#3a3a4a\"/>");
        }

        /// <summary>A hoop: its board and pole, the rim's middle at (x, y), `w` across; `gold`: Hoop 999's. `pole`: down to the grass.</summary>
        static void Hoop(UiSvg s, float x, float y, float w, bool gold = false, bool pole = true, float floor = Floor)
        {
            float bw = w * 1.5f, bh = w * 0.95f, by = y - bh * 0.85f;
            if (pole) s.Box(x - 2.5f, y, 5, floor - y, new BoxStyle { Gradient = new[] { "#9aa3b5", "#6c7489" }, Radius = 2 });
            s.Box(x - bw / 2, by, bw, bh, new BoxStyle { Background = gold ? "#fff3c4" : "#ffffff", Radius = 3, BorderWidth = 1.6f, BorderColor = "#6c7489" });
            s.Raw($"<rect x=\"{F(x - w * 0.36)}\" y=\"{F(by + bh * 0.38)}\" width=\"{F(w * 0.72)}\" height=\"{F(bh * 0.5)}\" fill=\"none\" stroke=\"{(gold ? "#e0a812" : "#e5394d")}\" stroke-width=\"1.6\"/>");
            // the net: lines from the rim down, narrowing
            var d = new StringBuilder();
            float nh = w * 0.7f;
            for (int i = 0; i <= 4; i++) { float t = i / 4f, x0 = x - w / 2 + t * w, x1 = x - w * 0.3f + t * w * 0.6f; d.Append($"M{F(x0)} {F(y)}L{F(x1)} {F(y + nh)}"); }
            d.Append($"M{F(x - w * 0.42)} {F(y + nh * 0.45)}H{F(x + w * 0.42)}M{F(x - w * 0.32)} {F(y + nh * 0.9)}H{F(x + w * 0.32)}");
            s.Raw($"<path d=\"{d}\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.1\" stroke-opacity=\"0.95\"/>");
            s.Raw($"<ellipse cx=\"{F(x)}\" cy=\"{F(y)}\" rx=\"{F(w / 2)}\" ry=\"{F(w * 0.13)}\" fill=\"none\" stroke=\"{(gold ? "#e0a812" : "#e5394d")}\" stroke-width=\"2.4\"/>");
        }

        /// <summary>A target `r` round at (x, y): red and white rings, or green ones when a shot would go in.</summary>
        static void Target(UiSvg s, float x, float y, float r, bool green = false)
        {
            string c = green ? HowToArt.Green : HowToArt.Red;
            s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r)}\" fill=\"{c}\" stroke=\"#ffffff\" stroke-width=\"1.4\"/>");
            s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r * 0.62)}\" fill=\"#ffffff\"/>");
            s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r * 0.3)}\" fill=\"{c}\"/>");
        }

        /// <summary>Two little arrows either side of (x, y): it slides to and fro.</summary>
        static void ToAndFro(UiSvg s, float x, float y, float gap, string color = HowToArt.Orange)
        {
            HowToArt.Arrow(s, x - gap, y, x - gap - 14, y, color, false, 2.4f);
            HowToArt.Arrow(s, x + gap, y, x + gap + 14, y, color, false, 2.4f);
        }

        /// <summary>The finger pulling back from (x0, y0) to (x1, y1): a dashed rubber band, the finger at the end.</summary>
        static void Pull(UiSvg s, float x0, float y0, float x1, float y1)
        {
            s.Raw($"<path d=\"M{F(x0)} {F(y0)}L{F(x1)} {F(y1)}\" stroke=\"#ffffff\" stroke-width=\"4\" stroke-linecap=\"round\"/>");
            s.Raw($"<path d=\"M{F(x0)} {F(y0)}L{F(x1)} {F(y1)}\" stroke=\"{HowToArt.Brown}\" stroke-width=\"1.8\" stroke-dasharray=\"4 3\" stroke-linecap=\"round\"/>");
            HowToArt.Hand(s, x1, y1, 26, -8);
        }

        /// <summary>A dotted path from (x0, y0) bowed up by `lift` to (x1, y1): where the ball will go.</summary>
        static void Dots(UiSvg s, float x0, float y0, float x1, float y1, float lift, int n = 9)
        {
            float cx = (x0 + x1) / 2, cy = Math.Min(y0, y1) - lift;
            for (int i = 1; i <= n; i++)
            {
                float t = i / (float)(n + 1), u = 1 - t;
                float x = u * u * x0 + 2 * u * t * cx + t * t * x1, y = u * u * y0 + 2 * u * t * cy + t * t * y1;
                s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"2.2\" fill=\"#ffffff\" stroke=\"{HowToArt.Brown}\" stroke-width=\"0.8\"/>");
            }
        }

        /// <summary>A crier at (x, Floor) with its tears, and the cracked heart at (hx, hy).</summary>
        static void Lost(UiSvg s, string pose, float x, float w, float hx, float hy, float floor = Floor)
        {
            float top = HowToArt.Pose(s, pose, x, floor, w);
            ParkHowTo.Tears(s, x, top + w * 0.45f, w * 0.38f);
            ParkHowTo.Heart(s, hx, hy, 24, true);
        }

        // ---- Hoop Shot -------------------------------------------------------------------------------------------------------
        static string HoopTarget(float w, float h) => Yard(w, h, s =>
        {
            Hoop(s, 120, 44, 34);
            Target(s, 112, 44, 9);
            ToAndFro(s, 112, 44, 12);
            HowToArt.Pose(s, Me + "-happy", 42, Floor, 34);
            Ball(s, 60, 72, 7);
        });
        static string HoopTap(float w, float h) => Yard(w, h, s =>
        {
            Hoop(s, 120, 44, 34);
            Target(s, 120, 44, 9, true);
            HowToArt.Badge(s, 140, 26, true, 7);
            HowToArt.Pose(s, Me + "-press", 42, Floor, 34);
            HowToArt.Hand(s, 72, 66, 28, -10, true);
        });
        static string HoopSwish(float w, float h) => Yard(w, h, s =>
        {
            Hoop(s, 110, 44, 34);
            Ball(s, 110, 56, 8);
            HowToArt.Lines(s, 110, 28, 90, 10, 3, "#ffffff", 5);
            HowToArt.Chip(s, 110, 16, "SWISH +3", 11, HowToArt.Green);
            HowToArt.Pose(s, Me + "-joy", 40, Floor, 32);
            HowToArt.Sparkle(s, 146, 60, 5); HowToArt.Sparkle(s, 76, 44, 4);
        });
        static string HoopMiss(float w, float h) => Yard(w, h, s =>
        {
            Hoop(s, 128, 44, 30);
            Ball(s, 156, 84, 7);
            HowToArt.Badge(s, 150, 22, false, 7);
            Lost(s, "frybo-cry", 64, 36, 28, 30);
        });
        static string HoopFire(float w, float h) => Yard(w, h, s =>
        {
            Hoop(s, 126, 44, 32);
            Ball(s, 96, 30, 8, true);
            HowToArt.Arc(s, 58, 62, 116, 36, 24, HowToArt.Orange, true, 2.4f);
            HowToArt.Pose(s, Me + "-starjump", 40, Floor, 32);
            HowToArt.Chip(s, 52, 16, "ON FIRE!", 11, "#ff5a1f");
        });
        static string HoopSpot(float w, float h) => Yard(w, h, s =>
        {
            Hoop(s, 140, 44, 28);
            HowToArt.Pose(s, Me + "-step", 82, Floor, 30, 0, true, 1);
            HowToArt.Pose(s, Me + "-happy", 36, Floor, 30, 0, true, 0.4f);
            HowToArt.Arrow(s, 46, 108, 76, 108, HowToArt.Orange, true, 2.4f);
            for (int i = 0; i < 3; i++) Ball(s, 20 + i * 14, 18, 5);
            HowToArt.Badge(s, 64, 18, true, 6);
        });

        // ---- Bounce Dunk -----------------------------------------------------------------------------------------------------
        static string DunkThrow(float w, float h) => Yard(w, h, s =>
        {
            Hoop(s, 140, 56, 28);
            HowToArt.Pose(s, Me + "-starjump", 60, Floor, 34);
            Ball(s, 60, 22, 7);
            HowToArt.Arrow(s, 60, 52, 60, 34, HowToArt.Orange, false, 2.6f);
            HowToArt.Hand(s, 100, 44, 28, -10, true);
        });
        static string DunkBounce(float w, float h) => Yard(w, h, s =>
        {
            Hoop(s, 140, 56, 28);
            HowToArt.Pose(s, Me + "-happy", 40, Floor, 30);
            Ball(s, 96, 18, 7);
            HowToArt.Arc(s, 60, 50, 92, 26, 12, HowToArt.Orange, true, 2.4f);
            HowToArt.Hand(s, 14, 40, 26, -10, true);
        });
        static string DunkDrop(float w, float h) => Yard(w, h, s =>
        {
            Hoop(s, 104, 60, 34);
            Ball(s, 104, 20, 8);
            HowToArt.Arrow(s, 104, 30, 104, 50, HowToArt.Green, false, 2.6f);
            HowToArt.Pose(s, Me + "-happy", 40, Floor, 30);
            HowToArt.Badge(s, 132, 24, true, 7);
        });
        static string DunkCoins(float w, float h) => Yard(w, h, s =>
        {
            Hoop(s, 54, 50, 30);
            Ball(s, 54, 62, 7);
            ParkHowTo.Coins(s, 112, 36, 9);
            HowToArt.Chip(s, 150, 22, "x2", 13, "#c02bd9");
            HowToArt.Pose(s, Me + "-joy", 128, Floor, 28);
        });
        static string DunkRim(float w, float h) => Yard(w, h, s =>
        {
            Hoop(s, 100, 54, 36);
            Ball(s, 84, 46, 8);
            HowToArt.Sparkle(s, 80, 58, 5, "#ffffff");
            HowToArt.Arc(s, 90, 40, 120, 30, 14, "#2f8ff0", true, 2.2f);
            HowToArt.Arc(s, 80, 40, 64, 70, 10, "#2f8ff0", true, 2.2f);
            ParkHowTo.Bubble(s, 144, 22, "?");
        });
        static string DunkGold(float w, float h) => Yard(w, h, s =>
        {
            Hoop(s, 112, 50, 36, true);
            HowToArt.Chip(s, 112, 14, "HOOP 999", 11, "#e09a12");
            HowToArt.Sparkle(s, 80, 34, 6); HowToArt.Sparkle(s, 148, 40, 6); HowToArt.Sparkle(s, 140, 74, 4);
            HowToArt.Pose(s, Me + "-joy", 42, Floor, 32);
        });

        // ---- Hoop Climb ------------------------------------------------------------------------------------------------------
        // the climbing wall: hoops one over another on the house's wall
        static void Wall(UiSvg s, float x, float w)
        {
            s.Box(x, -10, w, Floor + 10, new BoxStyle { Gradient = new[] { "#e7c79c", "#c9a070" }, BorderWidth = 1.4f, BorderColor = "#a37a4c" });
            var d = new StringBuilder();
            for (float y = 4; y < Floor; y += 10) d.Append($"M{F(x)} {F(y)}h{F(w)}");
            s.Raw($"<path d=\"{d}\" stroke=\"#a37a4c\" stroke-opacity=\"0.35\" stroke-width=\"1\"/>");
        }
        static string ClimbTarget(float w, float h) => Yard(w, h, s =>
        {
            Wall(s, 70, 80);
            Hoop(s, 110, 70, 24, false, false);
            Hoop(s, 110, 26, 24, false, false);
            Target(s, 100, 26, 8);
            ToAndFro(s, 100, 26, 10);
            HowToArt.Chip(s, 150, 26, "NEXT", 10);
            HowToArt.Pose(s, Me + "-happy", 36, Floor, 30);
        });
        static string ClimbTap(float w, float h) => Yard(w, h, s =>
        {
            Wall(s, 70, 80);
            Hoop(s, 110, 26, 24, false, false);
            Target(s, 110, 26, 8, true);
            Ball(s, 110, 10, 6);
            HowToArt.Arc(s, 48, 66, 104, 8, 18, HowToArt.Orange, true, 2.2f);
            HowToArt.Pose(s, Me + "-press", 36, Floor, 30);
            HowToArt.Hand(s, 162, 44, 26, -10, true);
        });
        static string ClimbCoins(float w, float h) => Yard(w, h, s =>
        {
            Wall(s, 20, 80);
            Hoop(s, 60, 34, 26, false, false);
            Ball(s, 60, 46, 7);
            ParkHowTo.Coins(s, 130, 34, 9);
            HowToArt.Chip(s, 130, 60, "+2", 12, "#e09a12");
            HowToArt.Pose(s, Me + "-joy", 150, Floor, 26);
        });
        static string ClimbRim(float w, float h) => Yard(w, h, s =>
        {
            Wall(s, 30, 120);
            Hoop(s, 60, 44, 30, false, false);
            Ball(s, 60, 56, 7);
            HowToArt.Badge(s, 60, 86, true, 7);
            Hoop(s, 122, 44, 30, false, false);
            Ball(s, 108, 38, 7);
            HowToArt.Arc(s, 112, 32, 136, 20, 8, "#2f8ff0", true, 2);
            HowToArt.Sparkle(s, 104, 48, 4, "#ffffff");
        });
        static string ClimbFast(float w, float h) => Yard(w, h, s =>
        {
            Wall(s, 50, 100);
            Hoop(s, 100, 30, 26, false, false);
            Target(s, 112, 30, 8);
            HowToArt.Lines(s, 98, 30, 180, 16, 3, "#ffffff", 5);
            HowToArt.Pose(s, "pina-surprised", 26, Floor, 28);
        });
        static string ClimbSlide(float w, float h) => Yard(w, h, s =>
        {
            Wall(s, 40, 120);
            Hoop(s, 84, 34, 24, false, false);
            HowToArt.Arrow(s, 100, 34, 140, 34, HowToArt.Orange, true, 2.4f);
            Target(s, 140, 34, 8, true);
            HowToArt.Chip(s, 100, 76, "FROM 10", 11, "#2f8ff0");
            HowToArt.Pose(s, Me + "-happy", 20, Floor, 26);
        });

        // ---- Penalty Kick ----------------------------------------------------------------------------------------------------
        // the goal: its posts from (x, top) w wide down to the grass, its net
        static void Goal(UiSvg s, float x, float top, float w)
        {
            var d = new StringBuilder();
            for (float gx = x + 6; gx < x + w; gx += 6) d.Append($"M{F(gx)} {F(top)}V{F(Floor)}");
            for (float gy = top + 6; gy < Floor; gy += 6) d.Append($"M{F(x)} {F(gy)}H{F(x + w)}");
            s.Raw($"<rect x=\"{F(x)}\" y=\"{F(top)}\" width=\"{F(w)}\" height=\"{F(Floor - top)}\" fill=\"#ffffff\" fill-opacity=\"0.25\"/>");
            s.Raw($"<path d=\"{d}\" stroke=\"#ffffff\" stroke-opacity=\"0.7\" stroke-width=\"0.8\"/>");
            s.Raw($"<path d=\"M{F(x)} {F(Floor)}V{F(top)}H{F(x + w)}V{F(Floor)}\" fill=\"none\" stroke=\"#6c7489\" stroke-width=\"5\" stroke-linejoin=\"round\"/>");
            s.Raw($"<path d=\"M{F(x)} {F(Floor)}V{F(top)}H{F(x + w)}V{F(Floor)}\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linejoin=\"round\"/>");
        }
        static string KickPull(float w, float h) => Yard(w, h, s =>
        {
            Goal(s, 100, 36, 72);
            HowToArt.Pose(s, Me + "-happy", 26, Floor, 28);
            Football(s, 62, Floor - 6, 6);
            Pull(s, 62, Floor - 6, 40, 64);
            HowToArt.Arrow(s, 66, 70, 92, 52, HowToArt.Orange, true, 2.4f);
        });
        static string KickAim(float w, float h) => Yard(w, h, s =>
        {
            Goal(s, 100, 36, 72);
            Football(s, 56, Floor - 6, 6);
            HowToArt.Arrow(s, 60, 86, 60, 40, "#2f8ff0", false, 2.6f);
            HowToArt.Arrow(s, 60, 86, 34, 72, HowToArt.Orange, false, 2.6f);
            HowToArt.Arrow(s, 60, 86, 86, 72, HowToArt.Orange, false, 2.6f);
            HowToArt.Chip(s, 60, 26, "HIGHER", 10, "#2f8ff0");
        });
        static string KickKick(float w, float h) => Yard(w, h, s =>
        {
            Goal(s, 110, 36, 64);
            HowToArt.Pose(s, Me + "-step", 40, Floor, 32);
            Football(s, 86, 66, 6);
            HowToArt.Lines(s, 76, 72, 200, 12, 3, "#ffffff", 5);
            HowToArt.Puff(s, 62, Floor - 4, 6);
        });
        static string KickPath(float w, float h) => Yard(w, h, s =>
        {
            Goal(s, 104, 36, 70);
            Football(s, 40, Floor - 6, 6);
            Dots(s, 40, Floor - 8, 150, 52, 26);
            HowToArt.Pose(s, "choco-surprised", 130, Floor, 28);
            HowToArt.Hand(s, 30, 74, 24, -8);
        });
        static string KickSaved(float w, float h) => Yard(w, h, s =>
        {
            Goal(s, 108, 36, 66);
            HowToArt.Pose(s, "choco-happy", 140, Floor, 30);
            Football(s, 140, 52, 6);
            HowToArt.Badge(s, 160, 26, false, 7);
            Lost(s, "biscuit-sob", 56, 34, 22, 28);
        });
        static string KickCorner(float w, float h) => Yard(w, h, s =>
        {
            Goal(s, 80, 30, 90);
            HowToArt.Pose(s, "choco-surprised", 120, Floor, 30);
            Football(s, 158, 40, 6);
            HowToArt.Sparkle(s, 166, 28, 5); HowToArt.Sparkle(s, 150, 54, 4);
            HowToArt.Chip(s, 52, 22, "BONUS!", 12, "#c02bd9");
            HowToArt.Pose(s, Me + "-joy", 36, Floor, 28);
        });

        // ---- Hopscotch -------------------------------------------------------------------------------------------------------
        // the squares chalked on the path, side on: n tiles from x, `w` each; `dbl` the ones split in two; `stone` a stone in one
        static void Tiles(UiSvg s, float x, float w, int n, int dbl = -1, int stone = -1, int lit = -1)
        {
            s.Raw($"<rect x=\"-60\" y=\"{F(Floor)}\" width=\"{F(DW + 120)}\" height=\"14\" fill=\"#d9d2c5\"/>");
            for (int i = 0; i < n; i++)
            {
                float tx = x + i * w;
                s.Raw($"<path d=\"M{F(tx + 2)} {F(Floor + 2)}h{F(w - 4)}l3 9h{F(-w - 2)}z\" fill=\"{(i == lit ? "#fff3c4" : "#efe9de")}\" stroke=\"#ffffff\" stroke-width=\"1.4\"/>");
                if (i == dbl) s.Raw($"<path d=\"M{F(tx + w / 2)} {F(Floor + 2)}l1 9\" stroke=\"#ffffff\" stroke-width=\"1.4\"/>");
                if (i == stone) s.Raw($"<ellipse cx=\"{F(tx + w / 2)}\" cy=\"{F(Floor + 4)}\" rx=\"5\" ry=\"3.4\" fill=\"#8d96a8\" stroke=\"#ffffff\" stroke-width=\"1\"/>");
            }
        }
        // a move's button: its colour and its word
        static void Move(UiSvg s, float x, float y, string word, string color) => HowToArt.Chip(s, x, y, word, 11, color);
        const string Pink = "#ff5cc6", Blue = "#2f8ff0", Yellow = "#e8b10c";
        static string HopRing(float w, float h) => Yard(w, h, s =>
        {
            Tiles(s, 50, 30, 4, -1, -1, 1);
            HowToArt.Pose(s, Me + "-happy", 64, Floor, 26);
            s.Raw($"<circle cx=\"95\" cy=\"{F(Floor + 5)}\" r=\"22\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2\" stroke-dasharray=\"4 3\"/>");
            s.Raw($"<circle cx=\"95\" cy=\"{F(Floor + 5)}\" r=\"11\" fill=\"none\" stroke=\"{Pink}\" stroke-width=\"2.4\"/>");
            Move(s, 140, 18, "HOP", Pink);
            HowToArt.Hand(s, 146, 48, 26, -10, true);
        }, false);
        static string HopHop(float w, float h) => Yard(w, h, s =>
        {
            Tiles(s, 40, 34, 4);
            HowToArt.Pose(s, Me + "-hop", 91, Floor - 22, 26);
            HowToArt.Arc(s, 57, Floor - 4, 91, Floor - 4, 30, Pink, true, 2.4f);
            Move(s, 140, 24, "HOP", Pink);
        }, false);
        static string HopSplit(float w, float h) => Yard(w, h, s =>
        {
            Tiles(s, 40, 34, 4, 2);
            HowToArt.Pose(s, Me + "-starjump", 108, Floor, 30);
            HowToArt.Arrow(s, 100, Floor - 6, 82, Floor - 6, Blue, false, 2.2f);
            HowToArt.Arrow(s, 116, Floor - 6, 134, Floor - 6, Blue, false, 2.2f);
            Move(s, 40, 24, "SPLIT", Blue);
        }, false);
        static string HopLeap(float w, float h) => Yard(w, h, s =>
        {
            Tiles(s, 30, 34, 4, -1, 1);
            HowToArt.Pose(s, Me + "-hop", 64, Floor - 40, 26);
            HowToArt.Arc(s, 30, Floor - 4, 116, Floor - 4, 46, Yellow, true, 2.4f);
            Move(s, 150, 24, "LEAP", Yellow);
        }, false);
        static string HopMiss(float w, float h) => Yard(w, h, s =>
        {
            Tiles(s, 30, 34, 4);
            Move(s, 140, 24, "HOP", Pink);
            HowToArt.Badge(s, 166, 24, false, 7);
            Lost(s, "pina-cry", 80, 32, 30, 30);
        }, false);
        static string HopLap(float w, float h) => Yard(w, h, s =>
        {
            Tiles(s, 20, 34, 5);
            HowToArt.Pose(s, Me + "-dance", 80, Floor, 30);
            HowToArt.Chip(s, 140, 22, "LAP 2", 11, HowToArt.Orange);
            Note(s, 30, 40); Note(s, 120, 50); Note(s, 50, 20);
            HowToArt.Lines(s, 30, 70, 180, 12, 3, "#ffffff", 5);
        }, false);
        // a music note at (x, y)
        static void Note(UiSvg s, float x, float y)
        {
            s.Raw($"<path d=\"M{F(x + 4)} {F(y + 8)}V{F(y - 6)}l8 -3v12\" fill=\"none\" stroke=\"{HowToArt.Brown}\" stroke-width=\"1.8\"/>");
            s.Raw($"<ellipse cx=\"{F(x + 1.5)}\" cy=\"{F(y + 8.5)}\" rx=\"3.4\" ry=\"2.6\" fill=\"{HowToArt.Brown}\"/><ellipse cx=\"{F(x + 9.5)}\" cy=\"{F(y + 5.5)}\" rx=\"3.4\" ry=\"2.6\" fill=\"{HowToArt.Brown}\"/>");
        }

        // ---- Bounce Up -------------------------------------------------------------------------------------------------------
        // the trampoline, its mat's middle at (x, Floor - 14), `w` across; returns the mat's height
        static float Tramp(UiSvg s, float x, float w)
        {
            float my = Floor - 14;
            foreach (var lx in new[] { x - w * 0.4f, x + w * 0.4f }) s.Raw($"<path d=\"M{F(lx)} {F(my)}L{F(lx + (lx < x ? -4 : 4))} {F(Floor + 2)}\" stroke=\"#6c7489\" stroke-width=\"3\" stroke-linecap=\"round\"/>");
            s.Raw($"<ellipse cx=\"{F(x)}\" cy=\"{F(my)}\" rx=\"{F(w / 2)}\" ry=\"6\" fill=\"#2f8ff0\" stroke=\"#ffffff\" stroke-width=\"1.4\"/>");
            s.Raw($"<ellipse cx=\"{F(x)}\" cy=\"{F(my)}\" rx=\"{F(w / 2 - 5)}\" ry=\"3.6\" fill=\"#2a2a3a\"/>");
            return my;
        }
        static string TrampLand(float w, float h) => Yard(w, h, s =>
        {
            float my = Tramp(s, 80, 90);
            HowToArt.Pose(s, Me + "-land", 80, my, 32);
            HowToArt.Hand(s, 150, 40, 28, -10, true);
            HowToArt.Badge(s, 30, 24, true, 7);
        });
        static string TrampHigh(float w, float h) => Yard(w, h, s =>
        {
            float my = Tramp(s, 80, 90);
            HowToArt.Pose(s, Me + "-hop", 80, my - 50, 28);
            HowToArt.Arrow(s, 124, 80, 124, 20, HowToArt.Green, false, 2.8f);
            HowToArt.Lines(s, 80, 70, 90, 10, 3, "#ffffff", 6);
        });
        static string TrampLow(float w, float h) => Yard(w, h, s =>
        {
            float my = Tramp(s, 80, 90);
            HowToArt.Pose(s, Me + "-hop", 80, my - 12, 28);
            HowToArt.Arrow(s, 132, 24, 132, 70, HowToArt.Red, false, 2.8f);
            HowToArt.Arc(s, 30, my, 62, my - 4, 34, "#ffffff", true, 2);
        });
        static string TrampTwirl(float w, float h) => Yard(w, h, s =>
        {
            float my = Tramp(s, 80, 90);
            HowToArt.Pose(s, Me + "-spin", 80, my - 44, 28);
            s.Raw($"<path d=\"M58 30 A24 10 0 1 0 104 30\" fill=\"none\" stroke=\"{HowToArt.Orange}\" stroke-width=\"2.4\" stroke-dasharray=\"4 3\"/>");
            HowToArt.Chip(s, 146, 14, "TWIRL!", 11, "#c02bd9");
            HowToArt.Hand(s, 150, 42, 26, -10, true);
        });
        static string TrampFinish(float w, float h) => Yard(w, h, s =>
        {
            float my = Tramp(s, 100, 90);
            HowToArt.Pose(s, Me + "-spin", 40, my - 40, 24, 0, true, 0.45f);
            HowToArt.Arc(s, 50, 30, 92, my - 34, 10, HowToArt.Orange, true, 2.2f);
            HowToArt.Pose(s, Me + "-land", 100, my, 30);
            HowToArt.Badge(s, 136, 28, true, 7);
        });
        static string TrampMiss(float w, float h) => Yard(w, h, s =>
        {
            float my = Tramp(s, 80, 90);
            float top = HowToArt.Pose(s, "mallow-cry", 80, my, 34, 12);
            ParkHowTo.Tears(s, 80, top + 14, 13);
            ParkHowTo.Heart(s, 150, 30, 24, true);
        });

        // ---- Slide & Splash --------------------------------------------------------------------------------------------------
        // the slide's run, down from (x0, y0) to (x1, y1), `lanes` lanes, orange like its own
        static void Run(UiSvg s, float x0, float y0, float x1, float y1, float wide = 22, int lanes = 3)
        {
            s.Raw($"<path d=\"M{F(x0)} {F(y0)}L{F(x1)} {F(y1)}L{F(x1)} {F(y1 + wide)}L{F(x0)} {F(y0 + wide)}z\" fill=\"#ff9a3d\" stroke=\"#c05a14\" stroke-width=\"1.4\" stroke-linejoin=\"round\"/>");
            for (int i = 1; i < lanes; i++)
            {
                float k = i / (float)lanes * wide;
                s.Raw($"<path d=\"M{F(x0)} {F(y0 + k)}L{F(x1)} {F(y1 + k)}\" stroke=\"#ffffff\" stroke-opacity=\"0.6\" stroke-width=\"1\" stroke-dasharray=\"5 4\"/>");
            }
        }
        // a round arrow button at (x, y), pointing left or right
        static void ArrowBtn(UiSvg s, float x, float y, bool right)
        {
            s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y + 1.4)}\" r=\"10\" fill=\"#a8501a\"/><circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"10\" fill=\"{HowToArt.Orange}\" stroke=\"#ffffff\" stroke-width=\"1.6\"/>");
            float d = right ? 1 : -1;
            s.Raw($"<path d=\"M{F(x - 2.5 * d)} {F(y - 4.5)}L{F(x + 2.5 * d)} {F(y)}L{F(x - 2.5 * d)} {F(y + 4.5)}\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.6\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
        }
        // the kiddie pool at x, `w` across
        static void Pool(UiSvg s, float x, float w)
        {
            s.Raw($"<ellipse cx=\"{F(x)}\" cy=\"{F(Floor + 2)}\" rx=\"{F(w / 2)}\" ry=\"8\" fill=\"#ff6fb0\" stroke=\"#ffffff\" stroke-width=\"1.4\"/>");
            s.Raw($"<ellipse cx=\"{F(x)}\" cy=\"{F(Floor + 1)}\" rx=\"{F(w / 2 - 5)}\" ry=\"5\" fill=\"#6fd0ff\"/>");
        }
        // a splash at (x, y), `k` big
        static void Splash(UiSvg s, float x, float y, float k)
        {
            for (int i = -2; i <= 2; i++)
            {
                float a = i * 0.45f, l = (16 + (2 - Math.Abs(i)) * 6) * k;
                s.Raw($"<path d=\"M{F(x)} {F(y)}Q{F(x + Math.Sin(a) * l * 0.4)} {F(y - l * 0.8)} {F(x + Math.Sin(a) * l)} {F(y - Math.Cos(a) * l * 0.7)}\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"{F(4.5 * k)}\" stroke-linecap=\"round\"/>");
                s.Raw($"<path d=\"M{F(x)} {F(y)}Q{F(x + Math.Sin(a) * l * 0.4)} {F(y - l * 0.8)} {F(x + Math.Sin(a) * l)} {F(y - Math.Cos(a) * l * 0.7)}\" fill=\"none\" stroke=\"#6fd0ff\" stroke-width=\"{F(2.6 * k)}\" stroke-linecap=\"round\"/>");
            }
            foreach (var (dx, dy) in new[] { (-14f, -18f), (12f, -22f), (20f, -10f), (-20f, -6f) }) s.Raw($"<circle cx=\"{F(x + dx * k)}\" cy=\"{F(y + dy * k)}\" r=\"{F(2.4 * k)}\" fill=\"#6fd0ff\" stroke=\"#ffffff\" stroke-width=\"0.8\"/>");
        }
        // the gold speed arrows on the run, at (x, y)
        static void Chevrons(UiSvg s, float x, float y)
        {
            for (int i = 0; i < 2; i++) s.Raw($"<path d=\"M{F(x + i * 6)} {F(y - 4)}l5 4l-5 4\" fill=\"none\" stroke=\"#ffd23a\" stroke-width=\"2.6\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
        }
        static string SlideDown(float w, float h) => Yard(w, h, s =>
        {
            // the ladder and the top
            s.Raw("<path d=\"M14 100V18M28 100V18M14 32H28M14 48H28M14 64H28M14 80H28\" stroke=\"#9aa3b5\" stroke-width=\"2.4\"/>");
            Run(s, 20, 16, 150, 82, 18);
            HowToArt.Pose(s, Me + "-happy", 70, 36, 26, 26);
            HowToArt.Lines(s, 52, 26, 207, 12, 3, "#ffffff", 5);
        });
        static string SlideLanes(float w, float h) => Yard(w, h, s =>
        {
            Run(s, -10, 20, 190, 60, 36);
            HowToArt.Pose(s, Me + "-happy", 90, 58, 24, 12);
            HowToArt.Arrow(s, 104, 48, 104, 34, HowToArt.Orange, false, 2.2f);
            ArrowBtn(s, 24, 92, false); ArrowBtn(s, 156, 92, true);
            HowToArt.Hand(s, 158, 96, 24, -10, true);
        });
        static string SlideFast(float w, float h) => Yard(w, h, s =>
        {
            Run(s, -10, 20, 190, 60, 36);
            Chevrons(s, 120, 50); Chevrons(s, 60, 38);
            Splash(s, 140, 66, 0.5f);
            HowToArt.Pose(s, Me + "-joy", 92, 64, 24, 12);
            HowToArt.Lines(s, 70, 46, 192, 14, 3, "#ffffff", 5);
        });
        static string SlideSlow(float w, float h) => Yard(w, h, s =>
        {
            Run(s, -10, 20, 190, 60, 36);
            // a bucket, sand, mud
            s.Raw("<path d=\"M120 40l12 0l-2 12h-8z\" fill=\"#2f8ff0\" stroke=\"#ffffff\" stroke-width=\"1.2\"/>");
            s.Raw("<ellipse cx=\"150\" cy=\"64\" rx=\"12\" ry=\"4\" fill=\"#7a4a22\" stroke=\"#ffffff\" stroke-width=\"1\"/>");
            s.Raw("<ellipse cx=\"52\" cy=\"42\" rx=\"11\" ry=\"4\" fill=\"#f1d58a\" stroke=\"#ffffff\" stroke-width=\"1\"/>");
            HowToArt.Pose(s, "peachy-surprised", 92, 60, 24, 12);
            HowToArt.Badge(s, 160, 24, false, 7);
        });
        static string SlideBump(float w, float h) => Yard(w, h, s =>
        {
            Run(s, -10, 30, 190, 66, 30);
            s.Raw("<path d=\"M96 52q10 -12 22 3\" fill=\"#c98a4a\" stroke=\"#7a4a22\" stroke-width=\"1.4\"/>");
            s.Box(130, 52, 26, 9, new BoxStyle { Background = "#a8703a", Radius = 4.5f, BorderWidth = 1.2f, BorderColor = "#6b4426" });
            s.Raw("<circle cx=\"152\" cy=\"56.5\" r=\"3\" fill=\"none\" stroke=\"#6b4426\" stroke-width=\"1\"/>");
            HowToArt.Pose(s, Me + "-hop", 132, 30, 24, 12);
            HowToArt.Arc(s, 104, 44, 160, 48, 26, HowToArt.Orange, true, 2.2f);
        });
        static string SlideSplash(float w, float h) => Yard(w, h, s =>
        {
            Run(s, -20, 10, 60, 56, 16);
            Pool(s, 120, 90);
            Splash(s, 120, Floor - 2, 1.3f);
            HowToArt.Pose(s, "bao-surprised", 172, Floor, 22);
            HowToArt.Pose(s, "frybo-surprised", 70, Floor + 4, 22);
            HowToArt.Chip(s, 120, 16, "SPLASH!", 11, "#2f8ff0");
        });

        // ---- Cornhole --------------------------------------------------------------------------------------------------------
        // the board: low end at x0, high end at x1, its hole near the top
        static void Board(UiSvg s, float x0, float x1)
        {
            float hi = Floor - 24;
            s.Raw($"<path d=\"M{F(x1 - 6)} {F(hi + 2)}L{F(x1 - 4)} {F(Floor)}\" stroke=\"#7a4a22\" stroke-width=\"3\"/>");
            s.Raw($"<path d=\"M{F(x0)} {F(Floor - 2)}L{F(x1)} {F(hi)}L{F(x1)} {F(hi + 6)}L{F(x0)} {F(Floor + 3)}z\" fill=\"#e0b178\" stroke=\"#7a4a22\" stroke-width=\"1.4\" stroke-linejoin=\"round\"/>");
            float hx = x0 + (x1 - x0) * 0.72f, hy = Floor - 2 + (hi - Floor + 2) * 0.72f;
            s.Raw($"<ellipse cx=\"{F(hx)}\" cy=\"{F(hy + 0.5)}\" rx=\"6\" ry=\"2\" fill=\"#3a2a1a\"/>");
        }
        static (float x, float y) HoleOf(float x0, float x1) { float hi = Floor - 24; return (x0 + (x1 - x0) * 0.72f, Floor - 2 + (hi - Floor + 2) * 0.72f); }
        // a bean bag at (x, y)
        static void Bag(UiSvg s, float x, float y, float k = 1, string color = "#e5394d")
        {
            s.Raw($"<rect x=\"{F(x - 6 * k)}\" y=\"{F(y - 4.5 * k)}\" width=\"{F(12 * k)}\" height=\"{F(9 * k)}\" rx=\"{F(3 * k)}\" fill=\"{color}\" stroke=\"#ffffff\" stroke-width=\"1.2\"/>");
            s.Raw($"<rect x=\"{F(x - 4 * k)}\" y=\"{F(y - 2.8 * k)}\" width=\"{F(8 * k)}\" height=\"{F(5.6 * k)}\" rx=\"{F(2 * k)}\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.6\" stroke-width=\"0.8\" stroke-dasharray=\"1.5 1.5\"/>");
        }
        static string CornPull(float w, float h) => Yard(w, h, s =>
        {
            Board(s, 110, 172);
            HowToArt.Pose(s, Me + "-happy", 30, Floor, 28);
            Bag(s, 64, 70);
            Pull(s, 64, 70, 44, 90);
            HowToArt.Arrow(s, 70, 64, 96, 48, HowToArt.Orange, true, 2.4f);
        });
        static string CornAim(float w, float h) => Yard(w, h, s =>
        {
            Board(s, 110, 172);
            Bag(s, 54, 80);
            HowToArt.Arrow(s, 58, 76, 100, 40, HowToArt.Green, false, 2.6f);
            HowToArt.Arrow(s, 54, 76, 30, 52, HowToArt.Orange, false, 2.4f);
            HowToArt.Arrow(s, 54, 76, 78, 54, HowToArt.Orange, false, 2.4f);
            HowToArt.Chip(s, 120, 24, "FARTHER", 10, HowToArt.Green);
        });
        static string CornBoard(float w, float h) => Yard(w, h, s =>
        {
            Board(s, 50, 150);
            Bag(s, 84, 89);
            HowToArt.Chip(s, 84, 62, "+1", 13, HowToArt.Orange);
            HowToArt.Pose(s, Me + "-happy", 24, Floor, 26);
        });
        static string CornHole(float w, float h) => Yard(w, h, s =>
        {
            Board(s, 50, 150);
            var (hx, hy) = HoleOf(50, 150);
            Bag(s, hx, hy - 6, 0.8f);
            HowToArt.Arrow(s, hx, hy - 30, hx, hy - 14, HowToArt.Green, false, 2.4f);
            HowToArt.Chip(s, hx, 26, "+3", 13, HowToArt.Green);
            HowToArt.Pose(s, Me + "-joy", 26, Floor, 28);
            HowToArt.Sparkle(s, hx + 20, hy - 20, 5);
        });
        static string CornBags(float w, float h) => Yard(w, h, s =>
        {
            for (int i = 0; i < 8; i++) Bag(s, 28 + (i % 4) * 22, 26 + (i / 4) * 16, 1.1f, i < 4 ? "#e5394d" : "#2f8ff0");
            HowToArt.Chip(s, 148, 34, "x 8", 13, HowToArt.Orange);
            Board(s, 70, 160);
            HowToArt.Pose(s, Me + "-happy", 30, Floor, 26);
        });
        static string CornWind(float w, float h) => Yard(w, h, s =>
        {
            s.Raw("<path d=\"M120 100V18\" stroke=\"#6c7489\" stroke-width=\"2.6\" stroke-linecap=\"round\"/>");
            s.Raw("<path d=\"M121 20Q140 16 152 26Q140 30 121 36z\" fill=\"#e5394d\" stroke=\"#ffffff\" stroke-width=\"1.2\"/>");
            HowToArt.Lines(s, 70, 30, 0, 22, 3, "#ffffff", 7);
            HowToArt.Arrow(s, 56, 54, 96, 54, "#2f8ff0", true, 2.2f);
            HowToArt.Pose(s, "pina-surprised", 40, Floor, 28);
            Bag(s, 76, 72);
        });

        // ---- Ping-Pong -------------------------------------------------------------------------------------------------------
        // the table side on, from x0 to x1, its top at y; the net in its middle
        static void Table(UiSvg s, float x0, float x1, float y)
        {
            foreach (var lx in new[] { x0 + 8, x1 - 8 }) s.Raw($"<path d=\"M{F(lx)} {F(y)}V{F(Floor)}\" stroke=\"#6c7489\" stroke-width=\"3\"/>");
            s.Box(x0, y, x1 - x0, 6, new BoxStyle { Background = "#2e8b57", Radius = 2, BorderWidth = 1.2f, BorderColor = "#ffffff" });
            float mx = (x0 + x1) / 2;
            s.Raw($"<rect x=\"{F(mx - 1)}\" y=\"{F(y - 9)}\" width=\"2\" height=\"9\" fill=\"#ffffff\"/>");
        }
        // a paddle, its middle at (x, y), turned `deg`
        static void Paddle(UiSvg s, float x, float y, float deg)
        {
            s.Raw($"<g transform=\"rotate({F(deg)} {F(x)} {F(y)})\"><rect x=\"{F(x - 1.6)}\" y=\"{F(y + 6)}\" width=\"3.2\" height=\"8\" rx=\"1.4\" fill=\"#a8703a\"/><circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"7\" fill=\"#e5394d\" stroke=\"#ffffff\" stroke-width=\"1.2\"/></g>");
        }
        static void Pball(UiSvg s, float x, float y) => s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"3\" fill=\"#ffffff\" stroke=\"#c9a27a\" stroke-width=\"1\"/>");
        static string PongRun(float w, float h) => Yard(w, h, s =>
        {
            Table(s, 50, 130, 72);
            HowToArt.Pose(s, Me + "-happy", 30, Floor, 26);
            HowToArt.Arrow(s, 30, 108, 12, 108, HowToArt.Orange, false, 2.4f);
            HowToArt.Arrow(s, 30, 108, 48, 108, HowToArt.Orange, false, 2.4f);
            HowToArt.Hand(s, 156, 40, 26, -10);
            HowToArt.Arrow(s, 140, 26, 172, 26, "#2f8ff0", false, 2);
            HowToArt.Arrow(s, 156, 26, 136, 26, "#2f8ff0", false, 2);
        });
        static string PongSwing(float w, float h) => Yard(w, h, s =>
        {
            Table(s, 60, 140, 72);
            HowToArt.Pose(s, Me + "-turn", 34, Floor, 28);
            Paddle(s, 54, 62, 40);
            Pball(s, 70, 54);
            HowToArt.Lines(s, 60, 50, 230, 10, 3, "#ffffff", 4);
            HowToArt.Arc(s, 74, 52, 126, 66, 18, HowToArt.Orange, true, 2.2f);
        });
        static string PongEdge(float w, float h) => Yard(w, h, s =>
        {
            Table(s, 60, 150, 72);
            HowToArt.Pose(s, Me + "-happy", 34, Floor, 28);
            Paddle(s, 56, 60, 70);
            Pball(s, 66, 52);
            HowToArt.Arrow(s, 70, 50, 140, 30, "#2f8ff0", true, 2.2f);
            HowToArt.Arrow(s, 70, 54, 130, 64, HowToArt.Orange, true, 2.2f);
        });
        static string PongMiss(float w, float h) => Yard(w, h, s =>
        {
            Table(s, 60, 140, 72);
            HowToArt.Pose(s, "choco-happy", 160, Floor, 26);
            Pball(s, 30, 92);
            HowToArt.Lines(s, 40, 86, 20, 10, 3, "#ffffff", 4);
            Lost(s, "frybo-cry", 30, 28, 104, 30);
        });
        static string PongWin(float w, float h) => Yard(w, h, s =>
        {
            s.Box(60, 12, 60, 24, new BoxStyle { Background = "#3a2a1a", Radius = 5, BorderWidth = 1.6f, BorderColor = "#ffffff" });
            var t = CardArt.Style(CardArt.Display, 14, "#ffd23a");
            s.Text("7 : 4", 60, 15, t, 60, 0.5f);
            HowToArt.Pose(s, Me + "-joy", 90, Floor, 32);
            HowToArt.Star(s, 46, 50, 16); HowToArt.Star(s, 136, 50, 16);
        });
        static string PongRally(float w, float h) => Yard(w, h, s =>
        {
            Table(s, 50, 130, 72);
            HowToArt.Pose(s, Me + "-happy", 28, Floor, 24);
            HowToArt.Pose(s, "choco-happy", 152, Floor, 24);
            HowToArt.Arc(s, 46, 62, 134, 62, 22, "#ffffff", true, 1.8f);
            HowToArt.Arc(s, 134, 66, 46, 66, 12, "#ffffff", true, 1.8f);
            Pball(s, 90, 40);
            HowToArt.Chip(s, 90, 18, "RALLY!", 11, "#c02bd9");
        });
    }
}
