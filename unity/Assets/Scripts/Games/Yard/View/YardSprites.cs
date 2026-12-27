// A yard game's SVG layer drawn as pictures that move (2026-11-28): a game that moves its world under a camera (Slide &
// Splash: every frame a new transform on the world group, and its sled's shadow moving in it; Bounce Up: clouds,
// birds and stars each turned, scaled and slid every frame) redrew the whole world each frame (Slide: ~960 fills, ~95
// ms of the A15's GPU a frame: 9-11 fps; Bounce Up: 60 ms, 17 fps), as YardScreen's LayerRuns only saw its top-level
// children, and the one holding the world changed every frame.
//
// Here the layer is walked down the elements that change (a <g> whose content changes, to a few levels: its children
// each get its transform and the rest of its start tag around them) and cut into pictures in the layer's order:
//   - a run of elements that haven't changed lately (Settle frames): drawn once;
//   - an element whose start tag changes and whose content doesn't (a transform, an opacity: the world under the
//     camera, a cloud drifting, a star wobbling): drawn once at its scale, the picture moved, turned and faded on screen
//     as its transform and opacity say (as a browser moves a layer it has drawn);
//   - a run of elements whose content changes: drawn again each time, cut to what it covers (UiPiece.Crop).
// A picture is drawn in its own units (the element's, under its transforms), over what the frame shows of them and a
// quarter more round it; it's drawn again when its content changes, its scale moves more than 10% off the one it was
// drawn at, or the frame comes to show what it left out. Each picture is cut to the frame's rounded corners on screen
// (UiPiece.ClipRect: it moves, so it can't carry the frame's clip in its SVG). PerfLab yardsprites=0: LayerRuns.
//
// (2026-12-08, the user on Slide & Splash: "items have flashes meaning that they turn invisible for a second and then come
// back to be visible and also the sled itself sort of disappears") an element's picture changed with no picture ready to
// take its place: a still group of a scrolling world was keyed by its first and last element (one scrolling off its edge
// made a new key: a new YardWorldPic, nothing on screen till its shapes were made on their thread and its tiles drawn, 3
// a frame), an element that stopped changing went from a picture drawn at once into a still group not made yet, and a
// sprite (the sled) squashed for a while came back to a world picture let go meanwhile. Now (PerfLab yardkeep=0: as
// before) a still group's key is its first element's group of 8 and its turn in it (the same picture, its markup changed,
// keeps showing the old till the new is drawn); every segment knows its elements; a picture not used this frame stays on
// screen, moved as its group moved since, while an element it shows has nothing else showing it yet (KeepMax frames at
// most); and a world picture waits to drop elements while a new one that takes them over is still blank
// (YardWorldPic.HoldSwap). "[yardgap]" in the log every 300 frames: elements seen last frame and gone this one.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SquishSquad.Creatures.Js;
using SquishSquad.Ui;
using SquishSquad.Vector;
using UnityEngine;

namespace SquishSquad.Games.Yard.View
{
    sealed class YardSprites
    {
        internal const int Settle = 45; // frames without a change before an element counts as still (LayerRuns' too)
        const int MaxDepth = 4;         // levels walked down under a layer
        const int SpriteMin = 1200;     // chars: a moved element smaller than this is redrawn with its neighbours instead
        const int DescendMin = 2000;    // chars: a changing group smaller than this is redrawn whole
        const int DescendScroll = 500;  // ... in a scrolling world (its HUD: the speed dial, the progress bar, each on its own)
        const int HiddenLook = 20;      // frames between two looks inside a big hidden element
        const int MaxPieces = 16;       // per layer: past this, the rest is one run, redrawn as it changes (each picture
                                        // can be as big as the frame's view and more: 64 took the A15 past 2 GB on Slide)
        const double Grow = 0.2;        // the room drawn round what the frame shows, each side (of its size)
        const int PxStep = 128;         // a picture's px sizes rounded up to this: RenderBaked's MSAA target (4x colour and
                                        // depth, ~30 bytes a px) is a pooled temporary, one per size; sizes that changed
                                        // with every move of the camera left a new one in the pool each frame (2 GB on
                                        // Slide & Splash's sheet: the A15 killed the app)

        sealed class Node { public int Id; public string Full, Tag; public int Gt; public int StartAt, ContentAt, Seen, Born, HiddenAt, RunAt; public string RunKey, RunPath; public bool Down; public string Moved, MovedRest, MovedOpen, MovedClose, MovedKey, MovedPath; public int MovedAt; public string St, Rest; public Affine T; public bool SplitOk; public double SplitOp = 1;
            // (round 6, 2026-12-19) its start tag taken apart, kept while its markup is the same; a group's: its children's
            // list, and the tags and the path handed down to them, kept while what they're made of is the same
            public string LFull, LRest; public Affine LT; public double LOp; public bool LOk;
            public readonly List<V> Kids = new List<V>(); public string DOpen, DClose, DPath, DRest, COpen, CClose, CPath;
            // (2026-12-19) YardStamps: its look, what it was made of; when its content (its start tag's other attributes too)
            // last changed, and when it last changed a second time within Settle: a thing that changes once isn't changing
            public YardStamps.Kind Look; public string LookOf, LookRest; public int ChangedAt = -9999, BusyAt = -9999, StampAt = -9999;   // (StampAt: the last frame it was shown as one: it stays one, its picture in a still group would come later)
            public void Changed(int now) { if (now - ChangedAt < Settle) BusyAt = now; ChangedAt = now; }
            public bool Lift(string full, int gt) { if (!ReferenceEquals(full, LFull)) { LOk = Split(full, gt, out LT, out LRest, out LOp, true); LFull = full; } return LOk; }
            public void Down2(string open, string close, string path, string rest)
            {
                if (ReferenceEquals(open, DOpen) && ReferenceEquals(close, DClose) && ReferenceEquals(path, DPath) && ReferenceEquals(rest, DRest)) return;
                DOpen = open; DClose = close; DPath = path; DRest = rest;
                COpen = open + "<g" + rest + ">"; CClose = "</g>" + close; CPath = path + "." + Id + ":";
            }
        }
        sealed class RefEq : IEqualityComparer<object> { public new bool Equals(object a, object b) => ReferenceEquals(a, b); public int GetHashCode(object o) => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(o); }
        readonly Dictionary<object, Node> _nodes = new Dictionary<object, Node>(new RefEq());
        int _ids;

