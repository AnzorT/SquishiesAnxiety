// The Squad House screen (HOUSE_PORT_PLAN.md stages 2-3): the room (HouseRoomView: the base and each piece in layers)
// in the 852 x 393 frame scaled to the screen's width, the camera easing between rooms, the squad (HouseCreatures +
// HouseSquadView: walking about, sorted between the pieces, tapped to select, sent by a floor tap, carried through a
// door), the bottom drawer (its tab opens and closes it; RENOVATE opens Renovate: HouseEditView, stage 6; CATALOG the
// Catalog: HouseShopView, stage 7, its coins through Coins / Spend) and the toasts,
// as Squad House v6.dc.html; the save every 5 s and on each room change (OnSave); the house map (HouseMapView, stage 8:
// its button top-left in each room).
//
//   var s = HouseScreen.Create(parent, houseJson, level, ownedRosterIds);   s.OnExit = ...;   (Android's back leaves)
using System;
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Vector;
using UnityEngine;

namespace SquishSquad.House.View
{
    public sealed class HouseScreen : MonoBehaviour
    {
        public Action OnExit;
        /// <summary>Called with the save's JSON after each change the page saves (the room entered).</summary>
        public Action<string> OnSave;
        /// <summary>The app's wallet for the Catalog: the coins now, and spending them (false: not enough).</summary>
        public Func<double> Coins = () => 0;
        public Func<double, bool> Spend = n => false;

        HouseRoomView _room;
        HouseCreatures _sim;
        HouseSquadView _squad;
        HouseEditView _edit;
        HouseShopView _shop;
        HouseMapView _map;
        HouseMovieView _movie;
        HouseClubView _club;
        HouseBeachView _beach;
        HouseVacView _vac;
        bool _dirty;
        string _press; double _pressX, _pressY; bool _moved;
        double _saveAt;
        readonly HouseCamera _cam = new HouseCamera();
        HouseHud _hud;
        UiPiece _tab, _arrow, _panel, _toast;
        string _toastDrawn;
        Camera _camera;
        float _w, _h, _k;
        string _json, _start;
        int _level;
        IList<int> _owned;
        bool _down;
        Vector2 _downAt;

        public static HouseScreen Create(Transform parent, string houseJson, int level, IList<int> ownedRosterIds, string room = "living")
        {
            var go = new GameObject("HouseScreen");
            go.transform.SetParent(parent, false);
            var s = go.AddComponent<HouseScreen>();
            s._json = houseJson; s._level = level; s._owned = ownedRosterIds ?? new List<int>(); s._start = room;
            return s;
        }

        /// <summary>The house for the app's player: their creatures by key (the menu's squad).</summary>
        public static HouseScreen Create(Transform parent, string houseJson, int level, IEnumerable<string> ownedKeys, string room = "living")
        {
            var s = Create(parent, houseJson, level, (IList<int>)null, room);
            s._ownedKeys = ownedKeys != null ? new List<string>(ownedKeys) : null;
            return s;
        }
        List<string> _ownedKeys;
        /// <summary>The menu's creature (the one in use): it plays the yard games.</summary>
        public string PlayerKey;
        /// <summary>The creatures the player owns as the menu knows them now (null: the ones this screen was made with).
        /// (2026-12-08, the user: the Sleepover listed squishies he didn't own and one that isn't out: the house is made
        /// behind the menu, sometimes before the profile arrives, and then it kept the offline demo's 18.)</summary>
        public Func<List<string>> OwnedNow;
        /// <summary>Who may play the room games (the Sleepover's picker, the feeding game, the yard games): owned now,
        /// out (config/roster) and not a tall hero (RosterConfig.InGames; an owned season-pass creature may); none: the
        /// menu's creature.</summary>
        List<string> GameSquad()
        {
            List<string> l = null;
            try { l = OwnedNow?.Invoke(); } catch (Exception) { }
            l ??= _ownedKeys;
            var r = new List<string>();
            if (l != null) foreach (var k in l) if (!string.IsNullOrEmpty(k) && !r.Contains(k) && SquishSquad.Screens.RosterConfig.InGames(k, true)) r.Add(k);
            if (r.Count == 0) r.Add(PlayerKey ?? "mittens");
            return r;
        }
        const string MoviesKey = "squish.house.movies";

        double Now => Time.unscaledTimeAsDouble * 1000;

        // ---- the opening. By itself (the dev menu, no trip): built whole as it starts. From the menu (Behind, before its first
        // frame: 2026-11-30): built a part a frame, hidden, while "Heading home" is up, its data read and its squad's simulation
        // started on the room's thread, its room drawn as a room entered is; Prepared says it's there, Reveal shows it. It was
        // one frame of 0.9-1.0 s of the A15 after the flight in.
        public bool Behind;
        public Action Prepared;
        IEnumerator<bool> _starting;
        bool _revealed;
        void Start()
        {
            SquishSquad.House.HouseGames.Cached();   // (config/hiddenGames as last read, on the main thread: PlayerPrefs)
            if (SquishSquad.App.PerfLab.HideGames != null) SquishSquad.House.HouseGames.Test(SquishSquad.App.PerfLab.HideGames);   // (hidegames=: testing)
            _starting = Starting(Behind);
            if (Behind) return;
            using (SquishSquad.App.PerfLog.Span("open: house start")) while (_starting.MoveNext()) { }
            _starting = null; _revealed = true;
        }
        /// <summary>Shows the house built behind another screen: its camera on, the trip in.</summary>
        public void Reveal()
        {
            if (_revealed) return;
            _revealed = true;
            if (_starting != null) { while (_starting.MoveNext()) { } _starting = null; }   // (not done: waited for)
            Show(true);
            _fillT0 = Now; _saveAt = Now + 5000;
            _sim.Freeze(Now);
            Fill(Now);
            _stage?.Close(); _stage = null;
        }
        void Show(bool on)
        {
            _camera.enabled = on;
            if (_world != null) _world.gameObject.SetActive(on);
            if (!on) return;
            // (2026-11-28) the menu's camera off while the house is up: it sits where this one does (MenuScreen.FitCamera:
            // the same place and size), saw the same house and drew all of it every frame for this camera to draw over
            // (and under the yard games, the room for theirs to clear); on again when the house closes
            _menuCam = transform.parent != null ? transform.parent.Find("MenuCamera")?.GetComponent<Camera>() : null;
            if (_menuCam != null && _menuCam.enabled) _menuCam.enabled = false; else _menuCam = null;
        }
        Transform _world;
        PieceStage _stage;
        // (PerfLog: the start's parts, each from the last lap)
        long _lap;
        void Lap(string what) { SquishSquad.App.PerfLog.Add(what, _lap); _lap = SquishSquad.App.PerfLog.Mark(); }
        IEnumerator<bool> Starting(bool behind)
        {
            _lap = SquishSquad.App.PerfLog.Mark();
            // the frame: the screen at the scale that fits 852 x 393 in it, the room in its middle (patches.mjs, app/menu.js
            // houseBox: on a taller screen more floor and ceiling show, on a wider one more of the side walls)
            _w = Screen.width; _h = Screen.height; _k = Math.Min(_w / 852f, _h / 393f);
            HouseFrame.MX = (_w / _k - 852) / 2; HouseFrame.MY = (_h / _k - 393) / 2;
            HouseCreatures.HoverNone = Application.isMobilePlatform;   // (the map's rooms don't light up under a finger)
            _camera = gameObject.AddComponent<Camera>();
            _camera.orthographic = true;
            _camera.orthographicSize = _h / 2f;
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = new Color32(0xf6, 0xea, 0xd8, 0xff);
            _camera.nearClipPlane = -10; _camera.farClipPlane = 10;
            _camera.allowHDR = false; _camera.allowMSAA = false;   // (as the menu's: no float or multisampled screen to draw into and copy out)
            transform.localPosition = new Vector3(_w / 2f, -_h / 2f, -5f);
            var world = _world = new GameObject("world").transform;
            world.SetParent(transform.parent, false);
            world.localPosition = new Vector3((float)(HouseFrame.MX * _k), (float)(-HouseFrame.MY * _k), 0);
            Show(!behind);
            if (behind) _stage = new PieceStage(world);   // (its pictures drawn a few a frame: PieceStage)
            _room = world.gameObject.AddComponent<HouseRoomView>();
            if (SquishSquad.App.PerfLab.HouseAll) _level = Math.Max(_level, 30);   // (measuring: every built room open)
            _hit = new List<HouseRoomView.Piece>();
            var walkJson = HouseRoomView.Res("walk");
            var season = SquishSquad.Menu.MenuState.Season;
            bool saveAsked = false, entered = false; JObj movies = null;
            void Sim()
            {
                _sim = new HouseCreatures(_room.Save, new HouseWalk(walkJson));
                _sim.SetMoves(walkJson);
                _sim.Toast = t => { if (t == "Not enough coins") SquishSquad.App.Tutorial.Note("coins"); if (_hud != null) Toast(t); };
                _sim.WeatherNow = () => season;   // (today's weather: config/weather, else the month)
                _sim.HasFront = id => _room.Fronts.TryGetValue(id, out var f) && f;
                _sim.Saved = () => { if (entered) Save(); else saveAsked = true; };
                _sim.RoomChanged = () => _dirty = true;   // (drawn at the frame's end: BeginDrawing)
                _sim.VarChanged = id => _dirty = true;   // (setVar: the page re-renders, a fridge open, a stove on, a TV's picture)
            }
            if (!behind)
            {
                _room.Load(_json, _level, _owned, _start, _ownedKeys);
                Lap("house: start load");
                Sim();
                _sim.Init(Now, _start);
                Lap("house: start squad sim");
            }
            else
            {
                // the data's texts (the biggest a few MB): loaded a file at a time, taken apart on the room's thread with the save
                // and the squad's simulation (its first drawings made by the rig's realm: __house.init)
                SquishSquad.Creatures.NativeRig.Ready();
                var texts = new Dictionary<string, byte[]>();
                foreach (var n in DataFiles)
                {
                    var ask = Resources.LoadAsync<TextAsset>("House/" + n);
                    while (!ask.isDone) yield return true;
                    var ta = ask.asset as TextAsset;
                    if (ta == null) continue;
                    texts[n] = ta.bytes; Resources.UnloadAsset(ta);
                    yield return true;
                }
                bool done = false; Exception failed = null; double at = Now;
                HouseRoomView.Work(() =>
                {
                    try
                    {
                        string Text(string n) => texts.TryGetValue(n, out var b) ? Utf8(b) : null;
                        _room.Load(_json, _level, _owned, _start, _ownedKeys, Text);
                        Sim();
                        _sim.Init(at, _start);
                        bool drawings = HouseDraw.On;
                        if (texts.ContainsKey("movies")) movies = HouseJson.Parse(Text("movies")) as JObj;
                    }
                    catch (Exception e) { failed = e; }
                    System.Threading.Thread.MemoryBarrier();
                    done = true;
                });
                while (!System.Threading.Volatile.Read(ref done)) yield return true;
                if (failed != null)
                {
                    Debug.LogWarning("[House] opening: " + failed);
                    _room.Load(_json, _level, _owned, _start, _ownedKeys); Sim(); _sim.Init(Now, _start);
                }
                _lap = SquishSquad.App.PerfLog.Mark();
            }
            _sim.WeatherNow = () => SquishSquad.Menu.MenuState.Season;
            // a friend the player sent to a bath, a meal, bed, the dance floor, the TV or play: the Crib's daily challenges
            // (2026-12-15: App/DailyProgress; its pop-up over the house: App/DailyPopup). Set here, on the main thread, after
            // the sim's made (maybe on the room's thread): the sim ticks on this one, and so calls it here.
            _sim.OnCare = (ev, c) => SquishSquad.App.DailyProgress.Note(ev);
            _sfx = new HouseSfx(_sim);
            _room.Sim = _sim;
            _squad = new HouseSquadView(world, _sim, _k) { Stands = () => _room.Busy || _entering || (_map != null && _map.Working) };
            if (!behind)
            {
                _room.Draw(852 * _k, 393 * _k);
                _cam.Set(_room.RoomK, Now, false);
                _room.SetCamera(_cam.K(Now));
                Lap("house: start room");
            }
            else
            {
                _room.ItemsOpacity(0);
                _dirty = false;
                _room.Begin(852 * _k);
                while (!_room.Ready) { _room.Step(); if (!_room.Ready) yield return true; }
                _room.Put();
                _cam.Set(_room.RoomK, Now, false);
                _room.SetCamera(_cam.K(Now));
                // (the squad, mounted one after another meanwhile)
                _squad.Begin();
                yield return true;
                _lap = SquishSquad.App.PerfLog.Mark();
            }
            _saveAt = Now + 5000;

            var hud = HouseRoomView.Res("hud");
            _hud = new HouseHud(hud);
            _tab = Piece("hud tab", 31001, "tab");
            _arrow = Piece("hud arrow", 31002, "arrow");
            _panel = Piece("hud panel", 31000, "panel");
            Lap("house: start hud");
            if (behind) { yield return true; _lap = SquishSquad.App.PerfLog.Mark(); }
            _edit = new HouseEditView(world, _sim, _k, HouseRoomView.Res("edit")) { Toast = Toast, Pic = n => HouseDraw.Pics.TryGetValue(n, out var rt) ? rt : HouseRoomView.Res("pics/" + n) };
            Lap("house: start edit");
            if (behind) { yield return true; _lap = SquishSquad.App.PerfLog.Mark(); }
            _shop = new HouseShopView(world, _sim, _k, HouseRoomView.Res("shop")) { Pic = n => HouseDraw.Pics.TryGetValue(n, out var rt) ? rt : HouseRoomView.Res("pics/" + n) };
            Lap("house: start shop");
            if (behind)
            {
                // (the Catalog's and Renovate's pictures' texts, a few a frame: opening them loaded them all in one)
                int texts2 = 0;
                foreach (var n in _shop.Texts()) { HouseRoomView.Keep(n); if (++texts2 % 4 == 0) yield return true; }
                foreach (var n in _edit.Texts()) { HouseRoomView.Keep(n); if (++texts2 % 4 == 0) yield return true; }
                yield return true; _lap = SquishSquad.App.PerfLog.Mark();
            }
            _sim.Coins = () => Coins(); _sim.Spend = n => Spend(n);
            _sim.GoRoom = room => Enter(room, null, null, Now);
            _map = new HouseMapView(world, _sim, _k, HouseRoomView.Res("map"), HouseRoomView.Res("map-bits"), HouseRoomView.Res("map-template")) { Toast = Toast, OnGather = OpenGather };
            Lap("house: start map");
            if (behind) { yield return true; _lap = SquishSquad.App.PerfLog.Mark(); }
            _sim.GoRoomWith = (room, c) => { Enter(room, c, null, Now); _veilHeld = true; };   // (from the map: the room comes up under the cream veil)
            // the Movie Room's movies, and where each was left (the page keeps them in localStorage: on the device here)
            var mvj = movies == null ? HouseRoomView.Res("movies") : null; JObj mvo = movies ?? (mvj != null ? (JObj)HouseJson.Parse(mvj) : null); if (mvo != null) _sim.Movies = mvo.Arr("list").ConvertAll(o => (JObj)o);
            try { var mp = (JObj)HouseJson.Parse(PlayerPrefs.GetString(MoviesKey, "{}")); _sim.MoviePick = mp.Str("pick"); if (mp.Obj("pos") is JObj pos) foreach (var k2 in pos.Keys) _sim.MoviePos[k2] = pos.Num(k2); } catch (Exception) { }
            _sim.MoviesChanged = () => { var pos = new JObj(); foreach (var kv in _sim.MoviePos) pos[kv.Key] = kv.Value; PlayerPrefs.SetString(MoviesKey, HouseJson.Stringify(new JObj { ["pick"] = _sim.MoviePick, ["pos"] = pos })); };
            Lap("house: start movies");
            if (behind) { yield return true; _lap = SquishSquad.App.PerfLog.Mark(); }
            _movie = new HouseMovieView(_room, _sim, _k, mvo?.Obj("icons"));
            _club = new HouseClubView(_room, _sim);
            _beach = new HouseBeachView(_room, _sim, _k); _sim.BeachHooks();
            _vac = new HouseVacView(_room, _sim, _k);
            Lap("house: start movie, club, beach, vac");
            if (behind) { yield return true; _lap = SquishSquad.App.PerfLog.Mark(); }
            // the page's toast is z-index 1100, over the Catalog and the map (1000): a BUY's "Not enough coins" shows over
            // the Catalog (it was drawn under it, so a refused BUY looked like nothing happened). (32600: sortingOrder is
            // 16 bits, the 34000 it had wrapped to a negative and put it under the room, 2026-11-27)
            _toast = UiPiece.Create(world, "toast", 32600);
            _toast.Opacity = 0;
            _sim.ClubNew = g => { var l = SquishSquad.House.HouseClub.NewList(PlayerPrefs.GetString(SquishSquad.House.HouseClub.NewKey, "")); if (!l.Contains(g)) l.Add(g); PlayerPrefs.SetString(SquishSquad.House.HouseClub.NewKey, SquishSquad.House.HouseClub.NewStore(l)); _clubNewN = -1; _clubOpenAt = -1; };
            _sim.BedroomNew = () => { PlayerPrefs.SetInt(SquishSquad.House.HouseBedroom.NewKey, 1); _sleepNewOn = true; _sleepOpenAt = -1; };
            _sim.YardNew = id => { var a = YardNewList(); if (!a.Contains(id)) a.Add(id); PlayerPrefs.SetString(YardNewKey, HouseJson.Stringify(a.ConvertAll(x => (object)x))); _yardNewN = -1; };
            _sim.GameUnlocked = u => ShowUnlock(u);
            // the achievements (2026-12-11): what's done in the house counted (Screens/Achievements/Achieve), and what the
            // save already holds (bought before they were counted) counted once
            _sim.Did = what => { SquishSquad.Screens.Achieve.House(what); if (what.StartsWith("buy.", StringComparison.Ordinal)) AchFromSave(); };
            AchFromSave();
            SquishSquad.Screens.Achieve.House("visit." + _sim.S.Cur);
            entered = true;
            if (saveAsked) Save();
            if (behind)
            {
                // everything drawn once while it's hidden: what's over the room, the squad
                double n0 = Now, k0 = _cam.K(n0);
                _edit.SetCamera(k0); _edit.Update(n0); _shop.Update(n0); _map.Update(n0, true); _movie.Update(n0);
                DrawChrome(n0);
                Lap("house: start first pictures");
                while (true) { bool drawn = _stage.Step(); if (drawn && _squad.Ready) break; yield return true; }
                _squad.Put();
                _squad.Update(k0, n0);
                _room.ItemsOpacity(0); _squad.Mounted = 0;
                while (!_stage.Step()) yield return true;
                _stage.Close(); _stage = null;
            }
            _fillT0 = Now;   // (the trip in: the bare room first, the furniture, then the creatures one by one)
            if (SquishSquad.App.PerfLab.HouseSel && _sim.Vis.Count > 0 && _sim.Sel == null) _sim.TapCreature(0, Now);   // (housesel=1: measuring)
        }
        static readonly string[] DataFiles = { "catalog", "house-cat", "house-pieces", "shells", "tex", "edit", "shop", "movies" };
        // a TextAsset's bytes as its text gives them (UTF-8, its byte order mark left out)
        static string Utf8(byte[] b) => b.Length >= 3 && b[0] == 0xEF && b[1] == 0xBB && b[2] == 0xBF ? System.Text.Encoding.UTF8.GetString(b, 3, b.Length - 3) : System.Text.Encoding.UTF8.GetString(b);

