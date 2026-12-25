// Squish Hop's HOW TO PLAY as pictures (the user, 2026-12-05; was src/hop/Cards.js RulesCard's text): small boards
// drawn with the game's own pieces (HopArt: the cushions in the board's perspective, the arrows printed on them, the
// dents, bubbles, piles, numbered friends' chips, the Dance Room's beat tiles, the ★), its squishies' cut-outs, and
// HowToArt's arcs and finger.
//   2026-12-12, the user ("how-to-play: basics only", the twists "introduced as they come", "the image with 3 stars" →
// "3 creatures jumping for joy"): the pages are the basics (hop, puff!, the ★, and the stars: three squishies jumping
// for joy). 2026-12-17, the user: the twists aren't in them at all, each has its own card.
//   Also here: a twist's intro card, the first time a level brings it in (Ui/Cards/TwistShotCard since 2026-12-16: a
// screenshot of that level, or for bubbles and piles the drawing of what they do; what it does; GOT IT!), and Blitz's
// instructions, each time BLITZ MODE opens (the clock, CLEARED and BEST, what ends the run, the save; START or QUIT). Every picture is drawn once as its page or card opens (OPTIMIZATION.md).
// No UnityEngine here.
using System;
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;

namespace SquishSquad.Games.Hop
{
    public static class HopHowTo
    {
        // every picture is drawn in this box, then fitted to the card's
        const float DW = 180, DH = 118;
        const string Hopper = "mittens", Friend = "peachy", Friend2 = "bao";

        // ---- the pages ----------------------------------------------------------------------------------------------------
        /// <summary>HOW TO PLAY's pages: the basics only (2026-12-17, the user: "from the default how to play remove the
        /// parts that are related to the added difficulty": each twist is in its own NEW IN THE ROOM card, TwistCard).
        /// `profile` is kept for HopDef's call.</summary>
        public static HowToStep[][] Pages(IDictionary<string, object> profile = null) => new[]
        {
            new[]
            {
                new HowToStep("Swipe or tap to hop", HopPic),
                new HowToStep("The cushion you leave puffs away", PuffPic),
                new HowToStep("Clear them all, then hop on the ★", GoalPic),
            },
            new[]
            {
                // (the stars, the user, 2026-12-17: "in order to get all 3 stars, there is no retry button anymore, it's
                // ok to use 3 hints max"; the result card's three characters are the stars, so the picture is three of
                // them jumping for joy)
                new HowToStep("Never stuck, 3 hints at most: 3 jump for joy", JoyPic),
            },
        };

        /// <summary>What the pages depend on: nothing now (the same pages for everyone).</summary>
        public static string Key(IDictionary<string, object> profile) => "";

        // ---- what the player has met --------------------------------------------------------------------------------------
        /// <summary>The level a twist comes in on (Levels.LEVEL_LIST's News), or int.MaxValue.</summary>
        public static int FirstLevel(string twist)
        {
            for (int i = 0; i < Levels.LEVEL_LIST.Count; i++) if (Levels.LEVEL_LIST[i].News == twist) return i + 1;
            return int.MaxValue;
        }

        /// <summary>The profile's field for a twist's intro card having been shown ("hop.intro.arrows").</summary>
        public static string IntroKey(string twist) => "hop.intro." + twist;

        /// <summary>Whether the twist's intro card was shown.</summary>
        public static bool Introduced(IDictionary<string, object> profile, string twist) =>
            profile != null && profile.TryGetValue("hop", out var h) && h is IDictionary<string, object> hop
            && hop.TryGetValue("intro", out var i) && i is IDictionary<string, object> intro
            && intro.TryGetValue(twist, out var v) && Js.Truthy(v);

        /// <summary>Met: its intro card was shown, or the player is already past its first level (an older save).</summary>
        public static bool Met(IDictionary<string, object> profile, string twist) =>
            Introduced(profile, twist) || (profile != null && Levels.Record(profile).Lv > FirstLevel(twist));

        // ---- a small board ----------------------------------------------------------------------------------------------
        sealed class Board
        {
            public readonly BoardLayout B;
            readonly UiSvg _s;
            int _n;

            public Board(UiSvg s, int w, int h, double t, double cx, double cy)
            {
                _s = s;
                double a = BoardGeometry.TILT * Math.PI / 180;
                B = new BoardLayout { W = w, H = h, T = t, Cx = cx, Cy = cy, Tilt = BoardGeometry.TILT, C = Math.Cos(a), Sn = Math.Sin(a) };
            }

            public int Cell(int x, int y) => y * B.W + x;

