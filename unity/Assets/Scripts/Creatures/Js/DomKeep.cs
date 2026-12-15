// An element's markup (Dom.Serialize), written again only when something in it changed (2026-11-30). A yard game's layers
// are read every frame to see what moved: Slide & Splash's world is ~1,800 elements, ~300 KB of text made and compared
// each frame, for the sled and a few drops. Here each element read is kept as it was (its attributes' values, its style,
// its children: what the stand-in's scripts can change, dom-shim.js), checked in place, with nothing made unless
// something is different; the same string comes back while it isn't. On the realm's thread, as Dom.Serialize.
using System;
using System.Collections.Generic;

namespace SquishSquad.Creatures.Js
{
    public sealed class DomKeep
    {
        sealed class M
        {
            public JsObject El;
            public bool Text;
            public V Data;                 // (a text's)
            public JsArray Attrs, Kids;
            public int NA, NK;
            public V[] At = Array.Empty<V>();    // two an attribute: its [name, value] array, its value
            public JsObject Style; public Shape SS; public V[] Sv = Array.Empty<V>();
            public M[] K = Array.Empty<M>();
        }
        sealed class Kept { public M Root; public string Full; public int Seen; }
        sealed class RefEq : IEqualityComparer<object> { public new bool Equals(object a, object b) => ReferenceEquals(a, b); public int GetHashCode(object o) => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(o); }
        readonly Dictionary<object, Kept> _kept = new Dictionary<object, Kept>(new RefEq());
        readonly Rt.IC[] _ic = Rt.NewIC(5);

        /// <summary>The element's markup; `frame`: counted up by the caller (what isn't asked for is let go: Trim).</summary>
        public string Markup(V el, int frame)
        {
            if (!(el.O is JsObject o)) return Dom.Serialize(el);
            if (!_kept.TryGetValue(o, out var k)) _kept[o] = k = new Kept { Root = New(el) };
            else if (!Update(k.Root, el)) { k.Seen = frame; return k.Full; }
            k.Seen = frame;
            return k.Full = Dom.Serialize(el);
        }

        public void Trim(int frame, int age)
        {
            List<object> old = null;
            foreach (var kv in _kept) if (frame - kv.Value.Seen > age) (old ??= new List<object>()).Add(kv.Key);
            if (old != null) foreach (var o in old) _kept.Remove(o);
        }
        public void Clear() => _kept.Clear();

        M New(V el) { var m = new M { El = el.O as JsObject }; Update(m, el); return m; }

        static bool Same(V a, V b) => a.B == b.B && ReferenceEquals(a.R, b.R);
        // the same value; a text made anew of the same characters counts as the same (and is kept in its place)
        static bool SameText(V a, ref V kept)
        {
            if (Same(a, kept)) return true;
            bool same = a.R is string x && kept.R is string y && a.B == kept.B && string.Equals(x, y, StringComparison.Ordinal);
            kept = a;
            return same;
        }

        // whether anything in the element differs from what was kept; what's kept is made to match
        bool Update(M m, V el)
        {
            double type = Rt.ToNum(Rt.GetC(el, "nodeType", ref _ic[0]));
            if (type == 3)
            {
                m.Text = true;
                return !SameText(Rt.GetC(el, "data", ref _ic[1]), ref m.Data);
            }
            bool changed = false;
            var attrs = Rt.GetC(el, "_attrs", ref _ic[2]).O as JsArray;
            int na = attrs == null ? 0 : attrs.Len;
            if (!ReferenceEquals(attrs, m.Attrs) || na != m.NA)
            {
                changed = true; m.Attrs = attrs; m.NA = na;
                if (m.At.Length < na * 2) m.At = new V[na * 2];
                for (int i = 0; i < na; i++) { var kv = attrs.At(i); m.At[2 * i] = kv; m.At[2 * i + 1] = kv.O is JsArray p && p.Len > 1 ? p.At(1) : default; }
            }
            else
                for (int i = 0; i < na; i++)
                {
                    var kv = attrs.At(i);
                    if (!Same(kv, m.At[2 * i])) { changed = true; m.At[2 * i] = kv; }
                    if (!SameText(kv.O is JsArray p && p.Len > 1 ? p.At(1) : default, ref m.At[2 * i + 1])) changed = true;
                }
            var style = Rt.GetC(el, "style", ref _ic[3]).O as JsObject;
            var ss = style?.S;
            int ns = ss == null ? 0 : ss.N;
            if (!ReferenceEquals(style, m.Style) || !ReferenceEquals(ss, m.SS) || (ss != null && ss.Own))
            {
                changed = true; m.Style = style; m.SS = ss;
                if (m.Sv.Length < ns) m.Sv = new V[ns];
                for (int i = 0; i < ns; i++) m.Sv[i] = style.Vs[i];
            }
            else for (int i = 0; i < ns; i++) if (!SameText(style.Vs[i], ref m.Sv[i])) changed = true;
            var kids = Rt.GetC(el, "childNodes", ref _ic[4]).O as JsArray;
            int nk = kids == null ? 0 : kids.Len;
            if (!ReferenceEquals(kids, m.Kids) || nk != m.NK)
            {
                changed = true; m.Kids = kids;
                var was = m.K; int wn = m.NK; m.NK = nk;
                var k = new M[Math.Max(nk, 4)];
                for (int i = 0; i < nk; i++)
                {
                    var c = kids.At(i);
                    M have = null;
                    if (i < wn && ReferenceEquals(was[i].El, c.O)) have = was[i];
                    if (have != null) { Update(have, c); k[i] = have; } else k[i] = New(c);
                }
                m.K = k;
            }
            else
                for (int i = 0; i < nk; i++)
                {
                    var c = kids.At(i);
                    if (!ReferenceEquals(m.K[i].El, c.O)) { changed = true; m.K[i] = New(c); }
                    else if (Update(m.K[i], c)) changed = true;
                }
            return changed;
        }
    }
}
