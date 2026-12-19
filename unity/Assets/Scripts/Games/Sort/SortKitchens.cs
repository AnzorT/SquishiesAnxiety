// Squish Sort's ten kitchens, ten levels each (the user, 2026-12-12: "i want each room to be a kitchen and to have a
// different design, the higher the levels the more beautiful the kitchens will look like"): the level map's rooms
// (LevelMap roomOf / RoomSvg) and the level's backdrop. Kitchen 1 is the app's kitchen picture (Squishdoku's
// Rooms "kitchen"); 2-10 are drawn here in its style (flat pastel fills, thick brown outlines) in the same 1704 x 786
// picture space, its floor line at 472 (Rooms' kitchen Floor, 236/393), placed by Rooms.Geometry the same way, and
// grow fancier: a cottage, a farmhouse, a diner, a modern kitchen, a sunny pastel one, a patisserie, a chef's
// kitchen, a grand emerald-and-marble one and a palace (marble, gold, columns, drapes, a crystal chandelier).
// OPTIMIZATION.md: drawn once per screen (the map's strips, the level's backdrop), never per frame; one pass (no
// filters, masks or group opacity: see-through colours are rgba fills); repeated tiles, dots and planks are one path a
// colour; the floor runs down to the screen's bottom instead of copies of the whole picture. The markup is kept per
// kitchen and floor depth (Art), so map strips of the same kitchen don't build it again.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SquishSquad.Games.Squishdoku;

namespace SquishSquad.Games.Sort
{
    public static class SortKitchens
    {
        public const int COUNT = 10;
        /// <summary>The kitchens' names (the map's sign where a kitchen starts: its two words on two lines).</summary>
        public static readonly string[] Names =
        {
            "Little Kitchen", "Cottage Kitchen", "Farmhouse Kitchen", "Diner Kitchen", "Modern Kitchen",
            "Sunny Kitchen", "Pastry Kitchen", "Chef's Kitchen", "Grand Kitchen", "Palace Kitchen",
        };
        /// <summary>Each kitchen's wall colour (what shows round the picture).</summary>
        static readonly string[] Walls = { "#efc499", "#fbe7b5", "#d3e2c6", "#c4ebdf", "#eef0f2", "#fadfd9", "#fff3e8", "#f6f1e7", "#f6f0e2", "#fbf0dc" };

        /// <summary>The room key of kitchen k (1-10): kitchen 1 is Rooms' "kitchen".</summary>
        public static string Key(int k) => k <= 1 ? "kitchen" : "sort-kitchen-" + k;
        public static int Of(string key) =>
            key != null && key.StartsWith("sort-kitchen-", StringComparison.Ordinal) && int.TryParse(key.Substring(13), NumberStyles.Integer, CultureInfo.InvariantCulture, out int k)
                ? Math.Max(1, Math.Min(COUNT, k)) : 1;
        /// <summary>The kitchen level lv is played in.</summary>
        public static string RoomOf(int lv) => Key(Levels.KitchenOf(lv));
        public static string NameOf(int lv) => Names[Levels.KitchenOf(lv) - 1];

        // ---- the star gates (Games/Shared/StarGate, the user 2026-12-12: the stars "a required field in order to progress
        // to the next room"): each kitchen after the first opens with 2 stars for every level before it -----------------
        static Func<int, int> _gateAt;
        /// <summary>The stars level lv asks for if it opens a kitchen, else 0.</summary>
        public static Func<int, int> GateAt => _gateAt ??= SquishSquad.Games.Shared.StarGate.ByRooms(i => RoomOf(i + 1), Levels.LEVELS);
        /// <summary>The player's stars (every level's best, summed).</summary>
        public static int StarsHave(IDictionary<string, object> profile) => (int)Levels.StarsIn(Levels.Record(profile), "fridge");
        /// <summary>The words for level lv held at its kitchen's gate (it's the player's next level and wants more stars),
        /// or null when it's open. An older save already past a gate isn't held (only the next level can be).</summary>
        public static string Held(IDictionary<string, object> profile, int lv)
        {
            int cur = (int)Levels.Record(profile).Fridge.Lv, have = StarsHave(profile);
            return SquishSquad.Games.Shared.StarGate.Holds(lv, cur, have, GateAt) ? SquishSquad.Games.Shared.StarGate.Message(GateAt(lv), have) : null;
        }

        const double W = 1704, H = 786, FLOOR = 472;
        static string F(double v) => SquishSquad.Ui.UiSvg.F(v);

        /// <summary>The kitchen filling `width` x `height` (Rooms.Svg's geometry: `full`, the map's whole room; else a
        /// level's, the floor line 30% down), only its left `clipW` when given (a map strip cut short).</summary>
        public static string Svg(string room, double width, double height, bool full = false, double clipW = 0)
        {
            int k = Of(room);
            if (k <= 1) return Rooms.Svg("kitchen", "day", width, height, full, clipW);
            var g = Rooms.Geometry("kitchen", width, height, full);
            double s = g.W / W;
            int floorTo = (int)Math.Ceiling(Math.Max(H, (height - g.Top) / s + 2));
            double vw = clipW > 0 ? Math.Min(width, clipW) : width;
            var sb = new StringBuilder(Art(k, floorTo).Length + 400);
            sb.Append($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(vw)}\" height=\"{F(height)}\" viewBox=\"0 0 {F(vw)} {F(height)}\">");
            sb.Append($"<rect x=\"0\" y=\"0\" width=\"{F(vw)}\" height=\"{F(height)}\" fill=\"{Walls[k - 1]}\"/>");
            sb.Append($"<g transform=\"translate({F(g.Left)} {F(g.Top)}) scale({s.ToString("0.#####", CultureInfo.InvariantCulture)})\">");
            sb.Append(Art(k, floorTo));
            return sb.Append("</g></svg>").ToString();
        }

        // ---- the pictures, in the 1704 x 786 space (the floor drawn down to floorTo) --------------------------------------
        static readonly Dictionary<(int, int), string> _art = new Dictionary<(int, int), string>();

        static string Art(int k, int floorTo)
        {
            if (_art.TryGetValue((k, floorTo), out var a)) return a;
            var p = new Pen { FloorTo = floorTo };
            switch (k)
            {
                case 2: Cottage(p); break;
                case 3: Farmhouse(p); break;
                case 4: Diner(p); break;
                case 5: Modern(p); break;
                case 6: Sunny(p); break;
                case 7: Patisserie(p); break;
                case 8: Chef(p); break;
                case 9: Grand(p); break;
                default: Palace(p); break;
            }
            a = p.Markup;
            if (_art.Count > 24) _art.Clear();
            _art[(k, floorTo)] = a;
            return a;
        }

        /// <summary>A picture's shapes: paths with the house outline (INK, round joins), gradients in its defs.</summary>
        sealed class Pen
        {
            public const string INK = "#5b3a29";
            public const double SW = 5;
            public double FloorTo;
            readonly StringBuilder _s = new StringBuilder(32768), _defs = new StringBuilder();
            int _ids;

            public string Markup => _defs.Length > 0 ? "<defs>" + _defs + "</defs>" + _s : _s.ToString();

            public Pen Path(string d, string fill, string stroke = INK, double sw = SW)
            {
                if (string.IsNullOrEmpty(d)) return this;
                _s.Append("<path d=\"").Append(d).Append("\" fill=\"").Append(fill ?? "none").Append('"');
                if (stroke != null) _s.Append(" stroke=\"").Append(stroke).Append("\" stroke-width=\"").Append(F(sw)).Append("\" stroke-linejoin=\"round\" stroke-linecap=\"round\"");
                _s.Append("/>");
                return this;
            }
            public Pen Fill(string d, string fill) => Path(d, fill, null);
            /// <summary>Shapes drawn into a group moved by `transform` (no opacity: no layer).</summary>
            public Pen Group(string transform, Action<Pen> draw)
            {
                _s.Append("<g transform=\"").Append(transform).Append("\">");
                draw(this);
                _s.Append("</g>");
                return this;
            }
            public Pen Line(string d, string stroke, double sw = SW) => Path(d, null, stroke, sw);
            public Pen Rect(double x, double y, double w, double h, string fill, double r = 0, string stroke = INK, double sw = SW) =>
                Path(r > 0 ? RR(x, y, w, h, r) : R(x, y, w, h), fill, stroke, sw);
            public Pen Circle(double cx, double cy, double r, string fill, string stroke = INK, double sw = SW) => Path(C(cx, cy, r), fill, stroke, sw);
            public Pen Ellipse(double cx, double cy, double rx, double ry, string fill, string stroke = INK, double sw = SW) => Path(E(cx, cy, rx, ry), fill, stroke, sw);

            /// <summary>A gradient from c0 to c1 (top to bottom, or left to right), its id for fill="url(#id)".</summary>
            public string Grad(string c0, string c1, bool across = false, double o0 = 1, double o1 = 1)
            {
                string id = "kg" + (_ids++);
                _defs.Append($"<linearGradient id=\"{id}\" x1=\"0\" y1=\"0\" x2=\"{(across ? 1 : 0)}\" y2=\"{(across ? 0 : 1)}\">");
                _defs.Append($"<stop offset=\"0\" stop-color=\"{c0}\" stop-opacity=\"{F(o0)}\"/><stop offset=\"1\" stop-color=\"{c1}\" stop-opacity=\"{F(o1)}\"/></linearGradient>");
                return $"url(#{id})";
            }

