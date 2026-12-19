// A game's whole screen in Unity (StackScreen, SortScreen, HopScreen): GameScreen's layers as pieces (UiPiece; a Sort
// container's doors as SortDoorPiece), its cards with CardPieces, the page under it all, the player's touches handed to
// it in dp (Escape is Android's back), and the level: when GameScreen says its view is built, the game is created in a
// slot that slides and fades as the view does (the game draws itself; its touches are its own), and when it hands
// control back (its OnExit) the screen goes back to the map.
//   var s = StackScreen.Create(parent[, screenW, screenH]); s.OnExit = ...;   then Init(nowMs) (Unity's Start does it)
//   and, outside play mode (CI screenshots), Advance(nowMs).
// BLITZ: OpenBlitz (the menu opens the game's run over its hub: Stack, Sort, Hop), else a note says it isn't in Unity yet.
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Games.Sort;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using UnityEngine;

namespace SquishSquad.Games.Shared
{
    [DefaultExecutionOrder(-50)]   // (before the game's Update: a game's animations land on a ticker already at this frame)
    public abstract class GameScreenHost : MonoBehaviour, SquishSquad.Audio.IMenuMusicPlace
    {
        /// <summary>The menu's music plays on its hub and level map, not in a level (MenuScreen.FollowMusic).</summary>
        public bool MenuMusic => Screen == null || Screen.View != "game";
        /// <summary>Back out of the screen (its back orb on the hub, Android's back): the screen is gone after this.</summary>
        public Action OnExit;
        /// <summary>BLITZ on the hub (Squish Sort: null, both containers). Unset: a note that it isn't in Unity yet.</summary>
        public Action<string> OpenBlitz;

        protected GameScreen Screen;
        protected float ScreenW, ScreenH;   // px (0: Screen)
        Ticker _tk;
        bool _started;
        float _w, _h;
        UiPiece _bg;
        CardPieces _cards;
        Transform _slot;
        SlotFade _fade;
        MonoBehaviour _game;
        int _frame;
        readonly Dictionary<ScreenLayer, Entry> _pieces = new Dictionary<ScreenLayer, Entry>();
        sealed class Entry { public Component Piece; public int Version = -1; public int Seen; }
        readonly Dictionary<ScreenLayer, (Ui.Cards.CardPieces.ILive live, int seen)> _live = new Dictionary<ScreenLayer, (Ui.Cards.CardPieces.ILive, int)>();
        string _toast;
        float _toastUntil;
        // (2026-11-29) the frame's lists, kept (they were made every frame)
        readonly List<KeyValuePair<ScreenLayer, (Ui.Cards.CardPieces.ILive live, int seen)>> _liveList = new List<KeyValuePair<ScreenLayer, (Ui.Cards.CardPieces.ILive, int)>>();
        readonly List<ScreenLayer> _gone = new List<ScreenLayer>();

        protected abstract GameDef MakeDef(IDictionary<string, object> profile);

        // The player's selected character's key (StackScreen.js: BY_ID[selectedId(profile)].key; the Menu's pick,
        // src/squad/lobby.js): the signed-in player's (CharactersPageLink), else `profile`'s; Mittens when there's none.
        // The level maps' walker (LevelMap.Walker).
        static Dictionary<string, string> _keyOfId;
        public static string ChosenKey(IDictionary<string, object> profile)
        {
            if (_keyOfId == null)
            {
                _keyOfId = new Dictionary<string, string>();
                var text = Resources.Load<TextAsset>("Squish/squish")?.text;
                if (text != null && Backend.Json.Parse(text) is IDictionary<string, object> data && data.TryGetValue("roster", out var r) && r is IList<object> roster)
                    foreach (var c in roster)
                        if (c is IDictionary<string, object> e && e.TryGetValue("key", out var k) && k is string ks) _keyOfId[Convert.ToString(e["id"], System.Globalization.CultureInfo.InvariantCulture)] = ks;
            }
            var p = SquishSquad.Menu.CharactersPageLink.Get()?.Profile ?? profile;
            var id = p != null ? SquishSquad.Menu.CharactersPageLink.SelectedId(p) : null;
            return id != null && _keyOfId.TryGetValue(id, out var key) ? key : "mittens";
        }
        protected abstract IDictionary<string, object> Profile { get; }
        /// <summary>Creates the level's game under `parent`, calling `onExit` when it hands control back.</summary>
        protected abstract MonoBehaviour MakeLevel(Transform parent, int lv, string theme, Action onExit);

