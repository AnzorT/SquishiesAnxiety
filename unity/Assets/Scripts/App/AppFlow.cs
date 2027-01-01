// The app's start: the splash until it's known who plays (and, a player from before, the profile is here), then for somebody new
// the start (Screens/Start: birthday, nickname, first friend), else the Main Menu with the player's coins, gems, level and XP
// (subscribeToUserProfile).
// (2027-01-01, the user) Nobody registers or logs in. The first time, the phone's own Google Play Games account is asked for,
// without a window (App/PlayGames): a squad kept with it comes back by itself. Without one, the player is a guest, an account
// only this phone has, made as the start's answers are in, and kept with Google Play Games once it's there (App/FriendCards).
// Signing out is for developers only (Settings; the menu's dev panel).
//
// Before any of that, in debug builds only (the editor, a Development Build: the testers' APK; the user, 2026-12-13),
// the tester gate: the loading screen also waits for config/version's `latest`
// (Backend/AppVersion.cs); an app older than it gets the "Update needed" pop-up (UpdateView) after the loading screen,
// and nothing else: its buttons close the app. Read at most VersionWaitMs; unread (offline, an error), the last one
// read on this phone is used, and with none, nobody is stopped.
//
// Development builds and the editor also get a small "Dev" button on the start-up screens: the menu offline (the
// exported numbers, no account), as before this flow existed.
using System;
using System.Collections.Generic;
using SquishSquad.Backend;
using SquishSquad.Menu;
using SquishSquad.Screens;
using SquishSquad.Ui.Screens;
using UnityEngine;

namespace SquishSquad.App
{
    public sealed class AppFlow : MonoBehaviour
    {
        public static AppFlow Instance { get; private set; }

        FirebaseClient _fb;
        AuthUser _user;
        bool _authChecked, _splashDone, _offline;
        IProfileFeed _feed;
        IDictionary<string, object> _profile;
        bool _profileLoaded, _profileDirty;
        Camera _cam;
        SplashView _splash;
        StartScreen _start;
        AppStage.Ask _asked;     // what the start that's up asks
        bool _looked, _starting;  // (the phone's account was asked for; the start's answers are in, till it's over)
        string _playing;          // the player whose menu has been up with their squad
        const int PlayGamesWaitMs = 6000;
        UpdateView _update;
        bool _versionKnown, _outdated;
        string _latest;
        const int VersionWaitMs = 8000;
        const string LatestKey = "app.latestVersion";   // (PlayerPrefs: the last `latest` read)
        MenuScreen _menu;
        string _stage;
        string _toast;
        float _toastUntil;

        public string Stage => _stage;

        void Awake()
        {
            Billing.Profile = () => _profile;   // (who may buy, and the birthday's half price)
            SquishSquad.Audio.Music.Hold();   // (App.js musicHeld: silent until the game intro's lights have rung out)
            // the menu's pages (Characters, the Level Pass) read the signed-in player from here
            SquishSquad.Menu.CharactersPageLink.Source = () =>
                _offline || _fb == null || _user == null || _profile == null || string.IsNullOrEmpty(_user.Uid)
                    ? null
                    : new SquishSquad.Menu.CharactersPageLink.Player { Profile = _profile, Uid = _user.Uid, Fb = _fb };
            // (signed in, the profile on its way: not offline; 2026-12-19, a new player's house had the offline demo's squad)
            SquishSquad.Menu.CharactersPageLink.ProfileComing = () => !_offline && _fb != null && _user != null && !string.IsNullOrEmpty(_user.Uid) && _profile == null;
            Instance = this;
            // the achievements' moment waits while the start-up screens are up (2026-12-11)
            Screens.AchievementUnlockHost.Paused = () => _stage != "menu" || Tutorial.Holding;   // (and while the first-run tutorial runs)
            _cam = MenuScreen.CreateCamera(transform);
            useGUILayout = false;   // (OnGUI: GUI.*, no GUILayout, so no layout pass)
        }

        void Start()
        {
            LocalReminders.Resumed();   // (the app is open: what was armed when it was last left is taken back)
            _splash = SplashView.Create(transform);
            _splash.Finished += () => _splashDone = true;
            _stage = "splash";
            try
            {
                _fb = new FirebaseClient(FirebaseConfig.Live(), new PlayerPrefsAuthStore());
                _fb.Data.Log = s => Debug.Log("[Firebase] " + s);
                // (Squish Time's visits wait here for the server, and a refusal says no more than this)
                _fb.Data.VisitsDir = Application.persistentDataPath;
                _fb.Data.CoinsRefused = () => MainThread.Run(() => Toast("Something went wrong. Please try again later.", 4));
                _fb.Auth.AuthStateChanged += OnAuth;
                _ = _fb.Auth.Start();
                if (VersionGate) CheckVersion();
                else _versionKnown = true;   // (a release build: no version check)
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                _authChecked = true;   // no backend: signed out
                _versionKnown = true;
            }
        }

