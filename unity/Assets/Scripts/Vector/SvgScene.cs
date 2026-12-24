// A creature frame's SVG as something a renderer draws: a tree of filled shapes (polygons and a fill rule, see
// Outline.cs, each with its paint and opacity) and layers (group opacity, clip paths, masks, filters), in output pixels. The rules are SVG's:
// inherited fill / stroke properties, opacity on the element, a group with opacity, clip-path, mask or filter drawn
// as one layer, clip paths in the user space of the element that uses them. Also `mix-blend-mode: plus-lighter`
// (canvas's 'lighter', Screens/Chests/Canvas2D.cs): every node the element draws into its parent adds onto it; and
// `isolation: isolate`: the element is a layer of its own.
using System;
using System.Collections.Generic;

namespace SquishSquad.Vector
{
    public abstract class RenderNode { }

    public sealed class FillNode : RenderNode
    {
        public Shape Shape;
        public Paint Paint;
        public float Opacity = 1;
        public bool Additive;         // plus-lighter: added onto what's under it (premultiplied), not drawn over it
        public Box UserBox;           // the shape's box in its user space (objectBoundingBox gradients)
        public Affine UserToPx;       // its user space to output px (gradients are evaluated in user space)
    }

    public sealed class LayerNode : RenderNode
    {
        public readonly List<RenderNode> Children = new List<RenderNode>();
        public float Opacity = 1;
        public bool Additive;           // plus-lighter: composited by adding onto the layer below, not over it
        public List<Shape> Clip;        // the clip's coverage (the union of these shapes), or null
        public LayerNode Mask;          // drawn on its own: its luminance x alpha multiplies this layer
        public Box MaskRegionPx = Box.Empty;
        public SvgNode Filter;          // the <filter> element, interpreted by the renderer
        public Affine UserToPx = Affine.Identity;
        public Box UserBox = Box.Empty; // the element's box in its user space (filter / mask regions in objectBoundingBox units)
        /// <summary>(Logs) the element's tag and id ("g#ear"); made only when read (a string each layer each frame was garbage).</summary>
        public string Name { get => _name ?? (Id != null ? Tag + "#" + Id : Tag); set { _name = value; Tag = null; Id = null; } }
        string _name;
        internal string Tag, Id;
    }

    public sealed class SvgScene
    {
        public LayerNode Root;
        public readonly Dictionary<string, SvgNode> Ids = new Dictionary<string, SvgNode>();
        public double Tolerance = Geometry.DefaultTolerance;
        /// <summary>The pixel size of a picture an &lt;image&gt; names (for preserveAspectRatio); unknown: drawn as "none".</summary>
        public Func<string, (int w, int h)?> ImageSize;

        sealed class Style
        {
            public string Fill = "#000", Stroke = "none", FillRule = "nonzero", LineJoin = "miter", LineCap = "butt", Color = "#000", Visibility = "visible";
            public float FillOpacity = 1, StrokeOpacity = 1, StrokeWidth = 1, MiterLimit = 4;
            public void Defaults() { Fill = "#000"; Stroke = "none"; FillRule = "nonzero"; LineJoin = "miter"; LineCap = "butt"; Color = "#000"; Visibility = "visible"; FillOpacity = 1; StrokeOpacity = 1; StrokeWidth = 1; MiterLimit = 4; }
            public void CopyFrom(Style o) { Fill = o.Fill; Stroke = o.Stroke; FillRule = o.FillRule; LineJoin = o.LineJoin; LineCap = o.LineCap; Color = o.Color; Visibility = o.Visibility; FillOpacity = o.FillOpacity; StrokeOpacity = o.StrokeOpacity; StrokeWidth = o.StrokeWidth; MiterLimit = o.MiterLimit; }
        }
        // (2026-12-04) an element's style is needed only while the scene is made: the thread's own, handed out in order and
        // all taken back when its Compile returns (one Style an element each frame was garbage)
        [ThreadStatic] static List<Style> _styles;
        [ThreadStatic] static int _stylesUsed;
        static Style NextStyle()
        {
            var l = _styles ??= new List<Style>();
            if (_stylesUsed < l.Count) return l[_stylesUsed++];
            var s = new Style(); l.Add(s); _stylesUsed++; return s;
        }
        static Style NewStyle() { var s = NextStyle(); s.Defaults(); return s; }

        // the outermost <svg> mapped onto a box of `size` px (viewBox, preserveAspectRatio xMidYMid meet)
        public static SvgScene Compile(SvgNode root, double width, double height) => Compile(root, width, height, Affine.Identity);

        // `outer` maps the <svg>'s width x height box into the output (e.g. a margin for parts drawn outside it)
        public static SvgScene Compile(SvgNode root, double width, double height, Affine outer) => Compile(root, width, height, outer, null);

