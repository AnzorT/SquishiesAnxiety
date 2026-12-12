// SVG <pattern> fills as textures, the way a browser draws them (2026-11-27): each pattern's tile is drawn once into a
// small texture that repeats, and the shapes filled with it sample that texture (an image paint, SvgScene). Before,
// PatternExpand copied the pattern's content into every tile over every shape: a house room's walls, floor speckle and
// wood / fabric grain came to 22,149 shapes and 107 blurs (a blurred highlight in each tile of a wallpaper), drawn in one
// go into a 2758 x 1275 target, and MY HOUSE froze the A15 for 15 s (UNITY_LEFT.md "Speed on the A15").
//   - userSpaceOnUse patterns with content in user space (every one the house has); any other kind is left to
//     PatternExpand, which still runs after this and skips the patterns done here
//   - the tile is drawn at the largest scale a shape shows it (screen px per pattern unit), its content clipped to the
//     tile as SVG does (PatternExpand's tiles weren't clipped: a pattern whose content crosses the tile's edge differs
//     there, now as in Chrome)
//   - a tile's texture is kept by its content and size (the room is drawn again after a change, and its pieces share the
//     papers and grains), for the house's life (Dispose)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SquishSquad.Vector;
using SquishSquad.Vector.Gpu;
using UnityEngine;

namespace SquishSquad.House
{
    public sealed class PatternTex : IDisposable
    {
        public const int MaxTile = 1024;
        readonly Dictionary<string, RenderTexture> _cache = new Dictionary<string, RenderTexture>();

        /// <summary>The tiles the last Prepare used (texture key -> texture): give them to the renderer's Images.</summary>
        public readonly Dictionary<string, Texture> Used = new Dictionary<string, Texture>();

        static string N(double v) => v.ToString("R", CultureInfo.InvariantCulture);

        // ---- (2026-11-30) the same made in two parts: what's drawn worked out on another thread (Plan), each texture drawn on
        // the main one when there's a frame for it (Take, Put): the Dance Room's were ~340 ms of the A15 in one go
        public sealed class Tile
        {
            public string Key, Name; public int W, H; public bool Repeat, Premul;
            public SvgScene Scene; public BakePlan Plan; public List<string> Hrefs;   // (null: there already when planned)
        }
        /// <summary>(Any thread) the patterns' and repeated pictures' textures `root` needs, its nodes marked as Prepare and
        /// PrepareUses mark them. `size`: an &lt;image&gt;'s px.</summary>
        public List<Tile> Plan(SvgNode root, double pxPerUnit, Func<string, (int, int)?> size, bool uses)
        {
            var plan = new List<Tile>();
            var ids = new Dictionary<string, SvgNode>();
            Index(root, ids);
            var scales = new Dictionary<SvgNode, double>();
            Scan(root, Affine.Identity, pxPerUnit, ids, scales);
            foreach (var kv in scales) try { Make(kv.Key, kv.Value, ids, null, plan, size); } catch (Exception) { /* (PatternExpand draws it) */ }
            if (uses) Uses(root, pxPerUnit, null, plan, size);
            return plan;
        }
        Tile Planned(string key, int w, int h, SvgNode doc, Func<string, (int, int)?> size, string name, bool repeat, bool premul)
        {
            var t = new Tile { Key = key, W = w, H = h, Name = name, Repeat = repeat, Premul = premul };
            lock (_cache) if (_cache.TryGetValue(key, out var have) && !ReferenceEquals(have, null)) return t;
            PatternExpand.Expand(doc);
            t.Hrefs = new List<string>(); Hrefs(doc, t.Hrefs);
            t.Scene = SvgScene.Compile(doc, w, h, Affine.Identity, size);
            t.Plan = BakePlan.Of(t.Scene, w, h);
            return t;
        }
        static void Hrefs(SvgNode n, List<string> into)
        {
            if (n.Tag == "image") { var h = n["href"] ?? n["xlink:href"]; if (h != null && !into.Contains(h)) into.Add(h); }
            foreach (var c in n.Children) Hrefs(c, into);
        }
        /// <summary>(The main thread) the planned texture, when it's there.</summary>
        public RenderTexture Take(Tile t) { lock (_cache) return _cache.TryGetValue(t.Key, out var rt) && rt != null ? rt : null; }
        /// <summary>(The main thread) a new texture for it, to draw into; then Put.</summary>
        public static RenderTexture NewFor(Tile t)
        {
            var rt = VectorRenderer.Plain(t.W, t.H, t.Name);
            if (t.Repeat) rt.wrapMode = TextureWrapMode.Repeat;
            return rt;
        }
        public void Put(Tile t, RenderTexture rt) { lock (_cache) _cache[t.Key] = rt; }

