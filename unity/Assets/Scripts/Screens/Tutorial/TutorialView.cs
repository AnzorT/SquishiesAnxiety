// The first-run tutorial's look (TUTORIAL_PLAN.md, the user's spec of 2026-12-15): the screen dimmed with the target lit
// (a hole in the dim with a glowing ring round it), a hand tapping the target, the guide (the live Mittens rig, idle,
// his paws moving and his mouth talking while his line types out) at a side of the screen with a speech bubble by his
// mouth, a goal bar (Squish Time's "earn 100 coins") and the welcome gift (a box that drops in, wiggles and opens:
// the coins and gems fly into their counters, Screens/Common/PurseFly). App/Tutorial drives it step by step over every
// screen (its own camera) and decides what can be tapped.
// Speed (OPTIMIZATION.md): the dim is four one-colour pieces round the hole (UiPiece.SetColor) and one small picture of
// its rounded corners; every other part is a picture drawn once (kept by its key) and then only moved, scaled, faded or
// cut: the bubble's lines are drawn whole and typed out by cutting them (ScreenPiece.Clip), the goal bar's fill is cut
// to its share. Only the goal's count is drawn again, when it changes. Pure C# (no UnityEngine): tools/unity/screens-test
// draws it offline.
using System;
using System.Collections.Generic;
using System.Text;
using SquishSquad.Anim;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Screens.Kit;

namespace SquishSquad.Screens
{
    /// <summary>A box in screen dp (x, y from the top-left).</summary>
    public struct TutBox
    {
        public float X, Y, W, H;
        public TutBox(float x, float y, float w, float h) { X = x; Y = y; W = w; H = h; }
        public bool Contains(float px, float py) => px >= X && px < X + W && py >= Y && py < Y + H;
        public float Cx => X + W / 2;
        public float Cy => Y + H / 2;
        public TutBox Grow(float d) => new TutBox(X - d, Y - d, W + 2 * d, H + 2 * d);
    }

    public sealed class TutorialView
    {
        public readonly float W, H;
        readonly Ticker _t;
        readonly Kept _kept = new Kept();
        readonly List<ScreenPiece> _list = new List<ScreenPiece>();
        double Now => _t.Now;

        public TutorialView(float w, float h, Ticker ticker) { W = w; H = h; _t = ticker; }

        // ---- a value easing to where it's told (250 ms, ease out) -------------------------------------------------------
        sealed class Ease
        {
            double _from, _to, _at = -1e9, _ms;
            public Ease(double v) { _from = _to = v; }
            public double To => _to;
            public void Go(double to, double now, double ms = 260) { if (to == _to) return; _from = At(now); _to = to; _at = now; _ms = ms; }
            public void Jump(double v) { _from = _to = v; _at = -1e9; }
            public double At(double now)
            {
                double u = _ms <= 0 ? 1 : Math.Min(1, Math.Max(0, (now - _at) / _ms));
                u = 1 - (1 - u) * (1 - u) * (1 - u);
                return _from + (_to - _from) * u;
            }
        }

        // ---- the dim and its hole ------------------------------------------------------------------------------------------
        public const string DimColor = "rgba(18,8,30,0.62)";
        const float HolePad = 6, HoleR = 16;
        readonly Ease _dim = new Ease(0);
        TutBox? _hole;
        double _holeAt;

        /// <summary>The dim on or off (it fades).</summary>
        public void Dim(bool on) => _dim.Go(on ? 1 : 0, Now, on ? 320 : 260);
        public bool DimShown => _dim.At(Now) > 0.01;
        /// <summary>What's lit (null: the whole screen dimmed). A new place pops the ring once.</summary>
        public void Light(TutBox? target)
        {
            if (target.HasValue && _hole.HasValue && Same(target.Value, _hole.Value)) { _hole = target; return; }
            if (target.HasValue != _hole.HasValue || target.HasValue) _holeAt = Now;
            _hole = target;
        }
        static bool Same(TutBox a, TutBox b) => Math.Abs(a.X - b.X) < 3 && Math.Abs(a.Y - b.Y) < 3 && Math.Abs(a.W - b.W) < 3 && Math.Abs(a.H - b.H) < 3;
        /// <summary>The lit box as drawn (the target and its pad), null without one.</summary>
        public TutBox? Lit => _hole?.Grow(HolePad);

