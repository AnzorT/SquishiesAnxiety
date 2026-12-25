// Bubble Scrub's game in Unity (2026-12-08, the owner's approved sketch prototypes/bubble-scrub ported: its rules, its
// look and its sounds; game.js is the reference, its names kept here). The point is each squishy's clean meter (the
// house's 'c'): how dirty each one is comes from its meter (a little mud at 80 %, more of it and stinky hair near 0).
// How it's washed (2026-12-24, the user: pick the squishy in the tub, choose scrub or shampoo, watch it done, and use only
// the shower yourself; before, each spot was rubbed off with its own tool): BathWash.cs. SCRUB and SHAMPOO, each done
// once in either order, fill the meter to 90 %; the rinse with the shower, the player's own, tops it up to full.
// The tub holds as many as it's built for (2026-12-13, the user: the basic tub 1, each
// dearer tub one more, to 6: Tub), each in its own seat till it's clean (2026-12-24, the user: "i dont want them to swap
// places, i want it to be possible to bath multiple characters at once": each carries its own wash, Cr.Wash), any more
// wait on the mat; each one clean shakes, shines, jumps out
// onto the towel, waves and goes. On a bath of three or more the water cools (BathCold.cs): cold,
// nothing washes till the hot tap warms it. No clock, nothing to fail. What to do is always on screen (the line under the
// tub, the arrows over the ones to tap, the two buttons).
// How it's drawn (OPTIMIZATION.md): everything but the HUD's few changing words is a picture cut once
// (Resources/Bath: tools/unity/bath-test/cut-art.mjs, wash-art.mjs) and moved by its transform each frame: the room, the tub, the
// suds, the dirt, the drops, the rings on the water, the tools in your hand, the hose (a rope of short pieces); the
// squishies are their own rigs (RigSlot, mounted on the rig's thread a few frames apart: RigSlot.Later), playing the
// rig's own bath moves, their faces read after each step (ReadPoints: the rig's W points) so the dirt and the suds ride
// the face as it moves. Nothing is made per frame but what the sketch makes per event (a bubble, a drop: pooled pieces).
// Stage px (the sketch's 1170 x 540) map to the screen covering it; the HUD is anchored to the screen's edges.
// Differences from the sketch: no multiply blend (the dirt is drawn over the fur, a little fainter), no paw cut-outs
// over the suds, the waterline doesn't ripple.
// Pure C# (no UnityEngine): tools/unity/bath-test draws it frame by frame.
using System;
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Games.Bath
{
    public sealed partial class BathPlay
    {
        // ---- the host's ----
        public Action<Func<float[]>> Sound;
        public Action<string> Haptic;
        /// <summary>Everyone's bathed: the result's ready to show (Before, Meter).</summary>
        public Action Finished;
        /// <summary>A squishy's clean meter set (0..1): bathed (1), a bath left midway (what was scrubbed), or back from
        /// play muddy (the sketch's muddyUp). The house's 'c' need.</summary>
        public Action<string, double> SetMeter;
        /// <summary>The record to keep changed (who was bathed when).</summary>
        public Action Keep;
        public Func<string, string> NameOf = k => string.IsNullOrEmpty(k) ? k : char.ToUpperInvariant(k[0]) + k.Substring(1);
        /// <summary>The time now (ms since 1970: who was bathed longest ago).</summary>
        public Func<double> Clock = () => (DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalMilliseconds;
        /// <summary>The bathroom's renovation tier (1-5): its room's picture.</summary>
        public int Tier = 2;
        /// <summary>The tub (2026-12-13): the best Primary Tub owned, 1..6 by price (HouseBath.TubOf): how many sit in it,
        /// its look (tub-back-N / tub-front-N: tools/unity/bath-test/tubs.mjs, after the catalog's tubs), its size.</summary>
        public int Tub = 3;
        /// <summary>How many a bath takes: the tub's number (1..6).</summary>
        public int Cap => TubN;
        public bool ShowHud = true;

        /// <summary>Each squishy's clean meter, 0..1 (set by the host before Home).</summary>
        public readonly Dictionary<string, double> Meter = new Dictionary<string, double>();
        /// <summary>When each was last bathed (ms), and the tips once seen (none now): the record's.</summary>
        public readonly Dictionary<string, double> Washed = new Dictionary<string, double>();
        public readonly HashSet<string> Seen = new HashSet<string>();
        /// <summary>The bath's squad and their meters when it began (the result's "before").</summary>
        public readonly List<string> Squad = new List<string>();
        public readonly Dictionary<string, double> Before = new Dictionary<string, double>();
        /// <summary>Who's picked for the next bath (the dirty ones first), and what the card says (who came back muddy).</summary>
        public readonly List<string> Picks = new List<string>();
        public string News = "";
        public string Mode { get; private set; } = "home";
        public int Cleaned => _cleaned;

        public const int MaxBath = 6;   // (the biggest tub's; a bath takes Cap)
        public const double Dirty = 0.6;
        const int Always = 3;

        readonly float _w, _h;
        readonly double _k, _ox, _oy, _kh;
        readonly Random _r = new Random();
        readonly List<ScreenPiece> _list = new List<ScreenPiece>(256);

        public BathPlay(float wDp, float hDp)
        {
            _w = wDp; _h = hDp;
            _k = Math.Max(wDp / BathArt.StageW, hDp / BathArt.StageH);
            _ox = (wDp - BathArt.StageW * _k) / 2; _oy = (hDp - BathArt.StageH * _k) / 2;
            _kh = Math.Min(wDp / BathArt.StageW, hDp / BathArt.StageH);
            Build();
        }

        // ---- where things are (game.js) ------------------------------------------------------------------------------------
        const double TubS = 220, TubK = TubS / 300, TubY = 384, WL = 343;
        static readonly double[] TubX = { 460, 600, 750 };
        static readonly double[] TapP = { 328, 312 }, HookP = { 804, 142 }, OutletP = { 868, 314 };   // (the shower's head on the wall; its hose's outlet)
        // the six tubs (tubs.mjs): the rim's half width (the sketch's 293) and its shape (the superellipse's power: 2 an
        // oval, more a squarer rim); the water 22 in from the rim
        static readonly double[] TubHw = { 262, 280, 293, 318, 345, 380 }, TubPw = { 2, 5, 2, 6, 8, 2 };
        // where the ones soaking sit in each tub (x; the middle seat is TubX[1]), the nearer first: everyone the same size
        // as the one being washed (the user, 2026-12-13: "the characters must be the same size"), shoulder to shoulder
        static readonly double[][] Seats =
        {
            new double[0],
            new double[] { 470 },
            new double[] { 460, 750 },
            new double[] { 480, 720, 360 },
            new double[] { 485, 715, 370, 830 },
            new double[] { 496, 704, 392, 808, 288 },
        };
        int TubN => Math.Max(1, Math.Min(6, Tub));
        double Hw => TubHw[TubN - 1];
        double Wr => Hw - 22;
        // the taps stand on the rim's left end: moved with it (the sketch's at 293)
        double TapDx => 293 - Hw;
        double TapX => TapP[0] + TapDx;
        // the thermometer (left of the taps): moved left with a wider tub's taps
        double ThX => 268 + Math.Min(0, TapDx);
        static double SeatUp(string k) => k == "bao" ? 18 : 0;
        static bool Ticklish(string k) => k == "duchess";
        static (double x, double y, double s) Mat(int i) => (258 - i * 58, 500 - (i % 2) * 6, 100);
        static readonly (double x, double y, double s) TowelP = (968, 510, 116), OffP = (1300, 506, 116);
        static (double x, double y, double s) SeatOf(string k) => (TubX[1], TubY - SeatUp(k) * TubK, TubS);
        // the i-th seat: the middle, then the ones either side
        (double x, double y, double s) SeatAt(string k, int i) => i <= 0 ? SeatOf(k) : (Seats[TubN - 1][Math.Min(i - 1, TubN - 2)], TubY - SeatUp(k) * TubK, TubS);
        static readonly double[][] MudPlaces = { new[] { -18.0, -3 }, new[] { 18.0, -3 }, new[] { 0.0, -15 }, new[] { -10.0, 9 }, new[] { 11.0, 9 }, new[] { -13.0, -21 }, new[] { 13.0, -21 } };

        // stage px -> screen dp (the camera: the room moved aside under the cards)
        double _cam, _camTo;
        // (and moved in on the tub once washing starts: _z times: BathWash.cs)
        Affine At(double x, double y)
        {
            double sx = _ox + (x + _cam) * _k, sy = _oy + y * _k;
            if (_z == 1) return Affine.Translate(sx, sy);
            double fx = _ox + (ZoomX + _cam) * _k, fy = _oy + ZoomY * _k;
            return Affine.Translate(fx + (sx - fx) * _z, fy + (sy - fy) * _z) * Affine.ScaleBy(_z, _z);
        }
        Affine Hud(double x, double y, bool midX = false)
        {
            double dx = midX ? _w / 2 + (x - BathArt.StageW / 2) * _kh : x < BathArt.StageW / 2 ? x * _kh : _w - (BathArt.StageW - x) * _kh;
            double dy = y < BathArt.StageH / 2 ? y * _kh : _h - (BathArt.StageH - y) * _kh;
            return Affine.Translate(dx, dy);
        }
        static Affine S(double k) => Affine.ScaleBy(k, k);

        // ---- pictures that only move (Resources/Bath) -----------------------------------------------------------------------
        sealed class Pc { public ScreenPiece P; public double X0, Y0; public string Name; }
        Pc NewPc(string id) => new Pc { P = new ScreenPiece { Id = "bs " + id, Margin = 0 } };
        // its picture (and size: a pooled piece changes picture with its size)
        // (the pictures' names made once: a frame builds no strings)
        static readonly string[] FoamW = { "foam-w0", "foam-w1", "foam-w2", "foam-w3" }, FoamP = { "foam-p0", "foam-p1", "foam-p2", "foam-p3" },
            MudSmallN = { "mudsmall-0", "mudsmall-1" }, HeadN = { "head-0", "head-1" },
            MudN = { "mud-0", "mud-1", "mud-2", "mud-3" }, SprayN = { "spray-0", "spray-1", "spray-2" };
        void Use(Pc p, string name)
        {
            if (p.Name == name) return;
            p.Name = name; var b = BathArt.Box(name);
            p.P.Picture = "Bath/" + name; p.P.W = (float)(b[2] * _k); p.P.H = (float)(b[3] * _k); p.X0 = b[0]; p.Y0 = b[1];
        }
        // placed with its own 0, 0 at stage (x, y), turned, scaled
        void Place(Pc p, double x, double y, double deg = 0, double sx = 1, double sy = 1, double op = 1)
        {
            var m = At(x, y);
            if (deg != 0) m = m * Affine.Rotate(deg);
            if (sx != 1 || sy != 1) m = m * Affine.ScaleBy(sx, sy);
            p.P.Transform = m * Affine.Translate(p.X0 * _k, p.Y0 * _k);
            p.P.Opacity = (float)Clamp(op, 0, 1);
            _list.Add(p.P);
        }

        Pc _room, _roomR, _hose, _head, _tubBack, _tubFront, _taps, _mat, _towel, _spray, _shHand;
        readonly Pc[] _drip = new Pc[3], _hoseO = new Pc[18], _hoseI = new Pc[18];
        readonly double[] _hoseP = new double[38];
        int _tierFor = -1, _tubFor = -1;

        void Build()
        {
            _room = NewPc("room"); _roomR = NewPc("room r"); _hose = NewPc("hose"); _head = NewPc("head"); _tubBack = NewPc("tub back"); _tubFront = NewPc("tub front");
            _taps = NewPc("taps"); _mat = NewPc("mat"); _towel = NewPc("towel");
            _spray = NewPc("spray"); _shHand = NewPc("shower hand"); BuildWash(); BuildCold();
            Use(_hose, "shower"); Use(_head, "shower-head"); Use(_taps, "taps"); Use(_mat, "mat"); Use(_towel, "towel");
            Use(_shHand, "shower-hand");
            for (int i = 0; i < _drip.Length; i++) { _drip[i] = NewPc("drip " + i); Use(_drip[i], "dripdot"); }
            for (int i = 0; i < _hoseO.Length; i++) { _hoseO[i] = NewPc("hose edge " + i); Use(_hoseO[i], "hose-o"); _hoseI[i] = NewPc("hose " + i); Use(_hoseI[i], "hose-i"); }
            for (int i = 0; i < _spotPc.Length; i++) _spotPc[i] = NewPc("spot " + i);
            for (int i = 0; i < MaxBath; i++) { _stinkPc[i] = NewPc("stink " + i); Use(_stinkPc[i], "stink"); _gloss[i] = NewPc("gloss " + i); Use(_gloss[i], "gloss"); }
            for (int i = 0; i < _foamPool.Length; i++) _foamPool[i] = NewPc("foam " + i);
            for (int i = 0; i < _gelPool.Length; i++) { _gelPool[i] = NewPc("gel " + i); Use(_gelPool[i], "gel"); }
            for (int i = 0; i < _partPool.Length; i++) _partPool[i] = new Part { G = NewPc("part " + i), G2 = NewPc("part2 " + i) };
            for (int i = 0; i < _rips.Length; i++) { _rips[i] = new Rip { Far = NewPc("ring far " + i), Near = NewPc("ring near " + i) }; Use(_rips[i].Far, "ring-far"); Use(_rips[i].Near, "ring-near"); }
            // the HUD
            _back = new ScreenPiece { Id = "bs back", Svg = Sleep.SleepArt.BackOrb, W = 62, H = 66, Margin = 2 };
            _nameP = Hp("name"); _trackP = Hp("track"); _fillP = Hp("fill"); _markP = Hp("mark"); _pctP = Hp("pct"); _countP = Hp("count");
            _thTube = Hp("thermo tube"); _thWord = Hp("thermo word"); _tapGlow = Hp("tap glow"); _guideP = Hp("guide"); _bigP = Hp("big");
            for (int i = 0; i < 3; i++) _thFill[i] = Hp("thermo fill " + i);
            SetSvg(_trackP, BathArt.CleanTrack()); SetSvg(_fillP, BathArt.CleanFill()); SetSvg(_markP, BathArt.CleanMark());
            SetSvg(_thTube, BathArt.ThermoTube()); SetSvg(_tapGlow, BathArt.TapGlow());
            string[] tc = { "#ff8a3d", "#f0a020", "#5aa9ff" };
            for (int i = 0; i < 3; i++) SetSvg(_thFill[i], BathArt.ThermoFill(tc[i]));
        }
        ScreenPiece Hp(string id) => new ScreenPiece { Id = "bs hud " + id, Margin = 4 };
        static void SetSvg(ScreenPiece p, (string svg, float w, float h) d) { p.Svg = d.svg; p.W = d.w; p.H = d.h; }

        // ---- the squishies ---------------------------------------------------------------------------------------------------
        static readonly string[] Ch = { "frown", "smile", "close", "hap", "wide", "open", "armL", "armR", "footL", "footR", "sq", "htilt", "lean" };
        const int CFrown = 0, CSmile = 1, CClose = 2, CHap = 3, CWide = 4, COpen = 5, CArmL = 6, CArmR = 7, CFootL = 8, CFootR = 9, CSq = 10, CTilt = 11, CLean = 12;
        sealed class Hop
        {
            public double Fx, Fy, Fs, Tx, Ty, Ts, T, Cd, Air, Ld, H;
            public Action Done, Land; public int Layer = -1; public bool Water, FromWater, Up, Landed;
        }
        sealed class Spot
        {
            public string Kind; public double Dx, Dy, R, Hp = 100, X, Y, FX, FY, Fs0; public bool Rel, Stink, Placed; public int Seed;
        }
        sealed class Cr
        {
            public string Key; public RigSlot Rig; public ScreenPiece P; public int Idx;
            public double X, Y, S = 100, Sx = 1, Sy = 1, Dx, Dy;
            public bool Shown, Wet, InTub;
            public Hop H;
            public List<Spot> Spots = new List<Spot>(); public bool Placed;
            // its wash (BathWash.cs): its seat (-1: not in the tub), what's been done, what's being done (-1: nothing) and for how
            // long; the hands on it (stage px, turned, how big), its arms' and face's targets; ready for the shower; clean (Fin)
            public int Seat = -1, Wash = -1, FoamN, Z; public readonly bool[] Did = new bool[2]; public bool Rinse, Fin, Spray;
            public double Wt, Wp, Emit, Beat, BubAt, Hx, Hy, Hr, Hs = 1, Gx, Gy, Gr, ArmL, ArmR, Rock, Bounce, Wobble, Frz, Rinse0 = 1, ShakeUntil, GleamAt, LastFling;
            public readonly double[] Look = new double[6];
            public double Dirt, D = 40, Ww;
            public string Mv; public double MvEnd, NextMv; public bool Keep;
            public readonly double[] F = new double[13], B = new double[13];
            public readonly Dictionary<string, double> Sent = new Dictionary<string, double>();
            public readonly double[] Pts = new double[BathRigPoints.Count * 2], Rest = new double[4];
            public bool HasPts, HasRest, NoShadow;
            public double Fox, Foy, Fax = 24, Fay;   // its face (rig units): the eyes' middle and the line between them
            public bool HasFace;
            public int MudN; public readonly int[] MudSeed = new int[3]; public readonly Pc[] Mud = new Pc[3];
            public ScreenPiece Waist, WaistSoap; public double WaistFor = -1; public float[] WaistClip;
            public double Ox => X - S / 2 + Dx; public double Oy => Y - 0.93 * S + Dy;
        }
        readonly Dictionary<string, Cr> _cr = new Dictionary<string, Cr>();
        readonly List<Cr> _all = new List<Cr>();
        Cr Creature(string key)
        {
            if (_cr.TryGetValue(key, out var c)) return c;
            c = new Cr { Key = key, Idx = _all.Count, Rig = new RigSlot { Key = key, Later = true } };
            c.P = new ScreenPiece { Id = "bs cr " + key, Slot = true, Rig = c.Rig, W = (float)(TubS * _k), H = (float)(TubS * _k) };
            foreach (var ch in Ch) c.Sent[ch] = 0;
            c.Rig.SetExt(c.Sent);
            for (int i = 0; i < 3; i++) { c.Mud[i] = NewPc("mud " + key + " " + i); Use(c.Mud[i], "mudsmall-" + i % 2); }
            _cr[key] = c; _all.Add(c);
            return c;
        }
        double MeterOfKey(string k) => Meter.TryGetValue(k, out var m) ? m : 0.5;

        // its face's channels (each call in place of the last: game.js ext)
        static void Face(Cr c, double frown = 0, double smile = 0, double close = 0, double hap = 0, double wide = 0, double open = 0)
        {
            c.F[CFrown] = frown; c.F[CSmile] = smile; c.F[CClose] = close; c.F[CHap] = hap; c.F[CWide] = wide; c.F[COpen] = open;
        }
        // its face and body's channels to the rig when they've changed (rounded: not a trip a frame for nothing)
        void Pose(Cr c)
        {
            bool ch = false;
            for (int i = 0; i < Ch.Length; i++)
            {
                double v = Math.Round((c.F[i] + c.B[i]) * 100) / 100;
                if (Math.Abs(v - c.Sent[Ch[i]]) > 0.0049) { c.Sent[Ch[i]] = v; ch = true; }
            }
            if (ch) c.Rig.SetExt(c.Sent);
        }
        static readonly Dictionary<string, double> Dur = new Dictionary<string, double>
        {
            ["bath_belly"] = 4.6, ["bath_shampoo"] = 5.5, ["bath_face"] = 4.36, ["bath_back"] = 4.2, ["bath_splash"] = 4.18, ["bath_duck"] = 5.04,
            ["bath_bubbles"] = 5.11, ["bath_shake"] = 3.9, ["bath_ears"] = 5.6, ["bath_soak"] = 6.45, ["bath_mask"] = 8.51, ["idle_waveR"] = 3.66,
        };
        void PlayMv(Cr c, string m, bool keep = false)
        {
            c.Rig.Play(m);
            c.Mv = m == "idle" ? null : m; c.MvEnd = _now + (Dur.TryGetValue(m, out var d) ? d : 1e9); c.Keep = keep;
        }
        void Rest(Cr c) { c.Shown = false; c.MudN = 0; c.H = null; Array.Clear(c.B, 0, c.B.Length); c.Sx = c.Sy = 1; c.Wet = false; ResetWash(c); PlayMv(c, "idle"); Pose(c); }
        static void Put(Cr c, (double x, double y, double s) p, bool tub) { c.X = p.x; c.Y = p.y; c.S = p.s; c.Sx = c.Sy = 1; c.InTub = tub; }

        // its own points (rig units), from the last read
        bool Pt(Cr c, int i, out double x, out double y)
        {
            x = c.Pts[2 * i]; y = c.Pts[2 * i + 1];
            return c.HasPts && Fin(x) && Fin(y);
        }
        static bool Fin(double v) => !double.IsNaN(v) && !double.IsInfinity(v);
        // a rig point to the stage
        double SxOf(Cr c, double bx) => c.Ox + bx * c.S / 100;
        double SyOf(Cr c, double by) => c.Oy + by * c.S / 100;

        /// <summary>The rig's points read for the squishies that need them now (the host calls it after the rig's step:
        /// NativeRig.AfterStep; read(id, into) and rest(id, into) are BathRigPoints's).</summary>
        public void ReadPoints(Func<int, double[], bool> read, Func<int, double[], bool> rest, Func<int, bool> noShadow = null)
        {
            _readN++;
            foreach (var c in _all)
            {
                if (!c.Shown || c.Rig.Mounted < 0) continue;
                if (!c.NoShadow && noShadow != null) c.NoShadow = noShadow(c.Rig.Mounted);
                if (!c.HasRest) c.HasRest = rest(c.Rig.Mounted, c.Rest);
                // the ones being washed every frame; the ones waiting in the tub every other; the ones on the mat now and then
                // (their mud rides their nose)
                bool live = c == _demoC || c == _pick || Begun(c) || c.Fin;
                if (live || !c.HasPts || (c.Seat >= 0 && (_readN + c.Idx) % 2 == 0) || (c.MudN > 0 && (_readN + c.Idx) % 6 == 0))
                    if (read(c.Rig.Mounted, c.Pts)) c.HasPts = true;
            }
        }
        int _readN;

        // ---- the game's state (game.js) --------------------------------------------------------------------------------------
        double _now, _t, _last = -1;   // seconds: always running / the bath's own
        int _run, _cleaned, _frame;
        string _tool;   // "rinse": the shower in your hand
        // the one the buttons are for; the one the HUD shows (the last one picked); the room's at rest; the one on the towel
        Cr _pick, _cur, _demoC, _towelC;
        readonly Cr[] _seat = new Cr[MaxBath];
        readonly List<Cr> _queue = new List<Cr>(), _done = new List<Cr>();
        double _temp = 80, _tempK, _endAt, _coldSay, _quietAt, _splashRip, _idleRip, _nextLeave, _lastRip = -9, _lastSpray = -9;
        string _lastIdle = "";
        bool _capPending;
        int _seed = 1;
        double Rnd() => _r.NextDouble();

        // ---- what happens later (game.js setTimeout: in this bath only) --------------------------------------------------
        sealed class LaterA { public double At; public int Run; public Action A; }
        readonly List<LaterA> _later = new List<LaterA>();
        void After(double s, Action a) => _later.Add(new LaterA { At = _now + s, Run = _run, A = a });
        void StepLater()
        {
            for (int i = 0; i < _later.Count; i++)
            {
                var l = _later[i];
                if (_now < l.At) continue;
                _later.RemoveAt(i); i--;
                if (l.Run == _run) l.A();
            }
        }

        // ---- how dirty: from the meter (game.js dirtOf, newSpots) -------------------------------------------------------------
        double DirtOf(string k) => Clamp(1 - MeterOfKey(k), 0.05, 1);
        List<Spot> NewSpots(Cr c)
        {
            double dirt = c.Dirt = DirtOf(c.Key);
            c.Did[Scrub] = c.Did[Shampoo] = false;
            // its hair (stinky when it's very dirty) for the shampoo, and mud for the sponge: more the dirtier it is
            var o = new List<Spot> { new Spot { Kind = "head", Stink = dirt >= 0.62, R = TubK * (dirt >= 0.62 ? 19 : 13), Seed = 1 + (int)(Rnd() * 9999) } };
            int muds = (int)Clamp(Math.Round(dirt * 6) - 1, 2, 5);
            for (int i = 0; i < muds; i++) o.Add(new Spot { Kind = "mud", R = TubK * (14 + dirt * 6 + Rnd() * 3), Seed = 1 + (int)(Rnd() * 9999) });
            c.Placed = false;
            return o;
        }
        // where each spot sits (once its rig's points are known): mud round the nose (not over the eyes; a face low on its
        // body keeps off its chin and its paws), the messy head up from the nose by its own height
        void PlaceSpots(Cr c)
        {
            c.Placed = true;
            bool low = Pt(c, BathRigPoints.Nose, out _, out var ny0) && ny0 > 62;
            var free = new List<int>();
            for (int i = 0; i < MudPlaces.Length; i++) if (!low || MudPlaces[i][1] <= 0) free.Add(i);
            double nx = 50, ny = 52; Pt(c, BathRigPoints.Nose, out nx, out ny); if (!Fin(nx)) { nx = 50; ny = 52; }
            if (!c.HasPts) { nx = 50; ny = 52; }
            double[][] eyes = new double[2][];
            for (int e = 0; e < 2; e++) eyes[e] = Pt(c, e == 0 ? BathRigPoints.EyeL : BathRigPoints.EyeR, out var ex, out var ey) ? new[] { ex - nx, ey - ny } : new[] { e == 0 ? -12.0 : 12, -7 };
            if (c.HasRest) c.D = Clamp(ny - c.Rest[1], 24, 56);
            foreach (var s in c.Spots)
            {
                if (s.Kind == "head") { s.Dx = 0; s.Dy = -0.68; s.Rel = true; continue; }
                if (free.Count == 0) { s.Dx = (Rnd() - 0.5) * 20; s.Dy = (Rnd() - 0.5) * 16; continue; }
                int j = free[(int)(Rnd() * free.Count)]; free.Remove(j);
                double dx = MudPlaces[j][0], dy = MudPlaces[j][1];
                if (low) { dx *= 0.62; if (Math.Abs(MudPlaces[j][0]) > 15) dy -= 7; }
                foreach (var e in eyes) { double vx = dx - e[0], vy = dy - e[1], d = Math.Sqrt(vx * vx + vy * vy); if (d < 12) { double q = 12 / Math.Max(d, 0.5); dx = e[0] + vx * q; dy = e[1] + vy * q; } }
                s.Dx = dx; s.Dy = dy;
            }
        }

        // ---- a bath ------------------------------------------------------------------------------------------------------------
        /// <summary>A bath: the picked ones, dirtiest first; as many as the tub holds into it, the rest on the mat.</summary>
        public void Begin(IList<string> keys)
        {
            _run++;
            Squad.Clear(); Squad.AddRange(keys);
            _tempK = keys.Count >= 3 ? 0.45 + 0.06 * (keys.Count - 3) : 0;   // (cold after about 40 s with three, 28 with six; since 2026-12-24 faster: "reduces a little bit faster")
            Mode = "play"; _seed = 7 + (int)(Clock() % 100000);
            _t = 0; _temp = 82; _cleaned = 0; _endAt = 0; _coldSay = 0; _tool = null; ClearWash();
            foreach (var c in _all) Rest(c);
            _demoC = null; _done.Clear(); Array.Clear(_seat, 0, _seat.Length); _towelC = null; _nextLeave = 0;
            ClearFx(); Before.Clear(); _later.Clear();
            _queue.Clear();
            var order = new List<string>(keys); order.Sort((a, b) => MeterOfKey(a).CompareTo(MeterOfKey(b)));
            for (int j = 0; j < order.Count; j++)
            {
                var c = Creature(order[j]); Before[c.Key] = MeterOfKey(c.Key);
                c.Shown = true; c.Spots = NewSpots(c); Put(c, Mat(j), false); Face(c, frown: 0.25, smile: -0.2); DressMud(c);
                _queue.Add(c);
            }
            _camTo = 0;
            Big("BATH TIME!", 1.2, "#ffffff"); FillSeats();
        }

        // every empty seat taken by the next one waiting (the middle first): it stays there till it's clean
        void FillSeats()
        {
            int r = _run, n = 0;
            for (int i = 0; i < TubN; i++)
            {
                if (_seat[i] != null || _queue.Count == 0) continue;
                var c = _queue[0]; _queue.RemoveAt(0); _seat[i] = c; c.Seat = i; c.Z = -i; PlayMv(c, "idle"); c.NextMv = _now + 4 + Rnd() * 4;
                int seat = i; bool first = n == 0;
                Action hop = () => DoHop(c, SeatAt(c.Key, seat), 0.64, () => { if (r == _run) Face(c, frown: 0.3, smile: -0.25); }, 0, water: true, h: first ? 190 : 170, crouch: 0.2, land: () =>
                {
                    if (r != _run) return;
                    c.MudN = 0; BuildSpots(c); Snd(BathSounds.PlopF); Splash(c.X, 334, first ? 18 : 10); Ripple(c.X, 0.9, true); Face(c, wide: 0.6, open: 0.35);
                    if (first) { Snd(BathSounds.SplashF); Crown(c); }
                });
                if (first) hop(); else After(0.55 + n * 0.34, hop);
                n++;
            }
            Restack();
        }

        void Restack()
        {
            int r = _run;
            for (int j = 0; j < _queue.Count; j++)
            {
                var c = _queue[j]; int jj = j;
                After(0.14 + j * 0.09, () => { if (c.H == null && _queue.Contains(c)) DoHop(c, Mat(_queue.IndexOf(c)), 0.34, null, -1); });
            }
        }

        void DressMud(Cr c)
        {
            int n = 0;
            foreach (var s in c.Spots) if (s.Hp > 0 && n < 3) c.MudSeed[n++] = s.Seed;
            c.MudN = n;
        }

        void BuildSpots(Cr c)
        {
            foreach (var s in c.Spots) s.Placed = false;
            c.Placed = false;
        }
        void ClearFace(Cr c)
        {
            for (int i = _foam.Count - 1; i >= 0; i--) if (_foam[i].C == c) { _foamFree.Push(_foam[i].G); _foam.RemoveAt(i); }
            for (int i = _gel.Count - 1; i >= 0; i--) if (_gel[i].C == c) _gel.RemoveAt(i);
        }
        void ClearWash() { _pick = _cur = null; _touched = false; _down = false; _pressBtn = -1; _near = false; }
        static void ResetWash(Cr c)
        {
            c.Seat = c.Wash = -1; c.FoamN = c.Z = 0; c.Did[0] = c.Did[1] = c.Rinse = c.Fin = c.Spray = false;
            c.ArmL = c.ArmR = c.Rock = c.Bounce = c.Wobble = c.Frz = c.ShakeUntil = c.GleamAt = 0; c.Hs = 1;
        }

        void End()
        {
            if (_endAt > 0) return;
            _endAt = _t + 0.9;
            Big("ALL CLEAN!", 1.4, "#9fe0f8"); Snd(BathSounds.CleanF);
        }

        /// <summary>One's clean meter now (from where it started to 90 % as it's scrubbed and shampooed, the rinse the rest;
        /// one cleaner than that to begin with stays there: it never goes down).</summary>
        double MeterOf(Cr c)
        {
            if (c == null) return 0;
            if (c.Fin) return 1;
            double from = Math.Max(1 - c.Dirt, MeterOfKey(c.Key)), top = Math.Max(0.9, from);   // (even the cleanest gets a little dirt)
            if (c.Rinse) return Lerp(top, 1, Clamp(1 - FoamLeft(c) / c.Rinse0, 0, 1));
            double prog = 0;
            for (int i = 0; i < 2; i++) prog += c.Did[i] ? 0.5 : c.Wash == i ? 0.5 * Clamp(c.Wt / WashLen[i], 0, 1) : 0;
            return Lerp(from, top, prog);
        }

        // ---- your finger (stage px) ------------------------------------------------------------------------------------------
        bool _down, _touched; double _px, _py; int _squeezeN, _pressBtn = -1;
        string _press;

        /// <summary>A touch on the game (screen dp): "back" on the back orb (the host leaves on its release).</summary>
        public string Down(float x, float y)
        {
            _press = null;
            if (Mode != "play") return null;
            if (ShowHud && OnBack(x, y)) { _press = "back"; return "back"; }
            int b = ShowHud ? OnButton(x, y) : -1;
            if (b >= 0) { _press = "wash"; _pressBtn = b; return "wash"; }
            double kx = _px, ky = _py; ToStage(x, y); double sx = _px, sy = _py;
            // the hot tap (or its thermometer) warms the water
            if (_tempK > 0 && (Hyp(sx - TapX, sy - TapP[1]) < 46 || (Cold && Hyp(sx - TapX - 30, sy - TapP[1] - 42) < 44) || (Math.Abs(sx - ThX) < 24 && sy > 172 && sy < 340)))
            { _px = kx; _py = ky; _temp = Math.Min(100, Math.Max(_temp, 35) + 38); Snd(BathSounds.WarmF); Pop("warmer!", TapX, 262, 22, "#ffb08a"); Steam(TapX, 296); return "tap"; }
            if (TapSquishy(sx, sy)) { _px = kx; _py = ky; return "pick"; }
            // the shower, wherever your finger is
            if (_tool == "rinse") { _down = true; _touched = true; } else { _px = kx; _py = ky; }
            return null;
        }
        public void Move(float x, float y)
        {
            if (_press == "wash") { if (OnButton(x, y) != _pressBtn) { _press = null; _pressBtn = -1; } return; }
            if (_down) ToStage(x, y);
        }
        /// <summary>The touch let go: true when it was the back orb's (released on it).</summary>
        public bool Up(float x, float y)
        {
            var pr = _press; int b = _pressBtn; _press = null; _pressBtn = -1; _down = false;
            if (pr == "wash" && b >= 0 && OnButton(x, y) == b) StartWash(b);
            return pr == "back" && OnBack(x, y);
        }
        void ToStage(float x, float y)
        {
            double fx = _ox + (ZoomX + _cam) * _k, fy = _oy + ZoomY * _k;
            _px = (fx + (x - fx) / _z - _ox) / _k - _cam; _py = (fy + (y - fy) / _z - _oy) / _k;
        }
        bool OnBack(float x, float y) { var b = Hud(19, 17); return x >= b.E && x <= b.E + 62 * _kh && y >= b.F && y <= b.F + 66 * _kh; }
        static double Hyp(double a, double b) => Math.Sqrt(a * a + b * b);

        // the shower in your hand, once anyone's ready for it: a cone of water under its head washes the suds it stays on off
        // the ones that are; where it hits the water it rings. Left alone it hangs over the nearest one ready
        // (2026-12-24, the user: "the shower thing of water doesn't look like one": a real hand shower, wash-art.mjs, as big as
        // the sponge's and the bottle's hands; its hose from the handle's end, HoseX, HoseY)
        const double HoseX = 78, HoseY = -91;
        bool InSpray(double x, double y) { double dy = y - _py; return dy > -14 && dy < 176 && Math.Abs(x - _px) < 24 + dy * 0.33; }
        void Rinse(double dt)
        {
            Cr near = null; double best = 1e9;
            foreach (var c in _seat) { if (c == null) continue; c.Spray = false; if (c.Rinse && Math.Abs(c.X - _px) < best) { best = Math.Abs(c.X - _px); near = c; } }
            if (near == null || _endAt > 0) { _tool = null; _touched = false; if (_down) _down = false; return; }
            if (_tool != "rinse") { _tool = "rinse"; _px = HookP[0]; _py = HookP[1]; Snd(BathSounds.RinseF); }
            if (!_down)
            {
                if (!_touched || best > near.S * 0.45) { double k = 1 - Math.Exp(-dt * 5); _px = Lerp(_px, near.X + 10 + 40 * Math.Sin(_now * 2.2), k); _py = Lerp(_py, near.Y - near.S * 1.02, k); }
                foreach (var c in _seat) if (c != null && c.Rinse) Face(c, smile: 0.7, hap: 0.2);
                return;
            }
            // cold water: no washing at all till it's warmed up at the hot tap
            if (Cold) { SayCold(near); return; }
            if (Rnd() < 0.15) Snd(BathSounds.RinseF);
            foreach (var f in _foam) if (f.Gone <= 0 && f.HasFace && f.C.Rinse) { FromFace(f.C, f.FX, f.FY, out var fx, out var fy); if (InSpray(fx, fy) && (f.Soak += dt) > 0.3 + f.R * 0.03) f.Gone = _t; }
            foreach (var q in _gel) if (q.Gone <= 0 && q.C.Rinse) { GelPos(q, out var gx, out var gy); if (InSpray(gx, gy)) q.Gone = _t; }
            bool any = false;
            foreach (var c in _seat)
            {
                if (c == null || !c.Rinse) continue;
                bool on = c.Spray = Math.Abs(_px - c.X) < c.S * 0.5 && _py < c.Y - 0.2 * c.S; any |= on;
                Face(c, smile: 0.9, close: on ? 0.85 : 0.2, hap: on ? 0.15 : 0.4, open: on ? 0.12 : 0);
            }
            if (any && _t - _lastSpray > 0.04) { _lastSpray = _t; for (int i = 0; i < 2; i++) { double hx = _px + (Rnd() - 0.5) * 100, hy = _py + 80 + Rnd() * 50; AddPart(PDrop, hx, hy, (hx - _px) * 4 + (Rnd() - 0.5) * 80, -140 - Rnd() * 140, 0.55, 3.4 + Rnd() * 2); } }
            if (_py + 130 > 334 && Math.Abs(_px - 585) < Wr - 21 && _t - _lastRip > 0.3) { _lastRip = _t; Ripple(_px, 0.6); }
            foreach (var c in _seat) if (c != null && c.Rinse && FoamLeft(c) < 5) Finish(c);
        }

        // squeaky clean: the last suds slide off, a wet-dog shake, a shine across its fur; then out of the tub
        void Finish(Cr c)
        {
            c.Fin = true; c.Rinse = c.Spray = false; _cleaned++;
            foreach (var f in _foam) if (f.C == c && f.Gone <= 0) f.Gone = _t;
            foreach (var q in _gel) if (q.C == c && q.Gone <= 0) q.Gone = _t;
            PlayMv(c, "bath_shake", true); Face(c, smile: 0.8, hap: 0.6); Snd(BathSounds.SplashF); c.ShakeUntil = _t + 1.5; c.GleamAt = _t + 1.45; Sparkle(c.X, c.Y - 0.6 * c.S, 10);
            Pop("SQUEAKY CLEAN!", c.X, 150, TubN > 1 ? 25 : 32, "#9fe0f8"); Haptic?.Invoke("success");
            Meter[c.Key] = 1; SetMeter?.Invoke(c.Key, 1); Washed[c.Key] = Clock(); Keep?.Invoke();
            After(2.15, () => Leave(c));
        }
        // out of the tub: a jump out of the water, dripping, onto the towel, a wave goodbye, and off to the right (two done
        // together: one after the other)
        void Leave(Cr c)
        {
            if (_now < _nextLeave) { After(_nextLeave - _now, () => Leave(c)); return; }
            _nextLeave = _now + 1.15;
            int r = _run; ClearFace(c); _seat[c.Seat] = null; c.Seat = -1; if (_cur == c) _cur = null; _done.Add(c);
            PlayMv(c, "idle"); Face(c, smile: 0.8, hap: 0.5);
            if (_towelC != null && _towelC != c) GoOff(_towelC);
            _towelC = c;
            DoHop(c, TowelP, 0.7, () =>
            {
                if (r != _run) return;
                PlayMv(c, "idle_waveR"); Sparkle(c.X, c.Y - 0.62 * c.S, 7);
                if (_done.Count >= Squad.Count) After(1, End);
                After(2.7, () => { if (_towelC == c) GoOff(c); });
            }, 1, h: 210, crouch: 0.24, fromWater: true, land: () => Snd(BathSounds.PlopF));
            After(0.52, FillSeats);
        }
        void GoOff(Cr c)
        {
            int r = _run; if (_towelC == c) _towelC = null; PlayMv(c, "idle");
            DoHop(c, OffP, 0.62, () => { if (r == _run) c.Shown = false; }, 1, h: 80);
        }

        // ---- jumps (game.js hop / stepHop: a crouch, the take-off stretched, round at the top, a squash or a splash) ----------
        void DoHop(Cr c, (double x, double y, double s) to, double sec, Action done, int layer, bool water = false, double h = -1, double crouch = -1, bool fromWater = false, Action land = null)
        {
            bool big = sec > 0.5;
            c.H = new Hop { Fx = c.X, Fy = c.Y, Fs = c.S, Tx = to.x, Ty = to.y, Ts = to.s, Cd = crouch >= 0 ? crouch : big ? 0.17 : 0.09, Air = sec, Ld = water ? 0.8 : big ? 0.34 : 0.22,
                H = h >= 0 ? h : big ? 170 : 34, Done = done, Layer = layer, Water = water, FromWater = fromWater, Land = land };
        }
        void StepHop(Cr c, double dt)
        {
            var h = c.H; var B = c.B; h.T += dt;
            double t = h.T, A = h.Cd, Z = h.Cd + h.Air;
            if (t < A)
            {
                double e = Math.Sin(t / A * Math.PI / 2); c.Sx = 1 + 0.1 * e; c.Sy = 1 - 0.13 * e; B[CArmL] = B[CArmR] = -6 * e; B[CSq] = 0.07 * e; B[COpen] = 0; B[CWide] = 0.2 * e;
                return;
            }
            if (t < Z)
            {
                if (!h.Up) { h.Up = true; Snd(BathSounds.BoingF); if (h.FromWater) { c.Wet = false; Splash(c.X, 334, 10); Ripple(c.X, 0.9, true); Snd(BathSounds.PlopF); } }
                double u = (t - A) / h.Air, e = Ease(u), st = 0.12 * Math.Abs(Math.Cos(Math.PI * u)) * Math.Min(1, Math.Min(u * 5, (1 - u) * 5 + 0.3));
                c.X = Lerp(h.Fx, h.Tx, e); c.Y = Lerp(h.Fy, h.Ty, e) - Math.Sin(Math.PI * u) * h.H; c.S = Lerp(h.Fs, h.Ts, e);
                c.Sx = 1 - 0.55 * st; c.Sy = 1 + st;
                double up = Math.Sin(Math.PI * Math.Min(1, u * 1.3));
                B[CArmL] = B[CArmR] = 34 * up; B[CFootL] = B[CFootR] = 6 * Math.Sin(Math.PI * u); B[CSq] = -0.04 * up; B[COpen] = 0.3 * up; B[CWide] = 0.35 * up;
                if (h.FromWater && Rnd() < 0.7) Drip(c.X + (Rnd() - 0.5) * c.S * 0.5, c.Y - Rnd() * 0.45 * c.S);
                if (h.Layer >= 0 && u > 0.5) c.InTub = h.Layer == 0;
                return;
            }
            if (!h.Landed) { h.Landed = true; c.X = h.Tx; c.S = h.Ts; if (h.Layer >= 0) c.InTub = h.Layer == 0; if (h.Water) c.Wet = true; h.Land?.Invoke(); }
            double uu = Math.Min(1, (t - Z) / h.Ld), a = Math.Exp(-uu * 5) * Math.Cos(uu * 11);
            B[CArmL] = B[CArmR] = 12 * (1 - uu); B[CFootL] = B[CFootR] = 0; B[COpen] = 0; B[CWide] = 0;
            if (h.Water) { c.Y = h.Ty + 30 * Math.Exp(-uu * 3.2) * Math.Cos(uu * 8); c.Sx = c.Sy = 1; B[CSq] = 0.2 * a; }
            else { c.Y = h.Ty; c.Sx = 1 + 0.14 * a; c.Sy = 1 - 0.16 * a; B[CSq] = 0.08 * a; }
            if (uu >= 1)
            {
                c.H = null; c.Sx = c.Sy = 1; c.Y = h.Ty;
                B[CArmL] = B[CArmR] = B[CFootL] = B[CFootR] = B[CSq] = B[COpen] = B[CWide] = 0;
                h.Done?.Invoke();
            }
        }

        // ---- their own moves in the tub (game.js stepMoves; this one the room at rest's) ----------------------------------------------------------
        static readonly string[] IdleMoves = { "bath_soak", "bath_splash", "bath_bubbles", "bath_duck" };
        static readonly string[] SoakMoves = { "bath_soak", "bath_duck", "bath_bubbles", "bath_soak" };
        void StepMoves(Cr c)
        {
            if (c.Mv != null && _now >= c.MvEnd) { c.Mv = null; _quietAt = _now; }
            if (c.H != null) { _quietAt = _now; return; }
            if (c.Mv != null) { if (c.Mv == "bath_splash" && _now > _splashRip) { _splashRip = _now + 0.5; Ripple(c.X, 0.7); Splash(c.X, 336, 4); } return; }
            if (_now - _quietAt > 1.4) { string m; do { m = IdleMoves[(int)(Rnd() * IdleMoves.Length)]; } while (m == _lastIdle); _lastIdle = m; PlayMv(c, m); }
        }
        // the ones in the tub with nothing being done to them play now and then
        void StepSoak(Cr c)
        {
            if (c.Mv != null && _now >= c.MvEnd) c.Mv = null;
            if (c.H != null || c.Wash >= 0 || c.Rinse || c.Fin || c == _pick || c.Frz > 0) { c.NextMv = Math.Max(c.NextMv, _now + 3); return; }
            if (c.Mv == null && _now > c.NextMv) { PlayMv(c, SoakMoves[(int)(Rnd() * SoakMoves.Length)]); c.NextMv = _now + 9 + Rnd() * 6; }
        }
        // ---- the face: where the dirt and the suds ride (game.js framesOf, placeFace) --------------------------------------
        void FaceFrame(Cr c)
        {
            if (Pt(c, BathRigPoints.EyeL, out var ax, out var ay) && Pt(c, BathRigPoints.EyeR, out var bx, out var by))
            {
                if (ax > bx) { var tx = ax; ax = bx; bx = tx; var ty = ay; ay = by; by = ty; }
                double vx = bx - ax, vy = by - ay;
                if (Hyp(vx, vy) > 2) { c.Fox = (ax + bx) / 2; c.Foy = (ay + by) / 2; c.Fax = vx; c.Fay = vy; c.HasFace = true; return; }
            }
            if (!c.HasFace) { c.Fox = 50; c.Foy = 47; c.Fax = 24; c.Fay = 0; }
        }
        // face units (100 = the space between its eyes, from their middle; y square to it) <-> the stage
        void FromFace(Cr c, double X, double Y, out double x, out double y)
        {
            double u = X / 100, v = Y / 100;
            double bx = c.Fox + u * c.Fax - v * c.Fay, by = c.Foy + u * c.Fay + v * c.Fax;
            x = SxOf(c, bx); y = SyOf(c, by);
        }
        void ToFace(Cr c, double x, double y, out double X, out double Y)
        {
            double k = c.S / 100, bx = (x - c.Ox) / k - c.Fox, by = (y - c.Oy) / k - c.Foy, n = c.Fax * c.Fax + c.Fay * c.Fay;
            X = (bx * c.Fax + by * c.Fay) / n * 100; Y = (bx * -c.Fay + by * c.Fax) / n * 100;
        }
        static double FaceScale(Cr c) => Hyp(c.Fax, c.Fay) * c.S / 10000;
        static double FaceDeg(Cr c) => Math.Atan2(c.Fay, c.Fax) * 180 / Math.PI;

        // the spots, stuck to the squishy's own face
        void StepSpots(Cr sc)
        {
            if (sc.Spots.Count == 0) return;
            if (!sc.Placed) { if (!sc.HasPts && _frame - _waitPts < 20) return; PlaceSpots(sc); }
            foreach (var s in sc.Spots)
            {
                if (!s.Placed)
                {
                    s.Placed = true;
                    Pt(sc, BathRigPoints.Nose, out var nx, out var ny); if (!Fin(nx) || !sc.HasPts) { nx = 50; ny = 52; }
                    ToFace(sc, SxOf(sc, nx + s.Dx), SyOf(sc, ny + (s.Rel ? s.Dy * sc.D : s.Dy)), out s.FX, out s.FY); s.Fs0 = FaceScale(sc);
                }
                FromFace(sc, s.FX, s.FY, out s.X, out s.Y);
            }
        }
        int _waitPts;

        // ---- suds, gel, particles, words ---------------------------------------------------------------------------------------
        sealed class Foam { public Cr C; public double X, Y, R, Born, Gone, Soak, FX, FY, S0, Ph; public bool HasFace, Pink, Popped; public Pc G; }
        readonly List<Foam> _foam = new List<Foam>(300);
        readonly Pc[] _foamPool = new Pc[290];
        readonly Stack<Pc> _foamFree = new Stack<Pc>();
        int FoamLeft(Cr c) { int n = 0; foreach (var f in _foam) if (f.C == c && f.Gone <= 0) n++; return n; }
        void ClearFoam() { foreach (var f in _foam) _foamFree.Push(f.G); _foam.Clear(); }
        Foam FoamAt(Cr c, double x, double y, double r, bool pink)
        {
            if (_foam.Count >= _foamPool.Length) return null;
            if (_foamFree.Count == 0 && _foamUsed < _foamPool.Length) _foamFree.Push(_foamPool[_foamUsed++]);
            if (_foamFree.Count == 0) return null;
            var f = new Foam { X = x, Y = y, R = r, Born = _t, C = c, Pink = pink, Ph = Rnd() * 6.28, G = _foamFree.Pop() };
            Use(f.G, (pink ? FoamP : FoamW)[(int)(Rnd() * 4) & 3]);
            if (f.C != null && f.C.HasFace || (f.C != null && f.C.HasPts)) { ToFace(f.C, x, y, out f.FX, out f.FY); f.S0 = FaceScale(f.C); f.HasFace = true; }
            _foam.Add(f); if (Rnd() < 0.25) Snd(BathSounds.FizzF);
            return f;
        }
        int _foamUsed;
        sealed class Gel { public Cr C; public double X, Y, X0, Y0, Y1, T, Fall = 0.2, R, Hp = 100, Lt, Slide, DripL, Gone, FX, FY, S0; public bool Landed; public Pc G; }
        readonly List<Gel> _gel = new List<Gel>(16);
        readonly Pc[] _gelPool = new Pc[48];
        void ClearGel() => _gel.Clear();
        Pc FreeGel() { foreach (var p in _gelPool) { bool used = false; foreach (var q in _gel) if (q.G == p) { used = true; break; } if (!used) return p; } return null; }
        void GelPos(Gel q, out double x, out double y)
        {
            if (!q.Landed) { x = q.X; y = q.Y; return; }
            FromFace(q.C, q.FX, q.FY + q.Slide / Math.Max(q.S0, 1e-6), out x, out y);
        }
        void Lather(Gel q)
        {
            if (q.Gone > 0) return;
            q.Gone = _t; GelPos(q, out var x, out var y);
            FoamAt(q.C, x + (Rnd() - 0.5) * 12, y + (Rnd() - 0.5) * 8, 8 + Rnd() * 4, true);
        }
        void StepGel(double dt)
        {
            for (int i = _gel.Count - 1; i >= 0; i--)
            {
                var q = _gel[i]; q.T += dt;
                var sc = q.C; if (!sc.Shown || !sc.InTub) { _gel.RemoveAt(i); continue; }
                if (!q.Landed)
                {
                    double u = Clamp(q.T / q.Fall, 0, 1); q.Y = Lerp(q.Y0, q.Y1, u * u);
                    if (u >= 1) { q.Landed = true; q.Lt = _t; ToFace(sc, q.X, q.Y, out q.FX, out q.FY); q.S0 = FaceScale(sc); }
                }
                else q.Slide = q.DripL * Ease(Clamp((_t - q.Lt) / 1.8, 0, 1));
                if (q.Landed && q.Gone <= 0 && _t - q.Lt > 4.5) Lather(q);
                if (q.Gone > 0 && _t - q.Gone >= 0.3) _gel.RemoveAt(i);
            }
        }

        // particles: sparkles, drops, steam, the suds' pops, the splash's two sheets, the soap bubbles floating off (pooled pieces)
        const int PSpark = 0, PDrop = 1, PBub = 2, PSteam = 3, PPop = 4, PCrown = 5, PFlake = 6;
        sealed class Part { public int Kind; public bool On, Grav; public double X, Y, Vx, Vy, T, Life, R, W; public Pc G, G2; public float[] Clip; }
        readonly Part[] _partPool = new Part[130];
        void AddPart(int kind, double x, double y, double vx, double vy, double life, double r, bool grav = false, double w = 0)
        {
            Part p = null; foreach (var q in _partPool) if (!q.On) { p = q; break; }
            if (p == null) return;
            p.On = true; p.Kind = kind; p.X = x; p.Y = y; p.Vx = vx; p.Vy = vy; p.T = 0; p.Life = life; p.R = r; p.Grav = grav; p.W = w;
            p.G.P.Clip = null; p.G2.P.Clip = null;   // (a crown's cut, not a drop's)
            Use(p.G, kind == PSpark ? "spark" : kind == PDrop ? "drop" : kind == PBub ? "bubble" : kind == PSteam ? "steam" : kind == PPop ? "pop" : kind == PFlake ? "flake" : "crown");
            if (kind == PCrown) Use(p.G2, "crown");
        }
        void Sparkle(double x, double y, int n) { for (int i = 0; i < n; i++) AddPart(PSpark, x, y, (Rnd() - 0.5) * 260, -80 - Rnd() * 200, 0.7 + Rnd() * 0.4, 6 + Rnd() * 8); }
        void Splash(double x, double y, int n) { for (int i = 0; i < n; i++) AddPart(PDrop, x + (Rnd() - 0.5) * 160, y, (Rnd() - 0.5) * 320, -220 - Rnd() * 260, 1, 5, true); }
        void Drip(double x, double y) => AddPart(PDrop, x, y, (Rnd() - 0.5) * 30, 30 + Rnd() * 70, 0.6, 2.6 + Rnd() * 1.4);
        void Fling(Cr c)
        {
            double hx = c.X, hy = c.Y - 0.55 * c.S;
            for (int i = 0; i < 3; i++) { double a = -Math.PI / 2 + (Rnd() - 0.5) * 2.9, v = 260 + Rnd() * 260; AddPart(PDrop, hx + Math.Cos(a) * c.S * 0.3, hy + Math.Sin(a) * c.S * 0.25, Math.Cos(a) * v, Math.Sin(a) * v * 0.8 - 60, 0.9, 3 + Rnd() * 2.5, true); }
        }
        void Crown(Cr c) => AddPart(PCrown, c.X, 0, 0, 0, 0.6, 0, false, WaistW(c));
        void Steam(double x, double y) { for (int i = 0; i < 5; i++) AddPart(PSteam, x + (Rnd() - 0.5) * 30, y, (Rnd() - 0.5) * 20, -50 - Rnd() * 30, 1.4, 14 + Rnd() * 10); }
        void StepParts(double dt)
        {
            foreach (var p in _partPool)
            {
                if (!p.On) continue;
                p.T += dt; if (p.T > p.Life) { p.On = false; if (p.Kind == PBub) AddPart(PPop, p.X, p.Y, 0, 0, 0.25, p.R); continue; }
                if (p.Kind == PBub || p.Kind == PFlake) p.X += Math.Sin(p.T * 3.1 + p.R) * 16 * dt;
                p.Vy += (p.Kind == PDrop ? (p.Grav ? 900 : 500) : p.Kind == PSpark ? 300 : p.Kind == PSteam ? -10 : 0) * dt; p.X += p.Vx * dt; p.Y += p.Vy * dt;
                // (a drop falling back into the bath goes into the water)
                if (p.Kind == PDrop && p.Vy > 0 && p.Y > WL - 4 && p.Y < WL + 30 && p.X > 585 - Wr + 16 && p.X < 585 + Wr - 16) { p.On = false; if (Rnd() < 0.15) Ripple(p.X, 0.25); }
            }
        }

        // rings on the water: their far half behind the squishy, the near half in front (cut to the tub's water)
        sealed class Rip { public bool On; public double X, T, Life, R0, R1, W; public Pc Far, Near; }
        readonly Rip[] _rips = new Rip[10];
        int _ripN;
        void Ripple(double x, double w, bool big = false)
        {
            var r = _rips[_ripN++ % _rips.Length];
            r.On = true; r.X = x; r.T = 0; r.Life = big ? 1.4 : 1.05; r.R0 = big ? 60 : 34; r.R1 = big ? 260 : 150; r.W = w;
        }
        double WaistW(Cr c)
        {
            if (c.Ww <= 0 && c.HasRest)
            {
                double hw = c.Rest[2] * 0.43;
                if (Pt(c, BathRigPoints.PawL, out var lx, out _) && Pt(c, BathRigPoints.PawR, out var rx, out _)) hw = Math.Min(hw, Math.Abs(rx - lx) * 0.5 + 10);
                c.Ww = Clamp(hw, 22, 46);
            }
            return (c.Ww > 0 ? c.Ww : 34) * c.S / 100;
        }

        // words that pop (game.js pop / big)
        sealed class PopW { public ScreenPiece P; public double X, Y, T, Dur; public float W, H; }
        readonly List<PopW> _pops = new List<PopW>(10);
        readonly Dictionary<string, (string svg, float w, float h)> _words = new Dictionary<string, (string, float, float)>();
        int _popN;
        (string svg, float w, float h) WordOf(string text, double size, string col)
        {
            string key = text + "|" + (int)size + "|" + col;
            if (!_words.TryGetValue(key, out var w)) _words[key] = w = Sleep.SleepArt.Word(text, (float)(size * _k), col, BathArt.BR, BathArt.Display, 0.28f);
            return w;
        }
        void Pop(string text, double x, double y, double size, string col)
        {
            if (_pops.Count >= 8) _pops.RemoveAt(0);
            var (svg, w, h) = WordOf(text, size, col);
            _pops.Add(new PopW { P = new ScreenPiece { Id = "bs pop " + (_popN++ % 10), Svg = svg, W = w, H = h, Margin = 4 }, X = Clamp(x, 130, 1020), Y = y, Dur = 1.8, W = w, H = h });
        }
        string _bigText, _bigCol; double _bigLeft;
        void Big(string text, double d, string col) { _bigText = text; _bigCol = col; _bigLeft = d; }
        void Snd(Func<float[]> s) => Sound?.Invoke(s);

        void ClearFx()
        {
            ClearFoam(); ClearGel();
            foreach (var p in _partPool) p.On = false;
            foreach (var r in _rips) r.On = false;
            _pops.Clear();
        }

        // ---- home: who needs a bath (their meters; the dirty ones picked), the room at rest behind the card ---------------
        /// <summary>Back to the first card: a bath left midway keeps what was scrubbed; with fewer than three who need a
        /// bath, the ones bathed longest ago come back muddy (the sketch's muddyUp, the user: "make it so i always have
        /// players"); the dirtiest one sits in the tub under a foam cap.</summary>
        public void Home(IList<string> keys)
        {
            if (Mode == "play")
                foreach (var c in _seat)
                {
                    if (c == null || c.Fin || !Begun(c)) continue;
                    double v = Math.Max(MeterOfKey(c.Key), MeterOf(c));
                    if (v > MeterOfKey(c.Key) + 0.004) { Meter[c.Key] = v; SetMeter?.Invoke(c.Key, v); }
                }
            _run++; Mode = "home"; Array.Clear(_seat, 0, _seat.Length); _queue.Clear(); _endAt = 0; _tool = null; _down = false; ClearWash();
            _towelC = null; _later.Clear(); ClearFx();
            _keys.Clear(); if (keys != null) _keys.AddRange(keys);
            var muddied = MuddyUp();
            if (muddied.Count > 0) Picks.Clear();
            News = muddied.Count > 0 ? "Uh-oh! " + AndList(muddied) + " went out to play and came back muddy!" : "";
            if (Picks.Count == 0 || muddied.Count > 0)
            {
                Picks.Clear();
                var dirty = new List<string>(); foreach (var k in _keys) if (MeterOfKey(k) < Dirty) dirty.Add(k);
                dirty.Sort((a, b) => MeterOfKey(a).CompareTo(MeterOfKey(b)));
                for (int i = 0; i < dirty.Count && Picks.Count < Cap; i++) Picks.Add(dirty[i]);
            }
            Picks.RemoveAll(k => MeterOfKey(k) >= 0.95 || !_keys.Contains(k));
            if (Picks.Count > Cap) Picks.RemoveRange(Cap, Picks.Count - Cap);   // (a smaller tub than last time)
            _camTo = -300;
            Demo();
            foreach (var c in _all) if (c != _demoC) Face(c, smile: 0.35);
        }
        readonly List<string> _keys = new List<string>();
        List<string> MuddyUp()
        {
            var o = new List<string>();
            int dirty = 0; foreach (var k in _keys) if (MeterOfKey(k) < Dirty) dirty++;
            int need = Math.Min(Math.Min(Always, Cap), _keys.Count) - dirty; if (need <= 0) return o;
            var clean = new List<string>(); foreach (var k in _keys) if (MeterOfKey(k) >= Dirty) clean.Add(k);
            clean.Sort((a, b) => { int c = (Washed.TryGetValue(a, out var wa) ? wa : 0).CompareTo(Washed.TryGetValue(b, out var wb) ? wb : 0); return c != 0 ? c : MeterOfKey(a).CompareTo(MeterOfKey(b)); });
            for (int i = 0; i < need && i < clean.Count; i++)
            {
                var k = clean[i]; double v = Math.Round((0.12 + Rnd() * 0.38) * 100) / 100;
                Meter[k] = v; SetMeter?.Invoke(k, v); o.Add(k);
            }
            return o;
        }
        string AndList(List<string> keys)
        {
            var n = new List<string>(); foreach (var k in keys) n.Add(NameOf(k));
            return n.Count < 2 ? string.Join("", n) : string.Join(", ", n.GetRange(0, n.Count - 1)) + " and " + n[n.Count - 1];
        }
        // the room at rest: the dirtiest one in the tub mid-scrub, a foam cap on its head
        void Demo()
        {
            foreach (var c in _all) Rest(c);
            _demoC = null;
            if (_keys.Count == 0) return;
            string k = _keys[0]; foreach (var q in _keys) if (MeterOfKey(q) < MeterOfKey(k)) k = q;
            var d = Creature(k);
            d.Shown = true; d.Spots = MeterOfKey(k) >= 0.95 ? new List<Spot>() : NewSpots(d); Put(d, SeatOf(k), true); d.Wet = true; _quietAt = _now;
            BuildSpots(d); d.Seat = 0; _demoC = d; Face(d, close: 0.65, smile: 0.55); _capPending = true; _waitPts = _frame;
        }
        void DemoCap(Cr c)
        {
            _capPending = false;
            Pt(c, BathRigPoints.Nose, out var bx, out var by); if (!c.HasPts || !Fin(bx)) { bx = 50; by = 52; }
            double nx = SxOf(c, bx), ny = SyOf(c, by), up = c.D * c.S / 100;
            for (int i = 0; i < 24; i++) { double a = i / 24.0 * Math.PI * 2; FoamAt(c, nx + 12 * TubK + Math.Cos(a) * 40 * TubK, ny - 0.82 * up + Math.Sin(a) * 14 * TubK, 5 + Rnd() * 8, false); }
        }

        void Result()
        {
            Mode = "done"; Picks.Clear(); _camTo = -300;
            for (int i = 0; i < 3; i++) { int ii = i; After(0.2 + i * 0.22, () => Snd(BathSounds.StarF[ii])); }
            Finished?.Invoke();
        }

        // ---- every frame -------------------------------------------------------------------------------------------------
        /// <summary>Moves the game to `now` (ms) and gives this frame's pieces (screen dp, in drawing order).</summary>
        public List<ScreenPiece> Frame(double nowMs)
        {
            if (_last < 0) _last = nowMs;
            double dt = Math.Min(0.05, Math.Max(0, (nowMs - _last) / 1000)); _last = nowMs; _now += dt; _frame++;
            StepLater();
            if (Mode == "play")
            {
                _t += dt;
                if (_endAt > 0 && _t >= _endAt) { _endAt = 0; Result(); }
                foreach (var c in _seat) if (c != null) { StepWash(c, dt); StepSoak(c); }
                Rinse(dt);
            }
            foreach (var c in _all) if (c.Shown && c.H != null) StepHop(c, dt);
            if (_demoC != null && _demoC.Shown) StepMoves(_demoC);
            StepLook(dt);
            StepCold(dt);
            foreach (var c in _all)
            {
                if (!c.Shown) continue;
                double dx = 0, dy = 0;
                if (c.Wet && c.H == null) dy = Math.Sin(_now * 1.7 + c.X * 0.01) * 2.4;
                if (c.Frz > 0 && c.H == null) dx = Math.Sin(_t * 62 + c.X) * 3.6 * c.Frz * Shake(c);
                if (c.Seat >= 0) { WashPose(c, dt); if (c.Wobble > 0) { c.Wobble -= dt; dx += Math.Sin(_t * 40) * 6 * Math.Max(0, c.Wobble); } }
                c.Dx = dx; c.Dy = dy;
                Pose(c);
            }
            // squeaky clean: the shake throws the water off it
            foreach (var c in _seat) if (c != null && c.Fin && _t < c.ShakeUntil && _t - c.LastFling > 0.06) { c.LastFling = _t; Fling(c); if (Rnd() < 0.3) Ripple(c.X + (Rnd() - 0.5) * 80, 0.6); }
            // little rings round the ones in the water now and then
            if (_now > _idleRip) { _idleRip = _now + 2.6; foreach (var c in _all) if (c.Wet && c.H == null && c.Shown) Ripple(c.X, 0.3); }
            foreach (var c in _all) if (c.Shown && c.Seat >= 0 && c.InTub && c.H == null) { FaceFrame(c); StepSpots(c); if (_capPending && c == _demoC && (c.HasPts || _frame - _waitPts > 20)) DemoCap(c); }
            // the suds: each swells in and wobbles; rinsed, it slides down the fur, shrinks and pops
            for (int i = _foam.Count - 1; i >= 0; i--)
            {
                var f = _foam[i]; var sc = f.C;
                if (!sc.Shown || !sc.InTub) { _foamFree.Push(f.G); _foam.RemoveAt(i); continue; }
                if (!f.HasFace) { ToFace(sc, f.X, f.Y, out f.FX, out f.FY); f.S0 = FaceScale(sc); f.HasFace = true; }
                if (f.Gone > 0)
                {
                    double u = (_t - f.Gone) / 0.6; if (u >= 1) { _foamFree.Push(f.G); _foam.RemoveAt(i); continue; }
                    if (!f.Popped) { f.Popped = true; if (Rnd() < 0.35) { FromFace(sc, f.FX, f.FY, out var x, out var y); AddPart(PPop, x, y, 0, 0, 0.3, f.R * 0.8); } }
                }
            }
            StepGel(dt); StepParts(dt);
            foreach (var r in _rips) if (r.On) { r.T += dt; if (r.T >= r.Life) r.On = false; }
            for (int i = _pops.Count - 1; i >= 0; i--) { var p = _pops[i]; p.T += dt; if (p.T > p.Dur) _pops.RemoveAt(i); }
            _bigLeft = Math.Max(0, _bigLeft - dt);
            // the camera (aside under a card)
            _cam += (_camTo - _cam) * (1 - Math.Exp(-dt * 7));
            if (Math.Abs(_camTo - _cam) < 0.3) _cam = _camTo;
            return Compose(dt);
        }

        // ---- drawing -----------------------------------------------------------------------------------------------------
        List<ScreenPiece> Compose(double dt)
        {
            var L = _list; L.Clear();
            int tier = Math.Max(1, Math.Min(5, Tier));
            if (_tierFor != tier) { _tierFor = tier; Use(_room, "room-" + tier); Use(_roomR, "room-" + tier); }
            if (_tubFor != TubN) { _tubFor = TubN; Use(_tubBack, "tub-back-" + TubN); Use(_tubFront, "tub-front-" + TubN); }
            Place(_room, 0, 0);
            // (moved aside, the room ends inside the screen: the same picture again, turned over at its right edge, goes on
            // from there; bare mint showed as it slid back in, 2026-12-24)
            if (_cam < 0) Place(_roomR, 2 * BathArt.StageW - 1, 0, 0, -1);
            bool held = Mode == "play" && _tool == "rinse";
            Place(_hose, 0, 0); if (!held) Place(_head, 0, 0);
            Place(_tubBack, 0, 0);
            // the rings' far halves (behind the squishies), cut to the tub's water
            foreach (var r in _rips) if (r.On) PlaceRing(r, r.Far, true);
            // the hose in your hand (behind the squishy, into the water and up to your hand)
            if (held) HoseRope();
            // those in the tub, each with what's on its face (the dirt, the stink, the shampoo, the suds, the shine): the far
            // seats first, the one picked last of all in front (Z); the glow behind them all
            PlaceGlow();
            int nt = 0; foreach (var c in _all) if (c.Shown && c.InTub && nt < _tubOrder.Length) { int j = nt++; while (j > 0 && _tubOrder[j - 1].Z > c.Z) { _tubOrder[j] = _tubOrder[j - 1]; j--; } _tubOrder[j] = c; }
            for (int i = 0; i < nt; i++) { AddCr(_tubOrder[i]); if (_tubOrder[i].Seat >= 0) FaceLayer(_tubOrder[i]); }
            // (the shower's water falls into the tub, behind its front; held lower than its rim: in front of it)
            bool rain = held && _down && !Cold; if (rain && _py < WL - 60) Rain();
            Place(_tubFront, 0, 0);
            if (rain && _py >= WL - 60) Rain();
            foreach (var r in _rips) if (r.On) PlaceRing(r, r.Near, false);
            foreach (var c in _all) if (c.Shown && c.Wet && c.H == null && c.InTub) AddWaist(c);
            PlaceFloes();
            foreach (var p in _partPool) if (p.On && p.Kind == PCrown) PlaceCrown(p);
            Place(_taps, TapDx, 0);
            if (Mode == "play") { Place(_mat, 0, 0); Place(_towel, 0, 0); }
            foreach (var c in _all) if (c.Shown && !c.InTub) AddCr(c);
            foreach (var c in _all) if (c.Shown && c.MudN > 0) AddMatMud(c);
            foreach (var p in _partPool) if (p.On && p.Kind != PCrown) PlacePart(p);
            if (Mode == "play") { PlaceHands(); Shower(); if (ShowHud) PlaceMarks(); }
            foreach (var p in _pops) PlacePop(p);
            PlaceFrost();
            if (ShowHud && Mode == "play") { PlaceArm(); HudPieces(); PlaceButtons(dt); }
            return L;
        }

        void AddCr(Cr c)
        {
            double k = c.S / 100, sx = c.Sx, sy = c.Sy;
            c.P.Transform = At(c.X + c.Dx - 50 * k * sx, c.Y + c.Dy - 93 * k * sy) * Affine.ScaleBy(k * sx * _k, k * sy * _k);
            c.P.Opacity = 1;
            _list.Add(c.P);
        }

        void PlaceRing(Rip r, Pc p, bool far)
        {
            double u = r.T / r.Life, rx = Lerp(r.R0, r.R1, 1 - Math.Pow(1 - u, 2));
            Place(p, r.X, WL - 3, 0, rx / 200, (rx * 0.07 + 2) / 16, (1 - u) * r.W);
            // (cut to the tub's water)
            var a = At(585 - Wr, far ? 300 : WL - 3); var b = At(585 + Wr, far ? WL - 2 : 372);
            p.P.Clip = p.P.Clip ?? new float[5];
            p.P.Clip[0] = (float)a.E; p.P.Clip[1] = (float)a.F; p.P.Clip[2] = (float)(b.E - a.E); p.P.Clip[3] = (float)(b.F - a.F); p.P.Clip[4] = 0;
        }

        void AddWaist(Cr c)
        {
            double hw = WaistW(c);
            if (c.Waist == null || Math.Abs(c.WaistFor - hw) > 1.5)
            {
                c.WaistFor = hw;
                var (a, x0, y0, w, h, defs) = BathArt.Waist(hw, 0, c.Idx * 3 + 1);
                var sa = Sleep.SleepArt.Scaled(a, x0, y0, w, h, _k, defs);
                c.Waist = c.Waist ?? new ScreenPiece { Id = "bs waist " + c.Key, Margin = 2 };
                c.Waist.Svg = sa.svg; c.Waist.W = sa.w; c.Waist.H = sa.h;
                var (b, _, _, _, _, _) = BathArt.Waist(hw, 1, c.Idx * 3 + 2);
                var sb = Sleep.SleepArt.Scaled(b, x0, y0, w, h, _k, defs);
                c.WaistSoap = c.WaistSoap ?? new ScreenPiece { Id = "bs waist soap " + c.Key, Margin = 2 };
                c.WaistSoap.Svg = sb.svg; c.WaistSoap.W = sb.w; c.WaistSoap.H = sb.h;
                c.Waist.Transform = Affine.Identity; _waistX0 = x0; _waistY0 = y0;
            }
            double soap = Math.Min(1, (c.Seat >= 0 ? FoamLeft(c) : 0) / 50.0);
            var m = At(c.X + c.Dx * 0.3, WL) * Affine.Translate(_waistX0 * _k, _waistY0 * _k);
            // (its own x0 from its width: the same formula as BathArt.Waist)
            m = At(c.X + c.Dx * 0.3 + (-hw * 1.3 - 14), WL - 22);
            RimClip(ref c.WaistClip, c.X);
            c.Waist.Transform = m; c.Waist.Opacity = 1; c.Waist.Clip = c.WaistClip; _list.Add(c.Waist);
            if (soap > 0.02) { c.WaistSoap.Transform = m; c.WaistSoap.Opacity = (float)soap; c.WaistSoap.Clip = c.WaistClip; _list.Add(c.WaistSoap); }
        }
        double _waistX0, _waistY0;

        void PlaceCrown(Part p)
        {
            double u = p.T / p.Life, h = 90 * Math.Sin(Math.PI * Math.Min(1, u * 1.15)), a = Clamp(1 - u, 0, 1), sy = Math.Max(0.02, h / 90);
            Place(p.G, p.X - p.W, 344, 0, 1, sy, a);
            Place(p.G2, p.X + p.W, 344, 0, -1, sy, a);
            RimClip(ref p.Clip, p.X); p.G.P.Clip = p.G2.P.Clip = p.Clip;
        }

        // above the tub's near rim at x (game.js bsRim: the rim's front edge, an ellipse 293 x 30 about 585, 330; each tub's
        // own half width and shape), screen dp
        void RimClip(ref float[] c, double x)
        {
            double u = Math.Abs(x - 585) / Hw, pw = TubPw[TubN - 1], rim = 330 + 30 * Math.Pow(Math.Max(0, 1 - Math.Pow(Math.Min(1, u), pw)), 1 / pw);
            var a = At(x - 240, 0); var b = At(x + 240, rim);
            c = c ?? new float[5];
            c[0] = (float)a.E; c[1] = (float)a.F; c[2] = (float)(b.E - a.E); c[3] = (float)(b.F - a.F); c[4] = 0;
        }

        void PlacePart(Part p)
        {
            double a = Clamp(1 - p.T / p.Life, 0, 1);
            switch (p.Kind)
            {
                case PSpark: Place(p.G, p.X, p.Y, p.T * 200, p.R / 10, p.R / 10, a); break;
                case PDrop: Place(p.G, p.X, p.Y, Math.Atan2(p.Vy, p.Vx) * 180 / Math.PI - 90, p.R / 4, p.R / 4, a); break;
                case PBub: { double b = p.R / 20 * BackOut(Clamp(p.T / 0.3, 0, 1)); Place(p.G, p.X, p.Y, 0, b, b, 1); break; }
                case PFlake: Place(p.G, p.X, p.Y, p.T * 50 + p.R * 40, p.R / 10, p.R / 10, Math.Min(1, p.T * 4) * Math.Min(1, (p.Life - p.T) * 3)); break;
                case PSteam: Place(p.G, p.X, p.Y, 0, p.R * (1 + p.T) / 10, p.R * (1 + p.T) / 10, a * 0.5); break;
                case PPop: { double u = p.T / p.Life; Place(p.G, p.X, p.Y, 0, p.R * (1 + 1.6 * u) / 10, p.R * (1 + 1.6 * u) / 10, a); break; }
            }
        }

        void PlacePop(PopW p)
        {
            double k = p.T / p.Dur, sc = p.T < 0.1 ? Lerp(0.4, 1.15, p.T / 0.1) : p.T < 0.18 ? Lerp(1.15, 1, (p.T - 0.1) / 0.08) : 1;
            p.P.Transform = At(p.X, p.Y - 30 * k) * S(sc) * Affine.Translate(-p.W / 2, -p.H * 0.8);
            p.P.Opacity = (float)(k > 0.75 ? (1 - k) * 4 : 1);
            _list.Add(p.P);
        }

        void AddMatMud(Cr c)
        {
            if (!Pt(c, BathRigPoints.Nose, out var bx, out var by)) { bx = 50; by = 52; }
            double hx = SxOf(c, bx), hy = SyOf(c, by);
            for (int i = 0; i < c.MudN; i++)
            {
                Use(c.Mud[i], MudSmallN[c.MudSeed[i] & 1]);
                double r = 6 + (i % 2) * 2;
                Place(c.Mud[i], hx + (i - 1) * c.S * 0.16, hy - (i % 2) * c.S * 0.12, 0, r / 7, r / 7, 0.85);
            }
        }

        // (a seat's own pieces: its spots, its stink, its shine)
        readonly Pc[] _spotPc = new Pc[6 * MaxBath], _stinkPc = new Pc[MaxBath], _gloss = new Pc[MaxBath];
        readonly Cr[] _tubOrder = new Cr[MaxBath * 2];
        void FaceLayer(Cr c)
        {
            double fs = FaceScale(c), deg = FaceDeg(c);
            int si = 0;
            foreach (var s in c.Spots)
            {
                if (!s.Placed || si >= 6) continue;
                var p = _spotPc[c.Seat * 6 + si++];
                double a = Math.Max(0, s.Hp) / 100, q0 = fs / Math.Max(s.Fs0, 1e-6);
                if (a <= 0.001) continue;
                Use(p, s.Kind == "head" ? HeadN[s.Seed & 1] : MudN[s.Seed & 3]);
                double k = s.R / 14 * (0.7 + 0.3 * a) * q0;
                Place(p, s.X, s.Y, deg, k, k, a * 0.9);
                if (s.Stink) Place(_stinkPc[c.Seat], s.X, s.Y, deg, s.R / 14 * q0, s.R / 14 * q0, a);
            }
            PlaceIce(c, deg);
            // the shampoo's gel: falling from the bottle, then on the fur, sliding a little, fading as it lathers
            foreach (var q in _gel)
            {
                if (q.C != c) continue;
                GelPos(q, out var x, out var y);
                double op = q.Gone > 0 ? 1 - (_t - q.Gone) / 0.3 : 1;
                if (!q.Landed) { Place(q.G, x, y, 0, 0.8 * q.R / 9, 1.35 * q.R / 9, op); continue; }
                double spread = 0.75 + 0.25 * Ease(Clamp((_t - q.Lt) / 0.2, 0, 1)) + 0.12 * Math.Max(0, 1 - (_t - q.Lt) / 0.25), kk = (0.45 + 0.55 * q.Hp / 100) * spread;
                double ratio = q.S0 > 0 ? fs / q.S0 : 1;
                Place(q.G, x, y, deg, kk * 1.12 * q.R / 9 * ratio, kk * 0.84 * (1 - 0.12 * Math.Min(1, q.Slide / 10)) * q.R / 9 * ratio, op);
            }
            foreach (var f in _foam)
            {
                if (f.C != c || !f.HasFace) continue;
                double age = _t - f.Born, k = Mode == "play" ? 0.1 + 0.9 * BackOut(Clamp(age / 0.22, 0, 1)) : 1, op = 1, yo = 0;
                if (f.Gone > 0) { double t = _t - f.Gone, u = t / 0.6; yo = 30 * t + 260 * t * t; op = 1 - u * u; k *= 1 - 0.5 * u; }
                double w = 0.035 * Math.Sin(_now * 4 + f.Ph) * Clamp((1.4 - age) / 0.6, 0, 1), ratio = f.S0 > 0 ? fs / f.S0 : 1;
                FromFace(c, f.FX, f.FY + yo / Math.Max(f.S0, 1e-6), out var x, out var y);
                Place(f.G, x, y, deg, f.R / 10 * k * (1 + w) * ratio, f.R / 10 * k * (1 - w) * ratio, op);
            }
            // the shine sweeping across it once it's clean
            if (c.Fin)
            {
                double u = (_t - c.GleamAt) / 0.6;
                if (u >= 0 && u <= 1) { double x = c.X - c.S * 0.55 + u * c.S * 1.1; Place(_gloss[c.Seat], x, c.Y - c.S, 0, 1, c.S * 0.8 / 100, 0.7); if (u > 0.3 && u < 0.36) Sparkle(x, c.Y - c.S * 0.75, 3); }
            }
        }

        // the hose from its outlet on the wall to the end of the handle, hanging behind the squishies: short pieces along its curve
        void HoseRope()
        {
            // (out of the handle the way it points, then down to a loop under the outlet; equal steps, so no piece is stretched)
            double x0 = OutletP[0], y0 = OutletP[1], x3 = _px + HoseX, y3 = _py + HoseY, c1x = x0 + 14, c1y = y0 + 110, c2x = x3 + 60, c2y = y3 - 34;
            int n = _hoseO.Length;
            _hoseP[0] = x0; _hoseP[1] = y0;
            for (int i = 1; i <= n; i++)
            {
                double t = (double)i / n, u = 1 - t;
                _hoseP[2 * i] = u * u * u * x0 + 3 * u * u * t * c1x + 3 * u * t * t * c2x + t * t * t * x3;
                _hoseP[2 * i + 1] = u * u * u * y0 + 3 * u * u * t * c1y + 3 * u * t * t * c2y + t * t * t * y3;
            }
            // (all the dark edges, then all the light middles: no dark band where two pieces meet)
            for (int i = 0; i < n; i++) Seg(_hoseO[i], _hoseP[2 * i], _hoseP[2 * i + 1], _hoseP[2 * i + 2], _hoseP[2 * i + 3]);
            for (int i = 0; i < n; i++) Seg(_hoseI[i], _hoseP[2 * i], _hoseP[2 * i + 1], _hoseP[2 * i + 2], _hoseP[2 * i + 3]);
        }
        void Seg(Pc p, double ax, double ay, double bx, double by)
        {
            double len = Hyp(bx - ax, by - ay);
            Place(p, ax, ay, Math.Atan2(by - ay, bx - ax) * 180 / Math.PI, Math.Max(0.05, len / 20), 1);
        }

        void Rain() { Use(_spray, SprayN[(int)(_t * 20) % 3]); Place(_spray, _px, _py); }
        // the shower in your hand
        void Shower()
        {
            if (_tool != "rinse") return;
            if (!_down || Cold) for (int i = 0; i < 3; i++) { double o = (_now * 1.3 + i * 0.37) % 1; Place(_drip[i], _px + (i - 1) * 17, _py + 14 + o * 44, 0, 1, 1, 1 - o); }
            Place(_shHand, _px, _py, _down ? Math.Sin(_t * 30) * 1.2 : 0);
        }

        // ---- the HUD (anchored to the screen's edges, as the sketch's stage) ------------------------------------------------
        ScreenPiece _back, _nameP, _trackP, _fillP, _markP, _pctP, _countP, _thTube, _thWord, _tapGlow, _guideP, _bigP;
        readonly ScreenPiece[] _thFill = new ScreenPiece[3];
        // (what each HUD piece was last drawn for: compared each frame without building strings; redrawn on a change)
        string _nameKeyFor, _guideFor, _bigFor, _bigColFor; int _nameNumFor = -1, _pctFor = -1, _countFor = -1, _thWordFor = -1;
        void HudPieces()
        {
            var L = _list; double kh = _kh;
            _back.Transform = Hud(19, 17) * S(kh); L.Add(_back);
            var c = Focus(); double f = c != null ? MeterOf(c) : 0;
            int n = Squad.Count;
            // who's in the tub, BATH n OF m
            string ck0 = c?.Key; int nn = Math.Min(_cleaned + 1, n) * 1000 + n;
            if (_nameKeyFor != ck0 || _nameNumFor != nn) { _nameKeyFor = ck0; _nameNumFor = nn; SetSvg(_nameP, BathArt.NameTag(c != null ? NameOf(c.Key) : "Bath Time", Math.Min(_cleaned + 1, n), n)); }
            _nameP.Transform = Hud(92, 22) * S(kh); L.Add(_nameP);
            // CLEAN: the one in the tub's own meter (where it started marked)
            var tb = Hud(BathArt.BarX - 80, 14, true);
            _trackP.Transform = tb * S(kh); L.Add(_trackP);
            double bw = BathArt.BarW - 23, fw = Math.Max(0, bw * f);
            var fb = tb * S(kh) * Affine.Translate(80 + 11.5, 14.5);
            _fillP.Transform = fb;
            if (fw > 0.5)
            {
                _fillP.Clip = _fillP.Clip ?? new float[5];
                _fillP.Clip[0] = (float)fb.E; _fillP.Clip[1] = (float)fb.F; _fillP.Clip[2] = (float)(Math.Max(12, fw) * kh); _fillP.Clip[3] = (float)(12 * kh); _fillP.Clip[4] = (float)(6 * kh);
                L.Add(_fillP);
            }
            if (c != null)
            {
                _markP.Transform = tb * S(kh) * Affine.Translate(80 + 11.5 + bw * (1 - c.Dirt) - 1.5, 11); L.Add(_markP);
                int pct = (int)Math.Round(f * 100);
                if (_pctFor != pct) { _pctFor = pct; SetSvg(_pctP, BathArt.Small(pct + "%", 14, "#fff")); }
                _pctP.Transform = tb * S(kh) * Affine.Translate(80 + BathArt.BarW - 34 - _pctP.W / 2, 27 - 14 * 1.05); L.Add(_pctP);
            }
            // how many bathed of how many
            int ck = _cleaned * 100 + n;
            if (_countFor != ck) { _countFor = ck; SetSvg(_countP, BathArt.CountPill(_cleaned, n)); }
            _countP.Transform = Hud(716, 16, true) * S(kh); L.Add(_countP);
            // the water's warmth by the hot tap; cooling: the tap glows
            bool cool = _tempK > 0 && _temp < 55, cold = Cold;
            double pul = 0.5 + 0.5 * Math.Sin(_t * 7);
            if (_tempK > 0)
            {
                _thTube.Transform = At(ThX - 16, 246 - 72) * S(_k); L.Add(_thTube);
                int st = cold ? 2 : cool ? 1 : 0;
                double tt = Clamp(_temp / 100, 0, 1), colH = 96 * tt;
                var tf = _thFill[st];
                tf.Transform = At(ThX - 18, 246 + 36 - 96 - 2) * S(_k);
                tf.Clip = tf.Clip ?? new float[5];
                var top = At(ThX - 18, 246 + 36 - colH - 2); var bot = At(ThX + 18, 246 + 58);
                tf.Clip[0] = (float)top.E; tf.Clip[1] = (float)top.F; tf.Clip[2] = (float)(bot.E - top.E); tf.Clip[3] = (float)(bot.F - top.F); tf.Clip[4] = 0;
                L.Add(tf);
                if (_thWordFor != st) { _thWordFor = st; SetSvg(_thWord, BathArt.Small(cold ? "COLD!" : cool ? "COOL" : "WARM", 15, cold ? "#bfe9fa" : "#ffd2a8")); }
                _thWord.Transform = At(ThX, 322 - 15 * 1.05) * S(_k) * Affine.Translate(-_thWord.W / 2, 0); L.Add(_thWord);
                if (cool) { _tapGlow.Transform = At(TapX, TapP[1]) * S(_k) * Affine.Translate(0, -7 * pul) * S(1 + 0.1 * pul) * Affine.Translate(-40, -100); _tapGlow.Opacity = (float)(0.75 + 0.25 * pul); L.Add(_tapGlow); }
            }
            // under the tub: what to do now
            GuideLine(out var text, out var icon);
            if (text != null)
            {
                if (_guideFor != text) { _guideFor = text; SetSvg(_guideP, BathArt.GuideBar(text, icon)); }
                _guideP.Transform = Hud(585, 534, true) * S(kh) * Affine.Translate(-_guideP.W / 2, -_guideP.H); L.Add(_guideP);
            }
            // the big word
            if (_bigLeft > 0 && _bigText != null)
            {
                if (_bigFor != _bigText || _bigColFor != _bigCol) { _bigFor = _bigText; _bigColFor = _bigCol; SetSvg(_bigP, Sleep.SleepArt.Word(_bigText, 50, _bigCol, BathArt.BR, BathArt.Display, 0.28f)); }
                _bigP.Transform = Hud(585, 112 - 50 * 0.98 - 7, true) * S(kh) * Affine.Translate(-_bigP.W / 2, 0); _bigP.Opacity = (float)Clamp(_bigLeft * 4, 0, 1); L.Add(_bigP);
            }
        }
        static double Clamp(double v, double a, double b) => Math.Max(a, Math.Min(b, v));
        static double Lerp(double a, double b, double t) => a + (b - a) * t;
        static double Ease(double t) => t * t * (3 - 2 * t);
        static double BackOut(double u) => 1 + 2.70158 * Math.Pow(u - 1, 3) + 1.70158 * Math.Pow(u - 1, 2);

        // ---- for the tests (tools/unity/bath-test) --------------------------------------------------------------------------
        public void TestTemp(double v) => _temp = v;
        /// <summary>How frozen they are (0 .. 1), and where the arm's finger points (stage px).</summary>
        public (double frz, double x, double y) TestCold => (_frz, _armX, _armY);
        /// <summary>The shower at a stage point, spraying or not.</summary>
        public void TestTouch(double sx, double sy, bool down) { _px = sx; _py = sy; _down = down; if (down) _touched = true; }
        public double TestMeter() { var c = Focus(); return c != null ? MeterOf(c) : -1; }
        /// <summary>The one ready for the shower nearest it, else the one the HUD shows (stage px).</summary>
        public (double x, double y, double s) TestCur()
        {
            Cr o = null; foreach (var c in _seat) if (c != null && c.Rinse && (o == null || Math.Abs(c.X - _px) < Math.Abs(o.X - _px))) o = c;
            o = o ?? Focus(); return o != null ? (o.X, o.Y, o.S) : (0, 0, 0);
        }
        public bool TestRinse { get { foreach (var c in _seat) if (c != null && c.Rinse) return true; return false; } }
        /// <summary>The bath's clock (s) and the water's warmth: stopped while HOW TO PLAY is up.</summary>
        public (double t, double temp) TestClock => (_t, _temp);
    }
}
