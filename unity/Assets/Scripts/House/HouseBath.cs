// The bathroom's game in the house, Bubble Scrub, and its tubs (2026-12-13, the user: "the basic bath gives us to wash 1
// player and then each more expensive bath will increase the hot bath tub size of how many characters we can add and also
// it's designs needs to look more luxury (you can take the designs from the tubs we buy)"): each of the Bath House's
// Primary Tubs, by price, holds one more: the starter Clawfoot 1, Acrylic 2, Egg 3, Hinoki 4, Infinity Pool 5, Royal 6.
// The game draws the best one owned (Games/Bath BathPlay.Tub: tub-back-N / tub-front-N) and takes that many a bath.
// Plain C#.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace SquishSquad.House
{
    public static class HouseBath
    {
        public const int MaxTub = 6;
        /// <summary>A catalog row that's a tub (the Bath House's Primary Tub slot).</summary>
        public static bool IsTub(JObj row) => row != null && row.Str("room") == "BTH" && row.Str("slotName") == "Primary Tub";
        public const string Game = "bath", GameName = "Bubble Scrub", Button = "BATHROOM GAMES";
        /// <summary>Is Bubble Scrub open (2026-12-16, TUTORIAL_PLAN: a new bathroom has no tub, the first one bought opens the
        /// game; a bathroom from before kept its starter tub).</summary>
        public static bool Open(HouseSave s) => s?.D != null && s.OwnsAny(s.D.IdsOf("tub", IsTub));
        /// <summary>The tubs by price, cheapest first.</summary>
        public static List<JObj> Tubs(HouseSave s)
        {
            var l = new List<JObj>();
            foreach (var r in s.D.Rows) if (IsTub(r)) l.Add(r);
            l.Sort((a, b) => a.Num("cost").CompareTo(b.Num("cost")));
            return l;
        }
        /// <summary>The best tub owned: its place by price, plus one (1..6; the starter's 1 when none counts).</summary>
        public static int TubOf(HouseSave s)
        {
            var owned = s?.H?.Obj("owned"); if (owned == null) return 1;
            var l = Tubs(s); int n = 1;
            for (int i = 0; i < l.Count; i++) if (owned.Num("R:" + l[i].Str("id")) > 0) n = Math.Max(n, Math.Min(MaxTub, i + 1));
            return n;
        }
        /// <summary>The next tub up and how many it holds (null at the biggest).</summary>
        public static string NextTubText(HouseSave s)
        {
            int n = TubOf(s); var l = Tubs(s);
            if (n >= MaxTub || n >= l.Count) return null;
            var b = l[n];
            return "Buy the " + s.D.ShortName(b) + " (" + b.Num("cost").ToString("#,0", CultureInfo.InvariantCulture) + " coins) for " + (n + 1);
        }
    }
}
