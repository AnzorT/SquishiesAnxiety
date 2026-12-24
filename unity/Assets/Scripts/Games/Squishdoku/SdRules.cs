// HOW TO PLAY (src/squishdoku/Rules.js) in landscape: the title, a solved 5×5 drawn small (engine.js makePuzzle, seed
// 20261022: its patches' cushions, the player's creatures on the solution), three creatures jumping for joy (PERFECT = 3
// ★) and GOT IT! on the left; the rules on the right, each sliding in 70 ms after the last. Built on the shared card
// (Ui/Cards Card). No UnityEngine here.
// (2026-12-12, the user: "the instructions now need to be updated especially the part of how they get a 3 star perfect
// score"): tap places, hold marks ✕ (no MARK tool), three hearts on every level, the stars as Levels.StarsFor gives them,
// the stars opening the next room (StarGate), the save; Blitz's own rules show as a run starts. The creatures are their
// current look (Characters/still), and the 3-star picture is three of them hopping (GAMES.md: the how-to-play pictures).
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Vector;

namespace SquishSquad.Games.Squishdoku
{
    public static class SdRules
    {
        static readonly string[] CUSHIONS = { "magenta", "sky", "gold", "violet", "emerald", "tangerine", "sapphire", "teal", "ruby" };
        static readonly (string key, string text)[] RULES =
        {
            ("1", "One creature in every ROW, COLUMN and coloured PATCH."),
            ("2", "Creatures can't TOUCH, not even at a corner."),
            ("✕", "TAP a cushion to place a creature. HOLD it to mark ✕ where none can go (tap a ✕ to clear it)."),
            ("♥", "3 HEARTS: a wrong creature costs one. Out of hearts or time? SAVE the level with an ad or gems."),
            ("★", "No mistakes and no ✕ = PERFECT: 3 ★ and triple coins. Used ✕? Beat the ★ on the clock for 3 or 2 ★. A mistake: 1 ★."),
            ("lock", "Your ★ open the next room."),
            ("⚡", "BLITZ: board after board, each on a short clock. Its rules show as a run starts."),
        };

        /// <summary>The card. `roster`: the player's creatures; `headOf`: a creature's board head (Resources path), or null
        /// for its still.</summary>
        public static Card Card(float screenW, float screenH, SdCreature[] roster, Func<SdCreature, string> headOf, Action onClose)
        {
            var c = new Card(screenW, screenH) { RetriggerOnHide = true };
            c.Left.Add(new TitleItem(new CardArt.Title("HOW TO PLAY", 26, "pink")) { Pop = new PopIn(40) });
            c.Left.Add(new MiniBoardItem(roster, headOf, 112) { Pop = new PopIn(140) });
            c.Left.Add(new JoyItem(roster) { Pop = new PopIn(240), MarginTop = 2 });
            c.Left.Add(new ButtonsItem(false, new CardButton(new CardArt.ButtonLook("gold", "GOT IT!", 18, 30, 9)   /* develop: the app's gold (2026-11-16) */, onClose)) { MarginTop = 4 });
            c.Right.Add(new RulesItem());
            return c;
        }

        /// <summary>Rules.js MiniBoard: the solved board in a 2.5 dp brown rim, cells size / 5.</summary>
        public sealed class MiniBoardItem : CardItem
        {
            readonly CardLayer _layer;
            readonly float _size;
            readonly SdCreature[] _roster;
            readonly Func<SdCreature, string> _headOf;
            public MiniBoardItem(SdCreature[] roster, Func<SdCreature, string> headOf, float size) { _roster = roster ?? new SdCreature[0]; _headOf = headOf; _size = size; _layer = Layer("mini board"); }
            public override bool IsStatic => false;
            public override void Measure(float colW)
            {
                W = H = _size + 8;
                var p = Engine.MakePuzzle(5, 0, 20261022);
                float cs = _size / p.N;
                var s = new UiSvg(W, H);
                s.Box(0, 0, W, H, new BoxStyle { Background = "#f3e6d4", Radius = 12 });
                var clip = s.NewId("mb");
                s.Def($"<clipPath id=\"{clip}\"><path d=\"{UiSvg.RRect(2.5f, 2.5f, W - 5, H - 5, new[] { 9.5f, 9.5f, 9.5f, 9.5f })}\"/></clipPath>");
                s.Open($"clip-path=\"url(#{clip})\"");
                for (int cell = 0; cell < p.N * p.N; cell++)
                {
                    int r = cell / p.N, col = cell % p.N, reg = p.Regions[cell];
                    // (absolutely placed in the rim's padding box: 2.5 in)
                    float x = 2.5f + 4 + col * cs, y = 2.5f + 4 + r * cs;
                    s.Image("Squishdoku/cushions/" + CUSHIONS[reg % CUSHIONS.Length], x, y, cs, cs);
                    if (p.Solution[r] == col && _roster.Length > 0)
                    {
                        // (the creature's current look, standing in its cell: 2026-12-12; its old head when it has no still)
                        var c = _roster[(reg * 5 + 3) % _roster.Length];
                        if (c.Still != null) s.Image(c.Still, x + cs * 0.06f, y + cs * 0.02f, cs * 0.88f, cs * 0.88f, "xMidYMid meet");
                        else s.Image(_headOf?.Invoke(c) ?? c.Picture, x + cs * 0.07f, y + cs * 0.04f, cs * 0.86f, cs * 0.86f, "xMidYMid meet");
                    }
                }
                s.Close();
                s.Box(0, 0, W, H, new BoxStyle { Radius = 12, BorderWidth = 2.5f, BorderColor = "#6b4426" });
                _layer.Set(s.Markup, W, H, 2);
            }
        }

