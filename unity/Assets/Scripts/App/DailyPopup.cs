// The "Challenge complete!" moment over every screen (2026-12-15, the user: "this animation will play no matter which
// screen we are, when we finish the challenge we play it, and it also needs to be in a transparent, do it like
// achievements"): made as the achievements' AchievementUnlockHost. It listens to DailyProgress.Completed and plays
// Screens/Daily/ChallengeDoneView over whatever is up, the menu, Squish Time, the house and its games, the park and
// yard games, the Shop: several in a row go one after another (shorter).
//   Its own world (x = 76000, apart from the menu's, the house's, the games', LEVEL UP's, NEW GAME UNLOCKED!'s and the
//   achievements' 72000) and its own camera over all the others (depth 61, clearing nothing: the screen shows through
//   its see-through dim), switched on only while a moment plays (OPTIMIZATION.md: nothing drawn, nothing spent, the rest
//   of the time; its pieces and their pictures go once the moments are over). It takes no touches: the screen under
//   it goes on. It waits while the start-up screens (AchievementUnlockHost.Paused), LEVEL UP, NEW GAME UNLOCKED! or an
//   achievement are up, and achievements wait for it (AchievementUnlockHost.Holding).
//   The day's last asks the menu to open Daily Challenges the next time it's up (DailyNotice.ClaimAsked, set by
//   DailyProgress), where the chest's coins are claimed.
using System.Collections.Generic;
using SquishSquad.Screens;
using SquishSquad.Ui;
using UnityEngine;

namespace SquishSquad.App
{
    public sealed class DailyPopup : MonoBehaviour
    {
        const float Off = 76000;
        const double DrawBudgetMs = 4;   // (a moment's pictures drawn over a few frames before it starts: no hitch)
        static DailyPopup _it;

        /// <summary>Whether a moment is playing (or being drawn to play).</summary>
        public static bool Playing => _it != null && _it._view != null;

        /// <summary>Makes the host (once; it lives for the app's life).</summary>
        public static void Ensure()
        {
            if (_it != null) return;
            var go = new GameObject("daily challenge moments");
            go.transform.localPosition = new Vector3(Off, 0, 0);
            DontDestroyOnLoad(go);
            _it = go.AddComponent<DailyPopup>();
            AchievementUnlockHost.Holding = () => Playing;
        }

        readonly Queue<(string title, double coins, int done, int total)> _queue = new Queue<(string, double, int, int)>();
        Camera _cam;
        ScreenHost _host;
        UiPiece _scrim;
        float _scrimW, _scrimH;
        ChallengeDoneView _view;
        bool _started;
        float _t0;

        void Awake()
        {
            DailyProgress.Completed += OnDone;
            var camGo = new GameObject("daily challenge moments camera");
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
            if (_it == this) { _it = null; AchievementUnlockHost.Holding = null; }
        }

        // each challenge finished, in order (several at once: the n-th of them was the day's done - (count - 1 - n))
        void OnDone(DailyProgress.Done d)
        {
            for (int i = 0; i < d.Titles.Count; i++)
                _queue.Enqueue((d.Titles[i], Progression.CHALLENGE_COINS, d.Count - (d.Titles.Count - 1 - i), d.Total));
        }

        void Update()
        {
            float now = Time.unscaledTime;
            if (_view == null)
            {
                if (_queue.Count == 0) return;   // (nothing at all, the rest of the time)
                if ((AchievementUnlockHost.Paused?.Invoke() ?? false) || AchievementUnlockHost.Showing || UnlockScreen.Up || LevelUpScreen.Up) return;
                var (title, coins, done, total) = _queue.Dequeue();
                float w = Screen.width / UiPiece.PxPerDp, h = Screen.height / UiPiece.PxPerDp;
                _view = new ChallengeDoneView(title, coins, done, total, w, h, _queue.Count > 0);
                // (its pieces: made for the moments in a row, gone after them, their pictures with them; they stay active,
                // unseen at 0 opacity with the camera off, so they can be drawn ahead)
                _host ??= new ScreenHost(transform, "daily challenge moment pieces") { BaseOrder = 2 };
                _started = false;
                Fit();
            }
            if (!_started)
            {
                // its pictures drawn first, a few each frame, all still unseen; then the clock starts
                var (ready, total2) = _host.ShowSome(_view.Pieces(0), DrawBudgetMs);
                if (ready < total2) return;
                _started = true;
                _t0 = now;
                _cam.enabled = true;
                Audio.Snd.Play(_view.AllDone ? "sd_levelUp" : "sd_perfect");
                Audio.Snd.Play("sd_confetti", 380);
                Audio.Snd.Haptic("success");
            }
            double t = (now - _t0) * 1000.0;
            if (_view.Over(t))
            {
                _view = null;
                if (_queue.Count == 0)
                {
                    _cam.enabled = false;
                    if (_scrim != null) _scrim.Visible = false;
                    _host.Dispose(); _host = null;
                }
                return;
            }
            Scrim(_view.Scrim(t));
            _host.Show(_view.Pieces(t));
        }

        // the see-through dim over the whole screen: one colour (OPTIMIZATION.md), under the moment's pieces
        void Scrim(float opacity)
        {
            float w = Screen.width / UiPiece.PxPerDp, h = Screen.height / UiPiece.PxPerDp;
            if (_scrim == null) _scrim = UiPiece.Create(transform, "scrim", 1);
            if (w != _scrimW || h != _scrimH) { _scrimW = w; _scrimH = h; _scrim.SetColor(ChallengeDoneView.SCRIM, w, h); }
            _scrim.Visible = opacity > 0;
            _scrim.Opacity = opacity;
            _scrim.Transform = SquishSquad.Vector.Affine.Identity;
            _scrim.Apply();
        }

        void Fit()
        {
            float w = Screen.width, h = Screen.height;
            _cam.orthographicSize = h / 2f;
            _cam.transform.localPosition = new Vector3(w / 2f, -h / 2f, -5f);
        }
    }
}
