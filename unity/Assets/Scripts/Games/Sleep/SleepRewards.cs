// Shh! Sleepover's rewards (2026-12-01, a first tuning: the numbers are the user's to change). A finished REGULAR night
// puts the squad to bed: each squishy that played gets energy back (the house's 'e' need) by the stars, a little more
// the harder the difficulty (2026-12-02, the user: "each difficulty gives a little more extra boost to the sleep meter");
// on MEDIUM and HARD the night pays coins too, by the stars (the user: only medium and hard reward coins; the stars'
// factors are the other games': Squish Hop's and Squishdoku's 0 / 1 / 1.5 / 2). A BLITZ run pays coins by its score
// (2026-12-03, the run through the nights: a night's full bar is 1000 points, so about 20 coins a night passed, a
// medium night's three stars).
// Pure C#.
using System;

namespace SquishSquad.Games.Sleep
{
    public static class SleepRewards
    {
        /// <summary>Energy back for each squishy that played a regular night, by its stars (0..3), on EASY.</summary>
        public static readonly int[] EnergyByStars = { 10, 30, 55, 75 };
        /// <summary>The difficulty's extra boost on that (by SleepDiff): easy x1, medium x1.15, hard x1.3.</summary>
        public static readonly double[] EnergyBoost = { 1, 1.15, 1.3 };
        public const double EnergyMax = 100;
        /// <summary>A regular night's coins at 1 star (by SleepDiff: easy none), times the stars' factor.</summary>
        public static readonly int[] NightCoinBase = { 0, 10, 15 };
        public static readonly double[] CoinStarFactor = { 0, 1, 1.5, 2 };
        /// <summary>Blitz: a coin for every CoinPer points, at most CoinMax, at least CoinMin for any score over 0.</summary>
        public const int CoinPer = 50, CoinMax = 500, CoinMin = 5;

        static int Stars(int stars) => Math.Max(0, Math.Min(3, stars));
        static int Diff(SleepDiff d) => Math.Max(0, Math.Min(2, (int)d));

        /// <summary>How much energy a regular night gives back (0..100) for its stars at this difficulty.</summary>
        public static double EnergyGain(int stars, SleepDiff d) =>
            Math.Min(EnergyMax, Math.Round(EnergyByStars[Stars(stars)] * EnergyBoost[Diff(d)], MidpointRounding.AwayFromZero));
        /// <summary>A squishy's energy after a regular night: `energy` plus the gain, at most 100.</summary>
        public static double EnergyAfter(double energy, int stars, SleepDiff d) => Math.Min(EnergyMax, Math.Max(0, double.IsNaN(energy) ? 0 : energy) + EnergyGain(stars, d));
        /// <summary>A regular night's coins for its stars at this difficulty (easy, or no stars: 0).</summary>
        public static int NightCoins(int stars, SleepDiff d) =>
            (int)Math.Round(NightCoinBase[Diff(d)] * CoinStarFactor[Stars(stars)], MidpointRounding.AwayFromZero);
        /// <summary>A Blitz run's coins for its score.</summary>
        public static int Coins(int score) => score <= 0 ? 0 : Math.Max(CoinMin, Math.Min(CoinMax, score / CoinPer));
    }
}