        UiPiece Piece(string name, int order, string id)
        {
            var p = UiPiece.Create(_room.transform, name, order);
            var r = _hud.Pieces[id];
            p.SetSvg(HouseRoomView.Res("hud/" + id), (float)r.W, (float)r.H, 12);
            return p;
        }

        JObj Shell() => new RoomModel(_room.Save).ShellOf(_room.Save.Cur);

        // frame px -> UiPiece's dp (the frame is scaled to the screen's width)
        Affine Frame => Affine.ScaleBy(_k / UiPiece.PxPerDp, _k / UiPiece.PxPerDp);

        // the backyard's YARD GAMES button (webgame/app/games.js ensureBtn, tick: the menu's gold tab at the house box's top
        // right, right 22 px, top 14 px; in the backyard when no map, Catalog, Renovate, detail or party is up) and its NEW
        // badge (a game bought since the Yard Games were last opened, pulsing 1 -> 1.14 over 1.4 s), both cut from the
        // menu's page by tools/unity/house/export-hud.mjs; it opens the yard games' page over the house (Games/Yard/View)
        SquishSquad.Games.Yard.View.YardScreen _yard; UiPiece _yardBtn, _yardNew;
        const string YardNewKey = "squishsquad.yard.new.v1";   // (games.js NEWK: the games bought, until the page is seen)
        static List<string> YardNewList()
        {
            var a = new List<string>();
            try { if (HouseJson.Parse(PlayerPrefs.GetString(YardNewKey, "[]")) is List<object> l) foreach (var o in l) if (o is string id) a.Add(id); } catch (Exception) { }
            return a;
        }
        // (the badge counts the shown games only: config/hiddenGames, HouseGames)
        static int YardNewShown() => YardNewList().FindAll(id => !SquishSquad.House.HouseGames.Hidden("backyard", id)).Count;
        // (2026-12-08: a room's game button goes when config/hiddenGames hides its games: House/HouseGames)
        bool YardBtnOn => !_entering && _sim.S.Cur == "backyard" && !_sim.Map && !_sim.Shop && !_sim.Edit && _sim.Det == null && !_sim.Party && !SquishSquad.House.HouseGames.AllHidden("backyard");
        // the kitchen's FEED button (2026-11-30: the kitchen feeding game, Games/Feed): where the Yard Games button sits in
        // the backyard, the same size, in the kitchen
        SquishSquad.Games.Feed.FeedScreen _feed; UiPiece _feedBtn;
        bool FeedBtnOn => !_entering && _sim.S.Cur == "kitchen" && !_sim.Map && !_sim.Shop && !_sim.Edit && _sim.Det == null && !_sim.Party && !SquishSquad.House.HouseGames.Hidden("kitchen", "feed") && HouseFood.FeedOpen(_sim.S);   // (2026-12-16: a fridge bought)
        bool OnFeedBtn(double fx, double fy) { var b = YardBox(); return FeedBtnOn && b != null && fx >= b[0] && fx <= b[0] + b[2] && fy >= b[1] && fy <= b[1] + b[3]; }
        void DrawFeedBtn()
        {
            var y = _hud.Yard; if (y == null) return;
            if (_feedBtn == null)
            {
                float w = (float)y.Snap[2], h = (float)y.Snap[3];
                var st = new TextStyle { Font = "Fredoka_700Bold", Size = 16, Color = "#6b3b12", LineHeight = 19, LetterSpacing = 0.8f };
                var u = new UiSvg(w, h).Box(0, 0, w, h, new BoxStyle
                {
                    Gradient = new[] { "#fff1b0", "#ffd650", "#f6a524", "#ffc84a" }, GradientStops = new[] { 0f, 0.4f, 0.76f, 1f }, Radius = 999,
                    BorderWidth = 2.5f, BorderColor = "#8a4a06", Shadows = new[] { new Shadow("rgba(138,74,6,0.45)", 0, 3, 5) },
                });
                u.Text("FEED SQUAD", 0, (h - 19) / 2, st, w, 0.5f);
                _feedBtn = UiPiece.Create(_room.transform, "feed button", 30990);
                _feedBtn.SetSvg(u.Markup, w, h, 12);
            }
            var b = YardBox();
            _feedBtn.Visible = FeedBtnOn;
            if (!FeedBtnOn) return;
            var press = HeldShrink("feedbtn", b[0] + b[2] / 2, b[1] + b[3] / 2);
            _feedBtn.Transform = Frame * press * Affine.Translate(b[0] + y.Snap[0], b[1] + y.Snap[1]);
        }
        string NameOf(string key)
        {
            foreach (var r in _room.Save.D.Roster) if (r.Str("key") == key) { var n = r.Str("name"); if (!string.IsNullOrEmpty(n)) return n; }
            return string.IsNullOrEmpty(key) ? key : char.ToUpperInvariant(key[0]) + key.Substring(1);
        }
        int _overGone = -1;
        void OpenFeed()
        {
            if (_feed != null || _yard != null || _sleep != null || _bath != null || ClubUp) return;
            Save();
            var squad = GameSquad();
            _feed = SquishSquad.Games.Feed.FeedScreen.Create(transform.parent, squad, PlayerKey, NameOf);
            // (the kitchen stays till the game is made: its creatures hold still under it then, as under the yard games)
            void FeedUp() { _camera.enabled = false; if (_feedBtn != null) _feedBtn.Visible = false; _squad.Freeze(true); }
            if (_feed.Up) FeedUp(); else _feed.OnUp = FeedUp;
            // (2026-12-08) the game's meter IS the house's hunger (the needs card's Food, WHO'S HUNGRY?'s order; 2026-12-01 it
            // was a meter of its own that also raised it), and its plates count the kitchen's food stock: a meal uses one
            // (House/HouseFood: bought in the Kitchen catalog's Food, each fridge opening its foods)
            _feed.MeterOf = k => _sim.NeedOf(k, "h");
            _feed.MeterSet = (k, v) => _sim.RaiseNeed(k, "h", v - _sim.NeedOf(k, "h"));
            var S = _room.Save;
            _feed.CountOf = f => HouseFood.Count(S, f);
            _feed.OpenOf = f => HouseFood.Open(S, f) || HouseFood.Count(S, f) > 0;   // (2026-12-16: one given, the tutorial's fish, is eaten before its fridge)
            _feed.Used = f => { HouseFood.Use(S, f); SquishSquad.App.DailyProgress.Note("feed"); };   // (and a friend fed: the Crib's daily "Feed N friends")   // (written with the house's next save: every 5 s, and on the way out)
            _feed.StockVersion = () => HouseFood.Version;
            _feed.FoodName = HouseFood.NameOf;
            _feed.LockText = f =>
            {
                var fr = HouseFood.FridgeFor(S, HouseFood.TierOf(f));
                return HouseFood.NameOf(f) + ": buy the " + (fr != null ? S.D.ShortName(fr) : "next fridge") + (fr != null ? " (Lv " + ((int)fr.Num("lv")).ToString(System.Globalization.CultureInfo.InvariantCulture) + ")" : "") + " to unlock";
            };
            _feed.OnExit = () => { _overGone = Time.frameCount; _feed?.Close(); _feed = null; if (_camera != null) _camera.enabled = true; _squad?.Freeze(false); Save(); };   // (the food eaten kept)
        }
        // the bedroom's BEDROOM GAMES button (2026-12-01, the user: the bedroom's button top right opens the bedroom's
        // games, as the backyard's opens the yard games): where the Yard Games and FEED SQUAD buttons sit, as wide as its
        // words need (its right edge kept); gold once a bed is bought (Shh! Sleepover open: HouseBedroom), grey with a
        // padlock before (it still opens the page, whose card says what to buy); NEW (pulsing, as YARD GAMES') from the
        // first bed bought until the page is opened. It opens Games/Sleep/SleepScreen over the house.
        SquishSquad.Games.Sleep.SleepScreen _sleep; UiPiece _sleepBtn, _sleepNew; bool? _sleepBtnOpen, _sleepNewOn; double _sleepBtnW, _sleepOpenAt = -1; bool _sleepOpen;
        bool SleepBtnOn => _sim.S.Cur == "bedroom" && !_sim.Map && !_sim.Shop && !_sim.Edit && _sim.Det == null && !_sim.Party && !SquishSquad.House.HouseGames.Hidden("bedroom", SquishSquad.House.HouseBedroom.Game);
        double[] SleepBox() { var y = _hud.Yard; if (y == null) return null; double w = Math.Max(y.W, _sleepBtnW); return new[] { 852 + HouseFrame.MX - y.Right - w, y.Top - HouseFrame.MY, w, y.H }; }
        bool OnSleepBtn(double fx, double fy) { var b = SleepBox(); return SleepBtnOn && b != null && fx >= b[0] && fx <= b[0] + b[2] && fy >= b[1] && fy <= b[1] + b[3]; }
        void DrawSleepBtn(double now)
        {
            var y = _hud.Yard; if (y == null) return;
            // (whether a bed's bought: the catalog's rows looked through at most once a second, not every frame)
            if (now - _sleepOpenAt > 1000 || _sleepOpenAt < 0) { _sleepOpenAt = now; _sleepOpen = SquishSquad.House.HouseBedroom.SleepoverOpen(_room.Save) || SquishSquad.App.PerfLab.SleepOpen; }
            bool open = _sleepOpen;
            if (_sleepBtn == null) { _sleepBtn = UiPiece.Create(_room.transform, "bedroom games button", 30990); _sleepNew = UiPiece.Create(_room.transform, "bedroom games new", 30991); _sleepNew.SetSvg(HouseRoomView.Res("hud/yard-new"), (float)y.BadgeSnap[2], (float)y.BadgeSnap[3], 8); }
            if (_sleepBtnOpen != open)
            {
                _sleepBtnOpen = open;
                float h = (float)y.Snap[3];
                var st = new TextStyle { Font = "Fredoka_700Bold", Size = 15, Color = open ? "#6b3b12" : "#5d5560", LineHeight = 19, LetterSpacing = 0.6f };
                float tw = UiSvg.BoxWidth(SquishSquad.House.HouseBedroom.Button, st), pad = open ? 14 : 30, w = Math.Max((float)y.Snap[2], tw + 2 * pad);
                _sleepBtnW = w;
                var u = new UiSvg(w, h).Box(0, 0, w, h, new BoxStyle
                {
                    Gradient = open ? new[] { "#fff1b0", "#ffd650", "#f6a524", "#ffc84a" } : new[] { "#f4f1f2", "#d8d2d6", "#b9b1b6", "#cbc4c8" }, GradientStops = new[] { 0f, 0.4f, 0.76f, 1f }, Radius = 999,
                    BorderWidth = 2.5f, BorderColor = open ? "#8a4a06" : "#6f666c", Shadows = new[] { new Shadow(open ? "rgba(138,74,6,0.45)" : "rgba(60,50,58,0.45)", 0, 3, 5) },
                });
                if (!open) u.Raw($"<g transform=\"translate(9 {UiSvg.F(h / 2 - 9)}) scale(.75)\"><rect x=\"5\" y=\"11\" width=\"14\" height=\"10\" rx=\"2.5\" fill=\"#5d5560\"/><path d=\"M8 11V8a4 4 0 0 1 8 0v3\" fill=\"none\" stroke=\"#5d5560\" stroke-width=\"2.6\" stroke-linecap=\"round\"/></g>");
                u.Text(SquishSquad.House.HouseBedroom.Button, open ? 0 : 10, (h - 19) / 2, st, w, 0.5f);
                _sleepBtn.SetSvg(u.Markup, w, h, 12);
            }
            var b = SleepBox();
            _sleepBtn.Visible = SleepBtnOn;
            if (_sleepNewOn == null) _sleepNewOn = PlayerPrefs.GetInt(SquishSquad.House.HouseBedroom.NewKey, 0) == 1;   // (read once, then kept)
            bool isNew = SleepBtnOn && _sleepNewOn == true;
            _sleepNew.Visible = isNew;
            if (!SleepBtnOn) return;
            var press = HeldShrink("sleepbtn", b[0] + b[2] / 2, b[1] + b[3] / 2);
            _sleepBtn.Transform = Frame * press * Affine.Translate(b[0] + y.Snap[0], b[1] + y.Snap[1]);
            if (isNew)
            {
                double ph = now % y.PulseMs / y.PulseMs, e = ph < 0.5 ? Ease(ph * 2) : Ease((1 - ph) * 2), sc = 1 + (y.PulseScale - 1) * e;
                double w = y.BadgeSnap[2], cx = b[0] + b[2] + 10 - w / 2, cy = b[1] + y.Badge[1] + y.Badge[3] / 2;
                _sleepNew.Transform = Frame * press * Affine.Translate(cx, cy) * Affine.ScaleBy(sc, sc) * Affine.Translate(-w / 2, -y.BadgeSnap[3] / 2);
            }
        }