            /// <summary>A round glow: c at the middle fading out.</summary>
            public string Glow(string c, double o)
            {
                string id = "kg" + (_ids++);
                _defs.Append($"<radialGradient id=\"{id}\"><stop offset=\"0\" stop-color=\"{c}\" stop-opacity=\"{F(o)}\"/><stop offset=\"1\" stop-color=\"{c}\" stop-opacity=\"0\"/></radialGradient>");
                return $"url(#{id})";
            }
        }

        // ---- path pieces --------------------------------------------------------------------------------------------------
        static string R(double x, double y, double w, double h) => $"M{F(x)} {F(y)}h{F(w)}v{F(h)}h{F(-w)}Z";
        static string RR(double x, double y, double w, double h, double r)
        {
            r = Math.Min(r, Math.Min(w, h) / 2);
            return $"M{F(x + r)} {F(y)}h{F(w - 2 * r)}a{F(r)} {F(r)} 0 0 1 {F(r)} {F(r)}v{F(h - 2 * r)}a{F(r)} {F(r)} 0 0 1 {F(-r)} {F(r)}" +
                   $"h{F(-(w - 2 * r))}a{F(r)} {F(r)} 0 0 1 {F(-r)} {F(-r)}v{F(-(h - 2 * r))}a{F(r)} {F(r)} 0 0 1 {F(r)} {F(-r)}Z";
        }
        static string C(double cx, double cy, double r) => E(cx, cy, r, r);
        static string E(double cx, double cy, double rx, double ry) =>
            $"M{F(cx - rx)} {F(cy)}a{F(rx)} {F(ry)} 0 1 0 {F(2 * rx)} 0a{F(rx)} {F(ry)} 0 1 0 {F(-2 * rx)} 0Z";
        /// <summary>A box with a round top (an arched window, a dome): w wide, h high, the arch w/2 round.</summary>
        static string Arch(double x, double y, double w, double h)
        {
            double r = w / 2;
            return $"M{F(x)} {F(y + h)}V{F(y + r)}a{F(r)} {F(r)} 0 0 1 {F(w)} 0V{F(y + h)}Z";
        }
        static string Poly(params double[] xy)
        {
            var sb = new StringBuilder("M");
            for (int i = 0; i < xy.Length; i += 2) sb.Append(i == 0 ? "" : "L").Append(F(xy[i])).Append(' ').Append(F(xy[i + 1]));
            return sb.Append('Z').ToString();
        }

        // ---- repeated tiles, as one path each ----------------------------------------------------------------------------
        /// <summary>Every other square of an s grid over the box (odd: which ones), cut at the box.</summary>
        static string Checker(double x0, double y0, double x1, double y1, double s, int odd = 0)
        {
            var sb = new StringBuilder();
            int r = 0;
            for (double y = y0; y < y1; y += s, r++)
            {
                int c = 0;
                for (double x = x0; x < x1; x += s, c++)
                    if (((r + c) & 1) == odd) sb.Append(R(x, y, Math.Min(s, x1 - x), Math.Min(s, y1 - y)));
            }
            return sb.ToString();
        }

        /// <summary>Grout: lines every sx across and sy down over the box.</summary>
        static string Grid(double x0, double y0, double x1, double y1, double sx, double sy)
        {
            var sb = new StringBuilder();
            for (double y = y0 + sy; y < y1 - 0.5; y += sy) sb.Append($"M{F(x0)} {F(y)}H{F(x1)}");
            for (double x = x0 + sx; x < x1 - 0.5; x += sx) sb.Append($"M{F(x)} {F(y0)}V{F(y1)}");
            return sb.ToString();
        }

        /// <summary>Brick or plank joints: rows `rh` high, joints every `bw` along a row, each row shifted by `shift` x bw.</summary>
        static string Bricks(double x0, double y0, double x1, double y1, double bw, double rh, double shift = 0.5)
        {
            var sb = new StringBuilder();
            int row = 0;
            for (double y = y0; y < y1 - 0.5; y += rh, row++)
            {
                if (y > y0) sb.Append($"M{F(x0)} {F(y)}H{F(x1)}");
                double off = (row * shift % 1) * bw;
                for (double x = x0 + off; x < x1 - 0.5; x += bw) if (x > x0 + 0.5) sb.Append($"M{F(x)} {F(y)}V{F(Math.Min(y1, y + rh))}");
            }
            return sb.ToString();
        }

        /// <summary>Dots every gap (every other row shifted half a gap).</summary>
        static string Dots(double x0, double y0, double x1, double y1, double gap, double r)
        {
            var sb = new StringBuilder();
            int row = 0;
            for (double y = y0 + gap / 2; y < y1; y += gap, row++)
                for (double x = x0 + (row % 2 == 0 ? gap / 2 : gap); x < x1; x += gap) sb.Append(C(x, y, r));
            return sb.ToString();
        }

        /// <summary>Harlequin: diamonds dw x dh on alternate places of the diamond grid (the base colour is the rest).</summary>
        static string Diamonds(double x0, double y0, double x1, double y1, double dw, double dh)
        {
            var sb = new StringBuilder();
            for (double cy = y0; cy < y1 + dh / 2; cy += dh)
                for (double cx = x0; cx < x1 + dw / 2; cx += dw)
                    sb.Append(Poly(cx, Math.Max(y0, cy - dh / 2), cx + dw / 2, cy, cx, Math.Min(y1, cy + dh / 2), cx - dw / 2, cy));
            return sb.ToString();
        }

        /// <summary>Herringbone joints: columns cw wide, their planks slanting one way then the other, rows rh apart.</summary>
        static string Herring(double x0, double y0, double x1, double y1, double cw, double rh)
        {
            var sb = new StringBuilder();
            int col = 0;
            for (double x = x0; x < x1; x += cw, col++)
            {
                if (x > x0) sb.Append($"M{F(x)} {F(y0)}V{F(y1)}");
                double dy = col % 2 == 0 ? cw * 0.5 : -cw * 0.5;
                for (double y = y0 - rh; y < y1 + rh; y += rh)
                {
                    double ya = y, yb = y + dy;
                    if (Math.Max(ya, yb) < y0 || Math.Min(ya, yb) > y1) continue;
                    // cut at the box's top and bottom
                    double t0 = 0, t1 = 1;
                    if (ya < y0) t0 = (y0 - ya) / (yb - ya); if (yb < y0) t1 = (y0 - ya) / (yb - ya);
                    if (ya > y1) t0 = (y1 - ya) / (yb - ya); if (yb > y1) t1 = (y1 - ya) / (yb - ya);
                    sb.Append($"M{F(x + cw * t0)} {F(ya + dy * t0)}L{F(x + cw * t1)} {F(ya + dy * t1)}");
                }
            }
            return sb.ToString();
        }

        // ---- the parts every kitchen has ---------------------------------------------------------------------------------
        /// <summary>The wall (0 to the floor) and the splashback (236 to 442) with its edge.</summary>
        static void Walls2(Pen p, string wall, string band)
        {
            p.Fill(R(0, 0, W, FLOOR), wall);
            if (band != null) p.Fill(R(0, 236, W, 206), band);
        }
        static void BandEdge(Pen p, string trim = null)
        {
            if (trim != null) p.Rect(-10, 228, W + 20, 14, trim);
            else p.Line($"M0 236H{F(W)}", Pen.INK);
        }
        static void Skirting(Pen p, string fill, string line = null)
        {
            p.Rect(-10, 442, W + 20, 30, fill);
            if (line != null) p.Line($"M0 452H{F(W)}", line, 3);
        }
        static void FloorShade(Pen p) => p.Fill(R(0, FLOOR, W, 110), p.Grad("#3c1e0a", "#3c1e0a", false, 0.2, 0));
        /// <summary>A soft shadow on the floor under something standing on it.</summary>
        static void Shadow(Pen p, double x, double w) => p.Ellipse(x + w / 2, FLOOR + 4, w * 0.56, 16, "rgba(60,30,10,0.16)", null);

        static void Window(Pen p, double x, double y, double w, double h, string frame, int cols, int rows, bool arched = false, string sky0 = "#a9dcff", string sky1 = "#e6f6ff")
        {
            string box = arched ? Arch(x, y, w, h) : RR(x, y, w, h, 14);
            p.Path(box, frame, Pen.INK, 6);
            double b = 16;
            string inner = arched ? Arch(x + b, y + b, w - 2 * b, h - 2 * b) : RR(x + b, y + b, w - 2 * b, h - 2 * b, 6);
            p.Path(inner, p.Grad(sky0, sky1), Pen.INK, 4);
            // a cloud and the light on the glass
            p.Fill(E(x + w * 0.36, y + h * 0.62, w * 0.12, h * 0.07) + E(x + w * 0.46, y + h * 0.58, w * 0.1, h * 0.08), "rgba(255,255,255,0.85)");
            p.Line($"M{F(x + b + 14)} {F(y + h * 0.55)}l{F(w * 0.16)} {F(-h * 0.16)}", "rgba(255,255,255,0.7)", 6);
            var sb = new StringBuilder();
            double top = arched ? y + w / 2 : y + b;
            for (int c = 1; c < cols; c++) sb.Append($"M{F(x + w * c / cols)} {F(arched && cols == 2 ? y + b : top)}V{F(y + h - b)}");
            for (int r = 1; r < rows; r++) { double yy = top + (y + h - b - top) * r / rows; sb.Append($"M{F(x + b)} {F(yy)}H{F(x + w - b)}"); }
            if (sb.Length > 0) { p.Line(sb.ToString(), Pen.INK, 12); p.Line(sb.ToString(), frame, 6); }
        }

