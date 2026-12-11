// The achievements' badges (2026-12-11): each one its own picture (BadgeArt.Pictures.cs, by the achievement's key) in its
// group's frame (Squish Time a jelly scallop, the squad a hexagon, treasure a reeded coin, Star Player a star burst, the
// mini-games a shield, MY HOUSE a little house), the frame's band in the step's metal (bronze, silver, gold, diamond,
// rainbow; gold for one of a kind), the ladder's number on a ribbon, and a chip: a tick when done, a padlock when not
// (then the picture shows dimmed under the wood's tint). Drawn once per badge and kept (by key and state): the
// carousel and the unlock moment move and fade them, never redraw them.
using System;
using System.Collections.Generic;
using System.Text;
using SquishSquad.Ui;

namespace SquishSquad.Screens
{
    public static partial class BadgeArt
    {
        public const float SLOT = 130, LIP = 7;
        const string INK = Pen.INK;
        static string F(double v) => Pen.F(v);

        // ---- the frames: a closed path about (cx, cy) of "radius" r -----------------------------------------------------
        public static string Frame(string kind, double cx, double cy, double r)
        {
            switch (kind)
            {
                case "jelly": return Radial(cx, cy, r, 96, a => 0.955 + 0.045 * Math.Cos(12 * a));
                case "coin": return Radial(cx, cy, r, 160, a => 0.975 + 0.025 * Math.Sign(Math.Cos(36 * a)) * Math.Pow(Math.Abs(Math.Cos(36 * a)), 0.4));
                case "hex": return Rounded(Poly(cx, cy, r * 1.02, 6, 0, 1), 0.2);
                case "burst": return Rounded(Poly(cx, cy, r * 1.05, 10, 0, 0.84), 0.32);
                case "shield":
                    return Scaled(cx, cy, r, "M-0.9 -0.66 C-0.9 -0.84 -0.8 -0.92 -0.62 -0.92 L-0.24 -0.92 Q0 -1.04 0.24 -0.92 L0.62 -0.92 C0.8 -0.92 0.9 -0.84 0.9 -0.66 L0.9 0.04 C0.9 0.52 0.48 0.84 0 1.0 C-0.48 0.84 -0.9 0.52 -0.9 0.04 Z");
                case "house": return Rounded(new[] { (cx, cy - r), (cx + r, cy - r * 0.16), (cx + r * 0.82, cy - r * 0.16), (cx + r * 0.82, cy + r * 0.92), (cx - r * 0.82, cy + r * 0.92), (cx - r * 0.82, cy - r * 0.16), (cx - r, cy - r * 0.16) }, 0.22);
                default: return $"M{F(cx - r)} {F(cy)} A{F(r)} {F(r)} 0 1 0 {F(cx + r)} {F(cy)} A{F(r)} {F(r)} 0 1 0 {F(cx - r)} {F(cy)} Z";
            }
        }

        /// <summary>Where a frame's picture goes, as a share of r about the middle: the box's middle (dy) and its half width.</summary>
        static (double dy, double half) ArtBox(string kind) => kind switch
        {
            "house" => (0.2, 0.68),
            "shield" => (0.0, 0.72),
            "hex" => (0.0, 0.74),
            _ => (0.0, 0.74),
        };

