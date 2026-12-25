// `layers [move] [keys...]` (2026-12-07): every roster creature (or these) playing `move` for 240 frames (4 s), each frame's
// scene compiled as Unity compiles it (SvgScene, the opacity fold on): the layers a frame, mean and worst. A layer is a
// render target of its own on the phone's GPU (OPTIMIZATION.md "Layers cost a target each"), so a rig change that adds masks,
// group opacity or filters shows here before it reaches the A15. RIG_LOOK=0..4 draws the creatures in that border look (the
// game's config/roster look: 3). Compare two compiled rigs: run it on a build of each (-p:GEN=<dir>).
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using SquishSquad.Creatures;
using SquishSquad.Creatures.Js;
using SquishSquad.Vector;

static partial class Program
{
    static int LayerCount(string[] args)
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
        var look = Environment.GetEnvironmentVariable("RIG_LOOK");
        if (look != null) RigLooks.Set(int.Parse(look), null);
        // LAYERS_AT=N: also each creature's layers at frame N, by why each one is a layer (mask / opacity / filter / clip)
        int listAt = int.TryParse(Environment.GetEnvironmentVariable("LAYERS_AT"), out var la0) ? la0 : -1;
        var tree = new RigTree();
        long all = 0; int frames = 0;
        var rows = new List<(string key, double mean, int worst)>();
        foreach (var k in keys)
        {
            int id;
            try { id = RigHost.Mount(k); } catch (Exception e) { Console.Error.WriteLine(k + ": " + e.Message); continue; }
            for (int f = 0; f < 3; f++) RigHost.Frame(16);
            try { if (move != "idle") RigHost.Play(id, move); } catch (Exception) { }
            long sum = 0; int n = 0, worst = 0;
            for (int f = 0; f < 240; f++)
            {
                RigHost.Frame(16);
                var t = tree.Build(RigHost.SvgElement(id));
                if (t == null) continue;
                var sc = SvgScene.Compile(t, 300, 300, Affine.Translate(75, 75));
                int la = Layers(sc.Root.Children);
                if (f == listAt) { var names = new List<string>(); LayerNames(sc.Root.Children, names, ""); Console.WriteLine($"{k} frame {f}: " + string.Join(", ", names)); }
                sum += la; n++; worst = Math.Max(worst, la);
            }
            RigHost.Unmount(id);
            for (int f = 0; f < 5; f++) RigHost.Frame(16);
            if (n == 0) continue;
            rows.Add((k, sum / (double)n, worst)); all += sum; frames += n;
        }
        foreach (var r in rows) Console.WriteLine($"{r.key,-16} {r.mean,6:0.00} layers a frame (worst {r.worst})");
        Console.WriteLine($"layers {move}: {rows.Count} creatures, {(frames > 0 ? all / (double)frames : 0):0.00} layers a frame on average");
        return 0;
    }

    static void LayerNames(List<RenderNode> nodes, List<string> into, string pre)
    {
        foreach (var x in nodes) if (x is LayerNode l)
        {
            var why = (l.Mask != null ? "mask " : "") + (l.Filter != null ? "filter " : "") + (l.Opacity < 1 ? $"opacity {l.Opacity:0.##} " : "") + (l.Clip != null ? "clip " : "") + (l.Additive ? "plus " : "");
            into.Add(pre + l.Name + " (" + why.Trim() + ")");
            LayerNames(l.Children, into, pre + "  ");
        }
    }
}
