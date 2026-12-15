// Squish Hop's HOW TO PLAY as pictures (the user, 2026-12-05; was src/hop/Cards.js RulesCard's text): small boards
// drawn with the game's own pieces (HopArt: the cushions in the board's perspective, the arrows printed on them, the
// dents, bubbles, piles, numbered friends' chips, the Dance Room's beat tiles, the ★), its squishies' cut-outs, and
// HowToArt's arcs and finger.
//   2026-12-12, the user ("how-to-play: basics only", the twists "introduced as they come", "the image with 3 stars" →
// "3 creatures jumping for joy"): the pages are the basics (hop, puff!, the ★, and the stars: three squishies jumping
// for joy), then only the twists the player has met (Met: its intro card was shown, or an older save is past its first
// level), in the order they come; HopDef.HowToKey builds the card again when one is met.
//   Also here: a twist's intro card, the first time a level brings it in (its picture from these pages, what it does;
// GOT IT!), and Blitz's instructions, each time BLITZ MODE opens (the clock, CLEARED and BEST, what ends the run, the
// save; START or QUIT). Every picture is drawn once as its page or card opens (OPTIMIZATION.md).
// No UnityEngine here.
using System;
using System.Collections.Generic;
using System.Text;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;

namespace SquishSquad.Games.Hop
{
    public static class HopHowTo
    {
        // every picture is drawn in this box, then fitted to the card's
        const float DW = 180, DH = 118;
        const string Hopper = "mittens", Friend = "peachy", Friend2 = "bao", Friend3 = "pip";

        static string Twist(string key) => Levels.TWISTS[key].Name;

        // ---- the pages ----------------------------------------------------------------------------------------------------
        /// <summary>HOW TO PLAY's pages for `profile`: the basics, then the twists it has met, three pictures a page;
        /// null: every page (tools/unity/howto-test).</summary>
        public static HowToStep[][] Pages(IDictionary<string, object> profile = null)
        {
            var steps = new List<HowToStep>
            {
                new HowToStep("Swipe or tap to hop", HopPic),
                new HowToStep("The cushion you leave puffs away", PuffPic),
                new HowToStep("Clear them all, then hop on the ★", GoalPic),
                // (the stars: Engine.StarsFor, a RETRY or a save each a take-back, a HINT one ★ less; the result card's
                // three characters are the stars, so the picture is three of them jumping for joy)
                new HowToStep("No RETRY, save or HINT: 3 jump for joy", JoyPic),
            };
            foreach (var t in Levels.TWIST_LIST) if (profile == null || Met(profile, t.Key)) steps.Add(TwistStep(t.Key));
            var pages = new List<HowToStep[]>();
            for (int i = 0; i < steps.Count; i += 3) pages.Add(steps.GetRange(i, Math.Min(3, steps.Count - i)).ToArray());
            return pages.ToArray();
        }

        /// <summary>What the pages depend on: the twists met ("friends,arrows").</summary>
        public static string Key(IDictionary<string, object> profile)
        {
            var sb = new StringBuilder();
            foreach (var t in Levels.TWIST_LIST) if (Met(profile, t.Key)) sb.Append(t.Key).Append(',');
            return sb.ToString();
        }

        /// <summary>A twist's picture and line (its page in HOW TO PLAY, and its intro card's picture).</summary>
        public static HowToStep TwistStep(string key) => key switch
        {
            "friends" => new HowToStep("Hop on each one to pick it up", FriendsPic, Twist("friends")),
            "arrows" => new HowToStep("Hop off only the way it points", ArrowsPic, Twist("arrows")),
            "bubbles" => new HowToStep("Bounces you one cushion on", BubblesPic, Twist("bubbles")),
            "piles" => new HowToStep("Two cushions take two hops", PilesPic, Twist("piles")),
            "ordered" => new HowToStep("Pick the friends up 1, 2, 3", OrderedPic, Twist("ordered")),
            "beats" => new HowToStep("Hop on coloured tiles when lit", BeatsPic, Twist("beats")),
            _ => null,
        };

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

