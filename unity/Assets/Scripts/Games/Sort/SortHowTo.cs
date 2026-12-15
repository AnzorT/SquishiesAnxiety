// Squish Sort's HOW TO PLAY as pictures (the user, 2026-12-05; was src/sort/Cards.js RulesCard's text): the game's
// own Retro Fridge (SortArt: its body, inside, lamp, doors and the food on its shelves) with squishies on its 2 x 2
// shelves, in the game's kitchen, and its marks (the spot under a dragged one, the "?" of a mixed-up one, the ticks,
// the hearts). The basics: look, shake, sort; mistakes, the stars; then the twists the player has met.
//   2026-12-12, the user: "in how to play only include instructions for the main game", each twist ("the food moves
// too", impostors, sneaky swap, mixed up) "shown at the 1st level that this already starts in and only then, add it to
// the how to play" (Levels.TwistMet; SortDef.HowToKey builds the card again when one is met), and the picture with the 3
// stars: "we have creatures", three of them jumping for joy. No UnityEngine here.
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

        /// <summary>HOW TO PLAY's pages for `profile`: the basics, then the twists it has met (Levels.TWIST_KEYS order),
        /// three pictures a page; null: every page (tools/unity/howto-test).</summary>
        public static HowToStep[][] Pages(IDictionary<string, object> profile = null)
        {
            var steps = new List<HowToStep>
            {
                new HowToStep("Remember who sits where", LookPic),
                new HowToStep("Shake! Everyone tumbles out", ShakePic),
                new HowToStep("Drag each one back to its spot", SortPic),
                new HowToStep("3 mistakes and it's over", HeartsPic),
                new HowToStep("Quick, no mistakes: 3 jump for joy", JoyPic),
            };
            foreach (var t in Levels.TWIST_KEYS)
                if (profile == null || Levels.TwistMet(profile, t)) steps.Add(TwistStep(t));
            var pages = new List<HowToStep[]>();
            for (int i = 0; i < steps.Count; i += 3) pages.Add(steps.GetRange(i, Math.Min(3, steps.Count - i)).ToArray());
            return pages.ToArray();
        }

        /// <summary>What the pages depend on: the twists met ("food,decoys,").</summary>
        public static string Key(IDictionary<string, object> profile)
        {
            string k = "";
            foreach (var t in Levels.TWIST_KEYS) if (Levels.TwistMet(profile, t)) k += t + ",";
            return k;
        }

        /// <summary>A twist's picture, its line and its name (SortRules.TWISTS: the name and colour its intro card has).</summary>
        static HowToStep TwistStep(string twist)
        {
            var (name, color, _) = SortRules.TWISTS[twist];
            return twist switch
            {
                "food" => new HowToStep("Knocked about too. Don't trust it!", FoodPic, name, color),
                "decoys" => new HowToStep("Never inside? Leave them out", DecoyPic, name, color),
                "swaps" => new HowToStep("Two swap as the doors shut", SwapPic, name, color),
                _ => new HowToStep("Move wrong ones to their spot", MixedPic, name, color),
            };
        }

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
            // tumbling out to the right
            var spots = new (float x, float y, float deg, float w)[] { (128, 30, 24, 28), (156, 58, -18, 26), (124, 84, 12, 26) };
            for (int i = 0; i < 3; i++)
            {
                var (x, y, deg, ww) = spots[i];
                s.Open($"transform=\"rotate({F(deg)} {F(x)} {F(y)})\"");
                s.Image("Stack/art/" + Who[i], x - ww / 2, y - ww / 2, ww, ww, "xMidYMid meet");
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
            s.Image("Stack/art/" + Who[3], x - p / 2, y - p / 2, p, p, "xMidYMid meet");
            HowToArt.Hand(s, x + 8, y + 12, 26, -16);
        });

        // a wrong one bouncing off its spot, a heart gone
        static string HeartsPic(float w, float h) => Pic(w, h, s =>
        {
            var f = new Fridge(s, 22, Floor, Tall);
            f.Body(); f.Inside();
            f.Squishy(0, Who[0]); f.Squishy(3, Who[3]);
            var (wx, wy) = f.Squishy(1, Who[2], 0.95f);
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
            Jumper(s, Who[0], 112, 26, 16, -8, 1, false);
            Jumper(s, Who[1], 140, 30, 30, 6, 1, false);
            Jumper(s, Who[3], 167, 26, 0, 0, 0.86f, true);
            HowToArt.Lines(s, 112, Floor - 8, 90, 8, 3, "#ffffff", 6);
            HowToArt.Lines(s, 140, Floor - 18, 90, 12, 3, "#ffffff", 6);
            HowToArt.Sparkle(s, 126, 20, 5);
            HowToArt.Sparkle(s, 160, 34, 4, "#ffffff");
            HowToArt.Sparkle(s, 98, 44, 3.5f);
        });

        // one squishy of the joy hop: its shadow on the floor (smaller the higher it is), it `lift` above it, turned
        // `deg`; `squash` < 1: landing, wider and flatter about its feet
        static void Jumper(UiSvg s, string key, float cx, float w, float lift, float deg, float squash, bool landing)
        {
            float sh = w * (0.38f - lift * 0.004f);
            s.Raw($"<ellipse cx=\"{F(cx)}\" cy=\"{F(Floor - 1)}\" rx=\"{F(sh)}\" ry=\"{F(sh * 0.26f)}\" fill=\"rgba(69,16,122,0.22)\"/>");
            float bottom = Floor - 1 - lift;
            if (landing) s.Open($"transform=\"translate({F(cx)} {F(bottom)}) scale({F(2 - squash)} {F(squash)}) translate({F(-cx)} {F(-bottom)})\"");
            HowToArt.Creature(s, "Stack/art/" + key, cx, bottom, w, HowToArt.ArOf(key), deg, false);
            if (landing) s.Close();
        }

        // the food knocked to another shelf (where it was, a dashed outline): not something to remember by
        static string FoodPic(float w, float h) => Pic(w, h, s =>
        {
            var f = new Fridge(s, 52, Floor, Tall);
            f.Body(); f.Inside();
            f.Ghost(1);
            f.Food(new Dictionary<int, int> { [2] = 2 });
            f.Squishy(0, Who[0]); f.Squishy(3, Who[3]);
            f.Open();
            var (ax, ay) = f.Slot(1);
            var (bx, by) = f.Slot(2);
            HowToArt.Arrow(s, ax - 2, ay + 2, bx + 6, by - 2, HowToArt.Orange, true, 2.4f);
            HowToArt.Badge(s, f.X + f.W + 18, 40, false, 11);
            Eye(s, f.X + f.W + 22, 76, 11, true);
        });

        // one that was never inside: its hop at the fridge, crossed out
        static string DecoyPic(float w, float h) => Pic(w, h, s =>
        {
            var f = new Fridge(s, 22, Floor, Tall);
            f.Body(); f.Inside();
            f.Squishy(0, Who[0]); f.Squishy(1, Who[1]); f.Squishy(2, Who[2]); f.Squishy(3, Who[3]);
            f.Open();
            float x = 150, y = 78, p = f.Size;
            s.Image("Stack/art/" + Who[4], x - p / 2, y - p / 2, p, p, "xMidYMid meet");
            HowToArt.Arc(s, x - 12, y - 20, f.X + f.W - 6, 36, 12, HowToArt.Red, true, 2.4f);
            HowToArt.Badge(s, x + 6, 26, false, 9);
        });

        // two squishies trading places as the door swings shut
        static string SwapPic(float w, float h) => Pic(w, h, s =>
        {
            var f = new Fridge(s, 52, Floor, Tall);
            f.Body(); f.Inside();
            var a = f.Squishy(0, Who[0]); var b = f.Squishy(1, Who[1]);
            f.Squishy(2, Who[2]);
            f.Open(0.45f);
            HowToArt.Arc(s, a.x + 4, a.y - f.Size * 0.42f, b.x - 4, b.y - f.Size * 0.42f, 12, "#2f9fe0", false, 2.4f);
            HowToArt.Arc(s, b.x - 4, b.y + f.Size * 0.34f, a.x + 4, a.y + f.Size * 0.34f, -12, "#2f9fe0", false, 2.4f);
            HowToArt.Sparkle(s, f.X + f.W + 18, 30, 6);
            HowToArt.Sparkle(s, f.X + f.W + 30, 50, 3.5f, "#ffffff");
        });

        // a mixed-up one (its "?") moved to the empty spot where it belongs
        static string MixedPic(float w, float h) => Pic(w, h, s =>
        {
            var f = new Fridge(s, 52, Floor, Tall);
            f.Body(); f.Inside();
            f.Squishy(0, Who[0]); f.Squishy(2, Who[2]);
            f.Hover(3);
            var m = f.Squishy(1, Who[1]);
            f.Open();
            s.Raw(HowToArt.Nest(SortArt.Huh(), "huh-", m.x + f.Size * 0.14f, m.y - f.Size * 0.52f, "scale(0.7)"));
            var (tx, ty) = f.Slot(3);
            HowToArt.Arrow(s, m.x + 2, m.y + 6, tx + 2, ty - 6, HowToArt.Green, true, 2.4f);
        });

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
