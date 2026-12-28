// The Yard Games (develop: the menu's games page in yard mode, opened from the backyard's YARD GAMES button): the page
// of the nine games (YardPageModel.cs: wide poster cards dragged sideways, a game locked until one of its toys is
// bought in the Backyard's catalog) and a game across the page as the app plays it. The games are the app's own
// (yard-games.js v6, yg-intros.js, yg-*.js, landscape, compiled with the rig: YardJs), on the rig's one clock: their
// own layers and creatures are drawn straight from them; the top bar, the hint, their pills and buttons, the toasts,
// the intro's how-to sheet and the results card in the app's look (YardGameArt.cs); their synth sounds as the old
// port's clips (Resources/Yard/sfx). The bests are kept on the device as the page keeps them (yardgames.v1).
//   var y = YardScreen.Create(parent, rosterKeys, nameOf, player, open, need, hidden);   y.OnExit = ...;
using System;
using System.Collections.Generic;
using SquishSquad.Creatures;
using SquishSquad.Creatures.Js;
using SquishSquad.Menu;
using SquishSquad.Ui;
using SquishSquad.Vector;
using UnityEngine;

namespace SquishSquad.Games.Yard.View
{
    public sealed class YardScreen : MonoBehaviour
    {
        public Action OnExit;
        /// <summary>A game started (the house's: the Crib's daily "Send N friends out to play", 2026-12-15).</summary>
        public Action Started;
        /// <summary>Rounds finished (2026-12-11): the squishy who played them and how many (the house makes it hungrier and
        /// sleepier for them), told when the save is read back after a round's result.</summary>
        public Action<string, int> Played;
        IList<string> _roster; Func<string, string> _nameOf;
        const float Off = 20000;
        const string SaveKey = "yardgames.v1";
        static float pk => UiPiece.PxPerDp;
        static readonly Dictionary<string, string> NAMES = new Dictionary<string, string>
        {
            ["hoop"] = "Hoop Shot", ["dunk"] = "Bounce Dunk", ["climb"] = "Hoop Climb", ["soccer"] = "Penalty Kick", ["hop"] = "Hopscotch", ["tramp"] = "Bounce Up", ["slide"] = "Slide & Splash", ["corn"] = "Cornhole", ["pong"] = "Ping-Pong",
        };

        Camera _cam; Transform _root;
        float _w, _h;
        YardSave _save = new YardSave();
        bool _muted;
        SquishSquad.Audio.ISndLoop _amb;   // (the yard's quiet ambience)

        // pieces
        readonly Dictionary<string, UiPiece> _p = new Dictionary<string, UiPiece>();
        readonly HashSet<string> _used = new HashSet<string>();
        const int O = 200;
        AudioSource _au; readonly Dictionary<string, AudioClip> _clips = new Dictionary<string, AudioClip>();

        /// <summary>player: the menu's creature (it plays every game, as the app's page picks it); open: is a game open
        /// (HouseYard.Locked: a toy of it bought); need: what a locked game's tap says (HouseYard.NeedText); hidden: a game
        /// left off the page (config/hiddenGames: House/HouseGames); styles: a game's styles the player doesn't own
        /// (HouseYard.StyleLocks: option id -> what its tap says, null when owned); lens: a game's run lengths (HouseYard.Lens).</summary>
        public static YardScreen Create(Transform parent, IList<string> roster, Func<string, string> nameOf, string player = null, Func<string, bool> open = null, Func<string, string> need = null, Func<string, bool> hidden = null, Func<string, IDictionary<string, string>> styles = null, Func<string, IList<(string label, double len, string need)>> lens = null)
        {
            var go = new GameObject("yard games"); go.transform.SetParent(parent, false);
            var s = go.AddComponent<YardScreen>(); go.AddComponent<YardLate>();
            s._player = player; s._open = open; s._need = need; s._hidden = hidden; s._styles = styles; s._lens = lens;
            s._roster = roster != null && roster.Count > 0 ? roster : Pool;
            s._nameOf = nameOf ?? (k => string.IsNullOrEmpty(k) ? k : char.ToUpperInvariant(k[0]) + k.Substring(1));
            return s;
        }

        /// <summary>Whether the creature that plays is too worn out to (its needs in the house: HouseNeeds.CantPlay): the word
        /// for why and what a tap on a game says; null when it can. Asked as the page opens: they don't change under it.</summary>
        public Func<string, (string word, string text)?> TooLow;

        /// <summary>Another creature was chosen on the Characters page (CHANGE): it's the menu's creature now.</summary>
        public Action<string> Picked;

        // the yard's own creatures (yg-intros.js POOL, without the ones whose groups aren't out: Pip, Nimbo, Sealy)
        static readonly string[] Pool = { "biscuit", "mallow", "ribbit", "bao", "mittens", "frybo", "poppy" };

        double Now => Time.unscaledTimeAsDouble * 1000;
        string PlayerKey => _player != null && _roster.Contains(_player) ? _player : _roster.Contains("mittens") ? "mittens" : _roster[0];

        void Start() { using (SquishSquad.App.PerfLog.Span("open: yard start")) StartHere(); }
        void StartHere()
        {
            _w = Screen.width; _h = Screen.height;
            _cam = gameObject.AddComponent<Camera>();
            _cam.orthographic = true; _cam.orthographicSize = _h / 2f; _cam.depth = 20;
            _cam.clearFlags = CameraClearFlags.SolidColor; _cam.backgroundColor = new Color32(0x6b, 0x44, 0x26, 0xff);
            _cam.nearClipPlane = -10; _cam.farClipPlane = 10;
            _cam.allowHDR = false; _cam.allowMSAA = false;   // (as the menu's: no float or multisampled screen to draw into and copy out)
            transform.localPosition = new Vector3(Off + _w / 2f, -_h / 2f, -5f);
            _cam.enabled = false;   // (what was up stays till the page is made: PageOpens)
            _root = new GameObject("yard world").transform; _root.SetParent(transform.parent, false); _root.localPosition = new Vector3(Off, 0, 0);
            _au = gameObject.AddComponent<AudioSource>(); _au.playOnAwake = false;
            SvgText.Install();
            Load();
            // the loading cover's squishy frames, loading in the background as the page opens (the launch screen's:
            // ~30 MB once all 280 are in, let go in OnDestroy; without it each pop's first frame waits for its file)
            SquishSquad.App.ScreenHost.PreloadPictures(SquishSquad.Ui.Screens.LaunchLoading.AllPictures());
        }

        void OnDestroy()
        {
            _amb?.Stop(); _amb = null;
            if (_opening != null) { _opening = null; try { YardJs.Close(); } catch (Exception) { } }   // (a game half open: left)
            EndGame(); ClosePage(); DropCharacters();
            ClearCover();   // (the rig's clock is everyone's: never left held)
            _loadHost?.Dispose();
            SquishSquad.App.ScreenHost.ForgetPictures(SquishSquad.Ui.Screens.LaunchLoading.Dir);   // (their part is over: ~30 MB)
            if (_root != null) Destroy(_root.gameObject);
        }

        // ---------- saving (the page's yardgames.v1, as it is) ----------
        void Load()
        {
            try { _save = YardSave.Parse(PlayerPrefs.GetString(SaveKey, "{}")); } catch (Exception) { _save = new YardSave(); }
            _muted = PlayerPrefs.GetString(SaveKey + ".mute", "0") == "1";
        }
        // after a game: the realm's copy (its bests and plays) kept on the device
        void SyncSave()
        {
            FlushSaves();
            string s = null;
            try { s = YardJs.Saved(); } catch (Exception) { }
            if (string.IsNullOrEmpty(s)) return;
            var was = _save;
            _save = YardSave.Parse(s);
            int rounds = YardSave.PlaysOf(_save) - YardSave.PlaysOf(was);   // (the games count a play at each round's result)
            if (rounds > 0) Played?.Invoke(PlayerKey, Math.Min(rounds, 3));   // (more at once: a save out of step, not rounds)
            PlayerPrefs.SetString(SaveKey, s);
            PlayerPrefs.Save();
            SquishSquad.Screens.Achieve.Poke();   // (the achievements read the bests and plays again; 2026-12-11)
        }

        // (2026-12-20) the results' bests kept a moment after the card is up, a part a frame: all in the card's first frame
        // (the save read and parsed, the round told to the house and the gem jar, the device's file written) they were ~60 ms
        // of the Galaxy A16. SyncSave (the game left, the app put away) does what's left of them at once
        readonly List<(string what, Action a)> _saves = new List<(string, Action)>();
        int _saveAt;
        void SyncSaveSoon()
        {
            FlushSaves();
            string s = null; int rounds = 0;
            _saves.Add(("yard: save read", () =>
            {
                try { s = YardJs.Saved(); } catch (Exception) { }
                if (string.IsNullOrEmpty(s)) { s = null; return; }
                var was = _save; _save = YardSave.Parse(s);
                rounds = YardSave.PlaysOf(_save) - YardSave.PlaysOf(was);
            }));
            _saves.Add(("yard: round told", () => { if (s != null && rounds > 0) Played?.Invoke(PlayerKey, Math.Min(rounds, 3)); }));
            _saves.Add(("yard: save written", () => { if (s != null) { PlayerPrefs.SetString(SaveKey, s); PlayerPrefs.Save(); } }));
            _saves.Add(("yard: achievements", () => { if (s != null) SquishSquad.Screens.Achieve.Poke(); }));
            _saveAt = Time.frameCount + 40;
        }
        void SaveStep()
        {
            if (_saves.Count == 0 || Time.frameCount < _saveAt) return;
            _saveAt = Time.frameCount + 5;
            var (what, a) = _saves[0]; _saves.RemoveAt(0);
            long p = SquishSquad.App.PerfLog.Mark();
            a();
            SquishSquad.App.PerfLog.Add(what, p);
        }
        void FlushSaves() { while (_saves.Count > 0) { var a = _saves[0].a; _saves.RemoveAt(0); a(); } }

        void Sfx(string n)
        {
            if (_muted || !SquishSquad.Audio.Sfx.EffectsOn) return;
            if (!_clips.TryGetValue(n, out var c)) { c = Resources.Load<AudioClip>("Yard/sfx/" + n); _clips[n] = c; }
            if (c != null) _au.PlayOneShot(c, 0.8f);
        }
        // (2026-12-19) every sound read from its file while the loading cover is up, one a frame: read when first heard, one
        // took 290 ms of the Galaxy A16 in the middle of a ride (its file waits behind whatever else is being read)
        static readonly string[] SfxNames = { "boing", "clang", "miss", "pop", "score", "splash", "swish", "tap", "thud", "tick", "whoosh", "win" };
        System.Collections.IEnumerator LoadSfx()
        {
            foreach (var n in SfxNames)
            {
                if (_clips.ContainsKey(n)) continue;
                var r = Resources.LoadAsync<AudioClip>("Yard/sfx/" + n);
                yield return r;
                var c = r.asset as AudioClip; if (c == null) continue;
                _clips[n] = c;
                if (c.loadState == AudioDataLoadState.Unloaded) c.LoadAudioData();
                yield return null;
            }
        }

