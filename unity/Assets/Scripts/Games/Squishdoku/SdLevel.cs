// One Regular level of Squishdoku and the ones after it, as src/squishdoku/RegularGame.js plays it, in landscape
// (REDESIGN_V8): the Crib's room behind (hop/Room.js), the board of plush cushions lying on its floor (RoomBoard.js). The
// HUD is Unity's own since 2026-12-08 (the user's minimal HUD, SdArt): the pause and "LV n" top left, one pill top centre
// with the score creatures, the clock and the hearts, PLACE / MARK round on the right edge, the buddy on the floor.
//   intro    the cushions cascade in, LEVEL n pops; HEAD START's creature drops in; then the clock starts
//   play     tap a cushion to place a creature (right: it pops up happy, a happy wave runs along its row, column and
//            patch, everyone cheers; wrong: it turns sad, flashes red, shakes its head and poofs, the board shakes, the
//            cell gets its ✕ a moment later, and from level 46 a heart goes); long-press or the MARK tool to mark ✕ (drag
//            to paint); tap a placed creature to wiggle it. The score creatures fall off as the times A and B pass; a ✕
//            or a mistake ends the PERFECT run
//   solved   everyone turns happy and a bounce ripples out from the last one, confetti, the result card 1700 ms after:
//            MAP / REPLAY / NEXT
//   out      the clock ran out or the last heart went: the board shakes, everyone on it droops one after another, then
//            timeup (TIME'S UP) / nohearts (OUT OF HEARTS): RETRY / MAP
//   paused   the top bar's pause (or Android's back): the board is hidden, the clock frozen (RESUME / QUIT)
// Every motion is the app's (SquishSquad.Anim is React Native's Animated; the same timings, springs, easings, delays).
// No UnityEngine here: SquishdokuGame shows the layers and feeds the touches; tools/unity/squishdoku-test runs it as is.
// Sounds and haptics through Audio/Snd.cs. Not ported: the buddy's live rig (its still hops and shakes instead). Profile is kept in memory
// (signed in: a copy of the account's, and each outcome is saved there too: SdSave). Blitz is SdBlitz; the hub and the
// map SdHub, the games' LevelMap (SdScreen hosts them all).
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Audio;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Vector;

namespace SquishSquad.Games.Squishdoku
{
    public sealed class SdLevel
    {
        // ---- the host's ------------------------------------------------------------------------------------------------
        /// <summary>The player's profile (the `sdk` record), in memory until Firebase.</summary>
        public static IDictionary<string, object> Profile = new Dictionary<string, object>();
        /// <summary>Leaving (MAP, QUIT, back once it's over): the level the player unlocked, if any.</summary>
        public Action<int?> OnExit;
        /// <summary>The level now playing changed (NEXT).</summary>
        public Action<int> OnLevel;
        /// <summary>Math.random (tricks, bursts, the buddy's words, which creatures).</summary>
        public static Func<double> Random = new System.Random().NextDouble;

        readonly float W, H;               // the screen, dp
        readonly Ticker _tk;
        readonly SdCreature[] _cast;       // the player's creatures (the board's pieces and the score heads)
        readonly SdCreature _buddy;
        readonly Func<string, string> _xml;   // exported pieces (Resources/Squishdoku/<name>.xml)
        int _lv, _attempt;
        readonly bool _head;
        int? _unlocked;

        public SdLevel(float screenW, float screenH, int startLv, bool head, SdCreature[] cast, SdCreature buddy, Func<string, string> xml, Ticker tk, bool later = false)
        {
            W = screenW; H = screenH; _lv = startLv; _head = head; _cast = cast; _buddy = buddy; _xml = xml; _tk = tk;
            Ticker.Default = tk;
            AreaX = SdArt.LeftW; AreaW = W - SdArt.LeftW - SdArt.RightW;
            _input = true;
            BuildFixed();
            if (!later) NewBoard();
            _input = false;
        }
        /// <summary>(Made `later`) its first board: the frame after (2026-11-30, both in one were ~80 ms of the A15).</summary>
        public void Begin() { _input = true; NewBoard(); _input = false; }

        // React: what a state change starts (an effect: a view mounting and its animation, an interval, a card opening)
        // runs once the change is rendered. A change made by a touch is rendered before the next frame; one made by a
        // timer during a frame, at that frame's end (a frame callback here), as the app's page does on its clock.
        bool _input;
        void Effect(Action a) { if (_input) a(); else _tk.RequestAnimationFrame(a); }
        void AsInput(Action a) { bool was = _input; _input = true; try { a(); } finally { _input = was; } }

        // ---- state (RegularGame.js) --------------------------------------------------------------------------------------
        public LevelSpec Spec { get; private set; }
        public string Phase { get; private set; } = "loading";   // intro | play | paused | solved | result | timeup | out | nohearts
        public int Lv => _lv;
        bool _xTool, _perfect = true, _warn;
        int _left = 3, _heartsLost;
        string _label = "";
        SdCreature[] _pieces, _score;
        int _given = -1;
        int _placedCount, _mistakes, _combo, _lastSecond = -1, _gLeft = 3;
        bool _usedX;
        readonly List<int> _timers = new List<int>();
        int _interval = -1;
        bool _bannerShown;
        public bool XTool => _xTool;

        void Later(double ms, Action fn) => _timers.Add(_tk.SetTimeout(fn, ms));
        void ClearTimers() { foreach (var t in _timers) _tk.ClearTimeout(t); _timers.Clear(); }

        // pickCreatures: k creatures from the roster at random (each once while there are any left), then round again
        static SdCreature[] Pick(SdCreature[] roster, int k) => SdCreature.Pick(roster, k);

