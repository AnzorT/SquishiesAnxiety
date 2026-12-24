// Rig functions done natively (tools/unity/rig/jsc.mjs NATIVE: the compiled script gets these instead of its own body),
// each giving exactly what the JS gives. 2026-11-27, Squish Hop on the Galaxy A15 (PerfLab jsprof): rive-rig's `hull`
// (the convex hull of a part's outline points: the arms, legs, ears) took ~3 ms of the rig's 15 ms a frame, its sort's
// comparator called ~5,000 times a frame through the JS.
using System;

namespace SquishSquad.Creatures.Js
{
    public static class Natives
    {
        // rive-rig.js:
        //   const hull = P => { P = P.slice().sort((a, b) => a[0] - b[0] || a[1] - b[1]); const cr = (o, a, b) =>
        //     (a[0] - o[0]) * (b[1] - o[1]) - (a[1] - o[1]) * (b[0] - o[0]), lo = [], up = [];
        //     for (const p of P) { while (lo.length >= 2 && cr(lo[lo.length - 2], lo[lo.length - 1], p) <= 0) lo.pop(); lo.push(p); }
        //     for (let i = P.length - 1; i >= 0; i--) { const p = P[i]; while (up.length >= 2 && cr(up[up.length - 2], up[up.length - 1], p) <= 0) up.pop(); up.push(p); }
        //     up.pop(); lo.pop(); return lo.concat(up); };
        // Each point's x and y read once (they're numbers), the same stable merge sort as Array.prototype.sort here
        // (Rt.Builtins MergeSort: the same order whatever the comparator says), the same double arithmetic.
        public static JsFn HullFn, InsideFn, SegDistFn;
        internal static void Boot()
        {
            HullFn = (s, n, a, b, c, d, r) => Hull(a);
            InsideFn = (s, n, a, b, c, d, r) => Inside(a, Rt.ToNum(b), Rt.ToNum(c)) ? V.True : V.False;
            SegDistFn = (s, n, a, b, c, d, r) => (V)SegDist(a, Rt.ToNum(b), Rt.ToNum(c));
        }

        // ---- the creatures' moves, packed (2026-12-21). rive-rig.js keeps every move of every creature in STATES, each a
        // `k` of tracks, each track a list of keyframes [t, v, 'ease']: after the boot ~1.4 million small arrays the
        // garbage collector marks at every collection (its pauses: the yard games' 50-300 ms frames, OPTIMIZATION.md
        // round 7). PackTracks turns each track into one array of numbers (JsArray.TryPack); kv reads it as it is.
        // Nothing else changes: code that reads a packed track any other way gets its keyframes back (JsArray.Unpack).

        /// <summary>The eases seen in packed tracks ('io', 's', 'o'...), by the number a packed keyframe keeps.</summary>
        internal static string[] Eases = new string[8];
        static int _nEases;
        static readonly System.Collections.Generic.Dictionary<string, int> _easeCode = new System.Collections.Generic.Dictionary<string, int>();
        internal static double EaseCode(string e)
        {
            lock (_easeCode)
            {
                if (_easeCode.TryGetValue(e, out int c)) return c;
                if (_nEases == Eases.Length) { var a = new string[_nEases * 2]; Array.Copy(Eases, a, _nEases); Eases = a; }
                Eases[_nEases] = e; _easeCode[e] = _nEases;
                return _nEases++;
            }
        }
        /// <summary>Tracks packed so far / packed tracks that were read some other way and unpacked (the realm's whole life).</summary>
        public static int PackedTracks, PackedKeys, Unpacked;
        /// <summary>Off: no track packed (rig-test PACK=0, PerfLab packs=0), as before 2026-12-21.</summary>
        public static bool Pack = Environment.GetEnvironmentVariable("PACK") != "0";
        static V _ez;   // rive-rig.js's EZ (window.RiveRig.EZ: the object kv's own EZ is)

        /// <summary>Packs every move's tracks in window.RiveRig.STATES (RigHost, after the boot). Returns the tracks packed.</summary>
        public static int PackTracks()
        {
            if (!Pack) return 0;
            var rr = Rt.G("RiveRig");
            if (!rr.IsObj) return 0;
            var ez = Rt.Get(rr, "EZ"); var states = Rt.Get(rr, "STATES");
            if (!ez.IsObj || !states.IsObj) return 0;
            _ez = ez;
            int n = 0;
            var so = (JsObject)states.O;
            foreach (var name in so.OwnKeys(true))
            {
                if (!so.GetOwn(name, out var st) || !st.IsObj || st.IsArr) continue;
                if (!((JsObject)st.O).GetOwn("k", out var k) || !k.IsObj || k.IsArr) continue;
                var ko = (JsObject)k.O;
                foreach (var ch in ko.OwnKeys(true))
                {
                    if (!ko.GetOwn(ch, out var tr) || tr.B != V.BArr) continue;
                    var a = tr.AsArr;
                    if (a.Packed != null) continue;
                    if (a.TryPack()) { n++; PackedKeys += a.Len; }
                }
            }
            PackedTracks += n;
            return n;
        }

