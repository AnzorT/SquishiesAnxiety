// The phone's Google Play Games account (Plugins/Android/PlayGames.androidlib), which stands in for registering and logging
// in (2027-01-01, the user): Code() gives a one-time code for it, and Backend/FirebaseAuth signs in with that. On other
// devices, and until the two ids are in the plugin's res/values/ids.xml, there's none (Available false): everybody's a guest.
// Asked for when it's first needed, never at every start of a player who's saved already (App/AppFlow, Saving).
using System;
using System.Threading.Tasks;
using UnityEngine;

namespace SquishSquad.App
{
    public static class PlayGames
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        static AndroidJavaClass _plugin;
        static bool? _available;

        sealed class Callback : AndroidJavaProxy
        {
            readonly TaskCompletionSource<string> _tcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
            public Callback() : base("com.plushcrush.unity.games.PlayGamesSignIn$Callback") { }
            public Task<string> Task => _tcs.Task;
            // (called on Android's own thread; the awaiting code goes on on Unity's main thread)
            public void done(string code, string error)
            {
                if (error != null) Debug.LogWarning("[PlayGames] " + error);
                _tcs.TrySetResult(code);
            }
        }

        static AndroidJavaObject Activity()
        {
            using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            return player.GetStatic<AndroidJavaObject>("currentActivity");
        }

        public static bool Available
        {
            get
            {
                if (_available == null)
                {
                    try
                    {
                        _plugin = new AndroidJavaClass("com.plushcrush.unity.games.PlayGamesSignIn");
                        using var activity = Activity();
                        _available = _plugin.CallStatic<bool>("ready", activity);
                    }
                    catch (Exception e) { Debug.LogWarning("[PlayGames] " + e.Message); _available = false; }
                }
                return _available.Value;
            }
        }

        /// <summary>A code good for one sign-in, or null: nobody's signed in there, or it failed. `ask`: the player tapped for it,
        /// so Google's window may come up.</summary>
        public static Task<string> Code(bool ask)
        {
            if (!Available) return Task.FromResult<string>(null);
            var cb = new Callback();
            try
            {
                using var activity = Activity();
                _plugin.CallStatic("code", activity, ask, cb);
            }
            catch (Exception e) { Debug.LogWarning("[PlayGames] " + e.Message); return Task.FromResult<string>(null); }
            return cb.Task;
        }
#else
        public static bool Available => false;
        public static Task<string> Code(bool ask) => Task.FromResult<string>(null);
#endif
    }
}
