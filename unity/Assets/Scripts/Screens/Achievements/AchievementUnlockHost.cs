// The "achievement unlocked!" moment over every screen (2026-12-11): watches the player's profile and the device's own
// counters (Achieve), and when an achievement turns done that the player hasn't been shown (AchievementWatch), plays
// AchievementUnlockView over whatever is up, with the achievement sound. Several at once go one after another
// (shorter); past three, the rarest three are shown and the last says how many more there were.
//   Its own world (x = 72000, apart from the menu's, the house's, the games' (the Dance Club's at 52000-64000), LEVEL UP's
//   and NEW GAME UNLOCKED!'s) and its own camera over all the others (depth 60, clearing nothing), switched on only while
//   a moment plays (OPTIMIZATION.md: nothing drawn, nothing spent, the rest of the time). It takes no touches: the screen under it goes on.
//   Achieve's storage is PlayerPrefs ("ach.counts.v1", written at most once a second and when the app pauses); what's
//   been shown, per account ("ach.seen.v2.<uid>", "...offline").
//   Boot makes it; AppFlow tells it the player (Player) and holds it while the start-up screens are up (Paused); it waits
//   while LEVEL UP or NEW GAME UNLOCKED! is up (their own moments first).
using System;
using System.Collections.Generic;
using System.Linq;
using SquishSquad.App;
using SquishSquad.Ui;
using UnityEngine;

namespace SquishSquad.Screens
{
    public sealed class AchievementUnlockHost : MonoBehaviour
    {
        const float Off = 72000;
        const string CountsKey = "ach.counts.v1", SeenKey = "ach.seen.v2.";
        const int MaxShown = 3;
        const double DrawBudgetMs = 4;   // (a moment's pictures drawn over a few frames before it starts: no hitch)

        static AchievementUnlockHost _it;
        static string _account = "offline";
        static IDictionary<string, object> _profile;
        static bool _ready;

        /// <summary>While true, nothing plays (the start-up screens); what's earned meanwhile waits.</summary>
        public static Func<bool> Paused;
        /// <summary>While true, nothing new starts (the daily challenges' moment playing: App/DailyPopup).</summary>
        public static Func<bool> Holding;
        /// <summary>Whether a moment is playing (or being drawn to play).</summary>
        public static bool Showing => _it != null && _it._view != null;

        /// <summary>Makes the host (once; it lives for the app's life).</summary>
        public static void Ensure()
        {
            if (_it != null) return;
            Wire();
            var go = new GameObject("achievement unlocks");
            go.transform.localPosition = new Vector3(Off, 0, 0);
            DontDestroyOnLoad(go);
            _it = go.AddComponent<AchievementUnlockHost>();
        }

        /// <summary>The player: signed in (`uid`, its profile once here; null before) or offline (no account).</summary>
        public static void Player(string uid, IDictionary<string, object> profile, bool offline)
        {
            _account = offline || string.IsNullOrEmpty(uid) ? "offline" : uid;
            _profile = offline ? null : profile;
            _ready = offline || (!string.IsNullOrEmpty(uid) && profile != null);
            if (_it != null) _it._dirty = true;
        }

        /// <summary>The moments shown and the counters were changed on the device (App/SaveSyncHost, from the account):
        /// read again, and looked at for what's newly done.</summary>
        public static void Reload()
        {
            if (_it == null) return;
            _it._watch.Forget();
            _it._dirty = true;
        }

        /// <summary>Achieve's storage on the device (safe to call more than once; the games call it before they count).</summary>
        public static void Wire()
        {
            Achieve.Load ??= () => PlayerPrefs.GetString(CountsKey, "");
            Achieve.Store ??= s => { PlayerPrefs.SetString(CountsKey, s); PlayerPrefs.Save(); };
            Achieve.SleepRecord ??= () => PlayerPrefs.GetString("sleepover.v1", "");
            Achieve.YardRecord ??= () => PlayerPrefs.GetString("yardgames.v1", "");
            Achieve.BathRecord ??= () => PlayerPrefs.GetString("bubblescrub.v1", "");
            // (a house game the games config hides: off the list, House/HouseGames)
            AchievementList.Hidden ??= SquishSquad.House.HouseGames.Hidden;
        }

