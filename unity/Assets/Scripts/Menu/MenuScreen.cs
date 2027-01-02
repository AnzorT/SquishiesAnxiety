using System.Collections.Generic;
// The Main Menu screen: a camera that shows the screen in pixels, the menu (MenuView), touches, and a small dev panel
// (frame rate, level and season, sign out). Signed in (App/AppFlow.cs), the HUD shows the player's coins, gems, level
// and XP (SetPlayer) and the house is the player's level's; offline / signed out (the dev menu) it keeps the exported
// numbers and the dev panel's level.
// A game opened from the Game Park comes up under ScreenBones (develop's App.js WhenScreenReady + ScreenBones.js): the
// stand-in is drawn the frame the game is asked for, the game is built the next frame under it, then the stand-in fades
// out over it (160 ms); how long the build took is logged ("[Menu] Squish Stack opened in N ms").
using System;
using System.Collections;
using SquishSquad.Games.Shared;
using SquishSquad.Games.Stack;
using SquishSquad.Ui;
using SquishSquad.Audio;
using UnityEngine;
using IslandLook = SquishSquad.Screens.IslandLook;

namespace SquishSquad.Menu
{
    public sealed class MenuScreen : MonoBehaviour
    {
        public static MenuScreen Instance { get; private set; }

        /// <summary>Fired with the piece's tap name ("play", "shop", "characters", "level", ...).</summary>
        public static event System.Action<string> Tapped;
        /// <summary>The dev panel's "Sign out" (the settings screen that has it in the app isn't ported).</summary>
        public static event System.Action SignOutRequested;

        HudValues _player;   // the signed-in player's numbers (null: the exported ones)
        int _playerLevel;    // their level: the house picture's (1-30)

        /// <summary>The signed-in player's numbers (null: offline, the exported ones). A new level rebuilds the house.</summary>
        public void SetPlayer(HudValues v)
        {
            _player = v;
            ReadLook();
            int lv = v != null ? Mathf.Clamp(v.Level, 1, 30) : 0;
            if (_view == null) { _playerLevel = lv; _creatureKey = MenuKey(ChosenKey()); return; }
            var key = MenuKey(ChosenKey());
            // (not while a page is open over the menu: Rebuild closed it, and Characters' CHOOSE, saved, came back here
            // and sent the player home; the user, 2026-12-12. TickPage calls this again once the page has closed.)
            if ((lv != _playerLevel || key != _creatureKey) && _view.Where == MenuView.Place.Home && _game == null && _page == null) { _playerLevel = lv; _creatureKey = key; RebuildSoon(); return; }
            _view.SetHud(v ?? OfflineHud(), NowMs);
        }

        // Offline (the dev menu, no account): the exported numbers, with the offline wallet's coins (Backend/OfflineWallet.cs:
        // what the games and Squish Time pay, what the Catalog spends), kept on the device
        static HudValues OfflineHud()
        {
            var h = HudValues.Baked;
            h.Coins = SquishSquad.Backend.OfflineWallet.Coins(h.Coins);
            return h;
        }
        const string OfflineCoinsKey = "squish.offline.coins";
        void OfflineChanged() { if (_player == null && _view != null) _view.SetHud(OfflineHud(), NowMs); }

        int ViewLevel => _player != null && _playerLevel > 0 ? _playerLevel : MenuState.Level;

        string _creatureKey = "mittens";   // the creature standing by the house (the player's chosen one)
        static Dictionary<string, string> _keyOfId;

        // the menu shows a creature with its name plate: one without an exported plate is shown as Mittens
        string MenuKey(string key) => _layout?.names != null && System.Array.Exists(_layout.names, n => n.key == key) ? key : "mittens";

        /// <summary>The player's chosen creature's key (profile.lobby.sel → the roster's key; offline the device's own
        /// choice, Mittens before one).</summary>
        static string ChosenKey()
        {
            var p = CharactersPageLink.Get();
            // (offline: this device's own choice, as Characters saves it; Mittens until one's chosen)
            if (p?.Profile == null) { var local = PlayerPrefs.GetString(CharactersPageLink.LocalSelKey, ""); return string.IsNullOrEmpty(local) ? "mittens" : local; }
            if (_keyOfId == null)
            {
                _keyOfId = new Dictionary<string, string>();
                var data = SquishSquad.Backend.Json.Parse(Resources.Load<TextAsset>("Squish/squish").text) as IDictionary<string, object>;
                if (data != null && data["roster"] is IList<object> roster)
                    foreach (var c in roster)
                        if (c is IDictionary<string, object> e && e["key"] is string k) _keyOfId[System.Convert.ToString(e["id"])] = k;
            }
            var id = CharactersPageLink.SelectedId(p.Profile);
            return id != null && _keyOfId.TryGetValue(id, out var key) ? key : "mittens";
        }

        Camera _cam;
        MenuLayout _layout;
        MenuView _view;
        MenuView.PieceView _down;
        int _w, _h;
        float _t0;

        // dev panel
        bool _panel;
        string _toast;
        float _toastUntil, _fps, _fpsTime;
        int _fpsFrames;

        void Awake()
        {
            Instance = this;
            SquishSquad.Ui.AdHook.Hidden = () => !SquishSquad.Screens.Unlocks.Open(SquishSquad.Screens.Unlocks.Ads);
            SquishSquad.Screens.Unlocks.Level = PlayerLevel;   // (what's open everywhere: the games, the house, the Shop)
            // (a release build's OnGUI has only the toast, drawn with GUI.*: no layout pass; 2026-11-29)
            if (!DevTools) useGUILayout = false;
            _cam = CreateCamera(transform);
            _layout = MenuLayout.Load();
            SquishSquad.Backend.OfflineWallet.Start = HudValues.Baked.Coins;
            SquishSquad.Backend.OfflineWallet.Load = () => PlayerPrefs.HasKey(OfflineCoinsKey) ? PlayerPrefs.GetString(OfflineCoinsKey) : null;
            SquishSquad.Backend.OfflineWallet.Store = v => { PlayerPrefs.SetString(OfflineCoinsKey, v); PlayerPrefs.Save(); };
            SquishSquad.Backend.OfflineWallet.Changed += OfflineChanged;
            // the daily challenges' events from anywhere (the house, a bonus video) and their pop-up over every screen
            // (2026-12-15: Screens/Daily/DailyProgress, DailyPopup)
            SquishSquad.App.DailyPopup.Ensure();
            IslandLook.LocalGet = k => PlayerPrefs.GetString(k, "");
            IslandLook.LocalSet = (k, val) => { PlayerPrefs.SetString(k, val); PlayerPrefs.Save(); };
            ReadLook();
            SquishSquad.App.DailyProgress.Install();
            SquishSquad.App.DailyPopup.Fallback = ClaimFromAnywhere;   // (CLAIM! on the day's last banner, from any screen)
            SquishSquad.App.Tutorial.Ensure();   // (the first-run tutorial over every screen: App/Tutorial.cs)
        }

        // the signed-in player's level (offline, no account: everything open)
        static int PlayerLevel()
        {
            if (_lvFrame == Time.frameCount) return _lvNow;   // (pages ask for each card, every frame)
            _lvFrame = Time.frameCount;
            var p = CharactersPageLink.Get()?.Profile;
            return _lvNow = SquishSquad.App.PerfLab.Lv > 0 ? SquishSquad.App.PerfLab.Lv : p == null ? SquishSquad.Screens.Unlocks.Soon - 1 : SquishSquad.Screens.Progression.Level(p);
        }
        static int _lvFrame = -1, _lvNow;

        // ---- what the first-run tutorial reads (App/Tutorial.cs) ------------------------------------------------------
        /// <summary>A step can start: the menu up at home, the intro over, nothing open over it.</summary>
        public bool TutorialCanStart => Ready && _introStarted && !_introRunning && _view != null && !_view.IntroOn && _game == null && _page == null
            && _levelUp == null && _bones == null && !SquishSquad.App.CoverRunner.Blocking && _view.Where == MenuView.Place.Home;
        /// <summary>Where the menu is (home, on the way to the park, the park...).</summary>
        public MenuView.Place Where => _view != null ? _view.Where : MenuView.Place.Home;
        /// <summary>A game or a screen is open over the menu (or being opened).</summary>
        public bool Busy => _game != null || _bones != null || _levelUp != null;
        /// <summary>In the park, the cards in and still (their coming-in transitions done).</summary>
        public bool ParkSettled => _view != null && _view.Where == MenuView.Place.Park && _game == null && _view.Carousel != null && _view.Carousel.Model.Settled(NowMs);
        /// <summary>On the menu at home with nothing over it (on the way in or out of a screen too).</summary>
        public bool AtHome => _view != null && _view.Where == MenuView.Place.Home && _game == null && _page == null && _bones == null;
        /// <summary>The day's start (the spin, the streak) is over.</summary>
        public bool DayStarted => _dailyChecked;
        /// <summary>The highest level whose LEVEL UP has been shown.</summary>
        public int LevelShown
        {
            get
            {
                var p = CharactersPageLink.Get()?.Profile;
                return System.Math.Max(_levelShown, p != null && p.TryGetValue("lvSeen", out var o) && o is System.IConvertible ? (int)System.Convert.ToDouble(o, System.Globalization.CultureInfo.InvariantCulture) : 0);
            }
        }
        /// <summary>A page over the menu (Characters, the Level Road).</summary>
        public bool PageUp => _page != null;
        /// <summary>A screen over the menu a guide has a line for ("design", "invite"), in and still; null: none.</summary>
        public string ScreenUp => _game is SquishSquad.Screens.LookPickerScreen l && l.Settled ? "design" : _game is SquishSquad.Screens.InviteScreen i && i.Settled ? "invite" : null;
        /// <summary>In the park: this game's card slides to the middle.</summary>
        public void ParkGo(string id) { int i = ParkIndex(id); if (i >= 0) _view.Carousel.Model.Go(i, NowMs); }
        public bool ParkAt(string id) { int i = ParkIndex(id); return i >= 0 && _view.Carousel.Model.Cur == i; }
        int ParkIndex(string id)
        {
            var c = _view?.Carousel;
            if (c == null || _view.Where != MenuView.Place.Park) return -1;
            for (int i = 0; i < c.Count; i++) if (c.Game(i).id == id) return i;
            return -1;
        }
        /// <summary>The Daily Spin, asked for by its guide: looked at again as at the day's start.</summary>
        public void SpinNow() => _dailyChecked = false;
        /// <summary>The coin and gem pills' top-left, dp.</summary>
        public (Vector2 coins, Vector2 gems)? PillsDp => _view?.PillsDp;
        /// <summary>The HUD's coins as shown.</summary>
        public (double coins, double gems)? HudNumbers => _view != null ? (_view.Hud.Coins, _view.Hud.Gems) : ((double, double)?)null;
        /// <summary>A HUD button's box (its tap: "play", "shop", "characters", ...), screen px from the top-left.</summary>
        public Rect? TutorialRect(string tap) => _view?.RectOf(tap);
        /// <summary>The tap box of the menu's piece `id` ("pill-gems"), px (the tutorial lights it).</summary>
        public Rect? TutorialPieceRect(string id) => _view?.RectOfPiece(id);
        /// <summary>The park's back button, screen px from the top-left (null: not in the park).</summary>
        public Rect? ParkBackRect()
        {
            if (_view?.Carousel == null || _view.Where != MenuView.Place.Park) return null;
            var (x, y, w, h) = _view.Carousel.Model.BackBounds();
            return new Rect((float)x, (float)y, (float)w, (float)h);
        }
        /// <summary>The park's middle card, screen px from the top-left (null: not in the park).</summary>
        public Rect? ParkCardRect()
        {
            if (_view?.Carousel == null || _view.Where != MenuView.Place.Park) return null;
            var (x, y, w, h) = _view.Carousel.Model.CardBounds();
            return new Rect((float)x, (float)y, (float)w, (float)h);
        }

