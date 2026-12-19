// Squishdoku's HOW TO PLAY as pictures (the user, 2026-12-05; was SdRules' six lines of text): a 4 x 4 board drawn with
// the game's own pieces (SdArt: the patches' cushions on the tilted board, the ✕ marks, the red glow of a wrong one, the
// hearts, PERFECT!'s stamp) and its creatures' bodies (Resources/Squishdoku/bodies: idle, happy, sad). Three pages: the
// three rules; placing (tap) and marking (hold), the hearts, the save; then the stars.
// (2026-12-12, the user: "the instructions now need to be updated especially the part of how they get a 3 star perfect
// score"): the last page is the stars as Levels.StarsFor gives them (no ✕ and no mistakes: PERFECT, 3 ★; with ✕ the
// clock's ticks give 3 or 2; a mistake 1) and the room gates (Games/Shared/StarGate: since 2026-12-17 drawn with the
// map's own level buttons and gate pill); the second the hearts' save (SdLevel's rescue: an ad or gems). No UnityEngine
// here.
using System;
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;

namespace SquishSquad.Games.Squishdoku
{
    public static class SdHowTo
    {
        // every picture is drawn in this box, then fitted to the card's
        const float DW = 180, DH = 118;
        // a solved 4 x 4: four patches (magenta, sky, gold, emerald), a creature in each, none touching
        static readonly int[] Regions = { 0, 0, 0, 1, 2, 0, 1, 1, 2, 2, 3, 1, 2, 3, 3, 3 };
        static readonly int[] Colors = { 0, 1, 2, 4 };
        static readonly int[] Solved = { 1, 7, 8, 14 };
        static readonly string[] Who = { "mittens", "peachy", "bao", "pip" };
        // their bodies' height / width (Resources/Squishdoku/bodies.json)
        static readonly Dictionary<string, float> Ars = new Dictionary<string, float> { ["mittens"] = 1.152f, ["peachy"] = 1.013f, ["bao"] = 0.817f, ["pip"] = 0.955f };

        public static HowToStep[][] Pages() => new[]
        {
            new[]
            {
                new HowToStep("One in every row and column", LinesPic),
                new HowToStep("One in every colour patch", PatchPic),
                new HowToStep("No touching, not even corners", TouchPic),
            },
            new[]
            {
                new HowToStep("Tap to place. Hold to mark ✕", TapPic),
                new HowToStep("3 hearts: a wrong tap costs one", MistakePic, "MISTAKES"),
                new HowToStep("Out of hearts or time? Save it", SavePic, "SAVE", HowToArt.Green),
            },
            new[]
            {
                new HowToStep("No ✕ and no mistakes: PERFECT, 3 ★", PerfectPic),
                new HowToStep("Used ✕? Beat the ticks: 3 or 2 ★. A mistake: 1 ★", ClockPic),
                new HowToStep("Your ★ open the next room", GatePic),
            },
        };

        static string F(double v) => UiSvg.F(v);

        // ---- the board ------------------------------------------------------------------------------------------------------
        sealed class Grid
        {
            public readonly Board B;
            readonly UiSvg _s;
            int _n;

            /// <summary>A 4 x 4 board, cells `t` dp (at its middle), its front edge on `front`.</summary>
            public Grid(UiSvg s, double t, double front)
            {
                _s = s;
                double a = Board.SDK_TILT * Math.PI / 180;
                B = new Board { W = 4, H = 4, T = t, Cx = DW / 2, Cy = 0, Tilt = Board.SDK_TILT, C = Math.Cos(a), Sn = Math.Sin(a) };
                B.Cy = front - B.Project(2, 4).Y;
            }

            string P => $"g{_n++}-";

            void Put((string svg, Board.Box box) d) => _s.Raw(HowToArt.Nest(d.svg, P, d.box.Left, d.box.Top));

            /// <summary>Every cell's cushion in its patch's colour; `dim` cells under a pale veil.</summary>
            public void Cushions(Func<int, bool> dim = null)
            {
                for (int cell = 0; cell < 16; cell++) Put(SdArt.Cushion(B, cell, Colors[Regions[cell]]));
                if (dim == null) return;
                for (int cell = 0; cell < 16; cell++)
                    if (dim(cell)) _s.Raw($"<path d=\"{B.RoundRect(cell % 4 + 0.02, cell / 4 + 0.02, cell % 4 + 0.98, cell / 4 + 0.98, 0.2, 0.03, 0, 0)}\" fill=\"rgba(255,246,236,0.7)\"/>");
            }

