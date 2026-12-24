// One piece of UI on screen: an SVG (UiSvg / an exported piece) drawn once into its own texture at the screen's
// density, or a picture (a squishy), on a quad that the owner places each frame with any 2D transform and opacity,
// the way React Native moves a view with its transform and opacity styles.
//   Units: dp, y down, (0, 0) the screen's top-left. UiPiece.PxPerDp maps them to the screen's pixels (world units are
//   pixels, y up: MenuScreen's camera).
using System;
using System.Collections.Generic;
using SquishSquad.Vector;
using SquishSquad.Vector.Gpu;
using UnityEngine;

namespace SquishSquad.Ui
{
    public sealed class UiPiece : MonoBehaviour
    {
        /// <summary>Screen pixels per dp (the screen's height / 384 on phones held sideways).</summary>
        public static float PxPerDp = 2.8125f;
        /// <summary>Pictures an SVG names in &lt;image href&gt; (Resources paths without the extension).</summary>
        /// <summary>An &lt;image&gt;'s picture: a Resources texture, or "still:&lt;key&gt;" a creature's cut-out (the Characters
        /// screen's, Resources/Characters/still/&lt;key&gt;.png.bytes).</summary>
        public static System.Func<string, Texture2D> LoadPicture = name => name != null && name.StartsWith("still:") ? Still(name.Substring(6)) : Resources.Load<Texture2D>(name);
        static Texture2D Still(string key)
        {
            var b = Resources.Load<TextAsset>("Characters/still/" + key + ".png");
            if (b == null) return null;
            var t = new Texture2D(2, 2, TextureFormat.RGBA32, false) { name = "still " + key, wrapMode = TextureWrapMode.Clamp };
            bool ok = t.LoadImage(b.bytes, true);
            Resources.UnloadAsset(b);
            return ok ? t : null;
        }

        float _w, _h, _margin;      // the piece's box and the room drawn around it (shadows, overhangs), dp
        RenderTexture _rt;
        System.Collections.Generic.Dictionary<string, Texture> _noise;   // (its feTurbulence textures: Renderer)
        MeshRenderer _mr;
        MeshFilter _mf;
        MaterialPropertyBlock _props;
        Texture _tex;
        /// <summary>(PerfLab rwho) the picture it shows now: its size, or "none".</summary>
        public string TexInfo => _tex == null ? "none" : _tex.width + "x" + _tex.height;
        bool _straight;
        string _markup;

        /// <summary>Piece-local dp (its box's top-left is 0, 0) to screen dp.</summary>
        public Affine Transform = Affine.Identity;
        public float Opacity = 1;
        /// <summary>Its texture has mipmaps (set before the first SetSvg): for a piece scaled well below the size it's
        /// drawn at (the intro's ring waves).</summary>
        public bool Mipmapped;
        /// <summary>A big picture drawn from the same markup every time (the start-up screen's background, 2026-11-30): kept
        /// on the device as its pixels (App/BakedCache, OPTIMIZATION.md), so it's drawn only the first time after an
        /// install or an update.</summary>
        public bool KeepOnDevice;
        /// <summary>(2026-11-28) Draw only the box the markup's content covers, when that's well under the whole piece: its
        /// texture that box's size (the shared Bucket sizes), its quad there. For a picture redrawn every frame that's mostly
        /// empty (a yard game's moving parts over the whole stage: a whole-stage 4x target a frame on the A15).</summary>
        public bool Crop;
        /// <summary>After a cropped draw: whether the content went past the piece's box (it was cut there).</summary>
        public bool CropCut { get; private set; }
        /// <summary>ClipRadius >= 0: the quad cut to the rounded rectangle ClipRect (world px: x0, y0, x1, y1) with corners
        /// ClipRadius px round (VectorShow): a yard game's moving pictures, cut to its frame (Games/Yard/View/YardSprites).</summary>
        public Vector4 ClipRect;
        public float ClipRadius = -1;
        /// <summary>Cut to a rounded box in the dp its Transform maps to (its parent's: x, y, w, h, the corners' radius).</summary>
        public void ClipDp(float x, float y, float w, float h, float r)
        {
            var par = transform.parent; float k = PxPerDp;
            Vector3 a = new Vector3(x * k, -y * k, 0), b = new Vector3((x + w) * k, -(y + h) * k, 0);
            if (par != null) { a = par.TransformPoint(a); b = par.TransformPoint(b); }
            ClipRect = new Vector4(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
            ClipRadius = w > 0 ? r * Mathf.Abs(b.x - a.x) / w : 0;
        }
        public float Width => _w;
        public float Height => _h;

        /// <summary>Not null: this piece is a countdown border (Ui/Sweep): what's gone of it is coloured by the shader, so it's
        /// drawn once and moves every frame (its Left is read at each Apply).</summary>
        public Sweep Sweep;
        string _sweepCss; Color _sweepBack;

        static Material _show, _showClip, _showSweep;
        Material _matNow;
        static Material SweepMat()
        {
            if (_showSweep == null) { _showSweep = new Material(Resources.Load<Shader>("VectorShaders/VectorShow")) { hideFlags = HideFlags.HideAndDontSave }; _showSweep.EnableKeyword("SHOW_SWEEP"); }
            return _showSweep;
        }
        /// <summary>The countdown border's shader used once, into a small target (GpuWarm, under the launch screen), so a results
        /// card isn't its first use (a new shader's first use: 72-105 ms of the Galaxy A16's render thread, YardStamps).</summary>
        public static void WarmSweep(RenderTexture rt)
        {
            var m = new Mesh { hideFlags = HideFlags.HideAndDontSave };
            m.SetVertices(new[] { new Vector3(-1, 1, 0), new Vector3(1, 1, 0), new Vector3(1, -1, 0), new Vector3(-1, -1, 0) });
            m.SetUVs(0, new[] { new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0), new Vector2(0, 0) });
            m.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0);
            var props = new MaterialPropertyBlock();
            props.SetTexture("_MainTex", Texture2D.whiteTexture); props.SetFloat("_Opacity", 1);
            using (var cb = new UnityEngine.Rendering.CommandBuffer { name = "sweep warm-up" })
            {
                cb.SetRenderTarget(rt);
                cb.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
                cb.DrawMesh(m, Matrix4x4.identity, SweepMat(), 0, 0, props);
                Graphics.ExecuteCommandBuffer(cb);
            }
            UnityEngine.Object.Destroy(m);
        }

