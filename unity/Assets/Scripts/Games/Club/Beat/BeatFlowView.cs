// Drop the Beat in Unity (2026-12-11; the sketch prototypes/dance-club, game.js): the club's one screen and its flow, pure
// C# (BeatScreen puts it on screen; tools/unity/club-beat-test draws its frames next to the sketch's).
//   WHO'S DANCING (the first card, with the game's title: the squad's tiles, the least fun picked, LET'S DANCE, How to play)
//   -> the booth (the build: the song list's 10 cards you swipe, tap to hear, drag into the 8 slots; the score; PLAY)
//   -> the song (the squad dances, the crowd cheers, the lights follow the hype; STOP) -> the result (stars, fun, coins;
//   EDIT SONG / PLAY AGAIN). HOW TO PLAY from the first card's link and the booth's ? orb. BACK on the first card leaves.
// The room is still before PLAY (nothing moves, nothing is drawn again); in the song only transforms, fades and the
// lights' quads change (BeatSprites), and a piece is drawn again only when what it says changes (a slot, the bar's word).
// This half: the state, the touches, the song's clock and events; BeatFlowView.Draw.cs: what's shown each frame.
using System;
using System.Collections.Generic;
using SquishSquad.Screens;
using SquishSquad.Ui.Screens;

namespace SquishSquad.Games.Club.Beat
{
    /// <summary>The music (BeatScreen.Music on Unity's audio clock; a stand-in in the checks).</summary>
    public interface IBeatMusic
    {
        /// <summary>Plays the song from 0.35 s from now (its cues: BeatRules.Cues).</summary>
        void Start(BeatPlan plan);
        /// <summary>The song's time as it's heard (s; negative before it starts), or NaN when there's no sound clock.</summary>
        double SongTime { get; }
        void FadeOut(double s);
        void Preview(int track);
        void StopPreview();
        bool Muted { get; set; }
    }

    /// <summary>The squishies' photo sheets (BeatScreen.Photos: drawn from their rigs while the screen runs).</summary>
    public interface IBeatPhotos
    {
        /// <summary>A squishy's sheet of `kind` (asked for: made as soon as it can be): its id.</summary>
        int Sheet(string key, BeatKind kind);
        /// <summary>Only these sheets are needed now (the others are let go).</summary>
        void Keep(HashSet<int> sheets);
        bool Has(int sheet, int cell);
        /// <summary>Where its feet are, 0..1 down a cell.</summary>
        double Foot(int sheet);
    }

    public sealed partial class BeatFlowView : IScreenView
    {
        public enum Page { Pick, Rules, Build, Play, Result }

        // ---- what the host gives ----
        public Action OnBack;
        public Func<string, string> NameOf = k => k;
        public Func<string, double> Fun = _ => 70;
        public Action<string, double> RaiseFun;
        public Action<int> Coins;
        public Action<Func<float[]>> Sound;
        public Action<string> Haptic;
        public Func<string> LoadSave = () => "";
        public Action<string> SaveSave;
        public IBeatMusic Music;
        public IBeatPhotos Photos;
        /// <summary>A squishy's portrait (a Resources path: the Characters screen's still) and its size in px.</summary>
        public Func<string, string> StillOf = k => "Characters/still/" + k + ".png";
        public Func<string, (int w, int h)> StillSize = _ => (300, 330);
        /// <summary>The atlas of the moving pictures is drawn and the room is in (the cover goes).</summary>
        public Func<bool> ArtReady = () => true;
        /// <summary>A Resources picture is loaded (the room's: not shown till then, so nothing waits for it).</summary>
        public Func<string, bool> PictureReady = _ => true;
        /// <summary>The page's clock (ms).</summary>
        readonly Func<double> _now;

        public readonly float Wdp, Hdp;
        readonly double _k, _ox, _oy;
        readonly List<string> _owned;
        readonly Random _rnd = new Random();
        public Page Now { get; private set; } = Page.Pick;
        Page _rulesFrom = Page.Pick;

        public BeatFlowView(float wDp, float hDp, IList<string> owned, Func<double> nowMs)
        {
            Wdp = wDp; Hdp = hDp; _now = nowMs;
            _k = Math.Min(wDp / BeatStage.W, hDp / BeatStage.H);
            _ox = (wDp - BeatStage.W * _k) / 2; _oy = (hDp - BeatStage.H * _k) / 2;
            _owned = new List<string>();
            if (owned != null) foreach (var k in owned) if (!string.IsNullOrEmpty(k) && !_owned.Contains(k)) _owned.Add(k);
            Sprites = new BeatSprites();
            RegisterArt();
        }