        public static SvgScene Compile(SvgNode root, double width, double height, Affine outer, Func<string, (int w, int h)?> imageSize)
        {
            // (a lent Vec2Pool: the scene and all it's made of are made again in place next time, after pool.Recycle)
            var pool = Vec2Pool.Current;
            SvgScene sc;
            if (pool != null) { sc = pool.Scenes.Get(); sc.Ids.Clear(); sc._gradients.Clear(); sc.Tolerance = Geometry.DefaultTolerance; sc.ImageSize = imageSize; }
            else sc = new SvgScene { ImageSize = imageSize };
            int styles0 = _stylesUsed;
            try
            {
                Index(root, sc.Ids);
                var svg = Find(root, "svg");
                sc.Root = Vec2Pool.NewLayer(1, Affine.Identity, "root");
                if (svg == null) return sc;
                var m = outer * ViewBoxTransform(svg, width, height);
                sc.Children(svg, m, NewStyle(), sc.Root.Children);
                return sc;
            }
            finally { _stylesUsed = styles0; }
        }

        static SvgNode Find(SvgNode n, string tag) { if (n.Tag == tag) return n; foreach (var c in n.Children) { var r = Find(c, tag); if (r != null) return r; } return null; }
        static void Index(SvgNode n, Dictionary<string, SvgNode> ids) { var id = n["id"]; if (id != null && !ids.ContainsKey(id)) ids[id] = n; foreach (var c in n.Children) Index(c, ids); }

        static Affine ViewBoxTransform(SvgNode svg, double w, double h)
        {
            var vb = svg["viewBox"];
            if (string.IsNullOrEmpty(vb)) return Affine.Identity;
            int i = 0; SvgNum.TryRead(vb, ref i, out var x); SvgNum.TryRead(vb, ref i, out var y); SvgNum.TryRead(vb, ref i, out var vw); SvgNum.TryRead(vb, ref i, out var vh);
            if (vw <= 0 || vh <= 0) return Affine.Identity;
            // preserveAspectRatio: "none", or an alignment (xMin|xMid|xMax + YMin|YMid|YMax) and meet (fit) / slice (fill)
            var par = (svg["preserveAspectRatio"] ?? "xMidYMid meet").Trim();
            if (par.StartsWith("none")) return Affine.ScaleBy(w / vw, h / vh) * Affine.Translate(-x, -y);
            bool slice = par.Contains("slice");
            double s = slice ? Math.Max(w / vw, h / vh) : Math.Min(w / vw, h / vh);
            double ax = par.Contains("xMin") ? 0 : par.Contains("xMax") ? 1 : 0.5, ay = par.Contains("YMin") ? 0 : par.Contains("YMax") ? 1 : 0.5;
            double tx = (w - vw * s) * ax, ty = (h - vh * s) * ay;
            return Affine.Translate(tx, ty) * Affine.ScaleBy(s, s) * Affine.Translate(-x, -y);
        }

        static bool Hidden(SvgNode n)
        {
            var d = n.Prop("display");
            return d != null && d.Trim() == "none";
        }

        void Children(SvgNode parent, Affine m, Style st, List<RenderNode> into)
        {
            foreach (var c in parent.Children) Element(c, m, st, into);
        }

        Style Inherit(SvgNode n, Style parent)
        {
            var s = NextStyle(); s.CopyFrom(parent);
            string v;
            if ((v = n.Prop("fill")) != null) s.Fill = v;
            if ((v = n.Prop("stroke")) != null) s.Stroke = v;
            if ((v = n.Prop("fill-rule")) != null) s.FillRule = v;
            if ((v = n.Prop("stroke-linejoin")) != null) s.LineJoin = v;
            if ((v = n.Prop("stroke-linecap")) != null) s.LineCap = v;
            if ((v = n.Prop("color")) != null) s.Color = v;
            if ((v = n.Prop("visibility")) != null) s.Visibility = v;
            if ((v = n.Prop("fill-opacity")) != null) s.FillOpacity = Clamp01(SvgNum.Parse(v, 1));
            if ((v = n.Prop("stroke-opacity")) != null) s.StrokeOpacity = Clamp01(SvgNum.Parse(v, 1));
            if ((v = n.Prop("stroke-width")) != null) s.StrokeWidth = SvgNum.Parse(v, 1);
            if ((v = n.Prop("stroke-miterlimit")) != null) s.MiterLimit = SvgNum.Parse(v, 4);
            return s;
        }

        static float Clamp01(float v) => v < 0 ? 0 : v > 1 ? 1 : v;

