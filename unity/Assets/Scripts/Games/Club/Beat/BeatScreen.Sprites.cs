// Drop the Beat's moving pictures on screen (BeatSprites): the art cells drawn once into one atlas as the screen opens (a
// few a frame, their scenes compiled off the main thread: SceneWorkers), then each frame's quads written into fixed
// arrays (nothing allocated) and drawn as meshes: a run of quads from one picture (the atlas, or one squishy's photo
// sheet) is one mesh, between the pieces (a layer after piece a: sorting order 2 + 2a, ScreenHost's pieces being 1 + 2i;
// the runs of one order kept in theirs by a hair of depth). Resources/Club/Beat/BeatSprite.shader: premultiplied, the
// vertex's colour the quad's tint times its opacity; its alpha 0 adds the quad onto what's under it (the sketch's screen).
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Vector;
using SquishSquad.Vector.Gpu;
using UnityEngine;

namespace SquishSquad.Games.Club.Beat
{
    public sealed partial class BeatScreen
    {
        // ---- the atlas ----
        RenderTexture _atlas;
        VectorRenderer _vr;
        bool _atlasDone;
        SvgScene[] _cellScenes;
        int _atlasNext;
        readonly System.Diagnostics.Stopwatch _clock = new System.Diagnostics.Stopwatch();

        VectorRenderer Renderer()
        {
            if (_vr != null) return _vr;
            _vr = new VectorRenderer();
            var tile = Resources.Load<Texture2D>("Creatures/grain-tile");
            if (tile != null) _vr.Images["grain"] = (tile, new Vector2(8, 8));   // (the rigs' fabric: their photos)
            return _vr;
        }

        void StartAtlas()
        {
            var sp = _view.Sprites;
            sp.Pack();
            var cells = sp.Cells.ToArray();
            var scenes = _cellScenes = new SvgScene[cells.Length];
            SceneWorkers.Run(() =>
            {
                for (int i = 0; i < cells.Length; i++)
                {
                    var c = cells[i];
                    SvgScene s = null;
                    try { s = SvgScene.Compile(SvgMarkup.Parse(c.Markup), c.W * c.K, c.H * c.K); } catch (System.Exception) { }
                    System.Threading.Volatile.Write(ref scenes[i], s ?? Empty);
                }
            });
        }
        static readonly SvgScene Empty = SvgScene.Compile(SvgMarkup.Parse("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"1\" height=\"1\"/>"), 1, 1);

        /// <summary>The next cells into the atlas, about 4 ms of them a frame.</summary>
        void StepAtlas()
        {
            if (_atlasDone || _cellScenes == null) return;
            var sp = _view.Sprites;
            if (_atlas == null)
            {
                _atlas = VectorRenderer.Plain(sp.AtlasW, sp.AtlasH, "drop the beat atlas");
                var was = RenderTexture.active; RenderTexture.active = _atlas; GL.Clear(false, true, Color.clear); RenderTexture.active = was;
            }
            _clock.Restart();
            var vr = Renderer();
            while (_atlasNext < _cellScenes.Length)
            {
                var scene = System.Threading.Volatile.Read(ref _cellScenes[_atlasNext]);
                if (scene == null) return;   // (still being compiled)
                int i = _atlasNext++;
                int x = sp.Rects[i * 4], y = sp.Rects[i * 4 + 1], w = sp.Rects[i * 4 + 2], h = sp.Rects[i * 4 + 3];
                if (scene != Empty)
                {
                    var tmp = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
                    vr.RenderBaked(scene, tmp);
                    // (scene px y down, a texture's rows from the bottom)
                    Graphics.CopyTexture(tmp, 0, 0, 0, 0, w, h, _atlas, 0, 0, x, sp.AtlasH - y - h);
                    RenderTexture.ReleaseTemporary(tmp);
                }
                _cellScenes[i] = null;
                if (_clock.Elapsed.TotalMilliseconds > 4) break;
            }
            if (_atlasNext >= _cellScenes.Length) { _atlasDone = true; _cellScenes = null; }
        }

        // ---- the meshes ----
        const int MaxQuads = 640;
        Shader _shader;
        Material _atlasMat;
        readonly List<MeshFilter> _mf = new List<MeshFilter>();
        readonly List<MeshRenderer> _mr = new List<MeshRenderer>();
        Vector3[] _v; Vector2[] _uv; Color[] _c; int[] _tri;

        MeshRenderer Run(int i)
        {
            while (_mr.Count <= i)
            {
                var go = new GameObject("drop the beat lights " + _mr.Count);
                go.transform.SetParent(transform, false);
                var mesh = new Mesh { name = go.name }; mesh.MarkDynamic();
                var f = go.AddComponent<MeshFilter>(); f.sharedMesh = mesh;
                var r = go.AddComponent<MeshRenderer>();
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
                _mf.Add(f); _mr.Add(r);
            }
            return _mr[i];
        }

