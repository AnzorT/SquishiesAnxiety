// What an unlock reveal shows (Screens/Unlock/UnlockView: "NEW GAME UNLOCKED!"), as plain data, so any part of the app can
// play it for anything it opens (the user, 2026-12-08: "we need an animation that shows that after purchasing a bed that the
// game was unlocked, it needs to be something dynamic so that we can use it in the other rooms as well and not just
// something custom"): the cards (each a name and a poster picture: Shh! Sleepover's, a yard game's...), the lines round
// them and where the cards fly when the player picks LATER (the button that has them now). UnlockPosters makes the
// posters the app already has; House/HouseUnlocks says what a bought house item opens.
using System.Collections.Generic;

namespace SquishSquad.Screens
{
    public sealed class UnlockInfo
    {
        /// <summary>The cards, one after another (a toy can open several games: the hoop's three).</summary>
        public List<UnlockCard> Cards = new List<UnlockCard>();
        /// <summary>The big lettering once they're open (null: "NEW GAME UNLOCKED!", or "3 NEW GAMES UNLOCKED!").</summary>
        public string Title;
        /// <summary>The line over the locked cards as they come in (what opened them: "Starry Bed bought!"), or null.</summary>
        public string Because;
        /// <summary>The line under the open cards (where to find them: "Play it in BEDROOM GAMES"), or null.</summary>
        public string Where;
        /// <summary>The buttons' words (Play null: no PLAY button, only Later's, as "OK!").</summary>
        public string Play = "PLAY NOW", Later = "LATER";
        /// <summary>Where the cards fly on LATER (screen dp: the middle of the button that has them now), or NaN: they
        /// shrink where they are.</summary>
        public float TargetX = float.NaN, TargetY = float.NaN;

        public string TitleText => Title ?? (Cards.Count > 1 ? Cards.Count + " NEW GAMES UNLOCKED!" : "NEW GAME UNLOCKED!");
    }

    /// <summary>One thing unlocked: its name (on the card, under its poster) and its poster.</summary>
    public sealed class UnlockCard
    {
        public string Name;
        public UnlockPoster Poster;
    }

    /// <summary>A poster: a picture (a Resources path; its locked look too, if there is one) and the window of it that's
    /// shown (px of the picture: a yard game's whole card picture holds its poster in a window), with pictures the size of
    /// that window drawn over it (the yard posters' titles), each at its own place in the window (px).</summary>
    public sealed class UnlockPoster
    {
        public string Open, Locked;
        public float PicW, PicH;
        public float WinX, WinY, WinW, WinH;
        /// <summary>The locked picture's window height, when it's another (a locked yard card's poster is shorter: its
        /// buy line takes the room); 0: WinH. The locked picture is stretched to fill the same window.</summary>
        public float LockedWinH;
        public List<Over> Overs = new List<Over>(), LockedOvers = new List<Over>();

        public sealed class Over { public string Picture; public float X, Y, W, H; }

        /// <summary>A picture shown whole (its own window).</summary>
        public static UnlockPoster Whole(string open, string locked, float w, float h) =>
            new UnlockPoster { Open = open, Locked = locked, PicW = w, PicH = h, WinX = 0, WinY = 0, WinW = w, WinH = h };

        /// <summary>Every picture it shows (to decode them ahead, and let them go after).</summary>
        public IEnumerable<string> Pictures()
        {
            if (Open != null) yield return Open;
            if (Locked != null) yield return Locked;
            foreach (var o in Overs) yield return o.Picture;
            foreach (var o in LockedOvers) yield return o.Picture;
        }
    }
}