        // ---- a new board ---------------------------------------------------------------------------------------------------
        void NewBoard()
        {
            ClearTimers();
            StopInterval();
            Spec = Levels.SpecOf(_lv, _head);
            _xTool = false; _left = 3; _heartsLost = 0; _perfect = true; _warn = false;
            _label = Levels.Clock(Spec.LimitMs);
            _placedCount = 0; _mistakes = 0; _usedX = false; _combo = 0; _lastSecond = -1; _gLeft = 3;
            ClockReset();
            // the cards close (the result's empties at once: its `res` is gone)
            Close(ref _resultCard, true);
            Close(ref _timeUpCard);
            Close(ref _pauseCard);
            _pieces = Pick(_cast, Spec.N);
            _score = Pick(_cast, 3);
            _given = Spec.Head ? Spec.Puzzle.Solution[0] : -1;
            Phase = "loading";
            SetPerfectProp(false);
            Phase = "intro";
            BuildBoard();
            ScoreRowNewGame();
            Hud();
            // the board cascades in, the level banner pops, HEAD START's creature drops in, then the clock starts
            double settled = 60 + (2 * Spec.N - 1) * 34 + 450;
            Later(60, () => { _board.Intro(); Snd.Play("sd_boardIn"); Effect(ShowBanner); });
            if (_given >= 0) Later(settled, () => { _board.Place(_given); Snd.Play("sd_place"); _placedCount = 1; });
            Later(settled + (_given >= 0 ? 450 : 0), () =>
            {
                Phase = "play";
                ClockStart(Spec.LimitMs);
                BuddyReact("start");
                Effect(StartInterval);
                Hud();
            });
        }

        // ---- the clock (game.js useClock) ------------------------------------------------------------------------------------
        readonly AnimatedValue _frac = new AnimatedValue(1);
        double _limit = 1, _used, _since;
        bool _running;
        CompositeAnimation _fracAnim;

        void ClockRun()
        {
            _fracAnim?.Stop();
            _frac.SetValue(Math.Max(0, 1 - _used / _limit));
            _fracAnim = Animated.Timing(_frac, Fx.Timing(0, Math.Max(1, _limit - _used), Easing.Linear));
            _fracAnim.Start();
        }
        double Elapsed => _used + (_running ? _tk.Now - _since : 0);
        void ClockStart(double limit) { _limit = limit; _used = 0; _since = _tk.Now; _running = true; ClockRun(); }
        void ClockPause() { if (!_running) return; _used += _tk.Now - _since; _running = false; _fracAnim?.Stop(); _frac.SetValue(Math.Max(0, 1 - _used / _limit)); }
        void ClockResume() { if (_running) return; _since = _tk.Now; _running = true; ClockRun(); }
        void ClockReset() { _fracAnim?.Stop(); _limit = 1; _used = 0; _since = 0; _running = false; _frac.SetValue(1); }

        // every 150 ms while playing: the digits, the creatures falling off, the last ten seconds
        void StartInterval()
        {
            StopInterval();
            Action tick = null;
            tick = () =>
            {
                _interval = _tk.SetTimeout(tick, 150);
                if (Phase != "play") return;
                double ms = Elapsed, rest = Spec.LimitMs - ms;
                _label = Levels.Clock(rest);
                int sec = (int)Math.Ceiling(rest / 1000);
                if (rest <= 10000 && sec != _lastSecond && rest > 0)
                {
                    if (_lastSecond < 0) BuddyReact("hurry");
                    _lastSecond = sec;
                    Snd.Play("sd_tick", rate: sec <= 3 ? 1.3 : 1);
                    _warn = true;
                }
                int now = !_usedX && _mistakes == 0 ? 3 : Levels.StarsLeft(Spec, ms, _mistakes);
                if (now != _gLeft) { if (now < _gLeft) { Snd.Play("sd_starLost"); Snd.Tick(); } _gLeft = now; _left = now; }
                Hud();
                if (rest <= 0) TimeUp();
            };
            _interval = _tk.SetTimeout(tick, 150);
        }
        void StopInterval() { if (_interval >= 0) _tk.ClearTimeout(_interval); _interval = -1; }

        // a lost level's card, once the creatures have drooped (board SadAll: `ms`)
        void CardAfter(string card, double ms) => Later(ms, () =>
        {
            if (Phase != "out") return;
            Phase = card;
            Effect(() => OpenTimeUp(card == "nohearts" ? Spec.Hearts : 0));
            Hud();
        });

        // the clock ran out: the board locks, everyone on it turns sad and droops one after another, then the card
        void TimeUp()
        {
            if (Phase != "play") return;
            ClockPause();
            Phase = "out";
            _warn = false;
            Snd.Play("sd_timeUp");
            Snd.Wrong();
            BuddyReact("timeup");
            Shake();
            double sad = _board.SadAll();
            CardAfter("timeup", Math.Max(500, sad + 250));
            var r = Levels.AfterLevel(Profile, Spec, false);
            SdSave.Record(r.Update);   // (signed in: saveSquishdoku)
            Apply(r.Update);
            StopInterval();
            Hud();
        }

        /// <summary>The clock running out now (RegularGame.js's window.__sdk.timeUp, the browser tests' hook).</summary>
        public void TimeUpNow() => AsInput(TimeUp);

        // the last heart: the board locks at once (no more taps, the clock stops), the wrong creature's shake plays out
        // while everyone else droops, nearest it first, then the card
        void OutOfHearts(int cell)
        {
            ClockPause();
            Phase = "out";
            _warn = false;
            StopInterval();
            var r = Levels.AfterLevel(Profile, Spec, false);
            SdSave.Record(r.Update);   // (signed in: saveSquishdoku)
            Apply(r.Update);
            Later(450, () =>
            {
                Snd.Play("sd_blitzFail");
                BuddyReact("timeup");
                Snd.Wrong();
                Shake();
                double sad = _board.SadAll(cell);
                CardAfter("nohearts", Math.Max(550, sad + 250));
            });
            Hud();
        }

        // ---- touches ---------------------------------------------------------------------------------------------------
        void LosePerfect() { _perfect = false; SetPerfectProp(PerfectProp); }
        bool PerfectProp => _perfect && Phase != "loading";

        void Mark(int cell, bool on)
        {
            if (Phase != "play") return;
            SetMark(cell, on);
            double t = _tk.Now;
            if (t - _lastMarkSound > 45) { _lastMarkSound = t; Snd.Play(on ? "sd_x" : "sd_xOff"); }
            Snd.Tap();
            if (on && !_usedX) { _usedX = true; LosePerfect(); }
            Hud();
        }

        double _lastMarkSound = -1e9;
        static readonly System.Random SndRandom = new System.Random();   // (the sounds' own, so the game's Random stays as the app's)
        readonly HashSet<int> _marks = new HashSet<int>();   // RegularGame's marks ref
        void OnMark(int cell, bool on)
        {
            if (on) _marks.Add(cell); else _marks.Remove(cell);
            Mark(cell, on);
        }