        struct Seg { public string Key, Markup, Open, Close, Path; public long Sig; public Affine M, PathM; public double Opacity; public bool Still, Small, Own, Moving, Stamps; public int IdA, IdN, NodeA, NodeN; }
        // (2026-12-19) the small things that move and don't change: quads of a look drawn once (YardStamps); a segment of them in
        // a row: IdA, IdN into _quads
        readonly YardStamps _stamps;
        struct StampAt { public YardStamps.Kind K; public Affine M; public double Px; public float Op; }
        readonly List<StampAt> _quads = new List<StampAt>();
        int _ahead;   // (looks made this frame for things not in view yet)
        static bool Stamps => SquishSquad.App.PerfLab.Stamps;
        // (Src, Open, Close, Sig: the run as last drawn, before any squash's wrapping: its markup, what was round it, its
        // elements' ids in order)
        sealed class Pic
        {
            public UiPiece P; public string Markup, Defs, DefsAll, Src, Open, Close; public long Sig; public double S0; public double Vx, Vy, Vw, Vh; public int Used; public bool Cut, Big;
            // (the handover) its elements, its group's path and place, the rest of its transform after the layer's
            public readonly List<int> Ids = new List<int>(); public string Path; public Affine PathM, X; public int KeptAt;
        }
        readonly Dictionary<string, Pic> _pics = new Dictionary<string, Pic>();
        // (2026-11-30) the still parts of a world moved under a camera (Slide & Splash): drawn in tiles as they come into view
        readonly Dictionary<string, YardWorldPic> _worlds = new Dictionary<string, YardWorldPic>();
        /// <summary>The game's world scrolls (Slide & Splash): its still parts are YardWorldPics, a big element its own, the
        /// small ones in groups of a few that stay the same groups as elements come and go.</summary>
        public bool Scrolls;
        const int BigElement = 4000;    // chars: an element of a scrolling world as big as this is a picture of its own
        static int OwnStill => SquishSquad.App.PerfLab.BigTurn ? BigElement : DescendScroll;   // chars: a still one (round 6, 2026-12-19: Slide's near wall, ~630-1,400 chars a chunk, was 3-6 chunks in one picture, made again at each chunk)
        const int OwnMoving = 800;      // chars: a changing one this big, one of its own
        const int GroupIds = 8;         // the small ones: a group ends at every 8th id (an element in or out changes one group)
        const int BornGroup = 64;       // ... but ones made in the same frame (a scene built at once: Slide's pool) stay one
                                        // group up to this many ids (2026-12-09: the pool scene's ~250 small elements were
                                        // ~40 groups, each its own tiled picture across the frame: ~130 tiles of 1 MB at 3
                                        // a frame, the pool blank for 1-2 s on the A15. PerfLab borngroup=0: as before)
        /// <summary>The game moves many small things each on its own (Bounce Up: 22 clouds, ~30 stars, each turned, scaled and slid
        /// every frame): each is a picture of its own, drawn once round its own middle and moved on screen, not a run of them all
        /// drawn again every frame (2026-11-30: ~5 ms of the A15's main thread, 30-57 at the worst).</summary>
        public bool Smalls;
        const int SmallMin = 100;       // chars
        const double SmallBox = 130;    // its units round its middle (past that: drawn as the others are)
        int MaxSegs => Scrolls ? 160 : Smalls ? 120 : MaxPieces;
        /// <summary>The elements' markup, written again as they change.</summary>
        public readonly DomKeep Keep = new DomKeep();
        readonly Transform _root;
        readonly List<Seg> _segs = new List<Seg>();
        // pictures (re)drawn since made: the loading cover over a move into a game (YardScreen) waits for these to settle
        public int Drew;
        public YardSprites(Transform root) { _root = root; _stamps = new YardStamps(root); }

        /// <summary>Layer `i`'s pictures this frame (its top-level elements `kids`), from sorting order `order` up.
        /// `defs`: every layer's shared defs; `defsFor` cuts them to what a picture uses; `layer` maps a layer piece's own
        /// dp (stage units × `suk`) to the screen's dp; `clip` the frame's rounded rectangle in world px.</summary>
        public void Layer(int i, List<V> kids, string defs, Func<string, string, string> defsFor, ref int order, Affine layer, double suk, Vector4 clip, float clipR)
        {
            int now = Time.frameCount;
            _segs.Clear(); _quads.Clear(); _nested.Clear(); _segIds.Clear(); _occ.Clear(); _taken.Clear(); _left.Clear();
            _curLayer = layer; _curSuk = suk;
            long pw = SquishSquad.App.PerfLog.Mark();   // (round 6: the walk and the drawing timed apart, Slide)
            while (_layerNames.Count <= i) _layerNames.Add("L" + _layerNames.Count);
            Walk(kids, Affine.Identity, "", "", 0, 1, now, _layerNames[i]);
            NameRuns(now);
            SquishSquad.App.PerfLog.Add("yard: sprites walk", pw);
            // (2026-12-09) the <defs> inside groups of every layer, the others' as last walked: Slide's pool keeps its
            // gradients in one inside its back layer, and its front layer's tubes use them too (drawn with no paint: the
            // pool's three tubes were never seen on the phone)
            string mine = _nested.Length > 0 ? _nested.ToString() : null;
            _nestedBy.TryGetValue(i, out var was);
            if (!string.Equals(was.defs, mine, StringComparison.Ordinal)) { _nestedAll = null; if (mine == null) _nestedBy.Remove(i); }
            if (mine != null) _nestedBy[i] = (was.defs != null && string.Equals(was.defs, mine, StringComparison.Ordinal) ? was.defs : mine, now);
            if (_nestedBy.Count > 0)
            {
                if (_nestedAll == null) { var sb = new StringBuilder(); foreach (var v in _nestedBy.Values) sb.Append(v.defs); _nestedAll = sb.ToString(); }
                // (2026-11-29) the same defs and nested defs as last time: the same string, seen unchanged by reference
                if (!ReferenceEquals(defs, _defsIn) || !ReferenceEquals(_nestedAll, _nestedIn)) { _defsIn = defs; _nestedIn = _nestedAll; _defsOut = defs + _nestedAll; }
                defs = _defsOut;
            }
            long pd = SquishSquad.App.PerfLog.Mark();
            int drew = _stamps.Drew;
            foreach (var s in _segs) if (s.Stamps) Stamp(s, defs, defsFor, ref order, layer, suk, clip, clipR); else Draw(s, defs, defsFor, ref order, layer, suk, clip, clipR, now);
            Drew += _stamps.Drew - drew;
            SquishSquad.App.PerfLog.Add("yard: sprites drawn", pd);
        }
        void Stamp(Seg s, string defs, Func<string, string, string> defsFor, ref int order, Affine layer, double suk, Vector4 clip, float clipR)
        {
            long p = SquishSquad.App.PerfLog.Mark();
            var to = layer * Affine.ScaleBy(suk, suk);
            for (int i = s.IdA; i < s.IdA + s.IdN; i++)
            {
                var q = _quads[i];
                _stamps.Quad(q.K, to * q.M, q.Px, q.Op, q.K.Url ? defsFor(defs, q.K.Markup) : "", ref order, clip, clipR);
            }
            _stamps.End(ref order, clip, clipR);
            SquishSquad.App.PerfLog.Add("yard: stamps", p);
        }

        readonly List<string> _layerNames = new List<string>();
        string _defsIn, _nestedIn, _defsOut, _nestedAll;
        readonly SortedDictionary<int, (string defs, int frame)> _nestedBy = new SortedDictionary<int, (string, int)>();

        /// <summary>An element's markup the caller already has this frame (YardScreen's &lt;defs&gt;): the walk takes it
        /// instead of serialising it again (2026-11-29).</summary>
        public void Given(object el, string markup) => _given[el] = markup;
        readonly Dictionary<object, string> _given = new Dictionary<object, string>(new RefEq());

