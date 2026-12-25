// render: a screen's Unity view drawn to a PNG with the reference rasteriser, with no app screenshot to compare it with
// (a new or redesigned screen, before Preview.js has one):
//
//   dotnet run -c Release --project tools/unity/screens-test -- render <dir> <preview> <ms> [ms:x:y ...]
//       the view (Make's "scr-…" names) on the virtual clock, the taps (dp on the 832 x 384 screen) at their moments
//       ("ms:x:y:hold": pressed and still held), drawn at `ms` into <dir>/<preview>-<ms>.png (2x: 1664 x 768).
//   ... -- movie <dir> <preview> <to ms> [every ms] [scale]
//       an animation: the view drawn every `every` ms (33: 30 fps) from 0 to `to`, into <dir>/f00000.png...
//       (ffmpeg -framerate 30 -i <dir>/f%05d.png ... makes the video)
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using SquishSquad.Anim;
using SquishSquad.Screens;
using SquishSquad.Ui.Screens;

static partial class Program
{
    static int Render(string dir, string preview, double at, string[] taps)
    {
        Directory.CreateDirectory(dir);
        var t = new Ticker(0);
        Ticker.Default = t;
        var view = Make(preview, null, t);
        if (view == null) { Console.WriteLine($"no Unity view for {preview}"); return 1; }
        var events = taps.Select(s => s.Split(':').Select(v => v == "hold" ? 1 : double.Parse(v, CultureInfo.InvariantCulture)).ToArray()).OrderBy(a => a[0]).ToList();
        foreach (var a in events)
        {
            Frames(t, view, a[0]);
            view.Down((float)a[1], (float)a[2]);
            if (a.Length < 4) view.Up((float)a[1], (float)a[2]);
        }
        Frames(t, view, at);
        var svg = Pieces.Compose(view.Pieces(), W, H);
        var file = Path.Combine(dir, $"{preview}-{at}.png");
        Png.Write(file, (int)(W * 2), (int)(H * 2), Draw(svg, (int)(W * 2), (int)(H * 2)));
        Console.WriteLine(file);
        return 0;
    }

    static int Movie(string dir, string preview, double to, double every, double scale)
    {
        Directory.CreateDirectory(dir);
        var t = new Ticker(0);
        Ticker.Default = t;
        var view = Make(preview, null, t);
        if (view == null) { Console.WriteLine($"no Unity view for {preview}"); return 1; }
        int w = (int)(W * scale), h = (int)(H * scale), n = 0;
        // MOVIE_FROM / MOVIE_UPTO: only these frames drawn (the clock still runs through all of them): a long film in parts
        int from = int.Parse(Environment.GetEnvironmentVariable("MOVIE_FROM") ?? "0"), upto = int.Parse(Environment.GetEnvironmentVariable("MOVIE_UPTO") ?? "999999");
        for (double at = 0; at <= to; at += every)
        {
            Frames(t, view, at);
            var pieces = view.Pieces();
            if (n >= from && n <= upto) Png.Write(Path.Combine(dir, $"f{n:D5}.png"), w, h, Draw(Pieces.Compose(pieces, W, H), w, h));
            n++;
            if (n > upto) break;
        }
        Console.WriteLine($"{n} frames in {dir}");
        return 0;
    }

    /// <summary>The clock run on to <paramref name="until"/> a frame (16 ms) at a time, the view's pieces listed each
    /// frame as the app's host lists them: a view that brings its pieces in over its first frames (the daily sheet,
    /// OPTIMIZATION.md) or counts its frames shows what it shows in the app, not its first frame.</summary>
    static void Frames(Ticker t, IScreenView view, double until)
    {
        while (t.Now < until) { t.Tick(Math.Min(t.Now + 16, until)); if (t.Now < until) view.Pieces(); }
    }
}
