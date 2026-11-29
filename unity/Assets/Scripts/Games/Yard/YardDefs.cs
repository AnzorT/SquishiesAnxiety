// The shared defs a yard game's run of a layer uses (Games/Yard/View/YardScreen.cs LayerRuns, 2026-11-28): its
// url(#id) and href="#id" references, and theirs. A moving run (Hoop Shot's ball) was parsed with every layer's defs
// (the grain filter, every gradient) each frame. The defs are split into their top-level elements once per defs string
// (the stand-in's serializer writes every element open and closed); anything unexpected gives all of them. No Unity
// here: tools/unity/yard-test `defs` checks it on the games' own defs.
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace SquishSquad.Games.Yard
{
    public sealed class YardDefs
    {
        static readonly Regex RefRx = new Regex(@"url\(\s*['""]?#([^)""'\s]+)|href=""#([^""]+)""");
        static readonly Regex IdRx = new Regex(@"^<[a-zA-Z][^>]*?\sid=""([^""]+)""");
        string _src;
        readonly List<(string id, string xml)> _list = new List<(string, string)>();
        readonly Dictionary<string, int> _at = new Dictionary<string, int>();
        bool _all;

        public string For(string defs, string markup)
        {
            if (!ReferenceEquals(defs, _src) && defs != _src) Split(defs);
            if (_all) return defs;
            var take = new SortedSet<int>(); var todo = new Stack<string>(); todo.Push(markup);
            while (todo.Count > 0)
                foreach (Match m in RefRx.Matches(todo.Pop()))
                {
                    var rid = m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value;
                    if (_at.TryGetValue(rid, out var at) && take.Add(at)) todo.Push(_list[at].xml);
                }
            var sb = new StringBuilder();
            foreach (var at in take) sb.Append(_list[at].xml);
            return sb.ToString();
        }

        void Split(string defs)
        {
            _src = defs; _list.Clear(); _at.Clear(); _all = false;
            int depth = 0, start = -1;
            for (int i = 0; i < defs.Length; i++)
            {
                if (defs[i] != '<') continue;
                bool close = i + 1 < defs.Length && defs[i + 1] == '/';
                if (!close) { if (depth == 0) start = i; depth++; continue; }
                depth--;
                if (depth < 0) { _all = true; return; }
                if (depth == 0 && start >= 0)
                {
                    int end = defs.IndexOf('>', i); if (end < 0) { _all = true; return; }
                    var xml = defs.Substring(start, end + 1 - start);
                    var m = IdRx.Match(xml); var did = m.Success ? m.Groups[1].Value : null;
                    if (did != null && !_at.ContainsKey(did)) _at[did] = _list.Count;
                    _list.Add((did, xml)); start = -1;
                }
            }
            if (depth != 0) _all = true;
        }
    }
}