        public static UiPiece Create(Transform parent, string name, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var p = go.AddComponent<UiPiece>();
            p._mf = go.AddComponent<MeshFilter>();
            p._mr = go.AddComponent<MeshRenderer>();
            if (_show == null) _show = new Material(Resources.Load<Shader>("VectorShaders/VectorShow")) { hideFlags = HideFlags.HideAndDontSave };
            p._mr.sharedMaterial = p._matNow = _show;
            p._mr.sortingOrder = SafeOrder(order, name);
            p._props = new MaterialPropertyBlock();
            return p;
        }

        // (round 6, 2026-12-19) set every frame by most screens: the GameObject's name (a native call and a new string) only
        // read when the order is past 16 bits, and the renderer told only when it changed (Slide: a few dozen pieces a frame)
        public int Order
        {
            get => _mr.sortingOrder;
            set
            {
                int o = value >= short.MinValue && value <= short.MaxValue ? value : SafeOrder(value, name);
                if (o != _ordSet || !_ordKnown) { _mr.sortingOrder = o; _ordSet = o; _ordKnown = true; }
            }
        }
        int _ordSet; bool _ordKnown;

        /// <summary>A renderer's sortingOrder is 16 bits (-32768..32767): a bigger one wraps round to a negative and the
        /// piece is drawn under everything (2026-11-27: the house map at 33000 came out at -32536, under the room, so
        /// the map opened and nothing showed; the house's toast and veil too). Kept in range, and said once.</summary>
        public static int SafeOrder(int order, string who)
        {
            if (order >= short.MinValue && order <= short.MaxValue) return order;
            if (!_orderSaid) { _orderSaid = true; Debug.LogError("[UiPiece] sorting order " + order + " of '" + who + "' is past 16 bits (-32768..32767): kept at the edge"); }
            return order > 0 ? short.MaxValue : short.MinValue;
        }
        static bool _orderSaid;

        // one 1 x 1 texture per colour (straight alpha) for the solid pieces
        static readonly System.Collections.Generic.Dictionary<string, Texture2D> Solids = new System.Collections.Generic.Dictionary<string, Texture2D>();

        /// <summary>A rectangle of one CSS colour, w x h dp: a 1 x 1 texture stretched over the quad, nothing drawn. (A
        /// whole-screen dim drawn as an SVG went through a 4x MSAA target the screen's size: ~70 ms of the A15's GPU and
        /// a 12 MB texture, for one colour.)</summary>
        public void SetColor(string css, float w, float h)
        {
            if (!Solids.TryGetValue(css, out var t) || t == null)
            {
                Colors.TryParse(css, out var c);
                t = new Texture2D(1, 1, TextureFormat.RGBA32, false) { name = "solid " + css, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Point, hideFlags = HideFlags.HideAndDontSave };
                t.SetPixel(0, 0, new Color(c.R, c.G, c.B, c.A));
                t.Apply(false, true);
                Solids[css] = t;
            }
            if (_rt != null) { _rt.Release(); Kill(_rt); _rt = null; }
            SetPicture(t, w, h);
        }

