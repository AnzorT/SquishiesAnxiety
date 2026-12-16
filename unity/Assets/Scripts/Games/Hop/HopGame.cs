// Squish Hop's level screen in Unity: HopLevel (the port of src/hop/Game.js) on screen. Each of its layers is a piece
// (an SVG drawn once into a texture by UiPiece, a picture, or a picture cut to a box, repeated, or laid on the board's
// plane in perspective by HopMesh), placed every frame; its cards are the shared ones (Ui/Cards, CardPieces). Touches
// and the mouse go to the level as the app's PanResponder and buttons take them; Escape is Android's back.
// The art: Resources/Hop (tools/unity/export-hop.mjs), the squishies' cut-outs Resources/Stack/art. The characters are
// the app's live rigs once a board's are drawn (HopLevel.Rigs.cs): tools/rig/hop.html runs in the rig's realm
// (Creatures/RigStage) over the whole screen, on the rig's clock (held while paused), drawn by Creatures/StageView.
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Creatures;
using SquishSquad.Vector;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using UnityEngine;

namespace SquishSquad.Games.Hop
{
    public sealed class HopGame : MonoBehaviour, SquishSquad.Games.Shared.ICoversScreen, SquishSquad.Games.Shared.IStagedLevel
    {
        public Action OnExit;
        /// <summary>The player's profile until Firebase (step 3): Preview.js's made-up player (owns Mittens).</summary>
        public static IDictionary<string, object> Profile = new Dictionary<string, object> { ["ownedIds"] = new List<object> { "1" } };

        HopLevel _level;
        Ticker _anim;
        CardPieces _cardPieces;
        int _startLv;
        bool _blitz;
        float _screenW, _screenH;
        bool _started;
        readonly Dictionary<HopLayer, (Component piece, int version)> _pieces = new Dictionary<HopLayer, (Component, int)>();
        readonly HashSet<HopLayer> _seen = new HashSet<HopLayer>();
        readonly List<HopLayer> _gone = new List<HopLayer>();
        static List<HopSquishy> _cast;
        RigStage _stage;
        StageView _stageView;

        public static HopGame Create(Transform parent, int startLv, float screenW = 0, float screenH = 0)
        {
            var go = new GameObject("Squish Hop");
            go.transform.SetParent(parent, false);
            var g = go.AddComponent<HopGame>();
            g._startLv = Mathf.Clamp(startLv, 1, Levels.LEVELS);
            g._screenW = screenW; g._screenH = screenH;
            return g;
        }

        /// <summary>Squish Hop's Blitz run (the hub's BLITZ MODE, HopBlitz.cs): call Init (or let Unity's Start) as for a
        /// level.</summary>
        public static HopGame CreateBlitz(Transform parent, float screenW = 0, float screenH = 0)
        {
            var g = Create(parent, 1, screenW, screenH);
            g._blitz = true;
            g.gameObject.name = "Squish Hop Blitz";
            return g;
        }

        void Start() { if (_making == null) using (SquishSquad.App.PerfLog.Span("open: Hop start")) Init(Time.unscaledTimeAsDouble * 1000); }

        /// <summary>(2026-12-12) What the pure-C# side asks Unity: whether a creature's current still is in the build
        /// (HopArt.HasStill: the characters' current art; looked up once a creature, its bytes let go at once).</summary>
        public static void Hooks() => HopArt.HasStill ??= HasStill;
        static readonly Dictionary<string, bool> Stills = new Dictionary<string, bool>();
        static bool HasStill(string key)
        {
            if (!Stills.TryGetValue(key, out var ok))
            {
                var a = Resources.Load<TextAsset>("Characters/still/" + key + ".png");
                ok = a != null;
                if (a != null) Resources.UnloadAsset(a);
                Stills[key] = ok;
            }
            return ok;
        }

        /// <summary>Builds the screen with the clock at `nowMs` (Unity calls it; CI screenshots call it outside play mode).</summary>
        public void Init(double nowMs)
        {
            foreach (var _ in Making(nowMs)) { }
        }

        // (2026-11-30: a level opened under its bones is made over three frames, HopScreen: 129 ms of the A15 in one)
        IEnumerator<bool> _making;
        float _drawUntil = float.MaxValue; bool _drawLeft;
        /// <summary>Made over the next frames (its board is drawn when Ready).</summary>
        public void InitStaged() { if (!_started && _making == null) _making = Making(-1).GetEnumerator(); }
        public bool Ready => _started && _making == null;