        // the picked squishy's needs card (2026-12-08, the user: "when i press the character i dont see his food, bath and
        // sleep meter"): House/HouseNeedsCard at the frame's bottom right (the back orb's margin), while one is picked and
        // nothing covers the room. One picture, drawn again only when his name or a meter's whole number changes; it pops
        // in (0.92 -> 1 about its bottom's middle, faded in over 0.15 s) by its transform (OPTIMIZATION.md)
        // (2026-12-16) only the open needs' meters (HouseNeeds.Open: their games opened), the card as tall as they need; none
        // open (a new house before its fridge): no card
        UiPiece _needs; SquishSquad.House.HouseCreature _needsFor; string _needsName, _needsLocked; int _needsH = -1, _needsC = -1, _needsE = -1; double _needsAt;
        bool NeedsOn => _sim.SelC != null && !_entering && !_sim.Map && !_sim.Shop && !_sim.Edit && _sim.Det == null && !_sim.Party && SquishSquad.House.HouseNeeds.Locked.Length < 3;
        double[] NeedsBox() { float h = SquishSquad.House.HouseNeedsCard.HeightFor(SquishSquad.House.HouseNeedsCard.RowsOpen()); return new[] { 852 + HouseFrame.MX - 12 - SquishSquad.House.HouseNeedsCard.W, 393 + HouseFrame.MY - 12 - h, SquishSquad.House.HouseNeedsCard.W, h }; }
        bool OnNeeds(double fx, double fy) { if (!NeedsOn) return false; var b = NeedsBox(); return fx >= b[0] && fx <= b[0] + b[2] && fy >= b[1] && fy <= b[1] + b[3]; }
        void DrawNeeds(double now)
        {
            var c = NeedsOn ? _sim.SelC : null;
            if (c == null && TutorialNeeds != null && !_entering && !_sim.Map && !_sim.Shop && !_sim.Edit && _sim.Det == null && SquishSquad.House.HouseNeeds.Locked.Length < 3)
                foreach (var x in _sim.Cs) if (x.Key == TutorialNeeds) { c = x; break; }
            if (c == null) { if (_needs != null) _needs.Visible = false; _needsFor = null; return; }
            if (_needs == null) _needs = UiPiece.Create(_room.transform, "needs card", 30992);
            if (_needsFor != c) { _needsFor = c; _needsAt = now; }
            double V(string k) => c.N != null && c.N.TryGetValue(k, out var v) ? v : SquishSquad.House.HouseNeeds.Start;
            int h = SquishSquad.House.HouseNeedsCard.Shown(V("h")), cl = SquishSquad.House.HouseNeedsCard.Shown(V("c")), e = SquishSquad.House.HouseNeedsCard.Shown(V("e"));
            string name = c.Name ?? c.Key;
            string locked = SquishSquad.House.HouseNeeds.Locked;
            if (name != _needsName || h != _needsH || cl != _needsC || e != _needsE || (object)locked != _needsLocked)
            {
                _needsName = name; _needsH = h; _needsC = cl; _needsE = e; _needsLocked = locked;
                _needs.SetSvg(SquishSquad.House.HouseNeedsCard.Svg(name, h, cl, e), SquishSquad.House.HouseNeedsCard.W, SquishSquad.House.HouseNeedsCard.HeightFor(SquishSquad.House.HouseNeedsCard.RowsOpen()), SquishSquad.House.HouseNeedsCard.Margin);
            }
            _needs.Visible = true;
            var b = NeedsBox();
            double since = now - _needsAt, u = Math.Min(1, since / 220), pop = 0.92 + 0.08 * (1 - (1 - u) * (1 - u) * (1 - u));
            _needs.Opacity = (float)Math.Min(1, since / 150);
            _needs.Transform = Frame * Affine.Translate(b[0] + b[2] / 2, b[1] + b[3]) * Affine.ScaleBy(pop, pop) * Affine.Translate(-b[2] / 2, -b[3]);
        }
        void OpenSleep()
        {
            if (_sleep != null || _feed != null || _yard != null || _bath != null || ClubUp) return;
            Save();
            PlayerPrefs.DeleteKey(SquishSquad.House.HouseBedroom.NewKey); _sleepNewOn = false;   // (seen: the NEW badge goes)
            _camera.enabled = false; if (_sleepBtn != null) _sleepBtn.Visible = false; if (_sleepNew != null) _sleepNew.Visible = false;
            _squad.Freeze(true);   // (the room's creatures hold still under it, as under the yard games)
            var squad = GameSquad();
            var S = _room.Save;
            _sleep = SquishSquad.Games.Sleep.SleepScreen.Create(transform.parent, squad, NameOf);
            _sleep.Unlocked = SquishSquad.House.HouseBedroom.SleepoverOpen(S) || SquishSquad.App.PerfLab.SleepOpen;   // (sleepopen=1: measuring)
            _sleep.NeedText = SquishSquad.House.HouseBedroom.NeedText(S, _level);
            _sleep.Cap = SquishSquad.App.PerfLab.SleepOpen ? SquishSquad.Games.Sleep.SleepGame.MaxSquad : System.Math.Max(1, SquishSquad.House.HouseBedroom.MaxPlayers(S));   // (2026-12-13: the best bed owned)
            _sleep.MoreText = SquishSquad.House.HouseBedroom.NextBedText(S);
            // their sleep meters are the house's energy; a night played gives it back; Blitz pays coins into the wallet
            _sleep.Energy = k => _sim.NeedOf(k, "e");
            _sleep.Rested = (keys, gain) =>
            {
                foreach (var k in keys) _sim.RaiseNeed(k, "e", gain);
                if (keys.Count > 0) SquishSquad.App.DailyProgress.Note("sleep", keys.Count);   // (each friend tucked in: "Tuck N friends into bed")
            };
            _sleep.Coins = n => Earn?.Invoke(n);
            _sleep.OnExit = () => { _overGone = Time.frameCount; _sleep?.Close(); _sleep = null; if (_camera != null) _camera.enabled = true; _squad?.Freeze(false); };
        }
        // the map's GATHER (2026-12-22, the user: who lives in the house, up to 30, and sending most or all of them to a
        // place on the map: HouseGather.cs). Sent, the house shows that room with them in it; moved out, the page stays.
        HouseGatherScreen _gather; bool _gatherLeft;
        void OpenGather()
        {
            if (_gather != null || _sleep != null || _feed != null || _yard != null) return;
            Save();
            _camera.enabled = false;
            var keys = new List<string>();
            foreach (var c in _sim.Cs) keys.Add(c.Key);
            if (_ownedKeys != null) foreach (var k in _ownedKeys) if (!keys.Contains(k) && (HouseSave.KeyIsOut == null || HouseSave.KeyIsOut(k))) keys.Add(k);   // (only those that are out)
            var S = _room.Save; var places = new List<HouseGatherView.Place>();
            foreach (var rk in S.D.RKeys) places.Add(new HouseGatherView.Place { Id = rk, Name = HouseFrame.RLAB.TryGetValue(rk, out var n) ? n : rk, Open = S.IsOpen(rk), Level = (int)S.D.Room(rk).Num("unlock") });
            _gather = HouseGatherScreen.Create(transform.parent, keys, places, S.Cur);
            _gather.NameOf = NameOf;
            _gather.RoomOf = k => _sim.Cs.Find(c => c.Key == k)?.Room;
            _gather.Send = (picked, to) =>
            {
                switch (_sim.Gather(picked, to))
                {
                    case HouseCreatures.GatherResult.Full: return HouseSave.MaxSquad + " friends fit in the house. Move someone out first";
                    case HouseCreatures.GatherResult.Locked: return "That room isn't open yet";
                    case HouseCreatures.GatherResult.Nobody: return "Pick at least one friend";
                }
                int n = picked.Count; _gatherLeft = false; CloseGather(); _sim.CloseMap();
                Enter(to, null, null, Now); _veilHeld = true;
                Toast(n == 1 ? NameOf(picked[0]) + " is here!" : n + " friends are here!");
                return null;
            };
            _gather.MoveOut = (picked, to) =>
            {
                int here = 0; foreach (var k in picked) if (_sim.Cs.Exists(c => c.Key == k)) here++;
                if (here == 0) return "They don't live here yet";
                if (_sim.MoveOut(picked) == 0) return "Someone has to stay home";
                _gatherLeft = true; Save(); return null;
            };
            _gather.OnExit = CloseGather;
        }
        void CloseGather()
        {
            _gather?.Close(); _gather = null; _overGone = Time.frameCount;
            if (_camera != null) _camera.enabled = true;
            if (_gatherLeft) { _gatherLeft = false; Enter(_room.Save.Cur, null, null, Now); }   // (the room without those who left)
        }
        /// <summary>Coins won in the house's games (Shh! Sleepover's Blitz) into the app's wallet.</summary>
        // the bathroom's BATHROOM GAMES button (2026-12-08: its game, Bubble Scrub): where the bedroom's BEDROOM GAMES sits,
        // gold once a tub is owned (2026-12-16: the first one bought opens Bubble Scrub; a bathroom from before has its starter tub). It opens Games/Bath/BathScreen over the house: the squad's clean
        // meters are the house's 'c' need; the room's look the bathroom's renovation tier (its walls: BTH-001..100, 20 a tier).
        SquishSquad.Games.Bath.BathScreen _bath; UiPiece _bathBtn; double _bathBtnW;
        bool BathBtnOn => _sim.S.Cur == "bathroom" && !_sim.Map && !_sim.Shop && !_sim.Edit && _sim.Det == null && !_sim.Party && SquishSquad.House.HouseBath.Open(_sim.S);   // (2026-12-16: a tub bought)
        double[] BathBox() { var y = _hud.Yard; if (y == null) return null; double w = Math.Max(y.W, _bathBtnW); return new[] { 852 + HouseFrame.MX - y.Right - w, y.Top - HouseFrame.MY, w, y.H }; }
        bool OnBathBtn(double fx, double fy) { var b = BathBox(); return BathBtnOn && b != null && fx >= b[0] && fx <= b[0] + b[2] && fy >= b[1] && fy <= b[1] + b[3]; }
        void DrawBathBtn()
        {
            var y = _hud.Yard; if (y == null) return;
            if (_bathBtn == null)
            {
                float h = (float)y.Snap[3];
                var st = new TextStyle { Font = "Fredoka_700Bold", Size = 15, Color = "#6b3b12", LineHeight = 19, LetterSpacing = 0.6f };
                float w = Math.Max((float)y.Snap[2], UiSvg.BoxWidth("BATHROOM GAMES", st) + 28);
                _bathBtnW = w;
                var u = new UiSvg(w, h).Box(0, 0, w, h, new BoxStyle
                {
                    Gradient = new[] { "#fff1b0", "#ffd650", "#f6a524", "#ffc84a" }, GradientStops = new[] { 0f, 0.4f, 0.76f, 1f }, Radius = 999,
                    BorderWidth = 2.5f, BorderColor = "#8a4a06", Shadows = new[] { new Shadow("rgba(138,74,6,0.45)", 0, 3, 5) },
                });
                u.Text("BATHROOM GAMES", 0, (h - 19) / 2, st, w, 0.5f);
                _bathBtn = UiPiece.Create(_room.transform, "bathroom games button", 30990);
                _bathBtn.SetSvg(u.Markup, w, h, 12);
            }
            var b = BathBox();
            _bathBtn.Visible = BathBtnOn;
            if (!BathBtnOn) return;
            var press = HeldShrink("bathbtn", b[0] + b[2] / 2, b[1] + b[3] / 2);
            _bathBtn.Transform = Frame * press * Affine.Translate(b[0] + y.Snap[0], b[1] + y.Snap[1]);
        }
        void OpenBath()
        {
            if (_bath != null || _sleep != null || _feed != null || _yard != null || ClubUp) return;
            Save();
            _camera.enabled = false; if (_bathBtn != null) _bathBtn.Visible = false;
            _squad.Freeze(true);   // (the room's creatures hold still under it, as under the bedroom's games)
            // (the owned and released ones that fit in a tub: RosterConfig.InGames, as the park games' casts)
            var squad = new List<string>();
            foreach (var k in _ownedKeys != null && _ownedKeys.Count > 0 ? _ownedKeys : new List<string> { PlayerKey ?? "mittens" }) if (SquishSquad.Screens.RosterConfig.InGames(k)) squad.Add(k);
            if (squad.Count == 0) squad.Add(PlayerKey ?? "mittens");
            _bath = SquishSquad.Games.Bath.BathScreen.Create(transform.parent, squad, NameOf);
            string wall = _room.Save.H?.Obj("rtex")?.Obj("bathroom")?.Str("wall");
            _bath.Tier = wall != null && wall.StartsWith("BTH-") && int.TryParse(wall.Substring(4), out var wn) && wn > 0 ? Math.Min(5, (wn - 1) / 20 + 1) : 1;
            _bath.Tub = SquishSquad.House.HouseBath.TubOf(_room.Save); _bath.MoreText = SquishSquad.House.HouseBath.NextTubText(_room.Save);   // (2026-12-13: the best tub owned: how many, its look)
            _bath.Clean = k => _sim.NeedOf(k, "c");
            var washed = new HashSet<string>();   // (a friend washed: the Crib's daily "Give N friends a bath", once a visit)
            _bath.SetClean = (k, v) =>
            {
                double d = v - _sim.NeedOf(k, "c");
                _sim.RaiseNeed(k, "c", d);
                if (d > 0 && washed.Add(k)) SquishSquad.App.DailyProgress.Note("bath");
            };
            _bath.OnExit = () => { _overGone = Time.frameCount; _bath?.Close(); _bath = null; if (_camera != null) _camera.enabled = true; _squad?.Freeze(false); Save(); };   // (the clean meters kept)
        }
        // the Dance Club's CLUB GAMES button (2026-12-11: its games, House/HouseClub: Drop the Beat, Dance Machine, Air
        // Hockey, each opened by buying what it's played on): where the other rooms' games buttons sit, as wide as its words
        // need; gold once a game is open, grey with a padlock before (it still opens the page, whose locked cards say what
        // to buy); NEW (pulsing, as BEDROOM GAMES') from a game opened until the page is seen. It opens Games/Club's page
        // over the house; a card's PLAY opens that game's screen, and leaving the game comes back to the page.
        SquishSquad.Games.Club.ClubGamesScreen _clubPage; Action _clubGameClose; UiPiece _clubBtn, _clubNew; bool? _clubBtnOpen; double _clubBtnW, _clubOpenAt = -1; bool _clubAnyOpen; int _clubNewN = -1;
        bool ClubUp => _clubPage != null || _clubGameClose != null;
        bool ClubShown { get { foreach (var g in SquishSquad.House.HouseClub.Games) if (!SquishSquad.House.HouseGames.Hidden(SquishSquad.House.HouseClub.Room, g)) return true; return false; } }
        bool ClubBtnOn => _sim.S.Cur == SquishSquad.House.HouseClub.Room && !_sim.Map && !_sim.Shop && !_sim.Edit && _sim.Det == null && !_sim.Party && ClubShown;
        double[] ClubBox() { var y = _hud.Yard; if (y == null) return null; double w = Math.Max(y.W, _clubBtnW); return new[] { 852 + HouseFrame.MX - y.Right - w, y.Top - HouseFrame.MY, w, y.H }; }
        bool OnClubBtn(double fx, double fy) { var b = ClubBox(); return ClubBtnOn && b != null && fx >= b[0] && fx <= b[0] + b[2] && fy >= b[1] && fy <= b[1] + b[3]; }
        void DrawClubBtn(double now)
        {
            var y = _hud.Yard; if (y == null) return;
            if (_clubBtn == null && !ClubBtnOn) return;   // (made the first time it's wanted: in the club)
            // (which games are open and NEW: the catalog's rows looked through at most once a second, not every frame)
            if (now - _clubOpenAt > 1000 || _clubOpenAt < 0)
            {
                _clubOpenAt = now; _clubAnyOpen = false;
                foreach (var g in SquishSquad.House.HouseClub.Games) if (!SquishSquad.House.HouseGames.Hidden(SquishSquad.House.HouseClub.Room, g) && (SquishSquad.House.HouseClub.Open(_room.Save, g) || SquishSquad.App.PerfLab.ClubOpen)) _clubAnyOpen = true;
                if (_clubNewN < 0) { _clubNewN = 0; foreach (var g in SquishSquad.House.HouseClub.NewList(PlayerPrefs.GetString(SquishSquad.House.HouseClub.NewKey, ""))) if (!SquishSquad.House.HouseGames.Hidden(SquishSquad.House.HouseClub.Room, g)) _clubNewN++; }
            }
            bool open = _clubAnyOpen;
            if (_clubBtn == null) { _clubBtn = UiPiece.Create(_room.transform, "club games button", 30990); _clubNew = UiPiece.Create(_room.transform, "club games new", 30991); _clubNew.SetSvg(HouseRoomView.Res("hud/yard-new"), (float)y.BadgeSnap[2], (float)y.BadgeSnap[3], 8); }
            if (_clubBtnOpen != open)
            {
                _clubBtnOpen = open;
                float h = (float)y.Snap[3];
                var st = new TextStyle { Font = "Fredoka_700Bold", Size = 15, Color = open ? "#6b3b12" : "#5d5560", LineHeight = 19, LetterSpacing = 0.6f };
                float tw = UiSvg.BoxWidth(SquishSquad.House.HouseClub.Button, st), pad = open ? 14 : 30, w = Math.Max((float)y.Snap[2], tw + 2 * pad);
                _clubBtnW = w;
                var u = new UiSvg(w, h).Box(0, 0, w, h, new BoxStyle
                {
                    Gradient = open ? new[] { "#fff1b0", "#ffd650", "#f6a524", "#ffc84a" } : new[] { "#f4f1f2", "#d8d2d6", "#b9b1b6", "#cbc4c8" }, GradientStops = new[] { 0f, 0.4f, 0.76f, 1f }, Radius = 999,
                    BorderWidth = 2.5f, BorderColor = open ? "#8a4a06" : "#6f666c", Shadows = new[] { new Shadow(open ? "rgba(138,74,6,0.45)" : "rgba(60,50,58,0.45)", 0, 3, 5) },
                });
                if (!open) u.Raw($"<g transform=\"translate(9 {UiSvg.F(h / 2 - 9)}) scale(.75)\"><rect x=\"5\" y=\"11\" width=\"14\" height=\"10\" rx=\"2.5\" fill=\"#5d5560\"/><path d=\"M8 11V8a4 4 0 0 1 8 0v3\" fill=\"none\" stroke=\"#5d5560\" stroke-width=\"2.6\" stroke-linecap=\"round\"/></g>");
                u.Text(SquishSquad.House.HouseClub.Button, open ? 0 : 10, (h - 19) / 2, st, w, 0.5f);
                _clubBtn.SetSvg(u.Markup, w, h, 12);
            }
            var b = ClubBox();
            _clubBtn.Visible = ClubBtnOn;
            bool isNew = ClubBtnOn && _clubNewN > 0;
            _clubNew.Visible = isNew;
            if (!ClubBtnOn) return;
            var press = HeldShrink("clubbtn", b[0] + b[2] / 2, b[1] + b[3] / 2);
            _clubBtn.Transform = Frame * press * Affine.Translate(b[0] + y.Snap[0], b[1] + y.Snap[1]);
            if (isNew)
            {
                double ph = now % y.PulseMs / y.PulseMs, e = ph < 0.5 ? Ease(ph * 2) : Ease((1 - ph) * 2), sc = 1 + (y.PulseScale - 1) * e;
                double w = y.BadgeSnap[2], cx = b[0] + b[2] + 10 - w / 2, cy = b[1] + y.Badge[1] + y.Badge[3] / 2;
                _clubNew.Transform = Frame * press * Affine.Translate(cx, cy) * Affine.ScaleBy(sc, sc) * Affine.Translate(-w / 2, -y.BadgeSnap[3] / 2);
            }
        }
        /// <summary>The club's page: a card per game not hidden, open or what to buy, NEW the ones not seen.</summary>
        List<SquishSquad.Games.Club.ClubCard> ClubCards()
        {
            var S = _room.Save; var news = SquishSquad.House.HouseClub.NewList(PlayerPrefs.GetString(SquishSquad.House.HouseClub.NewKey, ""));
            var l = new List<SquishSquad.Games.Club.ClubCard>();
            foreach (var g in SquishSquad.House.HouseClub.Games)
            {
                if (SquishSquad.House.HouseGames.Hidden(SquishSquad.House.HouseClub.Room, g)) continue;
                l.Add(new SquishSquad.Games.Club.ClubCard
                {
                    Game = g, Name = SquishSquad.House.HouseClub.NameOf(g), Where = SquishSquad.House.HouseClub.PlayedOn(g),
                    Open = SquishSquad.House.HouseClub.Open(S, g) || SquishSquad.App.PerfLab.ClubOpen, New = news.Contains(g),
                    Need = SquishSquad.House.HouseClub.NeedText(S, g, _level), Poster = SquishSquad.Games.Shared.PosterCard.Picture("club-" + g), PosterLock = SquishSquad.Games.Shared.PosterCard.Picture("club-" + g, true),
                });
            }
            return l;
        }
        void OpenClub()
        {
            if (_bath != null || _sleep != null || _feed != null || _yard != null || ClubUp) return;
            Save();
            var cards = ClubCards();
            PlayerPrefs.DeleteKey(SquishSquad.House.HouseClub.NewKey); _clubNewN = 0;   // (seen: the NEW badge goes; the cards show it this once)
            _camera.enabled = false; if (_clubBtn != null) _clubBtn.Visible = false; if (_clubNew != null) _clubNew.Visible = false;
            _squad.Freeze(true);   // (the room's creatures hold still under it)
            _clubPage = SquishSquad.Games.Club.ClubGamesScreen.Create(transform.parent, cards);
            _clubPage.OnExit = () => { _overGone = Time.frameCount; _clubPage?.Close(); _clubPage = null; if (_camera != null) _camera.enabled = true; _squad?.Freeze(false); };
            _clubPage.OnPlay = g => { _clubPage?.Close(); _clubPage = null; PlayClub(g); };
        }
        // a club game's own screen (each its own world and camera), back to the page when it's left; a round played makes
        // its players hungrier and sleepier (Tired), coins won go into the wallet
        void PlayClub(string g)
        {
            var squad = GameSquad();
            void Back() { _overGone = Time.frameCount; var c = _clubGameClose; _clubGameClose = null; c?.Invoke(); Save(); OpenClubAgain(); }
            switch (g)
            {
                case SquishSquad.House.HouseClub.Beat:
                {
                    var s = SquishSquad.Games.Club.Beat.BeatScreen.Create(transform.parent, squad, NameOf);
                    s.Played = keys => { Tired(keys, 1); Care("dance", keys); }; s.Coins = n => Earn?.Invoke(n);   // (the dance floor: "Get N friends dancing")
                    _clubGameClose = s.Close; s.OnExit = Back; break;
                }
                case SquishSquad.House.HouseClub.Machine:
                {
                    var s = SquishSquad.Games.Club.Machine.MachineScreen.Create(transform.parent, squad, NameOf);
                    s.Played = keys => { Tired(keys, 1); Care("play", keys); }; s.Coins = n => Earn?.Invoke(n); s.Xp = n => EarnXp?.Invoke(n);
                    _clubGameClose = s.Close; s.OnExit = Back; break;
                }
                case SquishSquad.House.HouseClub.Hockey:
                {
                    var s = SquishSquad.Games.Club.Hockey.HockeyScreen.Create(transform.parent, squad, NameOf);
                    s.Played = keys => { Tired(keys, 1); Care("play", keys); }; s.Coins = n => Earn?.Invoke(n);
                    _clubGameClose = s.Close; s.OnExit = Back; break;
                }
                default: if (_camera != null) _camera.enabled = true; _squad?.Freeze(false); return;
            }
        }
        // (2026-12-11, the user: "make so that the game playing reduce even more the eat and sleep meter of the
        // characters") rounds of a play game finished, the yard's or the Dance Club's: each squishy who played them is
        // HouseNeeds.PlayH hungrier and PlayE sleepier a round, on top of the time's own drop (the house saved)
        // the Crib's daily challenges: a round of a Dance Club game, each friend who played it (2026-12-15)
        static void Care(string ev, IEnumerable<string> keys)
        {
            int n = 0;
            if (keys != null) foreach (var _ in keys) n++;
            if (n > 0) SquishSquad.App.DailyProgress.Note(ev, n);
        }
        // (2026-12-20: not saved here: the whole house was written twice for each player, ~90 ms of the Galaxy A16 on a game's
        // result card. The house's own save, every 5 s once it's back on screen, writes it)
        void Tired(IEnumerable<string> keys, int rounds)
        {
            if (keys == null || rounds <= 0 || _sim == null) return;
            foreach (var k in keys)
            {
                _sim.RaiseNeed(k, "h", -SquishSquad.House.HouseNeeds.PlayH * rounds, false);
                _sim.RaiseNeed(k, "e", -SquishSquad.House.HouseNeeds.PlayE * rounds, false);
            }
        }
        // (measuring, PerfLab clubplay=<game>: that game opened 2 s after the club is in, as its card's PLAY does)
        double _perfClubAt = -1;
        void PerfClub(double now)
        {
            var g = SquishSquad.App.PerfLab.ClubPlay;
            if (string.IsNullOrEmpty(g) || _sim.S.Cur != SquishSquad.House.HouseClub.Room || ClubUp || _unlock != null || _entering || _room.Busy || _fillT0 >= 0) return;
            if (_perfClubAt < 0) { _perfClubAt = now + 2000; return; }
            if (now < _perfClubAt) return;
            _perfClubAt = double.MaxValue;
            if (_camera != null) _camera.enabled = false; _squad.Freeze(true);
            PlayClub(g);
        }
        void OpenClubAgain()
        {
            // (the page comes back over the house, which stays switched off under it)
            _clubPage = SquishSquad.Games.Club.ClubGamesScreen.Create(transform.parent, ClubCards());
            _clubPage.OnExit = () => { _overGone = Time.frameCount; _clubPage?.Close(); _clubPage = null; if (_camera != null) _camera.enabled = true; _squad?.Freeze(false); };
            _clubPage.OnPlay = g => { _clubPage?.Close(); _clubPage = null; PlayClub(g); };
        }