        // ---- the hand -----------------------------------------------------------------------------------------------------
        const float HandW = 50, HandH = 62, TipX = 15, TipY = 4;
        readonly Ease _handOp = new Ease(0);
        float _hx = -1, _hy, _hFromX, _hFromY;
        double _handAt;
        /// <summary>The hand tapping at (x, y) (screen dp), or gone (null).</summary>
        public void Hand(float? x, float? y)
        {
            if (x == null || y == null) { _handOp.Go(0, Now, 200); return; }
            if (_handOp.To > 0 && Math.Abs(x.Value - _hx) < 2 && Math.Abs(y.Value - _hy) < 2) return;
            bool was = _handOp.To > 0 && _hx >= 0;
            _hFromX = was ? HandX(Now) : x.Value + 60; _hFromY = was ? HandY(Now) : y.Value + 70;
            _hx = x.Value; _hy = y.Value; _handAt = Now;
            _handOp.Go(1, Now, 220);
        }
        /// <summary>The hand comes back and taps again (the player waited: TUTORIAL_PLAN's ~8 s).</summary>
        public void Nudge()
        {
            if (_handOp.To > 0) _handAt = Now - 500;
            if (_say != null && _bubbleOp.To > 0) _sayAt = Now;   // (he says it again: typed out again, his mouth moving)
        }
        float HandX(double now) { double u = Math.Min(1, (now - _handAt) / 500); u = 1 - Math.Pow(1 - u, 3); return (float)(_hFromX + (_hx - _hFromX) * u); }
        float HandY(double now) { double u = Math.Min(1, (now - _handAt) / 500); u = 1 - Math.Pow(1 - u, 3); return (float)(_hFromY + (_hy - _hFromY) * u); }

        // ---- the guide and his bubble -------------------------------------------------------------------------------------
        public const float GuideS = 170;   // the rig's 0-100 box on screen, dp
        readonly RigSlot _guide = new RigSlot { Key = "mittens", Move = "idle" };
        readonly Ease _guideIn = new Ease(0);
        bool _right;
        /// <summary>The guide's rig (the host reads nothing back; the view tells it its mouth and paws).</summary>
        public RigSlot Guide => _guide;
        /// <summary>The guide in (at the left or the right of the screen) or out (he slides off his side).</summary>
        public void ShowGuide(bool on, bool right)
        {
            if (on && _guideIn.At(Now) > 0.05 && right != _right) { _guideIn.Jump(0); }   // (the other side: he comes in from there)
            if (on) _right = right;
            _guideIn.Go(on ? 1 : 0, Now, on ? 520 : 360);
        }
        public bool GuideRight => _right;
        public bool GuideOut => _guideIn.To <= 0 && _guideIn.At(Now) < 0.01;
        float GuideX(double now)
        {
            double u = _guideIn.At(now);
            float home = _right ? W - GuideS + 4 : -4;
            float off = _right ? W + 10 : -GuideS - 10;
            return (float)(off + (home - off) * u);
        }
        float GuideY => H - GuideS * 0.93f;

        static readonly TextStyle SayT = T(Heavy, 15.5f, INK, 0, 21);
        static readonly TextStyle SayHi = T(Black, 15.5f, "#e8620c", 0, 21);
        const float BubbleMaxW = 300, BubblePadX = 16, BubblePadY = 11;
        const double CharMs = 26;
        string _say;
        double _sayAt;
        List<TextFlow.Line> _lines;
        TextFlow _flow;
        int[] _lineChars;
        int _chars;
        float _bw, _bh;
        bool _waitTap;
        readonly Ease _bubbleOp = new Ease(0);

        /// <summary>The guide says `text` (it types out; *words* in orange). `waitTap`: the little arrow that asks for a tap
        /// shows once it's typed. Null: the bubble goes.</summary>
        public void Say(string text, bool waitTap = true)
        {
            _waitTap = waitTap;
            if (text == null) { _bubbleOp.Go(0, Now, 180); return; }
            if (text == _say && _bubbleOp.To > 0) return;
            _say = text; _sayAt = Now;
            // (he's still coming in: the line starts once he's there)
            double gi = _guideIn.At(Now);
            if (_guideIn.To > 0 && gi < 0.6) _sayAt += 420 * (1 - gi);
            var runs = new List<Run>();
            var parts = text.Split('*');
            for (int i = 0; i < parts.Length; i++) if (parts[i].Length > 0) runs.Add(new Run(parts[i], i % 2 == 1 ? SayHi : SayT));
            _flow = new TextFlow(SayT, 0, runs.ToArray());
            float max = _flow.MaxContent();
            _lines = _flow.Lines(max <= BubbleMaxW ? float.NaN : BubbleMaxW);
            _lineChars = new int[_lines.Count];
            _chars = 0;
            float lw = 0;
            for (int i = 0; i < _lines.Count; i++)
            {
                int n = 0; foreach (var p in _lines[i].Pieces) n += p.Text.Length;
                _lineChars[i] = n; _chars += n; lw = Math.Max(lw, _lines[i].Width);
            }
            _bw = (float)Math.Ceiling(lw + 2 * BubblePadX);
            _bh = (float)Math.Ceiling(_lines.Count * _flow.LineHeight + 2 * BubblePadY);
            _bubbleOp.Jump(0); _bubbleOp.Go(1, Now, 200);
        }
        /// <summary>Whether the line has typed out.</summary>
        public bool Typed => _say == null || Now - _sayAt >= _chars * CharMs + 120;
        /// <summary>Whether he's talking now (his mouth moves).</summary>
        public bool Talking => _say != null && _bubbleOp.To > 0 && Now >= _sayAt && Now - _sayAt < _chars * CharMs;
        /// <summary>A tap while it types: the line shows whole at once.</summary>
        public void Hurry() { if (!Typed) _sayAt = Now - _chars * CharMs - 120; }

