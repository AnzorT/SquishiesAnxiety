// The browser half of "Google" on the sign-in screen (Backend/GoogleSignIn.cs has the rest): opens the page and says what
// address it came back with. Android: the WebSignIn plugin (Assets/Plugins/Android/WebSignIn.androidlib). What was asked is
// kept on the device meanwhile (PlayerPrefs), so a phone that closes the game behind the browser still signs in when the
// browser starts it again.
using System;
using SquishSquad.Backend;
using UnityEngine;

namespace SquishSquad.App
{
    public static class WebSignIn
    {
        const string KeyKey = "squish.signin.key", KeepKey = "squish.signin.keep", AtKey = "squish.signin.at";
        const double GoodForMin = 15;

        /// <summary>Whether a browser can come back to the game here.</summary>
        public static bool Available
        {
            get
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                return true;
#else
                return false;
#endif
            }
        }

        /// <summary>A sign-in was asked for and hasn't come back (its key; null: none). `keep`: "Keep me signed in" then.</summary>
        public static string Pending(out bool keep)
        {
            keep = PlayerPrefs.GetInt(KeepKey, 1) == 1;
            var key = PlayerPrefs.GetString(KeyKey, "");
            if (key == "") return null;
            if (long.TryParse(PlayerPrefs.GetString(AtKey, ""), out var at) && Math.Abs((DateTime.UtcNow - new DateTime(at, DateTimeKind.Utc)).TotalMinutes) < GoodForMin) return key;
            Forget();
            return null;
        }

        public static void Forget()
        {
            PlayerPrefs.DeleteKey(KeyKey); PlayerPrefs.DeleteKey(KeepKey); PlayerPrefs.DeleteKey(AtKey);
            PlayerPrefs.Save();
        }

        /// <summary>Opens Google's page over the game. False: there's no browser.</summary>
        public static bool Open(FirebaseConfig cfg, bool keep)
        {
            var key = GoogleSignIn.NewVerifier();
            PlayerPrefs.SetString(KeyKey, key);
            PlayerPrefs.SetInt(KeepKey, keep ? 1 : 0);
            PlayerPrefs.SetString(AtKey, DateTime.UtcNow.Ticks.ToString(System.Globalization.CultureInfo.InvariantCulture));
            PlayerPrefs.Save();
            bool ok = false;
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using var plugin = new AndroidJavaClass("com.plushcrush.unity.signin.SignInReturn");
                ok = plugin.CallStatic<bool>("open", activity, GoogleSignIn.StartUrl(cfg, key));
            }
            catch (Exception e) { Debug.LogWarning("[SignIn] " + e.Message); }
#endif
            if (!ok) Forget();
            return ok;
        }

        /// <summary>The address the browser came back with, once (null: none yet). A call into Java: a few times a second at
        /// most, and only while a sign-in is out.</summary>
        public static string Take()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var plugin = new AndroidJavaClass("com.plushcrush.unity.signin.SignInReturn");
                return plugin.CallStatic<string>("take");
            }
            catch (Exception e) { Debug.LogWarning("[SignIn] " + e.Message); }
#endif
            return null;
        }
    }
}
