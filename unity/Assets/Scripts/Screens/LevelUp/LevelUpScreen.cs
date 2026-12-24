// The LEVEL UP screen in Unity (LevelUpFlow on screen: LevelUpView, its COLLECT, the chests' smash), over whatever screen
// is up when the level comes (the user, 2026-12-08: "the level up can be done from any screen"). The menu opens it when
// the player's level is past the one they last saw (profile.lvSeen, App.js's level-up card) and pauses the screen under
// it (switched off, drawn as it was) till it's gone. Some screens draw with cameras of their own (the house, the yard
// games, the feeding game, Sleepover: depth 20), so this one draws in its own world (Off, apart from theirs) with a
// camera of its own over theirs (depth 40, under the start-up screen's 50), which doesn't clear what's under it.
// COLLECT claims the levels' prizes from the server (squad levelClaim / levelClaimAll, as the Level Road's CLAIM and
// CLAIM ALL: ShopWrites); a test (the dev panel, PerfLab levelup=N) pays nothing (LevelUnlocks.TestClaim: what the road
// shows, the chests made-up rolls). Its card pictures are decoded off the main thread while the crests play.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SquishSquad.App;
using SquishSquad.Menu;
using UnityEngine;

namespace SquishSquad.Screens
{
    public sealed class LevelUpScreen : ScreenViewHost
    {
        /// <summary>Its world's x (px): apart from the menu's (0), the yard games' (20000), the feeding game's (30000) and
        /// Sleepover's (32000).</summary>
        public const float Off = 40000;
        /// <summary>Its camera's depth: over the screens' cameras (0, 20), under the start-up screen's (50).</summary>
        public const float CameraDepth = 40;
        /// <summary>Where its card pictures are (let go when it closes: Forget).</summary>
        public static string CardPictures => LevelPassLayout.Root + "card/";

        /// <summary>It's gone (true: COLLECT went through): the host takes it away (Remove).</summary>
        public Action<bool> OnDone;

        int _from, _to;
        bool _test, _prize, _done;
        List<LevelUpView.Card> _cards;
        LevelUpFlow _flow;
        GameObject _holder;

        /// <summary>One is on screen (the "achievement unlocked!" moment waits till it's gone: AchievementUnlockHost).</summary>
        public static bool Up => _live != null && _live.enabled;
        static LevelUpScreen _live;

        /// <summary>For going up from level `from` to `to`; `test`: nothing claimed (the dev panel, PerfLab); `held`: no
        /// prize at all, only what the levels open (the tutorial's level 3: its road prize stays on the Level Road to be
        /// claimed there).</summary>
        public static LevelUpScreen Create(Transform parent, int from, int to, bool test, bool held = false)
        {
            float w = Screen.width, h = Screen.height;
            var holder = new GameObject("Level Up");
            holder.transform.SetParent(parent, false);
            holder.transform.localPosition = new Vector3(Off, 0, 0);
            var camGo = new GameObject("Level Up camera");
            camGo.transform.SetParent(holder.transform, false);
            camGo.transform.localPosition = new Vector3(w / 2f, -h / 2f, -5f);
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = h / 2f; cam.depth = CameraDepth;
            cam.clearFlags = CameraClearFlags.Depth;   // (what's under it stays: the screen it came over)
            cam.nearClipPlane = -10; cam.farClipPlane = 10;
            cam.allowHDR = false; cam.allowMSAA = false;   // (as the menu's: no float or multisampled screen)
            var s = Make<LevelUpScreen>(holder.transform, "Level Up screen", w, h);
            _live = s;
            s._holder = holder;
            s._from = from; s._to = to; s._test = test || held;
            // a chest prize's group: today's first HOT group that's out (as the Level Pass shows it)
            LevelPassModel.GroupIsOut ??= k => ShopData.GroupOut(k, RosterConfig.Hidden);
            s._cards = LevelUnlocks.Cards(LevelPassPage.Layout, from, to, CharactersPageLink.Today(), out s._prize, !held);
            // (signed in: COLLECT only when the server's road has a prize waiting in those levels)
            if (!s._test) s._prize = Waiting(from, to).Count > 0;
            // (their pictures decoded off the main thread now, while the crests play: they're wanted ~3 s on)
            if (Application.isPlaying) ScreenHost.DecodeAhead(s._cards.ConvertAll(c => c.Picture));
            return s;
        }