        /// <summary>PERFECT's picture: three of the player's creatures (their current look) jumping for joy, one after another
        /// (a hop of 22 dp every 1100 ms, 160 ms apart, a squash as each lands), "PERFECT = 3 ★" under them. Each is
        /// drawn once and moved by its transform.</summary>
        public sealed class JoyItem : CardItem
        {
            const float BodyW = 36, Gap = 12, Hop = 22, Foot = 2;
            const double PERIOD = 1100, STAGGER = 160, AIR = 0.42, SQUASH = 0.16;
            static readonly TextStyle Caption = CardArt.Style(CardArt.Display, 11.5f, "#b86200", 0.6f);
            readonly CardLayer[] _c = new CardLayer[3];
            readonly CardLayer _caption;
            readonly float[] _bh = new float[3], _bw = new float[3];
            readonly SdCreature[] _who = new SdCreature[3];
            float _lineH;
            public JoyItem(SdCreature[] roster)
            {
                for (int i = 0; i < 3; i++) { _who[i] = roster != null && roster.Length > 0 ? roster[i % roster.Length] : null; _c[i] = Layer("joy " + i); }
                _caption = Layer("joy caption");
            }
            public override bool IsStatic => false;
            public override void Measure(float colW)
            {
                _lineH = UiSvg.LineBox(Caption);
                W = 3 * BodyW + 2 * Gap + 16; H = Hop + 44 + 2 + _lineH;
                for (int i = 0; i < 3; i++)
                {
                    var c = _who[i];
                    if (c == null) { _c[i].Set("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"1\" height=\"1\"/>", 1, 1, 0); continue; }
                    float bw = BodyW;
                    var st = c.Stand(bw);
                    if (st.bodyH > 44) { bw *= 44 / st.bodyH; st = c.Stand(bw); }
                    _bw[i] = bw; _bh[i] = st.bodyH;
                    // the picture in a box as big as the body, the picture placed so its body fills the box
                    var s = new UiSvg(bw, st.bodyH);
                    s.Image(st.picture, st.dx, st.dy, st.w, st.h, "none");
                    _c[i].Set(s.Markup, bw, st.bodyH, 2);
                }
                const string text = "PERFECT = 3 ★";
                _caption.Set(new UiSvg(W, _lineH).Text(text, 0, 0, Caption, W, 0.5f).Markup, W, _lineH, 2);
            }

            public override void Place(Affine card, float opacity)
            {
                var (m, o) = Box(card, opacity);
                double now = Ticker.Default?.Now ?? 0;
                float x0 = (W - (3 * BodyW + 2 * Gap)) / 2, ground = Hop + 44;
                for (int i = 0; i < 3; i++)
                {
                    double t = ((now - i * STAGGER) % PERIOD + PERIOD) % PERIOD / PERIOD;
                    double y = 0, sx = 1, sy = 1, rot = 0;
                    if (t < AIR) { double a = t / AIR; y = -Hop * Math.Sin(Math.PI * a); sx = 0.94; sy = 1.07; rot = (i == 1 ? 0 : i == 0 ? -7 : 7) * Math.Sin(Math.PI * a); }
                    else if (t < AIR + SQUASH) { double a = Math.Sin(Math.PI * (t - AIR) / SQUASH); sx = 1 + 0.12 * a; sy = 1 - 0.14 * a; }
                    float cx = x0 + i * (BodyW + Gap) + BodyW / 2, bw = _bw[i], bh = _bh[i];
                    // (about its feet: the body's bottom middle)
                    _c[i].Transform = m * Affine.Translate(cx, ground - Foot + y) * Affine.Rotate(rot) * Affine.ScaleBy(sx, sy) * Affine.Translate(-bw / 2, -bh);
                    _c[i].Opacity = o;
                }
                _caption.Transform = m * Affine.Translate(0, ground + 2);
                _caption.Opacity = o;
            }
        }