        // ================================================================================================================
        // the save: the squad last picked and the song being built
        // ================================================================================================================
        int[] _slots = BeatRules.EmptySong();
        BeatPlan _plan;
        List<string> _savedSquad = new List<string>();
        void ReadSave()
        {
            string s = LoadSave?.Invoke() ?? "";
            foreach (var part in s.Split(';'))
            {
                int eq = part.IndexOf('='); if (eq < 0) continue;
                string k = part.Substring(0, eq), v = part.Substring(eq + 1);
                if (k == "song") _slots = BeatRules.Clean(v);
                else if (k == "squad") { _savedSquad.Clear(); foreach (var q in v.Split(',')) if (q.Length > 0) _savedSquad.Add(q); }
            }
            _plan = BeatRules.Plan(_slots);
        }
        void WriteSave() => SaveSave?.Invoke("song=" + BeatRules.Save(_slots) + ";squad=" + string.Join(",", _picks));

        // ================================================================================================================
        // the flow
        // ================================================================================================================
        bool _opened;
        /// <summary>Opens on the first card (WHO'S DANCING).</summary>
        public void Open()
        {
            if (_opened) return;
            _opened = true;
            ReadSave();
            _t0 = _now(); _last = _t0;
            PickCard(first: true);
        }

        // who's dancing: the least fun picked for you (at most six), or the squad picked last time
        readonly List<string> _picks = new List<string>();
        void PickCard(bool first = false)
        {
            if (Now == Page.Play) StopSong();
            Now = Page.Pick; Music?.StopPreview(); _previewing = -1;
            if (_picks.Count == 0)
            {
                foreach (var k in _savedSquad) if (_owned.Contains(k) && !_picks.Contains(k) && _picks.Count < 6) _picks.Add(k);
                if (_picks.Count == 0)
                {
                    var o = new List<string>(_owned);
                    o.Sort((a, b) => FunOf(a).CompareTo(FunOf(b)));
                    for (int i = 0; i < o.Count && i < 6; i++) _picks.Add(o[i]);
                }
            }
            for (int i = _picks.Count - 1; i >= 0; i--) if (!_owned.Contains(_picks[i])) _picks.RemoveAt(i);
            LineUp();
            Show(card: true, wide: false, instant: first);
            _tilesDirty = true;
        }
        double FunOf(string k) { double f = Fun != null ? Fun(k) : 70; return double.IsNaN(f) ? 0 : f; }

        void RulesCard()
        {
            _rulesFrom = Now == Page.Build ? Page.Build : Page.Pick;
            Now = Page.Rules; Music?.StopPreview(); _previewing = -1;
            Show(card: true, wide: true);
            _rulesT0 = _now();
        }

        void BuildCard()
        {
            if (Now == Page.Play) StopSong();
            Now = Page.Build; Music?.StopPreview(); _previewing = -1; _hi = -1;
            _plan = BeatRules.Plan(_slots);
            Show(card: false, wide: false);
            _wg.X = Clamp(_wg.X, 0, WgMax); _wg.Mode = 'i';
            _slotsDirty = _keysDirty = true;
            UpdateBuild();
        }
        // the booth's hint and the score bar (game.js updateBuildCard)
        string _hint = "";
        void UpdateBuild()
        {
            if (Now != Page.Build) return;
            var b = BeatRules.Score(_plan);
            _hint = b.Fill == 0 ? "Drag a song from the list into a slot to start!"
                : b.Clashes > 0 ? "Clash! Put a song’s partner right after it (1A, then 1B)."
                : b.Joins < b.Fill / 2 ? "Follow an A song with its B: they join smoothly."
                : b.Fill < BeatRules.Slots ? "Fill the empty slots for a longer song." : "Nice song! Press PLAY.";
            SetBar(b.Total / 100.0, b.Total.ToString(System.Globalization.CultureInfo.InvariantCulture), "#ff9fe4");
        }

        void Back()
        {
            if (Now == Page.Play) { StopSong(); BuildCard(); return; }
            if (Now == Page.Build) { Music?.StopPreview(); PickCard(); return; }
            if (Now == Page.Rules) { if (_rulesFrom == Page.Build) BuildCard(); else PickCard(); return; }
            if (Now == Page.Result) { BuildCard(); return; }
            OnBack?.Invoke();
        }
        /// <summary>Android's back.</summary>
        public void BackKey() { Tap(); Back(); }

        // the cards: the room moves aside under a card (not the wide one), the booth slides down under any card but the build
        bool _card, _wide;
        double _camFrom, _camTo, _camT0 = -1e9, _boFrom, _boTo, _boT0 = -1e9;
        void Show(bool card, bool wide, bool instant = false)
        {
            _card = card; _wide = wide;
            double cam = card && !wide ? 1 : 0, bo = card ? 1 : 0, now = _now();
            if (instant) { _camFrom = _camTo = cam; _boFrom = _boTo = bo; return; }
            _camFrom = CamAt(now); _camTo = cam; _camT0 = now;
            _boFrom = BoothAt(now); _boTo = bo; _boT0 = now;
        }
        double CamAt(double now) => _camFrom + (_camTo - _camFrom) * BeatEase.Css(0.3, 0.7, 0.3, 1, Clamp((now - _camT0) / 550, 0, 1));
        double BoothAt(double now) => _boFrom + (_boTo - _boFrom) * BeatEase.Css(0.3, 0.7, 0.3, 1, Clamp((now - _boT0) / 500, 0, 1));

