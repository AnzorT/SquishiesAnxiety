// The Dance Room's renovated floor (Squad House v6.dc.html rnFlat: "Dance Club renovated floor: repeating perspective
// surface"): a CSS 3D plane, 3000 x 1200 px at (-854, -550) of a 1292 x 643 box with perspective 450 px seen from
// (646, 230), turned rotateX(60deg) about its bottom middle, its background the floor's tile layers (floorRoom.layers:
// url, x, y, w, h, repeat) over the floor's colour. The vector renderer has no perspective, so the plane is drawn here
// into a picture (RoomCompose puts it in the room as <image href="flat:..">): each pixel of the picture is traced back
// onto the plane (the projection inverted) and the tile read there, from a mip level for its distance (the browser
// filters the far rows the same way). The tile itself is the export's picture of the floor's tile (SMIL stripped:
// 2026-11-21, patches.mjs rnFlat, the floor is a still). The light-up floors (app/menu.js SquishDisco, DISCO) show
// their tile's animation as DK = 4 moments instead (tools/unity/house/export-disco.mjs: disco.json and their
// pictures): the floor is moment 0, and a copy of the plane per other moment is switched on in turn (HouseRoomView).
using System;
using System.Collections.Generic;
using System.Globalization;

namespace SquishSquad.House
{
    public static class HouseFlat
    {
        public sealed class Layer { public string Url; public double X, Y, W, H; public bool Rep; }
        /// <summary>A plane as RoomCompose read it from the CSS (container px; the projected box it covers).</summary>
        public sealed class Spec
        {
            public double L, T, W, H, Ox, Oy, Angle, D, Px, Py;   // the plane's box, its transform-origin, rotateX (deg), perspective and its origin
            public double X0, Y0, X1, Y1;                         // the picture's box in the container
            public List<Layer> Layers = new List<Layer>(); public string Bg = "#08080a";
            public Spec With(List<Layer> layers) { var o = (Spec)MemberwiseClone(); o.Layers = layers; return o; }
        }

        /// <summary>A light-up floor (menu.js SquishDisco): its loop's length (s: each moment shows D / DK of it, step-end)
        /// and per tile layer its DK moments' pictures (null: a layer that doesn't move).</summary>
        public sealed class DiscoFloor { public double D; public List<string[]> Layers = new List<string[]>(); }
        public const int DK = 4;
        /// <summary>The light-up floors by id (disco.json; HouseRoomView reads it).</summary>
        public static readonly Dictionary<string, DiscoFloor> Disco = new Dictionary<string, DiscoFloor>();
        public static void LoadDisco(string json)
        {
            if (string.IsNullOrEmpty(json) || !(HouseJson.Parse(json) is JObj o)) return;
            foreach (var id in o.Keys)
            {
                if (!(o[id] is JObj f)) continue;
                var d = new DiscoFloor { D = f.Num("D") };
                foreach (var l in f.Arr("layers") ?? new List<object>()) d.Layers.Add(l is List<object> ls ? ls.ConvertAll(x => x as string).ToArray() : null);
                Disco[id] = d;
            }
        }
        /// <summary>The floor's picture at moment k (its tile's layers swapped for that moment's), as an href RoomCompose's
        /// would be ("flat:&lt;id&gt;@k|.."), its plane registered; null when the plane isn't a light-up floor's.</summary>
        public static string Moment(string href, int k)
        {
            int bar = href.IndexOf('|'); if (bar < 5 || !Specs.TryGetValue(href, out var s)) return null;
            var id = href.Substring(5, bar - 5); if (!Disco.TryGetValue(id, out var d)) return null;
            var h = "flat:" + id + "@" + k + href.Substring(bar);
            if (!Specs.ContainsKey(h))
            {
                var ls = new List<Layer>();
                for (int i = 0; i < s.Layers.Count; i++) { var l = s.Layers[i]; var m = i < d.Layers.Count ? d.Layers[i] : null; ls.Add(new Layer { Url = m != null && k < m.Length && m[k] != null ? m[k] : l.Url, X = l.X, Y = l.Y, W = l.W, H = l.H, Rep = l.Rep }); }
                Specs[h] = s.With(ls);
            }
            return h;
        }
        /// <summary>A renovated floor's tile layers and colour (floorRoom), by the floor's id: RoomModel puts them here as it
        /// gives the room `flat:&lt;id&gt;` for the plane's background.</summary>
        public static readonly Dictionary<string, (List<Layer> layers, string bg)> Floors = new Dictionary<string, (List<Layer>, string)>();
        /// <summary>href ("flat:..") -> its plane, registered by RoomCompose as it writes the image.</summary>
        public static readonly System.Collections.Concurrent.ConcurrentDictionary<string, Spec> Specs = new System.Collections.Concurrent.ConcurrentDictionary<string, Spec>();   // (a room is composed off the main thread, its floor drawn on it)
        /// <summary>Picture px per container px the plane is drawn at.</summary>
        public const double K = 2;

        static double Rad(double deg) => deg * Math.PI / 180;

