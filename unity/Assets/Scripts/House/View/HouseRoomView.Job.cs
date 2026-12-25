// A room drawn over several frames (2026-11-30). Drawing one is 35-250 ms of the A15's main thread each time anything in
// it changes (a friend sits down, a lamp goes on) and 150-1400 ms when it's entered: its values, its markup, its layers
// composed, parsed, compiled, drawn. Here the first three are a thread's (one, its own), the layers' scenes the scene
// workers' (Vector/SceneWorkers), and the main thread draws a few layers a frame (a big one a few tiles a frame: BakeJob, or
// read from its file and uploaded in strips: BakedCache), then puts the whole room up at once (Swap), as before.
//   Begin(width)  ->  each frame Step()  ->  Ready: Put() (HouseScreen: in the room at once, entering one when the squad
//   is there too). While Busy (the values being read: one or two frames) nothing may change the save, the squad's
//   simulation or the house's drawing caches: HouseScreen lets them stand.
using System;
using System.Collections.Generic;
using System.Threading;
using SquishSquad.App;
using SquishSquad.Vector;
using SquishSquad.Vector.Gpu;
using UnityEngine;

namespace SquishSquad.House.View
{
    public sealed partial class HouseRoomView
    {
        // ---- the thread ----
        static readonly Queue<Action> _work = new Queue<Action>();
        static readonly SemaphoreSlim _workGo = new SemaphoreSlim(0);
        static Thread _worker;
        internal static void Work(Action a)
        {
            lock (_work) _work.Enqueue(a);
            if (_worker == null)
            {
                _worker = new Thread(() =>
                {
                    SquishSquad.Creatures.Js.RigThread.Aside = true;   // (its drawings by the rig's realm: long calls, the frames go on)
                    try { Cores.Nice(PerfLab.HouseNice); } catch (Exception) { }
                    while (true)
                    {
                        _workGo.Wait();
                        Action next; lock (_work) next = _work.Dequeue();
                        try { next(); } catch (Exception) { }
                    }
                }, 8 << 20) { IsBackground = true, Name = "house room" };
                _worker.Start();
            }
            _workGo.Release();
        }

        // ---- a drawing of the room ----
        sealed class Job
        {
            public RoomModel Model; public HouseTemplate Tpl; public string Room; public float K; public double[] View;
            public JObj Vals; public double RoomK = 1; public Dictionary<string, bool> Fronts = new Dictionary<string, bool>(); List<Dom> _dom;
            public RoomLayers L; public List<LayerDraw> Draws;
            public volatile int State;   // 0 the room's values, 1 composing, 2 pictures wanted, 3 its layers to draw, 4 nothing to draw
            public volatile bool Dropped;
            public readonly HashSet<string> Want = new HashSet<string>();
            public Exception Error; public int At;

            public void Values()
            {
                Vals = Model.Build(Room);
                if (Vals == null) return;
                RoomK = Vals["camK"] is double ck ? ck : 1;
                foreach (var o in Vals.Arr("items") ?? new List<object>()) if (o is JObj f && f.Str("id") != null) Fronts[f.Str("id")] = HouseJson.Truthy(f["hasFront"]);
                Vals["camK"] = 1.0;   // (the camera is the quad's: SetCamera)
                _dom = Tpl.Render(Vals);
            }
            public void Compose(Func<string, string> svg, Func<string, string> png, RoomLayers.Cache cache)
            {
                // (Split takes the nodes apart and puts them back: it may run again)
                L = RoomLayers.Split(_dom, View, () => new RoomCompose { PicSvg = svg, PicPng = png }, cache);
                if (Want.Count > 0) return;
                string at = "|" + K.ToString("R", System.Globalization.CultureInfo.InvariantCulture) + "|";
                Draws = new List<LayerDraw> { new LayerDraw(at + L.BaseKey, L.Base, View, K) };
                foreach (var p in L.Pieces) Draws.Add(new LayerDraw(at + p.Key, p.Svg, p.Region, K));
                if (L.Night != null)
                {
                    // (2026-11-29) a night of one colour (every room's but one with a nightstand, whose light is a gradient): the
                    // same rect drawn 4 x 4, not a whole-frame 4x target and a ~10 MB texture for one colour; its fill and opacity
                    // as written, so the renderer makes the same colour, and the quad stretches it over the frame as before
                    var solid = NightSolid.Match(L.Night);
                    if (solid.Success) Draws.Add(new LayerDraw("night|" + solid.Groups[1].Value, "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 4 4\"><g transform=\"translate(0 0)\"><rect x=\"0\" y=\"0\" width=\"4\" height=\"4\" " + solid.Groups[1].Value + "/></g></svg>", new double[] { 0, 0, 4, 4 }, 1));
                    else Draws.Add(new LayerDraw(at + L.NightKey, L.Night, new double[] { 0, 0, 852, 393 }, K));
                }
                foreach (var d in Draws) if (d.Key.EndsWith("|")) d.Key += d.Svg;   // (composed without a cache: by its markup)
            }
        }

