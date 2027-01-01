// The achievements (2026-12-11 redesign): 138 of them, over the whole game as the Unity app has it, each worked out from
// the player's profile (the squishes, the squad, chests, coins, the spin, the level, the four puzzle games' records) and
// the device's records (Achieve: the house, Feed the Squad, Shh! Sleepover, Bubble Scrub, the yard games). A house game
// the games config hides (HouseGames, through Hidden) takes its achievements off the list. Every one can be done in
// the app as it is: the old list's Crib, finishes, growth, Creator, ads, boost, daily-chest and streak goals had nothing
// left that moves them, and are gone. Each has its own badge (BadgeArt, by its key), its group's frame and colour, and a
// tier (bronze .. rainbow) on the steps of a ladder.
using System;
using System.Collections.Generic;
using System.Linq;

namespace SquishSquad.Screens
{
    public sealed class Achievement
    {
        public string Key, Title, Desc, Cat;
        /// <summary>The step of a ladder: 1 bronze, 2 silver, 3 gold, 4 diamond, 5 rainbow; 0: one of a kind (gold).</summary>
        public int Tier;
        /// <summary>The badge's ribbon (a ladder's number: "100", "1K"), or null.</summary>
        public string Label;
        public bool Done;
        public double ProgCur, ProgMax;    // the bar for multi-step goals not done yet (ProgMax 0: none)
        public bool HasProgress => ProgMax > 0;
        public AchCat Group => AchievementList.CatOf(Cat);
    }

    public sealed class AchCat
    {
        public string Id, Name, Color, Frame;
        public AchCat(string id, string name, string color, string frame) { Id = id; Name = name; Color = color; Frame = frame; }
    }

    public static class AchievementList
    {
        /// <summary>The groups, in the list's order: their name, colour and badge frame (BadgeArt.Frame).</summary>
        public static readonly AchCat[] Cats =
        {
            new AchCat("squish", "Stress Squish", "#ff8fb8", "jelly"),
            new AchCat("squad", "My Squad", "#5fd6a6", "hex"),
            new AchCat("treasure", "Treasure", "#ffc83a", "coin"),
            new AchCat("star", "Star Player", "#a98bff", "burst"),
            new AchCat("hop", "Squish Hop", "#5cc4ff", "shield"),
            new AchCat("sort", "Squish Sort", "#45cfc2", "shield"),
            new AchCat("stack", "Squish Stack", "#ff9f45", "shield"),
            new AchCat("sdk", "Squishdoku", "#9a7bff", "shield"),
            new AchCat("sleep", "Shh! Sleepover", "#5b6ad0", "shield"),
            new AchCat("feed", "Feeding Time", "#ff6f61", "shield"),
            new AchCat("scrub", "Bubble Scrub", "#d77be0", "shield"),
            new AchCat("yard", "Yard Games", "#6cc94f", "shield"),
            new AchCat("house", "My House", "#ffad6b", "house"),
        };
        static readonly Dictionary<string, AchCat> ById = Cats.ToDictionary(c => c.Id);
        public static AchCat CatOf(string id) => id != null && ById.TryGetValue(id, out var c) ? c : Cats[0];

        /// <summary>The yard games (House/HouseYard's nine), the score each badge asks for, and its title: the 3-star score
        /// (Creatures/Js/Gen/S_yg_*.cs `stars`); Bounce Dunk and Hoop Climb have no stars (a run goes on till it's missed,
        /// 2 coins a hoop), so a good run's coins.</summary>
        public static readonly (string id, string name, int goal, bool stars, string title)[] Yard =
        {
            ("hoop", "Hoop Shot", 100, true, "Nothing but Net"), ("dunk", "Bounce Dunk", 60, false, "Slam Dunk"),
            ("climb", "Hoop Climb", 40, false, "Sky Hooper"), ("soccer", "Penalty Kick", 700, true, "Top Corner"),
            ("hop", "Hopscotch", 700, true, "Hopscotch Champ"), ("tramp", "Bounce Up", 800, true, "Sky High"),
            ("slide", "Slide & Splash", 950, true, "Cannonball!"), ("corn", "Cornhole", 18, true, "Bag Master"),
            ("pong", "Ping-Pong", 220, true, "Table Tennis Ace"),
        };

