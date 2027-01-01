// What the Deals tab and the gem jar cost a frame off the phone (OPTIMIZATION.md: the garbage and the markup a frame):
//
//   dotnet run -c Release --project tools/unity/shop-test -- dealscost
//
// Each stretch's frames (16 ms) once warmed up: the bytes Pieces() leaves for the garbage collector, how many pieces it
// gives, and the markup drawn again (a piece whose drawing changed, in KB). It says nothing about speed.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SquishSquad.Anim;
using SquishSquad.Screens;
using SquishSquad.Ui.Screens;

static partial class Program
{
    static int DealsCost()
    {
        var t = new Ticker(0);
        Ticker.Default = t;
        double nowMs = (T0 - new DateTime(1970, 1, 1)).TotalMilliseconds;
        var player = ShopPlayer(20000);
        player["gemJar"] = new Dictionary<string, object> { ["gems"] = 500.0, ["at"] = nowMs - 3600e3, ["n"] = 0.0 };
        JarFrom = 500;
        var v = new ShopView(player, null, "deals", W, H, t, () => T0.AddMilliseconds(t.Now)) { ShowAd = () => Task.FromResult(true), OnSquad = (m, a) => Task.FromResult(FakeSquad(m, a, T0)) };
        Console.WriteLine("                          frames  garbage KB/frame (max)  pieces (max)  drawn again/frame (max)  markup KB/frame (max)");
        void Frames(string name, IScreenView view, double from, double to)
        {
            var last = new Dictionary<string, string>();
            foreach (var p in view.Pieces()) last[p.Id] = p.Svg;
            double end = t.Now + from; while (t.Now < end) { t.Tick(t.Now + 16); foreach (var p in view.Pieces()) last[p.Id] = p.Svg; }
            int n = 0, most = 0, again = 0, mostAgain = 0; long bytes = 0, mostBytes = 0; double kb = 0, mostKb = 0;
            end = t.Now + to - from;
            while (t.Now < end)
            {
                t.Tick(t.Now + 16);
                long b = GC.GetAllocatedBytesForCurrentThread();
                var pieces = view.Pieces();
                b = GC.GetAllocatedBytesForCurrentThread() - b;
                int count = 0, r = 0; double k = 0;
                foreach (var p in pieces)
                {
                    count++;
                    if (p.Svg == null || (last.TryGetValue(p.Id, out var was) && was == p.Svg)) continue;
                    last[p.Id] = p.Svg; r++; k += p.Svg.Length / 1024.0;
                }
                n++; bytes += b; mostBytes = Math.Max(mostBytes, b); most = Math.Max(most, count); again += r; mostAgain = Math.Max(mostAgain, r); kb += k; mostKb = Math.Max(mostKb, k);
            }
            Console.WriteLine($"  {name,-24} {n,5}  {bytes / 1024.0 / n,10:0.0} ({mostBytes / 1024.0,6:0.0})  {most,12}  {(double)again / n,14:0.00} ({mostAgain,3})  {kb / n,14:0.00} ({mostKb:0.0})");
        }
        Frames("Deals, at rest", v, 2500, 4500);
        v.Wheel(416, 250, 700);
        Frames("scrolled to the jar", v, 1200, 3200);
        var box = v.BoxOf("jar-add").Value;
        v.Down(box.Cx, box.Cy); v.Up(box.Cx, box.Cy);
        Frames("a video's gems, all of it", v, 32, 6700);
        var o = new ChestOpening(new ChestRequest { Group = "jar", Size = "common", JarGems = 1500, Grant = new Dictionary<string, object> { ["granted"] = "gems", ["gems"] = 1500.0 } }, W, H, t, null, new XorShift(7).Next);
        while (o.VaultUp) { t.Tick(t.Now + 16); o.Pieces(); }
        for (int i = 0; i < 2000 && !o.Smash.Revealed; i++)
        {
            t.Tick(t.Now + 16); o.Pieces();
            if (i % 10 == 9) { var e = o.Smash.S; float x = (float)e.Gx, y = (float)(e.Gy - 90 * e.S); o.Down(x, y); o.Up(x, y); }
        }
        Frames("the +1,500 card's flight", o, 16, 1000);
        Frames("the card landed", o, 0, 3000);
        return 0;
    }
}
