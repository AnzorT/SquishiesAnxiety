// Squishdoku in Unity, the whole screen as src/screens/SquishdokuScreen.js shows it: the hub, the level map, a Regular
// level, a Blitz run (SdScreen, no UnityEngine) shown as UiPieces, with the touches and Android's back fed to it.
// Opened like the games:
//   var s = SquishdokuScreen.Create(parent);  s.OnExit = () => ...;   (Start() runs Init; CI screenshots call
//   Init(nowMs) and Advance(nowMs) themselves; screenW / screenH in device pixels, 0: the screen's)
// The player (until Firebase): SdLevel.Profile in memory, seeded from what SquishdokuGame keeps in PlayerPrefs (the
// level reached, HEAD START) and written back as the player goes; the creatures are SquishdokuGame.Owned and BuddyKey.
// The pieces: Resources/Squishdoku (tools/unity/export-squishdoku.mjs), the creatures' cut-outs Resources/Stack/art.
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using UnityEngine;

namespace SquishSquad.Games.Squishdoku
{
    public sealed class SquishdokuScreen : MonoBehaviour, SquishSquad.Games.Shared.IStagedScreen, SquishSquad.Audio.IMenuMusicPlace
    {
        /// <summary>The menu's music plays on its hub and level map, not in a level or a Blitz run (MenuScreen.FollowMusic).</summary>
        public bool MenuMusic => _screen == null || (_screen.View != "play" && _screen.View != "blitz");
        public Action OnExit;
        /// <summary>Remove Ads (Blitz's save is free).</summary>
        public bool AdsFree;

        float _screenW, _screenH;
        bool _started;
        Ticker _tk;
        SdScreen _screen;
        readonly Dictionary<SdLayer, (UiPiece piece, int version)> _pieces = new Dictionary<SdLayer, (UiPiece, int)>();
        readonly HashSet<SdLayer> _seen = new HashSet<SdLayer>();
        readonly List<SdLayer> _gone = new List<SdLayer>();
        readonly HashSet<string> _heads = new HashSet<string>();
        // the cards' live characters (the result card's three, the fail card's sad one) and the buddy's rig, as CardPieces
        // draws them
        readonly Dictionary<SdLayer, CardPieces.ILive> _live = new Dictionary<SdLayer, CardPieces.ILive>();
        // the creatures' current stills (the board's, the buddy's): decoded once, with mipmaps, freed as Squishdoku closes
        readonly SdStillCache _stills = new SdStillCache();

        public static SquishdokuScreen Create(Transform parent, float screenW = 0, float screenH = 0)
        {
            var go = new GameObject("Squishdoku");
            go.transform.SetParent(parent, false);
            var s = go.AddComponent<SquishdokuScreen>();
            s._screenW = screenW; s._screenH = screenH;
            return s;
        }

        void Start() { using (SquishSquad.App.PerfLog.Span("open: Squishdoku hub start")) Init(Time.unscaledTimeAsDouble * 1000); }

