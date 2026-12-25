// The realm's own thread: every call into the compiled scripts runs on it, with a big stack. Some compiled functions
// are huge (rive-generic.js's biggest closure is ~370 KB of IL with ~2,600 locals), and an unoptimized JIT gives each
// its own wide frame: Mittens' mount alone needs 256-512 KB of stack under .NET's debug JIT, more under the Editor's
// Mono, and Unity's main thread has 1 MB (Unity.exe), so the first mount overflowed it and took the Editor's scripting
// down with it. The boot already ran on a 16 MB thread (NativeRig.Prewarm); this is the same for everything after it.
//
// The caller waits while the call runs, so the realm is still only ever on one thread at a time; a call made from the
// rig thread itself (a callback into the host that calls back in) runs inline. Exceptions come back to the caller as
// they were thrown. Post hands over a call without waiting (the clock's step, while Unity draws the frames read before
// it: Creatures/NativeRig.FrameBegin / FrameEnd); the next Run, Post or Wait waits for it first, so the realm is still
// never touched by two threads at once. Unity-free (the tests drive it with plain dotnet the same way).
using System;
using System.Runtime.ExceptionServices;
using System.Threading;

namespace SquishSquad.Creatures.Js
{
    public static class RigThread
    {
        /// <summary>The rig thread's stack (a reservation: only the pages it touches are used).</summary>
        public const int StackBytes = 64 << 20;

        static readonly object Gate = new object();
        static readonly SemaphoreSlim Go = new SemaphoreSlim(0), Done = new SemaphoreSlim(0);
        static Thread _thread;
        static Action _job;
        static ExceptionDispatchInfo _error;
        static bool _pending;
        [ThreadStatic] static bool _onRig;

        /// <summary>What a posted call threw (it has no caller to throw to).</summary>
        public static Action<Exception> PostError;

        /// <summary>Whether this is the rig thread.</summary>
        public static bool On => _onRig;

        /// <summary>Runs `a` on the rig thread and waits for it (inline when already there).</summary>
        public static void Run(Action a)
        {
            if (_onRig) { a(); return; }
            ExceptionDispatchInfo err;
            lock (Gate)
            {
                Finish();
                Begin(a);
                Done.Wait();
                err = _error; _error = null; _job = null;
            }
            err?.Throw();
        }

        /// <summary>Hands `a` to the rig thread and goes on (inline when already there).</summary>
        public static void Post(Action a)
        {
            if (_onRig) { a(); return; }
            lock (Gate)
            {
                Finish();
                Begin(a);
                _pending = true;
            }
        }

        /// <summary>Hands over a long call that Unity shouldn't wait for (2026-11-28: a mini-game's first cast, its rigs'
        /// mounts: Squish Sort's 0.6-0.9 s, one frame on the A15): until it's done, Busy is true, and the frame's own calls
        /// into the realm that can wait their turn (the clock's step, the creatures' reads, the stage's reads and calls:
        /// NativeRig, CreatureView, StageView, the games) skip it, so Unity draws on with what it has. A call that can't
        /// wait (Run) still waits for it.</summary>
        public static void PostLong(Action a)
        {
            if (_onRig) { a(); return; }
            lock (Gate)
            {
                Finish();
                Begin(a);
                _pending = true; _long = true; LongSeq++;
            }
        }
        static volatile bool _long;

        /// <summary>A long call made from another thread than Unity's (2026-11-30: a house room's drawings, made off the main
        /// thread) and waited for there: as PostLong, so Unity's frames go on meanwhile.</summary>
        public static T RunLong<T>(Func<T> f)
        {
            if (_onRig) return f();
            T r = default; Exception err = null;
            using (var done = new ManualResetEventSlim(false))
            {
                PostLong(() => { try { r = f(); } catch (Exception e) { err = e; } finally { done.Set(); } });
                done.Wait();
            }
            if (err != null) ExceptionDispatchInfo.Capture(err).Throw();
            return r;
        }
        /// <summary>(Set on a thread that isn't Unity's, for its life) its calls into the realm go as RunLong's.</summary>
        [ThreadStatic] public static bool Aside;

        /// <summary>A long call (PostLong) is still running.</summary>
        public static bool Busy => _long && Done.CurrentCount == 0;
        /// <summary>How many long calls were posted (which one runs: NativeRig's step or a game's).</summary>
        public static int LongSeq;

        /// <summary>Waits for a posted call to be done.</summary>
        public static void Wait()
        {
            if (_onRig) return;
            lock (Gate) Finish();
        }

        /// <summary>Waits for a posted call for at most `ms`; true: it's done (and its wait over, as Wait's).</summary>
        public static bool WaitFor(double ms)
        {
            if (_onRig) return true;
            lock (Gate)
            {
                if (!_pending) return true;
                long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
                bool done = Done.CurrentCount > 0;
                // (a few ms: looked at again and again, the thread giving its core up between; a timed wait's is 1 ms at best)
                while (!done && (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency < ms)
                {
                    done = Done.Wait(1);
                    if (done) { Done.Release(); break; }
                }
                if (!done) { WaitedTicks += System.Diagnostics.Stopwatch.GetTimestamp() - t0; return false; }
                Finish();
                return true;
            }
        }

        /// <summary>Whether a posted call may still be running.</summary>
        public static bool Pending => _pending;
        /// <summary>Whether a posted call is running now.</summary>
        public static bool Running => _pending && Done.CurrentCount == 0;

        /// <summary>A small read of the realm made on the caller's own thread (2026-11-30: a yard game's frame made ten, each
        /// a hand-off to the rig's thread and back): the posted call is waited for, and the rig's thread has nothing to run
        /// meanwhile, so the realm is still on one thread at a time. Not for the compiled scripts' big functions (the
        /// stack: the top of this file).</summary>
        public static T Here<T>(Func<T> f)
        {
            if (_onRig) return f();
            lock (Gate)
            {
                Finish();
                _onRig = true;
                try { return f(); }
                finally { _onRig = false; JsStrBuf.ReleaseLocals(); }
            }
        }

        // (under Gate)
        static void Begin(Action a)
        {
            if (_thread == null)
            {
                _thread = new Thread(Loop, StackBytes) { IsBackground = true, Name = "rig" };
                _thread.Start();
            }
            _job = a;
            Go.Release();
        }
        /// <summary>Stopwatch ticks callers have spent waiting for posted calls, in all (the [Perf] line's "waiting for
        /// the step": NativeRig, wherever the frame's first call into the realm came).</summary>
        public static long WaitedTicks;
        static void Finish()
        {
            if (!_pending) return;
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            Done.Wait();
            WaitedTicks += System.Diagnostics.Stopwatch.GetTimestamp() - t0;
            _pending = false; _long = false;
            var e = _error; _error = null; _job = null;
            if (e != null) PostError?.Invoke(e.SourceException);
        }

        /// <summary>Runs `f` on the rig thread and gives its value.</summary>
        public static T Run<T>(Func<T> f)
        {
            if (_onRig) return f();
            if (Aside) return RunLong(f);
            T r = default;
            Run(() => { r = f(); });
            return r;
        }

        static void Loop()
        {
            _onRig = true;
            while (true)
            {
                Go.Wait();
                try { _job(); }
                catch (Exception e) { _error = ExceptionDispatchInfo.Capture(e); }
                // (no compiled function is running now: the string locals' lent buffers go back, JsStrBuf.Local, as
                // they do at each frame; screens that call in without the clock stepping, the house's drawings, too)
                JsStrBuf.ReleaseLocals();
                Done.Release();
            }
        }
    }
}