        void OnTap(int cell)
        {
            if (Phase != "play") return;
            if (_xTool) { OnMark(cell, !_marks.Contains(cell)); return; }
            int n = Spec.N, r = cell / n, c = cell % n;
            _marks.Remove(cell);
            if (Spec.Puzzle.Solution[r] == c)
            {
                _board.Place(cell);
                Snd.Play("sd_place", rate: 1 + Math.Min(8, _combo) * 0.06);
                Snd.Place();
                BuddyReact("right", _combo + 1);
                _combo++;
                _placedCount++;
                if (_placedCount == n) Solved(cell);
            }
            else
            {
                _board.Wrong(cell);
                Snd.Play("sd_wrong");
                Later(200, Snd.Wrong);
                BuddyReact("wrong");
                _combo = 0;
                _mistakes++;
                LosePerfect();
                // from level 46: a heart goes, and the last one ends the try
                if (Spec.Hearts > 0)
                {
                    _heartsLost = _mistakes;
                    HeartsChanged();
                    Later(160, () => Snd.Play("fs_heart"));
                    if (_mistakes >= Spec.Hearts) { OutOfHearts(cell); return; }
                }
                // the cell it can't be gets its ✕ (this one doesn't count as using ✕)
                Later(950, () =>
                {
                    if (Phase == "play" || Phase == "paused") { _marks.Add(cell); SetMark(cell, true); }
                });
            }
            Hud();
        }

        void OnTapPiece(int cell) { Snd.Play("sd_squeak", rate: 0.85 + SndRandom.NextDouble() * 0.35); Snd.Tap(); _board.Wiggle(cell); }

        // ---- solved ------------------------------------------------------------------------------------------------------
        // `cell`: the last creature, where the win's ripple starts
        void Solved(int cell)
        {
            double ms = Elapsed;
            ClockPause();
            Phase = "solved";
            _warn = false;
            StopInterval();
            var score = Levels.StarsFor(Spec, ms, _mistakes, _usedX);
            var outc = Levels.AfterLevel(Profile, Spec, true, score.Stars, score.Perfect);
            SdSave.Paid(outc, Profile);
            Apply(outc.Update);
            if (outc.Unlocked) _unlocked = Spec.Lv + 1;
            var res = new SdCards.Result
            {
                Stars = score.Stars, Perfect = score.Perfect, Ms = ms, Mistakes = _mistakes, LevelCoins = outc.LevelCoins ?? 0, Xp = outc.Xp,
                LevelUps = outc.LevelUps?.Count ?? 0, Unlocked = outc.Unlocked,
                Before = outc.Before != null ? new XpLevel(outc.Before.Level, outc.Before.Into, outc.Before.Need) : (XpLevel?)null,
                After = outc.After != null ? new XpLevel(outc.After.Level, outc.After.Into, outc.After.Need) : default,
            };
            // every creature turns happy and the bounce ripples out from the last one (it starts as that one lands)
            var beats = _board.HopAll(cell);
            for (int i = 0; i < beats.Count; i++) Snd.Play("sd_hop", delay: beats[i], rate: 0.9 + i * 0.06);
            Later(420, () =>
            {
                Snd.Play("sd_solve");
                Snd.Win();
                BuddyReact("solve");
            });
            Later(650, () =>
            {
                Snd.Play("sd_confetti");
                RootBurst("confetti", W / 2, H * 0.35, 1.1);
                RootBurst("confetti", W * 0.25, H * 0.4, 0.8);
                RootBurst("confetti", W * 0.75, H * 0.4, 0.8);
            });
            Later(1700, () => { Phase = "result"; Effect(() => OpenResult(res)); Hud(); });
            Hud();
        }

        // ---- pause, back, leaving ------------------------------------------------------------------------------------------
        public void Pause() => AsInput(PauseNow);
        void PauseNow()
        {
            if (Phase != "play") return;
            ClockPause();
            Phase = "paused";
            Snd.Play("sd_pause");
            _pauseCard = OpenCard(SdCards.PauseCard(W, H, Resume, Exit), 0);
            Hud();
        }

        void Resume()
        {
            Phase = "play";
            ClockResume();
            Close(ref _pauseCard);
            Hud();
        }

        void Restart() { _attempt++; NewBoard(); }
        void Next() { _lv = Math.Min(Levels.LevelCount, _lv + 1); OnLevel?.Invoke(_lv); _attempt++; NewBoard(); }

        void Exit()
        {
            ClockPause();
            ClearTimers();
            StopInterval();
            OnExit?.Invoke(_unlocked);
        }

        /// <summary>BackHandler: playing pauses; anything else leaves.</summary>
        public void Back() => AsInput(() => { if (Phase == "play") PauseNow(); else Exit(); });

        void ToggleX() { _xTool = !_xTool; Snd.Play(_xTool ? "sd_mode" : "sd_modeOff"); Snd.Tap(); Hud(); }

        // the profile update as Firestore takes it: dotted field paths into nested maps
        static void Apply(Dictionary<string, object> update)
        {
            foreach (var kv in update)
            {
                var parts = kv.Key.Split('.');
                IDictionary<string, object> m = Profile;
                for (int i = 0; i < parts.Length - 1; i++)
                {
                    if (!(m.TryGetValue(parts[i], out var next) && next is IDictionary<string, object> nm)) { nm = new Dictionary<string, object>(); m[parts[i]] = nm; }
                    m = nm;
                }
                m[parts[parts.Length - 1]] = kv.Value;
            }
        }

        // ---- the cards ---------------------------------------------------------------------------------------------------
        Card _pauseCard, _timeUpCard, _resultCard;
        readonly List<(Card card, int rank)> _cards = new List<(Card, int)>();   // PauseCard, TimeUpCard, ResultCard: later over earlier
        public IEnumerable<Card> Cards { get { foreach (var c in _cards) yield return c.card; } }
        bool CardOpen { get { foreach (var c in _cards) if (c.card.Visible) return true; return false; } }

        Card OpenCard(Card c, int rank)
        {
            int at = _cards.Count;
            while (at > 0 && _cards[at - 1].rank > rank) at--;
            _cards.Insert(at, (c, rank));
            c.Show();
            return c;
        }
        static void Close(ref Card c, bool emptied = false) { c?.Hide(emptied); c = null; }

