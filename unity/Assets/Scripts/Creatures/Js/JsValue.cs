// The values the compiled rig works with (tools/unity/rig/jsc.mjs turns the app's rig scripts into C# that uses these):
// V, one JS value in a struct (a number needs no allocation), and the objects: JsObject (properties in the order they
// were added, as JS keeps them; accessors; a prototype), JsArray, JsFunction. Unity-free, so tools/unity/rig-test runs
// the same code with plain dotnet.
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SquishSquad.Creatures.Js
{
    /// <summary>What a V holds besides strings and objects (compared by reference).</summary>
    public sealed class Tag
    {
        public static readonly Tag Num = new Tag(), Null = new Tag(), True = new Tag(), False = new Tag(), Hole = new Tag();
    }

    /// <summary>One JS value: undefined (O null), a number (O Tag.Num, D), null, a boolean, a string or an object.</summary>
    public struct V
    {
        public readonly object O;
        // (not readonly, nor the struct: a number is made by copying NumV and setting D, below; nothing else sets it)
        public double D;
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public V(object o, double d) { O = o; D = d; }

        public static readonly V Undef = default;
        public static readonly V Null = new V(Tag.Null, 0);
        public static readonly V True = new V(Tag.True, 1);
        public static readonly V False = new V(Tag.False, 0);
        internal static readonly V HoleV = new V(Tag.Hole, 0);
        static readonly V NumV = new V(Tag.Num, 0);

        // A number: NumV copied (a whole struct into a local) and its D set, not the constructor. IL2CPP gives every store
        // of a reference into a field a write barrier (the incremental collector's: an atomic OR into one shared table,
        // GC_dirty), a field of a local struct too, so `new V(Tag.Num, d)` paid one for every number the compiled rig
        // made: 2026-11-27, simpleperf on the A15 in Squish Hop, ~10% of the rig's thread in that atomic alone.
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public static implicit operator V(double d) { V v = NumV; v.D = d; return v; }
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public static implicit operator V(string s) => s == null ? Null : new V(s, 0);
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public static implicit operator V(bool b) => b ? True : False;
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public static implicit operator V(JsObject o) => o == null ? Null : new V(o, 0);

        public bool IsUndef { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => O == null; }
        public bool IsNullish { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => O == null || O == Tag.Null; }
        public bool IsNum { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => O == Tag.Num; }
        public bool IsStr => O is string;
        public bool IsObj => O is JsObject;
        public bool IsBool => O == Tag.True || O == Tag.False;
        internal bool IsHole => O == Tag.Hole;
        public JsObject Obj => O as JsObject;
        public string Str => O as string;
        public override string ToString() => Rt.ToStr(this);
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
        // Elements that are all numbers are kept as doubles (X, Y, Z; Nums), the rest as values (A, B, C): IL2CPP gives
        // every reference stored into a field a write barrier (V.op_Implicit), and the point functions return numbers.
        // Made by `this = default` (a memset: no barrier) and then only the fields used.
        V A, B, C;
        double X, Y, Z;
        bool Nums;
        public int N;
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Tup(V a)
        {
            this = default; N = 1;
            if (a.O == Tag.Num) { Nums = true; X = a.D; } else A = a;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Tup(V a, V b)
        {
            this = default; N = 2;
            if (a.O == Tag.Num && b.O == Tag.Num) { Nums = true; X = a.D; Y = b.D; } else { A = a; B = b; }
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Tup(V a, V b, V c)
        {
            this = default; N = 3;
            if (a.O == Tag.Num && b.O == Tag.Num && c.O == Tag.Num) { Nums = true; X = a.D; Y = b.D; Z = c.D; } else { A = a; B = b; C = c; }
        }
        Tup(V v, bool _) { this = default; A = v; }
        /// <summary>Any value as it is (read through it: GetIdx, its getters, its errors).</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public static Tup Of(V v) => new Tup(v, false);
        /// <summary>`value[i]` (i a whole number from the source).</summary>
        public V Get(int i) => N == 0 ? Rt.GetIdx(A, i) : i >= N ? default : Nums ? (V)(i == 0 ? X : i == 1 ? Y : Z) : i == 0 ? A : i == 1 ? B : C;
        /// <summary>As destructuring reads it (`const [a, b] = ...`: the value as a list first, Rt.ListOf).</summary>
        public Tup Listed() => N == 0 ? new Tup(Rt.ListOf(A), false) : this;
        /// <summary>The value itself: the array the function would have returned (a fresh one), or the value.</summary>
        public V ToV() => N == 0 ? A : N == 1 ? Rt.Arr(Get(0)) : N == 2 ? Rt.Arr(Get(0), Get(1)) : Rt.Arr(Get(0), Get(1), Get(2));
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

    public class JsObject
    {
        public JsObject Proto;
        // own properties in the order they were made: keys, values, flags (bit 0 not enumerable, 1 accessor, 2 read-only)
        internal string[] K;
        internal V[] Vs;
        internal byte[] F;
        internal int N;
        Dictionary<string, int> _idx;
        bool _intKeys;

        public JsObject(JsObject proto) { Proto = proto; }
        public JsObject(JsObject proto, int cap) { Proto = proto; if (cap > 0) { K = new string[cap]; Vs = new V[cap]; } }

        public virtual string ClassName => "Object";
        public V V => new V(this, 0);

        // ---------- own slots
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal int Find(string k)
        {
            if (_idx != null) return _idx.TryGetValue(k, out int i) ? i : -1;
            var keys = K;
            for (int i = 0; i < N; i++) { var s = keys[i]; if ((object)s == k || (s.Length == k.Length && string.Equals(s, k))) return i; }
            return -1;
        }
        internal int AddSlot(string k, V v, byte flags)
        {
            if (K == null) { K = new string[6]; Vs = new V[6]; }
            else if (N == K.Length) { Array.Resize(ref K, N * 2); Array.Resize(ref Vs, N * 2); if (F != null) Array.Resize(ref F, N * 2); }
            K[N] = k; Vs[N] = v;
            if (flags != 0) { if (F == null) F = new byte[K.Length]; F[N] = flags; }
            else if (F != null) F[N] = 0;
            if (_idx != null) _idx[k] = N;
            else if (N >= 12) { _idx = new Dictionary<string, int>(N * 2); for (int i = 0; i <= N; i++) _idx[K[i]] = i; }
            if (!_intKeys && k.Length > 0 && k[0] >= '0' && k[0] <= '9' && Rt.IsIndexKey(k)) _intKeys = true;
            return N++;
        }
        internal void RemoveSlot(int i)
        {
            N--;
            Array.Copy(K, i + 1, K, i, N - i); Array.Copy(Vs, i + 1, Vs, i, N - i); if (F != null) Array.Copy(F, i + 1, F, i, N - i);
            K[N] = null; Vs[N] = default;
            if (_idx != null) { _idx.Clear(); for (int j = 0; j < N; j++) _idx[K[j]] = j; }
        }
        internal byte FlagsAt(int i) => F == null ? (byte)0 : F[i];
        /// <summary>Whether it has an own enumerable property (for-in walks its prototypes only when they do).</summary>
        internal virtual bool HasEnumerable()
        {
            if (F == null) return N > 0;
            for (int i = 0; i < N; i++) if ((F[i] & 1) == 0) return true;
            return false;
        }

        /// <summary>An own property's value (an accessor's getter called on this object).</summary>
        public virtual bool GetOwn(string k, out V v)
        {
            int i = Find(k);
            if (i < 0) { v = default; return false; }
            v = (FlagsAt(i) & 2) != 0 ? CallGetter(Vs[i], new V(this, 0)) : Vs[i];
            return true;
        }
        public virtual bool HasOwn(string k) => Find(k) >= 0;

        static V CallGetter(V acc, V receiver)
        {
            var a = (Accessor)acc.O;
            return a.Get.O is JsFunction g ? g.Fn(receiver, 0, default, default, default, default, null) : default;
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
        public V Get(string k) => Get(k, new V(this, 0));

        /// <summary>Objects whose own properties aren't all in the slots (arrays' length and items, functions'
        /// prototype, strings...): GetSpecial / SetSpecial are asked first.</summary>
        internal bool Special;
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
                if (f == 0) { Vs[i] = v; return; }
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
        public bool Extensible = true;
        void CallSetter(V acc, V v)
        {
            var a = (Accessor)acc.O;
            if (a.Set.O is JsFunction s) s.Fn(new V(this, 0), 1, v, default, default, default, null);
        }

        /// <summary>Makes or replaces an own data property (an object literal's, defineProperty's).</summary>
        public void Put(string k, V v, byte flags = 0)
        {
            int i = Find(k);
            if (i >= 0) { Vs[i] = v; if (flags != 0 || F != null) { if (F == null) F = new byte[K.Length]; F[i] = flags; } return; }
            AddSlot(k, v, flags);
        }
        public void PutAccessor(string k, V getter, V setter, bool enumerable)
        {
            int i = Find(k);
            byte fl = (byte)(2 | (enumerable ? 0 : 1));
            if (i >= 0 && (FlagsAt(i) & 2) != 0)
            {
                var a = (Accessor)Vs[i].O;
                if (!getter.IsUndef) a.Get = getter;
                if (!setter.IsUndef) a.Set = setter;
                return;
            }
            var acc = new V(new Accessor { Get = getter, Set = setter }, 0);
            if (i >= 0) { Vs[i] = acc; if (F == null) F = new byte[K.Length]; F[i] = fl; return; }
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
            var l = new List<string>(N);
            for (int i = 0; i < N; i++) if (!enumerableOnly || (FlagsAt(i) & 1) == 0) l.Add(K[i]);
            if (_intKeys) SortIndexKeys(l);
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
        public JsArray() : base(Rt.ArrayProto) { Special = true; }
        public JsArray(int cap) : base(Rt.ArrayProto) { if (cap > 3) _a = new V[cap]; Special = true; }
        public JsArray(V[] items) : base(Rt.ArrayProto) { _a = items; Len = items.Length; Special = true; }
        public JsArray(V a) : base(Rt.ArrayProto) { _e0 = a; Len = 1; Special = true; }
        public JsArray(V a, V b) : base(Rt.ArrayProto) { _e0 = a; _e1 = b; Len = 2; Special = true; }
        public JsArray(V a, V b, V c) : base(Rt.ArrayProto) { _e0 = a; _e1 = b; _e2 = c; Len = 3; Special = true; }
        static readonly V[] Empty = new V[0];
        public override string ClassName => "Array";
        public int Count => Len;

        /// <summary>The elements as one array (made from the inline three on first use; length at least Len).</summary>
        internal V[] A { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => _a ?? (Len == 0 ? Empty : Spill(0)); }
        V[] Spill(int need)
        {
            var a = new V[Math.Max(Math.Max(4, need), Len)];
            if (Len > 0) a[0] = _e0;
            if (Len > 1) a[1] = _e1;
            if (Len > 2) a[2] = _e2;
            _e0 = _e1 = _e2 = default;
            return _a = a;
        }
        /// <summary>Element i as stored (a hole too), i below Len.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal V Raw(int i) => _a != null ? _a[i] : i == 0 ? _e0 : i == 1 ? _e1 : _e2;
        void SetInline(int i, V v) { if (i == 0) _e0 = v; else if (i == 1) _e1 = v; else _e2 = v; }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public V At(int i) { if ((uint)i < (uint)Len) { var v = Raw(i); return v.O == Tag.Hole ? default : v; } return default; }
        internal bool HasAt(int i) => (uint)i < (uint)Len && Raw(i).O != Tag.Hole;
        // (4 first, then doubling: most pushed lists are short, a frame's points, a track's few keyframes; 16 first made
        // 280 bytes for every 2-point list)
        public void Push(V v)
        {
            if (_a == null) { if (Len < 3) { SetInline(Len++, v); return; } Spill(4); }
            if (Len == _a.Length) Array.Resize(ref _a, Len < 4 ? 4 : Len * 2);
            _a[Len++] = v;
        }
        public void SetAt(int i, V v)
        {
            if (_a == null)
            {
                if (i < 3) { for (int j = Len; j < i; j++) SetInline(j, V.HoleV); SetInline(i, v); if (i >= Len) Len = i + 1; return; }
                Spill(i + 1);
            }
            if (i < Len) { _a[i] = v; return; }
            if (i >= _a.Length) Array.Resize(ref _a, Math.Max(i + 1, Math.Max(4, _a.Length * 2)));
            for (int j = Len; j < i; j++) _a[j] = V.HoleV;
            _a[i] = v; Len = i + 1;
        }
        public void SetLength(int n)
        {
            if (_a == null)
            {
                if (n <= 3)
                {
                    if (n < Len) { for (int j = n; j < Len; j++) SetInline(j, default); Len = n; return; }
                    for (int j = Len; j < n; j++) SetInline(j, V.HoleV);
                    Len = n; return;
                }
                Spill(n);
            }
            if (n < Len) { Array.Clear(_a, n, Len - n); Len = n; return; }
            if (n > _a.Length) Array.Resize(ref _a, n);
            for (int j = Len; j < n; j++) _a[j] = V.HoleV;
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
        public override bool GetOwn(string k, out V v) { if (GetSpecial(k, new V(this, 0), out v)) return true; return base.GetOwn(k, out v); }
        public override bool HasOwn(string k) => GetSpecial(k, default, out _) || base.HasOwn(k);
        public override bool Delete(string k)
        {
            if (k.Length > 0 && k[0] >= '0' && k[0] <= '9' && Rt.IsIndexKey(k)) { int i = int.Parse(k, System.Globalization.CultureInfo.InvariantCulture); if (i < Len) { if (_a != null) _a[i] = V.HoleV; else SetInline(i, V.HoleV); } return true; }
            return base.Delete(k);
        }
        internal override bool HasEnumerable() => Len > 0 || base.HasEnumerable();
        public override List<string> OwnKeys(bool enumerableOnly)
        {
            var l = new List<string>(Len + N);
            for (int i = 0; i < Len; i++) if (Raw(i).O != Tag.Hole) l.Add(Rt.IndexKey(i));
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
        public readonly int Arity;
        public readonly string Name;
        public readonly bool Arrow;
        /// <summary>A built-in constructor's own `new` (Map, Set, Promise...); null: the ordinary one.</summary>
        public Func<JsFunction, int, V, V, V, V, V[], V> Ctor;
        /// <summary>(jsc.mjs KNOWN) an exported number helper's id; 0 for the rest.</summary>
        public int KnownId;
        bool _protoMade;
        public JsFunction(JsFn fn, int arity, string name, bool arrow, bool native = false) : base(Rt.FunctionProto)
        {
            Fn = fn; Arity = arity; Name = name ?? ""; Arrow = arrow; Special = true; _protoMade = arrow || native;
        }
        public JsFunction(JsFnT fn, int arity, string name, bool arrow) : base(Rt.FunctionProto)
        {
            FnT = fn; Fn = Boxed; Arity = arity; Name = name ?? ""; Arrow = arrow; Special = true; _protoMade = arrow;
        }
        V Boxed(V self, int argc, V a0, V a1, V a2, V a3, V[] rest) => FnT(self, argc, a0, a1, a2, a3, rest).ToV();
        public override string ClassName => "Function";
        void MakeProto()
        {
            _protoMade = true;
            if (Find("prototype") >= 0) return;
            var p = new JsObject(Rt.ObjectProto);
            p.Put("constructor", new V(this, 0), 1);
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
        JsObject Proto => (JsObject)_f.Get("prototype").O;
        public ClassBuilder Method(V k, V fn) { Proto.Put(Rt.ToKey(k), fn, 1); return this; }
        public ClassBuilder Static(V k, V fn) { _f.Put(Rt.ToKey(k), fn, 1); return this; }
        public ClassBuilder ProtoGetter(V k, V fn) { Proto.PutAccessor(Rt.ToKey(k), fn, default, false); return this; }
        public ClassBuilder ProtoSetter(V k, V fn) { Proto.PutAccessor(Rt.ToKey(k), default, fn, false); return this; }
        public V V => new V(_f, 0);
    }

    /// <summary>An array literal with spreads: [a, ...b, c].</summary>
    public sealed class ArrBuilder
    {
        readonly JsArray _a = new JsArray();
        public ArrBuilder Add(V v) { _a.Push(v); return this; }
        public ArrBuilder Spread(V v) { foreach (var x in Rt.Iterate(v)) _a.Push(x); return this; }
        public V V => new V(_a, 0);
        internal JsArray Array => _a;
    }
}
