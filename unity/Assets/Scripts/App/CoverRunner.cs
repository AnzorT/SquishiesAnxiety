// Plays a screen's exit cover (ScreenViewHost.MakeExitCover, 2026-11-30: the Shop's storefront closing) on its own, so it
// goes on after the screen is gone: its clock starts on its first frame (OPTIMIZATION.md: a loading beat's clock), once
// it's opaque it calls `covered` (the menu closes the screen under it), and when it's over it frees its pieces and goes.
using System;
using SquishSquad.Ui.Screens;
using UnityEngine;

namespace SquishSquad.App
{
    public sealed class CoverRunner : MonoBehaviour
    {
        static int _running;
        /// <summary>An exit cover is playing: what's under it (the menu) takes no touches meanwhile.</summary>
        public static bool Blocking => _running > 0;

        IExitCover _cover;
        ScreenHost _host;
        Action _covered;
        double _t0 = -1;
        bool _done;

        public static CoverRunner Run(Transform parent, IExitCover cover, ScreenHost host, Action covered)
        {
            var go = new GameObject("Exit cover");
            go.transform.SetParent(parent, false);
            var r = go.AddComponent<CoverRunner>();
            r._cover = cover; r._host = host; r._covered = covered;
            _running++;
            return r;
        }

        void Update()
        {
            double now = Time.unscaledTimeAsDouble * 1000;
            if (_t0 < 0) _t0 = now;
            double t = now - _t0;
            _host.Show(_cover.Pieces(t));
            if (!_done && _cover.Covered(t))
            {
                _done = true;
                try { _covered?.Invoke(); } catch (Exception e) { Debug.LogException(e); }
            }
            if (_cover.Over(t)) Destroy(gameObject);
        }

        void OnDestroy()
        {
            _running--;
            _host?.Dispose();
            _host = null;
            if (!_done) { _done = true; _covered?.Invoke(); }   // (taken away early: the screen still closes)
        }
    }
}