        // ---- the first time (2026-11-30): made over some frames behind what was up (the splash, the start: AppFlow keeps it till
        // Ready): its pictures decoded off the main thread, the rig's scripts waited for, its creature mounted, its numbers drawn a
        // few a frame. It was two frames of ~0.45 s of the A15 each, the splash standing still.
        IEnumerator<bool> _opening;
        /// <summary>It's up (what was before it may go).</summary>
        public bool Ready => _view != null && _opening == null;
        void Start()
        {
            if (!SquishSquad.App.PerfLab.StagedOpen) { Rebuild(); return; }
            _cam.enabled = false;
            _opening = Opening();
        }
        IEnumerator<bool> Opening()
        {
            float t0 = Time.unscaledTime;
            int level = -1; string season = null, key = null, look = null;
            SquishSquad.Creatures.IRigFrames rig = null; bool mounted = false;
            while (Time.unscaledTime - t0 < 10)
            {
                yield return true;
                // (the pictures of the weather, the level: again when they change meanwhile; the weather's own doc waited for a little)
                bool went = false, left = true;
                if (season != null && (MenuState.Season != season || ViewLevel != level || IslandLook.Current != look)) { MenuView.DropAhead(); season = null; }
                if (season == null && (!Weather.Loading || Time.unscaledTime - t0 > 1.5f))
                {
                    season = MenuState.Season; level = ViewLevel; look = IslandLook.Current;
                    MenuView.AheadFor(_layout, season, level, !_introStarted);
                    went = true;
                }
                if (season != null) went = MenuView.TakeAhead(out left) || went;
                if (season != null && !MenuView.HouseReady(_layout, look, season, level, Screen.width, Screen.height)) left = true;   // (their house design, drawn or read back)
                // the creature, once the rig's scripts have run
                bool up = mounted;
                if (key == null && !SquishSquad.Creatures.NativeRig.Booting)
                {
                    key = MenuKey(ChosenKey());
                    if (SquishSquad.Creatures.NativeRig.Ready()) SquishSquad.Creatures.NativeRig.CreateLater(key, r => { rig = r; mounted = true; });
                    else mounted = true;   // (no rig here: its still)
                }
                if (season != null && !went && !left && up) break;
            }
            PieceStage stage = null;
            _stageMade = root => stage = new PieceStage(root);
            // (the player's creature as it is now: their profile may have come meanwhile)
            if (MenuKey(ChosenKey()) != key) { (rig as System.IDisposable)?.Dispose(); rig = null; }
            Rebuild(rig);
            _stageMade = null;
            _view.SetActive(false);
            yield return true;
            while (stage != null && !stage.Step()) yield return true;
            stage?.Close();
            _view.SetActive(true);
            _cam.enabled = true;
            _t0 = Time.unscaledTime;
            _view.Tick(0f);
            // (the intro starts with this frame: what it didn't take isn't wanted)
            StartIntro();
            MenuView.DropAhead();
        }
        System.Action<Transform> _stageMade;

        void OnDestroy()
        {
            ClosePage();   // (the Characters page / Level Pass, if open)
            CloseLevelUp();
            if (_musicAway) { _musicAway = false; SquishSquad.Audio.Music.Away(false); }   // (the next menu starts with it back)
            _view?.Dispose();
            SquishSquad.Backend.OfflineWallet.Changed -= OfflineChanged;
            if (Instance == this) Instance = null;
        }

        public static Camera CreateCamera(Transform parent)
        {
            var go = new GameObject("MenuCamera");
            go.transform.SetParent(parent, false);
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.nearClipPlane = -10f;
            cam.farClipPlane = 10f;
            cam.allowMSAA = false;
            cam.allowHDR = false;
            FitCamera(cam, Screen.width, Screen.height);
            return cam;
        }

        // one world unit = one screen pixel; world (0, 0) is the screen's top-left, y down the screen is -y
        public static void FitCamera(Camera cam, float w, float h)
        {
            cam.orthographicSize = h / 2f;
            cam.transform.localPosition = new Vector3(w / 2f, -h / 2f, -5f);
        }

        void Rebuild() => Rebuild(null);

        // (2026-12-29) a menu whose house design isn't drawn yet for its level or weather waits for it, the one up standing as
        // it is meanwhile (StepLook): the drawing in one go would be a stall
        bool _rebuildDue;
        void RebuildSoon()
        {
            if (!MenuView.HouseReady(_layout, IslandLook.Current, MenuState.Season, ViewLevel, _w, _h)) { _rebuildDue = true; return; }
            Rebuild();
        }

        // ---- HOUSE DESIGN (2026-12-29: Screens/Common/IslandLook; the orb under the gear) ------------------------------------
        string _lookDue;                 // a design just got and not shown yet
        SquishSquad.Screens.UnlockScreen _lookUnlock;

        void ReadLook()
        {
            // (signed in, the profile on its way: not this device's offline choice meanwhile)
            var p = CharactersPageLink.Get();
            if (p?.Profile == null && CharactersPageLink.Coming) return;
            SquishSquad.Screens.ScreenViewHost.EnsureLoaders();
            IslandLook.Refresh(p?.Profile);
            _lookDue = IslandLook.Due(p?.Profile);
        }
        static System.Action<string> SaveLook(bool shown)
        {
            var p = CharactersPageLink.Get();
            if (p?.Fb == null || string.IsNullOrEmpty(p.Uid)) return null;
            var fb = p.Fb; var uid = p.Uid;
            if (shown) return id => _ = fb.Data.MarkIslandLook(uid, id);
            return id => _ = fb.Data.SetIslandLook(uid, id);
        }

        // each frame at home: the house changes to the design chosen as soon as that's drawn (also under HOUSE DESIGN)
        void StepLook()
        {
            if (_view == null || _view.IntroOn || _view.Where != MenuView.Place.Home) return;
            if (_rebuildDue)
            {
                if (!MenuView.HouseReady(_layout, IslandLook.Current, MenuState.Season, ViewLevel, _w, _h) || _game != null || _page != null || _levelUp != null || _lookUnlock != null) return;
                _rebuildDue = false;
                Rebuild();
                return;
            }
            if (_view.Look != IslandLook.Current) _view.StepLook(IslandLook.Current);
        }

        void OpenDesigns()
        {
            BeforeGame();
            _view.Shown = true;   // (still up, standing still, under its dim: the house changes behind it)
            var p = CharactersPageLink.Get();
            var s = SquishSquad.Screens.LookPickerScreen.Create(transform, p?.Profile);
            s.Painted = () => _view.Look == IslandLook.Current && !_rebuildDue;
            s.OnPick = id => IslandLook.Pick(id, SaveLook(false));
            s.OnTry = DevTools ? id => { CloseScreen(s); OpenLookUnlock(id); } : (System.Action<string>)null;   // (developers: a locked one's unlock played)
            s.OnExit = () => CloseScreen(s);
            _game = s;
        }

        // "NEW DESIGN UNLOCKED!" (the reveal every unlock plays: Screens/Unlock) the first time the menu stands alone after the
        // group's last character came; USE IT puts it on, LATER sends it into its orb
        void CheckLook()
        {
            if (_lookDue == null || !_dailyChecked || _introRunning || _game != null || _page != null || _bones != null || _levelUp != null || _houseOpening || _lookUnlock != null) return;
            if (_view == null || _view.IntroOn || _view.Where != MenuView.Place.Home || SquishSquad.App.Tutorial.Holding || SquishSquad.App.CoverRunner.Blocking || SquishSquad.Screens.AchievementUnlockHost.Showing || SquishSquad.App.DailyPopup.Playing) return;
            var id = _lookDue; _lookDue = null;
            OpenLookUnlock(id);
        }

        void OpenLookUnlock(string id)
        {
            UiPiece.PxPerDp = _h / _layout.reference.dp[1];   // (as BeforeGame sets it)
            if (_down != null) { _down.SetPressed(false, UiPiece.PxPerDp); _down = null; }
            if (_view.CreatureHeld) _view.CreatureUp();
            IslandLook.MarkShown(id, SaveLook(true));
            var orb = _view.RectOfPiece("orb-design");
            var s = SquishSquad.Screens.UnlockScreen.Create(transform, orb.HasValue ? SquishSquad.Screens.LookUnlock.Info(id, orb.Value.center.x / UiPiece.PxPerDp, orb.Value.center.y / UiPiece.PxPerDp) : SquishSquad.Screens.LookUnlock.Info(id));
            s.OnDone = use =>
            {
                _lookUnlock = null;
                s.Remove();
                if (use) IslandLook.Pick(id, SaveLook(false));
                ReadLook();   // (another group finished too: its own turn)
            };
            _lookUnlock = s;
        }