        static void Plate(Pen p, double cx, double cy, double r, string rim, string mid) { p.Circle(cx, cy, r, rim); p.Circle(cx, cy, r * 0.62, mid, Pen.INK, 3); }
        static void Jar(Pen p, double x, double yBottom, double w, double h, string glass, string lid, string fill = null)
        {
            p.Rect(x, yBottom - h, w, h, glass, 10);
            if (fill != null) p.Rect(x + 6, yBottom - h * 0.62, w - 12, h * 0.62 - 6, fill, 6, null);
            p.Rect(x - 3, yBottom - h - 12, w + 6, 16, lid, 5);
        }
        static void Shelf(Pen p, double x, double y, double w, string wood)
        {
            p.Rect(x, y, w, 16, wood, 4);
            p.Path(Poly(x + 30, y + 16, x + 46, y + 16, x + 46, y + 40), wood, Pen.INK, 4);
            p.Path(Poly(x + w - 30, y + 16, x + w - 46, y + 16, x + w - 46, y + 40), wood, Pen.INK, 4);
        }
        static void Pendant(Pen p, double x, double y, string shade, string kind, double size = 1)
        {
            p.Line($"M{F(x)} -10V{F(y)}", Pen.INK, 4);
            p.Fill(C(x, y + 60 * size, 120 * size), p.Glow("#fff3b0", 0.55));
            double s = size;
            switch (kind)
            {
                case "dome": p.Path($"M{F(x - 58 * s)} {F(y + 50 * s)}a{F(58 * s)} {F(50 * s)} 0 0 1 {F(116 * s)} 0Z", shade); break;
                case "cone": p.Path(Poly(x - 18 * s, y, x + 18 * s, y, x + 52 * s, y + 56 * s, x - 52 * s, y + 56 * s), shade); break;
                case "globe": p.Circle(x, y + 34 * s, 34 * s, shade); p.Circle(x, y + 34 * s, 14 * s, "#fff2a8", Pen.INK, 3); break;
                case "bell": p.Path($"M{F(x - 16 * s)} {F(y)}h{F(32 * s)}c{F(4 * s)} {F(30 * s)} {F(30 * s)} {F(26 * s)} {F(34 * s)} {F(56 * s)}h{F(-100 * s)}c{F(4 * s)} {F(-30 * s)} {F(30 * s)} {F(-26 * s)} {F(34 * s)} {F(-56 * s)}Z", shade); break;
            }
            if (kind != "globe") p.Path(E(x, y + (kind == "dome" ? 52 : 58) * s, 18 * s, 8 * s), "#fff2a8", Pen.INK, 3);
        }
        static void Pot(Pen p, double cx, double yBottom, double w, double h, string fill)
        {
            p.Path($"M{F(cx - w / 2)} {F(yBottom - h)}h{F(w)}l{F(-w * 0.12)} {F(h)}h{F(-w * 0.76)}Z", fill);
            p.Rect(cx - w / 2 - 6, yBottom - h - 6, w + 12, 18, fill, 6);
        }
        /// <summary>A leafy plant: round leaves on stems about (cx, base).</summary>
        static void Leaves(Pen p, double cx, double baseY, double spread, double height, string leaf, string dark, int n = 7)
        {
            var stems = new StringBuilder();
            var lv = new StringBuilder();
            for (int i = 0; i < n; i++)
            {
                double t = n == 1 ? 0.5 : (double)i / (n - 1), a = (-0.5 + t) * 2.2;
                double reach = height * (0.62 + 0.3 * Math.Abs(Math.Cos(i * 1.7)));
                double ex = cx + Math.Sin(a) * spread * 0.7, ey = baseY - Math.Cos(a) * reach * 0.7;
                stems.Append($"M{F(cx)} {F(baseY)}Q{F(cx + (ex - cx) * 0.3)} {F(ey + (baseY - ey) * 0.4)} {F(ex)} {F(ey)}");
                // a leaf from the stem's end along its way out: L long, w wide
                double L = Math.Max(40, reach * 0.42), wd = L * 0.32, dx = Math.Sin(a), dy = -Math.Cos(a), px = -dy, py = dx;
                double tx = ex + dx * L, ty = ey + dy * L;
                lv.Append($"M{F(ex)} {F(ey)}C{F(ex + px * wd + dx * L * 0.25)} {F(ey + py * wd + dy * L * 0.25)} {F(tx + px * wd * 0.5 - dx * L * 0.15)} {F(ty + py * wd * 0.5 - dy * L * 0.15)} {F(tx)} {F(ty)}");
                lv.Append($"C{F(tx - px * wd * 0.5 - dx * L * 0.15)} {F(ty - py * wd * 0.5 - dy * L * 0.15)} {F(ex - px * wd + dx * L * 0.25)} {F(ey - py * wd + dy * L * 0.25)} {F(ex)} {F(ey)}Z");
            }
            p.Line(stems.ToString(), dark, 6);
            p.Path(lv.ToString(), leaf, Pen.INK, 4);
        }
        static void Spark(Pen p, double cx, double cy, double r, string fill) =>
            p.Fill($"M{F(cx)} {F(cy - r)}Q{F(cx + r * 0.15)} {F(cy - r * 0.15)} {F(cx + r)} {F(cy)}Q{F(cx + r * 0.15)} {F(cy + r * 0.15)} {F(cx)} {F(cy + r)}Q{F(cx - r * 0.15)} {F(cy + r * 0.15)} {F(cx - r)} {F(cy)}Q{F(cx - r * 0.15)} {F(cy - r * 0.15)} {F(cx)} {F(cy - r)}Z", fill);

        /// <summary>A run of base cabinets from x to x + w standing on the floor, the counter top at `top`.</summary>
        static void Counter(Pen p, double x, double w, double top, string body, string worktop, string knob, int doors, bool drawers = true)
        {
            Shadow(p, x, w);
            p.Rect(x, top + 14, w, FLOOR - top - 14, body);
            double dw = w / doors;
            var fronts = new StringBuilder();
            var knobs = new StringBuilder();
            for (int i = 0; i < doors; i++)
            {
                double dx = x + i * dw + 10;
                if (drawers) { fronts.Append(RR(dx, top + 24, dw - 20, 30, 6)); knobs.Append(R(dx + dw / 2 - 26, top + 36, 32, 6)); }
                double fy = drawers ? top + 62 : top + 24;
                fronts.Append(RR(dx, fy, dw - 20, FLOOR - 12 - fy, 8));
                knobs.Append(C(i % 2 == 0 ? dx + dw - 40 : dx + 20, fy + 26, 7));
            }
            p.Path(fronts.ToString(), "rgba(255,255,255,0.14)", Pen.INK, 4);
            p.Path(knobs.ToString(), knob, Pen.INK, 3);
            p.Rect(x - 12, top, w + 24, 20, worktop, 6);
        }

