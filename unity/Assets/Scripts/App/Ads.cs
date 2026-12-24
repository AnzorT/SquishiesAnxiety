// The rewarded ads on Android (Assets/Plugins/Android/RewardedAds.androidlib: Google Mobile Ads, one ad kept loaded),
// as src/components/useRewardedAd.js: started before the first scene, they fill Ui/AdHook, which the games use for
// their revives and hints. The unit is Squish Squad's own in a release build, Google's test unit in a development
// build (RewardedUnit), as src/firebase/ads.js. The "adDone" sound plays when a reward was earned, as the app.
// The banner (2026-12-16): a 320 x 50 ad at the bottom, shown only while a screen asks for it each frame (AdHook.AskBanner:
// the end-of-level result and fail cards, Ui/Cards/Card.Banner; the Club Games page), never with Remove Ads.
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
        /// <summary>Squish Squad's Banner unit on AdMob (2026-12-16) and Google's sample one (TestIds.BANNER on Android).</summary>
        public const string RealBannerUnit = "ca-app-pub-7039199253281427/5705124257";
        public const string TestBannerUnit = "ca-app-pub-3940256099942544/6300978111";
        public static string BannerUnit => Debug.isDebugBuild ? TestBannerUnit : RealBannerUnit;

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
            if (PerfLab.HoldAds) Debug.Log("[Ads] held back: no banner, no video (the frame log is on)");
            AdHook.Ready = () => { Ensure(); return _ready; };
            AdHook.BannerAllowed = () => !AdHook.AdsFree(SquishSquad.Menu.CharactersPageLink.Get()?.Profile);
            var keeper = new GameObject("banner ad");
            UnityEngine.Object.DontDestroyOnLoad(keeper);
            keeper.AddComponent<BannerKeeper>();
            AdHook.Show = onEarned =>
            {
                if (PerfLab.HoldAds) return;
                Ensure();
                if (!_ready || _ads == null) return;
                _onEarned = onEarned;
                if (!_ads.Call<bool>("show")) _onEarned = null;
            };
        }

        // ---- the banner: shown while a screen asks for it (AdHook.AskBanner, every frame), gone 0.25 s after the last ask,
        // destroyed when gone (BannerAds.hide), so it holds no memory while no screen shows it ----
        static AndroidJavaObject _banner;
        static bool _bannerFailed;

        sealed class BannerKeeper : MonoBehaviour
        {
            float _askedAt = -1;
            bool _shown;
            int _side;

            void LateUpdate()
            {
                if (AdHook.BannerAsked) { AdHook.BannerAsked = false; _askedAt = Time.unscaledTime; }
                bool want = _askedAt >= 0 && Time.unscaledTime - _askedAt < 0.25f && AdHook.BannerAllowed();
                if (want == _shown && (!want || AdHook.BannerSide == _side)) return;
                _shown = want; _side = AdHook.BannerSide;
                Banner(want, _side);
            }

            void OnApplicationPause(bool paused) { if (paused && _shown) { _shown = false; _askedAt = -1; Banner(false); } }
        }

        static void Banner(bool show, int side = 0)
        {
            if (_bannerFailed || PerfLab.HoldAds) return;
            long t0 = SquishSquad.App.PerfLog.Mark();   // (round 6: what showing or hiding it costs the frame)
            try
            {
                if (_banner == null)
                {
                    if (!show) return;
                    using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                    var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                    _banner = new AndroidJavaObject("com.plushcrush.unity.ads.BannerAds", activity, BannerUnit);
                }
                if (show) _banner.Call("show", side); else _banner.Call("hide");
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Ads] no banner: " + e.Message);
                _bannerFailed = true;
            }
            SquishSquad.App.PerfLog.Add(show ? "ads: banner shown" : "ads: banner hidden", t0);
        }

        static void Ensure()
        {
            if (_started) return;
            _started = true;
            long t0 = SquishSquad.App.PerfLog.Mark();   // (round 6: the SDK's start, the first time a screen asks)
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
            SquishSquad.App.PerfLog.Add("ads: rewarded start", t0);
        }
#endif
    }
}
