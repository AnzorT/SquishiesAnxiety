// Shh! Sleepover's squad and Mama Paws on their rigs, the prototype's way (2026-12-08, the owner: the pillow fight, the
// reactions and Mama "do not fit 100% like it is in the prototype"): prototypes/sleepover/src/squad.js keeps every rig in
// 'idle' (no fidgets) and moves it with ext channels set every frame, and draws each one's pillow in the rig's own prop
// part, where the paws are in that very frame. Here:
//   - the link: each creature's RigSlot first sends one ext channel, slpTag (its link's number); __native.ext is wrapped
//     once per realm so that call tells this which rig it is (its controller's _I). From then on the rig's ext is an
//     object of this file's (Commit writes its channels: one trip to the realm a frame for the whole squad, nothing made
//     but the numbers), and its floor shadow is off (the prototype's .cr ellipse[fill="#6a1b9a"]{display:none});
//   - the pillow: a group of five paths put once in the rig's prop part (data-lt: not outlined); the rig calls I.propFn
//     after each step's drawing (its paws known), which places it there (squad.js pillows(): held at its end when swung,
//     hugged across the front otherwise, out in front and thin while spinning, Bao's a bolster), bent the way it's swung
//     (the bend in 1.5 px states: the five paths' d strings made once per state, set only when the state changes; else
//     only its transform changes), under the front paw (propArm / propK, as RigHost.Hug); returns "" so the rig never
//     parses markup for it;
//   - Mama: her ext the same way, and her paw read back (her candle is drawn in it).
// Threads: Commit runs on the rig's thread with no step running (SleepPlay.Realm: NativeRig.AfterStep in Unity, at once in
// the tools); it copies the game's numbers in and the last step's out. propFn runs inside the step and only reads what
// Commit wrote.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SquishSquad.Creatures.Js;

namespace SquishSquad.Games.Sleep
{
    public sealed class SleepLink
    {
        // ---- the channels (squad.js's P.e names), in a fixed order --------------------------------------------------------
        public const int Sq = 0, Smile = 1, Open = 2, Blush = 3, HLx = 4, HLy = 5, HRx = 6, HRy = 7, HLz = 8, HRz = 9, Turn = 10, Lean = 11,
            Htilt = 12, Hap = 13, Lx = 14, Ly = 15, FootL = 16, FootR = 17, EarL = 18, EarR = 19, Spin = 20, Sqz = 21, Wide = 22, Mw = 23,
            Sit = 24, Pitch = 25, Close = 26, WinkL = 27, WinkR = 28, Frown = 29, Teary = 30, ArmL = 31, ArmR = 32, Tongue = 33, Wag = 34, N = 35;
        public static readonly string[] Names = { "sq", "smile", "open", "blush", "hLx", "hLy", "hRx", "hRy", "hLz", "hRz", "turn", "lean", "htilt", "hap", "lx", "ly",
            "footL", "footR", "earL", "earR", "spin", "sqz", "wide", "mw", "sit", "pitch", "close", "winkL", "winkR", "frown", "teary", "armL", "armR", "tongue", "wag" };

        public readonly double Tag;
        public readonly bool Mama;
        public readonly int Colour;   // its pillow's (view.js PC)
        public readonly bool Bolster; // Bao's (its paws far apart): as long as from one paw to the other
        public SleepLink(double tag, bool mama, int colour, bool bolster) { Tag = tag; Mama = mama; Colour = colour; Bolster = bolster; }

        /// <summary>Linked to its rig (set on the rig's thread).</summary>
        public volatile bool Ready;

        // ---- the game's side (the main thread writes these; Commit copies them in) ------------------------------------------
        public readonly double[] Ext = new double[N];
        public bool Show;                       // its pillow drawn
        public double Ga, Gb, Bend, St, Pa;     // the pillow's angle (0 up, 90 right), held at its end (1) or hugged (0), bend, stretch, size
        public bool Spinning;
        public double Wx, Wy, Ws, Wr, Wpv;      // where its box is this frame (squad.js world())
        // ---- what the last step gave (Commit copies them out) ----------------------------------------------------------------
        public bool HasG; public double Gx, Gy, GcX, GcY, GGa, GWx, GWy, GWs, GWr, GWpv;   // (GGa: the angle it was placed at)
        public bool HasPaw; public double PawX, PawY;

        // ---- the realm's side ------------------------------------------------------------------------------------------------
        V _I, _g, _p0, _p1, _p2, _p3, _p4;
        JsObject _E;
        readonly bool[] _added = new bool[N];
        readonly double[] _ext = new double[N];
        bool _show, _spin; double _ga, _gb, _bend, _st, _pa, _wx, _wy, _ws, _wr, _wpv;
        bool _hasG; double _gx, _gy, _gcx, _gcy, _oga, _owx, _owy, _ows, _owr, _owpv;
        bool _hasPaw; double _pawX, _pawY;
        int _state = int.MinValue; bool _shown;
        readonly StringBuilder _sb = new StringBuilder(96);

