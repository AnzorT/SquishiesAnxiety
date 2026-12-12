// Squish Hop's help cards (the user, 2026-12-12), built on the shared card (Ui/Cards Card):
//   HOW TO PLAY  the basics only (hop, puff!, the ★, stuck?), how the three stars are earned (Engine.StarsFor: no RETRY
//                or save, up to 3, more; a HINT one less) under three of the player's creatures jumping for joy (the
//                3-stars picture, "3 creatures jumping for joy": drawn once, moved by transform), and ROOM BY ROOM: only
//                the twists the player has met (each joins it once its intro card was shown). GOT IT!
//   a twist      the first time a level brings a twist in (Levels.TWIST_LIST: friends, arrows, bubbles, piles, in order,
//                on the beat): its name, a little picture of it, what it does; GOT IT!. Shown once (the profile's
//                hop.intro.<twist>, saved as the record is: HopSave), in place of the old banner.
//   Blitz        each time BLITZ MODE opens, before its countdown: the clock, CLEARED and BEST, what ends the run, the
//                save; START (or QUIT).
// Everything is drawn once as the card opens (OPTIMIZATION.md): only the jumping creatures move, by transform. No
// UnityEngine here.
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Vector;

namespace SquishSquad.Games.Hop
{
    public static class HopHowTo
    {
        // ---- what the player has met ----------------------------------------------------------------------------------
        /// <summary>The level a twist comes in on (Levels.LEVEL_LIST's News), or int.MaxValue.</summary>
        public static int FirstLevel(string twist)
        {
            for (int i = 0; i < Levels.LEVEL_LIST.Count; i++) if (Levels.LEVEL_LIST[i].News == twist) return i + 1;
            return int.MaxValue;
        }

        /// <summary>The profile's field for a twist's intro card having been shown ("hop.intro.arrows").</summary>
        public static string IntroKey(string twist) => "hop.intro." + twist;

        /// <summary>Whether the twist's intro card was shown.</summary>
        public static bool Introduced(IDictionary<string, object> profile, string twist) =>
            profile != null && profile.TryGetValue("hop", out var h) && h is IDictionary<string, object> hop
            && hop.TryGetValue("intro", out var i) && i is IDictionary<string, object> intro
            && intro.TryGetValue(twist, out var v) && Js.Truthy(v);

        /// <summary>Met: its intro card was shown, or the player is already past its first level (an older save).</summary>
        public static bool Met(IDictionary<string, object> profile, string twist) =>
            Introduced(profile, twist) || Levels.Record(profile).Lv > FirstLevel(twist);

        // ---- the styles (src/hop/Cards.js RulesCard's) ------------------------------------------------------------------
        static readonly TextStyle Num = CardArt.Style(CardArt.Display, 15, "#ffffff");
        static readonly TextStyle RuleTitle = CardArt.Style(CardArt.Display, 15, "#8a3a0e");
        static readonly TextStyle RuleLine = new TextStyle { Font = CardArt.Heavy, Size = 12, LineHeight = 16, Color = CardArt.INK };
        static readonly TextStyle TwistHead = CardArt.Style(CardArt.Display, 12, "#9a6a3a", 1);
        static readonly TextStyle TwistName = CardArt.Style(CardArt.Display, 11.5f, "#e01e4a");
        static readonly TextStyle TwistLine = new TextStyle { Font = CardArt.Heavy, Size = 11.5f, LineHeight = 15.5f, Color = CardArt.INK };
        static readonly TextStyle Body = CardArt.Style(CardArt.Heavy, 14, CardArt.INK);
        static readonly TextStyle Small = new TextStyle { Font = CardArt.Heavy, Size = 12.5f, LineHeight = 17, Color = CardArt.INK };
        static readonly TextStyle Sub = CardArt.Style(CardArt.Display, 12.5f, "#9a6a3a", 0.6f);

        static CardButton Gold(string label, Action a) => new CardButton(new CardArt.ButtonLook("gold", label, 18, 30, 9), a);

