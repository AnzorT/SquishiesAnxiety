// A room of the Squad House drawn from a save (HOUSE_PORT_PLAN.md stage 1: static, no creatures): the save loaded the
// way the page loads it (HouseSave), the room's values (RoomModel), the page's own room markup (HouseTemplate, from
// Resources/House/room-template.html), composed into one SVG (RoomCompose; pictures from Resources/House/pics as SVG
// text or PNG textures), <pattern> fills expanded (PatternExpand, until the vector renderer draws them), and drawn once
// by the GPU vector renderer into a texture shown on a quad.
//
// Framing: the 852 x 393 frame scaled to the screen's width, from the top-left (as the menu's .mm-house-in). The room
// is drawn once at camK 1 over everything the camera can show (View: the frame at the narrowest zoom, 0.85, plus the
// frame itself), and the camera (SetCamera: camK about (426, 343) of the box, House/HouseChrome.cs) only moves the
// quad's texture coordinates: the page scales the whole box, so it's the same picture. Placement follows MenuView's
// convention: page px, y down, World(p) = (x, -y).
using System;
using System.Collections.Generic;
using SquishSquad.Vector;
using SquishSquad.Vector.Gpu;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SquishSquad.House.View
{
    public sealed partial class HouseRoomView : MonoBehaviour
    {
        public int SortingOrder = 10;
        readonly PatternTex _patterns = new PatternTex();
        static bool Patterns => SquishSquad.App.PerfLab.Patterns;
        public int Msaa = 4;   // (8x on a whole room was a few hundred MB for a moment: the A15 closed the app for memory)

        /// <summary>The part of the frame (x, y, w, h frame px) the room texture covers: the frame at camK 0.85 (with its
        /// margins past the 852 x 393 room on a taller or wider screen: HouseFrame.MX / MY).</summary>
        public static double[] View
        {
            // (2026-11-29) kept while the frame's margins stay: it was made again on every read, several a frame
            get { if (_view == null || _viewMx != HouseFrame.MX || _viewMy != HouseFrame.MY) { _viewMx = HouseFrame.MX; _viewMy = HouseFrame.MY; _view = Region(0.85); } return _view; }
        }
        static double[] _view; static double _viewMx, _viewMy;
        static double[] Region(double k)
        {
            var a = HouseCamera.ToBox(-HouseFrame.MX, -HouseFrame.MY, k); var b = HouseCamera.ToBox(852 + HouseFrame.MX, 393 + HouseFrame.MY, k);
            double x0 = Math.Floor(a.x), y0 = Math.Floor(a.y + HouseFrame.BoxTop), x1 = Math.Ceiling(b.x), y1 = Math.Ceiling(b.y + HouseFrame.BoxTop);
            return new[] { x0, y0, x1 - x0, y1 - y0 };
        }

        Mesh _quad;
        MeshRenderer _lastRenderer;
        float _k = 1;
        public double CamK { get; private set; } = 1;

        HouseData _data;
        HouseTemplate _tpl;
        readonly List<ShownQuad> _made = new List<ShownQuad>();
        public HouseSave Save { get; private set; }
        public List<string> Notes { get; } = new List<string>();

        static readonly Dictionary<string, string> _resKept = new Dictionary<string, string>();
        /// <summary>Reads a text of the house's now and keeps it for Res, once (a screen's pictures, loaded before it opens).</summary>
        public static void Keep(string name) { if (!_resKept.ContainsKey(name)) { var t = ResNow(name); if (t != null) _resKept[name] = t; } }
        /// <summary>(The house closed)</summary>
        public static void DropKept() => _resKept.Clear();
        public static string Res(string name) => _resKept.TryGetValue(name, out var t) ? t : ResNow(name);
        static string ResNow(string name) { var a = Resources.Load<TextAsset>("House/" + name); var s = a != null ? a.text : null; if (a != null) Resources.UnloadAsset(a); return s; }

        /// <summary>Loads a save (json: the house6 document's data, or null for a new house) for a player. `res`: the house's
        /// data by name (null: Res, the main thread's; HouseScreen's own, read ahead, on another thread).</summary>
        public void Load(string json, int level, IList<int> ownedRosterIds, string room = "living", IList<string> ownedKeys = null, Func<string, string> res = null)
        {
            Save = new HouseSave(_data ??= HouseData.Load(res ?? Res));
            // the app's creature keys -> the house's roster ids
            if (ownedKeys != null) { var ids = new List<int>(ownedRosterIds ?? new List<int>()); foreach (var k in ownedKeys) { int i = Save.D.Roster.FindIndex(c => c.Str("key") == k); if (i >= 0 && !ids.Contains(i)) ids.Add(i); } ownedRosterIds = ids; }
            Save.Load(json, level, ownedRosterIds, room);
        }

        /// <summary>A piece of the room drawn on its own (a piece, its front part, a toy): its texture, where it is (frame
        /// px at camK 1) and its CSS z-index among the pieces and the creatures (House/View/HouseScreen sorts by it).</summary>
        public sealed class Piece { public Mesh Quad; public double[] Region, Box; public double Z; public int Index, Toy; public string Kind, Id; public MeshRenderer Renderer; public double Bx, By, Rot, Sx = 1, Sy = 1; public double Dx, Dy;
            /// <summary>With Lift: Rot turns it about the point Lift px over its bottom centre (a rolling toy's spin), and
            /// Sx scales it about its bottom centre after (the page's outer scale about 50 % 100 %).</summary>
            public double Lift;
            /// <summary>What its quad was last placed with (SetCamera skips it while they're the same).</summary>
            internal readonly double[] Placed = new double[8]; internal bool IsPlaced; }
        /// <summary>The squad (stage 4-5): the pieces' states its pictures show (rStOf, vars), front parts, drawing data.</summary>
        public HouseCreatures Sim;
        public readonly List<Piece> Pieces = new List<Piece>();
        /// <summary>The sorting order of a z-index among the pieces and creatures (the base room is below, the night over).</summary>
        public static int OrderOf(double z, int sub = 0) => 2000 + (int)Math.Round(z) * 4 + sub;

        /// <summary>Draws the current room (Save.Cur) at the menu's framing on a screen of width x height px: the room box
        /// unzoomed over View (the camera is SetCamera's), without its pieces; each piece, front part and toy as its own
        /// layer sorted by its z-index (the creatures go between them, as in the page's stacking box); over it all,
        /// unzoomed and frame-sized as in the page, the night overlay (a sibling of the box, not inside it).</summary>
        public void Draw(float width, float height)
        {
            long perf = SquishSquad.App.PerfLog.Mark();
            try { DrawHere(width, height); } finally { SquishSquad.App.PerfLog.Add("house: room draw", perf, Save?.Cur ?? "?", 0); }
        }
        void DrawHere(float width, float height)
        {
            DropJob();
            var job = NewJob(width);
            long tq = SquishSquad.App.PerfLog.Mark();
            job.Values();
            SquishSquad.App.PerfLog.Add("house: room model", tq);
            if (job.Vals == null) { Clear(); Notes.Clear(); Notes.AddRange(job.Model.Missing); return; }
            tq = SquishSquad.App.PerfLog.Mark();
            job.Compose(n => PicNow(n), n => PngNow(n), null);
            SquishSquad.App.PerfLog.Add("house: room layers", tq);
            foreach (var d in job.Draws) if (!Have(d)) d.Tx = RenderNew(d.Svg, d.Region, job.K);
            Swap(job);
        }

        // the room's drawing put up: its layers' textures on their quads (all made by now), the last one's dropped. (2026-11-30:
        // a layer that stayed as it was keeps its quad, its texture and the light-up floor its moments: each drawing made
        // them all again, 30-60 objects, and the Dance Room's floor drew its three moments again, ~0.4 s each)
        void Swap(Job job)
        {
            var L = job.L; float k = job.K;
            bool sameBase = L.BaseKey != null && _discoKey == L.BaseKey && _k == k;
            Pieces.Clear();
            if (!sameBase) ClearDisco();
            foreach (var kv in _texNow) _texWas[kv.Key] = kv.Value;
            _texNow.Clear();
            if (sameBase) { _keys.Clear(); foreach (var kv in _texWas) if (kv.Key.StartsWith("disco", StringComparison.Ordinal)) _keys.Add(kv.Key); foreach (var key in _keys) { _texNow[key] = _texWas[key]; _texWas.Remove(key); } }
            var was = _shownWas; _shownWas = _shown; _shown = was;
            if (Sim != null) { var model = job.Model; Sim.RnI = id => model.RnI.TryGetValue(id, out var ri) ? ri : null; }
            RoomK = job.RoomK; _k = k;
            Notes.Clear(); Notes.AddRange(job.Model.Missing); Notes.AddRange(L.Notes);
            Fronts.Clear(); foreach (var kv in job.Fronts) Fronts[kv.Key] = kv.Value;
            foreach (var d in job.Draws) Keep(d);
            if (SquishSquad.App.PerfLab.RoomDump) Dump("room-" + Save.Cur + ".svg", L.Base);
            _quad = Shows(job.Draws[0].Key, "room", job.Draws[0].Tx, 852 * k, 393 * k, SortingOrder);
            for (int idx = 0; idx < L.Pieces.Count; idx++)
            {
                var lp = L.Pieces[idx];
                int sub = lp.Kind == "toyshadow" ? 0 : lp.Kind == "toy" ? 1 : idx % 2;   // (a toy over its own shadow)
                var ld = job.Draws[1 + idx];   // (one with nothing in it: a quad of no size, which SetCamera leaves so)
                var q = Shows(ld.Key, "piece", ld.Tx, ld.Blank ? 0 : (float)(lp.Region[2] * k), ld.Blank ? 0 : (float)(lp.Region[3] * k), OrderOf(lp.Z, sub));
                Pieces.Add(new Piece { Quad = ld.Blank ? null : q, Region = lp.Region, Box = lp.Box, Z = lp.Z, Index = idx, Toy = lp.Index, Kind = lp.Kind, Id = lp.Id, Renderer = _lastRenderer });
            }
            if (!sameBase) { DiscoFind(L.Base, k); _discoKey = L.BaseKey; }
            SetCamera(CamK);
            ItemsOpacity(_itemsOp);
            // (the night is the frame's: inset 0, a gradient over the whole frame, so stretched to it)
            if (L.Night != null)
            {
                var nd = job.Draws[job.Draws.Count - 1];
                var nq = Shows(nd.Key, "night", nd.Tx, 852 * k, 393 * k, 30000);
                float x0 = (float)(-HouseFrame.MX * k), y0 = (float)(HouseFrame.MY * k), x1 = (float)((852 + HouseFrame.MX) * k), y1 = (float)(-(393 + HouseFrame.MY) * k);
                nq.SetVertices(new[] { new Vector3(x0, y0, 0), new Vector3(x1, y0, 0), new Vector3(x1, y1, 0), new Vector3(x0, y1, 0) }); nq.RecalculateBounds();
            }
            foreach (var q in _shownWas.Values) Destroy(q);
            _shownWas.Clear();
            DropUnused();
        }
        readonly List<string> _keys = new List<string>();
        string _discoKey;

        // a layer's quad on screen, by the layer's key
        sealed class ShownQuad { public GameObject Go; public Mesh Mesh; public Material Mat; public MeshRenderer R; }
        Dictionary<string, ShownQuad> _shown = new Dictionary<string, ShownQuad>(), _shownWas = new Dictionary<string, ShownQuad>();
        Mesh Shows(string key, string name, Texture tex, float fw, float fh, int order)
        {
            while (_shown.ContainsKey(key)) key += "+";   // (two layers alike)
            if (_shownWas.TryGetValue(key, out var q) && q.Mesh != null)
            {
                _shownWas.Remove(key);
                if (q.Mat.mainTexture != tex) q.Mat.mainTexture = tex;
                if (q.R.sortingOrder != order) q.R.sortingOrder = order;
                _lastRenderer = q.R;
            }
            else { q = NewQuad(name, tex, fw, fh, order); }
            _shown[key] = q;
            return q.Mesh;
        }
        static void Destroy(ShownQuad q) { Object.Destroy(q.Go); Object.Destroy(q.Mesh); Object.Destroy(q.Mat); }
        static Shader _showShader;
        ShownQuad NewQuad(string name, Texture tex, float fw, float fh, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = Vector3.zero;
            var mesh = new Mesh { name = "house quad" };
            mesh.SetVertices(new[] { new Vector3(0, 0, 0), new Vector3(fw, 0, 0), new Vector3(fw, -fh, 0), new Vector3(0, -fh, 0) });
            mesh.SetUVs(0, new[] { new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0), new Vector2(0, 0) });
            mesh.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            if (_showShader == null) _showShader = Resources.Load<Shader>("VectorShaders/VectorShow");
            var mat = new Material(_showShader) { mainTexture = tex };
            mr.sharedMaterial = mat;
            mr.sortingOrder = order;
            _lastRenderer = mr;
            return new ShownQuad { Go = go, Mesh = mesh, Mat = mat, R = mr };
        }

        // a night of one colour as RoomCompose writes it (a rect over the frame, a plain fill and its opacity)
        static readonly System.Text.RegularExpressions.Regex NightSolid = new System.Text.RegularExpressions.Regex("^<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 852 393\"><g transform=\"translate\\(0 0\\)\"><rect x=\"0\" y=\"0\" width=\"852\" height=\"393\" (fill=\"(?!url)[^\"]*\"(?: fill-opacity=\"[^\"]*\")?)/></g></svg>$");

        // PerfLab roomdump=1: a room's base layer markup into the app's files folder (adb pull it to look at its cost offline)
        static void Dump(string name, string svg)
        {
            try { System.IO.File.WriteAllText(System.IO.Path.Combine(Application.persistentDataPath, name), svg); Debug.Log("[PerfLab] wrote " + name + " (" + svg.Length / 1024 + " KB)"); }
            catch (Exception e) { Debug.LogWarning("[PerfLab] " + name + ": " + e.Message); }
        }

        /// <summary>The furniture layer's opacity (.sq-items: the pieces, toys and props over the bare room; the trip in fades
        /// it in, app/menu.js houseDrawn). Kept across redraws.</summary>
        public void ItemsOpacity(float a)
        {
            _itemsOp = a;
            foreach (var p in Pieces) if (p.Renderer != null) p.Renderer.sharedMaterial.SetFloat("_Opacity", a);
        }
        float _itemsOp = 1;

        /// <summary>The room's camK (renderVals: 0.85 indoors, 1 in the dance room, outdoors and on the beach).</summary>
        public double RoomK { get; private set; } = 1;
        /// <summary>Each piece's id: whether it has a front part drawn over its sitters (hasFr).</summary>
        public readonly Dictionary<string, bool> Fronts = new Dictionary<string, bool>();

        // an SVG layer (RoomLayers) drawn once by the GPU vector renderer, `view` (frame px) at k screen px per px
        // A piece's own redraw: each layer's texture kept by its markup, region and scale, so drawing the room again after
        // a change (a fridge opened, a piece moved) renders only the layers whose markup changed and keeps the rest, as
        // the page re-renders only what changed. The textures the last draw didn't use again are dropped after it.
        Dictionary<string, RenderTexture> _texNow = new Dictionary<string, RenderTexture>(), _texWas = new Dictionary<string, RenderTexture>();
        // (a disco floor's moment: by its markup; a room's layers: by what they were composed from, Keep)
        RenderTexture Render(string svg, double[] view, float k)
        {
            string key = k.ToString("R", System.Globalization.CultureInfo.InvariantCulture) + "|" + string.Join(",", view) + "|" + svg;
            if (_texNow.TryGetValue(key, out var have) && have != null) return have;
            if (_texWas.TryGetValue(key, out have) && have != null) { _texWas.Remove(key); _texNow[key] = have; return have; }
            var tex0 = RenderNew(svg, view, k);
            _texNow[key] = tex0;
            return tex0;
        }
        void DropUnused()
        {
            foreach (var t in _texWas.Values) if (t != null) { t.Release(); Destroy(t); }
            _texWas.Clear();
        }

        RenderTexture RenderNew(string svg, double[] view, float k)
        {
            long perf = SquishSquad.App.PerfLog.Mark();
            try { return RenderNewHere(svg, view, k); } finally { SquishSquad.App.PerfLog.Add("house: layer render", perf, "layer", svg.Length); }
        }
        RenderTexture RenderNewHere(string svg, double[] view, float k)
        {
            float vw = (float)view[2], vh = (float)view[3];
            int tw = Mathf.CeilToInt(vw * k), th = Mathf.CeilToInt(vh * k);
            // (a big layer kept on the device from the first time it's drawn: the Dance Room's base was ~1.1 s of the A15's
            // GPU each session, App/BakedCache; its markup names its pictures and patterns, all from the app's files)
            bool big = (long)tw * th >= 512 * 512;
            string bakedKey = big ? SquishSquad.App.BakedCache.Key(svg, tw, th, "house|" + string.Join(",", view) + "|" + k.ToString("R") + "|" + Msaa + "|" + Patterns) : null;
            if (big) { var kept = SquishSquad.App.BakedCache.Load(bakedKey, tw, th, "house layer"); if (kept != null) return kept; }
            var made = RenderNewDraw(svg, view, k, vw, vh, tw, th);
            if (big && made != null) SquishSquad.App.BakedCache.Save(bakedKey, made);
            return made;
        }
        RenderTexture RenderNewDraw(string svg, double[] view, float k, float vw, float vh, int tw, int th)
        {
            var root = SvgMarkup.Parse(svg);
            var images = new Dictionary<string, Texture>(); var made = new HashSet<Texture>();
            // the patterns as textures (House/PatternTex.cs), what's left of them copied into their tiles (PatternExpand)
            if (Patterns) _patterns.Prepare(root, k, href => href.StartsWith("flat:") ? null : Resources.Load<Texture2D>("House/pics/" + href));
            else _patterns.Used.Clear();
            // a picture drawn by several <use>s (the Dance Room's curved wall art) drawn once as a texture (PatternTex)
            if (Patterns && SquishSquad.App.PerfLab.UseTex) _patterns.PrepareUses(root, k, href => href.StartsWith("flat:") ? null : Resources.Load<Texture2D>("House/pics/" + href));
            else _patterns.Premultiplied.Clear();
            PatternExpand.Expand(root);
            (int, int)? Size(string href)
            {
                if (href.StartsWith("utex:")) return _patterns.Used.TryGetValue(href, out var ut) && ut != null ? (ut.width, ut.height) : ((int, int)?)null;
                if (!images.TryGetValue(href, out Texture t))
                {
                    // the dance room's 3D floor: its picture drawn by HouseFlat from the floor's tile (RoomCompose)
                    if (href.StartsWith("flat:")) { t = FlatPicture(href); if (t != null) made.Add(t); }
                    else t = Resources.Load<Texture2D>("House/pics/" + href);
                    images[href] = t;
                }
                return t == null ? ((int, int)?)null : (t.width, t.height);
            }
            var scene = SvgScene.Compile(root, vw * k, vh * k, Affine.Identity, Size);
            if (scene.Root.Children.Count == 0)
            {
                // nothing drawn (the night overlay by day): a clear texture, no multisampled target (a whole-frame 4x target
                // made, cleared and resolved for nothing: 107 ms of the A15's GPU)
                var empty = new RenderTexture(tw, th, 0, RenderTextureFormat.ARGB32) { name = "house layer" };
                empty.Create();
                var was = RenderTexture.active; RenderTexture.active = empty; GL.Clear(true, true, Color.clear); RenderTexture.active = was;
                foreach (var t in images.Values) if (t != null && !made.Contains(t)) Resources.UnloadAsset(t);
                return empty;
            }
            var tex = new RenderTexture(tw, th, 0, RenderTextureFormat.ARGB32) { name = "house layer" };
            tex.Create();
            using (var vr = new VectorRenderer())
            {
                foreach (var kv in images) if (kv.Value != null) vr.Images[kv.Key] = (kv.Value, Vector2.one);
                foreach (var kv in _patterns.Used) vr.Images[kv.Key] = (kv.Value, Vector2.one);
                foreach (var key in _patterns.Premultiplied) vr.Premultiplied.Add(key);
                // (drawn into a pooled multisampled target and resolved into tex: before 2026-11-28 a new 4x target with
                //  depth was made for every layer, ~70 MB for the room's base)
                vr.RenderBaked(scene, tex, Msaa);
            }
            foreach (var t in images.Values) if (t != null && !made.Contains(t)) Resources.UnloadAsset(t);
            return tex;
        }

        // HouseFlat's picture of a 3D floor as a texture (kept: the room is drawn again on every change of a piece; by href:
        // a light-up floor has one per moment). Drawn by the GPU (Resources/VectorShaders/HouseFlat.shader, the same
        // arithmetic as HouseFlat.Render); PerfLab flatgpu=0: on the CPU, as before (seconds on the A15 and ~35 MB of
        // garbage a picture: the Dance Room's opening froze 3 s and its light-up moments pushed the app out of memory).
        static readonly Dictionary<string, Texture> _flats = new Dictionary<string, Texture>();
        static Texture FlatPicture(string href)
        {
            if (_flats.TryGetValue(href, out var have) && have != null) return have;
            long perf = SquishSquad.App.PerfLog.Mark();
            try { return FlatPictureNew(href); } finally { SquishSquad.App.PerfLog.Add("house: flat floor", perf, "flat", 0); }
        }
        static Texture FlatPictureNew(string href)
        {
            if (!HouseFlat.Specs.TryGetValue(href, out var spec)) return null;
            if (_flats.Count >= 8) { foreach (var t in _flats.Values) if (t != null) Destroy(t); _flats.Clear(); DropFlatTiles(); }
            var sw = System.Diagnostics.Stopwatch.StartNew();
            Texture o = SquishSquad.App.PerfLab.FlatGpu ? FlatGpu(spec) : null;
            bool gpu = o != null;
            if (o == null) o = FlatCpu(spec);
            _flats[href] = o;
            if (SquishSquad.App.PerfLab.Log)
                Debug.Log($"[Perf] flat floor {(gpu ? "gpu" : "CPU")}: {spec.Layers.Count} layers, {o.width}x{o.height}, {sw.Elapsed.TotalMilliseconds:0} ms ({_flatTiles.Count} tiles kept; {href.Substring(0, Math.Min(80, href.Length))})");
            return o;
        }

        // a floor tile's pixels (straight RGBA 0..1, rows from the top), read back from the GPU (they aren't imported readable)
        static (int w, int h, float[] rgba) Tile(string url)
        {
            var t = Resources.Load<Texture2D>("House/pics/" + url); if (t == null) return (0, 0, null);
            // (the floors' tiles are imported readable, 2026-11-28: their pixels from the CPU's copy; read back from the GPU,
            //  each waited for everything queued before it, the Dance Room's base layer too: a tile took 0.15-1.5 s)
            Color32[] px; Texture2D r = null;
            if (t.isReadable) px = t.GetPixels32();
            else
            {
                var rt = RenderTexture.GetTemporary(t.width, t.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
                Graphics.Blit(t, rt); var prev = RenderTexture.active; RenderTexture.active = rt;
                r = new Texture2D(t.width, t.height, TextureFormat.RGBA32, false); r.ReadPixels(new Rect(0, 0, t.width, t.height), 0, 0); r.Apply();
                RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
                px = r.GetPixels32();
            }
            int tw = t.width, th = t.height; var f = new float[tw * th * 4];
            for (int y = 0; y < th; y++) for (int x = 0; x < tw; x++) { var c = px[(th - 1 - y) * tw + x]; int i = (y * tw + x) * 4; f[i] = c.r / 255f; f[i + 1] = c.g / 255f; f[i + 2] = c.b / 255f; f[i + 3] = c.a / 255f; }
            if (r != null) Destroy(r); Resources.UnloadAsset(t);
            return (tw, th, f);
        }

        static Texture2D FlatCpu(HouseFlat.Spec spec)
        {
            var (w, h, rgba) = HouseFlat.Render(spec, Tile);
            var o = new Texture2D(w, h, TextureFormat.RGBA32, false) { name = "flat floor", wrapMode = TextureWrapMode.Clamp };
            var cs = new Color32[w * h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { int i = (y * w + x) * 4; cs[(h - 1 - y) * w + x] = new Color32((byte)(rgba[i] * 255 + 0.5f), (byte)(rgba[i + 1] * 255 + 0.5f), (byte)(rgba[i + 2] * 255 + 0.5f), (byte)(rgba[i + 3] * 255 + 0.5f)); }
            o.SetPixels32(cs); o.Apply(false, true);
            return o;
        }

        // a floor tile's pyramid as a texture (FlatGpu), by its url: made once, not for every picture of the floor (a
        // light-up floor has one a moment, each read its tiles back from the GPU and built their pyramids on the CPU
        // again: the Dance Room's opening had frames of 1.3 s and 0.4 s, 2026-11-28)
        static readonly Dictionary<string, (Texture2D tex, Vector4 info)> _flatTiles = new Dictionary<string, (Texture2D, Vector4)>();
        static void DropFlatTiles() { foreach (var t in _flatTiles.Values) if (t.tex != null) Destroy(t.tex); _flatTiles.Clear(); }
        static (Texture2D tex, Vector4 info) FlatTile(string url, bool rep)
        {
            if (_flatTiles.TryGetValue(url, out var have) && have.tex != null) return (have.tex, new Vector4(have.info.x, have.info.y, have.info.z, rep ? 1 : 0));
            var tsw = System.Diagnostics.Stopwatch.StartNew();
            (int w, int h) t; List<HouseFlat.Mip> pyr;
            if (_ahead.TryGetValue(url, out var ah) && ah.Ready && ah.Pyr != null) { t = (ah.W, ah.H); pyr = ah.Pyr; }
            else
            {
                var t0 = Tile(url);
                if (t0.rgba == null) return (null, Vector4.zero);   // (Render: a layer with no picture is left out)
                t = (t0.w, t0.h);
                // the tile's pyramid (HouseFlat's own, premultiplied) as the texture's mip levels, read exactly (Load)
                pyr = HouseFlat.Pyramid(t0.w, t0.h, t0.rgba);
            }
            if (ah != null && ah.Ready) _ahead.Remove(url);
            var tex = new Texture2D(t.w, t.h, TextureFormat.RGBAFloat, pyr.Count, true) { name = "flat tile", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            for (int m = 0; m < pyr.Count; m++) tex.SetPixelData(pyr[m].Px, m);
            tex.Apply(false, true);
            var info = new Vector4(t.w, t.h, pyr.Count, 0);
            _flatTiles[url] = (tex, info);
            if (SquishSquad.App.PerfLab.Log) Debug.Log($"[Perf] flat tile {url}: {t.w}x{t.h}, {pyr.Count} levels, {tsw.Elapsed.TotalMilliseconds:0} ms");
            return (tex, new Vector4(info.x, info.y, info.z, rep ? 1 : 0));
        }

        static Material _flatMat;
        static Texture2D _flatNone;
        static readonly Vector4[] _flatBox = new Vector4[4], _flatInfo = new Vector4[4];
        static Texture FlatGpu(HouseFlat.Spec s)
        {
            if (s.Layers.Count > 4 || !SystemInfo.SupportsTextureFormat(TextureFormat.RGBAFloat)) return null;
            if (_flatMat == null)
            {
                var sh = Resources.Load<Shader>("VectorShaders/HouseFlat");
                if (sh == null || !sh.isSupported) return null;
                _flatMat = new Material(sh);
                _flatNone = new Texture2D(1, 1, TextureFormat.RGBAFloat, false, true);
            }
            int W = Math.Max(1, (int)Math.Ceiling((s.X1 - s.X0) * HouseFlat.K)), H = Math.Max(1, (int)Math.Ceiling((s.Y1 - s.Y0) * HouseFlat.K));
            for (int i = 0; i < 4; i++)
            {
                _flatBox[i] = new Vector4(0, 0, 1, 1); _flatInfo[i] = Vector4.zero;
                _flatMat.SetTexture("_T" + i, _flatNone);
                if (i >= s.Layers.Count) continue;
                var l = s.Layers[i];
                _flatBox[i] = new Vector4((float)l.X, (float)l.Y, (float)l.W, (float)l.H);
                var (tex, info) = FlatTile(l.Url, l.Rep);
                if (tex == null) continue;   // (Render: a layer with no picture is left out)
                _flatMat.SetTexture("_T" + i, tex);
                _flatInfo[i] = info;
            }
            var bg = HouseFlat.Hex(s.Bg);
            _flatMat.SetVector("_Plane", new Vector4((float)s.L, (float)s.T, (float)s.W, (float)s.H));
            _flatMat.SetVector("_Orig", new Vector4((float)s.Ox, (float)s.Oy, (float)s.Px, (float)s.Py));
            _flatMat.SetVector("_Cam", new Vector4((float)(s.Angle * Math.PI / 180), (float)s.D, (float)HouseFlat.K, s.Layers.Count));
            _flatMat.SetVector("_Box", new Vector4((float)s.X0, (float)s.Y0, W, H));
            _flatMat.SetVector("_Bg", new Vector4(bg.r, bg.g, bg.b, 1));
            _flatMat.SetVectorArray("_LBox", _flatBox);
            _flatMat.SetVectorArray("_LInfo", _flatInfo);
            var rt = new RenderTexture(W, H, 0, RenderTextureFormat.ARGB32) { name = "flat floor", wrapMode = TextureWrapMode.Clamp };
            rt.Create();
            Graphics.Blit(Texture2D.whiteTexture, rt, _flatMat);
            return rt;
        }

        // a quad of its own (the light-up floor's moments: gone with them, ClearDisco)
        Mesh Quad(string name, Texture tex, float fw, float fh, int order)
        {
            var q = NewQuad(name, tex, fw, fh, order);
            _made.Add(q);
            return q.Mesh;
        }

        /// <summary>A frame point (px, 852 x 393) in this view's local space (the frame isn't zoomed: UI over the room).</summary>
        public Vector3 WorldFrame(double fx, double fy) => new Vector3((float)(fx * _k), (float)(-fy * _k), 0);
        /// <summary>A room box point (px) where it is drawn now (the camera's zoom), in this view's local space.</summary>
        public Vector3 World(double bx, double by) { double k = CamK, fx = 426 + k * (bx - 426), fy = 393 + k * (by + HouseFrame.BoxTop - 393); return new Vector3((float)(fx * _k), (float)(-fy * _k), 0); }

        /// <summary>The camera's scale (camK): the frame shows the room box scaled by k about (426, 343) of the box.</summary>
        public void SetCamera(double k)
        {
            CamK = k;
            if (_quad == null) return;
            // (2026-11-29) only what moved is placed again: it ran every frame (30-60 mesh uploads) though the camera moves
            // for 450 ms after a room change and a piece only while it bobs, bounces or rolls. All is placed again when
            // the camera, the scale or the frame's margins change, or the room's quad is new; a piece when its own moves do
            bool all = _quad != _placedQuad || !Bits(k, _placedK) || _k != _placedScale || !Bits(HouseFrame.MX, _placedMx) || !Bits(HouseFrame.MY, _placedMy);
            if (all) { _placedQuad = _quad; _placedK = k; _placedScale = _k; _placedMx = HouseFrame.MX; _placedMy = HouseFrame.MY; }
            var vw = View;
            // a frame corner -> the box at k -> the same point of the unzoomed frame (the texture's) -> its uv
            Vector2 Uv(double fx, double fy)
            {
                var b = HouseCamera.ToBox(fx, fy, k);
                double gx = b.x, gy = b.y + HouseFrame.BoxTop;
                return new Vector2((float)((gx - vw[0]) / vw[2]), (float)(1 - (gy - vw[1]) / vw[3]));
            }
            // (the whole frame: the room's picture reaches past the 852 x 393 room, more floor and ceiling show)
            double fx0 = -HouseFrame.MX, fy0 = -HouseFrame.MY, fx1 = 852 + HouseFrame.MX, fy1 = 393 + HouseFrame.MY;
            Vector3 F(double fx, double fy) => new Vector3((float)(fx * _k), (float)(-fy * _k), 0);
            if (all)
            {
                _quad.SetVertices(new[] { F(fx0, fy0), F(fx1, fy0), F(fx1, fy1), F(fx0, fy1) }); _quad.RecalculateBounds();
                _quad.SetUVs(0, new[] { Uv(fx0, fy0), Uv(fx1, fy0), Uv(fx1, fy1), Uv(fx0, fy1) });
            }
            // a piece's quad: its corners (frame px at camK 1) scaled by k about (426, 393), the box's (426, 343)
            Vector3 V(double gx, double gy) { double fx = 426 + k * (gx - 426), fy = 393 + k * (gy - 393); return new Vector3((float)(fx * _k), (float)(-fy * _k), 0); }
            foreach (var d in _disco) { if (!all && d.Placed) continue; d.Placed = true; var r = d.Region; d.Quad.SetVertices(new[] { V(r[0], r[1]), V(r[0] + r[2], r[1]), V(r[0] + r[2], r[1] + r[3]), V(r[0], r[1] + r[3]) }); d.Quad.RecalculateBounds(); }
            foreach (var p in Pieces)
            {
                if (p.Quad == null) continue;
                var pl = p.Placed;
                if (!all && p.IsPlaced && Bits(pl[0], p.Dx) && Bits(pl[1], p.Dy) && Bits(pl[2], p.Rot) && Bits(pl[3], p.Sx) && Bits(pl[4], p.Sy) && Bits(pl[5], p.Bx) && Bits(pl[6], p.By) && Bits(pl[7], p.Lift)) continue;
                p.IsPlaced = true; pl[0] = p.Dx; pl[1] = p.Dy; pl[2] = p.Rot; pl[3] = p.Sx; pl[4] = p.Sy; pl[5] = p.Bx; pl[6] = p.By; pl[7] = p.Lift;
                double x = p.Region[0] + p.Dx, y = p.Region[1] + p.Dy, w = p.Region[2], h = p.Region[3];
                if (p.Lift != 0)
                {
                    // a rolling toy: turned about its spin centre, then scaled about its bottom centre, then moved
                    var B = p.Box ?? p.Region; double bx = B[0] + B[2] / 2, by = B[1] + B[3], px = bx, py = by - p.Lift, a = p.Rot * Math.PI / 180, ca = Math.Cos(a), sa = Math.Sin(a);
                    Vector3 T(double gx, double gy) { double u = gx - px, v = gy - py, rx = px + u * ca - v * sa - bx, ry = py + u * sa + v * ca - by; return V(bx + rx * p.Sx + p.Dx + p.Bx, by + ry * p.Sy + p.Dy + p.By); }
                    p.Quad.SetVertices(new[] { T(x - p.Dx, y - p.Dy), T(x - p.Dx + w, y - p.Dy), T(x - p.Dx + w, y - p.Dy + h), T(x - p.Dx, y - p.Dy + h) });
                    p.Quad.RecalculateBounds(); continue;
                }
                if (p.Rot != 0 || p.Sx != 1 || p.Sy != 1 || p.Bx != 0 || p.By != 0)
                {
                    // a bounce (the speakers on the beat): translate, rotate, scale about the piece's bottom centre
                    var B = p.Box ?? p.Region; double ox = B[0] + B[2] / 2 + p.Dx, oy = B[1] + B[3] + p.Dy, a = p.Rot * Math.PI / 180, ca = Math.Cos(a), sa = Math.Sin(a);
                    Vector3 T(double gx, double gy) { double u = (gx - ox) * p.Sx, v = (gy - oy) * p.Sy; return V(ox + p.Bx + u * ca - v * sa, oy + p.By + u * sa + v * ca); }
                    p.Quad.SetVertices(new[] { T(x, y), T(x + w, y), T(x + w, y + h), T(x, y + h) });
                    p.Quad.RecalculateBounds(); continue;
                }
                p.Quad.SetVertices(new[] { V(x, y), V(x + w, y), V(x + w, y + h), V(x, y + h) });
                p.Quad.RecalculateBounds();
            }
        }
        Mesh _placedQuad; double _placedK, _placedMx, _placedMy; float _placedScale;
        static bool Bits(double a, double b) => BitConverter.DoubleToInt64Bits(a) == BitConverter.DoubleToInt64Bits(b);

        // ---- the light-up dance floors (app/menu.js SquishDisco, patches.mjs rt.flatFx, 2026-11-21) ----
        // Over the floor, a copy of the room's picture where the floor is (the room's SVG with the plane's tile at moment
        // k, only the floor's region: what's drawn over the floor, its shading and trims, comes with it), one per moment
        // 1..3, shown during its slot of the loop (D / 4 s each, no fade: step-end); moment 0 is the room's own. Made one a
        // frame once the room is drawn (each plane's picture takes a moment); the time stands still while the house does
        // (sq-hfz: under the Catalog, the map).
        sealed class Disco { public Mesh Quad; public MeshRenderer R; public double[] Region; public int K; public bool Placed; }
        readonly List<Disco> _disco = new List<Disco>();
        string _discoSvg, _discoHref; double[] _discoRegion; int _discoNext; double _discoMs, _discoLoop;
        static bool _discoRead;
        void DiscoFind(string baseSvg, float k)
        {
            _discoSvg = null; _disco.Clear();
            if (!_discoRead) { _discoRead = true; HouseFlat.LoadDisco(Res("disco")); }
            var m = System.Text.RegularExpressions.Regex.Match(baseSvg, "href=\"(flat:[^\"|@]+\\|[^\"]*)\"");
            if (!m.Success || HouseFlat.Moment(m.Groups[1].Value, 1) == null || !HouseFlat.Specs.TryGetValue(m.Groups[1].Value, out var s)) return;
            var id = m.Groups[1].Value.Substring(5, m.Groups[1].Value.IndexOf('|') - 5);
            _discoLoop = HouseFlat.Disco[id].D * 1000;
            // the floor's region (frame px at camK 1): the plane's box inside its clip (the template's: the box at room
            // (-220, -230), its clip-path 'M46 630 A600 300 0 0 1 1246 630 Z'), the room box at BoxTop, within View
            double x0 = Math.Max(s.X0, 46) - 220, x1 = Math.Min(s.X1, 1246) - 220, y0 = Math.Max(s.Y0, 330) - 230 + HouseFrame.BoxTop, y1 = Math.Min(s.Y1, 630) - 230 + HouseFrame.BoxTop;
            x0 = Math.Floor(Math.Max(x0, View[0])); y0 = Math.Floor(Math.Max(y0, View[1])); x1 = Math.Ceiling(Math.Min(x1, View[0] + View[2])); y1 = Math.Ceiling(Math.Min(y1, View[1] + View[3]));
            if (x1 <= x0 || y1 <= y0) return;
            _discoSvg = baseSvg; _discoHref = m.Groups[1].Value; _discoRegion = new[] { x0, y0, x1 - x0, y1 - y0 }; _discoNext = 1;
        }
        /// <summary>The light-up floor's clock: `ms` more of it (0 while the house stands still): shows the moment due (those
        /// made by now: StepDisco).</summary>
        public void DiscoTick(double ms)
        {
            if (_discoSvg == null) return;
            _discoMs = (_discoMs + ms) % Math.Max(1, _discoLoop);
            int due = (int)Math.Floor(_discoMs / (_discoLoop / HouseFlat.DK)) % HouseFlat.DK;
            foreach (var d in _disco) if (d.R != null) d.R.enabled = d.K == due;
        }

        void ClearDisco()
        {
            DropDisco();
            _disco.Clear(); _discoSvg = null; _discoKey = null;
            foreach (var q in _made) Destroy(q);
            _made.Clear();
        }
        void Clear()
        {
            Pieces.Clear(); ClearDisco();
            foreach (var q in _shown.Values) Destroy(q);
            _shown.Clear();
            // (the layers' textures wait: the next draw takes the ones it needs again, DropUnused the rest)
            foreach (var kv in _texNow) _texWas[kv.Key] = kv.Value;
            _texNow.Clear();
        }

        void OnDestroy()
        {
            DropJob(); Clear(); DropUnused(); _patterns.Dispose(); _vr?.Dispose(); _ahead.Clear();
            // (2026-11-29) the dance floors' pictures and their tiles' pyramids go with the house (static: they stayed for the
            // session, float textures of a few MB each); opening the house again makes the ones it needs
            foreach (var t in _flats.Values) if (t != null) { if (t is RenderTexture rt) rt.Release(); Destroy(t); }
            _flats.Clear(); DropFlatTiles();
            if (_flatMat != null) Destroy(_flatMat); _flatMat = null;
            if (_flatNone != null) Destroy(_flatNone); _flatNone = null;
        }
    }
}
