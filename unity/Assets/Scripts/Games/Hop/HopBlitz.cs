// Squish Hop's BLITZ MODE as develop's src/hop/Game.js plays it with `blitz` (the same HopLevel, these are its Blitz
// branches; 2026-11-16, the user: "the same thing" as Squishdoku's): fresh small boards (Blitz.BlitzSpec, blitz.js) one
// after another in the Dance Room, each on its own short clock. No UNDO, RESTART or hints.
//   rules      each time BLITZ MODE opens (the user, 2026-12-12), its instructions card first (HopHowTo.Blitz: the clock,
//              CLEARED and BEST, what ends the run, the save): START (or QUIT, or back)
//   countdown  the run opens with 3, 2, 1, GO! (700 ms apart from 200, Ui/Blitz Countdown over the board): the first
//              board drops in on GO, its clock starts 760 ms after GO
//   intro      every later board drops in at once with BOARD n (under the clock); its clock starts 760 ms later
//   play       a hop that leaves no full clear (the solver checks after every hop), getting stuck, or the clock running
//              out stops the run (held): the hopper droops, looks about and sways sadly, the save card 1000 ms later (the clock: 900): SAVE IT once
//              with a rewarded ad (free with Remove Ads), SAVE FOR gems (each save twice the last, functions/squad.js
//              blitzSave), END RUN. Saved: the hops since the last spot a full clear was possible from are taken back
//              (stuck: at least one), the clock running on; after the clock, from where it stood with the board's clock
//              started again
//   won        the ★: the happy jumps (900 ms), CLEARED goes up 300 ms later, the next board at 1100
//   over       END RUN: GAME OVER, the boards cleared and what they paid (Blitz.AfterBlitz), confetti for a new best;
//              PLAY AGAIN (a new run, its own seed) / QUIT
//   The back button while playing pauses (the shared pause card: RESUME / QUIT). Leaving or starting over in the middle of
//   a run pays out what it cleared.
// The HUD in Blitz: "Blitz Mode", CLEARED n and BEST n (NEW BEST in gold once beaten) in the left column; the board's
// clock at the top middle over the board (the user, 2026-12-12: "like Squishdoku's"; no "1 MISTAKE = GAME OVER" line any
// more, the instructions card says it), its bar a strip of the Dance Room's floor on the HUD's brown glass (HopArt
// ClockBase and the rest: the game's own art; drawn once, the time moved by transform and opacity). The cards are Squishdoku's (Overlays.js BlitzSaveCard / BlitzOverCard:
// Games/Squishdoku/SdBlitzCards); a regular level's rescue offer is the same save card (HopLevel.Intro.cs).
// No UnityEngine here.
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Audio;
using SquishSquad.Games.Squishdoku;
using SquishSquad.Ui;
using SquishSquad.Ui.Blitz;
using SquishSquad.Ui.Cards;
using SquishSquad.Vector;

namespace SquishSquad.Games.Hop
{
    public sealed partial class HopLevel
    {
        public const float BlitzRightW = 150;
        const double HURRY_MS = 5000;   // the last seconds of a board's clock tick
        const float BAR_W = HopArt.ClockW;
        // the clock's glass at the top middle: 8 down, the bar in it 12 in and 7 down
        const float CLOCK_Y = 8, CLOCK_GW = BAR_W + 24, CLOCK_GH = HopArt.ClockH + 14;

        // ---- the host's (and the tests') ------------------------------------------------------------------------------
        /// <summary>Run `run`'s seed for its boards (Game.js: (Date.now() ^ Math.imul(run + 1, 2654435761)) | 0); tests hand
        /// in the app's.</summary>
        public Func<int, int> SeedOf = run => unchecked((int)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() ^ (run + 1) * (int)2654435761u);
        /// <summary>Whether the run's record and pay go into Profile (the app's `uid`).</summary>
        public bool Save = true;
        /// <summary>A rewarded ad, then `back` once it's earned (Ui/AdHook).</summary>
        public Action<Action> ShowAd = back => AdHook.Show(back);
        public bool IsBlitz => _blitz;
        /// <summary>Blitz: the card up ("save", "over") or null.</summary>
        public string BlitzCard => _blitzCard;
        public int Cleared => _cleared;
        public int Idx => _idx;
        public bool ClockRunning => _clk != null && _clk.Running;
        public double ClockLeft => _clk == null ? 0 : _clk.Limit - _clk.Elapsed;
        /// <summary>When the countdown's timers were set (tests line the app's up with it); -1 before.</summary>
        public double CountdownAt { get; private set; } = -1;
        public int GemSaves => _gemSaves;
        /// <summary>The hops made on this board (tests).</summary>
        public int MovesMade => G.Moves.Count;
        /// <summary>Where the hopper stands and the board's state (tests: a hop that leaves no full clear).</summary>
        public HopState State => G.St;
        public bool AdUsed => _adUsed;

