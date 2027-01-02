// The little guides over the app (2027-01-02; Screens/Tutorial/Guides.cs says what each does): which is due, the way through
// its steps, what the profile keeps (`guides.<id>`), and the tasks' bar ("Reach level 2", "Decorate the living room", "Reach
// level 3"): a goal shown while the player plays freely, nothing blocked.
//   One guide a visit to the menu, once the day's start and LEVEL UP are over and nothing else is up; level 2's starts where the
//   player is, in Squish Time or the Game Park too, and walks home with them. A guide whose way is lost (a screen that doesn't
//   open) lets go after 12 s and comes once more the next time the app opens.
// Speed (OPTIMIZATION.md): while nothing is due the host looks 3 times a second at most (every 20 frames), and its camera and
// pieces aren't there; the tasks' bar is the tutorial's goal, three small pictures, only the count drawn again as it changes.
using System;
using System.Collections.Generic;
using SquishSquad.Menu;
using SquishSquad.Screens;
using SquishSquad.Ui;
using UnityEngine;

namespace SquishSquad.App
{
    public sealed partial class Tutorial
    {
        const int LookFrames = 20;
        const double LostMs = 12000;

        // ---- what the rest of the app tells it ------------------------------------------------------------------------------
        static readonly HashSet<string> _seenNow = new HashSet<string>(), _laterNow = new HashSet<string>(), _notes = new HashSet<string>();
        /// <summary>Something happened that may have its guide ("achievement": one was shown, "coins": not enough of them).</summary>
        public static void Note(string what) => _notes.Add(what);
        /// <summary>The player opened something on their own (a game by its id, "daily", "spin"): its guide isn't needed.</summary>
        public static void Opened(string what)
        {
            if (Running || what == null) return;
            foreach (var g in Guides.All)
            {
                if (Array.IndexOf(g.Found, what) < 0) continue;
                var p = CharactersPageLink.Get()?.Profile;
                if (TutorialSteps.GuidesOn(p) && Pending(p, g.Id) && LevelOf(p) >= g.Level) Mark(g.Id, false);
            }
        }
        /// <summary>Another player signed in: nothing of the last one's is kept.</summary>
        public static void NewPlayer() { _seenNow.Clear(); _laterNow.Clear(); _notes.Clear(); }

        static int LevelOf(IDictionary<string, object> p) => HudValues.PlayerLevel(HudValues.PxpOf(p)).level;
        static bool Pending(IDictionary<string, object> p, string id) => !_seenNow.Contains(id) && !_laterNow.Contains(id) && TutorialSteps.GuideState(p, id) != "seen";

        // kept on the profile: seen, or put off (once: the second time it's over)
        static void Mark(string id, bool later)
        {
            var p = CharactersPageLink.Get();
            later = later && TutorialSteps.GuideState(p?.Profile, id) == null;
            (later ? _laterNow : _seenNow).Add(id);
            if (PerfLab.Tut >= 0 || p?.Fb == null || string.IsNullOrEmpty(p.Uid)) return;
            _ = p.Fb.Data.UpdateProfile(p.Uid, new Dictionary<string, object> { { "guides." + id, later ? (object)"later" : true } });
        }

        // ---- which is due ---------------------------------------------------------------------------------------------------
        Guide _guide;
        int _gi;
        bool _visitUsed;
        double _aloneAt = -1;
        int _lookAt;
        static readonly string[] LabGuides = { "squad", "house", "kitchen", "bathroom", "bedroom", "daily", "games2" };   // (PerfLab tut=3..9)

