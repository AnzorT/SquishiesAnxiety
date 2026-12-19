// Stress Squish's anger (2026-12-19, the user: "when he is angry he should turn red, and cut the coins earned by 25%, then
// 35%, then 50%, then 100%, then a cool animation where he kicks us out back to the game park + 5 minutes cooldown with an
// explanation that we made him really angry"). SquishTime (2D) counts the times he's angry on a visit and takes back that
// share of the coins earned there; the time after the last cut he kicks the player out and Stress Squish rests for
// CooldownMs, kept on the device (PlayerPrefs), with whose anger it was; SquishPick says why and how long is left.
using System;
using UnityEngine;

namespace SquishSquad.Games.Squish
{
    public static class SquishAnger
    {
        /// <summary>The share of the visit's coins each anger takes back, in turn; the next anger kicks the player out.</summary>
        public static readonly double[] Cuts = { 0.25, 0.35, 0.50, 1.0 };
        public const double CooldownMs = 5 * 60 * 1000;
        const string UntilKey = "squish.angry.until", WhoKey = "squish.angry.who";

        static double NowMs => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        /// <summary>Kicked out now by `who` (a creature key): Stress Squish rests for CooldownMs.</summary>
        public static void Start(string who)
        {
            PlayerPrefs.SetString(UntilKey, (NowMs + CooldownMs).ToString("R", System.Globalization.CultureInfo.InvariantCulture));
            PlayerPrefs.SetString(WhoKey, who ?? "");
            PlayerPrefs.Save();
        }

        /// <summary>The rest's time left (ms; 0: none). A clock set back more than the rest itself ends it.</summary>
        public static double LeftMs
        {
            get
            {
                if (!double.TryParse(PlayerPrefs.GetString(UntilKey, ""), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var until)) return 0;
                double left = until - NowMs;
                return left > 0 && left <= CooldownMs ? left : 0;
            }
        }

        /// <summary>Whose anger it was (a creature key; "" if unknown).</summary>
        public static string Who => PlayerPrefs.GetString(WhoKey, "");

        /// <summary>m:ss of `ms`, rounded up.</summary>
        public static string Clock(double ms)
        {
            int s = (int)Math.Ceiling(Math.Max(0, ms) / 1000);
            return (s / 60) + ":" + (s % 60).ToString("00", System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
