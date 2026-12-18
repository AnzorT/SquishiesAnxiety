// (measuring, 2026-12-18) What the managed heap holds, on the phone, in a release build: PerfLab heapcensus=S[,S2...]
// (seconds after the start). A full collection, then the collector off while the heap is walked from its roots: every
// static field's value in turn (the bytes first reached from it are its), then the GC handles' targets (MonoBehaviours,
// delegates native code holds: by the root's class). Logged as "[heap]" lines: the roots that hold the most, and the
// classes the bytes are in. What the walk can't see (objects held only by a thread's stack) is the used heap less the total.
//
// The walk only reads: the world isn't stopped (IL2CPP's own liveness walk with the world stopped hung the app, 2026-12-18:
// it marks objects in place, so other threads must be stopped, and then a lock one of them held was needed). With the
// collector off nothing is freed or moved (Boehm doesn't move objects), so every pointer read stays an object; what other
// threads change meanwhile makes the census a little approximate. Visited objects are bits in a bitmap over the GC heap's
// sections (16-byte granules); each class's reference fields (structs flattened) are read once from IL2CPP's metadata.
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEngine;

namespace SquishSquad.App
{
    public static class HeapCensus
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        [DllImport("__Internal")] static extern IntPtr il2cpp_gchandle_get_target(IntPtr handle);
        [DllImport("__Internal")] static extern void il2cpp_gchandle_foreach_get_target(IntPtr func, IntPtr userdata);
        [DllImport("__Internal")] static extern void il2cpp_gc_foreach_heap(IntPtr func, IntPtr userdata);
        [DllImport("__Internal")] static extern IntPtr il2cpp_class_get_name(IntPtr klass);
        [DllImport("__Internal")] static extern IntPtr il2cpp_class_get_namespace(IntPtr klass);
        [DllImport("__Internal")] static extern int il2cpp_class_instance_size(IntPtr klass);
        [DllImport("__Internal")] static extern int il2cpp_class_array_element_size(IntPtr klass);
        [DllImport("__Internal")] static extern int il2cpp_class_get_rank(IntPtr klass);
        [DllImport("__Internal")] static extern IntPtr il2cpp_class_get_element_class(IntPtr klass);
        [DllImport("__Internal")] static extern IntPtr il2cpp_class_get_parent(IntPtr klass);
        [DllImport("__Internal")] static extern bool il2cpp_class_is_valuetype(IntPtr klass);
        [DllImport("__Internal")] static extern IntPtr il2cpp_class_get_fields(IntPtr klass, ref IntPtr iter);
        [DllImport("__Internal")] static extern int il2cpp_field_get_flags(IntPtr field);
        [DllImport("__Internal")] static extern IntPtr il2cpp_field_get_offset(IntPtr field);
        [DllImport("__Internal")] static extern IntPtr il2cpp_field_get_type(IntPtr field);
        [DllImport("__Internal")] static extern int il2cpp_type_get_type(IntPtr type);
        [DllImport("__Internal")] static extern IntPtr il2cpp_class_from_type(IntPtr type);
        [DllImport("__Internal")] static extern long il2cpp_gc_get_used_size();
        [DllImport("__Internal")] static extern long il2cpp_gc_get_heap_size();
        [DllImport("c")] static extern IntPtr process_vm_readv(int pid, IntPtr local, IntPtr liovcnt, IntPtr remote, IntPtr riovcnt, IntPtr flags);
        [DllImport("c")] static extern int getpid();

