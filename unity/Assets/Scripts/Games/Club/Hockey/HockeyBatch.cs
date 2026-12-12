// Air Hockey's lights in one draw (2026-12-11, OPTIMIZATION.md "an effect with many moving things is pieces, not one
// whole-screen picture redrawn each frame"): the arena's ~150-400 glows a frame (the rail LEDs, the goal's, the marquee's
// bulbs, the string lights, the soft washes, the fireflies, Tutti's beams, arcs and candies, the confetti) are quads of
// one small atlas (Resources/Club/Hockey/atlas.png: white glows tinted by the quad's colour, a few sprites as drawn),
// written into fixed arrays every frame (nothing allocated) and drawn by HockeyScreen as one mesh each (Sprites/Default,
// as the club's fog: House/View/HouseClubView). Each batch sits between the screen's pieces: At = how many of the
// frame's pieces are under it. Off Unity, the harness draws the same quads as SVG images.
// Pure C#.
using System;

namespace SquishSquad.Games.Club.Hockey
{
    public sealed class HockeyBatch
    {
        public const int Max = 640;
        public const int AtlasW = 1024, AtlasH = 512;
        /// <summary>Per vertex (4 a quad, in order top-left, top-right, bottom-right, bottom-left): x, y (screen dp), u, v
        /// (atlas px), and r, g, b, a (0..255).</summary>
        public readonly float[] Xy = new float[Max * 8], Uv = new float[Max * 8];
        public readonly byte[] Rgba = new byte[Max * 16];
        public int N;
        /// <summary>How many of the frame's pieces are drawn under it.</summary>
        public int At;
        public string Name;
        public HockeyBatch(string name) { Name = name; }

        public void Clear() => N = 0;

        // the stage -> screen map (the play's camera): x' = Ox + x K, y' = Oy + y K
        public double K = 1, Ox, Oy;

        /// <summary>A sprite (atlas cell) over the stage box x, y, w, h, tinted rgb at alpha a (0..1).</summary>
        public void Quad(int[] cell, double x, double y, double w, double h, byte[] rgb, double a)
        {
            if (a <= 0.004 || N >= Max) return;
            int v = N * 8;
            float x0 = (float)(Ox + x * K), y0 = (float)(Oy + y * K), x1 = (float)(Ox + (x + w) * K), y1 = (float)(Oy + (y + h) * K);
            Xy[v] = x0; Xy[v + 1] = y0; Xy[v + 2] = x1; Xy[v + 3] = y0; Xy[v + 4] = x1; Xy[v + 5] = y1; Xy[v + 6] = x0; Xy[v + 7] = y1;
            Cell(cell, v); Col(rgb, a);
        }

        /// <summary>A sprite over the box (bx, by, bw, bh) in a frame turned `rad` about stage (cx, cy).</summary>
        public void Turned(int[] cell, double cx, double cy, double rad, double bx, double by, double bw, double bh, byte[] rgb, double a)
        {
            if (a <= 0.004 || N >= Max) return;
            int v = N * 8;
            double c = Math.Cos(rad), s = Math.Sin(rad);
            void P(int i, double x, double y) { Xy[v + i] = (float)(Ox + (cx + x * c - y * s) * K); Xy[v + i + 1] = (float)(Oy + (cy + x * s + y * c) * K); }
            P(0, bx, by); P(2, bx + bw, by); P(4, bx + bw, by + bh); P(6, bx, by + bh);
            Cell(cell, v); Col(rgb, a);
        }

        /// <summary>A quad with its own four corners (stage px) and a colour at each (the rainbow rails' slices).</summary>
        public void Four(int[] cell, double x0, double y0, double x1, double y1, double x2, double y2, double x3, double y3, byte[] c0, byte[] c1, byte[] c2, byte[] c3, double a)
        {
            if (a <= 0.004 || N >= Max) return;
            int v = N * 8;
            Xy[v] = (float)(Ox + x0 * K); Xy[v + 1] = (float)(Oy + y0 * K); Xy[v + 2] = (float)(Ox + x1 * K); Xy[v + 3] = (float)(Oy + y1 * K);
            Xy[v + 4] = (float)(Ox + x2 * K); Xy[v + 5] = (float)(Oy + y2 * K); Xy[v + 6] = (float)(Ox + x3 * K); Xy[v + 7] = (float)(Oy + y3 * K);
            Uv[v] = cell[0]; Uv[v + 1] = cell[1]; Uv[v + 2] = cell[0] + cell[2]; Uv[v + 3] = cell[1]; Uv[v + 4] = cell[0] + cell[2]; Uv[v + 5] = cell[1] + cell[3]; Uv[v + 6] = cell[0]; Uv[v + 7] = cell[1] + cell[3];
            int o = N * 16; byte al = (byte)Math.Round(Math.Min(1, a) * 255);
            Put(o, c0, al); Put(o + 4, c1, al); Put(o + 8, c2, al); Put(o + 12, c3, al);
            N++;
        }

        void Cell(int[] cell, int v)
        {
            float u0 = cell[0], v0 = cell[1], u1 = cell[0] + cell[2], v1 = cell[1] + cell[3];
            Uv[v] = u0; Uv[v + 1] = v0; Uv[v + 2] = u1; Uv[v + 3] = v0; Uv[v + 4] = u1; Uv[v + 5] = v1; Uv[v + 6] = u0; Uv[v + 7] = v1;
        }
        void Col(byte[] rgb, double a)
        {
            int o = N * 16; byte al = (byte)Math.Round(Math.Min(1, a) * 255);
            for (int i = 0; i < 4; i++) Put(o + i * 4, rgb, al);
            N++;
        }
        void Put(int o, byte[] c, byte a) { Rgba[o] = c[0]; Rgba[o + 1] = c[1]; Rgba[o + 2] = c[2]; Rgba[o + 3] = a; }

        public static readonly byte[] White = { 255, 255, 255 };
    }
}
