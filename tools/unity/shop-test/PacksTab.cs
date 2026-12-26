// dotnet run -c Release --project tools/unity/shop-test -- packsflow
//   The Gems tab's packs on a virtual clock: a tap anywhere on a card buys its own product, the first buy's 2X goes once it's
//   bought (its amount back to one pack's), every pack bought takes the bonus' line away, a pack added in config/offers still
//   fits the page, each pack bought opens as itself in the crystal cave with the server's gems, and the page at rest draws nothing again. Then what it leaves for the garbage collector. Exit code 1 when something's off.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SquishSquad.Anim;
using SquishSquad.Screens;

static partial class Program
{
    static int PacksFlow()
    {
        int bad = 0;
        void Ok(bool ok, string what) { if (!ok) bad++; Console.WriteLine((ok ? "  ok   " : "  FAIL ") + what); }
        var t = new Ticker(0);
        Ticker.Default = t;
        var p = ShopPlayer(0); p.Remove("gemFirst");
        string bought = null;
        var v = new ShopView(p, null, "gems", W, H, t, () => T0.AddMilliseconds(t.Now)) { OnBuyProduct = k => { bought = k; return Task.FromResult<IDictionary<string, object>>(null); } };
        void Run(double ms) { double end = t.Now + ms; while (t.Now < end) { t.Tick(t.Now + 16); v.Pieces(); } }
        void At(double x, double y) { v.Down((float)x, (float)y); v.Up((float)x, (float)y); Run(300); }
        HashSet<string> Ids() => v.Pieces().Select(x => x.Id).ToHashSet();
        Run(800);
        var packs = ShopData.Packs(null);
        Ok(packs.Count == 6, $"{packs.Count} packs");
        for (int i = 0; i < packs.Count; i++)
        {
            string want = ShopData.ProductKey((string)packs[i]["product"]);
            var b = v.BoxOf("pack:" + i);
            if (b == null) { Ok(false, "no pack:" + i); continue; }
            bought = null; At(b.Value.Cx, b.Value.Y + b.Value.H * 0.4); string top = bought;   // its picture
            bought = null; At(b.Value.Cx, b.Value.Y + b.Value.H * 0.87);                       // its button
            Ok(want != null && top == want && bought == want, $"card {i} ({packs[i]["name"]}): {bought}");
            Ok(b.Value.X >= 0 && b.Value.X + b.Value.W <= W && b.Value.Y + b.Value.H <= H, $"  on the page: {b.Value.X:0}-{b.Value.X + b.Value.W:0} x {b.Value.Y:0}-{b.Value.Y + b.Value.H:0}");
        }
        var ids = Ids();
        Ok(ids.Contains("gem-ribbon") && Enumerable.Range(0, 6).All(i => ids.Contains($"pack-{i}-2x")), "a new player: 2X on every pack, the bonus' line over them");
        p["gemFirst"] = new Dictionary<string, object> { ["gems_450"] = true }; v.SetProfile(p);
        string badge = v.Pieces().First(x => x.Id == "tab-gems").Svg;
        string sign = v.Pieces().First(x => x.Id == "pack-1-sign").Svg; ids = Ids();
        Ok(!ids.Contains("pack-1-2x") && ids.Contains("pack-0-2x"), "Pouch bought: its 2X gone, the others' stay");
        p["gemFirst"] = packs.ToDictionary(x => (string)x["product"], x => (object)true); v.SetProfile(p); ids = Ids();
        Ok(!ids.Contains("gem-ribbon") && !ids.Any(x => x.EndsWith("-2x")), "all bought: no 2X, no line");
        Ok(sign == v.Pieces().First(x => x.Id == "pack-1-sign").Svg, "Pouch's sign as it was after its own buy");
        Ok(badge != v.Pieces().First(x => x.Id == "tab-gems").Svg, "  and the Gems tab says 2X no more");
        Run(1000);
        var was = v.Pieces().ToDictionary(x => x.Id, x => x.Svg ?? x.Picture);
        int again = 0, count = 0; long bytes = 0;
        for (int f = 0; f < 120; f++)
        {
            t.Tick(t.Now + 16);
            long b = GC.GetAllocatedBytesForCurrentThread(); var now = v.Pieces(); bytes += GC.GetAllocatedBytesForCurrentThread() - b;
            count = now.Count(); foreach (var x in now) if (!was.TryGetValue(x.Id, out var m) || !ReferenceEquals(m, x.Svg ?? x.Picture)) again++;
        }
        Ok(again == 0, $"at rest: {again} pieces drawn again in 120 frames ({count} pieces, {bytes / 120.0 / 1024:0.0} KB of garbage a frame)");
        // bought: to the crystal cave, the pack itself to smash, the server's answer handed on; a cancel, a payment pending or
        // an answer with no gems opens nothing
        ChestRequest opened = null; IDictionary<string, object> answer = null;
        v.OnOpenChest = r => opened = r;
        v.OnBuyProduct = k => Task.FromResult(answer);
        var groups = new[] { "gemhandful", "gempouch", "gembag", "gemtreasure", "gemvault", "gemmountain" };
        for (int i = 0; i < packs.Count; i++)
        {
            answer = new Dictionary<string, object> { ["granted"] = "gems", ["gems"] = Convert.ToDouble(packs[i]["gems"]) * 2, ["doubled"] = true };
            opened = null; var b = v.BoxOf("pack:" + i).Value; At(b.Cx, b.Cy);
            Ok(opened != null && opened.Group == groups[i] && opened.IsPack && opened.PackName == (string)packs[i]["name"] && opened.JarGems == Convert.ToDouble(answer["gems"]) && ReferenceEquals(opened.Grant, answer), $"{packs[i]["name"]} bought: opens {opened?.Group ?? "nothing"}, +{opened?.JarGems}");
        }
        foreach (var (what, a) in new (string, IDictionary<string, object>)[] { ("cancelled", null), ("pending", new Dictionary<string, object> { ["pending"] = true }), ("no gems in the answer", new Dictionary<string, object> { ["granted"] = "gems" }) })
        {
            answer = a; opened = null; var b = v.BoxOf("pack:2").Value; At(b.Cx, b.Cy);
            Ok(opened == null, what + ": nothing opens");
        }
        // a seventh pack in config/offers
        var seven = packs.Concat(new[] { packs[5] }).Select(x => (object)x).ToList();
        v = new ShopView(p, new Dictionary<string, object> { ["packs"] = seven }, "gems", W, H, t, () => T0.AddMilliseconds(t.Now)); Run(800);
        var last = v.BoxOf("pack:6");
        Ok(last != null && last.Value.X + last.Value.W <= W && v.BoxOf("pack:0").Value.X >= 0, "seven packs: all on the page");
        Console.WriteLine(bad == 0 ? "packsflow: all right" : $"packsflow: {bad} failed");
        return bad == 0 ? 0 : 1;
    }
}
