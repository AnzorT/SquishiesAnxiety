// The achievements' drawing kit (2026-12-11): the badges' pictures are drawn in code, each one its own (BadgeArt), in a
// 100 x 100 box, in the game's candy look: a fill with a soft gradient, an ink outline, a white gloss. Pen collects the
// shapes' markup; its gradients go into the UiSvg's defs (ids from the UiSvg, so pictures in one SVG never clash).
// Only what the renderer draws in one pass (OPTIMIZATION.md): paths, circles, gradients, clip paths; no filters, masks
// or group opacity.
using System;
using System.Globalization;
using System.Text;
using SquishSquad.Ui;

namespace SquishSquad.Screens
{
    public enum Mood { Happy, Joy, Wow, Sleepy, Love, Wink, Stars, Cool, Proud, Yum, Dizzy, Shy }

    public sealed class Pen
    {
        public const string INK = "#6b4426";
        public const float SW = 3.2f;   // the outline, in the 100-box's units

        readonly UiSvg _s;
        readonly StringBuilder _b = new StringBuilder();
        public Pen(UiSvg s) { _s = s; }

        public string Body => _b.ToString();
        public string Id(string p) => _s.NewId(p);
        public Pen Raw(string m) { _b.Append(m); return this; }
        /// <summary>Writes what's collected into the UiSvg (in place: before whatever is drawn on it next) and starts again.</summary>
        public Pen Flush() { if (_b.Length > 0) { _s.Raw(_b.ToString()); _b.Clear(); } return this; }

        public static string F(double v) => Math.Round(v, 2).ToString("0.##", CultureInfo.InvariantCulture);
        static string Stroke(string stroke, float sw, string cap = "round") => stroke == null ? "" : $" stroke=\"{stroke}\" stroke-width=\"{F(sw)}\" stroke-linejoin=\"round\" stroke-linecap=\"{cap}\"";

        // ---- shapes --------------------------------------------------------------------------------------------------
        public Pen Path(string d, string fill, string stroke = INK, float sw = SW, string extra = "") { _b.Append($"<path d=\"{d}\" fill=\"{fill}\"{Stroke(stroke, sw)}{extra}/>"); return this; }
        public Pen Line(string d, string stroke = INK, float sw = SW) => Path(d, "none", stroke, sw);
        public Pen Circle(double cx, double cy, double r, string fill, string stroke = INK, float sw = SW, string extra = "") { _b.Append($"<circle cx=\"{F(cx)}\" cy=\"{F(cy)}\" r=\"{F(r)}\" fill=\"{fill}\"{Stroke(stroke, sw)}{extra}/>"); return this; }
        public Pen Ellipse(double cx, double cy, double rx, double ry, string fill, string stroke = INK, float sw = SW, double rot = 0)
        {
            _b.Append($"<ellipse cx=\"{F(cx)}\" cy=\"{F(cy)}\" rx=\"{F(rx)}\" ry=\"{F(ry)}\" fill=\"{fill}\"{Stroke(stroke, sw)}{(rot != 0 ? $" transform=\"rotate({F(rot)} {F(cx)} {F(cy)})\"" : "")}/>");
            return this;
        }
        public Pen Rect(double x, double y, double w, double h, double r, string fill, string stroke = INK, float sw = SW) { _b.Append($"<rect x=\"{F(x)}\" y=\"{F(y)}\" width=\"{F(w)}\" height=\"{F(h)}\" rx=\"{F(r)}\" fill=\"{fill}\"{Stroke(stroke, sw)}/>"); return this; }
        public Pen Group(string transform, Action<Pen> draw) { _b.Append(string.IsNullOrEmpty(transform) ? "<g>" : $"<g transform=\"{transform}\">"); draw(this); _b.Append("</g>"); return this; }
        public Pen At(double x, double y, double s, Action<Pen> draw, double rot = 0) =>
            Group($"translate({F(x)} {F(y)}) rotate({F(rot)}) scale({F(s)})", draw);

        // ---- paints --------------------------------------------------------------------------------------------------
        /// <summary>A top-to-bottom gradient (or at `angle` degrees, 90 = left to right).</summary>
        public string Lin(string top, string bottom, double angle = 0)
        {
            var id = Id("lg");
            double a = angle * Math.PI / 180, dx = Math.Sin(a) * 0.5, dy = Math.Cos(a) * 0.5;
            _s.Def($"<linearGradient id=\"{id}\" x1=\"{F(0.5 - dx)}\" y1=\"{F(0.5 - dy)}\" x2=\"{F(0.5 + dx)}\" y2=\"{F(0.5 + dy)}\"><stop offset=\"0\" stop-color=\"{top}\"/><stop offset=\"1\" stop-color=\"{bottom}\"/></linearGradient>");
            return $"url(#{id})";
        }