        protected override IScreenView Build(float w, float h)
        {
            var (coins, gems, _) = LevelUnlocks.Prizes(LevelPassPage.Layout, _from, _to, CharactersPageLink.Today());
            var (c0, g0) = Wallet();
            var view = new LevelUpView(_from, _to, _cards, _prize, w, h, Clock) { Coins = c0, Gems = g0, ExpectCoins = coins, ExpectGems = gems };
            var p = CharactersPageLink.Get();
            _flow = new LevelUpFlow(view, w, h, Clock, ShopScreen.BuddyKey(p?.Profile ?? new Dictionary<string, object>()))
            {
                OnDone = Done,
                Wallet = Wallet,
                Claim = _test ? (Func<Task<LevelUpClaim>>)TestClaim : ServerClaim,
            };
            return _flow;
        }

        protected override void Back() => _flow?.Back();

        void Done(bool collected)
        {
            if (_done) return;
            _done = true;
            OnDone?.Invoke(collected);
        }

        /// <summary>Takes it away (its camera, its pieces) and lets go of its card pictures.</summary>
        public void Remove()
        {
            enabled = false;   // (its last frame isn't shown: its pictures are let go now)
            if (_holder != null) Destroy(_holder);
            ScreenHost.ForgetPictures(CardPictures);
        }

        // the wallet now (the counters count up from it): the player's, or offline the menu's made-up one
        static (double coins, double gems) Wallet()
        {
            var p = CharactersPageLink.Get();
            if (p?.Profile != null) return ShopData.Wallet(p.Profile);
            var h = HudValues.Baked;
            return (SquishSquad.Backend.OfflineWallet.Coins(h.Coins), h.Gems);
        }

        // the levels after `from` up to `to` whose prize on the server's road waits (not claimed yet)
        static List<int> Waiting(int from, int to)
        {
            var l = new List<int>();
            var p = CharactersPageLink.Get();
            if (p?.Profile == null) return l;
            ShopData.Ensure();
            var road = Prof.List(Prof.Get(ShopData.Levels, "road"));
            var got = Prof.Map(Prof.Get(p.Profile, "levelGot"));
            for (int lv = Math.Max(1, from + 1); lv <= to; lv++)
                if (road != null && lv <= road.Count && !Prof.Truthy(Prof.Get(got, lv.ToString(System.Globalization.CultureInfo.InvariantCulture)))) l.Add(lv);
            return l;
        }

        // COLLECT signed in: the server pays (the Level Road's CLAIM for one level, CLAIM ALL for more); what it paid flies
        async Task<LevelUpClaim> ServerClaim()
        {
            var p = CharactersPageLink.Get();
            if (p?.Fb == null) return new LevelUpClaim { Error = "offline" };
            var levels = Waiting(_from, _to);
            if (levels.Count == 0) return new LevelUpClaim();
            var got = new List<IDictionary<string, object>>();
            try
            {
                if (levels.Count > 1)
                {
                    var all = await ShopWrites.Squad(p.Fb.Functions, "levelClaimAll", new Dictionary<string, object>(), DateTime.Now);
                    foreach (var r in Prof.List(Prof.Get(all, "results")) ?? new List<object>()) if (Prof.Map(r) is IDictionary<string, object> m) got.Add(m);
                }
                else got.Add(await ShopWrites.Squad(p.Fb.Functions, "levelClaim", new Dictionary<string, object> { ["i"] = (double)levels[0] }, DateTime.Now));
            }
            catch (SquadError e) { return new LevelUpClaim { Error = e.Message }; }
            catch (Exception e) { Debug.LogWarning("[LevelUp] claim failed: " + e.Message); return new LevelUpClaim { Error = "error" }; }
            var c = new LevelUpClaim();
            foreach (var r in got)
            {
                string kind = Prof.Str(Prof.Get(r, "kind"));
                if (kind == "coins") c.Coins += Prof.Num(Prof.Get(r, "n"));
                else if (kind == "gems") c.Gems += Prof.Num(Prof.Get(r, "n"));
                else if (kind == "chest" && Prof.Map(Prof.Get(r, "chest")) is IDictionary<string, object> chest) c.Chests.Add(chest);
            }
            return c;
        }

        // COLLECT in a test: what the road shows, after a moment (as the server's answer would come), paid nowhere
        Task<LevelUpClaim> TestClaim()
        {
            var tcs = new TaskCompletionSource<LevelUpClaim>();
            var c = LevelUnlocks.TestClaim(LevelPassPage.Layout, _from, _to, CharactersPageLink.Today());
            Clock.SetTimeout(() => tcs.SetResult(c), 600);
            return tcs.Task;
        }
    }
}
