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
        readonly List<Vector3> _verts = new List<Vector3>(8192);
        readonly List<List<int>> _subs = new List<List<int>>();
        int _usedSubs;
        Texture2D _ramp;
        readonly List<Paint> _rampPaints = new List<Paint>();
        readonly Dictionary<Paint, int> _rampRow = new Dictionary<Paint, int>();
        readonly Dictionary<string, Texture2D> _noise = new Dictionary<string, Texture2D>();
        int _tempSeq;
        float _w, _h;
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
            _ramp = new Texture2D(256, RampRows, TextureFormat.RGBA32, false, true) { name = "gradient ramps", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
        }

        bool _disposed;   // (Dispose runs once; a Render after it does nothing: its command buffer is released)

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _cb.Release();
            for (int lv = 1; lv <= MaxClipLevel; lv++) Kill(_stencilAt[lv]);
            Kill(_mesh); Kill(_stencil); Kill(_cover); Kill(_composite); Kill(_filter); Kill(_coverAdd); Kill(_compositeAdd); Kill(_ramp);
            foreach (var t in _noise.Values) Kill(t);
            _noise.Clear();
        }

        static void Kill(UnityEngine.Object o) { if (o == null) return; if (Application.isPlaying) UnityEngine.Object.Destroy(o); else UnityEngine.Object.DestroyImmediate(o); }

        // ---- one frame --------------------------------------------------------------------------------------------
        public void Render(SvgScene scene, RenderTexture target)
        {
            if (_disposed) return;
            _w = target.width; _h = target.height;
            _verts.Clear(); _usedSubs = 0; _tempSeq = 0; _propsUsed = 0; _level = 0; _opacityIn = 1;
            _rampPaints.Clear(); _rampRow.Clear();
            _cb.Clear();
            // CommandBuffer.DrawMesh checks the submesh index against the mesh as it is while recording ("submeshIndex
            // out of range. Clamped to …") and keeps the clamped one, but this frame's submeshes are only uploaded after
            // recording (UploadMesh). So the mesh gets enough (empty) submeshes first: else a new renderer's first frame
            // draws every stencil and cover with submesh 0, the full-target quad, and each picture comes out as a box of
            // its last paint.
            int need = 1 + SubsNeeded(scene.Root.Children);
            if (_mesh.subMeshCount < need) _mesh.subMeshCount = need;
            _fullQuad = Quad(new Box { X0 = 0, Y0 = 0, X1 = _w, Y1 = _h });
            var proj = GL.GetGPUProjectionMatrix(Matrix4x4.Ortho(0, _w, _h, 0, -1, 1), true);
            _fullProj = proj;
            _cb.SetGlobalMatrix(PxToClip, proj);
            _cb.SetGlobalVector(Size, new Vector4(_w, _h, 0, 0));
            _cb.SetGlobalTexture(RampTex, _ramp);   // filled below, before the buffer runs
            _cb.SetRenderTarget(target);
            _cb.ClearRenderTarget(true, true, Color.clear);
            // (vlog: the renders other than the live creatures', each timed to the GPU's end below)
            _live = target.name == "creature";   // (a live creature's frame: its blurs keep half resolution)
            _vlogThis = SquishSquad.App.PerfLab.VLog && !_live;
            int vFills = 0, vLayers = 0, vFilters = 0;
            if (_vlogThis) CountNodes(scene.Root.Children, ref vFills, ref vLayers, ref vFilters);
            var vWatch = _vlogThis ? System.Diagnostics.Stopwatch.StartNew() : null;
            long t0 = SquishSquad.App.PerfLog.Mark();
            Draw(scene.Root.Children, target);
            long t1 = SquishSquad.App.PerfLog.Mark();
            SquishSquad.App.PerfLog.Add("vector: record", t0);
            UploadMesh();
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
                AsyncGPUReadback.Request(_ramp).WaitForCompletion();
                SquishSquad.App.PerfLab.VLogLine($"render {target.width}x{target.height} aa{target.antiAliasing} '{target.name}': {vFills} fills, {vLayers} layers, {vFilters} filters: {vWatch.Elapsed.TotalMilliseconds:0} ms to the GPU's end");
            }
        }

        /// <summary>Draws `scene` into a pooled multisampled scratch target and resolves it into `plain` (made with no MSAA
        /// and no depth): what a picture keeps between redraws is then 4 bytes a pixel, not the samples and stencil of a
        /// multisampled target (36 at 4x). Measured on the A15, 2026-11-27: the intro's pieces kept as 4x targets were
        /// 476 MB of the app's ~1.3 GB, and Android closed it for memory.</summary>
        public void RenderBaked(SvgScene scene, RenderTexture plain, int msaa = 4)
        {
            if (_disposed) return;
            var tmp = RenderTexture.GetTemporary(plain.width, plain.height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, msaa);
            Render(scene, tmp);
            var was = RenderTexture.active;
            Graphics.Blit(tmp, plain);
            RenderTexture.active = was;
            RenderTexture.ReleaseTemporary(tmp);
        }

        /// <summary>A target for RenderBaked: w x h, no MSAA, no depth (`mips`: with mipmaps, made after each draw, for a
        /// picture shown much smaller than drawn).</summary>
        public static RenderTexture Plain(int w, int h, string name, bool mips = false)
        {
            var rt = new RenderTexture(Mathf.Max(1, w), Mathf.Max(1, h), 0, RenderTextureFormat.ARGB32) { name = name, hideFlags = HideFlags.HideAndDontSave, useMipMap = mips, autoGenerateMips = mips, filterMode = mips ? FilterMode.Trilinear : FilterMode.Bilinear };
            rt.Create();
            return rt;
        }

        bool _vlogThis, _live;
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
                if (n is FillNode f) Fill(f);
                else if (n is LayerNode l) { if (SquishSquad.App.PerfLab.InPlace && InPlace(l, _level)) ClipInPlace(l, into); else Layer(l, into); }
            }
        }

        // a layer that can be drawn straight into the target at clip level `level`: nothing but a clip (or nothing at all)
        // over plain fills and other such layers, within the stencil's 7 levels. An opacity too when the whole layer is
        // one fill: a group's opacity over a single shape is that shape at the product of the two (the cover pass draws
        // each pixel of a shape once, so nothing in the group overlaps): the rigs' shading, a clipped fill at 0.3-0.9.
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
            Draw(l.Children, into);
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
            int fan = Fans(s);
            if (fan < 0) return;
            var b = s.Bounds;
            int cover = Quad(new Box { X0 = b.X0 - 1, Y0 = b.Y0 - 1, X1 = b.X1 + 1, Y1 = b.Y1 + 1 });
            int pass = s.Rule == FillRule.NonZero ? 0 : s.Rule == FillRule.EvenOdd ? 1 : 2;
            _cb.DrawMesh(_mesh, Matrix4x4.identity, _stencilAt[_level], fan, pass);
            _cb.DrawMesh(_mesh, Matrix4x4.identity, additive ? _coverAdd : _cover, cover, 0, props);
        }

        int Temp(bool msaa, RenderTextureFormat fmt)
        {
            int id = Shader.PropertyToID("_SquishVecTmp" + (_tempSeq++));
            _cb.GetTemporaryRT(id, (int)_w, (int)_h, msaa ? 24 : 0, FilterMode.Bilinear, fmt, RenderTextureReadWrite.Default, msaa ? SquishSquad.App.PerfLab.Msaa : 1);
            return id;
        }

        void Layer(LayerNode l, RenderTargetIdentifier parent)
        {
            // (a fresh target's stencil is level 0; the parent's level is always 0 here: InPlace never lets a layer
            //  that needs a target of its own sit inside a clip drawn in place)
            int outerLevel = _level; float outerOpacity = _opacityIn; _level = 0; _opacityIn = 1;
            try { LayerTargets(l, parent); } finally { _level = outerLevel; _opacityIn = outerOpacity; }
        }

        void LayerTargets(LayerNode l, RenderTargetIdentifier parent)
        {
            int layer = Temp(true, RenderTextureFormat.ARGB32);
            _cb.SetRenderTarget(layer);
            _cb.ClearRenderTarget(true, true, Color.clear);
            Draw(l.Children, layer);
            var temps = new List<int> { layer };
            RenderTargetIdentifier result = layer;
            int over = _fullQuad;   // what the layer is put back over: the whole target, or a filter's region
            if (l.Filter != null && SquishSquad.App.PerfLab.Filters)
            {
                result = Filter(l, layer, temps, out over);
                if (over < 0) { foreach (var t in temps) _cb.ReleaseTemporaryRT(t); return; }   // (its region is off the target)
            }

            int clip = -1, mask = -1;
            if (l.Clip != null)
            {
                clip = Temp(true, RenderTextureFormat.ARGB32); temps.Add(clip);
                _cb.SetRenderTarget(clip);
                _cb.ClearRenderTarget(true, true, Color.clear);
                var white = SolidProps(new RGBA(1, 1, 1, 1), 1);
                foreach (var s in l.Clip) Shape(s, white);
            }
            if (l.Mask != null && SquishSquad.App.PerfLab.Masks)
            {
                mask = Temp(true, RenderTextureFormat.ARGB32); temps.Add(mask);
                _cb.SetRenderTarget(mask);
                _cb.ClearRenderTarget(true, true, Color.clear);
                Draw(l.Mask.Children, mask);
            }

            _cb.SetRenderTarget(parent);
            var p = Props();
            p.SetFloat("_Opacity", l.Opacity);
            p.SetFloat("_UseClip", clip >= 0 ? 1 : 0);
            p.SetFloat("_UseMask", mask >= 0 ? 1 : 0);
            var r = l.MaskRegionPx;
            p.SetVector("_MaskRect", r.IsEmpty ? new Vector4(-1e6f, -1e6f, 1e6f, 1e6f) : new Vector4((float)r.X0, (float)r.Y0, (float)r.X1, (float)r.Y1));
            _cb.SetGlobalTexture(MainTex, result);
            if (clip >= 0) _cb.SetGlobalTexture(ClipTex, clip);
            if (mask >= 0) _cb.SetGlobalTexture(MaskTex, mask);
            _cb.DrawMesh(_mesh, Matrix4x4.identity, l.Additive ? _compositeAdd : _composite, over, 0, p);
            foreach (var t in temps) _cb.ReleaseTemporaryRT(t);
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
        static int Bucket(int n, int most)
        {
            int b = 64;
            while (b < n) { int h = b + b / 2; if (h >= n) { b = h; break; } b *= 2; }
            return Math.Max(n, Math.Min(b, most));
        }

        int TempRegion(RenderTextureFormat fmt, int div = 1)
        {
            int id = Shader.PropertyToID("_SquishVecTmp" + (_tempSeq++));
            _cb.GetTemporaryRT(id, Math.Max(1, _rw / div), Math.Max(1, _rh / div), 0, FilterMode.Bilinear, fmt, RenderTextureReadWrite.Default, 1);
            return id;
        }

        RenderTargetIdentifier Filter(LayerNode l, int source, List<int> temps, out int over)
        {
            var f = l.Filter;
            // the region in whole px, on the target (no region: the whole target)
            var region = Region(l, f);
            double x0 = 0, y0 = 0, x1 = _w, y1 = _h;
            if (!region.IsEmpty)
            {
                x0 = Math.Max(0, Math.Floor(region.X0)); y0 = Math.Max(0, Math.Floor(region.Y0));
                x1 = Math.Min(_w, Math.Ceiling(region.X1)); y1 = Math.Min(_h, Math.Ceiling(region.Y1));
            }
            if (x1 - x0 < 1 || y1 - y0 < 1) { over = -1; return source; }
            if (_vlogThis && SquishSquad.App.PerfLab.VFilters)
            {
                var sb = new System.Text.StringBuilder();
                foreach (var prim in f.Children) { sb.Append(prim.Tag); if (prim.Tag == "feGaussianBlur") sb.Append(" sd ").Append(prim["stdDeviation"]).Append(" x").Append(l.UserToPx.Scale.ToString("0.##")); sb.Append(", "); }
                SquishSquad.App.PerfLab.VLogLine($"filter '{f["id"]}' on {(int)_w}x{(int)_h}: region {(int)(x1 - x0)}x{(int)(y1 - y0)}: {sb}");
            }
            // the region's textures: from its top-left, at least its size (what's past the region is never drawn or read)
            _rw = Bucket((int)(x1 - x0), (int)Math.Ceiling(_w)); _rh = Bucket((int)(y1 - y0), (int)Math.Ceiling(_h));
            _regionQuad = Quad(new Box { X0 = x0, Y0 = y0, X1 = x1, Y1 = y1 });
            _regionMap = new Vector4((float)x0, (float)y0, _rw, _rh);
            _fullMap = new Vector4(0, 0, _w, _h);
            _cb.SetGlobalVector(SecondMapId, _regionMap);
            _cb.SetGlobalVector(ValidId, new Vector4((float)x0, (float)y0, (float)x1, (float)y1));
            _cb.SetGlobalMatrix(PxToClip, GL.GetGPUProjectionMatrix(Matrix4x4.Ortho((float)x0, (float)(x0 + _rw), (float)(y0 + _rh), (float)y0, -1, 1), true));

            var results = new Dictionary<string, RenderTargetIdentifier>();
            int src = TempRegion(FilterFormat); temps.Add(src);
            Pass(0, src, source, null, null, true);
            results["SourceGraphic"] = src;
            RenderTargetIdentifier last = src;
            var inv = l.UserToPx.Inverse();
            double scale = l.UserToPx.Scale;
            RenderTargetIdentifier In(string name) => name != null && results.TryGetValue(name, out var r) ? r : last;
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
                        var m = ColorMatrix(prim);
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
                        var sd = (prim["stdDeviation"] ?? "0").Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
                        float sx = (float)((sd.Length > 0 ? SvgNum.Parse(sd[0]) : 0) * scale), sy = (float)((sd.Length > 1 ? SvgNum.Parse(sd[1]) : (sd.Length > 0 ? SvgNum.Parse(sd[0]) : 0)) * scale);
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
            // back to sRGB, into a whole-target texture, over the region only (the composite reads only there)
            _cb.SetGlobalMatrix(PxToClip, _fullProj);
            int back = Temp(false, RenderTextureFormat.ARGB32); temps.Add(back);
            Pass(1, back, last, null, null);
            over = _regionQuad;
            return back;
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
            foreach (var p in new[] { new Vec2(r.X0, r.Y0), new Vec2(r.X1, r.Y0), new Vec2(r.X0, r.Y1), new Vec2(r.X1, r.Y1) }) px.Add(l.UserToPx.Apply(p));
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
            _cb.SetGlobalVector(MainMapId, aFull ? _fullMap : _regionMap);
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

        // feTurbulence over the whole target, in the filtered element's user space: computed once per settings and
        // placement (the creature's frame doesn't move), premultiplied linearRGB like the other filter results
        Texture2D Noise(SvgNode prim, Affine userToPx)
        {
            var bf = (prim["baseFrequency"] ?? "0").Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            double fx = bf.Length > 0 ? SvgNum.Parse(bf[0]) : 0, fy = bf.Length > 1 ? SvgNum.Parse(bf[1]) : fx;
            int oct = (int)prim.Num("numOctaves", 1); long seed = (long)Math.Round(prim.Num("seed", 0));
            bool fractal = prim["type"] == "fractalNoise";
            string key = $"{fx},{fy},{oct},{seed},{fractal},{_w}x{_h},{userToPx.A:0.####},{userToPx.D:0.####},{userToPx.E:0.##},{userToPx.F:0.##}";
            if (_noise.TryGetValue(key, out var tex) && tex != null) return tex;
            int w = (int)_w, h = (int)_h;
            tex = new Texture2D(w, h, TextureFormat.RGBAHalf, false, true) { name = "noise " + key, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
            var px = new Color[w * h];
            var T = Turbulence.For(seed);
            var inv = userToPx.Inverse();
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
                ip.SetFloat(KindId, 3);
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
            if (!_rampRow.TryGetValue(paint, out int row)) { row = Math.Min(_rampPaints.Count, RampRows - 1); if (_rampPaints.Count < RampRows) _rampPaints.Add(paint); _rampRow[paint] = row; }
            // (a property block is copied into the command buffer as the draw is recorded: the row is final here)
            p.SetFloat("_RampV", (row + 0.5f) / RampRows);
            return p;
        }

        // one row of 256 colours per gradient in the frame (a frame has ~10-80); more than this share the last row
        const int RampRows = 256;

        // The rows are made again only where a gradient changed since the last frame (a creature's are the same frame
        // after frame), into one buffer kept between frames, and the texture is sent only if a row changed. Before
        // (2026-11-27), every frame made a new 256 x 256 buffer (256 KB of garbage: ~15 MB a second at 60 fps, the
        // collections the A15's frames waited for), filled every row and sent all of it.
        Color32[] _rampPx;
        readonly Paint[] _rampWas = new Paint[RampRows];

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
            _rampPx ??= new Color32[256 * _ramp.height];
            var px = _rampPx;
            bool changed = false;
            for (int r = 0; r < _rampPaints.Count; r++)
            {
                var paint = _rampPaints[r];
                if (SameRamp(_rampWas[r], paint)) continue;
                _rampWas[r] = paint;
                changed = true;
                for (int i = 0; i < 256; i++)
                {
                    var c = paint.At(i / 255.0);
                    px[r * 256 + i] = new Color32((byte)Mathf.RoundToInt(c.R * 255), (byte)Mathf.RoundToInt(c.G * 255), (byte)Mathf.RoundToInt(c.B * 255), (byte)Mathf.RoundToInt(c.A * 255));
                }
            }
            if (!changed) return;
            _ramp.SetPixels32(px);
            _ramp.Apply(false, false);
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
            foreach (var poly in s.Polygons)
            {
                if (poly.Count < 3) continue;
                int b = _verts.Count;
                foreach (var v in poly) _verts.Add(new Vector3((float)v.X, (float)v.Y, 0));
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
        readonly List<int> _allIdx = new List<int>(16384);
        readonly List<SubMeshDescriptor> _subDescs = new List<SubMeshDescriptor>(512);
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
            _mesh.bounds = new Bounds(new Vector3(_w / 2, _h / 2, 0), new Vector3(_w * 4, _h * 4, 10));
        }
    }
}
