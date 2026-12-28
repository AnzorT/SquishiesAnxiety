// Shh! Sleepover: how the squishies move (2026-12-08): prototypes/sleepover/src/squad.js, ported line by line. Drawing
// only: the rules never read any of this, and a dive's progress is the rules' own cover (SleepGame.Sq[i].C), so what you
// see is exactly what Mama would see.
//   fight: a director picks who attacks whom; every attack has a wind-up, a strike, a hit (with a short hit-stop) and a
//          reaction (stagger, plop, reel; a dodge ducks); a toss throws the pillow across the bed;
//   dive:  each squishy has its own way into bed, in its own time (twirl, scurry, dive, flop, roll);
//   bed:   breathing, its own little quirks, peeking when the door's open, relief when it shuts.
// The squad is 1..6 of the player's (6: the bigger beds' six places below, 2026-12-13): squishy i takes the prototype's place (squad.js CAST) the prototype gives its
// squads (A3: the middle three, A4: the first four; one: the middle, two: the middle two), with that place's fight spot,
// bed spot, pillow colour, dive and attacks, on its own rig. The keyframes (K: the rig's own kv, its segments' quirk
// kept: an eased step divides by max(1, its length)), the springs (SPR) and the timings are the prototype's.
// Nothing here makes garbage a frame: one pose and one move state per squishy, reused; pools for the thrown pillows,
// the swooshes and the hits.
using System;
using System.Collections.Generic;
using System.Globalization;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using Ch = SquishSquad.Games.Sleep.SleepLink;

namespace SquishSquad.Games.Sleep
{
    public sealed partial class SleepPlay
    {
        // ---- the rig's easing and keyframes (rive-rig.js bez / EZ / kv), squad.js's spring --------------------------------
        sealed class Bez
        {
            readonly double _ax, _bx, _cx, _ay, _by, _cy;
            public Bez(double x1, double y1, double x2, double y2)
            {
                _cx = 3 * x1; _bx = 3 * (x2 - x1) - _cx; _ax = 1 - _cx - _bx; _cy = 3 * y1; _by = 3 * (y2 - y1) - _cy; _ay = 1 - _cy - _by;
            }
            public double At(double x)
            {
                if (x <= 0) return 0; if (x >= 1) return 1;
                double t = x;
                for (int i = 0; i < 8; i++)
                {
                    double d = (3 * _ax * t + 2 * _bx) * t + _cx; if (Math.Abs(d) < 1e-5) break;
                    t = Clamp(t - ((((_ax * t + _bx) * t + _cx) * t) - x) / d, 0, 1);
                }
                return ((_ay * t + _by) * t + _cy) * t;
            }
        }
        static readonly Bez EzIO = new Bez(0.45, 0, 0.55, 1), EzS = new Bez(0.37, 0, 0.63, 1);
        const int EIO = 0, EI = 1, EO = 2, EL = 3, ES = 4;
        static double Ez(int e, double x)
        {
            switch (e)
            {
                case EI: return Math.Pow(x, 2.2);
                case EO: return 1 - Math.Pow(1 - x, 2.4);
                case EL: return x;
                case ES: return EzS.At(x);
                default: return EzIO.At(x);
            }
        }
        /// <summary>A keyframe list as squad.js writes it ("[[0, 0], [0.3, -13, 'io'], [0.5, c.reach, 'i']]"): t, value, its
        /// reach multiple (c.reach * k), easing; four numbers a key.</summary>
        static double[] Kt(string s)
        {
            s = s.Replace(" ", "");
            if (s.StartsWith("[[")) s = s.Substring(2);
            if (s.EndsWith("]]")) s = s.Substring(0, s.Length - 2);
            var keys = s.Split(new[] { "],[" }, StringSplitOptions.None);
            var o = new double[keys.Length * 4];
            for (int i = 0; i < keys.Length; i++)
            {
                var p = keys[i].Split(',');
                o[i * 4] = double.Parse(p[0], CultureInfo.InvariantCulture);
                string v = p[1];
                if (v.Contains("c.reach")) { int m = v.IndexOf('*'); o[i * 4 + 1] = 0; o[i * 4 + 2] = m > 0 ? double.Parse(v.Substring(m + 1), CultureInfo.InvariantCulture) : 1; }
                else o[i * 4 + 1] = double.Parse(v, CultureInfo.InvariantCulture);
                string e = p.Length > 2 ? p[2].Trim('\'') : "io";
                o[i * 4 + 3] = e == "i" ? EI : e == "o" ? EO : e == "l" ? EL : e == "s" ? ES : EIO;
            }
            return o;
        }
        /// <summary>rive-rig.js kv at t (R: the move's reach).</summary>
        static double K(double[] T, double t, double R = 0)
        {
            int n = T.Length / 4;
            if (t <= T[0]) return T[1] + T[2] * R;
            for (int i = 1; i < n; i++)
            {
                double b0 = T[i * 4];
                if (t <= b0)
                {
                    double a0 = T[i * 4 - 4], av = T[i * 4 - 3] + T[i * 4 - 2] * R, bv = T[i * 4 + 1] + T[i * 4 + 2] * R;
                    return av + (bv - av) * Ez((int)T[i * 4 + 3], (t - a0) / Math.Max(1, b0 - a0));
                }
            }
            return T[n * 4 - 3] + T[n * 4 - 2] * R;
        }
        sealed class Spr
        {
            public double X, V; readonly double _k, _d;
            public Spr(double k, double d, double x = 0) { _k = k; _d = d; X = x; }
            public double Step(double to, double dt)
            {
                int n = Math.Max(1, (int)Math.Ceiling(dt / 0.006)); double h = dt / n;
                for (int i = 0; i < n; i++) { V += ((to - X) * _k - V * _d) * h; X += V * h; }
                return X;
            }
        }

        // ---- the cast: the prototype's five places (squad.js CAST, by its slot) ---------------------------------------------
        static readonly double[][] SpotF = { new double[] { 482, 342, 142 }, new double[] { 562, 436, 136 }, new double[] { 642, 356, 154 }, new double[] { 724, 432, 146 }, new double[] { 822, 382, 132 } };
        static readonly double[][] SpotB = { new double[] { 478, 380, 142 }, new double[] { 560, 388, 130 }, new double[] { 642, 380, 142 }, new double[] { 722, 380, 138 }, new double[] { 802, 356, 128 } };
        static readonly int[] SpotPc = { 2, 1, 0, 3, 4 };
        const int Twirl = 0, Scurry = 1, DiveSt = 2, Flop = 3, Roll = 4;   // (each place's way into bed: the place's number)
        const int Swing = 0, Slam = 1, Toss = 2, Whirl = 3, Bump = 4, Stagger = 5, Plop = 6, Reel = 7, Duck = 8, Laugh = 9;
        // the party of one (2026-12-28, the user: "if we are playing with only 1 character ... different animations that show that he
        // is alone and kind of partying", "with the pillow of course"): the pillow a guitar, waved like a flag as it dances, waltzed
        // with, a somersault with it, thrown up with a twirl under it and caught
        const int Guitar = 10, Dance = 11, Waltz = 12, Flip = 13, Juggle = 14;
        static bool Party(int n) => n >= Guitar;
        static readonly int[][] SpotMv = { new[] { Swing, Toss }, new[] { Whirl, Swing }, new[] { Slam, Swing, Toss }, new[] { Swing, Toss }, new[] { Bump } };
        static readonly double[][] SpotMvW = { new double[] { 4, 3 }, new double[] { 3, 3 }, new double[] { 4, 2, 1 }, new double[] { 4, 2 }, new double[] { 5 } };
        /// <summary>In bed from this much cover on: its hands are on the quilt's edge, its own arms off (2026-12-28, the user:
        /// everyone's, not the prototype's five's; back as it's up for the party).</summary>
        const double InBed = 0.9;
        /// <summary>Squishy i of n's place (the prototype's squads: A3 the middle three, A4 the first four).</summary>
        static int SpotOf(int i, int n) => n >= 5 ? i : i + (5 - n) / 2;
        // the bigger beds' six places (2026-12-13, the user: the beds hold 1 to 6, "alter the bed to support 6 characters",
        // "increase the size of the bed to fit 6 players"): six soft places 70 px apart in the room's own px, on the
        // wider bed (SleepPlay BX: 13% wider) 79 apart as the five's 80, each squishy the five's size; place i plays the
        // five's place Sty6[i] (its moves, way into bed, quirks)
        static readonly double[] QX6 = { 465, 535, 605, 675, 745, 815 };
        static readonly double[][] SpotF6 = { new double[] { 466, 342, 142 }, new double[] { 536, 436, 136 }, new double[] { 606, 356, 154 }, new double[] { 676, 432, 146 }, new double[] { 748, 356, 140 }, new double[] { 822, 382, 132 } };
        static readonly double[][] SpotB6 = { new double[] { 465, 380, 142 }, new double[] { 535, 388, 130 }, new double[] { 605, 380, 142 }, new double[] { 675, 380, 138 }, new double[] { 745, 384, 134 }, new double[] { 815, 356, 128 } };
        static readonly int[] Sty6 = { 0, 1, 2, 3, 1, 4 };
        // (their pillows: the five's colours and a sixth, lavender, SleepArt.PC[5])
        static readonly int[] Pc6 = { 2, 1, 0, 5, 3, 4 };
        /// <summary>The places on the bed tonight (5, or 6 for a squad of six) and where their soft places are.</summary>
        int _np = 5; double[] _qx = SleepArt.QX;
        /// <summary>On the bed's left half (it looks and jumps to the right).</summary>
        bool Lft(Cr c) => c.Q * 2 < _np - 1;