        // ===== 2: the cottage: butter walls with flower dots, a plate rack, a gingham window, planks and a rag rug ======
        static void Cottage(Pen p)
        {
            Walls2(p, "#fbe7b5", "#d6edf3");
            p.Fill(Dots(0, 0, W, 230, 64, 6), "#fff6dc");
            p.Fill(Dots(32, 18, W, 230, 64, 3), "#f3c98a");
            p.Line(Grid(0, 236, W, 442, 52, 52), "#f5fbfd", 5);
            BandEdge(p, "#c98b52");
            Skirting(p, "#c98b52");
            // the floor: warm planks, a rag rug
            p.Fill(R(0, FLOOR, W, p.FloorTo - FLOOR), "#dea76f");
            p.Line(Bricks(0, FLOOR, W, p.FloorTo, 236, 40, 0.37), "#bd8148", 4);
            FloorShade(p);
            // the plate rack and its shelf
            p.Rect(140, 40, 420, 140, "#e7b07a", 12);
            p.Line("M150 110H550", Pen.INK, 4);
            Plate(p, 210, 78, 30, "#ffffff", "#9fd3ea"); Plate(p, 280, 78, 30, "#ffffff", "#f6a5a5"); Plate(p, 350, 78, 30, "#ffffff", "#ffe08a");
            Jar(p, 420, 104, 44, 52, "#e9f6fb", "#e85d5d", "#f6a33a"); Jar(p, 482, 104, 44, 52, "#e9f6fb", "#7bc47f", "#f6e36b");
            Jar(p, 196, 172, 50, 54, "#e9f6fb", "#4aa3d8", "#c98b52"); Jar(p, 268, 172, 40, 44, "#e9f6fb", "#f6a33a", "#ffffff");
            p.Circle(360, 150, 22, "#f6a5a5"); p.Circle(420, 150, 22, "#ffd66b"); p.Circle(480, 150, 22, "#a8d88a");
            p.Line("M150 180H550", Pen.INK, 4);
            // the window: blue gingham cafe curtains
            Window(p, 700, 26, 300, 200, "#ffffff", 2, 1);
            p.Rect(690, 150, 320, 78, "#bfe0f5", 10);
            p.Fill(Checker(692, 152, 1008, 226, 20, 0), "#7fb8e3");
            p.Rect(690, 150, 320, 78, null, 10);
            p.Line("M686 146H1014", Pen.INK, 8);
            // the embroidery hoop with its heart, the clock, the lamp
            p.Rect(1110, 50, 20, 14, "#c98b52", 4, Pen.INK, 3);
            p.Circle(1120, 112, 50, "#fff8ea", "#d99a5e", 12);
            p.Circle(1120, 112, 50, null);
            p.Path("M1120 140c-34-20-44-44-26-58c12-9 22-4 26 5c4-9 14-14 26-5c18 14 8 38-26 58Z", "#e85d5d", Pen.INK, 3);
            p.Line("M1090 92l8 8M1150 92l-8 8M1120 152v8", "#f6a5a5", 4);
            p.Circle(1260, 110, 46, "#ffffff"); p.Circle(1260, 110, 46, null, "#e48b3c", 10); p.Circle(1260, 110, 46, null);
            p.Line("M1260 110V82M1260 110l20 10", Pen.INK, 5);
            Pendant(p, 1380, 64, "#f6a5a5", "dome", 0.9);
            p.Fill(C(1352, 98, 5) + C(1380, 84, 5) + C(1408, 98, 5) + C(1366, 76, 4) + C(1394, 76, 4), "#ffffff");
            // the dresser (a hutch) at the right, standing on the floor: all of it inside the picture (2026-12-19, the user:
            // it ran past the picture's right edge, 1500-1720, and looked cut in half on the map by levels 14-16)
            Shadow(p, 1440, 220);
            p.Rect(1450, 150, 200, 160, "#e7b07a", 10);
            p.Line("M1456 210H1644M1456 262H1644", Pen.INK, 4);
            Plate(p, 1500, 186, 20, "#ffffff", "#f6a5a5"); Plate(p, 1550, 186, 20, "#ffffff", "#9fd3ea"); Plate(p, 1600, 186, 20, "#ffffff", "#ffe08a");
            Jar(p, 1486, 256, 34, 36, "#e9f6fb", "#7bc47f", "#f6a33a"); Jar(p, 1540, 256, 34, 36, "#e9f6fb", "#e85d5d", "#ffffff");
            Counter(p, 1440, 220, 300, "#d99a5e", "#c47a3f", "#ffd66b", 1);
            p.Ellipse(820, 620, 300, 62, "#f6a5a5");
            p.Ellipse(820, 620, 230, 46, "#fff1d6", "#e85d5d", 8);
            p.Ellipse(820, 620, 150, 30, "#9fd3ea", "#7fb8e3", 6);
            p.Ellipse(820, 620, 300, 62, null);
        }

        // ===== 3: the farmhouse: sage beadboard, a beam with copper pans, a four-pane window with flowers, terracotta =====
        static void Farmhouse(Pen p)
        {
            Walls2(p, "#d3e2c6", "#fbf7ef");
            var bead = new StringBuilder();
            for (double x = 22; x < W; x += 44) bead.Append($"M{F(x)} 40V236");
            p.Line(bead.ToString(), "#c4d6b5", 4);
            p.Line(Bricks(0, 236, W, 442, 72, 34), "#e2dac9", 4);
            BandEdge(p);
            Skirting(p, "#f3ede0");
            // terracotta tiles
            p.Fill(R(0, FLOOR, W, p.FloorTo - FLOOR), "#d98a5f");
            p.Fill(Checker(0, FLOOR, W, p.FloorTo, 78, 1), "#e19a6f");
            p.Line(Grid(0, FLOOR, W, p.FloorTo, 78, 78), "#b8673f", 5);
            FloorShade(p);
            // the beam and the copper pans
            p.Rect(-10, -10, W + 20, 50, "#a8723f");
            p.Line("M0 16H1704", "#8d5c30", 4);
            p.Rect(110, 70, 330, 14, "#7a4a22", 6);
            p.Line("M130 40V70M420 40V70", Pen.INK, 5);
            foreach (var (cx, r) in new[] { (170.0, 34.0), (262.0, 42.0), (366.0, 30.0) })
            {
                p.Line($"M{F(cx)} 84V{F(110)}", Pen.INK, 4);
                p.Rect(cx - 6, 108, 12, 26, "#b8652c", 4, Pen.INK, 3);
                p.Circle(cx, 134 + r, r, "#d9824a"); p.Circle(cx, 134 + r, r * 0.66, "#e9a06a", Pen.INK, 3);
            }
            // the window with its sill of flowers
            Window(p, 560, 56, 320, 170, "#ffffff", 2, 2);
            p.Rect(540, 216, 360, 20, "#ffffff", 6);
            foreach (var (cx, c) in new[] { (610.0, "#f25c7a"), (720.0, "#ffd23a"), (830.0, "#f58ab8") })
            {
                Pot(p, cx, 216, 50, 38, "#d9824a");
                p.Line($"M{F(cx)} 178V150M{F(cx)} 168l-16-14M{F(cx)} 168l16-14", "#5f9e46", 5);
                p.Fill(C(cx, 144, 13) + C(cx - 18, 152, 10) + C(cx + 18, 152, 10), c);
                p.Path(C(cx, 144, 13) + C(cx - 18, 152, 10) + C(cx + 18, 152, 10), null, Pen.INK, 3);
            }
            // the open shelves: a pitcher, bowls, jars
            Shelf(p, 1060, 120, 420, "#a8723f");
            Shelf(p, 1060, 206, 420, "#a8723f");
            p.Path("M1090 120v-56c0-14 50-14 50 0v56Z", "#ffffff"); p.Path("M1140 74c22 0 22 34 0 34", null, Pen.INK, 6);
            p.Path("M1170 120c0-30 70-30 70 0Z", "#9fd3ea"); p.Path("M1250 120c0-26 60-26 60 0Z", "#f6c36b");
            Jar(p, 1340, 120, 46, 50, "#eef8f0", "#a8723f", "#f6e36b"); Jar(p, 1404, 120, 46, 64, "#eef8f0", "#a8723f", "#e85d5d");
            Jar(p, 1094, 206, 52, 56, "#eef8f0", "#5f9e46", "#c98b52"); Jar(p, 1162, 206, 40, 40, "#eef8f0", "#5f9e46", "#ffffff");
            p.Circle(1250, 186, 20, "#e85d5d"); p.Circle(1294, 186, 20, "#7bc47f"); p.Circle(1338, 186, 20, "#ffd23a");
            p.Path("M1380 206c4-40 76-40 80 0Z", "#f1e3c6"); p.Line("M1394 186h52", "#d8c49c", 4);
            // the farmhouse sink cabinet and butcher block (left), a fern (right)
            Counter(p, 40, 430, 300, "#f6f1e4", "#c98b52", "#a8723f", 2, false);
            p.Rect(150, 300, 210, 70, "#ffffff", 8);
            p.Line("M150 330H360", "#e6e0d2", 4);
            p.Path("M250 300v-40c0-24 40-24 40 0", null, "#b8c3c9", 10); p.Path("M250 300v-40c0-24 40-24 40 0", null, Pen.INK, 3);
            p.Path("M70 300c0-30 30-46 56-38c20 6 20 38 0 38Z", "#e9b46a");
            Shadow(p, 1530, 140);
            Pot(p, 1600, 472, 110, 90, "#ffffff");
            Leaves(p, 1600, 384, 110, 150, "#7cc36a", "#4f8f3e", 9);

        }