        /// <summary>Builds the screen (the hub) with the clock at `nowMs`.</summary>
        public void Init(double nowMs)
        {
            if (_started) return;
            _started = true;
            _tk = new Ticker(nowMs);
            Ticker.Default = _tk;
            Card.LoadXml ??= name => Resources.Load<TextAsset>("Cards/" + name)?.text ?? throw new InvalidOperationException("Resources/Cards/" + name + ".xml is missing: run node tools/unity/export-cards.mjs");
            CardPieces.Init();   // (the cards' live characters: Squishdoku draws its cards itself, not through CardPieces)
            float w = (_screenW > 0 ? _screenW : Screen.width) / UiPiece.PxPerDp, h = (_screenH > 0 ? _screenH : Screen.height) / UiPiece.PxPerDp;
            SdArt.BarPx = SdScreen.PxPerDp = UiPiece.PxPerDp;   // (2026-11-29: the clocks' bars redrawn a device pixel at a time; the wood's cover)
            SeedProfile();
            var art = SdArtList.Load();
            // (src/squishdoku/roster.js rosterOf: out (config/roster), never the Masked or Elemental Heroes; else, should
            // none be, every one.) The player's own first, then the rest: the app took the player's own alone, so one
            // owned made every piece that one (only Mittens); since 2026-11-26 (the user) the others fill in (SdCreature.Pick)
            var fit = new Dictionary<string, SdCreature>();
            foreach (var kv in art) if (SquishSquad.Screens.RosterConfig.InGames(kv.Key, pass: true)) fit[kv.Key] = kv.Value;
            if (fit.Count == 0) fit = art;
            var cast = new List<SdCreature>();
            foreach (var c in fit.Values) c.Mine = false;
            foreach (var k in SquishdokuGame.Owned) if (fit.TryGetValue(k, out var c) && !c.Mine) { c.Mine = true; cast.Add(c); }
            foreach (var c in fit.Values) if (!c.Mine) cast.Add(c);
            // the level map's room cards (Games/Shared/LevelMap, as Squish Hop's: Resources/Maps, Hubs/hubs.json)
            SquishSquad.Games.Shared.HubsData.LoadXml ??= path => Resources.Load<TextAsset>(path)?.text;
            SquishSquad.Games.Shared.HubsData.Current ??= JsonUtility.FromJson<SquishSquad.Games.Shared.HubsData>(Resources.Load<TextAsset>("Hubs/hubs")?.text ?? "{}");
            art.TryGetValue(SquishdokuGame.BuddyKey, out var buddy);
            _screen = new SdScreen(w, h, cast.ToArray(), buddy, Xml, HeadOf, _tk) { AdsFree = AdsFree, Save = true, Walker = SquishSquad.Games.Shared.GameScreenHost.ChosenKey(SdLevel.Profile) };
            _screen.OnExit = Leave;
            _screen.Staged = Stage;
            _screen.ViewReady = () => _stage == null;
            _screen.OnHeadChanged = on =>
            {
                SquishdokuGame.HeadStart = on;
                Sdk()["head"] = on;
                SdSave.Record(new Dictionary<string, object> { { "sdk.head", on } });   // (signed in: SquishdokuScreen.js toggleHead)
            };
            Stage();   // (the hub's pictures a few a frame, the menu's stand-in up meanwhile: Staging)
            Sync();
            // (the level book, 600 boards, is made the first time it's read: ~60 ms of the A15)
            SquishSquad.Vector.SceneWorkers.Run(() => Levels.SpecOf(1));
        }
        public bool Staging => !_started || _stage != null;

        // the profile's sdk record from what's kept on the phone until Firebase (the level reached, HEAD START)
        static IDictionary<string, object> Sdk()
        {
            if (!(SdLevel.Profile.TryGetValue("sdk", out var s) && s is IDictionary<string, object> d)) SdLevel.Profile["sdk"] = d = new Dictionary<string, object>();
            return d;
        }
        static void SeedProfile()
        {
            var sdk = Sdk();
            if (SdSave.To != null) return;   // signed in: the account's own record, as the app reads it
            if (!sdk.ContainsKey("lv")) sdk["lv"] = (double)SquishdokuGame.Level;
            if (!sdk.ContainsKey("head")) sdk["head"] = SquishdokuGame.HeadStart;
            if (!sdk.ContainsKey("plays")) sdk["plays"] = (double)PlayerPrefs.GetInt("sdk.plays", 0);
        }
        static void SaveProfile()
        {
            var rec = Levels.Record(SdLevel.Profile);
            if ((int)rec.Lv != SquishdokuGame.Level) SquishdokuGame.Level = (int)rec.Lv;
            if ((int)rec.Plays != PlayerPrefs.GetInt("sdk.plays", 0)) { PlayerPrefs.SetInt("sdk.plays", (int)rec.Plays); PlayerPrefs.Save(); }
        }

