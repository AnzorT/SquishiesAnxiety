// A prize flying into its counter: the Daily Spin's Collect on coins or gems (the user's ask of 2026-12-04, SpinView)
// and the LEVEL UP screen's COLLECT (2026-12-08, LevelUpView: "if its coins or gems then of course we do like in the spin
// wheel"). The prize's counter (the menu's wood pill with its coin or gem, HudArt) drops in at the top right, the coins
// burst out of where the button was, hover a moment and fly into it one after another, its number counting up as each
// lands, then "+500" under it, and then it goes back up off the screen. Pure C#; its pieces' drawings are made once
// (and can be drawn ahead, hidden: Stage) and moved each frame (OPTIMIZATION.md).
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Menu;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Screens.Kit;

namespace SquishSquad.Screens
{
    public sealed class PurseFly
    {
        // ms from Start: the counter drops in (PURSE_IN); coin i bursts out at i x OUT_STEP (OUT_MS), hovers, leaves for the
        // counter at GO_AT + i x GO_STEP and lands GO_MS (+ a little) later; each landing bumps the counter (BUMP_MS), the
        // last one more, and "+500" rises under it (PLUS_MS); LEAVE_AT after the last landing the counter goes back up off
        // the screen (LEAVE_MS, the user's ask of 2026-12-04), "+500" with it.
        public const double PURSE_IN = 380, OUT_MS = 300, OUT_STEP = 14, GO_AT = 430, GO_STEP = 50, GO_MS = 440, BUMP_MS = 190, PLUS_MS = 1100,
            LEAVE_AT = 900, LEAVE_MS = 360;
        public const int MAX_FLY = 10;
        // the counter: the menu's pill (HudArt, its HUD px x K = dp) as high as the menu's (9 + (40 - 32) / 2), 24 in from
        // the right; its coin / gem picture where the menu's export puts it from the pill (dp: Resources/Menu/menu.json)
        public const float PURSE_TOP = 13 * HudArt.K, PURSE_RIGHT = 24;
        static readonly string CoinPic = ShopArt.Coin(0), GemPic = ShopArt.Gem(0);
        static readonly Func<double, double> OutCubic = Easing.Out(Easing.Cubic), OutBack = Easing.Out(Easing.Back(1.7)), Drop = Easing.Out(Easing.Back(1.2)), Rise = Easing.In(Easing.Back(1.2));

        readonly Ticker _t;
        readonly float _w;
        /// <summary>How far in from the screen's right edge the counter's right end is (dp).</summary>
        public float Right = PURSE_RIGHT;
        /// <summary>Instead of Right and PURSE_TOP: the counter's top-left (dp), over a counter that's on the screen already
        /// (the first-run tutorial's gift: the menu's own pills; NaN: not).</summary>
        public float Left = float.NaN, Top = float.NaN;

        sealed class Coin { public double Out, Go, Land; public float Sx, Sy, Bx, By, Bend; }
        readonly Coin[] _coins = new Coin[MAX_FLY];
        int _flyN, _flyCount, _heard;
        double _flyAt, _flyEnd;
        /// <summary>The counter up at the top right: "coins" or "gems" (null: none yet).</summary>
        string _purse;
        double _purseFrom, _purseTo;
        float _purseHudW;
        int _staged;
        double _digitsOf = double.NaN;
        string _digits;
        // (the strings and markup the counter shows, made when they change: Pieces() runs every frame)
        sealed class Drawn { public string Text; public float W = -1; public string Svg; }
        readonly Drawn _coinsDigits = new Drawn(), _gemsDigits = new Drawn();
        readonly Dictionary<float, string> _bodies = new Dictionary<float, string>();
        readonly Kept _kept = new Kept();
        double _plusFor = double.NaN, _stageAmount = double.NaN, _stageFromN = double.NaN;
        string _plus, _stageFrom, _stageKind;
        float _stageW;
        static readonly TextStyle PlusT = Ink(21);
        // (the pieces' ids, made once)
        static readonly string[] COIN_FLY = Ids("coins-fly", MAX_FLY), GEM_FLY = Ids("gems-fly", MAX_FLY);
        static string[] Ids(string pre, int n) { var a = new string[n]; for (int i = 0; i < n; i++) a[i] = pre + i; return a; }

