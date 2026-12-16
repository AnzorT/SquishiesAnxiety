// The first-run tutorial (TUTORIAL_PLAN.md, agreed with the user 2026-12-15): Mittens shows a new player round, step by
// step, over whatever screen is up. Built so far: step 0 (hi, and the welcome gift: a treasure chest that bursts open
// in a flash, the menu's wallet going from 0 to what the player has), step 1 (PLAY, the Game Park's cards, Squish Time in
// 2D, earn 100 coins, back out), step 2 (home from the park, the Shop: the groups' chests and their rarities, a Snack
// Shack Common bought with the 300 coins, its card and copies' bar, COLLECT, home: Characters) and step 3 (the XP for
// level 2 given, LEVEL UP with Cribfluf's card and the level's 300 coins, the level crest, the games collage: where XP
// and coins come from, the gems and the Shop's Gems page, CRIBFLUF lit). The steps after
// are TUTORIAL_PLAN's next phases: a profile at a step this build doesn't have yet runs nothing (the app as before).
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
        public const double GiftCoins = 200, GiftGems = 600, SquishGoal = 100;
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
            if (up && _pressed) { if (_pressBlocked) _tapFrame = true; _pressed = false; _pressBlocked = false; }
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
            if (PerfLab.Tut >= 0) return _labDone ? -1 : Math.Min(PerfLab.Tut, LastBuilt);
            return ProfileStep;
        }

        void Begin(int step)
        {
            float w = Screen.width / UiPiece.PxPerDp, h = Screen.height / UiPiece.PxPerDp;
            _clock ??= new Ticker(NowMs);
            _clock.Tick(NowMs);
            if (_view == null || w != _w || h != _h) { ScreenViewHost.EnsureLoaders(); _view = new TutorialView(w, h, _clock) { Forget = ScreenHost.ForgetPictures }; _w = w; _h = h; }
            _host ??= new ScreenHost(transform, "tutorial pieces") { BaseOrder = 2 };
            Fit();
            _cam.enabled = true;
            _on = true;
            _step = step;
            if (step == 0) { _walletOpen = false; _paying = false; }
            Debug.Log("[Tutorial] step " + step);
            Go(step == 0 ? "hi" : step == 1 ? "play" : step == 2 ? (ChestBought ? "chars" : "shop") : step == 3 ? Step3Start() : "crib");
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
                    v.Say("Hi, I'm *Mittens*! Welcome to Squish Squad!");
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
                    v.Say("Let's open a *Snack Shack Common* chest for *300 coins*!", false);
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
                    v.Say("Earn *XP* and *coins* by playing games!", true, true);
                    ScreenHost.DecodeAhead(new[] { TutorialView.GemsShopPic });
                    break;
                case "games2":
                    v.Say("There are over *12 games* to explore in *Squish Squad*!", true, true);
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
                    v.Say("And level 2 opened *Cribfluf*: your very own house!");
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
                    Point("cat:" + Buys[_buy].cat, false);
                    v.Dim(true); v.ShowGuide(true, true);   // (the tabs are bottom left: he stands right)
                    v.Say("Tap *" + Buys[_buy].cat + "*.", false, true);
                    break;
                case "cat-card":
                    Point("act:" + Buys[_buy].id, false);
                    v.Dim(true); v.ShowGuide(true, true);
                    v.Say("This " + Buys[_buy].what + " is *" + Buys[_buy].cost + " coins*. Tap its *BUY*!", false, true);
                    break;
                case "cat-buy":
                    Point("buy:" + Buys[_buy].id, false);
                    v.Dim(true); v.ShowGuide(true, false);
                    v.Say("Tap *Buy* to get it.", false, true);
                    break;
                case "cat-put":
                    Point("place:" + Buys[_buy].id, false);
                    v.Dim(true); v.ShowGuide(true, false);
                    v.Say("It's yours! Tap *Put it up* to see it in your room.", false, true);
                    break;
                case "put-up":
                    // (the room with its new look a moment: then the next one)
                    _allow = Nothing;
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true);
                    v.Goal("Fix up the living room", UpCount(), Buys.Length);
                    break;
                case "liv-done":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true);
                    v.Goal("Fix up the living room", Buys.Length, Buys.Length);
                    v.Say("Your living room looks great! Here's *300 XP* to reach *level 3*!", true, true);
                    break;
                case "xp3-wait":
                    _allow = Nothing;
                    v.Light(null); v.Say(null); v.ShowGuide(false, true); v.Goal(null, 0, 1);
                    break;
                case "lv3":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true); v.Goal(null, 0, 1);
                    v.Say("Level 3 opened the *kitchen* and a new game: *Feed the Squad*!", true, true);
                    break;

                case "end":
                    // (the steps after this one are the next phases: the app runs as before from here)
                    _allow = null;
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true); v.Goal(null, 0, 1);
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
                case "games": if (tap && Since > 500) Go("games2"); break;
                case "games2": if (tap) Go("gems"); break;
                case "gems": if (tap) Go("gems-shop"); break;
                case "gems-shop": if (tap && Since > 500) Go("house"); break;
                case "house": if (tap && Since > 400) { _step = 4; Save(4, null); Go("crib"); } break;

                // step 4
                case "crib":
                    if (m != null && m.Where != MenuView.Place.Home) Go("crib-walk");
                    else Nudge();
                    break;
                case "crib-walk":
                {
                    var hs = m?.House;
                    if (hs != null && hs.Settled && Since > 600) Go(Step4In(hs));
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
                    if (m.House.CatalogCat == Buys[_buy].cat) Go("cat-wait");
                    else { Follow(); Nudge(); }
                    break;
                case "cat-card":
                    if (HouseGone() || CatalogGone()) break;
                    if (m.House.CatalogDetail == Buys[_buy].id) Go("cat-wait");
                    else if (m.House.CatalogCat != Buys[_buy].cat) Go("cat-tab");
                    else { Follow(); Nudge(); }
                    break;
                case "cat-buy":
                    if (HouseGone() || CatalogGone()) break;
                    if (m.House.Owns(Buys[_buy].id)) { if (Since > 300) Go("cat-wait"); }
                    else if (m.House.CatalogDetail != Buys[_buy].id) Go("cat-wait");
                    else { Follow(); Nudge(); }
                    break;
                case "cat-put":
                    if (HouseGone()) break;
                    if (m.House.IsUp(Buys[_buy].id) || !m.House.CatalogOpen) Go("put-up");
                    else if (m.House.CatalogDetail != Buys[_buy].id) Go("cat-wait");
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
                        // (level 3's road prize, a chest, isn't shown or claimed: it waits on the Level Road, TUTORIAL_PLAN)
                        if (m.TutorialLevelUp(2, 3, true)) Go("levelup3");
                        else if (Since > 12000) { m.House?.SetLevel(3); Go("lv3"); }
                    }
                    break;
                }
                case "levelup3":
                    if (m != null && !m.LevelUpOpen && !LevelUpScreen.Up && Since > 400) { m.House?.SetLevel(3); Go("lv3"); }
                    break;
                case "lv3": if (tap && Since > 400) Go("end"); break;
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
            var r = MenuScreen.Instance?.House?.TutorialRect(_point);
            if (!r.HasValue) { if (_view.Lit != null) { _view.Light(null); _view.Hand(null, null); _allow = Nothing; } return; }
            var b = Dp(r.Value);
            _view.Light(b); _view.Hand(b.Cx, b.Cy);
            _allow = Only(b.Grow(_pointGrow ? 6 : 3));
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
            if (_buy < 0) { Go("liv-done"); return; }
            if (hs != null && hs.CatalogOpen) CatalogNext();
            else Go(hs != null && hs.DrawerOpen ? "cat-btn" : "drawer");
        }
        // in the Catalog: its tab, its card, its Buy, its Put it up
        void CatalogNext()
        {
            var hs = MenuScreen.Instance?.House;
            if (hs == null || _buy < 0) return;
            var (id, cat, _, _) = Buys[_buy];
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

        TutBox? CardBox()
        {
            var r = MenuScreen.Instance?.ParkCardRect();
            return r.HasValue ? Dp(r.Value) : (TutBox?)null;
        }

        // ---- the profile -------------------------------------------------------------------------------------------------
        double _giftCoins, _giftGems;
        // what the gift shows it gives: all the player will have (the wallet goes up from 0 to it): the gift's 200 coins
        // (a new account has none before it) and the starting gems (an offline or lab run: 200 and 600)
        static (double coins, double gems) GiftAmounts()
        {
            var p = CharactersPageLink.Get()?.Profile;
            if (p == null) return (GiftCoins, GiftGems);
            p.TryGetValue("coins", out var c); p.TryGetValue("gems", out var g);
            double coins = HudValues.Num(c) + (TutorialSteps.GiftPaid(p) ? 0 : GiftCoins);
            return (coins, g == null ? HudValues.StartGems : HudValues.Num(g));
        }

        // the welcome gift's 200 coins, with the step moved on and its mark, in one write (never twice: a replay or a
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