        void OpenTimeUp(int hearts) => _timeUpCard = OpenCard(SdCards.TimeUpCard(W, H, hearts, _score[0]?.Picture, Restart, Exit), 1);
        void OpenResult(SdCards.Result res)
        {
            var pics = new string[3];
            for (int i = 0; i < 3; i++) pics[i] = _score[i]?.Picture;
            // the score creatures' rigs: the live characters in their place (RegularGame.js keys, roster.js keyOfUri)
            var keys = new string[3];
            for (int i = 0; i < 3; i++) keys[i] = _score[i]?.Key;
            _resultCard = OpenCard(SdCards.ResultCard(W, H, res, pics, _lv >= Levels.LevelCount, Next, Restart, Exit, keys), 2);
        }

        /// <summary>Opens a card as the game would, with src/web/Preview.js's sample data for the result (tests).</summary>
        public void ShowCard(string which) => AsInput(() => ShowCardNow(which));
        void ShowCardNow(string which)
        {
            switch (which)
            {
                case "pause": PauseNow(); break;
                case "timeup": Phase = "timeup"; ClockPause(); OpenTimeUp(0); break;
                case "hearts": Phase = "nohearts"; ClockPause(); OpenTimeUp(3); break;
                case "result":
                    Phase = "result"; ClockPause();
                    OpenResult(new SdCards.Result { Stars = 2, Perfect = false, Ms = 83000, Mistakes = 1, LevelCoins = 90, Xp = 40, LevelUps = 1, Unlocked = true, Before = new XpLevel(6, 560, 700), After = new XpLevel(7, 40, 800) });
                    break;
            }
            Hud();
        }

        // =====================================================================================================================
        // ---- the board (RoomBoard.js: SdBoard, Blitz's too) ------------------------------------------------------------------
        public readonly float AreaX;
        readonly float AreaW;
        SdBoard _board;
        public Board BoardGeo => _board?.B;

        void BuildBoard()
        {
            var geo = Rooms.Geometry(Stage.Room, W, H);
            var B = Board.Layout(Spec.N, Spec.N, AreaW, H, geo.FloorY - 0, Board.SDK_TILT, 80);
            _board?.Unmount();
            _marks.Clear();
            _board = new SdBoard(B, Spec.N, Spec.Puzzle.Regions, Spec.Puzzle.Solution, Spec.Puzzle.Colors, _pieces, _tk, () => Locked, () => true, Effect)
            {
                OnTap = OnTap,
                OnTapPiece = OnTapPiece,
                OnMark = OnMark,
                XTool = () => _xTool,
            };
        }

        bool Locked => Phase != "play";
        static readonly double[] TRIANGLE = Array.ConvertAll(KeyLoop.PHASE, p => p < 0.5 ? 2 * p : 2 - 2 * p);
        static TimingConfig T(double to, double ms, Func<double, double> easing = null, double delay = 0) =>
            new TimingConfig { ToValue = to, Duration = ms, Easing = easing ?? Easing.Out(Easing.Quad), Delay = delay, UseNativeDriver = true };
        void Shake() => _board.Shake();
        void SetMark(int cell, bool on) => _board.SetMark(cell, on);

        void RootBurst(string kind, double x, double y, double scale)
        {
            // a busy screen never piles up more than a dozen at once (FxLayer)
            var b = new Burst(kind, x, y, scale);
            if (_bursts.Count > 11) { var first = _bursts[0]; first.Stop(); _bursts.Remove(first); }
            _bursts.Add(b);
            b.Start(() => _bursts.Remove(b));
        }
        readonly List<Burst> _bursts = new List<Burst>();

        // =====================================================================================================================
        // ---- the HUD (RegularGame.js's columns, Hud.js) -------------------------------------------------------------------------
        StageInfo Stage => Levels.StageOf(_lv);
        SdLayer _room, _tagL, _pillL, _cribLip, _cribFace, _glowL, _barL, _barText, _shadowL, _buddyL, _bubbleL, _bannerL;
        int _tagLv = -1, _pillHearts = -1, _toolsFor = -1;
        long _barQ = long.MinValue; double _barWq = double.NaN;
        readonly SdLayer[] _ghost = new SdLayer[3], _headL = new SdLayer[3], _markerL = new SdLayer[2];
        readonly SdLayer[] _toolLip = new SdLayer[2], _toolFace = new SdLayer[2];
        SdLayer[] _heartE = new SdLayer[0], _heartF = new SdLayer[0];
        AnimatedValue[] _heartT = new AnimatedValue[0];
        readonly AnimatedValue[] _out = { new AnimatedValue(0), new AnimatedValue(0), new AnimatedValue(0) }, _pop = { new AnimatedValue(0), new AnimatedValue(0), new AnimatedValue(0) };
        readonly AnimatedValue _glowOn = new AnimatedValue(0);
        KeyLoop _glowPulse, _warnPulse;
        bool _perfectProp, _scoreMounted;
        readonly AnimatedValue[] _markerV = { new AnimatedValue(0), new AnimatedValue(0) };
        bool[] _markerGone = new bool[2];
        bool _markersOn;
        string _roomKey;

        void BuildFixed()
        {
            _room = new SdLayer("room");
            _tagL = new SdLayer("level tag");
            _pillL = new SdLayer("top pill");
            _cribLip = new SdLayer("crib lip"); _cribFace = new SdLayer("crib face");
            _glowL = new SdLayer("glow").Set(SdArt.Glow(), 192, 40, 0);
            for (int i = 0; i < 3; i++) { _ghost[i] = new SdLayer("ghost " + i); _headL[i] = new SdLayer("head " + i); }
            for (int i = 0; i < 2; i++) _markerL[i] = new SdLayer("marker " + i);
            _barL = new SdLayer("timer bar"); _barText = new SdLayer("timer label");
            _shadowL = new SdLayer("buddy shadow").Set(SdArt.BuddyShadow(), SdArt.BuddySize * 0.62f, SdArt.BuddySize * 0.1f, 0);
            _buddyL = new SdLayer("buddy");
            if (_buddy != null)
            {
                // resizeMode contain in the BuddySize box
                float bw = SdArt.BuddySize, bh = SdArt.BuddySize;
                if (_buddy.Ar >= 1) bw = bh / _buddy.Ar; else bh = bw * _buddy.Ar;
                _buddyL.SetPicture(_buddy.Picture, bw, bh);
            }
            _bubbleL = new SdLayer("bubble");
            _bannerL = new SdLayer("banner");
            for (int i = 0; i < 2; i++) { _toolLip[i] = new SdLayer("tool lip " + i); _toolFace[i] = new SdLayer("tool face " + i); }
        }

