// Where everything of a Squish Sort level goes (src/sort/Container.js geometry / sizes / slotCenter / slotAt and
// src/sort/Game.js trayGeo / trayGeoWide / trayCenter), in dp, the play area's top-left at 0, 0. The same numbers the
// app works out, so the game hits the rects it draws.
// Since 2026-12-08 (the user: "the fridge's door looks like a piece of paper ... i also want the fridge door to be part
// of the game"): each door is a slab with a thickness, turning about the back of its hinge edge (DoorPoint), and its
// bins are spots: numbered after the shelves' (rows x cols), door by door, top bin first (DoorSpot).
using System;

namespace SquishSquad.Games.Sort
{
    public sealed class ContainerGeo
    {
        public float S, W, H, Top, Up, Bottom, Crisper, BodyW, BodyH, Feet, Dw, Persp, Deg, Bx, By, Ix, Iy;
        public int Rows, Cols;
        /// <summary>The doors (1 or 2), the bins on each; a door's thickness and its bins' depth (dp).</summary>
        public int Doors = 1, Bins;
        public float T, Bd;
        /// <summary>The door bins as spots (Geometry: with the doors open, where a squishy stands in each and what a
        /// finger hits), numbered from Shelf on.</summary>
        public DoorSpot[] DoorSpots = new DoorSpot[0];
        public int Shelf => Rows * Cols;
        public int Spots => Rows * Cols + DoorSpots.Length;
        public bool IsDoor(int spot) => spot >= Rows * Cols && spot < Rows * Cols + DoorSpots.Length;
        public DoorSpot Door(int spot) => DoorSpots[spot - Rows * Cols];
    }

    /// <summary>A bin on a door: in the door's box (u across, v down, dp) its ends, floor, the top of its front lip and
    /// the top of its back; with the door open at rest (the play area's dp) where a squishy's feet stand, how big it's
    /// drawn there (the perspective's and the bin's), the box a finger hits and its middle.</summary>
    public sealed class DoorSpot
    {
        public int Door, Bin;
        public float U0, U1, Floor, LipTop, Top, Pitch;
        public float Ax, Ay, Scale, K, LipW, Cx, Cy, X0, Y0, X1, Y1;
    }

    public sealed class TrayGeo
    {
        public float Cell, Tw, Th, Tx, Ty;
        public int PerRow, Rows;
        public bool Wide;
    }

    public static class SortGeometry
    {
        public const float RING = 3, BORDER = 3, WALL = 8, SHELF = 8, LIP = 7;
        public const float INSET = RING + BORDER + WALL;
        // (2026-12-08: up to 120°, from 106°, so an open door's inside and bins face the player more; less where there's no room)
        static readonly float[] DEGS = { 120, 116, 112, 108, 106, 102, 98, 94, 90 };

        public static float FeetOf(string kind) => kind switch
        {
            "nubs" => 7, "legs" => 16, "casters" => 16, "tapered" => 14, "balls" => 12, "buns" => 11, "bracket" => 10, _ => 0,
        };

        // ---- a door in 3D ----------------------------------------------------------------------------------------------
        /// <summary>A door's thickness: an eighth of its width or so.</summary>
        public static float DoorThick(float dw) => Math.Max(6, Math.Min(24, JsRound(dw * 0.12)));
        /// <summary>How far its bins stand out of its inside.</summary>
        public static float BinDepth(float dw) => Math.Max(5, Math.Min(15, JsRound(dw * 0.085)));

        /// <summary>A point of a door on screen, before its place (DoorView.Post): the door `dw` x `dh`, `t` thick, `u` across
        /// its box from the left, `v` down, `w` deep from its front face (its inside at `t`, a bin's lip past it), turned
        /// `deg` (CSS's rotateY: the door's hinge side `sign`, -1 left, 1 right, times the opening) about the back of its
        /// hinge edge, seen with CSS's perspective `p` about its box's middle. Shut (deg 0) its front face is exactly its box;
        /// with t 0 this is Container.js's Door. Also the depth (toward the eye) and the perspective's scale there.</summary>
        public static (double x, double y, double z, double k) DoorPoint(double dw, double dh, double t, double sign, double p, double deg, double u, double v, double w)
        {
            double a = deg * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a);
            double x1 = u - dw / 2 - sign * dw / 2, zc = t - w;
            double xr = x1 * c + zc * s, z = -x1 * s + zc * c - t;
            double k = p / (p - z);
            return ((xr + sign * dw / 2) * k + dw / 2, (v - dh / 2) * k + dh / 2, z, k);
        }

