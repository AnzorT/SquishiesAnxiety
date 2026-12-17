// One Regular level of Squishdoku and the ones after it, as src/squishdoku/RegularGame.js plays it, in landscape
// (REDESIGN_V8): the Crib's room behind (hop/Room.js), the board of plush cushions lying on its floor (RoomBoard.js). The
// HUD is Unity's own since 2026-12-08 (the user's minimal HUD, SdArt): the pause and "LV n" top left, one pill top centre
// with the hearts (2026-12-12: in the score creatures' place) and the clock, both on the hub's wood, the buddy on the floor
// bottom left (its live rig, SdBuddy). No PLACE / MARK buttons since 2026-12-12: a tap places, a hold marks.
//   intro    the cushions cascade in, LEVEL n pops; HEAD START's creature drops in; then the clock starts
//   play     tap a cushion to place a creature (right: it pops up, a happy wave runs along its row, column and patch,
//            everyone cheers; wrong: it flashes red, shakes its head and poofs, the board shakes, a heart goes, the cell
//            gets its ✕ a moment later); hold a cushion to mark or clear its ✕ (drag on to paint; a tap on a ✕ clears
//            it); tap a placed creature to wiggle it. The clock's ticks (the times A and B) show once the PERFECT run is
//            gone, and fade as they pass; a ✕ or a mistake ends the PERFECT run. (2026-12-12, the user: "a wrong take is a mistake is correct but we don't have
//            hearts anymore in the game": three hearts on every level, not from level 46 on; "remove these buttons i
//            liked the idea there was in the instructions": no PLACE / MARK tools, tap places and hold marks)
//   solved   everyone hops and a bounce ripples out from the last one, confetti, the result card 1700 ms after:
//            MAP / REPLAY / NEXT (NEXT held at a room's star gate: Games/Shared/StarGate, GateMessage)
//   out      the clock ran out or the last heart went: the board shakes, everyone on it droops one after another, then
//   save     (2026-12-12, the user: "give him an option (before showing him the fail popup) to be able to save himself by
//            either watching an ad or paying with gems") Blitz's save card: an ad (once a level), gems at Blitz's price
//            (twice the last each time) or NO THANKS; saved: one heart back, or 30 s more on the clock, and on it goes
//   timeup / nohearts  TIME'S UP / OUT OF HEARTS: RETRY / MAP (the loss is recorded as this card opens)
//   paused   the top bar's pause (or Android's back): the board is hidden, the clock frozen (RESUME / QUIT)
// Every motion is the app's (SquishSquad.Anim is React Native's Animated; the same timings, springs, easings, delays).
// No UnityEngine here: SquishdokuGame shows the layers and feeds the touches; tools/unity/squishdoku-test runs it as is.
// Sounds and haptics through Audio/Snd.cs; the buddy is SdBuddy (its live rig where the host draws it). Profile is kept in memory
// (signed in: a copy of the account's, and each outcome is saved there too: SdSave). Blitz is SdBlitz; the hub and the
// map SdHub, the games' LevelMap (SdScreen hosts them all).
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Audio;
using SquishSquad.Games.Shared;
using SquishSquad.Ui;
using SquishSquad.Ui.Blitz;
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
        /// <summary>The words for level lv held at a room's star gate (StarGate.Message), or null when it's open (SdScreen
        /// sets it: the result card's NEXT asks it).</summary>
        public Func<int, string> GateMessage;
        // the rescue's (as SdBlitz's): Remove Ads (the ad's save is free), the rewarded ad, the gems and a gem save
        public bool AdsFree;
        public Func<bool> AdReady = () => AdHook.Ready();
        public Action<Action> ShowAd = back => AdHook.Show(back);
        public Func<int> Gems = () => (int)Js.OrNumber(Profile.TryGetValue("gems", out var g) ? g : null, 0);
        /// <summary>Offline: the gems come off the in-memory profile (signed in: SdSave.BlitzSave, the server's).</summary>
        public Func<int, string> SpendGems = price =>
        {
            int have = (int)Js.OrNumber(Profile.TryGetValue("gems", out var g) ? g : null, 0);
            if (have < price) return "not_enough_gems";
            Profile["gems"] = (double)(have - price);
            return null;
        };
        /// <summary>Whether a lost level offers the save card first.</summary>
        public bool Rescue = true;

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
            _buddyB = new SdBuddy(buddy, SdArt.BuddySize, tk);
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
        public string Phase { get; private set; } = "loading";   // intro | play | paused | solved | result | out | save | timeup | nohearts
        public int Lv => _lv;
        bool _perfect = true, _warn;
        int _left = 3, _heartsLost;
        string _label = "";
        SdCreature[] _pieces, _score;
        int _given = -1;
        int _placedCount, _mistakes, _combo, _lastSecond = -1, _gLeft = 3;
        bool _usedX;
        readonly List<int> _timers = new List<int>();
        int _interval = -1;
        bool _bannerShown;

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
            Spec.Hearts = Levels.Hearts;   // (every level now: the user, 2026-12-12; Levels keeps the app's level 46 for parity)
            _left = 3; _heartsLost = 0; _perfect = true; _warn = false;
            _adUsed = false; _gemSaves = 0; _saving = false; _saveErr = null; _extraMs = 0; _lost = null; _lostCell = -1;
            _label = Levels.Clock(Spec.LimitMs);
            _placedCount = 0; _mistakes = 0; _usedX = false; _combo = 0; _lastSecond = -1; _gLeft = 3;
            _hints.NewLevel();
            ClockReset();
            // the cards close (the result's empties at once: its `res` is gone)
            Close(ref _resultCard, true);
            Close(ref _timeUpCard);
            Close(ref _pauseCard);
            Close(ref _saveCard);
            Close(ref _gateCard);
            Close(ref _newsCard);
            _buddyB.Calm();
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
            // (a level that brings a bigger board: its card first, 900 ms on, once: OpenNews)
            Later(settled + (_given >= 0 ? 450 : 0), () =>
            {
                string news = ShowNews ? Levels.NewsAt(_lv) : null;
                if (news != null && Levels.NewsMet(Profile, news, _lv)) news = null;
                if (news != null) { Later(900, () => Effect(() => OpenNews(news, Go))); return; }
                Go();
            });
            void Go()
            {
                Phase = "play";
                ClockStart(Spec.LimitMs);
                BuddyReact("start");
                Effect(StartInterval);
                Hud();
            }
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
                double ms = Elapsed, rest = Spec.LimitMs + _extraMs - ms;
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

        // a lost level's card, once the creatures have drooped (board SadAll: `ms`): the save card first (the rescue), or
        // the fail card
        void CardAfter(string card, double ms) => Later(ms, () =>
        {
            if (Phase != "out") return;
            _lost = card;
            if (Rescue) { Phase = "save"; _saveErr = null; Effect(OpenSave); }
            else Fail();
            Hud();
        });

        // the loss, recorded as the fail card opens (NO THANKS, or no rescue), or as the player leaves before choosing
        void Fail()
        {
            Phase = _lost;
            RecordLoss();
            int hearts = _lost == "nohearts" ? Spec.Hearts : 0;
            Effect(() => OpenTimeUp(hearts));
            Hud();
        }
        void RecordLoss()
        {
            var r = Levels.AfterLevel(Profile, Spec, false);
            SdSave.Record(r.Update);   // (signed in: saveSquishdoku)
            Apply(r.Update);
        }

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
            _lostCell = cell;
            StopInterval();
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

        // ---- the rescue: Blitz's save card (SdBlitzCards.Save, its price and server path) -----------------------------------
        const double SAVE_TIME_MS = 30000;
        bool _adUsed, _saving;
        int _gemSaves, _lostCell = -1;
        double _extraMs;
        string _saveErr, _lost, _saveKey;

        SdBlitzCards.SaveState SaveState() => new SdBlitzCards.SaveState
        {
            Reason = _lost == "timeup" ? "time" : "mistake",
            Title = _lost == "timeup" ? "TIME'S UP!" : "OUT OF HEARTS!",
            Question = "Save this level and keep going?",
            Sub = _lost == "timeup" ? "+30 seconds on the clock" : "+1 heart back",
            EndLabel = "NO THANKS",
            AdUsed = _adUsed, AdReady = AdReady(), AdsFree = AdsFree, Gems = Gems(), Price = Levels.BlitzSaveGems(_gemSaves),
            Saving = _saving, Error = _saveErr,
        };
        static string KeyOf(SdBlitzCards.SaveState st) => $"{st.AdUsed}{st.AdReady}{st.Gems}{st.Price}{st.Saving}{st.Error}";

        void OpenSave()
        {
            if (Phase != "save") return;
            var st = SaveState();
            _saveKey = KeyOf(st);
            _saveCard = OpenCard(SdBlitzCards.Save(W, H, st, () => AsInput(SaveByAd), () => AsInput(SaveByGems), () => AsInput(NoThanks)), 1);
            // (the ad's readiness and the gems, looked at 4 times a second while it's up, not every frame)
            _tk.ClearTimeout(_poll);
            _poll = _tk.SetTimeout(Poll, 250);
        }
        int _poll = -1;
        void Poll() { _poll = -1; if (Phase != "save") return; RefreshSave(); _poll = _tk.SetTimeout(Poll, 250); }

        void RefreshSave()
        {
            if (!(_saveCard is BroadCard card) || !card.Shown) return;
            var st = SaveState();
            var key = KeyOf(st);
            if (key == _saveKey) return;
            _saveKey = key;
            ((ButtonRowItem)card.Items[card.Items.Count - 1]).SetRow(SdBlitzCards.SaveRow(st, () => AsInput(SaveByAd), () => AsInput(SaveByGems), () => AsInput(NoThanks)));
            card.Relayout();
        }

        void NoThanks()
        {
            if (Phase != "save" || _saving) return;
            Close(ref _saveCard);
            Fail();
        }

        void SaveByAd()
        {
            if (Phase != "save" || _adUsed) return;
            void Back() => AsInput(() => { _adUsed = true; GoOn(); });
            if (AdsFree) Back(); else ShowAd(Back);
        }

        void SaveByGems()
        {
            if (Phase != "save" || _saving) return;
            _saveErr = null;
            if (SdSave.BlitzSave != null) { SaveByGemsOnServer(); return; }
            var err = SpendGems(Levels.BlitzSaveGems(_gemSaves));
            if (err == null) { _gemSaves++; GoOn(); }
            else { _saveErr = err == "not_enough_gems" ? "Not enough gems" : "Couldn't reach the server. Try again?"; RefreshSave(); }
        }

        // signed in (SdBlitz's): SAVING… while the `squad` callable takes the gems; then on, or the card's error
        async void SaveByGemsOnServer()
        {
            _saving = true;
            RefreshSave();
            int price = Levels.BlitzSaveGems(_gemSaves);
            string err;
            try { err = await SdSave.BlitzSave(_gemSaves); }
            catch (Exception e) { err = e.Message ?? "error"; }
            if (err == null)
            {
                Profile["gems"] = (double)Math.Max(0, Gems() - price);
                _gemSaves++;
                if (Phase == "save") AsInput(GoOn); else _saving = false;
                return;
            }
            _saving = false;
            _saveErr = err == "not_enough_gems" ? "Not enough gems" : "Couldn't reach the server. Try again?";
            RefreshSave();
        }

        // saved: out of hearts, one comes back (the wrong cell gets its ✕); out of time, 30 s more; everyone perks up
        void GoOn()
        {
            if (Phase != "save") return;
            _saving = false;
            Close(ref _saveCard);
            Snd.Play("sd_revive");
            Snd.Win();
            if (_lost == "nohearts")
            {
                _heartsLost = Math.Max(0, Spec.Hearts - 1);
                HeartsChanged();
                if (_lostCell >= 0 && !_board.IsPlaced(_lostCell)) { _marks.Add(_lostCell); SetMark(_lostCell, true); }
            }
            else
            {
                _extraMs += SAVE_TIME_MS;
                _limit += SAVE_TIME_MS;
                _lastSecond = -1;
            }
            _lost = null; _lostCell = -1;
            _board.CheerUp();
            _buddyB.Calm();
            BuddyReact("start");
            Phase = "play";
            ClockResume();
            Effect(StartInterval);
            Hud();
        }

        /// <summary>The save card's state (tests): its ad used, the gem saves made.</summary>
        public bool AdUsed => _adUsed;
        public int GemSaves => _gemSaves;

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

        // a hold on a cushion (SdBoard's long press, 380 ms): its ✕ pops in or out with a bump of the cushion; a firmer buzz
        // than a tap's says the hold took, and no tap follows it (the user, 2026-12-12: hold marks, tap places)
        void OnHold(int cell) => Snd.Place();

        void OnTap(int cell)
        {
            if (Phase != "play") return;
            // (a tap on a ✕ clears it, as a hold would: a ✕ is the player's note that a creature can't go there, so a stray
            // tap on one never costs a heart)
            if (_marks.Contains(cell) || _board.IsMarked(cell)) { OnMark(cell, false); _board.Nudge(cell); return; }
            int n = Spec.N, r = cell / n, c = cell % n;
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
                // a heart goes, and the last one ends the try (the save card first)
                if (Spec.Hearts > 0 && !DevTools.God)   // (Developer mode's god mode: no heart goes)
                {
                    _heartsLost++;
                    HeartsChanged();
                    Later(160, () => Snd.Play("fs_heart"));
                    if (_heartsLost >= Spec.Hearts) { OutOfHearts(cell); return; }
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

        // ---- HINT (2026-12-15, the user: hint buttons in Squishdoku too; a level's first for a rewarded ad, free with Remove
        // Ads, each one after for gems: HintKit's HintOffer; no star lost for it) -----------------------------------------------
        readonly global::SquishSquad.Games.Shared.HintOffer _hints = new global::SquishSquad.Games.Shared.HintOffer();
        SdLayer _hintLip, _hintFace, _hintTv;
        global::SquishSquad.Games.Shared.HintArt _hintArt;
        string _hintLook;
        bool _hintPress;
        const float HintMaxW = 120;
        float HintX => W - 12 - (_hintArt?.W ?? HintMaxW);
        float HintY => H - 10 - (_hintArt?.H ?? 50);
        bool InHint(float x, float y) => _hintArt != null && x >= HintX - 6 && x <= HintX + _hintArt.W + 6 && y >= HintY - 6 && y <= HintY + _hintArt.H + 6;

        void AskHint()
        {
            if (Phase != "play") return;
            _hints.Press(AdsFree, AdReady, back => ShowAd(() => AsInput(back)), Profile, () => Later(200, GiveHint), SayShort);
        }

        // the hint: a creature where it goes, in the first row still without one (a ✕ there cleared first)
        void GiveHint()
        {
            if (Phase != "play") return;
            int n = Spec.N;
            for (int r = 0; r < n; r++)
            {
                int cell = r * n + Spec.Puzzle.Solution[r];
                if (_board.IsPlaced(cell)) continue;
                if (_marks.Contains(cell) || _board.IsMarked(cell)) { _marks.Remove(cell); SetMark(cell, false); }
                _board.Place(cell);
                Snd.Play("sd_place");
                Snd.Place();
                BuddyReact("right", 1);
                _placedCount++;
                if (_placedCount == n) Solved(cell);
                Hud();
                return;
            }
        }

        // a short word over the board ("Not enough gems", "The ad is loading…"): the banner, smaller and quicker
        void SayShort(string text)
        {
            _bannerShown = true;
            var (svg, bw, bh) = SdArt.Banner(text, null);
            _bannerL.Set(svg, bw, bh, 8);
            _bannerPop.SetValue(0.55);
            Animated.Spring(_bannerPop, Fx.Spring(1, 5, 120)).Start();
            _bannerFade.SetValue(1);
            Animated.Timing(_bannerFade, new TimingConfig { ToValue = 0, Duration = 400, Delay = 900, UseNativeDriver = true }).Start();
        }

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
            _pauseCard = OpenCard(new CardView(SdCards.PauseCard(W, H, Resume, Exit)), 0);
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

        // the result card's NEXT: on, unless the next level opens a room the player hasn't the stars for (StarGate): then
        // the gate's card over the result (REPLAY for more stars, or the MAP)
        void NextOrGate()
        {
            var msg = _lv < Levels.LevelCount ? GateMessage?.Invoke(_lv + 1) : null;
            if (msg == null) { Next(); return; }
            Snd.Play("sd_wrong");
            Close(ref _gateCard);
            _gateCard = OpenCard(SdCards.GateCard(W, H, msg, Restart, Exit), 3);
        }
        void Exit()
        {
            // (left while the board drooped or the save card was up: the loss counts, as the fail card's would)
            if (Phase == "out" || Phase == "save") { Phase = "left"; RecordLoss(); }
            ClockPause();
            ClearTimers();
            StopInterval();
            OnExit?.Invoke(_unlocked);
        }

        /// <summary>BackHandler: playing pauses; the save card: NO THANKS; anything else leaves.</summary>
        public void Back() => AsInput(() => { if (Phase == "play") PauseNow(); else if (Phase == "save") NoThanks(); else Exit(); });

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
        ICardView _pauseCard, _timeUpCard, _resultCard, _saveCard, _gateCard, _newsCard;

        /// <summary>Tests: no new-difficulty card (the level starts at once).</summary>
        public bool ShowNews = true;
        /// <summary>A new difficulty's card is up (tests).</summary>
        public bool NewsUp => _newsCard != null;

        // a bigger board's card (the user, 2026-12-16), the first time its level is played: the board waits under it, the
        // clock starts with GOT IT! (saved: sdk.news.<key>, so once)
        void OpenNews(string key, Action then)
        {
            int lv = _lv;
            var (title, line) = Levels.NewsText(key);
            Snd.Play("sd_mode");
            _newsCard = OpenCard(new CardView(TwistShotCard.Build(W, H, TwistShotCard.NewAt(lv), title, "Squishdoku/twists/" + key, line, () => AsInput(() =>
            {
                if (_newsCard == null || lv != _lv) return;
                Close(ref _newsCard);
                var met = new Dictionary<string, object> { { Levels.NewsField(key), true } };
                Apply(met);
                SdSave.Record(met);
                Snd.Play("sd_go");
                then();
            }))), 1);
        }
        // PauseCard, the save card and TimeUpCard, ResultCard, the gate's card: later over earlier
        readonly List<(ICardView card, int rank)> _cards = new List<(ICardView, int)>();
        public IEnumerable<ICardView> Cards { get { foreach (var c in _cards) yield return c.card; } }
        bool CardOpen { get { foreach (var c in _cards) if (c.card.Visible) return true; return false; } }

        ICardView OpenCard(ICardView c, int rank)
        {
            int at = _cards.Count;
            while (at > 0 && _cards[at - 1].rank > rank) at--;
            _cards.Insert(at, (c, rank));
            c.Show();
            return c;
        }
        static void Close(ref ICardView c, bool emptied = false) { c?.Hide(emptied); c = null; }

        void OpenTimeUp(int hearts) => _timeUpCard = OpenCard(new CardView(SdCards.TimeUpCard(W, H, hearts, _score[0]?.Picture, Restart, Exit)), 1);
        void OpenResult(SdCards.Result res)
        {
            var pics = new string[3];
            for (int i = 0; i < 3; i++) pics[i] = _score[i]?.Picture;
            // the score creatures' rigs: the live characters in their place (RegularGame.js keys, roster.js keyOfUri)
            var keys = new string[3];
            for (int i = 0; i < 3; i++) keys[i] = _score[i]?.Key;
            _resultCard = OpenCard(new CardView(SdCards.ResultCard(W, H, res, pics, _lv >= Levels.LevelCount, NextOrGate, Restart, Exit, keys)), 2);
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
                case "save": Phase = "save"; ClockPause(); _lost = "nohearts"; OpenSave(); break;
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
        /// <summary>The board now (the host decodes its stills ahead).</summary>
        public SdBoard BoardView => _board;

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
                OnHold = OnHold,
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
        SdLayer _room, _tagL, _pillL, _cribLip, _cribFace, _glowL, _barL, _barText, _bannerL;
        int _tagLv = -1, _pillHearts = -1;
        long _barQ = long.MinValue; double _barWq = double.NaN; string _barLabel; bool _barWarn;
        // (2026-12-12, the user: "instead of showing the 3 creatures next to the timer, present the hearts") the pill's
        // hearts (a mistake empties one) where the score creatures were, and the clock's ticks at the score times
        readonly SdLayer[] _heartF = new SdLayer[Levels.Hearts], _heartE = new SdLayer[Levels.Hearts], _markerL = new SdLayer[2];
        readonly AnimatedValue[] _heartT = new AnimatedValue[Levels.Hearts];
        readonly bool[] _heartOn = new bool[Levels.Hearts];
        readonly AnimatedValue _glowOn = new AnimatedValue(0);
        KeyLoop _glowPulse, _warnPulse;
        bool _perfectProp, _scoreMounted;
        readonly AnimatedValue[] _markerV = { new AnimatedValue(0), new AnimatedValue(0) };
        bool[] _markerGone = new bool[2];
        bool _markersOn;
        string _roomKey, _icon;
        readonly SdBuddy _buddyB;
        // the PERFECT run's glow: behind the clock
        const float GLOW_W = SdArt.TopBarW + 24, GLOW_H = 30;

        void BuildFixed()
        {
            _room = new SdLayer("room");
            _tagL = new SdLayer("level tag");
            _pillL = new SdLayer("top pill");
            _cribLip = new SdLayer("crib lip"); _cribFace = new SdLayer("crib face");
            _glowL = new SdLayer("glow").Set(SdArt.Glow(GLOW_W, GLOW_H), GLOW_W, GLOW_H, 0);
            // (a heart lost leaves its slot: a dim heart on the wood)
            string heart = SdArt.PlaqueHeart(SdArt.HeartSize), slot = SdArt.HeartEmpty(SdArt.HeartSize, "rgba(107,68,38,0.3)");
            for (int i = 0; i < _heartF.Length; i++)
            {
                _heartT[i] = new AnimatedValue(1);
                _heartF[i] = new SdLayer("heart " + i).Set(heart, SdArt.HeartSize, SdArt.HeartSize, 1);
                _heartE[i] = new SdLayer("heart slot " + i).Set(slot, SdArt.HeartSize, SdArt.HeartSize, 1);
            }
            var tick = SdArt.Tick();
            for (int i = 0; i < 2; i++) _markerL[i] = new SdLayer("marker " + i).Set(tick, 3, 14, 1);
            _barL = new SdLayer("timer bar"); _barText = new SdLayer("timer label");
            _bannerL = new SdLayer("banner");
            _hintLip = new SdLayer("hint lip"); _hintFace = new SdLayer("hint face"); _hintTv = new SdLayer("hint tv");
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

        // a new level: the hearts are all back
        void ScoreRowNewGame()
        {
            _scoreMounted = true;
            SetPerfectProp(PerfectProp);
            _markersOn = false;
            for (int i = 0; i < _heartT.Length; i++) { _heartOn[i] = true; _heartT[i].SetValue(1); }
        }

        void HeartsChanged()
        {
            for (int i = 0; i < _heartT.Length; i++)
            {
                bool on = i < Spec.Hearts - _heartsLost;
                if (on == _heartOn[i]) continue;
                _heartOn[i] = on;
                // (a heart back, saved: it pops in again)
                if (on) { _heartT[i].SetValue(0); Animated.Spring(_heartT[i], Fx.Spring(1, 4.5, 160)).Start(); }
                else Animated.Sequence(Animated.Timing(_heartT[i], T(1.6, 120, null)), Animated.Spring(_heartT[i], Fx.Spring(0, 5, 120))).Start();
            }
        }

        /// <summary>What the HUD shows follows the state (as React renders it): the left column, the stars falling off, the
        /// markers, the warning pulse.</summary>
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
            if (_tagLv != _lv) { _tagLv = _lv; int tier = Math.Max(0, Math.Min(SdArt.TIER_NAMES.Length - 1, Spec.Tier)); var (tag, tw) = SdArt.LevelTitle("Level " + _lv, SdArt.TIER_NAMES[tier], SdArt.TIER_COLORS[tier]); _tagL.Set(tag, tw, SdArt.LevelTitleH, 2); }
            if (_pillHearts != Spec.Hearts) { _pillHearts = Spec.Hearts; float pw = SdArt.PillW(Spec.Hearts); _pillL.Set(SdArt.Pill(pw), pw, SdArt.PillH, 2); }
            var icon = Phase == "play" ? "pause" : "back";
            if (icon != _icon)
            {
                _icon = icon;
                _cribLip.Set(_xml($"crib-{icon}-lip"), 48, 48, 2);
                _cribFace.Set(_xml($"crib-{icon}-face"), 48, 52, 2);
            }
            // the score times' ticks show on the clock once the PERFECT run is gone (and fade with a mistake: it pays 1 ★)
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
            }
            _markersOn = markers;
            // the last seconds' pulse
            bool warnOn = _warn;
            if (warnOn && _warnPulse == null) { _warnPulse = new KeyLoop(500, KeyLoop.PHASE, TRIANGLE); _warnPulse.Mount(); }
            else if (!warnOn && _warnPulse != null) { _warnPulse.Unmount(); _warnPulse = null; }
            // the HINT's look: the ad's gold with its TV rocking, then the gems' cyan, dimmed while not now
            string hl = _hints.Look + (Phase != "play" || _hints.Paying ? "-off" : "");
            if (hl != _hintLook)
            {
                _hintLook = hl;
                _hintArt = global::SquishSquad.Games.Shared.HintArt.Make(_hints.Look, HintMaxW, 17, hl.EndsWith("-off", StringComparison.Ordinal));
                _hintLip.Set(_hintArt.Lip, _hintArt.W, _hintArt.RingH, 2);
                _hintFace.Set(_hintArt.Face, _hintArt.W, _hintArt.RingH, 2);
                if (_hintArt.Tv != null) _hintTv.Set(_hintArt.Tv, _hintArt.TvSize, _hintArt.TvSize, 3);
            }
            if (_label != _barLabel || _warn != _barWarn || _barText.Markup == null) { _barLabel = _label; _barWarn = _warn; _barText.Set(SdArt.BarText(_label, _warn, SdArt.TopBarW), SdArt.TopBarW, SdArt.BarH, 2); }
        }

        // ---- the banner: LEVEL n pops (PopIn from 2, twist -6), then fades up and away (FadeAway) -------------------------------
        readonly AnimatedValue _bannerPop = new AnimatedValue(0), _bannerFade = new AnimatedValue(1);
        static readonly Interpolator PopOp = Fx.Lerp(new[] { 0, 0.2, 1 }, new[] { 0.0, 1, 1 }, true);

        void ShowBanner()
        {
            _bannerShown = true;
            // (the first level: the hearts and the hold, 2026-12-12)
            bool hearts = _lv == 1;
            var (svg, bw, bh) = SdArt.Banner($"LEVEL {_lv}", hearts ? new[] { $"{Spec.Hearts} HEARTS: A MISTAKE COSTS ONE", "HOLD A CUSHION TO MARK ✕" } : null);
            _bannerL.Set(svg, bw, bh, 8);
            _bannerPop.SetValue(0);
            Animated.Spring(_bannerPop, Fx.Spring(1, 5, 120)).Start();
            _bannerFade.SetValue(1);
            Animated.Timing(_bannerFade, new TimingConfig { ToValue = 0, Duration = 400, Delay = hearts ? 2400 : 750, UseNativeDriver = true }).Start();
        }

        // ---- the buddy (Buddy.js, SdBuddy): hops on a right creature, shakes at a mistake, a word for most moments ------------
        void BuddyReact(string kind, int n = 0) => _buddyB.React(kind, n);

        // =====================================================================================================================
        // ---- every frame: where everything is, in paint order ---------------------------------------------------------------
        static Interpolator L(double[] i, double[] o, bool clamp = false) => Fx.Lerp(i, o, clamp);
        static readonly Interpolator MarkOp = L(new[] { 0, 0.8, 1 }, new[] { 1.0, 1, 0 });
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
            // (held: the whole crib button, lip and face, 48 x 52, shrinks to 0.92 about its centre)
            var crib = Affine.Translate(SdArt.CribX, SdArt.CribY) * Fx.Pressed(48, 52, _cribPress ? 1 : 0);
            _cribLip.Transform = crib * Affine.Translate(0, 4);
            _cribFace.Transform = crib;
            o.Add(_cribLip); o.Add(_cribFace);
            _tagL.Transform = Affine.Translate(SdArt.LevelTagX, SdArt.LevelTitleY);
            o.Add(_tagL);
            // the top centre pill: the hearts, the clock (the PERFECT run's glow behind it)
            int hearts = Spec?.Hearts ?? 0;
            float px = SdArt.PillX(AreaX, AreaW, hearts);
            _pillL.Transform = Affine.Translate(px, SdArt.TopY);
            o.Add(_pillL);
            for (int i = 0; i < _heartF.Length && i < hearts; i++)
            {
                float hx = SdArt.TopHeartX(px, i);
                _heartE[i].Transform = Affine.Translate(hx, SdArt.TopHeartY);
                o.Add(_heartE[i]);
                double t = _heartT[i].GetValue(), k = HeartK.Evaluate(t);
                _heartF[i].Transform = Affine.Translate(hx, SdArt.TopHeartY) * About(SdArt.HeartSize, SdArt.HeartSize, Affine.ScaleBy(k, k));
                _heartF[i].Opacity = (float)HeartOp.Evaluate(t);
                if (_heartF[i].Opacity > 0) o.Add(_heartF[i]);
            }
            float barX = SdArt.TopBarX(px, hearts);
            double glow = _glowOn.GetValue() * (_glowPulse?.Value ?? 1);
            if (glow > 0.001)
            {
                _glowL.Transform = Affine.Translate(barX + (SdArt.TopBarW - GLOW_W) / 2, SdArt.TopBarY + (SdArt.BarH - GLOW_H) / 2 + 2) * About(GLOW_W, GLOW_H, Affine.ScaleBy(0.9 + 0.12 * glow, 1));
                _glowL.Opacity = (float)glow;
                o.Add(_glowL);
            }
            double warn = _warnPulse?.Value ?? 0, frac = _frac.GetValue();
            // (2026-11-29: its markup made only when its step changes: it was made every frame, then found unchanged)
            long bq = SdArt.BarStep(frac, SdArt.TopBarW); double wq = Math.Round(warn * 50);
            if (bq != _barQ || wq != _barWq || _barL.Markup == null) { _barQ = bq; _barWq = wq; _barL.Set(SdArt.Bar(bq / SdArt.BarSteps(SdArt.TopBarW), wq / 50, SdArt.TopBarW), SdArt.TopBarW, SdArt.BarH, 2); }
            var bar = Affine.Translate(barX, SdArt.TopBarY) * About(SdArt.TopBarW, SdArt.BarH, Affine.ScaleBy(1 + 0.04 * warn, 1 + 0.04 * warn));
            _barL.Transform = bar;
            o.Add(_barL);
            if (_markersOn)
            {
                double limit = Spec.LimitMs + _extraMs;
                for (int i = 0; i < 2; i++)
                {
                    double v = _markerV[i].GetValue();
                    if (v >= 1) continue;
                    // (the groove: 4.5 dp in from each end; a tick 14 tall in the 16 dp groove)
                    double mx = 4.5 + (SdArt.TopBarW - 9) * (1 - (i == 0 ? Spec.AMs : Spec.BMs) / limit);
                    _markerL[i].Transform = bar * Affine.Translate(mx - 1.5, 10);
                    _markerL[i].Opacity = (float)MarkOp.Evaluate(v);
                    if (_markerL[i].Opacity > 0) o.Add(_markerL[i]);
                }
            }
            _barText.Transform = bar;
            o.Add(_barText);
            // the HINT at the bottom right (12 in, 10 up), its TV rocking (±9°, 2.6 s)
            if (_hintArt != null && !hidden)
            {
                var face = Affine.Translate(HintX, HintY) * Fx.Pressed(_hintArt.W, _hintArt.H, _hintPress ? 1 : 0);
                _hintLip.Transform = face * Affine.Translate(0, _hintArt.H - _hintArt.RingH);
                _hintFace.Transform = face;
                o.Add(_hintLip); o.Add(_hintFace);
                if (_hintArt.Tv != null)
                {
                    float ts = _hintArt.TvSize;
                    _hintTv.Transform = face * Affine.Translate(_hintArt.TvX, _hintArt.TvY) * About(ts, ts, Affine.Rotate(global::SquishSquad.Games.Shared.HintArt.TvTurn(_tk.Now)));
                    o.Add(_hintTv);
                }
            }
            // the buddy on the floor, bottom left, its words above it (its rig held while a card is open)
            _buddyB.Layers(SdArt.BuddyX, SdArt.BuddyY(H), o, 1, CardOpen || hidden);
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
            if (InHint(x, y) && Phase != "paused") { _hintPress = true; return; }
            if (x >= AreaX && x < AreaX + AreaW && !(Phase == "paused") && _board != null) { _onBoard = true; _board.Down(x - AreaX, y); }
        }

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
            if (_hintPress) { _hintPress = false; if (InHint(x, y)) AskHint(); return; }
            if (_onBoard) { _onBoard = false; _board.Up(); }
        }

        /// <summary>A press of HINT as a finger would (tests).</summary>
        public void TapHint() { if (_hintArt == null) return; float x = HintX + _hintArt.W / 2, y = HintY + _hintArt.H / 2; Down(x, y); Up(x, y); }

        /// <summary>A tap on cell `cell` as a finger would (tests).</summary>
        public void TapCell(int cell)
        {
            var q = _board.B.Project(cell % Spec.N + 0.5, cell / Spec.N + 0.5);
            Down((float)(AreaX + q.X), (float)q.Y);
            Up((float)(AreaX + q.X), (float)q.Y);
        }

        /// <summary>A hold on cell `cell` as a finger would (tests): down, `ms` (the long press: 380) on the clock, up.</summary>
        public void HoldCell(int cell, double ms = 420)
        {
            var q = _board.B.Project(cell % Spec.N + 0.5, cell / Spec.N + 0.5);
            Down((float)(AreaX + q.X), (float)q.Y);
            _tk.Tick(_tk.Now + ms);
            Up((float)(AreaX + q.X), (float)q.Y);
        }

        public bool IsPlaced(int cell) => _board.IsPlaced(cell);
        public bool IsMarked(int cell) => _board.IsMarked(cell);
        public int ScoreLeft => _left;
        public bool Perfect => _perfect;
        public int HeartsLost => _heartsLost;
        /// <summary>The buddy's live move now (null: no rig), for the tests.</summary>
        public string BuddyMove => _buddyB.RigMove;
    }
}