        void SetPerfectProp(bool on)
        {
            if (on == _perfectProp && _scoreMounted) return;
            _perfectProp = on;
            Animated.Timing(_glowOn, T(on ? 1 : 0, on ? 700 : 300, Easing.InOut(Easing.Sin))).Start();
            _glowPulse?.Unmount();
            _glowPulse = null;
            if (on) { _glowPulse = new KeyLoop(1400, KeyLoop.PHASE, Array.ConvertAll(KeyLoop.UP_DOWN, k => 1 + (0.45 - 1) * k)); _glowPulse.Mount(); }
        }

        // a new level: everyone pops back in, one after another (the ScoreRow's `uris` changed)
        void ScoreRowNewGame()
        {
            for (int i = 0; i < 3; i++)
            {
                _out[i].SetValue(0);
                _pop[i].SetValue(0);
                Animated.Spring(_pop[i], Fx.Spring(1, 4.5, 160, 120 + i * 110)).Start();
            }
            _scoreMounted = true;
            SetPerfectProp(PerfectProp);
            _shownLeft = 3;
            _markersOn = false;
            // the hearts: all back
            if (_heartT.Length != Spec.Hearts)
            {
                _heartT = new AnimatedValue[Spec.Hearts]; _heartE = new SdLayer[Spec.Hearts]; _heartF = new SdLayer[Spec.Hearts];
                for (int i = 0; i < Spec.Hearts; i++)
                {
                    _heartT[i] = new AnimatedValue(1);
                    _heartE[i] = new SdLayer("heart " + i).Set(SdArt.HeartEmpty(18, "rgba(255,255,255,0.16)"), 18, 18, 1);
                    _heartF[i] = new SdLayer("heart on " + i).Set(SdArt.HeartFull(18), 18, 18, 1);
                }
            }
            _heartOn = new bool[Spec.Hearts];
            for (int i = 0; i < Spec.Hearts; i++) { _heartOn[i] = true; _heartT[i].SetValue(1); }
        }

        bool[] _heartOn = new bool[0];
        void HeartsChanged()
        {
            for (int i = 0; i < _heartT.Length; i++)
            {
                bool on = i < Spec.Hearts - _heartsLost;
                if (on == _heartOn[i]) continue;
                _heartOn[i] = on;
                if (on) _heartT[i].SetValue(1);
                else Animated.Sequence(Animated.Timing(_heartT[i], T(1.6, 120, null)), Animated.Spring(_heartT[i], Fx.Spring(0, 5, 120))).Start();
            }
        }

        int _shownLeft = 3;

        /// <summary>What the HUD shows follows the state (as React renders it): the left column, the score creatures falling
        /// off, the markers, the warning pulse, the tools.</summary>
        bool _hudQueued;
        void Hud()
        {
            if (_input) { HudNow(); return; }
            if (_hudQueued) return;
            _hudQueued = true;
            _tk.RequestAnimationFrame(() => { _hudQueued = false; HudNow(); });
        }

        void HudNow()
        {
            var stage = Stage;
            if (_roomKey != stage.Room + ":" + stage.Phase)
            {
                _roomKey = stage.Room + ":" + stage.Phase;
                _room.Set(Rooms.Svg(stage.Room, stage.Phase, W, H), W, H, 0);
            }
            SetPerfectProp(PerfectProp);
            // (each made only when what it shows changes: the level, the number of hearts)
            if (_tagLv != _lv) { _tagLv = _lv; var (tag, tw, th) = SdArt.Tag("LV " + _lv); _tagL.Set(tag, tw, th, 2); }
            if (_pillHearts != Spec.Hearts) { _pillHearts = Spec.Hearts; float pw = SdArt.PillW(Spec.Hearts); _pillL.Set(SdArt.Pill(pw), pw, SdArt.PillH, 2); }
            var icon = Phase == "play" ? "pause" : "back";
            _cribLip.Set(_xml($"crib-{icon}-lip"), 48, 48, 2);
            _cribFace.Set(_xml($"crib-{icon}-face"), 48, 52, 2);
            // the score heads: `left` still on offer, the rest tumble off
            if (_left != _shownLeft)
            {
                _shownLeft = _left;
                for (int i = 0; i < 3; i++)
                {
                    bool gone = i >= _left;
                    Animated.Timing(_out[i], T(gone ? 1 : 0, gone ? 650 : 250, gone ? Easing.In(Easing.Quad) : Easing.Out(Easing.Quad))).Start();
                }
            }
            for (int i = 0; i < 3; i++)
            {
                float size = SdArt.TopHead;
                var pic = _score[i]?.Picture;
                _ghost[i].Set(SdArt.Head(size, pic, "rgba(255,255,255,0.55)", "rgba(255,255,255,0.35)", true), size, size, 1);
                _headL[i].Set(SdArt.Head(size, pic, PerfectProp ? "#ffd23a" : "#ffffff", "#f6efff"), size, size, 1);
            }
            // the score times' ticks show on the clock once the PERFECT run is gone (till then the creatures stay whatever the time)
            bool markers = !_perfect;
            bool[] gones = { _left < 3, _left < 2 };
            for (int i = 0; i < 2; i++)
            {
                if (markers && !_markersOn) { _markerGone[i] = gones[i]; _markerV[i].SetValue(gones[i] ? 1 : 0); }
                else if (markers && _markerGone[i] != gones[i])
                {
                    _markerGone[i] = gones[i];
                    Animated.Timing(_markerV[i], T(gones[i] ? 1 : 0, gones[i] ? 600 : 200, Easing.In(Easing.Quad))).Start();
                }
                _markerL[i].Set(SdArt.Tick(), 3, 14, 1);
            }
            _markersOn = markers;
            // the last seconds' pulse
            bool warnOn = _warn;
            if (warnOn && _warnPulse == null) { _warnPulse = new KeyLoop(500, KeyLoop.PHASE, TRIANGLE); _warnPulse.Mount(); }
            else if (!warnOn && _warnPulse != null) { _warnPulse.Unmount(); _warnPulse = null; }
            _barText.Set(SdArt.BarText(_label, _warn, SdArt.TopBarW), SdArt.TopBarW, SdArt.BarH, 2);
            // the tools: PLACE / MARK, the picked one gold (made again only when the pick changes)
            int pick = _xTool ? 1 : 0;
            if (_toolsFor != pick)
            {
                _toolsFor = pick;
                for (int i = 0; i < 2; i++)
                {
                    bool on = i == pick;
                    _toolLip[i].Set(ToolArt($"lip{(on ? 1 : 0)}", () => SdArt.ToolLipSvg(on)), SdArt.ToolW, SdArt.ToolH, 2);
                    _toolFace[i].Set(ToolArt($"face{i}{(on ? 1 : 0)}", () => SdArt.ToolFace(i == 1, on)), SdArt.ToolW, SdArt.ToolH, 2);
                }
            }
        }

