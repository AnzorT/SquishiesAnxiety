// The Shop's gem jar (2026-12-19, the user: "gem jar holds max 500 gems, gems are added each time a minigame is
// completed, show the jar filling from the previous amount"). The jar holds the profile's `jarFill` gems, up to Max;
// every game finished adds PerGame (Played: a puzzle level won, a park quick game's run ended, a Stress Squish visit
// that earned coins, a house game played). Breaking it (the jar offer, real money: functions/purchases.js) pays what's
// in it and empties it (jarFill 0). functions/squad.js jarGems reads it the same way.
// Before, it filled with a gem per 25 coins earned since it was last broken (totalEarned − jarBase, up to 1500): a
// profile without jarFill still reads that way (now up to Max), and the first game finished carries it over.
// No UnityEngine here.
using System;
using System.Collections.Generic;

namespace SquishSquad.Backend
{
    public static class GemJar
    {
        public const double Max = 500;
        public const double PerGame = 10;

        /// <summary>The menu's live profile (MenuScreen sets it); null: Played does nothing.</summary>
        public static Func<IDictionary<string, object>> Profile;

        /// <summary>The most the jar holds: the offer's `max` (config/offers), never more than Max.</summary>
        public static double MaxOf(IDictionary<string, object> jar)
        {
            double m = Num(jar, "max");
            return m > 0 ? Math.Min(m, Max) : Max;
        }

        /// <summary>The gems in the jar (`jar`: the offer, or null for the defaults).</summary>
        public static double Gems(IDictionary<string, object> p, IDictionary<string, object> jar)
        {
            double max = MaxOf(jar);
            if (p != null && p.TryGetValue("jarFill", out var f) && f != null)
                return Math.Max(0, Math.Min(max, Math.Floor(ToNum(f))));
            double per = Num(jar, "per"); if (per <= 0) per = 25;
            return Math.Max(0, Math.Min(max, Math.Floor((Num(p, "totalEarned") - Num(p, "jarBase")) / per)));
        }

        /// <summary>A game finished: PerGame gems into the jar, on the menu's profile at once and on the account (signed
        /// in; offline, the dev menu, nothing: the jar is bought with real money).</summary>
        public static void Played(string game)
        {
            var p = Profile?.Invoke();
            if (p == null || !GameSaves.SignedIn) return;
            double had = Gems(p, null), now = Math.Min(Max, had + PerGame);
            if (now == had && p.ContainsKey("jarFill")) return;   // full
            p["jarFill"] = now;
            _ = GameSaves.FillJar(now);
        }

        static double Num(IDictionary<string, object> d, string k) =>
            d != null && d.TryGetValue(k, out var v) && v != null ? ToNum(v) : 0;

        static double ToNum(object v)
        {
            switch (v)
            {
                case double d: return double.IsNaN(d) || double.IsInfinity(d) ? 0 : d;
                case long l: return l;
                case int i: return i;
                case float f: return f;
                default: return 0;
            }
        }
    }
}