        // ---------- pieces ----------
        UiPiece P(string id, int order)
        {
            if (!_p.TryGetValue(id, out var p)) { p = UiPiece.Create(_root, "yard " + id, order); _p[id] = p; }
            p.Visible = !_hold; p.Opacity = 1; p.Order = order; _used.Add(id); return p;
        }
        // ---- staged drawing (2026-11-30): what's about to be shown drawn behind what's still up, a picture a frame (`_hold`:
        // its pieces stay hidden): the intro's sheet behind the games' page, a game's layers and HUD behind its intro. A
        // game's sheet, then its first frame, were one frame each of everything (0.5-0.9 s and 0.15-0.4 s on the A15).
        bool _hold, _pending;
        int _heldDraws;
        const int HeldAFrame = 1;
        // the piece's picture: now, or, held back, when its turn comes (_pending: there's more to draw)
        void Draw(UiPiece p, string svg, float w, float h, float margin)
        {
            if (p.Needs(svg, w, h)) _drewTotal++;   // (a picture drawn, or still to come: the loading cover waits for these to settle, DriveCover; most pieces are given theirs every frame, unchanged)
            p.SetSvg(svg, w, h, margin);
            if (_hold && p.ToCome) _pending = true;   // (on the stage: PieceStage, its scene on another thread, drawn when there's a frame for it)
        }
        // (from a game's opening to its PLAY: what's drawn behind the games' page or the sheet)
        PieceStage _pstage;
        void StageOn() { if (_pstage == null && SquishSquad.App.PerfLab.StagedOpen) _pstage = new PieceStage(_root); }
        void StageOff() { _pstage?.Close(); _pstage = null; }
        // (a toast's piece goes with it: each toast has its own)
        void HideUnused()
        {
            List<string> gone = null;
            foreach (var kv in _p)
            {
                if (_used.Contains(kv.Key)) continue;
                if (kv.Key.StartsWith("toast", StringComparison.Ordinal)) (gone ??= new List<string>()).Add(kv.Key); else kv.Value.Visible = false;
            }
            if (gone != null) foreach (var k in gone) { Destroy(_p[k].gameObject); _p.Remove(k); }
        }
        void Show(string id, YardDraw d, int order)
        {
            var p = P(id, order);
            Draw(p, d.Svg, (float)(d.W * _gm.G.K), (float)(d.H * _gm.G.K), (float)(d.Margin * _gm.G.K));
            p.Transform = d.M;
            p.Opacity = (float)d.Opacity;
            p.Sweep = d.Sweep;
        }

        // ---------- a game ----------
        string _game, _lastPhase; YardGameModel _gm;
        readonly Dictionary<object, Cr> _crs = new Dictionary<object, Cr>();
        readonly Dictionary<string, string> _layerMarkup = new Dictionary<string, string>();

        sealed class Cr { public GameObject Root, Inner; public CreatureView V; public HostRig Rig; public double S0; public bool Seen; }
        // a rig a game mounted (its host's <svg> on the stand-in), for CreatureView
        sealed class HostRig : IRigFrames, IRigTree, IRigStill
        {
            readonly V _host; readonly RigTreeRing _trees = new RigTreeRing();
            public HostRig(V host) { _host = host; }
            public string FrameAt(float s) => RigThread.Run(() => { var svg = Dom.FirstSvg(_host); return svg.IsNullish ? null : Dom.Serialize(svg); });
            public SvgNode TreeAt(float s) => RigThread.Run(() => { var svg = Dom.FirstSvg(_host); if (svg.IsNullish) return null; _read = Ticked(); return _trees.Next().Build(svg); });
            // when the rig last ticked (rive-rig's sqT, by yard-host.js's link to it), as its tree was last read; NaN: not known
            double _read = double.NaN; volatile bool _still;
            double Ticked() { var I = Rt.Get(_host, "__sqI"); if (I.IsNullish) return double.NaN; var t = Rt.Get(I, "sqT"); return t.IsNullish ? double.NaN : Rt.ToNum(t); }
            public bool StillNow() => _still = SquishSquad.App.PerfLab.StillRigs && Ticked() == _read;   // (NaN: never equal)
            public void Unread() { _read = double.NaN; _still = false; }
            public bool Dirty => !_still;
            public void Play(string move) { }
        }

        // (2026-11-30) The game is opened on the rig's thread (its creatures mounted, its stage built: 0.3-0.5 s of the A15's)
        // while the games' page stays up and moving (RigThread.PostLong), then its sheet is drawn behind the page, a picture
        // a frame, and shown when all of it is there.
        string _playWant;
        string _opening; int _opened;   // (1: open, 2: it can't)
        bool _staged;
        void Play(string id)
        {
            if (_opening != null || _playWant != null) return;
            // (2026-12-09) the loading cover up at the tap, over the page; the game is opened once it's opaque and a poster
            // being made on the rig's thread is done (UpdateHere: OpenGame), then drawn under it
            ArmCover();
            _playWant = id;
        }
        void OpenGame(string id)
        {
            _playWant = null;
            EndGame();
            bool ok = false;
            try { ok = NativeRig.Tick() && RigThread.Here(() => YardJs.Available); }
            catch (Exception e) { Debug.LogWarning("[YardScreen] " + id + ": " + e.Message); }
            if (!ok) { Debug.LogWarning("[YardScreen] the yard games can't run"); ClearCover(); OpenPage(); return; }
            _opening = id; _opened = 0;
            StartCoroutine(LoadSfx());
            _amb?.Stop(); _amb = _muted ? null : SquishSquad.Audio.Snd.Loop("amb/yard");
            // the styles the player doesn't own: read here, on the main thread (PerfLab yardall=1: every style open too, the
            // best picked, so a tour measures the same game: Slide & Splash's Rainbow, the longest)
            var key = PlayerKey; var locks = _styles?.Invoke(id);
            if (locks != null && SquishSquad.App.PerfLab.YardAll) { var all = new Dictionary<string, string>(); foreach (var k in locks.Keys) all[k] = null; locks = all; }
            var lens = _lens?.Invoke(id);   // (the run lengths: yardall=1 opens them all as well)
            if (lens != null && SquishSquad.App.PerfLab.YardAll) { var all = new List<(string, double, string)>(); foreach (var l in lens) all.Add((l.label, l.len, null)); lens = all; }
            YardJs.CamLite = SquishSquad.App.PerfLab.CamLite;
            RigThread.PostLong(() =>
            {
                bool done = false;
                try { YardJs.Locks(id, locks); YardJs.Lens(id, lens); done = YardJs.Open(id, key); }
                catch (Exception e) { Debug.LogWarning("[YardScreen] " + id + ": " + e.Message); }
                System.Threading.Volatile.Write(ref _opened, done ? 1 : 2);
            });
            // (2026-12-19, round 6) the ad SDK starts here, under the loading cover, while the rig's thread opens the game:
            // asked first at the result, its start (the Java classes loaded, 9-20 ms on the Galaxy A16) landed on the result
            // card's first frame (Hoop's 100 ms). As the React Native app does, a game's opening starts it; the ×2's ad then
            // loads during the play
            AdHook.Ready();
        }
        // the game being opened: there yet?
        void Opening()
        {
            int o = System.Threading.Volatile.Read(ref _opened);
            if (o == 0 || RigThread.Busy) return;
            var id = _opening; _opening = null;
            if (o == 2) { Debug.LogWarning("[YardScreen] the yard games can't run"); try { YardJs.Close(); } catch (Exception) { } ClearCover(); OpenPage(); return; }
            StageOn();
            _game = id; _staged = true; _preparing = true; _stagedFrames = 0; _prepared = 0; _prepPart = 0;
            _gm = new YardGameModel(_w / pk, _h / pk);
            // (2026-12-21, the user: "make the yard how to plays with pictures like the park") HOW TO PLAY as the park's
            // picture pages (YardHowTo, HowToOverlay) over the game, on its own clock; GOT IT! goes on as the sheet's did
            _howTo = null; _htSeen = false; _htClock = new SquishSquad.Anim.Ticker(Now);
            if (_gm.Popup && YardHowTo.Pages(id) != null) _howTo = new SquishSquad.Games.Shared.HowToOverlay("yard." + id, (float)_gm.G.SW, (float)_gm.G.SH, () => YardHowTo.Pages(id)) { OnClose = HowToClosed };
            _gm.Pictures = _howTo != null;
            Started?.Invoke();
        }
        int _stagedFrames, _prepared, _prepPart;
        bool _preparing;

        bool? _busyTold;
        void EndGame()
        {
            _busyTold = null;
            if (_game == null) return;   // (on the page: a loading cover just armed for the game being opened stays)
            ClearCover();
            _staged = _preparing = false;
            StageOff();
            try { YardJs.Close(); } catch (Exception) { }
            SyncSave();
            foreach (var c in _crs.Values) if (c.Root != null) Destroy(c.Root);
            _crs.Clear(); _layerMarkup.Clear(); _sprites?.Clear();
            // (2026-11-29) the game's pieces go with it (the layers' runs, the poster, the frame, the HUD and cards): they
            // stayed hidden with their textures, some as big as the frame (~30-60 MB), until the screen closed; the next
            // game makes its own (P)
            foreach (var p in _p.Values) if (p != null) Destroy(p.gameObject);
            _liveStage?.Drop(); _liveStage = null;
            _posterStage?.Drop(); _posterStage = null;
            _p.Clear(); _runs.Clear(); _keep.Clear(); _layerId.Clear(); _layerSeen.Clear(); _wide.Clear(); _camFade.Clear(); _camK.Clear(); _camNow.Clear(); _defsSeen.Clear(); _defsAll = null; _posterEl = null; _posterInner = null; _posterSvg = null;
            if (_htPics) ForgetStills();
            _game = null; _gm = null; _lastPhase = null; _howTo = null; _htClock = null;
            _down = false; _press = null;
        }

