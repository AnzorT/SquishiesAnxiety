// The Game Park quick games' HOW TO PLAY as pictures (2026-12-19, the user: "how to like the rest of the games: popup with
// images of character poses from the animations", "sad when losing a heart, happy when finishing"): the same card as Bubble
// Scrub's and Dance Machine's (Ui/Cards/HowToCard, Games/Shared/HowToOverlay), two pages of three small scenes each, in
// each game's colours, the squishies the rig's own poses (Resources/HowTo/poses: worried, hugging, sobbing, asleep, in a
// hop, cheering; tools/unity/howto-poses), the Pet Shop's, the Snack Shack's and the fruits'. A heart lost is always a
// squishy in tears, a reward a happy one. Every picture is drawn once as its page comes in (OPTIMIZATION.md). Plain C#.
using System;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;

namespace SquishSquad.Games.Park
{
    public static class ParkHowTo
    {
        /// <summary>The game `id`'s pages (hug, guess, seesaw, lift, squeeze); null for a game without pictures.</summary>
        public static HowToStep[][] Pages(string id)
        {
            switch (id)
            {
                case "hug": return new[]
                {
                    new[] { new HowToStep("A worried squishy gets a storm cloud", HugWorried), new HowToStep("Drag a calm friend onto it", HugDrag), new HowToStep("They hug and the worry pops!", HugHug) },
                    new[] { new HowToStep("Too much worry: tears! A heart lost", HugTears), new HowToStep("Quick hugs in a row: extra coins!", HugCombo), new HowToStep("Every hug pays 2 coins", HugCoins) },
                };
                case "guess": return new[]
                {
                    new[] { new HowToStep("Someone is squished under the glass", GuessGlass), new HowToStep("Tap their face before it lifts", GuessTap), new HowToStep("Right! 2 coins", GuessRight) },
                    new[] { new HowToStep("Wrong or too slow: a heart gone", GuessWrong), new HowToStep("Behind the curtains: 4 coins!", GuessCurtains), new HowToStep("Right in a row: extra coins!", GuessStreak) },
                };
                case "seesaw": return new[]
                {
                    new[] { new HowToStep("Sleepy squishies drift down", SeeDrift), new HowToStep("Tap a sleeper: it hops across", SeeHop), new HowToStep("Keep the ball in the green", SeeBalance) },
                    new[] { new HowToStep("Big ones weigh 2, small ones 1", SeeWeights), new HowToStep("Tilt too long and they fall: a heart", SeeFall), new HowToStep("Rested? They leave happy: coins!", SeeRested) },
                };
                case "lift": return new[]
                {
                    new[] { new HowToStep("Tap a floor's number to go there", LiftFloors), new HowToStep("Doors open: tap squishies to hop in", LiftHopIn), new HowToStep("Drop each at the floor in its bubble", LiftDeliver) },
                    new[] { new HowToStep("The lift holds 6: big ones weigh more", LiftLoad), new HowToStep("Too slow? They stomp off: a heart", LiftStomp), new HowToStep("Quick trips and combos pay more", LiftPaid) },
                };
                case "squeeze": return new[]
                {
                    new[] { new HowToStep("A wall is coming: match its hole!", SqWall), new HowToStep("Swipe up: tall and thin", SqTall), new HowToStep("Swipe down: flat and wide", SqFlat) },
                    new[] { new HowToStep("Tap: tiny", SqTiny), new HowToStep("Wrong shape? Bonk! A heart", SqBonk), new HowToStep("Gold: 3 coins. In a row: extra!", SqGolden) },
                };
            }
            return null;
        }

        // every picture is drawn in this box (the floor's line at Floor), then fitted to the card's
        const float DW = 180, DH = 118, Floor = 100;
        static string F(double v) => UiSvg.F(v);

