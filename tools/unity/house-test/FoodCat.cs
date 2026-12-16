// `foodcat` (2026-12-08): the Kitchen catalog's Food section off Unity (House/HouseShop.cs's food cards on House/HouseFood):
// the tabs (Food after Electronics, only in the kitchen, hidden with Feed Squad), the 20 foods tier by tier over five
// spreads of 4 (2026-12-12: 2 cards a page), locks by the fridge owned (a bigger one opens the smaller ones' too), BUY
// (it opens the detail, 2026-12-12; the detail's Buy: coins as BuyR spends them, Not enough coins, FreeShop, +5 a pack,
// the save, the toasts), paging into and out of it, nothing of it in All. Then the spread
// drawn as HouseShopView puts it together (the book's pieces from Resources/House/shop, the cards and tabs from
// House/HouseShopLook) at the A15's scale (2.75 px a frame px) to PNGs, to look at before a build.
//   dotnet run -c Release --project tools/unity/house-test -- foodcat [outDir]   (outDir "-": the checks only; a picture ~2 min)
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using SquishSquad.House;
using SquishSquad.Ui;
using SquishSquad.Vector;

static class FoodCat
{
    static int _bad;
    static void Check(bool ok, string what) { if (!ok) _bad++; Console.WriteLine((ok ? "  ok  " : "  BAD ") + what); }

