// The room's markup (HouseTemplate's Dom) cut into layers for the house screen (HOUSE_PORT_PLAN.md stage 3): the room box
// without its pieces (the base), each child of the pieces' stacking box (a piece, a piece's front part, a beach prop, a
// toy) alone with the region it draws in and its z-index, and the night overlay (a sibling of the box: drawn unzoomed).
// Creatures sort between the pieces by z-index as in the page. Each layer is an SVG (RoomCompose) the view draws once.
// Plain C#: tools/unity/house-test `layers` puts them back together and compares with stage 1's single picture.
using System;
using System.Collections.Generic;

namespace SquishSquad.House
{
    public sealed class RoomLayers
    {
        /// <summary>A layer: its SVG, the region it's drawn over (frame px at camK 1), its z-index; what it is (Kind:
        /// "item", "front" (an item's front part), "toy" (Index: the room's toys in order; its shadow "toyshadow", the
        /// layer before it), "prop"), the piece's id, and
        /// the piece's own box without the margin (Box: where a tap on it counts).</summary>
        public sealed class Layer { public string Svg, Kind, Id, Key; public double[] Region, Box; public double Z; public int Index; }
        public string Base, Night, BaseKey, NightKey;
        public readonly List<Layer> Pieces = new List<Layer>();
        public readonly List<string> Notes = new List<string>();

        /// <summary>The layers' markup kept from one drawing of the room to the next (2026-11-30), by what it was composed from:
        /// a room is drawn again whenever a friend sits down or a lamp goes on, and composing every layer again was 25-60 ms
        /// of the A15 (the Dance Room's ~200), for one that changed. What a drawing doesn't use is dropped with the next one
        /// (Begin); a layer with a picture missing isn't kept (Keep).</summary>
        public sealed class Cache
        {
            internal sealed class Kept { public string Svg; public List<string> Notes; }
            internal Dictionary<string, Kept> Now = new Dictionary<string, Kept>(), Was = new Dictionary<string, Kept>();
            /// <summary>Whether the layer just composed may be kept.</summary>
            public Func<bool> Keep;
            public void Begin() { Was = Now; Now = new Dictionary<string, Kept>(); }
            /// <summary>Begin again, the last drawing's kept ones still there (it's composed once more).</summary>
            public void Again() { foreach (var kv in Was) if (!Now.ContainsKey(kv.Key)) Now[kv.Key] = kv.Value; Was = Now; Now = new Dictionary<string, Kept>(); }
        }

        // what a layer is composed from, as a key: its nodes' tags, texts and attributes in order, two 64-bit hashes of them
        static string KeyOf(List<Dom> dom, double[] view, bool bg)
        {
            ulong a = 14695981039346656037UL, b = 0x9E3779B97F4A7C15UL; int n = 0;
            void Str(string s)
            {
                if (s != null) for (int i = 0; i < s.Length; i++) { char c = s[i]; a = (a ^ c) * 1099511628211UL; b = (b + c) * 0xD6E8FEB86659FD93UL; b ^= b >> 29; }
                a = (a ^ 0xFFFF) * 1099511628211UL; b = (b + 0xFFFF) * 0xD6E8FEB86659FD93UL; n += s?.Length ?? 0;
            }
            void Walk(Dom d)
            {
                Str(d.Tag); Str(d.Text);
                for (int i = 0; i < d.Attrs.Count; i++) { Str(d.Attrs[i].Key); Str(d.Attrs[i].Value); }
                Str("{"); for (int i = 0; i < d.Children.Count; i++) Walk(d.Children[i]); Str("}");
            }
            foreach (var d in dom) Walk(d);
            return a.ToString("x16") + b.ToString("x16") + "-" + n + (bg ? "b" : "") + (view == null ? "" : "|" + string.Join(",", Array.ConvertAll(view, v => v.ToString("R", System.Globalization.CultureInfo.InvariantCulture))));
        }

