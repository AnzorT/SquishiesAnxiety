// A live creature on screen: each frame its node tree (IRigTree: the native rig, no text) or its SVG (a recording)
// is compiled (SvgScene) and drawn on the GPU
// (VectorRenderer) into its own RenderTexture, shown on a quad. World units are screen pixels with y down as -y, like
// MenuView: the creature's box is `boxPx` (left, top, width, height) on the screen, and the quad covers it plus a
// margin of Margin x its size on each side (creatures draw outside their box: the app's SVG has overflow visible), and
// above it a margin of its own (Create's marginTop: Squish Hop's stage, whose hops stretch the rig up past the box).
using SquishSquad.Vector;
using SquishSquad.Vector.Gpu;
using UnityEngine;

namespace SquishSquad.Creatures
{
    public sealed class CreatureView : MonoBehaviour
    {
        IRigFrames _rig;
        VectorRenderer _renderer;
        RenderTexture _rt;
        MeshRenderer _mr;
        Material _show;
        string _last;
        Vec2Pool _pool = new Vec2Pool();
        float _t0;
        int _size, _rtW, _rtH, _padTop;
        float _rs = 1;   // the texture's pixels per creature unit (PerfLab.Scale; 1 as shipped)
        Affine Outer(int pad, int top) => _rs == 1 ? Affine.Translate(pad, top) : Affine.ScaleBy(_rs, _rs) * Affine.Translate(pad, top);
        float _scaleK = 1;
        const float Margin = 0.25f;

        /// <summary>The time used for the frame; by default seconds since Show.</summary>
        public float? FixedTime;

        // the views on screen, for NativeRig.FrameBegin: their frames are read before the clock's step, which then runs
        // on the rig thread while they're drawn (LateUpdate draws the frame read)
        internal static readonly System.Collections.Generic.List<CreatureView> Live = new System.Collections.Generic.List<CreatureView>();
        // (a hidden view's rig holds still: 2026-11-27, the menu's Mittens, the Game Park's and the Characters page's
        // creatures kept ticking on the rig's thread under a game, each ~1-1.5 ms of the A15's 13 ms step in Squish Hop)
        void OnEnable() { if (!Live.Contains(this)) Live.Add(this); (_rig as IRigHold)?.Hold(HoldsWhenHidden && Hidden); }

        // (2026-11-29) a view at opacity 0 (a card's layer not up yet, a game's walker gone, the Characters page under its
        // loading cover) read its tree, made its shapes and drew its texture every frame for a quad that isn't drawn; its
        // rig ticked too. Hidden, it does none of that and its rig holds, as a disabled view's does. A rig stage's rigs
        // (IRigDirty: Sort, Hop, Squishdoku, Stack's squishies) keep ticking: their page decides when they hold.
        bool Hidden => _opacity <= 0;
        bool HoldsWhenHidden => !(_rig is IRigDirty);
        void OnDisable()
        {
            // (a step still running may be reading this view's next frame into its second set: PerfLab overlap. Unity
            // disables destroyed objects at the end of the frame, after LateUpdate posted the step)
            if (NativeRig.StepRunning) Js.RigThread.Wait();   // (2026-11-30: another long call, a friend's mount, isn't waited for)
            Live.Remove(this);
            (_rig as IRigHold)?.Hold(true);
            // a frame read for a draw that won't come (it would be drawn, old, when the view is back)
            _hasPre = false; _pre = null;
            if (_shapes.Out) { try { _shapes.Wait(); } catch (System.Exception) { } _pool.Recycle(); }
            _nHas = false; _nPre = null;
            if (_nShapes != null && _nShapes.Out) { try { _nShapes.Wait(); } catch (System.Exception) { } _nPool.Recycle(); }
        }

        // PerfLab overlap=1 (NativeRig.FrameBegin): the next frame's tree, read on the rig's thread right after its step
        // while this frame draws, and its shapes, in a second set (its own shape job and point pool); taken as this
        // frame's when the next frame begins
        SvgNode _nPre;
        bool _nHas;
        ShapeJob _nShapes;
        Vec2Pool _nPool;