        // rive-rig.js:
        //   const kv = (K, t) => { if (t <= K[0][0]) return K[0][1]; for (let i = 1; i < K.length; i++) { const b = K[i];
        //     if (t <= b[0]) { const a = K[i - 1]; return a[1] + (b[1] - a[1]) * EZ[b[2] || 'io']((t - a[0]) / Math.max(1, b[0] - a[0])); } }
        //     return K[K.length - 1][1]; };
        // jsc.mjs WRAP: the compiled kv is handed here; a packed track (and a number t) is read here, the same arithmetic in
        // the same order (Rt.Max, Rt.Add, the ease called through EZ as the JS calls it); anything else goes to the compiled kv.
        public static V KvWrap(V orig)
        {
            JsFn inner = ((JsFunction)orig.O).Fn;
            return Rt.Fn((s, n, a, b, c, d, r) =>
            {
                if (a.B == V.BArr && b.IsNum) { var k = a.AsArr; var p = k.Packed; if (p != null) return Kv(p, k.Len, b.D); }
                return inner(s, n, a, b, c, d, r);
            }, 2, "kv", true);
        }
        static V Kv(double[] p, int n, double t)
        {
            if (t <= p[0]) return p[1];
            for (int i = 1; i < n; i++)
            {
                int j = i * 3;
                double bt = p[j];
                if (t <= bt)
                {
                    int h = j - 3;
                    double at = p[h], av = p[h + 1], bv = p[j + 1], e = p[j + 2];
                    string ease = e < 0 ? null : Eases[(int)e];
                    V key = string.IsNullOrEmpty(ease) ? (V)"io" : (V)ease;
                    return Rt.Add((V)av, (V)((bv - av) * Rt.ToNum(Rt.InvokeK(_ez, key, (V)((t - at) / Rt.Max(1D, bt - at))))));
                }
            }
            return p[(n - 1) * 3 + 1];
        }

        [ThreadStatic] static double[] _x, _y;
        [ThreadStatic] static int[] _ord, _tmp, _lo, _up;
        [ThreadStatic] static V[] _pts;   // (2026-12-04: the points, kept between calls: a new V[n] a call was garbage)

        static V Hull(V pv)
        {
            if (!(pv.O is JsArray P)) throw Rt.TypeErr("P.slice is not a function");
            int n = P.Len;
            if (_x == null || _x.Length < n) { int m = Math.Max(64, n * 2); _x = new double[m]; _y = new double[m]; _ord = new int[m]; _tmp = new int[m]; _lo = new int[m]; _up = new int[m]; _pts = new V[m]; }
            // (the thread's arrays read once: each [ThreadStatic] read is a call into IL2CPP's thread data, and the sort's
            // comparator and the walk's cross product read them thousands of times a frame: 2026-11-27, simpleperf)
            double[] x = _x, y = _y; int[] ord = _ord, lo = _lo, up = _up;
            var pts = _pts;
            for (int i = 0; i < n; i++)
            {
                var p = P.At(i);
                // (sort puts undefined and holes last without comparing them, and the walk then reads p[0] of one:
                // a TypeError, as the JS)
                if (p.IsNullish || p.IsHole) throw Rt.TypeErr("Cannot read properties of undefined (reading '0')");
                pts[i] = p;
                x[i] = Rt.ToNum(Rt.GetI(p, 0)); y[i] = Rt.ToNum(Rt.GetI(p, 1));
                ord[i] = i;
            }
            MergeSort(ord, _tmp, 0, n, x, y);
            int nl = 0, nu = 0;
            for (int k = 0; k < n; k++)
            {
                int p = ord[k];
                while (nl >= 2 && Cr(lo[nl - 2], lo[nl - 1], p, x, y) <= 0) nl--;
                lo[nl++] = p;
            }
            for (int k = n - 1; k >= 0; k--)
            {
                int p = ord[k];
                while (nu >= 2 && Cr(up[nu - 2], up[nu - 1], p, x, y) <= 0) nu--;
                up[nu++] = p;
            }
            if (nu > 0) nu--;
            if (nl > 0) nl--;
            var o = new V[nl + nu];
            for (int i = 0; i < nl; i++) o[i] = pts[lo[i]];
            for (int i = 0; i < nu; i++) o[nl + i] = pts[up[i]];
            return new JsArray(o).V;
        }