        /// <summary>Whether a face of the door with the outward normal (nx, nz) (in the shut door's x, toward-the-eye z) at
        /// (u, v, w) faces the eye now: a > 0 dot.</summary>
        public static double Facing(double dw, double dh, double t, double sign, double p, double deg, double u, double v, double w, double nx, double nz)
        {
            double a = deg * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a);
            double x1 = u - dw / 2 - sign * dw / 2, zc = t - w;
            double X = x1 * c + zc * s + sign * dw / 2, Y = v - dh / 2, Z = -x1 * s + zc * c - t;
            double rx = nx * c + nz * s, rz = -nx * s + nz * c;
            return rx * (0 - X) + rz * (p - Z) + 0 * Y;
        }

        // how far a door `dw` wide and `t` thick, opened `deg` with perspective `p`, reaches past its hinge on screen (its
        // free edge's corners, front and back)
        static double Reach(double dw, double t, double deg, double p)
        {
            double a = DoorPoint(dw, 100, t, -1, p, -deg, dw, 50, 0).x, b = DoorPoint(dw, 100, t, -1, p, -deg, dw, 50, t).x;
            return -Math.Min(a, b);
        }

        static float PerspOf(float dw) => Math.Max(900, JsRound(dw * 5));
        public static float JsRound(double v) => (float)Math.Floor(v + 0.5);

        public static ContainerGeo Sizes(SortModel m, int rows, int cols, float S)
        {
            float W = S * cols, H = rows * (S + SHELF);
            float top = JsRound(m.TopA + m.TopB * S), bottom = JsRound(m.BottomA + m.BottomB * S);
            float crisper = m.Crisper ? JsRound(S * 0.4 + 8) : 0;
            float bodyW = W + 2 * INSET;
            float bodyH = 2 * (RING + BORDER) + LIP + top + H + crisper + bottom;
            float dw = m.Doors == 1 ? W : W / 2;
            float up = m.TopKeep.HasValue ? top - m.TopKeep.Value : 0;
            return new ContainerGeo
            {
                S = S, W = W, H = H, Rows = rows, Cols = cols, Top = top, Up = up, Bottom = bottom, Crisper = crisper, BodyW = bodyW, BodyH = bodyH, Feet = FeetOf(m.FeetKind), Dw = dw, Persp = PerspOf(dw), Deg = DEGS[0],
                Doors = m.Doors, Bins = Levels.BinsPerDoor(rows), T = DoorThick(dw), Bd = BinDepth(dw),
            };
        }

        /// <summary>Container.js geometry: a `rows` x `cols` `m` in a `w` x `h` area, `trayH` left at the bottom (and its
        /// door spots, the doors open). `band` (2026-12-12: the top HUD's, SortArt.TopBand): the shelves start under it;
        /// the body's top may run under it, and a fridge too tall for that gets smaller spots (down to 24 dp).</summary>
        public static ContainerGeo Geometry(float w, float h, int rows, int cols, SortModel m, float trayH, float maxS = 96, float band = 0)
        {
            var z = Fit(w, h, rows, cols, m, trayH, maxS, 30);
            if (band <= 0) return z;
            while (true)
            {
                float minBy = band - (RING + BORDER + z.Top);
                if (z.By >= minBy) return z;
                if (minBy + z.BodyH + z.Feet <= h - 2 || z.S <= 24)
                {
                    z.By = minBy;
                    z.Iy = z.By + RING + BORDER + z.Top;
                    // (the door spots stand where the doors are: placed again with the body)
                    z.DoorSpots = DoorSpotsOf(z, m);
                    return z;
                }
                z = Fit(w, h, rows, cols, m, trayH, z.S - 1, 24);
            }
        }

        static ContainerGeo Fit(float w, float h, int rows, int cols, SortModel m, float trayH, float maxS, int minS)
        {
            float availH = h - trayH - 10;
            float perS = rows + m.TopB + m.BottomB + (m.Crisper ? 0.4f : 0);
            float fixedH = 2 * (RING + BORDER) + LIP + m.TopA + m.BottomA + (m.Crisper ? 8 : 0) + rows * SHELF + FeetOf(m.FeetKind);
            // (JS doubles: w * share, then floor)
            double s = Math.Min(Math.Min(((double)w * m.Share - 2 * INSET) / cols, ((double)availH - fixedH) / perS), maxS);
            float S = (float)Math.Max(minS, Math.Floor(s));
            var z = Sizes(m, rows, cols, S);
            float room = m.Doors == 1 ? w - z.BodyW - 8 : (w - z.BodyW) / 2 - 2;
            float deg = DEGS[DEGS.Length - 1];
            foreach (var d in DEGS) if (Reach(z.Dw, z.T, d, z.Persp) - INSET <= room) { deg = d; break; }
            double over = Math.Max(0, Reach(z.Dw, z.T, deg, z.Persp) - INSET);
            double shift = m.Doors == 1 ? (m.Hinge == "right" ? -over / 2 : over / 2) : 0;
            z.Deg = deg;
            z.Bx = JsRound((w - z.BodyW) / 2.0 + shift);
            z.By = Math.Max(4, JsRound((availH - (z.BodyH + z.Feet)) / 2.0) + 2);
            z.Ix = z.Bx + INSET;
            z.Iy = z.By + RING + BORDER + z.Top;
            z.DoorSpots = DoorSpotsOf(z, m);
            return z;
        }

        // ---- the doors' boxes and bins -----------------------------------------------------------------------------------
        /// <summary>Where the doors are in the body: (x, y) of door `i`, its width, the doors' height, its hinge.</summary>
        public static (float x, float y, float w, float h, string hinge) DoorBox(SortModel m, ContainerGeo g, int i)
        {
            float x0 = INSET, y0 = RING + BORDER + g.Top - g.Up, dh = g.H + g.Crisper + g.Up;
            if (m.Doors == 1) return (x0, y0, g.W, dh, m.Hinge);
            return (x0 + (i == 0 ? 0 : g.W / 2), y0, g.W / 2, dh, i == 0 ? "left" : "right");
        }

        /// <summary>The rubber gasket and the liner's rim round a door's inside (dp).</summary>
        public static float DoorRim(float dw) => Math.Max(5, Math.Min(11, JsRound(dw * 0.07)));

        /// <summary>Door `i`'s bins, top first, in its box: their ends, floors, lips and backs (no screen places yet).</summary>
        public static DoorSpot[] BinsOf(ContainerGeo g, float dw, float dh, int door)
        {
            int n = Math.Max(0, g.Bins);
            var list = new DoorSpot[n];
            float rim = DoorRim(dw);
            float top = rim + 4, bottom = dh - rim - 4;
            float pitch = (bottom - top) / Math.Max(1, n);
            // (a low clear lip: a squishy's face shows over it)
            float lipH = Math.Max(6, Math.Min(pitch * 0.24f, g.S * 0.2f));
            for (int k = 0; k < n; k++)
            {
                float floor = top + pitch * (k + 0.86f);
                list[k] = new DoorSpot
                {
                    Door = door, Bin = k, U0 = rim + 3, U1 = dw - rim - 3, Floor = floor, LipTop = floor - lipH,
                    Top = floor - Math.Min(pitch * 0.8f, g.S * 0.46f), Pitch = pitch,
                };
            }
            return list;
        }

        /// <summary>The door spots with the doors open at rest (the level's opening, no shake): where each squishy stands
        /// and how big, and what a finger hits (the bin and the squishy in it, padded).</summary>
        static DoorSpot[] DoorSpotsOf(ContainerGeo g, SortModel m)
        {
            int n = g.Doors * Math.Max(0, g.Bins);
            var all = new DoorSpot[n];
            float P = JsRound(g.S * 0.8);
            int j = 0;
            for (int i = 0; i < g.Doors; i++)
            {
                var (dx, dy, dw, dh, hinge) = DoorBox(m, g, i);
                double sign = hinge == "left" ? -1 : 1, deg = sign * g.Deg;
                double ox = g.Bx + dx, oy = g.By + dy;
                foreach (var b in BinsOf(g, dw, dh, i))
                {
                    double uc = (b.U0 + b.U1) / 2, wa = g.T + g.Bd * 0.55;
                    var a = DoorPoint(dw, dh, g.T, sign, g.Persp, deg, uc, b.Floor, wa);
                    var l0 = DoorPoint(dw, dh, g.T, sign, g.Persp, deg, b.U0, b.Floor, g.T + g.Bd);
                    var l1 = DoorPoint(dw, dh, g.T, sign, g.Persp, deg, b.U1, b.Floor, g.T + g.Bd);
                    double lipW = Math.Abs(l1.x - l0.x);
                    // as big as the perspective makes it there, but no wider than the bin's lip nor taller than its room
                    double s = Math.Min(Math.Min(a.k, 1.15), Math.Min(lipW * 1.04 / P, (b.Pitch - 4) * a.k / P));
                    b.Ax = (float)(ox + a.x); b.Ay = (float)(oy + a.y); b.Scale = (float)s; b.K = (float)a.k; b.LipW = (float)lipW;
                    // the box a finger hits: the bin (its back and its lip) and the squishy standing in it
                    double x0 = b.Ax - P * s / 2, x1 = b.Ax + P * s / 2, y0 = b.Ay - P * s, y1 = b.Ay + 4;
                    foreach (var (u, v, w) in new[] { (b.U0, b.Top, g.T), (b.U1, b.Top, g.T), (b.U0, b.Floor + 2, g.T + g.Bd), (b.U1, b.Floor + 2, g.T + g.Bd) })
                    {
                        var q = DoorPoint(dw, dh, g.T, sign, g.Persp, deg, u, v, w);
                        x0 = Math.Min(x0, ox + q.x); x1 = Math.Max(x1, ox + q.x); y0 = Math.Min(y0, oy + q.y); y1 = Math.Max(y1, oy + q.y);
                    }
                    const double pad = 5;
                    b.X0 = (float)(x0 - pad); b.X1 = (float)(x1 + pad); b.Y0 = (float)(y0 - pad); b.Y1 = (float)(y1 + pad);
                    b.Cx = b.Ax; b.Cy = (float)(b.Ay - P * s / 2);
                    all[j++] = b;
                }
            }
            return all;
        }

        /// <summary>A spot's middle: a shelf spot's, or a door bin's (the squishy standing in it, the doors open).</summary>
        public static (float x, float y) SlotCenter(ContainerGeo g, int i)
        {
            if (g.IsDoor(i)) { var d = g.Door(i); return (d.Cx, d.Cy); }
            return (g.Ix + (i % g.Cols) * g.S + g.S / 2, g.Iy + (i / g.Cols) * (g.S + SHELF) + g.S / 2);
        }

        /// <summary>The slot under a point inside (a shelf's, else a door bin's, the doors open), or -1.</summary>
        public static int SlotAt(ContainerGeo g, float x, float y)
        {
            const float pad = 12;
            if (!(x < g.Ix - pad || x > g.Ix + g.W + pad || y < g.Iy - pad || y > g.Iy + g.H + pad))
            {
                int c = Math.Max(0, Math.Min(g.Cols - 1, (int)Math.Floor((x - g.Ix) / g.S)));
                int r = Math.Max(0, Math.Min(g.Rows - 1, (int)Math.Floor((y - g.Iy) / (g.S + SHELF))));
                return r * g.Cols + c;
            }
            return DoorSpotAt(g, x, y);
        }

        /// <summary>The door spot under a point (the doors open), or -1: the nearest of those whose box it's in.</summary>
        public static int DoorSpotAt(ContainerGeo g, float x, float y)
        {
            int best = -1; float bd = float.MaxValue;
            for (int j = 0; j < g.DoorSpots.Length; j++)
            {
                var d = g.DoorSpots[j];
                if (x < d.X0 || x > d.X1 || y < d.Y0 || y > d.Y1) continue;
                float dd = (x - d.Cx) * (x - d.Cx) + (y - d.Cy) * (y - d.Cy);
                if (dd < bd) { bd = dd; best = g.Shelf + j; }
            }
            return best;
        }

        // the tray: one row up to 6, else two (upright)
        public static TrayGeo Tray(float w, float h, int cap)
        {
            int perRow = cap > 6 ? (int)Math.Ceiling(cap / 2.0) : Math.Max(cap, 4);
            int rows = cap > 6 ? 2 : 1;
            float cell = (float)Math.Floor(Math.Min(58, (w - 48) / perRow));
            float tw = perRow * cell + 24, th = rows * cell + 26;
            return new TrayGeo { Cell = cell, PerRow = perRow, Rows = rows, Tw = tw, Th = th, Tx = JsRound((w - tw) / 2), Ty = h - th - 6 };
        }

        // landscape: a column at the right of the play area, one or two spots across
        public static TrayGeo TrayWide(float w, float h, int cap)
        {
            int perRow = cap > 4 ? 2 : 1;
            int rows = (int)Math.Ceiling(cap / (double)perRow);
            float cell = (float)Math.Floor(Math.Min(58, (h - 44) / rows));
            float tw = perRow * cell + 24, th = rows * cell + 26;
            return new TrayGeo { Cell = cell, PerRow = perRow, Rows = rows, Tw = tw, Th = th, Tx = w - tw - 10, Ty = JsRound((h - th) / 2), Wide = true };
        }

        public static (float x, float y) TrayCenter(TrayGeo tg, int j) => (tg.Tx + 12 + (j % tg.PerRow) * tg.Cell + tg.Cell / 2, tg.Ty + 15 + (j / tg.PerRow) * tg.Cell + tg.Cell / 2);
    }
}
