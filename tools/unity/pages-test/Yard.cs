// The Yard Games page (unity/Assets/Scripts/Games/Yard/View/YardPageModel.cs) at the moments
// tools/unity/house/export-yardpage.mjs screenshotted it in the app: hoop and tramp bought (tramp's best 240), the row
// at its start, scrolled and at its end. Since 2026-12-11 the cards are poster cards (Games/Shared/PosterCard,
// Resources/Yard/page/posters: Mittens drawn in each), so Unity's row shows the same creature where the app's showed
// none (YardGames.posterRig off).
//   dotnet run -c Release --project tools/unity/pages-test -- yd
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using SquishSquad.Games.Yard.View;
using SquishSquad.Menu;

static partial class Program
{
    static IEnumerable<object> YardScenes()
    {
        var text = File.ReadAllText(Res("Yard/page/yardpage.json"));
        var L = JsonSerializer.Deserialize<YardPageLayout>(text, Opts);
        var doc = JsonDocument.Parse(text).RootElement;
        double W = L.reference.px[0], H = L.reference.px[1];
        foreach (var s in doc.GetProperty("shots").EnumerateArray())
        {
            var owned = new HashSet<string>(); foreach (var o in s.GetProperty("owned").EnumerateArray()) owned.Add(o.GetString());
            var best = new Dictionary<string, int>(); foreach (var b in s.GetProperty("best").EnumerateObject()) best[b.Name] = b.Value.GetInt32();
            var m = new YardPageModel(L, W, H) { Open = owned.Contains, Best = id => best.TryGetValue(id, out var v) ? v : 0, Scroll = s.GetProperty("scroll").GetDouble() };
            Console.WriteLine($"{s.GetProperty("name").GetString()}: scroll {m.Scroll} of {m.ScrollMax:0.##} (app {L.scrollMax})");
            yield return Scene(s.GetProperty("name").GetString(), s.GetProperty("file").GetString(), null, "Yard/page", m.Draw(5000), new[] { W, H });
        }
    }