        /// <summary>After every layer this frame: pictures not drawn are hidden, and let go after a few frames.</summary>
        /// <summary>`keep` (the intro's sheet up): what wasn't drawn this frame is hidden, not let go. (2026-12-08: the
        /// pictures drawn behind the sheet were let go 8 frames after, so PLAY drew them all again: Hoop Climb's 8, as big as
        /// the frame, 0.5-0.6 s of the A15's)</summary>
        /// <summary>Something in the last frame's view was still to be drawn.</summary>
        public bool Waiting;
        public void EndFrame(bool keep = false)
        {
            int now = Time.frameCount;
            _stamps.EndFrame(); _ahead = 0;
            if (!keep) _walked++;
            _given.Clear();
            // (a layer gone, or walked with no nested defs: its own go)
            if (!keep && _nestedBy.Count > 0)
            {
                List<int> old = null;
                foreach (var kv in _nestedBy) if (kv.Value.frame < now) (old ??= new List<int>()).Add(kv.Key);
                if (old != null) { foreach (var k in old) _nestedBy.Remove(k); _nestedAll = null; }
            }
            bool hand = Handover && !keep && Scrolls;
            bool blank = false, late = false;
            foreach (var w in _worlds.Values) if (w.Used == now && w.Blank) { blank = true; if (w.NowIds != null) late = true; }
            Waiting = blank;
            _keptIds.Clear();
            List<string> gone = null;
            foreach (var kv in _worlds)
            {
                var w = kv.Value;
                if (w.Used == now) continue;
                // (the handover: still on screen, moved with its group, while an element of it has nothing else showing it)
                if (hand && w.Visible && now - w.Used <= KeepMax && Wanted(w.NowIds, null) && Follow(w, now)) { w.KeptAt = now; Covers(w.NowIds, null); _nKept++; continue; }
                w.Hide();
                if (!keep && now - w.Used > 8) (gone ??= new List<string>()).Add(kv.Key);
            }
            if (gone != null) { foreach (var k in gone) { _worlds[k].Dispose(); _worlds.Remove(k); } gone = null; }
            YardWorldPic.Drawn = 0; YardWorldPic.Late = YardWorldPic.LateNow; YardWorldPic.LateNow = false;
            foreach (var kv in _pics)
            {
                var p = kv.Value;
                if (p.Used == now) continue;
                if (hand && p.P.Visible && now - p.Used <= KeepMax && Wanted(null, p.Ids) && Follow(p, now)) { p.KeptAt = now; Covers(null, p.Ids); _nKept++; continue; }
                p.P.Visible = false;
                if (!keep && now - p.Used > 8) (gone ??= new List<string>()).Add(kv.Key);   // (soon: each holds a texture as big as the view)
            }
            if (gone != null) foreach (var k in gone) { UnityEngine.Object.Destroy(_pics[k].P.gameObject); _pics.Remove(k); }
            // what the player saw go: elements on screen last frame (shown or kept), on none this frame
            if (Scrolls && !keep)
            {
                int v = 0;
                foreach (var id in _pend)
                {
                    if (_shownAt[id] == now || _coverNow[id] == now) continue;
                    if (_shownAt[id] == now - 1 || _coverAt[id] == now - 1) { v++; _shownAt[id] = 0; _coverAt[id] = 0; if (SquishSquad.App.PerfLab.GapSay) Say(id); }   // (counted once)
                }
                foreach (var id in _keptIds) _coverAt[id] = now;
                _nFrames++; _nVanish += v; if (v > 0) _nVanishFrames++; if (late) _nLate++;
                if (_nFrames >= 300)
                {
                    Debug.Log("[yardgap] " + (hand ? "keep" : "old") + ": " + _nFrames + " frames, " + _nVanish + " elements vanished in " + _nVanishFrames + " frames, " + _nKept
                        + " pictures kept a frame, " + YardWorldPic.HeldCount + " swaps held, tiles late in " + _nLate + " frames, " + _nNew + " new world pictures");
                    _nFrames = _nVanish = _nVanishFrames = _nKept = _nLate = _nNew = 0; YardWorldPic.HeldCount = 0;
                }
            }
            _pend.Clear();
            YardWorldPic.HoldSwap = hand && blank;
            if (now % 300 == 0)
            {
                List<string> oldPaths = null;
                foreach (var kv in _paths) if (now - kv.Value.Frame > 300) (oldPaths ??= new List<string>()).Add(kv.Key);
                if (oldPaths != null) foreach (var k in oldPaths) _paths.Remove(k);
                if (_keys.Count > 4096) _keys.Clear();
            }
            if (now % 300 == 0 && _runMarkup.Count > 0)
            {
                List<string> oldRuns = null;
                foreach (var kv in _runMarkup) if (now - kv.Value.frame > 300) (oldRuns ??= new List<string>()).Add(kv.Key);
                if (oldRuns != null) foreach (var k in oldRuns) _runMarkup.Remove(k);
            }
            if (now % 300 == 0)
            {
                Keep.Trim(now, 300);
                List<object> old = null;
                foreach (var kv in _nodes) if (now - kv.Value.Seen > 300) (old ??= new List<object>()).Add(kv.Key);
                if (old != null) foreach (var k in old) _nodes.Remove(k);
            }
        }

        /// <summary>(YardScreen.Prepare: drawn behind the sheet) a picture a frame: one that has to wait says so (Pending) and
        /// isn't shown.</summary>
        public static bool Held, Pending;
        /// <summary>Everything drawn this frame hidden again (drawn behind the sheet: YardScreen.Prepare).</summary>
        public void HideAll()
        {
            foreach (var p in _pics.Values) p.P.Visible = false;
            foreach (var w in _worlds.Values) w.Hide();
            _stamps.HideAll();
        }

        public void Clear()
        {
            foreach (var p in _pics.Values) if (p.P != null) UnityEngine.Object.Destroy(p.P.gameObject);
            foreach (var w in _worlds.Values) w.Dispose();
            _worlds.Clear(); YardWorldPic.DropSpares(); _stamps.Clear();
            _pics.Clear(); _nodes.Clear(); _given.Clear(); Keep.Clear();
            _paths.Clear(); _keys.Clear(); _pend.Clear(); _keptIds.Clear(); YardWorldPic.HoldSwap = false;
            _defsIn = _nestedIn = _defsOut = _nestedAll = null; _nestedBy.Clear();
        }

        // ---- the handover (2026-12-08) ----
        static bool Handover => SquishSquad.App.PerfLab.YardKeep;
        static bool YoungSmall => SquishSquad.App.PerfLab.YoungSmall;
        static bool StillSprites => SquishSquad.App.PerfLab.StillSprites;
        static bool BornGroups => SquishSquad.App.PerfLab.BornGroup;
        int _walked;   // (frames walked: the first one's elements are the world as it starts)
        static int KeepMax => SquishSquad.App.PerfLab.HalfShown ? 30 : 120;   // frames a picture no longer used can stay on screen for its elements
        sealed class PathRec { public Affine M, Layer; public double Suk; public int Frame; }
        readonly Dictionary<string, PathRec> _paths = new Dictionary<string, PathRec>();
        Affine _curLayer = Affine.Identity; double _curSuk = 1;
        readonly List<int> _segIds = new List<int>();          // this layer's segments' elements (Seg.IdA, IdN)
        readonly List<int> _pend = new List<int>();            // elements whose own picture doesn't show them yet, this frame
        readonly List<int> _keptIds = new List<int>();
        int[] _shownAt = new int[512], _pendAt = new int[512], _coverAt = new int[512], _coverNow = new int[512];
        int _nFrames, _nVanish, _nVanishFrames, _nKept, _nLate, _nNew;
        readonly Dictionary<(string, int), int> _occ = new Dictionary<(string, int), int>();
        readonly Dictionary<(string, int, int), string> _keys = new Dictionary<(string, int, int), string>();

