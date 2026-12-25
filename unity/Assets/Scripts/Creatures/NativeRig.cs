// A creature animated natively: the app's own rig code (rive-rig.js, rive-generic.js, the defs and move files, with
// the browser stand-in it runs on), compiled to C# by tools/unity/rig/jsc.mjs (Creatures/Js, Creatures/Js/Gen) and run
// in Unity as it runs in the app's page: every creature, every move, the same frames (tools/unity/rig-test checks them
// against the JS, markup for markup). No JS engine, no recordings.
//
// One clock for every creature on screen (the page's virtual clock: performance.now, timers, requestAnimationFrame),
// moved by one step per Unity frame: the time since the last, at least 12 ms and at most 50 ms. The creature
// art the rig fetches (the Tripo creatures' outlines) comes from Resources/Rig/files.bytes (tools/unity/rig/bundle.mjs).
// Each frame is the creature's node tree, read straight from the rig's elements (RigTree: no SVG text), which
// CreatureView compiles and draws; FrameAt still gives the markup (the result card's first measure, the tests).
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using SquishSquad.Creatures.Js;
using UnityEngine;

namespace SquishSquad.Creatures
{
    public sealed class NativeRig : IRigFrames, IRigTree, IHouseRig, IRigHold, IDisposable
    {
        static bool _failed;
        static JsObject _files;
        static int _lastFrame = -1;
        static double _clockMs, _t0 = -1;
        /// <summary>The realm's clock held: Advance skips its step and drops the time meanwhile, so none of it jumps in
        /// when it resumes (the yard games' loading cover holds a game's play while its world pre-draws under it).</summary>
        public static bool ClockHeld;
        /// <summary>The time the rig took last Unity frame (ms): its clock step and every creature's markup.</summary>
        public static double LastFrameMs { get; private set; }
        static double _spent;

        readonly int _id;
        readonly string _key;
        string _last;
        bool _gone;

        NativeRig(int id, string key) { _id = id; _key = key; }
        public string Key => _key;

        /// <summary>Whether the rig runs (its scripts run once: waits for them if they're still running).</summary>
        public static bool Ready() => Boot();
        /// <summary>The rig's scripts are still running on their thread (Ready would wait for them).</summary>
        public static bool Booting { get { if (_boot == null && !_failed && !RigHost.Booted) Prewarm(); return _boot != null && _boot.IsAlive; } }