        IEnumerable<bool> Making(double nowMs)
        {
            if (_started) yield break;
            bool staged = nowMs < 0;
            Hooks();
            HopLevel.LoadXml ??= name => Resources.Load<TextAsset>("Hop/" + name)?.text ?? throw new InvalidOperationException("Resources/Hop/" + name + ".xml is missing: run node tools/unity/export-hop.mjs");
            long lap = SquishSquad.App.PerfLog.Mark();
            _cast ??= LoadCast();
            SquishSquad.App.PerfLog.Add("hop: cast", lap); lap = SquishSquad.App.PerfLog.Mark();
            if (staged) { yield return true; lap = SquishSquad.App.PerfLog.Mark(); }
            _anim = new Ticker(staged ? Time.unscaledTimeAsDouble * 1000 : nowMs);
            HopLevel.PixelSnap = UiPiece.PxPerDp;
            SquishSquad.Games.Squishdoku.SdArt.BarPx = UiPiece.PxPerDp;   // (2026-11-29: Blitz's clock bar redrawn a device pixel at a time)
            float w = (_screenW > 0 ? _screenW : Screen.width) / UiPiece.PxPerDp, h = (_screenH > 0 ? _screenH : Screen.height) / UiPiece.PxPerDp;
            _cardPieces = new CardPieces(transform, HopLevel.CardOrder);
            // (src/stack/roster.js castOf, which Hop uses: out (config/roster), no Heroes, no season-pass creature)
            var cast = _cast.FindAll(c => SquishSquad.Screens.RosterConfig.InGames(c.Key));
            // the rig page (the characters over the whole screen): the level's calls go to it from the first board on;
            // what it posted before is old
            Action<string, object[]> rig = null;
            if (Application.isPlaying && NativeRig.Ready())
            {
                _stage = new RigStage("hop");
                _stage.Messages();
                _stage.Size(w, h);
                // (the rig's own floor shadow hidden: hop.html draws its own, which stays on the floor as it hops)
                _stageView = new StageView(transform, _stage, 0);
                // (the calls, the messages and the stage's read run once the rig's step is done: NativeRig.AfterStep, in the
                // order made, so the step has the whole frame; each after the step it would have followed before)
                rig = (fn, args) => NativeRig.AfterStep(() =>
                {
                    if (this == null || _stage == null) return;
                    // (a cast goes without Unity waiting for its rigs to mount: RigStage.CallLong; the calls after it wait for it)
                    try { if (fn == "cast") _stage.CallLong(fn, args); else _stage.Call(fn, args); } catch (Exception e) { Debug.LogWarning("[HopGame] rig " + fn + ": " + e.Message); }
                });
            }
            SquishSquad.App.PerfLog.Add("hop: stage", lap);
            if (staged) { yield return true; _anim.Tick(Time.unscaledTimeAsDouble * 1000); }
            lap = SquishSquad.App.PerfLog.Mark();
            _level = new HopLevel(w, h, _startLv, cast.Count >= 8 ? cast : _cast, Profile, _anim, _blitz, null, rig) { OnExit = Leave };
            SquishSquad.App.PerfLog.Add("hop: level", lap);
            if (staged) yield return true;
            lap = SquishSquad.App.PerfLog.Mark();
            _started = true;
            if (staged)
                do
                {
                    _anim.Tick(Time.unscaledTimeAsDouble * 1000);
                    _drawUntil = Time.realtimeSinceStartup + 0.006f;
                    Draw();
                    _drawUntil = float.MaxValue;
                    if (_drawLeft) yield return true;
                }
                while (_drawLeft);
            else Draw();
            SquishSquad.App.PerfLog.Add("hop: first draw", lap);
        }

        /// <summary>Runs the clock to `nowMs` and places everything (CI screenshots step the game with it).</summary>
        public void Advance(double nowMs)
        {
            _anim.Tick(nowMs);
            Draw();
        }

        /// <summary>The level (CI screenshots play hops and open cards through it; Lv is the level being played).</summary>
        public HopLevel Level => _level;

        // (the time it takes, in the [Perf] log: App/PerfLog)

        void Update()

        {

            long perf = SquishSquad.App.PerfLog.Mark();

            try { UpdateHere(); } finally { SquishSquad.App.PerfLog.Add("Hop update", perf); }

        }

        float _stuckClock = -1;
        int _msgFrame;