        /// <summary>Draws the tiles of the patterns `root`'s shapes are filled with and marks those patterns (data-tex: the
        /// texture's key, data-tm: user space -> the tile's 0..1 square) for SvgScene. `pxPerUnit`: screen px per unit of
        /// the root's user space; `load`: an &lt;image&gt;'s picture by its href.</summary>
        public void Prepare(SvgNode root, double pxPerUnit, Func<string, Texture2D> load)
        {
            Used.Clear();
            var ids = new Dictionary<string, SvgNode>();
            Index(root, ids);
            var scales = new Dictionary<SvgNode, double>();
            Scan(root, Affine.Identity, pxPerUnit, ids, scales);
            foreach (var kv in scales)
            {
                try { Make(kv.Key, kv.Value, ids, load); }
                catch (Exception e) { Debug.LogWarning("[PatternTex] " + (kv.Key["id"] ?? "?") + ": " + e.Message); }   // (PatternExpand draws it)
            }
        }

        // the patterns the shapes are filled with, each with the largest scale it's shown at
        static void Scan(SvgNode n, Affine m, double k, Dictionary<string, SvgNode> ids, Dictionary<SvgNode, double> scales)
        {
            var tf = n["transform"];
            if (tf != null) m = m * Affine.Parse(tf);
            bool shape = n.Tag == "path" || n.Tag == "rect" || n.Tag == "circle" || n.Tag == "ellipse" || n.Tag == "polygon" || n.Tag == "polyline";
            if (shape)
            {
                var pid = UrlId(Prop(n, "fill"));
                if (pid != null && ids.TryGetValue(pid, out var pat) && pat.Tag == "pattern")
                {
                    double s = k * m.Scale;
                    if (!scales.TryGetValue(pat, out var had) || s > had) scales[pat] = s;
                }
            }
            if (n.Tag == "pattern" || n.Tag == "defs" || n.Tag == "clipPath" || n.Tag == "mask") return;
            foreach (var c in n.Children) Scan(c, m, k, ids, scales);
        }

