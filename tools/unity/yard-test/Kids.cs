// `kids [game]`: each layer's top-level children two frames apart: its start tag, size, whether it changed and how
using System;
using System.Collections.Generic;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;

static partial class Program
{
    static int Kids(string game)
    {
        if (!YardJs.Open(game, "mittens")) return 1;
        for (int i = 0; i < 60; i++) RigHost.Frame(16);
        YardJs.Click("play");
        for (int i = 0; i < 150; i++) RigHost.Frame(16);
        List<List<List<string>>> Snap2() { var o = new List<List<List<string>>>(); foreach (var el in YardJs.Stage()) if (YardJs.Tag(el) == "svg") { var l = new List<List<string>>(); foreach (var c in YardJs.Children(el)) { var m = new List<string>(); foreach (var d in YardJs.Children(c)) m.Add(YardJs.Markup(d)); l.Add(m); } o.Add(l); } return o; }
        List<List<string>> Snap() { var o = new List<List<string>>(); foreach (var el in YardJs.Stage()) if (YardJs.Tag(el) == "svg") { var l = new List<string>(); foreach (var c in YardJs.Children(el)) l.Add(YardJs.Markup(c)); o.Add(l); } return o; }
        var a = Snap(); var a2 = Snap2(); RigHost.Frame(16); var b = Snap(); var b2 = Snap2();
        List<string> Kids2(int i, int k, int which) => (which == 0 ? a2 : b2)[i][k];
        for (int i = 0; i < a.Count; i++)
        {
            Console.WriteLine($"layer {i}: {a[i].Count} children");
            for (int k = 0; k < a[i].Count && k < b[i].Count; k++)
            {
                string x = a[i][k], y = b[i][k]; int gt = x.IndexOf('>');
                string head = x.Substring(0, Math.Min(gt + 1, 110));
                string how = x == y ? "same" : (x.Substring(gt) == y.Substring(y.IndexOf('>')) ? "start tag only" : "content");
                if (a[i].Count < 30 || x != y) Console.WriteLine($"  {k}: {x.Length,7} chars {how,-15} {head}");
            }
            // (a moved group's own children: what changes under a camera's transform)
            for (int k = 0; k < a[i].Count && k < b[i].Count; k++)
            {
                if (a[i][k] == b[i][k] || !a[i][k].StartsWith("<g transform", StringComparison.Ordinal) || a[i][k].Length < 5000) continue;
                var ca = Kids2(i, k, 0); var cb = Kids2(i, k, 1);
                Console.WriteLine($"  layer {i} child {k}'s children: {ca.Count}");
                for (int j = 0; j < ca.Count && j < cb.Count; j++)
                {
                    string x = ca[j], y = cb[j]; int gt = x.IndexOf('>');
                    string how = x == y ? "same" : (x.Substring(gt) == y.Substring(y.IndexOf('>')) ? "start tag only" : "content");
                    Console.WriteLine($"    {j}: {x.Length,7} chars {how,-15} {x.Substring(0, Math.Min(gt + 1, 100))}");
                }
            }
        }
        return 0;
    }
}
