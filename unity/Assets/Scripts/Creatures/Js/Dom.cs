// The browser stand-in's (tools/unity/rig/dom-shim.js) hottest function done natively: serialize(), the element tree
// to markup (outerHTML / innerHTML), which the host reads for every creature every frame. jsc.mjs puts this in place of
// the JS one; it reads the same objects (nodeType, data, localName, _attrs, style, childNodes) and writes the same
// characters (run.mjs compares it with the JS stand-in's own).
using System.Text;

namespace SquishSquad.Creatures.Js
{
    public static class Dom
    {
        public static JsFn SerializeFn, ParseIntoFn;
        internal static void Boot()
        {
            SerializeFn = (s, n, a, b, c, d, r) => Serialize(a);
            ParseIntoFn = (s, n, a, b, c, d, r) => { ParseInto(a, Rt.ToStr(b), c); return V.Undef; };
        }

        // ---- markup in (dom-shim.js parseInto) ----
        // (2026-11-30: a rig's dust bath sets a few KB of markup as innerHTML every frame, Slide & Splash a piece of its world
        // each time one comes near: the stand-in's own is regular expressions over each tag, ~1.4 ms a frame of the A15's and
        // 10-20 ms a piece)
        const string SvgNs = "http://www.w3.org/2000/svg";
        static void ParseInto(V parent, string html, V ns)
        {
            var element = Rt.G("Element"); var text = Rt.G("Text");
            var stack = new System.Collections.Generic.List<V> { parent };
            int i = 0, n = html.Length;
            while (i < n)
            {
                int lt = html.IndexOf('<', i);
                if (lt < 0) lt = n;
                if (lt > i)
                {
                    var t = html.Substring(i, lt - i);
                    if (stack.Count > 1 || !Blank(t)) Append(stack[stack.Count - 1], Rt.New(text, Unescape(t)));
                }
                if (lt >= n) break;
                if (string.CompareOrdinal(html, lt, "<!--", 0, 4) == 0) { int e = html.IndexOf("-->", System.Math.Min(n, lt + 4), System.StringComparison.Ordinal); i = e < 0 ? n : e + 3; continue; }
                char c1 = lt + 1 < n ? html[lt + 1] : '\0';
                if (c1 == '!' || c1 == '?') { int e = html.IndexOf('>', lt); i = e < 0 ? n : e + 1; continue; }
                if (c1 == '/')
                {
                    int e = html.IndexOf('>', lt);
                    if (e < 0) break;   // (never closed: nothing after it)
                    int a = lt + 2, b = e; while (a < b && White(html[a])) a++; while (b > a && White(html[b - 1])) b--;
                    for (int s = stack.Count - 1; s > 0; s--)
                        if (Is(Rt.Get(stack[s], "localName"), html, a, b - a) || Is(Rt.Get(stack[s], "tagName"), html, a, b - a)) { stack.RemoveRange(s, stack.Count - s); break; }
                    i = e + 1; continue;
                }
                // a tag's name: a letter, then letters, digits, _ : . - (the first 63 characters looked at)
                int j = lt + 1, most = System.Math.Min(n, lt + 64);
                if (j < most && ((html[j] >= 'a' && html[j] <= 'z') || (html[j] >= 'A' && html[j] <= 'Z'))) { j++; while (j < most && NameChar(html[j])) j++; }
                if (j == lt + 1) { Append(stack[stack.Count - 1], Rt.New(text, "<")); i = lt + 1; continue; }
                string tag = html.Substring(lt + 1, j - lt - 1);
                V top = stack[stack.Count - 1], space = tag == "svg" ? (V)SvgNs : Rt.Get(top, "namespaceURI");
                if (!Rt.Truthy(space)) space = ns;
                var el = Rt.New(element, tag, space);
                var attrs = Rt.Get(el, "_attrs").O as JsArray;
                // its attributes: name, or name = "value" | 'value' | value, till > or />; anything else is passed over
                bool self = false;
                int p = j;
                while (p < n)
                {
                    int q = p; while (q < n && White(html[q])) q++;
                    if (q >= n) break;
                    char c = html[q];
                    if (c == '>') { j = q + 1; break; }
                    if (c == '/') { if (q + 1 < n && html[q + 1] == '>') { self = true; j = q + 2; break; } p = q + 1; continue; }
                    if (c == '"' || c == '\'' || c == '=') { p = q + 1; continue; }
                    int k0 = q; while (q < n && !White(html[q]) && html[q] != '"' && html[q] != '\'' && html[q] != '>' && html[q] != '/' && html[q] != '=') q++;
                    string key = html.Substring(k0, q - k0), val = "";
                    p = q;
                    int z = q; while (z < n && White(html[z])) z++;
                    if (z < n && html[z] == '=')
                    {
                        z++; while (z < n && White(html[z])) z++;
                        if (z < n && (html[z] == '"' || html[z] == '\''))
                        {
                            int e = html.IndexOf(html[z], z + 1);
                            if (e >= 0) { val = html.Substring(z + 1, e - z - 1); p = e + 1; }
                        }
                        else
                        {
                            int v0 = z; while (z < n && !White(html[z]) && html[z] != '"' && html[z] != '\'' && html[z] != '=' && html[z] != '<' && html[z] != '>' && html[z] != '`') z++;
                            if (z > v0) { val = html.Substring(v0, z - v0); p = z; }
                        }
                    }
                    SetAttr(el, attrs, key, Unescape(val));
                    j = p;
                }
                Append(top, el);
                i = j;
                if (!self && !(!Is(Rt.Get(el, "namespaceURI"), SvgNs, 0, SvgNs.Length) && Void(tag))) stack.Add(el);
            }
        }
        static bool Is(V v, string s, int at, int len) => v.O is string x && x.Length == len && string.CompareOrdinal(x, 0, s, at, len) == 0;
        static bool White(char c) => c == ' ' || c == '\n' || c == '\t' || c == '\r' || c == '\f' || c == '\v' || c == '\u00a0' || c == '\ufeff' || (c > 127 && char.IsWhiteSpace(c));
        static bool Blank(string s) { foreach (char c in s) if (!White(c)) return false; return true; }
        static bool NameChar(char c) => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_' || c == ':' || c == '.' || c == '-';
        static bool Void(string tag) { switch (tag.ToLowerInvariant()) { case "br": case "img": case "input": case "hr": case "meta": case "link": return true; default: return false; } }
        // appendChild of a node just made (no parent yet)
        static void Append(V parent, V node)
        {
            if (Rt.Get(parent, "childNodes").O is JsArray kids) kids.Push(node);
            Rt.Set(node, "parentNode", parent);
        }
        static void SetAttr(V el, JsArray attrs, string k, string v)
        {
            if (k == "style") { Rt.Set(Rt.Get(el, "style"), "cssText", v); return; }
            for (int i = 0; i < attrs.Len; i++) if (attrs.At(i).O is JsArray kv && kv.At(0).O is string ks && ks == k) { kv.SetAt(1, v); return; }
            attrs.Push(new JsArray((V)k, (V)v).V);
        }
        static readonly System.Text.RegularExpressions.Regex Ent = new System.Text.RegularExpressions.Regex("&(#x[0-9a-f]+|#\\d+|[a-z]+);", System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.CultureInvariant);
        static string Unescape(string s)
        {
            if (s.IndexOf('&') < 0) return s;
            return Ent.Replace(s, m =>
            {
                var e = m.Groups[1].Value;
                if (e[0] == '#')
                {
                    bool hex = e[1] == 'x' || e[1] == 'X';
                    double num = 0; foreach (char ch in hex ? e.Substring(2) : e.Substring(1)) { int dg = ch <= '9' ? ch - '0' : (ch | 32) - 'a' + 10; num = num * (hex ? 16 : 10) + dg; }
                    return ((char)(ushort)(uint)(num % 65536)).ToString();
                }
                switch (e) { case "amp": return "&"; case "lt": return "<"; case "gt": return ">"; case "quot": return "\""; case "apos": return "'"; case "nbsp": return "\u00a0"; default: return m.Value; }
            });
        }