        // ================================================================================================================
        // the floor: the V of dancers, the crowd behind them (game.js lineUp / setCrowd)
        // ================================================================================================================
        sealed class Member { public string Key; public double X, Y, S; public int Row, Slot, Sheet = -1, Off; }
        readonly List<Member> _dancers = new List<Member>(), _crowd = new List<Member>(), _crowdByY = new List<Member>(), _dancersByY = new List<Member>();
        List<BeatStage.Spot> _crowdSpots = new List<BeatStage.Spot>();
        int _floorSeq;   // (bumped when the floor changes: its pieces made again)
        void LineUp()
        {
            int n = Math.Min(6, _picks.Count);
            var sl = BeatStage.VSlots(n);
            _dancers.Clear();
            for (int i = 0; i < n; i++) _dancers.Add(new Member { Key = _picks[i], X = sl[i].X, Y = sl[i].Y, S = sl[i].S, Slot = i });
            // the crowd: the rest of the squad, at most 20, picked at random
            var others = new List<string>();
            foreach (var k in _owned) if (!_picks.GetRange(0, n).Contains(k)) others.Add(k);
            for (int i = others.Count - 1; i > 0; i--) { int j = _rnd.Next(i + 1); var t = others[i]; others[i] = others[j]; others[j] = t; }
            if (others.Count > BeatStage.CrowdMax) others.RemoveRange(BeatStage.CrowdMax, others.Count - BeatStage.CrowdMax);
            double back = BeatStage.VpY; foreach (var d in _dancers) back = Math.Min(back, d.Y);
            _crowdSpots = BeatStage.CrowdSpots(others.Count, back, _rnd);
            _crowd.Clear();
            for (int i = 0; i < others.Count; i++) { var p = _crowdSpots[i]; _crowd.Add(new Member { Key = others[i], X = p.X, Y = p.Y, S = p.S, Row = p.Row, Off = _rnd.Next(BeatStudio.CheerA.Length) }); }
            _crowdByY.Clear(); _crowdByY.AddRange(_crowd); _crowdByY.Sort((a, b) => a.Y.CompareTo(b.Y));
            _dancersByY.Clear(); _dancersByY.AddRange(_dancers); _dancersByY.Sort((a, b) => a.Y.CompareTo(b.Y));
            // their photos
            var keep = new HashSet<int>();
            if (Photos != null)
            {
                foreach (var d in _dancers) { d.Sheet = Photos.Sheet(d.Key, BeatKind.Dance); keep.Add(d.Sheet); }
                foreach (var c in _crowd) { c.Sheet = Photos.Sheet(c.Key, BeatKind.Cheer); keep.Add(c.Sheet); }
                Photos.Keep(keep);
            }
            _floorSeq++;
        }

        // ================================================================================================================
        // the build: edits (game.js edit / putClip / clearSlot / moveSlot), the sample on a tap
        // ================================================================================================================
        void Edit(Action fn)
        {
            var was = BeatRules.Score(_plan);
            fn();
            _plan = BeatRules.Plan(_slots); WriteSave(); _slotsDirty = _keysDirty = true; UpdateBuild();
            var now = BeatRules.Score(_plan);
            if (now.Joins > was.Joins) Play(BeatSounds.LinkF); else if (now.Clashes > was.Clashes) Play(BeatSounds.ClashF); else Play(BeatSounds.PlaceF);
            Haptic?.Invoke("place");
        }
        int _previewing = -1; double _previewEnd;
        void PreviewClip(int t)
        {
            if (_previewing == t) { Music?.StopPreview(); _previewing = -1; _listDirty = true; return; }
            Music?.Preview(t); _previewing = t; _previewEnd = _now() + 9000; _listDirty = true;
        }
        void Play(Func<float[]> s) => Sound?.Invoke(s);
        void Tap() { Play(BeatSounds.TapF); Haptic?.Invoke("tap"); }