        /// <summary>Whether this build checks config/version: debug builds only (the user, 2026-12-13).</summary>
        static bool VersionGate => Debug.isDebugBuild;

        // config/version's `latest` against this build's version (Player Settings > Version), read signed out
        async void CheckVersion()
        {
            string latest = null;
            try
            {
                var read = AppVersion.FetchLatest(_fb);
                if (await System.Threading.Tasks.Task.WhenAny(read, System.Threading.Tasks.Task.Delay(VersionWaitMs)) == read)
                {
                    latest = await read;
                    PlayerPrefs.SetString(LatestKey, latest ?? "");
                    PlayerPrefs.Save();
                }
                else { Debug.LogWarning("[Version] config/version: no answer in time"); latest = PlayerPrefs.GetString(LatestKey, ""); }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Version] config/version: " + e.Message);
                latest = PlayerPrefs.GetString(LatestKey, "");
            }
            if (this == null) return;   // (the app closed meanwhile)
            _latest = latest;
            _outdated = AppVersion.IsOutdated(Application.version, latest);
            _versionKnown = true;
            Debug.Log($"[Version] this app {Application.version}, latest {(string.IsNullOrEmpty(latest) ? "(not set)" : latest)}{(_outdated ? ": out of date" : "")}");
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
            if (u?.Uid != _user?.Uid) MenuScreen.NewPlayer();   // (its own LEVEL UPs)
            _user = u;
            if (u != null || _looked) _authChecked = true;
            else { _looked = true; LookForSquad(); }
            DevSwitches.Follow(u);   // Developer mode's tester (the account's claim) and its test switches (2026-12-17)
            Reminders.Follow(_fb, u);   // the push reminders' token (2026-11-29)
            LocalReminders.Follow(u?.Uid);   // whose squad the phone's own reminders are for (2026-12-08)
            if (u == null)
            {
                _feed?.Dispose();
                _feed = null;
                _profile = null;
                _profileLoaded = false;
                _profileDirty = true;
                Achievements();
                return;
            }
            if (_feed != null && _feed.Uid == u.Uid) return;
            _feed?.Dispose();
            _profile = null;
            _profileLoaded = false;
            _feed = _fb.Data.SubscribeToUserProfile(u.Uid);
            _feed.Changed += p => { _profile = p; _profileLoaded = true; _profileDirty = true; Achievements(); };
            _feed.Failed += e => Debug.LogWarning("[Firebase] profile: " + e.Message);
            _ = _fb.Data.SendVisits(u.Uid);   // (left from the last time: the app was killed, or had no network)
            Achievements();   // (a new account: nothing watched until its profile is here)
        }

        string StageNow() => _outdated && _splashDone ? "update" : AppStage.Of(_stage, _splashDone, _authChecked, _user, _profileLoaded, _profile, _starting, _user != null && _playing == _user.Uid, _offline);

        // ---- who plays (nobody logs in) ---------------------------------------------------------------------------------

        // nobody's on this phone: a squad kept with its Google Play Games account comes back behind the loading screen, unasked
        async void LookForSquad()
        {
            try
            {
                if (PlayGames.Available)
                {
                    var look = Look();
                    if (await System.Threading.Tasks.Task.WhenAny(look, System.Threading.Tasks.Task.Delay(PlayGamesWaitMs)) == look) await look;
                }
            }
            catch (Exception e) { Debug.LogWarning("[PlayGames] " + e.Message); }
            if (this != null) _authChecked = true;   // (an answer after that: OnAuth, if nobody has begun by then)
        }
        System.Threading.Tasks.Task _signingIn;   // (on its way: the start's answers wait for it, so there's one player, not two)
        async System.Threading.Tasks.Task Look()
        {
            var code = await PlayGames.Code(false);
            if (code != null && _user == null && !_starting) await (_signingIn = _fb.Auth.SignInWithPlayGames(code));
        }

        const string NoNet = "Hm, that didn't work.\nIs the internet on?";

