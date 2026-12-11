// Air Hockey's rewards (2026-12-11; the sketch has none, so the house's style: Shh! Sleepover's MEDIUM night, SleepRewards).
// A finished match's stars (a win by 1-2 one, by 3-4 two, by 5 or more three; a loss none) give:
//   - fun (the house's 'f' need) +10 / +30 / +55 / +75 x 1.15 by 0-3 stars to each owned squishy that was at the table:
//     the rival and the six fans cheering behind it (only those in the squad the house passed in);
//   - coins 0 / 10 / 15 / 20 by 0-3 stars.
// A match left from the pause card gives nothing. The numbers are the owner's to change. Pure C#.
using System;
using System.Collections.Generic;

namespace SquishSquad.Games.Club.Hockey
{
    public static class HockeyRewards
    {
        public const double FunMax = 100;
        static int Stars(int s) => Math.Max(0, Math.Min(3, s));

        /// <summary>The fun a finished match gives each one at the table (0..100), by its stars.</summary>
        public static double FunGain(int stars) => Math.Min(FunMax, Math.Round(FunByStars[Stars(stars)] * Boost, MidpointRounding.AwayFromZero));
        /// <summary>A finished match's coins, by its stars.</summary>
        public static int Coins(int stars) => CoinsByStars[Stars(stars)];
        // (SleepRewards' MEDIUM: EnergyByStars x EnergyBoost[1], NightCoinBase[1] x CoinStarFactor)
        public static readonly int[] FunByStars = { 10, 30, 55, 75 }, CoinsByStars = { 0, 10, 15, 20 };
        public const double Boost = 1.15;

        /// <summary>Who at the table is the player's (the squad's keys): the rival, then the fans, in order, once each.</summary>
        public static List<string> AtTable(string rival, IEnumerable<string> squad)
        {
            var own = new HashSet<string>(squad ?? Array.Empty<string>());
            var l = new List<string>();
            if (rival != null && own.Contains(rival)) l.Add(rival);
            foreach (var f in HockeyArt.CREW) if (own.Contains(f.K) && !l.Contains(f.K)) l.Add(f.K);
            return l;
        }
    }
}
