// dotnet run -c Release --project tools/unity/shop-test -- chestsflow
//   The Chests tab's scene cards (Snack Shack, Fruit Patch, Pet Shop) and their window on a virtual clock: each group shows its
//   four chests on the page, OPEN buys its own chest, the icon and the card's picture open who's inside (exactly the chest's own
//   pool, the copies found on it), a copy more shows at once, the birthday's half price shows and goes, a chest with many in it
//   scrolls by a drag and the wheel, and at rest nothing is drawn again. Exit code 1 when something's off.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SquishSquad.Anim;
using SquishSquad.Screens;

static partial class Program
{
    static List<string> ArtOut() { ShopData.Ensure(); return ShopData.ArtIds(ShopData.Hidden); }
    /// <summary>Adds squishies to Snack Shack's Common chest (`n` in it then), as later drops will: others' stills, other names' ids.</summary>
    static void ManyInside(int n)
    {
        ShopData.Ensure();
        foreach (var c in ShopData.All.Where(c => !c.Reward && !c.Pass && c.Set != "snack").Take(n).ToList())
            ShopData.All.Add(new SquadCreature { Id = "many-" + c.Id, Key = c.Key, Name = c.Name, Set = "snack", Rar = 0 });
        int extra = ShopData.ChestPool("snack", "common", ArtOut()).Count - n;
        if (extra > 0) ShopData.All.RemoveRange(ShopData.All.Count - extra, extra);
    }

