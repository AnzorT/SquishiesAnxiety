// The Dance Club's games page (2026-12-11, the user: the dance club's mini games, each opened by buying its piece): the
// club's CLUB GAMES button (House/View/HouseScreen) opens this over MY HOUSE, as the other rooms' games pages: the wood
// page, "Club Games", the games side by side (Drop the Beat, Dance Machine, Air Hockey; one hidden by config/hiddenGames
// is left out), each a poster card as the Game Park shows its games (2026-12-11, the user: "a simple image that has the
// name with the same text format as the ones in the game park and the image of the game": Games/Shared/PosterCard,
// Resources/Posters/club-<game>, made by tools/unity/game-posters), made smaller to fit three across; a locked game's
// greyed, with a padlock. The whole card is the button: an open game plays (OnPlay), a locked one says what to buy (a
// toast: House/HouseClub.NeedText).
// Pure C# (IScreenView; ClubGamesScreen shows it in Unity, tools/unity/club-page-test draws it off Unity). Sizes in dp.
using System;
using System.Collections.Generic;
using SquishSquad.Games.Shared;
using SquishSquad.Games.Sleep;
using SquishSquad.Screens;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Games.Club
{
    /// <summary>One game on the page.</summary>
    public sealed class ClubCard
    {
        /// <summary>(Name, Where, New: the house's button and the tests; the poster card shows the game's name itself.)</summary>
        public string Game, Name, Where, Need, Poster, PosterLock;
        public bool Open, New;
    }

    public sealed class ClubGamesView : IScreenView
    {
        // ---- the host's ----
        public Action OnBack;
        /// <summary>An open game's card was played.</summary>
        public Action<string> OnPlay;
        public Action<Func<float[]>> Sound;

        const string Body = "Nunito_800ExtraBold", Bold = "Nunito_700Bold";
        readonly float _w, _h, _pu;
        readonly Func<double> _now;
        readonly List<ClubCard> _cards;
        readonly List<ScreenPiece> _list = new List<ScreenPiece>(32);

        public ClubGamesView(float wDp, float hDp, List<ClubCard> cards, Func<double> now)
        {
            _w = wDp; _h = hDp; _now = now; _pu = hDp / 393f;
            Foot = 18 + AdHook.BannerRoom / _pu;
            _cards = cards ?? new List<ClubCard>();
            Build();
        }

        // ---- layout (page units of _pu dp: the page is 393 tall) --------------------------------------------------------
        // the cards: the Game Park's poster cards (Games/Shared/PosterCard, 487 x 286 page units), side by side, made
        // smaller (k) until they all fit across the page with Pad at its sides and Gap between, and in the page under the
        // title (Top) above Foot; in the middle of what's left. Foot keeps the banner ad's room clear too (2026-12-16:
        // AdHook.BannerRoom, the ad at the bottom while the page is up; Pieces asks for it)
        const float Pad = 22, Gap = 14, Top = 62;
        float Foot = 18;
        float _k = 1;
        float Cu => _pu * _k;
        float CardX(int i) { int n = _cards.Count; float all = n * PosterCard.W + Math.Max(0, n - 1) * Gap; return (_w / _pu - all * _k) / 2 * _pu + i * (PosterCard.W + Gap) * Cu; }
        float CardY => (Top + (393 - Top - Foot - PosterCard.H * _k) / 2) * _pu;

        ScreenPiece _wood, _back, _title, _sub, _toast;
        ScreenPiece[] _poster, _lock;
        bool[] _shut;   // (its level isn't reached: dark and boarded up)
        string _toastText; double _toastAt = -1e9;

        void Build()
        {
            _wood = new ScreenPiece { Id = "club wood", Picture = "Yard/page/bg.jpg", W = _w, H = _h, Margin = 0 };
            _back = new ScreenPiece { Id = "club back", Svg = SleepArt.BackOrb, W = 62, H = 66, Margin = 2 };
            _title = new ScreenPiece { Id = "club title", Margin = 6 };
            var (ts, tw, th) = RoyalLettering.Draw("Club Games", 30 * _pu, "gold"); _title.Svg = ts; _title.W = tw; _title.H = th;
            _sub = new ScreenPiece { Id = "club sub", Margin = 4 };
            int open = 0; foreach (var c in _cards) if (c.Open) open++;
            string sub = open + " of " + _cards.Count + " ready · each opens when you buy what it's played on";
            var st = new TextStyle { Font = Bold, Size = 11.5f * _pu, Color = "#5a2e0e" };   // (dark on the light wood)
            var s = new UiSvg(UiSvg.BoxWidth(sub, st) + 4, 18 * _pu); s.Text(sub, 0, (18 * _pu - UiSvg.LineBox(st)) / 2, st);
            _sub.Svg = s.Markup; _sub.W = s.W; _sub.H = s.H;
            _toast = new ScreenPiece { Id = "club toast", Margin = 8 };
            int n = _cards.Count;
            float pw = _w / _pu;
            if (n > 0) _k = Math.Min(1f, Math.Min((pw - 2 * Pad - (n - 1) * Gap) / (n * PosterCard.W), (393 - Top - Foot) / PosterCard.H));
            _poster = new ScreenPiece[n]; _lock = new ScreenPiece[n]; _shut = new bool[n];
            for (int i = 0; i < n; i++)
            {
                var c = _cards[i];
                _poster[i] = PosterCard.Piece("club poster " + c.Game, PictureOf(c), Cu);
                if (!c.Open && !Screens.Unlocks.Open(Screens.Unlocks.ClubLevel(c.Game)))
                {
                    _shut[i] = true;
                    _lock[i] = new ScreenPiece { Id = "club cover " + c.Game, Svg = PosterCard.Cover(Screens.Unlocks.ClubLevel(c.Game)), W = PosterCard.CoverW, H = PosterCard.CoverH, Margin = 0 };
                }
                else if (!c.Open)
                {
                    var (ls, lw, lh) = PosterCard.Padlock(Cu);
                    _lock[i] = new ScreenPiece { Id = "club lock " + c.Game, Svg = ls, W = lw, H = lh, Margin = 2 };
                }
            }
        }

        /// <summary>The card's picture: its poster, or its greyed one while locked.</summary>
        public static string PictureOf(ClubCard c) => c.Open || c.PosterLock == null ? c.Poster : c.PosterLock;

        static Affine Held(bool on, double x, double y, double w, double h) => on ? Affine.Translate(x + w / 2, y + h / 2) * Affine.ScaleBy(0.92, 0.92) * Affine.Translate(-(x + w / 2), -(y + h / 2)) : Affine.Identity;
        float OrbK => 40 * _pu / 62f;
        bool OnOrb(float x, float y) => x >= 10 * _pu && x <= 62 * _pu && y >= 8 * _pu && y <= 62 * _pu;
        int CardAt(float x, float y)
        {
            for (int i = 0; i < _cards.Count; i++) if (PosterCard.In(x, y, CardX(i), CardY, Cu)) return i;
            return -1;
        }

        // ---- IScreenView ------------------------------------------------------------------------------------------------
        public List<ScreenPiece> Pieces()
        {
            _list.Clear();
            AdHook.AskBanner();   // (the banner ad under the cards while the page is up: App/Ads.cs)
            _list.Add(_wood);
            _back.Transform = Held(_press == -2, 16 * _pu, 15 * _pu, 62 * OrbK, 66 * OrbK) * Affine.Translate(16 * _pu, 15 * _pu) * Affine.ScaleBy(OrbK, OrbK); _list.Add(_back);
            _title.Transform = Affine.Translate(64 * _pu, 10 * _pu); _list.Add(_title);
            _sub.Transform = Affine.Translate(64 * _pu + _title.W + 10 * _pu, 26 * _pu); _list.Add(_sub);
            for (int i = 0; i < _cards.Count; i++)
            {
                float x = CardX(i), y = CardY; bool held = _press == i;
                _poster[i].Transform = PosterCard.Place(x, y, Cu, held); _list.Add(_poster[i]);
                if (_lock[i] != null) { _lock[i].Transform = _shut[i] ? PosterCard.CoverAt(x, y, Cu, held) : PosterCard.PadlockAt(x, y, Cu, held); _list.Add(_lock[i]); }
            }
            AddToast();
            return _list;
        }

        int _press = -1;   // (-2: the back orb; 0..: a card)
        public void Down(float x, float y) { _press = OnOrb(x, y) ? -2 : CardAt(x, y); }
        public void Move(float x, float y) { if (_press == -2 && !OnOrb(x, y)) _press = -1; else if (_press >= 0 && CardAt(x, y) != _press) _press = -1; }
        public void Up(float x, float y)
        {
            int pr = _press; _press = -1;
            if (pr == -2 && OnOrb(x, y)) { Sound?.Invoke(SquishSquad.Games.Bath.BathSounds.TapF); OnBack?.Invoke(); return; }
            if (pr < 0 || CardAt(x, y) != pr) return;
            var c = _cards[pr];
            Sound?.Invoke(SquishSquad.Games.Bath.BathSounds.TapF);
            if (c.Open) OnPlay?.Invoke(c.Game);
            else Toast(c.Need);
        }
        /// <summary>Android's back: out of the page.</summary>
        public void Back() => OnBack?.Invoke();

        void Toast(string text) { _toastText = text; _toastAt = _now(); }
        string _toastFor;
        void AddToast()
        {
            double t = _now() - _toastAt;
            if (t > 2400 || _toastText == null) return;
            if (!ReferenceEquals(_toastFor, _toastText))
            {
                _toastFor = _toastText;
                var st = new TextStyle { Font = Body, Size = 13, Color = "#fff6e4" };
                float tw = UiSvg.BoxWidth(_toastText, st) + 36, th = 34;
                var s = new UiSvg(tw, th);
                s.Box(0, 0, tw, th, new BoxStyle { Background = "rgba(30,8,50,0.9)", Radius = th / 2, BorderWidth = 2, BorderColor = "#ffd76a" });
                s.Text(_toastText, 0, (th - UiSvg.LineBox(st)) / 2, st, tw, 0.5f);
                _toast.Svg = s.Markup; _toast.W = tw; _toast.H = th; _toast.Id = "club toast " + _toastText.GetHashCode();
            }
            _toast.Transform = Affine.Translate((_w - _toast.W) / 2, _h - 50 * _pu);
            _toast.Opacity = (float)Math.Min(1, Math.Min(t / 150, (2400 - t) / 300));
            _list.Add(_toast);
        }

        // ---- for the tests ----
        public void TestToast(string s) => Toast(s);
        public (float x, float y) TestCardMiddle(int i) => (CardX(i) + PosterCard.W * Cu / 2, CardY + PosterCard.H * Cu / 2);
    }
}
