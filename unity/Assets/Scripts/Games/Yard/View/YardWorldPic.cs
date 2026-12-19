// A part of a yard game's world that moves under its camera (2026-11-30; Slide & Splash: its ground, chute, decorations):
// drawn once at its scale, in tiles as they come into view, and moved on screen. YardSprites drew such a part as one
// picture of what the frame shows and 20 % round it (3200 x 1536 px on the A15) and drew it again each time the camera
// left that: 45-100 ms of GPU each, several a second, each on its own frame (15-18 fps).
//   - its shapes are made off the main thread, once (its markup and scale: 5-20 ms of the A15 for a chunk of the hill);
//   - a tile is drawn when it comes near the view, a few a frame at most (Budget), and let go when it's far from it;
//   - another scale (the camera zooms past 10 %) or another markup: made and drawn the same way behind the one shown,
//     which stays, stretched, till the new one's tiles in view are all drawn.
//   - (2026-12-08, the user: "items have flashes, they turn invisible for a second and come back; the sled sort of
//     disappears") each set knows its elements (YardSprites' ids), so YardSprites can tell what it really shows; and while
//     another picture has nothing yet for elements it takes over (HoldSwap), a set waits to be swapped for one that
//     drops them, HoldMax frames at most.
using System;
using System.Collections.Generic;
using System.Threading;
using SquishSquad.Ui;
using SquishSquad.Vector;
using SquishSquad.Vector.Gpu;
using UnityEngine;

namespace SquishSquad.Games.Yard.View
{
    sealed class YardWorldPic
    {
        const int T = 512, Gutter = 2, In = T - 2 * Gutter;   // a tile's texture, the edge it shares with its neighbours, its own px
        /// <summary>Tiles drawn this frame, of all the pictures (YardSprites starts it again each frame).</summary>
        public static int Drawn;
        public const int Budget = 3;
        // (round 6, 2026-12-19: twice that for tiles in view, which are late seldom now: the camera shaken by a bump showed a strip more)
        static int InView => SquishSquad.App.PerfLab.HalfShown ? Budget : 2 * Budget;
        /// <summary>Whether a tile in view (of any picture) is still to be drawn this frame.</summary>
        public static bool Missing;
        /// <summary>(round 6, 2026-12-19) a tile in view didn't fit in the last frame's budget: none are drawn ahead of the view in
        /// this one, so that the pictures walked later get theirs (YardSprites.EndFrame). PerfLab halfshown=1: as before.</summary>
        public static bool Late, LateNow;

        // one set: the shapes at a scale, and its tiles
        sealed class Set
        {
            public string Markup, Defs;
            public double S0;               // px per unit
            public SvgScene Scene; public Box Box; public bool Ready, Failed;
            public int[] Ids;               // the elements in it (YardSprites' ids)
            public readonly Dictionary<long, Tile> Tiles = new Dictionary<long, Tile>();
        }
        sealed class Tile { public RenderTexture Rt; public MeshRenderer Mr; public bool Empty; public int Seen; }

