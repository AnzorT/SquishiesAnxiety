// `allocfn [move] [keys...]` (round 6; with a JSC_PROF=1 Gen, -p:GEN=...): over the roster (or the keys), each creature alone
// playing `move`, the compiled functions that make the garbage: own bytes a frame, summed over the creatures, and in how
// many of them
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using SquishSquad.Creatures.Js;

static partial class Program
{
    static int AllocFn(string[] args)
    {
        var prof = typeof(Rt).Assembly.GetType("SquishSquad.Creatures.Js.Gen.Prof");
        if (prof == null) { Console.Error.WriteLine("not a JSC_PROF=1 build"); return 2; }
        string move = args.Length > 1 ? args[1] : "dance";
        var keys = args.Length > 2 ? args[2..] : RosterKeys();
        prof.GetField("Alloc").SetValue(null, true);
        var bytes = (long[])prof.GetField("Bytes").GetValue(null); var calls = (long[])prof.GetField("Calls").GetValue(null);
        var names = (string[])prof.GetField("Names", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public).GetValue(null);
        var sum = new double[bytes.Length]; var n = new double[bytes.Length]; var inHow = new int[bytes.Length]; double all = 0;
        foreach (var k in keys)
        {
            int id = RigHost.Mount(k); RigHost.Play(id, move);
            for (int f = 0; f < 120; f++) RigHost.Frame(16);
            prof.GetMethod("Reset").Invoke(null, null); prof.GetField("On").SetValue(null, true);
            for (int f = 0; f < 120; f++) RigHost.Frame(16);
            prof.GetField("On").SetValue(null, false);
            for (int i = 0; i < bytes.Length; i++) if (bytes[i] > 0) { sum[i] += bytes[i] / 120.0; n[i] += calls[i] / 120.0; all += bytes[i] / 120.0; if (bytes[i] / 120.0 > 1024) inHow[i]++; }
            RigHost.Unmount(id);
        }
        Console.WriteLine($"{keys.Length} creatures ({move}): {all / 1024 / keys.Length:0} KB a frame each on average; own KB a frame summed, calls, bytes a call, creatures:");
        foreach (var i in Enumerable.Range(0, bytes.Length).OrderByDescending(i => sum[i]).Take(70)) Console.WriteLine($"  {sum[i] / 1024,8:0}  {100 * sum[i] / all,4:0.0}%  {n[i],7:0}  {sum[i] / Math.Max(1e-9, n[i]),7:0}  {inHow[i],4}  {names[i]}");
        return 0;
    }
}