        /// <summary>(The main thread, before the step is posted) whether the view reads its next frame on the rig's
        /// thread after the step, and for what time.</summary>
        internal bool WantsNext(out float t)
        {
            t = 0;
            if (_nHas && _rig is IRigStill un) un.Unread();   // (read, not taken: its picture was late)
            _nHas = false; _nPre = null;
            if (_rig == null || _failed || !TreePath || !isActiveAndEnabled || Hidden) return false;
            // (IRigStill: not known till the step has run, so asked after every one, ReadNext)
            bool draws = _rig is IRigStill || (_rig is IRigDirtyAhead da ? da.DirtyNext : !(_rig is IRigDirty dirty) || dirty.Dirty);
            if (!draws && _drawn) return false;
            _nShapes ??= new ShapeJob(); _nPool ??= new Vec2Pool();
            t = FixedTime ?? (Time.realtimeSinceStartup - _t0);
            return true;
        }

        /// <summary>(The rig's thread, after its step) reads the next frame and starts its shapes: nothing of Unity's.</summary>
        internal void ReadNext(float t)
        {
            if (_drawn && _rig is IRigStill st && st.StillNow()) return;   // (it didn't tick: its picture stays)
            try { _nPre = ((IRigTree)_rig).TreeAt(t); _nHas = _nPre != null; }
            catch (System.Exception) { _nPre = null; }
            if (_nPre == null) return;
            var tree = _nPre; int size = _size; var outer = Outer(_pad, _padTop); var pool = _nPool;
            _nShapes.Start(() => { using (Vec2Pool.Lend(pool)) return SvgScene.Compile(tree, size, size, outer); });
        }

        /// <summary>(The main thread, the step done) the frame read ahead becomes the one this frame draws.</summary>
        internal void TakeNext()
        {
            if (!_nHas) return;
            if (LateShapes && _late > 0) return;   // (its picture is still being made: that one first, this one is read again)
            if (_shapes.Out) { try { _shapes.Wait(); } catch (System.Exception) { } _pool.Recycle(); }   // (read, never drawn)
            _pre = _nPre; _hasPre = true; _nPre = null; _nHas = false;
            var s = _shapes; _shapes = _nShapes; _nShapes = s;
            var p = _pool; _pool = _nPool; _nPool = p;
        }
        // (2026-11-30) the frame's shapes not made yet when it's drawn (the shape threads had no core): the picture stays one
        // more frame, as with a late step (NativeRig.Skipping); the main thread waited for them, up to 70 ms, and every frame
        // of the screen with it
        int _late;
        bool LateShapes => _drawn && _shapes.Out && !_shapes.Ready && _late < 3 && SquishSquad.App.PerfLab.SkipLate && SquishSquad.App.PerfLab.LateWait && SquishSquad.App.PerfLab.Overlap;
        SvgNode _pre;
        bool _hasPre;
        /// <summary>This view's next frame is read (NativeRig.FrameEnd reads them for the next frame).</summary>
        internal bool Prefetched => _hasPre;
        bool TreePath => _rig is IRigTree && !(_rig is ResultRig rr && !rr.Trees);

        /// <summary>Reads the frame's tree now, if LateUpdate is going to draw one: this frame's (NativeRig.FrameBegin), or
        /// `ahead`, the next frame's (NativeRig.FrameEnd).</summary>
        internal void Prefetch(bool ahead = false)
        {
            _hasPre = false; _pre = null;
            if (_rig == null || _failed || !TreePath || !isActiveAndEnabled || Hidden) return;
            bool draws = ahead && _rig is IRigDirtyAhead da ? da.DirtyNext : !(_rig is IRigDirty dirty) || dirty.Dirty;
            if (!draws && _drawn) return;
            try { _pre = ((IRigTree)_rig).TreeAt(FixedTime ?? (Time.realtimeSinceStartup - _t0)); _hasPre = true; }
            catch (System.Exception) { /* RenderAt asks again, and reports it */ }
            if (_pre != null) Shapes(_pre);
        }

        // the frame's shapes, made on the shape threads (Vector/ShapeWorkers: plain C#, the tree is the view's own copy, its
        // point lists from the view's pool) while the rig steps and the other views make theirs; RenderAt waits for them
        ShapeJob _shapes = new ShapeJob();
        void Shapes(SvgNode tree)
        {
            int size = _size;
            var outer = Outer(_pad, _padTop);
            var pool = _pool;
            _shapes.Start(() => { using (Vec2Pool.Lend(pool)) return SvgScene.Compile(tree, size, size, outer); });
        }

