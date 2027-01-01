// Puts a page's draw list (CharactersPageKit.cs PageDraw: the Characters page, the Level Pass) on screen. Each layer
// (the page, its loading screen) is drawn into its own RenderTexture first, as CSS composites an element with its
// opacity as one, then the page's layer is shown on a quad over the menu with its opening motion. Pictures are the
// exported PNG / JPEG bytes (Resources/<page>/<res>.png.bytes, decoded here: exactly as cut, whatever the import
// settings), loaded the first time they're drawn; the texts Unity draws are SVGs rendered by the vector renderer
// (Vector/Gpu) once per text. Drawing uses the Game Park's piece shader (MenuShaders/ParkPiece: straight or
// premultiplied pictures, opacity, a mask, here a white one for a scroll box's clip).
using System;
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Vector;
using SquishSquad.Vector.Gpu;
using UnityEngine;
using UnityEngine.Rendering;

namespace SquishSquad.Menu
{
    public sealed class CharactersPageView : IDisposable
    {
        readonly string _root;              // Resources folder ("Characters/", "LevelPass/")
        readonly Transform _parent;
        readonly int _order;
        readonly Material _mat;
        readonly Dictionary<string, Texture2D> _pics = new Dictionary<string, Texture2D>();
        readonly HashSet<string> _assets = new HashSet<string>();   // (of them, the project's own textures)
        readonly Dictionary<string, RenderTexture> _svgs = new Dictionary<string, RenderTexture>();
        readonly Dictionary<string, RenderTexture> _layers = new Dictionary<string, RenderTexture>();
        readonly List<Mesh> _meshes = new List<Mesh>();
        readonly List<MaterialPropertyBlock> _blocks = new List<MaterialPropertyBlock>();
        readonly CommandBuffer _cb = new CommandBuffer { name = "SquishSquad.Page" };
        VectorRenderer _vr;
        GameObject _quad;
        Mesh _quadMesh;
        MeshRenderer _mr;
        MaterialPropertyBlock _quadProps;
        int _used;
        bool _disposed;   // (Dispose runs once; a Show after it does nothing: its command buffer is released)
        static readonly int PxToClip = Shader.PropertyToID("_ParkPxToClip");

        /// <summary>Pictures of another page's folder ("LevelPass/you/...": the marker's creatures) by a prefix.</summary>
        public Func<string, string> ResolveRes = null;

        public CharactersPageView(string resourcesRoot, Transform parent, int order)
        {
            _root = resourcesRoot;
            _parent = parent;
            _order = order;
            _mat = new Material(Resources.Load<Shader>("MenuShaders/ParkPiece")) { hideFlags = HideFlags.HideAndDontSave };
        }

        /// <summary>Draws the page (its root draw: the page's layer) for this frame.</summary>
        public void Show(PageDraw root)
        {
            if (_disposed) return;
            _used = 0;
            _stamp++;
            Texture tex = root.Layer != null ? Layer(root) : Picture(root.Res, root.Jpeg);
            EnsureQuad();
            var m = root.M;
            Vector3 P(double x, double y) { var v = m.Apply(new Vec2(x, y)); return new Vector3((float)v.X, -(float)v.Y, 0); }
            _quadMesh.SetVertices(new[] { P(0, 0), P(root.W, 0), P(root.W, root.H), P(0, root.H) });
            _quadMesh.SetUVs(0, new[] { new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0), new Vector2(0, 0) });
            _quadMesh.RecalculateBounds();
            _quadProps.Clear();
            _quadProps.SetTexture("_MainTex", tex != null ? tex : Texture2D.blackTexture);
            _quadProps.SetTexture("_Mask", Texture2D.whiteTexture);
            _quadProps.SetFloat("_Opacity", Mathf.Clamp01((float)root.Opacity));
            _quadProps.SetFloat("_Bright", 1);
            _quadProps.SetFloat("_Straight", root.Layer != null ? 0 : 1);
            _quadProps.SetFloat("_Opaque", 0);
            _quadProps.SetFloat("_UseMask", 0);
            _quadProps.SetFloat("_IntoRt", 0);
            _mr.SetPropertyBlock(_quadProps);
            _mr.enabled = root.Opacity > 0;
        }

