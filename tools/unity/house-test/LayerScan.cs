// `layerscan <svg file> <w> <h>`: a picture's layers as VectorRenderer would make them (SvgScene.Compile after the house's
// PatternExpand): each LayerNode's box on the target (a share of it), its filter / mask / clip / opacity, its fills; a
// layer whose box is 60 % of the target or more gets a whole-target multisampled texture on the phone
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
        return 0;
    }
    static void BoxOf(List<RenderNode> nodes, ref SquishSquad.Vector.Box b) { foreach (var x in nodes) { if (x is FillNode f) b.Add(f.Shape.Bounds); else if (x is LayerNode l) BoxOf(l.Children, ref b); } }
    static void Count(List<RenderNode> nodes, ref int c) { foreach (var x in nodes) { if (x is FillNode) c++; else if (x is LayerNode l) Count(l.Children, ref c); } }
}
