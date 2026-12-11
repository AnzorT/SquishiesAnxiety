// Dance Machine's dancers' moves (2026-12-11: prototypes/dance-machine/demo.html "dancers", line for line): the rig's
// own pose channels (rive-rig's ext: sq, lift, tilt, armL... added to its idle state every frame), keyframed for each
// move (LEFT, DOWN, UP, RIGHT, MISS, and the specials SPIN, STAR JUMP, SHIMMY, the FEVER celebration), blended 90 ms
// into each other, over an idle bounce on the beat (more energy in FEVER) that fades to a quarter under a move, plus a
// little "pulse" for a hit that can't cut a special short. Channels of the page's own: bx / by (the rig's shift, stage
// px) and gx / gy (its gaze: the rig's pointer). Dancer.Update fills Ext (the rig's channels, the same dictionary each
// frame: the screen sends it when it changed) and Bx, By, GazeX, GazeY.
// Pure C# (tools/unity/club-machine-test checks the channels against the sketch's Dancer, frame for frame).
using System;
using System.Collections.Generic;

namespace SquishSquad.Games.Club.Machine
{
    public sealed class MachineMove
    {
        public string Name; public double Dur; public bool Special;
        public int[] Ch; public double[][] K;   // per channel: its index (MachineMoves.CI) and its keys (t, v, ease) x n
    }

    public static class MachineMoves
    {
        // the rig's channels (RC), then the page's (bx, by, gx, gy)
        public static readonly string[] RC = { "sq", "lift", "tilt", "lean", "bend", "turn", "spin", "htilt", "pitch", "armL", "armR", "hLx", "hLy", "hRx", "hRy", "earL", "earR", "wag", "footL", "footR", "sit", "twist",
            "smile", "hap", "open", "wide", "frown", "close", "winkL", "winkR", "teary", "blush", "tongue", "lx", "ly" };
        public static readonly int NR = RC.Length, NC = NR + 4;
        public const int Sq = 0, Lift = 1, Tilt = 2, Lean = 3, Bend = 4, Turn = 5, Spin = 6, HTilt = 7, Pitch = 8, ArmL = 9, ArmR = 10, HLx = 11, HLy = 12, HRx = 13, HRy = 14,
            EarL = 15, EarR = 16, Wag = 17, FootL = 18, FootR = 19, Sit = 20, Twist = 21, Smile = 22, Hap = 23, Open = 24, Wide = 25, Frown = 26, Close = 27, WinkL = 28, WinkR = 29,
            Teary = 30, Blush = 31, Tongue = 32, Lx = 33, Ly = 34, Bx = 35, By = 36, Gx = 37, Gy = 38;
        static int CI(string n) { if (n == "bx") return Bx; if (n == "by") return By; if (n == "gx") return Gx; if (n == "gy") return Gy; int i = Array.IndexOf(RC, n); if (i < 0) throw new ArgumentException("channel " + n); return i; }

        // ---- the easings (EZ) and a key's value (evalK) ------------------------------------------------------------------
        public const int L = 0, I = 1, O = 2, IO = 3, B = 4;
        public static double Ease(int e, double u)
        {
            switch (e)
            {
                case L: return u;
                case I: return u * u;
                case O: return 1 - (1 - u) * (1 - u) * (1 - u);
                case B: return u * u * (3 - 2 * u) + 0.2 * Math.Sin(Math.PI * u) * u;
                default: return u * u * (3 - 2 * u);
            }
        }
        public static double EvalK(double[] k, double t)
        {
            int n = k.Length / 3;
            if (t <= k[0]) return k[1];
            if (t >= k[(n - 1) * 3]) return k[(n - 1) * 3 + 1];
            int i = 1; while (k[i * 3] < t) i++;
            double at = k[(i - 1) * 3], av = k[(i - 1) * 3 + 1], bt = k[i * 3], bv = k[i * 3 + 1];
            return av + (bv - av) * Ease((int)k[i * 3 + 2], (t - at) / (bt - at));
        }

