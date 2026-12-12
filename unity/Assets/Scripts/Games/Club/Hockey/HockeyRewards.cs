// Air Hockey's rewards (2026-12-11; the sketch has none, so the house's style: Shh! Sleepover's MEDIUM night, SleepRewards).
// A finished match's stars (a win by 1-2 one, by 3-4 two, by 5 or more three; a loss none) give coins 0 / 10 / 15 / 20.
// The rival, when it's the player's own, is told to the house (it played: hungrier and sleepier).
// A match left from the pause card gives nothing. The numbers are the owner's to change. Pure C#.
using System;
using System.Collections.Generic;

namespace SquishSquad.Games.Club.Hockey
{
    public static class HockeyRewards
    {
        static int Stars(int s) => Math.Max(0, Math.Min(3, s));

        /// <summary>A finished match's coins, by its stars.</summary>
        public static int Coins(int stars) => CoinsByStars[Stars(stars)];
        // (SleepRewards' MEDIUM: NightCoinBase[1] x CoinStarFactor)
        public static readonly int[] CoinsByStars = { 0, 10, 15, 20 };

        /// <summary>Who played the match and is the player's (the squad's keys): the rival, when it's one of them.</summary>
        public static List<string> Played(string rival, IEnumerable<string> squad)
        {
            var l = new List<string>();
            if (rival != null && new HashSet<string>(squad ?? Array.Empty<string>()).Contains(rival)) l.Add(rival);
            return l;
        }
    }
}
