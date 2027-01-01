// Developer mode's device side (the user, 2026-12-17; Screens/Settings/DevDashboardScreen):
//   DevSwitches  who's a tester (the signed-in account's `tester` claim, or the Editor) and the test switches kept on
//                this device (All levels open, God mode, Full needs), into DevTools for the games.
//   DevReset     RESET EVERYTHING's device half: this device's saves dropped (PlayerPrefs: the house offline, the games'
//                levels and records, the menu's intro, the achievements' moments ...) but the sign-in, the sound, the FPS
//                counter and Developer mode's own switches, then the app started again from its launch screen.
//                Also the device half of deleting an account (Settings > Delete account): ForgetPlayer, then AccountDeleted.
using System.Collections.Generic;
using SquishSquad.Backend;
using UnityEngine;

namespace SquishSquad.App
{
    public static class DevSwitches
    {
        public const string AllKey = "squishsquad.dev.alllevels", GodKey = "squishsquad.dev.god", FullNeedsKey = "squishsquad.dev.fullneeds", FreeBuysKey = "squishsquad.dev.freebuys", EuropeAdsKey = "squishsquad.dev.europeads";

        /// <summary>At each sign-in (AppFlow) and when Developer mode opens: who's signed in, and the switches.</summary>
        public static void Follow(AuthUser u)
        {
            DevTools.Tester = Application.isEditor || (u?.Tester ?? false);
            DevTools.AllLevelsSwitch = PlayerPrefs.GetInt(AllKey, 0) == 1;
            DevTools.GodSwitch = PlayerPrefs.GetInt(GodKey, 0) == 1;
            DevTools.FullNeedsSwitch = PlayerPrefs.GetInt(FullNeedsKey, 0) == 1;
            DevTools.FreeBuysSwitch = PlayerPrefs.GetInt(FreeBuysKey, 0) == 1;
            DevTools.EuropeAdsSwitch = PlayerPrefs.GetInt(EuropeAdsKey, 0) == 1;
        }

        public static void SetAllLevels(bool on) { DevTools.AllLevelsSwitch = on; PlayerPrefs.SetInt(AllKey, on ? 1 : 0); PlayerPrefs.Save(); }
        public static void SetGod(bool on) { DevTools.GodSwitch = on; PlayerPrefs.SetInt(GodKey, on ? 1 : 0); PlayerPrefs.Save(); }
        public static void SetFullNeeds(bool on) { DevTools.FullNeedsSwitch = on; PlayerPrefs.SetInt(FullNeedsKey, on ? 1 : 0); PlayerPrefs.Save(); }
        public static void SetFreeBuys(bool on) { DevTools.FreeBuysSwitch = on; PlayerPrefs.SetInt(FreeBuysKey, on ? 1 : 0); PlayerPrefs.Save(); }
        public static void SetEuropeAds(bool on) { DevTools.EuropeAdsSwitch = on; PlayerPrefs.SetInt(EuropeAdsKey, on ? 1 : 0); PlayerPrefs.Save(); Ui.AdHook.AskAgain?.Invoke(); }
    }

    public static class DevReset
    {
        // kept through a reset: the sign-in (Backend/FirebaseAuth's keys), the sound (Audio/Sfx), the yard games' mute
        // (Audio/MenuSynth), the FPS counter, developer mode and its switches, the notifications question
        static readonly string[] KeepStrings = { "squish.auth.user", "squish.auth.keepSignedIn" };
        static readonly string[] KeepInts =
        {
            SquishSquad.Audio.Sfx.PrefMusic, SquishSquad.Audio.Sfx.PrefEffects, "yardgames.v1.mute", "squishsquad.fps",
            "squishsquad.devmode", DevSwitches.AllKey, DevSwitches.GodKey, DevSwitches.FullNeedsKey, DevSwitches.FreeBuysKey, DevSwitches.EuropeAdsKey, "push.asked",
        };

        /// <summary>Every PlayerPrefs save dropped but the kept ones (PlayerPrefs can't list its keys: all go, the kept come
        /// back). `keepSignIn` false: signed out too.</summary>
        public static void WipeDevice(bool keepSignIn = true)
        {
            var strings = new Dictionary<string, string>();
            var ints = new Dictionary<string, int>();
            if (keepSignIn) foreach (var k in KeepStrings) if (PlayerPrefs.HasKey(k)) strings[k] = PlayerPrefs.GetString(k);
            foreach (var k in KeepInts) if (PlayerPrefs.HasKey(k)) ints[k] = PlayerPrefs.GetInt(k);
            PlayerPrefs.DeleteAll();
            foreach (var kv in strings) PlayerPrefs.SetString(kv.Key, kv.Value);
            foreach (var kv in ints) PlayerPrefs.SetInt(kv.Key, kv.Value);
            PlayerPrefs.Save();
        }

        /// <summary>The account is deleted on the server: this device's saves, its sign-in and the reminders' squad dropped. The
        /// app goes on for the goodbye (Screens/Settings/LeaveScreen); closed there, it opens at log in.</summary>
        public static void ForgetPlayer()
        {
            LocalReminders.Forget();
            WipeDevice(false);
        }

        /// <summary>The goodbye is over: signed out, forgotten again (what was still open may have saved meanwhile), then the app
        /// from its launch screen, at log in.</summary>
        public static void AccountDeleted(FirebaseClient fb)
        {
            fb.Auth.SignOut();
            ForgetPlayer();
            Restart();
        }

        /// <summary>The app from its launch screen again: on Android a new task for the launch activity and this process
        /// ended (Intent.makeRestartActivityTask, then Runtime.exit); in the Editor, play stops; elsewhere, the app quits.</summary>
        public static void Restart()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_ANDROID
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var pm = activity.Call<AndroidJavaObject>("getPackageManager"))
                using (var launch = pm.Call<AndroidJavaObject>("getLaunchIntentForPackage", activity.Call<string>("getPackageName")))
                using (var component = launch.Call<AndroidJavaObject>("getComponent"))
                using (var intents = new AndroidJavaClass("android.content.Intent"))
                using (var again = intents.CallStatic<AndroidJavaObject>("makeRestartActivityTask", component))
                {
                    activity.Call("startActivity", again);
                }
                using (var rt = new AndroidJavaClass("java.lang.Runtime"))
                using (var runtime = rt.CallStatic<AndroidJavaObject>("getRuntime"))
                    runtime.Call("exit", 0);
            }
            catch (System.Exception e)
            {
                Debug.LogException(e);
                Application.Quit();
            }
#else
            Application.Quit();
#endif
        }
    }
}