        void Element(SvgNode n, Affine parentM, Style parentStyle, List<RenderNode> into)
        {
            switch (n.Tag)
            {
                case "defs": case "clipPath": case "mask": case "linearGradient": case "radialGradient": case "filter":
                case "#text": case "style": case "title": case "desc": case "metadata": case "symbol": case "marker": case "pattern":
                    return;
            }
            if (Hidden(n)) return;
            var m = parentM * Affine.Parse(n["transform"]);
            var st = Inherit(n, parentStyle);
            float opacity = Clamp01(n.Num("opacity", 1));
            if (n.Prop("opacity") != null && n["opacity"] == null) opacity = Clamp01(SvgNum.Parse(n.Prop("opacity"), 1));
            if (opacity <= 0) return;   // the rigs keep many parts at opacity 0 until they're needed: nothing to draw
            string clip = UrlId(n.Prop("clip-path")), mask = UrlId(n.Prop("mask")), filter = UrlId(n.Prop("filter"));
            bool isShape = n.Tag == "path" || n.Tag == "rect" || n.Tag == "circle" || n.Tag == "ellipse" || n.Tag == "line" || n.Tag == "polyline" || n.Tag == "polygon";
            // a layer for a group with opacity, and for anything clipped, masked or filtered; a lone shape's opacity
            // folds into its paint unless it has both a fill and a stroke (then they'd show through each other)
            bool bothPainted = isShape && Resolve(st.Fill, st.Color).Kind != PaintKind.None && Resolve(st.Stroke, st.Color).Kind != PaintKind.None && st.StrokeWidth > 0;
            // (isolation: isolate, a group of its own: what plus-lighter inside it adds onto stays inside it)
            bool layer = clip != null || mask != null || filter != null || (opacity < 1 && (!isShape || bothPainted)) || n.Prop("isolation") == "isolate";

            // plus-lighter (canvas 'lighter'): each node this element puts into its parent adds onto it, as canvas adds
            // each draw; the nodes inside a layer of its own blend normally there
            bool additive = n.Prop("mix-blend-mode") == "plus-lighter";
            int first = into.Count;
            // a lone shape at opacity < 1 whose fill and stroke are the same opaque colour: drawn as one fill of both (see
            // Folded), no layer of its own
            if (layer && FoldOpacity && bothPainted && opacity < 1 && clip == null && mask == null && filter == null
                && n.Prop("isolation") != "isolate" && st.Visibility != "hidden" && st.Visibility != "collapse" && Folded(n, m, st, opacity, into))
            {
                if (additive) for (int i = first; i < into.Count; i++) if (into[i] is FillNode fn) fn.Additive = true;
                return;
            }
            var list = into;
            LayerNode L = null;
            if (layer)
            {
                L = Vec2Pool.NewLayer(opacity, m, null); L.Tag = n.Tag; L.Id = n["id"];
                list = L.Children;
            }

            if (n.Tag == "g" || n.Tag == "svg" || n.Tag == "a" || n.Tag == "switch")
            {
                var cm = m;
                if (n.Tag == "svg" && n.Parent != null && n.Parent.Tag != "#root")
                {
                    // a nested <svg>: its viewport and viewBox
                    double x = n.Num("x"), y = n.Num("y");
                    double w = Colors.Fraction(n["width"], 1), h = Colors.Fraction(n["height"], 1);
                    if (n["width"] != null && !n["width"].EndsWith("%")) w = n.Num("width"); else w = 100 * w;
                    if (n["height"] != null && !n["height"].EndsWith("%")) h = n.Num("height"); else h = 100 * h;
                    cm = m * Affine.Translate(x, y) * ViewBoxTransform(n, w, h);
                }
                Children(n, cm, st, list);
            }
            else if (n.Tag == "use")
            {
                var href = n["href"] ?? n["xlink:href"];
                if (href != null && href.StartsWith("#") && Ids.TryGetValue(HashId(href), out var target) && !IsAncestor(target, n))
                    Element(target, m * Affine.Translate(n.Num("x"), n.Num("y")), st, list);
            }
            else if (isShape)
            {
                if (st.Visibility == "hidden" || st.Visibility == "collapse") { }
                else Shape(n, m, st, layer ? 1f : opacity, list, layer);
            }
            else if (n.Tag == "image")
            {
                if (st.Visibility != "hidden" && st.Visibility != "collapse") Image(n, m, layer ? 1f : opacity, list);
            }
            else if (n.Tag == "text")
            {
                if (st.Visibility != "hidden" && st.Visibility != "collapse") Text(n, m, st, layer ? 1f : opacity, list);
            }
            else return;   // unknown elements

            if (L == null)
            {
                if (additive)
                    for (int i = first; i < into.Count; i++)
                    {
                        if (into[i] is FillNode fn) fn.Additive = true;
                        else if (into[i] is LayerNode ln) ln.Additive = true;
                    }
                return;
            }
            L.Additive = additive;
            if (L.Children.Count == 0) return;
            L.UserBox = UserBoxOf(L.Children, m);
            if (clip != null && Ids.TryGetValue(clip, out var cp)) L.Clip = ClipCoverage(cp, m, L.UserBox);
            if (mask != null && Ids.TryGetValue(mask, out var mk)) MaskLayer(L, mk, m);
            if (filter != null && Ids.TryGetValue(filter, out var fe)) L.Filter = fe;
            into.Add(L);
        }

