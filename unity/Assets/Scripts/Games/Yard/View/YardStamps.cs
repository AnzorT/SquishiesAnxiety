// The small things of a yard game's scrolling world that move and don't change (Slide & Splash: its spray, stars, dust, the
// boosts' streaks, trees, logs, the fall's clouds, the pool's drops and rings; 2026-12-19): each look is drawn once, into a
// shared texture (an atlas page, or one of its own when it's big), and every one of its kind is a quad of it, moved, turned,
// stretched and faded; the quads next to each other in the layer's order are one mesh, sent anew each frame. Before, a run of
// them was one picture as big as what they cover, made into shapes and drawn again every frame (the fall's 17 clouds: three
// pictures of the whole frame, 70-143 ms of the Galaxy A16's GPU each frame; a boost's drops: a new picture each).
// PerfLab stamps=0: as before.
using System;
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Vector;
using SquishSquad.Vector.Gpu;
using UnityEngine;
using UnityEngine.Rendering;

namespace SquishSquad.Games.Yard.View
{
    sealed class YardStamps
    {
        const int Page = 1024, Pad = 2;   // an atlas page's side, the clear edge round a look
        const int Side = 2048; const double Area = 1024 * 1024;   // the biggest texture: its longer side, its px
        const double Bigger = 1.15, Smaller = 0.3;     // how far from the size it was drawn at a look is shown: past that, drawn again
        const double BiggerSmall = 1.6;                // ... one under 64 px (a drop)

        /// <summary>One look: an element's markup without its own transform and opacity.</summary>
        public sealed class Kind
        {
            public string Markup; public bool Url, TooBig, Empty;
            public Box Units;                  // what it covers, in its units
            public SvgScene Scene; public double SceneAt; public string SceneDefs;   // (its shapes as last made, till they're drawn)
            public readonly List<Cell> Cells = new List<Cell>();
            public int Used;
        }
        public sealed class Cell
        {
            public double S0; public int X0, Y0, W, H;      // px a unit; its box in its own px
            public Atlas In; public int X, Y, Cw, Ch;        // its place in a page
            public RenderTexture Own; public string Defs; public int Used; public bool Capped;   // (drawn as big as it may be)
        }
        public sealed class Atlas { public RenderTexture Rt; public int ShelfY, ShelfX, ShelfH; public readonly List<Cell> Cells = new List<Cell>(); public readonly Dictionary<int, Stack<(int x, int y)>> Free = new Dictionary<int, Stack<(int, int)>>(); }

        readonly Dictionary<string, Kind> _kinds = new Dictionary<string, Kind>(StringComparer.Ordinal);
        readonly List<Atlas> _pages = new List<Atlas>();
        readonly Dictionary<int, RenderTexture> _scratch = new Dictionary<int, RenderTexture>();
        readonly Transform _root;
        static VectorRenderer _renderer;
        /// <summary>Looks drawn since made (the loading cover waits for these to settle, YardSprites.Drew).</summary>
        public int Drew;
        public YardStamps(Transform root) { _root = root; }

        static SvgScene Compile(string markup, string defs, double s) =>
            SvgScene.Compile(SvgMarkup.Parse("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"1\" height=\"1\" overflow=\"visible\"><defs>" + defs + "</defs>" + markup + "</svg>"), 1, 1, Affine.ScaleBy(s, s), null);

        static readonly System.Text.RegularExpressions.Regex Cuts = new System.Text.RegularExpressions.Regex(@"\s(?:clip-path|mask)=""[^""]*""|(?:clip-path|mask)\s*:\s*url\([^)]*\);?");
        static readonly System.Text.RegularExpressions.Regex Paints = new System.Text.RegularExpressions.Regex(@"url\([^)]*\)");
        static string Solid(string markup) => Paints.Replace(Cuts.Replace(markup, ""), "#000");