        void DrawGame(double now)
        {
            var g = _gm.G;
            long p0 = SquishSquad.App.PerfLog.Mark();
            var u = YardJs.Ui(); _ui = u;
            if (u.Phase == "result" && u.Res != null) ResultCoins(u);
            SquishSquad.App.PerfLog.Add("yard: ui state", p0);
            // a move into the play without a tap seen (a game restarting itself): the cover over it as well (taps on
            // PLAY and the results' buttons arm it in GameInput, earlier)
            // (2026-12-21: the intro's a card over the game itself now, YardGameArt.Popup: GOT IT! goes straight on, no cover)
            if (u.Phase == "play" && ((_lastPhase == "intro" && !_gm.Popup) || _lastPhase == "result") && !_loadOn) ArmCover();
            // (the page's wood behind the frame: no longer drawn, the frame is full screen since 2026-12-19)
            // (2026-11-30: the sheet's and the game's each their own: the game's is drawn behind the sheet, Prepare; its shadow's blur
            //  over the whole screen was ~220 ms of the A15's GPU in PLAY's first frame)
            bool onSheet = u.Phase == "intro" && !_gm.Popup;
            Show(onSheet ? "frame" : "frame-play", _gm.Frame(onSheet ? "#24103e" : "#eaf7ff"), O - 5);
            // the intro's poster (its creature a still in it: posterRig)
            var poster = V.Null;
            if (u.Phase == "intro" && !_gm.Popup) { var art = YardJs.Art(); poster = art.IsNullish ? V.Null : YardJs.FirstSvg(art); }
            int order = O;
            // (2026-11-29) while the poster is up it covers the stage: every poster's own sky reaches far past the frame (and
            // .yg-ov.yg-intro is opaque under it), and the creatures stand inside the frame. The layers and creatures under it
            // were walked, serialised and drawn every frame unseen; now the layers aren't, and the creatures are switched off
            // (a CreatureView draws nothing while off). The game's own loop runs on as before (NativeRig.Tick).
            if (!poster.IsNullish)
            {
                foreach (var c in _crs.Values) if (c.Root != null) c.Root.SetActive(false);
                _sprites?.EndFrame(keep: true);   // (what's drawn behind it, kept for PLAY)
            }
            else { _preparing = false; if (_pstage != null) StageOff(); DrawStage(g, ref order); }
            if (!poster.IsNullish)
            {
                // (2026-11-29) serialised again only while a slot's creature is still being posed: once posterRig has kept its
                // stills nothing changes the poster (it was ~60 KB of markup made and compared every frame of the intro)
                if (!ReferenceEquals(poster.O, _posterEl) || !_posterStill)
                {
                    _posterStill = !YardJs.PosterRigsRunning();
                    _posterInner = Inner(YardJs.Markup(poster)); _posterEl = poster.O;
                }
                var inner = _posterInner;
                var p = P("poster", order++);
                // (2026-11-30: while its creatures come in, one after another, its picture is drawn on the stage (PieceStage), a
                //  newer one once the last is there: each was ~20 ms of the main thread and ~65 ms of GPU in one frame)
                bool last0 = _layerMarkup.TryGetValue("poster", out var last);
                if ((!last0 || !ReferenceEquals(last, inner) && last != inner) && !(last0 && (_pstage != null && _staged || p.ToCome)))
                {
                    _layerMarkup["poster"] = inner;
                    // (the rig's fabric tile: left out, as the poster's still is drawn here as one picture)
                    _posterSvg = StageSvg("", Grain.Replace(inner, "data-grain=\""));
                }
                // (2026-12-08: PLAY AGAIN's intro has no stage, Opening's being closed by then, and its poster is posed again:
                //  it was drawn whole frame after frame, ~65 ms of the A15's GPU each, 15 fps for 1.4 s. Now, when there's a
                //  picture up already, the newer one waits its turn on the poster's own stage, the old one shown meanwhile)
                float pw = (float)(780 * g.Su * g.K), ph = (float)(360 * g.Su * g.K);
                if (_posterSvg != null)
                {
                    if (_pstage == null && last0) { if (p.Needs(_posterSvg, pw, ph)) _drewTotal++; (_posterStage ??= new PieceStage()).Put1(p, _posterSvg, pw, ph, 2); _posterStage.Step(); }
                    else Draw(p, _posterSvg, pw, ph, 2);
                }
                p.Transform = g.Over;
            }
            // what Unity draws itself: the top bar, the hint, the games' own pills and buttons, the toasts, the cards
            _gm.Held = Held();
            int n = 0;
            long p3 = SquishSquad.App.PerfLog.Mark();
            foreach (var d in _gm.Draw(u, now)) Show(Head(d.Key), d, O + 1000 + n++);
            SquishSquad.App.PerfLog.Add("yard: hud", p3);
            HowToFrame(u);
            if (!poster.IsNullish && !_hold && !_preparing && _pstage != null)
            {
                if (_pstage.Step() && _posterStill) StageOff();   // (the last of its creatures is in its picture)
            }
            // (the sheet is up: the game behind it drawn meanwhile, a picture a frame: its layers, its HUD as it starts)
            if (!poster.IsNullish && !_hold && _preparing)
            {
                Prepare(u, g, now);
                foreach (var _ in _gm.Draw(u, now)) { }   // (what's on screen is the sheet's again: its buttons' places)
            }
            // (the bests kept as soon as the results are up)
            if (u.Phase == "result" && _lastPhase != "result") SyncSaveSoon();
            SaveStep();
            _lastPhase = u.Phase;
        }
        object _posterEl; string _posterInner, _posterSvg; bool _posterStill;

        // ---- HOW TO PLAY's pictures (2026-12-21): up as the game opens, over everything; PLAY AGAIN goes straight on without
        // it (2026-12-24, as the park's games; a game with choices: to its CHOOSE & GO, whose back button still shows it);
        // its pieces as the park's (one each, drawn again only when a layer's markup changes: HowToOverlay)
        SquishSquad.Games.Shared.HowToOverlay _howTo;
        SquishSquad.Anim.Ticker _htClock;
        bool _htSeen;   // (shown since the game opened)
        readonly List<SquishSquad.Ui.Screens.ScreenPiece> _htPieces = new List<SquishSquad.Ui.Screens.ScreenPiece>();
        void HowToFrame(YardUi u)
        {
            if (_howTo == null) return;
            var was = SquishSquad.Anim.Ticker.Default;
            SquishSquad.Anim.Ticker.Default = _htClock;
            try
            {
                _htClock.Tick(Now);
                if (u.Phase == "intro" && _lastPhase != "intro" && !_gm.Picking)
                {
                    if (_htSeen) GoOn();
                    else { _htSeen = true; _howTo.Show(); }
                }
                _htPieces.Clear();
                _howTo.AddPieces(_htPieces);
                // (the card gone: its stills let go, as the park's poses are: HowToArt.ForgetPoses)
                if (_howTo.Shown) _htPics = true; else if (_htPics) ForgetStills();
            }
            finally { SquishSquad.Anim.Ticker.Default = was; }
            int k = 0;
            foreach (var sp in _htPieces)
            {
                var p = P("ht " + sp.Id, O + 3000 + k++);
                if (sp.Solid != null) { if (_htSolid != sp.Solid + sp.W + "x" + sp.H) { p.SetColor(sp.Solid, sp.W, sp.H); _htSolid = sp.Solid + sp.W + "x" + sp.H; } }
                else Draw(p, sp.Svg, sp.W, sp.H, sp.Margin);
                p.Transform = sp.Transform;
                p.Opacity = sp.Opacity;
            }
        }
        string _htSolid;
        bool _htPics;
        void ForgetStills()
        {
            _htPics = false;
            var forget = SquishSquad.Ui.Cards.TwistShotCard.Forget;
            if (forget != null && _game != null) foreach (var path in YardHowTo.Pictures(_game)) forget(path);
        }
        // (back from CHOOSE & GO: HOW TO PLAY again, as the sheet was under it)
        void ShowHowTo()
        {
            if (_howTo == null) return;
            var was = SquishSquad.Anim.Ticker.Default;
            SquishSquad.Anim.Ticker.Default = _htClock;
            try { _howTo.Show(); } finally { SquishSquad.Anim.Ticker.Default = was; }
        }
        // GOT IT!: what the sheet's PLAY did (a game with choices: its CHOOSE & GO screen; else the game)
        void HowToClosed()
        {
            if (_gm == null || _ui == null || _ui.Phase != "intro") return;
            Sfx("tap");
            GoOn();
        }
        void GoOn()
        {
            if (YardGameModel.HasChoices(_ui))
            {
                _gm.PickWhat = _game == "slide" ? "Slide" : _game == "tramp" ? "Trampoline" : "Style"; _gm.PickLen = "Run length";
                _gm.Pick(true, Now);
            }
            else Tell(() => YardJs.Click("play"));
        }
        bool HowToTouch(bool down, bool up, double xdp, double ydp)
        {
            if (_howTo == null || !_howTo.Open) return false;
            var was = SquishSquad.Anim.Ticker.Default;
            SquishSquad.Anim.Ticker.Default = _htClock;
            try { if (down) _howTo.Down((float)xdp, (float)ydp); else if (up) _howTo.Up((float)xdp, (float)ydp); else _howTo.Move((float)xdp, (float)ydp); }
            finally { SquishSquad.Anim.Ticker.Default = was; }
            _down = false; _press = null;
            return true;
        }
        PieceStage _posterStage;

        void Prepare(YardUi u, YardGeom g, double now)
        {
            long p0 = SquishSquad.App.PerfLog.Mark();
            _hold = true; _pending = false; _heldDraws = 0;
            YardWorldPic.Missing = false; YardSprites.Held = true; YardSprites.Pending = false;
            try
            {
                int order = O;
                Show("frame-play", _gm.Frame("#eaf7ff"), O - 5);
                // (round 6, 2026-12-19: its first four frames each begin one part more: the layers' markup read (kept for the next
                //  frames), the layers drawn, the game's HUD, the CHOOSE & GO screen. All in the first one was a frame of 100-250 ms
                //  behind Slide & Splash's and Bounce Up's sheets on the Galaxy A16)
                int part = SquishSquad.App.PerfLab.PrepSpread ? _prepPart++ : 3;
                DrawStage(g, ref order, part == 0);
                foreach (var c in _crs.Values) if (c.Root != null) c.Root.SetActive(false);
                _sprites?.HideAll();
                var phase = u.Phase; var sheet = u.IntroSheet;
                u.Phase = "play"; u.IntroSheet = null;
                int n = 0;
                _gm.Behind = true;   // (the sheet's pop and the score's bump keep their clocks)
                long p2 = SquishSquad.App.PerfLog.Mark();
                if (part >= 2) foreach (var d in _gm.Draw(u, now))
                {
                    // (not the pieces the sheet shows itself: theirs are as they are)
                    var id = Head(d.Key);
                    if (_used.Contains(id)) continue;
                    Show(id, d, O + 1000 + n++);
                }
                u.Phase = phase; u.IntroSheet = sheet;
                SquishSquad.App.PerfLog.Add("yard: prepared hud", p2); p2 = SquishSquad.App.PerfLog.Mark();
                // (round 6, 2026-12-19: and the CHOOSE & GO screen PLAY opens, on the games that have one: its card was parsed and
                //  drawn whole in the tap's frame, ~73 ms of the Galaxy A16's main thread and ~64 ms of GPU)
                if (part >= 3 && SquishSquad.App.PerfLab.PickAhead && !_gm.Picking && YardGameModel.HasChoices(u))
                {
                    _gm.Picking = true;
                    foreach (var d in _gm.Draw(u, now))
                    {
                        var id = Head(d.Key);
                        if (_used.Contains(id)) continue;
                        Show(id, d, O + 1000 + n++);
                    }
                    _gm.Picking = false;
                    SquishSquad.App.PerfLog.Add("yard: prepared choose & go", p2);
                }
                _gm.Behind = false;
                // (2026-12-08: with moving pictures, till its elements count as still: a new one counts as changing for
                //  YardSprites.Settle frames, and 4 frames drew every run under its changing key, so PLAY's first frame found
                //  none of its still runs drawn (Hoop Climb: 8 pictures as big as the frame, 0.5-0.6 s of the A15's at each PLAY))
                int need = _sprites != null ? YardSprites.Settle + 3 : 3;
                if (part >= 3 && !_pending && !YardWorldPic.Missing && !YardSprites.Pending && ++_prepared > need) _preparing = false;   // (all of it there)
            }
            catch (Exception e) { Debug.LogWarning("[YardScreen] prepare: " + e); _preparing = false; }
            finally { _hold = false; YardSprites.Held = false; if (_gm.Behind) _gm.Picking = false; _gm.Behind = false; }
            _pstage?.Step();
            SquishSquad.App.PerfLog.Add("yard: prepared behind the sheet", p0);
        }

