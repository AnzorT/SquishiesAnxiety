// LEVEL UP over the menu (the user, 2026-12-08: "when a user levels up i want there to be also a leveling up animation
// which then at the end we will show the new level and then below them while taking the level position in the screen
// little up we will show what was unlocked, if there are too many things that got unlocked we will display them as a
// horizontal list that you can scroll"), as pure C# (no UnityEngine: tools/unity/levelup-test draws it frame by frame).
//
// On its clock (ms from the screen's start; a tap skips ahead):
//   0      the menu dims (a purple vignette)                        150   the old level's crest pops in
//   600    it charges: shakes harder and harder, a glow grows behind it, the XP fill sound
//   1500   a white flash, a shock ring and a burst of stars and confetti: the new level's crest (its own look:
//          Menu/LevelLooks) pops in big and settles, the rays behind it start turning (sd_levelUp)
//   1650   "LEVEL UP!"   1950   the new look's name on a wood plaque
//   2700   the crest, its plaque and the rays move up and shrink, "LEVEL UP!" goes; "YOU UNLOCKED" and then the cards of
//          what the levels gained bring (the Level Pass's pictures: the road's prize, new rooms, the house's look, the
//          yard games) pop in one after another; more than fit the width: a row the finger drags (gliding on), cut to
//          its box, with arrows at the ends that have more
//   then   COLLECT (OnCollect: the host claims; LevelUpFlow), or with nothing to claim AWESOME!; Android's back closes it
// COLLECT (2026-12-08, the user: "like in the spin wheel"): the button stays pressed, pulsing, till the claim answers
// (Paid; Failed: a line over it, and it can be pressed again); then everything but the dim fades and the coins and the
// gems fly into their counters at the top right (PurseFly, the Daily Spin's), the gems a moment after the coins; once
// they've gone back up, OnFlown (the host opens the chests over it, or Close()). Close(): the dim fades (CLOSE_MS) and
// OnDone (true: COLLECT went through).
// The pieces: each drawing made once (the crests, the rays, the cards) and moved, scaled and faded each frame
// (OPTIMIZATION.md); they're brought in one a frame from the first frames on, while the old crest charges, so no frame
// draws many of them; the same objects every frame (no garbage per frame).
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Menu;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Screens.Kit;

namespace SquishSquad.Screens
{
    public sealed class LevelUpView : IScreenView
    {
        /// <summary>One card in the unlocked row: a picture (a Resources path, ScreenPiece.Picture) and its size in px.</summary>
        public sealed class Card { public string Picture; public float PicW = 540, PicH = 497; }

        public readonly int From, To;
        public readonly float W, H;
        public readonly IReadOnlyList<Card> Cards;
        /// <summary>It's gone, faded out (true: COLLECT went through; false: AWESOME! or Android's back).</summary>
        public Action<bool> OnDone;
        /// <summary>COLLECT pressed: the host claims, then Paid(...) or Failed(...).</summary>
        public Action OnCollect;
        /// <summary>The coins and gems have flown in (or there were none): the host opens the chests over it, or Close().</summary>
        public Action OnFlown;
        /// <summary>The wallet before COLLECT (the counters count up from it), and what the road shows the levels pay (the
        /// counters' drawings are made ahead for it, hidden).</summary>
        public double Coins, Gems, ExpectCoins, ExpectGems;
        /// <summary>Whether a prize waits (COLLECT, else AWESOME!).</summary>
        public readonly bool HasPrize;

        // ---- the clock (ms) ----
        public const double FADE_MS = 260, OLD_AT = 150, OLD_MS = 380, CHARGE_AT = 600, BURST = 1500, LETTER_AT = 1650, NAME_AT = 1950,
            RISE_AT = 2700, RISE_MS = 560, HEAD_AT = 3000, CARD_AT = 3100, CARD_STEP = 110, CARD_MS = 360;
        double ButtonAt => Cards.Count > 0 ? CARD_AT + _popped * CARD_STEP + 150 : NAME_AT + 500;
        // a card's pop: one after another as far as the row shows, the rest (out of view) with the last of those
        double CardAt(int i) => CARD_AT + Math.Min(i, _popped) * CARD_STEP;
        int _popped;   // the cards popped in one by one (those that fit in view)

        readonly Ticker _t;
        readonly double _t0;
        double _skip;
        double T => _t.Now - _t0 + _skip;

        static readonly Func<double, double> OutBack = Easing.Out(Easing.Back(1.7)), OutBack2 = Easing.Out(Easing.Back(2.4)), OutCubic = Easing.Out(Easing.Cubic),
            InOutCubic = Easing.InOut(Easing.Cubic), OutQuad = Easing.Out(Easing.Quad);