        public string Lin3(string a, string b, string c, double angle = 0, double mid = 0.5)
        {
            var id = Id("lg");
            double r = angle * Math.PI / 180, dx = Math.Sin(r) * 0.5, dy = Math.Cos(r) * 0.5;
            _s.Def($"<linearGradient id=\"{id}\" x1=\"{F(0.5 - dx)}\" y1=\"{F(0.5 - dy)}\" x2=\"{F(0.5 + dx)}\" y2=\"{F(0.5 + dy)}\"><stop offset=\"0\" stop-color=\"{a}\"/><stop offset=\"{F(mid)}\" stop-color=\"{b}\"/><stop offset=\"1\" stop-color=\"{c}\"/></linearGradient>");
            return $"url(#{id})";
        }

        /// <summary>A soft ball: light at the top-left, `color` round it, darker at the rim.</summary>
        public string Ball(string light, string color, string dark)
        {
            var id = Id("rg");
            _s.Def($"<radialGradient id=\"{id}\" cx=\"0.36\" cy=\"0.3\" r=\"0.78\"><stop offset=\"0\" stop-color=\"{light}\"/><stop offset=\"0.55\" stop-color=\"{color}\"/><stop offset=\"1\" stop-color=\"{dark}\"/></radialGradient>");
            return $"url(#{id})";
        }

        public string Rainbow(double angle = 90)
        {
            var id = Id("rb");
            double r = angle * Math.PI / 180, dx = Math.Sin(r) * 0.5, dy = Math.Cos(r) * 0.5;
            _s.Def($"<linearGradient id=\"{id}\" x1=\"{F(0.5 - dx)}\" y1=\"{F(0.5 - dy)}\" x2=\"{F(0.5 + dx)}\" y2=\"{F(0.5 + dy)}\"><stop offset=\"0\" stop-color=\"#ff6b8b\"/><stop offset=\"0.2\" stop-color=\"#ffb34a\"/><stop offset=\"0.4\" stop-color=\"#ffe45c\"/><stop offset=\"0.6\" stop-color=\"#6fe0a0\"/><stop offset=\"0.8\" stop-color=\"#5cc4ff\"/><stop offset=\"1\" stop-color=\"#b98cff\"/></linearGradient>");
            return $"url(#{id})";
        }

        /// <summary>A white gloss over the top-left of a round shape.</summary>
        public Pen Gloss(double cx, double cy, double rx, double ry, double rot = -25, double a = 0.6) =>
            Ellipse(cx, cy, rx, ry, $"rgba(255,255,255,{F(a)})", null, 0, rot);

        public Pen Text(string text, double cx, double cy, float size, string fill = "#ffffff", string ring = INK, string font = Kit.Display)
        {
            var st = Kit.T(font, size, fill, 0, 0, ring == null ? null : new[] { new Shadow(ring, 0, size * 0.09f, 0), new Shadow(ring, size * 0.07f, 0, 0), new Shadow(ring, -size * 0.07f, 0, 0), new Shadow(ring, 0, -size * 0.07f, 0), new Shadow(ring, size * 0.05f, size * 0.05f, 0), new Shadow(ring, -size * 0.05f, size * 0.05f, 0) });
            float w = Kit.W(text, st), h = Kit.LH(st);
            var t = new UiSvg(Math.Max(1, w), Math.Max(1, h));
            t.Text(text, 0, 0, st);
            // (its own glyph ids, gl0, gl1…, would clash with the outer SVG's: made its own)
            string pre = _s.NewId("tx") + "-";
            var m = t.Markup.Replace("id=\"", "id=\"" + pre).Replace("href=\"#", "href=\"#" + pre).Replace("url(#", "url(#" + pre);
            int a = m.IndexOf('>');
            _b.Append($"<svg x=\"{F(cx - w / 2)}\" y=\"{F(cy - h / 2)}\"").Append(m.Substring(4, a - 4).Replace("xmlns=\"http://www.w3.org/2000/svg\"", "")).Append('>').Append(m.Substring(a + 1));
            return this;
        }

