// Settings in Unity (SettingsView on screen): the menu's gear opens it. Nickname → UserData.UpdateNickname, Send
// feedback → UserData.SubmitFeedback, Replay tutorial → the tutorial step 'start', Stats → StatsScreen over it (its
// back returns here, as App.js openFromSettings). Save my squad (a guest's) → its card (App/FriendCards). LOG OUT (developers' only: nobody logs
// in any more) calls OnLogout (the app's sign-out: the host's). Delete my game data (2026-12-27; Google Play and the App Store ask for it) → LeaveScreen over it; not shown offline (no account). Privacy
// policy (2026-12-28) → its page (functions/privacyPage.js) in the browser; Ad choices → Google's own (Ui/AdHook). Music /
// Sound effects are Sfx's switches (soundSettings.json, as the app). The DEVELOPER section shows in debug builds (the
// Editor and Development Builds: Dev), for an account with the tester claim (REDESIGN_V6 ruling 5: every build), and
// once developer mode is on (the version tapped 7 times; kept in PlayerPrefs: DevMode): the FPS counter (App/FpsCounter,
// kept for the next launch; the host hears OnToggleFps) and Developer mode (the user's ask of 2026-12-08: coins, gems
// and level; since 2026-12-17 a full-screen page, DevDashboardScreen: the wallet, the level, the test switches, the
// reset) → testWallet (the function refuses accounts without the tester claim: "Not a tester account";
// tools/admin/tester.mjs gives it). Typing goes through App/TextEntry (the phone's keyboard).
using System;
using System.Collections.Generic;
using SquishSquad.App;
using SquishSquad.Backend;
using UnityEngine;

namespace SquishSquad.Screens
{
    public sealed class SettingsScreen : ScreenViewHost
    {
        public Action OnLogout, OnToggleFps;
        IDictionary<string, object> _profile;
        FirebaseClient _fb;
        string _uid;
        readonly TextEntry _entry = new TextEntry();
        StatsScreen _stats;
        DevDashboardScreen _devPage;
        LeaveScreen _leave;

        /// <summary>A debug build (the Editor, or a Development Build): Settings' DEVELOPER section shows.</summary>
        public static bool Dev => Application.isEditor || Debug.isDebugBuild;