        // a read that fails instead of crashing (a value read as a reference while another thread changed it: 2026-12-18,
        // a SIGSEGV on 0x33333333000018): 8 bytes at p, through process_vm_readv on our own pid
        static IntPtr _iov, _buf; static int _pid;
        static bool SafeRead(long p, out long v)
        {
            v = 0;
            if (p < 4096) return false;
            Marshal.WriteInt64(_iov, 0, _buf.ToInt64()); Marshal.WriteInt64(_iov, 8, 8);
            Marshal.WriteInt64(_iov, 16, p); Marshal.WriteInt64(_iov, 24, 8);
            if (process_vm_readv(_pid, _iov, (IntPtr)1, (IntPtr)(_iov.ToInt64() + 16), (IntPtr)1, IntPtr.Zero).ToInt64() != 8) return false;
            v = Marshal.ReadInt64(_buf); return true;
        }
        static readonly HashSet<long> _images = new HashSet<long>(), _badClass = new HashSet<long>();
        static long _bad;
        // a class pointer is one if it's outside the GC heap, readable, and its image (its first word) is one seen before
        static bool GoodClass(long k)
        {
            if (_info.ContainsKey(k)) return true;
            if (_badClass.Contains(k) || InHeap(k) || !SafeRead(k, out long img) || !_images.Contains(img)) { _badClass.Add(k); return false; }
            return true;
        }
        static bool InHeap(long p)
        {
            int lo = 0, hi = _secStart.Length - 1;
            while (lo <= hi) { int m = (lo + hi) >> 1; if (p < _secStart[m]) hi = m - 1; else if (p >= _secEnd[m]) lo = m + 1; else return true; }
            return false;
        }
        static long SectionEnd(long p)
        {
            int lo = 0, hi = _secStart.Length - 1;
            while (lo <= hi) { int m = (lo + hi) >> 1; if (p < _secStart[m]) hi = m - 1; else if (p >= _secEnd[m]) lo = m + 1; else return _secEnd[m]; }
            return p;
        }

        delegate void PtrCb(IntPtr data, IntPtr ud);
        static readonly PtrCb OnTargetD = OnTarget, OnSectionD = OnSection;
        static readonly List<IntPtr> _targets = new List<IntPtr>();
        static readonly List<(long start, long end)> _sections = new List<(long, long)>();

        [AOT.MonoPInvokeCallback(typeof(PtrCb))]
        static void OnTarget(IntPtr target, IntPtr ud) { if (target != IntPtr.Zero) _targets.Add(target); }

        [AOT.MonoPInvokeCallback(typeof(PtrCb))]
        static void OnSection(IntPtr chunk, IntPtr ud)
        {
            long s = Marshal.ReadInt64(chunk), n = (uint)Marshal.ReadInt32(chunk, 8);
            if (n > 0) _sections.Add((s, s + n));
        }

        const int TString = 0x0e, TValueType = 0x11, TClass = 0x12, TArray = 0x14, TGenericInst = 0x15, TObject = 0x1c, TSzArray = 0x1d;
        const int FieldStatic = 0x10;

        sealed class Info
        {
            public string Name; public int Kind;   // 0 object, 1 array of references, 2 array of structs, 3 string, 4 array without references
            public int Unit; public int[] Refs;    // instance size / element size; reference offsets (in the object, or in an element)
            public long Bytes, Count;
        }
        static readonly Dictionary<long, Info> _info = new Dictionary<long, Info>();
        static long _stringClass;

        // every reference in an instance of k (a struct's offsets less the object header: base = -16)
        static void RefsOf(IntPtr k, int baseOff, List<int> into, int depth)
        {
            if (depth > 8) return;
            for (IntPtr p = k; p != IntPtr.Zero; p = il2cpp_class_get_parent(p))
            {
                IntPtr it = IntPtr.Zero, f;
                while ((f = il2cpp_class_get_fields(p, ref it)) != IntPtr.Zero)
                {
                    if ((il2cpp_field_get_flags(f) & FieldStatic) != 0) continue;
                    IntPtr ty = il2cpp_field_get_type(f);
                    int t = il2cpp_type_get_type(ty), off = (int)il2cpp_field_get_offset(f).ToInt64() + baseOff;
                    if (t == TString || t == TClass || t == TObject || t == TSzArray || t == TArray) into.Add(off);
                    else if (t == TValueType || t == TGenericInst)
                    {
                        IntPtr fc = il2cpp_class_from_type(ty);
                        if (fc == IntPtr.Zero) continue;
                        if (il2cpp_class_is_valuetype(fc)) RefsOf(fc, off - 16, into, depth + 1); else into.Add(off);
                    }
                }
                if (il2cpp_class_is_valuetype(p)) break;   // (a struct's parent is System.ValueType: no fields)
            }
        }