        // the bubble's box: by the guide's mouth, toward the middle of the screen
        TutBox BubbleBox(float gx)
        {
            float mouthY = GuideY + GuideS * 0.40f;
            float y = Math.Max(8, mouthY - _bh * 0.78f - 10);
            float x = _right ? gx + GuideS * 0.20f - _bw : gx + GuideS * 0.80f;
            x = Math.Max(8, Math.Min(W - 8 - _bw, x));
            return new TutBox(x, y, _bw, _bh);
        }

        // ---- the goal bar ------------------------------------------------------------------------------------------------
        readonly Ease _goalOp = new Ease(0);
        string _goalLabel;
        double _goalNow, _goalOf = 1, _goalShown, _goalBumpAt = -1e9;
        /// <summary>A goal at the top of the screen ("Earn 100 coins"): how far along of how many (null: it goes).</summary>
        public void Goal(string label, double now, double of)
        {
            if (label == null) { _goalOp.Go(0, Now, 200); return; }
            if (now > _goalNow) _goalBumpAt = Now;
            _goalLabel = label; _goalNow = Math.Min(now, of); _goalOf = of;
            _goalOp.Go(1, Now, 260);
        }
        public bool GoalDone => _goalNow >= _goalOf;
        const float GoalW = 270, GoalH = 50, BarX = 50, BarY = 31, BarW = 206, BarH = 11;

        // ---- the welcome gift -----------------------------------------------------------------------------------------------
        // ms from the drop: it lands (DROP), wiggles every WIGGLE ms till it's tapped; opened: the lid flies (OPEN), the rays
        // and the burst, the coins and the gems fly from it (PurseFly), then it fades
        double _giftAt = -1, _openAt = -1;
        double _coins0, _coinsAdd, _gems0, _gemsAdd;
        PurseFly _coinFly, _gemFly;
        bool _gemsStarted;
        const float GiftS = 120;
        float _cpx = float.NaN, _cpy, _gpx = float.NaN, _gpy;
        /// <summary>Where the counters the gift fills are on the screen (their top-left, dp: the menu's own coin and gem pills):
        /// they count up over them (NaN: at the top right, as the spin's).</summary>
        public void GiftCounters(float coinsX, float coinsY, float gemsX, float gemsY) { _cpx = coinsX; _cpy = coinsY; _gpx = gemsX; _gpy = gemsY; }
        /// <summary>The gift drops in: `coins` and `gems` will fly when it's opened (counting up from coins0 / gems0).</summary>
        public void Gift(double coins0, double coins, double gems0, double gems)
        {
            _giftAt = Now; _openAt = -1; _gemsStarted = false;
            _coins0 = coins0; _coinsAdd = coins; _gems0 = gems0; _gemsAdd = gems;
            // (made now: their counters' pictures are drawn ahead, hidden, while it drops: GiftPieces)
            _coinFly ??= new PurseFly(_t, W);
            _gemFly ??= new PurseFly(_t, W);
            _gemFly.Right = PurseFly.PURSE_RIGHT;
            _coinFly.Right = PurseFly.PURSE_RIGHT + PurseFly.CounterW(_gems0, _gems0 + _gemsAdd) + 24;
            _coinFly.Left = _cpx; _coinFly.Top = _cpy; _gemFly.Left = _gpx; _gemFly.Top = _gpy;
            Audio.Snd.Play("whoosh");
        }
        public bool GiftUp => _giftAt >= 0;
        public bool GiftOpened => _openAt >= 0;
        public TutBox GiftBox => new TutBox(W / 2 - GiftS / 2, H / 2 - GiftS / 2 + 18, GiftS, GiftS);
        /// <summary>Opens it: the lid, the burst, the coins and gems flying.</summary>
        public void OpenGift()
        {
            if (_giftAt < 0 || _openAt >= 0) return;
            _openAt = Now;
            Audio.Snd.Play("sd_confetti");
            Audio.Snd.Play("sd_perfect", 120);
            Audio.Snd.Haptic("success");
            var b = GiftBox;
            float fx = b.Cx, fy = b.Cy;
            _coinFly.Unstage(); _gemFly.Unstage();
            Audio.Snd.Play("coin");
            _t.SetTimeout(() => _coinFly.Start("coins", _coins0, _coinsAdd, fx, fy), 380);
            _t.SetTimeout(() => { _gemsStarted = true; _gemFly.Start("gems", _gems0, _gemsAdd, fx, fy); }, 640);
        }
        /// <summary>Whether the opened gift's coins and gems have landed and their counters gone.</summary>
        public bool GiftDone => _openAt >= 0 && _gemsStarted && !_gemFly.Up && !_coinFly.Up && Now - _openAt > 1500;
        public void EndGift() { _giftAt = -1; _openAt = -1; }

        // ---- a frame's pieces -------------------------------------------------------------------------------------------------
        public bool Showing => DimShown || !GuideOut || _bubbleOp.At(Now) > 0.01 || _handOp.At(Now) > 0.01 || _goalOp.At(Now) > 0.01 || _giftAt >= 0;

        public List<ScreenPiece> Pieces()
        {
            var list = _list;
            list.Clear();
            double now = Now;
            DimPieces(list, now);
            GiftPieces(list, now);
            GoalPieces(list, now);
            GuidePieces(list, now);
            HandPieces(list, now);
            return list;
        }

