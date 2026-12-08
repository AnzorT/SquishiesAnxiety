// `games` (2026-12-08): config/hiddenGames off Unity (House/HouseGames.cs): the doc's shapes (switches per game, a list,
// one text, names instead of ids, "yard"), the rooms' buttons, and the backyard's toys (a toy off the catalog only when
// every game it opens is hidden; buying one names and marks NEW only its shown games).
//   dotnet run -c Release --project tools/unity/house-test -- games
using System;
using System.Collections.Generic;
using SquishSquad.House;

static class GamesCheck
{
    static int _bad;
    static void Check(bool ok, string what) { if (!ok) _bad++; Console.WriteLine((ok ? "  ok  " : "  BAD ") + what); }
    static IDictionary<string, object> M(params (string k, object v)[] kv) { var d = new Dictionary<string, object>(); foreach (var (k, v) in kv) d[k] = v; return d; }

    public static int Run()
    {
        _bad = 0;
        try
        {
            HouseGames.Reset();
            Check(HouseGames.Describe() == "none", "no doc: nothing hidden");
            Check(!HouseGames.AllHidden("backyard") && !HouseGames.Hidden("kitchen", "feed"), "no doc: every button");

            // the seeded doc: every switch off
            var all = new Dictionary<string, object>();
            foreach (var (room, games) in HouseGames.Rooms) { var m = new Dictionary<string, object>(); foreach (var g in games) m[g] = false; all[room] = m; }
            HouseGames.Set(all);
            Check(HouseGames.Describe() == "none", "every switch false: nothing hidden");

            int v = HouseGames.Version;
            HouseGames.Set(M(("backyard", M(("dunk", true), ("climb", "hide"), ("hop", false))), ("kitchen", M(("feed", true)))));
            Check(HouseGames.Describe() == "backyard:climb backyard:dunk kitchen:feed", "switches: true and \"hide\" hide, false doesn't (" + HouseGames.Describe() + ")");
            Check(HouseGames.Version != v, "the version goes up when the rule changes");
            v = HouseGames.Version; HouseGames.Set(M(("backyard", M(("dunk", true), ("climb", "hide"))), ("kitchen", M(("feed", true)))));
            Check(HouseGames.Version == v, "the same rule again: no change");
            Check(HouseGames.Hidden("kitchen", "feed") && !HouseGames.Hidden("bedroom", "sleepover"), "kitchen's feed hidden, the bedroom's game not");
            Check(HouseGames.AnyHidden("backyard") && !HouseGames.AllHidden("backyard"), "backyard: some hidden, its button stays");
            Check(HouseGames.AllHidden("kitchen"), "kitchen: its one game hidden, its button goes");

            HouseGames.Set(M(("Yard", new List<object> { "Bounce Dunk", "pong", "nothing" }), ("bedroom", "Shh! Sleepover")));
            Check(HouseGames.Describe() == "backyard:dunk backyard:pong bedroom:sleepover", "a list, names, \"Yard\", one text (" + HouseGames.Describe() + ")");
            // the doc as it is in Firestore (2026-12-08, the user: "give them their full names"): switches named by the games
            HouseGames.Set(M(("backyard", M(("Hoop Shot", true), ("Slide & Splash", true), ("Ping-Pong", false))), ("kitchen", M(("Feed Squad", false))), ("bedroom", M(("Shh! Sleepover", true)))));
            Check(HouseGames.Describe() == "backyard:hoop backyard:slide bedroom:sleepover", "switches by full name (" + HouseGames.Describe() + ")");
            HouseGames.Set(M(("garage", M(("feed", true))), ("kitchen", M(("hoop", true)))));
            Check(HouseGames.Describe() == "none", "an unknown room, a game of another room: ignored");
            HouseGames.Set(M(("backyard", true)));
            Check(HouseGames.AllHidden("backyard"), "backyard: true hides all of its games");

            // the backyard's toys: the hoop opens Hoop Shot, Bounce Dunk and Hoop Climb
            var hoop = new JObj { ["id"] = "YRD-102", ["room"] = "YRD", ["name"] = "Basketball Hoop" };
            var slide = new JObj { ["id"] = "YRD-124", ["room"] = "YRD", ["name"] = "Gold Slide" };
            var fence = new JObj { ["id"] = "YRD-001", ["room"] = "YRD", ["name"] = "Picket Fence" };
            HouseGames.Set(M(("backyard", M(("hoop", true), ("dunk", true)))));
            Check(!HouseYard.ToyHidden(hoop), "the hoop stays in the catalog while Hoop Climb is shown");
            Check(string.Join(",", HouseYard.ShownSibs("hoop")) == "climb", "buying the hoop marks only Hoop Climb NEW");
            var of = HouseYard.Of("R:YRD-102", hoop, new JObj(), null);
            Check(of != null && of.Name == "Hoop Climb" && !of.Many, "the hoop's card names only Hoop Climb (" + of?.Name + ")");
            HouseGames.Set(M(("backyard", M(("hoop", true), ("dunk", true), ("climb", true), ("slide", true)))));
            Check(HouseYard.ToyHidden(hoop) && HouseYard.ToyHidden(slide), "all three hoop games hidden: the hoop is off the catalog; the slides too");
            Check(!HouseYard.ToyHidden(fence), "a fence isn't a game's toy: stays");
            HouseGames.Reset();
            Check(!HouseYard.ToyHidden(hoop), "nothing hidden: the hoop is in the catalog");
            var of2 = HouseYard.Of("R:YRD-102", hoop, new JObj(), null);
            Check(of2 != null && of2.Name == "Hoop Shot, Bounce Dunk & Hoop Climb" && of2.Many, "nothing hidden: the hoop's three games named");
        }
        finally { HouseGames.Reset(); }
        Console.WriteLine(_bad == 0 ? "games: all ok" : $"games: {_bad} failed");
        return _bad;
    }
}
