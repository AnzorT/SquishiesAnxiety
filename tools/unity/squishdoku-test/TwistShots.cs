// dotnet run -c Release --project tools/unity/squishdoku-test -- twistshots [out dir]
// The screenshots of Squishdoku's new-difficulty cards (Ui/Cards/TwistShotCard, 2026-12-16): the first level of each
// bigger board (Levels.SIZE_NEWS), played from the Unity code (SdLevel) until the banner is gone and a few squishies are
// on it, drawn with the reference rasteriser and cut round the board to the cards' 832 x 520 px (SHOT_AR). Written to
// unity/Assets/Resources/Squishdoku/twists/<key>.png unless another dir is given.
using System;
using System.IO;
using SquishSquad.Anim;
using SquishSquad.Games.Squishdoku;
using SquishSquad.Ui.Cards;

static class TwistShotsTest
{
    public static int Run(string dir)
    {
        dir ??= Program.Res("Squishdoku/twists");
        Directory.CreateDirectory(dir);
        var all = Array.FindAll(PlayTest.Art(), c => InGame.Key(c.Key));   // (only the groups in the game)
        var xml = (Func<string, string>)(n => File.ReadAllText(Program.Res("Squishdoku/" + n + ".xml")));
        foreach (var (lv, key) in Levels.SIZE_NEWS)
        {
            SdLevel.Profile = BlitzTest.PreviewPlayer();
            var tk = new Ticker(0);
            void Run(double ms) { double end = tk.Now + ms; while (tk.Now < end) tk.Tick(Math.Min(tk.Now + 16, end)); }
            var cast = SdCreature.Pick(all, 12);
            var L = new SdLevel(832, 384, lv, false, cast, cast[0], xml, tk) { ShowNews = false };
            Run(3600);
            // a few in their places, the rows apart (the bigger the board, the more)
            int n = L.Spec.N, put = Math.Min(n - 1, 2 + n / 3);
            for (int i = 0; i < put; i++) { int r = (i * 2) % n; L.TapCell(r * n + L.Spec.Puzzle.Solution[r]); Run(500); }
            Run(1400);
            // the board's box on the screen, and the cut round its middle: under the HUD to the bottom, SHOT_AR's width
            double x0 = double.MaxValue, x1 = double.MinValue;
            foreach (var (c, r) in new[] { (0, 0), (n, 0), (0, n), (n, n) }) { var q = L.BoardGeo.Project(c, r); x0 = Math.Min(x0, L.AreaX + q.X); x1 = Math.Max(x1, L.AreaX + q.X); }
            // (under the HUD: the level's name and HINT at the sides would be cut in half)
            double cy = 80, ch = 384 - cy, cw = ch / TwistShotCard.SHOT_AR, cx = Math.Max(0, Math.Min(832 - cw, (x0 + x1) / 2 - cw / 2));
            var svg = Crop(Program.Screen(L.Layers()), cx, cy, cw, ch);
            var png = Path.Combine(dir, key + ".png");
            Program.Render(svg, 832, 520, png);
            Console.WriteLine($"  level {lv} ({n}x{n}): {png}");
        }
        return 0;
    }

    /// <summary>The screen's svg cut to (x, y, w, h) dp.</summary>
    public static string Crop(string svg, double x, double y, double w, double h)
    {
        int end = svg.IndexOf('>');
        string F(double v) => v.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
        return $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(w)}\" height=\"{F(h)}\" viewBox=\"{F(x)} {F(y)} {F(w)} {F(h)}\">" + svg.Substring(end + 1);
    }
}