        /// <summary>A house game the games config hides (room, game: HouseGames.Hidden; "bedroom" / "sleepover", "kitchen" /
        /// "feed", "backyard" / a yard game's id): its achievements aren't listed. Set by the Unity side; null: none hidden.</summary>
        public static Func<string, string, bool> Hidden;
        static bool Off(string room, string game) { try { return Hidden?.Invoke(room, game) ?? false; } catch (Exception) { return false; } }

        /// <summary>The rooms a visit counts for (the Living Room is where the house opens), their names.</summary>
        public static readonly (string key, string name)[] Rooms =
        {
            ("kitchen", "Kitchen"), ("bathroom", "Bathroom"), ("bedroom", "Bedroom"), ("backyard", "Backyard"),
            ("dance", "Dance Club"), ("movie", "Movie Room"), ("beach", "Beach"),
        };

        /// <summary>The set keys (Roster.Sets) and their badges' titles.</summary>
        static readonly Dictionary<string, (string title, string name)> SetTitles = new Dictionary<string, (string, string)>
        {
            ["snack"] = ("Snack Attack", "Snack"), ["fruit"] = ("Fruit Salad", "Fruit"), ["ocean"] = ("Deep Sea Squad", "Ocean"),
            ["pet"] = ("Pet Parade", "Pet"), ["forest"] = ("Forest Friends", "Forest"), ["sky"] = ("Head in the Clouds", "Sky"),
            ["dream"] = ("Dreamland", "Dream"), ["bakery"] = ("Fresh from the Oven", "Bakery"),
        };

