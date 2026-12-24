// The Shop's gem jar (2026-12-24, the user: no real money for it any more): each rewarded video puts gems in it, and
// once it's full they're the player's for free. The rules and the counts are the server's (functions/squad.js jarOf,
// jarVideo, jarClaim: the profile's `gemJar` { gems, at, n }); this reads them the same way, for the card.
//   3 videos every 5 hours, 100 gems each, 1500 gems full (the offer's `videos`, `hours`, `add`). The window starts with
//   its first video; when it's over there are 3 again, however many were watched.
// Before (2026-12-19) it held 500, filled as games were finished and was sold: a player's gems from then (jarFill, or a
// gem per 25 coins earned) are carried over until their first video writes gemJar.
// No UnityEngine here.
using System;
using System.Collections.Generic;

namespace SquishSquad.Backend
{
    public static class GemJar
    {
        public const double Max = 1500;
        const double OldMax = 500;

        public struct State
        {
            /// <summary>The gems in it, what one video adds, the videos of a window, those left now, when they're all back
            /// (ms since 1970; 0: no window running).</summary>
            public double Gems, Add, ResetAt;
            public int Videos, Left;
            public bool Full => Gems >= Max;
        }

        /// <summary>The jar now (`jar`: its offer in config/offers, or null for the defaults).</summary>
        public static State Of(IDictionary<string, object> p, IDictionary<string, object> jar, double nowMs)
        {
            IDictionary<string, object> g = null;
            if (p != null && p.TryGetValue("gemJar", out var gv)) g = gv as IDictionary<string, object>;
            var s = new State { Add = Or(Num(jar, "add"), 100), Videos = (int)Or(Num(jar, "videos"), 3) };
            double at = Num(g, "at"), ends = at + Or(Num(jar, "hours"), 5) * 3600e3;
            bool running = at > 0 && nowMs < ends;
            s.Gems = Math.Max(0, Math.Min(Max, g != null ? Num(g, "gems") : Held(p)));
            s.Left = running ? Math.Max(0, s.Videos - (int)Num(g, "n")) : s.Videos;
            s.ResetAt = running ? ends : 0;
            return s;
        }

        // what the jar of before held (squad.js jarHeld)
        static double Held(IDictionary<string, object> p)
        {
            double had = p != null && p.TryGetValue("jarFill", out var f) && f != null ? ToNum(f) : (Num(p, "totalEarned") - Num(p, "jarBase")) / 25;
            return Math.Max(0, Math.Min(OldMax, Math.Floor(had)));
        }

        static double Or(double v, double d) => v > 0 ? v : d;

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