        // the scripts run once, on a worker thread as the app starts (they take a moment: the house and the menu need
        // the rig at once); Boot waits for it. Nothing else touches the rig until it's done.
        static System.Threading.Thread _boot;
        static bool _bootOk;
        static long _bootMs;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Prewarm()
        {
            // the house's runtime drawings (House/HouseDraw.cs): the house's scripts are in the same compiled realm; the
            // first call waits for the boot
            // (timed: the house's drawings made by the rig's realm, and how much of that was waiting for the rig's thread;
            //  its drawings kept on the device: HouseDrawCache)
            HouseDrawCache.Init();
            SquishSquad.House.HouseDraw.Eval ??= js =>
            {
                if (HouseDrawCache.TryGet(js, out var kept)) return kept;
                if (!Boot()) return null;
                long t0 = SquishSquad.App.PerfLog.Mark(), w0 = RigThread.WaitedTicks;
                string r = null;
                try { return r = RigHost.HouseEval(js); }
                finally
                {
                    HouseDrawCache.Put(js, r);
                    SquishSquad.App.PerfLog.Add("house: js drawing", t0);
                    SquishSquad.App.PerfLog.AddMs("house: js drawing waiting for the rig", (RigThread.WaitedTicks - w0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency);
                }
            };
            RigHost.HouseError ??= (n, e) => Debug.LogWarning("[HouseDraw] " + n + ": " + (e is JsThrow ? e.Message : e.ToString()));
            if (_boot != null || RigHost.Booted) return;
            LoadFiles();
            // the yard games' saved bests, for the realm's localStorage (tools/unity/rig/yard-host.js reads them as a file
            // before yard-games.js does); PlayerPrefs only answers on this thread
            try { _yardSave = PlayerPrefs.GetString("yardgames.v1", null); } catch (Exception) { _yardSave = null; }
            _boot = new System.Threading.Thread(() =>
            {
                var t = System.Diagnostics.Stopwatch.StartNew();
                RigHost.SettleMs = SquishSquad.App.PerfLab.BootSettle ? 64 : 0;
                Natives.Pack = SquishSquad.App.PerfLab.Packs;
                try { _bootOk = RigHost.Boot(ReadFile); } catch (Exception) { _bootOk = false; }
                _bootMs = t.ElapsedMilliseconds;
            }, 16 << 20) { IsBackground = true, Name = "rig boot" };
            _boot.Start();
        }

        static bool Boot()
        {
            if (_failed) return false;
            if (_boot == null) Prewarm();
            if (_boot != null)
            {
                _boot.Join();
                _boot = null;
                Rt.OnHostError = e => Debug.LogWarning("[NativeRig] " + e);
                foreach (var e in RigHost.BootErrors) Debug.LogWarning("[NativeRig] " + e);
                if (!_bootOk) { _failed = true; Debug.LogWarning("[NativeRig] the rig didn't start: playing the recordings"); return false; }
                Debug.Log($"[NativeRig] the rig's scripts ran in {_bootMs} ms; {Natives.PackedTracks} move tracks packed ({Natives.PackedKeys} keyframes)");
                if (!SquishSquad.App.PerfLab.Guard) RigHost.Unguard();
                RigStage.IdleHolds = SquishSquad.App.PerfLab.Holds;
                if (SquishSquad.App.PerfLab.JsProf) SquishSquad.App.PerfLab.JsProfOn();
                if (SquishSquad.App.PerfLab.BigCore) Debug.Log("[Perf] the rig's thread: " + RigThread.Run<string>(SquishSquad.App.Cores.PinToBig));
                if (SquishSquad.App.PerfLab.RigNice != 0) { var nl = RigThread.Run<string>(() => SquishSquad.App.Cores.Nice(SquishSquad.App.PerfLab.RigNice)); if (SquishSquad.App.PerfLab.Log) Debug.Log("[Perf] the rig's thread: " + nl); }
                FrameDrivers();
            }
            return RigHost.Booted;
        }

        static byte[] _filesGz;
        static void LoadFiles()
        {
            if (_filesGz != null || _files != null) return;
            var asset = Resources.Load<TextAsset>("Rig/files");
            _filesGz = asset != null ? asset.bytes : Array.Empty<byte>();
            if (asset != null) Resources.UnloadAsset(asset);
        }

        static string _yardSave;

        // the files the rig fetch()es, from the bundle (no network: the app's fetch of its own files)
        static string ReadFile(string path)
        {
            if (path == "local/yardgames.v1") return _yardSave;
            if (_files == null)
            {
                string json = "{}";
                if (_filesGz != null && _filesGz.Length > 0)
                {
                    using (var gz = new GZipStream(new MemoryStream(_filesGz), CompressionMode.Decompress))
                    using (var r = new StreamReader(gz, Encoding.UTF8)) json = r.ReadToEnd();
                }
                _files = Rt.Invoke(Rt.G("JSON"), "parse", json).O as JsObject ?? Rt.NewObj(0);
                _filesGz = null;
            }
            return _files.GetOwn(path, out var v) && v.O is string s ? s : null;
        }

        /// <summary>The creature mounted on the rig, or null when the rig can't run (the caller falls back).</summary>
        public static NativeRig Create(string key)
        {
            if (string.IsNullOrEmpty(key) || !Boot()) return null;
            LoadFiles();
            try { return new NativeRig(RigHost.Mount(key), key); }
            catch (Exception e) { Debug.LogWarning("[NativeRig] mount " + key + ": " + e.Message); return null; }
        }

        // ---- rigs mounted while the frames go on (2026-11-30) ----
        // a mount is 20-60 ms of the rig's thread on the A15 (the house's squad, a room's: 100-240 ms in one frame): handed
        // over as a long call (RigThread.PostLong), one at a time, its rig given once it's there (FrameBegin)
        sealed class Later { public string Key; public Action<NativeRig> Done; public int Id; public Exception Error; public volatile bool Ready; public bool Out; public Action<int> Pose; public Action<string> Still; public string Svg; }
        static readonly List<Later> _later = new List<Later>();
        /// <summary>The creature mounted on the rig's thread, the frames going on; `done` gets it (null: the rig can't run)
        /// at a frame's LateUpdate, the creatures in the order they were asked.</summary>
        public static void CreateLater(string key, Action<NativeRig> done)
        {
            if (string.IsNullOrEmpty(key) || !Boot() || _frames == null || !Application.isPlaying) { done(Create(key)); return; }
            LoadFiles();
            _later.Add(new Later { Key = key, Done = done });
        }
        /// <summary>A creature's still, made on the rig's thread while the frames go on (a games page's posters): mounted,
        /// posed (`pose`, on the rig's thread, given its id), drawn and let go; `done` gets its svg (null: it can't) at a
        /// frame's LateUpdate.</summary>
        public static void StillLater(string key, Action<int> pose, Action<string> done)
        {
            if (string.IsNullOrEmpty(key) || !Boot() || _frames == null) { done(null); return; }
            LoadFiles();
            _later.Add(new Later { Key = key, Pose = pose, Still = done });
        }
        static void StepLater()
        {
            while (_later.Count > 0)
            {
                var l = _later[0];
                if (!l.Out)
                {
                    if (RigThread.Busy) return;
                    l.Out = true;
                    RigThread.PostLong(() =>
                    {
                        try
                        {
                            l.Id = RigHost.Mount(l.Key);
                            if (l.Still != null) try { l.Pose(l.Id); l.Svg = RigHost.Svg(l.Id); } finally { RigHost.Unmount(l.Id); }
                        }
                        catch (Exception e) { l.Error = e; }
                        finally { l.Ready = true; }
                    });
                    return;
                }
                if (!l.Ready) return;
                _later.RemoveAt(0);
                if (l.Still != null)
                {
                    if (l.Error != null) Debug.LogWarning("[NativeRig] still " + l.Key + ": " + l.Error.Message);
                    try { l.Still(l.Svg); } catch (Exception e) { Debug.LogWarning("[NativeRig] " + e); }
                    return;
                }
                NativeRig rig = null;
                if (l.Error != null) Debug.LogWarning("[NativeRig] mount " + l.Key + ": " + l.Error.Message);
                else try { rig = new NativeRig(l.Id, l.Key); } catch (Exception e) { Debug.LogWarning("[NativeRig] mount " + l.Key + ": " + e.Message); }
                try { l.Done(rig); } catch (Exception e) { Debug.LogWarning("[NativeRig] " + e); }
                return;   // (its picture made this frame: the next mount at the next)
            }
        }

        /// <summary>Moves the one clock to now (at most once a Unity frame): what runs on it without a creature on screen
        /// asking for its frame (the yard games' loop: Games/Yard/YardJs). False when the rig can't run.</summary>
        public static bool Tick()
        {
            if (!Boot()) return false;
            Advance();
            return true;
        }

        // the one clock: one step per Unity frame, as a browser's requestAnimationFrame: the time since the last step, at
        // least MinStep, at most MaxStep (the rig clamps its own steps at 50 ms too), the rest dropped. It used to catch
        // up in 16 ms steps (up to 250 ms): once a frame took longer than its steps, the next ran more of them and was
        // slower still (the Editor, Hop's result card: 15 steps a frame, 4 fps). MinStep 12, not 16: Unity's frame times
        // wobble about 16.7 ms at 60 Hz, and a frame at 15.9 got no step and the next a double one, a hitch in the
        // fastest moves (the hopper's jump); at 12 every 60 Hz frame steps, and 90 / 120 / 144 Hz step every other frame
        // (22 / 16.7 / 13.9 ms, evenly).
        const double MinStep = 12, MaxStep = 50;

        // In play mode the step runs on the rig thread while Unity draws: early in LateUpdate (RigFrameBegin) every
        // creature on screen reads its frame, the step is posted, the views draw what they read, and the main thread
        // waits for the step at the end of LateUpdate (RigFrameEnd), so the realm is idle again for the next frame's
        // Update (the games' calls, the stage's reads). What's drawn is the frame before the step: one frame behind.
        static GameObject _frames;
        static double _due;
        static long _stepTicks;
        static void FrameDrivers()
        {
            if (_frames != null || !Application.isPlaying) return;
            _frames = new GameObject("rig frame");
            UnityEngine.Object.DontDestroyOnLoad(_frames);
            _frames.AddComponent<RigFrameStart>();
            _frames.AddComponent<RigFrameBegin>();
            _frames.AddComponent<RigFrameEnd>();
            RigThread.PostError ??= e => Debug.LogWarning("[NativeRig] frame: " + e.Message);
        }

        // PerfLab overlap=1: the step's job also reads the next frame's trees (and starts their shapes) on the rig's thread,
        // into each view's second set (CreatureView.ReadNext), and isn't waited for at the end of LateUpdate but when the
        // next frame starts (RigFrameStart: before every Update): it runs while the creatures draw, Unity renders, the
        // vsync is waited for. (2026-11-27, Squish Hop on the A15: the step ~11 ms, only ~5.5 ms of it under the draws.)
        static (CreatureView v, float t)[] _next = new (CreatureView, float)[8];
        static int _nextN;
        static double _jobStep;
        static long _readTicks;
        static double _stepCpu;   // (the step's CPU time on the rig's thread, ms: its wall time less the time it waited for a core)
        static Action _job;
        static bool _afterLong;
        static int _stepSeq = -1;   // (RigThread.LongSeq of the step posted long: the long call running is that step)

        /// <summary>The frame's start (RigFrameStart, PerfLab overlap): the step and reads posted last frame are done, so
        /// the frame's calls into the realm and its views find them so.</summary>
        static long _frameT0, _beginT; static double _rest = 4;
        // how long this frame can wait for the step: what's left of it after what the rest of it took lately and Unity's own
        // rendering
        internal static double MayWait()
        {
            if (_frameT0 == 0) return 0;
            double ms = (System.Diagnostics.Stopwatch.GetTimestamp() - _frameT0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
            return Math.Max(0, Math.Min(8, 16.7 - 4 - ms - _rest));
        }
        /// <summary>(Before every Update) the frame begins.</summary>
        internal static void FrameMark() => _frameT0 = System.Diagnostics.Stopwatch.GetTimestamp();
        internal static void FrameStart() => Waits();
        static void Waits()
        {
            if (!RigThread.Pending || RigThread.Busy) return;   // (a long call: not waited for, RigThread.PostLong)
            RigThread.Wait();
            Waited();
        }
        // the posted step is done (waited for here, or by the frame's first call into the realm): its times, once
        static bool _stepTimed = true;
        static long _waited0;
        static void Waited()
        {
            double k = 1000.0 / System.Diagnostics.Stopwatch.Frequency;
            long w = RigThread.WaitedTicks;
            if (w != _waited0) { SquishSquad.App.PerfLog.AddMs("waiting for the step", (w - _waited0) * k); _waited0 = w; }
            if (_stepTimed) return;
            _stepTimed = true;
            SquishSquad.App.PerfLog.AddMs("rig step (its thread)", _stepTicks * k);
            SquishSquad.App.PerfLog.AddMs("rig step cpu (its thread)", _stepCpu);
            SquishSquad.App.PerfLog.AddMs("creature frames read (its thread)", _readTicks * k);
        }

        // PerfLab latewait (on by default; 2026-11-27, Squish Hop on the A15): the step posted in LateUpdate isn't waited
        // for when the next frame starts but at that frame's LateUpdate (or by the first call into the realm before it),
        // so it has the whole frame, not the time to the next Update: a game hands what needs the step done (its stage's
        // read and placing, its calls to the page) to AfterStep, which runs them then, in order, before the next step.
        static readonly List<Action> _afterStep = new List<Action>(), _running = new List<Action>();
        /// <summary>Runs `a` once the step running now is done: at this frame's LateUpdate start (NativeRig.FrameBegin),
        /// before the next step is posted; now when steps aren't run that way.</summary>
        public static void AfterStep(Action a)
        {
            if (!SquishSquad.App.PerfLab.LateWait || !SquishSquad.App.PerfLab.Overlap || _frames == null) { a(); return; }
            if (_afterStep.Count > 0 && _afterStep.Contains(a)) return;   // (the step runs on past this frame: a game's read asked again each frame, once)
            _afterStep.Add(a);
        }
        static bool _runningAfter;
        static void RunAfterStep()
        {
            if (_afterStep.Count == 0) return;
            _running.AddRange(_afterStep); _afterStep.Clear();
            _runningAfter = true;
            long t0 = SquishSquad.App.PerfLog.Mark();
            for (int i = 0; i < _running.Count; i++)
            {
                // (one of them handed over a long call, a game's cast: the rest wait for it, in order)
                if (RigThread.Busy) { _afterStep.InsertRange(0, _running.GetRange(i, _running.Count - i)); break; }
                try { _running[i](); }
                catch (Exception e) { Debug.LogWarning("[NativeRig] after the step: " + e); }
            }
            _running.Clear();
            _runningAfter = false;
            SquishSquad.App.PerfLog.Add("after the step (games' stage reads, calls)", t0);
        }

        /// <summary>This frame draws on with the creatures' last pictures: the step posted the frame before is still running
        /// (2026-11-30: a frame waited for it, so one late step was a missed vsync for the whole screen; now the creatures
        /// alone show the same picture once more, and the step after it covers both frames' time).</summary>
        public static bool Skipping { get; private set; }
        static int _skips;
        const int MaxSkips = 3;   // (then it's waited for: something is wrong, or a game's calls must get through)

        /// <summary>The step (which reads the views' next frames) may be running on the rig's thread now: not another long call.</summary>
        internal static bool StepRunning => RigThread.Pending && (!RigThread.Busy || RigThread.LongSeq == _stepSeq);

        internal static void FrameBegin()
        {
            Skipping = false;
            // a long call runs on the rig's thread (RigThread.PostLong: a game's first cast): no step, no reads till it's
            // done, the creatures on screen keep their pictures (the clock's time meanwhile is dropped, as when behind)
            if (RigThread.Busy) { _afterLong |= RigThread.LongSeq != _stepSeq; Advance(); return; }
            bool overlap = SquishSquad.App.PerfLab.Overlap;
            // (2026-11-30: waited for while the frame has the time: a step that needs 1-3 ms more is this frame's motion, 60 times a
            //  second; not waited for, the creatures and a yard game's world moved 36 times a second under a 60 fps counter)
            if (overlap && SquishSquad.App.PerfLab.SkipLate && SquishSquad.App.PerfLab.LateWait && RigThread.Running && _skips < MaxSkips && !RigThread.WaitFor(MayWait()))
            {
                _skips++; Skipping = true;
                SquishSquad.App.PerfLog.AddMs("frames whose step was late", 1);
                Advance();
                return;
            }
            _skips = 0;
            if (overlap) { Waits(); Waited(); }   // (the step's times also when the frame's first call waited for it)
            _beginT = System.Diagnostics.Stopwatch.GetTimestamp();
            RunAfterStep();
            if (!RigThread.Busy) StepLater();
            if (RigThread.Busy) { _afterLong |= RigThread.LongSeq != _stepSeq; Advance(); return; }
            if (_failed || !RigHost.Booted) return;
            if (overlap)
            {
                var live = CreatureView.Live;
                for (int i = 0; i < live.Count; i++) live[i].TakeNext();
            }
            Advance();
            long t0 = SquishSquad.App.PerfLog.Mark();
            var views = CreatureView.Live;
            // (most were read at the end of the last frame, FrameEnd: these are the ones that came on screen since)
            for (int i = 0; i < views.Count; i++) if (!views[i].Prefetched) views[i].Prefetch();
            SquishSquad.App.PerfLog.Add("creature frames read", t0);
            if (_due <= 0) return;
            double step = _due; _due = 0;
            if (overlap)
            {
                _nextN = 0;
                for (int i = 0; i < views.Count; i++)
                    if (views[i].WantsNext(out float t))
                    {
                        if (_nextN == _next.Length) Array.Resize(ref _next, _nextN * 2);
                        _next[_nextN++] = (views[i], t);
                    }
                _jobStep = step;
                _job ??= () =>
                {
                    long a = System.Diagnostics.Stopwatch.GetTimestamp();
                    bool timed = SquishSquad.App.PerfLog.On;   // (its CPU time only for the log: two clock calls)
                    double c0 = timed ? SquishSquad.App.Cores.ThreadCpuMs() : 0;
                    RigHost.Frame(_jobStep);
                    _stepCpu = timed ? SquishSquad.App.Cores.ThreadCpuMs() - c0 : 0;
                    long b = System.Diagnostics.Stopwatch.GetTimestamp();
                    for (int i = 0; i < _nextN; i++) { _next[i].v.ReadNext(_next[i].t); _next[i] = default; }
                    _stepTicks = b - a; _readTicks = System.Diagnostics.Stopwatch.GetTimestamp() - b;
                    if (SquishSquad.App.PerfLab.Log) { int core = SquishSquad.App.Cores.Now(); if (core >= 0 && core < 16) SquishSquad.App.PerfLab.RigCores[core]++; }
                };
                // (the step right after a long call, the new rigs' first frames: 0.2 s for Squish Sort's deal, is one too)
                // (only that one: while it runs the frames go on, and the step after it is an ordinary one again)
                if (_afterLong) { _afterLong = false; RigThread.PostLong(_job); _stepSeq = RigThread.LongSeq; } else RigThread.Post(_job);
                _stepTimed = false;
                return;
            }
            RigThread.Post(() =>
            {
                long a = System.Diagnostics.Stopwatch.GetTimestamp();
                RigHost.Frame(step);
                _stepTicks = System.Diagnostics.Stopwatch.GetTimestamp() - a;
                if (SquishSquad.App.PerfLab.Log) { int core = SquishSquad.App.Cores.Now(); if (core >= 0 && core < 16) SquishSquad.App.PerfLab.RigCores[core]++; }
            });
            // (allocparts=1 overlap=0: the step alone, so its bytes and each main-thread part's are their own)
            if (SquishSquad.App.PerfLab.AllocParts) { long ts = SquishSquad.App.PerfLog.Mark(); RigThread.Wait(); SquishSquad.App.PerfLog.Add("rig step alone", ts); }
        }

        internal static void FrameEnd()
        {
            if (_beginT != 0) { double r = (System.Diagnostics.Stopwatch.GetTimestamp() - _beginT) * 1000.0 / System.Diagnostics.Stopwatch.Frequency; _rest += (r - _rest) * (r > _rest ? 0.3 : 0.05); _beginT = 0; }
            if (SquishSquad.App.PerfLab.Overlap || RigThread.Busy) return;   // (waited for when the next frame starts)
            if (RigThread.Pending)
            {
                long t0 = SquishSquad.App.PerfLog.Mark();
                RigThread.Wait();
                SquishSquad.App.PerfLog.Add("waiting for the step", t0);
                SquishSquad.App.PerfLog.AddMs("rig step (its thread)", _stepTicks * 1000.0 / System.Diagnostics.Stopwatch.Frequency);
            }
            // the next frame's trees, read now that the step is done (the frame the next LateUpdate draws, as when they
            // were read at its start), so the shape threads make them while Unity draws this frame, waits for the vsync
            // and runs the next Update, and the views find them made. Read at the next frame's start, the main thread
            // waited for them: 6.6 ms a frame of the A15's intro (2026-11-27). (A game's DOM change in Update shows a
            // frame later than it did.)
            if (_failed || !RigHost.Booted) return;
            long t1 = SquishSquad.App.PerfLog.Mark();
            var views = CreatureView.Live;
            for (int i = 0; i < views.Count; i++) views[i].Prefetch(true);
            SquishSquad.App.PerfLog.Add("creature frames read", t1);
        }

        static void Advance()
        {
            if (Time.frameCount == _lastFrame) return;
            _lastFrame = Time.frameCount;
            LastFrameMs = _spent; _spent = 0;
            // (2026-11-29: timed only for PerfLog, LastFrameMs's only reader; a Stopwatch object was made here and in
            //  each creature's frame read, every frame, in release builds too)
            long sw = SquishSquad.App.PerfLog.Mark();
            double now = Time.unscaledTimeAsDouble * 1000;
            if (_t0 < 0) _t0 = now;
            double target = now - _t0, dt = target - _clockMs;
            if (ClockHeld) { _clockMs = target; Spent(sw); return; }   // (held: no step, the frame's time dropped)
            if (dt >= MinStep)
            {
                double step = Math.Min(dt, MaxStep);
                if (_frames != null) _due = Math.Min(MaxStep, _due + step);   // FrameBegin posts it, once the frames are read
                else
                {
                    try { RigThread.Run(() => RigHost.Frame(step)); }
                    catch (Exception e) { Debug.LogWarning("[NativeRig] frame: " + e.Message); }
                }
                _clockMs = step < dt ? target : _clockMs + step;   // (behind: no catching up)
            }
            Spent(sw);
        }

        public string FrameAt(float seconds)
        {
            if (_gone) return _last;
            try
            {
                Advance();
                long sw = SquishSquad.App.PerfLog.Mark();
                var svg = RigHost.Svg(_id);
                Spent(sw);
                if (svg != null) _last = svg;
            }
            catch (Exception e) { Debug.LogWarning("[NativeRig] frame: " + e.Message); }
            return _last;
        }

        /// <summary>The frame as the vector code's node tree, straight from the rig (no markup): what CreatureView draws.</summary>
        public SquishSquad.Vector.SvgNode TreeAt(float seconds)
        {
            if (_gone) return null;
            try
            {
                if (!RigThread.On) Advance();   // (the rig's thread: the step's reads ahead, PerfLab overlap; Advance is Unity's)
                long sw = SquishSquad.App.PerfLog.Mark();
                var tree = (_trees ??= new RigTreeRing()).Next();
                var t = RigThread.Run(() => tree.Build(RigHost.SvgElement(_id)));
                Spent(sw);
                return t;
            }
            catch (Exception e) { Debug.LogWarning("[NativeRig] frame: " + e.Message); return null; }
        }
        RigTreeRing _trees;
        static void Spent(long t0) { if (t0 != 0) _spent += (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency; }

        // (2026-11-30) what's only told to the rig doesn't wait for a long call running on its thread (a friend's mount, a house
        // room's drawings: RigThread.PostLong): it's told once that's done, in order, before the next step
        void Tell(Action a)
        {
            if (_gone) return;
            // (the running step too: ~5-40 ms when a frame's calls come while it runs; a frame later at most, in the order told)
            if ((RigThread.Running || _afterStep.Count > 0) && !RigThread.On && _frames != null && !_runningAfter) { _afterStep.Add(() => { if (!_gone) a(); }); return; }
            a();
        }

        public void Play(string move) => Tell(() =>
        {
            try { RigHost.Play(_id, move); }
            catch (Exception e) { Debug.LogWarning("[NativeRig] play " + move + ": " + e.Message); }
        });

        /// <summary>The walk's / the result card's channels for this frame (rive-rig's ext, replacing the last ones).</summary>
        public void Ext(IDictionary<string, double> e)
        {
            if (RigThread.Running && !_gone) e = new Dictionary<string, double>(e);   // (the caller's changes meanwhile)
            Tell(() => { try { RigHost.Ext(_id, e); } catch (Exception ex) { Debug.LogWarning("[NativeRig] ext: " + ex.Message); } });
        }
        /// <summary>Turns the creature (degrees: 0 faces you, 180 away, 90 right): the rig's spinOff.</summary>
        public void Yaw(double deg)
        {
            if (deg == _yaw) return;   // (the menu's walk asks every frame)
            _yaw = deg;
            Tell(() => { try { RigHost.Yaw(_id, deg); } catch (Exception) { } });
        }
        double _yaw = double.NaN;
        /// <summary>Something hugged in its paws, drawn by the rig where they are (RigHost.Hug; null: put away).</summary>
        public void Hug(string body) => Tell(() => { try { RigHost.Hug(_id, body); } catch (Exception ex) { Debug.LogWarning("[NativeRig] hug: " + ex.Message); } });
        /// <summary>The rig's idle fidgets on (standing free in the house) or off.</summary>
        public void Fidgets(bool on) => Tell(() => { try { RigHost.Fidgets(_id, on); } catch (Exception) { } });
        /// <summary>No ticks while nothing shows it (CreatureView: its view hidden), or ticking again.</summary>
        public void Hold(bool on)
        {
            if (_gone || on == _held || !SquishSquad.App.PerfLab.Holds) return;
            _held = on;
            if (SquishSquad.App.PerfLab.Log) Debug.Log($"[Perf] rig {_key} #{_id} {(on ? "held" : "ticking")}");
            Tell(() => { try { RigHost.Hold(_id, on); } catch (Exception) { } });
        }
        bool _held;
        /// <summary>Whether the rig is in one of its idle fidgets now (the house's fidg).</summary>
        public bool InFidget() { try { return !_gone && !RigThread.Busy && RigHost.InFidget(_id); } catch (Exception) { return false; } }
        /// <summary>The states the rig went into since the last call (the house's onRig).</summary>
        public string[] Events() { try { return _gone || RigThread.Busy ? Array.Empty<string>() : RigHost.Events(_id); } catch (Exception) { return Array.Empty<string>(); } }

        /// <summary>tools/rig/walk.html's step: the Squad House's walk on the rig, `w` its weight, `spin` the way it goes.</summary>
        public void WalkStep(double w, double dt, double spin) => Tell(() => { try { RigHost.Native("walkStep", _id, _key, w, dt, spin); } catch (Exception) { } });
        /// <summary>A particle burst (tools/rig/result.html burst()): at the rig's own spot `at` (eyeL...) or at x, y.</summary>
        public void Emit(string kind, string at, double x, double y, int n) => Tell(() => { try { RigHost.Native("emit", _id, kind, at != null ? (V)at : V.Null, x, y, n); } catch (Exception) { } });
        /// <summary>The menu's walk to the Game Park and back (menu.js enterPark / leavePark): started, then each frame.</summary>
        public void ParkStart(bool enter) => Tell(() => { try { RigHost.Native("parkStart", _id, _key, enter); } catch (Exception) { } });
        public void ParkStep(double ms) => Tell(() => { try { RigHost.Native("parkStep", _id, ms); } catch (Exception) { } });
        /// <summary>A pointer on the creature (x, y in its 0-100 box): what the page's touch does to the rig (a poke, a squeeze).</summary>
        /// <summary>Squish 2D (2026-12-15): a held finger's squish follows it over the body (that spot's hold move, the dent
        /// under the finger) and a sideways rub never spins the creature (rive-rig.js I.follow).</summary>
        public void Follow(bool on) => Tell(() => { try { RigHost.Native("follow", _id, on); } catch (Exception) { } });
        public void Pointer(string type, double x, double y) => Tell(() => { try { RigHost.Native("pointer", _id, type, x, y); } catch (Exception) { } });
        /// <summary>The intro's squish (intro.js): the rig squeezes at once, as a held press (it lets go on the pointer up).</summary>
        /// <summary>Looks at x, y on its 0-100 box (on) or about on its own again (RigHost.Gaze: no garbage, for each frame;
        /// asked after the rig's step: the feeding game's FeedScreen.Gaze).</summary>
        public void Gaze(bool on, double x, double y) { if (!_gone) try { RigHost.Gaze(_id, on, x, y); } catch (Exception) { } }

        public void Press() => Tell(() => { try { RigHost.Native("press", _id); } catch (Exception) { } });
        /// <summary>The rig's light (rive-rig ctl.light: the scene's, as JSON; null for its own).</summary>
        public void Light(string json) => Tell(() => { try { RigHost.Native("light", _id, json != null ? (V)json : V.Null); } catch (Exception) { } });
        /// <summary>The creature's moves, as the zip's All Creatures Animations page lists them (native-host.js moves):
        /// one line each, "G\t&lt;group&gt;" then its "M\t&lt;move&gt;\t&lt;name&gt;". Empty when the rig can't say.</summary>
        public string MoveList() { if (_gone) return ""; try { var v = RigHost.Native("moves", _key); return v.O as string ?? ""; } catch (Exception e) { Debug.LogWarning("[NativeRig] moves: " + e.Message); return ""; } }
        /// <summary>Plays one of MoveList's moves (a House move goes on into the next, a walk walks on the spot).</summary>
        public void PlayMove(string move) { if (move != null) Tell(() => { try { RigHost.Native("playMove", _id, _key, move); } catch (Exception e) { Debug.LogWarning("[NativeRig] play " + move + ": " + e.Message); } }); }
        /// <summary>The move it's in now (a walk's own key while it walks; the rig's state otherwise).</summary>
        public string MoveNow() { if (_gone) return null; try { return RigHost.Native("moveNow", _id).O as string; } catch (Exception) { return null; } }
        /// <summary>Squish 2D's anger (RigHost.HoldState): 0 no hold, 1 holding a spot, 2 held too long and broken free.
        /// Ask it after the step (AfterStep): it waits for a step that's running.</summary>
        public int HoldState() { if (_gone || RigThread.Busy) return 0; try { return RigHost.HoldState(_id); } catch (Exception) { return 0; } }
        /// <summary>The finger moved on: the held-too-long clock starts over (RigHost.Calm).</summary>
        public void Calm() { if (!_gone) Tell(() => { try { RigHost.Calm(_id); } catch (Exception) { } }); }
        /// <summary>A border look of its own (0-4) whatever config/roster says (RigLooks): the yard posters' 3.</summary>
        public void Look(int n) => Tell(() => { try { RigHost.Native("look", _id, n); } catch (Exception) { } });

        internal int Id => _id;

        public void Dispose()
        {
            if (_gone) return;
            _gone = true;
            try { RigHost.Unmount(_id); } catch (Exception) { /* as the app */ }
        }
    }
}