            public static HopArt.Look Plain(string col = "lilac") => new HopArt.Look { Color = col, Arrow = -1, Beat = -1 };

            /// <summary>Cell i's cushion (and a pile's top one).</summary>
            public void Tile(int i, HopArt.Look look)
            {
                var box = HopArt.TileBox(B, i, look.Pile);
                _s.Raw(HowToArt.Nest(HopArt.TileBottom(B, i, look, box), $"t{_n++}-", box.Left, box.Top));
                if (look.Pile) _s.Raw(HowToArt.Nest(HopArt.TileTop(B, i, look, box), $"t{_n++}-", box.Left, box.Top));
            }

            /// <summary>Every cell's cushion, back row first, but those in `gone` (their dents instead) and `except`.</summary>
            public void Tiles(Func<int, HopArt.Look> look, ICollection<int> gone = null, ICollection<int> except = null)
            {
                if (gone != null && gone.Count > 0) _s.Raw(HowToArt.Nest(HopArt.Under(B, new List<int>(gone), false, null, _s.W, _s.H), $"u{_n++}-", 0, 0));
                for (int i = 0; i < B.W * B.H; i++)
                    if ((gone == null || !gone.Contains(i)) && (except == null || !except.Contains(i))) Tile(i, look(i));
            }

            /// <summary>The Dance Room's dark floor under the tiles.</summary>
            public void DanceFloor()
            {
                var all = new List<int>();
                for (int i = 0; i < B.W * B.H; i++) all.Add(i);
                _s.Raw(HowToArt.Nest(HopArt.Under(B, all, true, null, _s.W, _s.H), $"u{_n++}-", 0, 0));
            }

            public void Glow(int i)
            {
                var g = HopArt.HintGlow(B, i, 0, out var box);
                _s.Raw(HowToArt.Nest(g, $"g{_n++}-", box.Left, box.Top));
            }

            public ScreenPoint Stand(int i, double z = 0) => BoardGeometry.StandOn(B, i, z);
            public ScreenPoint Mid(int i, double z = 0) => BoardGeometry.Project(B, i % B.W + 0.5, i / B.W + 0.5, z);

            /// <summary>A squishy on cell i (`k` of the hopper's size), standing or, given a `pose` (HowToArt.Pose: "-hop" up
            /// in the air, "-land" squashed as it lands), mid-move; its middle, for the arcs, and its top.</summary>
            public (float x, float y, float top) Squishy(string key, int i, double z = 0, float k = 1, float deg = 0, string pose = null)
            {
                var p = Stand(i, z);
                float w = (float)(p.S * 0.82 * k), ar = HowToArt.ArOf(key);
                if (pose != null)
                {
                    float top = HowToArt.Pose(_s, key + "-" + pose, (float)p.X, (float)p.Y, w, deg);
                    return ((float)p.X, top + ((float)p.Y - top) * 0.45f, top);
                }
                HowToArt.Creature(_s, "Stack/art/" + key, (float)p.X, (float)p.Y, w, ar, deg);
                return ((float)p.X, (float)(p.Y - w * ar * 0.55), (float)(p.Y - w * ar));
            }

            /// <summary>A squishy jumping for joy over cell i (its "-happy" pose: HowToArt.Pose), `lift` dp more up and turned
            /// `deg`; its shadow stays on the cushion, smaller and paler the higher it is. Its top.</summary>
            public float Jumper(string key, int i, float lift, float deg, float k = 1)
            {
                var p = Stand(i);
                float w = (float)(p.S * 0.82 * k), ar = HowToArt.ArOf(key), x = (float)p.X, y = (float)p.Y;
                float sh = Math.Max(0.45f, 1 - lift / (w * ar * 1.4f));
                _s.Raw($"<ellipse cx=\"{UiSvg.F(x)}\" cy=\"{UiSvg.F(y - 1)}\" rx=\"{UiSvg.F(w * 0.38f * sh)}\" ry=\"{UiSvg.F(w * 0.1f * sh)}\" fill=\"rgba(69,16,122,{UiSvg.F(0.24f * sh)})\"/>");
                return HowToArt.Pose(_s, key + "-happy", x, y - lift, w, deg, false);
            }

            /// <summary>Where an arc lands on cell i: a little over its middle.</summary>
            public (float x, float y) Land(int i, double z = 0)
            {
                var p = Mid(i, z);
                return ((float)p.X, (float)(p.Y - p.S * 0.12));
            }