        // a scene: the wall (or sky) top to bottom, the floor (or grass) from Floor down, both run past the box's edges
        static string Pic(float w, float h, string top, string bottom, string floorTop, string floorBottom, Action<UiSvg> draw) =>
            HowToArt.Fit(w, h, DW, DH, s => HowToArt.Bg(s, top, bottom), s =>
            {
                if (floorTop != null)
                {
                    var id = s.NewId("fl");
                    s.Def($"<linearGradient id=\"{id}\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"{floorTop}\"/><stop offset=\"1\" stop-color=\"{floorBottom}\"/></linearGradient>");
                    s.Raw($"<rect x=\"-60\" y=\"{F(Floor)}\" width=\"{F(DW + 120)}\" height=\"80\" fill=\"url(#{id})\"/>");
                    s.Raw($"<rect x=\"-60\" y=\"{F(Floor - 1.5)}\" width=\"{F(DW + 120)}\" height=\"2.5\" fill=\"#ffffff\" fill-opacity=\"0.55\"/>");
                }
                draw(s);
            });

        // each game's room
        static string Room(float w, float h, Action<UiSvg> d) => Pic(w, h, "#fff0dc", "#ffd9b3", "#d9a066", "#a86a34", d);          // Hug It Out: the Crib's living room
        static string Machine(float w, float h, Action<UiSvg> d) => Pic(w, h, "#efe0ff", "#cfb0f5", "#8a5cc8", "#5f3a9e", d);     // Who's Squished?: the Squish-o-matic
        static string Night(float w, float h, Action<UiSvg> d) => Pic(w, h, "#283a7a", "#6a5bb0", "#5fae54", "#3d7f39", d);       // Seesaw Snooze: the park at night
        static string Hall(float w, float h, Action<UiSvg> d) => Pic(w, h, "#fff3dd", "#f3d9ae", "#c9a27a", "#9c7550", d);        // Squish Elevator: the house's hall
        static string Yard(float w, float h, Action<UiSvg> d) => Pic(w, h, "#bfe6ff", "#eaf8ff", "#7cc96b", "#4f9e43", d);        // Squeeze Through: the yard

        // ---- the little things ---------------------------------------------------------------------------------------------
        /// <summary>A storm cloud `r` round, its middle at (x, y), rain under it when `rain`.</summary>
        static void Cloud(UiSvg s, float x, float y, float r, bool rain = false)
        {
            if (rain) for (int i = -1; i <= 1; i++) s.Raw($"<path d=\"M{F(x + i * r * 0.5)} {F(y + r * 0.6)} l{F(-r * 0.12)} {F(r * 0.45)}\" stroke=\"#7fb6ee\" stroke-width=\"{F(r * 0.14)}\" stroke-linecap=\"round\"/>");
            var blobs = new (float dx, float dy, float k)[] { (-0.55f, 0.12f, 0.5f), (0.55f, 0.14f, 0.48f), (0, -0.18f, 0.66f), (-0.15f, 0.25f, 0.5f), (0.25f, 0.25f, 0.5f) };
            foreach (var b in blobs) s.Raw($"<circle cx=\"{F(x + b.dx * r)}\" cy=\"{F(y + b.dy * r)}\" r=\"{F(b.k * r + 1.4)}\" fill=\"#ffffff\"/>");
            foreach (var b in blobs) s.Raw($"<circle cx=\"{F(x + b.dx * r)}\" cy=\"{F(y + b.dy * r)}\" r=\"{F(b.k * r)}\" fill=\"#8d96a8\"/>");
            s.Raw($"<circle cx=\"{F(x - 0.1 * r)}\" cy=\"{F(y - 0.32 * r)}\" r=\"{F(0.36 * r)}\" fill=\"#b4bccb\"/>");
            // its bolt
            s.Raw($"<path d=\"M{F(x + 0.05 * r)} {F(y + 0.2 * r)} l{F(-0.22 * r)} {F(0.42 * r)} h{F(0.2 * r)} l{F(-0.12 * r)} {F(0.38 * r)} l{F(0.34 * r)} {F(-0.5 * r)} h{F(-0.2 * r)} l{F(0.12 * r)} {F(-0.3 * r)}z\" fill=\"#ffd23a\" stroke=\"#ffffff\" stroke-width=\"1\" stroke-linejoin=\"round\"/>");
        }

