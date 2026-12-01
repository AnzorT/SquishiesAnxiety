// Shh! Sleepover's rewards (2026-12-01, a first tuning: the numbers are the user's to change). A finished REGULAR level
// puts the squad to bed: each squishy that played gets energy back (the house's 'e' need) by the stars; a BLITZ run pays
// coins by its score. Pure C#.
using System;

namespace SquishSquad.Games.Sleep
{
    public static class SleepRewards
    {
        /// <summary>Energy back for each squishy that played a regular level, by its stars (0..3).</summary>
        public static readonly int[] EnergyByStars = { 10, 35, 60, 100 };
        public const double EnergyMax = 100;
        /// <summary>Blitz: a coin for every CoinPer points, at most CoinMax, at least CoinMin for any score over 0.</summary>
        public const int CoinPer = 20, CoinMax = 500, CoinMin = 5;

        /// <summary>How much energy a regular level gives back (0..100) for its stars.</summary>
        public static double EnergyGain(int stars) => EnergyByStars[Math.Max(0, Math.Min(3, stars))];
        /// <summary>A squishy's energy after a regular level: `energy` plus the gain, at most 100.</summary>
        public static double EnergyAfter(double energy, int stars) => Math.Min(EnergyMax, Math.Max(0, double.IsNaN(energy) ? 0 : energy) + EnergyGain(stars));
        /// <summary>A Blitz run's coins for its score.</summary>
        public static int Coins(int score) => score <= 0 ? 0 : Math.Max(CoinMin, Math.Min(CoinMax, score / CoinPer));
    }
}