        /// <summary>Coins won in the house's games (Shh! Sleepover's Blitz, its medium and hard nights) into the app's wallet.</summary>
        public Action<double> Earn;
        /// <summary>XP won in the house's games (Dance Machine, 2026-12-11): the player's level.</summary>
        public Action<double> EarnXp;

        // "NEW GAME UNLOCKED!" (2026-12-08, the user: after buying a bed, an animation that shows the game was unlocked,
        // one that every room can use: Screens/Unlock): when a bought item opens games (HouseShop.GameUnlocked: the first
        // bed, a yard game's toy) it plays over the house, which stands still under it (no touches, no back: it has its
        // own). PLAY NOW closes the Catalog and opens the room's games (entering the room first, if it's another);
        // LATER sends the cards into the room's games button (when the player is in that room), its NEW badge waiting.
        SquishSquad.Screens.UnlockScreen _unlock; Action _afterUnlock; SquishSquad.Games.Yard.View.YardPageLayout _yardLayout;
        void ShowUnlock(GameUnlock u, bool test = false)
        {
            if (u == null) return;
            if (_unlock != null) { Toast(HouseUnlocks.ToastOf(u)); return; }   // (one at a time)
            if (u.Room == "backyard" && _yardLayout == null)
            {
                var t = Resources.Load<TextAsset>(SquishSquad.Games.Yard.View.YardPageLayout.Root + "yardpage");
                if (t != null) { _yardLayout = JsonUtility.FromJson<SquishSquad.Games.Yard.View.YardPageLayout>(t.text); Resources.UnloadAsset(t); }
            }
            var info = HouseUnlocks.Info(u, g => SquishSquad.Screens.UnlockPosters.For(g, _yardLayout));
            if (info == null) { Toast(HouseUnlocks.ToastOf(u)); return; }
            // the button that has them now, in screen dp (frame px -> the screen's px -> dp), when it's this room's
            var b = _sim.S.Cur != u.Room ? null : u.Room == "bedroom" ? SleepBox() : u.Room == "backyard" ? YardBox() : u.Room == "kitchen" ? YardBox() : u.Room == "bathroom" ? BathBox() : u.Room == SquishSquad.House.HouseClub.Room ? ClubBox() : null;
            if (b != null)
            {
                info.TargetX = (float)((b[0] + b[2] / 2 + HouseFrame.MX) * _k / UiPiece.PxPerDp);
                info.TargetY = (float)((b[1] + b[3] / 2 + HouseFrame.MY) * _k / UiPiece.PxPerDp);
            }
            _unlock = SquishSquad.Screens.UnlockScreen.Create(transform.parent, info);
            if (test) _unlock.AutoLaterMs = 3000;
            string room = u.Room;
            _unlock.OnDone = play =>
            {
                _overGone = Time.frameCount;
                _unlock?.Remove(); _unlock = null;
                if (test) { _perfUnlockAt = SquishSquad.App.PerfLab.UnlockRepeat ? Now + 1000 : double.MaxValue; return; }
                if (play) PlayUnlocked(room);
            };
        }
        // PLAY NOW: the Catalog closed, the room's games opened (in that room: entered first, opened once it's in)
        void PlayUnlocked(string room)
        {
            Action open = room == "bedroom" ? OpenSleep : room == "backyard" ? OpenYard : room == "kitchen" ? OpenFeed : room == "bathroom" ? OpenBath : room == SquishSquad.House.HouseClub.Room ? OpenClub : (Action)null;
            if (open == null) return;
            if (_sim.Shop) _sim.CloseShop();
            if (_sim.S.Cur != room) Enter(room, null, null, Now);
            _afterUnlock = open;
        }
        // (measuring, PerfLab unlock=<game>: as if the item that opens it were bought, once the room is in)
        double _perfUnlockAt = -1;
        void PerfUnlock(double now)
        {
            var g = SquishSquad.App.PerfLab.Unlock;
            if (string.IsNullOrEmpty(g) || _unlock != null || _entering || _room.Busy || _fillT0 >= 0) return;
            if (_perfUnlockAt < 0) { _perfUnlockAt = now + SquishSquad.App.PerfLab.UnlockAt * 1000; return; }
            if (now < _perfUnlockAt) return;
            _perfUnlockAt = double.MaxValue;
            var room = HouseUnlocks.RoomOf(g) ?? _sim.S.Cur;
            var u = new GameUnlock { Room = room, Games = room == "backyard" ? HouseYard.Sibs(g) : new List<string> { g } };
            // (the item's name: the game's cheapest toy, or the first bed past the starter)
            var S = _room.Save;
            if (room == "backyard") { var ids = HouseYard.Ids(g, S.D); if (ids.Count > 0 && S.D.Row(ids[0]) is JObj r) u.Item = S.D.ShortName(r); }
            else if (room == SquishSquad.House.HouseClub.Room) { var rs = SquishSquad.House.HouseClub.RowsOf(S.D, g); if (rs.Count > 0) u.Item = S.D.ShortName(rs[0]); }
            else if (room == "bedroom") { var st = HouseBedroom.StarterId(S); foreach (var r in S.D.Rows) if (HouseBedroom.IsBed(r) && r.Str("id") != st) { u.Item = S.D.ShortName(r); break; } }
            ShowUnlock(u, true);
        }
        double[] YardBox() { var y = _hud.Yard; return y == null ? null : new[] { 852 + HouseFrame.MX - y.Right - y.W, y.Top - HouseFrame.MY, y.W, y.H }; }
        bool OnYardBtn(double fx, double fy) { var b = YardBox(); return YardBtnOn && b != null && fx >= b[0] && fx <= b[0] + b[2] && fy >= b[1] && fy <= b[1] + b[3]; }
        void DrawYardBtn(double now)
        {
            var y = _hud.Yard; if (y == null) return;
            if (_yardBtn == null)
            {
                _yardBtn = UiPiece.Create(_room.transform, "yard games button", 30990);
                _yardBtn.SetSvg(HouseRoomView.Res("hud/yard"), (float)y.Snap[2], (float)y.Snap[3], 24);
                _yardNew = UiPiece.Create(_room.transform, "yard games new", 30991);
                _yardNew.SetSvg(HouseRoomView.Res("hud/yard-new"), (float)y.BadgeSnap[2], (float)y.BadgeSnap[3], 8);
            }
            var b = YardBox(); int n = YardBtnOn ? YardNewCount() : 0;
            _yardBtn.Visible = YardBtnOn;
            var yardPress = HeldShrink("yardbtn", b[0] + b[2] / 2, b[1] + b[3] / 2);   // (held: the button and its badge shrink about its centre)
            _yardBtn.Transform = Frame * yardPress * Affine.Translate(b[0] + y.Snap[0], b[1] + y.Snap[1]);
            // the badge: "NEW" (its picture); for more than one, "2 NEW"... drawn the badge's way
            _yardNew.Visible = n > 0;
            if (n > 0)
            {
                string txt = n > 1 ? n + " NEW" : "NEW";
                if (_yardNewTxt != txt)
                {
                    _yardNewTxt = txt;
                    if (n == 1) _yardNew.SetSvg(HouseRoomView.Res("hud/yard-new"), (float)y.BadgeSnap[2], (float)y.BadgeSnap[3], 8);
                    else
                    {
                        var st = new TextStyle { Font = "Fredoka_700Bold", Size = 11, Color = "#ffffff", LineHeight = 11, LetterSpacing = 0.5f };
                        float bw = UiSvg.BoxWidth(txt, st) + 14 + 4, bh = (float)y.BadgeSnap[3];
                        var u = new UiSvg(bw, bh).Box(0, 0, bw, bh, new BoxStyle { Gradient = new[] { "#ff8a9e", "#ff3d64" }, Radius = 999, BorderWidth = 2, BorderColor = "#ffffff", Shadows = new[] { new Shadow("#8e1030", 0, 2, 0) } });
                        u.Text(txt, 9, 5, st);
                        _yardNew.SetSvg(u.Markup, bw, bh, 8);
                    }
                }
                // (sqYardB: ease-in-out, 1 -> 1.14 -> 1 about the badge's centre; right -10 px, top -11 px of the button)
                double ph = now % y.PulseMs / y.PulseMs, e = ph < 0.5 ? Ease(ph * 2) : Ease((1 - ph) * 2), sc = 1 + (y.PulseScale - 1) * e;
                double w = n > 1 ? UiSvg.BoxWidth(_yardNewTxt, new TextStyle { Font = "Fredoka_700Bold", Size = 11, LetterSpacing = 0.5f }) + 18 : y.BadgeSnap[2];
                double cx = b[0] + b[2] + 10 - w / 2, cy = b[1] + y.Badge[1] + y.Badge[3] / 2;
                _yardNew.Transform = Frame * yardPress * Affine.Translate(cx, cy) * Affine.ScaleBy(sc, sc) * Affine.Translate(-w / 2, -y.BadgeSnap[3] / 2);
            }
        }
        string _yardNewTxt;
        // (2026-11-29) the NEW badge's count read from PlayerPrefs (and parsed) once, then again only after this screen
        // writes it (YardNew, OpenYard: nothing else does), not every frame in the backyard
        int _yardNewN = -1;
        int YardNewCount()
        {
            if (_yardNewN < 0 || _yardNewV != HouseGames.Version) { _yardNewV = HouseGames.Version; _yardNewN = YardNewShown(); }   // (again once config/hiddenGames changes)
            return _yardNewN;
        }
        int _yardNewV = -1;
        static readonly Func<double, double> Ease = SquishSquad.Anim.Easing.Bezier(0.42, 0, 0.58, 1);