        // the game's layers bottom to top: its <svg>s (each cut to the frame, every layer's shared defs in each) and its
        // creature layers (each creature by its depth)
        readonly List<(string markup, string inner)> _defsSeen = new List<(string, string)>(), _defsNow = new List<(string, string)>();
        string _defsAll;
        readonly List<string> _wholeInner = new List<string>();
        readonly Dictionary<int, (string[] kids, object[] ids)> _kidsOf = new Dictionary<int, (string[], object[])>();
        readonly Dictionary<int, List<V>> _spriteKids = new Dictionary<int, List<V>>();
        readonly Dictionary<int, (string[] kids, object[] ids)> _scratch = new Dictionary<int, (string[], object[])>();
        readonly List<V> _childBuf = new List<V>();
        readonly HashSet<object> _seen = new HashSet<object>();
        readonly List<object> _gone = new List<object>();
        readonly DomKeep _keep = new DomKeep();   // (the layers' elements' markup, written again as they change)
        // (`read`: only their markup, kept for the frames after)
        void DrawStage(YardGeom g, ref int order, bool read = false)
        {
            long p1 = SquishSquad.App.PerfLog.Mark();
            if (Time.frameCount % 300 == 0) _keep.Trim(Time.frameCount, 300);
            var stage = YardJs.Stage();
            // (pictures that move only where the world moves under a camera: Bounce Up, Slide & Splash, Bounce Dunk's
            // court and yard sliding by, Hoop Climb's going down; the other games change in place, and walking their
            // layers cost more than it saved)
            bool runs = SquishSquad.App.PerfLab.YardRuns, sprites = runs && SquishSquad.App.PerfLab.YardSprites && (_game == "tramp" || _game == "slide" || _game == "dunk" || _game == "climb");
            _kidsOf.Clear(); _spriteKids.Clear(); _defsNow.Clear(); _camNow.Clear();
            var whole = new Dictionary<int, string>();
            for (int i = 0; i < stage.Count; i++)
            {
                if (YardJs.Tag(stage[i]) != "svg") continue;
                if (YardJs.Has(stage[i], "yg-cam"))
                {
                    // (its picture changes every frame: read whole, not child by child, nor kept)
                    var cm = Inner(YardJs.Markup(stage[i])); whole[i] = cm; _camNow.Add(i);
                    int d0 = cm.IndexOf("<defs", StringComparison.Ordinal), d1 = d0 < 0 ? -1 : cm.IndexOf("</defs>", d0, StringComparison.Ordinal);
                    if (d1 > 0) AddDefs(cm.Substring(d0, d1 + 7 - d0));
                    continue;
                }
                if (sprites)
                {
                    // (the layer's elements, walked by YardSprites; their defs from the <defs> ones, serialised once: the
                    // walk takes the same markup)
                    var cs = YardJs.Children(stage[i]);
                    foreach (var c in cs) if (YardJs.Tag(c) == "defs") { var m = _keep.Markup(c, Time.frameCount); (_sprites ??= new YardSprites(_root)).Given(c.O, m); AddDefs(m); }
                    _spriteKids[i] = cs;
                    continue;
                }
                if (runs)
                {
                    // (each top-level child's markup on its own: what changed, LayerRuns; their defs from the <defs> ones)
                    // (2026-12-19, round 6: the children read into a kept list and kept arrays, one set a stage place, sized again only
                    //  when the count changes: Ping-Pong's backdrop, ~640 children, made ~40 KB of lists and arrays a frame. LayerRuns
                    //  keeps its own copy for the next frame's comparison)
                    var cs = YardJs.Children(stage[i], _childBuf);
                    if (!_scratch.TryGetValue(i, out var sc) || sc.kids.Length != cs.Count) _scratch[i] = sc = (new string[cs.Count], new object[cs.Count]);
                    var kids = sc.kids; var ids = sc.ids;
                    for (int k = 0; k < cs.Count; k++)
                    {
                        ids[k] = cs[k].O;
                        kids[k] = _keep.Markup(cs[k], Time.frameCount);
                        if (kids[k].StartsWith("<defs", StringComparison.Ordinal)) AddDefs(kids[k]);
                    }
                    _kidsOf[i] = (kids, ids);
                    continue;
                }
                var inner = Inner(_keep.Markup(stage[i], Time.frameCount)); whole[i] = inner; DefsIn(inner, null);
            }
            // (2026-11-29) every layer's defs as one string, made again only when one of them changed: the same string as last
            // frame lets YardDefs and YardSprites see it unchanged by reference instead of comparing it each time
            bool same = _defsAll != null && _defsNow.Count == _defsSeen.Count;
            for (int k = 0; same && k < _defsNow.Count; k++) same = ReferenceEquals(_defsNow[k].inner, _defsSeen[k].inner);
            if (!same)
            {
                var defs = new System.Text.StringBuilder();
                foreach (var d in _defsNow) defs.Append(d.inner);
                _defsAll = defs.ToString();
            }
            _defsSeen.Clear(); _defsSeen.AddRange(_defsNow);
            string defsAll = _defsAll;
            SquishSquad.App.PerfLog.Add("yard: layers' markup", p1);
            if (read) return;
            _seen.Clear();
            long p2 = SquishSquad.App.PerfLog.Mark();
            for (int i = 0; i < stage.Count; i++)
            {
                var el = stage[i];
                if (YardJs.Tag(el) == "svg")
                {
                    int lid = LayerId(el); var fx = LayerFx(el, g);
                    if (_camNow.Contains(i)) { CamLayer(lid, whole[i], defsAll, ref order, g, fx); continue; }
                    if (_spriteKids.TryGetValue(i, out var sk)) { SpriteLayer(lid, sk, defsAll, ref order, g); continue; }
                    if (_kidsOf.TryGetValue(i, out var kids)) { LayerRuns(lid, kids.kids, kids.ids, defsAll, ref order, g, fx); CamAfter(lid, ref order, g, fx); continue; }
                    if (!whole.TryGetValue(i, out var inner)) continue;
                    string id = "layer" + lid, key = inner;
                    var p = P(id, order++);
                    if (!_layerMarkup.TryGetValue(id, out var last) || last != key || _wide.Contains(id) != fx.Wide)
                    {
                        _layerMarkup[id] = key;
                        LayerDraw(p, id, inner, defsAll, fx, g);
                        if (_pending) _layerMarkup.Remove(id);
                    }
                    LayerPlace(p, fx, _wide.Contains(id), g);
                    CamAfter(lid, ref order, g, fx);
                    continue;
                }
                if (!YardJs.Has(el, "yg-crl")) continue;
                long pb = SquishSquad.App.PerfLog.Mark();
                var hosts = YardJs.Children(el);
                var byZ = new List<(double z, int k, double[] box)>();
                for (int k = 0; k < hosts.Count; k++) { var b = YardJs.Box(hosts[k]); byZ.Add((b[7], k, b)); }
                byZ.Sort((a, b) => a.z != b.z ? a.z.CompareTo(b.z) : a.k.CompareTo(b.k));
                SquishSquad.App.PerfLog.Add("yard: creature boxes", pb);
                long pp = SquishSquad.App.PerfLog.Mark();
                foreach (var (_, k, box) in byZ) { _seen.Add(hosts[k].O); PlaceCr(hosts[k], box, order++); }
                SquishSquad.App.PerfLog.Add("yard: creatures placed", pp);
            }
            SquishSquad.App.PerfLog.Add("yard: layers + creatures", p2);
            _sprites?.EndFrame();
            // (2026-12-20) Slide & Splash's white flash between its scenes waits for the new one's pictures
            if (_game == "slide" && _sprites != null && _busyTold != _sprites.Waiting) { _busyTold = _sprites.Waiting; YardJs.Busy(_sprites.Waiting); }
            // the layers gone (Hoop Shot's old court once the walk is over): their pieces with them
            if (_layerId.Count > _layerSeen.Count)
            {
                _layerGone.Clear();
                foreach (var kv in _layerId) if (!_layerSeen.Contains(kv.Value)) _layerGone.Add(kv.Key);
                foreach (var o in _layerGone) { DropLayer(_layerId[o]); _layerId.Remove(o); }
            }
            _layerSeen.Clear();
            _gone.Clear();
            foreach (var key in _crs.Keys) if (!_seen.Contains(key)) _gone.Add(key);
            foreach (var key in _gone) { if (_crs[key].Root != null) Destroy(_crs[key].Root); _crs.Remove(key); }
        }

        // a <defs> child's own defs (its inside): taken again only when its markup changed from the one seen at its place
        // last frame
        void AddDefs(string markup)
        {
            int at = _defsNow.Count;
            if (at < _defsSeen.Count && _defsSeen[at].markup != null && string.Equals(_defsSeen[at].markup, markup, StringComparison.Ordinal)) { _defsNow.Add((markup, _defsSeen[at].inner)); return; }
            var sb = new System.Text.StringBuilder();
            int from = 0;
            while (Next(markup, ref from, out int a, out int n)) sb.Append(markup, a, n);
            _defsNow.Add((markup, sb.ToString()));
        }

        // (round 6, 2026-12-19) each <defs>...</defs> inside a whole layer's markup, as Defs' regex found them (every yard game,
        // every frame: IL2CPP's regex), and the string seen at its place last frame kept when the text is the same, so the
        // joined defs stay the same string (YardDefs and YardSprites see them unchanged by reference)
        void DefsIn(string markup, string tag)
        {
            int from = 0;
            while (Next(markup, ref from, out int a, out int n))
            {
                int at = _defsNow.Count;
                string was = at < _defsSeen.Count ? _defsSeen[at].inner : null;
                _defsNow.Add((tag, was != null && was.Length == n && string.CompareOrdinal(markup, a, was, 0, n) == 0 ? was : markup.Substring(a, n)));
            }
        }
        // the next "<defs>(.*?)</defs>" from `from`: its inside's start and length
        static bool Next(string s, ref int from, out int a, out int n)
        {
            a = n = 0;
            int o = s.IndexOf("<defs>", from, StringComparison.Ordinal); if (o < 0) return false;
            int c = s.IndexOf("</defs>", o + 6, StringComparison.Ordinal); if (c < 0) return false;
            a = o + 6; n = c - a; from = c + 7;
            return true;
        }

        static readonly System.Text.RegularExpressions.Regex Grain = new System.Text.RegularExpressions.Regex("href=\"shim-canvas:");
        static string Head(string key) { int i = key.IndexOf('|'); return i < 0 ? key : key.Substring(0, i); }
        static string Inner(string svg) { int a = svg.IndexOf('>') + 1, b = svg.LastIndexOf("</svg>", StringComparison.Ordinal); return a > 0 && b > a ? svg.Substring(a, b - a) : ""; }
        // a stage layer as a piece: 780 x 360 stage units over the frame, cut to its rounded corners
        string StageSvg(string defs, string inner)
        {
            var g = _gm.G;
            return $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{UiSvg.F(780 * g.Su * g.K)}\" height=\"{UiSvg.F(360 * g.Su * g.K)}\" viewBox=\"0 0 780 360\" preserveAspectRatio=\"none\" overflow=\"visible\"><defs>{defs}{_gm.ClipPath("ygFrameClip")}</defs><g clip-path=\"url(#ygFrameClip)\">{inner}</g></svg>";
        }