        static readonly double[] MoveDur = { 0.9, 1.2, 1.0, 1.15, 0.95, 0.62, 0.95, 0.9, 0.6, 1.1, 2.6, 2.6, 2.8, 1.15, 1.6 };
        static readonly double[][] MoveHits = { new[] { 0.5 }, new[] { 0.66 }, new double[0], new[] { 0.36, 0.62 }, new[] { 0.48 }, new double[0], new double[0], new double[0], new double[0], new double[0], new double[0], new double[0], new double[0], new double[0], new double[0] };
        static bool Reacts(int n) => n >= Stagger && n <= Laugh;
        static readonly string[] MoveName = { "swing", "slam", "toss", "whirl", "bump", "stagger", "plop", "reel", "duck", "laugh", "guitar", "dance", "waltz", "flip", "juggle" };

        sealed class Pose
        {
            public double Low, Dx, Up, Rot, Sq, Rate, X, Y, S, Pv;
            public bool Trail, Spinning, Bed, G; public double GAng, GBat;
            public readonly double[] E = new double[Ch.N];
        }

        sealed class Cr
        {
            public int I, Spot, Q, Pc, St; public string Key;   // (Spot: the five's place it plays, Q: its place on the bed)
            public bool Bao;
            public double F0, F1, F2, B0, B1, B2;
            public double C = 1, Side = 1, Hop, Wait, Spd = 1, Stop, Pa = 1, Reach = 24;
            public readonly Spr Py = new Spr(260, 18), Ps = new Spr(300, 15), Bend = new Spr(150, 9);
            // its move (squad.js c.m)
            public bool M; public int MId, MN, MDone; public double MT, MD; public Cr MTarget; public bool MRel;
            public double FromX, FromY, FromS;
            public double OffX, OffUp, OffRot, OffSpin; public int Last = -1, Beat;   // (a party move broken off: what's left of it, going; its last one, its beat)
            public bool HasW; public double Wx, Wy, Ws = 1, Wr, Wpv = 96, Lift;
            public bool HasGa, HasGb, HasGc; public double Ga, Gb, GcX, GcY;   // (Gc: the pillow's middle when it was last held)
            public readonly double[] Ch = new double[SleepLink.N]; public readonly bool[] ChHas = new bool[SleepLink.N];
            public readonly Pose P = new Pose(); public bool HasP; public double CovNow;
            public bool Culprit;
            public double ShX, ShY, ShRx, ShRy, ShA;   // its shadow on the mattress
            public RigSlot Rig; public SleepLink Link; public ScreenPiece Piece, Shadow, Paws; public int TagWait;
            public Dictionary<string, double> TagExt;
        }
        readonly List<Cr> _cr = new List<Cr>(6);
        readonly List<SleepLink> _links = new List<SleepLink>(6);

        // ---- the attacks: u = 0 … 1 through the move, d = which way ------------------------------------------------------------
        static readonly double[] HUG = { 6, 1, -6, 1 }, COCK = { -3, -14, -18, -10 }, STRIKE = { 18, -8, 7, -12 }, TIGHT = { 9, -11, -9, -11 }, OVER = { 2, -23, -2, -23 };
        struct PK { public double U; public double[] A; public int E; public PK(double u, double[] a, int e = EIO) { U = u; A = a; E = e; } }

        static void Base(Pose P, Cr c)
        {
            P.Low = c != null && c.Bao ? 11 : 0; P.Dx = P.Up = P.Rot = P.Sq = 0; P.Rate = 20; P.X = P.Y = P.S = P.Pv = 0;
            P.Trail = P.Spinning = P.Bed = P.G = false;
            Array.Clear(P.E, 0, P.E.Length);
            P.E[Ch.Smile] = 1; P.E[Ch.Open] = 0.35; P.E[Ch.Blush] = 0.5;
        }
        static void Hands(Pose P, double d, double h0, double h1, double h2, double h3)
        {
            var e = P.E;
            if (d > 0) { e[Ch.HLx] = h0; e[Ch.HLy] = h1; e[Ch.HRx] = h2; e[Ch.HRy] = h3; } else { e[Ch.HLx] = -h2; e[Ch.HLy] = h3; e[Ch.HRx] = -h0; e[Ch.HRy] = h1; }
            e[Ch.HLz] = e[Ch.HRz] = 14;
            if (P.Low != 0) { e[Ch.HLx] = 3.5 + e[Ch.HLx] * 0.25; e[Ch.HRx] = -3.5 + e[Ch.HRx] * 0.25; e[Ch.HLy] = P.Low + e[Ch.HLy] * 0.25; e[Ch.HRy] = P.Low + e[Ch.HRy] * 0.25; }
        }
        // where the hands are: [[u, pose, ease], ...]
        static void Paws(Pose P, double d, double u, PK[] L)
        {
            var A = L[0].A; double h0 = A[0], h1 = A[1], h2 = A[2], h3 = A[3];
            for (int i = 1; i < L.Length; i++)
            {
                if (u >= L[i].U) { A = L[i].A; h0 = A[0]; h1 = A[1]; h2 = A[2]; h3 = A[3]; continue; }
                double x = Clamp((u - L[i - 1].U) / (L[i].U - L[i - 1].U), 0, 1), k = x <= 0 ? 0 : Ez(L[i].E, x);
                var a = L[i - 1].A; var b = L[i].A;
                h0 = a[0] + (b[0] - a[0]) * k; h1 = a[1] + (b[1] - a[1]) * k; h2 = a[2] + (b[2] - a[2]) * k; h3 = a[3] + (b[3] - a[3]) * k;
                break;
            }
            Hands(P, d, h0, h1, h2, h3);
        }
        static void Grip(Pose P, double ang, double bat) { P.G = true; P.GAng = ang; P.GBat = bat; }

        static readonly double[] BUMPHIT = { 12, -6, 4, -6 }, TOSSDOWN = { 6, 8, -6, 8 };
        static readonly PK[] PwSwing = { new PK(0, HUG), new PK(0.28, COCK), new PK(0.37, COCK), new PK(0.5, STRIKE, EI), new PK(0.74, STRIKE), new PK(1, HUG) };
        static readonly PK[] PwSlam = { new PK(0, HUG), new PK(0.2, TIGHT), new PK(0.38, COCK, EO), new PK(0.56, COCK), new PK(0.66, STRIKE, EI), new PK(0.82, STRIKE), new PK(1, HUG) };
        static readonly PK[] PwToss = { new PK(0, HUG), new PK(0.32, COCK), new PK(0.46, STRIKE, EI), new PK(0.62, STRIKE), new PK(0.78, TOSSDOWN), new PK(1, HUG) };
        static readonly PK[] PwWhirl = { new PK(0, HUG), new PK(0.2, TIGHT), new PK(0.84, TIGHT), new PK(1, HUG) };
        static readonly PK[] PwBump = { new PK(0, HUG), new PK(0.26, TIGHT), new PK(0.48, BUMPHIT, EI), new PK(0.7, TIGHT), new PK(1, HUG) };
        static readonly PK[] PwStagger = { new PK(0, TIGHT), new PK(0.4, TIGHT), new PK(1, HUG) };
        static readonly PK[] PwPlop = { new PK(0, HUG), new PK(0.16, TIGHT), new PK(0.5, HUG), new PK(1, HUG) };
        static readonly PK[] PwReel = { new PK(0, TIGHT), new PK(0.7, TIGHT), new PK(1, HUG) };
        static readonly PK[] PwDuck = { new PK(0, HUG), new PK(0.24, OVER, EO), new PK(0.62, OVER), new PK(1, HUG) };
        static readonly PK[] PwLaugh = { new PK(0, HUG), new PK(0.3, TIGHT), new PK(0.7, TIGHT), new PK(1, HUG) };

