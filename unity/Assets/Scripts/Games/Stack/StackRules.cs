// Squish Stack's rules cards (the user, 2026-12-12), built on the shared card (Ui/Cards Card) in place of the exported
// HOW TO PLAY (Resources/Hubs/rules-stack-*: its words still said cushions and MOVES 5 / 7):
//   (HOW TO PLAY itself is develop's picture pages since the merge: StackHowTo, its 3 stars three squishies jumping.)
//   Blitz      opening BLITZ MODE: its rules in one column (no clock, CLEARED and BEST, a mistake ends the run, the save)
//              and START, which begins the countdown (GAMES.md: "each time Blitz starts, show a short instructions card")
// The rows are drawn once, on the card itself (OPTIMIZATION.md 1: no redraws).
// No UnityEngine here, so the cards run outside Unity as well.
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Vector;

namespace SquishSquad.Games.Stack
{
    public static class StackRules
    {
        /// <summary>A rule: its badge ("1".."9", or "star", "bolt", "x", "heart"), its heading and its words.</summary>
        public struct Rule
        {
            public string Badge, Title, Text;
            public Rule(string badge, string title, string text) { Badge = badge; Title = title; Text = text; }
        }

        static readonly Rule[] BLITZ =
        {
            new Rule("bolt", "Puzzle after puzzle", "No clock and no hints: take your time on each one."),
            new Rule("star", "CLEARED and BEST", "Each puzzle you clear adds 1 to CLEARED. Beat your BEST!"),
            new Rule("x", "One mistake ends the run", "A big squishy on a smaller one is GAME OVER."),
            new Rule("heart", "Save the run", "Once with an ad, or with gems, and go on from that puzzle."),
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

        // ---- the rows: an orange badge (30 dp, a 2 dp white ring), the heading (Fredoka 15) and the words (Nunito 12 on
        // 16) beside it; drawn on the card (they never move).
        static readonly TextStyle Head = CardArt.Style(CardArt.Display, 15, "#8a3a0e");
        static readonly TextStyle Words = new TextStyle { Font = CardArt.Heavy, Size = 12, LineHeight = 16, Color = CardArt.INK };
        static readonly TextStyle Digit = CardArt.Style(CardArt.Display, 16, "#ffffff");
        const float BADGE = 30, TEXT_X = 40, ROW_GAP = 8;
        const string BADGE_BG = "#ff8a3d";

        static void Badge(UiSvg s, string kind, float x, float y)
        {
            s.Box(x, y, BADGE, BADGE, new BoxStyle { Background = BADGE_BG, Radius = BADGE / 2, BorderWidth = 2, BorderColor = "#ffffff" });
            float cx = x + BADGE / 2, cy = y + BADGE / 2;
            string Icon(string d, float size) =>
                $"<path d=\"{d}\" fill=\"#ffffff\" transform=\"translate({UiSvg.F(cx - size / 2)} {UiSvg.F(cy - size / 2)}) scale({UiSvg.F(size / 24)})\" stroke-linejoin=\"round\"/>";
            switch (kind)
            {
                case "star": s.Raw(Icon(CardArt.STAR_D, 17)); break;
                case "bolt": s.Raw(Icon("M14 2 L5 13.6 H11.2 L9.6 22 L19 9.8 H12.9 Z", 17)); break;
                case "heart": s.Raw(Icon("M12 20.6 C5.4 15.6 2.8 12.6 2.8 8.9 C2.8 6 5 3.9 7.6 3.9 C9.5 3.9 11 5 12 6.6 C13 5 14.5 3.9 16.4 3.9 C19 3.9 21.2 6 21.2 8.9 C21.2 12.6 18.6 15.6 12 20.6 Z", 16)); break;
                case "x":
                    // two white bars across, turned ±45° (Squishdoku's ✕ badge)
                    foreach (var a in new[] { 45, -45 })
                    {
                        s.Open($"transform=\"rotate({a} {UiSvg.F(cx)} {UiSvg.F(cy)})\"");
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

            // (static: drawn on the card)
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
    }
}
