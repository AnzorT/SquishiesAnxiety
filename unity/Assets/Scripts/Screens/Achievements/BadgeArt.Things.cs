// The badges' props (BadgeArt.Pictures.cs draws each badge with them): small things of the game's world in the candy
// look, in the badge picture's 100 x 100 box.
using System;

namespace SquishSquad.Screens
{
    public static partial class BadgeArt
    {
        const string SKIN = "#ffd9b8", PINK = "#ff9cc2", MINT = "#8ee6bf", SKY = "#8fd0ff", LEMON = "#ffe27a", PEACH = "#ffc08a",
            LILAC = "#c7a8ff", MILK = "#fff4e6", ORANGE = "#ffb066", RED = "#ff7f7f", GREEN = "#9be07a", BLUE = "#7fb2ff", GOLD = "#ffd34d",
            BROWN = "#c98a52", WOOD = "#d9995c", GREY = "#cfd8e4", NAVY = "#4a55b0";

        /// <summary>A thick line with an ink edge (arms, handles, ropes).</summary>
        static void Tube(Pen p, string d, string color, float w)
        {
            p.Path(d, "none", INK, w + 3.4f);
            p.Path(d, "none", color, w);
        }

        /// <summary>A finger whose tip is at (x, y), coming from `rot` degrees (0: from above, 90: from the right).</summary>
        static void Finger(Pen p, double x, double y, double rot, double s = 1, string sleeve = "#5cc4ff")
        {
            p.At(x, y, s, q =>
            {
                q.Rect(-7, -44, 20, 12, 4, sleeve);
                q.Rect(-6.5, -36, 13, 38, 6.5, q.Lin("#ffe6cf", "#ffc79c", 90));
                q.Ellipse(0, -4, 3.8, 4.4, "#fff1f1", INK, 1.6f);
                q.Line("M-6.5 -16 Q0 -14 6.5 -16", "#e8a07a", 1.6f);
            }, rot);
        }

        static void Bolt(Pen p, double cx, double cy, double s, string fill = null)
        {
            p.At(cx, cy, s / 20, q => q.Path("M4 -20 L-10 2 L-1 2 L-5 20 L11 -4 L2 -4 Z", fill ?? q.Lin("#fff7a0", "#ffb800")));
        }

        static void Stopwatch(Pen p, double cx, double cy, double r, string text = null)
        {
            p.Rect(cx - r * 0.22, cy - r * 1.42, r * 0.44, r * 0.32, r * 0.08, "#ff7f7f");
            p.Rect(cx - r * 0.1, cy - r * 1.18, r * 0.2, r * 0.25, 0, GREY);
            p.Circle(cx, cy, r, p.Ball("#ffffff", "#e9eef5", "#aebccd"));
            p.Circle(cx, cy, r * 0.76, "#ffffff", INK, 1.8f);
            if (text != null) p.Text(text, cx, cy + r * 0.04, (float)(r * 0.75), "#ff5f8f", INK);
            else { p.Line($"M{F(cx)} {F(cy)} L{F(cx)} {F(cy - r * 0.55)}", INK, 2.4f); p.Line($"M{F(cx)} {F(cy)} L{F(cx + r * 0.4)} {F(cy + r * 0.12)}", "#ff5f8f", 2.4f); p.Circle(cx, cy, r * 0.1, INK, null); }
        }

        static void Hourglass(Pen p, double cx, double cy, double s)
        {
            p.Rect(cx - s * 0.5, cy - s * 0.78, s, s * 0.16, s * 0.06, WOOD);
            p.Rect(cx - s * 0.5, cy + s * 0.62, s, s * 0.16, s * 0.06, WOOD);
            p.Path($"M{F(cx - s * 0.38)} {F(cy - s * 0.62)} H{F(cx + s * 0.38)} Q{F(cx + s * 0.38)} {F(cy - s * 0.2)} {F(cx + s * 0.06)} {F(cy)} Q{F(cx + s * 0.38)} {F(cy + s * 0.2)} {F(cx + s * 0.38)} {F(cy + s * 0.62)} H{F(cx - s * 0.38)} Q{F(cx - s * 0.38)} {F(cy + s * 0.2)} {F(cx - s * 0.06)} {F(cy)} Q{F(cx - s * 0.38)} {F(cy - s * 0.2)} {F(cx - s * 0.38)} {F(cy - s * 0.62)} Z", "rgba(220,245,255,0.9)", INK, 2.4f);
            p.Path($"M{F(cx - s * 0.26)} {F(cy + s * 0.6)} Q{F(cx)} {F(cy + s * 0.2)} {F(cx + s * 0.26)} {F(cy + s * 0.6)} Z", "#ffcf5a", null);
            p.Path($"M{F(cx - s * 0.2)} {F(cy - s * 0.42)} H{F(cx + s * 0.2)} L{F(cx)} {F(cy - s * 0.1)} Z", "#ffcf5a", null);
        }

        static void Note(Pen p, double x, double y, double s, string fill = "#ff5f9e")
        {
            p.At(x, y, s / 10, q =>
            {
                q.Line("M3 -8 L3 -26 L14 -22 L14 -12", INK, 3);
                q.Ellipse(-1, -7, 5, 4, fill, INK, 2.4f, -20);
                q.Ellipse(10, -11, 5, 4, fill, INK, 2.4f, -20);
            });
        }

        static void Cloud(Pen p, double cx, double cy, double s, string fill = "#ffffff")
        {
            p.Path($"M{F(cx - s)} {F(cy + s * 0.35)} C{F(cx - s * 1.25)} {F(cy + s * 0.35)} {F(cx - s * 1.2)} {F(cy - s * 0.25)} {F(cx - s * 0.78)} {F(cy - s * 0.2)} C{F(cx - s * 0.75)} {F(cy - s * 0.7)} {F(cx - s * 0.1)} {F(cy - s * 0.8)} {F(cx + s * 0.05)} {F(cy - s * 0.38)} C{F(cx + s * 0.25)} {F(cy - s * 0.7)} {F(cx + s * 0.85)} {F(cy - s * 0.6)} {F(cx + s * 0.8)} {F(cy - s * 0.1)} C{F(cx + s * 1.25)} {F(cy - s * 0.1)} {F(cx + s * 1.3)} {F(cy + s * 0.35)} {F(cx + s)} {F(cy + s * 0.35)} Z", fill);
        }

        static void RainbowArc(Pen p, double cx, double cy, double r, double w)
        {
            string[] cols = { "#ff6b8b", "#ffb34a", "#ffe45c", "#6fe0a0", "#5cc4ff", "#b98cff" };
            double band = w / cols.Length;
            p.Path($"M{F(cx - r)} {F(cy)} A{F(r)} {F(r)} 0 0 1 {F(cx + r)} {F(cy)} L{F(cx + r - w)} {F(cy)} A{F(r - w)} {F(r - w)} 0 0 0 {F(cx - r + w)} {F(cy)} Z", "none", INK, 5.6f);
            for (int i = 0; i < cols.Length; i++)
            {
                double ro = r - i * band, ri = ro - band;
                p.Path($"M{F(cx - ro)} {F(cy)} A{F(ro)} {F(ro)} 0 0 1 {F(cx + ro)} {F(cy)} L{F(cx + ri)} {F(cy)} A{F(ri)} {F(ri)} 0 0 0 {F(cx - ri)} {F(cy)} Z", cols[i], null);
            }
        }

        /// <summary>A squishy cushion (Squish Hop's, Squish Stack's): a soft pillow seen from the front.</summary>
        static void Cushion(Pen p, double cx, double cy, double w, double h, string color)
        {
            double hw = w / 2, hh = h / 2;
            p.Path($"M{F(cx - hw)} {F(cy - hh * 0.2)} Q{F(cx - hw)} {F(cy - hh)} {F(cx - hw * 0.6)} {F(cy - hh)} Q{F(cx)} {F(cy - hh * 0.82)} {F(cx + hw * 0.6)} {F(cy - hh)} Q{F(cx + hw)} {F(cy - hh)} {F(cx + hw)} {F(cy - hh * 0.2)} L{F(cx + hw)} {F(cy + hh * 0.3)} Q{F(cx + hw)} {F(cy + hh)} {F(cx + hw * 0.6)} {F(cy + hh)} Q{F(cx)} {F(cy + hh * 0.85)} {F(cx - hw * 0.6)} {F(cy + hh)} Q{F(cx - hw)} {F(cy + hh)} {F(cx - hw)} {F(cy + hh * 0.3)} Z", p.Lin(Pen.Lighten(color, 0.4), color));
            p.Line($"M{F(cx - hw * 0.62)} {F(cy - hh * 0.05)} Q{F(cx)} {F(cy + hh * 0.18)} {F(cx + hw * 0.62)} {F(cy - hh * 0.05)}", Pen.Darken(color, 0.25), 1.8f);
            p.Gloss(cx - hw * 0.5, cy - hh * 0.5, hw * 0.22, hh * 0.18, -10, 0.6);
        }