            public void X(int cell) => Put(SdArt.XMark(B, cell));
            public void Red(int cell) => Put(SdArt.RedGlow(B, cell));

            /// <summary>A gold ring round cells (x0, y0) to (x1, y1).</summary>
            public void Ring(double x0, double y0, double x1, double y1) =>
                _s.Raw($"<path d=\"{B.RoundRect(x0 - 0.05, y0 - 0.05, x1 + 0.05, y1 + 0.05, 0.22, 0.04, 0, 0)}\" fill=\"rgba(255,224,69,0.22)\" stroke=\"#ffd23a\" stroke-width=\"3\"/>");

            /// <summary>Patch r's creature standing on `cell` (`face`: idle, happy, sad); its middle and its top.</summary>
            public (float x, float y, float top) Creature(int cell, string key, string face = "idle", float opacity = 1)
            {
                var p = B.StandOn(cell);
                float w = (float)(p.S * 0.7), h = w * Ars[key];
                float x = (float)p.X, y = (float)p.Y;
                _s.Raw($"<ellipse cx=\"{F(x)}\" cy=\"{F(y - 1)}\" rx=\"{F(w * 0.36)}\" ry=\"{F(h * 0.075)}\" fill=\"rgba(69,16,122,{F(0.28 * opacity)})\"/>");
                // (2026-12-19, the user: "sad when losing a heart, happy when finishing": the rig's own poses, crying or
                // cheering, where there's one for it; the body's mood picture otherwise)
                string pose = face == "happy" ? key + "-happy" : face == "sad" ? (HowToPoses.All.ContainsKey(key + "-cry") ? key + "-cry" : key + "-worried") : null;
                if (pose != null && HowToPoses.All.ContainsKey(pose))
                {
                    float top = HowToArt.Pose(_s, pose, x, y, w * 0.95f, 0, false, opacity);
                    return (x, (top + y) / 2, top);
                }
                _s.Image($"Squishdoku/bodies/{key}-{face}", x - w / 2, y - h, w, h, "xMidYMax meet", opacity);
                return (x, y - h * 0.5f, y - h);
            }

            /// <summary>The solved board's creatures (all of them, or `only` one patch's bright and the rest faded).</summary>
            public void Solution(string face = "idle", int only = -1)
            {
                foreach (int cell in Solved)
                {
                    int r = Regions[cell];
                    Creature(cell, Who[r], face, only < 0 || only == r ? 1 : 0.35f);
                }
            }

            public Board.P Mid(int cell) => B.Project(cell % 4 + 0.5, cell / 4 + 0.5);
        }

        static string Pic(float w, float h, Action<UiSvg> draw) =>
            HowToArt.Fit(w, h, DW, DH, s => HowToArt.Bg(s, "#fbf0e2", "#f0d3ae"), draw);

        // ---- page 1 ---------------------------------------------------------------------------------------------------------
        // a row and a column ringed, one creature in each
        static string LinesPic(float w, float h) => Pic(w, h, s =>
        {
            var g = new Grid(s, 29, 116);
            g.Cushions();
            g.Ring(0, 2, 4, 3);
            g.Ring(3, 0, 4, 4);
            g.Solution();
            var r = g.B.Project(4.35, 2.5);
            HowToArt.Badge(s, (float)r.X + 6, (float)r.Y, true, 8);
            var c = g.B.Project(3.5, -0.2);
            HowToArt.Badge(s, (float)c.X + 14, (float)c.Y - 6, true, 8);
        });

        // one patch bright, its creature on it; the others faded
        static string PatchPic(float w, float h) => Pic(w, h, s =>
        {
            var g = new Grid(s, 29, 116);
            g.Cushions(cell => Regions[cell] != 0);
            g.Solution("happy", 0);
            var m = g.Mid(Solved[0]);
            HowToArt.Badge(s, (float)m.X + 20, (float)m.Y - 16, true, 8);
        });

        // one creature with its eight neighbours ruled out; one put corner to corner with it: red
        static string TouchPic(float w, float h) => Pic(w, h, s =>
        {
            var g = new Grid(s, 29, 116);
            g.Cushions();
            int at = 5, bad = 10;
            foreach (int n in new[] { 0, 1, 2, 4, 6, 8, 9 }) g.X(n);
            g.Red(bad);
            g.Creature(at, Who[0]);
            var b = g.Creature(bad, Who[3], "sad");
            HowToArt.Badge(s, b.x + 14, b.top + 2, false, 8);
        });

