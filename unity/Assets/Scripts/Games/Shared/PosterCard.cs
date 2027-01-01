// A mini-game's card as the Game Park shows its games (2026-12-11, the user: "instead of having widgets of text and play
// i want a simple image that has the name with the same text format as the ones in the game park and the image of the
// game"): one picture, the park card's frame with a moment of the game in its window and the game's name in the park's
// lettering (tools/unity/game-posters/make-posters.py: Resources/Posters/<id>.png.bytes, the yard's under
// Yard/page/posters), the whole card the button, shrunk to .92 about its middle while held (every button's press). A
// locked game's poster is its greyed one with a padlock over it. The card is the park's: 487 x 286 page units, its
// picture 1508 x 946 px cut at 2.7481 px a unit (the A15's), 84.229 x 46 px left of and above the card's box (its
// shadow). Plain C#.
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Games.Shared
{
    public static class PosterCard
    {
        /// <summary>The card's box (page units: the park card's).</summary>
        public const float W = 487, H = 286;
        /// <summary>The picture (px), its top-left from the box's (px), px a page unit when it was cut.</summary>
        public const float PicW = 1508, PicH = 946, PicX = -84.229f, PicY = -46f, PxPerUnit = 2.7481f;
        /// <summary>The window in the picture (px): the scene and the name without the frame (the unlock reveal's).</summary>
        public const float WinX = 120, WinY = 83, WinW = 1268, WinH = 715;
        /// <summary>How much a held card shrinks (the Level crest's press, every button's).</summary>
        public const double Held = 0.92;

        /// <summary>The Resources path of a game's poster (its locked one with `locked`), as ScreenHost loads it.</summary>
        public static string Picture(string game, bool locked = false) => "Posters/" + game + (locked ? "-lock" : "") + ".png";

        /// <summary>A piece showing the poster `picture`, `pu` dp a page unit.</summary>
        public static ScreenPiece Piece(string id, string picture, float pu) =>
            new ScreenPiece { Id = id, Picture = picture, W = PicW / PxPerUnit * pu, H = PicH / PxPerUnit * pu, Margin = 0 };

        /// <summary>The card's shrink while held (identity when not), about its middle; the card's box at x, y (dp).</summary>
        public static Affine Press(float x, float y, float pu, bool held)
        {
            if (!held) return Affine.Identity;
            double cx = x + W * pu / 2, cy = y + H * pu / 2;
            return Affine.Translate(cx, cy) * Affine.ScaleBy(Held, Held) * Affine.Translate(-cx, -cy);
        }

        /// <summary>Where the poster's piece goes for the card's box at x, y (dp).</summary>
        public static Affine Place(float x, float y, float pu, bool held) => Press(x, y, pu, held) * Affine.Translate(x + PicX / PxPerUnit * pu, y + PicY / PxPerUnit * pu);

        /// <summary>Is (px, py) on the card whose box is at x, y (dp)?</summary>
        public static bool In(float px, float py, float x, float y, float pu) => px >= x && px <= x + W * pu && py >= y && py <= y + H * pu;

        // ---- a game whose level isn't reached (2027-01-01, the user: "show them in dark so people wont see the games"): the
        // poster's window dark behind the park's boards, the level on them. One the level opens but isn't bought yet keeps
        // its greyed poster (that's what there is to buy).
        /// <summary>The cover's size (page units), its markup drawn once a level.</summary>
        public const float CoverW = WinW / PxPerUnit, CoverH = WinH / PxPerUnit;
        static readonly System.Collections.Generic.Dictionary<int, string> Covers = new System.Collections.Generic.Dictionary<int, string>();
        public static string Cover(int level) => Covers.TryGetValue(level, out var m) ? m : Covers[level] = Menu.ParkLock.Over(CoverW, CoverH, 44 / PxPerUnit, level);
        /// <summary>Where the cover goes from the card's box (page units).</summary>
        public const float CoverX = (PicX + WinX) / PxPerUnit, CoverY = (PicY + WinY) / PxPerUnit;
        /// <summary>The cover's place for the card's box at x, y (dp), its markup in page units.</summary>
        public static Affine CoverAt(float x, float y, float pu, bool held) => Press(x, y, pu, held) * Affine.Translate(x + CoverX * pu, y + CoverY * pu) * Affine.ScaleBy(pu, pu);

        /// <summary>A locked card's padlock (the old cards' gold-ringed one), `pu` dp a unit: its markup and size.</summary>
        public static (string svg, float w, float h) Padlock(float pu)
        {
            float s = 44 * pu;
            var u = new UiSvg(s + 8 * pu, s + 8 * pu);
            float r = s / 2, c = r + 4 * pu;
            u.Raw($"<circle cx=\"{UiSvg.F(c)}\" cy=\"{UiSvg.F(c + 2 * pu)}\" r=\"{UiSvg.F(r)}\" fill=\"rgba(30,10,4,0.35)\"/>"
                + $"<circle cx=\"{UiSvg.F(c)}\" cy=\"{UiSvg.F(c)}\" r=\"{UiSvg.F(r)}\" fill=\"#4a2a14\" stroke=\"#ffd76a\" stroke-width=\"{UiSvg.F(2.6f * pu)}\"/>"
                + $"<g transform=\"translate({UiSvg.F(c - 12 * pu * 1.1f)} {UiSvg.F(c - 13 * pu * 1.1f)}) scale({UiSvg.F(1.1f * pu)})\"><rect x=\"5\" y=\"11\" width=\"14\" height=\"10\" rx=\"2.5\" fill=\"none\" stroke=\"#ffe9a8\" stroke-width=\"2.6\"/><path d=\"M8 11V8a4 4 0 0 1 8 0v3\" fill=\"none\" stroke=\"#ffe9a8\" stroke-width=\"2.6\" stroke-linecap=\"round\"/></g>");
            return (u.Markup, u.W, u.H);
        }

        /// <summary>Where the padlock goes on the card whose box is at x, y (dp): its top-right, inside the frame.</summary>
        public static Affine PadlockAt(float x, float y, float pu, bool held) => Press(x, y, pu, held) * Affine.Translate(x + (W - 70) * pu, y + 20 * pu);
    }
}
