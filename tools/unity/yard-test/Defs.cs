// `defs [game]`: YardDefs (the run-defs filter) on the game's real defs: every layer child's references found in what it gets
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;

static partial class Program
{
    // YardDefs.For as it was (2026-11-28 .. round 6): the references by regex
    static string OldFor(string defs, string markup, Regex rx)
    {
        var list = new List<(string id, string xml)>(); var at = new Dictionary<string, int>();
        var idRx = new Regex(@"^<[a-zA-Z][^>]*?\sid=""([^""]+)""");
        int depth = 0, start = -1;
        for (int i = 0; i < defs.Length; i++)
        {
            if (defs[i] != '<') continue;
            bool close = i + 1 < defs.Length && defs[i + 1] == '/';
            if (!close) { if (depth == 0) start = i; depth++; continue; }
            depth--;
            if (depth < 0) return defs;
            if (depth == 0 && start >= 0)
            {
                int end = defs.IndexOf('>', i); if (end < 0) return defs;
                var xml = defs.Substring(start, end + 1 - start);
                var m = idRx.Match(xml); var did = m.Success ? m.Groups[1].Value : null;
                if (did != null && !at.ContainsKey(did)) at[did] = list.Count;
                list.Add((did, xml)); start = -1;
            }
        }
        if (depth != 0) return defs;
        var take = new SortedSet<int>(); var todo = new Stack<string>(); todo.Push(markup);
        while (todo.Count > 0)
            foreach (Match m in rx.Matches(todo.Pop()))
            {
                var rid = m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value;
                if (at.TryGetValue(rid, out var a) && take.Add(a)) todo.Push(list[a].xml);
            }
        var sb = new StringBuilder();
        foreach (var a in take) sb.Append(list[a].xml);
        return sb.ToString();
    }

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
        int missing = 0, checkedN = 0, total = 0, differ = 0;
        foreach (var k in kids)
        {
            if (k.StartsWith("<defs")) continue;
            var got = cut.For(all, k); checkedN++; total += got.Length;
            // (round 6: YardDefs.For lost its regex; the old way's answer, the same string)
            if (got != OldFor(all, k, rx)) { differ++; Console.WriteLine("  differs from the regex's: " + (k.Length > 80 ? k.Substring(0, 80) : k)); }
            foreach (Match m in rx.Matches(k)) { var id = m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value; if (all.Contains("id=\"" + id + "\"") && !got.Contains("id=\"" + id + "\"")) { missing++; Console.WriteLine("  missing " + id); } }
        }
        Console.WriteLine($"  {game}: defs {all.Length} chars; {checkedN} children: {missing} references missing, {differ} unlike the regex's; on average {(checkedN > 0 ? total / checkedN : 0)} chars of defs each");
        return 0;
    }
}
