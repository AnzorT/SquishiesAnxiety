// The bedroom's games in the house (2026-12-01, the user: Shh! Sleepover "will unlock only the moment you purchase the
// bed ... for the first time"): the game opens once a bed is bought in the Bedroom's catalog. A new bedroom comes with
// its starter bed (HouseSave.StartFloor: the room's tier-1 Primary Bed, counted in `owned` like a bought one), so a bed
// counts as bought when the Primary Beds owned are more than that starter: any other bed, or a second starter. Buying
// the first one says so (a toast) and puts NEW on the bedroom's BEDROOM GAMES button until the games are opened, as a
// yard game's toy does on YARD GAMES (HouseYard).
// (2026-12-13, the user: "the 1st bed unlocks then with 1 player only ... make it to support max 6 players"): the game is
// open from the start, on the starter bed for one; each Primary Bed, by price, holds one more: the starter mattress 1,
// Pine 2, Queen 3, King 4, Sleep Pod 5, Royal 6 (MaxPlayers: the best one owned). Buying a bigger bed says how many it
// fits now. Plain C#.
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

        /// <summary>Is Shh! Sleepover open: a bed owned (2026-12-16, TUTORIAL_PLAN: a new bedroom has no bed, the first one
        /// bought opens the game; a bedroom from before kept its starter bed, so it's open there as it was since 2026-12-13).</summary>
        public static bool SleepoverOpen(HouseSave s) => s?.D != null && s.OwnsAny(s.D.IdsOf("bed", IsBed));

        /// <summary>The beds by price, cheapest first (the starter mattress, Pine, Queen, King, Sleep Pod, Royal).</summary>
        public static List<JObj> Beds(HouseSave s)
        {
            var l = new List<JObj>();
            foreach (var r in s.D.Rows) if (IsBed(r)) l.Add(r);
            l.Sort((a, b) => a.Num("cost").CompareTo(b.Num("cost")));
            return l;
        }
        /// <summary>How many a bed holds: its place by price, plus one (1..6).</summary>
        public static int PlayersOf(HouseSave s, string id)
        {
            var l = Beds(s);
            for (int i = 0; i < l.Count; i++) if (l[i].Str("id") == id) return Math.Min(MaxBed, i + 1);
            return 0;
        }
        public const int MaxBed = 6;
        /// <summary>How many sleep over: the best bed owned's (the starter's 1 when nothing counts, a room's first night).</summary>
        public static int MaxPlayers(HouseSave s)
        {
            var owned = s?.H?.Obj("owned"); if (owned == null) return 1;
            var l = Beds(s); int n = 1;
            for (int i = 0; i < l.Count; i++) if (owned.Num("R:" + l[i].Str("id")) > 0) n = Math.Max(n, Math.Min(MaxBed, i + 1));
            return n;
        }
        /// <summary>The next bed up and how many it holds (null at the biggest): the games' page says it.</summary>
        public static string NextBedText(HouseSave s)
        {
            int n = MaxPlayers(s); var l = Beds(s);
            if (n >= MaxBed || n >= l.Count) return null;
            var b = l[n];
            return "Buy the " + s.D.ShortName(b) + " (" + b.Num("cost").ToString("#,0", CultureInfo.InvariantCulture) + " coins) for " + (n + 1) + " players";
        }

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
