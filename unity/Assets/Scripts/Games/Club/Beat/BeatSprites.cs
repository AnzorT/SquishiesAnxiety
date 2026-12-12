// Drop the Beat's moving pictures (2026-12-11): what the sketch tints, fades and moves every frame (the lit tiles, the
// lights, the speakers' glow, confetti...) and the squad's and the crowd's photos, as quads, each a picture drawn once
// (an art cell: BeatArt's white drawings in one atlas; or a cell of a squishy's photo sheet) placed by an affine map,
// coloured (multiplied, premultiplied: brighter than drawn allowed) and faded, drawn over what's under it or added onto
// it (the sketch's mix-blend-mode screen, over a dark club). A layer of them sits between two of the screen's pieces
// (After: the piece it's drawn over); BeatScreen draws a layer's quads in a few meshes (one per picture they come from).
// Filled again each frame into the same lists: no garbage. Pure C#.
using System;
using System.Collections.Generic;
using SquishSquad.Vector;

namespace SquishSquad.Games.Club.Beat
{
    public struct BeatQuad
    {
        /// <summary>The picture: -1 the art atlas, else a photo sheet (BeatPhotos' id).</summary>
        public int Tex;
        /// <summary>The art cell (BeatSprites.Cells' index) or the sheet's cell.</summary>
        public int Cell;
        /// <summary>The cell's own units (an art cell's box; a photo's 0..130) to screen dp.</summary>
        public Affine M;
        public float R, G, B, A;
        public bool Add;
    }

    public sealed class BeatLayer
    {
        public readonly string Name;
        /// <summary>The index of the piece it's drawn over in this frame's list (-1: under all).</summary>
        public int After = -1;
        public readonly List<BeatQuad> Quads = new List<BeatQuad>(64);
        public BeatLayer(string name) { Name = name; }
    }

    public sealed class BeatSprites
    {
        // ---- the art cells (registered once: the atlas is drawn from them as the screen opens) ----
        public readonly List<BeatArt.Cell> Cells = new List<BeatArt.Cell>();
        public int Add(BeatArt.Cell c) { Cells.Add(c); return Cells.Count - 1; }

        // ---- the atlas: each cell drawn at its own K px a unit, packed in shelves (a 2 px gutter: nothing bleeds) ----
        public int AtlasW, AtlasH;
        /// <summary>Per cell: x, y, w, h in the atlas's px (y down).</summary>
        public int[] Rects;
        public static int PxW(BeatArt.Cell c) => Math.Max(1, (int)Math.Ceiling(c.W * c.K));
        public static int PxH(BeatArt.Cell c) => Math.Max(1, (int)Math.Ceiling(c.H * c.K));
        public void Pack(int width = 2048)
        {
            int n = Cells.Count;
            Rects = new int[n * 4];
            var order = new List<int>(n); for (int i = 0; i < n; i++) order.Add(i);
            order.Sort((a, b) => PxH(Cells[b]).CompareTo(PxH(Cells[a])));
            int x = 2, y = 2, shelf = 0, wide = 0;
            foreach (var i in order)
            {
                int w = PxW(Cells[i]), h = PxH(Cells[i]);
                if (w + 4 > width) width = w + 4;
                if (x + w + 2 > width) { x = 2; y += shelf + 2; shelf = 0; }
                Rects[i * 4] = x; Rects[i * 4 + 1] = y; Rects[i * 4 + 2] = w; Rects[i * 4 + 3] = h;
                x += w + 2; shelf = Math.Max(shelf, h); wide = Math.Max(wide, x);
            }
            AtlasW = width; AtlasH = (y + shelf + 2 + 3) / 4 * 4;
        }

        public readonly List<BeatLayer> Layers = new List<BeatLayer>();
        public BeatLayer Layer(string name) { var l = new BeatLayer(name); Layers.Add(l); return l; }
        public void Clear() { foreach (var l in Layers) { l.Quads.Clear(); l.After = -1; } }

        static float Cl(double v) => v < 0 ? 0 : (float)v;

        /// <summary>An art cell at `m` (its own units to screen dp), coloured `rgb` (0..1 each, more is brighter) at `a`.</summary>
        public static void Art(BeatLayer l, int cell, Affine m, double r, double g, double b, double a, bool add = false)
        {
            if (a <= 0.003) return;
            l.Quads.Add(new BeatQuad { Tex = -1, Cell = cell, M = m, R = Cl(r), G = Cl(g), B = Cl(b), A = a > 1 ? 1 : (float)a, Add = add });
        }
        public static void Art(BeatLayer l, int cell, Affine m, Rgb c, double a, bool add = false) => Art(l, cell, m, c.R, c.G, c.B, a, add);
        /// <summary>A photo's cell (its 130 x 130 units to screen dp), its brightness `k`.</summary>
        public static void Photo(BeatLayer l, int sheet, int cell, Affine m, double k, double a = 1)
        {
            if (a <= 0.003 || sheet < 0) return;
            l.Quads.Add(new BeatQuad { Tex = sheet, Cell = cell, M = m, R = (float)k, G = (float)k, B = (float)k, A = a > 1 ? 1 : (float)a });
        }
    }

    /// <summary>A CSS colour as 0..1 channels (parsed once).</summary>
    public struct Rgb
    {
        public double R, G, B;
        public Rgb(double r, double g, double b) { R = r; G = g; B = b; }
        public static Rgb Of(string hex) { BeatArt.ParseHex(hex, out var r, out var g, out var b); return new Rgb(r / 255, g / 255, b / 255); }
        public Rgb Times(double k) => new Rgb(R * k, G * k, B * k);
        public static readonly Rgb White = new Rgb(1, 1, 1);
    }
}
