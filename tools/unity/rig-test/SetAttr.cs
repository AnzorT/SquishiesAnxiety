// `setattr [move] [keys...]` (round 6): what the rig writes into its elements a frame: how many setAttribute calls, the bytes of
// their strings, and how much of it is the value already there (made again for nothing)
using System;
using System.Collections.Generic;
using SquishSquad.Creatures.Js;

static partial class Program
{
    static int SetAttr(string[] args)
    {
        string move = args.Length > 1 ? args[1] : "dance";
        var keys = args.Length > 2 ? args[2..] : RosterKeys();
        double calls = 0, bytes = 0, sameN = 0, sameB = 0; JsFunction was = null; bool on = false;
        foreach (var k in keys)
        {
            int id = RigHost.Mount(k); if (move != "idle") RigHost.Play(id, move);
            var el = RigHost.SvgElement(id).O as JsObject;
            if (was == null)
            {
                var proto = el.Proto; while (!proto.HasOwn("setAttribute")) proto = proto.Proto;
                was = proto.Get("setAttribute").AsFn;
                proto.Set("setAttribute", Rt.Fn((s, n, a, b, c, d, r) =>
                {
                    if (on)
                    {
                        string v = Rt.ToStr(b), old = null; string name = Rt.ToStr(a);
                        if (Rt.Get(s, "_attrs").O is JsArray l) for (int i = 0; i < l.Count; i++) { var p = (JsArray)l.At(i).O; if (p.At(0).AsStr == name) { old = p.At(1).AsStr; break; } }
                        int sz = 22 + 2 * v.Length; calls++; bytes += sz; if (old == v) { sameN++; sameB += sz; }
                    }
                    return was.Fn(s, n, a, b, c, d, r);
                }, 2, "setAttribute", false));
            }
            for (int f = 0; f < 90; f++) RigHost.Frame(16);
            on = true; for (int f = 0; f < 60; f++) RigHost.Frame(16); on = false;
            RigHost.Unmount(id);
        }
        double q = 60.0 * keys.Length;
        Console.WriteLine($"{keys.Length} creatures ({move}), each a frame: {calls / q:0} setAttribute, {bytes / q / 1024:0.0} KB of strings; the same as before: {sameN / q:0} calls, {sameB / q / 1024:0.0} KB");
        return 0;
    }
}