        // ---- linking -------------------------------------------------------------------------------------------------------
        static readonly Dictionary<double, SleepLink> Waiting = new Dictionary<double, SleepLink>();
        static double _nextTag = 1;
        static bool _installed;
        public static double NewTag() { lock (Waiting) return _nextTag++; }
        /// <summary>Waits for its rig's first ext call (its tag).</summary>
        public static void Expect(SleepLink l) { lock (Waiting) Waiting[l.Tag] = l; }
        /// <summary>A new night: the last one's links that never found their rig let go of.</summary>
        public static void ForgetAll() { lock (Waiting) Waiting.Clear(); }
        /// <summary>The ext call that tells which rig is whose (the realm's thread; once per realm).</summary>
        static void Install()
        {
            if (_installed) return;
            var nat = Rt.G("__native");
            if (nat.IsNullish) return;
            _installed = true;
            if (Rt.Truthy(Rt.Get(nat, "__slp"))) return;
            var orig = Rt.Get(nat, "ext");
            Rt.Set(nat, "ext", Rt.Fn((self, argc, a0, a1, a2, a3, rest) =>
            {
                var r = Rt.Call(orig, self, a0, a1);
                if (a1.O is JsObject o && o.GetOwn("slpTag", out var tv))
                {
                    SleepLink l;
                    lock (Waiting) { if (Waiting.TryGetValue(Rt.ToNum(tv), out l)) Waiting.Remove(l.Tag); }
                    l?.Bind(a0);
                }
                return r;
            }, 2, "ext", false));
            Rt.Set(nat, "__slp", true);
        }

        void Bind(V id)
        {
            var c = Rt.Invoke(Rt.G("__native"), "ctl", id); if (c.IsNullish) return;
            var I = Rt.Get(c, "_I"); if (I.IsNullish) return;
            _I = I;
            _E = Rt.NewObj(N);
            Array.Clear(_added, 0, N);
            Rt.Set(I, "ext", _E);
            // its own floor shadow off (the game draws one on the mattress)
            var sh = Rt.Get(I, "shadow"); if (!sh.IsNullish) Rt.Invoke(sh, "setAttribute", "display", "none");
            if (!Mama)
            {
                var pg = Rt.Get(I, "pg"); var prop = pg.IsNullish ? default : Rt.Get(pg, "prop");
                if (!prop.IsNullish)
                {
                    string c0 = SleepArt.PC[Colour % SleepArt.PC.Length][0], c1 = SleepArt.PC[Colour % SleepArt.PC.Length][1];
                    Rt.Set(prop, "innerHTML", $"<g data-lt=\"1\" display=\"none\"><path stroke=\"{SleepArt.BR}\" stroke-width=\"1.9\" stroke-linejoin=\"round\" fill=\"{c0}\"/><path fill=\"{c1}\" opacity=\".95\"/><path fill=\"none\" stroke=\"{c1}\" stroke-width=\"2.4\" stroke-linecap=\"round\"/><path fill=\"none\" stroke=\"{c1}\" stroke-width=\"2.4\" stroke-linecap=\"round\"/><path fill=\"none\" stroke=\"#fff\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\".9\"/></g>");
                    _g = Rt.Get(prop, "firstChild");
                    if (Rt.Get(_g, "childNodes").O is JsArray k && k.Len >= 5) { _p0 = k.At(0); _p1 = k.At(1); _p2 = k.At(2); _p3 = k.At(3); _p4 = k.At(4); }
                    else _g = default;
                }
                Rt.Set(I, "propK", -1.5); Rt.Set(I, "propArm", "armL");
            }
            _state = int.MinValue; _shown = false;
            Rt.Set(I, "propFn", Rt.Fn((self, argc, a0, a1, a2, a3, rest) => { Prop(a0); return ""; }, 2, "slp", false));
            Ready = true;
        }