        // ---- layout (dp) ----
        const float CW = LevelLooks.BoxW, CH = LevelLooks.BoxH;   // the crest's box, in its own units
        readonly float _kR, _kF, _topR, _topF, _cardH, _cardW, _rowY, _headY;
        const float GAP = 12, NAME_H = 30, EDGE = 22;
        /// <summary>The unlocked row's top (dp).</summary>
        public float RowY => _rowY;

        public LevelUpView(int from, int to, IReadOnlyList<Card> cards, bool hasPrize, float w, float h, Ticker ticker)
        {
            From = from; To = to; W = w; H = h; _t = ticker; _t0 = ticker.Now; HasPrize = hasPrize;
            Cards = cards ?? new List<Card>();
            // the reveal: the crest big in the middle, "LEVEL UP!" over it, its name under it
            _kR = Math.Min(1.75f, (h - 150) / CH);
            _topR = (h - CH * _kR) / 2 + 12;
            // the end: the crest at the top, then its name, YOU UNLOCKED, the row and the button
            _kF = Cards.Count > 0 ? Math.Min(1f, (h * 0.27f) / CH) : _kR;
            _topF = Cards.Count > 0 ? 10 : _topR;
            _headY = _topF + CH * _kF + 4 + NAME_H + 8;
            _rowY = _headY + 22;
            var btn = new CardArt.ButtonLook("gold", HasPrize ? "COLLECT" : "AWESOME!", 20, 34, 8);
            _btn = btn; _btnW = btn.W; _btnH = btn.H; _btnRingW = btn.RingW;   // (its sizes measure its label: once)
            float btnH = _btnH;
            _cardH = Math.Max(90, Math.Min(132, h - _rowY - 12 - btnH - 10));
            _cardW = _cardH * (Cards.Count > 0 ? Cards[0].PicW / Cards[0].PicH : 540f / 497f);
            _popped = Math.Min(Cards.Count, (int)Math.Ceiling((ViewW - 8) / (_cardW + GAP)));
            Build();
        }

        readonly CardArt.ButtonLook _btn;
        readonly float _btnW, _btnH, _btnRingW;

        // ---- the pieces, made once ----------------------------------------------------------------------------------
        ScreenPiece _scrim, _flash, _glow, _rays, _ring, _old, _new, _title, _name, _head, _arrowL, _arrowR, _lip, _face;
        readonly List<ScreenPiece> _cards = new List<ScreenPiece>();
        readonly List<Particle> _parts = new List<Particle>();
        readonly List<ScreenPiece> _order = new List<ScreenPiece>();   // the order they're brought in (one a frame)
        readonly HashSet<ScreenPiece> _in = new HashSet<ScreenPiece>();
        readonly List<ScreenPiece> _list = new List<ScreenPiece>();
        float _titleW, _titleH, _nameW;
        const float RAYS = 200, GLOW = 120, RING = 120;
        string _lookName;

        sealed class Particle { public ScreenPiece P; public double Ang, Speed, Spin, Life, Delay; public float S; }

        static ScreenPiece Make(string id, string svg, float w, float h, float margin = 2) => new ScreenPiece { Id = id, Svg = svg, W = w, H = h, Margin = margin };

