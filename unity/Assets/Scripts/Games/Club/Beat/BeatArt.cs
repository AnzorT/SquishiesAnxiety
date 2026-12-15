// Drop the Beat's drawings (2026-12-11), ported from the sketch's game.js markup (prototypes/dance-club/src): the club
// laid over the room (the black floor, the dark and its vignette, the dance floor's frame and tiles, the disco ball: baked
// into the room's two pictures by tools/unity/club-beat-test, Bake), the speaker stacks, the lights (pools, beams, lasers,
// the floor's glowing edge), the dancers' rings, the DJ booth (the table, its wings, the slots and the links between them,
// the score / hype bar, PLAY and STOP, the song cards, the now-playing card), the orbs, the hint and the dragged song.
// The pictures the game tints or moves (the tiles, the lights, the speakers' glow...) are drawn once in white and coloured
// as they're shown (BeatSprites); nothing here is drawn again each frame. Everything is in the stage's px (1170 x 540)
// unless it says otherwise. Pure C#.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SquishSquad.Ui;

namespace SquishSquad.Games.Club.Beat
{
    /// <summary>A drawing in its own box: markup W x H (its px), standing for the stage box X, Y, Bw, Bh (K px a stage px).</summary>
    public struct BeatPic
    {
        public string Svg; public float W, H; public double X, Y, K;
        public double Bw => W / K; public double Bh => H / K;
    }

    public static class BeatArt
    {
        public const string Fr = "Fredoka_700Bold", Nu = "Nunito_800ExtraBold", BR2 = "#6e3c1b";
        public static string F(double v) => UiSvg.F(v);
        static string F1(double v) => v.ToString("0.0", CultureInfo.InvariantCulture);

        // ---- a drawing in a box of the stage, at K px a stage px ----
        public sealed class Pen
        {
            public readonly UiSvg S; readonly double _x, _y, _k;
            public Pen(double x, double y, double w, double h, double k)
            {
                _x = x; _y = y; _k = k;
                S = new UiSvg((float)Math.Ceiling(w * k), (float)Math.Ceiling(h * k));
                S.Open($"transform=\"scale({F(k)}) translate({F(-x)} {F(-y)})\"");
            }
            public Pen Raw(string s) { S.Raw(s); return this; }
            public Pen Def(string s) { S.Def(s); return this; }
            public BeatPic Done() { S.Close(); return new BeatPic { Svg = S.Markup, W = S.W, H = S.H, X = _x, Y = _y, K = _k }; }
            /// <summary>A line of text, its baseline at y; anchor 0 start, 0.5 middle, 1 end; an edge (CSS -webkit-text-stroke
            /// with paint-order stroke: `edgeW` px wide, half of it outside).</summary>
            public Pen Text(string text, double x, double y, string font, double size, string fill, double anchor = 0, string edge = null, double edgeW = 0, double ls = 0, double opacity = 1)
            {
                if (string.IsNullOrEmpty(text)) return this;
                var st = new TextStyle { Font = font, Size = (float)size, LetterSpacing = (float)ls };
                double w = UiSvg.Width(text, st), x0 = x - w * anchor;
                if (opacity < 1) S.Open($"opacity=\"{F(opacity)}\"");
                if (edge != null && edgeW > 0)
                {
                    var f = UiFont.Get(font); double gk = size / f.UnitsPerEm;
                    S.Glyphs(text, (float)x0, (float)y, font, (float)size, (float)ls, edge, $"stroke=\"{edge}\" stroke-width=\"{F(edgeW / gk)}\" stroke-linejoin=\"round\"");
                }
                S.Glyphs(text, (float)x0, (float)y, font, (float)size, (float)ls, fill);
                if (opacity < 1) S.Close();
                return this;
            }
        }
        public static double TextW(string text, string font, double size, double ls = 0) => UiSvg.Width(text, new TextStyle { Font = font, Size = (float)size, LetterSpacing = (float)ls });

        public static string Pts(IEnumerable<(double x, double y)> a)
        {
            var sb = new StringBuilder(); bool first = true;
            foreach (var p in a) { if (!first) sb.Append(' '); first = false; sb.Append(F1(p.x)).Append(' ').Append(F1(p.y)); }
            return sb.ToString();
        }
        public static string RR(double x, double y, double w, double h, double r) =>
            $"M{F1(x + r)} {F1(y)}H{F1(x + w - r)}Q{F1(x + w)} {F1(y)} {F1(x + w)} {F1(y + r)}V{F1(y + h - r)}Q{F1(x + w)} {F1(y + h)} {F1(x + w - r)} {F1(y + h)}H{F1(x + r)}Q{F1(x)} {F1(y + h)} {F1(x)} {F1(y + h - r)}V{F1(y + r)}Q{F1(x)} {F1(y)} {F1(x + r)} {F1(y)}Z";
        static string Neon(string d, string c, double w) =>
            $"<path d=\"{d}\" fill=\"none\" stroke=\"{c}\" stroke-width=\"{F(w * 4)}\" stroke-opacity=\".18\" stroke-linejoin=\"round\"/><path d=\"{d}\" fill=\"none\" stroke=\"{c}\" stroke-width=\"{F(w)}\" stroke-linejoin=\"round\"/>";

        /// <summary>A CSS colour mixed with white (t &gt; 0) or black (t &lt; 0) by |t| (CSS color-mix in srgb).</summary>
        public static string Mix(string hex, double t)
        {
            ParseHex(hex, out double r, out double g, out double b);
            double to = t > 0 ? 255 : 0, a = Math.Abs(t);
            int R(double c) => (int)Math.Round(c + (to - c) * a);
            return "#" + R(r).ToString("x2") + R(g).ToString("x2") + R(b).ToString("x2");
        }
        public static void ParseHex(string hex, out double r, out double g, out double b)
        {
            r = g = b = 255;
            if (string.IsNullOrEmpty(hex) || hex[0] != '#') return;
            // (by hand: read every frame for the lights' colours, nothing allocated)
            if (hex.Length == 4) { r = Hx(hex[1]) * 17; g = Hx(hex[2]) * 17; b = Hx(hex[3]) * 17; return; }
            if (hex.Length < 7) return;
            r = Hx(hex[1]) * 16 + Hx(hex[2]); g = Hx(hex[3]) * 16 + Hx(hex[4]); b = Hx(hex[5]) * 16 + Hx(hex[6]);
        }
        static int Hx(char c) => c >= '0' && c <= '9' ? c - '0' : c >= 'a' && c <= 'f' ? c - 'a' + 10 : c >= 'A' && c <= 'F' ? c - 'A' + 10 : 0;

        // ================================================================================================================
        // the room's two pictures (baked: tools/unity/club-beat-test bake): the house's Dance Room with the club laid over it
        // as the sketch lays it before PLAY: its checkered floor painted black, the dark (`dim` 0.8 idle, 0.6 at full hype:
        // the lit picture), the vignette, the dance floor (its frame, the 48 tiles dim) and the disco ball at rest
        // ================================================================================================================
        static string Arc(double x0, double x1, double y, double rx, double ry) => $"M{F1(x0)} {F1(y)} A{F1(rx)} {F1(ry)} 0 0 1 {F1(x1)} {F1(y)}";
        static readonly string EdgeD = Arc(BeatStage.RX(-174), BeatStage.RX(1026), BeatStage.RY(400), BeatStage.FRX, BeatStage.FRY);
        static readonly string WallArc = Arc(BeatStage.RX(-174), BeatStage.RX(1026), BeatStage.RY(270) - BeatStage.WallUp, BeatStage.FRX, BeatStage.FRY);