        // ---- a layer in runs (2026-11-28): a yard game redrew a whole layer every frame for what moved in it (Slide &
        // Splash: 2 of its 1,841 tags, the sled and its shadow; Penalty Kick: a shadow; Hoop Shot: the ball), each time a
        // whole-stage 4x vector render (Slide: ~960 fills, 73-90 ms of the A15's GPU a frame: 11 fps). Its top-level children
        // in order, cut into runs of still ones and moving ones (changed in the last Settle frames), each run a piece of
        // its own over the stage cut to what it draws (UiPiece.Crop), in the layer's order: the still runs are drawn once,
        // a moving run only where its content is. A new list of children (one added, one gone): the whole layer one
        // piece until it settles. PerfLab yardruns=0: one piece a layer, as before.
        // (2026-11-29) a run's piece follows its children, not its place in the list: the pieces were named by position
        // (layer i, run j), so a run starting or stopping (a throw) moved every later, unchanged run onto its neighbour's
        // piece and redrew it. Now a run keeps the piece that showed the same children last frame (unchanged: its markup as
        // it was, not built again); the others take the pieces left over (a new one past them): as many pieces as before.
        // (2026-11-30) the children are followed as elements, not as places in the list, and a cut between two runs stays
        // where it was made (the runs at most MaxRuns: past that the two smallest still neighbours join): a child coming or
        // going (a stone thrown, a puff of chalk) made the whole layer one piece, drawn again, and the runs' joining again as
        // they settled drew them once more: Hopscotch's court (407 fills, 2280 x 1059), ~115 ms of the A15's GPU each time.
        sealed class Runs { public string[] Prev; public object[] Ids; public int[] Changed; public bool[] Now; public readonly List<RunPiece> Pieces = new List<RunPiece>(); public readonly HashSet<object> Cuts = new HashSet<object>(); public readonly List<RunPiece> Shown = new List<RunPiece>(); public int Waited, Next; public readonly Dictionary<object, int> At = new Dictionary<object, int>(); }
        sealed class RunPiece { public string Id, Markup; public object First, Last; public int N, Frame = -1, Was = -1; public bool Wait, Wide; }
        readonly Dictionary<int, Runs> _runs = new Dictionary<int, Runs>();
        const int Settle = 45, MaxRuns = 9;
        static void Keep<T>(ref T[] into, T[] from) { if (into == null || into.Length != from.Length) into = new T[from.Length]; Array.Copy(from, into, from.Length); }
        readonly List<(int a, int b, bool moving)> _runList = new List<(int, int, bool)>();
        readonly List<RunPiece> _runPiece = new List<RunPiece>();
        void LayerRuns(int i, string[] kids, object[] ids, string defs, ref int order, YardGeom g, LayerStyle fx)
        {
            int now = Time.frameCount, n = kids.Length;
            if (!_runs.TryGetValue(i, out var r)) _runs[i] = r = new Runs();
            if (n == 0) { Keep(ref r.Prev, kids); Keep(ref r.Ids, ids); r.Changed = Array.Empty<int>(); return; }
            if (r.Now == null || r.Now.Length < n) r.Now = new bool[n];
            var changed = r.Now; Array.Clear(changed, 0, n);
            bool same = r.Ids != null && r.Ids.Length == n;
            for (int k = 0; same && k < n; k++) same = ReferenceEquals(ids[k], r.Ids[k]);
            if (same)
            {
                for (int k = 0; k < n; k++) if (!string.Equals(kids[k], r.Prev[k], StringComparison.Ordinal)) { r.Changed[k] = now; changed[k] = true; }
            }
            else
            {
                // (each child where it was before; one that wasn't there: new now, but for the layer's first ones)
                bool first = r.Ids == null || r.Ids.Length == 0;
                r.At.Clear(); if (!first) for (int k = 0; k < r.Ids.Length; k++) r.At[r.Ids[k]] = k;
                var ch = new int[n];
                for (int k = 0; k < n; k++)
                {
                    if (r.At.TryGetValue(ids[k], out int w)) { ch[k] = r.Changed[w]; if (!string.Equals(kids[k], r.Prev[w], StringComparison.Ordinal)) { ch[k] = now; changed[k] = true; } }
                    else { ch[k] = first ? int.MinValue / 2 : now; changed[k] = true; }
                }
                r.Changed = ch;
                r.At.Clear();
                if (r.Cuts.Count > 0) { var here = new HashSet<object>(ids); r.Cuts.RemoveWhere(x => !here.Contains(x)); }
            }
            Keep(ref r.Prev, kids); Keep(ref r.Ids, ids);   // (copies: kids and ids are the caller's, read into again next frame)
            // the runs: consecutive children all moving or all still, cut where they were cut before
            var runs = _runList; runs.Clear();
            for (int k = 0; k < n; k++)
            {
                bool mv = now - r.Changed[k] < Settle;
                var last = runs.Count > 0 ? runs[runs.Count - 1] : default;
                if (runs.Count > 0 && last.moving == mv && (mv || !r.Cuts.Contains(ids[k]))) runs[runs.Count - 1] = (last.a, k, mv);
                else { runs.Add((k, k, mv)); if (k > 0) r.Cuts.Add(ids[k]); }
            }
            while (runs.Count > MaxRuns)
            {
                // (too many: the two neighbours that draw least, still ones first, are one)
                int at = -1; long best = long.MaxValue;
                for (int pass = 0; pass < 2 && at < 0; pass++)
                    for (int j = 0; j + 1 < runs.Count; j++)
                    {
                        if (pass == 0 && (runs[j].moving || runs[j + 1].moving)) continue;
                        long len = 0; for (int k = runs[j].a; k <= runs[j + 1].b; k++) len += kids[k].Length;
                        if (len < best) { best = len; at = j; }
                    }
                r.Cuts.Remove(ids[runs[at + 1].a]);
                runs[at] = (runs[at].a, runs[at + 1].b, runs[at].moving || runs[at + 1].moving);
                runs.RemoveAt(at + 1);
            }
            // each run's piece: the one that had its children, else one left over
            _runPiece.Clear();
            foreach (var (a, b, _) in runs)
            {
                RunPiece got = null;
                foreach (var q in r.Pieces) if (q.Frame != now && q.N == b - a + 1 && ReferenceEquals(q.First, ids[a]) && ReferenceEquals(q.Last, ids[b])) { got = q; break; }
                if (got != null) { got.Was = got.Frame; got.Frame = now; }
                _runPiece.Add(got);
            }
            for (int j = 0; j < runs.Count; j++)
            {
                if (_runPiece[j] != null) continue;
                var got = FreePiece(r, i, now, ids[runs[j].a], ids[runs[j].b]);
                got.Was = got.Frame; got.Frame = now; got.N = -2;   // (its children change: built below)
                _runPiece[j] = got;
            }
            float W = (float)(780 * g.Su * g.K), H = (float)(360 * g.Su * g.K);
            bool soon = !_hold && SquishSquad.App.PerfLab.StagedOpen, waits = false;
            for (int j = 0; j < runs.Count; j++)
            {
                var (a, b, mov) = runs[j];
                var q = _runPiece[j];
                // (behind the sheet: what changes is drawn once, then again when it's seen)
                if (_hold && mov && q.Markup != null && q.N == b - a + 1) continue;
                // (the same children as last frame and none changed: its markup as it was)
                string markup = null;
                if (q.N == b - a + 1 && ReferenceEquals(q.First, ids[a]) && ReferenceEquals(q.Last, ids[b]) && q.Was == now - 1 && q.Markup != null)
                {
                    bool any = false; for (int k = a; k <= b; k++) any |= changed[k];
                    if (!any) markup = q.Markup;
                }
                if (markup == null) { var sb = new System.Text.StringBuilder(); for (int k = a; k <= b; k++) sb.Append(kids[k]); markup = sb.ToString(); }
                if ((!ReferenceEquals(q.Markup, markup) && q.Markup != markup) || q.Wide != fx.Wide)
                {
                    bool big = soon && markup.Length >= BigRun;
                    if (big && r.Shown.Contains(q))
                    {
                        // (it shows what the layer was: another piece for what it is)
                        q.N = -2;
                        q = FreePiece(r, i, now, null, null); q.Was = q.Frame; q.Frame = now; _runPiece[j] = q;
                    }
                    var p = P(q.Id, 0);
                    p.Crop = true;
                    if (big)
                    {
                        (_liveStage ??= new PieceStage()).Put1(p, LayerSvg(DefsFor(defs, markup), markup, fx.Wide), W, fx.Wide ? H / 2 : H, 2);
                        q.Markup = markup; q.Wait = true; q.Wide = fx.Wide; _drewTotal++;
                    }
                    else
                    {
                        bool held = _pending; _pending = false;
                        Draw(p, LayerSvg(DefsFor(defs, markup), markup, fx.Wide), W, fx.Wide ? H / 2 : H, 2);
                        if (!_pending) q.Markup = markup; else q.Markup = null;   // (held back: its turn comes)
                        q.Wide = fx.Wide;
                        _pending |= held;
                        q.Wait = false;
                    }
                }
                q.First = ids[a]; q.Last = ids[b]; q.N = b - a + 1;
                if (q.Wait)
                {
                    if (_p.TryGetValue(q.Id, out var wp) && wp.Busy)
                    {
                        if (r.Waited < 60) waits = true; else { wp.Finish(); q.Wait = false; }
                    }
                    else q.Wait = false;
                }
            }
            // what's shown: the runs as they are, once all of them are drawn
            if (!waits) { r.Shown.Clear(); r.Shown.AddRange(_runPiece); r.Waited = 0; }
            else { r.Waited++; foreach (var q in _runPiece) if (!r.Shown.Contains(q)) _used.Remove(q.Id); }
            foreach (var q in r.Shown)
            {
                var p = P(q.Id, order++);
                p.Crop = true;
                LayerPlace(p, fx, q.Wide, g);
            }
            // (a piece no run has used for a while: gone, each holds a picture up to the frame's size)
            if (now % 60 == i % 60)
                for (int j = r.Pieces.Count - 1; j >= 0; j--)
                {
                    var q = r.Pieces[j];
                    if (now - q.Frame <= 90 || r.Shown.Contains(q)) continue;
                    if (_p.TryGetValue(q.Id, out var dp)) { _p.Remove(q.Id); if (dp != null) Destroy(dp.gameObject); }
                    r.Pieces.RemoveAt(j);
                }
        }
        // (2026-11-30) a big run drawn while the game is played is drawn in tiles over some frames on a piece of its own, the layer
        // as it was shown till all of it is there (a few frames): Hopscotch's first runs were one frame of ~300 ms of GPU.
        const int BigRun = 6000;   // chars
        const double LiveWork = 1200000;   // (a tile at least, beside the game's own drawing)
        PieceStage _liveStage;
        RunPiece FreePiece(Runs r, int i, int now, object first, object last)
        {
            RunPiece got = null;
            // (one whose first or last child is still this run's: it's drawn again, but near what it was)
            if (first != null) foreach (var q in r.Pieces) if (q.Frame != now && !r.Shown.Contains(q) && (ReferenceEquals(q.First, first) || ReferenceEquals(q.Last, last))) { got = q; break; }
            if (got == null) foreach (var q in r.Pieces) if (q.Frame != now && !r.Shown.Contains(q)) { got = q; break; }
            // (what's shown is taken while its run is gone and nothing waits: redrawn at once, as before)
            if (got == null && r.Waited == 0 && r.Pieces.Count > 2 * MaxRuns) foreach (var q in r.Pieces) if (q.Frame != now) { got = q; break; }
            if (got == null) { got = new RunPiece { Id = "layer" + i + "." + r.Next++ }; r.Pieces.Add(got); }
            return got;
        }

        // ---- a layer's own place and fade (2026-12-07): Hoop Shot v4 walks to a new spot with two courts on the stage,
        // the old one sliding off and fading out as the new one slides in (the CSS transform and opacity on each court's
        // <svg>: translateX %, scale about its origin; yard-host.js layer). Its court is drawn half its width past each
        // side for this (yg-hoop.js drawCourt XM), so while a layer is moved it is drawn that wide, at half the px (the
        // same px as the stage: it fades as it goes), and cut to the frame on screen; once it stops, at the stage's size
        // again. A layer is named by its element, not its place in the stage's list: the new court put in before the
        // others, or the old one taken out, no longer moves every later layer onto its neighbour's pieces (each drawn
        // again); a layer gone takes its pieces with it. ----
        struct LayerStyle { public bool On, Wide; public Affine M; public float A; }
        sealed class RefEq : IEqualityComparer<object> { public new bool Equals(object a, object b) => ReferenceEquals(a, b); public int GetHashCode(object o) => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(o); }
        readonly Dictionary<object, int> _layerId = new Dictionary<object, int>(new RefEq());
        readonly HashSet<int> _layerSeen = new HashSet<int>();
        readonly List<object> _layerGone = new List<object>();
        readonly HashSet<string> _wide = new HashSet<string>();
        int _layerNext;
        int LayerId(V el)
        {
            if (!_layerId.TryGetValue(el.O, out var id)) _layerId[el.O] = id = _layerNext++;
            _layerSeen.Add(id); return id;
        }
        LayerStyle LayerFx(V el, YardGeom g)
        {
            var s = YardJs.Layer(el); if (s == null) return default;
            double W = 780 * g.Su * g.K, H = 360 * g.Su * g.K, ox = W * s[3] / 100, oy = H * s[4] / 100;
            bool wide = s[0] != 0 || s[1] != 0 || s[2] != 1;
            var m = Affine.Translate(ox + W * s[0] / 100, oy + H * s[1] / 100) * Affine.ScaleBy(s[2], s[2]) * Affine.Translate(-ox, -oy);
            return new LayerStyle { On = true, Wide = wide, M = m, A = (float)s[5] };
        }
        // a whole layer's picture, at the stage's size or (moved) drawn wide
        void LayerDraw(UiPiece p, string id, string markup, string defs, LayerStyle fx, YardGeom g)
        {
            float W = (float)(780 * g.Su * g.K), H = (float)(360 * g.Su * g.K);
            if (fx.Wide) _wide.Add(id); else _wide.Remove(id);
            Draw(p, LayerSvg(DefsFor(defs, markup), markup, fx.Wide), W, fx.Wide ? H / 2 : H, 2);
        }
        string LayerSvg(string defs, string markup, bool wide) => wide ? StageSvgWide(defs, markup) : StageSvg(defs, markup);
        // a layer's piece placed: over the frame, moved and faded as its style says; a picture drawn wide (its own px:
        // -390..1170 stage units across at half size) cut to the frame on screen
        void LayerPlace(UiPiece p, LayerStyle fx, bool wide, YardGeom g)
        {
            float W = (float)(780 * g.Su * g.K);
            var at = g.Over;
            if (fx.On) { at = at * fx.M; p.Opacity = fx.A; }
            if (wide) at = at * Affine.Translate(-W / 2, 0) * Affine.ScaleBy(2, 2);
            p.Transform = at;
            if (fx.Wide || wide) { var (clip, r) = FrameClip(g); p.ClipRect = clip; p.ClipRadius = r; }
            else p.ClipRadius = -1;
        }
        string StageSvgWide(string defs, string inner)
        {
            var g = _gm.G;
            return $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{UiSvg.F(780 * g.Su * g.K)}\" height=\"{UiSvg.F(180 * g.Su * g.K)}\" viewBox=\"-390 0 1560 360\" preserveAspectRatio=\"none\"><defs>{defs}</defs>{inner}</svg>";
        }

