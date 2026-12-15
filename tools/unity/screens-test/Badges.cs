// badges: every achievement's badge (Screens/Achievements/BadgeArt) on contact sheets, done and locked, with its key
// and title under it, to look the art over without the app:
//
//   dotnet run -c Release --project tools/unity/screens-test -- badges <dir> [scale] [key ...]
//       <dir>/badges-<n>.png (30 a sheet, done), <dir>/badges-locked.png (all of them, locked, smaller)
//   render <dir> scr-achievements-demo <ms>
//       the screen with a made-up player some way through (DemoProfile, DemoLocal), on its third badge
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using SquishSquad.Screens;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

static partial class Program
{
    static readonly TextStyle SheetKey = new TextStyle { Font = "Fredoka_700Bold", Size = 11, Color = "#3a2414" };
    static readonly TextStyle SheetTitle = new TextStyle { Font = "Fredoka_700Bold", Size = 10, Color = "#7a5a3c" };

    static int Badges(string dir, float scale, string[] only)
    {
        Directory.CreateDirectory(dir);
        var all = AchievementList.Compute(Roster.All.ToList(), new Dictionary<string, object>(), new AchLocal());
        if (only.Length > 0) all = all.Where(e => only.Contains(e.Key)).ToList();
        Console.WriteLine($"{all.Count} achievements, {all.Select(e => e.Key).Distinct().Count()} keys");
        foreach (var g in all.GroupBy(e => e.Cat)) Console.WriteLine($"  {g.Key,-9} {g.Count()}");
        int per = only.Length > 0 ? all.Count : 30, cols = Math.Min(6, Math.Max(1, all.Count));
        for (int s = 0; s * per < all.Count; s++)
            Sheet(Path.Combine(dir, $"badges-{s + 1}.png"), all.Skip(s * per).Take(per).ToList(), cols, true, scale);
        if (only.Length == 0) Sheet(Path.Combine(dir, "badges-locked.png"), all, 13, false, 0.5f);
        if (ReferenceRaster.Unsupported.Count > 0) Console.WriteLine("unsupported: " + string.Join(", ", ReferenceRaster.Unsupported));
        return 0;
    }

    /// <summary>A player some way through: squishes, a few friends, chests, the wheel, a few levels of each game.</summary>
    public static IDictionary<string, object> DemoProfile()
    {
        var ids = Roster.All.Where(c => c.Id.All(char.IsDigit)).Take(18).Select(c => (object)c.Id).ToList();
        var pt = new Dictionary<string, object>();
        foreach (var id in ids.Take(5)) pt[(string)id] = 60000.0;
        Dictionary<string, object> Best(int n, int three) => Enumerable.Range(1, n).ToDictionary(i => i.ToString(), i => (object)(double)(i <= three ? 3 : 1));
        return new Dictionary<string, object>
        {
            ["stats"] = new Dictionary<string, object> { ["presses"] = 3120.0, ["longestHoldMs"] = 12400.0, ["playTime"] = pt },
            ["achievements"] = new Dictionary<string, object> { ["speedTap"] = true },
            ["ownedIds"] = ids,
            ["totalEarned"] = 54200.0, ["chestOpens"] = 23.0, ["spins"] = 12.0,
            ["tierPulls"] = new Dictionary<string, object> { ["Epic"] = 2.0 },
            ["levelGot"] = Enumerable.Range(2, 11).ToDictionary(i => i.ToString(), i => (object)true),
            ["xp"] = 5200.0,
            ["hop"] = new Dictionary<string, object> { ["best"] = Best(14, 6) },
            ["stack"] = new Dictionary<string, object> { ["best"] = Best(4, 4) },
            ["sdk"] = new Dictionary<string, object> { ["best"] = Best(30, 0) },
        };
    }

    public static AchLocal DemoLocal() => AchLocal.From(new Dictionary<string, double>
    {
        ["feed.meals"] = 12, ["feed.fav"] = 1, ["house.visit.kitchen"] = 1, ["house.visit.bedroom"] = 1, ["house.buys"] = 14,
        ["house.bought.living"] = 1, ["house.bath"] = 4, ["house.tv"] = 10, ["house.bed"] = 1,
    }, "r=3,2,0;d=1;b=420;n=4;p=", "{\"best\":{\"hoop\":120,\"dunk\":24},\"plays\":{\"hoop\":3,\"dunk\":2}}", "n=3;s=;w=mittens:1,bao:2,nibbles:3");

    static void Sheet(string file, List<Achievement> list, int cols, bool done, float scale)
    {
        const float CW = 150, CH = 178;
        int rows = (list.Count + cols - 1) / cols;
        float w = cols * CW + 20, h = rows * CH + 20;
        var pieces = new List<ScreenPiece>();
        var bg = new UiSvg(w, h);
        bg.Raw($"<rect x=\"0\" y=\"0\" width=\"{Kit.F(w)}\" height=\"{Kit.F(h)}\" fill=\"#f6e7cf\"/>");
        pieces.Add(new ScreenPiece { Id = "bg", Svg = bg.Markup, W = w, H = h, Opacity = 1, Transform = Affine.Identity });
        for (int i = 0; i < list.Count; i++)
        {
            var e = list[i];
            float x = 10 + (i % cols) * CW, y = 10 + (i / cols) * CH;
            pieces.Add(new ScreenPiece { Id = "b" + i, Svg = BadgeArt.Body(e, done), W = 130, H = 137, Opacity = 1, Transform = Affine.Translate(x + 10, y + 4) });
            if (scale < 0.75f) continue;
            var t = new UiSvg(CW, 34);
            t.Text($"{i + 1}. {e.Key} · T{e.Tier}", 0, 0, SheetKey, CW, 0.5f);
            t.Text(e.Title, 0, 15, SheetTitle, CW, 0.5f);
            pieces.Add(new ScreenPiece { Id = "t" + i, Svg = t.Markup, W = CW, H = 34, Opacity = 1, Transform = Affine.Translate(x, y + 143) });
        }
        if (scale < 0.75f)
        {
            // (the small sheet: no labels, the cells closer)
            for (int i = 0; i < list.Count; i++)
            {
                var p = pieces[i + 1];
                float x = 10 + (i % cols) * CW, y = 10 + (i / cols) * 145;
                p.Transform = Affine.Translate(x + 10, y + 4);
            }
            h = rows * 145 + 20;
            pieces[0].H = h;
        }
        var svg = Pieces.Compose(pieces, w, h);
        int pw = (int)(w * scale), ph = (int)(h * scale);
        Png.Write(file, pw, ph, Draw(svg, pw, ph));
        Console.WriteLine(file);
    }
}
