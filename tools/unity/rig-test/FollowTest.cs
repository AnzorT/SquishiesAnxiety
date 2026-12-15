// `follow <out dir> <key> [follow 0|1]` (2026-12-15, Squish 2D: the squish follows the hand): a finger held on the creature's
// head, then slid down to its belly and on to its left side, as the 2D game sends it (CreatureTouch: pointerdown / pointermove
// in the 0-100 box); with `follow` on (native-host.js follow, rive-rig.js I.follow) each spot's hold move should take over
// and no drag-spin start. Prints the states the rig went into and writes frames as <out dir>/<key>-f<frame>.svg.
using System;
using System.IO;
using SquishSquad.Creatures.Js;

static partial class Program
{
    static int Follow(string[] args)
    {
        string dir = args[1], key = args[2];
        bool on = args.Length <= 3 || args[3] != "0";
        Directory.CreateDirectory(dir);
        int id = RigHost.Mount(key);
        RigHost.Fidgets(id, false);
        RigHost.Native("follow", (V)id, (V)on);
        for (int f = 0; f < 30; f++) RigHost.Frame(16);
        RigHost.Events(id);
        // the path: head (50, 24) held 0.6 s, then down to the belly (50, 80) over 0.5 s, held, then left to the side (24, 72)
        (double x, double y) At(int f)
        {
            if (f < 40) return (50, 24);
            if (f < 70) { double u = (f - 40) / 30.0; return (50, 24 + 56 * u); }
            if (f < 120) return (50, 80);
            if (f < 140) { double u = (f - 120) / 20.0; return (50 - 26 * u, 80 - 8 * u); }
            return (24, 72);
        }
        RigHost.Native("pointer", (V)id, (V)"pointerdown", (V)50.0, (V)24.0);
        for (int f = 0; f < 200; f++)
        {
            var (x, y) = At(f);
            if (f > 0 && At(f - 1) != (x, y)) RigHost.Native("pointer", (V)id, (V)"pointermove", (V)x, (V)y);
            RigHost.Frame(16);
            foreach (var e in RigHost.Events(id)) Console.WriteLine($"frame {f} ({x:0}, {y:0}): {e}");
            if (f % 20 == 19) File.WriteAllText(Path.Combine(dir, $"{key}-f{f + 1:000}.svg"), RigHost.Svg(id));
        }
        RigHost.Native("pointer", (V)id, (V)"pointerup", (V)24.0, (V)72.0);
        for (int f = 0; f < 40; f++) { RigHost.Frame(16); foreach (var e in RigHost.Events(id)) Console.WriteLine($"after up {f}: {e}"); }
        RigHost.Unmount(id);
        return 0;
    }
}