        // the basics (the user, 2026-12-12: "how-to-play: basics only"; no RESTART since 2026-12-12)
        static readonly (string num, string title, string text)[] BASICS =
        {
            ("1", "Hop", "Swipe, tap a cushion next to you or press an arrow key."),
            ("2", "Puff!", "The cushion you hop off puffs away. No going back!"),
            ("3", "The ★", "Opens once every other cushion is gone. Hop on to finish."),
            ("4", "Stuck?", "Save the level (an ad or gems) or RETRY. HINT shows the next hop."),
        };

        // a twist's line in ROOM BY ROOM and its intro card's second line
        static readonly Dictionary<string, (string line, string more)> TWIST_TEXT = new Dictionary<string, (string, string)>
        {
            ["friends"] = ("hop onto each one to pick it up.", "The ★ opens once they're all picked up and every other cushion is gone."),
            ["arrows"] = ("hop off only the way it points.", "You can land on one from any side."),
            ["bubbles"] = ("bounce you one cushion further.", "On the same way, so there must be a cushion past it."),
            ["piles"] = ("two cushions: two hops to clear.", "Hop off once and the top one puffs away; the one under it waits for another visit."),
            ["ordered"] = ("friends picked up 1, 2, 3…", "A friend whose turn hasn't come yet can't be hopped onto."),
            ["beats"] = ("land on tiles only while lit.", "One colour lights up each hop. The BEAT pill shows which is next."),
        };

        // ---- HOW TO PLAY ------------------------------------------------------------------------------------------------
        /// <summary>The card. `joy`: three of the player's creatures (pictures), jumping for joy over the stars' rule.</summary>
        public static Card Rules(float screenW, float screenH, IDictionary<string, object> profile, string[] joy, Action onClose)
        {
            var c = new Card(screenW, screenH) { RetriggerOnHide = true };
            c.Left.Add(new TitleItem(new CardArt.Title("HOW TO PLAY", 26, "gold")) { Pop = new PopIn(40) });
            c.Left.Add(new RowsItem());
            c.Right.Add(new JoyItem(joy, 46));
            c.Right.Add(new TextItem("★★★ with no RETRY or save · ★★ with up to 3 · ★ with more. A HINT costs one ★.", Small, 4));
            var met = new List<TwistInfo>();
            foreach (var t in Levels.TWIST_LIST) if (Met(profile, t.Key)) met.Add(t);
            if (met.Count > 0) c.Right.Add(new TwistsItem(met) { MarginTop = 4 });
            c.Right.Add(new ButtonsItem(false, Gold("GOT IT!", onClose)) { MarginTop = 4 });
            return c;
        }

        // ---- a twist's intro ----------------------------------------------------------------------------------------------
        /// <summary>A twist's intro card: its name and room, a little picture of it (`hopper`, `friends`: pictures), what it
        /// does; GOT IT!.</summary>
        public static Card Twist(float screenW, float screenH, TwistInfo tw, string room, string hopper, string[] friends, Action onClose)
        {
            var c = new Card(screenW, screenH) { RetriggerOnHide = true };
            c.Left.Add(new TextItem("NEW IN THE " + room.ToUpperInvariant(), Sub));
            c.Left.Add(new TitleItem(new CardArt.Title(tw.Text, 30, "gold")) { Pop = new PopIn(40) });
            c.Left.Add(new TwistPicture(tw.Key, hopper, friends) { Pop = new PopIn(160, 0.4) });
            c.Right.Add(new TextItem(tw.Sub + ".", Body, 6));
            if (TWIST_TEXT.TryGetValue(tw.Key, out var t)) c.Right.Add(new TextItem(t.more, Small, 6));
            c.Right.Add(new ButtonsItem(false, Gold("GOT IT!", onClose)) { MarginTop = 8 });
            return c;
        }

