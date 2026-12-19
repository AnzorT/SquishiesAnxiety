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
        static readonly Regex IdRx = new Regex(@"^<[a-zA-Z][^>]*?\sid=""([^""]+)""");
        string _src;
        readonly List<(string id, string xml)> _list = new List<(string, string)>();
        readonly Dictionary<string, int> _at = new Dictionary<string, int>();
        bool _all;

        // (round 6, 2026-12-19) Slide's moving runs ask every frame: 2.2 ms of the Galaxy A16's main thread a frame with the
        // regex over each run's markup, and the whole defs compared again whenever they came as another string with the same
        // text. Now: the references found by hand, the defs kept by reference once equal, the answer kept per set of defs used
        readonly List<int> _found = new List<int>();
        readonly Stack<int> _todo = new Stack<int>();
        readonly SortedSet<int> _take = new SortedSet<int>();
        readonly Dictionary<string, string> _byTake = new Dictionary<string, string>();
        readonly StringBuilder _key = new StringBuilder();

        public string For(string defs, string markup)
        {
            if (!ReferenceEquals(defs, _src)) { if (defs == _src) _src = defs; else Split(defs); }
            if (_all) return defs;
            _take.Clear(); _todo.Clear();
            Refs(markup, _found);
            foreach (var at in _found) if (_take.Add(at)) _todo.Push(at);
            while (_todo.Count > 0)
            {
                Refs(_list[_todo.Pop()].xml, _found);
                foreach (var at in _found) if (_take.Add(at)) _todo.Push(at);
            }
            if (_take.Count == 0) return "";
            _key.Clear(); foreach (var at in _take) _key.Append(at).Append(',');
            var key = _key.ToString();
            if (_byTake.TryGetValue(key, out var got)) return got;
            var sb = new StringBuilder();
            foreach (var at in _take) sb.Append(_list[at].xml);
            return _byTake[key] = sb.ToString();
        }

        // the defs `xml` refers to: url(#id) (quotes and spaces allowed before the #) and href="#id" (xlink:href too), as
        // RefRx found them
        void Refs(string xml, List<int> into)
        {
            into.Clear();
            for (int i = xml.IndexOf('#'); i >= 0; i = xml.IndexOf('#', i + 1))
            {
                int j = i - 1;
                bool url = false, href = false;
                // href="#
                if (j >= 5 && xml[j] == '"' && string.CompareOrdinal(xml, j - 5, "href=", 0, 5) == 0) href = true;
                else
                {
                    while (j >= 0 && (xml[j] == '\'' || xml[j] == '"' || char.IsWhiteSpace(xml[j]))) j--;
                    if (j >= 3 && xml[j] == '(' && string.CompareOrdinal(xml, j - 3, "url", 0, 3) == 0) url = true;
                }
                if (!url && !href) continue;
                int k = i + 1;
                if (href) while (k < xml.Length && xml[k] != '"') k++;
                else while (k < xml.Length && xml[k] != ')' && xml[k] != '"' && xml[k] != '\'' && !char.IsWhiteSpace(xml[k])) k++;
                if (k == i + 1) continue;
                if (_at.TryGetValue(xml.Substring(i + 1, k - i - 1), out var at)) into.Add(at);
            }
        }

        void Split(string defs)
        {
            _src = defs; _list.Clear(); _at.Clear(); _byTake.Clear(); _all = false;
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