        /// <summary>A Squishdoku grid: n x n cells at (x, y), `size` wide, some cells coloured.</summary>
        static void Grid(Pen p, double x, double y, double size, int n, params (int c, int r, string col)[] cells)
        {
            p.Rect(x, y + 2.5, size, size, size * 0.1, "#8a6ad0");
            p.Rect(x, y, size, size, size * 0.1, "#fffaf2");
            double k = size / n;
            foreach (var (c, r, col) in cells) p.Rect(x + c * k + 2, y + r * k + 2, k - 4, k - 4, k * 0.25, col, null);
            for (int i = 1; i < n; i++)
            {
                p.Line($"M{F(x + i * k)} {F(y + 3)} V{F(y + size - 3)}", "#c7b8ea", 1.6f);
                p.Line($"M{F(x + 3)} {F(y + i * k)} H{F(x + size - 3)}", "#c7b8ea", 1.6f);
            }
            p.Rect(x, y, size, size, size * 0.1, "none", INK, 3);
        }

        static void Fridge(Pen p, double x, double y, double w, double h, bool open, string body = "#dff6ff")
        {
            p.Rect(x, y, w, h, 7, p.Lin("#ffffff", body));
            if (open)
            {
                p.Rect(x + 4, y + 5, w - 8, h - 10, 4, "#fffbe8", INK, 2.4f);
                for (int i = 1; i < 3; i++) p.Line($"M{F(x + 4)} {F(y + 5 + (h - 10) * i / 3)} H{F(x + w - 4)}", "#9fd8ee", 2.6f);
                p.Path($"M{F(x + w)} {F(y + 2)} L{F(x + w + w * 0.38)} {F(y - 4)} L{F(x + w + w * 0.38)} {F(y + h + 4)} L{F(x + w)} {F(y + h - 2)} Z", p.Lin("#ffffff", body, 90));
            }
            else
            {
                p.Line($"M{F(x)} {F(y + h * 0.36)} H{F(x + w)}", INK, 2.6f);
                p.Rect(x + w - 10, y + h * 0.12, 4.5, h * 0.16, 2.2, GREY, INK, 2);
                p.Rect(x + w - 10, y + h * 0.46, 4.5, h * 0.22, 2.2, GREY, INK, 2);
            }
        }

        static void Moon(Pen p, double cx, double cy, double r, string fill = null)
        {
            p.Path($"M{F(cx + r * 0.2)} {F(cy - r)} A{F(r)} {F(r)} 0 1 0 {F(cx + r)} {F(cy + r * 0.35)} A{F(r * 0.78)} {F(r * 0.78)} 0 0 1 {F(cx + r * 0.2)} {F(cy - r)} Z", fill ?? p.Lin("#fffbd0", "#ffd84a"));
            p.Circle(cx - r * 0.35, cy + r * 0.25, r * 0.12, "rgba(230,170,40,0.45)", null);
            p.Circle(cx - r * 0.05, cy + r * 0.55, r * 0.08, "rgba(230,170,40,0.45)", null);
        }

        static void Pillow(Pen p, double cx, double cy, double w, double h, string color, double rot = 0)
        {
            p.Group($"rotate({F(rot)} {F(cx)} {F(cy)})", q =>
            {
                double hw = w / 2, hh = h / 2;
                q.Path($"M{F(cx - hw)} {F(cy - hh)} Q{F(cx)} {F(cy - hh * 0.55)} {F(cx + hw)} {F(cy - hh)} Q{F(cx + hw * 0.8)} {F(cy)} {F(cx + hw)} {F(cy + hh)} Q{F(cx)} {F(cy + hh * 0.55)} {F(cx - hw)} {F(cy + hh)} Q{F(cx - hw * 0.8)} {F(cy)} {F(cx - hw)} {F(cy - hh)} Z", q.Lin("#ffffff", color));
                q.Gloss(cx - hw * 0.35, cy - hh * 0.3, hw * 0.25, hh * 0.18, -10, 0.7);
            });
        }

        static void Feather(Pen p, double x, double y, double s, double rot)
        {
            p.At(x, y, s / 10, q =>
            {
                q.Path("M0 -10 C6 -6 6 6 0 10 C-6 6 -6 -6 0 -10 Z", "#ffffff", INK, 2);
                q.Line("M0 -9 L0 12", "#c9b8e8", 1.4f);
            }, rot);
        }

        static void Bed(Pen p, double cx, double cy, double s, string quilt = "#8fb8ff")
        {
            p.At(cx, cy, s / 50, q =>
            {
                q.Rect(-44, -26, 12, 46, 5, WOOD);
                q.Rect(32, -8, 12, 28, 5, WOOD);
                q.Rect(-40, 2, 80, 12, 4, "#fff4e6");
                Pillow(q, -22, -6, 22, 13, "#e9e4ff", -6);
                q.Path("M-14 -6 Q10 -12 40 -4 L40 10 L-14 10 Z", q.Lin(Pen.Lighten(quilt, 0.35), quilt));
                q.Line("M0 -7 L0 10 M16 -6 L16 10 M30 -5 L30 10", Pen.Darken(quilt, 0.2), 1.6f);
                q.Rect(-38, 12, 6, 10, 2, WOOD); q.Rect(32, 12, 6, 10, 2, WOOD);
            });
        }

        static void Apple(Pen p, double cx, double cy, double r, bool bite = false)
        {
            p.Line($"M{F(cx)} {F(cy - r * 0.7)} Q{F(cx + r * 0.1)} {F(cy - r * 1.1)} {F(cx + r * 0.25)} {F(cy - r * 1.25)}", INK, 2.6f);
            p.Ellipse(cx + r * 0.45, cy - r * 1.05, r * 0.36, r * 0.18, p.Lin("#b6f08a", "#4cbf4a"), INK, 2, -25);
            string d = $"M{F(cx)} {F(cy - r * 0.68)} C{F(cx + r * 0.55)} {F(cy - r * 1.05)} {F(cx + r * 1.15)} {F(cy - r * 0.55)} {F(cx + r * 0.95)} {F(cy + r * 0.25)} C{F(cx + r * 0.8)} {F(cy + r * 0.95)} {F(cx + r * 0.3)} {F(cy + r * 1.05)} {F(cx)} {F(cy + r * 0.85)} C{F(cx - r * 0.3)} {F(cy + r * 1.05)} {F(cx - r * 0.8)} {F(cy + r * 0.95)} {F(cx - r * 0.95)} {F(cy + r * 0.25)} C{F(cx - r * 1.15)} {F(cy - r * 0.55)} {F(cx - r * 0.55)} {F(cy - r * 1.05)} {F(cx)} {F(cy - r * 0.68)} Z";
            p.Path(d, p.Ball("#ffb0a0", "#ff5050", "#c02a3a"));
            if (bite)
            {
                p.Circle(cx + r * 0.95, cy - r * 0.1, r * 0.32, "#fff3d6", INK, 2.4f);
                p.Circle(cx + r * 1.12, cy + r * 0.35, r * 0.24, "#fff3d6", INK, 2.4f);
            }
            p.Gloss(cx - r * 0.45, cy - r * 0.3, r * 0.22, r * 0.14, -40, 0.75);
        }