    public static int Run(string outDir)
    {
        _bad = 0;
        var d = Program.Data();
        var hs = new HouseSave(d);
        hs.Load(null, 30, new List<int> { 1 }, "kitchen");
        if (hs.Cur != "kitchen") hs.EnterRoom("kitchen");
        var sim = new HouseCreatures(hs, new HouseWalk(File.ReadAllText(Path.Combine(Program.Res, "walk.json"))));
        double coins = 1000; sim.Coins = () => coins; sim.Spend = n => { if (coins < n) return false; coins -= n; return true; };
        var toasts = new List<string>(); sim.Toast = t => toasts.Add(t);
        int saves = 0, coinCalls = 0; sim.Saved = () => saves++; sim.CoinsChanged = () => coinCalls++;
        string Last() => toasts.Count > 0 ? toasts[toasts.Count - 1] : "";
        var owned = hs.H.Ensure("owned");
        // a new house: no fridge bought (the tier-1 foods are open anyway)
        foreach (var k in new List<string>(owned.Keys)) if (HouseFood.IsFridge(d.Row(k.Replace("R:", "")))) owned.Remove(k);

        sim.OpenCat();
        var v = sim.Rc();
        var tabs = string.Join(",", v.cats.ConvertAll(c => c.id));
        Check(sim.CRm == "KIT", "the catalog opens on the kitchen (" + sim.CRm + ")");
        Check(tabs == "Walls,Floor,Ceiling,Furniture,Electronics,Food,All", "the kitchen's tabs: " + tabs);
        Check(v.cats.Find(c => c.id == "Food").any, "Food is a live tab");
        sim.SetCat("Food");
        v = sim.Rc();
        Check(sim.CurCat() == "Food" && v.np == 5 && v.cards.Count == 4, $"Food: 5 spreads, 4 cards on the first ({v.np}, {v.cards.Count})");
        // every spread's cards, in order
        List<ShopCard> AllFood() { var all = new List<ShopCard>(); int pg = sim.CPg; var r0 = sim.Rc(); for (int i = 0; i < r0.np; i++) { sim.CPg = i; all.AddRange(sim.Rc().cards); } sim.CPg = pg; return all; }
        var all = AllFood();
        var ids = string.Join(",", all.GetRange(0, 12).ConvertAll(c => c.Food));
        Check(all.Count == 20 && ids == "apple,banana,carrot,corn,strawberry,watermelon,lemon,pepper,juice,noodles,fish,cookie", "the first three spreads tier by tier: " + ids);
        Check(v.tierTxt.StartsWith("Packs of 5"), "the top line: " + v.tierTxt);
        var apple = all[0]; var straw = all[4]; var juice = all[8];
        Check(apple.Id == "food:apple" && apple.Name == "Apple" && apple.Tier == "Pack of 5" && apple.Price == "50" && apple.BTxt == "BUY" && !apple.Locked && apple.Have == HouseFood.StarterEach, $"Apple: open, Pack of 5, 50 coins, BUY, has the starter {HouseFood.StarterEach} ({apple.Have})");
        Check(straw.Locked && straw.BTxt == "LOCKED" && straw.Look == "lock" && straw.Need == "Needs the Fridge (Lv 11)", "Strawberry locked: " + straw.Need);
        Check(juice.Locked && juice.Need == "Needs the French-Door Fridge (Lv 17)" && juice.Price == "175", "Juice box locked: " + juice.Need + ", " + juice.Price);
        Check(!sim.RcList("KIT", "All").Exists(r => r.Str("id").StartsWith("food:")), "no food in All");

        // BUY: the card's opens the detail (2026-12-12, the user: "BUY only opens the popup"); its Buy buys
        toasts.Clear(); sim.CardAct("food:apple");
        Check(sim.Det == "food:apple" && coins == 1000 && HouseFood.Count(hs, "apple") == HouseFood.StarterEach, "the card's BUY opens Apple's detail, nothing bought");
        sim.BuyR("food:apple");
        Check(coins == 950 && HouseFood.Count(hs, "apple") == HouseFood.StarterEach + 5 && Last() == "+5 Apple" && saves == 1 && coinCalls == 1, $"its Buy: 950 coins ({coins}), {HouseFood.Count(hs, "apple")} apples, toast \"{Last()}\", saved {saves}, coins pill told {coinCalls}");
        Check(sim.Det == "food:apple", "the detail stays after a food's Buy");
        sim.CloseDet();
        v = sim.Rc(); Check(v.cards[0].Have == HouseFood.StarterEach + 5 && v.cards[0].Cnt == "x10", "the card's count went up (" + v.cards[0].Have + ")");
        sim.BuyR("food:apple"); Check(HouseFood.Count(hs, "apple") == HouseFood.StarterEach + 10 && coins == 900, "bought again: another 5");
        toasts.Clear(); int vs = HouseFood.Version; sim.CardAct("food:strawberry");
        Check(coins == 900 && HouseFood.Count(hs, "strawberry") == 0 && Last() == "Buy the Fridge (Lv 11) to unlock this" && HouseFood.Version == vs, "a locked food: nothing spent, toast \"" + Last() + "\"");
        coins = 30; toasts.Clear(); sim.BuyR("food:banana");
        Check(coins == 30 && HouseFood.Count(hs, "banana") == HouseFood.StarterEach && Last() == "Not enough coins", "30 coins: \"" + Last() + "\", nothing added");
        sim.FreeShop = true; sim.BuyR("food:banana"); sim.FreeShop = false;
        Check(coins == 30 && HouseFood.Count(hs, "banana") == HouseFood.StarterEach + 5, "FreeShop: a pack for nothing");
        coins = 5000;

        // fridges
        owned["R:KIT-035"] = 1.0; sim.Bumped(); all = AllFood();
        Check(!all[4].Locked && all[4].BTxt == "BUY" && all[8].Locked, "the Fridge bought: tier 2 open, tier 3 still locked");
        sim.BuyR("food:strawberry"); Check(HouseFood.Count(hs, "strawberry") == 5 && coins == 4900, "Strawberry bought (5, 100 coins)");
        owned.Remove("R:KIT-035"); owned["R:KIT-075"] = 1.0; sim.Bumped();
        Check(HouseFood.Open(hs, "strawberry") && HouseFood.Open(hs, "juice") && HouseFood.Open(hs, "pizza") && !HouseFood.Open(hs, "donut"), "the Chef's Fridge alone opens tiers 1-4, not 5");

        // the detail
        sim.OpenDet("food:pizza"); var dt = sim.Rd();
        Check(dt != null && dt.Name == "Pizza slice" && dt.Own == "You have 0" && dt.CanBuy && !dt.Locked && !dt.HasPlace && dt.Price == "275", $"Pizza's detail: {dt?.Name}, {dt?.Own}, Buy · {dt?.Price}");
        sim.BuyR("food:pizza"); dt = sim.Rd();
        Check(sim.Det == "food:pizza" && dt.Own == "You have 5" && coins == 4625, "the detail's Buy: a pack, the detail stays (" + dt.Own + ")");
        sim.PlaceR("food:pizza"); Check(sim.Det == "food:pizza", "Place does nothing for a food");
        sim.OpenDet("food:lollipop"); dt = sim.Rd();
        Check(dt.Locked && !dt.CanBuy && dt.LockTxt == "Needs the Mega Fridge" && dt.Desc.Contains("Mega Fridge (Lv 29), in Electronics"), "Lollipop's detail locked: \"" + dt.LockTxt + "\"; " + dt.Desc);
        sim.CloseDet();

        // paging into and out of Food
        sim.SetCat("Electronics"); var ve = sim.Rc(); sim.CPg = ve.np - 1; sim.NextPage();
        Check(sim.CCt == "Food" && sim.CPg == 0, "next from Electronics' last page: Food page 1");
        for (int k = 1; k < 5; k++) sim.NextPage();
        Check(sim.CCt == "Food" && sim.CPg == 4, "next x 4: Food's spread 5");
        sim.NextPage(); Check(sim.CCt == "All" && sim.CPg == 0, "next: All");
        sim.PrevPage(); Check(sim.CCt == "Food" && sim.CPg == 4, "back from All: Food's last spread");
        v = sim.Rc(); Check(v.cards.Count == 4 && v.cards[3].Food == "lollipop", "spread 5: .. lollipop (" + v.cards.Count + ")");

        // the save
        // (what HouseScreen writes: ToJsonKeepingUnknown; loaded, then written and loaded again)
        var hs2 = new HouseSave(d); hs2.Load(hs.ToJsonKeepingUnknown(), 30, new List<int> { 1 }, "kitchen");
        var hs3 = new HouseSave(d); hs3.Load(hs2.ToJsonKeepingUnknown(), 30, new List<int> { 1 }, "kitchen");
        Check(HouseFood.Count(hs2, "apple") == HouseFood.StarterEach + 10 && HouseFood.Count(hs2, "pizza") == 5 && HouseFood.Count(hs3, "pizza") == 5 && HouseFood.Count(hs3, "banana") == HouseFood.StarterEach + 5,
            $"the counts come back from the save, twice (apples {HouseFood.Count(hs2, "apple")}, pizza {HouseFood.Count(hs3, "pizza")})");

        // the other rooms, and Feed Squad hidden
        hs.EnterRoom("living"); sim.OpenCat(); v = sim.Rc();
        Check(!v.cats.Exists(c => c.id == "Food"), "the living room's catalog has no Food tab");
        hs.EnterRoom("kitchen");
        try
        {
            HouseGames.Set(new Dictionary<string, object> { ["kitchen"] = new Dictionary<string, object> { ["feed"] = true } });
            sim.OpenCat(); sim.SetCat("Food"); v = sim.Rc();
            Check(!v.cats.Exists(c => c.id == "Food") && sim.CurCat() != "Food", "Feed Squad hidden: no Food tab (" + sim.CurCat() + ")");
        }
        finally { HouseGames.Reset(); }
        Console.WriteLine(_bad == 0 ? "foodcat: all ok" : $"foodcat: {_bad} failed");

        // ---- the spreads to PNGs (outDir "-": the checks only) ----
        if (outDir == "-") return _bad;
        Directory.CreateDirectory(outDir);
        UiFont.ReadJson = n => File.ReadAllText(Path.Combine(Program.Repo, "unity/Assets/Resources/Fonts", n + ".json"));
        var opts = new System.Text.Json.JsonSerializerOptions { IncludeFields = true };
        UiFont.ParseJson = j => System.Text.Json.JsonSerializer.Deserialize<UiFontData>(j, opts);
        SvgText.Install();
        ReferenceRaster.LoadImage = LoadImage;
        var shop = (JObj)HouseJson.Parse(File.ReadAllText(Path.Combine(Program.Res, "shop.json")));
        // a new kitchen again: only the starters, 1,250 coins
        hs.H.Remove(HouseFood.Key); foreach (var k in new List<string>(owned.Keys)) if (HouseFood.IsFridge(d.Row(k.Replace("R:", "")))) owned.Remove(k);
        coins = 1250; sim.OpenCat(); sim.SetCat("Food");
        Draw(sim, hs, shop, Path.Combine(outDir, "food-p1-new.png"));
        sim.BuyR("food:apple"); sim.BuyR("food:apple"); owned["R:KIT-035"] = 1.0; sim.Bumped(); sim.BuyR("food:strawberry"); sim.CloseDet();
        Draw(sim, hs, shop, Path.Combine(outDir, "food-p1-bought.png"));
        sim.NextPage(); Draw(sim, hs, shop, Path.Combine(outDir, "food-p2.png"));
        sim.OpenDet("food:donut"); Draw(sim, hs, shop, Path.Combine(outDir, "food-det-locked.png"));
        sim.OpenDet("food:apple"); Draw(sim, hs, shop, Path.Combine(outDir, "food-det-open.png"));
        sim.CloseDet(); sim.SetCat("Electronics"); Draw(sim, hs, shop, Path.Combine(outDir, "electronics.png"));
        return _bad;
    }

