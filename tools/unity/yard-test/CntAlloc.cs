// `cntalloc <sites.json> [game] [part]` (2026-12-19): with a JSC_COUNT=1 Gen (`JSC_COUNT=1 node tools/unity/rig/jsc.mjs --out <dir>`,
// built with -p:GEN=<dir>), how many times each allocation site of the compiled JS (an array or object literal, a call such as
// map / concat / slice / split) runs a frame in play: part "step" (the realm's step: the game and its creatures), "ui"
// (YardJs.Ui), "stage" (the layers read as YardScreen reads them) or "all"
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;

static partial class Program
{
    static int YardCntAlloc(string[] args)
    {
        var cnt = typeof(Rt).Assembly.GetType("SquishSquad.Creatures.Js.Gen.Cnt");
        if (cnt == null || args.Length < 2) { Console.Error.WriteLine("cntalloc needs a JSC_COUNT=1 Gen (-p:GEN=...) and its sites.json"); return 2; }
        var sites = new List<string>();
        foreach (Match m in Regex.Matches(File.ReadAllText(args[1]), "\"((?:[^\"\\\\]|\\\\.)*)\"")) sites.Add(Regex.Unescape(m.Groups[1].Value));
        string game = args.Length > 2 ? args[2] : "pong", part = args.Length > 3 ? args[3] : "all";
        if (!YardJs.Open(game, "mittens")) return 1;
        for (int i = 0; i < 60; i++) RigHost.Frame(16);
        YardJs.Click("play");
        for (int i = 0; i < 120; i++) RigHost.Frame(16);
        var keep = new DomKeep();
        var n = (long[])cnt.GetField("N").GetValue(null);
        Array.Clear(n, 0, n.Length);
        var on = cnt.GetField("On");
        int frames = 300;
        for (int f = 0; f < frames; f++)
        {
            on.SetValue(null, part == "step" || part == "all"); RigHost.Frame(16); on.SetValue(null, false);
            on.SetValue(null, part == "ui" || part == "all"); YardJs.Ui(); on.SetValue(null, false);
            on.SetValue(null, part == "stage" || part == "all");
            foreach (var el in YardJs.Stage())
            {
                if (YardJs.Tag(el) != "svg") { if (YardJs.Has(el, "yg-crl")) foreach (var h in YardJs.Children(el)) YardJs.Box(h); continue; }
                if (YardJs.Has(el, "yg-cam")) continue;
                foreach (var c in YardJs.Children(el)) keep.Markup(c, f);
                YardJs.Layer(el);
            }
            on.SetValue(null, false);
        }
        var ix = new List<int>(); for (int i = 0; i < n.Length; i++) if (n[i] > 0) ix.Add(i);
        ix.Sort((a, b) => n[b].CompareTo(n[a]));
        long all = 0; foreach (var v in n) all += v;
        Console.WriteLine($"{game} ({part}): {all / (double)frames:0} allocation-site runs a frame");
        foreach (var i in ix.GetRange(0, Math.Min(50, ix.Count))) Console.WriteLine($"  {n[i] / (double)frames,8:0.0}  {(i < sites.Count ? sites[i] : "#" + i)}");
        return 0;
    }
}
