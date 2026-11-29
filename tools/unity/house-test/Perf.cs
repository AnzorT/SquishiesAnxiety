// `baselayer <fixture> [room ...]`: a room's base layer (the room box without its pieces) as HouseRoomView draws it
// (RoomLayers.Split over the 0.85 view, the rig's piece drawings), written to out/<fixture>-<room>-base.svg, with what
// makes it costly on the phone's GPU: shapes, filters, layer-forcing groups, pattern fills and how each pattern is used.
// (2026-11-28: the A15's Dance Room base was 18,659 fills, 224 layers, 183 filters: 7.7 s of GPU, and the app was killed.)
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using SquishSquad.Creatures.Js;
using SquishSquad.House;
using SquishSquad.Ui;
using SquishSquad.Vector;

static partial class Program
{
    static int BaseLayer(string fixture, string[] rooms)
    {
        string work = Path.Combine(Repo, "webgame/test/out/unity-webgame");
        var opts = new System.Text.Json.JsonSerializerOptions { IncludeFields = true };
        UiFont.ReadJson = n => File.ReadAllText(Path.Combine(Repo, "unity/Assets/Resources/Fonts", n + ".json"));
        UiFont.ParseJson = j => System.Text.Json.JsonSerializer.Deserialize<UiFontData>(j, opts);
        if (!RigHost.Boot(p => { var f = Path.Combine(work, p); return File.Exists(f) ? File.ReadAllText(f) : null; })) return 2;
        for (int i = 0; i < 20; i++) RigHost.Frame(40);
        HouseDraw.Eval = RigHost.HouseEval;
        var d = Data(); var tpl = Template();
        var fx = (JObj)HouseJson.Parse(File.ReadAllText(Path.Combine(Repo, "tools/unity/house/fixtures", fixture + ".json")));
        var list = rooms.Length > 0 ? rooms : ((List<object>)fx["rooms"]).Select(o => (string)o).ToArray();
        var hs = new HouseSave(d);
        hs.Load(fx["house"] as string, (int)fx.Obj("profile").Num("level"), new List<int>(), list[0]);
        var a = HouseCamera.ToBox(0, 0, 0.85); var b = HouseCamera.ToBox(852, 393, 0.85);
        double x0 = Math.Floor(a.x), y0 = Math.Floor(a.y + HouseFrame.BoxTop), x1 = Math.Ceiling(b.x), y1 = Math.Ceiling(b.y + HouseFrame.BoxTop);
        var view = new[] { x0, y0, x1 - x0, y1 - y0 };
        Directory.CreateDirectory(Path.Combine(Repo, "tools/unity/house-test/out"));
        foreach (var rk in list)
        {
            if (hs.Cur != rk) hs.EnterRoom(rk);
            var vals = new RoomModel(hs).Build(rk);
            if (vals == null) { Console.WriteLine($"{rk}: no room"); continue; }
            vals["camK"] = 1.0;
            var L = RoomLayers.Split(tpl.Render(vals), view, () => { var c = Composer(d); var files = c.PicSvg; c.PicSvg = n => HouseDraw.Pics.TryGetValue(n, out var rt) ? rt : files(n); return c; });
            var f = Path.Combine(Repo, "tools/unity/house-test/out", $"{fixture}-{rk}-base.svg");
            File.WriteAllText(f, L.Base);
            var root = SvgMarkup.Parse(L.Base);
            int shapes = 0, filters = 0, filtered = 0, masked = 0, groupsOp = 0, images = 0;
            var patUse = new Dictionary<string, int>();
            void Walk(SvgNode n, bool inDefs)
            {
                bool shape = n.Tag == "path" || n.Tag == "rect" || n.Tag == "circle" || n.Tag == "ellipse" || n.Tag == "polygon" || n.Tag == "polyline" || n.Tag == "line";
                if (n.Tag == "filter") filters++;
                if (!inDefs)
                {
                    if (shape) shapes++;
                    if (n.Tag == "image") images++;
                    if (n["filter"] != null || (n["style"] ?? "").Contains("filter:")) filtered++;
                    if (n["mask"] != null) masked++;
                    if (n.Tag == "g" && n["opacity"] != null) groupsOp++;
                    foreach (var kv in n.Attrs)
                    {
                        var m = Regex.Match(kv.Value ?? "", "url\\(#([^)]+)\\)");
                        if (!m.Success || kv.Key == "filter" || kv.Key == "clip-path" || kv.Key == "mask") continue;
                        string how = (shape ? n.Tag : "<" + n.Tag + ">") + "." + kv.Key;
                        patUse[how] = patUse.TryGetValue(how, out var c) ? c + 1 : 1;
                    }
                }
                bool defs = inDefs || n.Tag == "defs" || n.Tag == "pattern" || n.Tag == "clipPath" || n.Tag == "mask" || n.Tag == "filter" || n.Tag == "linearGradient" || n.Tag == "radialGradient";
                foreach (var c in n.Children) Walk(c, defs);
            }
            Walk(root, false);
            PatternExpand.Expanded = PatternExpand.Tiles = 0;
            var exp = SvgMarkup.Parse(L.Base); PatternExpand.Expand(exp);
            Console.WriteLine($"{fixture} {rk}: base {L.Base.Length / 1024} KB, {shapes} shapes, {images} images, {filters} <filter>s, {filtered} filtered elements, {masked} masked, {groupsOp} group opacities; url() uses: " + string.Join(", ", patUse.OrderByDescending(kv => kv.Value).Select(kv => kv.Key + " " + kv.Value)) + $"; PatternExpand: {PatternExpand.Expanded} fills, {PatternExpand.Tiles} tiles -> {f}");
        }
        return 0;
    }
}
