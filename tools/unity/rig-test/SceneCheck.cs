// `scenecheck [frames] [keys...]`: a creature frame's scene made with a pool lent (as CreatureView makes it, the pool's
// objects made again in place frame after frame: Vector/Geometry.cs Vec2Pool) is the same, node for node and point for
// point, as the scene made fresh: nothing of an earlier frame left in a pooled object
using System;
using System.Collections.Generic;
using SquishSquad.Creatures;
using SquishSquad.Creatures.Js;
using SquishSquad.Vector;
using Shape = SquishSquad.Vector.Shape;
using Box = SquishSquad.Vector.Box;

static partial class Program
{
    static int SceneCheck(string[] args)
    {
        int frames = args.Length > 1 ? int.Parse(args[1]) : 300;
        var keys = args.Length > 2 ? args[2..] : new[] { "mittens", "lumi", "biscuit", "poppy", "fries", "duchess", "waffles" };
        var moves = new[] { "dance", "wave", "idle", "squish", "spin" };
        var ids = new List<int>(); var trees = new List<RigTree>();
        foreach (var k in keys) { ids.Add(RigHost.Mount(k)); trees.Add(new RigTree()); }
        var pools = new[] { new Vec2Pool(), new Vec2Pool() };   // (two, alternating, as a view's two frame sets)
        int bad = 0; long nodes = 0, points = 0;
        for (int f = 0; f < frames; f++)
        {
            if (f % 60 == 0) for (int i = 0; i < ids.Count; i++) { var mv = moves[(f / 60 + i) % moves.Length]; if (mv != "idle") try { RigHost.Play(ids[i], mv); } catch (Exception) { } }
            RigHost.Frame(16);
            var pool = pools[f % 2];
            pool.Recycle();
            for (int i = 0; i < ids.Count; i++)
            {
                var tree = trees[i].Build(RigHost.SvgElement(ids[i]));
                if (tree == null) continue;
                SvgScene a;
                using (Vec2Pool.Lend(pool)) a = SvgScene.Compile(tree, 300, 300, Affine.Translate(75, 75));
                var b = SvgScene.Compile(tree, 300, 300, Affine.Translate(75, 75));
                string where = Same(a.Root, b.Root, ref nodes, ref points);
                if (where != null) { bad++; if (bad <= 5) Console.WriteLine($"  frame {f} {keys[i]}: {where}"); }
            }
        }
        Console.WriteLine($"scenecheck: {frames} frames x {ids.Count} creatures, {nodes} nodes, {points} points compared; {bad} differ");
        return bad == 0 ? 0 : 4;
    }

    static string Same(RenderNode x, RenderNode y, ref long nodes, ref long points)
    {
        nodes++;
        if (x is FillNode f && y is FillNode g)
        {
            if (f.Opacity != g.Opacity || f.Additive != g.Additive || !Eq(f.UserBox, g.UserBox) || !Eq(f.UserToPx, g.UserToPx)) return "fill node fields";
            var pw = SamePaint(f.Paint, g.Paint); if (pw != null) return pw;
            var sw = SameShape(f.Shape, g.Shape, ref points); return sw;
        }
        if (x is LayerNode l && y is LayerNode m)
        {
            if (l.Opacity != m.Opacity || l.Additive != m.Additive || !Eq(l.MaskRegionPx, m.MaskRegionPx) || l.Filter != m.Filter || !Eq(l.UserToPx, m.UserToPx) || !Eq(l.UserBox, m.UserBox) || l.Name != m.Name) return "layer fields " + l.Name + " / " + m.Name;
            if ((l.Clip == null) != (m.Clip == null)) return "clip";
            if (l.Clip != null) { if (l.Clip.Count != m.Clip.Count) return "clip count"; for (int i = 0; i < l.Clip.Count; i++) { var w = SameShape(l.Clip[i], m.Clip[i], ref points); if (w != null) return "clip " + w; } }
            if ((l.Mask == null) != (m.Mask == null)) return "mask";
            if (l.Mask != null) { var w = Same(l.Mask, m.Mask, ref nodes, ref points); if (w != null) return "mask " + w; }
            if (l.Children.Count != m.Children.Count) return $"layer {l.Name} children {l.Children.Count} / {m.Children.Count}";
            for (int i = 0; i < l.Children.Count; i++) { var w = Same(l.Children[i], m.Children[i], ref nodes, ref points); if (w != null) return l.Name + " > " + w; }
            return null;
        }
        return "node kinds";
    }
    static string SamePaint(Paint a, Paint b)
    {
        if (a.Kind != b.Kind || !a.Color.Equals(b.Color) || a.BoundingBoxUnits != b.BoundingBoxUnits || !Eq(a.GradientTransform, b.GradientTransform) || a.Spread != b.Spread || a.Image != b.Image || !Eq(a.UserToImage, b.UserToImage)) return "paint fields";
        if (a.X1 != b.X1 || a.Y1 != b.Y1 || a.X2 != b.X2 || a.Y2 != b.Y2 || a.Cx != b.Cx || a.Cy != b.Cy || a.R != b.R || a.Fx != b.Fx || a.Fy != b.Fy) return "paint geometry";
        if (a.Stops.Count != b.Stops.Count) return "stops";
        for (int i = 0; i < a.Stops.Count; i++) if (a.Stops[i].offset != b.Stops[i].offset || !a.Stops[i].color.Equals(b.Stops[i].color)) return "stop";
        return null;
    }
    static string SameShape(Shape a, Shape b, ref long points)
    {
        if (a.Rule != b.Rule || a.Polygons.Count != b.Polygons.Count) return $"shape {a.Rule}/{b.Rule} polygons {a.Polygons.Count}/{b.Polygons.Count}";
        if (!Eq(a.Bounds, b.Bounds)) return "bounds";
        for (int i = 0; i < a.Polygons.Count; i++)
        {
            var p = a.Polygons[i]; var q = b.Polygons[i];
            if (p.Count != q.Count) return "polygon size";
            for (int j = 0; j < p.Count; j++) { points++; if (p[j].X != q[j].X || p[j].Y != q[j].Y) return "point"; }
        }
        return null;
    }
    static bool Eq(Box a, Box b) => a.X0 == b.X0 && a.Y0 == b.Y0 && a.X1 == b.X1 && a.Y1 == b.Y1;
    static bool Eq(Affine a, Affine b) => a.A == b.A && a.B == b.B && a.C == b.C && a.D == b.D && a.E == b.E && a.F == b.F;
}
