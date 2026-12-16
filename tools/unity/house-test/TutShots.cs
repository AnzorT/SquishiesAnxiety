// `tutshots <outDir>` (2026-12-16): the house as the first-run tutorial's step 4 sees it (App/Tutorial.cs), for its film
// (tools/unity/screens-test scr-tut-step4): a new level-2 house's living room as Unity draws it (RoomModel, the template,
// RoomCompose) bare, then with the wall LIV-001, the floor LIV-005 and the ceiling LIV-009 up one by one; the map of a
// level-2 house; and the Catalog's spreads and details on the way (FoodCat.Draw's markup, over a see-through ground:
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

        void Room(string name)
        {
            if (!Want(name)) return;
            var vals = new RoomModel(hs).Build("living");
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