        /// <summary>The look of `markup`, shown at `s` px a unit: its shapes made if it's new.</summary>
        public Kind Of(string markup, double s)
        {
            if (_kinds.TryGetValue(markup, out var k)) { k.Used = Time.frameCount; return k; }
            long p = SquishSquad.App.PerfLog.Mark();
            k = new Kind { Markup = markup, Used = Time.frameCount, Url = markup.IndexOf('#') >= 0 && (markup.IndexOf("url(", StringComparison.Ordinal) >= 0 || markup.IndexOf("href", StringComparison.Ordinal) >= 0) };
            _kinds[markup] = k;
            // (a blur reaches past its shape, and a shape pointed at isn't here: their size can't be told)
            if (k.Url && (markup.IndexOf("filter", StringComparison.Ordinal) >= 0 || markup.IndexOf("href", StringComparison.Ordinal) >= 0)) { k.TooBig = true; k.Scene = null; return k; }
            try
            {
                // (its paints and clips are in the layer's defs, not known here: measured as if every paint were solid and
                // nothing cut, or a shape filled from the defs counts for nothing and its picture is cut to what's left)
                k.Scene = Compile(k.Url ? Solid(markup) : markup, "", s); k.SceneAt = s; k.SceneDefs = "";
                var b = Box.Empty;
                if (!VectorRenderer.ContentBox(k.Scene.Root.Children, ref b) || b.IsEmpty) k.Empty = true;
                else
                {
                    k.Units = new Box { X0 = b.X0 / s, Y0 = b.Y0 / s, X1 = b.X1 / s, Y1 = b.Y1 / s };
                    // (a plain shape may be drawn smaller than it's shown: the landing's flood)
                    if (Fits(b.W, b.H) < 1 && markup.Length > 300) k.TooBig = true;
                }
            }
            catch (Exception) { k.TooBig = true; }
            if (k.Url && !k.Empty) k.Scene = null;   // (its paints are in the layer's defs, known when it's drawn)
            SquishSquad.App.PerfLog.Add("yard: stamp shapes", p);
            return k;
        }

        // the look at `s` px a unit: one drawn near that size, or drawn now
        Cell At(Kind k, double s, string defs)
        {
            foreach (var c in k.Cells)
                if ((c.Own != null || c.In != null) && s >= c.S0 * Smaller && (s <= c.S0 * (Math.Max(c.W, c.H) <= 64 ? BiggerSmall : Bigger) || c.Capped) && (!k.Url || ReferenceEquals(c.Defs, defs) || string.Equals(c.Defs, defs, StringComparison.Ordinal)))
                { c.Used = Time.frameCount; return c; }
            long p = SquishSquad.App.PerfLog.Mark();
            double fit = Fits(k.Units.W * s, k.Units.H * s); if (fit < 1) s *= fit;
            if (k.Scene == null || Math.Abs(s / k.SceneAt - 1) > 1e-9 || !string.Equals(k.SceneDefs, defs, StringComparison.Ordinal)) { k.Scene = Compile(k.Markup, defs, s); k.SceneAt = s; k.SceneDefs = defs; }
            var n = new Cell { Capped = fit < 1, S0 = s, Defs = defs, Used = Time.frameCount };
            n.X0 = (int)Math.Floor(k.Units.X0 * s) - Pad; n.Y0 = (int)Math.Floor(k.Units.Y0 * s) - Pad;
            n.W = (int)Math.Ceiling(k.Units.X1 * s) + Pad - n.X0; n.H = (int)Math.Ceiling(k.Units.Y1 * s) + Pad - n.Y0;
            n.Cw = Size(n.W); n.Ch = Size(n.H);
            if (_renderer == null || !_renderer.Alive) _renderer = new VectorRenderer();
            _renderer.Images.Clear();
            if (n.Cw > 256 || n.Ch > 256)
            {
                n.Own = VectorRenderer.Plain(n.Cw, n.Ch, "yard stamp"); n.Own.wrapMode = TextureWrapMode.Clamp;
                _renderer.RenderBaked(k.Scene, n.Own, 4, n.X0, n.Y0);
            }
            else
            {
                Place(n);
                int key = n.Cw << 16 | n.Ch;
                if (!_scratch.TryGetValue(key, out var rt) || rt == null || !rt.IsCreated()) _scratch[key] = rt = VectorRenderer.Plain(n.Cw, n.Ch, "yard stamp scratch");
                _renderer.RenderBaked(k.Scene, rt, 4, n.X0, n.Y0);
                Graphics.CopyTexture(rt, 0, 0, 0, 0, n.Cw, n.Ch, n.In.Rt, 0, 0, n.X, n.Y);
            }
            k.Scene = null;
            k.Cells.Add(n); Drew++;
            SquishSquad.App.PerfLog.Add("yard: stamp drawn", p);
            return n;
        }
        static int Size(int n) => n <= 32 ? 32 : n <= 64 ? 64 : n <= 128 ? 128 : n <= 256 ? 256 : Math.Min(Side, (n + 127) / 128 * 128);
        // how much smaller than w x h px a look must be drawn (1: as it is)
        static double Fits(double w, double h) => Math.Min(1, Math.Min((Side - 2 * Pad - 2) / Math.Max(w, h), Math.Sqrt(Area / Math.Max(1, w * h))));