        readonly bool _blitz;
        int _run, _idx, _seed, _cleared, _gemSaves, _interval = -1, _lastSecond = -1;
        bool _runStarted, _runEnded, _adUsed, _saving, _warn;
        string _blitzCard, _failReason = "mistake", _saveErr, _label = "";
        SdClock _clk;
        Countdown _countdown;
        BroadCard _saveCard, _overCard;
        readonly List<ICardView> _bcards = new List<ICardView>();
        HopLayer _glassL, _barL, _barTextL;
        readonly Dictionary<CardLayer, (HopLayer layer, int version)> _cdLayers = new Dictionary<CardLayer, (HopLayer, int)>();
        KeyLoop _warnLoop;

        bool BoardHidden => _blitz && (_paused || (_countdown?.Value != null && _countdown.Value != "GO!"));

        void BlitzInit()
        {
            _clk = new SdClock(_tk);
            _countdown = new Countdown();
            _seed = SeedOf(_run);
        }

        // okAt[k] for the k-th hop (Game.js G.okAt[G.moves.length] = G.feasible)
        void SetOkAt(int k, bool ok)
        {
            while (G.OkAt.Count <= k) G.OkAt.Add(false);
            G.OkAt[k] = ok;
        }

        // ---- a new board (the go effect with `blitz`) ----------------------------------------------------------------------
        // no hops until the board's clock starts; the run's first board drops in on GO
        void BlitzGo()
        {
            _phase = "intro";
            _warn = false;
            _lastSecond = -1;
            _label = Squishdoku.Levels.Clock(_spec.Ms);
            _clk.Reset();
            StopInterval();
            void StartClock()
            {
                _runStarted = true;
                _phase = "play";
                _clk.Start(_spec.Ms);
                StartInterval();
                _hudKey = null;
            }
            if (!_runStarted)
            {
                // (opening Blitz: its instructions card first, HopLevel.Intro.cs; PLAY AGAIN goes straight to the countdown)
                if (!_blitzIntroSeen) ShowBlitzIntro();
                else Countdown();
            }
            else
            {
                Enter();
                // (2026-12-12: just BOARD n, under the clock at the top middle, which shows its time now; its size and clock
                // chips would hang over the board's first row there)
                Say($"BOARD {_spec.Lv}", hold: 700);
                Later(760, StartClock);
            }
        }

        // the run's 3, 2, 1, GO!: the first board drops in on GO, its clock starts 760 ms after it
        void Countdown()
        {
            CountdownAt = _tk.Now;
            var steps = new[] { "3", "2", "1", "GO!" };
            for (int i = 0; i < steps.Length; i++)
            {
                var v = steps[i];
                Later(200 + i * 700, () =>
                {
                    _countdown.Set(v);
                    Snd.Play(v == "GO!" ? "sd_go" : "sd_count");
                    Snd.Tick();
                    if (v == "GO!") Enter();
                });
            }
            Later(200 + 4 * 700, () => _countdown.Set(null));
            Later(200 + 3 * 700 + 760, () =>
            {
                _runStarted = true;
                _phase = "play";
                _clk.Start(_spec.Ms);
                StartInterval();
                _hudKey = null;
            });
        }

        // the board's clock (its last seconds tick; at 0, TIME'S UP)
        void StartInterval()
        {
            StopInterval();
            Action tick = null;
            tick = () =>
            {
                _interval = _tk.SetTimeout(tick, 150);
                if (_phase != "play" || _paused) return;
                double rest = _clk.Limit - _clk.Elapsed;
                _label = Squishdoku.Levels.Clock(rest);
                int sec = (int)Math.Ceiling(rest / 1000);
                if (rest <= HURRY_MS && rest > 0 && sec != _lastSecond)
                {
                    _lastSecond = sec;
                    Snd.Play("sd_tick", rate: sec <= 3 ? 1.3 : 1);
                    _warn = true;
                }
                if (rest <= 0) TimeUp();
            };
            _interval = _tk.SetTimeout(tick, 150);
        }
        void StopInterval() { if (_interval >= 0) _tk.ClearTimeout(_interval); _interval = -1; }