        void Build()
        {
            var look = LevelLooks.For(To);
            _lookName = look.Name;
            string glowC = look.GlowC ?? look.Metal[1];
            // the dim: a purple vignette, small and stretched over the screen
            var v = new UiSvg(64, 32);
            v.Def("<radialGradient id=\"vg\" cx=\"0.5\" cy=\"0.45\" r=\"0.75\"><stop offset=\"0\" stop-color=\"#3a1e5c\" stop-opacity=\"0.72\"/><stop offset=\"0.6\" stop-color=\"#1e0c34\" stop-opacity=\"0.84\"/><stop offset=\"1\" stop-color=\"#0e0418\" stop-opacity=\"0.93\"/></radialGradient>");
            v.Raw("<rect x=\"0\" y=\"0\" width=\"64\" height=\"32\" fill=\"url(#vg)\"/>");
            _scrim = Make("scrim", v.Markup, 64, 32, 0);
            var f = new UiSvg(8, 8).Box(0, 0, 8, 8, new BoxStyle { Background = "#fffdf4" });
            _flash = Make("flash", f.Markup, 8, 8, 0);
            // the glow behind the crest, the rays, the shock ring (drawn small, scaled up: they're soft)
            var g = new UiSvg(GLOW, GLOW);
            g.Def($"<radialGradient id=\"gl\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.35\" stop-color=\"{glowC}\" stop-opacity=\"0.85\"/><stop offset=\"1\" stop-color=\"{glowC}\" stop-opacity=\"0\"/></radialGradient>");
            g.Raw($"<circle cx=\"{GLOW / 2}\" cy=\"{GLOW / 2}\" r=\"{GLOW / 2}\" fill=\"url(#gl)\"/>");
            _glow = Make("glow", g.Markup, GLOW, GLOW, 0);
            var r = new UiSvg(RAYS, RAYS);
            r.Def($"<radialGradient id=\"ry\" cx=\"0.5\" cy=\"0.5\" r=\"0.5\"><stop offset=\"0.15\" stop-color=\"#fffbe6\" stop-opacity=\"0.95\"/><stop offset=\"0.5\" stop-color=\"{glowC}\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"{glowC}\" stop-opacity=\"0\"/></radialGradient>");
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < 18; i++)
            {
                double a0 = (i * 20 - 4.5) * Math.PI / 180, a1 = (i * 20 + 4.5) * Math.PI / 180, c = RAYS / 2, R = RAYS / 2;
                sb.Append($"M{F(c)} {F(c)}L{F(c + R * Math.Sin(a0))} {F(c - R * Math.Cos(a0))}L{F(c + R * Math.Sin(a1))} {F(c - R * Math.Cos(a1))}Z");
            }
            r.Raw($"<path d=\"{sb}\" fill=\"url(#ry)\"/>");
            _rays = Make("rays", r.Markup, RAYS, RAYS, 0);
            var ring = new UiSvg(RING, RING);
            ring.Raw($"<circle cx=\"{RING / 2}\" cy=\"{RING / 2}\" r=\"{RING / 2 - 4}\" fill=\"none\" stroke=\"#fffbe6\" stroke-width=\"5\"/>");
            _ring = Make("ring", ring.Markup, RING, RING, 0);
            // the two crests, drawn at the reveal's size (the new one only shrinks from there)
            _old = Make("old", LevelLooks.Crest(Math.Max(1, From), _kR, LevelLooks.Parts.All).Markup, CW * _kR, CH * _kR, 30 * _kR);
            _new = Make("new", LevelLooks.Crest(To, _kR, LevelLooks.Parts.All).Markup, CW * _kR, CH * _kR, 30 * _kR);
            // "LEVEL UP!"
            var (tw, th) = LetteringSize("LEVEL UP!", 46);
            _titleW = tw; _titleH = th;
            var ts = new UiSvg(tw, th);
            Lettering(ts, "LEVEL UP!", "gold", 46, 0, 0);
            _title = Make("title", ts.Markup, tw, th, 8);
            // the new look's name on a wood plaque
            string name = _lookName + " crest";
            var nt = Ink(16);
            _nameW = Kit.W(name, nt) + 40;
            var ns = new UiSvg(_nameW, NAME_H);
            Plaque(ns, 0, 0, _nameW, NAME_H, "vel");
            ns.Text(name, 0, (NAME_H - LH(nt)) / 2, nt, _nameW, 0.5f);
            _name = Make("name", ns.Markup, _nameW, NAME_H, 8);
            // YOU UNLOCKED
            var ht = Halo(15, 2.4f);
            var hs = TextBox("YOU UNLOCKED", ht);
            _head = Make("head", hs.Markup, hs.W, hs.H, 4);
            // the cards (pictures shown as they are)
            for (int i = 0; i < Cards.Count; i++) _cards.Add(new ScreenPiece { Id = "card" + i, Picture = Cards[i].Picture, W = _cardW, H = _cardH, Margin = 0 });
            // the row's arrows
            _arrowL = Make("arrowL", Arrow(false), 26, 34, 4);
            _arrowR = Make("arrowR", Arrow(true), 26, 34, 4);
            // the button
            var b = _btn;
            _lip = Make("go-lip", b.LipMarkup(), b.RingW, b.RingH, 2);
            _face = Make("go", b.FaceMarkup(), b.RingW, b.RingH, 2);
            // the burst: stars, sparkles and confetti
            var rnd = new Random(To * 7919 + From);
            string[] conf = { "#ff6b8a", "#ffd84a", "#6ad8ff", "#7ee07a", "#c896ff", "#ff9a3a" };
            for (int i = 0; i < 26; i++)
            {
                string svg; float s;
                if (i % 3 == 0) { s = 18; svg = Star(s, i % 2 == 0 ? "#ffd84a" : "#fffbe6"); }
                else if (i % 3 == 1) { s = 14; svg = new UiSvg(s, s).Box(2, 4.5f, 10, 5, new BoxStyle { Background = conf[i % conf.Length], Radius = 1.5f }).Markup; }
                else { s = 12; svg = Spark(s, i % 2 == 0 ? "#ffffff" : conf[(i + 2) % conf.Length]); }
                _parts.Add(new Particle
                {
                    P = Make("p" + i, svg, s, s, 1), S = s,
                    Ang = i * 360.0 / 26 + rnd.NextDouble() * 12, Speed = 0.22 + rnd.NextDouble() * 0.3, Spin = (rnd.NextDouble() - 0.5) * 0.9,
                    Life = 1000 + rnd.NextDouble() * 600, Delay = rnd.NextDouble() * 60,
                });
            }
            // brought in one a frame (the old crest and the dim in the first): what's needed first, first
            _order.Add(_scrim); _order.Add(_old);
            _order.Add(_glow); _order.Add(_new); _order.Add(_flash); _order.Add(_rays); _order.Add(_ring); _order.Add(_title); _order.Add(_name);
            foreach (var p in _parts) _order.Add(p.P);
            _order.Add(_head);
            foreach (var c in _cards) _order.Add(c);
            _order.Add(_arrowL); _order.Add(_arrowR); _order.Add(_lip); _order.Add(_face);
            _in.Add(_scrim); _in.Add(_old);
        }

