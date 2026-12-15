// What a GPU fills without triangulating ("stencil, then cover"): a shape is a set of polygons and a rule.
//   NonZero / EvenOdd: closed contours; each contour drawn as a triangle fan from its first point into the stencil
//     (incremented on one winding, decremented on the other, or inverted for even-odd) marks exactly the inside.
//   Union: a stroke, as pieces (one quad per segment, a polygon per join and cap), each convex; a pixel any piece
//     covers is inside, so a see-through stroke covers each pixel once, as the browser draws it.
// Then one quad over the shape's box draws the paint where the stencil says "inside", and clears it.
using System;
using System.Collections.Generic;

namespace SquishSquad.Vector
{
    public enum FillRule { NonZero, EvenOdd, Union }

    public sealed class Shape
    {
        public readonly List<List<Vec2>> Polygons = new List<List<Vec2>>();   // output px
        public FillRule Rule;
        public bool IsEmpty => Polygons.Count == 0;
        // (kept once read: the renderer asks it for every fill, and a layer's box (VectorRenderer.ContentBox) for all of
        //  its shapes again; the polygons are only added while the shape is made)
        public Box Bounds
        {
            get
            {
                if (_bn == Polygons.Count && _bn > 0) return _b;
                var b = Box.Empty;
                for (int i = 0; i < Polygons.Count; i++) { var p = Polygons[i]; for (int j = 0; j < p.Count; j++) b.Add(p[j]); }
                _b = b; _bn = Polygons.Count;
                return b;
            }
        }
        Box _b; int _bn;
        /// <summary>(Vec2Pool's: one made again) empty, with this rule.</summary>
        internal void Reset(FillRule rule) { Polygons.Clear(); Rule = rule; _b = default; _bn = 0; }
        public int PointCount { get { int n = 0; foreach (var p in Polygons) n += p.Count; return n; } }
    }

    public static class Outline
    {
        static List<Vec2> L(Vec2 a) { var l = Vec2Pool.Get(4); l.Add(a); return l; }
        static List<Vec2> L(Vec2 a, Vec2 b, Vec2 c) { var l = Vec2Pool.Get(4); l.Add(a); l.Add(b); l.Add(c); return l; }
        static List<Vec2> L(Vec2 a, Vec2 b, Vec2 c, Vec2 d) { var l = Vec2Pool.Get(4); l.Add(a); l.Add(b); l.Add(c); l.Add(d); return l; }

        public static Shape Fill(Polyline outline, bool evenOdd)
        {
            var s = Vec2Pool.NewShape(evenOdd ? FillRule.EvenOdd : FillRule.NonZero);
            foreach (var c in outline.Contours) if (c.Count >= 3) s.Polygons.Add(c);
            return s;
        }

        /// <summary>SVG's stroke-dasharray: each contour cut into dashes along its length (in px), starting `offset`
        /// into the pattern; a closed contour's last dash runs on into its first.</summary>
        public static Polyline Dash(Polyline outline, List<double> pattern, double offset)
        {
            double total = 0;
            foreach (var d in pattern) { if (d < 0) return outline; total += d; }
            if (pattern.Count == 0 || total <= 0) return outline;
            var outp = Vec2Pool.NewPolyline();
            for (int c = 0; c < outline.Contours.Count; c++)
            {
                var pts = outline.Contours[c];
                if (pts.Count < 2) continue;
                bool closed = outline.Closed.Count > c && outline.Closed[c];
                var path = Vec2Pool.Get(pts.Count); path.AddRange(pts);
                if (closed && (path[0].X != path[path.Count - 1].X || path[0].Y != path[path.Count - 1].Y)) path.Add(path[0]);
                // where in the pattern the contour starts
                double o = offset % total; if (o < 0) o += total;
                int k = 0;
                while (o >= pattern[k]) { o -= pattern[k]; k = (k + 1) % pattern.Count; }
                double left = pattern[k] - o;   // of the current dash / gap
                bool on = k % 2 == 0;
                List<Vec2> cur = on ? L(path[0]) : null;
                List<Vec2> first = null;
                bool firstOpen = on;
                for (int i = 1; i < path.Count; i++)
                {
                    var a = path[i - 1]; var b = path[i];
                    double seg = (b - a).Length, at = 0;
                    while (seg - at > left)
                    {
                        at += left;
                        var p = a + (b - a) * (at / seg);
                        if (on) { cur.Add(p); if (first == null && firstOpen) first = cur; else Emit(outp, cur); cur = null; }
                        else cur = L(p);
                        on = !on;
                        k = (k + 1) % pattern.Count;
                        left = pattern[k];
                    }
                    left -= seg - at;
                    if (on) cur.Add(b);
                }
                // a closed contour that ends in a dash and started in one: they're one dash
                if (on && cur != null)
                {
                    if (closed && first != null) { cur.AddRange(first.GetRange(1, first.Count - 1)); first = null; }
                    Emit(outp, cur);
                }
                if (first != null) Emit(outp, first);
            }
            return outp;
        }

        static void Emit(Polyline p, List<Vec2> pts)
        {
            if (pts.Count < 2) return;
            p.Contours.Add(pts);
            p.Closed.Add(false);
        }

        public enum Join { Miter, Round, Bevel }
        public enum Cap { Butt, Round, Square }