        // (the keyframes as squad.js has them)
        static readonly double[]
            SwDx = Kt("[[0, 0], [0.3, -13, 'io'], [0.5, c.reach, 'i'], [0.64, c.reach * 0.9], [1, 0, 'io']]"),
            SwUp = Kt("[[0, 0], [0.28, 0], [0.42, 26, 'o'], [0.53, 2, 'i'], [0.7, 0], [0.84, 10, 'o'], [1, 0, 'i']]"),
            SwRot = Kt("[[0, 0], [0.3, -13, 'io'], [0.5, 17, 'i'], [0.62, 12, 'o'], [0.86, -3, 'io'], [1, 0, 'io']]"),
            SwSq = Kt("[[0, 0], [0.22, 0.17, 'io'], [0.42, -0.16, 'o'], [0.54, 0.15, 'i'], [0.7, -0.06, 'io'], [0.84, -0.06], [1, 0.05]]"),
            SwTurn = Kt("[[0, 0], [0.28, -0.38, 'io'], [0.5, 0.46, 'i'], [0.72, 0.38], [1, 0, 'io']]"),
            SwLean = Kt("[[0, 0], [0.3, 5, 'io'], [0.5, -6, 'i'], [1, 0, 'io']]"),
            SwEar = Kt("[[0, 0], [0.3, -10], [0.44, 14, 'o'], [0.56, -16, 'i'], [0.8, 4], [1, 0]]"),
            SwAng = Kt("[[0, -86], [0.28, -64, 'io'], [0.37, -70], [0.44, -6, 'i'], [0.5, 84], [0.57, 108, 'o'], [0.74, 88, 'io'], [1, 86]]"),
            SwBat = Kt("[[0, 0], [0.24, 1, 'io'], [0.76, 1], [1, 0, 'io']]"),
            SlDx = Kt("[[0, 0], [0.2, -4], [0.66, c.reach * 1.1, 'io'], [0.74, c.reach * 1.1], [1, 0, 'io']]"),
            SlUp = Kt("[[0, 0], [0.2, 0], [0.44, 92, 'o'], [0.52, 92], [0.66, 4, 'i'], [0.74, 0], [0.86, 20, 'o'], [1, 0, 'i']]"),
            SlRot = Kt("[[0, 0], [0.2, -4], [0.42, -18, 'o'], [0.54, -12], [0.66, 18, 'i'], [0.78, 6, 'o'], [1, 0, 'io']]"),
            SlSq = Kt("[[0, 0], [0.18, 0.3, 'io'], [0.3, -0.24, 'o'], [0.5, -0.08], [0.62, -0.18, 'i'], [0.68, 0.32, 'o'], [0.8, -0.08, 'io'], [1, 0]]"),
            SlFoot = Kt("[[0, 0], [0.24, 0], [0.4, 8, 'o'], [0.62, 4], [0.68, 0]]"),
            SlEar = Kt("[[0, 0], [0.18, -14], [0.32, -10], [0.6, 18, 'i'], [0.68, -20, 'o'], [1, 0]]"),
            SlTurn = Kt("[[0, 0], [0.4, -0.3], [0.54, -0.3], [0.66, 0.42], [1, 0]]"),
            SlAng = Kt("[[0, -86], [0.2, -86], [0.38, -40, 'o'], [0.54, -56], [0.61, 0, 'i'], [0.66, 92], [0.72, 116, 'o'], [0.84, 90], [1, 86, 'io']]"),
            SlBat = Kt("[[0, 0], [0.2, 0], [0.34, 1, 'io'], [0.84, 1], [1, 0, 'io']]"),
            ToDx = Kt("[[0, 0], [0.32, -14, 'io'], [0.46, 12, 'i'], [1, 0, 'io']]"),
            ToUp = Kt("[[0, 0], [0.34, 0], [0.46, 12, 'o'], [0.58, 0, 'i']]"),
            ToRot = Kt("[[0, 0], [0.32, -16, 'io'], [0.46, 16, 'i'], [0.64, 8], [1, 0, 'io']]"),
            ToSq = Kt("[[0, 0], [0.3, 0.14], [0.46, -0.14, 'o'], [0.6, 0.1], [0.76, 0.16, 'io'], [0.9, -0.08, 'o'], [1, 0]]"),
            ToTurn = Kt("[[0, 0], [0.32, -0.42, 'io'], [0.46, 0.5, 'i'], [0.7, 0.4], [1, 0, 'io']]"),
            ToLean = Kt("[[0, 0], [0.32, 7], [0.46, -7, 'i'], [1, 0]]"),
            ToAng = Kt("[[0, -86], [0.32, -72, 'io'], [0.46, 50, 'i']]"),
            ToBat = Kt("[[0, 0], [0.26, 1, 'io']]"),
            WhA = Kt("[[0, 0], [0.18, -20, 'io'], [0.82, 720, 'io'], [1, 720]]"),
            WhSq = Kt("[[0, 0], [0.16, 0.2], [0.26, -0.1], [0.8, -0.08], [0.88, 0.14], [1, 0]]"),
            BuDx = Kt("[[0, 0], [0.26, -18, 'io'], [0.48, c.reach * 1.35, 'i'], [0.56, c.reach * 1.1], [0.8, 4, 'o'], [1, 0]]"),
            BuUp = Kt("[[0, 0], [0.26, 0], [0.4, 34, 'o'], [0.5, 12, 'i'], [0.62, 26, 'o'], [0.8, 0, 'i'], [0.88, 7, 'o'], [1, 0, 'i']]"),
            BuSq = Kt("[[0, 0], [0.24, 0.3, 'io'], [0.36, -0.2, 'o'], [0.49, 0.28, 'i'], [0.62, -0.16, 'o'], [0.81, 0.24, 'i'], [0.92, -0.08], [1, 0]]"),
            BuRot = Kt("[[0, 0], [0.26, -12], [0.46, 20, 'i'], [0.62, -14, 'o'], [0.84, 4], [1, 0]]"),
            BuTurn = Kt("[[0, 0], [0.4, 0.4, 'io'], [0.6, 0.3], [1, 0]]"),
            BuAng = Kt("[[0, 86], [0.3, 70], [0.48, 40, 'i'], [0.7, 80], [1, 86]]"),
            StDx = Kt("[[0, 0], [0.18, 26, 'o'], [0.5, 18], [1, 0, 'io']]"),
            StRot = Kt("[[0, 0], [0.14, 24, 'o'], [0.36, -10, 'io'], [0.56, 7, 'io'], [1, 0, 'io']]"),
            StUp = Kt("[[0, 0], [0.14, 12, 'o'], [0.34, 0, 'i']]"),
            StSq = Kt("[[0, 0.2], [0.12, 0.2], [0.26, -0.12, 'o'], [0.44, 0.1, 'io'], [0.66, -0.04], [1, 0]]"),
            PlDx = Kt("[[0, 0], [0.2, 20, 'o'], [0.8, 18], [1, 0, 'io']]"),
            PlUp = Kt("[[0, 0], [0.14, 22, 'o'], [0.28, -3, 'i'], [0.38, 4], [0.48, -3], [0.8, 0], [0.9, 12, 'o'], [1, 0, 'i']]"),
            PlSq = Kt("[[0, 0.16], [0.14, -0.14, 'o'], [0.28, 0.28, 'i'], [0.4, -0.04], [0.52, 0.06], [0.78, 0.1], [0.9, -0.14, 'o'], [1, 0]]"),
            PlRot = Kt("[[0, 0], [0.14, 16, 'o'], [0.3, 6], [0.8, 5], [1, 0]]"),
            PlEar = Kt("[[0, 12], [0.28, -20, 'i'], [0.6, 0]]"),
            ReA = Kt("[[0, 0], [0.6, 360, 'o'], [1, 360]]"),
            ReDx = Kt("[[0, 0], [0.3, 24, 'o'], [1, 0, 'io']]"),
            DuSq = Kt("[[0, 0], [0.22, 0.36, 'o'], [0.55, 0.34], [0.72, -0.12, 'o'], [1, 0]]");