        public int Used;
        /// <summary>(YardSprites) where it was last put by its own segment: its group's place then and its own (for a
        /// picture kept on screen after it: moved as its group moves since).</summary>
        public string Path; public Affine PathM, M; public int KeptAt;
        /// <summary>A set waits to be swapped while this is on (YardSprites.EndFrame: another picture is blank).</summary>
        public static bool HoldSwap;
        const int HoldMax = 20;
        /// <summary>Swaps held (counted for YardSprites' "[yardgap]" line).</summary>
        public static int HeldCount;
        int _held;
        bool _complete = true;
        /// <summary>Nothing of it on screen yet, or a tile in view still to come (not if it failed: it never will).</summary>
        public bool Blank => (_now == null && _next != null && !_next.Failed) || (_now != null && !_complete);
        /// <summary>Whether its shown set holds element `id`.</summary>
        public bool Shows(int id) => _now != null && _now.Ids != null && Array.IndexOf(_now.Ids, id) >= 0;
        /// <summary>Its shown set's elements (null: none yet).</summary>
        public int[] NowIds => _now?.Ids;
        public bool Visible => _go != null && _go.activeSelf;
        /// <summary>(PerfLab gapsay) its next set: being made, or its tiles being drawn.</summary>
        public string Why() => _next == null ? "no next set" : !_next.Ready ? "shapes being made, " + Jobs.Count + " in line" : _next.Failed ? "failed" : "tiles to come, " + _next.Tiles.Count + " there, held " + _held;
        /// <summary>(YardSprites) the markup and the layer's defs it was given last, and what it uses of them.</summary>
        public string Src, SrcDefs, DefsUsed;
        readonly Transform _root;
        readonly string _name;
        GameObject _go;
        Set _now, _next;
        static Mesh _quad;
        static Material _show;
        static VectorRenderer _renderer;
        MaterialPropertyBlock _props;
        int _order = int.MinValue; float _opacity = -1; Vector4 _clip; float _clipR = float.NaN;

        public YardWorldPic(Transform root, string name) { _root = root; _name = name; }

        // ---- the shapes, made on one thread of their own (the creatures' shape threads have a frame's work) ----
        static readonly Queue<Action> Jobs = new Queue<Action>();
        static Thread _thread;
        static void Post(Action a)
        {
            lock (Jobs)
            {
                Jobs.Enqueue(a);
                if (_thread == null)
                {
                    _thread = new Thread(() =>
                    {
                        while (true)
                        {
                            Action j;
                            lock (Jobs) { while (Jobs.Count == 0) Monitor.Wait(Jobs); j = Jobs.Dequeue(); }
                            j();
                        }
                    }, 4 << 20) { IsBackground = true, Name = "yard shapes", Priority = System.Threading.ThreadPriority.BelowNormal };
                    _thread.Start();
                }
                else Monitor.Pulse(Jobs);
            }
        }
        static void Make(Set s)
        {
            string markup = s.Markup, defs = s.Defs; double k = s.S0;
            Post(() =>
            {
                try
                {
                    // (a unit box: the shapes' px are the units × S0, wherever they are)
                    var root = SvgMarkup.Parse("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"1\" height=\"1\" overflow=\"visible\"><defs>" + defs + "</defs>" + markup + "</svg>");
                    var scene = SvgScene.Compile(root, 1, 1, Affine.ScaleBy(k, k), null);
                    var b = Box.Empty;
                    if (!VectorRenderer.ContentBox(scene.Root.Children, ref b)) b = Box.Empty;
                    s.Scene = scene; s.Box = b;
                }
                catch (Exception e) { s.Failed = true; Debug.LogWarning("[YardWorldPic] " + e.Message); }
                Volatile.Write(ref s.Ready, true);
            });
        }

        /// <summary>What it shows: `markup` (its elements, in the moved group's units) with `defs`, drawn at `s0` px a unit
        /// (± 10 %).</summary>
        public void Show(string markup, string defs, double s0, List<int> ids = null, int idA = 0, int idN = 0)
        {
            var cur = _next ?? _now;
            if (cur != null && Math.Abs(s0 / cur.S0 - 1) <= 0.1 && (ReferenceEquals(cur.Markup, markup) || string.Equals(cur.Markup, markup, StringComparison.Ordinal))
                && (ReferenceEquals(cur.Defs, defs) || string.Equals(cur.Defs, defs, StringComparison.Ordinal))) return;
            if (_next != null) { if (!_next.Ready) return; Free(_next); }   // (one is being made: shown first, then the newest)
            _next = new Set { Markup = markup, Defs = defs, S0 = s0, Ids = ids != null ? ids.GetRange(idA, idN).ToArray() : null };
            Make(_next);
        }

