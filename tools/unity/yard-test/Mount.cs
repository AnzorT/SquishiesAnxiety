// `mount [keys...]`: a creature's rig mounted (RigHost.Mount) and unmounted, timed: first and repeated
using System;
using System.Diagnostics;
using SquishSquad.Creatures.Js;

static partial class Program
{
    static int MountTime(string[] keys)
    {
        foreach (var k in keys)
        {
            var sw = Stopwatch.StartNew(); var id = RigHost.Mount(k); double first = sw.Elapsed.TotalMilliseconds;
            RigHost.Frame(16); RigHost.Unmount(id);
            sw.Restart(); for (int i = 0; i < 5; i++) { var j = RigHost.Mount(k); RigHost.Unmount(j); } double again = sw.Elapsed.TotalMilliseconds / 5;
            Console.WriteLine($"  {k}: first mount {first:0.0} ms, then {again:0.0} ms each");
        }
        return 0;
    }
}
