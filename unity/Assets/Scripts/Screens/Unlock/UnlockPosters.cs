// The posters an unlock reveal can show, from the pictures the games' pages already have (nothing new to draw): each
// game's poster card (2026-12-11: the Game Park's look, Games/Shared/PosterCard; Shh! Sleepover's Resources/Posters/
// sleepover(-lock), each yard game's Resources/Yard/page/posters/<id>(-lock), the Dance Club's games' Resources/Posters/
// club-<game>(-lock)), cut to the card's window: the game's moment with its name in the park's lettering, greyed while
// locked. A new room's game adds its own here. Plain C#.
using SquishSquad.Games.Shared;
using SquishSquad.Games.Yard.View;

namespace SquishSquad.Screens
{
    public static class UnlockPosters
    {
        /// <summary>A game's poster by its key (the house's: "sleepover", the yard games' keys), or null; `yard`: the Yard
        /// Games page's layout (null: no yard posters).</summary>
        public static UnlockPoster For(string game, YardPageLayout yard) => game == "sleepover" ? Sleepover() : game == "feed" || game == "bath" ? Room(game) : Club(game) ?? Yard(yard, game);
        /// <summary>Feed the Squad's and Bubble Scrub's posters (2026-12-16: the first fridge and tub open them).</summary>
        public static UnlockPoster Room(string game) => Card(PosterCard.Picture(game), PosterCard.Picture(game, true));

        /// <summary>A Dance Club game's poster (its CLUB GAMES poster card's window: the game's moment and its name), or null
        /// for another game.</summary>
        public static UnlockPoster Club(string game) => ClubDir(game) == null ? null : Card(PosterCard.Picture("club-" + game), PosterCard.Picture("club-" + game, true));
        /// <summary>A Dance Club game's folder under Resources/Club, or null.</summary>
        public static string ClubDir(string game) => game == "beat" ? "Beat" : game == "machine" ? "Machine" : game == "hockey" ? "Hockey" : null;

        /// <summary>Shh! Sleepover's poster (the squad's pillow fight on the bed).</summary>
        public static UnlockPoster Sleepover() => Card(PosterCard.Picture("sleepover"), PosterCard.Picture("sleepover", true));

        /// <summary>A yard game's poster (one of the Yard Games page's games), or null.</summary>
        public static UnlockPoster Yard(YardPageLayout l, string game)
        {
            if (l?.games == null) return null;
            foreach (var g in l.games)
            {
                if (g.id != game) continue;
                // (a yard page picture's Resources path: named without its kind, kept as <res>.png.bytes)
                return Card(YardPageLayout.Root + YardPageModel.Poster(game, false).res + ".png", YardPageLayout.Root + YardPageModel.Poster(game, true).res + ".png");
            }
            return null;
        }

        /// <summary>A poster card's pictures, shown through its window.</summary>
        static UnlockPoster Card(string open, string locked) => new UnlockPoster
        {
            Open = open, Locked = locked, PicW = PosterCard.PicW, PicH = PosterCard.PicH,
            WinX = PosterCard.WinX, WinY = PosterCard.WinY, WinW = PosterCard.WinW, WinH = PosterCard.WinH,
        };
    }
}
