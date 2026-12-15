// Air Hockey's table in Unity (2026-12-11, the owner's approved sketch prototypes/air-hockey/index.html ported: its
// camera, its table, its puck and mallet physics (HockeySim), the rival on its rig and its reactions, the six fans, the
// arena's lights (HockeyFx), the scoring and the sounds). You stand at your end of the Dance Club's LED glow air hockey
// table looking down it at the rival looming behind the far goal, a paw on its mallet; drag and your mallet follows
// your finger on your half; first to 7.
// How it's drawn (OPTIMIZATION.md): every picture is cut once from the sketch at 2x (Resources/Club/Hockey:
// tools/unity/club-hockey-test/cut-art.mjs) and only moved, scaled and faded by its transform: the rival's room, its
// table, the signs, the fans (each pose a picture of its own, flipped through as the sketch flips its sprite sheet), the
// mallets and the puck (each drawn at 13 depths: a frame takes the nearest and scales it). The arena's many lights are
// quads in four meshes (HockeyBatch, one draw each). What's drawn as SVG is drawn once and moved (the scoreboard again
// only when the score changes, the marquee's names, the big words). The rival is two mounts of its rig (HockeyRig:
// whole behind the table, its arms over it); the fans are stills: no rig runs for them.
// Stage px (the sketch's 1170 x 540) cover the screen (the A15's 852 x 393 dp is the stage's own shape).
// Pure C# (no UnityEngine): tools/unity/club-hockey-test draws it frame by frame.
using System;
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Games.Club.Hockey.HockeyArt;

namespace SquishSquad.Games.Club.Hockey
{
    public sealed class HockeyPlay
    {
        // ---- the host's ----
        public Action<Func<float[]>> Sound;
        public Action<string> Haptic;
        /// <summary>The match is over (the result card's turn): won, the score, the stars.</summary>
        public Action Over;
        /// <summary>Whether a picture (a Resources path) is loaded (the host loads them in the background; off Unity: always).</summary>
        public Func<string, bool> Ready = _ => true;
        /// <summary>The rival's arms drawn over the table (a second mount of its rig; off: one rig, its paws behind the table).</summary>
        public bool Arms = true;

        public readonly HockeySim Sim = new HockeySim();
        public readonly HockeyFx Fx = new HockeyFx();
        public readonly HockeyRig Rig = new HockeyRig();
        public readonly HockeyBatch Back1 = new HockeyBatch("back"), Back2 = new HockeyBatch("marquee"), Conf = new HockeyBatch("confetti"), Leds = new HockeyBatch("leds");
        public readonly HockeyBatch[] Batches;
        public bool Paused { get; private set; }
        /// <summary>The rival picked (its key) and our mallet's colour (COLS index).</summary>
        public string RivalKey => _want.K;
        public int Colour { get; private set; }

        readonly float _w, _h;
        readonly double _k, _ox, _oy;
        readonly List<ScreenPiece> _list = new List<ScreenPiece>(96);
        Rival _rv = RIV[0], _want = RIV[0];
        double _time, _last = -1, _lastSnd = -1e9, _nowMs;
        readonly Random _r = new Random();

        public HockeyPlay(float wDp, float hDp)
        {
            _w = wDp; _h = hDp;
            _k = Math.Max(wDp / StageW, hDp / StageH);
            _ox = (wDp - StageW * _k) / 2; _oy = (hDp - StageH * _k) / 2;
            Batches = new[] { Back1, Back2, Conf, Leds };
            foreach (var b in Batches) { b.K = _k; b.Ox = _ox; b.Oy = _oy; }
            Sim.Thud = v => Hit(v, false);
            Sim.Clack = v => Hit(v, true);
            Sim.Rip = (x, y) => Fx.Rip(x, y);
            Sim.Beep = f => Snd(f == 660 ? HockeySounds.Beep660 : HockeySounds.Beep990);
            Sim.Scored = OnScored;
            Sim.Finished = OnFinished;
            Build();
            Use(RIV[0]);
        }

        /// <summary>Stage px -> screen dp.</summary>
        public double K => _k;
        public double ScreenX(double x) => _ox + x * _k;
        public double ScreenY(double y) => _oy + y * _k;
        Affine Pos(double x, double y) => Affine.Translate(_ox + x * _k, _oy + y * _k);
        Affine At(double x, double y) => Affine.Translate(_ox + x * _k, _oy + y * _k) * Affine.ScaleBy(_k, _k);

