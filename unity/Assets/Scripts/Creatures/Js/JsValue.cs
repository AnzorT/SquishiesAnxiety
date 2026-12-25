// The values the compiled rig works with (tools/unity/rig/jsc.mjs turns the app's rig scripts into C# that uses these):
// V, one JS value in a struct (a number needs no allocation), and the objects: JsObject (properties in the order they
// were added, as JS keeps them; accessors; a prototype), JsArray, JsFunction. Unity-free, so tools/unity/rig-test runs
// the same code with plain dotnet.
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SquishSquad.Creatures.Js
{
    /// <summary>One JS value (2026-11-30): what it is in B, and for a string or an object, R. B: 0 undefined, 1 null, 2
    /// false, 3 true, 4 a hole, 5 a string, 6 an object, 7 an array, 8 a function; anything else a number, its bits
    /// inverted (so undefined is the default, and no number is 0-15: those would be NaNs no arithmetic makes).</summary>
    public struct V
    {
        internal const long BUndef = 0, BNull = 1, BFalse = 2, BTrue = 3, BHole = 4, BStr = 5, BObj = 6, BArr = 7, BFn = 8;
        internal object R;
        internal long B;

        /// <summary>The string or object it holds (null for the rest).</summary>
        public object O { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => R; }
        /// <summary>A number's value.</summary>
        public double D { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => BitConverter.Int64BitsToDouble(~B); }

        // (IL2CPP gives every store of a reference into a field a write barrier, a local struct's too: an atomic OR into one
        // shared table. A value is made on the stack, which the collector scans anyway, so the reference goes in as bits.)
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static V Make(object r, long b)
        {
            V v = default;
#if ENABLE_IL2CPP && !UNITY_EDITOR
            Unsafe.As<object, long>(ref v.R) = Unsafe.As<object, long>(ref r);
#else
            v.R = r;
#endif
            v.B = b;
            return v;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static V MakeB(long b) { V v = default; v.B = b; return v; }

        public static V Undef { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => default; }
        public static V Null { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => MakeB(BNull); }
        public static V True { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => MakeB(BTrue); }
        public static V False { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => MakeB(BFalse); }
        internal static V HoleV { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => MakeB(BHole); }

        [MethodImpl(MethodImplOptions.AggressiveInlining)] public static implicit operator V(double d) { V v = default; v.B = ~BitConverter.DoubleToInt64Bits(d); return v; }
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public static implicit operator V(string s) => s == null ? Null : Make(s, BStr);
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public static implicit operator V(bool b) { V v = default; v.B = b ? BTrue : BFalse; return v; }
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public static implicit operator V(JsObject o) => o == null ? Null : Make(o, o.Kind);

        public bool IsUndef { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => B == BUndef; }
        public bool IsNullish { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => (ulong)B <= 1; }
        public bool IsNull { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => B == BNull; }
        public bool IsNum { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => (ulong)B > 15; }
        public bool IsStr { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => B == BStr; }
        /// <summary>An object of any kind (a plain one, an array, a function).</summary>
        public bool IsObj { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => (ulong)(B - BObj) <= 2; }
        public bool IsArr { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => B == BArr; }
        public bool IsFn { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => B == BFn; }
        public bool IsBool { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => (ulong)(B - BFalse) <= 1; }
        public bool IsTrue { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => B == BTrue; }
        internal bool IsHole { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => B == BHole; }
        public JsObject Obj => R as JsObject;
        public string Str => R as string;
        // (what B says it is, without a check)
        internal JsObject AsObj { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => Unsafe.As<JsObject>(R); }
        internal JsArray AsArr { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => Unsafe.As<JsArray>(R); }
        internal JsFunction AsFn { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => Unsafe.As<JsFunction>(R); }
        internal string AsStr { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => Unsafe.As<string>(R); }
        public override string ToString() => Rt.ToStr(this);
    }

    /// <summary>A value into an array's or an object's slot.</summary>
    static class Slot
    {
        /// <summary>A number (or any value without a reference) over another is its bits alone: no reference stored, so no
        /// write barrier (most of what the rig stores).</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void Set(ref V slot, V v) { if (v.R == null && slot.R == null) slot.B = v.B; else slot = v; }
        /// <summary>The same into a slot that holds nothing yet.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void Fresh(ref V slot, V v) { if (v.R == null) slot.B = v.B; else slot = v; }
        /// <summary>The same into a struct on the stack (V.Make).</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void Local(ref V slot, V v)
        {
#if ENABLE_IL2CPP && !UNITY_EDITOR
            Unsafe.As<object, long>(ref slot.R) = Unsafe.As<object, long>(ref v.R);
            slot.B = v.B;
#else
            slot = v;
#endif
        }
        internal static V Hole => V.HoleV;
        /// <summary>An accessor kept in a slot (none of JS's values: its R the Accessor).</summary>
        internal static V Acc(Accessor a) => V.Make(a, V.BHole);
        [MethodImpl(MethodImplOptions.AggressiveInlining)] internal static V Of(JsObject o) => V.Make(o, o.Kind);
    }

    /// <summary>A JS function's body: this, the number of arguments, the first four, the rest (null when four or fewer).</summary>
    public delegate V JsFn(V self, int argc, V a0, V a1, V a2, V a3, V[] rest);
    /// <summary>The same for a function jsc.mjs found returning small arrays (`return [x, y]`): its result as a Tup, the
    /// array's elements without the array (JsFunction.FnT).</summary>
    public delegate Tup JsFnT(V self, int argc, V a0, V a1, V a2, V a3, V[] rest);

    /// <summary>A call's value where the caller only reads its elements (`const [a, b] = f()`, `f()[0]`, a const only
    /// ever read as `q[0]`, `q[1]`; jsc.mjs): N 1-3, a fresh array's elements (A, B, C), never made; N 0, the value itself
    /// in A (any value, read the ordinary way: what an ordinary function returned, the same object). The rig's point
    /// functions (`glob = (x, y) => [gx, gy]`) were most of the garbage a frame made (2026-11-26).</summary>
    public struct Tup
    {
        V A, B, C;
        public int N;
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Tup(V a) { this = default; N = 1; Slot.Local(ref A, a); }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Tup(V a, V b) { this = default; N = 2; Slot.Local(ref A, a); Slot.Local(ref B, b); }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Tup(V a, V b, V c) { this = default; N = 3; Slot.Local(ref A, a); Slot.Local(ref B, b); Slot.Local(ref C, c); }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        Tup(V v, bool _) { this = default; Slot.Local(ref A, v); }
        /// <summary>Any value as it is (read through it: GetIdx, its getters, its errors).</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public static Tup Of(V v) => new Tup(v, false);
        /// <summary>`value[i]` (i a whole number from the source).</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public V Get(int i) => N > i ? (i == 0 ? A : i == 1 ? B : C) : N == 0 ? Rt.GetI(A, i) : default;
        /// <summary>As destructuring reads it (`const [a, b] = ...`: the value as a list first, Rt.ListOf).</summary>
        public Tup Listed() => N == 0 ? new Tup(Rt.ListOf(A), false) : this;
        /// <summary>The value itself: the array the function would have returned (a fresh one), or the value.</summary>
        public V ToV() => N == 0 ? A : N == 1 ? Rt.Arr(A) : N == 2 ? Rt.Arr(A, B) : Rt.Arr(A, B, C);
    }

    /// <summary>A variable a named function expression's body reads its own function from.</summary>
    public sealed class Box { public V v; }

    /// <summary>A JS throw (or a TypeError the runtime raises), carrying the thrown value.</summary>
    public sealed class JsThrow : Exception
    {
        public readonly V Value;
        public JsThrow(V v) : base(null) { Value = v; }
        public override string Message
        {
            get
            {
                try
                {
                    if (Value.O is JsObject o && o.GetOwn("message", out var m)) return Rt.ToStr(o.Get("name", Value)) + ": " + Rt.ToStr(m);
                    return Rt.ToStr(Value);
                }
                catch (Exception) { return "(a JS exception)"; }
            }
        }
    }

    sealed class Accessor { public V Get, Set; }

    /// <summary>Which names an object's slots hold, in order (2026-11-30): shared by every object that was given the same
    /// names in the same order, so a read's cache (Rt.IC: the shape and the slot it found the name in) holds for all of
    /// them; before, it held for one object, and three creatures missed each other's. A shared shape never changes: an
    /// object given another name moves to the next shape. An object with many names, or whose names were taken away or
    /// given other flags, has a shape of its own (Own), changed in place where that moves no slot, else replaced.</summary>
    public sealed class Shape
    {
        internal string[] K;
        internal byte[] F;      // (bit 0 not enumerable, 1 accessor, 2 read-only); null: all plain
        internal int N;
        internal bool Own, IntKeys;
        Dictionary<string, int> _idx;
        // the shapes one name on: the first one, then the others
        string _k1; byte _f1; Shape _s1;
        Dictionary<(string, byte), Shape> _more;

        const int SharedMax = 40;   // (more names than this: a shape of the object's own)
        internal Shape() { K = new string[0]; }
        Shape(string[] k, byte[] f, int n) { K = k; F = f; N = n; }

        internal byte Flags(int i) => F == null ? (byte)0 : F[i];

        internal int Find(string k)
        {
            if (N > 8)
            {
                if (_idx == null) { var d = new Dictionary<string, int>(N * 2); for (int i = 0; i < N; i++) d[K[i]] = i; _idx = d; }
                return _idx.TryGetValue(k, out int at) && at < N ? at : -1;   // (a big shared one's may have later names: AddBig)
            }
            var keys = K;
            for (int i = 0; i < N; i++) if (ReferenceEquals(keys[i], k)) return i;
            for (int i = 0; i < N; i++) { var s = keys[i]; if (s.Length == k.Length && string.Equals(s, k)) return i; }
            return -1;
        }

        static bool IsIntKey(string k) => k.Length > 0 && k[0] >= '0' && k[0] <= '9' && Rt.IsIndexKey(k);

        /// <summary>The shape with `k` after these names (this one, when it's the object's own). `literal`: the names of a
        /// literal in the source (Rt.Lit: every object it makes shares the shape), so always a shared one.</summary>
        internal Shape Add(string k, byte flags, bool literal = false)
        {
            if (Own)
            {
                if (N == K.Length) { Array.Resize(ref K, Math.Max(8, N * 2)); if (F != null) Array.Resize(ref F, K.Length); }
                K[N] = k;
                if (flags != 0 && F == null) F = new byte[K.Length];
                if (F != null) F[N] = flags;
                if (_idx != null) _idx[k] = N;
                N++;
                if (!IntKeys && IsIntKey(k)) IntKeys = true;
                return this;
            }
            if (_s1 != null)
            {
                if (_f1 == flags && (ReferenceEquals(_k1, k) || string.Equals(_k1, k))) return _s1;
                if (_more != null && _more.TryGetValue((k, flags), out var m)) return m;
            }
            if (_big) return AddBig(k, flags);
            // (too many names, or too many ways on from here: names that are data, not fields)
            if (!literal && (N >= SharedMax || (N > 0 && _more != null && _more.Count > 64))) { var own = Clone(); own.Own = true; return own.Add(k, flags); }
            var keys = new string[N + 1]; Array.Copy(K, keys, N); keys[N] = k;
            byte[] f = null;
            if (F != null || flags != 0) { f = new byte[N + 1]; if (F != null) Array.Copy(F, f, N); f[N] = flags; }
            var s = new Shape(keys, f, N + 1) { IntKeys = IntKeys || IsIntKey(k) };
            if (_s1 == null) { _k1 = k; _f1 = flags; _s1 = s; }
            else (_more ??= new Dictionary<(string, byte), Shape>())[(k, flags)] = s;
            return s;
        }

        // ---- big shapes shared (round 6, 2026-12-19): the rig copies its pose, ~100 channels, three times a frame for each creature
        // (Object.assign({}, P)). More names than SharedMax: each copy had its own shape, its names and their index built again,
        // ~10 KB for ~1.7 KB of values, and every `P.x` after it missed its cache. A copy now takes its source's shape
        // (Rt.CopyPlain), which is from then on a shared one, never changed; the names a move adds lead on from it, all the
        // shapes of one way on sharing one table of names and one index (each looks no further than its own N).
        bool _big;
        static int _bigs;
        const int BigsMax = 4000;   // (then an object given another name has a shape of its own again)
        internal Shape Share() { if (Own) { Own = false; _big = true; } return this; }
        Shape AddBig(string k, byte flags)
        {
            if (_bigs >= BigsMax || (_more != null && _more.Count > 64)) { var own = Clone(); own.Own = true; return own.Add(k, flags); }
            _bigs++;
            Shape s;
            if (flags == 0 && F == null && N > 8 && N < K.Length && K[N] == null)
            {
                Find(k);   // (the index is there)
                K[N] = k; _idx[k] = N;
                s = new Shape(K, null, N + 1) { _idx = _idx };
            }
            else
            {
                var keys = new string[N + 16]; Array.Copy(K, keys, N); keys[N] = k;
                byte[] f = null;
                if (F != null || flags != 0) { f = new byte[N + 16]; if (F != null) Array.Copy(F, f, N); f[N] = flags; }
                s = new Shape(keys, f, N + 1);
            }
            s._big = true; s.IntKeys = IntKeys || IsIntKey(k);
            if (_s1 == null) { _k1 = k; _f1 = flags; _s1 = s; }
            else (_more ??= new Dictionary<(string, byte), Shape>())[(k, flags)] = s;
            return s;
        }
        /// <summary>The names as for-in gives them, kept (an own shape changed in place has another N). Only read.</summary>
        internal V[] ForIn;

        Shape Clone() => new Shape((string[])K.Clone(), F == null ? null : (byte[])F.Clone(), N) { IntKeys = IntKeys };

        /// <summary>A shape of the object's own without slot i (a new one: the caches of the old one miss).</summary>
        internal Shape Without(int i)
        {
            var s = Clone(); s.Own = true;
            s.N--;
            Array.Copy(s.K, i + 1, s.K, i, s.N - i); s.K[s.N] = null;
            if (s.F != null) { Array.Copy(s.F, i + 1, s.F, i, s.N - i); s.F[s.N] = 0; }
            return s;
        }
        /// <summary>A shape of the object's own with slot i's flags set.</summary>
        internal Shape WithFlags(int i, byte flags)
        {
            if (Flags(i) == flags) return this;
            var s = Clone(); s.Own = true;
            if (s.F == null) s.F = new byte[s.K.Length];
            s.F[i] = flags;
            return s;
        }
    }

    public class JsObject
    {
        // own properties in the order they were made: their names in S (null: none yet), their values in Vs
        internal Shape S;
        internal V[] Vs;
        JsObject _proto;
        internal readonly byte Kind;      // (V.B: 6 a plain object, 7 an array, 8 a function)
        bool _noProto;
        public bool Extensible = true;
        /// <summary>Objects whose own properties aren't all in the slots (arrays' length and items, functions'
        /// prototype, strings...): GetSpecial / SetSpecial are asked first.</summary>
        internal bool Special;

        // (the prototype the kind has unless given another: not stored, so a new array or closure stores no reference for it)
        public JsObject Proto
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => _proto ?? KindProto();
            set { _proto = value; _noProto = value == null; }
        }
        JsObject KindProto() => _noProto ? null : Kind == 6 ? Rt.ObjectProto : Kind == 7 ? Rt.ArrayProto : Rt.FunctionProto;
        internal JsObject RawProto { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => _proto; }

        /// <summary>(JsArray, JsFunction: the kind's own prototype)</summary>
        internal JsObject(byte kind, bool special) { Kind = kind; Special = special; }
        /// <summary>A plain object of Object.prototype (a literal).</summary>
        internal JsObject(Shape s, V[] vs) { Kind = 6; S = s; Vs = vs; }
        public JsObject(JsObject proto) { Kind = 6; SetProto(proto); }
        public JsObject(JsObject proto, int cap) { Kind = 6; SetProto(proto); if (cap > 0) Vs = new V[cap]; }
        void SetProto(JsObject proto)
        {
            if (proto == null) _noProto = true;
            else if (!ReferenceEquals(proto, Rt.ObjectProto)) _proto = proto;
        }

        public virtual string ClassName => "Object";
        public V V { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => Slot.Of(this); }

        // ---------- own slots
        internal int N => S == null ? 0 : S.N;
        internal string KeyAt(int i) => S.K[i];
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal int Find(string k) => S == null ? -1 : S.Find(k);
        internal int AddSlot(string k, V v, byte flags)
        {
            var s = S ?? Rt.EmptyShape;
            int n = s.N;
            if (Vs == null) Vs = new V[6];
            else if (n == Vs.Length) Array.Resize(ref Vs, n < 3 ? 6 : n * 2);
            Slot.Set(ref Vs[n], v);
            var t = s.Add(k, flags);
            if (!ReferenceEquals(t, S)) S = t;
            return n;
        }
        internal void RemoveSlot(int i)
        {
            S = S.Without(i);
            int n = S.N;
            Array.Copy(Vs, i + 1, Vs, i, n - i);
            Vs[n] = default;
        }
        internal byte FlagsAt(int i) => S.Flags(i);
        internal void SetFlags(int i, byte f) { var s = S.WithFlags(i, f); if (!ReferenceEquals(s, S)) S = s; }
        /// <summary>Whether it has an own enumerable property (for-in walks its prototypes only when they do).</summary>
        internal virtual bool HasEnumerable()
        {
            if (S == null) return false;
            if (S.F == null) return S.N > 0;
            for (int i = 0; i < S.N; i++) if ((S.F[i] & 1) == 0) return true;
            return false;
        }

        /// <summary>An own property's value (an accessor's getter called on this object).</summary>
        public virtual bool GetOwn(string k, out V v)
        {
            int i = Find(k);
            if (i < 0) { v = default; return false; }
            v = (FlagsAt(i) & 2) != 0 ? CallGetter(Vs[i], Slot.Of(this)) : Vs[i];
            return true;
        }
        public virtual bool HasOwn(string k) => Find(k) >= 0;

        internal static V CallGetter(V acc, V receiver)
        {
            var a = (Accessor)acc.R;
            return a.Get.IsFn ? a.Get.AsFn.Fn(receiver, 0, default, default, default, default, null) : default;
        }

        /// <summary>[[Get]]: own, then the prototypes', accessors called on `receiver`.</summary>
        public virtual V Get(string k, V receiver)
        {
            for (var o = this; o != null; o = o.Proto)
            {
                if (o.Special) { if (o.GetSpecial(k, receiver, out var sv)) return sv; }
                int i = o.Find(k);
                if (i >= 0) return (o.FlagsAt(i) & 2) != 0 ? CallGetter(o.Vs[i], receiver) : o.Vs[i];
            }
            return default;
        }
        public V Get(string k) => Get(k, Slot.Of(this));

        internal virtual bool GetSpecial(string k, V receiver, out V v) { v = default; return false; }
        internal virtual bool SetSpecial(string k, V v) => false;

        /// <summary>[[Set]]: an own data property is written; else a setter up the chain is called, a read-only one
        /// refuses, or a new own property is made.</summary>
        public virtual void Set(string k, V v)
        {
            if (Special && SetSpecial(k, v)) return;
            int i = Find(k);
            if (i >= 0)
            {
                byte f = FlagsAt(i);
                if (f == 0) { Slot.Set(ref Vs[i], v); return; }
                if ((f & 2) != 0) { CallSetter(Vs[i], v); return; }
                if ((f & 4) == 0) Vs[i] = v;
                return;
            }
            for (var o = Proto; o != null; o = o.Proto)
            {
                int j = o.Find(k);
                if (j < 0) continue;
                byte f = o.FlagsAt(j);
                if ((f & 2) != 0) { CallSetter(o.Vs[j], v); return; }
                if ((f & 4) != 0) return;
                break;
            }
            if (!Extensible) return;
            AddSlot(k, v, 0);
        }
        void CallSetter(V acc, V v)
        {
            var a = (Accessor)acc.R;
            if (a.Set.IsFn) a.Set.AsFn.Fn(Slot.Of(this), 1, v, default, default, default, null);
        }

        /// <summary>Makes or replaces an own data property (an object literal's, defineProperty's).</summary>
        public void Put(string k, V v, byte flags = 0)
        {
            int i = Find(k);
            if (i >= 0) { Vs[i] = v; if (FlagsAt(i) != flags && (flags != 0 || S.F != null)) SetFlags(i, flags); return; }
            AddSlot(k, v, flags);
        }
        internal Accessor AccessorAt(int i) => (Accessor)Vs[i].R;
        public void PutAccessor(string k, V getter, V setter, bool enumerable)
        {
            int i = Find(k);
            byte fl = (byte)(2 | (enumerable ? 0 : 1));
            if (i >= 0 && (FlagsAt(i) & 2) != 0)
            {
                var a = AccessorAt(i);
                if (!getter.IsUndef) a.Get = getter;
                if (!setter.IsUndef) a.Set = setter;
                return;
            }
            var acc = Slot.Acc(new Accessor { Get = getter, Set = setter });
            if (i >= 0) { Vs[i] = acc; SetFlags(i, fl); return; }
            AddSlot(k, acc, fl);
        }

        public virtual bool Delete(string k)
        {
            int i = Find(k);
            if (i >= 0) RemoveSlot(i);
            return true;
        }

        /// <summary>Own string keys in JS order: array indexes ascending, then the rest as they were made.</summary>
        public virtual List<string> OwnKeys(bool enumerableOnly)
        {
            var s = S;
            var l = new List<string>(N);
            if (s == null) return l;
            for (int i = 0; i < s.N; i++) if (!enumerableOnly || (s.Flags(i) & 1) == 0) l.Add(s.K[i]);
            if (s.IntKeys) SortIndexKeys(l);
            return l;
        }
        internal static void SortIndexKeys(List<string> l)
        {
            var idx = new List<(double, string)>(); var rest = new List<string>();
            foreach (var k in l) { if (Rt.IsIndexKey(k)) idx.Add((double.Parse(k, System.Globalization.CultureInfo.InvariantCulture), k)); else rest.Add(k); }
            if (idx.Count == 0) return;
            idx.Sort((a, b) => a.Item1.CompareTo(b.Item1));
            l.Clear(); foreach (var p in idx) l.Add(p.Item2); l.AddRange(rest);
        }

        // ---------- the compiled code's object-literal builder (NewObj(n).Put(...).Getter(...).V)
        public JsObject Put(string k, V v) { Put(k, v, 0); return this; }
        public JsObject PutK(V k, V v) { Put(Rt.ToKey(k), v, 0); return this; }
        public JsObject Getter(string k, V f) { PutAccessor(k, f, default, true); return this; }
        public JsObject Setter(string k, V f) { PutAccessor(k, default, f, true); return this; }
        public JsObject GetterK(V k, V f) => Getter(Rt.ToKey(k), f);
        public JsObject SetterK(V k, V f) => Setter(Rt.ToKey(k), f);
        public JsObject Spread(V src)
        {
            if (Rt.CopyPlain(this, src.O as JsObject)) return this;
            if (src.O is JsObject o) foreach (var k in o.OwnKeys(true)) Put(k, o.Get(k, src), 0);
            else if (src.O is string s) for (int i = 0; i < s.Length; i++) Put(Rt.IndexKey(i), s[i].ToString(), 0);
            return this;
        }
    }

    public sealed class JsArray : JsObject
    {
        // The elements: up to three in the array itself (_e0-_e2, _a null), more in _a. Most of the rig's arrays are a
        // point or a keyframe ([x, y], [t, v, 'io']); the realm keeps ~750,000 keyframes from boot, and a separate V[]
        // for each was half its objects, each one more for the collector to mark (2026-11-26). A is _a, made from the
        // three the first time code wants the array itself (the built-ins that copy, sort, splice).
        V[] _a;
        V _e0, _e1, _e2;
        internal int Len;
        // (2026-12-21) A keyframe track kept packed (Natives.PackTracks: the creatures' moves, after the boot): Len keyframes
        // as [t, v, ease] triples of plain numbers, the ease an index into Natives.Eases (-1: a keyframe of two). One array
        // of numbers in place of a JsArray a keyframe: the collector marks one object, not ~13, and never looks inside it.
        // rive-rig's kv reads it as it is (Natives.KvWrap); anything else that touches an element gets the keyframes back
        // first (Unpack: the same values as new arrays), and the track is an ordinary array from then on. The numbers are
        // kept in _e0 (its R the double[], its B PK; _a null), not a field of their own: every array would be 8 bytes more,
        // the rig's garbage too.
        const long PK = 14;
        bool IsPk { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => _a == null && _e0.B == PK; }
        /// <summary>The packed keyframes (null: an ordinary array).</summary>
        internal double[] Packed { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => _a == null && _e0.B == PK ? Unsafe.As<double[]>(_e0.R) : null; }
        public JsArray() : base(7, true) { }
        public JsArray(int cap) : base(7, true) { if (cap > 3) _a = new V[cap]; }
        public JsArray(V[] items) : base(7, true) { _a = items; Len = items.Length; }
        public JsArray(V a) : base(7, true) { Slot.Fresh(ref _e0, a); Len = 1; }
        public JsArray(V a, V b) : base(7, true) { Slot.Fresh(ref _e0, a); Slot.Fresh(ref _e1, b); Len = 2; }
        public JsArray(V a, V b, V c) : base(7, true) { Slot.Fresh(ref _e0, a); Slot.Fresh(ref _e1, b); Slot.Fresh(ref _e2, c); Len = 3; }
        public override string ClassName => "Array";
        public int Count => Len;

        /// <summary>The elements as one array (made from the inline three on first use; length at least Len).</summary>
        internal V[] A { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => _a ?? (Len == 0 ? Rt.NoKeys : Spill(0)); }
        V[] Spill(int need)
        {
            if (_e0.B == PK) { Unpack(); if (_a.Length < need) Array.Resize(ref _a, need); return _a; }
            var a = new V[Math.Max(Math.Max(4, need), Len)];
            if (Len > 0) a[0] = _e0;
            if (Len > 1) a[1] = _e1;
            if (Len > 2) a[2] = _e2;
            _e0 = _e1 = _e2 = default;
            return _a = a;
        }
        /// <summary>Element i as stored (a hole too), i below Len.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal V Raw(int i) => _a != null ? _a[i] : _e0.B == PK ? Spill(0)[i] : i == 0 ? _e0 : i == 1 ? _e1 : _e2;

        /// <summary>Keeps this array's keyframes packed, if it is a plain track: every element a plain array [t, v] or
        /// [t, v, 'ease'] (numbers, then a string), nothing else on either. False and unchanged otherwise.</summary>
        internal bool TryPack()
        {
            int n = Len;
            if (IsPk) return true;
            if (n == 0 || N != 0 || !Extensible || Proto != Rt.ArrayProto) return false;
            for (int i = 0; i < n; i++)
            {
                var e = Raw(i);
                if (e.B != V.BArr) return false;
                var k = e.AsArr;
                if (k.IsPk || k.N != 0 || !k.Extensible || k.Proto != Rt.ArrayProto || (k.Len != 2 && k.Len != 3)) return false;
                if (!k.Raw(0).IsNum || !k.Raw(1).IsNum || (k.Len == 3 && !k.Raw(2).IsStr)) return false;
            }
            var p = new double[n * 3];
            for (int i = 0; i < n; i++)
            {
                var k = Raw(i).AsArr;
                p[i * 3] = k.Raw(0).D; p[i * 3 + 1] = k.Raw(1).D; p[i * 3 + 2] = k.Len == 3 ? Natives.EaseCode(k.Raw(2).AsStr) : -1;
            }
            _a = null; _e1 = _e2 = default;
            _e0 = V.Make(p, PK);
            return true;
        }
        /// <summary>The keyframes back as arrays, as they were packed; an ordinary array from then on.</summary>
        void Unpack()
        {
            var p = Unsafe.As<double[]>(_e0.R); int n = Len;
            _e0 = default;
            var a = new V[Math.Max(4, n)];
            for (int i = 0; i < n; i++)
            {
                double e = p[i * 3 + 2];
                var k = e < 0 ? new JsArray((V)p[i * 3], (V)p[i * 3 + 1]) : new JsArray((V)p[i * 3], (V)p[i * 3 + 1], (V)Natives.Eases[(int)e]);
                a[i] = Slot.Of(k);
            }
            _a = a;
            System.Threading.Interlocked.Increment(ref Natives.Unpacked);
        }
        void SetInline(int i, V v) { if (i == 0) Slot.Set(ref _e0, v); else if (i == 1) Slot.Set(ref _e1, v); else Slot.Set(ref _e2, v); }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public V At(int i) { if ((uint)i < (uint)Len) { var v = Raw(i); return v.IsHole ? default : v; } return default; }
        internal bool HasAt(int i) => (uint)i < (uint)Len && !Raw(i).IsHole;
        // (4 first, then doubling: most pushed lists are short, a frame's points, a track's few keyframes; 16 first made
        // 280 bytes for every 2-point list)
        public void Push(V v)
        {
            if (IsPk) Spill(0);
            int n = Len;
            if (_a == null)
            {
                if (n < 3) { SetInline(n, v); Len = n + 1; return; }
                Spill(4);
            }
            if (n == _a.Length) Array.Resize(ref _a, n < 4 ? 4 : n * 2);
            Slot.Set(ref _a[n], v);
            Len = n + 1;
        }
        public void SetAt(int i, V v)
        {
            if (IsPk) Spill(0);
            if (_a == null)
            {
                if (i < 3) { for (int j = Len; j < i; j++) SetInline(j, Slot.Hole); SetInline(i, v); if (i >= Len) Len = i + 1; return; }
                Spill(i + 1);
            }
            if (i < Len) { Slot.Set(ref _a[i], v); return; }
            if (i >= _a.Length) Array.Resize(ref _a, Math.Max(i + 1, Math.Max(4, _a.Length * 2)));
            for (int j = Len; j < i; j++) _a[j] = Slot.Hole;
            Slot.Set(ref _a[i], v); Len = i + 1;
        }
        public void SetLength(int n)
        {
            if (IsPk) Spill(0);
            if (_a == null)
            {
                if (n <= 3)
                {
                    if (n < Len) { for (int j = n; j < Len; j++) SetInline(j, default); Len = n; return; }
                    for (int j = Len; j < n; j++) SetInline(j, Slot.Hole);
                    Len = n; return;
                }
                Spill(n);
            }
            if (n < Len) { Array.Clear(_a, n, Len - n); Len = n; return; }
            if (n > _a.Length) Array.Resize(ref _a, n);
            for (int j = Len; j < n; j++) _a[j] = Slot.Hole;
            Len = n;
        }
        internal override bool GetSpecial(string k, V receiver, out V v)
        {
            if (k.Length == 6 && k == "length") { v = Len; return true; }
            if (k.Length > 0 && k[0] >= '0' && k[0] <= '9' && Rt.IsIndexKey(k)) { int i = int.Parse(k, System.Globalization.CultureInfo.InvariantCulture); v = At(i); return HasAt(i); }
            v = default; return false;
        }
        internal override bool SetSpecial(string k, V v)
        {
            if (k == "length") { SetLength((int)Rt.ToUint32(Rt.ToNum(v))); return true; }
            if (k.Length > 0 && k[0] >= '0' && k[0] <= '9' && Rt.IsIndexKey(k)) { SetAt(int.Parse(k, System.Globalization.CultureInfo.InvariantCulture), v); return true; }
            return false;
        }
        public override bool GetOwn(string k, out V v) { if (GetSpecial(k, Slot.Of(this), out v)) return true; return base.GetOwn(k, out v); }
        public override bool HasOwn(string k) => GetSpecial(k, default, out _) || base.HasOwn(k);
        public override bool Delete(string k)
        {
            if (k.Length > 0 && k[0] >= '0' && k[0] <= '9' && Rt.IsIndexKey(k)) { int i = int.Parse(k, System.Globalization.CultureInfo.InvariantCulture); if (i < Len) { if (IsPk) Spill(0); if (_a != null) _a[i] = Slot.Hole; else SetInline(i, Slot.Hole); } return true; }
            return base.Delete(k);
        }
        internal override bool HasEnumerable() => Len > 0 || base.HasEnumerable();
        public override List<string> OwnKeys(bool enumerableOnly)
        {
            var l = new List<string>(Len + N);
            for (int i = 0; i < Len; i++) if (!Raw(i).IsHole) l.Add(Rt.IndexKey(i));
            if (!enumerableOnly) l.Add("length");
            l.AddRange(base.OwnKeys(enumerableOnly));
            return l;
        }
    }

    public sealed class JsFunction : JsObject
    {
        public readonly JsFn Fn;
        /// <summary>A function returning small arrays (jsc.mjs): its body, giving the elements (Tup); Fn makes the array
        /// from them. Null for every other function.</summary>
        public readonly JsFnT FnT;
        public readonly string Name;
        /// <summary>A built-in constructor's own `new` (Map, Set, Promise...); null: the ordinary one.</summary>
        public Func<JsFunction, int, V, V, V, V, V[], V> Ctor;
        public readonly int Arity;
        /// <summary>(jsc.mjs KNOWN) an exported number helper's id; 0 for the rest.</summary>
        public int KnownId;
        public readonly bool Arrow;
        bool _protoMade;
        public JsFunction(JsFn fn, int arity, string name, bool arrow, bool native = false) : base(8, true)
        {
            Fn = fn; Arity = arity; Name = name ?? ""; Arrow = arrow; _protoMade = arrow || native;
        }
        public JsFunction(JsFnT fn, int arity, string name, bool arrow) : base(8, true)
        {
            FnT = fn; Fn = Boxed; Arity = arity; Name = name ?? ""; Arrow = arrow; _protoMade = arrow;
        }
        V Boxed(V self, int argc, V a0, V a1, V a2, V a3, V[] rest) => FnT(self, argc, a0, a1, a2, a3, rest).ToV();
        public override string ClassName => "Function";
        void MakeProto()
        {
            _protoMade = true;
            if (Find("prototype") >= 0) return;
            var p = new JsObject(Rt.ObjectProto);
            p.Put("constructor", Slot.Of(this), 1);
            Put("prototype", p.V, 1);
        }
        internal override bool GetSpecial(string k, V receiver, out V v)
        {
            if (!_protoMade && k == "prototype") MakeProto();
            if (k == "length" && Find("length") < 0) { v = Arity; return true; }
            if (k == "name" && Find("name") < 0) { v = Name; return true; }
            v = default; return false;
        }
        internal override bool SetSpecial(string k, V v)
        {
            if (!_protoMade && k == "prototype") _protoMade = true;
            return false;
        }
        public override bool HasOwn(string k) => k == "length" || k == "name" || (k == "prototype" && !Arrow) || base.HasOwn(k);
    }

    /// <summary>A class (the one in rive-rig.js: Fol): its constructor, methods on its prototype.</summary>
    public sealed class ClassBuilder
    {
        readonly JsFunction _f;
        public ClassBuilder(JsFunction f) { _f = f; }
        JsObject Proto => (JsObject)_f.Get("prototype").R;
        public ClassBuilder Method(V k, V fn) { Proto.Put(Rt.ToKey(k), fn, 1); return this; }
        public ClassBuilder Static(V k, V fn) { _f.Put(Rt.ToKey(k), fn, 1); return this; }
        public ClassBuilder ProtoGetter(V k, V fn) { Proto.PutAccessor(Rt.ToKey(k), fn, default, false); return this; }
        public ClassBuilder ProtoSetter(V k, V fn) { Proto.PutAccessor(Rt.ToKey(k), default, fn, false); return this; }
        public V V => Slot.Of(_f);
    }

    /// <summary>An array literal with spreads: [a, ...b, c].</summary>
    public sealed class ArrBuilder
    {
        readonly JsArray _a = new JsArray();
        public ArrBuilder Add(V v) { _a.Push(v); return this; }
        public ArrBuilder Spread(V v)
        {
            if (v.IsArr) { var s = v.AsArr; for (int i = 0; i < s.Len; i++) _a.Push(s.At(i)); }
            else foreach (var x in Rt.Iterate(v)) _a.Push(x);
            return this;
        }
        public V V => Slot.Of(_a);
        internal JsArray Array => _a;
    }
}