        /// <summary>The rules in a ScrollView up to 340 dp tall: a badge (24 dp, orange, the key or a ✕) and the rule's text
        /// (Nunito 12 on 16), each row sliding in 14 dp, 200 ms + 70 a row.</summary>
        public sealed class RulesItem : CardItem
        {
            static readonly TextStyle Text = new TextStyle { Font = CardArt.Heavy, Size = 12, LineHeight = 16, Color = CardArt.INK };
            static readonly TextStyle Key = CardArt.Style(CardArt.Display, 12, "#ffffff");
            readonly SlideIn[] _slides = new SlideIn[RULES.Length];
            readonly CardLayer[] _rows = new CardLayer[RULES.Length];
            readonly float[] _rowY = new float[RULES.Length];

            public RulesItem()
            {
                for (int i = 0; i < RULES.Length; i++) { _slides[i] = new SlideIn(200 + i * 70, 14); _rows[i] = Layer("rule " + i); }
            }

            public override bool IsStatic => false;

            public override void Measure(float colW)
            {
                W = colW;
                float y = 0, tw = colW - 8 - 24 - 9;
                for (int i = 0; i < RULES.Length; i++)
                {
                    var lines = CardArt.Wrap(RULES[i].text, Text, tw);
                    float h = Math.Max(25, lines.Count * 16);
                    var s = new UiSvg(colW, h);
                    s.Box(4, 1, 24, 24, new BoxStyle { Background = "#ff8a3d", Radius = 12, BorderWidth = 2, BorderColor = "#ffffff" });
                    if (RULES[i].key == "✕")
                    {
                        // XGlyph 11: two white bars across, turned ±45°
                        foreach (var a in new[] { 45, -45 })
                        {
                            s.Open($"transform=\"rotate({a} 16 13)\"");
                            s.Box(16 - 5.5f, 13 - 1.21f, 11, 2.42f, new BoxStyle { Background = "#ffffff", Radius = 11 });
                            s.Close();
                        }
                    }
                    // the heart (the HUD's), and a padlock: white, drawn
                    else if (RULES[i].key == "♥") s.Drawing(SdArt.HeartPath("#ffffff", "#ffffff").Replace("stroke-width=\"2\"", "stroke-width=\"0.5\""), 9, 6.5f, 14, 14, "0 0 24 24");
                    else if (RULES[i].key == "lock")
                    {
                        s.Raw("<path d=\"M12.5 12 V9.8 A3.5 3.5 0 0 1 19.5 9.8 V12\" stroke=\"#ffffff\" stroke-width=\"2\" fill=\"none\"/>");
                        s.Box(10.5f, 11.5f, 11, 8.5f, new BoxStyle { Background = "#ffffff", Radius = 2 });
                        s.Box(15.25f, 14.25f, 1.5f, 3, new BoxStyle { Background = "#ff8a3d", Radius = 0.75f });
                    }
                    else s.Text(RULES[i].key, 6, 3 + (20 - UiSvg.LineBox(Key)) / 2, Key, 20, 0.5f);
                    for (int k = 0; k < lines.Count; k++) s.Text(lines[k], 4 + 24 + 9, k * 16, Text);
                    _rows[i].Set(s.Markup, colW, h, 3);
                    _rowY[i] = y;
                    y += h + 6;
                }
                H = Math.Min(340, y - 6);
            }

            public override void Trigger() { foreach (var s in _slides) s.Trigger(); }
            public override void Unmount() { foreach (var s in _slides) s.Stop(); }

            public override void Place(Affine card, float opacity)
            {
                var m = card * Affine.Translate(X, Y);
                for (int i = 0; i < RULES.Length; i++)
                {
                    _rows[i].Transform = m * Affine.Translate(0, _rowY[i]) * _slides[i].Local;
                    _rows[i].Opacity = opacity * _slides[i].Opacity;
                }
            }
        }
    }
}
