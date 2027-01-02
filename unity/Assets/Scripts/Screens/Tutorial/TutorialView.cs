// The first-run tutorial's look (TUTORIAL_PLAN.md, the user's spec of 2026-12-15): the screen dimmed with the target lit
// (a hole in the dim with a glowing ring round it), a hand tapping the target, the guide (the player's own squishy's live rig, idle,
// his paws moving and his mouth talking while his line types out) at a side of the screen with a speech bubble by his
// mouth, a goal bar (Squish Time's "earn 100 coins") and the welcome gift (a treasure chest that drops in, shakes
// and bursts open in a white flash, heaped with coins and gems). App/Tutorial drives it step by step over every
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
using SquishSquad.Ui.Cards;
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

        public TutorialView(float w, float h, Ticker ticker, string guide = "mittens") { W = w; H = h; _t = ticker; _guide = new RigSlot { Key = guide, Move = "idle" }; }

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
        readonly RigSlot _guide;   // (2027-01-01: the player's own squishy, the first friend they chose)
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
        const float BubbleMaxW = 300, BubbleHighW = 250, BubblePadX = 16, BubblePadY = 11;
        bool _high;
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
        /// shows once it's typed. `high`: the bubble over his head at the screen's edge (narrower), clear of what's in the
        /// middle (the chest's card). Null: the bubble goes.</summary>
        public void Say(string text, bool waitTap = true, bool high = false)
        {
            _waitTap = waitTap;
            if (text == null) { _bubbleOp.Go(0, Now, 180); return; }
            if (text == _say && high == _high && _bubbleOp.To > 0) return;
            _say = text; _sayAt = Now; _high = high;
            // (he's still coming in: the line starts once he's there)
            double gi = _guideIn.At(Now);
            if (_guideIn.To > 0 && gi < 0.6) _sayAt += 420 * (1 - gi);
            var runs = new List<Run>();
            var parts = text.Split('*');
            for (int i = 0; i < parts.Length; i++) if (parts[i].Length > 0) runs.Add(new Run(parts[i], i % 2 == 1 ? SayHi : SayT));
            _flow = new TextFlow(SayT, 0, runs.ToArray());
            float max = _flow.MaxContent();
            float maxW = high ? BubbleHighW : BubbleMaxW;
            _lines = _flow.Lines(max <= maxW ? float.NaN : maxW);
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
            if (_high) return new TutBox(_right ? W - 8 - _bw : 8, GuideY + 30 - _bh, _bw, _bh);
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
        bool _goalStar;
        float _goalY = 8;
        /// <summary>A goal at the top of the screen ("Earn 100 coins"): how far along of how many (null: it goes).
        /// `star`: a star on it (a level, a task), not a coin; `y`: its top (8; lower on the menu, under the buttons).</summary>
        public void Goal(string label, double now, double of, bool star = false, float y = 8)
        {
            if (label == null) { _goalOp.Go(0, Now, 200); return; }
            if (label != _goalLabel) { _goalShown = now; _goalNow = now; }   // (another goal: from where it is)
            if (now > _goalNow) _goalBumpAt = Now;
            _goalStar = star; _goalY = y;
            _goalLabel = label; _goalNow = Math.Min(now, of); _goalOf = of;
            _goalOp.Go(1, Now, 260);
        }
        public bool GoalDone => _goalNow >= _goalOf;
        const float GoalW = 270, GoalH = 50, BarX = 50, BarY = 31, BarW = 206, BarH = 11;

        // ---- the welcome gift -----------------------------------------------------------------------------------------------
        // A treasure chest of coins and gems (the user, 2026-12-15: not a present box, no coins flying): it drops in and
        // waits, wobbling, twinkling; tapped, it shakes harder and harder with light leaking from under its lid, then bursts
        // open in a white flash. Under the flash the menu's wallet goes from 0 to what the gift gives (App/Tutorial,
        // TutorialSteps.GiftWaiting); as it clears the chest stands open, heaped with coins and gems, its rays turning, the
        // two amounts under it and "+N" by each counter.
        double _giftAt = -1, _openAt = -1, _endAt = -1;
        double _giftCoins, _giftGems;
        string _coinsPlus = "", _gemsPlus = "";
        const float ChestW = 160, ChestH = 150;
        /// <summary>ms from the tap: the shake, the flash at its brightest (the chest opens and the wallet is filled under
        /// it), the flash gone, the gift done.</summary>
        public const double ShakeMs = 680, RevealMs = 820, ClearMs = 1600, GiftMs = 3400;
        float _cpx = float.NaN, _cpy, _gpx = float.NaN, _gpy;
        /// <summary>Where the menu's coin and gem counters are (their top-left, dp): the "+N" come up by them.</summary>
        public void GiftCounters(float coinsX, float coinsY, float gemsX, float gemsY) { _cpx = coinsX; _cpy = coinsY; _gpx = gemsX; _gpy = gemsY; }
        /// <summary>The chest drops in; opened, it gives `coins` and `gems` (what the counters go up by).</summary>
        public void Gift(double coins, double gems)
        {
            _giftAt = Now; _openAt = -1; _endAt = -1;
            _giftCoins = coins; _giftGems = gems;
            _coinsPlus = "+" + SquishSquad.Menu.HudValues.Fmt(coins); _gemsPlus = "+" + SquishSquad.Menu.HudValues.Fmt(gems);
            Audio.Snd.Play("whoosh");
        }
        public bool GiftUp => _giftAt >= 0;
        public bool GiftOpened => _openAt >= 0;
        /// <summary>The chest on the screen (dp), where it's tapped.</summary>
        public TutBox GiftBox => new TutBox(W / 2 - ChestW / 2, H / 2 - ChestH / 2 + 22, ChestW, ChestH);
        /// <summary>Opens it: the shake, the flash, open.</summary>
        public void OpenGift()
        {
            if (_giftAt < 0 || _openAt >= 0) return;
            _openAt = Now;
            Audio.Snd.Haptic("light");
            _t.SetTimeout(() => { Audio.Snd.Play("sd_confetti"); Audio.Snd.Play("coin"); Audio.Snd.Play("sd_perfect", 140); Audio.Snd.Haptic("success"); }, (int)RevealMs);
        }
        /// <summary>The flash is at its brightest: the chest is open and the counters show what it gave.</summary>
        public bool GiftRevealed => _openAt >= 0 && Now - _openAt >= RevealMs;
        /// <summary>The gift has been seen (the amounts shown a while).</summary>
        public bool GiftDone => _openAt >= 0 && Now - _openAt > GiftMs;
        /// <summary>The chest goes (fades and shrinks away).</summary>
        public void EndGift() { if (_giftAt >= 0 && _endAt < 0) _endAt = Now; }

        // ---- a choice: two buttons side by side under the middle of the screen (step 5: finish the tutorial, or skip it) ----
        readonly Ease _choiceOp = new Ease(0);
        string _choiceA, _choiceB;
        double _choiceAt, _pickAt = -1e9; int _picked = -1;
        // (2026-12-16, the user: "the buttons of show more and skip tutorials design isnt good": the game's own buttons now,
        // as NEW GAME UNLOCKED!'s PLAY NOW and LATER: CardArt.ButtonLook, gold and white, the same width, the lip under)
        const float ChoiceGap = 26;
        float ChoiceW = 230, ChoiceH = 54;
        CardArt.ButtonLook _lookA, _lookB;
        /// <summary>Two buttons: `a` (the main one, gold) and `b` (white); null: they go.</summary>
        public void Choice(string a, string b)
        {
            if (a == null) { _choiceOp.Go(0, Now, 180); return; }
            _choiceA = a; _choiceB = b; _choiceAt = Now; _picked = -1;
            _lookA = new CardArt.ButtonLook("gold", a.ToUpperInvariant(), 20, 26, 10);
            _lookB = new CardArt.ButtonLook("white", b.ToUpperInvariant(), 20, 26, 10);
            // (a narrow window, 16:9 and tablets: as wide as fits left of the guide)
            float w = Math.Max(Math.Max(_lookA.W, _lookB.W), Math.Min(220, (W * 0.66f - ChoiceGap - 12) / 2));
            _lookA.Width = _lookB.Width = w;
            ChoiceW = w; ChoiceH = _lookA.H;
            _choiceOp.Go(1, Now, 260);
        }
        public bool ChoiceUp => _choiceOp.To > 0;
        /// <summary>Where button `i` (0: a, 1: b) is (dp).</summary>
        // (left of the middle: the guide and his bubble stand at the right, ~0.69 W on; the pair ends ~0.65 W on the A15)
        float ChoiceCx => Math.Max(ChoiceGap / 2 + ChoiceW + 12, Math.Min(W * 0.36f, W * 0.66f - ChoiceGap / 2 - ChoiceW));
        public TutBox ChoiceBox(int i) => new TutBox(i == 0 ? ChoiceCx - ChoiceGap / 2 - ChoiceW : ChoiceCx + ChoiceGap / 2, W < 800 ? H * 0.7f : H * 0.5f, ChoiceW, ChoiceH);   // (narrow: under his bubble)
        /// <summary>The button pressed (it squeezes once).</summary>
        public void Pick(int i) { _picked = i; _pickAt = Now; Audio.Snd.Play("tap"); }

        // a button: its lip (Lip dp down) and its ring and face over it, one drawing
        static UiSvg ChoiceBody(CardArt.ButtonLook look)
        {
            static string Inner(string svg) { int a = svg.IndexOf('>') + 1, b = svg.LastIndexOf("</svg>", StringComparison.Ordinal); return svg.Substring(a, b - a); }
            var s = new UiSvg(look.W, look.H);
            s.Raw("<g transform=\"translate(0 " + UiSvg.F(CardArt.ButtonLook.Lip) + ")\">" + Inner(look.LipMarkup()) + "</g>" + Inner(look.FaceMarkup()));
            return s;
        }
        void ChoicePieces(List<ScreenPiece> list, double now)
        {
            float a = (float)_choiceOp.At(now);
            if (a <= 0.01f || _choiceA == null) return;
            for (int i = 0; i < 2; i++)
            {
                var b = ChoiceBox(i);
                // (each pops in, the second a beat after; pressed: a squeeze)
                double s = now - _choiceAt - i * 90;
                double pop = s <= 0 ? 0.6 : s < 300 ? 0.6 + 0.4 * (1 + 2.2 * Math.Pow(s / 300 - 1, 3) + 1.2 * Math.Pow(s / 300 - 1, 2)) : 1;
                double ps = now - _pickAt;
                if (_picked == i && ps < 220) pop *= 1 - 0.08 * Math.Sin(ps / 220 * Math.PI);
                string text = i == 0 ? _choiceA : _choiceB;
                var m = Affine.Translate(b.X, b.Y) * About(ChoiceW, ChoiceH, Affine.ScaleBy(pop, pop));
                var look = i == 0 ? _lookA : _lookB;
                list.Add(_kept.Piece("tut-choice" + i, text, () => ChoiceBody(look), 0, 0, a * (float)Math.Min(1, Math.Max(0, s / 120)), m, 8));
            }
        }

        // ---- a frame's pieces -------------------------------------------------------------------------------------------------
        public bool Showing => DimShown || !GuideOut || _bubbleOp.At(Now) > 0.01 || _handOp.At(Now) > 0.01 || _goalOp.At(Now) > 0.01 || _giftAt >= 0 || PicUp || _choiceOp.At(Now) > 0.01;

        public List<ScreenPiece> Pieces()
        {
            var list = _list;
            list.Clear();
            double now = Now;
            DimPieces(list, now);
            PicturePieces(list, now);
            GiftPieces(list, now);
            GoalPieces(list, now);
            ChoicePieces(list, now);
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
            // (high: its tail down to his head)
            float? tailAt = _high ? Math.Max(30, Math.Min(b.W - 30, gx + GuideS * 0.5f - b.X)) : (float?)null;
            if (tailAt.HasValue) { tx = b.X + tailAt.Value; }
            pop = Affine.Translate(tx, ty) * Affine.ScaleBy(k, k) * Affine.Translate(-tx, -ty);
            string key = _say + "|" + _right + "|" + _high;
            list.Add(_kept.Piece("tut-bubble", key, () => Bubble(b.W, b.H, _right, tailAt), 0, 0, a, pop * Affine.Translate(b.X, b.Y), 14));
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
        static UiSvg Bubble(float w, float h, bool right, float? tailAt = null)
        {
            var s = new UiSvg(w, h);
            float tx0 = right ? w - 40 : 22, tx1 = right ? w - 18 : 44, tipX = right ? w + 12 : -12, tipY = h + 16;
            if (tailAt.HasValue) { tx0 = tailAt.Value - 11; tx1 = tailAt.Value + 11; tipX = tailAt.Value + (right ? 4 : -4); tipY = h + 14; }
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

        Func<UiSvg> _goalBody, _goalCount, _goalFill;
        string _goalN; double _goalNAt, _goalNOf;
        float[] _goalClip;
        void GoalPieces(List<ScreenPiece> list, double now)
        {
            float a = (float)_goalOp.At(now);
            if (a <= 0.01f || _goalLabel == null) return;
            float x = (W - GoalW) / 2, y = _goalY + (float)((1 - a) * -20);
            double bump = now - _goalBumpAt;
            double k = bump < 260 ? 1 + 0.06 * Math.Sin(bump / 260 * Math.PI) : 1;
            var m = Affine.Translate(x, y) * About(GoalW, GoalH, Affine.ScaleBy(k, k));
            // (up all through level 1 in Squish Time: nothing made a frame, the count written again only as it changes)
            _goalBody ??= () => GoalBody(_goalLabel, _goalStar); _goalCount ??= () => GoalCount(_goalN); _goalFill ??= GoalFill;
            list.Add(_kept.Piece("tut-goal", _goalLabel, _goalBody, 0, 0, a, m, 6));
            // the fill: drawn once full, cut to its share (eased)
            _goalShown += (_goalNow - _goalShown) * 0.18;
            if (Math.Abs(_goalNow - _goalShown) < 0.01) _goalShown = _goalNow;
            float share = (float)Math.Max(0, Math.Min(1, _goalShown / _goalOf));
            if (share > 0.004f)
            {
                var fp = _kept.Piece("tut-goal-fill", "1", _goalFill, 0, 0, a, m * Affine.Translate(BarX, BarY), 1);
                if (k == 1)
                {
                    // (still: the same clip)
                    float cy = y + BarY - 1, cw = BarW * share + 1;
                    if (_goalClip == null || _goalClip[1] != cy || _goalClip[2] != cw) _goalClip = new[] { x + BarX - 1, cy, cw, BarH + 2, BarH / 2 };
                    fp.Clip = _goalClip;
                }
                list.Add(fp);
            }
            double whole = Math.Floor(_goalNow);
            if (_goalN == null || whole != _goalNAt || _goalOf != _goalNOf) { _goalNAt = whole; _goalNOf = _goalOf; _goalN = Prof.JsStr(whole) + "/" + Prof.JsStr(_goalOf); }
            list.Add(_kept.Piece("tut-goal-n", _goalN, _goalCount, 0, 0, a, m * Affine.Translate(GoalW - 84, 6), 2));
        }

        static readonly TextStyle GoalT = T(Black, 14, INK);
        static readonly TextStyle GoalN = T(Black, 12, "#a0703e");

        static UiSvg GoalBody(string label, bool star)
        {
            var s = new UiSvg(GoalW, GoalH);
            s.Box(0, 3, GoalW, GoalH - 3, new BoxStyle { Radius = 16, Background = INK });
            s.Box(0, 0, GoalW, GoalH - 3, new BoxStyle { Radius = 16, Background = INK });
            s.Box(2.2f, 2.2f, GoalW - 4.4f, GoalH - 7.4f, new BoxStyle { Radius = 14, Gradient = new[] { "#fffdf6", "#ffeec8" } });
            if (star) s.Raw("<g transform=\"translate(25.5 24)\"><path d=\"" + StarPath + "\" fill=\"#6b3410\" stroke=\"#6b3410\" stroke-width=\"5\" stroke-linejoin=\"round\"/><path d=\"" + StarPath + "\" fill=\"#ffc928\" stroke=\"#ffc928\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/><ellipse cx=\"-3.6\" cy=\"-4\" rx=\"2.6\" ry=\"1.7\" fill=\"#fff8d8\" transform=\"rotate(-32 -3.6 -4)\"/></g>");
            else s.Image(DailySheetView.CoinPic, 9, 8, 33, 33);
            s.Text(label, BarX, 8, GoalT);
            s.Box(BarX - 1.5f, BarY - 1.5f, BarW + 3, BarH + 3, new BoxStyle { Radius = 8, Background = "#c9a477" });
            s.Box(BarX, BarY, BarW, BarH, new BoxStyle { Radius = BarH / 2, Background = "#f1dfc0" });
            return s;
        }

        const string StarPath = "M0 -12.5L3.7 -4.6L12 -3.7L5.9 2.1L7.6 10.6L0 6.4L-7.6 10.6L-5.9 2.1L-12 -3.7L-3.7 -4.6Z";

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
        static readonly (float x, float y, float s, bool gem)[] Heap =
        {
            (52, 50, 34, false), (78, 44, 38, false), (104, 52, 32, false), (66, 40, 30, true), (96, 40, 28, true),
            (64, 62, 30, false), (94, 64, 30, false), (40, 66, 26, false), (120, 66, 26, false), (82, 58, 28, true), (110, 58, 24, true), (50, 58, 24, true),
        };
        static readonly (float x, float y, double phase, float s)[] Twinkles = { (-6, 40, 0, 1), (166, 30, 0.35, 0.8f), (150, 120, 0.6, 0.9f), (2, 118, 0.8, 0.7f), (128, -4, 0.2, 0.75f) };
        // ---- a picture on the dim (the Characters page, the house's drawer, the food's tab) ------------------------------------------
        /// <summary>The Characters page in a frame (tools/unity/tutorial/screens.py, as the two after it), 1160 x 560 px.</summary>
        public const string CharactersPic = "Tutorial/characters.png";
        /// <summary>The living room, the drawer's arrow ringed; and the drawer up, RENOVATE and CATALOG.</summary>
        public const string ArrowPic = "Tutorial/house-arrow.png", ToolsPic = "Tutorial/house-tools.png";
        /// <summary>The Kitchen's Catalog on its Food tab, the tab ringed (tools/unity/tutorial/food-catalog.py), 1160 x 560 px.</summary>
        public const string FoodCatPic = "Tutorial/food-catalog.png";
        // (each decoded ahead by the host, DecodeAhead, and let go as it goes: OPTIMIZATION.md)
        string _pic;
        float _picW, _picH;
        double _picAt = -1, _picEnd = -1;
        /// <summary>Lets a picture go (the host's ScreenHost.ForgetPictures): each of these, once it's gone.</summary>
        public Action<string> Forget;
        /// <summary>A picture (`w` x `h` px, drawn as big as fits) pops in on the dim, left of the guide (he's on the right,
        /// his bubble over his head); another one takes its place; null: it goes.</summary>
        public void Picture(string pic, float w = 0, float h = 0)
        {
            if (pic == null) { if (_picAt >= 0 && _picEnd < 0) _picEnd = Now; return; }
            if (pic == _pic && _picAt >= 0 && _picEnd < 0) return;
            if (_pic != null && _pic != pic && _picAt >= 0) Forget?.Invoke(_pic);
            _pic = pic; _picW = w; _picH = h; _picAt = Now; _picEnd = -1;
        }
        bool PicUp => _picAt >= 0;

        void PicturePieces(List<ScreenPiece> list, double now)
        {
            if (_picAt < 0) return;
            double end = _picEnd >= 0 ? Math.Min(1, (now - _picEnd) / 260) : 0;
            if (end >= 1) { _picAt = _picEnd = -1; Forget?.Invoke(_pic); _pic = null; return; }
            double s = now - _picAt;
            float a = (float)(Math.Min(1, s / 220) * (1 - end));
            double k = (s < 420 ? 0.72 + 0.28 * BackOut(s / 420) : 1) * (1 - 0.08 * end);
            // left of the high bubble (BubbleHighW at the right edge), as big as fits: 440 dp across at most
            float room = W - BubbleHighW - 8 - 28;
            float w = Math.Min(Math.Min(440, room), (H - 40) * _picW / _picH), h = w * _picH / _picW;
            float x = Math.Max(14, (W - BubbleHighW - 8 - w) / 2), y = (H - h) / 2 - 6;
            var m = Affine.Translate(x, y) * About(w, h, Affine.ScaleBy(k, k) * Affine.Rotate(-1.5 * (1 - Math.Min(1, s / 420))));
            list.Add(new ScreenPiece { Id = "tut-pic", Picture = _pic, W = w, H = h, Opacity = a, Transform = m, Margin = 0 });
        }

        static readonly string[] HeapIds = MakeIds("tut-heap", 12), TwinkleIds = MakeIds("tut-twinkle", 5);
        static string[] MakeIds(string p, int n) { var a = new string[n]; for (int i = 0; i < n; i++) a[i] = p + i; return a; }

        void GiftPieces(List<ScreenPiece> list, double now)
        {
            if (_giftAt < 0) return;
            var b = GiftBox;
            double s = now - _giftAt;
            double o = _openAt >= 0 ? now - _openAt : -1;
            bool open = o >= RevealMs;
            // going: fades and shrinks away
            double end = _endAt >= 0 ? Math.Min(1, (now - _endAt) / 320) : 0;
            if (end >= 1) { _giftAt = -1; return; }
            float fade = (float)(1 - end);
            // the title
            float ta = (float)Math.Min(1, Math.Max(0, (s - 250) / 300)) * fade;
            if (ta > 0)
            {
                var (tw, th) = LetteringSize("WELCOME GIFT!", 34);
                double tk = s < 550 ? 0.7 + 0.3 * BackOut((s - 250) / 300) : 1;
                list.Add(_kept.Piece("tut-gift-title", "1", () => { var u = new UiSvg(tw, th); Lettering(u, "WELCOME GIFT!", "gold", 34, 0, 0); return u; },
                    (W - tw) / 2, b.Y - th - 4, ta, About(tw, th, Affine.ScaleBy(tk, tk)), 10));
            }
            // the chest's place: drops in with a bounce; waits wobbling; shakes harder and harder once tapped; opened, pops
            double drop = Math.Min(1, s / 560);
            float dy = (float)(-(H / 2 + ChestH) * (1 - BounceOut(drop)));
            double rot = 0, k = 1, sy = 1;
            if (_openAt < 0)
            {
                if (s > 900) { double w = (s - 900) % 1800; if (w < 560) rot = 6 * Math.Sin(w / 560 * Math.PI * 4) * (1 - w / 560); }
                sy = 1 + 0.015 * Math.Sin(s / 260);
            }
            else if (!open)
            {
                double u = Math.Min(1, o / ShakeMs);
                rot = (2 + 8 * u) * Math.Sin(o * 0.095);
                k = 1 + 0.06 * u;
            }
            else
            {
                double u = (o - RevealMs) / 420;
                k = u < 1 ? 1.18 - 0.18 * BackOut(u) : 1;
            }
            k *= 1 - 0.4 * end;
            var at = Affine.Translate(b.X, b.Y + dy) * Affine.Translate(ChestW / 2, ChestH - 8) * Affine.Rotate(rot) * Affine.ScaleBy(k, k * sy) * Affine.Translate(-ChestW / 2, -(ChestH - 8));
            // behind it, opened: the rays turning and the glow
            if (open)
            {
                double u = o - RevealMs;
                float ra = (float)Math.Min(1, u / 200) * fade;
                list.Add(_kept.Piece("tut-gift-rays", "1", GiftRays, b.Cx - 150, b.Cy - 160, ra, About(300, 300, Affine.Rotate(u * 0.03) * Sc(0.8 + 0.2 * Math.Min(1, u / 400))), 0));
            }
            if (!open)
            {
                // shut: the lid on the body; the light leaking out under the lid as it shakes
                list.Add(_kept.Piece("tut-chest-body", "1", ChestBody, 0, 0, fade, at, 6));
                float lift = o > ShakeMs - 160 ? (float)(-5 * Math.Sin(Math.Min(1, (o - (ShakeMs - 160)) / 160) * Math.PI / 2)) : 0;
                list.Add(_kept.Piece("tut-chest-lid", "1", ChestLidShut, 0, 0, fade, at * Affine.Translate(0, lift), 6));
                if (o >= 0) list.Add(_kept.Piece("tut-chest-seam", "1", ChestSeam, 0, 0, (float)Math.Min(1, o / ShakeMs), at, 0));
            }
            else
            {
                // open: the lid thrown back, the glow, the heap of coins and gems, the body's front over its foot
                list.Add(_kept.Piece("tut-chest-lid-open", "1", ChestLidOpen, 0, 0, fade, at, 6));
                list.Add(_kept.Piece("tut-chest-glow", "1", ChestGlow, 0, 0, fade, at, 0));
                for (int i = 0; i < Heap.Length; i++)
                {
                    var h = Heap[i];
                    float bob = (float)(1.5 * Math.Sin((now - _openAt) / 300 + i));
                    list.Add(new ScreenPiece { Id = HeapIds[i], Picture = h.gem ? "Menu/hud/pill-gems" : "Menu/hud/pill-coins", W = h.s, H = h.s, Opacity = fade, Transform = at * Affine.Translate(h.x - h.s / 2, h.y - h.s / 2 + bob), Margin = 0 });
                }
                list.Add(_kept.Piece("tut-chest-body", "1", ChestBody, 0, 0, fade, at, 6));
            }
            // the twinkles round it
            if (drop >= 1)
                for (int i = 0; i < Twinkles.Length; i++)
                {
                    var tw = Twinkles[i];
                    double ph = ((now / 1300.0) + tw.phase) % 1;
                    double ts = Math.Sin(ph * Math.PI) * tw.s * (open ? 1.3 : 1);
                    if (ts < 0.05) continue;
                    list.Add(_kept.Piece(TwinkleIds[i], "1", Twinkle, 0, 0, fade, at * Affine.Translate(tw.x, tw.y) * Affine.Rotate(ph * 90) * Sc(ts) * Affine.Translate(-10, -10), 0));
                }
            // opened: what it gave, under it, and "+N" by each counter
            if (open)
            {
                double u = o - RevealMs;
                ChipPieces(list, "tut-chip-coins", _coinsPlus, false, b.Cx - 6, b.Y + ChestH + 6, u - 200, fade, -1);
                ChipPieces(list, "tut-chip-gems", _gemsPlus, true, b.Cx + 6, b.Y + ChestH + 6, u - 340, fade, 1);
                if (!float.IsNaN(_cpx)) CounterPop(list, "tut-plus-coins", _coinsPlus, _cpx, _cpy, u - 120);
                if (!float.IsNaN(_gpx)) CounterPop(list, "tut-plus-gems", _gemsPlus, _gpx, _gpy, u - 220);
            }
            // the flash over everything: up as the shake ends, brightest as it opens, then clears
            if (o >= ShakeMs - 40 && o < ClearMs)
            {
                double fa = o < RevealMs ? (o - (ShakeMs - 40)) / (RevealMs - (ShakeMs - 40)) : o < RevealMs + 160 ? 1 : 1 - (o - RevealMs - 160) / (ClearMs - RevealMs - 160);
                list.Add(new ScreenPiece { Id = "tut-flash", Solid = "#fffdf2", W = W, H = H, Opacity = (float)Math.Max(0, Math.Min(1, fa)), Margin = 0 });
            }
        }

        // a chip under the chest: the coin (or gem) and "+N", popping in (side: -1 left of x, 1 right of it)
        void ChipPieces(List<ScreenPiece> list, string id, string text, bool gem, float x, float y, double u, float fade, int side)
        {
            if (u < 0) return;
            var (tw, th) = LetteringSize(text, 28);
            float w = 40 + tw, cx = side < 0 ? x - w : x;
            double k = u < 360 ? 0.3 + 0.7 * BackOut(u / 360) : 1;
            float a = (float)Math.Min(1, u / 120) * fade;
            var m = Affine.Translate(cx + w / 2, y + 20) * Sc(k) * Affine.Translate(-w / 2, -20);
            list.Add(new ScreenPiece { Id = id + "-icon", Picture = gem ? "Menu/hud/pill-gems" : "Menu/hud/pill-coins", W = 38, H = 38, Opacity = a, Transform = m * Affine.Translate(0, 1), Margin = 0 });
            list.Add(_kept.Piece(id, text, () => { var s = new UiSvg(tw, th); Lettering(s, text, "gold", 28, 0, 0); return s; }, 0, 0, a, m * Affine.Translate(40, 20 - th / 2), 8));
        }

        // by a counter at the top: a burst of light over its icon and "+N" rising and fading under it
        void CounterPop(List<ScreenPiece> list, string id, string text, float px, float py, double u)
        {
            if (u < 0 || u > 2200) return;
            float ix = px + 12, iy = py + 15;
            if (u < 520)
            {
                double bu = u / 520;
                list.Add(_kept.Piece(id + "-burst", "1", Burst, 0, 0, (float)(1 - bu), Affine.Translate(ix, iy) * Sc(0.5 + 1.2 * bu) * Affine.Translate(-30, -30), 0));
            }
            var (tw, th) = LetteringSize(text, 22);
            float a = (float)(u < 150 ? u / 150 : u > 1600 ? Math.Max(0, 1 - (u - 1600) / 600) : 1);
            float rise = (float)(-10 * Math.Min(1, u / 900));
            double k = u < 300 ? 0.5 + 0.5 * BackOut(u / 300) : 1;
            list.Add(_kept.Piece(id, text, () => { var s = new UiSvg(tw, th); Lettering(s, text, "gold", 22, 0, 0); return s; },
                px + 8, py + 36 + rise, a, About(tw, th, Sc(k)), 8));
        }

        static Affine Sc(double k) => Affine.ScaleBy(k, k);
        static double BackOut(double t, double s = 1.70158) { t = Math.Min(1, Math.Max(0, t)) - 1; return t * t * ((s + 1) * t + s) + 1; }
        static double BounceOut(double t)
        {
            const double n = 7.5625, d = 2.75;
            if (t < 1 / d) return n * t * t;
            if (t < 2 / d) { t -= 1.5 / d; return n * t * t + 0.75; }
            if (t < 2.5 / d) { t -= 2.25 / d; return n * t * t + 0.9375; }
            t -= 2.625 / d; return n * t * t + 0.984375;
        }

        // ---- the chest's art (ChestW x ChestH; the body's front 22..138 x 74..142, the lid's hinge at y 74) -------------
        const string ChestInk = "#5a2e12";
        static string Grad(UiSvg s, string top, string mid, string bottom)
        {
            var id = s.NewId("cg");
            s.Def($"<linearGradient id=\"{id}\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"{top}\"/>" + (mid != null ? $"<stop offset=\"0.45\" stop-color=\"{mid}\"/>" : "") + $"<stop offset=\"1\" stop-color=\"{bottom}\"/></linearGradient>");
            return id;
        }
        static string Gold(UiSvg s) => Grad(s, "#fff3a0", "#ffc928", "#e08a0c");

        // the body's front with its gold bands and the lock (a gold cat face, its ears up over the seam)
        static UiSvg ChestBody()
        {
            var s = new UiSvg(ChestW, ChestH);
            string w = Grad(s, "#c8763a", null, "#8a4519"), g = Gold(s), I = ChestInk;
            s.Raw($"<path d=\"M18 77 H142 L138 139 Q138 145 132 145 H28 Q22 145 22 139 Z\" fill=\"{I}\"/>"
                + $"<path d=\"M18 74 H142 L138 136 Q138 142 132 142 H28 Q22 142 22 136 Z\" fill=\"url(#{w})\" stroke=\"{I}\" stroke-width=\"3.5\" stroke-linejoin=\"round\"/>"
                + "<path d=\"M24 96 H136 M25 118 H135\" stroke=\"#6e3412\" stroke-width=\"2\" opacity=\"0.55\"/>"
                + $"<path d=\"M18 74 H142 L141.3 84 H18.7 Z\" fill=\"url(#{g})\" stroke=\"{I}\" stroke-width=\"3\" stroke-linejoin=\"round\"/>"
                + $"<path d=\"M23.5 128 H136.5 L136 136 Q136 140 132 140 H28 Q24 140 24 136 Z\" fill=\"url(#{g})\" stroke=\"{I}\" stroke-width=\"3\" stroke-linejoin=\"round\"/>"
                + $"<rect x=\"34\" y=\"84\" width=\"14\" height=\"44\" fill=\"url(#{g})\" stroke=\"{I}\" stroke-width=\"3\"/>"
                + $"<rect x=\"112\" y=\"84\" width=\"14\" height=\"44\" fill=\"url(#{g})\" stroke=\"{I}\" stroke-width=\"3\"/>"
                + $"<g fill=\"{I}\" opacity=\"0.6\"><circle cx=\"41\" cy=\"92\" r=\"2.2\"/><circle cx=\"41\" cy=\"120\" r=\"2.2\"/><circle cx=\"119\" cy=\"92\" r=\"2.2\"/><circle cx=\"119\" cy=\"120\" r=\"2.2\"/></g>"
                // the lock
                + $"<path d=\"M66 80 L64 66 L73 73 H87 L96 66 L94 80 Q96 104 80 106 Q64 104 66 80 Z\" fill=\"url(#{g})\" stroke=\"{I}\" stroke-width=\"3.2\" stroke-linejoin=\"round\"/>"
                + $"<circle cx=\"74\" cy=\"84\" r=\"2.6\" fill=\"{I}\"/><circle cx=\"86\" cy=\"84\" r=\"2.6\" fill=\"{I}\"/>"
                + $"<path d=\"M77.5 89 Q80 91.5 82.5 89\" stroke=\"{I}\" stroke-width=\"2\" fill=\"none\" stroke-linecap=\"round\"/>"
                + $"<circle cx=\"80\" cy=\"96\" r=\"3.4\" fill=\"{I}\"/><path d=\"M78.6 98 L77.6 102 H82.4 L81.4 98 Z\" fill=\"{I}\"/>"
                + "<path d=\"M69 77 Q72 74 75 75\" stroke=\"#fffbe0\" stroke-width=\"2\" fill=\"none\" stroke-linecap=\"round\"/>");
            return s;
        }

        // the lid shut: a dome over the hinge, gold bands, a purple gem on top
        static UiSvg ChestLidShut()
        {
            var s = new UiSvg(ChestW, ChestH);
            string w = Grad(s, "#c8763a", null, "#8a4519"), g = Gold(s), gem = Grad(s, "#e6d7ff", "#a77bff", "#6a3fd8"), I = ChestInk;
            s.Raw($"<path d=\"M14 78 V54 Q14 22 80 22 Q146 22 146 54 V78 Z\" fill=\"{I}\"/>"
                + $"<path d=\"M14 76 V54 Q14 22 80 22 Q146 22 146 54 V76 Z\" fill=\"url(#{w})\" stroke=\"{I}\" stroke-width=\"3.5\" stroke-linejoin=\"round\"/>"
                + "<path d=\"M22 52 Q24 32 80 30\" stroke=\"#f1a66a\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.75\"/>"
                + $"<path d=\"M34 76 V44 Q34 28 41 26.6 L48 26 Q42 30 42 46 V76 Z\" fill=\"url(#{g})\" stroke=\"{I}\" stroke-width=\"3\" stroke-linejoin=\"round\"/>"
                + $"<path d=\"M126 76 V44 Q126 28 119 26.6 L112 26 Q118 30 118 46 V76 Z\" fill=\"url(#{g})\" stroke=\"{I}\" stroke-width=\"3\" stroke-linejoin=\"round\"/>"
                + $"<path d=\"M14 66 H146 V76 H14 Z\" fill=\"url(#{g})\" stroke=\"{I}\" stroke-width=\"3\" stroke-linejoin=\"round\"/>"
                + $"<path d=\"M80 13 L91 24 L80 37 L69 24 Z\" fill=\"url(#{gem})\" stroke=\"{I}\" stroke-width=\"3\" stroke-linejoin=\"round\"/>"
                + "<path d=\"M69 24 H91 M80 13 L75 24 L80 37 M80 13 L85 24 L80 37\" stroke=\"#4b2a9e\" stroke-width=\"1.2\" fill=\"none\" opacity=\"0.5\"/>"
                + "<path d=\"M75 18 L78 15.5\" stroke=\"#ffffff\" stroke-width=\"2\" stroke-linecap=\"round\"/>");
            return s;
        }

        // the lid open: thrown back, its inside (dark wood, wider at its far edge) up behind the body
        static UiSvg ChestLidOpen()
        {
            var s = new UiSvg(ChestW, ChestH);
            string g = Gold(s), inner = Grad(s, "#4e220b", null, "#8a4519"), I = ChestInk;
            s.Raw($"<path d=\"M18 76 L8 14 Q8 6 16 6 H144 Q152 6 152 14 L142 76 Z\" fill=\"{I}\" transform=\"translate(0,2)\"/>"
                + $"<path d=\"M18 76 L8 14 Q8 6 16 6 H144 Q152 6 152 14 L142 76 Z\" fill=\"url(#{inner})\" stroke=\"{I}\" stroke-width=\"3.5\" stroke-linejoin=\"round\"/>"
                + $"<path d=\"M8.6 18 L8 14 Q8 6 16 6 H144 Q152 6 152 14 L151.4 18 Z\" fill=\"url(#{g})\" stroke=\"{I}\" stroke-width=\"3\" stroke-linejoin=\"round\"/>"
                + "<path d=\"M42 20 L46 74 M118 20 L114 74 M80 20 V74\" stroke=\"#3a1606\" stroke-width=\"2.2\" opacity=\"0.6\"/>");
            return s;
        }

        // inside the open chest: its dark hollow and the light rising off the heap
        static UiSvg ChestGlow()
        {
            var s = new UiSvg(ChestW, ChestH);
            var id = s.NewId("cgl");
            s.Def($"<radialGradient id=\"{id}\" cx=\"80\" cy=\"58\" r=\"74\" gradientUnits=\"userSpaceOnUse\"><stop offset=\"0\" stop-color=\"#fffbe0\" stop-opacity=\"0.95\"/><stop offset=\"0.45\" stop-color=\"#ffd84a\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#ffb020\" stop-opacity=\"0\"/></radialGradient>");
            s.Raw("<path d=\"M20 76 Q80 58 140 76 Z\" fill=\"#3a1606\"/>" + $"<circle cx=\"80\" cy=\"58\" r=\"74\" fill=\"url(#{id})\"/>");
            return s;
        }

        // the light leaking out from under the shut lid as it shakes
        static UiSvg ChestSeam()
        {
            var s = new UiSvg(ChestW, ChestH);
            var id = s.NewId("cs");
            s.Def($"<radialGradient id=\"{id}\" cx=\"80\" cy=\"72\" r=\"86\" gradientTransform=\"translate(0 57.6) scale(1 0.2)\" gradientUnits=\"userSpaceOnUse\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.35\" stop-color=\"#fff1a0\" stop-opacity=\"0.9\"/><stop offset=\"1\" stop-color=\"#ffc928\" stop-opacity=\"0\"/></radialGradient>");
            s.Raw($"<rect x=\"-6\" y=\"55\" width=\"172\" height=\"34\" fill=\"url(#{id})\"/><path d=\"M20 74 H140\" stroke=\"#ffffff\" stroke-width=\"2.5\" stroke-linecap=\"round\"/>");
            return s;
        }

        // a four-pointed twinkle (20 x 20)
        static UiSvg Twinkle()
        {
            var s = new UiSvg(20, 20);
            s.Raw("<path d=\"M10 0 Q11.4 8.6 20 10 Q11.4 11.4 10 20 Q8.6 11.4 0 10 Q8.6 8.6 10 0 Z\" fill=\"#fffbe0\" stroke=\"#ffc928\" stroke-width=\"1\"/>");
            return s;
        }

        // a burst of light (60 x 60) over a counter's icon
        static UiSvg Burst()
        {
            var s = new UiSvg(60, 60);
            var id = s.NewId("bu");
            s.Def($"<radialGradient id=\"{id}\" cx=\"30\" cy=\"30\" r=\"30\" gradientUnits=\"userSpaceOnUse\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.4\" stop-color=\"#fff1a0\" stop-opacity=\"0.85\"/><stop offset=\"1\" stop-color=\"#ffc928\" stop-opacity=\"0\"/></radialGradient>");
            var d = new StringBuilder();
            for (int i = 0; i < 8; i++)
            {
                double a = i * Math.PI / 4, c = Math.Cos(a), n = Math.Sin(a);
                d.Append($"M{F(30 + c * 8)} {F(30 + n * 8)} L{F(30 + c * 28)} {F(30 + n * 28)} ");
            }
            s.Raw($"<circle cx=\"30\" cy=\"30\" r=\"30\" fill=\"url(#{id})\"/><path d=\"{d}\" stroke=\"#fffbe0\" stroke-width=\"3\" stroke-linecap=\"round\"/>");
            return s;
        }

        // the rays turning behind the open chest (300 x 300)
        static UiSvg GiftRays()
        {
            var s = new UiSvg(300, 300);
            var g = s.NewId("gr");
            s.Def($"<radialGradient id=\"{g}\" cx=\"150\" cy=\"150\" r=\"150\" gradientUnits=\"userSpaceOnUse\"><stop offset=\"0.15\" stop-color=\"#fff6c0\" stop-opacity=\"0.95\"/><stop offset=\"1\" stop-color=\"#ffd23a\" stop-opacity=\"0\"/></radialGradient>");
            var d = new StringBuilder();
            for (int i = 0; i < 14; i++)
            {
                double a0 = i * Math.PI / 7 - 0.12, a1 = i * Math.PI / 7 + 0.12;
                d.Append($"M150 150 L{F(150 + Math.Cos(a0) * 150)} {F(150 + Math.Sin(a0) * 150)} L{F(150 + Math.Cos(a1) * 150)} {F(150 + Math.Sin(a1) * 150)} Z ");
            }
            s.Raw($"<path d=\"{d}\" fill=\"url(#{g})\"/>");
            return s;
        }
    }
}