        static string Xml(string name) => Resources.Load<TextAsset>("Squishdoku/" + name)?.text
            ?? throw new InvalidOperationException("Resources/Squishdoku/" + name + ".xml is missing: run node tools/unity/export-squishdoku.mjs");

        string HeadOf(SdCreature c)
        {
            if (c == null) return null;
            var p = "Squishdoku/heads/" + c.Key;
            if (_heads.Contains(p)) return p;
            if (Resources.Load<Texture2D>(p) == null) return null;
            _heads.Add(p);
            return p;
        }

        /// <summary>Runs the clock to `nowMs` and places everything (CI screenshots step the screen with it).</summary>
        public void Advance(double nowMs)
        {
            if (!_started) Init(nowMs);
            _tk.Tick(nowMs);
            Sync();
        }

        /// <summary>The screen itself (CI screenshots: taps, views).</summary>
        public SdScreen Model => _screen;

        // (the time it takes, in the [Perf] log: App/PerfLog)

        void Update()

        {

            long perf = SquishSquad.App.PerfLog.Mark();

            try { UpdateHere(); } finally { SquishSquad.App.PerfLog.Add("Squishdoku update", perf); }

        }

        void UpdateHere()
        {
            if (!_started) return;
            Ticker.Default = _tk;
            long pt = SquishSquad.App.PerfLog.Mark();
            _tk.Tick(Time.unscaledTimeAsDouble * 1000);
            SquishSquad.App.PerfLog.Add("Squishdoku: ticker", pt);
            HandleInput();
            long ps = SquishSquad.App.PerfLog.Mark();
            if (_screen != null) { Sync(); StageStep(); }
            SquishSquad.App.PerfLog.Add("Squishdoku: sync", ps);
            // (a new board's stills, one a frame while they're hidden: its cushions cascade in first)
            var board = _screen?.Board;
            if (board != _board) { _board = board; if (board != null) foreach (var p in board.Pictures) _stills.Want(p); }
            long pp = SquishSquad.App.PerfLog.Mark();
            _stills.Step();
            SquishSquad.App.PerfLog.Add("Squishdoku: stills", pp);
        }

        // ---- a view's pictures over a few frames under its placeholders (2026-11-30: PieceStage; GameScreenHost's)
        PieceStage _stage;
        int _stageIdle, _stageFrames;
        bool _syncLeft;
        void Stage()
        {
            if (!Application.isPlaying || !SquishSquad.App.PerfLab.StagedOpen) return;
            _stage?.Close();
            _stage = new PieceStage(transform); _stageIdle = _stageFrames = 0;
        }
        void StageStep()
        {
            if (_stage == null) return;
            _stageFrames++;
            if (_stage.Step() && !_syncLeft) _stageIdle++; else _stageIdle = 0;
            if (_stageIdle >= 2 || _stageFrames > 120) { _stage.Close(); _stage = null; }
        }

        SdBoard _board;
        void OnDestroy() => _stills.Clear();

        void OnApplicationPause(bool paused)
        {
            if (!paused || _screen == null) return;
            // AppState: a level or a run pauses
            _screen.Level?.Pause();
            _screen.Blitz?.Pause();
            SaveProfile();
        }