        static void Cupcake(Pen p, double cx, double cy, double s)
        {
            p.Path($"M{F(cx - s * 0.5)} {F(cy)} L{F(cx - s * 0.36)} {F(cy + s * 0.62)} H{F(cx + s * 0.36)} L{F(cx + s * 0.5)} {F(cy)} Z", p.Lin("#8fd0ff", "#4a9dff"));
            for (int i = -2; i <= 2; i++) p.Line($"M{F(cx + i * s * 0.17)} {F(cy + s * 0.04)} L{F(cx + i * s * 0.13)} {F(cy + s * 0.58)}", "#3a7fd0", 1.4f);
            p.Path($"M{F(cx - s * 0.56)} {F(cy + s * 0.02)} C{F(cx - s * 0.7)} {F(cy - s * 0.3)} {F(cx - s * 0.35)} {F(cy - s * 0.42)} {F(cx - s * 0.2)} {F(cy - s * 0.4)} C{F(cx - s * 0.15)} {F(cy - s * 0.72)} {F(cx + s * 0.3)} {F(cy - s * 0.72)} {F(cx + s * 0.28)} {F(cy - s * 0.4)} C{F(cx + s * 0.55)} {F(cy - s * 0.42)} {F(cx + s * 0.72)} {F(cy - s * 0.15)} {F(cx + s * 0.56)} {F(cy + s * 0.02)} Z", p.Lin("#ffe0ee", "#ff9cc2"));
            p.Circle(cx + s * 0.04, cy - s * 0.76, s * 0.13, "#ff4f6b", INK, 2);
            foreach (var (dx, dy, c) in new[] { (-0.3, -0.18, "#ffe45c"), (0.1, -0.3, "#6fe0a0"), (0.32, -0.08, "#5cc4ff"), (-0.08, -0.08, "#ffffff") })
                p.Rect(cx + s * dx - 2, cy + s * dy - 1, 4, 2.2, 1, c, null);
        }

        static void Plate(Pen p, double cx, double cy, double r)
        {
            p.Ellipse(cx, cy + 2, r, r * 0.34, "#cfd8e4");
            p.Ellipse(cx, cy, r, r * 0.34, "#ffffff");
            p.Ellipse(cx, cy, r * 0.66, r * 0.2, "none", "#dde6f0", 1.8f);
        }

        static void ChefHat(Pen p, double cx, double cy, double s)
        {
            p.Path($"M{F(cx - s * 0.42)} {F(cy + s * 0.3)} L{F(cx - s * 0.42)} {F(cy - s * 0.05)} C{F(cx - s * 0.8)} {F(cy - s * 0.1)} {F(cx - s * 0.72)} {F(cy - s * 0.62)} {F(cx - s * 0.36)} {F(cy - s * 0.5)} C{F(cx - s * 0.3)} {F(cy - s * 0.9)} {F(cx + s * 0.3)} {F(cy - s * 0.9)} {F(cx + s * 0.36)} {F(cy - s * 0.5)} C{F(cx + s * 0.72)} {F(cy - s * 0.62)} {F(cx + s * 0.8)} {F(cy - s * 0.1)} {F(cx + s * 0.42)} {F(cy - s * 0.05)} L{F(cx + s * 0.42)} {F(cy + s * 0.3)} Z", p.Lin("#ffffff", "#e6ecf3"));
            p.Line($"M{F(cx - s * 0.42)} {F(cy + s * 0.12)} H{F(cx + s * 0.42)}", "#c9d3df", 1.8f);
        }

        static void Gift(Pen p, double cx, double cy, double s, bool open = false)
        {
            p.Rect(cx - s * 0.45, cy - s * 0.1, s * 0.9, s * 0.6, s * 0.06, p.Lin("#ffa0c8", "#ff5f9e"));
            p.Rect(cx - s * 0.08, cy - s * 0.1, s * 0.16, s * 0.6, 0, "#ffe45c", INK, 2.2f);
            double lid = open ? -s * 0.42 : -s * 0.26;
            p.Group(open ? $"rotate(-18 {F(cx - s * 0.5)} {F(cy - s * 0.1)})" : "", q =>
            {
                q.Rect(cx - s * 0.52, cy + lid, s * 1.04, s * 0.2, s * 0.05, q.Lin("#ffb5d5", "#ff6fa8"));
                q.Rect(cx - s * 0.08, cy + lid, s * 0.16, s * 0.2, 0, "#ffe45c", INK, 2.2f);
                q.Ellipse(cx - s * 0.16, cy + lid - s * 0.1, s * 0.15, s * 0.09, "#ffe45c", INK, 2.2f, -20);
                q.Ellipse(cx + s * 0.16, cy + lid - s * 0.1, s * 0.15, s * 0.09, "#ffe45c", INK, 2.2f, 20);
            });
        }

        static void Wheel(Pen p, double cx, double cy, double r, double turn = 0)
        {
            string[] cols = { "#ff7f9f", "#ffe27a", "#8ee6bf", "#8fd0ff", "#c7a8ff", "#ffb066", "#ff7f9f", "#8fd0ff" };
            p.Circle(cx, cy + 2.5, r + 2, "#a85a20");
            p.Circle(cx, cy, r + 2, p.Lin("#ffe07a", "#e8a020"));
            for (int i = 0; i < 8; i++)
            {
                double a0 = (turn + i * 45 - 90) * Math.PI / 180, a1 = a0 + Math.PI / 4, rr = r - 3;
                p.Path($"M{F(cx)} {F(cy)} L{F(cx + Math.Cos(a0) * rr)} {F(cy + Math.Sin(a0) * rr)} A{F(rr)} {F(rr)} 0 0 1 {F(cx + Math.Cos(a1) * rr)} {F(cy + Math.Sin(a1) * rr)} Z", cols[i], INK, 1.6f);
            }
            for (int i = 0; i < 8; i++) { double a = (turn + i * 45 - 90) * Math.PI / 180; p.Circle(cx + Math.Cos(a) * (r - 0.5), cy + Math.Sin(a) * (r - 0.5), 1.6, "#fff6c2", null); }
            p.Circle(cx, cy, r * 0.18, p.Lin("#fff6c2", "#ffb81c"), INK, 2.2f);
            p.Path($"M{F(cx - r * 0.16)} {F(cy - r - 6)} H{F(cx + r * 0.16)} L{F(cx)} {F(cy - r + 6)} Z", "#ff4f6b", INK, 2.2f);
        }

        static void Ball(Pen p, double cx, double cy, double r, string kind)
        {
            switch (kind)
            {
                case "basket":
                    p.Circle(cx, cy, r, p.Ball("#ffc690", "#ff8a2a", "#c25a10"));
                    p.Line($"M{F(cx - r)} {F(cy)} H{F(cx + r)} M{F(cx)} {F(cy - r)} V{F(cy + r)} M{F(cx - r * 0.7)} {F(cy - r * 0.7)} Q{F(cx - r * 0.2)} {F(cy)} {F(cx - r * 0.7)} {F(cy + r * 0.7)} M{F(cx + r * 0.7)} {F(cy - r * 0.7)} Q{F(cx + r * 0.2)} {F(cy)} {F(cx + r * 0.7)} {F(cy + r * 0.7)}", INK, 1.8f);
                    break;
                case "soccer":
                    p.Circle(cx, cy, r, p.Ball("#ffffff", "#f2f2f2", "#c9cfd8"));
                    p.Path(Pen.StarD(cx, cy, r * 0.34, r * 0.34, 5, 0).Replace("Z", "Z"), INK, null);
                    for (int i = 0; i < 5; i++) { double a = (i * 72 - 90) * Math.PI / 180; p.Line($"M{F(cx + Math.Cos(a) * r * 0.34)} {F(cy + Math.Sin(a) * r * 0.34)} L{F(cx + Math.Cos(a) * r)} {F(cy + Math.Sin(a) * r)}", INK, 1.6f); }
                    p.Circle(cx, cy, r, "none", INK, Pen.SW);
                    break;
                case "pong":
                    p.Circle(cx, cy, r, p.Ball("#ffffff", "#fff2dc", "#f0c890"));
                    break;
                default:
                    p.Circle(cx, cy, r, "#ffffff");
                    p.Path($"M{F(cx)} {F(cy - r)} A{F(r)} {F(r)} 0 0 1 {F(cx + r)} {F(cy)} L{F(cx)} {F(cy)} Z", "#ff6b8b", null);
                    p.Path($"M{F(cx)} {F(cy + r)} A{F(r)} {F(r)} 0 0 1 {F(cx - r)} {F(cy)} L{F(cx)} {F(cy)} Z", "#5cc4ff", null);
                    p.Path($"M{F(cx + r)} {F(cy)} A{F(r)} {F(r)} 0 0 1 {F(cx)} {F(cy + r)} L{F(cx)} {F(cy)} Z", "#ffe45c", null);
                    p.Circle(cx, cy, r, "none", INK, Pen.SW);
                    break;
            }
            p.Gloss(cx - r * 0.4, cy - r * 0.45, r * 0.25, r * 0.14, -35, 0.7);
        }