        const string DevModeKey = "squishsquad.devmode";
        /// <summary>Developer mode switched on (the version tapped 7 times), kept on this device.</summary>
        public static bool DevMode
        {
            get => PlayerPrefs.GetInt(DevModeKey, 0) == 1;
            set { PlayerPrefs.SetInt(DevModeKey, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static SettingsScreen Create(Transform parent, IDictionary<string, object> profile, FirebaseClient fb, string uid, float screenW = 0, float screenH = 0)
        {
            var s = Make<SettingsScreen>(parent, "Settings", screenW, screenH);
            s._profile = profile; s._fb = fb; s._uid = uid;
            s.Follow(fb?.Data.Feed);
            return s;
        }

        SettingsView V => (SettingsView)View;

        protected override IScreenView Build(float w, float h)
        {
            string nick = Prof.Str(Prof.Get(_profile, "nickname")) ?? "Squisher";
            SettingsView v = null;
            bool dev = Dev || DevMode || (_fb?.Auth.CurrentUser?.Tester ?? false);
            v = new SettingsView(nick, dev, w, h, Clock, SquishSquad.Audio.Sfx.MusicOn, SquishSquad.Audio.Sfx.EffectsOn, FpsCounter.On, _fb != null && !string.IsNullOrEmpty(_uid), SquishSquad.Ui.AdHook.HasChoices(),
                feedback: !Birthday.Child(_profile), saved: !PlayGames.Available || _fb == null ? (bool?)null : !FriendCards.CanSave(_fb))
            {
                Version = Application.version,
                OnBack = Exit,
                OnLogout = () => OnLogout?.Invoke(),
                OnSaveSquad = OpenSave,
                OnToggleFps = () => { FpsCounter.On = v.Fps; OnToggleFps?.Invoke(); },
                // (Sfx keeps them in soundSettings.json and mirrors them to PlayerPrefs squishsquad.sound.*)
                OnSound = (m, e) => { SquishSquad.Audio.Sfx.SetMusicOn(m); SquishSquad.Audio.Sfx.SetEffectsOn(e); },
                OnSaveNickname = n => { if (_fb != null && _uid != null) _ = _fb.Data.UpdateNickname(_uid, n); },
                OnSubmitFeedback = t => _fb != null && _uid != null ? _fb.Data.SubmitFeedback(_uid, t) : System.Threading.Tasks.Task.CompletedTask,
                OnDeleteAccount = OpenLeave,
                OnPrivacy = () => Application.OpenURL(FirebaseConfig.PrivacyUrl),
                OnAdChoices = () => SquishSquad.Ui.AdHook.OpenChoices?.Invoke(),
                OnReplayTutorial = () => { if (_fb != null && _uid != null) _ = _fb.Data.SetTutorialStep(_uid, "start"); },
                OnOpenStats = OpenStats,
                OnOpenDev = OpenDev,
                OnDevMode = () => { DevMode = true; Rebuild(); ((SettingsView)View).Say("Developer mode is on!"); },
            };
            return v;
        }

        FriendCardScreen _save;
        void OpenSave()
        {
            if (_save != null) return;
            _save = FriendCardScreen.Create(transform.parent, ShopScreen.BuddyKey(_profile) ?? "mittens", FriendCards.SavePage(_fb), ScreenW, ScreenH);
            _save.OnExit = () => { Destroy(_save.gameObject); _save = null; gameObject.SetActive(true); Rebuild(); };
            gameObject.SetActive(false);
        }

        void OpenLeave()
        {
            if (_leave != null) return;
            _leave = LeaveScreen.Create(transform.parent, _profile, _fb, ScreenW, ScreenH);
            _leave.OnExit = () => { Destroy(_leave.gameObject); _leave = null; gameObject.SetActive(true); };
            _leave.OnFeedback = () => { _leave.OnExit(); V.OpenFeedback(); };
            gameObject.SetActive(false);
        }

        // (2026-12-17) Developer mode, full screen (before, the small Test wallet popup over Settings): Settings comes back
        // as it was, its FPS switch following the page's
        void OpenDev()
        {
            if (_devPage != null) return;
            _devPage = DevDashboardScreen.Create(transform.parent, _profile, _fb, _uid, ScreenW, ScreenH);
            _devPage.OnToggleFps = () => OnToggleFps?.Invoke();
            _devPage.OnExit = () => { Destroy(_devPage.gameObject); _devPage = null; gameObject.SetActive(true); V.SetFps(FpsCounter.On); };
            gameObject.SetActive(false);
        }

        void OpenStats()
        {
            if (_stats != null) return;
            _stats = StatsScreen.Create(transform.parent, _profile, _fb?.Data.Feed, null, ScreenW, ScreenH);
            _stats.OnExit = () => { Destroy(_stats.gameObject); _stats = null; gameObject.SetActive(true); };
            gameObject.SetActive(false);
        }

        protected override void Frame()
        {
            var v = V;
            if (v.Focused != null)
            {
                bool number = v.Focused.StartsWith("w");
                if (_entry.Field != v.Focused) _entry.Focus(v.Focused, v.TextOf(v.Focused), number ? TextEntry.Kind.Number : TextEntry.Kind.Text, v.Focused == "nick" ? 10 : 0, v.Focused == "nick" ? "Your name" : "");
                var was = v.TextOf(v.Focused);
                var t = _entry.Poll(was);
                if (t != was) v.SetText(v.Focused, t);
                if (_entry.Field == null) { if (v.Focused == "nick") v.Save(); v.Blur(); }
                v.CaretOn = _entry.CaretOn;
            }
            else if (_entry.Field != null) _entry.Blur();
        }

        protected override bool Covered => _entry.Covered;

        protected override void Back() => V.Back();

        protected override void ProfileChanged(IDictionary<string, object> profile)
        {
            _profile = profile;
            V.Nickname = Prof.Str(Prof.Get(profile, "nickname")) ?? V.Nickname;
            V.Wallet?.SetWallet(Prof.Num(Prof.Get(profile, "coins")), Prof.Num(Prof.Get(profile, "gems"), 30), Progression.Level(profile));
        }
    }
}
