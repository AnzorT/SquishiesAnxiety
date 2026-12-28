// Puts a ported screen's pieces (Ui/Screens: a list of ScreenPiece, rebuilt whenever something changes) on screen:
// one UiPiece per piece id, redrawn only when its SVG changes (a piece that only moves or fades costs nothing), in list
// order; a "mittens" slot becomes the live creature (CreatureView with the native rig's idle, as on the menu), a slot
// with a LiveCreature its creature on the native rig (the chest unlock's hero: Creatures/HeroCreature.cs), a slot with
// a RigSlot a creature the screen drives itself, any number of them (Shh! Sleepover's squad: Creatures/SlotCreature.cs).
// Also the screen's pointer in dp (y down), shared by the start-up screens.
using System;
using System.Collections.Generic;
using SquishSquad.Creatures;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using UnityEngine;

namespace SquishSquad.App
{
    public sealed class ScreenHost : IDisposable
    {
        readonly Transform _root;
        readonly Dictionary<string, UiPiece> _pieces = new Dictionary<string, UiPiece>();
        CreatureView _creature;
        Rect _creatureBox;
        bool _creatureFailed;

        public ScreenHost(Transform parent, string name)
        {
            _root = new GameObject(name).transform;
            _root.SetParent(parent, false);
        }

        public bool Shown { get => _root.gameObject.activeSelf; set => _root.gameObject.SetActive(value); }

        /// <summary>Added to every piece's sorting order (a screen shown over another's pieces: Squish Time's loading beat).</summary>
        public int BaseOrder;
        /// <summary>Its pieces are drawn as they're set, whatever stage the screen is in (PieceStage: a cover's own).</summary>
        public bool NeverStaged;

        /// <summary>Pieces drawn (their pictures made) but kept switched off: a screen being drawn under an opaque loading
        /// screen, so the GPU doesn't draw what can't be seen (2026-11-30, the Shop's).</summary>
        public bool Hold;

        // the ids shown by the last Show (2026-11-29: kept, not a new set every Show, every frame on most screens)
        // (A piece whose id stops coming is hidden, not freed: the hosts are kept across uses, the games' loading
        // beat's and stand-in's, and one freed would be drawn again as it comes back, a hitch where there was none.)
        readonly HashSet<string> _used = new HashSet<string>();

        // ---- pictures shown as they are (ScreenPiece.Picture): Resources textures, loaded once and kept here until
        // ForgetPictures lets them go (the start-up screen's frames, freed when it ends)
        static readonly Dictionary<string, Texture2D> Pictures = new Dictionary<string, Texture2D>();
        readonly Dictionary<string, Texture> _shownPic = new Dictionary<string, Texture>();
        readonly Dictionary<string, string> _shownSolid = new Dictionary<string, string>();

        static Texture2D PictureOf(string path)
        {
            if (Pictures.TryGetValue(path, out var t)) return t;
            // (2026-12-08) one decoded ahead (DecodeAhead): none till it's done (its piece hidden meanwhile), then made
            // into a texture, one a frame (an upload each: the LEVEL UP screen's row of cards came done together)
            if (Ahead.TryGetValue(path, out var a))
            {
                if (a == null || !a.Ready || _madeFrame == Time.frameCount) return null;
                _madeFrame = Time.frameCount;
                Ahead.Remove(path);
                t = a.Make(path);
                if (t != null) { t.hideFlags = HideFlags.HideAndDontSave; t.wrapMode = TextureWrapMode.Clamp; Made.Add(t); Pictures[path] = t; }
                return t;
            }
            t = Resources.Load<Texture2D>(path);
            // (2026-12-01) or a picture kept as bytes (a .png.bytes / .jpg.bytes TextAsset: the pages' cut pictures, the
            // characters' stills): decoded once, kept like the others
            if (t == null && Resources.Load<TextAsset>(path) is TextAsset b)
            {
                t = new Texture2D(2, 2, TextureFormat.RGBA32, false) { name = path, hideFlags = HideFlags.HideAndDontSave };
                if (!t.LoadImage(b.bytes, true)) { UnityEngine.Object.Destroy(t); t = null; }
                Resources.UnloadAsset(b);
                if (t != null) Made.Add(t);
            }
            if (t != null) Pictures[path] = t;
            return t;
        }
        /// <summary>(2026-12-08) Made into a texture now if it's ready (DecodeAhead's: one a frame) or loaded: true once it's here.
        /// A screen made behind another waits for its big pictures with it, or warms the next page's.</summary>
        public static bool Warm(string path) => path != null && PictureOf(path) != null;

        // the ones decoded here (not Resources' own: destroyed, not unloaded, when let go)
        static readonly HashSet<Texture2D> Made = new HashSet<Texture2D>();