        // ---- a layer whose whole picture changes every frame (2026-12-07, class yg-cam): Hoop Shot v5's walk to a new spot, its
        // yard drawn again from the camera every frame as it comes round (the user: 'the map just fades away ... it needs to be
        // seamless like a movie scene'). Its runs would all be new each frame, each a big run waiting its turn on the live
        // stage (dropped and begun again each frame: never shown), so it's one piece of its own ("cam" + layer), given the
        // frame's markup each frame (Draw: made on another thread, drawn at DrawLater) at half the px (PerfLab camlite=0:
        // the stage's), and the game draws its lighter yard meanwhile (YardJs.CamLite). The runs it had (the spot it left)
        // go when it starts. When it stops, the layer is drawn as before (its runs, a big one in tiles over some frames):
        // till they're all there the camera's last picture stays, then it fades out over them in CamFade frames. ----
        readonly HashSet<int> _camNow = new HashSet<int>();
        readonly Dictionary<int, int> _camFade = new Dictionary<int, int>();
        readonly Dictionary<int, float> _camK = new Dictionary<int, float>();   // (the px its picture was drawn at: 0.5, or 1)
        const int CamFade = 8;
        void CamLayer(int lid, string inner, string defs, ref int order, YardGeom g, LayerStyle fx)
        {
            if (_runs.TryGetValue(lid, out var r)) { foreach (var q in r.Pieces) DropPiece(q.Id); _runs.Remove(lid); }
            _layerMarkup.Remove("layer" + lid);
            _camFade.Remove(lid);
            float W = (float)(780 * g.Su * g.K), H = (float)(360 * g.Su * g.K), k = SquishSquad.App.PerfLab.CamLite ? 0.5f : 1f;
            var p = P("cam" + lid, order++);
            _camK[lid] = k;
            Draw(p, CamSvg(DefsFor(defs, inner), inner, k), W * k, H * k, 2);
            CamPlace(p, fx, k, g);
        }
        // (after the walk: the camera's last picture over the layer till the layer's own pieces are drawn, then fading out)
        void CamAfter(int lid, ref int order, YardGeom g, LayerStyle fx)
        {
            if (!_camK.TryGetValue(lid, out var k)) return;   // (no camera picture: most layers, every frame - nothing made)
            string id = "cam" + lid;
            if (!_p.ContainsKey(id)) { _camK.Remove(lid); return; }
            bool drawn = !_runs.TryGetValue(lid, out var r) || r.Shown.Count > 0;
            int n = 0;
            if (drawn) { _camFade.TryGetValue(lid, out n); _camFade[lid] = ++n; }
            if (n > CamFade) { DropPiece(id); _camFade.Remove(lid); _camK.Remove(lid); return; }
            var p = P(id, order++);
            CamPlace(p, fx, k, g);
            p.Opacity *= 1f - (float)n / (CamFade + 1);
        }
        string CamSvg(string defs, string inner, float k)
        {
            var g = _gm.G;
            return $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{UiSvg.F(780 * g.Su * g.K * k)}\" height=\"{UiSvg.F(360 * g.Su * g.K * k)}\" viewBox=\"0 0 780 360\" preserveAspectRatio=\"none\" overflow=\"visible\"><defs>{defs}{_gm.ClipPath("ygFrameClip")}</defs><g clip-path=\"url(#ygFrameClip)\">{inner}</g></svg>";
        }
        void CamPlace(UiPiece p, LayerStyle fx, float k, YardGeom g)
        {
            var at = g.Over;
            if (fx.On) { at = at * fx.M; p.Opacity = fx.A; }
            if (k != 1f) at = at * Affine.ScaleBy(1 / k, 1 / k);
            p.Transform = at;
            p.ClipRadius = -1;
        }

        void DropLayer(int lid)
        {
            if (_runs.TryGetValue(lid, out var r)) { foreach (var q in r.Pieces) DropPiece(q.Id); _runs.Remove(lid); }
            DropPiece("layer" + lid); _layerMarkup.Remove("layer" + lid);
            DropPiece("cam" + lid); _camFade.Remove(lid); _camK.Remove(lid);
        }
        void DropPiece(string id) { if (_p.TryGetValue(id, out var p)) { if (p != null) Destroy(p.gameObject); _p.Remove(id); } _wide.Remove(id); }
        // the frame (the stage's 780 x 360, its corners YardGeom.Round page px round) in world px, and its corners' radius
        (Vector4 clip, float r) FrameClip(YardGeom g)
        {
            double suk = 780 * g.Su * g.K / 780;
            var layer = g.Over;
            float k = UiPiece.PxPerDp;
            Vector3 Wp(Vec2 p) => _root.TransformPoint(new Vector3((float)p.X * k, -(float)p.Y * k, 0));
            var a = Wp(layer.Apply(new Vec2(0, 0))); var b = Wp(layer.Apply(new Vec2(780 * suk, 360 * suk)));
            var r = Wp(layer.Apply(new Vec2(YardGeom.Round / g.Su * suk, 0)));
            return (new Vector4(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y)), Mathf.Abs(r.x - a.x));
        }

        // ---- a layer as pictures that move (YardSprites, 2026-11-28): Slide & Splash's world under its camera, Bounce Up's
        // clouds and stars; each picture cut to the frame's rounded corners on screen ----
        YardSprites _sprites;
        void SpriteLayer(int i, List<V> kids, string defs, ref int order, YardGeom g)
        {
            _sprites ??= new YardSprites(_root);
            _sprites.Scrolls = _game == "slide"; _sprites.Smalls = _game == "tramp";
            double suk = 780 * g.Su * g.K / 780;
            var layer = g.Over;
            var (clip, r) = FrameClip(g);
            _sprites.Layer(i, kids, defs, DefsFor, ref order, layer, suk, clip, r);
        }

        readonly SquishSquad.Games.Yard.YardDefs _defsCut = new SquishSquad.Games.Yard.YardDefs();
        string DefsFor(string defs, string markup) => _defsCut.For(defs, markup);

        // a creature the game mounted: its host's box (% of the stage), its turn about (ox, oy) % of its box, drawn by
        // CreatureView from its rig's own tree on the stand-in
        void PlaceCr(V host, double[] b, int order)
        {
            var g = _gm.G;
            double unitPx = g.Su * g.K * pk;
            double S = 780 * b[2] / 100, L = 780 * b[0] / 100, T = 360 * b[1] / 100, px = L + b[5] / 100 * S, py = T + b[6] / 100 * S;
            if (!_crs.TryGetValue(host.O, out var o))
            {
                o = new Cr { S0 = Math.Max(10, S) };
                o.Root = new GameObject("yard creature"); o.Root.transform.SetParent(_root, false);
                o.Inner = new GameObject("inner"); o.Inner.transform.SetParent(o.Root.transform, false);
                float s = (float)(o.S0 * unitPx);
                o.Rig = new HostRig(host);
                o.V = CreatureView.Create(o.Inner.transform, o.Rig, new Rect(0, 0, s, s), order);
                _crs[host.O] = o;
            }
            bool show = b[8] == 0 && b[9] == 0 && S > 0;
            if (show && !o.Root.activeSelf) o.Rig.Unread();   // (shown again: read afresh)
            o.Root.SetActive(show); if (!show) return;
            var at = g.Stage.Apply(new Vec2(px, py));
            o.Root.transform.localPosition = new Vector3((float)(at.X * pk), (float)-(at.Y * pk), 0);
            o.Root.transform.localRotation = Quaternion.Euler(0, 0, (float)-b[4]);
            float k = (float)(S / o.S0); o.Root.transform.localScale = new Vector3(k, k, 1);
            o.Inner.transform.localPosition = new Vector3((float)((L - px) / k * unitPx), (float)(-(T - py) / k * unitPx), 0);
            o.V.Order = order;
        }

        // ---------- the loading cover (2026-12-09, the user's request): the launch's loading screen over every move
        // into a game (a card on the page, PLAY on the intro's poster, the results' Play again), until the game under it
        // is really ready: its world's pictures all drawn, and its clock held until then (play begins as the cover
        // fades, not under it). The tap on Slide & Splash's PLAY froze ~1 s on the whole sled run drawn at once, its
        // first moments half-drawn. Driven by that drawing, not a timer: a squishy pops per 10 % on its own ramp, and
        // once the drawing has settled (a few frames with next to no new picture) and it's been up a moment, it fades
        // away. The 6 s cap is the backstop (a world that never stops redrawing still opens, its later draws landing
        // under the fade). Its frames are the launch screen's, preloaded as the page opens (StartHere).
        // (On develop the game opens on the rig's thread and is drawn behind the page and the sheet, staged, a few pictures
        // a frame: the cover is up over all of that from the card's tap, the opening waiting for its fade-in (OpenGame),
        // and it's ready once the sheet is up (StepDone: _ticked), the stages' pictures are all drawn and the drawing has
        // settled. Its own pieces are never staged: a PieceStage on the yard's root would hold them back too.)
        SquishSquad.App.ScreenHost _loadHost;
        SquishSquad.Ui.Screens.LaunchLoading _load;
        bool _loadOn, _loadLeaving, _ticked;
        double _loadMs, _shown;
        int _drewTotal, _lastDraws, _armDraws, _calm;
        const double CoverMinMs = 700, CoverMaxMs = 6000, CoverRampMs = 1500;

        void ArmCover()
        {
            // a new run of it each time (its pops are scheduled from its own clock); the host and its drawn pieces (the
            // background, the name: Keep) stay, so a second showing draws nothing again
            _load = new SquishSquad.Ui.Screens.LaunchLoading(_w / pk, _h / pk, UnityEngine.Random.Range(0, SquishSquad.Ui.Screens.LoadingTips.Launch.Length));
            _loadOn = true; _loadLeaving = false; _ticked = false; _loadMs = 0; _shown = 0;
            _armDraws = _lastDraws = _drewTotal + (_sprites != null ? _sprites.Drew : 0);
            _calm = 0;
            if (_loadHost == null) _loadHost = new SquishSquad.App.ScreenHost(_root, "yard loading") { BaseOrder = 30000, NeverStaged = true };   // (over the HUD's O + 1000 + n)
            _loadHost.Shown = true;
        }