        protected static T Make<T>(Transform parent, string name, float screenW, float screenH) where T : GameScreenHost
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var s = go.AddComponent<T>();
            s.ScreenW = screenW; s.ScreenH = screenH;
            return s;
        }

        void Start() { using (SquishSquad.App.PerfLog.Span("open: game hub start")) Init(Time.unscaledTimeAsDouble * 1000); }

        static string Text(string path) => Resources.Load<TextAsset>(path)?.text ?? throw new InvalidOperationException("Resources/" + path + " is missing: run node tools/unity/export-maps.mjs");

        /// <summary>Builds the screen with the clock at `nowMs` (Unity calls it; CI screenshots call it outside play mode).</summary>
        public void Init(double nowMs)
        {
            if (_started) return;
            _started = true;
            UiFont.ReadJson ??= name => Resources.Load<TextAsset>("Fonts/" + name)?.text;
            UiFont.ParseJson ??= json => JsonUtility.FromJson<UiFontData>(json);
            HubsData.LoadXml ??= Text;
            HubsData.Current ??= JsonUtility.FromJson<HubsData>(Text("Hubs/hubs"));
            _tk = new Ticker(nowMs);
            Ticker.Default = _tk;
            _w = (ScreenW > 0 ? ScreenW : UnityEngine.Screen.width) / UiPiece.PxPerDp;
            _h = (ScreenH > 0 ? ScreenH : UnityEngine.Screen.height) / UiPiece.PxPerDp;
            // the page (PageBg: a gradient and rays), stretched over the screen
            _bg = UiPiece.Create(transform, "page", -100);
            _bg.SetSvg(Text("Stack/bg"), 832, 384, 0);
            _bg.Transform = SquishSquad.Vector.Affine.ScaleBy(_w / 832, _h / 384);
            _cards = new CardPieces(transform, 20000);
            _slot = new GameObject("level").transform;
            _slot.SetParent(transform, false);
            _fade = _slot.gameObject.AddComponent<SlotFade>();
            var def = MakeDef(Profile);
            // (every game's map has the walker since 2026-12-08: the player's selected character on the current level)
            def.Walker ??= ChosenKey(Profile);
            Screen = new GameScreen(def, _w, _h)
            {
                Season = SquishSquad.Menu.MenuState.Season,
                OnExit = Exit,
                OpenLevel = OpenLevel,
                Staged = view => Stage(transform),
                ViewReady = () => _stage == null,
                OnBlitz = theme => { if (OpenBlitz != null) OpenBlitz(theme); else ShowToast("BLITZ isn't in the Unity version yet"); },
            };
            Screen.Start();
            Draw();
        }

        /// <summary>Runs the clock to `nowMs` and places everything (CI screenshots step the screen with it).</summary>
        public void Advance(double nowMs)
        {
            Ticker.Default = _tk;
            _tk.Tick(nowMs);
            Draw();
            foreach (var p in GetComponentsInChildren<UiPiece>(true)) p.Apply();
            foreach (var p in GetComponentsInChildren<SortDoorPiece>(true)) p.Apply();
        }

        /// <summary>The screen's model (tests, CI screenshots: taps through Down / Up, Back).</summary>
        public GameScreen Model => Screen;

        // (the time it takes, in the [Perf] log: App/PerfLog)

        void Update()

        {

            long perf = SquishSquad.App.PerfLog.Mark();

            try { UpdateHere(); } finally { SquishSquad.App.PerfLog.Add("game screen update", perf); }

        }

        void UpdateHere()
        {
            if (!_started) return;
            Ticker.Default = _tk;
            _tk.Tick(Time.unscaledTimeAsDouble * 1000);
            long p0 = SquishSquad.App.PerfLog.Mark();   // (round 6: Hop's road opening split up)
            HandleInput();
            SquishSquad.App.PerfLog.Add("game screen: input", p0);
            if (this != null && Screen != null)
            {
                long p1 = SquishSquad.App.PerfLog.Mark();
                Draw();
                SquishSquad.App.PerfLog.Add("game screen: draw", p1);
                long p2 = SquishSquad.App.PerfLog.Mark();
                StageStep();
                SquishSquad.App.PerfLog.Add("game screen: stage", p2);
            }
        }

        // (2026-11-29) The page isn't drawn while a level paints the whole screen over it: played, its slide and fade done
        // (the level at its place, fully opaque) and its own page / room up (ICoversScreen). Decided here, after every
        // Update: a level handing control back in its Update shows the page again in that same frame, as before.
        void LateUpdate()
        {
            if (!_started || _bg == null || Screen == null) return;
            var st = Screen.SlotTransform;
            bool covered = Screen.View == "game" && _game != null && _game is ICoversScreen c && c.CoversScreen
                && Screen.SlotOpacity >= 1 && st.E == 0 && st.F == 0;
            _bg.Visible = !covered;
        }