        [System.ThreadStatic] static StringBuilder _sb;
        public static string Serialize(V node)
        {
            var sb = _sb ?? (_sb = new StringBuilder(1 << 16));
            if (sb.Length > 0) sb = new StringBuilder(1 << 12);   // (re-entered: a getter serializing inside)
            Write(sb, node);
            var s = sb.ToString();
            if (ReferenceEquals(sb, _sb)) { sb.Clear(); if (sb.Capacity > 1 << 22) _sb = null; }
            return s;
        }

        /// <summary>An element's start tag only ("&lt;g transform=\"..\"&gt;"), as Serialize writes it.
        /// `was`: what it was last time, given back when nothing in it changed (2026-12-27: a yard game's groups are looked at
        /// every frame, most of them as they were: a builder and a string each).</summary>
        public static string StartTag(V node, string was = null)
        {
            var sb = _tag ?? new StringBuilder(1 << 10); _tag = null;   // (taken while it's written: a getter could come here again)
            Write(sb, node, false);
            int n = sb.Length; bool same = was != null && was.Length == n;
            if (same)
            {
                var b = _cssBuf; if (b == null || b.Length < n) _cssBuf = b = new char[System.Math.Max(256, n * 2)];
                sb.CopyTo(0, b, 0, n);
                same = System.MemoryExtensions.SequenceEqual(System.MemoryExtensions.AsSpan(was), new System.ReadOnlySpan<char>(b, 0, n));
            }
            var s = same ? was : sb.ToString();
            sb.Clear(); if (sb.Capacity <= 1 << 14) _tag = sb;
            return s;
        }
        [System.ThreadStatic] static StringBuilder _tag, _css;
        [System.ThreadStatic] static char[] _cssBuf;