        void DriveCover()
        {
            if (!_loadOn) return;
            double ms = _loadMs += Time.unscaledDeltaTime * 1000;
            int draws = _drewTotal + (_sprites != null ? _sprites.Drew : 0);
            // calm: a couple of small redraws a frame still count (an animated detail settling); in the play the
            // realm's clock is held while the cover is up, so the drawn world is still and this always comes
            _calm = draws - _lastDraws <= 2 ? _calm + 1 : 0;
            _lastDraws = draws;
            // ready: the game has run under it, it drew something and has been still a few frames (or nothing was going
            // to be drawn: the poster's alone, drawn on its first frame), and it's been seen a moment; the cap is the backstop
            // (and nothing still waiting its turn on a stage: the live runs', the poster's)
            bool staged = (_liveStage != null && !_liveStage.Done) || (_posterStage != null && !_posterStage.Done);
            bool settling = !_ticked || staged ? false : draws != _armDraws ? _calm >= 5 : ms > 900;
            bool ready = (ms >= CoverMinMs && settling) || ms >= CoverMaxMs;
            if (ready) _shown = 1;   // (the rest of the squad pops as it fades)
            else _shown = Math.Max(_shown, Math.Min(0.95, ms / CoverRampMs));
            if (!_loadLeaving) _load.Progress(_shown, ms);   // (scheduled once it's going: the last pops come during the fade, not after)
            if (ready) { _loadLeaving = true; _load.LeaveAt(ms); }   // (fading: the game's touches and its clock go again under it)
            // the realm's clock held while the cover hides the play: the world pre-draws under it, still, and play
            // begins as it fades; the intro and the results run on (the poster's rig poses, the card's buttons live)
            NativeRig.ClockHeld = _game != null && !_loadLeaving && _lastPhase == "play";
            _loadHost.Show(_load.Pieces(ms));
            if (ready && _load.Over(ms)) { _loadOn = false; _load = null; _loadHost.Shown = false; }
        }

        void ClearCover()
        {
            _loadOn = false; _load = null;
            NativeRig.ClockHeld = false;
            if (_loadHost != null) _loadHost.Shown = false;
        }

        // ---------- the loop ----------
        // (the time it takes, in the [Perf] log: App/PerfLog)
        void Update()
        {
            long perf = SquishSquad.App.PerfLog.Mark();
            try { UpdateHere(); DriveCover(); } finally { SquishSquad.App.PerfLog.Add("yard game update", perf); }
        }
        void UpdateHere()
        {
            if (_root == null) return;
            double now = Now;
            if (_game == null) _used.Clear();
            if (_chars != null) { HideUnused(); TickCharacters(now); return; }
            if (_leaving)
            {
                if (!PageOpens(now)) return;   // (the game's last picture stays up meanwhile)
                _leaving = false;
                EndGame();
            }
            if (Input.GetKeyDown(KeyCode.Escape) && _opening == null && _gm != null && _gm.Picking) { Sfx("tap"); _gm.Pick(false, Now); ShowHowTo(); return; }   // (the choosing screen: back to the how-to)
            if (Input.GetKeyDown(KeyCode.Escape) && _opening == null) { if (_game != null) { Sfx("tap"); LeaveGame(); return; } else { Exit(); return; } }
            if (_game == null)
            {
                if (!PageOpens(now)) return;
                // (the card's game: once the loading cover is opaque over the page, and a poster being made on the rig's
                //  thread is done, not waited for here)
                if (_playWant != null && !RigThread.Busy && !(_loadOn && _loadMs < SquishSquad.Ui.Screens.LaunchLoading.FadeInMs)) OpenGame(_playWant);
                if (_opening == null) PageInput(now); else Opening();
                if (_game == null) { HideUnused(); DrawPage(now); return; }
            }
            else if (!_staged) GameInput();
            // the one clock (the game's loop and its creatures), then what it says: once the step running now is done
            // (2026-11-30: NativeRig.AfterStep, at LateUpdate's start; it was asked here, so every frame waited for the step)
            if (!NativeRig.Tick()) { EndGame(); OpenPage(); return; }
            NativeRig.AfterStep(_stepDone ??= StepDone);
        }
        // the sheet drawn behind the games' page, then shown in its place
        void Stage(double now)
        {
            // (the first read of the game's state, the first HUD made: ~40 ms each, a frame each)
            if (_stagedFrames < 2 && _pstage != null)
            {
                var u = YardJs.Ui();
                if (_stagedFrames++ == 1) foreach (var _ in _gm.Draw(u, now)) { }
                DrawPage(now);
                return;
            }
            _hold = true; _pending = false;
            try { DrawGame(now); } finally { _hold = false; }
            if (_pstage != null && !_pstage.Step()) _pending = true;
            if (++_stagedFrames > 150) _pending = false;   // (never kept waiting)
            if (_pending) { DrawPage(now); return; }
            _staged = false;
            ClosePage();
            DrawGame(now);
            HideUnused();
        }
        Action _stepDone;
        void StepDone()
        {
            if (_root == null || _game == null) return;
            long perf = SquishSquad.App.PerfLog.Mark();
            try
            {
                double now = Now;
                _used.Clear();
                _heldDraws = 0;
                if (_staged) { Stage(now); return; }
                long pc = SquishSquad.App.PerfLog.Mark();
                foreach (var s in YardJs.Sfx()) Sfx(s);
                if (_leaving) return;
                if (YardJs.Closed)
                {
                    if (SquishSquad.App.PerfLab.StagedOpen) { LeaveGame(); return; }
                    EndGame(); OpenPage(); HideUnused(); DrawPage(now); return;
                }
                // (measuring only, PerfLab slidekmh: Slide & Splash's ride held at a set speed, between steps)
                if (SquishSquad.App.PerfLab.SlideKmh > 0 && _game == "slide") YardJs.HoldSpeed(SquishSquad.App.PerfLab.SlideKmh);
                if (SquishSquad.App.PerfLab.SlideBot > 0 && _game == "slide" && Time.frameCount % 30 == 0) YardJs.Bot(SquishSquad.App.PerfLab.SlideBot);
                if (SquishSquad.App.PerfLab.SlidePace > 0 && _game == "slide" && Time.frameCount % 30 == 0) YardJs.Pace(SquishSquad.App.PerfLab.SlidePace);
                SquishSquad.App.PerfLog.Add("yard: sfx, closed", pc);
                // (2026-11-30: what's read of the realm first; its pictures are drawn after the next step is posted, LateUpdate)
                UiPiece.BeginLater();
                try { DrawGame(now); } finally { UiPiece.EndLater(); }
                HideUnused();
                _ticked = true;   // (the game drawn on screen, not behind the page: the loading cover may settle now)
            }
            finally { SquishSquad.App.PerfLog.Add("yard game update", perf); }
        }
        internal void DrawLater()
        {
            long perf = SquishSquad.App.PerfLog.Mark();
            UiPiece.FlushLater();
            long pl = SquishSquad.App.PerfLog.Mark();
            if (_game != null) _liveStage?.Step(3, LiveWork);
            SquishSquad.App.PerfLog.Add("yard: big run's tiles", pl);
            SquishSquad.App.PerfLog.Add("yard: pictures", perf);
        }
        // the game's touches reach it before its next step, in order
        void Tell(Action a) => NativeRig.AfterStep(() => { if (_game != null && !_leaving) a(); });
        void Exit() { OnExit?.Invoke(); Destroy(gameObject); }

        // ---------- the game's touches ----------
        // a press on one of Unity's controls (the back orbs, PLAY, the options, the results' buttons, a game's own
        // button) or on the game itself (its input layer, in stage units)
        bool _down; string _press; Vector2 _downAt; double _lx, _ly; bool _moved;
        string Held()
        {
            if (!_down || _press == null || _press == "game") return null;
            if (_press.StartsWith("btn:", StringComparison.Ordinal) || _press.StartsWith("pad:", StringComparison.Ordinal)) return _press;   // (a game's own button fired on the press: held while the finger stays)
            return !_moved && _gm.Hit(_lx, _ly) == _press ? _press : null;
        }
        void GameInput()
        {
            if (_loadOn && !_loadLeaving) return;   // (the loading cover is up: the game and its buttons wait for it; Escape still works)
            bool down = Input.GetMouseButtonDown(0), up = Input.GetMouseButtonUp(0), held = Input.GetMouseButton(0);
            Vector2 pos = Input.mousePosition;
            if (Input.touchCount > 0) { var t = Input.GetTouch(0); pos = t.position; down = t.phase == TouchPhase.Began; up = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled; held = !up; }
            double xdp = pos.x / pk, ydp = (_h - pos.y) / pk;
            if ((down || up || held) && HowToTouch(down, up, xdp, ydp)) return;   // (HOW TO PLAY up: it takes them all)
            var (sx, sy) = _gm.G.ToStage(xdp, ydp);
            if (down)
            {
                _down = true; _moved = false; _downAt = pos; _lx = xdp; _ly = ydp;
                _press = _gm.Hit(xdp, ydp);
                if (_press != null && _press.StartsWith("btn:")) { { int bi = int.Parse(_press.Substring(4)); Tell(() => YardJs.Press(bi)); } return; }
                if (_press != null && _press.StartsWith("pad:")) { { int pi = int.Parse(_press.Substring(4)); Tell(() => YardJs.PadPress(pi)); } return; }
                if (_press == null) { _press = "game"; Tell(() => YardJs.Pointer("pointerdown", sx, sy)); }
                return;
            }
            if (!_down) return;
            _lx = xdp; _ly = ydp;
            if ((pos - _downAt).magnitude > 10 * pk) _moved = true;
            if (held && !up) { if (_press == "game") Tell(() => YardJs.Pointer("pointermove", sx, sy)); return; }
            _down = false;
            var pr = _press; _press = null;
            if (pr == "game") { Tell(() => YardJs.Pointer("pointerup", sx, sy)); return; }
            if (pr == null || pr.StartsWith("btn:") || pr.StartsWith("pad:") || _moved || _gm.Hit(xdp, ydp) != pr) return;
            if (pr == "back") Tell(() => YardJs.Click("back"));
            else if (pr == "iback") Tell(() => YardJs.Click("iback"));
            else if (pr == "play" && YardGameModel.HasChoices(_ui) && !_gm.Picking)
            {
                // (2026-12-13) a game with styles or lengths: PLAY opens the choosing screen; its GO starts the game
                _gm.PickWhat = _game == "slide" ? "Slide" : _game == "tramp" ? "Trampoline" : "Style"; _gm.PickLen = "Run length";
                _gm.Pick(true, Now); Sfx("tap");
            }
            else if (pr == "play" || pr == "go") { Tell(() => YardJs.Click("play")); if (!_gm.Popup) ArmCover(); }
            else if (pr == "pback") { _gm.Pick(false, Now); Sfx("tap"); ShowHowTo(); }
            else if (pr.StartsWith("opt:"))
            {
                // (2026-12-13) a style the player doesn't own says what to buy instead of being picked
                int ci = int.Parse(pr.Substring(4)); var ops = _ui?.IntroSheet?.Opts;
                if (ops != null && ci < ops.Count && !string.IsNullOrEmpty(ops[ci].need)) { _gm.Note(ops[ci].need, Now); Sfx("tap"); }
                else Tell(() => YardJs.Click("opt", ci));
            }
            else if (pr.StartsWith("len:"))
            {
                // (2026-12-13) a run length: one not open says what to buy
                int li = int.Parse(pr.Substring(4)); var ls = _ui?.IntroSheet?.Lens;
                if (ls != null && li < ls.Count && !string.IsNullOrEmpty(ls[li].need)) { _gm.Note(ls[li].need, Now); Sfx("tap"); }
                else Tell(() => YardJs.PickLen(li));
            }
            else if (pr == "res:ad") WatchAd();
            else if (pr.StartsWith("res:")) { int ci = int.Parse(pr.Substring(4)); Tell(() => YardJs.Click("res", ci)); }   // (no cover here: "Yard games" would flash it over the card; a restart's arm is DrawGame's)
        }