        void Snd(Func<float[]> s) => Sound?.Invoke(s);
        // (clack / thud by loudness, 8 levels each: cached, so a hit makes no closure)
        static readonly Func<float[]>[] ClackF = new Func<float[]>[8], ThudF = new Func<float[]>[8];
        static Func<float[]> Lvl(Func<float[]>[] a, int i, bool clack) => a[i] ?? (a[i] = Make(i, clack));
        // (apart: a lambda in Lvl itself would make its closure on every call, made or not)
        static Func<float[]> Make(int i, bool clack) => clack ? (Func<float[]>)(() => HockeySounds.Clack(i * 150 + 75)) : () => HockeySounds.Thud(i * 120 + 60);
        void Hit(double v, bool clack)
        {
            if (_nowMs - _lastSnd < 35) return;
            _lastSnd = _nowMs;
            int i = Math.Max(0, Math.Min(7, (int)(v / (clack ? 150 : 120))));
            Snd(Lvl(clack ? ClackF : ThudF, i, clack));
            if (clack && v > 300) Haptic?.Invoke("light");
        }

        // ================================================================================================================
        // the pieces
        // ================================================================================================================
        ScreenPiece _bg, _table, _board, _opM, _meM, _puck, _rigA, _rigB, _count, _go, _goal;
        readonly ScreenPiece[] _sign = new ScreenPiece[2], _fan = new ScreenPiece[6], _yay = new ScreenPiece[2], _puff = new ScreenPiece[8], _digit = new ScreenPiece[3];
        readonly Dictionary<string, ScreenPiece> _mq = new Dictionary<string, ScreenPiece>();
        RigSlot _slotA, _slotB;
        // the far goal's rail (2026-12-15, the user: the LEDs over the rival's goal sat over a hole; "something above them that
        // shows it's the table carrying on"): the table's own far rail, a goal's width to its left, drawn again over the top of
        // the goal's mouth (table-*.png: the mouth 479.5-690 stage px across, the rail's lit top, edge and face 18-50 px under
        // the picture's top; the mouth's bottom 8 px stay open). Ours, at the near end, has no LEDs over it at all.
        ScreenPiece _bridge;
        const double MouthX0 = 479.5, MouthX1 = 690, BridgeY0 = 18, BridgeY1 = 50;
        string _bgName, _tableName; readonly string[] _signName = new string[2];
        static ScreenPiece Pc(string id, float margin = 0) => new ScreenPiece { Id = "hk " + id, Margin = margin };

        void Build()
        {
            _bg = Pc("bg"); _table = Pc("table"); _bridge = Pc("goal bridge"); _board = Pc("board", 6);
            _opM = Pc("op mallet"); _meM = Pc("my mallet"); _puck = Pc("puck");
            for (int i = 0; i < 2; i++) { _sign[i] = Pc("sign " + i); _yay[i] = Pc("yay " + i, 4); }
            for (int i = 0; i < 6; i++) _fan[i] = Pc("fan " + i);
            var pf = HockeyArt.Puff();
            for (int i = 0; i < 8; i++) { _puff[i] = Pc("puff " + i, 4); _puff[i].Svg = pf.svg; _puff[i].W = pf.w; _puff[i].H = pf.h; }
            var yay = Yay((float)_k); _yayO = (yay.ox, yay.oy);
            for (int i = 0; i < 2; i++) { _yay[i].Svg = yay.svg; _yay[i].W = yay.w; _yay[i].H = yay.h; }
            string[] digits = { "1", "2", "3" };
            for (int i = 0; i < 3; i++) { _digit[i] = Pc("count " + digits[i], 8); Set(_digit[i], Big(digits[i], (float)(150 * _k), "#ffd75e")); }
            _go = Pc("go", 8); Set(_go, Big("GO!", (float)(120 * _k), "#8cf0a8"));
            _goal = Pc("goal", 8); Set(_goal, Big("GOAL!", (float)(130 * _k), "#ffd75e"));
            for (int c = 0; c < 6; c++) for (int i = 0; i <= 7; i++) { _meName[c, i] = Dir + "me-" + c + "-" + i; _meBox[c, i] = Box("me-" + c + "-" + i); }
            for (int i = 0; i < 13; i++) { _puckName[i] = Dir + "puck-" + i; _puckBox[i] = Box("puck-" + i); }
        }
        (float x, float y) _yayO;
        static void Set(ScreenPiece p, (string svg, float w, float h) d) { p.Svg = d.svg; p.W = d.w; p.H = d.h; }
        readonly string[,] _meName = new string[6, 8];
        readonly string[] _puckName = new string[13], _omName = new string[13];
        readonly double[,][] _meBox = new double[6, 8][];
        readonly double[][] _puckBox = new double[13][], _omBox = new double[13][];