        string GuideDue()
        {
            var m = MenuScreen.Instance;
            if (m == null) return null;
            if (PerfLab.Tut >= 0) return !_labDone && PerfLab.Tut >= 3 && m.TutorialCanStart ? LabGuides[Math.Min(PerfLab.Tut - 3, LabGuides.Length - 1)] : null;
            if (LevelUpScreen.Up || m.LevelUpOpen || UnlockScreen.Up || AchievementUnlockHost.Showing) return null;
            if (InGame(m)) { _aloneAt = -1; _visitUsed = false; return null; }
            var p = CharactersPageLink.Get()?.Profile;
            if (!TutorialSteps.GuidesOn(p)) return null;
            int level = LevelOf(p), shown = Math.Max(1, m.LevelShown);
            bool home = m.TutorialCanStart && m.DayStarted;
            if (!home) { _aloneAt = -1; _visitUsed = false; }
            if (level > shown) return null;   // (its LEVEL UP first)

            // level 2, wherever the player squishes: home with them, to Cribfluf
            if (level >= Unlocks.House && Pending(p, "house"))
            {
                var sq = SquishSquad.Games.Squish.SquishTime.Current;
                if (sq != null ? sq.Idle : m.ParkSettled) return "house";
            }
            // the living room decorated, back in it
            if (DecorateOn(p, level) && InLiving(m.House) && m.House.BoughtFor("living") >= DecorOf) return "deco";
            var over = m.ScreenUp;
            if (over != null) { foreach (var g in Guides.All) if (g.Place == over && Pending(p, g.Id)) return g.Id; return null; }

            if (!home) return null;
            double now = NowMs;
            if (_aloneAt < 0) _aloneAt = now;
            if (_visitUsed || now - _aloneAt < 900) return null;
            foreach (var g in Guides.All)
                if (g.Place == "home" && g.Level <= level && Pending(p, g.Id) && (g.When == null || Event(g.When, p, shown, now - _aloneAt))) return g.Id;
            return null;
        }

        // a game is on, not Squish Time nor a screen with its own guide: nothing to look at, the profile left alone
        static bool InGame(MenuScreen m) => m.Busy && m.House == null && SquishSquad.Games.Squish.SquishTime.Current == null && m.ScreenUp == null;

        static bool Event(string what, IDictionary<string, object> p, int shown, double alone)
        {
            switch (what)
            {
                case "spin": return ScreenWrites.SpinDue(p, DateTime.Now);
                case "friend":
                {
                    // (one unlocked from cards, besides the first friend; only those that are out)
                    int n = 0;
                    ShopData.Ensure();
                    foreach (var id in ShopData.ById.Keys) if (CharactersPageLink.Owns(p, id) && RosterConfig.IdOut(id)) n++;
                    return n >= 2;
                }
                case "road":
                    if (alone < 6000) return false;   // (a LEVEL UP just collected: its claim on its way back)
                    for (int l = 2; l <= shown; l++) if (!TutorialSteps.LevelClaimed(p, l)) return true;
                    return false;
                default: return _notes.Contains(what);
            }
        }

        // ---- a guide ----------------------------------------------------------------------------------------------------------
        void BeginGuide(string id)
        {
            Open();
            _view.Goal(null, 0, 1);   // (a task's bar)
            _guide = Guides.Of(id);
            _step = id == "kitchen" ? 5 : id == "bathroom" ? 6 : id == "bedroom" ? 7 : id == "house" || id == "deco" ? 4 : 9;
            _gi = -1;
            _gaveCoins = false; _favGiven = false; _bathTold = _sleepTold = false; _food1 = _fav = null;
            Debug.Log("[Tutorial] guide " + id);
            if (id == "house") Go("lv2");
            else if (id == "deco") Go("liv-done");
            else if (_guide.Ask != null) Go("g-ask");
            else NextStep();
        }

        // over: seen (or, its way lost or put off, once more another day), the app as it was
        void Finish(bool later = false)
        {
            if (_guide != null) Mark(_guide.Id, later);
            if (ShopScreen.Current?.Shop != null) ShopScreen.Current.Shop.Find = null;
            Over();
            _visitUsed = true;
        }

        void NextStep()
        {
            while (true)
            {
                _gi++;
                if (_gi >= _guide.Steps.Length) { Finish(); return; }
                var s = _guide.Steps[_gi];
                if (s.Kind == "do") { Do(s.At); continue; }
                if (s.Done != null && Is(s.Done)) continue;   // (there already)
                break;
            }
            Go("g");
        }