        // the menu's back orb over the house (Main Menu.dc.html .mm-hback: left 12, bottom 12 of the screen, 44 x 44 in the
        // wood look, app/menu.js REDESIGN_V9; hidden on the house map and over the Catalog), cut by export-hud.mjs: back to
        // the menu
        UiPiece _back;
        // (2026-12-12, the user: "when we are in 'renovation' mode, hide and disable the back button that returns us to
        // the home screen": hidden and not pressable in Renovate; its own Done closes it)
        bool BackOn => !_sim.Map && !_sim.Shop && !_sim.Edit;
        double[] BackBox() { var o = _hud.Back; if (o == null) return null; double dk = UiPiece.PxPerDp / _k; return new[] { o.Left * dk - HouseFrame.MX, 393 + HouseFrame.MY - (o.Bottom + o.H) * dk, o.W * dk, o.H * dk }; }
        bool OnBack(double fx, double fy) { var b = BackBox(); return BackOn && b != null && fx >= b[0] && fx <= b[0] + b[2] && fy >= b[1] && fy <= b[1] + b[3]; }
        void DrawBack()
        {
            var o = _hud.Back; if (o == null) return;
            if (_back == null) { _back = UiPiece.Create(_room.transform, "back orb", 30995); _back.SetSvg(HouseRoomView.Res("hud/back"), (float)o.Snap[2], (float)o.Snap[3], 16); }
            var b = BackBox(); double dk = UiPiece.PxPerDp / _k;
            _back.Visible = BackOn;
            _back.Transform = Frame * HeldShrink("back", b[0] + b[2] / 2, b[1] + b[3] / 2) * Affine.Translate(b[0], b[1]) * Affine.ScaleBy(dk, dk) * Affine.Translate(o.Snap[0], o.Snap[1]);
        }
        void Leave() { SaveNow(); OnExit?.Invoke(); Destroy(gameObject); }

        // ---- the first-run tutorial's (App/Tutorial.cs, step 4): where the house is, and where what it lights is
        /// <summary>In, still and taking taps: built and shown, its trip in over, no room being entered.</summary>
        public bool Settled => _revealed && _starting == null && _room != null && _fillT0 < 0 && !_entering && !_room.Busy && !_map.Working && _unlock == null;
        public string Room => _sim?.S.Cur;
        /// <summary>The level the house sells to (SetLevel).</summary>
        public int Level => _sim?.S.Level ?? 0;
        public bool MapOpen => _sim != null && _sim.Map;
        public bool MapUp => _sim != null && _map.Up(Now);
        public bool DrawerOpen => _hud != null && _hud.Open;
        public bool CatalogOpen => _sim != null && _sim.Shop;
        public string CatalogCat => _sim?.CurCat();
        public string CatalogDetail => _sim?.Det;
        /// <summary>A surface (a wall, a floor, a ceiling) bought, and up in its room.</summary>
        public bool Owns(string id) => _sim != null && (HouseJson.Truthy(_sim.S.H.Obj("rOwn")?[id]) || (_sim.S.H.Obj("owned")?.Num("R:" + id) ?? 0) > 0);
        /// <summary>A surface put up, or a piece (step 5's fridge) standing in its room.</summary>
        public bool IsUp(string id)
        {
            var r = _sim?.S.D.Row(id); if (r == null || !Owns(id)) return false;
            if (_sim.RnIsOn(r)) return true;
            return _sim.S.H.Obj("rooms")?[_sim.S.D.RMap(r.Str("room"))] is List<object> L && L.Exists(o => o is JObj j && j.Str("t") == "R:" + id);
        }
        /// <summary>The room has what its game needs: a fridge, a tub, a bed (any one; the tutorial's).</summary>
        public bool NeedMet(string room) => room == "kitchen" ? HouseFood.FeedOpen(_sim.S) : room == "bathroom" ? SquishSquad.House.HouseBath.Open(_sim.S) : SquishSquad.House.HouseBedroom.SleepoverOpen(_sim.S);