        static bool IsAncestor(SvgNode a, SvgNode n) { for (var p = n; p != null; p = p.Parent) if (p == a) return true; return false; }

        /// <summary>A line of text as glyph outlines: each glyph's path in its font's units (y up), placed at (x, y) in
        /// the text's user space and scaled by `scale` (y flipped), and the line's box (its advance by the font's ascent
        /// and descent), which a gradient in objectBoundingBox units spans.</summary>
        public sealed class GlyphRun
        {
            public readonly List<(string d, double x, double y, double scale)> Glyphs = new List<(string d, double x, double y, double scale)>();
            public Box Box = Box.Empty;
            /// <summary>The line scaled across (textLength with lengthAdjust spacingAndGlyphs): each glyph's width too.</summary>
            public double XScale = 1;
        }

        /// <summary>A &lt;text&gt; element's glyphs, or null to leave it out. The renderer has no fonts of its own: the host
        /// sets this (Ui/SvgText.Install: the app's fonts, laid out as Chrome lays out a line).</summary>
        public static Func<SvgNode, GlyphRun> TextGlyphs;

        // <text>: its glyphs' outlines, all filled and then all stroked as Chrome paints a run (or strokes first with
        // paint-order: stroke), the paints mapped over the line's box. The stroke's width is the text's, not the glyphs'.
        void Text(SvgNode n, Affine m, Style st, float opacity, List<RenderNode> into)
        {
            var run = TextGlyphs?.Invoke(n);
            if (run == null || run.Glyphs.Count == 0) return;
            var fill = Resolve(st.Fill, st.Color);
            var stroke = Resolve(st.Stroke, st.Color);
            if (fill.Kind == PaintKind.None && stroke.Kind == PaintKind.None) return;
            var outlines = new List<Polyline>(run.Glyphs.Count);
            foreach (var g in run.Glyphs)
            {
                var path = new SvgNode { Tag = "path" };
                path.Attrs.Add(new KeyValuePair<string, string>("d", g.d));
                var o = Geometry.Flatten(path, m * Affine.Translate(g.x, g.y) * Affine.ScaleBy(g.scale * run.XScale, -g.scale), Tolerance, out _);
                if (!o.IsEmpty) outlines.Add(o);
            }
            void Fills()
            {
                if (fill.Kind == PaintKind.None) return;
                foreach (var o in outlines)
                {
                    var sh = Outline.Fill(o, st.FillRule == "evenodd");
                    if (!sh.IsEmpty) into.Add(Vec2Pool.NewFill(sh, fill, opacity * st.FillOpacity, run.Box, m));
                }
            }
            void Strokes()
            {
                if (stroke.Kind == PaintKind.None || st.StrokeWidth <= 0) return;
                var join = st.LineJoin == "round" ? Outline.Join.Round : st.LineJoin == "bevel" ? Outline.Join.Bevel : Outline.Join.Miter;
                var cap = st.LineCap == "round" ? Outline.Cap.Round : st.LineCap == "square" ? Outline.Cap.Square : Outline.Cap.Butt;
                foreach (var o in outlines)
                {
                    var sh = Outline.Stroke(o, st.StrokeWidth * m.Scale, join, cap, st.MiterLimit, Tolerance);
                    if (!sh.IsEmpty) into.Add(Vec2Pool.NewFill(sh, stroke, opacity * st.StrokeOpacity, run.Box, m));
                }
            }
            if ((n.Prop("paint-order") ?? "").Trim().StartsWith("stroke")) { Strokes(); Fills(); }
            else { Fills(); Strokes(); }
        }

        // one shape: its fill, then its stroke (with the element's opacity folded in when it's not drawn as a layer;
        // when both are painted and the opacity is below 1 the caller has made a layer). `paint-order: stroke` paints the
        // stroke first, under the fill: the creatures' border looks (rive-rig.js outline) draw their line that way, so
        // only its outer half shows.
        void Shape(SvgNode n, Affine m, Style st, float opacity, List<RenderNode> into, bool inLayer)
        {
            var fill = Resolve(st.Fill, st.Color);
            var stroke = Resolve(st.Stroke, st.Color);
            if (fill.Kind == PaintKind.None && stroke.Kind == PaintKind.None) return;
            var outline = Geometry.Flatten(n, m, Tolerance, out var box);
            if (outline.IsEmpty) return;
            FillNode fillNode = null;
            if (fill.Kind != PaintKind.None)
            {
                var sh = Outline.Fill(outline, st.FillRule == "evenodd");
                if (!sh.IsEmpty) fillNode = Vec2Pool.NewFill(sh, fill, opacity * st.FillOpacity, box, m);
            }
            bool strokeFirst = fillNode != null && stroke.Kind != PaintKind.None && (n.Prop("paint-order") ?? "").Trim().StartsWith("stroke");
            if (fillNode != null && !strokeFirst) into.Add(fillNode);
            if (stroke.Kind != PaintKind.None && st.StrokeWidth > 0)
            {
                var sh = StrokeOf(n, m, st, outline);
                if (!sh.IsEmpty) into.Add(Vec2Pool.NewFill(sh, stroke, opacity * st.StrokeOpacity, box, m));
            }
            if (fillNode != null && strokeFirst) into.Add(fillNode);
        }