        // ================================================================================================================
        // the song
        // ================================================================================================================
        BeatScore _bld; BeatRules.Hype _hy;
        bool _over; double _endAt, _clockBase; int _clipI = -1, _beatI = -9;
        readonly Dictionary<string, double> _before = new Dictionary<string, double>();
        double _gt;
        void Begin()
        {
            if (Now != Page.Build || _plan.Clips.Count == 0) return;
            Music?.StopPreview(); _previewing = -1;
            _plan = BeatRules.Plan(_slots); _bld = BeatRules.Score(_plan); _hy = new BeatRules.Hype(_bld.Total);
            Now = Page.Play; _over = false; _endAt = 0; _clipI = -1; _beatI = -9; _gt = -1; ClearFx();
            _clockBase = _now() + 350;
            Music?.Start(_plan);
            _before.Clear(); foreach (var d in _dancers) _before[d.Key] = FunOf(d.Key);
            Show(card: false, wide: false);
            _slotsDirty = _keysDirty = _listDirty = true;
            Banner("DROP THE BEAT!", "Watch the squad dance", 2.2);
        }
        void StopSong() { Music?.FadeOut(0.3); _hy = null; _over = false; _endAt = 0; ClearFx(); _listDirty = _keysDirty = _slotsDirty = true; }
        // a new clip began: a bass drop when its partner led into it; a clash when it didn't fit
        void OnClip(BeatClip c)
        {
            _hy.Clip(c.Join); _npDirty = true;
            if (c.Join == Join.Joined) { Banner("BASS DROP!", null, 1.2); Play(BeatSounds.Cheer12F); _strobeT = 1; for (int i = 0; i < 40; i++) Confetto(); }
            else if (c.Join == Join.Clash) Word("CLASH!", 585, 190, "#ff8a9a", 38);
        }
        void EndSong()
        {
            _over = true; int st = BeatRules.Stars(_bld.Total, _hy.Avg); Play(BeatSounds.Cheer16F); _endAt = _now() + 2600;
            Banner(st == 3 ? "WHAT A SONG!" : "NICE SONG!", null, 2); for (int i = 0; i < 40; i++) Confetto();
        }
        // each beat: the squad's footprints; in the wild, confetti
        int _footSide;
        void OnBeat(int b)
        {
            _footSide = b % 2 != 0 ? 1 : -1; _footsOn = _hy.Band != "low";
            if (_hy.Band == "wild" && b % 4 == 0) for (int i = 0; i < 4; i++) Confetto();
        }
        bool _footsOn;

        // the result: stars from the build and the hype, each dancer's fun before and after
        BeatCards.ResultInfo _res; double _resT0; int _starsSaid; bool _coinsSaid;
        void Result()
        {
            Now = Page.Result; Music?.FadeOut(0.6);
            int st = BeatRules.Stars(_bld.Total, _hy.Avg), coins = BeatRules.Coins(st);
            double gain = BeatRules.FunGain(st);
            _res = new BeatCards.ResultInfo { Clips = _plan.Clips.Count, Seconds = (int)BeatRules.JsRound(_plan.Length), Stars = st, Song = _bld.Total, Hype = (int)BeatRules.JsRound(_hy.Avg), Joins = _bld.Joins, Clashes = _bld.Clashes, Coins = coins };
            foreach (var d in _dancers)
            {
                double a = _before.TryGetValue(d.Key, out var v) ? v : FunOf(d.Key);
                _res.Rows.Add((NameOf?.Invoke(d.Key) ?? d.Key, a, BeatRules.FunAfter(a, st)));
                RaiseFun?.Invoke(d.Key, gain);
            }
            if (coins > 0) Coins?.Invoke(coins);
            _resT0 = _now(); _starsSaid = 0; _coinsSaid = false; _resultDirty = true;
            Show(card: true, wide: false);
            Haptic?.Invoke("win");
        }

        // ================================================================================================================
        // the frame's clock, the song's progress
        // ================================================================================================================
        double _t0, _last, _dt, _T, _energyShown, _strobeT, _beat, _pulse, _lvl;
        bool _started;
        string _band = "low";
        string[] _cols = BeatRules.Pairs[0].Cols;
        void Step()
        {
            double now = _now();
            _dt = Math.Min(0.05, Math.Max(0, (now - _last) / 1000)); if (_dt == 0) _dt = 0.016; _last = now;
            _T = (now - _t0) / 1000;
            bool song = Now == Page.Play && _plan != null && _hy != null;
            _started = false; _beat = 0; double E = 0; _band = "low"; _cols = BeatRules.Pairs[0].Cols;
            if (song)
            {
                double st = Music != null ? Music.SongTime : double.NaN;
                _gt = double.IsNaN(st) ? (now - _clockBase) / 1000 : st;
                _started = _gt >= 0;
                if (_started)
                {
                    double tg = Math.Min(_gt, _plan.Length);
                    if (!_over)
                    {
                        _hy.Step(tg);
                        int ci = BeatRules.ClipIndexAt(_plan, tg);
                        if (ci != _clipI) { _clipI = ci; OnClip(_plan.Clips[ci]); }
                        if (_gt >= _plan.Length + 0.4) EndSong();
                    }
                    var cl = BeatRules.ClipAt(_plan, Math.Min(_gt, _plan.Length - 1e-3)); var lc = _plan.Clips[_plan.Clips.Count - 1];
                    _beat = _gt <= _plan.Length ? BeatRules.BeatAt(_plan, _gt) : _plan.Beats + (_gt - _plan.Length) / lc.Spb;
                    _cols = cl.T.Cols; E = _hy.H; _band = _hy.Band;
                    int nb = (int)Math.Floor(_beat); if (nb != _beatI) { _beatI = nb; OnBeat(nb); }
                    SetBar(_hy.H / 100, BandTxt(_hy.Band), BandCol(_hy.Band));
                }
                if (_endAt > 0 && now >= _endAt) { _endAt = 0; Result(); }
            }
            _energyShown += (E - _energyShown) * Math.Min(1, _dt * 6);
            double ph = _beat - Math.Floor(_beat);
            _pulse = _started ? Math.Pow(1 - ph, 3) : 0; _lvl = Clamp(_energyShown / 100, 0, 1);
            _strobeT = Math.Max(0, _strobeT - _dt * 3);
            if (_previewing >= 0 && now >= _previewEnd) { _previewing = -1; _listDirty = true; }
            StepScroll(_dt); StepFx(_dt); StepPress(now);
            // the result's stars and coins, said as they pop
            if (Now == Page.Result && _res != null)
            {
                double t = now - _resT0;
                while (_starsSaid < _res.Stars && t >= 300 + _starsSaid * 250) { Play(BeatSounds.StarF[_starsSaid]); _starsSaid++; }
                if (!_coinsSaid && _res.Coins > 0 && t >= 1100) { _coinsSaid = true; Play(BeatSounds.CoinsF); }
            }
        }
        static string BandTxt(string b) => b == "low" ? "LOW" : b == "groove" ? "GROOVY" : b == "hype" ? "HYPED!" : "WILD!!";
        static string BandCol(string b) => b == "low" ? "#7ad8ff" : b == "groove" ? "#5dff8a" : b == "hype" ? "#ffd23f" : "#ff5fd0";

