// `crshapes [game] [pxPerUnit]`: in play, each creature on the stage: its box (stage units), its tree's size, and what
// making its shapes costs (SvgScene.Compile at the size the A15 draws it, ~2.6 px a stage unit): the per-creature work
// of CreatureView's shape threads, game by game
using System;
using System.Diagnostics;
using SquishSquad.Creatures;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;
using SquishSquad.Vector;

static partial class Program
{
    static int CrShapes(string game, double pxPerUnit)
    {
        if (!YardJs.Open(game, "mittens")) { Console.Error.WriteLine("no game " + game); return 1; }
        for (int i = 0; i < 60; i++) RigHost.Frame(16);
        YardJs.Click("play");
        for (int i = 0; i < 150; i++) RigHost.Frame(16);
        foreach (var el in YardJs.Stage())
        {
            if (!YardJs.Has(el, "yg-crl")) continue;
            foreach (var h in YardJs.Children(el))
            {
                var b = YardJs.Box(h);
                double S = 780 * b[2] / 100; int size = Math.Max(16, (int)Math.Round(S * pxPerUnit));
                var svg = Dom.FirstSvg(h); if (svg.IsNullish) continue;
                var ring = new RigTreeRing();
                var sw = Stopwatch.StartNew(); SvgNode tree = null; for (int r = 0; r < 20; r++) tree = ring.Next().Build(svg); double tb = sw.Elapsed.TotalMilliseconds / 20;
                int pad = (int)Math.Round(size * 0.25);
                var outer = Affine.Translate(pad, pad);
                SvgScene sc = null; sw.Restart(); for (int r = 0; r < 20; r++) sc = SvgScene.Compile(tree, size, size, outer); double cm = sw.Elapsed.TotalMilliseconds / 20;
                int fills = 0, layers = 0, pts = 0; Count(sc.Root.Children, ref fills, ref layers, ref pts);
                Console.WriteLine($"  {game} creature: box {S:0} units -> {size} px; tree {tb:0.00} ms; shapes {cm:0.00} ms: {fills} fills, {layers} layers, {pts} points; hidden {b[8]}{b[9]}");
            }
        }
        return 0;
    }
    static void Count(System.Collections.Generic.List<RenderNode> ns, ref int fills, ref int layers, ref int pts)
    {
        foreach (var n in ns)
        {
            if (n is FillNode f) { fills++; if (f.Shape != null) foreach (var c in f.Shape.Polygons) pts += c.Count; }
            else if (n is LayerNode l) { layers++; Count(l.Children, ref fills, ref layers, ref pts); if (l.Mask != null) Count(l.Mask.Children, ref fills, ref layers, ref pts); }
        }
    }
}