        // ---- every frame (the realm's thread, no step running) ----------------------------------------------------------------
        /// <summary>The game's numbers in, the last step's out: for each link (not linked yet: skipped).</summary>
        public static void Commit(List<SleepLink> links)
        {
            try { Install(); } catch (Exception) { return; }   // (no realm yet: the tools before the rig's booted)
            for (int i = 0; i < links.Count; i++) links[i].CommitOne();
        }
        void CommitOne()
        {
            if (!Ready || _E == null) return;
            for (int i = 0; i < N; i++)
            {
                double v = Ext[i];
                if (double.IsNaN(v) || double.IsInfinity(v)) v = 0;
                // (a channel at 0 is as good as none: the rig's pose has them all at rest, and adds; so one once there stays)
                if (v == 0 && !_added[i]) continue;
                if (_added[i] && _ext[i] == v) continue;
                _ext[i] = v; _added[i] = true;
                _E.Put(Names[i], v);
            }
            _show = Show; _spin = Spinning; _ga = Ga; _gb = Gb; _bend = Bend; _st = St; _pa = Pa;
            _wx = Wx; _wy = Wy; _ws = Ws; _wr = Wr; _wpv = Wpv;
            HasG = _hasG; Gx = _gx; Gy = _gy; GcX = _gcx; GcY = _gcy; GGa = _oga; GWx = _owx; GWy = _owy; GWs = _ows; GWr = _owr; GWpv = _owpv;
            HasPaw = _hasPaw; PawX = _pawX; PawY = _pawY;
        }

        // ---- the rig's propFn (inside the step, after its drawing: its paws are this frame's) ------------------------------
        const double PL = 43, PW = 27;
        static readonly CultureInfo Ci = CultureInfo.InvariantCulture;

        void Prop(V I)
        {
            var W = Rt.Get(I, "W");
            V pl = W.IsNullish ? default : Rt.Get(W, "pawL"), pr = W.IsNullish ? default : Rt.Get(W, "pawR");
            bool paws = !pl.IsNullish && !pr.IsNullish;
            double ax = paws ? Rt.ToNum(Rt.GetIdx(pl, 0)) : double.NaN, ay = paws ? Rt.ToNum(Rt.GetIdx(pl, 1)) : 0;
            double bx = paws ? Rt.ToNum(Rt.GetIdx(pr, 0)) : 0, by = paws ? Rt.ToNum(Rt.GetIdx(pr, 1)) : 0;
            if (double.IsNaN(ax + ay + bx + by)) paws = false;
            if (Mama) { _hasPaw = paws; if (paws) { _pawX = ax; _pawY = ay; } return; }
            // under the front paw: the arm drawn first of those over the head (squad.js rigProp's propArm; the rig's order is
            // the last frame's)
            string o = Rt.ToStr(Rt.Get(I, "order"));
            int l = o.IndexOf("armL", StringComparison.Ordinal), r = o.IndexOf("armR", StringComparison.Ordinal), h = o.IndexOf("head", StringComparison.Ordinal);
            bool nl = l > h, nr = r > h;
            Rt.Set(I, "propArm", nl == nr ? (l < r ? "armL" : "armR") : nl ? "armL" : "armR");
            // an upper arm is there or it isn't (the rig fades it in as the paw moves off: a half-faded one left a grey smudge
            // on the pillow; squad.js pillows())
            var E = Rt.Get(I, "E"); var arms = E.IsNullish ? default : Rt.Get(E, "armT");
            if (arms.O is JsArray at)
                for (int i = 0; i < at.Len; i++)
                {
                    var e = at.At(i); if (e.IsNullish) continue;
                    double op = Rt.ToNum(Rt.Invoke(e, "getAttribute", "opacity"));
                    if (op == 0 || op == 1) continue;
                    string on = op > 0.4 ? "1" : "0";
                    Rt.Invoke(e, "setAttribute", "opacity", on);
                    if (Rt.Get(I, "olTubes").O is JsArray tl)
                        for (int j = 0; j < tl.Len; j++) { var t = tl.At(j); if (ReferenceEquals(Rt.Get(t, "e").O, e.O)) { var tp = Rt.Get(t, "p"); if (!tp.IsNullish) Rt.Invoke(tp, "setAttribute", "opacity", on); } }
                }
            if (_g.IsNullish) return;
            if (!_show || !paws || _pa <= 0.02 || Rt.Get(I, "olEls").IsNullish)
            {
                _hasG = false;
                if (_shown) { _shown = false; Rt.Invoke(_g, "setAttribute", "display", "none"); }
                return;
            }
            double rad = _ga * Math.PI / 180, ux = Math.Sin(rad), uy = -Math.Cos(rad), side = 0.5 + 0.5 * Clamp(ux * 1.7, -1, 1);
            double mx = (ax + bx) / 2, my = (ay + by) / 2 + (Bolster ? 4 : 6), ox = ax + (bx - ax) * side, oy = ay + (by - ay) * side;
            double px = mx + (ox - mx) * _gb, py = my + (oy - my) * _gb, thin = 1, off = (PL / 2 - 4) + (9 - (PL / 2 - 4)) * _gb;
            // spinning: it goes round with the paws, out in front of him, thin when it's side-on to us
            if (_spin) { double q = Clamp((mx - 50) / 13, -1, 1); px = mx + q * 11; thin = Math.Max(0.42, Math.Sqrt(1 - q * q * 0.85)); }
            double len = Bolster ? Clamp((Math.Abs(bx - ax) + 12) / PL, 0.9, 1.75) : 1, wid = Bolster ? 0.78 : 1;
            _gx = px - ux * off * len; _gy = py - uy * off * len; _gcx = px + ux * (PL / 2 - 4 - off); _gcy = py + uy * (PL / 2 - 4 - off);
            _oga = _ga; _owx = _wx; _owy = _wy; _ows = _ws; _owr = _wr; _owpv = _wpv; _hasG = true;
            // its bend, in states
            int s = (int)Math.Round(Clamp(_bend, -21, 21) / 1.5);
            if (s != _state)
            {
                _state = s; var d = BendPaths(s);
                Rt.Invoke(_p0, "setAttribute", "d", d[0]); Rt.Invoke(_p1, "setAttribute", "d", d[1]); Rt.Invoke(_p2, "setAttribute", "d", d[2]);
                Rt.Invoke(_p3, "setAttribute", "d", d[3]); Rt.Invoke(_p4, "setAttribute", "d", d[4]);
            }
            double sx = _pa * (2 - _st) * wid, sy = _pa * _st * thin * len;
            _sb.Clear().Append("translate(").Append(_gx.ToString("0.#", Ci)).Append(' ').Append(_gy.ToString("0.#", Ci)).Append(") rotate(").Append(_ga.ToString("0.#", Ci))
                .Append(") scale(").Append(sx.ToString("0.###", Ci)).Append(' ').Append(sy.ToString("0.###", Ci)).Append(')');
            Rt.Invoke(_g, "setAttribute", "transform", _sb.ToString());
            if (!_shown) { _shown = true; Rt.Invoke(_g, "setAttribute", "display", "inline"); }
        }