        /// <summary>`marginTop`: the room above the box, `marginSide` at its sides and below (x its size; Margin both, as
        /// most need: a move that reaches further out, the sob's gushing tears, is cut off at the texture's edge).</summary>
        public static CreatureView Create(Transform parent, IRigFrames rig, Rect boxPx, int sortingOrder, float marginTop = Margin, float marginSide = Margin)
        {
            var go = new GameObject("creature (live)");
            go.transform.SetParent(parent, false);
            var v = go.AddComponent<CreatureView>();
            v.Init(rig, boxPx, sortingOrder, marginTop, marginSide);
            return v;
        }

        void Init(IRigFrames rig, Rect boxPx, int order, float marginTop, float marginSide)
        {
            _rig = rig;
            _renderer = new VectorRenderer();
            var tile = Resources.Load<Texture2D>("Creatures/grain-tile");
            if (tile != null) _renderer.Images["grain"] = (tile, new Vector2(8, 8));   // a 128 px tile over the 1024 px pattern
            _size = Mathf.Max(16, Mathf.RoundToInt(boxPx.width));
            int pad = Mathf.RoundToInt(_size * Mathf.Max(0, marginSide)), padTop = Mathf.RoundToInt(_size * Mathf.Max(0, marginTop));
            _rtW = _size + 2 * pad; _rtH = _size + padTop + pad; _padTop = padTop;
            // (App/PerfLog.cs PerfLab: the texture's resolution and samples, to measure on a phone; 1 and 2 as shipped)
            int rw = Mathf.Max(8, Mathf.RoundToInt(_rtW * SquishSquad.App.PerfLab.Scale)), rh = Mathf.Max(8, Mathf.RoundToInt(_rtH * SquishSquad.App.PerfLab.Scale));
            _rs = rw / (float)_rtW;
            _rt = new RenderTexture(rw, rh, 24, RenderTextureFormat.ARGB32) { antiAliasing = SquishSquad.App.PerfLab.Msaa, name = "creature", hideFlags = HideFlags.HideAndDontSave };
            // (2026-11-30: its samples and stencil only ever in the GPU's tile memory: VectorRenderer draws a live creature in one
            //  pass, its layers made before it)
            if (SquishSquad.App.PerfLab.Hoist) _rt.memorylessMode = VectorRenderer.InTiles(SquishSquad.App.PerfLab.Msaa);
            _rt.Create();
            float k = boxPx.width / _size;   // screen px per texture px (1 on the reference screen)
            _scaleK = k;
            transform.localPosition = new Vector3(boxPx.x - pad * k, -(boxPx.y - padTop * k), 0);
            float w = _rtW * k, h = _rtH * k;
            var mesh = new Mesh { name = "creature quad", hideFlags = HideFlags.HideAndDontSave };
            mesh.SetVertices(new[] { new Vector3(0, 0, 0), new Vector3(w, 0, 0), new Vector3(w, -h, 0), new Vector3(0, -h, 0) });
            mesh.SetUVs(0, new[] { new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0), new Vector2(0, 0) });
            mesh.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0);
            gameObject.AddComponent<MeshFilter>().sharedMesh = mesh; _mesh = mesh; _qk = k; _pad = pad;
            _mr = gameObject.AddComponent<MeshRenderer>();
            _show = new Material(Resources.Load<Shader>("VectorShaders/VectorShow")) { hideFlags = HideFlags.HideAndDontSave, mainTexture = _rt };
            _mr.sharedMaterial = _show;
            _mr.sortingOrder = order;
            _t0 = Time.realtimeSinceStartup;
        }

        public void Play(string move) => _rig?.Play(move);

        /// <summary>Its colour times `tint`, saturated by `sat` (white, 1: as drawn): the game intro's night light (menu.js
        /// light(): CSS brightness / saturate / a little sepia on the stage).</summary>
        public void SetTint(Color tint, float sat)
        {
            if (_show == null) return;
            if (tint != Color.white || sat != 1) _show.EnableKeyword("SHOW_FULL");
            _show.SetColor("_Tint", tint);
            _show.SetFloat("_Sat", sat);
        }

        /// <summary>The whole picture's opacity.</summary>
        public void SetOpacity(float o)
        {
            bool was = Hidden;
            _opacity = o;
            if (_show != null) _show.SetFloat("_Opacity", Mathf.Clamp01(o));
            if (_mr != null) _mr.forceRenderingOff = o <= 0;
            if (Hidden == was) return;
            if (Hidden) _drawn = false;   // (shown again: drawn afresh, not the picture from before it hid)
            if (HoldsWhenHidden && isActiveAndEnabled) (_rig as IRigHold)?.Hold(Hidden);
        }

        /// <summary>Grey above a line `frac` of the box down from its top (2: all grey, negative: none): the result card's
        /// characters filling with colour from their feet up (tools/rig/result.html setFill).</summary>
        public void GreyAbove(float frac)
        {
            if (_show == null) return;
            float v = frac < 0 ? 2 : frac >= 1.5f ? -1 : 1 - (_padTop + frac * _size) / _rtH;
            if (v < 1.5f) _show.EnableKeyword("SHOW_FULL");
            _show.SetFloat("_GreyV", v);
        }

        /// <summary>A world point on the rig's 0-100 box (the box given to Create: x right, y down; what the rig's touch
        /// handlers read, CreatureTouch), through the creature's own transform (a walk's move, scale, turn). For a picture
        /// on its own quad (not Place()d).</summary>
        public Vector2 BoxPoint(Vector3 world)
        {
            var l = transform.InverseTransformPoint(world);
            float tx = l.x / _qk, ty = -l.y / _qk;   // (texture px, y down)
            return new Vector2((tx - _pad) / _size * 100f, (ty - _padTop) / _size * 100f);
        }

        /// <summary>Its sorting order (it draws among the UiPieces of a screen).</summary>
        public int Order { get => _mr != null ? _mr.sortingOrder : 0; set { if (_mr != null) _mr.sortingOrder = value; } }

        Mesh _mesh; float _qk, _clip = -1; int _pad;
        /// <summary>Cuts the picture off below a line `frac` of the box down from its top (the beach's wading: the
        /// page's clip-path inset(0 0 ins px 0)); a negative frac shows it all.</summary>
        public void ClipBottom(float frac)
        {
            if (_mesh == null || frac == _clip) return; _clip = frac; _placedOk = false;
            float w = _rtW * _qk, cut = frac < 0 ? _rtH : Mathf.Clamp(_padTop + frac * _size, 0, _rtH), h = cut * _qk, v = 1 - cut / (float)_rtH;
            _mesh.SetVertices(new[] { new Vector3(0, 0, 0), new Vector3(w, 0, 0), new Vector3(w, -h, 0), new Vector3(0, -h, 0) });
            _mesh.SetUVs(0, new[] { new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, v), new Vector2(0, v) });
            _mesh.RecalculateBounds();
        }

        /// <summary>Puts the picture where `box` says: its box (0..the width given to Create, y down) onto the parent's dp
        /// (y down), any 2D transform (a squash under a tilt included), the quad cut to the band clipL ≤ x ≤ clipR (dp)
        /// when given (a rig stage's clip-path inset: Squish Sort's doors shutting).</summary>
        public void Place(Affine box, float pxPerDp, double clipL = double.NegativeInfinity, double clipR = double.PositiveInfinity)
        {
            if (_mesh == null) return;
            transform.localPosition = Vector3.zero; transform.localRotation = Quaternion.identity; transform.localScale = Vector3.one;
            // (2026-11-29) the same place as the last time: its quad is as it was (it was made and sent again every
            // frame); whether it's drawn is worked out again, as below (its opacity may have changed since)
            if (_placedOk && box.A == _pBox.A && box.B == _pBox.B && box.C == _pBox.C && box.D == _pBox.D && box.E == _pBox.E && box.F == _pBox.F
                && pxPerDp == _pK && clipL.Equals(_pClipL) && clipR.Equals(_pClipR))
            {
                _mr.forceRenderingOff = _pEmpty || _opacity <= 0;
                return;
            }
            _placedOk = true; _pBox = box; _pK = pxPerDp; _pClipL = clipL; _pClipR = clipR;
            double ax = -_pad * _qk, bx = (_rtW - _pad) * _qk, ay = -_padTop * _qk, by = (_rtH - _padTop) * _qk;
            _poly.Clear();
            void Corner(double x, double y, float u, float v) { var p = box.Apply(new Vec2(x, y)); _poly.Add((p.X, p.Y, u, v)); }
            Corner(ax, ay, 0, 1); Corner(bx, ay, 1, 1); Corner(bx, by, 1, 0); Corner(ax, by, 0, 0);
            if (!double.IsNegativeInfinity(clipL)) Cut(clipL, 1);
            if (!double.IsPositiveInfinity(clipR)) Cut(clipR, -1);
            _placed = true;
            _pEmpty = _poly.Count < 3;
            if (_pEmpty) { _mr.forceRenderingOff = true; return; }
            _pv.Clear(); _puv.Clear(); _pt.Clear();
            foreach (var (x, y, u, v) in _poly) { _pv.Add(new Vector3((float)(x * pxPerDp), (float)(-y * pxPerDp), 0)); _puv.Add(new Vector2(u, v)); }
            for (int i = 1; i + 1 < _poly.Count; i++) { _pt.Add(0); _pt.Add(i); _pt.Add(i + 1); }
            _mesh.Clear();
            _mesh.SetVertices(_pv); _mesh.SetUVs(0, _puv); _mesh.SetTriangles(_pt, 0);
            _mesh.RecalculateBounds();
            _mr.forceRenderingOff = _opacity <= 0;
        }
        readonly System.Collections.Generic.List<(double x, double y, float u, float v)> _poly = new System.Collections.Generic.List<(double, double, float, float)>(8), _cut = new System.Collections.Generic.List<(double, double, float, float)>(8);
        readonly System.Collections.Generic.List<Vector3> _pv = new System.Collections.Generic.List<Vector3>(8);
        readonly System.Collections.Generic.List<Vector2> _puv = new System.Collections.Generic.List<Vector2>(8);
        readonly System.Collections.Generic.List<int> _pt = new System.Collections.Generic.List<int>(18);
        bool _placed; float _opacity = 1;
        // what the quad was last made for (Place)
        bool _placedOk, _pEmpty; Affine _pBox; float _pK; double _pClipL, _pClipR;
        // the polygon kept on one side of the line x = at (side 1: x ≥ at, -1: x ≤ at), its uv carried along
        void Cut(double at, int side)
        {
            _cut.Clear();
            for (int i = 0; i < _poly.Count; i++)
            {
                var p = _poly[i]; var q = _poly[(i + 1) % _poly.Count];
                bool pin = side * (p.x - at) >= 0, qin = side * (q.x - at) >= 0;
                if (pin) _cut.Add(p);
                if (pin != qin)
                {
                    double t = (at - p.x) / (q.x - p.x);
                    _cut.Add((at, p.y + (q.y - p.y) * t, (float)(p.u + (q.u - p.u) * t), (float)(p.v + (q.v - p.v) * t)));
                }
            }
            _poly.Clear(); _poly.AddRange(_cut);
        }

        /// <summary>Switches to other frames (a recorded clip), from their start.</summary>
        public void SetFrames(IRigFrames rig) { _rig = rig; _last = null; _t0 = Time.realtimeSinceStartup; }
        public float Seconds => Time.realtimeSinceStartup - _t0;

        /// <summary>Called once if drawing fails, so the owner can show the creature's still instead.</summary>
        public System.Action<System.Exception> Failed;
        bool _failed, _reported, _drawn;

        /// <summary>Draws the frame for time t now (CI screenshots call this outside play mode).</summary>
        public void RenderAt(float t)
        {
            if (_failed) return;
            if (!SquishSquad.App.PerfLab.Creatures) { if (_mr != null) _mr.enabled = false; return; }
            if (Hidden)
            {
                // nothing drawn while it can't be seen; a frame already read or being made for it is let go
                _hasPre = false; _pre = null;
                if (_shapes.Out) { try { _shapes.Wait(); } catch (System.Exception) { } _pool.Recycle(); }
                return;
            }
            // (a rig stage's squishy that didn't draw since: the picture stays)
            // (one that says so after its step may still have the picture before in the making)
            if (_rig is IRigDirty dirty && !dirty.Dirty && _drawn && !(_rig is IRigStill && (_hasPre || _shapes.Out))) return;
            // (a long call on the rig's thread, a game's first cast: the picture stays till it's done, RigThread.PostLong)
            if ((Js.RigThread.Busy || NativeRig.Skipping) && !_hasPre && !_shapes.Out && (TreePath || _rig is NativeRig)) return;
            if (LateShapes && !_shapes.WaitFor(NativeRig.MayWait())) { _late++; SquishSquad.App.PerfLog.AddMs("creatures whose shapes were late", 1); return; }
            _late = 0;
            try
            {
                int pad = _pad, top = _padTop;
                SvgScene scene;
                // the native rig: its node tree straight from the rig (no text), the outlines' point lists lent by the
                // view's pool and taken back once drawn; a recording: its markup, parsed
                long t0 = SquishSquad.App.PerfLog.Mark();
                SvgNode tree;
                if (_hasPre) { tree = _pre; _hasPre = false; _pre = null; }
                else tree = TreePath ? ((IRigTree)_rig).TreeAt(t) : null;
                SquishSquad.App.PerfLog.Add("creature tree", t0);
                if (_shapes.Out)
                {
                    long t1 = SquishSquad.App.PerfLog.Mark();
                    scene = _shapes.Wait();
                    SquishSquad.App.PerfLog.Add("creature shapes wait", t1);
                    SquishSquad.App.PerfLog.AddMs("creature shapes (workers)", _shapes.Ms);
                    SquishSquad.App.PerfLog.AddMs("creature shapes cpu (workers)", _shapes.CpuMs);
                    long t2 = SquishSquad.App.PerfLog.Mark();
                    _renderer.Render(scene, _rt);
                    _pool.Recycle();
                    SquishSquad.App.PerfLog.Add("creature GPU draw", t2);
                    // (round 6: Hopscotch's results once spent 281 ms here, one creature's draw: which, and how big)
                    if (t2 != 0 && SquishSquad.App.PerfLab.Log)
                    {
                        double dms = (System.Diagnostics.Stopwatch.GetTimestamp() - t2) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
                        if (dms > 30) Debug.Log($"[Perf] creature draw {dms:0} ms: {name}, {_size} px, rt {_rtW} x {_rtH}");
                    }
                    _drawn = true;
                }
                else if (tree != null)
                {
                    long t1 = SquishSquad.App.PerfLog.Mark();
                    using (Vec2Pool.Lend(_pool)) { scene = SvgScene.Compile(tree, _size, _size, Outer(pad, top)); _renderer.Render(scene, _rt); }
                    _pool.Recycle();
                    SquishSquad.App.PerfLog.Add("creature draw", t1);
                    _drawn = true;
                }
                else
                {
                    var markup = _rig.FrameAt(t);
                    if (markup == _last) return;
                    _last = markup;
                    scene = SvgScene.Compile(SvgMarkup.Parse(markup), _size, _size, Outer(pad, top));
                    _renderer.Render(scene, _rt);
                }
                if (!_reported && (Debug.isDebugBuild || SquishSquad.App.PerfLab.Log))
                {
                    // one line to find this creature by, and to see what it drew (debug builds or PerfLab log=1: a log
                    // line on Android writes a stack trace, and Shader.Find and the count cost on the frame it mounts)
                    _reported = true;
                    Debug.Log($"[CreatureView] drawing live: texture {_rtW}x{_rtH} (MSAA {_rt.antiAliasing}), quad at {transform.position} size {_rtW * _scaleK:0}x{_rtH * _scaleK:0}, " +
                              $"{Count(scene.Root)} shapes/layers in frame 1, shaders ok: {Shader.Find("Hidden/SquishSquad/VectorCover") != null}");
                }
            }
            catch (System.Exception e)
            {
                _failed = true;
                Debug.LogError("[CreatureView] live drawing failed, showing the still instead: " + e);
                if (_mr != null) _mr.enabled = false;
                Failed?.Invoke(e);
            }
        }

        static int Count(LayerNode l) { int n = 0; foreach (var c in l.Children) n += c is LayerNode k ? 1 + Count(k) : 1; return n; }

        void LateUpdate()
        {
            if (_rig == null) return;
            RenderAt(FixedTime ?? (Time.realtimeSinceStartup - _t0));
        }

        void OnDestroy()
        {
            (_rig as System.IDisposable)?.Dispose();   // (a live creature leaves the engine)
            _renderer?.Dispose();
            if (_rt != null) { _rt.Release(); Kill(_rt); }
            Kill(_show);
            var mf = GetComponent<MeshFilter>();
            if (mf != null) Kill(mf.sharedMesh);
        }

        static void Kill(Object o) { if (o == null) return; if (Application.isPlaying) Destroy(o); else DestroyImmediate(o); }
    }
}