        readonly AchievementWatch _watch = new AchievementWatch
        {
            LoadSeen = acc => PlayerPrefs.HasKey(SeenKey + acc) ? PlayerPrefs.GetString(SeenKey + acc) : null,
            SaveSeen = (acc, s) => { PlayerPrefs.SetString(SeenKey + acc, s); PlayerPrefs.Save(); },
        };
        readonly Queue<(Achievement e, int more)> _queue = new Queue<(Achievement, int)>();
        Camera _cam;
        ScreenHost _host;
        UiPiece _scrim;
        string _scrimKey;
        AchievementUnlockView _view;
        bool _started, _dirty = true;
        float _t0, _nextCheck, _nextFlush;

        void Awake()
        {
            Achieve.Changed += Mark;
            var camGo = new GameObject("achievement unlocks camera");
            camGo.transform.SetParent(transform, false);
            _cam = camGo.AddComponent<Camera>();
            _cam.orthographic = true;
            _cam.clearFlags = CameraClearFlags.Depth;   // (over the screen: draws on it, clears nothing)
            _cam.depth = 60;                            // (over the menu's, the games', the house's and the start-up screen's)
            _cam.nearClipPlane = -10; _cam.farClipPlane = 10;
            _cam.allowHDR = false; _cam.allowMSAA = false;
            _cam.enabled = false;
        }

        void OnDestroy()
        {
            Achieve.Changed -= Mark;
            Achieve.Flush();
            _host?.Dispose();
            if (_it == this) _it = null;
        }

        void Mark() => _dirty = true;

        void OnApplicationPause(bool paused) { if (paused) Achieve.Flush(); }

        void Update()
        {
            float now = Time.unscaledTime;
            if (now >= _nextFlush) { _nextFlush = now + 1; Achieve.Flush(); }
            // what's newly done: looked for when something changed, at most once a second (the list: ~1 ms on a desktop)
            // (2026-12-19: not before the account's copy of the moments shown and the counters is in: App/SaveSyncHost)
            if (_dirty && _ready && now >= _nextCheck && !SaveSyncHost.Waiting)
            {
                _dirty = false;
                _nextCheck = now + 1f;
                Enqueue(_watch.Check(_account, null, _profile, Achieve.Local()));
            }
            Play(now);
        }

        void Enqueue(List<Achievement> fresh)
        {
            if (fresh.Count == 0) return;
            // the rarest first (one of a kind counts as gold); past MaxShown, the last one shown says how many more
            var order = fresh.OrderByDescending(e => e.Tier == 0 ? 3 : e.Tier).ToList();
            int shown = Math.Min(MaxShown, order.Count);
            for (int i = 0; i < shown; i++) _queue.Enqueue((order[i], i == shown - 1 ? order.Count - shown : 0));
        }

        void Play(float now)
        {
            if (_view == null)
            {
                if (_queue.Count == 0 || (Paused?.Invoke() ?? false) || (Holding?.Invoke() ?? false) || UnlockScreen.Up || LevelUpScreen.Up) return;
                var (e, more) = _queue.Dequeue();
                Tutorial.Note("achievement");
                float w = Screen.width / UiPiece.PxPerDp, h = Screen.height / UiPiece.PxPerDp;
                _view = new AchievementUnlockView(e, w, h, _queue.Count > 0 ? AchievementUnlockView.SHORT : AchievementUnlockView.FULL, more);
                // (its pieces: made for the moments in a row, gone after them, their pictures with them, OPTIMIZATION.md;
                // they stay active, unseen at 0 opacity with the camera off, so they can be drawn ahead)
                _host ??= new ScreenHost(transform, "achievement unlock pieces") { BaseOrder = 2 };
                _started = false;
                Fit();
            }
            if (!_started)
            {
                // its pictures drawn first, a few each frame, all still unseen; then the clock starts
                var (ready, total) = _host.ShowSome(_view.Pieces(0), DrawBudgetMs);
                if (ready < total) return;
                _started = true;
                _t0 = now;
                _cam.enabled = true;
                SquishSquad.Audio.AppSounds.Achievement();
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

        // the dim over the whole screen: one colour (OPTIMIZATION.md), under the moment's pieces
        void Scrim(float opacity)
        {
            float w = Screen.width / UiPiece.PxPerDp, h = Screen.height / UiPiece.PxPerDp;
            if (_scrim == null) _scrim = UiPiece.Create(transform, "scrim", 1);
            string key = w + "x" + h;
            if (_scrimKey != key) { _scrimKey = key; _scrim.SetColor(AchievementUnlockView.SCRIM, w, h); }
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
