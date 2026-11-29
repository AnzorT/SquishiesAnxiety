// `heap [game]`: the managed heap after the realm's boot, after a yard game opens and after it has played a while
// (GC.GetTotalMemory after a full collection): what the phone's collector walks on every collection
using System;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;

static partial class Program
{
    static int Heap(string game)
    {
        long M() => GC.GetTotalMemory(true) / (1024 * 1024);
        Console.WriteLine($"  after boot: {M()} MB");
        if (!YardJs.Open(game, "mittens")) return 1;
        for (int i = 0; i < 60; i++) RigHost.Frame(16);
        Console.WriteLine($"  {game} open: {M()} MB");
        YardJs.Click("play");
        for (int i = 0; i < 300; i++) RigHost.Frame(16);
        Console.WriteLine($"  {game} after 300 frames: {M()} MB");
        return 0;
    }
}

static partial class Program
{
    // `bootheap`: the realm's scripts run one by one as RigHost.Boot does, the managed heap after each: which hold it
    static int BootHeap()
    {
        return SquishSquad.Creatures.Js.RigThread.Run(() =>
        {
            long last = GC.GetTotalMemory(true);
            var rows = new System.Collections.Generic.List<(string, long)>();
            foreach (var (name, run) in SquishSquad.Creatures.Js.Gen.Scripts.All)
            {
                try { run(); } catch (Exception e) { Console.WriteLine($"  ({name}: {e.Message})"); }
                SquishSquad.Creatures.Js.Rt.RunMicrotasks();
                if (name == "live-host.js")
                {
                    var live = SquishSquad.Creatures.Js.Rt.G("__live");
                    var rf = SquishSquad.Creatures.Js.Rt.Fn((s, n, a, b, c, d, r) => { var f = System.IO.Path.Combine(Work, SquishSquad.Creatures.Js.Rt.ToStr(a)); return System.IO.File.Exists(f) ? (SquishSquad.Creatures.Js.V)System.IO.File.ReadAllText(f) : SquishSquad.Creatures.Js.V.Null; }, 1, "readFile", false);
                    SquishSquad.Creatures.Js.Rt.Invoke(live, "install", rf);
                }
                long now = GC.GetTotalMemory(true); rows.Add((name, now - last)); last = now;
            }
            rows.Sort((a, b) => b.Item2.CompareTo(a.Item2));
            foreach (var (n, d) in rows.GetRange(0, Math.Min(15, rows.Count))) Console.WriteLine($"  {d / 1048576.0,7:0.0} MB  {n}");
            Console.WriteLine($"  total {last / 1048576.0:0} MB");
            return 0;
        });
    }
}
