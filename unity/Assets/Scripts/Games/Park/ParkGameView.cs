// A park quick game on screen (2026-12-12): the yard games' look and flow (Games/Yard/View/YardGameArt.cs: the frame
// with its gold and brown rings, the top bar with the back orb, the name and the score pill, the toasts, the how-to sheet
// and the results card), so a tap on the game's park card opens straight onto its HOW TO PLAY sheet, as the backyard's
// games do (the user's word). The game behind the sheet stands still; PLAY starts the run. The top bar's right pill is
// the LEVEL; under it the hearts and the level bar. A level up slides a gold banner in
// at the top (the level, what's new in it) and out again: the run never waits for it. Three hearts gone: the results card (the score, the level reached, the run's numbers, the coins), PARK or PLAY
// AGAIN. Plain C# (ParkGameScreen puts it on screen; tools/unity/park-games-test draws its frames off Unity).
using System;
using System.Collections.Generic;
using System.Globalization;
using SquishSquad.Audio;
using SquishSquad.Games.Shared;
using SquishSquad.Games.Yard;
using SquishSquad.Games.Yard.View;
using SquishSquad.Screens;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Games.Park
{
    public sealed class ParkGameView : IScreenView
    {
        public readonly IParkGame Game;
        readonly YardGameModel _gm;
        readonly YardGeom G;
        readonly YardUi _ui = new YardUi();
        readonly ParkCanvas _canvas = new ParkCanvas();
        readonly Func<double> _now;
        readonly float _wdp, _hdp;
        readonly Affine _w2d;
        readonly double _s;
        readonly float[] _clip;
        readonly List<ScreenPiece> _out = new List<ScreenPiece>();
        readonly Dictionary<string, ScreenPiece> _mine = new Dictionary<string, ScreenPiece>();
        readonly Dictionary<string, string> _svgs = new Dictionary<string, string>();

        /// <summary>Out to the park (the back orb, Android's back, PARK on the results).</summary>
        public Action OnBack;
        /// <summary>A run ended: its score and the level it reached. The host pays (coins, XP) and keeps the bests.</summary>
        public Action<long, int, int, int> Finished;
        /// <summary>The ×2 on the results (the user, 2026-12-14): the run's coins paid again once an ad is watched (free with
        /// Remove Ads, and where there are no ads: the editor, the tests). The host pays it.</summary>
        public Action<int> Doubled;
        public bool AdsFree;
        public Func<bool> AdReady = () => AdHook.Ready();
        public Action<Action> ShowAd = back => AdHook.Show(back);
        int _coins, _bonus; bool _doubled;   // (what the run paid, and how much of it was the combo's)
        /// <summary>The bests kept for this game (score, level).</summary>
        public Func<(long score, int level)> Best;
        /// <summary>Seeds runs (tests give a fixed one).</summary>
        public Func<int> Seed = () => Environment.TickCount;

        public ParkRun Run { get; private set; }
        public string Phase { get; private set; } = "intro";   // intro | play | end | result
        double _last = double.NaN, _endAt;
        ParkTwist? _twist; double _twistAt;
        // (2026-12-28, the user: "the popup of next level [...] kind of gives a pause every few seconds and it's bad") a level
        // up never stops the run: a gold banner under the hearts says the level and what's new, slides in and out by itself,
        // and touches go through it to the game. (It was a card with GOT IT! the run waited under, 2026-12-20.)
        const double LevelMs = 2800, TwistMs = 4600, SlideMs = 260;
        int _newsLv; bool _newsTwist; double _newsAt; string _newsKey, _newsTitle, _newsLine;
        bool NewsUp => _newsLv > 0;
        int _toastId;
        readonly List<(int id, double until)> _toastLife = new List<(int, double)>();
        double _heartHitAt = -1e9;
        long _shownBest; int _shownBestLv;
        bool _newBest;
        // (2026-12-19, the user) HOW TO PLAY as pictures (ParkHowTo: its button on the sheet, and by itself on the first
        // visit), and the back button mid-run asking first (LEAVE THE GAME?: yes ends the run on its coins' card)
        readonly HowToOverlay _howTo;
        readonly CardOverlay _leave;
        bool _quit;
        /// <summary>The run ended on LEAVE (not played to its end).</summary>
        public bool LeftEarly => _quit;
        /// <summary>A card is up over the game (the run waits under it).</summary>
        bool CardUp => (_howTo != null && _howTo.Open) || _leave.Open;

        public ParkGameView(IParkGame game, float wDp, float hDp, Func<double> nowMs)
        {
            Game = game; _now = nowMs; _wdp = wDp; _hdp = hDp;
            _gm = new YardGameModel(wDp, hDp);
            G = _gm.G;
            // world units -> the yard's 780 x 360 stage (half size, 140 in from the left) -> screen dp
            _w2d = G.Stage * Affine.Translate(70, 0) * Affine.ScaleBy(0.5, 0.5);
            _s = G.K * G.Su * 0.5;
            _clip = new[] { (float)(G.FX * G.K), (float)(G.FY * G.K), (float)(G.FW * G.K), (float)(G.FH * G.K), (float)(YardGeom.Round * G.K) };
            _ui.Title = game.Title;
            if (ParkHowTo.Pages(game.Id) != null) _howTo = new HowToOverlay("park." + game.Id, wDp, hDp, () => ParkHowTo.Pages(game.Id)) { OnClose = HowToClosed };
            _leave = new CardOverlay("leave", () => LeaveCard());
        }

        Card LeaveCard() => GameCards.LeaveCard(_wdp, _hdp, () => { Snd.Play("tap"); _leave.Close(); }, () => { Snd.Play("tap"); _leave.Close(); Quit(); });

        // LEAVE: the run ends here, on its coins' card (paid as a run that ended: the user, "yes leads to the final coins")
        void Quit()
        {
            if (Phase != "play" && Phase != "end") return;
            _quit = true; Run.Playing = false;
            ShowResult(_now());
        }

        // (2026-12-20, the user: "i dont want that screen [LET'S PLAY], once i press the card, it will take me to the game
        // and i will have the how to play popup and then after pressing got it, it will start the game") a game with
        // HOW TO PLAY's pictures opens on its scene with its top bar, HOW TO PLAY up over it every time; GOT IT! starts the
        // run. No sheet. The back button (the card's dim covers the orb: the phone's) leaves, as the sheet's did.
        bool Sheetless => _howTo != null;
        bool _leaving;
        void HowToClosed() { if (Phase == "intro" && !_leaving) Start(); }

        /// <summary>Sets the scene behind the how-to sheet, or behind HOW TO PLAY's pictures (call once, after the hooks are set).</summary>
        public void Open()
        {
            Run = new ParkRun(Seed()) { PerLevel = Game is IParkLevelSize ls0 ? ls0.PerLevelAt(1) : Game.PerLevel, PerLevelAt = Game is IParkLevelSize ls ? ls.PerLevelAt : (Func<int, int>)null, MaxLevel = (Game as IParkCounted)?.MaxLevel ?? 0 };
            Game.Demo(Run);
            var b = Best?.Invoke() ?? (0, 0);
            _shownBest = b.score; _shownBestLv = b.level;
            Phase = "intro";
            if (Sheetless)
            {
                // the game's own screen (its top bar, no sheet) under the pictures
                _ui.Phase = "play"; _ui.IntroSheet = null;
                Snd.Play("popOpen");
                _howTo.Show();
                return;
            }
            _ui.Phase = "intro";
            _ui.IntroSheet = new YardUi.Intro { Best = BestLine() };
            foreach (var h in Game.How) _ui.IntroSheet.How.Add(h);
            _ui.IntroSheet.How.Add(LevelLine());
            Snd.Play("popOpen");
        }

        string BestLine() => _shownBestLv > 0 ? $"Best: level {_shownBestLv} · {ScoreText(_shownBest)}" : "No best yet: be the first!";
        // the score as shown: points, or "N hugs" for a counted game (made only when it changes)
        long _stN = -1; string _stS;
        string ScoreText(long n)
        {
            if (n == _stN) return _stS;
            _stN = n; _stS = Game is IParkCounted pc ? Num(n) + " " + (n == 1 ? pc.CountUnit.TrimEnd('s') : pc.CountUnit) : Num(n);
            return _stS;
        }
        long _ctN = -1, _cnN = -1; string _ctS, _cnS;
        string CounterText(long n) { if (n != _ctN) { _ctN = n; _ctS = Num(n); } return _ctS; }
        string CoinsText(long n) { if (n != _cnN) { _cnN = n; _cnS = Num(n); } return _cnS; }
        string LevelLine()
        {
            var tw = Game.Twists; var lv = new List<string>();
            foreach (var t in tw) lv.Add(t.Level.ToString(CultureInfo.InvariantCulture));
            string at = lv.Count == 0 ? "" : lv.Count == 1 ? " A twist joins at level " + lv[0] + "!" : " New twists join at levels " + string.Join(", ", lv.GetRange(0, lv.Count - 1)) + " and " + lv[lv.Count - 1] + "!";
            if (Game is IParkCounted pc && pc.MaxLevel > 0)
                return $"Every {Game.PerLevel} {Game.Unit} is a level up, {pc.MaxLevel} levels: more friends and faster worries.{at} Each {pc.CountUnit.TrimEnd('s')} pays 2 coins.";
            if (Game is IParkCounted) return $"Every {Game.PerLevel} {Game.Unit} is a level up: it gets faster.{at}";
            return $"Every {Game.PerLevel} {Game.Unit} is a level up: it gets faster and points count more.{at}";
        }
        static string Num(long n) => n.ToString("#,0", CultureInfo.InvariantCulture);

        void Start()
        {
            Run = new ParkRun(Seed()) { PerLevel = Game is IParkLevelSize ls0 ? ls0.PerLevelAt(1) : Game.PerLevel, PerLevelAt = Game is IParkLevelSize ls ? ls.PerLevelAt : (Func<int, int>)null, MaxLevel = (Game as IParkCounted)?.MaxLevel ?? 0, Playing = true };
            Game.Begin(Run);
            _ui.Phase = "play"; _ui.IntroSheet = null; _ui.Res = null; _ui.Toasts.Clear(); _toastLife.Clear();
            _newsLv = 0; _newBest = false; _quit = false;
            Phase = "play";
            Snd.Play("sd_go");
            Toast("GO!", ParkCanvas.W / 2, 330, "#2f8ff0", true);
        }

        public void Back()
        {
            Snd.Play("tap");
            if (_howTo != null && _howTo.Open)
            {
                // (on the way in: back leaves the game, it doesn't start it)
                if (Phase == "intro") { _leaving = true; _howTo.Close(); OnBack?.Invoke(); return; }
                _howTo.Close(); return;
            }
            if (_leave.Open) { _leave.Close(); return; }
            // mid-run: asked first (2026-12-19, the user: "are you sure?"); the run's last moments: wait for its card
            if (Phase == "play") { _leave.Show(); return; }
            if (Phase == "end") return;
            OnBack?.Invoke();
        }

        // ---- the frame -----------------------------------------------------------------------------------------------------
        public List<ScreenPiece> Pieces()
        {
            double now = _now();
            double dt = double.IsNaN(_last) ? 0 : Math.Max(0, Math.Min(0.05, (now - _last) / 1000));
            _last = now;
            Tick(dt, now);
            _out.Clear();
            // (2026-12-19, the user: full screen, no yellow border: the frame covers the screen, the page behind it isn't drawn)
            Yd(_gm.Frame(Game.Inside), "frame");
            // a game that wants its world closer in (IParkZoomed) is drawn, and touched, through its own view
            var zv = Game is IParkZoomed zg ? zg.View : Affine.Identity;
            _canvas.Begin(_out, _w2d * zv, _s * Math.Sqrt(Math.Abs(zv.A * zv.D - zv.B * zv.C)), _clip);
            Game.Draw(_canvas);
            DrawBursts(now);
            if (Phase == "intro" && !Sheetless) IntroTitle();
            // the yard's top bar, hint, toasts, sheet or results
            // the top-right pill (2026-12-15, the user): the coins the run pays so far, with the coin that bumps as they come in;
            // or what the game counts, with its icon (Who's Squished, Squish Elevator, Seesaw Snooze: IParkCounter)
            if (Game is IParkCounter ct) { _ui.Score = ""; _ui.Time = CounterText(ct.Counter); _ui.TimeIcon = ct.CounterIcon; }
            else { _ui.Score = CoinsText(Game is IParkCounted pc ? pc.CoinsFor(Run.Score) : Coins(Run.Score, Run.Level)); _ui.Time = ""; _ui.TimeIcon = ""; }
            // (2026-12-14, the user: the park games' widgets where Squishdoku has them: "Level n" by the back button with
            // the game's name in the chip under it, the hearts and the level bar in the wooden pill at the top centre)
            bool sheet = Phase == "intro" && !Sheetless;
            _ui.Title = sheet ? Game.Title : "Level " + Run.Level.ToString(CultureInfo.InvariantCulture);
            _ui.Chip = sheet ? "" : Game.Title.ToUpperInvariant();
            _ui.Hint = Phase == "play" && !NewsUp ? Game.Hint : null;
            // the combo's counter by the top pill (2026-12-23: as Hoop Shot's; the stage it flies its coins over is the yard's 780 x 360)
            var cb = Run.Combo;
            if (cb == null) _ui.ComboN = -1;
            else { _ui.ComboN = cb.N; _ui.ComboBest = cb.Best; _ui.ComboCoins = cb.Coins; _ui.ComboId = cb.Id; _ui.ComboWon = cb.Won; _ui.ComboFrom = cb.From; _ui.ComboTo = cb.To; _ui.ComboX = cb.X * 0.5 + 70; _ui.ComboY = cb.Y * 0.5; }
            if (_ui.Res != null) _ui.Res.Ad = _coins <= 0 ? 0 : _doubled ? 3 : AdsFree || AdReady() ? 1 : 2;
            var draws = _gm.Draw(_ui, now);
            bool hud = Phase == "play" || Phase == "end" || (Phase == "intro" && Sheetless);
            for (int i = 0; i < draws.Count; i++)
            {
                Yd(draws[i], null);
                if (hud && draws[i].Key.StartsWith("ttl|", StringComparison.Ordinal)) Hud(now);
            }
            if (NewsUp) NewsBanner(now);
            // (2026-12-19, the user: once the ×2's ad is gone, the banner comes in under the coins' card)
            if (Phase == "result" && _doubled && !AdsFree) AdHook.AskBanner();
            _howTo?.AddPieces(_out);
            _leave.AddPieces(_out);
            return _out;
        }

        void Tick(double dt, double now)
        {
            Run.Clock += dt;
            if (Phase == "play" || Phase == "end")
            {
                if (CardUp) { }   // (the run waits under LEAVE THE GAME? or the pictures)
                else
                {
                    Run.T += dt;
                    Game.Step(dt);
                }
                if (Phase == "play" && Run.Over) { Phase = "end"; _endAt = now; Run.Playing = false; }
                if (Phase == "end" && now - _endAt > (Game is IParkEnding pe ? pe.EndMs : 1100)) ShowResult(now);
                // a level up: its banner (LEVEL n, and its twist's name if it brings one)
                foreach (var lv in Run.LevelUps)
                {
                    if (Phase != "play") break;
                    ParkTwist? tw = null;
                    foreach (var t in Game.Twists) if (t.Level == lv) tw = t;
                    Snd.Play(tw != null ? "unlock" : "sd_levelUp");
                    if (tw != null) Snd.Play("st_news");
                    _newsLv = lv; _newsTwist = tw != null; _newsAt = now; _newsKey = "news|" + lv;
                    _newsTitle = "LEVEL " + lv.ToString(CultureInfo.InvariantCulture) + (tw != null ? ": " + tw.Value.Name.ToUpperInvariant() : "!");
                    _newsLine = tw != null ? tw.Value.Text : (Game as IParkLevelNews)?.LevelNews(lv) ?? "It gets a little faster!";
                    SizeNews();
                    Run.Burst("star", ParkCanvas.W / 2, 150, 14, 300, 30, null, 60);
                }
                Run.LevelUps.Clear();
            }
            else Run.LevelUps.Clear();
            if (Run.HeartHit) { Run.HeartHit = false; _heartHitAt = now; }
            foreach (var s in Run.Sounds) Snd.Play(s.name, 0, s.rate != 1 ? s.rate : (double?)null);
            Run.Sounds.Clear();
            foreach (var f in Run.Floats) Toast(f.Text, f.X, f.Y, f.Color, f.Big);
            Run.Floats.Clear();
            foreach (var b in Run.Bursts) AddBurst(b, now);
            Run.Bursts.Clear();
            for (int i = _toastLife.Count - 1; i >= 0; i--)
                if (now > _toastLife[i].until) { int id = _toastLife[i].id; _ui.Toasts.RemoveAll(t => t.Id == id); _toastLife.RemoveAt(i); }
        }

        void Toast(string text, double x, double y, string color, bool big)
        {
            // world units -> % of the frame (yard toasts are placed in the frame's %)
            double sx = (x * 0.5 + 70) / 780 * 100, sy = y * 0.5 / 360 * 100;
            int id = ++_toastId;
            _ui.Toasts.Add(new YardUi.Toast { Id = id, Text = text, Color = color ?? "#c02bd9", X = Math.Max(6, Math.Min(94, sx)), Y = Math.Max(14, Math.Min(92, sy)), Big = big });
            _toastLife.Add((id, _now() + (big ? 1400 : 1000)));
            if (_ui.Toasts.Count > 12) { _ui.Toasts.RemoveAt(0); }
        }

        void ShowResult(double now)
        {
            Phase = "result";
            int lv = Run.Level;
            _newBest = Run.Score > _shownBest || lv > _shownBestLv;
            int own = Game is IParkCounted pc ? pc.CoinsFor(Run.Score) : Coins(Run.Score, lv), xp = Xp(lv);
            _bonus = Run.Combo?.Coins ?? 0;   // (the combo's coins, paid with the run's: a line of their own on the card)
            int coins = own + _bonus;
            Finished?.Invoke(Run.Score, lv, coins, xp);
            _coins = coins; _doubled = false;
            if (Run.Score > _shownBest) _shownBest = Run.Score;
            if (lv > _shownBestLv) _shownBestLv = lv;
            Snd.Play(_newBest && Run.Score > 0 ? "sd_confetti" : "sd_timeUp");
            _ui.Phase = "result";
            _ui.Toasts.Clear(); _toastLife.Clear();
            string sub = $"Level {lv}" + (Game is IParkCounted ? "" : " · " + Game.Stats) + (_newBest && Run.Score > 0 ? " · New best!" : "");
            _ui.Res = new YardUi.Result { Title = _quit ? "Your coins" : Game.OverTitle, Score = Game is IParkCounted pn ? pn.CardCount : ScoreText(Run.Score), Sub = sub, Own = own, Bonus = _bonus, Best = Run.Combo?.Best ?? 0, Stars = -1 };
            if (Game is IParkCounted pl) _ui.Res.Lines.AddRange(pl.CardLines());
            _ui.Res.Buttons.Add("Park games"); _ui.Res.Buttons.Add("Play again");   // ("Park games", as the yard's "Yard games": the user, 2026-12-14)
        }

        /// <summary>The coins a run pays: 4 a level reached past the first, and a coin for every 150 points (at most 150).</summary>
        public static int Coins(long score, int level) => (int)Math.Min(150, 4 * Math.Max(0, level - 1) + score / 150);
        /// <summary>The XP a run gives the player's level: 3 a level reached (at most 45).</summary>
        public static int Xp(int level) => Math.Min(45, 3 * level);

        // ---- pieces ----------------------------------------------------------------------------------------------------------
        void Yd(YardDraw d, string id)
        {
            if (d.Opacity <= 0.003) return;
            string pid = id ?? YdId(d.Key);
            if (!_mine.TryGetValue(pid, out var p)) _mine[pid] = p = new ScreenPiece { Id = pid };
            p.Svg = d.Svg; p.Picture = null;
            p.W = (float)(d.W * G.K); p.H = (float)(d.H * G.K); p.Margin = (float)(d.Margin * G.K);
            p.Transform = d.M; p.Opacity = (float)d.Opacity; p.Clip = null; p.Sweep = d.Sweep;
            _out.Add(p);
        }

        // a yard drawing's piece id: "y:" and its key up to the first '|' (made once a key)
        readonly Dictionary<string, string> _ydIds = new Dictionary<string, string>();
        string YdId(string key)
        {
            if (_ydIds.TryGetValue(key, out var id)) return id;
            if (_ydIds.Count > 512) _ydIds.Clear();
            int k = key.IndexOf('|');
            return _ydIds[key] = "y:" + (k > 0 ? key.Substring(0, k) : key);
        }

        // an SVG of the view's own (dp box)
        void Mine(string id, string key, double w, double h, Func<string> svg, Affine m, double opacity, double margin = 8)
        {
            if (opacity <= 0.003) return;
            string ck = key + "|" + ParkCanvas.F(w) + "|" + ParkCanvas.F(h);
            if (!_svgs.TryGetValue(ck, out var markup)) { if (_svgs.Count > 64) _svgs.Clear(); _svgs[ck] = markup = svg(); }
            if (!_mine.TryGetValue(id, out var p)) _mine[id] = p = new ScreenPiece { Id = id };
            p.Svg = markup; p.Picture = null; p.W = (float)w; p.H = (float)h; p.Margin = (float)margin; p.Transform = m; p.Opacity = (float)opacity; p.Clip = null;
            _out.Add(p);
        }
        // the same in page units (pu: the yard's), at (x, y) pu
        void Pu(string id, string key, double x, double y, double w, double h, Func<UiSvg, UiSvg> draw, Affine around, double opacity = 1, double margin = 8)
        {
            double K = G.K;
            Mine(id, key, w * K, h * K, () =>
            {
                var s = draw(new UiSvg((float)w, (float)h));
                return $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{ParkCanvas.F(w * K)}\" height=\"{ParkCanvas.F(h * K)}\" viewBox=\"0 0 {ParkCanvas.F(w)} {ParkCanvas.F(h)}\" overflow=\"visible\">{ParkCanvas.Inner(s.Markup)}</svg>";
            }, G.Page * around * Affine.Translate(x, y) * Affine.ScaleBy(1 / K, 1 / K), opacity, margin * K);
        }

        double Cq => G.Cq;
        static TextStyle T(string font, double size, string color) => new TextStyle { Font = font, Size = (float)size, Color = color, LineHeight = (float)size };

        // the hearts and the level bar: Squishdoku's top pill (YardGameModel.TopPill), centred over the frame, its middle level
        // with the back button's face
        void Hud(double now)
        {
            // (no level bar in Hug It Out, Squish Elevator and Squeeze Through: the user, 2026-12-14; nor Seesaw Snooze, 2026-12-15)
            bool bar = !(Game.Id == "hug" || Game.Id == "lift" || Game.Id == "squeeze" || Game.Id == "seesaw");
            double k = _gm.CribK, w = YardGameModel.PillDWFor(bar) * k, h = YardGameModel.PillDH * k;
            double x = G.FX + (G.FW - w) / 2, y = _gm.PillY;
            int hearts = Run.Hearts, prog = Run.Progress, per = Math.Max(1, Run.PerLevel);
            double shake = now - _heartHitAt < 500 ? Math.Sin((now - _heartHitAt) / 28) * 1.2 * Cq * (1 - (now - _heartHitAt) / 500) : 0;
            // Who's Squished?: the bar is the guess's clock, not the level's (the user, 2026-12-14), in 1/200 steps
            bool timer = Game is GuessGame;
            if (timer) { prog = (int)Math.Round(((GuessGame)Game).TimeLeft * 200); per = 200; }
            if (_hudKey == null || hearts != _hudHearts || prog != _hudProg || per != _hudPer)
            {
                if (_hudKey != null && ((prog != _hudProg && !timer) || hearts != _hudHearts)) _hudAt = now;
                _hudHearts = hearts; _hudProg = prog; _hudPer = per; _hudKey = "hud|" + hearts + "|" + prog + "/" + per;   // made when it changes
            }
            double pk = 1 - ParkArt.Jelly((now - _hudAt) / 1000, -0.1, 18);
            Pu("hud", _hudKey, x, y, w, h, s => { YardGameModel.TopPill(s, k, hearts, (double)prog / per, bar, timer && prog < 0.3 * per,
                timer ? new[] { "#d2a8ff", "#9a4ce8", "#6f2bc0" } : null, timer ? "#3f1680" : null); return s; },   // (Who's Squished?: the machine's purple, as its STREAK chip: the user, 2026-12-14)
                Affine.Translate(shake, 0) * Affine.Translate(x + w / 2, y + h / 2) * Affine.ScaleBy(pk, pk) * Affine.Translate(-(x + w / 2), -(y + h / 2)), 1, 6);
        }
        string _hudKey; int _hudHearts, _hudProg, _hudPer; double _hudAt = -1e9;

        // the game's name over the scene behind the sheet (the yard intro's poster title), left of the sheet
        void IntroTitle()
        {
            double sheetX = G.FX + G.FW - 3 * Cq - G.FW * 0.43, x = G.FX + 14 * Cq, w = sheetX - x - 3 * Cq;
            Yd(_gm.Lettering(Game.Id, Game.Title, "gold", 8.6, x, G.FY + 4 * Cq, w), "title");
        }

        // a level up's banner: a gold ribbon under the hearts, the level (and its twist's name) in the lettering over what's
        // new in one line. Drawn once a level, as small as its words; then only moved and faded (OPTIMIZATION.md)
        TextStyle _newsName, _newsText; double _newsW;
        // its words measured, once a level up: as wide as they are, shrunk to fit if too long
        void SizeNews()
        {
            double max = G.FW * 0.62;
            double Fit(string text, ref TextStyle st) { double tw = UiSvg.Width(text, st); if (tw <= max) return tw; st.Size *= (float)(max / tw); return max; }
            _newsName = T("Fredoka_700Bold", 6.6 * Cq, "#ffffff"); _newsText = T("Nunito_800ExtraBold", 4.1 * Cq, "#5b2c0c");
            _newsW = Math.Max(Fit(_newsTitle, ref _newsName), Fit(_newsLine, ref _newsText)) + 12 * Cq;
        }
        void NewsBanner(double now)
        {
            double t = now - _newsAt, left = (_newsTwist ? TwistMs : LevelMs) - t;
            if (left <= 0 || Phase != "play") { _newsLv = 0; return; }
            double u = Math.Min(1, t / SlideMs), v = Math.Min(1, left / SlideMs), op = Math.Min(u, v) * (2 - Math.Min(u, v));
            // (in with a little overshoot, out the way it came)
            double dy = u < 1 ? -(1 - (1 + 2.7 * Math.Pow(u - 1, 3) + 1.7 * Math.Pow(u - 1, 2))) * 14 * Cq : -(1 - v) * 14 * Cq;
            // (slim, so what's played stays in sight; Squish Elevator's top floor starts right under the hearts: over them there)
            double w = _newsW, h = 14.6 * Cq, x = G.FX + (G.FW - w) / 2, y = Game.Id == "lift" ? _gm.PillY - 1.2 * Cq : _gm.PillY + YardGameModel.PillDH * _gm.CribK + 1.4 * Cq;
            Pu("news", _newsKey, x, y, w, h, s =>
            {
                float r = (float)(4.6 * Cq), lip = (float)(1.1 * Cq);
                s.Box(0, lip, (float)w, (float)h, new BoxStyle { Background = "#8a3f0a", Radius = r });
                s.Box(0, 0, (float)w, (float)h, new BoxStyle { Gradient = new[] { "#ffe88c", "#ffc92e", "#ffa51a" }, GradientStops = new[] { 0f, 0.5f, 1f }, Radius = r, BorderWidth = (float)(0.6 * Cq), BorderColor = "#fff6d6" });
                float a = (float)(0.45 * Cq); var nm = _newsName; var tx = _newsText;
                nm.Shadows = new[] { new Shadow("#8a3f0a", -a, 0, 0), new Shadow("#8a3f0a", a, 0, 0), new Shadow("#8a3f0a", 0, -a, 0), new Shadow("#8a3f0a", 0, a * 2.2f, 0) };
                s.Text(_newsTitle, 0, (float)(1.7 * Cq), nm, (float)w, 0.5f);
                s.Text(_newsLine, 0, (float)(9 * Cq), tx, (float)w, 0.5f);
                return s;
            }, Affine.Translate(0, dy), op, 8);
        }

        // ---- bursts: each little thing a picture drawn once (by kind and colour), flown out and faded --------------------------
        sealed class Bit { public string Kind, Color; public double X0, Y0, X1, Y1, Rot, Dur, Size, T0; public int Slot; }
        readonly List<Bit> _bits = new List<Bit>();
        int _bitSlot;
        void AddBurst(ParkBurst b, double now)
        {
            for (int i = 0; i < b.N; i++)
            {
                double a = Run.Rand(0, Math.PI * 2), d = Run.Rand(b.Spread * 0.4, b.Spread), sz = b.Kind == "dot" ? b.Size * Run.Rand(0.4, 1) : b.Size * Run.Rand(0.7, 1.2);
                string col = b.Kind == "dot" ? (b.Color ?? Run.Pick(new[] { "#ff5cc6", "#ffd23a", "#8fc4f0", "#3ddc97", "#b48bff" })) : null;
                _bits.Add(new Bit { Kind = b.Kind, Color = col, X0 = b.X, Y0 = b.Y, X1 = b.X + Math.Cos(a) * d, Y1 = b.Y + Math.Sin(a) * d - b.Up, Rot = Run.Rand(-120, 120), Dur = Run.Rand(600, 1100), Size = sz, T0 = now, Slot = _bitSlot++ % 48 });
            }
            if (_bits.Count > 48) _bits.RemoveRange(0, _bits.Count - 48);
        }
        void DrawBursts(double now)
        {
            for (int i = _bits.Count - 1; i >= 0; i--) if (now - _bits[i].T0 > _bits[i].Dur) _bits.RemoveAt(i);
            foreach (var b in _bits)
            {
                double u = (now - b.T0) / b.Dur, e = 1 - Math.Pow(1 - u, 3);
                double x = b.X0 + (b.X1 - b.X0) * e, y = b.Y0 + (b.Y1 - b.Y0) * e, k = 0.4 + 0.8 * Math.Min(1, u * 4);
                double op = u < 0.7 ? 1 : 1 - (u - 0.7) / 0.3;
                string kind = b.Kind, col = b.Color;
                _canvas.Svg("bit" + b.Slot, "bit|" + kind + col, 24, 24, () => ParkIcons.Of(kind, col), ParkCanvas.Mid(x, y, 24, 24, k * b.Size / 24, b.Rot * e), op, 2);
            }
        }

        // ---- touches (screen dp) --------------------------------------------------------------------------------------------
        string _press;
        bool _cardPress;   // (a touch that began on a card up over the game: its, to its end)
        (double x, double y) World(double xdp, double ydp)
        {
            var inv = (Game is IParkZoomed zg ? _w2d * zg.View : _w2d).Inverse();
            return (inv.A * xdp + inv.C * ydp + inv.E, inv.B * xdp + inv.D * ydp + inv.F);
        }

        public void Down(float x, float y)
        {
            if (_leave.Down(x, y) || (_howTo != null && _howTo.Down(x, y))) { _press = null; _cardPress = true; return; }
            _cardPress = false;
            _press = _gm.Hit(x, y);
            if (_press != null) { _gm.Held = _press; return; }
            if (Phase == "play") { var w = World(x, y); Game.Down(w.x, w.y); }
        }
        public void Move(float x, float y)
        {
            if (_cardPress) return;
            if (_press != null) { _gm.Held = _gm.Hit(x, y) == _press ? _press : null; return; }
            if (Phase == "play") { var w = World(x, y); Game.Move(w.x, w.y); }
        }
        public void Up(float x, float y)
        {
            if (_cardPress) { _cardPress = false; if (!_leave.Up(x, y)) _howTo?.Up(x, y); return; }
            var pr = _press; _press = null; _gm.Held = null;
            if (pr == null) { if (Phase == "play") { var w = World(x, y); Game.Up(w.x, w.y); } return; }
            if (_gm.Hit(x, y) != pr) return;
            if (pr == "back" || pr == "iback") { Back(); return; }
            if (pr == "howto" && Phase == "intro") { Snd.Play("tap"); _howTo?.Show(); return; }
            if (pr == "play" && Phase == "intro") { Snd.Play("tap"); Start(); return; }
            if (pr == "res:0" && Phase == "result") { Back(); return; }
            if (pr == "res:1" && Phase == "result") { Snd.Play("tap"); Start(); return; }
            if (pr == "res:ad" && Phase == "result") { WatchAd(); return; }
        }
        public void Key(string k)
        {
            if (CardUp) return;
            if (Phase == "intro" && (k == "space" || k == "enter")) { Start(); return; }
            if (Phase == "result" && (k == "space" || k == "enter")) { Start(); return; }
            if (Phase == "play") Game.Key(k);
        }

        // the ×2: the ad, then the coins paid once more and shown doubled
        void WatchAd()
        {
            if (_coins <= 0 || _doubled) return;
            if (AdsFree) Double();
            else if (AdReady()) { Snd.Play("tap"); ShowAd(Double); }
        }
        void Double()
        {
            if (_doubled || Phase != "result" || _ui.Res == null) return;
            _doubled = true;
            Doubled?.Invoke(_coins);
            _ui.Res.Doubled = true;
            Snd.Play("sd_confetti");
        }
        /// <summary>(tests) the ×2 on the results.</summary>
        public void TestDouble() => WatchAd();

        /// <summary>(tests) HOW TO PLAY's pictures opened; whether the game has them.</summary>
        public bool TestHowTo() { if (_howTo == null) return false; _howTo.Show(); return true; }

        /// <summary>(tests) GOT IT! on HOW TO PLAY (PLAY on the sheet), PLAY AGAIN on the results.</summary>
        public void Play() { if (Phase == "intro" && _howTo != null && _howTo.Open) _howTo.Close(); else Start(); }
        /// <summary>(tests) a level up's banner is up; it's a twist's.</summary>
        public bool LevelNewsUp => NewsUp;
        public bool TwistUp => NewsUp && _newsTwist;
    }
}
