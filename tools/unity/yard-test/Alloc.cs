// `alloc [game] [frames]`: in play, what a step allocates, by type (the runtime's allocation ticks: one every ~100 KB,
// with the type that crossed it): what the phone's collector is handed each frame
using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;

sealed class AllocListener : EventListener
{
    public readonly Dictionary<string, long> ByType = new Dictionary<string, long>();
    public bool On;
    protected override void OnEventSourceCreated(EventSource s)
    {
        if (s.Name == "Microsoft-Windows-DotNETRuntime") EnableEvents(s, EventLevel.Verbose, (EventKeywords)0x1);
    }
    protected override void OnEventWritten(EventWrittenEventArgs e)
    {
        if (!On || e.EventName == null || !e.EventName.StartsWith("GCAllocationTick")) return;
        int i = e.PayloadNames.IndexOf("TypeName"); int a = e.PayloadNames.IndexOf("AllocationAmount64");
        string t = i >= 0 ? e.Payload[i] as string : "?"; long amt = a >= 0 ? Convert.ToInt64(e.Payload[a]) : 100000;
        lock (ByType) ByType[t] = (ByType.TryGetValue(t, out var x) ? x : 0) + amt;
    }
}

static partial class Program
{
    static int AllocProf(string game, int frames)
    {
        if (!YardJs.Open(game, "mittens")) return 1;
        for (int i = 0; i < 60; i++) RigHost.Frame(16);
        YardJs.Click("play");
        for (int i = 0; i < 120; i++) RigHost.Frame(16);
        using var l = new AllocListener();
        l.On = true;
        long b0 = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < frames; i++) RigHost.Frame(16);
        long b = GC.GetAllocatedBytesForCurrentThread() - b0;
        l.On = false;
        System.Threading.Thread.Sleep(500);
        long sum; lock (l.ByType) sum = l.ByType.Values.Sum();
        Console.WriteLine($"  {game}: {b / frames / 1024.0:0} KB a step");
        lock (l.ByType) foreach (var kv in l.ByType.OrderByDescending(x => x.Value).Take(14)) Console.WriteLine($"    {100.0 * kv.Value / Math.Max(1, sum),5:0.0}%  {kv.Key}");
        return 0;
    }
}