        // ---- building the moves (def, osc, C) ---------------------------------------------------------------------------
        sealed class Kf { public double T, V; public int E; public Kf(double t, double v, int e) { T = t; V = v; E = e; } }
        // keys as (t, v, ease) triplets
        static List<Kf> K(params double[] a) { var l = new List<Kf>(a.Length / 3); for (int i = 0; i + 2 < a.Length; i += 3) l.Add(new Kf(a[i], a[i + 1], (int)a[i + 2])); return l; }
        /// <summary>An oscillation: peaks every per/2 ms from t0 to t1, amplitude amp under a sin envelope (decay: env^i when
        /// decay > 0).</summary>
        static List<Kf> Osc(double t0, double t1, double per, double amp, double ph = 1, double decay = 0)
        {
            var o = new List<Kf> { new Kf(t0, 0, IO) };
            for (int i = 0; ; i++)
            {
                double t = t0 + per * (i / 2.0 + 0.25);
                if (t > t1 - per * 0.2) break;
                double e = decay <= 0 ? Math.Pow(Math.Sin(Math.PI * (t - t0) / (t1 - t0)), 0.7) : Math.Pow(decay, i);
                o.Add(new Kf(t, ph * (i % 2 != 0 ? -1 : 1) * amp * e, IO));
            }
            o.Add(new Kf(t1, 0, IO));
            return o;
        }
        // C(...): the lists flattened and sorted by time (stably, as JavaScript's sort)
        static List<Kf> C(params List<Kf>[] a)
        {
            var all = new List<Kf>(); foreach (var l in a) all.AddRange(l);
            for (int i = 1; i < all.Count; i++) { var x = all[i]; int j = i - 1; while (j >= 0 && all[j].T > x.T) { all[j + 1] = all[j]; j--; } all[j + 1] = x; }
            return all;
        }
        static List<Kf> Map(List<Kf> l, Func<Kf, Kf> f) { var o = new List<Kf>(l.Count); foreach (var k in l) o.Add(f(k)); return o; }

        public static readonly Dictionary<string, MachineMove> Moves = new Dictionary<string, MachineMove>();
        public static readonly MachineMove Rest = new MachineMove { Name = "", Dur = 0, Ch = new int[0], K = new double[0][] };

        static void Def(string name, double dur, bool special, params (string ch, List<Kf> k)[] chans)
        {
            var m = new MachineMove { Name = name, Dur = dur, Special = special, Ch = new int[chans.Length], K = new double[chans.Length][] };
            for (int c = 0; c < chans.Length; c++)
            {
                var kf = chans[c].k;
                if (kf[0].T > 0) kf.Insert(0, new Kf(0, 0, IO));
                var a = new double[kf.Count * 3];
                for (int i = 0; i < kf.Count; i++) { a[i * 3] = kf[i].T; a[i * 3 + 1] = kf[i].V; a[i * 3 + 2] = kf[i].E; }
                m.Ch[c] = CI(chans[c].ch); m.K[c] = a;
            }
            Moves[name] = m;
        }