        // pictures being loaded in the background (PreloadPictures): one let go meanwhile (ForgetPictures, by its prefix
        // only) lands quietly instead of being kept again (2026-12-09: the yard's loading cover's ~30 MB, the yard left
        // before they're all in; a count bumped by every ForgetPictures dropped every other screen's loads in flight too)
        static readonly HashSet<string> Loading = new HashSet<string>();

        /// <summary>Loads pictures in the background (ScreenPiece.Picture's), ahead of their use.</summary>
        public static void PreloadPictures(IEnumerable<string> paths)
        {
            foreach (var path in paths)
            {
                if (Pictures.ContainsKey(path) || !Loading.Add(path)) continue;
                var p = path;
                var req = Resources.LoadAsync<Texture2D>(p);
                req.completed += _ =>
                {
                    bool kept = Loading.Remove(p);
                    if (!(req.asset is Texture2D t)) return;
                    if (kept) { if (!Pictures.ContainsKey(p)) Pictures[p] = t; }
                    else if (!(Pictures.TryGetValue(p, out var have) && ReferenceEquals(have, t))) Resources.UnloadAsset(t);   // (let go meanwhile)
                };
            }
        }

        // pictures kept as bytes being decoded off the main thread (null: its bytes still being read)
        static readonly Dictionary<string, PngAhead> Ahead = new Dictionary<string, PngAhead>();
        static int _madeFrame = -1;

        /// <summary>(2026-12-08) Pictures kept as bytes (.png.bytes) decoded off the main thread (Ui/PngAhead), ahead of
        /// their use: LoadImage is 8-45 ms of the A15's main thread a picture. A piece showing one is hidden till it's done.</summary>
        public static void DecodeAhead(IEnumerable<string> paths)
        {
            foreach (var path in paths)
            {
                if (path == null || Pictures.ContainsKey(path) || Ahead.ContainsKey(path)) continue;
                var p = path;
                Ahead[p] = null;
                var req = Resources.LoadAsync<TextAsset>(p);
                req.completed += _ =>
                {
                    var b = req.asset as TextAsset;
                    if (!Ahead.TryGetValue(p, out var was) || was != null) { if (b != null) Resources.UnloadAsset(b); return; }   // (let go meanwhile)
                    if (b == null) { Ahead.Remove(p); return; }   // (not bytes: a texture, PictureOf's own way)
                    Ahead[p] = PngAhead.Start(b.bytes);
                    Resources.UnloadAsset(b);
                };
            }
        }

        /// <summary>Lets go of the pictures whose paths start with `prefix` (their part is over).</summary>
        public static void ForgetPictures(string prefix)
        {
            Loading.RemoveWhere(k => k.StartsWith(prefix, StringComparison.Ordinal));
            var gone = new List<string>();
            foreach (var kv in Ahead) if (kv.Key.StartsWith(prefix, StringComparison.Ordinal)) { kv.Value?.Drop(); gone.Add(kv.Key); }
            foreach (var k in gone) Ahead.Remove(k);
            gone.Clear();
            foreach (var kv in Pictures) if (kv.Key.StartsWith(prefix, StringComparison.Ordinal)) { if (Made.Remove(kv.Value)) UnityEngine.Object.Destroy(kv.Value); else Resources.UnloadAsset(kv.Value); gone.Add(kv.Key); }
            foreach (var k in gone) Pictures.Remove(k);
        }

        public void Show(List<ScreenPiece> list) => ShowSome(list, double.MaxValue);

        readonly System.Diagnostics.Stopwatch _drawClock = new System.Diagnostics.Stopwatch();

