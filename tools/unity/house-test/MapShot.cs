// `mapsvg <level> <sunny|rainy|snowy> <out.svg>`: the house map's picture at a level, as the app draws it, for looking at.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using SquishSquad.House;

static class MapShot
{
    public static int Run(string[] a)
    {
        DrawServer.Start();
        double lvl = double.Parse(a[1], CultureInfo.InvariantCulture); var d = Program.Data();
        var open = new List<object>(); foreach (var rk in d.RKeys) if ((d.Room(rk)?.Num("unlock") ?? 1) <= lvl) open.Add(rk);
        var st = new JObj { ["lvl"] = lvl, ["cur"] = "living", ["season"] = a[2], ["mapHov"] = null, ["mapGo"] = null, ["mapIn"] = true, ["open"] = open, ["b0"] = new JObj(), ["cs"] = new List<object>() };
        var vals = HouseJson.Parse(HouseDraw.Eval("__house.map(" + HouseJson.Stringify(HouseJson.Stringify(st)) + ")")) as JObj;
        File.WriteAllText(a[3], HouseCreatures.MapSvg(File.ReadAllText(Path.Combine(Program.Res, "map-template.html")), vals));
        Console.WriteLine("rooms open: " + string.Join(", ", open));
        return 0;
    }
}