        // the tools' four faces and two lips, made once for every level
        static readonly Dictionary<string, string> _toolArt = new Dictionary<string, string>();
        static string ToolArt(string key, Func<string> make)
        {
            if (!_toolArt.TryGetValue(key, out var v)) _toolArt[key] = v = make();
            return v;
        }

        // ---- the banner: LEVEL n pops (PopIn from 2, twist -6), then fades up and away (FadeAway) -------------------------------
        readonly AnimatedValue _bannerPop = new AnimatedValue(0), _bannerFade = new AnimatedValue(1);
        static readonly Interpolator PopOp = Fx.Lerp(new[] { 0, 0.2, 1 }, new[] { 0.0, 1, 1 }, true);

        void ShowBanner()
        {
            _bannerShown = true;
            bool hearts = _lv == Levels.HeartsFrom;
            var (svg, bw, bh) = SdArt.Banner($"LEVEL {_lv}", hearts ? new[] { $"NEW: {Spec.Hearts} HEARTS!", "A MISTAKE COSTS ONE" } : null);
            _bannerL.Set(svg, bw, bh, 8);
            _bannerPop.SetValue(0);
            Animated.Spring(_bannerPop, Fx.Spring(1, 5, 120)).Start();
            _bannerFade.SetValue(1);
            Animated.Timing(_bannerFade, new TimingConfig { ToValue = 0, Duration = 400, Delay = hearts ? 2400 : 750, UseNativeDriver = true }).Start();
        }

        // ---- the buddy (Buddy.js): hops on a right creature, shakes at a mistake, a word for most moments ----------------------
        readonly AnimatedValue _jump = new AnimatedValue(0), _bshake = new AnimatedValue(0), _bubble = new AnimatedValue(0);
        int _hideTimer = -1;
        bool _bubbleBad;
        float _bubbleW, _bubbleH;
        static readonly Dictionary<string, string[]> SAY = new Dictionary<string, string[]>
        {
            ["start"] = new[] { "Let's go!", "You got this!", "Squish time!" },
            ["right"] = new[] { "Yay!", "Nice!", "Squishy!", "Woo!", "Yes!" },
            ["streak"] = new[] { "On fire!", "Unstoppable!", "So good!" },
            ["wrong"] = new[] { "Oops!", "Uh-oh!", "Not there!", "Hmm…" },
            ["hurry"] = new[] { "Hurry!", "Quick quick!" },
            ["solve"] = new[] { "We did it!", "Squishtastic!", "Hooray!" },
            ["timeup"] = new[] { "Aww…", "So close!" },
        };

        void BuddyReact(string kind, int n = 0)
        {
            var k = kind == "right" && n >= 3 ? "streak" : kind;
            if (k == "wrong" || k == "timeup")
            {
                _bshake.SetValue(0);
                var vs = new[] { 1, -1, 0.8, -0.8, 0.4, 0 };
                var a = new CompositeAnimation[vs.Length];
                for (int i = 0; i < vs.Length; i++) a[i] = Animated.Timing(_bshake, new TimingConfig { ToValue = vs[i], Duration = 55, UseNativeDriver = true });
                Animated.Sequence(a).Start();
            }
            else
            {
                double height = k == "solve" ? 1 : k == "streak" ? 0.8 : 0.5;
                _jump.SetValue(0);
                Animated.Sequence(Animated.Timing(_jump, T(height, 180, Easing.Out(Easing.Quad))), Animated.Timing(_jump, T(0, 220, Easing.Bounce))).Start();
            }
            if (k != "right" || Random() < 0.55)
            {
                var list = SAY[k];
                Speak(list[(int)Math.Floor(Random() * list.Length)], k == "wrong" || k == "timeup");
            }
        }

        void Speak(string text, bool bad)
        {
            var (svg, w, h) = SdArt.Bubble(text, bad);
            _bubbleL.Set(svg, w, h + 7, 3);
            _bubbleW = w; _bubbleH = h; _bubbleBad = bad;
            _bubble.SetValue(0);
            Animated.Spring(_bubble, Fx.Spring(1, 5, 180)).Start();
            _tk.ClearTimeout(_hideTimer);
            _hideTimer = _tk.SetTimeout(() => Animated.Timing(_bubble, new TimingConfig { ToValue = 0, Duration = 180, UseNativeDriver = true }).Start(), 1100);
        }

        // =====================================================================================================================
        // ---- every frame: where everything is, in paint order ---------------------------------------------------------------
        static Interpolator L(double[] i, double[] o, bool clamp = false) => Fx.Lerp(i, o, clamp);
        static readonly Interpolator OutOp = L(new[] { 0, 0.7, 1 }, new[] { 1.0, 1, 0 }), OutY = L(new[] { 0, 0.25, 1 }, new[] { 0.0, -14, 70 }), OutK = L(new[] { 0.0, 1 }, new[] { 1, 0.6 });
        static readonly Interpolator MarkOp = L(new[] { 0, 0.8, 1 }, new[] { 1.0, 1, 0 }), MarkY = L(new[] { 0, 0.2, 1 }, new[] { 0.0, -10, 50 }), MarkRot = L(new[] { 0.0, 1 }, new[] { 0.0, 120 });
        static readonly Interpolator HeartOp = L(new[] { 0, 0.3, 1.6 }, new[] { 0.0, 1, 1 }, true), HeartK = L(new[] { 0, 1, 1.6 }, new[] { 0.4, 1, 1.35 }, true);

