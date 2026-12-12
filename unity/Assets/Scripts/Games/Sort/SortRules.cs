// Squish Sort's rules cards (the user, 2026-12-12), on the shared card (Ui/Cards Card) in place of the exported HOW TO
// PLAY (Resources/Hubs/rules-sort-*):
//   HowToPlay  the hub's HOW TO PLAY (GameDef.HowToPlay): the title and the main game's four rows on the left (Look!,
//              Shake!, Sort!, Careful), the last one's "3 stars" now three of the fridge's squishies jumping for joy (the
//              user: "there is 1 image that shows 3 stars but we don't have stars we have creatures, update it"); on the
//              right only the twists the player has met, and GOT IT! (the user: "in how to play only include instructions
//              for the main game ... it should be shown at the 1st level that this already starts in and only then, add
//              it to the how to play manual")
//   Twist      a twist met for the first time (SortLevel.Cards.cs): NEW TWIST!, its name, a little moving picture of it
//              (the level's own squishies and food), its words, GOT IT!
//   Blitz      opening BLITZ MODE: its rules (each round on its own clock, CLEARED and BEST, a mistake or the clock ends
//              the run, the save) and START, which begins the countdown (the user: "each time we start blitz mode, we will
//              display instructions for it specifically")
//   Gate       NEXT on a kitchen's last level while the next kitchen wants more stars (Games/Shared/StarGate): MAP / REPLAY
// The rows and panels are drawn once, on the card itself; the moving squishies and food are each a layer of their own,
// drawn once and moved by its transform every frame (OPTIMIZATION.md 1: no redraws, no group opacity). No UnityEngine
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

        // src/sort/Cards.js RULES without Clutter (a twist now: "food"), the stars now the three jumping for joy
        static readonly Rule[] HOW =
        {
            new Rule("1", "Look!", "The doors open for a few seconds. Remember which spot each squishy sits on."),
            new Rule("2", "Shake!", "The doors shut, it shakes and jumps, and everyone tumbles out."),
            new Rule("3", "Sort!", "Drag each squishy back to its spot, or tap it and then tap the spot."),
            new Rule("heart", "Careful", $"{Levels.HEARTS} mistakes and it's over. No mistakes and a quick sort: all 3 jump for joy!"),
        };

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

        /// <summary>HOW TO PLAY. `joy`: the three squishies that jump for joy (cut-outs, Resources paths), or null for none;
        /// `met`: the twists the player has met (Levels.TwistMet), in Levels.TWIST_KEYS order.</summary>
        public static Card HowToPlay(float screenW, float screenH, string[] joy, IList<string> met, Action onClose)
        {
            var c = new Card(screenW, screenH);
            c.Left.Add(new TitleItem(new CardArt.Title("HOW TO PLAY", 26, "gold")));
            c.Left.Add(new RulesItem(HOW, joy != null && joy.Length >= 3 ? joy : null, HOW.Length - 1));
            c.Right.Add(new TwistsItem(met));
            c.Right.Add(new ButtonsItem(false, new CardButton(new CardArt.ButtonLook("gold", "GOT IT!", 18, 22, 12), onClose)) { MarginTop = 8 });
            return c;
        }

        /// <summary>A twist met for the first time (Levels.TWIST_KEYS): `who`, the level's squishies to show it with (cut-outs:
        /// decoys, two that belong then the impostor; swaps, two; mixed, one), `food` the level's food drawings (64 x 64
        /// markup, Resources/Sort/props.json); GOT IT! (`onGotIt`) closes it.</summary>
        public static Card Twist(float screenW, float screenH, string twist, string[] who, string[] food, Action onGotIt)
        {
            var (name, color, text) = TWISTS[twist];
            var c = new Card(screenW, screenH) { Column = true };
            c.Left.Add(new TitleItem(new CardArt.Title("NEW TWIST!", 26, "pink")) { Pop = new PopIn(60) });
            c.Left.Add(new TextItem(name, CardArt.Style(CardArt.Display, 19, color, 0.8f)));
            c.Left.Add(new TwistPic(twist, who ?? new string[0], food ?? new string[0]) { MarginTop = 4, MarginBottom = 4 });
            c.Right.Add(new TextItem(text, new TextStyle { Font = CardArt.Heavy, Size = 14, LineHeight = 19, Color = CardArt.INK }, 10));
            c.Right.Add(new ButtonsItem(false, new CardButton(new CardArt.ButtonLook("gold", "GOT IT!", 18, 30, 10), onGotIt)) { MarginTop = 6, Slide = new SlideIn(260) });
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
        // 16) beside it, drawn on the card (they never move); the exported card's look. A `joy` row keeps JOY_W at its
        // right for the three squishies.
        static readonly TextStyle Head = CardArt.Style(CardArt.Display, 15, "#8a3a0e");
        static readonly TextStyle Words = new TextStyle { Font = CardArt.Heavy, Size = 12, LineHeight = 16, Color = CardArt.INK };
        static readonly TextStyle Digit = CardArt.Style(CardArt.Display, 16, "#ffffff");
        const float BADGE = 30, TEXT_X = 40, ROW_GAP = 7, JOY_W = 104;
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

        /// <summary>The rows; `joy` (three cut-outs) hop at the right of row `joyRow`.</summary>
        public sealed class RulesItem : CardItem
        {
            readonly Rule[] _rules;
            readonly int _joyRow;
            readonly List<string>[] _lines;
            readonly float[] _rowY, _rowH;
            readonly Joy _hops;

            public RulesItem(Rule[] rules, string[] joy = null, int joyRow = -1)
            {
                _rules = rules; _joyRow = joy != null ? joyRow : -1;
                _lines = new List<string>[rules.Length];
                _rowY = new float[rules.Length]; _rowH = new float[rules.Length];
                if (joy != null) _hops = new Joy(this, joy);
            }

            // (drawn on the card; the jumping squishies are layers of their own all the same)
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

        // a cut-out standing in a `size` dp square (its feet on the square's bottom, whatever its shape: xMidYMax meet)
        static string Cutout(string href, float size) => new UiSvg(size, size).Image(href, 0, 0, size, size, "xMidYMax meet").Markup;
        static string Shadow(float w) => new UiSvg(w, 6).Raw($"<ellipse cx=\"{F(w / 2)}\" cy=\"3\" rx=\"{F(w * 0.36f)}\" ry=\"2.6\" fill=\"#5b3418\" fill-opacity=\"0.22\"/>").Markup;

        // ---- three squishies jumping for joy (the Careful row): each one's cut-out over a soft shadow, hopping every
        // HOP_MS (staggered by STAGGER_MS): a crouch, up with a little stretch and a wiggle (left, then right, by turns), a
        // squash as it lands, a rest; a twinkle over its head at the top of each hop. Its clock: the screen's
        // (Ticker.Default), from when the card opened.
        sealed class Joy
        {
            public const float H = 64;
            const double HOP_MS = 1150, STAGGER_MS = 190, START_MS = 250;
            static readonly float[] AT = { 0.17f, 0.5f, 0.83f }, SIZE = { 34, 40, 34 }, LIFT = { 13, 17, 13 };
            readonly string[] _who;
            readonly CardLayer[] _body = new CardLayer[3], _shadow = new CardLayer[3], _twinkle = new CardLayer[3];
            float _x0, _ground;
            Ticker _tk;
            double _t0;

            public Joy(CardItem item, string[] who)
            {
                _who = who;
                // (paint order: the shadows, then the bodies, then the twinkles)
                for (int i = 0; i < 3; i++) _shadow[i] = new CardLayer("joy shadow " + i);
                for (int i = 0; i < 3; i++) _body[i] = new CardLayer("joy " + i);
                for (int i = 0; i < 3; i++) _twinkle[i] = new CardLayer("joy twinkle " + i);
                item.Layers.AddRange(_shadow); item.Layers.AddRange(_body); item.Layers.AddRange(_twinkle);
            }

            /// <summary>The row's right part: from x0 (item-local), the row's top and height.</summary>
            public void Measure(float x0, float rowY, float rowH)
            {
                _x0 = x0; _ground = rowY + rowH - 3;
                for (int i = 0; i < 3; i++)
                {
                    _body[i].Set(Cutout(_who[i], SIZE[i]), SIZE[i], SIZE[i], 2);
                    _shadow[i].Set(Shadow(SIZE[i]), SIZE[i], 6, 1);
                    // two little gold twinkles (four-point stars)
                    _twinkle[i].Set(new UiSvg(22, 12).Raw(Twinkle(5, 7, 4.5f) + Twinkle(16, 4, 3.5f)).Markup, 22, 12, 2);
                }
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
                    float cx = _x0 + JOY_W * AT[i], s = SIZE[i];
                    // the body: about its feet (the middle of its bottom)
                    _body[i].Transform = m * Affine.Translate(cx, _ground - lift) * Affine.Rotate(deg) * Affine.ScaleBy(sx, sy) * Affine.Translate(-s / 2, -s);
                    _body[i].Opacity = opacity;
                    double ss = 1 - lift / LIFT[i] * 0.35;
                    _shadow[i].Transform = m * Affine.Translate(cx, _ground) * Affine.ScaleBy(ss, ss) * Affine.Translate(-s / 2, -3);
                    _shadow[i].Opacity = opacity * (float)(1 - lift / LIFT[i] * 0.4);
                    _twinkle[i].Transform = m * Affine.Translate(cx - 11, _ground - lift - s * 0.9f - 12);
                    _twinkle[i].Opacity = opacity * (float)glow;
                    _twinkle[i].Visible = glow > 0;
                }
            }
        }

        static string Twinkle(float cx, float cy, float r)
        {
            float k = r * 0.28f;
            return $"<path d=\"M{F(cx)} {F(cy - r)} Q{F(cx + k)} {F(cy - k)} {F(cx + r)} {F(cy)} Q{F(cx + k)} {F(cy + k)} {F(cx)} {F(cy + r)} Q{F(cx - k)} {F(cy + k)} {F(cx - r)} {F(cy)} Q{F(cx - k)} {F(cy - k)} {F(cx)} {F(cy - r)} Z\" fill=\"#ffd23a\" stroke=\"#ffffff\" stroke-width=\"0.8\" stroke-linejoin=\"round\"/>";
        }

        // ---- HOW TO PLAY's right column: the twists the player has met (each one's name in its colour, its words after it
        // on the same line, wrapping under), and a line on the ones still to come; drawn on the card
        sealed class TwistsItem : CardItem
        {
            static readonly TextStyle Header = CardArt.Style(CardArt.Display, 15, "#a0662c", 1.2f);
            static readonly TextStyle Note = new TextStyle { Font = CardArt.Heavy, Size = 12, LineHeight = 16, Color = "#9a6a3a" };
            const float LEAD_GAP = 5, GAP = 7;
            readonly List<string> _met = new List<string>();
            readonly List<List<string>> _lines = new List<List<string>>();
            readonly List<float> _leadW = new List<float>();
            List<string> _note;
            float _headH;

            public TwistsItem(IList<string> met) { if (met != null) foreach (var k in met) if (TWISTS.ContainsKey(k)) _met.Add(k); }

            static TextStyle Lead(string color) => new TextStyle { Font = CardArt.Display, Size = 13, LineHeight = 16, Color = color };

            public override void Measure(float colW)
            {
                W = colW;
                _headH = UiSvg.LineBox(Header);
                _lines.Clear(); _leadW.Clear();
                float y = _headH + 6;
                foreach (var k in _met)
                {
                    var (name, color, text) = TWISTS[k];
                    float lw = UiSvg.BoxWidth(name, Lead(color));
                    _leadW.Add(lw);
                    var l = Wrap(text, colW - lw - LEAD_GAP, colW);
                    _lines.Add(l);
                    y += l.Count * Words.LineHeight + GAP;
                }
                string note = _met.Count == 0 ? "Later levels add twists. Each one is explained the first time you meet it, then it's listed here."
                    : _met.Count < TWISTS.Count ? "More twists to come: each one is explained when you meet it." : null;
                _note = note != null ? CardArt.Wrap(note, Note, colW) : new List<string>();
                H = y + _note.Count * Note.LineHeight - (_note.Count == 0 ? GAP : 0);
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
                s.Text(_met.Count == 0 ? "TWISTS" : "TWISTS YOU'VE MET", X, Y, Header, W, 0.5f);
                float y = Y + _headH + 6, leadTop = (Words.LineHeight - 16) / 2;
                for (int i = 0; i < _met.Count; i++)
                {
                    var (name, color, _) = TWISTS[_met[i]];
                    s.Text(name, X, y + leadTop, Lead(color));
                    for (int k = 0; k < _lines[i].Count; k++)
                        s.Text(_lines[i][k], X + (k == 0 ? _leadW[i] + LEAD_GAP : 0), y + k * Words.LineHeight, Words);
                    y += _lines[i].Count * Words.LineHeight + GAP;
                }
                for (int k = 0; k < _note.Count; k++) s.Text(_note[k], X, y + k * Note.LineHeight, Note, W, 0.5f);
            }
        }

        // ---- a twist's little picture: a cream panel (drawn on the card) with the level's own squishies or food moving on
        // it, each a layer drawn once and moved by its transform (Ticker.Default, from when the card opened):
        //   food    three bits of food on a shelf, knocked one spot along by a shake every FOOD_MS
        //   decoys  three in the tray: the last is the impostor, wiggling under a red ? (and two that belong, still)
        //   swaps   two on their spots trading places (one hops over the other) every SWAP_MS
        //   mixed   one wobbling on the wrong spot, then hopping home (its ghost there) with a tick; again every MIX_MS
        sealed class TwistPic : CardItem
        {
            const float PW = 236, PH = 80, SZ = 44, CELL = 54, GROUND = PH - 14;
            const double FOOD_MS = 1500, SWAP_MS = 1900, MIX_MS = 2600, WIG_MS = 1700, START_MS = 350;
            readonly string _twist;
            readonly string[] _who, _food;
            readonly List<CardLayer> _bits = new List<CardLayer>();
            CardLayer _mark, _ghost, _tick;
            float _px;
            Ticker _tk;
            double _t0;

            public TwistPic(string twist, string[] who, string[] food)
            {
                _twist = twist; _who = who; _food = food;
                if (twist == "mixed") _ghost = Layer("twist ghost");
                int n = twist == "food" ? Math.Min(3, food.Length) : twist == "decoys" ? Math.Min(3, who.Length) : twist == "swaps" ? Math.Min(2, who.Length) : Math.Min(1, who.Length);
                for (int i = 0; i < n; i++) _bits.Add(Layer("twist " + i));
                if (twist == "decoys") _mark = Layer("twist mark");
                if (twist == "mixed") _tick = Layer("twist tick");
            }

            public override bool IsStatic => true;

            static readonly float[] AT3 = { 0.22f, 0.5f, 0.78f }, AT2 = { 0.3f, 0.7f };
            float SpotX(int i, int n) => _px + PW * (n == 3 ? AT3[i] : n == 2 ? AT2[i] : 0.5f);

            public override void Measure(float colW)
            {
                W = colW; H = PH;
                _px = (float)Math.Round((colW - PW) / 2);
                for (int i = 0; i < _bits.Count; i++)
                {
                    if (_twist == "food") _bits[i].Set($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"40\" height=\"40\" viewBox=\"0 0 64 64\">{_food[i]}</svg>", 40, 40, 2);
                    else _bits[i].Set(Cutout(_who[i], SZ), SZ, SZ, 2);
                }
                if (_ghost != null && _who.Length > 0) _ghost.Set(Cutout(_who[0], SZ), SZ, SZ, 2);
                if (_mark != null)
                {
                    var s = new UiSvg(22, 22);
                    s.Box(0, 0, 22, 22, new BoxStyle { Background = "#e01e4a", Radius = 11, BorderWidth = 2, BorderColor = "#ffffff" });
                    s.Text("?", 0, (22 - UiSvg.LineBox(Digit)) / 2, Digit, 22, 0.5f);
                    _mark.Set(s.Markup, 22, 22, 2);
                }
                if (_tick != null)
                {
                    var s = new UiSvg(20, 20);
                    s.Box(0, 0, 20, 20, new BoxStyle { Background = "#3ddc97", Radius = 10, BorderWidth = 2, BorderColor = "#ffffff" });
                    s.Raw("<path d=\"M5.5 10.5 L8.8 13.6 L14.6 6.8\" stroke=\"#ffffff\" stroke-width=\"2.6\" stroke-linecap=\"round\" stroke-linejoin=\"round\" fill=\"none\"/>");
                    _tick.Set(s.Markup, 20, 20, 2);
                }
            }

            public override void DrawStatic(UiSvg s)
            {
                float x0 = X + _px, y0 = Y;
                s.Box(x0, y0, PW, PH, new BoxStyle { Background = "#fff4e0", Radius = 16, BorderWidth = 2, BorderColor = "#f0cf9a" });
                int n = _bits.Count;
                if (_twist == "food")
                {
                    // a shelf, and the shake's lines at either end
                    s.Box(x0 + 14, y0 + GROUND, PW - 28, 4, new BoxStyle { Background = "#e3c08e", Radius = 2 });
                    foreach (var (ex, dir) in new[] { (x0 + 14f, -1f), (x0 + PW - 14f, 1f) })
                        for (int k = 0; k < 2; k++)
                            s.Raw($"<path d=\"M{F(ex + dir * (3 + 5 * k))} {F(y0 + 24 + 4 * k)} Q{F(ex + dir * (7 + 5 * k))} {F(y0 + 36 + 4 * k)} {F(ex + dir * (3 + 5 * k))} {F(y0 + 48 + 4 * k)}\" stroke=\"#d9a066\" stroke-width=\"2.2\" stroke-linecap=\"round\" fill=\"none\"/>");
                    return;
                }
                // the spots (the tray's cells for the impostors; the fridge's spots, dashed, for the rest)
                for (int i = 0; i < Math.Max(n, _twist == "mixed" ? 2 : 0); i++)
                {
                    float cx = X + (_twist == "mixed" ? SpotX(i, 2) : SpotX(i, n));
                    bool dashed = _twist != "decoys";
                    s.Box(cx - CELL / 2, y0 + GROUND - CELL + 6, CELL, CELL, new BoxStyle { Background = dashed ? null : "rgba(255,255,255,0.75)", Radius = 12, BorderWidth = 2, BorderColor = dashed ? "#e3b878" : "#f0d6aa", Dashed = dashed });
                }
                if (_twist == "swaps" || _twist == "mixed")
                {
                    // the way it goes: an arrow in the gap between the spots (both ways for a swap)
                    float a = X + SpotX(_twist == "mixed" ? 1 : 0, 2), b = X + SpotX(_twist == "mixed" ? 0 : 1, 2), ty = y0 + GROUND - CELL / 2 + 6;
                    string ink = _twist == "swaps" ? "#7b3fc4" : "#d9600b";
                    float dir = b > a ? 1 : -1, sa = a + dir * (CELL / 2 + 7), sb = b - dir * (CELL / 2 + 7);
                    s.Raw($"<path d=\"M{F(sa)} {F(ty)} H{F(sb)}\" stroke=\"{ink}\" stroke-width=\"3\" stroke-linecap=\"round\" fill=\"none\"/>");
                    string Head(float hx, float d) => $"<path d=\"M{F(hx - d * 6)} {F(ty - 6)} L{F(hx)} {F(ty)} L{F(hx - d * 6)} {F(ty + 6)}\" stroke=\"{ink}\" stroke-width=\"3\" stroke-linecap=\"round\" stroke-linejoin=\"round\" fill=\"none\"/>";
                    s.Raw(Head(sb, dir));
                    if (_twist == "swaps") s.Raw(Head(sa, -dir));
                }
            }

            public override void Mount() { _tk = Ticker.Default; _t0 = _tk?.Now ?? 0; }

            static double Ease(double a) => a < 0.5 ? 2 * a * a : 1 - 2 * (1 - a) * (1 - a);

            public override void Place(Affine card, float opacity)
            {
                var m = card * Affine.Translate(X, Y);
                double t = Math.Max(0, (_tk != null ? _tk.Now - _t0 : 0) - START_MS);
                // a bit standing at (cx, ground - lift), turned `deg` about its feet
                void Stand(CardLayer l, float size, double cx, double lift, double deg, float o, double sx = 1, double sy = 1)
                {
                    l.Transform = m * Affine.Translate(cx, GROUND - lift) * Affine.Rotate(deg) * Affine.ScaleBy(sx, sy) * Affine.Translate(-size / 2, -size);
                    l.Opacity = opacity * o;
                }
                int n = _bits.Count;
                switch (_twist)
                {
                    case "food":
                    {
                        int c = (int)Math.Floor(t / FOOD_MS);
                        double u = t / FOOD_MS - c, a = Math.Min(1, u / 0.32);
                        for (int i = 0; i < n; i++)
                        {
                            float from = SpotX((i + c) % n, n), to = SpotX((i + c + 1) % n, n);
                            double moving = t > 0 && u < 0.32 ? 1 : 0;
                            double x = moving > 0 ? from + (to - from) * Ease(a) : to;
                            double lift = moving * 16 * Math.Sin(Math.PI * a), deg = moving * (i % 2 == 0 ? 28 : -24) * Math.Sin(Math.PI * a);
                            if (t <= 0) x = SpotX(i, n);
                            Stand(_bits[i], 40, x, lift - 2, deg + (i - 1) * 6, 1);
                        }
                        break;
                    }
                    case "decoys":
                    {
                        double u = t % WIG_MS / WIG_MS;
                        double wig = u < 0.36 ? Math.Sin(u / 0.36 * Math.PI * 4) * 9 * Math.Sin(u / 0.36 * Math.PI) : 0;
                        for (int i = 0; i < n; i++)
                        {
                            double bob = i < n - 1 ? 1.5 * Math.Sin((t / 900 + i * 0.7) * Math.PI) : 0;
                            Stand(_bits[i], SZ, SpotX(i, n), 4 + Math.Max(0, bob), i == n - 1 ? wig : 0, 1);
                        }
                        if (_mark != null && n > 0)
                        {
                            double pop = u < 0.12 ? 0.6 + 0.5 * Math.Sin(u / 0.12 * Math.PI / 2) : u < 0.2 ? 1.1 - 0.1 * (u - 0.12) / 0.08 : 1;
                            float mx = SpotX(n - 1, n) + SZ / 2 - 6, my = GROUND - SZ - 2;
                            _mark.Transform = m * Affine.Translate(mx, my) * Affine.ScaleBy(pop, pop) * Affine.Translate(-11, -11);
                            _mark.Opacity = opacity;
                        }
                        break;
                    }
                    case "swaps":
                    {
                        int c = (int)Math.Floor(t / SWAP_MS);
                        double u = t / SWAP_MS - c, a = Math.Min(1, u / 0.42);
                        bool moving = t > 0 && u < 0.42;
                        for (int i = 0; i < n; i++)
                        {
                            float from = SpotX((i + c) % 2, 2), to = SpotX((i + c + 1) % 2, 2);
                            double x = moving ? from + (to - from) * Ease(a) : to, lift = moving ? (i == c % 2 ? 26 : 8) * Math.Sin(Math.PI * a) : 0;
                            if (t <= 0) x = SpotX(i, 2);
                            Stand(_bits[i], SZ, x, 4 + lift, moving ? (to > from ? 8 : -8) * Math.Sin(Math.PI * a) : 0, 1);
                        }
                        break;
                    }
                    case "mixed":
                    {
                        double u = t % MIX_MS / MIX_MS;
                        float wrong = SpotX(1, 2), home = SpotX(0, 2);
                        if (_ghost != null) Stand(_ghost, SZ, home, 4, 0, 0.28f);
                        if (n == 0) break;
                        double x = wrong, lift = 0, deg = 0, o = 1, tick = 0;
                        if (u < 0.42) deg = 10 * Math.Sin(u / 0.42 * Math.PI * 3);
                        else if (u < 0.66) { double a = (u - 0.42) / 0.24; x = wrong + (home - wrong) * Ease(a); lift = 22 * Math.Sin(Math.PI * a); deg = -8 * Math.Sin(Math.PI * a); }
                        else { x = home; tick = Math.Min(1, (u - 0.66) / 0.06); o = u > 0.9 ? Math.Max(0, 1 - (u - 0.9) / 0.1) : 1; }
                        Stand(_bits[0], SZ, x, 4 + lift, deg, (float)o);
                        if (_tick != null)
                        {
                            double k = tick * (u > 0.9 ? Math.Max(0, 1 - (u - 0.9) / 0.1) : 1);
                            _tick.Transform = m * Affine.Translate(home + SZ / 2 - 4, GROUND - SZ) * Affine.ScaleBy(Math.Max(0.01, k), Math.Max(0.01, k)) * Affine.Translate(-10, -10);
                            _tick.Opacity = opacity * (float)k;
                            _tick.Visible = k > 0;
                        }
                        break;
                    }
                }
            }
        }
    }
}