        // the room, the table, the signs, the rival's mallet and rig, its marquee: a rival's
        void Use(Rival rv)
        {
            _rv = rv;
            _bgName = Dir + "bg-" + rv.K; _tableName = Dir + "table-" + rv.K;
            for (int i = 0; i < 2; i++) _signName[i] = Dir + "sign-" + rv.K + "-" + i;
            for (int i = 6; i <= 12; i++) { _omName[i] = Dir + "om-" + rv.K + "-" + i; _omBox[i] = Box("om-" + rv.K + "-" + i); }
            PicAt(_bg, _bgName, "bg-" + rv.K); PicAt(_table, _tableName, "table-" + rv.K);
            {
                var tb = Box("table-" + rv.K);
                PicAt(_bridge, _tableName, "table-" + rv.K);
                _bridge.Transform = Pos(tb[0] + (MouthX1 - MouthX0), tb[1]);
                var a = Pos(tb[0] + MouthX0, tb[1] + BridgeY0); var z = Pos(tb[0] + MouthX1, tb[1] + BridgeY1);
                _bridge.Clip = new[] { (float)a.E, (float)a.F, (float)(z.E - a.E), (float)(z.F - a.F), 0f };
            }
            for (int i = 0; i < 2; i++) PicAt(_sign[i], _signName[i], "sign-" + rv.K + "-" + i);
            Fx.Setup(rv);
            _slotA = new RigSlot { Key = rv.K, Later = true };
            _slotB = new RigSlot { Key = rv.K, Later = true };
            _rigA = new ScreenPiece { Id = "hk rival", Slot = true, Rig = _slotA, W = (float)(340 * 1.1 * _k) };
            _rigB = new ScreenPiece { Id = "hk rival arms", Slot = true, Rig = _slotB, W = (float)(340 * 1.1 * _k) };
            Mit.Bx = SX0; Mit.Sy = 166; Mit.K = .86; Mit.Side = 'R'; Mit.Strike = 0; Mit.HLx = Mit.HLy = Mit.HRx = Mit.HRy = 0; Rig.Gx = 0; Rig.Gy = .8;
            _mqLast = null;
        }
        void PicAt(ScreenPiece p, string path, string box)
        {
            var b = Box(box);
            p.Picture = path; p.W = (float)(b[2] * _k); p.H = (float)(b[3] * _k); p.Transform = Pos(b[0], b[1]);
        }
        /// <summary>The pictures a rival's room needs (the host loads them ahead).</summary>
        public static IEnumerable<string> RoomPictures(string k)
        {
            yield return Dir + "bg-" + k; yield return Dir + "table-" + k; yield return Dir + "sign-" + k + "-0"; yield return Dir + "sign-" + k + "-1";
            for (int i = 6; i <= 12; i++) yield return Dir + "om-" + k + "-" + i;
        }
        /// <summary>Every other picture the game shows (the puck, our mallets, the fans, the atlas).</summary>
        public static IEnumerable<string> CommonPictures()
        {
            for (int i = 0; i < 13; i++) yield return Dir + "puck-" + i;
            for (int c = 0; c < 6; c++) for (int i = 0; i <= 7; i++) yield return Dir + "me-" + c + "-" + i;
            for (int f = 0; f < CREW.Length; f++) for (int c = 0; c < Cells; c++) yield return CrowdCell(f, c);
        }
        // (each rival's list made once, and once its room is in it stays in: no garbage a frame)
        static readonly Dictionary<string, string[]> RoomLists = new Dictionary<string, string[]>();
        readonly HashSet<string> _roomIn = new HashSet<string>();
        bool RoomReady(Rival rv)
        {
            if (_roomIn.Contains(rv.K)) return true;
            if (!RoomLists.TryGetValue(rv.K, out var l)) RoomLists[rv.K] = l = new List<string>(RoomPictures(rv.K)).ToArray();
            foreach (var p in l) if (!Ready(p)) return false;
            _roomIn.Add(rv.K);
            return true;
        }

        // ---- the first card's picks ----
        /// <summary>The rival to play (its room comes up once its pictures are loaded).</summary>
        public void PickRival(string k) { _want = RivalOf(k); }
        public void PickColour(int i) { Colour = Math.Max(0, Math.Min(COLS.Length - 1, i)); }