        /// <summary>Puts it on screen: `unitsToDp` the units' place (a similarity: turned, one scale), `vis` what the frame
        /// shows of them (units). Its tiles in view are drawn, a few of those just outside too, within the frame's Budget.</summary>
        public void Place(Affine unitsToDp, Box vis, int order, float opacity, Vector4 clip, float clipR)
        {
            if (_go == null) { _go = new GameObject(_name); _go.transform.SetParent(_root, false); }
            if (_next != null && _next.Ready)
            {
                if (_next.Failed) { if (_now != null) { Free(_next); _next = null; } else { Free(_next); _next = null; return; } }
                else
                {
                    bool all = Tiles(_next, vis, _now == null);
                    // (another picture still blank for elements this one would drop: the old set stays a little)
                    if (all && _now != null && HoldSwap && ++_held <= HoldMax) { all = false; HeldCount++; }
                    if (all || _now == null) { Free(_now); _now = _next; _next = null; _held = 0; _order = int.MinValue; foreach (var t in _now.Tiles.Values) if (t.Mr != null) t.Mr.enabled = true; }
                }
            }
            if (_now == null) { _go.SetActive(false); if (_next != null) Missing = true; return; }
            _complete = Tiles(_now, vis, true);
            bool show = opacity > 0;
            if (_go.activeSelf != show) _go.SetActive(show);
            if (!show) return;
            // the set's px (y down) → the screen (y up): the units' place at 1 / S0
            float k = UiPiece.PxPerDp;
            var m = unitsToDp * Affine.ScaleBy(1 / _now.S0, 1 / _now.S0);
            double sc = Math.Sqrt(m.A * m.A + m.B * m.B);
            var tr = _go.transform;
            tr.localPosition = new Vector3((float)(m.E * k), (float)(-m.F * k), 0);
            tr.localRotation = Quaternion.Euler(0, 0, (float)(-Math.Atan2(m.B, m.A) * 180 / Math.PI));
            tr.localScale = new Vector3((float)(sc * k), (float)(sc * k), 1);
            if (order != _order || opacity != _opacity || clip != _clip || clipR != _clipR)
            {
                _order = order; _opacity = opacity; _clip = clip; _clipR = clipR;
                foreach (var t in _now.Tiles.Values) if (t.Mr != null) Look(t);
            }
        }

        public void Hide() { if (_go != null && _go.activeSelf) _go.SetActive(false); }
        /// <summary>(kept on screen after its segment went: YardSprites.EndFrame) put where it was, as given now.</summary>
        public void Follow(Affine unitsToDp, Box vis) { if (_now != null) Place(unitsToDp, vis, _order, _opacity, _clip, _clipR); }

        void Look(Tile t)
        {
            t.Mr.sortingOrder = UiPiece.SafeOrder(_order, _name);
            _props ??= new MaterialPropertyBlock();
            _props.Clear();
            _props.SetTexture("_MainTex", t.Rt);
            _props.SetFloat("_Opacity", Mathf.Clamp01(_opacity));
            _props.SetFloat("_Straight", 0);
            _props.SetFloat("_ClipR", _clipR);
            if (_clipR >= 0) _props.SetVector("_Clip", _clip);
            t.Mr.SetPropertyBlock(_props);
        }

        static long Key(int x, int y) => ((long)x << 32) | (uint)y;
        static int Floor(double v) => (int)Math.Floor(v);