        static Affine About(double w, double h, Affine m) => Affine.Translate(w / 2, h / 2) * m * Affine.Translate(-w / 2, -h / 2);

        readonly Dictionary<CardLayer, SdLayer> _mirrors = new Dictionary<CardLayer, SdLayer>();
        readonly List<SdLayer> _frame = new List<SdLayer>();

        /// <summary>Everything on screen now, bottom first (call after the Ticker's tick). Cards last.</summary>
        public List<SdLayer> Layers()
        {
            var o = _frame;
            o.Clear();
            o.Add(_room);
            bool hidden = Phase == "paused";
            // the board (hidden while paused)
            if (_board != null && !hidden) _board.Layers(Affine.Translate(AreaX, 0), o);
            // the banner, over the board area's middle, 22% down
            if (_bannerShown)
            {
                double p = _bannerPop.GetValue(), f = _bannerFade.GetValue();
                double s = 2 + (1 - 2) * p, rot = 6 * (1 - p);
                float bw = _bannerL.W, bh = _bannerL.H;
                _bannerL.Transform = Affine.Translate(AreaX + Card.Snap((AreaW - bw) / 2), H * 0.22) * About(bw, bh, Affine.ScaleBy(s, s) * Affine.Rotate(rot)) * Affine.Translate(0, -30 * (1 - f));
                _bannerL.Opacity = (float)(PopOp.Evaluate(p) * f);
                if (_bannerL.Opacity > 0) o.Add(_bannerL);
            }
            // the top left: the pause (the crib button) and LV n beside it
            var crib = Affine.Translate(SdArt.CribX, SdArt.CribY) * Fx.Pressed(48, 52, _cribPress ? 1 : 0);
            _cribLip.Transform = crib * Affine.Translate(0, 4);
            _cribFace.Transform = crib;
            o.Add(_cribLip); o.Add(_cribFace);
            _tagL.Transform = Affine.Translate(SdArt.LevelTagX, Card.Snap(SdArt.CribY + 24 - _tagL.H / 2));
            o.Add(_tagL);
            // the top centre pill: the score creatures (the PERFECT glow behind them), the clock, the hearts
            float px = SdArt.PillX(AreaX, AreaW, Spec?.Hearts ?? 0);
            _pillL.Transform = Affine.Translate(px, SdArt.TopY);
            o.Add(_pillL);
            double glow = _glowOn.GetValue() * (_glowPulse?.Value ?? 1);
            float gcx = SdArt.TopHeadX(px, 0) + (SdArt.TopHead + 2 * SdArt.TopHeadStep) / 2, gcy = SdArt.TopHeadY + SdArt.TopHead / 2;
            _glowL.Transform = Affine.Translate(gcx - 96, gcy - 20) * About(192, 40, Affine.ScaleBy((0.9 + 0.15 * glow) * 0.6, 0.95));
            _glowL.Opacity = (float)glow;
            if (glow > 0) o.Add(_glowL);
            for (int i = 0; i < 3; i++)
            {
                float size = SdArt.TopHead, x = SdArt.TopHeadX(px, i), y = SdArt.TopHeadY;
                _ghost[i].Transform = Affine.Translate(x, y);
                o.Add(_ghost[i]);
                double v = _out[i].GetValue(), k = _pop[i].GetValue() * OutK.Evaluate(v);
                _headL[i].Transform = Affine.Translate(x, y) * About(size, size, Affine.Translate(0, OutY.Evaluate(v)) * Affine.Rotate((i == 0 ? -50 : 50) * v) * Affine.ScaleBy(k, k));
                _headL[i].Opacity = (float)OutOp.Evaluate(v);
                o.Add(_headL[i]);
            }
            for (int i = 0; i < _heartT.Length; i++)
            {
                float x = SdArt.TopHeartX(px, i), y = SdArt.TopHeartY;
                _heartE[i].Transform = Affine.Translate(x, y);
                o.Add(_heartE[i]);
                double t = _heartT[i].GetValue(), k = HeartK.Evaluate(t);
                _heartF[i].Transform = Affine.Translate(x, y) * About(SdArt.HeartSize, SdArt.HeartSize, Affine.ScaleBy(k, k));
                _heartF[i].Opacity = (float)HeartOp.Evaluate(t);
                if (_heartF[i].Opacity > 0) o.Add(_heartF[i]);
            }
            double warn = _warnPulse?.Value ?? 0, frac = _frac.GetValue();
            // (2026-11-29: its markup made only when its step changes: it was made every frame, then found unchanged)
            long bq = SdArt.BarStep(frac, SdArt.TopBarW); double wq = Math.Round(warn * 50);
            if (bq != _barQ || wq != _barWq || _barL.Markup == null) { _barQ = bq; _barWq = wq; _barL.Set(SdArt.Bar(bq / SdArt.BarSteps(SdArt.TopBarW), wq / 50, SdArt.TopBarW), SdArt.TopBarW, SdArt.BarH, 2); }
            var bar = Affine.Translate(SdArt.TopBarX(px), SdArt.TopBarY) * About(SdArt.TopBarW, SdArt.BarH, Affine.ScaleBy(1 + 0.04 * warn, 1 + 0.04 * warn));
            _barL.Transform = bar;
            o.Add(_barL);
            if (_markersOn)
            {
                double[] at = { 1 - (double)Spec.AMs / Spec.LimitMs, 1 - (double)Spec.BMs / Spec.LimitMs };
                for (int i = 0; i < 2; i++)
                {
                    double v = _markerV[i].GetValue();
                    double mx = 3 + (SdArt.TopBarW - 6) * at[i];
                    _markerL[i].Transform = bar * Affine.Translate(mx - 1.5, 10);
                    _markerL[i].Opacity = (float)MarkOp.Evaluate(v);
                    if (_markerL[i].Opacity > 0) o.Add(_markerL[i]);
                }
            }
            _barText.Transform = bar;
            o.Add(_barText);
            // the buddy on the floor, bottom left, and its words above it
            float bx = SdArt.BuddyX, by = SdArt.BuddyY(H), B = SdArt.BuddySize;
            if (_buddy != null)
            {
                _shadowL.Transform = Affine.Translate(bx + B * 0.19f, by + B - 2 - B * 0.1f);
                o.Add(_shadowL);
                double jy = -B * 0.32 * _jump.GetValue(), sx = B * 0.08 * _bshake.GetValue();
                _buddyL.Transform = Affine.Translate(bx + (B - _buddyL.W) / 2 + sx, by + (B - _buddyL.H) + jy);
                o.Add(_buddyL);
            }
            double bub = _bubble.GetValue();
            if (_bubbleL.Markup != null && bub > 0)
            {
                double k = 0.4 + 0.6 * bub;
                _bubbleL.Transform = Affine.Translate(Math.Max(6, bx + Card.Snap((B - _bubbleW) / 2)), by + B - B * 0.96 - _bubbleH)
                    * About(_bubbleW, _bubbleH, Affine.ScaleBy(k, k) * Affine.Rotate(_bubbleBad ? 4 : -4));
                _bubbleL.Opacity = (float)Math.Min(1, bub);
                o.Add(_bubbleL);
            }
            // the tools on the right edge
            for (int i = 0; i < 2; i++)
            {
                // (pressed: the whole tool button, lip and face, shrinks to 0.92 about its centre)
                var whole = Affine.Translate(SdArt.ToolX(W), SdArt.ToolY(H, i)) * Fx.Pressed(SdArt.ToolW, SdArt.ToolH, _toolT[i].GetValue());
                _toolLip[i].Transform = whole * Affine.Translate(0, SdArt.ToolLip);
                _toolFace[i].Transform = whole;
                o.Add(_toolLip[i]); o.Add(_toolFace[i]);
            }
            // the screen's bursts (the solve's confetti)
            foreach (var bu in _bursts) { bu.Place(Affine.Identity, 1); foreach (var l in bu.Layers) o.Add(SdLayer.Mirror(l, _mirrors)); }
            // the cards: placed, and gone once closed
            foreach (var c in _cards)
            {
                c.card.Update();
                foreach (var l in c.card.Layers()) o.Add(SdLayer.Mirror(l, _mirrors));
            }
            _cards.RemoveAll(c => !c.card.Shown);
            // (mirrors of card and burst layers that are gone go too)
            if (_mirrors.Count > o.Count)
            {
                var seen = new HashSet<SdLayer>(o);
                var dead = new List<CardLayer>();
                foreach (var kv in _mirrors) if (!seen.Contains(kv.Value)) dead.Add(kv.Key);
                foreach (var d in dead) _mirrors.Remove(d);
            }
            return o;
        }

