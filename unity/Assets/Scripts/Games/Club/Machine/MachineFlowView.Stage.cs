// Dance Machine's stage: the club as a picture, the FEVER beams swaying and its flash, the crowd as stills (each one's frame
// by its mood and the beat: no live rigs) standing on the dancers' floor line at the dancers' size, minus whoever dances
// (2026-12-11, the owner), the one wide cabinet drawn once (its marquee bulbs pumping on the beat), its screen drawn as
// pieces (the lanes: one set for SOLO, two for 1 VS 1; the receptors and their glow, the arrows scrolling up, its words),
// the mats (one for SOLO, two side by side for 1 VS 1) with their lit panels, the dancers on their rigs, the stars and
// confetti; and the falling lanes over it all (the owner: the arrows in the game too, coming down onto the round buttons).
// Every piece is drawn once and then only moved, faded or swapped.
using System;
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Games.Club.Machine
{
    public sealed partial class MachineFlowView
    {
        public const string Res = "Club/Machine/";
        static readonly string[] Cols4 = { "#ffd23f", "#ff5fc8", "#5fb0ff", "#5fffb8" }, Cols5 = { "#ffd23f", "#ff5fc8", "#5fb0ff", "#5fffb8", "#fff" },
            ColsStreak = { "#ffd23f", "#fff", "#ff5fc8" }, ColsRival = { "#ff5fc8", "#ffd23f", "#fff" };
        static readonly string[][] ColsLane = { new[] { MachineArt.LC[0], "#fff" }, new[] { MachineArt.LC[1], "#fff" }, new[] { MachineArt.LC[2], "#fff" }, new[] { MachineArt.LC[3], "#fff" } };
        static readonly string[] PtColors = { "#ffd23f", "#fff", "#ff5fc8", "#5fb0ff", "#5fffb8", "#ffd85f" };

        // ---- the dancers ------------------------------------------------------------------------------------------------------
        sealed class Dn
        {
            public readonly MachineDancer D = new MachineDancer();
            public RigSlot Rig;
            public ScreenPiece P;
            public double X, Y, K, Tx, Ty, Tk, Op = 1, OpTo = 1;
        }
        readonly Dn[] _dn = { new Dn(), new Dn() };

        // ---- the cabinet, its screen, the mats ----------------------------------------------------------------------------------
        Pa _cab;
        readonly Pa[] _bulbs = new Pa[4];
        Pa _scrBack, _scrRays, _lanesSolo, _lanesVs, _scrFrame;
        /// <summary>Per set (0 yours, 1 the rival's): its receptors, their glow, its arrows (a pool a lane), its combo.</summary>
        sealed class ScrSet
        {
            public readonly Pa[] Glow = new Pa[4], Rec = new Pa[4];
            public readonly List<Pa>[] Arrows = { new List<Pa>(), new List<Pa>(), new List<Pa>(), new List<Pa>() };
            public GlyphLine Combo;
        }
        readonly ScrSet[] _set = { new ScrSet(), new ScrSet() };
        readonly float[] _scrClip = new float[5];
        readonly Dictionary<(string, string), Pa> _scrTexts = new Dictionary<(string, string), Pa>();
        const int ArrowPool = 8;
        /// <summary>The mats: their pictures, their lit panels' pictures, how lit each panel is (pad 0: yours, 1: the rival's).</summary>
        readonly ScreenPiece[] _mat = new ScreenPiece[2];
        /// <summary>The mats' LED arrows (per mat, per lane): lit, and stepped on.</summary>
        readonly Pa[][] _led = { new Pa[4], new Pa[4] }, _ledHit = { new Pa[4], new Pa[4] };
        readonly double[][] _pad = { new double[4], new double[4] };

        // ---- the falling lanes (over the stage, in the HUD's scale) ---------------------------------------------------------------
        readonly Pa[] _track = new Pa[4];
        readonly List<Pa>[] _fall = { new List<Pa>(), new List<Pa>(), new List<Pa>(), new List<Pa>() };
        Pa[] _fallArts;
        /// <summary>The lanes' top (stage y, the HUD's: under the pause orb) and where an arrow is hit: the button's middle.</summary>
        const double FallTop = 58, FallHit = 313 + 35;

        // ---- the club, the crowd, the fx ----------------------------------------------------------------------------------------
        ScreenPiece _club, _flash;
        readonly ScreenPiece[] _beams = new ScreenPiece[5];
        readonly ScreenPiece[] _crowd = new ScreenPiece[MachineArt.Crowd.Length];
        string[][][] _crowdFrames;   // [member][mood][frame]: the pictures' paths, made once
        /// <summary>The crowd standing now (not dancing): who, and where their feet are (stage x).</summary>
        readonly List<int> _crowdOn = new List<int>(MachineArt.Crowd.Length);
        readonly double[] _crowdX = new double[MachineArt.Crowd.Length];
        double _cheerUntil, _awwUntil, _beamClock, _beamOp;
        bool _fevOn;
        bool FevClass => _fevOn;
        readonly Pa[] _arrowArts = new Pa[8], _glowArts = new Pa[4];
        readonly Pa[] _ptArts = new Pa[PtColors.Length * 2];
        readonly List<Pa>[] _ptPool = new List<Pa>[PtColors.Length * 2];

        // the stars and confetti (the sketch's PT: at most 90)
        sealed class Pt { public double X, Y, Vx, Vy, L, Life, R, Rot; public int Style; }
        readonly Pt[] _pts = new Pt[90];
        int _ptN;
        readonly int[] _ptUsed = new int[PtColors.Length * 2];

        static ScreenPiece Pic(string id, string name, double[] box) => new ScreenPiece { Id = "dm " + id, Picture = Res + name, W = (float)box[2], H = (float)box[3], Margin = 0 };

        void BuildStage()
        {
            var B = MachineArt.Boxes;
            _club = Pic("club", "club", B["club"]); _flash = Pic("flash", "flash", B["flash"]);
            for (int i = 0; i < 5; i++) { var b = MachineArt.Beams[i]; _beams[i] = Pic("beam " + i, "beam-" + i, b); }
            _crowdFrames = new string[MachineArt.Crowd.Length][][];
            for (int c = 0; c < MachineArt.Crowd.Length; c++)
            {
                var m = MachineArt.Crowd[c];
                _crowd[c] = new ScreenPiece { Id = "dm crowd " + m.Key, W = (float)m.Box[2], H = (float)m.Box[3], Margin = 0 };
                _crowdFrames[c] = new string[4][];
                for (int md = 0; md < 4; md++)
                {
                    _crowdFrames[c][md] = new string[MachineArt.MoodFrames[md]];
                    for (int f = 0; f < MachineArt.MoodFrames[md]; f++) _crowdFrames[c][md][f] = Res + "crowd-" + m.Key + "-" + MachineArt.MoodName[md] + "-" + f;
                }
                _crowd[c].Picture = _crowdFrames[c][0][0];
            }
            double k = _K;
            _cab = Pc("cab", MachineArt.Cabinet(k), 0);
            for (int i = 0; i < 4; i++) _bulbs[i] = Pc("bulbs " + i, MachineArt.BulbsLit(i, k), 0);
            _scrBack = Pc("scr back", MachineArt.ScrBack(k), 0); _scrRays = Pc("scr rays", MachineArt.Rays(k), 0);
            _lanesSolo = Pc("scr lanes", MachineArt.Lanes(false, k), 0); _lanesVs = Pc("scr lanes vs", MachineArt.Lanes(true, k), 0);
            _scrFrame = Pc("scr frame", MachineArt.ScrFrame(k), 0);
            for (int l = 0; l < 4; l++)
            {
                _arrowArts[l * 2] = Pc("arrow art " + l, MachineArt.Arrow(l, false, k));
                _arrowArts[l * 2 + 1] = Pc("arrow art r " + l, MachineArt.Arrow(l, true, k));
                _glowArts[l] = Pc("glow art " + l, MachineArt.Glow(l, k));
            }
            for (int i = 0; i < 2; i++)
            {
                var s = _set[i];
                for (int l = 0; l < 4; l++)
                {
                    s.Rec[l] = Pc("scr rec " + i + " " + l, MachineArt.Receptor(l, k), 0);
                    s.Glow[l] = Twin(_glowArts[l], "dm scr glow " + i + " " + l);
                    for (int j = 0; j < ArrowPool; j++) s.Arrows[l].Add(Twin(_arrowArts[l * 2 + i], "dm arrow " + i + " " + l + " " + j));
                }
                s.Combo = new GlyphLine("scr combo " + i, MachineArt.ScrFont, ScrComboSize, "#ffe14f", "#ff4fb8", 1.2, 0, null, 0, 12, k);
                _mat[i] = Pic("mat " + i, "mat", B["mat"]);
                for (int l = 0; l < 4; l++)
                {
                    if (i == 0) { _led[0][l] = Pc("led " + l, MachineArt.MatLed(l, false, k), 0); _ledHit[0][l] = Pc("led hit " + l, MachineArt.MatLed(l, true, k), 0); }
                    else { _led[1][l] = Twin(_led[0][l], "dm led 1 " + l); _ledHit[1][l] = Twin(_ledHit[0][l], "dm led hit 1 " + l); }
                }
            }
            for (int ci = 0; ci < PtColors.Length; ci++)
                for (int kind = 0; kind < 2; kind++)
                {
                    int s = ci * 2 + kind;
                    _ptArts[s] = Pc("pt art " + s, MachineArt.Particle(kind == 1, PtColors[ci], _K * 1.1), 0);
                    _ptPool[s] = new List<Pa>();
                }
            for (int i = 0; i < _pts.Length; i++) _pts[i] = new Pt();
            for (int i = 0; i < 2; i++)
            {
                _dn[i].Rig = new RigSlot { Key = i == 0 ? "mittens" : "bao", Later = true };
                _dn[i].P = new ScreenPiece { Id = "dm dancer " + i, Slot = true, Rig = _dn[i].Rig, W = (float)(340 * 0.4 * _K), H = (float)(340 * 0.4 * _K) };
            }
            _dn[1].D.Hs = 0.3; _dn[1].D.Xs = 0.55; _dn[0].D.Xs = 0.8;
            // the falling lanes: a track each down to its button, the arrows (a pool a lane)
            double kh = _Kh, len = (BtnCy() - Ty(FallTop)) / kh;
            _fallArts = new Pa[4];
            for (int l = 0; l < 4; l++)
            {
                _track[l] = Pc("track " + l, MachineArt.LaneTrack(l, len, kh), 0);
                _fallArts[l] = Pc("fall art " + l, MachineArt.FallArrow(l, kh), 0);
                for (int j = 0; j < ArrowPool; j++) _fall[l].Add(Twin(_fallArts[l], "dm fall " + l + " " + j));
            }
        }
        /// <summary>Another piece of the same drawing (its own place in a frame).</summary>
        static Pa Twin(Pa a, string id) => new Pa { A = a.A, P = new ScreenPiece { Id = id, Svg = a.A.Svg, W = a.A.W, H = a.A.H, Margin = 0 } };
        static readonly double ScrComboSize = 20;

        /// <summary>Every picture the stage shows (the host loads them in the background as the screen opens).</summary>
        public IEnumerable<string> AllPictures()
        {
            foreach (var n in new[] { "club", "mat", "flash" }) yield return Res + n;
            for (int i = 0; i < 5; i++) yield return Res + "beam-" + i;
            foreach (var m in _crowdFrames) foreach (var md in m) foreach (var f in md) yield return f;
        }

        // ---- the layout: SOLO one mat, your dancer on it; 1 VS 1 two mats, one each; the crowd minus the dancers -------------------
        bool _vsLayout;
        void Layout(bool instant)
        {
            bool vs = VsLayout;
            _vsLayout = vs;
            var mats = vs ? MachineArt.MatVs : MachineArt.MatSolo;
            var a = _dn[0]; var b = _dn[1];
            a.Tx = mats[0]; a.Ty = MachineArt.Floor; a.Tk = vs ? 0.36 : 0.4;
            b.Tx = vs ? mats[1] : 600; b.Ty = MachineArt.Floor; b.Tk = 0.36;
            b.OpTo = vs ? 1 : 0;
            a.D.Xs = vs ? 0.45 : 0.8; b.D.Xs = 0.45;
            if (instant) foreach (var o in _dn) { o.X = o.Tx; o.Y = o.Ty; o.K = o.Tk; o.Op = o.OpTo; }
            // the crowd: the six less whoever dances, the left three's and the right three's spread over their side
            _crowdOn.Clear();
            // (the back row first, where the sketch has them: behind the front three)
            for (int c = 0; c < MachineArt.Crowd.Length; c++)
            {
                var m = MachineArt.Crowd[c];
                if (!m.Back || m.Key == Dancer || vs && m.Key == Rival) continue;
                _crowdOn.Add(c); _crowdX[c] = m.X;
            }
            for (int side = 0; side < 2; side++)
            {
                int n0 = _crowdOn.Count;
                for (int c = side * 3; c < side * 3 + 3; c++)
                {
                    var key = MachineArt.Crowd[c].Key;
                    if (key == Dancer || vs && key == Rival) continue;
                    _crowdOn.Add(c);
                }
                int n = _crowdOn.Count - n0;
                double x0 = side == 0 ? 24 : 612, x1 = side == 0 ? 240 : 828;
                for (int i = 0; i < n; i++) _crowdX[_crowdOn[n0 + i]] = x0 + (i + 0.5) * (x1 - x0) / n;
            }
        }

        // ---- every frame: the dancers, the lights, the beams, the stars -----------------------------------------------------------
        double _beats, _kk, _pump;
        void StageStep(double dt)
        {
            double b = Beats(_t);
            _beats = b;
            double e = 1 - Math.Exp(-dt * 9);
            foreach (var o in _dn)
            {
                o.X += (o.Tx - o.X) * e; o.Y += (o.Ty - o.Y) * e; o.K += (o.Tk - o.K) * e;
                // (the rival fades in and out over 0.35 s)
                double step = dt / 0.35;
                o.Op = o.Op < o.OpTo ? Math.Min(o.OpTo, o.Op + step) : Math.Max(o.OpTo, o.Op - step);
            }
            _dn[0].D.Update(_t, b);
            if (_dn[1].Op > 0) _dn[1].D.Update(_t, b + 0.5);
            // the pad panels fade (exp(-6 dt))
            double kd = Math.Exp(-dt * 6);
            foreach (var p in _pad) for (int l = 0; l < 4; l++) { p[l] *= kd; if (p[l] < 0.02) p[l] = 0; }
            _kk = Math.Pow(Math.Max(0, Math.Cos((b % 1) * 6.2832)), 3);
            _pump = 1 + 0.008 * _kk * (_g.Fever ? 2 : 1);
            if (_g.Fever)
            {
                int ph = (int)Math.Floor(b * 2);
                for (int i = 0; i < 4; i++) { Light(0, i, ((ph + i) & 3) == 0 ? 0.8 : 0); }
            }
            else if (!_g.Playing)
            {
                int fb = (int)Math.Floor(b);
                for (int a = 0; a < 2; a++) for (int i = 0; i < 4; i++) if (((fb + i + a) & 3) == 0) Light(a, i, 0.55);
            }
            // the beams sway only in FEVER (paused, not reset, between), fading in and out over 0.4 s
            bool fev = FevClass;
            if (fev) _beamClock += dt;
            _beamOp = fev ? Math.Min(0.55, _beamOp + dt * 0.55 / 0.4) : Math.Max(0, _beamOp - dt * 0.55 / 0.4);
            // the stars and confetti
            for (int i = _ptN - 1; i >= 0; i--)
            {
                var p = _pts[i];
                p.L += dt;
                if (p.L > p.Life) { _ptN--; var last = _pts[_ptN]; _pts[_ptN] = p; _pts[i] = last; continue; }
                p.Vy += 160 * dt; p.X += p.Vx * dt; p.Y += p.Vy * dt; p.Rot += dt * 5;
            }
        }

        void BurstAt(double x, double y, int n, string[] cols, double sp, double up)
        {
            for (int i = 0; i < n && _ptN < _pts.Length; i++)
            {
                double a = _rnd.NextDouble() * 6.283, v = sp * (0.4 + _rnd.NextDouble() * 0.8);
                var p = _pts[_ptN++];
                p.X = x; p.Y = y; p.Vx = Math.Cos(a) * v; p.Vy = Math.Sin(a) * v - up; p.L = 0; p.Life = 0.6 + _rnd.NextDouble() * 0.5;
                string c = cols[i % cols.Length];
                p.R = 2.5 + _rnd.NextDouble() * 3; p.Rot = _rnd.NextDouble() * 6;
                int kind = _rnd.NextDouble() < 0.5 ? 0 : 1;
                p.Style = Array.IndexOf(PtColors, c) * 2 + kind;
                if (p.Style < 0) p.Style = kind;
            }
        }

        // ---- the pieces ----------------------------------------------------------------------------------------------------------
        void StagePieces()
        {
            double b = _beats;
            AddPic(_club, _Wm);
            // the FEVER beams (each sways about its top middle: rotate -34..34, alternate, ease-in-out)
            if (_beamOp > 0.004)
                for (int i = 0; i < 5; i++)
                {
                    var bm = MachineArt.Beams[i];
                    double ph = (_beamClock + bm[5]) / bm[4], cyc = Math.Floor(ph), u = ph - cyc;
                    if (((long)cyc & 1) == 1) u = 1 - u;
                    double ang = -34 + 68 * CubicBezier(0.42, 0, 0.58, 1, u);
                    AddPic(_beams[i], _Wm * Affine.Translate(bm[0] + 60, MachineArt.BeamTop) * Affine.Rotate(ang) * Affine.Translate(-60, -MachineArt.BeamTop), _beamOp);
                }
            // the cabinet (pumping on the beat about its bottom middle), its bulbs, its screen
            var mc = _Wu * Affine.Translate(MachineArt.OX, MachineArt.OY) * Affine.ScaleBy(_pump, _pump) * Affine.Translate(-MachineArt.OX, -MachineArt.OY);
            Add(_cab, mc);
            Add(_bulbs[(int)Math.Floor(b) & 3], mc);
            ScreenPieces(mc * Affine.Translate(MachineArt.ScrX, MachineArt.ScrY));
            // the crowd on the floor line, as big as the dancers: each one's still for its mood and the beat (+ its own offset)
            int mood = _g.Fever ? 3 : _t < _awwUntil ? 2 : _t < _cheerUntil ? 1 : 0;
            double dk = _dn[0].K;
            foreach (int c in _crowdOn)
            {
                var m = MachineArt.Crowd[c];
                int n = MachineArt.MoodFrames[mood]; double nb = MachineArt.MoodBeats[mood];
                double bb = b + m.Ph * 0.37, ph = ((bb % nb) + nb) % nb;
                int f = (int)Math.Floor(ph / nb * n + 0.5) % n;
                var pic = _crowdFrames[c][mood][f];
                if (!Ready(pic)) pic = _crowdFrames[c][0][0];   // (still loading: its first frame meanwhile)
                _crowd[c].Picture = pic;
                double s = dk / m.K * (m.Back ? MachineArt.BackK : 1), fy = MachineArt.Floor - (m.Back ? MachineArt.BackLift : 0);
                AddPic(_crowd[c], _Wu * Affine.Translate(_crowdX[c] + (m.Box[0] - m.X) * s, fy + (m.Box[1] - m.Y) * s) * Affine.ScaleBy(s, s));
            }
            // the mats (one, or two side by side) and their lit panels
            var mats = _vsLayout ? MachineArt.MatVs : MachineArt.MatSolo;
            for (int i = 0; i < mats.Length; i++)
            {
                var mm = _Wu * Affine.Translate(mats[i] - MachineArt.MatCx, MachineArt.MatTop);
                AddPic(_mat[i], mm);
                // (the panels as LED boards, always on; stepped on: washed in the lane's colour, the dots white)
                for (int l = 0; l < 4; l++)
                {
                    var pm = mm * Affine.Translate(PadBox[l][0] + PadBox[l][2] / 2, PadBox[l][1] + PadBox[l][3] / 2);
                    Add(_led[i][l], pm);
                    if (_pad[i][l] > 0) Add(_ledHit[i][l], pm, _pad[i][l]);
                }
            }
            // the dancers
            for (int i = 0; i < 2; i++)
            {
                var o = _dn[i];
                if (o.Op <= 0.004) continue;
                o.Rig.SetExt(o.D.Ext);
                AddPic(o.P, _Wu * Affine.Translate(o.X - 170 * o.K + o.D.Bx, o.Y - 308.04 * o.K + o.D.By) * Affine.ScaleBy(3.4 * o.K, 3.4 * o.K), o.Op);
            }
            // the stars and confetti
            Array.Clear(_ptUsed, 0, _ptUsed.Length);
            for (int i = 0; i < _ptN; i++)
            {
                var p = _pts[i];
                int s = p.Style, j = _ptUsed[s]++;
                var pool = _ptPool[s];
                if (j >= 12) continue;
                while (pool.Count <= j) { var a = _ptArts[s].A; pool.Add(new Pa { A = a, P = new ScreenPiece { Id = "dm pt " + s + " " + pool.Count, Svg = a.Svg, W = a.W, H = a.H, Margin = 0 } }); }
                double sc = p.R / 5;
                Add(pool[j], _Wu * Affine.Translate(p.X, p.Y) * Affine.Rotate(p.Rot * 180 / Math.PI) * Affine.ScaleBy(sc, sc), Math.Min(1, (p.Life - p.L) * 3));
            }
            // FEVER's flash on the beat
            if (_g.Fever) AddPic(_flash, _Wm, 0.25 + 0.5 * _kk);
        }
        static readonly double[][] PadBox = { MachineArt.Boxes["pad-0"], MachineArt.Boxes["pad-1"], MachineArt.Boxes["pad-2"], MachineArt.Boxes["pad-3"] };

        /// <summary>drawScreen, the wide one: the lanes (one set in the middle; 1 VS 1 yours left, the rival's right), the
        /// arrows coming up to the receptors, the names and combos; out of a song, BEAT STEP and PRESS START.</summary>
        void ScreenPieces(Affine ms)
        {
            double w = MachineArt.ScrW, h = MachineArt.ScrH;
            var p0 = ms.Apply(new Vec2(0, 0)); double k = ms.Scale;
            var clip = _scrClip;
            clip[0] = (float)p0.X; clip[1] = (float)p0.Y; clip[2] = (float)(w * k); clip[3] = (float)(h * k); clip[4] = (float)(5 * k);
            Add(_scrBack, ms, 1, clip);
            Add(_scrRays, ms * Affine.Translate(w / 2, h * 0.55) * Affine.Rotate(_t / 9000 * 180 / Math.PI), 1, clip);
            bool vs = _vsLayout, playing = _g.Playing;
            if (playing || Now == Page.Paused)
            {
                Add(vs ? _lanesVs : _lanesSolo, ms, 1, clip);
                double T = SongT, RY = MachineArt.RecY, BOT = MachineArt.ArrowBot, lead = _g.Lead;
                for (int si = 0; si < (vs ? 2 : 1); si++)
                {
                    var s = _set[si];
                    for (int l = 0; l < 4; l++)
                    {
                        double pv = _pad[si][l];
                        var at = ms * Affine.Translate(MachineArt.LaneCx(si, vs, l), RY);
                        // (one size lit or not: the user, 2026-12-15, "the arrows in the tv screen are not evenly sized")
                        if (pv > 0.05) Add(s.Glow[l], at, pv, clip);
                        Add(s.Rec[l], at, 1, clip);
                    }
                    var used = _arrowUsed; Array.Clear(used, 0, 4);
                    var notes = _g.Notes;
                    for (int i = si == 0 ? _g.Pj : Math.Max(0, _g.Pj - 8); i < notes.Count; i++)
                    {
                        var n = notes[i];
                        if (n.T > T + lead) break;
                        if (si == 0 ? n.J != 0 : n.R != 0) continue;
                        int j = used[n.L]++;
                        if (j >= ArrowPool) continue;
                        double y = RY + (n.T - T) / lead * (BOT - RY);
                        Add(s.Arrows[n.L][j], ms * Affine.Translate(MachineArt.LaneCx(si, vs, n.L), y), 1, clip);
                    }
                    double cx = MachineArt.SetCx(si, vs);
                    string head = vs ? (si == 0 ? _hdYou : _hdRival) : "BEAT STEP";
                    Add(ScrText(head, h * 0.085, vs ? (si == 0 ? "#3ff0ff" : "#ff8fd6") : "#3ff0ff", null, 0, true), ms * Affine.Translate(cx, h * 0.12), 1, clip);
                    int combo = si == 0 ? _g.Combo : _g.RivalCombo;
                    if (combo >= 3)
                    {
                        s.Combo.Set(ComboText(combo));
                        s.Combo.Add(this, ms * Affine.Translate(cx - s.Combo.Width / 2, h * 0.7 - ScrComboBaseline), 0.6);
                    }
                }
            }
            else
            {
                Add(ScrText("BEAT STEP", h * 0.2, "#fff", "#3ff0ff", 1.2, true), ms * Affine.Translate(w / 2, h * 0.56), 1, clip);
                if ((((long)_t >> 9) & 1) == 1)
                    Add(ScrText("PRESS START", h * 0.09, "#ffe14f", null, 0, false), ms * Affine.Translate(w / 2, h * 0.76), 1, clip);
            }
            Add(_scrFrame, ms, 1, clip);
        }
        readonly int[] _arrowUsed = new int[4];
        // "x12" once each (no string a frame)
        static readonly string[] _comboText = new string[400];
        static string ComboText(int n) { if (n < 0 || n >= _comboText.Length) return "x" + n.ToString(System.Globalization.CultureInfo.InvariantCulture); return _comboText[n] ??= "x" + n.ToString(System.Globalization.CultureInfo.InvariantCulture); }
        static readonly double ScrComboBaseline = UiSvg.Baseline(new TextStyle { Font = MachineArt.ScrFont, Size = (float)ScrComboSize }, 0);
        string _hdYou = "YOU", _hdRival = "BAO";

        // the screen's words, each drawn once (by its text and colour)
        Pa ScrText(string text, double size, string fill, string stroke, double strokeW, bool bold)
        {
            // (keyed by the text and its colour, no string built a frame: the few texts the screen shows)
            if (_scrTexts.TryGetValue((text, fill), out var p)) return p;
            p = Pc("scr txt " + text + "|" + fill, MachineArt.ScrWord(text, size, fill, stroke, strokeW, _K, bold), 0);
            _scrTexts[(text, fill)] = p;
            return p;
        }

        // ---- the falling lanes: a track down to each button, the arrows coming down it (yours to hit) -------------------------------
        double BtnCy() => By(FallHit);
        void FallPieces()
        {
            double top = Ty(FallTop), bot = BtnCy();
            for (int l = 0; l < 4; l++) Add(_track[l], Hud(BtnX(l) + 35 * _Kh, top));
        }
        void FallArrows()
        {
            if (!_g.Playing && Now != Page.Paused) return;
            double top = Ty(FallTop), bot = BtnCy(), T = SongT, lead = _g.Lead;
            var used = _arrowUsed; Array.Clear(used, 0, 4);
            var notes = _g.Notes;
            for (int i = _g.Pj; i < notes.Count; i++)
            {
                var n = notes[i];
                if (n.T > T + lead) break;
                if (n.J != 0) continue;
                int j = used[n.L]++;
                if (j >= ArrowPool) continue;
                double u = 1 - (n.T - T) / lead, y = top + u * (bot - top);
                // (late: it goes on past the button, fading, till it's missed)
                double op = n.T >= T ? Math.Min(1, u * 6) : Math.Max(0, 1 - (T - n.T) / 0.16);
                Add(_fall[n.L][j], Hud(BtnX(n.L) + 35 * _Kh, y), op);
            }
        }

        /// <summary>A dancer's rig (0 yours, 1 the rival's) and where it looks (the rig's 0-100 box): the host sends it after the
        /// rig's step (MachineScreen). Null when it's not on the stage.</summary>
        public RigSlot DancerRig(int i) => i == 0 || _dn[1].Op > 0 ? _dn[i].Rig : null;
        public double GazeX(int i) => 50 + 42 * _dn[i].D.GazeX;
        public double GazeY(int i) => 46 + 42 * _dn[i].D.GazeY;
    }
}
