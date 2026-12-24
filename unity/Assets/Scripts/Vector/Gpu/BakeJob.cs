// A picture drawn once, drawn over several frames (2026-11-30): a house room's walls, the house's map, the Game Park's
// backdrop are 0.3-1 s of the A15's GPU, and drawn in one go the screen stands still for it. It's cut into tiles, each
// drawn as its own small picture (the scene's part there, what lies outside left out) and copied to its place: a px is
// drawn at the same place by the same shapes, so the picture comes out the same. Most of the time those pictures took was
// the big target's samples going to memory and back round each layer (37 ms for one on a 2758 x 1275 target, whatever was
// drawn in between): a tile's stay in the GPU's own memory (VectorRenderer.RenderBaked).
// A filtered layer that crosses a tile's edge is drawn as far past it as its blurs and offsets reach, so it's the same on both
// sides (BakePlan.Reach; with noise in the scene, a gutter round the whole tile).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace SquishSquad.Vector.Gpu
{
    /// <summary>How a scene is drawn into a target: its work (VectorRenderer.Work), its tiles (null: at once).</summary>
    public sealed class BakePlan
    {
        public double Work;
        public int Gutter; public bool Reach;
        /// <summary>Where the picture starts in the scene's px (a cropped one's).</summary>
        public int X0, Y0;
        public List<(int x, int y, int w, int h, double work)> Tiles;

        const int Inner = 448;

        /// <summary>(Any thread)</summary>
        public static BakePlan Of(SvgScene scene, int w, int h, int ox = 0, int oy = 0)
        {
            var p = new BakePlan { X0 = ox, Y0 = oy };
            var all = new Box { X0 = ox, Y0 = oy, X1 = ox + w, Y1 = oy + h };
            foreach (var n in scene.Root.Children) p.Work += VectorRenderer.Work(n, all);
            if (p.Work <= SquishSquad.App.PerfLab.SliceWork || (long)w * h < 300000) return p;
            // (noise is a whole target's texture: those scenes' tiles with a gutter round them; the others' filtered layers reach past
            //  the tile themselves, VectorRenderer)
            p.Reach = !VectorRenderer.HasNoise(scene.Root.Children);
            p.Gutter = p.Reach ? 0 : (VectorRenderer.Reach(scene.Root.Children) + 3) / 4 * 4;
            if (p.Gutter > 400) return p;   // (a blur as wide as that: no tiles)
            p.Tiles = new List<(int, int, int, int, double)>();
            int nx = Math.Max(1, (w + Inner / 3) / Inner), ny = Math.Max(1, (h + Inner / 3) / Inner);
            int tw = (w + nx - 1) / nx, th = (h + ny - 1) / ny;
            for (int y = 0; y < h; y += th)
                for (int x = 0; x < w; x += tw)
                    p.Add(scene, x, y, Math.Min(tw, w - x), Math.Min(th, h - y));
            return p;
        }

        // a tile (round 6: its quarters, as small as 112 px, were tried for the Dance Room's floor and the yard's back layer:
        // a quarter cost about what the whole tile did on the Galaxy A16, 88 tiles instead of 20, the Dance Room 6 -> 42
        // frames missed: a tile's cost there is its layers' and filters' passes, not its px; reverted)
        void Add(SvgScene scene, int x, int y, int cw, int ch)
        {
            var box = new Box { X0 = X0 + x - Gutter, Y0 = Y0 + y - Gutter, X1 = X0 + x + cw + Gutter, Y1 = Y0 + y + ch + Gutter };
            double work = 0;
            foreach (var n in scene.Root.Children) work += VectorRenderer.Work(n, box);
            // (nothing there: the target is cleared first, BakeJob)
            if (work <= 0) return;
            Tiles.Add((x, y, cw, ch, work + 150000));
        }
    }

    public sealed class BakeJob
    {
        readonly SvgScene _scene;
        readonly BakePlan _plan;
        readonly RenderTexture _to;
        readonly int _msaa;
        int _next;
        public bool Done => _next >= _plan.Tiles.Count;
        public int Tiles => _plan.Tiles.Count;

        public BakeJob(SvgScene scene, BakePlan plan, RenderTexture to, int msaa = 4) { _scene = scene; _plan = plan; _to = to; _msaa = msaa; }

        /// <summary>Draws the next tiles, about `work` of them, one at least (`vr` with the scene's Images and noise); true: the
        /// picture is in its texture.</summary>
        public bool Step(VectorRenderer vr, double work)
        {
            if (_next == 0)
            {
                var was = RenderTexture.active; RenderTexture.active = _to; GL.Clear(false, true, Color.clear); RenderTexture.active = was;
            }
            long t0 = SquishSquad.App.PerfLab.Log ? System.Diagnostics.Stopwatch.GetTimestamp() : 0; int from = _next; double asked = work;
            try { return Steps(vr, work); }
            finally
            {
                // (round 6: a step over 30 ms said, with its tiles and their work, to see what the work estimate misses)
                if (t0 != 0)
                {
                    double ms = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
                    if (ms > 30)
                    {
                        var sb = new System.Text.StringBuilder();
                        sb.Append("[Perf] bake step ").Append(ms.ToString("0")).Append(" ms: ").Append(_to.name).Append(' ').Append(_to.width).Append('x').Append(_to.height)
                          .Append(", tiles ").Append(from).Append("..").Append(_next - 1).Append(" of ").Append(_plan.Tiles.Count).Append(", slice ").Append((asked / 1e6).ToString("0.0")).Append("M:");
                        for (int i = from; i < _next && i < from + 8; i++) { var t = _plan.Tiles[i]; sb.Append(' ').Append(t.w).Append('x').Append(t.h).Append(' ').Append((t.work / 1e6).ToString("0.0")).Append('M'); }
                        Debug.Log(sb.ToString());
                    }
                }
            }
        }

        bool Steps(VectorRenderer vr, double work)
        {
            while (!Done)
            {
                var t = _plan.Tiles[_next++];
                int x0 = Math.Max(0, t.x - _plan.Gutter), y0 = Math.Max(0, t.y - _plan.Gutter);
                int x1 = Math.Min(_to.width, t.x + t.w + _plan.Gutter), y1 = Math.Min(_to.height, t.y + t.h + _plan.Gutter);
                var tile = RenderTexture.GetTemporary(x1 - x0, y1 - y0, 0, RenderTextureFormat.ARGB32);
                vr.RenderBaked(_scene, tile, _msaa, _plan.X0 + x0, _plan.Y0 + y0, true, _plan.Reach);
                // (scene px y down, a texture's rows from the bottom)
                Graphics.CopyTexture(tile, 0, 0, t.x - x0, (y1 - y0) - (t.y - y0) - t.h, t.w, t.h, _to, 0, 0, t.x, _to.height - t.y - t.h);
                RenderTexture.ReleaseTemporary(tile);
                work -= t.work;
                if (work <= 0) break;
            }
            return Done;
        }

        /// <summary>Given up before it was done.</summary>
        public void Drop() => _next = _plan.Tiles.Count;
    }
}
