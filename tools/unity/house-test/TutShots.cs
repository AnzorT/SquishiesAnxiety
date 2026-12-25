// `tutshots <outDir>` (2026-12-16): the house as the first-run tutorial's step 4 sees it (App/Tutorial.cs), for its film
// (tools/unity/screens-test scr-tut-step4): a new level-2 house's living room as Unity draws it (RoomModel, the template,
// RoomCompose) bare, then with the wall LIV-001, the floor LIV-005 and the ceiling LIV-009 up one by one; the map of a
// level-2 house; step 5's kitchen (level 3: bare, the fridge KIT-015 bought and up, the Catalog's Electronics and Food);
// and the Catalog's spreads and details on the way (FoodCat.Draw's markup, over a see-through ground:
// .svg, put over the room by the film's own composer). Rooms and map at TUT_W px wide (default 2341: the A15's frame).
//   dotnet run -c Release --project tools/unity/house-test -- tutshots <outDir>
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SquishSquad.Creatures.Js;
using SquishSquad.House;
using SquishSquad.Ui;
using SquishSquad.Vector;

static partial class Program
{
    static int TutShots(string outDir)
    {
        Directory.CreateDirectory(outDir);
        var opts = new System.Text.Json.JsonSerializerOptions { IncludeFields = true };
        UiFont.ReadJson = n => File.ReadAllText(Path.Combine(Repo, "unity/Assets/Resources/Fonts", n + ".json"));
        UiFont.ParseJson = j => System.Text.Json.JsonSerializer.Deserialize<UiFontData>(j, opts);
        SvgText.Install();
        string work = Path.Combine(Repo, "webgame/test/out/unity-webgame");
        System.Text.Json.Nodes.JsonObject bundle = null;
        if (!Directory.Exists(work))
        {
            using var gz = new System.IO.Compression.GZipStream(File.OpenRead(Path.Combine(Repo, "unity/Assets/Resources/Rig/files.bytes")), System.IO.Compression.CompressionMode.Decompress);
            bundle = System.Text.Json.Nodes.JsonNode.Parse(gz).AsObject();
        }
        if (!RigHost.Boot(p => { if (bundle != null) return bundle.TryGetPropertyValue(p, out var v) && v != null ? v.GetValue<string>() : null; var f = Path.Combine(work, p); return File.Exists(f) ? File.ReadAllText(f) : null; })) return 2;
        for (int i = 0; i < 20; i++) RigHost.Frame(40);
        HouseDraw.Eval = RigHost.HouseEval;
        ReferenceRaster.LoadImage = href => LoadPng(href);
        int PW = (int)Env("TUT_W", 2341), PH = (int)Math.Round(PW * 393.0 / 852); double k0 = PW / 852.0;
        byte[] Raster(string svg)
        {
            var root = SvgMarkup.Parse(svg); PatternExpand.Expand(root);
            var scene = SvgScene.Compile(root, 852 * k0, 393 * k0, Affine.Identity, href => { var p = LoadPng(href); return p.px == null ? ((int, int)?)null : (p.w, p.h); });
            return ReferenceRaster.Resolve(ReferenceRaster.Render(scene, PW, PH, 1), 1, PW, PH);
        }

        // a new house at level 2, in the living room (fresh-lv1's save)
        var d = Data(); var tpl = Template();
        var fx = (JObj)HouseJson.Parse(File.ReadAllText(Path.Combine(Repo, "tools/unity/house/fixtures/fresh-lv1.json")));
        var hs = new HouseSave(d);
        hs.Load(fx["house"] as string, 2, new List<int>(), "living");
        if (hs.Cur != "living") hs.EnterRoom("living");
        hs.H.Obj("night")?.Remove("living");
        var sim = new HouseCreatures(hs, new HouseWalk(File.ReadAllText(Path.Combine(Res, "walk.json"))));
        double coins = 300; sim.Coins = () => coins; sim.Spend = n => { if (coins < n) return false; coins -= n; return true; };
        sim.Toast = _ => { };
        var only = Environment.GetEnvironmentVariable("TUT_ONLY");
        bool Want(string n) => string.IsNullOrEmpty(only) || only.Split(',').Contains(n);

        void Room(string name, string rk = "living")
        {
            if (!Want(name)) return;
            var vals = new RoomModel(hs).Build(rk);
            var comp = Composer(d); var files = comp.PicSvg; comp.PicSvg = n => HouseDraw.Pics.TryGetValue(n, out var rt) ? rt : files(n);
            var sw = System.Diagnostics.Stopwatch.StartNew();
            Png.Write(Path.Combine(outDir, name + ".png"), PW, PH, Raster(comp.Compose(tpl.Render(vals), vals.Obj("rt")?.Str("fenceHtml"))));
            Console.WriteLine($"{name} drawn ({sw.ElapsedMilliseconds} ms)");
        }

        // the map of a level-2 house: the living room open, Mittens in it
        if (Want("map"))
        {
            var mtpl = File.ReadAllText(Path.Combine(Res, "map-template.html"));
            var st = "{\"lvl\":2,\"cur\":\"living\",\"open\":[\"living\"],\"b0\":{},\"cs\":[{\"key\":\"mittens\",\"name\":\"Mittens\",\"room\":\"living\",\"N\":{\"h\":80,\"c\":60,\"e\":70,\"f\":50},\"id\":1}],\"season\":\"sunny\",\"mapIn\":true}";
            var vals = HouseJson.Parse(HouseDraw.Eval("__house.map(" + HouseJson.Stringify(st) + ")")) as JObj;
            if (vals != null) { Png.Write(Path.Combine(outDir, "map.png"), PW, PH, Raster(HouseCreatures.MapSvg(mtpl, vals))); Console.WriteLine("map drawn"); }
            else Console.WriteLine("map: no values");
        }

        Room("room-0");
        var shop = (JObj)HouseJson.Parse(File.ReadAllText(Path.Combine(Res, "shop.json")));
        int n = 1; var boxes = new List<string>();
        foreach (var (id, cat) in new[] { ("LIV-001", "Walls"), ("LIV-005", "Floor"), ("LIV-009", "Ceiling") })
        {
            sim.OpenCat();
            if (Want("cat-" + n + "-open")) FoodCat.Draw(sim, hs, shop, Path.Combine(outDir, $"cat-{n}-open.svg"));   // (as it opens: Walls)
            sim.SetCat(cat);
            if (Want("cat-" + n + "-page")) FoodCat.Draw(sim, hs, shop, Path.Combine(outDir, $"cat-{n}-page.svg"));
            boxes.Add($"\"cat-{n}-open\":" + Boxes(sim));
            sim.SetCat(cat); boxes.Add($"\"cat-{n}-page\":" + Boxes(sim));
            sim.CardAct(id);
            boxes.Add($"\"cat-{n}-det\":" + Boxes(sim));
            if (Want("cat-" + n + "-det")) FoodCat.Draw(sim, hs, shop, Path.Combine(outDir, $"cat-{n}-det.svg"));
            sim.BuyR(id);
            boxes.Add($"\"cat-{n}-own\":" + Boxes(sim));
            if (Want("cat-" + n + "-own")) FoodCat.Draw(sim, hs, shop, Path.Combine(outDir, $"cat-{n}-own.svg"));
            sim.PlaceR(id);
            Console.WriteLine($"{id}: up {sim.RnIsOn(d.Row(id))}, {coins} coins left, the Catalog {(sim.Shop ? "open" : "closed")}");
            Room("room-" + n);
            n++;
        }

        // (step 5, 2026-12-16) level 3: the kitchen opens with no fridge; the Catalog's Electronics with the fridge KIT-015,
        // its detail, bought (125: 155 -> 30) and placed; then the Food tab (the tutorial's picture of where food is sold)
        hs.Level = 3; hs.UnlockRooms(); hs.EnterRoom("kitchen"); hs.H.Obj("night")?.Remove("kitchen");
        Console.WriteLine($"level 3: kitchen open {hs.IsOpen("kitchen")}, a fridge {HouseFood.FeedOpen(hs)}, needs locked {HouseNeeds.Locked}");
        Room("kit-0", "kitchen");
        sim.OpenCat();
        if (Want("kcat-open")) FoodCat.Draw(sim, hs, shop, Path.Combine(outDir, "kcat-open.svg"));
        boxes.Add("\"kcat-open\":" + Boxes(sim));
        sim.SetCat("Electronics"); boxes.Add("\"kcat-page\":" + Boxes(sim));
        if (Want("kcat-page")) FoodCat.Draw(sim, hs, shop, Path.Combine(outDir, "kcat-page.svg"));
        sim.CardAct("KIT-015"); boxes.Add("\"kcat-det\":" + Boxes(sim));
        if (Want("kcat-det")) FoodCat.Draw(sim, hs, shop, Path.Combine(outDir, "kcat-det.svg"));
        GameUnlock opened = null; sim.GameUnlocked = u => opened = u;
        sim.BuyR("KIT-015"); boxes.Add("\"kcat-own\":" + Boxes(sim));
        HouseNeeds.Gate(hs);
        Console.WriteLine($"KIT-015 bought: {coins} coins left, opened {(opened == null ? "nothing" : string.Join(",", opened.Games) + " in " + opened.Room)}, needs locked {HouseNeeds.Locked}");
        if (Want("kcat-own")) FoodCat.Draw(sim, hs, shop, Path.Combine(outDir, "kcat-own.svg"));
        sim.SetCat("Food"); boxes.Add("\"kcat-food\":" + Boxes(sim));
        if (Want("kcat-food")) FoodCat.Draw(sim, hs, shop, Path.Combine(outDir, "kcat-food.svg"));
        sim.SetCat("Electronics"); sim.CardAct("KIT-015");
        sim.PlaceR("KIT-015");
        Console.WriteLine($"KIT-015: up {sim.RnIsOn(d.Row("KIT-015"))}, the Catalog {(sim.Shop ? "open" : "closed")}");
        Room("kit-1", "kitchen");
        // the kitchen's FEED SQUAD button (as HouseScreen.DrawFeedBtn draws it: hud.json yard, 142.672 x 34 frame px at the
        // top right) and the needs card with Food alone (HouseNeedsCard: Bath and Sleep locked till their games open)
        {
            float w = 142.672f, h = 34;
            var st = new TextStyle { Font = "Fredoka_700Bold", Size = 16, Color = "#6b3b12", LineHeight = 19, LetterSpacing = 0.8f };
            var u = new UiSvg(w, h).Box(0, 0, w, h, new BoxStyle
            {
                Gradient = new[] { "#fff1b0", "#ffd650", "#f6a524", "#ffc84a" }, GradientStops = new[] { 0f, 0.4f, 0.76f, 1f }, Radius = 999,
                BorderWidth = 2.5f, BorderColor = "#8a4a06", Shadows = new[] { new Shadow("rgba(138,74,6,0.45)", 0, 3, 5) },
            });
            u.Text("FEED SQUAD", 0, (h - 19) / 2, st, w, 0.5f);
            File.WriteAllText(Path.Combine(outDir, "feedbtn.svg"), u.Markup);
            HouseNeeds.SetLocked("ce");
            File.WriteAllText(Path.Combine(outDir, "needs.svg"), HouseNeedsCard.Svg("Mittens", 40, 100, 100));
            File.WriteAllText(Path.Combine(outDir, "needs-fed.svg"), HouseNeedsCard.Svg("Mittens", 57, 100, 100));   // (after a carrot, -5, and a fish, +22)
            HouseNeeds.SetLocked("");   // (the skip's tub and bed: Bath and Sleep open too)
            File.WriteAllText(Path.Combine(outDir, "needs-all.svg"), HouseNeedsCard.Svg("Mittens", 57, 100, 100));
            HouseNeeds.SetLocked("ce");
            Console.WriteLine($"feedbtn.svg, needs.svg ({HouseNeedsCard.W} x {HouseNeedsCard.HeightFor(1)})");
        }
        // the map at level 3: the kitchen open too
        if (Want("map3"))
        {
            var mtpl = File.ReadAllText(Path.Combine(Res, "map-template.html"));
            var st = "{\"lvl\":3,\"cur\":\"living\",\"open\":[\"living\",\"kitchen\"],\"b0\":{},\"cs\":[{\"key\":\"mittens\",\"name\":\"Mittens\",\"room\":\"living\",\"N\":{\"h\":80,\"c\":60,\"e\":70,\"f\":50},\"id\":1}],\"season\":\"sunny\",\"mapIn\":true}";
            var vals = HouseJson.Parse(HouseDraw.Eval("__house.map(" + HouseJson.Stringify(st) + ")")) as JObj;
            if (vals != null) { Png.Write(Path.Combine(outDir, "map3.png"), PW, PH, Raster(HouseCreatures.MapSvg(mtpl, vals))); Console.WriteLine("map3 drawn"); }
        }
        // (step 6, 2026-12-16) level 4 (its 400 coins: 30 -> 430): the bathroom opens with no tub; the Catalog's Furniture
        // with the tub BTH-015, its detail, bought (125: 430 -> 305: Bubble Scrub opens) and placed; BATHROOM GAMES; the
        // needs card with Food and Bath (Sleep still locked), Bath low (the tutorial's 30) and after the bath
        coins += 400;
        hs.Level = 4; hs.UnlockRooms(); hs.EnterRoom("bathroom"); hs.H.Obj("night")?.Remove("bathroom");
        Console.WriteLine($"level 4: bathroom open {hs.IsOpen("bathroom")}, a tub {HouseBath.Open(hs)}, needs locked {HouseNeeds.Locked}");
        Room("bath-0", "bathroom");
        sim.OpenCat();
        Console.WriteLine($"bathroom Catalog opens on {sim.CurCat()}; BTH-015's tab {HouseSave.CatOfRow(d.Row("BTH-015"))}");
        if (Want("bcat-open")) FoodCat.Draw(sim, hs, shop, Path.Combine(outDir, "bcat-open.svg"));
        boxes.Add("\"bcat-open\":" + Boxes(sim));
        sim.SetCat("Furniture"); boxes.Add("\"bcat-page\":" + Boxes(sim));
        if (Want("bcat-page")) FoodCat.Draw(sim, hs, shop, Path.Combine(outDir, "bcat-page.svg"));
        sim.CardAct("BTH-015"); boxes.Add("\"bcat-det\":" + Boxes(sim));
        if (Want("bcat-det")) FoodCat.Draw(sim, hs, shop, Path.Combine(outDir, "bcat-det.svg"));
        opened = null;
        sim.BuyR("BTH-015"); boxes.Add("\"bcat-own\":" + Boxes(sim));
        HouseNeeds.Gate(hs);
        Console.WriteLine($"BTH-015 bought: {coins} coins left, opened {(opened == null ? "nothing" : string.Join(",", opened.Games) + " in " + opened.Room)}, needs locked {HouseNeeds.Locked}");
        if (Want("bcat-own")) FoodCat.Draw(sim, hs, shop, Path.Combine(outDir, "bcat-own.svg"));
        sim.PlaceR("BTH-015");
        Console.WriteLine($"BTH-015: up {sim.RnIsOn(d.Row("BTH-015"))} / in the room {(hs.H.Obj("rooms")?["bathroom"] is List<object> bl && bl.Exists(o => o is JObj j && j.Str("t") == "R:BTH-015"))}, the Catalog {(sim.Shop ? "open" : "closed")}");
        Room("bath-1", "bathroom");
        {
            float h = 34;
            var st = new TextStyle { Font = "Fredoka_700Bold", Size = 15, Color = "#6b3b12", LineHeight = 19, LetterSpacing = 0.6f };
            float w = Math.Max(142.672f, UiSvg.BoxWidth("BATHROOM GAMES", st) + 28);
            var u = new UiSvg(w, h).Box(0, 0, w, h, new BoxStyle
            {
                Gradient = new[] { "#fff1b0", "#ffd650", "#f6a524", "#ffc84a" }, GradientStops = new[] { 0f, 0.4f, 0.76f, 1f }, Radius = 999,
                BorderWidth = 2.5f, BorderColor = "#8a4a06", Shadows = new[] { new Shadow("rgba(138,74,6,0.45)", 0, 3, 5) },
            });
            u.Text("BATHROOM GAMES", 0, (h - 19) / 2, st, w, 0.5f);
            File.WriteAllText(Path.Combine(outDir, "bathbtn.svg"), u.Markup);
            HouseNeeds.SetLocked("e");
            File.WriteAllText(Path.Combine(outDir, "needs-bath.svg"), HouseNeedsCard.Svg("Mittens", 57, 30, 100));
            File.WriteAllText(Path.Combine(outDir, "needs-bath-full.svg"), HouseNeedsCard.Svg("Mittens", 57, 100, 100));
            Console.WriteLine($"bathbtn.svg ({w:0.##} x {h}), needs-bath.svg ({HouseNeedsCard.W} x {HouseNeedsCard.HeightFor(2)})");
        }
        // the map at level 4: the bathroom open too
        if (Want("map4"))
        {
            var mtpl = File.ReadAllText(Path.Combine(Res, "map-template.html"));
            var st = "{\"lvl\":4,\"cur\":\"kitchen\",\"open\":[\"living\",\"kitchen\",\"bathroom\"],\"b0\":{},\"cs\":[{\"key\":\"mittens\",\"name\":\"Mittens\",\"room\":\"kitchen\",\"N\":{\"h\":57,\"c\":100,\"e\":100,\"f\":50},\"id\":1}],\"season\":\"sunny\",\"mapIn\":true}";
            var vals = HouseJson.Parse(HouseDraw.Eval("__house.map(" + HouseJson.Stringify(st) + ")")) as JObj;
            if (vals != null) { Png.Write(Path.Combine(outDir, "map4.png"), PW, PH, Raster(HouseCreatures.MapSvg(mtpl, vals))); Console.WriteLine("map4 drawn"); }
        }
        // (step 7, 2026-12-16) level 5 (its 30 gems: no coins): the bedroom opens with no bed; the Catalog with the bed
        // BED-015, its detail, bought (125: 305 -> 180: Shh! Sleepover opens) and placed; BEDROOM GAMES; the needs card with
        // all three, Sleep low (the tutorial's 25) and after the night
        hs.Level = 5; hs.UnlockRooms(); hs.EnterRoom("bedroom"); hs.H.Obj("night")?.Remove("bedroom");
        Console.WriteLine($"level 5: bedroom open {hs.IsOpen("bedroom")}, a bed {HouseBedroom.SleepoverOpen(hs)}, needs locked {HouseNeeds.Locked}");
        Room("bed-0", "bedroom");
        sim.OpenCat();
        string bedTab = HouseSave.CatOfRow(d.Row("BED-015"));
        Console.WriteLine($"bedroom Catalog opens on {sim.CurCat()}; BED-015's tab {bedTab}, cost {d.Row("BED-015")?.Num("cost")}, lv {d.Row("BED-015")?.Num("lv")}");
        if (Want("dcat-open")) FoodCat.Draw(sim, hs, shop, Path.Combine(outDir, "dcat-open.svg"));
        boxes.Add("\"dcat-open\":" + Boxes(sim));
        sim.SetCat(bedTab); boxes.Add("\"dcat-page\":" + Boxes(sim));
        if (Want("dcat-page")) FoodCat.Draw(sim, hs, shop, Path.Combine(outDir, "dcat-page.svg"));
        sim.CardAct("BED-015"); boxes.Add("\"dcat-det\":" + Boxes(sim));
        if (Want("dcat-det")) FoodCat.Draw(sim, hs, shop, Path.Combine(outDir, "dcat-det.svg"));
        opened = null;
        sim.BuyR("BED-015"); boxes.Add("\"dcat-own\":" + Boxes(sim));
        HouseNeeds.Gate(hs);
        Console.WriteLine($"BED-015 bought: {coins} coins left, opened {(opened == null ? "nothing" : string.Join(",", opened.Games) + " in " + opened.Room)}, needs locked {HouseNeeds.Locked}, players {HouseBedroom.MaxPlayers(hs)}");
        if (Want("dcat-own")) FoodCat.Draw(sim, hs, shop, Path.Combine(outDir, "dcat-own.svg"));
        sim.PlaceR("BED-015");
        Console.WriteLine($"BED-015: up {sim.RnIsOn(d.Row("BED-015"))} / in the room {(hs.H.Obj("rooms")?["bedroom"] is List<object> dl && dl.Exists(o => o is JObj j && j.Str("t") == "R:BED-015"))}, the Catalog {(sim.Shop ? "open" : "closed")}");
        Room("bed-1", "bedroom");
        {
            float h = 34;
            var st = new TextStyle { Font = "Fredoka_700Bold", Size = 15, Color = "#6b3b12", LineHeight = 19, LetterSpacing = 0.6f };
            float w = Math.Max(142.672f, UiSvg.BoxWidth("BEDROOM GAMES", st) + 28);
            var u = new UiSvg(w, h).Box(0, 0, w, h, new BoxStyle
            {
                Gradient = new[] { "#fff1b0", "#ffd650", "#f6a524", "#ffc84a" }, GradientStops = new[] { 0f, 0.4f, 0.76f, 1f }, Radius = 999,
                BorderWidth = 2.5f, BorderColor = "#8a4a06", Shadows = new[] { new Shadow("rgba(138,74,6,0.45)", 0, 3, 5) },
            });
            u.Text("BEDROOM GAMES", 0, (h - 19) / 2, st, w, 0.5f);
            File.WriteAllText(Path.Combine(outDir, "sleepbtn.svg"), u.Markup);
            HouseNeeds.SetLocked("");
            File.WriteAllText(Path.Combine(outDir, "needs-sleep.svg"), HouseNeedsCard.Svg("Mittens", 57, 100, 25));
            File.WriteAllText(Path.Combine(outDir, "needs-sleep-full.svg"), HouseNeedsCard.Svg("Mittens", 57, 100, 100));
            Console.WriteLine($"sleepbtn.svg ({w:0.##} x {h}), needs-sleep.svg ({HouseNeedsCard.W} x {HouseNeedsCard.HeightFor(3)})");
        }
        if (Want("map5"))
        {
            var mtpl = File.ReadAllText(Path.Combine(Res, "map-template.html"));
            var st = "{\"lvl\":5,\"cur\":\"bathroom\",\"open\":[\"living\",\"kitchen\",\"bathroom\",\"bedroom\"],\"b0\":{},\"cs\":[{\"key\":\"mittens\",\"name\":\"Mittens\",\"room\":\"bathroom\",\"N\":{\"h\":57,\"c\":100,\"e\":100,\"f\":50},\"id\":1}],\"season\":\"sunny\",\"mapIn\":true}";
            var vals = HouseJson.Parse(HouseDraw.Eval("__house.map(" + HouseJson.Stringify(st) + ")")) as JObj;
            if (vals != null) { Png.Write(Path.Combine(outDir, "map5.png"), PW, PH, Raster(HouseCreatures.MapSvg(mtpl, vals))); Console.WriteLine("map5 drawn"); }
        }
        File.WriteAllText(Path.Combine(outDir, "boxes.json"), "{" + string.Join(",\n", boxes) + "}");
        Console.WriteLine("boxes.json written");
        return 0;
    }