        public PurseFly(Ticker ticker, float screenW) { _t = ticker; _w = screenW; }

        /// <summary>A prize that flies: coins or gems, more than none.</summary>
        public static bool IsPurse(string kind, double amount) => (kind == "coins" || kind == "gems") && amount > 0;
        /// <summary>The sound of the first one landing (preload it with "coin" before Start).</summary>
        public static string LandSound(string kind) => kind == "gems" ? "sparkle" : "coinShower";
        static (string body, string digits, string icon, string plus) PurseIds(string kind) => kind == "gems" ? ("gems-body", "gems-digits", "gems-icon", "gems-plus") : ("coins-body", "coins-digits", "coins-icon", "coins-plus");
        static float PurseHudW(double from, double to) => Math.Max(HudArt.PillWidth(HudValues.Fmt(from)), HudArt.PillWidth(HudValues.Fmt(to)));
        Frame PurseBox(float hudW) { float w = hudW * HudArt.K, h = HudArt.PillH * HudArt.K; return new Frame(float.IsNaN(Left) ? _w - Right - w : Left, float.IsNaN(Top) ? PURSE_TOP : Top, w, h); }
        static Frame IconBox(string kind) => kind == "gems" ? new Frame(-11.16f, -5.24f, 41.24f, 46.22f) : new Frame(-16.09f, -8.08f, 50.49f, 50.84f);
        string PlusOf(double amount) { if (amount != _plusFor) { _plusFor = amount; _plus = "+" + HudValues.Fmt(amount); } return _plus; }

        /// <summary>The counter's width (dp) for a count from `from` to `to` (to place another counter left of it).</summary>
        public static float CounterW(double from, double to) => PurseHudW(from, to) * HudArt.K;

        /// <summary>The kind up (or last up): "coins" / "gems", null before the first.</summary>
        public string Kind => _purse;
        /// <summary>Whether the counter is on screen (not yet gone back up after its count).</summary>
        public bool Up => _purse != null && _t.Now - _flyAt - _flyEnd - LEAVE_AT < LEAVE_MS;
        /// <summary>When the counter will have gone back up (the clock's ms; 0: none started).</summary>
        public double GoneAt => _purse == null ? 0 : _flyAt + _flyEnd + LEAVE_AT + LEAVE_MS;

        /// <summary>`amount` of `kind` flies from (fx, fy) (the button's middle, dp) into the counter, counting up from `from`.</summary>
        public void Start(string kind, double from, double amount, float fx, float fy)
        {
            _purse = kind;
            _purseFrom = from;
            _purseTo = from + amount;
            _purseHudW = PurseHudW(_purseFrom, _purseTo);
            _flyAt = _t.Now;
            _flyEnd = 0;
            _heard = 0;
            _staged = 0;
            // 5 coins for the smallest prizes, 10 for 500 coins or 50 gems
            _flyN = Math.Max(5, Math.Min(MAX_FLY, (int)Math.Round(2 + 1.4 * Math.Log(amount / (kind == "gems" ? 1.0 : 10.0), 2))));
            // out round the button in a ring, the first one on the counter's side, then into the counter in turn
            var q = Target();
            var rnd = new Random(7 + 31 * _flyCount++);
            double a0 = Math.Atan2(q.y - fy, q.x - fx);
            for (int i = 0; i < _flyN; i++)
            {
                var c = _coins[i] ??= new Coin();
                double a = a0 + 2 * Math.PI * (i + 0.4 * (rnd.NextDouble() - 0.5)) / _flyN, r = 46 + 38 * rnd.NextDouble();
                c.Sx = fx + (float)((rnd.NextDouble() - 0.5) * 24);
                c.Sy = fy + (float)((rnd.NextDouble() - 0.5) * 10);
                c.Bx = fx + (float)(Math.Cos(a) * r * 1.25);
                c.By = fy + (float)(Math.Sin(a) * r * 0.8);
                c.Out = i * OUT_STEP;
                c.Go = GO_AT + i * GO_STEP + 20 * rnd.NextDouble();
                c.Land = c.Go + GO_MS + 70 * rnd.NextDouble();
                c.Bend = (float)(-0.04 - 0.2 * rnd.NextDouble());
                if (c.Land > _flyEnd) _flyEnd = c.Land;
            }
        }

