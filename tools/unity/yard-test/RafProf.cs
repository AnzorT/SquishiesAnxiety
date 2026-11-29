// `rafprof [game] [frames]`: in play, each requestAnimationFrame / setTimeout callback of a step (RigHost.Frame), timed
// and grouped by the compiled script it's in and its name: which of the yard game's loop, the creatures' rigs and the
// rest makes a step cost what it does (the A15: Ping-Pong's step ~34 ms, Basketball's ~6, 2026-11-28)
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;

static partial class Program
{
    static int RafProf(string game, int frames)
    {
        if (!YardJs.Open(game, "mittens")) { Console.Error.WriteLine("no game " + game); return 1; }
        for (int i = 0; i < 60; i++) RigHost.Frame(16);
        YardJs.Click("play");
        for (int i = 0; i < 120; i++) RigHost.Frame(16);
        var ms = new Dictionary<string, double>(); var calls = new Dictionary<string, int>();
        string Key(V cb)
        {
            if (!(cb.O is JsFunction f)) return "?";
            var m = f.Fn.Method; var t = m.DeclaringType; while (t != null && t.DeclaringType != null) t = t.DeclaringType;
            return (t != null ? t.Name : "?") + " " + (string.IsNullOrEmpty(f.Name) ? "(anon)" : f.Name);
        }
        V Wrap(V cb)
        {
            string k = Key(cb);
            return Rt.Fn((V self, int n, V a, V b, V c, V d, V[] rest) =>
            {
                long t0 = Stopwatch.GetTimestamp();
                try { return Rt.Call(cb, self, a, b, c); }
                finally
                {
                    double e = (Stopwatch.GetTimestamp() - t0) * 1000.0 / Stopwatch.Frequency;
                    ms[k] = (ms.TryGetValue(k, out var x) ? x : 0) + e; calls[k] = (calls.TryGetValue(k, out var y) ? y : 0) + 1;
                }
            }, 1, "w", false);
        }
        var raf0 = Rt.G("requestAnimationFrame"); var st0 = Rt.G("setTimeout");
        Rt.GSet("requestAnimationFrame", Rt.Fn((V self, int n, V a, V b, V c, V d, V[] rest) => Rt.Call(raf0, V.Undef, Wrap(a)), 1, "requestAnimationFrame", false));
        Rt.GSet("setTimeout", Rt.Fn((V self, int n, V a, V b, V c, V d, V[] rest) => Rt.Call(st0, V.Undef, Wrap(a), b), 2, "setTimeout", false));
        for (int i = 0; i < 30; i++) RigHost.Frame(16);   // (the callbacks re-arm wrapped)
        ms.Clear(); calls.Clear();
        int exc = 0; var excs = new Dictionary<string, int>();
        EventHandler<System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs> h = (o, e) => { exc++; var k = e.Exception.GetType().Name + ": " + e.Exception.Message; excs[k] = (excs.TryGetValue(k, out var c) ? c : 0) + 1; };
        AppDomain.CurrentDomain.FirstChanceException += h;
        long gc0 = GC.GetAllocatedBytesForCurrentThread();
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < frames; i++) RigHost.Frame(16);
        double total = sw.Elapsed.TotalMilliseconds / frames;
        long alloc = GC.GetAllocatedBytesForCurrentThread() - gc0;
        AppDomain.CurrentDomain.FirstChanceException -= h;
        Console.WriteLine($"  exceptions: {exc / (double)frames:0.00} a step; allocated {alloc / frames / 1024.0:0} KB a step");
        foreach (var kv in excs.OrderByDescending(x => x.Value).Take(6)) Console.WriteLine($"    x{kv.Value}  {kv.Key}");
        // (nested: a wrapped callback calling another's isn't nested here: rAF callbacks run one after another)
        Console.WriteLine($"  {game}: a step {total:0.000} ms");
        foreach (var kv in ms.OrderByDescending(x => x.Value)) Console.WriteLine($"    {kv.Value / frames,8:0.000} ms  x{calls[kv.Key] / (double)frames:0.0}  {kv.Key}");
        Rt.GSet("requestAnimationFrame", raf0); Rt.GSet("setTimeout", st0);
        return 0;
    }
}
