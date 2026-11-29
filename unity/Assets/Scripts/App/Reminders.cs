// The evening streak reminder's phone side (2026-11-29; Unity only, the React Native app has none): the signed-in
// player's Firebase Cloud Messaging token goes on users/{uid} (Backend/PushFields.cs), and the hourly
// `streakReminders` function (functions/reminders.js) sends "Your N-day streak ends at midnight!" at 7 pm their time.
// The token comes from Assets/Plugins/Android/Push.androidlib; notifications are shown by the Firebase SDK, also while
// the app is closed.
//
//   Follow(fb, user)  AppFlow, every auth state: signed in, the token is written (only when the account, the token or
//                     the time zone changed since the last write: PlayerPrefs "push.saved"); signed out, the token is
//                     deleted, so this phone stops getting that account's reminders (the server drops a dead token).
//   ChestOpened()     the daily chest was opened: when the Daily Challenges sheet closes (Asked()), Android 13+ asks
//                     the player once whether the app may show notifications. Only once, ever: a "no" is kept.
//
// Nothing runs per frame: only on sign-in / sign-out and once after a chest (OPTIMIZATION.md).
using System;
using SquishSquad.Backend;
using UnityEngine;

namespace SquishSquad.App
{
    public static class Reminders
    {
        const string SavedKey = "push.saved";   // PushFields.Key of what users/{uid} has
        const string AskedKey = "push.asked";   // 1: the notifications question was asked
        static bool _askDue;

        public static void ChestOpened() => _askDue = true;

        /// <summary>Asks for notifications if a chest was opened since (Android 13+, once ever).</summary>
        public static void Asked()
        {
            if (!_askDue) return;
            _askDue = false;
#if UNITY_ANDROID && !UNITY_EDITOR
            if (PlayerPrefs.GetInt(AskedKey, 0) == 1) return;
            try
            {
                using var push = new AndroidJavaClass("com.plushcrush.unity.push.Push");
                if (!push.CallStatic<bool>("needsAsk", Activity())) return;
                PlayerPrefs.SetInt(AskedKey, 1);
                PlayerPrefs.Save();
                UnityEngine.Android.Permission.RequestUserPermission("android.permission.POST_NOTIFICATIONS");
            }
            catch (Exception e) { Debug.LogWarning("[Reminders] " + e.Message); }
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        static FirebaseClient _fb;
        static string _uid;   // the account signed in now (null: none)
        static bool _started, _forgetting;

        sealed class Callback : AndroidJavaProxy
        {
            readonly Action<string, string> _done;
            public Callback(Action<string, string> done) : base("com.plushcrush.unity.push.Push$Callback") { _done = done; }
            // (on a Firebase thread: the rest goes on on Unity's main thread, where PlayerPrefs can be used)
            public void done(string token, string error) => MainThread.Run(() => _done(token, error));
        }

        static AndroidJavaObject Activity()
        {
            using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            return player.GetStatic<AndroidJavaObject>("currentActivity");
        }

        static void Native(string method, Action<string, string> done)
        {
            try
            {
                using var push = new AndroidJavaClass("com.plushcrush.unity.push.Push");
                push.CallStatic(method, new Callback(done));
            }
            catch (Exception e) { done(null, e.Message); }   // (no plugin: the same as a failed call)
        }
#endif

        public static void Follow(FirebaseClient fb, AuthUser user)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            _fb = fb;
            _uid = user?.Uid;
            if (!_started)
            {
                _started = true;
                try
                {
                    using var push = new AndroidJavaClass("com.plushcrush.unity.push.Push");
                    push.CallStatic("start", Activity());
                }
                catch (Exception e) { Debug.LogWarning("[Reminders] " + e.Message); }
            }
            if (_forgetting) return;   // (its end saves for whoever is signed in by then)
            var was = PushFields.UidOf(PlayerPrefs.GetString(SavedKey, ""));
            if (was != "" && was != _uid) Forget();   // signed out, or another account since: a new token
            else if (_uid != null) Save();
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        static void Forget()
        {
            _forgetting = true;
            Native("forget", Forgot);
        }

        static void Forgot(string _, string error)
        {
            _forgetting = false;
            // (failed, say offline: kept, so the next start tries again)
            if (error == null) { PlayerPrefs.DeleteKey(SavedKey); PlayerPrefs.Save(); }
            else Debug.LogWarning("[Reminders] forget: " + error);
            if (_uid != null) Save();
        }

        static void Save()
        {
            var uid = _uid;
            Native("token", (token, error) =>
            {
                if (error != null || string.IsNullOrEmpty(token)) { Debug.LogWarning("[Reminders] token: " + error); return; }
                if (uid != _uid || _fb == null) return;   // signed out (or another account) meanwhile
                var now = DateTime.Now;
                double tz = PushFields.TzOffsetMinutes(now);
                var key = PushFields.Key(uid, token, tz);
                if (key == PlayerPrefs.GetString(SavedKey, "")) return;
                double atMs = Math.Floor((DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds);
                _fb.Data.UpdateProfile(uid, PushFields.For(token, tz, atMs)).ContinueWith(t => MainThread.Run(() =>
                {
                    if (t.IsFaulted) { Debug.LogWarning("[Reminders] save: " + t.Exception?.GetBaseException().Message); return; }
                    PlayerPrefs.SetString(SavedKey, key);
                    PlayerPrefs.Save();
                }));
            });
        }
#endif
    }
}