        // one more cleared; on to the next board (Game.js win with `blitz`)
        void BlitzCleared()
        {
            int i = _idx;
            _runCleared = i + 1;
            Later(300, () =>
            {
                _cleared = i + 1;
                Snd.Play("sd_pip", rate: 0.9 + Math.Min(12, i) * 0.05);
                _hudKey = null;
            });
            Later(1100, () =>
            {
                Snd.Play("sd_blitzNext");
                _idx = i + 1;
                NextBoard();
            });
        }
        int _runCleared;

        void NextBoard()
        {
            BuildLevel();
            NewGo();
        }

        // ---- a mistake or the clock, the save, GAME OVER -------------------------------------------------------------------

        void BlitzMistake(string why)
        {
            _clk.Pause();
            G.Over = true;
            G.Busy = false;
            _phase = "held";
            _warn = false;
            Snd.Play("sd_wrong");
            Snd.Wrong();
            Sadden();
            Later(1000, () => OfferSave(why));
        }

        // the board's clock ran out (not mid-hop: a hop under way still counts)
        void TimeUp()
        {
            if (G.Busy || G.Over || _phase != "play") return;
            _clk.Pause();
            G.Over = true;
            _phase = "held";
            _warn = false;
            Snd.Play("sd_timeUp");
            Snd.Wrong();
            Sadden();
            Later(900, () => OfferSave("time"));
        }

        int Gems() => (int)(Profile.TryGetValue("gems", out var g) && g is double d ? d : 0);

        // (a regular level's rescue: the level, and why it's stuck: the ★ shut next to it, or nowhere at all)
        SdBlitzCards.SaveState SaveState() => new SdBlitzCards.SaveState
        {
            Reason = _failReason, Unit = _blitz ? "board" : "level", Board = _blitz ? _idx + 1 : _lv, Cleared = _cleared, AdUsed = _adUsed, AdReady = AdReady, AdsFree = AdsFree,
            Gems = Gems(), Price = Squishdoku.Levels.BlitzSaveGems(_gemSaves), Saving = _saving, Error = _saveErr,
            Why = _failReason == "mistake" ? $"That hop left {(_room.Dance ? "tile" : "cushion")}s you can't clear."
                : _failReason != "stuck" ? null
                : !_blitz && Array.IndexOf(_board.Nbrs[_view.Cur], _board.Goal) >= 0 && Math.Max(0, _view.Left - 1) > 0 ? "The ★ stays shut until every other cushion is cleared." : "Nowhere left to hop.",
        };

        void OfferSave(string reason)
        {
            _failReason = reason;
            _saveErr = null;
            _blitzCard = "save";
            var st = SaveState();
            _saveSeen = (st.AdUsed, st.AdReady, st.Gems, st.Price, st.Saving, st.Error);
            _saveCard = _blitz ? SdBlitzCards.Save(W, H, st, SaveByAd, SaveByGems, EndRun) : HopCards.RescueCard(W, H, st, SaveByAd, SaveByGems, NoThanks);
            OpenB(_saveCard);
        }
        (bool, bool, int, int, bool, string) _saveSeen;

        // the save card's row again when what it shows changed (the ad loading, SAVING…, an error); (2026-12-12) asked
        // without making anything while it's the same
        void RefreshSave()
        {
            if (_saveCard == null || !_saveCard.Shown || _blitzCard != "save") return;
            var now = (_adUsed, AdReady, Gems(), Squishdoku.Levels.BlitzSaveGems(_gemSaves), _saving, _saveErr);
            if (now.Equals(_saveSeen)) return;
            _saveSeen = now;
            var st = SaveState();
            ((ButtonRowItem)_saveCard.Items[_saveCard.Items.Count - 1]).SetRow(_blitz ? SdBlitzCards.SaveRow(st, SaveByAd, SaveByGems, EndRun) : HopCards.RescueRow(st, SaveByAd, SaveByGems, NoThanks));
        }

        void OpenB(ICardView c) { _bcards.Remove(c); _bcards.Add(c); c.Show(); }
        static void CloseB(ref BroadCard c) { c?.Hide(); c = null; }