        /// <summary>How many different things bought for a room are the player's (the decorate task's).</summary>
        public int BoughtFor(string room)
        {
            if (_sim == null) return 0;
            int n = 0;
            if (_sim.S.H.Obj("rOwn") is JObj ro) foreach (var k in ro.Keys) if (HouseJson.Truthy(ro[k]) && For(k, room)) n++;
            if (_sim.S.H.Obj("owned") is JObj ow) foreach (var k in ow.Keys) if (k.StartsWith("R:", StringComparison.Ordinal) && ow.Num(k) > 0 && For(k.Substring(2), room)) n++;
            return n;
        }
        bool For(string id, string room) { var r = _sim.S.D.Row(id); return r != null && r.Num("cost") > 0 && _sim.S.D.RMap(r.Str("room")) == room; }
        /// <summary>The level the Catalog sells to: the player's now (it's read when the house is made; a level the
        /// tutorial gives in the house is the Catalog's at once).</summary>
        public void SetLevel(int level)
        {
            if (_sim == null || level <= _sim.S.Level) return;
            // (the rooms open at their levels live: UnlockRooms otherwise ran only when the house loaded, so the tutorial's
            // level 3 left the kitchen shut until the next visit)
            _sim.S.Level = level; _sim.S.UnlockRooms(); _sim.Bumped(); Save();
        }
        // ---- step 5's (2026-12-16): the kitchen's fridge, its NEW GAME UNLOCKED, the needs card, Feed the Squad, the skip ----
        /// <summary>Feed the Squad is open over the house / up (made), its page, where its things are (screen dp), its meals.</summary>
        public bool FeedOpen => _feed != null;
        public bool FeedUp => _feed != null && _feed.Up;
        public SquishSquad.Games.Feed.FeedFlowView.Page? FeedPage => _feed?.Page;
        public (float x, float y, float w, float h)? FeedBox(string what) => _feed?.BoxOf(what);
        public int FeedGiven => _feed?.Given ?? 0;
        public bool FeedEating => _feed != null && _feed.Eating;
        public void CloseFeed() => _feed?.Leave();
        // ---- step 6's (2026-12-16): the bathroom's tub, Bubble Scrub ----
        /// <summary>Bubble Scrub is open over the house / in (built, its cover gone), its page, where its things are
        /// (screen dp), who's picked for the bath.</summary>
        public bool BathOpen => _bath != null;
        public bool BathUp => _bath != null && _bath.Settled;
        public SquishSquad.Games.Bath.BathFlowView.Page? BathPage => _bath?.Page;
        public (float x, float y, float w, float h)? BathBoxOf(string what) => _bath?.BoxOf(what);
        public bool BathPicked(string key) => _bath != null && _bath.Picked(key);
        public void CloseBath() => _bath?.Leave();
        // step 7's: Shh! Sleepover's
        public bool SleepOpen => _sleep != null;
        public bool SleepUp => _sleep != null && _sleep.Settled;
        public SquishSquad.Games.Sleep.SleepFlowView.Page? SleepPage => _sleep?.Page;
        public (float x, float y, float w, float h)? SleepBoxOf(string what) => _sleep?.BoxOf(what);
        public bool SleepPicked(string key) => _sleep != null && _sleep.Picked(key);
        public int SleepStars => _sleep?.Stars ?? 0;
        public void CloseSleep() => _sleep?.Leave();
        /// <summary>A need of a squishy brought down to `v` if it's above it (the tutorial's: a need opens full, and the
        /// step shows it low: step 5's Food, step 6's Bath). Kept.</summary>
        public void TutorialLow(string key, string need, double v)
        {
            if (_sim == null) return;
            double now = _sim.NeedOf(key, need);
            if (now > v) _sim.RaiseNeed(key, need, v - now);   // (saved by the house's Saved)
        }
        public double NeedOf(string key, string need) => _sim?.NeedOf(key, need) ?? 0;
        /// <summary>The player's squishy (the one the tutorial feeds and shows the needs of) and its name.</summary>
        public string SquadKey => PlayerKey ?? "mittens";
        public string SquadName(string key) => NameOf(key);
        /// <summary>Some of a food given (the tutorial's: the squishy's favourite), into the kitchen's stock.</summary>
        public void GiveFood(string food, int n) { HouseFood.Add(_room.Save, food, n); Save(); }
        public int FoodCount(string food) => HouseFood.Count(_room.Save, food);
        /// <summary>The needs card shown for this squishy with none picked (the tutorial's; null: as before).</summary>
        public string TutorialNeeds;
        /// <summary>The tutorial's squishy goes along on map trips (HouseCreatures.CarryKey; null: none).</summary>
        public string TutorialCarry { get => _sim?.CarryKey; set { if (_sim != null) _sim.CarryKey = value; } }
        /// <summary>The squishy is in the room shown (settled), and whether it's the one picked (its needs card up).</summary>
        public bool SquishyHere(string key) => _sim != null && !_entering && _sim.Vis.Exists(c => c.Key == key);
        public bool SquishyPicked(string key) => _sim?.SelC?.Key == key;
        /// <summary>Brings the squishy into the room shown (the room entered again, it walking in; not picked).</summary>
        public void BringSquishy(string key)
        {
            if (_sim == null || _entering || SquishyHere(key)) return;
            var c = _sim.Cs.Find(x => x.Key == key);
            if (c == null) return;
            Enter(_room.Save.Cur, c, null, Now);
            _sim.Sel = null;
        }
        /// <summary>A NEW GAME UNLOCKED! is up (the house's own).</summary>
        public bool UnlockUp => _unlock != null;
        /// <summary>The tutorial's skip: the bathroom's tub and the bedroom's bed given (each once: not when one is owned)
        /// and stood in their places; their games open. Returns whether anything was given.</summary>
        public bool GiveStarters()
        {
            if (_sim == null) return false;
            var S = _sim.S; bool any = false;
            if (!SquishSquad.House.HouseBath.Open(S)) any |= S.GiveStart("bathroom", "BTH-015");
            if (!SquishSquad.House.HouseBedroom.SleepoverOpen(S)) any |= S.GiveStart("bedroom", "BED-015");
            if (any) { _sim.Bumped(); Save(); }
            return any;
        }
        /// <summary>NEW GAME UNLOCKED! for a game given, not bought (the skip's: "bath", "sleepover"); false: one is up.</summary>
        public bool RevealGame(string game, string why)
        {
            if (_unlock != null || _sim == null) return false;
            var room = HouseUnlocks.RoomOf(game); if (room == null) return false;
            ShowUnlock(new GameUnlock { Room = room, Games = { game }, Why = why });
            return _unlock != null;
        }

        /// <summary>Where a thing is, in screen px from the top left, or null: "mapbtn", "tab" (the drawer's), "catalog"
        /// (its button), "back", "map:&lt;room&gt;" (a room's label on the map), or what a Catalog tap does ("cat:Floor",
        /// "act:LIV-005", "buy:LIV-005", "place:LIV-005": HouseShopView.BoxOf).</summary>
        public Rect? TutorialRect(string what)
        {
            if (_sim == null || _hud == null) return null;
            double now = Now; double[] b = null;
            if (what == "mapbtn") b = _sim.Map || _sim.Shop ? null : _map.ButtonBox();
            else if (what == "back") b = BackOn ? BackBox() : null;
            else if (what == "gather") b = _sim.Map && _map.Up(now) ? HouseMapView.GatherBox : null;
            else if (what == "yardbtn") b = YardBtnOn && _unlock == null ? YardBox() : null;
            else if (what == "clubbtn") b = ClubBtnOn && _unlock == null ? ClubBox() : null;
            else if (what == "tab" || what == "catalog")
            {
                HouseHud.Rect r = null;
                if (what == "tab") _hud.Pieces.TryGetValue("tab", out r); else _hud.Buttons.TryGetValue("catalog", out r);
                if (r != null && !_sim.Shop && !_sim.Map) b = new[] { r.X, r.Y + _hud.DrawerTy(now), r.W, r.H };
            }
            else if (what.StartsWith("map:")) b = _sim.Map ? _map.TileBox(what.Substring(4), now) : null;
            else if (what == "feedbtn") b = FeedBtnOn && _feed == null && _unlock == null ? YardBox() : null;
            else if (what == "bathbtn") b = BathBtnOn && !_entering && _bath == null && _unlock == null ? BathBox() : null;
            else if (what == "sleepbtn") b = SleepBtnOn && !_entering && _sleep == null && _unlock == null ? SleepBox() : null;
            else if (what == "needs") b = _needs != null && _needs.Visible ? NeedsBox() : null;
            else if (what.StartsWith("squishy:"))   // (a squishy in the room, settled: its tap box)
            {
                int i = _sim.Map || _sim.Shop || _entering || _fillT0 >= 0 ? -1 : _sim.Vis.FindIndex(c => c.Key == what.Substring(8));
                b = i >= 0 ? _squad.CreatureBox(i, _cam.K(now)) : null;
            }
            else if (_sim.Shop) b = _shop.BoxOf(what);
            if (b == null) return null;
            return new Rect((float)((b[0] + HouseFrame.MX) * _k), (float)((b[1] + HouseFrame.MY) * _k), (float)(b[2] * _k), (float)(b[3] * _k));
        }
        Action _claim;

        // the trip in (PERF 2026-11-21, the user chose it: "room first, creatures after"; app/menu.js houseDrawn / fillEnd):
        // the bare room shows first, its furniture layer (.sq-items: the pieces, toys and the creatures' boxes) see-through;
        // 0.5 s later it fades in (opacity 0.35 s ease) and the creatures arrive one at a time, the first 0.42 s after
        // that, then one every 0.22 s
        double _fillT0 = -1;
        void Fill(double now)
        {
            if (_fillT0 < 0) return;
            // (2026-12-08: the curve is given 0..1 only. Past 1 the bezier ran off its end (-53 on the A15), so f never
            // reached 1: the trip in never ended, and the squad's shadows, name tag, speech bubbles and picked ring stayed
            // at that opacity, not drawn, since 2026-11-24)
            double t = now - _fillT0, f = t < 500 ? 0 : FillEase(Math.Min(1, (t - 500) / 350));
            int mounted = t < 920 ? 0 : 1 + (int)((t - 920) / 220);
            _room.ItemsOpacity((float)f); _squad.Fade = (float)f; _squad.Mounted = mounted;
            if (f >= 1 && mounted >= _sim.Vis.Count) { _fillT0 = -1; _squad.Mounted = int.MaxValue; }
        }
        static readonly Func<double, double> FillEase = SquishSquad.Anim.Easing.Bezier(0.25, 0.1, 0.25, 1);

        // the cream veil over a room entered from the map (PERF 2026-11-20, app/menu.js SquishVeil: #fff6e2 at 0.99, over
        // the whole house, two frames, then once frames flow again (SquishPerf.steady: 4 good frames) it fades out in
        // 0.28 s ease-out)
        UiPiece _veil; double _veilT0 = -1; bool _veilHeld;   // (held: the room under it isn't drawn yet)
        void Veil(double now) { _veilT0 = now; }
        void DrawVeil(double now)
        {
            if (_veilHeld) _veilT0 = now;
            if (_veilT0 < 0) { if (_veil != null) _veil.Visible = false; return; }
            if (_veil == null) _veil = UiPiece.Create(_room.transform, "veil", 32700);   // (16-bit order: 34500 wrapped under the room)
            float fw = (float)(852 + 2 * HouseFrame.MX), fh = (float)(393 + 2 * HouseFrame.MY);
            if (_veilKey != fw + "x" + fh) { _veilKey = fw + "x" + fh; _veil.SetColor("#fff6e2", fw, fh); }
            double t = now - _veilT0 - 100;   // (two frames, then four steady ones)
            double op = t <= 0 ? 0.99 : 0.99 * (1 - VeilEase(Math.Min(1, t / 280)));
            if (t >= 280) { _veilT0 = -1; _veil.Visible = false; return; }
            _veil.Visible = true; _veil.Opacity = (float)op;
            _veil.Transform = Frame * Affine.Translate(-HouseFrame.MX, -HouseFrame.MY);
        }
        string _veilKey;
        static readonly Func<double, double> VeilEase = SquishSquad.Anim.Easing.Bezier(0, 0, 0.58, 1);

        void OpenYard()
        {
            if (_yard != null) return;
            Save();
            PlayerPrefs.DeleteKey(YardNewKey); _yardNewN = -1;   // (games.js yardSeen: the NEW badge goes once the games are seen)
            // (2026-11-28) the room's creatures hold still under the yard games, as under the Catalog: they stepped and drew
            // every frame behind the page (2 of the 3 creatures drawn in a yard game on the A15), unseen
            // (2026-11-30: once the games' page is made: the room stays up till then)
            // (the games page: a game open once a toy of it is bought here, its tap otherwise saying which; the menu's
            // creature plays: games.js yardLocked / yardNeed, main-menu.js playGame's cre())
            var S = _room.Save;
            _yard = SquishSquad.Games.Yard.View.YardScreen.Create(transform.parent, GameSquad(), NameOf, PlayerKey,
                g => !HouseYard.Locked(g, S.H.Obj("owned"), S.D), g => HouseYard.NeedText(g, S.D), g => HouseGames.Hidden("backyard", g),
                g => HouseYard.StyleLocks(g, S.H.Obj("owned"), S.D),   // (2026-12-13: a game's styles not owned are locked)
                g => HouseYard.Lens(g, S.H.Obj("owned"), S.D));        // (and Slide & Splash's run lengths, by the slides owned)
            _yard.OnUp = () =>
            {
                _camera.enabled = false; if (_yardBtn != null) _yardBtn.Visible = false; if (_yardNew != null) _yardNew.Visible = false;
                _squad.Freeze(true);
            };
            _yard.Played = (k, n) => Tired(new[] { k }, n);
            _yard.Started = () => SquishSquad.App.DailyProgress.Note("play");   // (a game played: "Send N friends out to play")
            _yard.Coins = n => Earn?.Invoke(n);   // (2026-12-14: the yard games pay their coins, and the ×2's)
            _yard.OnExit = () => { _overGone = Time.frameCount; _yard = null; if (_camera != null) _camera.enabled = true; _squad?.Freeze(false); };
            // (2026-12-24, the user) it can't play while its needs are too low, or one is empty
            _yard.Picked = k => PlayerKey = k;   // (chosen on the Characters page: the menu's creature from now on)
            _yard.TooLow = k =>
            {
                var why = _sim.CantPlay(k); if (why == null) return null;
                return (HouseNeeds.Word(why), HouseNeeds.PlayText(NameOf(k), why));
            };
        }

        // (the time it takes, in the [Perf] log: App/PerfLog)

        void Update()

        {

            long perf = SquishSquad.App.PerfLog.Mark();

            try { UpdateHere(); } finally { SquishSquad.App.PerfLog.Add("house update", perf); }

        }