        // =====================================================================================================================
        // ---- input (screen dp) -----------------------------------------------------------------------------------------------
        bool _cribPress, _cardDown, _onBoard;
        int _toolDown = -1;
        readonly AnimatedValue[] _toolT = { new AnimatedValue(0), new AnimatedValue(0) };

        public void Down(float x, float y) => AsInput(() => DownNow(x, y));
        public void Move(float x, float y) => AsInput(() => MoveNow(x, y));
        public void Up(float x, float y) => AsInput(() => UpNow(x, y));

        void DownNow(float x, float y)
        {
            if (CardOpen)
            {
                for (int i = _cards.Count - 1; i >= 0; i--) if (_cards[i].card.Down(x, y)) break;
                _cardDown = true;
                return;
            }
            // the top bar's button (hitSlop 4)
            if (x >= SdArt.CribX - 4 && x <= SdArt.CribX + 52 && y >= SdArt.CribY - 4 && y <= SdArt.CribY + 56) { _cribPress = true; return; }
            for (int i = 0; i < 2; i++)
            {
                if (OnTool(i, x, y))
                {
                    _toolDown = i;
                    Animated.Timing(_toolT[i], new TimingConfig { ToValue = 1, Duration = 70, UseNativeDriver = true }).Start();
                    return;
                }
            }
            if (x >= AreaX && x < AreaX + AreaW && !(Phase == "paused") && _board != null) { _onBoard = true; _board.Down(x - AreaX, y); }
        }

        // a tool button, its hit area 6 dp bigger all round
        bool OnTool(int i, float x, float y)
        {
            float tx = SdArt.ToolX(W), ty = SdArt.ToolY(H, i);
            return x >= tx - 6 && x <= tx + SdArt.ToolW + 6 && y >= ty - 6 && y <= ty + SdArt.ToolH + 6;
        }

        /// <summary>A tool button's middle (tests).</summary>
        public (float x, float y) ToolCentre(int i) => (SdArt.ToolX(W) + SdArt.ToolW / 2, SdArt.ToolY(H, i) + SdArt.ToolH / 2);

        void MoveNow(float x, float y)
        {
            if (_onBoard) _board.Move(x - AreaX, y);
        }

        void UpNow(float x, float y)
        {
            if (_cardDown) { _cardDown = false; for (int i = _cards.Count - 1; i >= 0; i--) if (_cards[i].card.Up(x, y)) break; return; }
            if (_cribPress)
            {
                _cribPress = false;
                if (x >= SdArt.CribX - 4 && x <= SdArt.CribX + 52 && y >= SdArt.CribY - 4 && y <= SdArt.CribY + 56) { if (Phase == "play") Pause(); else Exit(); }
                return;
            }
            if (_toolDown >= 0)
            {
                int i = _toolDown;
                _toolDown = -1;
                Animated.Spring(_toolT[i], Fx.Spring(0, 3.5, 260)).Start();
                if (OnTool(i, x, y))
                {
                    if (i == 0 && _xTool) ToggleX();
                    else if (i == 1 && !_xTool) ToggleX();
                }
                return;
            }
            if (_onBoard) { _onBoard = false; _board.Up(); }
        }

        /// <summary>A tap on cell `cell` as a finger would (tests).</summary>
        public void TapCell(int cell)
        {
            var q = _board.B.Project(cell % Spec.N + 0.5, cell / Spec.N + 0.5);
            Down((float)(AreaX + q.X), (float)q.Y);
            Up((float)(AreaX + q.X), (float)q.Y);
        }

        public bool IsPlaced(int cell) => _board.IsPlaced(cell);
        public bool IsMarked(int cell) => _board.IsMarked(cell);
        public int ScoreLeft => _left;
        public bool Perfect => _perfect;
        public int HeartsLost => _heartsLost;
        public void SetXTool(bool on) { if (on != _xTool) ToggleX(); }
    }
}
