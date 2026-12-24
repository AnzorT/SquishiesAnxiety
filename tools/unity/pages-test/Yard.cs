// The Yard Games page (unity/Assets/Scripts/Games/Yard/View/YardPageModel.cs) at the moments
// tools/unity/house/export-yardpage.mjs screenshotted it in the app: hoop and tramp bought (tramp's best 240), the row
// at its start, scrolled and at its end. Since 2026-12-11 the cards are poster cards (Games/Shared/PosterCard,
// Resources/Yard/page/posters: Mittens drawn in each), so Unity's row shows the same creature where the app's showed
// none (YardGames.posterRig off).
//   dotnet run -c Release --project tools/unity/pages-test -- yd
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using SquishSquad.Games.Yard.View;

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