        static void Do(string what)
        {
            var m = MenuScreen.Instance;
            if (what == "spin") m?.SpinNow();
            else if (what.StartsWith("card:", StringComparison.Ordinal)) m?.ParkGo(what.Substring(5));
            else if (what.StartsWith("deals:", StringComparison.Ordinal) && ShopScreen.Current?.Shop != null)
            {
                ShopScreen.Current.Shop.GoTab("deals");
                ShopScreen.Current.Shop.Find = what.Substring(6);
            }
        }

        bool Is(string what)
        {
            var m = MenuScreen.Instance;
            if (m == null) return false;
            var hs = m.House;
            switch (what)
            {
                case "left": return m.Where != MenuView.Place.Home || m.Busy;
                case "park": return m.ParkSettled;
                case "game": return m.Busy;
                case "shop": return ShopScreen.Current != null && ShopScreen.Current.Settled && ShopScreen.Current.Shop != null;
                case "find": return ShopScreen.Current?.Shop?.FindBox != null;
                case "daily": return m.DailyUp;
                case "page": return m.PageUp;
                case "house": return hs != null && hs.Settled;
                case "map": return hs != null && hs.MapUp;
                case "drawer": return hs != null && (hs.DrawerOpen || hs.CatalogOpen);
                case "catalog": return hs != null && hs.CatalogOpen;
            }
            if (what.StartsWith("card:", StringComparison.Ordinal)) return m.ParkAt(what.Substring(5)) && m.ParkSettled;
            if (what.StartsWith("room:", StringComparison.Ordinal)) return hs != null && hs.Settled && !hs.MapOpen && hs.Room == what.Substring(5);
            return false;
        }

        // nothing over the screen meanwhile (something's opening)
        void Clear()
        {
            var v = _view;
            _allow = Nothing; _point = null;
            v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, v.GuideRight); v.Picture(null); v.Choice(null, null);
        }

        bool _hid, _gaveCoins;
        double _lostAt, _choseAt;
        int _top;   // the coins to give (the house's task)

