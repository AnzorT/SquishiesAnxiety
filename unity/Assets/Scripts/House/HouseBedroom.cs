// The bedroom's games in the house (2026-12-01, the user: Shh! Sleepover "will unlock only the moment you purchase the
// bed ... for the first time"): the game opens once a bed is bought in the Bedroom's catalog. A new bedroom comes with
// its starter bed (HouseSave.StartFloor: the room's tier-1 Primary Bed, counted in `owned` like a bought one), so a bed
// counts as bought when the Primary Beds owned are more than that starter: any other bed, or a second starter. Buying
// the first one says so (a toast) and puts NEW on the bedroom's BEDROOM GAMES button until the games are opened, as a
// yard game's toy does on YARD GAMES (HouseYard). Plain C#.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace SquishSquad.House
{
    public static class HouseBedroom
    {
        public const string Game = "sleepover", GameName = "Shh! Sleepover", Button = "BEDROOM GAMES";
        /// <summary>The device's NEW mark (the game unlocked, its page not opened since).</summary>
        public const string NewKey = "squishsquad.bedroom.new.v1";

        /// <summary>A catalog row that's a bed (the Bedroom's Primary Bed slot).</summary>
        public static bool IsBed(JObj row) => row != null && row.Str("room") == "BED" && row.Str("slotName") == "Primary Bed";

        /// <summary>The bed a new bedroom starts with (StartFloor's pick: the first tier-1 Primary Bed on the floor).</summary>
        public static string StarterId(HouseSave s)
        {
            foreach (var r in s.D.Rows)
                if (IsBed(r) && r.Num("tier") == 1 && s.RnReg(r.Str("id")) is JObj a && a.Str("rL") == "floor" && !a.Truthy("flat")) return r.Str("id");
            return null;
        }

        /// <summary>How many beds were bought (the Primary Beds owned, less the starter the room came with).</summary>
        public static int BedsBought(HouseSave s)
        {
            var owned = s.H?.Obj("owned"); if (owned == null) return 0;
            string starter = StarterId(s); int n = 0;
            foreach (var r in s.D.Rows)
            {
                if (!IsBed(r)) continue;
                int c = (int)owned.Num("R:" + r.Str("id"));
                if (c <= 0) continue;
                n += r.Str("id") == starter ? c - 1 : c;
            }
            return n;
        }

        /// <summary>Is Shh! Sleepover open: a bed bought.</summary>
        public static bool SleepoverOpen(HouseSave s) => s != null && BedsBought(s) > 0;

        /// <summary>What the locked card says: the bed to buy and its price (the cheapest the player's level can buy, else
        /// the cheapest of all).</summary>
        public static string NeedText(HouseSave s, int level)
        {
            JObj best = null, any = null;
            foreach (var r in s.D.Rows)
            {
                if (!IsBed(r)) continue;
                if (any == null || r.Num("cost") < any.Num("cost")) any = r;
                if (r.Num("lv") <= level && (best == null || r.Num("cost") < best.Num("cost"))) best = r;
            }
            var b = best ?? any;
            if (b == null) return "Buy a bed in the Bedroom catalog";
            string coins = b.Num("cost").ToString("#,0", CultureInfo.InvariantCulture);
            return best != null ? "Buy a bed in the Bedroom catalog (from " + coins + " coins)" : "Buy a bed in the Bedroom catalog (opens at level " + b.Num("lv").ToString(CultureInfo.InvariantCulture) + ")";
        }
    }
}