            /// <summary>A squishy standing on cell i (`k` of the hopper's size); its middle, for the arcs, and its top.</summary>
            public (float x, float y, float top) Squishy(string key, int i, double z = 0, float k = 1, float deg = 0)
            {
                var p = Stand(i, z);
                float w = (float)(p.S * 0.82 * k), ar = HowToArt.ArOf(key);
                HowToArt.Creature(_s, "Stack/art/" + key, (float)p.X, (float)p.Y, w, ar, deg);
                return ((float)p.X, (float)(p.Y - w * ar * 0.55), (float)(p.Y - w * ar));
            }

            /// <summary>A squishy in the air over cell i, `lift` dp up, squashed or stretched (`sx`, `sy` about its feet) and
            /// turned `deg`; its shadow stays on the cushion, smaller and paler the higher it is. Its top.</summary>
            public float Jumper(string key, int i, float lift, float sx, float sy, float deg, float k = 1)
            {
                var p = Stand(i);
                float w = (float)(p.S * 0.82 * k), ar = HowToArt.ArOf(key), x = (float)p.X, y = (float)p.Y;
                float sh = Math.Max(0.45f, 1 - lift / (w * ar * 1.4f));
                _s.Raw($"<ellipse cx=\"{UiSvg.F(x)}\" cy=\"{UiSvg.F(y - 1)}\" rx=\"{UiSvg.F(w * 0.38f * sh)}\" ry=\"{UiSvg.F(w * 0.1f * sh)}\" fill=\"rgba(69,16,122,{UiSvg.F(0.24f * sh)})\"/>");
                _s.Open($"transform=\"translate({UiSvg.F(x)} {UiSvg.F(y - lift)}) rotate({UiSvg.F(deg)}) scale({UiSvg.F(sx)} {UiSvg.F(sy)})\"");
                HowToArt.Creature(_s, "Stack/art/" + key, 0, 0, w, ar, 0, false);
                _s.Close();
                return y - lift - w * ar * sy;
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
            var me = b.Squishy(Hopper, b.Cell(0, 1));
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
            b.Squishy(Hopper, now);
        });

        // one cushion left beside the open ★: the arc onto it
        static string GoalPic(float w, float h) => Pic(w, h, s =>
        {
            var b = new Board(s, 3, 2, 50, 90, 70);
            int me = b.Cell(1, 1), goal = b.Cell(2, 1);
            b.Tiles(i => { var l = Board.Plain(); l.Goal = i == goal; return l; }, new[] { 0, 1, 2, 3 });
            b.GoalStar(goal, 0);
            var m = b.Squishy(Hopper, me);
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
            float t0 = b.Jumper(Friend, 0, 17, 0.95f, 1.07f, -7, 0.9f);
            float t1 = b.Jumper(Hopper, 1, 30, 1, 1.04f, 7, 0.9f);
            b.Jumper(Friend2, 2, 0, 1.12f, 0.88f, 0, 0.9f);
            // speed lines under the two in the air
            var p0 = b.Stand(0); var p1 = b.Stand(1);
            HowToArt.Lines(s, (float)p0.X, (float)p0.Y - 17 + 5, 90, 8, 3, "#ffffff", 6);
            HowToArt.Lines(s, (float)p1.X, (float)p1.Y - 30 + 5, 90, 14, 3, "#ffffff", 6);
            Heart(s, (float)p1.X + 25, t1 + 9, 7);
            Heart(s, (float)p0.X - 22, t0 + 4, 5.5f);
            HowToArt.Sparkle(s, (float)p1.X - 22, t1 + 2, 6);
            HowToArt.Sparkle(s, 160, 22, 5, "#ffffff");
            HowToArt.Sparkle(s, 152, 46, 4);
            HowToArt.Sparkle(s, 20, 20, 4, "#ffffff");
        });