        static void Paddle(Pen p, double cx, double cy, double s, double rot, string face = "#ff5f6b")
        {
            p.At(cx, cy, s / 20, q =>
            {
                q.Rect(-3.5, 10, 7, 16, 3, WOOD);
                q.Circle(0, -2, 15, q.Lin(Pen.Lighten(face, 0.3), face));
                q.Gloss(-5, -8, 5, 3, -30, 0.6);
            }, rot);
        }

        static void Shell(Pen p, double cx, double cy, double s, string col = "#ffc4b8")
        {
            p.Path($"M{F(cx - s)} {F(cy + s * 0.3)} C{F(cx - s)} {F(cy - s * 0.9)} {F(cx + s)} {F(cy - s * 0.9)} {F(cx + s)} {F(cy + s * 0.3)} L{F(cx + s * 0.25)} {F(cy + s * 0.55)} L{F(cx - s * 0.25)} {F(cy + s * 0.55)} Z", p.Lin("#fff1ea", col));
            for (int i = -2; i <= 2; i++) p.Line($"M{F(cx + i * s * 0.12)} {F(cy + s * 0.5)} L{F(cx + i * s * 0.42)} {F(cy - s * 0.48)}", Pen.Darken(col, 0.2), 1.4f);
            p.Rect(cx - s * 0.32, cy + s * 0.42, s * 0.64, s * 0.3, s * 0.1, col);
        }

        static void Fish(Pen p, double cx, double cy, double s, string col = "#ffb066", double rot = 0)
        {
            p.At(cx, cy, s / 20, q =>
            {
                q.Path("M10 0 L22 -9 L20 0 L22 9 Z", Pen.Darken(col, 0.1));
                q.Path("M-18 0 C-12 -12 6 -12 12 0 C6 12 -12 12 -18 0 Z", q.Ball(Pen.Lighten(col, 0.5), col, Pen.Darken(col, 0.2)));
                q.Circle(-9, -2, 2.6, INK, null); q.Circle(-9.8, -2.8, 0.9, "#ffffff", null);
                q.Line("M-2 -6 Q2 0 -2 6", Pen.Darken(col, 0.3), 1.6f);
            }, rot);
        }

        static void Starfish(Pen p, double cx, double cy, double r, double rot = 0, string col = "#ff9f6b")
        {
            p.Path(Pen.StarD(cx, cy, r, r * 0.45, 5, rot), p.Lin(Pen.Lighten(col, 0.4), col), INK, 2.6f);
            p.Circle(cx, cy - r * 0.2, r * 0.07, "#fff4e6", null); p.Circle(cx - r * 0.25, cy + r * 0.05, r * 0.07, "#fff4e6", null); p.Circle(cx + r * 0.25, cy + r * 0.05, r * 0.07, "#fff4e6", null);
        }

        static void Speaker(Pen p, double cx, double cy, double s)
        {
            p.Rect(cx - s * 0.36, cy - s * 0.55, s * 0.72, s * 1.1, s * 0.1, p.Lin("#7a6a90", "#4a3e60"));
            p.Circle(cx, cy - s * 0.24, s * 0.16, "#2a2238", "#bfb0e0", 2.4f);
            p.Circle(cx, cy + s * 0.22, s * 0.26, "#2a2238", "#bfb0e0", 2.6f);
            p.Circle(cx, cy + s * 0.22, s * 0.09, "#bfb0e0", null);
        }

        static void Tv(Pen p, double cx, double cy, double s, string screen = null)
        {
            p.Line($"M{F(cx - s * 0.08)} {F(cy - s * 0.42)} L{F(cx - s * 0.3)} {F(cy - s * 0.75)} M{F(cx + s * 0.08)} {F(cy - s * 0.42)} L{F(cx + s * 0.32)} {F(cy - s * 0.72)}", INK, 2.6f);
            p.Circle(cx - s * 0.3, cy - s * 0.75, s * 0.05, "#ff5f6b", INK, 1.6f); p.Circle(cx + s * 0.32, cy - s * 0.72, s * 0.05, "#ff5f6b", INK, 1.6f);
            p.Rect(cx - s * 0.58, cy - s * 0.42, s * 1.16, s * 0.84, s * 0.14, p.Lin("#ffb066", "#e07a2a"));
            p.Rect(cx - s * 0.48, cy - s * 0.32, s * 0.74, s * 0.64, s * 0.1, screen ?? p.Lin("#bff0ff", "#5cc4ff"), INK, 2.4f);
            p.Circle(cx + s * 0.4, cy - s * 0.15, s * 0.06, "#fff3d6", INK, 1.6f); p.Circle(cx + s * 0.4, cy + s * 0.08, s * 0.06, "#fff3d6", INK, 1.6f);
            p.Rect(cx - s * 0.4, cy + s * 0.42, s * 0.12, s * 0.12, 1, BROWN); p.Rect(cx + s * 0.28, cy + s * 0.42, s * 0.12, s * 0.12, 1, BROWN);
        }

        static void Popcorn(Pen p, double cx, double cy, double s)
        {
            for (int i = 0; i < 7; i++) { double a = i * 0.9; p.Circle(cx + Math.Cos(a) * s * 0.28 - s * 0.02, cy - s * 0.45 + Math.Sin(a * 1.7) * s * 0.1, s * 0.15, "#fff6d8", INK, 2); }
            p.Path($"M{F(cx - s * 0.42)} {F(cy - s * 0.35)} H{F(cx + s * 0.42)} L{F(cx + s * 0.3)} {F(cy + s * 0.5)} H{F(cx - s * 0.3)} Z", "#ffffff");
            for (int i = -1; i <= 1; i++) p.Path($"M{F(cx + i * s * 0.28 - s * 0.07)} {F(cy - s * 0.33)} H{F(cx + i * s * 0.28 + s * 0.07)} L{F(cx + i * s * 0.2 + s * 0.05)} {F(cy + s * 0.48)} H{F(cx + i * s * 0.2 - s * 0.05)} Z", "#ff5f6b", null);
            p.Path($"M{F(cx - s * 0.42)} {F(cy - s * 0.35)} H{F(cx + s * 0.42)} L{F(cx + s * 0.3)} {F(cy + s * 0.5)} H{F(cx - s * 0.3)} Z", "none");
        }

        static void Sign(Pen p, double x, double y, double w, double h, string fill, double rot = 0, bool left = false)
        {
            p.Group($"rotate({F(rot)} {F(x)} {F(y)})", q =>
            {
                string d = left
                    ? $"M{F(x)} {F(y - h / 2)} H{F(x - w + h * 0.4)} L{F(x - w)} {F(y)} L{F(x - w + h * 0.4)} {F(y + h / 2)} H{F(x)} Z"
                    : $"M{F(x)} {F(y - h / 2)} H{F(x + w - h * 0.4)} L{F(x + w)} {F(y)} L{F(x + w - h * 0.4)} {F(y + h / 2)} H{F(x)} Z";
                q.Path(d, q.Lin(Pen.Lighten(fill, 0.3), fill));
            });
        }

        static void Tree(Pen p, double cx, double base_, double s)
        {
            p.Rect(cx - s * 0.08, base_ - s * 0.5, s * 0.16, s * 0.5, 2, p.Lin("#c98a52", "#8a5a30"));
            p.Circle(cx - s * 0.22, base_ - s * 0.62, s * 0.24, p.Ball("#c8f5a0", "#6cc94f", "#3e9b3a"));
            p.Circle(cx + s * 0.22, base_ - s * 0.62, s * 0.24, p.Ball("#c8f5a0", "#6cc94f", "#3e9b3a"));
            p.Circle(cx, base_ - s * 0.86, s * 0.28, p.Ball("#c8f5a0", "#6cc94f", "#3e9b3a"));
        }

