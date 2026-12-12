// render: a screen's Unity view drawn to a PNG with the reference rasteriser, with no app screenshot to compare it with
// (a new or redesigned screen, before Preview.js has one):
//
//   dotnet run -c Release --project tools/unity/screens-test -- render <dir> <preview> <ms> [ms:x:y ...]
//       the view (Make's "scr-…" names) on the virtual clock, the taps (dp on the 832 x 384 screen) at their moments
//       ("ms:x:y:hold": pressed and still held), drawn at `ms` into <dir>/<preview>-<ms>.png (2x: 1664 x 768).
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using SquishSquad.Anim;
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
            while (t.Now < a[0]) t.Tick(Math.Min(t.Now + 16, a[0]));
            view.Down((float)a[1], (float)a[2]);
            if (a.Length < 4) view.Up((float)a[1], (float)a[2]);
        }
        while (t.Now < at) t.Tick(Math.Min(t.Now + 16, at));
        var svg = Pieces.Compose(view.Pieces(), W, H);
        var file = Path.Combine(dir, $"{preview}-{at}.png");
        Png.Write(file, (int)(W * 2), (int)(H * 2), Draw(svg, (int)(W * 2), (int)(H * 2)));
        Console.WriteLine(file);
        return 0;
    }
}
