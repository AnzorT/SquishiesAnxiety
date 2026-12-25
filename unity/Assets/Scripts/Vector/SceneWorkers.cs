// Two threads that get a picture's scene ready (its markup parsed and compiled, SvgScene) while the screen draws on
// (2026-11-30): a screen's pictures are 5-40 ms of the A15's main thread each, most of it this. Beside the creatures'
// own threads (ShapeWorkers: a frame's shapes, none may wait), at the priority Android gives a thread.
using System;
using System.Collections.Generic;
using System.Threading;

namespace SquishSquad.Vector
{
    public static class SceneWorkers
    {
        static readonly Queue<Action> _jobs = new Queue<Action>();
        static readonly SemaphoreSlim _go = new SemaphoreSlim(0);
        static int _threads;

        /// <summary>Runs `a` on one of the threads, after what was asked before it. `a` mustn't touch Unity, nor throw.</summary>
        public static void Run(Action a)
        {
            lock (_jobs)
            {
                _jobs.Enqueue(a);
                if (_threads < 2) { _threads++; new Thread(Loop, 4 << 20) { IsBackground = true, Name = "scene " + _threads }.Start(); }
            }
            _go.Release();
        }

        static void Loop()
        {
            while (true)
            {
                _go.Wait();
                Action a;
                lock (_jobs) a = _jobs.Dequeue();
                try { a(); } catch (Exception) { /* (the asker sees no result) */ }
            }
        }
    }
}