        void Fit(int id)
        {
            if (id < _shownAt.Length) return;
            int n = _shownAt.Length; while (n <= id) n *= 2;
            Array.Resize(ref _shownAt, n); Array.Resize(ref _pendAt, n); Array.Resize(ref _coverAt, n); Array.Resize(ref _coverNow, n);
        }
        // (PerfLab gapsay=1: each element that vanished, by name: its markup's start, the picture it waits for and why)
        readonly Dictionary<int, string> _why = new Dictionary<int, string>();
        void Say(int id)
        {
            string what = "?"; foreach (var n in _nodes.Values) if (n.Id == id) { what = n.Full == null ? "" : n.Full.Length + " ch " + n.Full.Substring(0, Math.Min(150, n.Full.Length)); break; }
            _why.TryGetValue(id, out var why);
            Debug.Log("[yardgone] f" + Time.frameCount + " e" + id + " waits for " + why + ": " + what);
        }
        void Shown(int id) { Fit(id); _shownAt[id] = Time.frameCount; }
        void Pend(int id) { Fit(id); _pendAt[id] = Time.frameCount; _pend.Add(id); }
        // (an old picture is wanted while one of its elements is pending and shown by nothing this frame)
        bool Wanted(int[] a, List<int> l)
        {
            int now = Time.frameCount;
            if (a != null) { foreach (var id in a) if (id < _pendAt.Length && _pendAt[id] == now && _shownAt[id] != now) return true; }
            else if (l != null) foreach (var id in l) if (id < _pendAt.Length && _pendAt[id] == now && _shownAt[id] != now) return true;
            return false;
        }
        void Covers(int[] a, List<int> l)
        {
            int now = Time.frameCount;
            if (a != null) foreach (var id in a) { Fit(id); _coverNow[id] = now; _keptIds.Add(id); }
            if (l != null) foreach (var id in l) { Fit(id); _coverNow[id] = now; _keptIds.Add(id); }
        }
        // (moved as its group moved since it was drawn: false if its group isn't there this frame)
        bool Follow(YardWorldPic w, int now)
        {
            if (w.Path == null || !_paths.TryGetValue(w.Path, out var pr) || pr.Frame != now) return false;
            var m = pr.M * w.PathM.Inverse() * w.M;
            var inv = m.Inverse();
            var vis = SquishSquad.Vector.Box.Empty;
            vis.Add(inv.Apply(new Vec2(0, 0))); vis.Add(inv.Apply(new Vec2(780, 0))); vis.Add(inv.Apply(new Vec2(780, 360))); vis.Add(inv.Apply(new Vec2(0, 360)));
            w.Follow(pr.Layer * Affine.ScaleBy(pr.Suk, pr.Suk) * m, vis);
            return true;
        }
        bool Follow(Pic p, int now)
        {
            if (p.Path == null || !_paths.TryGetValue(p.Path, out var pr) || pr.Frame != now) return false;
            p.P.Transform = pr.Layer * Affine.ScaleBy(pr.Suk, pr.Suk) * (pr.M * p.PathM.Inverse()) * p.X;
            return true;
        }
        // a still group's key in a scrolling world: its first element's group of GroupIds and its turn among this frame's
        // runs from that group (the same key as its elements come and go)
        string StillKey(string path, int group)
        {
            _occ.TryGetValue((path, group), out int k); _occ[(path, group)] = k + 1;
            if (!_keys.TryGetValue((path, group, k), out var key)) _keys[(path, group, k)] = key = path + "s" + group + "#" + k;
            return key;
        }

        // a big one's, alone in its picture: its own (round 6, 2026-12-19: by its turn in its group as the others, so when the
        // hill's first chunk went, each chunk after it took the picture of the one before: its tiles all drawn again, and the old
        // ones let go before the new were there. PerfLab bigturn=1: as before)
        string BigKey(string path, int id)
        {
            if (!_keys.TryGetValue((path, -id, 0), out var key)) _keys[(path, -id, 0)] = key = path + "b" + id;
            return key;
        }

        // a changing run's key in a scrolling world: the one its elements had last frame (round 6, 2026-12-19: it was its first
        // and last elements', so each of Slide & Splash's drops that came or went made the run a new picture, its texture as
        // big as the frame: ~2,200 in a ride, each kept 8 frames. PerfLab runkeep=0: as before)
        // (a run one of whose elements went to another picture this frame, a drop that settled into a still group, is a new one
        // as before: the old picture stays up while the element has nothing else showing it, EndFrame's handover)
        void NameRuns(int now)
        {
            for (int i = 0; i < _segs.Count; i++)
            {
                var s = _segs[i];
                if (s.NodeN == 0) continue;
                string key = null;
                for (int k = s.NodeA; k < s.NodeA + s.NodeN && key == null; k++) { var n = _movNodes[k]; if (n.RunKey != null && n.RunAt == now - 1 && ReferenceEquals(n.RunPath, s.Path) && !_taken.Contains(n.RunKey) && !_left.Contains(n.RunKey)) key = n.RunKey; }
                if (key == null) { key = s.Path + "m" + _movNodes[s.NodeA].Id + "-" + _movNodes[s.NodeA + s.NodeN - 1].Id; while (_taken.Contains(key) || _left.Contains(key)) key += "'"; }
                _taken.Add(key);
                for (int k = s.NodeA; k < s.NodeA + s.NodeN; k++) { var n = _movNodes[k]; n.RunKey = key; n.RunAt = now; n.RunPath = s.Path; }
                s.Key = key; _segs[i] = s;
            }
            _movNodes.Clear();
        }
        string LastKey(string path, int now)
        {
            foreach (var n in _runNodes) if (n.RunKey != null && n.RunAt == now - 1 && ReferenceEquals(n.RunPath, path)) return n.RunKey;
            return null;
        }
        void Left(Node n, int now) { if (n.RunKey != null && n.RunAt == now - 1) _left.Add(n.RunKey); }
        readonly List<Node> _runNodes = new List<Node>(), _movNodes = new List<Node>();
        readonly HashSet<string> _taken = new HashSet<string>(), _left = new HashSet<string>();

