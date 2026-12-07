// Squish Hop's HOW TO PLAY as pictures (the user, 2026-12-05; was src/hop/Cards.js RulesCard's text): small boards
// drawn with the game's own pieces (HopArt: the cushions in the board's perspective, the arrows printed on them, the
// dents, bubbles, piles, numbered friends' chips, the Dance Room's beat tiles, the ★), its squishies' cut-outs, and
// HowToArt's arcs and finger. Three pages: the rules, then the rooms' twists (their names from Levels.TWISTS).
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
        const string Hopper = "mittens", Friend = "peachy", Friend2 = "bao", Friend3 = "pip";

        static string Twist(string key) => Levels.TWISTS[key].Name;

        public static HowToStep[][] Pages() => new[]
        {
            new[]
            {
                new HowToStep("Swipe or tap to hop", HopPic),
                new HowToStep("The cushion you leave puffs away", PuffPic),
                new HowToStep("Clear them all, then hop on the ★", GoalPic),
            },
            new[]
            {
                new HowToStep("Hop on each one to pick it up", FriendsPic, Twist("friends")),
                new HowToStep("Hop off only the way it points", ArrowsPic, Twist("arrows")),
                new HowToStep("Bounces you one cushion on", BubblesPic, Twist("bubbles")),
            },
            new[]
            {
                new HowToStep("Two cushions take two hops", PilesPic, Twist("piles")),
                new HowToStep("Pick the friends up 1, 2, 3", OrderedPic, Twist("ordered")),
                new HowToStep("Hop on coloured tiles when lit", BeatsPic, Twist("beats")),
            },
        };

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
    }
}