        void Make(SvgNode pat, double scale, Dictionary<string, SvgNode> ids, Func<string, Texture2D> load, List<Tile> plan = null, Func<string, (int, int)?> size = null)
        {
            if (PA(pat, ids, "patternUnits") != "userSpaceOnUse" || PA(pat, ids, "patternContentUnits") == "objectBoundingBox") return;
            double px = Num(PA(pat, ids, "x")), py = Num(PA(pat, ids, "y")), pw = Num(PA(pat, ids, "width")), ph = Num(PA(pat, ids, "height"));
            if (!(pw > 0 && ph > 0)) return;
            var ptf = Affine.Parse(PA(pat, ids, "patternTransform"));
            // the content (it may come from a linked pattern)
            SvgNode src = pat;
            for (var x = pat; x != null;) { if (x.Children.Count > 0) { src = x; break; } var h = x["href"] ?? x["xlink:href"]; x = h != null && h.StartsWith("#") && ids.TryGetValue(h.Substring(1), out var t2) && t2 != x ? t2 : null; }
            double s = scale * ptf.Scale;
            int tw = Math.Max(2, Math.Min(MaxTile, (int)Math.Ceiling(pw * s))), th = Math.Max(2, Math.Min(MaxTile, (int)Math.Ceiling(ph * s)));
            // the tile: its content in the tile's px (pattern units scaled to the texture, the viewBox's map first), with the
            // defs it uses (gradients, filters, clips, nested patterns), as a document of its own
            string ct = "scale(" + N(tw / pw) + " " + N(th / ph) + ")";
            var vb = PA(pat, ids, "viewBox");
            if (vb != null)
            {
                var v = vb.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (v.Length == 4) ct += " scale(" + N(pw / Num(v[2], 1)) + " " + N(ph / Num(v[3], 1)) + ") translate(" + N(-Num(v[0])) + " " + N(-Num(v[1])) + ")";
            }
            var tile = El("svg");
            var defs = new HashSet<SvgNode>();
            foreach (var c in src.Children) Refs(c, ids, defs);
            if (defs.Count > 0) { var d = El("defs"); foreach (var def in defs) if (!Inside(def, src)) Add(d, Clone(def)); Add(tile, d); }
            var g = El("g"); g.Attrs.Add(new KeyValuePair<string, string>("transform", ct));
            foreach (var c in src.Children) Add(g, Clone(c));
            Add(tile, g);
            var sb = new StringBuilder();
            Ser(tile, sb);
            string key = "ptex:" + tw + "x" + th + ":" + Hash(sb.ToString());
            RenderTexture rt = null;
            if (plan != null) plan.Add(Planned(key, tw, th, tile, size, "pattern " + (pat["id"] ?? ""), true, false));
            else if (!_cache.TryGetValue(key, out rt) || rt == null)
            {
                PatternExpand.Expand(tile);   // (a pattern filled inside a tile: copied out, as before)
                var images = new Dictionary<string, Texture2D>();
                (int, int)? Size(string href)
                {
                    if (!images.TryGetValue(href, out var t)) { t = load?.Invoke(href); images[href] = t; }
                    return t == null ? ((int, int)?)null : (t.width, t.height);
                }
                var scene = SvgScene.Compile(tile, tw, th, Affine.Identity, Size);
                rt = VectorRenderer.Plain(tw, th, "pattern " + (pat["id"] ?? ""));
                rt.wrapMode = TextureWrapMode.Repeat;
                using (var vr = new VectorRenderer())
                {
                    foreach (var kv in images) if (kv.Value != null) vr.Images[kv.Key] = (kv.Value, Vector2.one);
                    vr.RenderBaked(scene, rt);
                }
                _cache[key] = rt;
            }
            if (plan == null) Used[key] = rt;
            // user space -> pattern space -> the tile's 0..1 square (the texture repeats past it)
            var m = Affine.ScaleBy(1 / pw, 1 / ph) * Affine.Translate(-px, -py) * ptf.Inverse();
            Set(pat, "data-tex", key);
            Set(pat, "data-tm", N(m.A) + " " + N(m.B) + " " + N(m.C) + " " + N(m.D) + " " + N(m.E) + " " + N(m.F));
        }

        // ---- pictures drawn by several <use>s, as textures --------------------------------------------------------------
        /// <summary>The keys in Used that hold premultiplied pictures (PrepareUses'): give them to the renderer's
        /// Premultiplied. (The pattern tiles stay as they were drawn.)</summary>
        public readonly HashSet<string> Premultiplied = new HashSet<string>();
        public const int MinUseNodes = 300, MaxUse = 2048;

