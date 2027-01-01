// Developer mode in Unity, full screen (DevDashboardView on screen; the user, 2026-12-17), opened from Settings'
// "Developer mode" row; its back orb (or Android's back) calls OnExit (Settings comes back, as from Stats).
//   - the wallet and level: the testWallet Cloud Function (it checks the tester claim on the server: "Not a tester
//     account" for anyone else). After each call the profile is read again at once (the feed's Refresh: before, the
//     menu, the house and the old panel showed the old numbers for up to 15 s, the feed's poll, so a second + set the
//     same level again), and a level set tells the menu (MenuScreen.DevLevelSet) the LEVEL UP card waits for the next.
//   - the switches: DevTools (All levels open, God mode, Full needs, Free purchases, Ads as in Europe; kept on the device: App/DevReset's DevSwitches), FpsCounter.
//   - RESET EVERYTHING: testWallet reset 'all' (the account as a new player's, its Crib and house saves gone), then this
//     device's saves (DevReset.WipeDevice: what PlayerPrefs keeps but the sign-in, sound, FPS and developer switches),
//     then the app starts again (DevReset.Restart), so the tutorial runs from its first step.
//   - the gem jar's "Fill it up": testWallet jar 'fill', then the Shop over this page, on its Deals tab, where the jar is seen
//     filling (ShopScreen.FillJar) and can be opened; its back comes back here.
// Typing goes through App/TextEntry (the phone's number keyboard).
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SquishSquad.App;
using SquishSquad.Backend;
using UnityEngine;

namespace SquishSquad.Screens
{
    public sealed class DevDashboardScreen : ScreenViewHost
    {
        public Action OnToggleFps;
        IDictionary<string, object> _profile;
        FirebaseClient _fb;
        string _uid;
        readonly TextEntry _entry = new TextEntry();

        public static DevDashboardScreen Create(Transform parent, IDictionary<string, object> profile, FirebaseClient fb, string uid, float screenW = 0, float screenH = 0)
        {
            var s = Make<DevDashboardScreen>(parent, "Developer mode", screenW, screenH);
            s._profile = profile; s._fb = fb; s._uid = uid;
            s.Follow(fb?.Data.Feed);
            return s;
        }

        DevDashboardView V => (DevDashboardView)View;

        protected override IScreenView Build(float w, float h)
        {
            DevSwitches.Follow(_fb?.Auth.CurrentUser);
            if (!DevTools.Tester && !string.IsNullOrEmpty(_uid)) GUIUtility.systemCopyBuffer = _uid;
            return new DevDashboardView(w, h, Clock, DevTools.Tester, Prof.Num(Prof.Get(_profile, "coins")), Prof.Num(Prof.Get(_profile, "gems"), 30), Progression.Level(_profile),
                DevTools.AllLevelsSwitch, DevTools.GodSwitch, DevTools.FullNeedsSwitch, DevTools.FreeBuysSwitch, FpsCounter.On, DevTools.EuropeAdsSwitch)
            {
                PlayerId = string.IsNullOrEmpty(_uid) ? null : _uid,
                OnBack = Exit,
                OnCall = Call,
                OnSwitch = (k, on) =>
                {
                    if (k == "all") DevSwitches.SetAllLevels(on);
                    else if (k == "god") DevSwitches.SetGod(on);
                    else if (k == "needs") DevSwitches.SetFullNeeds(on);
                    else if (k == "buys") DevSwitches.SetFreeBuys(on);
                    else if (k == "europe") DevSwitches.SetEuropeAds(on);
                    else { FpsCounter.On = on; OnToggleFps?.Invoke(); }
                },
                OnReplayTutorial = () => { if (_fb != null && _uid != null) _ = _fb.Data.SetTutorialStep(_uid, "start"); },
                OnReset = ResetAll,
                OnJarFilled = ShowJar,
            };
        }

        async Task<object> Call(IDictionary<string, object> data)
        {
            if (_fb == null) throw new InvalidOperationException("offline: no account to set");
            var res = await ScreenWrites.TestWallet(_fb.Functions, data, DateTime.Now);
            if (data.TryGetValue("level", out var lv)) SquishSquad.Menu.MenuScreen.DevLevelSet((int)Prof.Num(lv));
            try { if (_fb.Data.Feed != null) await _fb.Data.Feed.Refresh(); } catch (Exception) { }
            return res;
        }

        ShopScreen _shop;
        void ShowJar(double from, double to)
        {
            if (_shop != null || this == null) return;
            // (the answer is ahead of the feed: the Shop opens with the jar as the server has it now)
            var p = new Dictionary<string, object>(_profile ?? new Dictionary<string, object>());
            var had = Prof.Map(Prof.Get(p, "gemJar"));
            p["gemJar"] = new Dictionary<string, object>(had ?? new Dictionary<string, object>()) { ["gems"] = to };
            _shop = ShopScreen.Create(transform.parent, p, _fb, _uid, "deals", null, ScreenW, ScreenH);
            _shop.ConnectBilling();
            _shop.FillJar(from, to);
            _shop.OnExit = () => { Destroy(_shop.gameObject); _shop = null; gameObject.SetActive(true); };
            gameObject.SetActive(false);
        }

        async Task ResetAll()
        {
            if (_fb == null) throw new InvalidOperationException("offline: no account to reset");
            // the account first (the server checks the claim; a refusal leaves everything as it was), then this device, then
            // the app from its start: nothing still open can write the old game back
            await ScreenWrites.TestWallet(_fb.Functions, new Dictionary<string, object> { ["reset"] = "all" }, DateTime.Now);
            Debug.Log("[DevMode] the account was reset: wiping this device's saves and starting again");
            DevReset.WipeDevice();
            DevReset.Restart();
        }

        protected override void Frame()
        {
            var v = V;
            if (v.Focused != null)
            {
                if (_entry.Field != v.Focused) _entry.Focus(v.Focused, v.TextOf(v.Focused), TextEntry.Kind.Number, v.Focused == "level" ? 3 : 8, "");
                var was = v.TextOf(v.Focused);
                var t = _entry.Poll(was);
                if (t != was) v.SetText(v.Focused, t);
                if (_entry.Field == null) v.Commit();
                v.CaretOn = _entry.CaretOn;
            }
            else if (_entry.Field != null) _entry.Blur();
        }

        protected override bool Covered => _entry.Covered;

        protected override void Back() => V.Back();

        protected override void ProfileChanged(IDictionary<string, object> profile)
        {
            _profile = profile;
            V.SetWallet(Prof.Num(Prof.Get(profile, "coins")), Prof.Num(Prof.Get(profile, "gems"), 30), Progression.Level(profile));
        }
    }
}