        /// <summary>A top-to-bottom CSS linear-gradient over w x h dp (colours at `stops` 0..1, mixed in sRGB as CSS
        /// does): a 1 x 256 texture stretched over the quad (the house map's sea, a whole screen).</summary>
        public void SetVGradient(string[] colors, float[] stops, float w, float h)
        {
            string key = string.Join(",", colors) + "|" + string.Join(",", stops);
            if (!Solids.TryGetValue(key, out var t) || t == null)
            {
                var cs = new RGBA[colors.Length];
                for (int i = 0; i < colors.Length; i++) Colors.TryParse(colors[i], out cs[i]);
                const int N = 256;
                var px = new Color[N];
                for (int y = 0; y < N; y++)
                {
                    float v = 1 - (y + 0.5f) / N;   // (row 0 is the texture's bottom: the gradient's end)
                    int j = 0; while (j < stops.Length - 1 && v > stops[j + 1]) j++;
                    int k = Mathf.Min(j + 1, stops.Length - 1);
                    float span = stops[k] - stops[j], f = span > 0 ? Mathf.Clamp01((v - stops[j]) / span) : 0;
                    var a = cs[j]; var b = cs[k];
                    px[y] = new Color(a.R + (b.R - a.R) * f, a.G + (b.G - a.G) * f, a.B + (b.B - a.B) * f, a.A + (b.A - a.A) * f);
                }
                t = new Texture2D(1, N, TextureFormat.RGBA32, false) { name = "gradient", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
                t.SetPixels(px);
                t.Apply(false, true);
                Solids[key] = t;
            }
            if (_rt != null) { _rt.Release(); Kill(_rt); _rt = null; }
            SetPicture(t, w, h);
        }
        public bool Visible
        {
            get => _mr.enabled;
            // (shown again: its quad and material sent now, as they stand: a hidden piece sends nothing, Apply)
            set { if (value == _mr.enabled) return; _mr.enabled = value; if (value) { _aDone = false; Apply(); } }
        }

        /// <summary>Whether SetSvg with these would draw nothing (it shows that already).</summary>
        public bool Has(string markup, float w, float h) => markup == _markup && w == _w && h == _h && _rt != null;

        // (2026-11-30) pictures put off to later in the frame (Games/Yard/View: a game's are read and set before the rig's next
        // step is posted, and what they draw needs nothing of it: the step has the time), their shapes made meanwhile on the
        // shape threads (Vector/ShapeWorkers), as the creatures' are: 4-6 ms of the A15's main thread a frame of Slide & Splash
        sealed class Later
        {
            public UiPiece P; public string Markup; public float W, H, Margin, Px;
            public readonly ShapeJob Job = new ShapeJob();
            public SvgNode Root; public bool Started, HasHrefs;
            readonly List<string> _h = new List<string>();
            public readonly Func<SvgScene> Make;
            public Later()
            {
                Make = () =>
                {
                    Root = null; HasHrefs = false;
                    var root = SvgMarkup.Parse(Markup);
                    _h.Clear(); Hrefs(root, _h);
                    Root = root;
                    if (_h.Count > 0) { HasHrefs = true; return null; }   // (its pictures' sizes: the main thread's)
                    return SvgScene.Compile(root, W * Px, H * Px, Outer(root, Margin, Px), null);
                };
            }
        }
        static bool _laterOn;
        static readonly List<Later> _laterList = new List<Later>(), _laterPool = new List<Later>();
        /// <summary>Pictures set from here on are drawn at FlushLater (the last one set for each piece).</summary>
        public static void BeginLater() => _laterOn = true;
        public static void EndLater() => _laterOn = false;
        public static void FlushLater()
        {
            _laterOn = false;
            for (int i = 0; i < _laterList.Count; i++)
            {
                var l = _laterList[i]; var p = l.P;
                SvgScene scene = null;
                if (l.Started)
                {
                    long pw = SquishSquad.App.PerfLog.Mark();
                    try { scene = l.Job.Wait(); } catch (Exception) { scene = null; }
                    if (pw != 0 && p != null) SquishSquad.App.PerfLog.Add("picture's shapes waited for", pw, p.name, l.Markup.Length);
                }
                if (p != null && ReferenceEquals(p._laterMarkup, l.Markup))
                {
                    p._laterMarkup = null;
                    if (scene != null && p.Staging(l.Markup) == null) { p._wait?.Drop(); p._wait = null; p.SetNow(l.Markup, l.W, l.H, l.Margin, l.Root, scene); }
                    else p.SetSvg(l.Markup, l.W, l.H, l.Margin);
                    p._aDone = false; p.Apply();   // (its LateUpdate was before this: a new texture, a new quad)
                }
                l.P = null; l.Markup = null; l.Root = null; l.Started = false;
                _laterPool.Add(l);
            }
            _laterList.Clear();
        }
        PieceStage Staging(string markup) => PieceStage.Any && !NeverStaged && markup != null ? PieceStage.Of(this) : null;
        string _laterMarkup;
        /// <summary>Whether SetSvg with these would draw (its markup or size changed, or nothing drawn yet): a loading
        /// screen counts what's left to draw by it (ScreenHost.ShowSome, 2026-11-30).</summary>
        public bool Needs(string markup, float w, float h) => !(markup == _markup && w == _w && h == _h && _rt != null);

        /// <summary>Draws `markup` (an SVG w x h dp) into the piece's texture; nothing happens if it's unchanged.</summary>
        public void SetSvg(string markup, float w, float h, float margin = 6)
        {
            if (_laterOn && markup != null && !Mipmapped)
            {
                if (_laterMarkup == null && Has(markup, w, h)) return;
                Later l;
                if (_laterPool.Count > 0) { l = _laterPool[_laterPool.Count - 1]; _laterPool.RemoveAt(_laterPool.Count - 1); } else l = new Later();
                l.P = this; l.Markup = _laterMarkup = markup; l.W = w; l.H = h; l.Margin = margin; l.Px = PxPerDp;
                // (a picture that waits its turn makes its own: PieceStage)
                // (a small one is made as it's drawn: the threads are the creatures' first)
                l.Started = markup.Length >= 2500 && Staging(markup) == null;
                if (l.Started) l.Job.Start(l.Make);
                _laterList.Add(l);
                return;
            }
            if (PieceStage.Any && !NeverStaged && markup != null)
            {
                if (_wait != null && _wait.Is(markup, w, h)) return;
                if (_wait == null && Has(markup, w, h)) return;
                var stage = PieceStage.Of(this);
                if (stage != null)
                {
                    bool had = _wait != null;
                    _wait?.Drop();
                    _wait = new Wait(this, markup, w, h, margin);
                    if (!had) stage.Put(this);
                    return;
                }
            }
            _wait?.Drop(); _wait = null;
            SetNow(markup, w, h, margin);
        }
        /// <summary>Draws `markup` over some frames on `stage`; what it shows till then (nothing, if it's new) stays.</summary>
        public void SetSvgSoon(string markup, float w, float h, float margin, PieceStage stage)
        {
            if (_wait != null && _wait.Is(markup, w, h)) return;
            if (_wait == null && Has(markup, w, h)) return;
            bool had = _wait != null;
            _wait?.Drop();
            _wait = new Wait(this, markup, w, h, margin);
            if (!had) stage.Put(this);
        }
        // ---- a picture that waits its turn (PieceStage): its markup parsed and compiled on another thread (SceneWorkers),
        // its <image>s' pictures loaded here in between, then drawn, a few tiles a frame when it's a big one (BakeJob)
        sealed class Wait
        {
            readonly string _markup; readonly float _w, _h, _margin, _px; readonly bool _crop;
            CropBox _box;
            SvgNode _root; List<string> _hrefs; readonly Dictionary<string, (int, int)> _sizes = new Dictionary<string, (int, int)>();
            SvgScene _scene; BakePlan _plan;
            volatile int _state;   // 0 parsing, 1 parsed, 2 compiling, 3 ready, 4 failed
            public BakeJob Job; RenderTexture _into; Action<RenderTexture> _show;
            public Wait(UiPiece p, string markup, float w, float h, float margin)
            {
                _markup = markup; _w = w; _h = h; _margin = margin; _px = PxPerDp; _crop = p.Crop && !p.Mipmapped && SquishSquad.App.PerfLab.Crop;
                SceneWorkers.Run(() =>
                {
                    try
                    {
                        var root = SvgMarkup.Parse(_markup);
                        var hrefs = new List<string>(); UiPiece.Hrefs(root, hrefs);
                        _root = root; _hrefs = hrefs;
                        if (hrefs.Count == 0) Compile(); else _state = 1;
                    }
                    catch (Exception) { _state = 4; }
                });
            }
            void Compile()
            {
                try
                {
                    var outer = Outer(_root, _margin, _px);
                    _scene = SvgScene.Compile(_root, _w * _px, _h * _px, outer, href => _sizes.TryGetValue(href, out var z) ? z : ((int, int)?)null);
                    int pw = Px(_w, _margin, _px), ph = Px(_h, _margin, _px);
                    if (_crop) _box = CropBox.Of(_scene, pw, ph);
                    _plan = _box.Cut ? BakePlan.Of(_scene, _box.W, _box.H, _box.X, _box.Y) : BakePlan.Of(_scene, pw, ph);
                    _state = 3;
                }
                catch (Exception) { _state = 4; }
            }
            public bool Is(string markup, float w, float h) => markup == _markup && w == _w && h == _h;
            public void Drop() { Job?.Drop(); Job = null; if (_into != null) { _into.Release(); Kill(_into); _into = null; } }

            /// <summary>The next part of it, if there's one to do now: the work it was (-1: none). Done: shown.</summary>
            public double Step(UiPiece p, double left, bool notFirst, out bool done)
            {
                done = false;
                if (Job != null)
                {
                    if (notFirst) return -1;   // (its tiles: a frame's whole work)
                    var r = p.Renderer(); foreach (var href in _hrefs) { var t = Picture(href); if (t != null) r.Images[href] = (t, Vector2.one); }
                    long perf = SquishSquad.App.PerfLog.Mark();
                    bool end = Job.Step(r, left);
                    if (perf != 0) SquishSquad.App.PerfLog.Add("picture tiles", perf, p.name, Job.Tiles);
                    if (end)
                    {
                        Job = null; var rt = _into; _into = null; p.Show(rt, _markup, _w, _h, _margin); done = true;
                        if (_crop) p.ShowCrop(_scene, _box, _w, _h, _margin);
                    }
                    return SquishSquad.App.PerfLab.SliceWork;
                }
                if (_state == 0 || _state == 2) return -1;
                if (_state == 1)
                {
                    foreach (var href in _hrefs) { var t = Picture(href); if (t != null) _sizes[href] = (t.width, t.height); }
                    _state = 2;
                    SceneWorkers.Run(Compile);
                    return 0;
                }
                if (_state == 3 && _plan.Tiles != null && !p.Mipmapped)
                {
                    if (notFirst) return -1;
                    _into = _box.Cut ? VectorRenderer.Plain(_box.W, _box.H, p.name) : VectorRenderer.Plain(Px(_w, _margin, _px), Px(_h, _margin, _px), p.name);
                    Job = new BakeJob(_scene, _plan, _into);
                    return Step(p, left, notFirst, out done);
                }
                double work = _state == 3 ? _plan.Work : 0;
                if (work > left && notFirst) return -1;
                p.SetNow(_markup, _w, _h, _margin, _state == 3 ? _root : null, _state == 3 ? _scene : null);
                done = true;
                return Math.Max(work, 200000);
            }
            /// <summary>Drawn now, whatever it was waiting for.</summary>
            public void Now(UiPiece p)
            {
                if (Job != null) { while (!Step0(p)) { } return; }
                p.SetNow(_markup, _w, _h, _margin, _state == 3 ? _root : null, _state == 3 ? _scene : null);
            }
            bool Step0(UiPiece p) { Step(p, double.MaxValue, false, out var done); return done; }
        }
        Wait _wait;
        internal bool Waiting => _wait != null;
        /// <summary>A picture set isn't drawn yet (staged, or put off to later in the frame).</summary>
        /// <summary>A picture given isn't drawn yet.</summary>
        public bool Busy => _wait != null;
        /// <summary>... it is now.</summary>
        public void Finish() => DrawWaiting();
        internal bool ToCome => _wait != null || _laterMarkup != null;
        /// <summary>Drawn at once, whatever stage its screen is in (the cover's own pieces).</summary>
        public bool NeverStaged;
        internal double StepWaiting(double left, bool notFirst)
        {
            var w = _wait; if (w == null) return 0;
            double did = w.Step(this, left, notFirst, out var done);
            if (done && ReferenceEquals(_wait, w)) _wait = null;
            return did;
        }
        internal void DropWaiting() { _wait?.Drop(); _wait = null; }
        internal void DrawWaiting() { var w = _wait; _wait = null; w?.Now(this); }

        static int Px(float v, float margin, float pxPerDp) => Mathf.Max(1, Mathf.CeilToInt((v + 2 * margin) * pxPerDp));
        static Affine Outer(SvgNode root, float margin, float pxPerDp)
        {
            // an <svg> with no viewBox is in the piece's own units (dp), as if its viewBox were its box; without this its
            // units were the texture's px, so it came out PxPerDp times too small in the top-left corner (the intro's
            // box, shadow, ring, sparks and peeking squad)
            var outer = Affine.Translate(margin * pxPerDp, margin * pxPerDp);
            return HasViewBox(root) ? outer : outer * Affine.ScaleBy(pxPerDp, pxPerDp);
        }
        // a Crop picture's part that holds anything (its content's box, in the texture's px, 2 px of margin), as SetNow cuts it
        struct CropBox
        {
            public bool Cut, PastEdge; public int X, Y, W, H;
            public static CropBox Of(SvgScene scene, int pw, int ph)
            {
                var r = new CropBox();
                var cb = Box.Empty;
                if (!VectorRenderer.ContentBox(scene.Root.Children, ref cb)) return r;
                r.PastEdge = !cb.IsEmpty && (cb.X0 - 2 < 0 || cb.Y0 - 2 < 0 || cb.X1 + 2 > pw || cb.Y1 + 2 > ph);
                int x0 = cb.IsEmpty ? 0 : Mathf.Clamp(Mathf.FloorToInt((float)cb.X0) - 2, 0, pw), y0 = cb.IsEmpty ? 0 : Mathf.Clamp(Mathf.FloorToInt((float)cb.Y0) - 2, 0, ph);
                int x1 = cb.IsEmpty ? 1 : Mathf.Clamp(Mathf.CeilToInt((float)cb.X1) + 2, x0 + 1, pw), y1 = cb.IsEmpty ? 1 : Mathf.Clamp(Mathf.CeilToInt((float)cb.Y1) + 2, y0 + 1, ph);
                int cw = Mathf.Min(VectorRenderer.Bucket(x1 - x0, pw), 4096), ch = Mathf.Min(VectorRenderer.Bucket(y1 - y0, ph), 4096);
                if (x1 - x0 > cw || y1 - y0 > ch) r.PastEdge = true;   // (past the biggest texture: cut)
                if ((double)cw * ch < 0.5 * pw * ph) { r.Cut = true; r.X = x0; r.Y = y0; r.W = cw; r.H = ch; }
                return r;
            }
        }
        void ShowCrop(SvgScene scene, CropBox b, float w, float h, float margin)
        {
            int pw = Px(w, margin, PxPerDp), ph = Px(h, margin, PxPerDp);
            CropCut = b.PastEdge;
            if (!b.Cut) { _tiles = Tiles(scene.Root.Children, 0, 0, pw, ph); Quad(-margin, -margin, w + 2 * margin, h + 2 * margin); return; }
            _tiles = Tiles(scene.Root.Children, b.X, b.Y, b.W, b.H);
            float sx = (w + 2 * margin) / pw, sy = (h + 2 * margin) / ph;
            Quad(-margin + b.X * sx, -margin + b.Y * sy, b.W * sx, b.H * sy);
        }
        // a picture drawn elsewhere (Wait's slices): shown as SetNow would
        void Show(RenderTexture rt, string markup, float w, float h, float margin)
        {
            _markup = markup; _w = w; _h = h; _margin = margin; _straight = false; CropCut = false; _tiles = null;
            if (_rt != null) { _rt.Release(); Kill(_rt); }
            _rt = rt; _direct = false; _tex = rt; _lastDraw = Time.frameCount;
            Quad(-margin, -margin, w + 2 * margin, h + 2 * margin);
        }

        void SetNow(string markup, float w, float h, float margin, SvgNode readyRoot = null, SvgScene readyScene = null)
        {
            if (markup == _markup && w == _w && h == _h && _rt != null) return;
            long perf = SquishSquad.App.PerfLog.Mark();
            _markup = markup; _w = w; _h = h; _margin = margin; _straight = false; CropCut = false; _tiles = null;
            int pw = Px(w, margin, PxPerDp), ph = Px(h, margin, PxPerDp);
            bool crop = Crop && !Mipmapped && markup != null && SquishSquad.App.PerfLab.Crop;
            string keepKey = null;
            if (KeepOnDevice && !crop && !Mipmapped && markup != null)
            {
                keepKey = SquishSquad.App.BakedCache.Key(markup, pw, ph, "piece|" + margin);
                var kept = SquishSquad.App.BakedCache.Load(keepKey, pw, ph, name);
                if (kept != null)
                {
                    if (_rt != null) { _rt.Release(); Kill(_rt); }
                    _rt = kept; _direct = false; _tex = _rt; _lastDraw = Time.frameCount;
                    Quad(-margin, -margin, w + 2 * margin, h + 2 * margin);
                    if (perf != 0) SquishSquad.App.PerfLog.Add("picture kept", perf, name, markup.Length);
                    return;
                }
            }
            // (2026-11-30) a picture drawn again frame after frame (a yard game's changing run, a moving bar) is drawn straight
            // into a multisampled target in tile memory, once it has been drawn a few times in a row: the ordinary way draws
            // into a scratch target, resolves it and copies it into the picture's own, two more passes over its area.
            int frameNow = Time.frameCount;
            _runDraws = frameNow - _lastDraw <= 3 ? _runDraws + 1 : 0;
            _lastDraw = frameNow;
            bool direct = _runDraws >= 4 && !Mipmapped && markup != null && keepKey == null
                && (SquishSquad.App.PerfLab.DirectMax <= 0 || (double)pw * ph <= SquishSquad.App.PerfLab.DirectMax * 1e6);
            if (!crop && !direct && (_rt == null || _rt.width != pw || _rt.height != ph || _direct))
            {
                if (_rt != null) { _rt.Release(); Kill(_rt); }
                _rt = VectorRenderer.Plain(pw, ph, name, Mipmapped); _direct = false;   // (drawn with 4x MSAA, kept resolved: RenderBaked)
            }
            if (markup == null)
            {
                // nothing to draw yet (the result card's "trio edge" until its shine rises): a clear texture
                var was = RenderTexture.active;
                RenderTexture.active = _rt;
                GL.Clear(true, true, Color.clear);
                RenderTexture.active = was;
                _tex = _rt;
                Quad(-margin, -margin, w + 2 * margin, h + 2 * margin);
                return;
            }
            var root = readyScene != null ? readyRoot : SvgMarkup.Parse(markup);
            // (2026-12-04) a picture drawn again frame after frame (a moving bar, a game's piece) makes its scene in its own
            // pool, taken back once it's drawn below (Vec2Pool: a scene's objects made again in place, not new each frame)
            // (lent only while the scene is made: what runs while it's drawn, a picture's image loading, makes its own as before)
            var pool = readyScene == null && _runDraws >= 2 && SquishSquad.App.PerfLab.PicPool ? (_scenePool ??= new Vec2Pool()) : null;
            SvgScene scene;
            if (readyScene != null) scene = readyScene;
            else if (pool != null) { using (Vec2Pool.Lend(pool)) scene = SvgScene.Compile(root, w * PxPerDp, h * PxPerDp, Outer(root, margin, PxPerDp), Size); }
            else { using (Vec2Pool.Lend(null)) scene = SvgScene.Compile(root, w * PxPerDp, h * PxPerDp, Outer(root, margin, PxPerDp), Size); }
            try { SetNowDraw(markup, w, h, margin, root, scene, pw, ph, crop, keepKey, direct, perf); }
            finally { pool?.Recycle(); }
        }
        Vec2Pool _scenePool;

        void SetNowDraw(string markup, float w, float h, float margin, SvgNode root, SvgScene scene, int pw, int ph, bool crop, string keepKey, bool direct, long perf)
        {
            if (direct && !VectorRenderer.CanDirect(scene)) direct = false;
            var renderer = Renderer();
            _hrefs.Clear(); Hrefs(root, _hrefs);
            foreach (var href in _hrefs) { var t = Picture(href); if (t != null) renderer.Images[href] = (t, Vector2.one); }
            _hrefs.Clear();
            if (crop)
            {
                // the content's box (its shapes, filters' regions) in the texture's px, 2 px of margin
                var cb = Box.Empty;
                if (VectorRenderer.ContentBox(scene.Root.Children, ref cb))
                {
                    CropCut = !cb.IsEmpty && (cb.X0 - 2 < 0 || cb.Y0 - 2 < 0 || cb.X1 + 2 > pw || cb.Y1 + 2 > ph);
                    int x0 = cb.IsEmpty ? 0 : Mathf.Clamp(Mathf.FloorToInt((float)cb.X0) - 2, 0, pw), y0 = cb.IsEmpty ? 0 : Mathf.Clamp(Mathf.FloorToInt((float)cb.Y0) - 2, 0, ph);
                    int x1 = cb.IsEmpty ? 1 : Mathf.Clamp(Mathf.CeilToInt((float)cb.X1) + 2, x0 + 1, pw), y1 = cb.IsEmpty ? 1 : Mathf.Clamp(Mathf.CeilToInt((float)cb.Y1) + 2, y0 + 1, ph);
                    int cw = Mathf.Min(VectorRenderer.Bucket(x1 - x0, pw), 4096), ch = Mathf.Min(VectorRenderer.Bucket(y1 - y0, ph), 4096);
                    if (x1 - x0 > cw || y1 - y0 > ch) CropCut = true;   // (past the biggest texture: cut)
                    if ((double)cw * ch < 0.5 * pw * ph)
                    {
                        Target(cw, ch, direct);
                        if (_direct) renderer.Render(scene, _rt, x0, y0); else renderer.RenderBaked(scene, _rt, 4, x0, y0);
                        _tex = _rt;
                        _tiles = Tiles(scene.Root.Children, x0, y0, cw, ch);
                        // (the whole texture's dp per px, as the uncropped quad maps it)
                        float sx = (w + 2 * margin) / pw, sy = (h + 2 * margin) / ph;
                        Quad(-margin + x0 * sx, -margin + y0 * sy, cw * sx, ch * sy);
                        if (perf != 0) SquishSquad.App.PerfLog.Add("picture redraw", perf, name, markup.Length);   // (`name` makes a string: only for the log)
                        return;
                    }
                }
            }
            Target(pw, ph, direct);
            if (_direct) renderer.Render(scene, _rt); else renderer.RenderBaked(scene, _rt);
            _tex = _rt;
            if (keepKey != null) SquishSquad.App.BakedCache.Save(keepKey, _rt);
            if (crop) _tiles = Tiles(scene.Root.Children, 0, 0, pw, ph);
            Quad(-margin, -margin, w + 2 * margin, h + 2 * margin);
            if (perf != 0) SquishSquad.App.PerfLog.Add("picture redraw", perf, name, markup?.Length ?? 0);
        }

        int _runDraws, _lastDraw = -100;
        bool _direct;
        void Target(int w, int h, bool direct)
        {
            if (_rt != null && _rt.width == w && _rt.height == h && _direct == direct) return;
            if (_rt != null) { _rt.Release(); Kill(_rt); }
            _rt = direct ? VectorRenderer.Direct(w, h, name) : VectorRenderer.Plain(w, h, name, Mipmapped);
            _direct = direct;
        }

        // (2026-11-29) One renderer draws every piece's picture: a picture is drawn there and then, on the main thread
        // (RenderBaked: its commands sent before it returns), so nothing of one draw is left for the next but caches.
        // Each piece had its own for its life before (its lists, ~380 KB at first, 13 materials, two meshes, a ramp
        // texture), most of them drawn once. What was a piece's own: the pictures its markup names (Images: given anew
        // for each draw, from the shared Picture cache, as the piece's own found them) and its noise textures (kept
        // with the piece, NoiseStore, freed when it goes, as its renderer's were).
        static VectorRenderer _shared;
        VectorRenderer Renderer()
        {
            if (_shared == null || !_shared.Alive) _shared = new VectorRenderer();
            _shared.Images.Clear();
            _shared.NoiseStore = _noise ??= new System.Collections.Generic.Dictionary<string, Texture>();
            return _shared;
        }

        static bool HasViewBox(SvgNode root)
        {
            foreach (var c in root.Children) if (c.Tag == "svg") return !string.IsNullOrWhiteSpace(c["viewBox"]);
            return false;
        }

        /// <summary>Shows a picture (straight alpha) filling the box w x h dp.</summary>
        public void SetPicture(Texture tex, float w, float h)
        {
            _wait?.Drop(); _wait = null;
            _markup = null; _w = w; _h = h; _margin = 0; _straight = true; _tex = tex; _tiles = null;
            Quad(0, 0, w, h);
        }

        float _qx, _qy, _qw, _qh;   // the quad, piece-local dp
        readonly Vector3[] _verts = new Vector3[4];

        // ---- (2026-11-29) a Crop picture drawn as its tiles that hold anything (Slide & Splash: runs of 100-260 tufts,
        // flowers and stones spread over the whole frame, each run a frame-sized, mostly see-through picture, ~8 screens
        // of blending a frame on the A15). The tiles are the texture's 64 px squares that a shape's box (2 px round it),
        // a filtered layer's region or a masked / clipped layer's children's boxes reach: outside them the picture is clear,
        // so leaving them out draws the same. Most of it covered (70 %): the one quad, as before. ----
        List<Vector4> _tiles;                                   // (u0, v0, u1, v1) of the texture, v down; null: all of it
        int _meshTiles = -1;                                    // the tiles the mesh was laid out for (-1: the one quad)
        readonly List<Vector3> _tverts = new List<Vector3>();
        const int Tile = 64;

        static List<Vector4> Tiles(List<RenderNode> nodes, int ox, int oy, int tw, int th)
        {
            if (!SquishSquad.App.PerfLab.Tiles) return null;
            int nx = (tw + Tile - 1) / Tile, ny = (th + Tile - 1) / Tile;
            if (nx * ny < 6) return null;
            var on = new bool[nx * ny];
            bool all = false;
            void Mark(Box b)
            {
                if (b.IsEmpty) return;
                int tx0 = Mathf.Max(0, (int)System.Math.Floor((b.X0 - 2 - ox) / Tile)), ty0 = Mathf.Max(0, (int)System.Math.Floor((b.Y0 - 2 - oy) / Tile));
                int tx1 = Mathf.Min(nx - 1, (int)System.Math.Floor((b.X1 + 2 - ox) / Tile)), ty1 = Mathf.Min(ny - 1, (int)System.Math.Floor((b.Y1 + 2 - oy) / Tile));
                for (int y = ty0; y <= ty1; y++) for (int x = tx0; x <= tx1; x++) on[y * nx + x] = true;
            }
            var one = new List<RenderNode>(1);
            void Walk(List<RenderNode> ns)
            {
                foreach (var n in ns)
                {
                    if (all) return;
                    if (n is FillNode f) Mark(f.Shape.Bounds);
                    else if (n is LayerNode l)
                    {
                        if (l.Filter != null)
                        {
                            var b = Box.Empty; one.Clear(); one.Add(l);
                            if (!VectorRenderer.ContentBox(one, ref b)) { all = true; return; }   // (a filter with no region: maybe all of it)
                            Mark(b);
                        }
                        else Walk(l.Children);   // (a mask or a clip only takes away from its children)
                    }
                }
            }
            Walk(nodes);
            if (all) return null;
            int count = 0; foreach (var b in on) if (b) count++;
            if (count > 0.7 * nx * ny) return null;
            var o = new List<Vector4>();
            for (int y = 0; y < ny; y++)
                for (int x = 0; x < nx; x++)
                {
                    if (!on[y * nx + x]) continue;
                    int x1 = x; while (x1 + 1 < nx && on[y * nx + x1 + 1]) x1++;
                    o.Add(new Vector4(x * Tile / (float)tw, y * Tile / (float)th, Mathf.Min((x1 + 1) * Tile, tw) / (float)tw, Mathf.Min((y + 1) * Tile, th) / (float)th));
                    x = x1;
                }
            return o;
        }

        void Quad(float x, float y, float w, float h)
        {
            _qx = x; _qy = y; _qw = w; _qh = h;
            var mesh = _mf.sharedMesh;
            int want = _tiles == null ? -1 : _tiles.Count;
            if (mesh == null)
            {
                mesh = new Mesh { name = name, hideFlags = HideFlags.HideAndDontSave };
                mesh.MarkDynamic();
                _mf.sharedMesh = mesh;
                _meshTiles = -2;
            }
            if (_meshTiles != want || want >= 0)
            {
                mesh.Clear();
                if (_tiles == null)
                {
                    mesh.SetVertices(_verts);
                    mesh.SetUVs(0, new[] { new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0), new Vector2(0, 0) });
                    mesh.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0);
                }
                else
                {
                    int n = _tiles.Count;
                    _tverts.Clear(); var uv = new List<Vector2>(n * 4); var tri = new List<int>(n * 6);
                    for (int i = 0; i < n; i++)
                    {
                        var t = _tiles[i];
                        for (int c = 0; c < 4; c++) _tverts.Add(Vector3.zero);
                        uv.Add(new Vector2(t.x, 1 - t.y)); uv.Add(new Vector2(t.z, 1 - t.y)); uv.Add(new Vector2(t.z, 1 - t.w)); uv.Add(new Vector2(t.x, 1 - t.w));
                        int b = i * 4; tri.Add(b); tri.Add(b + 1); tri.Add(b + 2); tri.Add(b); tri.Add(b + 2); tri.Add(b + 3);
                    }
                    mesh.SetVertices(_tverts); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0);
                }
                _meshTiles = want;
                _aDone = false;   // (the vertices are placed anew)
            }
            Apply();
        }

        void LateUpdate() => Apply();

        // (PerfLab applycache=1, off by default: a piece applied once was never drawn on the A15, 2026-11-28) what the last
        // Apply sent: the same again sends nothing (2026-11-27: every piece was applied twice a frame, its
        // owner's and its own LateUpdate, moved or not: a mesh upload and a material block each time)
        // (2026-11-29, with the cache off as shipped) still sent once a frame, as the A15 needs, but:
        //   - the same values again in the same frame (the owner's Apply, then this LateUpdate's) send nothing;
        //   - a hidden piece (Visible false) or one at opacity 0 sends nothing: it isn't drawn (made visible again, or
        //     its opacity back above 0, it sends all of it on its next Apply)
        Affine _aM; float _aO = -1, _aLeft = -1, _aK, _aqx, _aqy, _aqw, _aqh, _aClipR = -1; Vector4 _aClip; Texture _aTex; bool _aStraight, _aDone;
        int _aFrame = -1;

        /// <summary>Puts the quad where Transform says (every frame; CI screenshots call it directly). Its four corners
        /// are moved, so any 2D transform works, skews included (a squash around a wiggle).</summary>
        public void Apply()
        {
            var mesh = _mf != null ? _mf.sharedMesh : null;
            if (mesh == null) return;
            if (!_mr.enabled) return;
            if (Opacity <= 0) { _mr.forceRenderingOff = true; _aDone = false; return; }
            var m = Transform;
            float k = PxPerDp;
            int frame = Time.frameCount;
            transform.localPosition = Vector3.zero; transform.localRotation = Quaternion.identity; transform.localScale = Vector3.one;
            if (_aDone && (SquishSquad.App.PerfLab.ApplyCache || frame == _aFrame) && m.A == _aM.A && m.B == _aM.B && m.C == _aM.C && m.D == _aM.D && m.E == _aM.E && m.F == _aM.F && Opacity == _aO && k == _aK
                && _tex == _aTex && _straight == _aStraight && _qx == _aqx && _qy == _aqy && _qw == _aqw && _qh == _aqh && ClipRadius == _aClipR && ClipRect == _aClip && (Sweep == null ? -1 : Sweep.Left) == _aLeft) return;
            _aDone = true; _aFrame = frame; _aM = m; _aO = Opacity; _aK = k; _aTex = _tex; _aStraight = _straight; _aqx = _qx; _aqy = _qy; _aqw = _qw; _aqh = _qh; _aClipR = ClipRadius; _aClip = ClipRect; _aLeft = Sweep == null ? -1 : Sweep.Left;
            Vector3 Map(float x, float y) => new Vector3((float)(m.A * x + m.C * y + m.E) * k, -(float)(m.B * x + m.D * y + m.F) * k, 0);
            if (_tiles == null)
            {
                _verts[0] = Map(_qx, _qy); _verts[1] = Map(_qx + _qw, _qy); _verts[2] = Map(_qx + _qw, _qy + _qh); _verts[3] = Map(_qx, _qy + _qh);
                mesh.SetVertices(_verts);
            }
            else
            {
                for (int i = 0; i < _tiles.Count; i++)
                {
                    var t = _tiles[i];
                    float ax = _qx + t.x * _qw, bx = _qx + t.z * _qw, ay = _qy + t.y * _qh, by = _qy + t.w * _qh;
                    _tverts[i * 4] = Map(ax, ay); _tverts[i * 4 + 1] = Map(bx, ay); _tverts[i * 4 + 2] = Map(bx, by); _tverts[i * 4 + 3] = Map(ax, by);
                }
                mesh.SetVertices(_tverts);
            }
            mesh.RecalculateBounds();
            _props.SetTexture("_MainTex", _tex != null ? _tex : Texture2D.blackTexture);
            _props.SetFloat("_Opacity", Mathf.Clamp01(Opacity));
            _props.SetFloat("_Straight", _straight ? 1 : 0);
            bool clipped = ClipRadius >= 0;
            if (clipped && _showClip == null) { _showClip = new Material(_show) { hideFlags = HideFlags.HideAndDontSave }; _showClip.EnableKeyword("SHOW_CLIP"); }
            var mat = clipped ? _showClip : Sweep != null ? SweepMat() : _show;
            if (_matNow != mat) { _matNow = mat; _mr.sharedMaterial = mat; }
            if (mat == _showSweep && Sweep != null)
            {
                if (_sweepCss != Sweep.Back) { _sweepCss = Sweep.Back; ColorUtility.TryParseHtmlString(_sweepCss, out _sweepBack); }
                _props.SetVector("_SwQuad", new Vector4(_qx, _qy, _qw, _qh));
                _props.SetVector("_SwPill", new Vector4(Sweep.X, Sweep.Y, Sweep.Straight, Sweep.Radius));
                // (how far round it's still white, half the stroke, the screen's px in one of its dp: the end's edge is a pixel)
                _props.SetVector("_SwEnd", new Vector4(Sweep.Reach, Sweep.Half, k * Mathf.Sqrt(Mathf.Abs((float)(m.A * m.D - m.B * m.C))), 0));
                _props.SetVector("_SwBack", _sweepBack);   // (a vector, not a colour: as it is, in the texture's own space)
            }
            if (clipped) { _props.SetFloat("_ClipR", ClipRadius); _props.SetVector("_Clip", ClipRect); }
            _mr.SetPropertyBlock(_props);
            _mr.forceRenderingOff = Opacity <= 0;
        }

        (int w, int h)? Size(string href)
        {
            var t = Picture(href);
            return t == null ? ((int, int)?)null : (t.width, t.height);
        }

        static readonly System.Collections.Generic.Dictionary<string, Texture2D> Pictures = new System.Collections.Generic.Dictionary<string, Texture2D>();

        /// <summary>Lets a Resources picture an &lt;image&gt; named go (2026-12-16: a new twist's screenshot, shown once ever,
        /// freed as its card closes: Ui/Cards/TwistShotCard). A piece already drawn keeps its own texture; one drawn
        /// again loads it again.</summary>
        public static void ForgetPicture(string href)
        {
            if (href == null || !Pictures.TryGetValue(href, out var t)) return;
            Pictures.Remove(href);
            if (t != null) Resources.UnloadAsset(t);
        }

        static Texture2D Picture(string href)
        {
            // (2026-11-29) a data: picture is kept by a hash of its text, not the text: the base64 (twice the bytes, as
            // UTF-16) of every letter ever drawn was kept for the session as its key, besides the decoded texture
            bool data = href.StartsWith("data:", System.StringComparison.Ordinal);
            string key = data ? DataKey(href) : href;
            if (Pictures.TryGetValue(key, out var t))
            {
                // (a picture destroyed since, a screen's own freed: loaded again; a missing one stays missing, null)
                if (ReferenceEquals(t, null) || t != null) return t;
                Pictures.Remove(key);
            }
            t = data ? DataPicture(href) : LoadPicture(href);
            Pictures[key] = t;
            return t;
        }

        // the text's length and a 64-bit FNV-1a hash of it (two different letters with the same key: ~1 in 10^13 for a
        // few thousand of them)
        static string DataKey(string href)
        {
            ulong h = 14695981039346656037UL;
            for (int i = 0; i < href.Length; i++) { h ^= href[i]; h *= 1099511628211UL; }
            return "data#" + href.Length + "#" + h.ToString("x16");
        }

        /// <summary>An &lt;image&gt; whose href is the picture itself (data:image/png;base64,...): the exported pieces
        /// write their text that way, one small picture a letter (tools/unity/house/export-*.mjs: the house's drawer
        /// RENOVATE / CATALOG, the map button's room name, Renovate's labels, the Catalog's headings). Resources.Load
        /// was asked for them and found nothing, so every such text was blank (2026-11-27).</summary>
        static Texture2D DataPicture(string href)
        {
            int comma = href.IndexOf(',');
            if (comma < 0 || href.LastIndexOf(";base64", comma, System.StringComparison.Ordinal) < 0) return null;
            byte[] bytes;
            try { bytes = System.Convert.FromBase64String(href.Substring(comma + 1)); }
            catch (System.FormatException) { return null; }
            var t = new Texture2D(2, 2, TextureFormat.RGBA32, false) { name = "data picture", wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            if (t.LoadImage(bytes, true)) return t;
            Kill(t);
            return null;
        }

        // (2026-11-29: into a list, not an iterator a node: one object per node of the markup, each draw)
        static readonly System.Collections.Generic.List<string> _hrefs = new System.Collections.Generic.List<string>();
        static void Hrefs(SvgNode n, System.Collections.Generic.List<string> into)
        {
            if (n.Tag == "image") { var h = n["href"] ?? n["xlink:href"]; if (h != null) into.Add(h); }
            foreach (var c in n.Children) Hrefs(c, into);
        }

        void OnDestroy()
        {
            if (_noise != null) { foreach (var t in _noise.Values) Kill(t); _noise.Clear(); }
            if (_rt != null) { _rt.Release(); Kill(_rt); }
            if (_mf != null) Kill(_mf.sharedMesh);
        }

        static void Kill(UnityEngine.Object o) { if (o == null) return; if (Application.isPlaying) Destroy(o); else DestroyImmediate(o); }
    }
}