            /// <summary>The goal's ★ on cell i (GoalStar: grey with the count while cushions are left).</summary>
            public void GoalStar(int i, int left)
            {
                var p = Mid(i, 0.12);
                float size = (float)(p.S * 0.56);
                _s.Raw(HowToArt.Nest(HopArt.GoalStar(size, left), $"s{_n++}-", (float)p.X - size / 2, (float)p.Y - size * 0.72f));
            }
        }

        static string Pic(float w, float h, Action<UiSvg> draw, bool dance = false) =>
            HowToArt.Fit(w, h, DW, DH, s => { if (dance) HowToArt.Bg(s, "#3a1d4a", "#1c0c24"); else HowToArt.Bg(s, "#fbf0e2", "#f0d3ae"); }, draw);

        // ---- the rules --------------------------------------------------------------------------------------------------
        // the hopper on the front row's left, the cushion next to it lit: an arc, and a finger swiping that way
        static string HopPic(float w, float h) => Pic(w, h, s =>
        {
            var b = new Board(s, 3, 2, 50, 90, 70);
            b.Tiles(_ => Board.Plain());
            b.Glow(b.Cell(1, 1));
            var me = b.Squishy(Hopper, b.Cell(0, 1), pose: "hop");
            var to = b.Land(b.Cell(1, 1));
            HowToArt.Arc(s, me.x + 6, me.y - 4, to.x, to.y - 6, 22);
            // the finger on the right-hand cushion, just swiped there: speed lines behind it
            var f = b.Mid(b.Cell(2, 1));
            float hx = (float)f.X - 2, hy = (float)f.Y - 8;
            HowToArt.Lines(s, hx - 8, hy + 3, 180, 14, 3, "#ffffff", 5);
            HowToArt.Hand(s, hx, hy, 26, -14);
        });

        // the hopper one cushion on, the one it left gone: its dent and a puff of smoke
        static string PuffPic(float w, float h) => Pic(w, h, s =>
        {
            var b = new Board(s, 3, 2, 50, 90, 70);
            int left = b.Cell(0, 1), now = b.Cell(1, 1);
            b.Tiles(_ => Board.Plain(), new[] { left });
            var p = b.Mid(left, 0.2);
            HowToArt.Puff(s, (float)p.X, (float)p.Y - 8, 12);
            HowToArt.Puff(s, (float)p.X + 12, (float)p.Y - 22, 5.5f);
            HowToArt.Puff(s, (float)p.X - 11, (float)p.Y - 20, 4);
            b.Squishy(Hopper, now, pose: "land");
        });

        // one cushion left beside the open ★: the arc onto it
        static string GoalPic(float w, float h) => Pic(w, h, s =>
        {
            var b = new Board(s, 3, 2, 50, 90, 70);
            int me = b.Cell(1, 1), goal = b.Cell(2, 1);
            b.Tiles(i => { var l = Board.Plain(); l.Goal = i == goal; return l; }, new[] { 0, 1, 2, 3 });
            b.GoalStar(goal, 0);
            var m = b.Squishy(Hopper, me, pose: "hop");
            var to = b.Land(goal);
            HowToArt.Arc(s, m.x + 6, m.y - 4, to.x - 2, to.y - 14, 20);
            var p = b.Mid(goal);
            HowToArt.Sparkle(s, (float)p.X + 22, (float)p.Y - 32, 6);
            HowToArt.Sparkle(s, (float)p.X - 20, (float)p.Y - 40, 4);
        });

        // the stars (the user, 2026-12-12: the picture with 3 stars "becomes 3 creatures jumping for joy", as the result
        // card's three do): three squishies on a row of cushions, each at its own moment of a happy hop (the left one
        // springing up, the middle one at the top with a turn, the right one squashed as it lands), hearts and sparkles
        static string JoyPic(float w, float h) => Pic(w, h, s =>
        {
            var b = new Board(s, 3, 1, 50, 90, 92);
            string[] cols = { "peach", "pink", "mint" };
            b.Tiles(i => Board.Plain(cols[i]));
            float t0 = b.Jumper(Friend, 0, 12, -7, 0.9f);
            float t1 = b.Jumper(Hopper, 1, 18, 7, 0.9f);
            b.Jumper(Friend2, 2, 0, 0, 0.9f);
            // speed lines under the two in the air
            var p0 = b.Stand(0); var p1 = b.Stand(1);
            HowToArt.Lines(s, (float)p0.X, (float)p0.Y - 16 + 5, 90, 8, 3, "#ffffff", 6);
            HowToArt.Lines(s, (float)p1.X, (float)p1.Y - 24 + 5, 90, 12, 3, "#ffffff", 6);
            Heart(s, (float)p1.X + 25, t1 + 9, 7);
            Heart(s, (float)p0.X - 22, t0 + 4, 5.5f);
            HowToArt.Sparkle(s, (float)p1.X - 22, t1 + 2, 6);
            HowToArt.Sparkle(s, 160, 22, 5, "#ffffff");
            HowToArt.Sparkle(s, 152, 46, 4);
            HowToArt.Sparkle(s, 20, 20, 4, "#ffffff");
        });