        static void Flower(Pen p, double cx, double cy, double r, string petal = "#ff9cc2")
        {
            for (int i = 0; i < 6; i++) { double a = i * Math.PI / 3; p.Circle(cx + Math.Cos(a) * r * 0.62, cy + Math.Sin(a) * r * 0.62, r * 0.42, petal, INK, 2); }
            p.Circle(cx, cy, r * 0.42, "#ffe45c", INK, 2);
        }

        static void Mushroom(Pen p, double cx, double cy, double s)
        {
            p.Path($"M{F(cx - s * 0.22)} {F(cy)} Q{F(cx - s * 0.26)} {F(cy + s * 0.5)} {F(cx)} {F(cy + s * 0.5)} Q{F(cx + s * 0.26)} {F(cy + s * 0.5)} {F(cx + s * 0.22)} {F(cy)} Z", "#fff4e6");
            p.Path($"M{F(cx - s * 0.6)} {F(cy + s * 0.05)} C{F(cx - s * 0.62)} {F(cy - s * 0.65)} {F(cx + s * 0.62)} {F(cy - s * 0.65)} {F(cx + s * 0.6)} {F(cy + s * 0.05)} Q{F(cx)} {F(cy - s * 0.1)} {F(cx - s * 0.6)} {F(cy + s * 0.05)} Z", p.Lin("#ff9a8a", "#ff4f4f"));
            p.Circle(cx - s * 0.25, cy - s * 0.22, s * 0.09, "#ffffff", null); p.Circle(cx + s * 0.15, cy - s * 0.32, s * 0.11, "#ffffff", null); p.Circle(cx + s * 0.35, cy - s * 0.08, s * 0.07, "#ffffff", null);
        }

        static void Wave(Pen p, double x0, double x1, double y, double h, string col = "#5cc4ff")
        {
            double w = x1 - x0;
            p.Path($"M{F(x0)} {F(y)} Q{F(x0 + w * 0.12)} {F(y - h)} {F(x0 + w * 0.3)} {F(y - h * 0.6)} Q{F(x0 + w * 0.42)} {F(y - h * 0.3)} {F(x0 + w * 0.36)} {F(y - h * 0.05)} Q{F(x0 + w * 0.55)} {F(y - h * 0.7)} {F(x0 + w * 0.7)} {F(y - h * 0.4)} Q{F(x0 + w * 0.85)} {F(y - h * 0.9)} {F(x1)} {F(y - h * 0.3)} L{F(x1)} {F(y + h * 0.6)} L{F(x0)} {F(y + h * 0.6)} Z", p.Lin(Pen.Lighten(col, 0.4), col));
        }

        static void Lamp(Pen p, double cx, double base_, double s, string shade = "#ffe27a")
        {
            p.Ellipse(cx, base_, s * 0.22, s * 0.07, WOOD);
            p.Rect(cx - s * 0.03, base_ - s * 0.55, s * 0.06, s * 0.55, 1, GREY, INK, 2);
            p.Path($"M{F(cx - s * 0.16)} {F(base_ - s * 0.85)} H{F(cx + s * 0.16)} L{F(cx + s * 0.3)} {F(base_ - s * 0.52)} H{F(cx - s * 0.3)} Z", p.Lin(Pen.Lighten(shade, 0.5), shade));
        }

        static void Crate(Pen p, double cx, double cy, double w, double h, string col)
        {
            p.Rect(cx - w / 2, cy - h / 2, w, h, 4, p.Lin(Pen.Lighten(col, 0.35), col));
            p.Line($"M{F(cx - w / 2 + 3)} {F(cy - h / 2 + 3)} L{F(cx + w / 2 - 3)} {F(cy + h / 2 - 3)}", Pen.Darken(col, 0.2), 2);
        }

        static void Glasses3D(Pen p, double cx, double cy, double s)
        {
            p.Rect(cx - s * 0.55, cy - s * 0.18, s * 1.1, s * 0.36, s * 0.1, "#ffffff");
            p.Rect(cx - s * 0.48, cy - s * 0.12, s * 0.4, s * 0.24, s * 0.06, "#ff5f6b", INK, 2);
            p.Rect(cx + s * 0.08, cy - s * 0.12, s * 0.4, s * 0.24, s * 0.06, "#5cc4ff", INK, 2);
        }

        static void Clapper(Pen p, double cx, double cy, double s)
        {
            p.Rect(cx - s * 0.5, cy - s * 0.12, s, s * 0.62, s * 0.06, "#3a3448");
            p.Line($"M{F(cx - s * 0.4)} {F(cy + s * 0.08)} H{F(cx + s * 0.4)} M{F(cx - s * 0.4)} {F(cy + s * 0.26)} H{F(cx + s * 0.2)}", "#ffffff", 2.2f);
            p.Group($"rotate(-16 {F(cx - s * 0.5)} {F(cy - s * 0.12)})", q =>
            {
                q.Rect(cx - s * 0.5, cy - s * 0.32, s, s * 0.2, s * 0.04, "#ffffff");
                for (int i = 0; i < 4; i++) q.Path($"M{F(cx - s * 0.42 + i * s * 0.25)} {F(cy - s * 0.32)} h{F(s * 0.12)} l{F(-s * 0.08)} {F(s * 0.2)} h{F(-s * 0.12)} Z", "#3a3448", null);
                q.Rect(cx - s * 0.5, cy - s * 0.32, s, s * 0.2, s * 0.04, "none");
            });
        }

        static void Pan(Pen p, double cx, double cy, double s)
        {
            Tube(p, $"M{F(cx + s * 0.42)} {F(cy)} L{F(cx + s * 0.95)} {F(cy - s * 0.12)}", "#5a4a40", 6);
            p.Ellipse(cx, cy + 3, s * 0.55, s * 0.24, "#3a3448");
            p.Ellipse(cx, cy, s * 0.55, s * 0.24, "#5a5468");
            p.Path($"M{F(cx - s * 0.32)} {F(cy - s * 0.02)} C{F(cx - s * 0.4)} {F(cy - s * 0.18)} {F(cx - s * 0.1)} {F(cy - s * 0.24)} {F(cx + s * 0.05)} {F(cy - s * 0.16)} C{F(cx + s * 0.35)} {F(cy - s * 0.22)} {F(cx + s * 0.4)} {F(cy + s * 0.06)} {F(cx + s * 0.18)} {F(cy + s * 0.1)} C{F(cx)} {F(cy + s * 0.2)} {F(cx - s * 0.28)} {F(cy + s * 0.14)} {F(cx - s * 0.32)} {F(cy - s * 0.02)} Z", "#ffffff", INK, 2.2f);
            p.Ellipse(cx - s * 0.02, cy - s * 0.04, s * 0.13, s * 0.08, p.Ball("#fff3a0", "#ffc21a", "#f09000"), INK, 2);
        }

        static void Steam(Pen p, double x, double y, double s)
        {
            for (int i = -1; i <= 1; i++) p.Line($"M{F(x + i * s * 0.4)} {F(y)} q{F(-s * 0.25)} {F(-s * 0.35)} 0 {F(-s * 0.7)} q{F(s * 0.25)} {F(-s * 0.35)} 0 {F(-s * 0.7)}", "#ffffff", 3f);
        }

        static void Tub(Pen p, double cx, double cy, double s)
        {
            p.Rect(cx - s * 0.4, cy + s * 0.25, s * 0.1, s * 0.16, 2, GREY);
            p.Rect(cx + s * 0.3, cy + s * 0.25, s * 0.1, s * 0.16, 2, GREY);
            p.Path($"M{F(cx - s * 0.58)} {F(cy - s * 0.12)} H{F(cx + s * 0.58)} Q{F(cx + s * 0.56)} {F(cy + s * 0.3)} {F(cx + s * 0.3)} {F(cy + s * 0.32)} H{F(cx - s * 0.3)} Q{F(cx - s * 0.56)} {F(cy + s * 0.3)} {F(cx - s * 0.58)} {F(cy - s * 0.12)} Z", p.Lin("#ffffff", "#cfe9ff"));
            p.Rect(cx - s * 0.64, cy - s * 0.18, s * 1.28, s * 0.1, s * 0.05, "#ffffff");
        }

