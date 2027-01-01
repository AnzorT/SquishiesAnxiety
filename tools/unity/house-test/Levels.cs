// `levels` (2027-01-01): what the house opens at each level is the app's table (Screens/Common/Unlocks.cs), off Unity: a
// room opens at its level and not before, something to start it with is sold by then, the yard's and the club's toys are
// sold from their games' level, and the words a locked thing says.
//   dotnet run -c Release --project tools/unity/house-test -- levels
using System;
using System.Collections.Generic;
using System.Linq;
using SquishSquad.House;
using SquishSquad.Screens;

static class LevelsCheck
{
    static int _bad;
    static void Check(bool ok, string what) { if (!ok) _bad++; Console.WriteLine((ok ? "  ok  " : "  BAD ") + what); }

    public static int Run()
    {
        _bad = 0; HouseData.PageLevels = false;
        var d = Program.Data(); int lv = 1; Unlocks.Level = () => lv;
        foreach (var kv in Unlocks.Rooms) Check(d.Room(kv.Key)?.Num("unlock") == kv.Value, kv.Key + " opens at " + kv.Value);
        // a new player going up the levels: each room on its own level
        var hs = new HouseSave(d); hs.Load(null, 1, new List<int> { 1 }, "living");
        for (lv = 1; lv <= 50; lv++)
        {
            hs.Level = lv; hs.UnlockRooms();
            foreach (var kv in Unlocks.Rooms) if (hs.IsOpen(kv.Key) != lv >= kv.Value) Check(false, kv.Key + " at level " + lv + ": " + (hs.IsOpen(kv.Key) ? "open" : "shut"));
        }
        Check(hs.IsOpen("dance") && !hs.IsOpen("beach"), "by level 50 every room but the beach is open");
        // something to buy in a room the day it opens
        foreach (var rk in Unlocks.Rooms.Where(k => k.Value < Unlocks.Soon)) { int at = Math.Max(Unlocks.House, rk.Value), n = d.Rows.Count(r => HouseSave.RMAP.TryGetValue(r.Str("room") ?? "", out var k) && k == rk.Key && r.Num("lv") <= at); Check(n > 0, rk.Key + ": " + n + " things to buy at level " + at); }
        int Least(IEnumerable<JObj> rows) => (int)rows.Select(r => r.Num("lv")).DefaultIfEmpty(-1).Min();
        Check(Least(d.Rows.Where(r => (r.Str("slotName") ?? "") == "Refrigerator" || (r.Str("name") ?? "").Contains("Fridge") || (r.Str("name") ?? "").Contains("Refrigerator"))) is int f && f > 0 && f <= Unlocks.RoomLevel("kitchen"), "a fridge at the kitchen's level");
        Check(Least(d.Rows.Where(r => r.Str("slotName") == "Primary Tub")) <= Unlocks.RoomLevel("bathroom"), "a tub at the bathroom's level");
        Check(Least(d.Rows.Where(r => r.Str("slotName") == "Primary Bed")) <= Unlocks.RoomLevel("bedroom"), "a bed at the bedroom's level");
        foreach (var kv in Unlocks.Yard) Check(Least(HouseYard.Ids(kv.Key, d).Select(d.Row).Where(r => r != null)) == kv.Value, kv.Key + "'s toy from level " + kv.Value);
        foreach (var kv in Unlocks.Club) Check(Least(d.Rows.Where(r => HouseClub.GameOf(r) == kv.Key)) == kv.Value, kv.Key + "'s piece from level " + kv.Value);
        // what a locked game says before its level, and at it
        lv = 11; string a = HouseYard.NeedText("soccer", d), b = HouseYard.NeedText("hop", d); Check(a == "This game opens at level 23" && b.StartsWith("Buy "), "at level 11: \"" + a + "\" / \"" + b + "\"");
        lv = 30; a = HouseClub.NeedText(hs, "beat", 30); b = HouseClub.NeedText(hs, "hockey", 30); Check(a == "This game opens at level 31" && b.StartsWith("Buy "), "at level 30: \"" + a + "\" / \"" + b + "\"");
        Check(Unlocks.Label(7) == "Lv 7" && Unlocks.Label(Unlocks.Soon) == "Coming soon" && Unlocks.Words("The Beach", Unlocks.Soon) == "The Beach is coming soon", "the labels");
        HouseData.PageLevels = true; Unlocks.Level = () => Unlocks.Soon - 1;
        Console.WriteLine(_bad == 0 ? "levels: all ok" : "levels: " + _bad + " BAD");
        return _bad == 0 ? 0 : 1;
    }
}