        /// <summary>The black floor over the room's checkered one (game.js buildFloor floorL).</summary>
        public static string FloorLayer()
        {
            double x0 = BeatStage.RX(-174) + 3, x1 = BeatStage.RX(1026) - 3, yb = BeatStage.RY(400);
            string arc = Arc(x0, x1, yb, BeatStage.FRX - 3, BeatStage.FRY - 3), area = $"{arc} L{F1(x1)} 560 L{F1(x0)} 560Z";
            return "<defs><radialGradient id=\"dbFl\" gradientUnits=\"userSpaceOnUse\" cx=\"585\" cy=\"420\" r=\"600\"><stop offset=\"0\" stop-color=\"#1e1938\"/><stop offset=\".5\" stop-color=\"#0e0b1d\"/><stop offset=\"1\" stop-color=\"#040308\"/></radialGradient>" +
                "<linearGradient id=\"dbFg\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff\" stop-opacity=\".07\"/><stop offset=\".5\" stop-color=\"#fff\" stop-opacity=\"0\"/></linearGradient></defs>" +
                $"<path d=\"{area}\" fill=\"url(#dbFl)\"/><path d=\"{area}\" fill=\"url(#dbFg)\"/><path d=\"{arc}\" fill=\"none\" stroke=\"#000\" stroke-opacity=\".55\" stroke-width=\"3\"/>";
        }
        /// <summary>The club's dark (multiplied over the room and the floor: game.js dimL), at `dim` (0.8 before PLAY).</summary>
        public static string DimLayer(double dim) =>
            "<defs><radialGradient id=\"dbVig\" cx=\"50%\" cy=\"42%\" r=\"70%\"><stop offset=\"55%\" stop-color=\"#fff\"/><stop offset=\"100%\" stop-color=\"#3a2a60\"/></radialGradient>" +
            $"<clipPath id=\"dbRoomClip\"><path d=\"{WallArc} L1420 600 L-250 600 Z\"/></clipPath><clipPath id=\"dbDomeClip\"><path d=\"{WallArc} L1420 -120 L-250 -120 Z\"/></clipPath></defs>" +
            $"<rect width=\"1170\" height=\"540\" fill=\"#2a1450\" opacity=\"{F(dim)}\" clip-path=\"url(#dbRoomClip)\"/><rect width=\"1170\" height=\"540\" fill=\"#2a1450\" opacity=\".22\" clip-path=\"url(#dbDomeClip)\"/><rect width=\"1170\" height=\"540\" fill=\"url(#dbVig)\" clip-path=\"url(#dbRoomClip)\"/>";

        static (double, double)[] Quad(int c, int r, double inset = 0)
        {
            var a = BeatStage.DfPt(c, r); var b = BeatStage.DfPt(c + 1, r); var cc = BeatStage.DfPt(c + 1, r + 1); var d = BeatStage.DfPt(c, r + 1);
            if (inset <= 0) return new[] { a, b, cc, d };
            double mx = (a.x + b.x + cc.x + d.x) / 4, my = (a.y + b.y + cc.y + d.y) / 4;
            (double, double) In((double x, double y) p) { double dx = p.x - mx, dy = p.y - my, l = Math.Sqrt(dx * dx + dy * dy); return (p.x - dx / l * inset, p.y - dy / l * inset * 0.6); }
            return new[] { In(a), In(b), In(cc), In(d) };
        }
        static (double, double)[] DfOut()
        {
            double hw0 = BeatStage.DfHalfW(BeatStage.DfRows[0]), hw1 = BeatStage.DfHalfW(BeatStage.DfRows[6]), ya = BeatStage.DfRows[0] - 5, yz = BeatStage.DfRows[6] + 5;
            return new[] { (585 - hw0 - 11, ya), (585 + hw0 + 11, ya), (585 + hw1 + 16, yz), (585 - hw1 - 16, yz) };
        }
        public static (double, double)[] DfInner()
        {
            double hw0 = BeatStage.DfHalfW(BeatStage.DfRows[0]), hw1 = BeatStage.DfHalfW(BeatStage.DfRows[6]), ya = BeatStage.DfRows[0] - 5, yz = BeatStage.DfRows[6] + 5;
            return new[] { (585 - hw0 - 3, ya + 7), (585 + hw0 + 3, ya + 7), (585 + hw1 + 5, yz), (585 - hw1 - 5, yz) };
        }
        /// <summary>The dance floor's frame (its shadow, its dark base and metal trim): under the tiles.</summary>
        public static string DanceFrame()
        {
            var o = DfOut(); var sh = new (double, double)[4]; for (int i = 0; i < 4; i++) sh[i] = (o[i].Item1, o[i].Item2 + 4);
            return $"<polygon points=\"{Pts(sh)}\" fill=\"#000\" fill-opacity=\".55\"/><polygon points=\"{Pts(o)}\" fill=\"#0a0716\" stroke=\"#8a85b4\" stroke-width=\"2.6\" stroke-linejoin=\"round\" stroke-opacity=\".85\"/>";
        }
        /// <summary>The 48 tiles at rest (dim) and the inner trim at rest.</summary>
        public static string IdleTiles()
        {
            var sb = new StringBuilder();
            sb.Append($"<polygon points=\"{Pts(DfInner())}\" fill=\"none\" stroke=\"#8c86c0\" stroke-width=\"1.6\" stroke-linejoin=\"round\" stroke-opacity=\".45\"/>");
            for (int r = 0; r < BeatStage.DfTileRows; r++)
                for (int c = 0; c < BeatStage.DfCols; c++)
                    sb.Append($"<polygon points=\"{Pts(Quad(c, r))}\" fill=\"{((r + c) % 2 == 1 ? BeatStage.TileA : BeatStage.TileB)}\" stroke=\"#06040d\" stroke-width=\"2\" stroke-linejoin=\"round\"/>");
            return sb.ToString();
        }
        /// <summary>The disco ball at rest (game.js's ball: its rod, its mirror tiles clipped to it, its shade); `rowOnly`:
        /// just the tiles' rows, unclipped (the piece that slides under the ball's clip in the song).</summary>
        public static string Ball(bool rowOnly = false)
        {
            double x = BeatStage.BallX, y = BeatStage.BallY, r = BeatStage.BallR, t = BeatStage.BallT;
            int cols = (int)Math.Ceiling(4 * r / t) + 2, rows = (int)Math.Ceiling(2 * r / t);
            var tiles = new StringBuilder();
            for (int j = 0; j < rows; j++)
                for (int i = 0; i < cols; i++)
                {
                    double v = 0.35 + 0.65 * ((i * 7 + j * 13) % 11) / 10.0; int c = (int)Math.Round(120 + 120 * v);
                    tiles.Append($"<rect x=\"{F1(x - r - t + i * t)}\" y=\"{F1(y - r + j * t)}\" width=\"{F(t - 1)}\" height=\"{F(t - 1)}\" fill=\"rgb({c},{c},{Math.Min(255, c + 25)})\"/>");
                }
            if (rowOnly) return $"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r + 0.8)}\" fill=\"#3a3844\"/>" + tiles;
            return $"<defs><clipPath id=\"dbBallC\"><circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r)}\"/></clipPath>" + BallShadeDef + "</defs>" +
                $"<rect x=\"{F(x - 1.5)}\" y=\"-20\" width=\"3\" height=\"{F(y - r + 22)}\" fill=\"#8a8794\"/><rect x=\"{F(x - 4)}\" y=\"{F(y - r - 5)}\" width=\"8\" height=\"6\" rx=\"1.5\" fill=\"#55525e\"/>" +
                $"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r + 0.8)}\" fill=\"#3a3844\"/><g clip-path=\"url(#dbBallC)\">{tiles}</g>" + BallShade;
        }
        const string BallShadeDef = "<radialGradient id=\"dbBallS\" cx=\".38\" cy=\".32\" r=\".75\"><stop offset=\"0\" stop-color=\"#fff\" stop-opacity=\".15\"/><stop offset=\".6\" stop-color=\"#000\" stop-opacity=\".1\"/><stop offset=\"1\" stop-color=\"#000\" stop-opacity=\".65\"/></radialGradient>";
        static string BallShade => $"<circle cx=\"{F(BeatStage.BallX)}\" cy=\"{F(BeatStage.BallY)}\" r=\"{F(BeatStage.BallR)}\" fill=\"url(#dbBallS)\"/>";
        /// <summary>The ball's shade alone (over the sliding tiles in the song).</summary>
        public static BeatPic BallShadePic(double k)
        {
            double r = BeatStage.BallR + 1;
            return new Pen(BeatStage.BallX - r, BeatStage.BallY - r, 2 * r, 2 * r, k).Def(BallShadeDef).Raw(BallShade).Done();
        }
        /// <summary>The ball's tiles, a row wider than the ball (slid sideways by up to a tile in the song; cut to the ball).</summary>
        public static BeatPic BallRowPic(double k)
        {
            double r = BeatStage.BallR, t = BeatStage.BallT;
            return new Pen(BeatStage.BallX - r - t - 2, BeatStage.BallY - r - 2, 2 * r + 3 * t + 4, 2 * r + 4, k).Raw(Ball(true)).Done();
        }
        /// <summary>A glint on the ball (white, faded in the song).</summary>
        public static BeatPic GlintPic(double k) =>
            new Pen(-12, -12, 24, 24, k).Def("<radialGradient id=\"dbBallG\"><stop offset=\"0\" stop-color=\"#fff\"/><stop offset=\".25\" stop-color=\"#fff\" stop-opacity=\".8\"/><stop offset=\"1\" stop-color=\"#fff\" stop-opacity=\"0\"/></radialGradient>")
                .Raw("<circle r=\"9\" fill=\"url(#dbBallG)\"/><path d=\"M-11 0H11M0 -11V11\" stroke=\"#fff\" stroke-width=\"1.3\" stroke-linecap=\"round\"/>").Done();
        public static Cell Glint() => C("glint", -12, -12, 24, 24, 2.5, "<circle r=\"9\" fill=\"url(#dbBallG)\"/><path d=\"M-11 0H11M0 -11V11\" stroke=\"#fff\" stroke-width=\"1.3\" stroke-linecap=\"round\"/>",
            "<radialGradient id=\"dbBallG\"><stop offset=\"0\" stop-color=\"#fff\"/><stop offset=\".25\" stop-color=\"#fff\" stop-opacity=\".8\"/><stop offset=\"1\" stop-color=\"#fff\" stop-opacity=\"0\"/></radialGradient>");
        public static readonly (double u, double v)[] Glints = { (-0.45, -0.5), (0.3, -0.15), (-0.1, 0.4), (0.55, 0.35) };

