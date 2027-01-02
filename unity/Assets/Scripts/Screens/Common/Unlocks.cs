// What opens at which level: the one table every screen reads (2027-01-01, the user: "please lock features ... i dont wanna
// unlock things immediately", the levels agreed one by one). The Game Park's cards (Menu/ParkCarousel), Blitz (ModeHub,
// SdHub), the house's rooms and the yard's and club's toys (House/HouseData.Load puts these levels on the exported rooms
// and catalog rows), the map's labels, the Shop, the daily things, the HUD. The level road's cards (levelpass.json `rows`)
// say the same: tools/unity/levelup-test `check` holds them to this. Plain C#.
using System;
using System.Collections.Generic;

namespace SquishSquad.Screens
{
    public static class Unlocks
    {
        /// <summary>Never by a level: a place that's coming later ("Coming soon").</summary>
        public const int Soon = 999;

        public const int House = 2, Spin = 2, AdChest = 2;
        /// <summary>Ads and their buttons (Ui/AdHook.Hidden).</summary>
        public const int Ads = 2;
        public const int Jar = 4, Streak = 4, Offers = 6;
        public const int Daily = 5, Gather = 5, Blitz = 9;

        /// <summary>The Game Park's games.</summary>
        public static readonly IReadOnlyDictionary<string, int> Park = new Dictionary<string, int>
        {
            ["squish"] = 1, ["sort"] = 2, ["stack"] = 2, ["hug"] = 2, ["squishdoku"] = 4, ["hop"] = 6, ["guess"] = 8,
            ["seesaw"] = 10, ["lift"] = 12, ["squeeze"] = 14,
        };
        /// <summary>The house's rooms.</summary>
        public static readonly IReadOnlyDictionary<string, int> Rooms = new Dictionary<string, int>
        {
            ["living"] = 1, ["kitchen"] = 3, ["bathroom"] = 5, ["bedroom"] = 7, ["backyard"] = 11, ["movie"] = 20, ["dance"] = 30, ["beach"] = Soon,
        };
        /// <summary>The yard's games: the level their toys can be bought at.</summary>
        public static readonly IReadOnlyDictionary<string, int> Yard = new Dictionary<string, int>
        {
            ["hop"] = 11, ["tramp"] = 11, ["corn"] = 13, ["slide"] = 13, ["dunk"] = 16, ["climb"] = 16, ["pong"] = 17, ["soccer"] = 23, ["hoop"] = 23,
        };
        /// <summary>The Dance Club's games: the level their pieces can be bought at.</summary>
        public static readonly IReadOnlyDictionary<string, int> Club = new Dictionary<string, int>
        {
            ["hockey"] = 30, ["machine"] = 30, ["beat"] = 31,
        };

        static int Of(IReadOnlyDictionary<string, int> t, string id) => id != null && t.TryGetValue(id, out int l) ? l : 1;
        /// <summary>Whether a Rainbow squishy can be had (the user, 2027-01-01: not till every character is in the game): off,
        /// the Shop and the achievements don't speak of them.</summary>
        public static bool Rainbow = false;

        public static int ParkLevel(string id) => Of(Park, id);
        public static int RoomLevel(string id) => Of(Rooms, id);
        public static int YardLevel(string id) => Of(Yard, id);
        public static int ClubLevel(string id) => Of(Club, id);

        /// <summary>The signed-in player's level (the app sets it: MenuScreen); nobody signed in, a test: everything open.</summary>
        public static Func<int> Level = () => Soon - 1;
        public static bool Open(int level) => Level() >= level;

        /// <summary>What a locked place's label says: "Lv 7", or "Coming soon".</summary>
        public static string Label(int level) => level >= Soon ? "Coming soon" : "Lv " + level.ToString(System.Globalization.CultureInfo.InvariantCulture);
        /// <summary>What a tap on it says: "The Bedroom opens at level 7", or "The Beach is coming soon".</summary>
        public static string Words(string name, int level, bool many = false) => level >= Soon ? name + (many ? " are" : " is") + " coming soon"
            : name + (many ? " open" : " opens") + " at level " + level.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }
}
