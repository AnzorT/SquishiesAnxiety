// What going up from one level to another brings, as the LEVEL UP screen's cards (Screens/LevelUp/LevelUpView.cs): for
// each level reached, its prize on the level road and what it opens (a room, the house's next look, the yard games:
// levelpass.json's rows), each as the Level Pass's own card picture (Resources/LevelPass/card, tools/unity/export-pages.mjs);
// what those prizes come to (Prizes), and a test's COLLECT, paid nowhere (TestClaim). Plain C#, no Unity
// (tools/unity/levelup-test uses it too).
using System;
using System.Collections.Generic;
using System.Globalization;
using SquishSquad.Screens;

namespace SquishSquad.Menu
{
    public static class LevelUnlocks
    {
        /// <summary>The cards for the levels after `from` up to `to` (the day: a chest prize's group, as the Level Pass's).</summary>
        /// <remarks>`road` false: the unlocks only, the road's prizes left out (the tutorial's level 3: its chest waits on
        /// the Level Road).</remarks>
        public static List<LevelUpView.Card> Cards(LevelPassLayout l, int from, int to, string day, out bool hasPrize, bool road = true)
        {
            var list = new List<LevelUpView.Card>();
            hasPrize = false;
            if (l == null) return list;
            for (int lv = Math.Max(1, from + 1); lv <= to; lv++)
            {
                var keys = new List<string>();
                if (road && l.road != null && lv <= l.road.Length)
                {
                    var r = l.road[lv - 1];
                    string shown = r.t == "set" ? "legendary" : r.t;   // (a Rainbow one comes as a Legendary)
                    keys.Add(r.k == "chest" ? $"chest-{LevelPassModel.LineupFirst(l, day)}-{shown}" : r.k + "-" + ((int)r.n).ToString(CultureInfo.InvariantCulture));
                    hasPrize = true;
                }
                var row = l.rows != null ? Array.Find(l.rows, x => x.L == lv) : null;
                if (row?.unlocks != null) keys.AddRange(row.unlocks);
                foreach (var k in keys)
                {
                    var c = Find(l, k);
                    if (c == null) continue;
                    list.Add(new LevelUpView.Card
                    {
                        Picture = LevelPassLayout.Root + c.res + ".png",
                        PicW = c.size != null && c.size.Length == 2 ? c.size[0] : 540, PicH = c.size != null && c.size.Length == 2 ? c.size[1] : 497,
                    });
                }
            }
            return list;
        }

        /// <summary>What the levels after `from` up to `to` pay on the road, as the cards show it (levelpass.json): the
        /// coins, the gems, and each chest (its group: the day's first HOT one, as the Level Pass's; its size).</summary>
        public static (double coins, double gems, List<(string group, string size)> chests) Prizes(LevelPassLayout l, int from, int to, string day)
        {
            double coins = 0, gems = 0;
            var chests = new List<(string, string)>();
            if (l?.road == null) return (0, 0, chests);
            for (int lv = Math.Max(1, from + 1); lv <= to && lv <= l.road.Length; lv++)
            {
                var r = l.road[lv - 1];
                if (r.k == "coins") coins += r.n;
                else if (r.k == "gems") gems += r.n;
                else if (r.k == "chest") chests.Add((LevelPassModel.LineupFirst(l, day), r.t == "set" ? "legendary" : r.t));
            }
            return (coins, gems, chests);
        }

        /// <summary>COLLECT in a test (the dev panel's Level up!, PerfLab levelup=N, tools/unity/levelup-test): what the
        /// road shows, paid nowhere; each chest a made-up roll (FakeRoll).</summary>
        public static LevelUpClaim TestClaim(LevelPassLayout l, int from, int to, string day)
        {
            var (coins, gems, chests) = Prizes(l, from, to, day);
            var c = new LevelUpClaim { Coins = coins, Gems = gems };
            foreach (var (g, s) in chests) c.Chests.Add(FakeRoll(g, s));
            return c;
        }

        /// <summary>A made-up chest roll, as squad.js openGroup answers one: a creature of the group at the chest's rarity
        /// (or the nearest under it), one more copy of it.</summary>
        public static IDictionary<string, object> FakeRoll(string group, string size)
        {
            ShopData.Ensure();
            int want = Math.Max(0, Math.Min(3, ShopData.SizeI(size)));
            SquadCreature pick = null;
            foreach (var c in ShopData.All)
                if (c.Set == group && !c.Reward && !c.Pass && c.Rar <= want && (pick == null || c.Rar > pick.Rar)) pick = c;
            return new Dictionary<string, object>
            {
                ["group"] = group, ["size"] = size, ["final"] = size, ["id"] = pick?.Id ?? "1", ["rar"] = (double)(pick?.Rar ?? 0),
                ["isNew"] = false, ["copies"] = 2.0, ["need"] = 5.0, ["coins"] = 0.0, ["dupeCoins"] = 0.0,
            };
        }

        // the card for a key: its own, or the one cut for a row of several ("-w3")
        static LevelPassLayout.Card Find(LevelPassLayout l, string key)
        {
            if (l.cards == null) return null;
            var c = Array.Find(l.cards, x => x.key == key);
            return c ?? Array.Find(l.cards, x => x.key.StartsWith(key + "-w", StringComparison.Ordinal));
        }
    }
}
