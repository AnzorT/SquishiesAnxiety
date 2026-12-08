// `foldrig [move] [keys...]` (2026-12-05): every roster creature (or these) playing `move` for 120 frames, each frame's
// scene compiled with SvgScene.FoldOpacity off and on: the layers each makes, and every 10th frame whose layers differ
// drawn both ways by the reference rasteriser (4 x 4 samples a px) and compared (0..255 a channel, premultiplied).
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using SquishSquad.Creatures;
using SquishSquad.Creatures.Js;
using SquishSquad.Vector;

static partial class Program
{
    static int FoldRig(string[] args)
    {
        string move = args.Length > 1 ? args[1] : "dance";
        string[] keys;
        if (args.Length > 2) keys = args[2..];
        else
        {
            var roster = File.ReadAllText(Path.Combine(Directory.GetCurrentDirectory(), "../../../webgame/test/out/unity-webgame/app/roster.js"));
            var m = Regex.Match(roster, @"__SQUISH_ROSTER_KEYS = \[([^\]]*)\]");
            var l = new List<string>(); foreach (Match k in Regex.Matches(m.Groups[1].Value, "\"([^\"]+)\"")) l.Add(k.Groups[1].Value);
            keys = l.ToArray();
        }
        int bad = 0, drawn = 0, worstAll = 0; long layersOff = 0, layersOn = 0;
        var tree = new RigTree();
        foreach (var k in keys)
        {
            int id;
            try { id = RigHost.Mount(k); } catch (Exception e) { Console.Error.WriteLine(k + ": " + e.Message); continue; }
            try { if (move != "idle") RigHost.Play(id, move); } catch (Exception) { }
            long off = 0, on = 0; int changed = 0, worst = 0;
            for (int f = 0; f < 120; f++)
            {
                RigHost.Frame(16);
                var t = tree.Build(RigHost.SvgElement(id));
                if (t == null) continue;
                SvgScene.FoldOpacity = false; var a = SvgScene.Compile(t, 300, 300, Affine.Translate(75, 75));
                SvgScene.FoldOpacity = true; var b = SvgScene.Compile(t, 300, 300, Affine.Translate(75, 75));
                int la = Layers(a.Root.Children), lb = Layers(b.Root.Children);
                off += la; on += lb;
                if (la == lb) continue;
                changed++;
                if (changed % 10 != 1) continue;
                var ra = ReferenceRaster.Render(a, 300, 300, 4).P; var rb = ReferenceRaster.Render(b, 300, 300, 4).P;
                drawn++;
                for (int i = 0; i < ra.Length; i++) worst = Math.Max(worst, (int)Math.Round(Math.Abs(ra[i] - rb[i]) * 255));
            }
            RigHost.Unmount(id);
            for (int f = 0; f < 5; f++) RigHost.Frame(16);
            layersOff += off; layersOn += on; worstAll = Math.Max(worstAll, worst);
            if (worst > 8) bad++;
            if (off != on) Console.WriteLine($"{k}: layers a frame {off / 120.0:0.#} -> {on / 120.0:0.#}, {changed} frames changed, worst px {worst}");
        }
        Console.WriteLine($"foldrig {move}: {keys.Length} creatures, layers {layersOff} -> {layersOn}, {drawn} frames drawn both ways, worst px {worstAll}; {bad} off by more than 8");
        return bad == 0 ? 0 : 5;
    }

    static int Layers(List<RenderNode> nodes)
    {
        int n = 0;
        foreach (var x in nodes) if (x is LayerNode l) n += 1 + Layers(l.Children);
        return n;
    }
}
