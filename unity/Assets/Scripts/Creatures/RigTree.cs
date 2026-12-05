// A creature frame as the vector code's node tree (Vector/SvgMarkup.cs SvgNode), straight from the rig's element tree
// on the browser stand-in: no SVG text in between. It is the tree SvgMarkup.Parse makes of RigHost.Svg's markup (the
// same tags, attributes in the same order, the same values: the fabric tile's href as "grain", a line break or a
// no-break space as a space, as the text's escaping and parsing leave them); tools/unity/rig-test checks the two
// against each other for every snapshot. The nodes are kept and refilled each frame (one pool per creature), and the
// strings are the rig's own, so a frame allocates next to nothing here. Unity-free (rig-test builds it with dotnet).
using System;
using System.Collections.Generic;
using System.Text;
using SquishSquad.Creatures.Js;
using SquishSquad.Vector;

namespace SquishSquad.Creatures
{
    /// <summary>A rig's trees, some in turn: a tree is refilled by its next Build, and with PerfLab overlap the next
    /// frame's is built on the rig's thread while the shape threads still read this frame's (2026-11-27: a refilled
    /// tree under them threw "Collection was modified" and the view fell back to its still).</summary>
    public sealed class RigTreeRing
    {
        // (2026-11-30: seven: a view whose shapes are late keeps its picture up to three frames, CreatureView.LateShapes, a tree
        //  read for each of them, and one refilled under them threw again)
        const int N = 7;
        readonly RigTree[] _t = new RigTree[N];
        int _i;
        public RigTree Next() { _i = (_i + 1) % N; return _t[_i] ??= new RigTree(); }
    }

    public sealed class RigTree
    {
        readonly List<SvgNode> _pool = new List<SvgNode>(256);
        int _used;
        readonly StringBuilder _css = new StringBuilder(64);

        SvgNode Node(string tag, SvgNode parent)
        {
            SvgNode n;
            if (_used < _pool.Count) { n = _pool[_used]; n.Attrs.Clear(); n.Children.Clear(); n.Text = null; }
            else { n = new SvgNode(); _pool.Add(n); }
            _used++;
            n.Tag = tag; n.Parent = parent;
            return n;
        }

        /// <summary>The tree for the creature's &lt;svg&gt; element (a #root holding it), refilled in place: valid until
        /// the next Build. Null when there's no svg.</summary>
        public SvgNode Build(V svg)
        {
            _used = 0;
            if (!(svg.O is JsObject)) return null;
            var root = Node("#root", null);
            Add(root, svg);
            return root;
        }

        // (2026-11-30: the reads with caches of their own, a style's text kept while its values stay: a creature's reading was
        // ~1 ms of the A15's rig thread a frame, half of it looking the five names up and writing the same styles again)
        readonly Rt.IC[] _ic = Rt.NewIC(6);
        sealed class Css { public Js.Shape S; public V[] Vals; public string Text; }
        sealed class RefEq : IEqualityComparer<object> { public new bool Equals(object a, object b) => ReferenceEquals(a, b); public int GetHashCode(object o) => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(o); }
        readonly Dictionary<object, Css> _styles = new Dictionary<object, Css>(new RefEq());

        void Add(SvgNode parent, V n)
        {
            double type = Rt.ToNum(Rt.GetC(n, "nodeType", ref _ic[0]));
            if (type == 3)
            {
                // (the parser keeps a text that isn't all white space; a no-break space was written as &nbsp;)
                string t = Rt.ToStr(Rt.GetC(n, "data", ref _ic[1]));
                if (!Visible(t)) return;
                var tn = Node("#text", parent);
                tn.Text = Clean(t);
                parent.Children.Add(tn);
                return;
            }
            var kids = Rt.GetC(n, "childNodes", ref _ic[2]).O as JsArray;
            if (type == 11) { if (kids != null) for (int i = 0; i < kids.Len; i++) if (kids.At(i).O is JsObject) Add(parent, kids.At(i)); return; }
            var e = Node(Rt.ToStr(Rt.GetC(n, "localName", ref _ic[3])), parent);
            parent.Children.Add(e);
            if (Rt.GetC(n, "_attrs", ref _ic[4]).O is JsArray attrs)
                for (int i = 0; i < attrs.Len; i++)
                {
                    var kv = attrs.At(i).O as JsArray;
                    if (kv == null) continue;
                    string k = Rt.ToStr(kv.At(0)), v = Rt.ToStr(kv.At(1));
                    if (k.Length >= 4 && k[k.Length - 1] == 'f' && k.EndsWith("href", StringComparison.Ordinal) && v.StartsWith("shim-canvas:", StringComparison.Ordinal) && v.IndexOf('"') < 0) v = "grain";
                    else v = Clean(v);
                    e.Attrs.Add(new KeyValuePair<string, string>(k, v));
                }
            var st = Rt.GetC(n, "style", ref _ic[5]);
            if (st.O is JsObject so && so.N > 0)
            {
                string css = StyleText(so, st);
                if (css != null) e.Attrs.Add(new KeyValuePair<string, string>("style", css));
            }
            if (kids != null) for (int i = 0; i < kids.Len; i++) if (kids.At(i).O is JsObject) Add(e, kids.At(i));
        }

