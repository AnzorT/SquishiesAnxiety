// Dance Machine's rewards (2026-12-11; the sketch has none, so the house's style, as Air Hockey's HockeyRewards).
// SOLO, by the chart and the stars (MachineGame.Stars: the accuracy of your notes), harder charts paying more:
//   coins  EASY 0 / 5 / 8 / 12    MEDIUM 0 / 10 / 15 / 20    HARD 0 / 18 / 26 / 35     (0-3 stars)
//   XP     EASY 0 / 8 / 12 / 16   MEDIUM 0 / 15 / 22 / 30    HARD 0 / 25 / 36 / 50
// 1 VS 1, by the rival's rung (MachineRivals: Mittens, Bao, Peachy, Ribbit, Tutti):
//   a win  coins 15 / 20 / 28 / 38 / 50, XP 12 / 18 / 25 / 35 / 50;  a draw half of it;  a loss 5 coins, 5 XP.
// And fun (the house's 'f' need) +10 / +30 / +55 / +75 x 1.15 by 0-3 stars to each owned squishy at the club: your dancer,
// the rival, the crowd (1 VS 1: a win counts as 3 stars, a draw 2, a loss 1).
// A song left from the pause card gives nothing. The numbers are the owner's to change. Pure C#.
using System;
using System.Collections.Generic;

namespace SquishSquad.Games.Club.Machine
{
    public static class MachineRewards
    {
        public const double FunMax = 100;
        static int Stars(int s) => Math.Max(0, Math.Min(3, s));
        static int Chart(int c) => Math.Max(0, Math.Min(2, c));
        static int Tier(int t) => Math.Max(0, Math.Min(MachineRivals.Count - 1, t));

        public static readonly int[][] SoloCoins = { new[] { 0, 5, 8, 12 }, new[] { 0, 10, 15, 20 }, new[] { 0, 18, 26, 35 } };
        public static readonly int[][] SoloXp = { new[] { 0, 8, 12, 16 }, new[] { 0, 15, 22, 30 }, new[] { 0, 25, 36, 50 } };
        public static readonly int[] WinCoins = { 15, 20, 28, 38, 50 }, WinXp = { 12, 18, 25, 35, 50 };
        public const int LossCoins = 5, LossXp = 5;

        public static int Coins(int chart, int stars) => SoloCoins[Chart(chart)][Stars(stars)];
        public static int Xp(int chart, int stars) => SoloXp[Chart(chart)][Stars(stars)];
        /// <summary>The most a chart pays (three stars): the difficulty buttons show it.</summary>
        public static int MaxCoins(int chart) => SoloCoins[Chart(chart)][3];
        public static int MaxXp(int chart) => SoloXp[Chart(chart)][3];

        /// <summary>1 VS 1's coins / XP: `outcome` 1 a win, 0 a draw, -1 a loss.</summary>
        public static int VsCoins(int tier, int outcome) => outcome > 0 ? WinCoins[Tier(tier)] : outcome == 0 ? (WinCoins[Tier(tier)] + 1) / 2 : LossCoins;
        public static int VsXp(int tier, int outcome) => outcome > 0 ? WinXp[Tier(tier)] : outcome == 0 ? (WinXp[Tier(tier)] + 1) / 2 : LossXp;
        public static int VsStars(int outcome) => outcome > 0 ? 3 : outcome == 0 ? 2 : 1;

        /// <summary>The fun a finished song gives each one at the club (0..100), by its stars.</summary>
        public static double FunGain(int stars) => Math.Min(FunMax, Math.Round(FunByStars[Stars(stars)] * Boost, MidpointRounding.AwayFromZero));
        public static readonly int[] FunByStars = { 10, 30, 55, 75 };
        public const double Boost = 1.15;

        /// <summary>Who at the club is the player's (the squad's keys): the dancer, the rival, the crowd, once each.</summary>
        public static List<string> AtClub(string dancer, string rival, IEnumerable<string> squad)
        {
            var own = new HashSet<string>(squad ?? Array.Empty<string>());
            var l = new List<string>();
            if (dancer != null && own.Contains(dancer)) l.Add(dancer);
            if (rival != null && own.Contains(rival) && !l.Contains(rival)) l.Add(rival);
            foreach (var c in MachineArt.Crowd) if (own.Contains(c.Key) && !l.Contains(c.Key)) l.Add(c.Key);
            return l;
        }
    }
}
