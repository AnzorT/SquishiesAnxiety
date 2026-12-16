// Dance Machine (2026-12-11: the owner's playable sketch prototypes/dance-machine/demo.html, the Dance Club's dance-mat
// arcade cabinet CLB-051 "BEAT STEP"), as one screen of the app (MachineScreen shows it in Unity, pure C# here). The owner's
// second round (2026-12-11):
//   1. the first card: DANCE MACHINE, SOLO PLAY and 1 VS 1 only (a back orb where the pause orb is);
//   2. SOLO: a spinning wheel of the squad on the left (who dances), EASY / MEDIUM / HARD on the right (harder pays more
//      coins and XP: MachineRewards), PLAY; 1 VS 1: two wheels, the squad on the left (you), the ladder on the right (the
//      rival: Air Hockey's five, each harder than the one before), DANCE!; whoever is picked dances on the mats behind and
//      leaves the crowd;
//   3. the song (MachineGame): one wide cabinet, one mat (SOLO) or two (1 VS 1, both dancing the same chart at once), the
//      arrows coming up its screen and coming down the four lanes onto the round buttons in the bottom corners (touch on
//      press, several fingers at once; the keys too: arrows, A S W D, D F J K); the HUD: SOLO the score only, 1 VS 1 the tug
//      of war at the top (your face left, the rival's right, the bars meeting where the scores say, the scores under them);
//      and the pause orb (RESUME / QUIT);
//   4. the result: SOLO stars by accuracy, 1 VS 1 who won; the coins and XP given once (and who danced told to the house).
// 2026-12-16 (the user: "make pictures, less text"): HOW TO PLAY as pictures (MachineHowTo), from a "?" orb top right on the
// picking pages and the song's (the song paused first), and by itself on the first visit (once per device).
// The stage (club, crowd, cabinet, mats, dancers, the falling lanes, stars and confetti) is MachineFlowView.Stage.cs, the
// wheels MachineFlowView.Pick.cs. Sizes in dp; the sketch's stage (852 x 393 px) covers the screen (K), the HUD and cards
// fit inside it (Kh), anchored to the edges.
using System;
using System.Collections.Generic;
using System.Globalization;
using SquishSquad.Games.Shared;
using SquishSquad.Screens;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Games.Club.Machine
{
    /// <summary>The song's clock: its time 0 `lead` s after Start (seconds; negative before), paused and resumed with the game.</summary>
    public interface IMachineSong
    {
        void Start(double lead);
        void Pause();
        void Resume();
        void Stop();
        double Time { get; }
    }

    /// <summary>A song with no sound: the screen's own clock (the tests; music switched off).</summary>
    public sealed class ClockSong : IMachineSong
    {
        readonly Func<double> _nowMs; double _t0, _pauseAt; bool _paused;
        public ClockSong(Func<double> nowMs) { _nowMs = nowMs; }
        public void Start(double lead) { _paused = false; _t0 = _nowMs() + lead * 1000; }
        public void Pause() { if (_paused) return; _paused = true; _pauseAt = _nowMs(); }
        public void Resume() { if (!_paused) return; _paused = false; _t0 += _nowMs() - _pauseAt; }
        public void Stop() { _paused = false; }
        public double Time => ((_paused ? _pauseAt : _nowMs()) - _t0) / 1000;
    }

    public sealed partial class MachineFlowView : IScreenView, IMachineStage
    {
        public enum Page { Title, Solo, Versus, Play, Paused, Result }

        // ---- the host's ----
        /// <summary>Out of the game (the first card's back orb, Android's back there).</summary>
        public Action OnBack;
        /// <summary>A short sound now (MachineGame.SndHit / SndMiss / SndFever, the lane): the host's ready-made clips.</summary>
        public Action<int, int> Sfx;
        /// <summary>A sound made when it's asked for (the result's stars).</summary>
        public Action<Func<float[]>> Synth;
        /// <summary>The song's clock (the host's plays the song: MachineScreen); default: no sound, the screen's clock.</summary>
        public IMachineSong Song;
        /// <summary>A song danced to its end: who danced it (the squad's keys).</summary>
        public Action<List<string>> Played;
        public Action<int> Coins;
        /// <summary>XP won (the player's level: the host writes it to the profile).</summary>
        public Action<int> Xp;
        public Func<string, string> NameOf = k => string.IsNullOrEmpty(k) ? k : char.ToUpperInvariant(k[0]) + k.Substring(1);
        /// <summary>Whether a picture (a Resources path) is loaded (MachineScreen loads them in the background): one that isn't
        /// isn't shown yet.</summary>
        public Func<string, bool> Ready = _ => true;
        /// <summary>A squishy's still (a Resources path: the wheels' and the tug of war's faces) and its size (px).</summary>
        public Func<string, string> StillOf = k => "Characters/still/" + k + ".png";
        public Func<string, (int w, int h)> StillSize = _ => (300, 330);
        /// <summary>Pictures about to be shown (the wheels' faces as they come round): the host decodes them ahead.</summary>
        public Action<string> Want;
        /// <summary>The sketch's test bot (?bot=1): it presses for you.</summary>
        public bool Bot;

        public Page Now { get; private set; } = Page.Title;
        public MachineGame Game => _g;

        readonly float _w, _h;
        readonly double _K, _ox, _oy, _Kh;
        readonly Affine _Wm;
        /// <summary>The stage's things on the floor (the cabinet, its screen, the crowd, the mats, the dancers, their bits):
        /// Lift stage px higher than the room (2026-12-15, the user: "a little more up").</summary>
        readonly Affine _Wu;
        const double Lift = 14;
        readonly Func<double> _nowMs;
        readonly List<string> _squad;
        readonly MachineGame _g;
        readonly List<ScreenPiece> _list = new List<ScreenPiece>(256);
        readonly Random _rnd = new Random(7);
        double _t, _lastT = double.NaN;   // ms: this frame's, the last frame's

        public MachineFlowView(float wDp, float hDp, IList<string> squad, Func<double> nowMs)
        {
            _w = wDp; _h = hDp; _nowMs = nowMs;
            _K = Math.Max(wDp / MachineArt.StageW, hDp / MachineArt.StageH);
            _ox = (wDp - MachineArt.StageW * _K) / 2; _oy = (hDp - MachineArt.StageH * _K) / 2;
            _Kh = Math.Min(wDp / MachineArt.StageW, hDp / MachineArt.StageH);
            _Wm = Affine.Translate(_ox, _oy) * Affine.ScaleBy(_K, _K);
            _Wu = _Wm * Affine.Translate(0, -Lift);
            _squad = squad != null && squad.Count > 0 ? new List<string>(squad) : new List<string> { "mittens" };
            _g = new MachineGame(this);
            _howTo = new HowToOverlay("machine", wDp, hDp, MachineHowTo.Pages);
            _t = nowMs();
            _clk0 = _t;
            BuildStage();
            BuildHud();
        }

        /// <summary>Opens on the first card with the dancer: the squad's first.</summary>
        public void Open()
        {
            Song ??= new ClockSong(_nowMs);
            int best = 0;
            SetDancer(best);
            BuildWheels(best);
            Now = Page.Title;
            Layout(true);
            BuildTitle();
            // (HOW TO PLAY by itself the first time, over the first card: nothing's timed there)
            _howTo.FirstTime();
        }

        // ---- HOW TO PLAY (2026-12-16, the user: pictures, less text): the "?" orb top right on the picking pages and the
        // song's (there it pauses the song first: the pause card is under it when it closes) --------------------------------
        readonly HowToOverlay _howTo;
        int _howFinger = int.MinValue;
        public HowToOverlay HowTo => _howTo;
        void Help()
        {
            if (Now == Page.Play) Pause();
            _howTo.Show();
        }

        // ---- who dances, against whom ------------------------------------------------------------------------------------
        int _dancerI, _tier, _chart = MachineGame.Medium;
        public string Dancer { get; private set; } = "mittens";
        /// <summary>1 VS 1's rival (the ladder's rung picked).</summary>
        public string Rival { get; private set; } = MachineRivals.Keys[0];
        string _rivalUp = "MITTENS";
        void SetDancer(int i)
        {
            _dancerI = ((i % _squad.Count) + _squad.Count) % _squad.Count;
            Dancer = _squad[_dancerI];
            _dn[0].Rig.Key = Dancer; _dn[0].D.Reset();
            _hdYou = "YOU";
        }
        void SetTier(int i)
        {
            _tier = Math.Max(0, Math.Min(MachineRivals.Count - 1, i));
            Rival = MachineRivals.Keys[_tier];
            _rivalUp = Up(NameOf(Rival));
            _hdRival = _rivalUp;
            _dn[1].Rig.Key = Rival; _dn[1].D.Reset();
        }
        static string Up(string s) => (s ?? "").ToUpperInvariant();
        /// <summary>Two mats (and the rival on one) on the 1 VS 1 pages and its song.</summary>
        bool VsLayout => Now == Page.Versus || (Now == Page.Play || Now == Page.Paused || Now == Page.Result) && _g.Versus;

        // ---- the clock -------------------------------------------------------------------------------------------------
        double _clk0;
        bool Running => _g.Playing && Now == Page.Play;
        double SongT => Song?.Time ?? 0;
        /// <summary>The beat for the idle bounce and the crowd: the song's while it plays, else a free 120 BPM.</summary>
        double Beats(double now) => Running ? SongT / MachineGame.Beat : (now - _clk0) / 1000 / MachineGame.Beat;

        // ---- the pages -------------------------------------------------------------------------------------------------
        void Go(Page p)
        {
            Now = p;
            Layout(false);
            if (p == Page.Title) BuildTitle();
            else if (p == Page.Solo || p == Page.Versus) BuildPick();
            // (1 VS 1 against yourself only if you ask for it: coming in as the rival's twin, you're the next of the squad)
            if (p == Page.Versus && Dancer == Rival && _squad.Count > 1 && _wYou.Finger == int.MinValue)
            {
                int next = (_dancerI + 1) % _squad.Count;
                _wYou.Pos = _wYou.Target = next; _wYou.Target = double.NaN; _wYou.Settled = next;
                SetDancer(next); Layout(true);
            }
        }
        void StartSong(bool versus)
        {
            // (a wheel still turning: its song starts with the row it's landing on)
            for (int wi = 0; wi < 2; wi++)
            {
                var w = WheelAt(wi);
                if (w == null) continue;
                w.Finger = int.MinValue; w.Vel = 0;
                w.Pos = double.IsNaN(w.Target) ? Math.Round(w.Pos) : w.Target; w.Target = double.NaN;
                if (w.Loop) { int n = w.N; w.Pos = ((w.Pos % n) + n) % n; } else w.Pos = Math.Max(0, Math.Min(w.N - 1, w.Pos));
                int i = w.Picked;
                if (i != w.Settled) { w.Settled = i; w.OnPick?.Invoke(i); }
            }
            Now = Page.Play;
            _g.BotOn = Bot;
            _fevOn = false; _dn[0].D.Fever = false;
            _g.Start(versus ? MachineRivals.Chart[_tier] : _chart, versus, _tier);
            Layout(false);
            Song.Start(0.15);
            _clk0 = _t + 150;
            _rewarded = false;
            _tugS = 0.5;
            _shownScore = -1; _shownRival = -1;
        }
        void ToTitle()
        {
            if (_g.Playing) _g.Stop();
            Song.Stop();
            _fevOn = false; _dn[0].D.Fever = false;
            Go(Page.Title);
        }
        /// <summary>Back to the page the song was picked on (QUIT, DONE).</summary>
        void ToPick()
        {
            bool vs = _g.Versus;
            if (_g.Playing) _g.Stop();
            Song.Stop();
            _fevOn = false; _dn[0].D.Fever = false;
            Go(vs ? Page.Versus : Page.Solo);
        }
        void Pause() { if (Now != Page.Play) return; Song.Pause(); Now = Page.Paused; _pauseAt = _t; BuildPause(); }
        double _pauseAt;
        void Resume() { if (Now != Page.Paused) return; Song.Resume(); _clk0 += _t - _pauseAt; Now = Page.Play; }

        /// <summary>Android's back: the song paused, the pause card or the result back to the picking page, the picking pages
        /// to the first card, the first card out.</summary>
        public void Back()
        {
            _t = _nowMs();
            if (_howTo.Open) { _howTo.Close(); return; }
            switch (Now)
            {
                case Page.Play: Pause(); break;
                case Page.Paused: case Page.Result: ToPick(); break;
                case Page.Solo: case Page.Versus: Go(Page.Title); break;
                default: OnBack?.Invoke(); break;
            }
        }

        // the song over: the result, the rewards given once
        bool _rewarded;
        int _resStars, _resCoins, _resXp; double _resAt;
        void Finish()
        {
            Now = Page.Result;
            Song.Stop();
            bool vs = _g.Versus;
            int outcome = _g.Outcome;
            _resStars = vs ? MachineRewards.VsStars(outcome) : _g.Stars;
            _resCoins = vs ? MachineRewards.VsCoins(_g.Tier, outcome) : MachineRewards.Coins(_g.Chart, _resStars);
            _resXp = vs ? MachineRewards.VsXp(_g.Tier, outcome) : MachineRewards.Xp(_g.Chart, _resStars);
            if (!_rewarded)
            {
                _rewarded = true;
                var danced = MachineRewards.Danced(Dancer, vs ? Rival : null, _squad); if (danced.Count > 0) Played?.Invoke(danced);
                if (_resCoins > 0) Coins?.Invoke(_resCoins);
                if (_resXp > 0) Xp?.Invoke(_resXp);
            }
            _resAt = _t;
            bool good = vs ? outcome > 0 : _resStars >= 1;
            if (good) { _dn[0].D.Play("STAR", _t); _cheerUntil = _t + 2000; BurstAt(_dn[0].X, _dn[0].Y - 170 * _dn[0].K, 24, Cols4, 110, 70); }
            else { _dn[0].D.Play("MISS", _t); _awwUntil = _t + 1400; }
            if (vs) _dn[1].D.Play(outcome < 0 ? "STAR" : "MISS", _t);
            BuildResult();
        }

        // ---- IMachineStage (the rules' calls) ------------------------------------------------------------------------------
        public bool Busy(int who) => _dn[who].D.Busy(_t);
        public void Play(int who, string move) => _dn[who].D.Play(move, _t);
        public void Pulse(int who) => _dn[who].D.Pulse = 1;
        public void Judge(int j, int lane) { _judge.Art = j; _judge.T0 = _t; _judgeSide = lane < 2 ? 0 : 1; }
        public void Banner(int kind) { _ban.Art = kind; _ban.T0 = _t; }
        public void Light(int pad, int lane, double v) { var p = _pad[pad]; if (v > p[lane]) p[lane] = v; }
        public void Burst(int kind, int lane)
        {
            var a = _dn[0]; var b = _dn[1];
            switch (kind)
            {
                case MachineGame.BurstStreak: BurstAt(a.X, a.Y - 170 * a.K, 10, ColsStreak, 70, 40); break;
                case MachineGame.BurstSpecial: BurstAt(a.X, a.Y - 170 * a.K, 24, Cols4, 110, 70); break;
                case MachineGame.BurstPerfect: BurstAt(a.X + (lane - 1.5) * 14 * a.K / 0.4, a.Y - 150 * a.K, 5, ColsLane[lane], 55, 30); break;
                case MachineGame.BurstFever: BurstAt(426, 120, 40, Cols5, 150, 80); break;
                case MachineGame.BurstRivalSpecial: BurstAt(b.X, b.Y - 170 * b.K, 16, ColsRival, 100, 60); break;
                case MachineGame.BurstRivalStep: BurstAt(b.X + (lane - 1.5) * 14 * b.K / 0.4, b.Y - 150 * b.K, 3, ColsLane[lane], 50, 30); break;
            }
        }
        public void Sound(int kind, int lane) => Sfx?.Invoke(kind, lane);
        public void Cheer(double ms, bool atLeast) => _cheerUntil = atLeast ? Math.Max(_cheerUntil, _t + ms) : _t + ms;
        public void Aww(double ms) => _awwUntil = _t + ms;
        public void Fever(bool on) { _fevOn = on; _dn[0].D.Fever = on; }

        // ---- input -------------------------------------------------------------------------------------------------------
        // the round buttons: which finger holds which (several at once), a key's press lit for 90 ms
        readonly int[] _btnFinger = { -1, -1, -1, -1 };
        readonly double[] _btnKeyOff = new double[4], _btnAt = { -1e9, -1e9, -1e9, -1e9 };
        readonly bool[] _btnKey = new bool[4];
        bool BtnOn(int d) => _btnFinger[d] >= 0 || _btnKey[d] && _t < _btnKeyOff[d];

        /// <summary>A lane pressed (a round button, a key): judged on the song's clock as it is now.</summary>
        void PressLane(int d)
        {
            _btnAt[d] = _t;
            Light(0, d, 1);
            if (Now != Page.Play || !_g.Playing) { _dn[0].D.Play(MachineGame.Dn[d], _t); return; }
            _g.Press(d, SongT);
        }
        /// <summary>A key down / up (MachineScreen: the arrows, A S W D, D F J K).</summary>
        public void Key(int d, bool down)
        {
            _t = _nowMs();
            if (Now != Page.Play || _howTo.Open) return;
            if (down) { _btnKey[d] = true; _btnKeyOff[d] = _t + 90; PressLane(d); }
            else _btnKey[d] = false;
        }

        // a card's or the HUD's button held: shrunk to 92 % while held, done on release over it
        sealed class Btn { public MArt A; public ScreenPiece P; public double X, Y; public bool Hud; public Action Do; public double Grow; }
        readonly List<Btn> _btns = new List<Btn>(12);
        Btn _held; int _heldFinger = -1;

        /// <summary>A finger down / up (MachineScreen: every finger; IScreenView's pointer: finger 0).</summary>
        public void Touch(int finger, float x, float y, bool down)
        {
            _t = _nowMs();
            // HOW TO PLAY up: it takes every finger (the first one down turns its pages and closes it); a finger let go
            // still lets go of its round button
            if (!down) { for (int d = 0; d < 4; d++) if (_btnFinger[d] == finger) _btnFinger[d] = -1; }
            if (_howTo.Open)
            {
                if (down && _howFinger == int.MinValue) { _howFinger = finger; _howTo.Down(x, y); }
                else if (!down && finger == _howFinger) { _howFinger = int.MinValue; _howTo.Up(x, y); }
                if (!down && finger == _heldFinger) { _held = null; _heldFinger = -1; }
                return;
            }
            if (!down && finger == _howFinger) { _howFinger = int.MinValue; return; }
            if (down)
            {
                if (Now == Page.Play)
                    for (int d = 0; d < 4; d++)
                    {
                        double bx = BtnX(d), by = By(313);
                        if (x >= bx - 4 * _Kh && x <= bx + 74 * _Kh && y >= by - 6 * _Kh && y <= by + 76 * _Kh)
                        {
                            if (_btnFinger[d] < 0) { _btnFinger[d] = finger; PressLane(d); }
                            return;
                        }
                    }
                if (_held == null)
                    foreach (var b in _btns)
                    {
                        if (b.A == null) continue;
                        double g = b.Grow * _Kh;
                        if (x >= b.X - g && x <= b.X + b.A.Bw + g && y >= b.Y - g && y <= b.Y + b.A.Bh + g) { _held = b; _heldFinger = finger; return; }
                    }
                if (Now == Page.Solo || Now == Page.Versus) WheelDown(finger, x, y);
                return;
            }
            for (int d = 0; d < 4; d++) if (_btnFinger[d] == finger) _btnFinger[d] = -1;
            WheelUp(finger, x, y);
            if (_held != null && finger == _heldFinger)
            {
                var b = _held; _held = null; _heldFinger = -1;
                double g = b.Grow * _Kh;
                if (x >= b.X - g && x <= b.X + b.A.Bw + g && y >= b.Y - g && y <= b.Y + b.A.Bh + g) b.Do?.Invoke();
            }
        }
        /// <summary>A finger moved (the wheels follow it).</summary>
        public void TouchMove(int finger, float x, float y) { _t = _nowMs(); if (_howTo.Open) { if (finger == _howFinger) _howTo.Move(x, y); return; } WheelMove(finger, x, y); }
        public void Down(float x, float y) => Touch(0, x, y, true);
        public void Move(float x, float y) => TouchMove(0, x, y);
        public void Up(float x, float y) => Touch(0, x, y, false);

        // ---- where things are (dp): the stage covers the screen; the HUD fits inside it, held to its edges -----------------------
        double Lx(double x) => x * _Kh;
        double Rx(double x) => _w - (MachineArt.StageW - x) * _Kh;
        double Ty(double y) => y * _Kh;
        double By(double y) => _h - (MachineArt.StageH - y) * _Kh;
        double Cx(double x) => _w / 2 + (x - MachineArt.StageW / 2) * _Kh;
        double Cy(double y) => _h / 2 + (y - MachineArt.StageH / 2) * _Kh;
        // (2026-12-11, the owner: 3 dp more between the two buttons of each corner)
        static readonly double[] BtnStageX = { 12, 90, 692, 770 };
        const double BtnGap = 12;   // (3 till 2026-12-15: the user, "a small distance" between the buttons)
        double BtnX(int d) => d < 2 ? Lx(BtnStageX[d]) + (d == 1 ? BtnGap : 0) : Rx(BtnStageX[d]) - (d == 2 ? BtnGap : 0);

        // ---- a drawn piece: its picture and where its units are ------------------------------------------------------------------
        sealed class Pa { public ScreenPiece P; public MArt A; }
        static Pa Pc(string id, MArt a, float margin = 2) => new Pa { A = a, P = new ScreenPiece { Id = "dm " + id, Svg = a.Svg, W = a.W, H = a.H, Margin = margin } };
        /// <summary>Puts a drawing on: `m` maps its units to the screen (dp).</summary>
        void Add(Pa pa, Affine m, double op = 1, float[] clip = null)
        {
            if (pa == null || op <= 0.004) return;
            pa.P.Transform = m * pa.A.Units; pa.P.Opacity = (float)Math.Min(1, op); pa.P.Clip = clip;
            _list.Add(pa.P);
        }
        void AddPic(ScreenPiece p, Affine m, double op = 1, float[] clip = null)
        {
            if (op <= 0.004 || p.Picture != null && !Ready(p.Picture)) return;
            p.Transform = m; p.Opacity = (float)Math.Min(1, op); p.Clip = clip;
            _list.Add(p);
        }
        /// <summary>A HUD drawing at (x, y) dp (its box's top-left), at the HUD's scale.</summary>
        Affine Hud(double x, double y) => Affine.Translate(x, y) * Affine.ScaleBy(_Kh, _Kh);
        static Affine About(double cx, double cy, double sx, double sy) => Affine.Translate(cx, cy) * Affine.ScaleBy(sx, sy) * Affine.Translate(-cx, -cy);

        // ---- the HUD ----------------------------------------------------------------------------------------------------------
        Pa _pauseOrb, _backOrb, _helpOrb, _dim, _dimLight, _tugBack, _tugMine, _tugTheirs, _tugKnob;
        readonly Pa[] _rb = new Pa[4], _rbOn = new Pa[4];
        Pa[] _judgeArts, _banArts;
        GlyphLine _score, _tugYou, _tugRival;
        readonly float[] _tugClipA = new float[5], _tugClipB = new float[5];
        Btn _bPause, _bHelp;
        // a pop (the sketch's .pop.go: 0.75 s, 1.4 s slow)
        sealed class Pop { public int Art = -1; public double T0 = -1e9; }
        readonly Pop _judge = new Pop(), _ban = new Pop();
        int _judgeSide;
        static readonly string[] JudgeText = { "PERFECT!", "GREAT!", "OK!", "MISS" }, JudgeCol = { "#ffd23f", "#7dff3c", "#5fb0ff", "#ff6a6a" };

        void BuildHud()
        {
            double k = _Kh;
            _pauseOrb = Pc("pause", MachineArt.Orb(false, k)); _backOrb = Pc("back", MachineArt.Orb(true, k)); _helpOrb = Pc("help", MachineArt.Orb(false, k, true));
            _dim = Pc("dim", MachineArt.Solid("rgba(10,4,30,.78)"), 0);
            _dimLight = Pc("dim light", MachineArt.Solid("rgba(10,4,30,.5)"), 0);
            for (int d = 0; d < 4; d++) { _rb[d] = Pc("rb " + d, MachineArt.RoundButton(d, false, k)); _rbOn[d] = Pc("rb on " + d, MachineArt.RoundButton(d, true, k)); }
            _judgeArts = new Pa[4];
            for (int j = 0; j < 4; j++) _judgeArts[j] = Pc("judge " + j, PopWord(JudgeText[j], 30, JudgeCol[j]));
            string[] bt = { "SPIN!", "STAR JUMP!", "SHIMMY!", "FEVER!!" }, bc = { "#ffd23f", "#ffd23f", "#ffd23f", "#ff9a1a" };
            _banArts = new Pa[4];
            for (int i = 0; i < 4; i++) _banArts[i] = Pc("ban " + i, PopWord(bt[i], 30, bc[i]));
            _score = new GlyphLine("score", MachineArt.Font, 30, "#fff", MachineArt.Ink, 5, 3, MachineArt.Ink, 32, 0, k);
            _tugYou = new GlyphLine("tug you", MachineArt.Font, 17, "#9ff7ff", MachineArt.Ink, 4, 2, MachineArt.Ink, 20, 0, k);
            _tugRival = new GlyphLine("tug rival", MachineArt.Font, 17, "#ffb0e0", MachineArt.Ink, 4, 2, MachineArt.Ink, 20, 0, k);
            _tugBack = Pc("tug back", MachineArt.TugBack(k)); _tugMine = Pc("tug mine", MachineArt.TugFill(false, k), 0); _tugTheirs = Pc("tug theirs", MachineArt.TugFill(true, k), 0);
            _tugKnob = Pc("tug knob", MachineArt.TugKnob(k));
            _score.Set("0");
            _bPause = new Btn { Hud = true, Grow = 6, Do = Pause };
            _bHelp = new Btn { Hud = true, Grow = 6, Do = Help };
        }
        MArt PopWord(string text, double size, string col) => MachineArt.Word(text, size, col, MachineArt.Ink, 7, 4, MachineArt.Ink, _Kh, 0, size);

        // the sketch's pp keyframes: (scale, rotation, rise, opacity) at u (0..1), ease-out in each part
        static void PopAt(double u, out double s, out double rot, out double ty, out double op)
        {
            double E(double a, double b) => CubicBezier(0, 0, 0.58, 1, (u - a) / (b - a));
            if (u < 0.16) { double e = E(0, 0.16); s = 0.3 + 1.0 * e; rot = -14 + 8 * e; ty = 0; op = e; }
            else if (u < 0.30) { double e = E(0.16, 0.30); s = 1.3 - 0.35 * e; rot = -6; ty = 0; op = 1; }
            else if (u < 0.70) { double e = E(0.30, 0.70); s = 0.95 + 0.05 * e; rot = -6; ty = 0; op = 1; }
            else if (u < 1) { double e = E(0.70, 1); s = 1; rot = -6; ty = -10 * e; op = 1 - e; }
            else { s = 1; rot = -6; ty = -10; op = 0; }
        }
        /// <summary>A pop centred on (cx, cy) dp, its line `h` stage px high.</summary>
        void AddPop(Pa pa, Pop p, double cx, double cy, double h, double dur)
        {
            if (pa == null || p.T0 < -1e8) return;
            double u = (_t - p.T0) / dur;
            if (u >= 1) return;
            PopAt(u, out var s, out var rot, out var ty, out var op);
            var m = Affine.Translate(cx, cy) * Affine.ScaleBy(s, s) * Affine.Translate(0, ty * _Kh) * Affine.Rotate(rot) * Affine.Translate(-pa.A.Bw / 2, -h * _Kh / 2) * Affine.ScaleBy(_Kh, _Kh);
            Add(pa, m, op);
        }

        int _shownScore = -1, _shownRival = -1;
        double _tugS = 0.5;
        void HudPieces()
        {
            bool play = Now == Page.Play || Now == Page.Paused;
            // the falling lanes' tracks under the buttons, the buttons (squashed and lit while held: .pb.on: scale .88, .78 in
            // 70 ms, a springy curve), the arrows over them
            if (play)
            {
                FallPieces();
                for (int d = 0; d < 4; d++)
                {
                    bool on = BtnOn(d) && Now == Page.Play;
                    double x = BtnX(d), y = By(313);
                    double u = on ? Math.Min(1, (_t - _btnAt[d]) / 70) : 1, e = on ? CubicBezier(0.3, 1.6, 0.5, 1, u) : 0;
                    var m = About(x + 35 * _Kh, y + 35 * _Kh, 1 - 0.12 * e, 1 - 0.22 * e) * Hud(x, y);
                    Add(on ? _rbOn[d] : _rb[d], m);
                }
                FallArrows();
            }
            if (!play) return;
            // the back orb, top left (2026-12-15, the user: a back arrow, not a pause): it stops the song on the pause card
            // (RESUME / QUIT), as Android's back does
            var orbM = Hud(Lx(10), Ty(8));
            if (_held == _bPause) orbM = About(Lx(30), Ty(28), 0.92, 0.92) * orbM;
            Add(_backOrb, orbM);
            _bPause.A = Now == Page.Play ? _backOrb.A : null; _bPause.X = Lx(10); _bPause.Y = Ty(8);
            if (_g.Versus) TugPieces();
            else
            {
                // SOLO: the score, top middle (nothing else: the owner)
                if (_shownScore != _g.Score) { _shownScore = _g.Score; _score.Set(MachineArt.ScoreUp(_g.Score)); }
                _score.Add(this, Hud(Cx(426) - _score.Width * _Kh / 2, Ty(6)), 1);
            }
            // the pops: the judgement over the side of its lane's buttons, the banner (specials, FEVER) in the middle
            double side = _judgeSide == 0 ? (BtnX(0) + BtnX(1) + 70 * _Kh) / 2 : (BtnX(2) + BtnX(3) + 70 * _Kh) / 2;
            AddPop(_judge.Art >= 0 ? _judgeArts[_judge.Art] : null, _judge, side, By(268), 30, 750);
            AddPop(_ban.Art >= 0 ? _banArts[_ban.Art] : null, _ban, Cx(426), Cy(128), 30, 1400);
        }

        /// <summary>1 VS 1's tug of war: your face, the bar (your fill from the left, the rival's from the right, meeting where the
        /// scores say: the middle when even), the rival's face; the scores under the bar's ends.</summary>
        void TugPieces()
        {
            double tw = MachineArt.TugW, x0 = Cx(426 - tw / 2), y0 = Ty(14);
            int me = _g.Score, rv = _g.Rival;
            double target = 0.5 + 0.5 * (me - rv) / Math.Max(4000.0, me + rv);
            target = Math.Max(0.06, Math.Min(0.94, target));
            _tugS += (target - _tugS) * 0.12;
            Add(_tugBack, Hud(x0, y0));
            double ix = x0 + 3 * _Kh, iy = y0 + 3 * _Kh, iw = (tw - 6) * _Kh, ih = (MachineArt.TugH - 6) * _Kh, split = ix + iw * _tugS;
            _tugClipA[0] = (float)ix; _tugClipA[1] = (float)iy; _tugClipA[2] = (float)(split - ix); _tugClipA[3] = (float)ih; _tugClipA[4] = 0;
            _tugClipB[0] = (float)split; _tugClipB[1] = (float)iy; _tugClipB[2] = (float)(ix + iw - split); _tugClipB[3] = (float)ih; _tugClipB[4] = 0;
            Add(_tugMine, Hud(ix, iy), 1, _tugClipA);
            Add(_tugTheirs, Hud(ix, iy), 1, _tugClipB);
            Add(_tugKnob, Hud(split, iy + ih / 2));
            // the faces at the ends
            FaceAt(0, Dancer, x0 - 30 * _Kh, y0 + MachineArt.TugH / 2 * _Kh, "#27e6ff");
            FaceAt(1, Rival, x0 + (tw + 30) * _Kh, y0 + MachineArt.TugH / 2 * _Kh, "#ff3fb4");
            // the scores under the bar's ends
            if (_shownScore != me) { _shownScore = me; _tugYou.Set(MachineArt.Commas(me)); }
            if (_shownRival != rv) { _shownRival = rv; _tugRival.Set(MachineArt.Commas(rv)); }
            _tugYou.Add(this, Hud(x0 + 4 * _Kh, y0 + (MachineArt.TugH + 4) * _Kh), 1);
            _tugRival.Add(this, Hud(x0 + (tw - 4) * _Kh - _tugRival.Width * _Kh, y0 + (MachineArt.TugH + 4) * _Kh), 1);
        }

        // ---- the cards ------------------------------------------------------------------------------------------------------
        Pa _cTitle, _cSolo, _cVs, _cPaused, _cResume, _cQuit;
        Pa _rTitle, _rScore, _rStats, _rGain, _rAgain, _rDone;
        readonly Pa[] _rStar = new Pa[3];
        readonly Btn _bSolo = new Btn { Grow = 2 }, _bVs = new Btn { Grow = 2 }, _bBack = new Btn { Grow = 6 },
            _bResume = new Btn { Grow = 2 }, _bQuit = new Btn { Grow = 2 }, _bAgain = new Btn { Grow = 2 }, _bDone = new Btn { Grow = 2 };

        MArt H1(string text, double size = 46) => MachineArt.Word(text, size, "#fff", "#ff3fb4", 9, 5, "#7a0f55", _Kh, 2);
        void BuildTitle()
        {
            double k = _Kh;
            _cTitle ??= Pc("t h1", H1("DANCE MACHINE"));
            _cSolo ??= Pc("t solo", MachineArt.BigButton("SOLO PLAY", "green", "play", k));
            _cVs ??= Pc("t vs", MachineArt.BigButton("1 VS 1", "pink", "swords", k));
            _bSolo.Do = () => Go(Page.Solo); _bVs.Do = () => Go(Page.Versus);
            _bBack.Do = () => OnBack?.Invoke();
        }
        void BuildPause()
        {
            double k = _Kh;
            _cPaused ??= Pc("p h1", H1("PAUSED"));
            _cResume ??= Pc("p resume", MachineArt.BigButton("RESUME", "green", "play", k));
            _cQuit ??= Pc("p quit", MachineArt.BigButton("QUIT", "blue", null, k));
            _bResume.Do = Resume; _bQuit.Do = ToPick;
        }
        void BuildResult()
        {
            double k = _Kh;
            bool vs = _g.Versus;
            int o = _g.Outcome;
            string title = vs ? (o > 0 ? "YOU WIN!" : o == 0 ? "A DRAW!" : _rivalUp + " WINS!") : _resStars >= 1 ? "SONG CLEAR!" : "TRY AGAIN!";
            _rTitle = Pc("r h1 " + title, H1(title));
            for (int i = 0; i < 3; i++) _rStar[i] = Pc("r star " + i + (i < _resStars ? " lit" : ""), MachineArt.Star(i < _resStars, k * 1.0));
            _rScore = Pc("r score", MachineArt.Word(vs ? "YOU " + MachineArt.ScoreUp(_g.Score) + "    " + _rivalUp + " " + MachineArt.ScoreUp(_g.Rival) : "SCORE " + MachineArt.ScoreUp(_g.Score), 26, "#fff", MachineArt.Ink, 5, 3, MachineArt.Ink, k));
            var h = _g.Hits;
            _rStats = Pc("r stats", MachineArt.Word($"MAX COMBO {_g.MaxCombo}    PERFECT {h[0]}   GREAT {h[1]}   OK {h[2]}   MISS {h[3]}", 15, "#fff", MachineArt.Ink, 4, 0, null, k));
            string gain = "+" + _resCoins + " COINS   +" + _resXp + " XP";
            _rGain = Pc("r gain", MachineArt.Word(gain, 18, "#ffd23f", MachineArt.Ink, 5, 2, MachineArt.Ink, k));
            _rAgain ??= Pc("r again", MachineArt.BigButton("PLAY AGAIN", "green", "again", k));
            _rDone ??= Pc("r done", MachineArt.BigButton("DONE", "blue", null, k));
            _bAgain.Do = () => StartSong(vs); _bDone.Do = ToPick;
            _starSounded = 0;
        }
        int _starSounded;

        /// <summary>A card's button centred on stage x (the HUD's scale), its box's top at stage y; pressed: 92 %.</summary>
        void CardBtn(Btn b, Pa pa, double cx, double top) => BtnAt(b, pa, Cx(cx) - pa.A.Bw / 2, Cy(top));
        /// <summary>A button with its box's top-left at (x, y) dp; pressed: 92 %.</summary>
        void BtnAt(Btn b, Pa pa, double x, double y)
        {
            b.A = pa.A; b.P = pa.P;
            b.X = x; b.Y = y;
            var m = Hud(b.X, b.Y);
            if (_held == b) m = About(b.X + pa.A.Bw / 2, b.Y + pa.A.Bh / 2, 0.92, 0.92) * m;
            Add(pa, m);
            _btns.Add(b);
        }
        void Centred(Pa pa, double top, double op = 1) { if (pa != null) Add(pa, Hud(Cx(426) - pa.A.Bw / 2, Cy(top)), op); }
        void BackOrb()
        {
            var bm = Hud(Lx(10), Ty(8)); if (_held == _bBack) bm = About(Lx(30), Ty(28), 0.92, 0.92) * bm;
            Add(_backOrb, bm); _bBack.A = _backOrb.A; _bBack.X = Lx(10); _bBack.Y = Ty(8); _btns.Add(_bBack);
        }
        /// <summary>The "?" orb, top right (the back orb's mirror: above the right lanes' tops, the difficulties and the rival's
        /// wheel).</summary>
        void HelpOrb()
        {
            double x = Rx(852 - 10 - 40), y = Ty(8);
            var hm = Hud(x, y); if (_held == _bHelp) hm = About(x + 20 * _Kh, y + 20 * _Kh, 0.92, 0.92) * hm;
            Add(_helpOrb, hm); _bHelp.A = _helpOrb.A; _bHelp.X = x; _bHelp.Y = y; _btns.Add(_bHelp);
        }

        void CardPieces()
        {
            _btns.Clear();
            if (Now == Page.Play) { _btns.Add(_bPause); HelpOrb(); return; }
            if (Now == Page.Solo || Now == Page.Versus) { Add(_dimLight, Affine.ScaleBy(_w / 4.0, _h / 4.0)); PickPieces(); HelpOrb(); return; }
            Add(_dim, Affine.ScaleBy(_w / 4.0, _h / 4.0));
            if (Now == Page.Title)
            {
                Centred(_cTitle, 86);
                CardBtn(_bSolo, _cSolo, 426, 166);
                CardBtn(_bVs, _cVs, 426, 232);
                BackOrb();
            }
            else if (Now == Page.Paused)
            {
                Centred(_cPaused, 96);
                CardBtn(_bResume, _cResume, 426, 172);
                CardBtn(_bQuit, _cQuit, 426, 232);
                HelpOrb();
            }
            else if (Now == Page.Result)
            {
                SquishSquad.Ui.AdHook.AskBanner();   // (the banner ad under the result, 2026-12-16: App/Ads.cs; its buttons end ~30 dp above it)
                double age = _t - _resAt;
                Centred(_rTitle, 26);
                // the stars come one after another (a chime each)
                for (int i = 0; i < 3; i++)
                {
                    double u = (age - 350 - i * 260) / 260;
                    if (u <= 0) continue;
                    if (i < _resStars && _starSounded <= i) { _starSounded = i + 1; Synth?.Invoke(MachineSounds.StarF[i]); }
                    double e = Math.Min(1, u), s = 0.3 + 0.7 * CubicBezier(0.3, 1.6, 0.5, 1, e);
                    double cx = Cx(426 + (i - 1) * 58), cy = Cy(98 + 24);
                    Add(_rStar[i], About(cx, cy, s, s) * Hud(cx - 24 * _Kh, cy - 24 * _Kh), Math.Min(1, u * 2));
                }
                Centred(_rScore, 150);
                Centred(_rStats, 190);
                Centred(_rGain, 212);
                CardBtn(_bAgain, _rAgain, 426 - 92, 262);
                CardBtn(_bDone, _rDone, 426 + 102, 262);
            }
        }

        // ---- 999,999: the screen cracks, glitching (the user, 2026-12-15), the song plays on with no more arrows --------------
        Pa _crack, _crackC, _crackM; readonly Pa[] _glitch = new Pa[4];
        double _maxedAt = -1;
        void CrackPieces()
        {
            bool on = _g.Maxed && (Now == Page.Play || Now == Page.Paused || Now == Page.Result);
            if (!on) { _maxedAt = -1; return; }
            if (_maxedAt < 0) _maxedAt = _t;
            if (_crack == null)
            {
                double k = Math.Max(_w / MachineArt.StageW, _h / MachineArt.StageH);
                _crack = Pc("crack", MachineArt.Crack(k), 0); _crackC = Pc("crack c", MachineArt.Crack(k, "#3ff0ff"), 0); _crackM = Pc("crack m", MachineArt.Crack(k, "#ff3fd0"), 0);
                string[] gc = { "rgba(63,240,255,.42)", "rgba(255,63,208,.4)", "rgba(255,255,255,.55)", "rgba(10,4,30,.6)" };
                for (int i = 0; i < 4; i++) _glitch[i] = Pc("glitch " + i, MachineArt.Solid(gc[i]), 0);
            }
            double u = (_t - _maxedAt) / 1000;
            // the hit: the cracks race out over 0.25 s from the middle, the screen jolts
            double grow = Math.Min(1, u / 0.25), kx = _w / MachineArt.StageW, ky = _h / MachineArt.StageH;
            const double hx = 470, hy = 168;
            // glitch bursts: hard for the first 1.6 s, then one ~0.35 s burst every 2.2 s
            double ph = u < 1.6 ? 0 : (u - 1.6) % 2.2;
            bool burst = u < 1.6 || ph < 0.35;
            int tick = (int)Math.Floor(_t / 60);
            double H(int s) { double v = Math.Sin(tick * 12.9898 + s * 78.233) * 43758.5453; return v - Math.Floor(v); }
            double jx = burst ? (H(1) - 0.5) * 10 * _Kh : 0, jy = burst ? (H(2) - 0.5) * 4 * _Kh : 0;
            // (the crack's units are the stage's px: stretched over the whole screen)
            var crackM = Affine.Translate(jx, jy) * Affine.ScaleBy(kx, ky) * Affine.Translate(hx, hy) * Affine.ScaleBy(grow, grow) * Affine.Translate(-hx, -hy);
            if (burst)
            {
                Add(_crackC, Affine.Translate(-3 * _Kh, 0) * crackM, 0.7);
                Add(_crackM, Affine.Translate(3 * _Kh, 1 * _Kh) * crackM, 0.7);
            }
            Add(_crack, crackM);
            if (!burst) return;
            // the bands: torn strips of colour across the screen, new every 60 ms
            for (int i = 0; i < 4; i++)
            {
                if (H(10 + i) < 0.3) continue;
                double y = H(20 + i) * _h, bh = (2 + H(30 + i) * (i == 3 ? 26 : 12)) * _Kh, x = (H(40 + i) - 0.3) * _w * 0.4, w = _w * (0.5 + H(50 + i) * 0.8);
                Add(_glitch[i], Affine.Translate(x, y) * Affine.ScaleBy(w / 4.0, bh / 4.0));
            }
        }

        // ---- every frame ----------------------------------------------------------------------------------------------------
        public List<ScreenPiece> Pieces()
        {
            _t = _nowMs();
            double dt = double.IsNaN(_lastT) ? 0.016 : Math.Min(0.05, Math.Max(0, (_t - _lastT) / 1000));
            _lastT = _t;
            if (Now != Page.Paused) Step(dt);
            _list.Clear();
            StagePieces();
            HudPieces();
            CrackPieces();
            CardPieces();
            WarmPieces();
            _howTo.AddPieces(_list);
            return _list;
        }

        void Step(double dt)
        {
            if (Now == Page.Play && _g.Playing)
            {
                _g.Frame(SongT, dt);
                if (_g.Finished) Finish();
            }
            if (Now == Page.Solo || Now == Page.Versus) WheelsStep(dt);
            StageStep(dt);
        }

        // ---- drawn ahead: the pictures a song needs, a few a frame while the cards are up (no hitch on the first PERFECT) ------
        readonly List<Pa> _warm = new List<Pa>(64);
        int _warmI;
        bool _warmBuilt;
        void WarmPieces()
        {
            if (!_warmBuilt)
            {
                _warmBuilt = true;
                _warm.AddRange(_judgeArts); _warm.AddRange(_rbOn); _warm.AddRange(_rb); _warm.AddRange(_banArts);
                _warm.Add(_pauseOrb); _warm.Add(_lanesSolo); _warm.Add(_lanesVs);
                _warm.Add(_tugBack); _warm.Add(_tugMine); _warm.Add(_tugTheirs); _warm.Add(_tugKnob);
                foreach (var a in _track) _warm.Add(a);
                foreach (var l in _fall) _warm.Add(l[0]);
                foreach (var a in _arrowArts) _warm.Add(a);
                foreach (var a in _glowArts) _warm.Add(a);
                foreach (var s in _ptArts) _warm.Add(s);
            }
            for (int n = 0; n < 3 && _warmI < _warm.Count; n++, _warmI++)
            {
                var pa = _warm[_warmI];
                pa.P.Transform = Affine.Translate(-4000, -4000); pa.P.Opacity = 0; pa.P.Clip = null;
                if (!_list.Contains(pa.P)) _list.Add(pa.P);
            }
        }

        // ---- a line of text whose letters are drawn once each and only moved (the score: it changes every hit) -----------------
        sealed class GlyphLine
        {
            readonly string _id, _font, _fill, _edge, _shC; readonly double _size, _edgeW, _shY, _lineH, _skew, _k;
            readonly Dictionary<int, Pa> _pieces = new Dictionary<int, Pa>();
            readonly int[] _occ = new int[128];
            string _text; float[] _xs; float _w;
            public double Width => _w;
            public GlyphLine(string id, string font, double size, string fill, string edge, double edgeW, double shY, string shC, double lineH, double skew, double k)
            { _id = id; _font = font; _size = size; _fill = fill; _edge = edge; _edgeW = edgeW; _shY = shY; _shC = shC; _lineH = lineH; _skew = skew; _k = k; }
            public void Set(string text)
            {
                if (text == _text) return;
                _text = text;
                _xs = UiFont.Get(_font).Layout(text, (float)_size, 0, out _w);
            }
            Pa Of(int layer, char ch, int occ)
            {
                int key = (layer << 24) | (occ << 16) | ch;
                if (_pieces.TryGetValue(key, out var p)) return p;
                var a = MachineArt.Word(ch.ToString(), _size, _fill, _edge, _edgeW, _shY, _shC, _k, 0, _lineH, _font, _skew, 1, layer == 0 ? 1 : 2);
                p = Pc(_id + " " + layer + " " + (int)ch + " " + occ, a);
                _pieces[key] = p;
                return p;
            }
            /// <summary>Adds its letters: `m` maps the line's units (its box's top-left at 0, 0) to the screen.</summary>
            public void Add(MachineFlowView v, Affine m, double op)
            {
                if (string.IsNullOrEmpty(_text) || op <= 0.004) return;
                for (int layer = (_edgeW > 0 || _shC != null ? 0 : 1); layer < 2; layer++)
                {
                    Array.Clear(_occ, 0, _occ.Length);
                    for (int i = 0; i < _text.Length && i < _xs.Length; i++)
                    {
                        char ch = _text[i];
                        if (ch == ' ' || ch >= 128) continue;
                        var p = Of(layer, ch, _occ[ch]++);
                        v.Add(p, m * Affine.Translate(_xs[i], 0), op);
                    }
                }
            }
        }

        // ---- curves --------------------------------------------------------------------------------------------------------------
        /// <summary>CSS's cubic-bezier(x1, y1, x2, y2) at x (0..1).</summary>
        public static double CubicBezier(double x1, double y1, double x2, double y2, double x)
        {
            if (x <= 0) return 0;
            if (x >= 1) return 1;
            double t = x;
            for (int i = 0; i < 8; i++)
            {
                double cx = 3 * x1 * t * (1 - t) * (1 - t) + 3 * x2 * t * t * (1 - t) + t * t * t - x;
                double dx = 3 * x1 * (1 - t) * (1 - t) + 6 * (x2 - x1) * t * (1 - t) + 3 * (1 - x2) * t * t;
                if (Math.Abs(cx) < 1e-6) break;
                if (Math.Abs(dx) < 1e-6) break;
                t = Math.Max(0, Math.Min(1, t - cx / dx));
            }
            return 3 * y1 * t * (1 - t) * (1 - t) + 3 * y2 * t * t * (1 - t) + t * t * t;
        }
    }
}