        void UpdateHere()
        {
            if (_making != null) { if (_making.MoveNext()) return; _making = null; }
            if (!_started) return;
            long p0 = SquishSquad.App.PerfLog.Mark();
            _anim.Tick(Time.unscaledTimeAsDouble * 1000);
            HandleInput();
            long p1 = SquishSquad.App.PerfLog.Mark();
            SquishSquad.App.PerfLog.Add("Hop: anim + input", p0);
            Stage();
            long p2 = SquishSquad.App.PerfLog.Mark();
            SquishSquad.App.PerfLog.Add("Hop: rig page messages", p1);
            if (_level != null) Draw();
            SquishSquad.App.PerfLog.Add("Hop: draw", p2);
            // (PerfLab hopstuck=N: N s after a board's characters are up, stuck, to see the STUCK card on a phone)
            if (SquishSquad.App.PerfLab.HopStuckAt > 0 && _level != null && _level.RigsOn)
            {
                if (_stuckClock < 0) _stuckClock = Time.unscaledTime;
                else if (Time.unscaledTime - _stuckClock >= SquishSquad.App.PerfLab.HopStuckAt) { SquishSquad.App.PerfLab.HopStuckAt = 0; _level.ForceStuck(); }
            }
        }

        // the rig page's clock (held while paused) and what it says: it's up (the board goes to it), it has drawn a cast
        void Stage()
        {
            if (_stage == null || _level == null) return;
            if (!_level.Paused && !NativeRig.Tick()) return;
            // (its messages: the page up, a cast drawn, an error: asked every 4th frame, each ask a trip to the rig's
            // thread, 1.5 ms of the A15's frame)
            if (++_msgFrame % 4 != 0) return;
            NativeRig.AfterStep(_readMessages ??= ReadMessages);
        }
        Action _readMessages;
        void ReadMessages()
        {
            if (this == null || _stage == null || _level == null) return;
            try
            {
                foreach (var m in _stage.Messages())
                {
                    var type = m.TryGetValue("type", out var t) ? t as string : null;
                    if (type == "ready") _level.RigReady();
                    else if (type == "cast") _level.RigCast(m.TryGetValue("tag", out var tag) ? tag as string : null, m.TryGetValue("ok", out var ok) && ok is bool b && b);
                    else if (type == "error") Debug.LogWarning("[HopGame] rig page: " + (m.TryGetValue("message", out var msg) ? msg : "?"));
                }
            }
            catch (Exception e) { Debug.LogWarning("[HopGame] rig messages: " + e.Message); }
        }

        void OnDestroy()
        {
            _stageView?.Clear();
            // (the page lets its characters go: their rigs leave the realm)
            try { _stage?.Call("cast", new List<object>(), ""); } catch (Exception) { }
        }

        void OnApplicationPause(bool paused) { if (paused) _level?.AppPaused(); }

        void Draw()
        {
            _level.Update();
            _seen.Clear();
            _drawLeft = false;
            foreach (var l in _level.Layers)
            {
                if (l.Markup == null && l.Picture == null) continue;   // nothing drawn into it yet
                _seen.Add(l);
                if (!_pieces.TryGetValue(l, out var e) || e.version != l.Version)
                {
                    if (Time.realtimeSinceStartup > _drawUntil) { _drawLeft = true; continue; }
                    if (e.piece != null && !Fits(e.piece, l)) { Kill(e.piece.gameObject); e.piece = null; }
                    e.piece ??= l.Markup != null || (l.Grid == null && l.Clip == null && l.TileW == 0) ? (Component)UiPiece.Create(transform, l.Name, l.Order) : HopMesh.Create(transform, l.Name, l.Order);
                    if (e.piece is UiPiece up)
                    {
                        if (l.Solid != null) up.SetColor(l.Solid, l.W, l.H);   // (2026-11-29: one colour, a 1 x 1 texture)
                        else if (l.Markup != null) up.SetSvg(l.Markup, l.W, l.H, l.Margin);
                        else up.SetPicture(Picture(l.Picture), l.W, l.H);
                    }
                    else ((HopMesh)e.piece).Set(l, Picture(l.Picture));
                    e.version = l.Version;
                    _pieces[l] = e;
                }
                if (e.piece is UiPiece p)
                {
                    p.Transform = l.Transform; p.Opacity = l.Opacity; p.Visible = l.Visible; p.Order = l.Order;
                    p.Apply();
                }
                else
                {
                    var m = (HopMesh)e.piece;
                    m.Transform = l.Transform; m.Opacity = l.Opacity; m.Visible = l.Visible; m.Order = l.Order;
                    m.Apply();
                }
            }
            // the characters' rigs, over the board (the page is the screen, in dp), once the step is done (AfterStep)
            if (_stageView != null)
            {
                _stageOrder = _level.RigOrder; _stageShown = _level.RigsShown;
                NativeRig.AfterStep(_drawStage ??= DrawStage);
            }
            _gone.Clear();
            foreach (var l in _pieces.Keys) if (!_seen.Contains(l)) _gone.Add(l);
            foreach (var l in _gone) { Kill(_pieces[l].piece.gameObject); _pieces.Remove(l); }
            _cardPieces.Sync(_level.AllCards);
        }