        void Rebuild(SquishSquad.Creatures.IRigFrames rig)
        {
            ClosePage();   // (the Characters page / Level Pass, if open)
            if (_view != null && _view.IntroOn) IntroEnded();   // (the screen turned mid-intro: it ends there)
            _view?.Dispose();
            _w = Screen.width; _h = Screen.height;
            FitCamera(_cam, _w, _h);
            _creatureKey = MenuKey(ChosenKey());
            MenuView.OnRoot = _stageMade;
            _view = new MenuView(_layout, transform, _w, _h, ViewLevel, MenuState.Season, _creatureKey, rig: rig);
            MenuView.OnRoot = null;
            _t0 = Time.unscaledTime;
            _view.SetHud(_player ?? OfflineHud(), 0f);
            _view.Tick(0f);
        }

        // a game open over the menu, started from its card in the Game Park (all four puzzle games; Squish Time isn't ported yet)
        MonoBehaviour _game;

        void BeforeGame()
        {
            UiPiece.PxPerDp = _h / _layout.reference.dp[1];
            _view.Shown = false;
        }

        // back from a game: the app opens the menu straight into the park, the carousel shown at once
        void AfterGame()
        {
            _game = null;
            _view.Shown = true;
            if (_view.Where == MenuView.Place.Park) _view.ShowGames(NowMs, true);
        }

        // The games read the player's progress from their own profile. Signed in: a copy of the account's profile, so the
        // maps show its real levels and stars, and what they win is saved to the account where the app saves it
        // (Games/Shared/AccountSaves.cs; the copy keeps the new values at once, the menu's profile feed after the write).
        // Offline: the levels kept on the device, and what they win stays in memory.
        void SeedGameProfiles()
        {
            SeedGameSaves();
            // (2026-12-14) the results' ×2 (Ui/Cards/AdRowItem): the round's coins once more, into the wallet the game paid
            // them to (signed in: the account, by increments, and on the games' and the menu's copies of the profile until
            // its feed brings them back; offline: the offline wallet); free with Remove Ads
            SquishSquad.Ui.Cards.AdOffer.Pay = n =>
            {
                if (n <= 0) return;
                if (!SquishSquad.Backend.GameSaves.SignedIn) { SquishSquad.Backend.OfflineWallet.Paid(n); return; }
                _ = SquishSquad.Backend.GameSaves.AddCoins(n);
                foreach (var p in new[] { SquishSquad.Games.Stack.StackGame.Profile, SquishSquad.Games.Sort.SortGame.Profile, SquishSquad.Games.Hop.HopGame.Profile, SquishSquad.Games.Squishdoku.SdLevel.Profile, CharactersPageLink.Get()?.Profile })
                    SquishSquad.Games.Shared.AccountSaves.Bump(p, n);
            };
            SquishSquad.Ui.Cards.AdOffer.AdsFree = () => SquishSquad.Ui.AdHook.AdsFree(CharactersPageLink.Get()?.Profile);
            SquishSquad.Ui.Cards.AdOffer.Ready = () => SquishSquad.Ui.AdHook.Ready();
            SquishSquad.Ui.Cards.AdOffer.Show = earned => SquishSquad.Ui.AdHook.Show(earned);
        }

        void SeedGameSaves()
        {
            var player = CharactersPageLink.Get();
            if (player?.Profile != null && player.Fb != null && !string.IsNullOrEmpty(player.Uid))
            {
                SquishSquad.Games.Stack.StackGame.Profile = DeepCopy(player.Profile);
                SquishSquad.Games.Sort.SortGame.Profile = DeepCopy(player.Profile);
                SquishSquad.Games.Hop.HopGame.Profile = DeepCopy(player.Profile);
                SquishSquad.Games.Squishdoku.SdLevel.Profile = DeepCopy(player.Profile);
                SquishSquad.Games.Shared.AccountSaves.Use(player.Uid, player.Fb.Data);
                return;
            }
            SquishSquad.Games.Shared.AccountSaves.Use(null, null);
            SetLv(SquishSquad.Games.Stack.StackGame.Profile, "stack", MenuState.StackLevel);
            SetLv(SquishSquad.Games.Hop.HopGame.Profile, "hop", MenuState.HopLevel);
        }

        static void SetLv(IDictionary<string, object> p, string game, int lv)
        {
            if (!(p.TryGetValue(game, out var r) && r is IDictionary<string, object> rec)) { rec = new Dictionary<string, object>(); p[game] = rec; }
            if (!rec.TryGetValue("lv", out var have) || System.Convert.ToDouble(have) < lv) rec["lv"] = (double)lv;
        }

        static IDictionary<string, object> DeepCopy(IDictionary<string, object> m)
        {
            var c = new Dictionary<string, object>();
            foreach (var kv in m) c[kv.Key] = Copy(kv.Value);
            return c;
        }

        static object Copy(object v)
        {
            if (v is IDictionary<string, object> d) return DeepCopy(d);
            if (v is IList<object> l) { var c = new List<object>(l.Count); foreach (var x in l) c.Add(Copy(x)); return c; }
            return v;
        }

        // ---- the app's screens over the menu (Screens/): the trophy, the gear, and once a day the spin then the streak ----
        static IDictionary<string, object> ProfileOrEmpty(CharactersPageLink.Player p) => p?.Profile ?? new Dictionary<string, object>();

        /// <summary>(PerfLab only: Screens/Chests GemJarLab) the menu idle, its daily screens done.</summary>
        public bool LabIdle => Ready && _dailyChecked && _game == null;

        /// <summary>(PerfLab only) a screen made by `create` under the menu, opened over it as the others are; its OnExit
        /// closes it.</summary>
        public void OpenLab(System.Func<Transform, SquishSquad.Screens.ScreenViewHost> create)
        {
            BeforeGame();
            var s = create(transform);
            s.OnExit = () => CloseScreen(s);
            _game = s;
        }

        // (these screens don't remove themselves when they close, as the games do)
        void CloseScreen(MonoBehaviour s)
        {
            if (s != null) Destroy(s.gameObject);
            if (_game == s) AfterGame();
        }

        void OpenAchievements()
        {
            BeforeGame();
            var p = CharactersPageLink.Get();
            var s = SquishSquad.Screens.AchievementsScreen.Create(transform, ProfileOrEmpty(p));
            s.OnExit = () => CloseScreen(s);
            _game = s;
        }

        // the daily challenges' orb (the user, 2026-12-12: "just like the achievements, add an icon for daily challenges"):
        // the daily sheet, opened as the trophy opens its screen; its crib link walks to the house as MY HOUSE does
        void OpenDaily()
        {
            BeforeGame();
            var p = CharactersPageLink.Get();
            SquishSquad.App.Tutorial.Opened("daily");
            var s = SquishSquad.Screens.DailySheetScreen.Create(transform, ProfileOrEmpty(p), p?.Fb, p?.Uid);
            s.OnExit = () => CloseScreen(s);
            s.OnToast = t => ShowToast(t);
            s.OnOpenCrib = () => { CloseScreen(s); if (!_view.GoHome(NowMs, ShowHouse, StartHouseLoad)) OpenHouse(); };
            _game = s;
        }

        void OpenShop(string tab)
        {
            BeforeGame();
            var p = CharactersPageLink.Get();
            var s = SquishSquad.Screens.ShopScreen.Create(transform, ProfileOrEmpty(p), p?.Fb, p?.Uid, tab);
            s.OnExit = () => CloseScreen(s);
            s.ConnectBilling();
            _game = s;
        }