        /// <summary>A heart `size` across, its middle at (x, y): the games' (ParkIcons), or the lost one, cracked.</summary>
        public static void Heart(UiSvg s, float x, float y, float size, bool lost = false)
        {
            s.Raw($"<g transform=\"translate({F(x - size / 2)} {F(y - size / 2)}) scale({F(size / 24)})\">{(lost ? ParkIcons.HeartLost : ParkIcons.Heart)}</g>");
            if (lost) s.Raw($"<path d=\"M{F(x)} {F(y - size * 0.22)} l{F(-size * 0.1)} {F(size * 0.2)} l{F(size * 0.14)} {F(size * 0.12)} l{F(-size * 0.08)} {F(size * 0.24)}\" fill=\"none\" stroke=\"#9a86b0\" stroke-width=\"{F(size * 0.07)}\" stroke-linejoin=\"round\" stroke-linecap=\"round\"/>");
        }

        /// <summary>A coin `r` round at (x, y).</summary>
        public static void Coin(UiSvg s, float x, float y, float r)
        {
            s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y + r * 0.14)}\" r=\"{F(r)}\" fill=\"#b9770e\"/>");
            s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r)}\" fill=\"#ffd23a\" stroke=\"#ffffff\" stroke-width=\"1.2\"/>");
            s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r * 0.66)}\" fill=\"none\" stroke=\"#e09a12\" stroke-width=\"{F(r * 0.16)}\"/>");
            s.Raw($"<ellipse cx=\"{F(x - r * 0.3)}\" cy=\"{F(y - r * 0.36)}\" rx=\"{F(r * 0.26)}\" ry=\"{F(r * 0.14)}\" fill=\"#ffffff\" fill-opacity=\"0.7\"/>");
        }
        public static void Coins(UiSvg s, float x, float y, float r) { Coin(s, x - r * 1.3f, y + r * 0.4f, r * 0.85f); Coin(s, x + r * 1.2f, y + r * 0.5f, r * 0.8f); Coin(s, x, y - r * 0.2f, r); }

        /// <summary>Tears flying off a crier's face at (x, y).</summary>
        public static void Tears(UiSvg s, float x, float y, float spread)
        {
            foreach (var (dx, dy, k) in new[] { (-1f, 0f, 1f), (1f, 0.1f, 1f), (-1.5f, 0.7f, 0.75f), (1.5f, 0.8f, 0.75f) })
            {
                float tx = x + dx * spread, ty = y + dy * spread, r = 2.6f * k;
                s.Raw($"<path d=\"M{F(tx)} {F(ty - r * 1.8)} C{F(tx + r)} {F(ty - r * 0.4)} {F(tx + r)} {F(ty + r)} {F(tx)} {F(ty + r)} C{F(tx - r)} {F(ty + r)} {F(tx - r)} {F(ty - r * 0.4)} {F(tx)} {F(ty - r * 1.8)}z\" fill=\"#8fd0ff\" stroke=\"#ffffff\" stroke-width=\"1\"/>");
            }
        }

        /// <summary>"z z Z" rising from (x, y).</summary>
        static void Zzz(UiSvg s, float x, float y, float size = 9)
        {
            for (int i = 0; i < 3; i++)
            {
                var t = CardArt.Style(CardArt.Display, size * (0.7f + 0.25f * i), "#ffffff");
                t.Shadows = new[] { new Shadow("#4a3c8c", 0, 1, 0) };
                s.Text(i == 2 ? "Z" : "z", x + i * size * 0.7f, y - i * size * 0.8f, t);
            }
        }

        /// <summary>Hearts floating up round (x, y).</summary>
        public static void Hearts(UiSvg s, float x, float y, float size)
        {
            Heart(s, x, y, size); Heart(s, x - size * 1.1f, y + size * 0.6f, size * 0.7f); Heart(s, x + size * 1.05f, y + size * 0.5f, size * 0.75f);
        }

        /// <summary>A word bubble at (x, y) (its tail down to the left), `text` in it.</summary>
        public static void Bubble(UiSvg s, float x, float y, string text, string color = "#ffffff", string ink = HowToArt.Brown)
        {
            var t = CardArt.Style(CardArt.Display, 11, ink);
            float tw = UiSvg.BoxWidth(text, t), lh = UiSvg.LineBox(t), w = Math.Max(lh + 6, tw + 10), h = lh + 5;
            s.Raw($"<path d=\"M{F(x - w / 2 + 6)} {F(y + h / 2 - 1)} l-5 7 l10 -6z\" fill=\"{color}\" stroke=\"{HowToArt.Brown}\" stroke-width=\"1.4\" stroke-linejoin=\"round\"/>");
            s.Box(x - w / 2, y - h / 2, w, h, new BoxStyle { Background = color, Radius = 999, BorderWidth = 1.4f, BorderColor = HowToArt.Brown });
            s.Text(text, x - w / 2, y - lh / 2, t, w, 0.5f);
        }

        // ---- Hug It Out --------------------------------------------------------------------------------------------------
        static string HugWorried(float w, float h) => Room(w, h, s =>
        {
            HowToArt.Pose(s, "bao-happy", 46, Floor, 40);
            float top = HowToArt.Pose(s, "peachy-worried", 122, Floor, 44);
            Cloud(s, 122, top - 12, 15);
            Tears(s, 122, top + 22, 14);
        });
        static string HugDrag(float w, float h) => Room(w, h, s =>
        {
            float top = HowToArt.Pose(s, "peachy-worried", 132, Floor, 42);
            Cloud(s, 132, top - 11, 13);
            HowToArt.Pose(s, "bao-hop", 56, Floor - 18, 36, -8);
            HowToArt.Arc(s, 72, 52, 108, 66, 22);
            HowToArt.Hand(s, 60, 68, 28, -10);
        });
        static string HugHug(float w, float h) => Room(w, h, s =>
        {
            HowToArt.Pose(s, "mittens-hug", 74, Floor, 40);
            HowToArt.Pose(s, "peachy-hug", 110, Floor, 42);
            Hearts(s, 92, 26, 13);
            Cloud(s, 150, 26, 8); HowToArt.Puff(s, 150, 26, 12);
        });
        static string HugTears(float w, float h) => Room(w, h, s =>
        {
            float top = HowToArt.Pose(s, "choco-sob", 84, Floor, 40);
            Tears(s, 84, top + 20, 16);
            Heart(s, 148, 34, 26, true);
        });
        static string HugCombo(float w, float h) => Room(w, h, s =>
        {
            HowToArt.Pose(s, "mittens-hug", 40, Floor, 34);
            HowToArt.Pose(s, "peachy-hug", 71, Floor, 36);
            HowToArt.Pose(s, "biscuit-happy", 128, Floor, 38);
            Heart(s, 56, 40, 11);
            HowToArt.Chip(s, 128, 24, "COMBO x3", 11, "#c02bd9"); Coins(s, 128, 46, 8);
        });
        static string HugCoins(float w, float h) => Room(w, h, s =>
        {
            HowToArt.Pose(s, "pina-happy", 62, Floor, 36);
            HowToArt.Pose(s, "frybo-happy", 112, Floor, 36);
            Coins(s, 88, 26, 9);
            HowToArt.Sparkle(s, 36, 30, 6); HowToArt.Sparkle(s, 146, 34, 5);
        });

        // ---- Who's Squished? ---------------------------------------------------------------------------------------------
        // the machine's glass: a dome on its plate, (x, bottom) its foot's middle; a squished shadow `key` under it
        static void Glass(UiSvg s, float x, float bottom, float w, string key)
        {
            float h = w * 0.8f;
            s.Raw($"<ellipse cx=\"{F(x)}\" cy=\"{F(bottom)}\" rx=\"{F(w * 0.62)}\" ry=\"{F(w * 0.12)}\" fill=\"#4a2a7a\"/>");
            s.Image(ParkRoster.Shadow(key), x - w * 0.42f, bottom - w * 0.26f, w * 0.84f, w * 0.3f, "none", 1);
            s.Raw($"<path d=\"M{F(x - w / 2)} {F(bottom)} V{F(bottom - h * 0.45)} A{F(w / 2)} {F(h * 0.55)} 0 0 1 {F(x + w / 2)} {F(bottom - h * 0.45)} V{F(bottom)}z\" fill=\"#d9f2ff\" fill-opacity=\"0.35\" stroke=\"#ffffff\" stroke-width=\"2\"/>");
            s.Raw($"<path d=\"M{F(x - w * 0.34)} {F(bottom - h * 0.3)} Q{F(x - w * 0.32)} {F(bottom - h * 0.82)} {F(x - w * 0.05)} {F(bottom - h * 0.9)}\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\" stroke-opacity=\"0.8\"/>");
            s.Box(x - w * 0.66f, bottom - 2, w * 1.32f, 8, new BoxStyle { Gradient = new[] { "#b48bff", "#7a45d0" }, Radius = 4, BorderWidth = 1.4f, BorderColor = "#ffffff" });
        }
        // a face to pick: the Squishdoku cell's, on a round tile
        static void Face(UiSvg s, string key, float x, float y, float r, bool on = false)
        {
            s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y + 1.5)}\" r=\"{F(r)}\" fill=\"#5f3a9e\"/>");
            s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r)}\" fill=\"{(on ? "#fff3b0" : "#ffffff")}\" stroke=\"{(on ? HowToArt.Gold : "#d8c4f5")}\" stroke-width=\"{(on ? 2.4 : 1.6)}\"/>");
            s.Image(ParkRoster.Head(key), x - r * 0.8f, y - r * 0.8f, r * 1.6f, r * 1.6f, "xMidYMid meet", 1);
        }
        static string GuessGlass(float w, float h) => Machine(w, h, s =>
        {
            Glass(s, 90, Floor + 2, 70, "peachy");
            s.Text("?", 82, 22, CardArt.Style(CardArt.Display, 22, "#7a45d0"));
        });
        static string GuessTap(float w, float h) => Machine(w, h, s =>
        {
            Glass(s, 90, 62, 50, "peachy");
            Face(s, "frybo", 48, 90, 13); Face(s, "peachy", 90, 90, 13, true); Face(s, "biscuit", 132, 90, 13);
            HowToArt.Hand(s, 94, 94, 26, -12, true);
        });
        static string GuessRight(float w, float h) => Machine(w, h, s =>
        {
            HowToArt.Pose(s, "peachy-happy", 80, Floor, 44);
            HowToArt.Badge(s, 128, 40, true, 11);
            HowToArt.Chip(s, 136, 70, "+2", 12, "#26a94e");
            HowToArt.Sparkle(s, 40, 36, 6);
        });
        static string GuessWrong(float w, float h) => Machine(w, h, s =>
        {
            float top = HowToArt.Pose(s, "frybo-cry", 76, Floor, 40);
            Tears(s, 76, top + 24, 14);
            HowToArt.Badge(s, 132, 32, false, 10);
            Heart(s, 136, 70, 24, true);
        });
        static string GuessCurtains(float w, float h) => Machine(w, h, s =>
        {
            Glass(s, 90, Floor + 2, 62, "pina");
            // the curtains drawn half across
            foreach (var (x0, dir) in new[] { (30f, 1f), (150f, -1f) })
                s.Raw($"<path d=\"M{F(x0 - dir * 40)} 6 H{F(x0 + dir * 22)} Q{F(x0 + dir * 8)} 58 {F(x0 + dir * 26)} {F(Floor + 4)} H{F(x0 - dir * 40)}z\" fill=\"#d6334a\" stroke=\"#9e1a2c\" stroke-width=\"2\"/>");
            s.Box(-10, 2, DW + 20, 10, new BoxStyle { Gradient = new[] { "#ffd23a", "#e09a12" }, Radius = 3 });
            HowToArt.Chip(s, 90, 30, "+4", 13, "#26a94e");
        });
        static string GuessStreak(float w, float h) => Machine(w, h, s =>
        {
            HowToArt.Pose(s, "pina-happy", 62, Floor, 34);
            HowToArt.Pose(s, "mallow-happy", 116, Floor, 42);
            HowToArt.Chip(s, 90, 22, "3 IN A ROW", 11, "#7a45d0"); Coins(s, 90, 42, 8);
            HowToArt.Badge(s, 30, 60, true, 7); HowToArt.Badge(s, 150, 58, true, 7);
        });

        // ---- Seesaw Snooze -----------------------------------------------------------------------------------------------
        // the seesaw: its pivot at (x, Floor), the plank `len` long tilted `deg` (+: the right side down)
        static void Seesaw(UiSvg s, float x, float len, float deg)
        {
            s.Raw($"<path d=\"M{F(x - 11)} {F(Floor + 1)} L{F(x)} {F(Floor - 16)} L{F(x + 11)} {F(Floor + 1)}z\" fill=\"#b07038\" stroke=\"#ffffff\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/>");
            s.Open($"transform=\"rotate({F(deg)} {F(x)} {F(Floor - 16)})\"");
            s.Box(x - len / 2, Floor - 21, len, 6, new BoxStyle { Gradient = new[] { "#ffb84d", "#e0601c" }, Radius = 3, BorderWidth = 1.4f, BorderColor = "#ffffff" });
            s.Close();
        }
        // the balance bar: green in the middle, the ball at `at` (-1..1)
        static void Balance(UiSvg s, float x, float y, float w, float at)
        {
            s.Box(x - w / 2, y - 4, w, 8, new BoxStyle { Gradient = new[] { "#ff7a7a", "#ffd23a", "#5fd06a", "#ffd23a", "#ff7a7a" }, GradientAngle = 90, Radius = 4, BorderWidth = 1.4f, BorderColor = "#ffffff" });
            s.Raw($"<circle cx=\"{F(x + at * w / 2 * 0.85)}\" cy=\"{F(y)}\" r=\"6\" fill=\"#ffffff\" stroke=\"{HowToArt.Brown}\" stroke-width=\"1.6\"/>");
        }
        static string SeeDrift(float w, float h) => Night(w, h, s =>
        {
            Seesaw(s, 90, 150, 0);
            float top = HowToArt.Pose(s, "biscuit-sleep", 130, 46, 32);
            Zzz(s, 146, top + 2);
            HowToArt.Arrow(s, 130, 52, 130, 70, "#9ad7ff", true, 2.4f);
            HowToArt.Pose(s, "peachy-sleep", 50, Floor - 21, 32);
            HowToArt.Sparkle(s, 24, 18, 4, "#fff6a8"); HowToArt.Sparkle(s, 84, 12, 3, "#fff6a8");
        });
        static string SeeHop(float w, float h) => Night(w, h, s =>
        {
            Seesaw(s, 90, 150, -6);
            HowToArt.Pose(s, "pina-hop", 98, 50, 26);
            HowToArt.Arc(s, 50, 62, 140, 66, 28, "#ffd23a");
            HowToArt.Hand(s, 44, 74, 24, -10, true);
            HowToArt.Pose(s, "mallow-sleep", 140, Floor - 14, 34);
        });
        static string SeeBalance(float w, float h) => Night(w, h, s =>
        {
            Seesaw(s, 90, 150, 0);
            HowToArt.Pose(s, "peachy-sleep", 42, Floor - 21, 30);
            HowToArt.Pose(s, "biscuit-sleep", 138, Floor - 21, 30);
            Balance(s, 90, 20, 110, 0.05f);
            HowToArt.Badge(s, 156, 20, true, 7);
        });
        static string SeeWeights(float w, float h) => Night(w, h, s =>
        {
            Seesaw(s, 90, 150, 0);
            HowToArt.Pose(s, "peachy-sleep", 44, Floor - 21, 28);
            HowToArt.Pose(s, "mallow-sleep", 134, Floor - 21, 44);
            HowToArt.Chip(s, 44, 40, "1", 12, "#2f8ff0");
            HowToArt.Chip(s, 134, 34, "2", 12, "#c02bd9");
        });
        static string SeeFall(float w, float h) => Night(w, h, s =>
        {
            Seesaw(s, 82, 140, 14);
            float top = HowToArt.Pose(s, "frybo-cry", 154, Floor, 30, 14);
            Tears(s, 154, top + 18, 11);
            HowToArt.Lines(s, 140, 50, 60, 14);
            Heart(s, 40, 34, 22, true);
        });
        static string SeeRested(float w, float h) => Night(w, h, s =>
        {
            HowToArt.Pose(s, "biscuit-happy", 66, Floor, 36);
            HowToArt.Pose(s, "bao-happy", 120, Floor, 38);
            Coins(s, 94, 26, 8);
            HowToArt.Sparkle(s, 30, 30, 5, "#fff6a8"); HowToArt.Sparkle(s, 156, 40, 4, "#fff6a8");
        });

        // ---- Squish Elevator ---------------------------------------------------------------------------------------------
        // the lift: its car's box (x, y, w, h), doors open or shut
        static void Lift(UiSvg s, float x, float y, float w, float h, bool open)
        {
            s.Box(x - 4, y - 4, w + 8, h + 4, new BoxStyle { Background = "#8a6a4a", Radius = 6, BorderWidth = 1.6f, BorderColor = "#ffffff" });
            s.Box(x, y, w, h, new BoxStyle { Gradient = new[] { "#fff7e6", "#f0d9b0" }, Radius = 3 });
            float dw = open ? w * 0.12f : w / 2;
            s.Box(x, y, dw, h, new BoxStyle { Gradient = new[] { "#d8dde6", "#aab3c2" }, BorderWidth = 1, BorderColor = "#ffffff" });
            s.Box(x + w - dw, y, dw, h, new BoxStyle { Gradient = new[] { "#d8dde6", "#aab3c2" }, BorderWidth = 1, BorderColor = "#ffffff" });
        }
        // the floor buttons: 1..n in a row from x, `on` lit
        static void Buttons(UiSvg s, float x, float y, int n, int on)
        {
            var t = CardArt.Style(CardArt.Display, 9.5f, "#ffffff");
            for (int i = 0; i < n; i++)
            {
                float cy = y; x += i == 0 ? 0 : 19;
                s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(cy + 1.2)}\" r=\"7.5\" fill=\"#6b4426\"/>");
                s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(cy)}\" r=\"7.5\" fill=\"{(i + 1 == on ? "#ff9c0a" : "#9aa4b5")}\" stroke=\"#ffffff\" stroke-width=\"1.4\"/>");
                s.Text((i + 1).ToString(), x - 7.5f, cy - UiSvg.LineBox(t) / 2, t, 15, 0.5f);
            }
        }
        static string LiftFloors(float w, float h) => Hall(w, h, s =>
        {
            Lift(s, 52, 30, 54, 70, false);
            HowToArt.Arrow(s, 79, 24, 79, 8, HowToArt.Orange, false, 2.6f);
            Buttons(s, 122, 40, 3, 2);
            HowToArt.Hand(s, 141, 42, 26, -14, true);
        });
        static string LiftHopIn(float w, float h) => Hall(w, h, s =>
        {
            Lift(s, 26, 30, 62, 70, true);
            HowToArt.Pose(s, "frybo-hop", 112, Floor - 20, 30, -10);
            HowToArt.Arc(s, 140, 70, 62, 72, 30);
            HowToArt.Pose(s, "bao-happy", 150, Floor, 30);
            HowToArt.Hand(s, 154, 92, 24, -10, true);
        });
        static string LiftDeliver(float w, float h) => Hall(w, h, s =>
        {
            Lift(s, 22, 30, 58, 70, true);
            HowToArt.Pose(s, "bao-happy", 116, Floor, 36);
            Bubble(s, 140, 34, "3");
            HowToArt.Arrow(s, 74, 82, 96, 82, HowToArt.Orange, true, 2.4f);
            HowToArt.Chip(s, 64, 18, "FLOOR 3", 10, "#2f8ff0");
        });
        static string LiftLoad(float w, float h) => Hall(w, h, s =>
        {
            Lift(s, 30, 22, 120, 78, true);
            HowToArt.Pose(s, "pina-happy", 60, Floor, 26);
            HowToArt.Pose(s, "mallow-happy", 92, Floor, 34);
            HowToArt.Pose(s, "peachy-happy", 124, Floor, 26);
            HowToArt.Chip(s, 90, 14, "4 / 6", 11, "#ff8a3d");
        });
        static string LiftStomp(float w, float h) => Hall(w, h, s =>
        {
            Lift(s, 18, 30, 50, 70, false);
            HowToArt.Pose(s, "choco-cross", 104, Floor, 34);
            HowToArt.Lines(s, 126, 72, 0, 16);
            Bubble(s, 128, 32, "2", "#ffd6d6", "#9e1a2c");
            Heart(s, 156, 74, 22, true);
        });
        static string LiftPaid(float w, float h) => Hall(w, h, s =>
        {
            HowToArt.Pose(s, "peachy-happy", 60, Floor, 38);
            HowToArt.Pose(s, "biscuit-happy", 116, Floor, 38);
            Coins(s, 88, 24, 8);
            HowToArt.Chip(s, 146, 26, "COMBO", 10, "#c02bd9");
        });

        // ---- Squeeze Through ---------------------------------------------------------------------------------------------
        // a wall at x with a hole (hole box relative to the floor), gold or brick
        static void Wall(UiSvg s, float x, float w, float hx, float hw, float hh, bool gold = false)
        {
            string a = gold ? "#ffe680" : "#e8835a", b = gold ? "#e0a812" : "#b9532f";
            s.Box(x, 8, w, Floor - 8, new BoxStyle { Gradient = new[] { a, b }, Radius = 4, BorderWidth = 1.6f, BorderColor = "#ffffff" });
            // the bricks' lines
            var d = new System.Text.StringBuilder();
            for (float y = 20, r = 0; y < Floor; y += 12, r++) { d.Append($"M{F(x)} {F(y)}h{F(w)}"); for (float bx = x + (r % 2) * 9 + 9; bx < x + w; bx += 18) d.Append($"M{F(bx)} {F(y - 12)}v12"); }
            s.Raw($"<path d=\"{d}\" stroke=\"#ffffff\" stroke-opacity=\"0.35\" stroke-width=\"1.2\" fill=\"none\"/>");
            s.Box(hx - hw / 2, Floor - hh, hw, hh, new BoxStyle { Background = "#3a2a5a", Radius = 3, BorderWidth = 1.4f, BorderColor = "#ffffff" });
        }
        // a squishy stretched (kx, ky) about its feet at (cx, Floor)
        static void Stretched(UiSvg s, string pose, float cx, float w, float kx, float ky)
        {
            s.Open($"transform=\"translate({F(cx)} {F(Floor)}) scale({F(kx)} {F(ky)}) translate({F(-cx)} {F(-Floor)})\"");
            HowToArt.Pose(s, pose, cx, Floor, w, 0, false);
            s.Close();
        }
        static string SqWall(float w, float h) => Yard(w, h, s =>
        {
            Wall(s, 108, 52, 134, 18, 60);
            HowToArt.Pose(s, "mittens-happy", 48, Floor, 34);
            HowToArt.Arrow(s, 74, 62, 100, 62, HowToArt.Orange, true, 2.6f);
        });
        static string SqTall(float w, float h) => Yard(w, h, s =>
        {
            Wall(s, 118, 46, 141, 18, 70);
            Stretched(s, "mittens-happy", 62, 34, 0.62f, 1.45f);
            HowToArt.Arrow(s, 28, 92, 28, 30, "#2f8ff0", false, 3);
            HowToArt.Hand(s, 30, 74, 24, -8);
        });
        static string SqFlat(float w, float h) => Yard(w, h, s =>
        {
            Wall(s, 118, 46, 141, 40, 18);
            HowToArt.Pose(s, "mittens-squish", 62, Floor, 40);
            HowToArt.Arrow(s, 24, 30, 24, 90, "#ff5cc6", false, 3);
            HowToArt.Hand(s, 26, 46, 24, -8);
        });
        static string SqTiny(float w, float h) => Yard(w, h, s =>
        {
            Wall(s, 118, 46, 141, 18, 18);
            HowToArt.Pose(s, "peachy-happy", 66, Floor, 16);
            HowToArt.Hand(s, 64, 66, 26, -10, true);
            HowToArt.Sparkle(s, 82, 74, 5);
        });
        static string SqBonk(float w, float h) => Yard(w, h, s =>
        {
            Wall(s, 112, 52, 138, 18, 60);
            float top = HowToArt.Pose(s, "mallow-cry", 76, Floor, 40);
            Tears(s, 76, top + 16, 15);
            HowToArt.Sparkle(s, 106, 44, 8, "#ffd23a"); HowToArt.Sparkle(s, 100, 30, 5, "#ffffff");
            Heart(s, 28, 26, 22, true);
        });
        static string SqGolden(float w, float h) => Yard(w, h, s =>
        {
            Wall(s, 118, 46, 141, 18, 18, true);
            HowToArt.Pose(s, "pina-happy", 62, Floor, 34);
            HowToArt.Chip(s, 141, 24, "+3", 13, "#e09a12"); Coins(s, 62, 30, 8);
            HowToArt.Sparkle(s, 104, 20, 6); HowToArt.Sparkle(s, 160, 52, 5);
        });
    }
}
