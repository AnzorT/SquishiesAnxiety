// The launch (2026-11-30, the user): the game's own start-up loading screen (Ui/Screens/LoadingScreens.cs LaunchLoading:
// the intro's SQUISH SQUAD dropping in, ten squishies popping in, a tip) instead of the plain launch colour, until the
// app is ready (sign-in known and, signed in, the profile here: AppFlow's Progress / SetReady), 10 s at most; then it
// fades to black and Finished. The game intro plays on the menu after it (and after log in / the email check).
//
// Its progress (Progress): the share of the waiting done, growing with the time (ExpectedMs for all of it) but never
// past what's known: 20 % until sign-in is known, 90 % until the profile is here, 100 % once ready. Each of the ten
// squishies pops in at its tenth.
using System;
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using UnityEngine;

namespace SquishSquad.App
{
    public sealed class SplashView : MonoBehaviour
    {
        // the launch colour, before the loading screen's first frame (and Android 12+'s own launch screen's: LaunchTheme):
        // black (the user, 2026-11-30); the loading screen fades in from it and out to it (the camera clears to black)
        public const string LaunchBg = "#000000";
        const float MaxSeconds = 10;
        public const double ExpectedMs = 2200;

        ScreenHost _host;
        float _start = -1, _w;
        bool _ready, _done;
        double _cap = 0.2, _shown;
        LaunchLoading _screen;
        public event Action Finished;

        public static SplashView Create(Transform parent)
        {
            var go = new GameObject("Splash");
            go.transform.SetParent(parent, false);
            return go.AddComponent<SplashView>();
        }

        /// <summary>The app is ready (App.js launchReady): the loading is done.</summary>
        public void SetReady() => _ready = true;

        /// <summary>What's known so far: sign-in checked, and (signed in) the profile here.</summary>
        public void Progress(bool authChecked, bool signedIn, bool profileLoaded) => _cap = !authChecked ? 0.2 : !signedIn || profileLoaded ? 1 : 0.9;

        void Start()
        {
            _host = new ScreenHost(transform, "pieces");
            SquishSquad.Screens.ScreenViewHost.EnsureLoaders();   // (its tips are text: the fonts, whatever ran before)
            // the squishies' frames, loaded in the background from the start (each shown as it is: nothing drawn)
            ScreenHost.PreloadPictures(LaunchLoading.AllPictures());
        }

        void OnDestroy()
        {
            _host?.Dispose();
            ScreenHost.ForgetPictures(LaunchLoading.Dir);   // (their part is over: ~30 MB)
        }

        void Update()
        {
            UiPiece.PxPerDp = Screen.height / 384f;
            float w = Screen.width / UiPiece.PxPerDp;
            if (w != _w || _screen == null) { _w = w; _screen = new LaunchLoading(w, 384, UnityEngine.Random.Range(0, LoadingTips.Launch.Length)); }
            // (its clock starts on its first frame: OPTIMIZATION.md, a loading beat's clock)
            if (_start < 0) _start = Time.unscaledTime;
            double ms = (Time.unscaledTime - _start) * 1000;
            bool late = ms > MaxSeconds * 1000;
            double cap = _ready || late ? 1 : _cap;
            _shown = Math.Max(_shown, Math.Min(cap, ms / ExpectedMs));
            if (cap >= 1) _shown = 1;
            _screen.Progress(_shown, ms);
            _host.Show(_screen.Pieces(ms));
            if (_done || !_screen.Over(ms)) return;
            _done = true;
            Finished?.Invoke();
        }
    }
}