        // ---- the match's flow ----
        /// <summary>PLAY / PLAY AGAIN: the match against the picked rival.</summary>
        public void Start()
        {
            if (_rv != _want) Use(_want);
            Sim.Start(HockeySim.DiffOf(_rv.K));
            _cs = Mood.Ready; _csT = 0; _exT = 0; _confN = 0; Paused = false;
            Mit.Bx = SX0; Mit.Sy = 166; Mit.K = .86;
        }
        public void Pause() { if (Sim.Now == HockeySim.St.Count || Sim.Now == HockeySim.St.Play || Sim.Now == HockeySim.St.Goal) Paused = true; }
        public void Resume() => Paused = false;
        /// <summary>Back to the first card (MENU).</summary>
        public void ToMenu() { Paused = false; Sim.ToMenu(); _confN = 0; }
        public bool Playing => Sim.Now == HockeySim.St.Count || Sim.Now == HockeySim.St.Play || Sim.Now == HockeySim.St.Goal;

        void OnScored(int who)
        {
            Fx.Goal(who, who == 0 ? (OurCol[Colour] ?? (OurCol[Colour] = Hex(COLS[Colour]))) : _rv.Lamp);
            Snd(HockeySounds.HornF); Snd(HockeySounds.CheerF);
            Haptic?.Invoke(who == 0 ? "success" : "warning");
            Rig.Restrip();
        }
        static readonly byte[][] OurCol = new byte[6][];
        void OnFinished() { Snd(Sim.Won ? HockeySounds.WinF : HockeySounds.LoseF); Over?.Invoke(); }

        /// <summary>The finger on the screen (dp), down or moving: our mallet's target (ptr), while a match runs.</summary>
        public void Finger(float x, float y)
        {
            if (Paused || !Playing) return;
            Sim.Finger((x - _ox) / _k, (y - _oy) / _k);
        }

        // ================================================================================================================
        // the rival (rigFrame)
        // ================================================================================================================
        public sealed class MitState { public double Bx = SX0, Sy = 166, K = .86, Strike, HLx, HLy, HRx, HRy; public char Side = 'R'; }
        public readonly MitState Mit = new MitState();
        const double MS = 340;
        double _tx, _ty;
        static double Cl(double v, double a, double b) => Math.Max(a, Math.Min(b, v));

