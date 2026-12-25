// The "Challenge Complete!" banner over every screen (2026-12-15, the user: "this animation will play no matter which
// screen we are, when we finish the challenge we play it ... do it like achievements"; and then: "i liked the old
// design"): Screens/Daily/ChallengePopupView, the banner that drops in at the top, played the way the achievements'
// AchievementUnlockHost plays its moments. It listens to DailyProgress.Completed and shows the banner over whatever is
// up, the menu, Squish Time, the house and its games, the park and yard games, the Shop; several in a row go one after
// another.
//   Its own world (x = 76000, apart from the menu's, the house's, the games', LEVEL UP's, NEW GAME UNLOCKED!'s and the
//   achievements' 72000) and its own camera over all the others (depth 61, clearing nothing: the screen shows round the
//   banner), switched on only while it shows (OPTIMIZATION.md: nothing drawn, nothing spent, the rest of the time; its
//   pieces and their pictures go once it's gone). A tap on the banner is its own (ScreenHost.OverlayHit; Squish Time and
//   the house ask Hit and pass it on: Tap; the games that read their own see it tapped too, LateUpdate); the rest of the
//   screen goes on. The day's last has CLAIM! on every screen: Squish Time and the house leave their own way (Claim),
//   any other is left by the menu (Fallback: MenuScreen.ClaimFromAnywhere), which then opens Daily Challenges. It waits while the start-up screens (AchievementUnlockHost.Paused), LEVEL UP,
//   NEW GAME UNLOCKED! or an achievement are up, and achievements wait for it (AchievementUnlockHost.Holding).
//   The day's last asks the menu to open Daily Challenges the next time it's up (DailyNotice.ClaimAsked, set by
//   DailyProgress), where the chest's coins are claimed.
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Screens;
using SquishSquad.Ui;
using UnityEngine;

namespace SquishSquad.App
{
    public sealed class DailyPopup : MonoBehaviour
    {
        const float Off = 76000;
        static DailyPopup _it;

        /// <summary>Whether a moment is playing (or being drawn to play).</summary>
        public static bool Playing => _it != null && _it._on;

        /// <summary>Makes the host (once; it lives for the app's life).</summary>
        public static void Ensure()
        {
            if (_it != null) return;
            var go = new GameObject("daily challenge banner");
            go.transform.localPosition = new Vector3(Off, 0, 0);
            DontDestroyOnLoad(go);
            _it = go.AddComponent<DailyPopup>();
            AchievementUnlockHost.Holding = () => Playing;
            // (the screens that read touches through ScreenHost.Read get none on the banner: a tap on it is its own)
            ScreenHost.OverlayHit = p => Hit(p.x, p.y);
            ScreenHost.OverlayTap = Tap;
        }

        /// <summary>The screen that's up and can take the player to Daily Challenges (Squish Time, the house): the
        /// day's last banner shows CLAIM!, and a tap on it calls this (out to the menu, which opens the sheet). Null: no
        /// CLAIM!, the banner says where to go (the menu opens the sheet the next time it's up all the same).</summary>
        public static Action Claim;
        /// <summary>CLAIM! everywhere else (the user, 2026-12-15: "show the claim button on every screen"): the menu
        /// leaves whatever screen is up and opens Daily Challenges (MenuScreen.ClaimFromAnywhere).</summary>
        public static Action Fallback;
        static readonly Action ClaimNow = () => { DailyNotice.ClaimAsked = true; (Claim ?? Fallback)?.Invoke(); };

        /// <summary>Whether a point (dp, the screen's top-left) is on the banner.</summary>
        public static bool Hit(float xDp, float yDp) => Playing && _it._view.Hit(xDp, yDp);
        /// <summary>A tap on the banner (the screens that read their own touches pass it on): it goes (the day's last
        /// with CLAIM!: to the claim).</summary>
        public static void Tap()
        {
            if (!Playing || _it._tapFrame == Time.frameCount) return;   // (once a frame: a screen passed it on, or LateUpdate saw it)
            _it._tapFrame = Time.frameCount;
            _it._view.Tap();
        }

        readonly Queue<(string title, double coins, int done, int total)> _queue = new Queue<(string, double, int, int)>();
        Camera _cam;
        ScreenHost _host;
        ChallengePopupView _view;
        Ticker _clock;
        float _w, _h;
        bool _on, _press;
        int _tapFrame = -1;
        static double NowMs => Time.unscaledTimeAsDouble * 1000;

