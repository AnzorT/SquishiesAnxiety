// `roomtime <fixture> [room ...]`: a room's draw as HouseRoomView.Draw does it on the phone (the rig booted, its piece
// drawings through HouseDraw), timed by part: the model, the template, the layer split with its compose; first and
// again. Where the A15's 0.2-1.7 s room openings go before the GPU renders.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using SquishSquad.Creatures.Js;
using SquishSquad.House;
using SquishSquad.Ui;

static partial class Program
{
    static int RoomTimeRun(string fixture, string[] rooms)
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
        var view = new double[] { 0, 0, 852, 393 };
        foreach (var rk in list)
        {
            if (hs.Cur != rk) hs.EnterRoom(rk);
            for (int pass = 0; pass < 2; pass++)
            {
                var sw = Stopwatch.StartNew();
                var vals = new RoomModel(hs).Build(rk); double tm = sw.Elapsed.TotalMilliseconds; sw.Restart();
                if (vals == null) { Console.WriteLine($"{rk}: no room"); break; }
                vals["camK"] = 1.0;
                var dom = tpl.Render(vals); double tt = sw.Elapsed.TotalMilliseconds; sw.Restart();
                var L = RoomLayers.Split(dom, view, () => { var c = Composer(d); var files = c.PicSvg; c.PicSvg = n => HouseDraw.Pics.TryGetValue(n, out var rt) ? rt : files(n); return c; });
                double tl = sw.Elapsed.TotalMilliseconds;
                Console.WriteLine($"  {rk} pass {pass}: model {tm:0.0} ms, template {tt:0.0} ms, layers {tl:0.0} ms; base {L.Base.Length / 1024} KB, {L.Pieces.Count} pieces");
                if (pass == 0) foreach (var kv in HouseFlat.Specs) Console.WriteLine($"    flat {kv.Key.Substring(0, Math.Min(60, kv.Key.Length))}: {kv.Value.Layers.Count} layers, {(kv.Value.X1 - kv.Value.X0) * HouseFlat.K:0} x {(kv.Value.Y1 - kv.Value.Y0) * HouseFlat.K:0} px");
            }
        }
        return 0;
    }
}
