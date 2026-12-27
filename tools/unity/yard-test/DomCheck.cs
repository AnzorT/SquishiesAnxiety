// `domcheck <game|creatures> [frames|keys,by,commas] [out]` (2026-12-27): the markup the runtime writes of the realm's elements (Creatures/Js/
// Dom.cs Serialize and StartTag, what every creature and yard game is drawn from), a line a frame with a hash an element, to
// <out>: two builds' files are the same when a change to the writer changed no character. And its garbage and time.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;

static partial class Program
{
    static int DomCheck(string what, string arg, string outFile)
    {
        using var o = outFile != null ? new StreamWriter(outFile) : null;
        long bytes = 0, ticks = 0, chars = 0; int n = 0;
        var line = new StringBuilder();
        var tags = new Dictionary<object, string>();
        void Look(V el, bool whole)
        {
            long b0 = GC.GetAllocatedBytesForCurrentThread(), t0 = Stopwatch.GetTimestamp();
            string s = whole ? Dom.Serialize(el) : null;
            string t = Tag(el, tags.TryGetValue(el.O, out var was) ? was : null);
            ticks += Stopwatch.GetTimestamp() - t0; bytes += GC.GetAllocatedBytesForCurrentThread() - b0;
            tags[el.O] = t;
            ulong h = 14695981039346656037; if (s != null) foreach (char c in s) h = (h ^ c) * 1099511628211; foreach (char c in t) h = (h ^ c) * 1099511628211;
            chars += (s?.Length ?? 0) + t.Length; line.Append(' ').Append(s?.Length ?? 0).Append(':').Append(h.ToString("x16"));
        }
        void Kids(V el, int depth) { foreach (var c in YardJs.Children(el)) { Look(c, false); if (depth > 0) Kids(c, depth - 1); } }
        void End(string head) { o?.WriteLine(head + line); line.Clear(); n++; }
        if (what == "creatures")
        {
            foreach (var k in arg.Split(','))
            {
                int id; try { id = RigHost.Mount(k); } catch (Exception e) { Console.Error.WriteLine(k + ": " + e.Message); continue; }
                try { RigHost.Play(id, "dance"); } catch (Exception) { }
                for (int f = 0; f < 90; f++) { RigHost.Frame(16); if (f % 6 != 0) continue; var svg = RigHost.SvgElement(id); if (svg.IsNullish) { End(k + " none"); continue; } Look(svg, true); Kids(svg, 2); End(k + " " + f); }
                RigHost.Unmount(id); tags.Clear();
            }
        }
        else
        {
            if (!YardJs.Open(what, "mittens")) return 1;
            for (int i = 0; i < 60; i++) RigHost.Frame(16);
            YardJs.Click("play");
            for (int f = 0, all = int.Parse(arg); f < all; f++)
            {
                RigHost.Frame(16);
                if (f % 90 == 45) YardJs.Pointer("pointerdown", 390, 200);
                if (f % 90 == 63) YardJs.Pointer("pointerup", 390, 120);
                foreach (var el in YardJs.Stage()) { Look(el, true); Kids(el, 2); }
                End(f.ToString());
            }
        }
        Console.WriteLine($"  {what} {n} looks: {bytes / Math.Max(1, n) / 1024.0:0.0} KB, {ticks * 1000.0 / Stopwatch.Frequency / Math.Max(1, n):0.000} ms a look, {chars / Math.Max(1, n) / 1000} thousand characters");
        return 0;
    }
#if OLDTAG
    static string Tag(V el, string was) => Dom.StartTag(el);
#else
    static string Tag(V el, string was) => Dom.StartTag(el, was);
#endif
}