        static void Bubbles(Pen p, params (double x, double y, double r)[] at)
        {
            foreach (var (x, y, r) in at)
            {
                p.Circle(x, y, r, "rgba(220,245,255,0.85)", "#7fb8e0", 2);
                p.Ellipse(x - r * 0.35, y - r * 0.35, r * 0.3, r * 0.18, "#ffffff", null, 0, -35);
            }
        }

        static void Duck(Pen p, double cx, double cy, double s)
        {
            p.Path($"M{F(cx - s * 0.55)} {F(cy)} C{F(cx - s * 0.6)} {F(cy + s * 0.45)} {F(cx + s * 0.5)} {F(cy + s * 0.5)} {F(cx + s * 0.6)} {F(cy + s * 0.02)} C{F(cx + s * 0.55)} {F(cy - s * 0.15)} {F(cx + s * 0.2)} {F(cy - s * 0.05)} {F(cx + s * 0.1)} {F(cy - s * 0.1)} C{F(cx + s * 0.35)} {F(cy - s * 0.3)} {F(cx + s * 0.25)} {F(cy - s * 0.75)} {F(cx - s * 0.05)} {F(cy - s * 0.72)} C{F(cx - s * 0.35)} {F(cy - s * 0.7)} {F(cx - s * 0.42)} {F(cy - s * 0.32)} {F(cx - s * 0.25)} {F(cy - s * 0.12)} C{F(cx - s * 0.4)} {F(cy - s * 0.12)} {F(cx - s * 0.5)} {F(cy - s * 0.1)} {F(cx - s * 0.55)} {F(cy)} Z", p.Ball("#fffbc0", "#ffe14a", "#f0b000"));
            p.Path($"M{F(cx - s * 0.36)} {F(cy - s * 0.45)} Q{F(cx - s * 0.62)} {F(cy - s * 0.42)} {F(cx - s * 0.6)} {F(cy - s * 0.32)} Q{F(cx - s * 0.45)} {F(cy - s * 0.3)} {F(cx - s * 0.3)} {F(cy - s * 0.35)} Z", "#ff9a3a", INK, 2);
            p.Circle(cx - s * 0.12, cy - s * 0.48, s * 0.06, INK, null); p.Circle(cx - s * 0.135, cy - s * 0.5, s * 0.02, "#ffffff", null);
            p.Path($"M{F(cx + s * 0.02)} {F(cy + s * 0.05)} Q{F(cx + s * 0.22)} {F(cy + s * 0.28)} {F(cx + s * 0.4)} {F(cy + s * 0.05)}", "none", "#e0a000", 2);
        }

        static void DiscoBall(Pen p, double cx, double cy, double r)
        {
            p.Line($"M{F(cx)} {F(cy - r)} V{F(cy - r - 14)}", INK, 2.4f);
            p.Circle(cx, cy, r, p.Ball("#ffffff", "#c9d3e8", "#7f8aa8"));
            for (int i = -2; i <= 2; i++) { double yy = cy + i * r * 0.36, hw = Math.Sqrt(Math.Max(0, r * r - (i * r * 0.36) * (i * r * 0.36))); p.Line($"M{F(cx - hw)} {F(yy)} H{F(cx + hw)}", "#8f9ab5", 1.2f); }
            for (int i = -2; i <= 2; i++) p.Ellipse(cx, cy, Math.Abs(i) * r * 0.32 + 0.1, r, "none", "#8f9ab5", 1.2f);
            p.Rect(cx - r * 0.5, cy - r * 0.6, r * 0.22, r * 0.18, 1, "#ffffff", null); p.Rect(cx + r * 0.1, cy - r * 0.2, r * 0.22, r * 0.18, 1, "#bff0ff", null); p.Rect(cx - r * 0.2, cy + r * 0.3, r * 0.22, r * 0.18, 1, "#ffd0ec", null);
            p.Circle(cx, cy, r, "none", INK, Pen.SW);
        }

        static void Umbrella(Pen p, double cx, double cy, double s)
        {
            p.Line($"M{F(cx)} {F(cy - s * 0.2)} L{F(cx + s * 0.12)} {F(cy + s * 0.9)}", INK, 3f);
            string[] cols = { "#ff6b8b", "#ffffff", "#ff6b8b", "#ffffff" };
            for (int i = 0; i < 4; i++)
            {
                double x0 = cx - s * 0.8 + i * s * 0.4, x1 = x0 + s * 0.4;
                p.Path($"M{F(cx)} {F(cy - s * 0.55)} L{F(x0)} {F(cy + s * 0.05)} Q{F((x0 + x1) / 2)} {F(cy - s * 0.08)} {F(x1)} {F(cy + s * 0.05)} Z", cols[i], INK, 2.2f);
            }
            p.Circle(cx, cy - s * 0.58, s * 0.05, "#ffe45c", INK, 1.6f);
        }

        static void Sun(Pen p, double cx, double cy, double r)
        {
            for (int i = 0; i < 8; i++) { double a = i * Math.PI / 4; p.Line($"M{F(cx + Math.Cos(a) * r * 1.3)} {F(cy + Math.Sin(a) * r * 1.3)} L{F(cx + Math.Cos(a) * r * 1.65)} {F(cy + Math.Sin(a) * r * 1.65)}", "#ffb81c", 3f); }
            p.Circle(cx, cy, r, p.Ball("#fffbd0", "#ffd84a", "#ffa81c"));
            p.Face(cx, cy, r / 22, Mood.Joy);
        }

        static void Planet(Pen p, double cx, double cy, double r)
        {
            // the ring's back half (over the top) under the planet, its front half (under it) over it
            string back = $"M{F(cx + r * 1.55)} {F(cy - r * 0.15)} A{F(r * 1.55)} {F(r * 0.42)} -12 0 0 {F(cx - r * 1.55)} {F(cy + r * 0.15)}";
            string front = $"M{F(cx - r * 1.55)} {F(cy + r * 0.15)} A{F(r * 1.55)} {F(r * 0.42)} -12 0 0 {F(cx + r * 1.55)} {F(cy - r * 0.15)}";
            p.Path(back, "none", INK, 7f); p.Path(back, "none", "#ffd84a", 4f);
            p.Circle(cx, cy, r, p.Ball("#e8d8ff", "#a98bff", "#6a4ac0"));
            p.Ellipse(cx + r * 0.3, cy + r * 0.35, r * 0.2, r * 0.12, "rgba(90,50,170,0.35)", null);
            p.Ellipse(cx - r * 0.35, cy + r * 0.05, r * 0.12, r * 0.08, "rgba(90,50,170,0.35)", null);
            p.Gloss(cx - r * 0.4, cy - r * 0.45, r * 0.25, r * 0.14, -35, 0.7);
            p.Path(front, "none", INK, 7f); p.Path(front, "none", "#ffd84a", 4f);
        }

        static void Magnifier(Pen p, double cx, double cy, double r)
        {
            Tube(p, $"M{F(cx + r * 0.7)} {F(cy + r * 0.7)} L{F(cx + r * 1.4)} {F(cy + r * 1.4)}", "#a0522d", 7);
            p.Circle(cx, cy, r, "rgba(210,245,255,0.55)", INK, 3.4f);
            p.Circle(cx, cy, r, "none", "#ffcc33", 2.2f);
            p.Gloss(cx - r * 0.35, cy - r * 0.4, r * 0.28, r * 0.12, -35, 0.85);
        }

        static void Ladder(Pen p, double x0, double y0, double x1, double y1, int rungs)
        {
            p.Line($"M{F(x0 - 7)} {F(y0)} L{F(x1 - 7)} {F(y1)}", INK, 6f); p.Line($"M{F(x0 + 7)} {F(y0)} L{F(x1 + 7)} {F(y1)}", INK, 6f);
            p.Line($"M{F(x0 - 7)} {F(y0)} L{F(x1 - 7)} {F(y1)}", WOOD, 3f); p.Line($"M{F(x0 + 7)} {F(y0)} L{F(x1 + 7)} {F(y1)}", WOOD, 3f);
            for (int i = 1; i <= rungs; i++) { double t = (double)i / (rungs + 1), x = x0 + (x1 - x0) * t, y = y0 + (y1 - y0) * t; p.Line($"M{F(x - 7)} {F(y)} H{F(x + 7)}", INK, 5f); p.Line($"M{F(x - 6)} {F(y)} H{F(x + 6)}", WOOD, 2.4f); }
        }