        // ---- the twists' cards' drawings ------------------------------------------------------------------------------------
        // a bubble on the next cushion: the hop onto it, and its bounce one cushion further; the two arcs numbered 1 and 2
        // and the cushion it lands on ticked (the user, 2026-12-17: "make sure it shows with arrows that 1 bubble makes you
        // go 2 blocks")
        static string BubblesPic(float w, float h) => Pic(w, h, s =>
        {
            var b = new Board(s, 4, 2, 41, 90, 72);
            int me = b.Cell(0, 1), bub = b.Cell(1, 1), land = b.Cell(2, 1);
            b.Tiles(_ => Board.Plain("mint"));
            b.Glow(land);
            var p = b.Mid(bub, 0.3);
            float size = (float)(p.S * 0.62);
            s.Raw(HowToArt.Nest(HopArt.Bubble(1, size), "bub-", (float)p.X - size / 2, (float)p.Y - size / 2 - 4));
            var m = b.Squishy(Hopper, me, 0, 0.95f, pose: "hop");
            var a = b.Land(bub);
            var c = b.Land(land);
            HowToArt.Arc(s, m.x + 5, m.y - 4, a.x - 2, a.y - 16, 16);
            HowToArt.Arc(s, a.x + 4, a.y - 18, c.x, c.y - 4, 18, "#2f9fe0");
            HowToArt.Chip(s, (m.x + a.x) / 2, Math.Min(m.y, a.y) - 34, "1", 12);
            HowToArt.Chip(s, (a.x + c.x) / 2 + 2, Math.Min(a.y, c.y) - 40, "2", 12, "#2f9fe0");
            HowToArt.Badge(s, c.x + 16, c.y - 4, true, 8);
        });

        // a pile (two cushions): ×2 over it
        static string PilesPic(float w, float h) => Pic(w, h, s =>
        {
            var b = new Board(s, 3, 2, 50, 90, 70);
            int pile = b.Cell(1, 1);
            b.Tiles(i => { var l = Board.Plain("peach"); l.Pile = i == pile; return l; });
            var me = b.Squishy(Hopper, b.Cell(0, 1), pose: "hop");
            var to = b.Land(pile, HopArt.PILE_Z);
            HowToArt.Arc(s, me.x + 6, me.y - 4, to.x - 2, to.y - 4, 18);
            HowToArt.Chip(s, to.x + 30, to.y - 30, "×2", 13);
        });

        // ---- small drawings ------------------------------------------------------------------------------------------------
        static void Heart(UiSvg s, float x, float y, float r)
        {
            string tr = $"translate({UiSvg.F(x - r)} {UiSvg.F(y - r)}) scale({UiSvg.F(r / 12)})";
            const string d = "M12 21 C5 15.5 2 12 2 8 C2 5 4.3 3 7 3 C9 3 10.8 4.2 12 6 C13.2 4.2 15 3 17 3 C19.7 3 22 5 22 8 C22 12 19 15.5 12 21 Z";
            s.Raw($"<path d=\"{d}\" transform=\"{tr}\" fill=\"#ff4f8b\" stroke=\"#ffffff\" stroke-width=\"2.4\" stroke-linejoin=\"round\"/>");
        }

        // ---- the cards' styles (src/hop/Cards.js RulesCard's) ----------------------------------------------------------------
        static readonly TextStyle Num = CardArt.Style(CardArt.Display, 15, "#ffffff");
        static readonly TextStyle RuleTitle = CardArt.Style(CardArt.Display, 15, "#8a3a0e");
        static readonly TextStyle RuleLine = new TextStyle { Font = CardArt.Heavy, Size = 12, LineHeight = 16, Color = CardArt.INK };
        static readonly TextStyle Sub = CardArt.Style(CardArt.Display, 12.5f, "#9a6a3a", 0.6f);

        static CardButton Gold(string label, Action a) => new CardButton(new CardArt.ButtonLook("gold", label, 18, 30, 9), a);