        // a place in a page: one let go of the same size, the page's shelves, the place of one not shown for a while, a new page
        void Place(Cell n)
        {
            int key = n.Cw << 16 | n.Ch, now = Time.frameCount;
            foreach (var a in _pages) if (a.Free.TryGetValue(key, out var f) && f.Count > 0) { (n.X, n.Y) = f.Pop(); n.In = a; a.Cells.Add(n); return; }
            foreach (var a in _pages) if (Shelf(a, n)) return;
            Cell old = null;
            foreach (var a in _pages) foreach (var c in a.Cells) if (c.Cw == n.Cw && c.Ch == n.Ch && now - c.Used > 60 && (old == null || c.Used < old.Used)) old = c;
            if (old != null) { n.In = old.In; n.X = old.X; n.Y = old.Y; old.In.Cells.Remove(old); old.In.Cells.Add(n); old.In = null; _drop.Add(old); return; }
            var page = new Atlas { Rt = VectorRenderer.Plain(Page, Page, "yard stamps") };
            page.Rt.wrapMode = TextureWrapMode.Clamp;
            _pages.Add(page);
            Shelf(page, n);
        }
        static bool Shelf(Atlas a, Cell n)
        {
            if (a.ShelfH != n.Ch || a.ShelfX + n.Cw > Page)
            {
                if (a.ShelfY + a.ShelfH + n.Ch > Page) return false;
                // (what's left of the shelf: places of its height)
                for (int x = a.ShelfX; a.ShelfH > 0 && x + a.ShelfH <= Page; x += a.ShelfH) { int k = a.ShelfH << 16 | a.ShelfH; if (!a.Free.TryGetValue(k, out var f)) a.Free[k] = f = new Stack<(int, int)>(); f.Push((x, a.ShelfY)); }
                a.ShelfY += a.ShelfH; a.ShelfX = 0; a.ShelfH = n.Ch;
            }
            n.X = a.ShelfX; n.Y = a.ShelfY; n.In = a; a.ShelfX += n.Cw; a.Cells.Add(n);
            return true;
        }
        readonly HashSet<Cell> _drop = new HashSet<Cell>();   // (cells whose place went to another: out of their kinds' lists)

        // ---- the meshes ----
        struct Vtx { public Vector3 P; public Vector3 U; }   // (U.z: its opacity)
        static readonly VertexAttributeDescriptor[] Layout = { new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 3) };
        const MeshUpdateFlags Quiet = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontResetBoneBounds;
        sealed class Batch
        {
            public GameObject Go; public Mesh Mesh; public MeshRenderer Mr; public int Room, Order = int.MinValue; public Texture Tex; public Vector4 Clip; public float ClipR = float.NaN;
        }
        readonly List<Batch> _batches = new List<Batch>();
        int _used, _life;
        Vtx[] _v = new Vtx[256]; int _n;
        Texture _tex;
        static Material _mat;
        static readonly int MainTexId = Shader.PropertyToID("_MainTex"), ClipId = Shader.PropertyToID("_Clip"), ClipRId = Shader.PropertyToID("_ClipR");
        MaterialPropertyBlock _props;

