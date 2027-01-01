// The Dance Club's games in the house (2026-12-11, the user: the dance club's mini games "according to the game related,
// and also include the animation that they get unlocked once we purchased their games"): each game opens the first time
// the piece it's played on is bought in the Dance Club's catalog, and "NEW GAME UNLOCKED!" says so (HouseShop.BuyR ->
// HouseUnlocks -> Screens/Unlock), as a bed opens Shh! Sleepover and a yard toy its yard games:
//   Drop the Beat (prototypes/dance-club, the DJ game)          any DJ decks (the club's Turntables / Mixers slot, Lv 6+;
//                                                               the user's pick, 2026-12-11: the club starts with a DJ booth,
//                                                               not with decks)
//   Dance Machine (prototypes/dance-machine)                    the 2-Player Dance-Mat Rhythm Arcade Cabinet (CLB-051, Lv 15)
//   Air Hockey (prototypes/air-hockey)                          the LED Glow Air Hockey Table (CLB-071, Lv 21)
// A piece counts as bought while the save owns it (placed or in storage). The club's CLUB GAMES button (top right, where
// the other rooms' games buttons sit) opens the club's games page (Games/Club/ClubGamesView): an open game plays, a locked
// one says what to buy; a game just opened is NEW there and on the button until the page is seen. config/hiddenGames
// dance hides a game (HouseGames). Plain C# (tools/unity/house-test `clubgames`).
using System;
using System.Collections.Generic;
using System.Globalization;

namespace SquishSquad.House
{
    public static class HouseClub
    {
        /// <summary>The house's key for the Dance Club.</summary>
        public const string Room = "dance";
        public const string Button = "CLUB GAMES";
        public const string Beat = "beat", Machine = "machine", Hockey = "hockey";
        /// <summary>The club's games, in the page's order.</summary>
        public static readonly string[] Games = { Beat, Machine, Hockey };
        public static readonly Dictionary<string, string> Names = new Dictionary<string, string>
        {
            [Beat] = "Drop the Beat", [Machine] = "Dance Machine", [Hockey] = "Air Hockey",
        };
        /// <summary>What each is played on (the card's line and the locked card's words).</summary>
        static readonly Dictionary<string, string> On = new Dictionary<string, string>
        {
            [Beat] = "DJ decks", [Machine] = "the dance-mat arcade", [Hockey] = "the air hockey table",
        };
        const string MachineRow = "CLB-051", HockeyRow = "CLB-071", DecksSlot = "Turntables / Mixers";
        /// <summary>The device's NEW marks: the games opened, their page not seen since ("beat,hockey").</summary>
        public const string NewKey = "squishsquad.club.new.v1";

        public static bool IsGame(string g) => g != null && Names.ContainsKey(g);
        public static string NameOf(string g) => g != null && Names.TryGetValue(g, out var n) ? n : g;
        public static string PlayedOn(string g) => g != null && On.TryGetValue(g, out var n) ? n : "";

        /// <summary>The game a catalog row's piece opens, or null.</summary>
        public static string GameOf(JObj row)
        {
            if (row == null || row.Str("room") != "CLB") return null;
            string id = row.Str("id");
            if (id == MachineRow) return Machine;
            if (id == HockeyRow) return Hockey;
            if (row.Str("slotName") == DecksSlot) return Beat;
            return null;
        }

        /// <summary>The catalog rows whose piece opens `game` (cheapest first).</summary>
        public static List<JObj> RowsOf(HouseData d, string game)
        {
            var l = new List<JObj>();
            if (d == null) return l;
            foreach (var r in d.Rows) if (GameOf(r) == game) l.Add(r);
            l.Sort((a, b) => a.Num("cost").CompareTo(b.Num("cost")));
            return l;
        }

        /// <summary>Is the game open: one of its pieces owned.</summary>
        public static bool Open(HouseSave s, string game)
        {
            var owned = s?.H?.Obj("owned"); if (owned == null) return false;
            foreach (var r in s.D.Rows) if (GameOf(r) == game && owned.Num("R:" + r.Str("id")) > 0) return true;
            return false;
        }

        /// <summary>What the locked card says: the piece to buy, and its price (the cheapest the player's level can buy)
        /// or the level it opens at.</summary>
        public static string NeedText(HouseSave s, string game, int level)
        {
            int opens = Screens.Unlocks.ClubLevel(game);
            if (level < opens && !Screens.Unlocks.Open(opens)) return Screens.Unlocks.Words("This game", opens);
            JObj best = null, any = null;
            foreach (var r in RowsOf(s?.D, game))
            {
                if (any == null) any = r;
                if (best == null && r.Num("lv") <= level) best = r;
            }
            string what = game == Beat ? "DJ decks" : game == Machine ? "the Dance-Mat Arcade" : game == Hockey ? "the Air Hockey Table" : "its piece";
            var b = best ?? any;
            if (b == null) return "Buy " + what + " in the Dance Club catalog";
            string coins = b.Num("cost").ToString("#,0", CultureInfo.InvariantCulture);
            return best != null ? "Buy " + what + " (" + coins + " coins)" : "Buy " + what + " at level " + b.Num("lv").ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>The detail card's line for a piece that opens a game (Rd's Own), or null for any other piece.</summary>
        public static string OwnLine(JObj row, double owned)
        {
            var g = GameOf(row); if (g == null || HouseGames.Hidden(Room, g)) return null;
            return owned > 0 ? "Yours! Play " + NameOf(g) + " in " + Button : "Buy it to unlock " + NameOf(g) + "!";
        }

        // ---- the NEW marks (kept on the device) -------------------------------------------------------------------------
        public static List<string> NewList(string stored)
        {
            var l = new List<string>();
            if (string.IsNullOrEmpty(stored)) return l;
            foreach (var p in stored.Split(',')) if (IsGame(p) && !l.Contains(p)) l.Add(p);
            return l;
        }
        public static string NewStore(List<string> l) => string.Join(",", l);
    }
}
