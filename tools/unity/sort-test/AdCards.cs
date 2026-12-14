// dotnet run -c Release --project tools/unity/sort-test -- adcards <out dir>
// The results' ×2 (Ui/Cards/AdRowItem, 2026-12-14) on the four puzzle games' cards: a level's result (the shared card,
// Squish Sort's words; with and without NEXT) and Blitz's GAME OVER (SdBlitzCards.Over), drawn at moments through its
// countdown, and once doubled (its ad watched at 3 s): <name>-<ms>.png. AdOffer.Pay is counted: it must pay the card's
// coins once.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using SquishSquad.Anim;
using SquishSquad.Games.Sort;
using SquishSquad.Games.Squishdoku;
using SquishSquad.Ui.Blitz;
using SquishSquad.Ui.Cards;

static class AdCards
{
    static readonly Action Noop = () => { };

    public static int Run(string dir)
    {
        Directory.CreateDirectory(dir);
        TrioItem.Stills = true;
        var ars = new Dictionary<string, float>();
        foreach (var a in JsonDocument.Parse(File.ReadAllText(Program.Res("Stack/stack.json"))).RootElement.GetProperty("artList").EnumerateArray())
            ars[a.GetProperty("key").GetString()] = a.GetProperty("ar").GetSingle();
        TrioItem.ArOf = k => ars.TryGetValue(k, out var v) ? v : 1;
        string bg = File.ReadAllText(Program.Res("Sort/bg.xml"));
        double paid = 0;
        AdOffer.Pay = n => paid += n;
        AdOffer.AdsFree = () => false; AdOffer.Ready = () => true; AdOffer.NoAds = true;
        int bad = 0;
        foreach (var name in new[] { "result", "result-last", "over" })
            foreach (bool dbl in new[] { false, true })
            {
                const float W = 832, H = 384;
                var tk = new Ticker(0); Ticker.Default = tk;
                var before = new XpLevel(4, 40, 120); var after = new XpLevel(4, 70, 120);
                ICardView view; IEnumerable<CardItem> items; double coins;
                if (name == "over")
                {
                    var res = new SdBlitzCards.OverResult { Cleared = 7, Best = 9, Coins = 60, Xp = 20, Before = before, After = after };
                    var b = SdBlitzCards.Over(W, H, res, Noop, Noop, "round"); view = b; items = b.Items; coins = res.Coins; b.Show();
                }
                else
                {
                    var res = new SortCards.Result { Stars = 2, Coins = 45, Xp = 30, Before = before, After = after };
                    var c = SortCards.ResultCard(W, H, res, name == "result-last", Noop, Noop, Noop, new[] { "acorn", "aeroswift", "aurora" });
                    view = new CardView(c); items = c.Items; coins = res.Coins; c.Show(); c.Go();
                }
                var row = items.OfType<AdRowItem>().Single();
                paid = 0;
                double[] times = dbl ? new double[] { 3000, 3300, 4000 } : new double[] { 1200, 2600, 5000, 8100, 8500, 9500 };
                // ADVID=1: the frames of GAME OVER's last seconds, 30 a second (<dir>/vid/f00000.png), for a video
                if (Environment.GetEnvironmentVariable("ADVID") == "1") { if (name != "over" || dbl) continue; Directory.CreateDirectory(Path.Combine(dir, "vid")); times = Enumerable.Range(0, 90).Select(i => 6000 + i * 1000 / 30.0).ToArray(); }
                foreach (var ms in times)
                {
                    while (tk.Now < ms) { tk.Tick(Math.Min(tk.Now + 16, ms)); if (dbl && tk.Now >= 2900 && paid == 0) row.TestDouble(); }
                    view.Update();
                    string file = Environment.GetEnvironmentVariable("ADVID") == "1" ? Path.Combine(dir, "vid", $"f{Array.IndexOf(times, ms):00000}.png") : Path.Combine(dir, $"{name}{(dbl ? "-x2" : "")}-{ms}.png");
                    Png.Write(file, 1664, 768, Render.Draw(bg, new SortLayer[0], new[] { view }, 1664, 768));
                }
                bool ok = dbl ? paid == coins : paid == 0;
                if (!ok) bad++;
                Console.WriteLine($"{name}{(dbl ? " x2" : "")}: paid {paid} (the card's coins {coins}) {(ok ? "ok" : "WRONG")}");
            }
        return bad;
    }
}
