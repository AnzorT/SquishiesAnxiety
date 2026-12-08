// The push reminders' phone side (2026-11-29; Unity only, the React Native app has none): the signed-in player's
// Firebase Cloud Messaging token goes on users/{uid} (Backend/PushFields.cs), and the hourly `pushReminders` function
// (functions/reminders.js) sends at most one at a time: at 7 pm their time a streak about to end (the daily one, the
// Deals one) or a daily chest still closed; at noon a come-back after 3 days away, a streak that ended at midnight, a
// new season, or the Daily Spin; and the free chest when it's ready. The token and the notifications themselves:
// Assets/Plugins/Android/Push.androidlib (shown with the game's picture, not while the game is on screen).
//
//   Follow(fb, user)  AppFlow, every auth state: signed in, the token is written (only when the account, the token or
//                     the time zone changed since the last write: PlayerPrefs "push.saved"), and push.open; signed out,
//                     the token is deleted, so this phone stops getting that account's reminders (the server drops a
//                     dead token).
//   Resumed()         AppFlow, the app back in front: push.open again (at most every 30 minutes), so the server knows
//                     who played today and who's been away.
//   ChestOpened()     the daily chest was opened: when the Daily Challenges sheet closes (Asked()), Android 13+ asks
//                     the player once whether the app may show notifications. Only once, ever: a "no" is kept.
//   HouseLeft()       (2026-12-08) leaving MY HOUSE asks the same question, if it hasn't been asked yet: the squad's
//                     needs are reminded of by the phone itself now (App/LocalReminders.cs), the house's push.need
//                     marked `local` so the server doesn't send it too.
//
// Nothing runs per frame: only on sign-in / sign-out, coming back to the app, and once after a chest (OPTIMIZATION.md).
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

        /// <summary>MY HOUSE was left (2026-12-08): the squad's needs are what the phone now reminds of itself
        /// (App/LocalReminders.cs), so this is the other moment for the same once-ever question (a player who never
        /// opens a daily chest is asked here; one already asked, whatever they said, isn't asked again).</summary>
        public static void HouseLeft()
        {
            _askDue = true;
            Asked();
        }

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
        static float _openedAt = -1e9f;   // (Time.realtimeSinceStartup of the last push.open write)
        const float OpenEvery = 30 * 60;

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

        // ---- the squad's needs (2026-12-01): when the next creature gets hungry, smelly or sleepy ----
        // MY HOUSE hands it over each time it saves (HouseCreatures.SyncSave → NeedsSaved, every ~5 s while it's open);
        // written as push.need (PushFields.Need) only when it changed: another creature or need, the moment moved by more
        // than 10 minutes, at most every 30 s. The hourly function sends it then (functions/reminders.js needMessage),
        // unless it's marked local: since 2026-12-08 the phone arms them itself (App/LocalReminders.cs).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void WireNeeds() => SquishSquad.House.HouseCreatures.NeedsSaved = NeedsSaved;

#if UNITY_ANDROID && !UNITY_EDITOR
        static string _needKind, _needKey; static double _needAt; static float _needWritten = -1e9f;
        const float NeedEvery = 30;
#endif

        static void NeedsSaved(SquishSquad.House.HouseNeeds.Next n, string name)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (_uid == null || _fb == null || !n.Any || _forgetting) return;
            if (PlayerPrefs.GetString(SavedKey, "") == "") return;   // (no token on the account yet: nothing to remind)
            double tz = PushFields.TzOffsetMinutes(DateTime.Now);
            double at = n.Now ? PushFields.NowMs() + PushFields.NeedLaterMs : n.At;
            // (2026-12-08: marked local when this phone reminds of the squad's needs itself, App/LocalReminders.cs; the
            //  server then leaves it alone, so it's never sent twice. Still written: an older build's isn't marked)
            var fields = PushFields.Need(n.Kind, n.Key, name, at, tz, LocalReminders.Available);
            double when = (double)fields["push.need.at"];
            if (!PushFields.NeedChanged(n.Kind, n.Key, when, _needKind, _needKey, _needAt)) return;
            if (Time.realtimeSinceStartup - _needWritten < NeedEvery && n.Kind == _needKind && n.Key == _needKey) return;
            _needKind = n.Kind; _needKey = n.Key; _needAt = when; _needWritten = Time.realtimeSinceStartup;
            _fb.Data.UpdateProfile(_uid, fields).ContinueWith(t =>
            {
                if (!t.IsFaulted) return;
                Debug.LogWarning("[Reminders] need: " + t.Exception?.GetBaseException().Message);
                MainThread.Run(() => { _needKind = null; _needKey = null; });   // (written again on the next save)
            });
#endif
        }

        public static void Resumed()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (_uid != null && _fb != null && PlayerPrefs.GetString(SavedKey, "") != "") Opened(_uid);
#endif
        }

        public static void Follow(FirebaseClient fb, AuthUser user)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            _fb = fb;
            if (_uid != user?.Uid) { _needKind = null; _needKey = null; }   // (another account: its push.need written afresh)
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
                if (key == PlayerPrefs.GetString(SavedKey, "")) { Opened(uid); return; }
                _openedAt = Time.realtimeSinceStartup;
                _fb.Data.UpdateProfile(uid, PushFields.For(token, tz, PushFields.NowMs())).ContinueWith(t => MainThread.Run(() =>
                {
                    if (t.IsFaulted) { Debug.LogWarning("[Reminders] save: " + t.Exception?.GetBaseException().Message); return; }
                    PlayerPrefs.SetString(SavedKey, key);
                    PlayerPrefs.Save();
                }));
            });
        }

        static void Opened(string uid)
        {
            if (Time.realtimeSinceStartup - _openedAt < OpenEvery) return;
            _openedAt = Time.realtimeSinceStartup;
            _fb.Data.UpdateProfile(uid, PushFields.Opened(PushFields.NowMs())).ContinueWith(t =>
            {
                if (t.IsFaulted) Debug.LogWarning("[Reminders] open: " + t.Exception?.GetBaseException().Message);
            });
        }
#endif
    }
}