        // ---- the rooms' twists ----------------------------------------------------------------------------------------------
        // a friend on the next cushion: the arc onto it, a heart over the friend
        static string FriendsPic(float w, float h) => Pic(w, h, s =>
        {
            var b = new Board(s, 3, 2, 50, 90, 70);
            b.Tiles(_ => Board.Plain("pink"));
            b.Squishy(Friend2, b.Cell(2, 0), 0, 0.72f);
            var fr = b.Squishy(Friend, b.Cell(1, 1), 0, 0.78f);
            var me = b.Squishy(Hopper, b.Cell(0, 1));
            HowToArt.Arc(s, me.x + 6, me.y - 4, fr.x - 2, fr.y - 10, 18);
            Heart(s, fr.x + 15, fr.y - 16, 9);
        });

        // an arrow cushion pointing right: hopping off it that way ✓, up ✗
        static string ArrowsPic(float w, float h) => Pic(w, h, s =>
        {
            var b = new Board(s, 3, 2, 50, 90, 70);
            int arrow = b.Cell(1, 1);
            b.Tiles(i => { var l = Board.Plain("mint"); if (i == arrow) l.Arrow = 1; return l; });
            var from = b.Land(arrow);
            var ok = b.Land(b.Cell(2, 1));
            var no = b.Land(b.Cell(1, 0));
            HowToArt.Arc(s, from.x + 10, from.y - 6, ok.x, ok.y - 4, 18, HowToArt.Green);
            HowToArt.Arrow(s, from.x - 2, from.y - 12, no.x - 2, no.y + 2, HowToArt.Red, true);
            HowToArt.Badge(s, ok.x + 14, ok.y - 26, true, 8);
            HowToArt.Badge(s, no.x - 18, no.y - 4, false, 8);
        });

        // a bubble on the next cushion: the hop onto it, and its bounce one cushion further
        static string BubblesPic(float w, float h) => Pic(w, h, s =>
        {
            var b = new Board(s, 4, 2, 41, 90, 72);
            int me = b.Cell(0, 1), bub = b.Cell(1, 1), land = b.Cell(2, 1);
            b.Tiles(_ => Board.Plain("mint"));
            b.Glow(land);
            var p = b.Mid(bub, 0.3);
            float size = (float)(p.S * 0.62);
            s.Raw(HowToArt.Nest(HopArt.Bubble(1, size), "bub-", (float)p.X - size / 2, (float)p.Y - size / 2 - 4));
            var m = b.Squishy(Hopper, me, 0, 0.95f);
            var a = b.Land(bub);
            var c = b.Land(land);
            HowToArt.Arc(s, m.x + 5, m.y - 4, a.x - 2, a.y - 16, 16);
            HowToArt.Arc(s, a.x + 4, a.y - 18, c.x, c.y - 4, 18, "#2f9fe0");
        });

        // a pile (two cushions): ×2 over it
        static string PilesPic(float w, float h) => Pic(w, h, s =>
        {
            var b = new Board(s, 3, 2, 50, 90, 70);
            int pile = b.Cell(1, 1);
            b.Tiles(i => { var l = Board.Plain("peach"); l.Pile = i == pile; return l; });
            var me = b.Squishy(Hopper, b.Cell(0, 1));
            var to = b.Land(pile, HopArt.PILE_Z);
            HowToArt.Arc(s, me.x + 6, me.y - 4, to.x - 2, to.y - 4, 18);
            HowToArt.Chip(s, to.x + 30, to.y - 30, "×2", 13);
        });

        // three friends with their numbers over their heads (none hidden behind another), the hop onto 1
        static string OrderedPic(float w, float h) => Pic(w, h, s =>
        {
            var b = new Board(s, 4, 2, 41, 90, 72);
            b.Tiles(_ => Board.Plain("pink"));
            var f2 = b.Squishy(Friend2, b.Cell(2, 0), 0, 0.72f);
            var f1 = b.Squishy(Friend, b.Cell(1, 1), 0, 0.74f);
            var f3 = b.Squishy(Friend3, b.Cell(3, 1), 0, 0.72f);
            var me = b.Squishy(Hopper, b.Cell(0, 1), 0, 0.95f);
            HowToArt.Arc(s, me.x + 5, me.y - 4, f1.x - 3, f1.y - 10, 14);
            foreach (var (n, f) in new[] { (1, f1), (2, f2), (3, f3) })
            {
                var chip = HopArt.OrderChip(n, 15, out float cw);
                s.Raw(HowToArt.Nest(chip, $"o{n}-", f.x - cw / 2, f.top - 17));
            }
        });

