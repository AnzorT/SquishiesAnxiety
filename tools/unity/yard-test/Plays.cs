// dotnet run ... -- plays [game ...]: a round of each yard game, played to its end, counts one play in the save the
// realm keeps (yardgames.v1), and closing the game counts none more. YardScreen.SyncSave reads that difference as the
// rounds played, and each round leaves the player's squishy hungrier and sleepier (HouseNeeds.PlayH / PlayE), so a
// round must count once: not at the result and again when the game closes (2026-12-11).
using System;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;

static partial class Program
{
    static int Plays(string[] games)
    {
        int bad = 0;
        static int Count() { var s = YardJs.Saved(); return string.IsNullOrEmpty(s) ? 0 : YardSave.PlaysOf(YardSave.Parse(s)); }
        foreach (var game in games)
        {
            if (!YardJs.Open(game, "mittens")) { Console.WriteLine($"FAIL {game}: didn't open"); bad++; continue; }
            int before = Count();
            for (int i = 0; i < 60; i++) RigHost.Frame(16);
            YardJs.Click("play");
            for (int i = 0; i < 120; i++) RigHost.Frame(16);
            int during = Count();
            Rt.Invoke(Rt.Get(Rt.Get(Rt.G("YardGames"), "_cur"), "ctx"), "finish", Rt.Invoke(Rt.G("JSON"), "parse", "{\"delay\":0}"));
            for (int i = 0; i < 160; i++) RigHost.Frame(16);
            int after = Count(), phase = YardJs.Ui().Phase == "result" ? 1 : 0;
            YardJs.Close();
            int closed = Count();
            bool ok = during == before && after == before + 1 && closed == after && phase == 1;
            if (!ok) bad++;
            Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {game}: plays {before} -> playing {during} -> result {after} -> closed {closed}");
        }
        Console.WriteLine(bad == 0 ? "all good: a round counts one play" : $"{bad} wrong");
        return bad == 0 ? 0 : 1;
    }
}