        void RigFrame(double dt)
        {
            double E(double k) => 1 - Math.Exp(-dt * k);
            var s0 = Sim; var op = s0.Op; var m = Mit; var e = Rig.Ext;
            int mood = s0.CheerT[1] > 0 ? 1 : s0.CheerT[0] > 0 ? -1 : 0;
            double T = _time;
            double d = op.X + CB, s = F / d, kx = SX0 + (op.Y - HockeySim.CY) * s, ky = Y0 + F * (CH - KZ1) / d, f = Cl((HockeySim.R - 90 - op.X) / 330, 0, 1.1);
            m.Strike += (Cl(-op.Vx / 650, 0, 1) - m.Strike) * E(10);
            bool count = s0.Now == HockeySim.St.Count;
            double bxT = SX0 + (kx - SX0) * .82, syT = 160 + 24 * f + (mood < 0 ? 8 : 0) + (mood > 0 ? 20 : 0) + (count ? 8 : 0), kT = .7 + .08 * f + .04 * m.Strike + (mood > 0 ? .03 : 0);
            m.Bx += (bxT - m.Bx) * E(11); m.Sy += (syT - m.Sy) * E(9); m.K += (kT - m.K) * E(9);
            double Sc = MS / 100 * m.K * _rv.S, tx = m.Bx - _rv.Ax * Sc, ty = m.Sy + _rv.Dy - _rv.Ay * Sc;
            _tx = tx; _ty = ty;
            // the holding paw: the arm on the mallet's side of her body (a little hysteresis)
            if (kx - m.Bx > 16) m.Side = 'R'; else if (kx - m.Bx < -16) m.Side = 'L';
            bool R = m.Side == 'R';
            var W = Rig.W; int wi = R ? 2 : 0;
            if (Rig.HasW && !double.IsNaN(W[wi]) && mood <= 0)
            {
                double ex = (kx - tx) / Sc - W[wi], ey = (ky - 3 - ty) / Sc - W[wi + 1], g = E(22);
                if (R) { m.HRx = Cl(m.HRx + ex * g * 1.4, -26, 26); m.HRy = Cl(m.HRy + ey * g * 1.4, -22, 26); }
                else { m.HLx = Cl(m.HLx + ex * g * 1.4, -26, 26); m.HLy = Cl(m.HLy + ey * g * 1.4, -22, 26); }
            }
            double o8 = 1 - E(8);
            if (R) { m.HLx *= o8; m.HLy *= o8; } else { m.HRx *= o8; m.HRy *= o8; }
            // (the owner, 2026-12-10: when she scores she lets go of the mallet, it stays on the table, and cheers with both paws)
            if (mood > 0) { if (R) { m.HRx *= o8; m.HRy *= o8; } else { m.HLx *= o8; m.HLy *= o8; } }
            double dir = Cl((kx - SX0) / 340, -1, 1);
            Array.Clear(e, 0, e.Length);
            e[HockeyRig.HLx] = m.HLx; e[HockeyRig.HLy] = m.HLy; e[HockeyRig.HRx] = m.HRx; e[HockeyRig.HRy] = m.HRy;
            e[HockeyRig.Tilt] = dir * 5; e[HockeyRig.Lean] = dir * 1.6; e[HockeyRig.HTilt] = dir * 3; e[HockeyRig.Sq] = .02; e[HockeyRig.Smile] = .35;
            e[R ? HockeyRig.ArmR : HockeyRig.ArmL] = 18 + 14 * f;
            e[HockeyRig.Sq] += -.06 * m.Strike; e[HockeyRig.Bend] += -5 * (f * .6 + m.Strike); e[HockeyRig.Pitch] += 3 * m.Strike;
            if (count)
            {
                double b = Math.Pow(Math.Max(0, Math.Sin(s0.Cd * Math.PI)), 2);
                e[HockeyRig.Sq] = .16 + .05 * b; e[HockeyRig.Bend] = 6; e[HockeyRig.Smile] = .6; e[R ? HockeyRig.ArmL : HockeyRig.ArmR] = 26; e[HockeyRig.EarL] = e[HockeyRig.EarR] = -6;
            }
            if (mood > 0)
            {
                double hp = Math.Abs(Math.Sin(T * 9));
                e[HockeyRig.Hap] = 1; e[HockeyRig.Smile] = 1; e[HockeyRig.Lift] = hp * 5; e[HockeyRig.Sq] = .04 - .1 * hp + .1 * (1 - hp) * (1 - hp);
                e[HockeyRig.ArmL] = 150 + Math.Sin(T * 18) * 12; e[HockeyRig.ArmR] = 150 + Math.Sin(T * 18 + 1.6) * 12;
                e[HockeyRig.HLx] = -12; e[HockeyRig.HRx] = 12; e[HockeyRig.HLy] = e[HockeyRig.HRy] = -22; e[HockeyRig.EarL] = e[HockeyRig.EarR] = 10;
                e[HockeyRig.Wag] = Math.Sin(T * 16) * 26; e[HockeyRig.Open] = .5; e[HockeyRig.Tilt] = Math.Sin(T * 9) * 5;
            }
            else if (mood < 0)
            {
                e[HockeyRig.Frown] = 1; e[HockeyRig.Smile] = 0; e[HockeyRig.Teary] = .8; e[HockeyRig.Sq] = .08; e[HockeyRig.Bend] = 0; e[HockeyRig.Pitch] = 0;
                e[HockeyRig.EarL] = e[HockeyRig.EarR] = -14; e[HockeyRig.HTilt] = -4; e[HockeyRig.Lift] = -1;
            }
            double hy = Rig.HasW && !double.IsNaN(W[5]) ? ty + W[5] * Sc : m.Sy - 70;
            var p = s0.Puck;
            double psx = s0.PuckShow ? PXs(p.X, p.Y - HockeySim.CY) : kx, psy = s0.PuckShow ? PYs(p.X, 9) : ky;
            // (the owner, 2026-12-10: the head's tracking was bad): eased slowly toward the puck, in a small range, so the head turns calmly
            Rig.Gx += ((mood < 0 ? 0 : Cl((psx - m.Bx) / 700, -.2, .2)) - Rig.Gx) * E(2.5);
            Rig.Gy += ((mood < 0 ? 1 : Cl(.8 + (psy - hy) / 900, .68, .95)) - Rig.Gy) * E(2.5);
            if (mood != _moodWas) { _moodWas = mood; Rig.Restrip(); }
        }
        int _moodWas;
        /// <summary>The rival's rig ids now (the host's after-step call: HockeyRig.Frame).</summary>
        public int RigA => _slotA?.Mounted ?? -1;
        public int RigB => Arms && _slotB != null ? _slotB.Mounted : -1;