        // ---- the walk: the layer cut into pictures ----
        readonly StringBuilder _run = new StringBuilder();
        readonly StringBuilder _nested = new StringBuilder();   // <defs> inside the groups walked into, this frame
        // (2026-11-29) a run's elements' markup, kept until its end: a run of the same elements as last frame, none of them
        // changed and the same tags round them, takes its markup as it was drawn instead of being built again (each still
        // run, the whole world of Slide & Splash, was copied twice a frame to be found unchanged)
        readonly List<string> _runParts = new List<string>();
        readonly Dictionary<string, (string markup, string open, string close, long sig, int frame)> _runMarkup = new Dictionary<string, (string, string, string, long, int)>();
        void Walk(List<V> kids, Affine M, string open, string close, int depth, double opacity, int now, string path)
        {
            int runA = -1, runB = -1, runIds = 0, runBorn = -1; bool runMoving = false, runDirty = false; long sig = 17;
            _runParts.Clear(); _runNodes.Clear();
            if (!_paths.TryGetValue(path, out var pr)) _paths[path] = pr = new PathRec();
            pr.M = M; pr.Layer = _curLayer; pr.Suk = _curSuk; pr.Frame = now;
            void Flush()
            {
                if (runA < 0) return;
                string key = Scrolls && !runMoving && Handover ? (_runParts.Count == 1 && _runParts[0].Length >= OwnStill && !SquishSquad.App.PerfLab.BigTurn ? BigKey(path, runA) : StillKey(path, (runA - 1) / GroupIds))
                    : Scrolls && runMoving && SquishSquad.App.PerfLab.RunKeep ? LastKey(path, now) ?? "" : path + (runMoving ? "m" : "s") + runA + "-" + runB, markup = null;
                if (!runDirty && Scrolls && _runMarkup.TryGetValue(key, out var rm) && rm.sig == sig && rm.frame >= now - 1 && string.Equals(rm.open, open, StringComparison.Ordinal) && string.Equals(rm.close, close, StringComparison.Ordinal)) markup = rm.markup;
                else if (!runDirty && _pics.TryGetValue(key, out var was) && was.Used == now - 1 && was.Src != null && was.Sig == sig
                    && string.Equals(was.Open, open, StringComparison.Ordinal) && string.Equals(was.Close, close, StringComparison.Ordinal)) markup = was.Src;
                if (markup == null)
                {
                    _run.Clear(); _run.Append(open); foreach (var x in _runParts) _run.Append(x); _run.Append(close);
                    markup = _run.ToString();
                }
                if (Scrolls) _runMarkup[key] = (markup, open, close, sig, now);
                int nodesAt = _movNodes.Count; bool late = Scrolls && runMoving && SquishSquad.App.PerfLab.RunKeep;
                if (late) { _movNodes.AddRange(_runNodes); if (key.Length == 0) key = path + "m" + runA + "-" + runB; }
                else foreach (var x in _runNodes) Left(x, now);
                _segs.Add(new Seg { NodeA = nodesAt, NodeN = late ? _runNodes.Count : 0, Key = key, Markup = markup, Open = open, Close = close, Sig = sig, M = M, Opacity = opacity, Still = !runMoving, Moving = runMoving, Path = path, PathM = M, IdA = runIds, IdN = _segIds.Count - runIds });
                runA = -1; runDirty = false; sig = 17; _runParts.Clear(); _runNodes.Clear();
            }
            for (int k = 0; k < kids.Count; k++)
            {
                var el = kids[k];
                // (round 6, 2026-12-19) a big element with display: none: not read, not drawn. Slide & Splash's grass world is
                // hidden till the hill's end and moved every frame: ~85 KB of text a frame written out, made into shapes and
                // drawn into a picture of nothing. Its inside is looked at every HiddenLook frames, so that it's known to be
                // still or changing when it's shown. PerfLab hiddenskip=0: as before.
                bool known = _nodes.TryGetValue(el.O, out var dn);
                if (known && dn.Full != null && dn.Full.Length >= DescendMin && SquishSquad.App.PerfLab.HiddenSkip && DomKeep.Hidden(el))
                {
                    Flush();
                    if (!dn.Down && now - dn.HiddenAt >= HiddenLook)
                    {
                        var h = Keep.Markup(el, now); int g = h.IndexOf('>'), c = h.Length - g;
                        if (!ReferenceEquals(h, dn.Full) && (c != dn.Full.Length - dn.Gt || string.CompareOrdinal(h, g, dn.Full, dn.Gt, c) != 0)) dn.ContentAt = now;
                        dn.Full = h; dn.Gt = g; dn.HiddenAt = now;
                    }
                    dn.Seen = dn.StartAt = now;
                    continue;
                }
                // (2026-12-19) a small hidden one (the pool's drops, 140 of them, shown as they fly): nothing to draw, and no change of
                // a picture it's grouped in as it comes and goes
                if (known && Stamps && Scrolls && dn.Full != null && dn.Full.Length < DescendMin && !dn.Down && DomKeep.Hidden(el)) { Left(dn, now); dn.Seen = now; continue; }
                // a group walked into before: only its start tag (its children are read on their own)
                if (known && dn.Down && _segs.Count < MaxSegs)
                {
                    string st = Dom.StartTag(el, dn.St);
                    dn.Seen = now;
                    // (its start tag split as last frame's when it's the same tag)
                    if (!string.Equals(st, dn.St, StringComparison.Ordinal)) { dn.St = st; dn.SplitOk = Split(st, st.Length - 1, out dn.T, out dn.Rest, out dn.SplitOp, Each(st, st.Length - 1)); }
                    if (dn.SplitOk)
                    {
                        Flush();
                        dn.Down2(open, close, path, dn.Rest); DomKeep.Kids(el, dn.Kids);
                        Walk(dn.Kids, M * dn.T, dn.COpen, dn.CClose, depth + 1, opacity * dn.SplitOp, now, dn.CPath);
                        continue;
                    }
                    dn.Down = false;
                }
                if (!_given.TryGetValue(el.O, out var full)) full = Keep.Markup(el, now);
                if (!known && Stamps && Scrolls && full.Length < DescendMin && DomKeep.Hidden(el)) continue;
                // (a still element of the same markup: where its start tag ends, its tag, as they were)
                int gt = dn != null && ReferenceEquals(dn.Full, full) ? dn.Gt : full.IndexOf('>');
                bool dirty = true;
                var n = dn; bool as1 = n != null && ReferenceEquals(full, n.Full);
                // (a scrolling world's new element counts as still at once, so the world in view is tiled from the start; but not
                // a small one that comes later (Slide's spray drops, 1-3 every 4 frames, gone before they'd settle: each changed
                // a tiled group and its tiles, which starved the chute's own: holes in it): it's moving till it has settled,
                // PerfLab youngsmall=0 as before)
                // (round 6, 2026-12-19, the user: "items disappear or vanish" in the sled game: only those under DescendScroll. A log,
                //  ~700 chars, was moving when new, so it was walked into as a changing group; its parts settled into tiled pictures,
                //  and as you passed it the game moves it from in front of you to behind you: new pictures, nothing in them till their
                //  shapes and tiles were made, and no log beside the sled. Now it's one picture of its own from the start, drawn in
                //  the frame it's moved in. PerfLab younglog=1: as before)
                if (n == null) { bool still = Scrolls && !(YoungSmall && _walked > 1 && full.Length < (SquishSquad.App.PerfLab.YoungLog ? SpriteMin : DescendScroll)); _nodes[el.O] = n = new Node { Id = ++_ids, Born = now, StartAt = still ? now - Settle : now, ContentAt = still ? now - Settle : now, Full = full, Gt = gt, LookRest = null }; }
                else
                {
                    bool as0 = ReferenceEquals(full, n.Full);   // (DomKeep: nothing in it changed)
                    bool startSame = as0 || (n.Gt == gt && string.CompareOrdinal(full, 0, n.Full, 0, gt) == 0);
                    int cl = full.Length - gt;
                    bool contentSame = as0 || (cl == n.Full.Length - n.Gt && string.CompareOrdinal(full, gt, n.Full, n.Gt, cl) == 0);
                    if (!startSame) n.StartAt = now;
                    if (!contentSame) { n.ContentAt = now; n.Changed(now); }
                    dirty = !startSame || !contentSame || n.Seen != now - 1;
                    n.Full = full; n.Gt = gt;
                }
                n.Seen = now;
                bool cm = now - n.ContentAt < Settle, sm = now - n.StartAt < Settle;
                bool room = _segs.Count < MaxSegs;
                string tag = as1 && n.Tag != null ? n.Tag : (n.Tag = TagOf(full));
                if (tag == "defs" && depth > 0) { _nested.Append(full, gt + 1, Math.Max(0, full.Length - gt - 1 - 7)); if (Stamps && Scrolls) { Left(n, now); continue; } }   // (its inside: "</defs>" off; itself it draws nothing)
                // (2026-12-19) faded out: nothing to draw (the splash's pieces wait so)
                if (Stamps && Scrolls && !n.Down && full.Length < BigElement && full.IndexOf("opacity=\"0\"", 0, gt, StringComparison.Ordinal) >= 0 && n.Lift(full, gt) && n.LOp <= 0) { Left(n, now); continue; }
                // (2026-12-19) a small one that moves or fades and doesn't change (changing once isn't: a drop given its size as it's
                // thrown): a quad of its look, drawn once (YardStamps)
                if (Stamps && Scrolls && room && !n.Down && full.Length < BigElement && now - n.BusyAt >= Settle && tag != "defs" && !(tag == "g" && Each(full, gt)) && full.IndexOf("transform-origin", StringComparison.Ordinal) < 0
                    && n.Lift(full, gt) && ((sm && n.StartAt != n.Born) || n.StampAt == now - 1 || n.LT.A != 1 || n.LT.B != 0 || n.LT.C != 0 || n.LT.D != 1 || n.LT.E != 0 || n.LT.F != 0))
                {
                    if (!ReferenceEquals(n.LRest, n.LookRest) && n.LookRest != null && n.LRest != n.LookRest) n.Changed(now);
                    n.LookRest = n.LRest;
                    if (now - n.BusyAt >= Settle)
                    {
                        var m = M * n.LT; double ax = Math.Sqrt(m.A * m.A + m.B * m.B), ay = Math.Sqrt(m.C * m.C + m.D * m.D), px = Math.Max(ax, ay) * _curSuk * UiPiece.PxPerDp, op1 = opacity * n.LOp;
                        if (n.Look == null || n.ContentAt > n.MovedAt || n.MovedRest != n.LRest || n.MovedOpen != open || n.MovedClose != close)
                        {
                            // (off the frame and new: its look made ahead, one a frame)
                            var at0 = m.Apply(new Vec2(0, 0)); bool far = at0.X < -200 || at0.X > 980 || at0.Y < -200 || at0.Y > 560;
                            if (op1 <= 0.002 || px < 1e-3 || (far && _ahead > 0)) { Left(n, now); continue; }
                            if (far) _ahead++;
                            n.Moved = open + "<" + tag + n.LRest + ">" + full.Substring(gt + 1) + close;
                            n.MovedAt = now; n.MovedRest = n.LRest; n.MovedOpen = open; n.MovedClose = close;
                            n.Look = _stamps.Of(n.Moved, px);
                        }
                        if (!n.Look.TooBig)
                        {
                            Left(n, now); n.StampAt = now;
                            if (n.Look.Empty || op1 <= 0.002 || px < 1e-3) continue;
                            // out of the frame: nothing to draw
                            var u = n.Look.Units; var bx = SquishSquad.Vector.Box.Empty;
                            bx.Add(m.Apply(new Vec2(u.X0, u.Y0))); bx.Add(m.Apply(new Vec2(u.X1, u.Y0))); bx.Add(m.Apply(new Vec2(u.X1, u.Y1))); bx.Add(m.Apply(new Vec2(u.X0, u.Y1)));
                            if (bx.X1 < -20 || bx.X0 > 800 || bx.Y1 < -20 || bx.Y0 > 380) continue;
                            Flush();
                            _quads.Add(new StampAt { K = n.Look, M = m, Px = px, Op = (float)op1 });
                            if (_segs.Count > 0 && _segs[_segs.Count - 1].Stamps) { var last = _segs[_segs.Count - 1]; last.IdN++; _segs[_segs.Count - 1] = last; }
                            else _segs.Add(new Seg { Key = "stamps", Markup = "", Open = "", Close = "", Path = path, Stamps = true, IdA = _quads.Count - 1, IdN = 1 });
                            Shown(n.Id);
                            continue;
                        }
                    }
                }
                // a changing group: its children each on their own (it stays walked into once it has been)
                // (2026-12-20) a group that says data-fade="each": always walked into, its opacity given to each of its children.
                // Slide & Splash's near lawn (flowers, trees, fences: ~25 KB) fades in over 4 s of the way down, and a group
                // that fades is one picture: it was drawn again at each step of it, its shapes waited for (13-38 ms, 5-9 s
                // into every ride on the Galaxy A16)
                bool each = Scrolls && Stamps && tag == "g" && depth < MaxDepth && Each(full, gt);
                if (room && tag == "g" && depth < MaxDepth && (each || n.Down || (cm && full.Length >= (Scrolls ? Stamps && now - n.BusyAt < Settle ? 60 : DescendScroll : DescendMin))) && Split(full, gt, out var T, out var rest, out double op, each))
                {
                    n.Down = true; Left(n, now);
                    Flush();
                    n.Down2(open, close, path, rest); DomKeep.Kids(el, n.Kids);
                    Walk(n.Kids, M * T, n.COpen, n.CClose, depth + 1, opacity * op, now, n.CPath);
                    continue;
                }
                // (2026-12-08) a scrolling world's small still thing placed by its own transform (Slide's trees, flowers,
                // fences, logs, puddles, boosts: sorted by depth among each other, they come and go with the chunks of the
                // hill): drawn once round its own middle and moved with the world, as a moved one is, not grouped with its
                // neighbours into tiled world pictures (each one in or out changed a group and its tiles, which ran out of
                // the frame's budget: holes in the chute). Far off the frame: not drawn till it comes near. PerfLab
                // stillsprites=0: as before.
                // (round 6, 2026-12-19: the sled's shadow, one ellipse moved each frame, was drawn once and moved like this too: 756
                // -> 456 pictures redrawn per 300 frames on the PC, and no difference on the Galaxy A16 in four A/B pairs: taken out)
                bool own = false; T = default; rest = null; op = 1;
                if (room && Scrolls && StillSprites && !cm && !sm && full.Length >= SmallMin && full.Length < BigElement && n.Lift(full, gt) && (n.LT.E != 0 || n.LT.F != 0))
                {
                    T = n.LT; rest = n.LRest; op = n.LOp;
                    var at = (M * T).Apply(new Vec2(0, 0)); double mg = SmallBox * 1.5 * M.Scale;
                    if (at.X < -mg || at.X > 780 + mg || at.Y < -mg || at.Y > 360 + mg) { Flush(); n.Seen = now; continue; }
                    own = true;
                }
                // moved, not changed: one picture, moved on screen
                if (own || (room && !cm && sm && !(Stamps && Scrolls && now - n.BusyAt < Settle) /* (its start tag's other attributes change: a path's d) */ && full.Length >= (Smalls ? SmallMin : SpriteMin) && n.Lift(full, gt)))
                {
                    T = n.LT; rest = n.LRest; op = n.LOp;
                    Flush();
                    // (2026-11-30: the same content in the same tags: the text as it was built)
                    if (n.Moved == null || n.ContentAt > n.MovedAt || n.MovedRest != rest || n.MovedOpen != open || n.MovedClose != close)
                    {
                        n.Moved = open + "<" + tag + rest + ">" + full.Substring(gt + 1) + close;
                        n.MovedAt = now; n.MovedRest = rest; n.MovedOpen = open; n.MovedClose = close;
                    }
                    if (n.MovedKey == null || n.MovedPath != path) { n.MovedPath = path; n.MovedKey = path + "e" + n.Id; }
                    _segIds.Add(n.Id); Left(n, now);
                    _segs.Add(new Seg { Key = n.MovedKey, Markup = n.Moved, M = M * T, Opacity = opacity * op, Small = own || full.Length < SpriteMin, Own = own, Path = path, PathM = M, IdA = _segIds.Count - 1, IdN = 1 });
                    continue;
                }
                bool moving = cm || sm || !room;   // (out of room: one run from here on, not one per change of kind)
                // (a changing one of some size too: the HUD drawn again each frame shouldn't take the drops round the rider with it)
                bool big = Scrolls && full.Length >= (moving ? (Stamps ? 4 * BigElement : OwnMoving) : OwnStill);
                if (runA >= 0 && (moving != runMoving || big)) Flush();
                if (runA < 0) { runA = n.Id; runMoving = moving; runIds = _segIds.Count; runBorn = n.Born; }
                runB = n.Id;
                _runParts.Add(full); _runNodes.Add(n); _segIds.Add(n.Id); runDirty |= dirty; sig = sig * 1000003 + n.Id;
                if (big || (Scrolls && !moving && n.Id % GroupIds == 0 && !(BornGroups && n.Born == runBorn && n.Id - runA < BornGroup))) Flush();
            }
            Flush();
        }