        void MovePose(Cr c, int n, double u, double d, Pose P)
        {
            Base(P, c); var e = P.E; double R = c.Reach;
            switch (n)
            {
                case Swing: // an overhand swing, with a hop into it
                    P.Dx = d * K(SwDx, u, R); P.Up = K(SwUp, u); P.Rot = d * K(SwRot, u); P.Sq = K(SwSq, u);
                    e[Ch.Turn] = d * K(SwTurn, u); e[Ch.Lean] = -d * K(SwLean, u); e[Ch.Htilt] = -e[Ch.Lean];
                    e[Ch.Open] = u < 0.34 ? 0.15 : u < 0.6 ? 1 : 0.8; e[Ch.Hap] = u > 0.54 ? 1 : 0; e[Ch.Lx] = d * (u < 0.5 ? 0.9 : 0);
                    e[Ch.FootL] = 5 * Math.Sin(Math.PI * Clamp((u - 0.3) / 0.24, 0, 1)); e[Ch.FootR] = -e[Ch.FootL] * 0.6; e[Ch.EarL] = e[Ch.EarR] = K(SwEar, u);
                    Paws(P, d, u, PwSwing); Grip(P, d * K(SwAng, u), K(SwBat, u));
                    P.Rate = u > 0.3 && u < 0.56 ? 60 : 20; P.Trail = u > 0.38 && u < 0.55; break;
                case Slam: // a big jump off the mattress, and down on somebody
                    P.Dx = d * K(SlDx, u, R); P.Up = K(SlUp, u); P.Rot = d * K(SlRot, u); P.Sq = K(SlSq, u);
                    e[Ch.Open] = u < 0.2 ? 0.1 : 1; e[Ch.Hap] = u > 0.22 ? 1 : 0; e[Ch.FootL] = K(SlFoot, u); e[Ch.FootR] = -e[Ch.FootL] * 0.7; e[Ch.EarL] = e[Ch.EarR] = K(SlEar, u);
                    e[Ch.Turn] = d * K(SlTurn, u); e[Ch.Ly] = u > 0.3 && u < 0.66 ? 0.6 : 0;
                    Paws(P, d, u, PwSlam); Grip(P, d * K(SlAng, u), K(SlBat, u));
                    P.Rate = u > 0.5 && u < 0.7 ? 60 : 22; P.Trail = u > 0.55 && u < 0.69; P.Bed = u > 0.64 && u < 0.7; break;
                case Toss: // a throw: the pillow flies across the bed, then a new one comes up from under the covers
                    P.Dx = d * K(ToDx, u); P.Up = K(ToUp, u); P.Rot = d * K(ToRot, u); P.Sq = K(ToSq, u);
                    e[Ch.Turn] = d * K(ToTurn, u); e[Ch.Lean] = -d * K(ToLean, u); e[Ch.Lx] = d; e[Ch.Open] = u < 0.4 ? 0.1 : 0.9; e[Ch.Hap] = u > 0.6 ? 1 : 0;
                    e[Ch.WinkL] = d > 0 && u < 0.4 ? 1 : 0; e[Ch.WinkR] = d < 0 && u < 0.4 ? 1 : 0; e[Ch.Pitch] = -0.5 * Math.Sin(Math.PI * Clamp((u - 0.62) / 0.26, 0, 1));
                    Paws(P, d, u, PwToss);
                    if (u < 0.46) Grip(P, d * K(ToAng, u), K(ToBat, u)); else Grip(P, d * 86, 0);
                    c.Pa = u < 0.46 ? 1 : u < 0.76 ? 0 : Sm(0.76, 0.9, u); P.Rate = u > 0.3 && u < 0.5 ? 60 : 20; P.Trail = u > 0.38 && u < 0.46; break;
                case Whirl: // round and round, pillow out in front
                {
                    double a = K(WhA, u), k = Sm(0.1, 0.24, u) * (1 - Sm(0.84, 0.95, u));
                    e[Ch.Spin] = a * d; P.Up = 8 * Math.Abs(Math.Sin(u * 14)) * Sm(0.15, 0.25, u) * (1 - Sm(0.75, 0.85, u)); P.Sq = K(WhSq, u);
                    P.Rot = 6 * Math.Sin(u * 22) * Sm(0.2, 0.3, u) * (1 - Sm(0.8, 1, u)); P.Dx = d * 22 * Math.Sin(Math.PI * Clamp((u - 0.15) / 0.7, 0, 1));
                    e[Ch.Open] = 1; e[Ch.Hap] = u < 0.86 ? 1 : 0; e[Ch.Sqz] = u > 0.86 ? 1 - Sm(0.94, 1, u) : 0; e[Ch.EarL] = e[Ch.EarR] = 12 * k;
                    Paws(P, 1, u, PwWhirl); Grip(P, c.Side * 88, 0); P.Spinning = true; P.Rate = 40; P.Trail = k > 0.8; break;
                }
                case Bump: // no reach: bounces into people behind the pillow
                    P.Dx = d * K(BuDx, u, R); P.Up = K(BuUp, u); P.Sq = K(BuSq, u); P.Rot = d * K(BuRot, u);
                    e[Ch.Turn] = d * K(BuTurn, u); e[Ch.Open] = u < 0.3 ? 0 : 0.9; e[Ch.Hap] = u > 0.3 ? 1 : 0;
                    Paws(P, d, u, PwBump); Grip(P, d * K(BuAng, u), 0); P.Rate = 30; break;
                // what happens to the one who's hit
                case Stagger:
                {
                    double k = 1 - u;
                    P.Dx = d * K(StDx, u); P.Rot = d * K(StRot, u); P.Up = K(StUp, u); P.Sq = K(StSq, u);
                    e[Ch.Sqz] = u < 0.46 ? 1 : 0; e[Ch.Open] = u < 0.46 ? 0.75 : 0.8; e[Ch.Mw] = -0.2 * k; e[Ch.Hap] = u > 0.5 ? 1 : 0;
                    e[Ch.EarL] = e[Ch.EarR] = -18 * k * Math.Cos(u * 14); e[Ch.Turn] = d * 0.25 * k;
                    Paws(P, d, u, PwStagger); Grip(P, c.Side * (86 + 22 * Math.Sin(u * 16) * k), 0); P.Rate = 40; break;
                }
                case Plop:
                    P.Dx = d * K(PlDx, u); P.Up = K(PlUp, u); P.Sq = K(PlSq, u); P.Rot = d * K(PlRot, u);
                    e[Ch.Sit] = u > 0.12 && u < 0.82 ? 1 : 0; e[Ch.Sqz] = u < 0.4 ? 1 : 0; e[Ch.Open] = 0.9; e[Ch.Hap] = u > 0.46 ? 1 : 0; e[Ch.EarL] = e[Ch.EarR] = K(PlEar, u);
                    Paws(P, d, u, PwPlop); Grip(P, c.Side * (86 + 16 * Math.Sin(u * 15) * (1 - u)), 0); P.Rate = 34; break;
                case Reel:
                {
                    double a = K(ReA, u);
                    e[Ch.Spin] = d * a; P.Dx = d * K(ReDx, u); P.Rot = d * 9 * Math.Sin(u * 16) * (1 - u); P.Up = 7 * Math.Abs(Math.Sin(u * 12)) * (1 - u); P.Sq = 0.08 * Math.Sin(u * 18) * (1 - u);
                    e[Ch.Sqz] = u < 0.3 || u > 0.55 ? 1 - Sm(0.85, 1, u) : 0; e[Ch.Open] = 0.6;
                    Paws(P, 1, u, PwReel); Grip(P, c.Side * 86, 0); P.Spinning = true; P.Rate = 34; break;
                }
                case Duck: // ducking under a swing, pillow over the head
                    P.Sq = K(DuSq, u); e[Ch.Pitch] = -0.4 * Math.Sin(Math.PI * u); e[Ch.Hap] = u > 0.6 ? 1 : 0; e[Ch.Close] = u < 0.5 ? 0.7 : 0; e[Ch.Open] = u > 0.55 ? 0.8 : 0.1;
                    e[Ch.EarL] = e[Ch.EarR] = -16 * Math.Sin(Math.PI * u);
                    Paws(P, d, u, PwDuck); Grip(P, c.Side * 88, 0); P.Rate = 40; break;
                case Guitar: // the pillow its guitar: strumming, head banging, one last jump
                {
                    double k = Sm(0, 0.08, u) * (1 - Sm(0.9, 1, u)), b = u * MoveDur[Guitar] * Math.PI * 4.6, s1 = Math.Sin(b), end = Math.Sin(Math.PI * Clamp((u - 0.76) / 0.16, 0, 1));
                    P.Up = 5 * Math.Abs(Math.Sin(b / 2)) * k * (1 - end) + 44 * end; P.Rot = d * (-9 + 5 * Math.Sin(b / 2)) * k; P.Dx = d * 16 * Math.Sin(u * Math.PI * 3) * k; P.Sq = 0.07 * s1 * k * (1 - end) - 0.12 * end;
                    e[Ch.Pitch] = 0.55 * s1 * k * (1 - end); e[Ch.Htilt] = d * 8 * Math.Sin(b / 2) * k; e[Ch.Turn] = d * 0.24 * k; e[Ch.Open] = 0.55 + 0.45 * Math.Abs(s1); e[Ch.Hap] = 1; e[Ch.Tongue] = end > 0.1 ? 1 : 0;
                    e[Ch.EarL] = e[Ch.EarR] = -14 * s1 * k; e[Ch.FootL] = 6 * Math.Max(0, s1) * k + 7 * end; e[Ch.FootR] = -7 * end;
                    double str = 5 * s1;
                    Hands(P, d, Lerp(6, 13, k), Lerp(1, 5 + str, k), Lerp(-6, 1, k), Lerp(1, -13, k)); Grip(P, d * Lerp(86, 56 + 3 * s1, k), 0); P.Rate = 34; break;
                }
                case Dance: // the pillow waved up high like a flag, side to side across the bed, a spin to finish
                {
                    double k = Sm(0, 0.1, u) * (1 - Sm(0.9, 1, u)), w = Clamp(u / 0.72, 0, 1) * Math.PI * 4, sp = Sm(0.72, 0.92, u), sw = Math.Sin(w);
                    P.Dx = d * 52 * sw * k; P.Up = 15 * Math.Abs(Math.Cos(w)) * k + 14 * Math.Sin(Math.PI * sp); P.Rot = d * 11 * Math.Cos(w) * k * (1 - sp); P.Sq = 0.08 * Math.Cos(w * 2) * k;
                    e[Ch.Spin] = d * 360 * sp; e[Ch.Hap] = 1; e[Ch.Open] = 0.8; e[Ch.Blush] = 0.8; e[Ch.Turn] = d * 0.3 * Math.Cos(w) * k * (1 - sp); e[Ch.Wag] = 16 * Math.Sin(w * 2);
                    e[Ch.FootL] = 8 * Math.Max(0, sw) * k; e[Ch.FootR] = 8 * Math.Max(0, -sw) * k; e[Ch.EarL] = e[Ch.EarR] = 12 * Math.Sin(w * 2) * k;
                    Hands(P, d, Lerp(6, 3, k), Lerp(1, -3 - 5 * sw, k), Lerp(-6, 5, k), Lerp(1, -16, k)); Grip(P, d * (1 - 2 * Sm(0.35, 0.42, u)) * Lerp(86, 52 + 24 * Math.Sin(w * 2), k), Sm(0.04, 0.14, u) * (1 - Sm(0.7, 0.8, u))); P.Rate = 40; break;   // (out to one side, then the other: never over its face)
                }
                case Waltz: // eyes shut, the pillow hugged upright, its partner: slow turns across the bed
                {
                    double k = Sm(0, 0.12, u) * (1 - Sm(0.88, 1, u)), w = u * Math.PI * 2;
                    e[Ch.Spin] = d * 720 * EzS.At(Clamp((u - 0.12) / 0.76, 0, 1)); P.Spinning = u > 0.12 && u < 0.88;
                    P.Dx = d * 46 * Math.Sin(w) * k; P.Up = 7 * Math.Abs(Math.Sin(w * 3)) * k; P.Rot = 7 * Math.Sin(w * 1.5) * k; P.Sq = 0.05 * Math.Sin(w * 3) * k;
                    e[Ch.Close] = k; e[Ch.Open] = 0; e[Ch.Smile] = 1; e[Ch.Blush] = 1; e[Ch.Htilt] = 9 * k; e[Ch.EarL] = e[Ch.EarR] = -5 * k;
                    Hands(P, 1, Lerp(6, 9, k), Lerp(1, -7, k), Lerp(-6, -9, k), Lerp(1, -7, k)); Grip(P, c.Side * Lerp(86, 12, k), 0); P.Rate = 24; break;
                }
                case Flip: // the bed a trampoline: down, right over in the air with the pillow held tight, and a thump
                {
                    double air = Clamp((u - 0.2) / 0.56, 0, 1), arc = Math.Sin(Math.PI * air), on = arc > 0 ? 1 : 0;
                    P.Up = 112 * arc; P.Rot = d * 360 * EzIO.At(air); P.Pv = Sm(0, 0.12, air) * (1 - Sm(0.88, 1, air)); P.Bed = u > 0.74 && u < 0.8;
                    P.Sq = u < 0.2 ? 0.32 * Math.Sin(Math.PI * u / 0.4) : u > 0.76 ? 0.3 * Math.Sin(Math.PI * Clamp((u - 0.76) / 0.24, 0, 1)) : -0.12 * arc;
                    e[Ch.Open] = u < 0.18 ? 0.1 : 1; e[Ch.Hap] = u > 0.2 ? 1 : 0; e[Ch.FootL] = 8 * arc; e[Ch.FootR] = -8 * arc; e[Ch.EarL] = e[Ch.EarR] = 14 * (air < 0.5 ? -arc : arc) * on;
                    Paws(P, 1, u, PwLaugh); Grip(P, c.Side * 86, 0); P.Rate = 40; break;
                }
                case Juggle: // the pillow thrown up, a twirl and a clap under it, caught
                {
                    double up = Sm(0.14, 0.22, u), dn = Sm(0.66, 0.78, u), tw = Sm(0.26, 0.56, u), clap = u > 0.28 && u < 0.58 ? Math.Abs(Math.Sin((u - 0.28) / 0.3 * Math.PI * 3)) : 0, reach = up * (1 - dn);
                    P.Sq = 0.24 * Math.Sin(Math.PI * Clamp(u / 0.18, 0, 1)) - 0.12 * Math.Sin(Math.PI * Clamp((u - 0.16) / 0.16, 0, 1)) + 0.22 * Math.Sin(Math.PI * Clamp((u - 0.68) / 0.16, 0, 1));
                    P.Up = 16 * Math.Sin(Math.PI * Clamp((u - 0.16) / 0.16, 0, 1)) + 12 * Math.Sin(Math.PI * Clamp((u - 0.84) / 0.16, 0, 1)); P.Rot = d * 5 * Math.Sin(u * 14) * reach;
                    e[Ch.Spin] = d * 360 * tw; e[Ch.Ly] = -reach; e[Ch.Pitch] = -0.35 * reach; e[Ch.Open] = 0.9; e[Ch.Hap] = u > 0.7 || clap > 0 ? 1 : 0; e[Ch.EarL] = e[Ch.EarR] = 10 * Math.Sin(Math.PI * tw);
                    double hx = Lerp(6, 11 * clap + (1 - clap) * 2, reach), hy = u < 0.14 ? 1 + 8 * Math.Sin(Math.PI * u / 0.14) : Lerp(1, tw > 0.02 && tw < 0.98 ? -10 : -24, reach);
                    Hands(P, 1, hx, hy, -hx, hy); Grip(P, c.Side * 86, 0); P.Rate = 40; break;
                }
                default: // laugh
                {
                    double k = Math.Sin(Math.PI * u);
                    P.Sq = 0.07 * Math.Sin(u * 40) * k; P.Up = 3 * Math.Abs(Math.Sin(u * 20)) * k; P.Rot = 4 * Math.Sin(u * 13) * k;
                    e[Ch.Hap] = 1; e[Ch.Open] = 0.75 + 0.25 * Math.Sin(u * 40); e[Ch.Blush] = 0.9; e[Ch.Pitch] = 0.3 * k;
                    Paws(P, 1, u, PwLaugh); Grip(P, c.Side * (86 + 6 * Math.Sin(u * 30) * k), 0); break;
                }
            }
        }

