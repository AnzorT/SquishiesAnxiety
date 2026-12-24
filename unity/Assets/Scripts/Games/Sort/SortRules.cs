// Squish Sort's rules cards (the user, 2026-12-12), on the shared card (Ui/Cards Card) in place of the exported HOW TO
// PLAY (Resources/Hubs/rules-sort-*):
//   (HOW TO PLAY itself is develop's picture pages since the merge: SortHowTo, the basics then the twists met, the
//              stars' picture three squishies jumping for joy.)
//   (A twist met for the first time is Ui/Cards/TwistShotCard since 2026-12-16: a screenshot, with TWISTS' name and words.)
//   Blitz      opening BLITZ MODE: its rules (each round on its own clock, CLEARED and BEST, a mistake or the clock ends
//              the run, the save) and START, which begins the countdown (the user: "each time we start blitz mode, we will
//              display instructions for it specifically")
//   Gate       NEXT on a kitchen's last level while the next kitchen wants more stars (Games/Shared/StarGate): MAP / REPLAY
// The rows and panels are drawn once, on the card itself (OPTIMIZATION.md 1: no redraws, no group opacity). No UnityEngine
// here, so the cards run outside Unity as well.
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Vector;

namespace SquishSquad.Games.Sort
{
    public static class SortRules
    {
        /// <summary>A rule: its badge ("1".."9", or "heart", "star", "clock", "x"), its heading and its words.</summary>
        public struct Rule
        {
            public string Badge, Title, Text;
            public Rule(string badge, string title, string text) { Badge = badge; Title = title; Text = text; }
        }

        /// <summary>Each twist (Levels.TWIST_KEYS): its name, its colour and its words (Cards.js TWISTS; the food's the
        /// user's own: "the food moves too. don't trust it!").</summary>
        public static readonly Dictionary<string, (string name, string color, string text)> TWISTS = new Dictionary<string, (string, string, string)>
        {
            ["food"] = ("THE FOOD MOVES TOO", "#1f7a5a", "The shake knocks the food about. Don't trust it to remember the spots!"),
            ["decoys"] = ("IMPOSTORS", "#e01e4a", "Squishies in the tray that were never inside. Leave them out!"),
            ["swaps"] = ("SNEAKY SWAP", "#7b3fc4", "Two squishies trade places just before the doors shut. Keep watching!"),
            ["mixed"] = ("MIXED UP", "#d9600b", "The shake leaves some inside in the wrong spot. Move them to theirs."),
        };

        static readonly Rule[] BLITZ =
        {
            new Rule("clock", "Round after round", "Each round has its own clock, a little shorter as you go."),
            new Rule("star", "CLEARED and BEST", "Each fridge you sort adds 1 to CLEARED. Beat your BEST!"),
            new Rule("x", "One mistake ends the run", "A wrong spot, or the clock running out, is GAME OVER."),
            new Rule("heart", "Save the run", "Once with an ad, or with gems, and go on from that round."),
        };

        /// <summary>BLITZ MODE's rules, before the run's countdown: START (`onStart`) closes it.</summary>
        public static Card Blitz(float screenW, float screenH, Action onStart)
        {
            var c = new Card(screenW, screenH) { Column = true };
            c.Left.Add(new TitleItem(new CardArt.Title("BLITZ MODE", 26, "gold")));
            c.Left.Add(new RulesItem(BLITZ) { MarginTop = 2, MarginBottom = 4 });
            c.Left.Add(new ButtonsItem(false, new CardButton(new CardArt.ButtonLook("gold", "START", 18, 30, 10), onStart)));
            return c;
        }

        /// <summary>The next kitchen waits for stars (`message`: StarGate.Message): MAP (`onMap`) or REPLAY (`onReplay`) this
        /// level for more.</summary>
        public static Card Gate(float screenW, float screenH, string kitchen, string message, Action onMap, Action onReplay)
        {
            var c = new Card(screenW, screenH) { Column = true };
            c.Left.Add(new TitleItem(new CardArt.Title("NEXT KITCHEN", 26, "gold")) { Pop = new PopIn(60) });
            c.Left.Add(new TextItem(kitchen.ToUpperInvariant(), CardArt.Style(CardArt.Display, 18, "#8a3a0e", 0.6f)));
            c.Right.Add(new TextItem(message, CardArt.Style(CardArt.Heavy, 14, CardArt.INK), 6));
            c.Right.Add(new TextItem("Win levels with fewer mistakes, and quicker, for more.", CardArt.Style(CardArt.Heavy, 12, "#9a6a3a"), 6));
            c.Right.Add(new ButtonsItem(false, GameCards.Pair("white", "MAP", onMap), GameCards.Pair("gold", "REPLAY", onReplay)) { MarginTop = 6, Slide = new SlideIn(300) });
            return c;
        }