        /// <summary>(2026-11-28) A group drawn by two or more &lt;use&gt;s whose content is one nested &lt;svg&gt; (a picture
        /// with its own viewport, clipped to it) of MinUseNodes nodes or more: drawn once into a texture at the largest scale
        /// a use shows it, and each use becomes an &lt;image&gt; of it. The Dance Room's curved back wall drew its renovated
        /// art (2,100 nodes, 11 blurs) 16 times, once per sheared slice clipped to a 57 px strip: 18,659 fills and 183
        /// filters in one render, 4-8 s of the A15's GPU, and Android closed the app for memory. Call after Prepare,
        /// before PatternExpand.</summary>
        public void PrepareUses(SvgNode root, double pxPerUnit, Func<string, Texture2D> load)
        {
            Premultiplied.Clear();
            Uses(root, pxPerUnit, load, null, null);
        }
        void Uses(SvgNode root, double pxPerUnit, Func<string, Texture2D> load, List<Tile> plan, Func<string, (int, int)?> size)
        {
            var ids = new Dictionary<string, SvgNode>();
            Index(root, ids);
            var uses = new List<(SvgNode use, SvgNode g)>();
            var scales = new Dictionary<SvgNode, double>();
            ScanUses(root, Affine.Identity, pxPerUnit, ids, uses, scales, true);
            foreach (var kv in scales)
            {
                var g = kv.Key;
                int n = 0; foreach (var u in uses) if (u.g == g) n++;
                if (n < 2) continue;
                try { MakeUse(g, kv.Value, ids, load, uses, plan, size); }
                catch (Exception e) { if (plan == null) Debug.LogWarning("[PatternTex] use " + (g["id"] ?? "?") + ": " + e.Message); }
            }
        }

        static void ScanUses(SvgNode n, Affine m, double k, Dictionary<string, SvgNode> ids, List<(SvgNode, SvgNode)> uses, Dictionary<SvgNode, double> scales, bool top)
        {
            var tf = n["transform"];
            if (tf != null) m = m * Affine.Parse(tf);
            if (n.Tag == "svg" && !top && n["viewBox"] != null)
            {
                // (a nested viewport's map, for the scale only: uniform, its alignment left out)
                var v = n["viewBox"].Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
                double w = Num(n["width"], 0), h = Num(n["height"], 0);
                if (v.Length == 4 && w > 0 && h > 0) { double vw = Num(v[2], 1), vh = Num(v[3], 1); double sc = Math.Min(w / vw, h / vh); m = m * Affine.ScaleBy(sc, sc); }
            }
            if (n.Tag == "svg") top = false;
            if (n.Tag == "use")
            {
                var h = n["href"] ?? n["xlink:href"];
                if (h != null && h.StartsWith("#") && ids.TryGetValue(h.Substring(1), out var g) && g.Tag == "g")
                {
                    uses.Add((n, g));
                    double s = k * Math.Max(Math.Sqrt(m.A * m.A + m.B * m.B), Math.Sqrt(m.C * m.C + m.D * m.D));
                    if (!scales.TryGetValue(g, out var had) || s > had) scales[g] = s;
                }
                return;
            }
            if (n.Tag == "pattern" || n.Tag == "defs" || n.Tag == "clipPath" || n.Tag == "mask" || n.Tag == "symbol") return;
            foreach (var c in n.Children) ScanUses(c, m, k, ids, uses, scales, top);
        }

        static int Nodes(SvgNode n) { int c = 1; foreach (var x in n.Children) c += Nodes(x); return c; }