        // the right wing's bar: its fill (0..1), its word or number, its colour (the pieces drawn again only when they change)
        double _barF; string _barTxt = "", _barCol = "#ff9fe4";
        void SetBar(double f, string txt, string col) { _barF = Clamp(f, 0, 1); _barTxt = txt ?? ""; _barCol = col; }

        // ================================================================================================================
        // particles, words, banners (game.js stepFx; the sketch's sparks are never made, left out)
        // ================================================================================================================
        struct Part { public double X, Y, Vx, Vy, T, Life, R, Rot, Vr; public int Col; }
        readonly List<Part> _parts = new List<Part>(240);
        sealed class WordFx { public string Text, Col; public double X, Y, Size, T; }
        readonly List<WordFx> _words = new List<WordFx>(8);
        string _banText, _banSub; double _banT, _banDur; bool _ban;
        void ClearFx() { _parts.Clear(); _words.Clear(); _ban = false; _strobeT = 0; }
        string[] CurCols() { var c = _plan != null && _plan.Clips.Count > 0 ? BeatRules.ClipAt(_plan, Math.Max(0, Math.Min(_gt, _plan.Length - 0.01))) : null; return c != null ? c.T.Cols : BeatRules.Pairs[0].Cols; }
        void Confetto()
        {
            if (_parts.Count > 220) return;
            _parts.Add(new Part { X = _rnd.NextDouble() * 1170, Y = -20 - _rnd.NextDouble() * 120, Vx = (_rnd.NextDouble() - 0.5) * 60, Vy = 90 + _rnd.NextDouble() * 90, Life = 4, R = 5 + _rnd.NextDouble() * 4, Rot = _rnd.NextDouble() * 360, Vr = (_rnd.NextDouble() - 0.5) * 600, Col = _rnd.Next(3) });
        }
        string[] _confCols = BeatRules.Pairs[0].Cols;
        void Word(string text, double x, double y, string col, double size)
        {
            double X = Clamp(x, 80, 1090);
            for (int i = _words.Count - 1; i >= 0; i--) if (Math.Abs(_words[i].X - X) < 190 && Math.Abs(_words[i].Y - y) < 40) _words.RemoveAt(i);
            _words.Add(new WordFx { Text = text, X = X, Y = y, Col = col, Size = size });
            if (_words.Count > 6) _words.RemoveAt(0);
        }
        void Banner(string text, string sub, double dur) { _banText = text; _banSub = sub; _banT = 0; _banDur = dur; _ban = true; }
        void StepFx(double dt)
        {
            _confCols = CurCols();
            for (int i = _parts.Count - 1; i >= 0; i--)
            {
                var p = _parts[i]; p.T += dt;
                if (p.T >= p.Life || p.Y > 560) { _parts.RemoveAt(i); continue; }
                p.X += p.Vx * dt; p.Y += p.Vy * dt; p.Rot += p.Vr * dt; p.X += Math.Sin(p.T * 3 + p.R) * 30 * dt;
                _parts[i] = p;
            }
            for (int i = _words.Count - 1; i >= 0; i--) { _words[i].T += dt; if (_words[i].T > 0.75) _words.RemoveAt(i); }
            if (_ban) { _banT += dt; if (_banT > _banDur) _ban = false; }
        }