        // waiting for a turn: bouncing on the mattress, hugging the pillow; hiding behind it, stiff, when somebody's at the door
        void IdlePose(Cr c, double t, bool scared, Pose P)
        {
            Base(P, c); var e = P.E;
            double p = c.Hop % 1, air = p < 0.2 ? 0 : Math.Sin(Math.PI * Clamp((p - 0.2) / 0.62, 0, 1)), amp = c.Spot == 2 ? 24 : c.Spot == 4 ? 11 : 14, s = c.Side;
            if (scared)
            {
                P.Sq = -0.05 + 0.012 * Math.Sin(t * 46); P.Dx = Math.Sin(t * 52) * 0.9;
                Array.Clear(e, 0, e.Length);
                e[Ch.Wide] = 1; e[Ch.Open] = 0.2; e[Ch.Mw] = -0.35; e[Ch.Smile] = 0; e[Ch.Lx] = 1; e[Ch.Turn] = 0.3; e[Ch.EarL] = 10; e[Ch.EarR] = 10; e[Ch.Blush] = 0;
                Hands(P, 1, 9, -14, -9, -14); Grip(P, s * 88, 0); P.Rate = 26; return;
            }
            P.Up = amp * air; P.Sq = p < 0.2 ? 0.15 * Math.Sin(Math.PI * (p / 0.2)) : -0.07 * air; P.Rot = 3 * Math.Sin(c.Hop * Math.PI) * air;
            double look = Math.Sin(t * 0.9 + c.Spot * 2);
            e[Ch.Turn] = 0.22 * look; e[Ch.Lx] = 0.7 * look; e[Ch.Hap] = Math.Sin(t * 1.3 + c.Spot * 1.7) > 0.5 ? 1 : 0; e[Ch.Open] = 0.35 + 0.35 * air;
            e[Ch.FootL] = 4 * air; e[Ch.FootR] = -3 * air; e[Ch.EarL] = e[Ch.EarR] = 9 * (p < 0.5 ? -air : air); e[Ch.Htilt] = 4 * look; e[Ch.Wag] = 12 * Math.Sin(t * 8 + c.Spot);
            Hands(P, 1, 6, 1 - 3 * air, -6, 1 - 3 * air); Grip(P, s * (86 + 6 * Math.Sin(c.Hop * Math.PI * 2)), 0);
        }

        // in the air and out of bed again: own ways in. k: cover, 0 fighting … 1 under the quilt
        void DivePose(Cr c, double k, double t, Pose P)
        {
            Base(P, c); var e = P.E;
            double l = Clamp((k - 0.14) / 0.52, 0, 1), s = Clamp((k - 0.66) / 0.34, 0, 1), a = Sm(0, 0.1, k) * (1 - Sm(0.12, 0.3, k)), ee = l * l * (3 - 2 * l);
            double dir = Math.Abs(c.B0 - c.FromX) > 4 ? Math.Sign(c.B0 - c.FromX)   : Lft(c) ? 1 : -1, arc = Math.Sin(Math.PI * l);
            double H = 48, rot = 0, pv = 0;
            Array.Clear(e, 0, e.Length);
            e[Ch.Wide] = a; e[Ch.Open] = 0.5 * (1 - s); e[Ch.Smile] = 0.6; e[Ch.EarL] = 12 * a - 10 * arc; e[Ch.EarR] = 12 * a - 10 * arc; e[Ch.Hap] = 0;
            P.Sq = -0.16 * a - 0.13 * arc + 0.2 * Math.Sin(Math.PI * Clamp(s * 1.6, 0, 1)) * (1 - s);
            switch (c.St)
            {
                case DiveSt: H = 66; rot = dir * 62 * Math.Sin(Math.PI * Math.Min(1, l * 1.05)); pv = 1; e[Ch.HLx] = 2; e[Ch.HRx] = -2; e[Ch.HLy] = e[Ch.HRy] = -18 * arc; e[Ch.FootL] = e[Ch.FootR] = -6 * arc; break;
                case Scurry: H = 12 + 14 * Math.Abs(Math.Sin(l * Math.PI * 3)); rot = dir * 12 * arc; e[Ch.Turn] = dir * 0.5 * arc; e[Ch.FootL] = 8 * Math.Sin(l * 28); e[Ch.FootR] = -e[Ch.FootL]; e[Ch.HLy] = e[Ch.HRy] = -6 * arc; e[Ch.HLx] = 5 * Math.Sin(l * 28); e[Ch.HRx] = 5 * Math.Sin(l * 28); break;
                case Flop: H = 54; rot = dir * 40 * arc; pv = 0.7; e[Ch.ArmL] = e[Ch.ArmR] = 60 * arc; e[Ch.EarL] = e[Ch.EarR] = 24 * arc - 24 * Sm(0.8, 1, l) * (1 - s); e[Ch.Open] = 0.8 * (1 - s); e[Ch.Tongue] = arc; e[Ch.FootL] = e[Ch.FootR] = 6 * arc; break;
                case Twirl: H = 44; e[Ch.Spin] = dir * 360 * ee; e[Ch.HLx] = 8 * arc; e[Ch.HRx] = -8 * arc; e[Ch.HLy] = e[Ch.HRy] = -8 * arc; rot = dir * 5 * arc; break;
                default: H = 30; rot = dir * 360 * ee; pv = 1; P.Sq += 0.1 * arc; e[Ch.Close] = 0.6 * arc; break;
            }
            double y = Lerp(c.FromY, c.B1 - 14, ee) - H * arc;
            P.X = Lerp(c.FromX, c.B0, ee); P.Y = l < 1 ? y : Lerp(c.B1 - 14, c.B1, s * s); P.S = Lerp(c.FromS, c.B2, ee);
            P.Rot = rot * (c.St == Roll ? 1 : 1 - s); P.Pv = pv * (1 - s); P.Rate = 45;
        }

        // in bed. open: the door's open; relief: just after it shut
        void BedPose(Cr c, double t, Pose P)
        {
            double b = Math.Sin(t * (1.5 + c.Spot * 0.12) + c.Spot);
            Base(P, null); var e = P.E;
            P.X = c.B0; P.Y = c.B1 + 1.5 * b; P.S = c.B2; P.Sq = 0.025 * b; P.Rate = 16;
            Array.Clear(e, 0, e.Length); e[Ch.Close] = 1; e[Ch.Smile] = 0.5; e[Ch.Blush] = 0.6;
            double tw = Math.Sin(t * 0.53 + c.Spot * 2.1);
            if (_oOpen)
            {
                P.X += Math.Sin(t * 58 + c.Spot) * 0.8; P.Y += 7;
                Array.Clear(e, 0, e.Length); e[Ch.Close] = 1; e[Ch.Smile] = 0.2; e[Ch.Blush] = 0.2; e[Ch.EarL] = -6; e[Ch.EarR] = -6;
                if (c.Spot == 1) e[Ch.Sqz] = 1;
                return;
            }
            if (_relief > 0)
            {
                P.Y -= 9 * Math.Sin(Math.PI * Math.Min(1, _relief));
                Array.Clear(e, 0, e.Length); e[Ch.Hap] = c.Spot % 2; e[Ch.Close] = 0; e[Ch.Open] = 0.35; e[Ch.Smile] = 1; e[Ch.Blush] = 0.8;
                e[Ch.Lx] = Lft(c) ? 0.8 : -0.8; e[Ch.Turn] = Lft(c) ? 0.2 : -0.2; P.Rate = 24; return;
            }
            // (each place's own sleep: the snorer, the peeker, the twitcher, the ear-flicker, the tilted head)
            if (c.Spot == 4) { e[Ch.Open] = 0.16 + 0.16 * b; e[Ch.Mw] = -0.4; }
            if (c.Spot == 1 && tw > 0.2) { e[Ch.Close] = 0; e[Ch.WinkL] = 1; e[Ch.Lx] = 1; P.Y -= 4; }
            if (c.Spot == 3) { e[Ch.EarL] = tw > 0.85 ? 10 * Math.Sin(t * 22) : 0; e[Ch.Tongue] = tw < -0.3 ? 0.6 : 0; e[Ch.Open] = tw < -0.3 ? 0.12 : 0; }
            if (c.Spot == 2) { e[Ch.EarR] = tw > 0.7 ? -12 * Math.Abs(Math.Sin(t * 12)) : 0; e[Ch.Htilt] = 5 * Math.Sin(t * 0.4); }
            if (c.Spot == 0) e[Ch.Htilt] = -6 + 2 * b;
        }