    // ---- the spread as HouseShopView places it (852 x 393 frame px) ----
    static int _n;
    static string Pre(string svg) { var p = "p" + (_n++) + "_"; return Regex.Replace(svg, "\\bid=\"([^\"]+)\"", m => "id=\"" + p + m.Groups[1].Value + "\"").Replace("url(#", "url(#" + p).Replace("href=\"#", "href=\"#" + p); }
    // a whole <svg> placed at (x, y) (its ids its own), optionally turned about (cx, cy)
    static string At(string svg, double x, double y, string around = null)
    {
        svg = Pre(svg); int open = svg.IndexOf('>'); var head = svg.Substring(0, open); var rest = svg.Substring(open);
        head = Regex.Replace(head, "\\s(x|y)=\"[^\"]*\"", "");
        var s = head.Insert(4, $" x=\"{UiSvg.F(x)}\" y=\"{UiSvg.F(y)}\"") + rest;
        return around == null ? s : $"<g transform=\"{around}\">{s}</g>";
    }
    static double[] R(JObj shop, string id) { var a = shop.Obj("pieces").Arr(id); return a == null ? null : new[] { (double)a[0], (double)a[1], (double)a[2], (double)a[3] }; }
    static string Piece(string id) => File.ReadAllText(Path.Combine(Program.Res, "shop", id + ".xml"));

