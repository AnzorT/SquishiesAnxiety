// dotnet run -c Release --project tools/unity/squishdoku-test -- shots <out dir> [scale]
// Pictures of Squishdoku's screens from the Unity code, to look at (no app picture to compare with): the hub, the map,
// HOW TO PLAY, a level being played (a ✕ held in, a mistake, the hearts, the bar's stars), the rescue offer, the result
// card, the star gate's card, Blitz's instructions and a run. Each <name>.png at `scale` (1.5: 1248 x 576).
using System;
using System.Collections.Generic;
using System.IO;
using SquishSquad.Anim;
using SquishSquad.Games.Squishdoku;
using SquishSquad.Vector;

static class ShotsTest
{
    static string _dir;
    static double _k = 1.5;

    static void Draw(string name, IEnumerable<SdLayer> layers)
    {
        var svg = Program.Screen(layers);
        int W = (int)Math.Round(832 * _k), H = (int)Math.Round(384 * _k);
        Program.Render(svg, W, H, Path.Combine(_dir, name + ".png"));
        Console.WriteLine($"  {name}.png");
    }

    static SdCreature[] Cast()
    {
        var all = PlayTest.Art();
        var want = new[] { "mittens", "berri", "boba", "acorn", "boo", "kiwi", "nori", "octo", "zappi", "drako" };
        var o = new List<SdCreature>();
        foreach (var k in want) foreach (var c in all) if (c.Key == k) o.Add(c);
        return o.ToArray();
    }

    public static int Run(string dir, double k)
    {
        _dir = dir; _k = k;
        Directory.CreateDirectory(dir);
        var cast = Cast();
        var xml = (Func<string, string>)(n => File.ReadAllText(Program.Res("Squishdoku/" + n + ".xml")));

        // ---- a level ----
        SdLevel.Profile = BlitzTest.PreviewPlayer();
        var tk = new Ticker(0);
        void Run(double ms) { double end = tk.Now + ms; while (tk.Now < end) tk.Tick(Math.Min(tk.Now + 16, end)); }
        var L = new SdLevel(832, 384, 12, false, cast, cast[0], xml, tk);
        (float, float) Cell(int r, int c) { var q = L.BoardGeo.Project(c + 0.5, r + 0.5); return ((float)(L.AreaX + q.X), (float)q.Y); }
        int Sol(int r) => L.Spec.Puzzle.Solution[r];
        int Wrong(int r) => (Sol(r) + 1) % L.Spec.N;
        Run(1200);
        Draw("level-start", L.Layers());
        L.TapCell(0 * L.Spec.N + Sol(0)); Run(700);
        L.TapCell(1 * L.Spec.N + Sol(1)); Run(1200);
        Draw("level-placed", L.Layers());
        // HINT: the first for the ad (free with Remove Ads here), then it's the gems' button
        L.AdsFree = true; L.TapHint(); Run(900);
        Draw("level-hint", L.Layers());
        L.AdsFree = false;
        // a ✕ held in
        var (x, y) = Cell(3, Wrong(3));
        L.Down(x, y); Run(400); Draw("level-hold-x", L.Layers()); L.Up(x, y); Run(300);
        // a mistake: a heart goes
        L.TapCell(2 * L.Spec.N + Wrong(2)); Run(260);
        Draw("level-mistake", L.Layers());
        Run(1500);
        Draw("level-after-mistake", L.Layers());
        // two more: out of hearts, the rescue offer
        L.TapCell(4 * L.Spec.N + Wrong(4)); Run(400);
        L.TapCell(2 * L.Spec.N + (Sol(2) + 2) % L.Spec.N); Run(2600);
        Draw("level-rescue", L.Layers());
        Console.WriteLine($"  (phase {L.Phase})");

        // the result card
        SdLevel.Profile = BlitzTest.PreviewPlayer();
        var tk2 = new Ticker(0); tk = tk2;
        var R = new SdLevel(832, 384, 12, false, cast, cast[0], xml, tk);
        Run(1200);
        for (int r = 0; r < R.Spec.N; r++) { R.TapCell(r * R.Spec.N + R.Spec.Puzzle.Solution[r]); Run(120); }
        Run(4500);
        Draw("level-result", R.Layers());

        // ---- the screen: hub, rules, map ----
        tk = new Ticker(0);
        SdLevel.Profile = BlitzTest.PreviewPlayer();
        SdScreen.Today = () => new DateTime(2026, 12, 12);
        var S = new SdScreen(832, 384, cast, cast[0], xml, ScreenTest.HeadOf, tk) { AdsFree = true, Save = false };
        Run(1500);
        Draw("hub", S.Layers());
        S.Tap(SdHub_Rules(S).x, SdHub_Rules(S).y); Run(1500);
        Draw("rules", S.Layers());
        S.Press("GOT IT"); Run(800);
        // the hub before Blitz opens (Screens/Common/Unlocks: level 9)
        SquishSquad.Screens.Unlocks.Level = () => 4;
        var S0 = new SdScreen(832, 384, cast, cast[0], xml, ScreenTest.HeadOf, tk) { AdsFree = true, Save = false };
        Run(1500);
        Draw("hub-blitz-locked", S0.Layers());
        SquishSquad.Screens.Unlocks.Level = () => 50;
        // the map, a player at a gate (level 21, few stars)
        var sdk = (IDictionary<string, object>)SdLevel.Profile["sdk"];
        sdk["lv"] = 21.0;
        var best = new Dictionary<string, object>();
        for (int i = 1; i <= 20; i++) best[i.ToString()] = (double)(i % 3 == 0 ? 1 : 2);
        sdk["best"] = best;
        var hub = S.Hub.Regular;
        S.Tap(hub.x + hub.w / 2, hub.y + hub.h / 2); Run(2500);
        Draw("map", S.Layers());
        // a tap on the held level: the gate's card
        S.Map.Press(20); Run(900);
        Draw("map-gated", S.Layers());

        // ---- Blitz ----
        tk = new Ticker(0);
        SdLevel.Profile = BlitzTest.PreviewPlayer();
        var B = new SdBlitz(832, 384, cast, cast[0], xml, tk) { AdsFree = true, Save = false };
        Run(900);
        Draw("blitz-intro", B.Layers());
        B.Press("START"); Run(3600);
        Draw("blitz-play", B.Layers());
        return 0;
    }

    static (float x, float y) SdHub_Rules(SdScreen s) { var r = s.Hub.Rules; return (r.x + r.w / 2, r.y + r.h / 2); }
}