        // ===== 4: the diner: mint and cherry red, a checker splashback, cone lamps, a counter with stools =================
        static void Diner(Pen p)
        {
            Walls2(p, "#c4ebdf", "#fff5ef");
            p.Fill(Checker(0, 236, W, 442, 46, 0), "#f06a6a");
            p.Rect(-10, 196, W + 20, 20, "#f06a6a");
            p.Line("M0 206H1704", "#ffffff", 4);
            BandEdge(p, "#d6dde2");
            Skirting(p, "#d6dde2", "#ffffff");
            // the diner's floor
            p.Fill(R(0, FLOOR, W, p.FloorTo - FLOOR), "#fbf6ea");
            p.Fill(Checker(0, FLOOR, W, p.FloorTo, 78, 0), "#5d6386");
            FloorShade(p);
            // the clock, the lamps, the pink cabinets
            p.Circle(250, 110, 60, "#ff9fb8"); p.Circle(250, 110, 44, "#ffffff", Pen.INK, 4);
            p.Line("M250 74v10M250 136v10M214 110h10M276 110h10", Pen.INK, 5);
            p.Line("M250 110V80M250 110l22 12", Pen.INK, 6); p.Circle(250, 110, 6, Pen.INK, null);
            Pendant(p, 560, 60, "#3fb8a8", "cone");
            Pendant(p, 800, 40, "#f06a6a", "cone");
            Pendant(p, 1040, 60, "#3fb8a8", "cone");
            p.Rect(1200, 30, 420, 150, "#ffb3c6", 22);
            p.Line("M1340 36V174M1480 36V174", Pen.INK, 4);
            p.Line("M1310 100v30M1370 100v30M1450 100v30M1510 100v30", "#cfd8dc", 8);
            p.Line("M1310 100v30M1370 100v30M1450 100v30M1510 100v30", Pen.INK, 2);
            // the counter: pink with chrome, a radio and a milkshake on it, two stools
            Shadow(p, 0, 520);
            p.Rect(-20, 312, 540, 160, "#ff9fb8");
            var ribs = new StringBuilder();
            for (double x = 20; x < 520; x += 40) ribs.Append($"M{F(x)} 340V460");
            p.Line(ribs.ToString(), "#ff86a6", 8);
            p.Rect(-20, 298, 560, 22, "#d6dde2", 8);
            p.Line("M0 306H530", "#ffffff", 4);
            p.Rect(70, 232, 150, 66, "#3fb8a8", 20); p.Circle(110, 266, 20, "#ffffff", Pen.INK, 4); p.Rect(146, 254, 54, 24, "#fff5ef", 6, Pen.INK, 3);
            p.Path("M350 298l-12-74h64l-12 74Z", "#ffffff"); p.Path("M340 238c0-30 60-30 60 0Z", "#ffc2d4"); p.Circle(370, 204, 10, "#f06a6a");
            p.Line("M384 224l24-40", "#f06a6a", 6);
            foreach (var sx in new[] { 640.0, 1080.0 })
            {
                Shadow(p, sx - 50, 100);
                p.Line($"M{F(sx)} 360V468M{F(sx - 34)} 468h68", "#b0bcc4", 10);
                p.Line($"M{F(sx)} 360V468M{F(sx - 34)} 468h68", Pen.INK, 3);
                p.Rect(sx - 56, 330, 112, 34, "#f06a6a", 17);
                p.Line($"M{F(sx - 40)} 340h80", "#ff9b9b", 5);
            }
            // a jukebox at the right
            Shadow(p, 1500, 190);
            p.Path(Arch(1506, 220, 180, 252), "#ff9fb8");
            p.Path(Arch(1530, 244, 132, 100), "#ffe08a", Pen.INK, 4);
            p.Line("M1596 250V344M1552 300H1640", "#f6a33a", 4);
            p.Rect(1530, 360, 132, 40, "#3fb8a8", 10, Pen.INK, 4);
            p.Fill(Dots(1534, 362, 1660, 400, 22, 5), "#ffffff");

        }

        // ===== 5: modern: soft grey, flat white cabinets with black bars, a steel hood, globes, oak and a monstera ========
        static void Modern(Pen p)
        {
            Walls2(p, "#eef0f2", "#ffffff");
            p.Line(Bricks(0, 236, W, 442, 128, 42, 0), "#dde2e6", 4);
            BandEdge(p, "#ffffff");
            Skirting(p, "#ffffff");
            // light oak
            p.Fill(R(0, FLOOR, W, p.FloorTo - FLOOR), "#ecd3a9");
            p.Line(Bricks(0, FLOOR, W, p.FloorTo, 420, 46, 0.31), "#d2b17f", 4);
            FloorShade(p);
            // upper cabinets, flat white with long black bars
            p.Rect(100, 28, 600, 170, "#ffffff", 10);
            p.Line("M300 34V192M500 34V192", "#dfe3e6", 4);
            p.Line("M280 150V186M320 150V186M480 150V186M520 150V186", "#2b2b2b", 6);
            // the steel hood
            p.Path(Poly(900, -10, 1000, -10, 1000, 140, 1080, 200, 820, 200, 900, 140), p.Grad("#e3e8ec", "#b9c2c9", true));
            p.Line("M900 140H1000", "#9aa5ad", 4);
            // floating shelves with a vase and plants
            p.Rect(1200, 110, 380, 14, "#d8b788", 4);
            p.Rect(1200, 196, 380, 14, "#d8b788", 4);
            p.Path("M1240 110c-10-30 0-58 18-66c18 8 28 36 18 66Z", "#ffffff");
            p.Line("M1258 46l-8-30M1258 46l16-26", "#4f8f3e", 4);
            Pot(p, 1340, 110, 46, 40, "#2b2b2b"); Leaves(p, 1340, 70, 34, 46, "#7cc36a", "#4f8f3e", 5);
            p.Rect(1420, 60, 60, 50, "#f2c7a8", 8); p.Rect(1490, 74, 50, 36, "#c9dfe8", 8);
            p.Rect(1240, 146, 140, 50, "#f6f6f6", 6); p.Line("M1260 146V196M1290 146V196M1320 146V196M1350 146V196", "#d8b788", 6);
            Jar(p, 1420, 196, 50, 54, "#f2f5f7", "#2b2b2b", "#f6e36b"); Jar(p, 1490, 196, 50, 40, "#f2f5f7", "#2b2b2b", "#c98b52");
            Pendant(p, 770, 60, "#2b2b2b", "globe");
            Pendant(p, 1130, 40, "#2b2b2b", "globe");
            // the counter at the right: oak drawers, a white quartz top, a coffee machine
            Counter(p, 1160, 560, 300, "#e2c494", "#ffffff", "#2b2b2b", 3);
            p.Rect(1220, 222, 90, 78, "#2b2b2b", 10); p.Rect(1240, 262, 50, 38, "#d6dde2", 4, Pen.INK, 3); p.Circle(1265, 244, 8, "#ff6b5c", null);
            p.Path("M1360 300l6-40h44l6 40Z", "#ffffff"); p.Line("M1382 260l-4-22", "#4f8f3e", 4);
            // the monstera
            Shadow(p, 140, 160);
            Pot(p, 220, 472, 130, 120, "#ffffff");
            const string LEAF = "M0 0C-56-8-80-70-46-110C-24-132-6-118 0-104C6-118 24-132 46-110C80-70 56-8 0 0Z";
            const string SLITS = "M-44-52l-30-6M-40-80l-26-22M44-52l30-6M40-80l26-22M0-14V-96";
            foreach (var (deg, len) in new[] { (-62.0, 120.0), (-30.0, 150.0), (0.0, 170.0), (30.0, 150.0), (62.0, 120.0) })
            {
                double a = deg * Math.PI / 180, bx = 220 + Math.Sin(a) * len * 0.8, by = 352 - Math.Cos(a) * len * 0.8;
                p.Line($"M220 352Q{F(220 + Math.Sin(a) * len * 0.2)} {F(352 - Math.Cos(a) * len * 0.5)} {F(bx)} {F(by)}", "#4f8f3e", 7);
                p.Group($"translate({F(bx)} {F(by)}) rotate({F(deg)}) scale(0.9)", g => { g.Path(LEAF, "#5fb85a", Pen.INK, 4.5); g.Line(SLITS, "#eef0f2", 5); });
            }

        }

        // ===== 6: sunny pastel: blush walls, an arched window, a macrame planter, rattan lamp, mint cabinets, herringbone ==
        static void Sunny(Pen p)
        {
            Walls2(p, "#fadfd9", "#e6f5ef");
            p.Fill(Diamonds(0, 236, W, 442, 52, 52), "#cdebdf");
            BandEdge(p, "#ffffff");
            Skirting(p, "#ffffff");
            // herringbone
            p.Fill(R(0, FLOOR, W, p.FloorTo - FLOOR), "#e6c597");
            p.Line(Herring(0, FLOOR, W, p.FloorTo, 60, 34), "#c99d68", 4);
            FloorShade(p);
            // the arched window with a sun
            Window(p, 640, 24, 300, 212, "#ffffff", 2, 1, true, "#ffd9a8", "#fff3e0");
            p.Circle(830, 150, 34, "#ffe07a", null);
            // the macrame planter
            p.Line("M470 -10V40M470 40l-40 90M470 40l40 90M470 40v90", "#e8d2b2", 6);
            p.Path("M424 130h92l-10 50h-72Z", "#ffffff");
            p.Path("M434 132c-30 30-30 70-26 100M450 132c-6 40 0 70 10 92M500 132c20 30 26 60 18 90", null, "#5fb85a", 8);
            p.Fill(C(410, 200, 12) + C(408, 228, 11) + C(462, 214, 12) + C(518, 206, 12) + C(452, 166, 14) + C(486, 164, 14), "#7cc36a");
            p.Path(C(410, 200, 12) + C(408, 228, 11) + C(462, 214, 12) + C(518, 206, 12) + C(452, 166, 14) + C(486, 164, 14), null, Pen.INK, 3);
            // open shelves with pastel bowls and the rattan lamp
            Shelf(p, 1080, 110, 360, "#e8c597");
            Shelf(p, 1080, 196, 360, "#e8c597");
            p.Path("M1110 110c0-30 60-30 60 0Z", "#ffc2d4"); p.Path("M1180 110c0-36 70-36 70 0Z", "#bfe6f5"); p.Path("M1262 110c0-26 54-26 54 0Z", "#ffe08a");
            p.Path("M1340 110v-56h40v56Z", "#ffffff"); p.Line("M1350 54l-6-22M1370 54l6-22", "#5fb85a", 5);
            Jar(p, 1110, 196, 52, 52, "#ffffff", "#e8c597", "#ffc2d4"); Jar(p, 1176, 196, 52, 52, "#ffffff", "#e8c597", "#bfe6f5");
            p.Path("M1252 196c0-34 90-34 90 0Z", "#cdebdf"); p.Circle(1278, 166, 12, "#f25c7a"); p.Circle(1310, 164, 12, "#ffd23a");
            Pendant(p, 1560, 50, "#e3b77a", "dome", 1.1);
            p.Line("M1508 80h104M1500 92h120", "#c9965a", 4);
            // mint cabinets with gold knobs, a kettle and tulips
            Counter(p, 0, 560, 300, "#a8e0cc", "#e8c597", "#e8b43a", 3);
            p.Path("M90 300c-4-44 70-44 66 0Z", "#ffe08a"); p.Path("M150 272l30-16", null, Pen.INK, 6); p.Circle(122, 252, 7, Pen.INK, null);
            p.Path("M300 300l-6-50h44l-6 50Z", "#ffffff");
            p.Line("M316 250l-12-40M316 250v-46M316 250l12-40", "#5fb85a", 5);
            p.Fill(E(302, 206, 10, 14) + E(316, 200, 10, 14) + E(330, 206, 10, 14), "#f58ab8");
            p.Path(E(302, 206, 10, 14) + E(316, 200, 10, 14) + E(330, 206, 10, 14), null, Pen.INK, 3);
            // a tall plant at the right
            Shadow(p, 1560, 130);
            Pot(p, 1625, 472, 100, 92, "#f6c4b8");
            Leaves(p, 1625, 382, 90, 160, "#86cf72", "#4f8f3e", 9);

        }