        // MY HOUSE: the Squad House (House/View/HouseScreen.cs) with the player's save (users/{uid}/crib/house6, the
        // same document the app's WebView house uses; offline: kept on the device), their level, their creatures and their
        // coins (what the Catalog spends goes to the account as the app's bridge sends it: cribCoins with the difference)
        bool _houseOpening;
        // (the house's save, loaded while "Heading home" shows: MenuView.Heading.cs; ShowHouse builds the house from it)
        string _houseJson; bool _houseLoaded, _showWhenLoaded;
        /// <summary>(2026-12-19) The account's house couldn't be read: the house that opens is a new one, and it isn't saved
        /// over the player's real one (MakeHouse's OnSave asks again first).</summary>
        bool _houseReadFailed;
        async System.Threading.Tasks.Task LoadHouse()
        {
            if (_houseOpening) return;
            _houseOpening = true; _houseLoaded = false;
            // (2026-12-19: signed in, the profile still on its way, a new account's first moments: waited for, at most 10 s,
            // so the house isn't this device's offline one with the offline demo's squad)
            float until = Time.unscaledTime + 10f;
            while (CharactersPageLink.Get() == null && CharactersPageLink.Coming && Time.unscaledTime < until)
                await System.Threading.Tasks.Task.Delay(100);
            if (this == null) return;
            var p = CharactersPageLink.Get();
            string json = null;
            bool failed = false;
            try
            {
                if (p?.Fb != null && p.Uid != null)
                {
                    // (the account's: a failed read is tried twice more before the house opens without it)
                    var r = await p.Fb.Data.ReadHouse(p.Uid);
                    for (int i = 0; !r.ok && i < 2 && this != null; i++) { await System.Threading.Tasks.Task.Delay(700); r = await p.Fb.Data.ReadHouse(p.Uid); }
                    json = r.json; failed = !r.ok;
                }
                else if (!CharactersPageLink.Coming) json = PlayerPrefs.GetString(HouseKey, null);   // (offline: this device's)
                else failed = true;   // (signed in, no profile after 10 s: nothing read, nothing written over)
            }
            catch (System.Exception) { json = null; failed = true; }
            _houseOpening = false;
            _houseJson = json; _houseLoaded = true; _houseReadFailed = failed;
            if (this == null) return;
            // (2026-11-30: "Heading home" is up: the house is built behind it, then the flight in may start. Before, it was
            // built after the flight, in one frame)
            if (_tripLoad && SquishSquad.App.PerfLab.StagedOpen && _game == null)
            {
                _tripLoad = false;
                _houseBehind = MakeHouse(true);
                _houseBehind.Prepared = () => { if (_view != null) _view.HomeLoaded(); if (_showWhenLoaded) { _showWhenLoaded = false; ShowHouse(); } };
                return;
            }
            _tripLoad = false;
            if (_view != null) _view.HomeLoaded();
            if (_showWhenLoaded) { _showWhenLoaded = false; ShowHouse(); }
        }
        bool _tripLoad; SquishSquad.House.View.HouseScreen _houseBehind;
        void StartHouseLoad() { if (_houseBehind != null) { _view.HomeLoaded(); return; } _tripLoad = true; _ = LoadHouse(); }
        // without the trip (the view couldn't walk): load, then open
        async void OpenHouse()
        {
            if (_houseOpening || _game != null) return;
            await LoadHouse();
            ShowHouse();
        }
        void ShowHouse()
        {
            if (_game != null || this == null) return;
            if (_houseBehind != null)
            {
                var b = _houseBehind; _houseBehind = null;
                BeforeGame();
                b.Reveal();
                _game = b;
                return;
            }
            if (!_houseLoaded) { if (_houseOpening) _showWhenLoaded = true; else OpenHouse(); return; }
            BeforeGame();
            _game = MakeHouse(false);
        }
        SquishSquad.House.View.HouseScreen MakeHouse(bool behind)
        {
            var p = CharactersPageLink.Get();
            string json = _houseJson; _houseLoaded = false; _houseJson = null;
            var prof = ProfileOrEmpty(p);
            int lv = prof.TryGetValue("level", out var lvO) ? System.Convert.ToInt32(lvO) : System.Math.Max(1, _playerLevel);
            bool online = p?.Fb != null && p.Uid != null;
            double coins = prof.TryGetValue("coins", out var cO) ? System.Convert.ToDouble(cO) : 0;
            var roster = LevelPassPage.Roster;
            var squad = roster != null ? CharactersPageLink.Squad(roster.roster, roster.demo, p) : (null, null);
            // (2026-12-19, the user: a new player's house had "characters that I did not own and characters that are not
            // supposed to be in the game": the player's own only (HouseSave.OwnedOnly), the one in use first (the tutorial's
            // squishy), the others only when their group is out, config/roster)
            var owned = new List<string>();
            if (squad.Item2 != null) owned.Add(squad.Item2);
            if (squad.Item1 != null) foreach (var k in squad.Item1) if (!owned.Contains(k) && SquishSquad.Screens.RosterConfig.KeyOut(k)) owned.Add(k);
            UiPiece.PxPerDp = _h / _layout.reference.dp[1];   // (as BeforeGame sets it)
            var s = SquishSquad.House.View.HouseScreen.Create(transform, json, lv, owned, string.IsNullOrEmpty(SquishSquad.App.PerfLab.HouseRoom) ? "living" : SquishSquad.App.PerfLab.HouseRoom);
            s.Behind = behind;
            s.PlayerKey = squad.Item2;   // (the yard games are played by the menu's creature)
            // (the games read the owned squad when they open: the house may be made before the profile arrives)
            s.OwnedNow = () => { var r = LevelPassPage.Roster; return r != null ? CharactersPageLink.Squad(r.roster, r.demo, CharactersPageLink.Get()).owned : null; };
            // (offline, the dev menu: the offline wallet's coins; before, 0, so every BUY in the Catalog was refused)
            // (signed in: the profile's coins as they are now: the feed may bring new ones while the house is open)
            double Live() { var q = CharactersPageLink.Get()?.Profile; return q != null && q.TryGetValue("coins", out var v) && v != null ? System.Convert.ToDouble(v) : coins; }
            bool bought = false;   // (coins spent: the house with what they bought is saved at once)
            s.Coins = () => online ? Live() : SquishSquad.Backend.OfflineWallet.Coins(SquishSquad.Backend.OfflineWallet.Start);
            s.Spend = n =>
            {
                if (!online) return SquishSquad.Backend.OfflineWallet.Spend(n, SquishSquad.Backend.OfflineWallet.Start);
                coins = Live();
                if (coins < n) return false;
                coins -= n;
                bought = true;
                if (p?.Fb != null && p.Uid != null) _ = p.Fb.Data.CribCoins(p.Uid, -n);   // (gameData.js gameCoins: the difference, as the bridge sends it)
                if (p?.Profile != null) p.Profile["coins"] = coins;
                return true;
            };
            // (2026-12-01) coins won in the house's games (Shh! Sleepover's Blitz): into the same wallet the Catalog spends from
            s.Earn = n =>
            {
                if (n <= 0) return;
                if (!online) { SquishSquad.Backend.OfflineWallet.Add(n, SquishSquad.Backend.OfflineWallet.Start); return; }
                coins = Live() + n;
                if (p?.Fb != null && p.Uid != null) _ = p.Fb.Data.CribCoins(p.Uid, n);
                if (p?.Profile != null) p.Profile["coins"] = coins;
            };
            // (2026-12-11) XP won in the house's games (Dance Machine): the player's level, written as the park games' wins
            // write it (pxp up, the new level if it rose: the LEVEL UP card then comes up over the screen that's up)
            s.EarnXp = xp =>
            {
                var q = CharactersPageLink.Get(); var prof = q?.Profile;
                if (xp <= 0 || prof == null) return;
                var gain = SquishSquad.Games.Hop.PlayerXp.AddXp(prof, xp);
                double? after = gain.LevelUps.Count > 0 ? gain.After.Level : (double?)null;
                if (q.Fb != null && !string.IsNullOrEmpty(q.Uid)) q.Fb.Data.Later(q.Uid, q.Fb.Data.XpFields(prof, gain.Xp, after));
                prof["pxp"] = SquishSquad.Games.Hop.PlayerXp.PxpOf(prof) + gain.Xp;
                if (after.HasValue) prof["level"] = after.Value;
            };
            string last = json;
            bool unread = _houseReadFailed;   // (the account's house wasn't read: not written over till it's known there's none)
            bool asking = false, keptTheirs = false;
            // (2027-01-01: the account's copy once a minute, not every 5 s, as Firestore bills every write; at once when
            // something was bought, on leaving and when the app goes to the background. A new house: at once)
            const float SaveEvery = 60;
            float sentAt = string.IsNullOrEmpty(json) ? -SaveEvery : Time.unscaledTime;
            s.OnSave = data =>
            {
                if (data == last) return;
                // (the account it was read from; opened while the profile was on its way: the account signed in now)
                var q = p ?? CharactersPageLink.Get();
                if (q?.Fb == null || q.Uid == null)
                {
                    if (CharactersPageLink.Coming) return;   // (signed in, no profile yet: nowhere to write)
                    last = data; PlayerPrefs.SetString(HouseKey, data); return;
                }
                if (keptTheirs) return;
                if (unread)
                {
                    // the account asked again: no house there, this one is saved; one there (not shown: its read failed), kept
                    if (asking) return;
                    asking = true;
                    _ = AskThenSave(q, data);
                    return;
                }
                if (!bought && !s.SavingNow && Time.unscaledTime - sentAt < SaveEvery) return;   // (the next save asks again)
                last = data; bought = false; sentAt = Time.unscaledTime;
                _ = q.Fb.Data.SaveHouse(q.Uid, data);
            };
            async System.Threading.Tasks.Task AskThenSave(CharactersPageLink.Player q, string data)
            {
                var r = await q.Fb.Data.ReadHouse(q.Uid);
                asking = false;
                if (!r.ok) return;   // (still unread: the next save asks again)
                if (r.json != null) { keptTheirs = true; Debug.LogWarning("[House] the account's house couldn't be read when this one opened: not saved over it"); return; }
                unread = false; last = data; sentAt = Time.unscaledTime;
                _ = q.Fb.Data.SaveHouse(q.Uid, data);
            }
            s.OnExit = () =>
            {
                AfterGame(); _view.BackFromHouse(NowMs);   // (out of the door and down the path)
                SquishSquad.App.Reminders.HouseLeft();   // (2026-12-08: may the squad's needs be reminded of? Android 13+, asked once ever)
            };
            return s;
        }
        const string HouseKey = "squish.house6";

        void OpenSettings()
        {
            BeforeGame();
            var p = CharactersPageLink.Get();
            var s = SquishSquad.Screens.SettingsScreen.Create(transform, ProfileOrEmpty(p), p?.Fb, p?.Uid);
            s.OnLogout = () => { CloseScreen(s); SignOutRequested?.Invoke(); };
            s.OnExit = () => CloseScreen(s);
            _game = s;
        }

        // Invite friends (2026-12-31): the gift orb under the gear
        void OpenInvite()
        {
            BeforeGame();
            var p = CharactersPageLink.Get();
            var s = SquishSquad.Screens.InviteScreen.Create(transform, ProfileOrEmpty(p), p?.Fb);
            s.OnExit = () => CloseScreen(s);
            _game = s;
        }

        // App.js: the daily spin (stage 'wheel') when it's due, then the streak's intro (stage 'streak'), then the menu;
        // the streak's DAILY CHALLENGES opens the daily sheet. Checked once, when the signed-in player's profile is in.
        bool _dailyChecked;

        // The game intro (webgame/app/intro.js, App.js introPending): the first time the menu shows in a launch, before
        // the daily spin, the streak and the level-up card; the music waits for its lights' chimes to ring out (Music.Held, MenuView.MusicAt),
        // then fades in gradually (Music.ReleaseForIntro).
        static bool _introStarted;
        bool _introRunning;

        void StartIntro()
        {
            if (_introStarted || _view == null || _game != null || _page != null || _view.Where != MenuView.Place.Home) return;
            _introStarted = true;
            _introRunning = true;
            _view.StartIntro(NowMs, MenuState.Season, SquishSquad.Audio.Music.ReleaseForIntro, IntroEnded);
        }

        void IntroEnded()
        {
            _introRunning = false;
            SquishSquad.Audio.Music.Release();
        }

        void CheckDaily()
        {
            if (!_introStarted || _introRunning) return;
            if (SquishSquad.App.Tutorial.Holding) return;   // (the tutorial first: the spin and the streak after it)
            if (_dailyChecked || _game != null || _page != null || _view == null || _view.Where != MenuView.Place.Home) return;
            var p = CharactersPageLink.Get();
            if (p?.Profile == null) return;
            _dailyChecked = true;
            if (!SquishSquad.App.PerfLab.Daily && SquishSquad.App.PerfLab.Spin < 0) { Debug.Log("[Daily] held back: no spin, no streak (daily=0)"); return; }
            var now = System.DateTime.Now;
            bool measuring = SquishSquad.App.PerfLab.Spin >= 0;   // (PerfLab spin=N: the wheel offline, every start)
            if (measuring || SquishSquad.Screens.ScreenWrites.SpinDue(p.Profile, now))
            {
                BeforeGame();
                SquishSquad.App.Tutorial.Opened("spin");
                var s = SquishSquad.Screens.SpinScreen.Create(transform, p.Profile, measuring ? null : p.Fb);
                s.OnExit = () => { CloseScreen(s); StreakIntro(p); };
                _game = s;
            }
            else StreakIntro(p);
        }