        // ================================================================================================================
        // touches (screen dp -> the stage's px)
        // ================================================================================================================
        double Sx(float x) => (x - _ox) / _k;
        double Sy(float y) => (y - _oy) / _k;
        // a button held: it shrinks to 92 % about its middle (the app's buttons) and acts if let go on it
        string _press; double _pressX, _pressY, _pressW, _pressH; Action _pressDo;
        double _pressK = 1;
        void StepPress(double now) { double want = _press != null ? 0.92 : 1; _pressK += (want - _pressK) * Math.Min(1, _dt * 30); }
        bool Hit(double x, double y, double bx, double by, double bw, double bh) => x >= bx && x <= bx + bw && y >= by && y <= by + bh;
        void Press(string id, double bx, double by, double bw, double bh, Action a) { _press = id; _pressX = bx; _pressY = by; _pressW = bw; _pressH = bh; _pressDo = a; }

        // the song list (game.js WG): its sideways scroll, its fling and snap
        sealed class Wing { public double X, V, Tgt = double.NaN; public char Mode = 'i'; }
        readonly Wing _wg = new Wing();
        static double WgMax => Math.Max(0, BeatRules.Tracks.Length * BeatStage.CardP + 4 - BeatStage.LstW);
        // what a touch does: g list, s slot drag, c card scroll (the pick card's tiles), d a dragged song
        char _gest; double _gx, _gy, _glx, _glt; int _gIt = -1, _gFrom = -1; bool _gMoved; double _gDown;
        int _dragT = -1, _hi = -1; double _dragX, _dragY; bool _dragDel;
        double _scrollY, _scrollV, _scrollMax; bool _scrolled;