        // ================================================================================================================
        // the crowd (crowdFrame): Mittens's six fans as stills, flipped through; their moods from the match
        // ================================================================================================================
        Mood _cs = Mood.Ready; double _csT, _exT, _cClock;
        sealed class Bit { public double X, Y, Vx, Vy, R, Vr; public byte[] C; }
        readonly Bit[] _conf = MakeConf(); int _confN;
        static Bit[] MakeConf() { var a = new Bit[40]; for (int i = 0; i < 40; i++) a[i] = new Bit(); return a; }
        static readonly byte[][] ConfC = { Hex("#6f8cff"), Hex("#ffd75e"), Hex("#ffffff"), Hex("#ff8fb8"), Hex("#8ee3b8") };
        static readonly int[] Sq = HockeyArtData.Atlas.TryGetValue("sq", out var sq) ? sq : new[] { 0, 0, 1, 1 };

        void Crowd(double dt)
        {
            var st = Sim.Now;
            if (!Paused) _cClock += dt;
            var want = _cs;
            if (st == HockeySim.St.Count) want = Mood.Ready;
            else if (st == HockeySim.St.Goal) want = Sim.LastScorer == 1 ? Mood.Yay : Mood.Sad;
            else if (st == HockeySim.St.Play && !Paused) { if (Sim.Rushing()) _exT = .55; _exT = Math.Max(0, _exT - dt); want = _exT > 0 ? Mood.Excited : Mood.Cheer; }
            if (want != _cs)
            {
                _cs = want; _csT = 0;
                if (_cs == Mood.Excited) Snd(HockeySounds.ExcitedF); else if (_cs == Mood.Yay) Snd(HockeySounds.YayF); else if (_cs == Mood.Sad) Snd(HockeySounds.SadF);
                if (_cs == Mood.Yay)
                {
                    _confN = 40;
                    for (int i = 0; i < 40; i++)
                    {
                        var m = CREW[i % 6]; var c = _conf[i];
                        c.X = m.X + (_r.NextDouble() - .5) * 80; c.Y = 50 + _r.NextDouble() * 30; c.Vx = (_r.NextDouble() - .5) * 160; c.Vy = -60 - _r.NextDouble() * 140;
                        c.R = _r.NextDouble() * 6; c.Vr = (_r.NextDouble() - .5) * 14; c.C = ConfC[i % 5];
                    }
                }
            }
            else if (!Paused) _csT += dt;
            if (_confN > 0 && !Paused)
            {
                int n = 0;
                for (int i = 0; i < _confN; i++)
                {
                    var c = _conf[i];
                    c.Vy += 260 * dt; c.X += c.Vx * dt; c.Y += c.Vy * dt; c.R += c.Vr * dt;
                    if (c.Y < 250) { _conf[i] = _conf[n]; _conf[n++] = c; }
                }
                _confN = n;
            }
        }

        void CrowdPieces()
        {
            int n = PoseN[(int)_cs];
            for (int i = 0; i < CREW.Length; i++)
            {
                var m = CREW[i]; double ph = m.Ph, D = m.S * 130, dy = 0, dx = 0; int fi = 0;
                if (n > 1) fi = (int)Math.Floor(_cClock * PoseFps[(int)_cs] + ph * 7) % n;
                switch (_cs)
                {
                    case Mood.Cheer: dy = -Math.Abs(Math.Sin(_cClock * 3.1 + ph * 6)) * 5 * m.S; break;
                    case Mood.Excited: dy = -Math.Abs(Math.Sin(_cClock * 9 + ph * 6)) * 4 * m.S; dx = Math.Sin(_cClock * 42 + ph * 9) * 1.4; break;
                    case Mood.Yay: dy = -Math.Abs(Math.Sin(_cClock * 6.5 + ph * 5)) * 30 * m.S; break;
                    case Mood.Sad: dy = 3 * m.S + Math.Sin(_cClock * 1.4 + ph * 6) * 1.5; break;
                }
                double Dz = _cs == Mood.Excited ? D * 1.07 : D, G = HockeyArtData.CrowdG.TryGetValue(m.K, out var g) ? g : 95;
                double x0 = m.X - Dz / 2 + dx, y0 = m.Fy - Dz * (G + 20) / 130 + dy;
                var cell = CrowdCell(i, PoseOff[(int)_cs] + fi);
                if (!Ready(cell)) continue;
                var p = _fan[i];
                p.Picture = cell; p.W = p.H = (float)(D * _k);
                p.Transform = Pos(x0, y0) * Affine.ScaleBy(Dz / D, Dz / D);
                _list.Add(p);
            }
            if (_cs == Mood.Yay && _csT < 1.8)
            {
                Bubble(_yay[0], CREW[3].X + 10, 52, _csT);
                if (_csT > .25) Bubble(_yay[1], CREW[4].X + 20, 50, _csT - .25);
            }
        }
        void Bubble(ScreenPiece p, double x, double y, double t)
        {
            double sc = Math.Min(1, t * 6) * (1 + Math.Sin(t * 14) * .03);
            p.Transform = Pos(x, y) * Affine.ScaleBy(sc, sc) * Affine.Rotate(Math.Sin(t * 9) * .05 * 180 / Math.PI) * Affine.Translate(-_yayO.x, -_yayO.y);
            _list.Add(p);
        }