        void StreakIntro(CharactersPageLink.Player p)
        {
            if (p?.Profile == null || !SquishSquad.Screens.ScreenWrites.StreakIntroDue(p.Profile, System.DateTime.Now)) return;
            BeforeGame();
            var s = SquishSquad.Screens.StreakScreen.Create(transform, p.Profile, true, p.Fb, p.Uid);
            s.OnExit = () => CloseScreen(s);
            s.OnOpenDaily = () =>
            {
                CloseScreen(s);
                OpenDailySheet(p);
            };
            _game = s;
        }

        // The ad permission popup (2026-12-28; App/Ads.cs, only where the law asks for it): on the menu standing alone, after
        // the tutorial, the day's spin and the streak.
        void OfferAdPermission()
        {
            var idle = SquishSquad.Ui.AdHook.MenuIdle;
            if (idle == null || _lookDue != null || _lookUnlock != null || !_dailyChecked || _introRunning || _game != null || _page != null || _bones != null || _levelUp != null || _houseOpening) return;
            if (_view == null || _view.Where != MenuView.Place.Home || SquishSquad.App.Tutorial.Holding || SquishSquad.App.CoverRunner.Blocking) return;
            idle();
        }

        // What the player's friend brings (2027-01-01; App/FriendCards): the birthday present, a guest's reminder to save the
        // squad. Looked for twice a minute on the menu standing alone; and a guest's squad kept quietly, once a launch.
        float _friendLook;
        void OfferFriendCard()
        {
            if (Time.unscaledTime < _friendLook) return;
            if (_lookDue != null || _lookUnlock != null || !_dailyChecked || _introRunning || _game != null || _page != null || _bones != null || _levelUp != null || _houseOpening) return;
            if (_view == null || _view.Where != MenuView.Place.Home || SquishSquad.App.Tutorial.Holding || SquishSquad.App.CoverRunner.Blocking) return;
            _friendLook = Time.unscaledTime + 30;
            var p = CharactersPageLink.Get();
            if (p?.Profile == null) return;
            SquishSquad.App.FriendCards.QuietSave(p.Fb);
            var page = SquishSquad.App.FriendCards.Due(p.Profile, p.Fb);
            if (page == null) return;
            BeforeGame();
            var s = SquishSquad.Screens.FriendCardScreen.Create(transform, ChosenKey(), page);
            s.OnExit = () => CloseScreen(s);
            _game = s;
        }

        // The Daily Challenges sheet, over the menu (drawn on under its dim: the sheet covers only part of it). OPEN CRIB
        // takes the player into the house.
        void OpenDailySheet(CharactersPageLink.Player p)
        {
            BeforeGame();
            _view.Shown = true;
            var d = SquishSquad.Screens.DailySheetScreen.Create(transform, p.Profile, p.Fb, p.Uid);
            d.OnExit = () => CloseScreen(d);
            d.OnOpenCrib = () => { CloseScreen(d); if (!_view.GoHome(NowMs, ShowHouse, StartHouseLoad)) OpenHouse(); };   // (as the HOME tab)
            _game = d;
        }

        // The "All Challenges Done!" pop-up (Squish Time) sent the player here to claim (2026-12-15): Daily Challenges,
        // once, as soon as the menu is up with nothing over it.
        void OpenDailyIfAsked()
        {
            if (!SquishSquad.Screens.DailyNotice.ClaimAsked) return;
            if (_introRunning || _game != null || _page != null || _bones != null || _levelUp != null || _lookUnlock != null || _view == null || _houseOpening) return;
            var p = CharactersPageLink.Get();
            if (p?.Profile == null) return;
            SquishSquad.Screens.DailyNotice.ClaimAsked = false;
            OpenDailySheet(p);
        }

        // CLAIM! on the "All Challenges Done!" banner from any screen (2026-12-15, the user: "show the claim button on every
        // screen"; Squish Time and the house leave their own way: DailyPopup.Claim): the screen up is left as its own
        // back / X leaves it (its OnExit; a game's hub after it), a frame at a time, till the menu is up with nothing over
        // it, and OpenDailyIfAsked opens Daily Challenges. Given up after 6 s (an exit that never comes back).
        float _claimUntil = -1;
        MonoBehaviour _claimLeft;

        void ClaimFromAnywhere()
        {
            SquishSquad.Screens.DailyNotice.ClaimAsked = true;
            _claimUntil = Time.unscaledTime + 6f;
            _claimLeft = null;
            StepClaim();
        }

        void StepClaim()
        {
            if (_claimUntil < 0) return;
            if (Time.unscaledTime > _claimUntil || _game is SquishSquad.Screens.DailySheetScreen) { _claimUntil = -1; return; }
            if (_page != null) ClosePage();
            if (_game == null) { _claimUntil = -1; return; }   // (on the menu: OpenDailyIfAsked does the rest)
            if (_game == _claimLeft) return;                     // (its way out under way)
            _claimLeft = _game;
            if (!ExitOf(_game)) _claimUntil = -1;
        }

        /// <summary>Leaves a screen the menu opened: its OnExit (an Action field or property, set by the menu when it
        /// opened it), and the screen itself if it's still there (the games remove themselves before they call it: their
        /// OnExit only tells the menu). False when it has none.</summary>
        bool ExitOf(MonoBehaviour s)
        {
            var t = s.GetType();
            object v = t.GetField("OnExit")?.GetValue(s) ?? t.GetProperty("OnExit")?.GetValue(s);
            if (!(v is System.Action exit)) return false;
            exit();
            if (s != null && _game != s) Destroy(s.gameObject);   // (a second Destroy of one already going is harmless)
            return true;
        }

        // ---- the LEVEL UP screen (Screens/LevelUp, App.js's level-up card) --------------------------------------------------
        // Over any screen (the user, 2026-12-08: "the level up can be done from any screen"), once the intro, the day's spin
        // and streak are done: when the player's level is past the one they last saw (profile.lvSeen; from level 2 on since
        // 2027-01-02: it's earned by playing, no longer given in the tutorial), the new level's crest and what the levels between brought; COLLECT pays (the coins
        // and gems fly in, the chests open) and then the screen that was up is back as it was. lvSeen is written as it
        // comes up (markLevelSeen). The screen under it is paused (switched off: no touches, no back, drawn as it was); the
        // menu under it keeps ticking and leaves it the touches.
        SquishSquad.Screens.LevelUpScreen _levelUp;
        MonoBehaviour _levelUnder;       // the screen it came over, switched off meanwhile (null: the menu)
        static int _levelShown;          // the highest level shown this launch (the profile's lvSeen comes back a moment later)
        static bool _perfLevelUpShown;   // PerfLab levelup=N: once a launch
        /// <summary>(2026-12-17) Developer mode set the level (testWallet: lvSeen at it): the LEVEL UP card waits for the next
        /// level past it, also after a lower level (before, the highest shown this launch held it back till then).</summary>
        public static void DevLevelSet(int level) => _levelShown = level;
        /// <summary>(2026-12-19) Another player signed in (App/AppFlow): the levels shown this launch were the last
        /// player's; this one's lvSeen decides (a level-10 player signing out held a new player's LEVEL UPs back to 11).</summary>
        public static void NewPlayer() { _levelShown = 0; SquishSquad.App.Tutorial.NewPlayer(); IslandLook.NewPlayer(); }

        /// <summary>Whether it can come up now: not over the intro, the start of the day (spin, streak), a game being built
        /// under its stand-in, a screen's closing cover, or the menu on its way somewhere (it waits for those).</summary>
        bool LevelUpCanShow()
        {
            if (_levelUp != null || _lookUnlock != null || _opening != null || !_introStarted || _introRunning || SquishSquad.App.Tutorial.Holding) return false;
            if (_bones != null || SquishSquad.App.CoverRunner.Blocking || _view == null || _view.IntroOn) return false;
            if (_game == null) return _view.Where == MenuView.Place.Home || _view.Where == MenuView.Place.Park;
            return !(_game is SquishSquad.Screens.SpinScreen || _game is SquishSquad.Screens.StreakScreen || _game is SquishSquad.Screens.DailySheetScreen);
        }

        void CheckLevelUp()
        {
            int perf = SquishSquad.App.PerfLab.LevelUp;
            bool perfDue = perf >= 2 && !_perfLevelUpShown;
            // (every frame: nothing more, nothing made, till the level is past the one shown)
            if (!perfDue && (!_dailyChecked || _player == null || !_player.HasXp || _player.Level <= System.Math.Max(1, _levelShown))) return;
            if (!LevelUpCanShow()) return;
            if (perfDue)
            {
                _perfLevelUpShown = true;
                int from = SquishSquad.App.PerfLab.LevelUpFrom;
                OpenLevelUp(from > 0 && from < perf ? from : perf - 1, perf, true);
                return;
            }
            int level = _player.Level;
            var p = CharactersPageLink.Get();
            if (p?.Profile == null) return;
            double seenRaw = p.Profile.TryGetValue("lvSeen", out var o) && o is System.IConvertible ? System.Convert.ToDouble(o, System.Globalization.CultureInfo.InvariantCulture) : 0;
            int seen = System.Math.Max(System.Math.Max(1, (int)System.Math.Floor(seenRaw)), _levelShown);
            _levelShown = seen;   // (seen before: not looked at again till the level goes past it)
            if (level <= seen) return;
            _levelShown = level;
            if (p.Fb != null && !string.IsNullOrEmpty(p.Uid)) _ = p.Fb.Data.MarkLevelSeen(p.Uid, level);
            OpenLevelUp(seen, level, false);
        }