        static MachineMoves()
        {
            // LEFT: anticipation (lean right), then a step + lean to the left, left paw thrown out, body stretch, head tilt, look left, overshoot, settle
            Def("LEFT", 440, false,
                ("sq", K(60, .1, O, 150, -.07, B, 240, .05, IO, 330, -.015, IO, 440, 0, IO)),
                ("bx", K(60, 7, O, 150, -19, B, 300, -14, IO, 440, 0, IO)),
                ("lift", K(100, 0, IO, 170, 3, O, 260, 0, I)),
                ("tilt", K(60, 5, O, 150, -13, B, 300, -9, IO, 440, 0, IO)),
                ("lean", K(60, 1.5, IO, 150, -4, B, 300, -2.5, IO, 440, 0, IO)),
                ("htilt", K(70, 4, IO, 160, -10, B, 320, -6, IO, 440, 0, IO)),
                ("turn", K(150, -.2, B, 330, -.12, IO, 440, 0, IO)),
                ("gx", K(70, -.2, IO, 150, -.9, O, 340, -.8, IO, 440, 0, IO)),
                ("armL", K(60, -4, O, 150, 112, B, 310, 98, IO, 440, 0, IO)),
                ("hLx", K(60, 3, IO, 150, -17, B, 310, -10, IO, 440, 0, IO)), ("hLy", K(150, -6, IO, 310, -3, IO, 440, 0, IO)),
                ("armR", K(60, 30, O, 160, 52, B, 320, 36, IO, 440, 0, IO)), ("hRx", K(160, -7, IO, 440, 0, IO)),
                ("footL", K(100, 0, IO, 160, 7, B, 300, 3, IO, 440, 0, IO)),
                ("earL", K(150, 10, IO, 440, 0, IO)), ("earR", K(150, -9, IO, 440, 0, IO)),
                ("open", K(150, .55, IO, 300, .35, IO, 440, 0, IO)), ("smile", K(150, .5, IO, 440, 0, IO)), ("hap", K(150, .6, IO, 440, 0, IO)));
            // RIGHT: the mirror, with a different flourish: the right paw points up and flicks twice, a wink, the tongue out, the left paw on the hip, a little hop
            Def("RIGHT", 440, false,
                ("sq", K(60, .1, O, 150, -.07, B, 240, .05, IO, 330, -.015, IO, 440, 0, IO)),
                ("bx", K(60, -7, O, 150, 19, B, 300, 14, IO, 440, 0, IO)),
                ("lift", K(190, 0, IO, 250, 4, O, 330, 0, I)),
                ("tilt", K(60, -5, O, 150, 13, B, 300, 9, IO, 440, 0, IO)),
                ("lean", K(60, -1.5, IO, 150, 4, B, 300, 2.5, IO, 440, 0, IO)),
                ("htilt", K(70, -4, IO, 160, 10, B, 320, 6, IO, 440, 0, IO)),
                ("turn", K(150, .2, B, 330, .12, IO, 440, 0, IO)),
                ("gx", K(70, .2, IO, 150, .9, O, 340, .8, IO, 440, 0, IO)),
                ("armR", K(60, -4, O, 150, 132, B, 210, 144, IO, 270, 130, IO, 330, 144, IO, 440, 0, IO)),
                ("hRx", K(60, -3, IO, 150, 8, B, 440, 0, IO)), ("hRy", K(150, -16, B, 210, -24, IO, 270, -16, IO, 330, -24, IO, 390, -12, IO, 440, 0, IO)),
                ("armL", K(60, 20, O, 150, 62, B, 320, 50, IO, 440, 0, IO)), ("hLx", K(150, 10, IO, 320, 8, IO, 440, 0, IO)), ("hLy", K(150, 4, IO, 440, 0, IO)),
                ("winkL", K(140, 0, IO, 190, 1, IO, 340, 1, IO, 390, 0, IO)), ("tongue", K(170, 0, IO, 210, .8, IO, 330, .8, IO, 380, 0, IO)),
                ("wag", K(150, 10, IO, 240, -24, IO, 330, 22, IO, 440, 0, IO)),
                ("open", K(150, .4, IO, 300, .2, IO, 440, 0, IO)), ("smile", K(150, .6, IO, 440, 0, IO)), ("hap", K(150, .6, IO, 440, 0, IO)));
            // UP: crouch, launch (stretch), both paws in the air, hang, fall, land with a squash and a bounce
            Def("UP", 560, false,
                ("sq", K(110, .15, O, 190, -.15, B, 320, -.12, IO, 390, -.05, I, 430, .2, O, 490, -.04, IO, 560, 0, IO)),
                ("lift", K(110, -1, O, 260, 17, O, 300, 17, IO, 420, 0, I, 560, 0, IO)),
                ("sit", K(110, .3, O, 190, 0, IO, 410, 0, IO, 440, .3, O, 500, 0, IO)),
                ("bend", K(110, 5, O, 200, -3, B, 400, 0, IO, 440, 5, IO, 560, 0, IO)),
                ("armL", K(110, -8, O, 200, 146, B, 320, 138, IO, 410, 80, IO, 440, 40, IO, 560, 0, IO)),
                ("armR", K(110, -8, O, 200, 146, B, 320, 138, IO, 410, 80, IO, 440, 40, IO, 560, 0, IO)),
                ("hLx", K(110, 0, IO, 200, -16, B, 320, -12, IO, 410, 0, IO)), ("hRx", K(110, 0, IO, 200, 16, B, 320, 12, IO, 410, 0, IO)),
                ("hLy", K(110, 0, IO, 200, -22, B, 320, -18, IO, 410, 0, IO)), ("hRy", K(110, 0, IO, 200, -22, B, 320, -18, IO, 410, 0, IO)),
                ("earL", K(110, 0, IO, 200, -16, IO, 330, -10, IO, 440, 12, IO, 560, 0, IO)), ("earR", K(110, 0, IO, 200, -16, IO, 330, -10, IO, 440, 12, IO, 560, 0, IO)),
                ("gy", K(110, 0, IO, 200, -.45, IO, 360, -.3, IO, 440, 0, IO)),
                ("wide", K(190, 1, IO, 400, 1, IO, 440, 0, IO)), ("open", K(190, .8, IO, 330, .6, IO, 400, 0, IO)), ("smile", K(190, .5, IO, 470, .3, IO, 560, 0, IO)), ("hap", K(190, .7, IO, 470, .5, IO, 560, 0, IO)),
                ("wag", K(110, 0, IO, 200, -30, IO, 300, 30, IO, 400, -20, IO, 560, 0, IO)));
            // DOWN: crouch low, paws down and clap twice, then pop up with the paws up
            Def("DOWN", 480, false,
                ("sq", K(60, -.06, O, 130, .19, B, 200, .15, IO, 260, .2, O, 330, -.13, B, 390, .04, IO, 480, 0, IO)),
                ("sit", K(60, 0, IO, 130, .8, B, 290, .8, IO, 350, 0, O, 480, 0, IO)),
                ("bend", K(130, 9, B, 290, 9, IO, 350, -4, O, 480, 0, IO)),
                ("lift", K(60, 2, IO, 130, -1, IO, 300, 0, IO, 350, 6, O, 420, 0, I)),
                ("armL", K(60, 30, O, 130, 28, B, 290, 28, IO, 350, 150, B, 420, 120, IO, 480, 0, IO)),
                ("armR", K(60, 30, O, 130, 28, B, 290, 28, IO, 350, 150, B, 420, 120, IO, 480, 0, IO)),
                ("hLx", K(130, 6, IO, 170, 15, IO, 210, 6, IO, 250, 15, IO, 290, 8, IO, 350, 0, IO)), ("hRx", K(130, -6, IO, 170, -15, IO, 210, -6, IO, 250, -15, IO, 290, -8, IO, 350, 0, IO)),
                ("hLy", K(130, 10, IO, 290, 10, IO, 350, 0, IO)), ("hRy", K(130, 10, IO, 290, 10, IO, 350, 0, IO)),
                ("tilt", K(170, 3, IO, 230, -3, IO, 290, 0, IO)),
                ("gy", K(60, 0, IO, 130, .35, IO, 290, .3, IO, 350, -.2, IO, 480, 0, IO)),
                ("smile", K(100, .8, IO, 480, .3, IO)), ("hap", K(100, .8, IO, 480, .4, IO)), ("open", K(350, .6, IO, 420, .2, IO, 480, 0, IO)),
                ("earL", K(130, -10, IO, 290, -10, IO, 350, 12, IO, 480, 0, IO)), ("earR", K(130, -10, IO, 290, -10, IO, 350, 12, IO, 480, 0, IO)));
            // MISS: stumble and wobble, a dizzy eye roll, the "oops" face (wide eyes, small round mouth, blush), the paws flail up to the cheeks
            var missLy = new List<Kf>();
            foreach (var p in C(Map(Osc(180, 560, 240, .7, -1), k => new Kf(k.T + 60, k.V, k.E)))) if (p.T <= 620) missLy.Add(p);
            Def("MISS", 620, false,
                ("tilt", C(Osc(0, 620, 300, 10, -1, .7))), ("lean", C(Osc(0, 620, 300, 2.4, 1, .7))), ("htilt", C(Osc(0, 620, 260, 7, 1, .7))),
                ("bx", C(Osc(0, 620, 330, 9, -1, .7))),
                ("sq", K(60, .12, O, 150, -.05, IO, 260, .09, IO, 400, .03, IO, 620, 0, IO)),
                ("sit", K(60, 0, IO, 120, .5, O, 420, .3, IO, 620, 0, IO)),
                ("footL", C(Osc(40, 620, 320, 6, 1, .8))), ("footR", C(Osc(40, 620, 320, 6, -1, .8))),
                ("armL", K(70, 110, O, 170, 65, IO, 300, 100, IO, 420, 55, IO, 620, 0, IO)), ("armR", K(70, 110, O, 170, 95, IO, 300, 60, IO, 420, 95, IO, 620, 0, IO)),
                ("hLx", K(70, -6, IO, 300, 6, IO, 620, 0, IO)), ("hRx", K(70, 6, IO, 300, -6, IO, 620, 0, IO)), ("hLy", K(70, -6, IO, 420, -4, IO, 620, 0, IO)), ("hRy", K(70, -6, IO, 420, -4, IO, 620, 0, IO)),
                ("wide", K(40, 1, IO, 500, 1, IO, 620, 0, IO)), ("open", K(60, .75, IO, 500, .6, IO, 620, 0, IO)), ("frown", K(60, .7, IO, 500, .6, IO, 620, 0, IO)), ("blush", K(100, .7, IO, 500, .6, IO, 620, 0, IO)), ("teary", K(160, .7, IO, 500, .5, IO, 620, 0, IO)),
                ("lx", C(Osc(180, 560, 240, .7, 1))), ("ly", missLy),
                ("earL", K(60, -14, IO, 500, -12, IO, 620, 0, IO)), ("earR", K(60, -14, IO, 500, -12, IO, 620, 0, IO)), ("wag", C(Osc(80, 600, 200, 18, 1, .8))),
                ("smile", K(40, -.6, IO, 620, 0, IO)), ("hap", K(40, -.5, IO, 620, 0, IO)), ("gy", K(60, .3, IO, 500, .3, IO, 620, 0, IO)));
            // SPIN (special): crouch, hop and a full turn on the spot with the arms out, land with a squash, ta-da with the paws up
            Def("SPIN", 1100, true,
                ("spin", K(110, -24, O, 600, 380, IO, 680, 360, IO)),
                ("sq", K(110, .18, O, 220, -.13, B, 520, -.07, IO, 600, .2, O, 670, -.05, IO, 760, .04, IO, 900, 0, IO)),
                ("lift", K(110, -1, O, 250, 9, O, 510, 9, IO, 610, 0, I)),
                ("sit", K(110, .4, O, 230, 0, IO, 590, 0, IO, 620, .4, O, 700, 0, IO)),
                ("armL", K(110, 5, O, 230, 104, B, 540, 104, IO, 660, 144, B, 900, 138, IO, 1100, 0, IO)),
                ("armR", K(110, 5, O, 230, 104, B, 540, 104, IO, 660, 144, B, 900, 138, IO, 1100, 0, IO)),
                ("hLx", K(230, -8, IO, 540, -8, IO, 660, -14, B, 900, -12, IO, 1100, 0, IO)), ("hRx", K(230, 8, IO, 540, 8, IO, 660, 14, B, 900, 12, IO, 1100, 0, IO)),
                ("hLy", K(540, 0, IO, 660, -20, B, 900, -18, IO, 1100, 0, IO)), ("hRy", K(540, 0, IO, 660, -20, B, 900, -18, IO, 1100, 0, IO)),
                ("earL", C(Osc(230, 640, 200, 12, 1))), ("earR", C(Osc(230, 640, 200, 12, -1))), ("wag", C(Osc(200, 700, 160, 26, 1))),
                ("tilt", K(660, 0, IO, 760, -4, IO, 860, 4, IO, 960, -3, IO, 1100, 0, IO)),
                ("wide", K(230, .8, IO, 640, .8, IO, 700, 0, IO)), ("open", K(230, .8, IO, 560, .8, IO, 1100, .3, IO)), ("smile", K(230, .6, IO, 1100, .3, IO)), ("hap", K(230, .9, IO, 1100, .5, IO)),
                ("gy", K(110, 0, IO, 230, -.3, IO, 600, -.3, IO, 700, 0, IO)));
            // STAR JUMP (special): two star jumps, arms and legs flung out in the air ("split"), then a ta-da hop
            Def("STAR", 1280, true,
                ("sq", K(120, .22, O, 210, -.16, B, 330, -.1, IO, 430, -.04, IO, 500, .28, O, 560, -.02, IO, 610, .2, O, 690, -.15, B, 790, -.06, IO, 860, .26, O, 920, -.03, IO, 1280, 0, IO)),
                ("lift", K(120, -1, O, 300, 18, O, 340, 18, IO, 490, 0, I, 600, -1, IO, 690, 13, O, 740, 13, IO, 850, 0, I, 1010, 0, IO, 1060, 6, O, 1120, 0, I)),
                ("sit", K(120, .5, O, 200, .9, B, 400, .9, IO, 480, 0, I, 600, .4, O, 680, .9, B, 800, .9, IO, 850, 0, IO, 1280, 0, IO)),
                ("armL", K(120, -8, O, 210, 140, B, 430, 132, IO, 500, 60, IO, 600, -6, IO, 690, 140, B, 810, 132, IO, 880, 60, IO, 1000, 140, B, 1180, 138, IO, 1280, 0, IO)),
                ("armR", K(120, -8, O, 210, 140, B, 430, 132, IO, 500, 60, IO, 600, -6, IO, 690, 140, B, 810, 132, IO, 880, 60, IO, 1000, 140, B, 1180, 138, IO, 1280, 0, IO)),
                ("hLx", K(120, 0, IO, 210, -18, B, 430, -14, IO, 500, 0, IO, 690, -18, B, 810, -14, IO, 880, 0, IO, 1000, -16, B, 1180, -14, IO, 1280, 0, IO)),
                ("hRx", K(120, 0, IO, 210, 18, B, 430, 14, IO, 500, 0, IO, 690, 18, B, 810, 14, IO, 880, 0, IO, 1000, 16, B, 1180, 14, IO, 1280, 0, IO)),
                ("hLy", K(120, 0, IO, 210, -20, B, 430, -16, IO, 500, 0, IO, 690, -20, B, 810, -16, IO, 880, 0, IO, 1000, -22, B, 1180, -20, IO, 1280, 0, IO)),
                ("hRy", K(120, 0, IO, 210, -20, B, 430, -16, IO, 500, 0, IO, 690, -20, B, 810, -16, IO, 880, 0, IO, 1000, -22, B, 1180, -20, IO, 1280, 0, IO)),
                ("footL", K(200, 9, IO, 420, 5, IO, 480, 0, IO, 680, 9, IO, 800, 5, IO, 860, 0, IO)), ("footR", K(200, -9, IO, 420, -5, IO, 480, 0, IO, 680, -9, IO, 800, -5, IO, 860, 0, IO)),
                ("earL", K(210, -16, IO, 430, -10, IO, 500, 10, IO, 1280, 0, IO)), ("earR", K(210, -16, IO, 430, -10, IO, 500, 10, IO, 1280, 0, IO)),
                ("tilt", K(1010, 0, IO, 1070, -5, IO, 1130, 5, IO, 1190, -3, IO, 1280, 0, IO)),
                ("wide", K(210, .7, IO, 480, 0, IO, 690, .7, IO, 860, 0, IO)), ("open", K(210, .9, IO, 480, .4, IO, 690, .9, IO, 860, .5, IO, 1280, .2, IO)), ("smile", K(210, .6, IO, 1280, .3, IO)), ("hap", K(210, 1, IO, 1280, .6, IO)),
                ("gy", K(200, -.4, IO, 420, -.3, IO, 500, 0, IO, 690, -.4, IO, 850, 0, IO)), ("wag", C(Osc(200, 1100, 170, 22, 1))));
            // SHIMMY (special): a wiggle: the shoulders and hips swing, the paws pump, the tail and ears flap, in a low groove
            Def("SHIMMY", 1200, true,
                ("tilt", C(Osc(60, 1140, 300, 15, 1))), ("htilt", C(Osc(60, 1140, 300, 10, -1))), ("lean", C(Osc(60, 1140, 300, 4, -1))),
                ("turn", C(Osc(60, 1140, 300, .34, 1))), ("bx", C(Osc(60, 1140, 300, 9, -1))),
                ("sq", Map(C(Osc(60, 1140, 150, .055, 1)), p => new Kf(p.T, p.V + (p.V != 0 ? 0.03 : 0), p.E))),
                ("lift", Map(C(Osc(60, 1140, 150, 1.5, 1)), p => new Kf(p.T, Math.Abs(p.V) * 1.2, p.E))),
                ("sit", K(100, .4, O, 1060, .4, IO, 1180, 0, IO)),
                ("armL", Map(C(Osc(60, 1140, 300, 34, 1)), p => new Kf(p.T, p.V + (p.V != 0 ? 72 : 0), p.E))), ("armR", Map(C(Osc(60, 1140, 300, 34, -1)), p => new Kf(p.T, p.V + (p.V != 0 ? 72 : 0), p.E))),
                ("hLx", C(Osc(60, 1140, 300, 6, -1))), ("hRx", C(Osc(60, 1140, 300, 6, -1))),
                ("footL", C(Osc(60, 1140, 300, 5, 1))), ("footR", C(Osc(60, 1140, 300, 5, -1))),
                ("wag", C(Osc(60, 1140, 150, 30, 1))), ("earL", C(Osc(60, 1140, 150, 12, 1))), ("earR", C(Osc(60, 1140, 150, 12, -1))),
                ("smile", K(100, .8, IO, 1100, .8, IO, 1200, .3, IO)), ("hap", K(100, 1, IO, 1100, 1, IO, 1200, .5, IO)), ("open", K(100, .6, IO, 1100, .6, IO, 1200, 0, IO)), ("winkR", K(300, 0, IO, 340, 1, IO, 480, 1, IO, 520, 0, IO)));
            // FEVER celebration (special): three big hops with the paws waving up high, a victory spin, a final pose
            Def("FEVER", 2000, true,
                ("sq", K(80, .2, O, 160, -.12, B, 320, .14, O, 400, -.12, B, 560, .14, O, 640, -.12, B, 800, .2, O, 1000, -.1, B, 1300, -.06, IO, 1400, .2, O, 1480, -.04, IO, 1560, .06, IO, 1700, -.04, IO, 2000, 0, IO)),
                ("lift", K(80, -1, O, 220, 12, O, 320, 0, I, 400, 0, IO, 490, 12, O, 560, 0, I, 640, 0, IO, 730, 12, O, 800, 0, I, 900, 0, IO, 1000, 14, O, 1300, 14, IO, 1410, 0, I, 2000, 0, IO)),
                ("spin", K(860, -20, O, 1300, 380, IO, 1380, 360, IO)),
                ("armL", C(Map(Osc(60, 1360, 260, 18, 1), p => new Kf(p.T, p.V + (p.V != 0 ? 132 : 0), p.E)), K(1400, 142, B, 1700, 142, IO, 2000, 0, IO))),
                ("armR", C(Map(Osc(60, 1360, 260, 18, -1), p => new Kf(p.T, p.V + (p.V != 0 ? 132 : 0), p.E)), K(1400, 142, B, 1700, 142, IO, 2000, 0, IO))),
                ("hLx", K(80, -14, IO, 1700, -14, IO, 2000, 0, IO)), ("hRx", K(80, 14, IO, 1700, 14, IO, 2000, 0, IO)), ("hLy", K(80, -20, IO, 1700, -20, IO, 2000, 0, IO)), ("hRy", K(80, -20, IO, 1700, -20, IO, 2000, 0, IO)),
                ("earL", C(Osc(60, 1700, 200, 14, 1))), ("earR", C(Osc(60, 1700, 200, 14, -1))), ("wag", C(Osc(60, 1800, 150, 30, 1))),
                ("sit", K(80, .3, O, 160, 0, IO, 800, 0, IO, 1400, .5, O, 1500, 0, IO)),
                ("tilt", K(1500, 0, IO, 1580, -6, IO, 1680, 6, IO, 1780, -4, IO, 2000, 0, IO)),
                ("wide", K(100, .6, IO, 1800, .6, IO, 2000, 0, IO)), ("open", K(100, 1, IO, 1800, .8, IO, 2000, 0, IO)), ("smile", K(100, 1, IO, 2000, .3, IO)), ("hap", K(100, 1, IO, 1900, 1, IO, 2000, .5, IO)), ("blush", K(100, .6, IO, 1900, .6, IO, 2000, 0, IO)),
                ("gy", K(100, -.3, IO, 1800, -.3, IO, 2000, 0, IO)));
        }
        public static MachineMove Of(string name) => name != null && Moves.TryGetValue(name, out var m) ? m : null;
    }

