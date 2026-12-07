// `shapealloc [move] [keys...]`: what one creature frame allocates after the rig's step, split: the frame's node tree
// (RigTree.Build: the realm's DOM read) and its shapes (SvgScene.Compile, a Vec2Pool lent as CreatureView lends its own),
// with each's top types (the runtime's allocation ticks)
using System;
using System.Collections.Generic;
using SquishSquad.Creatures;
using SquishSquad.Creatures.Js;
using SquishSquad.Vector;

static partial class Program
{
    static int ShapeAlloc(string[] args)
    {
        string move = args.Length > 1 ? args[1] : "dance";
        var keys = args.Length > 2 ? args[2..] : new[] { "mittens" };
        var ids = new List<int>(); var trees = new Dictionary<int, RigTree>(); var pools = new Dictionary<int, Vec2Pool>();
        foreach (var k in keys) { int id = RigHost.Mount(k); ids.Add(id); trees[id] = new RigTree(); pools[id] = new Vec2Pool(); if (move != "idle") RigHost.Play(id, move); }
        SvgNode[] last = new SvgNode[ids.Count];
        void Frame(AllocListener lt, AllocListener lc, ref long bt, ref long bc)
        {
            RigHost.Frame(16);
            for (int i = 0; i < ids.Count; i++)
            {
                int id = ids[i];
                if (lt != null) lt.On = true;
                long b0 = GC.GetAllocatedBytesForCurrentThread();
                var tree = trees[id].Build(RigHost.SvgElement(id));
                long b1 = GC.GetAllocatedBytesForCurrentThread();
                if (lt != null) { lt.On = false; lc.On = true; }
                pools[id].Recycle();
                using (Vec2Pool.Lend(pools[id])) SvgScene.Compile(tree, 300, 300, Affine.Translate(75, 75));
                long b2 = GC.GetAllocatedBytesForCurrentThread();
                if (lc != null) lc.On = false;
                bt += b1 - b0; bc += b2 - b1;
            }
        }
        long x = 0, y = 0;
        for (int f = 0; f < 900; f++) Frame(null, null, ref x, ref y);
        var LT = new AllocListener(); var LC = new AllocListener();
        long bt = 0, bc = 0; int frames = 600;
        for (int f = 0; f < frames; f++) Frame(LT, LC, ref bt, ref bc);
        Console.WriteLine($"{string.Join(", ", keys)} ({move}), a frame: tree {bt / frames / 1024.0:0.0} KB, shapes {bc / frames / 1024.0:0.0} KB");
        foreach (var (name, l) in new[] { ("tree", LT), ("shapes", LC) })
        {
            long tot = 0; foreach (var v in l.ByType.Values) tot += v;
            var s = new List<KeyValuePair<string, long>>(l.ByType); s.Sort((a, b) => b.Value.CompareTo(a.Value));
            Console.WriteLine("  " + name + ":");
            foreach (var kv in s.GetRange(0, Math.Min(12, s.Count))) Console.WriteLine($"    {kv.Value * 100.0 / Math.Max(1, tot),5:0.0} %  {kv.Key}");
        }
        // the shapes alone, of one frame's tree compiled again and again: the allocation ticks are all theirs
        var one = trees[ids[0]].Build(RigHost.SvgElement(ids[0]));
        var L1 = new AllocListener(); L1.On = true;
        long c0 = GC.GetAllocatedBytesForCurrentThread();
        for (int f = 0; f < 2000; f++) { pools[ids[0]].Recycle(); using (Vec2Pool.Lend(pools[ids[0]])) SvgScene.Compile(one, 300, 300, Affine.Translate(75, 75)); }
        long c1 = GC.GetAllocatedBytesForCurrentThread();
        System.Threading.Thread.Sleep(1000); L1.On = false;
        { long tot = 0; foreach (var v in L1.ByType.Values) tot += v; var s = new List<KeyValuePair<string, long>>(L1.ByType); s.Sort((a, b) => b.Value.CompareTo(a.Value));
          Console.WriteLine($"  one tree's shapes again: {(c1 - c0) / 2000 / 1024.0:0.0} KB a compile");
          foreach (var kv in s.GetRange(0, Math.Min(16, s.Count))) Console.WriteLine($"    {kv.Value * 100.0 / Math.Max(1, tot),5:0.0} %  {kv.Key}"); }
        return 0;
    }
}