        // ---- the director ----------------------------------------------------------------------------------------------------------
        double _dirT; int _swooshId;
        /// <summary>The tools: no director (the moves started by hand, Force).</summary>
        public bool DirectorOff;
        void Start(Cr c, int n, double d, Cr target)
        {
            c.Beat = -1;
            if (n < Stagger && n != Whirl && c.Side != -d) { c.Side = -d; if (c.HasGa) c.Ga = -c.Ga; }
            c.M = true; c.MId = ++_swooshId; c.MN = n; c.MT = 0; c.MD = d; c.MTarget = target; c.MDone = 0; c.MRel = false;
            c.Reach = target != null ? Clamp(Math.Abs(BX(target.F0) - BX(c.F0)) - 62, 8, 46) : 24;   // (as far apart as they're drawn: the wider bed's BX)
        }
        static bool Free(Cr c) => c.C < 0.02 && !c.M;
        readonly List<Cr> _tmp = new List<Cr>(6);
        void Direct(double dt, double speed)
        {
            _dirT -= dt; if (_dirT > 0) return; _dirT = (0.2 + _r.NextDouble() * 0.22) / speed;
            Cr c = null; foreach (var o in _cr) if (Free(o) && (c == null || o.Wait > c.Wait)) c = o;
            if (c == null) return;
            c.Wait = 0;
            if (_r.NextDouble() < 0.12) { Start(c, Laugh, 1, null); Play(SleepSounds.Giggle); return; }
            _tmp.Clear();
            foreach (var o in _cr) if (o != c && o.C < 0.02 && Math.Abs(o.F0 - c.F0) < 260) _tmp.Add(o);
            if (_tmp.Count == 0) { Solo(c); return; }
            _tmp.Sort((a, b) => Math.Abs(a.F0 - c.F0).CompareTo(Math.Abs(b.F0 - c.F0)));
            int nT = Math.Min(2, _tmp.Count);
            var tg = _tmp[(int)(_r.NextDouble() * nT)]; double d = Math.Sign(tg.F0 - c.F0); if (d == 0) d = 1;
            var mv = SpotMv[c.Spot]; var w = SpotMvW[c.Spot]; double sum = 0; foreach (var x in w) sum += x;
            double r = _r.NextDouble() * sum; int name = Swing;
            for (int i = 0; i < mv.Length; i++) { r -= w[i]; if (r <= 0) { name = mv[i]; break; } }
            Start(c, name, d, tg);
        }
        // nobody to fight (2026-12-13, the user: one player on the starter bed, "so that it won't look strange that he is
        // alone"; also the last one up while the others are in bed): bouncing on, now and then a move of its own at the
        // air, mostly towards the middle of the bed: a whirl, a slam on the mattress (feathers), a swing, a toss up and
        // caught, a laugh
        // (2026-12-28) a night on its own is a party of one: mostly the moves made for it (Party), one after another, never the
        // same twice in a row
        static readonly int[] SoloMv = { Whirl, Slam, Swing, Toss, Laugh }, AloneMv = { Guitar, Dance, Waltz, Flip, Juggle, Slam, Laugh };
        static readonly double[] SoloW = { 3, 3, 3, 2, 2 }, AloneW = { 3, 3, 2.2, 3, 3, 1, 0.6 };
        void Solo(Cr c)
        {
            bool alone = _cr.Count == 1; var mv = alone ? AloneMv : SoloMv; var w = alone ? AloneW : SoloW;
            if (_r.NextDouble() < (alone ? 0.2 : 0.35)) return;
            double sum = 0; for (int i = 0; i < mv.Length; i++) if (!alone || mv[i] != c.Last) sum += w[i];
            double r = _r.NextDouble() * sum; int name = Laugh;
            for (int i = 0; i < mv.Length; i++) { if (alone && mv[i] == c.Last) continue; r -= w[i]; if (r <= 0) { name = mv[i]; break; } }
            c.Last = name;
            double d = c.F0 < 640 ? 1 : -1; if (_r.NextDouble() < 0.3) d = -d;
            Start(c, name, d, null);
            if (name == Laugh) Play(SleepSounds.Giggle);
        }
        // a party move's sounds and notes, on its beats
        void PartyStep(Cr c, int n, double u0, double u)
        {
            bool At(double a) => u0 < a && u >= a;
            double top = c.Wy - c.F2 * 0.86, side = c.MD * c.F2 * 0.42;
            if (n == Juggle)
            {
                if (!c.MRel && u >= 0.2)
                {
                    c.MRel = true; World(c, c.HasGc ? c.GcX : 50, c.HasGc ? c.GcY : 40, out double px, out double py); c.Pa = 0;
                    Throw(c, px, py, true, c.F0, c.F1 - c.F2 * 0.62, 0.5 * MoveDur[Juggle] / Math.Max(0.5, c.Spd * _oSpeed), 128, c.MD * 760, c.MD, null, c.MD, 0, 0, 0, c);
                    Play(SleepSounds.Whoosh);
                }
                if (At(0.33) || At(0.43) || At(0.53)) Play(SleepSounds.Clap);
                if (At(0.7)) { double v = 0.45; Play(() => SleepSounds.Thump(v)); }
                if (At(0.84)) { Play(SleepSounds.Giggle); Note(c.Wx + side, top); }
                return;
            }
            if (n == Flip)
            {
                if (At(0.2)) { Play(SleepSounds.Whoosh); _bedV += 40; }
                if (At(0.76)) { Feathers(c.F0, c.F1 - 14, 5, 0); _bedV += 80; double v = 0.9; Play(() => SleepSounds.Thump(v)); }
                return;
            }
            // (the tunes: a strum a beat, a dance step, a slow waltz)
            int beat = (int)(u * (n == Guitar ? 6 : n == Dance ? 6 : 9)); if (beat == c.Beat || u > 0.9) return;
            c.Beat = beat;
            if (n == Guitar) { Play(() => SleepSounds.Strum(beat)); if (beat % 2 == 1) Note(c.Wx + (beat % 4 == 1 ? side : -side), top + 26); }
            else if (n == Dance) { Play(() => SleepSounds.Tune(beat)); _bedV += 10; if (beat % 2 == 0) Note(c.Wx - side, top - 4); }
            else { Play(() => SleepSounds.Waltz(beat)); if (beat % 3 == 1) Note(c.Wx + (beat % 2 == 0 ? side : -side), top + 16, true); }
        }
        /// <summary>The tools: squishy i starts a move ("swing", "slam", "toss", "whirl", "bump", "stagger", "plop", "reel",
        /// "duck", "laugh", "guitar", "dance", "waltz", "flip", "juggle") one way (d) at squishy `target` (-1: none).</summary>
        public void Force(int i, string move, double d, int target)
        {
            if (i < 0 || i >= _cr.Count) return;
            int n = Array.IndexOf(MoveName, move); if (n < 0) return;
            var c = _cr[i]; c.M = false; Start(c, n, d, target >= 0 && target < _cr.Count ? _cr[target] : null);
        }
        /// <summary>The tools: squishy i's link to its rig; the move it's making ("" none).</summary>
        public SleepLink TestLink(int i) => _cr[i].Link;
        public string TestMove(int i) => _cr[i].M ? MoveName[_cr[i].MN] : "";
        /// <summary>The tools: where squishy i is in its hop (0..1) and how long it's waited.</summary>
        public void SetHop(int i, double hop) { if (i >= 0 && i < _cr.Count) { _cr[i].Hop = hop; _cr[i].Wait = 0; } }

        static readonly string[] HardWords = { "WHAM!", "BOING!" }, SoftWords = { "POOF!", "FWUMP!", "PAFF!" };
        void Land(Cr tg, double d, double x, double y, bool hard)
        {
            if (tg == null || tg.C > 0.15) return;
            if (tg.M && Reacts(tg.MN) && tg.MT < 0.15) return;
            double k = _r.NextDouble(); tg.M = false;
            Start(tg, hard ? (k < 0.6 || tg.Spot == 4 ? Plop : Reel) : k < 0.55 ? Stagger : k < 0.8 || tg.Spot == 4 ? Plop : Reel, d, null);
            tg.Stop = 0.055; tg.Spd = 1;
            Feathers(x, y, hard ? 6 : 4, d);
            Hit(x, y, hard);
            double v = hard ? 1.25 : 1; Play(() => SleepSounds.Thump(v));
            _bedV += hard ? 90 : 30;
            if (hard) foreach (var o in _cr) if (o != tg && o.C < 0.1 && !o.M) o.Py.V -= 130;
            bool burst = false; foreach (var p in _pops) if (p.Burst) burst = true;
            if (!burst && _r.NextDouble() < (hard ? 0.7 : 0.2))
                PopBurst(hard ? HardWords[(int)(_r.NextDouble() * 2)] : SoftWords[(int)(_r.NextDouble() * 3)], x + d * 34, y - 64);
            if (_r.NextDouble() < 0.4) Play(SleepSounds.Giggle);
        }

        // ---- every frame: one squishy (squad.js drawSquish) -------------------------------------------------------------------
        bool _oScared, _oFrozen, _oOpen; double _oSpeed = 1, _oSlinkT, _oSlink;
        double _bedX, _bedV;   // the mattress's bounce (squad.js BED)
        bool FightNow => G.Held && G.Freeze <= 0;

