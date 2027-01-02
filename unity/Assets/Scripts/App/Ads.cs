// The rewarded ads on Android (Assets/Plugins/Android/RewardedAds.androidlib: Google Mobile Ads, one ad kept loaded),
// as src/components/useRewardedAd.js: started before the first scene, they fill Ui/AdHook, which the games use for
// their revives and hints. The unit is Squish Squad's own in a release build, Google's test unit in a development
// build (RewardedUnit), as src/firebase/ads.js. The "adDone" sound plays when a reward was earned, as the app.
// The banner (2026-12-16): a 320 x 50 ad at the bottom, shown only while a screen asks for it each frame (AdHook.AskBanner:
// the end-of-level result and fail cards, Ui/Cards/Card.Banner; the Club Games page), never with Remove Ads.
// The ad permission popup (2026-12-28, AdConsent.java): no ad is asked for before Google says this player's may be. Asked
// once a launch, the first time the menu stands with nothing over it (AdHook.MenuIdle) or a screen wants an ad; the popup
// itself (Europe, the UK...) comes up on the menu only, never over a game. Who the ads are for: AdHook.AudienceOf.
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
            AdHook.MenuIdle = MenuIdle;
            AdHook.HasChoices = () => _options;
            AdHook.OpenChoices = () => { try { _consent?.Call("options"); } catch (Exception e) { Debug.LogWarning("[Ads] no choices: " + e.Message); } };
            AdHook.AskAgain = () => { _asked = false; };
            AdHook.BannerAllowed = () => !AdHook.Hidden() && !AdHook.AdsFree(SquishSquad.Menu.CharactersPageLink.Get()?.Profile);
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

        // ---- may ads be asked for? (AdConsent) ----
        static AndroidJavaObject _consent;
        static bool _asked, _mayAsk, _due, _options;
        static float _askAgainAt;
        static bool _child, _young = true, _told, _reload;
        static object _toldOf;   // the profile the audience was last read from

        sealed class ConsentListener : AndroidJavaProxy
        {
            public ConsentListener() : base("com.plushcrush.unity.ads.AdConsent$Listener") { }
            public void changed(bool ads, bool due, bool options) => Backend.MainThread.Run(() => { _mayAsk = ads; _due = due; _options = options; });
            public void failed(string why) => Backend.MainThread.Run(() =>
            {
                Debug.LogWarning("[Ads] permission not known: " + why + (_mayAsk ? "" : " (no ads till it is; is the message made in AdMob, Privacy & messaging?)"));
                _asked = false;
                _askAgainAt = Time.unscaledTime + 60;
            });
        }

        /// <summary>Whether ads may be asked for now; the first time, and after another player signed in, it asks Google.</summary>
        static bool MayAsk()
        {
            if (PerfLab.HoldAds || !AdHook.Available) return false;
            Audience();
            if (!_asked && Time.unscaledTime >= _askAgainAt)
            {
                _asked = true;
                long t0 = SquishSquad.App.PerfLog.Mark();
                try
                {
                    if (_consent == null)
                    {
                        using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                        var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                        _consent = new AndroidJavaObject("com.plushcrush.unity.ads.AdConsent", activity, new ConsentListener());
                    }
                    _mayAsk = _due = false;
                    _consent.Call("ask", _young && !DevTools.EuropeAds, DevTools.EuropeAds);
                }
                catch (Exception e)
                {
                    Debug.LogWarning("[Ads] no ads: " + e.Message);
                    AdHook.Available = false;
                }
                SquishSquad.App.PerfLog.Add("ads: permission asked", t0);
            }
            return _mayAsk;
        }

        // who the ads are for: read again only when the profile is another one, told only when it changed
        static void Audience()
        {
            var p = SquishSquad.Menu.CharactersPageLink.Get()?.Profile;
            if (_told && ReferenceEquals(p, _toldOf)) return;
            _toldOf = p;
            var (child, young) = AdHook.AudienceOf(p);
            if (_told && child == _child && young == _young) return;
            bool first = !_told;
            _told = true; _child = child; _young = young;
            try
            {
                using var audience = new AndroidJavaClass("com.plushcrush.unity.ads.AdAudience");
                audience.CallStatic("set", child, young);
                if (first) return;
                _asked = false; _askAgainAt = 0;
                _reload = _ads != null; _ready = false;   // (the ad kept was asked for as the last player's)
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Ads] no ads: " + e.Message);
                AdHook.Available = false;
            }
        }

        static void MenuIdle()
        {
            var p = SquishSquad.Menu.CharactersPageLink.Get()?.Profile;
            if (p == null || AdHook.Hidden() || AdHook.AdsFree(p)) return;
            MayAsk();
            if (!_due) return;
            _due = false;
            _consent.Call("show");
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
                bool want = _askedAt >= 0 && Time.unscaledTime - _askedAt < 0.25f && AdHook.BannerAllowed() && MayAsk();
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
            if (!MayAsk()) return;
            if (_reload) { _reload = false; _ads.Call("reload"); }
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