        /// <summary>A quad of `k` at `toDp` (its units to the screen's dp); the next ones until End are above it.</summary>
        public void Quad(Kind k, Affine toDp, double px, float opacity, string defs, ref int order, Vector4 clip, float clipR)
        {
            if (k.Empty || opacity <= 0.002f) return;
            var c = At(k, px, defs);
            Texture t = c.Own != null ? c.Own : c.In.Rt;
            if (_n > 0 && !ReferenceEquals(t, _tex)) End(ref order, clip, clipR);
            _tex = t;
            if (_n + 4 > _v.Length) Array.Resize(ref _v, _v.Length * 2);
            float tw = t.width, th = t.height, u0 = (c.X + 0.5f) / tw, u1 = (c.X + c.W - 0.5f) / tw;
            // (a picture's top row is its texture's last)
            float v0 = (c.Y + c.Ch - 0.5f) / th, v1 = (c.Y + c.Ch - c.H + 0.5f) / th;
            double s = c.S0, x0 = (c.X0 + 0.5) / s, y0 = (c.Y0 + 0.5) / s, x1 = (c.X0 + c.W - 0.5) / s, y1 = (c.Y0 + c.H - 0.5) / s;
            float kk = UiPiece.PxPerDp, op = Mathf.Min(1, opacity);
            void V(double x, double y, float u, float v) { var q = toDp.Apply(new Vec2(x, y)); _v[_n].P = new Vector3((float)q.X * kk, -(float)q.Y * kk, 0); _v[_n].U = new Vector3(u, v, op); _n++; }
            V(x0, y0, u0, v0); V(x1, y0, u1, v0); V(x1, y1, u1, v1); V(x0, y1, u0, v1);
        }
        /// <summary>The quads since the last one sent: a mesh on screen at `order`.</summary>
        public void End(ref int order, Vector4 clip, float clipR)
        {
            if (_n == 0) return;
            Batch b;
            if (_used < _batches.Count) b = _batches[_used];
            else
            {
                var go = new GameObject("yard stamps"); go.transform.SetParent(_root, false);
                b = new Batch { Go = go, Mesh = new Mesh { name = "yard stamps", hideFlags = HideFlags.HideAndDontSave }, Mr = go.AddComponent<MeshRenderer>() };
                b.Mesh.MarkDynamic(); go.AddComponent<MeshFilter>().sharedMesh = b.Mesh;
                if (_mat == null) _mat = new Material(Resources.Load<Shader>("VectorShaders/VectorStamp")) { hideFlags = HideFlags.HideAndDontSave };
                b.Mr.sharedMaterial = _mat;
                _batches.Add(b);
            }
            _used++;
            int quads = _n / 4;
            if (b.Room < quads)
            {
                b.Room = Math.Max(16, Mathf.NextPowerOfTwo(quads));
                b.Mesh.Clear();
                b.Mesh.SetVertexBufferParams(b.Room * 4, Layout);
                var ix = new ushort[b.Room * 6];
                for (int i = 0; i < b.Room; i++) { int a = i * 4, o = i * 6; ix[o] = (ushort)a; ix[o + 1] = (ushort)(a + 1); ix[o + 2] = (ushort)(a + 2); ix[o + 3] = (ushort)a; ix[o + 4] = (ushort)(a + 2); ix[o + 5] = (ushort)(a + 3); }
                b.Mesh.SetIndexBufferParams(ix.Length, IndexFormat.UInt16);
                b.Mesh.SetIndexBufferData(ix, 0, 0, ix.Length, Quiet);
                b.Mesh.bounds = new Bounds(Vector3.zero, new Vector3(1e6f, 1e6f, 1e6f));
            }
            b.Mesh.SetVertexBufferData(_v, 0, 0, _n, 0, Quiet);
            b.Mesh.SetSubMesh(0, new SubMeshDescriptor(0, quads * 6) { vertexCount = _n, bounds = b.Mesh.bounds }, Quiet);
            if (b.Mesh.subMeshCount != 1) b.Mesh.subMeshCount = 1;
            int at = UiPiece.SafeOrder(order++, "yard stamps");
            if (at != b.Order) { b.Order = at; b.Mr.sortingOrder = at; }
            if (!ReferenceEquals(b.Tex, _tex) || b.Clip != clip || b.ClipR != clipR)
            {
                b.Tex = _tex; b.Clip = clip; b.ClipR = clipR;
                _props ??= new MaterialPropertyBlock();
                _props.Clear(); _props.SetTexture(MainTexId, _tex); _props.SetVector(ClipId, clip); _props.SetFloat(ClipRId, clipR);
                b.Mr.SetPropertyBlock(_props);
            }
            if (!b.Mr.enabled) b.Mr.enabled = true;
            _n = 0; _tex = null;
        }

