// unlock: the "achievement unlocked!" moment (Screens/Achievements/AchievementUnlockView) over a screen, frame by frame:
//
//   dotnet run -c Release --project tools/unity/screens-test -- unlock <dir> <key> [backdrop] [fps] [short]
//       <dir>/<key>/f0000.png … at `fps` (30) over the whole moment, the backdrop (a Make preview, drawn once at 1.5 s;
//       scr-spin by default) under it; then, for a video:
//       ffmpeg -framerate 30 -i <dir>/<key>/f%04d.png -pix_fmt yuv420p <key>.mp4
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SquishSquad.Anim;
using SquishSquad.Screens;
using SquishSquad.Ui.Screens;

static partial class Program
{
    static int Unlock(string dir, string key, string backdrop, int fps, bool shorter)
    {
        var all = AchievementList.Compute(Roster.All.ToList(), new Dictionary<string, object>(), new AchLocal());
        var e = all.FirstOrDefault(a => a.Key == key);
        if (e == null) { Console.WriteLine($"no achievement {key}"); return 1; }
        string outDir = Path.Combine(dir, key);
        Directory.CreateDirectory(outDir);
        foreach (var f in Directory.GetFiles(outDir, "f*.png")) File.Delete(f);
        const int PW = 1664, PH = 768;

        // the screen under it, still (the reference rasteriser draws on an opaque page: the two go in one SVG a frame)
        List<ScreenPiece> under = null;
        if (backdrop != "none")
        {
            var t = new Ticker(0);
            Ticker.Default = t;
            var view = Make(backdrop, null, t);
            while (t.Now < 1500) t.Tick(Math.Min(t.Now + 16, 1500));
            under = view.Pieces();
        }

        var u = new AchievementUnlockView(e, W, H, shorter ? AchievementUnlockView.SHORT : AchievementUnlockView.FULL);
        int n = (int)Math.Ceiling(u.Length / 1000 * fps) + 1;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        double worstFrame = 0;
        for (int i = 0; i < n; i++)
        {
            double ms = Math.Min(u.Length, i * 1000.0 / fps);
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var list = u.Pieces(ms);
            worstFrame = Math.Max(worstFrame, sw.Elapsed.TotalMilliseconds);
            // (the host's dim: one colour over the whole screen)
            var dim = new ScreenPiece { Id = "scrim", W = W, H = H, Opacity = u.Scrim(ms), Svg = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{W}\" height=\"{H}\"><rect x=\"0\" y=\"0\" width=\"{W}\" height=\"{H}\" fill=\"{AchievementUnlockView.SCRIM}\"/></svg>" };
            var over = Draw(Pieces.Compose((under ?? new List<ScreenPiece>()).Append(dim).Concat(list), W, H), PW, PH);
            Png.Write(Path.Combine(outDir, $"f{i:0000}.png"), PW, PH, over);
        }
        Console.WriteLine($"{n} frames in {outDir} ({clock.Elapsed.TotalSeconds:0.0} s); AchievementUnlockView.Pieces at most {worstFrame:0.000} ms a frame");
        return 0;
    }
}
