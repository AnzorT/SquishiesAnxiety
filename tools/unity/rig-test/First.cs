// `first [key] [frames]`: the steps right after the boot (the launch: the phone's first one was 1.2-1.4 s, 2026-12-19),
// each one's time and bytes; with a JSC_PROF=1 Gen (-p:GEN=...) the second step's functions (the timers the boot left) by their own time too
using System;
using System.Diagnostics;
using SquishSquad.Creatures.Js;

static partial class Program
{
    static int First(string[] args)
    {
        string key = args.Length > 1 ? args[1] : "mittens"; int n = args.Length > 2 ? int.Parse(args[2]) : 6;
        void Time(string what, Action a)
        {
            long b0 = GC.GetAllocatedBytesForCurrentThread(); var sw = Stopwatch.StartNew(); a();
            Console.WriteLine($"  {what}: {sw.Elapsed.TotalMilliseconds:0.0} ms, {(GC.GetAllocatedBytesForCurrentThread() - b0) / 1024.0 / 1024:0.0} MB");
        }
        int id = -1;
        if (key != "none") Time("mount " + key, () => id = RigHost.Mount(key));
        var prof = typeof(Rt).Assembly.GetType("SquishSquad.Creatures.Js.Gen.Prof");
        prof?.GetField("On")?.SetValue(null, true);
        for (int f = 0; f < n; f++)
        {
            Time("step " + (f + 1), () => RigHost.Frame(16));
            if (f == 1 && prof != null) { Console.WriteLine(prof.GetMethod("Dump").Invoke(null, new object[] { 40, 1 })); }
        }
        return 0;
    }
}