        void StepSquish(Cr c, double t, double dt)
        {
            var q = G.Sq[c.I]; double cov0 = c.C, cov = _oSlink > 0 && c.Culprit ? Lerp(q.C, 1, _oSlink) : q.C, sp = c.Spd * _oSpeed; c.C = cov;
            var P = c.P; double dt2 = dt;
            if (c.Stop > 0) { c.Stop -= dt; dt2 = 0; }
            if (cov > 0 && cov0 <= 0)
            {
                c.FromX = c.HasW ? c.Wx : c.F0; c.FromY = c.HasW ? c.Wy : c.F1; c.FromS = c.F2; c.M = false;
                if (c.Pa > 0.4) { World(c, c.HasGc ? c.GcX : 50, c.HasGc ? c.GcY : 70, out double px, out double py); Throw(c, px, py, false, 0, 0, 0, 0, c.Side * 420, 0, null, 0, c.Side * 110, -190, 0.36); }
                c.Pa = 0;
            }
            if (cov >= 1) { c.FromX = c.F0; c.FromY = c.F1; c.FromS = c.F2; }
            if (cov <= 0 && cov0 > 0) { c.Ps.X = 0.16 + _r.NextDouble() * 0.1; c.Hop = _r.NextDouble() * 0.3; c.Pa = 0; c.M = false; c.Wait = _r.NextDouble() * 0.4; }
            if (cov <= 0)
            {
                c.Pa = c.M && (c.MN == Toss || c.MN == Juggle && c.MRel) ? c.Pa : Math.Min(1, c.Pa + dt * 9); c.Wait += dt;
                // (somebody's at the door: the party's over at once, what's left of the move going in a blink)
                if (c.M && Party(c.MN) && c.MN != Flip && c.MN != Juggle && (_oScared || _oFrozen))
                {
                    c.M = false; c.Hop = 0.02; c.OffX = P.Dx; c.OffUp = P.Up; c.OffRot = P.Rot; c.OffSpin = P.E[Ch.Spin] % 360;
                    if (Math.Abs(c.OffSpin) > 180) c.OffSpin -= 360 * Math.Sign(c.OffSpin);
                }
                if (_oFrozen)
                {
                    Base(P, c); var e = P.E; Array.Clear(e, 0, e.Length);
                    e[Ch.Wide] = 1; e[Ch.Open] = 0.5; e[Ch.Mw] = -0.4; e[Ch.Smile] = 0; e[Ch.Frown] = 0.5; e[Ch.Lx] = 1; e[Ch.Turn] = 0.2; e[Ch.EarL] = 6; e[Ch.EarR] = 6; e[Ch.Teary] = _oSlinkT > 0.9 ? 1 : 0;
                    P.Sq = -0.1 + 0.01 * Math.Sin(t * 60); P.Dx = Math.Sin(t * 60) * 0.7; Hands(P, 1, 8, -8, -8, -8); Grip(P, c.Side * 86, 0); c.M = false;
                }
                else if (c.M)
                {
                    int n = c.MN; double dur = MoveDur[n], u0 = c.MT / dur; c.MT += dt2 * sp; double u = Math.Min(1, c.MT / dur);
                    if (n == Toss && !c.MRel && u >= 0.46)
                    {
                        c.MRel = true;
                        World(c, c.HasGc ? c.GcX : 50 + c.MD * 24, c.HasGc ? c.GcY : 40, out double px, out double py);
                        var tg = c.MTarget;
                        if (tg != null) Throw(c, px, py, true, tg.F0, tg.F1 - tg.F2 * 0.5, 0.3, 46, c.MD * 900, c.MD, tg, c.MD, 0, 0, 0);
                        else Throw(c, px, py, true, c.F0 + c.MD * 30, c.F1 - c.F2 * 1.1, 0.5, 120, c.MD * 500, c.MD, null, c.MD, 0, 0, 0);   // (alone: up and back down)
                        Play(SleepSounds.Whoosh);
                    }
                    foreach (var h in MoveHits[n])
                        if (u0 < h && u >= h)
                        {
                            var tg = c.MTarget;
                            bool dodge = tg != null && !tg.M && _r.NextDouble() < 0.16 && n == Swing;
                            if (dodge) { Start(tg, Duck, c.MD, null); Play(SleepSounds.Whoosh); }
                            else if (tg != null)
                            {
                                c.Stop = 0.06; double mx = (c.F0 + tg.F0) / 2 + c.MD * 18, my = tg.F1 - tg.F2 * 0.52;
                                Cr who = tg;
                                if (n == Whirl)
                                {
                                    _tmp.Clear(); foreach (var x in _cr) if (x != c && Math.Abs(x.F0 - c.F0) < 190 && x.C < 0.02) _tmp.Add(x);
                                    if (_tmp.Count > 0 && c.MDone % 2 < _tmp.Count) who = _tmp[c.MDone % 2];
                                }
                                Land(who, c.MD, mx, my, n == Slam || n == Bump);
                            }
                            else if (n == Slam || n == Bump)
                            {
                                // (alone: the pillow on the mattress, a puff of feathers, the bed bounces)
                                double mx = c.F0 + c.MD * 46, my = c.F1 - 18;
                                Feathers(mx, my, 3, c.MD); _bedV += 60;
                                double v = 0.8; Play(() => SleepSounds.Thump(v));
                            }
                            c.MDone++;
                        }
                    MovePose(c, n, u, c.MD, P);
                    if (Party(n)) PartyStep(c, n, u0, u);
                    if (u0 < 0.34 && u >= 0.34 && (n == Swing || n == Whirl)) Play(SleepSounds.Whoosh);
                    if (P.Bed) _bedV += 14;
                    if (u >= 1) { c.M = false; c.Hop = 0.02; if (n < Stagger) c.Side = n == Bump || n == Whirl ? c.Side : c.MD; }
                }
                else
                {
                    c.Hop += dt2 * sp / (c.Spot == 4 ? 0.7 : 0.58); IdlePose(c, t, _oScared, P);
                    if (Math.Floor(c.Hop) != Math.Floor(c.Hop - dt2 * sp / 0.58) && !_oScared) _bedV += 10;
                }
                if (c.OffX != 0 || c.OffUp != 0 || c.OffRot != 0 || c.OffSpin != 0)
                {
                    if (c.M) c.OffX = c.OffUp = c.OffRot = c.OffSpin = 0;
                    double f = Math.Exp(-14 * dt); c.OffX *= f; c.OffUp *= f; c.OffRot *= f; c.OffSpin *= f;
                    if (Math.Abs(c.OffX) + Math.Abs(c.OffUp) + Math.Abs(c.OffRot) + Math.Abs(c.OffSpin) < 0.2) c.OffX = c.OffUp = c.OffRot = c.OffSpin = 0;
                    P.Dx += c.OffX; P.Up += c.OffUp; P.Rot += c.OffRot; P.E[Ch.Spin] += c.OffSpin;
                }
                P.X = c.F0 + P.Dx; P.Y = c.F1 - P.Up; P.S = c.F2;   // (Pv: the feet, but a somersault's: its middle)
            }
            else if (cov < 1) DivePose(c, cov, t, P);
            else BedPose(c, t, P);
            // smooth the rig's channels, so one move runs into the next
            double r = 1 - Math.Exp(-P.Rate * dt), r2 = Math.Min(1, r * 2);
            P.E[Ch.Sq] += P.Sq;
            for (int n = 0; n < Ch.N; n++)
            {
                double to = P.E[n];
                if (n == Ch.Spin) { c.Ch[n] = Math.Abs(to) >= 359 ? to % 360 : to; c.ChHas[n] = to != 0; continue; }
                if (!c.ChHas[n]) { if (to == 0) continue; c.Ch[n] = to; c.ChHas[n] = true; }
                else c.Ch[n] += (to - c.Ch[n]) * (n == Ch.Sqz || n == Ch.Wide ? r2 : r);
                if (Math.Abs(c.Ch[n]) < 1e-3 && to == 0) { c.ChHas[n] = false; c.Ch[n] = 0; }
            }
            c.Ps.Step(0, dt); c.Py.Step(0, dt);
            var ext = c.Link.Ext;
            for (int n = 0; n < Ch.N; n++) ext[n] = c.ChHas[n] ? c.Ch[n] : 0;
            ext[Ch.Spin] = c.Ch[Ch.Spin];
            ext[Ch.Sq] = Clamp((c.ChHas[Ch.Sq] ? c.Ch[Ch.Sq] : 0) + c.Ps.X, -0.45, 0.42);
            c.Wx = P.X; c.Wy = P.Y + (cov <= 0 ? Math.Min(6, c.Py.X) : 0); c.HasW = true;
            double s = P.S / 100, pvY = 96 - 42 * P.Pv; c.Ws = s; c.Wr = P.Rot; c.Wpv = pvY;
            c.Lift = cov < 0.6 ? _bedX * 0.4 : 0;
            // its shadow on the mattress
            double up = Math.Max(0, (cov <= 0 ? c.F1 : Lerp(c.F1, 400, cov)) - c.Wy);
            c.ShA = cov > 0.5 ? 0 : 0.26 * (1 - Clamp(up / 120, 0, 0.75)); c.ShX = c.Wx; c.ShY = (cov <= 0 ? c.F1 : c.Wy) + 1;
            c.ShRx = P.S * 0.36 * (1 - Clamp(up / 220, 0, 0.5)) * (1 + (c.ChHas[Ch.Sq] ? c.Ch[Ch.Sq] : 0) * 0.5); c.ShRy = P.S * 0.075;
            c.HasP = true; c.CovNow = cov;
            c.Link.ArmsOff = cov >= InBed;
        }

