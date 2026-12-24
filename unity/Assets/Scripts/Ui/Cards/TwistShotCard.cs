// A new difficulty's card (the user, 2026-12-16: "in the squishdoku stack sort or hop we reach a level that adds a new
// difficulty then we also give a pop up for what it does with screenshot"). One narrow column: what's new ("NEW AT
// LEVEL 9!"), its name in the gold lettering, a screenshot of the game with the difficulty in it (in HOW TO PLAY's white
// tile), one short line under it, GOT IT!. The screenshots are the games' own frames drawn off Unity at the first
// level that has the difficulty (tools/unity/twist-shots), Resources/<Game>/twists/<key>.png (832 x 520 px: SHOT_AR).
// Drawing (OPTIMIZATION.md): the tile is one layer drawn once as the card opens, then only popped in (moved and faded); a
// clip-path, no layers. The screenshot is shown once ever: its texture is let go as the card closes (Forget). No
// UnityEngine here.
//   2026-12-17, the user, of Squish Hop's bubbles and piles: a screenshot didn't show what they do ("1 bubble makes you go
// 2 blocks", "it requires 2 hops"), HOW TO PLAY's drawings did: a card can have a drawing (`picture`, an SVG of the w x h
// it's given, as HowToStep's) in the tile instead of a screenshot.
using System;
using SquishSquad.Anim;
using SquishSquad.Vector;

namespace SquishSquad.Ui.Cards
{
    public static class TwistShotCard
    {
        /// <summary>The screenshots' height / width (832 x 520 px).</summary>
        public const float SHOT_AR = 0.625f;

        // the card's least width (dp): the words' column under a picture made short by a small screen
        const float MIN_W = 280, MAX_W = 400;
        // the least the picture should be (dp tall) before the card is made wider for the words instead
        const float GOOD_H = 110;

        /// <summary>Lets a screenshot's texture go once its card closes (Unity: UiPiece.ForgetPicture; set by the games'
        /// screens).</summary>
        public static Action<string> Forget;

        static readonly TextStyle Head = CardArt.Style(CardArt.Display, 13, "#c02bd9", 0.6f);
        static readonly TextStyle Line = new TextStyle { Font = CardArt.Heavy, Size = 14, LineHeight = 19, Color = CardArt.INK };
        static readonly TextStyle More = new TextStyle { Font = CardArt.Heavy, Size = 12.5f, LineHeight = 17, Color = "#8a5a2e" };

