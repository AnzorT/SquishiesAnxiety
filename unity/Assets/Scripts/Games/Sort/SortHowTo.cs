// Squish Sort's HOW TO PLAY as pictures (the user, 2026-12-05; was src/sort/Cards.js RulesCard's text): the game's
// own Retro Fridge (SortArt: its body, inside, lamp, doors and the food on its shelves) with squishies on its 2 x 2
// shelves, in the game's kitchen, and its marks (the spot under a dragged one, the "?" of a mixed-up one, the ticks,
// the hearts). The basics only: look, shake, sort; mistakes, the stars.
//   2026-12-12, the user: "in how to play only include instructions for the main game", and the picture with the 3
// stars: "we have creatures", three of them jumping for joy. 2026-12-17, the user: the twists ("the food moves too",
// impostors, sneaky swap, mixed up) aren't in it at all: "each difficulty has his own popup" (TwistShotCard, with its
// screenshot). No UnityEngine here.
using System;
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;

namespace SquishSquad.Games.Sort
{
    public static class SortHowTo
    {
        // every picture is drawn in this box, then fitted to the card's
        const float DW = 180, DH = 118;
        static readonly string[] Who = { "mallow", "choco", "frybo", "pina", "avo" };

        static IList<string> _props;
        /// <summary>The food on the shelves (Resources/Sort/props.json's fridge list), set by the host.</summary>
        public static Func<IList<string>> LoadProps;

        /// <summary>HOW TO PLAY's pages: the basics only, three pictures a page. (2026-12-17, the user: "the default
        /// instructions include the difficulties as well, it shouldn't, each difficulty has his own popup": the twists are
        /// in their NEW AT LEVEL cards, SortLevel's NextTwist, not here.) `profile` is kept for SortHub's call.</summary>
        public static HowToStep[][] Pages(IDictionary<string, object> profile = null) => new[]
        {
            new[]
            {
                new HowToStep("Remember who sits where", LookPic),
                new HowToStep("Shake! Everyone tumbles out", ShakePic),
                new HowToStep("Drag each one back to its spot", SortPic),
            },
            new[]
            {
                new HowToStep("3 mistakes and it's over", HeartsPic),
                new HowToStep("Quick, no mistakes: 3 jump for joy", JoyPic),
            },
        };

        /// <summary>What the pages depend on: nothing now (the same pages for everyone).</summary>
        public static string Key(IDictionary<string, object> profile) => "";

        static string F(double v) => UiSvg.F(v);

        // ---- the fridge -----------------------------------------------------------------------------------------------------
        sealed class Fridge
        {
            public readonly SortModel M = SortModels.ModelOf("fridge", 1);
            public readonly ContainerGeo G;
            public readonly float K, X, Y;
            readonly UiSvg _s;
            int _n;

            /// <summary>The fridge `height` tall (feet and all), its left at x, standing on `floor`.</summary>
            public Fridge(UiSvg s, float x, float floor, float height)
            {
                _s = s;
                G = SortGeometry.Sizes(M, 2, 2, 64);
                G.Deg = 90;
                K = height / (G.BodyH + G.Feet);
                X = x; Y = floor - height;
            }

            public float W => G.BodyW * K;
            public float Size => G.S * K;
            string P => $"f{_n++}-";

            float Ix => X + SortArt.InsideX * K;
            float Iy => Y + SortArt.InsideY(G) * K;

            /// <summary>Slot i's middle in the picture.</summary>
            public (float x, float y) Slot(int i) => (Ix + ((i % G.Cols) * G.S + G.S / 2) * K, Iy + ((i / G.Cols) * (G.S + SortGeometry.SHELF) + G.S / 2) * K);

            public void Body() => _s.Raw(HowToArt.Nest(SortArt.Body(M, G), P, X, Y, $"scale({F(K)})"));