        public static List<Achievement> Compute(IList<Creature> creatures, IDictionary<string, object> profile, AchLocal local = null)
        {
            profile ??= new Dictionary<string, object>();
            local ??= new AchLocal();
            creatures ??= Roster.Counted(profile);
            // (Prof.Owns, its set made once: the watcher runs this whenever something changes)
            var ownedIds = Prof.Owned(profile);
            var col = Prof.Map(Prof.Get(profile, "col"));
            bool Owns(string id) => ownedIds.Contains(id) || Prof.Truthy(Prof.Get(col, id));
            int total = creatures.Count;
            int owned = creatures.Count(c => Owns(c.Id));
            double OwnedOf(string tier) => creatures.Count(c => Roster.TierOf(c.Id) == tier && Owns(c.Id));
            var stats = Prof.Map(Prof.Get(profile, "stats")) ?? new Dictionary<string, object>();
            var flags = Prof.Map(Prof.Get(profile, "achievements")) ?? new Dictionary<string, object>();
            double presses = Prof.Num(Prof.Get(stats, "presses"));
            double holdS = Math.Floor(Prof.Num(Prof.Get(stats, "longestHoldMs")) / 1000);
            var pt = Prof.Map(Prof.Get(stats, "playTime"));
            double pals = pt == null ? 0 : pt.Values.Count(v => Prof.Num(v) > 0);
            double earned = Prof.Num(Prof.Get(profile, "totalEarned"));
            double chests = Prof.Num(Prof.Get(profile, "chestOpens")) + Prof.Num(Prof.Get(profile, "boxOpens"));
            var pulls = Prof.Map(Prof.Get(profile, "tierPulls")) ?? new Dictionary<string, object>();
            double spins = Prof.Num(Prof.Get(profile, "spins"));
            double lv = Progression.Level(profile);
            double passGot = (Prof.Map(Prof.Get(profile, "levelGot")) ?? new Dictionary<string, object>()).Values.Count(Prof.Truthy);
            string[] sets = Roster.Sets ?? new string[0];
            bool SetDone(string k) { var ids = Roster.SetIds(k); return ids.Length > 0 && ids.All(id => Owns(id)); }

            // the puzzle games' records (their saves: hop.*, sort.<theme>.*, stack.*, sdk.*)
            var hop = Game(profile, "hop", null); var sort = Game(profile, "sort", new[] { "fridge", "cupboard" }); var stack = Game(profile, "stack", null); var sdk = Game(profile, "sdk", null);
            double sdkPerfect = (Prof.Map(Prof.At(profile, "sdk.perfect")) ?? new Dictionary<string, object>()).Values.Count(Prof.Truthy);

            int sleepStars = local.SleepStars.Sum();
            var yard = Yard.Where(g => !Off("backyard", g.id)).ToList();
            int yardPlayed = yard.Count(g => local.YardPlays.TryGetValue(g.id, out var n) && n > 0);
            double Yb(string id) => local.YardBest.TryGetValue(id, out var b) ? b : 0;
            double N(string k) => local.N(k);

            var list = new List<(string key, string cat, string title, string desc, int tier, string label, double value, double max)>();
            void A(string cat, string key, string title, string desc, double value, double max = 1, int tier = 0, string label = null) => list.Add((key, cat, title, desc, tier, label, value, max));

            // ---- Squish Time ----
            A("squish", "sq1", "First Squish", "Squish any squishy once", presses, 1, 1, "1");
            A("squish", "sq25", "Warming Up", "Squish 25 times", presses, 25, 1, "25");
            A("squish", "sq100", "Squishy Fingers", "Squish 100 times", presses, 100, 2, "100");
            A("squish", "sq500", "Jelly Juggler", "Squish 500 times", presses, 500, 3, "500");
            A("squish", "sq2500", "Squish Machine", "Squish 2,500 times", presses, 2500, 4, "2.5K");
            A("squish", "sq10k", "Squish Legend", "Squish 10,000 times", presses, 10000, 5, "10K");
            A("squish", "hold3", "Big Hug", "Hold a squish for 3 seconds", holdS, 3, 1, "3s");
            A("squish", "hold10", "Bear Hug", "Hold a squish for 10 seconds", holdS, 10, 3, "10s");
            A("squish", "hold30", "Never Let Go", "Hold a squish for 30 seconds", holdS, 30, 5, "30s");
            A("squish", "speed60", "Speed Squisher", "Tap 60 times in 60 seconds", Prof.Truthy(Prof.Get(flags, "speedTap")) ? 1 : 0);
            A("squish", "pals3", "Making Friends", "Play Stress Squish with 3 different squishies", pals, 3, 2, "3");
            A("squish", "pals10", "Everyone's Pal", "Play Stress Squish with 10 different squishies", pals, 10, 4, "10");

            // ---- My Squad ----
            A("squad", "own5", "Squad of Five", "Own 5 squishies", owned, 5, 1, "5");
            A("squad", "own15", "Growing Gang", "Own 15 squishies", owned, 15, 2, "15");
            // (only while there are more than that to own: with 30 out, owning 30 is "Own all 30")
            if (total > 30) A("squad", "own30", "Big Family", "Own 30 squishies", owned, 30, 3, "30");
            if (total > 60) A("squad", "own60", "Squish Crowd", "Own 60 squishies", owned, 60, 4, "60");
            A("squad", "ownAll", "Collector Supreme", $"Own all {total} squishies", owned, Math.Max(1, total), 5, "ALL");
            A("squad", "rare1", "Rare Find", "Own a Rare squishy", OwnedOf("Rare"));
            A("squad", "epic1", "Epic Pal", "Own an Epic squishy", OwnedOf("Epic"));
            A("squad", "legend1", "Legend Found", "Own a Legendary squishy", OwnedOf("Legendary"));
            A("squad", "legend5", "Legendary Lineup", "Own 5 Legendary squishies", OwnedOf("Legendary"), 5, 4, "5");
            if (Unlocks.Rainbow) A("squad", "rainbow1", "Over the Rainbow", "Own a Rainbow squishy (a set's reward)", OwnedOf("Set reward"));
            if (Unlocks.Rainbow) A("squad", "rainbow3", "Rainbow Royalty", "Own 3 Rainbow squishies", OwnedOf("Set reward"), 3, 5, "3");
            foreach (var k in sets)
            {
                var (title, name) = SetTitles.TryGetValue(k, out var t) ? t : (char.ToUpperInvariant(k[0]) + k.Substring(1) + " Set", k);
                var ids = Roster.SetIds(k);
                A("squad", "set_" + k, title, $"Collect the whole {name} set ({ids.Length} squishies)", ids.Count(id => Owns(id)), Math.Max(1, ids.Length));
            }
            A("squad", "setsAll", "Master Collector", "Complete every set", sets.Count(SetDone), Math.Max(1, sets.Length), 5, "ALL");

            // ---- Treasure ----
            A("treasure", "chest1", "Peek Inside", "Open your first chest", chests, 1, 1, "1");
            A("treasure", "chest10", "Unboxing Pro", "Open 10 chests", chests, 10, 2, "10");
            A("treasure", "chest50", "Mystery Master", "Open 50 chests", chests, 50, 3, "50");
            A("treasure", "chest200", "Treasure Tycoon", "Open 200 chests", chests, 200, 5, "200");
            A("treasure", "pullEpic", "Epic Luck", "Pull an Epic squishy from a chest", Prof.Num(Prof.Get(pulls, "Epic")));
            A("treasure", "pullLegend", "Legendary Pull", "Pull a Legendary squishy from a chest", Prof.Num(Prof.Get(pulls, "Legendary")));
            if (Unlocks.Rainbow) A("treasure", "pullRainbow", "Rainbow Pull", "Get a Rainbow squishy from a chest", Prof.Num(Prof.Get(pulls, "Set reward")));
            A("treasure", "coins1k", "Coin Sprout", "Earn 1,000 coins in total", earned, 1000, 1, "1K");
            A("treasure", "coins10k", "Pocket Change", "Earn 10,000 coins in total", earned, 10000, 2, "10K");
            A("treasure", "coins100k", "Gold Rush", "Earn 100,000 coins in total", earned, 100000, 3, "100K");
            A("treasure", "coins1m", "Coin Mountain", "Earn 1,000,000 coins in total", earned, 1000000, 5, "1M");
            A("treasure", "spin1", "Lucky Spin", "Spin the Daily Spin", spins, 1, 1, "1");
            A("treasure", "spin10", "Wheel Whiz", "Spin the Daily Spin 10 times", spins, 10, 2, "10");
            A("treasure", "spin30", "Spin Doctor", "Spin the Daily Spin 30 times", spins, 30, 4, "30");
            A("treasure", "jackpot", "Jackpot!", "Win the 50 gems JACKPOT on the Daily Spin", Prof.Truthy(Prof.Get(profile, "wheelJackpot")) ? 1 : 0);

            // ---- Star Player ----
            A("star", "lv5", "Rising Star", "Reach level 5", lv, 5, 1, "LV5");
            A("star", "lv10", "Shooting Star", "Reach level 10", lv, 10, 2, "LV10");
            A("star", "lv20", "Star Climber", "Reach level 20", lv, 20, 3, "LV20");
            A("star", "lv30", "Superstar", "Reach level 30 and open the Beach", lv, 30, 4, "LV30");
            A("star", "lv50", "Squish Galaxy", "Reach level 50", lv, 50, 5, "LV50");
            A("star", "pass1", "First Prize", "Claim a Level Pass reward", passGot);
            A("star", "pass20", "Pass Master", "Claim 20 Level Pass rewards", passGot, 20, 4, "20");

            // ---- Squish Hop (100 levels) ----
            A("hop", "hop1", "First Hop", "Clear level 1 of Squish Hop", hop.done, 1, 1, "1");
            A("hop", "hop10", "Cushion Crosser", "Clear 10 Squish Hop levels", hop.done, 10, 2, "10");
            A("hop", "hop50", "Hop Hero", "Clear 50 Squish Hop levels", hop.done, 50, 3, "50");
            A("hop", "hop100", "Hop Champion", "Clear all 100 Squish Hop levels", hop.done, 100, 5, "100");
            A("hop", "hopStars", "Triple Star Hopper", "Get 3 stars on 25 Squish Hop levels", hop.three, 25, 4, "25");
            A("hop", "hopBlitz", "Blitz Bunny", "Clear 10 boards in one Squish Hop Blitz", hop.blitz, 10);

            // ---- Squish Sort (50 levels) ----
            A("sort", "sort1", "Fridge Fresh", "Clear level 1 of Squish Sort", sort.done, 1, 1, "1");
            A("sort", "sort10", "Shelf Sorter", "Clear 10 Squish Sort levels", sort.done, 10, 2, "10");
            A("sort", "sort25", "Memory Master", "Clear 25 Squish Sort levels", sort.done, 25, 3, "25");
            A("sort", "sort50", "Fridge Legend", "Clear all 50 Squish Sort levels", sort.done, 50, 5, "50");
            A("sort", "sortStars", "Picture Perfect", "Get 3 stars on 15 Squish Sort levels", sort.three, 15, 4, "15");
            A("sort", "sortBlitz", "Speed Stocker", "Clear 10 rounds in one Squish Sort Blitz", sort.blitz, 10);

            // ---- Squish Stack (50 levels) ----
            A("stack", "stack1", "First Stack", "Clear level 1 of Squish Stack", stack.done, 1, 1, "1");
            A("stack", "stack10", "Tower Builder", "Clear 10 Squish Stack levels", stack.done, 10, 2, "10");
            A("stack", "stack25", "Balancing Act", "Clear 25 Squish Stack levels", stack.done, 25, 3, "25");
            A("stack", "stack50", "Stack Master", "Clear all 50 Squish Stack levels", stack.done, 50, 5, "50");
            A("stack", "stackStars", "Perfect Moves", "Get 3 stars on 15 Squish Stack levels", stack.three, 15, 4, "15");
            A("stack", "stackBlitz", "Stack Attack", "Clear 10 rounds in one Squish Stack Blitz", stack.blitz, 10);

            // ---- Squishdoku (600 levels) ----
            A("sdk", "sdk1", "First Solve", "Solve your first Squishdoku", sdk.done, 1, 1, "1");
            A("sdk", "sdk25", "Puzzle Pal", "Solve 25 Squishdoku puzzles", sdk.done, 25, 2, "25");
            A("sdk", "sdk100", "Grid Genius", "Solve 100 Squishdoku puzzles", sdk.done, 100, 3, "100");
            A("sdk", "sdk300", "Logic Legend", "Solve 300 Squishdoku puzzles", sdk.done, 300, 4, "300");
            A("sdk", "sdk600", "Squishdoku Sage", "Solve all 600 Squishdoku puzzles", sdk.done, 600, 5, "600");
            A("sdk", "sdkPerfect10", "Flawless", "Solve 10 Squishdoku puzzles PERFECT (no mistakes)", sdkPerfect, 10, 2, "10");
            A("sdk", "sdkPerfect100", "Perfectionist", "Solve 100 Squishdoku puzzles PERFECT", sdkPerfect, 100, 4, "100");
            A("sdk", "sdkBlitz", "Brain Blitz", "Solve 10 boards in one Squishdoku Blitz", sdk.blitz, 10);

            // ---- Shh! Sleepover (Easy, Medium, Hard: up to 3 stars each; Blitz: the ten nights back to back) ----
            if (!Off("bedroom", "sleepover"))
            {
                A("sleep", "sleepBed", "Sleepover Ready", "Buy a bed and open Shh! Sleepover", N("house.bed"));
                A("sleep", "sleep1", "Lights Out", "Win your first star in Shh! Sleepover", sleepStars, 1, 1, "1");
                A("sleep", "sleepHard", "Pillow Riot", "Win a star on a HARD night", local.SleepStars[2]);
                A("sleep", "sleepStars", "Mama Never Knew", "Win all 9 stars: 3 on Easy, Medium and Hard", sleepStars, 9, 5, "9");
                A("sleep", "sleepPerfect", "Master of Hiding", "Hide PERFECT 50 times when Mama Paws peeks", N("sleep.perfect"), 50, 4, "50");
                A("sleep", "sleepBlitz", "Night Owl", "Reach night 5 in a Blitz run", local.SleepNight, 5, 2, "5");
                A("sleep", "sleepBlitz10", "Till Sunrise", "Get through all 10 nights in one Blitz run", Math.Max(0, local.SleepNight - 1), 10, 4, "10");
            }

            // ---- Feeding Time (the kitchen's Feed the Squad) ----
            if (!Off("kitchen", "feed"))
            {
                A("feed", "feed1", "First Bite", "Feed a squishy in the kitchen", N("feed.meals"), 1, 1, "1");
                A("feed", "feed50", "Snack Pal", "Feed your squad 50 times", N("feed.meals"), 50, 2, "50");
                A("feed", "feed250", "Gourmet", "Feed your squad 250 times", N("feed.meals"), 250, 4, "250");
                A("feed", "feedFav", "Favourite Food!", "Find a squishy's favourite food", N("feed.fav"));
                A("feed", "feedFull", "Full Tummy", "Fill a squishy's tummy meter to the top", N("feed.full"));
            }

            // ---- Bubble Scrub (the bathroom's game) ----
            A("scrub", "scrub1", "Rub-a-Dub-Dub", "Give your first Bubble Scrub bath", local.Baths, 1, 1, "1");
            A("scrub", "scrub10", "Bubble Buddy", "Give 10 Bubble Scrub baths", local.Baths, 10, 2, "10");
            A("scrub", "scrub50", "Spa Master", "Give 50 Bubble Scrub baths", local.Baths, 50, 4, "50");
            A("scrub", "scrubFive", "Tub Party", "Bathe 5 squishies in one Bubble Scrub", N("scrub.most"), 5);
            A("scrub", "scrubSquad", "Spotless Squad", "Give 10 different squishies a Bubble Scrub bath", local.BathSquad, 10, 3, "10");

            // ---- Yard Games ----
            foreach (var g in yard)
                A("yard", "y_" + g.id, g.title, g.stars ? $"Score {g.goal:#,0} in {g.name} (3 stars)" : $"Score {g.goal:#,0} in one {g.name} run", Yb(g.id), g.goal);
            if (yard.Count > 0)
            {
                string n = yard.Count.ToString(System.Globalization.CultureInfo.InvariantCulture);
                A("yard", "yardAll", "Yard Explorer", $"Play all {n} yard games", yardPlayed, yard.Count, 3, n);
                A("yard", "yardToys", "Backyard Arcade", $"Unlock all {n} yard games (buy their toys)", N("house.yardgames"), yard.Count, 4, n);
            }

            // ---- My House ----
            string[] roomTitles = { "Snack Shack", "Rubber Ducky", "Pajama Party", "Fresh Air", "Disco Fever", "Lights, Camera!", "Beach Day" };
            for (int i = 0; i < Rooms.Length; i++)
                A("house", "v_" + Rooms[i].key, roomTitles[i], $"Visit the {Rooms[i].name} in MY HOUSE", N("house.visit." + Rooms[i].key));
            A("house", "buy1", "First Makeover", "Buy something from the Catalog", N("house.buys"), 1, 1, "1");
            A("house", "buy10", "Home Decorator", "Buy 10 things from the Catalog", N("house.buys"), 10, 2, "10");
            A("house", "buy50", "Interior Designer", "Buy 50 things from the Catalog", N("house.buys"), 50, 3, "50");
            A("house", "buy150", "Dream House", "Buy 150 things from the Catalog", N("house.buys"), 150, 5, "150");
            A("house", "buyLegend", "Fancy Pants", "Buy a Legendary piece from the Catalog", N("house.bought.legend"));
            A("house", "buyRooms", "Every Room Styled", "Buy something for all 8 rooms", HouseRooms.Count(rk => N("house.bought." + rk) > 0), 8, 4, "8");
            A("house", "reno1", "Fresh Paint", "Put up a new wall, floor or ceiling in RENOVATE", N("house.reno"), 1, 1, "1");
            A("house", "reno25", "Renovation Pro", "Put up 25 new walls, floors or ceilings", N("house.reno"), 25, 4, "25");
            A("house", "bath", "Squeaky Clean", "Give your friends 10 baths, showers or washes", N("house.bath"), 10, 2, "10");
            A("house", "nap", "Nap Champion", "Send your friends for 10 naps", N("house.nap"), 10, 2, "10");
            A("house", "cook", "Little Chef", "Cook 10 times on a stove or grill", N("house.cook"), 10, 2, "10");
            A("house", "dance", "Groove Machine", "Dance or perform 10 times", N("house.dance"), 10, 2, "10");
            A("house", "movie", "Movie Night", "Watch a whole movie in the Movie Room", N("house.movie"));
            A("house", "tv", "Channel Surfer", "Switch a TV on 10 times", N("house.tv"), 10, 1, "10");
            A("house", "vac", "Robo Helper", "Send the Robo-Vac to clean", N("house.vac"));
            A("house", "kick", "Goooal!", "Kick a ball or a toy 25 times", N("house.kick"), 25, 2, "25");
            A("house", "shell", "Shell Seeker", "Pick up 25 shells on the Beach", N("house.shell"), 25, 3, "25");
            A("house", "fish", "Gone Fishing", "Catch a fish off the Beach's pier", N("house.fish"));
            A("house", "surf", "Surf's Up", "Ride a wave on a surfboard", N("house.surf"));
            A("house", "water", "Green Thumb", "Water the plants 10 times", N("house.water"), 10, 2, "10");
            A("house", "dj", "Turn It Up", "Switch the speakers on", N("house.dj"));
            A("house", "game", "Game Night", "Play 5 games with friends in the house (pinball, board games...)", N("house.game"), 5, 2, "5");
            A("house", "happy", "Happy Squad", "Get every friend in the house to full needs (all 3 over 90)", N("house.happy"));

            return list.Select(a =>
            {
                bool done = a.value >= a.max;
                return new Achievement
                {
                    Key = a.key, Cat = a.cat, Title = a.title, Desc = a.desc, Tier = a.tier, Label = a.label,
                    Done = done,
                    ProgCur = !done && a.max > 1 ? Math.Max(0, Math.Min(a.max, a.value)) : 0,
                    ProgMax = !done && a.max > 1 ? a.max : 0,
                };
            }).ToList();
        }

        /// <summary>The house's rooms by key (HouseSave's: the Catalog's rows' rooms mapped).</summary>
        public static readonly string[] HouseRooms = { "living", "kitchen", "bathroom", "bedroom", "backyard", "dance", "movie", "beach" };

        /// <summary>A puzzle game's record: levels cleared (a best of 1+ stars), those with 3, its best Blitz (`themes`:
        /// Squish Sort's per-theme records, all counted).</summary>
        static (double done, double three, double blitz) Game(IDictionary<string, object> profile, string game, string[] themes)
        {
            var rec = Prof.Map(Prof.Get(profile, game));
            if (rec == null) return (0, 0, 0);
            double done = 0, three = 0;
            void Count(IDictionary<string, object> best)
            {
                if (best == null) return;
                foreach (var v in best.Values) { double s = Prof.Num(v); if (s >= 1) done++; if (s >= 3) three++; }
            }
            if (themes == null) Count(Prof.Map(Prof.Get(rec, "best")));
            else foreach (var t in themes) Count(Prof.Map(Prof.Get(Prof.Map(Prof.Get(rec, t)), "best")));
            return (done, three, Prof.Num(Prof.At(rec, "blitz.top")));
        }
    }
}
