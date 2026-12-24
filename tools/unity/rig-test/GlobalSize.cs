// `globalsize`: after the boot, each of the rig runtime's globals by what's reachable from it first (reflection over the
// objects' fields; a shared object counts for the first global that reaches it), biggest first: what the phone's ~66 MB of
// rig data is (round 5, 2026-12-18)
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using SquishSquad.Creatures.Js;

static partial class Program
{
    static readonly Dictionary<Type, FieldInfo[]> _flds = new Dictionary<Type, FieldInfo[]>();
    static FieldInfo[] Flds(Type t)
    {
        if (_flds.TryGetValue(t, out var f)) return f;
        var l = new List<FieldInfo>();
        for (var x = t; x != null; x = x.BaseType)
            foreach (var fi in x.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                if (!fi.FieldType.IsPrimitive && !fi.FieldType.IsEnum && !fi.FieldType.IsPointer) l.Add(fi);
        return _flds[t] = l.ToArray();
    }
    static long SizeOf(object o)
    {
        var t = o.GetType();
        if (o is string s) return 24 + 2L * s.Length;
        if (o is Array a) { long es = t.GetElementType().IsValueType ? Math.Max(1, System.Runtime.InteropServices.Marshal.SizeOf(t.GetElementType().IsEnum ? typeof(int) : (t.GetElementType().IsPrimitive ? t.GetElementType() : typeof(long)))) : 8; if (t.GetElementType() == typeof(V)) es = 16; return 32 + a.LongLength * es; }
        long n = 16; foreach (var fi in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)) n += fi.FieldType.IsValueType && fi.FieldType != typeof(V) ? 8 : (fi.FieldType == typeof(V) ? 16 : 8);
        return n;
    }
    static (long bytes, long n, Dictionary<string, long> byType) Reach(object root, HashSet<object> seen)
    {
        long bytes = 0, n = 0; var byType = new Dictionary<string, long>();
        var st = new Stack<object>(); st.Push(root);
        while (st.Count > 0)
        {
            var o = st.Pop();
            if (o == null || o is Type || o is MemberInfo || o is Assembly || !seen.Add(o)) continue;
            long sz = SizeOf(o); bytes += sz; n++;
            var tn = o.GetType().Name; byType[tn] = (byType.TryGetValue(tn, out var b) ? b : 0) + sz;
            if (o is Array a)
            {
                var et = a.GetType().GetElementType();
                if (et.IsPrimitive || et.IsEnum) continue;
                if (et.IsValueType) { foreach (var e in a) foreach (var fi in Flds(et)) st.Push(fi.GetValue(e)); }
                else foreach (var e in a) st.Push(e);
                continue;
            }
            if (o is string) continue;
            foreach (var fi in Flds(o.GetType()))
            {
                var v = fi.GetValue(o);
                if (v == null) continue;
                if (fi.FieldType.IsValueType) { foreach (var f2 in Flds(fi.FieldType)) st.Push(f2.GetValue(v)); }
                else st.Push(v);
            }
        }
        return (bytes, n, byType);
    }
    static int GlobalSize(string[] args)
    {
        var g = Rt.Global;
        if (args.Length > 2 && args[1] == "path")
        {
            // globalsize path <root>: BFS from that global; the field chain to JsArrays, grouped by the chain's
            // last three links, biggest group first
            object root = g; foreach (var part in args[2].Split('.')) root = ((JsObject)root).Get(part).O;
            var par = new Dictionary<object, (object, string)>(ReferenceEqualityComparer.Instance) { [root] = (null, "") };
            par[g] = (null, "G");
            var q = new Queue<object>(); q.Enqueue(root);
            var groups = new Dictionary<string, (long n, long b)>();
            while (q.Count > 0)
            {
                var o = q.Dequeue();
                if (o is JsArray)
                {
                    var key = ""; var c = o; for (int i = 0; i < 4 && c != null; i++) { var p2 = par[c]; key = c.GetType().Name + (p2.Item2.Length > 0 ? "." + p2.Item2 : "") + " < " + key; c = p2.Item1; }
                    var gv = groups.TryGetValue(key, out var x) ? x : (0, 0); groups[key] = (gv.n + 1, gv.b + SizeOf(o));
                }
                void Add(object v, string f) { if (v == null || v is Type || v is MemberInfo || v is Assembly || v is string || par.ContainsKey(v)) return; par[v] = (o, f); q.Enqueue(v); }
                if (o is Array a)
                {
                    var et = a.GetType().GetElementType(); if (et.IsPrimitive || et.IsEnum) continue;
                    int i = 0;
                    if (et.IsValueType) { foreach (var e in a) { foreach (var fi in Flds(et)) Add(fi.GetValue(e), "[" + (i < 3 ? i.ToString() : "n") + "]." + fi.Name); i++; } }
                    else foreach (var e in a) { Add(e, "[" + (i < 3 ? i.ToString() : "n") + "]"); i++; }
                    continue;
                }
                foreach (var fi in Flds(o.GetType()))
                {
                    var v = fi.GetValue(o); if (v == null) continue;
                    if (fi.FieldType.IsValueType) { foreach (var f2 in Flds(fi.FieldType)) Add(f2.GetValue(v), fi.Name + "." + f2.Name); }
                    else Add(v, fi.Name);
                }
            }
            var gl = new List<KeyValuePair<string, (long n, long b)>>(groups); gl.Sort((x, y) => y.Value.b.CompareTo(x.Value.b));
            foreach (var kv in gl.GetRange(0, Math.Min(25, gl.Count))) Console.WriteLine($"{kv.Value.b / 1048576.0,7:0.00} MB {kv.Value.n,7}  {kv.Key}");
            // and the chain from the root to a few JsArrays spread over the walk, with the JS names on the way
            int seenArr = 0, every = 50000;
            foreach (var kv in par) if (kv.Key is JsArray && seenArr++ % every == 0 && seenArr < 400000) { var c = kv.Key; var chain = ""; while (c != null) { var p2 = par[c]; chain = c.GetType().Name + (p2.Item2.Length > 0 ? "." + p2.Item2 : "") + " < " + chain; c = p2.Item1; } Console.WriteLine("at " + seenArr + ": " + chain); }
            return 0;
        }
        if (args.Length > 1)
        {
            // globalsize <name>[.<name>...]: that object's own properties ranked the same way
            JsObject o = g; foreach (var part in args[1].Split('.')) o = o.Get(part).O as JsObject;
            var seen1 = new HashSet<object>(ReferenceEqualityComparer.Instance) { g, o };
            var rows1 = new List<(string, long, long)>();
            foreach (var k in o.OwnKeys(false)) { var v = o.Get(k); if (v.O == null) continue; var r = Reach(v.O, seen1); rows1.Add((k, r.bytes, r.n)); }
            var r0 = Reach(o, seen1); rows1.Add(("(itself: proto, slots)", r0.bytes, r0.n));
            rows1.Sort((a, b) => b.Item2.CompareTo(a.Item2));
            foreach (var r in rows1.GetRange(0, Math.Min(20, rows1.Count))) Console.WriteLine($"{r.Item2 / 1048576.0,7:0.00} MB {r.Item3,8}  {r.Item1}");
            return 0;
        }
        var seen = new HashSet<object>(ReferenceEqualityComparer.Instance);
        seen.Add(g);
        var rows = new List<(string, long, long, Dictionary<string, long>)>();
        foreach (var k in g.OwnKeys(false))
        {
            var v = g.Get(k);
            if (v.O == null || ReferenceEquals(v.O, g)) continue;
            var r = Reach(v.O, seen);
            rows.Add((k, r.bytes, r.n, r.byType));
        }
        var rest = Reach(g, seen); rows.Add(("(the global object itself, the rest)", rest.bytes, rest.n, rest.byType));
        rows.Sort((a, b) => b.Item2.CompareTo(a.Item2));
        long tot = 0; foreach (var r in rows) tot += r.Item2;
        Console.WriteLine($"{rows.Count} globals, {tot / 1048576.0:0.0} MB in all (estimated sizes)");
        foreach (var r in rows.GetRange(0, Math.Min(25, rows.Count)))
        {
            var bt = new List<KeyValuePair<string, long>>(r.Item4); bt.Sort((a, b) => b.Value.CompareTo(a.Value));
            Console.WriteLine($"{r.Item2 / 1048576.0,7:0.00} MB {r.Item3,8}  {r.Item1}   [{string.Join(", ", bt.GetRange(0, Math.Min(4, bt.Count)).ConvertAll(x => x.Key + " " + (x.Value / 1048576.0).ToString("0.0")))}]");
        }
        return 0;
    }
}
