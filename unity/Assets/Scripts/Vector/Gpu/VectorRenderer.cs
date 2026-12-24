// Draws an SvgScene into a RenderTexture on the GPU: every shape by stencil-then-cover (fans into the stencil, a quad
// over its box with the paint), layers into temporary targets (filters as chains of passes, then clip, mask and
// opacity as they're composited onto the layer below). The target needs a stencil buffer (depth 24) and should have
// MSAA (4x): that's the anti-aliasing. Checked against Chrome by tools/unity/vector-test (the same scene, drawn by a
// reference rasteriser that fills the way this stencil does) and by CI screenshots.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SquishSquad.Vector.Gpu
{
    public sealed class VectorRenderer : IDisposable
    {
        readonly Material _stencil, _cover, _composite, _filter, _coverAdd, _compositeAdd;
        readonly CommandBuffer _cb = new CommandBuffer { name = "SquishSquad.Vector" };
        readonly Mesh _mesh;
        // (2026-11-29) the frame's buffers grow to what the renderer's pictures need, from nothing: they were made at a
        // creature's size (~380 KB: these, _bverts, _allIdx, _ballIdx) for every renderer, kept for its life by every
        // UiPiece, and thrown away each frame by the ones made per draw (the menu's door)
        readonly List<Vector3> _verts = new List<Vector3>();
        readonly List<List<int>> _subs = new List<List<int>>();
        int _usedSubs;
        Ramp _ramp;
        readonly List<Paint> _rampPaints = new List<Paint>();
        readonly Dictionary<Paint, int> _rampRow = new Dictionary<Paint, int>();
        readonly Dictionary<string, Texture> _ownNoise = new Dictionary<string, Texture>();
        Dictionary<string, Texture> _noise;
        /// <summary>(2026-11-29) Where the feTurbulence textures are kept (null: the renderer's own, freed by Dispose): a
        /// renderer shared by many pictures (UiPiece's) is handed each picture's own, which the picture frees, so they
        /// live as long as it does, as when each picture had a renderer.</summary>
        public Dictionary<string, Texture> NoiseStore { get => _noise; set => _noise = value ?? _ownNoise; }
        int _tempSeq;
        float _w, _h;
        int _ox, _oy;   // the target's top-left in the scene's px (Render's part)
        int _fullQuad = -1;

        // Clip-paths drawn in place (2026-11-27): a layer that is only a clip (no mask, filter, opacity or plus-lighter)
        // over fills and other such clips marks its region in the target's stencil (the high 3 bits, a level) and draws
        // its children straight into the target, counted only inside that level (VectorStencil.shader). Before, every
        // clip was a layer: a whole-target 4x MSAA temporary, drawn into, then composited back. A creature's frame has
        // ~14 of them (Mittens: 16 layers, 14 just a clip), and on the A15's tiled GPU each switch of target moved the
        // whole target through memory: 4 fps. A subtree with anything else in it (a mask, a filter, another target) keeps
        // the layer: a target switch may drop the multisampled stencil (Android), and with it the level.
        const int MaxClipLevel = 7;
        readonly Material[] _stencilAt = new Material[MaxClipLevel + 1];
        int _level;   // the clip level the target's stencil is at now (0 in a fresh target)

        // feImage sources by href (the rigs' fabric tile is href="grain": a 128 px tile repeated 8 x 8 over the image box)
        public readonly Dictionary<string, (Texture tex, Vector2 repeat)> Images = new Dictionary<string, (Texture, Vector2)>();
        /// <summary>The Images keys whose pictures are premultiplied (a texture this renderer drew: House/PatternTex.cs
        /// PrepareUses); the others are straight alpha.</summary>
        public readonly HashSet<string> Premultiplied = new HashSet<string>();
        public static readonly RenderTextureFormat FilterFormat = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf) ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.ARGB32;

        static readonly int PxToClip = Shader.PropertyToID("_PxToClip"), Size = Shader.PropertyToID("_Size"), MainTex = Shader.PropertyToID("_MainTex"),
            SecondTex = Shader.PropertyToID("_SecondTex"), ClipTex = Shader.PropertyToID("_Clip"), MaskTex = Shader.PropertyToID("_Mask"), RampTex = Shader.PropertyToID("_Ramp");

        public VectorRenderer()
        {
            Material Load(string name)
            {
                var sh = Resources.Load<Shader>("VectorShaders/" + name);
                if (sh == null) throw new InvalidOperationException("missing shader Resources/VectorShaders/" + name);
                return new Material(sh) { hideFlags = HideFlags.HideAndDontSave };
            }
            _stencil = Load("VectorStencil"); _cover = Load("VectorCover"); _composite = Load("VectorComposite"); _filter = Load("VectorFilter");
            // one stencil material per clip level (its stencil refs are render state: not settable per draw)
            for (int lv = 0; lv <= MaxClipLevel; lv++)
            {
                var m = lv == 0 ? _stencil : new Material(_stencil) { hideFlags = HideFlags.HideAndDontSave };
                m.SetFloat("_ClipRef", lv << 5); m.SetFloat("_UnionRef", (lv << 5) | 1); m.SetFloat("_ClipNext", Math.Min(lv + 1, MaxClipLevel) << 5);
                _stencilAt[lv] = m;
            }
            // plus-lighter (FillNode / LayerNode.Additive): the same shaders blending One One (their _DstBlend)
            _coverAdd = new Material(_cover) { hideFlags = HideFlags.HideAndDontSave };
            _coverAdd.SetFloat("_DstBlend", (float)BlendMode.One);
            _compositeAdd = new Material(_composite) { hideFlags = HideFlags.HideAndDontSave };
            _compositeAdd.SetFloat("_DstBlend", (float)BlendMode.One);
            _mesh = new Mesh { name = "VectorShapes", indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.HideAndDontSave };
            _mesh.MarkDynamic();
            _bmesh = new Mesh { name = "VectorSolids", indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.HideAndDontSave };
            _bmesh.MarkDynamic();
            _noise = _ownNoise;
        }

        /// <summary>(2026-11-29) Whether it can still draw: not disposed, and its materials and meshes not destroyed (a
        /// renderer kept in a static, UiPiece's shared one, across the Editor's play mode).</summary>
        public bool Alive => !_disposed && _cover != null && _mesh != null && _bmesh != null;

        // The ramp has a row for each gradient fill the scene has, rounded up to a power of two (8 at least, RampRows at
        // most): it was RampRows (256 KB) for every renderer, made and sent whole on its first draw however few gradients
        // it had (a screen's first frame draws ~30 pictures: Squish Hop's level spent 86 ms on them).
        // (2026-11-29) One texture for each of those sizes, made when a scene first needs it, each with its own rows' cache
        // (UploadRamp): one renderer draws many pictures (UiPiece's shared one), and a picture with few gradients after a
        // big one would otherwise send the big one's whole texture again.
        sealed class Ramp
        {
            public readonly Texture2D Tex;
            public readonly Color32[] Px;
            public readonly Paint[] Was;
            public Ramp(int rows)
            {
                Tex = new Texture2D(256, rows, TextureFormat.RGBA32, false, true) { name = "gradient ramps", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
                Px = new Color32[256 * rows];
                Was = new Paint[rows];
            }
        }
        readonly Ramp[] _ramps = new Ramp[6];   // 8, 16, ... RampRows rows

        void FitRamp(List<RenderNode> nodes)
        {
            int n = Gradients(nodes), rows = 8, i = 0;
            while (rows < n && rows < RampRows) { rows *= 2; i++; }
            var r = _ramps[i];
            if (r == null || r.Tex == null) _ramps[i] = r = new Ramp(rows);
            _ramp = r;
        }
        static int Gradients(List<RenderNode> nodes)
        {
            int n = 0;
            foreach (var node in nodes)
            {
                if (node is FillNode f) { if (f.Paint != null && (f.Paint.Kind == PaintKind.Linear || f.Paint.Kind == PaintKind.Radial)) n++; }
                else if (node is LayerNode l) { n += Gradients(l.Children); if (l.Mask != null) n += Gradients(l.Mask.Children); }
            }
            return n;
        }

        bool _disposed;   // (Dispose runs once; a Render after it does nothing: its command buffer is released)

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _cb.Release();
            for (int lv = 1; lv <= MaxClipLevel; lv++) Kill(_stencilAt[lv]);
            Kill(_mesh); Kill(_bmesh); Kill(_stencil); Kill(_cover); Kill(_composite); Kill(_filter); Kill(_coverAdd); Kill(_compositeAdd);
            foreach (var r in _ramps) if (r != null) Kill(r.Tex);
            foreach (var t in _ownNoise.Values) Kill(t);
            _ownNoise.Clear();
        }

        static void Kill(UnityEngine.Object o) { if (o == null) return; if (Application.isPlaying) UnityEngine.Object.Destroy(o); else UnityEngine.Object.DestroyImmediate(o); }

        // ---- one frame --------------------------------------------------------------------------------------------
        public void Render(SvgScene scene, RenderTexture target) => Render(scene, target, 0, 0);

        /// <summary>(2026-11-28) The scene's px from (ox, oy) on, target-sized, into the target: a part of a picture (UiPiece's
        /// crop to what it draws). Everything whole-target (layers, filters' results, the noise) is that part.</summary>
        public void Render(SvgScene scene, RenderTexture target, int ox, int oy)
        {
            if (_disposed) return;
            var nodes = scene.Root.Children;
            _w = target.width; _h = target.height; _ox = ox; _oy = oy;
            _vx0 = ox; _vy0 = oy; _vx1 = ox + target.width; _vy1 = oy + target.height;
            _verts.Clear(); _usedSubs = 0; _tempSeq = 0; _propsUsed = 0; _level = 0; _opacityIn = 1;
            _bverts.Clear(); _bUsed = 0; _bopen = null;
            _rampPaints.Clear(); _rampRow.Clear();
            FitRamp(nodes);
            _cb.Clear();
            // CommandBuffer.DrawMesh checks the submesh index against the mesh as it is while recording ("submeshIndex
            // out of range. Clamped to …") and keeps the clamped one, but this frame's submeshes are only uploaded after
            // recording (UploadMesh). So the mesh gets enough (empty) submeshes first: else a new renderer's first frame
            // draws every stencil and cover with submesh 0, the full-target quad, and each picture comes out as a box of
            // its last paint.
            int need = 1 + SubsNeeded(nodes);
            if (_mesh.subMeshCount < need) _mesh.subMeshCount = need;
            _fullQuad = Quad(new Box { X0 = _ox, Y0 = _oy, X1 = _ox + _w, Y1 = _oy + _h });
            var proj = GL.GetGPUProjectionMatrix(Matrix4x4.Ortho(_ox, _ox + _w, _oy + _h, _oy, -1, 1), true);
            _fullProj = proj; _proj = proj;
            _cb.SetGlobalMatrix(PxToClip, proj);
            _cb.SetGlobalVector(Size, new Vector4(_w, _h, 0, 0));
            _cb.SetGlobalTexture(RampTex, _ramp.Tex);   // filled below, before the buffer runs
            // (2026-11-30) its layers that need targets of their own are made first, then the picture is drawn in one pass, so its
            // target is never left and come back to (stored and loaded again, the samples and the stencil too, at each layer:
            // on the A15's tiled GPU a live creature's three layers moved its target through memory three times a frame): a
            // live creature's target always, another picture's with a few layers.
            if (!ReferenceEquals(target, _namedTarget)) { _namedTarget = target; _namedLive = target.name == "creature"; }
            _hoisting = SquishSquad.App.PerfLab.Hoist && (_namedLive || _cull || OwnLayers(nodes) <= HoistMost);
            _made.Clear();
            _live = _namedLive;
            if (_hoisting)
            {
                Hoist(nodes);
                _cb.SetRenderTarget(target, RenderBufferLoadAction.DontCare, Samples(target.antiAliasing) > 1 ? RenderBufferStoreAction.Resolve : RenderBufferStoreAction.Store, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare);
            }
            else _cb.SetRenderTarget(target);
            _cb.ClearRenderTarget(true, true, Color.clear);
            // (vlog: the renders other than the live creatures', each timed to the GPU's end below)
            // (a live creature's frame: its blurs keep half resolution) (2026-11-29: the name read once a target, not each
            //  render: reading it makes a string)
            _live = _namedLive;
            _vlogThis = SquishSquad.App.PerfLab.VLog && !_live;
            int vFills = 0, vLayers = 0, vFilters = 0;
            if (_vlogThis) CountNodes(nodes, ref vFills, ref vLayers, ref vFilters);
            var vWatch = _vlogThis ? System.Diagnostics.Stopwatch.StartNew() : null;
            long t0 = SquishSquad.App.PerfLog.Mark();
            Draw(nodes, target);
            if (_hoisting) { foreach (var m in _made.Values) foreach (var t in m.Temps) _cb.ReleaseTemporaryRT(t); _made.Clear(); _hoisting = false; }
            long t1 = SquishSquad.App.PerfLog.Mark();
            SquishSquad.App.PerfLog.Add("vector: record", t0);
            UploadMesh();
            UploadBatches();
            long t2 = SquishSquad.App.PerfLog.Mark();
            SquishSquad.App.PerfLog.Add("vector: mesh upload", t1);
            UploadRamp();
            long t3 = SquishSquad.App.PerfLog.Mark();
            SquishSquad.App.PerfLog.Add("vector: ramp upload", t2);
            Graphics.ExecuteCommandBuffer(_cb);
            SquishSquad.App.PerfLog.Add("vector: execute", t3);
            if (_vlogThis)
            {
                // (a readback queued after the buffer: done when the GPU is)
                AsyncGPUReadback.Request(_ramp.Tex).WaitForCompletion();
                SquishSquad.App.PerfLab.VLogLine($"render {target.width}x{target.height} aa{target.antiAliasing} '{target.name}': {vFills} fills, {vLayers} layers, {vFilters} filters: {vWatch.Elapsed.TotalMilliseconds:0} ms to the GPU's end");
            }
        }

        /// <summary>Draws `scene` into a pooled multisampled scratch target and resolves it into `plain` (made with no MSAA
        /// and no depth): what a picture keeps between redraws is then 4 bytes a pixel, not the samples and stencil of a
        /// multisampled target (36 at 4x). Measured on the A15, 2026-11-27: the intro's pieces kept as 4x targets were
        /// 476 MB of the app's ~1.3 GB, and Android closed it for memory.</summary>
        public void RenderBaked(SvgScene scene, RenderTexture plain, int msaa = 4) => RenderBaked(scene, plain, msaa, 0, 0);
        ///
        /// (2026-11-28) A scene drawn in one pass (no layer of its own target: OnePass) gets a memoryless scratch target: its
        /// samples and stencil live in the GPU's tile memory while it draws and are resolved from there (Vulkan on a tiled
        /// GPU, the A15's Mali; ignored where it isn't supported). The pooled 4x targets, one a size kept ~15 frames after
        /// its last use, were up to ~900 MB of graphics memory on Slide & Splash (each ~32 bytes a px), and Android closed
        /// the app at 2 GB. PerfLab memoryless=0: every scratch target in memory, as before.
        ///
        /// `cull`: what lies outside the part isn't recorded (YardWorldPic's tiles: a chunk of a hill drawn a tile at a time).
        /// `reach`: a filtered layer in the part is drawn as far past it as its filter reaches (BakeJob: no gutter round the part).
        public void RenderBaked(SvgScene scene, RenderTexture plain, int msaa, int ox, int oy, bool cull = false, bool reach = false)
        {
            if (_disposed) return;
            bool tile = msaa > 1 && Samples(msaa) > 1 && SquishSquad.App.PerfLab.Memoryless && (OnePass(scene.Root.Children) || (SquishSquad.App.PerfLab.Hoist && (cull || OwnLayers(scene.Root.Children) <= HoistMost)));
            var tmp = RenderTexture.GetTemporary(plain.width, plain.height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, msaa,
                tile ? RenderTextureMemoryless.MSAA | RenderTextureMemoryless.Depth : RenderTextureMemoryless.None);
            _cull = cull; _reaching = cull && reach;
            Render(scene, tmp, ox, oy);
            _cull = _reaching = false;
            var was = RenderTexture.active;
            Graphics.Blit(tmp, plain);
            RenderTexture.active = was;
            RenderTexture.ReleaseTemporary(tmp);
        }

        // How many samples the GPU really gives a target asked for `n`: the A15's Mali has 1 and 4 (and more), no 2: a target
        // asked for 2 has one sample (2026-11-30), and calling its samples memoryless would be its only picture.
        static readonly int[] _samples = new int[9];
        public static int Samples(int n)
        {
            if (n <= 1) return 1;
            if (n > 8) n = 8;
            if (_samples[n] == 0) _samples[n] = Mathf.Max(1, SystemInfo.GetRenderTextureSupportedMSAASampleCount(new RenderTextureDescriptor(256, 256, RenderTextureFormat.ARGB32, 24) { msaaSamples = n }));
            return _samples[n];
        }
        /// <summary>What of a target with `n` samples asked for can stay in the GPU's tile memory, drawn in one pass.</summary>
        public static RenderTextureMemoryless InTiles(int n) => Samples(n) > 1 ? RenderTextureMemoryless.MSAA | RenderTextureMemoryless.Depth : RenderTextureMemoryless.Depth;

        /// <summary>Whether a scene is drawn in one pass (its few layers made first): straight into a target whose samples and
        /// stencil stay in the GPU's tile memory (Direct), no scratch target, no copy.</summary>
        public static bool CanDirect(SvgScene scene) => Samples(4) == 4 && SquishSquad.App.PerfLab.Hoist && SquishSquad.App.PerfLab.Memoryless && OwnLayers(scene.Root.Children) <= HoistMost;
        /// <summary>A multisampled target of that kind, for a picture drawn again and again (UiPiece's changing ones; a scene
        /// CanDirect says yes to).</summary>
        public static RenderTexture Direct(int w, int h, string name)
        {
            var rt = new RenderTexture(Mathf.Max(1, w), Mathf.Max(1, h), 24, RenderTextureFormat.ARGB32) { name = name, hideFlags = HideFlags.HideAndDontSave, antiAliasing = 4, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, memorylessMode = RenderTextureMemoryless.MSAA | RenderTextureMemoryless.Depth };
            rt.Create();
            return rt;
        }

        /// <summary>A target for RenderBaked: w x h, no MSAA, no depth (`mips`: with mipmaps, made after each draw, for a
        /// picture shown much smaller than drawn).</summary>
        public static RenderTexture Plain(int w, int h, string name, bool mips = false)
        {
            var rt = new RenderTexture(Mathf.Max(1, w), Mathf.Max(1, h), 0, RenderTextureFormat.ARGB32) { name = name, hideFlags = HideFlags.HideAndDontSave, useMipMap = mips, autoGenerateMips = mips, filterMode = mips ? FilterMode.Trilinear : FilterMode.Bilinear };
            rt.Create();
            return rt;
        }

        bool _vlogThis, _live, _namedLive;
        RenderTexture _namedTarget;
        static void CountNodes(List<RenderNode> nodes, ref int fills, ref int layers, ref int filters)
        {
            foreach (var n in nodes)
            {
                if (n is FillNode) fills++;
                else if (n is LayerNode l) { layers++; if (l.Filter != null) filters++; CountNodes(l.Children, ref fills, ref layers, ref filters); }
            }
        }

        // the draws' property blocks, kept and reused frame after frame (a command buffer copies a block's values when the
        // draw is recorded): a creature's frame had a new one for each of its 50-100 fills, garbage every frame
        readonly List<MaterialPropertyBlock> _props = new List<MaterialPropertyBlock>();
        int _propsUsed;
        MaterialPropertyBlock Props()
        {
            MaterialPropertyBlock p;
            if (_propsUsed < _props.Count) { p = _props[_propsUsed]; p.Clear(); }
            else { p = new MaterialPropertyBlock(); _props.Add(p); }
            _propsUsed++;
            return p;
        }
        static readonly int KindId = Shader.PropertyToID("_Kind"), ColorId = Shader.PropertyToID("_Color"), OpacityId = Shader.PropertyToID("_Opacity"),
            G0Id = Shader.PropertyToID("_G0"), G1Id = Shader.PropertyToID("_G1"), ImgId = Shader.PropertyToID("_Img"), LinId = Shader.PropertyToID("_Lin"),
            RadId = Shader.PropertyToID("_Rad"), FocId = Shader.PropertyToID("_Foc"), SpreadId = Shader.PropertyToID("_Spread");

        void Draw(List<RenderNode> nodes, RenderTargetIdentifier into)
        {
            foreach (var n in nodes)
            {
                if (_cull && Outside(n)) continue;
                if (n is FillNode f) { if (!Batch(f)) { FlushBatch(); Fill(f); } }
                else if (n is LayerNode l) { FlushBatch(); if (SquishSquad.App.PerfLab.InPlace && InPlace(l, _level)) ClipInPlace(l, into); else if (_hoisting) { if (_made.TryGetValue(l, out var made) && !made.None) PutBack(l, made); } else Layer(l, into); }
            }
            FlushBatch();
        }

        bool _cull, _reaching;
        // (a tile of a bigger picture, BakeJob: what's drawn now, in the picture's px: the tile, or inside a filtered layer its own
        //  box, as far past the tile as its blur reaches)
        double _vx0, _vy0, _vx1, _vy1;
        Vector4 _backMap;   // (where a filter's result is, then)
        // (round 6, 2026-12-19) What a clip lets through: nothing under it is drawn, blurred or given a target past the clip's
        // box. Before, only a layer's own content was asked: the Dance Room's side wall is the whole wall 16 times (1,438
        // fills, 5 blurred shadows), each clipped to a strip of 57 px, so every tile it touched drew all 16 walls and their
        // 80 blurs to show one or two strips (100-700 ms of the Galaxy A16's GPU a tile). PerfLab clipbox=0: as before.
        /// <summary>The box of a clip's shapes, 2 px of margin for their edges' smoothing (empty: it hides everything).</summary>
        static Box ClipBox(LayerNode l)
        {
            var b = Box.Empty;
            foreach (var s in l.Clip) b.Add(s.Bounds);
            return b.IsEmpty ? b : new Box { X0 = Math.Floor(b.X0) - 2, Y0 = Math.Floor(b.Y0) - 2, X1 = Math.Ceiling(b.X1) + 2, Y1 = Math.Ceiling(b.Y1) + 2 };
        }
        static bool Clips(LayerNode l) => l.Clip != null && SquishSquad.App.PerfLab.ClipBox;
        // what's drawn now (_vx0..) narrowed to `l`'s clip; false: nothing of it is there
        bool NarrowTo(LayerNode l)
        {
            var b = ClipBox(l);
            if (b.IsEmpty) return false;
            _vx0 = Math.Max(_vx0, b.X0); _vy0 = Math.Max(_vy0, b.Y0); _vx1 = Math.Min(_vx1, b.X1); _vy1 = Math.Min(_vy1, b.Y1);
            return _vx1 > _vx0 && _vy1 > _vy0;
        }
        // (2 px of margin: the edges' smoothing; a filtered layer by its filter's region)
        bool Outside(RenderNode n)
        {
            if (n is LayerNode cl && Clips(cl)) { var b = ClipBox(cl); if (b.IsEmpty || b.X0 > _vx1 || b.X1 < _vx0 || b.Y0 > _vy1 || b.Y1 < _vy0) return true; }
            if (n is FillNode f) { var b = f.Shape.Bounds; return b.IsEmpty || b.X0 - 2 > _vx1 || b.X1 + 2 < _vx0 || b.Y0 - 2 > _vy1 || b.Y1 + 2 < _vy0; }
            if (n is LayerNode l)
            {
                if (l.Filter != null)
                {
                    var r = Region(l, l.Filter);
                    return !r.IsEmpty && (r.X0 - 2 > _vx1 || r.X1 + 2 < _vx0 || r.Y0 - 2 > _vy1 || r.Y1 + 2 < _vy0);
                }
                foreach (var c in l.Children) if (!Outside(c)) return false;
                return true;
            }
            return false;
        }

        // ---- solid convex fills in a row, one draw (2026-11-28) ----
        // At clip level 0 a convex fill is its own fan drawn straight (Shape: the cover shader's pass 1, its colour and
        // opacity per draw). A run of them with solid paints, none additive, goes into one mesh of their own (_bmesh) with
        // each fill's colour and opacity on its vertices, drawn at once by the cover shader's pass 2, which works them out
        // as pass 1 does (flat: the values as given, not interpolated). A GPU blends a draw's triangles in their order,
        // so the run comes out as its draws did, one after another. The Dance Room's base layer: ~7,500 circles and rects,
        // each its own draw (~1.3 s of the A15's GPU, the main thread waiting for it). PerfLab batch=0: a draw each.
        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        struct BVert { public Vector3 P; public Vector4 C; public float O; }
        static readonly VertexAttributeDescriptor[] BLayout =
        {
            new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
            new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.Float32, 4),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 1),
        };
        Mesh _bmesh;
        readonly List<BVert> _bverts = new List<BVert>();
        readonly List<List<int>> _bsubs = new List<List<int>>();
        int _bUsed, _bvCap, _biCap;
        List<int> _bopen;
        readonly List<int> _ballIdx = new List<int>();
        readonly List<SubMeshDescriptor> _bdescs = new List<SubMeshDescriptor>(64);

        bool Batch(FillNode f)
        {
            if (!SquishSquad.App.PerfLab.Batch || _level != 0 || !SquishSquad.App.PerfLab.Convex || f.Additive) return false;
            var paint = f.Paint;
            if (paint.Kind != PaintKind.Solid) return false;
            float op = f.Opacity * _opacityIn;
            if (op <= 0 || paint.Color.A <= 0) return true;   // (PaintProps: nothing drawn)
            if (!IsConvex(f.Shape)) return false;
            if (_bopen == null)
            {
                if (_bUsed == _bsubs.Count) _bsubs.Add(new List<int>(1024));
                _bopen = _bsubs[_bUsed++]; _bopen.Clear();
            }
            var c = new Vector4(paint.Color.R, paint.Color.G, paint.Color.B, paint.Color.A);
            var s = f.Shape;
            for (int pi = 0; pi < s.Polygons.Count; pi++)
            {
                var poly = s.Polygons[pi];
                if (poly.Count < 3) continue;
                int b = _bverts.Count;
                for (int vi = 0; vi < poly.Count; vi++) { var v = poly[vi]; _bverts.Add(new BVert { P = new Vector3((float)v.X, (float)v.Y, 0), C = c, O = op }); }
                for (int i = 1; i + 1 < poly.Count; i++) { _bopen.Add(b); _bopen.Add(b + i); _bopen.Add(b + i + 1); }
            }
            return true;
        }

        void FlushBatch()
        {
            if (_bopen == null) return;
            int sub = _bUsed - 1;
            if (_bopen.Count > 0)
            {
                // (the submesh is filled in after recording, UploadMesh: the mesh has to have it now, as _mesh's do)
                if (_bmesh.subMeshCount < sub + 1) _bmesh.subMeshCount = sub + 1;
                _cb.DrawMesh(_bmesh, Matrix4x4.identity, _cover, sub, 2);
            }
            _bopen = null;
        }

        void UploadBatches()
        {
            int nv = _bverts.Count;
            if (_bUsed == 0 || nv == 0) return;
            _ballIdx.Clear(); _bdescs.Clear();
            for (int i = 0; i < _bUsed; i++)
            {
                var sub = _bsubs[i];
                _bdescs.Add(new SubMeshDescriptor(_ballIdx.Count, sub.Count, MeshTopology.Triangles) { firstVertex = 0, vertexCount = nv });
                _ballIdx.AddRange(sub);
            }
            int ni = _ballIdx.Count;
            if (Pow2(nv) != _bvCap) { _bvCap = Pow2(nv); _bmesh.SetVertexBufferParams(_bvCap, BLayout); }
            if (Pow2(ni) != _biCap) { _biCap = Pow2(ni); _bmesh.SetIndexBufferParams(_biCap, IndexFormat.UInt32); }
            _bmesh.SetVertexBufferData(_bverts, 0, 0, nv, 0, Quiet);
            _bmesh.SetIndexBufferData(_ballIdx, 0, 0, ni, Quiet);
            _bmesh.SetSubMeshes(_bdescs, 0, _bdescs.Count, Quiet);
            _bmesh.bounds = new Bounds(new Vector3(_ox + _w / 2, _oy + _h / 2, 0), new Vector3(_w * 4, _h * 4, 10));
        }

        // a layer that can be drawn straight into the target at clip level `level`: nothing but a clip (or nothing at all)
        // over plain fills and other such layers, within the stencil's 7 levels. An opacity too when the whole layer is
        // one fill: a group's opacity over a single shape is that shape at the product of the two (the cover pass draws
        // each pixel of a shape once, so nothing in the group overlaps): the rigs' shading, a clipped fill at 0.3-0.9.
        /// <summary>Whether drawing `nodes` stays in the one target, one pass: every layer in it is drawn in place
        /// (ClipInPlace), none on a target of its own.</summary>
        static bool OnePass(List<RenderNode> nodes)
        {
            foreach (var n in nodes) if (n is LayerNode l && !(SquishSquad.App.PerfLab.InPlace && InPlace(l, 0))) return false;
            return true;
        }

        static bool InPlace(LayerNode l, int level)
        {
            if (l.Mask != null || l.Filter != null || l.Additive) return false;
            if (l.Opacity < 0.999f && FillsIn(l.Children) != 1) return false;
            int inner = l.Clip != null ? level + 1 : level;
            if (inner > MaxClipLevel) return false;
            foreach (var c in l.Children)
            {
                if (c is FillNode cf) { if (cf.Additive) return false; }   // (plus-lighter adds onto the layer's own pixels)
                else if (c is LayerNode cl) { if (!InPlace(cl, inner)) return false; }
            }
            return true;
        }

        static int FillsIn(List<RenderNode> nodes)
        {
            int n = 0;
            foreach (var c in nodes) { if (c is FillNode) n++; else if (c is LayerNode cl) n += FillsIn(cl.Children) + (cl.Mask != null || cl.Filter != null ? 2 : 0); if (n > 1) break; }
            return n;
        }

        float _opacityIn = 1;   // the in-place layers' opacities above the fill being drawn (one fill only: InPlace)

        void ClipInPlace(LayerNode l, RenderTargetIdentifier into)
        {
            float outerOpacity = _opacityIn;
            _opacityIn *= l.Opacity;
            try { ClipInPlaceHere(l, into); } finally { _opacityIn = outerOpacity; }
        }

        void ClipInPlaceHere(LayerNode l, RenderTargetIdentifier into)
        {
            if (l.Clip == null) { Draw(l.Children, into); return; }
            int lv = _level;
            var here = _stencilAt[lv];
            var region = Box.Empty;
            foreach (var s in l.Clip)
            {
                int fan = Fans(s);
                if (fan < 0) continue;
                var b = s.Bounds;
                var bb = new Box { X0 = b.X0 - 1, Y0 = b.Y0 - 1, X1 = b.X1 + 1, Y1 = b.Y1 + 1 };
                int set = Quad(bb);
                int pass = s.Rule == FillRule.NonZero ? 0 : s.Rule == FillRule.EvenOdd ? 1 : 2;
                _cb.DrawMesh(_mesh, Matrix4x4.identity, here, fan, pass);   // the winding, where the level is this one
                _cb.DrawMesh(_mesh, Matrix4x4.identity, here, set, 3);      // there: one level up, the winding cleared
                region.Add(bb);
            }
            if (region.IsEmpty) return;   // (a clip of nothing hides everything in it)
            _level = lv + 1;
            if (_cull && Clips(l))
            {
                double vx0 = _vx0, vy0 = _vy0, vx1 = _vx1, vy1 = _vy1;
                if (NarrowTo(l)) Draw(l.Children, into);
                _vx0 = vx0; _vy0 = vy0; _vx1 = vx1; _vy1 = vy1;
            }
            else Draw(l.Children, into);
            _level = lv;
            _cb.DrawMesh(_mesh, Matrix4x4.identity, _stencilAt[lv + 1], Quad(region), 4);   // back down a level
        }

        void Fill(FillNode f)
        {
            var props = PaintProps(f.Paint, f.Opacity * _opacityIn, f.UserToPx, f.UserBox);
            if (props == null) return;
            Shape(f.Shape, props, f.Additive);
        }

        void Shape(Shape s, MaterialPropertyBlock props, bool additive = false)
        {
            // (2026-11-28) a convex fill at clip level 0 (the stencil all 0 there): its own fan drawn straight (the cover
            // shader's pass 1), every sample inside it once, as the stencil-then-cover pair gives, in one pass over the
            // shape instead of two (the cover pass is over the shape's whole box). Rects, circles, ellipses, a floor's
            // half-ellipse: on the A15 a room's walls and floor were most of its 0.5 s of GPU. PerfLab convex=0: as before.
            if (_level == 0 && SquishSquad.App.PerfLab.Convex && IsConvex(s))
            {
                int f = Fans(s);
                if (f >= 0) _cb.DrawMesh(_mesh, Matrix4x4.identity, additive ? _coverAdd : _cover, f, 1, props);
                return;
            }
            int fan = Fans(s);
            if (fan < 0) return;
            var b = s.Bounds;
            int cover = Quad(new Box { X0 = b.X0 - 1, Y0 = b.Y0 - 1, X1 = b.X1 + 1, Y1 = b.Y1 + 1 });
            int pass = s.Rule == FillRule.NonZero ? 0 : s.Rule == FillRule.EvenOdd ? 1 : 2;
            _cb.DrawMesh(_mesh, Matrix4x4.identity, _stencilAt[_level], fan, pass);
            _cb.DrawMesh(_mesh, Matrix4x4.identity, additive ? _coverAdd : _cover, cover, 0, props);
        }

        // One simple convex polygon: every turn the same way (collinear points allowed) and its x and y each turn back at
        // most twice around it (a star whose turns all go one way winds twice: not convex). Then any fill rule fills it
        // once inside, and its fan from the first point covers it exactly once.
        static bool IsConvex(Shape s)
        {
            if (s.Polygons.Count != 1) return false;
            var p = s.Polygons[0]; int n = p.Count;
            if (n < 3) return false;
            int sign = 0, xFlips = 0, yFlips = 0, xDir = 0, yDir = 0;
            double eps = 1e-9;
            for (int i = 0; i < n; i++)
            {
                var a = p[i]; var b = p[(i + 1) % n]; var c = p[(i + 2) % n];
                double ex = b.X - a.X, ey = b.Y - a.Y, fx = c.X - b.X, fy = c.Y - b.Y;
                double cross = ex * fy - ey * fx;
                double scale = Math.Abs(ex) + Math.Abs(ey) + Math.Abs(fx) + Math.Abs(fy);
                if (Math.Abs(cross) > eps * scale * scale)
                {
                    int sg = cross > 0 ? 1 : -1;
                    if (sign == 0) sign = sg; else if (sg != sign) return false;
                }
                if (ex != 0) { int d = ex > 0 ? 1 : -1; if (xDir != 0 && d != xDir) xFlips++; xDir = d; }
                if (ey != 0) { int d = ey > 0 ? 1 : -1; if (yDir != 0 && d != yDir) yFlips++; yDir = d; }
            }
            // (the last edge against the first isn't counted: a convex loop turns back twice in x and in y, a star 4+ times)
            return sign != 0 && xFlips <= 2 && yFlips <= 2;
        }

        // the temporaries' property ids, "_SquishVecTmp<n>", made once each (2026-11-29: a string and its id for every
        // temporary of every render)
        static int[] _tmpIds = Array.Empty<int>();
        static int TempId(int n)
        {
            if (n >= _tmpIds.Length)
            {
                var a = new int[Math.Max(32, n * 2)];
                Array.Copy(_tmpIds, a, _tmpIds.Length);
                for (int i = _tmpIds.Length; i < a.Length; i++) a[i] = Shader.PropertyToID("_SquishVecTmp" + i);
                _tmpIds = a;
            }
            return _tmpIds[n];
        }

        // a layer's multisampled texture its box's size (LayerTargets)
        int TempSized(int w, int h)
        {
            int id = TempId(_tempSeq++);
            _cb.GetTemporaryRT(id, Math.Max(1, w), Math.Max(1, h), 24, FilterMode.Bilinear, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, SquishSquad.App.PerfLab.Msaa);
            return id;
        }

        int Temp(bool msaa, RenderTextureFormat fmt)
        {
            int id = TempId(_tempSeq++);
            _cb.GetTemporaryRT(id, (int)_w, (int)_h, msaa ? 24 : 0, FilterMode.Bilinear, fmt, RenderTextureReadWrite.Default, msaa ? SquishSquad.App.PerfLab.Msaa : 1);
            return id;
        }

        // ---- layers made before the pass they're put back in (2026-11-30: Render) ----
        // a layer drawn into its own texture: the texture, its clip's and mask's, where they are and what it's put back over
        sealed class Made
        {
            public RenderTargetIdentifier Result; public int Clip = -1, Mask = -1, Over; public Vector4 MapMain, MapClip;
            public readonly List<int> Temps = new List<int>(8);
            public bool None, Moved;   // (nothing to put back; the target was left)
        }
        const int HoistMost = 4;   // (a picture with more: all its layers alive at once would be too much memory)
        bool _hoisting;
        readonly Dictionary<LayerNode, Made> _made = new Dictionary<LayerNode, Made>();
        static int OwnLayers(List<RenderNode> nodes)
        {
            int n = 0;
            foreach (var c in nodes) if (c is LayerNode l && !(SquishSquad.App.PerfLab.InPlace && InPlace(l, 0))) n += 1 + OwnLayers(l.Children) + (l.Mask != null ? OwnLayers(l.Mask.Children) : 0);
            return n;
        }
        // the layers among `nodes` that need targets of their own (one drawn in place holds none), made
        void Hoist(List<RenderNode> nodes)
        {
            foreach (var n in nodes)
            {
                if (!(n is LayerNode l) || (SquishSquad.App.PerfLab.InPlace && InPlace(l, 0)) || (_cull && Outside(l))) continue;
                int outerLevel = _level; float outerOpacity = _opacityIn; _level = 0; _opacityIn = 1;
                try { _made[l] = MakeLayer(l); } finally { _level = outerLevel; _opacityIn = outerOpacity; }
            }
        }
        void Into(RenderTargetIdentifier t)
        {
            // (hoisted: each target is drawn in one pass, so only its resolved colour is kept)
            if (_hoisting) _cb.SetRenderTarget(t, RenderBufferLoadAction.DontCare, Samples(SquishSquad.App.PerfLab.Msaa) > 1 ? RenderBufferStoreAction.Resolve : RenderBufferStoreAction.Store, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare);
            else _cb.SetRenderTarget(t);
        }

        void Layer(LayerNode l, RenderTargetIdentifier parent)
        {
            // (a fresh target's stencil is level 0; the parent's level is always 0 here: InPlace never lets a layer
            //  that needs a target of its own sit inside a clip drawn in place)
            int outerLevel = _level; float outerOpacity = _opacityIn; _level = 0; _opacityIn = 1;
            try { LayerTargets(l, parent); } finally { _level = outerLevel; _opacityIn = outerOpacity; }
        }

        // (2026-11-28) a layer drawn into a target the size of its content's box on the target (the shared Bucket sizes,
        // its own px -> clip map) and put back over that box only, when the box is well under the whole target: before,
        // every layer was a whole-target multisampled texture made, cleared, drawn, resolved and composited over the whole
        // target, and on the A15's tiled GPU each one cost about as much as the target's area (the house map: 37 layers,
        // ~0.9 s of GPU; a room's base: 5 layers, ~0.4 s). Its clip and mask textures come in the same box. PerfLab
        // regions=0: whole-target layers again.
        Matrix4x4 _proj;          // the current target's px -> clip (the root's: _fullProj)
        Vector4 _srcMap;          // the layer texture a filter's first pass reads: (x0, y0, w, h) in px
        static readonly int MapMainId = Shader.PropertyToID("_MapMain"), MapClipId = Shader.PropertyToID("_MapClip");

        // the box (target px) the nodes draw in: their shapes' boxes, a filtered layer's filter region; false when a
        // filtered layer has no region (it may cover the whole target)
        public static bool ContentBox(List<RenderNode> nodes, ref Box b)
        {
            foreach (var n in nodes)
            {
                if (n is FillNode f) b.Add(f.Shape.Bounds);
                else if (n is LayerNode l)
                {
                    if (l.Filter != null && SquishSquad.App.PerfLab.Filters)
                    {
                        var r = Region(l, l.Filter);
                        if (r.IsEmpty) return false;
                        b.Add(r);
                    }
                    if (!ContentBox(l.Children, ref b)) return false;
                }
            }
            return true;
        }

        void LayerTargets(LayerNode l, RenderTargetIdentifier parent)
        {
            var m = MakeLayer(l);
            if (m.Moved) _cb.SetRenderTarget(parent);
            if (!m.None) PutBack(l, m);
            foreach (var t in m.Temps) _cb.ReleaseTemporaryRT(t);
        }

        // the layer drawn into a texture of its own (and its filter's result, its clip's and mask's textures); the target
        // left is anyone's
        Made MakeLayer(LayerNode l)
        {
            if (!_reaching || !Clips(l)) return MakeLayerHere(l);
            double vx0 = _vx0, vy0 = _vy0, vx1 = _vx1, vy1 = _vy1;
            try { return NarrowTo(l) ? MakeLayerHere(l) : new Made { None = true }; }
            finally { _vx0 = vx0; _vy0 = vy0; _vx1 = vx1; _vy1 = vy1; }
        }
        Made MakeLayerHere(LayerNode l)
        {
            var made = new Made();
            var outerProj = _proj;
            // the layer's box: its content's, 2 px of margin, on the target; whole-target when it's most of it
            int bx0 = _ox, by0 = _oy, bx1 = _ox + (int)Math.Ceiling(_w), by1 = _oy + (int)Math.Ceiling(_h), lw = (int)_w, lh = (int)_h;
            bool region = false;
            double vx0 = _vx0, vy0 = _vy0, vx1 = _vx1, vy1 = _vy1;
            if (_reaching)
            {
                double ex = l.Filter != null ? OwnReach(l) : 0;
                var cb = Box.Empty;
                bool known = ContentBox(l.Children, ref cb);
                if (known && l.Filter != null && SquishSquad.App.PerfLab.Filters) { var fr = Region(l, l.Filter); if (fr.IsEmpty) known = false; else cb.Add(fr); }
                if (!known) cb = new Box { X0 = vx0 - ex, Y0 = vy0 - ex, X1 = vx1 + ex, Y1 = vy1 + ex };
                if (cb.IsEmpty) { made.None = true; return made; }
                int x0 = (int)Math.Floor(Math.Max(vx0 - ex, Math.Floor(cb.X0) - 2)), y0 = (int)Math.Floor(Math.Max(vy0 - ex, Math.Floor(cb.Y0) - 2));
                int x1 = (int)Math.Ceiling(Math.Min(vx1 + ex, Math.Ceiling(cb.X1) + 2)), y1 = (int)Math.Ceiling(Math.Min(vy1 + ex, Math.Ceiling(cb.Y1) + 2));
                if (x1 <= x0 || y1 <= y0) { made.None = true; return made; }   // (off the tile)
                region = true; bx0 = x0; by0 = y0; bx1 = x1; by1 = y1; lw = Bucket(x1 - x0, 4096); lh = Bucket(y1 - y0, 4096);
                _vx0 = x0; _vy0 = y0; _vx1 = x1; _vy1 = y1;
            }
            else if (SquishSquad.App.PerfLab.Regions)
            {
                var cb = Box.Empty;
                // (a filtered layer: its filter region too, which the filter's first pass reads the layer over)
                bool known = ContentBox(l.Children, ref cb);
                if (known && l.Filter != null && SquishSquad.App.PerfLab.Filters) { var fr = Region(l, l.Filter); if (fr.IsEmpty) known = false; else cb.Add(fr); }
                if (known)
                {
                    if (l.Filter == null && Clips(l)) { var c = ClipBox(l); if (c.IsEmpty) { made.None = true; return made; } if (!cb.IsEmpty) cb = new Box { X0 = Math.Max(cb.X0, c.X0), Y0 = Math.Max(cb.Y0, c.Y0), X1 = Math.Min(cb.X1, c.X1), Y1 = Math.Min(cb.Y1, c.Y1) }; }
                    if (cb.IsEmpty) { made.None = true; return made; }   // (nothing drawn)
                    int x0 = (int)Math.Max(_ox, Math.Floor(cb.X0) - 2), y0 = (int)Math.Max(_oy, Math.Floor(cb.Y0) - 2);
                    int x1 = (int)Math.Min(_ox + Math.Ceiling(_w), Math.Ceiling(cb.X1) + 2), y1 = (int)Math.Min(_oy + Math.Ceiling(_h), Math.Ceiling(cb.Y1) + 2);
                    if (x1 <= x0 || y1 <= y0) { made.None = true; return made; }   // (off the target)
                    int rw = Bucket(x1 - x0, (int)Math.Ceiling(_w)), rh = Bucket(y1 - y0, (int)Math.Ceiling(_h));
                    if ((double)rw * rh < 0.6 * _w * _h) { region = true; bx0 = x0; by0 = y0; bx1 = x1; by1 = y1; lw = rw; lh = rh; }
                }
            }
            var map = region ? new Vector4(bx0, by0, lw, lh) : new Vector4(_ox, _oy, _w, _h);
            var regionProj = region ? GL.GetGPUProjectionMatrix(Matrix4x4.Ortho(bx0, bx0 + lw, by0 + lh, by0, -1, 1), true) : outerProj;
            if (_hoisting) { Hoist(l.Children); if (l.Mask != null && SquishSquad.App.PerfLab.Masks) Hoist(l.Mask.Children); }
            made.Moved = true;
            int layer = region ? TempSized(lw, lh) : Temp(true, RenderTextureFormat.ARGB32);
            Into(layer);
            _cb.ClearRenderTarget(true, true, Color.clear);
            if (region) { _proj = regionProj; _cb.SetGlobalMatrix(PxToClip, regionProj); }
            else { _proj = _fullProj; _cb.SetGlobalMatrix(PxToClip, _fullProj); }
            Draw(l.Children, layer);
            var temps = made.Temps;
            temps.Add(layer);
            RenderTargetIdentifier result = layer;
            int over = region ? Quad(new Box { X0 = bx0, Y0 = by0, X1 = bx1, Y1 = by1 }) : _fullQuad;   // what the layer is put back over: its box, the whole target, or a filter's region
            bool filtered = false;
            // (the filter's result is where the layer is put back: in what's round it)
            double lx0 = _vx0, ly0 = _vy0, lx1 = _vx1, ly1 = _vy1;
            _vx0 = vx0; _vy0 = vy0; _vx1 = vx1; _vy1 = vy1;
            if (l.Filter != null && SquishSquad.App.PerfLab.Filters)
            {
                _srcMap = map;
                result = Filter(l, layer, temps, out over);
                if (over < 0) { made.None = true; _proj = outerProj; _cb.SetGlobalMatrix(PxToClip, outerProj); return made; }   // (its region is off the target)
                filtered = true;
                _cb.SetGlobalMatrix(PxToClip, region ? regionProj : _fullProj);   // (the clip and mask below: in the layer's box)
            }

            int clip = -1, mask = -1;
            if (l.Clip != null)
            {
                clip = region ? TempSized(lw, lh) : Temp(true, RenderTextureFormat.ARGB32); temps.Add(clip);
                Into(clip);
                _cb.ClearRenderTarget(true, true, Color.clear);
                var white = SolidProps(new RGBA(1, 1, 1, 1), 1);
                foreach (var s in l.Clip) Shape(s, white);
            }
            if (l.Mask != null && SquishSquad.App.PerfLab.Masks)
            {
                mask = region ? TempSized(lw, lh) : Temp(true, RenderTextureFormat.ARGB32); temps.Add(mask);
                Into(mask);
                _cb.ClearRenderTarget(true, true, Color.clear);
                _vx0 = lx0; _vy0 = ly0; _vx1 = lx1; _vy1 = ly1;
                Draw(l.Mask.Children, mask);
                _vx0 = vx0; _vy0 = vy0; _vx1 = vx1; _vy1 = vy1;
            }

            _proj = outerProj;
            _cb.SetGlobalMatrix(PxToClip, outerProj);
            // (the layer's texture: its box's, or after a filter a whole-target one; the clip and mask: the box's)
            made.Result = result; made.Clip = clip; made.Mask = mask; made.Over = over;
            made.MapMain = filtered ? (_reaching ? _backMap : new Vector4(_ox, _oy, _w, _h)) : map; made.MapClip = map;
            return made;
        }

        // ... and put back onto the target being drawn
        void PutBack(LayerNode l, Made m)
        {
            var p = Props();
            p.SetVector(MapMainId, m.MapMain);
            p.SetVector(MapClipId, m.MapClip);
            p.SetFloat("_Opacity", l.Opacity);
            p.SetFloat("_UseClip", m.Clip >= 0 ? 1 : 0);
            p.SetFloat("_UseMask", m.Mask >= 0 ? 1 : 0);
            var r = l.MaskRegionPx;
            p.SetVector("_MaskRect", r.IsEmpty ? new Vector4(-1e6f, -1e6f, 1e6f, 1e6f) : new Vector4((float)r.X0, (float)r.Y0, (float)r.X1, (float)r.Y1));
            _cb.SetGlobalTexture(MainTex, m.Result);
            if (m.Clip >= 0) _cb.SetGlobalTexture(ClipTex, m.Clip);
            if (m.Mask >= 0) _cb.SetGlobalTexture(MaskTex, m.Mask);
            _cb.DrawMesh(_mesh, Matrix4x4.identity, l.Additive ? _compositeAdd : _composite, m.Over, 0, p);
        }

        // ---- how much a node costs to draw (BakePlan) ---------------------------------------------------------------------
        /// <summary>About the px the GPU shades for `n` where `t` is (its records' CPU counted in too).</summary>
        public static double Work(RenderNode n, Box t)
        {
            if (n is FillNode f)
            {
                double a = On(f.Shape.Bounds, t);
                if (a <= 0) return 0;
                int verts = 0; foreach (var p in f.Shape.Polygons) verts += p.Count;
                double paint = f.Paint.Kind == PaintKind.Solid ? 1 : 1.6;
                return IsConvex(f.Shape) ? a * paint + 1500 + verts * 15 : a * (paint + 2) + 5000 + verts * 30;
            }
            if (!(n is LayerNode l)) return 0;
            double work = 0;
            if (Clips(l))
            {
                var c = ClipBox(l);
                if (c.IsEmpty) return 0;
                t = new Box { X0 = Math.Max(t.X0, c.X0), Y0 = Math.Max(t.Y0, c.Y0), X1 = Math.Min(t.X1, c.X1), Y1 = Math.Min(t.Y1, c.Y1) };
                if (t.IsEmpty) return 0;
            }
            foreach (var c in l.Children) work += Work(c, t);
            if (l.Clip != null) foreach (var s in l.Clip) { double a = On(s.Bounds, t); if (a > 0) work += a * 2 + 5000; }
            if (InPlace(l, 0)) return work;
            var box = Box.Empty;
            double area = ContentBox(l.Children, ref box) ? On(box, t) : t.W * t.H;
            if (area <= 0 && l.Filter == null) return 0;
            work += area * 2 + 40000;   // (a target of its own: cleared, resolved, put back)
            if (l.Mask != null) { work += area * 2 + 30000; foreach (var c in l.Mask.Children) work += Work(c, t); }
            if (l.Filter != null)
            {
                var r = Region(l, l.Filter);
                double ra = r.IsEmpty ? t.W * t.H : On(r, t);
                if (ra <= 0) return 0;
                work += ra * 3 + 40000;
                foreach (var prim in l.Filter.Children)
                {
                    if (prim.Tag == "feGaussianBlur")
                    {
                        double sigma = Sigma(prim, l);
                        int div = sigma < 2 ? 1 : sigma >= 8 ? 4 : 2;
                        work += ra / (div * div) * 2 * (2 + 6 * sigma / div) + 40000;
                    }
                    else work += ra * 2 + 20000;
                }
            }
            return work;
        }
        static double Sigma(SvgNode prim, LayerNode l)
        {
            var sd = (prim["stdDeviation"] ?? "0").Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            double s = 0; foreach (var x in sd) s = Math.Max(s, SvgNum.Parse(x));
            return s * l.UserToPx.Scale;
        }
        static double On(Box b, Box t)
        {
            if (b.IsEmpty) return 0;
            double x = Math.Min(t.X1, b.X1 + 1) - Math.Max(t.X0, b.X0 - 1), y = Math.Min(t.Y1, b.Y1 + 1) - Math.Max(t.Y0, b.Y0 - 1);
            return x > 0 && y > 0 ? x * y : 0;
        }
        /// <summary>How far (px) what a px shows can come from: the filters' blurs, offsets and displacements, one inside another.</summary>
        public static int Reach(List<RenderNode> nodes)
        {
            int most = 0;
            foreach (var n in nodes)
            {
                if (!(n is LayerNode l)) continue;
                int r = Reach(l.Children);
                if (l.Mask != null) r = Math.Max(r, Reach(l.Mask.Children));
                if (l.Filter != null) r += (int)OwnReach(l);
                most = Math.Max(most, r);
            }
            return most;
        }
        static double OwnReach(LayerNode l)
        {
            double own = 2;
            foreach (var p in l.Filter.Children)
            {
                if (p.Tag == "feGaussianBlur") own += 3 * Sigma(p, l) + 8;
                else if (p.Tag == "feOffset") { var d = l.UserToPx.ApplyVector(new Vec2(p.Num("dx"), p.Num("dy"))); own += Math.Max(Math.Abs(d.X), Math.Abs(d.Y)) + 1; }
                else if (p.Tag == "feDisplacementMap") own += Math.Abs(p.Num("scale")) * l.UserToPx.Scale / 2 + 1;
                else if (p.Tag == "feMorphology") own += 32;
            }
            return Math.Ceiling(own);
        }
        /// <summary>A filter in it makes noise (a whole target's texture: BakePlan).</summary>
        public static bool HasNoise(List<RenderNode> nodes)
        {
            foreach (var n in nodes)
                if (n is LayerNode l)
                {
                    if (l.Filter != null) foreach (var p in l.Filter.Children) if (p.Tag == "feTurbulence") return true;
                    if (HasNoise(l.Children) || (l.Mask != null && HasNoise(l.Mask.Children))) return true;
                }
            return false;
        }

        // ---- filters: the <filter>'s primitives in order, each one pass (or a cached noise texture) ------------------
        // Every pass covers only the filter's region (SVG's filter region: the box -10 % / 120 % by default), into
        // textures that size (2026-11-27, before: every pass a whole-target float texture, and a house room's shadows
        // kept the A15's GPU busy 30 s, ~550 MB). The layer comes in from the whole target (pass 0), the result goes back
        // into a whole-target texture over the region only, and the layer is composited over the region only.
        Matrix4x4 _fullProj;
        int _regionQuad, _rw, _rh;
        Vector4 _regionMap, _fullMap;
        static readonly int MainMapId = Shader.PropertyToID("_MainMap"), SecondMapId = Shader.PropertyToID("_SecondMap"), ValidId = Shader.PropertyToID("_Valid"), RectId = Shader.PropertyToID("_Rect");

        // a region's textures come in a few sizes (64, 96, 128, 192, 256, ... up to the target's): Unity keeps temporary
        // textures by size and gives a released one to the next that asks the same, so the many filters of a house room
        // share a few. With every region its own size none was shared, all of them lived at once, and the A15 closed
        // the app for memory in MY HOUSE (2.1 GB, 2026-11-27).
        public static int Bucket(int n, int most)
        {
            int b = 64;
            while (b < n) { int h = b + b / 2; if (h >= n) { b = h; break; } b *= 2; }
            return Math.Max(n, Math.Min(b, most));
        }

        int TempRegion(RenderTextureFormat fmt, int div = 1)
        {
            int id = TempId(_tempSeq++);
            _cb.GetTemporaryRT(id, Math.Max(1, _rw / div), Math.Max(1, _rh / div), 0, FilterMode.Bilinear, fmt, RenderTextureReadWrite.Default, 1);
            return id;
        }

        RenderTargetIdentifier Filter(LayerNode l, int source, List<int> temps, out int over)
        {
            var f = l.Filter;
            // the region in whole px, on the target (no region: the whole target)
            var region = Region(l, f);
            double ex = _reaching ? OwnReach(l) : 0;
            double x0 = _vx0 - ex, y0 = _vy0 - ex, x1 = _vx1 + ex, y1 = _vy1 + ex;
            if (!region.IsEmpty)
            {
                x0 = Math.Max(Math.Floor(x0), Math.Floor(region.X0)); y0 = Math.Max(Math.Floor(y0), Math.Floor(region.Y0));
                // (a tile of a bigger picture, BakeJob: a blur at a half or a quarter is on the same grid as in the whole picture,
                //  from the region's own corner; what's before the tile's edge is in its gutter)
                if (_cull && x0 > Math.Floor(region.X0)) x0 -= (x0 - Math.Floor(region.X0)) % 4;
                if (_cull && y0 > Math.Floor(region.Y0)) y0 -= (y0 - Math.Floor(region.Y0)) % 4;
                x1 = Math.Min(Math.Ceiling(x1), Math.Ceiling(region.X1)); y1 = Math.Min(Math.Ceiling(y1), Math.Ceiling(region.Y1));
            }
            if (x1 - x0 < 1 || y1 - y0 < 1) { over = -1; return source; }
            if (_vlogThis && SquishSquad.App.PerfLab.VFilters)
            {
                var sb = new System.Text.StringBuilder();
                foreach (var prim in f.Children) { sb.Append(prim.Tag); if (prim.Tag == "feGaussianBlur") sb.Append(" sd ").Append(prim["stdDeviation"]).Append(" x").Append(l.UserToPx.Scale.ToString("0.##")); sb.Append(", "); }
                SquishSquad.App.PerfLab.VLogLine($"filter '{f["id"]}' on {(int)_w}x{(int)_h}: region {(int)(x1 - x0)}x{(int)(y1 - y0)}: {sb}");
            }
            // the region's textures: from its top-left, at least its size (what's past the region is never drawn or read)
            _rw = Bucket((int)(x1 - x0), _reaching ? 4096 : (int)Math.Ceiling(_w)); _rh = Bucket((int)(y1 - y0), _reaching ? 4096 : (int)Math.Ceiling(_h));
            _regionQuad = Quad(new Box { X0 = x0, Y0 = y0, X1 = x1, Y1 = y1 });
            _regionMap = new Vector4((float)x0, (float)y0, _rw, _rh);
            _fullMap = new Vector4(_ox, _oy, _w, _h);
            _cb.SetGlobalVector(SecondMapId, _regionMap);
            _cb.SetGlobalVector(ValidId, new Vector4((float)x0, (float)y0, (float)x1, (float)y1));
            _cb.SetGlobalMatrix(PxToClip, GL.GetGPUProjectionMatrix(Matrix4x4.Ortho((float)x0, (float)(x0 + _rw), (float)(y0 + _rh), (float)y0, -1, 1), true));

            // (2026-11-29: the results' dictionary kept, not one a filter every render; a filter never draws another layer,
            //  so one is enough)
            var results = _results;
            results.Clear();
            int src = TempRegion(FilterFormat); temps.Add(src);
            Pass(0, src, source, null, null, true);
            results["SourceGraphic"] = src;
            RenderTargetIdentifier last = src;
            var inv = l.UserToPx.Inverse();
            double scale = l.UserToPx.Scale;
            RenderTargetIdentifier In(string name) => name != null && results.TryGetValue(name, out var r) ? r : last;   // (a local function called directly: no closure on the heap)
            foreach (var prim in f.Children)
            {
                RenderTargetIdentifier outp;
                var mp = Props();
                switch (prim.Tag)
                {
                    case "feTurbulence":
                    {
                        // (the noise is a whole-target texture: copied to the region's size like every other result)
                        var noise = Noise(prim, l.UserToPx);
                        mp.SetVector(RectId, new Vector4(-1e6f, -1e6f, 1e6f, 1e6f));
                        int o = TempRegion(FilterFormat); temps.Add(o);
                        PassTexFull(11, o, noise, mp);
                        outp = o;
                        break;
                    }
                    case "feImage":
                    {
                        var href = prim["href"] ?? prim["xlink:href"] ?? "";
                        if (!Images.TryGetValue(href, out var img) || img.tex == null) { outp = Blank(temps); break; }
                        // px -> user -> image box (0..1, v up)
                        double x = prim.Num("x"), y = prim.Num("y"), w = prim.Num("width", 1), h = prim.Num("height", 1);
                        var toImg = new Affine(1 / w, 0, 0, -1 / h, -x / w, 1 + y / h) * inv;
                        mp.SetVector("_Img0", new Vector4((float)toImg.A, (float)toImg.C, (float)toImg.E, 1));
                        mp.SetVector("_Img1", new Vector4((float)toImg.B, (float)toImg.D, (float)toImg.F, 0));
                        mp.SetVector("_P", new Vector4(img.repeat.x, img.repeat.y, 0, 0));
                        int o = TempRegion(FilterFormat); temps.Add(o);
                        PassTex(7, o, img.tex, mp);
                        outp = o;
                        break;
                    }
                    case "feColorMatrix":
                    {
                        var m = ColorMatrixOf(prim);
                        mp.SetVector("_M0", new Vector4(m[0], m[1], m[2], m[3])); mp.SetVector("_M1", new Vector4(m[5], m[6], m[7], m[8]));
                        mp.SetVector("_M2", new Vector4(m[10], m[11], m[12], m[13])); mp.SetVector("_M3", new Vector4(m[15], m[16], m[17], m[18]));
                        mp.SetVector("_M4", new Vector4(m[4], m[9], m[14], m[19]));
                        int o = TempRegion(FilterFormat); temps.Add(o);
                        Pass(2, o, In(prim["in"]), null, mp);
                        outp = o;
                        break;
                    }
                    case "feComposite":
                    {
                        var op = prim["operator"] ?? "over";
                        mp.SetVector("_K", new Vector4(op == "in" ? 1 : op == "out" ? 2 : op == "atop" ? 3 : op == "xor" ? 4 : 0, 0, 0, 0));
                        int o = TempRegion(FilterFormat); temps.Add(o);
                        Pass(3, o, In(prim["in"]), In(prim["in2"]), mp);
                        outp = o;
                        break;
                    }
                    case "feBlend":
                    {
                        var mode = prim["mode"] ?? "normal";
                        mp.SetVector("_K", new Vector4(mode == "multiply" ? 1 : mode == "screen" ? 2 : 0, 0, 0, 0));
                        int o = TempRegion(FilterFormat); temps.Add(o);
                        Pass(4, o, In(prim["in"]), In(prim["in2"]), mp);
                        outp = o;
                        break;
                    }
                    case "feDisplacementMap":
                    {
                        int Ch(string v) { int k = "RGBA".IndexOf((v ?? "A")[0]); return k < 0 ? 3 : k; }
                        mp.SetVector("_P", new Vector4((float)(prim.Num("scale") * scale), Ch(prim["xChannelSelector"]), Ch(prim["yChannelSelector"]), 0));
                        int o = TempRegion(FilterFormat); temps.Add(o);
                        Pass(5, o, In(prim["in"]), In(prim["in2"]), mp);
                        outp = o;
                        break;
                    }
                    case "feGaussianBlur":
                    {
                        var (sd0, sd1) = StdDeviation(prim["stdDeviation"]);
                        float sx = (float)(sd0 * scale), sy = (float)(sd1 * scale);
                        // a blur of 2 px or more at half resolution, 2 px a tap (the way games blur: a soft blur looks the
                        // same, for a quarter of the pixels and half the taps; the passes map px to the region, so a
                        // half-size texture of it just works)
                        // 2026-11-27: a blur of 8 px or more at a quarter (still 2+ px a tap there) in pictures drawn once:
                        // the Catalog's book (three blurs of 22-42 px over a whole-screen piece) took 374 ms of the A15's
                        // GPU at half, the taps of each pass (region / div)^2 x (6 sigma / div). Live creatures keep half
                        // (drawn every frame, moving: a coarser grid could shimmer). PerfLab bigblur=0: half again.
                        float sMin = Math.Min(sx, sy);
                        int div = !SquishSquad.App.PerfLab.HalfBlur || sMin < 2 ? 1 : sMin >= 8 && !_live && SquishSquad.App.PerfLab.BigBlur ? 4 : 2;
                        int a = TempRegion(FilterFormat, div), b = TempRegion(FilterFormat, div); temps.Add(a); temps.Add(b);
                        var mx = Props(); mx.SetVector("_P", new Vector4(div, 0, sx / div, 0));
                        Pass(6, a, In(prim["in"]), null, mx);
                        mp.SetVector("_P", new Vector4(0, div, sy / div, 0));
                        Pass(6, b, a, null, mp);
                        outp = b;
                        break;
                    }
                    case "feOffset":
                    {
                        var d = l.UserToPx.ApplyVector(new Vec2(prim.Num("dx"), prim.Num("dy")));
                        mp.SetVector("_P", new Vector4((float)d.X, (float)d.Y, 0, 0));
                        int o = TempRegion(FilterFormat); temps.Add(o);
                        Pass(9, o, In(prim["in"]), null, mp);
                        outp = o;
                        break;
                    }
                    case "feFlood":
                    {
                        Colors.TryParse(prim.Prop("flood-color") ?? "#000", out var c);
                        mp.SetVector("_Color", new Vector4(c.R, c.G, c.B, c.A * Mathf.Clamp01(SvgNum.Parse(prim.Prop("flood-opacity") ?? "1", 1))));
                        int o = TempRegion(FilterFormat); temps.Add(o);
                        Pass(8, o, null, null, mp);
                        outp = o;
                        break;
                    }
                    case "feMerge":
                    {
                        RenderTargetIdentifier acc = Blank(temps);
                        foreach (var node in prim.Children)
                        {
                            if (node.Tag != "feMergeNode") continue;
                            int o = TempRegion(FilterFormat); temps.Add(o);
                            Pass(10, o, In(node["in"]), acc, null);
                            acc = o;
                        }
                        outp = acc;
                        break;
                    }
                    default:
                        outp = In(prim["in"]);
                        break;
                }
                last = outp;
                var res = prim["result"];
                if (res != null) results[res] = outp;
            }
            if (_reaching)
            {
                // (a tile: into the region's own texture, which may reach past it)
                int rb = TempRegion(RenderTextureFormat.ARGB32); temps.Add(rb);
                Pass(1, rb, last, null, null);
                _backMap = _regionMap;
                over = _regionQuad;
                return rb;
            }
            // back to sRGB, into a whole-target texture, over the region only (the composite reads only there)
            _cb.SetGlobalMatrix(PxToClip, _fullProj);
            int back = Temp(false, RenderTextureFormat.ARGB32); temps.Add(back);
            Pass(1, back, last, null, null);
            over = _regionQuad;
            return back;
        }
        readonly Dictionary<string, RenderTargetIdentifier> _results = new Dictionary<string, RenderTargetIdentifier>();

        // (2026-11-29) a blur's stdDeviation and a colour matrix as parsed from their attributes, by the attributes' text: a
        // creature's frame parsed them again every frame (a split, its strings, a new matrix). Main thread only, as every
        // render; emptied past a few hundred (a value animated frame by frame).
        static readonly Dictionary<string, (double x, double y)> _sdParsed = new Dictionary<string, (double, double)>();
        static readonly Dictionary<(string type, string values), float[]> _cmParsed = new Dictionary<(string, string), float[]>();
        static (double x, double y) StdDeviation(string attr)
        {
            attr ??= "0";
            if (_sdParsed.TryGetValue(attr, out var v)) return v;
            var sd = attr.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            double x = sd.Length > 0 ? SvgNum.Parse(sd[0]) : 0, y = sd.Length > 1 ? SvgNum.Parse(sd[1]) : x;
            if (_sdParsed.Count >= 256) _sdParsed.Clear();
            return _sdParsed[attr] = (x, y);
        }
        // (the matrix is only read: one array shared by every filter with the same attributes)
        static float[] ColorMatrixOf(SvgNode p)
        {
            var key = (p["type"], p["values"]);
            if (_cmParsed.TryGetValue(key, out var m)) return m;
            if (_cmParsed.Count >= 256) _cmParsed.Clear();
            return _cmParsed[key] = ColorMatrix(p);
        }

        static Box Region(LayerNode l, SvgNode f)
        {
            var b = l.UserBox;
            if (b.IsEmpty) return Box.Empty;
            Box r;
            if (f["filterUnits"] == "userSpaceOnUse") r = new Box { X0 = f.Num("x", -1e6f), Y0 = f.Num("y", -1e6f), X1 = f.Num("x", -1e6f) + f.Num("width", 2e6f), Y1 = f.Num("y", -1e6f) + f.Num("height", 2e6f) };
            else
            {
                double fx = Colors.Fraction(f["x"], -0.1), fy = Colors.Fraction(f["y"], -0.1), fw = Colors.Fraction(f["width"], 1.2), fh = Colors.Fraction(f["height"], 1.2);
                r = new Box { X0 = b.X0 + fx * b.W, Y0 = b.Y0 + fy * b.H, X1 = b.X0 + (fx + fw) * b.W, Y1 = b.Y0 + (fy + fh) * b.H };
            }
            var px = Box.Empty;
            var m = l.UserToPx;   // (its four corners: 2026-11-29, not a new array of them each time)
            px.Add(m.Apply(new Vec2(r.X0, r.Y0))); px.Add(m.Apply(new Vec2(r.X1, r.Y0))); px.Add(m.Apply(new Vec2(r.X0, r.Y1))); px.Add(m.Apply(new Vec2(r.X1, r.Y1)));
            return px;
        }

        RenderTargetIdentifier Blank(List<int> temps)
        {
            int o = TempRegion(FilterFormat); temps.Add(o);
            _cb.SetRenderTarget(o);
            _cb.ClearRenderTarget(false, true, Color.clear);
            return o;
        }

        // a filter pass over the region (its quad); `into` is drawn whole there, so what it held isn't loaded first.
        // `aFull`: `a` is a whole-target texture (the layer), not one of the region's.
        void Pass(int pass, int into, RenderTargetIdentifier? a, RenderTargetIdentifier? b, MaterialPropertyBlock p, bool aFull = false)
        {
            if (a.HasValue) _cb.SetGlobalTexture(MainTex, a.Value);
            if (b.HasValue) _cb.SetGlobalTexture(SecondTex, b.Value);
            _cb.SetGlobalVector(MainMapId, aFull ? _srcMap : _regionMap);
            _cb.SetRenderTarget(into, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
            _cb.DrawMesh(_mesh, Matrix4x4.identity, _filter, _regionQuad, pass, p);
        }

        void PassTex(int pass, int into, Texture tex, MaterialPropertyBlock p)
        {
            _cb.SetGlobalTexture(MainTex, tex);
            _cb.SetRenderTarget(into, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
            _cb.DrawMesh(_mesh, Matrix4x4.identity, _filter, _regionQuad, pass, p);
        }

        // a whole-target texture (the noise) read into a region texture
        void PassTexFull(int pass, int into, Texture tex, MaterialPropertyBlock p)
        {
            _cb.SetGlobalVector(MainMapId, _fullMap);
            PassTex(pass, into, tex, p);
        }

        // (2026-11-29) the last few noise keys made, by what they were made from (the primitive's attributes as given, the
        // target, the placement): a frame drawing the same noise again finds its key without parsing and formatting it
        struct NoiseAsk { public string Bf, Oct, Seed, Type; public float W, H; public int Ox, Oy; public double A, D, E, F; public string Key; }
        readonly NoiseAsk[] _noiseAsks = new NoiseAsk[4];
        int _noiseAskNext;

        // feTurbulence over the whole target, in the filtered element's user space: computed once per settings and
        // placement (the creature's frame doesn't move), premultiplied linearRGB like the other filter results
        Texture Noise(SvgNode prim, Affine userToPx)
        {
            string aBf = prim["baseFrequency"], aOct = prim["numOctaves"], aSeed = prim["seed"], aType = prim["type"];
            for (int i = 0; i < _noiseAsks.Length; i++)
            {
                ref var q = ref _noiseAsks[i];
                if (q.Key != null && q.Bf == aBf && q.Oct == aOct && q.Seed == aSeed && q.Type == aType && q.W == _w && q.H == _h && q.Ox == _ox && q.Oy == _oy
                    && q.A == userToPx.A && q.D == userToPx.D && q.E == userToPx.E && q.F == userToPx.F && _noise.TryGetValue(q.Key, out var hit) && hit != null) return hit;
            }
            var bf = (aBf ?? "0").Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            double fx = bf.Length > 0 ? SvgNum.Parse(bf[0]) : 0, fy = bf.Length > 1 ? SvgNum.Parse(bf[1]) : fx;
            int oct = (int)prim.Num("numOctaves", 1); long seed = (long)Math.Round(prim.Num("seed", 0));
            bool fractal = aType == "fractalNoise";
            string key = $"{fx},{fy},{oct},{seed},{fractal},{_w}x{_h}@{_ox},{_oy},{userToPx.A:0.####},{userToPx.D:0.####},{userToPx.E:0.##},{userToPx.F:0.##}";
            _noiseAsks[_noiseAskNext] = new NoiseAsk { Bf = aBf, Oct = aOct, Seed = aSeed, Type = aType, W = _w, H = _h, Ox = _ox, Oy = _oy, A = userToPx.A, D = userToPx.D, E = userToPx.E, F = userToPx.F, Key = key };
            _noiseAskNext = (_noiseAskNext + 1) % _noiseAsks.Length;
            if (_noise.TryGetValue(key, out var had) && had != null) return had;
            int w = (int)_w, h = (int)_h;
            if (SquishSquad.App.PerfLab.GpuNoise)
            {
                var g = NoiseGpu(seed, userToPx.Inverse() * Affine.Translate(_ox, _oy), fx, fy, oct, fractal, w, h);
                if (g != null) { _noise[key] = g; return g; }
            }
            var tex = new Texture2D(w, h, TextureFormat.RGBAHalf, false, true) { name = "noise " + key, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
            var px = new Color[w * h];
            var T = Turbulence.For(seed);
            var inv = userToPx.Inverse() * Affine.Translate(_ox, _oy);   // (the target's px from its origin)
            var pt = new double[2];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    var u = inv.Apply(new Vec2(x + 0.5, y + 0.5));
                    pt[0] = u.X; pt[1] = u.Y;
                    float r = Ch(T, 0), g = Ch(T, 1), b = Ch(T, 2), a = Ch(T, 3);
                    // texture rows go bottom-up: row 0 is the bottom of the target
                    px[(h - 1 - y) * w + x] = new Color(r * a, g * a, b * a, a);
                }
            float Ch(Turbulence t, int c) { double v = t.Turb(c, pt, fx, fy, oct, fractal); if (fractal) v = (v + 1) / 2; return (float)Math.Max(0, Math.Min(1, v)); }
            tex.SetPixels(px);
            tex.Apply(false, true);
            _noise[key] = tex;
            return tex;
        }

        // (2026-11-28) the same noise drawn by the GPU (Resources/VectorShaders/VectorNoise.shader, the seed's own lattice
        // and gradients as textures): the CPU version took ~1 s on the A15 for a yard game's whole-layer grain (Hoop Shot,
        // Ping-Pong, the intro posters) and allocated ~34 MB; each live creature's fabric grain paid it on its first frame.
        // PerfLab gpunoise=0: on the CPU, as before.
        static Material _noiseMat; static bool _noiseTried;
        static readonly Dictionary<long, (Texture2D lat, Texture2D grad)> _noiseTables = new Dictionary<long, (Texture2D, Texture2D)>();
        static Texture NoiseGpu(long seed, Affine inv, double fx, double fy, int oct, bool fractal, int w, int h)
        {
            if (!_noiseTried)
            {
                _noiseTried = true;
                var sh = Resources.Load<Shader>("VectorShaders/VectorNoise");
                if (sh != null && sh.isSupported && SystemInfo.SupportsTextureFormat(TextureFormat.RFloat) && SystemInfo.SupportsTextureFormat(TextureFormat.RGFloat) && SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf))
                    _noiseMat = new Material(sh) { hideFlags = HideFlags.HideAndDontSave };
            }
            if (_noiseMat == null) return null;
            if (!_noiseTables.TryGetValue(seed, out var tb) || tb.lat == null)
            {
                var T = Turbulence.For(seed);
                var lat = new Texture2D(514, 1, TextureFormat.RFloat, false, true) { name = "noise lattice", filterMode = FilterMode.Point, hideFlags = HideFlags.HideAndDontSave };
                lat.SetPixelData(T.LatticeTable(), 0); lat.Apply(false, true);
                var grad = new Texture2D(514, 4, TextureFormat.RGFloat, false, true) { name = "noise gradients", filterMode = FilterMode.Point, hideFlags = HideFlags.HideAndDontSave };
                grad.SetPixelData(T.GradientTable(), 0); grad.Apply(false, true);
                _noiseTables[seed] = tb = (lat, grad);
            }
            var rt = new RenderTexture(w, h, 0, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear) { name = "noise", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
            rt.Create();
            _noiseMat.SetTexture("_Lat", tb.lat);
            _noiseMat.SetTexture("_Grad", tb.grad);
            _noiseMat.SetVector("_Inv0", new Vector4((float)inv.A, (float)inv.C, (float)inv.E, 0));
            _noiseMat.SetVector("_Inv1", new Vector4((float)inv.B, (float)inv.D, (float)inv.F, 0));
            _noiseMat.SetVector("_Freq", new Vector4((float)fx, (float)fy, oct, fractal ? 1 : 0));
            _noiseMat.SetVector("_Size", new Vector4(w, h, 0, 0));
            Graphics.Blit(Texture2D.whiteTexture, rt, _noiseMat);
            return rt;
        }

        static float[] ColorMatrix(SvgNode p)
        {
            var type = p["type"] ?? "matrix";
            var vals = (p["values"] ?? "").Split(new[] { ' ', ',', '\n', '\t', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            if (type == "matrix" && vals.Length >= 20) { var m = new float[20]; for (int k = 0; k < 20; k++) m[k] = SvgNum.Parse(vals[k]); return m; }
            if (type == "saturate")
            {
                float s = vals.Length > 0 ? SvgNum.Parse(vals[0]) : 1;
                return new[] { 0.213f + 0.787f * s, 0.715f - 0.715f * s, 0.072f - 0.072f * s, 0, 0, 0.213f - 0.213f * s, 0.715f + 0.285f * s, 0.072f - 0.072f * s, 0, 0, 0.213f - 0.213f * s, 0.715f - 0.715f * s, 0.072f + 0.928f * s, 0, 0, 0, 0, 0, 1, 0 };
            }
            if (type == "hueRotate")
            {
                float h = (vals.Length > 0 ? SvgNum.Parse(vals[0]) : 0) * Mathf.Deg2Rad, c = Mathf.Cos(h), s = Mathf.Sin(h);
                return new[] { 0.213f + c * 0.787f - s * 0.213f, 0.715f - c * 0.715f - s * 0.715f, 0.072f - c * 0.072f + s * 0.928f, 0, 0,
                               0.213f - c * 0.213f + s * 0.143f, 0.715f + c * 0.285f + s * 0.140f, 0.072f - c * 0.072f - s * 0.283f, 0, 0,
                               0.213f - c * 0.213f - s * 0.787f, 0.715f - c * 0.715f + s * 0.715f, 0.072f + c * 0.928f + s * 0.072f, 0, 0, 0, 0, 0, 1, 0 };
            }
            if (type == "luminanceToAlpha") return new[] { 0f, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0.2125f, 0.7154f, 0.0721f, 0, 0 };
            return new[] { 1f, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 1, 0 };
        }

        // ---- paints -------------------------------------------------------------------------------------------------
        MaterialPropertyBlock SolidProps(RGBA c, float opacity)
        {
            var p = Props();
            p.SetFloat(KindId, 0);
            p.SetVector(ColorId, new Vector4(c.R, c.G, c.B, c.A));
            p.SetFloat(OpacityId, opacity);
            return p;
        }

        MaterialPropertyBlock PaintProps(Paint paint, float opacity, Affine userToPx, Box userBox)
        {
            if (paint.Kind == PaintKind.None || opacity <= 0) return null;
            if (paint.Kind == PaintKind.Solid) return paint.Color.A <= 0 ? null : SolidProps(paint.Color, opacity);
            if (paint.Kind == PaintKind.Image)
            {
                // px -> user -> the picture's 0..1 square (y down) -> texture uv (y up)
                if (paint.Image == null || !Images.TryGetValue(paint.Image, out var img) || img.tex == null) return null;
                var u = Affine.Translate(0, 1) * Affine.ScaleBy(1, -1) * paint.UserToImage * userToPx.Inverse();
                var ip = Props();
                ip.SetFloat(KindId, Premultiplied.Contains(paint.Image) ? 4 : 3);
                ip.SetVector(G0Id, new Vector4((float)u.A, (float)u.C, (float)u.E, 0));
                ip.SetVector(G1Id, new Vector4((float)u.B, (float)u.D, (float)u.F, 0));
                ip.SetTexture(ImgId, img.tex);
                ip.SetFloat(OpacityId, opacity);
                return ip;
            }
            // px -> user -> objectBoundingBox -> gradient space
            var m = userToPx.Inverse();
            if (paint.BoundingBoxUnits)
            {
                if (userBox.IsEmpty || userBox.W <= 0 || userBox.H <= 0) return null;
                m = Affine.ScaleBy(1 / userBox.W, 1 / userBox.H) * Affine.Translate(-userBox.X0, -userBox.Y0) * m;
            }
            m = paint.GradientTransform.Inverse() * m;
            var p = Props();
            p.SetFloat(KindId, paint.Kind == PaintKind.Linear ? 1 : 2);
            p.SetVector(G0Id, new Vector4((float)m.A, (float)m.C, (float)m.E, 0));
            p.SetVector(G1Id, new Vector4((float)m.B, (float)m.D, (float)m.F, 0));
            p.SetVector(LinId, new Vector4((float)paint.X1, (float)paint.Y1, (float)paint.X2, (float)paint.Y2));
            p.SetVector(RadId, new Vector4((float)paint.Cx, (float)paint.Cy, (float)paint.R, 0));
            p.SetVector(FocId, new Vector4((float)paint.Fx, (float)paint.Fy, 0, 0));
            p.SetFloat(SpreadId, paint.Spread);
            p.SetFloat(OpacityId, opacity);
            int rows = _ramp.Tex.height;
            if (!_rampRow.TryGetValue(paint, out int row)) { row = Math.Min(_rampPaints.Count, rows - 1); if (_rampPaints.Count < rows) _rampPaints.Add(paint); _rampRow[paint] = row; }
            // (a property block is copied into the command buffer as the draw is recorded: the row is final here)
            p.SetFloat("_RampV", (row + 0.5f) / rows);
            return p;
        }

        // one row of 256 colours per gradient in the frame (a frame has ~10-80); more than this share the last row
        const int RampRows = 256;

        // The rows are made again only where a gradient changed since the last frame (a creature's are the same frame
        // after frame), into one buffer kept between frames, and the texture is sent only if a row changed. Before
        // (2026-11-27), every frame made a new 256 x 256 buffer (256 KB of garbage: ~15 MB a second at 60 fps, the
        // collections the A15's frames waited for), filled every row and sent all of it.

        static bool SameRamp(Paint a, Paint b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a == null || b == null || a.Spread != b.Spread || a.Stops.Count != b.Stops.Count) return false;
            for (int i = 0; i < a.Stops.Count; i++)
            {
                var x = a.Stops[i]; var y = b.Stops[i];
                if (x.offset != y.offset || x.color.R != y.color.R || x.color.G != y.color.G || x.color.B != y.color.B || x.color.A != y.color.A) return false;
            }
            return true;
        }

        void UploadRamp()
        {
            var px = _ramp.Px;
            var was = _ramp.Was;
            bool changed = false;
            for (int r = 0; r < _rampPaints.Count; r++)
            {
                var paint = _rampPaints[r];
                if (SameRamp(was[r], paint)) continue;
                (was[r] ??= new Paint()).CopyRamp(paint);   // (a copy: a creature's paints are made again in place each frame, Vec2Pool)
                changed = true;
                for (int i = 0; i < 256; i++)
                {
                    var c = paint.At(i / 255.0);
                    px[r * 256 + i] = new Color32((byte)Mathf.RoundToInt(c.R * 255), (byte)Mathf.RoundToInt(c.G * 255), (byte)Mathf.RoundToInt(c.B * 255), (byte)Mathf.RoundToInt(c.A * 255));
                }
            }
            if (!changed) return;
            _ramp.Tex.SetPixels32(px);
            _ramp.Tex.Apply(false, false);
        }

        // ---- geometry: one mesh per frame, a submesh per fan set and per quad ----------------------------------------
        // at most this many submeshes for these nodes: a fan set and a cover quad per shape (fills and clip shapes)
        static int SubsNeeded(List<RenderNode> nodes)
        {
            int n = 0;
            foreach (var node in nodes)
            {
                if (node is FillNode) n += 2;
                else if (node is LayerNode l)
                {
                    n += SubsNeeded(l.Children);
                    if (l.Clip != null) n += 2 * l.Clip.Count + 1;   // (+ ClipInPlace's quad back down a level)
                    if (l.Filter != null) n += 1;                      // (its region's quad)
                    if (l.Mask != null) n += SubsNeeded(l.Mask.Children);
                }
            }
            return n;
        }

        List<int> NextSub()
        {
            if (_usedSubs == _subs.Count) _subs.Add(new List<int>(256));
            var l = _subs[_usedSubs++];
            l.Clear();
            return l;
        }

        int Fans(Shape s)
        {
            int sub = _usedSubs;
            var idx = NextSub();
            for (int pi = 0; pi < s.Polygons.Count; pi++)
            {
                var poly = s.Polygons[pi];
                if (poly.Count < 3) continue;
                int b = _verts.Count;
                for (int vi = 0; vi < poly.Count; vi++) { var v = poly[vi]; _verts.Add(new Vector3((float)v.X, (float)v.Y, 0)); }
                for (int i = 1; i + 1 < poly.Count; i++) { idx.Add(b); idx.Add(b + i); idx.Add(b + i + 1); }
            }
            if (idx.Count == 0) { _usedSubs--; return -1; }
            return sub;
        }

        int Quad(Box b)
        {
            int sub = _usedSubs;
            var idx = NextSub();
            int i = _verts.Count;
            _verts.Add(new Vector3((float)b.X0, (float)b.Y0, 0)); _verts.Add(new Vector3((float)b.X1, (float)b.Y0, 0));
            _verts.Add(new Vector3((float)b.X1, (float)b.Y1, 0)); _verts.Add(new Vector3((float)b.X0, (float)b.Y1, 0));
            idx.Add(i); idx.Add(i + 1); idx.Add(i + 2); idx.Add(i); idx.Add(i + 2); idx.Add(i + 3);
            return sub;
        }

        // The frame's mesh in one go (Unity's buffer API: the vertices, all the indices, then every submesh's range),
        // the buffers kept at a power-of-two size so they're made again only when a frame needs more. Before
        // (2026-11-27), each of a creature's ~300 submeshes was set on its own (SetTriangles), laying the index buffer
        // out again every time.
        static readonly VertexAttributeDescriptor[] Layout = { new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3) };
        const MeshUpdateFlags Quiet = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontResetBoneBounds;
        readonly List<int> _allIdx = new List<int>();
        readonly List<SubMeshDescriptor> _subDescs = new List<SubMeshDescriptor>();
        int _vCap, _iCap;

        static int Pow2(int n) { int c = 1024; while (c < n) c <<= 1; return c; }

        void UploadMesh()
        {
            int nv = _verts.Count;
            _allIdx.Clear(); _subDescs.Clear();
            for (int i = 0; i < _usedSubs; i++)
            {
                var sub = _subs[i];
                _subDescs.Add(new SubMeshDescriptor(_allIdx.Count, sub.Count, MeshTopology.Triangles) { firstVertex = 0, vertexCount = nv });
                _allIdx.AddRange(sub);
            }
            int ni = _allIdx.Count;
            if (Pow2(nv) != _vCap) { _vCap = Pow2(nv); _mesh.SetVertexBufferParams(_vCap, Layout); }
            if (Pow2(ni) != _iCap) { _iCap = Pow2(ni); _mesh.SetIndexBufferParams(_iCap, IndexFormat.UInt32); }
            _mesh.SetVertexBufferData(_verts, 0, 0, nv, 0, Quiet);
            _mesh.SetIndexBufferData(_allIdx, 0, 0, ni, Quiet);
            _mesh.SetSubMeshes(_subDescs, 0, _subDescs.Count, Quiet);
            _mesh.bounds = new Bounds(new Vector3(_ox + _w / 2, _oy + _h / 2, 0), new Vector3(_w * 4, _h * 4, 10));
        }
    }
}