        void DimPieces(List<ScreenPiece> list, double now)
        {
            float a = (float)_dim.At(now);
            if (a <= 0.01f) return;
            if (!_hole.HasValue)
            {
                list.Add(Solid("tut-dim", 0, 0, W, H, a));
                return;
            }
            var b = _hole.Value.Grow(HolePad);
            float x0 = (float)Math.Floor(b.X), y0 = (float)Math.Floor(b.Y), x1 = (float)Math.Ceiling(b.X + b.W), y1 = (float)Math.Ceiling(b.Y + b.H);
            if (y0 > 0) list.Add(Solid("tut-dim", 0, 0, W, y0, a));
            if (y1 < H) list.Add(Solid("tut-dim-b", 0, y1, W, H - y1, a));
            if (x0 > 0) list.Add(Solid("tut-dim-l", 0, y0, x0, y1 - y0, a));
            if (x1 < W) list.Add(Solid("tut-dim-r", x1, y0, W - x1, y1 - y0, a));
            float hw = x1 - x0, hh = y1 - y0;
            string key = F(hw) + "x" + F(hh);
            list.Add(_kept.Piece("tut-corners", key, () => Corners(hw, hh), x0, y0, a, null, 0));
            // the ring: pops out as the place is lit, then breathes
            double s = now - _holeAt;
            double pop = s < 420 ? 1 + 0.18 * Math.Sin(s / 420 * Math.PI) * (1 - s / 420) : 1 + 0.025 * Math.Sin((s - 420) / 330);
            list.Add(_kept.Piece("tut-ring", key, () => Ring(hw, hh), x0, y0, a, About(hw, hh, Affine.ScaleBy(pop, pop)), 10));
        }

        static ScreenPiece Solid(string id, float x, float y, float w, float h, float a) =>
            new ScreenPiece { Id = id, Solid = DimColor, W = w, H = h, Transform = Affine.Translate(x, y), Opacity = a, Margin = 0 };

        // the dim's rounded corners inside the hole's box (the four solids are square)
        static UiSvg Corners(float w, float h)
        {
            var s = new UiSvg(w, h);
            float r = Math.Min(HoleR, Math.Min(w, h) / 2);
            s.Raw($"<path fill-rule=\"evenodd\" fill=\"{DimColor}\" d=\"M0 0H{F(w)}V{F(h)}H0Z {UiSvg.RRect(0, 0, w, h, new[] { r, r, r, r })}\"/>");
            return s;
        }

        // the glowing ring round the hole (strokes only: no layer)
        static UiSvg Ring(float w, float h)
        {
            var s = new UiSvg(w, h);
            float r = Math.Min(HoleR, Math.Min(w, h) / 2);
            s.Raw($"<path d=\"{UiSvg.RRect(-3, -3, w + 6, h + 6, new[] { r + 3, r + 3, r + 3, r + 3 })}\" fill=\"none\" stroke=\"#ffd23a\" stroke-opacity=\"0.35\" stroke-width=\"7\"/>");
            s.Raw($"<path d=\"{UiSvg.RRect(0, 0, w, h, new[] { r, r, r, r })}\" fill=\"none\" stroke=\"#fff3b0\" stroke-width=\"3\"/>");
            return s;
        }

        void HandPieces(List<ScreenPiece> list, double now)
        {
            float a = (float)_handOp.At(now);
            if (a <= 0.01f || _hx < 0) return;
            float x = HandX(now), y = HandY(now);
            // a tap every 1.1 s once it's there: down a little and back, the ripple at the fingertip
            double s = now - _handAt - 520;
            double press = 0, cyc = s >= 0 ? s % 1100 : -1;
            if (cyc >= 0 && cyc < 360) press = Math.Sin(cyc / 360 * Math.PI);
            if (cyc >= 120 && cyc < 720)
            {
                double u = (cyc - 120) / 600;
                float rr = (float)(10 + 26 * u);
                list.Add(_kept.Piece("tut-ripple", "1", Ripple, x - 40, y - 40, (float)(a * (1 - u) * 0.9), About(80, 80, Affine.ScaleBy(rr / 36, rr / 36)), 2));
            }
            float k = (float)(1 - 0.1 * press);
            var m = Affine.Translate(x - TipX, y - TipY + 6 * press) * Affine.Translate(TipX, TipY) * Affine.Rotate(-18) * Affine.ScaleBy(k, k) * Affine.Translate(-TipX, -TipY);
            list.Add(_kept.Piece("tut-hand", "1", HandArt, 0, 0, a, m, 6));
        }

        static UiSvg Ripple()
        {
            var s = new UiSvg(80, 80);
            s.Raw("<circle cx=\"40\" cy=\"40\" r=\"36\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"4\"/>");
            return s;
        }

