// `cntalloc <sites.json> [move] [keys...]`: with a JSC_COUNT=1 Gen (GEN=<dir> of `JSC_COUNT=1 node tools/unity/rig/jsc.mjs
// --test --out <dir>`), how many times each allocation site of the compiled JS (an array or object literal, a call such as
// map / concat / slice) runs a frame while the creatures play `move`: where in a function the garbage is made
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using SquishSquad.Creatures.Js;

static partial class Program
{
    static int CntAlloc(string[] args)
    {
        var cnt = typeof(Rt).Assembly.GetType("SquishSquad.Creatures.Js.Gen.Cnt");
        if (cnt == null || args.Length < 2) { Console.Error.WriteLine("cntalloc needs a JSC_COUNT=1 Gen (GEN=...) and its sites.json"); return 2; }
        var sites = new List<string>();
        foreach (Match m in Regex.Matches(File.ReadAllText(args[1]), "\"((?:[^\"\\\\]|\\\\.)*)\"")) sites.Add(Regex.Unescape(m.Groups[1].Value));
        string move = args.Length > 2 ? args[2] : "dance";
        var keys = args.Length > 3 ? args[3..] : new[] { "lumi" };
        var ids = new List<int>();
        foreach (var k in keys) ids.Add(RigHost.Mount(k));
        foreach (var id in ids) if (move != "idle") RigHost.Play(id, move);
        for (int f = 0; f < 600; f++) RigHost.Frame(16);
        var n = (long[])cnt.GetField("N").GetValue(null);
        Array.Clear(n, 0, n.Length);
        cnt.GetField("On").SetValue(null, true);
        int frames = 300;
        for (int f = 0; f < frames; f++) RigHost.Frame(16);
        cnt.GetField("On").SetValue(null, false);
        var ix = new List<int>(); for (int i = 0; i < n.Length; i++) if (n[i] > 0) ix.Add(i);
        ix.Sort((a, b) => n[b].CompareTo(n[a]));
        long all = 0; foreach (var v in n) all += v;
        Console.WriteLine($"{string.Join(", ", keys)} ({move}): {all / (double)frames:0} allocation-site runs a frame");
        foreach (var i in ix.GetRange(0, Math.Min(45, ix.Count))) Console.WriteLine($"  {n[i] / (double)frames,8:0.0}  {(i < sites.Count ? sites[i] : "#" + i)}");
        foreach (var id in ids) RigHost.Unmount(id);
        return 0;
    }
}