        // The run goes on from the same board: after a mistake, back to the last spot a full clear was still possible
        // from, with the clock running on; after the clock ran out, from where it stood, with the board's clock started again.
        void GoOn()
        {
            _saving = false;
            _blitzCard = null;
            CloseB(ref _saveCard);
            Snd.Play("sd_revive");
            _lastSecond = -1;
            _warn = false;
            // (a regular level's rescue counts as a RETRY does for the stars: Engine.StarsFor)
            if (!_blitz) G.Takebacks += 1;
            CheerUp();
            G.Over = false;
            G.Queue = new List<Action>();
            if (_failReason != "time")
            {
                // (stuck: at least one hop back, even if the solver had given up on the spot it stopped at)
                int k = Math.Min(G.OkAt.Count - 1, _failReason == "stuck" ? G.Moves.Count - 1 : G.Moves.Count);
                while (k > 0 && !G.OkAt[k]) k--;
                k = Math.Max(0, k);
                if (k < G.Moves.Count)
                {
                    var target = G.Hist[k];
                    G.Hist.RemoveRange(k, G.Hist.Count - k);
                    G.Moves.RemoveRange(k, G.Moves.Count - k);
                    G.Busy = true;
                    RestoreTo(target, 280, () => { G.Busy = false; Drain(); });
                }
                if (G.OkAt.Count > k + 1) G.OkAt.RemoveRange(k + 1, G.OkAt.Count - k - 1);
                G.Feasible = true;
                Sync();
            }
            _phase = "play";
            if (_blitz)
            {
                if (_failReason == "time") _clk.Start(_spec.Ms);
                else _clk.Resume();
            }
            _hudKey = null;
        }

        void SaveByAd()
        {
            void Back() { _adUsed = true; GoOn(); }
            if (AdsFree) Back(); else ShowAd(Back);
        }

        void SaveByGems()
        {
            if (_saving) return;
            _saveErr = null;
            if (SdSave.BlitzSave != null) { SaveByGemsOnServer(); return; }
            // offline: the gems come off the game's copy of the profile
            int price = Squishdoku.Levels.BlitzSaveGems(_gemSaves), have = Gems();
            if (have < price) { _saveErr = "Not enough gems"; RefreshSave(); return; }
            Profile["gems"] = (double)(have - price);
            _gemSaves++;
            GoOn();
        }

        // signed in, Game.js saveByGems: SAVING… while the `squad` callable takes the gems (squad.blitzSave, the same move
        // as Squishdoku's); then on from the same board, or the card's error
        async void SaveByGemsOnServer()
        {
            _saving = true;
            RefreshSave();
            int price = Squishdoku.Levels.BlitzSaveGems(_gemSaves);
            string err;
            try { err = await SdSave.BlitzSave(_gemSaves); }
            catch (Exception e) { err = e.Message ?? "error"; }
            if (!_alive) return;
            if (err == null)
            {
                Profile["gems"] = (double)Math.Max(0, Gems() - price);
                _gemSaves++;
                if (_blitzCard == "save") GoOn(); else _saving = false;
                return;
            }
            _saving = false;
            _saveErr = err == "not_enough_gems" ? "Not enough gems" : "Couldn't reach the server. Try again?";
            RefreshSave();
        }

        // Pays the run out once (the boards it cleared) and saves the record. Also when the player quits or starts over in
        // the middle of a run, so cleared boards always count.
        AfterBlitzResult PayOut()
        {
            if (!_blitz || !_runStarted || _runEnded) return null;
            _runEnded = true;
            var outc = Blitz.AfterBlitz(Profile, _runCleared);
            if (Save) { HopSave.Paid(outc, Profile); Apply(outc.Update); }
            return outc;
        }

