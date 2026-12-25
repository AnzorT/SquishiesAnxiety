// A screen's pictures drawn over the frames its cover is up (2026-11-30): a level, a map, a hub built and drawn whole in
// one frame is 0.1-0.3 s of the A15's, a freeze. While a stage is on (Open ... Close round the screen's building), the
// pictures its pieces are given wait in a list: their scenes are made on other threads (SceneWorkers), and Step draws a
// few a frame, a big one a slice a frame (BakeJob); the screen's owner keeps its cover (the bones, the loading beat) up
// until Done. What a picture needs is the same, only later: SetSvg's own work, put off.
using System.Collections.Generic;
using UnityEngine;

namespace SquishSquad.Ui
{
    public sealed class PieceStage
    {
        readonly Transform _root;
        readonly List<UiPiece> _list = new List<UiPiece>();
        static readonly List<PieceStage> _open = new List<PieceStage>();

        /// <summary>Pieces under `root` (not those marked NeverStaged) wait from now until Close.</summary>
        public PieceStage(Transform root) { _root = root; _open.Add(this); }

        /// <summary>One for the pictures put on it by hand (UiPiece.SetSvgSoon): a game's, while it's played.</summary>
        public PieceStage() { }

        internal static PieceStage Of(UiPiece p)
        {
            for (int i = 0; i < _open.Count; i++) { var s = _open[i]; if (s._root == null) { _open.RemoveAt(i--); continue; } if (p.transform.IsChildOf(s._root)) return s; }
            return null;
        }
        internal static bool Any => _open.Count > 0;
        internal void Put(UiPiece p) => _list.Add(p);
        /// <summary>`markup` drawn on `p` when there's a frame for it.</summary>
        public void Put1(UiPiece p, string markup, float w, float h, float margin) => p.SetSvgSoon(markup, w, h, margin, this);

        /// <summary>Draws the waiting pictures that are ready, for about `ms` and a slice's work (one at least). True: none
        /// is left.</summary>
        public bool Step(double ms = 5) => Step(ms, SquishSquad.App.PerfLab.SliceWork);
        public bool Step(double ms, double work)
        {
            if (_list.Count == 0) return true;
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            double left = work;
            bool any = false;
            for (int i = 0; i < _list.Count;)
            {
                var p = _list[i];
                if (p == null || !p.Waiting) { _list.RemoveAt(i); continue; }
                double did = p.StepWaiting(left, any);
                if (did < 0) { i++; continue; }   // (not ready, or too much for what's left of the frame)
                any = true; left -= did;
                if (!p.Waiting) _list.RemoveAt(i);
                if (left <= 0 || (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency > ms) break;
            }
            return _list.Count == 0;
        }
        public bool Done => _list.Count == 0;

        /// <summary>No piece waits any more; what still does is let go (its piece keeps the picture it had).</summary>
        public void Drop()
        {
            _open.Remove(this);
            foreach (var p in _list) if (p != null) p.DropWaiting();
            _list.Clear();
        }

        /// <summary>No piece waits any more (what still does is drawn now).</summary>
        public void Close()
        {
            _open.Remove(this);
            foreach (var p in _list) if (p != null) p.DrawWaiting();
            _list.Clear();
        }
    }
}