    /// <summary>One dancer (demo.html class Dancer): its move, the last one blended out over 90 ms, the idle bounce, the
    /// pulse; Update fills the rig's channels for this frame.</summary>
    public sealed class MachineDancer
    {
        MachineMove _cur = MachineMoves.Rest, _prev; double _t0, _prevT0, _bt0;
        readonly double[] _a = new double[MachineMoves.NC], _b = new double[MachineMoves.NC], _f = new double[MachineMoves.NC];
        public double Pulse;
        public bool Fever;
        /// <summary>How much of the paws' offsets it takes (Bao in the sketch: 0.3), and of the page's sideways shift.</summary>
        public double Hs = 1, Xs = 1;
        /// <summary>The rig's channels this frame (the same dictionary every frame).</summary>
        public readonly Dictionary<string, double> Ext = new Dictionary<string, double>();
        /// <summary>Its shift on the stage (stage px, before its scale) and its gaze (the rig's pointer, -1..1).</summary>
        public double Bx, By, GazeX, GazeY = 0.4;
        public double[] Channels => _a;
        public string MoveName => _cur.Name;

        public MachineDancer() { foreach (var n in MachineMoves.RC) Ext[n] = 0; }

        public void Play(string name, double now)
        {
            var m = MachineMoves.Of(name); if (m == null) return;
            _prev = _cur; _prevT0 = _t0; _bt0 = now; _cur = m; _t0 = now;
        }
        /// <summary>Back to standing (the sketch's pose hooks: REST, nothing blended).</summary>
        public void Reset() { _cur = MachineMoves.Rest; _prev = null; Pulse = 0; }
        public bool Busy(double now) => _cur.Special && now - _t0 < _cur.Dur - 120;

