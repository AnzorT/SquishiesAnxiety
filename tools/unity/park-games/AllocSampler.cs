using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
// (alloc) the runtime's allocation ticks (one every ~100 KB) by type: what makes the garbage
sealed class AllocSampler : EventListener
{
    public readonly Dictionary<string, int> ByType = new Dictionary<string, int>();
    public bool On;
    protected override void OnEventSourceCreated(EventSource s)
    {
        if (s.Name == "Microsoft-Windows-DotNETRuntime") EnableEvents(s, EventLevel.Verbose, (EventKeywords)0x1);
    }
    protected override void OnEventWritten(EventWrittenEventArgs e)
    {
        if (!On || e.EventName == null || !e.EventName.StartsWith("GCAllocationTick")) return;
        int i = e.PayloadNames.IndexOf("TypeName");
        var t = i >= 0 ? e.Payload[i] as string : "?";
        lock (ByType) ByType[t] = ByType.TryGetValue(t, out var n) ? n + 1 : 1;
    }
    public void Print() { lock (ByType) foreach (var kv in ByType.OrderByDescending(k => k.Value).Take(8)) Console.WriteLine($"    {kv.Value,4} {kv.Key}"); ByType.Clear(); }
}