        void UpdateHere()
        {
            if (_starting != null)
            {
                if (_starting.MoveNext()) return;
                _starting = null;
                Prepared?.Invoke();
                return;
            }
            if (_room == null) return;
            // (the all-done pop-up's CLAIM!: out of the house, saved, the menu opens Daily Challenges; a game over the house
            // goes with it: OnDestroy)
            if (_claim == null) _claim = Leave;
            if (SquishSquad.App.DailyPopup.Claim == null) SquishSquad.App.DailyPopup.Claim = _claim;
            if (_yard != null || _feed != null || _sleep != null || _bath != null || _gather != null || ClubUp || !_revealed) _sfx?.Hush();
            if (_yard != null) { if (!_yard.Up) DrawChrome(Now); return; }   // (the yard games are up: its own Escape leaves them)
            if (_feed != null) { if (!_feed.Up) DrawChrome(Now); return; }   // (the feeding game: its own too)
            if (_sleep != null || _bath != null || ClubUp) _movie?.Hush();   // (the room's groove and TVs quiet under a game: its own sounds)
            if (_sleep != null) return;   // (the bedroom's games: their own too)
            if (_bath != null) return;   // (the bathroom's games: theirs too)
            if (_gather != null) return;   // (GATHER THE SQUAD, opened from the map)
            if (ClubUp) return;   // (the Dance Club's page and games: theirs too)
            double now = Now;
            if (!_revealed) return;   // (built, behind the menu's trip: Reveal)
            AchHappy(now);
            StepDrawing(now);
            PerfUnlock(now);
            PerfClub(now);
            // (a room being entered, or its values being read on another thread: the save and the squad stand still, and what's
            //  tapped meanwhile waits)
            // ("NEW GAME UNLOCKED!" over the house: its own touches and back, none of them the house's)
            bool esc = _unlock == null && Input.GetKeyDown(KeyCode.Escape) && Time.frameCount != _overGone;   // (the press that closed what was over the room isn't the room's too)
            // (the first-run tutorial, App/Tutorial.cs: a press off what it lights isn't the house's; Android's back is off)
            if (SquishSquad.App.Tutorial.BlocksBack) { esc = false; _latEsc = false; }
            if (_entering || _room.Busy || _map.Working) { if (_unlock == null && !SquishSquad.App.Tutorial.Blocks) Latch(esc); DrawChrome(now); if (!_map.Working) BeginDrawing(); return; }
            if (esc || _latEsc)
            {
                _latEsc = false;
                // Android's back, as the app's (webgame/app/bridge.js back): the house map goes back to the room (its own
                // Back to room); anything else, the Catalog and its detail, a focused friend, a piece's menu included
                // (not Renovate: below), leaves the house at once (saved), as `.mm-hback` does there (the user, 2026-11-27: match
                // the app, not one layer per press)
                if (_sim.Map) { _sim.CloseMap(); BeginDrawing(); return; }
                // (2026-12-12, the user: in Renovate the way back to the menu is off) Renovate isn't left for the menu:
                // the Catalog opened from it closes back to it, else Renovate closes as its Done does
                if (_sim.Edit) { if (_sim.Shop) _sim.CloseShop(); else _sim.DoneEdit(now); return; }
                Leave(); return;
            }
            if (_unlock != null) { }   // (the reveal's up: the house only draws)
            else if (_afterUnlock != null) { var open = _afterUnlock; _afterUnlock = null; open(); }   // (its PLAY NOW, the room in)
            else if (SquishSquad.App.Tutorial.Blocks) { if (_down) { _down = false; _press = null; ReleaseHeld(); _map.PressUp(); _shop.PressUp(); } }
            else HandleInput(now);
            if (_yard != null || _feed != null || _sleep != null || _bath != null || ClubUp || _gather != null || this == null) return;
            if (_entering) { DrawChrome(now); BeginDrawing(); return; }
            // PERF 2026-11-20 (webgame/patches.mjs safe / loop, app/menu.js SquishPerf.freeze): the house stands still
            // (creatures, clocks, fish...) while its Catalog book or its map covers the room; time doesn't run for it meanwhile
            bool frozen = _sim.Shop || _sim.Map;
            if (frozen) _sim.Freeze(now); else _sim.Tick(now);
            if (_entering) { DrawChrome(now); BeginDrawing(); return; }   // (a friend walked through a door)
            _squad.Freeze(frozen);
            _room.DiscoTick(frozen ? 0 : Time.unscaledDeltaTime * 1000.0);   // (the light-up floor: paused while frozen)
            // the beach's sea pieces bob (bTick's translate)
            if (_sim.S.Cur == "beach" && !_sim.Edit) foreach (var p in _room.Pieces) if ((p.Kind == "item" || p.Kind == "front") && p.Id != null) p.Dy = _sim.BBob.TryGetValue(p.Id, out var bob) ? bob : 0;
            double k = _cam.K(now);
            _room.SetCamera(k);
            _edit.SetCamera(k); _edit.Update(now);
            _shop.Update(now);
            _map.Update(now, !_sim.Shop);
            _movie.Update(now);
            if (!frozen) { _club.Update(now); _beach.Update(now); _vac.Update(now); _squad.Update(k, now); MoveToy(now); }
            _sfx.Update(now, frozen);
            Fill(now);
            if (now >= _saveAt) { _saveAt = now + 5000; Save(); }
            DrawChrome(now);
            BeginDrawing();
        }

        // what the finger did while the house stood (a frame or two in a room, longer entering one), for HandleInput after
        bool _latDown, _latUp, _latEsc; Vector2 _latPos;
        void Latch(bool esc)
        {
            _latEsc |= esc;
            bool down = Input.GetMouseButtonDown(0), up = Input.GetMouseButtonUp(0); Vector2 pos = Input.mousePosition;
            if (Input.touchCount > 0) { var t = Input.GetTouch(0); pos = t.position; down = t.phase == TouchPhase.Began; up = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled; }
            if (down) { _latDown = true; _latUp = false; _latPos = pos; }
            if (up) _latUp = true;
        }

        // the drawer, the buttons, the toast and the veil: over the room, moving on whatever it does
        void DrawChrome(double now)
        {
            // the drawer (translate(-50%, ty): its pieces' rects are at ty 0), the arrow turning about its centre
            double ty = _hud.DrawerTy(now);
            var tab = _hud.Pieces["tab"]; var panel = _hud.Pieces["panel"]; var arrow = _hud.Pieces["arrow"];
            _tab.Visible = _arrow.Visible = _panel.Visible = !_sim.Edit || !_edit.Up;   // (notEdit)
            ty += HouseFrame.MY;   // (the drawer keeps to the frame's bottom)
            var tabPress = HeldShrink("hud:tab", tab.X + tab.W / 2, tab.Y + ty + tab.H / 2);   // (held: the tab and its arrow shrink about the tab's centre)
            _tab.Transform = Frame * tabPress * Affine.Translate(tab.X, tab.Y + ty);
            _panel.Transform = Frame * Affine.Translate(panel.X, panel.Y + ty);
            DrawBtnShade(ty);
            _arrow.Transform = Frame * tabPress * Affine.Translate(arrow.X + arrow.W / 2, arrow.Y + ty + arrow.H / 2) * Affine.Rotate(_hud.ArrowDeg(now)) * Affine.Translate(-arrow.W / 2, -arrow.H / 2);
            DrawYardBtn(now);
            DrawFeedBtn();
            DrawSleepBtn(now);
            DrawBathBtn();
            DrawClubBtn(now);
            DrawNeeds(now);
            DrawBack();
            DrawToast(now);
            DrawVeil(now);
        }

        // the page's toast: centred at the top (left 50%, top 58 px), turned -1.2 deg, cream with a brown ring
        void DrawToast(double now)
        {
            var t = _hud.ToastAt(now);
            if (t == null) { _toast.Opacity = 0; return; }
            var (text, op, dy) = t.Value;
            var style = new TextStyle { Font = "Fredoka_600SemiBold", Size = 13.5f, Color = "#5b3418" };
            float tw = UiSvg.BoxWidth(text, style), lh = UiSvg.LineBox(style);
            float w = tw + 28, h = lh + 12;
            string key = text + "|" + _hud.ToastKey;
            if (_toastDrawn != key)
            {
                var s = new UiSvg(w, h).Box(0, 0, w, h, new BoxStyle
                {
                    Background = "#fff6e2", Radius = 7,
                    Shadows = new[] { new Shadow("#6b4426", 0, 0, 0, 2), new Shadow("rgba(107,68,38,0.35)", 0, 3, 0, 2), new Shadow("rgba(60,30,10,0.25)", 0, 8, 14, 0) },
                });
                s.Text(text, 14, 6, style);
                _toast.SetSvg(s.Markup, w, h, 24);
                _toastDrawn = key;
            }
            _toast.Opacity = (float)op;
            _toast.Transform = Frame * Affine.Translate(426, 58 - HouseFrame.MY + dy + h / 2) * Affine.Rotate(-1.2) * Affine.Translate(-w / 2, -h / 2);
        }

        void Toast(string text) => _hud.ShowToast(text, Now);

        List<HouseRoomView.Piece> _hit;

        // the rolling toy (rollStep): its layer follows the roll and its depth, the toy (not its shadow) turned by its spin
        void MoveToy(double now)
        {
            if (_sim.Rolling == null) { foreach (var p in _room.Pieces) if (p.Kind == "toy" || p.Kind == "toyshadow") { p.Dx = 0; p.Dy = 0; p.Rot = 0; p.Lift = 0; p.Sx = p.Sy = 1; } return; }
            int ix = _sim.Toys().IndexOf(_sim.Rolling.Y);
            foreach (var p in _room.Pieces)
            {
                if ((p.Kind != "toy" && p.Kind != "toyshadow") || p.Toy != ix) continue;
                var (x, y, hop, spin) = _sim.RollAt(now);
                // (rollStep: the box moved and scaled for its depth, sAt(y), about its bottom centre; the inner part turned
                // about 50 % 60 % of its 38 px (inset 1 px), 16.2 px over the 40 px box's bottom at its scale)
                var G = _sim.S.Geo; double s0 = G.SAt(_sim.Rolling.Y0), rel = s0 > 0 ? G.SAt(y) / s0 : 1;
                p.Dx = x - _sim.Rolling.X0; p.Dy = y - _sim.Rolling.Y0 - hop;
                p.Sx = p.Sy = rel;
                p.Lift = 16.2 * ((p.Box ?? p.Region)[3] / 40);   // (the box's own scale: its 40 px as drawn)
                p.Rot = p.Kind == "toy" ? spin : 0;   // (UI fix 2026-11-29: this was inside the comment above, so the toy never spun)
                if (p.Renderer != null) p.Renderer.sortingOrder = HouseRoomView.OrderOf(Math.Round(y), p.Kind == "toy" ? 1 : 0);
            }
        }

        // a press, a hold (Renovate's drags: a piece, the light, the rotation slider, the tray's scroll) and a release
        void HandleInput(double now)
        {
            bool down = Input.GetMouseButtonDown(0), up = Input.GetMouseButtonUp(0), held = Input.GetMouseButton(0);
            Vector2 pos = Input.mousePosition;
            if (Input.touchCount > 0) { var t = Input.GetTouch(0); pos = t.position; down = t.phase == TouchPhase.Began; up = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled; held = !up; }
            if (_latDown) { _latDown = false; down = true; up = false; held = true; pos = _latPos; }   // (what it did while the house stood)
            else if (_latUp) { _latUp = false; up = true; held = false; }
            double fx = pos.x / _k - HouseFrame.MX, fy = (_h - pos.y) / _k - HouseFrame.MY, k = _cam.K(now);   // (room px: the room in the frame's middle)
            var b = HouseCamera.ToBox(fx, fy, k);
            // the tray's mouse wheel (the page's: a wheel's deltaY scrolls it sideways, 100 px a notch; the Editor, desktop)
            var wheel = Input.mouseScrollDelta;
            if (_sim.Edit && wheel.y != 0 && Math.Abs(wheel.y) > Math.Abs(wheel.x) && _edit.Press(fx, fy, now) == "tray") _edit.TrayScroll(wheel.y * 100);
            if (down)
            {
                _down = true; _downAt = pos; _moved = false; _pressX = fx; _pressY = fy; _press = null;
                // the "Challenge Complete!" pop-up over the house (Screens/Daily/DailyPopup): its tap on release
                if (SquishSquad.App.DailyPopup.Hit(pos.x / UiPiece.PxPerDp, (Screen.height - pos.y) / UiPiece.PxPerDp)) { _press = "popup"; return; }
                // (each press also shows what it's on held: it shrinks until it's let go or the finger leaves it)
                if (_sim.Map) { _press = "map"; _map.PressDown(fx, fy, now); return; }     // (the map covers everything: its taps on release)
                if (_sim.Show != null && (_sim.FzP > 0 || _movie.Hits(fx, fy))) { _press = "theater"; _movie.PressDown(fx, fy, now); return; }   // (the player bar, the picker, full screen)
                if (_sim.Shop) { _press = "shop"; _shop.PressDown(fx, fy, now); return; }   // (the Catalog covers everything: its taps on release)
                if (_map.OnRoomButton(fx, fy)) { _press = "mapbtn"; _map.PressDown(fx, fy, now); return; }
                if (OnYardBtn(fx, fy)) { _press = "yardbtn"; _held = "yardbtn"; return; }
                if (OnFeedBtn(fx, fy)) { _press = "feedbtn"; _held = "feedbtn"; return; }
                if (OnSleepBtn(fx, fy)) { _press = "sleepbtn"; _held = "sleepbtn"; return; }
                if (OnBathBtn(fx, fy)) { _press = "bathbtn"; _held = "bathbtn"; return; }
                if (OnClubBtn(fx, fy)) { _press = "clubbtn"; _held = "clubbtn"; return; }
                if (OnBack(fx, fy)) { _press = "back"; _held = "back"; return; }
                if (OnNeeds(fx, fy)) { _press = "none"; return; }   // (the needs card: a press on it isn't the room's)
                if (_sim.Edit) EditPress(fx, fy, b.x, b.y, now);
                else _heldId = _held = HeldAt(fx, fy, now);   // (the drawer, the wheel: their taps on release)
                return;
            }
            if (!_down) return;
            if ((pos - _downAt).magnitude > 12 * _k) _moved = true;
            if (held && !up)
            {
                if (_moved) ReleaseHeld(); else MoveHeld(fx, fy, now);
                switch (_press)
                {
                    case "slider": _edit.SliderAt(fx, now); break;
                    case "tray": if (_moved) { _edit.TrayScroll(fx - _pressX); _pressX = fx; } break;
                    case "light": _sim.LightMove(b.x); break;
                    case "drag": _sim.DragMove(b.x, b.y); break;
                }
                return;
            }
            if (!up) return;
            _down = false;
            ReleaseHeld();
            var pr = _press; _press = null;
            switch (pr)
            {
                case "slider": _sim.RotEnd(); return;
                case "tray": if (!_moved) _edit.TrayTap(fx); return;
                case "ui": if (!_moved) _edit.Tap(fx, fy, now); return;
                case "light": _sim.LightUp(); return;
                case "drag": _sim.DragEnd(); return;
                case "none": return;
                case "shop": if (!_moved) _shop.Tap(fx, fy, now); return;
                case "map": if (!_moved) _map.Tap(fx, fy, now); return;
                case "theater": if (!_moved) _movie.Tap(fx, fy, now); return;
                case "mapbtn": if (!_moved) _sim.OpenMap(now); return;
                case "yardbtn": if (!_moved) OpenYard(); return;
                case "feedbtn": if (!_moved) OpenFeed(); return;
                case "sleepbtn": if (!_moved) OpenSleep(); return;
                case "bathbtn": if (!_moved) OpenBath(); return;
                case "clubbtn": if (!_moved) OpenClub(); return;
                case "back": if (!_moved) Leave(); return;
                case "popup": if (!_moved) SquishSquad.App.DailyPopup.Tap(); return;
            }
            if (_moved) return;   // (a drag, not a tap)
            Tap(fx, fy, now);
        }