        // Style's cssText (Js/Dom.cs Serialize: the same text), null when it's empty
        string StyleText(JsObject so, V st)
        {
            Js.Shape shape = so.S; int n = shape.N;
            bool own = shape.Own;
            if (!own && _styles.TryGetValue(so, out var c))
            {
                bool same = ReferenceEquals(c.S, shape);
                for (int i = 0; same && i < n; i++) { var a = so.Vs[i]; var b = c.Vals[i]; same = a.B == b.B && (ReferenceEquals(a.R, b.R) || (a.R is string x && b.R is string y && string.Equals(x, y))); }
                if (same) return c.Text;
            }
            else c = null;
            _css.Clear();
            foreach (var k in so.OwnKeys(true))
            {
                var v = so.Get(k, st);
                if ((v.O is string vs && vs.Length == 0) || v.IsNullish) continue;
                if (_css.Length > 0) _css.Append(' ');
                Dom.Kebab(_css, k);
                _css.Append(": ").Append(Rt.ToStr(v)).Append(';');
            }
            string text = _css.Length > 0 ? Clean(_css.ToString()) : null;
            if (!own)
            {
                if (c == null) { if (_styles.Count > 4000) _styles.Clear(); _styles[so] = c = new Css(); }
                c.S = shape; c.Text = text;
                if (c.Vals == null || c.Vals.Length < n) c.Vals = new V[n];
                for (int i = 0; i < n; i++) c.Vals[i] = so.Vs[i];
            }
            return text;
        }

        static bool Visible(string t)
        {
            foreach (char c in t) if (c == ' ' || !char.IsWhiteSpace(c)) return true;
            return false;
        }

        // what writing and reading the text does to a value: line breaks (RigHost.Svg) and no-break spaces (&nbsp;, which
        // SvgMarkup reads as a space) become spaces
        static string Clean(string v)
        {
            if (v.IndexOfAny(Breaks) < 0) return v;
            return v.Replace('\n', ' ').Replace('\u00a0', ' ');
        }
        static readonly char[] Breaks = { '\n', '\u00a0' };

        /// <summary>Whether two trees are the same (tags, texts, attributes in order, children): the check that the
        /// direct tree is the parsed one.</summary>
        public static bool Same(SvgNode a, SvgNode b, out string where)
        {
            where = null;
            if (a.Tag != b.Tag || a.Text != b.Text) { where = a.Tag + " / " + b.Tag; return false; }
            if (a.Attrs.Count != b.Attrs.Count) { where = a.Tag + ": " + a.Attrs.Count + " / " + b.Attrs.Count + " attributes"; return false; }
            for (int i = 0; i < a.Attrs.Count; i++)
                if (a.Attrs[i].Key != b.Attrs[i].Key || a.Attrs[i].Value != b.Attrs[i].Value) { where = a.Tag + " " + a.Attrs[i].Key + "=" + a.Attrs[i].Value + " / " + b.Attrs[i].Key + "=" + b.Attrs[i].Value; return false; }
            if (a.Children.Count != b.Children.Count) { where = a.Tag + ": " + a.Children.Count + " / " + b.Children.Count + " children"; return false; }
            for (int i = 0; i < a.Children.Count; i++) if (!Same(a.Children[i], b.Children[i], out where)) return false;
            return true;
        }
    }
}
