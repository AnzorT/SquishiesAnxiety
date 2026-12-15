// Drop the Beat's stage (the sketch's game.js geometry, in its stage px: 1170 x 540, the phone held sideways): the room
// picture's framing (the house's round Dance Room, its floor ellipse), the dance floor's 8 x 6 light-up tiles in the
// floor's perspective, the V of up to six dancers, the crowd's rows on the floor behind them, the speaker stacks, the
// disco ball, the lights' places, and the DJ booth (its wings, its 8 slots, PLAY and STOP, the song list's window).
// Pure C#.
using System;
using System.Collections.Generic;

namespace SquishSquad.Games.Club.Beat
{
    public static class BeatStage
    {
        public const double W = 1170, H = 540;
        // the room picture's framing: the house frame's view [-177.8, -50, 1207.6] (its y0 the box's -100)
        const double RvX0 = -177.8, RvY0 = -100, RvK = 1170 / 1207.6;
        public static double RX(double x) => (x - RvX0) * RvK;
        public static double RY(double y) => (y - RvY0) * RvK;
        // the round room's floor ellipse (RoomModel: (426, 400), 600 x 300)
        public static readonly double FCx = RX(426), FCy = RY(400), FRX = 600 * RvK, FRY = 300 * RvK;
        public static double FloorY(double x) { double u = (x - FCx) / FRX; return FCy - FRY * Math.Sqrt(Math.Max(0, 1 - u * u)); }
        /// <summary>The walls' top (the dome's edge), WallUp stage px over the room's own (the owner: "the walls need to be higher").</summary>
        public const double WallUp = 40;
        public static double WallTopY(double x) { double u = (x - FCx) / FRX; return RY(270) - WallUp - FRY * Math.Sqrt(Math.Max(0, 1 - u * u)); }

        /// <summary>The camera on the room (CSS scale(1.22) about 585, 330).</summary>
        public const double Zoom = 1.22, ZoomX = 585, ZoomY = 330;
        /// <summary>How far the room moves aside under a card (CSS translateX(-300px)).</summary>
        public const double Aside = -300;

        // ---- the dance floor: 8 columns, 6 rows between the row lines (game.js DF) ----
        // (2026-12-15, the user: the booth covered the floor's front rows, "the dance floor should start after the dj booth":
        // the rows pressed from 292-432 into 292-374, so through the camera (Zoom) its front ends at the booth's top, BoTop;
        // as wide at the front as before)
        const double DfSq = (374 - 292) / 140.0;
        public static readonly double[] DfRows = { 292, 292 + 14 * DfSq, 292 + 30 * DfSq, 292 + 50 * DfSq, 292 + 74 * DfSq, 292 + 104 * DfSq, 374 };
        public const int DfCols = 8, DfTileRows = 6;
        public static double DfHalfW(double y) => 400 + (y - 292) * 0.8 / DfSq;
        public static (double x, double y) DfPt(int c, int r) { double y = DfRows[r]; return (585 + DfHalfW(y) * (2.0 * c / DfCols - 1), y); }
        public const string TileA = "#272150", TileB = "#332a66";

        // ---- the dancers: a V (its point at the front, sides going back) ----
        public const double VpX = 585, VpY = 352, VpDx = 150, VpDy = 22, VpS = 120;   // (VpY 396, VpDy 30 before the floor was pressed)
        public static double Persp(double y) => Math.Max(0.25, Math.Min(1.05, 0.3 + 0.7 * (y - RY(100)) / (VpY - RY(100))));
        public struct Spot { public double X, Y, S; public int Row; }
        public static List<Spot> VSlots(int n)
        {
            var ks = new List<double>();
            if (n % 2 == 1) { ks.Add(0); for (int k = 1; k <= (n - 1) / 2; k++) { ks.Add(-k); ks.Add(k); } }
            else for (double k = 0.5; k < n / 2.0; k += 1) { ks.Add(-k); ks.Add(k); }
            var o = new List<Spot>();
            foreach (var k in ks) { double y = VpY - Math.Abs(k) * VpDy; o.Add(new Spot { X = VpX + k * VpDx, Y = y, S = VpS * Persp(y) }); }
            return o;
        }
        /// <summary>The dancers' floor rings and footprints, by their pick (the WHO'S DANCING badge's colour).</summary>
        public static readonly string[] PCol = { "#ff5f7e", "#3fe0ff", "#ffa53d", "#5dff8a", "#d8ff4a", "#b06bff" };