        static string Radial(double cx, double cy, double r, int n, Func<double, double> k)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < n; i++)
            {
                double a = i * Math.PI * 2 / n - Math.PI / 2, rr = r * k(a + Math.PI / 2);
                sb.Append(i == 0 ? "M" : "L").Append(F(cx + Math.Cos(a) * rr)).Append(' ').Append(F(cy + Math.Sin(a) * rr)).Append(' ');
            }
            return sb.Append('Z').ToString();
        }

        static (double, double)[] Poly(double cx, double cy, double r, int n, double rot, double inner)
        {
            int m = inner < 1 ? n * 2 : n;
            var pts = new (double, double)[m];
            for (int i = 0; i < m; i++)
            {
                double a = (rot - 90) * Math.PI / 180 + i * Math.PI * 2 / m, rr = inner < 1 && i % 2 == 1 ? r * inner : r;
                pts[i] = (cx + Math.Cos(a) * rr, cy + Math.Sin(a) * rr);
            }
            return pts;
        }

        /// <summary>A polygon with its corners rounded (each cut `t` of the way along its two sides, a curve through it).</summary>
        static string Rounded((double x, double y)[] v, double t)
        {
            var sb = new StringBuilder();
            int n = v.Length;
            for (int i = 0; i < n; i++)
            {
                var a = v[(i + n - 1) % n]; var b = v[i]; var c = v[(i + 1) % n];
                double ix = b.x + (a.x - b.x) * t, iy = b.y + (a.y - b.y) * t, ox = b.x + (c.x - b.x) * t, oy = b.y + (c.y - b.y) * t;
                sb.Append(i == 0 ? "M" : "L").Append(F(ix)).Append(' ').Append(F(iy)).Append(" Q").Append(F(b.x)).Append(' ').Append(F(b.y)).Append(' ').Append(F(ox)).Append(' ').Append(F(oy)).Append(' ');
            }
            return sb.Append('Z').ToString();
        }

        /// <summary>A path in -1..1 units scaled by r about (cx, cy).</summary>
        static string Scaled(double cx, double cy, double r, string d)
        {
            var sb = new StringBuilder();
            var toks = System.Text.RegularExpressions.Regex.Matches(d, @"[A-Za-z]|-?[0-9]*\.?[0-9]+");
            bool x = true;
            foreach (System.Text.RegularExpressions.Match mt in toks)
            {
                string t = mt.Value;
                if (char.IsLetter(t[0])) { sb.Append(t).Append(' '); x = true; continue; }
                double v = double.Parse(t, System.Globalization.CultureInfo.InvariantCulture);
                sb.Append(F(x ? cx + v * r : cy + v * r)).Append(' ');
                x = !x;
            }
            return sb.ToString().TrimEnd();
        }

        // ---- the metals ------------------------------------------------------------------------------------------------
        /// <summary>A tier's band (light, mid, dark): 1 bronze, 2 silver, 3 gold (and 0), 4 diamond, 5 rainbow.</summary>
        public static (string light, string mid, string dark) Metal(int tier) => tier switch
        {
            1 => ("#ffd7ae", "#e0965a", "#8a4a22"),
            2 => ("#ffffff", "#cfd8e4", "#66788f"),
            4 => ("#effdff", "#8fe6ff", "#1f7fb3"),
            5 => ("#fff6ff", "#d9a8ff", "#7a3fb0"),
            _ => ("#fff6c2", "#ffcc33", "#a86a00"),
        };

        static readonly (string light, string mid, string dark) Wood = ("#f1d3ac", "#c99a66", "#6b4426");

        // ---- the badge --------------------------------------------------------------------------------------------------
        static readonly Dictionary<string, string> Bodies = new Dictionary<string, string>();

        /// <summary>The badge in a SLOT x (SLOT + LIP) box: done in full colour, else dimmed with a padlock.
        /// `chip`: the tick / padlock in its corner (the unlock moment draws its own).</summary>
        public static string Body(Achievement e, bool done, bool chip = true)
        {
            string key = e.Key + (done ? "+" : "-") + (chip ? "c" : "");
            if (Bodies.TryGetValue(key, out var b)) return b;
            var s = new UiSvg(SLOT, SLOT + LIP);
            Draw(s, e, done, chip);
            return Bodies[key] = s.Markup;
        }

        /// <summary>Forgets the kept badges (they're kept for the app's life otherwise: 130 x 2 strings at most).</summary>
        public static void Forget() => Bodies.Clear();

        public static void Draw(UiSvg s, Achievement e, bool done, bool chip)
        {
            var cat = e.Group;
            string kind = cat.Frame;
            var metal = done ? Metal(e.Tier) : Wood;
            float c = SLOT / 2, R = SLOT / 2 - 1;
            var p = new Pen(s);
            // the lip and the outer ring
            p.Path(Frame(kind, c, c + LIP, R), metal.dark, INK, 2.4f);
            p.Path(Frame(kind, c, c, R), metal.dark, INK, 2.4f);
            // the band
            string band = done && e.Tier == 5 ? p.Rainbow(35) : p.Lin3(metal.light, metal.mid, metal.dark, 20, 0.45);
            p.Path(Frame(kind, c, c, R * 0.93), band, null);
            p.Path(Frame(kind, c, c - R * 0.012, R * 0.885), "rgba(255,255,255,0.45)", null);
            p.Path(Frame(kind, c, c, R * 0.8), metal.dark, null);
            // the face: the group's colour, lighter in its middle, soft rays turning out of it
            string face = Frame(kind, c, c, R * 0.765);
            var clip = s.NewId("face");
            s.Def($"<clipPath id=\"{clip}\"><path d=\"{face}\"/></clipPath>");
            p.Path(face, p.Ball(Pen.Lighten(cat.Color, 0.7), Pen.Lighten(cat.Color, 0.25), Pen.Darken(cat.Color, 0.12)), null);
            p.Raw($"<g clip-path=\"url(#{clip})\">");
            for (int i = 0; i < 12; i++)
            {
                double a0 = i * Math.PI / 6, a1 = a0 + Math.PI / 14;
                p.Path($"M{F(c)} {F(c)} L{F(c + Math.Cos(a0) * R)} {F(c + Math.Sin(a0) * R)} L{F(c + Math.Cos(a1) * R)} {F(c + Math.Sin(a1) * R)} Z", "rgba(255,255,255,0.16)", null);
            }
            p.Raw("</g>");
            // the picture
            var (dy, half) = ArtBox(kind);
            double box = R * half * 2, ax = c - box / 2, ay = c + R * dy - box / 2;
            p.Flush();
            var art = new Pen(s);
            Picture(art, e.Key);
            // (locked: kept inside the face, under its tint; done, it may reach over the band)
            if (!done) s.Raw($"<g clip-path=\"url(#{clip})\">");
            s.Raw($"<svg x=\"{F(ax)}\" y=\"{F(ay)}\" width=\"{F(box)}\" height=\"{F(box)}\" viewBox=\"0 0 100 100\" overflow=\"visible\">{art.Body}</svg>");
            if (!done) s.Raw("</g>");
            // the gloss over the face's top
            p.Raw($"<g clip-path=\"url(#{clip})\">");
            p.Ellipse(c, c - R * 0.62, R * 0.7, R * 0.3, "rgba(255,255,255,0.22)", null);
            p.Raw("</g>");
            if (!done) p.Path(face, "rgba(122,78,40,0.62)", null);
            // the ladder's number
            if (e.Label != null)
            {
                var m = Metal(e.Tier);
                string rc = done ? (e.Tier == 5 ? "#b06cff" : m.mid) : "#b9895a", rd = done ? m.dark : "#6b4426";
                float size = e.Label.Length > 3 ? 13.5f : 15;
                p.Ribbon(c, c + R * 0.8, Math.Max(46, Kit.W(e.Label, Kit.T(Kit.Display, size, "#fff")) + 30), e.Label, done && e.Tier == 2 ? "#a9b6c8" : rc, rd, size);
            }
            p.Flush();
            if (!chip) return;
            if (done)
            {
                float x = SLOT - 3 - 34, y = 3;
                s.Box(x, y, 34, 34, new BoxStyle { Radius = 17, Background = "#0c5a9c" });
                float fb = Kit.Bw(3);
                s.Box(x + 2, y + 2, 30, 30, new BoxStyle { Radius = 15, Background = "#ffffff" });
                s.Box(x + 2 + fb, y + 2 + fb, 30 - 2 * fb, 30 - 2 * fb, new BoxStyle { Radius = 15 - fb, Gradient = new[] { "#b0fbff", "#1695d6" } });
                var ct = Kit.T(Kit.Black, 15, "#ffffff", 0, 0, Kit.Drop("#0c5a9c", 1));
                float tw = Kit.W("✓", ct), th = Kit.LH(ct);
                s.Text("✓", x + 2 + fb + (30 - 2 * fb - tw) / 2, y + 2 + fb + (30 - 2 * fb - th) / 2, ct);
            }
            else
            {
                float x = SLOT - 3 - 34, y = 3, fb = Kit.Bw(3);
                s.Box(x, y, 34, 34, new BoxStyle { Radius = 17, Background = INK });
                s.Box(x + 2, y + 2, 30, 30, new BoxStyle { Radius = 15, Background = "#c98d52", BorderWidth = fb, BorderColor = "#ffffff" });
                float ix = x + 2 + fb, iy = y + 2 + fb, iw = 30 - 2 * fb;
                float top = iy + (iw - 15) / 2;
                s.Box(ix + (iw - 8) / 2, top, 8, 7, new BoxStyle { Radii = new[] { 5f, 5, 0, 0 }, Borders = new[] { 2f, 2, 0, 2 }, BorderColor = "#ffffff" });
                s.Box(ix + (iw - 12) / 2, top + 7, 12, 8, new BoxStyle { Radius = 2, Background = "#ffffff" });
            }
        }

        static readonly Dictionary<string, string> Dims = new Dictionary<string, string>();
        /// <summary>The badge's shape in black (the carousel's side badges are dimmed with it).</summary>
        public static string Dim(string frame)
        {
            if (Dims.TryGetValue(frame, out var d)) return d;
            var s = new UiSvg(SLOT, SLOT);
            s.Raw($"<path d=\"{Frame(frame, SLOT / 2, SLOT / 2, SLOT / 2 - 1)}\" fill=\"#000000\"/>");
            return Dims[frame] = s.Markup;
        }

        /// <summary>The badge's shape (for the unlock moment's flash): white.</summary>
        public static string Flash(string frame, float size)
        {
            var s = new UiSvg(size, size);
            s.Raw($"<path d=\"{Frame(frame, size / 2, size / 2, size / 2 - 1)}\" fill=\"#ffffff\"/>");
            return s.Markup;
        }
    }
}
