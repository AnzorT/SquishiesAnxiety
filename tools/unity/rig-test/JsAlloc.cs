// `jsalloc [move] [keys...]`: with a JSC_PROF=1 Gen (GEN=<dir> of `JSC_PROF=1 node tools/unity/rig/jsc.mjs --test --out <dir>`),
// each compiled JS function's own allocated bytes a frame while the creatures play `move` (default dance): which of the
// rig's functions makes the garbage the phone's collector stops the app for (OPTIMIZATION.md "CPU and garbage")
using System;
using System.Collections.Generic;
using System.Reflection;
using SquishSquad.Creatures.Js;

static partial class Program
{
    static int JsAlloc(string[] args)
    {
        var prof = typeof(Rt).Assembly.GetType("SquishSquad.Creatures.Js.Gen.Prof");
        if (prof == null) { Console.Error.WriteLine("jsalloc needs a JSC_PROF=1 Gen (GEN=...)"); return 2; }
        string move = args.Length > 1 ? args[1] : "dance";
        var keys = args.Length > 2 ? args[2..] : new[] { "mittens" };
        var ids = new List<int>();
        foreach (var k in keys) ids.Add(RigHost.Mount(k));
        foreach (var id in ids) if (move != "idle") RigHost.Play(id, move);
        for (int f = 0; f < 600; f++) RigHost.Frame(16);
        var bytes = (long[])prof.GetField("Bytes").GetValue(null);
        var calls = (long[])prof.GetField("Calls").GetValue(null);
        var names = (string[])prof.GetField("Names", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
        prof.GetMethod("Reset").Invoke(null, null);
        prof.GetField("Alloc").SetValue(null, true);
        prof.GetField("On").SetValue(null, true);
        int frames = 300;
        long b0 = GC.GetAllocatedBytesForCurrentThread();
        for (int f = 0; f < frames; f++) RigHost.Frame(16);
        long all = GC.GetAllocatedBytesForCurrentThread() - b0;
        prof.GetField("On").SetValue(null, false);
        long inFns = 0; foreach (var b in bytes) inFns += b;
        Console.WriteLine($"{string.Join(", ", keys)} ({move}): {all / frames / 1024.0:0} KB a frame, {inFns / frames / 1024.0:0} KB in compiled functions (own bytes)");
        var ix = new List<int>(); for (int i = 0; i < bytes.Length; i++) if (bytes[i] > 0) ix.Add(i);
        ix.Sort((a, b) => bytes[b].CompareTo(bytes[a]));
        foreach (var i in ix.GetRange(0, Math.Min(40, ix.Count)))
            Console.WriteLine($"  {bytes[i] / frames / 1024.0,7:0.0} KB  {calls[i] / (double)frames,7:0.0} calls  {bytes[i] / Math.Max(1.0, calls[i]),7:0} B/call  {names[i]}");
        foreach (var id in ids) RigHost.Unmount(id);
        return 0;
    }
}