        /// <summary>Show, drawing new or changed pictures for at most `budgetMs` this call (at least one): the rest wait
        /// for the next call (one not drawn yet stays hidden, one being redrawn keeps its old picture). Returns how many
        /// of the list's pieces are drawn as the list has them, and how many there are: a loading screen's progress
        /// while a screen is first drawn behind it (2026-11-30, the Shop's).</summary>
        public (int ready, int total) ShowSome(List<ScreenPiece> list, double budgetMs)
        {
            var used = _used;
            used.Clear();
            int ready = 0;
            bool timed = budgetMs < double.MaxValue, drew = false;
            if (timed) _drawClock.Restart();
            for (int i = 0; i < list.Count; i++)
            {
                var p = list[i];
                int order = BaseOrder + 1 + i * 2;
                if (p.Slot && p.Rig != null) { PlaceRig(p, order); used.Add(p.Id); ready++; continue; }
                if (p.Slot && p.Live != null) { PlaceLive(p, order); used.Add(p.Id); ready++; continue; }
                if (p.Slot) { PlaceCreature(p, order); used.Add(p.Id); ready++; continue; }
                _pieces.TryGetValue(p.Id, out var piece);
                if (p.Solid != null)
                {
                    // one colour (a dim): a 1 x 1 texture stretched, set again only when the colour or the size changes
                    if (piece == null) _pieces[p.Id] = piece = UiPiece.Create(_root, p.Id, order);
                    var key = p.Solid + "|" + p.W + "x" + p.H;
                    if (!_shownSolid.TryGetValue(p.Id, out var wasKey) || wasKey != key) { piece.SetColor(p.Solid, p.W, p.H); _shownSolid[p.Id] = key; _shownPic.Remove(p.Id); }
                    piece.Order = order;
                    piece.Transform = p.Transform;
                    piece.Opacity = p.Opacity;
                    piece.Visible = !Hold;
                    piece.Apply();
                    used.Add(p.Id);
                    ready++;
                    continue;
                }
                if (p.Picture != null)
                {
                    // a picture shown as it is: its texture set when it changes (a frame of an animation), nothing drawn
                    if (piece == null) { _pieces[p.Id] = piece = UiPiece.Create(_root, p.Id, order); piece.NeverStaged = NeverStaged; }
                    var tex = PictureOf(p.Picture);
                    if (tex != null && (!_shownPic.TryGetValue(p.Id, out var was) || was != tex)) { piece.SetPicture(tex, p.W, p.H); _shownPic[p.Id] = tex; }
                    piece.Order = order;
                    piece.Transform = p.Transform;
                    piece.Opacity = p.Opacity;
                    if (p.Clip != null) piece.ClipDp(p.Clip[0], p.Clip[1], p.Clip[2], p.Clip[3], p.Clip[4]); else piece.ClipRadius = -1;
                    piece.Visible = !Hold && tex != null;
                    piece.Apply();
                    used.Add(p.Id);
                    ready++;
                    continue;
                }
                if (timed && drew && (piece == null || piece.Needs(p.Svg, p.W, p.H)) && _drawClock.Elapsed.TotalMilliseconds > budgetMs)
                {
                    if (piece != null) used.Add(p.Id);   // (being redrawn: the old picture stays up meanwhile)
                    continue;
                }
                if (timed && (piece == null || piece.Needs(p.Svg, p.W, p.H))) drew = true;
                ready++;
                if (piece == null) { _pieces[p.Id] = piece = UiPiece.Create(_root, p.Id, order); piece.NeverStaged = NeverStaged; }
                piece.Order = order;
                piece.KeepOnDevice = p.Keep;
                piece.SetSvg(p.Svg, p.W, p.H, p.Margin);
                piece.Transform = p.Transform;
                piece.Opacity = p.Opacity;
                piece.Sweep = p.Sweep;
                piece.Visible = !Hold;
                if (p.Clip != null) piece.ClipDp(p.Clip[0], p.Clip[1], p.Clip[2], p.Clip[3], p.Clip[4]); else piece.ClipRadius = -1;
                piece.Apply();
                used.Add(p.Id);
            }
            foreach (var kv in _pieces) if (!used.Contains(kv.Key)) kv.Value.Visible = false;
            if (_creature != null) _creature.gameObject.SetActive(_slotId != null && used.Contains(_slotId));
            foreach (var kv in _live) if (!used.Contains(kv.Key)) kv.Value.Hide();
            foreach (var kv in _rigs) if (!used.Contains(kv.Key)) kv.Value.Hide();
            return (ready, list.Count);
        }

        // the creatures a screen drives (RigSlot): one each by the piece's id, made again if its creature changes
        readonly Dictionary<string, SlotCreature> _rigs = new Dictionary<string, SlotCreature>();
        void PlaceRig(ScreenPiece p, int order)
        {
            if (_rigs.TryGetValue(p.Id, out var c) && c.Key != p.Rig.Key) { c.Destroy(); _rigs.Remove(p.Id); c = null; }
            if (c == null) _rigs[p.Id] = c = new SlotCreature(_root, p.Rig.Key, p.W, p.Rig.Later && Application.isPlaying);
            c.Sync(p.Rig, p.Transform, p.Opacity, order, Hold);
        }

        /// <summary>A driven creature moved to its piece's Transform now (after the rig's step, the frame's picture known: Air Hockey's
        /// paw on its mallet), nothing else of it touched.</summary>
        public void MoveRig(ScreenPiece p) { if (_rigs.TryGetValue(p.Id, out var c)) c.Move(p.Transform); }

        // a live creature slot (the chest unlock's hero): its rig made once per creature, synced every frame
        readonly Dictionary<string, HeroCreature> _live = new Dictionary<string, HeroCreature>();
        void PlaceLive(ScreenPiece p, int order)
        {
            if (_live.TryGetValue(p.Id, out var h) && h.Key != p.Live.Key) { h.Destroy(); _live.Remove(p.Id); h = null; }
            if (h == null) _live[p.Id] = h = new HeroCreature(_root, p.Live.Key);
            h.Sync(p.Live, p.Transform, p.Opacity, order);
        }