        /// <summary>(2026-11-29) Whether a picture `dp` long, drawn into its own texture (ceil of its px), ends on (or just
        /// short of) a whole device pixel: then its last texel is covered and the piece is opaque to its edge. (A size a
        /// little past a whole pixel adds a nearly empty texel at the edge, through which what's under it shows.)</summary>
        public static bool WholePx(float dp)
        {
            float px = dp * UiPiece.PxPerDp;
            return Mathf.CeilToInt(px) - px < 0.01f;
        }

        // ---- the level ---------------------------------------------------------------------------------------------
        // ---- a view's pictures over a few frames under its bones (2026-11-30: PieceStage): the road was 83-133 ms and a
        // level 150-220 ms in one frame on the A15
        PieceStage _stage;
        int _stageIdle, _stageFrames;
        bool _drawLeft;
        void Stage(Transform root)
        {
            if (!Application.isPlaying || !SquishSquad.App.PerfLab.StagedOpen) return;
            _stage?.Close();
            _stage = new PieceStage(root); _stageIdle = _stageFrames = 0;
        }
        void StageStep()
        {
            if (_stage == null) return;
            _stageFrames++;
            // (done: nothing left to draw two frames running, what the view's next frames made included)
            if (_stage.Step() && !_drawLeft && !(_game is IStagedLevel made && !made.Ready)) _stageIdle++; else _stageIdle = 0;
            if (_stageIdle >= 2 || _stageFrames > 120) { _stage.Close(); _stage = null; }
        }

        void OpenLevel(int lv, string theme)
        {
            if (_game != null) Kill(_game.gameObject);
            _slot.localPosition = Vector3.zero;
            Stage(_slot);
            using (SquishSquad.App.PerfLog.Span("open: level made")) _game = MakeLevel(_slot, lv, theme, LevelExited);
            Ticker.Default = _tk;
        }

        void LevelExited()
        {
            Ticker.Default = _tk;
            _game = null;
            Screen.LevelExited();
        }

        void Exit()
        {
            OnExit?.Invoke();
            Kill(gameObject);
        }

        // ---- layers to pieces ----------------------------------------------------------------------------------------
        static readonly Dictionary<string, Texture2D> Textures = new Dictionary<string, Texture2D>();

        /// <summary>(2026-12-12) A picture the screen has already decoded (a map's forest tile), or null: Squish Stack's level
        /// shows its map's tile behind it without decoding it again. Owned here: the caller must not destroy it.</summary>
        public static Texture2D Decoded(string path) => Textures.TryGetValue(path, out var t) ? t : null;

        static Texture2D Picture(string path)
        {
            if (Textures.TryGetValue(path, out var t)) return t;
            if (path.EndsWith(".jpg"))
            {
                // (2026-11-29: decoded without a readable copy, nothing reads its pixels; its bytes let go once decoded)
                var asset = Resources.Load<TextAsset>(path);
                if (asset != null) { t = new Texture2D(2, 2, TextureFormat.RGB24, false) { name = path }; t.LoadImage(asset.bytes, true); Resources.UnloadAsset(asset); }
            }
            else t = UiPiece.LoadPicture(path);
            return Textures[path] = t;
        }

