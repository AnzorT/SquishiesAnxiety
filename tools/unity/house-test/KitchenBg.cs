// `kitchenbg <spec.json> <out.png>`: a room furnished from a list of catalog pieces, placed with the house's own rules
// (floor pieces against the back wall: HouseSave.BackY; wall pieces at their catalog elev; ceiling ones at CeilE; a
// piece with "on": on that host's top), drawn as RoomPics draws a fixture's room. For a mini game's background made of
// the catalog's own pieces (the kitchen's feeding game, 2026-11-30).
//   spec: { fixture, room, w, h, view?: [x, y, w], rtex: { wall, floor, ceil }, lx?, season?, night?, items: [ { t: "KIT-055", x, r?, e?, dy?, on? (index) } ] }
// The Dance Room's glass dome shows the house's sky (RoomModel GlsPic: the weather, "season", and night when the
// bedroom's lights are out, "night": true); a ceiling in rtex covers the dome, as it does in the house.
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
    static int KitchenBg(string specPath, string outPng)
    {
        var spec = (JObj)HouseJson.Parse(File.ReadAllText(specPath));
        var opts = new System.Text.Json.JsonSerializerOptions { IncludeFields = true };
        UiFont.ReadJson = n => File.ReadAllText(Path.Combine(Repo, "unity/Assets/Resources/Fonts", n + ".json"));
        UiFont.ParseJson = j => System.Text.Json.JsonSerializer.Deserialize<UiFontData>(j, opts);
        SvgText.Install();
        using (var gz = new System.IO.Compression.GZipStream(File.OpenRead(Path.Combine(Repo, "unity/Assets/Resources/Rig/files.bytes")), System.IO.Compression.CompressionMode.Decompress))
        {
            var bundle = System.Text.Json.Nodes.JsonNode.Parse(gz).AsObject();
            if (!RigHost.Boot(p => bundle.TryGetPropertyValue(p, out var v) && v != null ? v.GetValue<string>() : null)) return 2;
        }
        for (int i = 0; i < 20; i++) RigHost.Frame(40);
        HouseDraw.Eval = RigHost.HouseEval;
        ReferenceRaster.LoadImage = href => LoadPng(href);
        // the dance room's light-up floors at their first moment, as HouseRoomView shows them (their tiles' pictures are
        // the moments': without them the floor is only its colour)
        HouseFlat.LoadDisco(File.ReadAllText(Path.Combine(Res, "disco.json")));
        var d = Data(); var tpl = Template();
        var fx = (JObj)HouseJson.Parse(File.ReadAllText(Path.Combine(Repo, "tools/unity/house/fixtures", spec.Str("fixture") + ".json")));
        string rk = spec.Str("room");
        var hs = new HouseSave(d);
        hs.Load(fx["house"] as string, (int)fx.Obj("profile").Num("level"), new List<int>(), rk);
        if (hs.Cur != rk) hs.EnterRoom(rk);
        hs.H.Obj("night")?.Remove(rk);
        var G = hs.Geo;
        Console.WriteLine($"VW {G.VW} edge(101) {G.Edge(101):0.#} SAt(101) {G.SAt(101):0.###} FS*CA {G.FS * G.CA:0.###}");
        var rtex = spec.Obj("rtex");
        if (rtex != null) { var R = hs.H.Ensure("rtex"); R[rk] = rtex; var own = hs.H.Ensure("rOwn"); foreach (var k in rtex.Keys) own[(string)rtex[k]] = 1.0; }
        // "lx": the ceiling light's x (room px), as the player drags it in Renovate (state.lx)
        if (spec["lx"] is double lxv) hs.H.Ensure("lx")[rk] = lxv;
        if (spec["night"] != null) hs.H.Ensure("night")["bedroom"] = spec.Truthy("night");
        var list = new List<object>(); var owned = hs.H.Ensure("owned");
        int n = 0;
        foreach (var o in spec.Arr("items"))
        {
            var s = (JObj)o; string t = "R:" + s.Str("t"); var D = d.CatOf(t);
            if (D == null) { Console.WriteLine("  no piece " + t); list.Add(null); continue; }
            var it = new JObj { ["id"] = "k" + (n++), ["t"] = t, ["x"] = s.Num("x"), ["y"] = hs.BackY(D) + s.Num("dy"), ["r"] = s["r"] is double r ? r : D.Truthy("mount") ? 0.0 : 330.0, ["c"] = 0.0 };
            if (D.Truthy("mount")) { if (D.Str("rL") == "ceil") it["e"] = s["e"] is double e0 ? e0 : hs.CeilE(it, D); else it["e"] = s["e"] is double e1 ? e1 : D["elev"] ?? 0.0; }
            if (s["on"] is double on && list[(int)on] is JObj host) { it["on"] = host.Str("id"); it["y"] = host["y"]; }
            if (s["sz"] is double sz) it["sz"] = sz;
            owned[t] = owned.Num(t) + 1;
            Console.WriteLine($"  {t} x {it.Num("x"):0} y {it.Num("y"):0.#} w {D.Num("w")} px≈{D.Num("w") * G.FS * G.CA * G.SAt(it.Num("y")):0} {(D.Truthy("mount") ? "mount " + D.Str("rL") : D.Truthy("small") ? "small" : "floor")}");
            list.Add(it);
        }
        hs.H.Obj("rooms")[rk] = list.Where(x => x != null).ToList<object>();
        // "view": [x, y, w] in the 852 x 393 box: only that part, scaled to the picture's width
        int PW = (int)spec.Num("w"), PH = (int)spec.Num("h"); var view = spec.Arr("view");
        double vx = view != null ? (double)view[0] : 0, vy = view != null ? (double)view[1] : 0, k0 = PW / (view != null ? (double)view[2] : 852.0);
        var rm = new RoomModel(hs); if (!string.IsNullOrEmpty(spec.Str("season"))) rm.Season = spec.Str("season");
        var vals = rm.Build(rk);
        if (Environment.GetEnvironmentVariable("KBG_DUMP") == "1") File.WriteAllText(outPng + ".vals.json", HouseJson.Stringify(vals));
        if (rm.Missing.Count > 0) Console.WriteLine("  missing: " + string.Join("; ", rm.Missing.Distinct().Take(10)));
        var comp = Composer(d); var files = comp.PicSvg; comp.PicSvg = nm => HouseDraw.Pics.TryGetValue(nm, out var rt) ? rt : files(nm);
        var root = SvgMarkup.Parse(comp.Compose(tpl.Render(vals), vals.Obj("rt")?.Str("fenceHtml")));
        if (comp.Notes.Count > 0) Console.WriteLine("  notes: " + string.Join("; ", comp.Notes.Distinct().Take(6)));
        PatternExpand.Expand(root);
        var scene = SvgScene.Compile(root, 852 * k0, 393 * k0, Affine.Translate(-vx * k0, -vy * k0), href => { var p = LoadPng(href); return p.px == null ? ((int, int)?)null : (p.w, p.h); });
        Png.Write(outPng, PW, PH, ReferenceRaster.Resolve(ReferenceRaster.Render(scene, PW, PH, 2), 2, PW, PH));
        Console.WriteLine("drawn " + outPng);
        return 0;
    }
}
