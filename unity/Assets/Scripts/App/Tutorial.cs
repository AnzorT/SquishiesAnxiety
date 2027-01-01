// The first-run tutorial (TUTORIAL_PLAN.md, agreed with the user 2026-12-15): the player's first friend (Mittens, until 2027-01-01) shows a new player round, step by
// step, over whatever screen is up. Built so far: step 0 (hi, and the welcome gift: a treasure chest that bursts open
// in a flash, the menu's wallet going from 0 to what the player has), step 1 (PLAY, the Game Park's cards, Squish Time in
// 2D, earn 100 coins, back out), step 2 (home from the park, the Shop: the groups' chests and their rarities, a Snack
// Shack Common bought with the 500 coins, its card and copies' bar, COLLECT, home: Characters) and step 3 (the XP for
// level 2 given, LEVEL UP with Cribfluf's card and the level's 300 coins, the level crest, the games collage: where XP
// and coins come from, the gems and the Shop's Gems page, CRIBFLUF lit). It ends
// there (2027-01-01): steps 4 to 8 (the house, kitchen, bath, bedroom, daily challenges) were taken out of a new player's
// way, each of those is shown by its LEVEL UP card when it opens; they still run in the lab (PerfLab tut=4..8).
//   Who: a new account (UserData.CreateUserProfile and the server's sign-in with a provider write `tut: "0"`); an old
//   profile has no `tut` and never gets it. Settings' Replay (developer mode) writes "start": step 0 again, the gift not
//   paid twice. The step is saved on the profile as it's reached (`tut`), so closing the app goes on from that step's
//   start; each reward is written with its mark in one write (`tutPaid`), never twice.
//   While it runs (Running): only what's lit can be tapped (Blocks: the screens that read their own touches skip a press
//   that starts anywhere else; the tutorial takes it as "go on"), Android's back does nothing (BlocksBack), and the start
//   of the day (spin, streak), LEVEL UP, the challenge banner and achievements wait (Holding).
//   Its own world (x = 80000) and camera (depth 62, over the challenge banner's 61), on only while it shows; its pieces
//   and their pictures go once it's gone (OPTIMIZATION.md, as App/DailyPopup). PerfLab `tut=N`: offline from step N,
//   nothing written (to measure it with tools/unity/perf/lab.sh).
using System;
using System.Collections.Generic;
using System.Linq;
using SquishSquad.Anim;
using SquishSquad.Menu;
using SquishSquad.Screens;
using SquishSquad.Ui;
using UnityEngine;

namespace SquishSquad.App
{
    public sealed class Tutorial : MonoBehaviour
    {
        const float Off = 80000;
        /// <summary>The last step this build runs (TUTORIAL_PLAN's steps: 0 hi and the gift, 1 Squish Time, 2 the Shop, 3 level 2).</summary>
        public const int LastBuilt = TutorialSteps.LastBuilt;
        public const double GiftCoins = 400, GiftGems = 600, SquishGoal = 100;
        static Tutorial _it;

        // ---- what the rest of the app asks ---------------------------------------------------------------------------------
        /// <summary>A step is running.</summary>
        public static bool Running => _it != null && _it._step >= 0;
        /// <summary>The start of the day, LEVEL UP, the challenge banner and achievements wait: a step runs, or the profile is
        /// at one that will (so the spin doesn't come up first).</summary>
        public static bool Holding => Running || ProfileStep >= 0 || (PerfLab.Tut >= 0 && !_labDone);

        // the signed-in profile's step, looked at every 15 frames (CharactersPageLink.Get makes its answer each call)
        static int _stepFrame = -100, _profileStep = -1;
        static int ProfileStep
        {
            get
            {
                if (Time.frameCount - _stepFrame < 15) return _profileStep;
                _stepFrame = Time.frameCount;
                return _profileStep = StepOf(CharactersPageLink.Get()?.Profile);
            }
        }
        /// <summary>Android's back does nothing.</summary>
        public static bool BlocksBack => Running;
        /// <summary>Squish Time's "ouch" for fast jabs is off.</summary>
        public static bool NoPunish => Running;

        // ---- the wallet before the welcome gift ------------------------------------------------------------------------------
        // The menu shows 0 coins and 0 gems till the gift is opened (TutorialSteps.GiftWaiting); under the gift's flash they
        // become what the player has, the gift's coins counted in even before the write that pays them comes back.
        static bool _walletOpen;
        /// <summary>Goes up when what the wallet shows changes (AppFlow gives the menu the profile again).</summary>
        public static int WalletSeq;
        static HudValues Wallet(IDictionary<string, object> p, HudValues v)
        {
            bool paid = TutorialSteps.GiftPaid(p);
            if (!_walletOpen && TutorialSteps.GiftWaiting(p)) { v.Coins = 0; v.Gems = 0; }
            else if (_walletOpen && _paying && !paid) v.Coins += GiftCoins;
            return v;
        }
        static bool _paying;

        /// <summary>This frame's press is the tutorial's: the screen under it skips it (a press that starts off what's lit,
        /// till it's lifted). Read it where the screen reads its touches.</summary>
        public static bool Blocks { get { Poll(); return _swallow; } }

        // the press, read once a frame (whoever asks first): blocked from where it started till it's lifted
        static int _polled = -1;
        static bool _swallow, _pressBlocked, _pressed;
        static bool _tapFrame;   // a blocked press was lifted this frame: the tutorial's tap
        static Vector2 _tapDp;   // where it was lifted (screen dp from the top left)
        static void Poll()
        {
            if (_polled == Time.frameCount) return;
            _polled = Time.frameCount;
            _tapFrame = false;
            bool down, held, up; Vector2 pos;
            if (Input.touchCount > 0)
            {
                var t = Input.GetTouch(0);
                pos = t.position; down = t.phase == TouchPhase.Began; up = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled; held = !up;
            }
            else { pos = Input.mousePosition; down = Input.GetMouseButtonDown(0); up = Input.GetMouseButtonUp(0); held = Input.GetMouseButton(0); }
            if (down)
            {
                _pressed = true;
                var dp = new Vector2(pos.x / UiPiece.PxPerDp, (Screen.height - pos.y) / UiPiece.PxPerDp);
                _pressBlocked = Running && !(_it._allow?.Invoke(dp) ?? false);
            }
            _swallow = _pressed && _pressBlocked && (down || held || up);
            if (up && _pressed) { if (_pressBlocked) { _tapFrame = true; _tapDp = new Vector2(pos.x / UiPiece.PxPerDp, (Screen.height - pos.y) / UiPiece.PxPerDp); } _pressed = false; _pressBlocked = false; }
            if (!down && !held && !up) { _pressed = false; _pressBlocked = false; }
        }

        /// <summary>Makes the host (once; it lives for the app's life).</summary>
        public static void Ensure()
        {
            if (_it != null) return;
            var go = new GameObject("tutorial");
            go.transform.localPosition = new Vector3(Off, 0, 0);
            DontDestroyOnLoad(go);
            _it = go.AddComponent<Tutorial>();
            HudValues.Shown = Wallet;
        }

        /// <summary>The step a profile is at that this build runs (0 .. LastBuilt), else -1.</summary>
        public static int StepOf(IDictionary<string, object> profile) => TutorialSteps.StepOf(profile);

        // ---- the host ------------------------------------------------------------------------------------------------------
        Camera _cam;
        ScreenHost _host;
        TutorialView _view;
        Ticker _clock;
        float _w, _h;
        bool _on;
        int _step = -1;
        string _ph;
        double _phAt, _idleAt;
        Func<Vector2, bool> _allow;
        static bool _labDone;
        int _quietUntil;   // (after the steps end: the profile's new step has time to come back before it's looked at again)
        static double NowMs => Time.unscaledTimeAsDouble * 1000;
        double Since => _clock.Now - _phAt;

        void Awake()
        {
            var camGo = new GameObject("tutorial camera");
            camGo.transform.SetParent(transform, false);
            _cam = camGo.AddComponent<Camera>();
            _cam.orthographic = true;
            _cam.clearFlags = CameraClearFlags.Depth;
            _cam.depth = 62;
            _cam.nearClipPlane = -10; _cam.farClipPlane = 10;
            _cam.allowHDR = false; _cam.allowMSAA = false;
            _cam.enabled = false;
            SquishSquad.Games.Squish.SquishTime.Earned += OnSquishCoins;
        }

        void OnDestroy()
        {
            SquishSquad.Games.Squish.SquishTime.Earned -= OnSquishCoins;
            _host?.Dispose();
            if (_it == this) _it = null;
        }

        void Update()
        {
            if (_step < 0)
            {
                int due = _on ? -1 : Due();
                if (due >= 0) Begin(due);
                else if (!_on) return;   // (nothing, the rest of the time: one look at the menu and the profile)
            }
            _clock.Tick(NowMs);
            Poll();
            Step();
            if (_step < 0 && !_view.Showing) { Stop(); return; }
            _host.Show(_view.Pieces());
        }

        // a step to start now: the menu at home, nothing over it, the intro over
        int Due()
        {
            if (Time.frameCount < _quietUntil) return -1;
            var m = MenuScreen.Instance;
            if (m == null || !m.TutorialCanStart) return -1;
            if (PerfLab.Tut >= 0) return _labDone ? -1 : Math.Min(PerfLab.Tut, 8);   // (4..8: the old house steps, the lab's only)
            return ProfileStep;
        }

        void Begin(int step)
        {
            float w = Screen.width / UiPiece.PxPerDp, h = Screen.height / UiPiece.PxPerDp;
            _clock ??= new Ticker(NowMs);
            _clock.Tick(NowMs);
            if (_view == null || w != _w || h != _h) { ScreenViewHost.EnsureLoaders(); _view = new TutorialView(w, h, _clock, GuideKey()) { Forget = ScreenHost.ForgetPictures }; _w = w; _h = h; }
            _host ??= new ScreenHost(transform, "tutorial pieces") { BaseOrder = 2 };
            Fit();
            _cam.enabled = true;
            _on = true;
            _step = step;
            if (step == 0) { _walletOpen = false; _paying = false; }
            Debug.Log("[Tutorial] step " + step);
            Go(step == 0 ? "hi" : step == 1 ? "play" : step == 2 ? (ChestBought ? "chars" : "shop") : step == 3 ? Step3Start() : step == 8 ? "dc-orb" : "crib");
        }

        void Stop()
        {
            _on = false;
            _cam.enabled = false;
            _allow = null;
            _host?.Dispose(); _host = null;
            _view = null;
            ScreenHost.ForgetPictures(TutorialView.CollagePic);
            ScreenHost.ForgetPictures(TutorialView.GemsShopPic);
            ScreenHost.ForgetPictures(TutorialView.FoodCatPic);
            var hs = MenuScreen.Instance?.House;   // (the house's tutorial hooks let go)
            if (hs != null) { hs.TutorialCarry = null; hs.TutorialNeeds = null; }
        }

        void Fit()
        {
            float w = Screen.width, h = Screen.height;
            _cam.orthographicSize = h / 2f;
            _cam.transform.localPosition = new Vector3(w / 2f, -h / 2f, -5f);
        }

        void Go(string ph)
        {
            _ph = ph; _phAt = _idleAt = _clock.Now;
            Enter(ph);
        }

        // ---- the steps -----------------------------------------------------------------------------------------------------
        static readonly Func<Vector2, bool> Nothing = _ => false, Everything = _ => true;
        static TutBox Dp(Rect px) => new TutBox(px.x / UiPiece.PxPerDp, px.y / UiPiece.PxPerDp, px.width / UiPiece.PxPerDp, px.height / UiPiece.PxPerDp);
        Func<Vector2, bool> Only(TutBox b) => p => b.Contains(p.x, p.y);