        static Info InfoOf(long k)
        {
            if (_info.TryGetValue(k, out var i)) return i;
            var kp = (IntPtr)k; i = new Info { Name = ClassName(k) };
            var refs = new List<int>();
            if (k == _stringClass) i.Kind = 3;
            else if (il2cpp_class_get_rank(kp) > 0)
            {
                IntPtr ec = il2cpp_class_get_element_class(kp);
                i.Unit = il2cpp_class_array_element_size(kp);
                if (!il2cpp_class_is_valuetype(ec)) i.Kind = 1;
                else { RefsOf(ec, -16, refs, 0); i.Kind = refs.Count > 0 ? 2 : 4; }
            }
            else { i.Kind = 0; i.Unit = il2cpp_class_instance_size(kp); RefsOf(kp, 0, refs, 0); }
            i.Refs = refs.ToArray();
            _info[k] = i; return i;
        }

        static string ClassName(long k)
        {
            if (k == 0) return "?";
            string ns = Marshal.PtrToStringAnsi(il2cpp_class_get_namespace((IntPtr)k)), n = Marshal.PtrToStringAnsi(il2cpp_class_get_name((IntPtr)k));
            return string.IsNullOrEmpty(ns) ? n : ns + "." + n;
        }

        static IntPtr AddrOf(object o)
        {
            var h = GCHandle.Alloc(o);
            try { return il2cpp_gchandle_get_target(GCHandle.ToIntPtr(h)); } finally { h.Free(); }
        }

        // the visited bitmap: a bit per 16 bytes of each heap section
        static long[] _secStart, _secEnd, _secBit; static ulong[] _bits;
        static bool Visit(long p)
        {
            int lo = 0, hi = _secStart.Length - 1;
            while (lo <= hi)
            {
                int m = (lo + hi) >> 1;
                if (p < _secStart[m]) hi = m - 1;
                else if (p >= _secEnd[m]) lo = m + 1;
                else
                {
                    long b = _secBit[m] + ((p - _secStart[m]) >> 4);
                    ulong mask = 1UL << (int)(b & 63);
                    if ((_bits[b >> 6] & mask) != 0) return false;
                    _bits[b >> 6] |= mask; return true;
                }
            }
            return false;   // (not in the GC heap: not walked)
        }

        static long[] _stack = new long[1 << 16]; static int _sp;
        static void Push(long p) { if (p == 0) return; if (_sp == _stack.Length) Array.Resize(ref _stack, _stack.Length * 2); _stack[_sp++] = p; }

        // walks everything newly reachable from root; returns its bytes and objects
        static (long bytes, long n) Walk(long root)
        {
            long bytes = 0, n = 0;
            Push(root);
            while (_sp > 0)
            {
                long o = _stack[--_sp];
                if (!Visit(o)) continue;
                long k = Marshal.ReadInt64((IntPtr)o);
                if (k == 0 || !GoodClass(k)) { _bad++; continue; }
                var i = InfoOf(k);
                long size;
                switch (i.Kind)
                {
                    case 3: size = 20 + 2L * (Marshal.ReadInt32((IntPtr)o, 16) + 1); break;
                    case 0:
                        size = i.Unit;
                        foreach (int off in i.Refs) Push(Marshal.ReadInt64((IntPtr)(o + off)));
                        break;
                    default:
                    {
                        long len = Marshal.ReadInt64((IntPtr)o, 24);
                        if (len < 0 || i.Unit <= 0 || 32 + len * i.Unit > SectionEnd(o) - o) { _bad++; continue; }
                        size = 32 + len * i.Unit;
                        if (i.Kind == 1) for (long e = 0; e < len; e++) Push(Marshal.ReadInt64((IntPtr)(o + 32 + e * 8)));
                        else if (i.Kind == 2) for (long e = 0; e < len; e++) { long at = o + 32 + e * i.Unit; foreach (int off in i.Refs) Push(Marshal.ReadInt64((IntPtr)(at + off))); }
                        break;
                    }
                }
                size = (size + 15) & ~15L;
                i.Bytes += size; i.Count++; bytes += size; n++;
            }
            return (bytes, n);
        }