        void Draw()
        {
            long pm = SquishSquad.App.PerfLog.Mark();
            Screen.Update();
            SquishSquad.App.PerfLog.Add("game screen: model", pm);
            _frame++;
            bool playing = Screen.View == "game";
            int order = playing ? 9000 : 10;
            // (a view being staged: its pictures asked for some a frame, each is a markup made and handed to the workers)
            float until = _stage != null ? Time.realtimeSinceStartup + 0.006f : float.MaxValue;
            _drawLeft = false;
            foreach (var l in Screen.Frame.List)
            {
                order++;
                if (l.Creature != null)
                {
                    // a live character (Squish Stack's walker): drawn by the creature code (Creatures/ResultRig.cs)
                    // (round 6, 2026-12-19: a view being staged mounts it on the rig's thread, the stage kept up till it's there;
                    // made at once, Squish Sort's road walker was 114-127 ms of the Galaxy A16's opening frame)
                    if (!_live.TryGetValue(l, out var lv))
                    {
                        long pl = SquishSquad.App.PerfLog.Mark();
                        var make = _stage != null && Ui.Cards.CardPieces.MakeLiveLater != null ? Ui.Cards.CardPieces.MakeLiveLater : Ui.Cards.CardPieces.MakeLive;
                        _live[l] = lv = (make?.Invoke(transform, l.Creature), 0);
                        SquishSquad.App.PerfLog.Add("game screen: live creature made", pl);
                    }
                    if (lv.live == null) { l.Creature.Failed = true; continue; }
                    if (lv.live is Ui.Cards.CardPieces.ILiveLater later && later.Pending) _drawLeft = true;
                    lv.live.Sync(l.Transform, l.Visible ? l.Opacity : 0, order);
                    _live[l] = (lv.live, _frame);
                    continue;
                }
                if (!_pieces.TryGetValue(l, out var e)) _pieces[l] = e = new Entry();
                e.Seen = _frame;
                bool door = l.Door != null;
                if (e.Piece != null && (e.Piece is SortDoorPiece) != door) { Kill(e.Piece.gameObject); e.Piece = null; e.Version = -1; }
                if (e.Piece == null)
                {
                    if ((!l.Visible || l.Opacity <= 0) && _stage == null) continue;   // (made when it first shows; a view being staged: now)
                    e.Piece = door ? (Component)SortDoorPiece.Create(transform, l.Name, order) : UiPiece.Create(transform, l.Name, order);
                    if (e.Piece is UiPiece np && (l.Name.StartsWith("bones", StringComparison.Ordinal) || l.Name.StartsWith("header", StringComparison.Ordinal))) np.NeverStaged = true;
                }
                if (e.Version < 0 && Time.realtimeSinceStartup > until && !(e.Piece is UiPiece ns && ns.NeverStaged))
                {
                    _drawLeft = true;
                    if (e.Piece is UiPiece hu) hu.Visible = false; else ((SortDoorPiece)e.Piece).Visible = false;
                    continue;
                }
                if (door)
                {
                    var d = (SortDoorPiece)e.Piece;
                    if (e.Version != l.Version) { d.SetSvg(l.Markup, l.W, l.H, l.Margin); e.Version = l.Version; }
                    d.View = l.Door; d.Opacity = l.Opacity; d.Visible = l.Visible; d.Order = order;
                    continue;
                }
                var p = (UiPiece)e.Piece;
                var m = l.Transform;
                if (l.Picture != null)
                {
                    var tex = Picture(l.Picture);
                    if (tex == null) { p.Visible = false; continue; }
                    // a squishy: resizeMode contain, centred in its box; the world: stretched over the screen (cover)
                    float k = l.Picture.EndsWith(".jpg") ? 0 : Mathf.Min(l.W / tex.width, l.H / tex.height);
                    float fw = k > 0 ? tex.width * k : l.W, fh = k > 0 ? tex.height * k : l.H;
                    if (e.Version != l.Version) { p.SetPicture(tex, fw, fh); e.Version = l.Version; }
                    m = m * SquishSquad.Vector.Affine.Translate((l.W - fw) / 2, (l.H - fh) / 2);
                }
                else if (e.Version != l.Version && l.Markup != null) { p.SetSvg(l.Markup, l.W, l.H, l.Margin); e.Version = l.Version; }
                p.Transform = m;
                p.Opacity = l.Opacity;
                p.Visible = l.Visible;
                p.Order = order;
                if (l.Clip != null) p.ClipDp(l.Clip[0], l.Clip[1], l.Clip[2], l.Clip[3], l.Clip[4]); else p.ClipRadius = -1;
            }
            // live characters not drawn this frame hide (2026-11-29: once, the frame they go: a hidden view draws nothing and
            // holds its rig, and each Sync was trips to the rig's realm, its turn and gait); kept while their layer is the
            // screen's (the forest walker scrolled off, or under a level: back on screen it goes on, not made again, a hitch
            // each time), let go once its view has dropped it
            _liveList.Clear();
            _liveList.AddRange(_live);
            foreach (var kv in _liveList)
            {
                if (kv.Value.seen == _frame || kv.Value.live == null) continue;
                if (!Screen.Frame.Has(kv.Key)) { kv.Value.live.Destroy(); _live.Remove(kv.Key); continue; }
                if (kv.Value.seen == _frame - 1) kv.Value.live.Sync(kv.Key.Transform, 0, 0);
            }
            // pieces whose layers aren't drawn this frame hide; long gone ones are destroyed
            _gone.Clear();
            foreach (var kv in _pieces)
            {
                if (kv.Value.Seen == _frame) continue;
                if (kv.Value.Piece != null)
                {
                    if (kv.Value.Piece is UiPiece u) u.Visible = false; else ((SortDoorPiece)kv.Value.Piece).Visible = false;
                }
                if (_frame - kv.Value.Seen > 300) _gone.Add(kv.Key);
            }
            foreach (var l in _gone) { if (_pieces[l].Piece != null) Kill(_pieces[l].Piece.gameObject); _pieces.Remove(l); }
            _cards.Sync(Screen.Cards);
            // the level slides and fades with its view
            var st = Screen.SlotTransform;
            _slot.localPosition = new Vector3((float)st.E * UiPiece.PxPerDp, -(float)st.F * UiPiece.PxPerDp, 0);
            _fade.Opacity = Screen.SlotOpacity;
        }