        /// <summary>A plane point (its own px) -> the container (x, y).</summary>
        public static (double x, double y) Project(Spec s, double u, double v)
        {
            double a = Rad(s.Angle), X = u - s.Ox, Y = v - s.Oy;
            double px = s.L + s.Ox + X, py = s.T + s.Oy + Y * Math.Cos(a), pz = Y * Math.Sin(a), k = s.D / (s.D - pz);
            return (s.Px + (px - s.Px) * k, s.Py + (py - s.Py) * k);
        }

        /// <summary>The container point (x, y) -> the plane point under it (false: off the plane / behind the eye).</summary>
        public static bool Unproject(Spec s, double x, double y, out double u, out double v, out double k)
        {
            double a = Rad(s.Angle), ca = Math.Cos(a), sa = Math.Sin(a), A = s.T + s.Oy - s.Py, dy = y - s.Py;
            double den = s.D * ca + dy * sa; u = v = k = 0;
            if (Math.Abs(den) < 1e-9) return false;
            double Y = s.D * (dy - A) / den; k = s.D / (s.D - Y * sa);
            if (k <= 0) return false;
            double X = (x - s.Px) / k - (s.L + s.Ox - s.Px);
            u = X + s.Ox; v = Y + s.Oy;
            return u >= 0 && u <= s.W && v >= 0 && v <= s.H;
        }

        /// <summary>The bounding box of the plane as drawn, inside the container (pw x ph: the plane's sides reach far past
        /// it, its overflow is hidden).</summary>
        public static void Bounds(Spec s, double pw, double ph)
        {
            double x0 = 1e9, y0 = 1e9, x1 = -1e9, y1 = -1e9;
            foreach (var (u, v) in new[] { (0.0, 0.0), (s.W, 0.0), (s.W, s.H), (0.0, s.H) }) { var p = Project(s, u, v); x0 = Math.Min(x0, p.x); y0 = Math.Min(y0, p.y); x1 = Math.Max(x1, p.x); y1 = Math.Max(y1, p.y); }
            s.X0 = Math.Max(0, Math.Floor(x0)); s.Y0 = Math.Max(0, Math.Floor(y0)); s.X1 = Math.Min(pw, Math.Ceiling(x1)); s.Y1 = Math.Min(ph, Math.Ceiling(y1));
        }

        /// <summary>A mip level of a tile (premultiplied RGBA 0..1, rows from the top).</summary>
        public sealed class Mip { public int W, H; public float[] Px; }
        /// <summary>A tile's mip levels down to 1 x 1, premultiplied (the GPU version, Resources/VectorShaders/HouseFlat.shader, reads the same).</summary>
        public static List<Mip> Pyramid(int w, int h, float[] rgba)
        {
            // premultiplied, so a level's average of a transparent edge doesn't darken
            var p0 = new float[rgba.Length]; for (int i = 0; i < rgba.Length; i += 4) { float al = rgba[i + 3]; p0[i] = rgba[i] * al; p0[i + 1] = rgba[i + 1] * al; p0[i + 2] = rgba[i + 2] * al; p0[i + 3] = al; }
            var L = new List<Mip> { new Mip { W = w, H = h, Px = p0 } };
            while (L[L.Count - 1].W > 1 || L[L.Count - 1].H > 1)
            {
                var m = L[L.Count - 1]; int nw = Math.Max(1, m.W / 2), nh = Math.Max(1, m.H / 2); var n = new float[nw * nh * 4];
                for (int y = 0; y < nh; y++) for (int x = 0; x < nw; x++) for (int c = 0; c < 4; c++)
                {
                    int x0 = Math.Min(m.W - 1, x * 2), x1 = Math.Min(m.W - 1, x * 2 + 1), y0 = Math.Min(m.H - 1, y * 2), y1 = Math.Min(m.H - 1, y * 2 + 1);
                    n[(y * nw + x) * 4 + c] = (m.Px[(y0 * m.W + x0) * 4 + c] + m.Px[(y0 * m.W + x1) * 4 + c] + m.Px[(y1 * m.W + x0) * 4 + c] + m.Px[(y1 * m.W + x1) * 4 + c]) / 4;
                }
                L.Add(new Mip { W = nw, H = nh, Px = n });
            }
            return L;
        }

        // bilinear, wrapping (fx, fy: 0..1 of the tile)
        static void Sample(Mip m, double fx, double fy, bool rep, float[] o)
        {
            double x = fx * m.W - 0.5, y = fy * m.H - 0.5; int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y); float tx = (float)(x - ix), ty = (float)(y - iy);
            for (int c = 0; c < 4; c++) o[c] = 0;
            for (int j = 0; j < 2; j++) for (int i = 0; i < 2; i++)
            {
                int xx = ix + i, yy = iy + j;
                if (rep) { xx = ((xx % m.W) + m.W) % m.W; yy = ((yy % m.H) + m.H) % m.H; } else { xx = Math.Max(0, Math.Min(m.W - 1, xx)); yy = Math.Max(0, Math.Min(m.H - 1, yy)); }
                float wgt = (i == 0 ? 1 - tx : tx) * (j == 0 ? 1 - ty : ty); int b = (yy * m.W + xx) * 4;
                for (int c = 0; c < 4; c++) o[c] += m.Px[b + c] * wgt;
            }
        }