        // ---- page 2 ---------------------------------------------------------------------------------------------------------
        // a finger tapping a creature onto a cell; ✕s on the cells ruled out
        static string TapPic(float w, float h) => Pic(w, h, s =>
        {
            var g = new Grid(s, 29, 116);
            g.Cushions();
            foreach (int n in new[] { 0, 2, 4, 5, 6 }) g.X(n);
            g.Creature(Solved[0], Who[0]);
            var c = g.Creature(Solved[1], Who[1]);
            HowToArt.Sparkle(s, c.x - 14, c.top - 2, 4);
            HowToArt.Sparkle(s, c.x + 2, c.top - 8, 3, "#ffffff");
            var m = g.Mid(Solved[1]);
            HowToArt.Hand(s, (float)m.X + 13, (float)m.Y + 9, 26, -12, true);
        });

        // a wrong one glowing red, a heart gone
        static string MistakePic(float w, float h) => Pic(w, h, s =>
        {
            var g = new Grid(s, 24, 116);
            g.Cushions();
            g.Creature(Solved[0], Who[0]);
            g.Red(6);
            var b = g.Creature(6, Who[1], "sad");
            HowToArt.Badge(s, b.x + 13, b.top + 2, false, 8);
            float size = 18, x0 = DW - 3 * (size + 3) - 6;
            for (int i = 0; i < 3; i++)
            {
                string heart = i < 2 ? SdArt.HeartFull(size) : SdArt.HeartEmpty(size, "rgba(91,58,41,0.4)");
                s.Raw(HowToArt.Nest(heart, $"h{i}-", x0 + i * (size + 3), 6));
            }
        });

        // the board solved, everyone happy, PERFECT!'s stamp across it
        static string PerfectPic(float w, float h) => Pic(w, h, s =>
        {
            var g = new Grid(s, 25, 117);
            g.Cushions();
            g.Solution("happy");
            var t = CardArt.Style(CardArt.Display, 15, "#e01e4a", 1.4f);
            float tw = UiSvg.BoxWidth("PERFECT!", t), sw = tw + 18, sh = UiSvg.LineBox(t) + 6;
            float cx = 124, cy = 17;
            s.Open($"transform=\"rotate(-8 {F(cx)} {F(cy)})\"");
            s.Box(cx - sw / 2, cy - sh / 2, sw, sh, new BoxStyle { Background = "rgba(255,255,255,0.94)", Radius = 9, BorderWidth = 3, BorderColor = "#e01e4a" });
            s.Text("PERFECT!", cx - tw / 2, cy - UiSvg.LineBox(t) / 2, t, tw, 0.5f);
            s.Close();
            HowToArt.Sparkle(s, cx - sw / 2 - 8, cy - 14, 5);
            HowToArt.Sparkle(s, cx + sw / 2 + 8, cy + 6, 6);
            HowToArt.Sparkle(s, cx + sw / 2 - 4, cy - 22, 3.5f, "#ffffff");
            HowToArt.Star(s, 146, 46, 14);
            HowToArt.Star(s, 161, 41, 16);
            HowToArt.Star(s, 176, 46, 14);
        });

        // the hearts gone, a wrong one glowing red; the save's two ways: an ad, gems
        static string SavePic(float w, float h) => Pic(w, h, s =>
        {
            s.Open("transform=\"translate(-26 0)\"");
            var g = new Grid(s, 24, 116);
            g.Cushions();
            g.Creature(Solved[0], Who[0], "sad");
            g.Red(6);
            g.Creature(6, Who[1], "sad");
            s.Close();
            float size = 18;
            float x0 = DW - 3 * (size + 3) - 6;
            for (int i = 0; i < 3; i++)
                s.Raw(HowToArt.Nest(SdArt.HeartEmpty(size, "rgba(91,58,41,0.4)"), $"h{i}-", x0 + i * (size + 3), 6));
            HowToArt.Chip(s, 148, 56, "▶ AD", 12, HowToArt.Green);
            HowToArt.Chip(s, 148, 86, "GEMS", 12, "#7b5cff");
        });