        void MakeUse(SvgNode g, double scale, Dictionary<string, SvgNode> ids, Func<string, Texture2D> load, List<(SvgNode use, SvgNode g)> uses, List<Tile> plan, Func<string, (int, int)?> size)
        {
            // only a plain group around one nested <svg> with a viewport in numbers: what it draws is that viewport, clipped
            foreach (var a in g.Attrs) if (a.Key != "id") return;
            if (g.Children.Count != 1 || g.Children[0].Tag != "svg") return;
            var svg = g.Children[0];
            if (Nodes(svg) < MinUseNodes) return;
            string sw = svg["width"], sh = svg["height"];
            if (sw == null || sh == null || sw.Contains("%") || sh.Contains("%")) return;
            double x = Num(svg["x"]), y = Num(svg["y"]), w = Num(sw), h = Num(sh);
            if (!(w > 0 && h > 0)) return;
            foreach (var u in uses) if (u.g == g && (u.use["x"] != null || u.use["y"] != null || u.use["width"] != null || u.use["height"] != null)) return;
            int tw = Math.Max(2, Math.Min(MaxUse, (int)Math.Ceiling(w * scale))), th = Math.Max(2, Math.Min(MaxUse, (int)Math.Ceiling(h * scale)));
            // the picture as a document of its own: its viewport as the whole, with the defs it uses from outside it
            var tile = El("svg");
            tile.Attrs.Add(new KeyValuePair<string, string>("width", N(w)));
            tile.Attrs.Add(new KeyValuePair<string, string>("height", N(h)));
            tile.Attrs.Add(new KeyValuePair<string, string>("viewBox", N(x) + " " + N(y) + " " + N(w) + " " + N(h)));
            tile.Attrs.Add(new KeyValuePair<string, string>("preserveAspectRatio", "none"));   // (the viewport onto the whole texture, as the image maps it back)
            var defs = new HashSet<SvgNode>();
            Refs(svg, ids, defs);
            if (defs.Count > 0) { var d = El("defs"); foreach (var def in defs) if (!Inside(def, svg)) Add(d, Clone(def)); if (d.Children.Count > 0) Add(tile, d); }
            Add(tile, Clone(svg));
            var sb = new StringBuilder();
            Ser(tile, sb);
            string key = "utex:" + tw + "x" + th + ":" + Hash(sb.ToString());
            RenderTexture rt = null;
            if (plan != null) { var pdoc = El("root"); Add(pdoc, tile); plan.Add(Planned(key, tw, th, pdoc, size, "use " + (g["id"] ?? ""), false, true)); }
            else if (!_cache.TryGetValue(key, out rt) || rt == null)
            {
                var doc = El("root"); Add(doc, tile);
                PatternExpand.Expand(doc);
                var images = new Dictionary<string, Texture2D>();
                (int, int)? Size(string href)
                {
                    if (!images.TryGetValue(href, out var t)) { t = load?.Invoke(href); images[href] = t; }
                    return t == null ? ((int, int)?)null : (t.width, t.height);
                }
                var scene = SvgScene.Compile(doc, tw, th, Affine.Identity, Size);
                rt = VectorRenderer.Plain(tw, th, "use " + (g["id"] ?? ""));
                using (var vr = new VectorRenderer())
                {
                    foreach (var kv in images) if (kv.Value != null) vr.Images[kv.Key] = (kv.Value, Vector2.one);
                    vr.RenderBaked(scene, rt);
                }
                _cache[key] = rt;
            }
            if (plan == null) { Used[key] = rt; Premultiplied.Add(key); }
            // each use: the picture's viewport as an image of the texture, under the use's own attributes
            foreach (var u in uses)
            {
                if (u.g != g) continue;
                var n = u.use;
                n.Tag = "image";
                for (int i = n.Attrs.Count - 1; i >= 0; i--) if (n.Attrs[i].Key == "href" || n.Attrs[i].Key == "xlink:href") n.Attrs.RemoveAt(i);
                Set(n, "href", key); Set(n, "x", N(x)); Set(n, "y", N(y)); Set(n, "width", N(w)); Set(n, "height", N(h)); Set(n, "preserveAspectRatio", "none");
            }
        }

        public void Dispose()
        {
            foreach (var rt in _cache.Values) if (rt != null) { rt.Release(); if (Application.isPlaying) UnityEngine.Object.Destroy(rt); else UnityEngine.Object.DestroyImmediate(rt); }
            _cache.Clear();
            Used.Clear();
        }

        // ---- the SVG tree ---------------------------------------------------------------------------------------------
        static void Index(SvgNode n, Dictionary<string, SvgNode> ids) { var id = n["id"]; if (id != null && !ids.ContainsKey(id)) ids[id] = n; foreach (var c in n.Children) Index(c, ids); }