        // a shape's stroke: its pieces (a Union shape), dashed if it says so
        Shape StrokeOf(SvgNode n, Affine m, Style st, Polyline outline)
        {
            var join = st.LineJoin == "round" ? Outline.Join.Round : st.LineJoin == "bevel" ? Outline.Join.Bevel : Outline.Join.Miter;
            var cap = st.LineCap == "round" ? Outline.Cap.Round : st.LineCap == "square" ? Outline.Cap.Square : Outline.Cap.Butt;
            var dashed = outline;
            var dash = n.Prop("stroke-dasharray");
            if (!string.IsNullOrEmpty(dash) && dash.Trim() != "none")
            {
                var list = new List<double>();
                int i = 0;
                while (SvgNum.TryRead(dash, ref i, out var v)) list.Add(v * m.Scale);
                if (list.Count % 2 == 1) list.AddRange(list.ToArray());
                double off = SvgNum.Parse(n.Prop("stroke-dashoffset") ?? "0", 0) * m.Scale;
                dashed = Outline.Dash(outline, list, off);
            }
            return Outline.Stroke(dashed, st.StrokeWidth * m.Scale, join, cap, st.MiterLimit, Tolerance);
        }

        /// <summary>(2026-12-05) A shape at opacity &lt; 1 with its fill and stroke the same opaque colour as one fill
        /// instead of a layer (PerfLab opfold=0: a layer again). In a layer the stroke covers the fill in that same colour,
        /// so the layer holds the union of the two in it, composited at the opacity: each px of the union painted once at
        /// that opacity, which a Union shape (every fan triangle sets the stencil: VectorStencil pass 2) made of the stroke's
        /// pieces and the fill's contours gives in one cover, sample for sample. A Union fan covers a contour exactly only
        /// when it's convex, and the fill's rule gives the union of its contours only when they all turn the same way
        /// (non-zero) or there's one: otherwise false and nothing added (a layer as before). The plaid couch in MY HOUSE's
        /// living room (LIV-006) was 2,180 layers, each a target of its own: 1.6 s of the A15's GPU and ~380 MB the
        /// first time it was drawn.</summary>
        public static bool FoldOpacity = true;

        bool Folded(SvgNode n, Affine m, Style st, float opacity, List<RenderNode> into)
        {
            var fill = Resolve(st.Fill, st.Color);
            var stroke = Resolve(st.Stroke, st.Color);
            if (fill.Kind != PaintKind.Solid || stroke.Kind != PaintKind.Solid) return false;
            RGBA a = fill.Color, b = stroke.Color;
            if (a.R != b.R || a.G != b.G || a.B != b.B || a.A < 1 || b.A < 1 || st.FillOpacity < 1 || st.StrokeOpacity < 1) return false;
            var outline = Geometry.Flatten(n, m, Tolerance, out var box);
            if (outline.IsEmpty) return true;   // (nothing drawn either way)
            int turn = 0, contours = 0;
            foreach (var c in outline.Contours)
            {
                if (c.Count < 3) continue;   // (no fill there: Outline.Fill leaves it out too)
                int s = ConvexTurn(c);
                if (s == 2) return false;
                if (s == 0) continue;
                if (turn != 0 && s != turn) return false;
                turn = s; contours++;
            }
            if (contours > 1 && st.FillRule == "evenodd") return false;
            var sh = StrokeOf(n, m, st, outline);
            foreach (var c in outline.Contours) if (c.Count >= 3 && ConvexTurn(c) != 0) sh.Polygons.Add(c);
            if (!sh.IsEmpty) into.Add(Vec2Pool.NewFill(sh, fill, opacity, box, m));
            return true;
        }

