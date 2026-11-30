// The app's start, as App.js decides its stage: the splash until sign-in is known (and, signed in, the profile is
// here), then the log in / register screen while signed out, the verify screen while an email account hasn't confirmed
// its address (needsVerification, until "I've verified" says it has: verifiedNow), else the Main Menu with the player's
// coins, gems, level and XP (subscribeToUserProfile). Signing out (the menu's dev panel; the app's settings screen isn't
// ported) goes back to the log in screen. "Keep me signed in" left unticked drops the session at the next start
// (FirebaseAuth.Start).
//
// Development builds and the editor also get a small "Dev" button on the start-up screens: the menu offline (the
// exported numbers, no account), as before this flow existed.
using System;
using System.Collections.Generic;
using SquishSquad.Backend;
using SquishSquad.Menu;
using SquishSquad.Ui.Screens;
using UnityEngine;

namespace SquishSquad.App
{
    public sealed class AppFlow : MonoBehaviour
    {
        public static AppFlow Instance { get; private set; }

        FirebaseClient _fb;
        AuthUser _user;
        bool _authChecked, _splashDone, _verifiedNow, _offline;
        IProfileFeed _feed;
        IDictionary<string, object> _profile;
        bool _profileLoaded, _profileDirty;
        Camera _cam;
        SplashView _splash;
        AuthView _auth;
        VerifyView _verify;
        MenuScreen _menu;
        string _stage;
        string _toast;
        float _toastUntil;

        public string Stage => _stage;

        void Awake()
        {
            AuthModel.SkipEmailVerify = Debug.isDebugBuild;   // (the editor and development builds)
            SquishSquad.Audio.Music.Hold();   // (App.js musicHeld: silent until the game intro's logo drops in)
            // the menu's pages (Characters, the Level Pass) read the signed-in player from here
            SquishSquad.Menu.CharactersPageLink.Source = () =>
                _offline || _fb == null || _user == null || _profile == null || string.IsNullOrEmpty(_user.Uid)
                    ? null
                    : new SquishSquad.Menu.CharactersPageLink.Player { Profile = _profile, Uid = _user.Uid, Fb = _fb };
            Instance = this;
            _cam = MenuScreen.CreateCamera(transform);
            useGUILayout = false;   // (OnGUI: GUI.*, no GUILayout, so no layout pass)
        }

        void Start()
        {
            _splash = SplashView.Create(transform);
            _splash.Finished += () => _splashDone = true;
            _stage = "splash";
            try
            {
                _fb = new FirebaseClient(FirebaseConfig.Live(), new PlayerPrefsAuthStore());
                _fb.Data.Log = s => Debug.Log("[Firebase] " + s);
                _fb.Auth.AuthStateChanged += OnAuth;
                _ = _fb.Auth.Start();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                _authChecked = true;   // no backend: signed out
            }
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
            MenuScreen.SignOutRequested -= SignOut;
            _fb?.Dispose();
        }

        // subscribeToAuthUser: every sign-in / sign-out
        void OnAuth(AuthUser u)
        {
            if (u?.Uid != _user?.Uid) _verifiedNow = false;   // a different account starts unconfirmed again
            _user = u;
            _authChecked = true;
            Reminders.Follow(_fb, u);   // the push reminders' token (2026-11-29)
            if (u == null)
            {
                _feed?.Dispose();
                _feed = null;
                _profile = null;
                _profileLoaded = false;
                _profileDirty = true;
                return;
            }
            if (_feed != null && _feed.Uid == u.Uid) return;
            _feed?.Dispose();
            _profile = null;
            _profileLoaded = false;
            _feed = _fb.Data.SubscribeToUserProfile(u.Uid);
            _feed.Changed += p => { _profile = p; _profileLoaded = true; _profileDirty = true; };
            _feed.Failed += e => Debug.LogWarning("[Firebase] profile: " + e.Message);
        }

        // (developer mode, the editor and development builds: the email check is skipped, as develop's SKIP_EMAIL_VERIFY)
        string StageNow() => AppStage.Of(_splashDone, _authChecked, _user, _verifiedNow || AuthModel.SkipEmailVerify, _offline);

        void Update()
        {
            // the splash moves on once sign-in is known and, signed in, the profile is here (App.js: and the catalog)
            if (_splash != null && AppStage.SplashReady(_authChecked, _user, _profileLoaded)) _splash.SetReady();
            var stage = StageNow();
            if (stage != _stage) Go(stage);
            if (_leaving.Count > 0 && _menu != null && _menu.Ready)
            {
                foreach (var g in _leaving) if (g != null) Destroy(g);
                _leaving.Clear();
                _cam.enabled = false;
            }
            if (_menu != null && (_profileDirty || _menuFresh))
            {
                _profileDirty = _menuFresh = false;
                _menu.SetPlayer(_offline || _profile == null ? null : HudValues.FromProfile(_profile));
            }
        }