        // ---- BLITZ MODE's instructions -------------------------------------------------------------------------------------
        /// <summary>Each time Blitz opens (the user, 2026-12-12): its rules, START (the countdown) or QUIT.</summary>
        public static Card Blitz(float screenW, float screenH, int best, Action onStart, Action onQuit)
        {
            var c = new Card(screenW, screenH) { RetriggerOnHide = true };
            c.Left.Add(new TitleItem(new CardArt.Title("BLITZ MODE", 30, "pink")) { Pop = new PopIn(40) });
            c.Left.Add(new TextItem(best > 0 ? $"YOUR BEST: {best} BOARD{(best == 1 ? "" : "S")}" : "HOW MANY BOARDS CAN YOU CLEAR?", Sub));
            c.Left.Add(new ButtonsItem(false, new CardButton(new CardArt.ButtonLook("white", "QUIT", 15, 18, 12), onQuit),
                new CardButton(new CardArt.ButtonLook("gold", "START", 20, 30, 12), onStart)) { MarginTop = 10 });
            c.Right.Add(new BlitzRowsItem());
            return c;
        }

        static readonly (string num, string title, string text)[] BLITZ =
        {
            ("1", "The clock", "Fresh boards one after another, each on its own short clock."),
            ("2", "CLEARED", "Every board you clear counts. Beat your BEST!"),
            ("3", "Game over", "If the clock runs out, you get stuck, or a hop leaves tiles you can't clear."),
            ("4", "Save it", "Once with an ad, or with gems (each save costs more)."),
        };

        // ---- the items ------------------------------------------------------------------------------------------------------
        /// <summary>The numbered rows (Cards.js ruleRow: an orange 30 dp badge, the title, its lines), drawn on the card.</summary>
        sealed class Rows : CardItem
        {
            readonly (string num, string title, string text)[] _rows;
            readonly List<List<string>> _lines = new List<List<string>>();
            readonly List<float> _y = new List<float>();
            public Rows((string, string, string)[] rows) { _rows = rows; }

            public override void Measure(float colW)
            {
                W = colW;
                _lines.Clear(); _y.Clear();
                float y = 0, tx = 30 + 10, th = UiSvg.LineBox(RuleTitle);
                foreach (var r in _rows)
                {
                    var lines = CardArt.Wrap(r.text, RuleLine, colW - tx);
                    _lines.Add(lines);
                    _y.Add(y);
                    y += Math.Max(30, th + lines.Count * 16) + 8;
                }
                H = y - 8;
            }

            public override void DrawStatic(UiSvg s)
            {
                float tx = 30 + 10, th = UiSvg.LineBox(RuleTitle);
                for (int i = 0; i < _rows.Length; i++)
                {
                    float y = Y + _y[i], h = Math.Max(30, th + _lines[i].Count * 16);
                    float by = y + (h - 30) / 2;
                    s.Box(X, by, 30, 30, new BoxStyle { Background = "#ff8a3d", Radius = 15, BorderWidth = 2.5f, BorderColor = "#ffffff" });
                    s.Text(_rows[i].num, X, by + (30 - UiSvg.LineBox(Num)) / 2, Num, 30, 0.5f);
                    s.Text(_rows[i].title, X + tx, y, RuleTitle);
                    for (int k = 0; k < _lines[i].Count; k++) s.Text(_lines[i][k], X + tx, y + th + k * 16, RuleLine);
                }
            }
        }

        sealed class RowsItem : CardItem
        {
            readonly Rows _r = new Rows(BASICS);
            public override void Measure(float colW) { _r.Measure(colW); W = _r.W; H = _r.H; }
            public override void DrawStatic(UiSvg s) { _r.X = X; _r.Y = Y; _r.DrawStatic(s); }
        }

        sealed class BlitzRowsItem : CardItem
        {
            readonly Rows _r = new Rows(BLITZ);
            public override void Measure(float colW) { _r.Measure(colW); W = _r.W; H = _r.H; }
            public override void DrawStatic(UiSvg s) { _r.X = X; _r.Y = Y; _r.DrawStatic(s); }
        }

        /// <summary>ROOM BY ROOM: a twist a line (its name in red, then what it does, wrapping under it), drawn on the card.</summary>
        sealed class TwistsItem : CardItem
        {
            readonly List<TwistInfo> _twists;
            readonly List<(float nameW, List<string> lines)> _rows = new List<(float, List<string>)>();
            public TwistsItem(List<TwistInfo> twists) { _twists = twists; }