        // where the coins land: the middle of the counter's coin / gem picture, the counter at rest
        (float x, float y) Target()
        {
            var p = PurseBox(_purseHudW);
            var ic = IconBox(_purse);
            return (p.X + ic.X + ic.W / 2, p.Y + ic.Y + ic.H / 2 - 1);
        }

        // coin c at t ms from Start: its middle (dp), its size and opacity
        static (float x, float y, float s, float o) CoinAt(Coin c, double t, float qx, float qy)
        {
            double u = (t - c.Out) / OUT_MS;
            if (u < 1)
            {
                double e = OutCubic(u);
                return ((float)(c.Sx + (c.Bx - c.Sx) * e), (float)(c.Sy + (c.By - c.Sy) * e), (float)(0.3 + 0.7 * OutBack(u)), (float)Math.Min(1, u * 5));
            }
            // hovering where it burst to, bobbing gently
            double hx = c.Bx, hy = c.By - 2.5 * Math.Sin(2 * Math.PI * (Math.Min(t, c.Go) - c.Out - OUT_MS) / 900);
            if (t < c.Go) return ((float)hx, (float)hy, 1, 1);
            // then along a curve bowed up and back (Bend: of its length, sideways), speeding up into the counter
            double v = Math.Min(1, (t - c.Go) / (c.Land - c.Go)), f = v * v;
            double dx = qx - hx, dy = qy - hy, mx = hx + dx / 2 - dy * c.Bend, my = hy + dy / 2 + dx * c.Bend;
            double k0 = (1 - f) * (1 - f), k1 = 2 * (1 - f) * f, k2 = f * f;
            return ((float)(k0 * hx + k1 * mx + k2 * qx), (float)(k0 * hy + k1 * my + k2 * qy), (float)(1 - 0.25 * f), 1);
        }

        ScreenPiece BodyPiece(string kind, float hudW, Frame p, float opacity, Affine m)
        {
            // (the same wood pill for coins and gems; a piece each, so one can be drawn ahead while the other's up)
            if (!_bodies.TryGetValue(hudW, out var svg)) _bodies[hudW] = svg = HudArt.PillBody(hudW).Markup;
            return new ScreenPiece { Id = PurseIds(kind).body, Svg = svg, W = p.W, H = p.H, Margin = 20, Opacity = opacity, Transform = m * Affine.Translate(p.X, p.Y) };   // (its soft shadow reaches 18 below)
        }

        ScreenPiece DigitsPiece(string kind, string text, float hudW, Frame p, float opacity, Affine m)
        {
            var d = kind == "gems" ? _gemsDigits : _coinsDigits;
            if (d.Svg == null || d.Text != text || d.W != hudW) { d.Text = text; d.W = hudW; d.Svg = HudArt.PillDigits(text, hudW).Markup; }
            return new ScreenPiece { Id = PurseIds(kind).digits, Svg = d.Svg, W = p.W, H = p.H, Opacity = opacity, Transform = m * Affine.Translate(p.X, p.Y) };
        }

        ScreenPiece PlusPiece(string kind, string text, Frame p, float opacity, float dy)
        {
            var id = PurseIds(kind).plus;
            var (svg, w, h) = _kept.Get(id, text, () => TextBox(text, PlusT));
            return Piece(id, svg, w, h, p.X + p.W / 2 - w / 2, p.Bottom + 2 + dy, opacity);
        }