        public void Down(float xd, float yd)
        {
            double x = Sx(xd), y = Sy(yd), now = _now();
            _gest = '\0'; _gMoved = false; _gx = x; _gy = y; _gDown = now;
            if (!_coverGone) return;
            // the orbs
            if (OrbHit(0, x, y)) { Press("orb back", 16, 14, 62, 66, () => { Tap(); Back(); }); return; }
            if (OrbHit(1, x, y)) { Press("orb sound", 84, 14, 49.6, 52.8, () => { if (Music != null) Music.Muted = !Music.Muted; _soundDirty = true; Tap(); }); return; }
            if (Now == Page.Build && OrbHit(2, x, y)) { Press("orb clear", 146, 14, 49.6, 52.8, () => { Tap(); Edit(() => { _slots = BeatRules.EmptySong(); }); }); return; }
            if (Now == Page.Build && OrbHit(3, x, y)) { Press("orb help", 204, 14, 49.6, 52.8, () => { Tap(); RulesCard(); }); return; }
            switch (Now)
            {
                case Page.Pick:
                    if (Hit(x, y, BeatCards.InX, _btnTop, BeatCards.InW, 62)) { if (_picks.Count > 0) Press("go", BeatCards.InX, _btnTop, BeatCards.InW, 62, () => { Tap(); _savedSquad.Clear(); _savedSquad.AddRange(_picks); WriteSave(); BuildCard(); }); return; }
                    if (Hit(x, y, BeatCards.InX + BeatCards.InW / 2 - 50, _noteTop - 4, 100, 26)) { Press("how", BeatCards.InX + BeatCards.InW / 2 - 50, _noteTop - 4, 100, 26, () => { Tap(); RulesCard(); }); return; }
                    if (Hit(x, y, BeatCards.InX, _gridTop, BeatCards.InW, _gridH)) { _gest = 'c'; _scrollV = 0; _glx = y; _glt = now; return; }
                    return;
                case Page.Rules:
                    if (Hit(x, y, 187, 429, 796, 62)) Press("got it", 187, 429, 796, 62, () => { Tap(); Back(); });
                    return;
                case Page.Result:
                    if (Hit(x, y, 611, 429, 242, 62)) Press("edit", 611, 429, 242, 62, () => { Tap(); BuildCard(); });
                    else if (Hit(x, y, 867, 429, 242, 62)) Press("again", 867, 429, 242, 62, () => { Tap(); BuildCard(); Begin(); });
                    return;
                case Page.Play:
                    if (Hit(x, y, BeatStage.StopBox[0], BeatStage.StopBox[1], BeatStage.StopBox[2], BeatStage.StopBox[3])) Press("stop", BeatStage.StopBox[0], BeatStage.StopBox[1], BeatStage.StopBox[2], BeatStage.StopBox[3], () => { Tap(); BuildCard(); });
                    return;
                case Page.Build:
                    if (Hit(x, y, BeatStage.PlayBox[0], BeatStage.PlayBox[1], BeatStage.PlayBox[2], BeatStage.PlayBox[3])) { if (_plan.Clips.Count > 0) Press("play", BeatStage.PlayBox[0], BeatStage.PlayBox[1], BeatStage.PlayBox[2], BeatStage.PlayBox[3], () => { Tap(); Begin(); }); return; }
                    if (Hit(x, y, BeatStage.LstX, BeatStage.LstY, BeatStage.LstW, BeatStage.LstH))
                    {
                        _gest = 'g'; _wg.Mode = 'h'; _wg.V = 0; _wg.Tgt = double.NaN; _glx = x; _glt = now;
                        double lx = x - BeatStage.LstX + _wg.X - 4; int it = (int)Math.Floor(lx / BeatStage.CardP);
                        _gIt = it >= 0 && it < BeatRules.Tracks.Length && lx - it * BeatStage.CardP <= 100 && y >= BeatStage.LstY + 4 && y <= BeatStage.LstY + 100 ? it : -1;
                        return;
                    }
                    { int s = BeatStage.SlotHit(x, y); if (s >= 0 && _slots[s] >= 0 && Hit(x, y, BeatStage.SlotX(s), BeatStage.SlotY(s), BeatStage.SlW, BeatStage.SlH)) { _gest = 's'; _gFrom = s; } }
                    return;
            }
        }
        bool OrbHit(int i, double x, double y)
        {
            double[] ox = { 16, 84, 146, 204 }; double s = i == 0 ? 1 : 0.8, cx = ox[i] + 31 * s, cy = 14 + 33 * s, r = 33 * s;
            return (x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r;
        }

        public void Move(float xd, float yd)
        {
            double x = Sx(xd), y = Sy(yd), now = _now();
            if (_press != null) return;
            double dx = x - _gx, dy = y - _gy;
            switch (_gest)
            {
                case 'c':
                    if (!_gMoved && Math.Sqrt(dx * dx + dy * dy) < 8) return;
                    _gMoved = true;
                    { double d = _glx - y, dts = Math.Max(0.004, (now - _glt) / 1000); _scrollY = Clamp(_scrollY + d, 0, _scrollMax); _scrollV = 0.65 * _scrollV + 0.35 * (d / dts); _glx = y; _glt = now; }
                    return;
                case 'g':
                    if (!_gMoved)
                    {
                        if (Math.Sqrt(dx * dx + dy * dy) < 8) return;
                        _gMoved = true;
                        if (_gIt >= 0 && Math.Abs(dy) > Math.Abs(dx) * 0.7) { PickUp(_gIt, x, y); return; }
                        _wg.Mode = 'h'; _glx = x; _glt = now;
                    }
                    { double d = _glx - x, dts = Math.Max(0.004, (now - _glt) / 1000); bool over = _wg.X < 0 || _wg.X > WgMax; _wg.X += d * (over ? 0.35 : 1); _wg.V = 0.65 * _wg.V + 0.35 * (d / dts); _glx = x; _glt = now; }
                    return;
                case 's':
                    if (!_gMoved) { if (Math.Sqrt(dx * dx + dy * dy) < 8) return; _gMoved = true; Music?.StopPreview(); _previewing = -1; _listDirty = true; _dragT = _slots[_gFrom]; _gest = 'd'; }
                    DragTo(x, y);
                    return;
                case 'd':
                    DragTo(x, y);
                    return;
            }
        }
        void PickUp(int t, double x, double y)
        {
            _gest = 'd'; _gFrom = -1; _dragT = t; _gMoved = true; _wg.Mode = 's';
            Music?.StopPreview(); _previewing = -1; _listDirty = true;
            DragTo(x, y);
        }
        void DragTo(double x, double y)
        {
            _dragX = x; _dragY = y;
            int h = BeatStage.SlotHit(x, y);
            _dragDel = _gFrom >= 0 && h < 0;
            if (h != _hi) { _hi = h; _slotsDirty = true; }
        }

        public void Up(float xd, float yd)
        {
            double x = Sx(xd), y = Sy(yd);
            if (_press != null)
            {
                var a = _pressDo; bool on = Hit(x, y, _pressX - 6, _pressY - 6, _pressW + 12, _pressH + 12);
                _press = null; _pressDo = null;
                if (on) a?.Invoke();
                return;
            }
            char g = _gest; _gest = '\0';
            switch (g)
            {
                case 'c':
                    if (!_gMoved) TapTile(x, y);
                    else _scrolled = true;
                    return;
                case 'g':
                    if (_gMoved) { _wg.Mode = Math.Abs(_wg.V) > 120 ? 'f' : 's'; _wg.Tgt = double.NaN; return; }
                    _wg.Mode = 's';
                    if (_gIt >= 0) { PreviewClip(_gIt); Haptic?.Invoke("tap"); }
                    return;
                case 's':
                    if (!_gMoved && _gFrom >= 0 && _slots[_gFrom] >= 0) { PreviewClip(_slots[_gFrom]); Haptic?.Invoke("tap"); }
                    return;
                case 'd':
                    {
                        int t = _dragT, from = _gFrom, h = BeatStage.SlotHit(x, y);
                        _dragT = -1; _hi = -1; _slotsDirty = true;
                        if (Now != Page.Build) return;
                        if (from < 0) { if (h >= 0) Edit(() => { _slots[h] = t; }); }
                        else if (h >= 0) { if (h != from) Edit(() => { int s = _slots[h]; _slots[h] = _slots[from]; _slots[from] = s; }); }
                        else Edit(() => { _slots[from] = -1; });
                        return;
                    }
            }
        }
        // a long press on a song picks it up (game.js: 0.35 s held without moving)
        void StepHold(double now)
        {
            if (_gest == 'g' && !_gMoved && _gIt >= 0 && now - _gDown >= 350) PickUp(_gIt, _gx, _gy);
        }
        void TapTile(double x, double y)
        {
            var g = BeatCards.GridOf(_owned.Count);
            for (int i = 0; i < _owned.Count; i++)
            {
                double tx = g.X0 + (i % g.Cols) * g.Pitch, ty = g.Y0 + (i / g.Cols) * g.PitchY - _scrollY;
                if (!Hit(x, y, tx, ty, g.W, g.H) || y < _gridTop || y > _gridTop + _gridH) continue;
                string k = _owned[i];
                if (_picks.Contains(k)) _picks.Remove(k);
                else if (_picks.Count < 6) _picks.Add(k);
                else return;
                Tap(); LineUp(); _tilesDirty = true;
                return;
            }
        }
        void StepScroll(double dt)
        {
            StepHold(_now());
            // the pick card's grid: a little momentum after a fling
            if (_gest != 'c' && _scrolled && Math.Abs(_scrollV) > 20) { _scrollY = Clamp(_scrollY + _scrollV * dt, 0, _scrollMax); _scrollV *= Math.Exp(-4 * dt); }
            else if (_gest != 'c') _scrolled = false;
            // the song list (game.js stepScroll)
            if (_wg.Mode == 'i' || _wg.Mode == 'h') return;
            double max = WgMax;
            if (_wg.Mode == 'f')
            {
                _wg.X += _wg.V * dt; _wg.V *= Math.Exp(-3.4 * dt);
                if (_wg.X < 0 || _wg.X > max) _wg.V *= Math.Exp(-16 * dt);
                if (Math.Abs(_wg.V) < 45) _wg.Mode = 's';
            }
            else
            {
                double t = !double.IsNaN(_wg.Tgt) ? _wg.Tgt : Clamp(Math.Round(_wg.X / BeatStage.CardP) * BeatStage.CardP, 0, max), d = t - _wg.X;
                _wg.X += d * Math.Min(1, dt * 12);
                if (Math.Abs(d) < 0.4) { _wg.X = t; _wg.Mode = 'i'; _wg.Tgt = double.NaN; }
            }
        }

        static double Clamp(double v, double a, double b) => v < a ? a : v > b ? b : v;

        // ---- for the checks (tools/unity/club-beat-test) ----
        public void TestSetSong(int[] slots) { _slots = (int[])slots.Clone(); _plan = BeatRules.Plan(_slots); _slotsDirty = _keysDirty = true; UpdateBuild(); }
        public void TestBuild() => BuildCard();
        public void TestBegin() => Begin();
        public void TestHype(double h) { if (_hy != null) _hy.H = h; }
        public void TestResult() { if (_hy == null) { _plan = BeatRules.Plan(_slots); _bld = BeatRules.Score(_plan); _hy = new BeatRules.Hype(_bld.Total); } Result(); }
        public void TestRules() => RulesCard();
        public IList<string> Dancers { get { var o = new List<string>(); foreach (var d in _dancers) o.Add(d.Key); return o; } }
        public IList<string> Crowd { get { var o = new List<string>(); foreach (var d in _crowd) o.Add(d.Key); return o; } }
    }

