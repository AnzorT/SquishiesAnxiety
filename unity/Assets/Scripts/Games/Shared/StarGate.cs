// The stars that open a game's next room (the user, 2026-12-12: "i want them to be a required field in order to
// progress to the next room with the next levels"; Squishdoku's chapters, Squish Sort's kitchens, Squish Hop's rooms).
// One rule for every game: a room opens with two of every three stars of the levels before it (2 a level), counted
// over the whole game. The first room is always open. A player already past a gate (an older save) keeps playing: only
// the level they're on now can be held at a gate (LevelMap.Gated).
//   LevelMap.SetGates(StarGate.ByRooms(...), stars)   the map: the room's first level locked with a padlock and the
//                                                      stars still wanted over it; a tap on it shakes it, OnGated tells
//                                                      the game (its toast / card)
//   StarGate.Holds(lv, ...)                           a game's NEXT button / level start: whether lv waits for stars
using System;

namespace SquishSquad.Games.Shared
{
    public static class StarGate
    {
        /// <summary>Stars a level counts toward a gate: up to 3 (a perfect clear).</summary>
        public const int PerLevel = 3;
        /// <summary>The share of those a gate asks for: 2 of every 3.</summary>
        public const int Ask = 2;

        /// <summary>Stars needed to open a room whose first level is `first` (1-based): 2 for each level before it.</summary>
        public static int Needed(int first) => first <= 1 ? 0 : Ask * (first - 1);

        /// <summary>A gate per room: for level lv (1-based) the stars its room asks for if lv is a room's first level (and
        /// not the game's first room), else 0. `roomOf`: the room of level index i (0-based), as LevelMap's roomOf.</summary>
        public static Func<int, int> ByRooms(Func<int, string> roomOf, int count)
        {
            var need = new int[count + 1];
            for (int i = 1; i < count; i++)
                if (roomOf(i) != roomOf(i - 1)) need[i + 1] = Needed(i + 1);
            return lv => lv >= 1 && lv <= count ? need[lv] : 0;
        }

        /// <summary>A gate at each listed first level (1-based), e.g. a game whose rooms are bands of the level list.</summary>
        public static Func<int, int> AtLevels(int count, params int[] firsts)
        {
            var need = new int[count + 1];
            foreach (var f in firsts) if (f > 1 && f <= count) need[f] = Needed(f);
            return lv => lv >= 1 && lv <= count ? need[lv] : 0;
        }

        /// <summary>Whether level lv waits for stars: it's the player's next level (`cur`), it opens a room, and the player
        /// has fewer stars than it asks (`have`: every level's best, summed).</summary>
        public static bool Holds(int lv, int cur, int have, Func<int, int> gateAt) =>
            gateAt != null && lv == cur && gateAt(lv) > have && !DevTools.AllLevels;   // (Developer mode's All levels open: no gates)

        /// <summary>The words for a held level (a toast or a card's line).</summary>
        public static string Message(int need, int have) =>
            $"Collect {need - have} more ★ to open the next room ({have}/{need})";
    }
}