        void DrawSprites()
        {
            if (_view == null) return;
            if (_shader == null) { _shader = Resources.Load<Shader>("Club/Beat/BeatSprite"); if (_shader == null) return; }
            if (_atlasMat == null && _atlasDone) _atlasMat = new Material(_shader) { mainTexture = _atlas, name = "drop the beat atlas" };
            if (_v == null)
            {
                _v = new Vector3[MaxQuads * 4]; _uv = new Vector2[MaxQuads * 4]; _c = new Color[MaxQuads * 4]; _tri = new int[MaxQuads * 6];
                for (int j = 0; j < MaxQuads; j++) { int t = 6 * j, v = 4 * j; _tri[t] = v; _tri[t + 1] = v + 1; _tri[t + 2] = v + 2; _tri[t + 3] = v; _tri[t + 4] = v + 2; _tri[t + 5] = v + 3; }
            }
            var sp = _view.Sprites;
            float k = UiPiece.PxPerDp;
            int runs = 0, used = 0;
            foreach (var layer in sp.Layers)
            {
                var qs = layer.Quads;
                int i = 0;
                while (i < qs.Count && used < MaxQuads)
                {
                    int tex = qs[i].Tex;
                    Material mat = tex < 0 ? _atlasMat : _photos.MatOf(tex);
                    int j = i;
                    while (j < qs.Count && qs[j].Tex == tex) j++;
                    if (mat == null) { i = j; continue; }
                    int n = System.Math.Min(j - i, MaxQuads - used), v0 = used * 4;
                    for (int q = 0; q < n; q++) Quad(qs[i + q], v0 + q * 4, k, sp);
                    var r = Run(runs);
                    var mesh = _mf[runs].sharedMesh;
                    mesh.Clear();
                    mesh.SetVertices(_v, v0, n * 4); mesh.SetUVs(0, _uv, v0, n * 4); mesh.SetColors(_c, v0, n * 4); mesh.SetTriangles(_tri, 0, n * 6, 0, false);
                    mesh.bounds = new Bounds(new Vector3(Screen.width / 2f, -Screen.height / 2f, 0), new Vector3(Screen.width * 4f, Screen.height * 4f, 1));
                    r.sharedMaterial = mat;
                    r.sortingOrder = 2 + 2 * layer.After;   // (over piece After, under the next)
                    r.transform.localPosition = new Vector3(0, 0, -0.0005f * (runs + 1));   // (one order's runs in their order: nearer, later)
                    r.enabled = true;
                    runs++; used += n; i = j;
                }
            }
            for (int r = runs; r < _mr.Count; r++) if (_mr[r].enabled) { _mr[r].enabled = false; _mf[r].sharedMesh.Clear(); }
        }

        // a quad's four corners (top-left, top-right, bottom-right, bottom-left: its picture's box mapped by M), its uv and colour
        void Quad(in BeatQuad q, int v, float k, BeatSprites sp)
        {
            double x0, y0, x1, y1; float u0, u1, t0, t1;
            if (q.Tex < 0)
            {
                var c = sp.Cells[q.Cell];
                x0 = c.X; y0 = c.Y; x1 = c.X + c.W; y1 = c.Y + c.H;
                int o = q.Cell * 4; float iw = 1f / sp.AtlasW, ih = 1f / sp.AtlasH;
                // (half a texel in: a cell never samples its gutter)
                u0 = (sp.Rects[o] + 0.5f) * iw; u1 = (sp.Rects[o] + sp.Rects[o + 2] - 0.5f) * iw;
                t0 = 1 - (sp.Rects[o + 1] + 0.5f) * ih; t1 = 1 - (sp.Rects[o + 1] + sp.Rects[o + 3] - 0.5f) * ih;
            }
            else
            {
                x0 = 0; y0 = 0; x1 = BeatStage.Cell; y1 = BeatStage.Cell;
                _photos.CellUv(q.Tex, q.Cell, out u0, out t0, out u1, out t1);
            }
            var m = q.M;
            _v[v] = P(m, x0, y0, k); _v[v + 1] = P(m, x1, y0, k); _v[v + 2] = P(m, x1, y1, k); _v[v + 3] = P(m, x0, y1, k);
            _uv[v] = new Vector2(u0, t0); _uv[v + 1] = new Vector2(u1, t0); _uv[v + 2] = new Vector2(u1, t1); _uv[v + 3] = new Vector2(u0, t1);
            var col = new Color(q.R * q.A, q.G * q.A, q.B * q.A, q.Add ? 0 : q.A);
            _c[v] = col; _c[v + 1] = col; _c[v + 2] = col; _c[v + 3] = col;
        }
        static Vector3 P(in Affine m, double x, double y, float k) => new Vector3((float)(m.A * x + m.C * y + m.E) * k, -(float)(m.B * x + m.D * y + m.F) * k, 0);

        void FreeSprites()
        {
            foreach (var f in _mf) if (f != null && f.sharedMesh != null) Destroy(f.sharedMesh);
            _mf.Clear(); _mr.Clear();
            if (_atlasMat != null) { Destroy(_atlasMat); _atlasMat = null; }
            if (_atlas != null) { _atlas.Release(); Destroy(_atlas); _atlas = null; }
            _vr?.Dispose(); _vr = null;
            _atlasDone = false; _cellScenes = null;
        }
    }
}
