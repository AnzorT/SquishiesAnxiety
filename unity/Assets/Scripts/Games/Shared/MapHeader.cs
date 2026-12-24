// The level map's top bar, one for every Game Park game (2026-12-08, the user: the levels screens "all show at the top
// something different ... make sure they all have the same thing"): the back orb, the game's name over "n / N levels" on
// a cream plaque (it reads the same over the sky, a room or the kitchen behind the map), and the stars won in the game in
// a white pill ("★ n", the stars under the levels). It was Sort's and Hop's bar (develop's SortScreen.js / HopScreen.js
// styles.plaque); Stack had its name and line in white on the sky, Squishdoku "LEVELS" and the player's level (LV n). A
// hub shows the back orb alone. The orb keeps its place (14, 6) in both, so it doesn't jump when the map opens.
// GameScreen (Stack, Sort, Hop) and SdScreen (Squishdoku) lay it out once a view and draw its two pictures from here: they
// are made again only when their text changes (TitleKey, PillKey).
using System;
using Facebook.Yoga;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;

namespace SquishSquad.Games.Shared
{
    public sealed class MapHeader
    {
        public const float Orb = 40;
        static readonly TextStyle TitleStyle = new TextStyle { Font = MapArt.Display, Size = 20, LetterSpacing = 1, Color = "#8a3a0e" };
        static readonly TextStyle SubStyle = new TextStyle { Font = MapArt.Heavy, Size = 11.5f, Color = MapArt.INK };
        static readonly TextStyle PillStyle = new TextStyle { Font = MapArt.Display, Size = 14, Color = "#b86200" };

        public readonly bool Titled;
        public readonly string Title, Sub, PillText;
        /// <summary>The pieces' boxes on the screen (dp): the back orb, the "?" orb, the title's picture (the plaque), the
        /// pill. Help, TitleBox and Pill are empty on a hub.</summary>
        public readonly Frame Back, Help, TitleBox, Pill;
        /// <summary>The bar's height: the view under it starts there.</summary>
        public readonly float H;
        /// <summary>What the title's and the pill's pictures show (null on a hub).</summary>
        public readonly string TitleKey, PillKey;
        /// <summary>The pictures' markup, built when called (ScreenLayer.Set builds it only when the key changed).</summary>
        public readonly Func<string> TitleSvg, PillSvg;
        readonly Frame _plaque, _title, _sub, _pillText;

        /// <summary>A hub's bar: the back orb alone.</summary>
        public MapHeader(float w) : this(w, false, null, null, null, false) { }

        /// <summary>The map's bar `w` wide: `title` (SQUISH STACK), `sub` ("12 / 50 levels"), `stars` (the pill's number),
        /// with the "?" orb before the pill or not.</summary>
        public MapHeader(float w, string title, string sub, string stars, bool help = false) : this(w, true, title, sub, stars, help) { }

        MapHeader(float w, bool titled, string title, string sub, string stars, bool help)
        {
            Titled = titled; Title = title; Sub = sub; PillText = titled ? "★ " + stars : null;
            var root = new FlexNode("header").Row().AlignItems(YGAlign.Center).Gap(10).PadH(14).Padding(YGEdge.Top, 6).Padding(YGEdge.Bottom, 2);
            var back = root.Add(new FlexNode("back").Size(Orb, Orb).AlignSelf(YGAlign.FlexStart));
            FlexNode box = null, plaque = null, t = null, s = null, hp = null, pill = null, pt = null;
            if (titled)
            {
                box = root.Add(new FlexNode("titleBox").Flex(1).AlignItems(YGAlign.Center));
                plaque = box.Add(new FlexNode("plaque").AlignItems(YGAlign.Center).PadH(16).Padding(YGEdge.Top, 1).Padding(YGEdge.Bottom, 3).Border(2));
                t = plaque.Add(new Para(title, TitleStyle).Leaf("title"));
                s = plaque.Add(new Para(sub, SubStyle).Leaf("sub"));
                if (help) hp = root.Add(new FlexNode("help").Size(Orb, Orb).AlignSelf(YGAlign.FlexStart));
                pill = root.Add(new FlexNode("pill").PadH(10).PadV(4).Border(2.5f));
                pt = pill.Add(new Para(PillText, PillStyle).Leaf("pillText"));
            }
            root.Layout(w, float.NaN);
            Back = back.Frame; H = root.Frame.H;
            if (!titled) return;
            TitleBox = box.Frame; _plaque = plaque.Frame; _title = t.Frame; _sub = s.Frame;
            Help = hp?.Frame ?? default; Pill = pill.Frame; _pillText = pt.Frame;
            TitleKey = title + "|" + sub; PillKey = PillText;
            TitleSvg = TitleMarkup; PillSvg = PillMarkup;
        }

        // the plaque with the name and the line, TitleBox's size
        string TitleMarkup()
        {
            var b = TitleBox;
            var s = new UiSvg(b.W, b.H);
            s.Box(_plaque.X - b.X, _plaque.Y - b.Y, _plaque.W, _plaque.H, new BoxStyle { Background = "rgba(255,247,234,0.94)", Radius = 16, BorderWidth = FlexNode.Bw(2), BorderColor = "#e2b27a" });
            new Para(Title, TitleStyle).Draw(s, _title.X - b.X, _title.Y - b.Y, _title.W);
            new Para(Sub, SubStyle).Draw(s, _sub.X - b.X, _sub.Y - b.Y, _sub.W);
            return s.Markup;
        }

        // the white pill with the gold ring, Pill's size
        string PillMarkup()
        {
            var p = Pill;
            var s = new UiSvg(p.W, p.H);
            s.Box(0, 0, p.W, p.H, new BoxStyle { Background = "#ffffff", Radius = 999, BorderWidth = FlexNode.Bw(2.5f), BorderColor = "#ffd23a" });
            new Para(PillText, PillStyle).Draw(s, _pillText.X - p.X, _pillText.Y - p.Y, _pillText.W);
            return s.Markup;
        }
    }
}