        // the pillow in its paws: its angle, its grip, its bend (squad.js pillows(), the part that doesn't need the paws; the
        // rest is SleepLink's, in the rig's own step)
        void StepPillows(double dt)
        {
            foreach (var c in _cr)
            {
                var P = c.P; var L = c.Link;
                bool show = c.HasP && P.G && c.Pa > 0.02 && c.CovNow < 0.02;
                L.Show = show;
                if (show)
                {
                    double d2 = c.Stop > 0 ? 0 : dt, k2 = P.Rate >= 60 ? 1 : 1 - Math.Exp(-(P.Rate + 14) * dt), a0 = c.HasGa ? c.Ga : P.GAng;
                    c.Ga = !c.HasGa || c.Pa < 0.3 ? P.GAng : Lerp(c.Ga, P.GAng, k2); c.HasGa = true;
                    c.Gb = !c.HasGb ? P.GBat : Lerp(c.Gb, P.GBat, k2); c.HasGb = true;
                    double av = d2 > 0 ? (c.Ga - a0) / d2 : 0; c.Bend.Step(Clamp(-av * 0.02, -17, 17), d2);
                    if (L.HasG) { c.GcX = L.GcX; c.GcY = L.GcY; c.HasGc = true; }
                    L.Ga = c.Ga; L.Gb = c.Gb; L.Bend = c.Bend.X; L.St = 1 + Math.Min(0.2, Math.Abs(av) / 4400); L.Pa = c.Pa; L.Spinning = P.Spinning;
                    // the swoosh behind a swung pillow (where the last step had it)
                    if (P.Trail && c.M && L.HasG)
                    {
                        double rad = L.GGa * Math.PI / 180, ux = Math.Sin(rad), uy = -Math.Cos(rad);
                        WorldAt(L.GWx, L.GWy, L.GWs, L.GWr, L.GWpv, L.Gx + ux * 40, L.Gy + uy * 40, out double tx, out double ty);
                        WorldAt(L.GWx, L.GWy, L.GWs, L.GWr, L.GWpv, L.Gx + ux * 16, L.Gy + uy * 16, out double mx, out double my);
                        Swoosh(tx, ty, mx, my, c.MId);
                    }
                }
                L.Wx = c.Wx; L.Wy = c.Wy; L.Ws = c.Ws; L.Wr = c.Wr; L.Wpv = c.Wpv;   // (squad.js world(): without the mattress's bounce)
            }
        }

        // a point of its own 0-100 box on the stage (squad.js world)
        static void World(Cr c, double x, double y, out double ox, out double oy) => WorldAt(c.Wx, c.Wy, c.Ws, c.Wr, c.Wpv, x, y, out ox, out oy);
        static void WorldAt(double wx, double wy, double ws, double wr, double wpv, double x, double y, out double ox, out double oy)
        {
            double s = ws == 0 ? 1 : ws, a = wr * Math.PI / 180, pv = wpv == 0 ? 96 : wpv, lx = (x - 50) * s, ly = (y - pv) * s;
            ox = wx + lx * Math.Cos(a) - ly * Math.Sin(a); oy = wy - (96 - pv) * s + lx * Math.Sin(a) + ly * Math.Cos(a);
        }

        // ---- pillows in the air (thrown, or dropped on the way to bed) ----------------------------------------------------------
        sealed class Prj { public bool On, Front, To; public int Pc; public double Size, X, Y, R, T, S = 1, A = 1, ToX, ToY, Dur, H, W, Dx, Vx, Vy, Fade, Px, Py; public Cr HitTg, Own; public double HitD; public ScreenPiece P; }
        readonly Prj[] _prj = new Prj[6];
        void Throw(Cr c, double x, double y, bool to, double tx, double ty, double dur, double h, double w, double dx, Cr hit, double hitD, double vx, double vy, double fade, Cr own = null)
        {
            Prj p = null; foreach (var q in _prj) if (!q.On) { p = q; break; }
            if (p == null) return;
            p.On = true; p.Front = to; p.To = to; p.Pc = c.Pc; p.Size = c.F2; p.X = x; p.Y = y; p.R = 0; p.T = 0; p.S = 1; p.A = 1;
            p.ToX = tx; p.ToY = ty; p.Dur = dur; p.H = h; p.W = w; p.Dx = dx; p.HitTg = hit; p.Own = own; p.HitD = hitD; p.Vx = vx; p.Vy = vy; p.Fade = fade; p.Px = x; p.Py = y;
            p.P.Picture = PrjPics[c.Pc % PrjPics.Length];
        }
        static readonly string[] PrjPics = { "Sleep/fx-pillow-0", "Sleep/fx-pillow-1", "Sleep/fx-pillow-2", "Sleep/fx-pillow-3", "Sleep/fx-pillow-4", "Sleep/fx-pillow-5" };
        void StepThrown(double dt)
        {
            foreach (var p in _prj)
            {
                if (!p.On) continue;
                p.T += dt; double x, y, a = 1, s = 1;
                if (p.To)
                {
                    double u = Math.Min(1, p.T / p.Dur); x = Lerp(p.X, p.ToX, u); y = Lerp(p.Y, p.ToY, u) - Math.Sin(Math.PI * u) * p.H; p.R += p.W * dt; s = 1 + 0.12 * Math.Sin(Math.PI * u);
                    if (u >= 1 && p.Own != null)
                    {
                        // (its own thrower catches it: back in its paws)
                        p.On = false; if (p.Own.M && p.Own.MN == Juggle) p.Own.Pa = 1; continue;
                    }
                    if (u >= 1)
                    {
                        if (p.HitTg != null && FightNow) Land(p.HitTg, p.HitD, x, y, false);
                        p.X = x; p.Y = y; p.Vx = -p.Dx * 190; p.Vy = -150; p.To = false; p.T = 0; p.Fade = 0.24; p.W *= 0.6;
                    }
                }
                else { p.Vy += 900 * dt; p.X += p.Vx * dt; p.Y += p.Vy * dt; p.R += p.W * dt * 0.5; x = p.X; y = p.Y; a = 1 - Math.Max(0, (p.T - p.Fade * 0.4) / (p.Fade * 0.6)); }
                if (a <= 0) { p.On = false; continue; }
                p.S = s; p.A = a; p.Px = x; p.Py = y;
            }
        }

        // ---- the swoosh behind a swung pillow, a hit's lines ----------------------------------------------------------------------
        sealed class Tr { public bool On; public double X, Y, X0, Y0, T; public int Id; public long N; }
        readonly Tr[] _tr = new Tr[24];
        long _trN;
        void Swoosh(double x, double y, double x0, double y0, int id)
        {
            Tr t = null; foreach (var q in _tr) if (!q.On) { t = q; break; }
            if (t == null) { foreach (var q in _tr) if (t == null || q.N < t.N) t = q; }
            t.On = true; t.X = x; t.Y = y; t.X0 = x0; t.Y0 = y0; t.T = 0; t.Id = id; t.N = ++_trN;
        }
        sealed class HitL { public bool On, Big; public double X, Y, T; public ScreenPiece P; }
        readonly HitL[] _hits = new HitL[4];
        void Hit(double x, double y, bool big)
        {
            HitL h = null; foreach (var q in _hits) if (!q.On) { h = q; break; }
            if (h == null) return;
            h.On = true; h.X = x; h.Y = y; h.T = 0; h.Big = big;
        }
        void StepFx(double dt)
        {
            foreach (var t in _tr) if (t.On) { t.T += dt; if (t.T > 0.13) t.On = false; }
            foreach (var h in _hits) if (h.On) { h.T += dt; if (h.T >= 0.2) h.On = false; }
        }

        // ---- the quilt: five (six) soft places that rise, flap over somebody sliding in, and ripple ------------------------------------------
        readonly Spr[] _qs = { new Spr(1500, 48, 1), new Spr(1500, 48, 1), new Spr(1500, 48, 1), new Spr(1500, 48, 1), new Spr(1500, 48, 1), new Spr(1500, 48, 1) };
        readonly double[] _qH = new double[6], _qF = new double[6], _qY = new double[6];
        // its top line's points (the mattress's corners, each place, half way between two: SleepPlay.AddQuilt), who's at a place
        readonly double[] _tx = new double[13], _ty = new double[13];   // (2 x places + 1)
        readonly bool[] _qOn = new bool[6];
        double _quiltMin = 1;
        void StepQuilt(double dt, double t, bool open)
        {
            double mn = 1; int np = _np;
            for (int i = 0; i < np; i++) { _qH[i] = -1; _qOn[i] = false; }
            foreach (var c in _cr) { double h = Sm(0.42, 0.9, c.C); _qH[c.Q] = h; _qOn[c.Q] = true; _qF[c.Q] = c.C < 1 ? 26 * Math.Sin(Math.PI * Clamp((c.C - 0.42) / 0.56, 0, 1)) : 0; mn = Math.Min(mn, h); }
            for (int i = 0; i < np; i++) if (_qH[i] < 0) { _qH[i] = mn * 0.9; _qF[i] = 0; }
            double low = 1;
            for (int i = 0; i < np; i++)
            {
                double x = _qs[i].Step(_qH[i] + (open && _qH[i] > 0.9 ? 0.2 : 0), dt);
                _qY[i] = Lerp(406, 342, x) - _qF[i] + (_qH[i] > 0.9 ? 1.6 * Math.Sin(t * (1.5 + i * 0.12) + i) : 0) + _bedX * 0.5;
                low = Math.Min(low, _qH[i]);
            }
            _quiltMin = low;
            double h0 = _qs[0].X, h4 = _qs[np - 1].X;
            _tx[0] = Lerp(358, 398, h0); _ty[0] = Lerp(424, 354, h0); _tx[2 * np] = Lerp(922, 882, h4); _ty[2 * np] = Lerp(424, 354, h4);
            for (int i = 0; i < np; i++) { _tx[1 + 2 * i] = _qx[i]; _ty[1 + 2 * i] = _qY[i]; }
            for (int i = 0; i < np - 1; i++)
            {
                _tx[2 + 2 * i] = (_qx[i] + _qx[i + 1]) / 2;
                _ty[2 + 2 * i] = (_qY[i] + _qY[i + 1]) / 2 + 3 * Math.Max(0, Math.Min(_qs[i].X, _qs[i + 1].X));   // (2026-12-13, the user: its white edge went up and down: no dip when it is down, a soft one over them)
            }
        }
    }
}