        public static (float r, float g, float b) Hex(string c)
        {
            c = (c ?? "#000").Trim();
            if (c.StartsWith("#") && c.Length == 7) return (int.Parse(c.Substring(1, 2), NumberStyles.HexNumber) / 255f, int.Parse(c.Substring(3, 2), NumberStyles.HexNumber) / 255f, int.Parse(c.Substring(5, 2), NumberStyles.HexNumber) / 255f);
            if (c.StartsWith("#") && c.Length == 4) return (Convert.ToInt32(new string(c[1], 2), 16) / 255f, Convert.ToInt32(new string(c[2], 2), 16) / 255f, Convert.ToInt32(new string(c[3], 2), 16) / 255f);
            return (0, 0, 0);
        }

        /// <summary>The plane's picture (straight RGBA 0..1, w x h = its box at K px a container px). tile(url): a layer's
        /// picture (straight RGBA 0..1) or null.</summary>
        public static (int w, int h, float[] rgba) Render(Spec s, Func<string, (int w, int h, float[] rgba)> tile)
        {
            int W = Math.Max(1, (int)Math.Ceiling((s.X1 - s.X0) * K)), H = Math.Max(1, (int)Math.Ceiling((s.Y1 - s.Y0) * K));
            var outp = new float[W * H * 4];
            var mips = new List<List<Mip>>();
            foreach (var l in s.Layers) { var t = tile(l.Url); mips.Add(t.rgba != null ? Pyramid(t.w, t.h, t.rgba) : null); }
            var bg = Hex(s.Bg); var o = new float[4];
            // 2 x 2 samples a pixel (the far rows' fine lines don't shimmer into moiré), the mip level for the texel rate;
            // a sample row's depth, plane row and level are the row's (the plane only turns about x)
            const int SS = 2; var acc = new float[W * 4]; var cov = new float[W];
            double a0 = Rad(s.Angle), ca = Math.Cos(a0), sa = Math.Sin(a0), A = s.T + s.Oy - s.Py, X0 = s.L + s.Ox - s.Px;
            var lev = new int[s.Layers.Count];
            for (int py = 0; py < H; py++)
            {
                Array.Clear(acc, 0, acc.Length); Array.Clear(cov, 0, cov.Length);
                for (int sy = 0; sy < SS; sy++)
                {
                    double y = s.Y0 + (py + (sy + 0.5) / SS) / K, dy = y - s.Py, den = s.D * ca + dy * sa;
                    if (Math.Abs(den) < 1e-9) continue;
                    double Y = s.D * (dy - A) / den, k = s.D / (s.D - Y * sa), v = Y + s.Oy;
                    if (k <= 0 || v < 0 || v > s.H) continue;
                    double dy2 = dy + 1 / K, Y2 = s.D * (dy2 - A) / (s.D * ca + dy2 * sa), dv = Math.Abs(Y2 - Y), du = 1 / (k * K);
                    for (int li = 0; li < s.Layers.Count; li++)
                    {
                        var M = mips[li]; if (M == null) continue; var l = s.Layers[li];
                        double texels = Math.Sqrt(du * M[0].W / l.W * dv * M[0].H / l.H) / SS;
                        lev[li] = Math.Max(0, Math.Min(M.Count - 1, (int)Math.Round(Math.Log(Math.Max(1, texels), 2))));
                    }
                    for (int px = 0; px < W; px++) for (int sx = 0; sx < SS; sx++)
                    {
                        double x = s.X0 + (px + (sx + 0.5) / SS) / K, u = (x - s.Px) / k - X0 + s.Ox;
                        if (u < 0 || u > s.W) continue;
                        // the layers, the top one last over the others, over the floor's colour
                        float cr = bg.r, cg = bg.g, cb = bg.b;
                        for (int li = s.Layers.Count - 1; li >= 0; li--)
                        {
                            var l = s.Layers[li]; var M = mips[li]; if (M == null) continue;
                            double lu = (u - l.X) / l.W, lv = (v - l.Y) / l.H;
                            if (!l.Rep && (lu < 0 || lu > 1 || lv < 0 || lv > 1)) continue;
                            Sample(M[lev[li]], lu - Math.Floor(lu), lv - Math.Floor(lv), l.Rep, o);
                            cr = o[0] + cr * (1 - o[3]); cg = o[1] + cg * (1 - o[3]); cb = o[2] + cb * (1 - o[3]);
                        }
                        acc[px * 4] += cr; acc[px * 4 + 1] += cg; acc[px * 4 + 2] += cb; cov[px] += 1;
                    }
                }
                for (int px = 0; px < W; px++)
                {
                    int i2 = (py * W + px) * 4; float a = cov[px];
                    if (a > 0) { outp[i2] = acc[px * 4] / a; outp[i2 + 1] = acc[px * 4 + 1] / a; outp[i2 + 2] = acc[px * 4 + 2] / a; }
                    outp[i2 + 3] = a / (SS * SS);
                }
            }
            return (W, H, outp);
        }
    }
}