        int _stageOrder; bool _stageShown;
        Action _drawStage;
        void DrawStage()
        {
            if (this == null || _stageView == null) return;
            _stageView.Draw(Affine.Identity, _stageOrder, _stageShown);
        }

        /// <summary>(2026-11-29) The room's colour is up over the whole screen, opaque (the host's page under it isn't drawn
        /// then).</summary>
        public bool CoversScreen
        {
            get
            {
                var r = _level?.RoomColour;
                if (r == null || r.Solid == null || !r.Visible || r.Opacity < 1 || r.W < _level.W || r.H < _level.H) return false;
                var m = r.Transform;
                if (m.A != 1 || m.B != 0 || m.C != 0 || m.D != 1 || m.E != 0 || m.F != 0) return false;
                if (!ReferenceEquals(r.Solid, _solidSeen)) { _solidSeen = r.Solid; _solidOpaque = SquishSquad.Vector.Colors.TryParse(r.Solid, out var c) && c.A >= 1; }
                if (!_solidOpaque) return false;
                return _pieces.TryGetValue(r, out var e) && e.piece is UiPiece p && p != null && p.Visible && e.version == r.Version;
            }
        }

        string _solidSeen; bool _solidOpaque;

        static bool Fits(Component c, HopLayer l) => c is UiPiece ? l.Markup != null || (l.Grid == null && l.Clip == null && l.TileW == 0) : l.Markup == null && (l.Grid != null || l.Clip != null || l.TileW > 0);

        static readonly Dictionary<string, Texture2D> Pictures = new Dictionary<string, Texture2D>();
        static Texture2D Picture(string path)
        {
            if (path == null) return null;
            // (t == null: freed meanwhile, e.g. the rooms, shared with Squishdoku and the Game Park, which free them as they close)
            if (!Pictures.TryGetValue(path, out var t) || t == null) Pictures[path] = t = Resources.Load<Texture2D>(path);
            return t;
        }

        // Resources/Hop/hop.json's cast (the app's castOf), drawn by Squish Stack's cut-outs; heads from Resources/Hop/heads
        [Serializable] sealed class Raw { public CastEntry[] cast; public string[] heads; }
        [Serializable] sealed class CastEntry { public string id, key, file; public float ar; public float[] box; }
        static List<HopSquishy> LoadCast()
        {
            var text = Resources.Load<TextAsset>("Hop/hop")?.text ?? throw new InvalidOperationException("Resources/Hop/hop.json is missing: run node tools/unity/export-hop.mjs");
            var raw = JsonUtility.FromJson<Raw>(text);
            var heads = new HashSet<string>(raw.heads ?? new string[0]);
            var list = new List<HopSquishy>();
            foreach (var c in raw.cast)
                list.Add(new HopSquishy
                {
                    Id = c.id, Key = c.key, Ar = c.ar, Box = c.box != null && c.box.Length == 4 ? c.box : new float[] { 0, 0, 1, 1 },
                    Picture = string.IsNullOrEmpty(c.file) ? null : "Stack/art/" + c.file,
                    Happy = heads.Contains(c.key) ? "Hop/heads/" + c.key + "-happy" : null,
                    Sad = heads.Contains(c.key) ? "Hop/heads/" + c.key + "-sad" : null,
                });
            return list;
        }

        // ---- touch: the mouse or the first finger, in screen dp -------------------------------------------------------
        void HandleInput()
        {
            if (Input.GetKeyDown(KeyCode.Escape)) { _level.Back(); return; }
            bool down, held, up;
            Vector2 px;
            if (Input.touchCount > 0)
            {
                var t = Input.GetTouch(0);
                px = t.position; down = t.phase == TouchPhase.Began; up = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled; held = !up && !down;
            }
            else { px = Input.mousePosition; down = Input.GetMouseButtonDown(0); up = Input.GetMouseButtonUp(0); held = Input.GetMouseButton(0) && !down; }
            float x = px.x / UiPiece.PxPerDp, y = (Screen.height - px.y) / UiPiece.PxPerDp;
            if (down) _level.Down(x, y);
            else if (up) _level.Up(x, y);
            else if (held) _level.Move(x, y);
        }

        void Leave()
        {
            OnExit?.Invoke();
            Destroy(gameObject);
        }

        static void Kill(UnityEngine.Object o) { if (o == null) return; if (Application.isPlaying) Destroy(o); else DestroyImmediate(o); }
    }
}