        /// <summary>The bake (one picture over the room's: `room` its href): what's under the squad before PLAY. `lit`: the
        /// dark lifted as at full hype (0.6), else as at rest (0.8).</summary>
        public static string Bake(string room, bool lit, double w = 1170, double h = 540) =>
            $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(w)}\" height=\"{F(h)}\" viewBox=\"0 0 1170 540\">" +
            $"<image href=\"{room}\" x=\"0\" y=\"0\" width=\"1170\" height=\"540\" preserveAspectRatio=\"none\"/>" + FloorLayer() +
            $"<g style=\"mix-blend-mode:multiply\">{DimLayer(lit ? 0.6 : 0.8)}</g>" + DanceFrame() + IdleTiles() + Ball() + "</svg>";

        /// <summary>The dance floor's base in the song (its frame, the tiles' dark gaps): over the baked tiles, under the lit ones.</summary>
        public static BeatPic DanceBase(double k)
        {
            var o = DfOut();
            return new Pen(o[3].Item1 - 3, o[0].Item2 - 3, o[2].Item1 - o[3].Item1 + 6, o[2].Item2 - o[0].Item2 + 10, k).Raw(DanceFrame()).Done();
        }

        // ================================================================================================================
        // the pictures drawn once in white and coloured as they're shown (BeatSprites' art cells). Each is in its own
        // coordinates: Box its x, y, w, h there.
        // ================================================================================================================
        public sealed class Cell { public string Name, Markup; public double X, Y, W, H, K; }
        static Cell C(string name, double x, double y, double w, double h, double k, string body, string defs = "") =>
            new Cell { Name = name, X = x, Y = y, W = w, H = h, K = k, Markup = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(w)}\" height=\"{F(h)}\" viewBox=\"{F(x)} {F(y)} {F(w)} {F(h)}\" overflow=\"visible\"><defs>{defs}</defs>{body}</svg>" };

        /// <summary>The lit tiles (one cell a tile, inset off its neighbours: the base's dark gaps between), stage coordinates.</summary>
        public static Cell Tile(int c, int r)
        {
            var q = Quad(c, r, 1.2);
            double x0 = double.MaxValue, y0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue;
            foreach (var (x, y) in q) { x0 = Math.Min(x0, x); y0 = Math.Min(y0, y); x1 = Math.Max(x1, x); y1 = Math.Max(y1, y); }
            x0 = Math.Floor(x0) - 1; y0 = Math.Floor(y0) - 1; x1 = Math.Ceiling(x1) + 1; y1 = Math.Ceiling(y1) + 1;
            return C("tile " + c + "," + r, x0, y0, x1 - x0, y1 - y0, 1.6, $"<polygon points=\"{Pts(q)}\" fill=\"#fff\" stroke=\"#fff\" stroke-width=\".8\" stroke-linejoin=\"round\"/>");
        }
        /// <summary>The dance floor's inner trim (lit in the song: the club's colour).</summary>
        public static Cell Trim()
        {
            var q = DfInner();
            return C("trim", q[3].Item1 - 3, q[0].Item2 - 3, q[2].Item1 - q[3].Item1 + 6, q[2].Item2 - q[0].Item2 + 6, 1.6, $"<polygon points=\"{Pts(q)}\" fill=\"none\" stroke=\"#fff\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/>");
        }
        /// <summary>The floor's glowing back edge (game.js edgeL: three strokes).</summary>
        public static Cell Edge()
        {
            double top = BeatStage.RY(400) - BeatStage.FRY;
            return C("edge", -10, top - 14, 1190, BeatStage.RY(400) - top + 28, 0.8,
                $"<path d=\"{EdgeD}\" fill=\"none\" stroke=\"#fff\" stroke-width=\"22\" stroke-opacity=\".22\"/><path d=\"{EdgeD}\" fill=\"none\" stroke=\"#fff\" stroke-width=\"7\" stroke-opacity=\".55\"/><path d=\"{EdgeD}\" fill=\"none\" stroke=\"#fff\" stroke-width=\"2.4\"/>");
        }
        /// <summary>A pool of light (an ellipse 150 x 46, about 0, 0).</summary>
        public static Cell Pool() => C("pool", -150, -46, 300, 92, 0.5, "<ellipse rx=\"150\" ry=\"46\" fill=\"url(#dbPool)\"/>",
            "<radialGradient id=\"dbPool\"><stop offset=\"0\" stop-color=\"#fff\" stop-opacity=\".85\"/><stop offset=\"1\" stop-color=\"#fff\" stop-opacity=\"0\"/></radialGradient>");
        /// <summary>A beam from its lamp (at 0, 0) down, and the lamp's spot.</summary>
        public static Cell Beam() => C("beam", -192, -10, 384, 572, 0.35, "<path d=\"M-14 0L14 0L190 560L-190 560Z\" fill=\"url(#dbBeam)\"/>",
            "<linearGradient id=\"dbBeam\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff\" stop-opacity=\".7\"/><stop offset=\".85\" stop-color=\"#fff\" stop-opacity=\"0\"/></linearGradient>");
        public static Cell BeamSpot() => C("beam spot", -10, -10, 20, 20, 2, "<circle r=\"9\" fill=\"#fff\" opacity=\".55\"/>");
        /// <summary>A laser from 0, 0 along x (300 long: shown 5x as long).</summary>
        public static Cell Laser() => C("laser", -5, -5, 310, 10, 2,
            "<line x2=\"300\" stroke=\"#fff\" stroke-width=\"8\" stroke-opacity=\".14\" stroke-linecap=\"round\"/><line x2=\"300\" stroke=\"#fff\" stroke-width=\"2.2\" stroke-linecap=\"round\"/>");
        /// <summary>A plain white square (the strobe, confetti).</summary>
        public static Cell White() => C("white", 0, 0, 8, 8, 1, "<rect width=\"8\" height=\"8\" fill=\"#fff\"/>");
        /// <summary>A spark (a white dot).</summary>
        public static Cell Dot() => C("dot", -10, -10, 20, 20, 2, "<circle r=\"10\" fill=\"#fff\"/>");

        // ---- the speaker stacks (game.js speakerSVG: black wood cabinets turned 30 degrees, woofers with glowing rims) ----
        // The stack's own drawing (viewBox 0 -16 150 256) for side L or R: its body (`part` "body": what's dark at rest: the
        // rims faint magenta), its rims and halos in white ("rims"), its front faces' wash ("lite") and its floor glow
        // ("glow"); and each woofer's cone ("cone0".."cone2", about its own middle: they pulse on the beat).
        static string FM(double yt) => $"matrix(.87 -.1087 0 1 50 {F(yt)})";
        static string SM(double yt) => $"matrix(-.5 -.0909 0 1 50 {F(yt)})";
        /// <summary>The woofers (front face, its top y, the woofer's centre and radius in the face's own units).</summary>
        public static readonly (double yt, double cx, double cy, double r)[] Woofers = { (104, 46, 108 / 2.0 - 2, 35), (14, 46, 58, 26) };
        static string SpeakerDefs(string sd) =>
            $"<linearGradient id=\"wf{sd}\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2e2629\"/><stop offset=\".5\" stop-color=\"#1a1417\"/><stop offset=\"1\" stop-color=\"#0f0b0d\"/></linearGradient>" +
            $"<linearGradient id=\"ws{sd}\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#1b1518\"/><stop offset=\"1\" stop-color=\"#070507\"/></linearGradient>" +
            $"<linearGradient id=\"wt{sd}\" x1=\"0\" y1=\"1\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#4a4046\"/><stop offset=\"1\" stop-color=\"#2a2328\"/></linearGradient>" +
            $"<radialGradient id=\"cn{sd}\" cx=\".42\" cy=\".36\" r=\".75\"><stop offset=\"0\" stop-color=\"#3b3942\"/><stop offset=\".55\" stop-color=\"#16151a\"/><stop offset=\"1\" stop-color=\"#070709\"/></radialGradient>" +
            $"<radialGradient id=\"dc{sd}\" cx=\".4\" cy=\".35\" r=\".8\"><stop offset=\"0\" stop-color=\"#55525e\"/><stop offset=\"1\" stop-color=\"#0d0c10\"/></radialGradient>" +
            $"<radialGradient id=\"sh{sd}\"><stop offset=\"0\" stop-color=\"#000\" stop-opacity=\".85\"/><stop offset=\".6\" stop-color=\"#000\" stop-opacity=\".4\"/><stop offset=\"1\" stop-color=\"#000\" stop-opacity=\"0\"/></radialGradient>" +
            $"<filter id=\"bl{sd}\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"2\"/></filter><filter id=\"bg{sd}\" x=\"-30%\" y=\"-100%\" width=\"160%\" height=\"300%\"><feGaussianBlur stdDeviation=\"5\"/></filter>";
        static string Grain(double w, double hc)
        {
            var sb = new StringBuilder(); double[] us = { 0.18, 0.37, 0.52, 0.71, 0.88 };
            for (int i = 0; i < us.Length; i++) sb.Append($"<path d=\"M0 {F1(hc * us[i])}Q{F(w / 2)} {F1(hc * us[i] + (i % 2 == 1 ? 3 : -3))} {F(w)} {F1(hc * us[i] - 1)}\" fill=\"none\" stroke=\"#fff\" stroke-opacity=\".035\" stroke-width=\"1.2\"/>");
            return sb.ToString();
        }
        static string Caps(double w, double hc)
        {
            var sb = new StringBuilder();
            foreach (var (x, y) in new[] { (0.0, 0.0), (w - 7, 0.0), (0.0, hc - 7), (w - 7, hc - 7) }) sb.Append($"<rect x=\"{F(x)}\" y=\"{F(y)}\" width=\"7\" height=\"7\" rx=\"1.5\" fill=\"#46434c\" fill-opacity=\".7\"/>");
            return sb.ToString();
        }
        static string Cone(string sd, double cx, double cy, double r) =>
            $"<circle cx=\"{F(cx)}\" cy=\"{F(cy)}\" r=\"{F(r - 4)}\" fill=\"url(#cn{sd})\"/><circle cx=\"{F(cx)}\" cy=\"{F(cy)}\" r=\"{F1(r * 0.7)}\" fill=\"none\" stroke=\"#000\" stroke-opacity=\".4\" stroke-width=\"1.6\"/><circle cx=\"{F(cx)}\" cy=\"{F(cy)}\" r=\"{F1(r * 0.48)}\" fill=\"none\" stroke=\"#fff\" stroke-opacity=\".05\" stroke-width=\"1.4\"/>" +
            $"<circle cx=\"{F(cx)}\" cy=\"{F(cy)}\" r=\"{F1(r * 0.27)}\" fill=\"url(#dc{sd})\"/>";
        static string Driver(string sd, string part, double cx, double cy, double r)
        {
            if (part == "rims") return $"<circle cx=\"{F(cx)}\" cy=\"{F(cy)}\" r=\"{F(r)}\" fill=\"none\" stroke=\"#fff\" stroke-width=\"6\" stroke-opacity=\".3\" filter=\"url(#bl{sd})\"/><circle cx=\"{F(cx)}\" cy=\"{F(cy)}\" r=\"{F(r - 0.5)}\" fill=\"none\" stroke=\"#fff\" stroke-width=\"2\"/>";
            if (part != "body") return "";
            return $"<circle cx=\"{F(cx)}\" cy=\"{F(cy + 1.5)}\" r=\"{F(r + 3)}\" fill=\"#000\" fill-opacity=\".5\"/><circle cx=\"{F(cx)}\" cy=\"{F(cy)}\" r=\"{F(r + 2)}\" fill=\"#0a090c\" stroke=\"#2c2931\" stroke-width=\"2.4\"/>" +
                $"<circle cx=\"{F(cx)}\" cy=\"{F(cy)}\" r=\"{F(r)}\" fill=\"none\" stroke=\"#ff3fb0\" stroke-width=\"6\" stroke-opacity=\".08\" filter=\"url(#bl{sd})\"/><circle cx=\"{F(cx)}\" cy=\"{F(cy)}\" r=\"{F(r - 0.5)}\" fill=\"none\" stroke=\"#ff3fb0\" stroke-width=\"2\" stroke-opacity=\".22\"/>" +
                Cone(sd, cx, cy, r) + $"<ellipse cx=\"{F1(cx - r * 0.3)}\" cy=\"{F1(cy - r * 0.42)}\" rx=\"{F1(r * 0.42)}\" ry=\"{F1(r * 0.17)}\" fill=\"#fff\" fill-opacity=\".07\" transform=\"rotate(-30 {F1(cx - r * 0.3)} {F1(cy - r * 0.42)})\"/>";
        }
        static string Front(string sd, string part, double yt, double hc, bool sub)
        {
            var sb = new StringBuilder($"<g transform=\"{FM(yt)}\">");
            if (part == "body")
            {
                sb.Append($"<rect width=\"92\" height=\"{F(hc)}\" rx=\"3\" fill=\"url(#wf{sd})\"/>").Append(Grain(92, hc)).Append($"<rect x=\"3\" y=\"3\" width=\"86\" height=\"{F(hc - 6)}\" rx=\"3\" fill=\"none\" stroke=\"#fff\" stroke-opacity=\".07\"/>");
                if (!sub) sb.Append("<rect x=\"27\" y=\"6\" width=\"38\" height=\"17\" rx=\"4\" fill=\"#0b0a0d\" stroke=\"#2b2830\" stroke-width=\"1.6\"/><ellipse cx=\"46\" cy=\"14.5\" rx=\"13\" ry=\"6\" fill=\"#050406\"/><ellipse cx=\"46\" cy=\"14.5\" rx=\"13\" ry=\"6\" fill=\"none\" stroke=\"#ff3fb0\" stroke-width=\"1.4\" stroke-opacity=\".22\"/>");
            }
            if (part == "rims" && !sub) sb.Append("<ellipse cx=\"46\" cy=\"14.5\" rx=\"13\" ry=\"6\" fill=\"none\" stroke=\"#fff\" stroke-width=\"1.4\"/>");
            sb.Append(sub ? Driver(sd, part, 46, hc / 2 - 2, 35) : Driver(sd, part, 46, 58, 26));
            if (part == "body") sb.Append($"<rect x=\"34\" y=\"{F(hc - 9)}\" width=\"24\" height=\"3.6\" rx=\"1.8\" fill=\"#8a8794\" fill-opacity=\".32\"/>").Append(Caps(92, hc));
            if (part == "lite") sb.Append($"<rect width=\"92\" height=\"{F(hc)}\" rx=\"3\" fill=\"#fff\"/>");
            return sb.Append("</g>").ToString();
        }
        static string Side(string sd, double yt, double hc) =>
            $"<g transform=\"{SM(yt)}\"><rect width=\"88\" height=\"{F(hc)}\" rx=\"3\" fill=\"url(#ws{sd})\"/>{Grain(88, hc)}<rect x=\"30\" y=\"{F1(hc / 2 - 9)}\" width=\"28\" height=\"17\" rx=\"5\" fill=\"#030203\" stroke=\"#34313a\" stroke-width=\"1.4\"/><rect x=\"31\" y=\"{F1(hc / 2 - 8)}\" width=\"26\" height=\"3\" rx=\"1.5\" fill=\"#fff\" fill-opacity=\".08\"/>{Caps(88, hc)}</g>";
        /// <summary>A part of a speaker stack in its own drawing's units (viewBox 0 -16 150 256), side "L" or "R".</summary>
        public static Cell Speaker(string sd, string part)
        {
            string body;
            if (part == "body")
                body = $"<ellipse cx=\"58\" cy=\"216\" rx=\"104\" ry=\"19\" fill=\"url(#sh{sd})\" fill-opacity=\".7\"/><ellipse cx=\"68\" cy=\"213\" rx=\"66\" ry=\"8\" fill=\"url(#sh{sd})\"/>" +
                    Side(sd, 104, 108) + Front(sd, part, 104, 108, true) + "<path d=\"M50 212V104\" stroke=\"#fff\" stroke-opacity=\".1\" stroke-width=\"1.2\"/>" +
                    Side(sd, 14, 90) + Front(sd, part, 14, 90, false) +
                    $"<polygon points=\"50 14 6 6 86 -4 130 4\" fill=\"url(#wt{sd})\"/><path d=\"M6 6L86 -4L130 4L50 14Z\" fill=\"none\" stroke=\"#fff\" stroke-opacity=\".14\" stroke-width=\"1\"/><path d=\"M50 14L130 4\" stroke=\"#fff\" stroke-opacity=\".3\" stroke-width=\"1.3\"/><path d=\"M50 14V104\" stroke=\"#fff\" stroke-opacity=\".14\" stroke-width=\"1.2\"/>" +
                    "<path d=\"M6 110L50 118L130 108\" fill=\"none\" stroke=\"#000\" stroke-opacity=\".5\" stroke-width=\"1.5\"/>";
            else if (part == "glow") body = $"<ellipse cx=\"74\" cy=\"218\" rx=\"74\" ry=\"11\" fill=\"#fff\" filter=\"url(#bg{sd})\"/>";
            else body = Front(sd, part, 104, 108, true) + Front(sd, part, 14, 90, false);
            if (sd == "R") body = $"<g transform=\"translate(150 0) scale(-1 1)\">{body}</g>";
            double k = part == "body" ? 2.4 : part == "glow" ? 0.8 : 2;
            return C("speaker " + sd + " " + part, -40, -24, 230, 270, k, body, SpeakerDefs(sd));
        }
        /// <summary>A woofer's cone, about its centre (its own units: the front face's).</summary>
        public static Cell SpeakerCone(string sd, int w)
        {
            double r = Woofers[w].r;
            return C("cone " + sd + w, -r, -r, 2 * r, 2 * r, 2.4, Cone(sd, 0, 0, r), SpeakerDefs(sd));
        }
        /// <summary>Where a woofer's cone goes in its stack's drawing (viewBox units): the front face's matrix, then its centre.</summary>
        public static SquishSquad.Vector.Affine ConeAt(string sd, int w)
        {
            var (yt, cx, cy, r) = Woofers[w];
            var face = new SquishSquad.Vector.Affine(0.87, -0.1087, 0, 1, 50, yt) * SquishSquad.Vector.Affine.Translate(cx, cy);
            return sd == "R" ? SquishSquad.Vector.Affine.Translate(150, 0) * SquishSquad.Vector.Affine.ScaleBy(-1, 1) * face : face;
        }

        // ---- the dancers' rings and footprints (game.js lineUp's ringL), about the dancer's feet ----
        public static BeatPic Ring(int i, double s, double k)
        {
            string c = BeatStage.PCol[i % BeatStage.PCol.Length];
            double rx = s * 0.46, ry = s * 0.13;
            return new Pen(-rx - 2, -ry - 2, 2 * rx + 4, 2 * ry + 4, k)
                .Def($"<radialGradient id=\"dbRg{i}\"><stop offset=\".55\" stop-color=\"{c}\" stop-opacity=\"0\"/><stop offset=\".9\" stop-color=\"{c}\" stop-opacity=\".55\"/><stop offset=\"1\" stop-color=\"{c}\" stop-opacity=\"0\"/></radialGradient>")
                .Raw($"<ellipse rx=\"{F1(rx)}\" ry=\"{F1(ry)}\" fill=\"url(#dbRg{i})\"/><ellipse rx=\"{F1(s * 0.38)}\" ry=\"{F1(s * 0.1)}\" fill=\"none\" stroke=\"{c}\" stroke-width=\"3\"/>").Done();
        }
        public static BeatPic Foot(int i, double s, double k)
        {
            string c = BeatStage.PCol[i % BeatStage.PCol.Length];
            double rx = s * 0.07, ry = s * 0.03;
            return new Pen(-rx - 1, -ry - 1, 2 * rx + 2, 2 * ry + 2, k).Raw($"<ellipse rx=\"{F1(rx)}\" ry=\"{F1(ry)}\" fill=\"{c}\" opacity=\".55\"/>").Done();
        }
        /// <summary>The crowd's soft contact shadows (one picture: game.js setCrowd's).</summary>
        public static BeatPic CrowdShadows(IList<BeatStage.Spot> spots, double k)
        {
            if (spots.Count == 0) return default;
            double x0 = 1e9, x1 = -1e9, y0 = 1e9, y1 = -1e9;
            foreach (var p in spots) { x0 = Math.Min(x0, p.X - p.S * 0.4); x1 = Math.Max(x1, p.X + p.S * 0.4); y0 = Math.Min(y0, p.Y - p.S * 0.1); y1 = Math.Max(y1, p.Y + p.S * 0.12); }
            var pen = new Pen(x0, y0, x1 - x0, y1 - y0, k).Def("<radialGradient id=\"dbCs\"><stop offset=\"0\" stop-color=\"#05020c\" stop-opacity=\".72\"/><stop offset=\".45\" stop-color=\"#05020c\" stop-opacity=\".42\"/><stop offset=\"1\" stop-color=\"#05020c\" stop-opacity=\"0\"/></radialGradient>");
            foreach (var p in spots) pen.Raw($"<ellipse cx=\"{F1(p.X)}\" cy=\"{F1(p.Y + 1)}\" rx=\"{F1(p.S * 0.37)}\" ry=\"{F1(p.S * 0.09)}\" fill=\"url(#dbCs)\"/>");
            return pen.Done();
        }

        // ================================================================================================================
        // the DJ booth
        // ================================================================================================================
        const string TR = "#9aa3d5", NEO = "#ff5fd0";
        /// <summary>The table and its wings (game.js drawBooth): drawn once.</summary>
        public static BeatPic Booth(double k)
        {
            var p = new Pen(0, BeatStage.BoTop - 12, 1170, 540 - BeatStage.BoTop + 12, k);
            p.Def("<linearGradient id=\"dbTop\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#1d1338\"/><stop offset=\"1\" stop-color=\"#2e2058\"/></linearGradient><linearGradient id=\"dbWing\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2c1f56\"/><stop offset=\"1\" stop-color=\"#150d2e\"/></linearGradient>");
            double top = BeatStage.BoTop, xl0 = BeatStage.BoXl0, xl1 = BeatStage.BoXl1, xr0 = BeatStage.BoXr0, xr1 = BeatStage.BoXr1, wing = BeatStage.BoWing;
            var s = new StringBuilder();
            s.Append($"<path d=\"M{F(xl0)} {F(top)} Q585 {F(top - 7)} {F(xr0)} {F(top)} L{F(xr1)} 540 L{F(xl1)} 540Z\" fill=\"url(#dbTop)\"/>");
            for (int i = 0; i < 12; i++) { double x = xl0 + 12 + i * 58; s.Append($"<path d=\"M{F(x)} {F(top + 2)}L{F1(x + (x - 585) * 0.07)} 540\" stroke=\"#fff\" stroke-opacity=\".03\" stroke-width=\"2\"/>"); }
            s.Append($"<path d=\"M{F(xl0)} {F(top)} Q585 {F(top - 7)} {F(xr0)} {F(top)}\" fill=\"none\" stroke=\"{TR}\" stroke-opacity=\".8\" stroke-width=\"2.4\"/>");
            s.Append(Neon($"M{F(xl1 - 1)} 538H{F(xr1 + 1)}", NEO, 1.6));
            string wl = $"M0 {F(wing)}H{F(xl0 - 1)}L{F(xl1)} 540H0Z", wr = $"M1170 {F(wing)}H{F(xr0 + 1)}L{F(xr1)} 540H1170Z";
            s.Append($"<path d=\"{wl}\" fill=\"url(#dbWing)\"/><path d=\"{wr}\" fill=\"url(#dbWing)\"/>");
            s.Append($"<path d=\"M0 {F(wing)}H{F(xl0 - 1)}M1170 {F(wing)}H{F(xr0 + 1)}\" stroke=\"{TR}\" stroke-width=\"2.4\" stroke-opacity=\".8\"/>");
            s.Append(Neon($"M{F(xl0 - 1)} {F(wing)}L{F(xl1)} 540", NEO, 1.8)).Append(Neon($"M{F(xr0 + 1)} {F(wing)}L{F(xr1)} 540", NEO, 1.8));
            // the song list's window (.lst: a dark box, a thin inset line)
            s.Append($"<path d=\"{RR(BeatStage.LstX, BeatStage.LstY, BeatStage.LstW, BeatStage.LstH, 12)}\" fill=\"#07040f\" fill-opacity=\".65\" stroke=\"#2c2352\" stroke-width=\"2\"/>");
            return p.Raw(s.ToString()).Done();
        }

        /// <summary>The 8 slots (game.js drawSlots), `hi` the one a drag is over (-1: none), `play` in the song (the slots
        /// keep their look; their progress is a piece of its own), and the links between the clips that play one after the
        /// other (a glowing bar where a pair joins, a red zigzag where they clash).</summary>
        public static BeatPic Slots(int[] slots, BeatPlan plan, int hi, bool play, double k)
        {
            var p = new Pen(BeatStage.SlX0 - 10, BeatStage.SlY - 14, 4 * BeatStage.SlW + 3 * BeatStage.SlGap + 20, 2 * BeatStage.SlH + BeatStage.SlRg + 26, k);
            var lk = new StringBuilder();
            for (int j = 0; j + 1 < plan.Clips.Count; j++)
            {
                var cl = plan.Clips[j]; var n = plan.Clips[j + 1];
                if (n.Join == Join.Same) continue;
                double a = BeatStage.SlotX(cl.Slot) + BeatStage.SlW / 2, b = BeatStage.SlotX(n.Slot) + BeatStage.SlW / 2, y = BeatStage.SlotY(n.Slot) - 6;
                int ra = cl.Slot / BeatRules.PerRow, rb = n.Slot / BeatRules.PerRow;
                string d = ra == rb ? $"M{F1(a)} {F(y)}H{F1(b)}" : $"M{F1(a)} {F(BeatStage.SlotY(cl.Slot) + BeatStage.SlH)}V{F(y)}H{F1(b)}";
                if (n.Join == Join.Joined)
                    lk.Append($"<path d=\"{d}\" stroke=\"{cl.T.Color}\" stroke-width=\"14\" stroke-opacity=\".28\" stroke-linecap=\"round\" stroke-linejoin=\"round\" fill=\"none\"/><path d=\"{d}\" stroke=\"#fff\" stroke-width=\"5\" stroke-linecap=\"round\" stroke-linejoin=\"round\" fill=\"none\"/><path d=\"{d}\" stroke=\"{cl.T.Color}\" stroke-width=\"2.4\" stroke-linecap=\"round\" stroke-linejoin=\"round\" fill=\"none\"/>");
                else { double m = (a + b) / 2; lk.Append($"<path d=\"M{F1(m - 9)} {F(y - 4)}l4.5 8 4.5-8 4.5 8 4.5-8\" stroke=\"#ff5f5f\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>"); }
            }
            p.Raw(lk.ToString());
            for (int i = 0; i < slots.Length; i++)
            {
                double x = BeatStage.SlotX(i), y = BeatStage.SlotY(i), w = BeatStage.SlW, hh = BeatStage.SlH; bool h = !play && hi == i;
                if (slots[i] < 0)
                {
                    p.Raw($"<path d=\"{RR(x, y, w, hh, 12)}\" fill=\"#05030c\" fill-opacity=\"{(h ? "0.9" : "0.55")}\" stroke=\"{(h ? "#fff" : "#6f6496")}\" stroke-width=\"{(h ? "3.4" : "2")}\"{(h ? "" : " stroke-dasharray=\"7 6\"")}/>");
                    p.Text((i + 1).ToString(CultureInfo.InvariantCulture), x + w / 2, y + 33, Fr, 28, "#6f6496", 0.5);
                    p.Text("drop a song here", x + w / 2, y + 49, Nu, 10.5, "#6f6496", 0.5);
                    continue;
                }
                var T = BeatRules.Tracks[slots[i]]; string c = T.Color;
                p.Raw($"<path d=\"{RR(x, y + 3, w, hh, 12)}\" fill=\"#05030c\"/><path d=\"{RR(x, y, w, hh, 12)}\" fill=\"{c}\" fill-opacity=\"{(h ? "0.45" : "0.24")}\" stroke=\"{(h ? "#fff" : c)}\" stroke-width=\"{(h ? "4" : "2.6")}\"/>");
                p.Text(T.Id, x + 10, y + 36, Fr, 28, "#fff", 0, null, 0, 1);
                p.Text(T.Name, x + 50, y + 25, Nu, 10, c);
                p.Text(T.Part + " · " + (i + 1), x + 50, y + 40, Nu, 10.5, "#fff", 0, null, 0, 0, 0.65);
            }
            return p.Done();
        }
        /// <summary>A slot's progress bar in the song (white, its full width: cut to how far it's played).</summary>
        public static BeatPic Progress(double k) => new Pen(0, 0, BeatStage.SlW - 12, 4, k).Raw($"<rect width=\"{F(BeatStage.SlW - 12)}\" height=\"4\" rx=\"2\" fill=\"#fff\"/>").Done();

        /// <summary>The right wing's label and the bar's track (game.js drawKeys: SCORE in the build, HYPE in the song).</summary>
        public static BeatPic KeyLabel(bool playing, double k) =>
            new Pen(950, 420, 175, 22, k).Text(playing ? "HYPE" : "SCORE", 962, 436, Fr, 12, "#ffb8ec", 0, null, 0, 1)
                .Raw("<rect x=\"1018\" y=\"427\" width=\"104\" height=\"11\" rx=\"5.5\" fill=\"#05030c\"/>").Done();
        static Pen KeyBox(double[] b, string col, bool on, double k)
        {
            var p = new Pen(b[0] - 3, b[1] - 3, b[2] + 6, b[3] + 12, k);
            p.Raw($"<path d=\"{RR(b[0], b[1] + 5, b[2], b[3], 16)}\" fill=\"#05030c\"/><path d=\"{RR(b[0], b[1], b[2], b[3], 16)}\" fill=\"{col}\" fill-opacity=\"{(on ? "0.26" : "0.07")}\" stroke=\"{(on ? col : "#5b5280")}\" stroke-width=\"3\"/>");
            return p;
        }
        /// <summary>PLAY (green when the build can play, pink PLAYING in the song, dim otherwise).</summary>
        public static BeatPic KeyPlay(bool playing, bool canPlay, double k)
        {
            double[] P = BeatStage.PlayBox;
            string pc = canPlay ? "#5dff8a" : playing ? "#ff5fd0" : "#6f6496";
            var p = KeyBox(P, pc, canPlay || playing, k);
            p.Raw($"<path d=\"M{F(P[0] + 36)} {F(P[1] + 12)}L{F(P[0] + 62)} {F(P[1] + 28)}L{F(P[0] + 36)} {F(P[1] + 44)}Z\" fill=\"{pc}\"/>");
            p.Text(playing ? "PLAYING" : "PLAY", P[0] + P[2] / 2, P[1] + 66, Fr, playing ? 15 : 20, playing || canPlay ? "#fff" : "#9b8fc8", 0.5, null, 0, 1.2);
            return p.Done();
        }
        /// <summary>STOP (red in the song, dim otherwise).</summary>
        public static BeatPic KeyStop(bool playing, double k)
        {
            double[] S2 = BeatStage.StopBox;
            string sc = playing ? "#ff6a6a" : "#6f6496";
            var p = KeyBox(S2, sc, playing, k);
            p.Raw($"<rect x=\"{F(S2[0] + 34)}\" y=\"{F(S2[1] + 13)}\" width=\"28\" height=\"28\" rx=\"5\" fill=\"{sc}\"/>");
            p.Text("STOP", S2[0] + S2[2] / 2, S2[1] + 66, Fr, 20, playing ? "#fff" : "#9b8fc8", 0.5, null, 0, 1.2);
            return p.Done();
        }
        /// <summary>The bar's fill (its full 104 px, in its colour: cut to the value).</summary>
        public static BeatPic BarFill(string col, double k) => new Pen(1018, 427, 104, 11, k).Raw($"<rect x=\"1018\" y=\"427\" width=\"104\" height=\"11\" rx=\"5.5\" fill=\"{col}\"/>").Done();
        /// <summary>The bar's number or word, its end at x 1160.</summary>
        public static BeatPic BarText(string text, double k)
        {
            double w = TextW(text ?? "", Fr, 14) + 4;
            return new Pen(1160 - w, 424, w, 18, k).Text(text, 1160, 437, Fr, 14, "#fff", 1).Done();
        }

        /// <summary>A song card in the list (.it): 100 x 96, its pair's colour, its id, name and part; `on`: its sample playing.</summary>
        public static BeatPic SongCard(int t, bool on, double k)
        {
            var T = BeatRules.Tracks[t];
            var p = new Pen(-4, -4, 108, 108, k);
            string id = "dbIt" + t;
            p.Def($"<linearGradient id=\"{id}\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"{Mix(T.Color, 0.25)}\"/><stop offset=\"1\" stop-color=\"{Mix(T.Color, -0.28)}\"/></linearGradient>");
            p.Raw($"<path d=\"{RR(0, 3, 100, 96, 12)}\" fill=\"{Mix(T.Color, -0.6)}\"/><path d=\"{RR(0, 0, 100, 96, 12)}\" fill=\"url(#{id})\"/>");
            if (on) p.Raw($"<path d=\"{RR(2, 2, 96, 92, 10)}\" fill=\"none\" stroke=\"#fff\" stroke-width=\"4\"/>");
            p.Text(T.Id, 50, 40, Fr, 30, "#fff", 0.5, "#3a1f10", 6, 1);
            p.Text(T.Name.Split(' ')[0], 50, 57, Nu, 11, "#fff", 0.5);
            string rest = T.Name.Contains(" ") ? T.Name.Substring(T.Name.IndexOf(' ') + 1) : "";
            if (rest.Length > 0) p.Text(rest, 50, 69, Nu, 11, "#fff", 0.5);
            p.Text(T.Part, 50, rest.Length > 0 ? 83 : 71, Nu, 10.5, "#fff", 0.5, null, 0, 0, 0.9);
            return p.Done();
        }
        /// <summary>The list's edge fades and arrows (.fd l / r: 30 x 104).</summary>
        public static BeatPic Fade(bool right, double k)
        {
            var p = new Pen(0, 0, 30, 104, k);
            p.Def($"<linearGradient id=\"dbFd\" x1=\"{(right ? 1 : 0)}\" y1=\"0\" x2=\"{(right ? 0 : 1)}\" y2=\"0\"><stop offset=\"0\" stop-color=\"#150d2e\" stop-opacity=\".9\"/><stop offset=\"1\" stop-color=\"#150d2e\" stop-opacity=\"0\"/></linearGradient>" +
                "<filter id=\"dbFdG\" x=\"-1\" y=\"-1\" width=\"3\" height=\"3\"><feGaussianBlur stdDeviation=\"3\"/></filter>");
            p.Raw(right ? $"<path d=\"M0 0H18Q30 0 30 12V92Q30 104 18 104H0Z\" fill=\"url(#dbFd)\"/>" : $"<path d=\"M30 0H12Q0 0 0 12V92Q0 104 12 104H30Z\" fill=\"url(#dbFd)\"/>");
            string chev = right ? "M14 44l8 8-8 8" : "M16 44l-8 8 8 8";
            p.Raw($"<path d=\"{chev}\" stroke=\"#ff5fd0\" stroke-width=\"6\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\" filter=\"url(#dbFdG)\"/><path d=\"{chev}\" stroke=\"#fff\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
            return p.Done();
        }
        /// <summary>The list's scroll bar (4 px high, `w` long).</summary>
        public static BeatPic ScrollBar(double w, double k) => new Pen(0, 0, w, 4, k).Raw($"<rect width=\"{F(w)}\" height=\"4\" rx=\"2\" fill=\"#ff9fe4\" opacity=\".8\"/>").Done();
        /// <summary>The now-playing card in the song (.np, 204 x 96): the clip's id, name and part.</summary>
        public static BeatPic NowPlaying(BeatTrack T, double k)
        {
            string c = T?.Color ?? "#6f6496";
            var p = new Pen(-2, -2, 208, 104, k);
            p.Def($"<linearGradient id=\"dbNp\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"{Mix(c, 0.2)}\"/><stop offset=\"1\" stop-color=\"{Mix(c, -0.3)}\"/></linearGradient>");
            p.Raw($"<path d=\"{RR(0, 0, 204, 96, 12)}\" fill=\"url(#dbNp)\"/>");
            if (T != null)
            {
                p.Text(T.Id, 102, 44, Fr, 34, "#fff", 0.5, "#3a1f10", 6);
                p.Text(T.Name + " · " + T.Part, 102, 64, Nu, 12, "#fff", 0.5);
            }
            p.Text("NOW PLAYING", 102, 80, Nu, 10, "#fff", 0.5, null, 0, 1.5, 0.85);
            return p.Done();
        }

        // ---- the orbs (back, sound, clear, how to play: game.js orb) ----
        public const string OrbBack = "<path d=\"M36 20L25 31l11 11\" stroke=\"#fff\" stroke-width=\"5\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>";
        public const string OrbClear = "<path d=\"M22 24h18M27 24v-3h8v3M24 28l1 13h12l1-13\" stroke=\"#fff\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>";
        public static string OrbSound(bool muted) => "<path d=\"M19 26h6l8-7v24l-8-7h-6z\" fill=\"#fff\"/>" + (muted
            ? "<path d=\"M38 26l9 10M47 26l-9 10\" stroke=\"#fff\" stroke-width=\"3.4\" stroke-linecap=\"round\"/>"
            : "<path d=\"M38 24a10 10 0 0 1 0 14M42 19a17 17 0 0 1 0 24\" stroke=\"#fff\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\"/>");
        public static BeatPic Orb(string inner, double k, bool help = false)
        {
            var p = new Pen(0, 0, 62, 66, k).Raw("<circle cx=\"31\" cy=\"35\" r=\"31\" fill=\"#2a1250\"/><circle cx=\"31\" cy=\"31\" r=\"31\" fill=\"#4a2380\"/><circle cx=\"31\" cy=\"31\" r=\"27.5\" fill=\"#fff\"/><circle cx=\"31\" cy=\"31\" r=\"24.5\" fill=\"#d63fb4\"/>");
            if (help) p.Text("?", 31, 41, Fr, 30, "#fff", 0.5); else p.Raw(inner);
            return p.Done();
        }
        /// <summary>The hint pill (#hint: its middle at 585, top 22).</summary>
        public static BeatPic Hint(string text, double k)
        {
            double w = Math.Min(520, TextW(text, Nu, 15) + 32), h = 31;
            return new Pen(585 - w / 2 - 3, 19, w + 6, h + 6, k).Raw($"<path d=\"{RR(585 - w / 2, 22, w, h, 16)}\" fill=\"#160a2e\" fill-opacity=\".85\" stroke=\"#ff5fd0\" stroke-width=\"2\"/>")
                .Text(text, 585, 22 + 21, Nu, 15, "#fff", 0.5).Done();
        }
        /// <summary>The song being dragged (.ghost: 68 x 46), `del`: over nothing (it's removed on letting go).</summary>
        public static BeatPic Ghost(int t, bool del, double k)
        {
            var T = BeatRules.Tracks[t];
            return new Pen(-14, -10, 96, 76, k).Def("<filter id=\"dbGs\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"190%\"><feGaussianBlur stdDeviation=\"9\"/></filter>")
                .Raw($"<path d=\"{RR(0, 8, 68, 46, 12)}\" fill=\"#000\" opacity=\".6\" filter=\"url(#dbGs)\"/><path d=\"{RR(0, 0, 68, 46, 12)}\" fill=\"{T.Color}\" stroke=\"{(del ? "#ff5f5f" : "#fff")}\" stroke-width=\"3\"/>")
                .Text(T.Id, 34, 32, Fr, 24, "#fff", 0.5, "#3a1f10", 5, 1).Done();
        }

        // ---- the words over the floor (CLASH!) and the banners (DROP THE BEAT!, BASS DROP!...) ----
        public static BeatPic Word(string text, string col, double size, double k)
        {
            double w = TextW(text, Fr, size) + 12;
            return new Pen(-w / 2, -size, w, size * 1.4, k).Text(text, 0, 0, Fr, size, col, 0.5, "#1a0b33", 6).Done();
        }
        public static BeatPic Banner(string text, string sub, double k)
        {
            double w = Math.Max(TextW(text, Fr, 46), sub != null ? TextW(sub, Nu, 19) : 0) + 60;
            var p = new Pen(-w / 2, -64, w, sub != null ? 112 : 84, k);
            p.Def("<filter id=\"dbBn\" x=\"-20%\" y=\"-40%\" width=\"140%\" height=\"180%\"><feGaussianBlur stdDeviation=\"6\"/></filter>");
            // (CSS drop-shadow(0 0 12px #ff5fd0) round the edged word)
            p.S.Open("filter=\"url(#dbBn)\" opacity=\".9\"");
            p.Text(text, 0, 0, Fr, 46, "#ff5fd0", 0.5, "#ff5fd0", 14);
            p.S.Close();
            p.Text(text, 0, 0, Fr, 46, "#fff", 0.5, "#2a1250", 12);
            if (sub != null) p.Text(sub, 0, 34, Nu, 19, "#fff", 0.5, "#2a1250", 7);
            return p.Done();
        }
    }
}