            public override void Measure(float colW)
            {
                W = colW;
                _rows.Clear();
                float h = UiSvg.LineBox(TwistHead) + 4;
                foreach (var t in _twists)
                {
                    float nw = UiSvg.BoxWidth(t.Name, TwistName) + 5;
                    var lines = WrapAfter(TWIST_TEXT.TryGetValue(t.Key, out var x) ? x.line : t.Sub, TwistLine, colW - nw, colW);
                    _rows.Add((nw, lines));
                    h += lines.Count * 15.5f + 3;
                }
                H = h - 3;
            }

            public override void DrawStatic(UiSvg s)
            {
                s.Text("ROOM BY ROOM", X, Y, TwistHead, W, 0.5f);
                float y = Y + UiSvg.LineBox(TwistHead) + 4;
                for (int i = 0; i < _twists.Count; i++)
                {
                    var (nw, lines) = _rows[i];
                    s.Text(_twists[i].Name, X, y + (15.5f - UiSvg.LineBox(TwistName)) / 2, TwistName);
                    for (int k = 0; k < lines.Count; k++) s.Text(lines[k], X + (k == 0 ? nw : 0), y + k * 15.5f, TwistLine);
                    y += lines.Count * 15.5f + 3;
                }
            }

            // words wrapped into `first` dp on the first line (after the name), `rest` on the others
            static List<string> WrapAfter(string text, TextStyle t, float first, float rest)
            {
                var lines = new List<string>();
                var line = "";
                foreach (var w in text.Split(' '))
                {
                    var tryLine = line.Length == 0 ? w : line + " " + w;
                    if (line.Length > 0 && UiSvg.BoxWidth(tryLine, t) > (lines.Count == 0 ? first : rest)) { lines.Add(line); line = w; }
                    else line = tryLine;
                }
                if (line.Length > 0) lines.Add(line);
                return lines;
            }
        }

        /// <summary>Three creatures jumping for joy (the user, 2026-12-12: the 3-stars picture "becomes 3 creatures jumping
        /// for joy"): each drawn once (its picture and its shadow), hopping in turn with a crouch, a stretch up and a squash
        /// as it lands (one phase loop, each a little after the one before); the shadows shrink as they rise. Transform and
        /// opacity only.</summary>
        public sealed class JoyItem : CardItem
        {
            readonly string[] _pics;
            readonly float _size;
            readonly CardLayer[] _body, _shadow;
            readonly AnimatedValue _phase = new AnimatedValue(0);
            CompositeAnimation _loop;
            const double MS = 1250, STAGGER = 0.16;
            static readonly double[] AT = { 0, 0.08, 0.16, 0.34, 0.5, 0.58, 0.68, 1 };
            static readonly Interpolator Lift = Fx.Lerp(AT, new[] { 0.0, 0, 0.25, 1, 0, 0, 0, 0 });
            static readonly Interpolator Sx = Fx.Lerp(AT, new[] { 1, 1.14, 0.9, 0.96, 1.14, 0.96, 1, 1 });
            static readonly Interpolator Sy = Fx.Lerp(AT, new[] { 1, 0.86, 1.12, 1.04, 0.86, 1.04, 1, 1 });
            static readonly Interpolator Tilt = Fx.Lerp(AT, new[] { 0.0, 0, -4, 6, 0, 0, 0, 0 });

            public JoyItem(string[] pictures, float size)
            {
                _pics = pictures ?? new string[0];
                _size = size;
                _body = new CardLayer[_pics.Length];
                _shadow = new CardLayer[_pics.Length];
                for (int i = 0; i < _pics.Length; i++) { _shadow[i] = Layer("joy shadow " + i); _body[i] = Layer("joy " + i); }
            }

            public override bool IsStatic => false;
            float Lifts => _size * 0.42f;