        // the pointing hand: a white glove, its index finger up (tip at TipX, TipY), the ink outline drawn as the shapes'
        // thick strokes under their fills (one outline round the union: no layer)
        static UiSvg HandArt()
        {
            var s = new UiSvg(HandW, HandH);
            string shapes =
                "<rect x=\"9\" y=\"2\" width=\"12\" height=\"32\" rx=\"6\"/>" +
                "<rect x=\"7\" y=\"22\" width=\"36\" height=\"30\" rx=\"12\"/>" +
                "<circle cx=\"27\" cy=\"26\" r=\"6\"/><circle cx=\"36.5\" cy=\"29\" r=\"5.6\"/>" +
                "<ellipse cx=\"8\" cy=\"37\" rx=\"6\" ry=\"9.5\" transform=\"rotate(-28 8 37)\"/>";
            s.Raw($"<g fill=\"{INK}\" stroke=\"{INK}\" stroke-width=\"5\" stroke-linejoin=\"round\" transform=\"translate(0 2)\">{shapes}<rect x=\"11\" y=\"47\" width=\"28\" height=\"11\" rx=\"3\"/></g>");
            s.Raw($"<g fill=\"{INK}\" stroke=\"{INK}\" stroke-width=\"5\" stroke-linejoin=\"round\">{shapes}<rect x=\"11\" y=\"47\" width=\"28\" height=\"11\" rx=\"3\"/></g>");
            s.Raw($"<g fill=\"#ffffff\">{shapes}</g>");
            s.Raw("<rect x=\"11\" y=\"47\" width=\"28\" height=\"11\" rx=\"3\" fill=\"#59b8ff\"/>");
            s.Raw("<path d=\"M13 6 V24\" stroke=\"#e8dcf5\" stroke-width=\"2.4\" stroke-linecap=\"round\" fill=\"none\"/>");
            s.Raw("<path d=\"M12 49.5 H38\" stroke=\"#a8dcff\" stroke-width=\"2\" fill=\"none\"/>");
            return s;
        }

        // his mouth and paws (the rig's ext channels, as the mockup's): told ~12 times a second while he talks, ~5 while he
        // stands (each a trip to the rig's realm: OPTIMIZATION.md, few of them)
        double _extAt = -1e9;
        void TickGuide(double now)
        {
            bool talking = Talking;
            if (now - _extAt < (talking ? 80 : 200)) return;
            _extAt = now;
            double t = now / 1000, t0 = _sayAt / 1000, u = t - t0;
            double open = talking ? 0.25 + 0.75 * Math.Abs(Math.Sin(u * 15)) * (0.7 + 0.3 * Math.Sin(u * 4.3)) : 0;
            _guide.SetExt(new Dictionary<string, double>
            {
                ["open"] = open * 0.9,
                ["smile"] = talking ? 0.3 : 0.6,
                ["armL"] = talking ? 22 + 26 * Math.Abs(Math.Sin(u * 3.1)) : 8 + 7 * Math.Sin(t * 2.2),
                ["armR"] = talking ? 10 + 12 * Math.Sin(u * 2.3 + 1) : 8 + 7 * Math.Sin(t * 2.2 + 1.3),
                ["htilt"] = talking ? 4 * Math.Sin(u * 2.1) : 2 * Math.Sin(t * 1.3),
            });
        }

        void GuidePieces(List<ScreenPiece> list, double now)
        {
            if (!GuideOut)
            {
                float gx = GuideX(now);
                TickGuide(now);
                list.Add(new ScreenPiece { Id = "tut-guide", Slot = true, Rig = _guide, W = GuideS, H = GuideS, Transform = Affine.Translate(gx, GuideY) * Affine.ScaleBy(GuideS / 100.0, GuideS / 100.0), Opacity = 1 });
                BubblePieces(list, now, gx);
            }
        }

        void BubblePieces(List<ScreenPiece> list, double now, float gx)
        {
            float a = (float)_bubbleOp.At(now);
            if (a <= 0.01f || _say == null || _guideIn.At(now) < 0.6) return;
            var b = BubbleBox(gx);
            // it pops from its tail's end
            double s = now - _sayAt;
            if (s < 0) return;
            double k = s < 240 ? 0.6 + 0.4 * BackOut(s / 240) : 1;
            float tx = _right ? b.X + b.W - 6 : b.X + 6, ty = b.Y + b.H + 12;
            var pop = Affine.Translate(tx, ty) * Affine.ScaleBy(k, k) * Affine.Translate(-tx, -ty);
            string key = _say + "|" + _right;
            list.Add(_kept.Piece("tut-bubble", key, () => Bubble(b.W, b.H, _right), 0, 0, a, pop * Affine.Translate(b.X, b.Y), 14));
            // the lines, typed out (each drawn whole, cut to what's typed)
            int typed = (int)Math.Max(0, (s - 60) / CharMs);
            float lh = _flow.LineHeight;
            for (int i = 0; i < _lines.Count; i++)
            {
                int shown = Math.Min(_lineChars[i], typed);
                typed -= _lineChars[i];
                if (shown <= 0) break;
                var line = _lines[i];
                float lx = b.X + BubblePadX, ly = b.Y + BubblePadY + i * lh;
                float lw = (float)Math.Ceiling(line.Width + 2);
                float cut = shown >= _lineChars[i] ? lw + 4 : CutAt(line, shown);
                var lp = _kept.Piece("tut-line" + i, key, () => LineArt(line, lw, lh), 0, 0, a, pop * Affine.Translate(lx, ly), 2);
                if (k >= 0.999) lp.Clip = new[] { lx - 2, ly - 4, cut + 2, lh + 8, 0 };
                else if (shown < _lineChars[i]) continue;   // (while it pops: only whole lines)
                list.Add(lp);
            }
            // the tap arrow once typed
            if (_waitTap && Typed)
            {
                float bob = (float)(2.5 * Math.Sin((now - _sayAt) / 160));
                float ax = _right ? b.X + 10 : b.X + b.W - 24, ay = b.Y + b.H - 15 + bob;
                list.Add(_kept.Piece("tut-more", "1", More, ax, ay, a, null, 2));
            }
        }