        internal static string Star(float s, string c)
        {
            var u = new UiSvg(s, s);
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < 10; i++)
            {
                double a = i * Math.PI / 5, rr = i % 2 == 0 ? s / 2 - 1 : s / 4.6;
                sb.Append(i == 0 ? "M" : "L").Append(F(s / 2 + rr * Math.Sin(a))).Append(' ').Append(F(s / 2 - rr * Math.Cos(a)));
            }
            u.Raw($"<path d=\"{sb}Z\" fill=\"{c}\" stroke=\"#6b4426\" stroke-width=\"1.1\" stroke-linejoin=\"round\"/>");
            return u.Markup;
        }

        internal static string Spark(float s, string c)
        {
            var u = new UiSvg(s, s);
            float m = s / 2, R = s / 2 - 0.5f, q = R * 0.18f;
            u.Raw($"<path d=\"M{F(m)} {F(m - R)}Q{F(m + q)} {F(m - q)} {F(m + R)} {F(m)}Q{F(m + q)} {F(m + q)} {F(m)} {F(m + R)}Q{F(m - q)} {F(m + q)} {F(m - R)} {F(m)}Q{F(m - q)} {F(m - q)} {F(m)} {F(m - R)}Z\" fill=\"{c}\"/>");
            return u.Markup;
        }

        static string Arrow(bool right)
        {
            var u = new UiSvg(26, 34);
            u.Box(0, 0, 26, 34, new BoxStyle { Background = "rgba(40,16,60,0.55)", Radius = 13 });
            string d = right ? "M10 10 L17 17 L10 24" : "M16 10 L9 17 L16 24";
            u.Raw($"<path d=\"{d}\" fill=\"none\" stroke=\"#fff6e2\" stroke-width=\"3.4\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
            return u.Markup;
        }

        // ---- the row's scroll ---------------------------------------------------------------------------------------
        float RowTotal => Cards.Count * _cardW + Math.Max(0, Cards.Count - 1) * GAP;
        float ViewX => EDGE;
        float ViewW => W - 2 * EDGE;
        bool Overflows => RowTotal > ViewW - 16;
        float MaxScroll => Math.Max(0, RowTotal + 16 - ViewW);
        double _scroll, _vel, _lastT = double.NaN;
        bool _drag, _dragMoved;
        float _dragX0, _lastX;
        double _scroll0, _lastMoveT;

        void Glide(double now)
        {
            double dt = double.IsNaN(_lastT) ? 16 : Math.Min(50, now - _lastT);
            _lastT = now;
            if (_drag || Math.Abs(_vel) < 0.005) { if (!_drag) _vel = 0; return; }
            _scroll += _vel * dt;
            _vel *= Math.Exp(-dt / 330);
            if (_scroll < 0) { _scroll = 0; _vel = 0; }
            if (_scroll > MaxScroll) { _scroll = MaxScroll; _vel = 0; }
        }

        // ---- the pointer --------------------------------------------------------------------------------------------
        string _pressed;
        bool Ready => T >= ButtonAt + 200;

        public void Down(float x, float y)
        {
            _pressed = null;
            if (_end != null) return;
            if (Ready && InButton(x, y)) { _pressed = "go"; return; }
            if (T >= CARD_AT && Overflows && y >= _rowY - 6 && y < _rowY + _cardH + 6)
            {
                _drag = true; _dragMoved = false; _dragX0 = _lastX = x; _scroll0 = _scroll; _vel = 0; _lastMoveT = _t.Now;
            }
        }

        public void Move(float x, float y)
        {
            if (_pressed == "go" && !InButton(x, y)) _pressed = null;
            if (!_drag) return;
            if (!_dragMoved && Math.Abs(x - _dragX0) > 6) _dragMoved = true;
            if (!_dragMoved) return;
            double now = _t.Now, dt = Math.Max(1, now - _lastMoveT);
            _scroll = Math.Max(0, Math.Min(MaxScroll, _scroll0 - (x - _dragX0)));
            _vel = 0.6 * _vel + 0.4 * (-(x - _lastX) / dt);
            _lastX = x; _lastMoveT = now;
        }

        public void Up(float x, float y)
        {
            bool dragged = _drag && _dragMoved;
            _drag = false;
            if (dragged) { if (_t.Now - _lastMoveT > 80) _vel = 0; return; }
            if (_end != null) { _pressed = null; return; }
            if (_pressed == "go" && InButton(x, y))
            {
                _pressed = null;
                Audio.Snd.Play("tap");
                if (HasPrize && OnCollect != null) { _end = "claim"; _endAt = _t.Now; _toast = null; OnCollect(); }
                else Close();
                return;
            }
            _pressed = null;
            // a tap while it plays: on to the next part (the reveal, then the end)
            double t = T;
            if (t < BURST - 80) _skip += BURST - 80 - t;
            else if (t < RISE_AT && Cards.Count > 0) _skip += RISE_AT - t;
            else if (t < ButtonAt) _skip += ButtonAt - t;
        }

        /// <summary>Android's back: it closes (not once COLLECT was pressed).</summary>
        public void Back() { if (_end == null) Close(); }

        // ---- COLLECT ---------------------------------------------------------------------------------------------------
        // _end: null (playing / the button up), "claim" (COLLECT pressed, the claim on its way), "fly" (paid: the coins and
        // gems flying, the rest faded), "chests" (the host's chests over it), "close" (fading out)
        public const double CONTENT_OUT = 240, CLOSE_MS = 280, GEMS_AFTER = 260, TOAST_MS = 2600;
        string _end;
        double _endAt, _fadeAt = double.NaN, _closeAt = double.NaN, _toastAt;
        bool _collected, _flown, _gemsComing, _closed, _preloaded;
        PurseFly _coinsFly, _gemsFly;
        string _toast;
        ScreenPiece _toastPiece;

        /// <summary>The claim's answer: `coins` and `gems` fly into their counters (none: nothing flies); `chests`: chests
        /// follow (OnFlown opens them).</summary>
        public void Paid(double coins, double gems, bool chests)
        {
            if (_end != "claim") return;
            _end = "fly"; _endAt = _fadeAt = _t.Now; _collected = true;
            var (bx, by) = ButtonXY;
            float fx = bx + _btnRingW / 2, fy = by + _btnH / 2;
            double c0 = Coins, g0 = Gems;
            if (coins > 0)
            {
                _coinsFly ??= new PurseFly(_t, W);
                // (left of the gems' counter when both come, clear of its gem, which reaches 11 out of its left end)
                _coinsFly.Right = PurseFly.PURSE_RIGHT + (gems > 0 ? PurseFly.CounterW(g0, g0 + gems) + 24 : 0);
                _coinsFly.Start("coins", c0, coins, fx, fy);
            }
            if (gems > 0)
            {
                _gemsFly ??= new PurseFly(_t, W);
                _gemsFly.Right = PurseFly.PURSE_RIGHT;
                if (coins > 0) { _gemsComing = true; _t.SetTimeout(() => { _gemsComing = false; _gemsFly.Start("gems", g0, gems, fx, fy); }, GEMS_AFTER); }
                else _gemsFly.Start("gems", g0, gems, fx, fy);
            }
            Coins = c0 + coins; Gems = g0 + gems;
        }

        /// <summary>The claim failed: `message` over the button, which can be pressed again.</summary>
        public void Failed(string message)
        {
            if (_end != "claim") return;
            _end = null;
            _toast = message; _toastAt = _t.Now; _toastPiece = null;
        }

        /// <summary>Fades it all out, then OnDone (once).</summary>
        public void Close()
        {
            if (_end == "close") return;
            _end = "close"; _endAt = _closeAt = _t.Now;
        }

        (float x, float y) ButtonXY => (W / 2 - _btnW / 2, Cards.Count > 0 ? _rowY + _cardH + 12 : NameY(1) + NAME_H + 14);
        /// <summary>The button's middle once it's up (dp: a test's tap).</summary>
        public (float x, float y) ButtonMid { get { var (x, y) = ButtonXY; return (x + _btnW / 2, y + _btnH / 2); } }
        bool InButton(float x, float y)
        {
            var (bx, by) = ButtonXY;
            return x >= bx - 6 && x < bx + _btnW + 6 && y >= by - 6 && y < by + _btnH + 6;
        }

        // ---- each frame -------------------------------------------------------------------------------------------
        static double Clamp01(double v) => v < 0 ? 0 : v > 1 ? 1 : v;
        static double Lerp(double a, double b, double p) => a + (b - a) * p;
        double Rise => Cards.Count == 0 ? 0 : InOutCubic(Clamp01((T - RISE_AT) / RISE_MS));
        float K(double rise) => (float)Lerp(_kR, _kF, rise);
        float Top(double rise) => (float)Lerp(_topR, _topF, rise);
        float NameY(double rise) => Top(rise) + CH * K(rise) + 4;
        int _sounds;

        public List<ScreenPiece> Pieces()
        {
            double t = T;
            Glide(_t.Now);
            Sounds(t);
            // bring in the next piece (one a frame)
            foreach (var p in _order) if (!_in.Contains(p)) { _in.Add(p); break; }

            _list.Clear();
            double now = _t.Now;
            // the fades: once paid, all but the dim; closing, all of it
            _content = double.IsNaN(_fadeAt) ? 1 : 1 - OutQuad(Clamp01((now - _fadeAt) / CONTENT_OUT));
            _all = double.IsNaN(_closeAt) ? 1 : 1 - Clamp01((now - _closeAt) / CLOSE_MS);
            double rise = Rise;
            float k = K(rise), top = Top(rise);
            float cx = W / 2, cy = top + LevelLooks.Cy * k;   // the medallion's middle

            // the dim
            double dim = OutQuad(Clamp01(t / FADE_MS));
            Put(_scrim, Affine.Translate(-10, -10) * Affine.ScaleBy((W + 20) / 64.0, (H + 20) / 32.0), dim);

            // the rays and the glow behind the crest
            double after = t - BURST;
            double raysOp = after < 0 ? 0 : OutQuad(Clamp01(after / 350)) * 0.9;
            float raysK = (float)((_kR * 1.9 + (after < 0 ? 0 : 0.25 * OutBack(Clamp01(after / 600)))) * (k / _kR));
            Put(_rays, Affine.Translate(cx, cy) * Affine.Rotate(t * 0.014) * Affine.ScaleBy(raysK * 1.0, raysK * 1.0) * Affine.Translate(-RAYS / 2, -RAYS / 2), raysOp);
            double charge = Clamp01((t - CHARGE_AT) / (BURST - CHARGE_AT));
            double glowOp = after < 0 ? 0.25 + 0.75 * charge * charge : Math.Max(0.55, 1 - after / 700);
            float glowK = (float)((after < 0 ? 1.1 + 0.9 * charge * charge : 2.0 + 0.15 * Math.Sin(t / 420)) * k);
            if (t > OLD_AT) Put(_glow, Affine.Translate(cx, cy) * Affine.ScaleBy(glowK, glowK) * Affine.Translate(-GLOW / 2, -GLOW / 2), glowOp * Clamp01((t - OLD_AT) / 300));

            // the old crest: pops in, charges (shakes harder and harder), and is gone in the flash
            if (t < BURST)
            {
                double pop = OutBack(Clamp01((t - OLD_AT) / OLD_MS));
                double a = charge * charge;
                double rot = Math.Sin(t * 0.085) * 7 * a + Math.Sin(t * 0.031) * 2 * a;
                double dx = Math.Sin(t * 0.13) * 3.2 * a, dy = Math.Cos(t * 0.11) * 2.2 * a;
                double s = (0.35 + 0.65 * pop) * (1 + 0.1 * a + 0.025 * Math.Sin(t * 0.06) * a);
                Put(_old, Around(cx + dx, cy + dy, s, rot, k / _kR), t < OLD_AT ? 0 : Clamp01((t - OLD_AT) / 120));
            }
            // the ring
            if (after >= 0 && after < 650)
            {
                double p = OutCubic(after / 650);
                double s = (0.6 + 3.4 * p) * _kR;
                Put(_ring, Affine.Translate(cx, cy) * Affine.ScaleBy(s, s) * Affine.Translate(-RING / 2, -RING / 2), 0.9 * (1 - p));
            }
            // the new crest: pops in big and settles, then bobs gently
            if (after >= 0)
            {
                double p = Clamp01(after / 560);
                double s = after < 560 ? Lerp(1.45, 1, OutBack2(p)) : 1;
                double bob = after > 900 ? Math.Sin((after - 900) / 380) * 2.2 : 0;
                Put(_new, Around(cx, cy + (float)bob * k / _kR, s, 0, k / _kR), Clamp01(after / 90));
            }
            else Put(_new, Affine.Translate(cx, cy), 0);
            // the burst
            foreach (var q in _parts)
            {
                double u = after - q.Delay;
                if (u < 0 || u > q.Life) { Put(q.P, Affine.Translate(cx, cy), 0); continue; }
                double a = q.Ang * Math.PI / 180, sp = q.Speed * (_kR / 1.5);
                double px = cx + Math.Sin(a) * sp * u * 1.05, py = _topR + LevelLooks.Cy * _kR - Math.Cos(a) * sp * u - 0.08 * u + 0.00042 * u * u;
                double op = u < q.Life * 0.65 ? 1 : 1 - (u - q.Life * 0.65) / (q.Life * 0.35);
                double sc = 1.1 - 0.35 * (u / q.Life);
                Put(q.P, Affine.Translate(px, py) * Affine.Rotate(q.Spin * u) * Affine.ScaleBy(sc, sc) * Affine.Translate(-q.S / 2, -q.S / 2), op);
            }
            // "LEVEL UP!": pops in over the crest, and goes as the crest moves up
            {
                double p = Clamp01((t - LETTER_AT) / 420);
                double s = t < LETTER_AT ? 0.3 : Lerp(0.3, 1, OutBack2(p));
                double op = Clamp01((t - LETTER_AT) / 140) * (1 - Clamp01(rise * 1.6));
                float ty = top - _titleH + 6 - (float)(rise * 30);
                Put(_title, Affine.Translate(W / 2, ty + _titleH / 2) * Affine.ScaleBy(s, s) * Affine.Translate(-_titleW / 2, -_titleH / 2), op);
            }
            // the look's name, under the crest
            {
                double p = Clamp01((t - NAME_AT) / 360);
                float ny = NameY(rise);
                Put(_name, Affine.Translate(W / 2 - _nameW / 2, ny + (float)((1 - OutCubic(p)) * 10)), p);
            }
            // what was unlocked
            if (Cards.Count > 0)
            {
                double hp = Clamp01((t - HEAD_AT) / 300);
                Put(_head, Affine.Translate(W / 2 - _head.W / 2, _headY + (float)((1 - OutCubic(hp)) * 8)), hp);
                bool over = Overflows;
                float x0 = over ? ViewX + 8 - (float)_scroll : (W - RowTotal) / 2;
                if (over) { _clip[0] = ViewX; _clip[1] = _rowY - 10; _clip[2] = ViewW; _clip[3] = _cardH + 20; _clip[4] = 16; }
                float[] clip = over ? _clip : null;
                for (int i = 0; i < _cards.Count; i++)
                {
                    double at = CardAt(i), p = Clamp01((t - at) / CARD_MS);
                    double s = t < at ? 0.5 : Lerp(0.5, 1, OutBack2(p));
                    float x = x0 + i * (_cardW + GAP);
                    var c = _cards[i];
                    c.Clip = clip;
                    if (x + _cardW < ViewX - 4 || x > ViewX + ViewW + 4) { Put(c, Affine.Translate(x, _rowY), 0); continue; }   // (out of view: not drawn)
                    Put(c, Affine.Translate(x + _cardW / 2, _rowY + _cardH / 2) * Affine.ScaleBy(s, s) * Affine.Translate(-_cardW / 2, -_cardH / 2), Clamp01((t - at) / 140));
                }
                // the arrows at the ends with more
                double ap = Clamp01((t - CardAt(_popped)) / 300);
                double nudge = Math.Sin(t / 260) * 2.5;
                Put(_arrowL, Affine.Translate(ViewX - 13 - (float)nudge, _rowY + _cardH / 2 - 17), over && _scroll > 4 ? ap : 0);
                Put(_arrowR, Affine.Translate(ViewX + ViewW - 13 + (float)nudge, _rowY + _cardH / 2 - 17), over && _scroll < MaxScroll - 4 ? ap : 0);
            }
            // the button
            {
                double p = Clamp01((t - ButtonAt) / 380);
                var (bx, by) = ButtonXY;
                double s = t < ButtonAt ? 0.4 : Lerp(0.4, 1, OutBack2(p));
                bool held = _pressed == "go" || _end == "claim";
                // (pressed and pulsing while the claim is on its way)
                if (_end == "claim") p *= 0.78 + 0.22 * Math.Cos((now - _endAt) / 170);
                const float L = CardArt.ButtonLook.Lip;
                float rw = _btnRingW, bh = _btnH;
                var pop = Affine.Translate(bx + rw / 2, by + bh / 2) * Affine.ScaleBy(s, s) * Affine.Translate(-rw / 2, -bh / 2);
                var press = held ? Affine.Translate(rw / 2, bh / 2) * Affine.ScaleBy(0.92, 0.92) * Affine.Translate(-rw / 2, -bh / 2) : Affine.Identity;
                Put(_lip, pop * press * Affine.Translate(0, L), p);
                Put(_face, pop * press, p);
            }
            // a failed claim's line, over the button
            if (_toast != null && now - _toastAt < TOAST_MS)
            {
                if (_toastPiece == null)
                {
                    var ts = TextBox(_toast, Halo(14));
                    _toastPiece = Make("toast", ts.Markup, ts.W, ts.H, 4);
                }
                double u = now - _toastAt, op = Math.Min(1, u / 150) * Math.Min(1, (TOAST_MS - u) / 300);
                var (_, tby) = ButtonXY;
                _toastPiece.Transform = Affine.Translate(W / 2 - _toastPiece.W / 2, tby - _toastPiece.H - 6);
                _toastPiece.Opacity = (float)(op * _all);
                _list.Add(_toastPiece);
            }
            // the counters, the coins and gems flying into them (or, while COLLECT waits, their drawings made ahead, hidden)
            if (_end == null && HasPrize && Ready && OnCollect != null)
            {
                if (!_preloaded) { _preloaded = true; Audio.Snd.Preload(new[] { "coinShower", "sparkle", "coin" }); }
                if (ExpectCoins > 0) (_coinsFly ??= new PurseFly(_t, W)).Stage(_list, "coins", Coins, ExpectCoins);
                if (ExpectGems > 0) (_gemsFly ??= new PurseFly(_t, W)).Stage(_list, "gems", Gems, ExpectGems);
            }
            else { _coinsFly?.Unstage(); _gemsFly?.Unstage(); }
            _coinsFly?.Pieces(_list, (float)_all);
            _gemsFly?.Pieces(_list, (float)_all);
            // in, and gone back up: the chests (the host), or the end; faded out: gone (each on the next frame's clock,
            // before it's drawn: OnDone takes the screen away)
            if (_end == "fly" && now - _fadeAt >= CONTENT_OUT && !_gemsComing && !(_coinsFly?.Up ?? false) && !(_gemsFly?.Up ?? false))
            {
                _end = "chests";
                _t.SetTimeout(() => OnFlown?.Invoke(), 0);
            }
            if (_end == "close" && !_closed && now - _closeAt >= CLOSE_MS)
            {
                _closed = true;
                _t.SetTimeout(() => OnDone?.Invoke(_collected), 0);
            }
            // the flash, over it all
            {
                double op = after < -70 ? 0 : after < 0 ? (after + 70) / 70 * 0.9 : 0.9 * (1 - OutQuad(Clamp01(after / 420)));
                Put(_flash, Affine.Translate(-10, -10) * Affine.ScaleBy((W + 20) / 8.0, (H + 20) / 8.0), op);
            }
            return _list;
        }

        // the crest piece (drawn at the reveal's scale) placed with its medallion's middle at (x, y), scaled `s` x `k`
        // (the rise's shrink) and turned `deg` about that middle
        Affine Around(double x, double y, double s, double deg, double k) =>
            Affine.Translate(x, y) * Affine.Rotate(deg) * Affine.ScaleBy(s * k, s * k) * Affine.Translate(-LevelLooks.Cx * _kR, -LevelLooks.Cy * _kR);

        double _content = 1, _all = 1;

        void Put(ScreenPiece p, Affine m, double opacity)
        {
            if (!_in.Contains(p)) return;
            p.Transform = m;
            p.Opacity = (float)Math.Max(0, Math.Min(1, opacity * (p == _scrim ? _all : _all * _content)));
            _list.Add(p);
        }

        readonly float[] _clip = new float[5];

        // the sounds, each once, in order
        static readonly (double, string)[] SOUNDS = { (CHARGE_AT, "sd_xpFill"), (BURST - 20, "sd_levelUp"), (BURST + 40, "sd_confetti"), (NAME_AT, "sparkle"), (HEAD_AT, "sd_unlock") };
        void Sounds(double t)
        {
            var at = SOUNDS;
            while (_sounds < at.Length && t >= at[_sounds].Item1)
            {
                // (a skip past several plays only the last of them)
                if (_sounds + 1 >= at.Length || t < at[_sounds + 1].Item1) Audio.Snd.Play(at[_sounds].Item2);
                _sounds++;
            }
            int cardSounds = _sounds - at.Length;
            if (_sounds >= at.Length && cardSounds < _popped && t >= CardAt(cardSounds)) { Audio.Snd.Play("popOpen"); _sounds++; }
        }
    }
}