        static void Piggy(Pen p, double cx, double cy, double s)
        {
            p.Rect(cx - s * 0.38, cy + s * 0.28, s * 0.14, s * 0.2, 3, PINK); p.Rect(cx + s * 0.22, cy + s * 0.28, s * 0.14, s * 0.2, 3, PINK);
            p.Path($"M{F(cx - s * 0.3)} {F(cy - s * 0.32)} L{F(cx - s * 0.2)} {F(cy - s * 0.58)} L{F(cx - s * 0.05)} {F(cy - s * 0.36)} Z", PINK);
            p.Ellipse(cx, cy, s * 0.56, s * 0.42, p.Ball("#ffe0ee", "#ff9cc2", "#e06a98"));
            p.Ellipse(cx + s * 0.5, cy + s * 0.02, s * 0.12, s * 0.15, "#ff8ab5", INK, 2.4f);
            p.Circle(cx + s * 0.47, cy, s * 0.025, INK, null); p.Circle(cx + s * 0.53, cy + s * 0.04, s * 0.025, INK, null);
            p.Circle(cx + s * 0.25, cy - s * 0.12, s * 0.045, INK, null);
            p.Rect(cx - s * 0.12, cy - s * 0.4, s * 0.24, s * 0.05, 1.5, INK, null);
            p.Line($"M{F(cx - s * 0.56)} {F(cy - s * 0.05)} q{F(-s * 0.14)} {F(-s * 0.04)} {F(-s * 0.1)} {F(-s * 0.16)}", INK, 2.2f);
            p.Gloss(cx - s * 0.2, cy - s * 0.2, s * 0.14, s * 0.07, -20, 0.7);
        }

        static void Pickaxe(Pen p, double cx, double cy, double s, double rot = -35)
        {
            p.At(cx, cy, s / 40, q =>
            {
                Tube(q, "M0 -16 L0 26", WOOD, 6);
                q.Path("M-28 -10 Q0 -32 28 -10 Q14 -20 0 -20 Q-14 -20 -28 -10 Z", q.Lin("#eef3f8", "#9aa7b8"));
            }, rot);
        }

        static void Clover(Pen p, double cx, double cy, double r)
        {
            p.Line($"M{F(cx)} {F(cy)} q{F(r * 0.2)} {F(r * 0.8)} {F(r * 0.7)} {F(r * 1.3)}", "#3e9b3a", 3f);
            for (int i = 0; i < 4; i++) { double a = i * Math.PI / 2 + Math.PI / 4; p.Path(Pen.HeartD(cx + Math.Cos(a) * r * 0.55, cy + Math.Sin(a) * r * 0.55, r * 0.55), p.Lin("#b6f08a", "#4cbf4a"), INK, 2.2f); }
        }

        static void Cape(Pen p, double cx, double top, double w, double h, string col = "#ff4f6b")
        {
            p.Path($"M{F(cx - w * 0.3)} {F(top)} Q{F(cx - w * 0.6)} {F(top + h * 0.6)} {F(cx - w * 0.7)} {F(top + h)} Q{F(cx - w * 0.35)} {F(top + h * 0.85)} {F(cx)} {F(top + h)} Q{F(cx + w * 0.35)} {F(top + h * 0.85)} {F(cx + w * 0.7)} {F(top + h)} Q{F(cx + w * 0.6)} {F(top + h * 0.6)} {F(cx + w * 0.3)} {F(top)} Z", p.Lin(Pen.Lighten(col, 0.3), Pen.Darken(col, 0.15)));
        }

        static void Couch(Pen p, double cx, double cy, double w, string col)
        {
            double hw = w / 2;
            p.Rect(cx - hw, cy - w * 0.3, w, w * 0.34, w * 0.08, p.Lin(Pen.Lighten(col, 0.3), col));
            p.Rect(cx - hw * 0.84, cy, w * 0.84, w * 0.18, w * 0.05, p.Lin(Pen.Lighten(col, 0.4), col));
            p.Rect(cx - hw - w * 0.06, cy - w * 0.12, w * 0.16, w * 0.32, w * 0.06, Pen.Darken(col, 0.05));
            p.Rect(cx + hw - w * 0.1, cy - w * 0.12, w * 0.16, w * 0.32, w * 0.06, Pen.Darken(col, 0.05));
            p.Rect(cx - hw * 0.9, cy + w * 0.18, w * 0.06, w * 0.08, 1, BROWN); p.Rect(cx + hw * 0.9 - w * 0.06, cy + w * 0.18, w * 0.06, w * 0.08, 1, BROWN);
        }

        static void House(Pen p, double cx, double cy, double s, string wall = "#fff4e6", string roof = "#ff7f7f")
        {
            p.Rect(cx - s * 0.4, cy - s * 0.1, s * 0.8, s * 0.6, s * 0.05, p.Lin("#ffffff", wall));
            p.Path($"M{F(cx - s * 0.55)} {F(cy - s * 0.05)} L{F(cx)} {F(cy - s * 0.5)} L{F(cx + s * 0.55)} {F(cy - s * 0.05)} Z", p.Lin(Pen.Lighten(roof, 0.3), roof));
            p.Rect(cx - s * 0.1, cy + s * 0.18, s * 0.2, s * 0.32, s * 0.04, BROWN);
            p.Rect(cx - s * 0.32, cy + s * 0.02, s * 0.15, s * 0.14, s * 0.03, "#bff0ff", INK, 2);
            p.Rect(cx + s * 0.17, cy + s * 0.02, s * 0.15, s * 0.14, s * 0.03, "#bff0ff", INK, 2);
        }

        static void Pedestal(Pen p, double cx, double top, double w, double h)
        {
            p.Rect(cx - w / 2, top, w, h, 4, p.Lin("#fff4e6", "#e2c79e"));
            p.Rect(cx - w / 2 - 4, top - 2, w + 8, 7, 3, "#fffaf2");
            p.Rect(cx - w / 2 - 4, top + h - 5, w + 8, 7, 3, "#e2c79e");
        }

        static void Gear(Pen p, double cx, double cy, double r, string col = "#cfd8e4")
        {
            p.Path(BadgeArt.Rounded(Teeth(cx, cy, r, r * 0.78, 8), 0.12), p.Lin(Pen.Lighten(col, 0.4), col), INK, 2.4f);
            p.Circle(cx, cy, r * 0.32, "#fff4e6", INK, 2.2f);
        }

        static (double, double)[] Teeth(double cx, double cy, double R, double r, int n)
        {
            var pts = new (double, double)[n * 4];
            for (int i = 0; i < n; i++)
            {
                double a = i * 2 * Math.PI / n, d = Math.PI / n * 0.5;
                pts[i * 4] = (cx + Math.Cos(a - d * 1.3) * r, cy + Math.Sin(a - d * 1.3) * r);
                pts[i * 4 + 1] = (cx + Math.Cos(a - d * 0.7) * R, cy + Math.Sin(a - d * 0.7) * R);
                pts[i * 4 + 2] = (cx + Math.Cos(a + d * 0.7) * R, cy + Math.Sin(a + d * 0.7) * R);
                pts[i * 4 + 3] = (cx + Math.Cos(a + d * 1.3) * r, cy + Math.Sin(a + d * 1.3) * r);
            }
            return pts;
        }