        // where to cut a line `chars` characters in (its pieces' widths shared out by their characters)
        static float CutAt(TextFlow.Line line, int chars)
        {
            foreach (var p in line.Pieces)
            {
                if (chars <= p.Text.Length) return p.X + p.W * chars / Math.Max(1, p.Text.Length);
                chars -= p.Text.Length;
            }
            return line.Width;
        }

        UiSvg LineArt(TextFlow.Line line, float w, float lh)
        {
            var s = new UiSvg(w, lh);
            foreach (var p in line.Pieces)
            {
                var st = _flow.Runs[p.Run].Style;
                s.Text(p.Text, p.X, (lh - LH(st)) / 2, st);
            }
            return s;
        }

        // the bubble: white, the ink outline and lip, a tail toward his mouth
        static UiSvg Bubble(float w, float h, bool right)
        {
            var s = new UiSvg(w, h);
            float tx0 = right ? w - 40 : 22, tx1 = right ? w - 18 : 44, tipX = right ? w + 12 : -12, tipY = h + 16;
            string tail = $"M{F(tx0)} {F(h - 6)} L{F(tipX)} {F(tipY)} L{F(tx1)} {F(h - 6)} Z";
            s.Raw($"<path d=\"{tail}\" fill=\"{INK}\" stroke=\"{INK}\" stroke-width=\"5\" stroke-linejoin=\"round\"/>");
            s.Box(-2.5f, 0.5f, w + 5, h + 4, new BoxStyle { Radius = 19, Background = INK });
            s.Box(-2.5f, -2.5f, w + 5, h + 5, new BoxStyle { Radius = 19, Background = INK });
            s.Raw($"<path d=\"{tail}\" fill=\"#ffffff\"/>");
            s.Box(0, 0, w, h, new BoxStyle { Radius = 16.5f, Gradient = new[] { "#ffffff", "#fff6e6" } });
            s.Box(14, 4, w - 28, 3.5f, new BoxStyle { Radius = 2, Background = "rgba(255,255,255,0.95)" });
            return s;
        }

        static UiSvg More()
        {
            var s = new UiSvg(14, 12);
            s.Raw($"<path d=\"M2 2 L12 2 L7 10 Z\" fill=\"#ff8a1e\" stroke=\"{INK}\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/>");
            return s;
        }

        void GoalPieces(List<ScreenPiece> list, double now)
        {
            float a = (float)_goalOp.At(now);
            if (a <= 0.01f || _goalLabel == null) return;
            float x = (W - GoalW) / 2, y = 8 + (float)((1 - a) * -20);
            double bump = now - _goalBumpAt;
            double k = bump < 260 ? 1 + 0.06 * Math.Sin(bump / 260 * Math.PI) : 1;
            var m = Affine.Translate(x, y) * About(GoalW, GoalH, Affine.ScaleBy(k, k));
            list.Add(_kept.Piece("tut-goal", _goalLabel, () => GoalBody(_goalLabel), 0, 0, a, m, 6));
            // the fill: drawn once full, cut to its share (eased)
            _goalShown += (_goalNow - _goalShown) * 0.18;
            if (Math.Abs(_goalNow - _goalShown) < 0.01) _goalShown = _goalNow;
            float share = (float)Math.Max(0, Math.Min(1, _goalShown / _goalOf));
            if (share > 0.004f)
            {
                var fp = _kept.Piece("tut-goal-fill", "1", GoalFill, 0, 0, a, m * Affine.Translate(BarX, BarY), 1);
                if (k == 1) fp.Clip = new[] { x + BarX - 1, y + BarY - 1, BarW * share + 1, BarH + 2, BarH / 2 };
                list.Add(fp);
            }
            string n = Prof.JsStr(Math.Floor(_goalNow)) + "/" + Prof.JsStr(_goalOf);
            list.Add(_kept.Piece("tut-goal-n", n, () => GoalCount(n), 0, 0, a, m * Affine.Translate(GoalW - 84, 6), 2));
        }

        static readonly TextStyle GoalT = T(Black, 14, INK);
        static readonly TextStyle GoalN = T(Black, 12, "#a0703e");

