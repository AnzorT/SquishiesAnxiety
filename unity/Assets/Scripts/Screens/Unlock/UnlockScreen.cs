// "NEW GAME UNLOCKED!" in Unity (UnlockView on screen), over whatever screen is up when something opens a game: the house
// shows it when a bought item opens one (House/View/HouseScreen: the first bed, a yard game's toy), and any other screen
// can, with its own UnlockInfo. As the LEVEL UP screen, it draws in its own world (Off, apart from the others) with a
// camera of its own over the screens' cameras, which doesn't clear what's under it; the host keeps the screen under it
// still (its touches and Android's back) till it's gone. Its posters are decoded off the main thread as it starts.
using System;
using System.Collections.Generic;
using SquishSquad.App;
using UnityEngine;

namespace SquishSquad.Screens
{
    public sealed class UnlockScreen : ScreenViewHost
    {
        /// <summary>Its world's x (px): apart from the menu's (0), the yard games' (20000), the feeding game's (30000),
        /// Sleepover's (32000) and the LEVEL UP screen's (40000).</summary>
        public const float Off = 46000;
        /// <summary>Its camera's depth: over the screens' cameras (0, 20), under the LEVEL UP screen's (40) and the
        /// start-up screen's (50).</summary>
        public const float CameraDepth = 38;

        /// <summary>It's gone (true: PLAY NOW): the host takes it away (Remove) and, for PLAY NOW, opens the games.</summary>
        public Action<bool> OnDone;

        /// <summary>One is on screen (the "achievement unlocked!" moment waits till it's gone: AchievementUnlockHost).</summary>
        public static bool Up => _live != null && _live.enabled;
        /// <summary>The one up's button (dp), once it can be pressed: "play" or "later" (the first-run tutorial's).</summary>
        public static (float x, float y, float w, float h)? ButtonBox(string which) => Up ? _live._view?.ButtonBox(which) : null;
        static UnlockScreen _live;

        UnlockInfo _info;
        UnlockView _view;
        GameObject _holder;
        bool _done;
        readonly List<string> _pictures = new List<string>();

        public static UnlockScreen Create(Transform parent, UnlockInfo info)
        {
            float w = Screen.width, h = Screen.height;
            var holder = new GameObject("Unlock");
            holder.transform.SetParent(parent, false);
            holder.transform.localPosition = new Vector3(Off, 0, 0);
            var camGo = new GameObject("Unlock camera");
            camGo.transform.SetParent(holder.transform, false);
            camGo.transform.localPosition = new Vector3(w / 2f, -h / 2f, -5f);
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = h / 2f; cam.depth = CameraDepth;
            cam.clearFlags = CameraClearFlags.Depth;   // (what's under it stays: the screen it came over)
            cam.nearClipPlane = -10; cam.farClipPlane = 10;
            cam.allowHDR = false; cam.allowMSAA = false;   // (as the menu's: no float or multisampled screen)
            var s = Make<UnlockScreen>(holder.transform, "Unlock screen", w, h);
            s._holder = holder;
            s._info = info ?? new UnlockInfo();
            _live = s;
            // (the posters decoded off the main thread now: the first is wanted ~0.1 s on, the open ones ~1.5 s on)
            foreach (var c in s._info.Cards) if (c?.Poster != null) foreach (var p in c.Poster.Pictures()) if (p != null && !s._pictures.Contains(p)) s._pictures.Add(p);
            if (Application.isPlaying) ScreenHost.DecodeAhead(s._pictures);
            return s;
        }

        protected override IScreenView Build(float w, float h)
        {
            _view = new UnlockView(_info, w, h, Clock) { OnDone = Done };
            return _view;
        }

        protected override void Back() => _view?.Back();

        /// <summary>(measuring: PerfLab unlock) LATER pressed by itself this long after the buttons are up; 0: never.</summary>
        public double AutoLaterMs;
        protected override void Frame() { if (AutoLaterMs > 0 && _view != null && _view.ShownFor >= AutoLaterMs) _view.Later(); }

        void Done(bool play)
        {
            if (_done) return;
            _done = true;
            OnDone?.Invoke(play);
        }

        /// <summary>Takes it away (its camera, its pieces) and lets go of its posters.</summary>
        public void Remove()
        {
            enabled = false;   // (its last frame isn't shown: its pictures are let go now)
            if (_holder != null) Destroy(_holder);
            foreach (var p in _pictures) ScreenHost.ForgetPictures(p);
        }
    }
}