        // ---- held buttons: the House's own (Back, Yard Games, the drawer's tab and buttons, the wheel) and, through
        // their PressDown / PressMove / PressUp, the map's, the Catalog's, the theater's and Renovate's
        string _held, _heldId;
        string HeldAt(double fx, double fy, double now)
        {
            if (_hud.Covers(fx, fy, now)) { var h = _hud.Tap(fx, fy, now); return h != null ? "hud:" + h : null; }
            return null;
        }
        void MoveHeld(double fx, double fy, double now)
        {
            switch (_press)
            {
                case "map": case "mapbtn": _map.PressMove(fx, fy, now); break;
                case "theater": _movie.PressMove(fx, fy); break;
                case "shop": _shop.PressMove(fx, fy); break;
                case "ui": case "tray": _edit.PressMove(fx, fy); break;
                case "yardbtn": _held = OnYardBtn(fx, fy) ? "yardbtn" : null; break;
                case "feedbtn": _held = OnFeedBtn(fx, fy) ? "feedbtn" : null; break;
                case "sleepbtn": _held = OnSleepBtn(fx, fy) ? "sleepbtn" : null; break;
                case "bathbtn": _held = OnBathBtn(fx, fy) ? "bathbtn" : null; break;
                case "clubbtn": _held = OnClubBtn(fx, fy) ? "clubbtn" : null; break;
                case "back": _held = OnBack(fx, fy) ? "back" : null; break;
                case null: if (_heldId != null) _held = HeldAt(fx, fy, now) == _heldId ? _heldId : null; break;
            }
        }
        void ReleaseHeld()
        {
            _map.PressUp(); _movie.PressUp(); _shop.PressUp(); _edit.PressUp();
            _held = _heldId = null;
        }
        // a held button shrinks to 92 % about its centre (cx, cy: frame px), like the menu's Level crest; back to 100 % on release
        Affine HeldShrink(string id, double cx, double cy) => _held == id ? Affine.Translate(cx, cy) * Affine.ScaleBy(0.92, 0.92) * Affine.Translate(-cx, -cy) : Affine.Identity;

        // a shade over the drawer's RENOVATE / CATALOG while held (they're part of the drawer's picture)
        UiPiece _btnShade;
        void DrawBtnShade(double ty)
        {
            string id = _held != null && _held.StartsWith("hud:") && _held != "hud:tab" ? _held.Substring(4) : null;
            if (id == null || !_hud.Buttons.TryGetValue(id, out var r)) { if (_btnShade != null) _btnShade.Visible = false; return; }
            if (_btnShade == null) _btnShade = UiPiece.Create(_room.transform, "hud button held", 31003);
            float w = (float)r.W, h = (float)r.H;
            _btnShade.SetSvg(new UiSvg(w, h).Box(0, 0, w, h, new BoxStyle { Radius = Math.Min(w, h) / 2 * 0.6f, Background = "rgba(60,30,10,0.22)" }).Markup, w, h, 2);
            _btnShade.Visible = !_sim.Edit;
            _btnShade.Transform = Frame * Affine.Translate(r.X, r.Y + ty);
        }

        // Renovate: the edit UI first, then the light's handle, a piece (picked up: itemDown), the floor (the selection goes)
        void EditPress(double fx, double fy, double bx, double by, double now)
        {
            var e = _edit.Press(fx, fy, now);
            if (e == "slider") { _press = "slider"; _sim.RotStart(); _edit.SliderAt(fx, now); return; }
            if (e != null) { _press = e; if (e == "ui" || e == "tray") _edit.PressDown(fx, fy, now); return; }
            if (_edit.OnLight(bx, by)) { _press = "light"; _sim.LightDown(bx); return; }
            var top = PieceAt(fx, fy, _cam.K(now));
            if (top != null && top.Kind != "toy" && top.Id != null) { _press = "drag"; _sim.EditDown(top.Id, bx, by, now); return; }
            _press = "none"; _sim.EditFloorTap();
        }

        HouseRoomView.Piece PieceAt(double fx, double fy, double k)
        {
            var pb = HouseCamera.ToBox(fx, fy, k); double gx = pb.x, gy = pb.y + HouseFrame.BoxTop;
            HouseRoomView.Piece top = null;
            foreach (var p in _room.Pieces)
            {
                if (p.Kind == "prop" || p.Box == null) continue;
                if (gx >= p.Box[0] + p.Dx && gx <= p.Box[0] + p.Dx + p.Box[2] && gy >= p.Box[1] + p.Dy && gy <= p.Box[1] + p.Dy + p.Box[3] && (top == null || p.Z >= top.Z)) top = p;
            }
            return top;
        }

        /// <summary>A tap at a frame point (852 x 393 px): the drawer, a door, or the floor.</summary>
        public void Tap(double fx, double fy, double now)
        {
            if (_sim.Edit) return;   // (Renovate's presses are handled as they happen)
            if (_hud.Covers(fx, fy, now))
            {
                switch (_hud.Tap(fx, fy, now))
                {
                    case "tab": _hud.SetOpen(!_hud.Open, now); break;
                    case "renovate": _hud.SetOpen(false, now); _sim.StartEdit(); break;
                    case "catalog": _hud.SetOpen(false, now); _sim.OpenCat(); break;
                }
                return;
            }
            double k = _cam.K(now);
            // a creature (2026-12-08, the user, the start of the squad's care: "when you press a character i want below the
            // character to be a ring where we know that now we are with this character (remove the icon that pops up
            // above his head and remove all the other stuff that button had)": no quick-action wheel any more, the ring
            // under him is HouseSquadView's), a door, the floor
            int hit = _squad.HitCreature(fx, fy, k);
            if (hit >= 0) { _sim.TapCreature(hit, now); return; }
            // the beach's props (shells, the fishing sign, snowmen), then a piece or a toy (its box; the topmost by
            // z-index): itemDown, kick
            if (_sim.S.Cur == "beach") { var bb = HouseCamera.ToBox(fx, fy, k); if (_beach.Tap(bb.x, bb.y, now)) return; }
            var top = PieceAt(fx, fy, k);
            if (top != null)
            {
                if (top.Kind == "toy") { var toys = _sim.Toys(); if (top.Toy >= 0 && top.Toy < toys.Count) _sim.Kick(toys[top.Toy], now); }
                else if (top.Id != null) _sim.ItemDown(top.Id, now);
                return;
            }
            var b = HouseCamera.ToBox(fx, fy, k);
            var door = HouseDoors.At(Shell(), b.x, b.y);
            if (door != null) { TapDoor(door, now); return; }
            if (!_sim.FloorDown(b.x, b.y, now)) Toast("Tap a squad friend first, then tap the floor");
        }

        // tapDoor: a locked one's toast (and "Locked..." from the selected friend); else the selected friend says
        // "Coming!", walks to the door and the room changes with him, or the room changes at once
        void TapDoor(JObj d, double now)
        {
            if (_sim.Edit) return;
            var c = _sim.SelC;
            if (d.Num("lock") != 0)
            {
                Toast(HouseDoors.LockedText(d));
                if (c != null) _sim.Say(c, "Locked...", now);
                return;
            }
            string to = d.Str("to"), from = _room.Save.Cur;
            void Go() => Enter(to, c, from, Now);
            if (c != null) { _sim.Say(c, "Coming!", now); var sp = d.Arr("spawn"); _sim.GoTo(c, (double)sp[0], (double)sp[1], Go, now); }
            else Go();
        }

        /// <summary>Goes to a room (the house map's pick, a door): drawn, the camera easing to its zoom, saved.</summary>
        public void GoTo(string room) => Enter(room, null, null, Now);

        // (2026-11-30) the room entered is drawn, and its squad mounted, while the frames go on (HouseRoomView.Job,
        // HouseSquadView.Begin): the old room stands as it is meanwhile (it was one frame of 0.15-1.4 s on the A15)
        void Enter(string room, HouseCreature carry, string from, double now)
        {
            _lap = SquishSquad.App.PerfLog.Mark();
            _sim.Enter(room, carry, from, now);
            SquishSquad.Screens.Achieve.House("visit." + room);
            Lap("house: enter sim");
            _entering = true; _enterNew = true; _dirty = false;
            _squad.Freeze(true);
        }
        bool _entering, _enterNew;
        // at the frame's end (nothing more touches the save or the simulation till the drawing's values are read)
        void BeginDrawing()
        {
            if (_enterNew) { _enterNew = false; _squad.Begin(); _room.Begin(852 * _k); _beach.Begin(); }
            else if (_dirty && !_entering && !_room.Drawing) { _dirty = false; _room.Begin(852 * _k); }
        }
        // the drawing on its way: its share of this frame, put up when it's ready (entering a room: when its squad is too)
        void StepDrawing(double now)
        {
            _room.Step();
            if (!_room.Ready) return;
            if (_entering) { _beach.Step(); if (!_squad.Ready || !_beach.Ready) return; }
            _lap = SquishSquad.App.PerfLog.Mark();
            _room.Put();
            if (!_entering) return;
            _entering = false;
            _cam.Set(_room.RoomK, now);
            _room.SetCamera(_cam.K(now));
            _beach.Put();
            Lap("house: enter put");
            _squad.Put();
            _squad.Freeze(false);
            Lap("house: enter squad");
            _sim.Freeze(now);
            if (_veilHeld) { _veilHeld = false; Veil(now); }
            Save();   // (the page: setTimeout(save, 0))
            Lap("house: enter save");
        }

        // what the save holds, for the achievements: the Catalog's pieces bought (tier 2 up: tier 1 is the starters,
        // given), the rooms they were for and a Legendary one, the yard games and Shh! Sleepover unlocked
        void AchFromSave()
        {
            try
            {
                var S = _sim.S; var H = S.H; var D = S.D;
                var n = new Dictionary<string, double>();
                if (H.Obj("rOwn") is JObj ro) foreach (var k in ro.Keys) if (HouseJson.Truthy(ro[k])) n[k] = 1;
                if (H.Obj("owned") is JObj ow) foreach (var k in ow.Keys) if (k.StartsWith("R:", StringComparison.Ordinal)) { var id = k.Substring(2); n[id] = Math.Max(n.TryGetValue(id, out var v) ? v : 0, ow.Num(k)); }
                double buys = 0;
                foreach (var kv in n)
                {
                    var r = D.Row(kv.Key);
                    if (r == null || r.Num("tier") < 2) continue;
                    buys += kv.Value;
                    var rk = SquishSquad.Screens.Achieve.RoomKey(r.Str("room"));
                    if (rk != null) SquishSquad.Screens.Achieve.Flag("house.bought." + rk);
                    if (r.Num("tier") >= 5) SquishSquad.Screens.Achieve.Flag("house.bought.legend");
                }
                SquishSquad.Screens.Achieve.Max("house.buys", buys);
                int yard = 0;
                foreach (var g in SquishSquad.House.HouseYard.Items.Keys)
                    if (!SquishSquad.House.HouseGames.Hidden("backyard", g) && !SquishSquad.House.HouseYard.Locked(g, H.Obj("owned"), D)) yard++;
                SquishSquad.Screens.Achieve.Max("house.yardgames", yard);
                if (SquishSquad.House.HouseBedroom.BedsBought(S) > 0) SquishSquad.Screens.Achieve.Flag("house.bed");   // (a bed bought: the game itself is open from the start)
            }
            catch (Exception e) { Debug.LogWarning("[house] achievements: " + e.Message); }
        }

        // Happy Squad: every friend in the house with all three needs over 90 (looked at every 2 s)
        double _happyAt;
        void AchHappy(double now)
        {
            if (now < _happyAt) return;
            _happyAt = now + 2000;
            if (DevTools.FullNeeds) return;   // (Developer mode's Full needs: not earned)
            if (_sim.Cs.Count > 0 && _sim.Cs.TrueForAll(c => c.N != null && c.N["h"] > 90 && c.N["c"] > 90 && c.N["e"] > 90))
                SquishSquad.Screens.Achieve.Flag("house.happy");
        }

        void Save()
        {
            _sim.SyncSave();
            OnSave?.Invoke(_room.Save.ToJsonKeepingUnknown());
        }
        /// <summary>True while OnSave is a save not to put off: leaving the house, the app going to the background.</summary>
        public bool SavingNow { get; private set; }
        void SaveNow() { SavingNow = true; try { Save(); } finally { SavingNow = false; } }

        // (2026-12-08) the app left with the house open: its squad's needs drop at the away rates for that time when it
        // comes back (HouseCreatures.Away), as the phone's own reminders (App/LocalReminders) count them; the next save
        // (within 5 s) writes them. Before, they stood still however long the app was away.
        double _pausedAt;
        void OnApplicationPause(bool paused)
        {
            double now = HouseNeeds.NowMs();
            if (paused) { if (_revealed && !_entering && _room != null && !_room.Busy) SaveNow(); _pausedAt = now; return; }
            double ms = HouseNeeds.AwayMs(_pausedAt, now);
            _pausedAt = 0;
            if (ms > 0) _sim?.Away(ms);
        }

        Camera _menuCam;
        HouseSfx _sfx;   // (its sounds)

        void OnDestroy()
        {
            if (_claim != null && SquishSquad.App.DailyPopup.Claim == _claim) SquishSquad.App.DailyPopup.Claim = null;
            if (_menuCam != null) _menuCam.enabled = true;
            HouseRoomView.DropKept();
            _sfx?.Hush(); SquishSquad.Audio.Snd.Shut("house/");
            if (_yard != null) Destroy(_yard.gameObject);
            _gather?.Close();
            _sleep?.Close();
            _bath?.Close();
            _clubPage?.Close(); _clubGameClose?.Invoke();
            _feed?.Close();
            _unlock?.Remove(); _unlock = null;
            _squad?.Destroy();
            _edit?.Destroy();
            _beach?.Destroy();
            _vac?.Clear();
            _shop?.Destroy();
            _map?.Destroy();
            _movie?.Destroy();
            _club?.Destroy();
            if (_room != null) Destroy(_room.gameObject);
            if (_toast != null) Destroy(_toast.gameObject);
        }
    }
}