        /// <summary>A closed contour's way round: +1 / -1 when it's convex (points on a line allowed), 0 when it has no area,
        /// 2 when it isn't convex (a dent, a spike back along itself, or crossing itself: turning more than once round).</summary>
        static int ConvexTurn(List<Vec2> c)
        {
            int n = c.Count, s = 0;
            // (a closed contour may end on its start: start at a point that differs from the one before it)
            while (s < n && Same(c[s], c[(s + n - 1) % n])) s++;
            if (s == n) return 0;
            Vec2 p = c[(s + n - 1) % n], q = c[s];
            int sign = 0; double turned = 0;
            for (int k = 1; k <= n; k++)
            {
                var r = c[(s + k) % n];
                if (Same(r, q)) continue;
                double ex = q.X - p.X, ey = q.Y - p.Y, fx = r.X - q.X, fy = r.Y - q.Y;
                double cross = ex * fy - ey * fx, dot = ex * fx + ey * fy;
                double eps = 1e-9 * Math.Sqrt((ex * ex + ey * ey) * (fx * fx + fy * fy));
                if (Math.Abs(cross) > eps)
                {
                    int t = cross > 0 ? 1 : -1;
                    if (sign != 0 && t != sign) return 2;
                    sign = t;
                }
                else if (dot < 0) return 2;   // (back along itself)
                turned += Math.Atan2(cross, dot);
                p = q; q = r;
            }
            if (sign == 0) return 0;
            return Math.Abs(Math.Abs(turned) - 2 * Math.PI) < 1e-6 ? sign : 2;
        }

        static bool Same(Vec2 a, Vec2 b) => a.X == b.X && a.Y == b.Y;

        // a picture in its viewport (x, y, width, height), placed by preserveAspectRatio: a rect filled with it, the
        // part of the picture's rect inside the viewport
        void Image(SvgNode n, Affine m, float opacity, List<RenderNode> into)
        {
            var href = n["href"] ?? n["xlink:href"];
            double x = n.Num("x"), y = n.Num("y"), w = n.Num("width"), h = n.Num("height");
            if (string.IsNullOrEmpty(href) || w <= 0 || h <= 0) return;
            double ix = x, iy = y, iw = w, ih = h;
            var size = ImageSize?.Invoke(href);
            var par = (n["preserveAspectRatio"] ?? "xMidYMid meet").Trim();
            if (size.HasValue && size.Value.w > 0 && size.Value.h > 0 && !par.StartsWith("none"))
            {
                double sw = size.Value.w, sh = size.Value.h;
                double k = par.Contains("slice") ? Math.Max(w / sw, h / sh) : Math.Min(w / sw, h / sh);
                iw = sw * k; ih = sh * k;
                double ax = par.Contains("xMin") ? 0 : par.Contains("xMax") ? 1 : 0.5, ay = par.Contains("YMin") ? 0 : par.Contains("YMax") ? 1 : 0.5;
                ix = x + (w - iw) * ax; iy = y + (h - ih) * ay;
            }
            double x0 = Math.Max(x, ix), y0 = Math.Max(y, iy), x1 = Math.Min(x + w, ix + iw), y1 = Math.Min(y + h, iy + ih);
            if (x1 <= x0 || y1 <= y0) return;
            var poly = Vec2Pool.Get(4); poly.Add(m.Apply(new Vec2(x0, y0))); poly.Add(m.Apply(new Vec2(x1, y0))); poly.Add(m.Apply(new Vec2(x1, y1))); poly.Add(m.Apply(new Vec2(x0, y1)));
            var shape = Vec2Pool.NewShape(FillRule.NonZero);
            shape.Polygons.Add(poly);
            var paint = Vec2Pool.NewPaint();
            paint.Kind = PaintKind.Image; paint.Image = href; paint.BoundingBoxUnits = false; paint.UserToImage = Affine.ScaleBy(1 / iw, 1 / ih) * Affine.Translate(-ix, -iy);
            var box = new Box { X0 = x0, Y0 = y0, X1 = x1, Y1 = y1 };
            into.Add(Vec2Pool.NewFill(shape, paint, opacity, box, m));
        }

        Paint Resolve(string value, string currentColor)
        {
            if (string.IsNullOrEmpty(value)) return Paint.None;
            value = value.Trim();
            if (value == "none") return Paint.None;
            if (value == "currentColor") value = currentColor;
            if (value.StartsWith("url("))
            {
                var id = UrlId(value);
                if (id != null && Ids.TryGetValue(id, out var g) && (g.Tag == "linearGradient" || g.Tag == "radialGradient")) return Gradient(g);
                // a pattern drawn as a texture (House/PatternTex.cs: data-tex its picture, data-tm user space -> its tile)
                if (id != null && Ids.TryGetValue(id, out var pn) && pn.Tag == "pattern" && pn["data-tex"] != null && pn["data-tm"] != null)
                {
                    var t = pn["data-tm"].Split(' ');
                    if (t.Length == 6)
                    {
                        double T(int i) => double.Parse(t[i], System.Globalization.CultureInfo.InvariantCulture);
                        return new Paint { Kind = PaintKind.Image, Image = pn["data-tex"], BoundingBoxUnits = false, UserToImage = new Affine(T(0), T(1), T(2), T(3), T(4), T(5)) };
                    }
                }
                // the fallback after the url, if any
                int e = value.IndexOf(')');
                var rest = e >= 0 ? value.Substring(e + 1).Trim() : "";
                return rest.Length > 0 ? Resolve(rest, currentColor) : Paint.None;
            }
            return SolidPaint(value);
        }