    // CHANGE on the page (the pill, a creature too worn out to play), the Characters page, CHOOSE, and back: its taps
    // checked, and with a frame rate every frame drawn (v-NNNN, for a video; the creatures are stills: no rigs here).
    //   dotnet run -c Release --project tools/unity/pages-test -- pick [fps]
    static IEnumerable<object> PickScenes(double fps)
    {
        var L = JsonSerializer.Deserialize<YardPageLayout>(File.ReadAllText(Res("Yard/page/yardpage.json")), Opts);
        var C = JsonSerializer.Deserialize<CharactersLayout>(File.ReadAllText(Res("Characters/characters.json")), Opts);
        void Check(bool ok, string what) { Console.WriteLine((ok ? "  ok  " : "  BAD ") + what); if (!ok) Environment.ExitCode = 1; }
        double W = L.reference.px[0], H = L.reference.px[1], now = 0; int n = 0; var frames = new List<object>(); var size = new[] { W, H };
        string player = C.demo.sel, name = Array.Find(C.roster, c => c.key == player).name; string chosen = null;
        YardPageModel Yard(string key, bool low) => new YardPageModel(L, W, H)
        {
            Open = id => id != "soccer", PlayerName = Array.Find(C.roster, c => c.key == key).name, PlayerStill = Array.Find(C.stills, s => s.key == key).still,
            LowWord = low ? "hungry" : null, LowText = low ? name + " is too hungry to play. Feed them in the Kitchen!" : null,
        };
        double fx = -1, fy = -1; var touches = new List<string>();
        void Run(double ms, string root, Func<double, PageDraw> draw)
        {
            double step = fps > 0 ? 1000 / fps : ms;
            for (double t = 0; t < ms - 1e-6; t += step) { now += step; var d = draw(now); if (fps <= 0) continue; frames.Add(Scene($"v-{n++:0000}", null, null, root, d, size)); touches.Add(fx < 0 ? "null" : FormattableString.Invariant($"[{fx:0},{fy:0}]")); }
        }
        var y = Yard(player, true); double pu = y.G.Pu;
        Run(1200, "Yard/page", t => y.Draw(t));
        // a game tapped: too hungry
        fx = 150 * pu; fy = 310 * pu; Check(y.HitTest(fx, fy, out var g) == YardPageModel.Hit.Card && g == "hoop", "Hoop Shot under the finger"); y.Held = YardPageModel.Hit.Card; y.HeldGame = g;
        Run(200, "Yard/page", t => y.Draw(t)); fx = -1; y.Held = YardPageModel.Hit.None; y.Toast(y.LowText, now); Run(2100, "Yard/page", t => y.Draw(t));
        // CHANGE
        fx = W - 90 * pu; fy = 34 * pu; Check(y.HitTest(fx, fy, out _) == YardPageModel.Hit.Player, "CHANGE under the finger"); y.Held = YardPageModel.Hit.Player;
        Run(200, "Yard/page", t => y.Draw(t)); fx = -1;
        var m = new CharactersModel(C, W, H, C.demo.owned, player, now) { OnChoose = k => chosen = k };
        double t0 = now; while (m.Loading(now)) Run(100, "Characters", m.Draw); Console.WriteLine($"the Characters page's loading screen: {now - t0:0} ms"); Run(900, "Characters", m.Draw);
        // another owned one's card, then CHOOSE
        string pick = null; for (double cy = 300; cy < 380 && pick == null; cy += 12) for (double cx = 60; cx < W / pu - 60 && pick == null; cx += 12) if (m.HitTest(cx * pu, cy * pu, out var k) == CharactersModel.HitKind.Card && k != player && m.Owns(k)) { pick = k; fx = (cx + 18) * pu; fy = (cy + 24) * pu; }
        Check(pick != null, "an owned creature's card in view: " + pick);
        m.Press(pick, now); Run(200, "Characters", m.Draw); m.Release(now); m.Choose(pick, now); fx = -1; Run(1100, "Characters", m.Draw);
        for (double cy = 60; cy < 284 && fx < 0; cy += 6) for (double cx = W / pu / 2; cx < W / pu && fx < 0; cx += 6) if (m.HitTest(cx * pu, cy * pu, out _) == CharactersModel.HitKind.Act) { fx = (cx + 30) * pu; fy = (cy + 14) * pu; }
        Check(fx > 0, "CHOOSE on the page"); m.Held = CharactersModel.HitKind.Act; Run(200, "Characters", m.Draw); m.Held = CharactersModel.HitKind.None; m.Act(now); fx = -1;
        Check(chosen == pick && m.InUse == pick, "CHOOSE: " + pick + " in use"); Run(1500, "Characters", m.Draw);
        // back: the Yard Games, played by it
        fx = 36 * pu; fy = 35 * pu; Check(m.HitTest(fx, fy, out _) == CharactersModel.HitKind.Back, "back under the finger"); m.Held = CharactersModel.HitKind.Back; Run(200, "Characters", m.Draw); fx = -1;
        y = Yard(chosen, false); Run(2500, "Yard/page", t => y.Draw(t));
        if (fps <= 0) { frames.Add(Scene("change-low", null, null, "Yard/page", Yard(player, true).Draw(now), size)); frames.Add(Scene("change-back", null, null, "Yard/page", y.Draw(now), size)); }
        else File.WriteAllText(Path.Combine(_out, "touches.json"), "[" + string.Join(",", touches) + "]");
        return frames;
    }

    // ycards (2026-12-21): each game's card in the middle of the row, every game bought, no bests yet (the BEST SCORE sign
    // saying NOT SET YET; none on Slide & Splash), at rest and held (a tap's press): the yard games' videos open on these
    static IEnumerable<object> YardCards()
    {
        var L = JsonSerializer.Deserialize<YardPageLayout>(File.ReadAllText(Res("Yard/page/yardpage.json")), Opts);
        double W = L.reference.px[0], H = L.reference.px[1];
        for (int i = 0; i < L.games.Length; i++)
        {
            var id = L.games[i].id;
            var m = new YardPageModel(L, W, H) { Open = _ => true, Best = _ => 0 };
            double cx = L.list.padL + i * (SquishSquad.Games.Shared.PosterCard.W + (double)L.list.gap);
            m.Scroll = Math.Max(0, Math.Min(m.ScrollMax, cx - (m.G.PgW - SquishSquad.Games.Shared.PosterCard.W) / 2));
            yield return Scene("ycard-" + id, null, null, "Yard/page", m.Draw(5000), new[] { W, H });
            m.Held = YardPageModel.Hit.Card; m.HeldGame = id;
            yield return Scene("ycard-" + id + "-held", null, null, "Yard/page", m.Draw(5000), new[] { W, H });
        }
    }
}