        /// <summary>The counter (once Start ran, till it has gone back up) and the coins on their way into it; `fade`
        /// multiplies their opacity (a screen closing over them).</summary>
        public void Pieces(List<ScreenPiece> list, float fade = 1)
        {
            if (_purse == null) return;
            double t = _t.Now - _flyAt;
            var p = PurseBox(_purseHudW);
            // landed so far: the number shown, and the bump of the last one (and a sound for the first and the last)
            int landed = 0;
            double last = -1, end = 0;
            for (int i = 0; i < _flyN; i++)
            {
                double l = _coins[i].Land;
                if (l > end) end = l;
                if (l <= t) { landed++; if (l > last) last = l; }
            }
            if (landed > _heard)
            {
                if (_heard == 0) Audio.Snd.Play(LandSound(_purse));
                if (landed == _flyN) Audio.Snd.Play("coin");
                _heard = landed;
            }
            // gone back up once the count's done: nothing left to draw
            double leave = t - end - LEAVE_AT;
            if (leave >= LEAVE_MS) return;
            double shown = landed >= _flyN ? _purseTo : _purseFrom + Math.Round((_purseTo - _purseFrom) * landed / _flyN);
            if (shown != _digitsOf) { _digitsOf = shown; _digits = HudValues.Fmt(shown); }
            // dropping in from above the screen, a little past its place and back, and at the end rising back up off it
            // (a little dip first); bumped about its middle
            float drop = t < PURSE_IN ? (float)(-(p.Bottom + 12) * (1 - Drop(t / PURSE_IN))) : 0;
            if (leave > 0) drop = (float)(-(p.Bottom + 12) * Rise(leave / LEAVE_MS));
            double s = last >= 0 && t - last < BUMP_MS ? 1 + (landed >= _flyN ? 0.16 : 0.07) * Math.Sin(Math.PI * (t - last) / BUMP_MS) : 1;
            float cx = p.X + p.W / 2, cy = p.Y + p.H / 2;
            var m = Affine.Translate(cx, cy + drop) * Affine.ScaleBy(s, s) * Affine.Translate(-cx, -cy);
            list.Add(BodyPiece(_purse, _purseHudW, p, fade, m));
            list.Add(DigitsPiece(_purse, _digits, _purseHudW, p, fade, m));
            var ic = IconBox(_purse);
            list.Add(new ScreenPiece { Id = PurseIds(_purse).icon, Picture = _purse == "gems" ? "Menu/hud/pill-gems" : "Menu/hud/pill-coins", W = ic.W, H = ic.H, Opacity = fade, Transform = m * Affine.Translate(p.X + ic.X, p.Y + ic.Y) });
            // "+500" rising under it once the last one's in (and going up with it as it leaves)
            double pt = (t - end) / PLUS_MS;
            if (pt >= 0 && pt < 1)
                list.Add(PlusPiece(_purse, PlusOf(_purseTo - _purseFrom), p, fade * (float)(pt < 0.12 ? pt / 0.12 : pt > 0.7 ? (1 - pt) / 0.3 : 1), (float)(8 * (1 - OutCubic(Math.Min(1, pt * 3)))) + (leave > 0 ? drop : 0)));
            if (t >= end) return;
            var (qx, qy) = Target();
            string pic = _purse == "gems" ? GemPic : CoinPic;
            var ids = _purse == "gems" ? GEM_FLY : COIN_FLY;
            float size = _purse == "gems" ? 36 : 34;
            for (int i = 0; i < _flyN; i++)
            {
                var c = _coins[i];
                if (t < c.Out || t >= c.Land) continue;
                var (x, y, k, o) = CoinAt(c, t, qx, qy);
                list.Add(new ScreenPiece { Id = ids[i], Picture = pic, W = size, H = size, Opacity = o * fade, Transform = Affine.Translate(x, y) * Affine.ScaleBy(k, k) * Affine.Translate(-size / 2, -size / 2) });
            }
        }

        /// <summary>Before Start: the counter's drawings it will need (its pill, its number, the "+500"), drawn hidden one a
        /// frame (OPTIMIZATION.md: not all in one frame), so Start draws nothing new; the coins are pictures as they are.
        /// Called each frame while the prize waits (Unstage when it no longer does).</summary>
        public void Stage(List<ScreenPiece> list, string kind, double from, double amount)
        {
            if (_staged < 3) _staged++;
            if (_stageKind != kind || _stageFromN != from || _stageAmount != amount)
            {
                _stageKind = kind; _stageFromN = from; _stageAmount = amount;
                _stageFrom = HudValues.Fmt(from); _stageW = PurseHudW(from, from + amount);
            }
            var p = PurseBox(_stageW);
            if (_purse != kind || !Up)   // (the same counter still up: drawn as it is, Pieces)
            {
                list.Add(BodyPiece(kind, _stageW, p, 0, Affine.Identity));
                if (_staged >= 2) list.Add(DigitsPiece(kind, _stageFrom, _stageW, p, 0, Affine.Identity));
            }
            if (_staged >= 3) list.Add(PlusPiece(kind, PlusOf(amount), p, 0, 0));
        }

        /// <summary>No prize waits any more: the next Stage starts over.</summary>
        public void Unstage() => _staged = 0;
    }
}
