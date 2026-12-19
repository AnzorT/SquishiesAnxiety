// `games` (2026-12-08): config/hiddenGames off Unity (House/HouseGames.cs): the doc's shapes (switches per game, a list,
// one text, names instead of ids, "yard"), the rooms' buttons, and the backyard's toys (a toy off the catalog only when
// every game it opens is hidden; buying one names and marks NEW only its shown games).
//   dotnet run -c Release --project tools/unity/house-test -- games
using System;
using System.Collections.Generic;
using System.IO;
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

            // the backyard's toys (2026-12-13): the regular hoop opens Bounce Dunk and Hoop Climb, the Gold Hoop Hoop Shot
            var hoop = new JObj { ["id"] = "YRD-102", ["room"] = "YRD", ["name"] = "Basketball Hoop" };
            var gold = new JObj { ["id"] = "YRD-126", ["room"] = "YRD", ["name"] = "Gilded Driveway Basketball Hoop" };
            var slide = new JObj { ["id"] = "YRD-124", ["room"] = "YRD", ["name"] = "Gold Slide" };
            var fence = new JObj { ["id"] = "YRD-001", ["room"] = "YRD", ["name"] = "Picket Fence" };
            HouseGames.Set(M(("backyard", M(("dunk", true)))));
            Check(!HouseYard.ToyHidden(hoop), "the hoop stays in the catalog while Hoop Climb is shown");
            Check(string.Join(",", HouseYard.ShownSibs("dunk")) == "climb", "buying the hoop marks only Hoop Climb NEW");
            var of = HouseYard.Of("R:YRD-102", hoop, new JObj(), null);
            Check(of != null && of.Name == "Hoop Climb" && !of.Many, "the hoop's card names only Hoop Climb (" + of?.Name + ")");
            HouseGames.Set(M(("backyard", M(("dunk", true), ("climb", true), ("slide", true)))));
            Check(HouseYard.ToyHidden(hoop) && HouseYard.ToyHidden(slide), "both of the hoop's games hidden: the hoop is off the catalog; the slides too");
            Check(!HouseYard.ToyHidden(gold), "Hoop Shot shown: the Gold Hoop stays");
            HouseGames.Set(M(("backyard", M(("hoop", true)))));
            Check(HouseYard.ToyHidden(gold) && !HouseYard.ToyHidden(hoop), "Hoop Shot hidden: the Gold Hoop is off the catalog, the hoop stays");
            Check(!HouseYard.ToyHidden(fence), "a fence isn't a game's toy: stays");
            HouseGames.Reset();
            Check(!HouseYard.ToyHidden(hoop), "nothing hidden: the hoop is in the catalog");
            var of2 = HouseYard.Of("R:YRD-102", hoop, new JObj(), null);
            Check(of2 != null && of2.Name == "Bounce Dunk & Hoop Climb" && of2.Many, "nothing hidden: the hoop's two games named (" + of2?.Name + ")");
            var of3 = HouseYard.Of("R:YRD-126", gold, new JObj(), null);
            Check(of3 != null && of3.Id == "hoop" && of3.Name == "Hoop Shot" && !of3.Many, "the Gold Hoop opens Hoop Shot alone (" + of3?.Name + ")");
            Check(HouseYard.GameKey("YRD-999", new JObj { ["room"] = "YRD", ["name"] = "Golden Driveway Basketball Hoop" }) == "hoop"
                && HouseYard.GameKey("YRD-998", new JObj { ["room"] = "YRD", ["name"] = "Street Basketball Hoop" }) == "dunk", "a new hoop by its name: gold -> Hoop Shot, other -> Bounce Dunk");
            var oG = new JObj { ["R:YRD-126"] = 1.0 };
            Check(!HouseYard.Locked("hoop", oG, null) && HouseYard.Locked("dunk", oG, null) && HouseYard.Locked("climb", oG, null), "the Gold Hoop alone: Hoop Shot open, Bounce Dunk and Hoop Climb locked");
            var oR = new JObj { ["R:YRD-102"] = 1.0 };
            Check(HouseYard.Locked("hoop", oR, null) && !HouseYard.Locked("dunk", oR, null) && !HouseYard.Locked("climb", oR, null), "the regular hoop alone: Bounce Dunk and Hoop Climb open, Hoop Shot locked");

            // Shh! Sleepover's beds (2026-12-13): open from the start, the starter bed for 1, each bed up by price one more, to 6
            var hs = new HouseSave(Program.Data()); hs.Load(null, 30, new List<int> { 1 }, "bedroom");
            var beds = string.Join(",", HouseBedroom.Beds(hs).ConvertAll(r => r.Str("id")));
            Check(beds == "BED-015,BED-035,BED-055,BED-075,BED-095,BED-101", "the beds by price: " + beds);
            // (2026-12-16, TUTORIAL_PLAN: a new room has no fridge, tub or bed; the first one bought, or the tutorial's skip
            // giving it (GiveStart), opens its game)
            Check(!HouseBedroom.SleepoverOpen(hs) && !HouseBath.Open(hs) && !HouseFood.FeedOpen(hs), "a new house: no bed, tub or fridge, their games shut");
            // (2026-12-19, HouseSave.StartEmpty: nor any other furniture: the user, "we are supposed to start with nothing")
            Check(hs.H.Obj("owned").Num("R:BED-002") == 0 && hs.H.Obj("owned").Num("R:KIT-010") == 0, "a new house has none of the other starters either (no bedside table, no cabinets)");
            Check(hs.GiveStart("bedroom", "BED-015") && hs.GiveStart("bathroom", "BTH-015") && HouseBedroom.SleepoverOpen(hs) && HouseBath.Open(hs), "the bed and tub given: Shh! Sleepover and Bubble Scrub open");
            Check(((List<object>)hs.H.Obj("rooms")["bedroom"]).Exists(o => o is JObj j && j.Str("t") == "R:BED-015"), "the given bed stands in the bedroom");
            Check(!hs.GiveStart("bedroom", "BED-055"), "only a starter is given at its spot");
            hs.H.Ensure("owned")["R:KIT-015"] = 1.0;
            Check(HouseFood.FeedOpen(hs), "a fridge owned: Feed the Squad open");
            var own = hs.H.Ensure("owned");
            foreach (var k in new List<string>(own.Keys)) if (k.StartsWith("R:BED-")) own.Remove(k);
            Check(HouseBedroom.MaxPlayers(hs) == 1, "no bed counted: 1 player (" + HouseBedroom.MaxPlayers(hs) + ")");
            own["R:BED-015"] = 1.0;
            Check(HouseBedroom.MaxPlayers(hs) == 1 && (HouseBedroom.NextBedText(hs) ?? "").EndsWith("for 2 players"), "the starter bed: 1, the next bed for 2 (" + HouseBedroom.NextBedText(hs) + ")");
            own["R:BED-055"] = 1.0;
            Check(HouseBedroom.MaxPlayers(hs) == 3, "the Queen: 3 (" + HouseBedroom.MaxPlayers(hs) + ")");
            own["R:BED-035"] = 1.0;
            Check(HouseBedroom.MaxPlayers(hs) == 3, "a cheaper bed bought after: still 3");
            own["R:BED-101"] = 1.0;
            Check(HouseBedroom.MaxPlayers(hs) == 6 && HouseBedroom.NextBedText(hs) == null, "the Royal: 6, no bed above it");
            Check(HouseBedroom.PlayersOf(hs, "BED-075") == 4 && HouseBedroom.PlayersOf(hs, "BED-095") == 5, "the King 4, the Sleep Pod 5");

            // Bubble Scrub's tubs (2026-12-13): each Primary Tub by price holds one more, 1..6
            var tubs = string.Join(",", HouseBath.Tubs(hs).ConvertAll(r => r.Str("id")));
            Check(tubs == "BTH-015,BTH-035,BTH-055,BTH-075,BTH-095,BTH-101", "the tubs by price: " + tubs);
            foreach (var k in new List<string>(own.Keys)) if (k.StartsWith("R:BTH-")) own.Remove(k);
            Check(HouseBath.TubOf(hs) == 1 && (HouseBath.NextTubText(hs) ?? "").EndsWith("for 2"), "no tub: 1, the next for 2 (" + HouseBath.NextTubText(hs) + ")");
            own["R:BTH-075"] = 1.0;
            Check(HouseBath.TubOf(hs) == 4, "the Hinoki: 4 (" + HouseBath.TubOf(hs) + ")");
            own["R:BTH-101"] = 1.0;
            Check(HouseBath.TubOf(hs) == 6 && HouseBath.NextTubText(hs) == null, "the Royal: 6, none above");

            // the tutorial's squishy goes along on a map trip when none is picked (HouseCreatures.CarryKey), not picked
            var hm = new HouseSave(Program.Data()); hm.Load(null, 30, new List<int> { 1 }, "living");
            var sm = new HouseCreatures(hm, new HouseWalk(File.ReadAllText(Path.Combine(Program.Res, "walk.json"))));
            sm.Init(0, "living");
            sm.GoRoomWith = (r, c) => sm.Enter(r, c, null, 0);
            var c0 = sm.Cs.Count > 0 ? sm.Cs[0] : null;
            if (c0 != null && c0.Room != "living") { c0.Room = "living"; sm.Enter("living", null, null, 0); }
            sm.CarryKey = c0?.Key; sm.Sel = null;
            sm.OpenMap(0); sm.MapTick(100); sm.MapPick("kitchen", 200); sm.MapTick(1000);
            Check(c0 != null && hm.Cur == "kitchen" && c0.Room == "kitchen" && sm.Vis.Contains(c0) && sm.Sel == null, $"the map to the kitchen: {c0?.Key} came along, not picked ({hm.Cur}, {c0?.Room}, sel {sm.Sel})");
            sm.CarryKey = null; sm.OpenMap(2000); sm.MapTick(2100); sm.MapPick("living", 2200); sm.MapTick(3000);
            Check(hm.Cur == "living" && c0.Room == "kitchen", "no CarryKey, none picked: it stays (" + c0.Room + ")");
        }
        finally { HouseGames.Reset(); }
        Console.WriteLine(_bad == 0 ? "games: all ok" : $"games: {_bad} failed");
        return _bad;
    }
}