            public override void Measure(float colW)
            {
                W = Math.Min(colW, _pics.Length * (_size + 14));
                H = _size + Lifts + 6;
                float sw = _size * 0.7f;
                for (int i = 0; i < _pics.Length; i++)
                {
                    _shadow[i].Set(new UiSvg(sw, 8).Box(0, 0, sw, 8, new BoxStyle { Background = "rgba(91,52,24,0.22)", Radius = 999 }).Markup, sw, 8, 2);
                    _body[i].Set(_pics[i] == null ? new UiSvg(_size, _size).Markup : new UiSvg(_size, _size).Image(_pics[i], 0, 0, _size, _size, "xMidYMax meet").Markup, _size, _size, 4);
                }
            }

            public override void Mount()
            {
                _loop?.Stop();
                _phase.SetValue(0);
                _loop = Animated.Loop(Animated.Timing(_phase, Fx.Timing(1, MS, Easing.Linear)), -1);
                _loop.Start();
            }

            public override void Unmount() { _loop?.Stop(); _loop = null; }

            public override void Place(Affine card, float opacity)
            {
                var (m, o) = Box(card, opacity);
                double ph = _phase.GetValue();
                float step = _pics.Length > 0 ? W / _pics.Length : 0, sw = _size * 0.7f, floor = H - 6;
                for (int i = 0; i < _pics.Length; i++)
                {
                    double p = ph - i * STAGGER; p -= Math.Floor(p);
                    double lift = Lift.Evaluate(p), sx = Sx.Evaluate(p), sy = Sy.Evaluate(p);
                    float cx = step * (i + 0.5f);
                    // (about its feet: the bottom middle of its box)
                    _body[i].Transform = m * Affine.Translate(cx, floor - lift * Lifts) * Affine.Rotate(Tilt.Evaluate(p) * (i % 2 == 0 ? 1 : -1)) * Affine.ScaleBy(sx, sy) * Affine.Translate(-_size / 2, -_size);
                    _body[i].Opacity = o;
                    double k = 1 - 0.45 * lift;
                    _shadow[i].Transform = m * Affine.Translate(cx, floor + 1) * Affine.ScaleBy(k, k) * Affine.Translate(-sw / 2, -4);
                    _shadow[i].Opacity = o * (float)(1 - 0.5 * lift);
                }
            }
        }

        /// <summary>A twist in a little strip of cushions seen from above (the goal card's FlatCushion), the hopper and
        /// friends standing on them (their current art): drawn once into its own layer (it pops in).</summary>
        sealed class TwistPicture : CardItem
        {
            readonly string _key, _hopper;
            readonly string[] _friends;
            readonly CardLayer _layer;
            const float CS = 54, GAP = 8;
            public TwistPicture(string key, string hopper, string[] friends) { _key = key; _hopper = hopper; _friends = friends ?? new string[0]; _layer = Layer("twist picture"); }

            public override bool IsStatic => false;

            public override void Measure(float colW)
            {
                W = 3 * CS + 2 * GAP; H = CS * 1.06f + CS * 0.55f;
                var s = new UiSvg(W, H);
                Draw(s);
                _layer.Set(s.Markup, W, H, 8);
            }

            string Friend(int i) => _friends.Length == 0 ? _hopper : _friends[i % _friends.Length];