        // ===== 7: the patisserie: candy stripes, a harlequin splashback, cake stands, brass bells, a pastry counter ======
        static void Patisserie(Pen p)
        {
            Walls2(p, "#fff3e8", "#fff6f2");
            var stripes = new StringBuilder();
            for (double x = 0; x < W; x += 84) stripes.Append(R(x, 0, 42, 236));
            p.Fill(stripes.ToString(), "#fbdfe4");
            p.Fill(Diamonds(0, 236, W, 442, 64, 64), "#f6bfcb");
            p.Rect(-10, -10, W + 20, 34, "#fbd1da");
            p.Fill(Dots(0, 18, W, 40, 40, 6), "#ffffff");
            BandEdge(p, "#e8b94a");
            Skirting(p, "#ffffff", "#e8b94a");
            // pink and cream diamonds
            p.Fill(R(0, FLOOR, W, p.FloorTo - FLOOR), "#fff1ea");
            p.Fill(Diamonds(0, FLOOR, W, p.FloorTo, 140, 70), "#f6c7d0");
            FloorShade(p);
            // shelves of cake stands, macarons and sprinkles
            Shelf(p, 120, 120, 460, "#ffffff");
            Shelf(p, 120, 210, 460, "#ffffff");
            void Stand(double cx, double y, string cake, string icing)
            {
                p.Path($"M{F(cx - 8)} {F(y)}h16l-4-18h-8Z", "#e8b94a", Pen.INK, 3);
                p.Rect(cx - 50, y - 26, 100, 10, "#ffffff", 5, Pen.INK, 3);
                p.Rect(cx - 38, y - 70, 76, 46, cake, 10);
                p.Path($"M{F(cx - 38)} {F(y - 58)}c10 12 18 12 26 0c8 12 18 12 26 0c8 12 16 12 24 0v-4c0-8-6-12-12-12h-52c-6 0-12 4-12 12Z", icing, Pen.INK, 3);
                p.Circle(cx, y - 80, 9, "#f05a74");
            }
            Stand(190, 120, "#f7c98b", "#ffffff"); Stand(330, 120, "#ffc2d4", "#fff0f5");
            var mac = new[] { "#ffb3c6", "#bfe6f5", "#d8f0b0", "#ffe08a", "#e2c7f5" };
            for (int i = 0; i < 4; i++) { double w = 70 - i * 14, y = 104 - i * 18; p.Rect(470 - w / 2, y, w, 16, mac[i], 8, Pen.INK, 3); }
            Jar(p, 150, 210, 56, 60, "#ffffff", "#f6bfcb", "#ffe08a"); Jar(p, 230, 210, 56, 60, "#ffffff", "#bfe6f5", "#ffc2d4");
            p.Fill(Dots(156, 160, 200, 206, 12, 2.5) + Dots(236, 160, 280, 206, 12, 2.5), "#f05a74");
            p.Path("M330 210c0-40 110-40 110 0Z", "#fff0f5"); p.Fill(C(360, 188, 7) + C(386, 182, 7) + C(412, 188, 7), "#f05a74");
            p.Rect(470, 160, 80, 50, "#ffe8c8", 10); p.Line("M480 174h60M480 190h60", "#e8b94a", 4);
            // the oval mirror and the brass bells
            p.Ellipse(860, 120, 96, 84, "#e8b94a"); p.Ellipse(860, 120, 78, 66, p.Grad("#e9f6ff", "#bfe0f5"), Pen.INK, 4);
            p.Line("M816 92l34-26M830 132l52-40", "rgba(255,255,255,0.85)", 7);
            Spark(p, 860, 34, 16, "#e8b94a");
            Pendant(p, 690, 40, "#e8b94a", "bell");
            Pendant(p, 1030, 40, "#e8b94a", "bell");
            // the pastry counter: pink panels, a glass case of pastries, a brass rail
            Shadow(p, 1180, 524);
            p.Rect(1180, 300, 524, 172, "#f6a7bb");
            var panels = new StringBuilder();
            for (double x = 1196; x < 1690; x += 124) panels.Append(RR(x, 320, 104, 128, 10));
            p.Path(panels.ToString(), "#f9c0cf", Pen.INK, 4);
            p.Line("M1180 456H1704", "#e8b94a", 8);
            p.Rect(1200, 196, 504, 104, "rgba(226,246,255,0.65)", 12);
            p.Line("M1210 250H1704", Pen.INK, 4);
            p.Fill(C(1250, 232, 16) + C(1300, 232, 16) + C(1350, 232, 16), "#f7c98b");
            p.Fill(E(1440, 236, 30, 12) + E(1520, 236, 30, 12), "#ffc2d4");
            p.Fill(C(1250, 284, 16) + C(1300, 284, 16), "#c98b52"); p.Fill(E(1430, 288, 34, 10) + E(1520, 288, 34, 10), "#ffe08a");
            p.Line("M1224 214l40-12", "rgba(255,255,255,0.9)", 6);
            p.Rect(1190, 188, 524, 14, "#e8b94a", 6);
            // the round table and the tiered cake
            Shadow(p, 120, 200);
            p.Line("M220 340V466M170 468h100", "#e8b94a", 12); p.Line("M220 340V466M170 468h100", Pen.INK, 3);
            p.Ellipse(220, 330, 110, 18, "#ffffff");
            p.Rect(160, 270, 120, 52, "#fff0f5", 12); p.Rect(180, 226, 80, 46, "#ffc2d4", 12); p.Rect(196, 192, 48, 36, "#fff0f5", 10);
            p.Circle(220, 180, 10, "#f05a74");
            p.Fill(Dots(166, 280, 276, 300, 18, 4), "#f6bfcb");

        }