        static UiSvg GoalBody(string label)
        {
            var s = new UiSvg(GoalW, GoalH);
            s.Box(0, 3, GoalW, GoalH - 3, new BoxStyle { Radius = 16, Background = INK });
            s.Box(0, 0, GoalW, GoalH - 3, new BoxStyle { Radius = 16, Background = INK });
            s.Box(2.2f, 2.2f, GoalW - 4.4f, GoalH - 7.4f, new BoxStyle { Radius = 14, Gradient = new[] { "#fffdf6", "#ffeec8" } });
            s.Image(DailySheetView.CoinPic, 9, 8, 33, 33);
            s.Text(label, BarX, 8, GoalT);
            s.Box(BarX - 1.5f, BarY - 1.5f, BarW + 3, BarH + 3, new BoxStyle { Radius = 8, Background = "#c9a477" });
            s.Box(BarX, BarY, BarW, BarH, new BoxStyle { Radius = BarH / 2, Background = "#f1dfc0" });
            return s;
        }

        static UiSvg GoalFill()
        {
            var s = new UiSvg(BarW, BarH);
            s.Box(0, 0, BarW, BarH, new BoxStyle { Radius = BarH / 2, Gradient = new[] { "#fff3a0", "#ffc928", "#f59a10" }, GradientStops = new[] { 0f, 0.5f, 1 } });
            s.Box(5, 2, BarW - 10, 2.6f, new BoxStyle { Radius = 1.3f, Background = "rgba(255,255,255,0.75)" });
            return s;
        }

        static UiSvg GoalCount(string n)
        {
            var s = new UiSvg(76, 18);
            s.Text(n, 0, 0, GoalN, 76, 1);
            return s;
        }

        // ---- the gift's pieces ----------------------------------------------------------------------------------------------
        void GiftPieces(List<ScreenPiece> list, double now)
        {
            if (_coinFly != null && _openAt < 0 && _giftAt >= 0)
            {
                // (while it drops: the counters' pictures drawn ahead, hidden, a few a frame)
                _coinFly.Stage(list, "coins", _coins0, _coinsAdd);
                _gemFly.Stage(list, "gems", _gems0, _gemsAdd);
            }
            if (_giftAt < 0) { _coinFly?.Pieces(list); _gemFly?.Pieces(list); return; }
            var b = GiftBox;
            double s = now - _giftAt;
            // the title over it
            float ta = (float)Math.Min(1, Math.Max(0, (s - 250) / 300));
            double fade = _openAt >= 0 ? Math.Max(0, 1 - (now - _openAt - 900) / 400) : 1;
            if (ta > 0 && fade > 0)
            {
                var (tw, th) = LetteringSize("WELCOME GIFT!", 34);
                double tk = s < 550 ? 0.7 + 0.3 * BackOut((s - 250) / 300) : 1;
                list.Add(_kept.Piece("tut-gift-title", "1", () => { var u = new UiSvg(tw, th); Lettering(u, "WELCOME GIFT!", "gold", 34, 0, 0); return u; },
                    (W - tw) / 2, b.Y - th - 26, (float)(ta * fade), About(tw, th, Affine.ScaleBy(tk, tk)), 10));
            }
            // the rays turning behind it once opened
            if (_openAt >= 0)
            {
                double o = now - _openAt;
                float ra = (float)(Math.Min(1, o / 200) * fade);
                double rk = 0.5 + 0.7 * Math.Min(1, o / 380);
                if (ra > 0) list.Add(_kept.Piece("tut-gift-rays", "1", GiftRays, b.Cx - 110, b.Cy - 110, ra, About(220, 220, Affine.Rotate(o * 0.04) * Affine.ScaleBy(rk, rk)), 0));
            }
            // the box: drops in with a bounce, wiggles while it waits, squashes as it opens
            double drop = Math.Min(1, s / 520);
            float dy = (float)(-(H / 2 + GiftS) * (1 - BounceOut(drop)));
            double rot = 0, sq = 0;
            if (_openAt < 0 && s > 900) { double w = (s - 900) % 1700; if (w < 520) rot = 9 * Math.Sin(w / 520 * Math.PI * 4) * (1 - w / 520); }
            if (_openAt >= 0) { double o = now - _openAt; if (o < 260) sq = Math.Sin(o / 260 * Math.PI) * 0.12; }
            float ga = (float)fade;
            if (ga <= 0) { _coinFly?.Pieces(list); _gemFly?.Pieces(list); return; }
            var body = Affine.Translate(b.X, b.Y + dy) * Affine.Translate(GiftS / 2, GiftS) * Affine.Rotate(rot) * Affine.ScaleBy(1 + sq, 1 - sq) * Affine.Translate(-GiftS / 2, -GiftS);
            list.Add(_kept.Piece("tut-gift-box", "1", GiftBoxArt, 0, 0, ga, body, 8));
            // the lid: on the box, then off up and away, spinning
            Affine lid = body;
            if (_openAt >= 0)
            {
                double o = (now - _openAt) / 700;
                lid = Affine.Translate(-60 * o, -230 * o + 260 * o * o) * body * Affine.Translate(GiftS / 2, 30) * Affine.Rotate(-70 * o) * Affine.Translate(-GiftS / 2, -30);
            }
            list.Add(_kept.Piece("tut-gift-lid", "1", GiftLidArt, 0, 0, ga, lid, 8));
            _coinFly?.Pieces(list); _gemFly?.Pieces(list);
        }