        static double Clamp(double v, double a, double b) => v < a ? a : v > b ? b : v;

        // the pillow bent b (squad.js pillow()): its five paths, made once per state
        static readonly Dictionary<int, string[]> Bends = new Dictionary<int, string[]>();
        static string[] BendPaths(int state)
        {
            lock (Bends)
            {
                if (Bends.TryGetValue(state, out var d)) return d;
                double b = state * 1.5, w = PW / 2;
                double X(double u, double sd) => sd * w * (0.86 + 0.2 * Math.Sin(Math.PI * u)) + b * u * u;
                double Y(double u) => 4 - PL * u + Math.Abs(b) * 0.25 * u * u;
                string f(double v) => v.ToString("0.#", Ci);
                double tLx = X(1, -0.98), tLy = Y(1) + b * 0.16, tRx = X(1, 0.98), tRy = Y(1) - b * 0.16;
                d = new[]
                {
                    $"M{f(X(0, -0.96))} {f(Y(0))} C{f(X(0.35, -1.22))} {f(Y(0.35))} {f(X(0.7, -1.22))} {f(Y(0.7))} {f(tLx - 1)} {f(tLy)} Q{f(b)} {f(Y(1) - 4.5)} {f(tRx + 1)} {f(tRy)} C{f(X(0.7, 1.22))} {f(Y(0.7))} {f(X(0.35, 1.22))} {f(Y(0.35))} {f(X(0, 0.96))} {f(Y(0))} Q0 {f(Y(0) + 4)} {f(X(0, -0.96))} {f(Y(0))}Z",
                    $"M{f(X(0.04, 0.2))} {f(Y(0.02))} Q{f(X(0.5, 0.62))} {f(Y(0.5))} {f(X(0.96, 0.34))} {f(Y(0.95))} L{f(tRx - 2)} {f(tRy + 3)} Q{f(X(0.5, 1.16))} {f(Y(0.5))} {f(X(0.04, 0.82))} {f(Y(0.03))}Z",
                    $"M{f(X(0.16, -0.86))} {f(Y(0.16))} Q{f(X(0.18, 0))} {f(Y(0.16) + 3)} {f(X(0.16, 0.86))} {f(Y(0.16))}",
                    $"M{f(X(0.84, -0.86))} {f(Y(0.84))} Q{f(X(0.82, 0))} {f(Y(0.84) - 3)} {f(X(0.84, 0.86))} {f(Y(0.84))}",
                    $"M{f(X(0.4, -0.66))} {f(Y(0.4))} Q{f(X(0.62, -0.78))} {f(Y(0.62))} {f(X(0.84, -0.62))} {f(Y(0.84))}",
                };
                Bends[state] = d;
                return d;
            }
        }
    }
}