        // the defs a subtree uses (url(#id) in any attribute, href="#id"), and the ones those use
        static void Refs(SvgNode n, Dictionary<string, SvgNode> ids, HashSet<SvgNode> into)
        {
            foreach (var a in n.Attrs)
            {
                var v = a.Value;
                if (v == null) continue;
                if ((a.Key == "href" || a.Key == "xlink:href") && v.StartsWith("#")) Use(v.Substring(1), ids, into);
                for (int at = v.IndexOf("url(#", StringComparison.Ordinal); at >= 0; at = v.IndexOf("url(#", at + 5, StringComparison.Ordinal))
                {
                    int b = v.IndexOf(')', at);
                    if (b > at) Use(v.Substring(at + 5, b - at - 5).Trim('"', '\''), ids, into);
                }
            }
            foreach (var c in n.Children) Refs(c, ids, into);
        }
        static void Use(string id, Dictionary<string, SvgNode> ids, HashSet<SvgNode> into) { if (ids.TryGetValue(id, out var d) && into.Add(d)) Refs(d, ids, into); }
        static bool Inside(SvgNode n, SvgNode anc) { for (var x = n.Parent; x != null; x = x.Parent) if (x == anc) return true; return false; }

        static string Prop(SvgNode n, string k)
        {
            var st = n["style"];
            if (st != null) foreach (var p in st.Split(';')) { int i = p.IndexOf(':'); if (i > 0 && p.Substring(0, i).Trim() == k) return p.Substring(i + 1).Trim(); }
            return n[k];
        }
        static string UrlId(string v) { if (v == null) return null; int a = v.IndexOf("url(#", StringComparison.Ordinal); if (a < 0) return null; int b = v.IndexOf(')', a); return b < 0 ? null : v.Substring(a + 5, b - a - 5).Trim('"', '\''); }
        // a pattern's attribute, following href links (as gradients)
        static string PA(SvgNode p, Dictionary<string, SvgNode> ids, string k)
        {
            for (var x = p; x != null;)
            {
                if (x[k] != null) return x[k];
                var h = x["href"] ?? x["xlink:href"]; x = h != null && h.StartsWith("#") && ids.TryGetValue(h.Substring(1), out var t) && t != x ? t : null;
            }
            return null;
        }
        static double Num(string v, double def = 0) => v == null ? def : SvgNum.Parse(v, (float)def);
        static SvgNode El(string tag) => new SvgNode { Tag = tag };
        static void Add(SvgNode p, SvgNode c) { c.Parent = p; p.Children.Add(c); }
        static SvgNode Clone(SvgNode n)
        {
            var o = new SvgNode { Tag = n.Tag, Text = n.Text };
            foreach (var a in n.Attrs) o.Attrs.Add(a);
            foreach (var c in n.Children) Add(o, Clone(c));
            return o;
        }
        static void Set(SvgNode n, string k, string v)
        {
            for (int i = 0; i < n.Attrs.Count; i++) if (n.Attrs[i].Key == k) { n.Attrs[i] = new KeyValuePair<string, string>(k, v); return; }
            n.Attrs.Add(new KeyValuePair<string, string>(k, v));
        }
        static void Ser(SvgNode n, StringBuilder sb)
        {
            sb.Append('<').Append(n.Tag);
            foreach (var a in n.Attrs) sb.Append(' ').Append(a.Key).Append("=\"").Append(a.Value).Append('"');
            sb.Append('>');
            if (n.Text != null) sb.Append(n.Text);
            foreach (var c in n.Children) Ser(c, sb);
            sb.Append("</").Append(n.Tag).Append('>');
        }
        static string Hash(string s)
        {
            unchecked
            {
                ulong h = 14695981039346656037UL;   // FNV-1a, 64 bits
                foreach (char ch in s) { h ^= ch; h *= 1099511628211UL; }
                return h.ToString("x16") + ":" + s.Length;
            }
        }
    }
}
