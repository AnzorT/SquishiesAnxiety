// Strings built without the garbage: the rig writes its path data as `s += r2(x) + ' ' + r2(y) + ' '` point after
// point, which in C# would copy the whole string at every step and make a string for every number. jsc.mjs gives such
// a variable (a let that's only ever a string added to) a JsStrBuf: the parts, numbers too, written into one growing
// buffer, the string made once when it's read. A concatenation `'M' + x + ' ' + y` is written the same way into a
// buffer lent for the expression (Cat.Begin ... End). Same characters as JS's + (numbers as Number::toString).
using System;
using System.Runtime.CompilerServices;

namespace SquishSquad.Creatures.Js
{
    public sealed class JsStrBuf
    {
        char[] _b;
        int _n;
        string _s;
        public JsStrBuf(string init) { _b = new char[Math.Max(64, init.Length * 2)]; Append(init); _s = init; }
        JsStrBuf(int cap) { _b = new char[cap]; }
        JsStrBuf(char[] b) { _b = b; _local = true; }

        // ---- a local's buffer, lent (jsc.mjs: a `let s = ''` only ever added to that no closure uses, so it's dead once
        // its function returns): from a pool, and back to it as it grows and when the host starts the next frame (no
        // function is running then: ResetCat). The rig's path data was a fresh buffer for every path, doubled and
        // copied as it grew, every frame: a sixth of the frame's garbage (2026-11-26).
        readonly bool _local;
        [ThreadStatic] static System.Collections.Generic.Stack<char[]>[] _pool;
        [ThreadStatic] static System.Collections.Generic.List<JsStrBuf> _locals;
        static char[] Take(int min)
        {
            int k = 0; while ((64 << k) < min && k < 24) k++;
            var p = _pool ??= new System.Collections.Generic.Stack<char[]>[25];
            var s = p[k];
            return s != null && s.Count > 0 ? s.Pop() : new char[64 << k];
        }
        static void Give(char[] b)
        {
            int k = 0; while ((64 << k) < b.Length && k < 24) k++;
            if ((64 << k) != b.Length) return;   // (not one of the pool's sizes)
            var p = _pool ??= new System.Collections.Generic.Stack<char[]>[25];
            (p[k] ??= new System.Collections.Generic.Stack<char[]>()).Push(b);
        }
        public static JsStrBuf Local(string init)
        {
            var b = new JsStrBuf(Take(Math.Max(64, init.Length * 2)));
            b.Append(init); b._s = init;
            (_locals ??= new System.Collections.Generic.List<JsStrBuf>()).Add(b);
            return b;
        }

        /// <summary>The string so far (made once until the next part is added).</summary>
        public string Str => _s ?? (_s = new string(_b, 0, _n));
        public int Length => _n;

        void Append(string s)
        {
            int k = s.Length;
            if (_n + k > _b.Length) Grow(k);
            s.CopyTo(0, _b, _n, k);
            _n += k;
        }
        void Grow(int k)
        {
            int want = Math.Max(_b.Length * 2, _n + k + 16);
            var nb = _local ? Take(want) : new char[want];
            Array.Copy(_b, nb, _n);
            if (_local) Give(_b);
            _b = nb;
        }
        internal void Put(char c) { if (_n == _b.Length) Grow(1); _b[_n++] = c; }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public JsStrBuf S(string s) { _s = null; Append(s); return this; }
        public JsStrBuf N(double d) { _s = null; JsNumber.Write(this, d); return this; }
        public JsStrBuf V(V v)
        {
            _s = null;
            if (v.IsNum) JsNumber.Write(this, v.D);
            else if (v.IsStr) Append(v.AsStr);
            else Append(Rt.ToStr(v));
            return this;
        }
        public JsStrBuf B(bool b) { _s = null; Append(b ? "true" : "false"); return this; }
        /// <summary>s = value: the buffer starts again.</summary>
        public JsStrBuf Set(string s) { _n = 0; Append(s); _s = s; return this; }

        // ---- a concatenation's buffer: a stack, as concatenations nest (a part can be a call that concatenates)
        [ThreadStatic] static JsStrBuf[] _cat;
        [ThreadStatic] static int _depth;
        public static JsStrBuf Begin()
        {
            var c = _cat ?? (_cat = new JsStrBuf[16]);
            if (_depth >= c.Length) Array.Resize(ref _cat, c.Length * 2);
            var b = _cat[_depth] ?? (_cat[_depth] = new JsStrBuf(256));
            _depth++;
            b._n = 0; b._s = null;
            return b;
        }
        /// <summary>The concatenation's string; its buffer goes back.</summary>
        public string End() { if (_depth > 0) _depth--; return new string(_b, 0, _n); }
        /// <summary>No concatenation is half done (a throw in the middle of one leaves its buffer lent), and the locals'
        /// buffers go back to the pool (their functions have returned): the host calls this between frames, with no
        /// function of the realm running.</summary>
        public static void ResetCat()
        {
            _depth = 0;
            ReleaseLocals();
        }
        /// <summary>The locals' buffers back to the pool: only when no compiled function is running (between frames,
        /// after a call into the realm returns: RigThread).</summary>
        public static void ReleaseLocals()
        {
            var l = _locals;
            if (l == null || l.Count == 0) return;
            for (int i = 0; i < l.Count; i++) { var b = l[i]; if (b._b != null) Give(b._b); b._b = null; }
            l.Clear();
        }
    }

    /// <summary>for-of without an enumerator object for arrays (the common case): a struct foreach can use.</summary>
    public struct JsIter
    {
        readonly JsArray _a;
        readonly System.Collections.Generic.IEnumerator<V> _e;
        int _i;
        public JsIter(V v)
        {
            _a = v.IsArr ? v.AsArr : null; _i = -1;
            _e = _a == null ? Rt.Iterate(v).GetEnumerator() : null;
        }
        public JsIter GetEnumerator() => this;
        // (an array's element read when the loop asks for it, right after MoveNext, as the array iterator's next() reads
        // it; not kept in a field: IL2CPP gives every V stored into one a write barrier, V.op_Implicit)
        public bool MoveNext() => _a != null ? ++_i < _a.Len : _e.MoveNext();
        public V Current => _a != null ? _a.At(_i) : _e.Current;
    }
}