        // ================================================================================================================
        // a frame
        // ================================================================================================================
        int _boardFor = -1;
        public List<ScreenPiece> Frame(double nowMs)
        {
            _nowMs = nowMs;
            double dt = TestDt > 0 ? TestDt : _last < 0 ? 0 : Math.Min(.033, Math.Max(0, (nowMs - _last) / 1000));
            _last = nowMs;
            // a rival picked on the first card: its room once its pictures are in
            if (_want != _rv && Sim.Now == HockeySim.St.Menu && RoomReady(_want)) Use(_want);
            _list.Clear();
            foreach (var b in Batches) b.Clear();
            // (the room still loading, PLAY pressed at once: the match waits for it)
            if (!RoomReady(_rv)) { foreach (var b in Batches) b.At = 0; return _list; }
            _time += dt;
            if (!Paused) { Sim.Update(dt); RigFrame(dt); Fx.Step(dt, Sim.Sc[0], Sim.Sc[1]); }
            bool menu = Sim.Now == HockeySim.St.Menu;
            if (!menu) Crowd(dt);

            // the backdrop and the scoreboard (#cb)
            _list.Add(_bg);
            int bk = Sim.Sc[0] * 16 + Sim.Sc[1];
            if (_boardFor != bk) { _boardFor = bk; Set(_board, Board(Sim.Sc[0], Sim.Sc[1], (float)_k)); }
            _board.Transform = Pos(85, 24); _list.Add(_board);   // (centred on the back orb's line, stage y 48: the user, 2026-12-15)
            // the arena's back layer and the fans (#cw: not on the first card)
            if (!menu)
            {
                Back1.At = _list.Count; Fx.Back1(Back1);
                for (int i = 0; i < 2; i++) { _sign[i].Opacity = (float)Fx.SignA(i); _list.Add(_sign[i]); }
                var (which, a) = Fx.Marquee();
                var mq = MarqueePiece(which);
                if (mq != null) { mq.Opacity = (float)a; mq.Transform = Pos(760, 29); _list.Add(mq); }
                Back2.At = _list.Count; Fx.Back2(Back2);
                CrowdPieces();
                Conf.At = _list.Count;
                for (int i = 0; i < _confN; i++) { var c = _conf[i]; Conf.Turned(Sq, c.X, c.Y, c.R, -3, -2, 6, 4, c.C, 1); }
            }
            else { Back1.At = Back2.At = Conf.At = _list.Count; }
            // the rival, whole (behind the table)
            double rs = MS / 100 * Mit.K * _rv.S;
            _rigA.Transform = Pos(_tx, _ty) * Affine.ScaleBy(rs * _k, rs * _k);
            if (_tx != 0 || _ty != 0) _list.Add(_rigA);
            // the table, its lights (#c)
            _list.Add(_table);
            _list.Add(_bridge);
            Leds.At = _list.Count;
            if (_rv.K == "tutti") Fx.RainbowRails(Leds, _time);
            if (!menu) Fx.Leds(Leds);
            // the rival's mallet, the puffs, the puck and ours (the nearer one last)
            Mallet(_opM, Sim.Op, true, 6, 12);
            foreach (var f in Sim.Puffs) if (f.T < .5) PuffAt(f);
            var me = Sim.Me;
            if (Sim.Puck.X > me.X) { PuckAt(); Mallet(_meM, me, false, 0, 7); } else { Mallet(_meM, me, false, 0, 7); PuckAt(); }
            // the big words
            if (Sim.Now == HockeySim.St.Count && !Paused)
            {
                int n = (int)Math.Ceiling(Sim.Cd); double fr = 1 - (Sim.Cd % 1);
                if (n >= 1 && n <= 3) Word(_digit[n - 1], 1 + .25 * (1 - fr), Math.Min(1, fr * 3 + .3));
            }
            if (Sim.GoT > 0) Word(_go, 1, Math.Min(1, Sim.GoT * 2.5));
            if (Sim.Now == HockeySim.St.Goal && !Paused) Word(_goal, 1, Math.Min(1, Sim.Gt * 2));
            // the rival's arms, over the table
            if (Arms && (_tx != 0 || _ty != 0)) { _rigB.Transform = _rigA.Transform; _list.Add(_rigB); }
            return _list;
        }