        void EnterGuide(string ph)
        {
            var v = _view;
            switch (ph)
            {
                // the start's last part: Characters by its pictures and the first task (the guide "squad")
                case "chars":
                    Save(3, null);
                    _guide = Guides.Of("squad"); _step = 9; _gi = -1;
                    NextStep();
                    break;
                // Squish Time left: the park's other games, dark till their levels
                case "more":
                    _allow = Nothing;
                    MenuScreen.Instance?.ParkGo("sort");
                    v.Dim(false); v.Light(null); v.Hand(null, null); v.ShowGuide(true, false);
                    v.Say("There are *many games* here! *Level up* to open more.");
                    break;

                case "g-ask":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.Picture(null); v.ShowGuide(true, true);
                    v.Say(_guide.Ask, false, true);
                    v.Choice("Show me", "Later");
                    Audio.Snd.Play("sd_levelUp");
                    break;
                case "g-yes": case "g-no": break;   // (the button's press seen first)
                case "cat-go": Clear(); break;       // (bought before, not in its place yet: the Catalog's way to it)

                case "g":
                {
                    var s = _guide.Steps[_gi];
                    _hid = false; _lostAt = _clock.Now;
                    v.Choice(null, null);
                    if (s.Kind == "wait") { Clear(); break; }
                    var b = PointAt(s.At);
                    bool right = s.Pic != null || !b.HasValue || b.Value.Cx < _w / 2;
                    if (s.Kind == "tap") Point(s.At, true);
                    else { _allow = Nothing; _point = null; v.Light(b); v.Hand(null, null); }
                    v.Dim(true); v.ShowGuide(true, right);
                    if (s.Pic != null) v.Picture(s.Pic, 1160, 560); else v.Picture(null);
                    v.Say(s.Say, s.Kind == "tell", s.Pic != null);
                    break;
                }

                // level 2: hooray, and home to Cribfluf
                case "lv2":
                    _allow = Nothing;
                    Audio.Snd.Play("sd_levelUp");
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true); v.Goal(null, 0, 1);
                    v.Say("Hooray, *level 2*! Now *Cribfluf* is open. Let's go and see it!");
                    break;
                case "h-hi":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true);
                    v.Say("Welcome to *Cribfluf*, your squad's very own house! This is the *living room*.", true, true);
                    ScreenHost.DecodeAhead(new[] { TutorialView.ArrowPic, TutorialView.ToolsPic });
                    break;
                case "h-arrow":
                    v.Picture(TutorialView.ArrowPic, 1160, 560);
                    v.Say("See this *arrow*? Tap it and your *tools* slide up!", true, true);
                    break;
                case "h-tools":
                    v.Picture(TutorialView.ToolsPic, 1160, 560);
                    v.Say("The *Catalog* has new things to buy. *Renovate* lets you move and change them!", true, true);
                    break;
                case "h-task":
                {
                    // (enough for three of the cheapest: 30 + 45 + 70)
                    var hs = MenuScreen.Instance?.House;
                    _top = hs?.Coins == null ? 0 : (int)Math.Max(0, Math.Ceiling(DecorCoins - hs.Coins()));
                    v.Picture(null);
                    v.Say("Your turn! *Decorate* your living room with *3 new things*." + (_top > 0 ? " Here are *" + _top + " coins* to start!" : ""), true, true);
                    v.Goal(DecorText, hs?.BoughtFor("living") ?? 0, DecorOf, true);
                    break;
                }
                case "liv-done":
                    _allow = Nothing;
                    Audio.Snd.Play("sd_levelUp");
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true); v.Goal(DecorText, DecorOf, DecorOf, true);
                    v.Say("Wow, it looks *amazing*! Next task: *reach level 3* and your *kitchen* opens. Play games to earn *XP*!", true, true);
                    break;
                case "i-coins":
                {
                    _allow = Nothing; _gaveCoins = true;
                    var hs = MenuScreen.Instance?.House;
                    _top = hs?.Coins == null ? 0 : (int)Math.Max(0, Math.Ceiling(Cur.cost - hs.Coins()));
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true);
                    v.Say("You're a few coins short. Here, take *" + _top + " coins*!", true, true);
                    break;
                }
                case "k-end":
                    _allow = Nothing;
                    v.Dim(true); v.Light(null); v.Hand(null, null); v.ShowGuide(true, true); v.Goal(null, 0, 1);
                    v.Say("Yum! Feed your squad whenever a *Food* bar gets low.", true, true);
                    break;
            }
        }

        void StepGuide(bool tap)
        {
            var v = _view;
            var m = MenuScreen.Instance;
            switch (_ph)
            {
                case "more": if (tap && Since > 500) Go("home"); break;
                case "g-ask":
                    if (!tap || Since < 400) break;
                    for (int i = 0; i < 2; i++)
                        if (v.ChoiceBox(i).Contains(_tapDp.x, _tapDp.y)) { v.Pick(i); _choseAt = _clock.Now; Go(i == 0 ? "g-yes" : "g-no"); break; }
                    break;
                case "g-yes":
                    if (_clock.Now - _choseAt < 300) break;
                    v.Choice(null, null);
                    if (_guide.Own != null) Go("crib"); else NextStep();
                    break;
                case "g-no": if (_clock.Now - _choseAt > 300) Finish(true); break;

                case "g":
                {
                    var s = _guide.Steps[_gi];
                    if (s.Kind == "tell")
                    {
                        if (s.At != null && v.Lit == null && PointAt(s.At) is TutBox lb) v.Light(lb);   // (it comes in: lit once it's there)
                        if (tap && Since > 400) NextStep();
                        break;
                    }
                    if (Is(s.Done)) { NextStep(); break; }
                    bool there = s.Kind == "tap" && PointAt(s.At).HasValue;
                    if (there)
                    {
                        if (_hid) Enter("g");   // (it didn't open: asked again)
                        else { Follow(); Nudge(); }
                        _lostAt = _clock.Now;
                    }
                    else
                    {
                        if (!_hid && _clock.Now - _lostAt > 200) { _hid = true; var at = _point; Clear(); _point = at; }
                        if (_clock.Now - _lostAt > LostMs) Finish(true);
                    }
                    break;
                }

                case "lv2":
                    if (!tap || Since < 500 || m == null) break;
                    Go(SquishSquad.Games.Squish.SquishTime.Current != null ? "back" : m.Where == MenuView.Place.Park ? "home" : "crib");
                    break;
                case "h-hi": if (HouseGone()) break; if (tap) Go("h-arrow"); break;
                case "h-arrow": if (HouseGone()) break; if (tap && Since > 500) Go("h-tools"); break;
                case "h-tools": if (HouseGone()) break; if (tap && Since > 500) Go("h-task"); break;
                case "h-task":
                    if (HouseGone()) break;
                    if (tap && Since > 400) { if (_top > 0) m.House.Earn?.Invoke(_top); Finish(); }
                    break;
                case "liv-done": if (HouseGone()) break; if (tap && Since > 500) Finish(); break;
                case "i-coins":
                    if (HouseGone()) break;
                    if (tap && Since > 400) { if (_top > 0) m.House.Earn?.Invoke(_top); ItemNext(); }
                    break;
                case "cat-go": if (HouseGone()) break; ItemNext(); break;
                case "k-end": if (HouseGone()) break; if (tap && Since > 400) Finish(); break;
            }
        }

        // ---- the tasks' bar -----------------------------------------------------------------------------------------------------
        const int DecorOf = 3, DecorCoins = 145;
        const string DecorText = "Decorate your living room";
        const double TaskMenuMs = 7000;
        bool _tasking;
        string _tLabel;      // the task shown now (null: none)
        double _tNow, _tOf, _menuAt = -1;
        float _tY;
        bool _tHand;

        static bool DecorateOn(IDictionary<string, object> p, int level) => level == Unlocks.House && !Pending(p, "house") && !_laterNow.Contains("house") && Pending(p, "deco");
        static bool InLiving(SquishSquad.House.View.HouseScreen hs) => hs != null && hs.Settled && hs.Room == "living" && !hs.CatalogOpen && !hs.MapOpen && !hs.UnlockUp;

        // what the player is to do now, where they are
        void LookTask()
        {
            _tLabel = null; _tHand = false;
            var m = MenuScreen.Instance;
            if (m == null || PerfLab.Tut >= 0 || m.LevelUpOpen || LevelUpScreen.Up || InGame(m)) { _menuAt = -1; return; }
            var p = CharactersPageLink.Get()?.Profile;
            if (!TutorialSteps.GuidesOn(p)) return;
            double pxp = HudValues.PxpOf(p);
            int level = HudValues.PlayerLevel(pxp).level;
            bool home = m.TutorialCanStart;
            if (!home) _menuAt = -1; else if (_menuAt < 0) _menuAt = NowMs;
            if (level > Unlocks.House || Pending(p, "squad")) return;
            if (level == Unlocks.House && DecorateOn(p, level))
            {
                if (!InLiving(m.House)) return;
                _tLabel = DecorText; _tNow = m.House.BoughtFor("living"); _tOf = DecorOf; _tY = 8;
                _tHand = _tNow == 0 && !m.House.DrawerOpen;
                return;
            }
            if (level == Unlocks.House && Pending(p, "house")) return;
            // (the level's bar: in Squish Time all along while it's the way to level 2; on the menu for a moment each visit)
            var sq = SquishSquad.Games.Squish.SquishTime.Current;
            bool squishing = level == 1 && sq != null && sq.Idle;
            if (!squishing && !(home && NowMs - _menuAt < TaskMenuMs)) return;
            double from = HudValues.XpToReach(level);
            _tLabel = level == 1 ? "Reach level 2" : "Reach level 3";
            _tNow = Math.Floor(pxp - from); _tOf = HudValues.XpToReach(level + 1) - from; _tY = squishing ? 8 : 58;
        }

        void ShowTask()
        {
            if (_tLabel == null) { _view.Goal(null, 0, 1); _view.Hand(null, null); return; }
            _view.Goal(_tLabel, _tNow, _tOf, true, _tY);
            var b = _tHand ? _tabBox : null;
            _view.Hand(b?.Cx, b?.Cy);
        }
        TutBox? _tabBox;
    }
}