        // ---- the crowd: rows on the floor tiles behind the V (game.js setCrowd), at most 20 ----
        public const int CrowdMax = 20;
        public static readonly double[] CrowdX = { 270, 900 };
        public const double RowGap = 15;
        public static readonly float[] RowLight = { 0.66f, 0.73f, 0.8f };
        /// <summary>Where `count` crowd members stand, the back row filled first; `backMost` the V's back-most dancer's y
        /// (or VpY with none); `rnd` the sketch's Math.random.</summary>
        public static List<Spot> CrowdSpots(int count, double backMost, Random rnd)
        {
            double yMax = backMost - 50; var spots = new List<Spot>();
            int left = count;
            for (int r = 0; left > 0 && r < 3; r++)
            {
                double d = 34 + r * RowGap;
                double YAt(double x) => Math.Min(FloorY(x) + d, yMax);
                double SAt(double x) => Math.Max(54, VpS * Persp(YAt(x)));
                double x0 = 585, x1 = 585;
                while (x0 > CrowdX[0] && FloorY(x0 - 4) + 34 <= yMax) x0 -= 4;
                while (x1 < CrowdX[1] && FloorY(x1 + 4) + 34 <= yMax) x1 += 4;
                double room = x1 - x0, s0 = SAt(585);
                int cap = Math.Max(1, (int)Math.Floor(room / (0.62 * s0)) + 1), m = r == 2 ? left : Math.Min(left, cap);
                double step = m > 1 ? Math.Max(0.62 * s0, Math.Min(0.95 * s0, room / (m - 1))) : 0, w = step * (m - 1), off = r % 2 == 1 ? step / 2 : 0;
                for (int i = 0; i < m; i++)
                {
                    double x = Math.Max(x0, Math.Min(x1, 585 - w / 2 + i * step + off * (m < cap ? 0.5 : 0) + (rnd.NextDouble() - 0.5) * 8));
                    double y = Math.Min(yMax, YAt(x) + (rnd.NextDouble() - 0.5) * 3);
                    spots.Add(new Spot { X = x, Y = y, S = SAt(x), Row = r });
                }
                left -= m;
            }
            return spots;
        }

        // ---- the photos (a cell: the rig's 0-100 box with a margin, viewBox -15 -20 130 130) ----
        public const double Cell = 130;

        // ---- the speaker stacks: at the floor's back corners, turned 30 degrees to the floor ----
        public const double SpkH = 215, SpkD = 16;
        public static readonly double[] SpkX = { 190, 980 };
        /// <summary>A stack's box (its 150 x 256 drawing, viewBox 0 -16 150 256): left, top and its scale.</summary>
        public static (double left, double top, double k) Speaker(int i)
        {
            double k = SpkH / 218, x = SpkX[i], y = FloorY(x) + SpkD;
            double kk = Math.Min(k * Math.Max(0.55, Persp(y) * 1.15), (SpkD + 126 + WallUp) * 0.8 / 220);
            return (x - (i == 0 ? 68 : 82) * kk, y - 232 * kk, kk);
        }

        // ---- the disco ball (2.5x the room's own), its mirror tiles ----
        public const double BallX = 585, BallY = 86, BallR = 28, BallT = 9;
        // ---- the lights ----
        public static readonly double[] BeamX = { 130, 360, 585, 810, 1040 };
        public static readonly int[] BeamOrder = { 2, 0, 4, 1, 3 };

        // ---- the DJ booth (148 stage px high: the table's top a trapezoid, the wings either side) ----
        public const double BoTop = 392, BoWing = 400, BoXl0 = 250, BoXl1 = 222, BoXr0 = 920, BoXr1 = 948;
        public const double SlX0 = 253, SlW = 154, SlGap = 16, SlY = 402, SlH = 58, SlRg = 12;
        public static double SlotX(int i) => SlX0 + (i % BeatRules.PerRow) * (SlW + SlGap);
        public static double SlotY(int i) => SlY + (i / BeatRules.PerRow) * (SlH + SlRg);
        public static readonly double[] PlayBox = { 958, 448, 96, 74 }, StopBox = { 1062, 448, 96, 74 };
        /// <summary>The song list: a card's pitch (a 100 px card and a 4 px gap) and the window (the .lst box).</summary>
        public const double CardP = 104, LstW = 212, LstX = 6, LstY = 408, LstH = 104;
        /// <summary>How far the booth slides down out of the way under a card.</summary>
        public const double BoothAway = 190;
        /// <summary>A drop on a slot: the whole slot and a little round it (game.js slotHit).</summary>
        public static int SlotHit(double x, double y)
        {
            for (int i = 0; i < BeatRules.Slots; i++)
            {
                double sx = SlotX(i), sy = SlotY(i), top = i < BeatRules.PerRow ? 26 : 5, bot = i >= BeatRules.PerRow ? 10 : 5;
                if (x >= sx - 7 && x <= sx + SlW + 7 && y >= sy - top && y <= sy + SlH + bot) return i;
            }
            return -1;
        }
    }
}