        /// <summary>After every layer this frame.</summary>
        public void EndFrame()
        {
            // (its first frames, under the loading cover: a quad of nothing, so the shader is made ready for the screen before
            //  the play; made at a ride's first star, 72-105 ms of the Galaxy A16's render thread)
            if (_life < 20 && _used == 0 && _n == 0)
            {
                _life++;
                if (_pages.Count == 0) { var page = new Atlas { Rt = VectorRenderer.Plain(Page, Page, "yard stamps") }; page.Rt.wrapMode = TextureWrapMode.Clamp; _pages.Add(page); }
                for (int i = 0; i < 4; i++) _v[i] = default;
                _n = 4; _tex = _pages[0].Rt; int o = 0; End(ref o, Vector4.zero, 0);
            }
            for (int i = _used; i < _batches.Count; i++) if (_batches[i].Mr.enabled) _batches[i].Mr.enabled = false;
            _used = 0;
            int now = Time.frameCount;
            if (_drop.Count > 0) { foreach (var k in _kinds.Values) k.Cells.RemoveAll(_drop.Contains); _drop.Clear(); }
            if (now % 30 != 0) return;
            bool lost = false; foreach (var a in _pages) if (a.Rt == null || !a.Rt.IsCreated()) lost = true;
            if (lost) { Forget(); return; }
            // big ones not shown for 2 s let go, the small ones' places after 10
            List<string> gone = null;
            foreach (var kv in _kinds)
            {
                var k = kv.Value;
                for (int i = k.Cells.Count - 1; i >= 0; i--)
                {
                    var c = k.Cells[i]; int idle = now - c.Used;
                    if (c.Own != null && idle > 120) { c.Own.Release(); UnityEngine.Object.Destroy(c.Own); k.Cells.RemoveAt(i); }
                    else if (c.Own == null && idle > 600) { int key = c.Cw << 16 | c.Ch; if (!c.In.Free.TryGetValue(key, out var f)) c.In.Free[key] = f = new Stack<(int, int)>(); f.Push((c.X, c.Y)); c.In.Cells.Remove(c); k.Cells.RemoveAt(i); }
                }
                if (k.Cells.Count == 0 && now - k.Used > 600) (gone ??= new List<string>()).Add(kv.Key);
            }
            if (gone != null) foreach (var g in gone) _kinds.Remove(g);
        }
        public void HideAll() { foreach (var b in _batches) b.Mr.enabled = false; _used = 0; }
        void Forget()
        {
            foreach (var k in _kinds.Values) { foreach (var c in k.Cells) if (c.Own != null) { c.Own.Release(); UnityEngine.Object.Destroy(c.Own); } k.Cells.Clear(); }
            foreach (var a in _pages) if (a.Rt != null) { a.Rt.Release(); UnityEngine.Object.Destroy(a.Rt); }
            _pages.Clear(); _drop.Clear();
        }
        public void Clear()
        {
            Forget(); _kinds.Clear(); _n = 0; _tex = null; _used = 0;
            foreach (var rt in _scratch.Values) if (rt != null) { rt.Release(); UnityEngine.Object.Destroy(rt); }
            _scratch.Clear();
            foreach (var b in _batches) { if (b.Mesh != null) UnityEngine.Object.Destroy(b.Mesh); if (b.Go != null) UnityEngine.Object.Destroy(b.Go); }
            _batches.Clear();
        }
    }
}