        // snack-3d.js (2026-11-28, a snack's mount: nori ~100 ms of the PC's JS, ~6,000 calls of these two walking its
        // outline through the JS's boxed values; Ping-Pong's sheet with a snack opponent took ~3 s on the A15):
        //   const inside = (O, x, y) => { let c = false; for (let i = 0, j = O.length - 1; i < O.length; j = i++) { const a = O[i],
        //     b = O[j]; if ((a[1] > y) !== (b[1] > y) && x < (b[0] - a[0]) * (y - a[1]) / (b[1] - a[1]) + a[0]) c = !c; } return c; };
        //   const segDist = (O, x, y) => { let m = 1e9; for (let i = 0; i < O.length; i++) { const a = O[i], b = O[(i + 1) % O.length],
        //     vx = b[0] - a[0], vy = b[1] - a[1], L = vx * vx + vy * vy || 1, t = clamp(((x - a[0]) * vx + (y - a[1]) * vy) / L, 0, 1),
        //     dx = a[0] + vx * t - x, dy = a[1] + vy * t - y, d = dx * dx + dy * dy; if (d < m) m = d; } return Math.sqrt(m); };
        //   (its clamp: v < a ? a : v > b ? b : v)
        // The points' x and y read once each, the same double arithmetic in the same order (NaN goes the same way).

        // (the last outline's points kept: sdist asks inside and then segDist of the same one, thousands of times a mount,
        // and snack-3d.js never changes an outline array once it's made: its outlines come from resample / offset /
        // S.outline, each a new array of new points)
        [ThreadStatic] static double[] _px, _py;
        [ThreadStatic] static JsArray _lastO;
        [ThreadStatic] static int _lastN;
        static int Points(V ov, out double[] px, out double[] py)
        {
            if (!(ov.O is JsArray O)) throw Rt.TypeErr("Cannot read properties of undefined (reading 'length')");
            int n = O.Len;
            if (ReferenceEquals(O, _lastO) && n == _lastN) { px = _px; py = _py; return n; }
            _lastO = null;
            if (_px == null || _px.Length < n) { _px = new double[Math.Max(128, n * 2)]; _py = new double[_px.Length]; }
            px = _px; py = _py;
            for (int i = 0; i < n; i++)
            {
                var p = O.At(i);
                if (p.IsNullish || p.IsHole) throw Rt.TypeErr("Cannot read properties of undefined (reading '1')");
                px[i] = Rt.ToNum(Rt.GetI(p, 0)); py[i] = Rt.ToNum(Rt.GetI(p, 1));
            }
            _lastO = O; _lastN = n;
            return n;
        }

        static bool Inside(V ov, double x, double y)
        {
            int n = Points(ov, out var px, out var py);
            bool c = false;
            for (int i = 0, j = n - 1; i < n; j = i++)
            {
                double a0 = px[i], a1 = py[i], b0 = px[j], b1 = py[j];
                if ((a1 > y) != (b1 > y) && x < (b0 - a0) * (y - a1) / (b1 - a1) + a0) c = !c;
            }
            return c;
        }

        static double SegDist(V ov, double x, double y)
        {
            int n = Points(ov, out var px, out var py);
            double m = 1e9;
            for (int i = 0; i < n; i++)
            {
                int k = (i + 1) % n;
                double a0 = px[i], a1 = py[i], b0 = px[k], b1 = py[k];
                double vx = b0 - a0, vy = b1 - a1, L = vx * vx + vy * vy;
                if (L == 0 || double.IsNaN(L)) L = 1;
                double t = ((x - a0) * vx + (y - a1) * vy) / L;
                t = t < 0 ? 0 : t > 1 ? 1 : t;
                double dx = a0 + vx * t - x, dy = a1 + vy * t - y, d = dx * dx + dy * dy;
                if (d < m) m = d;
            }
            return Math.Sqrt(m);
        }

        static double Cr(int o, int a, int b, double[] x, double[] y) => (x[a] - x[o]) * (y[b] - y[o]) - (y[a] - y[o]) * (x[b] - x[o]);

        // the comparator `a[0] - b[0] || a[1] - b[1]` as the sort reads it (Rt.Builtins SortArray: NaN is 0)
        static int Cmp(int a, int b, double[] x, double[] y)
        {
            double r = x[a] - x[b];
            if (r == 0 || double.IsNaN(r)) r = y[a] - y[b];
            return r < 0 ? -1 : r > 0 ? 1 : 0;
        }

        // Rt.Builtins MergeSort, on the points' indices
        static void MergeSort(int[] a, int[] tmp, int lo, int hi, double[] x, double[] y)
        {
            if (hi - lo < 2) return;
            if (hi - lo <= 10)
            {
                for (int i = lo + 1; i < hi; i++) { int v = a[i]; int j = i - 1; while (j >= lo && Cmp(a[j], v, x, y) > 0) { a[j + 1] = a[j]; j--; } a[j + 1] = v; }
                return;
            }
            int mid = (lo + hi) / 2;
            MergeSort(a, tmp, lo, mid, x, y); MergeSort(a, tmp, mid, hi, x, y);
            if (Cmp(a[mid - 1], a[mid], x, y) <= 0) return;
            for (int i = lo; i < hi; i++) tmp[i] = a[i];
            int p = lo, q = mid, k = lo;
            while (p < mid && q < hi) a[k++] = Cmp(tmp[q], tmp[p], x, y) < 0 ? tmp[q++] : tmp[p++];
            while (p < mid) a[k++] = tmp[p++];
            while (q < hi) a[k++] = tmp[q++];
        }
    }
}
