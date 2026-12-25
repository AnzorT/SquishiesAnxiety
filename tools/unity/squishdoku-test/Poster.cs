// dotnet run -c Release --project tools/unity/squishdoku-test -- poster <out.png> [key=value ...]
// The Game Park card's scene: a level (level 1 by default) played from the Unity code (SdLevel) with the cast given,
// its solution's cells tapped one by one, then the room and the board alone (no HUD: no pause, LV tag, hearts, clock,
// HINT, banner, buddy or card) drawn at 2536 x 1430, cropped to the card's 1.773 about the board.
//   lv=1  keys=berri,pina,boba,mittens (the board's creatures, in that order: the first goes to the first patch Pick
//   fills)  placed=4 (cells placed, row by row in `order`)  order=0,1,2,3 (the rows, in the order they're tapped)
//   gap=650 (ms between taps)  at=420 (ms after the last tap)  marks=  (cells held to a ✕ first, e.g. 1,6)
//   view=x,y,w (the crop in the 832 x 384 dp screen; its height is w / 1.773)  confetti=0 (1: the solve's bursts too)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using SquishSquad.Anim;
using SquishSquad.Games.Squishdoku;

static class PosterTest
{
    const int OutW = 2536, OutH = 1430;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static int Run(string[] args)
    {
        string outPng = args[1];
        var kv = new Dictionary<string, string>();
        for (int i = 2; i < args.Length; i++) { int e = args[i].IndexOf('='); if (e > 0) kv[args[i].Substring(0, e)] = args[i].Substring(e + 1); }
        string Get(string k, string d) => kv.TryGetValue(k, out var v) ? v : d;
        double Num(string k, double d) => double.Parse(Get(k, d.ToString(Inv)), Inv);
        int lv = (int)Num("lv", 1), placed = (int)Num("placed", 4);
        double gap = Num("gap", 650), at = Num("at", 420);
        bool confetti = Num("confetti", 0) != 0;

        var all = PlayTest.Art();
        var cast = new List<SdCreature>();
        foreach (var k in Get("keys", "berri,pina,boba,mittens").Split(','))
        {
            var c = all.FirstOrDefault(a => a.Key == k);
            if (c == null) { Console.WriteLine($"no creature {k}"); return 1; }
            cast.Add(c);
        }
        SdLevel.Profile = BlitzTest.PreviewPlayer();
        var tk = new Ticker(0);
        var xml = (Func<string, string>)(n => File.ReadAllText(Program.Res("Squishdoku/" + n + ".xml")));
        // (Pick at 0: the cast in the order given, each patch's creature as listed; then the page's 0.5 again)
        var was = SdLevel.Random;
        SdLevel.Random = () => 0;
        var L = new SdLevel(832, 384, lv, false, cast.ToArray(), cast[0], xml, tk) { AdsFree = true };
        SdLevel.Random = was;
        void Run(double ms) { double end = tk.Now + ms; while (tk.Now < end - 1e-9) { tk.Tick(Math.Min(tk.Now + 16, end)); L.Layers(); } }
        int N = L.Spec.N;
        Console.WriteLine($"level {lv}: {N} x {N}, regions {string.Join("", L.Spec.Puzzle.Regions)}, solution {string.Join(",", L.Spec.Puzzle.Solution)}");
        Run(3200);
        Console.WriteLine($"  phase {L.Phase} at {tk.Now} ms");
        foreach (var m in Get("marks", "").Split(',', StringSplitOptions.RemoveEmptyEntries)) { L.HoldCell(int.Parse(m)); Run(300); }
        var order = Get("order", string.Join(",", Enumerable.Range(0, N))).Split(',').Select(int.Parse).ToArray();
        for (int i = 0; i < placed && i < order.Length; i++)
        {
            int r = order[i], cell = r * N + L.Spec.Puzzle.Solution[r];
            L.TapCell(cell);
            Run(i == placed - 1 ? at : gap);
        }
        Console.WriteLine($"  phase {L.Phase} at {tk.Now} ms");

        // the room, the board and (confetti=1) the screen's bursts: everything before the HUD's first layer, then the bursts
        var layers = L.Layers();
        var keep = new List<SdLayer>();
        int hud = layers.FindIndex(l => l.Name == "banner" || l.Name == "crib lip");
        for (int i = 0; i < (hud < 0 ? layers.Count : hud); i++) keep.Add(layers[i]);
        if (confetti)
        {
            // (after the buddy's last layer, its body or its words: the bursts, then the cards; no card is up before 1700 ms)
            int b = layers.FindLastIndex(l => l.Name == "buddy" || l.Name == "bubble");
            for (int i = b + 1; i < layers.Count; i++) keep.Add(layers[i]);
        }
        Console.WriteLine($"  {keep.Count} of {layers.Count} layers: {string.Join(" | ", keep.Select(l => l.Name).Distinct().Take(40))}");

        // the crop: by default the whole height, centred on the board
        var geo = L.BoardGeo;
        double bx = L.AreaX + geo.Project(N / 2.0, N / 2.0).X;
        double vw = 384.0 * OutW / OutH, vx = Math.Max(0, Math.Min(832 - vw, bx - vw / 2)), vy = 0;
        var v = Get("view", null);
        if (v != null) { var p = v.Split(',').Select(s => double.Parse(s, Inv)).ToArray(); vx = p[0]; vy = p[1]; vw = p[2]; }
        double vh = vw * OutH / OutW;
        string F(double d) => d.ToString("0.###", Inv);
        var svg = Program.Screen(keep);
        svg = svg.Replace("width=\"832\" height=\"384\" viewBox=\"0 0 832 384\"", $"width=\"{F(vw)}\" height=\"{F(vh)}\" viewBox=\"{F(vx)} {F(vy)} {F(vw)} {F(vh)}\"");
        var top = geo.Project(0, 0); var bot = geo.Project(N, N);
        Console.WriteLine($"  board x {F(L.AreaX + geo.Project(0, N).X)}..{F(L.AreaX + geo.Project(N, N).X)}, top y {F(top.Y)}, bottom y {F(bot.Y)}; view {F(vx)},{F(vy)},{F(vw)} (h {F(vh)})");
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outPng)));
        Program.Draw(svg, outPng, OutW, OutH);
        Console.WriteLine($"  -> {outPng}");
        return 0;
    }
}