        static void Sample(MachineMove m, double t, double[] o)
        {
            Array.Clear(o, 0, o.Length);
            for (int i = 0; i < m.Ch.Length; i++) o[m.Ch[i]] = MachineMoves.EvalK(m.K[i], t);
        }

        // idle: a bounce on the beat (squash on the beat, up between), alternate sway, paws swinging; more energy in FEVER
        static void Idle(double beats, double[] o, bool fv)
        {
            double ph = Mod1(beats), kick = Math.Cos(ph * 6.2832) * 0.5 + 0.5, sw = Math.Sin(beats * Math.PI), sw2 = Math.Sin(beats * Math.PI * 2), up = 1 - kick;
            o[MachineMoves.Sq] += (fv ? 0.07 : 0.045) * kick - 0.012; o[MachineMoves.Lift] += (fv ? 5 : 2.4) * up; o[MachineMoves.Tilt] += (fv ? 5 : 3) * sw; o[MachineMoves.HTilt] += -1.8 * sw; o[MachineMoves.Lean] += 0.7 * sw;
            o[MachineMoves.ArmL] += (fv ? 130 : 16) + (fv ? 16 : 9) * sw2; o[MachineMoves.ArmR] += (fv ? 130 : 16) - (fv ? 16 : 9) * sw2;
            if (fv) { o[MachineMoves.HLx] -= 12; o[MachineMoves.HRx] += 12; o[MachineMoves.HLy] -= 16; o[MachineMoves.HRy] -= 16; }
            o[MachineMoves.Wag] += 14 * Math.Sin(beats * 6.2832 * 0.5); o[MachineMoves.EarL] += 3 * up; o[MachineMoves.EarR] += 3 * up;
            o[MachineMoves.Smile] += fv ? 1 : 0.55; o[MachineMoves.Hap] += fv ? 1 : 0.6; o[MachineMoves.Open] += fv ? 0.5 * up : 0; o[MachineMoves.Bx] += sw * (fv ? 4 : 2.5);
            o[MachineMoves.FootL] += up > 0.7 ? 3 * Math.Max(0, sw) : 0; o[MachineMoves.FootR] += up > 0.7 ? 3 * Math.Max(0, -sw) : 0;
        }
        // (JavaScript's x % 1, which keeps the sign)
        static double Mod1(double x) => x % 1;