        // the clock with its two ticks (3 ★ before the first, 2 ★ before the second); ✕s on the board, solved
        static string ClockPic(float w, float h) => Pic(w, h, s =>
        {
            float bw = 150, bx = (DW - bw) / 2, by = 0;
            s.Raw(HowToArt.Nest(SdArt.Bar(0.68, 0, bw), "bar-", bx, by));
            var ticks = new (float frac, int stars)[] { (0.5f, 3), (0.24f, 2) };
            for (int k = 0; k < ticks.Length; k++)
            {
                float mx = bx + 4.5f + (bw - 9) * ticks[k].frac;
                s.Raw(HowToArt.Nest(SdArt.Tick(), $"t{k}-", mx - 1.5f, by + 10));
                float st = 10, x0 = mx - (ticks[k].stars - 1) * st * 0.55f;
                for (int i = 0; i < ticks[k].stars; i++) HowToArt.Star(s, x0 + i * st * 1.1f, by + 42, st);
            }
            var g = new Grid(s, 17, 117);
            g.Cushions();
            foreach (int n in new[] { 0, 2, 4, 5, 6 }) g.X(n);
            g.Solution("happy");
        });

        // the map itself (2026-12-17, the user: "instead of the door, show from the map itself the current level you are on
        // and then the next one that gets unlocked later"): its wooden floor and its level buttons (MapArt.Node: one done
        // with its ★, the one you're on, the next room's first, padlocked) joined by their dots, the room's star gate
        // (MapArt.Gate: have/need) over the locked one, and the ★ you won going to it
        static string GatePic(float w, float h) => HowToArt.Fit(w, h, DW, DH, s =>
        {
            // (the map's room: the wall's skirting up top, the floor's planks below; past the design box, no edges)
            s.Box(0, 0, s.W, s.H, new BoxStyle { Gradient = new[] { "#e7b678", "#d79b5c" } });
        }, s =>
        {
            s.Box(-60, -60, DW + 120, 72, new BoxStyle { Background = "#fbe9d2" });
            s.Box(-60, 10, DW + 120, 5, new BoxStyle { Background = "#a8693a" });
            var planks = new System.Text.StringBuilder();
            for (int r = 0; r < 6; r++)
            {
                float py = 15 + r * 22;
                planks.Append($"M-60 {F(py + 22)}H{F(DW + 60)}");
                for (int c = -2; c < 8; c++) planks.Append($"M{F(c * 34 + (r % 2) * 17)} {F(py)}V{F(py + 22)}");
            }
            s.Raw($"<path d=\"{planks}\" fill=\"none\" stroke=\"#c4884d\" stroke-width=\"1.2\"/>");
            const float k = 0.62f, n = SquishSquad.Games.Shared.MapArt.NODE * k;
            string tier = SquishSquad.Games.Shared.LevelMap.TIER_COLORS[0];
            const float y = 54;
            (float x, int lv, string state)[] nodes = { (10, 11, "done"), (68, 12, "current"), (126, 13, "locked") };
            // the dots between them (the map's: three, the path's colour)
            for (int i = 0; i < 2; i++)
            {
                float ax = nodes[i].x + n, bx = nodes[i + 1].x, cy = y + n / 2;
                for (int d = 1; d <= 3; d++) s.Raw($"<circle cx=\"{F(ax + (bx - ax) * d / 4f)}\" cy=\"{F(cy)}\" r=\"2.6\" fill=\"#fff3dc\"/>");
            }
            foreach (var (x, lv, state) in nodes)
                s.Raw(HowToArt.Nest(SquishSquad.Games.Shared.MapArt.Node(lv, state, 3, tier), $"n{lv}-", x, y, $"scale({F(k)})"));
            // the gate's pill over the locked one (kept inside the picture), the ★ going to it from the done one
            var (gate, gw, gh) = SquishSquad.Games.Shared.MapArt.Gate(26, 23);
            const float gk = 0.6f;
            float gx = Math.Min(nodes[2].x + n / 2 - gw * gk / 2, DW - 4 - gw * gk), gy = y - gh * gk - 7;
            HowToArt.Arc(s, nodes[0].x + n / 2 + 4, y - 3, gx - 3, gy + gh * gk / 2, 16, HowToArt.Gold);
            HowToArt.Star(s, nodes[0].x + n / 2 + 18, y - 22, 12);
            s.Raw(HowToArt.Nest(gate, "gate-", gx, gy, $"scale({F(gk)})"));
            HowToArt.Sparkle(s, gx - 8, gy - 4, 4);
            HowToArt.Sparkle(s, nodes[1].x + n + 2, y - 6, 3.5f, "#ffffff");
        });
    }
}