        /// <summary>`test`: nothing claimed (the dev panel, PerfLab levelup=N).</summary>
        void OpenLevelUp(int from, int to, bool test, bool held = false)
        {
            UiPiece.PxPerDp = _h / _layout.reference.dp[1];   // (as BeforeGame sets it)
            if (_game != null)
            {
                // the screen up is paused under it (its touches, Android's back, its clock) and comes back as it was
                _levelUnder = _game;
                _levelUnder.enabled = false;
            }
            else
            {
                if (_down != null) { _down.SetPressed(false, UiPiece.PxPerDp); _down = null; }   // (a press on the HUD as it came up)
                if (_view.CreatureHeld) _view.CreatureUp();
            }
            var s = SquishSquad.Screens.LevelUpScreen.Create(transform, from, to, test, held);
            s.OnDone = _ => CloseLevelUp();
            _levelUp = s;
        }

        void CloseLevelUp()
        {
            if (_levelUp == null) return;
            _levelUp.Remove();
            _levelUp = null;
            if (_levelUnder != null) _levelUnder.enabled = true;   // (unless it's gone meanwhile)
            _levelUnder = null;
        }

        /// <summary>The LEVEL UP screen is up.</summary>
        public bool LevelUpOpen => _levelUp != null;
        /// <summary>The Daily Challenges sheet is open / in and still, where its parts are (the tutorial's step 8).</summary>
        public bool DailyOpen => _game is SquishSquad.Screens.DailySheetScreen;
        public bool DailyUp => _game is SquishSquad.Screens.DailySheetScreen d && d.Settled;
        public (float x, float y, float w, float h)? DailyBox(string part) => (_game as SquishSquad.Screens.DailySheetScreen)?.BoxOf(part);
        /// <summary>The house, when it's the screen up (the tutorial's step 4), else null.</summary>
        public SquishSquad.House.View.HouseScreen House => _game as SquishSquad.House.View.HouseScreen;

        // the dev panel's: a level up as for reaching the level shown (nothing claimed)
        void TestLevelUp()
        {
            int to = Mathf.Clamp(_player != null ? _player.Level : MenuState.Level, 2, LevelLooks.Count);
            if (_levelUp != null || _bones != null) return;
            OpenLevelUp(to - 1, to, true);
        }

        // BLITZ from a hub: the run over the hub (hidden meanwhile); leaving the run comes back to the hub
        void OpenBlitzOver(MonoBehaviour hub, System.Func<MonoBehaviour> create)
        {
            hub.gameObject.SetActive(false);
            var run = create();
            switch (run)
            {
                case SquishSquad.Games.Stack.StackGame g: g.OnExit = () => Back(hub); break;
                case SquishSquad.Games.Sort.SortGame g: g.OnExit = () => Back(hub); break;
                case SquishSquad.Games.Hop.HopGame g: g.OnExit = () => Back(hub); break;
            }
            _game = run;
        }

        void Back(MonoBehaviour hub)
        {
            if (hub == null) { AfterGame(); return; }
            hub.gameObject.SetActive(true);
            _game = hub;
        }

        // Squish Time (the park's first card): the player's creature in use (ChosenKey). PLAY asks first, 3D or 2D (the
        // user, 2026-12-15: Games/Squish/SquishPick.cs, over the menu), then opens it in that one; closed, back to the park.
        void OpenSquish()
        {
            UiPiece.PxPerDp = _h / _layout.reference.dp[1];   // (the card's dp, as a game's: BeforeGame, the menu still up)
            var key = ChosenKey();
            var pick = SquishSquad.Games.Squish.SquishPick.Create(transform, key);
            pick.OnCancel = () => { _game = null; _view.Carousel?.Model.PlayDone(NowMs); };
            pick.OnPick = twoD =>
            {
                BeforeGame();
                var p = CharactersPageLink.Get();
                var s = SquishSquad.Games.Squish.SquishTime.Create(transform, key, p?.Profile ?? new Dictionary<string, object>(), p?.Fb, p?.Uid, twoD: twoD);
                // (it removes itself; kicked out by an angry squishy, 2026-12-19: back in the park, the card says why)
                s.OnExit = () => { bool kicked = s.KickedOut; AfterGame(); if (kicked) OpenSquish(); };
                _game = s;
            };
            _game = pick;   // (the menu's touches wait: the card reads its own)
        }

        // each game opens on its hub, as the app's game screens do, under the stand-in (App.js: `hub` on the warm page,
        // Squishdoku on the wood; Hop's `hub` too: App.js still asks for `map`, from before Hop had a hub, which put a row
        // of level stones before the hub's cards)
        void OpenStack() => OpenUnder("Squish Stack", "hub", "page", () =>
        {
            var s = SquishSquad.Games.Stack.StackScreen.Create(transform);
            s.OnExit = AfterGame;
            s.OpenBlitz = _ => OpenBlitzOver(s, () => SquishSquad.Games.Stack.StackGame.CreateBlitz(transform));
            return s;
        });

        void OpenSort() => OpenUnder("Squish Sort", "hub", "page", () =>
        {
            var s = SquishSquad.Games.Sort.SortScreen.Create(transform);
            s.OnLevel = (theme, lv) => { if (theme == "fridge") MenuState.SortLevel = lv; };
            s.OnExit = AfterGame;
            s.OpenBlitz = _ => OpenBlitzOver(s, () => SquishSquad.Games.Sort.SortGame.CreateBlitz(transform));
            return s;
        });

        void OpenSquishdoku() => OpenUnder("Squishdoku", "hub", "wood", () =>
        {
            var s = SquishSquad.Games.Squishdoku.SquishdokuScreen.Create(transform);
            s.AdsFree = SquishSquad.Ui.AdHook.AdsFree(CharactersPageLink.Get()?.Profile);   // (Remove Ads; the save card's ad)
            s.OnExit = AfterGame;
            return s;
        });

        void OpenHop() => OpenUnder("Squish Hop", "hub", "page", () =>
        {
            var s = SquishSquad.Games.Hop.HopScreen.Create(transform);
            s.OnLevel = lv => MenuState.HopLevel = lv;
            s.OnExit = AfterGame;
            s.OpenBlitz = _ => OpenBlitzOver(s, () => SquishSquad.Games.Hop.HopGame.CreateBlitz(transform));
            return s;
        });

        // (2026-12-12) the park's quick games (Hug It Out, Who's Squished?, Seesaw Snooze, Squish Elevator, Squeeze
        // Through): straight onto their HOW TO PLAY sheet, as the yard's games; a run's coins and XP into the player's
        // wallet and level as the house's games pay (signed in: the account; offline: the offline wallet)
        // (2026-12-19, the user: "pressing it shows a mock layout screen, it should show the loading screen until it's
        // ready") under the game's own loading screen (OpenCovered), not the stand-in
        void OpenParkGame(string id, string name) => OpenCovered(name, () =>
        {
            var s = SquishSquad.Games.Park.ParkGameScreen.Create(transform, id);
            s.UnderCover = true;   // (no touches under the cover)
            s.Earn = n =>
            {
                var q = CharactersPageLink.Get();
                bool online = q?.Fb != null && !string.IsNullOrEmpty(q.Uid);
                if (n <= 0) return;
                if (!online) { SquishSquad.Backend.OfflineWallet.Add(n, SquishSquad.Backend.OfflineWallet.Start); return; }
                _ = q.Fb.Data.CribCoins(q.Uid, n);
                if (q.Profile != null) q.Profile["coins"] = (q.Profile.TryGetValue("coins", out var v) && v != null ? System.Convert.ToDouble(v) : 0) + n;
            };
            s.EarnXp = xp =>
            {
                var q = CharactersPageLink.Get(); var prof = q?.Profile;
                if (xp <= 0 || prof == null) return;
                var gain = SquishSquad.Games.Hop.PlayerXp.AddXp(prof, xp);
                double? after = gain.LevelUps.Count > 0 ? gain.After.Level : (double?)null;
                if (q.Fb != null && !string.IsNullOrEmpty(q.Uid)) q.Fb.Data.Later(q.Uid, q.Fb.Data.XpFields(prof, gain.Xp, after));
                prof["pxp"] = SquishSquad.Games.Hop.PlayerXp.PxpOf(prof) + gain.Xp;
                if (after.HasValue) prof["level"] = after.Value;
            };
            s.OnExit = () => { s.Close(); AfterGame(); };
            return s;
        });

        // ---- the loading screen while a game is built (LaunchLoading: the squad popping in, as Squish Time and the yard's
        // games open) ----------------------------------------------------------------------------------------------------
        // Up from the tap (in from black over its FadeInMs); the game is built once it's opaque, its pictures drawn under
        // it (IStagedScreen); a squishy pops per tenth of the wait (the wait ramped by the time, the rest of the squad
        // popping as it fades); it goes once the game is all made and it has been up CoverMinMs (CoverMaxMs: the backstop).
        // Its frames are loaded as it comes up and let go once it's gone (~30 MB: OPTIMIZATION.md).
        SquishSquad.Ui.Screens.LaunchLoading _cover;
        SquishSquad.App.ScreenHost _coverHost;
        double _coverT0, _coverShown;
        bool _coverReady, _coverLeaving;
        const double CoverMinMs = 1100, CoverMaxMs = 9000, CoverRampMs = 1600;

        void OpenCovered(string name, Func<MonoBehaviour> make)
        {
            BeforeGame();
            float pdp = UiPiece.PxPerDp;
            SquishSquad.App.ScreenHost.PreloadPictures(SquishSquad.Ui.Screens.LaunchLoading.AllPictures());
            _cover = new SquishSquad.Ui.Screens.LaunchLoading(_w / pdp, _h / pdp, UnityEngine.Random.Range(0, SquishSquad.Ui.Screens.LoadingTips.Launch.Length));
            _coverHost ??= new SquishSquad.App.ScreenHost(transform, "Game loading") { BaseOrder = 20000, NeverStaged = true };   // (over every game piece)
            _coverHost.Shown = true;
            _coverT0 = NowMs; _coverShown = 0; _coverReady = false; _coverLeaving = false;
            _coverHost.Show(_cover.Pieces(0));
            StartCoroutine(BuildCovered(name, make));
        }

        IEnumerator BuildCovered(string name, Func<MonoBehaviour> make)
        {
            // (built once the cover is opaque: the build's long frame is hidden under it)
            while (_cover != null && NowMs - _coverT0 < SquishSquad.Ui.Screens.LaunchLoading.FadeInMs) yield return null;
            yield return null;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            SeedGameProfiles();
            _game = make();
            yield return null;   // the game's Start: its build
            for (int i = 0; i < 240 && _game is SquishSquad.Games.Shared.IStagedScreen st && st.Staging; i++) yield return null;
            Debug.Log($"[Menu] {name} opened in {sw.ElapsedMilliseconds} ms (built under the loading screen)");
            _coverReady = true;
        }

