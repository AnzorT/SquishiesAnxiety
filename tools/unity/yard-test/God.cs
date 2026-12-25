// dotnet run ... -- god [game ...]: with Developer mode's god mode on (a tester, the switch on), ctx.hearts(n) never
// goes below the hearts a round has (2026-12-17); off, a lost heart counts
using System;
using SquishSquad;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;

static partial class Program
{
    static int God(string[] games)
    {
        int bad = 0;
        foreach (var god in new[] { false, true })
            foreach (var game in games)
            {
                DevTools.Tester = god; DevTools.GodSwitch = god;
                if (!YardJs.Open(game, "mittens")) { Console.WriteLine($"FAIL {game}: didn't open"); bad++; continue; }
                for (int i = 0; i < 60; i++) RigHost.Frame(16);
                YardJs.Click("play");
                for (int i = 0; i < 60; i++) RigHost.Frame(16);
                var ctx = Rt.Get(Rt.Get(Rt.G("YardGames"), "_cur"), "ctx");
                var before = Rt.Get(ctx, "heartsLeft");
                Rt.Invoke(ctx, "hearts", (V)(Rt.ToNum(before) - 1));
                var after = Rt.Get(ctx, "heartsLeft");
                bool ok = god ? Rt.ToNum(after) == Rt.ToNum(before) : Rt.ToNum(after) == Rt.ToNum(before) - 1;
                if (!ok) bad++;
                Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {game} god {(god ? "on " : "off")}: hearts {Rt.ToNum(before)} -> {Rt.ToNum(after)}");
                YardJs.Close();
            }
        DevTools.Tester = false; DevTools.GodSwitch = false;
        return bad == 0 ? 0 : 1;
    }
}