        // GAME OVER: the boards cleared, the best, and what they paid
        void EndRun()
        {
            _clk.Pause();
            G.Over = true;
            _phase = "held";
            int top = (int)Js.ToNumber(Levels.Record(Profile).BlitzTop);
            int n = _runCleared;
            var outc = PayOut();
            var res = new SdBlitzCards.OverResult
            {
                Cleared = n, Best = Math.Max(top, n), NewTop = outc?.NewTop ?? false,
                Coins = outc?.Coins ?? 0, Xp = outc?.Xp ?? 0, LevelUps = outc?.LevelUps?.Count ?? 0,
                Before = outc?.Before != null ? new XpLevel(outc.Before.Level, outc.Before.Into, outc.Before.Need) : (XpLevel?)null,
                After = outc?.After != null ? new XpLevel(outc.After.Level, outc.After.Into, outc.After.Need) : default,
            };
            _blitzCard = "over";
            CloseB(ref _saveCard);
            _overCard = SdBlitzCards.Over(W, H, res, Again, Leave, "board");
            OpenB(_overCard);
            if (res.NewTop)
            {
                Snd.Play("sd_blitzWin");
                Snd.Win();
                // (over the cards: the screen's quarters, 30 % down)
                for (int i = 0; i < 3; i++) { int k = i; Later(k * 300, () => Spray("confetti", W * (0.25 + 0.25 * k) - LeftW, H * 0.3, 1)); }
            }
            else
            {
                Snd.Play("sd_blitzFail");
                Later(600, () => Snd.Play("sd_drain"));
            }
            _hudKey = null;
        }

        // PLAY AGAIN: a fresh run from board 1 (the one before is paid out first), with its own seed
        void Again()
        {
            PayOut();
            ClearTimers();
            StopInterval();
            _clk.Reset();
            _runStarted = false; _runEnded = false; _runCleared = 0;
            _blitzCard = null;
            CloseB(ref _saveCard); CloseB(ref _overCard);
            _adUsed = false; _gemSaves = 0; _saving = false; _saveErr = null;
            _cleared = 0; _idx = 0;
            _countdown.Set(null);
            SetPaused(false);
            _warn = false;
            _run++;
            _seed = SeedOf(_run);
            NextBoard();
        }

        // ---- the cards over the game: the level's (the pause card in Blitz too), then the run's -----------------------------
        /// <summary>Every card on screen, bottom first (the level's, then the run's save and GAME OVER cards).</summary>
        public IEnumerable<ICardView> AllCards
        {
            get
            {
                foreach (var c in _cards) yield return new CardView(c.card);
                _bcards.RemoveAll(c => !c.Shown);
                foreach (var c in _bcards) yield return c;
            }
        }

        bool BlitzCardOpen { get { foreach (var c in _bcards) if (c.Visible) return true; return false; } }

        void BlitzCardsDown(float x, float y) { for (int i = _bcards.Count - 1; i >= 0; i--) if (_bcards[i].Visible && _bcards[i].Down(x, y)) return; }
        bool BlitzCardsUp(float x, float y)
        {
            for (int i = _bcards.Count - 1; i >= 0; i--) if (_bcards[i].Visible && _bcards[i].Up(x, y)) return true;
            return BlitzCardOpen;
        }

        /// <summary>Taps the open card's button whose label starts with `label` (tests). False when there's none.</summary>
        public bool PressCard(string label)
        {
            var list = new List<ICardView>(AllCards);
            for (int i = list.Count - 1; i >= 0; i--)
            {
                var c = list[i];
                if (!c.Visible) continue;
                c.Update();
                foreach (var b in c.Buttons)
                {
                    if (!b.Look.Label.StartsWith(label, StringComparison.Ordinal)) continue;
                    var p = b.Face.Transform.Apply(new Vec2(b.W / 2, b.H / 2));
                    Down((float)p.X, (float)p.Y);
                    Up((float)p.X, (float)p.Y);
                    return true;
                }
            }
            return false;
        }

        /// <summary>A hop that way as the arrow keys or a swipe would (tests: 0 up, 1 right, 2 down, 3 left).</summary>
        public void HopDir(int d) => Input(() => TryDir(d));

        // ---- every frame: the board's clock at the top middle, the countdown, the save card's row ---------------------------
        static readonly double[] TRI = Array.ConvertAll(KeyLoop.PHASE, p => p < 0.5 ? 2 * p : 2 - 2 * p);

