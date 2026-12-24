// `readalloc [game] [frames]` (2026-12-19, round 6): in play, the garbage of each part of a frame as YardScreen makes it on
// the phone, after the realm's step: the step itself, sfx + closed, the ui read (YardJs.Ui), the stage's layers read child
// by child (DomKeep, as LayerRuns), the layers' styles (YardJs.Layer), the creature boxes, the creatures' trees (RigTree,
// as CreatureView's HostRig) and the HUD (YardGameModel.Draw). Bytes a frame, this thread (everything here runs on it).
using System;
using System.Collections.Generic;
using System.Linq;
using SquishSquad.Creatures;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;
using SquishSquad.Games.Yard.View;

static partial class Program
{
    static int ReadAlloc(string game, int frames)
    {
        SquishSquad.Ui.UiFont.ReadJson = n => System.IO.File.ReadAllText(Res("Fonts/" + n + ".json"));
        SquishSquad.Ui.UiFont.ParseJson = j => System.Text.Json.JsonSerializer.Deserialize<SquishSquad.Ui.UiFontData>(j, new System.Text.Json.JsonSerializerOptions { IncludeFields = true });
        if (!YardJs.Open(game, "mittens")) return 1;
        for (int i = 0; i < 60; i++) RigHost.Frame(16);
        YardJs.Click("play");
        for (int i = 0; i < 120; i++) RigHost.Frame(16);
        var keep = new DomKeep(); var kidsBuf = new List<V>();
        var rings = new Dictionary<object, RigTreeRing>();
        var gm = new YardGameModel(832, 384);
        var parts = new Dictionary<string, long>();
        var types = new AllocListener();
        string[] order = { "step", "sfx+closed", "ui json (js)", "ui", "stage list", "layers' markup", "layer styles", "creature boxes", "creature trees", "hud" };
        foreach (var k in order) parts[k] = 0;
        void Add(string k, long b0) => parts[k] += GC.GetAllocatedBytesForCurrentThread() - b0;
        string only = Environment.GetEnvironmentVariable("ONLY");   // (one part's types: ONLY=ui)
        bool qlog = Environment.GetEnvironmentVariable("QLOG") == "1";
        bool perLayer = Environment.GetEnvironmentVariable("LAYERS") == "1";   // (each layer's markup garbage: LAYERS=1)
        var perL = new Dictionary<string, long>();
        for (int f = 0; f < frames; f++)
        {
            if (qlog) Rt.Set(Rt.GlobalV, "__qlog", f < 2 ? V.True : V.False);
            long b = GC.GetAllocatedBytesForCurrentThread();
            types.On = only == "step"; RigHost.Frame(16); types.On = false; Add("step", b);
            b = GC.GetAllocatedBytesForCurrentThread(); YardJs.Sfx(); var cl = YardJs.Closed; Add("sfx+closed", b);
            b = GC.GetAllocatedBytesForCurrentThread(); YardJs.UiJson(); Add("ui json (js)", b);
            b = GC.GetAllocatedBytesForCurrentThread(); types.On = only == "ui"; var u = YardJs.Ui(); types.On = false; Add("ui", b);
            b = GC.GetAllocatedBytesForCurrentThread(); var stage = YardJs.Stage(); Add("stage list", b);
            for (int i = 0; i < stage.Count; i++)
            {
                var el = stage[i];
                b = GC.GetAllocatedBytesForCurrentThread();
                types.On = only == "layers";
                string tag = YardJs.Tag(el);
                if (tag == "svg" && !YardJs.Has(el, "yg-cam"))
                {
                    var cs = YardJs.Children(el, kidsBuf);
                    for (int k = 0; k < cs.Count; k++) keep.Markup(cs[k], f);
                    types.On = false; Add("layers' markup", b);
                    if (perLayer) { string lk = i + " " + YardJs.Class(el) + " (" + cs.Count + " children)"; perL.TryGetValue(lk, out long was); perL[lk] = was + GC.GetAllocatedBytesForCurrentThread() - b; }
                    b = GC.GetAllocatedBytesForCurrentThread(); YardJs.Layer(el); Add("layer styles", b);
                    continue;
                }
                types.On = false; Add("layers' markup", b);
                if (!YardJs.Has(el, "yg-crl")) continue;
                b = GC.GetAllocatedBytesForCurrentThread();
                var hosts = YardJs.Children(el);
                var boxes = new List<double[]>();
                foreach (var h in hosts) boxes.Add(YardJs.Box(h));
                Add("creature boxes", b);
                b = GC.GetAllocatedBytesForCurrentThread();
                types.On = only == "trees";
                foreach (var h in hosts)
                {
                    if (!rings.TryGetValue(h.O, out var r)) rings[h.O] = r = new RigTreeRing();
                    var svg = Dom.FirstSvg(h); if (!svg.IsNullish) r.Next().Build(svg);
                }
                types.On = false; Add("creature trees", b);
            }
            b = GC.GetAllocatedBytesForCurrentThread(); types.On = only == "hud"; foreach (var d in gm.Draw(u, f * 16.0)) { } types.On = false; Add("hud", b);
        }
        long sum = parts.Values.Sum();
        Console.WriteLine($"  {game}: {sum / frames / 1024.0:0.0} KB a frame on this thread, by part:");
        foreach (var k in order) Console.WriteLine($"    {parts[k] / frames / 1024.0,7:0.0} KB  {k}");
        foreach (var kv in perL.OrderByDescending(x => x.Value)) Console.WriteLine($"    {kv.Value / frames / 1024.0,7:0.0} KB  layer {kv.Key}");
        if (only != null)
        {
            System.Threading.Thread.Sleep(500);
            long tsum; lock (types.ByType) tsum = types.ByType.Values.Sum();
            Console.WriteLine($"  {only}'s types (allocation ticks):");
            lock (types.ByType) foreach (var kv in types.ByType.OrderByDescending(x => x.Value).Take(14)) Console.WriteLine($"    {100.0 * kv.Value / Math.Max(1, tsum),5:0.0}%  {kv.Key}");
        }
        types.Dispose();
        return 0;
    }
}
