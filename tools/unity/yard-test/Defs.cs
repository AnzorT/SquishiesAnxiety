// `defs [game]`: YardDefs (the run-defs filter) on the game's real defs: every layer child's references found in what it gets
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;

static partial class Program
{
    static int DefsCheck(string game)
    {
        if (!YardJs.Open(game, "mittens")) return 1;
        for (int i = 0; i < 60; i++) RigHost.Frame(16);
        YardJs.Click("play");
        for (int i = 0; i < 60; i++) RigHost.Frame(16);
        var defs = new StringBuilder(); var kids = new List<string>();
        var dx = new Regex("<defs>(.*?)</defs>", RegexOptions.Singleline);
        foreach (var el in YardJs.Stage()) if (YardJs.Tag(el) == "svg") foreach (var c in YardJs.Children(el)) { var k = YardJs.Markup(c); kids.Add(k); if (k.StartsWith("<defs")) foreach (Match m in dx.Matches(k)) defs.Append(m.Groups[1].Value); }
        var all = defs.ToString(); var cut = new YardDefs();
        var rx = new Regex(@"url\(\s*['""]?#([^)""'\s]+)|href=""#([^""]+)""");
        int missing = 0, checkedN = 0, total = 0;
        foreach (var k in kids)
        {
            if (k.StartsWith("<defs")) continue;
            var got = cut.For(all, k); checkedN++; total += got.Length;
            foreach (Match m in rx.Matches(k)) { var id = m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value; if (all.Contains("id=\"" + id + "\"") && !got.Contains("id=\"" + id + "\"")) { missing++; Console.WriteLine("  missing " + id); } }
        }
        Console.WriteLine($"  {game}: defs {all.Length} chars; {checkedN} children: {missing} references missing; on average {(checkedN > 0 ? total / checkedN : 0)} chars of defs each");
        return 0;
    }
}
