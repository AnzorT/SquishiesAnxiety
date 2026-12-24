// `outs` (2026-12-24, the user: only Snack Shack, Fruit Patch and Pet Shop are in the game): the house's squad holds only
// creatures that are out (HouseSave.KeyIsOut, which Screens/RosterConfig sets in Unity): a new account's (Nimbo, whose
// group is off, and Mittens), one that owns many, and a save made with others in the house.
//   dotnet run -c Release --project tools/unity/house-test -- outs
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using SquishSquad.House;

static class OutsCheck
{
    public static int Run()
    {
        int bad = 0;
        void Check(bool ok, string what) { if (!ok) bad++; Console.WriteLine((ok ? "  ok  " : "  BAD ") + what); }
        var on = new HashSet<string> { "snack", "fruit", "pet" };
        using var shop = JsonDocument.Parse(File.ReadAllText(Path.Combine(Program.Repo, "unity/Assets/Resources/Shop/shop.json")));
        var outs = new HashSet<string>(shop.RootElement.GetProperty("roster").EnumerateArray().Where(c => on.Contains(c.GetProperty("set").GetString()) && c.GetProperty("id").GetString() != "15").Select(c => c.GetProperty("key").GetString()));
        var was = HouseSave.KeyIsOut;
        try
        {
            var d = Program.Data();
            int Id(string key) => d.Roster.FindIndex(c => c.Str("key") == key);
            List<string> Squad(string json, params string[] owned) { var s = new HouseSave(d); s.Load(json, 21, owned.Select(Id).ToList()); return s.Cs.Select(c => c.Key).ToList(); }
            Check(Squad(null, "nimbo", "mittens").Any(k => !outs.Contains(k)), "without the switches (the page): " + string.Join(", ", Squad(null, "nimbo", "mittens")));
            HouseSave.KeyIsOut = outs.Contains;
            const string old = "{\"cr\":{\"nimbo\":\"living\",\"pip\":\"living\",\"jelli\":\"kitchen\"},\"needs\":{\"pip\":{\"h\":5}}}";
            foreach (var (what, json, owned) in new[] { ("a new account", (string)null, new[] { "nimbo", "mittens" }), ("nothing owned", null, new string[0]), ("a save with Nimbo, Pip and Jelli in it", old, new[] { "nimbo", "mittens" }), ("many owned", null, new[] { "nimbo", "pip", "frybo", "teddy", "kiwi" }) })
            {
                var q = Squad(json, owned);
                // (only the player's own since 2026-12-19, HouseSave.OwnedOnly: four at most, Mittens when none of them is out)
                var own = owned.Where(outs.Contains).Take(4).ToList(); if (own.Count == 0) own.Add("mittens");
                Check(q.SequenceEqual(own), what + ": " + string.Join(", ", q));
            }
        }
        finally { HouseSave.KeyIsOut = was; }
        Console.WriteLine(bad == 0 ? "outs: all ok" : $"outs: {bad} failed");
        return bad;
    }
}