        static double BackOut(double t, double s = 1.70158) { t = Math.Min(1, Math.Max(0, t)) - 1; return t * t * ((s + 1) * t + s) + 1; }
        static double BounceOut(double t)
        {
            const double n = 7.5625, d = 2.75;
            if (t < 1 / d) return n * t * t;
            if (t < 2 / d) { t -= 1.5 / d; return n * t * t + 0.75; }
            if (t < 2.5 / d) { t -= 2.25 / d; return n * t * t + 0.9375; }
            t -= 2.625 / d; return n * t * t + 0.984375;
        }

        // the box (GiftS square): a pink box with a gold ribbon down its front, the ink outline and lip
        static UiSvg GiftBoxArt()
        {
            float S = GiftS;
            var s = new UiSvg(S, S);
            float x = 12, y = 40, w = S - 24, h = S - 44;
            s.Box(x - 2.5f, y + 1, w + 5, h + 4, new BoxStyle { Radius = 12, Background = INK });
            s.Box(x - 2.5f, y - 2.5f, w + 5, h + 5, new BoxStyle { Radius = 12, Background = INK });
            s.Box(x, y, w, h, new BoxStyle { Radius = 10, Gradient = new[] { "#ff9ccc", "#ff5fa6", "#e0337f" }, GradientStops = new[] { 0f, 0.55f, 1 } });
            s.Box(x + 6, y + 6, w - 12, 5, new BoxStyle { Radius = 2.5f, Background = "rgba(255,255,255,0.5)" });
            s.Box(S / 2 - 10, y, 20, h, new BoxStyle { Gradient = new[] { "#fff3a0", "#ffc928", "#f0960f" }, GradientAngle = 90 });
            s.Raw($"<path d=\"M{F(S / 2 - 10)} {F(y)}V{F(y + h)} M{F(S / 2 + 10)} {F(y)}V{F(y + h)}\" stroke=\"#c46a06\" stroke-width=\"1.6\"/>");
            // dots on the paper
            var d = new StringBuilder();
            foreach (var (px, py) in new[] { (26f, 62f), (36f, 88f), (28f, 108f), (84f, 60f), (94f, 84f), (86f, 106f) }) d.Append($"<circle cx=\"{F(px)}\" cy=\"{F(py)}\" r=\"3.2\" fill=\"#ffffff\" fill-opacity=\"0.55\"/>");
            s.Raw(d.ToString());
            return s;
        }

        // the lid with its bow (drawn over the box; it flies off when opened)
        static UiSvg GiftLidArt()
        {
            float S = GiftS;
            var s = new UiSvg(S, S);
            // the bow's two loops and tails
            s.Raw($"<path d=\"M{F(S / 2)} 26 C {F(S / 2 - 34)} 2, {F(S / 2 - 40)} 30, {F(S / 2)} 26 Z M{F(S / 2)} 26 C {F(S / 2 + 34)} 2, {F(S / 2 + 40)} 30, {F(S / 2)} 26 Z\" fill=\"#ffc928\" stroke=\"{INK}\" stroke-width=\"3\" stroke-linejoin=\"round\"/>");
            s.Raw($"<circle cx=\"{F(S / 2)}\" cy=\"25\" r=\"6.5\" fill=\"#ffe066\" stroke=\"{INK}\" stroke-width=\"3\"/>");
            float x = 4, y = 26, w = S - 8, h = 20;
            s.Box(x - 2.5f, y + 1, w + 5, h + 4, new BoxStyle { Radius = 8, Background = INK });
            s.Box(x - 2.5f, y - 2.5f, w + 5, h + 5, new BoxStyle { Radius = 8, Background = INK });
            s.Box(x, y, w, h, new BoxStyle { Radius = 6.5f, Gradient = new[] { "#ffb3d8", "#ff6fb0" } });
            s.Box(S / 2 - 11, y, 22, h, new BoxStyle { Gradient = new[] { "#fff3a0", "#ffc928", "#f0960f" }, GradientAngle = 90 });
            s.Box(x + 6, y + 4, w - 12, 4, new BoxStyle { Radius = 2, Background = "rgba(255,255,255,0.6)" });
            return s;
        }

        static UiSvg GiftRays()
        {
            var s = new UiSvg(220, 220);
            var g = s.NewId("gr");
            s.Def($"<radialGradient id=\"{g}\" cx=\"110\" cy=\"110\" r=\"110\" gradientUnits=\"userSpaceOnUse\"><stop offset=\"0.2\" stop-color=\"#fff6c0\" stop-opacity=\"0.95\"/><stop offset=\"1\" stop-color=\"#ffd23a\" stop-opacity=\"0\"/></radialGradient>");
            var d = new StringBuilder();
            for (int i = 0; i < 12; i++)
            {
                double a0 = i * Math.PI / 6 - 0.14, a1 = i * Math.PI / 6 + 0.14;
                d.Append($"M110 110 L{F(110 + Math.Cos(a0) * 110)} {F(110 + Math.Sin(a0) * 110)} L{F(110 + Math.Cos(a1) * 110)} {F(110 + Math.Sin(a1) * 110)} Z ");
            }
            s.Raw($"<path d=\"{d}\" fill=\"url(#{g})\"/>");
            return s;
        }
    }
}