        // ===== 8: the chef's: navy cabinets with brass, a steel range and hood, copper pans, walnut herringbone ============
        static void Chef(Pen p)
        {
            Walls2(p, "#f6f1e7", "#eef3f6");
            p.Line(Bricks(0, 236, W, 442, 64, 30), "#d5dde3", 3);
            BandEdge(p, "#f2efe9");
            Skirting(p, "#f2efe9");
            // walnut herringbone
            p.Fill(R(0, FLOOR, W, p.FloorTo - FLOOR), "#b47a4e");
            p.Line(Herring(0, FLOOR, W, p.FloorTo, 70, 38), "#8d5a35", 4);
            FloorShade(p);
            const string NAVY = "#30507a", BRASS = "#e2ad45";
            // glass-front navy cabinets, plates inside
            p.Rect(60, 24, 640, 180, NAVY, 10);
            var panes = new StringBuilder();
            for (int i = 0; i < 4; i++) panes.Append(RR(78 + i * 156, 40, 136, 148, 6));
            p.Path(panes.ToString(), "#dbe9f5", Pen.INK, 4);
            for (int i = 0; i < 4; i++)
            {
                double cx = 146 + i * 156;
                p.Line($"M{F(cx - 60)} 114H{F(cx + 60)}", "#9fb4c8", 4);
                Plate(p, cx - 30, 88, 22, "#ffffff", i % 2 == 0 ? "#9fd3ea" : "#f6c36b"); Plate(p, cx + 24, 88, 22, "#ffffff", "#e9eef2");
                p.Rect(cx - 50, 140, 40, 46, "#ffffff", 8, Pen.INK, 3); p.Rect(cx + 6, 150, 44, 36, "#c9dfe8", 8, Pen.INK, 3);
            }
            p.Line("M222 120v28M234 120v28M378 120v28M390 120v28M534 120v28M546 120v28", BRASS, 6);
            // the hood: steel with a brass band
            p.Path(Poly(960, -10, 1180, -10, 1180, 120, 1290, 212, 850, 212, 960, 120), p.Grad("#eef1f4", "#bac3ca", true));
            p.Rect(846, 196, 448, 22, BRASS, 4);
            p.Line("M960 120H1180", "#a4afb7", 4);
            // the copper rail
            p.Line("M1300 270H1540", Pen.INK, 9); p.Line("M1300 270H1540", BRASS, 5);
            foreach (var (cx, r) in new[] { (1340.0, 30.0), (1420.0, 38.0), (1500.0, 28.0) })
            {
                p.Line($"M{F(cx)} 270v18", Pen.INK, 4);
                p.Rect(cx - 6, 284, 12, 24, "#b8652c", 4, Pen.INK, 3);
                p.Circle(cx, 306 + r, r, "#d9824a"); p.Circle(cx, 306 + r, r * 0.64, "#eba673", Pen.INK, 3);
            }
            // the brass lanterns
            foreach (var lx in new[] { 760.0, 1400.0 })
            {
                p.Line($"M{F(lx)} -10V40", Pen.INK, 4);
                p.Fill(C(lx, 90, 110), p.Glow("#fff3b0", 0.5));
                p.Path(Poly(lx - 30, 50, lx + 30, 50, lx + 24, 130, lx - 24, 130), "#fff2b8");
                p.Line($"M{F(lx)} 50V130M{F(lx - 30)} 50L{F(lx - 24)} 130M{F(lx + 30)} 50L{F(lx + 24)} 130", BRASS, 5);
                p.Path(Poly(lx - 38, 50, lx, 26, lx + 38, 50), BRASS);
                p.Rect(lx - 30, 128, 60, 10, BRASS, 4);
            }
            // navy base cabinets with a marble top (left), the range (middle)
            Counter(p, 0, 700, 300, NAVY, "#f7f5f2", BRASS, 4);
            p.Line("M30 304c60 6 120-2 180 4M330 306c50-4 120 4 190-2", "#d5d0ca", 3);
            p.Path("M120 300c0-40 40-56 70-56s70 16 70 56Z", "#ffffff"); p.Fill(C(150, 270, 10) + C(190, 262, 10) + C(226, 272, 10), "#e85d5d");
            Shadow(p, 880, 400);
            p.Rect(880, 290, 400, 182, p.Grad("#eef1f4", "#c2cbd2", true), 10);
            p.Rect(870, 280, 420, 24, "#2b2b2b", 6);
            var knobs = new StringBuilder();
            for (int i = 0; i < 6; i++) knobs.Append(C(926 + i * 62, 324, 11));
            p.Path(knobs.ToString(), "#2b2b2b", Pen.INK, 3);
            p.Rect(910, 350, 340, 104, "#3a3f46", 10);
            p.Rect(936, 370, 288, 64, "rgba(255,190,110,0.55)", 6, Pen.INK, 3);
            p.Line("M930 346H1230", BRASS, 8); p.Line("M930 346H1230", Pen.INK, 2);
            p.Path("M960 280c-6-40 76-40 70 0Z", "#d9824a"); p.Rect(1116, 240, 84, 40, "#c2cbd2", 6); p.Rect(1106, 232, 104, 14, "#aeb8bf", 6); p.Circle(1158, 224, 8, "#2b2b2b");
            // an olive tree at the right
            Shadow(p, 1560, 140);
            Pot(p, 1630, 472, 110, 96, "#f2efe9");
            p.Line("M1630 380C1620 330 1640 300 1630 250", "#7a4a22", 10);
            p.Fill(E(1600, 240, 50, 34) + E(1660, 228, 50, 36) + E(1630, 196, 56, 40), "#9cbf7a");
            p.Path(E(1600, 240, 50, 34) + E(1660, 228, 50, 36) + E(1630, 196, 56, 40), null, Pen.INK, 4);
            p.Fill(Dots(1590, 180, 1690, 260, 26, 4), "#4f6b3a");

        }

        // ===== 9: the grand: ivory panels, emerald and gold, a marble splashback, a gold chandelier, black-and-white marble
        static void Grand(Pen p)
        {
            Walls2(p, "#f6f0e2", "#f8f6f2");
            const string EM = "#1f7a5c", GOLD = "#e3b44c";
            p.Path(RR(240, 40, 260, 160, 6) + RR(1200, 40, 260, 160, 6), null, "#e3d6b8", 5);
            p.Line("M0 250c120 20 180 90 320 110s200 40 300 70M700 236c60 70 200 90 300 150M1100 260c90 30 160 120 330 140M1400 236c50 40 160 60 304 70", "#d9d3cb", 3);
            p.Line("M120 300c40 20 100 26 140 60M1500 330c30 10 80 30 110 60", "#e6e1da", 3);
            BandEdge(p, GOLD);
            Skirting(p, "#fff7e6", GOLD);
            // black and white marble, a gold edge
            p.Fill(R(0, FLOOR, W, p.FloorTo - FLOOR), "#f5f2ec");
            p.Fill(Diamonds(0, FLOOR + 10, W, p.FloorTo, 156, 78), "#33403d");
            p.Line("M120 560c80 10 140 50 220 40M900 620c60-10 120 20 200 10M1400 540c40 20 100 10 160 30", "#d9d4cc", 3);
            p.Rect(-10, FLOOR, W + 20, 10, GOLD, 0, null);
            FloorShade(p);
            p.Rect(-10, -10, W + 20, 30, "#fff7e6");
            p.Line("M0 20H1704", GOLD, 6);
            // emerald glass cabinets with gold, both sides
            foreach (var x0 in new[] { 30.0, 1474.0 })
            {
                p.Rect(x0, 30, 200, 190, EM, 10);
                p.Path(RR(x0 + 18, 46, 74, 156, 6) + RR(x0 + 108, 46, 74, 156, 6), "#d9efe6", Pen.INK, 4);
                p.Line($"M{F(x0 + 18)} 124h74M{F(x0 + 108)} 124h74", GOLD, 5);
                p.Fill(C(x0 + 55, 104, 14) + C(x0 + 145, 104, 14), "#ffffff");
                p.Fill(R(x0 + 36, 150, 36, 46) + R(x0 + 126, 160, 40, 36), "#f6e8c8");
                p.Line($"M{F(x0 + 96)} 110v30M{F(x0 + 104)} 110v30", GOLD, 6);
            }
            // two tall arched windows with emerald drapes
            foreach (var wx in new[] { 300.0, 1180.0 })
            {
                Window(p, wx, 30, 220, 200, "#ffffff", 2, 2, true);
                p.Line($"M{F(wx - 30)} 40H{F(wx + 250)}", GOLD, 8);
                p.Path($"M{F(wx - 24)} 40h60c-10 60-6 120 14 190h-74Z", EM);
                p.Path($"M{F(wx + 244)} 40h-60c10 60 6 120-14 190h74Z", EM);
                p.Line($"M{F(wx - 16)} 150h56M{F(wx + 180)} 150h56", GOLD, 8);
            }
            // the gold chandelier (smaller than the palace's)
            double cx = 852;
            p.Line($"M{F(cx)} -10V40", GOLD, 5);
            p.Fill(C(cx, 110, 160), p.Glow("#fff3b0", 0.5));
            p.Path($"M{F(cx - 120)} 100c40 40 200 40 240 0", null, GOLD, 8);
            p.Path($"M{F(cx - 120)} 100c40 40 200 40 240 0", null, Pen.INK, 2);
            p.Path($"M{F(cx - 14)} 40h28l10 90h-48Z", GOLD);
            foreach (var dx in new[] { -120.0, -60, 0, 60, 120 })
            {
                double ty = dx == 0 ? 120 : Math.Abs(dx) > 100 ? 84 : 110;
                p.Rect(cx + dx - 8, ty - 30, 16, 30, "#fffaf0", 4, Pen.INK, 3);
                p.Path($"M{F(cx + dx)} {F(ty - 50)}c8 10 8 16 0 20c-8-4-8-10 0-20Z", "#ffb84a", Pen.INK, 2);
                p.Rect(cx + dx - 14, ty - 4, 28, 10, GOLD, 4, Pen.INK, 3);
            }
            p.Fill(C(cx - 90, 150, 7) + C(cx - 30, 158, 7) + C(cx + 30, 158, 7) + C(cx + 90, 150, 7), "#d8f0ff");
            // the hood and range: emerald with gold
            p.Path(Poly(700, 236, 1004, 236, 1004, 260, 700, 260), GOLD);
            Shadow(p, 690, 330);
            p.Rect(690, 290, 324, 182, "#f4efe4", 10);
            p.Rect(680, 278, 344, 26, "#1b1b1b", 6);
            p.Rect(714, 350, 276, 100, EM, 10);
            p.Rect(736, 366, 232, 66, "rgba(255,200,120,0.5)", 6, Pen.INK, 3);
            p.Line("M724 340H980", GOLD, 8); p.Line("M724 340H980", Pen.INK, 2);
            var kn = new StringBuilder();
            for (int i = 0; i < 5; i++) kn.Append(C(740 + i * 56, 318, 10));
            p.Path(kn.ToString(), GOLD, Pen.INK, 3);
            // marble-topped emerald islands with flowers and a topiary
            Counter(p, 160, 420, 310, EM, "#fbfaf7", GOLD, 2);
            p.Path("M330 310l-14-60h52l-14 60Z", "#ffffff");
            p.Fill(C(322, 236, 16) + C(350, 224, 18) + C(374, 238, 16) + C(344, 250, 14), "#f6a5c0");
            p.Path(C(322, 236, 16) + C(350, 224, 18) + C(374, 238, 16) + C(344, 250, 14), null, Pen.INK, 3);
            p.Fill(C(300, 252, 10) + C(390, 254, 10), "#7cc36a");
            Counter(p, 1124, 420, 310, EM, "#fbfaf7", GOLD, 2);
            p.Path("M1240 310c0-30 60-30 60 0Z", "#ffffff"); p.Fill(C(1256, 292, 10) + C(1282, 288, 10), "#ffb84a");
            p.Line("M1420 310v-36", "#7a4a22", 6); p.Circle(1420, 248, 32, "#5fa65a"); Pot(p, 1420, 310, 40, 30, GOLD);

        }