        Job _job;
        readonly RoomLayers.Cache _composed = new RoomLayers.Cache();
        /// <summary>A drawing is on its way (Begin, till Put).</summary>
        public bool Drawing => _job != null;
        /// <summary>Its values are being read on another thread: the save, the simulation and the drawing caches must stand.</summary>
        public bool Busy => _job != null && _job.State == 0;
        /// <summary>Every layer of it is drawn: Put shows it.</summary>
        public bool Ready => _job != null && (_job.State == 4 || (_job.State == 3 && _job.At >= _job.Draws.Count));

        Job NewJob(float width)
        {
            _tpl ??= new HouseTemplate(Res("room-template"));
            var model = new RoomModel(Save);
            if (Sim != null) { model.StateOf = Sim.RStOf; model.VarOf = Sim.VarOf; model.EditOn = Sim.Edit; model.ESel = Sim.ESel; model.Season = Sim.SeasonNow(); }
            return new Job { Model = model, Tpl = _tpl, Room = Save.Cur, K = width / 852f, View = View };
        }

        void DropJob()
        {
            if (_job == null) return;
            _job.Dropped = true;
            if (_job.State == 3) foreach (var d in _job.Draws) Drop(d);
            _job = null;
        }

        /// <summary>Starts drawing the room as it stands (one on its way is dropped).</summary>
        public void Begin(float width)
        {
            DropJob();
            var j = _job = NewJob(width);
            Work(() =>
            {
                if (j.Dropped) return;
                long t0 = PerfLog.Mark();
                try { j.Values(); } catch (Exception e) { j.Error = e; j.Vals = null; }
                PerfLog.Add("house: room values (its thread)", t0);
                if (j.Vals == null) { j.State = 4; return; }
                _composed.Begin();
                ComposeOn(j);
            });
        }
        // (the thread)
        void ComposeOn(Job j)
        {
            if (j.Dropped) { j.State = 4; return; }
            long t0 = PerfLog.Mark();
            j.State = 1;
            try
            {
                bool missing = false;
                _composed.Keep = () => { bool m = missing; missing = false; return !m; };
                j.Compose(n => { if (HouseDraw.Pics.TryGetValue(n, out var rt)) return rt; lock (_picText) { if (_picText.TryGetValue(n, out var t)) return t; } missing = true; j.Want.Add(n); return null; },
                    n => { lock (_picText) return _picPng.Contains(n) ? n : null; }, _composed);
                if (j.Want.Count == 0) { foreach (var d in j.Draws) d.Prepare(); j.State = 3; } else j.State = 2;
            }
            catch (Exception e) { j.Error = e; j.State = 4; }
            PerfLog.Add("house: room layers (its thread)", t0);
        }

        // the pictures' text (Resources/House/pics), read on the main thread as a drawing wants them, kept while the room
        // stands: by name; null: a PNG's (or no) picture
        static readonly Dictionary<string, string> _picText = new Dictionary<string, string>();
        static readonly HashSet<string> _picPng = new HashSet<string>();
        static long _picChars;
        static string PicNow(string n)
        {
            if (HouseDraw.Pics.TryGetValue(n, out var rt)) return rt;
            lock (_picText) if (_picText.TryGetValue(n, out var t)) return t;
            return LoadPic(n);
        }
        static string PngNow(string n) { lock (_picText) return _picPng.Contains(n) ? n : null; }
        static string LoadPic(string n)
        {
            var s = Res("pics/" + n);
            bool png = s == null && Resources.Load<Texture2D>("House/pics/" + n) != null;
            lock (_picText)
            {
                if (_picChars > 3000000) { _picText.Clear(); _picChars = 0; }
                _picText[n] = s; if (png) _picPng.Add(n);
                if (s != null) _picChars += s.Length;
            }
            return s;
        }