        // ---- touch: one finger (or the mouse) in dp ------------------------------------------------------------------
        bool _down;

        void HandleInput()
        {
            if (Screen.View == "game") { _down = false; return; }   // (the level reads its own)
            if (Input.GetKeyDown(KeyCode.Escape)) { Screen.Back(); return; }
            bool down, held, up;
            Vector2 px;
            if (Input.touchCount > 0)
            {
                var t = Input.GetTouch(0);
                px = t.position; down = t.phase == TouchPhase.Began; up = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled; held = !up && !down;
            }
            else { px = Input.mousePosition; down = Input.GetMouseButtonDown(0); up = Input.GetMouseButtonUp(0); held = Input.GetMouseButton(0) && !down; }
            float x = px.x / UiPiece.PxPerDp, y = (UnityEngine.Screen.height - px.y) / UiPiece.PxPerDp;
            if (down) { _down = true; Screen.Down(x, y); }
            else if (_down && up) { _down = false; Screen.Up(x, y); }
            else if (_down && held) Screen.Move(x, y);
        }

        // ---- the note --------------------------------------------------------------------------------------------------
        public void ShowToast(string text, float seconds = 1.8f)
        {
            _toast = text;
            _toastUntil = Time.unscaledTime + seconds;
        }

        void OnGUI()
        {
            if (_toast == null || Time.unscaledTime >= _toastUntil) return;
            float u = UnityEngine.Screen.height / 384f;
            var box = new GUIStyle(GUI.skin.box) { fontSize = Mathf.RoundToInt(13 * u), alignment = TextAnchor.MiddleCenter };
            box.normal.textColor = Color.white;
            float w = UnityEngine.Screen.width, h = UnityEngine.Screen.height;
            GUI.Box(new Rect(w * 0.25f, h * 0.44f, w * 0.5f, h * 0.1f), _toast, box);
        }

        static void Kill(UnityEngine.Object o) { if (o == null) return; if (Application.isPlaying) Destroy(o); else DestroyImmediate(o); }
    }

    /// <summary>(2026-11-30) A screen whose first view's pictures are drawn over a few frames.</summary>
    public interface IStagedScreen { bool Staging { get; } }

    /// <summary>(2026-11-30) A level made over a few frames under its bones.</summary>
    public interface IStagedLevel { bool Ready { get; } }

    /// <summary>(2026-11-29) A level that paints the whole screen opaque right now (its own page or room, at full
    /// opacity, opaque to its edges): the host's page under it isn't drawn meanwhile.</summary>
    public interface ICoversScreen { bool CoversScreen { get; } }

    /// <summary>Fades everything under its GameObject (the level in its sliding view) by Opacity: after every piece has
    /// set its own opacity this frame (they all do in LateUpdate), each renderer's is multiplied. (The app fades the view
    /// as one group; piece by piece is the same where they don't overlap, and it lasts ~0.2 s.)</summary>
    [DefaultExecutionOrder(10000)]
    public sealed class SlotFade : MonoBehaviour
    {
        public float Opacity = 1;
        MaterialPropertyBlock _pb;
        static readonly int OpacityId = Shader.PropertyToID("_Opacity");

        void LateUpdate()
        {
            if (Opacity >= 1) return;
            _pb ??= new MaterialPropertyBlock();
            foreach (var r in GetComponentsInChildren<Renderer>())
            {
                r.GetPropertyBlock(_pb);
                if (!_pb.HasFloat(OpacityId)) continue;
                float o = _pb.GetFloat(OpacityId) * Mathf.Clamp01(Opacity);
                _pb.SetFloat(OpacityId, o);
                r.SetPropertyBlock(_pb);
                r.forceRenderingOff = o <= 0;
            }
        }
    }
}