        // the set's tiles for what's in view: the ones in view drawn now (`must`) or as the budget allows, then those round
        // it; far ones let go. True: every tile in view is drawn (or empty).
        bool Tiles(Set s, Box vis, bool must)
        {
            if (s.Box.IsEmpty) return true;
            int now = Time.frameCount;
            // the view in the set's px, cut to the content
            double x0 = Math.Max(vis.X0 * s.S0, s.Box.X0 - 2), y0 = Math.Max(vis.Y0 * s.S0, s.Box.Y0 - 2), x1 = Math.Min(vis.X1 * s.S0, s.Box.X1 + 2), y1 = Math.Min(vis.Y1 * s.S0, s.Box.Y1 + 2);
            bool all = true;
            if (x1 > x0 && y1 > y0)
                for (int y = Floor(y0 / In); y <= Floor(y1 / In); y++)
                    for (int x = Floor(x0 / In); x <= Floor(x1 / In); x++)
                        if (!Have(s, x, y, now, Drawn < InView)) { all = false; Missing = true; LateNow = true; }
            // a tile's width round it, ahead of the camera (what's left of the frame's budget)
            if (Drawn < Budget && (!Late || SquishSquad.App.PerfLab.HalfShown))
            {
                double ax0 = Math.Max(vis.X0 * s.S0 - In, s.Box.X0 - 2), ay0 = Math.Max(vis.Y0 * s.S0 - In * 0.5, s.Box.Y0 - 2), ax1 = Math.Min(vis.X1 * s.S0 + In, s.Box.X1 + 2), ay1 = Math.Min(vis.Y1 * s.S0 + In * 0.5, s.Box.Y1 + 2);
                for (int y = Floor(ay0 / In); ax1 > ax0 && y <= Floor(ay1 / In) && Drawn < Budget; y++)
                    for (int x = Floor(ax0 / In); x <= Floor(ax1 / In) && Drawn < Budget; x++)
                        Have(s, x, y, now, true);
            }
            // (kept while near: seen in the last TileKeep frames; 2026-12-08 half a second, was 2 s: Slide's ride kept ~300
            // tiles of 1 MB alive and Android closed the app before the landing. PerfLab tilekeep=120: as before)
            if ((now & 7) == 0)
            {
                List<long> gone = null; int keep = SquishSquad.App.PerfLab.TileKeep;
                foreach (var kv in s.Tiles) if (now - kv.Value.Seen > keep) (gone ??= new List<long>()).Add(kv.Key);
                long pf = SquishSquad.App.PerfLog.Mark();
                if (gone != null) foreach (var k in gone) { FreeTile(s.Tiles[k]); s.Tiles.Remove(k); }
                if (gone != null) SquishSquad.App.PerfLog.Add("yard: tiles freed", pf);
            }
            return all;
        }

        bool Have(Set s, int x, int y, int now, bool draw)
        {
            if (s.Tiles.TryGetValue(Key(x, y), out var t)) { t.Seen = now; return true; }
            var cell = new Box { X0 = x * In - Gutter, Y0 = y * In - Gutter, X1 = x * In - Gutter + T, Y1 = y * In - Gutter + T };
            if (!Touches(s.Scene.Root.Children, cell)) { s.Tiles[Key(x, y)] = new Tile { Empty = true, Seen = now }; return true; }
            if (!draw) return false;
            Drawn++;
            long pt = SquishSquad.App.PerfLog.Mark();   // (round 6: a tile's cost, Slide)
            // (round 6, 2026-12-19) a tile let go is kept (its texture and its quad) for the next one: Slide's ride makes and
            // drops a few tiles a second, each a new texture, GameObject, MeshFilter and MeshRenderer
            t = Spare();
            if (t == null)
            {
                t = new Tile { Rt = VectorRenderer.Plain(T, T, "yard world") };
                var ngo = new GameObject("tile");
                ngo.AddComponent<MeshFilter>().sharedMesh = Quad();
                t.Mr = ngo.AddComponent<MeshRenderer>();
                if (_show == null) { _show = new Material(Resources.Load<Shader>("VectorShaders/VectorShow")) { hideFlags = HideFlags.HideAndDontSave }; _show.EnableKeyword("SHOW_CLIP"); }
                t.Mr.sharedMaterial = _show;
            }
            t.Seen = now;
            if (_renderer == null || !_renderer.Alive) _renderer = new VectorRenderer();
            _renderer.Images.Clear();
            _renderer.RenderBaked(s.Scene, t.Rt, 4, x * In - Gutter, y * In - Gutter, true);
            s.Tiles[Key(x, y)] = t;
            var go = t.Mr.gameObject;
            go.transform.SetParent(_go.transform, false);
            go.transform.localPosition = new Vector3(x * In, -y * In, 0);
            if (_order != int.MinValue) Look(t);
            t.Mr.enabled = ReferenceEquals(s, _now);
            SquishSquad.App.PerfLog.Add("yard: tile made", pt);
            return true;
        }