    /// <summary>CSS timing curves.</summary>
    public static class BeatEase
    {
        /// <summary>cubic-bezier(x1, y1, x2, y2) at t (0..1).</summary>
        public static double Css(double x1, double y1, double x2, double y2, double t)
        {
            if (t <= 0) return 0; if (t >= 1) return 1;
            double u = t;
            for (int i = 0; i < 8; i++)
            {
                double x = Bz(x1, x2, u) - t, d = Dz(x1, x2, u);
                if (Math.Abs(x) < 1e-5) break;
                if (Math.Abs(d) < 1e-6) break;
                u -= x / d; u = u < 0 ? 0 : u > 1 ? 1 : u;
            }
            return Bz(y1, y2, u);
        }
        static double Bz(double a, double b, double u) => 3 * a * u * (1 - u) * (1 - u) + 3 * b * u * u * (1 - u) + u * u * u;
        static double Dz(double a, double b, double u) => 3 * a * (1 - u) * (1 - u) + 6 * (b - a) * u * (1 - u) + 3 * (1 - b) * u * u;
        public static double InOut(double t) => Css(0.42, 0, 0.58, 1, t);
        public static double Out(double t) => Css(0, 0, 0.58, 1, t);
        public static double Ease(double t) => Css(0.25, 0.1, 0.25, 1, t);
    }
}
