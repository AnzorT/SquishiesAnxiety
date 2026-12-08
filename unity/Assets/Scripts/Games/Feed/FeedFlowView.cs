// The kitchen's games (2026-12-08, the user: "when you press the option to play you should have just like in the other
// rooms, a page that shows you the game and then once you click it you choose which characters you want to feed (and
// then that means you need to get rid of the arrows we had at the top of the food meter)"). The kitchen's FEED SQUAD
// button opens this, a screen over MY HOUSE:
//   1. KITCHEN GAMES, the Yard Games' and Bedroom Games' page in the kitchen: the wood page, "Kitchen Games", the game as
//      a wide card (Feed the Squad, its poster a moment of the game itself: Resources/Feed/poster), PLAY;
//   2. WHO'S HUNGRY?: the player's squishies as cards over the kitchen (dimmed), each with its food meter (the house's
//      hunger, 'h': the needs card's Food), the hungriest first; a tap feeds that one;
//   3. the game (FeedView), the one picked in the middle; its back goes to WHO'S HUNGRY? (the next one to feed), that
//      page's back to KITCHEN GAMES, that one's out to the house.
// Pure C# (FeedScreen shows it in Unity, tools/unity/feed-test draws it off Unity). Sizes in dp. Every drawing is made
// once, or again only when what it says changes (OPTIMIZATION.md); a frame only moves them.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SquishSquad.Screens;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Games.Feed
{
    public sealed class FeedFlowView : IScreenView
    {
        public enum Page { Games, Pick, Play }
        public const string GameName = "Feed the Squad";

        // ---- the host's ----
        /// <summary>Out of the kitchen's games (back to the house).</summary>
        public Action OnBack;
        /// <summary>A sound (FeedView's names: tap, pick, no...).</summary>
        public Action<string> Sfx;
        public Func<string, string> NameOf = k => string.IsNullOrEmpty(k) ? k : char.ToUpperInvariant(k[0]) + k.Substring(1);
        /// <summary>A squishy's still picture (a Resources path), or null.</summary>
        public Func<string, string> StillOf = k => "Characters/still/" + k + ".png";
        /// <summary>A squishy's food meter now (0..100: full at 100).</summary>
        public Func<string, double> Hunger = _ => 50;
        /// <summary>While the screen is made behind the kitchen: the game's kitchen drawn under the first page too, so it's
        /// ready when WHO'S HUNGRY? opens on it (the host turns it off once the screen is up).</summary>
        public bool Warm;

        readonly float _w, _h, _pu;
        readonly Func<double> _now;
        readonly List<string> _owned;
        readonly FeedView _game;
        public Page Now { get; private set; } = Page.Games;
        /// <summary>The game (the creature's rig is handed to it by the host).</summary>
        public FeedView Game => _game;
        readonly List<ScreenPiece> _list = new List<ScreenPiece>(128);

        public FeedFlowView(float wDp, float hDp, IList<string> owned, FeedView game, Func<double> now)
        {
            _w = wDp; _h = hDp; _now = now; _pu = hDp / 393f;
            _owned = owned != null && owned.Count > 0 ? new List<string>(owned) : new List<string> { game?.Key ?? "mittens" };
            _game = game;
            if (_game != null) _game.OnBack = () => { Sfx?.Invoke("tap"); Go(Page.Pick); };
            Build();
        }

        /// <summary>Starts on a page (the house opens the games' page; the tests any).</summary>
        public void Open(Page p) => Go(p);

        // ---- shared pieces -----------------------------------------------------------------------------------------------
        ScreenPiece _wood, _veil, _back;
        ScreenPiece Pc(string id, float margin = 4) => new ScreenPiece { Id = "fdf " + id, Margin = margin };
        static void SetSvg(ScreenPiece p, (string svg, float w, float h) d) { p.Svg = d.svg; p.W = d.w; p.H = d.h; }

        void Build()
        {
            _wood = new ScreenPiece { Id = "fdf wood", Picture = "Yard/page/bg.jpg", W = _w, H = _h, Margin = 0 };
            _veil = new ScreenPiece { Id = "fdf veil", Svg = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"8\" height=\"8\"><rect width=\"8\" height=\"8\" fill=\"#2a1408\"/></svg>", W = 8, H = 8, Margin = 0, Transform = Affine.ScaleBy(_w / 8.0, _h / 8.0), Opacity = 0.62f };
            _back = new ScreenPiece { Id = "fdf back", Svg = FeedArt.BackOrb, W = 62, H = 66, Margin = 2 };
        }
        float OrbK => 40 * _pu / 62f;
        Affine OrbAt => Affine.Translate(16 * _pu, 15 * _pu) * Affine.ScaleBy(OrbK, OrbK);
        bool OnOrb(float x, float y) => x >= 10 * _pu && x <= 62 * _pu && y >= 8 * _pu && y <= 62 * _pu;

        // ---- going between pages -----------------------------------------------------------------------------------------
        void Go(Page p)
        {
            var from = Now; Now = p;
            if (p == Page.Pick && from != Page.Pick) PickStart();
            if (p == Page.Games) _hungryN = -1;
        }

        /// <summary>The hardware back: the page before.</summary>
        public void Back()
        {
            switch (Now)
            {
                case Page.Play: if (_game != null && (_game.Busy || _game.Held >= 0)) return; Sfx?.Invoke("tap"); Go(Page.Pick); break;
                case Page.Pick: Sfx?.Invoke("tap"); Go(Page.Games); break;
                default: OnBack?.Invoke(); break;
            }
        }

        // ================================================================================================================
        // 1. KITCHEN GAMES (the Yard Games' page)
        // ================================================================================================================
        ScreenPiece _gTitle, _gSub, _cardBody, _poster, _cardTop;
        int _hungryN = -1, _cardFor = -2;
        // the card (yardpage.json's: 316 x 262 page units, the list's top 70 and padding 26 x 12; the window 294 x 146 at 11)
        float CardX => 26 * _pu; float CardY => 82 * _pu; float CardW => 316 * _pu; float CardH => 262 * _pu;

        void GamesPieces()
        {
            if (Warm && _game != null) _game.SceneInto(_list);   // (under the wood: drawn while the screen is made, unseen)
            _list.Add(_wood);
            _back.Transform = OrbAt; _list.Add(_back);
            if (_gTitle == null)
            {
                _gTitle = Pc("games title", 6); SetSvg(_gTitle, RoyalLettering.Draw("Kitchen Games", 30 * _pu, "gold"));
                _gSub = Pc("games sub", 4);
                const string sub = "1 of 1 ready · pick who to feed";
                var st = new TextStyle { Font = "Nunito_700Bold", Size = 11.5f * _pu, Color = "#ffe6cc" };
                var s = new UiSvg(UiSvg.BoxWidth(sub, st) + 4, 18 * _pu); s.Text(sub, 0, (18 * _pu - UiSvg.LineBox(st)) / 2, st);
                SetSvg(_gSub, (s.Markup, s.W, s.H));
            }
            _gTitle.Transform = Affine.Translate(64 * _pu, 10 * _pu); _list.Add(_gTitle);
            _gSub.Transform = Affine.Translate(64 * _pu + _gTitle.W + 10 * _pu, 26 * _pu); _list.Add(_gSub);
            // the card: its body, the poster, its frame over the poster and its words (its chip: how many are hungry, counted
            // when the page opens)
            if (_hungryN < 0) { _hungryN = 0; foreach (var k in _owned) if (Hunger(k) < HungryAt) _hungryN++; }
            if (_cardBody == null || _cardFor != _hungryN)
            {
                _cardFor = _hungryN;
                _cardBody ??= Pc("card body", 10); _cardTop ??= Pc("card top", 10);
                (_cardBody.Svg, _cardTop.Svg) = CardSvgs(_hungryN);
                _cardBody.W = _cardTop.W = CardW; _cardBody.H = _cardTop.H = CardH;
                _poster ??= new ScreenPiece { Id = "fdf poster", Picture = "Feed/poster", W = 294 * _pu, H = 146 * _pu, Margin = 0 };
            }
            var held = _press == "card" ? Affine.Translate(CardX + CardW / 2, CardY + CardH / 2) * Affine.ScaleBy(0.97, 0.97) * Affine.Translate(-(CardX + CardW / 2), -(CardY + CardH / 2)) : Affine.Identity;
            _cardBody.Transform = held * Affine.Translate(CardX, CardY); _list.Add(_cardBody);
            _poster.Transform = held * Affine.Translate(CardX + 11 * _pu, CardY + 11 * _pu); _list.Add(_poster);
            _cardTop.Transform = held * Affine.Translate(CardX, CardY); _list.Add(_cardTop);
        }

        // the yard card's look (games.js yardCard: .mm-gc.sq-ygc), in the kitchen's warm orange
        (string body, string top) CardSvgs(int hungry)
        {
            float u = _pu, w = 316 * u, h = 262 * u;
            var b = new UiSvg(w, h);
            b.Box(0, 4 * u, w, h - 4 * u, new BoxStyle { Background = "#8a3a12", Radius = 22 * u, Shadows = new[] { new Shadow("rgba(40,16,4,0.45)", 0, 8 * u, 14 * u) } });
            b.Box(0, 0, w, h - 4 * u, new BoxStyle { Gradient = new[] { "#ffc98a", "#ff9f55", "#e0682c" }, Radius = 22 * u, BorderWidth = 3 * u, BorderColor = "#7a3612" });
            var stripes = new StringBuilder();
            for (float x = 14 * u; x < w - 10 * u; x += 13 * u) stripes.Append($"<rect x=\"{UiSvg.F(x)}\" y=\"{UiSvg.F(5 * u)}\" width=\"{UiSvg.F(5 * u)}\" height=\"{UiSvg.F(h - 14 * u)}\" fill=\"#ffffff\" opacity=\".06\"/>");
            b.Raw(stripes.ToString());
            b.Box(4 * u, 4 * u, w - 8 * u, h - 12 * u, new BoxStyle { Radius = 19 * u, BorderWidth = 2.5f * u, BorderColor = "rgba(255,240,210,0.6)" });
            var t = new UiSvg(w, h);
            // the window's frame, its corners over the poster's
            float wx = 11 * u, wy = 11 * u, ww = 294 * u, wh = 146 * u, r = 14 * u;
            t.Raw($"<path d=\"M{UiSvg.F(wx - 2)} {UiSvg.F(wy - 2)}h{UiSvg.F(ww + 4)}v{UiSvg.F(wh + 4)}h{UiSvg.F(-ww - 4)}Z {UiSvg.RRect(wx, wy, ww, wh, new[] { r, r, r, r })}\" fill=\"#ff9f55\" fill-rule=\"evenodd\"/>");
            t.Box(wx - 3 * u, wy - 3 * u, ww + 6 * u, wh + 6 * u, new BoxStyle { Radius = r + 3 * u, BorderWidth = 4.5f * u, BorderColor = "#ffd76a" });
            t.Box(wx - 5 * u, wy - 5 * u, ww + 10 * u, wh + 10 * u, new BoxStyle { Radius = r + 5 * u, BorderWidth = 2 * u, BorderColor = "#5a3216" });
            t.Box(wx, wy, ww, wh, new BoxStyle { Radius = r, BorderWidth = 1.5f * u, BorderColor = "#5a3216" });
            // its name, the chip, where it's played
            var (nm, nw, nh) = RoyalLettering.Draw(GameName, 18 * u, "white");
            t.Drawing(FeedArt.Inner(nm), 10 * u, 162 * u, nw, nh);
            string chip = hungry == 0 ? "All fed" : hungry == 1 ? "1 hungry!" : hungry.ToString(CultureInfo.InvariantCulture) + " hungry!";
            var cs = new TextStyle { Font = FeedArt.Body, Size = 10 * u, Color = "#fff3d6", LetterSpacing = 0.6f * u };
            float cw = UiSvg.BoxWidth(chip, cs) + 18 * u, chh = 18 * u, cx = w - 14 * u - cw, cy = 166 * u;
            t.Box(cx, cy, cw, chh, new BoxStyle { Background = hungry > 0 ? "rgba(160,30,20,0.55)" : "rgba(60,20,0,0.35)", Radius = chh / 2, BorderWidth = 1 * u, BorderColor = "rgba(255,236,170,0.7)" });
            t.Text(chip, cx, cy + (chh - UiSvg.LineBox(cs)) / 2, cs, cw, 0.5f);
            var its = new TextStyle { Font = "Nunito_700Bold", Size = 11 * u, Color = "#fff3e2", LetterSpacing = 0.4f * u };
            t.Text("Kitchen · the foods in your fridge", 16 * u, 190 * u, its);
            FeedArt.Button(t, "PLAY", (w - 196 * u) / 2, 214 * u, 196 * u, 34 * u);
            return (b.Markup, t.Markup);
        }

        // ================================================================================================================
        // 2. WHO'S HUNGRY? (the squad, with their food meters)
        // ================================================================================================================
        const double HungryAt = 30;
        readonly List<string> _order = new List<string>();
        readonly Dictionary<string, ScreenPiece> _tile = new Dictionary<string, ScreenPiece>(), _tileStill = new Dictionary<string, ScreenPiece>();
        readonly Dictionary<string, int> _tileFor = new Dictionary<string, int>();
        ScreenPiece _pTitle, _pSub;
        double _scroll, _scrollV, _dragX0, _scroll0; bool _dragging;
        float TileW => 100 * _pu; float TileH => 132 * _pu; float TileGap => 12 * _pu; float GridTop => 76 * _pu;
        const int Rows = 2;
        float GridW => ((_order.Count + Rows - 1) / Rows) * (TileW + TileGap) - TileGap;
        float GridX0 => Math.Max(22 * _pu, (_w - GridW) / 2);
        double ScrollMax => Math.Max(0, GridW + 44 * _pu - _w);

        void PickStart()
        {
            // the hungriest first (each one's meter read once here, not every frame)
            _order.Clear(); _order.AddRange(_owned);
            var h = new Dictionary<string, double>(); foreach (var k in _order) h[k] = Hunger(k);
            _order.Sort((a, b) => { int c = h[a].CompareTo(h[b]); return c != 0 ? c : string.CompareOrdinal(a, b); });
            foreach (var k in _order) _hNow[k] = h[k];
            _scroll = 0; _scrollV = 0;
        }
        readonly Dictionary<string, double> _hNow = new Dictionary<string, double>();

        void PickPieces()
        {
            if (_game != null) _game.SceneInto(_list);
            _list.Add(_veil);
            _back.Transform = OrbAt; _list.Add(_back);
            if (_pTitle == null)
            {
                _pTitle = Pc("pick title", 6); SetSvg(_pTitle, RoyalLettering.Draw("Who's hungry?", 26 * _pu, "gold"));
                _pSub = Pc("pick sub", 4);
                var st = new TextStyle { Font = "Nunito_700Bold", Size = 11.5f * _pu, Color = "#ffe6cc" };
                const string sub = "Pick one to feed · the hungriest come first";
                var s = new UiSvg(UiSvg.BoxWidth(sub, st) + 4, 18 * _pu); s.Text(sub, 0, (18 * _pu - UiSvg.LineBox(st)) / 2, st);
                SetSvg(_pSub, (s.Markup, s.W, s.H));
            }
            _pTitle.Transform = Affine.Translate(64 * _pu, 12 * _pu); _list.Add(_pTitle);
            _pSub.Transform = Affine.Translate(66 * _pu, 12 * _pu + _pTitle.H); _list.Add(_pSub);
            // the tiles, dragged sideways when they don't fit
            if (!_dragging && Math.Abs(_scrollV) > 0.01) { _scroll = Math.Max(0, Math.Min(ScrollMax, _scroll + _scrollV)); _scrollV *= 0.92; }
            for (int i = 0; i < _order.Count; i++)
            {
                string key = _order[i];
                int col = i / Rows, row = i % Rows;
                float x = (float)(GridX0 + col * (TileW + TileGap) - _scroll), y = GridTop + row * (TileH + TileGap);
                if (x > _w + 10 || x + TileW < -10) continue;
                double hv = _hNow.TryGetValue(key, out var hh) ? hh : 50;
                int tk = (int)Math.Round(hv);
                if (!_tile.TryGetValue(key, out var tp)) { _tile[key] = tp = Pc("tile " + key, 6); _tileStill[key] = new ScreenPiece { Id = "fdf still " + key, Picture = StillOf(key), W = 70 * _pu, H = 63 * _pu, Margin = 0 }; }
                if (!_tileFor.TryGetValue(key, out var was) || was != tk) { _tileFor[key] = tk; SetSvg(tp, TileSvg(key, hv)); }
                var held = _pressTile == key ? Affine.Translate(x + TileW / 2, y + TileH / 2) * Affine.ScaleBy(0.92, 0.92) * Affine.Translate(-(x + TileW / 2), -(y + TileH / 2)) : Affine.Identity;
                tp.Transform = held * Affine.Translate(x, y); _list.Add(tp);
                var still = _tileStill[key];
                if (still.Picture != null) { still.Transform = held * Affine.Translate(x + 15 * _pu, y + 11 * _pu); _list.Add(still); }
            }
        }

        // a squishy's card: cream, its picture, its name, its food meter (the game's pink heart meter's colours)
        (string, float, float) TileSvg(string key, double v)
        {
            float u = _pu, w = TileW, h = TileH;
            var s = new UiSvg(w, h);
            bool hungry = v < HungryAt;
            s.Box(0, 5 * u, w, h - 5 * u, new BoxStyle { Background = FeedArt.BR2, Radius = 16 * u });
            s.Box(0, 0, w, h - 5 * u, new BoxStyle { Gradient = new[] { "#fffaf0", "#f6e3c4" }, Radius = 16 * u, BorderWidth = 2.5f * u, BorderColor = hungry ? "#e0485a" : FeedArt.BR2 });
            s.Box(8 * u, 8 * u, w - 16 * u, 70 * u, new BoxStyle { Gradient = hungry ? new[] { "#ffb59a", "#ff7d6a" } : new[] { "#ffe9cc", "#ffcf9a" }, Radius = 12 * u });
            var ns = new TextStyle { Font = FeedArt.Display, Size = 13 * u, Color = FeedArt.INK };
            s.Text(NameOf(key), 4 * u, 80 * u, ns, w - 8 * u, 0.5f);
            // the meter: a heart, the track, the pink fill
            float mx = 10 * u, my = 99 * u, mw = w - 20 * u, mh = 9 * u;
            s.Box(mx, my, mw, mh, new BoxStyle { Background = "#f1e1cb", Radius = mh / 2, BorderWidth = 1.2f * u, BorderColor = "#d6b994" });
            float fw = (float)(mw * Math.Max(0, Math.Min(100, v)) / 100);
            if (fw > 1) s.Box(mx, my, Math.Max(mh, fw), mh, new BoxStyle { Gradient = new[] { "#ffc2da", "#ff6b9d", "#ff4f8a" }, GradientStops = new[] { 0f, 0.55f, 1f }, Radius = mh / 2 });
            var ls = new TextStyle { Font = FeedArt.Body, Size = 9 * u, Color = hungry ? "#d8402f" : v < 60 ? "#d98a1a" : "#3c9a4c" };
            string word = hungry ? "Starving!" : v < 60 ? "Hungry" : v < 90 ? "Peckish" : "Full";
            s.Text(word + " · " + ((int)Math.Round(v)).ToString(CultureInfo.InvariantCulture) + "%", 4 * u, 109.5f * u, ls, w - 8 * u, 0.5f);
            return (s.Markup, w, h);
        }

        string TileAt(float x, float y)
        {
            for (int i = 0; i < _order.Count; i++)
            {
                int col = i / Rows, row = i % Rows;
                float tx = (float)(GridX0 + col * (TileW + TileGap) - _scroll), ty = GridTop + row * (TileH + TileGap);
                if (x >= tx && x <= tx + TileW && y >= ty && y <= ty + TileH) return _order[i];
            }
            return null;
        }

        void Feed(string key)
        {
            Sfx?.Invoke("pick");
            _game?.Feed(key);
            Go(Page.Play);
        }

        // ================================================================================================================
        // the frame, the touches
        // ================================================================================================================
        public List<ScreenPiece> Pieces()
        {
            if (Now == Page.Play && _game != null) return _game.Pieces();
            _list.Clear();
            if (Now == Page.Games) GamesPieces(); else PickPieces();
            return _list;
        }

        string _press, _pressTile; float _dx, _dy; bool _moved;   // (_pressTile: the card held, without a string made each frame)

        public void Down(float x, float y)
        {
            if (Now == Page.Play) { _game?.Down(x, y); return; }
            _dx = x; _dy = y; _moved = false; _press = null; _pressTile = null;
            if (Now == Page.Games)
            {
                if (OnOrb(x, y)) _press = "back";
                else if (x >= CardX && x <= CardX + CardW && y >= CardY && y <= CardY + CardH) _press = "card";
            }
            else
            {
                if (OnOrb(x, y)) _press = "back";
                else { var k = TileAt(x, y); _press = k != null ? "tile:" + k : "drag"; _pressTile = k; _dragging = true; _dragX0 = x; _scroll0 = _scroll; _scrollV = 0; }
            }
        }

        public void Move(float x, float y)
        {
            if (Now == Page.Play) { _game?.Move(x, y); return; }
            if (Math.Abs(x - _dx) > 10 || Math.Abs(y - _dy) > 10) { _moved = true; _pressTile = null; }   // (a drag: the card isn't held)
            if (Now == Page.Pick && _dragging && ScrollMax > 0)
            {
                double s = Math.Max(0, Math.Min(ScrollMax, _scroll0 + (_dragX0 - x)));
                _scrollV = s - _scroll; _scroll = s;
            }
        }

        public void Up(float x, float y)
        {
            if (Now == Page.Play) { _game?.Up(x, y); return; }
            var pr = _press; _press = null; _pressTile = null; _dragging = false;
            if (pr == null) return;
            if (Now == Page.Games)
            {
                if (pr == "back" && OnOrb(x, y)) { Sfx?.Invoke("tap"); OnBack?.Invoke(); }
                else if (pr == "card" && x >= CardX && x <= CardX + CardW && y >= CardY && y <= CardY + CardH) { Sfx?.Invoke("tap"); Go(Page.Pick); }
                return;
            }
            if (pr == "back" && OnOrb(x, y)) { Sfx?.Invoke("tap"); Go(Page.Games); }
            else if (pr.StartsWith("tile:", StringComparison.Ordinal) && !_moved && TileAt(x, y) == pr.Substring(5)) Feed(pr.Substring(5));
        }
    }
}