        /// <summary>`dom`: the template's output (camK 1); `view`: the base layer's region (frame px).</summary>
        public static RoomLayers Split(List<Dom> dom, double[] view, Func<RoomCompose> composer, Cache cache = null)
        {
            var L = new RoomLayers();
            var night = dom.FindAll(n => n.Tag == "div" && (n["style"] ?? "").Contains("z-index:860"));
            var room = dom.FindAll(n => !night.Contains(n));
            var path = PathTo(room, n => n.Tag == "div" && (n["style"] ?? "").Contains("inset:0; z-index:3;"));
            var kids = path != null ? new List<Dom>(path[path.Count - 1].Children) : new List<Dom>();
            string key = null;   // (the layer just composed)
            string Compose(List<Dom> d, double[] v, bool bg)
            {
                if (cache != null)
                {
                    key = KeyOf(d, v, bg);
                    if (cache.Now.TryGetValue(key, out var k) || cache.Was.TryGetValue(key, out k)) { cache.Now[key] = k; L.Notes.AddRange(k.Notes); return k.Svg; }
                }
                var c = composer(); var s = c.Compose(d, null, v, bg); L.Notes.AddRange(c.Notes);
                if (cache != null && (cache.Keep == null || cache.Keep())) cache.Now[key] = new Cache.Kept { Svg = s, Notes = new List<string>(c.Notes) };
                return s;
            }
            if (path != null) path[path.Count - 1].Children.Clear();
            L.Base = Compose(room, view, true); L.BaseKey = key;
            if (path != null)
            {
                var box = path[path.Count - 1];
                int toys = 0;
                foreach (var kid in kids)
                {
                    if (kid.Tag != "div") continue;
                    var region = RegionOf(kid) ?? view;
                    string st = kid["style"] ?? "", kind = kid["data-u"] != null ? "item" : kid["data-uf"] != null ? "front" : st.Contains("width:40px") ? "toy" : "prop";
                    box.Children.Clear(); box.Children.Add(kid);
                    var saved = new List<List<Dom>>();
                    for (int i = 0; i < path.Count - 1; i++) { saved.Add(new List<Dom>(path[i].Children)); path[i].Children.Clear(); path[i].Children.Add(path[i + 1]); }
                    var bx = RegionOf(kid, 0) ?? region;
                    if (kind == "toy")
                    {
                        // a toy: its shadow and the part that spins as it rolls (the page's inner div, `spin`: turned about 50 %
                        // 60 % of it while the outer one moves and scales) as two layers, the shadow first (under it)
                        int ti = toys++;
                        var all = new List<Dom>(kid.Children);
                        var shade = all.Find(c => c.Tag == "div" && (c["style"] ?? "").Contains("radial-gradient"));
                        if (shade != null)
                        {
                            kid.Children.Clear(); kid.Children.Add(shade);
                            L.Pieces.Add(new Layer { Svg = Compose(new List<Dom> { path[0] }, region, false), Key = key, Region = region, Z = ZOf(kid), Kind = "toyshadow", Index = ti, Box = bx });
                            kid.Children.Clear(); kid.Children.AddRange(all.FindAll(c => c != shade));
                        }
                        L.Pieces.Add(new Layer { Svg = Compose(new List<Dom> { path[0] }, region, false), Key = key, Region = region, Z = ZOf(kid), Kind = "toy", Index = ti, Box = bx });
                        kid.Children.Clear(); kid.Children.AddRange(all);
                    }
                    else L.Pieces.Add(new Layer { Svg = Compose(new List<Dom> { path[0] }, region, false), Key = key, Region = region, Z = ZOf(kid), Kind = kind, Id = kid["data-u"] ?? kid["data-uf"], Index = -1, Box = bx });
                    for (int i = 0; i < path.Count - 1; i++) { path[i].Children.Clear(); path[i].Children.AddRange(saved[i]); }
                }
                box.Children.Clear(); box.Children.AddRange(kids);
            }
            if (night.Count > 0) { L.Night = Compose(night, null, false); L.NightKey = key; }
            return L;
        }

        static List<Dom> PathTo(List<Dom> top, Func<Dom, bool> hit)
        {
            foreach (var n in top) { var p = PathTo(n, hit); if (p != null) return p; }
            return null;
        }
        static List<Dom> PathTo(Dom n, Func<Dom, bool> hit)
        {
            if (hit(n)) return new List<Dom> { n };
            foreach (var c in n.Children) { var p = PathTo(c, hit); if (p != null) { p.Insert(0, n); return p; } }
            return null;
        }

        static double Css(string style, string prop, double def = double.NaN)
        {
            var m = System.Text.RegularExpressions.Regex.Match(style ?? "", "(?:^|;)\\s*" + prop + ":\\s*(-?[\\d.]+)");
            return m.Success ? double.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture) : def;
        }
        static double ZOf(Dom d) => Css(d["style"], "z-index", 0);

        // a piece's box in the frame at camK 1 (the box sits 50 px down): its div's left / top / scale and its <svg>'s box,
        // with room around it for shadows, glows and parts drawn outside (overflow visible)
        static double[] RegionOf(Dom d, double? margin = null)
        {
            string st = d["style"] ?? "";
            double L = Css(st, "left", 0), T = Css(st, "top", 0), S = 1;
            var sm = System.Text.RegularExpressions.Regex.Match(st, "scale\\((-?[\\d.]+)");
            if (sm.Success) S = double.Parse(sm.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
            double x0 = double.MaxValue, y0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue;
            foreach (var c in d.Children)
            {
                if (c.Tag != "svg" && c.Tag != "div" && c.Tag != "img") continue;
                string cs = c["style"] ?? "";
                double bx = Css(cs, "left", 0), by = Css(cs, "top", 0), bw = Css(cs, "width", double.NaN), bh = Css(cs, "height", double.NaN);
                if (double.IsNaN(bw) || double.IsNaN(bh)) continue;
                x0 = Math.Min(x0, bx); y0 = Math.Min(y0, by); x1 = Math.Max(x1, bx + bw); y1 = Math.Max(y1, by + bh);
            }
            if (x0 == double.MaxValue)
            {
                // a box sized itself (a toy: 40 x 40, scaled about its bottom centre)
                double W = Css(st, "width", double.NaN), Hh = Css(st, "height", double.NaN);
                if (double.IsNaN(W) || double.IsNaN(Hh) || W == 0 || Hh == 0) return null;   // (nothing sized: the whole region)
                bool bottom = st.Contains("transform-origin:50% 100%");
                double ox = bottom ? W / 2 : 0, oy = bottom ? Hh : 0, ww = W * S, hh = Hh * S, m0 = margin ?? 0.5 * Math.Max(ww, hh) + 12;
                double tx = L + ox - ox * S, ty = T + oy - oy * S + HouseFrame.BoxTop;
                return new[] { Math.Floor(tx - m0), Math.Floor(ty - m0), Math.Ceiling(ww + 2 * m0), Math.Ceiling(hh + 2 * m0) };
            }
            double w = (x1 - x0) * Math.Abs(S), h = (y1 - y0) * Math.Abs(S), m = margin ?? 0.5 * Math.Max(w, h) + 24;
            double ax = L + Math.Min(x0, x1) * S, ay = T + Math.Min(y0, y1) * S + HouseFrame.BoxTop;
            return new[] { Math.Floor(ax - m), Math.Floor(ay - m), Math.Ceiling(w + 2 * m), Math.Ceiling(h + 2 * m) };
        }

    }
}
