// What a bought house item opened, for "NEW GAME UNLOCKED!" (Screens/Unlock, 2026-12-08, the user: "it needs to be
// something dynamic so that we can use it in the other rooms as well"): the Catalog's BUY (HouseShop.BuyR) says which
// games it opened and where they're played (GameUnlock), and this makes the reveal's cards from them: each game's name
// and poster (the screen gives them: Screens/Unlock/UnlockPosters.For). A room with a new lockable game adds its name
// here (NameOf), its button (ButtonOf) and its poster in UnlockPosters.For. Today: the first bed bought opens Shh!
// Sleepover in BEDROOM GAMES (HouseBedroom), the first fridge Feed the Squad (FEED SQUAD, HouseFood), the first tub
// Bubble Scrub (BATHROOM GAMES, HouseBath: both 2026-12-16, a new room no longer has them), a yard game's toy opens its games in YARD GAMES (HouseYard: the hoop's
// three at once), a Dance Club game's piece its game in CLUB GAMES (HouseClub: DJ decks, the arcade, the hockey table).
// Plain C#.
using System;
using System.Collections.Generic;
using SquishSquad.Screens;

namespace SquishSquad.House
{
    /// <summary>Games a bought item opened: their keys, the room they're played from, and the item's name.</summary>
    public sealed class GameUnlock
    {
        public string Room, Item;
        /// <summary>The reveal's reason line, when it isn't a purchase (the tutorial's skip: "A gift: ..."); null: "You
        /// bought the &lt;Item&gt;!".</summary>
        public string Why;
        public List<string> Games = new List<string>();
        public string Button => HouseUnlocks.ButtonOf(Room);
    }

    public static class HouseUnlocks
    {
        /// <summary>The room's games button (where its games are played from).</summary>
        public static string ButtonOf(string room) => room == "bedroom" ? HouseBedroom.Button : room == "backyard" ? "YARD GAMES" : room == "kitchen" ? "FEED SQUAD" : room == "bathroom" ? HouseBath.Button : room == HouseClub.Room ? HouseClub.Button : null;

        /// <summary>The room a game is played from.</summary>
        public static string RoomOf(string game) => game == HouseBedroom.Game ? "bedroom" : game == HouseFood.Game ? "kitchen" : game == HouseBath.Game ? "bathroom" : HouseYard.Names.ContainsKey(game) ? "backyard" : HouseClub.IsGame(game) ? HouseClub.Room : null;

        public static string NameOf(string game) => game == HouseBedroom.Game ? HouseBedroom.GameName : game == HouseFood.Game ? HouseFood.GameName : game == HouseBath.Game ? HouseBath.GameName : HouseYard.Names.TryGetValue(game, out var n) ? n : HouseClub.IsGame(game) ? HouseClub.NameOf(game) : game;

        /// <summary>The reveal for what was opened, each game's poster from `posterOf` (null: none); null: nothing it can
        /// show (the toast says it then).</summary>
        public static UnlockInfo Info(GameUnlock u, Func<string, UnlockPoster> posterOf)
        {
            if (u == null || posterOf == null) return null;
            var info = new UnlockInfo();
            foreach (var g in u.Games)
            {
                var p = posterOf(g);
                if (p != null) info.Cards.Add(new UnlockCard { Name = NameOf(g), Poster = p });
            }
            if (info.Cards.Count == 0) return null;
            if (!string.IsNullOrEmpty(u.Why)) info.Because = u.Why;
            else if (!string.IsNullOrEmpty(u.Item)) info.Because = "You bought the " + u.Item + "!";
            var b = u.Button;
            if (b != null) info.Where = "Play " + (info.Cards.Count > 1 ? "them" : "it") + " in " + b;
            return info;
        }

        /// <summary>The toast said instead when there's no reveal (no host for it, or no poster).</summary>
        public static string ToastOf(GameUnlock u)
        {
            var names = new List<string>(); foreach (var g in u.Games) names.Add(NameOf(g));
            string all = names.Count > 1 ? string.Join(", ", names.GetRange(0, names.Count - 1)) + " & " + names[names.Count - 1] : names.Count > 0 ? names[0] : "A game";
            return all + " unlocked! Play " + (names.Count > 1 ? "them" : "it") + " in " + (u.Button ?? "the house");
        }
    }
}