        /// <summary>The drawing's work for this frame (the main thread's share).</summary>
        public void Step()
        {
            StepDisco();
            var j = _job;
            if (j == null) return;
            if (j.Error != null) { Debug.LogWarning("[House] room " + j.Room + ": " + j.Error); j.Error = null; }
            if (j.State == 2)
            {
                long t0 = System.Diagnostics.Stopwatch.GetTimestamp(), p0 = PerfLog.Mark();
                var got = new List<string>();
                foreach (var n in j.Want) { LoadPic(n); got.Add(n); if (Since(t0) > 4) break; }
                foreach (var n in got) j.Want.Remove(n);
                PerfLog.Add("house: room pictures", p0);
                if (j.Want.Count == 0) { j.State = 1; Work(() => { _composed.Again(); ComposeOn(j); }); }
                return;
            }
            if (j.State != 3) return;
            StepLayers(j.Draws, ref j.At);
        }
        static double Since(long t0) => (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;

        /// <summary>Shows the drawing (Ready).</summary>
        public void Put()
        {
            var j = _job; if (j == null) return;
            _job = null;
            long t0 = PerfLog.Mark();
            if (j.State == 4) { if (j.Vals == null) { Clear(); Notes.Clear(); Notes.AddRange(j.Model.Missing); } return; }
            Swap(j);
            PerfLog.Add("house: room put up", t0, j.Room, 0);
        }

        // ---- a layer's texture, made over some frames ----
        sealed class LayerDraw
        {
            public string Key; public readonly string Svg; public readonly double[] Region; public readonly float K;
            public RenderTexture Tx;
            public int W, H; bool _big; string _file;
            public volatile int St;   // 0 to begin, 1 its file being read, 2 a worker has it, 3 wants its pictures, 4 its scene is ready, 5 its tiles, 6 its patterns' textures to draw, 9 failed
            public BakedCache.Loading Load;
            public SvgNode Root; public SvgScene Scene; public BakePlan Plan; public BakeJob Bake; public RenderTexture Into;
            public List<PatternTex.Tile> Tex; public int TexAt; public RenderTexture TexInto; public BakeJob TexBake; public Dictionary<string, Texture> TexNoise;
            public List<string> Hrefs; public int HrefAt;
            public Dictionary<string, Texture> Images; public List<string> Loaded; public List<string> Premultiplied; public Dictionary<string, (int, int)> Sizes; public Dictionary<string, Texture> Noise;
            List<string> _flats;
            public LayerDraw(string key, string svg, double[] region, float k) { Key = key; Svg = svg; Region = region; K = k; }
            public bool Big => _big;
            public string FileKey => _file;
            public List<string> Flats => _flats;
            /// <summary>(Any thread) what's worked out ahead: its size, its file's key.</summary>
            public void Prepare()
            {
                Blank = Nothing(Svg);
                if (Blank) { W = H = 4; return; }
                W = Mathf.CeilToInt((float)Region[2] * K); H = Mathf.CeilToInt((float)Region[3] * K);
                _big = (long)W * H >= 512 * 512;
            }
            /// <summary>(round 6, 2026-12-19) Nothing in it but empty groups: a piece with no picture of its own. Its box is the whole
            /// view, so it was a 2758 x 1275 clear texture (14 MB), kept as a file too and blended over the room every frame.</summary>
            public bool Blank;
            static bool Nothing(string svg)
            {
                if (!PerfLab.BlankSkip || svg.Length > 2000) return false;
                for (int i = svg.IndexOf('<', 1); i >= 0; i = svg.IndexOf('<', i + 1))
                {
                    char c = i + 1 < svg.Length ? svg[i + 1] : ' ', d = i + 2 < svg.Length ? svg[i + 2] : ' ';
                    if (c != '/' && !(c == 'g' && (d == ' ' || d == '>' || d == '/'))) return false;
                }
                return true;
            }
            public void FileKeyNow(int msaa) { _file = BakedCache.Key(Svg, W, H, "house|" + string.Join(",", Region) + "|" + K.ToString("R") + "|" + msaa + "|" + Patterns); }
            /// <summary>(A worker) its markup parsed; with no pattern, picture or repeated part in it, compiled too.</summary>
            public void Parse()
            {
                try
                {
                    Root = SvgMarkup.Parse(Svg);
                    if (Simple(Root)) { Compile(null); return; }
                    Hrefs = new List<string>(); HouseRoomView.Hrefs(Root, Hrefs);
                    St = 3;
                }
                catch (Exception) { St = 9; }
            }
            static bool Simple(SvgNode n)
            {
                if (n.Tag == "pattern" || n.Tag == "image" || n.Tag == "use") return false;
                foreach (var c in n.Children) if (!Simple(c)) return false;
                return true;
            }
            public void Compile(PatternTex patterns)
            {
                try
                {
                    (int, int)? Size(string h) => Sizes != null && Sizes.TryGetValue(h, out var z) ? z : ((int, int)?)null;
                    if (patterns != null && Patterns)
                    {
                        // the patterns as textures (House/PatternTex.cs), what's left of them copied into their tiles (PatternExpand), a
                        // picture drawn by several <use>s (the Dance Room's curved wall art) drawn once as a texture (PatternTex)
                        Tex = patterns.Plan(Root, K, h => h.StartsWith("flat:", StringComparison.Ordinal) ? null : Size(h), PerfLab.UseTex);
                        Sizes ??= new Dictionary<string, (int, int)>();
                        foreach (var t in Tex) Sizes[t.Key] = (t.W, t.H);
                    }
                    PatternExpand.Expand(Root);
                    Scene = SvgScene.Compile(Root, (float)Region[2] * K, (float)Region[3] * K, Affine.Identity, Size);
                    Plan = BakePlan.Of(Scene, W, H);
                    St = Tex != null && Tex.Count > 0 ? 6 : 4;
                }
                catch (Exception) { St = 9; }
            }
        }

        // whether the layer's texture is there already (the last drawing's, the same layer)
        bool Have(LayerDraw d)
        {
            if (d.Tx != null) return true;
            if (_texNow.TryGetValue(d.Key, out var t) && t != null) { d.Tx = t; return true; }
            return false;
        }
        // (Swap) the layer's texture is the room's now
        void Keep(LayerDraw d) { _texWas.Remove(d.Key); _texNow[d.Key] = d.Tx; }

        void Drop(LayerDraw d)
        {
            d.Bake?.Drop(); d.Load?.Drop();
            if (d.Into != null) { d.Into.Release(); Destroy(d.Into); d.Into = null; }
            if (d.TexInto != null) { d.TexInto.Release(); Destroy(d.TexInto); d.TexInto = null; }
            if (d.Tx != null && !(_texNow.TryGetValue(d.Key, out var t) && t == d.Tx)) { d.Tx.Release(); Destroy(d.Tx); }
            d.Tx = null;
            Free(d);
        }

        // the pictures layers are drawn from, by how many layers being drawn want them (freed with the last)
        readonly Dictionary<string, (Texture2D tex, int n)> _imgs = new Dictionary<string, (Texture2D, int)>();
        Texture2D TakeImage(string href)
        {
            if (_imgs.TryGetValue(href, out var e)) { _imgs[href] = (e.tex, e.n + 1); return e.tex; }
            var t = Resources.Load<Texture2D>("House/pics/" + href);
            _imgs[href] = (t, 1);
            return t;
        }
        void Free(LayerDraw d)
        {
            if (d.Loaded != null)
                foreach (var h in d.Loaded)
                    if (_imgs.TryGetValue(h, out var e))
                    {
                        if (e.n > 1) { _imgs[h] = (e.tex, e.n - 1); continue; }
                        _imgs.Remove(h);
                        if (e.tex != null) Resources.UnloadAsset(e.tex);
                    }
            d.Loaded = null; d.Images = null; d.Root = null; d.Scene = null; d.Plan = null; d.Tex = null;
            if (d.Noise != null) { foreach (var t in d.Noise.Values) if (t != null) Destroy(t); d.Noise = null; }
        }

        VectorRenderer _vr;
        VectorRenderer RoomRenderer(LayerDraw d)
        {
            if (_vr == null || !_vr.Alive) _vr = new VectorRenderer();
            _vr.Images.Clear(); _vr.Premultiplied.Clear();
            if (d.Images != null) foreach (var kv in d.Images) if (kv.Value != null) _vr.Images[kv.Key] = (kv.Value, Vector2.one);
            if (d.Premultiplied != null) foreach (var p in d.Premultiplied) _vr.Premultiplied.Add(p);
            _vr.NoiseStore = d.Noise ??= new Dictionary<string, Texture>();
            return _vr;
        }

        // the layers' next parts: what's ready, for a few ms and a slice's work
        void StepLayers(List<LayerDraw> ds, ref int at)
        {
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            double left = PerfLab.SliceWork; bool any = false, all = true;
            for (int i = at; i < ds.Count; i++)
            {
                var d = ds[i];
                if (d.Tx == null && Have(d)) { }
                if (d.Tx != null) { if (i == at) at++; continue; }
                all = false;
                double did = StepLayer(d, left, any);
                if (did > 0) { any = true; left -= did; }
                if (left <= 0 || Since(t0) > 5) return;
            }
            if (all) at = ds.Count;
        }

        // one layer's next part: the GPU work it was (0: none, it waits or was started)
        double StepLayer(LayerDraw d, double left, bool notFirst)
        {
            switch (d.St)
            {
                case 0:
                    if (d.W == 0) d.Prepare();
                    if (d.Big && PerfLab.Baked)
                    {
                        // (a big layer kept on the device from the first time it's drawn: the Dance Room's base was ~1.1 s of the
                        // A15's GPU each session, App/BakedCache; its markup names its pictures and patterns, all the app's files)
                        d.St = 2; int msaa = Msaa;
                        BakedCache.Init();
                        Work(() => { try { d.FileKeyNow(msaa); d.Load = BakedCache.Begin(d.FileKey, d.W, d.H); d.St = 1; } catch (Exception) { d.St = 9; } });
                        return 0;
                    }
                    d.St = 2;
                    SceneWorkers.Run(d.Parse);
                    return 0;
                case 1:
                    if (d.Load.None) { d.Load = null; d.St = 2; SceneWorkers.Run(d.Parse); return 0; }
                    if (!d.Load.Read) return 0;
                    if (d.Load.Step("house layer", notFirst ? 1 : 2)) { d.Tx = d.Load.Rt; d.Load = null; }
                    return PerfLab.SliceWork / 2;
                case 2: return 0;
                case 3:
                {
                    // its pictures loaded, a few a frame; then compiled
                    if (notFirst) return 0;
                    long p0 = PerfLog.Mark(), t0 = System.Diagnostics.Stopwatch.GetTimestamp();
                    if (d.Loaded == null) { d.Loaded = new List<string>(); d.Images = new Dictionary<string, Texture>(); d.Sizes = new Dictionary<string, (int, int)>(); d.Premultiplied = new List<string>(); }
                    while (d.HrefAt < d.Hrefs.Count)
                    {
                        var h = d.Hrefs[d.HrefAt];
                        if (!d.Images.ContainsKey(h))
                        {
                            // the dance room's 3D floor: its picture drawn by HouseFlat from the floor's tile (RoomCompose)
                            Texture t;
                            if (h.StartsWith("flat:", StringComparison.Ordinal)) { if (!FlatReady(h)) return 0; t = FlatPicture(h); }
                            else { t = TakeImage(h); d.Loaded.Add(h); }
                            d.Images[h] = t;
                            if (t != null) d.Sizes[h] = (t.width, t.height);
                        }
                        d.HrefAt++;
                        if (Since(t0) > 3) break;
                    }
                    PerfLog.Add("house: layer pictures", p0, "layer", d.Svg.Length);
                    if (d.HrefAt < d.Hrefs.Count) return PerfLab.SliceWork / 2;
                    d.St = 2;
                    var pat = _patterns;
                    SceneWorkers.Run(() => d.Compile(pat));
                    return PerfLab.SliceWork / 2;
                }
                case 6:
                {
                    // its patterns' textures, one after another, a big one a few tiles a frame
                    if (notFirst) return 0;
                    long p0 = PerfLog.Mark(), t0 = System.Diagnostics.Stopwatch.GetTimestamp();
                    double had = left;
                    while (d.TexAt < d.Tex.Count && left > 0 && Since(t0) < 4)
                    {
                        var t = d.Tex[d.TexAt];
                        var rt = _patterns.Take(t);
                        if (rt == null && t.Scene == null) { d.St = 9; return 0; }   // (there when planned, gone since)
                        if (rt == null)
                        {
                            if (d.TexInto == null) { d.TexInto = PatternTex.NewFor(t); d.TexNoise = new Dictionary<string, Texture>(); if (t.Plan.Tiles != null) d.TexBake = new BakeJob(t.Scene, t.Plan, d.TexInto); }
                            var vr = RoomRenderer(d); vr.NoiseStore = d.TexNoise;
                            if (d.TexBake != null) { bool end = d.TexBake.Step(vr, left); left = 0; if (!end) break; }
                            else { vr.RenderBaked(t.Scene, d.TexInto); left -= t.Plan.Work + 100000; }
                            rt = d.TexInto; d.TexInto = null; d.TexBake = null;
                            foreach (var x in d.TexNoise.Values) if (x != null) Destroy(x); d.TexNoise = null;
                            _patterns.Put(t, rt);
                        }
                        d.Images ??= new Dictionary<string, Texture>(); d.Premultiplied ??= new List<string>();
                        d.Images[t.Key] = rt;
                        if (t.Premul) d.Premultiplied.Add(t.Key);
                        d.TexAt++;
                    }
                    PerfLog.Add("house: layer patterns", p0, "layer", d.Svg.Length);
                    if (d.TexAt >= d.Tex.Count) d.St = 4;
                    return Math.Max(1, had - left);
                }
                case 4:
                {
                    if (notFirst && d.Plan.Work > left) return 0;
                    long p0 = PerfLog.Mark();
                    var tex = new RenderTexture(d.W, d.H, 0, RenderTextureFormat.ARGB32) { name = "house layer" };
                    tex.Create();
                    if (d.Scene.Root.Children.Count == 0)
                    {
                        // nothing drawn (the night overlay by day): a clear texture, no multisampled target (a whole-frame 4x target
                        // made, cleared and resolved for nothing: 107 ms of the A15's GPU)
                        var was = RenderTexture.active; RenderTexture.active = tex; GL.Clear(true, true, Color.clear); RenderTexture.active = was;
                        Done(d, tex);
                        return 1;
                    }
                    if (d.Plan.Tiles != null) { d.Into = tex; d.Bake = new BakeJob(d.Scene, d.Plan, tex, Msaa); d.St = 5; return 1; }
                    double work = d.Plan.Work;
                    RoomRenderer(d).RenderBaked(d.Scene, tex, Msaa);
                    PerfLog.Add("house: layer render", p0, "layer", d.Svg.Length);
                    Done(d, tex);
                    return work + 100000;
                }
                case 5:
                {
                    if (notFirst) return 0;
                    long p0 = PerfLog.Mark();
                    bool end = d.Bake.Step(RoomRenderer(d), left);
                    PerfLog.Add("house: layer tiles", p0, "layer", d.Bake.Tiles);
                    if (end) { var t = d.Into; d.Into = null; d.Bake = null; Done(d, t); }
                    return PerfLab.SliceWork;
                }
                default:
                {
                    // (it couldn't be made here: drawn as it always was, which says why)
                    if (notFirst) return 0;
                    d.Tx = RenderNew(d.Svg, d.Region, d.K);
                    Free(d);
                    return PerfLab.SliceWork;
                }
            }
        }
        void Done(LayerDraw d, RenderTexture tex)
        {
            d.Tx = tex;
            if (d.Big && d.FileKey != null) BakedCache.Save(d.FileKey, tex);
            // (which of the kept files is which layer)
            if (PerfLab.Log && d.Big) Debug.Log($"[Perf] house layer {d.FileKey}: {d.Svg.Length} ch at {string.Join(",", d.Region)}: {d.Svg.Substring(0, Math.Min(300, d.Svg.Length))}");
            Free(d);
        }

        internal static void Hrefs(SvgNode n, List<string> into)
        {
            if (n.Tag == "image") { var h = n["href"] ?? n["xlink:href"]; if (h != null && !into.Contains(h)) into.Add(h); }
            foreach (var c in n.Children) Hrefs(c, into);
        }

        // ---- a 3D floor's tiles made ahead: their pixels read here, their pyramids a worker's ----
        sealed class TileAhead { public ResourceRequest Req; public Color32[] Px; public int W, H; public float[] Rgba; public List<HouseFlat.Mip> Pyr; public bool Given; public volatile bool Ready; }
        static readonly Dictionary<string, TileAhead> _ahead = new Dictionary<string, TileAhead>();
        static bool FlatReady(string href)
        {
            if (!PerfLab.FlatGpu || (_flats.TryGetValue(href, out var have) && have != null) || !HouseFlat.Specs.TryGetValue(href, out var spec)) return true;
            bool ready = true;
            foreach (var l in spec.Layers)
            {
                if (_flatTiles.TryGetValue(l.Url, out var ft) && ft.tex != null) continue;
                if (!_ahead.TryGetValue(l.Url, out var a))
                {
                    // (round 6, 2026-12-19: loaded off the main thread; loaded there it held the Dance Room's frames)
                    a = _ahead[l.Url] = new TileAhead();
                    if (PerfLab.TileAsync) a.Req = Resources.LoadAsync<Texture2D>("House/pics/" + l.Url);
                }
                if (a.Px == null && !a.Given)
                {
                    if (a.Req != null && !a.Req.isDone) { ready = false; continue; }
                    long p0 = PerfLog.Mark();
                    var t = a.Req != null ? a.Req.asset as Texture2D : Resources.Load<Texture2D>("House/pics/" + l.Url);
                    a.Req = null; a.Given = true;
                    if (t == null || !t.isReadable) { a.Ready = true; continue; }   // (FlatTile's own way: no pyramid here)
                    a.Px = t.GetPixels32(); a.W = t.width; a.H = t.height;
                    Resources.UnloadAsset(t);
                    PerfLog.Add("house: floor tile read", p0, l.Url, 0);
                    var b = a;
                    SceneWorkers.Run(() =>
                    {
                        try { b.Rgba = Straight(b.Px, b.W, b.H); b.Px = null; b.Pyr = HouseFlat.Pyramid(b.W, b.H, b.Rgba); b.Rgba = null; }
                        catch (Exception) { b.Pyr = null; }
                        b.Ready = true;
                    });
                }
                if (!a.Ready) ready = false;
            }
            return ready;
        }
        static float[] Straight(Color32[] px, int tw, int th)
        {
            var f = new float[tw * th * 4];
            for (int y = 0; y < th; y++) for (int x = 0; x < tw; x++) { var c = px[(th - 1 - y) * tw + x]; int i = (y * tw + x) * 4; f[i] = c.r / 255f; f[i + 1] = c.g / 255f; f[i + 2] = c.b / 255f; f[i + 3] = c.a / 255f; }
            return f;
        }

        // ---- the light-up floor's other moments: each drawn as a layer, one after another ----
        LayerDraw _discoDraw;
        void StepDisco()
        {
            if (_job != null || _discoSvg == null || _discoNext < 1 || _discoNext >= HouseFlat.DK) return;
            if (_discoDraw == null)
            {
                int k0 = _discoNext;
                var h = HouseFlat.Moment(_discoHref, k0); var r = _discoRegion;
                var svg0 = _discoSvg; var href = _discoHref; float kk = _k;
                _discoDraw = new LayerDraw("disco" + k0 + "|" + _discoKey, DiscoMarkup(svg0, href, h, r), r, kk);
            }
            var d = _discoDraw;
            if (!Have(d)) StepLayer(d, PerfLab.SliceWork, false);
            if (d.Tx == null) return;
            _discoDraw = null;
            int k = _discoNext++;
            _texNow[d.Key] = d.Tx;
            var rg = _discoRegion;
            var q = Quad("disco " + k, d.Tx, (float)(rg[2] * _k), (float)(rg[3] * _k), SortingOrder + 1);
            _lastRenderer.enabled = false;
            _disco.Add(new Disco { Quad = q, R = _lastRenderer, Region = rg, K = k });
            SetCamera(CamK);
        }
        static string DiscoMarkup(string svg, string href, string moment, double[] r) =>
            // (the root's viewBox only: the region)
            new System.Text.RegularExpressions.Regex("viewBox=\"[^\"]*\"").Replace(svg.Replace("href=\"" + href + "\"", "href=\"" + moment + "\""), "viewBox=\"" + string.Join(" ", Array.ConvertAll(r, v => v.ToString(System.Globalization.CultureInfo.InvariantCulture))) + "\"", 1);
        void DropDisco() { if (_discoDraw != null) Drop(_discoDraw); _discoDraw = null; }
    }
}
