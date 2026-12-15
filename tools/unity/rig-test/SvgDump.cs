// `svgdump <out dir> <key[,key...]> <looks> [frames]` (2026-12-08): each creature at rest, facing you (fidgets off, `frames` frames of
// 16 ms from its mount, default 40), in each border look of the comma list `looks` (0 none ... 4, native-host.js look), as
// the compiled rig's own markup: <out dir>/<key>-look<n>.svg. The markup the Unity app draws, for stills made from the
// live rig (Frybo's round bundle of fries on his card and pictures, 2026-12-08: tools/unity/frybo-stills.mjs).
using System;
using System.IO;
using SquishSquad.Creatures.Js;

static partial class Program
{
    static int SvgDump(string[] args)
    {
        string dir = args[1];
        int frames = args.Length > 4 ? int.Parse(args[4]) : 40;
        Directory.CreateDirectory(dir);
        foreach (var key in args[2].Split(','))   // (a comma list: every creature's card picture in one run, 2026-12-08)
        foreach (var l in args[3].Split(','))
        {
            int n = int.Parse(l);
            int id = RigHost.Mount(key);
            RigHost.Native("look", (V)id, (V)n);
            RigHost.Fidgets(id, false);
            for (int f = 0; f < frames; f++) RigHost.Frame(16);
            var svg = RigHost.Svg(id);
            RigHost.Unmount(id);
            var file = Path.Combine(dir, key + "-look" + n + ".svg");
            File.WriteAllText(file, svg);
            Console.WriteLine($"{key} look {n}: {svg.Length} chars -> {file}");
        }
        return 0;
    }
}