    // (a ".svg" name: the markup itself, over a see-through ground: the tutorial's shots put it over the room, tutshots)
    internal static void Draw(HouseCreatures sim, HouseSave hs, JObj shop, string png)
    {
        var v = sim.Rc(); string rm = sim.CRm; var sb = new StringBuilder(); bool svgOut = png.EndsWith(".svg");
        sb.Append("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"852\" height=\"393\" viewBox=\"0 0 852 393\">");
        if (!svgOut) sb.Append("<rect width=\"852\" height=\"393\" fill=\"#c9b28f\"/>");
        sb.Append("<rect width=\"852\" height=\"393\" fill=\"rgba(40,22,10,0.55)\"/>");
        var bk = R(shop, "book"); sb.Append(At(Piece("book"), bk[0], bk[1]));
        string lk = v.open ? "" : "-lock";
        foreach (var kind in new[] { "room-", "head-" }) { var id = R(shop, kind + rm + lk) != null ? kind + rm + lk : kind + rm; var r = R(shop, id); if (r != null) sb.Append(At(Piece(id), r[0], r[1])); }
        // the header's right group: House level, the coins, close
        {
            var lst = HouseShopLook.T("Fredoka_700Bold", 13, "#5b3418"); var li = R(shop, "lv-icon"); var ci = R(shop, "coin-icon"); var cl = R(shop, "close");
            string lvT = "Lv " + hs.Level, coT = sim.Coins().ToString("#,0", System.Globalization.CultureInfo.InvariantCulture);
            double lvW = 2 + 5 + li[2] + 4 + UiSvg.BoxWidth(lvT, lst) + 8 + 2, coW = 2 + 4 + ci[2] + 4 + UiSvg.BoxWidth(coT, lst) + 9 + 2;
            double xc = 852 - 38 - cl[2], xco = xc - 6 - coW, xlv = xco - 6 - lvW, y = 1 + (28 - 25) / 2.0;
            sb.Append(At(Piece("close"), xc, y));
            var s1 = new UiSvg((float)lvW, 25); s1.Box(0, 0, (float)lvW, 25, new BoxStyle { Gradient = HouseShopLook.BRASS, GradientStops = HouseShopLook.BRASS_AT, Radius = 7, BorderWidth = 2, BorderColor = "#6b4426", Shadows = new[] { new Shadow("#6b4426", 0, 2, 0) } }); s1.Text(lvT, (float)(2 + 5 + li[2] + 4), (25 - UiSvg.LineBox(lst)) / 2, lst);
            sb.Append(At(s1.Markup, xlv, y)); sb.Append(At(Piece("lv-icon"), xlv + 2 + 5, y + (25 - li[3]) / 2));
            var s2 = new UiSvg((float)coW, 25); s2.Box(0, 0, (float)coW, 25, new BoxStyle { Background = "#fff6e2", Radius = 7, BorderWidth = 2, BorderColor = "#6b4426", Shadows = new[] { new Shadow("#6b4426", 0, 2, 0) } }); s2.Text(coT, (float)(2 + 4 + ci[2] + 4), (25 - UiSvg.LineBox(lst)) / 2, lst);
            sb.Append(At(s2.Markup, xco, y)); sb.Append(At(Piece("coin-icon"), xco + 2 + 4, y + (25 - ci[3]) / 2));
        }
        // the level range / the Food section's line
        var tst = HouseShopLook.T("Fredoka_600SemiBold", 12, "#8a6a4a");
        { var s = new UiSvg(362, 22); float tw = UiSvg.BoxWidth(v.tierTxt, tst); s.Text(v.tierTxt, 362 - tw, 0, tst); sb.Append(At(s.Markup, 16 + 416, 29 + 14)); }
        // the cards
        for (int i = 0; i < v.cards.Count && i < HouseCreatures.PerSpread; i++)
        {
            double cw = HouseShopLook.CardW, ch = HouseShopLook.CardH, x = HouseShopLook.CardX(i), y = HouseShopLook.CardTop;
            var c = v.cards[i]; var L = HouseShopLook.Layout(c, cw, ch);
            var s = c.Food != null ? HouseShopLook.FoodCard(c, i, cw, ch, L, FoodPic(c.Food), false) : HouseShopLook.Card(c, i, cw, ch, L, RowPic(hs, c.Id, L.PicX, L.PicY, L.Iw, L.Ih, "xMidYMid meet"), false);
            sb.Append(At(s.Markup, x, y));
        }
        // the tabs
        { double x = HouseShopLook.TabsX, y = HouseShopLook.TabsY; foreach (var c in v.cats) { float w = HouseShopLook.TabW(c.label); x = HouseShopLook.TabAt(x, w); sb.Append(At(HouseShopLook.Tab(c.label, c.on, c.any).Markup, x, y)); x += w + HouseShopLook.TabGap; } Console.WriteLine($"  tabs end at x {x - HouseShopLook.TabGap:0.#} (the paging's prev starts at ~{796 - 24 - 8 - 60 - 8 - 24})"); }
        // the paging
        {
            var st = HouseShopLook.T("Fredoka_600SemiBold", 12.5f, "#8a6a4a"); string txt = "Page " + (v.pi + 1) + " of " + v.np; float tw = UiSvg.BoxWidth(txt, st);
            double right = 16 + 414 + 366, y = HouseShopLook.CardTop + HouseShopLook.CardH + 6 + (HouseShopLook.TabH - 24) / 2.0, nx = right - 24, tx = nx - 8 - tw, px = tx - 8 - 24;
            sb.Append($"<g opacity=\"{(v.pi > 0 || v.prevC != null ? 1 : 0.4)}\">" + At(Piece("prev"), px, y) + "</g>");
            sb.Append($"<g opacity=\"{(v.pi < v.np - 1 || v.nextC != null ? 1 : 0.4)}\">" + At(Piece("next"), nx, y) + "</g>");
            var s = new UiSvg(tw, 24); s.Text(txt, 0, (24 - UiSvg.LineBox(st)) / 2, st); sb.Append(At(s.Markup, tx, y));
        }
        // the detail
        var dt = sim.Rd();
        if (dt != null)
        {
            sb.Append("<rect width=\"852\" height=\"393\" fill=\"rgba(40,22,10,0.4)\"/>");
            var r = R(shop, "det"); double x0 = r[0], y0 = r[1], W = r[2], Hh = r[3];
            string around = $"rotate(-0.6 {UiSvg.F(x0 + W / 2)} {UiSvg.F(y0 + Hh / 2)})";
            sb.Append(At(Piece("det"), x0, y0, around));
            var li = R(shop, "lock-icon");
            sb.Append(At(HouseShopLook.DetailBody(dt, W, Hh, "", li[2], (px, py, pw, ph) => RowPic(hs, dt.Id, px, py, pw, ph, "xMidYMid meet")).Markup, x0, y0, around));
            foreach (var (kind, by) in HouseShopLook.DetButtons(dt, Hh))
            {
                double rx = x0 + 14 + 220 + 14, rw = W - 14 - (14 + 220 + 14);
                if (kind == "lock") { var ls = HouseShopLook.T("Fredoka_700Bold", 14, "#5a4a3a"); float tw = UiSvg.BoxWidth(dt.LockTxt, ls); sb.Append(At(Piece("lock-icon"), rx + (rw - (li[2] + 6 + tw)) / 2, y0 + by + (36 - li[3]) / 2, around)); }
            }
            var dc = R(shop, "det-close"); sb.Append(At(Piece("det-close"), dc[0], dc[1], around));
        }
        sb.Append("</svg>");
        if (svgOut) { File.WriteAllText(png, sb.ToString()); Console.WriteLine("written " + png); return; }
        const double k = 2.75; int pw0 = (int)Math.Ceiling(852 * k), ph0 = (int)Math.Ceiling(393 * k);
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var scene = SvgScene.Compile(SvgMarkup.Parse(sb.ToString()), pw0, ph0, Affine.Identity, href => { var p = LoadImage(href); return p.rgba == null ? ((int, int)?)null : (p.w, p.h); });
        Png.Write(png, pw0, ph0, ReferenceRaster.Resolve(ReferenceRaster.Render(scene, pw0, ph0, 2), 2, pw0, ph0));
        Console.WriteLine($"drawn {png} ({sw.ElapsedMilliseconds} ms)");
    }