        void TickCover()
        {
            if (_cover == null) return;
            double ms = NowMs - _coverT0;
            bool ready = (_coverReady && ms >= CoverMinMs) || ms >= CoverMaxMs;
            _coverShown = ready ? 1 : Math.Max(_coverShown, Math.Min(0.95, ms / CoverRampMs));
            if (!_coverLeaving) _cover.Progress(_coverShown, ms);
            if (ready && !_coverLeaving)
            {
                _coverLeaving = true; _cover.LeaveAt(ms); Snd.Play("ready");
                if (_game is SquishSquad.Games.Park.ParkGameScreen pg) pg.UnderCover = false;   // (its touches, as the cover fades)
            }
            _coverHost.Show(_cover.Pieces(ms));
            if (_coverLeaving && _cover.Over(ms))
            {
                _coverHost.Dispose(); _coverHost = null; _cover = null;
                SquishSquad.App.ScreenHost.ForgetPictures(SquishSquad.Ui.Screens.LaunchLoading.Dir);
            }
        }

        // ---- the stand-in while a game is built (ScreenBones) -------------------------------------------------------------
        ScreenBones _bones;
        SquishSquad.App.ScreenHost _bonesHost;

        void OpenUnder(string name, string kind, string bg, Func<MonoBehaviour> make)
        {
            BeforeGame();
            float pdp = UiPiece.PxPerDp;
            float wdp = _w / pdp, hdp = _h / pdp;
            _bones = new ScreenBones(kind, bg == "wood" ? SquishSquad.Screens.Kit.WoodBg(wdp, hdp) : SquishSquad.Screens.Kit.PageBg(wdp, hdp), wdp, hdp);
            Bones.Live = Application.isPlaying;
            Bones.Mount();
            _bonesHost ??= new SquishSquad.App.ScreenHost(transform, "Screen bones") { BaseOrder = 20000 };   // (over every game piece)
            _bonesHost.Shown = true;
            _bonesHost.Show(BonePieces());
            StartCoroutine(BuildUnder(name, make));
        }

        IEnumerator BuildUnder(string name, Func<MonoBehaviour> make)
        {
            yield return null;   // the stand-in is on screen
            var sw = System.Diagnostics.Stopwatch.StartNew();
            SeedGameProfiles();
            _game = make();
            yield return null;   // the game's Start: its build
            // (2026-11-30: a hub whose pictures are drawn over a few frames, under the stand-in)
            for (int i = 0; i < 120 && _game is SquishSquad.Games.Shared.IStagedScreen st && st.Staging; i++) yield return null;
            Debug.Log($"[Menu] {name} opened in {sw.ElapsedMilliseconds} ms (built under the stand-in)");
            _bones?.Reveal(NowMs);
        }

        void TickBones()
        {
            if (_bones == null) return;
            double now = NowMs;
            if (_bones.Done(now)) { _bonesHost.Shown = false; Bones.Unmount(); _bones = null; return; }
            _bonesHost.Show(BonePieces());
        }

        List<SquishSquad.Ui.Screens.ScreenPiece> BonePieces() => _bones.Pieces(NowMs).ConvertAll(p =>
            new SquishSquad.Ui.Screens.ScreenPiece { Id = p.Id, Svg = p.Svg, W = p.W, H = p.H, Margin = 0, Opacity = p.Opacity, Transform = p.Transform, Clip = p.Clip });

        // a tap on the middle card, 420 ms after it (menu.js playAt -> x.playGame)
        void PlayGame(int i)
        {
            var c = _view.Carousel;
            var g = c.Game(i);
            c.Remember(i);
            SquishSquad.App.Tutorial.Opened(g.id);
            if (g.id == "stack") { OpenStack(); return; }
            if (g.id == "sort") { OpenSort(); return; }
            if (g.id == "squishdoku") { OpenSquishdoku(); return; }
            if (g.id == "hop") { OpenHop(); return; }
            if (g.id == "squish") { OpenSquish(); return; }
            if (SquishSquad.Games.Park.ParkGames.Has(g.id)) { OpenParkGame(g.id, g.name); return; }
            c.Model.PlayDone(NowMs);
            ShowToast(g.name + " isn't in the Unity version yet");
        }

        // the carousel's taps and swipes (menu.js showGames: the back orb, the arrows, the dots, the middle card (the
        // whole card is its game's button since 2026-12-04), a swipe over the carousel of more than 36 pu sideways)
        Vector2 _parkDown;
        ParkModel.Hit _parkHit;
        int _parkDot;
        bool _parkPress;

        void HandlePark(bool down, bool held, bool up, Vector2 page)
        {
            var c = _view.Carousel;
            if (c == null) return;
            var m = c.Model;
            // off the carousel and its buttons, on the creature: its rig reacts (MenuView.Touch.cs)
            if (down && !InPanel(page) && !m.InCarousel(page.x, page.y) && m.HitTest(page.x, page.y, out _) == ParkModel.Hit.None
                && _view.CreatureDown(page)) return;
            if (down && !InPanel(page))
            {
                _parkPress = true;
                _parkDown = page;
                _parkHit = m.HitTest(page.x, page.y, out _parkDot);
            }
            // what's held shrinks while the finger stays on it (the middle card: until the finger moves 12 pu sideways,
            // the start of a swipe)
            if (_parkPress && held)
            {
                var on = m.HitTest(page.x, page.y, out int dotOn);
                bool still = on == _parkHit && (on != ParkModel.Hit.Dot || dotOn == _parkDot) && on != ParkModel.Hit.None
                    && (on != ParkModel.Hit.Play || Mathf.Abs(page.x - _parkDown.x) <= 12 * m.Pu);
                m.Pressed = still ? on : ParkModel.Hit.None;
                m.PressedDot = still ? dotOn : -1;
            }
            if (!_parkPress || !up) return;
            _parkPress = false;
            m.Pressed = ParkModel.Hit.None;
            m.PressedDot = -1;
            if (!SquishSquad.App.Tutorial.Running && m.InCarousel(_parkDown.x, _parkDown.y) && m.Swipe(_parkDown.x, _parkDown.y, page.x, page.y, NowMs)) return;
            var hit = m.HitTest(page.x, page.y, out int dot);
            if (hit != _parkHit || (hit == ParkModel.Hit.Dot && dot != _parkDot)) return;   // (a click: down and up on it)
            switch (hit)
            {
                case ParkModel.Hit.Back: Snd.Play("sfx/back"); _view.LeavePark(NowMs); break;
                case ParkModel.Hit.Prev: Snd.Play("swoosh"); m.Go(m.Cur - 1, NowMs); break;
                case ParkModel.Hit.Next: Snd.Play("swoosh"); m.Go(m.Cur + 1, NowMs); break;
                case ParkModel.Hit.Dot: Snd.Play("swoosh"); m.Go(dot, NowMs); break;
                case ParkModel.Hit.Play:
                    int opens = SquishSquad.Screens.Unlocks.ParkLevel(c.Game(m.Cur).id);
                    if (!SquishSquad.Screens.Unlocks.Open(opens)) { Snd.Play("sd_locked"); ShowToast(SquishSquad.Screens.Unlocks.Words("This game", opens)); }
                    else if (!c.Game(m.Cur).open) { Snd.Play("sd_locked"); ShowToast(c.Game(m.Cur).name + " isn't open yet"); }
                    else { Snd.Play("sd_select"); m.Play(NowMs); }
                    break;
            }
        }

        // (the time it takes, in the [Perf] log: App/PerfLog)

        void Update()

        {

            long perf = SquishSquad.App.PerfLog.Mark();

            try { UpdateHere(); } finally { SquishSquad.App.PerfLog.Add("menu update", perf); }

        }

        void UpdateHere()
        {
            if (_opening != null) { if (_opening.MoveNext()) return; _opening = null; }
            StartIntro();
            CheckDaily();
            StepClaim();
            OpenDailyIfAsked();
            CheckLevelUp();
            CheckLook();
            OfferAdPermission();
            OfferFriendCard();
            StepLook();
            TickBones();
            TickCover();
            FollowMusic();
            if (_game != null || _bones != null) return;   // (the game reads its own touches; the stand-in covers the menu)
            if (Screen.width != _w || Screen.height != _h) Rebuild();
            _view.Tick((Time.unscaledTime - _t0) * 1000f);
            TickPage();   // (the Characters page / Level Pass over the menu, if open)
            HandleInput();
            if (_view.Carousel != null && _game == null && _levelUp == null)   // (a card's play waits while LEVEL UP is up)
            {
                int g = _view.Carousel.Model.TakePlay(NowMs);
                if (g >= 0) PlayGame(g);
            }

            _fpsFrames++;
            _fpsTime += Time.unscaledDeltaTime;
            if (_fpsTime >= 0.5f) { _fps = _fpsFrames / _fpsTime; _fpsFrames = 0; _fpsTime = 0f; }
        }

        // The menu's music (2026-12-19, the user): on the main menu, the Game Park and the park games' menus (their hubs,
        // level maps, HOW TO PLAY: IMenuMusicPlace), faded away anywhere else (a game's level, the Shop, Settings, the
        // Characters page, the house...) and played on from the same spot when the player is back. Told the music only
        // when it changes (no allocation a frame).
        bool _musicAway;
        void FollowMusic()
        {
            bool menu;
            if (_game != null) menu = _game is SquishSquad.Audio.IMenuMusicPlace m && m.MenuMusic;
            else if (_bones != null) menu = true;   // (a park game's stand-in: its hub comes)
            else if (_page != null || _view == null) menu = false;
            else
            {
                var w = _view.Where;
                menu = w == MenuView.Place.Home || w == MenuView.Place.ToPark || w == MenuView.Place.Park || w == MenuView.Place.ToHome;
            }
            if (menu == !_musicAway) return;
            _musicAway = !menu;
            SquishSquad.Audio.Music.Away(_musicAway);
        }