        public static Shape Stroke(Polyline outline, double width, Join join, Cap cap, double miterLimit, double tolerance)
        {
            var s = Vec2Pool.NewShape(FillRule.Union);
            double hw = width / 2;
            if (hw <= 0) return s;
            int steps = Math.Max(6, Math.Min(48, (int)Math.Ceiling(Math.PI / Math.Acos(Math.Max(-1, 1 - Math.Min(tolerance, hw) / hw)))));

            for (int ci = 0; ci < outline.Contours.Count; ci++)
            {
                var pts = Dedupe(outline.Contours[ci]);
                bool closed = outline.Closed[ci] && pts.Count > 2;
                if (pts.Count == 1)
                {
                    if (cap == Cap.Round) s.Polygons.Add(Circle(pts[0], hw, steps));
                    else if (cap == Cap.Square) s.Polygons.Add(L(pts[0] + new Vec2(-hw, -hw), pts[0] + new Vec2(hw, -hw), pts[0] + new Vec2(hw, hw), pts[0] + new Vec2(-hw, hw)));
                    continue;
                }
                if (pts.Count < 2) continue;
                int segs = closed ? pts.Count : pts.Count - 1;
                for (int i = 0; i < segs; i++)
                {
                    var a = pts[i]; var b = pts[(i + 1) % pts.Count];
                    var d = b - a; double len = d.Length; if (len < 1e-9) continue;
                    var nrm = new Vec2(-d.Y / len * hw, d.X / len * hw);
                    var ext = new Vec2(d.X / len * hw, d.Y / len * hw);
                    var a0 = a; var b0 = b;
                    if (!closed && cap == Cap.Square) { if (i == 0) a0 = a - ext; if (i == segs - 1) b0 = b + ext; }
                    s.Polygons.Add(L(a0 + nrm, b0 + nrm, b0 - nrm, a0 - nrm));
                }
                int j0 = closed ? 0 : 1, j1 = closed ? pts.Count : pts.Count - 1;
                for (int i = j0; i < j1; i++)
                {
                    var p = pts[i]; var prev = pts[(i - 1 + pts.Count) % pts.Count]; var next = pts[(i + 1) % pts.Count];
                    var d0 = p - prev; var d1 = next - p; double l0 = d0.Length, l1 = d1.Length;
                    if (l0 < 1e-9 || l1 < 1e-9) continue;
                    double cross = d0.X * d1.Y - d0.Y * d1.X;
                    if (join == Join.Round)
                    {
                        // only where the outline turns enough to open a gap between the segment quads. The gap is on the
                        // turn's outer side, between the two quads' corners: the join's disc there is a wedge as wide as
                        // the turn (the quads hold the rest of it), so the wedge is drawn, not the whole circle (on a
                        // flattened curve that's a sliver of a few points instead of 12-96 at every vertex; the same
                        // stroke: anything nearer to the vertex than to either segment lies in that wedge)
                        double dot = d0.X * d1.X + d0.Y * d1.Y;
                        if (!(Math.Abs(cross) / (l0 * l1) > 1e-4 || dot < 0)) continue;
                        double sd = cross > 0 ? -1 : 1, turn = -sd * Math.Abs(Math.Atan2(cross, dot));
                        double vx = -d0.Y / l0 * hw * sd, vy = d0.X / l0 * hw * sd;   // the outer corner of the first quad
                        int m = Math.Max(1, (int)Math.Ceiling(Math.Abs(turn) / (Math.PI / steps)));
                        var w = Vec2Pool.Get(m + 2);
                        w.Add(p);
                        for (int k = 0; k <= m; k++)
                        {
                            double a = turn * k / m, ca = Math.Cos(a), sa = Math.Sin(a);
                            w.Add(new Vec2(p.X + vx * ca - vy * sa, p.Y + vx * sa + vy * ca));
                        }
                        s.Polygons.Add(w);
                        continue;
                    }
                    if (Math.Abs(cross) < 1e-12) continue;
                    var n0 = new Vec2(-d0.Y / l0, d0.X / l0); var n1 = new Vec2(-d1.Y / l1, d1.X / l1);
                    double side = cross > 0 ? -1 : 1;
                    var o0 = p + n0 * (hw * side); var o1 = p + n1 * (hw * side);
                    var poly = L(p, o0, o1);
                    if (join == Join.Miter)
                    {
                        double cosT = n0.X * n1.X + n0.Y * n1.Y;
                        double miterLen = 1 / Math.Sqrt(Math.Max(1e-12, (1 + cosT) / 2));
                        if (miterLen <= miterLimit)
                        {
                            var mid = new Vec2(n0.X + n1.X, n0.Y + n1.Y); double ml = mid.Length;
                            if (ml > 1e-12) { poly.Clear(); poly.Add(p); poly.Add(o0); poly.Add(p + mid * (hw * side * miterLen / ml)); poly.Add(o1); }
                        }
                    }
                    s.Polygons.Add(poly);
                }
                if (!closed && cap == Cap.Round) { s.Polygons.Add(Circle(pts[0], hw, steps)); s.Polygons.Add(Circle(pts[pts.Count - 1], hw, steps)); }
            }
            return s;
        }

        // (a method, not a local function: that was a closure object every stroke)
        static List<Vec2> Circle(Vec2 c, double hw, int steps) { var l = Vec2Pool.Get(steps * 2); for (int i = 0; i < steps * 2; i++) { double a = Math.PI * i / steps; l.Add(new Vec2(c.X + hw * Math.Cos(a), c.Y + hw * Math.Sin(a))); } return l; }

        static List<Vec2> Dedupe(List<Vec2> c)
        {
            var o = Vec2Pool.Get(c.Count);
            foreach (var p in c) if (o.Count == 0 || Math.Abs(o[o.Count - 1].X - p.X) > 1e-6 || Math.Abs(o[o.Count - 1].Y - p.Y) > 1e-6) o.Add(p);
            return o;
        }
    }
}