        // the marquee's words: the rival's name (Tutti's in a hue a step), GOAL! / OH NO! in the flash's colour; each drawn once
        ScreenPiece MarqueePiece(int which)
        {
            byte[] col = which == 0 || which == 1 ? (Fx.FlashColour ?? _rv.Lamp) : null;
            if (_mqLast != null && _mqWhich == which && ReferenceEquals(_mqCol, col) && ReferenceEquals(_mqRv, _rv)) return _mqLast;
            string key, text;
            if (col != null) { text = which == 0 ? "GOAL!" : "OH NO!"; key = "hk mq goal " + text + " " + col[0] + "," + col[1] + "," + col[2]; }
            else
            {
                int hue = which >= 100 ? (which - 100) % 12 : -1;
                if (hue >= 0) { key = HueKey[hue] ?? (HueKey[hue] = "hk mq tutti " + hue); col = HueCol[hue] ?? (HueCol[hue] = Hsl(hue * 30, .66)); }
                else { key = _rv.K == _mqNameFor ? _mqNameKey : (_mqNameKey = "hk mq " + (_mqNameFor = _rv.K)); col = _rv.Neon; }
                text = null;
            }
            if (!_mq.TryGetValue(key, out var p))
            {
                p = new ScreenPiece { Id = key, Margin = (float)(12 * _k) };
                Set(p, HockeyArt.Marquee(text ?? _rv.N.ToUpperInvariant(), col, (float)_k));
                _mq[key] = p;
            }
            _mqWhich = which; _mqCol = which == 0 || which == 1 ? (Fx.FlashColour ?? _rv.Lamp) : null; _mqRv = _rv; _mqLast = p;
            return p;
        }
        int _mqWhich = -9; byte[] _mqCol; Rival _mqRv;
        string _mqNameFor, _mqNameKey;
        static readonly string[] HueKey = new string[12]; static readonly byte[][] HueCol = new byte[12][];
        ScreenPiece _mqLast;

        void Word(ScreenPiece p, double sc, double a)
        {
            p.Transform = Pos(SX0, 310) * Affine.ScaleBy(sc, sc) * Affine.Translate(-p.W / 2, -p.H / 2);
            p.Opacity = (float)a; _list.Add(p);
        }

        // a mallet (or the puck) at its depth: the nearest of its 13 pictures, scaled about where it stands
        void Mallet(ScreenPiece p, HockeySim.Body m, bool rival, int lo, int hi)
        {
            double a = m.X, ac = m.Y - HockeySim.CY;
            int i = Bucket(a, lo, hi);
            if (rival ? !Place(p, _omName[i], _omBox[i], i, a, ac) : !Place(p, _meName[Colour, i], _meBox[Colour, i], i, a, ac)) return;
            p.Opacity = 1; _list.Add(p);
        }
        void PuckAt()
        {
            if (!Sim.PuckShow) return;
            var pk = Sim.Puck; double a = pk.X;
            int i = Bucket(a, 0, 12);
            if (!Place(_puck, _puckName[i], _puckBox[i], i, a, pk.Y - HockeySim.CY)) return;
            _puck.Opacity = (float)Sim.PuckFade; _list.Add(_puck);
        }
        bool Place(ScreenPiece p, string name, double[] b, int bucket, double a, double ac)
        {
            if (!Ready(name)) return false;   // (not loaded yet: not shown, never loaded in the frame)
            double sc = HockeyArtData.Buckets[bucket] / (a + CB);
            p.Picture = name; p.W = (float)(b[2] * _k); p.H = (float)(b[3] * _k);
            p.Transform = Pos(PXs(a, ac) + b[0] * sc, PYs(a, 0) + b[1] * sc) * Affine.ScaleBy(sc, sc);
            return true;
        }
        int _puffI;
        void PuffAt(HockeySim.Puff f)
        {
            double d = f.X + CB, s = F / d, k = f.T / .5, x = SX0 + (f.Y - HockeySim.CY) * s, y = PYs(f.X, 4);
            double rx = HockeySim.PR * s * (1 + k * 2.2), ry = rx * CH / d;
            var p = _puff[_puffI++ % 8];
            p.Transform = At(x, y) * Affine.ScaleBy(rx / 46, ry / 46) * Affine.Translate(-50, -50);
            p.Opacity = (float)((1 - k) * .8); _list.Add(p);
        }

        // ---- for the tests ----
        public double Time => _time;
        /// <summary>Each frame exactly this long (s; 0: the clock's): the harness's frames, as the sketch's played by hand.</summary>
        public double TestDt;
        public Mood CrowdMood => _cs;
    }
}