        // the start's answers: an account for them (a guest's, unless Google's is here), and the squad made by the server
        async System.Threading.Tasks.Task<string> Begin(string birthday, string nickname, string friend)
        {
            if (_fb == null) return NoNet;
            _starting = true;
            string wrong;
            try
            {
                if (_user == null && _signingIn != null) try { await _signingIn; } catch (Exception) { }
                if (_user == null) await _fb.Auth.SignInAnonymously();
                wrong = await _fb.Data.StartGame(birthday, nickname, friend);
            }
            catch (Exception e) { Debug.LogWarning("[Start] " + e.Message); wrong = "net"; }
            if (wrong == null) return null;   // (_starting until the player goes on: Started)
            _starting = false;
            return wrong == "nickname" ? "Let's pick\na kinder name!" : wrong == "birthday" ? "Hm, is that\nyour birthday?" : wrong == "friend" ? "Oh, they can't come!\nPick another friend." : NoNet;
        }
        void Started() => _starting = false;

        // "I have a squad": Google's window, and that account's squad
        async System.Threading.Tasks.Task<string> Find()
        {
            var code = await PlayGames.Code(true);
            if (code == null) return "Google Play\ndidn't answer!";
            var u = await _fb.Auth.SignInWithPlayGames(code);
            for (float until = Time.unscaledTime + 10; !_profileLoaded && Time.unscaledTime < until;) await System.Threading.Tasks.Task.Delay(100);
            if (!_profileLoaded) return NoNet;
            return AppStage.Asks(u, _profile) == AppStage.Ask.All ? "No squad there yet.\nLet's make one!" : null;
        }

        void Update()
        {
            // the splash moves on once sign-in is known and, signed in, the profile is here (App.js: and the catalog)
            if (_splash != null) _splash.Progress(_authChecked, _user != null, _profileLoaded);
            if (_splash != null && _versionKnown && AppStage.SplashReady(_authChecked, _user, _profileLoaded)) _splash.SetReady();
            var stage = StageNow();
            if (stage != _stage) Go(stage);
            // (who plays came in while the start was up, and only their birthday is missing, or the other way round)
            else if (stage == AppStage.Start && !_starting && !_start.Busy && (_user == null || _profileLoaded) && AppStage.Asks(_user, _profile) != _asked) OpenStart();
            if (stage == AppStage.Menu && !_offline && _user != null && _profileLoaded && AppStage.Asks(_user, _profile) == AppStage.Ask.Nothing) _playing = _user.Uid;
            if (_menuComing && _menu != null && _menu.Ready)
            {
                _menuComing = false;
                foreach (var g in _leaving) if (g != null) Destroy(g);
                _leaving.Clear();
                _cam.enabled = false;
                if (_splashHeld != null) { var held = _splashHeld; _splashHeld = null; LeaveSplash(held, true); }
            }
            if (_walletSeq != Tutorial.WalletSeq) { _walletSeq = Tutorial.WalletSeq; _profileDirty = true; }   // (the welcome gift opened)
            if (_menu != null && (_profileDirty || _menuFresh))
            {
                _profileDirty = _menuFresh = false;
                _menu.SetPlayer(_offline || _profile == null ? null : HudValues.FromProfile(_profile));
            }
        }

        bool _menuFresh;
        int _walletSeq;
        readonly List<GameObject> _leaving = new List<GameObject>();
        bool _menuComing;   // (made behind what's up: its camera comes when it's Ready)

        void Go(string stage)
        {
            var was = _stage;
            _stage = stage;
            SquishSquad.Audio.Music.Follow(SquishSquad.Audio.Music.AppStageOf(stage), false);   // App.js's music effect
            // (2026-11-30: what's up stays till the menu is made behind it: MenuScreen.Ready)
            foreach (var g in _leaving) if (g != null) Destroy(g);
            _leaving.Clear();
            bool keep = stage == "menu" && _menu == null && PerfLab.StagedOpen;
            void Take(Component c) { if (c == null) return; if (keep) _leaving.Add(c.gameObject); else Destroy(c.gameObject); }
            // the start-up screen fades away over the next screen (the user, 2026-11-30: the game itself under it)
            SplashView leaving = _splashHeld; _splashHeld = null;
            if (was == "splash" && _splash != null) { leaving = _splash; _splash = null; }
            if (_start != null) { Take(_start); _start = null; }
            if (_update != null) { Take(_update); _update = null; }
            if (stage != "menu" && _menu != null) { MenuScreen.SignOutRequested -= SignOut; Destroy(_menu.gameObject); _menu = null; }
            _cam.enabled = stage != "menu" || _splashOver || keep;
            _menuComing = keep;
            switch (stage)
            {
                case AppStage.Start:
                    OpenStart();
                    break;
                case "update":
                    _update = UpdateView.Create(transform, Application.version, _latest);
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
                    if (_fb != null && _user != null) _ = SquishSquad.Games.Feed.FoodLists.Load(_fb);   // the feeding game's food lists (config/foods)
                    if (_fb != null && _user != null) _ = SquishSquad.House.HouseGames.Load(_fb);   // the games each house room hides (config/hiddenGames)
                    break;
            }
            // (the menu is made behind it over some frames: it fades once the menu is up, Update)
            Achievements();
            if (leaving != null) { if (keep) _splashHeld = leaving; else LeaveSplash(leaving, stage == "menu"); }
        }
        void OpenStart()
        {
            if (_start != null) Destroy(_start.gameObject);
            _asked = AppStage.Asks(_user, _profile);
            _start = StartScreen.Create(transform, _asked == AppStage.Ask.Birthday, Begin, _user == null && PlayGames.Available ? Find : (Func<System.Threading.Tasks.Task<string>>)null, Started);
        }
        SplashView _splashHeld;
        // (the next screen is up: the start-up screen fades away over it; over the menu, on its layer)
        void LeaveSplash(SplashView leaving, bool overMenu)
        {
            if (overMenu) SplashOverMenu(true);
            leaving.Leave(overMenu, () => { if (overMenu) SplashOverMenu(false); });
        }

