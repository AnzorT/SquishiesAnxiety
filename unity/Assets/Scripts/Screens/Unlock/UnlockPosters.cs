// The posters an unlock reveal can show, from the pictures the games' pages already have (nothing new to draw): Shh!
// Sleepover's (its Bedroom Games card's: Resources/Sleep/poster, greyed poster-lock) and each yard game's (the Yard Games
// page's card pictures, Resources/Yard/page/card/<id>-open|lock, cut to the card's poster window, with the poster's title
// pictures over it as the page draws them: YardPageModel), and the Dance Club's games' (their CLUB GAMES poster cards,
// Resources/Posters/club-<game>(-lock), cut to the card's window: Games/Shared/PosterCard). A new room's game adds its own
// here. Plain C#.
using System;
using SquishSquad.Games.Yard.View;

namespace SquishSquad.Screens
{
    public static class UnlockPosters
    {
        /// <summary>A game's poster by its key (the house's: "sleepover", the yard games' keys), or null; `yard`: the Yard
        /// Games page's layout (null: no yard posters).</summary>
        public static UnlockPoster For(string game, YardPageLayout yard) => game == "sleepover" ? Sleepover() : Club(game) ?? Yard(yard, game);

        /// <summary>A Dance Club game's poster (its CLUB GAMES poster card's window: the game's moment and its name), or null
        /// for another game.</summary>
        public static UnlockPoster Club(string game) => ClubDir(game) == null ? null : new UnlockPoster
        {
            Open = Games.Shared.PosterCard.Picture("club-" + game), Locked = Games.Shared.PosterCard.Picture("club-" + game, true),
            PicW = Games.Shared.PosterCard.PicW, PicH = Games.Shared.PosterCard.PicH,
            WinX = Games.Shared.PosterCard.WinX, WinY = Games.Shared.PosterCard.WinY, WinW = Games.Shared.PosterCard.WinW, WinH = Games.Shared.PosterCard.WinH,
        };
        /// <summary>A Dance Club game's folder under Resources/Club, or null.</summary>
        public static string ClubDir(string game) => game == "beat" ? "Beat" : game == "machine" ? "Machine" : game == "hockey" ? "Hockey" : null;

        /// <summary>Shh! Sleepover's poster (the squad's pillow fight on the bed; 808 x 401).</summary>
        public static UnlockPoster Sleepover() => UnlockPoster.Whole("Sleep/poster", "Sleep/poster-lock", 808, 401);

        /// <summary>A yard page picture's Resources path: its `res` is named without its kind, and kept as `<res>.png.bytes`
        /// (the page adds ".png" too: CharactersPageView.Ahead; the card and title pictures are all PNGs).</summary>
        static string Pic(string res) => YardPageLayout.Root + res + ".png";

        /// <summary>A yard game's poster from the Yard Games page's layout (Resources/Yard/page/yardpage.json), or null.</summary>
        public static UnlockPoster Yard(YardPageLayout l, string game)
        {
            if (l?.games == null) return null;
            foreach (var g in l.games)
            {
                if (g.id != game || g.card?.open == null || g.win == null) continue;
                // the card picture's px per page unit (PageGeom.URef: the reference's px / 393), its offset from the card's
                // box (`at`, px), and the poster's window in the card (`win`, page units)
                var r = l.reference;
                double exact = r.px[1] / 393.0, u = Math.Abs(exact - r.u) < 1e-3 ? exact : r.u;
                var o = g.card.open;
                var p = new UnlockPoster
                {
                    Open = Pic(o.res), Locked = g.card.@lock != null ? Pic(g.card.@lock.res) : null,
                    PicW = o.size[0], PicH = o.size[1],
                    WinX = (float)(g.win[0] * u - o.at[0]), WinY = (float)(g.win[1] * u - o.at[1]), WinW = (float)(g.win[2] * u), WinH = (float)(g.win[3] * u),
                };
                // (the poster's title and its glow, drawn over the window at the page's place for them)
                if (g.over?.open != null) foreach (var v in g.over.open) if (v != null) p.Overs.Add(new UnlockPoster.Over { Picture = Pic(v.res), X = v.at[0], Y = v.at[1], W = v.size[0], H = v.size[1] });
                if (g.over?.@lock != null) foreach (var v in g.over.@lock) if (v != null) p.LockedOvers.Add(new UnlockPoster.Over { Picture = Pic(v.res), X = v.at[0], Y = v.at[1], W = v.size[0], H = v.size[1] });
                // (the locked card's poster window is shorter: its "Buy ... in the Backyard catalog" line under it; its title
                // picture is that window's size)
                var lo = g.over?.@lock != null && g.over.@lock.Length > 0 ? g.over.@lock[0] : null;
                if (lo?.box != null && lo.box.Length == 4 && lo.box[3] > 0 && Math.Abs(lo.box[3] - g.win[3]) > 0.5) p.LockedWinH = (float)(lo.box[3] * u);
                return p;
            }
            return null;
        }
    }
}
