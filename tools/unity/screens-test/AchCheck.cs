// achcheck: the achievements' counting and the unlock watcher (Screens/Achievements: Achieve, AchievementWatch), in
// memory, no app:
//
//   dotnet run -c Release --project tools/unity/screens-test -- achcheck
using System;
using System.Collections.Generic;
using System.Linq;
using SquishSquad.Screens;

static partial class Program
{
    static int AchCheck()
    {
        int bad = 0;
        void Is(string what, bool ok) { Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {what}"); if (!ok) bad++; }

        string stored = "house.buys=3;";
        Achieve.Reset();
        Achieve.Load = () => stored; Achieve.Store = s => stored = s;
        Achieve.SleepRecord = () => "r=3,1,0;d=1;b=380;n=6;p=mittens,bao"; Achieve.YardRecord = () => "{\"best\":{\"hoop\":150},\"plays\":{\"hoop\":2}}";
        Achieve.BathRecord = () => "n=2;s=duck;w=mittens:1700000000000,bao:1700000001000";
        int changed = 0; Action count = () => changed++;
        Achieve.Changed += count;
        Is("reads what's stored", Achieve.Get("house.buys") == 3);
        Achieve.House("buy.LIV.5");
        Is("a buy counts", Achieve.Get("house.buys") == 4);
        Is("its room by the Catalog's code", Achieve.Get("house.bought.living") == 1);
        Is("a Legendary piece", Achieve.Get("house.bought.legend") == 1);
        Achieve.House("act.shower"); Achieve.House("act.grill"); Achieve.House("act.sit");
        Is("a shower is a bath, a grill is cooking, sitting isn't counted", Achieve.Get("house.bath") == 1 && Achieve.Get("house.cook") == 1 && Achieve.Get("house.sit") == 0);
        Achieve.House("visit.beach"); Achieve.House("visit.beach");
        Is("a visit is a flag", Achieve.Get("house.visit.beach") == 1);
        Achieve.Max("house.buys", 2);
        Is("Max never lowers", Achieve.Get("house.buys") == 4);
        Is("changes are told", changed >= 5);
        Achieve.Flush();
        Is("flushed", stored.Contains("house.buys=4;") && stored.Contains("house.bought.legend=1;"));

        var seen = new Dictionary<string, string>();
        var w = new AchievementWatch { LoadSeen = a => seen.TryGetValue(a, out var s) ? s : null, SaveSeen = (a, s) => seen[a] = s };
        var profile = new Dictionary<string, object> { ["stats"] = new Dictionary<string, object> { ["presses"] = 30.0 } };
        var first = w.Check("u1", null, profile, Achieve.Local());
        Is("the first look is the starting point: nothing shown", first.Count == 0 && seen.ContainsKey("u1") && seen["u1"].Contains("sq25"));
        Is("the device's records count (sleepover, yard, bubble scrub)", seen["u1"].Contains("sleep1") && seen["u1"].Contains("y_hoop") && seen["u1"].Contains("v_beach") && seen["u1"].Contains("scrub1"));
        Is("Sleepover's record: 4 of 9 stars, no star on Hard, Blitz to night 6 (night 5 reached, not all ten)",
            seen["u1"].Contains("sleepBlitz") && !seen["u1"].Contains("sleepBlitz10") && !seen["u1"].Contains("sleepHard") && !seen["u1"].Contains("sleepStars"));
        var loc = Achieve.Local();
        Is("Bubble Scrub's record: 2 baths, 2 squishies", loc.Baths == 2 && loc.BathSquad == 2);
        Achieve.Add("feed.meals");
        ((Dictionary<string, object>)profile["stats"])["presses"] = 120.0;
        var next = w.Check("u1", null, profile, Achieve.Local());
        Is("what's newly done is shown, once", next.Select(e => e.Key).OrderBy(k => k).SequenceEqual(new[] { "feed1", "sq100" }));
        Is("not twice", w.Check("u1", null, profile, Achieve.Local()).Count == 0);
        var other = w.Check("u2", null, profile, Achieve.Local());
        Is("another account starts from its own point", other.Count == 0 && seen.ContainsKey("u2"));
        var w2 = new AchievementWatch { LoadSeen = a => seen.TryGetValue(a, out var s) ? s : null, SaveSeen = (a, s) => seen[a] = s };
        Is("what's been shown is kept (a new start)", w2.Check("u1", null, profile, Achieve.Local()).Count == 0);

        var all = AchievementList.Compute(null, null, null);
        // (138 with the three Rainbow ones: Unlocks.Rainbow, off since 2027-01-01)
        Is($"{all.Count} achievements, keys unique", all.Count == 135 && all.Select(e => e.Key).Distinct().Count() == all.Count);
        Is("none done for a new player", all.Count(e => e.Done) == 0);
        Is("every one has its own picture", all.All(e => BadgeArt.HasPicture(e.Key)));
        AchievementList.Hidden = (room, game) => (room == "backyard" && game == "dunk") || (room == "kitchen" && game == "feed");
        var hid = AchievementList.Compute(null, null, null);
        Is("a hidden game's achievements are off the list (Bounce Dunk; the kitchen's game), the yard's all-games counts the rest",
            hid.Count == 135 - 1 - 5 && !hid.Any(e => e.Key == "y_dunk" || e.Cat == "feed") && hid.First(e => e.Key == "yardAll").Desc.Contains(" 8 "));
        AchievementList.Hidden = null;
        var demo = DemoProfile(); var local = DemoLocal();
        AchievementList.Compute(null, demo, local);
        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < 200; i++) AchievementList.Compute(null, demo, local);
        Console.WriteLine($"     the list for a player some way through: {sw.Elapsed.TotalMilliseconds / 200:0.00} ms a time (this machine)");
        Achieve.Changed -= count;
        Achieve.Reset(); Achieve.Load = null; Achieve.Store = null; Achieve.SleepRecord = Achieve.YardRecord = Achieve.BathRecord = null;
        Console.WriteLine(bad == 0 ? "all good" : $"{bad} failed");
        return bad == 0 ? 0 : 1;
    }
}