        // the player the achievements' moment watches (2026-12-11): the signed-in profile, or offline
        // (2026-12-19) and the device's own saves kept on the account (SaveSyncHost: the achievements' counters and moments
        // shown, the house's and the park's game records), read back at sign-in
        void Achievements()
        {
            Screens.AchievementUnlockHost.Player(_user?.Uid, _profile, _offline);
            SaveSyncHost.Player(_fb, _user?.Uid, _offline);
        }

        // back to the app: the reminders' "last opened" (2026-11-29). (2026-12-08) The squad's needs reminded of by the
        // phone itself (LocalReminders): armed as the app goes to the background, all taken back when it comes back
        void OnApplicationPause(bool paused)
        {
            // (2027-01-01: what waits to be saved goes out now, and the profile isn't read while nobody looks)
            if (_feed != null) _feed.Paused = paused;
            if (paused) { _ = _fb?.Data.SendLater(); LocalReminders.Paused(); return; }
            Reminders.Resumed();
            LocalReminders.Resumed();
        }

        void OnApplicationQuit() => LocalReminders.Paused();

        // Over the menu (its own camera), the fading start-up screen is drawn by this camera alone, on its layer, after
        // the menu's and without clearing it; after it, this camera is as it was.
        bool _splashOver;
        void SplashOverMenu(bool on)
        {
            _splashOver = on;
            int bit = 1 << SplashView.Layer;
            if (on)
            {
                _cam.enabled = true;
                _cam.clearFlags = CameraClearFlags.Depth;
                _cam.cullingMask = bit;
                _cam.depth = 50;
                foreach (var c in Camera.allCameras) if (c != _cam) c.cullingMask &= ~bit;
            }
            else
            {
                _cam.clearFlags = CameraClearFlags.SolidColor;
                _cam.cullingMask = ~0;
                _cam.depth = 0;
                _cam.enabled = _stage != "menu";
            }
        }

        /// <summary>Developers' only: nobody is signed in any more, and the start comes up.</summary>
        public void SignOut()
        {
            _looked = true;
            if (_offline) { _offline = false; return; }
            _fb?.Auth.SignOut();
        }

        public void Toast(string text) => Toast(text, 1.8f);
        public void Toast(string text, float seconds)
        {
            _toast = text;
            _toastUntil = Time.unscaledTime + seconds;
        }

        // ---- dev: the menu without an account -------------------------------------------------------------------------
        static bool DevTools => Application.isEditor || Debug.isDebugBuild;
        static Rect DevRect => new Rect(Screen.width * 0.44f, 2f, Screen.width * 0.12f, Screen.height * 0.05f);

        /// <summary>Whether a touch at `dp` (from the top-left) is on the dev button (the screens ignore it).</summary>
        public static bool InDevPanel(Vector2 dp)
        {
            if (!DevTools || Instance == null || Instance._stage == "menu" || Instance._stage == "update") return false;
            float k = Screen.height / 384f;
            return DevRect.Contains(new Vector2(dp.x * k, dp.y * k));
        }

        // (2026-11-29) OnGUI runs a few times every frame, in release builds too (for the toast): nothing is done while
        // nothing shows, and its styles are made once (they were new each call)
        GUIStyle _devStyle, _toastStyle;
        float _guiU;

        void OnGUI()
        {
            bool dev = DevTools && _stage != "menu" && _stage != "splash" && _stage != "update", toast = _toast != null && Time.unscaledTime < _toastUntil;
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
