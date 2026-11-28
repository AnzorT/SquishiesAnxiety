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
        public static readonly JsFn HullFn = (s, n, a, b, c, d, r) => Hull(a);

        [ThreadStatic] static double[] _x, _y;
        [ThreadStatic] static int[] _ord, _tmp, _lo, _up;

        static V Hull(V pv)
        {
            if (!(pv.O is JsArray P)) throw Rt.TypeErr("P.slice is not a function");
            int n = P.Len;
            if (_x == null || _x.Length < n) { int m = Math.Max(64, n * 2); _x = new double[m]; _y = new double[m]; _ord = new int[m]; _tmp = new int[m]; _lo = new int[m]; _up = new int[m]; }
            // (the thread's arrays read once: each [ThreadStatic] read is a call into IL2CPP's thread data, and the sort's
            // comparator and the walk's cross product read them thousands of times a frame: 2026-11-27, simpleperf)
            double[] x = _x, y = _y; int[] ord = _ord, lo = _lo, up = _up;
            var pts = new V[n];
            for (int i = 0; i < n; i++)
            {
                var p = P.At(i);
                // (sort puts undefined and holes last without comparing them, and the walk then reads p[0] of one:
                // a TypeError, as the JS)
                if (p.IsNullish || p.IsHole) throw Rt.TypeErr("Cannot read properties of undefined (reading '0')");
                pts[i] = p;
                x[i] = Rt.ToNum(Rt.GetIdx(p, 0)); y[i] = Rt.ToNum(Rt.GetIdx(p, 1));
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