        static void Write(StringBuilder sb, V n) => Write(sb, n, true);
        static void Write(StringBuilder sb, V n, bool all)
        {
            var o = n.O as JsObject;
            double type = Rt.ToNum(Rt.Get(n, "nodeType"));
            if (type == 3) { Esc(sb, Rt.ToStr(Rt.Get(n, "data")), false); return; }
            var kids = Rt.Get(n, "childNodes").O as JsArray;
            if (type == 11) { if (kids != null) for (int i = 0; i < kids.Len; i++) Write(sb, kids.At(i)); return; }
            string tag = Rt.ToStr(Rt.Get(n, "localName"));
            sb.Append('<').Append(tag);
            if (Rt.Get(n, "_attrs").O is JsArray attrs)
                for (int i = 0; i < attrs.Len; i++)
                {
                    var kv = attrs.At(i);
                    sb.Append(' ').Append(Rt.ToStr(Rt.GetIdx(kv, 0))).Append("=\"");
                    Esc(sb, Rt.ToStr(Rt.GetIdx(kv, 1)), true);
                    sb.Append('"');
                }
            var st = Rt.Get(n, "style");
            if (st.O is JsObject so && so.N > 0)
            {
                // Style's cssText getter: its own properties (for-in lists those first, in this order) that aren't ''
                // or null, kebab-cased
                // (2026-12-27: into a kept builder, the names read from the object's shape: a list, a builder and a string for
                // each styled element, each time it was written)
                var css = _css ?? new StringBuilder(256); _css = null;
                var shape = so.S;
                if (shape != null && !shape.IntKeys && so.GetType() == typeof(JsObject))
                    for (int i = 0, n0 = shape.N; i < n0; i++) { if ((shape.Flags(i) & 1) == 0) Css(css, shape.K[i], so, st); }
                else foreach (var k in so.OwnKeys(true)) Css(css, k, so, st);
                int cn = css.Length;
                if (cn > 0)
                {
                    var b = _cssBuf; if (b == null || b.Length < cn) _cssBuf = b = new char[System.Math.Max(256, cn * 2)];
                    css.CopyTo(0, b, 0, cn);
                    sb.Append(" style=\""); EscAttr(sb, b, cn); sb.Append('"');
                }
                css.Clear(); if (css.Capacity <= 1 << 14) _css = css;
            }
            sb.Append('>');
            if (!all) return;
            if (kids != null) for (int i = 0; i < kids.Len; i++) Write(sb, kids.At(i));
            sb.Append("</").Append(tag).Append('>');
        }

        static void Css(StringBuilder css, string k, JsObject so, V st)
        {
            var v = so.Get(k, st);
            if ((v.O is string vs && vs.Length == 0) || v.IsNullish) return;
            if (css.Length > 0) css.Append(' ');
            Kebab(css, k); css.Append(": ").Append(Rt.ToStr(v)).Append(';');
        }
        // Esc(sb, text, true) of the first `n` of `b`
        static void EscAttr(StringBuilder sb, char[] b, int n)
        {
            int last = 0;
            for (int i = 0; i < n; i++)
            {
                char c = b[i];
                string e = c == '&' ? "&amp;" : c == '<' ? "&lt;" : c == '>' ? "&gt;" : c == '\u00a0' ? "&nbsp;" : c == '"' ? "&quot;" : null;
                if (e == null) continue;
                sb.Append(b, last, i - last).Append(e);
                last = i + 1;
            }
            sb.Append(b, last, n - last);
        }

        /// <summary>el.querySelector('svg'): the first element named svg under `el`, in document order.</summary>
        public static V FirstSvg(V el)
        {
            var kids = Rt.Get(el, "childNodes").O as JsArray;
            if (kids == null) return V.Null;
            for (int i = 0; i < kids.Len; i++)
            {
                var c = kids.At(i);
                if (!(c.O is JsObject) || Rt.ToNum(Rt.Get(c, "nodeType")) != 1) continue;
                if (string.Equals(Rt.ToStr(Rt.Get(c, "localName")), "svg", System.StringComparison.OrdinalIgnoreCase)) return c;
                var r = FirstSvg(c);
                if (!r.IsNullish) return r;
            }
            return V.Null;
        }

        // kebab(): camelCase to kebab-case, webkit- to -webkit-
        public static void Kebab(StringBuilder sb, string k)
        {
            int start = sb.Length;
            foreach (char c in k) { if (c >= 'A' && c <= 'Z') sb.Append('-').Append((char)(c + 32)); else sb.Append(c); }
            if (sb.Length - start >= 7 && sb[start] == 'w' && sb.ToString(start, 7) == "webkit-") sb.Insert(start, '-');
        }

        // escAttr / escText: & < > (and " in attributes), a no-break space as &nbsp;
        static void Esc(StringBuilder sb, string s, bool attr)
        {
            int last = 0;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                string e = c == '&' ? "&amp;" : c == '<' ? "&lt;" : c == '>' ? "&gt;" : c == ' ' ? "&nbsp;" : c == '"' && attr ? "&quot;" : null;
                if (e == null) continue;
                sb.Append(s, last, i - last).Append(e);
                last = i + 1;
            }
            sb.Append(s, last, s.Length - last);
        }
    }
}