        // the creature in its box (dp -> page px), made again if its box changes
        void PlaceCreature(ScreenPiece p, int order)
        {
            _slotId = p.Id;   // (the feeding game's slot isn't called "mittens": its creature was never shown, 2026-12-01)
            if (_creatureFailed) return;
            float k = UiPiece.PxPerDp;
            var box = new Rect((float)p.Transform.E * k, (float)p.Transform.F * k, p.W * k, p.H * k);
            string key = p.SlotKey ?? "mittens";
            if (LaterCreature && Application.isPlaying && PerfLab.StagedOpen && (_creature == null || key != _creatureKey))
            {
                // (2026-12-01: mounted on the rig's thread while the frames go on, the one before shown till it's there: it was
                //  100-200 ms of the A15's frame as a screen opened, or a creature was picked)
                if (_coming == key) return;
                _coming = key;
                NativeRig.CreateLater(key, r =>
                {
                    if (_root == null || _coming != key) { r?.Dispose(); return; }
                    _coming = null;
                    if (r == null) { _creatureFailed = true; return; }
                    if (_creature != null) UnityEngine.Object.Destroy(_creature.gameObject);
                    Mount(r, key, box, order);
                });
                return;
            }
            if (_creature != null && (Mathf.Abs(box.x - _creatureBox.x) > 0.5f || Mathf.Abs(box.y - _creatureBox.y) > 0.5f || Mathf.Abs(box.width - _creatureBox.width) > 0.5f || key != _creatureKey))
            {
                if (Application.isPlaying) UnityEngine.Object.Destroy(_creature.gameObject); else UnityEngine.Object.DestroyImmediate(_creature.gameObject);
                _creature = null; CreatureRig = null;
            }
            if (_creature != null) { if (_creature.Order != order) _creature.Order = order; return; }
            var rig = Rigs.For(key);
            if (rig == null) { _creatureFailed = true; return; }
            Mount(rig, key, box, order);
        }
        void Mount(IRigFrames rig, string key, Rect box, int order)
        {
            _creature = CreatureView.Create(_root, rig, box, order);
            _creature.Failed = _ => { _creatureFailed = true; if (_creature != null) _creature.gameObject.SetActive(false); };
            _creatureBox = box; _creatureKey = key; CreatureRig = rig;
        }
        /// <summary>The slot's creature is mounted off the main thread (a moment later).</summary>
        public bool LaterCreature;
        /// <summary>It's there (or can't be).</summary>
        public bool CreatureReady => _coming == null && (_creature != null || _creatureFailed);
        string _coming, _slotId;

        /// <summary>The live creature in the slot (null until shown, or when it couldn't be made).</summary>
        public CreatureView Creature => _creature;
        /// <summary>Its frames (a NativeRig when the rig runs: Play, Gaze...), null without one.</summary>
        public IRigFrames CreatureRig { get; private set; }
        string _creatureKey;

        public void Dispose()
        {
            foreach (var h in _live.Values) h.Destroy();
            _live.Clear();
            foreach (var c in _rigs.Values) c.Destroy();
            _rigs.Clear();
            if (_root != null)
            {
                if (Application.isPlaying) UnityEngine.Object.Destroy(_root.gameObject);
                else UnityEngine.Object.DestroyImmediate(_root.gameObject);
            }
            _pieces.Clear();
        }

        // ---- the pointer ------------------------------------------------------------------------------------------
        public struct Pointer { public Vector2 Dp; public bool Down, Held, Up; }

        /// <summary>A pop-up over every screen (Screens/Daily/DailyPopup, 2026-12-15): a press that starts on it is its
        /// own (OverlayTap on release), and the screen reading Read() sees nothing of it.</summary>
        public static Func<Vector2, bool> OverlayHit;
        public static Action OverlayTap;
        static bool _overlayPress;

        /// <summary>The first touch (or the mouse) this frame, in dp from the screen's top-left.</summary>
        public static Pointer Read()
        {
            Vector2 pos;
            var r = new Pointer();
            if (Input.touchCount > 0)
            {
                var t = Input.GetTouch(0);
                pos = t.position;
                r.Down = t.phase == TouchPhase.Began;
                r.Up = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled;
                r.Held = !r.Up;
            }
            else
            {
                pos = Input.mousePosition;
                r.Down = Input.GetMouseButtonDown(0);
                r.Up = Input.GetMouseButtonUp(0);
                r.Held = Input.GetMouseButton(0);
            }
            float k = UiPiece.PxPerDp;
            r.Dp = new Vector2(pos.x / k, (Screen.height - pos.y) / k);
            if (r.Down) _overlayPress = OverlayHit != null && OverlayHit(r.Dp);
            if (_overlayPress)
            {
                if (r.Up) { _overlayPress = false; OverlayTap?.Invoke(); }
                return default;
            }
            return r;
        }
    }
}