        // ---- a twist's intro (the user, 2026-12-12: each twist shown at the first level it comes in) ---------------------
        /// <summary>A twist's intro card (Ui/Cards/TwistShotCard, 2026-12-16): "NEW IN THE &lt;ROOM&gt;", its name, a screenshot
        /// of its first level (Resources/Hop/twists/&lt;key&gt;: hop-test twistshots), what it does (its Sub); GOT IT!. One
        /// narrow column, one line of words (the user: the words and the button below the picture, the card narrower; "less
        /// text": the second, smaller line it had is gone).</summary>
        public static Card TwistCard(float screenW, float screenH, TwistInfo tw, string room, Action onClose)
        {
            string line = tw.Sub.EndsWith(".") || tw.Sub.EndsWith("!") || tw.Sub.EndsWith("…") ? tw.Sub : tw.Sub + ".";
            // (bubbles and piles: HOW TO PLAY's drawing of it, not the screenshot: the user, 2026-12-17, a screenshot
            // didn't show that a bubble takes you two cushions on, or that a pile takes two hops)
            Func<float, float, string> pic = tw.Key == "bubbles" ? BubblesPic : tw.Key == "piles" ? PilesPic : (Func<float, float, string>)null;
            return TwistShotCard.Build(screenW, screenH, "NEW IN THE " + room.ToUpperInvariant(), tw.Text, pic != null ? null : "Hop/twists/" + tw.Key, line, onClose, null, pic);
        }

        // ---- BLITZ MODE's instructions -------------------------------------------------------------------------------------
        /// <summary>Each time Blitz opens (the user, 2026-12-12): its rules, START (the countdown) or QUIT.</summary>
        public static Card Blitz(float screenW, float screenH, int best, Action onStart, Action onQuit)
        {
            var c = new Card(screenW, screenH) { RetriggerOnHide = true };
            c.Left.Add(new TitleItem(new CardArt.Title("BLITZ MODE", 30, "pink")) { Pop = new PopIn(40) });
            c.Left.Add(new TextItem(best > 0 ? $"YOUR BEST: {best} BOARD{(best == 1 ? "" : "S")}" : "HOW MANY BOARDS CAN YOU CLEAR?", Sub));
            c.Left.Add(new ButtonsItem(false, new CardButton(new CardArt.ButtonLook("white", "QUIT", 15, 18, 12), onQuit),
                new CardButton(new CardArt.ButtonLook("gold", "START", 20, 30, 12), onStart)) { MarginTop = 10 });
            c.Right.Add(new Rows(BLITZ));
            return c;
        }

        static readonly (string num, string title, string text)[] BLITZ =
        {
            ("1", "The clock", "Fresh boards one after another, each on its own short clock."),
            ("2", "CLEARED", "Every board you clear counts. Beat your BEST!"),
            ("3", "Game over", "If the clock runs out, you get stuck, or a hop leaves tiles you can't clear."),
            ("4", "Save it", "Once with an ad, or with gems (each save costs more)."),
        };

        /// <summary>The numbered rows (Cards.js ruleRow: an orange 30 dp badge, the title, its lines), drawn on the card.</summary>
        sealed class Rows : CardItem
        {
            readonly (string num, string title, string text)[] _rows;
            readonly List<List<string>> _lines = new List<List<string>>();
            readonly List<float> _y = new List<float>();
            public Rows((string, string, string)[] rows) { _rows = rows; }

            public override void Measure(float colW)
            {
                W = colW;
                _lines.Clear(); _y.Clear();
                float y = 0, tx = 30 + 10, th = UiSvg.LineBox(RuleTitle);
                foreach (var r in _rows)
                {
                    var lines = CardArt.Wrap(r.text, RuleLine, colW - tx);
                    _lines.Add(lines);
                    _y.Add(y);
                    y += Math.Max(30, th + lines.Count * 16) + 8;
                }
                H = y - 8;
            }

            public override void DrawStatic(UiSvg s)
            {
                float tx = 30 + 10, th = UiSvg.LineBox(RuleTitle);
                for (int i = 0; i < _rows.Length; i++)
                {
                    float y = Y + _y[i], h = Math.Max(30, th + _lines[i].Count * 16);
                    float by = y + (h - 30) / 2;
                    s.Box(X, by, 30, 30, new BoxStyle { Background = "#ff8a3d", Radius = 15, BorderWidth = 2.5f, BorderColor = "#ffffff" });
                    s.Text(_rows[i].num, X, by + (30 - UiSvg.LineBox(Num)) / 2, Num, 30, 0.5f);
                    s.Text(_rows[i].title, X + tx, y, RuleTitle);
                    for (int k = 0; k < _lines[i].Count; k++) s.Text(_lines[i][k], X + tx, y + th + k * 16, RuleLine);
                }
            }
        }
    }
}