        // ===== 10: the palace: gold-framed panels, marble columns, velvet drapes, a crystal chandelier, a gilded range =====
        static void Palace(Pen p)
        {
            const string GOLD = "#e8b84a", GOLD2 = "#f7d57a", VELVET = "#b8324a", MARBLE = "#fbf8f3";
            Walls2(p, "#fbf0dc", MARBLE);
            // gold-framed wall panels, the crown moulding and its dentils
            p.Path(RR(140, 64, 96, 150, 8) + RR(1468, 64, 96, 150, 8), null, GOLD, 6);
            p.Path(RR(152, 76, 72, 126, 6) + RR(1480, 76, 72, 126, 6), null, GOLD2, 3);
            p.Rect(-10, -10, W + 20, 40, "#fff7e6");
            p.Line("M0 30H1704", GOLD, 8);
            var dent = new StringBuilder();
            for (double x = 6; x < W; x += 28) dent.Append(R(x, 34, 14, 12));
            p.Fill(dent.ToString(), GOLD2);
            // the marble splashback: veins and a gold inlay frame
            p.Line("M0 260c140 30 220 110 380 120s220 50 300 60M760 250c60 80 220 100 330 170M1150 256c90 40 180 120 360 130M1480 250c40 30 140 40 224 60", "#ddd6ce", 3);
            p.Path(RR(560, 262, 584, 160, 10), null, GOLD, 5);
            p.Path(RR(574, 276, 556, 132, 8), null, GOLD2, 2);
            BandEdge(p, GOLD);
            Skirting(p, "#fff7e6", GOLD);
            // the marble floor: white and rose diamonds, gold dots where they meet, a gold edge
            p.Fill(R(0, FLOOR, W, p.FloorTo - FLOOR), MARBLE);
            p.Fill(Diamonds(0, FLOOR + 12, W, p.FloorTo, 160, 80), "#efd6d2");
            var gd = new StringBuilder();
            for (double y = FLOOR + 12 + 40; y < p.FloorTo; y += 80) for (double x = 80; x < W; x += 160) gd.Append(C(x, y, 6));
            p.Fill(gd.ToString(), GOLD);
            p.Line("M200 560c60 20 140 10 200 40M1000 640c60-20 160 0 220-20M600 700c40 10 80 0 140 20", "#e4dcd2", 3);
            p.Rect(-10, FLOOR, W + 20, 12, GOLD, 0, null);
            FloorShade(p);
            // the arched windows with velvet drapes and tassels
            foreach (var wx in new[] { 300.0, 1204.0 })
            {
                Window(p, wx, 50, 200, 186, "#fffaf0", 2, 2, true, "#9fd8ff", "#eaf7ff");
                p.Path(Arch(wx - 8, 42, 216, 200), null, GOLD, 6);
            }
            foreach (var (dx, side) in new[] { (270.0, 1.0), (530.0, -1.0), (1174.0, 1.0), (1434.0, -1.0) })
            {
                p.Path($"M{F(dx - 30 * side)} 40h{F(60 * side)}c{F(-16 * side)} 70 {F(-10 * side)} 130 {F(16 * side)} 196h{F(-76 * side)}Z", VELVET);
                p.Line($"M{F(dx)} 60c{F(-6 * side)} 50 {F(-2 * side)} 100 {F(10 * side)} 160", "#d9506a", 6);
                p.Circle(dx + 4 * side, 168, 12, GOLD, Pen.INK, 3);
                p.Path($"M{F(dx - 2 * side)} 178l{F(-8 * side)} 30h{F(20 * side)}Z", GOLD, Pen.INK, 3);
            }
            p.Path("M240 44h320c-40 30-120 40-160 20c-40 20-120 10-160-20ZM1144 44h320c-40 30-120 40-160 20c-40 20-120 10-160-20Z", VELVET);
            p.Fill(Dots(250, 44, 560, 56, 30, 4) + Dots(1154, 44, 1464, 56, 30, 4), GOLD);
            // marble columns with gold capitals, at both ends
            foreach (var cxl in new[] { 70.0, 1634.0 })
            {
                p.Rect(cxl - 46, 30, 92, 442, MARBLE);
                p.Line($"M{F(cxl - 22)} 70V430M{F(cxl)} 70V430M{F(cxl + 22)} 70V430", "#e6dfd4", 5);
                p.Rect(cxl - 60, 30, 120, 40, GOLD, 6);
                p.Path($"M{F(cxl - 60)} 70c-10 0-14-18 0-20M{F(cxl + 60)} 70c10 0 14-18 0-20", null, Pen.INK, 4);
                p.Rect(cxl - 60, 430, 120, 42, GOLD, 6);
                p.Line($"M{F(cxl - 50)} 446h100", GOLD2, 5);
            }
            // the crystal chandelier
            double cx = 852;
            p.Line($"M{F(cx)} -10V36", GOLD, 6);
            p.Fill(C(cx, 120, 210), p.Glow("#fff6c8", 0.6));
            p.Path($"M{F(cx - 160)} 110c50 56 270 56 320 0", null, GOLD, 10);
            p.Path($"M{F(cx - 160)} 110c50 56 270 56 320 0", null, Pen.INK, 2.5);
            p.Path($"M{F(cx - 96)} 96c30 34 162 34 192 0", null, GOLD, 8);
            p.Path($"M{F(cx - 18)} 36h36l14 110c-10 20-54 20-64 0Z", GOLD);
            p.Ellipse(cx, 66, 26, 14, GOLD2, Pen.INK, 3);
            foreach (var dx in new[] { -160.0, -96, -40, 40, 96, 160 })
            {
                double ty = Math.Abs(dx) > 120 ? 96 : Math.Abs(dx) > 60 ? 86 : 116;
                p.Rect(cx + dx - 8, ty - 32, 16, 32, "#fffaf0", 4, Pen.INK, 3);
                p.Path($"M{F(cx + dx)} {F(ty - 54)}c9 11 9 18 0 22c-9-4-9-11 0-22Z", "#ffbf4a", Pen.INK, 2);
                p.Rect(cx + dx - 15, ty - 4, 30, 10, GOLD, 4, Pen.INK, 3);
            }
            var drops = new StringBuilder();
            foreach (var dx in new[] { -130.0, -96, -60, -24, 24, 60, 96, 130, -110, 110, 0 })
            {
                double dy = 150 + 20 * Math.Cos(dx / 70) + (dx == 0 ? 20 : 0);
                drops.Append($"M{F(cx + dx)} {F(dy - 14)}l8 14l-8 12l-8-12Z");
            }
            p.Path(drops.ToString(), "#e4f6ff", "#7fb7d6", 3);
            p.Line($"M{F(cx - 130)} 136v-10M{F(cx + 130)} 136v-10M{F(cx)} 156v-12", "#bfe3f5", 3);
            Spark(p, cx - 180, 160, 14, "#ffffff"); Spark(p, cx + 186, 150, 12, "#ffffff"); Spark(p, cx + 40, 196, 10, "#fff1b0");
            // the gilded range and its crowned hood on the splashback
            p.Path($"M{F(cx - 150)} 236h300l-30 30h-240Z", GOLD);
            p.Path($"M{F(cx - 24)} 236l12-22l12 14l12-14l12 22Z", GOLD2, Pen.INK, 3);
            Shadow(p, cx - 190, 380);
            p.Rect(cx - 190, 292, 380, 180, "#fff7e6", 12);
            p.Rect(cx - 200, 280, 400, 26, "#2b2230", 6);
            p.Rect(cx - 160, 352, 320, 100, "#f4e5c4", 10);
            p.Rect(cx - 140, 368, 280, 66, "rgba(255,196,120,0.5)", 6, Pen.INK, 3);
            p.Line($"M{F(cx - 150)} 342H{F(cx + 150)}", GOLD, 9); p.Line($"M{F(cx - 150)} 342H{F(cx + 150)}", Pen.INK, 2);
            var pk = new StringBuilder();
            for (int i = 0; i < 6; i++) pk.Append(C(cx - 150 + i * 60, 320, 10));
            p.Path(pk.ToString(), GOLD, Pen.INK, 3);
            p.Path($"M{F(cx - 190)} 472v-12h380v12", null, GOLD, 8);
            // topiaries in gold urns either side
            foreach (var tx in new[] { 420.0, 1284.0 })
            {
                Shadow(p, tx - 60, 120);
                p.Path($"M{F(tx - 50)} 390h100c0 40-20 66-34 72h-32c-14-6-34-32-34-72Z", GOLD);
                p.Rect(tx - 34, 458, 68, 14, GOLD, 4);
                p.Line($"M{F(tx - 36)} 410h72", GOLD2, 5);
                p.Line($"M{F(tx)} 390V320", "#7a4a22", 8);
                p.Circle(tx, 296, 52, "#5fa65a");
                p.Circle(tx, 232, 36, "#6bb563");
                p.Fill(Dots(tx - 44, 254, tx + 44, 340, 24, 4) + Dots(tx - 28, 204, tx + 28, 262, 20, 3.5), "#8fd07f");
                p.Fill(C(tx - 20, 280, 5) + C(tx + 24, 300, 5) + C(tx + 6, 228, 5), "#f6a5c0");
            }
        }
    }
}
