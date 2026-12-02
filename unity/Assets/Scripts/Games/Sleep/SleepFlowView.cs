// The bedroom's games (2026-12-01, the user): the bedroom's button top right (where the kitchen has FEED SQUAD and the
// backyard YARD GAMES) opens this, a screen over MY HOUSE:
//   1. BEDROOM GAMES, the Yard Games' page in the bedroom: the wood page, "Bedroom Games", the games as wide cards (one
//      for now: Shh! Sleepover, its poster the game's own pillow fight), locked until a bed is bought in the Bedroom's
//      catalog (the user: "only the moment you purchase the bed for the first time"), what to buy said on the card;
//   2. WHO'S SLEEPING OVER: the player's squishies as cards, each with its sleep meter (the house's energy, 'e'); pick up
//      to five (the user: "the max amount of characters is 5, and on each of them you will see the meter of like if he's
//      tired or not"); the sleepiest are picked first;
//   3. the game's hub, as Squish Stack's and Squishdoku's (Games/Shared/ModeHub: the same plaques, this game's pictures):
//      REGULAR MODE (the ten levels: each one played puts the squad to bed, their energy back by the stars, the user:
//      "you make sure that they get their sleep") and BLITZ MODE (endless, it pays coins: the user: "in blitz mode is
//      where you get the coins"), HOW TO PLAY;
//   4. the levels (a card of ten nights, each opening when the one before got a star), with EASY / MEDIUM / HARD on top
//      (2026-12-02, the user: regular mode in three difficulties, each a little more sleep than the one before, coins only
//      on medium and hard; each difficulty its own stars: SleepLevels.At, SleepRewards), the night's card (its name, its
//      tip, PLAY), the game (SleepPlay), its result (stars, the energy back and the coins, or the score and the coins).
// Pure C# (IScreenView; SleepScreen shows it in Unity, tools/unity/bedroom-test draws it off Unity). Sizes in dp.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SquishSquad.Games.Shared;
using SquishSquad.Screens;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Games.Sleep
{
    public sealed class SleepFlowView : IScreenView
    {
        public enum Page { Games, Pick, Hub, Levels, Intro, Play, Result, Rules }
        public const int MaxSquad = SleepGame.MaxSquad;

        // ---- the host's ----
        /// <summary>Out of the bedroom's games (back to the house).</summary>
        public Action OnBack;
        public Action<Func<float[]>> Sound;
        public Action<string> Haptic;
        /// <summary>A squishy's energy now (the house's 'e', 0..100).</summary>
        public Func<string, double> Energy = _ => 70;
        public Func<string, string> NameOf = k => string.IsNullOrEmpty(k) ? k : char.ToUpperInvariant(k[0]) + k.Substring(1);
        /// <summary>A squishy's still picture (a Resources path), or null.</summary>
        public Func<string, string> StillOf = k => "Characters/still/" + k + ".png";
        /// <summary>The squad slept (a regular level): their keys and how much energy each gets back.</summary>
        public Action<IList<string>, double> Rested;
        /// <summary>Coins won (a Blitz run, a medium or hard night).</summary>
        public Action<int> Coins;
        /// <summary>The record as kept on the device (Record.Parse's), and keeping it.</summary>
        public Func<string> LoadRecord = () => null;
        public Action<string> SaveRecord;
        /// <summary>Is Shh! Sleepover open (a bed bought: HouseBedroom.SleepoverOpen), what its card says to buy if not.</summary>
        public bool Unlocked = true;
        public string NeedText = "Buy a bed in the Bedroom catalog";

        readonly float _w, _h, _pu;
        readonly Func<double> _now;
        readonly List<string> _owned;
        readonly Random _r = new Random();
        public Page Now { get; private set; } = Page.Games;
        readonly List<ScreenPiece> _list = new List<ScreenPiece>(128);

        public SleepFlowView(float wDp, float hDp, IList<string> owned, Func<double> now)
        {
            _w = wDp; _h = hDp; _now = now; _pu = hDp / 393f;
            _owned = owned != null && owned.Count > 0 ? new List<string>(owned) : new List<string> { "mittens", "nibbles", "biscuit", "duchess", "bao" };
            Build();
        }

        /// <summary>Starts on a page (the house opens the games' page; the tests any).</summary>
        public void Open(Page p) { _rec ??= Record.Parse(LoadRecord?.Invoke()); Go(p); }

        // ---- the record (the device's: sleepover.v1) -------------------------------------------------------------------
        // s: medium's stars (the record from before the difficulties: its nights are medium's), s0 easy's, s2 hard's;
        // d: the difficulty last picked; b: Blitz's best; p: the last squad
        public sealed class Record
        {
            /// <summary>The ten nights' stars by difficulty (SleepDiff).</summary>
            public readonly int[][] StarsBy = { new int[10], new int[10], new int[10] };
            /// <summary>The difficulty picked (a new player: medium).</summary>
            public SleepDiff D = SleepDiff.Medium;
            /// <summary>The picked difficulty's stars.</summary>
            public int[] Stars => StarsBy[(int)D];
            public int Best;
            public List<string> Pick = new List<string>();
            static readonly string[] StarKeys = { "s0", "s", "s2" };
            public static Record Parse(string s)
            {
                var r = new Record();
                if (string.IsNullOrEmpty(s)) return r;
                foreach (var part in s.Split(';'))
                {
                    int i = part.IndexOf('='); if (i < 0) continue;
                    string k = part.Substring(0, i), v = part.Substring(i + 1);
                    int d = Array.IndexOf(StarKeys, k);
                    if (d >= 0) { var a = v.Split(','); for (int j = 0; j < a.Length && j < 10; j++) int.TryParse(a[j], NumberStyles.Integer, CultureInfo.InvariantCulture, out r.StarsBy[d][j]); }
                    else if (k == "d" && int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out var dv) && dv >= 0 && dv <= 2) r.D = (SleepDiff)dv;
                    else if (k == "b") int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out r.Best);
                    else if (k == "p" && v.Length > 0) r.Pick = new List<string>(v.Split(','));
                }
                return r;
            }
            public override string ToString() => "s=" + string.Join(",", StarsBy[1]) + ";s0=" + string.Join(",", StarsBy[0]) + ";s2=" + string.Join(",", StarsBy[2]) +
                ";d=" + ((int)D).ToString(CultureInfo.InvariantCulture) + ";b=" + Best.ToString(CultureInfo.InvariantCulture) + ";p=" + string.Join(",", Pick);
            public int Done { get { int n = 0; foreach (var x in Stars) if (x > 0) n++; return n; } }
            /// <summary>The level to play next: the first without a star (the last when all have).</summary>
            public int Next { get { for (int i = 0; i < 10; i++) if (Stars[i] == 0) return i; return 9; } }
            public bool Open(int lv) => lv == 0 || Stars[lv - 1] > 0;
        }
        Record _rec;
        public Record Rec => _rec ??= Record.Parse(LoadRecord?.Invoke());
        void Keep() { _recN++; SaveRecord?.Invoke(Rec.ToString()); }

        // ---- shared pieces -----------------------------------------------------------------------------------------------
        ScreenPiece _wood, _room, _door, _veil, _back, _toast;
        string _toastText; double _toastAt = -1e9;
        ScreenPiece Pc(string id, float margin = 4) => new ScreenPiece { Id = "slf " + id, Margin = margin };
        static void SetSvg(ScreenPiece p, (string svg, float w, float h) d) { p.Svg = d.svg; p.W = d.w; p.H = d.h; }

        void Build()
        {
            _wood = new ScreenPiece { Id = "slf wood", Picture = "Yard/page/bg.jpg", W = _w, H = _h, Margin = 0 };
            // the bedroom covering the screen (as the game's), dimmed under the pages
            double k = Math.Max(_w / SleepArt.StageW, _h / SleepArt.StageH);
            _room = new ScreenPiece { Id = "slf room", Picture = "Sleep/room", W = (float)(SleepArt.StageW * k), H = (float)(SleepArt.StageH * k), Margin = 0, Transform = Affine.Translate((_w - SleepArt.StageW * k) / 2, (_h - SleepArt.StageH * k) / 2), Keep = true };
            _door = new ScreenPiece { Id = "slf door", Picture = "Sleep/door", W = (float)(151 * k), H = (float)(214 * k), Margin = 0, Transform = Affine.Translate((_w - SleepArt.StageW * k) / 2 + 949.5 * k, (_h - SleepArt.StageH * k) / 2 + 83.5 * k) };
            _veil = new ScreenPiece { Id = "slf veil", Svg = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"8\" height=\"8\"><rect width=\"8\" height=\"8\" fill=\"#1b1030\"/></svg>", W = 8, H = 8, Margin = 0, Transform = Affine.ScaleBy(_w / 8.0, _h / 8.0) };
            _back = new ScreenPiece { Id = "slf back", Svg = SleepArt.BackOrb, W = 62, H = 66, Margin = 2 };
            _toast = Pc("toast", 8);
        }
        float OrbK => 40 * _pu / 62f;
        Affine OrbAt => Affine.Translate(16 * _pu, 15 * _pu) * Affine.ScaleBy(OrbK, OrbK);
        bool OnOrb(float x, float y) => x >= 10 * _pu && x <= 62 * _pu && y >= 8 * _pu && y <= 62 * _pu;

        void Toast(string text) { _toastText = text; _toastAt = _now(); }
        void AddToast()
        {
            double t = _now() - _toastAt;
            if (t > 2400 || _toastText == null) return;
            var st = new TextStyle { Font = SleepArt.Body, Size = 13, Color = "#fff6e4" };
            string key = _toastText;
            if (_toast.Id != "slf toast " + key.GetHashCode())
            {
                float tw = UiSvg.BoxWidth(_toastText, st) + 36, th = 34;
                var s = new UiSvg(tw, th);
                s.Box(0, 0, tw, th, new BoxStyle { Background = "rgba(40,16,4,0.88)", Radius = th / 2, BorderWidth = 2, BorderColor = "#ffd76a" });
                s.Text(_toastText, 0, (th - UiSvg.LineBox(st)) / 2, st, tw, 0.5f);
                _toast.Svg = s.Markup; _toast.W = tw; _toast.H = th; _toast.Id = "slf toast " + key.GetHashCode();
            }
            _toast.Transform = Affine.Translate((_w - _toast.W) / 2, _h - 58 * _pu);
            _toast.Opacity = (float)Math.Min(1, Math.Min(t / 150, (2400 - t) / 300));
            _list.Add(_toast);
        }

        void Snd(Func<float[]> s) => Sound?.Invoke(s);

        // ---- going between pages -----------------------------------------------------------------------------------------
        void Go(Page p)
        {
            var from = Now; Now = p;
            if (p == Page.Pick && from == Page.Games) PickStart();
            if (p == Page.Hub) HubStart();
        }

        // ================================================================================================================
        // 1. BEDROOM GAMES (the Yard Games' page)
        // ================================================================================================================
        ScreenPiece _gTitle, _gSub, _cardBody, _poster, _cardTop;
        bool _gDrawnOpen; int _gDrawnBest = -1;
        // the card (yardpage.json's: 316 x 262 page units, the list's top 70 and padding 26 x 12; the window 294 x 146 at 11)
        float CardX => 26 * _pu; float CardY => 82 * _pu; float CardW => 316 * _pu; float CardH => 262 * _pu;
        (float x, float y, float w, float h) PlayBtn => (CardX + (CardW - 196 * _pu) / 2, CardY + 214 * _pu, 196 * _pu, 34 * _pu);

        void GamesPieces()
        {
            _list.Add(_wood);
            _back.Transform = OrbAt; _list.Add(_back);
            if (_gTitle == null)
            {
                _gTitle = Pc("games title", 6); SetSvg(_gTitle, RoyalLettering.Draw("Bedroom Games", 30 * _pu, "gold"));
                _gSub = Pc("games sub", 4);
            }
            _gTitle.Transform = Affine.Translate(64 * _pu, 10 * _pu); _list.Add(_gTitle);
            string sub = (Unlocked ? 1 : 0) + " of 1 ready · pick up to 5 of your squad";
            if (_gSub.Svg == null || !_gSub.Svg.Contains("data-t=\"" + sub.GetHashCode() + "\""))
            {
                var st = new TextStyle { Font = "Nunito_700Bold", Size = 11.5f * _pu, Color = "#e4d4ff" };
                var s = new UiSvg(UiSvg.BoxWidth(sub, st) + 4, 18 * _pu);
                s.Raw($"<g data-t=\"{sub.GetHashCode()}\"/>"); s.Text(sub, 0, (18 * _pu - UiSvg.LineBox(st)) / 2, st);
                _gSub.Svg = s.Markup; _gSub.W = s.W; _gSub.H = s.H;
            }
            _gSub.Transform = Affine.Translate(64 * _pu + _gTitle.W + 10 * _pu, 26 * _pu); _list.Add(_gSub);
            // the card: its body, the poster, its frame over the poster and its words
            if (_cardBody == null || _gDrawnOpen != Unlocked || _gDrawnBest != Rec.Best)
            {
                _gDrawnOpen = Unlocked; _gDrawnBest = Rec.Best;
                _cardBody = Pc("card body", 10); _cardTop = Pc("card top", 10);
                (_cardBody.Svg, _cardTop.Svg) = CardSvgs(Unlocked, Rec.Best, Rec.Done);
                _cardBody.W = _cardTop.W = CardW; _cardBody.H = _cardTop.H = CardH;
                _poster = new ScreenPiece { Id = "slf poster", Picture = Unlocked ? "Sleep/poster" : "Sleep/poster-lock", W = 294 * _pu, H = 146 * _pu, Margin = 0 };
            }
            var held = _press == "card" && Now == Page.Games ? Affine.Translate(CardX + CardW / 2, CardY + CardH / 2) * Affine.ScaleBy(0.97, 0.97) * Affine.Translate(-(CardX + CardW / 2), -(CardY + CardH / 2)) : Affine.Identity;
            _cardBody.Transform = held * Affine.Translate(CardX, CardY); _list.Add(_cardBody);
            _poster.Transform = held * Affine.Translate(CardX + 11 * _pu, CardY + 11 * _pu); _list.Add(_poster);
            _cardTop.Transform = held * Affine.Translate(CardX, CardY); _list.Add(_cardTop);
        }

        // the yard card's look (games.js yardCard: .mm-gc.sq-ygc, the game's colour --gc and its lighter / darker shades),
        // in the night's lavender
        (string body, string top) CardSvgs(bool open, int best, int done)
        {
            float u = _pu, w = 316 * u, h = 262 * u;
            var b = new UiSvg(w, h);
            b.Box(0, 4 * u, w, h - 4 * u, new BoxStyle { Background = "#4a2a6a", Radius = 22 * u, Shadows = new[] { new Shadow("rgba(30,10,40,0.45)", 0, 8 * u, 14 * u) } });
            b.Box(0, 0, w, h - 4 * u, new BoxStyle { Gradient = new[] { "#b8a0f6", "#8f6ee6", "#5f43ae" }, Radius = 22 * u, BorderWidth = 3 * u, BorderColor = "#3d2266" });
            var stripes = new StringBuilder();
            for (float x = 14 * u; x < w - 10 * u; x += 13 * u) stripes.Append($"<rect x=\"{UiSvg.F(x)}\" y=\"{UiSvg.F(5 * u)}\" width=\"{UiSvg.F(5 * u)}\" height=\"{UiSvg.F(h - 14 * u)}\" fill=\"#ffffff\" opacity=\".05\"/>");
            b.Raw(stripes.ToString());
            b.Box(4 * u, 4 * u, w - 8 * u, h - 12 * u, new BoxStyle { Radius = 19 * u, BorderWidth = 2.5f * u, BorderColor = "rgba(255,236,200,0.55)" });
            var t = new UiSvg(w, h);
            // the window's frame, its corners over the poster's
            float wx = 11 * u, wy = 11 * u, ww = 294 * u, wh = 146 * u, r = 14 * u;
            t.Raw($"<path d=\"M{UiSvg.F(wx - 2)} {UiSvg.F(wy - 2)}h{UiSvg.F(ww + 4)}v{UiSvg.F(wh + 4)}h{UiSvg.F(-ww - 4)}Z {UiSvg.RRect(wx, wy, ww, wh, new[] { r, r, r, r })}\" fill=\"#8f6ee6\" fill-rule=\"evenodd\"/>");
            t.Box(wx - 3 * u, wy - 3 * u, ww + 6 * u, wh + 6 * u, new BoxStyle { Radius = r + 3 * u, BorderWidth = 4.5f * u, BorderColor = "#ffd76a" });
            t.Box(wx - 5 * u, wy - 5 * u, ww + 10 * u, wh + 10 * u, new BoxStyle { Radius = r + 5 * u, BorderWidth = 2 * u, BorderColor = "#5a3216" });
            t.Box(wx, wy, ww, wh, new BoxStyle { Radius = r, BorderWidth = 1.5f * u, BorderColor = "#5a3216" });
            // its name, the chip, what it needs
            var (nm, nw, nh) = RoyalLettering.Draw("Shh! Sleepover", 18 * u, "white");
            t.Drawing(SleepArt.Inner(nm), 10 * u, 162 * u, nw, nh);
            string chip = best > 0 ? "★ Best " + best.ToString(CultureInfo.InvariantCulture) : open ? (done > 0 ? done + " / 10 nights" : "New!") : "Locked";
            var cs = new TextStyle { Font = SleepArt.Body, Size = 10 * u, Color = "#ffe9a8", LetterSpacing = 0.6f * u };
            float cw = UiSvg.BoxWidth(chip, cs) + 18 * u, chh = 18 * u, cx = w - 14 * u - cw, cy = 166 * u;
            t.Box(cx, cy, cw, chh, new BoxStyle { Background = "rgba(30,0,60,0.35)", Radius = chh / 2, BorderWidth = 1 * u, BorderColor = "rgba(255,236,170,0.6)" });
            t.Text(chip, cx, cy + (chh - UiSvg.LineBox(cs)) / 2, cs, cw, 0.5f);
            var its = new TextStyle { Font = "Nunito_700Bold", Size = 11 * u, Color = "#f3eaff", LetterSpacing = 0.4f * u };
            t.Text("Bedroom · any bed", 16 * u, 190 * u, its);
            if (open) SleepArt.Button(t, "PLAY", (w - 196 * u) / 2, 214 * u, 196 * u, 34 * u, "gold");
            else
            {
                float bx = 12 * u, by = 208 * u, bw = w - 24 * u, bh = 40 * u;
                t.Box(bx, by, bw, bh, new BoxStyle { Background = "rgba(40,16,4,0.45)", Radius = 12 * u, BorderWidth = 1 * u, BorderColor = "rgba(255,236,170,0.5)" });
                var ns = new TextStyle { Font = SleepArt.Body, Size = 11 * u, Color = "#fff3d6" };
                float ty = by + (bh - UiSvg.LineBox(ns) * (UiSvg.BoxWidth(NeedText, ns) > bw - 20 * u ? 2.1f : 1)) / 2;
                SleepArt.Wrap(t, NeedText, bx + 10 * u, ty, bw - 20 * u, ns, 0.5f);
                // the padlock
                t.Raw($"<g transform=\"translate({UiSvg.F(w - 50 * u)} {UiSvg.F(19 * u)})\"><circle cx=\"{UiSvg.F(17 * u)}\" cy=\"{UiSvg.F(17 * u)}\" r=\"{UiSvg.F(17 * u)}\" fill=\"rgba(40,16,4,0.6)\" stroke=\"#ffd76a\" stroke-width=\"{UiSvg.F(2 * u)}\"/><g transform=\"translate({UiSvg.F(8 * u)} {UiSvg.F(8 * u)}) scale({UiSvg.F(0.75 * u)})\"><rect x=\"5\" y=\"11\" width=\"14\" height=\"10\" rx=\"2.5\" fill=\"none\" stroke=\"#ffe9a8\" stroke-width=\"2.6\"/><path d=\"M8 11V8a4 4 0 0 1 8 0v3\" fill=\"none\" stroke=\"#ffe9a8\" stroke-width=\"2.6\" stroke-linecap=\"round\"/></g></g>");
            }
            return (b.Markup, t.Markup);
        }

        // ================================================================================================================
        // 2. WHO'S SLEEPING OVER (the squad, with their sleep meters)
        // ================================================================================================================
        readonly List<string> _pick = new List<string>();
        readonly Dictionary<string, ScreenPiece> _tile = new Dictionary<string, ScreenPiece>(), _tileStill = new Dictionary<string, ScreenPiece>();
        readonly Dictionary<string, int> _tileFor = new Dictionary<string, int>();
        ScreenPiece _pTitle, _pSub, _pCount, _pGo;
        int _pCountFor = -1, _pGoFor = -1;
        double _scroll, _scrollV, _dragX0, _scroll0; bool _dragging;
        float TileW => 100 * _pu; float TileH => 132 * _pu; float TileGap => 12 * _pu; float GridTop => 72 * _pu;
        int Rows => _h > 360 ? 2 : 2;
        float GridW => ((_owned.Count + Rows - 1) / Rows) * (TileW + TileGap) - TileGap;
        float GridX0 => Math.Max(22 * _pu, (_w - GridW) / 2);
        double ScrollMax => Math.Max(0, GridW + 44 * _pu - _w);

        void PickStart()
        {
            _pick.Clear();
            // the last picks still owned, else the sleepiest five
            foreach (var k in Rec.Pick) if (_owned.Contains(k) && !_pick.Contains(k) && _pick.Count < MaxSquad) _pick.Add(k);
            if (_pick.Count == 0)
            {
                var byE = new List<string>(_owned);
                byE.Sort((a, b) => Energy(a).CompareTo(Energy(b)));
                for (int i = 0; i < byE.Count && _pick.Count < MaxSquad; i++) _pick.Add(byE[i]);
            }
            _scroll = 0;
        }

        void PickPieces()
        {
            _list.Add(_room); _list.Add(_door); _veil.Opacity = 0.62f; _list.Add(_veil);
            _back.Transform = OrbAt; _list.Add(_back);
            if (_pTitle == null)
            {
                _pTitle = Pc("pick title", 6); SetSvg(_pTitle, RoyalLettering.Draw("Who's sleeping over?", 26 * _pu, "gold"));
                _pSub = Pc("pick sub", 4);
                var st = new TextStyle { Font = "Nunito_700Bold", Size = 11.5f * _pu, Color = "#e4d4ff" };
                string sub = "Pick up to 5 · the sleepy ones need it most (and hide slower)";
                var s = new UiSvg(UiSvg.BoxWidth(sub, st) + 4, 18 * _pu); s.Text(sub, 0, (18 * _pu - UiSvg.LineBox(st)) / 2, st);
                SetSvg(_pSub, (s.Markup, s.W, s.H));
                _pCount = Pc("pick count", 4); _pGo = Pc("pick go", 6);
            }
            _pTitle.Transform = Affine.Translate(64 * _pu, 12 * _pu); _list.Add(_pTitle);
            _pSub.Transform = Affine.Translate(66 * _pu, 12 * _pu + _pTitle.H); _list.Add(_pSub);
            if (_pCountFor != _pick.Count)
            {
                _pCountFor = _pick.Count;
                var (p, pw, ph) = SleepArt.Pill(_pick.Count + " / " + MaxSquad, "<g transform=\"translate(8 5) scale(.9)\"><path d=\"M3 18V8 M3 13h18v5 M21 18v-5 M6 13v-2a2 2 0 0 1 2-2h3v4\" fill=\"none\" stroke=\"#8f63ea\" stroke-width=\"2.6\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></g>", SleepArt.INK, 96);
                SetSvg(_pCount, (p, pw, ph));
            }
            _pCount.Transform = Affine.Translate(_w - 16 * _pu - _pCount.W * 0.8f * _pu, 16 * _pu) * Affine.ScaleBy(0.8 * _pu, 0.8 * _pu); _list.Add(_pCount);
            // the tiles, dragged sideways when they don't fit
            if (!_dragging && Math.Abs(_scrollV) > 0.01) { _scroll = Math.Max(0, Math.Min(ScrollMax, _scroll + _scrollV)); _scrollV *= 0.92; }
            for (int i = 0; i < _owned.Count; i++)
            {
                string key = _owned[i];
                int col = i / Rows, row = i % Rows;
                float x = (float)(GridX0 + col * (TileW + TileGap) - _scroll), y = GridTop + row * (TileH + TileGap);
                if (x > _w + 10 || x + TileW < -10) continue;
                double e = Energy(key); int sel = _pick.IndexOf(key);
                int tk = (int)Math.Round(e) * 8 + sel + 1;
                if (!_tile.TryGetValue(key, out var tp)) { _tile[key] = tp = Pc("tile " + key, 6); _tileStill[key] = new ScreenPiece { Id = "slf still " + key, Picture = StillOf(key), W = 70 * _pu, H = 63 * _pu, Margin = 0 }; }
                if (!_tileFor.TryGetValue(key, out var was) || was != tk) { _tileFor[key] = tk; SetSvg(tp, TileSvg(key, e, sel)); }
                var held = _press == "tile:" + key ? Affine.Translate(x + TileW / 2, y + TileH / 2) * Affine.ScaleBy(0.95, 0.95) * Affine.Translate(-(x + TileW / 2), -(y + TileH / 2)) : Affine.Identity;
                tp.Transform = held * Affine.Translate(x, y); _list.Add(tp);
                var still = _tileStill[key];
                if (still.Picture != null) { still.Transform = held * Affine.Translate(x + 15 * _pu, y + 11 * _pu); still.Opacity = sel >= 0 || _pick.Count < MaxSquad ? 1 : 0.55f; _list.Add(still); }
            }
            // LET'S GO (off with nobody picked)
            int gk = _pick.Count > 0 ? 1 : 0;
            if (_pGoFor != gk) { _pGoFor = gk; var s = new UiSvg(170 * _pu, 44 * _pu); SleepArt.Button(s, "LET'S GO", 0, 0, 170 * _pu, 38 * _pu, "gold", _pick.Count == 0); SetSvg(_pGo, (s.Markup, s.W, s.H)); }
            var gb = GoBtn;
            _pGo.Transform = (_press == "go" ? Affine.Translate(gb.x + gb.w / 2, gb.y + gb.h / 2) * Affine.ScaleBy(0.94, 0.94) * Affine.Translate(-(gb.x + gb.w / 2), -(gb.y + gb.h / 2)) : Affine.Identity) * Affine.Translate(gb.x, gb.y); _list.Add(_pGo);
        }
        (float x, float y, float w, float h) GoBtn => (_w - 186 * _pu, _h - 56 * _pu, 170 * _pu, 38 * _pu);

        // a squishy's card: cream, its picture, its name, its sleep meter; picked: a gold edge and its number
        (string, float, float) TileSvg(string key, double e, int sel)
        {
            float u = _pu, w = TileW, h = TileH;
            var s = new UiSvg(w, h);
            bool on = sel >= 0;
            s.Box(0, 5 * u, w, h - 5 * u, new BoxStyle { Background = on ? "#a5540c" : SleepArt.BR2, Radius = 16 * u });
            s.Box(0, 0, w, h - 5 * u, new BoxStyle { Gradient = new[] { "#fffaf0", "#f6e3c4" }, Radius = 16 * u, BorderWidth = (on ? 4 : 2.5f) * u, BorderColor = on ? "#ffb01f" : SleepArt.BR2 });
            s.Box(8 * u, 8 * u, w - 16 * u, 70 * u, new BoxStyle { Gradient = e < HouseLow ? new[] { "#3b3a7a", "#5b4fa8" } : new[] { "#d9cff5", "#b9a8e6" }, Radius = 12 * u });
            if (e < HouseLow) s.Raw($"<g opacity=\".9\">{ZzzMark(w - 24 * u, 22 * u, u)}</g>");
            var ns = new TextStyle { Font = SleepArt.Display, Size = 13 * u, Color = SleepArt.INK };
            s.Text(NameOf(key), 4 * u, 80 * u, ns, w - 8 * u, 0.5f);
            SleepArt.Meter(s, 10 * u, 99 * u, w - 20 * u, 9 * u, e);
            var ls = new TextStyle { Font = SleepArt.Body, Size = 9 * u, Color = SleepArt.MeterColor(e) };
            string word = e < HouseLow ? "So sleepy!" : e < 60 ? "Tired" : e < 90 ? "Awake" : "Rested";
            s.Text(word + " · " + ((int)Math.Round(e)).ToString(CultureInfo.InvariantCulture) + "%", 4 * u, 109.5f * u, ls, w - 8 * u, 0.5f);
            if (on)
            {
                s.Raw($"<circle cx=\"{UiSvg.F(w - 12 * u)}\" cy=\"{UiSvg.F(12 * u)}\" r=\"{UiSvg.F(11 * u)}\" fill=\"#4cae5c\" stroke=\"#fff\" stroke-width=\"{UiSvg.F(2.5f * u)}\"/>");
                var cs = new TextStyle { Font = SleepArt.Display, Size = 12 * u, Color = "#fff" };
                s.Text((sel + 1).ToString(CultureInfo.InvariantCulture), w - 23 * u, 12 * u - UiSvg.LineBox(cs) / 2, cs, 22 * u, 0.5f);
            }
            return (s.Markup, w, h);
        }
        const double HouseLow = 30;
        static string ZzzMark(float x, float y, float u) =>
            $"<path transform=\"translate({UiSvg.F(x)} {UiSvg.F(y)}) scale({UiSvg.F(u)})\" d=\"M-8-6h8l-8 10h8M2-14h6l-6 7h6\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.4\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>";

        string TileAt(float x, float y)
        {
            for (int i = 0; i < _owned.Count; i++)
            {
                int col = i / Rows, row = i % Rows;
                float tx = (float)(GridX0 + col * (TileW + TileGap) - _scroll), ty = GridTop + row * (TileH + TileGap);
                if (x >= tx && x <= tx + TileW && y >= ty && y <= ty + TileH) return _owned[i];
            }
            return null;
        }

        void TapTile(string key)
        {
            int i = _pick.IndexOf(key);
            if (i >= 0) { _pick.RemoveAt(i); Snd(SleepSounds.Tap); return; }
            if (_pick.Count >= MaxSquad) { Toast("Only 5 fit in the bed!"); Snd(SleepSounds.Safe); return; }
            _pick.Add(key); Snd(() => SleepSounds.Tick(_pick.Count)); Haptic?.Invoke("selection");
        }

        // ================================================================================================================
        // 3. THE HUB (Squish Stack's and Squishdoku's: REGULAR MODE / BLITZ MODE, HOW TO PLAY)
        // ================================================================================================================
        ModeHub _hub; readonly LayerFrame _frame = new LayerFrame(); HubButton _hubPressed;
        readonly Dictionary<ScreenLayer, ScreenPiece> _layers = new Dictionary<ScreenLayer, ScreenPiece>();
        ScreenPiece _squadStrip; int _stripFor = -1, _hubN;

        void HubStart()
        {
            _hub?.Unmount();
            _hub = new ModeHub("SHH! SLEEPOVER", "Sleep", Rec.Next + 1, Rec.Done, 10, Rec.Best, () => Go(Page.Levels), () => Intro(10), () => { _rulesFrom = Page.Hub; Go(Page.Rules); });
            _hub.Build(_w, 48, _h - 48);
            _hub.Mount();
            _hubN++;
        }

        void HubPieces()
        {
            _list.Add(_room); _list.Add(_door); _veil.Opacity = 0.4f; _list.Add(_veil);
            _back.Transform = Affine.Translate(12, 8) * Affine.ScaleBy(40 / 62.0, 40 / 62.0); _list.Add(_back);
            _frame.Begin();
            _hub.Draw(_frame, Affine.Identity, 1);
            AddLayers(_frame);
            // the squad that's playing, small, top right
            if (_squadStrip == null) _squadStrip = Pc("squad strip", 4);
            if (_stripFor != _hubN) { _stripFor = _hubN; SetSvg(_squadStrip, StripSvg()); }
            _squadStrip.Transform = Affine.Translate(_w - _squadStrip.W - 12, 10); _list.Add(_squadStrip);
        }
        (string, float, float) StripSvg()
        {
            var st = new TextStyle { Font = SleepArt.Display, Size = 12, Color = SleepArt.INK };
            var names = new List<string>(); foreach (var k in _pick) names.Add(NameOf(k));
            string text = string.Join(" · ", names);
            float w = UiSvg.BoxWidth(text, st) + 40, h = 28;
            var s = new UiSvg(w, h);
            s.Box(0, 0, w, h, new BoxStyle { Background = "#fff6e4", Radius = 14, BorderWidth = 2.5f, BorderColor = SleepArt.BR });
            s.Raw("<g transform=\"translate(8 4) scale(.82)\"><path d=\"M3 18V8 M3 13h18v5 M21 18v-5 M6 13v-2a2 2 0 0 1 2-2h3v4\" fill=\"none\" stroke=\"#8f63ea\" stroke-width=\"2.6\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></g>");
            s.Text(text, 30, (h - UiSvg.LineBox(st)) / 2, st);
            return (s.Markup, w, h);
        }

        // a frame's layers (the hub's) as pieces
        void AddLayers(LayerFrame f)
        {
            foreach (var l in f.List)
            {
                if (!l.Visible || l.Opacity <= 0.001f) continue;
                if (!_layers.TryGetValue(l, out var p)) _layers[l] = p = new ScreenPiece { Id = "slf layer " + l.Name };
                if (l.Picture != null) { p.Picture = l.Picture; p.Svg = null; } else { p.Svg = l.Markup; p.Picture = null; }
                p.W = l.W; p.H = l.H; p.Margin = l.Margin; p.Transform = l.Transform; p.Opacity = l.Opacity;
                _list.Add(p);
            }
        }

        // ================================================================================================================
        // 4. THE LEVELS, THE NIGHT'S CARD, THE GAME, ITS RESULT, HOW TO PLAY
        // ================================================================================================================
        ScreenPiece _lvCard, _card; int _lvFor = -1, _recN; string _cardFor;
        SleepPlay _play; int _level;
        float CardWd => Math.Min(_w - 32, 470); float CardHd => Math.Min(_h - 24, 330);
        float CardXd => (_w - CardWd) / 2; float CardYd => (_h - CardHd) / 2;
        // the levels' grid (5 x 2) inside the levels card, under the difficulty tabs
        (float x, float y, float w, float h) LvBtn(int i)
        {
            float gw = CardWd - 48, bw = (gw - 4 * 10) / 5, bh = 56;
            return (CardXd + 24 + (i % 5) * (bw + 10), CardYd + 100 + (i / 5) * (bh + 14), bw, bh);
        }
        // EASY / MEDIUM / HARD across the card's top
        (float x, float y, float w, float h) TabBtn(int i)
        {
            float tw = (CardWd - 48 - 2 * 10) / 3;
            return (CardXd + 24 + i * (tw + 10), CardYd + 50, tw, 36);
        }
        static readonly string[] DiffLabel = { "EASY", "MEDIUM", "HARD" }, DiffKind = { "green", "gold", "red" };
        // what the picked difficulty does and pays (from SleepRewards, so it follows the numbers)
        static string DiffLine(SleepDiff d)
        {
            int sleep = (int)SleepRewards.EnergyGain(3, d), coins = SleepRewards.NightCoins(3, d);
            string pays = coins > 0 ? "Up to +" + sleep + " sleep for each squishy and " + coins + " coins a night." : "Up to +" + sleep + " sleep for each squishy. No coins on Easy.";
            return (d == SleepDiff.Easy ? "More warning before the door opens. " : d == SleepDiff.Hard ? "Less warning, and Mama Paws comes back more. " : "") + pays + " A star opens the next night.";
        }

        void LevelsPieces()
        {
            _list.Add(_room); _list.Add(_door); _veil.Opacity = 0.5f; _list.Add(_veil);
            _back.Transform = Affine.Translate(12, 8) * Affine.ScaleBy(40 / 62.0, 40 / 62.0); _list.Add(_back);
            if (_lvCard == null) _lvCard = Pc("levels", 14);
            if (_lvFor != _recN)
            {
                _lvFor = _recN;
                var s = new UiSvg(CardWd, CardHd);
                SleepArt.Card(s, 0, 0, CardWd, CardHd - 10);
                SleepArt.Heading(s, "PICK A NIGHT", CardWd / 2, 12, 24);
                for (int i = 0; i < 3; i++)
                {
                    var (x, y, w, h) = TabBtn(i); x -= CardXd; y -= CardYd;
                    SleepArt.Button(s, DiffLabel[i], x, y, w, h, i == (int)Rec.D ? DiffKind[i] : "cream");
                }
                for (int i = 0; i < 10; i++)
                {
                    var (x, y, w, h) = LvBtn(i); x -= CardXd; y -= CardYd;
                    var L = SleepLevels.All[i]; bool open = Rec.Open(i);
                    string[] g = !open ? new[] { "#d9d0c4", "#b5a998" } : L.Tier == "HARD" ? new[] { "#ffb072", "#f47c2c" } : L.Tier == "EXPERT" ? new[] { "#ff9a8f", "#e0533d" } : new[] { "#c9a2ff", "#8f63ea" };
                    string edge = !open ? "#8c7b68" : L.Tier == "HARD" ? "#9a4a12" : L.Tier == "EXPERT" ? "#8a2417" : "#4b2a9c";
                    s.Box(x, y + 5, w, h, new BoxStyle { Background = edge, Radius = 16 });
                    s.Box(x, y, w, h, new BoxStyle { Gradient = g, Radius = 16, BorderWidth = 3, BorderColor = edge });
                    s.Box(x + 3, y + 3, w - 6, h - 6, new BoxStyle { Radius = 13, BorderWidth = 2.5f, BorderColor = "rgba(255,255,255,0.9)" });
                    if (open)
                    {
                        var (n, nw, nh) = SleepArt.Word((i + 1).ToString(CultureInfo.InvariantCulture), 22, "#fff", edge, SleepArt.Display, 0.24f);
                        s.Drawing(SleepArt.Inner(n), x + (w - nw) / 2, y + 4, nw, nh);
                        for (int st = 0; st < 3; st++)
                            s.Raw($"<path transform=\"translate({UiSvg.F(x + w / 2 + (st - 1) * 13)} {UiSvg.F(y + h - 12)}) scale(.5)\" d=\"M0-12l3.7 7.6 8.3 1.2-6 5.9 1.4 8.3L0 7.1l-7.4 3.9 1.4-8.3-6-5.9 8.3-1.2z\" fill=\"{(st < Rec.Stars[i] ? "#ffd23d" : "rgba(255,255,255,0.55)")}\" stroke=\"{edge}\" stroke-width=\"2\"/>");
                    }
                    else s.Raw($"<g transform=\"translate({UiSvg.F(x + w / 2 - 10)} {UiSvg.F(y + h / 2 - 12)})\"><rect x=\"3\" y=\"9\" width=\"14\" height=\"11\" rx=\"2.5\" fill=\"#fff\"/><path d=\"M6 9V6.5a4 4 0 0 1 8 0V9\" fill=\"none\" stroke=\"#fff\" stroke-width=\"2.6\"/></g>");
                }
                var ns = new TextStyle { Font = SleepArt.Body, Size = 12, Color = "#9a6a44" };
                SleepArt.Wrap(s, DiffLine(Rec.D), 28, 242, CardWd - 56, ns, 0.5f);
                _lvCard.Svg = s.Markup; _lvCard.W = CardWd; _lvCard.H = CardHd;
            }
            _lvCard.Transform = Affine.Translate(CardXd, CardYd); _list.Add(_lvCard);
        }

        /// <summary>The night's card (a level, or Blitz: 10) over the room, the squad in bed, before PLAY.</summary>
        void Intro(int level)
        {
            _level = level; _cardFor = null;
            _play = NewPlay();
            var en = new Dictionary<string, double>(); foreach (var k in _pick) en[k] = Energy(k);
            _play.Begin(level, _pick, en, _r.Next(), Rec.D);
            _play.Paused = true; _play.ShowHud = false;
            Go(Page.Intro);
        }
        SleepPlay NewPlay()
        {
            var p = new SleepPlay(_w, _h) { Sound = Sound, Haptic = Haptic, NameOf = NameOf };
            p.Finished = Result;
            return p;
        }

        (float x, float y, float w, float h) CardBtn(int i, int n)
        {
            float bw = (CardWd - 56 - (n - 1) * 12) / n;
            return (CardXd + 28 + i * (bw + 12), CardYd + CardHd - 76, bw, 46);
        }

        void IntroPieces()
        {
            foreach (var p in _play.Frame(_now())) _list.Add(p);
            _veil.Opacity = 0.35f; _list.Add(_veil);
            var L = _play.G.L;   // (the night at its difficulty: its tier pill is the difficulty's)
            if (_card == null) _card = Pc("card", 14);
            if (_cardFor != CardIntro)
            {
                _cardFor = CardIntro;
                var s = new UiSvg(CardWd, CardHd);
                SleepArt.Card(s, 0, 0, CardWd, CardHd - 10);
                string lv = _level >= 10 ? "BLITZ" : "NIGHT " + (_level + 1);
                float pw = SleepArt.TagPillW(lv, 22) + 8 + SleepArt.TagPillW(L.Tier, 22);
                SleepArt.TagPill(s, lv, (CardWd - pw) / 2, 22, "#ff8a3d", 22);
                SleepArt.TagPill(s, L.Tier, (CardWd - pw) / 2 + SleepArt.TagPillW(lv, 22) + 8, 22, SleepArt.TierColor[L.Tier], 22);
                var (nm, nw, nh) = SleepArt.Word(_level >= 10 ? "Sleepover Blitz" : L.Name, 34, "#fff", SleepArt.BR2, SleepArt.Display, 0.3f);
                s.Drawing(SleepArt.Inner(nm), (CardWd - nw) / 2, 54, nw, nh);
                var ts = new TextStyle { Font = SleepArt.Body, Size = 15, Color = SleepArt.INK };
                float y = SleepArt.Wrap(s, L.Tip, 34, 112, CardWd - 68, ts, 0.5f);
                var ns = new TextStyle { Font = SleepArt.Body, Size = 12, Color = "#9a6a44" };
                SleepArt.Wrap(s, _level >= 10 ? "Every second it gets faster. Coins for your score!" : "Hold anywhere to pillow fight, let go to hide.", 34, y + 8, CardWd - 68, ns, 0.5f);
                var b0 = CardBtn(0, 2); var b1 = CardBtn(1, 2);
                SleepArt.Button(s, "BACK", b0.x - CardXd, b0.y - CardYd, b0.w, b0.h, "cream");
                SleepArt.Button(s, "PLAY", b1.x - CardXd, b1.y - CardYd, b1.w, b1.h, _level >= 10 ? "pink" : "gold");
                _card.Svg = s.Markup; _card.W = CardWd; _card.H = CardHd;
            }
            _card.Transform = Affine.Translate(CardXd, CardYd); _list.Add(_card);
        }

        void PlayPieces()
        {
            foreach (var p in _play.Frame(_now())) _list.Add(p);
        }

        int _gain, _coins;
        void Result()
        {
            var G = _play.G; int stars = G.Over == "hearts" ? 0 : G.Stars();
            _play.Paused = true; _play.ShowHud = false; _play.Hold = false;
            if (_play.Blitz)
            {
                int score = G.Score(); _coins = SleepRewards.Coins(score);
                if (score > Rec.Best) Rec.Best = score;
                if (_coins > 0) { Coins?.Invoke(_coins); Snd(SleepSounds.Coins); }
            }
            else
            {
                var stb = Rec.StarsBy[(int)_play.Diff];
                if (stars > stb[_level]) stb[_level] = stars;
                _gain = (int)SleepRewards.EnergyGain(stars, _play.Diff);
                Rested?.Invoke(new List<string>(_pick), _gain);
                _coins = SleepRewards.NightCoins(stars, _play.Diff);
                if (_coins > 0) Coins?.Invoke(_coins);
                for (int i = 0; i < stars; i++) { int j = i; Snd(() => SleepSounds.Star(j)); }
                if (_coins > 0) Snd(SleepSounds.Coins);
            }
            Rec.Pick = new List<string>(_pick); Keep();
            _cardFor = null;
            Go(Page.Result);
        }

        int ResultButtons => _play.Blitz ? 2 : (_play.G.Over != "hearts" && _play.G.Stars() > 0 && _level < 9 ? 3 : 2);

        void ResultPieces()
        {
            foreach (var p in _play.Frame(_now())) _list.Add(p);
            _veil.Opacity = 0.35f; _list.Add(_veil);
            var G = _play.G; bool bz = _play.Blitz; int stars = G.Over == "hearts" ? 0 : G.Stars();
            if (_cardFor != CardResult)
            {
                _cardFor = CardResult;
                var s = new UiSvg(CardWd, CardHd);
                SleepArt.Card(s, 0, 0, CardWd, CardHd - 10);
                string lv = bz ? "BLITZ" : "NIGHT " + (_level + 1), tier = G.L.Tier;
                float pw = SleepArt.TagPillW(lv, 22) + (bz ? 0 : 8 + SleepArt.TagPillW(tier, 22));
                SleepArt.TagPill(s, lv, (CardWd - pw) / 2, 18, "#ff8a3d", 22);
                if (!bz) SleepArt.TagPill(s, tier, (CardWd - pw) / 2 + SleepArt.TagPillW(lv, 22) + 8, 18, SleepArt.TierColor.TryGetValue(tier, out var tc) ? tc : "#e0533d", 22);
                string head = bz ? G.Score().ToString(CultureInfo.InvariantCulture) + " points" : G.Over == "hearts" ? "Grounded!" : stars > 0 ? new[] { "", "Good night!", "Great night!", "Best night ever!" }[stars] : "Too quiet…";
                var (hd, hw, hh) = SleepArt.Word(head, 34, "#fff", SleepArt.BR2, SleepArt.Display, 0.3f);
                s.Drawing(SleepArt.Inner(hd), (CardWd - hw) / 2, 46, hw, hh);
                float y = 46 + hh + 4;
                if (!bz)
                {
                    for (int i = 0; i < 3; i++)
                        s.Raw($"<path transform=\"translate({UiSvg.F(CardWd / 2 + (i - 1) * 46)} {UiSvg.F(y + 18 - (i == 1 ? 6 : 0))}) scale({(i == 1 ? 1.5 : 1.25)})\" d=\"M0-12l3.7 7.6 8.3 1.2-6 5.9 1.4 8.3L0 7.1l-7.4 3.9 1.4-8.3-6-5.9 8.3-1.2z\" fill=\"{(i < stars ? "#ffd23d" : "#e3d6c4")}\" stroke=\"{SleepArt.BR}\" stroke-width=\"2.4\" stroke-linejoin=\"round\"/>");
                    y += 40;
                }
                // what it did for the squad (regular: their sleep) or the purse (Blitz: coins)
                var rs = new TextStyle { Font = SleepArt.Display, Size = 15, Color = bz ? "#c26a0a" : "#3c9a4c" };
                string line = bz ? (_coins > 0 ? "+" + _coins + " coins!  You lasted " + (int)(G.T / 1000) + " s" : "You lasted " + (int)(G.T / 1000) + " s") + "  ·  Best " + Rec.Best
                    : _gain > 0 ? "Your squad slept: +" + _gain + " energy each" + (_coins > 0 ? "  ·  +" + _coins + " coins!" : "") : "";
                if (line.Length > 0) { s.Text(line, 0, y, rs, CardWd, 0.5f); y += 24; }
                // the stats
                string[] lab = { "perfect", "close", "caught", "best" };
                string[] val = { G.St.Perfect.ToString(), G.St.Close.ToString(), G.St.Caught.ToString(), "×" + G.St.Best };
                float sw = (CardWd - 68 - 3 * 8) / 4;
                for (int i = 0; i < 4; i++)
                {
                    float x = 34 + i * (sw + 8);
                    s.Box(x, y, sw, 40, new BoxStyle { Background = "#ffffff", Radius = 12, BorderWidth = 2, BorderColor = "#ecd3a8" });
                    s.Text(val[i], x, y + 2, new TextStyle { Font = SleepArt.Display, Size = 17, Color = "#e0702a" }, sw, 0.5f);
                    s.Text(lab[i], x, y + 23, new TextStyle { Font = SleepArt.Body, Size = 10, Color = SleepArt.INK }, sw, 0.5f);
                }
                int n = ResultButtons;
                string[] labels = bz ? new[] { "MODES", "AGAIN" } : n == 3 ? new[] { "NIGHTS", "AGAIN", "NEXT" } : new[] { "NIGHTS", "AGAIN" };
                for (int i = 0; i < n; i++) { var b = CardBtn(i, n); SleepArt.Button(s, labels[i], b.x - CardXd, b.y - CardYd, b.w, b.h, i == n - 1 && (n == 3 || stars == 0 || bz) ? (bz ? "pink" : "gold") : "cream"); }
                _card.Svg = s.Markup; _card.W = CardWd; _card.H = CardHd;
            }
            _card.Transform = Affine.Translate(CardXd, CardYd); _list.Add(_card);
        }

        Page _rulesFrom = Page.Hub;
        // (which card is drawn: set to null whenever the next one must be drawn again)
        const string CardIntro = "intro", CardResult = "result", CardRules = "rules";
        void RulesPieces()
        {
            _list.Add(_room); _list.Add(_door); _veil.Opacity = 0.5f; _list.Add(_veil);
            if (_cardFor != CardRules)
            {
                _cardFor = CardRules;
                var s = new UiSvg(CardWd, CardHd);
                SleepArt.Card(s, 0, 0, CardWd, CardHd - 10);
                SleepArt.Heading(s, "HOW TO PLAY", CardWd / 2, 14, 26);
                string[] rules =
                {
                    "Hold anywhere: pillow fight! The longer you hold, the bigger your multiplier.",
                    "Let go: everyone dives under the quilt. Be hidden when Mama Paws opens the door.",
                    "Listen for her footsteps. Hide too early and you lose your multiplier; too late and you're caught.",
                    "Sleepy squishies are slower to hide. Nights give them their sleep: the harder, the more (coins too on Medium and Hard). Blitz pays coins.",
                };
                float y = 58;
                var ts = new TextStyle { Font = SleepArt.Body, Size = 13, Color = SleepArt.INK };
                for (int i = 0; i < rules.Length; i++)
                {
                    s.Raw($"<circle cx=\"44\" cy=\"{UiSvg.F(y + 14)}\" r=\"13\" fill=\"#ff8a3d\" stroke=\"#fff\" stroke-width=\"2.5\"/>");
                    s.Text((i + 1).ToString(), 31, y + 14 - UiSvg.LineBox(new TextStyle { Font = SleepArt.Display, Size = 15 }) / 2, new TextStyle { Font = SleepArt.Display, Size = 15, Color = "#fff" }, 26, 0.5f);
                    y = SleepArt.Wrap(s, rules[i], 66, y + 2, CardWd - 96, ts) + 8;
                }
                var b = CardBtn(0, 1); SleepArt.Button(s, "GOT IT!", b.x - CardXd + (b.w - 180) / 2, b.y - CardYd, 180, b.h, "gold");
                _card.Svg = s.Markup; _card.W = CardWd; _card.H = CardHd;
            }
            _card.Transform = Affine.Translate(CardXd, CardYd); _list.Add(_card);
        }

        // ---- IScreenView -------------------------------------------------------------------------------------------------
        public List<ScreenPiece> Pieces()
        {
            _rec ??= Record.Parse(LoadRecord?.Invoke());
            _list.Clear();
            switch (Now)
            {
                case Page.Games: GamesPieces(); break;
                case Page.Pick: PickPieces(); break;
                case Page.Hub: HubPieces(); break;
                case Page.Levels: LevelsPieces(); break;
                case Page.Intro: IntroPieces(); break;
                case Page.Play: PlayPieces(); break;
                case Page.Result: ResultPieces(); break;
                case Page.Rules: RulesPieces(); break;
            }
            AddToast();
            return _list;
        }

        string _press; float _dx, _dy; bool _moved;
        static bool In((float x, float y, float w, float h) b, float x, float y) => x >= b.x && x <= b.x + b.w && y >= b.y && y <= b.y + b.h;

        public void Down(float x, float y)
        {
            _dx = x; _dy = y; _moved = false; _press = null;
            switch (Now)
            {
                case Page.Games:
                    if (OnOrb(x, y)) _press = "back";
                    else if (x >= CardX && x <= CardX + CardW && y >= CardY && y <= CardY + CardH) _press = "card";
                    break;
                case Page.Pick:
                    if (OnOrb(x, y)) _press = "back";
                    else if (In(GoBtn, x, y)) _press = "go";
                    else { var k = TileAt(x, y); _press = k != null ? "tile:" + k : "drag"; _dragging = true; _dragX0 = x; _scroll0 = _scroll; _scrollV = 0; }
                    break;
                case Page.Hub:
                    if (x < 60 && y < 56) { _press = "back"; break; }
                    foreach (var b in _hub.Buttons) if (b.Hit(x, y)) _hubPressed = b;
                    if (_hubPressed != null) _hubPressed.Down();
                    break;
                case Page.Levels:
                    if (x < 60 && y < 56) { _press = "back"; break; }
                    for (int i = 0; i < 10; i++) if (In(LvBtn(i), x, y)) _press = "lv:" + i;
                    for (int i = 0; i < 3; i++) if (In(TabBtn(i), x, y)) _press = "tab:" + i;
                    break;
                case Page.Intro: for (int i = 0; i < 2; i++) if (In(CardBtn(i, 2), x, y)) _press = "btn:" + i; break;
                case Page.Result: { int n = ResultButtons; for (int i = 0; i < n; i++) if (In(CardBtn(i, n), x, y)) _press = "btn:" + i; break; }
                case Page.Rules: _press = "btn:0"; break;
                case Page.Play:
                    var hit = _play.HitTest(x, y);
                    if (hit == "back") _press = "back";
                    else if (hit == "lamp") { if (_play.TapLamp()) Haptic?.Invoke("light"); else _play.Hold = true; }
                    else if (hit == "clock") { if (_play.TapAlarm()) Haptic?.Invoke("light"); else _play.Hold = true; }
                    else _play.Hold = true;
                    break;
            }
        }

        public void Move(float x, float y)
        {
            if (Math.Abs(x - _dx) > 10 || Math.Abs(y - _dy) > 10) _moved = true;
            if (Now == Page.Pick && _dragging && ScrollMax > 0)
            {
                double s = Math.Max(0, Math.Min(ScrollMax, _scroll0 + (_dragX0 - x)));
                _scrollV = s - _scroll; _scroll = s;
            }
        }

        public void Up(float x, float y)
        {
            var pr = _press; _press = null; _dragging = false;
            if (Now == Page.Play) { _play.Hold = false; if (pr == "back" && _play.HitTest(x, y) == "back") { Snd(SleepSounds.Tap); _play = null; Go(_level >= 10 ? Page.Hub : Page.Levels); } return; }
            if (Now == Page.Hub)
            {
                if (_hubPressed != null) { var b = _hubPressed; _hubPressed = null; b.Up(); if (b.Hit(x, y)) b.OnPress?.Invoke(); return; }
                if (pr == "back" && x < 60 && y < 56) { Snd(SleepSounds.Tap); Go(Page.Pick); }
                return;
            }
            if (pr == null) return;
            switch (Now)
            {
                case Page.Games:
                    if (pr == "back" && OnOrb(x, y)) { Snd(SleepSounds.Tap); OnBack?.Invoke(); }
                    else if (pr == "card" && x >= CardX && x <= CardX + CardW && y >= CardY && y <= CardY + CardH)
                    {
                        if (!Unlocked) { Toast(NeedText); Snd(SleepSounds.Safe); }
                        else { Snd(SleepSounds.Tap); Go(Page.Pick); }
                    }
                    break;
                case Page.Pick:
                    if (pr == "back" && OnOrb(x, y)) { Snd(SleepSounds.Tap); Go(Page.Games); }
                    else if (pr == "go" && In(GoBtn, x, y)) { if (_pick.Count == 0) Toast("Pick at least one squishy"); else { Snd(SleepSounds.Tap); Rec.Pick = new List<string>(_pick); Keep(); Go(Page.Hub); } }
                    else if (pr.StartsWith("tile:") && !_moved && TileAt(x, y) == pr.Substring(5)) TapTile(pr.Substring(5));
                    break;
                case Page.Levels:
                    if (pr == "back" && x < 60 && y < 56) { Snd(SleepSounds.Tap); Go(Page.Hub); }
                    else if (pr.StartsWith("tab:")) { int i = pr[4] - '0'; if (In(TabBtn(i), x, y) && i != (int)Rec.D) { Rec.D = (SleepDiff)i; Keep(); Snd(SleepSounds.Tap); Haptic?.Invoke("selection"); } }
                    else if (pr.StartsWith("lv:")) { int i = int.Parse(pr.Substring(3)); if (!In(LvBtn(i), x, y)) break; if (!Rec.Open(i)) { Toast("Get a star on night " + i + " first"); break; } Snd(SleepSounds.Tap); _cardFor = null; Intro(i); }
                    break;
                case Page.Intro:
                    if (pr == "btn:0" && In(CardBtn(0, 2), x, y)) { Snd(SleepSounds.Tap); _play = null; _cardFor = null; Go(_level >= 10 ? Page.Hub : Page.Levels); }
                    else if (pr == "btn:1" && In(CardBtn(1, 2), x, y)) { Snd(SleepSounds.Tap); _play.Paused = false; _play.ShowHud = true; _cardFor = null; Go(Page.Play); }
                    break;
                case Page.Result:
                {
                    int n = ResultButtons;
                    for (int i = 0; i < n; i++)
                    {
                        if (pr != "btn:" + i || !In(CardBtn(i, n), x, y)) continue;
                        Snd(SleepSounds.Tap); _cardFor = null;
                        if (i == 0) { _play = null; Go(_level >= 10 ? Page.Hub : Page.Levels); }
                        else if (i == 1) Intro(_level);
                        else Intro(Math.Min(9, _level + 1));
                    }
                    break;
                }
                case Page.Rules: Snd(SleepSounds.Tap); _cardFor = null; Go(_rulesFrom); break;
            }
        }

        /// <summary>Android's back: one page back (out from the games' page).</summary>
        public void Back()
        {
            switch (Now)
            {
                case Page.Games: OnBack?.Invoke(); break;
                case Page.Pick: Go(Page.Games); break;
                case Page.Hub: Go(Page.Pick); break;
                case Page.Levels: case Page.Rules: _cardFor = null; Go(Page.Hub); break;
                case Page.Intro: case Page.Play: case Page.Result: _play = null; _cardFor = null; Go(_level >= 10 ? Page.Hub : Page.Levels); break;
            }
        }

        // ---- for the tests -------------------------------------------------------------------------------------------------
        public SleepPlay Game => _play;
        public IList<string> Picked => _pick;
        public void TestIntro(int level) => Intro(level);
        public void TestPlay() { _play.Paused = false; _play.ShowHud = true; _cardFor = null; Go(Page.Play); }
        public void TestGo(Page p) => Go(p);
        public void TestDiff(SleepDiff d) { Rec.D = d; Keep(); }
    }
}
