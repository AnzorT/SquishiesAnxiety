// Squish Stack's rules cards (the user, 2026-12-12), built on the shared card (Ui/Cards Card) in place of the exported
// HOW TO PLAY (Resources/Hubs/rules-stack-*: its words still said cushions and MOVES 5 / 7):
//   HowToPlay  the hub's HOW TO PLAY (GameDef.NewRules): the title and four numbered rows on the left (Lift, Stack, Goal,
//              Par); the Par row's "3 stars" are three of the game's own squishies jumping for joy ("the image with 3
//              stars → 3 creatures jumping for joy", GAMES.md: "staggered hops"); LATER LEVELS ADD and GOT IT! on the
//              right
//   Blitz      opening BLITZ MODE: its rules in one column (no clock, CLEARED and BEST, a mistake ends the run, the save)
//              and START, which begins the countdown (GAMES.md: "each time Blitz starts, show a short instructions card")
// The rows are drawn once, on the card itself; the jumping squishies are their cut-outs (Stack/art, as the game draws
// them), each drawn once into its own layer and moved by its transform every frame (OPTIMIZATION.md 1: no redraws).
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

        static readonly Rule[] HOW =
        {
            new Rule("1", "Lift", "Tap a stump to lift the squishy on top. Or drag it."),
            new Rule("2", "Stack", "Tap another stump to put it there. A big squishy can never sit on a smaller one!"),
            new Rule("3", "Goal", "Get everyone onto the ★ stump, or make the stumps look like the GOAL card."),
            new Rule("star", "Par", "MOVES and PAR at the top. Finish within PAR: all 3 jump for joy!"),
        };

        static readonly (string lead, string color, string text)[] LATER =
        {
            ("GOAL CARD", "#e01e4a", "From level " + Levels.PICTURE_FROM + ": match a picture, not just one tower."),
            ("4 STUMPS", "#e01e4a", "Later on, an extra stump and more squishies."),
            ("HINT", "#e01e4a", "Shows the next best move, for an ad and one star."),
            ("BLITZ MODE", "#0b5fa8", "Puzzle after puzzle, no clock. A big one on a smaller one is GAME OVER, unless you save the run."),
        };

        static readonly Rule[] BLITZ =
        {
            new Rule("bolt", "Puzzle after puzzle", "No clock and no hints: take your time on each one."),
            new Rule("star", "CLEARED and BEST", "Each puzzle you clear adds 1 to CLEARED. Beat your BEST!"),
            new Rule("x", "One mistake ends the run", "A big squishy on a smaller one is GAME OVER."),
            new Rule("heart", "Save the run", "Once with an ad, or with gems, and go on from that puzzle."),
        };

        /// <summary>HOW TO PLAY. `joy`: the three squishies that jump for joy (cut-outs: Stack/art), or null for none.</summary>
        public static Card HowToPlay(float screenW, float screenH, Squishy[] joy, Action onClose)
        {
            var c = new Card(screenW, screenH);
            c.Left.Add(new TitleItem(new CardArt.Title("HOW TO PLAY", 26, "gold")));
            c.Left.Add(new RulesItem(HOW, joy != null && joy.Length >= 3 ? joy : null, HOW.Length - 1));
            c.Right.Add(new LaterItem());
            c.Right.Add(new ButtonsItem(false, new CardButton(new CardArt.ButtonLook("gold", "GOT IT!", 18, 22, 12), onClose)) { MarginTop = 8 });
            return c;
        }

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
        // 16) beside it; drawn on the card (they never move). A `joy` row keeps JOY_W at its right for the three squishies.
        static readonly TextStyle Head = CardArt.Style(CardArt.Display, 15, "#8a3a0e");
        static readonly TextStyle Words = new TextStyle { Font = CardArt.Heavy, Size = 12, LineHeight = 16, Color = CardArt.INK };
        static readonly TextStyle Digit = CardArt.Style(CardArt.Display, 16, "#ffffff");
        const float BADGE = 30, TEXT_X = 40, ROW_GAP = 8, JOY_W = 112;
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

        /// <summary>The rows; `joy` (three cut-outs) hop at the right of row `joyRow`.</summary>
        public sealed class RulesItem : CardItem
        {
            readonly Rule[] _rules;
            readonly Squishy[] _joy;
            readonly int _joyRow;
            readonly List<string>[] _lines;
            readonly float[] _rowY, _rowH;
            readonly Joy _hops;

            public RulesItem(Rule[] rules, Squishy[] joy = null, int joyRow = -1)
            {
                _rules = rules; _joy = joy; _joyRow = joy != null ? joyRow : -1;
                _lines = new List<string>[rules.Length];
                _rowY = new float[rules.Length]; _rowH = new float[rules.Length];
                if (_joy != null) _hops = new Joy(this, _joy);
            }

            // (static: drawn on the card; the jumping squishies are layers of their own all the same)
            public override bool IsStatic => true;

            public override void Measure(float colW)
            {
                W = colW;
                float y = 0, headH = UiSvg.LineBox(Head);
                for (int i = 0; i < _rules.Length; i++)
                {
                    float tw = colW - TEXT_X - (i == _joyRow ? JOY_W : 0);
                    _lines[i] = CardArt.Wrap(_rules[i].Text, Words, tw);
                    _rowY[i] = y;
                    _rowH[i] = Math.Max(BADGE + 2, headH + _lines[i].Count * Words.LineHeight);
                    if (i == _joyRow) _rowH[i] = Math.Max(_rowH[i], Joy.H);
                    y += _rowH[i] + (i < _rules.Length - 1 ? ROW_GAP : 0);
                }
                H = y;
                if (_hops != null) _hops.Measure(colW - JOY_W, _rowY[_joyRow], _rowH[_joyRow]);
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

            public override void Mount() => _hops?.Mount();
            public override void Place(Affine card, float opacity) => _hops?.Place(card * Affine.Translate(X, Y), opacity);
        }

        // ---- three squishies jumping for joy: each one's cut-out over a soft shadow, hopping every HOP_MS (staggered by
        // STAGGER_MS): a crouch, up with a little stretch and a wiggle (left, then right, by turns), a squash as it lands,
        // a rest; a twinkle over its head at the top of each hop. Its clock: the screen's (Ticker.Default), from when the
        // card opened.
        sealed class Joy
        {
            public const float H = 66;
            const double HOP_MS = 1150, STAGGER_MS = 190, START_MS = 250;
            // (each about SIZE dp across: sqrt(w x h), so a round one and a tall one look as big; within MAX_W x MAX_H)
            static readonly float[] AT = { 0.17f, 0.5f, 0.83f }, SIZE = { 31, 35, 31 }, MAX_W = { 36, 42, 36 }, MAX_H = { 40, 46, 40 }, LIFT = { 13, 17, 13 };
            readonly Squishy[] _who;
            readonly CardLayer[] _body = new CardLayer[3], _shadow = new CardLayer[3], _twinkle = new CardLayer[3];
            readonly float[] _w = new float[3], _h = new float[3];
            float _x0, _ground, _span;
            Ticker _tk;
            double _t0;

            public Joy(CardItem item, Squishy[] who)
            {
                _who = who;
                // (paint order: the shadows, then the bodies, then the twinkles)
                for (int i = 0; i < 3; i++) _shadow[i] = new CardLayer("joy shadow " + i);
                for (int i = 0; i < 3; i++) _body[i] = new CardLayer("joy " + who[i].Key);
                for (int i = 0; i < 3; i++) _twinkle[i] = new CardLayer("joy twinkle " + i);
                item.Layers.AddRange(_shadow); item.Layers.AddRange(_body); item.Layers.AddRange(_twinkle);
            }

            /// <summary>The row's right part: from x0 (item-local), the row's top and height.</summary>
            public void Measure(float x0, float rowY, float rowH)
            {
                _x0 = x0; _span = JOY_W; _ground = rowY + rowH - 2;
                for (int i = 0; i < 3; i++)
                {
                    float ar = _who[i].Ar > 0 ? _who[i].Ar : 1;
                    _w[i] = Math.Min(SIZE[i] / (float)Math.Sqrt(ar), Math.Min(MAX_W[i], MAX_H[i] / ar)); _h[i] = _w[i] * ar;
                    var b = new UiSvg(_w[i], _h[i]);
                    b.Image(_who[i].Picture, 0, 0, _w[i], _h[i]);
                    _body[i].Set(b.Markup, _w[i], _h[i], 2);
                    var sh = new UiSvg(_w[i], 6);
                    sh.Raw($"<ellipse cx=\"{UiSvg.F(_w[i] / 2)}\" cy=\"3\" rx=\"{UiSvg.F(_w[i] * 0.42f)}\" ry=\"2.6\" fill=\"#5b3418\" fill-opacity=\"0.22\"/>");
                    _shadow[i].Set(sh.Markup, _w[i], 6, 1);
                    // two little gold twinkles (four-point stars)
                    var tw = new UiSvg(22, 12);
                    tw.Raw(Twinkle(5, 7, 4.5f) + Twinkle(16, 4, 3.5f));
                    _twinkle[i].Set(tw.Markup, 22, 12, 2);
                }
            }

            static string Twinkle(float cx, float cy, float r)
            {
                float k = r * 0.28f;
                string F(float v) => UiSvg.F(v);
                return $"<path d=\"M{F(cx)} {F(cy - r)} Q{F(cx + k)} {F(cy - k)} {F(cx + r)} {F(cy)} Q{F(cx + k)} {F(cy + k)} {F(cx)} {F(cy + r)} Q{F(cx - k)} {F(cy + k)} {F(cx - r)} {F(cy)} Q{F(cx - k)} {F(cy - k)} {F(cx)} {F(cy - r)} Z\" fill=\"#ffd23a\" stroke=\"#ffffff\" stroke-width=\"0.8\" stroke-linejoin=\"round\"/>";
            }

            public void Mount() { _tk = Ticker.Default; _t0 = _tk?.Now ?? 0; }

            public void Place(Affine m, float opacity)
            {
                double t = (_tk != null ? _tk.Now - _t0 : 0) - START_MS;
                for (int i = 0; i < 3; i++)
                {
                    double ti = t - i * STAGGER_MS;
                    double lift = 0, sx = 1, sy = 1, deg = 0, glow = 0;
                    if (ti > 0)
                    {
                        int n = (int)Math.Floor(ti / HOP_MS);
                        double u = ti / HOP_MS - n;
                        if (u < 0.16) { double k = Math.Sin(Math.PI * u / 0.16) * 0.13; sy = 1 - k; sx = 1 + k * 0.7; }
                        else if (u < 0.64)
                        {
                            double a = (u - 0.16) / 0.48;
                            lift = LIFT[i] * 4 * a * (1 - a);
                            double st = Math.Max(0, 1 - a * 2.5) * 0.09;
                            sy = 1 + st; sx = 1 - st * 0.6;
                            deg = ((n + i) % 2 == 0 ? 7 : -7) * Math.Sin(Math.PI * a);
                            glow = Math.Max(0, 1 - Math.Abs(a - 0.5) * 3);
                        }
                        else if (u < 0.78) { double k = Math.Sin(Math.PI * (u - 0.64) / 0.14) * 0.11; sy = 1 - k; sx = 1 + k * 0.7; }
                    }
                    float cx = _x0 + _span * AT[i];
                    // the body: about its feet (the middle of its bottom)
                    _body[i].Transform = m * Affine.Translate(cx, _ground - lift) * Affine.Rotate(deg) * Affine.ScaleBy(sx, sy) * Affine.Translate(-_w[i] / 2, -_h[i]);
                    _body[i].Opacity = opacity;
                    double ss = 1 - lift / LIFT[i] * 0.35;
                    _shadow[i].Transform = m * Affine.Translate(cx, _ground) * Affine.ScaleBy(ss, ss) * Affine.Translate(-_w[i] / 2, -3);
                    _shadow[i].Opacity = opacity * (float)(1 - lift / LIFT[i] * 0.4);
                    _twinkle[i].Transform = m * Affine.Translate(cx - 11, _ground - lift - _h[i] - 13);
                    _twinkle[i].Opacity = opacity * (float)glow;
                    _twinkle[i].Visible = glow > 0;
                }
            }
        }

        // ---- LATER LEVELS ADD: each entry's lead word (Fredoka 13, its colour) and its words after it on the same line,
        // wrapping under; drawn on the card
        sealed class LaterItem : CardItem
        {
            static readonly TextStyle Header = CardArt.Style(CardArt.Display, 15, "#a0662c", 1.2f);
            static readonly TextStyle Words = new TextStyle { Font = CardArt.Heavy, Size = 12, LineHeight = 16, Color = CardArt.INK };
            const float LEAD_GAP = 5, GAP = 7;
            readonly List<string>[] _lines = new List<string>[LATER.Length];
            readonly float[] _leadW = new float[LATER.Length];
            float _headH;

            static TextStyle Lead(string color) => new TextStyle { Font = CardArt.Display, Size = 13, LineHeight = 16, Color = color };

            public override void Measure(float colW)
            {
                W = colW;
                _headH = UiSvg.LineBox(Header);
                float y = _headH + 6;
                for (int i = 0; i < LATER.Length; i++)
                {
                    _leadW[i] = UiSvg.BoxWidth(LATER[i].lead, Lead(LATER[i].color));
                    _lines[i] = Wrap(LATER[i].text, colW - _leadW[i] - LEAD_GAP, colW);
                    y += _lines[i].Count * Words.LineHeight + (i < LATER.Length - 1 ? GAP : 0);
                }
                H = y;
            }

            // the words wrapped: the first line `first` wide (after the lead), the others `rest`
            static List<string> Wrap(string text, float first, float rest)
            {
                var lines = new List<string>();
                string line = null;
                foreach (var word in text.Split(' '))
                {
                    if (line == null) { line = word; continue; }
                    var next = line + " " + word;
                    if (UiSvg.BoxWidth(next, Words) <= (lines.Count == 0 ? first : rest) + 0.001f) line = next;
                    else { lines.Add(line); line = word; }
                }
                if (line != null) lines.Add(line);
                return lines;
            }

            public override void DrawStatic(UiSvg s)
            {
                s.Text("LATER LEVELS ADD", X, Y, Header, W, 0.5f);
                float y = Y + _headH + 6, leadTop = (Words.LineHeight - 16) / 2;
                for (int i = 0; i < LATER.Length; i++)
                {
                    var lead = Lead(LATER[i].color);
                    s.Text(LATER[i].lead, X, y + leadTop, lead);
                    for (int k = 0; k < _lines[i].Count; k++)
                        s.Text(_lines[i][k], X + (k == 0 ? _leadW[i] + LEAD_GAP : 0), y + k * Words.LineHeight, Words);
                    y += _lines[i].Count * Words.LineHeight + GAP;
                }
            }
        }
    }
}