            /// <summary>Its inside (back and lamp) and the food on the shelves (slot -> prop).</summary>
            public void Inside(IDictionary<int, int> food = null)
            {
                _s.Raw(HowToArt.Nest(SortArt.InsideBack(M, G), P, Ix, Iy, $"scale({F(K)})"));
                _s.Raw(HowToArt.Nest(SortArt.Lamp(M, G), P, Ix, Iy, $"scale({F(K)})"));
                if (food != null && food.Count > 0) Food(food);
            }

            /// <summary>Food on the shelves (slot -> prop).</summary>
            public void Food(IDictionary<int, int> food)
            {
                _s.Raw(HowToArt.Nest(SortArt.Clutter(M, G, food, G.S * 0.5f, Props()), P, Ix, Iy, $"scale({F(K)})"));
            }

            /// <summary>Where something was on slot i: a dashed outline (not faded food: a group's opacity would cost the
            /// picture a layer of its own, OPTIMIZATION.md).</summary>
            public void Ghost(int i)
            {
                var (cx, cy) = Slot(i);
                float r = Size * 0.27f;
                _s.Raw($"<ellipse cx=\"{F(cx)}\" cy=\"{F(cy + Size * 0.12f)}\" rx=\"{F(r * 1.25f)}\" ry=\"{F(r)}\" fill=\"none\" stroke=\"#a8907c\" stroke-width=\"1.6\" stroke-dasharray=\"3 2.6\" stroke-linecap=\"round\"/>");
            }

            /// <summary>A squishy on slot i (as the game's mini fridge: S - 12 across, 6 in).</summary>
            public (float x, float y) Squishy(int i, string key, float opacity = 1)
            {
                var (cx, cy) = Slot(i);
                float p = (G.S - 12) * K;
                _s.Image("Stack/art/" + key, cx - p / 2, cy - p / 2, p, p, "xMidYMax meet", opacity);
                return (cx, cy);
            }

            /// <summary>The spot lit under one being dragged there.</summary>
            public void Hover(int i)
            {
                var (cx, cy) = Slot(i);
                _s.Raw(HowToArt.Nest(SortArt.Hover(G.S), P, cx - Size / 2, cy - Size / 2, $"scale({F(K)})"));
            }

            /// <summary>The door shut over it.</summary>
            public void Shut()
            {
                for (int i = 0; i < M.Doors; i++)
                {
                    var (dx, dy, dw, dh, hinge) = SortArt.DoorBox(M, G, i);
                    _s.Raw(HowToArt.Nest(SortArt.DoorFront(M, i, hinge, dw, dh), P, X + dx * K, Y + dy * K, $"scale({F(K)})"));
                }
            }

            /// <summary>The door swung open past its hinge: its inside seen almost edge-on (`open` 1: wide open, less:
            /// swinging shut, more of it showing).</summary>
            public void Open(float open = 1)
            {
                for (int i = 0; i < M.Doors; i++)
                {
                    var (dx, dy, dw, dh, hinge) = SortArt.DoorBox(M, G, i);
                    float sign = hinge == "left" ? -1 : 1, hx = X + (hinge == "left" ? dx : dx + dw) * K;
                    float a = 0.3f + (1 - open) * 0.5f;
                    // (mirrored on the hinge's side; its far edge a little lower, swung toward us)
                    _s.Raw(HowToArt.Nest(SortArt.DoorBack(M, dw, dh), P, hx, Y + dy * K, $"matrix({F(sign * a * K)} {F(0.06 * K)} 0 {F(K)} 0 0)"));
                    // its thickness (2026-12-08): the free edge past the inside's far end, its gasket next to the inside
                    float t = G.T, ex = hx + sign * a * dw * K + sign * 0.85f * t * K;
                    _s.Raw(HowToArt.Nest(SortArt.DoorEdge(M, t, dh), P, ex, Y + dy * K + 0.06f * dw * K, $"matrix({F(-sign * 0.85f * K)} 0 0 {F(K)} 0 0)"));
                }
            }
        }

