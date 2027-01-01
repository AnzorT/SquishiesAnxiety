// The launch's 30 creatures (functions/squad.js LATER, 2027-01-01) in Squish Sort: every level
// deals as many squishies as it says, all different and only ones that are out.
//   DOTNET_ROLL_FORWARD=Major dotnet run -c Release --project tools/unity/sort-test -- launch
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using SquishSquad.Games.Sort;
using SquishSquad.Anim;

static class LaunchTest
{
    public static int Run()
    {
        var later = Regex.Matches(Regex.Match(File.ReadAllText(Path.Combine(Program.Root, "functions/squad.js")), @"const LATER = \[([^\]]*)\]").Groups[1].Value, @"\d+").Select(m => m.Value).ToHashSet();
        var set = JsonDocument.Parse(File.ReadAllText(Path.Combine(Program.Root, "unity/Assets/Resources/Screens/roster.json"))).RootElement.GetProperty("creatures")
            .EnumerateArray().ToDictionary(c => c.GetProperty("id").GetString(), c => c.GetProperty("set").GetString());
        SortLevel.IdIsOut = id => id != "15" && !later.Contains(id) && new[] { "snack", "fruit", "pet" }.Contains(set[id]);
        int bad = 0, most = 0, n = 0;
        void Check(string name, SortLevel l)
        {
            n++;
            int want = l.Spec.Count + l.Spec.Decoys, got = l.Board.Pieces.Count;
            most = Math.Max(most, want); if (Levels.LevelSpec(n).Decoys > 0 && l.Spec.Decoys == 0) { bad++; Console.WriteLine($"  BAD {name}: no impostor left"); }
            if (got == want && l.Board.Pieces.Count(p => p.Home == null) == l.Spec.Decoys && l.Board.Pieces.Select(p => p.Id).Distinct().Count() == got && l.Board.Pieces.All(p => SortLevel.IdIsOut(p.Id))) return;
            bad++;
            if (bad <= 10) Console.WriteLine($"  BAD {name}: {got} of {want}: {string.Join(" ", l.Board.Pieces.Select(p => p.Uri))}");
        }
        foreach (var theme in new[] { "fridge" })   // (the cupboard isn't played: SortRecord.Of)
            for (int lv = 1; lv <= Levels.LEVELS; lv++)
            {
                Ticker.Default = new Ticker(0);
                var rng = new Random(lv);
                var prof = new Dictionary<string, object> { ["sort"] = new Dictionary<string, object> { ["seen"] = true, ["lv"] = (double)lv } };
                var l = new SortLevel(theme, lv, 832, 384, Program.Data(), prof) { Random = rng.NextDouble, Save = false };
                l.Start();
                Check(theme + " " + lv, l);
            }
        Console.WriteLine(bad == 0 ? $"launch: all ok ({n} levels, up to {most} squishies)" : $"launch: {bad} of {n} BAD");
        return bad == 0 ? 0 : 1;
    }
}
