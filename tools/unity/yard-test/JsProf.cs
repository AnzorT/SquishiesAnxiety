// `jsprof [game] [frames]` (built with GEN = a JSC_PROF=1 compile, tools/unity/rig/jsc.mjs --out): in play, the compiled
// JS functions that take the step's time, own ms a step (Gen.Prof); without that compile, says so
using System;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;

static partial class Program
{
    static int JsProfMode(string game, int frames)
    {
        var t = typeof(RigHost).Assembly.GetType("SquishSquad.Creatures.Js.Gen.Prof");
        if (t == null) { Console.Error.WriteLine("not a JSC_PROF=1 build (dotnet build -p:GEN=...)"); return 2; }
        if (game.StartsWith("mount1:"))
        {
            // (a creature's first mount in the session: `mount1:<key>`, after another creature's, for the JIT)
            string key = game.Substring(7);
            RigHost.Unmount(RigHost.Mount("mittens"));
            t.GetMethod("Reset").Invoke(null, null);
            t.GetField("On").SetValue(null, true);
            RigHost.Unmount(RigHost.Mount(key));
            t.GetField("On").SetValue(null, false);
            Console.WriteLine($"  {key}, its first mount: " + t.GetMethod("Dump").Invoke(null, new object[] { 25, 1 }));
            return 0;
        }
        if (game.StartsWith("mount:"))
        {
            // (a creature's mounts: `mount:<key>`, the first one left out)
            string key = game.Substring(6);
            RigHost.Unmount(RigHost.Mount(key));
            t.GetMethod("Reset").Invoke(null, null);
            t.GetField("On").SetValue(null, true);
            for (int i = 0; i < frames; i++) RigHost.Unmount(RigHost.Mount(key));
            t.GetField("On").SetValue(null, false);
            Console.WriteLine($"  {key}, a mount: " + t.GetMethod("Dump").Invoke(null, new object[] { 30, frames }));
            return 0;
        }
        if (!YardJs.Open(game, "mittens")) return 1;
        for (int i = 0; i < 60; i++) RigHost.Frame(16);
        YardJs.Click("play");
        for (int i = 0; i < 120; i++) RigHost.Frame(16);
        t.GetMethod("Reset").Invoke(null, null);
        t.GetField("On").SetValue(null, true);
        for (int i = 0; i < frames; i++) RigHost.Frame(16);
        t.GetField("On").SetValue(null, false);
        Console.WriteLine($"  {game}: " + t.GetMethod("Dump").Invoke(null, new object[] { 40, frames }));
        return 0;
    }
}