        static IList<string> Props()
        {
            if (_props == null) _props = LoadProps?.Invoke() ?? new List<string> { "" };
            return _props;
        }

        // the game's kitchen behind it
        static string Pic(float w, float h, Action<UiSvg> draw) =>
            HowToArt.Fit(w, h, DW, DH, s => s.Raw(HowToArt.Nest(SquishSquad.Games.Squishdoku.Rooms.Svg("kitchen", "day", w, h), "room-", 0, 0)), draw);

        const float Floor = 114, Tall = 106;

        // the fridge open, everyone on their shelves, a big eye looking
        static string LookPic(float w, float h) => Pic(w, h, s =>
        {
            var f = new Fridge(s, 52, Floor, Tall);
            f.Body(); f.Inside();
            for (int i = 0; i < 4; i++) f.Squishy(i, Who[i]);
            f.Open();
            Eye(s, f.X + f.W + 26, 34, 16);
            HowToArt.Sparkle(s, f.X + f.W + 40, 62, 4);
            HowToArt.Sparkle(s, f.X + f.W + 12, 14, 3.5f, "#ffffff");
        });

        // the fridge shut and shaking, everyone flying out of it
        static string ShakePic(float w, float h) => Pic(w, h, s =>
        {
            var f = new Fridge(s, 40, Floor, Tall);
            float cx = f.X + f.W / 2;
            s.Open($"transform=\"rotate(-6 {F(cx)} {F(Floor)})\"");
            f.Body(); f.Shut();
            s.Close();
            HowToArt.Lines(s, f.X - 6, 40, 180, 12, 3, "#ffffff", 6);
            HowToArt.Lines(s, f.X - 6, 78, 180, 10, 2, "#ffffff", 6);
            // tumbling out to the right, startled (their "-surprised" pose: HowToArt.Pose)
            var spots = new (float x, float y, float deg, float w)[] { (128, 30, 24, 28), (156, 58, -18, 26), (124, 84, 12, 26) };
            for (int i = 0; i < 3; i++)
            {
                var (x, y, deg, ww) = spots[i];
                float bw = ww * 0.86f, bh = bw * HowToArt.ArOf(Who[i]);
                s.Open($"transform=\"rotate({F(deg)} {F(x)} {F(y)})\"");
                HowToArt.Pose(s, Who[i] + "-surprised", x, y + bh / 2, bw, 0, false);
                s.Close();
            }
            HowToArt.Arc(s, f.X + f.W - 6, 30, 112, 26, 10, HowToArt.Orange, true, 2.2f);
            HowToArt.Arc(s, f.X + f.W - 4, 62, 140, 56, 8, HowToArt.Orange, true, 2.2f);
        });

        // one left outside, a finger dragging it home to its lit spot
        static string SortPic(float w, float h) => Pic(w, h, s =>
        {
            var f = new Fridge(s, 22, Floor, Tall);
            f.Body(); f.Inside();
            f.Squishy(0, Who[0]); f.Squishy(1, Who[1]); f.Squishy(2, Who[2]);
            f.Hover(3);
            f.Open();
            var (tx, ty) = f.Slot(3);
            float x = 146, y = 66, p = f.Size * 1.15f;
            HowToArt.Arc(s, x - 16, y - 14, tx + 6, ty - 8, 18);
            float pw = p * 0.8f;
            HowToArt.Pose(s, Who[3] + "-surprised", x, y + pw * HowToArt.ArOf(Who[3]) / 2, pw, 0, false);   // (picked up: startled)
            HowToArt.Hand(s, x + 8, y + 12, 26, -16);
        });

