// dotnet run -c Release --project tools/unity/shop-test -- coinsflow
//   The Coins tab (2026-12-25: the gem → coin swaps on a page of their own) on a virtual clock: the coin pill and the
//   "Not enough coins" sheet open it, each card swaps its own amount and
//   sends what it was swapped for to be smashed (the coins the server gave, none on an error), a player without the gems is told so and sent to
//   Gems, and the page at rest draws nothing again. Exit code 1 when something's off.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SquishSquad.Anim;
using SquishSquad.Screens;

static partial class Program
{
    static int CoinsFlow()
    {
        int bad = 0;
        void Ok(bool ok, string what) { if (!ok) bad++; Console.WriteLine((ok ? "  ok   " : "  FAIL ") + what); }
        var t = new Ticker(0);
        Ticker.Default = t;
        var p = ShopPlayer(0); p["coins"] = 10.0; p["gems"] = 1000.0;
        int swapped = -1; ChestRequest opened = null;
        var groups = new[] { "coinpot", "coinbarrel", "coinvault" };
        var v = new ShopView(p, null, "chests", W, H, t, () => T0.AddMilliseconds(t.Now))
        { OnSquad = (m, a) => { if (m == "swap") swapped = (int)Prof.Num(a["i"]); return Task.FromResult(FakeSquad(m, a, T0)); } };
        void Run(double ms) { double end = t.Now + ms; while (t.Now < end) { t.Tick(t.Now + 16); v.Pieces(); } }
        void Tap(string hit) { var b = v.BoxOf(hit); if (b == null) { Ok(false, "no " + hit + " to tap"); return; } v.Down(b.Value.Cx, b.Value.Cy); v.Up(b.Value.Cx, b.Value.Cy); Run(600); }
        Run(500);
        Tap("pill-coins"); Ok(v.Tab == "coins", "the coin pill opens Coins");
        Tap("pill-gems"); Ok(v.Tab == "gems" && v.BoxOf("swap:0") == null, "the gem pill opens Gems, with no swaps on it");
        Tap("tab-chests"); v.ShowGroup("snack"); Run(100);
        Tap("buy:snack:common"); Tap("broke-go"); Ok(v.Tab == "coins", "not enough coins for a chest: GET COINS opens Coins");
        for (int i = 0; i < ShopData.Swaps.Count; i++)
        {
            swapped = -1; v.OnOpenChest = null; Tap("swap:" + i);
            Ok(swapped == i && v.ToastText == $"+{Prof.Fmt(ShopData.Swaps[i].coins)} coins!", $"card {i}: {ShopData.Swaps[i].gems} gems, \"{v.ToastText}\"");
            opened = null; v.OnOpenChest = r => opened = r; Run(3000); Tap("swap:" + i);
            Ok(opened != null && opened.Group == groups[i] && opened.IsPack && opened.JarGems == ShopData.Swaps[i].coins && Prof.Num(Prof.Get(opened.Grant, "coins")) == ShopData.Swaps[i].coins && v.ToastText == null, $"card {i}: opens {opened?.Group} \"{opened?.PackName}\" +{opened?.JarGems}");
        }
        Run(4000);
        var was = v.Pieces().ToDictionary(x => x.Id, x => x.Svg ?? x.Picture);
        int again = 0;
        for (int f = 0; f < 120; f++) { t.Tick(t.Now + 16); foreach (var x in v.Pieces()) if (!was.TryGetValue(x.Id, out var m) || !ReferenceEquals(m, x.Svg ?? x.Picture)) again++; }
        Ok(again == 0, $"at rest: {again} pieces drawn again in 120 frames");
        var tabs = new[] { "daily", "chests", "deals", "gems", "coins" }.Select(k => v.BoxOf("tab-" + k).Value).ToArray();
        Console.WriteLine($"  tabs {tabs[0].X:0} to {tabs[4].X + tabs[4].W:0} of {W} dp");
        p["gems"] = 40.0; v.SetProfile(p);
        v.OnSquad = (m, a) => Task.FromException<IDictionary<string, object>>(new SquadError("not_enough_gems"));
        opened = null; Tap("swap:0"); Ok(opened == null, "a swap refused opens nothing"); Tap("broke-go"); Ok(v.Tab == "gems", "not enough gems for a swap: GET GEMS opens Gems");
        Console.WriteLine(bad == 0 ? "coinsflow: all right" : $"coinsflow: {bad} failed");
        return bad == 0 ? 0 : 1;
    }
}