        // (2026-12-04) a colour's paint, one a thread for each text (a solid paint is never changed once made): a new Paint
        // for every fill and stroke each frame was garbage
        [ThreadStatic] static Dictionary<string, Paint> _solids;
        static Paint SolidPaint(string value)
        {
            var d = _solids ??= new Dictionary<string, Paint>(StringComparer.Ordinal);
            if (d.TryGetValue(value, out var p)) return p;
            p = Colors.TryParse(value, out var c) ? Paint.Solid(c) : Paint.None;
            if (d.Count >= 1024) d.Clear();
            d[value] = p;
            return p;
        }

        readonly Dictionary<SvgNode, Paint> _gradients = new Dictionary<SvgNode, Paint>();

        Paint Gradient(SvgNode g)
        {
            if (_gradients.TryGetValue(g, out var cached)) return cached;
            var p = Vec2Pool.NewPaint();
            p.Kind = g.Tag == "linearGradient" ? PaintKind.Linear : PaintKind.Radial;
            // attributes and stops may come from a gradient this one links to (GradAttr: methods, not local functions, which
            // were a closure object a gradient each frame)
            p.BoundingBoxUnits = GradAttr(g, "gradientUnits") != "userSpaceOnUse";
            p.GradientTransform = Affine.Parse(GradAttr(g, "gradientTransform"));
            var spread = GradAttr(g, "spreadMethod");
            p.Spread = spread == "reflect" ? 1 : spread == "repeat" ? 2 : 0;
            if (p.Kind == PaintKind.Linear) { p.X1 = GradNum(g, "x1", 0); p.Y1 = GradNum(g, "y1", 0); p.X2 = GradNum(g, "x2", 1); p.Y2 = GradNum(g, "y2", 0); }
            else { p.Cx = GradNum(g, "cx", 0.5); p.Cy = GradNum(g, "cy", 0.5); p.R = GradNum(g, "r", 0.5); p.Fx = GradNum(g, "fx", p.Cx); p.Fy = GradNum(g, "fy", p.Cy); }
            SvgNode stopsFrom = g;
            for (var x = g; x != null; x = Linked(x)) { bool has = false; foreach (var c in x.Children) if (c.Tag == "stop") { has = true; break; } if (has) { stopsFrom = x; break; } }
            float last = 0;
            foreach (var s in stopsFrom.Children)
            {
                if (s.Tag != "stop") continue;
                float off = (float)Math.Max(last, Math.Min(1, Math.Max(0, Colors.Fraction(s["offset"], 0))));
                last = off;
                Colors.TryParse(s.Prop("stop-color") ?? "#000", out var col);
                col.A *= Clamp01(SvgNum.Parse(s.Prop("stop-opacity") ?? "1", 1));
                p.Stops.Add((off, col));
            }
            if (p.Stops.Count == 1) { var only = p.Stops[0].color; p = Paint.Solid(only); }
            else if (p.Stops.Count == 0) p = Paint.None;
            _gradients[g] = p;
            return p;
        }

        string GradAttr(SvgNode g, string name) { for (var x = g; x != null; x = Linked(x)) { var v = x[name]; if (v != null) return v; } return null; }
        double GradNum(SvgNode g, string name, double def) => Colors.Fraction(GradAttr(g, name), def);

        SvgNode Linked(SvgNode g)
        {
            var h = g["href"] ?? g["xlink:href"];
            return h != null && h.StartsWith("#") && Ids.TryGetValue(HashId(h), out var t) && t != g ? t : null;
        }

        // "#id" -> "id", and url(#id) -> "id": each text worked out once a thread (two or three substrings a clipped part
        // each frame were garbage)
        [ThreadStatic] static Dictionary<string, string> _hashIds, _urlIds;
        static string HashId(string h)
        {
            var d = _hashIds ??= new Dictionary<string, string>(StringComparer.Ordinal);
            if (d.TryGetValue(h, out var id)) return id;
            id = h.Substring(1);
            if (d.Count >= 1024) d.Clear();
            d[h] = id;
            return id;
        }
        static string UrlId(string v)
        {
            if (string.IsNullOrEmpty(v)) return null;
            var d = _urlIds ??= new Dictionary<string, string>(StringComparer.Ordinal);
            if (d.TryGetValue(v, out var id)) return id;
            id = ReadUrlId(v);
            if (d.Count >= 1024) d.Clear();
            d[v] = id;
            return id;
        }
        static string ReadUrlId(string v)
        {
            int a = v.IndexOf("url(", StringComparison.Ordinal);
            if (a < 0) return null;
            int b = v.IndexOf(')', a);
            if (b < 0) return null;
            var inner = v.Substring(a + 4, b - a - 4).Trim().Trim('"', '\'');
            return inner.StartsWith("#") ? inner.Substring(1) : null;
        }

