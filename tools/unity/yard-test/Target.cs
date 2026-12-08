// dotnet run ... -- tgtime: Hoop Shot v6's target (yg-hoop.js: a ring sliding across the hoop, green while a tap would score; each frame
// the throw a tap would make is simulated while it's within 0.5 m of the hoop's middle) - the realm's frame with the target held over the
// hoop (that throw simulated every frame: the most it costs), held 0.59 m off (not simulated) and as it slides; 300 frames each, in play,
// the hoop still and then moving. Also the old aiming's cost to compare: a pull held (the whole 3.2 s flight simulated every frame).
using System;
using System.Collections.Generic;
using System.Diagnostics;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;

static partial class Program
{
    static int TgTime()
    {
        if (!YardJs.Open("hoop", "mittens")) return 1;
        for (int i = 0; i < 60; i++) RigHost.Frame(16);
        YardJs.Click("play");
        for (int i = 0; i < 300; i++) RigHost.Frame(16);   // (warm: the JIT's tiers)
        var inst = Rt.Get(Rt.Get(Rt.G("YardGames"), "_cur"), "inst");
        bool has = !Rt.Get(inst, "_tgAt").IsNullish;
        void Row(string what, Action each)
        {
            for (int i = 0; i < 30; i++) { each(); RigHost.Frame(16); }
            var ms = new List<double>(); var sw = new Stopwatch();
            for (int i = 0; i < 300; i++) { each(); sw.Restart(); RigHost.Frame(16); ms.Add(sw.Elapsed.TotalMilliseconds); }
            ms.Sort(); double sum = 0; foreach (var m in ms) sum += m;
            Console.WriteLine($"  {what}: mean {sum / ms.Count:0.000} ms, median {ms[ms.Count / 2]:0.000}, p95 {ms[(int)(ms.Count * 0.95)]:0.000}");
        }
        for (int moving = 0; moving < 2; moving++)
        {
            Console.WriteLine(moving == 0 ? " hoop still" : " hoop moving");
            if (has)
            {
                Row("target sliding", () => { });
                Row("target 0.59 m off", () => Rt.Invoke(inst, "_tgAt", (V)0.59));
                Row("target over the hoop", () => Rt.Invoke(inst, "_tgAt", (V)0.0));
                Row("target 0.59 m off", () => Rt.Invoke(inst, "_tgAt", (V)0.59));
                Row("target sliding", () => { });
            }
            else
            {
                Row("idle", () => { });
                Row("a pull held (old aiming)", () => Rt.Invoke(inst, "_aim", (V)0.5, (V)0.0));
                Row("idle", () => { });
            }
            var M = Rt.Get(inst, "_M"); Rt.Set(M, "t1", (V)(Rt.ToNum(Rt.Invoke(inst, "_now")) - 3000));
            for (int i = 0; i < 30; i++) RigHost.Frame(16);
        }
        return 0;
    }
}