        public static void Run()
        {
            var t0 = System.Diagnostics.Stopwatch.StartNew();
            GC.Collect(); GC.Collect();
            long usedAfterGc = il2cpp_gc_get_used_size(), heapSize = il2cpp_gc_get_heap_size();

            // the static fields' values (reading one runs its class's static constructor if it hasn't run: a class never used
            // till now may add a little)
            var names = new List<string>(); var vals = new List<object>();
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                string an = asm.GetName().Name;
                if (an == "mscorlib" || an == "netstandard") continue;
                Type[] types;
                try { types = asm.GetTypes(); } catch (ReflectionTypeLoadException e) { types = e.Types; }
                foreach (var t in types)
                {
                    if (t == null || t.ContainsGenericParameters || t == typeof(HeapCensus)) continue;
                    FieldInfo[] fs;
                    try { fs = t.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly); } catch { continue; }
                    foreach (var f in fs)
                    {
                        if (f.IsLiteral || f.FieldType.IsPrimitive || f.FieldType.IsEnum || f.FieldType.IsPointer) continue;
                        object v;
                        try { v = f.GetValue(null); } catch { continue; }
                        if (v == null) continue;
                        names.Add(t.FullName + "." + f.Name); vals.Add(v);
                    }
                }
            }
            // the rig runtime's globals first (~70 MB of it at the menu, 2026-12-18), each by its name and, under it, its own
            // properties' (those walked before it: what's left is the object's own)
            var g = SquishSquad.Creatures.Js.Rt.Global;
            if (g != null)
            {
                var gn = new List<string>(); var gv = new List<object>();
                try
                {
                    foreach (var k in g.OwnKeys(false))
                    {
                        if (!(g.Get(k).O is SquishSquad.Creatures.Js.JsObject o) || ReferenceEquals(o, g)) continue;   // (globalThis: itself)
                        try
                        {
                            var sub = o.OwnKeys(false);
                            if (sub.Count <= 4000) foreach (var k2 in sub) { var o2 = o.Get(k2).O; if (o2 is SquishSquad.Creatures.Js.JsObject && !ReferenceEquals(o2, g)) { gn.Add("js " + k + "." + k2); gv.Add(o2); } }
                        }
                        catch (Exception) { }
                        gn.Add("js " + k); gv.Add(o);
                    }
                }
                catch (Exception e) { Debug.Log("[heap] census: the rig's globals: " + e.Message); }
                // RiveRig's own first: functions' closures reach the whole realm (Math.random's, walked first, "held" ~120 MB
                // on the PC, rig-test globalsize), its STATES table (~750,000 keyframes) is what they reach
                for (int i = 0, j = 0; i < gn.Count; i++)
                    if (gn[i].StartsWith("js RiveRig", StringComparison.Ordinal)) { var n = gn[i]; var v = gv[i]; gn.RemoveAt(i); gv.RemoveAt(i); gn.Insert(j, n); gv.Insert(j, v); j++; }
                names.InsertRange(0, gn); vals.InsertRange(0, gv);
            }
            var addrs = new long[vals.Count];
            for (int i = 0; i < vals.Count; i++) addrs[i] = AddrOf(vals[i]).ToInt64();
            _stringClass = Marshal.ReadInt64(AddrOf("census"));
            // the images of known-good classes: every static value's, the string's
            _images.Clear(); _badClass.Clear(); _bad = 0;
            _images.Add(Marshal.ReadInt64((IntPtr)_stringClass));
            foreach (var a in addrs) if (a != 0) _images.Add(Marshal.ReadInt64((IntPtr)Marshal.ReadInt64((IntPtr)a)));
            _pid = getpid(); if (_iov == IntPtr.Zero) { _iov = Marshal.AllocHGlobal(32); _buf = Marshal.AllocHGlobal(8); }
            long tStatics = t0.ElapsedMilliseconds;

            // nothing is collected from here to the end (every pointer read stays an object)
            var gcWas = UnityEngine.Scripting.GarbageCollector.GCMode;
            UnityEngine.Scripting.GarbageCollector.GCMode = UnityEngine.Scripting.GarbageCollector.Mode.Disabled;
            try
            {
                _targets.Clear(); _sections.Clear(); _info.Clear(); _sp = 0;
                il2cpp_gchandle_foreach_get_target(Marshal.GetFunctionPointerForDelegate(OnTargetD), IntPtr.Zero);
                il2cpp_gc_foreach_heap(Marshal.GetFunctionPointerForDelegate(OnSectionD), IntPtr.Zero);
                foreach (var tg in _targets) _images.Add(Marshal.ReadInt64((IntPtr)Marshal.ReadInt64(tg)));
                _sections.Sort((a, b) => a.start.CompareTo(b.start));
                int ns = _sections.Count; _secStart = new long[ns]; _secEnd = new long[ns]; _secBit = new long[ns];
                long bitsN = 0, sectBytes = 0;
                for (int i = 0; i < ns; i++) { _secStart[i] = _sections[i].start; _secEnd[i] = _sections[i].end; _secBit[i] = bitsN; bitsN += (_sections[i].end - _sections[i].start + 15) >> 4; sectBytes += _sections[i].end - _sections[i].start; }
                _bits = new ulong[(bitsN + 63) >> 6];
                Debug.Log($"[heap] census: {vals.Count} statics read in {tStatics} ms, {_targets.Count} GC handles, {ns} heap sections ({sectBytes >> 20} MB); walking");

                var rootBytes = new long[vals.Count]; var rootN = new long[vals.Count]; long total = 0;
                for (int i = 0; i < vals.Count; i++) { var r = Walk(addrs[i]); rootBytes[i] = r.bytes; rootN[i] = r.n; total += r.bytes; }
                long staticsTotal = total;
                var byRoot = new Dictionary<string, long>();
                foreach (var tg in _targets)
                {
                    long k = Marshal.ReadInt64(tg);
                    var r = Walk(tg.ToInt64());
                    if (r.bytes == 0) continue;
                    string cn = InfoOf(k).Name;
                    byRoot.TryGetValue(cn, out var b); byRoot[cn] = b + r.bytes; total += r.bytes;
                }
                GC.KeepAlive(vals);

                // report
                Debug.Log($"[heap] census at {Time.realtimeSinceStartup:0} s: used heap after a full collection {usedAfterGc / 1048576.0:0} MB (heap {heapSize / 1048576.0:0} MB); walked {total / 1048576.0:0.0} MB ({staticsTotal / 1048576.0:0.0} from statics) in {t0.ElapsedMilliseconds - tStatics} ms; {_info.Count} classes; {_bad} values skipped as not objects ({_badClass.Count} bad class words); {_images.Count} images");
                var order = new List<int>(); for (int i = 0; i < vals.Count; i++) if (rootBytes[i] >= 256 << 10) order.Add(i);
                order.Sort((a, b) => rootBytes[b].CompareTo(rootBytes[a]));
                for (int j = 0; j < Math.Min(60, order.Count); j++) { int i = order[j]; Debug.Log($"[heap] root {rootBytes[i] / 1048576.0,7:0.0} MB {rootN[i],9} objects  {names[i]} ({vals[i].GetType().Name})"); }
                var hr = new List<KeyValuePair<string, long>>(byRoot); hr.Sort((a, b) => b.Value.CompareTo(a.Value));
                for (int j = 0; j < Math.Min(30, hr.Count); j++) Debug.Log($"[heap] handle {hr[j].Value / 1048576.0,7:0.0} MB  {hr[j].Key}");
                var cls = new List<Info>(_info.Values); cls.Sort((a, b) => b.Bytes.CompareTo(a.Bytes));
                for (int j = 0; j < Math.Min(60, cls.Count); j++) Debug.Log($"[heap] class {cls[j].Bytes / 1048576.0,7:0.0} MB {cls[j].Count,9}  {cls[j].Name}");
            }
            finally
            {
                UnityEngine.Scripting.GarbageCollector.GCMode = gcWas;
                _bits = null; _info.Clear(); _targets.Clear(); _sections.Clear(); _stack = new long[1 << 16];
            }
        }
#else
        public static void Run() { Debug.Log("[heap] census: Android players only"); }
#endif
    }
}
