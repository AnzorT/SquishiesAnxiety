// `partloop [game] [part]` (2026-12-19, round 6): one part of a frame (hud | ui | layers) run alone 2000 times in play, the
// runtime's allocation ticks by type meanwhile (nothing else allocating: the types are that part's)
using System;
using System.Linq;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;
using SquishSquad.Games.Yard.View;

static partial class Program
{
    static int PartLoop(string game, string part)
    {
        SquishSquad.Ui.UiFont.ReadJson = n => System.IO.File.ReadAllText(Res("Fonts/" + n + ".json"));
        SquishSquad.Ui.UiFont.ParseJson = j => System.Text.Json.JsonSerializer.Deserialize<SquishSquad.Ui.UiFontData>(j, new System.Text.Json.JsonSerializerOptions { IncludeFields = true });
        if (!YardJs.Open(game, "mittens")) return 1;
        for (int i = 0; i < 60; i++) RigHost.Frame(16);
        YardJs.Click("play");
        for (int i = 0; i < 120; i++) RigHost.Frame(16);
        var gm = new YardGameModel(832, 384); var keep = new DomKeep();
        var u = YardJs.Ui();
        Action a = part switch
        {
            "hud" => () => { foreach (var d in gm.Draw(u, 1000)) { } },
            "ui" => () => YardJs.Ui(),
            _ => () => { int f = 0; foreach (var el in YardJs.Stage()) if (YardJs.Tag(el) == "svg" && !YardJs.Has(el, "yg-cam")) { foreach (var c in YardJs.Children(el)) keep.Markup(c, f); YardJs.Layer(el); } },
        };
        for (int i = 0; i < 50; i++) a();
        using var l = new AllocListener();
        System.Threading.Thread.Sleep(300);
        l.On = true;
        long b0 = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 2000; i++) a();
        long b = GC.GetAllocatedBytesForCurrentThread() - b0;
        System.Threading.Thread.Sleep(1500);
        l.On = false;
        long sum; lock (l.ByType) sum = l.ByType.Values.Sum();
        Console.WriteLine($"  {game} {part}: {b / 2000 / 1024.0:0.0} KB a call");
        lock (l.ByType) foreach (var kv in l.ByType.OrderByDescending(x => x.Value).Take(16)) Console.WriteLine($"    {100.0 * kv.Value / Math.Max(1, sum),5:0.0}%  {kv.Key}");
        return 0;
    }
}
