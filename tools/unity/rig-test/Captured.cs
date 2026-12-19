// `captured [n]`: the biggest closure objects of the compiled JS (C#'s display classes: a scope's captured variables, made
// each time the scope is entered), by their size in bytes: fields, how many of each kind
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SquishSquad.Creatures.Js;

static partial class Program
{
    static int Captured(string[] args)
    {
        int top = args.Length > 1 ? int.Parse(args[1]) : 30;
        int Size(Type t) => t == typeof(double) || t == typeof(long) || !t.IsValueType ? 8 : t == typeof(bool) ? 1 : t == typeof(int) ? 4 : System.Runtime.InteropServices.Marshal.SizeOf(typeof(IntPtr)) * Math.Max(1, t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Length);
        var l = new List<(string n, int b, string k)>();
        foreach (var t in typeof(Rt).Assembly.GetTypes())
        {
            if (!t.Name.StartsWith("<>c__DisplayClass")) continue;
            var f = t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            l.Add((t.DeclaringType?.Name + "." + t.Name, 16 + f.Sum(x => Size(x.FieldType)), string.Join(", ", f.GroupBy(x => x.FieldType.Name).OrderByDescending(g => g.Count()).Take(5).Select(g => g.Count() + " " + g.Key))));
        }
        foreach (var x in l.OrderByDescending(x => x.b).Take(top)) Console.WriteLine($"  {x.b,7} bytes  {x.n}: {x.k}");
        return 0;
    }
}