        // ---- the pieces ----------------------------------------------------------------------------------------------
        /// <summary>A star of `n` points (outer R, inner r) about (cx, cy), turned `rot` degrees.</summary>
        public static string StarD(double cx, double cy, double R, double r, int n = 5, double rot = 0)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < n * 2; i++)
            {
                double a = (rot - 90 + i * 180.0 / n) * Math.PI / 180, rr = i % 2 == 0 ? R : r;
                sb.Append(i == 0 ? "M" : "L").Append(F(cx + Math.Cos(a) * rr)).Append(' ').Append(F(cy + Math.Sin(a) * rr)).Append(' ');
            }
            return sb.Append('Z').ToString();
        }

        /// <summary>A soft star: its points rounded (the outline's round join).</summary>
        public Pen Star(double cx, double cy, double R, string fill = null, double rot = 0, int n = 5, double inner = 0.5, float sw = SW)
        {
            Path(StarD(cx, cy, R, R * inner, n, rot), fill ?? Lin("#fff4a8", "#ffb81c"), INK, sw);
            return Gloss(cx - R * 0.18, cy - R * 0.25, R * 0.22, R * 0.13, -30, 0.7);
        }

        /// <summary>A four-point twinkle (no outline).</summary>
        public Pen Twinkle(double cx, double cy, double s, string fill = "#ffffff")
        {
            double k = s * 0.22;
            return Path($"M{F(cx)} {F(cy - s)} Q{F(cx + k)} {F(cy - k)} {F(cx + s)} {F(cy)} Q{F(cx + k)} {F(cy + k)} {F(cx)} {F(cy + s)} Q{F(cx - k)} {F(cy + k)} {F(cx - s)} {F(cy)} Q{F(cx - k)} {F(cy - k)} {F(cx)} {F(cy - s)} Z", fill, null);
        }

        public static string HeartD(double cx, double cy, double s) =>
            $"M{F(cx)} {F(cy + s * 0.9)} C{F(cx - s * 0.2)} {F(cy + s * 0.72)} {F(cx - s)} {F(cy + s * 0.2)} {F(cx - s)} {F(cy - s * 0.3)} C{F(cx - s)} {F(cy - s * 0.82)} {F(cx - s * 0.42)} {F(cy - s * 0.98)} {F(cx)} {F(cy - s * 0.52)} C{F(cx + s * 0.42)} {F(cy - s * 0.98)} {F(cx + s)} {F(cy - s * 0.82)} {F(cx + s)} {F(cy - s * 0.3)} C{F(cx + s)} {F(cy + s * 0.2)} {F(cx + s * 0.2)} {F(cy + s * 0.72)} {F(cx)} {F(cy + s * 0.9)} Z";

        public Pen Heart(double cx, double cy, double s, string fill = null, float sw = SW)
        {
            Path(HeartD(cx, cy, s), fill ?? Lin("#ffb3cf", "#ff4f8b"), INK, sw);
            return Gloss(cx - s * 0.48, cy - s * 0.38, s * 0.22, s * 0.14, -35, 0.75);
        }

        public Pen Coin(double cx, double cy, double r, float sw = SW, string mark = "star")
        {
            Circle(cx, cy + r * 0.12, r, "#c97a00", INK, sw);
            Circle(cx, cy, r, Ball("#fff6c2", "#ffd23f", "#f0a21c"), INK, sw);
            Circle(cx, cy, r * 0.7, "none", "#e08a00", Math.Max(1.2f, sw * 0.55f));
            if (mark == "star") Path(StarD(cx, cy + r * 0.04, r * 0.42, r * 0.2), "#ffe98a", "#d08000", Math.Max(1, sw * 0.4f));
            else if (mark == "paw") Paw(cx, cy + r * 0.05, r * 0.5, "#e59a00");
            return Gloss(cx - r * 0.38, cy - r * 0.45, r * 0.28, r * 0.14, -30, 0.8);
        }

        /// <summary>A coin seen edge-on in a stack: an ellipse with its side.</summary>
        public Pen CoinFlat(double cx, double cy, double rx, float sw = 2.6f)
        {
            double ry = rx * 0.36, side = rx * 0.32;
            Path($"M{F(cx - rx)} {F(cy)} V{F(cy + side)} A{F(rx)} {F(ry)} 0 0 0 {F(cx + rx)} {F(cy + side)} V{F(cy)} Z", "#e89a10", INK, sw);
            Ellipse(cx, cy, rx, ry, Lin("#fff2a6", "#ffc82e"), INK, sw);
            return Ellipse(cx, cy, rx * 0.62, ry * 0.58, "none", "#e8a010", 1.4f);
        }

        public Pen CoinStack(double cx, double bottom, double rx, int n)
        {
            for (int i = 0; i < n; i++) CoinFlat(cx, bottom - rx * 0.32 - i * rx * 0.36, rx);
            return this;
        }

        public Pen Gem(double cx, double cy, double s, string light = "#d6f7ff", string color = "#4fd2ff", string dark = "#1b8fd6", float sw = SW)
        {
            double t = cy - s * 0.55, m = cy - s * 0.15, b = cy + s * 0.75;
            Path($"M{F(cx - s * 0.45)} {F(t)} H{F(cx + s * 0.45)} L{F(cx + s * 0.85)} {F(m)} L{F(cx)} {F(b)} L{F(cx - s * 0.85)} {F(m)} Z", Lin(light, dark), INK, sw);
            Path($"M{F(cx - s * 0.85)} {F(m)} H{F(cx + s * 0.85)} M{F(cx - s * 0.45)} {F(t)} L{F(cx - s * 0.2)} {F(m)} L{F(cx)} {F(b)} L{F(cx + s * 0.2)} {F(m)} L{F(cx + s * 0.45)} {F(t)}", "none", dark, Math.Max(1.2f, sw * 0.45f));
            Path($"M{F(cx - s * 0.45)} {F(t)} L{F(cx - s * 0.2)} {F(m)} H{F(cx - s * 0.85)} Z", "rgba(255,255,255,0.55)", null);
            return Path($"M{F(cx + s * 0.2)} {F(m)} L{F(cx)} {F(b)} L{F(cx + s * 0.85)} {F(m)} Z", color, null);
        }

        public Pen Flame(double cx, double cy, double s, float sw = SW)
        {
            Path($"M{F(cx)} {F(cy - s)} C{F(cx + s * 0.25)} {F(cy - s * 0.55)} {F(cx + s * 0.75)} {F(cy - s * 0.35)} {F(cx + s * 0.7)} {F(cy + s * 0.25)} C{F(cx + s * 0.66)} {F(cy + s * 0.75)} {F(cx + s * 0.3)} {F(cy + s)} {F(cx)} {F(cy + s)} C{F(cx - s * 0.32)} {F(cy + s)} {F(cx - s * 0.7)} {F(cy + s * 0.75)} {F(cx - s * 0.7)} {F(cy + s * 0.3)} C{F(cx - s * 0.7)} {F(cy - s * 0.1)} {F(cx - s * 0.45)} {F(cy - s * 0.25)} {F(cx - s * 0.35)} {F(cy - s * 0.5)} C{F(cx - s * 0.15)} {F(cy - s * 0.3)} {F(cx - s * 0.1)} {F(cy - s * 0.7)} {F(cx)} {F(cy - s)} Z", Lin("#ffd23f", "#ff5a1f"), INK, sw);
            return Path($"M{F(cx)} {F(cy - s * 0.15)} C{F(cx + s * 0.18)} {F(cy + s * 0.1)} {F(cx + s * 0.38)} {F(cy + s * 0.3)} {F(cx + s * 0.32)} {F(cy + s * 0.58)} C{F(cx + s * 0.25)} {F(cy + s * 0.82)} {F(cx - s * 0.25)} {F(cy + s * 0.82)} {F(cx - s * 0.32)} {F(cy + s * 0.58)} C{F(cx - s * 0.38)} {F(cy + s * 0.3)} {F(cx - s * 0.15)} {F(cy + s * 0.15)} {F(cx)} {F(cy - s * 0.15)} Z", "#fff3a0", null);
        }

        public Pen Paw(double cx, double cy, double s, string fill = "#ffffff")
        {
            Ellipse(cx, cy + s * 0.25, s * 0.42, s * 0.34, fill, null);
            Ellipse(cx - s * 0.5, cy - s * 0.15, s * 0.16, s * 0.2, fill, null, 0, -20);
            Ellipse(cx - s * 0.18, cy - s * 0.42, s * 0.16, s * 0.21, fill, null, 0, -5);
            Ellipse(cx + s * 0.18, cy - s * 0.42, s * 0.16, s * 0.21, fill, null, 0, 5);
            return Ellipse(cx + s * 0.5, cy - s * 0.15, s * 0.16, s * 0.2, fill, null, 0, 20);
        }

        /// <summary>A ribbon banner across (cx, cy), `w` wide, with `text` on it.</summary>
        public Pen Ribbon(double cx, double cy, double w, string text, string color = "#ff5f8f", string dark = "#c23a68", float size = 15)
        {
            double h = size * 1.15, hw = w / 2, tail = h * 0.75;
            Path($"M{F(cx - hw - tail * 0.2)} {F(cy - h * 0.25)} H{F(cx - hw + tail)} V{F(cy + h * 0.75)} H{F(cx - hw - tail * 0.2)} L{F(cx - hw + tail * 0.35)} {F(cy + h * 0.25)} Z", dark, INK, 2.6f);
            Path($"M{F(cx + hw + tail * 0.2)} {F(cy - h * 0.25)} H{F(cx + hw - tail)} V{F(cy + h * 0.75)} H{F(cx + hw + tail * 0.2)} L{F(cx + hw - tail * 0.35)} {F(cy + h * 0.25)} Z", dark, INK, 2.6f);
            Path($"M{F(cx - hw)} {F(cy - h * 0.5)} Q{F(cx)} {F(cy - h * 0.72)} {F(cx + hw)} {F(cy - h * 0.5)} V{F(cy + h * 0.5)} Q{F(cx)} {F(cy + h * 0.28)} {F(cx - hw)} {F(cy + h * 0.5)} Z", Lin(Lighten(color), color), INK, 2.6f);
            return text == null ? this : Text(text, cx, cy - h * 0.06, size, "#ffffff", dark);
        }

        /// <summary>A number plaque (a rounded tag) centred at (cx, cy).</summary>
        public Pen Tag(double cx, double cy, string text, string color = "#ffffff", string ring = INK, float size = 16, string bg = null)
        {
            var st = Kit.T(Kit.Display, size, color);
            double w = Kit.W(text, st) + size * 0.9, h = size * 1.25;
            Rect(cx - w / 2, cy - h / 2 + 2, w, h, h / 2, ring, INK, 2.6f);
            Rect(cx - w / 2, cy - h / 2, w, h, h / 2, bg ?? Lin("#ffffff", "#ffe2b8"), INK, 2.6f);
            return Text(text, cx, cy - size * 0.02, size, "#ffffff", ring);
        }

        public Pen Laurel(double cx, double cy, double r, string leaf = "#7ed957", string dark = "#3e9b3a", int leaves = 6)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                Line($"M{F(cx + side * r * 0.25)} {F(cy + r)} Q{F(cx + side * r * 1.05)} {F(cy + r * 0.75)} {F(cx + side * r * 0.95)} {F(cy - r * 0.35)}", dark, 2.4f);
                for (int i = 0; i < leaves; i++)
                {
                    double t = (i + 0.6) / leaves, a = Math.PI * (0.62 - t * 0.78);
                    double x = cx + side * Math.Cos(a) * r * 0.98, y = cy + Math.Sin(a) * r * 0.92;
                    double rot = side * (90 - (0.62 - t * 0.78) * 180) + (side < 0 ? 180 : 0) + side * 35;
                    Ellipse(x, y, r * 0.2, r * 0.09, Lin(leaf, dark), INK, 1.8f, rot);
                }
            }
            return this;
        }

        public Pen Crown(double cx, double cy, double s, string fill = null)
        {
            double w = s, h = s * 0.62;
            Path($"M{F(cx - w * 0.5)} {F(cy + h * 0.5)} L{F(cx - w * 0.58)} {F(cy - h * 0.45)} L{F(cx - w * 0.25)} {F(cy - h * 0.05)} L{F(cx)} {F(cy - h * 0.6)} L{F(cx + w * 0.25)} {F(cy - h * 0.05)} L{F(cx + w * 0.58)} {F(cy - h * 0.45)} L{F(cx + w * 0.5)} {F(cy + h * 0.5)} Z", fill ?? Lin("#fff2a0", "#ffb81c"), INK, SW);
            Circle(cx, cy + h * 0.18, s * 0.08, "#ff5f8f", INK, 1.8f);
            Circle(cx - w * 0.3, cy + h * 0.22, s * 0.055, "#5cc4ff", INK, 1.6f);
            Circle(cx + w * 0.3, cy + h * 0.22, s * 0.055, "#6fe0a0", INK, 1.6f);
            foreach (var x in new[] { -0.58, 0.0, 0.58 }) Circle(cx + w * x, cy - h * (x == 0 ? 0.6 : 0.45) - s * 0.05, s * 0.06, "#fff6c2", INK, 1.6f);
            return this;
        }

        public Pen Trophy(double cx, double cy, double s, string top = "#fff2a0", string bottom = "#f0a21c")
        {
            Path($"M{F(cx - s * 0.36)} {F(cy - s * 0.4)} C{F(cx - s * 0.72)} {F(cy - s * 0.42)} {F(cx - s * 0.7)} {F(cy + s * 0.02)} {F(cx - s * 0.28)} {F(cy + s * 0.06)}", "none", INK, SW + 1);
            Path($"M{F(cx + s * 0.36)} {F(cy - s * 0.4)} C{F(cx + s * 0.72)} {F(cy - s * 0.42)} {F(cx + s * 0.7)} {F(cy + s * 0.02)} {F(cx + s * 0.28)} {F(cy + s * 0.06)}", "none", INK, SW + 1);
            Rect(cx - s * 0.32, cy + s * 0.5, s * 0.64, s * 0.16, s * 0.05, Lin("#b36a3a", "#7a4520"));
            Rect(cx - s * 0.1, cy + s * 0.2, s * 0.2, s * 0.32, 0, Lin(top, bottom));
            Path($"M{F(cx - s * 0.42)} {F(cy - s * 0.55)} H{F(cx + s * 0.42)} C{F(cx + s * 0.42)} {F(cy + s * 0.05)} {F(cx + s * 0.2)} {F(cy + s * 0.24)} {F(cx)} {F(cy + s * 0.24)} C{F(cx - s * 0.2)} {F(cy + s * 0.24)} {F(cx - s * 0.42)} {F(cy + s * 0.05)} {F(cx - s * 0.42)} {F(cy - s * 0.55)} Z", Lin(top, bottom), INK, SW);
            return Gloss(cx - s * 0.22, cy - s * 0.3, s * 0.07, s * 0.16, 10, 0.75);
        }

        /// <summary>A treasure chest: lid open (a glow out of it) or shut.</summary>
        public Pen Chest(double cx, double cy, double s, bool open, string wood = "#c8783c", string band = "#ffd23f")
        {
            double w = s, h = s * 0.5, top = cy - h * 0.1;
            if (open)
            {
                Path($"M{F(cx - w * 0.46)} {F(top)} L{F(cx - w * 0.6)} {F(top - h * 1.1)} L{F(cx + w * 0.6)} {F(top - h * 1.1)} L{F(cx + w * 0.46)} {F(top)} Z", "rgba(255,240,150,0.75)", null);
                Path($"M{F(cx - w * 0.5)} {F(top)} L{F(cx - w * 0.44)} {F(top - h * 0.62)} H{F(cx + w * 0.44)} L{F(cx + w * 0.5)} {F(top)} Z", Lin("#8a4a22", "#a65d2c"));
                Coin(cx - w * 0.14, top - h * 0.12, s * 0.12, 2.2f); Coin(cx + w * 0.16, top - h * 0.18, s * 0.11, 2.2f); Gem(cx, top - h * 0.3, s * 0.12, sw: 2.2f);
            }
            else
            {
                Path($"M{F(cx - w * 0.5)} {F(top)} V{F(top - h * 0.35)} C{F(cx - w * 0.5)} {F(top - h * 0.95)} {F(cx + w * 0.5)} {F(top - h * 0.95)} {F(cx + w * 0.5)} {F(top - h * 0.35)} V{F(top)} Z", Lin(Lighten(wood), wood));
                Path($"M{F(cx - w * 0.1)} {F(top)} V{F(top - h * 0.74)} H{F(cx + w * 0.1)} V{F(top)} Z", Lin("#fff2a0", band), INK, 2.4f);
            }
            Rect(cx - w * 0.5, top, w, h, s * 0.05, Lin(wood, Darken(wood)));
            Rect(cx - w * 0.1, top, w * 0.2, h, 0, Lin("#fff2a0", band), INK, 2.4f);
            Rect(cx - w * 0.07, top + h * 0.12, w * 0.14, h * 0.26, s * 0.03, "#7a4520", INK, 2);
            return this;
        }

        public Pen Sparkles(params (double x, double y, double s)[] at)
        {
            foreach (var (x, y, s) in at) Twinkle(x, y, s, "#fffbe0");
            return this;
        }

        // ---- the squishy -----------------------------------------------------------------------------------------------
        /// <summary>A squishy: a soft dome (w x h, its middle at cx, cy), its colour, its face. `squash` &gt; 1 flattens it.</summary>
        public Pen Blob(double cx, double cy, double w, double h, string color, Mood mood = Mood.Happy, string ears = null, double tilt = 0, string light = null, string dark = null)
        {
            light ??= Lighten(color); dark ??= Darken(color);
            if (tilt != 0) _b.Append($"<g transform=\"rotate({F(tilt)} {F(cx)} {F(cy + h * 0.4)})\">");
            double hw = w / 2, hh = h / 2;
            switch (ears)
            {
                case "cat":
                    Path($"M{F(cx - hw * 0.78)} {F(cy - hh * 0.35)} L{F(cx - hw * 0.72)} {F(cy - hh * 1.18)} L{F(cx - hw * 0.22)} {F(cy - hh * 0.82)} Z", color);
                    Path($"M{F(cx + hw * 0.78)} {F(cy - hh * 0.35)} L{F(cx + hw * 0.72)} {F(cy - hh * 1.18)} L{F(cx + hw * 0.22)} {F(cy - hh * 0.82)} Z", color);
                    Path($"M{F(cx - hw * 0.66)} {F(cy - hh * 0.55)} L{F(cx - hw * 0.64)} {F(cy - hh * 0.98)} L{F(cx - hw * 0.38)} {F(cy - hh * 0.8)} Z", "#ffb3cf", null);
                    Path($"M{F(cx + hw * 0.66)} {F(cy - hh * 0.55)} L{F(cx + hw * 0.64)} {F(cy - hh * 0.98)} L{F(cx + hw * 0.38)} {F(cy - hh * 0.8)} Z", "#ffb3cf", null);
                    break;
                case "bunny":
                    Ellipse(cx - hw * 0.35, cy - hh * 1.2, hw * 0.17, hh * 0.55, color, INK, SW, -12);
                    Ellipse(cx + hw * 0.35, cy - hh * 1.2, hw * 0.17, hh * 0.55, color, INK, SW, 12);
                    Ellipse(cx - hw * 0.35, cy - hh * 1.2, hw * 0.07, hh * 0.38, "#ffb3cf", null, 0, -12);
                    Ellipse(cx + hw * 0.35, cy - hh * 1.2, hw * 0.07, hh * 0.38, "#ffb3cf", null, 0, 12);
                    break;
                case "bear":
                    Circle(cx - hw * 0.62, cy - hh * 0.78, hw * 0.22, color); Circle(cx + hw * 0.62, cy - hh * 0.78, hw * 0.22, color);
                    Circle(cx - hw * 0.62, cy - hh * 0.78, hw * 0.1, "#ffb3cf", null); Circle(cx + hw * 0.62, cy - hh * 0.78, hw * 0.1, "#ffb3cf", null);
                    break;
                case "sprout":
                    Line($"M{F(cx)} {F(cy - hh * 0.92)} Q{F(cx + hw * 0.05)} {F(cy - hh * 1.25)} {F(cx)} {F(cy - hh * 1.35)}", INK, 2.6f);
                    Ellipse(cx - hw * 0.2, cy - hh * 1.32, hw * 0.2, hh * 0.1, Lin("#a8f07a", "#4cbf4a"), INK, 2.2f, -25);
                    Ellipse(cx + hw * 0.2, cy - hh * 1.38, hw * 0.2, hh * 0.1, Lin("#a8f07a", "#4cbf4a"), INK, 2.2f, 25);
                    break;
                case "antenna":
                    Line($"M{F(cx - hw * 0.2)} {F(cy - hh * 0.9)} Q{F(cx - hw * 0.35)} {F(cy - hh * 1.3)} {F(cx - hw * 0.4)} {F(cy - hh * 1.4)}", INK, 2.4f);
                    Line($"M{F(cx + hw * 0.2)} {F(cy - hh * 0.9)} Q{F(cx + hw * 0.35)} {F(cy - hh * 1.3)} {F(cx + hw * 0.4)} {F(cy - hh * 1.4)}", INK, 2.4f);
                    Circle(cx - hw * 0.4, cy - hh * 1.42, hw * 0.09, "#ffe45c", INK, 2); Circle(cx + hw * 0.4, cy - hh * 1.42, hw * 0.09, "#ffe45c", INK, 2);
                    break;
            }
            // the body: a dome with a soft bottom
            string d = $"M{F(cx - hw * 0.92)} {F(cy + hh * 0.86)} C{F(cx - hw * 1.12)} {F(cy + hh * 0.2)} {F(cx - hw * 1.0)} {F(cy - hh)} {F(cx)} {F(cy - hh)} C{F(cx + hw * 1.0)} {F(cy - hh)} {F(cx + hw * 1.12)} {F(cy + hh * 0.2)} {F(cx + hw * 0.92)} {F(cy + hh * 0.86)} Q{F(cx)} {F(cy + hh * 1.12)} {F(cx - hw * 0.92)} {F(cy + hh * 0.86)} Z";
            Path(d, Ball(light, color, dark));
            Gloss(cx - hw * 0.45, cy - hh * 0.55, hw * 0.26, hh * 0.14, -28, 0.7);
            Face(cx, cy + hh * 0.1, Math.Min(w, h * 1.15) / 50, mood);
            if (tilt != 0) _b.Append("</g>");
            return this;
        }

        /// <summary>A face (its middle at cx, cy; k 1 = a 50-wide squishy's).</summary>
        public Pen Face(double cx, double cy, double k, Mood mood)
        {
            double ex = 9 * k, ey = cy - 2 * k, er = 3.4 * k, sw = Math.Max(1.4, 2.2 * k);
            string eyeArc(double x, bool up) => up ? $"M{F(x - er)} {F(ey + er * 0.3)} Q{F(x)} {F(ey - er * 1.3)} {F(x + er)} {F(ey + er * 0.3)}" : $"M{F(x - er)} {F(ey - er * 0.2)} Q{F(x)} {F(ey + er * 1.1)} {F(x + er)} {F(ey - er * 0.2)}";
            void Dot(double x) { Circle(x, ey, er, INK, null); Circle(x - er * 0.35, ey - er * 0.4, er * 0.38, "#ffffff", null); }
            switch (mood)
            {
                case Mood.Joy: case Mood.Proud: Line(eyeArc(cx - ex, true), INK, (float)sw); Line(eyeArc(cx + ex, true), INK, (float)sw); break;
                case Mood.Sleepy: Line(eyeArc(cx - ex, false), INK, (float)sw); Line(eyeArc(cx + ex, false), INK, (float)sw); break;
                case Mood.Love: Path(HeartD(cx - ex, ey, er * 1.3), "#ff4f8b", null); Path(HeartD(cx + ex, ey, er * 1.3), "#ff4f8b", null); break;
                case Mood.Stars: Path(StarD(cx - ex, ey, er * 1.5, er * 0.7), "#ffc21a", INK, 1.2f); Path(StarD(cx + ex, ey, er * 1.5, er * 0.7), "#ffc21a", INK, 1.2f); break;
                case Mood.Wink: Dot(cx - ex); Line(eyeArc(cx + ex, true), INK, (float)sw); break;
                case Mood.Cool:
                    Path($"M{F(cx - ex - er * 2)} {F(ey - er * 1.1)} H{F(cx + ex + er * 2)} L{F(cx + ex + er * 1.6)} {F(ey + er * 1.2)} Q{F(cx + ex)} {F(ey + er * 1.8)} {F(cx + ex - er * 1.4)} {F(ey + er * 0.9)} L{F(cx)} {F(ey - er * 0.2)} L{F(cx - ex + er * 1.4)} {F(ey + er * 0.9)} Q{F(cx - ex)} {F(ey + er * 1.8)} {F(cx - ex - er * 1.6)} {F(ey + er * 1.2)} Z", "#3a2a40", INK, 1.4f);
                    Line($"M{F(cx - ex - er * 0.9)} {F(ey - er * 0.4)} L{F(cx - ex)} {F(ey - er * 0.4)}", "rgba(255,255,255,0.8)", (float)(sw * 0.7));
                    break;
                case Mood.Dizzy:
                    foreach (var x in new[] { cx - ex, cx + ex }) Line($"M{F(x - er)} {F(ey - er)} L{F(x + er)} {F(ey + er)} M{F(x + er)} {F(ey - er)} L{F(x - er)} {F(ey + er)}", INK, (float)sw);
                    break;
                default: Dot(cx - ex); Dot(cx + ex); break;
            }
            // cheeks
            Ellipse(cx - ex * 1.55, cy + 3 * k, 3.6 * k, 2.2 * k, "rgba(255,120,150,0.55)", null);
            Ellipse(cx + ex * 1.55, cy + 3 * k, 3.6 * k, 2.2 * k, "rgba(255,120,150,0.55)", null);
            double my = cy + 3.2 * k;
            switch (mood)
            {
                case Mood.Wow: Ellipse(cx, my + 1 * k, 2.4 * k, 3 * k, "#7a2a3a", INK, (float)(sw * 0.8)); break;
                case Mood.Joy: case Mood.Stars: case Mood.Love:
                    Path($"M{F(cx - 4.5 * k)} {F(my - 0.6 * k)} Q{F(cx)} {F(my + 6.5 * k)} {F(cx + 4.5 * k)} {F(my - 0.6 * k)} Z", "#7a2a3a", INK, (float)(sw * 0.8));
                    Ellipse(cx, my + 2.6 * k, 2.2 * k, 1.2 * k, "#ff7a9a", null);
                    break;
                case Mood.Sleepy: Ellipse(cx, my + 0.6 * k, 1.6 * k, 1.9 * k, "#7a2a3a", null); break;
                case Mood.Yum:
                    Line($"M{F(cx - 3.5 * k)} {F(my - 0.4 * k)} Q{F(cx)} {F(my + 3.2 * k)} {F(cx + 3.5 * k)} {F(my - 0.4 * k)}", INK, (float)sw);
                    Ellipse(cx + 2.2 * k, my + 2.2 * k, 1.6 * k, 2.2 * k, "#ff7a9a", INK, (float)(sw * 0.6));
                    break;
                case Mood.Dizzy: Line($"M{F(cx - 4 * k)} {F(my + 1 * k)} Q{F(cx - 2 * k)} {F(my - 1 * k)} {F(cx)} {F(my + 1 * k)} Q{F(cx + 2 * k)} {F(my + 3 * k)} {F(cx + 4 * k)} {F(my + 1 * k)}", INK, (float)sw); break;
                case Mood.Shy: Line($"M{F(cx - 2 * k)} {F(my + 0.6 * k)} Q{F(cx)} {F(my + 2 * k)} {F(cx + 2 * k)} {F(my + 0.6 * k)}", INK, (float)sw); break;
                default: Line($"M{F(cx - 3.2 * k)} {F(my - 0.2 * k)} Q{F(cx - 1.6 * k)} {F(my + 2.4 * k)} {F(cx)} {F(my)} Q{F(cx + 1.6 * k)} {F(my + 2.4 * k)} {F(cx + 3.2 * k)} {F(my - 0.2 * k)}", INK, (float)sw); break;
            }
            return this;
        }

        // ---- colours ---------------------------------------------------------------------------------------------------
        public static string Lighten(string hex, double t = 0.55) => Mix(hex, "#ffffff", t);
        public static string Darken(string hex, double t = 0.3) => Mix(hex, "#4a2a14", t);

        public static string Mix(string a, string b, double t)
        {
            var (r1, g1, b1) = Rgb(a); var (r2, g2, b2) = Rgb(b);
            int R(double x, double y) => (int)Math.Round(x + (y - x) * t);
            return $"#{R(r1, r2):x2}{R(g1, g2):x2}{R(b1, b2):x2}";
        }

        static (int, int, int) Rgb(string hex)
        {
            hex = hex.TrimStart('#');
            if (hex.Length == 3) hex = $"{hex[0]}{hex[0]}{hex[1]}{hex[1]}{hex[2]}{hex[2]}";
            return (Convert.ToInt32(hex.Substring(0, 2), 16), Convert.ToInt32(hex.Substring(2, 2), 16), Convert.ToInt32(hex.Substring(4, 2), 16));
        }
    }
}
