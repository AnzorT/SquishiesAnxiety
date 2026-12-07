// `allocall [move] [keys...]`: every roster creature (or the keys) in turn, playing `move` (default dance) alone: the rig's
// garbage a frame (its own step, GC.GetAllocatedBytesForCurrentThread), most first: which creatures make the phone's
// collector stop the app most often when they're on screen
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using SquishSquad.Creatures.Js;

static partial class Program
{
    static int AllocAll(string[] args)
    {
        string move = args.Length > 1 ? args[1] : "dance";
        string[] keys;
        if (args.Length > 2) keys = args[2..];
        else
        {
            var roster = File.ReadAllText(Path.Combine(Directory.GetCurrentDirectory(), "../../../webgame/test/out/unity-webgame/app/roster.js"));
            var m = Regex.Match(roster, @"__SQUISH_ROSTER_KEYS = \[([^\]]*)\]");
            var l = new List<string>(); foreach (Match k in Regex.Matches(m.Groups[1].Value, "\"([^\"]+)\"")) l.Add(k.Groups[1].Value);
            keys = l.ToArray();
        }
        var rows = new List<(string key, double kb)>();
        foreach (var k in keys)
        {
            int id;
            try { id = RigHost.Mount(k); } catch (Exception e) { Console.Error.WriteLine(k + ": " + e.Message); continue; }
            try { if (move != "idle") RigHost.Play(id, move); } catch (Exception) { }
            for (int f = 0; f < 120; f++) RigHost.Frame(16);
            long b0 = GC.GetAllocatedBytesForCurrentThread();
            for (int f = 0; f < 180; f++) RigHost.Frame(16);
            double kb = (GC.GetAllocatedBytesForCurrentThread() - b0) / 180.0 / 1024;
            rows.Add((k, kb));
            RigHost.Unmount(id);
            for (int f = 0; f < 5; f++) RigHost.Frame(16);
        }
        rows.Sort((a, b) => b.kb.CompareTo(a.kb));
        foreach (var (key, kb) in rows) Console.WriteLine($"{kb,8:0.0} KB  {key}");
        return 0;
    }
}
