// The kitchen's games (2026-12-08, the user: "when you press the option to play you should have just like in the other
// rooms, a page that shows you the game and then once you click it you choose which characters you want to feed (and
// then that means you need to get rid of the arrows we had at the top of the food meter)"). The kitchen's FEED SQUAD
// button opens this, a screen over MY HOUSE:
//   1. KITCHEN GAMES, the Yard Games' and Bedroom Games' page in the kitchen: the wood page, "Kitchen Games", the game as
//      its poster card (2026-12-11: the Game Park's look, a moment of the game with its name in the park's lettering,
//      the whole card the button: Games/Shared/PosterCard, Resources/Posters/feed);
//   2. WHO'S HUNGRY?: the player's squishies as cards over the kitchen (dimmed), each with its food meter (the house's
//      hunger, 'h': the needs card's Food), the hungriest first; a tap feeds that one;
//   3. the game (FeedView), the one picked in the middle; its back goes to WHO'S HUNGRY? (the next one to feed), that
//      page's back to KITCHEN GAMES, that one's out to the house.
//   (2026-12-16, the user: "for the games that need it, make pictures, less text") HOW TO PLAY as pictures (FeedHowTo,
//   Games/Shared/HowToOverlay): the "?" orb at the top right of WHO'S HUNGRY? and of the game, and by itself the first
//   time the game opens on this device (not while the first-run tutorial is on); it takes the touches and the back while
//   it's up, and its pieces go on top.
// Pure C# (FeedScreen shows it in Unity, tools/unity/feed-test draws it off Unity). Sizes in dp. Every drawing is made
// once, or again only when what it says changes (OPTIMIZATION.md); a frame only moves them.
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
        /// <summary>HOW TO PLAY doesn't open by itself now (the first-run tutorial is on: it shows the game its own way).</summary>
        public Func<bool> NoHowTo;

        readonly float _w, _h, _pu;
        readonly Func<double> _now;
        readonly List<string> _owned;
        readonly FeedView _game;
        public Page Now { get; private set; } = Page.Games;
        /// <summary>The game (the creature's rig is handed to it by the host).</summary>
        public FeedView Game => _game;
        readonly List<ScreenPiece> _list = new List<ScreenPiece>(128);
        readonly HowToOverlay _howTo;
        /// <summary>HOW TO PLAY (its card while it's up: the tests).</summary>
        public HowToOverlay HowTo => _howTo;

        public FeedFlowView(float wDp, float hDp, IList<string> owned, FeedView game, Func<double> now)
        {
            _w = wDp; _h = hDp; _now = now; _pu = hDp / 393f;
            _owned = owned != null && owned.Count > 0 ? new List<string>(owned) : new List<string> { game?.Key ?? "mittens" };
            _game = game;
            if (_game != null) _game.OnBack = () => { Sfx?.Invoke("tap"); Go(Page.Pick); };
            _howTo = new HowToOverlay("feed", wDp, hDp, FeedHowTo.Pages);
            Build();
        }

        /// <summary>Starts on a page (the house opens the games' page; the tests any).</summary>
        public void Open(Page p) => Go(p);

        // ---- shared pieces -----------------------------------------------------------------------------------------------
        ScreenPiece _wood, _veil, _back, _help;
        ScreenPiece Pc(string id, float margin = 4) => new ScreenPiece { Id = "fdf " + id, Margin = margin };
        static void SetSvg(ScreenPiece p, (string svg, float w, float h) d) { p.Svg = d.svg; p.W = d.w; p.H = d.h; }

        void Build()
        {
            _wood = new ScreenPiece { Id = "fdf wood", Picture = "Yard/page/bg.jpg", W = _w, H = _h, Margin = 0 };
            _veil = new ScreenPiece { Id = "fdf veil", Svg = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"8\" height=\"8\"><rect width=\"8\" height=\"8\" fill=\"#2a1408\"/></svg>", W = 8, H = 8, Margin = 0, Transform = Affine.ScaleBy(_w / 8.0, _h / 8.0), Opacity = 0.62f };
            _back = new ScreenPiece { Id = "fdf back", Svg = FeedArt.BackOrb, W = 62, H = 66, Margin = 2 };
            _help = new ScreenPiece { Id = "fdf help", Svg = HowToOverlay.HelpOrb, W = 62, H = 66, Margin = 2 };
        }
        float OrbK => 40 * _pu / 62f;
        Affine OrbAt => Affine.Translate(16 * _pu, 15 * _pu) * Affine.ScaleBy(OrbK, OrbK);
        bool OnOrb(float x, float y) => x >= 10 * _pu && x <= 62 * _pu && y >= 8 * _pu && y <= 62 * _pu;
        // the "?" orb: WHO'S HUNGRY?'s at the top right, the back orb's size; the game's the size of its back button (44 dp
        // at 14, 12), in the other corner (clear of the meter and the plates)
        float HelpS => Now == Page.Play ? 44 : 40 * _pu;
        float HelpX => Now == Page.Play ? _w - 14 - 44 : _w - 16 * _pu - 40 * _pu;
        float HelpY => Now == Page.Play ? 12 : 15 * _pu;
        bool OnHelp(float x, float y) => x >= HelpX - 6 && x <= HelpX + HelpS + 6 && y >= HelpY - 6 && y <= HelpY + HelpS + 6;
        void AddHelp(List<ScreenPiece> l)
        {
            double k = HelpS / 62f, c = HelpS / 2, held = _press == "help" ? 0.92 : 1;
            _help.Transform = Affine.Translate(HelpX + c, HelpY + c) * Affine.ScaleBy(held, held) * Affine.Translate(-c, -c) * Affine.ScaleBy(k, k);
            l.Add(_help);
        }

        /// <summary>Opens HOW TO PLAY (the "?" orb's; the tests).</summary>
        public void ShowHowTo()
        {
            _scrollV = 0; _dragging = false; _press = null; _pressTile = null;
            _howTo.Show();
        }

        // ---- going between pages -----------------------------------------------------------------------------------------
        void Go(Page p)
        {
            var from = Now; Now = p;
            if (p == Page.Pick && from != Page.Pick) PickStart();
            // the first time the game opens on this device: HOW TO PLAY over it (once the tutorial's done)
            if (p == Page.Play && from != Page.Play && NoHowTo?.Invoke() != true) _howTo.FirstTime();
        }

        /// <summary>The hardware back: the page before.</summary>
        public void Back()
        {
            if (_howTo.Open) { Sfx?.Invoke("tap"); _howTo.Close(); return; }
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
        ScreenPiece _gTitle, _gSub, _poster;
        // the card: the game's poster, as the Game Park shows its games (Games/Shared/PosterCard: 487 x 286 page units; the
        // list's top 70 and padding 26 x 12, as the Yard Games page)
        float CardX => 26 * _pu; float CardY => 82 * _pu;
        bool OnCard(float x, float y) => PosterCard.In(x, y, CardX, CardY, _pu);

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
            _poster ??= PosterCard.Piece("fdf poster", Poster, _pu);
            _poster.Transform = PosterCard.Place(CardX, CardY, _pu, _press == "card"); _list.Add(_poster);
        }
        /// <summary>The game's poster (Resources/Posters/feed.png.bytes: FeedScreen decodes it ahead).</summary>
        public static readonly string Poster = PosterCard.Picture("feed");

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

        /// <summary>Where a thing is (dp: x, y, w, h), for the first-run tutorial: "card" (KITCHEN GAMES' poster),
        /// "tile:&lt;key&gt;" (WHO'S HUNGRY?'s), or on the game's page "plate:&lt;food&gt;" and "body" (FeedView's); null: not on
        /// this page.</summary>
        public (float x, float y, float w, float h)? BoxOf(string what)
        {
            if (what == "card") return Now == Page.Games ? (CardX, CardY, PosterCard.W * _pu, PosterCard.H * _pu) : ((float, float, float, float)?)null;
            if (what.StartsWith("tile:"))
            {
                if (Now != Page.Pick) return null;
                int i = _order.IndexOf(what.Substring(5)); if (i < 0) return null;
                int col = i / Rows, row = i % Rows;
                return ((float)(GridX0 + col * (TileW + TileGap) - _scroll), GridTop + row * (TileH + TileGap), TileW, TileH);
            }
            if (Now != Page.Play || _game == null) return null;
            if (what == "body") return _game.BodyBox();
            if (what.StartsWith("plate:")) { var food = what.Substring(6); _game.Bring(food); return _game.PlateBox(food); }   // (turned into view: the box follows the platter)
            return null;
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
            List<ScreenPiece> l;
            if (Now == Page.Play && _game != null) l = _game.Pieces();   // (the game's own list, made again each frame)
            else
            {
                l = _list; _list.Clear();
                if (Now == Page.Games) GamesPieces(); else PickPieces();
            }
            if (Now != Page.Games) AddHelp(l);
            _howTo.AddPieces(l);   // (on top of everything)
            return l;
        }

        string _press, _pressTile; float _dx, _dy; bool _moved;   // (_pressTile: the card held, without a string made each frame)

        public void Down(float x, float y)
        {
            if (_howTo.Down(x, y)) return;
            // the "?" (in the game: not while a food is in the hand or a meal is under way)
            if (Now != Page.Games && OnHelp(x, y) && (Now != Page.Play || _game == null || (!_game.Busy && _game.Held < 0))) { _press = "help"; _dx = x; _dy = y; return; }
            if (Now == Page.Play) { _game?.Down(x, y); return; }
            _dx = x; _dy = y; _moved = false; _press = null; _pressTile = null;
            if (Now == Page.Games)
            {
                if (OnOrb(x, y)) _press = "back";
                else if (OnCard(x, y)) _press = "card";
            }
            else
            {
                if (OnOrb(x, y)) _press = "back";
                else { var k = TileAt(x, y); _press = k != null ? "tile:" + k : "drag"; _pressTile = k; _dragging = true; _dragX0 = x; _scroll0 = _scroll; _scrollV = 0; }
            }
        }

        public void Move(float x, float y)
        {
            if (_howTo.Move(x, y) || _press == "help") return;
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
            if (_howTo.Up(x, y)) return;
            if (_press == "help")
            {
                _press = null;
                if (OnHelp(x, y)) { Sfx?.Invoke("tap"); ShowHowTo(); }
                return;
            }
            if (Now == Page.Play) { _game?.Up(x, y); return; }
            var pr = _press; _press = null; _pressTile = null; _dragging = false;
            if (pr == null) return;
            if (Now == Page.Games)
            {
                if (pr == "back" && OnOrb(x, y)) { Sfx?.Invoke("tap"); OnBack?.Invoke(); }
                else if (pr == "card" && OnCard(x, y)) { Sfx?.Invoke("tap"); Go(Page.Pick); }
                return;
            }
            if (pr == "back" && OnOrb(x, y)) { Sfx?.Invoke("tap"); Go(Page.Games); }
            else if (pr.StartsWith("tile:", StringComparison.Ordinal) && !_moved && TileAt(x, y) == pr.Substring(5)) Feed(pr.Substring(5));
        }
    }
}
