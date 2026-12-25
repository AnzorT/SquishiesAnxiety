// `layerscan <svg file> <w> <h>`: a picture's layers as VectorRenderer would make them (SvgScene.Compile after the house's
// PatternExpand): each LayerNode's box on the target (a share of it), its filter / mask / clip / opacity, its fills; a
// layer whose box is 60 % of the target or more gets a whole-target multisampled texture on the phone
// and (2026-12-19) what each of BakePlan's 448 px tiles draws: fills, layers with a target of their own, filters; when only
// the content's boxes are asked, and when the clips above it are too (VectorRenderer.ClipBox, PerfLab clipbox)
using System;
using System.Collections.Generic;
using System.IO;
using SquishSquad.House;
using SquishSquad.Vector;

static class LayerScan
{
    public static int Run(string file, double w, double h)
    {
        var root = SvgMarkup.Parse(File.ReadAllText(file));
        PatternExpand.Expand(root);
        var scene = SvgScene.Compile(root, w, h);
        int n = 0, big = 0;
        void Walk(List<RenderNode> nodes, int depth)
        {
            foreach (var x in nodes)
            {
                if (!(x is LayerNode l)) continue;
                var b = SquishSquad.Vector.Box.Empty; BoxOf(l.Children, ref b);
                double share = b.IsEmpty ? 0 : Math.Max(0, Math.Min(b.X1, w) - Math.Max(b.X0, 0)) * Math.Max(0, Math.Min(b.Y1, h) - Math.Max(b.Y0, 0)) / (w * h);
                int fills = 0; Count(l.Children, ref fills);
                bool inPlace = l.Mask == null && l.Filter == null && !l.Additive;
                n++; if (share >= 0.6 && !inPlace) big++;
                Console.WriteLine($"{new string(' ', depth * 2)}layer: box {share * 100:0}% of the target, {fills} fills, filter {(l.Filter != null ? "yes" : "no")}, mask {(l.Mask != null ? "yes" : "no")}, clip {(l.Clip != null ? "yes" : "no")}, opacity {l.Opacity:0.##}");
                Walk(l.Children, depth + 1);
            }
        }
        Walk(scene.Root.Children, 0);
        Console.WriteLine($"{n} layers; {big} of them (not in place) over 60 % of the target");
        int nx = Math.Max(1, ((int)w + 149) / 448), ny = Math.Max(1, ((int)h + 149) / 448);
        double tw = Math.Ceiling(w / nx), th = Math.Ceiling(h / ny);
        foreach (bool clips in new[] { false, true })
        {
            int fa = 0, la = 0, ga = 0, most = 0; double pa = 0;
            for (int y = 0; y < ny; y++) for (int x = 0; x < nx; x++)
            {
                int f = 0, ls = 0, g = 0; double px = 0;
                Tile(scene.Root.Children, new SquishSquad.Vector.Box { X0 = x * tw, Y0 = y * th, X1 = (x + 1) * tw, Y1 = (y + 1) * th }, clips, ref f, ref ls, ref g, ref px);
                fa += f; la += ls; ga += g; pa += px; most = Math.Max(most, ls);
            }
            Console.WriteLine($"{nx * ny} tiles, {(clips ? "clips asked" : "content only")}: {fa} fills, {la} layers of their own ({most} in the most), {ga} filters, {pa / 1e6:0.0} M px of layers and filters");
        }
        return 0;
    }
    static bool Own(LayerNode l) { if (l.Mask != null || l.Filter != null || l.Additive || l.Opacity < 0.999f) return true; foreach (var c in l.Children) if (c is LayerNode k && Own(k)) return true; return false; }
    static bool Hits(SquishSquad.Vector.Box b, SquishSquad.Vector.Box t) => !b.IsEmpty && b.X0 < t.X1 && b.X1 > t.X0 && b.Y0 < t.Y1 && b.Y1 > t.Y0;
    static SquishSquad.Vector.Box And(SquishSquad.Vector.Box a, SquishSquad.Vector.Box b) => new SquishSquad.Vector.Box { X0 = Math.Max(a.X0, b.X0), Y0 = Math.Max(a.Y0, b.Y0), X1 = Math.Min(a.X1, b.X1), Y1 = Math.Min(a.Y1, b.Y1) };
    static void Tile(List<RenderNode> nodes, SquishSquad.Vector.Box t, bool clips, ref int f, ref int ls, ref int g, ref double px)
    {
        foreach (var x in nodes)
        {
            if (x is FillNode fl) { if (Hits(fl.Shape.Bounds, t)) f++; continue; }
            if (!(x is LayerNode l)) continue;
            var b = SquishSquad.Vector.Box.Empty; BoxOf(l.Children, ref b);
            var v = t;
            if (clips && l.Clip != null) { var c = SquishSquad.Vector.Box.Empty; foreach (var s in l.Clip) c.Add(s.Bounds); v = And(t, c); }
            if (v.IsEmpty || !Hits(b, v)) continue;
            if (Own(l)) { ls++; var a = And(b, v); px += a.W * a.H; if (l.Filter != null) { g++; px += a.W * a.H; } }
            Tile(l.Children, v, clips, ref f, ref ls, ref g, ref px);
        }
    }
    static void BoxOf(List<RenderNode> nodes, ref SquishSquad.Vector.Box b) { foreach (var x in nodes) { if (x is FillNode f) b.Add(f.Shape.Bounds); else if (x is LayerNode l) BoxOf(l.Children, ref b); } }
    static void Count(List<RenderNode> nodes, ref int c) { foreach (var x in nodes) { if (x is FillNode) c++; else if (x is LayerNode l) Count(l.Children, ref c); } }
}