            void Draw(UiSvg s)
            {
                float top = CS * 0.55f;
                float X0(int i) => i * (CS + GAP);
                void Who(string pic, int i, float k = 0.78f)
                {
                    if (pic == null) return;
                    float w = CS * k;
                    s.Image(pic, X0(i) + (CS - w) / 2, top + CS * 0.58f - w, w, w, "xMidYMax meet");
                }
                void Cushion(int i, string col, float dy = 0) => s.Raw(HopArt.FlatCushion(X0(i), top + dy, CS, col, s.NewId("tc")));
                void Chip(int i, int n)
                {
                    HopArt.Chip(s, X0(i) + CS * 0.62f, top - CS * 0.42f, 18, 18, 9, n.ToString(System.Globalization.CultureInfo.InvariantCulture), 11);
                }
                void Hop(int from, int to)
                {
                    // a dotted arc from one cushion's middle to another's
                    float x0 = X0(from) + CS / 2, x1 = X0(to) + CS / 2, y0 = top + CS * 0.3f, mid = (x0 + x1) / 2, up = y0 - CS * (0.45f + 0.15f * Math.Abs(to - from));
                    s.Raw($"<path d=\"M{UiSvg.F(x0)} {UiSvg.F(y0)} Q{UiSvg.F(mid)} {UiSvg.F(up)} {UiSvg.F(x1)} {UiSvg.F(y0)}\" fill=\"none\" stroke=\"#ff8a3d\" stroke-width=\"2.5\" stroke-dasharray=\"2 5\" stroke-linecap=\"round\"/>");
                }
                switch (_key)
                {
                    case "arrows":
                        Cushion(0, "peach"); Cushion(1, "lilac"); Cushion(2, "mint");
                        // the arrow printed on the middle one, pointing right: white over the ring's shade
                        {
                            float cx = X0(1) + CS / 2, cy = top + CS / 2, a = CS * 0.17f;
                            string d(float dy) => $"M{UiSvg.F(cx - a * 0.6f)} {UiSvg.F(cy - a + dy)} L{UiSvg.F(cx + a * 0.6f)} {UiSvg.F(cy + dy)} L{UiSvg.F(cx - a * 0.6f)} {UiSvg.F(cy + a + dy)}";
                            s.Raw($"<path d=\"{d(1.6f)}\" stroke=\"{HopArt.CUSH["lilac"].ring}\" stroke-width=\"5\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
                            s.Raw($"<path d=\"{d(0)}\" stroke=\"#ffffff\" stroke-width=\"5\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
                        }
                        Hop(0, 1); Hop(1, 2); Who(_hopper, 0);
                        break;
                    case "bubbles":
                        Cushion(0, "peach"); Cushion(1, "mint"); Cushion(2, "pink");
                        s.Raw($"<svg x=\"{UiSvg.F(X0(1) + CS * 0.18f)}\" y=\"{UiSvg.F(top + CS * 0.1f)}\" width=\"{UiSvg.F(CS * 0.64f)}\" height=\"{UiSvg.F(CS * 0.64f)}\" overflow=\"visible\">{Inner(HopArt.Bubble(0, CS * 0.64f))}</svg>");
                        Hop(0, 2); Who(_hopper, 0);
                        break;
                    case "piles":
                        Cushion(0, "peach"); Cushion(1, "lilac", 5); Cushion(1, "lilac", -4); Cushion(2, "mint");
                        Hop(0, 1); Who(_hopper, 0);
                        break;
                    case "ordered":
                        for (int i = 0; i < 3; i++) { Cushion(i, i == 1 ? "lilac" : "pink"); Who(Friend(i), i, 0.7f); Chip(i, i + 1); }
                        break;
                    case "beats":
                        for (int i = 0; i < 3; i++)
                        {
                            bool lit = i == 1;
                            string col = HopArt.BEAT_COL[(i + 1) % 3];
                            if (lit) s.Box(X0(i) - 4, top - 4, CS + 8, CS + 8, new BoxStyle { Background = col, Radius = 10, Opacity = 0.45f });
                            s.Box(X0(i), top, CS, CS, new BoxStyle { Background = lit ? col : "#3a1d5a", Radius = 6 });
                            s.Box(X0(i) + 4, top + 4, CS - 8, CS - 8, new BoxStyle { Radius = 5, BorderWidth = 2.5f, BorderColor = lit ? "rgba(255,255,255,0.9)" : col });
                        }
                        Hop(0, 1); Who(_hopper, 0);
                        break;
                    default:   // friends
                        Cushion(0, "peach"); Cushion(1, "pink"); Cushion(2, "mint");
                        Hop(0, 1); Who(_hopper, 0); Who(Friend(0), 1, 0.7f);
                        s.Raw(HopArt.StarAt(X0(2) + CS * 0.26f, top + CS * 0.18f, CS * 0.48f, true));
                        break;
                }
            }

            // what's inside an <svg ...>…</svg> (a drawing nested at a place of its own)
            static string Inner(string svg)
            {
                int a = svg.IndexOf('>') + 1, b = svg.LastIndexOf("</svg>", StringComparison.Ordinal);
                return a > 0 && b > a ? svg.Substring(a, b - a) : svg;
            }
        }
    }
}