    static int ChestsFlow()
    {
        int bad = 0;
        void Ok(bool ok, string what) { if (!ok) bad++; Console.WriteLine((ok ? "  ok   " : "  FAIL ") + what); }
        var t = new Ticker(0);
        Ticker.Default = t;
        var p = ShopPlayer(0); p["coins"] = 99999.0; p["gems"] = 99999.0;
        string moved = null, opened = null; List<string> decoded = null;
        ShopView Made() => new ShopView(p, null, "chests", W, H, t, () => T0.AddMilliseconds(t.Now))
        {
            OnSquad = (m, a) => { moved = $"{m} {a["group"]} {a["size"]}"; return Task.FromResult(FakeSquad(m, a, T0)); },
            OnOpenChest = r => opened = r.Group + " " + r.Size, Decode = l => decoded = l.ToList(),
        };
        var v = Made();
        void Run(double ms) { double end = t.Now + ms; while (t.Now < end) { t.Tick(t.Now + 16); v.Pieces(); } }
        void Tap(float x, float y) { v.Down(x, y); v.Up(x, y); Run(700); }
        List<string> Ids() => v.Pieces().Select(x => x.Id).ToList();
        List<string> Inside() => v.Pieces().Where(x => x.Id.StartsWith("who-pic-")).Select(x => x.Picture).ToList();
        Run(500);
        var sizes = new[] { "common", "rare", "epic", "legendary" };
        foreach (var g in new[] { "snack", "fruit", "pet" })
        {
            v.ShowGroup(g); Run(100);
            var ids = Ids();
            Ok(sizes.All(z => ids.Contains($"ch-{g}-{z}") && ids.Contains($"ch-{g}-{z}-who")), g + ": its four chests, each with its icon");
            foreach (var z in sizes)
            {
                var art = v.BoxOf($"art:{g}:{z}").Value; var buy = v.BoxOf($"buy:{g}:{z}").Value; var who = v.BoxOf($"who:{g}:{z}").Value;
                bool on = new[] { art, buy, who }.All(b => b.X >= 0 && b.Y >= 0 && b.X + b.W <= W && b.Y + b.H <= H);
                moved = opened = null; Tap(buy.Cx, buy.Cy);
                bool bought = moved == $"groupChest {g} {z}" && opened == $"{g} {z}";
                var want = ShopData.ChestPool(g, z, ArtOut()).Select(c => $"Characters/still/{c.Key}.png").ToList();
                decoded = null; Tap(who.Cx, who.Cy);
                bool icon = v.SheetType == "who" && Inside().SequenceEqual(want) && decoded != null && decoded.SequenceEqual(want);
                var close = v.BoxOf("sheet-close").Value; var sheet = v.BoxOf("sheet").Value;
                on &= sheet.X >= 0 && sheet.Y >= 0 && sheet.X + sheet.W <= W && sheet.Y + sheet.H <= H && close.Y >= 0;
                Tap(close.Cx, close.Cy); bool shut = v.SheetType == null;
                Tap(art.Cx, art.Cy); bool pic = v.SheetType == "who";
                Tap(4, H - 4); shut &= v.SheetType == null;
                Ok(on && bought && icon && pic && shut, $"  {z}: {(on ? "" : "OFF THE PAGE ")}{(bought ? "bought" : "NOT BOUGHT " + moved)}, inside {string.Join(", ", want.Select(x => x.Substring(17).Replace(".png", "")))}{(icon ? "" : " NOT BY ITS ICON")}{(pic ? "" : " NOT BY ITS PICTURE")}{(shut ? "" : " NOT SHUT")}");
            }
        }
        // a copy more: on its card at once, the others' as they were
        v.ShowGroup("snack"); Run(100);
        var w = v.BoxOf("who:snack:common").Value; Tap(w.Cx, w.Cy);
        var pool = ShopData.ChestPool("snack", "common", ArtOut());
        int at = pool.FindIndex(c => !Prof.Owns(p, c.Id));
        string Tile(int i) => v.Pieces().First(x => x.Id == "who-tile-" + i).Svg;
        string a0 = Tile(at), b0 = Tile((at + 1) % pool.Count);
        Prof.Map(p["copies"])[pool[at].Id] = ShopData.CopiesHad(p, pool[at].Id) + 1; v.SetProfile(p);
        Ok(Tile(at) != a0 && Tile((at + 1) % pool.Count) == b0, $"{pool[at].Name}: a copy more, on its card only");
        // at rest, the window up and not
        void Rest(string what)
        {
            Run(1000);
            var was = v.Pieces().ToDictionary(x => x.Id, x => x.Svg ?? x.Picture);
            int again = 0, count = 0; long bytes = 0;
            for (int f = 0; f < 120; f++)
            {
                t.Tick(t.Now + 16);
                long b = GC.GetAllocatedBytesForCurrentThread(); var now = v.Pieces(); bytes += GC.GetAllocatedBytesForCurrentThread() - b;
                count = now.Count; foreach (var x in now) if (!was.TryGetValue(x.Id, out var m) || !ReferenceEquals(m, x.Svg ?? x.Picture)) again++;
            }
            Ok(again == 0, $"{what} at rest: {again} pieces drawn again in 120 frames ({count} pieces, {bytes / 120.0 / 1024:0.0} KB of garbage a frame)");
        }
        Rest("the window"); Tap(4, H - 4); Rest("the page");
        // as the window opens nothing is drawn twice
        w = v.BoxOf("who:snack:rare").Value; v.Down(w.Cx, w.Cy); v.Up(w.Cx, w.Cy);
        var first = new Dictionary<string, string>(); int twice = 0;
        for (int f = 0; f < 60; f++) { t.Tick(t.Now + 16); foreach (var x in v.Pieces()) { var m = x.Svg ?? x.Picture; if (first.TryGetValue(x.Id, out var o) && x.Id.StartsWith("who-") && !ReferenceEquals(o, m)) twice++; first[x.Id] = m; } }
        Ok(twice == 0, "the window opens without drawing anything twice"); Tap(4, H - 4);
        // the birthday's half price, and after it
        string Btn() => v.Pieces().First(x => x.Id == "btn-buy:snack:common").Svg;
        string full = Btn();
        p["bday"] = new Dictionary<string, object> { ["y"] = 2000.0, ["until"] = (T0 - new DateTime(1970, 1, 1)).TotalMilliseconds + t.Now + 3000 }; v.SetProfile(p);
        string half = Btn(); Run(4000);
        Ok(half != full && Btn() == full, "the birthday: half the price, then the whole again");
        // many in a chest
        ManyInside(21); v = Made(); Run(500); v.ShowGroup("snack"); Run(100);
        w = v.BoxOf("who:snack:common").Value; Tap(w.Cx, w.Cy);
        int seen0 = Inside().Count; string top = Inside()[0];
        v.Down(W / 2, H * 0.7f); for (int i = 1; i <= 40; i++) { v.Move(W / 2, H * 0.7f - i * 10); Run(16); }
        v.Up(W / 2, H * 0.3f); Run(100);
        var seen1 = Inside(); var lastAll = ShopData.ChestPool("snack", "common", ArtOut()).Last().Key;
        Ok(v.SheetType == "who" && seen0 < 21 && !seen1.Contains(top) && seen1.Contains($"Characters/still/{lastAll}.png"), $"21 in a chest: {seen0} on the window at first, a drag brings the last ({lastAll})");
        v.Wheel(W / 2, H / 2, -9999); Ok(Inside().Contains(top), "  the wheel back up");
        var sh = v.BoxOf("sheet").Value; Ok(sh.Y >= 0 && sh.Y + sh.H <= H, $"  on the screen: {sh.Y:0}-{sh.Y + sh.H:0} of {H:0}");
        Rest("  the window with many");
        Console.WriteLine(bad == 0 ? "chestsflow: all right" : $"chestsflow: {bad} failed");
        return bad == 0 ? 0 : 1;
    }
}