    // a food's picture (Resources/Feed/foods), as HouseShopView reads it
    static string FoodPic(string food) { var f = Path.Combine(Program.Repo, "unity/Assets/Resources/Feed/foods", food + ".xml"); return HouseShopLook.FoodPic(File.Exists(f) ? File.ReadAllText(f) : null); }
    // a card's picture as HouseShopView.PicInBoxHere makes it (a row: its exported drawing, when there is one)
    static string RowPic(HouseSave hs, string id, double x, double y, double w, double h, string par)
    {
        if (HouseCreatures.IsFood(id)) return HouseShopLook.FoodPicIn(FoodPic(HouseCreatures.FoodOf(id)), x, y, w, h, 110);
        // (one the export lacks: drawn by the house's own code, as HouseShopView does, when the rig is up: tutshots)
        JObj vr = hs.D.Variants.Obj(id + "|||-30");
        if (vr == null && HouseDraw.Eval != null) try { vr = HouseDraw.Variant(id, null, "", null, hs.Cur); } catch (Exception) { }
        var name = vr?.Str("whole"); if (string.IsNullOrEmpty(name)) return "";
        var f = Path.Combine(Program.Res, "pics", name + ".xml");
        string raw = File.Exists(f) ? File.ReadAllText(f) : HouseDraw.Pics.TryGetValue(name, out var drawn) ? drawn : null;
        // (a picture the export keeps as a PNG: pics/<name>.png, as HouseRoomView.LoadPic finds it)
        var pf = Path.Combine(Program.Res, "pics", name + ".png");
        if (raw == null && File.Exists(pf))
            return $"<image x=\"{UiSvg.F(x)}\" y=\"{UiSvg.F(y)}\" width=\"{UiSvg.F(w)}\" height=\"{UiSvg.F(h)}\" preserveAspectRatio=\"{par}\" href=\"data:image/png;base64,{Convert.ToBase64String(File.ReadAllBytes(pf))}\"/>";
        if (raw == null) return "";
        var svg = Pre(new RoomCompose().InlineImages(raw, 0));
        var m0 = Regex.Match(svg, "<svg\\b[^>]*>"); if (!m0.Success) return "";
        var vb = Regex.Match(m0.Value, "viewBox=\"([^\"]+)\"").Groups[1].Value;
        return $"<svg x=\"{UiSvg.F(x)}\" y=\"{UiSvg.F(y)}\" width=\"{UiSvg.F(w)}\" height=\"{UiSvg.F(h)}\" viewBox=\"{vb}\" preserveAspectRatio=\"{par}\">" + svg.Substring(m0.Index + m0.Length);
    }

    // pictures: the exported letters (data: PNGs), the house's PNGs by name
    static readonly Dictionary<string, (int w, int h, float[] rgba)> _img = new Dictionary<string, (int, int, float[])>();
    static (int w, int h, float[] rgba) LoadImage(string href)
    {
        if (href == null) return (0, 0, null);
        if (_img.TryGetValue(href, out var c)) return c;
        string file = null;
        if (href.StartsWith("data:image/png;base64,"))
        {
            file = Path.Combine(Path.GetTempPath(), "foodcat-" + (uint)href.GetHashCode() + ".png");
            File.WriteAllBytes(file, Convert.FromBase64String(href.Substring("data:image/png;base64,".Length)));
        }
        else { var f = Path.Combine(Program.Res, "pics", href + ".png"); if (File.Exists(f)) file = f; }
        if (file == null) return _img[href] = (0, 0, null);
        var (w, h, rgba) = Png.Read(file); var px = new float[w * h * 4]; for (int i = 0; i < px.Length; i++) px[i] = rgba[i] / 255f;
        return _img[href] = (w, h, px);
    }
}