        public void Update(double now, double beats)
        {
            var A = _a; double t = now - _t0;
            Sample(_cur, t, A);
            if (_prev != null)
            {
                double w = Math.Min(1, (now - _bt0) / 90);
                if (w >= 1) _prev = null;
                else
                {
                    double e = MachineMoves.Ease(MachineMoves.IO, w);
                    Sample(_prev, now - _prevT0, _b);
                    for (int i = 0; i < A.Length; i++)
                    {
                        if (i == MachineMoves.Spin) { double d = ((A[i] - _b[i]) % 360 + 540) % 360 - 180; A[i] = _b[i] + d * e; }
                        else A[i] = _b[i] + (A[i] - _b[i]) * e;
                    }
                }
            }
            double u = _cur.Dur > 0 ? Math.Min(1, t / _cur.Dur) : 1, env = _cur.Dur > 0 ? Math.Sin(Math.PI * u) : 0;
            // the idle fades under a move (a quarter of it stays, so nothing freezes)
            Array.Clear(_f, 0, _f.Length); Idle(beats, _f, Fever);
            double iw = 1 - 0.75 * Math.Min(1, env * 1.6);
            for (int i = 0; i < A.Length; i++) A[i] += _f[i] * iw;
            if (Pulse > 0) { A[MachineMoves.Sq] += 0.1 * Pulse * Math.Sin(Pulse * 9); A[MachineMoves.Lift] += 3 * Pulse; Pulse = Math.Max(0, Pulse - 1.0 / 9); }
            var rc = MachineMoves.RC;
            for (int i = 0; i < MachineMoves.NR; i++) Ext[rc[i]] = A[i];
            if (Hs != 1) { Ext["hLx"] *= Hs; Ext["hLy"] *= Hs; Ext["hRx"] *= Hs; Ext["hRy"] *= Hs; }
            double sp = ((A[MachineMoves.Spin] % 360) + 360) % 360; if (sp > 359.9) sp = 0;
            Ext["spin"] = sp;
            Ext["armL"] = Math.Max(0, Math.Min(175, Ext["armL"])); Ext["armR"] = Math.Max(0, Math.Min(175, Ext["armR"]));
            GazeX = A[MachineMoves.Gx]; GazeY = 0.4 + A[MachineMoves.Gy];
            Bx = A[MachineMoves.Bx] * Xs; By = A[MachineMoves.By];
        }
    }
}