        void Awake()
        {
            DailyProgress.Completed += OnDone;
            var camGo = new GameObject("daily challenge banner camera");
            camGo.transform.SetParent(transform, false);
            _cam = camGo.AddComponent<Camera>();
            _cam.orthographic = true;
            _cam.clearFlags = CameraClearFlags.Depth;   // (over the screen: draws on it, clears nothing)
            _cam.depth = 61;                            // (over everything, the achievements' 60 too)
            _cam.nearClipPlane = -10; _cam.farClipPlane = 10;
            _cam.allowHDR = false; _cam.allowMSAA = false;
            _cam.enabled = false;
        }

        void OnDestroy()
        {
            DailyProgress.Completed -= OnDone;
            _host?.Dispose();
            if (_it == this) { _it = null; AchievementUnlockHost.Holding = null; ScreenHost.OverlayHit = null; ScreenHost.OverlayTap = null; }
        }

        // each challenge finished, in order (several at once: the n-th of them was the day's done - (count - 1 - n))
        void OnDone(DailyProgress.Done d)
        {
            for (int i = 0; i < d.Titles.Count; i++)
                _queue.Enqueue((d.Titles[i], Progression.CHALLENGE_COINS, d.Count - (d.Titles.Count - 1 - i), d.Total));
        }

        void Update()
        {
            if (!_on)
            {
                if (_queue.Count == 0) return;   // (nothing at all, the rest of the time)
                if ((AchievementUnlockHost.Paused?.Invoke() ?? false) || AchievementUnlockHost.Showing || UnlockScreen.Up || LevelUpScreen.Up || Tutorial.Holding) return;
                MakeView();
                _clock.Tick(NowMs);
                while (_queue.Count > 0) { var (title, coins, done, total) = _queue.Dequeue(); Show(title, coins, done, total); }
                _host ??= new ScreenHost(transform, "daily challenge banner pieces") { BaseOrder = 2 };
                Fit();
                _cam.enabled = true;
                _on = true;
            }
            _clock.Tick(NowMs);
            // (more finished while it shows: they follow it)
            while (_queue.Count > 0) { var (title, coins, done, total) = _queue.Dequeue(); Show(title, coins, done, total); }
            if (_view.Showing) { _host.Show(_view.Pieces()); return; }
            // gone: the camera off, its pieces go with their pictures (OPTIMIZATION.md)
            _on = false;
            _cam.enabled = false;
            _host.Dispose(); _host = null;
        }

        // (CLAIM! on the day's last only where a tap on it can take the player there)
        void Show(string title, double coins, int done, int total)
        {
            _view.OnClaim = (Claim ?? Fallback) != null ? ClaimNow : null;
            _view.Show(title, coins, done, total);
        }

        // the banner's own taps, for the screens that read their own touches and don't pass them on (the games): a press
        // that starts on it and is let go (after the screens' Update: one they passed on is not tapped twice)
        void LateUpdate()
        {
            if (!_on) { _press = false; return; }
            bool down, up; Vector2 pos;
            if (Input.touchCount > 0)
            {
                var t = Input.GetTouch(0);
                pos = t.position; down = t.phase == TouchPhase.Began; up = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled;
            }
            else { pos = Input.mousePosition; down = Input.GetMouseButtonDown(0); up = Input.GetMouseButtonUp(0); }
            float k = UiPiece.PxPerDp;
            if (down) _press = Hit(pos.x / k, (Screen.height - pos.y) / k);
            if (up && _press) { _press = false; Tap(); }
        }

        void MakeView()
        {
            float w = Screen.width / UiPiece.PxPerDp, h = Screen.height / UiPiece.PxPerDp;
            if (_view != null && w == _w && h == _h) return;
            ScreenViewHost.EnsureLoaders();
            _clock ??= new Ticker(NowMs);
            _view = new ChallengePopupView(w, h, _clock);
            _w = w; _h = h;
        }

        void Fit()
        {
            float w = Screen.width, h = Screen.height;
            _cam.orthographicSize = h / 2f;
            _cam.transform.localPosition = new Vector3(w / 2f, -h / 2f, -5f);
        }
    }
}
