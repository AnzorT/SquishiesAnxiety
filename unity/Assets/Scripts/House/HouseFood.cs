// The kitchen's food stock (2026-12-08, the user: "in the catalog of the kitchen we need to add a section of food, the
// food items will be there to purchase and each food item will be unlocked after we purchased the specific fridge for
// it, also, food now need to have counters on them in the food minigame so that we know how much is left from which
// food and of course they cost money").
//   - The feeding game's 20 foods (Games/Feed/FoodLists.Foods) are bought in packs of Pack in the Kitchen catalog's
//     Food section, with coins, and kept in the house save: H.food = { apple: 3, ... } (the whole save is written, so
//     the key travels with it; ToJsonKeepingUnknown).
//   - Each fridge tier opens four foods: the Fridge Progression rows (KIT-015 .. KIT-095) carry their tier in `food`
//     (1..5). A food is open once its fridge or a bigger one is owned (a bigger fridge holds what the smaller ones do).
//     The tier-1 fridge came with every kitchen until 2026-12-16 (HouseSave.StartFloor): now the first one is bought
//     and opens Feed the Squad (FeedOpen); its foods are counted open from the start all the same (FridgeTier >= 1).
//   - A meal in the feeding game uses one of its food (Use); none left: the plate shows 0 and the food can't be picked.
//   - A save from before this (no `food` key) starts with StarterEach of each tier-1 food, once.
// Plain C# (tools/unity/house-test compiles it).
using System;
using System.Collections.Generic;

namespace SquishSquad.House
{
    public static class HouseFood
    {
        public const string Key = "food";
        /// <summary>How many come in one purchase.</summary>
        public const int Pack = 5;
        /// <summary>A new stock's first foods: this many of each tier-1 food.</summary>
        public const int StarterEach = 5;

        /// <summary>The foods each fridge tier opens (tier 1 first), plainest to fanciest.</summary>
        public static readonly string[][] ByTier =
        {
            new[] { "apple", "banana", "carrot", "corn" },
            new[] { "strawberry", "watermelon", "lemon", "pepper" },
            new[] { "juice", "noodles", "fish", "cookie" },
            new[] { "pizza", "burger", "sushi", "popsicle" },
            new[] { "donut", "cupcake", "icecream", "lollipop" },
        };
        /// <summary>A pack's coins by tier (1..5).</summary>
        public static readonly int[] PackCost = { 0, 50, 100, 175, 275, 400 };

        /// <summary>The foods' names (Resources/Feed/foods.json's).</summary>
        public static readonly Dictionary<string, string> Names = new Dictionary<string, string>
        {
            ["apple"] = "Apple", ["banana"] = "Banana", ["carrot"] = "Carrot", ["cookie"] = "Cookie", ["donut"] = "Donut",
            ["pizza"] = "Pizza slice", ["icecream"] = "Ice cream", ["burger"] = "Burger", ["sushi"] = "Sushi", ["watermelon"] = "Watermelon",
            ["strawberry"] = "Strawberry", ["cupcake"] = "Cupcake", ["noodles"] = "Noodles", ["corn"] = "Corn on the cob", ["lollipop"] = "Lollipop",
            ["fish"] = "Fish", ["pepper"] = "Hot pepper", ["lemon"] = "Lemon", ["juice"] = "Juice box", ["popsicle"] = "Popsicle",
        };

        /// <summary>Every food, tier by tier (the catalog's order).</summary>
        public static IEnumerable<string> All() { foreach (var t in ByTier) foreach (var f in t) yield return f; }

        /// <summary>A food's fridge tier (1..5; 0: not a food).</summary>
        public static int TierOf(string food)
        {
            for (int t = 0; t < ByTier.Length; t++) if (Array.IndexOf(ByTier[t], food) >= 0) return t + 1;
            return 0;
        }
        public static int Cost(string food) { int t = TierOf(food); return t > 0 ? PackCost[t] : 0; }
        public static string NameOf(string food) => food != null && Names.TryGetValue(food, out var n) ? n : food;

        /// <summary>A catalog row that's a fridge (the kitchen's Fridge Progression).</summary>
        public static bool IsFridge(JObj row) => row != null && row.Str("room") == "KIT" && (row.Str("kind") == "fridge" || row.Str("slotName") == "Fridge Progression");

        /// <summary>Is Feed the Squad open (2026-12-16, TUTORIAL_PLAN: a new kitchen has no fridge, the first one bought opens
        /// the game: "NEW GAME UNLOCKED!"; a kitchen from before kept its starter fridge, so it's open there).</summary>
        public static bool FeedOpen(HouseSave s) => s?.D != null && s.OwnsAny(s.D.IdsOf("fridge", IsFridge));
        public const string Game = "feed", GameName = "Feed the Squad";

        /// <summary>The biggest fridge owned (its `food` tier; at least 1: every kitchen has the starter one).</summary>
        public static int FridgeTier(HouseSave s)
        {
            int best = 1;
            var owned = s?.H?.Obj("owned");
            if (owned == null || s.D == null) return best;
            foreach (var r in s.D.Rows)
            {
                if (!IsFridge(r) || owned.Num("R:" + r.Str("id")) <= 0) continue;
                int t = (int)r.Num("food", r.Num("tier"));
                if (t > best) best = t;
            }
            return best;
        }
        /// <summary>The fridge that opens this tier (its catalog row), for "Buy the ... to unlock".</summary>
        public static JObj FridgeFor(HouseSave s, int tier)
        {
            if (s?.D == null) return null;
            foreach (var r in s.D.Rows) if (IsFridge(r) && (int)r.Num("food", r.Num("tier")) == tier) return r;
            return null;
        }

        /// <summary>Is this food open (its fridge or a bigger one owned).</summary>
        public static bool Open(HouseSave s, string food) { int t = TierOf(food); return t > 0 && t <= FridgeTier(s); }

        /// <summary>The stock (made, with the starter foods, the first time it's asked for).</summary>
        static JObj Stock(HouseSave s)
        {
            if (s?.H == null) return null;
            if (s.H.Obj(Key) is JObj o) return o;
            // (2026-12-08) a saved stock: HouseSave.Load makes H of the page's own keys only, so `food` is still in the save as
            // read (Loaded); without this every load started a new stock and the packs bought were gone
            if (s.Loaded?.Obj(Key) is JObj saved)
            {
                var c = new JObj(); foreach (var k in saved.Keys) c[k] = saved[k];
                s.H[Key] = c;
                return c;
            }
            var n = new JObj();
            foreach (var f in ByTier[0]) n[f] = (double)StarterEach;
            s.H[Key] = n;
            return n;
        }
        /// <summary>How many of a food are left.</summary>
        public static int Count(HouseSave s, string food) { var o = Stock(s); return o == null ? 0 : Math.Max(0, (int)o.Num(food)); }
        /// <summary>Adds some (a pack bought).</summary>
        public static void Add(HouseSave s, string food, int n)
        {
            var o = Stock(s); if (o == null || n <= 0) return;
            o[food] = (double)(Math.Max(0, (int)o.Num(food)) + n);
            Version++;
        }
        /// <summary>One eaten: false if there was none.</summary>
        public static bool Use(HouseSave s, string food)
        {
            var o = Stock(s); if (o == null) return false;
            int c = (int)o.Num(food);
            if (c <= 0) return false;
            o[food] = (double)(c - 1);
            Version++;
            return true;
        }
        /// <summary>Bumped whenever a count changes (pictures redrawn only then).</summary>
        public static int Version { get; private set; }
    }
}
