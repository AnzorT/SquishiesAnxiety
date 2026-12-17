// Bubble Scrub's game in Unity (2026-12-08, the owner's approved sketch prototypes/bubble-scrub ported: its rules, its
// look and its sounds; game.js is the reference, its names kept here). The point is each squishy's clean meter (the
// house's 'c'): how dirty each one is comes from its meter (a little mud at 80 %; mud, earwax and a messy head near 0);
// scrubbing each spot with the right tool fills it, the rinse with the shower tops it up to full, the wrong tool only
// makes them grumpy for a moment. The tub holds as many as it's built for (2026-12-13, the user: the basic tub 1, each
// dearer tub one more, to 6: Tub; the one being washed in the middle, the others soaking either side till it's their
// turn: tap one to wash it now), any more wait on the mat; each one clean shakes, shines, jumps out
// onto the towel, waves and goes. On a bath of three or more the water cools: cold, nothing washes till the hot tap
// warms it. No clock, nothing to fail. What to use is always on screen (the step under the tub, beside each tool what it
// cleans, the tool to use pulsing, the others dimmed).
// How it's drawn (OPTIMIZATION.md): everything but the HUD's few changing words is a picture cut once
// (Resources/Bath: tools/unity/bath-test/cut-art.mjs) and moved by its transform each frame: the room, the tub, the
// suds, the dirt, the drops, the rings on the water, the tools in your hand, the hose (a rope of short pieces); the
// squishies are their own rigs (RigSlot, mounted on the rig's thread a few frames apart: RigSlot.Later), playing the
// rig's own bath moves, their faces read after each step (ReadPoints: the rig's W points) so the dirt and the suds ride
// the face as it moves. Nothing is made per frame but what the sketch makes per event (a bubble, a drop: pooled pieces).
// Stage px (the sketch's 1170 x 540) map to the screen covering it; the HUD is anchored to the screen's edges.
// Differences from the sketch: no multiply blend (the dirt is drawn over the fur, a little fainter), no paw cut-outs
// over the suds, the wiped dabs are the dirt fading and shrinking as it's scrubbed, the waterline doesn't ripple.
// Pure C# (no UnityEngine): tools/unity/bath-test draws it frame by frame.
using System;
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Games.Bath
{
    public sealed class BathPlay
    {
        // ---- the host's ----
        public Action<Func<float[]>> Sound;
        public Action<string> Haptic;
        /// <summary>Everyone's bathed: the result's ready to show (Before, Meter).</summary>
        public Action Finished;
        /// <summary>A squishy's clean meter set (0..1): bathed (1), a bath left midway (what was scrubbed), or back from
        /// play muddy (the sketch's muddyUp). The house's 'c' need.</summary>
        public Action<string, double> SetMeter;
        /// <summary>The record to keep changed (who was bathed when, the tips seen).</summary>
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
        /// <summary>When each was last bathed (ms), and the tips seen: the record's.</summary>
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
        static readonly double[] TapP = { 328, 312 }, HookP = { 866, 150 };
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
        int NSoak => TubN - 1;
        double Hw => TubHw[TubN - 1];
        double Wr => Hw - 22;
        // the taps stand on the rim's left end: moved with it (the sketch's at 293)
        double TapDx => 293 - Hw;
        double TapX => TapP[0] + TapDx;
        // the thermometer (left of the taps): moved left with a wider tub's taps
        double ThX => 268 + Math.Min(0, TapDx);
        static double SeatUp(string k) => k == "bao" ? 18 : 0;
        static bool Ticklish(string k) => k == "duchess";
        static bool NoEars(string k) => k == "bao";
        static double[] EarIn(string k) => k == "mittens" ? new[] { 6.4, 13 } : k == "nibbles" ? new[] { 4.1, 5.3 } : k == "biscuit" ? new[] { 0, -14.8 } : k == "duchess" ? new[] { 7.1, 8.1 } : new[] { 5.0, 10 };
        static (double x, double y, double s) Mat(int i) => (258 - i * 58, 500 - (i % 2) * 6, 100);
        static readonly (double x, double y, double s) TowelP = (968, 510, 116), OffP = (1300, 506, 116);
        static (double x, double y, double s) SeatOf(string k) => (TubX[1], TubY - SeatUp(k) * TubK, TubS);
        (double x, double y, double s) SideOf(string k, int i)
        {
            return (Seats[TubN - 1][Math.Min(i, NSoak - 1)], TubY - SeatUp(k) * TubK, TubS);
        }
        static readonly double[][] MudPlaces = { new[] { -18.0, -3 }, new[] { 18.0, -3 }, new[] { 0.0, -15 }, new[] { -10.0, 9 }, new[] { 11.0, 9 }, new[] { -13.0, -21 }, new[] { 13.0, -21 } };

        // stage px -> screen dp (the camera: the room moved aside under the cards)
        double _cam, _camTo;
        Affine At(double x, double y) => Affine.Translate(_ox + (x + _cam) * _k, _oy + y * _k);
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
            MudSmallN = { "mudsmall-0", "mudsmall-1" }, EarN = { "ear-0", "ear-1" }, HeadN = { "head-0", "head-1" },
            MudN = { "mud-0", "mud-1", "mud-2", "mud-3" }, SprayN = { "spray-0", "spray-1", "spray-2" }, SwabN = { "swab-0", "swab-1", "swab-2", "swab-3", "swab-4" };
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

        Pc _room, _hose, _head, _tubBack, _tubFront, _taps, _mat, _towel, _gloss, _spray, _shHand, _sponge, _bottle, _stream, _swab;
        readonly Pc[] _drip = new Pc[3], _hoseO = new Pc[13], _hoseI = new Pc[13];
        readonly double[] _hoseP = new double[28];
        int _tierFor = -1, _tubFor = -1;

        void Build()
        {
            _room = NewPc("room"); _hose = NewPc("hose"); _head = NewPc("head"); _tubBack = NewPc("tub back"); _tubFront = NewPc("tub front");
            _taps = NewPc("taps"); _mat = NewPc("mat"); _towel = NewPc("towel"); _gloss = NewPc("gloss");
            _spray = NewPc("spray"); _shHand = NewPc("shower hand"); _sponge = NewPc("sponge"); _bottle = NewPc("bottle"); _stream = NewPc("stream"); _swab = NewPc("swab");
            Use(_hose, "shower"); Use(_head, "shower-head"); Use(_taps, "taps"); Use(_mat, "mat"); Use(_towel, "towel"); Use(_gloss, "gloss");
            Use(_shHand, "shower-hand"); Use(_sponge, "sponge"); Use(_bottle, "bottle"); Use(_stream, "stream");
            for (int i = 0; i < _drip.Length; i++) { _drip[i] = NewPc("drip " + i); Use(_drip[i], "dripdot"); }
            for (int i = 0; i < _hoseO.Length; i++) { _hoseO[i] = NewPc("hose edge " + i); Use(_hoseO[i], "hose-o"); _hoseI[i] = NewPc("hose " + i); Use(_hoseI[i], "hose-i"); }
            for (int i = 0; i < _spotPc.Length; i++) _spotPc[i] = NewPc("spot " + i);
            _stinkPc = NewPc("stink"); Use(_stinkPc, "stink"); _tklPc = NewPc("tickle"); Use(_tklPc, "tickle");
            for (int i = 0; i < _foamPool.Length; i++) _foamPool[i] = NewPc("foam " + i);
            for (int i = 0; i < _gelPool.Length; i++) { _gelPool[i] = NewPc("gel " + i); Use(_gelPool[i], "gel"); }
            for (int i = 0; i < _partPool.Length; i++) _partPool[i] = new Part { G = NewPc("part " + i), G2 = NewPc("part2 " + i) };
            for (int i = 0; i < _rips.Length; i++) { _rips[i] = new Rip { Far = NewPc("ring far " + i), Near = NewPc("ring near " + i) }; Use(_rips[i].Far, "ring-far"); Use(_rips[i].Near, "ring-near"); }
            // the HUD
            _back = new ScreenPiece { Id = "bs back", Svg = Sleep.SleepArt.BackOrb, W = 62, H = 66, Margin = 2 };
            _nameP = Hp("name"); _trackP = Hp("track"); _fillP = Hp("fill"); _markP = Hp("mark"); _pctP = Hp("pct"); _countP = Hp("count");
            _thTube = Hp("thermo tube"); _thWord = Hp("thermo word"); _tapGlow = Hp("tap glow"); _grabGlow = Hp("grab glow"); _guideP = Hp("guide"); _bigP = Hp("big");
            for (int i = 0; i < 3; i++) _thFill[i] = Hp("thermo fill " + i);
            for (int i = 0; i < 4; i++) { _toolP[i] = Hp("tool " + i); _labelP[i] = Hp("label " + i); }
            SetSvg(_trackP, BathArt.CleanTrack()); SetSvg(_fillP, BathArt.CleanFill()); SetSvg(_markP, BathArt.CleanMark());
            SetSvg(_thTube, BathArt.ThermoTube()); SetSvg(_tapGlow, BathArt.TapGlow()); SetSvg(_grabGlow, BathArt.GrabGlow());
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
            public string Kind, Anchor; public double Dx, Dy, R, Hp = 100, X, Y, FX, FY, Fs0, La = -1, DoneT; public bool Rel, Tickle, Placed, OnFace; public int Seed;
        }
        sealed class Cr
        {
            public string Key; public RigSlot Rig; public ScreenPiece P; public int Idx;
            public double X, Y, S = 100, Sx = 1, Sy = 1, Dx, Dy;
            public bool Shown, Wet, InTub;
            public Hop H;
            public List<Spot> Spots = new List<Spot>(); public bool Placed;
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
        void Rest(Cr c) { c.Shown = false; c.MudN = 0; c.H = null; Array.Clear(c.B, 0, c.B.Length); c.Sx = c.Sy = 1; c.Wet = false; PlayMv(c, "idle"); Pose(c); }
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
            var sc = Sc;
            foreach (var c in _all)
            {
                if (!c.Shown || c.Rig.Mounted < 0) continue;
                if (!c.NoShadow && noShadow != null) c.NoShadow = noShadow(c.Rig.Mounted);
                if (!c.HasRest) c.HasRest = rest(c.Rig.Mounted, c.Rest);
                // the one in the tub every frame; the others now and then (the mud on the ones waiting rides their nose)
                if (c == sc || !c.HasPts || (c.MudN > 0 && (_readN + c.Idx) % 6 == 0))
                    if (read(c.Rig.Mounted, c.Pts)) c.HasPts = true;
            }
        }
        int _readN;
        Cr Sc => _cur ?? _seated ?? _demoC;

        // ---- the game's state (game.js) --------------------------------------------------------------------------------------
        double _now, _t, _last = -1;   // seconds: always running / the bath's own
        int _run, _cleaned, _frame;
        string _tool = "sponge";
        Cr _cur, _seated, _demoC, _towelC;
        readonly Cr[] _soak = new Cr[5];
        readonly List<Cr> _queue = new List<Cr>(), _done = new List<Cr>();
        double _temp = 80, _tempK, _endAt, _coldSay, _shiverAt, _tickleAt, _quietAt, _splashRip, _shakeUntil, _gleamAt, _lastFling, _idleRip, _wobble, _lastRip = -9, _lastSpray = -9;
        bool _rinseNeed; double _rinse0 = 1; int _finishing;
        string _hint; double _hintUntil;
        string _react, _lastIdle = "";
        int _capN; bool _capPending;
        double _swabDirt;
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
            var kinds = new List<string> { "mud" };
            // (no ears: the ear pick's gone; 2026-12-15, the user)
            if (dirt >= 0.62) kinds.Add("head");
            int n = (int)Clamp(Math.Round(dirt * 6), kinds.Count, 6);
            var want = new List<string>(kinds);
            while (want.Count < n) want.Add(kinds[(int)(Rnd() * kinds.Count)]);
            var o = new List<Spot>();
            int ears = 0, heads = 0, muds = 0;
            foreach (var k0 in want)
            {
                string k = k0;
                if (k == "ear" && ears >= 2) k = "mud";
                if (k == "head" && heads >= 1) k = "mud";
                if (k == "mud" && muds >= MudPlaces.Length) continue;
                if (k == "ear") ears++; else if (k == "head") heads++; else muds++;
                o.Add(new Spot { Kind = k, R = TubK * (k == "ear" ? 12 : k == "head" ? 19 : 14 + dirt * 6 + Rnd() * 3), Seed = 1 + (int)(Rnd() * 9999) });
            }
            if (Ticklish(c.Key)) { var m = o.Find(s => s.Kind == "mud") ?? (o.Count > 0 ? o[0] : null); if (m != null) m.Tickle = true; }
            c.Placed = false;
            return o;
        }
        // where each spot sits (once its rig's points are known): mud round the nose (not over the eyes; a face low on its
        // body keeps off its chin and its paws), earwax in its ears, the messy head up from the nose by its own height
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
            var ein = EarIn(c.Key); int earN = 0;
            if (c.HasRest) c.D = Clamp(ny - c.Rest[1], 24, 56);
            foreach (var s in c.Spots)
            {
                if (s.Kind == "ear") { s.Anchor = earN++ == 0 ? "earL" : "earR"; s.Dx = s.Anchor == "earL" ? ein[0] : -ein[0]; s.Dy = ein[1]; s.OnFace = false; continue; }
                s.OnFace = true; s.Anchor = "nose";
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
        /// <summary>A bath: the picked ones, dirtiest first; up to three of them into the tub, the rest on the mat.</summary>
        public void Begin(IList<string> keys)
        {
            _run++;
            Squad.Clear(); Squad.AddRange(keys);
            _tempK = keys.Count >= 3 ? 0.18 + 0.15 * (keys.Count - 3) : 0;
            Mode = "play"; _seed = 7 + (int)(Clock() % 100000);
            _t = 0; _temp = 82; _cleaned = 0; _endAt = 0; _coldSay = 0; _tool = "sponge"; _hint = null; _tip = null; _tipQ.Clear();
            foreach (var c in _all) Rest(c);
            _demoC = null; _seated = null; _done.Clear(); Array.Clear(_soak, 0, _soak.Length); _cur = null; _towelC = null; _react = null;
            ClearFx(); Before.Clear(); _later.Clear(); _finishing = 0; _rinseNeed = false;
            _queue.Clear();
            var order = new List<string>(keys); order.Sort((a, b) => MeterOfKey(a).CompareTo(MeterOfKey(b)));
            for (int j = 0; j < order.Count; j++)
            {
                var c = Creature(order[j]); Before[c.Key] = MeterOfKey(c.Key);
                c.Shown = true; c.Spots = NewSpots(c); Put(c, Mat(j), false); Face(c, frown: 0.25, smile: -0.2); DressMud(c);
                _queue.Add(c);
            }
            _camTo = 0;
            Big("BATH TIME!", 1.2, "#ffffff"); Next(); After(0.7, FillSides);
        }

        void Next()
        {
            _cur = null; _rinseNeed = false; _finishing = 0; _hint = null; _swabDirt = 0; _react = null;
            if (_tool == "rinse") _tool = "sponge";
            int i = -1; for (int j = 0; j < NSoak; j++) if (_soak[j] != null) { i = j; break; }
            if (i >= 0) { var c = _soak[i]; _soak[i] = null; ToMiddle(c, true); After(0.52, FillSides); return; }
            if (_queue.Count == 0) return;
            var n = _queue[0]; _queue.RemoveAt(0); ToMiddle(n, false); Restack();
        }

        void ToMiddle(Cr c, bool fromSide)
        {
            int r = _run; PlayMv(c, "idle");
            DoHop(c, SeatOf(c.Key), fromSide ? 0.52 : 0.64, () =>
            {
                if (r != _run) return;
                _cur = c; _seated = null; _quietAt = _now; Face(c, frown: 0.3, smile: -0.25); TipsFor(c);
                if (c.Spots.TrueForAll(s => s.Hp <= 0)) { _rinseNeed = true; _rinse0 = 1; }
            }, 0, water: true, h: fromSide ? 100 : 190, crouch: fromSide ? 0.14 : 0.2, land: () =>
            {
                if (r != _run) return;
                c.MudN = 0; _seated = c; BuildSpots(c); Snd(BathSounds.PlopF); Snd(BathSounds.SplashF); Splash(c.X, 334, fromSide ? 10 : 18); Crown(c); Ripple(c.X, 1, true);
                After(0.22, () => Ripple(c.X, 0.7, true)); Face(c, wide: 0.7, open: 0.4);
            });
        }

        void FillSides()
        {
            int r = _run, n = 0;
            for (int i = 0; i < NSoak; i++)
            {
                if (_soak[i] != null || _queue.Count == 0) continue;
                var c = _queue[0]; _queue.RemoveAt(0); _soak[i] = c; PlayMv(c, "idle"); c.NextMv = _now + 2 + Rnd() * 3;
                int side = i;
                After(n++ * 0.38, () => DoHop(c, SideOf(c.Key, side), 0.64, null, 0, water: true, h: 170, crouch: 0.2, land: () =>
                {
                    if (r != _run) return;
                    Snd(BathSounds.PlopF); Splash(c.X, 334, 10); Ripple(c.X, 0.8, true); Face(c, wide: 0.5, open: 0.3);
                }));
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

        /// <summary>A tap on one soaking at the side: it's washed now (the one in the middle takes its seat).</summary>
        void SwapIn(int i)
        {
            var a = _cur; var b = _soak[i]; int r = _run;
            if (a == null || b == null || _finishing > 0 || _endAt > 0 || a.H != null || b.H != null) return;
            _cur = null; _seated = null; _hint = null; _react = null; _rinseNeed = false; _tip = null;
            ClearFace();
            _soak[i] = a; DressMud(a); PlayMv(a, "idle"); Face(a, smile: 0.3); a.NextMv = _now + 3;
            DoHop(a, SideOf(a.Key, i), 0.56, null, 0, water: true, h: 120, crouch: 0.14, land: () => { if (r == _run) Ripple(a.X, 0.8, true); });
            ToMiddle(b, true); Snd(BathSounds.TapF);
        }

        void DressMud(Cr c)
        {
            int n = 0;
            foreach (var s in c.Spots) if (s.Hp > 0 && n < 3) c.MudSeed[n++] = s.Seed;
            c.MudN = n;
        }

        void BuildSpots(Cr c)
        {
            _capN = 0;
            foreach (var s in c.Spots) { s.Placed = false; s.La = -1; }
            c.Placed = false;
        }
        void ClearFace() { ClearFoam(); ClearGel(); }

        void End()
        {
            if (_endAt > 0) return;
            _endAt = _t + 0.9; _tip = null; _tipQ.Clear();
            Big("ALL CLEAN!", 1.4, "#9fe0f8"); Snd(BathSounds.CleanF);
        }

        /// <summary>The one in the tub's clean meter now (from where it started to 90 % as its spots go, the rinse the rest).</summary>
        double MeterOf(Cr c)
        {
            if (c == null) return 0;
            if (_finishing > 0) return 1;
            if (_rinseNeed) return Lerp(0.9, 1, Clamp(1 - FoamLeft() / _rinse0, 0, 1));
            double prog = 1;
            if (c.Spots.Count > 0) { double sum = 0; foreach (var s in c.Spots) sum += 100 - s.Hp; prog = sum / (c.Spots.Count * 100); }
            return Lerp(1 - c.Dirt, 0.9, prog);
        }

        // ---- the tips (game.js: each the first time its moment comes) ----------------------------------------------------
        sealed class TipS { public string K; public double T0, Until; }
        TipS _tip; readonly List<string> _tipQ = new List<string>();
        const string TickleTip = "is ticklish! Scrub her pink spot slowly.";
        void TipOnce(string k) { if (Seen.Contains(k) || (_tip != null && _tip.K == k) || _tipQ.Contains(k)) return; _tipQ.Add(k); }
        void TipsFor(Cr c) { if (Ticklish(c.Key)) TipOnce("tickle"); }
        void TipDone(string k, double after = 0.6) { if (_tip != null && _tip.K == k) _tip.Until = Math.Min(_tip.Until, _t + after); }
        bool TipFits(string k) => k == "tickle" && _cur != null && _cur.Spots.Exists(s => s.Tickle && s.Hp > 0);
        void StepTip()
        {
            if (_tip != null && _t > _tip.Until) { Seen.Add(_tip.K); Keep?.Invoke(); _tip = null; }
            while (_tip == null && _tipQ.Count > 0 && _cur != null && _endAt <= 0) { var k = _tipQ[0]; _tipQ.RemoveAt(0); if (!Seen.Contains(k) && TipFits(k)) _tip = new TipS { K = k, T0 = _t, Until = _t + 9 }; }
        }
        string HintTool()
        {
            if (Mode != "play") return null;
            if (_rinseNeed && _tool != "rinse") return "rinse";
            if (_hint != null && _t < _hintUntil && _tool != _hint) return _hint;
            var j = Job(); return j.tool != null && j.tool != _tool ? j.tool : null;
        }
        // the step to do now: the dirt the tool in your hand cleans, while there's any, else the first kind left; the rinse
        (string kind, string tool) Job()
        {
            var c = _cur ?? _seated; if (Mode != "play" || c == null || _finishing > 0 || _endAt > 0) return (null, null);
            if (_rinseNeed) return ("foam", "rinse");
            int ti = BathArt.ToolIndex(_tool);
            if (ti >= 0 && ti < 3 && Left(c, BathArt.ToolKind[ti])) return (BathArt.ToolKind[ti], _tool);
            foreach (var k in new[] { "mud", "ear", "head" }) if (Left(c, k)) return (k, ToolOf(k));
            return (null, null);
        }
        static bool Left(Cr c, string k) { foreach (var s in c.Spots) if (s.Kind == k && s.Hp > 0) return true; return false; }
        static string ToolOf(string kind) => kind == "mud" ? "sponge" : kind == "head" ? "shampoo" : kind == "ear" ? "swab" : "rinse";
        bool IdleTool(int i)
        {
            var c = _cur ?? _seated; if (c == null || _finishing > 0) return false;
            if (i == 3) return !_rinseNeed;
            return !Left(c, BathArt.ToolKind[i]);
        }

        // ---- your finger (stage px) ------------------------------------------------------------------------------------------
        bool _down, _over; double _px, _py, _lx, _ly, _rubbed, _speed, _wrongRub, _touchT0, _strokeX, _strokePh, _scrubbing, _lastSqueeze = -9;
        bool _touchWrong, _touchCleaned, _onBody, _squeezing; int _squeezeN;
        string _press;

        /// <summary>A touch on the game (screen dp): "back" on the back orb (the host leaves on its release).</summary>
        public string Down(float x, float y)
        {
            _press = null;
            if (Mode != "play") return null;
            if (ShowHud && OnBack(x, y)) { _press = "back"; return "back"; }
            for (int i = 0; i < 4; i++) if (OnTool(i, x, y)) { _press = "tool"; Pick(BathArt.ToolId[i]); return "tool"; }
            ToStage(x, y); _lx = _px; _ly = _py; _speed = 0; _down = true; _over = true; _touchWrong = false; _touchCleaned = false; _wrongRub = 0; _touchT0 = _t;
            // the hot tap (or its thermometer) warms the water
            if (_tempK > 0 && (Hyp(_px - TapX, _py - TapP[1]) < 46 || (Math.Abs(_px - ThX) < 24 && _py > 172 && _py < 340)))
            { _temp = Math.Min(100, _temp + 38); Snd(BathSounds.WarmF); Pop("warmer!", TapX, 262, 22, "#ffb08a"); Steam(TapX, 296); _down = false; return "tap"; }
            // one soaking at the side: washed now (not through the one in the middle, who's in front)
            bool onMid = _cur != null && Hyp(_px - _cur.X, (_py - (_cur.Y - 0.55 * _cur.S)) * 1.25) < _cur.S * 0.42;
            if (!onMid) for (int i = 0; i < NSoak; i++) { var c = _soak[i]; if (c != null && c.H == null && Hyp(_px - c.X, (_py - (c.Y - 0.55 * c.S)) * 1.2) < c.S * 0.45) { SwapIn(i); _down = false; return "swap"; } }
            // the shower on its hook: take it
            if (_tool != "rinse" && (Hyp(_px - HookP[0], _py - HookP[1]) < 50 || (_px > 828 && _px < 902 && _py > 150 && _py < 300))) Pick("rinse");
            return null;
        }
        public void Move(float x, float y) { if (_press == "back" || _press == "tool") return; ToStage(x, y); _over = true; }
        /// <summary>The touch let go: true when it was the back orb's (released on it).</summary>
        public bool Up(float x, float y)
        {
            var pr = _press; _press = null; _down = false;
            return pr == "back" && OnBack(x, y);
        }
        void ToStage(float x, float y) { _px = (x - _ox) / _k - _cam; _py = (y - _oy) / _k; }
        bool OnBack(float x, float y) { var b = Hud(19, 17); return x >= b.E && x <= b.E + 62 * _kh && y >= b.F && y <= b.F + 66 * _kh; }
        bool OnTool(int i, float x, float y) { if (i == EarTool) return false; var b = Hud(1104, ToolY(i)); return Hyp(x - b.E, y - b.F) < 36 * _kh; }
        /// <summary>The ear pick's slot: not shown nor touched (2026-12-15, the user: "we don't have it anymore"); the other
        /// three tools down the right, centred where the four were.</summary>
        const int EarTool = 2;
        static double ToolY(int i) => 132 + 43 + (i < EarTool ? i : i - 1) * 86;
        static double Hyp(double a, double b) => Math.Sqrt(a * a + b * b);

        void Pick(string id)
        {
            if (_tool == id) return;
            _tool = id; Snd(BathSounds.TapF);
            // (the water on a touch screen: over the one in the tub at once, its hose behind the head)
            var c = _cur ?? _seated; if (id == "rinse" && c != null) { _px = c.X + 10; _py = c.Y - c.S * 1.05; }
        }

        void Rub(double dt)
        {
            double vx = _px - _lx, d = Hyp(_px - _lx, _py - _ly); _lx = _px; _ly = _py; _speed = Lerp(_speed, d / Math.Max(dt, 0.001), 0.3); _squeezing = false;
            _strokeX = Lerp(_strokeX, _down ? Clamp(vx / Math.Max(dt, 0.001) / 700, -1, 1) : 0, 0.2);
            _onBody = _cur != null && Hyp(_px - _cur.X, (_py - (_cur.Y - 0.55 * _cur.S)) * 1.25) < _cur.S * 0.42;
            if (!_down || _cur == null || _finishing > 0 || _endAt > 0) return;
            var c = _cur;
            // cold water: no washing at all till it's warmed up at the hot tap
            if (_tempK > 0 && _temp < 35)
            {
                if (_t > _coldSay && (_onBody || _tool == "rinse")) { _coldSay = _t + 2; Snd(BathSounds.ShiverF); Face(c, wide: 0.6, frown: 0.5); Pop("Too cold! Warm it up first!", c.X, 150, 26, "#bfe9fa"); }
                return;
            }
            if (_tool == "rinse") { RinseStep(d); return; }
            // the shampoo: the first moment of each touch squeezes some out; holding still keeps squeezing, slower
            _squeezing = _tool == "shampoo" && _onBody && (_t - _touchT0 < 0.5 || d < 1.5);
            if (_squeezing && _t - _lastSqueeze > (_t - _touchT0 < 0.5 ? 0.1 : 0.3)) Squeeze();
            if (_tool == "shampoo" && d > 0) foreach (var q in _gel) if (q.Landed && q.Gone <= 0) { GelPos(q, out var gx, out var gy); if (Hyp(gx - _px, gy - _py) < 28 + q.R) { q.Hp -= d * 2.2; if (q.Hp <= 0) Lather(q); } }
            if (!_onBody || d <= 0) return;
            // it leans into the scrub
            _scrubbing = 0.18; _strokePh += d * 0.07; if (_t - _lastRip > 0.5) { _lastRip = _t; Ripple(c.X + (_px - c.X) * 0.4, 0.45); }
            // the spot under the finger: the nearest this tool cleans, else the nearest
            Spot hit = null, near = null; double hd = 1e9, nd = 1e9;
            foreach (var s in c.Spots)
            {
                if (s.Hp <= 0 || !s.Placed) continue;
                double dd = Hyp(_px - s.X, _py - s.Y); if (dd >= s.R * 1.25 + 10) continue;
                if (ToolOf(s.Kind) == _tool && dd < hd) { hit = s; hd = dd; }
                if (dd < nd) { near = s; nd = dd; }
            }
            if (hit == null) hit = near;
            if (hit != null && ToolOf(hit.Kind) != _tool)
            {
                // the wrong tool on a spot: grumpy (once a touch, after a real rub on it), and the right one pulses
                _wrongRub += d;
                if (!_touchWrong && !_touchCleaned && _wrongRub > 34)
                {
                    _touchWrong = true; Snd(BathSounds.GrumpF); Face(c, frown: 0.9, smile: -0.8); _wobble = 0.5;
                    string want = ToolOf(hit.Kind); _hint = want; _hintUntil = _t + 3.5;
                    Pop("Try the " + (want == "swab" ? "ear pick" : want == "rinse" ? "water" : want) + "!", hit.X, hit.Y - 44, 24, "#ffe27a");
                    var cc = c; After(0.9, () => { if (_cur == cc) Face(cc, frown: 0.2, close: 0.6, smile: 0.5); });
                    Haptic?.Invoke("error");
                }
                return;
            }
            if (hit != null && hit.Tickle && _speed > 520)
            {
                // the ticklish spot rubbed too fast: a splash
                if (_t > _tickleAt)
                {
                    _tickleAt = _t + 1.6; Snd(BathSounds.GiggleF); After(0.12, () => Snd(BathSounds.SplashF)); PlayMv(c, "bath_splash", true); Splash(c.X, 330, 16); Crown(c); Ripple(c.X, 1, true);
                    hit.Hp = Math.Min(100, hit.Hp + 25); Pop("Ticklish! Slower…", hit.X, hit.Y - 46, 24, "#ffd6e4");
                    var cc = c; After(1.4, () => { if (_cur == cc && cc.Mv == "bath_splash") PlayMv(cc, "idle"); });
                }
                return;
            }
            _rubbed += d; if (_tool != "swab") AddFoam(_px, _py, d, _tool == "shampoo");
            if (_rubbed > 46) { _rubbed = 0; Snd(Rnd() < 0.5 ? BathSounds.SqueakF : BathSounds.ScrubF); }
            if (hit == null) return;
            if (hit.Tickle && _t > _tickleAt - 1) { if (Rnd() < 0.04) Snd(BathSounds.GiggleF); _wobble = Math.Max(_wobble, 0.12); }
            hit.Hp -= d * 0.36;
            if (hit.Kind == "head") { int want = (int)Math.Round((1 - Math.Max(0, hit.Hp) / 100) * 15); while (_capN < want) CapBubble(hit, _capN++); }
            if (hit.Kind == "ear") { _swabDirt = Math.Min(1, _swabDirt + d * 0.006); if (Rnd() < Math.Min(0.5, d / 30)) Wax(hit.X, hit.Y, Math.Sign(hit.X - c.X) == 0 ? 1 : Math.Sign(hit.X - c.X)); }
            Face(c, close: 0.65, smile: 0.55, hap: 0.3);
            if (hit.Hp <= 0)
            {
                hit.Hp = 0; _touchCleaned = true;
                Snd(BathSounds.CleanF); Sparkle(hit.X, hit.Y, 6); Haptic?.Invoke("light");
                TipDone(hit.Kind); if (hit.Tickle) TipDone("tickle");
                if (hit.Kind == "ear") After(0.15, () => Snd(BathSounds.GiggleF));
                hit.DoneT = _t;
                if (hit.Kind == "head") foreach (var q in _gel) if (q.Gone <= 0 && q.Landed) Lather(q);
                if (!Left(c, hit.Kind)) _react = hit.Kind == "ear" ? "bath_ears" : hit.Kind == "head" ? "bath_shampoo" : "bath_face";
                if (c.Spots.TrueForAll(s => s.Hp <= 0)) { _rinseNeed = true; _rinse0 = Math.Max(1, FoamLeft()); Pop("Now rinse!", c.X, 120, 32, "#9fe0f8"); }
            }
        }

        // the shower's spray: a cone under its head washes the suds it reaches; where it hits the water it rings
        bool InSpray(double x, double y) { double dy = y - _py; return dy > -12 && dy < 130 && Math.Abs(x - _px) < 22 + dy * 0.42; }
        void RinseStep(double d)
        {
            if (Rnd() < 0.15) Snd(BathSounds.RinseF);
            foreach (var f in _foam) if (f.Gone <= 0 && f.HasFace) { FromFace(f.C, f.FX, f.FY, out var fx, out var fy); if (InSpray(fx, fy)) f.Gone = _t; }
            foreach (var q in _gel) if (q.Gone <= 0) { GelPos(q, out var gx, out var gy); if (InSpray(gx, gy)) q.Gone = _t; }
            if (_cur != null && _onBody && _t - _lastSpray > 0.05) { _lastSpray = _t; double hx = _px + (Rnd() - 0.5) * 50, hy = _py + 70 + Rnd() * 30; AddPart(PDrop, hx, hy, (hx - _px) * 4 + (Rnd() - 0.5) * 80, -140 - Rnd() * 120, 0.55, 3.5); }
            if (_py + 110 > 334 && Math.Abs(_px - 585) < Wr - 21 && _t - _lastRip > 0.3) { _lastRip = _t; Ripple(_px, 0.6); }
            if (_cur != null && _rinseNeed && FoamLeft() < 10 && _finishing == 0) Finish();
        }

        // squeaky clean: the last suds slide off, a wet-dog shake, a shine across its fur; then out of the tub
        void Finish()
        {
            var c = _cur; int r = _run; _finishing = 1; _rinseNeed = false; _cleaned++; _hint = null; _react = null;
            foreach (var f in _foam) if (f.Gone <= 0) f.Gone = _t;
            foreach (var q in _gel) if (q.Gone <= 0) q.Gone = _t;
            PlayMv(c, "bath_shake", true); Face(c, smile: 0.8, hap: 0.6); Snd(BathSounds.SplashF); _shakeUntil = _t + 1.5; _gleamAt = _t + 1.45; Sparkle(c.X, c.Y - 0.6 * c.S, 10);
            Pop("SQUEAKY CLEAN!", c.X, 110, 32, "#9fe0f8"); Haptic?.Invoke("success");
            Meter[c.Key] = 1; SetMeter?.Invoke(c.Key, 1); Washed[c.Key] = Clock(); Keep?.Invoke();
            After(2.15, () => { if (_cur == c) Leave(c); });
        }
        // out of the tub: a jump out of the water, dripping, onto the towel, a wave goodbye, and off to the right
        void Leave(Cr c)
        {
            int r = _run; ClearFace(); _cur = null; _seated = null; _done.Add(c);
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
            After(0.52, () => { if (_cur == null) Next(); });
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

        // ---- its own moves in the tub (game.js stepMoves, scrubPose) ----------------------------------------------------------
        static readonly string[] IdleMoves = { "bath_soak", "bath_splash", "bath_bubbles", "bath_duck" };
        static readonly string[] SoakMoves = { "bath_soak", "bath_duck", "bath_bubbles", "bath_soak" };
        void StepMoves(Cr c)
        {
            if (c.Mv != null && _now >= c.MvEnd) { c.Mv = null; _quietAt = _now; }
            if (c.H != null || (_finishing > 0 && c == _cur)) return;
            if (_down && Mode == "play") { if (c.Mv != null && !c.Keep) PlayMv(c, "idle"); _quietAt = _now; return; }
            if (c.Mv != null) { if (c.Mv == "bath_splash" && _now > _splashRip) { _splashRip = _now + 0.5; Ripple(c.X, 0.7); Splash(c.X, 336, 4); } return; }
            if (_react != null && _now - _quietAt > 0.35) { PlayMv(c, _react); _react = null; return; }
            if (_now - _quietAt > (Mode == "play" ? 2.6 : 1.4)) { string m; do { m = IdleMoves[(int)(Rnd() * IdleMoves.Length)]; } while (m == _lastIdle); _lastIdle = m; PlayMv(c, m); }
        }
        void ScrubPose(Cr c, double dt)
        {
            bool on = _scrubbing > 0 && c == _cur; double k = 1 - Math.Exp(-dt * (on ? 10 : 5)), side = on ? Clamp((_px - c.X) / (c.S * 0.3), -1, 1) : 0;
            c.B[CTilt] = Lerp(c.B[CTilt], on ? side * 6 + _strokeX * 4 : 0, k);
            c.B[CLean] = Lerp(c.B[CLean], on ? _strokeX * 1.6 : 0, k);
            if (c.H == null) c.B[CSq] = Lerp(c.B[CSq], on ? 0.03 + 0.04 * Math.Abs(Math.Sin(_strokePh)) : 0, k);
            _scrubbing = Math.Max(0, _scrubbing - dt);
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

        // the spots, stuck to the squishy's own nose and ears
        void StepSpots(Cr sc)
        {
            if (sc.Spots.Count == 0) return;
            if (!sc.Placed) { if (!sc.HasPts && _frame - _waitPts < 20) return; PlaceSpots(sc); }
            foreach (var s in sc.Spots)
            {
                if (!s.Placed)
                {
                    s.Placed = true;
                    if (s.OnFace)
                    {
                        Pt(sc, BathRigPoints.Nose, out var nx, out var ny); if (!Fin(nx) || !sc.HasPts) { nx = 50; ny = 52; }
                        double bx = nx + s.Dx, by = ny + (s.Rel ? s.Dy * sc.D : s.Dy);
                        double X, Y; ToFace(sc, SxOf(sc, bx), SyOf(sc, by), out X, out Y);
                        s.FX = X; s.FY = Y; s.Fs0 = FaceScale(sc);
                    }
                }
                if (s.OnFace) FromFace(sc, s.FX, s.FY, out s.X, out s.Y);
                else
                {
                    int pi = s.Anchor == "earL" ? BathRigPoints.EarL : BathRigPoints.EarR;
                    if (!Pt(sc, pi, out var ex, out var ey)) { ex = s.Anchor == "earL" ? 27 : 73; ey = 14; }
                    s.X = SxOf(sc, ex + s.Dx); s.Y = SyOf(sc, ey + s.Dy);
                }
            }
        }
        int _waitPts;

        // ---- suds, gel, particles, words ---------------------------------------------------------------------------------------
        sealed class Foam { public Cr C; public double X, Y, R, Born, Gone, FX, FY, S0, Ph; public bool HasFace, Pink, Popped; public Pc G; }
        readonly List<Foam> _foam = new List<Foam>(80);
        readonly Pc[] _foamPool = new Pc[72];
        readonly Stack<Pc> _foamFree = new Stack<Pc>();
        int FoamLeft() { int n = 0; foreach (var f in _foam) if (f.Gone <= 0) n++; return n; }
        void ClearFoam() { foreach (var f in _foam) _foamFree.Push(f.G); _foam.Clear(); }
        Foam FoamAt(double x, double y, double r, bool pink)
        {
            if (_foam.Count >= _foamPool.Length) return null;
            if (_foamFree.Count == 0 && _foamUsed < _foamPool.Length) _foamFree.Push(_foamPool[_foamUsed++]);
            if (_foamFree.Count == 0) return null;
            var f = new Foam { X = x, Y = y, R = r, Born = _t, C = _cur ?? _demoC, Pink = pink, Ph = Rnd() * 6.28, G = _foamFree.Pop() };
            Use(f.G, (pink ? FoamP : FoamW)[(int)(Rnd() * 4) & 3]);
            if (f.C != null && f.C.HasFace || (f.C != null && f.C.HasPts)) { ToFace(f.C, x, y, out f.FX, out f.FY); f.S0 = FaceScale(f.C); f.HasFace = true; }
            _foam.Add(f); if (Rnd() < 0.25) Snd(BathSounds.FizzF);
            return f;
        }
        int _foamUsed;
        void AddFoam(double x, double y, double d, bool pink)
        {
            if (Rnd() > Math.Min(1, d / 14)) return;
            FoamAt(x + (Rnd() - 0.5) * 30, y + (Rnd() - 0.5) * 20, 5 + Rnd() * 8, pink);
        }
        // the shampoo's foam cap: pink lather piling up over the head, a row round its top, then a second on top
        void CapBubble(Spot s, int i)
        {
            int row = i < 9 ? 0 : 1, j = row == 1 ? i - 9 : i, n = row == 1 ? 6 : 9;
            double a = ((double)j / (n - 1) - 0.5) * (row == 1 ? 1.7 : 2.5) + (Rnd() - 0.5) * 0.15, R = s.R * (row == 1 ? 1.15 : 0.95);
            FoamAt(s.X + Math.Sin(a) * R * 1.25, s.Y - Math.Cos(a) * R * 0.85 - (row == 1 ? 12 : 2), (row == 1 ? 7 : 8.5) + Rnd() * 4, true);
        }

        sealed class Gel { public Cr C; public double X, Y, X0, Y0, Y1, T, Fall = 0.2, R, Hp = 100, Lt, Slide, DripL, Gone, FX, FY, S0; public bool Landed; public Pc G; }
        readonly List<Gel> _gel = new List<Gel>(16);
        readonly Pc[] _gelPool = new Pc[16];
        void ClearGel() => _gel.Clear();
        Pc FreeGel() { foreach (var p in _gelPool) { bool used = false; foreach (var q in _gel) if (q.G == p) { used = true; break; } if (!used) return p; } return null; }
        void Squeeze()
        {
            int alive = 0; foreach (var q0 in _gel) if (q0.Gone <= 0) alive++;
            if (alive > 14) return;
            var g = FreeGel(); if (g == null) return;
            double r = 7 + Rnd() * 3.5, x = _px + (Rnd() - 0.5) * 14;
            _gel.Add(new Gel { C = _cur, X = x, Y = _py - 40, X0 = x, Y0 = _py - 40, Y1 = _py + (Rnd() - 0.5) * 10, R = r, DripL = 10 + Rnd() * 16, G = g });
            _lastSqueeze = _t;
            if (_squeezeN++ % 2 == 0) Snd(BathSounds.SquirtF);
        }
        void GelPos(Gel q, out double x, out double y)
        {
            if (!q.Landed || _cur == null || q.C != _cur) { x = q.X; y = q.Y; return; }
            FromFace(_cur, q.FX, q.FY + q.Slide / Math.Max(q.S0, 1e-6), out x, out y);
        }
        void Lather(Gel q)
        {
            if (q.Gone > 0) return;
            q.Gone = _t; GelPos(q, out var x, out var y);
            for (int j = 0; j < 4; j++) FoamAt(x + (Rnd() - 0.5) * 18, y + (Rnd() - 0.5) * 12, 5 + Rnd() * 5, true);
        }
        void StepGel(double dt, Cr sc)
        {
            for (int i = _gel.Count - 1; i >= 0; i--)
            {
                var q = _gel[i]; q.T += dt;
                if (q.C != sc) { _gel.RemoveAt(i); continue; }
                if (!q.Landed)
                {
                    double u = Clamp(q.T / q.Fall, 0, 1); q.Y = Lerp(q.Y0, q.Y1, u * u);
                    if (u >= 1 && sc != null) { q.Landed = true; q.Lt = _t; ToFace(sc, q.X, q.Y, out q.FX, out q.FY); q.S0 = FaceScale(sc); }
                }
                else q.Slide = q.DripL * Ease(Clamp((_t - q.Lt) / 1.8, 0, 1));
                if (q.Landed && q.Gone <= 0 && _t - q.Lt > 4.5) Lather(q);
                if (q.Gone > 0 && _t - q.Gone >= 0.3) _gel.RemoveAt(i);
            }
        }

        // particles: sparkles, drops, wax, steam, the suds' pops, the splash's two sheets (pooled pieces)
        const int PSpark = 0, PDrop = 1, PWax = 2, PSteam = 3, PPop = 4, PCrown = 5;
        sealed class Part { public int Kind; public bool On, Grav; public double X, Y, Vx, Vy, T, Life, R, W; public Pc G, G2; public float[] Clip; }
        readonly Part[] _partPool = new Part[56];
        void AddPart(int kind, double x, double y, double vx, double vy, double life, double r, bool grav = false, double w = 0)
        {
            Part p = null; foreach (var q in _partPool) if (!q.On) { p = q; break; }
            if (p == null) return;
            p.On = true; p.Kind = kind; p.X = x; p.Y = y; p.Vx = vx; p.Vy = vy; p.T = 0; p.Life = life; p.R = r; p.Grav = grav; p.W = w;
            p.G.P.Clip = null; p.G2.P.Clip = null;   // (a crown's cut, not a drop's)
            Use(p.G, kind == PSpark ? "spark" : kind == PDrop ? "drop" : kind == PWax ? "wax" : kind == PSteam ? "steam" : kind == PPop ? "pop" : "crown");
            if (kind == PCrown) Use(p.G2, "crown");
        }
        void Wax(double x, double y, int dir) { for (int i = 0; i < 2; i++) AddPart(PWax, x + (Rnd() - 0.5) * 8, y + (Rnd() - 0.5) * 6, dir * (50 + Rnd() * 90), -70 - Rnd() * 90, 0.8, 2.6 + Rnd() * 2); }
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
                p.T += dt; if (p.T > p.Life) { p.On = false; continue; }
                p.Vy += (p.Kind == PDrop ? (p.Grav ? 900 : 500) : p.Kind == PWax ? 650 : p.Kind == PSpark ? 300 : p.Kind == PSteam ? -10 : 0) * dt; p.X += p.Vx * dt; p.Y += p.Vy * dt;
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
            if (Mode == "play" && _cur != null && _finishing == 0)
            {
                double v = Math.Max(MeterOfKey(_cur.Key), MeterOf(_cur));
                if (v > MeterOfKey(_cur.Key) + 0.004) { Meter[_cur.Key] = v; SetMeter?.Invoke(_cur.Key, v); }
            }
            _run++; Mode = "home"; _cur = null; _seated = null; Array.Clear(_soak, 0, _soak.Length); _queue.Clear(); _endAt = 0; _tip = null; _tipQ.Clear();
            _towelC = null; _react = null; _finishing = 0; _shakeUntil = 0; _gleamAt = 0; _later.Clear(); ClearFx();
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
            BuildSpots(d); _demoC = d; Face(d, close: 0.65, smile: 0.55); _capPending = true; _waitPts = _frame;
        }
        void DemoCap(Cr c)
        {
            _capPending = false;
            Pt(c, BathRigPoints.Nose, out var bx, out var by); if (!c.HasPts || !Fin(bx)) { bx = 50; by = 52; }
            double nx = SxOf(c, bx), ny = SyOf(c, by), up = c.D * c.S / 100;
            for (int i = 0; i < 24; i++) { double a = i / 24.0 * Math.PI * 2; FoamAt(nx + 12 * TubK + Math.Cos(a) * 40 * TubK, ny - 0.82 * up + Math.Sin(a) * 14 * TubK, 5 + Rnd() * 8, false); }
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
                if (_tempK > 0 && _endAt <= 0)
                {
                    _temp = Math.Max(0, _temp - dt * 2.6 * _tempK);
                    if (_cur != null && _temp < 35 && _t > _shiverAt) { _shiverAt = _t + 4; Snd(BathSounds.ShiverF); Face(_cur, wide: 0.6, frown: 0.4); Pop("Brrr!", _cur.X + 130, 200, 24, "#bfe9fa"); }
                }
                Rub(dt); StepTip();
                // the ones soaking at the side play now and then
                foreach (var c in _soak) if (c != null && c.H == null) { if (c.Mv != null && _now >= c.MvEnd) c.Mv = null; if (c.Mv == null && _now > c.NextMv) { PlayMv(c, SoakMoves[(int)(Rnd() * SoakMoves.Length)]); c.NextMv = _now + 7 + Rnd() * 5; } }
            }
            foreach (var c in _all) if (c.Shown && c.H != null) StepHop(c, dt);
            var sc = Sc;
            if (sc != null && sc.H == null && sc.Shown) StepMoves(sc);
            _wobble = Math.Max(0, _wobble - dt);
            bool cold = Mode == "play" && _tempK > 0 && _temp < 35;
            foreach (var c in _all)
            {
                if (!c.Shown) continue;
                double dx = 0, dy = 0;
                if (c.Wet && c.H == null) dy = Math.Sin(_now * 1.7 + (c == sc ? 0 : c.X * 0.01)) * 2.4;
                if (c != sc && cold && c.Wet && c.H == null) dx = Math.Sin(_t * 70 + c.X) * 1.5;
                if (c == sc) { ScrubPose(c, dt); if (cold && c == _cur) dx = Math.Sin(_t * 70) * 2; if (_wobble > 0 && c == _cur) dx += Math.Sin(_t * 40) * 6 * _wobble; }
                c.Dx = dx; c.Dy = dy;
                Pose(c);
            }
            // squeaky clean: the shake throws the water off it
            if (_cur != null && _finishing > 0 && Mode == "play" && _t < _shakeUntil && _t - _lastFling > 0.06) { _lastFling = _t; Fling(_cur); if (Rnd() < 0.3) Ripple(_cur.X + (Rnd() - 0.5) * 80, 0.6); }
            // little rings round the ones in the water now and then
            if (_now > _idleRip) { _idleRip = _now + 2.6; foreach (var c in _all) if (c.Wet && c.H == null && c.Shown) Ripple(c.X, 0.3); }
            if (sc != null) { FaceFrame(sc); StepSpots(sc); if (_capPending && sc == _demoC && (sc.HasPts || _frame - _waitPts > 20)) DemoCap(sc); }
            // the suds: each swells in and wobbles; rinsed, it slides down the fur, shrinks and pops
            for (int i = _foam.Count - 1; i >= 0; i--)
            {
                var f = _foam[i];
                if (f.C != sc) { _foamFree.Push(f.G); _foam.RemoveAt(i); continue; }
                if (!f.HasFace && sc != null) { ToFace(sc, f.X, f.Y, out f.FX, out f.FY); f.S0 = FaceScale(sc); f.HasFace = true; }
                if (f.Gone > 0)
                {
                    double u = (_t - f.Gone) / 0.6; if (u >= 1) { _foamFree.Push(f.G); _foam.RemoveAt(i); continue; }
                    if (!f.Popped) { f.Popped = true; if (Rnd() < 0.35) { FromFace(sc, f.FX, f.FY, out var x, out var y); AddPart(PPop, x, y, 0, 0, 0.3, f.R * 0.8); } }
                }
            }
            StepGel(dt, sc); StepParts(dt);
            foreach (var r in _rips) if (r.On) { r.T += dt; if (r.T >= r.Life) r.On = false; }
            for (int i = _pops.Count - 1; i >= 0; i--) { var p = _pops[i]; p.T += dt; if (p.T > p.Dur) _pops.RemoveAt(i); }
            _bigLeft = Math.Max(0, _bigLeft - dt);
            // the camera (aside under a card)
            _cam += (_camTo - _cam) * (1 - Math.Exp(-dt * 7));
            if (Math.Abs(_camTo - _cam) < 0.3) _cam = _camTo;
            return Compose(sc);
        }

        // ---- drawing -----------------------------------------------------------------------------------------------------
        List<ScreenPiece> Compose(Cr sc)
        {
            var L = _list; L.Clear();
            int tier = Math.Max(1, Math.Min(5, Tier));
            if (_tierFor != tier) { _tierFor = tier; Use(_room, "room-" + tier); }
            if (_tubFor != TubN) { _tubFor = TubN; Use(_tubBack, "tub-back-" + TubN); Use(_tubFront, "tub-front-" + TubN); }
            Place(_room, 0, 0);
            bool held = Mode == "play" && _tool == "rinse";
            Place(_hose, 0, 0); if (!held) Place(_head, 0, 0);
            Place(_tubBack, 0, 0);
            // the rings' far halves (behind the squishies), cut to the tub's water
            foreach (var r in _rips) if (r.On) PlaceRing(r, r.Far, true);
            // the hose in your hand (behind the squishy, into the water and up to your hand)
            if (held) HoseRope();
            // those in the tub: the two soaking either side behind the middle one
            for (int i = _soak.Length - 1; i >= 0; i--) { var c = _soak[i]; if (c != null && c.Shown && c.InTub) AddCr(c); }   // (the far ones first)
            foreach (var c in _all) if (c.Shown && c.InTub && Array.IndexOf(_soak, c) < 0) AddCr(c);
            // on the face: the dirt, the stink, the ticklish mark, the earwax, the shampoo, the suds; the shine once clean
            if (sc != null && sc.Shown && sc.InTub) FaceLayer(sc);
            Place(_tubFront, 0, 0);
            foreach (var r in _rips) if (r.On) PlaceRing(r, r.Near, false);
            foreach (var c in _all) if (c.Shown && c.Wet && c.H == null && c.InTub) AddWaist(c);
            foreach (var p in _partPool) if (p.On && p.Kind == PCrown) PlaceCrown(p);
            Place(_taps, TapDx, 0);
            if (Mode == "play") { Place(_mat, 0, 0); Place(_towel, 0, 0); }
            foreach (var c in _all) if (c.Shown && !c.InTub) AddCr(c);
            foreach (var c in _all) if (c.Shown && c.MudN > 0) AddMatMud(c);
            foreach (var p in _partPool) if (p.On && p.Kind != PCrown) PlacePart(p);
            foreach (var p in _pops) PlacePop(p);
            if (Mode == "play") Hand(sc);
            if (ShowHud && Mode == "play") HudPieces(sc);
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
            double soap = Math.Min(1, (c == Sc ? FoamLeft() : 0) / 50.0);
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
                case PWax: Place(p.G, p.X, p.Y, 0, p.R / 3.6, p.R / 3.6, a); break;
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

        readonly Pc[] _spotPc = new Pc[6]; Pc _stinkPc, _tklPc;
        void FaceLayer(Cr c)
        {
            double fs = FaceScale(c), deg = FaceDeg(c);
            int si = 0;
            foreach (var s in c.Spots)
            {
                if (!s.Placed || si >= _spotPc.Length) continue;
                var p = _spotPc[si++];
                double a = Math.Max(0, s.Hp) / 100, r0 = s.Kind == "ear" ? 9 : 14;
                if (a <= 0.001) continue;
                Use(p, s.Kind == "ear" ? EarN[s.Seed & 1] : s.Kind == "head" ? HeadN[s.Seed & 1] : MudN[s.Seed & 3]);
                double k = s.R / r0 * (0.7 + 0.3 * a) * (s.OnFace && s.Fs0 > 0 ? fs / s.Fs0 : 1);
                Place(p, s.X, s.Y, s.OnFace ? deg : 0, k, k, a * 0.9);
                if (s.Kind == "head") Place(_stinkPc, s.X, s.Y, deg, s.R / 14 * fs / Math.Max(s.Fs0, 1e-6), s.R / 14 * fs / Math.Max(s.Fs0, 1e-6), a);
                if (s.Tickle) { double tk = s.R / 12 * (1 + 0.07 * Math.Sin(_t * 9)); Place(_tklPc, s.X, s.Y, deg + Math.Sin(_t * 5) * 10, tk, tk); }
            }
            // the shampoo's gel: falling from the bottle, then on the fur, sliding a little, fading as it lathers
            foreach (var q in _gel)
            {
                GelPos(q, out var x, out var y);
                double op = q.Gone > 0 ? 1 - (_t - q.Gone) / 0.3 : 1;
                if (!q.Landed) { Place(q.G, x, y, 0, 0.8 * q.R / 9, 1.35 * q.R / 9, op); continue; }
                double spread = 0.75 + 0.25 * Ease(Clamp((_t - q.Lt) / 0.2, 0, 1)) + 0.12 * Math.Max(0, 1 - (_t - q.Lt) / 0.25), kk = (0.45 + 0.55 * q.Hp / 100) * spread;
                double ratio = q.S0 > 0 ? fs / q.S0 : 1;
                Place(q.G, x, y, deg, kk * 1.12 * q.R / 9 * ratio, kk * 0.84 * (1 - 0.12 * Math.Min(1, q.Slide / 10)) * q.R / 9 * ratio, op);
            }
            foreach (var f in _foam)
            {
                if (!f.HasFace) continue;
                double age = _t - f.Born, k = Mode == "play" ? 0.1 + 0.9 * BackOut(Clamp(age / 0.22, 0, 1)) : 1, op = 1, yo = 0;
                if (f.Gone > 0) { double t = _t - f.Gone, u = t / 0.6; yo = 30 * t + 260 * t * t; op = 1 - u * u; k *= 1 - 0.5 * u; }
                double w = 0.035 * Math.Sin(_now * 4 + f.Ph) * Clamp((1.4 - age) / 0.6, 0, 1), ratio = f.S0 > 0 ? fs / f.S0 : 1;
                FromFace(c, f.FX, f.FY + yo / Math.Max(f.S0, 1e-6), out var x, out var y);
                Place(f.G, x, y, deg, f.R / 10 * k * (1 + w) * ratio, f.R / 10 * k * (1 - w) * ratio, op);
            }
            // the shine sweeping across it once it's clean
            if (_finishing > 0 && c == _cur)
            {
                double u = (_t - _gleamAt) / 0.6;
                if (u >= 0 && u <= 1) { double x = c.X - c.S * 0.55 + u * c.S * 1.1; Place(_gloss, x, c.Y - c.S, 0, 1, c.S * 0.8 / 100, 0.7); if (u > 0.3 && u < 0.36) Sparkle(x, c.Y - c.S * 0.75, 3); }
            }
        }

        // the hose from the hook behind the squishy, into the water and up to your hand (game.js drawHand): a rope of short
        // pieces along its curve
        void HoseRope()
        {
            double ex = _px, ey = _py - 28;
            double x0 = HookP[0], y0 = HookP[1] + 8, c1x = HookP[0] + 4, c1y = 300, c2x = ex + 70, c2y = 410, x3 = ex + 22, y3 = 352;
            int n = _hoseO.Length - 1;
            _hoseP[0] = x0; _hoseP[1] = y0;
            for (int i = 1; i <= n; i++)
            {
                double t = (double)i / n, u = 1 - t;
                _hoseP[2 * i] = u * u * u * x0 + 3 * u * u * t * c1x + 3 * u * t * t * c2x + t * t * t * x3;
                _hoseP[2 * i + 1] = u * u * u * y0 + 3 * u * u * t * c1y + 3 * u * t * t * c2y + t * t * t * y3;
            }
            _hoseP[2 * n + 2] = ex; _hoseP[2 * n + 3] = ey;
            // (all the dark edges, then all the light middles: no dark band where two pieces meet)
            for (int i = 0; i <= n; i++) Seg(_hoseO[i], _hoseP[2 * i], _hoseP[2 * i + 1], _hoseP[2 * i + 2], _hoseP[2 * i + 3]);
            for (int i = 0; i <= n; i++) Seg(_hoseI[i], _hoseP[2 * i], _hoseP[2 * i + 1], _hoseP[2 * i + 2], _hoseP[2 * i + 3]);
        }
        void Seg(Pc p, double ax, double ay, double bx, double by)
        {
            double len = Hyp(bx - ax, by - ay);
            Place(p, ax, ay, Math.Atan2(by - ay, bx - ax) * 180 / Math.PI, Math.Max(0.05, len / 20), 1);
        }

        // the tool in your hand (only while you touch; the shower once picked)
        void Hand(Cr sc)
        {
            double w = _down ? Math.Sin(_t * 30) * 8 : 0;
            if (_tool == "rinse")
            {
                bool flow = _down && !(_tempK > 0 && _temp < 35);
                if (flow) { Use(_spray, SprayN[(int)(_t * 12) % 3]); Place(_spray, _px, _py); }
                else for (int i = 0; i < 3; i++) { double o = (_now * 1.3 + i * 0.37) % 1; Place(_drip[i], _px + (i - 1) * 7, _py + 8 + o * 44, 0, 1, 1, 1 - o); }
                Place(_shHand, _px, _py, w * 0.3);
                return;
            }
            if (!_down) return;
            if (_tool == "sponge")
            {
                bool on = _onBody && _cur != null; double sp = Clamp(_speed / 900, 0, 1), sq = on ? 0.2 + 0.18 * sp : 0, rot = -12 + _strokeX * 26 + w * 0.4;
                Place(_sponge, _px, _py, rot, 1 + sq, 1 - sq);
                return;
            }
            if (_tool == "shampoo")
            {
                if (_squeezing) { double q = 1 + 0.12 * Math.Sin(_t * 40); Place(_stream, _px, _py, Math.Sin(_t * 31) * 4); Place(_bottle, _px, _py - 70, 0, q, 1 / q); }
                else Place(_bottle, _px, _py, 180 - 12 + w);
                return;
            }
            if (_tool == "swab" && _cur != null)
            {
                double hx = _cur.X, hy = _cur.Y - 0.55 * _cur.S, ang = Math.Atan2(_py - hy, _px - hx) + Math.Sin(_t * 16) * 0.12, jig = Math.Sin(_t * 22) * 3;
                double tx = _px - Math.Cos(ang) * jig, ty = _py - Math.Sin(ang) * jig;
                Use(_swab, SwabN[(int)Clamp(Math.Round(_swabDirt * 4), 0, 4)]);
                Place(_swab, tx, ty, ang * 180 / Math.PI);
            }
        }

        // ---- the HUD (anchored to the screen's edges, as the sketch's stage) ------------------------------------------------
        ScreenPiece _back, _nameP, _trackP, _fillP, _markP, _pctP, _countP, _thTube, _thWord, _tapGlow, _grabGlow, _guideP, _bigP;
        readonly ScreenPiece[] _thFill = new ScreenPiece[3], _toolP = new ScreenPiece[4], _labelP = new ScreenPiece[4];
        // (what each HUD piece was last drawn for: compared each frame without building strings; redrawn on a change)
        string _nameKeyFor, _guideFor, _bigFor, _bigColFor, _tipText; int _nameNumFor = -1, _pctFor = -1, _countFor = -1, _thWordFor = -1;
        TipS _tipTextFor;
        readonly int[] _toolFor = { -1, -1, -1, -1 }, _labelFor = { -1, -1, -1, -1 };

        void HudPieces(Cr sc)
        {
            var L = _list; double kh = _kh;
            _back.Transform = Hud(19, 17) * S(kh); L.Add(_back);
            var c = _cur; double f = c != null ? MeterOf(c) : 0;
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
            bool cool = _tempK > 0 && _temp < 55, cold = _tempK > 0 && _temp < 35, grab = _rinseNeed && _tool != "rinse" && _finishing == 0;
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
            if (grab) { _grabGlow.Transform = At(HookP[0], HookP[1] - 6) * S(_k) * S(1 + 0.12 * pul) * Affine.Translate(-46, -70); _grabGlow.Opacity = (float)(0.75 + 0.25 * pul); L.Add(_grabGlow); }
            // the tools down the right, and beside each what it cleans on this one
            var j = Job(); string ht = HintTool(); var w = _cur ?? _seated;
            for (int i = 0; i < 4; i++)
            {
                if (i == EarTool) continue;
                bool sel = BathArt.ToolId[i] == _tool, hot = BathArt.ToolId[i] == ht, dim = !sel && !hot && IdleTool(i);
                int tk = (sel ? 1 : 0) | (hot ? 2 : 0);
                if (_toolFor[i] != tk) { _toolFor[i] = tk; SetSvg(_toolP[i], BathArt.ToolButton(i, sel, hot)); }
                double pulse = hot ? 1 + 0.065 * (1 - Math.Cos(_t * 2 * Math.PI / 0.9)) : 1;
                _toolP[i].Transform = Hud(1104, ToolY(i)) * S(kh * pulse) * Affine.Translate(-40, -38); _toolP[i].Opacity = dim ? 0.5f : 1; L.Add(_toolP[i]);
                if (w == null || _finishing > 0 || _endAt > 0) continue;
                string what = BathArt.ToolKind[i] == "foam" ? "SUDS" : BathArt.ToolKind[i] == "mud" ? "MUD" : BathArt.ToolKind[i] == "ear" ? "EARS" : "HAIR";
                int all = 0, left = 0;
                if (i == 3) { if (!_rinseNeed) continue; all = left = 1; }
                else foreach (var s in w.Spots) if (s.Kind == BathArt.ToolKind[i]) { all++; if (s.Hp > 0) left++; }
                if (all == 0) continue;
                bool now = j.tool == BathArt.ToolId[i];
                int lk = left * 2 + (now ? 1 : 0);
                if (_labelFor[i] != lk) { _labelFor[i] = lk; SetSvg(_labelP[i], BathArt.ToolLabel(what, left, now)); }
                _labelP[i].Transform = Hud(1064, ToolY(i)) * S(kh) * Affine.Translate(-_labelP[i].W, -15); L.Add(_labelP[i]);
            }
            // under the tub: a tip the first time (Duchess is ticklish), else the next step and its tool
            string text = null, icon = null; double tipU = 1;
            if (_tip != null) { tipU = Clamp((_t - _tip.T0) / 0.25, 0, 1); if (_tipTextFor != _tip) { _tipTextFor = _tip; _tipText = (_cur != null ? NameOf(_cur.Key) : "Duchess") + " " + TickleTip; } text = _tipText; icon = BathArt.Feather; }
            else if (w != null && _finishing == 0 && _endAt <= 0)
            {
                if (cold) { text = "Brrr! The water is too cold. Tap the HOT tap to warm it up!"; icon = BathArt.Thermo; }
                else if (j.kind != null) { text = Guide(j.kind, j.tool == _tool); icon = BathArt.Icon[j.tool]; }
            }
            if (text != null)
            {
                if (_guideFor != text) { _guideFor = text; SetSvg(_guideP, BathArt.GuideBar(text, icon)); }
                _guideP.Transform = Hud(585, 534, true) * S(kh) * Affine.Translate(-_guideP.W / 2, -_guideP.H + (1 - tipU) * 30); _guideP.Opacity = (float)tipU; L.Add(_guideP);
            }
            // the big word
            if (_bigLeft > 0 && _bigText != null)
            {
                if (_bigFor != _bigText || _bigColFor != _bigCol) { _bigFor = _bigText; _bigColFor = _bigCol; SetSvg(_bigP, Sleep.SleepArt.Word(_bigText, 50, _bigCol, BathArt.BR, BathArt.Display, 0.28f)); }
                _bigP.Transform = Hud(585, 112 - 50 * 0.98 - 7, true) * S(kh) * Affine.Translate(-_bigP.W / 2, 0); _bigP.Opacity = (float)Clamp(_bigLeft * 4, 0, 1); L.Add(_bigP);
            }
        }
        static string Guide(string kind, bool inHand)
        {
            switch (kind)
            {
                case "mud": return inHand ? "Scrub the MUD off with the SPONGE." : "Mud! Pick the SPONGE to scrub it off.";
                case "ear": return inHand ? "Clean the EARS with the EAR PICK." : "Dirty ears! Pick the EAR PICK.";
                case "head": return inHand ? "Wash the stinky HAIR with SHAMPOO." : "Stinky hair! Pick the SHAMPOO.";
                default: return inHand ? "Rinse off the SUDS with the WATER." : "All scrubbed! Pick the WATER to rinse.";
            }
        }

        static double Clamp(double v, double a, double b) => Math.Max(a, Math.Min(b, v));
        static double Lerp(double a, double b, double t) => a + (b - a) * t;
        static double Ease(double t) => t * t * (3 - 2 * t);
        static double BackOut(double u) => 1 + 2.70158 * Math.Pow(u - 1, 3) + 1.70158 * Math.Pow(u - 1, 2);

        // ---- for the tests (tools/unity/bath-test) --------------------------------------------------------------------------
        public string Tool => _tool;
        public void TestPick(string id) => Pick(id);
        public void TestTemp(double v) => _temp = v;
        public void TestTouch(double sx, double sy, bool down)
        {
            if (down && !_down) { _touchWrong = false; _touchCleaned = false; _wrongRub = 0; _touchT0 = _t; _speed = 0; _lx = sx; _ly = sy; }
            _px = sx; _py = sy; _down = down; _over = true;
        }
        /// <summary>The spots on the one in the tub (stage px), the step now, the one in the tub's meter.</summary>
        public List<(string kind, double x, double y, double hp)> TestSpots()
        {
            var o = new List<(string, double, double, double)>();
            if (_cur != null) foreach (var s in _cur.Spots) o.Add((s.Kind, s.X, s.Y, s.Hp));
            return o;
        }
        public (string kind, string tool) TestJob() => Job();
        public double TestMeter() => _cur != null ? MeterOf(_cur) : -1;
        public (double x, double y, double s) TestCur() => _cur != null ? (_cur.X, _cur.Y, _cur.S) : (0, 0, 0);
        public bool TestRinse => _rinseNeed;
        /// <summary>The bath's clock (s) and the water's warmth: stopped while HOW TO PLAY is up.</summary>
        public (double t, double temp) TestClock => (_t, _temp);
        public void TestSwap(int i) => SwapIn(i);
    }
}
