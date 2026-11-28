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

        void Make(SvgNode pat, double scale, Dictionary<string, SvgNode> ids, Func<string, Texture2D> load)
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
            if (!_cache.TryGetValue(key, out var rt) || rt == null)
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
            Used[key] = rt;
            // user space -> pattern space -> the tile's 0..1 square (the texture repeats past it)
            var m = Affine.ScaleBy(1 / pw, 1 / ph) * Affine.Translate(-px, -py) * ptf.Inverse();
            Set(pat, "data-tex", key);
            Set(pat, "data-tm", N(m.A) + " " + N(m.B) + " " + N(m.C) + " " + N(m.D) + " " + N(m.E) + " " + N(m.F));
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