        /// <summary>The card over a screen w x h dp: `heading` ("NEW AT LEVEL 9!"), `title` (its name), `shot` (a
        /// Resources path: "Stack/twists/picture"), `line` (what it does), `more` (a second, smaller line, or null);
        /// GOT IT! calls `onClose` (the caller hides the card), and the screenshot is let go. `picture`: a drawing in the
        /// tile instead of the screenshot (`shot` null then).</summary>
        public static Card Build(float screenW, float screenH, string heading, string title, string shot, string line, Action onClose, string more = null,
            Func<float, float, string> picture = null)
        {
            // one narrow column (the user, 2026-12-16, of the first try: the words and the button go under the picture,
            // not beside it, and the card is narrower): the heading, the name, the screenshot, the line(s), GOT IT!. The
            // screenshot is as tall as the screen leaves it once the words are measured at that width (a narrower
            // picture, a narrower column, perhaps a line more: a few goes), at most 170 dp (the A15, 796 x 367 dp: about
            // 200 x 125 dp with three lines under it).
            var head = new TextItem(heading, Head);
            var name = new TitleItem(new CardArt.Title(title, TitleSize(title), "gold")) { Pop = new PopIn(40) };
            var said = new TextItem(line, Line, 2) { MarginTop = 4 };
            var also = more != null ? new TextItem(more, More, 2) : null;
            var ok = new ButtonsItem(false, new CardButton(new CardArt.ButtonLook("gold", "GOT IT!", 18, 30, 9), () =>
            {
                onClose?.Invoke();
                if (shot != null) Forget?.Invoke(shot); else HowToArt.ForgetPoses();
            })) { MarginTop = 5 };
            var words = also != null ? new CardItem[] { head, name, said, also, ok } : new CardItem[] { head, name, said, ok };
            float picH = 0, tileW = 0, cardW = 0;
            // (many words: a wider card, so they take fewer lines and leave the picture its room)
            for (float minW = MIN_W; minW <= MAX_W; minW += 40)
            {
                picH = 170;
                for (int go = 0; go < 8; go++)
                {
                    tileW = (float)Math.Floor(picH / SHOT_AR) + 2 * ShotItem.Pad;
                    // (the words' column no narrower than minW's: a shorter picture sits in the middle of it, and the
                    // words don't wrap onto more lines for it)
                    cardW = Math.Max(minW, tileW + 44 + 40);
                    float colW = Math.Min(screenW - 20, cardW) - 44, wordsH = 0;
                    foreach (var w in words) { w.Compact = true; w.Measure(colW); wordsH += w.MarginTop + w.H + w.MarginBottom; }
                    // the card: its column (the items, a gap between each: the tile's 3 dp over it among them), 16 dp
                    // of fill and 17 of frame, within the screen less 10 dp each side (and 1 to spare)
                    float room = screenH - 20 - 33 - 1 - wordsH - words.Length * Card.ColumnGap - 3 - (2 * ShotItem.Pad + ShotItem.Lip);
                    float fits = (float)Math.Floor(Math.Min(170, room));
                    if (fits >= picH) break;
                    picH = Math.Max(40, fits);
                }
                if (picH >= GOOD_H) break;
            }
            var c = new Card(screenW, screenH) { RetriggerOnHide = true, Column = true, ColumnMaxW = cardW };
            c.Left.Add(head);
            c.Left.Add(name);
            c.Left.Add(new ShotItem(shot, tileW, picture) { Pop = new PopIn(160, 0.4), MarginTop = 3 });
            c.Left.Add(said);
            if (also != null) c.Left.Add(also);
            c.Left.Add(ok);
            return c;
        }

        // the lettering as big as fits the column (a long name a little smaller)
        static float TitleSize(string title) => title.Length <= 10 ? 30 : title.Length <= 14 ? 25 : 21;

        /// <summary>The level `lv` brings in something new: the heading.</summary>
        public static string NewAt(int lv) => "NEW AT LEVEL " + lv + "!";
    }

    /// <summary>A screenshot (or a drawing: `picture`) in HowToSteps' white tile (its lip, its rounded corners), as wide as
    /// the column.</summary>
    public sealed class ShotItem : CardItem
    {
        public const float Pad = 6, Lip = 3;
        readonly string _shot;
        readonly Func<float, float, string> _picture;
        readonly float _w;
        readonly CardLayer _layer;

        public ShotItem(string shot, float w, Func<float, float, string> picture = null) { _shot = shot; _picture = picture; _w = w; _layer = Layer("twist shot"); }

        public override bool IsStatic => false;

        public override void Measure(float colW)
        {
            W = Math.Min(_w, colW);
            float pw = W - 2 * Pad, ph = (float)Math.Floor(pw * TwistShotCard.SHOT_AR);
            H = ph + 2 * Pad + Lip;
            var s = new UiSvg(W, H);
            s.Box(0, Lip, W, H - Lip, new BoxStyle { Background = "#e3c296", Radius = 16 });
            s.Box(0, 0, W, H - Lip, new BoxStyle { Background = "#ffffff", Radius = 16, BorderWidth = 2, BorderColor = "#efd7b3" });
            var clip = s.NewId("ts");
            s.Def($"<clipPath id=\"{clip}\"><path d=\"{UiSvg.RRect(Pad, Pad, pw, ph, new[] { 11f, 11, 11, 11 })}\"/></clipPath>");
            s.Open($"clip-path=\"url(#{clip})\"");
            if (_picture != null) s.Raw(HowToArt.Nest(_picture(pw, ph), "tp-", Pad, Pad));
            else s.Image(_shot, Pad, Pad, pw, ph, "xMidYMid slice");
            s.Close();
            s.Box(Pad, Pad, pw, ph, new BoxStyle { Radius = 11, BorderWidth = 1.5f, BorderColor = "rgba(107,68,38,0.16)" });
            _layer.Set(s.Markup, W, H, 4);
        }
    }
}