        static void Bulb(Pen p, double cx, double cy, double r)
        {
            for (int i = 0; i < 5; i++) { double a = (-90 + (i - 2) * 38) * Math.PI / 180; p.Line($"M{F(cx + Math.Cos(a) * r * 1.35)} {F(cy + Math.Sin(a) * r * 1.35)} L{F(cx + Math.Cos(a) * r * 1.7)} {F(cy + Math.Sin(a) * r * 1.7)}", "#ffb81c", 3f); }
            p.Rect(cx - r * 0.45, cy + r * 0.75, r * 0.9, r * 0.55, r * 0.15, GREY);
            p.Path($"M{F(cx - r * 0.45)} {F(cy + r * 0.78)} C{F(cx - r * 0.5)} {F(cy + r * 0.3)} {F(cx - r)} {F(cy + r * 0.1)} {F(cx - r)} {F(cy - r * 0.2)} C{F(cx - r)} {F(cy - r * 0.8)} {F(cx - r * 0.5)} {F(cy - r)} {F(cx)} {F(cy - r)} C{F(cx + r * 0.5)} {F(cy - r)} {F(cx + r)} {F(cy - r * 0.8)} {F(cx + r)} {F(cy - r * 0.2)} C{F(cx + r)} {F(cy + r * 0.1)} {F(cx + r * 0.5)} {F(cy + r * 0.3)} {F(cx + r * 0.45)} {F(cy + r * 0.78)} Z", p.Ball("#ffffff", "#fff3a0", "#ffd23f"));
            p.Line($"M{F(cx - r * 0.2)} {F(cy + r * 0.6)} L{F(cx - r * 0.2)} {F(cy + r * 0.1)} L{F(cx)} {F(cy - r * 0.1)} L{F(cx + r * 0.2)} {F(cy + r * 0.1)} L{F(cx + r * 0.2)} {F(cy + r * 0.6)}", "#e0a000", 2f);
        }

        static void Glasses(Pen p, double cx, double cy, double s)
        {
            p.Circle(cx - s * 0.32, cy, s * 0.24, "rgba(220,245,255,0.6)", INK, 2.4f);
            p.Circle(cx + s * 0.32, cy, s * 0.24, "rgba(220,245,255,0.6)", INK, 2.4f);
            p.Line($"M{F(cx - s * 0.08)} {F(cy)} Q{F(cx)} {F(cy - s * 0.08)} {F(cx + s * 0.08)} {F(cy)}", INK, 2.4f);
        }

        static void GradCap(Pen p, double cx, double cy, double s)
        {
            p.Path($"M{F(cx - s * 0.3)} {F(cy)} V{F(cy + s * 0.2)} Q{F(cx)} {F(cy + s * 0.32)} {F(cx + s * 0.3)} {F(cy + s * 0.2)} V{F(cy)} Z", "#3a3448");
            p.Path($"M{F(cx - s * 0.6)} {F(cy - s * 0.05)} L{F(cx)} {F(cy - s * 0.28)} L{F(cx + s * 0.6)} {F(cy - s * 0.05)} L{F(cx)} {F(cy + s * 0.18)} Z", "#4a4458");
            p.Line($"M{F(cx)} {F(cy - s * 0.05)} L{F(cx + s * 0.45)} {F(cy + s * 0.05)} L{F(cx + s * 0.45)} {F(cy + s * 0.35)}", "#ffd23f", 2.2f);
            p.Circle(cx + s * 0.45, cy + s * 0.38, s * 0.05, "#ffd23f", INK, 1.6f);
        }

        static void Roller(Pen p, double cx, double cy, double s, string paint)
        {
            Tube(p, $"M{F(cx + s * 0.1)} {F(cy + s * 0.15)} L{F(cx + s * 0.1)} {F(cy + s * 0.32)} L{F(cx - s * 0.05)} {F(cy + s * 0.42)} L{F(cx - s * 0.05)} {F(cy + s * 0.85)}", "#cfd8e4", 3);
            p.Rect(cx - s * 0.12, cy + s * 0.6, s * 0.14, s * 0.3, s * 0.05, "#ff7f7f");
            p.Rect(cx - s * 0.45, cy - s * 0.12, s * 0.75, s * 0.28, s * 0.12, p.Lin(Pen.Lighten(paint, 0.3), paint));
        }

        static void Hammer(Pen p, double cx, double cy, double s, double rot = 30)
        {
            p.At(cx, cy, s / 40, q =>
            {
                Tube(q, "M0 -10 L0 30", WOOD, 6);
                q.Rect(-18, -20, 36, 13, 4, q.Lin("#eef3f8", "#8a97a8"));
            }, rot);
        }

        static void Can(Pen p, double cx, double cy, double s)
        {
            Tube(p, $"M{F(cx + s * 0.3)} {F(cy - s * 0.05)} L{F(cx + s * 0.75)} {F(cy - s * 0.35)}", "#6fd0a8", 5);
            p.Ellipse(cx + s * 0.78, cy - s * 0.38, s * 0.1, s * 0.07, "#6fd0a8", INK, 2.2f, -35);
            p.Path($"M{F(cx - s * 0.18)} {F(cy - s * 0.32)} Q{F(cx - s * 0.05)} {F(cy - s * 0.62)} {F(cx + s * 0.12)} {F(cy - s * 0.32)}", "none", INK, 3f);
            p.Rect(cx - s * 0.38, cy - s * 0.32, s * 0.68, s * 0.62, s * 0.12, p.Lin("#a8f0d0", "#3eb88a"));
            p.Gloss(cx - s * 0.2, cy - s * 0.15, s * 0.08, s * 0.14, 0, 0.6);
        }

        static void Dice(Pen p, double cx, double cy, double s, int n, double rot, string col = "#ffffff")
        {
            p.Group($"rotate({F(rot)} {F(cx)} {F(cy)})", q =>
            {
                q.Rect(cx - s / 2, cy - s / 2 + 2.5, s, s, s * 0.2, Pen.Darken(col, 0.2));
                q.Rect(cx - s / 2, cy - s / 2, s, s, s * 0.2, q.Lin("#ffffff", col));
                double d = s * 0.26;
                var pips = n switch { 1 => new[] { (0.0, 0.0) }, 2 => new[] { (-1.0, -1.0), (1.0, 1.0) }, 3 => new[] { (-1.0, -1.0), (0.0, 0.0), (1.0, 1.0) }, 4 => new[] { (-1.0, -1.0), (1.0, -1.0), (-1.0, 1.0), (1.0, 1.0) }, 5 => new[] { (-1.0, -1.0), (1.0, -1.0), (0.0, 0.0), (-1.0, 1.0), (1.0, 1.0) }, _ => new[] { (-1.0, -1.0), (1.0, -1.0), (-1.0, 0.0), (1.0, 0.0), (-1.0, 1.0), (1.0, 1.0) } };
                foreach (var (x, y) in pips) q.Circle(cx + x * d, cy + y * d, s * 0.08, INK, null);
            });
        }

        static void Wings(Pen p, double cx, double cy, double s)
        {
            for (int side = -1; side <= 1; side += 2)
                p.Path($"M{F(cx + side * s * 0.15)} {F(cy)} C{F(cx + side * s * 0.6)} {F(cy - s * 0.55)} {F(cx + side * s * 1.0)} {F(cy - s * 0.4)} {F(cx + side * s * 0.95)} {F(cy - s * 0.15)} C{F(cx + side * s * 0.85)} {F(cy - s * 0.05)} {F(cx + side * s * 0.9)} {F(cy + s * 0.1)} {F(cx + side * s * 0.75)} {F(cy + s * 0.15)} C{F(cx + side * s * 0.6)} {F(cy + s * 0.25)} {F(cx + side * s * 0.4)} {F(cy + s * 0.2)} {F(cx + side * s * 0.15)} {F(cy + s * 0.1)} Z", "#ffffff");
        }

        static void Arrows(Pen p, double x, double y, double s, string col = "#ffffff")
        {
            for (int i = 0; i < 3; i++) p.Line($"M{F(x - i * s * 0.55)} {F(y - s * 0.3 + i * s * 0.3)} h{F(-s)}", col, 2.6f);
        }

        static void Mitt(Pen p, double cx, double cy, double s, double rot)
        {
            p.At(cx, cy, s / 20, q =>
            {
                q.Path("M-10 12 L-11 -4 C-11 -14 -3 -16 2 -12 C6 -16 12 -12 11 -6 L10 12 Z", q.Lin("#ffe6cf", "#ffc79c"));
                q.Path("M-11 -2 C-16 -4 -18 4 -11 6", "#ffd2ae");
                q.Rect(-12, 10, 24, 8, 3, "#5cc4ff");
            }, rot);
        }
    }
}
