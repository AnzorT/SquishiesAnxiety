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
//   - its hands (2026-12-28, the user: "all characters ... their hands on the blanket and remove the other hands"): in bed its
//     own arms are off (ArmsOff: display none on what the rig draws them with, set only as it changes), the quilt's edge has a
//     pair in its own arms' colour (PawFill, PawLine: read once, as it's linked);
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
        public bool Over;                       // held up over its head in both paws: they're on it, at its lower edge
        public bool ArmsOff;                    // in bed: its own arms not drawn (they're on the quilt)
        public double Wx, Wy, Ws, Wr, Wpv;      // where its box is this frame (squad.js world())
        /// <summary>Its hands' colour and its line's (there once Ready).</summary>
        public string PawFill, PawLine;
        // ---- what the last step gave (Commit copies them out) ----------------------------------------------------------------
        public bool HasG; public double Gx, Gy, GcX, GcY, GGa, GWx, GWy, GWs, GWr, GWpv;   // (GGa: the angle it was placed at)
        public bool HasPaw; public double PawX, PawY;
        /// <summary>Its two paws and its head's top in its own 0-100 box, as last drawn (HasPts).</summary>
        public bool HasPts; public double LX, LY, RX, RY, TX, TY;

        // ---- the realm's side ------------------------------------------------------------------------------------------------
        V _I, _g, _p0, _p1, _p2, _p3, _p4;
        JsObject _E;
        readonly bool[] _added = new bool[N];
        readonly double[] _ext = new double[N];
        bool _show, _spin, _over; double _ga, _gb, _bend, _st, _pa, _wx, _wy, _ws, _wr, _wpv;
        bool _hasG; double _gx, _gy, _gcx, _gcy, _oga, _owx, _owy, _ows, _owr, _owpv;
        bool _hasPaw; double _pawX, _pawY;
        bool _hasPts; double _lx, _ly, _rx, _ry, _tx, _ty;
        int _state = int.MinValue; bool _shown, _armsOff;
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
            _state = int.MinValue; _shown = false; _armsOff = false;
            if (!Mama) { try { ArmColour(); } catch (Exception) { PawFill = null; } PawFill ??= "#f4b878"; PawLine = LineOf(PawFill); }
            Rt.Set(I, "propFn", Rt.Fn((self, argc, a0, a1, a2, a3, rest) => { Prop(a0); return ""; }, 2, "slp", false));
            Ready = true;
        }

        // ---- every frame (the realm's thread, no step running) ----------------------------------------------------------------
        /// <summary>The game's numbers in, the last step's out: for each link (not linked yet: skipped).</summary>
        public static void Commit(List<SleepLink> links)
        {
            try { Install(); } catch (Exception) { return; }   // (no realm yet: the tools before the rig's booted)
            if (_reach != Reach) { _reach = Reach; ArmExt(_reach); }
            for (int i = 0; i < links.Count; i++) links[i].CommitOne();
        }
        /// <summary>The arms' extension (rive-rig.js extOn: elsewhere a paw stays within 8 of its shoulder): on while a squishy on
        /// its own handles its pillow (SleepAlone), the rigs' own rule otherwise and once the game's gone (Release).</summary>
        public static bool Reach; static bool _reach;
        static void ArmExt(bool on) { var r = Rt.G("RiveRig"); if (!r.IsNullish) Rt.Invoke(r, "setArmExt", on ? 1 : 0); }
        /// <summary>The game is over (on the rig's thread, no step running).</summary>
        public static void Release() { Reach = false; if (_reach) { _reach = false; try { ArmExt(false); } catch (Exception) { } } }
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
            _show = Show; _spin = Spinning; _over = Over; _ga = Ga; _gb = Gb; _bend = Bend; _st = St; _pa = Pa;
            _wx = Wx; _wy = Wy; _ws = Ws; _wr = Wr; _wpv = Wpv;
            if (_armsOff != ArmsOff) { _armsOff = ArmsOff; try { Arms(!_armsOff); } catch (Exception) { } }
            HasG = _hasG; Gx = _gx; Gy = _gy; GcX = _gcx; GcY = _gcy; GGa = _oga; GWx = _owx; GWy = _owy; GWs = _ows; GWr = _owr; GWpv = _owpv;
            HasPaw = _hasPaw; PawX = _pawX; PawY = _pawY;
            HasPts = _hasPts; LX = _lx; LY = _ly; RX = _rx; RY = _ry; TX = _tx; TY = _ty;
        }

        // ---- its arms --------------------------------------------------------------------------------------------------------
        static void Show1(V e, bool on)
        {
            if (e.IsNullish) return;
            if (on) Rt.Invoke(e, "removeAttribute", "display"); else Rt.Invoke(e, "setAttribute", "display", "none");
        }
        // what a rig draws its arms with: the Pet Shop rigs' two arm groups, their shading and their faded copies (rive-rig.js
        // pg.armL / armR, lt.part, armC); the others' arm and hand shapes, the group they're in and their lines (rive-generic.js)
        void Arms(bool on)
        {
            var pg = Rt.Get(_I, "pg"); var lt = Rt.Get(_I, "lt"); var part = lt.IsNullish ? default : Rt.Get(lt, "part"); var copy = Rt.Get(_I, "armC");
            foreach (var k in new[] { "armL", "armR" })
            {
                if (!pg.IsNullish) Show1(Rt.Get(pg, k), on);
                if (!part.IsNullish) { var q = Rt.Get(part, k); if (!q.IsNullish) Show1(Rt.Get(q, "g"), on); }
                if (!copy.IsNullish) { var c = Rt.Get(copy, k); if (!c.IsNullish) { Show1(Rt.Get(c, "a"), on); Show1(Rt.Get(c, "q"), on); } }
            }
            if (!(Rt.Get(_I, "items").O is JsArray items)) return;
            for (int i = 0; i < items.Len; i++)
            {
                var q = items.At(i); if (q.IsNullish || !IsArm(q)) continue;
                foreach (var k in new[] { "e", "hnd", "gl", "rim" }) Show1(Rt.Get(q, k), on);
                var e = Rt.Get(q, "e");
                if (Rt.Get(_I, "olEls").O is JsArray ol)
                    for (int j = 0; j < ol.Len; j++) { var o = ol.At(j); if (ReferenceEquals(Rt.Get(o, "e").O, e.O)) { Show1(Rt.Get(o, "use"), on); Show1(Rt.Get(o, "fo"), on); } }
            }
            // (Pip's flippers, 3D paddles in groups of their own)
            var pq = Rt.Get(_I, "pq"); if (!pq.IsNullish && Rt.Get(pq, "fl").O is JsArray fl) for (int i = 0; i < fl.Len; i++) Show1(Rt.Get(fl.At(i), "g"), on);
            if (Rt.Get(_I, "tubes").O is JsArray tubes)
                for (int i = 0; i < tubes.Len; i++)
                {
                    var t = tubes.At(i); if (t.IsNullish) continue;
                    Show1(t, on);
                    if (Rt.Get(_I, "olTubes").O is JsArray tl)
                        for (int j = 0; j < tl.Len; j++) { var o = tl.At(j); if (ReferenceEquals(Rt.Get(o, "e").O, t.O)) Show1(Rt.Get(o, "p"), on); }
                }
        }
        static bool IsArm(V q)
        {
            string r = Rt.ToStr(Rt.Get(q, "role"));
            return r == "arm" || r == "hand" || r == "pgFlip" || r == "side" && Rt.Truthy(Rt.Get(q, "limb"));
        }
        // its arms' colour: the one the rig stretches an arm with (a flat one, from the arm's own), else an arm-like limb's or
        // its body's own fill
        void ArmColour()
        {
            var E = Rt.Get(_I, "E"); var t = E.IsNullish ? default : Rt.Get(E, "armT");
            if (!(t.O is JsArray)) t = Rt.Get(_I, "tubes");
            if (t.O is JsArray a)
                for (int i = 0; i < a.Len && PawFill == null; i++) if (!a.At(i).IsNullish) PawFill = Hex(Rt.ToStr(Rt.Invoke(a.At(i), "getAttribute", "stroke")));
            if (PawFill != null || !(Rt.Get(_I, "items").O is JsArray items)) return;
            foreach (var body in new[] { false, true })
                for (int i = 0; i < items.Len; i++)
                {
                    var q = items.At(i); if (q.IsNullish) continue;
                    if (body ? !(Rt.ToStr(Rt.Get(q, "role")) is "head" or "body") : !IsArm(q)) continue;
                    if ((PawFill = FillOf(Rt.Get(q, "e"))) != null) return;
                }
        }
        // a shape's colour: its fill, or its gradient's stop past the middle (rive-generic.js tubeCol)
        static string FillOf(V e)
        {
            if (e.IsNullish) return null;
            string f = Rt.ToStr(Rt.Invoke(e, "getAttribute", "fill"));
            int h = f.IndexOf("url(#", StringComparison.Ordinal);
            if (h < 0) return Hex(f);
            string id = f.Substring(h + 5, f.IndexOf(')', h) - h - 5);
            var svg = Rt.Get(e, "ownerSVGElement"); var g = svg.IsNullish ? default : Rt.Invoke(svg, "querySelector", "[id=\"" + id + "\"]");
            if (g.IsNullish || !(Rt.Get(g, "childNodes").O is JsArray k)) return null;
            var stops = new List<string>();
            for (int i = 0; i < k.Len; i++) { var c = Hex(Rt.ToStr(Rt.Invoke(k.At(i), "getAttribute", "stop-color"))); if (c != null) stops.Add(c); }
            return stops.Count == 0 ? null : stops[Math.Min(stops.Count - 1, (int)(stops.Count * 0.6))];
        }
        static string Hex(string c)
        {
            if (string.IsNullOrEmpty(c)) return null;
            if (c.StartsWith("rgb", StringComparison.Ordinal))
            {
                var n = c.Substring(c.IndexOf('(') + 1).TrimEnd(')').Split(','); if (n.Length < 3) return null;
                string o = "#"; for (int i = 0; i < 3; i++) o += ((int)Math.Max(0, Math.Min(255, double.Parse(n[i], Ci)))).ToString("x2", Ci);
                return o;
            }
            if (c.StartsWith("hsl", StringComparison.Ordinal))   // (Aurora's: its colours drift)
            {
                var n = c.Substring(c.IndexOf('(') + 1).TrimEnd(')').Replace("%", "").Split(','); if (n.Length < 3) return null;
                return FromHsl(double.Parse(n[0], Ci) / 360, double.Parse(n[1], Ci) / 100, double.Parse(n[2], Ci) / 100);
            }
            if (c[0] != '#') return null;
            if (c.Length == 4) c = "#" + c[1] + c[1] + c[2] + c[2] + c[3] + c[3];
            return c.Length == 7 ? c : null;
        }
        /// <summary>A colour's outline: a darker one of its own hue (rive-rig.js lineOf, the line round every shape of the rig).</summary>
        public static string LineOf(string c)
        {
            double r = Convert.ToInt32(c.Substring(1, 2), 16) / 255.0, g = Convert.ToInt32(c.Substring(3, 2), 16) / 255.0, b = Convert.ToInt32(c.Substring(5, 2), 16) / 255.0;
            double mx = Math.Max(r, Math.Max(g, b)), mn = Math.Min(r, Math.Min(g, b)), l = (mx + mn) / 2, h = 0, s = 0;
            if (mx != mn)
            {
                double d = mx - mn; s = l > 0.5 ? d / (2 - mx - mn) : d / (mx + mn);
                h = (mx == r ? (g - b) / d + (g < b ? 6 : 0) : mx == g ? (b - r) / d + 2 : (r - g) / d + 4) / 6;
            }
            if (s < 0.1) { h = s < 0.03 ? 0.08 : h; s = 0.22; }
            s = Math.Min(1, s * 1.12 + 0.06); l = Math.Max(0.1, Math.Min(0.42, l * 0.42));
            return FromHsl(h, s, l);
        }
        static string FromHsl(double h, double s, double l)
        {
            string F(double n) { double k = (n + h * 12) % 12, a = s * Math.Min(l, 1 - l); return ((int)Math.Round(255 * (l - a * Math.Max(-1, Math.Min(k - 3, Math.Min(9 - k, 1)))))).ToString("x2", Ci); }
            return "#" + F(0) + F(8) + F(4);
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
            V hd = W.IsNullish ? default : Rt.Get(W, "head");
            _hasPts = paws && !hd.IsNullish;
            if (_hasPts) { _lx = ax; _ly = ay; _rx = bx; _ry = by; _tx = Rt.ToNum(Rt.GetIdx(hd, 0)); _ty = Rt.ToNum(Rt.GetIdx(hd, 1)); if (double.IsNaN(_tx + _ty)) _hasPts = false; }
            // under the front paw: the arm drawn first of those over the head (squad.js rigProp's propArm; the rig's order is
            // the last frame's)
            string o = Rt.ToStr(Rt.Get(I, "order"));
            int l = o.IndexOf("armL", StringComparison.Ordinal), r = o.IndexOf("armR", StringComparison.Ordinal), h = o.IndexOf("head", StringComparison.Ordinal);
            bool nl = l > h, nr = r > h;
            Rt.Set(I, "propArm", nl == nr || _over ? (l < r ? "armL" : "armR") : nl ? "armL" : "armR");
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
            double mx = (ax + bx) / 2, my = (ay + by) / 2 + (_over ? -10 : Bolster ? 4 : 6), ox = ax + (bx - ax) * side, oy = ay + (by - ay) * side;
            double px = mx + (ox - mx) * _gb, py = my + (oy - my) * _gb, thin = 1, big = Math.Max(1, _pa), off = ((PL / 2 - 4) + (9 - (PL / 2 - 4)) * _gb) * big;   // (big: held bigger than the fight's, by the same place)
            // spinning: it goes round with the paws, out in front of him, thin when it's side-on to us
            if (_spin) { double q = Clamp((mx - 50) / 13, -1, 1); px = mx + q * 11; thin = Math.Max(0.42, Math.Sqrt(1 - q * q * 0.85)); }
            double len = Bolster ? Clamp((Math.Abs(bx - ax) + 12) / PL, 0.9, 1.75) : 1, wid = Bolster ? 0.78 : 1;
            _gx = px - ux * off * len; _gy = py - uy * off * len; _gcx = px + ux * ((PL / 2 - 4) * big - off); _gcy = py + uy * ((PL / 2 - 4) * big - off);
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