        // what each part shows as it begins
        void Enter(string ph)
        {
            var v = _view;
            switch (ph)
            {
                // step 0: hi, the gift
                case "hi":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null);
                    v.ShowGuide(true, false);
                    v.Say("Hi, it's me, *" + (ShopData.ById.Values.FirstOrDefault(c => c.Key == v.Guide.Key)?.Name ?? "Mittens") + "*! Welcome to Squish Squad!");
                    break;
                case "hi2":
                    v.Say("I'll show you around. But first... I have a *welcome gift* for you!");
                    break;
                case "gift":
                {
                    v.Say(null); v.ShowGuide(false, false);
                    var pills = MenuScreen.Instance?.PillsDp;
                    if (pills.HasValue) v.GiftCounters(pills.Value.coins.x, pills.Value.coins.y, pills.Value.gems.x, pills.Value.gems.y);
                    var (coins, gems) = GiftAmounts();
                    _giftCoins = coins; _giftGems = gems;
                    v.Gift(coins, gems);
                    break;
                }
                case "gift-open":
                    v.Hand(null, null);
                    v.OpenGift();
                    break;
                case "gift-done":
                    v.EndGift();
                    v.ShowGuide(true, false);
                    v.Say($"*{HudValues.Fmt(_giftGems)} gems* and *{HudValues.Fmt(_giftCoins)} coins*, all yours! Now let's go play!");
                    break;

                // step 1: PLAY, the park's cards, Squish Time
                case "play":
                {
                    var b = MenuBox("play");
                    v.Dim(true); v.Light(b); v.ShowGuide(true, true);
                    v.Say("Tap *PLAY* to go to the Game Park!", false);
                    if (b.HasValue) { v.Hand(b.Value.Cx, b.Value.Cy); _allow = Only(b.Value.Grow(6)); } else _allow = Nothing;
                    break;
                }
                case "walk":
                    _allow = Nothing;
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true);
                    break;
                case "cards":
                {
                    _allow = Nothing;
                    var b = CardBox();
                    v.Dim(true); v.Light(b); v.ShowGuide(true, false);
                    v.Say("These are the *game cards*! Every game earns you *coins* and *XP*.");
                    break;
                }
                case "cards2":
                {
                    var b = CardBox();
                    v.Light(b);
                    v.Say("Let's start with *Squish Time*! Tap its card.", false);
                    if (b.HasValue) { v.Hand(b.Value.Cx, b.Value.Cy + b.Value.H * 0.2f); _allow = Only(b.Value); } else _allow = Nothing;
                    break;
                }
                case "opening":
                    _allow = Nothing;
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, false);
                    break;
                case "pick":
                {
                    var b = SquishSquad.Games.Squish.SquishPick.TwoDBox;
                    v.Dim(true); v.Light(b); v.ShowGuide(true, b.HasValue && b.Value.Cx < _w / 2);
                    v.Say("Pick *2D* to squish me!", false);
                    if (b.HasValue) { v.Hand(b.Value.Cx, b.Value.Cy); _allow = Only(b.Value); } else _allow = Nothing;
                    break;
                }
                case "squish-in":
                    _allow = Nothing;
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, false);
                    break;
                case "squish":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.ShowGuide(true, true);
                    v.Say("*Tap* me for 1 coin, *hold* me for 2, and *rub* me to earn coins fast!");
                    break;
                case "squish2":
                    v.Say("Earn *100 coins* to finish!");
                    break;
                case "squishing":
                    _earned = 0;
                    _allow = p => !(SquishSquad.Games.Squish.SquishTime.Current?.OnHud(p) ?? false);
                    v.Dim(false); v.Say(null); v.ShowGuide(false, true);
                    v.Goal("Earn 100 coins", 0, SquishGoal);
                    break;
                case "squish-done":
                    _allow = Nothing;
                    Audio.Snd.Play("sd_levelUp");
                    v.Dim(true); v.Light(null); v.ShowGuide(true, true);
                    v.Say("You did it, *100 coins*! You're a squishing star!");
                    break;
                case "back":
                {
                    v.Goal(null, 0, 1);
                    var b = SquishSquad.Games.Squish.SquishTime.Current?.BackBox;
                    v.Light(b);
                    v.Say("Now tap the *back* button to go back.", false);
                    if (b.HasValue) { v.Hand(b.Value.Cx, b.Value.Cy); _allow = Only(b.Value.Grow(6)); } else _allow = Nothing;
                    break;
                }
                // step 2: home from the park, the Shop, a Snack Shack Common, its card, Characters
                case "home":
                {
                    _allow = Nothing;
                    var b = ParkBackBox();
                    v.Dim(true); v.Light(b); v.ShowGuide(true, true);
                    v.Say("Now let's go back *home*! Tap the *back* button.", false);
                    if (b.HasValue) { v.Hand(b.Value.Cx, b.Value.Cy); _allow = Only(b.Value.Grow(6)); }
                    break;
                }
                case "home-walk":
                case "shop-in":
                case "opening-chest":
                    _allow = Nothing;
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true);
                    break;
                case "shop":
                {
                    var b = MenuBox("shop");
                    v.Dim(true); v.Light(b); v.ShowGuide(true, false);
                    v.Say("Great job! Now let's spend your coins in the *Shop*. Tap it!", false);
                    if (b.HasValue) { v.Hand(b.Value.Cx, b.Value.Cy); _allow = Only(b.Value.Grow(6)); } else _allow = Nothing;
                    break;
                }
                case "groups":
                    _allow = Nothing;
                    v.Dim(true); v.Light(ChestRow()); v.Hand(null, null); v.ShowGuide(true, true);
                    v.Say("These are *chests*! Every group, like the *Snack Shack*, has its own squishies inside.");
                    break;
                case "rarities":
                    v.Light(ChestRow());
                    v.Say("Each chest holds one rarity: *Common*, *Rare*, *Epic* or *Legendary*. The rarer, the harder to find!");
                    break;
                case "buy":
                {
                    var b = ShopBox("buy:snack:common");
                    v.Dim(true); v.Light(b); v.ShowGuide(true, true);
                    v.Say("Let's open a *Snack Shack Common* chest for *500 coins*!", false);
                    if (b.HasValue) { v.Hand(b.Value.Cx, b.Value.Cy); _allow = Only(b.Value.Grow(4)); } else _allow = Nothing;
                    break;
                }
                case "smash":
                    // (the chest's own taps, anywhere: the smash says how itself, "Tap to smash")
                    _allow = Everything;
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, false);
                    break;
                case "revealing":
                    _allow = Nothing;
                    v.Say(null); v.ShowGuide(false, false);
                    break;
                case "card":
                {
                    _allow = Nothing;
                    var r = Smash?.Result;
                    v.Dim(true); v.Light(FrameBox(Smash?.CardBox)); v.ShowGuide(true, true);
                    v.Say(string.IsNullOrEmpty(r?.Name) ? "You found a *Snack Shack* squishy card!" : $"You found a *{r.Name}* card! {r.Name} is a *Snack Shack* squishy.", true, true);
                    break;
                }
                case "bar":
                {
                    var r = Smash?.Result;
                    int need = r != null && r.Need > 1 ? (int)r.Need : 5;
                    v.Light(FrameBox(Smash?.SideBox));
                    v.Say($"Collect *{need} cards* to unlock {(string.IsNullOrEmpty(r?.Name) ? "a squishy" : r.Name)}! *Common* squishies need 5 cards, *Rare* 10, *Epic* 12 and *Legendary* 14.", true, true);
                    break;
                }
                case "collect":
                {
                    var b = FrameBox(Smash?.CollectBox);
                    v.Light(b); v.ShowGuide(true, false);
                    v.Say("Tap *COLLECT* to keep it!", false);
                    if (b.HasValue) { v.Hand(b.Value.Cx, b.Value.Cy); _allow = Only(b.Value.Grow(4)); } else _allow = Nothing;
                    break;
                }
                case "shop-back":
                {
                    var b = ShopBox("back");
                    v.Dim(true); v.Light(b); v.ShowGuide(true, true);
                    v.Say("Now tap the *back* button to go home.", false);
                    if (b.HasValue) { v.Hand(b.Value.Cx, b.Value.Cy); _allow = Only(b.Value.Grow(6)); } else _allow = Nothing;
                    break;
                }
                case "shop-out":
                    _allow = Nothing;
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true);
                    break;
                case "chars":
                {
                    _allow = Nothing;
                    var b = MenuBox("characters");
                    v.Dim(true); v.Light(b); v.ShowGuide(true, false);
                    if (b.HasValue) v.Hand(b.Value.Cx, b.Value.Cy); else v.Hand(null, null);
                    v.Say("The squishies you unlock live in *Characters*. Collect cards to unlock more!");
                    break;
                }

                // step 3: the XP for level 2, LEVEL UP, the level crest, the games collage, CRIBFLUF
                case "xp":
                {
                    _allow = Nothing;
                    var b = MenuBox("level");
                    v.Dim(true); v.Light(b); v.Hand(null, null); v.ShowGuide(true, false);
                    v.Say("This is your *level*. Here's a bonus: *200 XP* to reach *level 2*!");
                    break;
                }
                case "xp-wait":
                    _allow = Nothing;
                    v.Light(null); v.Say(null); v.ShowGuide(false, true);
                    ScreenHost.DecodeAhead(new[] { TutorialView.CollagePic });   // (~1 MB: decoded off the main thread meanwhile)
                    break;
                case "levelup":
                case "levelup3":
                case "levelup4":
                case "levelup5":    // (the skip's: levels 4 and 5 at once; it had no case, so "skip-wait"'s Nothing kept
                                    // every tap and COLLECT never got its press, 2026-12-19)
                case "levelup5b":
                    // (LEVEL UP reads its own taps: COLLECT pays the level's prize)
                    _allow = Everything;
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true);
                    break;
                case "level":
                {
                    _allow = Nothing;
                    var b = MenuBox("level");
                    v.Dim(true); v.Light(b); v.Hand(null, null); v.ShowGuide(true, false);
                    v.Say("Level 2! Every new *level* brings *prizes* and opens new places and games.");
                    ScreenHost.DecodeAhead(new[] { TutorialView.CollagePic });
                    break;
                }
                case "games":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true);
                    v.Collage(true);
                    v.Say("Level 2 opened *3 new games*! Play them in the *Game Park* for *XP* and *coins*.", true, true);
                    ScreenHost.DecodeAhead(new[] { TutorialView.GemsShopPic });
                    break;
                // the gems (the user, 2026-12-16: "talk about the gems currency and show ... they can purchase them via the
                // shop with the image of their screen in the shop"): the menu's gems pill, then the Shop's Gems page
                case "gems":
                {
                    var b = PieceBox("pill-gems");
                    v.Picture(null); v.Dim(true); v.Light(b); v.Hand(null, null); v.ShowGuide(true, false);
                    v.Say("These are your *gems*! Use them to open *Epic* and *Legendary* chests, or swap them for *coins*.");
                    break;
                }
                case "gems-shop":
                    v.Light(null); v.ShowGuide(true, true);
                    v.Picture(TutorialView.GemsShopPic, 1160, 560);
                    v.Say("Need more *gems*? Get them in the *Shop*, on the *Gems* page!", true, true);
                    break;
                case "house":
                {
                    _allow = Nothing;
                    v.Picture(null);
                    var b = MenuBox("home");
                    v.Dim(true); v.Light(b); v.ShowGuide(true, b.HasValue && b.Value.Cx < _w / 2);
                    if (b.HasValue) v.Hand(b.Value.Cx, b.Value.Cy); else v.Hand(null, null);
                    v.Say("And this is new: *Cribfluf*, your very own house! Tap it whenever you like. Have fun!");
                    break;
                }

                // step 4: into Cribfluf, its rooms, the map, the living room's wall, floor and ceiling bought, level 3
                case "crib":
                {
                    var b = MenuBox("home");
                    v.Picture(null); v.Dim(true); v.Light(b); v.ShowGuide(true, b.HasValue && b.Value.Cx < _w / 2);
                    v.Say("Tap *CRIBFLUF* to go in!", false);
                    if (b.HasValue) { v.Hand(b.Value.Cx, b.Value.Cy); _allow = Only(b.Value.Grow(6)); } else { v.Hand(null, null); _allow = Nothing; }
                    break;
                }
                case "crib-walk":
                case "map-wait":
                case "map-out":
                case "cat-wait":
                    // (the walk in, the map coming up or going, the Catalog opening: nothing over it meanwhile)
                    _allow = Nothing;
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true);
                    break;
                case "crib-hi":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true);
                    v.Say("Welcome to *Cribfluf*, your squad's very own house! This is the *living room*.", true, true);
                    break;
                case "crib-rooms":
                    v.Say("Cribfluf has more *rooms*: the *kitchen*, the *bathroom*, the *bedroom* and more. New *levels* open them!", true, true);
                    break;
                case "map":
                    Point("mapbtn", false);
                    v.Dim(true); v.ShowGuide(true, true);
                    v.Say("Tap the *map* to see all of your house.", false, true);
                    break;
                case "map-tour":
                    _allow = Nothing;
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true);
                    v.Say("This is the *map* of your house. Tap a room to go there. A room with a *lock* opens at a new *level*.", true, true);
                    break;
                case "map-back":
                    Point("map:living", false);
                    v.Dim(true); v.ShowGuide(true, true);
                    v.Say("Let's go back to the *living room*!", false, true);
                    break;
                case "liv":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true);
                    v.Say("Your living room needs new *walls*, a *floor* and a *ceiling*. Let's buy them in the *Catalog*!", true, true);
                    v.Goal("Fix up the living room", UpCount(), Buys.Length);
                    break;
                case "drawer":
                    Point("tab", false);
                    v.Dim(true); v.ShowGuide(true, true);
                    v.Say("Tap here to open your house's *tools*.", false, true);
                    break;
                case "cat-btn":
                    Point("catalog", false);
                    v.Dim(true); v.ShowGuide(true, true);
                    v.Say(_catSeen ? "Open the *Catalog* again." : "Tap *Catalog*: everything for your house is in it!", false, true);
                    break;
                case "cat-tab":
                    Point("cat:" + Cur.cat, false);
                    v.Dim(true); v.ShowGuide(true, true);   // (the tabs are bottom left: he stands right)
                    v.Say("Tap *" + Cur.cat + "*.", false, true);
                    break;
                case "cat-card":
                    Point("act:" + Cur.id, false);
                    v.Dim(true); v.ShowGuide(true, true);
                    v.Say("This " + Cur.what + " is *" + Cur.cost + " coins*. Tap its *BUY*!", false, true);
                    break;
                case "cat-buy":
                    Point("buy:" + Cur.id, false);
                    v.Dim(true); v.ShowGuide(true, false);
                    v.Say("Tap *Buy* to get it.", false, true);
                    break;
                case "cat-put":
                    Point("place:" + Cur.id, false);
                    v.Dim(true); v.ShowGuide(true, false);
                    v.Say(_step >= 5 ? "It's yours! Tap *Place it* to put it in your " + ItemRoom + "." : "It's yours! Tap *Put it up* to see it in your room.", false, true);
                    break;
                case "put-up":
                    // (the room with its new look a moment: then the next one)
                    _allow = Nothing;
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true);
                    GoalNow();
                    break;
                case "liv-done":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true);
                    v.Goal("Fix up the living room", Buys.Length, Buys.Length);
                    v.Say("Your living room looks great! Here's *300 XP* to reach *level 3*!", true, true);
                    break;
                case "xp3-wait":
                case "xp4-wait":
                case "xp5-wait":
                    _allow = Nothing;
                    v.Light(null); v.Say(null); v.ShowGuide(false, true); v.Goal(null, 0, 1);
                    break;
                case "lv3":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true); v.Goal(null, 0, 1);
                    v.Say("Level 3 opened your *kitchen*! Let's go and see it.", true, true);
                    break;

                // step 5: the kitchen's fridge (Feed the Squad opens), the needs card, the food, a meal, then go on or skip
                case "k-go":
                {
                    // (the player's squishy goes along on the map's trip: it's in the kitchen for its needs card)
                    var hs = MenuScreen.Instance?.House;
                    if (hs != null) hs.TutorialCarry = hs.SquadKey;
                    Point("mapbtn", false);
                    v.Picture(null); v.Dim(true); v.ShowGuide(true, true); v.Goal(null, 0, 1);
                    v.Say("Let's go to your new *kitchen*! Tap the *map*.", false, true);
                    break;
                }
                case "k-map":
                    Point("map:kitchen", false);
                    v.Dim(true); v.ShowGuide(true, true);
                    v.Say("Tap the *kitchen*!", false, true);
                    break;
                case "k-wait":
                case "b-wait":
                case "s-wait":
                case "d-wait":
                case "z-wait":
                case "m-wait":
                case "dc-wait":
                case "dc-out":
                case "f-wait":
                case "f-eat":
                case "rev-wait":
                    // (the map, the Catalog, a game coming or going, a meal being eaten: nothing over it meanwhile)
                    _allow = Nothing;
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true);
                    break;
                case "k-hi":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true);
                    v.Say("This is your *kitchen*! Your squad eats here... but there's no *fridge* yet.", true, true);
                    v.Goal("Buy a fridge", 0, 1);
                    break;
                case "k-hi2":
                    v.Say("A fridge opens a new game: *Feed the Squad*! Let's buy one in the *Catalog*.", true, true);
                    break;
                case "k-unlock":
                    // (NEW GAME UNLOCKED! plays; once its buttons are up, LATER: the game comes after the needs and the food)
                    _allow = Nothing; _point = "unlock:later"; _pointGrow = true;
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true);
                    v.Goal(ItemGoal, 1, 1);
                    break;
                case "k-unlock2":
                    Point("unlock:later", true);
                    v.ShowGuide(true, false);
                    v.Say("A new game! We'll play it in a moment: tap *LATER* first.", false, true);
                    break;
                case "k-sq":
                {
                    // (the squishy in the kitchen, lit: its tap picks it and its needs card comes up; 2026-12-16, the user:
                    // "when showing the food bar of mittens we need mittens to be in the room and instruct them to tap him")
                    var hs = MenuScreen.Instance?.House;
                    if (hs != null) { hs.TutorialCarry = null; hs.BringSquishy(hs.SquadKey); hs.TutorialLow(hs.SquadKey, "h", FoodLow); }   // (Food opened full: shown low, to feed)
                    Point("squishy:" + FeedKey(), true);
                    v.Picture(null); v.Dim(true); v.ShowGuide(true, true); v.Goal(null, 0, 1);
                    v.Say("Your squishies live in your house too! Tap *" + SquadName() + "* to see how " + SquadName() + " is doing.", false, true);
                    break;
                }
                case "k-needs":
                {
                    var hs = MenuScreen.Instance?.House;
                    if (hs != null) hs.TutorialNeeds = hs.SquadKey;   // (kept up should the pick go)
                    _point = "needs"; _pointGrow = true;
                    _allow = Nothing; v.Hand(null, null); v.Light(null);
                    v.Dim(true); v.ShowGuide(true, false); v.Goal(null, 0, 1);
                    v.Say("This is *" + SquadName() + "*'s *Food* bar. It goes down over time, and faster after playing games.", true, true);
                    break;
                }
                case "k-needs2":
                    v.Say("Fill it up by *feeding* " + SquadName() + "! The *Bath* and *Sleep* bars come later, with their own games.", true, true);
                    break;
                case "k-food":
                {
                    var hs = MenuScreen.Instance?.House;
                    if (hs != null) hs.TutorialNeeds = null;
                    _point = null; _allow = Nothing;
                    v.Light(null); v.Hand(null, null); v.Dim(true); v.ShowGuide(true, true);
                    v.Picture(TutorialView.FoodCatPic, 1160, 560);
                    v.Say("Your kitchen came with *5* of each starter food. For more, buy them in the *Catalog*'s *Food* tab!", true, true);
                    break;
                }
                case "k-feed":
                    Point("feedbtn", true);
                    v.Picture(null); v.Dim(true); v.ShowGuide(true, false);
                    v.Say("Now let's feed " + SquadName() + "! Tap *FEED SQUAD*.", false, true);
                    break;
                case "f-card":
                    Point("feed:card", false);
                    v.Dim(true); v.ShowGuide(true, true);
                    v.Say("Tap *Feed the Squad* to play!", false, true);
                    break;
                case "f-pick":
                    Point("feed:tile:" + FeedKey(), false);
                    v.Dim(true); v.ShowGuide(true, true);
                    v.Say("Who's hungry? Pick *" + SquadName() + "*!", false, true);
                    break;
                case "f-play":
                    // (the first food: the one the squishy likes least of the starters: TUTORIAL_PLAN, Mittens dislikes them all)
                    _food1 ??= LeastLiked();
                    Point("feed:plate:" + _food1, true);
                    v.Dim(false); v.ShowGuide(true, true);
                    v.Say("Drag the *" + FoodWord(_food1) + "* onto " + SquadName() + "!", false, true);
                    break;
                case "f-dislike":
                {
                    _allow = Nothing; v.Light(null); v.Hand(null, null);
                    v.Dim(true); v.ShowGuide(true, true);
                    int lv = SquishSquad.Games.Feed.FoodLists.Level(FeedKey(), _food1);
                    v.Say(lv <= 2 ? "Yuck! " + SquadName() + " doesn't like *" + FoodPlural(_food1) + "*. Every squishy *loves* some foods and *dislikes* others."
                                  : "Every squishy *loves* some foods and *dislikes* others.", true, true);
                    break;
                }
                case "f-dislike2":
                    v.Say("A *loved* food fills the bar the most. One it dislikes takes a little *off*!", true, true);
                    break;
                case "f-gift":
                {
                    _fav ??= Favourite();
                    var hs = MenuScreen.Instance?.House;
                    if (hs != null && !_favGiven) { _favGiven = true; if (hs.FoodCount(_fav) <= 0) hs.GiveFood(_fav, 1); }
                    _given0 = hs?.FeedGiven ?? 0;
                    Point("feed:plate:" + _fav, true);
                    v.Dim(false); v.ShowGuide(true, true);
                    v.Say("Here's a *" + FoodWord(_fav) + "*: " + SquadName() + "'s favourite! Give it a try.", false, true);
                    break;
                }
                case "f-love":
                    _allow = Nothing; v.Light(null); v.Hand(null, null);
                    v.Dim(true); v.ShowGuide(true, true);
                    v.Say(SquadName() + " *loves* it! See how much the bar went up?", true, true);
                    break;
                case "f-out":
                    // (the game closed for the question)
                    _allow = Nothing;
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true);
                    MenuScreen.Instance?.House?.CloseFeed();
                    break;
                case "choice":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true);
                    v.Say("That's how to look after your squad! Want me to show you more, or skip the rest of the tutorial?", false, true);
                    v.Choice("Show me more", "Skip tutorial");
                    break;
                case "skip":
                    _allow = Nothing; v.Choice(null, null);
                    v.Dim(true); v.ShowGuide(true, true);
                    v.Say("No problem! Here's a head start: *level 5*, a free *bathtub* and a free *bed*!", true, true);
                    break;
                case "skip-wait":
                case "skip-give":
                    _allow = Nothing;
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true); v.Choice(null, null);
                    break;
                case "rev":
                    // (NEW GAME UNLOCKED! for each game the gifts opened, one after the other: Bubble Scrub, Shh! Sleepover)
                    _allow = Nothing; _point = "unlock:later"; _pointGrow = true;
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true);
                    break;
                case "rev2":
                    Point("unlock:later", true);
                    v.ShowGuide(true, false);
                    v.Say("Tap *LATER*: you can play it any time in its room!", false, true);
                    break;
                case "bye":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true);
                    v.Say("Have fun exploring! There are hidden secrets in every place... Happy squishing!", true, true);
                    break;
                // step 6: level 4, the bathroom's tub (Bubble Scrub opens), the Bath bar, a bath
                case "xp4":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true); v.Goal(null, 0, 1); v.Choice(null, null); v.Picture(null);
                    v.Say("Let's keep going! Here's *400 XP* to reach *level 4*!", true, true);
                    break;
                case "lv4":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true); v.Goal(null, 0, 1);
                    v.Say("Level 4 opened your *bathroom*! Let's go and see it.", true, true);
                    break;
                case "b-go":
                {
                    var hs = MenuScreen.Instance?.House;
                    if (hs != null) hs.TutorialCarry = hs.SquadKey;   // (the squishy goes along: it's in the bathroom for its bath)
                    Point("mapbtn", false);
                    v.Picture(null); v.Dim(true); v.ShowGuide(true, true); v.Goal(null, 0, 1);
                    v.Say("Let's go to your new *bathroom*! Tap the *map*.", false, true);
                    break;
                }
                case "b-map":
                    Point("map:bathroom", false);
                    v.Dim(true); v.ShowGuide(true, true);
                    v.Say("Tap the *bathroom*!", false, true);
                    break;
                case "b-hi":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true);
                    v.Say("This is your *bathroom*! Squishies get muddy playing... but there's no *tub* yet.", true, true);
                    v.Goal("Buy a tub", 0, 1);
                    break;
                case "b-hi2":
                    v.Say("A tub opens a new game: *Bubble Scrub*! Let's buy one in the *Catalog*.", true, true);
                    break;
                case "b-sq":
                {
                    // (the squishy in the bathroom, lit; its Bath bar opened full: it's shown muddy, to bathe)
                    var hs = MenuScreen.Instance?.House;
                    if (hs != null) { hs.TutorialCarry = null; hs.BringSquishy(hs.SquadKey); hs.TutorialLow(hs.SquadKey, "c", BathLow); }
                    Point("squishy:" + FeedKey(), true);
                    v.Picture(null); v.Dim(true); v.ShowGuide(true, true); v.Goal(null, 0, 1);
                    v.Say("Uh oh, " + SquadName() + " got *muddy*! Tap *" + SquadName() + "* to see.", false, true);
                    break;
                }
                case "b-needs":
                {
                    var hs = MenuScreen.Instance?.House;
                    if (hs != null) hs.TutorialNeeds = hs.SquadKey;
                    _point = "needs"; _pointGrow = true;
                    _allow = Nothing; v.Hand(null, null); v.Light(null);
                    v.Dim(true); v.ShowGuide(true, false); v.Goal(null, 0, 1);
                    v.Say("Now there's a *Bath* bar too! It goes down over time, and " + SquadName() + "'s is low.", true, true);
                    break;
                }
                case "b-needs2":
                    v.Say("A bath in *Bubble Scrub* fills it up. Let's give " + SquadName() + " a bath!", true, true);
                    break;
                case "b-bath":
                {
                    var hs = MenuScreen.Instance?.House;
                    if (hs != null) hs.TutorialNeeds = null;
                    Point("bathbtn", true);
                    v.Dim(true); v.ShowGuide(true, false);
                    v.Say("Tap *BATHROOM GAMES*.", false, true);
                    break;
                }
                case "s-card":
                    Point("bath:card", false);
                    v.Dim(true); v.ShowGuide(true, true);
                    v.Say("Tap *Bubble Scrub* to play!", false, true);
                    break;
                case "s-tile":
                    Point("bath:tile:" + FeedKey(), false);
                    v.Dim(true); v.ShowGuide(true, false);   // (the card is on the right: the guide at the left, over the room)
                    v.Say("Tap *" + SquadName() + "* to pick who gets a bath.", false, true);
                    break;
                case "s-pick":
                    Point("bath:go", true);
                    v.Dim(true); v.ShowGuide(true, false);   // (the card is on the right: the guide at the left, over the room)
                    v.Say("The dirty ones are picked for you. Tap *BATH TIME*!", false, true);
                    break;
                case "s-play":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true);
                    v.Say("Tap a *squishy* in the tub, then choose *SCRUB* or *SHAMPOO*. At the end you rinse off the suds with the *shower*!", true, true);
                    break;
                case "s-play2":
                    // (the bath: the player's, the game says what to do)
                    _allow = Everything;
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true);
                    break;
                case "s-done":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true);
                    v.Say(SquadName() + " is squeaky clean! See the *Bath* bar fill up?", true, true);
                    break;
                case "s-out":
                    _allow = Nothing;
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true);
                    MenuScreen.Instance?.House?.CloseBath();
                    break;
                case "b-end":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true);
                    v.Say("Give your squad a *bath* whenever they get muddy. They love it!", true, true);
                    break;
                // step 7: level 5, the bedroom's bed (Shh! Sleepover opens), the Sleep bar, a night
                case "xp5":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true); v.Goal(null, 0, 1); v.Choice(null, null); v.Picture(null);
                    v.Say("You're doing great! Here's *500 XP* to reach *level 5*!", true, true);
                    break;
                case "lv5":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true); v.Goal(null, 0, 1);
                    v.Say("Level 5 opened your *bedroom*! Let's go and see it.", true, true);
                    break;
                case "d-go":
                {
                    var hs = MenuScreen.Instance?.House;
                    if (hs != null) hs.TutorialCarry = hs.SquadKey;   // (the squishy goes along: it's in the bedroom for its night)
                    Point("mapbtn", false);
                    v.Picture(null); v.Dim(true); v.ShowGuide(true, true); v.Goal(null, 0, 1);
                    v.Say("Let's go to your new *bedroom*! Tap the *map*.", false, true);
                    break;
                }
                case "d-map":
                    Point("map:bedroom", false);
                    v.Dim(true); v.ShowGuide(true, true);
                    v.Say("Tap the *bedroom*!", false, true);
                    break;
                case "d-hi":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true);
                    v.Say("This is your *bedroom*! Squishies get sleepy after a busy day... but there's no *bed* yet.", true, true);
                    v.Goal("Buy a bed", 0, 1);
                    break;
                case "d-hi2":
                    v.Say("A bed opens a new game: *Shh! Sleepover*! Let's buy one in the *Catalog*.", true, true);
                    break;
                case "d-sq":
                {
                    // (the squishy in the bedroom, lit; its Sleep bar opened full: it's shown sleepy, to rest)
                    var hs = MenuScreen.Instance?.House;
                    if (hs != null) { hs.TutorialCarry = null; hs.BringSquishy(hs.SquadKey); hs.TutorialLow(hs.SquadKey, "e", SleepLow); }
                    Point("squishy:" + FeedKey(), true);
                    v.Picture(null); v.Dim(true); v.ShowGuide(true, true); v.Goal(null, 0, 1);
                    v.Say(SquadName() + " is *yawning*! Tap *" + SquadName() + "* to see.", false, true);
                    break;
                }
                case "d-needs":
                {
                    var hs = MenuScreen.Instance?.House;
                    if (hs != null) hs.TutorialNeeds = hs.SquadKey;
                    _point = "needs"; _pointGrow = true;
                    _allow = Nothing; v.Hand(null, null); v.Light(null);
                    v.Dim(true); v.ShowGuide(true, false); v.Goal(null, 0, 1);
                    v.Say("Now there's a *Sleep* bar too! It goes down over time, and " + SquadName() + "'s is low.", true, true);
                    break;
                }
                case "d-needs2":
                    v.Say("A night in *Shh! Sleepover* fills it up. Let's have a sleepover!", true, true);
                    break;
                case "d-sleep":
                {
                    var hs = MenuScreen.Instance?.House;
                    if (hs != null) hs.TutorialNeeds = null;
                    Point("sleepbtn", true);
                    v.Dim(true); v.ShowGuide(true, false);
                    v.Say("Tap *BEDROOM GAMES*.", false, true);
                    break;
                }
                case "z-card":
                    Point("sleep:card", false);
                    v.Dim(true); v.ShowGuide(true, true);
                    v.Say("Tap *Shh! Sleepover* to play!", false, true);
                    break;
                case "z-tile":
                    Point("sleep:tile:" + FeedKey(), false);
                    v.Dim(true); v.ShowGuide(true, true);
                    v.Say("Tap *" + SquadName() + "* to pick who sleeps over.", false, true);
                    break;
                case "z-pick":
                    Point("sleep:go", true);
                    v.Dim(true); v.ShowGuide(true, false);   // (LET'S GO is at the right: the guide at the left)
                    v.Say("The sleepiest are picked for you. Tap *LET'S GO*!", false, true);
                    break;
                case "z-hub":
                    Point("sleep:regular", false);
                    v.Dim(true); v.ShowGuide(true, true);
                    v.Say("Tap *REGULAR MODE*.", false, true);
                    break;
                case "z-easy":
                    Point("sleep:easy", false);
                    v.Dim(true); v.ShowGuide(true, true);
                    v.Say("Let's start *EASY*. Tap it!", false, true);
                    break;
                case "z-intro":
                    // (the night's card: its three pictures say it too; the night waits under it)
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true);
                    v.Say("*Hold* anywhere for a pillow fight! When you see *feet* under the door, *let go* and hide before Mama Paws looks in!", true, true);
                    break;
                case "z-play":
                    Point("sleep:play", true);
                    v.Dim(true); v.ShowGuide(true, false);
                    v.Say("Tap *PLAY*!", false, true);
                    break;
                case "z-play2":
                    // (the night: the player's, the game says what to do)
                    _allow = Everything;
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true);
                    break;
                case "z-again":
                    Point("sleep:again", true);
                    v.Dim(true); v.ShowGuide(true, false);
                    v.Say("Oops, Mama Paws caught you! Let go when you see her *feet*. Tap *AGAIN*!", false, true);
                    break;
                case "z-done":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true);
                    v.Say("What a night! A sleepover fills up " + SquadName() + "'s *Sleep* bar.", true, true);
                    break;
                case "z-out":
                    _allow = Nothing;
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true);
                    MenuScreen.Instance?.House?.CloseSleep();
                    break;
                case "d-end":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true);
                    v.Say("Have a *sleepover* whenever your squad gets sleepy. Sweet dreams!", true, true);
                    break;
                // step 8: back to the menu, the Daily Challenges, the goodbye ("bye", the skip's)
                case "m-home":
                    Point("back", true);
                    v.Dim(true); v.ShowGuide(true, true); v.Goal(null, 0, 1);
                    v.Say("That's your whole house! Let's go back to the *menu*. Tap here.", false, true);
                    break;
                case "dc-orb":
                    Point("menu:daily", true);
                    v.Picture(null); v.Dim(true); v.ShowGuide(true, true); v.Goal(null, 0, 1);
                    v.Say("One last thing! Tap the *Daily Challenges* button.", false, true);
                    break;
                case "dc-hi":
                case "dc-game":
                case "dc-crib":
                case "dc-row":
                case "dc-chest":
                {
                    // (the sheet's parts lit one by one, nothing tapped: a tap goes on)
                    _allow = Nothing; _point = null;
                    var part = DcPart(_ph);
                    var b = part != null ? PointAt("daily:" + part) : null;
                    v.Dim(true); v.Light(b); v.Hand(null, null); v.ShowGuide(true, _ph != "dc-crib");
                    v.Say(_ph == "dc-hi" ? "These are your *Daily Challenges*! There are new ones every day."
                        : _ph == "dc-game" ? "Some are done in the *games*: squish, play, watch a video..."
                        : _ph == "dc-crib" ? "...and some in your *Crib*, looking after your squad."
                        : _ph == "dc-row" ? "Finish one, then tap *CLAIM*: every challenge pays *100 coins*!"
                        : "Claim all *6* to open the *daily chest*: *500 coins* more!", true, true);
                    break;
                }
                case "dc-close":
                    Point("daily:close", true);
                    v.Dim(true); v.ShowGuide(true, false);
                    v.Say("Come back every day for new ones! Tap *X* to close.", false, true);
                    break;

                case "done":
                    // (skipped at step 5, or step 8's goodbye: the tutorial over for good)
                    _allow = null;
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true); v.Goal(null, 0, 1); v.Choice(null, null);
                    SaveDone();
                    _step = -1;
                    _quietUntil = Time.frameCount + 180; _stepFrame = -100;
                    if (PerfLab.Tut >= 0) _labDone = true;
                    Debug.Log("[Tutorial] over: done");
                    break;

                case "end":
                    // (the steps after this one are the next phases: the app runs as before from here)
                    _allow = null;
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true); v.Goal(null, 0, 1); v.Choice(null, null);
                    Save(LastBuilt + 1, null);
                    _step = -1;
                    _quietUntil = Time.frameCount + 180; _stepFrame = -100;
                    if (PerfLab.Tut >= 0) _labDone = true;
                    Debug.Log("[Tutorial] the built steps are done");
                    break;
            }
        }

        bool _onGroup;
        double _earned;
        void OnSquishCoins(int n)
        {
            if (_ph != "squishing" || _view == null) return;
            _earned += n;
            _view.Goal("Earn 100 coins", _earned, SquishGoal);
        }

        // what moves each part on: a tap (the tutorial's), or what the screens under it do
        void Step()
        {
            var v = _view;
            var m = MenuScreen.Instance;
            bool tap = _tapFrame;
            if (tap && !v.Typed) { v.Hurry(); tap = false; }
            switch (_ph)
            {
                case "hi": if (tap) Go("hi2"); break;
                case "hi2": if (tap) Go("gift"); break;
                case "gift":
                    // the hand on the gift once it has landed; a tap anywhere opens it
                    if (Since > 900 && Since < 1000) { var b = v.GiftBox; v.Hand(b.Cx + 10, b.Cy + 10); }
                    if (Since > 700 && tap) Go("gift-open");
                    break;
                case "gift-open":
                    // under the flash: the chest opens, the wallet fills, the gift is paid
                    if (v.GiftRevealed && !_walletOpen) { PayGift(); _walletOpen = true; WalletSeq++; }
                    // (the pills change width with their new numbers: the "+N" stay by them)
                    var pills = MenuScreen.Instance?.PillsDp;
                    if (pills.HasValue) v.GiftCounters(pills.Value.coins.x, pills.Value.coins.y, pills.Value.gems.x, pills.Value.gems.y);
                    if (v.GiftDone) Go("gift-done");
                    break;
                case "gift-done": if (tap) { _step = 1; Go("play"); } break;

                case "play":
                    if (m != null && m.Where != MenuView.Place.Home) Go("walk");
                    else Nudge();
                    break;
                case "walk":
                    // the walk to the park, then the cards come in (their .in transitions, ~1 s)
                    if (m != null && m.Where == MenuView.Place.Park && m.ParkSettled) Go("cards");
                    break;
                case "cards": if (tap) Go("cards2"); break;
                case "cards2":
                    if (SquishSquad.Games.Squish.SquishPick.TwoDBox.HasValue || (m != null && m.Busy)) Go("opening");
                    else Nudge();
                    break;
                case "opening":
                    if (SquishSquad.Games.Squish.SquishPick.TwoDBox.HasValue && Since > 300) Go("pick");
                    else if (SquishSquad.Games.Squish.SquishTime.Current?.Ready ?? false) Go("squish-in");
                    else if (Since > 4000 && m != null && !m.Busy) Go(m.Where == MenuView.Place.Park ? "cards2" : "play");   // (it didn't open)
                    break;
                case "pick":
                    if (!SquishSquad.Games.Squish.SquishPick.TwoDBox.HasValue) Go("squish-in");
                    else Nudge();
                    break;
                case "squish-in":
                {
                    var s = SquishSquad.Games.Squish.SquishTime.Current;
                    if (s != null && s.Ready && Since > 500) Go("squish");
                    else if (s == null && Since > 6000 && m != null && !m.Busy) Go(m.Where == MenuView.Place.Park ? "cards2" : "play");
                    break;
                }
                case "squish": if (tap) Go("squish2"); break;
                case "squish2": if (tap) Go("squishing"); break;
                case "squishing":
                    if (SquishSquad.Games.Squish.SquishTime.Current == null) Go("play");   // (it closed some other way)
                    else if (_earned >= SquishGoal && Since > 400) { Save(2, null); Go("squish-done"); }
                    break;
                case "squish-done": if (tap) Go("back"); break;
                case "back":
                    if (SquishSquad.Games.Squish.SquishTime.Current == null) { _step = 2; Go("home-park"); }
                    else Nudge();
                    break;

                // step 2
                case "home-park":
                    // (back in the park from the game: its cards come in again first)
                    if (m == null) break;
                    if (m.Where == MenuView.Place.Home && !m.Busy) Go("shop");
                    else if (m.ParkSettled && Since > 300) Go("home");
                    break;
                case "home":
                    if (m != null && m.Where != MenuView.Place.Park) Go("home-walk");
                    else Nudge();
                    break;
                case "home-walk":
                    if (m != null && m.Where == MenuView.Place.Home && m.TutorialCanStart) Go(ChestBought ? "chars" : "shop");
                    break;
                case "shop":
                    if (ShopScreen.Current != null) { _onGroup = false; Go("shop-in"); }
                    else if (m != null && m.Where != MenuView.Place.Home) Go("home-park");
                    else Nudge();
                    break;
                case "shop-in":
                {
                    var s = ShopScreen.Current;
                    if (s == null) { if (Since > 1500 && m != null && !m.Busy) Go("shop"); break; }   // (it didn't open)
                    // (its view is made the frame after it: then on the Snack Shack's page, once)
                    if (!_onGroup && s.Shop != null) { s.Shop.ShowGroup("snack"); _onGroup = true; }
                    if (ChestBought && s.Settled) { Go("shop-back"); break; }   // (bought before a restart)
                    if (s.Settled && s.Shop != null && s.Shop.Still && s.Shop.BoxOf("buy:snack:common").HasValue && Since > 250) Go("groups");
                    break;
                }
                case "groups": if (ShopGone()) break; if (tap) Go("rarities"); break;
                case "rarities": if (ShopGone()) break; if (tap) Go("buy"); break;
                case "buy":
                    if (ShopGone()) break;
                    if (ShopScreen.Current.Opening != null) Go("opening-chest");
                    else if (ShopScreen.Current.Shop != null && !ShopScreen.Current.Shop.Still) ShopScreen.Current.Shop.ShowGroup("snack");   // (a sheet came up: closed)
                    else Nudge();
                    break;
                case "opening-chest":
                {
                    if (ShopGone()) break;
                    var o = ShopScreen.Current.Opening;
                    if (o == null || o.Finished) { Go(ChestBought ? "shop-back" : "buy"); break; }   // (no chest: the write failed)
                    if (!o.VaultUp && Since > 400) Go(o.Smash.Revealed ? "revealing" : "smash");
                    break;
                }
                case "smash":
                {
                    if (ShopGone()) break;
                    var o = ShopScreen.Current.Opening;
                    if (o == null || o.Finished) { Go(ChestBought ? "shop-back" : "buy"); break; }
                    if (o.Smash.Revealed) Go("revealing");
                    break;
                }
                case "revealing":
                {
                    if (ShopGone()) break;
                    var o = ShopScreen.Current.Opening;
                    if (o == null || o.Finished) { Go("shop-back"); break; }
                    // (the card and its side in: its bar's copy going in ~0.9 s after)
                    if (o.Smash.CollectReady && Since > 1400) { Save(3, null); Go("card"); }
                    break;
                }
                case "card": if (ShopGone()) break; if (tap) Go("bar"); break;
                case "bar": if (ShopGone()) break; if (tap) Go("collect"); break;
                case "collect":
                {
                    if (ShopGone()) break;
                    var o = ShopScreen.Current.Opening;
                    if (o == null || o.Finished) Go("shop-back");
                    else Nudge();
                    break;
                }
                case "shop-back":
                    if (ShopScreen.Current == null) { Go("shop-out"); break; }
                    if (_view.Lit == null && ShopBox("back").HasValue) Enter("shop-back");   // (its box wasn't drawn yet)
                    Nudge();
                    break;
                case "shop-out":
                    // (the Shop's way out plays over the menu: Characters once it's gone)
                    if (m != null && m.TutorialCanStart && Since > 300) Go("chars");
                    break;
                case "chars": if (tap) { _step = 3; Go(Step3Start()); } break;

                // step 3
                case "xp": if (tap) { GiveXp(); Go("xp-wait"); } break;
                case "xp-wait":
                {
                    if (m == null) break;
                    // (the XP written first: the server's levelClaim reads it; a write that doesn't come back in 8 s: on anyway)
                    bool written = _xpWrite == null || _xpWrite.IsCompleted;
                    if ((written && Since > 500) || Since > 8000)
                    {
                        if (m.TutorialLevelUp(1, 2)) Go("levelup");
                        else if (Since > 12000) Go("level");   // (it can't come up: on without it)
                    }
                    break;
                }
                case "levelup":
                    if (m != null && !m.LevelUpOpen && !LevelUpScreen.Up && Since > 400 && m.TutorialCanStart) Go("level");
                    break;
                case "level": if (tap) Go("games"); break;
                case "games": if (tap && Since > 500) Go("gems"); break;
                case "gems": if (tap) Go("gems-shop"); break;
                case "gems-shop": if (tap && Since > 500) Go("house"); break;
                case "house": if (tap && Since > 400) Go("done"); break;   // (2027-01-01: over at level 2, was step 4, the house)

                // step 4
                case "crib":
                    if (m != null && m.Where != MenuView.Place.Home) Go("crib-walk");
                    else Nudge();
                    break;
                case "crib-walk":
                {
                    var hs = m?.House;
                    if (hs != null && hs.Settled && Since > 600) Go(_step == 8 ? "m-home" : _step == 7 ? Step7In() : _step == 6 ? Step6In() : _step == 5 ? Step5In() : Step4In(hs));
                    else if (m != null && m.Where == MenuView.Place.Home && m.TutorialCanStart && Since > 1500) Go("crib");   // (it didn't open)
                    break;
                }
                case "crib-hi": if (HouseGone()) break; if (tap) Go("crib-rooms"); break;
                case "crib-rooms": if (HouseGone()) break; if (tap) Go("map"); break;
                case "map":
                    if (HouseGone()) break;
                    if (m.House.MapOpen) Go("map-wait");
                    else { Follow(); Nudge(); }
                    break;
                case "map-wait":
                    if (HouseGone()) break;
                    if (m.House.MapUp && Since > 300) Go("map-tour");
                    else if (!m.House.MapOpen && Since > 600) Go("map");
                    break;
                case "map-tour": if (HouseGone()) break; if (tap) Go("map-back"); break;
                case "map-back":
                    if (HouseGone()) break;
                    if (!m.House.MapOpen) Go("map-out");
                    else { Follow(); Nudge(); }
                    break;
                case "map-out":
                    if (HouseGone()) break;
                    if (m.House.MapOpen) { if (m.House.MapUp) Go("map-back"); break; }   // (another room picked: back to the map)
                    if (m.House.Room != "living" && m.House.Settled) { Go("map"); break; }
                    if (m.House.Settled && Since > 500) Go(UpCount() >= Buys.Length ? "liv-done" : "liv");
                    break;
                case "liv": if (HouseGone()) break; if (tap) NextBuy(); break;
                case "drawer":
                    if (HouseGone()) break;
                    if (m.House.CatalogOpen) Go("cat-wait");
                    else if (m.House.DrawerOpen) { if (_drawerAt < 0) _drawerAt = _clock.Now; if (_clock.Now - _drawerAt > 800) { _drawerAt = -1; Go("cat-btn"); } }
                    else { _drawerAt = -1; Follow(); Nudge(); }
                    break;
                case "cat-btn":
                    if (HouseGone()) break;
                    if (m.House.CatalogOpen) { _catSeen = true; Go("cat-wait"); }
                    else if (!m.House.DrawerOpen) Go("drawer");
                    else { Follow(); Nudge(); }
                    break;
                case "cat-wait":
                    if (HouseGone()) break;
                    if (!m.House.CatalogOpen) { if (Since > 600) NextBuy(); break; }
                    if (Since > 700) CatalogNext();
                    break;
                case "cat-tab":
                    if (HouseGone() || CatalogGone()) break;
                    if (m.House.CatalogCat == Cur.cat) Go("cat-wait");
                    else { Follow(); Nudge(); }
                    break;
                case "cat-card":
                    if (HouseGone() || CatalogGone()) break;
                    if (m.House.CatalogDetail == Cur.id) Go("cat-wait");
                    else if (m.House.CatalogCat != Cur.cat) Go("cat-tab");
                    else { Follow(); Nudge(); }
                    break;
                case "cat-buy":
                    if (HouseGone() || CatalogGone()) break;
                    if (m.House.Owns(Cur.id)) { if (Since > 300) Go("cat-wait"); }
                    else if (m.House.CatalogDetail != Cur.id) Go("cat-wait");
                    else { Follow(); Nudge(); }
                    break;
                case "cat-put":
                    if (HouseGone()) break;
                    if (m.House.IsUp(Cur.id) || !m.House.CatalogOpen) Go("put-up");
                    else if (m.House.CatalogDetail != Cur.id) Go("cat-wait");
                    else { Follow(); Nudge(); }
                    break;
                case "put-up":
                    if (HouseGone()) break;
                    if (Since > 1600 && m.House.Settled) NextBuy();
                    break;
                case "liv-done": if (HouseGone()) break; if (tap) { GiveXp(3, "xp3"); Go("xp3-wait"); } break;
                case "xp3-wait":
                {
                    if (m == null) break;
                    bool written = _xpWrite == null || _xpWrite.IsCompleted;
                    if ((written && Since > 500) || Since > 8000)
                    {
                        // (level 3's road prize isn't shown or claimed: it waits on the Level Road, TUTORIAL_PLAN)
                        if (m.TutorialLevelUp(2, 3, true)) Go("levelup3");
                        else if (Since > 12000) { m.House?.SetLevel(3); Go("lv3"); }
                    }
                    break;
                }
                case "levelup3":
                    if (m != null && !m.LevelUpOpen && !LevelUpScreen.Up && Since > 400) { m.House?.SetLevel(3); Go("lv3"); }
                    break;
                // (step 5 follows at once: the kitchen is open)
                case "lv3": if (tap && Since > 400) { _step = 5; Save(5, null); Go(Step5In()); } break;

                // step 5
                case "k-go":
                    if (HouseGone()) break;
                    if (m.House.MapOpen) Go("k-wait");
                    else if (m.House.Room == "kitchen" && m.House.Settled) Go(Step5In());
                    else { Follow(); Nudge(); }
                    break;
                case "k-wait":
                    if (HouseGone()) break;
                    if (m.House.MapOpen) { if (m.House.MapUp && Since > 300) Go("k-map"); }
                    else if (m.House.Settled && Since > 500) Go(m.House.Room == "kitchen" ? Step5In() : "k-go");
                    break;
                case "k-map":
                    if (HouseGone()) break;
                    if (!m.House.MapOpen) Go("k-wait");
                    else { Follow(); Nudge(); }
                    break;
                case "k-hi": if (HouseGone() || KitchenGone()) break; if (tap) Go("k-hi2"); break;
                case "k-hi2": if (HouseGone() || KitchenGone()) break; if (tap) NextBuy(); break;
                case "k-unlock":
                    if (HouseGone()) break;
                    if (!m.House.UnlockUp) { if (Since > 300) ItemNext(); }
                    else if (PointAt("unlock:later").HasValue) Go("k-unlock2");
                    break;
                case "k-unlock2":
                    if (HouseGone()) break;
                    if (!m.House.UnlockUp) Go("cat-wait");   // (the Catalog again: its Place it)
                    else { Follow(); Nudge(); }
                    break;
                case "k-sq":
                {
                    if (HouseGone() || KitchenGone()) break;
                    string key = FeedKey();
                    if (m.House.SquishyPicked(key)) { Go("k-needs"); break; }
                    if (!m.House.SquishyHere(key)) { if (Since > 1500) m.House.BringSquishy(key); }
                    Follow(); Nudge();
                    break;
                }
                case "k-needs":
                    if (HouseGone() || KitchenGone()) break;
                    if (_view.Lit == null && PointAt("needs") is TutBox nb) _view.Light(nb);   // (the card pops in: lit once it's there)
                    if (tap && Since > 400) Go("k-needs2");
                    break;
                case "k-needs2": if (HouseGone() || KitchenGone()) break; if (tap) Go("k-food"); break;
                case "k-food": if (HouseGone()) break; if (tap && Since > 500) Go("k-feed"); break;
                case "k-feed":
                    if (HouseGone()) break;
                    if (m.House.FeedOpen) Go("f-wait");
                    else if (KitchenGone()) break;
                    else { Follow(); Nudge(); }
                    break;
                case "f-wait":
                {
                    if (HouseGone()) break;
                    if (!m.House.FeedOpen) { if (Since > 600) Go(m.House.Room == "kitchen" ? "k-feed" : "k-go"); break; }
                    if (!m.House.FeedUp || Since < 400) break;
                    var pg = m.House.FeedPage;
                    if (pg == SquishSquad.Games.Feed.FeedFlowView.Page.Games) Go("f-card");
                    else if (pg == SquishSquad.Games.Feed.FeedFlowView.Page.Pick) Go("f-pick");
                    else if (Since > 900) Go(_favGiven && m.House.FeedGiven > _given0 ? "f-love" : _favGiven ? "f-gift" : m.House.FeedGiven > 0 ? "f-dislike" : "f-play");
                    break;
                }
                case "f-card":
                case "f-pick":
                {
                    if (FeedGone()) break;
                    var want = _ph == "f-card" ? SquishSquad.Games.Feed.FeedFlowView.Page.Games : SquishSquad.Games.Feed.FeedFlowView.Page.Pick;
                    if (m.House.FeedPage != want) Go("f-wait");
                    else { Follow(); Nudge(); }
                    break;
                }
                case "f-play":
                case "f-gift":
                    if (FeedGone()) break;
                    if (m.House.FeedPage != SquishSquad.Games.Feed.FeedFlowView.Page.Play) { Go("f-wait"); break; }
                    if (m.House.FeedGiven > (_ph == "f-gift" ? _given0 : 0)) { _eatNext = _ph == "f-gift" ? "f-love" : "f-dislike"; Go("f-eat"); }
                    else if (m.House.FeedEating) { _view.Light(null); _view.Hand(null, null); }   // (a food in the hand: out of its way)
                    else { Follow(); Nudge(); }
                    break;
                case "f-eat":
                    // (the meal: eaten, the bar moved)
                    if (FeedGone()) break;
                    if (!m.House.FeedEating && Since > 2200) Go(_eatNext);
                    break;
                case "f-dislike": if (FeedGone()) break; if (tap) Go("f-dislike2"); break;
                case "f-dislike2": if (FeedGone()) break; if (tap) Go("f-gift"); break;
                case "f-love": if (FeedGone()) break; if (tap && Since > 400) Go("f-out"); break;
                case "f-out":
                    if (HouseGone()) break;
                    if (!m.House.FeedOpen && Since > 400) Go("choice");
                    else if (Since > 3000) m.House.CloseFeed();
                    break;
                case "choice":
                    if (!tap || Since < 500) break;
                    if (v.ChoiceBox(0).Contains(_tapDp.x, _tapDp.y)) { v.Pick(0); _choseAt = _clock.Now; Go("chose-more"); }
                    else if (v.ChoiceBox(1).Contains(_tapDp.x, _tapDp.y)) { v.Pick(1); _choseAt = _clock.Now; Go("chose-skip"); }
                    break;
                case "chose-more": if (_clock.Now - _choseAt > 350) { v.Choice(null, null); _step = 6; Save(6, null); Go(Step6In()); } break;   // (the button's press seen first)
                case "chose-skip": if (_clock.Now - _choseAt > 350) Go("skip"); break;
                case "skip": if (tap && Since > 400) { GiveXp(5, "skip"); Go("skip-wait"); } break;
                case "skip-wait":
                {
                    if (m == null) break;
                    bool written = _xpWrite == null || _xpWrite.IsCompleted;
                    if ((written && Since > 500) || Since > 8000)
                    {
                        // (levels 4 and 5 shown and claimed: their road prizes paid, TUTORIAL_PLAN's skip)
                        if (m.TutorialLevelUp(3, 5)) Go("levelup5");
                        else if (Since > 12000) Go("skip-give");
                    }
                    break;
                }
                case "levelup5":
                    if (m != null && !m.LevelUpOpen && !LevelUpScreen.Up && Since > 400) Go("skip-give");
                    break;
                case "skip-give":
                {
                    if (HouseGone()) break;
                    m.House.SetLevel(5);
                    m.House.GiveStarters();
                    _reveals.Clear(); _reveals.Add("bath"); _reveals.Add("sleepover");
                    Go("rev-wait");
                    break;
                }
                case "rev-wait":
                    if (HouseGone()) break;
                    if (m.House.UnlockUp) break;
                    if (Since < 500) break;
                    if (_reveals.Count == 0) { Go("bye"); break; }
                    var g = _reveals[0]; _reveals.RemoveAt(0);
                    if (m.House.RevealGame(g, g == "bath" ? "A gift: a bathtub for your bathroom!" : "A gift: a bed for your bedroom!")) Go("rev");
                    break;
                case "rev":
                    if (HouseGone()) break;
                    if (!m.House.UnlockUp) Go("rev-wait");
                    else if (PointAt("unlock:later").HasValue) Go("rev2");
                    break;
                case "rev2":
                    if (HouseGone()) break;
                    if (!m.House.UnlockUp) Go("rev-wait");
                    else { Follow(); Nudge(); }
                    break;
                case "bye": if (tap && Since > 500) Go("done"); break;

                // step 6
                case "xp4": if (tap && Since > 400) { GiveXp(4, "xp4"); Go("xp4-wait"); } break;
                case "xp4-wait":
                {
                    if (m == null) break;
                    bool written = _xpWrite == null || _xpWrite.IsCompleted;
                    if ((written && Since > 500) || Since > 8000)
                    {
                        // (level 4 shown and claimed: its road prize, 400 coins, paid: the tub's)
                        if (m.TutorialLevelUp(3, 4)) Go("levelup4");
                        else if (Since > 12000) { m.House?.SetLevel(4); Go("lv4"); }
                    }
                    break;
                }
                case "levelup4":
                    if (m != null && !m.LevelUpOpen && !LevelUpScreen.Up && Since > 400) { m.House?.SetLevel(4); Go("lv4"); }
                    break;
                case "lv4": if (tap && Since > 400) Go(Step6In()); break;
                case "b-go":
                    if (HouseGone()) break;
                    if (m.House.MapOpen) Go("b-wait");
                    else if (m.House.Room == "bathroom" && m.House.Settled) Go(Step6In());
                    else { Follow(); Nudge(); }
                    break;
                case "b-wait":
                    if (HouseGone()) break;
                    if (m.House.MapOpen) { if (m.House.MapUp && Since > 300) Go("b-map"); }
                    else if (m.House.Settled && Since > 500) Go(m.House.Room == "bathroom" ? Step6In() : "b-go");
                    break;
                case "b-map":
                    if (HouseGone()) break;
                    if (!m.House.MapOpen) Go("b-wait");
                    else { Follow(); Nudge(); }
                    break;
                case "b-hi": if (HouseGone() || BathroomGone()) break; if (tap) Go("b-hi2"); break;
                case "b-hi2": if (HouseGone() || BathroomGone()) break; if (tap) NextBuy(); break;
                case "b-sq":
                {
                    if (HouseGone() || BathroomGone()) break;
                    string key = FeedKey();
                    if (m.House.SquishyPicked(key)) { Go("b-needs"); break; }
                    if (!m.House.SquishyHere(key)) { if (Since > 1500) m.House.BringSquishy(key); }
                    Follow(); Nudge();
                    break;
                }
                case "b-needs":
                    if (HouseGone() || BathroomGone()) break;
                    if (_view.Lit == null && PointAt("needs") is TutBox bb) _view.Light(bb);
                    if (tap && Since > 400) Go("b-needs2");
                    break;
                case "b-needs2": if (HouseGone() || BathroomGone()) break; if (tap) Go("b-bath"); break;
                case "b-bath":
                    if (HouseGone()) break;
                    if (m.House.BathOpen) Go("s-wait");
                    else if (BathroomGone()) break;
                    else { Follow(); Nudge(); }
                    break;
                case "s-wait":
                {
                    if (HouseGone()) break;
                    if (!m.House.BathOpen) { if (Since > 600) Go(m.House.Room == "bathroom" ? "b-bath" : "b-go"); break; }
                    if (!m.House.BathUp || Since < 400) break;
                    var pg = m.House.BathPage;
                    if (pg == SquishSquad.Games.Bath.BathFlowView.Page.Games) Go("s-card");
                    else if (pg == SquishSquad.Games.Bath.BathFlowView.Page.Pick) Go(m.House.BathPicked(FeedKey()) ? "s-pick" : "s-tile");
                    else if (pg == SquishSquad.Games.Bath.BathFlowView.Page.Play) Go(_bathTold ? "s-play2" : "s-play");
                    else if (pg == SquishSquad.Games.Bath.BathFlowView.Page.Result) Go("s-done");
                    break;
                }
                case "s-card":
                case "s-tile":
                case "s-pick":
                {
                    if (BathGone()) break;
                    var want = _ph == "s-card" ? SquishSquad.Games.Bath.BathFlowView.Page.Games : SquishSquad.Games.Bath.BathFlowView.Page.Pick;
                    bool picked = m.House.BathPicked(FeedKey());
                    if (m.House.BathPage != want || (_ph == "s-tile" && picked) || (_ph == "s-pick" && !picked)) Go("s-wait");
                    else { Follow(); Nudge(); }
                    break;
                }
                case "s-play":
                    if (BathGone()) break;
                    if (m.House.BathPage != SquishSquad.Games.Bath.BathFlowView.Page.Play) { Go("s-wait"); break; }
                    if (tap && Since > 400) { _bathTold = true; Go("s-play2"); }
                    break;
                case "s-play2":
                    if (BathGone()) break;
                    if (m.House.BathPage != SquishSquad.Games.Bath.BathFlowView.Page.Play) Go(m.House.BathPage == SquishSquad.Games.Bath.BathFlowView.Page.Result ? "s-done" : "s-wait");
                    break;
                case "s-done": if (BathGone()) break; if (tap && Since > 600) Go("s-out"); break;
                case "s-out":
                    if (HouseGone()) break;
                    if (!m.House.BathOpen && m.House.Settled && Since > 400) Go("b-end");
                    else if (m.House.BathOpen && Since > 3000) m.House.CloseBath();
                    break;
                case "b-end": if (HouseGone()) break; if (tap && Since > 500) { _step = 7; Save(7, null); Go(Step7In()); } break;

                // step 7
                case "xp5": if (tap && Since > 400) { GiveXp(5, "xp5"); Go("xp5-wait"); } break;
                case "xp5-wait":
                {
                    if (m == null) break;
                    bool written = _xpWrite == null || _xpWrite.IsCompleted;
                    if ((written && Since > 500) || Since > 8000)
                    {
                        // (level 5 shown and claimed: its road prize, 30 gems, paid; the bedroom on its cards)
                        if (m.TutorialLevelUp(4, 5)) Go("levelup5b");
                        else if (Since > 12000) { m.House?.SetLevel(5); Go("lv5"); }
                    }
                    break;
                }
                case "levelup5b":
                    if (m != null && !m.LevelUpOpen && !LevelUpScreen.Up && Since > 400) { m.House?.SetLevel(5); Go("lv5"); }
                    break;
                case "lv5": if (tap && Since > 400) Go(Step7In()); break;
                case "d-go":
                    if (HouseGone()) break;
                    if (m.House.MapOpen) Go("d-wait");
                    else if (m.House.Room == "bedroom" && m.House.Settled) Go(Step7In());
                    else { Follow(); Nudge(); }
                    break;
                case "d-wait":
                    if (HouseGone()) break;
                    if (m.House.MapOpen) { if (m.House.MapUp && Since > 300) Go("d-map"); }
                    else if (m.House.Settled && Since > 500) Go(m.House.Room == "bedroom" ? Step7In() : "d-go");
                    break;
                case "d-map":
                    if (HouseGone()) break;
                    if (!m.House.MapOpen) Go("d-wait");
                    else { Follow(); Nudge(); }
                    break;
                case "d-hi": if (HouseGone() || BedroomGone()) break; if (tap) Go("d-hi2"); break;
                case "d-hi2": if (HouseGone() || BedroomGone()) break; if (tap) NextBuy(); break;
                case "d-sq":
                {
                    if (HouseGone() || BedroomGone()) break;
                    string key = FeedKey();
                    if (m.House.SquishyPicked(key)) { Go("d-needs"); break; }
                    if (!m.House.SquishyHere(key)) { if (Since > 1500) m.House.BringSquishy(key); }
                    Follow(); Nudge();
                    break;
                }
                case "d-needs":
                    if (HouseGone() || BedroomGone()) break;
                    if (_view.Lit == null && PointAt("needs") is TutBox db) _view.Light(db);
                    if (tap && Since > 400) Go("d-needs2");
                    break;
                case "d-needs2": if (HouseGone() || BedroomGone()) break; if (tap) Go("d-sleep"); break;
                case "d-sleep":
                    if (HouseGone()) break;
                    if (m.House.SleepOpen) Go("z-wait");
                    else if (BedroomGone()) break;
                    else { Follow(); Nudge(); }
                    break;
                case "z-wait":
                {
                    if (HouseGone()) break;
                    if (!m.House.SleepOpen) { if (Since > 600) Go(m.House.Room == "bedroom" ? "d-sleep" : "d-go"); break; }
                    if (!m.House.SleepUp || Since < 400) break;
                    var pg = m.House.SleepPage;
                    string next = ZPhase(pg);
                    if (next != null) Go(next);
                    break;
                }
                case "z-card":
                case "z-tile":
                case "z-pick":
                case "z-hub":
                case "z-easy":
                case "z-play":
                case "z-again":
                    if (SleepGone()) break;
                    if (ZPhase(m.House.SleepPage) != _ph) Go("z-wait");
                    else { Follow(); Nudge(); }
                    break;
                case "z-intro":
                    if (SleepGone()) break;
                    if (m.House.SleepPage != SquishSquad.Games.Sleep.SleepFlowView.Page.Intro) { Go("z-wait"); break; }
                    if (tap && Since > 400) { _sleepTold = true; Go("z-play"); }
                    break;
                case "z-play2":
                {
                    // (the night, HOW TO PLAY: the player's; any other page: its step)
                    if (SleepGone()) break;
                    var pg = m.House.SleepPage;
                    if (ZPhase(pg) != "z-play2") Go("z-wait");
                    break;
                }
                case "z-done": if (SleepGone()) break; if (tap && Since > 600) Go("z-out"); break;
                case "z-out":
                    if (HouseGone()) break;
                    if (!m.House.SleepOpen && m.House.Settled && Since > 400) Go("d-end");
                    else if (m.House.SleepOpen && Since > 3000) m.House.CloseSleep();
                    break;
                case "d-end": if (HouseGone()) break; if (tap && Since > 500) { _step = 8; Save(8, null); Go("m-home"); } break;

                // step 8
                case "m-home":
                    if (m == null) break;
                    if (m.House == null) Go("m-wait");
                    else { Follow(); Nudge(); }
                    break;
                case "m-wait":
                    if (m == null) break;
                    if (m.House == null && m.TutorialCanStart && Since > 600) Go("dc-orb");
                    else if (m.House != null && m.House.Settled && Since > 3000) Go("m-home");   // (it didn't go)
                    break;
                case "dc-orb":
                    if (m == null) break;
                    if (m.DailyOpen) Go("dc-wait");
                    else if (m.House != null) Go("m-home");
                    else { Follow(); Nudge(); }
                    break;
                case "dc-wait":
                    if (m == null) break;
                    if (m.DailyUp && Since > 400) Go("dc-hi");
                    else if (!m.DailyOpen && Since > 600) Go("dc-orb");
                    break;
                case "dc-hi":
                case "dc-game":
                case "dc-crib":
                case "dc-row":
                case "dc-chest":
                {
                    if (m == null) break;
                    if (!m.DailyOpen) { Go("dc-orb"); break; }
                    var part = DcPart(_ph);
                    if (part != null && _view.Lit == null && PointAt("daily:" + part) is TutBox dcb) _view.Light(dcb);   // (the sheet in: lit once it's there)
                    if (tap && Since > 500) Go(_ph == "dc-hi" ? "dc-game" : _ph == "dc-game" ? "dc-crib" : _ph == "dc-crib" ? "dc-row" : _ph == "dc-row" ? "dc-chest" : "dc-close");
                    break;
                }
                case "dc-close":
                    if (m == null) break;
                    if (!m.DailyOpen) Go("dc-out");
                    else { Follow(); Nudge(); }
                    break;
                case "dc-out":
                    if (m != null && !m.DailyOpen && m.TutorialCanStart && Since > 400) Go("bye");
                    break;
            }
        }

        // the player waits on a target: after ~8 s the hand comes back and taps again, and Mittens says it again
        void Nudge()
        {
            if (_clock.Now - _idleAt < 8000) return;
            _idleAt = _clock.Now;
            _view.Nudge();
        }

        TutBox? MenuBox(string tap)
        {
            var r = MenuScreen.Instance?.TutorialRect(tap);
            return r.HasValue ? Dp(r.Value) : (TutBox?)null;
        }

        TutBox? PieceBox(string id)
        {
            var r = MenuScreen.Instance?.TutorialPieceRect(id);
            return r.HasValue ? Dp(r.Value) : (TutBox?)null;
        }

        TutBox? ParkBackBox()
        {
            var r = MenuScreen.Instance?.ParkBackRect();
            return r.HasValue ? Dp(r.Value) : (TutBox?)null;
        }

        static ChestSmashView Smash => ShopScreen.Current?.Opening?.Smash;
        static TutBox? ShopBox(string hit) => ShopScreen.Current?.Shop?.BoxOf(hit);
        static TutBox? FrameBox(SquishSquad.Ui.Screens.Frame? f) => f.HasValue && f.Value.W > 0 ? new TutBox(f.Value.X, f.Value.Y, f.Value.W, f.Value.H) : (TutBox?)null;
        // the Snack Shack's chests, their windows and OPEN buttons
        static TutBox? ChestRow()
        {
            TutBox? u = null;
            foreach (var size in new[] { "common", "rare", "epic", "legendary" })
                foreach (var hit in new[] { "art:snack:" + size, "buy:snack:" + size })
                {
                    var b = ShopBox(hit);
                    if (!b.HasValue) continue;
                    if (!u.HasValue) { u = b; continue; }
                    float x0 = Math.Min(u.Value.X, b.Value.X), y0 = Math.Min(u.Value.Y, b.Value.Y);
                    float x1 = Math.Max(u.Value.X + u.Value.W, b.Value.X + b.Value.W), y1 = Math.Max(u.Value.Y + u.Value.H, b.Value.Y + b.Value.H);
                    u = new TutBox(x0, y0, x1 - x0, y1 - y0);
                }
            return u?.Grow(6);
        }
        // the Shop closed under a step that needs it (some other way): back to its door
        bool ShopGone()
        {
            if (ShopScreen.Current != null) return false;
            var m = MenuScreen.Instance;
            if (m != null && !m.Busy && m.TutorialCanStart) Go(ChestBought ? "chars" : "shop");
            return true;
        }
        static bool ChestBought => TutorialSteps.ChestPaid(CharactersPageLink.Get()?.Profile);

        // where step 3 starts (again, after a restart): the XP not given yet, LEVEL UP not collected yet, or after it
        static string Step3Start()
        {
            var p = CharactersPageLink.Get()?.Profile;
            if (PerfLab.Tut >= 0 || p == null || !TutorialSteps.XpPaid(p)) return "xp";
            return TutorialSteps.LevelClaimed(p, 2) ? "level" : "xp-wait";
        }

        // ---- step 4's: the house ------------------------------------------------------------------------------------------
        // what the living room gets, in the order bought (the cheapest of each: TUTORIAL_PLAN), and its Catalog tab
        static readonly (string id, string cat, string what, int cost)[] Buys =
            { ("LIV-001", "Walls", "wallpaper", 30), ("LIV-005", "Floor", "floor", 45), ("LIV-009", "Ceiling", "ceiling", 70) };
        int _buy;
        bool _catSeen;
        double _drawerAt = -1;
        string _point;   // what the phase lights in the house (HouseScreen.TutorialRect), followed as it moves
        bool _pointGrow;

        // the house's thing lit, the hand on it, only it taps (null: where it isn't drawn yet: nothing lit)
        void Point(string what, bool grow)
        {
            _point = what; _pointGrow = grow;
            _view.Light(null); _view.Hand(null, null); _allow = Nothing;
            Follow();
        }
        void Follow()
        {
            var at = PointAt(_point);
            if (!at.HasValue) { if (_view.Lit != null) { _view.Light(null); _view.Hand(null, null); _allow = Nothing; } return; }
            var b = at.Value;
            _view.Light(b); _view.Hand(b.Cx, b.Cy);
            _allow = Only(b.Grow(_pointGrow ? 6 : 3));
        }

        // where a thing is, screen dp: the house's (HouseScreen.TutorialRect), "feed:..." Feed the Squad's (FeedFlowView.BoxOf),
        // "unlock:play" / "unlock:later" NEW GAME UNLOCKED!'s buttons
        static TutBox? PointAt(string what)
        {
            if (what == null) return null;
            if (what.StartsWith("unlock:")) { var u = UnlockScreen.ButtonBox(what.Substring(7)); return u.HasValue ? new TutBox(u.Value.x, u.Value.y, u.Value.w, u.Value.h) : (TutBox?)null; }
            var hs = MenuScreen.Instance?.House;
            if (what.StartsWith("feed:")) { var f = hs?.FeedBox(what.Substring(5)); return f.HasValue ? new TutBox(f.Value.x, f.Value.y, f.Value.w, f.Value.h) : (TutBox?)null; }
            if (what.StartsWith("bath:")) { var f = hs?.BathBoxOf(what.Substring(5)); return f.HasValue ? new TutBox(f.Value.x, f.Value.y, f.Value.w, f.Value.h) : (TutBox?)null; }
            if (what.StartsWith("daily:")) { var f = MenuScreen.Instance?.DailyBox(what.Substring(6)); return f.HasValue ? new TutBox(f.Value.x, f.Value.y, f.Value.w, f.Value.h) : (TutBox?)null; }
            if (what.StartsWith("menu:")) { var r0 = MenuScreen.Instance?.TutorialRect(what.Substring(5)); return r0.HasValue ? Dp(r0.Value) : (TutBox?)null; }
            if (what.StartsWith("sleep:")) { var f = hs?.SleepBoxOf(what.Substring(6)); return f.HasValue ? new TutBox(f.Value.x, f.Value.y, f.Value.w, f.Value.h) : (TutBox?)null; }
            var r = hs?.TutorialRect(what);
            return r.HasValue ? Dp(r.Value) : (TutBox?)null;
        }

        // where step 4 goes on, in the house (again, after a restart): the XP given, all three up, or the tour
        static string Step4In(SquishSquad.House.View.HouseScreen hs)
        {
            var p = CharactersPageLink.Get()?.Profile;
            if (PerfLab.Tut < 0 && p != null && TutorialSteps.Paid(p, "xp3")) return "lv3";
            return UpCount() >= Buys.Length ? "liv-done" : "crib-hi";
        }
        static int UpCount()
        {
            var hs = MenuScreen.Instance?.House; int n = 0;
            if (hs != null) foreach (var b in Buys) if (hs.IsUp(b.id)) n++;
            return n;
        }
        // the next of the three not up yet: the Catalog's way to it, or the room done
        void NextBuy()
        {
            var hs = MenuScreen.Instance?.House;
            _buy = -1;
            for (int i = 0; i < Buys.Length; i++) if (hs == null || !hs.IsUp(Buys[i].id)) { _buy = i; break; }
            if (_step >= 5) { ItemNext(); return; }
            if (_buy < 0) { Go("liv-done"); return; }
            if (hs != null && hs.CatalogOpen) CatalogNext();
            else Go(hs != null && hs.DrawerOpen ? "cat-btn" : "drawer");
        }
        // in the Catalog: its tab, its card, its Buy, its Put it up
        void CatalogNext()
        {
            var hs = MenuScreen.Instance?.House;
            if (hs == null || (_buy < 0 && _step < 5)) return;
            if (hs.UnlockUp) { Go("k-unlock"); return; }   // (step 5's fridge bought: its NEW GAME UNLOCKED! over the Catalog)
            var (id, cat, _, _) = Cur;
            if (hs.CatalogDetail == id) Go(hs.Owns(id) ? "cat-put" : "cat-buy");
            else if (hs.CatalogCat != cat) Go("cat-tab");
            else Go("cat-card");
        }
        // the house closed under a step that needs it (some other way): back to its door
        bool HouseGone()
        {
            var m = MenuScreen.Instance;
            if (m?.House != null) return false;
            if (m != null && !m.Busy && m.TutorialCanStart) Go("crib");
            return true;
        }
        // the Catalog closed under a step in it: the way back into it
        bool CatalogGone()
        {
            var hs = MenuScreen.Instance?.House;
            if (hs == null || hs.CatalogOpen) return false;
            NextBuy();
            return true;
        }

        // ---- step 5's: the kitchen ----------------------------------------------------------------------------------------
        // the fridge it buys (the cheapest: KIT-015, Electronics, 125 coins: 155 -> 30), its goal, what's bought in the
        // Catalog's steps now (step 4's three or step 5's fridge)
        static readonly (string id, string cat, string what, int cost) Fridge = ("KIT-015", "Electronics", "fridge", 125);
        // (step 6's tub: the cheapest, BTH-015, Furniture, 125 coins: 430 -> 305)
        static readonly (string id, string cat, string what, int cost) Tub = ("BTH-015", "Furniture", "tub", 125);
        // (step 7's bed: the cheapest, BED-015, Furniture, 125 coins: 305 -> 180; it holds one)
        static readonly (string id, string cat, string what, int cost) Bed = ("BED-015", "Furniture", "bed", 125);
        (string id, string cat, string what, int cost) Cur => _step == 7 ? Bed : _step == 6 ? Tub : _step == 5 ? Fridge : Buys[Math.Max(0, _buy)];
        string ItemGoal => _step == 7 ? "Buy a bed" : _step == 6 ? "Buy a tub" : "Buy a fridge";
        // the room the item goes in, its phases' first letter (k-, b-, d-)
        string ItemRoom => _step == 7 ? "bedroom" : _step == 6 ? "bathroom" : "kitchen";
        string ItemPre => _step == 7 ? "d" : _step == 6 ? "b" : "k";
        // (a need opens full when its game does: the step shows it low, to fill: TUTORIAL_PLAN)
        const double FoodLow = 40, BathLow = 30, SleepLow = 25;
        bool _bathTold, _sleepTold;
        void GoalNow()
        {
            if (_step >= 5) _view.Goal(ItemGoal, MenuScreen.Instance?.House?.Owns(Cur.id) == true ? 1 : 0, 1);
            else _view.Goal("Fix up the living room", UpCount(), Buys.Length);
        }
        string _food1, _fav, _eatNext = "f-dislike";
        bool _favGiven;
        int _given0;
        double _choseAt;
        readonly List<string> _reveals = new List<string>();

        // where step 5 goes on (again, after a restart): the skip's gifts, the fridge, its game, or the way to the kitchen
        string Step5In()
        {
            var hs = MenuScreen.Instance?.House;
            var p = CharactersPageLink.Get()?.Profile;
            if (PerfLab.Tut < 0 && p != null && TutorialSteps.Paid(p, "skip")) return hs == null ? "crib" : "skip-give";
            if (hs == null) return "crib";
            if (hs.Room != "kitchen") return "k-go";
            if (!hs.Owns(Fridge.id)) return "k-hi";
            if (!hs.IsUp(Fridge.id)) return "k-hi2";
            return "k-sq";
        }
        // the fridge's (step 6: the tub's) way: bought and up (the squishy and its needs card next), or the Catalog's way to it
        void ItemNext()
        {
            var hs = MenuScreen.Instance?.House;
            if (hs == null) { Go("crib"); return; }
            if (hs.UnlockUp) { Go("k-unlock"); return; }
            if (hs.IsUp(Cur.id)) { Go(ItemPre + "-sq"); return; }
            if (hs.Room != ItemRoom) { Go(ItemPre + "-go"); return; }
            if (hs.CatalogOpen) CatalogNext();
            else Go(hs.DrawerOpen ? "cat-btn" : "drawer");
        }
        // left the kitchen (the map, a door): back to it
        bool KitchenGone()
        {
            var hs = MenuScreen.Instance?.House;
            if (hs == null || hs.Room == "kitchen" || !hs.Settled) return false;
            Go("k-go");
            return true;
        }
        // ---- step 6's: the bathroom -------------------------------------------------------------------------------------
        // where step 6 goes on (again, after a restart): the XP, LEVEL UP, the way to the bathroom, the tub, or its bath
        string Step6In()
        {
            var hs = MenuScreen.Instance?.House;
            var p = CharactersPageLink.Get()?.Profile;
            if (hs == null) return "crib";
            if (PerfLab.Tut < 0 && p != null && !TutorialSteps.Paid(p, "xp4")) return "xp4";
            if (PerfLab.Tut < 0 && p != null && !TutorialSteps.LevelClaimed(p, 4)) return "xp4-wait";
            if (PerfLab.Tut >= 0 && hs.Level < 4) return "xp4";
            if (hs.Room != "bathroom") return "b-go";
            if (!hs.Owns(Tub.id)) return "b-hi";
            if (!hs.IsUp(Tub.id)) return "b-hi2";
            return "b-sq";
        }
        // left the bathroom (the map, a door): back to it
        bool BathroomGone()
        {
            var hs = MenuScreen.Instance?.House;
            if (hs == null || hs.Room == "bathroom" || !hs.Settled) return false;
            Go("b-go");
            return true;
        }
        // Bubble Scrub closed under a step in it: its button again
        bool BathGone()
        {
            var hs = MenuScreen.Instance?.House;
            if (HouseGone()) return true;
            if (hs.BathOpen) return false;
            Go(hs.Room == "bathroom" ? "b-bath" : "b-go");
            return true;
        }

        // ---- step 7's: the bedroom ---------------------------------------------------------------------------------------
        // where step 7 goes on (again, after a restart): the XP, LEVEL UP, the way to the bedroom, the bed, or its night
        string Step7In()
        {
            var hs = MenuScreen.Instance?.House;
            var p = CharactersPageLink.Get()?.Profile;
            if (hs == null) return "crib";
            if (PerfLab.Tut < 0 && p != null && !TutorialSteps.Paid(p, "xp5")) return "xp5";
            if (PerfLab.Tut < 0 && p != null && !TutorialSteps.LevelClaimed(p, 5)) return "xp5-wait";
            if (PerfLab.Tut >= 0 && hs.Level < 5) return "xp5";
            if (hs.Room != "bedroom") return "d-go";
            if (!hs.Owns(Bed.id)) return "d-hi";
            if (!hs.IsUp(Bed.id)) return "d-hi2";
            return "d-sq";
        }
        // left the bedroom (the map, a door): back to it
        bool BedroomGone()
        {
            var hs = MenuScreen.Instance?.House;
            if (hs == null || hs.Room == "bedroom" || !hs.Settled) return false;
            Go("d-go");
            return true;
        }
        // Shh! Sleepover closed under a step in it: its button again
        bool SleepGone()
        {
            var hs = MenuScreen.Instance?.House;
            if (HouseGone()) return true;
            if (hs.SleepOpen) return false;
            Go(hs.Room == "bedroom" ? "d-sleep" : "d-go");
            return true;
        }
        // ---- step 8's: the Daily Challenges' part each line lights (null: the sheet as a whole, unlit)
        static string DcPart(string ph) => ph == "dc-game" ? "game" : ph == "dc-crib" ? "crib" : ph == "dc-row" ? "row" : ph == "dc-chest" ? "chest" : null;

        // Shh! Sleepover's page: the step that points on it (null: none, wait)
        string ZPhase(SquishSquad.Games.Sleep.SleepFlowView.Page? pg)
        {
            var hs = MenuScreen.Instance?.House;
            switch (pg)
            {
                case SquishSquad.Games.Sleep.SleepFlowView.Page.Games: return "z-card";
                case SquishSquad.Games.Sleep.SleepFlowView.Page.Pick: return hs != null && hs.SleepPicked(FeedKey()) ? "z-pick" : "z-tile";
                case SquishSquad.Games.Sleep.SleepFlowView.Page.Hub: return "z-hub";
                case SquishSquad.Games.Sleep.SleepFlowView.Page.Levels: return "z-easy";
                case SquishSquad.Games.Sleep.SleepFlowView.Page.Intro: return _sleepTold ? "z-play" : "z-intro";
                case SquishSquad.Games.Sleep.SleepFlowView.Page.Play: case SquishSquad.Games.Sleep.SleepFlowView.Page.Rules: return "z-play2";
                case SquishSquad.Games.Sleep.SleepFlowView.Page.Result: return hs != null && hs.SleepStars > 0 ? "z-done" : "z-again";
            }
            return null;
        }

        // Feed the Squad closed under a step in it: its button again
        bool FeedGone()
        {
            var hs = MenuScreen.Instance?.House;
            if (HouseGone()) return true;
            if (hs.FeedOpen) return false;
            Go(hs.Room == "kitchen" ? "k-feed" : "k-go");
            return true;
        }
        /// <summary>Who shows the player round: the squishy in use, at the start the first friend they chose.</summary>
        static string GuideKey() => ShopScreen.BuddyKey(CharactersPageLink.Get()?.Profile) ?? "mittens";
        string FeedKey() => MenuScreen.Instance?.House?.SquadKey ?? "mittens";
        string SquadName() => MenuScreen.Instance?.House?.SquadName(FeedKey()) ?? "Mittens";
        static string FoodWord(string food) => (SquishSquad.House.HouseFood.NameOf(food) ?? food).ToLowerInvariant();
        static string FoodPlural(string food) => food == "corn" ? "corn" : food == "fish" ? "fish" : FoodWord(food) + "s";
        // the starter food the squishy likes least (Mittens: carrot or corn, 1) and its favourite (a 5: Mittens' fish)
        string LeastLiked()
        {
            string best = SquishSquad.House.HouseFood.ByTier[0][0]; int lv = 9;
            foreach (var f in SquishSquad.House.HouseFood.ByTier[0]) { int l = SquishSquad.Games.Feed.FoodLists.Level(FeedKey(), f); if (l < lv) { lv = l; best = f; } }
            return best;
        }
        string Favourite()
        {
            // (fish first, TUTORIAL_PLAN's: Mittens' favourites are fish and sushi)
            string best = "fish"; int lv = SquishSquad.Games.Feed.FoodLists.Level(FeedKey(), "fish");
            foreach (var f in SquishSquad.Games.Feed.FoodLists.Foods) { int l = SquishSquad.Games.Feed.FoodLists.Level(FeedKey(), f); if (l > lv) { lv = l; best = f; } }
            return best;
        }

        TutBox? CardBox()
        {
            var r = MenuScreen.Instance?.ParkCardRect();
            return r.HasValue ? Dp(r.Value) : (TutBox?)null;
        }

        // ---- the profile -------------------------------------------------------------------------------------------------
        double _giftCoins, _giftGems;
        // what the gift shows it gives: all the player will have (the wallet goes up from 0 to it): the gift's 400 coins
        // (a new account has none before it) and the starting gems (an offline or lab run: 400 and 600)
        static (double coins, double gems) GiftAmounts()
        {
            var p = CharactersPageLink.Get()?.Profile;
            if (p == null) return (GiftCoins, GiftGems);
            p.TryGetValue("coins", out var c); p.TryGetValue("gems", out var g);
            double coins = HudValues.Num(c) + (TutorialSteps.GiftPaid(p) ? 0 : GiftCoins);
            return (coins, g == null ? HudValues.StartGems : HudValues.Num(g));
        }

        // the welcome gift's 400 coins (with the 100 squished they buy step 2's Common: 500 since 2026-12-24), with the step moved on and its mark, in one write (never twice: a replay or a
        // second device finds the mark). The 600 gems are the starting gems every new squad gets (functions/squad.js START:
        // a profile without `gems` has them; only the server writes gems).
        void PayGift()
        {
            var p = CharactersPageLink.Get();
            if (PerfLab.Tut >= 0 || p?.Fb == null || string.IsNullOrEmpty(p.Uid) || p.Profile == null) return;
            bool paid = TutorialSteps.GiftPaid(p.Profile);
            var f = new Dictionary<string, object> { { "tut", "1" } };
            if (!paid)
            {
                f["tutPaid.gift"] = true;
                f["coins"] = Backend.FieldValue.Increment(GiftCoins);
                f["totalEarned"] = Backend.FieldValue.Increment(GiftCoins);
                _paying = true;
            }
            _ = p.Fb.Data.UpdateProfile(p.Uid, f);
        }

        // step 3's XP: what takes the player to level 2 (XpToReach(2), 200 from none; the Squish Time game's XP counted
        // in), with its mark, in one write (never twice). The server's levelClaim then pays level 2's prize (300 coins).
        System.Threading.Tasks.Task _xpWrite;
        // (step 4's likewise: level 3, XpToReach(3) 500, 300 more; its road prize held: TutorialLevelUp's `held`)
        void GiveXp(int level = 2, string mark = "xp2")
        {
            _xpWrite = null;
            var p = CharactersPageLink.Get();
            if (PerfLab.Tut >= 0 || p?.Fb == null || string.IsNullOrEmpty(p.Uid) || p.Profile == null || TutorialSteps.Paid(p.Profile, mark)) return;
            double need = Math.Max(0, Math.Ceiling(HudValues.XpToReach(level) - HudValues.PxpOf(p.Profile)));
            var f = p.Fb.Data.XpFields(p.Profile, need, HudValues.PlayerLevel(HudValues.PxpOf(p.Profile)).level < level ? level : (double?)null);
            f["tutPaid." + mark] = true;
            _xpWrite = p.Fb.Data.UpdateProfile(p.Uid, f);
        }

        // the tutorial over (skipped at step 5): "done"
        void SaveDone()
        {
            var p = CharactersPageLink.Get();
            if (PerfLab.Tut >= 0 || p?.Fb == null || string.IsNullOrEmpty(p.Uid)) return;
            _ = p.Fb.Data.UpdateProfile(p.Uid, new Dictionary<string, object> { { "tut", "done" } });
        }

        // the step reached (nothing written offline / in the lab)
        void Save(int step, Dictionary<string, object> extra)
        {
            var p = CharactersPageLink.Get();
            if (PerfLab.Tut >= 0 || p?.Fb == null || string.IsNullOrEmpty(p.Uid)) return;
            var f = extra ?? new Dictionary<string, object>();
            f["tut"] = step.ToString(System.Globalization.CultureInfo.InvariantCulture);
            _ = p.Fb.Data.UpdateProfile(p.Uid, f);
        }
    }
}