        // the Dance Room: a beat tile lit (pink) and one dark: the hop onto the lit one, a note
        static string BeatsPic(float w, float h) => Pic(w, h, s =>
        {
            var b = new Board(s, 3, 2, 50, 90, 70);
            int lit = b.Cell(1, 1), dark = b.Cell(2, 0);
            b.DanceFloor();
            b.Tiles(i =>
            {
                var l = Board.Plain();
                l.Dance = true; l.Beats = true;
                if (i == lit) { l.Beat = 0; l.Lit = true; }
                if (i == dark) { l.Beat = 1; l.Lit = false; }
                return l;
            });
            var me = b.Squishy(Hopper, b.Cell(0, 1));
            var to = b.Land(lit);
            HowToArt.Arc(s, me.x + 6, me.y - 4, to.x - 2, to.y - 6, 18, HowToArt.Gold);
            // the unlit one: not now
            var d = b.Land(dark);
            HowToArt.Badge(s, d.x, d.y + 2, false, 8);
            Note(s, 157, 18, 7, "#ff5c8a");
            Note(s, 28, 26, 7, "#7cb8ff");
            Note(s, 164, 66, 6, "#ffd66b");
        }, true);

        // ---- small drawings ------------------------------------------------------------------------------------------------
        static void Heart(UiSvg s, float x, float y, float r)
        {
            string tr = $"translate({UiSvg.F(x - r)} {UiSvg.F(y - r)}) scale({UiSvg.F(r / 12)})";
            const string d = "M12 21 C5 15.5 2 12 2 8 C2 5 4.3 3 7 3 C9 3 10.8 4.2 12 6 C13.2 4.2 15 3 17 3 C19.7 3 22 5 22 8 C22 12 19 15.5 12 21 Z";
            s.Raw($"<path d=\"{d}\" transform=\"{tr}\" fill=\"#ff4f8b\" stroke=\"#ffffff\" stroke-width=\"2.4\" stroke-linejoin=\"round\"/>");
        }

        // a quaver: its head at (x, y), `r` round
        static void Note(UiSvg s, float x, float y, float r, string color)
        {
            string F(double v) => UiSvg.F(v);
            s.Raw($"<ellipse cx=\"{F(x)}\" cy=\"{F(y)}\" rx=\"{F(r)}\" ry=\"{F(r * 0.78)}\" transform=\"rotate(-20 {F(x)} {F(y)})\" fill=\"{color}\" stroke=\"#ffffff\" stroke-width=\"1.4\"/>");
            s.Raw($"<path d=\"M{F(x + r * 0.85)} {F(y - r * 0.2)} V{F(y - r * 3)} Q{F(x + r * 2)} {F(y - r * 2.6)} {F(x + r * 2.2)} {F(y - r * 1.6)}\" fill=\"none\" stroke=\"{color}\" stroke-width=\"{F(r * 0.36)}\" stroke-linecap=\"round\"/>");
        }

        // ---- the cards' styles (src/hop/Cards.js RulesCard's) ----------------------------------------------------------------
        static readonly TextStyle Num = CardArt.Style(CardArt.Display, 15, "#ffffff");
        static readonly TextStyle RuleTitle = CardArt.Style(CardArt.Display, 15, "#8a3a0e");
        static readonly TextStyle RuleLine = new TextStyle { Font = CardArt.Heavy, Size = 12, LineHeight = 16, Color = CardArt.INK };
        static readonly TextStyle Body = CardArt.Style(CardArt.Heavy, 14, CardArt.INK);
        static readonly TextStyle Small = new TextStyle { Font = CardArt.Heavy, Size = 12.5f, LineHeight = 17, Color = CardArt.INK };
        static readonly TextStyle Sub = CardArt.Style(CardArt.Display, 12.5f, "#9a6a3a", 0.6f);