        void Sync()
        {
            _seen.Clear();
            int order = 0;
            // (a view being staged: its pictures asked for some a frame, each is a markup made and handed to the workers)
            float until = _stage != null ? Time.realtimeSinceStartup + 0.006f : float.MaxValue;
            _syncLeft = false;
            foreach (var l in _screen.Layers())
            {
                if (!_seen.Add(l)) continue;
                if (l.Creature != null)
                {
                    // (a view being staged: its creatures mounted on the rig's thread, the stage kept up until they're there;
                    // made at once, a level's board took 220 ms of one frame on the A16, round 5)
                    if (!_live.TryGetValue(l, out var live))
                    {
                        long pl = SquishSquad.App.PerfLog.Mark();
                        var make = _stage != null && CardPieces.MakeLiveLater != null ? CardPieces.MakeLiveLater : CardPieces.MakeLive;
                        _live[l] = live = make?.Invoke(transform, l.Creature);
                        SquishSquad.App.PerfLog.Add("Squishdoku: live creature made", pl);
                    }
                    if (live is CardPieces.ILiveLater lt && lt.Pending) _syncLeft = true;
                    if (live == null) l.Creature.Failed = true; else live.Sync(l.Transform, l.Visible ? l.Opacity : 0, order);
                    order++;
                    continue;
                }
                if (!_pieces.TryGetValue(l, out var e)) { e = (UiPiece.Create(transform, l.Name, 0), -1); e.piece.NeverStaged = l.Name.StartsWith("bones", StringComparison.Ordinal); }
                if (e.version < 0 && !e.piece.NeverStaged && Time.realtimeSinceStartup > until) { _syncLeft = true; _pieces[l] = e; e.piece.Visible = false; order++; continue; }
                // (a still not decoded yet waits, hidden, while its layer is: decoded one a frame; showing, at once)
                bool shown = l.Visible && l.Opacity > 0;
                if (e.version != l.Version && l.Picture != null && !shown && !_stills.Ready(l.Picture)) _stills.Want(l.Picture);
                else if (e.version != l.Version)
                {
                    if (l.Picture != null) e.piece.SetPicture(_stills.Get(l.Picture), l.W, l.H);
                    else if (l.Solid != null) e.piece.SetColor(l.Solid, l.W, l.H);   // (2026-11-29: a card's dim, one colour)
                    else e.piece.SetSvg(l.Markup, l.W, l.H, l.Margin);
                    e.version = l.Version;
                }
                _pieces[l] = e;
                e.piece.Transform = l.Transform;
                e.piece.Opacity = l.Opacity; e.piece.Sweep = l.Sweep;
                e.piece.Visible = l.Visible && l.Opacity > 0;
                e.piece.Order = order++;
                if (l.Clip != null) e.piece.ClipDp(l.Clip[0], l.Clip[1], l.Clip[2], l.Clip[3], l.Clip[4]); else e.piece.ClipRadius = -1;
                e.piece.Apply();
            }
            _gone.Clear();
            foreach (var l in _pieces.Keys) if (!_seen.Contains(l)) _gone.Add(l);
            foreach (var l in _gone)
            {
                var go = _pieces[l].piece.gameObject;
                if (Application.isPlaying) Destroy(go); else DestroyImmediate(go);
                _pieces.Remove(l);
            }
            _gone.Clear();
            foreach (var l in _live.Keys) if (!_seen.Contains(l)) _gone.Add(l);
            foreach (var l in _gone) { _live[l]?.Destroy(); _live.Remove(l); }
        }

        // ---- touches (one finger, or the mouse) and Android's back -------------------------------------------------------------
        bool _down;

        void HandleInput()
        {
            if (Input.GetKeyDown(KeyCode.Escape)) { _screen.Back(); return; }
            bool down, held, up;
            Vector2 px;
            if (Input.touchCount > 0)
            {
                var t = Input.GetTouch(0);
                px = t.position; down = t.phase == TouchPhase.Began; up = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled; held = !up;
            }
            else { px = Input.mousePosition; down = Input.GetMouseButtonDown(0); up = Input.GetMouseButtonUp(0); held = Input.GetMouseButton(0); }
            float x = px.x / UiPiece.PxPerDp, y = (Screen.height - px.y) / UiPiece.PxPerDp;
            if (down) { _down = true; _screen.Down(x, y); }
            else if (_down && up) { _down = false; _screen.Up(x, y); }
            else if (_down && held) _screen.Move(x, y);
        }

        void Leave()
        {
            SaveProfile();
            OnExit?.Invoke();
            Destroy(gameObject);
        }
    }
}
