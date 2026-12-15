// bench: a screen's view run frame by frame on the virtual clock (60 fps), as ScreenHost would show it, and what each
// frame cost here (2026-12-15; OPTIMIZATION.md's checks you can run without the phone):
//
//   dotnet run -c Release --project tools/unity/screens-test -- bench <preview> <from ms> <to ms>
//       per frame from `from` to `to`: Pieces()'s time on this machine, the bytes it allocated (garbage: the A15
//       collects it on the main thread), how many pieces it showed, and how many of them ScreenHost would draw again
//       (a new id, or its markup changed: UiPiece.SetSvg; each a vector render on the phone's GPU). Not the A15's
//       numbers: measure those with tools/unity/perf/lab.sh; these say whether a screen draws or allocates per frame.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using SquishSquad.Anim;

static partial class Program
{
    static int Bench(string preview, double from, double to)
    {
        // (a first pass to warm up: the JIT, the fonts, the drawings' static caches; the second is measured)
        for (int pass = 0; pass < 2; pass++) { int r = BenchPass(preview, from, to, pass == 1); if (r != 0) return r; }
        return 0;
    }

    static int BenchPass(string preview, double from, double to, bool report)
    {
        var t = new Ticker(0);
        Ticker.Default = t;
        var view = Make(preview, null, t);
        if (view == null) { Console.WriteLine($"no Unity view for {preview}"); return 1; }
        var shown = new Dictionary<string, string>();
        int frames = 0, redraws = 0, maxRedraws = 0, maxPieces = 0, framesRedrawing = 0;
        long bytes = 0, maxBytes = 0;
        double ms = 0, maxMs = 0;
        var sw = new Stopwatch();
        for (double now = 0; now <= to; now += 1000.0 / 60)
        {
            t.Tick(now);
            long b0 = GC.GetAllocatedBytesForCurrentThread();
            sw.Restart();
            var list = view.Pieces();
            sw.Stop();
            long b = GC.GetAllocatedBytesForCurrentThread() - b0;
            int r = 0;
            foreach (var p in list)
            {
                string key = p.Svg ?? p.Picture ?? p.Solid ?? "";
                if (!shown.TryGetValue(p.Id, out var was) || !ReferenceEquals(was, key) && was != key) r++;
                shown[p.Id] = key;
            }
            if (now < from) continue;
            frames++; redraws += r; bytes += b; ms += sw.Elapsed.TotalMilliseconds;
            if (r > 0) framesRedrawing++;
            maxRedraws = Math.Max(maxRedraws, r); maxBytes = Math.Max(maxBytes, b); maxMs = Math.Max(maxMs, sw.Elapsed.TotalMilliseconds);
            maxPieces = Math.Max(maxPieces, list.Count);
        }
        if (!report) return 0;
        string F1(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
        Console.WriteLine($"{preview} {from}-{to} ms, {frames} frames: Pieces() {F1(ms / frames)} ms avg, {F1(maxMs)} max; " +
            $"{F1(bytes / (double)frames / 1024)} KB allocated a frame avg, {F1(maxBytes / 1024.0)} max; up to {maxPieces} pieces; " +
            $"{redraws} redraws in {framesRedrawing} frames (max {maxRedraws} in one)");
        return 0;
    }
}
