// Where a slow frame's time goes, in the log (the Editor and development builds only): every 2 s that averaged under
// 50 fps, one "[Perf]" line with the frame time and what the timed parts took per frame: the creature rig's clock
// and frames (NativeRig.LastFrameMs), each live creature's tree read and its drawing (Creatures/CreatureView), the
// pictures drawn again (Ui/UiPiece.SetSvg), the cards (Ui/Cards/CardPieces). The Editor's code optimization (Debug or
// Release: the bug icon at the bottom right) is logged once, since Debug makes the compiled rig several times slower.
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace SquishSquad.App
{
    [DefaultExecutionOrder(-10000)]
    public sealed class PerfLog : MonoBehaviour
    {
        const float Window = 2f, SlowFps = 50f;
        static readonly Dictionary<string, (double ms, int n)> Parts = new Dictionary<string, (double, int)>();
        static readonly List<string> Order = new List<string>();
        // who in a part took the time (a picture's name), and how big it was last (its markup's length)
        static readonly Dictionary<string, (double ms, int n, int size)> Who = new Dictionary<string, (double, int, int)>();
        static bool _on;
        // (log=1) the frame's own parts, for the slow-frame line: a frame over PerfLab.SlowMs names what took its time
        static readonly Dictionary<string, double> FrameParts = new Dictionary<string, double>();
        static void FrameAdd(string what, double ms) { if (PerfLab.Log) FrameParts[what] = FrameParts.TryGetValue(what, out var f) ? f + ms : ms; }
        int _frames, _gc0;
        double _frameMs, _worst, _rigMs;
        long _heap0, _alloc0 = -1;
        float _t0;

        /// <summary>Whether the log runs (the Editor, development builds, PerfLab log=1): what's timed only for it is timed
        /// only then (2026-11-29: release builds timed the rig's calls and the shape threads' CPU for nobody).</summary>
        public static bool On => _on;
        internal static bool Wanted => Application.isEditor || Debug.isDebugBuild || PerfLab.Log;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            if (!Wanted) return;
            var go = new GameObject("PerfLog");
            DontDestroyOnLoad(go);
            go.AddComponent<PerfLog>();
            TakeAside();
            _on = true;
#if UNITY_EDITOR
            Debug.Log("[Perf] the Editor's code optimization: " + UnityEditor.Compilation.CompilationPipeline.codeOptimization);
#endif
        }

        /// <summary>`using (PerfLog.Span("open: x")) { ... }`: the block's time added to the part (a struct: no garbage).</summary>
        public static Scope Span(string what) => new Scope(what, Mark());
        public readonly struct Scope : System.IDisposable
        {
            readonly string _what; readonly long _t0;
            public Scope(string what, long t0) { _what = what; _t0 = t0; }
            public void Dispose() => Add(_what, _t0);
        }
        // a part timed on another thread (2026-11-30): added at the next frame
        static readonly List<(string what, double ms)> _aside = new List<(string, double)>();
        static bool Elsewhere(string what, double ms)
        {
            if (System.Threading.Thread.CurrentThread.ManagedThreadId == MainId) return false;
            lock (_aside) _aside.Add((what, ms));
            return true;
        }
        static int MainId;
        static void TakeAside()
        {
            MainId = System.Threading.Thread.CurrentThread.ManagedThreadId;
            lock (_aside) { for (int i = 0; i < _aside.Count; i++) { var a = _aside[i]; AddMs(a.what, a.ms); } _aside.Clear(); }
        }

        /// <summary>A timestamp to time a part from (cheap; 0 when the log is off).</summary>
        public static long Mark()
        {
            if (!_on) return 0;
            long t = Stopwatch.GetTimestamp();
            if (PerfLab.AllocParts && System.Threading.Thread.CurrentThread.ManagedThreadId == MainId) _markBytes[t] = GcTune.TotalAllocated();
            return t;
        }
        // (allocparts=1, round 5) each main-thread part's allocated bytes (Boehm's count, every thread's: a part running while
        // the rig's thread allocates is charged some of its bytes too), "[Perf] alloc parts" with each window
        static readonly Dictionary<long, long> _markBytes = new Dictionary<long, long>();
        static readonly Dictionary<string, long> _partBytes = new Dictionary<string, long>();
        static void AllocAdd(string what, long t0)
        {
            if (!PerfLab.AllocParts || !_markBytes.TryGetValue(t0, out var b0)) return;
            _markBytes.Remove(t0);
            long d = GcTune.TotalAllocated() - b0;
            if (d > 0) _partBytes[what] = (_partBytes.TryGetValue(what, out var x) ? x : 0) + d;
        }
        /// <summary>Adds the time since `t0` (Mark) to the part `what`.</summary>
        public static void Add(string what, long t0)
        {
            if (!_on || t0 == 0) return;
            double ms = (Stopwatch.GetTimestamp() - t0) * 1000.0 / Stopwatch.Frequency;
            if (Elsewhere(what, ms)) return;
            AllocAdd(what, t0);
            if (!Parts.TryGetValue(what, out var a)) Order.Add(what);
            Parts[what] = (a.ms + ms, a.n + 1);
            FrameAdd(what, ms);
        }
        /// <summary>Adds `ms` to the part `what` (a time taken elsewhere: the rig thread's step).</summary>
        public static void AddMs(string what, double ms)
        {
            if (!_on) return;
            if (Elsewhere(what, ms)) return;
            if (!Parts.TryGetValue(what, out var a)) Order.Add(what);
            Parts[what] = (a.ms + ms, a.n + 1);
            FrameAdd(what, ms);
        }
        /// <summary>The same, naming who took it (the line lists the three that took the most) and its size.</summary>
        public static void Add(string what, long t0, string who, int size)
        {
            if (!_on || t0 == 0) return;
            double ms = (Stopwatch.GetTimestamp() - t0) * 1000.0 / Stopwatch.Frequency;
            if (Elsewhere(what, ms)) return;
            AllocAdd(what, t0);
            if (!Parts.TryGetValue(what, out var a)) Order.Add(what);
            Parts[what] = (a.ms + ms, a.n + 1);
            string k = what + "|" + who;
            Who.TryGetValue(k, out var w);
            Who[k] = (w.ms + ms, w.n + 1, size);
            if (PerfLab.Log) FrameAdd(what + " (" + who + ")", ms);
        }

        // "[Perf] slow frame N ms: part ms, ..." (the last frame's timed parts over 1 ms, the biggest first)
        static readonly List<KeyValuePair<string, double>> _slow = new List<KeyValuePair<string, double>>();
        static int _slowGc;
        static string SlowLine(double dt)
        {
            _slow.Clear(); _slow.AddRange(FrameParts); _slow.Sort((x, y) => y.Value.CompareTo(x.Value));
            var sb = new StringBuilder($"[Perf] slow frame {dt:0} ms:");
            int n = 0;
            foreach (var kv in _slow) { if (kv.Value < 1 || n++ >= 24) break; sb.Append(n == 1 ? " " : ", ").Append(kv.Key).Append(' ').Append(kv.Value.ToString("0")); }
            if (n == 0) sb.Append(" (no timed part over 1 ms)");
            // (a collection since the last frame: the collector stops every thread, Unity's too, wherever it was asked)
            int gc = System.GC.CollectionCount(0);
            if (gc != _slowGc) sb.Append("; ").Append(gc - _slowGc).Append(" GC");
            return sb.ToString();
        }

        void Start() { _t0 = Time.unscaledTime; _gc0 = System.GC.CollectionCount(0); _heap0 = UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong(); _alloc0 = GcTune.TotalAllocated(); }

        // (PerfLab.Log: the frame's CPU and GPU time as Unity measures them, FrameTimingManager: Player settings' "Frame
        //  Timing Stats" on; 0 where the device doesn't report them)
        readonly FrameTiming[] _ft = new FrameTiming[1];
        double _cpuMs, _gpuMs, _mainMs, _renderMs; int _timed;
        ulong _ftSeen;
        readonly List<double> _dts = new List<double>(256);

        void Update()
        {
            double dt = Time.unscaledDeltaTime * 1000;
            TakeAside();
            if (PerfLab.Log)
            {
                if (dt > PerfLab.SlowMs && Time.frameCount > 2) Debug.Log(SlowLine(dt));
                FrameParts.Clear();
                _slowGc = System.GC.CollectionCount(0);
            }
            _frames++; _frameMs += dt; if (dt > _worst) _worst = dt;
            _dts.Add(dt);
            _rigMs += SquishSquad.Creatures.NativeRig.LastFrameMs;
            if (PerfLab.Log)
            {
                int core = Cores.Now(); if (core >= 0 && core < 16) PerfLab.MainCores[core]++;
                FrameTimingManager.CaptureFrameTimings();
                if (FrameTimingManager.GetLatestTimings(1, _ft) > 0)
                {
                    _cpuMs += _ft[0].cpuFrameTime; _gpuMs += _ft[0].gpuFrameTime; _mainMs += _ft[0].cpuMainThreadFrameTime - _ft[0].cpuMainThreadPresentWaitTime; _renderMs += _ft[0].cpuRenderThreadFrameTime; _timed++;
                    // (a frame whose render thread or GPU took long: what a main-thread slow frame with no timed part waited
                    //  for, e.g. a pipeline made the first time a shader / blend / stencil state is drawn; reported a few
                    //  frames late, once each)
                    var f = _ft[0];
                    if (f.frameStartTimestamp != _ftSeen && (f.cpuRenderThreadFrameTime > PerfLab.SlowMs || f.gpuFrameTime > PerfLab.SlowMs || f.cpuMainThreadPresentWaitTime > PerfLab.SlowMs))
                        Debug.Log($"[Perf] slow frame (Unity's timing, a few frames back): cpu {f.cpuFrameTime:0} ms, main {f.cpuMainThreadFrameTime:0} (waiting to present {f.cpuMainThreadPresentWaitTime:0}), render thread {f.cpuRenderThreadFrameTime:0}, gpu {f.gpuFrameTime:0}");
                    _ftSeen = f.frameStartTimestamp;
                }
            }
            if (PerfLab.TexDumpAt > 0 && Time.unscaledTime > PerfLab.TexDumpAt) { PerfLab.TexDumpAt = 0; PerfLab.DumpTextures(); }
            if (PerfLab.HeapCensusAt.Count > 0 && Time.unscaledTime > PerfLab.HeapCensusAt[0]) { PerfLab.HeapCensusAt.RemoveAt(0); HeapCensus.Run(); }
            if (PerfLab.ListAt > 0 && Time.unscaledTime > PerfLab.ListAt) { PerfLab.ListAt = 0; PerfLab.ListRenderers(); }
            if (PerfLab.Hide.Length > 0 && Time.frameCount % 30 == 0) PerfLab.HideNow();
            if (PerfLab.GcOffAt > 0 && Time.realtimeSinceStartup >= PerfLab.GcOffAt)
            {
                bool off = Time.realtimeSinceStartup < PerfLab.GcOffAt + 25;
                var mode = off ? UnityEngine.Scripting.GarbageCollector.Mode.Disabled : UnityEngine.Scripting.GarbageCollector.Mode.Enabled;
                if (UnityEngine.Scripting.GarbageCollector.GCMode != mode) { UnityEngine.Scripting.GarbageCollector.GCMode = mode; Debug.Log("[Perf] gc " + mode); }
                if (!off) PerfLab.GcOffAt = 0;
            }
            float span = Time.unscaledTime - _t0;
            if (span < Window) return;
            double fps = _frames / span;
            if (fps < SlowFps || PerfLab.Log)
            {
                var sb = new StringBuilder();
                _dts.Sort();
                double p50 = _dts[_dts.Count / 2], p95 = _dts[Mathf.Min(_dts.Count - 1, (int)(_dts.Count * 0.95))];
                sb.Append($"[Perf] {fps:0} fps: frame {_frameMs / _frames:0.0} ms (p50 {p50:0.0}, p95 {p95:0.0}, worst {_worst:0})");
                if (PerfLab.Log)
                    sb.Append($"; cpu {(_timed > 0 ? _cpuMs / _timed : 0):0.0} ms (main thread's work {(_timed > 0 ? _mainMs / _timed : 0):0.0}, render thread {(_timed > 0 ? _renderMs / _timed : 0):0.0}), gpu {(_timed > 0 ? _gpuMs / _timed : 0):0.0} ms; mem: unity {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / 1048576:0} MB used / {UnityEngine.Profiling.Profiler.GetTotalReservedMemoryLong() / 1048576:0} MB reserved, mono {UnityEngine.Profiling.Profiler.GetMonoHeapSizeLong() / 1048576:0} MB; screen {PerfLab.Where}");
                sb.Append($"; rig clock + frames {_rigMs / _frames:0.0} ms");
                if (PerfLab.RtLog) sb.Append("; " + PerfLab.RtMem());
                foreach (var k in Order)
                {
                    var p = Parts[k];
                    if (p.n == 0) continue;
                    sb.Append($"; {k} {p.ms / _frames:0.0} ms ({(double)p.n / _frames:0.#}x)");
                }
                // what the parts above don't cover (the main thread's: the parts on other threads are marked so; the
                // pictures are drawn inside the screens' updates, so not counted twice), and
                // the garbage collections in the window (the rig allocates a lot: UNITY_TODO.md)
                double parts = _rigMs;
                foreach (var k in Order) if (!k.Contains("(its thread)") && !k.Contains("(workers)") && k != "creature tree" && k != "creature frames read" && k != "picture redraw" && !(k.Contains(": ") && !k.StartsWith("open:"))) parts += Parts[k].ms;   // ("x: part": inside its owner's time)
                int gcs = System.GC.CollectionCount(0) - _gc0;
                if (UnityEngine.Scripting.GarbageCollector.GCMode == UnityEngine.Scripting.GarbageCollector.Mode.Disabled) sb.Append("; GC OFF");
                long heap = UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong();
                sb.Append($"; the rest {(_frameMs - parts) / _frames:0.0} ms per frame; {gcs} GC in {span:0.0} s, heap {heap / 1048576.0:0} MB ({(heap - _heap0) / 1048576.0:+0;-0} MB), gc {(UnityEngine.Scripting.GarbageCollector.isIncremental ? "incremental, slice " + UnityEngine.Scripting.GarbageCollector.incrementalTimeSliceNanoseconds / 1e6 + " ms" : "not incremental")}");
                var top = new List<KeyValuePair<string, (double ms, int n, int size)>>(Who);
                top.Sort((x, y) => y.Value.ms.CompareTo(x.Value.ms));
                for (int i = 0; i < top.Count && i < 3; i++)
                {
                    var w = top[i]; int bar = w.Key.IndexOf('|');
                    sb.Append(i == 0 ? " | most: " : "; ").Append($"{w.Key.Substring(bar + 1)} ({w.Key.Substring(0, bar)}) {w.Value.ms / _frames:0.0} ms, {(double)w.Value.n / _frames:0.#}x, {w.Value.size / 1024.0:0.#} KB");
                }
                PerfLab.LogLong(sb.ToString());
                // (2026-12-04) the same window's collections and heap on a short line of their own: logcat cuts a line past
                // ~4 KB, and on a busy screen the long line above lost its end (garbage.mjs reads this one)
                long alloc = GcTune.TotalAllocated(), allocd = _alloc0 >= 0 && alloc >= 0 ? alloc - _alloc0 : -1;
                Debug.Log($"[Perf] gc: {_frames} frames, {gcs} GC in {span:0.0} s, heap {heap / 1048576.0:0} MB ({(heap - _heap0) / 1048576.0:+0;-0} MB){(UnityEngine.Scripting.GarbageCollector.GCMode == UnityEngine.Scripting.GarbageCollector.Mode.Disabled ? ", GC OFF" : "")}{(allocd >= 0 ? $", allocated {allocd / 1024.0 / System.Math.Max(1, _frames):0} KB a frame" : "")}");
                if (PerfLab.JsProf) { var js = PerfLab.JsDump(30, _frames); if (js != null) Debug.Log("[Perf] js " + js); }
                if (PerfLab.AllocParts && _partBytes.Count > 0)
                {
                    var ab = new List<KeyValuePair<string, long>>(_partBytes); ab.Sort((x, y) => y.Value.CompareTo(x.Value));
                    var al = new System.Text.StringBuilder("[Perf] alloc parts (KB a frame):");
                    for (int i = 0; i < ab.Count && i < 12; i++) al.Append(i == 0 ? " " : ", ").Append(ab[i].Key).Append(' ').Append((ab[i].Value / 1024.0 / System.Math.Max(1, _frames)).ToString("0"));
                    Debug.Log(al.ToString());
                    _partBytes.Clear(); _markBytes.Clear();
                }
                if (PerfLab.Log) Debug.Log(PerfLab.CoresLine());
            }
            _frames = 0; _frameMs = _worst = _rigMs = 0; _t0 = Time.unscaledTime;
            _cpuMs = _gpuMs = _mainMs = _renderMs = 0; _timed = 0; _dts.Clear();
            _gc0 = System.GC.CollectionCount(0); _heap0 = UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong(); _alloc0 = GcTune.TotalAllocated();
            foreach (var k in Order) Parts[k] = (0, 0);
            Who.Clear();
        }
    }

    /// <summary>
    /// Switches for measuring on a phone without a new build (2026-11-27, the A15 at 4 fps): a text file
    /// `perflab.txt` in the app's own folder (Application.persistentDataPath; on Android
    /// /sdcard/Android/data/com.plushcrush.unity/files/, which adb can write), one `key=value` a line, read at
    /// start. No file: everything as shipped. Keys: filters=0 (the creatures' SVG filters left out), masks=0 (their
    /// masks left out), inplace=0 (every clip a layer again, as before), creatures=0 (live creatures not drawn),
    /// scale=0.5..1 (a live creature's texture at that resolution, its quad the same size), msaa=1|2|4 (its samples),
    /// log=1 (PerfLog's "[Perf]" line every 2 s in any build: fps, frame times, CPU / GPU ms, memory), texdump=N (N s
    /// after start, the textures in memory by size, "[PerfLab] tex"), fps=N (Application.targetFrameRate),
    /// rlist=N (N s after start, every renderer drawn: its order, how much of the screen it covers, its shader, "[PerfLab]
    /// draw"), hide=a,b (renderers whose GameObject's name starts with one of these aren't drawn: what each costs the GPU).
    /// </summary>
    public static class PerfLab
    {
        public static bool Filters = true, Masks = true, InPlace = true, Creatures = true, Log;
        public static float Scale = 1, TexDumpAt, ListAt;
        // (2026-12-18) heapcensus=S[,S2...]: at S s after the start, what the managed heap holds, by root and class (App/HeapCensus)
        public static readonly List<float> HeapCensusAt = new List<float>();
        public static string[] Hide = System.Array.Empty<string>();
        /// <summary>vlog=N: from N s after start, the vector renders with layers (target, fills, layers) and every filter
        /// (region, primitives, blur in px), the first 600 lines.</summary>
        public static float VLogAt;
        public static bool VLog => VLogAt > 0 && Time.realtimeSinceStartup >= VLogAt;
        /// <summary>vfilters=1 (with vlog): a line for each filter too.</summary>
        public static bool VFilters;
        /// <summary>halfblur=0: blurs at full resolution (default: a blur of 2 px or more at half, VectorRenderer).</summary>
        public static bool HalfBlur = true;
        /// <summary>bigblur=0: a blur of 8 px or more at half resolution too, as before 2026-11-27 (default: at a quarter,
        /// in pictures drawn once; the live creatures' blurs stay at half).</summary>
        public static bool BigBlur = true;
        /// <summary>patterns=0: the house's SVG patterns copied into every tile again (PatternExpand), not textures (PatternTex).</summary>
        public static bool Patterns = true;
        /// <summary>hopstuck=N: N s after a Squish Hop board's characters are up, stuck (the STUCK card, its crying hopper).</summary>
        public static float HopStuckAt;
        /// <summary>spin=N (0-7): the Daily Spin opens on the menu whether it's due or not, its wheel offline (nothing sent
        /// to the server) landing on slice N (6: 500 coins, 7: 50 gems); spinfly=0: its Collect as before 2026-12-04 (the
        /// card just goes: no counter, no coins flying).</summary>
        public static int Spin = -1;
        /// <summary>gemjar=N: the gem jar's opening (the crystal cave, the glass jar smashed, +N gems) over the menu once it's up at
        /// start (Screens/Chests/ChestScreen.cs GemJarLab), nothing sent to the server (2026-12-08). 0: off.</summary>
        public static int GemJar;
        /// <summary>gempack=1..6: a gem pack's opening (Handful ... Mountain) the same way (2026-12-26). 0: off.</summary>
        public static int GemPack;
        /// <summary>coinpack=1..3: a coin pack's opening (Pot, Barrel, Vault) the same way (2026-12-27). 0: off.</summary>
        public static int CoinPack;
        public static bool SpinFly = true;
        /// <summary>levelup=N (2-50): the LEVEL UP screen (Screens/LevelUp) comes up on the menu, every start, as for going
        /// up to level N, from levelupfrom=M (default N - 1): its crest, then what was unlocked (nothing written to the
        /// profile).</summary>
        public static int LevelUp, LevelUpFrom;
        /// <summary>tut=N (0-1): the first-run tutorial (App/Tutorial.cs) from step N once the menu is up, offline or on
        /// any account, nothing written to the profile (2026-12-15). -1: off.</summary>
        public static int Tut = -1;
        /// <summary>holds=0: a hidden view's rig keeps ticking and a stage's idling squishies tick every step (as before
        /// 2026-11-27); guard=1: app/perf.js's frame-rate guard on (every rig every other frame under ~55 fps).</summary>
        public static bool Holds = true, Guard;
        /// <summary>jsprof=1, in a build whose rig was compiled with JSC_PROF=1 (tools/unity/rig/jsc.mjs): with each
        /// [Perf] line, the compiled JS functions that took the most of the rig's time ("[Perf] js").</summary>
        public static bool JsProf;
        /// <summary>bigcore=1: the rig's thread kept on the CPU's big cores (App/Cores.cs).</summary>
        public static bool BigCore;
        /// <summary>The rig's step and the next frame's tree reads run on the rig's thread from the start of LateUpdate to
        /// the next frame's first Update (NativeRig.FrameBegin), not only under LateUpdate's draws (overlap=0: the old
        /// way, waited for at the end of LateUpdate).</summary>
        public static bool Overlap = true;
        /// <summary>(with overlap) the step waited for at the next frame's LateUpdate, not before its Updates
        /// (NativeRig.AfterStep); latewait=0: at the frame's start, as before.</summary>
        public static bool LateWait = true;
        /// <summary>(with overlap) a frame whose step from the frame before is still running doesn't wait for it: the creatures
        /// keep their last pictures that frame and the step gets the next one too (NativeRig.FrameBegin; 2026-11-30);
        /// skiplate=0: it waits, as before.</summary>
        public static bool SkipLate = true;
        /// <summary>applycache=1: UiPiece / HopMesh send their quad and material only when something changed (commit
        /// 3406c289). Off (the default) since 2026-11-28: on the A15 a piece placed once and never again (Squish Hop's
        /// room, its HUD, its buttons until pressed) wasn't drawn at all, only the board and the squishies, which move;
        /// every Apply sends them again, as before that commit.</summary>
        public static bool ApplyCache;
        /// <summary>slowms=N (with log=1): a frame longer than N ms (default 50) logs "[Perf] slow frame": the timed parts
        /// that took its time.</summary>
        public static float SlowMs = 50;
        /// <summary>flatgpu=0: the Dance Room's 3D floor drawn on the CPU (HouseFlat.Render), as before 2026-11-28.</summary>
        public static bool FlatGpu = true;
        /// <summary>convex=0: every fill by stencil-then-cover again (VectorRenderer.Shape; default: a convex fill at clip
        /// level 0 drawn straight, one pass).</summary>
        public static bool Convex = System.Environment.GetEnvironmentVariable("SQ_CONVEX") != "0";   // (the env: CiBuild.CaptureMenu A/B on a PC)
        /// <summary>usetex=0: a picture drawn by several &lt;use&gt;s in a house room drawn as vectors each time again
        /// (default: once, as a texture: House/PatternTex.cs PrepareUses).</summary>
        public static bool UseTex = true;
        /// <summary>gpunoise=0: feTurbulence computed on the CPU (VectorRenderer.Noise), as before 2026-11-28.</summary>
        public static bool GpuNoise = System.Environment.GetEnvironmentVariable("SQ_GPUNOISE") != "0";   // (the env: CiBuild.CaptureMenu A/B on a PC)
        /// <summary>bootsettle=0: what the rig's scripts leave for a moment after the boot done in the first step, as before
        /// round 6 (RigHost.SettleMs).</summary>
        public static bool BootSettle = true;
        /// <summary>packs=0: the creatures' move tracks kept as arrays of keyframe arrays, as before 2026-12-21 (default:
        /// packed into numbers after the boot, Creatures/Js/Natives.PackTracks).</summary>
        public static bool Packs = true;
        /// <summary>gpuwarm=0: the vector shaders' first use where a screen first needs them (Vector/Gpu/GpuWarm.cs), as before
        /// round 6.</summary>
        public static bool GpuWarm = true;
        /// <summary>regions=0: every vector layer a whole-target texture again (VectorRenderer.LayerTargets; default: its
        /// content's box when that's well under the whole target).</summary>
        public static bool Regions = System.Environment.GetEnvironmentVariable("SQ_REGIONS") != "0";   // (the env: CiBuild.CaptureMenu A/B)
        /// <summary>crop=0: a UiPiece marked Crop drawn whole again (UiPiece.SetSvg).</summary>
        public static bool Crop = true;
        /// <summary>yardruns=0: a yard game's layer drawn as one picture again, not split into runs of what changes
        /// (Games/Yard/View/YardScreen.cs).</summary>
        public static bool YardRuns = true;
        /// <summary>allocparts=1: each timed part's allocated bytes too, "[Perf] alloc parts" every window (PerfLog.Mark). With
        /// overlap=0 the rig's step runs alone, and no part is charged another thread's bytes.</summary>
        public static bool AllocParts;
        /// <summary>yardsprites=0: a yard game's layers in LayerRuns' runs, not as pictures that move (Games/Yard/View/YardSprites).</summary>
        public static bool YardSprites = true;
        /// <summary>camlite=0: Hoop Shot's walk draws its whole yard every frame at the stage's px, not the lighter yard at half
        /// the px (YardScreen.CamLayer, yg-hoop.js drawCourt lo; 2026-12-07).</summary>
        public static bool CamLite = true;
        /// <summary>hoist=0: a picture's layers drawn where they come in it again, its target stored and loaded round each
        /// (Vector/Gpu/VectorRenderer.Render; default: the layers first, then the picture in one pass).</summary>
        public static bool Hoist = true;
        /// <summary>worldtiles=0: a scrolling yard game's world as pictures of the view again (Games/Yard/View/YardWorldPic).</summary>
        public static bool WorldTiles = true;
        /// <summary>yardkeep=0: a scrolling yard game's pictures without the handover (2026-12-08, Slide & Splash's flashes:
        /// Games/Yard/View/YardSprites), as before, to compare; "[yardgap]" lines in the log count what vanished either way.</summary>
        public static bool YardKeep = true;
        /// <summary>youngsmall=1: a scrolling yard game's small new elements start as moving, not still (Games/Yard/View/
        /// YardSprites; tried 2026-12-08 for Slide's spray: fewer late tiles, but ~100 more tiles alive, so off).</summary>
        public static bool YoungSmall = false;
        /// <summary>stillsprites=0: a scrolling yard game's small still things grouped into its tiled world pictures, as before
        /// 2026-12-08 (Games/Yard/View/YardSprites: Slide's trees, flowers, logs, puddles each a picture of its own now).</summary>
        public static bool StillSprites = true;
        /// <summary>stamps=0: a scrolling yard game's small moving things (spray, stars, trees, clouds) drawn in runs again each
        /// frame, as before 2026-12-19 (Games/Yard/View/YardStamps: each look drawn once, its copies quads of it).</summary>
        public static bool Stamps = true;
        /// <summary>slidebot=&lt;0..1&gt;: Slide &amp; Splash steers itself, aiming for the boosts, 1 the best (its `_bot` test hook;
        /// YardJs.Bot): a tour's ride is as fast as a good player's. 0: no.</summary>
        public static float SlideBot;
        /// <summary>stillrigs=0: a yard game's creature that didn't tick is read and drawn again all the same, as before 2026-12-20.</summary>
        public static bool StillRigs = true;
        /// <summary>daily=0 (measuring only; tour.sh sets it): the once-a-day screens (the Daily Spin, the streak) don't open by
        /// themselves over the menu: the first tour after midnight measured the wheel, untouched, for every step of it.</summary>
        public static bool Daily = true;
        /// <summary>slidepace=NM: Slide &amp; Splash's pool: each friend drawn every N-th frame, the player every M-th (31 = 3 and 1; 0: its own, 3 and 2).</summary>
        public static int SlidePace;
        /// <summary>borngroup=0: a scrolling yard game's small still things grouped by every 8th element only, as before
        /// 2026-12-09 (ones made in the same frame now stay one group up to 64: Slide's pool scene, ~40 tiled pictures, ~130
        /// tiles at 3 a frame, was blank for 1-2 s).</summary>
        public static bool BornGroup = true;
        /// <summary>clipbox=0: what's under a clip drawn past the clip's box, as before round 6 (VectorRenderer.ClipBox).</summary>
        public static bool ClipBox = true;
        /// <summary>tileasync=0: the Dance Room's floor tiles loaded on the main thread, as before round 6 (HouseRoomView.FlatReady).</summary>
        public static bool TileAsync = true;
        /// <summary>pickahead=0: the yard games' CHOOSE & GO screen drawn as PLAY opens it, as before round 6 (YardScreen.Prepare).</summary>
        public static bool PickAhead = true;
        /// <summary>prepspread=0: a yard game's layers (read, drawn), HUD and CHOOSE & GO screen all begun in the first frame behind the sheet, as before
        /// round 6 (YardScreen.Prepare).</summary>
        public static bool PrepSpread = true;
        /// <summary>gapsay=1: each element of Slide & Splash's world that went from the screen, by name (YardSprites, "[yardgone]").</summary>
        public static bool GapSay;
        /// <summary>halfshown=1: a part of Slide's world counted as shown from its first tiles, the old picture of it let go then, as before round 6.</summary>
        public static bool HalfShown;
        /// <summary>bigturn=1: a chunk of Slide's hill drawn under its turn among its neighbours instead of its own name, as before round 6.</summary>
        public static bool BigTurn;
        /// <summary>younglog=1: a new element of Slide's world of 500-1200 chars (its logs) moving till it has settled, as before round 6.</summary>
        public static bool YoungLog;
        /// <summary>blankskip=0: a house piece with nothing in it drawn as a whole-view clear picture, as before round 6 (HouseRoomView.LayerDraw).</summary>
        public static bool BlankSkip = true;
        /// <summary>hiddenskip=0: a yard game's big hidden elements read and drawn (to nothing) each frame, as before round 6
        /// (YardSprites.Walk); runkeep=0: a changing run of a scrolling world a new picture whenever its first or last element
        /// changes.</summary>
        public static bool HiddenSkip = true, RunKeep = true;
        /// <summary>tilekeep=N: frames a yard world picture's tile out of sight is kept (Games/Yard/View/YardWorldPic; 120
        /// before 2026-12-08).</summary>
        public static int TileKeep = 30;
        /// <summary>stagedopen=0: Squish Time builds its HUD in its first frame, not a few pictures a frame behind the loading beat.</summary>
        public static bool StagedOpen = true;
        /// <summary>covers=0: a screen with a loading screen (the Shop's, ScreenViewHost.MakeCover) opens without it, all its
        /// pictures drawn in its first frame, as before 2026-11-30 (to compare the opening's cost).</summary>
        public static bool Covers = true;
        /// <summary>roomdump=1: each MY HOUSE room's base layer markup written to the app's files folder (room-&lt;room&gt;.svg).</summary>
        public static bool RoomDump;
        /// <summary>ads=1: ads shown while the frame log is on. Without it log=1 shows no banner and plays no video
        /// (App/Ads.cs): the tours tap where a game's buttons were, and on 2026-12-19 one tapped the banner that had come up
        /// under Hopscotch's result. tools/unity/perf/tour.sh taps nothing until the app says it holds them back.</summary>
        public static bool AdsToo;
        public static bool HoldAds => Log && !AdsToo;
        /// <summary>yardall=1: every yard game open on the yard games' page (none locked), to measure them all.</summary>
        public static bool YardAll;
        /// <summary>slidekmh=N (measuring only): Slide & Splash's ride held at N km/h (the game's `_setV` hook,
        /// Games/Yard/YardJs.HoldSpeed), so a tour lands at a set speed: 72 (the splash in the pool), 85 (drops on the screen),
        /// 105 (the free fall, the wave, the pool friends thrown at the screen). tours/yard-slide-end.txt.</summary>
        public static float SlideKmh;
        /// <summary>houseall=1 (measuring only): MY HOUSE treats the player as at least level 30, so every room the save
        /// has built opens (the tours' Dance Room, Movie Room, Backyard and its yard games), whatever the account's level
        /// is that day (2026-11-29: it read 6, the Backyard needs 8).</summary>
        public static bool HouseAll;
        /// <summary>houselive=N: how many of a MY HOUSE room's creatures are on live rigs at most (default 4); the rest of a
        /// crowd are pictures (House/View/HouseSquadView.Crowd).</summary>
        public static int HouseLive = 4;
        /// <summary>sleepopen=1 (measuring only, 2026-12-04): the bedroom's Shh! Sleepover plays as if a bed were bought (the
        /// save isn't changed), so a tour can measure the game on an account without one.</summary>
        public static bool SleepOpen;
        /// <summary>clubopen=1 (measuring only, 2026-12-11): the Dance Club's games all play as if their pieces were bought
        /// (the save isn't changed). clubplay=beat|machine|hockey: that game opens by itself 2 s after the club is in
        /// (with houseroom=dance), as its card's PLAY does.</summary>
        public static bool ClubOpen;
        /// <summary>lv=N (measuring, testing, 2027-01-01): what's open as if the player were level N (Screens/Common/Unlocks:
        /// the Game Park's boarded cards, Blitz, the yard's and club's dark ones, the Shop, the HUD); the save isn't
        /// changed. 0: the player's own.</summary>
        public static int Lv;
        public static string ClubPlay;
        /// <summary>machinebot=1 (measuring only, 2026-12-11): Dance Machine's songs are played by the sketch's test bot (the
        /// presses, PERFECTs, specials and FEVER a good player makes), so a tour measures a song with every effect.</summary>
        public static bool MachineBot;
        /// <summary>housesel=1 (measuring only, 2026-12-08): MY HOUSE opens with the first of the room's squad picked (as a
        /// tap on him does), so a tour measures the house with a squishy selected: its ring, its name tag.</summary>
        public static bool HouseSel;
        /// <summary>hidegames=backyard:dunk,kitchen:feed (testing, 2026-12-08): MY HOUSE hides these games as if
        /// config/hiddenGames said so, for this run only (House/HouseGames.Test: nothing kept on the phone).</summary>
        public static string HideGames;
        /// <summary>rwho=floor,tag (with rlist, 2026-12-08): renderers by these names are listed even when they aren't drawn,
        /// with why (off, opacity 0, inactive, no mesh, off the screen: their world box).</summary>
        public static string[] RWho;
        /// <summary>needsoon=N (testing, 2026-12-08): each time the app goes to the background, one more of the squad's
        /// reminders N s later (App/LocalReminders: the plan's first need's words, else the squad's first one hungry), on top of
        /// the real plan, outside the waking hours and the daily count; the plan goes to the log ("[Needs] armed: ...").</summary>
        public static float NeedSoon;
        /// <summary>picpool=0 (measuring, 2026-12-04): a picture redrawn frame after frame makes a new scene each time, as
        /// before (Ui/UiPiece SetNow: its own Vector/Vec2Pool). scenepool=0: no scene's objects are pooled (Vec2Pool.Objects),
        /// the live creatures' too; only their point lists, as before.</summary>
        public static bool PicPool = true;
        /// <summary>tiles=0: a Crop picture drawn as one quad again (default: its tiles that hold anything, Ui/UiPiece.Tiles).</summary>
        public static bool Tiles = true;
        /// <summary>baked=0: big pictures drawn every session again (default: kept on the device, App/BakedCache).</summary>
        public static bool Baked = true;
        /// <summary>gcslice=N: the incremental collector's slice a frame, ms (Boot: 1).</summary>
        public static float GcSlice;
        /// <summary>gcdiv=N (2026-12-04): Boehm's free space divisor (App/Boot GcTune; the app's default 6 since round 5,
        /// Boehm's own 3).</summary>
        public static float GcDiv;
        /// <summary>gctries=N: the collector's short stops before its last one (GcTune.Tries; 0: the default, Boehm's 1; 4 was worse, 2026-12-20).</summary>
        public static float GcTries;
        /// <summary>rtlog=1 (2026-12-08): the 2 s line also counts the render textures alive (their MB, MSAA samples that
        /// aren't memoryless counted; the biggest named): Slide & Splash's landing took the A15 from 1.5 to 1.9 GB.</summary>
        public static bool RtLog;
        /// <summary>movegrow=1: a yard game's changing run drawn with the 20 % room round the frame each side, as before
        /// 2026-12-08 (Games/Yard/View/YardSprites; it's drawn again as it changes, so the room is never used).</summary>
        public static bool MoveGrow;
        /// <summary>movescale=x (0.5..1): a yard game's big changing run (past 1.5 Mpx) drawn at x of its px a side (1: as before
        /// 2026-12-09). 0.5 since then: Slide & Splash's landing (the flood, the splash, the spray, ~20 frame-sized runs drawn
        /// again every frame, each with its 4x scratch target) took the A15 to 1.94 GB and Android closed the app in every
        /// run; at half their px it lives to the results card (peak 1.81-1.83 GB, 2 of 2 runs).</summary>
        public static float MoveScale = 0.5f;
        /// <summary>directmax=N: a picture drawn frame after frame goes straight into a multisampled target only up to N
        /// Mpx (Ui/UiPiece; 0: any size, as before 2026-12-08).</summary>
        public static float DirectMax;
        /// <summary>gcoff=N: N s after start, the collector off (GarbageCollector.GCMode Disabled) for 25 s, then on
        /// again: what the garbage costs (the heap grows meanwhile).</summary>
        public static float GcOffAt;
        /// <summary>(log=1) how many of the window's frames each thread was on each core at: the main thread's here, the
        /// rig's at the end of each step (NativeRig).</summary>
        public static readonly int[] MainCores = new int[16], RigCores = new int[16], ShapeCores = new int[16];
        /// <summary>shapecores=1: the creatures' shape threads (Vector/ShapeWorkers) kept on the little cores, =2 on the big
        /// ones; 0 (the default): where the scheduler puts them. (The A15 has 2 big cores for the main thread, the rig's
        /// and the shapes' 3, 2026-11-28.)</summary>
        public static int ShapeCoresMode;
        /// <summary>shapenice=N: the shape threads' nice value (Linux, -20..19; 0, the default: as made): above 0 the main
        /// and the rig's thread go first on a core they share with one. rignice=N: the rig's thread's. (2026-11-28: one
        /// run gave Ping-Pong 33-41 fps with 10 / -8, but alternated back to back with 0 / 0 on the warm phone both gave
        /// 21-27: not a measured gain, so not the default.)</summary>
        /// (2026-11-30: the rig's -8 and Unity's main thread -10 by default: both run on the A15's two big cores beside the
        /// shape threads, the render thread and the rest, and were put off in the middle of a frame; Squish Hop's p95 33.3 ->
        /// 16.7 ms. Not a gain while the rig's step alone was over a frame, 2026-11-28.)
        public static int ShapeNice = -6, RigNice = -8;
        /// <summary>slicework=N: a frame's share of a picture drawn over several (Vector/Gpu/BakeJob), in millions of shaded px.</summary>
        public static double SliceWork = 3e6;
        /// <summary>houseroom=kitchen: MY HOUSE opens in that room (measuring one the map or the doors don't reach).</summary>
        public static string HouseRoom;
        /// <summary>unlock=sleepover (or a yard game's key: hoop): (measuring, 2026-12-08) "NEW GAME UNLOCKED!"
        /// (Screens/Unlock) over MY HOUSE once its room is in, as when the item that opens that game is bought (nothing
        /// bought, nothing saved); unlockat=N: N s after the room is in (default 2); unlockrepeat=1: again each time it's
        /// gone (LATER pressed by itself 3 s after the buttons are up), so a tour measures it over and over.</summary>
        public static string Unlock;
        public static float UnlockAt = 2;
        public static bool UnlockRepeat;
        /// <summary>housenice=N: the nice value of the thread that works out a house room (House/View/HouseRoomView.Job).</summary>
        public static int HouseNice = -4;
        /// <summary>vsync=N: QualitySettings.vSyncCount (0: the frame rate asked for, Application.targetFrameRate).</summary>
        public static int VSync;
        /// <summary>mainnice=N: Unity's main thread's nice value (0: as Android made it).</summary>
        public static int MainNice = -10;
        /// <summary>memoryless=0: RenderBaked's scratch targets all in memory, as before 2026-11-28 (default: a picture drawn
        /// in one pass gets a memoryless one, its samples in the GPU's tile memory: Vector/Gpu/VectorRenderer.RenderBaked).</summary>
        public static bool Memoryless = true;
        /// <summary>batch=0: every solid convex fill its own draw again (default: a run of them in one draw,
        /// Vector/Gpu/VectorRenderer.Batch).</summary>
        public static bool Batch = true;
        public static string CoresLine()
        {
            var sb = new StringBuilder("[Perf] cores (frames on cpu0..): main");
            for (int c = 0; c < 16; c++) if (MainCores[c] > 0) sb.Append(' ').Append(c).Append(':').Append(MainCores[c]);
            sb.Append("; rig step");
            for (int c = 0; c < 16; c++) if (RigCores[c] > 0) sb.Append(' ').Append(c).Append(':').Append(RigCores[c]);
            sb.Append("; shapes");
            for (int c = 0; c < 16; c++) if (ShapeCores[c] > 0) sb.Append(' ').Append(c).Append(':').Append(ShapeCores[c]);
            sb.Append($"; big cores 0x{Cores.BigMask():x}");
            System.Array.Clear(MainCores, 0, 16); System.Array.Clear(RigCores, 0, 16); System.Array.Clear(ShapeCores, 0, 16);
            return sb.ToString();
        }
        static System.Reflection.MethodInfo _jsDump;
        public static void JsProfOn()
        {
            var t = typeof(SquishSquad.Creatures.Js.RigHost).Assembly.GetType("SquishSquad.Creatures.Js.Gen.Prof");
            if (t == null) { Debug.LogWarning("[Perf] jsprof=1, but this build's rig isn't compiled with JSC_PROF=1"); JsProf = false; return; }
            t.GetField("On")?.SetValue(null, true);
            _jsDump = t.GetMethod("Dump");
        }
        public static string JsDump(int top, int frames) => _jsDump?.Invoke(null, new object[] { top, frames }) as string;
        static int _vlogN;
        /// <summary>(2026-12-19, round 6) A line longer than Android's log keeps (Unity cuts it at ~1 KB: the yard's parts were lost
        /// past "yard: hud") written in pieces: the first as it was (tour.mjs reads its start), the rest "[Perf] (cont) ...",
        /// each cut at a "; ".</summary>
        public static void LogLong(string s)
        {
            const int Max = 900;
            bool first = true;
            while (s.Length > 0)
            {
                int cut = s.Length;
                if (cut > Max) { cut = s.LastIndexOf("; ", Max, System.StringComparison.Ordinal); if (cut <= 0) cut = Max; }
                Debug.Log(first ? s.Substring(0, cut) : "[Perf] (cont) " + s.Substring(0, cut));
                first = false;
                s = cut < s.Length ? s.Substring(cut).TrimStart(';', ' ') : "";
            }
        }
        public static void VLogLine(string s) { if (_vlogN++ < 600) Debug.Log("[vlog] " + s); }
        // 2x MSAA on the live creatures (2026-11-27, the A15 in the intro: 4x took 46 ms of GPU a frame, 2x 13.6, no
        // MSAA 14.8; pictures drawn once still get 4x: VectorRenderer.RenderBaked)
        public static int Msaa = 2, Fps;
        /// <summary>The screen on show, for the log line (set by the screens that know it).</summary>
        public static string Where = "";

        /// <summary>The textures in memory, biggest first, with their estimated GPU size (a RenderTexture's samples,
        /// its resolve and depth counted); in any build (Profiler sizes are development-only).</summary>
        public static void DumpTextures()
        {
            var rows = new List<(long bytes, string what)>();
            long tex = 0, rts = 0;
            foreach (var t in Resources.FindObjectsOfTypeAll<Texture>())
            {
                long b;
                string kind;
                if (t is RenderTexture rt)
                {
                    if (!rt.IsCreated()) continue;
                    int aa = SquishSquad.Vector.Gpu.VectorRenderer.Samples(rt.antiAliasing);   // (the samples the GPU gives: the Mali has no 2x)
                    long px = (long)rt.width * rt.height;
                    // (round 5: samples and depth kept in the GPU's tile memory (memoryless) take no memory: "ml")
                    bool mlS = aa > 1 && (rt.memorylessMode & RenderTextureMemoryless.MSAA) != 0, mlD = (rt.memorylessMode & RenderTextureMemoryless.Depth) != 0;
                    b = (mlS ? 0 : px * 4 * aa) + (aa > 1 ? px * 4 : 0) + (rt.depth > 0 && !mlD ? px * 4 * aa : 0);
                    kind = $"RT {rt.width}x{rt.height} aa{aa} d{rt.depth}{(mlS || mlD ? " ml" : "")}";
                    rts += b;
                }
                else
                {
                    long b0;
                    try { b0 = (long)UnityEngine.Experimental.Rendering.GraphicsFormatUtility.ComputeMipmapSize(t.width, t.height, t.graphicsFormat); }
                    catch (System.Exception) { b0 = (long)t.width * t.height * 4; }
                    b = t is Texture2D t2 && t2.mipmapCount > 1 ? b0 * 4 / 3 : b0;
                    kind = $"{t.GetType().Name} {t.width}x{t.height} {t.graphicsFormat}";
                    tex += b;
                }
                rows.Add((b, $"{b / 1048576.0:0.0} MB {kind} '{t.name}'"));
            }
            // the meshes' buffers too (vertices + indices), as one line
            long meshes = 0; int meshN = 0;
            foreach (var m in Resources.FindObjectsOfTypeAll<Mesh>())
            {
                meshN++;
                try
                {
                    for (int s = 0; s < m.vertexBufferCount; s++) meshes += (long)m.vertexCount * m.GetVertexBufferStride(s);
                    for (int s = 0; s < m.subMeshCount; s++) meshes += (long)m.GetIndexCount(s) * (m.indexFormat == UnityEngine.Rendering.IndexFormat.UInt32 ? 4 : 2);
                }
                catch (System.Exception) { }
            }
            rows.Sort((x, y) => y.bytes.CompareTo(x.bytes));
            var sb = new StringBuilder($"[PerfLab] tex: {rows.Count} textures, {tex / 1048576.0:0} MB in pictures, {rts / 1048576.0:0} MB in render targets, {meshN} meshes ~{meshes / 1048576.0:0} MB");
            for (int i = 0; i < rows.Count && i < 40; i++) sb.Append("\n  ").Append(rows[i].what);
            Debug.Log(sb.ToString());
        }

        /// <summary>hide=: the matching renderers not drawn (again every 30 frames, for the ones made since).</summary>
        public static void HideNow()
        {
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
                foreach (var h in Hide) if (r.gameObject.name.StartsWith(h, System.StringComparison.OrdinalIgnoreCase)) { r.forceRenderingOff = true; break; }
        }

        /// <summary>rlist=: every renderer that draws, by sorting order, with the share of the screen its bounds cover
        /// (the sum: how many times the GPU fills the screen), its shader and its texture.</summary>
        public static void ListRenderers()
        {
            var cams = Camera.allCameras;
            var rows = new List<(int order, string what, double cover)>();
            double total = 0;
            var who = new StringBuilder();
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (RWho != null && System.Array.IndexOf(RWho, r.gameObject.name) >= 0)
                {
                    var mf = r.GetComponent<MeshFilter>(); var b0 = r.bounds; var up = r.transform.parent;
                    string path = up != null ? up.name + (up.parent != null ? " < " + up.parent.name : "") : "-";
                    who.Append("\n  who '").Append(r.gameObject.name).Append("' in ").Append(path)
                       .Append($": enabled {r.enabled} off {r.forceRenderingOff} active {r.gameObject.activeInHierarchy} order {r.sortingOrder} verts {(mf != null && mf.sharedMesh != null ? mf.sharedMesh.vertexCount : -1)} box {b0.center} {b0.size}");
                    var up2 = r.GetComponent<SquishSquad.Ui.UiPiece>(); if (up2 != null) who.Append($" opacity {up2.Opacity} waiting {up2.Waiting} tex {up2.TexInfo} flat {(up != null ? up.lossyScale + " at " + up.position : "-")}");
                }
                if (!r.enabled || r.forceRenderingOff || !r.gameObject.activeInHierarchy) continue;
                double cover = 0;
                foreach (var cam in cams)
                {
                    if (!cam.isActiveAndEnabled || cam.targetTexture != null || (cam.cullingMask & (1 << r.gameObject.layer)) == 0) continue;
                    var b = r.bounds;
                    Vector3 a = cam.WorldToViewportPoint(b.min), c = cam.WorldToViewportPoint(b.max);
                    double x0 = Mathf.Clamp01(Mathf.Min(a.x, c.x)), x1 = Mathf.Clamp01(Mathf.Max(a.x, c.x)), y0 = Mathf.Clamp01(Mathf.Min(a.y, c.y)), y1 = Mathf.Clamp01(Mathf.Max(a.y, c.y));
                    cover = System.Math.Max(cover, (x1 - x0) * (y1 - y0));
                }
                if (cover <= 0) continue;
                total += cover;
                var m = r.sharedMaterial;
                string tex = "";
                if (r is SpriteRenderer sr && sr.sprite != null) tex = $" tex {sr.sprite.texture.width}x{sr.sprite.texture.height} a{sr.color.a:0.##}";
                rows.Add((r.sortingOrder, $"{cover * 100:0}% '{r.gameObject.name}' order {r.sortingOrder} {(m != null && m.shader != null ? m.shader.name : "-")}{tex}", cover));
            }
            rows.Sort((x, y) => x.order.CompareTo(y.order));
            var sb = new StringBuilder($"[PerfLab] draw: {rows.Count} renderers, {total:0.0} screens of fill");
            foreach (var row in rows) sb.Append("\n  ").Append(row.what);
            if (who.Length > 0)
            {
                foreach (var cam in cams) who.Append($"\n  camera '{cam.name}' at {cam.transform.position} size {cam.orthographicSize} on {cam.isActiveAndEnabled} rt {cam.targetTexture != null}");
                sb.Append(who);
            }
            Debug.Log(sb.ToString());
        }

        // the shape threads' hooks (Vector/ShapeWorkers is Unity-free): their CPU time, and with log=1 their cores; with
        // shapecores, the cores they keep to. (2026-11-29: their CPU time only when PerfLog runs, its only reader: two
        // clock calls a job, every creature's every frame, in release builds too)
        static void ShapeHooks()
        {
            SquishSquad.Vector.ShapeWorkers.ThreadCpuMs = PerfLog.Wanted ? Cores.ThreadCpuMs : (System.Func<double>)null;
            if (Log) SquishSquad.Vector.ShapeWorkers.OnJobDone = () => { int c = Cores.Now(); if (c >= 0 && c < 16) System.Threading.Interlocked.Increment(ref ShapeCores[c]); };
            if (ShapeCoresMode == 1 || ShapeCoresMode == 2 || ShapeNice != 0)
                SquishSquad.Vector.ShapeWorkers.OnThreadStart = () =>
                {
                    string pin = ShapeCoresMode == 1 || ShapeCoresMode == 2 ? Cores.PinTo(ShapeCoresMode == 1 ? Cores.LittleMask() : Cores.BigMask()) : "any core";
                    string nice = ShapeNice != 0 ? Cores.Nice(ShapeNice) : "nice 0";
                    if (Log) Debug.Log("[Perf] a shape thread: " + pin + ", " + nice);
                };
        }

        /// <summary>(rtlog=1) the render textures alive: their count, MB (colour, plus MSAA samples and depth that aren't
        /// memoryless), the three biggest.</summary>
        public static string RtMem()
        {
            var all = Resources.FindObjectsOfTypeAll<RenderTexture>();
            long sum = 0; int n = 0;
            var big = new List<(long b, string s)>();
            foreach (var r in all)
            {
                if (r == null || !r.IsCreated()) continue;
                n++;
                long px = (long)r.width * r.height; int aa = Mathf.Max(1, r.antiAliasing);
                bool mlC = (r.memorylessMode & RenderTextureMemoryless.MSAA) != 0, mlD = (r.memorylessMode & RenderTextureMemoryless.Depth) != 0;
                long b = px * 4 * (r.useMipMap ? 4 : 3) / 3 + (aa > 1 && !mlC ? px * 4 * aa : 0) + (r.depth > 0 && !mlD ? px * 4 * aa : 0);
                sum += b;
                big.Add((b, r.name + " " + r.width + "x" + r.height + (aa > 1 ? " aa" + aa + (mlC ? "ml" : "") : "")));
            }
            big.Sort((x, y) => y.b.CompareTo(x.b));
            var sb = new StringBuilder();
            sb.Append($"rt {n}: {sum / 1048576.0:0} MB");
            for (int i = 0; i < Mathf.Min(3, big.Count); i++) sb.Append($", {big[i].s} {big[i].b / 1048576.0:0}");
            return sb.ToString();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Load()
        {
            try
            {
                var f = System.IO.Path.Combine(Application.persistentDataPath, "perflab.txt");
                if (!System.IO.File.Exists(f)) { ShapeHooks(); return; }
                foreach (var raw in System.IO.File.ReadAllLines(f))
                {
                    var kv = raw.Split('=');
                    if (kv.Length != 2) continue;
                    string k = kv[0].Trim().ToLowerInvariant(), v = kv[1].Trim();
                    float.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var x);
                    switch (k)
                    {
                        case "filters": Filters = x != 0; break;
                        case "masks": Masks = x != 0; break;
                        case "inplace": InPlace = x != 0; break;
                        case "creatures": Creatures = x != 0; break;
                        case "scale": Scale = Mathf.Clamp(x, 0.25f, 1f); break;
                        case "msaa": Msaa = x >= 4 ? 4 : x >= 2 ? 2 : 1; break;
                        case "log": Log = x != 0; break;
                        case "texdump": TexDumpAt = x; break;
                        case "heapcensus":
                            foreach (var t in v.Split(','))
                                if (float.TryParse(t, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var at)) HeapCensusAt.Add(at);
                            break;
                        case "fps": Fps = (int)x; break;
                        case "rlist": ListAt = x; break;
                        case "vlog": VLogAt = x; break;
                        case "vfilters": VFilters = x != 0; break;
                        case "halfblur": HalfBlur = x != 0; break;
                        case "bigblur": BigBlur = x != 0; break;
                        case "patterns": Patterns = x != 0; break;
                        case "hopstuck": HopStuckAt = x; break;
                        case "stillrigs": StillRigs = x != 0; break;
                        case "daily": Daily = x != 0; break;
                        case "spin": Spin = Mathf.Clamp((int)x, 0, 7); break;
                        case "gemjar": GemJar = Mathf.Clamp((int)x, 0, 99999); break;
                        case "gempack": GemPack = Mathf.Clamp((int)x, 0, 6); break;
                        case "coinpack": CoinPack = Mathf.Clamp((int)x, 0, 3); break;
                        case "spinfly": SpinFly = x != 0; break;
                        case "levelup": LevelUp = Mathf.Clamp((int)x, 0, 50); break;
                        case "levelupfrom": LevelUpFrom = Mathf.Clamp((int)x, 0, 49); break;
                        case "tut": Tut = Mathf.Clamp((int)x, -1, 9); break;
                        case "holds": Holds = x != 0; break;
                        case "guard": Guard = x != 0; break;
                        case "jsprof": JsProf = x != 0; break;
                        case "bigcore": BigCore = x != 0; break;
                        case "overlap": Overlap = x != 0; break;
                        case "latewait": LateWait = x != 0; break;
                        case "hoist": Hoist = x != 0; break;
                        case "mainnice": MainNice = (int)x; break;
                        case "vsync": VSync = (int)x; break;
                        case "worldtiles": WorldTiles = x != 0; break;
                        case "younglog": YoungLog = x != 0; break;
                        case "bigturn": BigTurn = x != 0; break;
                        case "halfshown": HalfShown = x != 0; break;
                        case "gapsay": GapSay = x != 0; break;
                        case "yardkeep": YardKeep = x != 0; break;
                        case "youngsmall": YoungSmall = x != 0; break;
                        case "stillsprites": StillSprites = x != 0; break;
                        case "stamps": Stamps = x != 0; break;
                        case "slidebot": SlideBot = x; break;
                        case "slidepace": SlidePace = (int)x; break;
                        case "borngroup": BornGroup = x != 0; break;
                        case "blankskip": BlankSkip = x != 0; break;
                        case "pickahead": PickAhead = x != 0; break;
                        case "prepspread": PrepSpread = x != 0; break;
                        case "tileasync": TileAsync = x != 0; break;
                        case "clipbox": ClipBox = x != 0; break;
                        case "hiddenskip": HiddenSkip = x != 0; break;
                        case "runkeep": RunKeep = x != 0; break;
                        case "tilekeep": TileKeep = Mathf.Max(1, (int)x); break;
                        case "skiplate": SkipLate = x != 0; break;
                        case "applycache": ApplyCache = x != 0; break;
                        case "gcslice": GcSlice = x; break;
                        case "gcdiv": GcDiv = x; break;
                        case "gctries": GcTries = x; break;
                        case "allocparts": AllocParts = x != 0; break;
                        case "rtlog": RtLog = x != 0; break;
                        case "movegrow": MoveGrow = x != 0; break;
                        case "movescale": MoveScale = Mathf.Clamp(x, 0.5f, 1f); break;
                        case "directmax": DirectMax = x; break;
                        case "gcoff": GcOffAt = x; break;
                        case "slowms": SlowMs = x; break;
                        case "ads": AdsToo = x != 0; break;
                        case "yardall": YardAll = x != 0; break;
                        case "houseall": HouseAll = x != 0; break;
                        case "houselive": HouseLive = Mathf.Max(1, (int)x); break;
                        case "slidekmh": SlideKmh = x; break;
                        case "sleepopen": SleepOpen = x != 0; break;
                        case "clubopen": ClubOpen = x != 0; break;
                        case "lv": Lv = (int)x; break;
                        case "housesel": HouseSel = x != 0; break;
                        case "hidegames": HideGames = v.Trim(); break;
                        case "rwho": RWho = v.Split(','); break;
                        case "needsoon": NeedSoon = Mathf.Max(0, x); break;
                        case "picpool": PicPool = x != 0; break;
                        case "scenepool": SquishSquad.Vector.Vec2Pool.Objects = x != 0; break;
                        case "opfold": SquishSquad.Vector.SvgScene.FoldOpacity = x != 0; break;
                        case "tiles": Tiles = x != 0; break;
                        case "baked": Baked = x != 0; break;
                        case "roomdump": RoomDump = x != 0; break;
                        case "convex": Convex = x != 0; break;
                        case "usetex": UseTex = x != 0; break;
                        case "crop": Crop = x != 0; break;
                        case "yardruns": YardRuns = x != 0; break;
                        case "yardsprites": YardSprites = x != 0; break;
                        case "camlite": CamLite = x != 0; break;
                        case "stagedopen": StagedOpen = x != 0; break;
                        case "covers": Covers = x != 0; break;
                        case "gpunoise": GpuNoise = x != 0; break;
                        case "bootsettle": BootSettle = x != 0; if (!BootSettle) SquishSquad.Creatures.Js.RigHost.SettleMs = 0; break;   // (the boot's thread may have started)
                        case "packs": Packs = x != 0; SquishSquad.Creatures.Js.Natives.Pack = Packs; break;
                        case "gpuwarm": GpuWarm = x != 0; break;
                        case "regions": Regions = x != 0; break;
                        case "flatgpu": FlatGpu = x != 0; break;
                        case "shapecores": ShapeCoresMode = (int)x; break;
                        case "shapenice": ShapeNice = (int)x; break;
                        case "housenice": HouseNice = (int)x; break;
                        case "slicework": SliceWork = System.Math.Max(0.1, x) * 1e6; break;
                        case "rignice": RigNice = (int)x; break;
                        case "memoryless": Memoryless = x != 0; break;
                        case "batch": Batch = x != 0; break;
                        case "houseroom": HouseRoom = v.Trim(); break;
                        case "unlock": Unlock = v.Trim(); break;
                        case "clubplay": ClubPlay = v.Trim(); break;
                        case "machinebot": MachineBot = x != 0; break;
                        case "unlockat": UnlockAt = x; break;
                        case "unlockrepeat": UnlockRepeat = x != 0; break;
                        case "hide": Hide = v.Split(new[] { ',' }, System.StringSplitOptions.RemoveEmptyEntries); for (int i = 0; i < Hide.Length; i++) Hide[i] = Hide[i].Trim(); break;
                    }
                }
                ShapeHooks();
                Debug.Log($"[PerfLab] filters {Filters}, masks {Masks}, in place {InPlace}, creatures {Creatures}, scale {Scale}, msaa {Msaa}, log {Log}, fps {Fps}, hide {string.Join(",", Hide)}");
            }
            catch (System.Exception e) { Debug.LogWarning("[PerfLab] " + e.Message); }
        }
    }
}