        bool _popupPress;
        void HandleInput()
        {
            if (SquishSquad.App.CoverRunner.Blocking) return;   // (the Shop's storefront closing over the menu, 2026-11-30)
            if (_lookUnlock != null) return;   // (NEW DESIGN UNLOCKED!: its own touches too)
            if (_levelUp != null) return;   // (the LEVEL UP screen over the menu reads its own touches and Android's back)
            // the first-run tutorial: a press off what it lights is its own; Android's back does nothing (App/Tutorial.cs)
            if (SquishSquad.App.Tutorial.Blocks) { if (_down != null) { _down.SetPressed(false, UiPiece.PxPerDp); _down = null; } return; }
            bool tutBack = SquishSquad.App.Tutorial.BlocksBack;
            bool down, held, up;
            Vector2 pos;
            if (Input.touchCount > 0)
            {
                var t = Input.GetTouch(0);
                pos = t.position;
                down = t.phase == TouchPhase.Began;
                up = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled;
                held = !up;
            }
            else
            {
                pos = Input.mousePosition;
                down = Input.GetMouseButtonDown(0);
                up = Input.GetMouseButtonUp(0);
                held = Input.GetMouseButton(0);
            }
            var page = new Vector2(pos.x, _h - pos.y);   // the page's pixels: y down
            float dpPx = _h / _layout.reference.dp[1];
            // the "Challenge Complete!" pop-up (Screens/Daily/DailyPopup) takes a press that starts on it
            if (down) _popupPress = SquishSquad.App.DailyPopup.Hit(pos.x / UiPiece.PxPerDp, (Screen.height - pos.y) / UiPiece.PxPerDp);
            if (_popupPress) { if (up) { _popupPress = false; SquishSquad.App.DailyPopup.Tap(); } return; }
            // the intro takes every touch; Android's back skips it (as Skip: not the first time it's watched)
            if (_view.IntroOn)
            {
                if (Input.GetKeyDown(KeyCode.Escape)) { if (_view.IntroSkippable && !tutBack) _view.FinishIntro(NowMs); }
                else _view.IntroPointer(down, up, page, NowMs);
                return;
            }
            // a page open over the menu (the Characters page, the Level Pass) takes the touches and Android's back
            if (_page != null) { _page.Input(down, held, up, page, NowMs, Input.GetKeyDown(KeyCode.Escape), Input.mouseScrollDelta.y); return; }

            // a finger on the creature (at home or in the park: MenuView.Touch.cs) is its rig's until it lifts
            if (_view.CreatureHeld)
            {
                if (up || !_view.CreatureTouchable) _view.CreatureUp();
                else if (held) _view.CreatureMove(page);
                return;
            }

            // in the Game Park: the games carousel; back (Android's, Escape) walks home like its back orb
            if (_view.Where == MenuView.Place.Park)
            {
                if (Input.GetKeyDown(KeyCode.Escape)) { if (!tutBack) _view.LeavePark(NowMs); return; }
                HandlePark(down, held, up, page);
                return;
            }
            if (_view.Where != MenuView.Place.Home) return;
            if (down && !InPanel(page))
            {
                _down = _view.HitTest(page);
                _down?.SetPressed(true, dpPx);
                // not on the HUD: on the creature, its rig reacts (a poke, a squeeze, a turn)
                if (_down == null && _view.CreatureDown(page)) return;
            }
            if (_down != null && held) _down.SetPressed(_down.Hit.Contains(page), dpPx);
            if (_down != null && up)
            {
                var piece = _down;
                _down = null;
                piece.SetPressed(false, dpPx);
                if (piece.Hit.Contains(page)) OnTap(piece.Data.tap);
            }
        }

        float NowMs => (Time.unscaledTime - _t0) * 1000f;

        void OnTap(string tap)
        {
            Snd.Play("tap");
            if (tap == "play" && _view.EnterPark(NowMs)) { Snd.Play("whoosh"); return; }
            if ((tap == "characters" || tap == "level") && OpenPage(tap)) return;
            if (tap == "trophies") { OpenAchievements(); return; }
            if (tap == "daily") { OpenDaily(); return; }
            if (tap == "settings") { OpenSettings(); return; }
            if (tap == "invite") { OpenInvite(); return; }
            if (tap == "design") { OpenDesigns(); return; }
            if (tap == "shop") { OpenShop("daily"); return; }
            if (tap == "home" && _player != null && _player.HasXp && _player.Level < HouseLevel) { Snd.Play("sd_locked"); ShowToast("Cribfluf opens at level " + HouseLevel); return; }
            if (tap == "home") { if (!_view.GoHome(NowMs, ShowHouse, StartHouseLoad)) OpenHouse(); return; }   // (the walk, Heading home while the house loads, the flight in: MenuView.Home.cs)   // (the walk to the door and the flight in first: MenuView.Home.cs)
            Tapped?.Invoke(tap);
            if (Tapped == null) ShowToast(tap.ToUpperInvariant() + " isn't in the Unity version yet");
        }

        /// <summary>The level Cribfluf opens at (TUTORIAL_PLAN, 2026-12-16: the tutorial's level 2 opens it; LEVEL UP's
        /// card: levelpass.json `room-cribfluf`).</summary>
        public const int HouseLevel = SquishSquad.Screens.Unlocks.House;

        // ---- the Characters page and the Level Pass (CHARACTERS and the level crest; CharactersPage.cs, LevelPassPage.cs) ----
        IMenuPage _page;
        const int PageOrder = 1000;

        bool OpenPage(string tap)
        {
            if (_page != null) return true;
            _page = tap == "level" ? (IMenuPage)LevelPassPage.Open(transform, _w, _h, NowMs, PageOrder) : CharactersPage.Open(transform, _w, _h, NowMs, PageOrder);
            return _page != null;
        }

        void TickPage()
        {
            if (_page == null) return;
            if (!_page.Closed) _page.Tick(NowMs);
            if (_page.Closed)
            {
                var shop = (_page as CharactersPage)?.ShopTab;
                ClosePage(); SetPlayer(_player);   // (the creature chosen meanwhile, a new level: the menu rebuilt now)
                if (shop != null) OpenShop(shop);   // (Characters' GET <NAME>)
            }
            else _view.Shown = !_page.Covers;   // (the menu needn't draw under a page that covers it)
        }

        void ClosePage()
        {
            if (_page == null) return;
            _page.Dispose();
            _page = null;
            if (_view != null) _view.Shown = _game == null;
        }

        public void ShowToast(string text, float seconds = 1.6f)
        {
            _toast = text;
            _toastUntil = Time.unscaledTime + seconds;
        }

        public void SetState(int level, string seasonSetting)
        {
            MenuState.Level = level;
            MenuState.SeasonSetting = seasonSetting;
            Rebuild();
        }

        // ---- dev panel (IMGUI): frame rate; tap it for level / season ----------------------------------------------
        // Editor and development builds only (2026-11-28): the player's frame rate is Settings' FPS counter
        // (App/FpsCounter, top right); while that's on, this pill just says "dev".
        static bool DevTools => Application.isEditor || Debug.isDebugBuild;
        Rect FpsRect => new Rect(_w * 0.42f, 4f, _w * 0.16f, _h * 0.05f);
        Rect PanelRect => new Rect(_w * 0.3f, _h * 0.12f, _w * 0.4f, _h * 0.52f);
        bool InPanel(Vector2 page) => DevTools && (FpsRect.Contains(page) || (_panel && PanelRect.Contains(page)));

        // (OnGUI runs a few times every frame: its styles and the pill's text are made once, not each time)
        GUIStyle _guiLabel;
        float _guiU;
        int _fpsShown = -1;
        string _fpsText;

        GUIStyle _guiToast, _guiBtn;
        float _guiToastU, _guiBtnU;

        void OnGUI()
        {
            // (a release build draws only the toast: nothing to do without one; 2026-11-29)
            bool toast = _toast != null && Time.unscaledTime < _toastUntil;
            if (!DevTools && !toast) return;
            float u = _h / 384f;   // one dp
            if (_guiLabel == null || u != _guiU)
            {
                _guiU = u;
                _guiLabel = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(11 * u), alignment = TextAnchor.MiddleCenter };
                _guiLabel.normal.textColor = Color.white;
            }
            var label = _guiLabel;
            if (DevTools)
            {
                int f = SquishSquad.App.FpsCounter.On ? -2 : Mathf.RoundToInt(_fps);
                if (f != _fpsShown) { _fpsShown = f; _fpsText = f == -2 ? "dev" : f + " fps"; }
                if (GUI.Button(FpsRect, _fpsText, label)) _panel = !_panel;
            }

            if (_panel && DevTools)
            {
                if (_guiBtn == null || u != _guiBtnU) { _guiBtnU = u; _guiBtn = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(12 * u) }; }
                var btn = _guiBtn;
                GUILayout.BeginArea(PanelRect, GUI.skin.box);
                GUILayout.Label(_player != null ? $"Level {_playerLevel} (the player's) · {MenuState.Season} ({MenuState.SeasonSetting})" : $"Level {MenuState.Level} · {MenuState.Season} ({MenuState.SeasonSetting})", label);
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Level -", btn)) SetState(MenuState.Level - 1, MenuState.SeasonSetting);
                if (GUILayout.Button("Level +", btn)) SetState(MenuState.Level + 1, MenuState.SeasonSetting);
                // the LEVEL UP screen over whatever's up, as for reaching the level shown (nothing claimed)
                if (GUILayout.Button("Level up!", btn)) { _panel = false; TestLevelUp(); }
                GUILayout.EndHorizontal();
                GUILayout.BeginHorizontal();
                foreach (var s in new[] { "auto", "sunny", "rainy", "snowy" })
                    if (GUILayout.Button(s, btn)) SetState(MenuState.Level, s);
                GUILayout.EndHorizontal();
                if (SignOutRequested != null && GUILayout.Button("Sign out", btn)) { _panel = false; SignOutRequested(); }
                if (GUILayout.Button("Close", btn)) _panel = false;
                GUILayout.EndArea();
            }

            if (toast)
            {
                if (_guiToast == null || u != _guiToastU)
                {
                    _guiToastU = u;
                    _guiToast = new GUIStyle(GUI.skin.box) { fontSize = Mathf.RoundToInt(13 * u), alignment = TextAnchor.MiddleCenter };
                    _guiToast.normal.textColor = Color.white;
                }
                GUI.Box(new Rect(_w * 0.25f, _h * 0.44f, _w * 0.5f, _h * 0.1f), _toast, _guiToast);
            }
        }
    }
}