        // ---- the rows: an orange badge (30 dp, a 2 dp white ring), the heading (Fredoka 15) and the words (Nunito 12 on
        // 16) beside it, drawn on the card (they never move); the exported card's look.
        static readonly TextStyle Head = CardArt.Style(CardArt.Display, 15, "#8a3a0e");
        static readonly TextStyle Words = new TextStyle { Font = CardArt.Heavy, Size = 12, LineHeight = 16, Color = CardArt.INK };
        static readonly TextStyle Digit = CardArt.Style(CardArt.Display, 16, "#ffffff");
        const float BADGE = 30, TEXT_X = 40, ROW_GAP = 7;
        const string BADGE_BG = "#ff8a3d";
        const string HEART_D = "M12 20.6 C5.4 15.6 2.8 12.6 2.8 8.9 C2.8 6 5 3.9 7.6 3.9 C9.5 3.9 11 5 12 6.6 C13 5 14.5 3.9 16.4 3.9 C19 3.9 21.2 6 21.2 8.9 C21.2 12.6 18.6 15.6 12 20.6 Z";
        static string F(float v) => UiSvg.F(v);

        static void Badge(UiSvg s, string kind, float x, float y)
        {
            s.Box(x, y, BADGE, BADGE, new BoxStyle { Background = BADGE_BG, Radius = BADGE / 2, BorderWidth = 2, BorderColor = "#ffffff" });
            float cx = x + BADGE / 2, cy = y + BADGE / 2;
            string Icon(string d, float size) => $"<path d=\"{d}\" fill=\"#ffffff\" transform=\"translate({F(cx - size / 2)} {F(cy - size / 2)}) scale({F(size / 24)})\" stroke-linejoin=\"round\"/>";
            switch (kind)
            {
                case "star": s.Raw(Icon(CardArt.STAR_D, 17)); break;
                case "heart": s.Raw(Icon(HEART_D, 16)); break;
                case "clock":
                    s.Raw($"<ellipse cx=\"{F(cx)}\" cy=\"{F(cy + 1)}\" rx=\"8\" ry=\"8\" fill=\"#ffffff\"/>" +
                          $"<path d=\"M{F(cx)} {F(cy - 3.5f)} V{F(cy + 1)} L{F(cx + 3.2f)} {F(cy + 3)}\" stroke=\"{BADGE_BG}\" stroke-width=\"2.2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" fill=\"none\"/>" +
                          $"<path d=\"M{F(cx - 2.8f)} {F(cy - 9.6f)} H{F(cx + 2.8f)}\" stroke=\"#ffffff\" stroke-width=\"2.4\" stroke-linecap=\"round\"/>");
                    break;
                case "x":
                    // two white bars across, turned ±45° (Squishdoku's ✕ badge)
                    foreach (var a in new[] { 45, -45 })
                    {
                        s.Open($"transform=\"rotate({a} {F(cx)} {F(cy)})\"");
                        s.Box(cx - 6.5f, cy - 1.5f, 13, 3, new BoxStyle { Background = "#ffffff", Radius = 1.5f });
                        s.Close();
                    }
                    break;
                default: s.Text(kind, x, y + (BADGE - UiSvg.LineBox(Digit)) / 2, Digit, BADGE, 0.5f); break;
            }
        }

        /// <summary>The rows (Blitz's rules).</summary>
        public sealed class RulesItem : CardItem
        {
            readonly Rule[] _rules;
            readonly List<string>[] _lines;
            readonly float[] _rowY, _rowH;

            public RulesItem(Rule[] rules)
            {
                _rules = rules;
                _lines = new List<string>[rules.Length];
                _rowY = new float[rules.Length]; _rowH = new float[rules.Length];
            }

            // (drawn on the card)
            public override bool IsStatic => true;

            public override void Measure(float colW)
            {
                W = colW;
                float y = 0, headH = UiSvg.LineBox(Head);
                for (int i = 0; i < _rules.Length; i++)
                {
                    float tw = colW - TEXT_X;
                    _lines[i] = CardArt.Wrap(_rules[i].Text, Words, tw);
                    _rowY[i] = y;
                    _rowH[i] = Math.Max(BADGE + 2, headH + _lines[i].Count * Words.LineHeight);
                    y += _rowH[i] + (i < _rules.Length - 1 ? ROW_GAP : 0);
                }
                H = y;
            }

            public override void DrawStatic(UiSvg s)
            {
                float headH = UiSvg.LineBox(Head);
                for (int i = 0; i < _rules.Length; i++)
                {
                    float top = Y + _rowY[i];
                    Badge(s, _rules[i].Badge, X, top + (_rowH[i] - BADGE) / 2);
                    float textH = headH + _lines[i].Count * Words.LineHeight, ty = top + (_rowH[i] - textH) / 2;
                    s.Text(_rules[i].Title, X + TEXT_X, ty, Head);
                    for (int k = 0; k < _lines[i].Count; k++) s.Text(_lines[i][k], X + TEXT_X, ty + headH + k * Words.LineHeight, Words);
                }
            }
        }

        // a cut-out standing in a `size` dp square (its feet on the square's bottom, whatever its shape: xMidYMax meet)
        static string Cutout(string href, float size) => new UiSvg(size, size).Image(href, 0, 0, size, size, "xMidYMax meet").Markup;

    }
}