        void BlitzDraw()
        {
            RefreshSave();
            if (_warn && _warnLoop == null) { _warnLoop = new KeyLoop(500, KeyLoop.PHASE, TRI); _warnLoop.Mount(); }
            else if (!_warn && _warnLoop != null) { _warnLoop.Unmount(); _warnLoop = null; }
            // the clock (the user, 2026-12-12: "the clock at the top middle like Squishdoku's Blitz"; the "1 MISTAKE = GAME
            // OVER" chip gone): the HUD's brown glass round the bar, 8 down, centred over the board's area. Every piece drawn
            // once (HopArt.ClockBase...): the time gone is the bare floor stretched over the lit tiles from the right, the
            // colours cross-fade, the wash pulses; only the label is drawn again, once a second
            if (_glassL == null)
            {
                _glassL = Add("blitz clock glass", O_HUD + 2).Svg(HopArt.Glass(CLOCK_GW, CLOCK_GH), CLOCK_GW, CLOCK_GH, 4);
                _barL = Add("blitz bar", O_HUD + 3).Svg(HopArt.ClockBase(BAR_W), BAR_W, HopArt.ClockH, 2);
                for (int k = 0; k < 3; k++) _litL[k] = Add("blitz bar lit " + k, O_HUD + 4 + k).Svg(HopArt.ClockLit(k, BAR_W), BAR_W, HopArt.ClockH, 2);
                _coverL = Add("blitz bar gone", O_HUD + 7).Svg(HopArt.ClockCover(BAR_W), HopArt.ClockGw(BAR_W), HopArt.ClockGh, 0);
                _rimL = Add("blitz bar rim", O_HUD + 8).Svg(HopArt.ClockRim(BAR_W), BAR_W, HopArt.ClockH, 2);
                _washL = Add("blitz bar wash", O_HUD + 9).Svg(HopArt.ClockWash(BAR_W), BAR_W, HopArt.ClockH, 2);
                _barTextL = Add("blitz bar label", O_HUD + 10);
            }
            float gx = Card.Snap(LeftW + (AreaW - CLOCK_GW) / 2);
            _glassL.Transform = Affine.Translate(gx, CLOCK_Y);
            _barX = gx + 12; _barY = CLOCK_Y + 7;
            double warn = _warnLoop?.Value ?? 0, frac = Math.Max(0, Math.Min(1, _clk.Frac.GetValue()));
            if (_label != _barTextKey || _warn != _barTextWarn || _barTextL.Markup == null) { _barTextKey = _label; _barTextWarn = _warn; _barTextL.Svg(HopArt.ClockText(_label, _warn, BAR_W), BAR_W, HopArt.ClockH, 2); }
            var bar = Affine.Translate(_barX, _barY) * About(BAR_W, HopArt.ClockH, Affine.ScaleBy(1 + 0.04 * warn, 1 + 0.04 * warn));
            _barL.Transform = _rimL.Transform = _washL.Transform = _barTextL.Transform = bar;
            // mint, going yellow under 45 % left, pink under 20 %
            double yellow = Math.Max(0, Math.Min(1, (0.45 - frac) / 0.25)), pink = Math.Max(0, Math.Min(1, (0.2 - frac) / 0.14));
            for (int k = 0; k < 3; k++)
            {
                float o = k == 0 ? 1 : (float)(k == 1 ? yellow : pink);
                _litL[k].Transform = bar; _litL[k].Opacity = o; _litL[k].Visible = o > 0 && frac > 0;
            }
            double gone = (1 - frac) * HopArt.ClockGw(BAR_W);
            _coverL.Transform = bar * Affine.Translate(HopArt.ClockGx + HopArt.ClockGw(BAR_W) - gone, HopArt.ClockGy) * Affine.ScaleBy(gone / HopArt.ClockGw(BAR_W), 1);
            _coverL.Visible = gone > 0.05;
            _washL.Opacity = (float)warn; _washL.Visible = warn > 0;
            // the countdown, over the board's area
            _countdown.Place(LeftW, 0, AreaW, H);
            var seen = new HashSet<CardLayer>();
            int order = O_CHIPS + 60;
            foreach (var l in _countdown.Layers)
            {
                seen.Add(l);
                if (!_cdLayers.TryGetValue(l, out var e)) e = (Add("countdown", order), -1);
                if (e.version != l.Version) { e.layer.Svg(l.Markup, l.W, l.H, l.Margin); e.version = l.Version; }
                _cdLayers[l] = e;
                var h = e.layer;
                h.Transform = l.Transform; h.Opacity = l.Opacity; h.Visible = l.Visible; h.Order = order++;
            }
            foreach (var l in new List<CardLayer>(_cdLayers.Keys)) if (!seen.Contains(l)) { Remove(_cdLayers[l].layer); _cdLayers.Remove(l); }
        }
        float _barX, _barY;
        readonly HopLayer[] _litL = new HopLayer[3];
        HopLayer _coverL, _rimL, _washL;
        string _barTextKey; bool _barTextWarn;
    }
}