        // a layer's box in the user space of its element (for objectBoundingBox clip / mask / filter units)
        static Box UserBoxOf(List<RenderNode> nodes, Affine m)
        {
            var inv = m.Inverse();
            var b = Box.Empty;
            foreach (var n in nodes)
            {
                if (n is FillNode f) { var px = f.Shape.Bounds; if (!px.IsEmpty) { b.Add(inv.Apply(new Vec2(px.X0, px.Y0))); b.Add(inv.Apply(new Vec2(px.X1, px.Y1))); b.Add(inv.Apply(new Vec2(px.X0, px.Y1))); b.Add(inv.Apply(new Vec2(px.X1, px.Y0))); } }
                else if (n is LayerNode l) { var ub = UserBoxOf(l.Children, m); b.Add(ub); }
            }
            return b;
        }

        // a clip path's coverage: the union of its shapes, in the user space of the clipped element
        List<Shape> ClipCoverage(SvgNode clipPath, Affine m, Box userBox)
        {
            var cm = m * Affine.Parse(clipPath["transform"]);
            if (clipPath["clipPathUnits"] == "objectBoundingBox" && !userBox.IsEmpty)
                cm = cm * Affine.Translate(userBox.X0, userBox.Y0) * Affine.ScaleBy(userBox.W, userBox.H);
            var list = Vec2Pool.NewShapeList();
            foreach (var c in clipPath.Children) ClipAdd(clipPath, c, cm, list);
            return list;
        }
        // (a method, not a local function: that was a closure object a clip each frame)
        void ClipAdd(SvgNode clipPath, SvgNode c, Affine at, List<Shape> list)
        {
            if (Hidden(c)) return;
            var cmm = at * Affine.Parse(c["transform"]);
            if (c.Tag == "use")
            {
                var href = c["href"] ?? c["xlink:href"];
                if (href != null && href.StartsWith("#") && Ids.TryGetValue(HashId(href), out var t)) ClipAdd(clipPath, t, cmm * Affine.Translate(c.Num("x"), c.Num("y")), list);
                return;
            }
            if (c.Tag == "g") { foreach (var k in c.Children) ClipAdd(clipPath, k, cmm, list); return; }
            var outline = Geometry.Flatten(c, cmm, Tolerance, out _);
            if (outline.IsEmpty) return;
            var sh = Outline.Fill(outline, (c.Prop("clip-rule") ?? clipPath.Prop("clip-rule")) == "evenodd");
            if (!sh.IsEmpty) list.Add(sh);
        }

        void MaskLayer(LayerNode L, SvgNode mask, Affine m)
        {
            var content = Vec2Pool.NewLayer(1, Affine.Identity, "mask");
            var cm = m;
            if (mask["maskContentUnits"] == "objectBoundingBox" && !L.UserBox.IsEmpty)
                cm = m * Affine.Translate(L.UserBox.X0, L.UserBox.Y0) * Affine.ScaleBy(L.UserBox.W, L.UserBox.H);
            Children(mask, cm, NewStyle(), content.Children);
            L.Mask = content;
            // the mask's region (x, y, width, height), in px
            var b = L.UserBox;
            Box r;
            if (mask["maskUnits"] == "userSpaceOnUse")
                r = new Box { X0 = mask.Num("x", -1e6f), Y0 = mask.Num("y", -1e6f), X1 = mask.Num("x", -1e6f) + mask.Num("width", 2e6f), Y1 = mask.Num("y", -1e6f) + mask.Num("height", 2e6f) };
            else
            {
                double fx = Colors.Fraction(mask["x"], -0.1), fy = Colors.Fraction(mask["y"], -0.1), fw = Colors.Fraction(mask["width"], 1.2), fh = Colors.Fraction(mask["height"], 1.2);
                r = new Box { X0 = b.X0 + fx * b.W, Y0 = b.Y0 + fy * b.H, X1 = b.X0 + (fx + fw) * b.W, Y1 = b.Y0 + (fy + fh) * b.H };
            }
            var px = Box.Empty;
            px.Add(m.Apply(new Vec2(r.X0, r.Y0))); px.Add(m.Apply(new Vec2(r.X1, r.Y0))); px.Add(m.Apply(new Vec2(r.X0, r.Y1))); px.Add(m.Apply(new Vec2(r.X1, r.Y1)));
            L.MaskRegionPx = px;
        }
    }
}