    // where the Catalog's taps are, frame px, as HouseShopView adds its hits: the tabs, the cards' buttons, the detail's
    static string Boxes(HouseCreatures sim)
    {
        var v = sim.Rc(); var o = new List<string>();
        string B(string k, double x, double y, double w, double h) => $"\"{k}\":[{x:0.##},{y:0.##},{w:0.##},{h:0.##}]".Replace(",", ",");
        double tx = HouseShopLook.TabsX, ty = HouseShopLook.TabsY;
        foreach (var c in v.cats) { float w = HouseShopLook.TabW(c.label); tx = HouseShopLook.TabAt(tx, w); o.Add(B("cat:" + c.id, tx, ty, w, HouseShopLook.TabH)); tx += w + HouseShopLook.TabGap; }
        for (int i = 0; i < v.cards.Count && i < HouseCreatures.PerSpread; i++)
        {
            var c = v.cards[i]; var L = HouseShopLook.Layout(c, HouseShopLook.CardW, HouseShopLook.CardH); double x = HouseShopLook.CardX(i);
            o.Add(B(c.ActKey, x + L.Bx, HouseShopLook.CardTop + L.RowTop, L.Bw, L.BtnH));
        }
        var dt = sim.Rd();
        if (dt != null)
        {
            var shop = (JObj)HouseJson.Parse(File.ReadAllText(Path.Combine(Res, "shop.json"))); var r = shop.Obj("pieces").Arr("det");
            double x0 = (double)r[0], y0 = (double)r[1], W = (double)r[2], Hh = (double)r[3];
            foreach (var (kind, by) in HouseShopLook.DetButtons(dt, Hh))
                if (kind != "lock") o.Add(B((kind == "buy" ? "buy:" : "place:") + dt.Id, x0 + 14 + 220 + 14, y0 + by, W - 14 - (14 + 220 + 14), 36));
        }
        return "{" + string.Join(",", o) + "}";
    }
}
