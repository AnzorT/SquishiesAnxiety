// `alloclines [move] [keys...]` (round 6; with a JSC_LINES=1 Gen, -p:GEN=...): over the roster (or the keys), each creature
// alone playing `move`: the statements of the compiled JS that make the garbage, own KB a frame, runs a frame, in how many
// creatures
using System;
using System.Linq;
using SquishSquad.Creatures.Js;

static partial class Program
{
    static int AllocLines(string[] args)
    {
        var ln = typeof(Rt).Assembly.GetType("SquishSquad.Creatures.Js.Gen.Ln");
        if (ln == null) { Console.Error.WriteLine("not a JSC_LINES=1 build"); return 2; }
        string move = args.Length > 1 ? args[1] : "dance";
        var keys = args.Length > 2 ? args[2..] : RosterKeys();
        var b = (long[])ln.GetField("B").GetValue(null); var c = (long[])ln.GetField("C").GetValue(null); var names = (string[])ln.GetField("Names").GetValue(null);
        var on = ln.GetProperty("On"); var sum = new double[b.Length]; var n = new double[b.Length]; var inHow = new int[b.Length]; double all = 0;
        foreach (var k in keys)
        {
            int id = RigHost.Mount(k); RigHost.Play(id, move);
            for (int f = 0; f < 120; f++) RigHost.Frame(16);
            Array.Clear(b, 0, b.Length); Array.Clear(c, 0, c.Length);
            for (int f = 0; f < 120; f++) { on.SetValue(null, true); RigHost.Frame(16); on.SetValue(null, false); }
            for (int i = 0; i < b.Length; i++) if (b[i] > 0) { double x = b[i] / 120.0; sum[i] += x; n[i] += c[i] / 120.0; all += x; if (x > 512) inHow[i]++; }
            RigHost.Unmount(id);
        }
        Console.WriteLine($"{keys.Length} creatures ({move}): {all / 1024 / keys.Length:0} KB a frame each on average; own KB a frame summed, runs, bytes a run, creatures:");
        foreach (var i in Enumerable.Range(0, b.Length).OrderByDescending(i => sum[i]).Take(90)) Console.WriteLine($"  {sum[i] / 1024,8:0.0}  {100 * sum[i] / all,4:0.0}%  {n[i],7:0}  {sum[i] / Math.Max(1e-9, n[i]),7:0}  {inHow[i],4}  {names[i]}");
        return 0;
    }
}