        bool _menuFresh;
        readonly List<GameObject> _leaving = new List<GameObject>();

        void Go(string stage)
        {
            var was = _stage;
            _stage = stage;
            SquishSquad.Audio.Music.Follow(SquishSquad.Audio.Music.AppStageOf(stage), false);   // App.js's music effect
            // (2026-11-30: what's up stays till the menu is made behind it: MenuScreen.Ready)
            foreach (var g in _leaving) if (g != null) Destroy(g);
            _leaving.Clear();
            bool keep = stage == "menu" && _menu == null && PerfLab.StagedOpen;
            void Go(Component c) { if (c == null) return; if (keep) _leaving.Add(c.gameObject); else Destroy(c.gameObject); }
            if (was == "splash" && _splash != null) { Go(_splash); _splash = null; }
            if (_auth != null) { Go(_auth); _auth = null; }
            if (_verify != null) { Go(_verify); _verify = null; }
            if (stage != "menu" && _menu != null) { MenuScreen.SignOutRequested -= SignOut; Destroy(_menu.gameObject); _menu = null; }
            _cam.enabled = stage != "menu" || _leaving.Count > 0;
            switch (stage)
            {
                case "auth":
                    _auth = AuthView.Create(transform, _fb != null ? new FirebaseAuthBackend(_fb) : null, Toast);
                    break;
                case "verify":
                    _verify = VerifyView.Create(transform, _user?.Email, new FirebaseVerifyBackend(_fb), () => _verifiedNow = true, SignOut);
                    break;
                case "menu":
                    if (_menu == null)
                    {
                        _menu = MenuScreen.Instance != null ? MenuScreen.Instance : new GameObject("MainMenu").AddComponent<MenuScreen>();
                        MenuScreen.SignOutRequested += SignOut;
                    }
                    _menuFresh = true;
                    if (_fb != null && _user != null) _ = LevelsConfig.Load(_fb);   // the XP curve (config/levels)
                    if (_fb != null && _user != null) _ = Menu.Weather.Load(_fb);   // today's weather (config/weather)
                    if (_fb != null && _user != null) _ = Screens.RosterConfig.Load(_fb);   // which groups are out (config/roster)
                    break;
            }
        }

        // back to the app: the reminders' "last opened" (2026-11-29)
        void OnApplicationPause(bool paused)
        {
            if (!paused) Reminders.Resumed();
        }

        // App.js handleLogout -> logout()
        public void SignOut()
        {
            if (_offline) { _offline = false; return; }
            _fb?.Auth.SignOut();
        }

        public void Toast(string text)
        {
            _toast = text;
            _toastUntil = Time.unscaledTime + 1.8f;
        }

        // ---- dev: the menu without an account -------------------------------------------------------------------------
        static bool DevTools => Application.isEditor || Debug.isDebugBuild;
        static Rect DevRect => new Rect(Screen.width * 0.44f, 2f, Screen.width * 0.12f, Screen.height * 0.05f);

        /// <summary>Whether a touch at `dp` (from the top-left) is on the dev button (the screens ignore it).</summary>
        public static bool InDevPanel(Vector2 dp)
        {
            if (!DevTools || Instance == null || Instance._stage == "menu") return false;
            float k = Screen.height / 384f;
            return DevRect.Contains(new Vector2(dp.x * k, dp.y * k));
        }

        // (2026-11-29) OnGUI runs a few times every frame, in release builds too (for the toast): nothing is done while
        // nothing shows, and its styles are made once (they were new each call)
        GUIStyle _devStyle, _toastStyle;
        float _guiU;

        void OnGUI()
        {
            bool dev = DevTools && _stage != "menu" && _stage != "splash", toast = _toast != null && Time.unscaledTime < _toastUntil;
            if (!dev && !toast) return;
            float u = Screen.height / 384f;
            if (_devStyle == null || u != _guiU)
            {
                _guiU = u;
                _devStyle = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(10 * u) };
                _toastStyle = new GUIStyle(GUI.skin.box) { fontSize = Mathf.RoundToInt(13 * u), alignment = TextAnchor.MiddleCenter };
                _toastStyle.normal.textColor = Color.white;
            }
            if (dev && GUI.Button(DevRect, "Dev: menu offline", _devStyle)) _offline = true;
            if (toast) GUI.Box(new Rect(Screen.width * 0.25f, Screen.height * 0.44f, Screen.width * 0.5f, Screen.height * 0.1f), _toast, _toastStyle);
        }
    }
}