        static bool Each(string full, int gt) => full.IndexOf("data-fade=\"each\"", 0, gt, StringComparison.Ordinal) >= 0;
        static string TagOf(string full)
        {
            int i = 1; while (i < full.Length && full[i] != ' ' && full[i] != '>') i++;
            return full.Substring(1, i - 1);
        }

        // An element's start tag split into its transform (T), its opacity (`lift`: taken out, the picture fades instead;
        // walking into a group: none allowed, nor a filter or a mask, which work on the whole group) and the rest of its
        // attributes (" a=\"..\" ..."), which stay round its content. False: it can't be (a style other than opacity, a
        // transform it doesn't know).
        static bool Split(string full, int gt, out Affine T, out string rest, out double opacity, bool lift)
        {
            T = Affine.Identity; rest = ""; opacity = 1;
            // (2026-11-30: read in place; a regular expression's matches over each moved element's start tag each frame)
            var sb = _rest; sb.Clear();
            for (int at = 0; at < gt;)
            {
                if (!char.IsWhiteSpace(full[at])) { at++; continue; }
                int ka = at + 1, kb = ka;
                while (kb < gt && (char.IsLetterOrDigit(full[kb]) || full[kb] == '_' || full[kb] == ':' || full[kb] == '-')) kb++;
                if (kb == ka || kb + 1 >= gt || full[kb] != '=' || full[kb + 1] != '"') { at++; continue; }
                int vb = full.IndexOf('"', kb + 2, gt - kb - 2);
                if (vb < 0) { at++; continue; }
                at = vb + 1;
                string k = SvgMarkup.Part(full, ka, kb - ka), v = SvgMarkup.Part(full, kb + 2, vb - kb - 2);
                if (k == "transform") { if (!TryTransform(v, out T)) return false; continue; }
                if (k == "opacity")
                {
                    if (!double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var o)) return false;
                    if (!lift && o < 1) return false;
                    opacity *= o; continue;
                }
                if (k == "style")
                {
                    // only opacity (the serializer's "opacity: 1;"), or nothing
                    var s = v.Trim();
                    if (s.Length == 0) continue;
                    if (!s.StartsWith("opacity:", StringComparison.Ordinal) || s.IndexOf(';') != s.Length - 1) return false;
                    if (!double.TryParse(s.Substring(8, s.Length - 9).Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var o)) return false;
                    if (!lift && o < 1) return false;
                    opacity *= o; continue;
                }
                if (!lift && (k == "filter" || k == "mask" || k == "clip-path")) return false;
                sb.Append(' ').Append(k).Append("=\"").Append(v).Append('"');
            }
            rest = sb.Length == 0 ? "" : sb.Length <= 64 ? Small(sb) : sb.ToString();
            return true;
        }
        static readonly StringBuilder _rest = new StringBuilder();
        static readonly string[] _smalls = new string[256];
        // (the rest of a tag's attributes, the same text each frame)
        static string Small(StringBuilder sb)
        {
            uint h = 2166136261; for (int i = 0; i < sb.Length; i++) h = (h ^ sb[i]) * 16777619;
            int at = (int)((h ^ (h >> 15)) & 255);
            var was = _smalls[at];
            bool same = was != null && was.Length == sb.Length;
            for (int i = 0; same && i < was.Length; i++) same = was[i] == sb[i];
            return same ? was : _smalls[at] = sb.ToString();
        }
        static bool TryTransform(string v, out Affine T)
        {
            T = Affine.Identity;
            try { T = Affine.Parse(v); return true; } catch (Exception) { return false; }
        }