        void EnsureQuad()
        {
            if (_quad != null) return;
            _quad = new GameObject("page");
            _quad.transform.SetParent(_parent, false);
            _quadMesh = new Mesh { name = "page", hideFlags = HideFlags.HideAndDontSave };
            _quadMesh.MarkDynamic();
            _quadMesh.SetVertices(new Vector3[4]);
            _quadMesh.SetUVs(0, new Vector2[4]);
            _quadMesh.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0);
            _quad.AddComponent<MeshFilter>().sharedMesh = _quadMesh;
            _mr = _quad.AddComponent<MeshRenderer>();
            _mr.sharedMaterial = _mat;
            _mr.sortingOrder = _order;
            _quadProps = new MaterialPropertyBlock();
        }

        // a layer: its draws into its own texture (its px: y down, top-left 0, 0); nested layers first
        RenderTexture Layer(PageDraw layer)
        {
            // the textures it uses (nested layers drawn before this one's command buffer is built)
            var texs = new Texture[layer.Layer.Count];
            for (int i = 0; i < layer.Layer.Count; i++)
            {
                var d = layer.Layer[i];
                if (d.Layer != null && d.Key == "loader") { bool was = _inLoader; _inLoader = true; try { texs[i] = Layer(d); } finally { _inLoader = was; } }
                else texs[i] = d.Layer != null ? Layer(d) : d.Svg == null ? Picture(d.Res, d.Jpeg) : d.Later ? LaterSvg(d) : Svg(d);
            }
            int w = Mathf.Max(1, layer.W), h = Mathf.Max(1, layer.H);
            if (!_layers.TryGetValue(layer.Key, out var rt) || rt.width != w || rt.height != h)
            {
                if (rt != null) { rt.Release(); Kill(rt); }
                rt = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32) { name = layer.Key, hideFlags = HideFlags.HideAndDontSave, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
                rt.Create();
                _layers[layer.Key] = rt;
            }
            _cb.Clear();
            _cb.SetRenderTarget(rt);
            _cb.ClearRenderTarget(false, true, Color.clear);
            _cb.SetGlobalMatrix(PxToClip, GL.GetGPUProjectionMatrix(Matrix4x4.Ortho(0, w, h, 0, -1, 1), true));
            for (int i = 0; i < layer.Layer.Count; i++)
            {
                var d = layer.Layer[i];
                if (texs[i] == null || d.Opacity <= 0) continue;
                var mesh = NextMesh(out var props);
                Fill(mesh, d);
                props.Clear();
                props.SetTexture("_MainTex", texs[i]);
                props.SetTexture("_Mask", Texture2D.whiteTexture);
                props.SetFloat("_Opacity", Mathf.Clamp01((float)d.Opacity));
                props.SetFloat("_Bright", 1);
                props.SetFloat("_Straight", d.Layer == null && d.Svg == null ? 1 : 0);
                props.SetFloat("_Opaque", 0);
                props.SetFloat("_UseMask", d.Clip ? 1 : 0);
                props.SetFloat("_IntoRt", 1);
                _cb.DrawMesh(mesh, Matrix4x4.identity, _mat, 0, 0, props);
            }
            Graphics.ExecuteCommandBuffer(_cb);
            return rt;
        }

        Mesh NextMesh(out MaterialPropertyBlock props)
        {
            if (_used == _meshes.Count)
            {
                var m = new Mesh { name = "piece", hideFlags = HideFlags.HideAndDontSave };
                m.MarkDynamic();
                m.SetVertices(new Vector3[4]);
                m.SetUVs(0, new Vector2[4]);
                m.SetUVs(1, new Vector2[4]);
                m.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0);
                _meshes.Add(m);
                _blocks.Add(new MaterialPropertyBlock());
            }
            props = _blocks[_used];
            return _meshes[_used++];
        }

        static readonly Vector3[] V = new Vector3[4];
        static readonly Vector2[] Uv = new Vector2[4], Uv2 = new Vector2[4];

        // the draw's quad in its layer's px (y down): its part of the picture mapped by M; uv2: where it is in its clip box
        static void Fill(Mesh mesh, PageDraw d)
        {
            double x0 = d.U0 * d.W, x1 = d.U1 * d.W, y0 = d.V0 * d.H, y1 = d.V1 * d.H;
            var pts = new[] { new Vec2(x0, y0), new Vec2(x1, y0), new Vec2(x1, y1), new Vec2(x0, y1) };
            var uvs = new[] { new Vector2((float)d.U0, 1 - (float)d.V0), new Vector2((float)d.U1, 1 - (float)d.V0), new Vector2((float)d.U1, 1 - (float)d.V1), new Vector2((float)d.U0, 1 - (float)d.V1) };
            for (int k = 0; k < 4; k++)
            {
                var s = d.M.Apply(pts[k]);
                V[k] = new Vector3((float)s.X, (float)s.Y, 0);
                Uv[k] = uvs[k];
                Uv2[k] = d.Clip ? new Vector2((float)((s.X - d.CX0) / (d.CX1 - d.CX0)), (float)((s.Y - d.CY0) / (d.CY1 - d.CY0))) : Vector2.zero;
            }
            mesh.SetVertices(V);
            mesh.SetUVs(0, Uv);
            mesh.SetUVs(1, Uv2);
            mesh.RecalculateBounds();
        }

        /// <summary>How many pictures this frame's Show may still decode (the page's, not its loading screen's: those at
        /// once); -1, the default: all it draws. CharactersPage sets it while the loading screen covers the page (its first
        /// frame decoded every picture in view: ~300 ms on the A15, 2026-11-28); one not decoded yet isn't drawn.</summary>
        public int DecodeBudget = -1;
        bool _inLoader;

        /// <summary>An exported picture (decoded from its bytes the first time).</summary>
        public Texture2D Picture(string res, bool jpeg = false)
        {
            if (string.IsNullOrEmpty(res)) return null;
            if (_pics.TryGetValue(res, out var t)) return t;
            if (res.StartsWith("Shop/", StringComparison.Ordinal))   // (the Shop's own picture, a texture: the chest by the platform)
            {
                t = Resources.Load<Texture2D>(res);
                if (t == null) Debug.LogWarning("[Page] missing picture Resources/" + res);
                else _assets.Add(res);
                _pics[res] = t;
                return t;
            }
            if (_ahead.TryGetValue(res, out var ah))
            {
                if (!ah.Ready || (!_inLoader && DecodeBudget == 0)) return null;   // (drawn once it's here)
                if (!_inLoader && DecodeBudget > 0) DecodeBudget--;
                return Made(res, ah);
            }
            if (!_inLoader && DecodeBudget == 0) return null;
            if (!_inLoader && DecodeBudget > 0)
            {
                DecodeBudget--;
                if (Ahead(res, jpeg)) return null;   // (covered: decoded off the main thread, drawn once it's here)
            }
            string path = ResolveRes?.Invoke(res) ?? _root + res;
            var bytes = Resources.Load<TextAsset>(path + (jpeg ? ".jpg" : ".png"));
            if (bytes == null) { Debug.LogWarning("[Page] missing picture Resources/" + path + (jpeg ? ".jpg" : ".png") + ".bytes"); _pics[res] = null; return null; }
            t = new Texture2D(2, 2, jpeg ? TextureFormat.RGB24 : TextureFormat.RGBA32, false) { name = res, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            if (!t.LoadImage(bytes.bytes, true)) { Kill(t); t = null; }
            Resources.UnloadAsset(bytes);
            _pics[res] = t;
            return t;
        }

        // ---- (2026-11-30) pictures decoded ahead, off the main thread (Ui/PngAhead): a page's are 8-45 ms of the A15 each
        readonly Dictionary<string, PngAhead> _ahead = new Dictionary<string, PngAhead>();
        Texture2D Made(string res, PngAhead a)
        {
            _ahead.Remove(res);
            var t = a.Make(res);
            if (t != null) { t.filterMode = FilterMode.Bilinear; t.wrapMode = TextureWrapMode.Clamp; t.hideFlags = HideFlags.HideAndDontSave; }
            _pics[res] = t;
            return t;
        }
        /// <summary>Starts decoding a picture off the main thread. False: it's here already, or isn't one that can be (a JPEG).</summary>
        public bool Ahead(string res, bool jpeg = false)
        {
            if (string.IsNullOrEmpty(res) || _pics.ContainsKey(res) || _disposed || res.StartsWith("Shop/", StringComparison.Ordinal)) return false;
            if (_ahead.ContainsKey(res)) return true;
            var bytes = Resources.Load<TextAsset>((ResolveRes?.Invoke(res) ?? _root + res) + (jpeg ? ".jpg" : ".png"));
            if (bytes == null) return false;   // (Picture says so)
            _ahead[res] = PngAhead.Start(bytes.bytes);
            Resources.UnloadAsset(bytes);
            return true;
        }
        /// <summary>Makes one thing a draw shows that isn't there yet (a text drawn): its own frame each; true:
        /// nothing is left. `loader`: only its loading screen's.</summary>
        public bool WarmOne(PageDraw d, bool loader)
        {
            if (d.Layer != null)
            {
                bool all = true;
                foreach (var x in d.Layer) if (!WarmOne(x, loader && x.Key != "loader")) all = false;
                return all;
            }
            if (loader) return true;
            if (d.Svg != null)
            {
                string key = SvgKey(d);
                if (_svgs.ContainsKey(key)) return true;
                // (2026-11-30: its markup parsed and compiled on a worker, a poster's creature is ~30 ms of the A15's; then drawn)
                if (!_scenes.TryGetValue(key, out var s))
                {
                    if (_scenes.Count < 3) { _scenes[key] = s = new SceneAhead(); s.Start(d); }
                    return false;
                }
                if (s.Ready && !_svgDrawn) { _svgDrawn = true; Svg(d); }
                return false;
            }
            return true;
        }
        // one that may come later (PageDraw.Later): as WarmOne makes it, null until it's there. One asked for no more (scrolled
        // away while it was compiled) gives its place up.
        RenderTexture LaterSvg(PageDraw d)
        {
            string key = SvgKey(d);
            if (_svgs.ContainsKey(key)) return Svg(d);
            if (_scenes.Count >= 3 && !_scenes.ContainsKey(key))
            {
                string gone = null;
                foreach (var kv in _scenes) if (kv.Value.Ready && _stamp - kv.Value.Asked > 1) { gone = kv.Key; break; }
                if (gone != null) _scenes.Remove(gone);
            }
            WarmOne(d, false);
            if (_scenes.TryGetValue(key, out var s)) s.Asked = _stamp;
            return null;
        }
        sealed class SceneAhead
        {
            public int Asked;
            public SvgScene Scene; public volatile bool Ready;
            public void Start(PageDraw d) => SceneWorkers.Run(() => { try { Scene = SceneOf(d); } catch (Exception) { } finally { Ready = true; } });
        }
        readonly Dictionary<string, SceneAhead> _scenes = new Dictionary<string, SceneAhead>();
        bool _svgDrawn;
        /// <summary>(Before the frame's WarmOne: one drawn a frame.)</summary>
        public void WarmFrame() => _svgDrawn = false;
        static SvgScene SceneOf(PageDraw d)
        {
            var root = SvgMarkup.Parse(d.Svg);
            var svg = FindSvg(root);
            double sw = double.Parse(svg["width"], System.Globalization.CultureInfo.InvariantCulture), sh = double.Parse(svg["height"], System.Globalization.CultureInfo.InvariantCulture);
            return SvgScene.Compile(root, sw * d.SvgScale, sh * d.SvgScale, Affine.Identity, null);
        }
        static string SvgKey(PageDraw d) => d.Key != null && d.Key.StartsWith(SvgKeyed, StringComparison.Ordinal) ? d.Key : d.Svg + "|" + d.W + "|" + d.H;
        public bool Has(string res) => _pics.ContainsKey(res);
        /// <summary>Makes the textures of up to `most` pictures decoded ahead; true: none of `want` is still to come.</summary>
        public bool TakeAhead(List<string> want, int most)
        {
            bool all = true;
            foreach (var res in want)
                if (_ahead.TryGetValue(res, out var a))
                {
                    if (a.Ready && most-- > 0) Made(res, a); else all = false;
                }
            return all;
        }
        /// <summary>The pictures a page's draw shows, in its layers too; `loader`: only its loading screen's.</summary>
        public static void Pictures(PageDraw d, bool loader, List<(string res, bool jpeg)> into)
        {
            if (d.Layer == null) { if (!loader && d.Svg == null && !string.IsNullOrEmpty(d.Res) && !into.Exists(x => x.res == d.Res)) into.Add((d.Res, d.Jpeg)); return; }
            foreach (var x in d.Layer) Pictures(x, loader && x.Key != "loader", into);
        }

        // a drawn SVG (a text with the app's fonts): rendered once into its own texture (premultiplied)
        RenderTexture Svg(PageDraw d)
        {
            // (keyed by the draw's key when it says its markup never changes: SvgKeyed, the MOVES chips; else by the markup)
            string key = d.Key != null && d.Key.StartsWith(SvgKeyed, StringComparison.Ordinal) ? d.Key : d.Svg + "|" + d.W + "|" + d.H;
            if (_svgs.TryGetValue(key, out var rt)) { _svgUse[key] = _stamp; return rt; }
            if (_svgs.Count >= SvgCap) Evict();
            long perf = SquishSquad.App.PerfLog.Mark();
            rt = VectorRenderer.Plain(d.W, d.H, "text");   // (drawn with 4x MSAA, kept resolved: RenderBaked)
            _vr ??= new VectorRenderer();
            SvgScene scene = null;
            if (_scenes.TryGetValue(key, out var sa)) { _scenes.Remove(key); if (sa.Ready) scene = sa.Scene; }
            _vr.RenderBaked(scene ?? SceneOf(d), rt);
            _svgs[key] = rt;
            _svgUse[key] = _stamp;
            SquishSquad.App.PerfLog.Add("page: svg render", perf, "page svg", d.Svg.Length);
            return rt;
        }

        public const string SvgKeyed = PageDraw.Keyed;
        /// <summary>How many drawn SVGs are kept: past it the ones not drawn for longest go (they were all thrown away at
        /// 64 before 2026-11-27: the MOVES row, scrolled, would draw every chip again each time).</summary>
        public int SvgCap = 64;
        readonly Dictionary<string, int> _svgUse = new Dictionary<string, int>();
        int _stamp;

        void Evict()
        {
            var keys = new List<string>(_svgs.Keys);
            keys.Sort((a, b) => _svgUse[a].CompareTo(_svgUse[b]));
            int target = SvgCap * 3 / 4;
            foreach (var k in keys)
            {
                if (_svgs.Count <= target || _svgUse[k] == _stamp) break;   // (never one drawn this frame)
                var o = _svgs[k]; if (o != null) { o.Release(); Kill(o); }
                _svgs.Remove(k); _svgUse.Remove(k);
            }
        }

        /// <summary>Frees the drawn SVGs whose key starts with `prefix` (the MOVES chips, when MOVES closes).</summary>
        public void DropSvgs(string prefix)
        {
            List<string> gone = null;
            foreach (var k in _svgs.Keys) if (k.StartsWith(prefix, StringComparison.Ordinal)) (gone ??= new List<string>()).Add(k);
            if (gone == null) return;
            foreach (var k in gone) { var o = _svgs[k]; if (o != null) { o.Release(); Kill(o); } _svgs.Remove(k); _svgUse.Remove(k); }
        }

        static SvgNode FindSvg(SvgNode n) { if (n.Tag == "svg") return n; foreach (var c in n.Children) { var r = FindSvg(c); if (r != null) return r; } return null; }

        static void Kill(UnityEngine.Object o)
        {
            if (o == null) return;
            if (Application.isPlaying) UnityEngine.Object.Destroy(o); else UnityEngine.Object.DestroyImmediate(o);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            foreach (var kv in _pics)
                if (!_assets.Contains(kv.Key)) Kill(kv.Value);
                else if (kv.Value != null) Resources.UnloadAsset(kv.Value);   // (an asset: given back, never destroyed)
            _pics.Clear();
            _assets.Clear();
            foreach (var r in _svgs.Values) if (r != null) { r.Release(); Kill(r); }
            _svgs.Clear();
            _svgUse.Clear();
            foreach (var r in _layers.Values) if (r != null) { r.Release(); Kill(r); }
            _layers.Clear();
            foreach (var m in _meshes) Kill(m);
            _meshes.Clear();
            foreach (var ah in _ahead.Values) ah.Drop();
            _ahead.Clear();
            _vr?.Dispose();
            _cb.Release();
            if (_quadMesh != null) Kill(_quadMesh);
            if (_quad != null) Kill(_quad);
            Kill(_mat);
        }
    }
}