        /// <summary>Whether any of the nodes draws in the box.</summary>
        static bool Touches(List<RenderNode> nodes, Box c)
        {
            foreach (var n in nodes)
            {
                if (n is FillNode f) { var b = f.Shape.Bounds; if (!b.IsEmpty && b.X0 - 2 < c.X1 && b.X1 + 2 > c.X0 && b.Y0 - 2 < c.Y1 && b.Y1 + 2 > c.Y0) return true; }
                else if (n is LayerNode l) { if (l.Filter != null || Touches(l.Children, c)) return true; }
            }
            return false;
        }

        // a tile's own px (its gutter left out), one px of the set a unit
        static Mesh Quad()
        {
            if (_quad != null) return _quad;
            _quad = new Mesh { name = "yard tile", hideFlags = HideFlags.HideAndDontSave };
            _quad.SetVertices(new[] { new Vector3(0, 0, 0), new Vector3(In, 0, 0), new Vector3(In, -In, 0), new Vector3(0, -In, 0) });
            float g = Gutter / (float)T;
            _quad.SetUVs(0, new[] { new Vector2(g, 1 - g), new Vector2(1 - g, 1 - g), new Vector2(1 - g, g), new Vector2(g, g) });
            _quad.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0);
            _quad.RecalculateBounds();
            return _quad;
        }

        static void FreeTile(Tile t)
        {
            if (t.Mr != null && t.Rt != null && _spares.Count < SpareMost)
            {
                if (_spareRoot == null) { _spareRoot = new GameObject("yard tile spares"); _spareRoot.SetActive(false); }
                t.Mr.enabled = false; t.Mr.transform.SetParent(_spareRoot.transform, false);
                _spares.Push((t.Rt, t.Mr));
                return;
            }
            if (t.Mr != null) UnityEngine.Object.Destroy(t.Mr.gameObject);
            if (t.Rt != null) { t.Rt.Release(); UnityEngine.Object.Destroy(t.Rt); }
        }
        // (24 tiles of 1 MB at most: Slide's tiles alive were ~160-225 a ride)
        const int SpareMost = 24;
        static readonly Stack<(RenderTexture rt, MeshRenderer mr)> _spares = new Stack<(RenderTexture, MeshRenderer)>();
        static GameObject _spareRoot;
        static Tile Spare()
        {
            while (_spares.Count > 0)
            {
                var (rt, mr) = _spares.Pop();
                if (rt != null && mr != null && rt.IsCreated()) return new Tile { Rt = rt, Mr = mr };
                if (mr != null) UnityEngine.Object.Destroy(mr.gameObject);
                if (rt != null) { rt.Release(); UnityEngine.Object.Destroy(rt); }
            }
            return null;
        }
        /// <summary>The kept tiles let go (a yard game's end).</summary>
        public static void DropSpares() { while (_spares.Count > 0) { var (rt, mr) = _spares.Pop(); if (mr != null) UnityEngine.Object.Destroy(mr.gameObject); if (rt != null) { rt.Release(); UnityEngine.Object.Destroy(rt); } } }
        void Free(Set s) { if (s == null) return; foreach (var t in s.Tiles.Values) FreeTile(t); s.Tiles.Clear(); }
        public void Dispose() { Free(_now); Free(_next); _now = _next = null; if (_go != null) UnityEngine.Object.Destroy(_go); _go = null; }
    }
}