        // ---- a picture on screen ----
        void Draw(Seg s, string defs, Func<string, string, string> defsFor, ref int order, Affine layer, double suk, Vector4 clip, float clipR, int now)
        {
            // (2026-11-30) a still part of a scrolling world: its tiles
            if (Scrolls && s.Still && SquishSquad.App.PerfLab.WorldTiles)
            {
                double wx = Math.Sqrt(s.M.A * s.M.A + s.M.B * s.M.B), wy = Math.Sqrt(s.M.C * s.M.C + s.M.D * s.M.D);
                if (wx > 1e-6 && Math.Abs(wx / wy - 1) < 0.02)
                {
                    if (!_worlds.TryGetValue(s.Key, out var w)) { _worlds[s.Key] = w = new YardWorldPic(_root, "yard world " + s.Key); _nNew++; }
                    w.Used = now;
                    if (!ReferenceEquals(w.Src, s.Markup) || !ReferenceEquals(w.SrcDefs, defs)) { w.Src = s.Markup; w.SrcDefs = defs; w.DefsUsed = defsFor(defs, s.Markup); }
                    long ps = SquishSquad.App.PerfLog.Mark();   // (round 6: Slide's drawing split up)
                    w.Show(s.Markup, w.DefsUsed, wx * suk * UiPiece.PxPerDp, _segIds, s.IdA, s.IdN);
                    SquishSquad.App.PerfLog.Add("yard: world show", ps);
                    var winv = s.M.Inverse();
                    var wv = SquishSquad.Vector.Box.Empty;
                    wv.Add(winv.Apply(new Vec2(0, 0))); wv.Add(winv.Apply(new Vec2(780, 0))); wv.Add(winv.Apply(new Vec2(780, 360))); wv.Add(winv.Apply(new Vec2(0, 360)));
                    long pp = SquishSquad.App.PerfLog.Mark();
                    w.Place(layer * Affine.ScaleBy(suk, suk) * s.M, wv, order++, (float)s.Opacity, clip, clipR);
                    SquishSquad.App.PerfLog.Add("yard: world place", pp);
                    w.Path = s.Path; w.PathM = s.PathM; w.M = s.M;
                    // (what it shows: its drawn set's elements; the segment's others wait for it)
                    // (round 6, 2026-12-19, the user: "items disappear ... data not rendering in enough time": and only once every tile of
                    //  it in view is there. It said so from its first three, the old picture was let go, and the slide's near wall
                    //  was a hole for 1-60 frames, 24-29 times a minute. PerfLab halfshown=1: as before)
                    var shows = w.Blank && !SquishSquad.App.PerfLab.HalfShown ? null : w.NowIds;
                    if (shows != null) foreach (var id in shows) Shown(id);
                    for (int q = s.IdA; q < s.IdA + s.IdN; q++) { int id = _segIds[q]; if (shows == null || Array.IndexOf(shows, id) < 0) { Pend(id); if (SquishSquad.App.PerfLab.GapSay) _why[id] = s.Key + (shows == null ? " (nothing drawn yet" : " (its older set shown") + ", " + w.Why() + ")"; } }
                    return;
                }
            }
            long pk = SquishSquad.App.PerfLog.Mark();
            if (!_pics.TryGetValue(s.Key, out var pic))
            {
                pic = new Pic { P = UiPiece.Create(_root, "yard pic " + s.Key, order) };
                pic.P.Crop = true;
                _pics[s.Key] = pic;
            }
            pic.Used = now;
            pic.Cut = pic.P.CropCut;   // (of its last drawing)
            pic.Src = s.Markup; pic.Open = s.Open; pic.Close = s.Close; pic.Sig = s.Sig;
            pic.Ids.Clear(); for (int q = s.IdA; q < s.IdA + s.IdN; q++) pic.Ids.Add(_segIds[q]);
            pic.Path = s.Path; pic.PathM = s.PathM;
            var M = s.M;
            double sc = M.Scale;
            if (sc < 1e-6) { pic.P.Visible = false; return; }
            // stretched more one way than the other (a squash), or so small that the frame's view of it is past the biggest
            // texture: drawn as the frame shows it (its transform in its markup, redrawn as that changes, as LayerRuns)
            double ax = Math.Sqrt(M.A * M.A + M.B * M.B), ay = Math.Sqrt(M.C * M.C + M.D * M.D);
            if (Math.Abs(ax / ay - 1) > 0.05 || 780 * (1 + 2 * Grow) * suk * UiPiece.PxPerDp > 4000)
            {
                s.Markup = "<g transform=\"matrix(" + M.A.ToString("R", CultureInfo.InvariantCulture) + " " + M.B.ToString("R", CultureInfo.InvariantCulture) + " " + M.C.ToString("R", CultureInfo.InvariantCulture) + " " + M.D.ToString("R", CultureInfo.InvariantCulture) + " " + M.E.ToString("R", CultureInfo.InvariantCulture) + " " + M.F.ToString("R", CultureInfo.InvariantCulture) + ")\">" + s.Markup + "</g>";
                s.M = M = Affine.Identity; sc = 1;
            }
            // what the frame shows (the stage, 780 x 360) in the picture's units
            var inv = M.Inverse();
            var vis = SquishSquad.Vector.Box.Empty;
            vis.Add(inv.Apply(new Vec2(0, 0))); vis.Add(inv.Apply(new Vec2(780, 0))); vis.Add(inv.Apply(new Vec2(780, 360))); vis.Add(inv.Apply(new Vec2(0, 360)));
            // (the defs it uses: worked out again only when its markup or the layer's defs changed)
            long pq = SquishSquad.App.PerfLog.Mark();
            bool same = pic.Markup != null && string.Equals(pic.Markup, s.Markup, StringComparison.Ordinal);
            bool sameDefs = same && string.Equals(pic.DefsAll, defs, StringComparison.Ordinal);
            SquishSquad.App.PerfLog.Add("yard: pic same?", pq);
            long pu = SquishSquad.App.PerfLog.Mark();
            string used = sameDefs ? pic.Defs : defsFor(defs, s.Markup);
            SquishSquad.App.PerfLog.Add("yard: pic defs", pu);
            pic.DefsAll = defs;
            bool small = s.Small && (Smalls || s.Own) && !pic.Big;
            if (small && pic.Cut && (same || Scrolls)) { pic.Big = true; small = false; }   // (it's bigger than that)
            // (2026-12-08) a big changing run (Slide's landing: the flood, the splash, the spray over the whole pool) drawn at
            // PerfLab movescale of its px a side (each redraw of a frame-sized one: ~5 Mpx and its MSAA targets)
            double want = sc;
            if (s.Moving && SquishSquad.App.PerfLab.MoveScale < 1 && vis.W * vis.H * sc * sc * suk * suk * UiPiece.PxPerDp * UiPiece.PxPerDp > 1.5e6) want = sc * SquishSquad.App.PerfLab.MoveScale;
            bool redraw = !same || !string.Equals(pic.Defs, used, StringComparison.Ordinal) || Math.Abs(want / pic.S0 - 1) > 0.1
                || (pic.Cut && !small && (vis.X0 < pic.Vx || vis.Y0 < pic.Vy || vis.X1 > pic.Vx + pic.Vw || vis.Y1 > pic.Vy + pic.Vh));
            if (redraw)
            {
                bool still = M.A == 1 && M.B == 0 && M.C == 0 && M.D == 1 && M.E == 0 && M.F == 0;
                // (2026-12-08) a changing run: no room round the frame (it's drawn again as it changes, so the room was never
                // shown; Slide's landing: twenty runs each 1.4 x 1.4 the frame. PerfLab movegrow=1: as before)
                if (s.Moving && !same && !SquishSquad.App.PerfLab.MoveGrow) still = true;
                double gx = still ? 0 : vis.W * Grow, gy = still ? 0 : vis.H * Grow;
                pic.Vx = vis.X0 - gx; pic.Vy = vis.Y0 - gy; pic.Vw = vis.W + 2 * gx; pic.Vh = vis.H + 2 * gy;
                if (small) { pic.Vx = pic.Vy = -SmallBox; pic.Vw = pic.Vh = 2 * SmallBox; }
                pic.S0 = want; pic.Markup = s.Markup; pic.Defs = used;
                double w = pic.Vw * want * suk, h = pic.Vh * want * suk;
                // (its px rounded up to PxStep, the region grown to match: a few sizes, each one pooled MSAA target)
                double k = UiPiece.PxPerDp;
                double pw = Math.Ceiling(w * k / PxStep) * PxStep, ph = Math.Ceiling(h * k / PxStep) * PxStep;
                double w2 = (pw - 0.01) / k, h2 = (ph - 0.01) / k;
                pic.Vw *= w2 / w; pic.Vh *= h2 / h; w = w2; h = h2;
                var svg = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"" + UiSvg.F(w) + "\" height=\"" + UiSvg.F(h) + "\" viewBox=\"" + UiSvg.F(pic.Vx) + " " + UiSvg.F(pic.Vy) + " " + UiSvg.F(pic.Vw) + " " + UiSvg.F(pic.Vh)
                    + "\" preserveAspectRatio=\"none\" overflow=\"visible\"><defs>" + used + "</defs>" + s.Markup + "</svg>";
                long pv = SquishSquad.App.PerfLog.Mark();
                pic.P.SetSvg(svg, (float)w, (float)h, 0);
                SquishSquad.App.PerfLog.Add("yard: pic set", pv);
                Drew++;
            }
            SquishSquad.App.PerfLog.Add("yard: pic branch", pk);
            if (Held && pic.P.ToCome) Pending = true;   // (behind the sheet: PieceStage)
            // the picture's dp (its units × S0 × suk from its region's corner) → the layer's dp → the screen
            pic.X = M * Affine.Translate(pic.Vx, pic.Vy) * Affine.ScaleBy(1 / (pic.S0 * suk), 1 / (pic.S0 * suk));
            pic.P.Transform = layer * Affine.ScaleBy(suk, suk) * pic.X;
            if (Scrolls) { bool on = SquishSquad.App.PerfLab.HalfShown ? !pic.P.ToCome : !pic.P.Busy; /* (one put off to later in the frame is drawn in it: the dial's number was drawn twice, old and new) */ foreach (var id in pic.Ids) if (on) Shown(id); else Pend(id); }
            pic.P.Opacity = (float)s.Opacity;
            pic.P.Visible = s.Opacity > 0;
            pic.P.Order = order++;
            pic.P.ClipRect = clip; pic.P.ClipRadius = clipR;
        }
    }
}
