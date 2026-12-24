// The bathroom's games (2026-12-08: the owner's approved sketch prototypes/bubble-scrub, in the Sleepover's frame): the
// bathroom's BATHROOM GAMES button (where the bedroom has BEDROOM GAMES and the kitchen FEED SQUAD) opens this, a screen
// over MY HOUSE:
//   1. BATHROOM GAMES, the Yard Games' page in the bathroom: the wood page, "Bathroom Games", the games as poster cards
//      (one for now: Bubble Scrub, its poster the game's own moment with its name in the Game Park's lettering, the whole
//      card the button: Games/Shared/PosterCard, 2026-12-11), open from the start (every bathroom has its tub);
//   2. WHO NEEDS A BATH? (the sketch's first card, over the room moved aside): the squad as tiles, each with its clean
//      meter (the house's 'c') and its dirt; the dirty ones picked for you (the sketch's rule), up to five; when fewer
//      than three need a bath, the ones bathed longest ago come back from play muddy (the sketch's muddyUp); BATH TIME;
//   3. the game (BathPlay: as many in the tub as it holds (1..6, the tub owned), the rest on the mat, each picked, scrubbed and shampooed for you, rinsed by you and off to the towel);
//   4. "All clean!": each one's meter from where it was to where it is now; DONE back to the squad.
// HOW TO PLAY (2026-12-16, the user: "make pictures, less text"): BathHowTo's pictures over the page (Games/Shared/
// HowToOverlay), from the "?" orb under the back orb on WHO NEEDS A BATH? and in the game, and by itself the first time
// WHO NEEDS A BATH? opens on this device (not while the first-run tutorial runs: it would cover what that points at).
// While it's up over the game, the game's clock stops (the water doesn't cool, nothing moves on).
// Pure C# (IScreenView; BathScreen shows it in Unity, tools/unity/bath-test draws it off Unity). Sizes in dp.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SquishSquad.Games.Sleep;
using SquishSquad.Screens;
using SquishSquad.Games.Shared;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Games.Bath
{
    public sealed class BathFlowView : IScreenView
    {
        public enum Page { Games, Pick, Play, Result }

        // ---- the host's ----
        /// <summary>Out of the bathroom's games (back to the house).</summary>
        public Action OnBack;
        public Action<Func<float[]>> Sound;
        public Action<string> Haptic;
        /// <summary>A squishy's clean meter now (the house's 'c', 0..100), and setting it (bathed, a bath left midway, back
        /// from play muddy).</summary>
        public Func<string, double> Clean = _ => 50;
        public Action<string, double> SetClean;
        public Func<string, string> NameOf = k => string.IsNullOrEmpty(k) ? k : char.ToUpperInvariant(k[0]) + k.Substring(1);
        /// <summary>A squishy's still picture (a Resources path) and its size in px (its tile keeps its shape).</summary>
        public Func<string, string> StillOf = k => "Characters/still/" + k + ".png";
        public Func<string, (int w, int h)> StillSize = _ => (300, 330);
        /// <summary>The record as kept on the device (bubblescrub.v1), and keeping it.</summary>
        public Func<string> LoadRecord = () => null;
        public Action<string> SaveRecord;
        /// <summary>A bath over (its record kept): how many squishies it had. The achievements count it (BathScreen).</summary>
        public Action<int> Bathed;
        /// <summary>The bathroom's renovation tier (1-5): its room and its tub.</summary>
        public int Tier { get => _play.Tier; set => _play.Tier = value; }
        /// <summary>The tub (1..6: the best Primary Tub owned): how many a bath takes and the tub drawn.</summary>
        public int Tub { get => _play.Tub; set => _play.Tub = value; }
        /// <summary>The next tub up, what it costs, how many it holds (null at the biggest).</summary>
        public string MoreText;
        /// <summary>HOW TO PLAY mustn't open by itself now (the host's: the first-run tutorial is running).</summary>
        public Func<bool> NoHelpYet;
        string InTub => _play.Cap == 1 ? "one in the tub at a time" : (_play.Cap == 2 ? "two" : _play.Cap == 3 ? "three" : _play.Cap == 4 ? "four" : _play.Cap == 5 ? "five" : "six") + " in the tub at a time";

        readonly float _w, _h, _pu;
        readonly double _k, _ox, _oy, _kh;
        readonly Func<double> _now;
        readonly List<string> _owned;
        readonly BathPlay _play;
        readonly HowToOverlay _help;
        public Page Now { get; private set; } = Page.Games;
        readonly List<ScreenPiece> _list = new List<ScreenPiece>(256);

        public BathFlowView(float wDp, float hDp, IList<string> owned, Func<double> now)
        {
            _w = wDp; _h = hDp; _now = now; _pu = hDp / 393f;
            _k = Math.Max(wDp / BathArt.StageW, hDp / BathArt.StageH);
            _ox = (wDp - BathArt.StageW * _k) / 2; _oy = (hDp - BathArt.StageH * _k) / 2;
            _kh = Math.Min(wDp / BathArt.StageW, hDp / BathArt.StageH);
            _owned = owned != null && owned.Count > 0 ? new List<string>(owned) : new List<string> { "mittens", "nibbles", "biscuit", "duchess", "bao" };
            _play = new BathPlay(wDp, hDp)
            {
                Sound = s => Sound?.Invoke(s), Haptic = h => Haptic?.Invoke(h), NameOf = k => NameOf(k),
                SetMeter = (k, v) => SetClean?.Invoke(k, Math.Round(v * 1000) / 10),
                Keep = Keep, Finished = OnFinished,
            };
            _help = new HowToOverlay("bath", wDp, hDp, () => BathHowTo.Pages(_play.Cap));
            Build();
        }

        /// <summary>Starts on a page (the house opens the games' page; the tests any).</summary>
        public void Open(Page p) { LoadRec(); Go(p); }

        /// <summary>The game (the host reads its squishies' points after the rig's step: ReadPoints).</summary>
        public BathPlay Play => _play;

        // ---- the record (the device's: bubblescrub.v1) ----------------------------------------------------------------
        // w: when each was last bathed (key:ms, the muddy ones come from the longest ago); s: the tips seen; n: baths done
        bool _recLoaded; int _baths;
        void LoadRec()
        {
            if (_recLoaded) return;
            _recLoaded = true;
            var s = LoadRecord?.Invoke();
            if (string.IsNullOrEmpty(s)) return;
            foreach (var part in s.Split(';'))
            {
                int i = part.IndexOf('='); if (i < 0) continue;
                string k = part.Substring(0, i), v = part.Substring(i + 1);
                if (k == "n") int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out _baths);
                else if (k == "s") { foreach (var t in v.Split(',')) if (t.Length > 0) _play.Seen.Add(t); }
                else if (k == "w")
                    foreach (var e in v.Split(','))
                    {
                        int j = e.IndexOf(':');
                        if (j > 0 && double.TryParse(e.Substring(j + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out var ms)) _play.Washed[e.Substring(0, j)] = ms;
                    }
            }
        }
        void Keep()
        {
            var sb = new StringBuilder("n=").Append(_baths.ToString(CultureInfo.InvariantCulture)).Append(";s=").Append(string.Join(",", _play.Seen)).Append(";w=");
            bool first = true;
            foreach (var kv in _play.Washed)
            {
                if (!first) sb.Append(','); first = false;
                sb.Append(kv.Key).Append(':').Append(Math.Round(kv.Value).ToString(CultureInfo.InvariantCulture));
            }
            SaveRecord?.Invoke(sb.ToString());
        }

        // ---- shared pieces ------------------------------------------------------------------------------------------------
        ScreenPiece _wood, _veil, _back, _helpOrb, _toast, _title;
        string _toastText; double _toastAt = -1e9;
        ScreenPiece Pc(string id, float margin = 4) => new ScreenPiece { Id = "bsf " + id, Margin = margin };
        static void SetSvg(ScreenPiece p, (string svg, float w, float h) d) { p.Svg = d.svg; p.W = d.w; p.H = d.h; }

        void Build()
        {
            _wood = new ScreenPiece { Id = "bsf wood", Picture = "Yard/page/bg.jpg", W = _w, H = _h, Margin = 0 };
            // the sketch's veil: the room clear on the left, darkening under the card on the right (stage px, fixed)
            var v = new UiSvg(117, 54);
            v.Def("<linearGradient id=\"bv\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\".38\" stop-color=\"#10302e\" stop-opacity=\"0\"/><stop offset=\".6\" stop-color=\"#1d4a46\" stop-opacity=\".8\"/><stop offset=\"1\" stop-color=\"#163a37\"/></linearGradient>");
            v.Raw("<rect x=\"0\" y=\"0\" width=\"117\" height=\"54\" fill=\"url(#bv)\"/>");
            _veil = new ScreenPiece { Id = "bsf veil", Svg = v.Markup, W = 117, H = 54, Margin = 0, Transform = Affine.Translate(_ox, _oy) * Affine.ScaleBy(10 * _k, 10 * _k) };
            _back = new ScreenPiece { Id = "bsf back", Svg = SleepArt.BackOrb, W = 62, H = 66, Margin = 2 };
            _helpOrb = new ScreenPiece { Id = "bsf help", Svg = HowToOverlay.HelpOrb, W = 62, H = 66, Margin = 2 };
            _toast = Pc("toast", 8);
            _title = Pc("title", 8); SetSvg(_title, BathArt.Title((float)_kh));
        }
        // stage px of the screen's edges (the sketch's stage fitted inside the screen, anchored to the nearest edges)
        double L(double x) => x * _kh;
        double R(double x) => _w - (BathArt.StageW - x) * _kh;
        double T(double y) => (_h - BathArt.StageH * _kh) / 2 + y * _kh;
        // a press held: 92 % about its middle
        static Affine Held(bool on, double x, double y, double w, double h) => on ? Affine.Translate(x + w / 2, y + h / 2) * Affine.ScaleBy(0.92, 0.92) * Affine.Translate(-(x + w / 2), -(y + h / 2)) : Affine.Identity;

        // the back orb over the room (the sketch's: 19, 17), and on the wood page (as the Sleepover's)
        bool OnRoomOrb(float x, float y) => x <= L(19 + 62 + 8) && y <= T(17 + 66 + 8) && y >= T(17 - 12);
        void RoomOrb()
        {
            double x = L(19), y = T(17), s = _kh;
            _back.Transform = Held(_press == "back", x, y, 62 * s, 66 * s) * Affine.Translate(x, y) * Affine.ScaleBy(s, s); _back.Opacity = 1; _list.Add(_back);
        }
        // HOW TO PLAY's "?" under the back orb (stage px 19, 93), over the room and in the game (the game's HUD is anchored
        // to the screen's top: its back orb at 19 x kh, 17 x kh)
        const double HelpX = 19, HelpY = 93;
        (double x, double y) HelpAt => Now == Page.Play ? (HelpX * _kh, HelpY * _kh) : (L(HelpX), T(HelpY));
        bool HelpShown => Now == Page.Pick || (Now == Page.Play && _play.ShowHud);
        bool OnHelpOrb(float x, float y)
        {
            if (!HelpShown) return false;
            var (hx, hy) = HelpAt;
            return x <= hx + (62 + 8) * _kh && y >= hy - 2 * _kh && y <= hy + (66 + 8) * _kh;
        }
        void HelpOrb()
        {
            if (!HelpShown) return;
            var (x, y) = HelpAt; double s = _kh;
            _helpOrb.Transform = Held(_press == "help", x, y, 62 * s, 66 * s) * Affine.Translate(x, y) * Affine.ScaleBy(s, s); _list.Add(_helpOrb);
        }
        // the game's clock: stopped while HOW TO PLAY is up over the game (what it's been up for taken off)
        double _heldAt = -1, _heldFor;
        double PlayNow()
        {
            double n = _now();
            if (_help.Open && Now == Page.Play) { if (_heldAt < 0) _heldAt = n; return _heldAt - _heldFor; }
            if (_heldAt >= 0) { _heldFor += n - _heldAt; _heldAt = -1; }
            return n - _heldFor;
        }
        float OrbK => 40 * _pu / 62f;
        bool OnOrb(float x, float y) => x >= 10 * _pu && x <= 62 * _pu && y >= 8 * _pu && y <= 62 * _pu;

        void Toast(string text) { _toastText = text; _toastAt = _now(); }
        void AddToast()
        {
            double t = _now() - _toastAt;
            if (t > 2400 || _toastText == null) return;
            if (!ReferenceEquals(_toastIdFor, _toastText)) { _toastIdFor = _toastText; _toastId = "bsf toast " + _toastText.GetHashCode(); }
            string id = _toastId;   // (made once a toast: the frame builds no strings)
            if (_toast.Id != id)
            {
                var st = new TextStyle { Font = BathArt.Body, Size = 13, Color = "#fff6e4" };
                float tw = UiSvg.BoxWidth(_toastText, st) + 36, th = 34;
                var s = new UiSvg(tw, th);
                s.Box(0, 0, tw, th, new BoxStyle { Background = "rgba(40,16,4,0.88)", Radius = th / 2, BorderWidth = 2, BorderColor = "#ffd76a" });
                s.Text(_toastText, 0, (th - UiSvg.LineBox(st)) / 2, st, tw, 0.5f);
                _toast.Svg = s.Markup; _toast.W = tw; _toast.H = th; _toast.Id = id;
            }
            _toast.Transform = Affine.Translate((_w - _toast.W) / 2, _h - 58 * _pu);
            _toast.Opacity = (float)Math.Min(1, Math.Min(t / 150, (2400 - t) / 300));
            _list.Add(_toast);
        }

        void Snd(Func<float[]> s) => Sound?.Invoke(s);

        // ---- going between pages ----------------------------------------------------------------------------------------
        void Go(Page p)
        {
            Now = p;
            if (p == Page.Pick)
            {
                PickStart();
                // (HOW TO PLAY by itself, the first time on this device)
                if (NoHelpYet == null || !NoHelpYet()) _help.FirstTime();
            }
        }

        // ================================================================================================================
        // 1. BATHROOM GAMES (the Yard Games' page)
        // ================================================================================================================
        ScreenPiece _gTitle, _gSub, _poster;
        // the card: the game's poster, as the Game Park shows its games (Games/Shared/PosterCard: 487 x 286 page units; the
        // list's top 70 and padding 26 x 12, as the Yard Games page), the whole card the button
        float CardX => 26 * _pu; float CardY => 82 * _pu;
        /// <summary>The game's poster (Resources/Posters/bath.png.bytes: BathScreen decodes it ahead).</summary>
        public static readonly string Poster = PosterCard.Picture("bath");

        void GamesPieces()
        {
            _list.Add(_wood);
            _back.Transform = Held(_press == "back", 16 * _pu, 15 * _pu, 62 * OrbK, 66 * OrbK) * Affine.Translate(16 * _pu, 15 * _pu) * Affine.ScaleBy(OrbK, OrbK); _back.Opacity = 1; _list.Add(_back);
            if (_gTitle == null)
            {
                _gTitle = Pc("games title", 6); SetSvg(_gTitle, RoyalLettering.Draw("Bathroom Games", 30 * _pu, "gold"));
                _gSub = Pc("games sub", 4);
                var st = new TextStyle { Font = "Nunito_700Bold", Size = 11.5f * _pu, Color = "#e4f6ff" };
                string sub = "1 of 1 ready · " + InTub;
                var s = new UiSvg(UiSvg.BoxWidth(sub, st) + 4, 18 * _pu); s.Text(sub, 0, (18 * _pu - UiSvg.LineBox(st)) / 2, st);
                SetSvg(_gSub, (s.Markup, s.W, s.H));
            }
            _gTitle.Transform = Affine.Translate(64 * _pu, 10 * _pu); _list.Add(_gTitle);
            _gSub.Transform = Affine.Translate(64 * _pu + _gTitle.W + 10 * _pu, 26 * _pu); _list.Add(_gSub);
            _poster = _poster ?? PosterCard.Piece("bsf poster", Poster, _pu);
            _poster.Transform = PosterCard.Place(CardX, CardY, _pu, _press == "card"); _list.Add(_poster);
        }
        bool OnCard(float x, float y) => PosterCard.In(x, y, CardX, CardY, _pu);

        // ================================================================================================================
        // 2. WHO NEEDS A BATH? (the sketch's first card: the room aside, the squad's tiles, BATH TIME)
        // ================================================================================================================
        // the card (stage px: page.html .card at 574, 24, 572 x 492, padding 24 34 22, its 5px edge), anchored right
        double CX => R(574); double CY => T(24); double CW => 572 * _kh; double CH => 492 * _kh;
        // the tiles: five across (gap 8), 145 high, from 138 to the button (401) less 14
        const double GridTop = 138, GridBottom = 387, TileGap = 8, TileH = 145;
        double TileW => (494 - 4 * TileGap) / 5;
        double ScrollMax => Math.Max(0, (Rows * (TileH + TileGap) - TileGap - (GridBottom - GridTop)) * _kh);
        int Rows => (_owned.Count + 4) / 5;
        ScreenPiece _pCard, _pBtn;
        string _pCardFor; int _pBtnFor = -1;
        readonly Dictionary<string, ScreenPiece> _tile = new Dictionary<string, ScreenPiece>(), _still = new Dictionary<string, ScreenPiece>(), _dirt = new Dictionary<string, ScreenPiece>();
        readonly Dictionary<string, int> _tileFor = new Dictionary<string, int>(), _dirtFor = new Dictionary<string, int>();
        double _scroll, _scrollV, _dragY0, _scroll0; bool _dragging;
        string _toastId, _toastIdFor;
        readonly float[] _gridClip = new float[5];
        // (the tile held down: _press is "tile:<key>", compared without building a string)
        bool PressedTile(string key) => _press != null && _press.Length == 5 + key.Length && _press.StartsWith("tile:", StringComparison.Ordinal) && string.CompareOrdinal(_press, 5, key, 0, key.Length) == 0;

        void PickStart()
        {
            // the squad's meters now (the house's), then the sketch's home: who's picked, who came back muddy, the room at rest
            foreach (var k in _owned) _play.Meter[k] = Math.Max(0, Math.Min(1, Clean(k) / 100));
            _play.Home(_owned);
            // (the picked ones first, so they're in sight)
            _scroll = 0; _scrollV = 0; _pCardFor = null;
        }

        void PickPieces()
        {
            foreach (var p in _play.Frame(PlayNow())) _list.Add(p);
            _list.Add(_veil);
            // the title, turned a little (page.html #ttl, beside the back orb)
            double tx = L(96), ty = T(24);
            _title.Transform = Affine.Translate(tx + _title.W / 2, ty + _title.H / 2) * Affine.Rotate(-3) * Affine.Translate(-_title.W / 2, -_title.H / 2); _list.Add(_title);
            RoomOrb(); HelpOrb();
            // the card: its paper, WHO NEEDS A BATH?, the line under it (the news when someone came back muddy)
            string sub = _play.News.Length > 0 ? _play.News : "The dirty ones are picked for you, " + InTub + (_play.Cap > 1 ? ". Scrub and shampoo them all at once, then rinse them with the shower!" : ". Scrub and shampoo each one, then rinse them with the shower!");
            if (_pCardFor != sub)
            {
                _pCardFor = sub;
                if (_pCard == null) _pCard = Pc("pick card", (float)(60 * _kh));
                SetSvg(_pCard, PickCard(sub, _play.News.Length > 0));
            }
            _pCard.Transform = Affine.Translate(CX, CY); _list.Add(_pCard);
            // the tiles, dragged up and down when they don't fit
            if (!_dragging && Math.Abs(_scrollV) > 0.01) { _scroll = Math.Max(0, Math.Min(ScrollMax, _scroll + _scrollV)); _scrollV *= 0.92; }
            _scroll = Math.Max(0, Math.Min(ScrollMax, _scroll));
            var clip = _gridClip;
            clip[0] = (float)(CX + 30 * _kh); clip[1] = (float)(CY + (GridTop - 6) * _kh); clip[2] = (float)(512 * _kh); clip[3] = (float)((GridBottom - GridTop + 10) * _kh); clip[4] = (float)(10 * _kh);
            for (int i = 0; i < _owned.Count; i++)
            {
                string key = _owned[i];
                var (x, y) = TileAt(i);
                if (y > clip[1] + clip[3] || y + TileH * _kh < clip[1]) continue;
                double m = _play.Meter.TryGetValue(key, out var mm) ? mm : 0.5;
                bool on = _play.Picks.Contains(key), clean = m >= 0.95;
                int tk = (int)Math.Round(m * 100) * 2 + (on ? 1 : 0);
                float tw = (float)(TileW * _kh), th = (float)(TileH * _kh);
                if (!_tile.TryGetValue(key, out var tp))
                {
                    _tile[key] = tp = Pc("tile " + key, 6);
                    var (sw, sh) = StillSize(key);
                    double fit = 80 * _kh / Math.Max(1, Math.Max(sw, sh)) * 0.98;
                    _still[key] = new ScreenPiece { Id = "bsf still " + key, Picture = StillOf(key), W = (float)(sw * fit), H = (float)(sh * fit), Margin = 0 };
                    _dirt[key] = Pc("dirt " + key, 2);
                }
                if (!_tileFor.TryGetValue(key, out var was) || was != tk) { _tileFor[key] = tk; SetSvg(tp, BathArt.Tile(NameOf(key), m, on, tw, th, (float)_kh)); }
                var held = Held(PressedTile(key), x, y, tw, th);
                tp.Transform = held * Affine.Translate(x, y); tp.Opacity = clean ? 0.6f : 1; tp.Clip = clip; _list.Add(tp);
                // its picture in the 80 x 80 box (its feet at the box's foot), and its dirt over it
                var st = _still[key];
                double px = x + (tw - 80 * _kh) / 2, py = y + 6 * _kh;
                if (st.Picture != null) { st.Transform = held * Affine.Translate(px + (80 * _kh - st.W) / 2, py + 80 * _kh - st.H); st.Opacity = tp.Opacity; st.Clip = clip; _list.Add(st); }
                int dk = clean ? -1 : (int)Math.Round(m * 20);
                if (dk >= 0)
                {
                    var dp = _dirt[key];
                    if (!_dirtFor.TryGetValue(key, out var dw) || dw != dk) { _dirtFor[key] = dk; SetSvg(dp, BathArt.TileDirt(m, (float)(80 * _kh), (float)(80 * _kh), (float)_kh)); }
                    dp.Transform = held * Affine.Translate(px, py); dp.Clip = clip; _list.Add(dp);
                }
            }
            // BATH TIME (PICK SOMEONE with nobody picked)
            int n = _play.Picks.Count, bk = n > 0 ? 1 : 0;
            if (_pBtn == null) _pBtn = Pc("pick go", 8);
            if (_pBtnFor != bk)
            {
                _pBtnFor = bk;
                float bw = (float)(494 * _kh), bh = (float)(64 * _kh);
                var s = new UiSvg(bw, bh + 8 * (float)_kh);
                SleepArt.Button(s, n > 0 ? "BATH TIME" : "PICK SOMEONE", 0, 0, bw, bh, "gold", n == 0);
                SetSvg(_pBtn, (s.Markup, s.W, s.H));
            }
            var gb = GoBtn;
            _pBtn.Transform = Held(_press == "go", gb.x, gb.y, gb.w, gb.h) * Affine.Translate(gb.x, gb.y); _list.Add(_pBtn);
        }
        (double x, double y) TileAt(int i) => (CX + (39 + (i % 5) * (TileW + TileGap)) * _kh, CY + (GridTop + (i / 5) * (TileH + TileGap)) * _kh - _scroll);
        (double x, double y, double w, double h) GoBtn => (CX + 39 * _kh, CY + 401 * _kh, 494 * _kh, 64 * _kh);
        string TileHit(float x, float y)
        {
            if (y < CY + (GridTop - 6) * _kh || y > CY + (GridBottom + 4) * _kh) return null;
            for (int i = 0; i < _owned.Count; i++)
            {
                var (tx, ty) = TileAt(i);
                if (x >= tx && x <= tx + TileW * _kh && y >= ty && y <= ty + TileH * _kh) return _owned[i];
            }
            return null;
        }
        bool OnGrid(float x, float y) => x >= CX && x <= CX + CW && y >= CY + (GridTop - 6) * _kh && y <= CY + (GridBottom + 4) * _kh;

        // the card's paper and words, as one drawing (redrawn when its words change)
        (string, float, float) PickCard(string sub, bool news)
        {
            float k = (float)_kh, w = (float)CW, h = (float)CH;
            var s = new UiSvg(w, h);
            BathArt.Card(s, 0, 0, w, h, k);
            BathArt.Heading(s, "WHO NEEDS A BATH?", w / 2, 25 * k, 32 * k);
            var st = new TextStyle { Font = news ? BathArt.Body : "Nunito_700Bold", Size = 14 * k, Color = news ? "#b4541a" : "#7a4a2a" };
            SleepArt.Wrap(s, sub, 49 * k, 71 * k, 474 * k, st, 0.5f, 18.2f * k);
            return (s.Markup, w, h);
        }

        void TapTile(string key)
        {
            double m = _play.Meter.TryGetValue(key, out var mm) ? mm : 0.5;
            if (m >= 0.95) { Toast(NameOf(key) + " is already squeaky clean!"); return; }
            int i = _play.Picks.IndexOf(key);
            if (i >= 0) { _play.Picks.RemoveAt(i); Snd(BathSounds.TapF); return; }
            if (_play.Picks.Count >= _play.Cap) { Toast(((_play.Cap == 1 ? "Only 1 fits in this tub! " : "Only " + _play.Cap + " fit in this tub! ") + (MoreText ?? (_play.Cap >= BathPlay.MaxBath ? "" : "A bigger tub fits more"))).TrimEnd()); return; }
            _play.Picks.Add(key); Snd(BathSounds.TapF); Haptic?.Invoke("selection");
        }

        void BathTime()
        {
            if (_play.Picks.Count == 0) return;
            Snd(BathSounds.TapF);
            _play.Begin(new List<string>(_play.Picks));
            Now = Page.Play;
        }

        // ================================================================================================================
        // 4. ALL CLEAN! (each one's meter, from where it was to where it is)
        // ================================================================================================================
        ScreenPiece _rCard, _rBtn;
        readonly List<ScreenPiece> _rRows = new List<ScreenPiece>(), _rFill = new List<ScreenPiece>(), _rShade = new List<ScreenPiece>();
        readonly List<double> _rA = new List<double>(), _rB = new List<double>();
        readonly List<float[]> _rBar = new List<float[]>();
        double _resT0; bool _resDrawn;

        void OnFinished()
        {
            _baths++; Keep();
            Bathed?.Invoke(_play.Squad.Count);
            Now = Page.Result; _resT0 = _now(); _resDrawn = false;
        }

        void ResultPieces()
        {
            foreach (var p in _play.Frame(PlayNow())) _list.Add(p);
            _list.Add(_veil);
            RoomOrb();
            float k = (float)_kh;
            int n = _play.Squad.Count;
            if (!_resDrawn)
            {
                _resDrawn = true;
                // the card's paper, "All clean!" and the tip, in the middle above the rows (page.html .mid)
                float w = (float)CW, h = (float)CH, rowsH = n * 26 * k + Math.Max(0, n - 1) * 9 * k;
                var tipSt = new TextStyle { Font = BathArt.Body, Size = 17 * k, Color = BathArt.INK };
                string tip = "Clean squishies are happy squishies. No more stink!";
                int lines = UiSvg.BoxWidth(tip, tipSt) > 440 * k ? 2 : 1;
                float bigH = 44 * 1.04f * k, tipH = lines * 17 * 1.35f * k, all = bigH + 14 * k + tipH + 14 * k + rowsH;
                float top = 29 * k + Math.Max(0, (372 * k - all) / 2);
                var s = new UiSvg(w, h);
                BathArt.Card(s, 0, 0, w, h, k);
                var (bw0, bww, bwh) = SleepArt.Word("All clean!", 44 * k, "#fff", BathArt.BR2, BathArt.Display, 0.25f);
                s.Drawing(SleepArt.Inner(bw0), (w - bww) / 2, top - 6 * k, bww, bwh);
                SleepArt.Wrap(s, tip, (w - 440 * k) / 2, top + bigH + 14 * k, 440 * k, tipSt, 0.5f, 17 * 1.35f * k);
                if (_rCard == null) _rCard = Pc("result card", (float)(60 * _kh));
                SetSvg(_rCard, (s.Markup, w, h));
                _rTop = top + bigH + 14 * k + tipH + 14 * k;
                // each one's row: the track and the difference drawn once; the fill and the shade as bars of their own
                _rA.Clear(); _rB.Clear(); _rBar.Clear();
                for (int i = 0; i < n; i++)
                {
                    string key = _play.Squad[i];
                    double a = Math.Max(0, Math.Min(1, _play.Before.TryGetValue(key, out var av) ? av : 0)), b = Math.Max(0, Math.Min(1, _play.Meter.TryGetValue(key, out var bv) ? bv : a));
                    while (_rRows.Count <= i) { int j = _rRows.Count; _rRows.Add(Pc("row " + j, 2)); _rFill.Add(Pc("row fill " + j, 1)); _rShade.Add(Pc("row shade " + j, 1)); }
                    var row = BathArt.AfterRow(NameOf(key), a, b, 494 * k, k);
                    SetSvg(_rRows[i], (row.svg, row.w, row.h));
                    SetSvg(_rFill[i], BathArt.Bar(row.bw, row.bh, BathArt.MeterColor(b)));
                    SetSvg(_rShade[i], BathArt.Bar(row.bw, row.bh, "rgba(0,0,0,0.12)"));
                    _rA.Add(a); _rB.Add(b); _rBar.Add(new[] { row.bx, row.by, row.bw, row.bh });
                }
                if (_rBtn == null)
                {
                    _rBtn = Pc("result done", 8);
                    float bw = (float)(494 * _kh), bh = (float)(64 * _kh);
                    var bs = new UiSvg(bw, bh + 8 * k); SleepArt.Button(bs, "DONE", 0, 0, bw, bh, "gold");
                    SetSvg(_rBtn, (bs.Markup, bs.W, bs.H));
                }
            }
            _rCard.Transform = Affine.Translate(CX, CY); _list.Add(_rCard);
            // (page.html .bar2 i: from where it was to where it is, 1.1 s after 0.3 s, easing out)
            double u = Math.Max(0, Math.Min(1, (_now() - _resT0 - 300) / 1100)), e = 1 - (1 - u) * (1 - u) * (1 - u);
            for (int i = 0; i < _rA.Count && i < n; i++)
            {
                double rx = CX + 39 * _kh, ry = CY + _rTop + i * 35 * _kh;
                var b = _rBar[i];
                _rRows[i].Transform = Affine.Translate(rx, ry); _list.Add(_rRows[i]);
                double v = _rA[i] + (_rB[i] - _rA[i]) * e, fw = b[2] * v, x0 = rx + b[0], y0 = ry + b[1];
                if (fw > 0.5)
                {
                    var f = _rFill[i]; f.Transform = Affine.Translate(x0, y0);
                    f.Clip = f.Clip ?? new float[5]; f.Clip[0] = (float)x0; f.Clip[1] = (float)y0; f.Clip[2] = (float)Math.Max(b[3], fw); f.Clip[3] = b[3]; f.Clip[4] = b[3] / 2;
                    _list.Add(f);
                }
                double aw = b[2] * _rA[i];
                if (aw > 0.5)
                {
                    var sh = _rShade[i]; sh.Transform = Affine.Translate(x0, y0);
                    sh.Clip = sh.Clip ?? new float[5]; sh.Clip[0] = (float)x0; sh.Clip[1] = (float)y0; sh.Clip[2] = (float)aw; sh.Clip[3] = b[3]; sh.Clip[4] = 0;
                    _list.Add(sh);
                }
            }
            var gb = GoBtn;
            _rBtn.Transform = Held(_press == "done", gb.x, gb.y, gb.w, gb.h) * Affine.Translate(gb.x, gb.y); _list.Add(_rBtn);
        }
        float _rTop;

        // ---- IScreenView -------------------------------------------------------------------------------------------------
        public List<ScreenPiece> Pieces()
        {
            if (!_recLoaded) LoadRec();
            _list.Clear();
            switch (Now)
            {
                case Page.Games: GamesPieces(); break;
                case Page.Pick: PickPieces(); break;
                case Page.Play: foreach (var p in _play.Frame(PlayNow())) _list.Add(p); HelpOrb(); break;
                case Page.Result: ResultPieces(); break;
            }
            AddToast();
            _help.AddPieces(_list);   // (last: over everything)
            return _list;
        }

        string _press; float _dx, _dy; bool _moved;
        static bool In((double x, double y, double w, double h) b, float x, float y) => x >= b.x && x <= b.x + b.w && y >= b.y && y <= b.y + b.h;

        public void Down(float x, float y)
        {
            _dx = x; _dy = y; _moved = false; _press = null;
            // HOW TO PLAY takes every touch while it's up; its "?"
            if (_help.Down(x, y)) { _press = "howto"; return; }
            if (OnHelpOrb(x, y)) { _press = "help"; return; }
            switch (Now)
            {
                case Page.Games:
                    if (OnOrb(x, y)) _press = "back";
                    else if (OnCard(x, y)) _press = "card";
                    break;
                case Page.Pick:
                    if (OnRoomOrb(x, y)) _press = "back";
                    else if (In(GoBtn, x, y)) _press = "go";
                    else if (OnGrid(x, y)) { var k = TileHit(x, y); _press = k != null ? "tile:" + k : "drag"; _dragging = true; _dragY0 = y; _scroll0 = _scroll; _scrollV = 0; }
                    break;
                case Page.Play: _press = _play.Down(x, y); break;
                case Page.Result:
                    if (OnRoomOrb(x, y)) _press = "back";
                    else if (In(GoBtn, x, y)) _press = "done";
                    break;
            }
        }

        public void Move(float x, float y)
        {
            if (Math.Abs(x - _dx) > 10 || Math.Abs(y - _dy) > 10) _moved = true;
            if (_press == "howto" || _press == "help" || _help.Move(x, y)) return;
            if (Now == Page.Play) { _play.Move(x, y); return; }
            if (Now == Page.Pick && _dragging && ScrollMax > 0)
            {
                double s = Math.Max(0, Math.Min(ScrollMax, _scroll0 + (_dragY0 - y)));
                _scrollV = s - _scroll; _scroll = s;
            }
        }

        public void Up(float x, float y)
        {
            var pr = _press; _press = null; _dragging = false;
            if (pr == "howto") { _help.Up(x, y); return; }
            if (pr == "help") { if (OnHelpOrb(x, y)) { Snd(BathSounds.TapF); _help.Show(); } return; }
            if (Now == Page.Play)
            {
                if (_play.Up(x, y)) { Snd(BathSounds.TapF); Go(Page.Pick); }
                return;
            }
            if (pr == null) return;
            switch (Now)
            {
                case Page.Games:
                    if (pr == "back" && OnOrb(x, y)) { Snd(BathSounds.TapF); OnBack?.Invoke(); }
                    else if (pr == "card" && OnCard(x, y)) { Snd(BathSounds.TapF); Go(Page.Pick); }
                    break;
                case Page.Pick:
                    if (pr == "back" && OnRoomOrb(x, y)) { Snd(BathSounds.TapF); Go(Page.Games); }
                    else if (pr == "go" && In(GoBtn, x, y)) { if (_play.Picks.Count == 0) Toast("Pick someone who needs a bath"); else BathTime(); }
                    else if (pr.StartsWith("tile:", StringComparison.Ordinal) && !_moved && TileHit(x, y) == pr.Substring(5)) TapTile(pr.Substring(5));
                    break;
                case Page.Result:
                    if ((pr == "back" && OnRoomOrb(x, y)) || (pr == "done" && In(GoBtn, x, y))) { Snd(BathSounds.TapF); Go(Page.Pick); }
                    break;
            }
        }

        /// <summary>Android's back: one page back (out from the games' page).</summary>
        public void Back()
        {
            if (_help.Open) { _help.Close(); return; }
            switch (Now)
            {
                case Page.Games: OnBack?.Invoke(); break;
                case Page.Pick: Go(Page.Games); break;
                case Page.Play: case Page.Result: Go(Page.Pick); break;
            }
        }

        // ---- the first-run tutorial's (App/Tutorial.cs step 6) ---------------------------------------------------------------
        /// <summary>Where a thing is (dp: x, y, w, h): "card" (BATHROOM GAMES' poster), "tile:&lt;key&gt;" and "go" (WHO NEEDS
        /// A BATH?'s tile and BATH TIME), "done" (All clean!'s DONE); null: not on this page.</summary>
        public (float x, float y, float w, float h)? BoxOf(string what)
        {
            if (what == "card") return Now == Page.Games ? (CardX, CardY, PosterCard.W * _pu, PosterCard.H * _pu) : ((float, float, float, float)?)null;
            if (what == "go" || what == "done")
            {
                if (Now != (what == "go" ? Page.Pick : Page.Result)) return null;
                var g = GoBtn; return ((float)g.x, (float)g.y, (float)g.w, (float)g.h);
            }
            if (what.StartsWith("tile:"))
            {
                if (Now != Page.Pick) return null;
                int i = _owned.IndexOf(what.Substring(5)); if (i < 0) return null;
                var (x, y) = TileAt(i);
                return ((float)x, (float)y, (float)(TileW * _kh), (float)(TileH * _kh));
            }
            return null;
        }
        /// <summary>HOW TO PLAY's "?" orb (dp: x, y, w, h), on WHO NEEDS A BATH? and in the game; null elsewhere.</summary>
        public (float x, float y, float w, float h)? HelpBox
        {
            get { if (!HelpShown) return null; var (x, y) = HelpAt; return ((float)x, (float)y, (float)(62 * _kh), (float)(66 * _kh)); }
        }
        /// <summary>HOW TO PLAY (up, its card).</summary>
        public HowToOverlay Help => _help;
        /// <summary>Who's picked for the bath (WHO NEEDS A BATH?).</summary>
        public bool Picked(string key) => _play.Picks.Contains(key);

        // ---- for the tests -------------------------------------------------------------------------------------------------
        public void TestGo(Page p) => Go(p);
        public void TestBath() => BathTime();
        public int Baths => _baths;
    }
}