        // a wrong one bouncing off its spot, a heart gone
        static string HeartsPic(float w, float h) => Pic(w, h, s =>
        {
            var f = new Fridge(s, 22, Floor, Tall);
            f.Body(); f.Inside();
            f.Squishy(0, Who[0]); f.Squishy(3, Who[3]);
            // (2026-12-19, the user: a heart lost shows a sad squishy, the rig's own crying pose) the wrong one in tears
            var (wx, wy) = f.Slot(1);
            float pw = f.Size * 0.62f;
            HowToArt.Pose(s, Who[2] + "-cry", wx, wy + f.Size * 0.4f, pw, 0, false);
            f.Open();
            HowToArt.Badge(s, wx + f.Size * 0.32f, wy - f.Size * 0.32f, false, 8);
            float hx = 140, size = 22;
            for (int i = 0; i < 3; i++)
            {
                string heart = i < 2 ? SortArt.HeartFull(size) : SortArt.HeartEmpty(size, "rgba(91,58,41,0.45)");
                s.Raw(HowToArt.Nest(heart, $"h{i}-", hx - size / 2, 18 + i * (size + 8)));
            }
        });

        // the stars (2026-12-12, the user: the picture with 3 stars "we have creatures"): the fridge shut, everyone sorted,
        // and three of them jumping for joy in front of it, each at its own moment of the hop (the left one going up, the
        // middle one at the top, the right one squashed as it lands), sparkles round them
        static string JoyPic(float w, float h) => Pic(w, h, s =>
        {
            var f = new Fridge(s, 8, Floor, Tall);
            f.Body(); f.Shut();
            Jumper(s, Who[0], 112, 26, 12, -8);
            Jumper(s, Who[1], 140, 30, 22, 6);
            Jumper(s, Who[3], 167, 26, 0, 0);
            HowToArt.Lines(s, 112, Floor - 8, 90, 8, 3, "#ffffff", 6);
            HowToArt.Lines(s, 140, Floor - 18, 90, 12, 3, "#ffffff", 6);
            HowToArt.Sparkle(s, 126, 20, 5);
            HowToArt.Sparkle(s, 160, 34, 4, "#ffffff");
            HowToArt.Sparkle(s, 98, 44, 3.5f);
        });

        // one squishy of the joy hop (its "-happy" pose: HowToArt.Pose): its shadow on the floor (smaller the higher it
        // is), it `lift` more above it, turned `deg`
        static void Jumper(UiSvg s, string key, float cx, float w, float lift, float deg)
        {
            float sh = w * (0.38f - lift * 0.004f);
            s.Raw($"<ellipse cx=\"{F(cx)}\" cy=\"{F(Floor - 1)}\" rx=\"{F(sh)}\" ry=\"{F(sh * 0.26f)}\" fill=\"rgba(69,16,122,0.22)\"/>");
            HowToArt.Pose(s, key + "-happy", cx, Floor - 1 - lift, w, deg, false);
        }

        // ---- small drawings ---------------------------------------------------------------------------------------------
        // an eye `r` wide, looking; `no`: crossed out
        static void Eye(UiSvg s, float x, float y, float r, bool no = false)
        {
            string d = $"M{F(x - r)} {F(y)} Q{F(x)} {F(y - r * 0.95)} {F(x + r)} {F(y)} Q{F(x)} {F(y + r * 0.95)} {F(x - r)} {F(y)} Z";
            s.Raw($"<path d=\"{d}\" fill=\"#ffffff\" stroke=\"{HowToArt.Brown}\" stroke-width=\"2.4\" stroke-linejoin=\"round\"/>");
            s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r * 0.42)}\" fill=\"#3f9be0\" stroke=\"{HowToArt.Brown}\" stroke-width=\"1.6\"/>");
            s.Raw($"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r * 0.2)}\" fill=\"#2b1608\"/>");
            s.Raw($"<circle cx=\"{F(x + r * 0.14)}\" cy=\"{F(y - r * 0.16)}\" r=\"{F(r * 0.09)}\" fill=\"#ffffff\"/>");
            if (no) s.Raw($"<path d=\"M{F(x - r * 0.9)} {F(y + r * 0.7)} L{F(x + r * 0.9)} {F(y - r * 0.7)}\" stroke=\"{HowToArt.Red}\" stroke-width=\"3\" stroke-linecap=\"round\"/>");
        }
    }
}