        // ---------- the coins (the user, 2026-12-14: the yard games pay what their card says, no longer a preview) ----------
        /// <summary>Coins won: a round's on its results, and the same again for the ×2's ad.</summary>
        public Action<int> Coins;
        int _resCoins, _resBonus; bool _resDoubled;   // (the round's coins, and its combo's)
        void ResultCoins(YardUi u)
        {
            if (_lastPhase != "result")
            {
                _resCoins = YardUi.Result.CoinsOf(u.Res.Coins); _resBonus = Math.Max(0, u.ComboCoins); _resDoubled = false;
                long t0 = SquishSquad.App.PerfLog.Mark();
                if (_resCoins + _resBonus > 0) Coins?.Invoke(_resCoins + _resBonus);
                SquishSquad.App.PerfLog.Add("yard: coins paid", t0);   // (round 6: timed apart from the ad's start)
                AdHook.Ready();   // (its ad starts loading now)
            }
            // the card's coins as paid ("+12", not the page's "+12 coins (preview)"), and its ×2
            u.Res.Paid(_resCoins, _resDoubled, AdsFree || AdHook.Ready(), _resBonus);
        }
        static bool AdsFree => AdHook.AdsFree(CharactersPageLink.Get()?.Profile);
        void WatchAd()
        {
            if (_resCoins + _resBonus <= 0 || _resDoubled) return;
            if (AdsFree) Double();
            else if (AdHook.Ready()) { Sfx("tap"); AdHook.Show(Double); }
        }
        void Double()
        {
            if (_resDoubled || _ui?.Phase != "result") return;
            _resDoubled = true;
            Coins?.Invoke(_resCoins + _resBonus);
            Sfx("win");
        }

        // ---------- the page of the games ----------
        string _player; Func<string, bool> _open, _hidden; Func<string, string> _need; Func<string, IDictionary<string, string>> _styles; Func<string, IList<(string label, double len, string need)>> _lens; YardUi _ui;
        static YardPageLayout _layout;
        YardPageModel _page; CharactersPageView _pv;
        void OpenPage()
        {
            if (_page != null) return;
            if (_layout == null) { var t = Resources.Load<TextAsset>(YardPageLayout.Root + "yardpage"); if (t == null) return; _layout = JsonUtility.FromJson<YardPageLayout>(t.text); Resources.UnloadAsset(t); }
            UiFont.ReadJson ??= n => Resources.Load<TextAsset>("Fonts/" + n)?.text;
            UiFont.ParseJson ??= j => JsonUtility.FromJson<UiFontData>(j);
            _page = new YardPageModel(YardPageModel.Without(_layout, _hidden), _w, _h)
            {
                Open = id => SquishSquad.App.PerfLab.YardAll || _open == null || _open(id),   // (PerfLab yardall=1: all open, to measure)
                Best = id => _save.BestOf(id),
            };
            _page.Scroll = Math.Max(0, Math.Min(_page.ScrollMax, _pageScroll));   // (fewer cards than last time: still in the row)
            _page.PlayerName = _nameOf(PlayerKey); _page.PlayerStill = StillOf(PlayerKey);
            var low = SquishSquad.App.PerfLab.YardAll ? null : TooLow?.Invoke(PlayerKey);
            _page.LowWord = low?.word; _page.LowText = low?.text;
            _pv = new CharactersPageView(YardPageLayout.Root, _root, O)
            {
                ResolveRes = r => r.StartsWith(YardPageModel.StillRes, StringComparison.Ordinal) ? CharactersLayout.Root + r.Substring(YardPageModel.StillRes.Length) : null,
            };
        }
        static PagePic StillOf(string key)
        {
            var all = LevelPassPage.Roster?.stills;
            if (all != null) foreach (var q in all) if (q.key == key) return q.still;
            return null;
        }

        // ---------- the Characters page over the games' page (2026-12-25, the user: CHANGE goes to the menu's own page, where
        // CHOOSE changes the creature everywhere, as from the menu; its back returns here) ----------
        CharactersPage _chars; string _charsSaid; bool _charsLeft;
        void OpenCharacters(double now)
        {
            _chars = CharactersPage.Open(_root, _w, _h, (float)now, O);
            if (_chars == null) return;
            _charsLeft = false; _charsSaid = null; _chars.Say = t => _charsSaid = t;
        }
        void TickCharacters(double now)
        {
            if (!_charsLeft)
            {
                bool down = Input.GetMouseButtonDown(0), up = Input.GetMouseButtonUp(0), held = Input.GetMouseButton(0);
                Vector2 pos = Input.mousePosition;
                if (Input.touchCount > 0) { var t = Input.GetTouch(0); pos = t.position; down = t.phase == TouchPhase.Began; up = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled; held = !up; }
                if (_chars.Up) _chars.Input(down, held, up, new Vector2(pos.x, _h - pos.y), (float)now, Input.GetKeyDown(KeyCode.Escape), Input.mouseScrollDelta.y);
                if (!_chars.Closed)
                {
                    _chars.Tick((float)now);
                    if (_chars.Up && _page != null) ClosePage();   // (it's up: the games' page and its pictures go)
                    return;
                }
                _charsLeft = true; Sfx("tap");
                string key = _chars.Chosen;
                if (key != null && key != _player)
                {
                    // (a tall hero can be the menu's creature, but doesn't play here: PlayerKey's own fallback does)
                    if (!_roster.Contains(key) && SquishSquad.Screens.RosterConfig.InGames(key, true)) _roster = new List<string>(_roster) { key };
                    _player = key; Picked?.Invoke(key);
                    if (PlayerKey != key) _charsSaid = _nameOf(key) + " can't play the yard games, so " + _nameOf(PlayerKey) + " will";
                }
            }
            // (the Characters page's last picture stays up while the games' page is made again behind it)
            if (!PageOpens(now)) return;
            DropCharacters();
            if (_charsSaid != null) _page.Toast(_charsSaid, now);
            DrawPage(now);
        }
        void DropCharacters() { _chars?.Dispose(); _chars = null; }
        double _pageScroll;
        void ClosePage() { if (_page != null) _pageScroll = _page.Scroll; _page = null; _pageUp = false; _pv?.Dispose(); _pv = null; }
        void DrawPage(double now)
        {
            if (_page == null) OpenPage();
            if (_page == null) { Exit(); return; }   // (not exported: tools/unity/house/export-yardpage.mjs)
            _pv.Show(_page.Draw(now));
            WarmRest(now);
        }

        // ---- the page made ready behind what's still up (2026-11-30: the house's yard, or a game being left), then whole: its
        // pictures decoded off the main thread, its texts drawn one a frame (its posters' creatures, made here till
        // 2026-12-11, are in the poster pictures now). Its first frames
        // were 0.5 s and 0.1-0.3 s of the A15. Then the cards out of view the same way, while the page isn't being dragged.
        public Action OnUp;
        public bool Up { get; private set; }
        bool _pageUp; float _pageFrom;
        readonly List<string> _pageWant = new List<string>(); Queue<(string res, bool jpeg)> _pageRes; bool _pageRest, _pageDone;
        bool PageOpens(double now)
        {
            if (_pageUp) return true;
            if (_page == null)
            {
                OpenPage();
                if (_page == null) { Exit(); return false; }
                _pageRes = null; _pageFrom = Time.unscaledTime; _pageRest = _pageDone = false;
            }
            if (SquishSquad.App.PerfLab.StagedOpen && Time.unscaledTime - _pageFrom < 5 && !Warm(now, false)) return false;
            _pageUp = true; _pageRes = null;
            if (!Up) { Up = true; _cam.enabled = true; OnUp?.Invoke(); }
            return true;
        }
        // a frame's part of what the page shows (`all`: its cards out of view too); true: it's all there
        bool Warm(double now, bool all)
        {
            var root = _page.Draw(now, all);
            if (_pageRes == null)
            {
                var need = new List<(string res, bool jpeg)>(); CharactersPageView.Pictures(root, false, need);
                _pageRes = new Queue<(string res, bool jpeg)>(need); _pageWant.Clear();
            }
            if (_pageRes.Count > 0) { var r = _pageRes.Dequeue(); if (_pv.Ahead(r.res, r.jpeg)) _pageWant.Add(r.res); }
            bool there = _pv.TakeAhead(_pageWant, 1) && _pageRes.Count == 0;
            _pv.WarmFrame();
            there &= _pv.WarmOne(root, false);
            return there;
        }
        void WarmRest(double now)
        {
            if (_pageDone || !SquishSquad.App.PerfLab.StagedOpen || _pDown || _page.Gliding) return;
            if (Warm(now, true)) _pageDone = true;
        }
        // a game being left: the page made behind it first
        bool _leaving;
        void LeaveGame()
        {
            if (!SquishSquad.App.PerfLab.StagedOpen) { EndGame(); OpenPage(); return; }
            if (_leaving) return;
            _leaving = true;
            SyncSave();
        }

        // the page's touches: the back orb leaves, a card plays its game (a locked one says what to buy), the row drags
        bool _pDown; string _pHit; YardPageModel.Hit _pKind;
        void PageInput(double now)
        {
            if (_page == null || _loadOn) return;
            bool down = Input.GetMouseButtonDown(0), up = Input.GetMouseButtonUp(0), held = Input.GetMouseButton(0);
            Vector2 pos = Input.mousePosition;
            if (Input.touchCount > 0) { var t = Input.GetTouch(0); pos = t.position; down = t.phase == TouchPhase.Began; up = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled; held = !up; }
            double px = pos.x, py = _h - pos.y;
            float wh = Input.mouseScrollDelta.y; if (wh != 0) _page.Wheel(-wh * 100);
            if (down) { _pDown = true; _pKind = _page.HitTest(px, py, out _pHit); _page.Down(px, now); PageHeld(px, py); return; }
            if (!_pDown) return;
            if (held && !up) { _page.Move(px, now); PageHeld(px, py); return; }
            _pDown = false;
            _page.Held = YardPageModel.Hit.None; _page.HeldGame = null;
            if (_page.Up(now)) return;   // (a drag isn't a tap)
            var k = _page.HitTest(px, py, out var id);
            if (k != _pKind || id != _pHit) return;
            if (k == YardPageModel.Hit.Back) { Sfx("tap"); Exit(); return; }
            if (k == YardPageModel.Hit.Player) { Sfx("tap"); OpenCharacters(now); return; }
            if (k != YardPageModel.Hit.Card || !NAMES.ContainsKey(id)) return;
            if (!_page.Open(id)) { _page.Toast(_need?.Invoke(id) ?? NAMES[id] + " opens with the Backyard", now); return; }
            if (_page.LowWord != null) { _page.Toast(_page.LowText, now); return; }   // (too hungry, smelly or sleepy to play)
            Sfx("pop"); Play(id);
        }

        // what's held shrinks while the finger stays on it (not once the row is dragged)
        void PageHeld(double px, double py)
        {
            var on = _page.HitTest(px, py, out var id);
            bool still = _pKind != YardPageModel.Hit.None && on == _pKind && id == _pHit && !_page.Dragged;
            _page.Held = still ? on : YardPageModel.Hit.None; _page.HeldGame = still ? id : null;
        }
    }
}
