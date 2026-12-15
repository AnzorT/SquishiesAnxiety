// The rewarded ads on Android (Assets/Plugins/Android/RewardedAds.androidlib: Google Mobile Ads, one ad kept loaded),
// as src/components/useRewardedAd.js: started before the first scene, they fill Ui/AdHook, which the games use for
// their revives and hints. The unit is Squish Squad's own in a release build, Google's test unit in a development
// build (RewardedUnit), as src/firebase/ads.js. The "adDone" sound plays when a reward was earned, as the app.
using System;
using SquishSquad.Ui;
using UnityEngine;

namespace SquishSquad.App
{
    public static class Ads
    {
        /// <summary>Squish Squad's Rewarded unit on AdMob (2026-12-15; the app id is in the plugin's manifest).</summary>
        public const string RealRewardedUnit = "ca-app-pub-7039199253281427/8161264185";
        /// <summary>Google's sample unit (TestIds.REWARDED on Android): test ads, no earnings.</summary>
        public const string TestRewardedUnit = "ca-app-pub-3940256099942544/5224354917";
        /// <summary>A release build shows real ads; a development build Google's test ones, so the people making the game
        /// never tap a real ad on their own phones (AdMob's invalid-traffic rules).</summary>
        public static string RewardedUnit => Debug.isDebugBuild ? TestRewardedUnit : RealRewardedUnit;

#if UNITY_ANDROID && !UNITY_EDITOR
        static AndroidJavaObject _ads;
        static volatile bool _ready;
        static Action _onEarned;

        sealed class Listener : AndroidJavaProxy
        {
            public Listener() : base("com.plushcrush.unity.ads.RewardedAds$Listener") { }
            public void ready(bool r) => _ready = r;
            public void closed(bool earned) => Backend.MainThread.Run(() =>
            {
                var cb = _onEarned;
                _onEarned = null;
                if (!earned) return;
                Audio.Snd.Play("adDone");
                cb?.Invoke();
                AdHook.Earned?.Invoke();
            });
        }

        // The SDK starts (and loads its first ad) the first time a screen asks whether an ad is ready, not at launch
        // (2026-11-27): a loaded ad keeps Chrome's renderer process running beside the app, memory the A15 didn't have
        // (the app was closed for low memory in the intro). The React Native app loads its first ad the same way, when
        // a screen with useRewardedAd opens (a game, the spin, the shop).
        static bool _started;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Start()
        {
            AdHook.Available = true;
            AdHook.Ready = () => { Ensure(); return _ready; };
            AdHook.Show = onEarned =>
            {
                Ensure();
                if (!_ready || _ads == null) return;
                _onEarned = onEarned;
                if (!_ads.Call<bool>("show")) _onEarned = null;
            };
        }

        static void Ensure()
        {
            if (_started) return;
            _started = true;
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                _ads = new AndroidJavaObject("com.plushcrush.unity.ads.RewardedAds", activity, RewardedUnit, new Listener());
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Ads] no ads: " + e.Message);
                AdHook.Available = false;
            }
        }
#endif
    }
}