        static CardButton Gold(string label, Action a) => new CardButton(new CardArt.ButtonLook("gold", label, 18, 30, 9), a);

        // ---- a twist's intro (the user, 2026-12-12: each twist shown at the first level it comes in) ---------------------
        // its intro card's second line (what the picture and the first line leave out)
        static readonly Dictionary<string, string> MORE = new Dictionary<string, string>
        {
            ["friends"] = "The ★ opens once they're all picked up and every other cushion is gone.",
            ["arrows"] = "You can land on one from any side.",
            ["bubbles"] = "On the same way, so there must be a cushion past it.",
            ["piles"] = "Hop off once and the top one puffs away; the one under it waits for another visit.",
            ["ordered"] = "A friend whose turn hasn't come yet can't be hopped onto.",
            ["beats"] = "One colour lights up each hop. The BEAT pill shows which is next.",
        };

        /// <summary>A twist's intro card: "NEW IN THE &lt;ROOM&gt;", its name, its HOW TO PLAY picture (which it joins once
        /// shown), what it does; GOT IT!.</summary>
        public static Card TwistCard(float screenW, float screenH, TwistInfo tw, string room, Action onClose)
        {
            var c = new Card(screenW, screenH) { RetriggerOnHide = true };
            c.Left.Add(new TextItem("NEW IN THE " + room.ToUpperInvariant(), Sub));
            c.Left.Add(new TitleItem(new CardArt.Title(tw.Text, 30, "gold")) { Pop = new PopIn(40) });
            var step = TwistStep(tw.Key);
            if (step != null) c.Left.Add(new PictureItem(step, 196) { Pop = new PopIn(160, 0.4), MarginTop = 2 });
            c.Right.Add(new TextItem(tw.Sub + ".", Body, 6));
            if (MORE.TryGetValue(tw.Key, out var more)) c.Right.Add(new TextItem(more, Small, 6));
            c.Right.Add(new ButtonsItem(false, Gold("GOT IT!", onClose)) { MarginTop = 8 });
            return c;
        }

        /// <summary>One of HOW TO PLAY's pictures on a card of its own, `w` wide, in HowToSteps' white tile: drawn once
        /// into its layer (it pops in).</summary>
        sealed class PictureItem : CardItem
        {
            const float Pad = 6, Lip = 3;
            readonly HowToStep _step;
            readonly float _w;
            readonly CardLayer _layer;
            public PictureItem(HowToStep step, float w) { _step = step; _w = w; _layer = Layer("twist picture"); }

            public override bool IsStatic => false;

            public override void Measure(float colW)
            {
                W = Math.Min(_w, colW);
                float pw = W - 2 * Pad, ph = (float)Math.Floor(pw * 0.68f);
                H = ph + 2 * Pad + Lip;
                var s = new UiSvg(W, H);
                s.Box(0, Lip, W, H - Lip, new BoxStyle { Background = "#e3c296", Radius = 16 });
                s.Box(0, 0, W, H - Lip, new BoxStyle { Background = "#ffffff", Radius = 16, BorderWidth = 2, BorderColor = "#efd7b3" });
                var clip = s.NewId("tp");
                s.Def($"<clipPath id=\"{clip}\"><path d=\"{UiSvg.RRect(Pad, Pad, pw, ph, new[] { 11f, 11, 11, 11 })}\"/></clipPath>");
                s.Open($"clip-path=\"url(#{clip})\"");
                s.Raw(HowToArt.Nest(_step.Picture(pw, ph), "tp-", Pad, Pad));
                s.Close();
                s.Box(Pad, Pad, pw, ph, new BoxStyle { Radius = 11, BorderWidth = 1.5f, BorderColor = "rgba(107,68,38,0.16)" });
                _layer.Set(s.Markup, W, H, 4);
            }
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
