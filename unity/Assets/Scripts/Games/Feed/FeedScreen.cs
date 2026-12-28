// The kitchen feeding game in Unity (FeedView.cs: the game itself, pure C#): opened from the kitchen's FEED button
// (House/View/HouseScreen OpenFeed), a screen of its own over MY HOUSE with its own camera (the house's switched off
// under it, as under the yard games), its pieces through ScreenHost, the creature in its slot on the native rig.
// (2026-12-08) It opens on KITCHEN GAMES, then WHO'S HUNGRY? (FeedFlowView), then the game for the one picked; the
// meter is the house's hunger when the house hands it over (MeterOf / MeterSet), the plates' counts its food stock.
//   var f = FeedScreen.Create(parent, squadKeys, firstKey, nameOf);   f.OnExit = ...;   (it removes itself)
// The rig is driven through IFeedRig: a move played, the move polled every 150 ms (FeedView), and the gaze, which
// moves with the finger every frame, handed to the rig after its step (NativeRig.AfterStep, one cached call: no wait
// for the step, no garbage; OPTIMIZATION.md "few trips to the rig's realm").
using System;
using System.Collections.Generic;
using SquishSquad.App;
using SquishSquad.Creatures;
using SquishSquad.Screens;
using SquishSquad.Ui;
using UnityEngine;

namespace SquishSquad.Games.Feed
{
    public sealed class FeedScreen : ScreenViewHost, IFeedRig
    {
        const float Off = 30000;   // (its world, apart from the house's and the menu's)
        const string MeterKey = "feed.meter.";
        IList<string> _squad; string _first; Func<string, string> _nameOf;
        GameObject _holder;
        FeedView _view; FeedFlowView _flow;
        /// <summary>A creature's food meter as the house keeps it (its hunger, 'h', 0..100) and setting it after a meal;
        /// null: kept on the device (PlayerPrefs) as before.</summary>
        public Func<string, double> MeterOf; public Action<string, double> MeterSet;
        /// <summary>The kitchen's food stock (House/HouseFood), handed to the game's plates (FeedView's).</summary>
        public Func<string, int> CountOf; public Func<string, bool> OpenOf; public Action<string> Used;
        public Func<string, string> LockText, FoodName; public Func<int> StockVersion;

        /// <summary>A meal moved a creature's meter by this much (2026-12-01: the house feeds its hunger with it).</summary>
        public Action<string, double> MeterChanged;

        public static FeedScreen Create(Transform parent, IList<string> squad, string first, Func<string, string> nameOf)
        {
            float w = Screen.width, h = Screen.height;
            var holder = new GameObject("feed game");
            holder.transform.SetParent(parent, false);
            holder.transform.localPosition = new Vector3(Off, 0, 0);
            var camGo = new GameObject("feed camera");
            camGo.transform.SetParent(holder.transform, false);
            camGo.transform.localPosition = new Vector3(w / 2f, -h / 2f, -5f);
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = h / 2f; cam.depth = 20;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color32(0xa8, 0xb8, 0x96, 0xff);
            cam.nearClipPlane = -10; cam.farClipPlane = 10;
            cam.allowHDR = false; cam.allowMSAA = false;   // (as the menu's and the yard games': no float or multisampled screen)
            bool staged = PerfLab.StagedOpen;
            cam.enabled = !staged;
            var s = Make<FeedScreen>(holder.transform, "feed screen", w, h);
            s._holder = holder; s._cam = cam; s.Up = !staged; s._squad = squad; s._first = first; s._nameOf = nameOf;
            // (2026-12-08) KITCHEN GAMES' wood and WHO'S HUNGRY?'s stills decoded off the main thread while it's made behind
            // the kitchen (LoadImage: the wood ~60 ms, each still 8-45 ms of the A15's main thread: the pages' first frames
            // were 150 and 133 ms); the poster card too (2026-12-11: 1508 x 946, PNG bytes)
            s._warm.Add(BgPath); s._warm.Add(FeedFlowView.Poster);
            foreach (var k in squad ?? new List<string>()) if (!string.IsNullOrEmpty(k)) s._warm.Add("Characters/still/" + k + ".png");
            if (Application.isPlaying) ScreenHost.DecodeAhead(s._warm);
            return s;
        }

        protected override IScreenView Build(float wDp, float hDp)
        {
            SquishSquad.Audio.Snd.Open("feed/");   // (its own sounds, loaded ahead; let go in OnDisable)
            if (!Up) _stage = new PieceStage(_holder.transform);
            Host.LaterCreature = true;
            _view = new FeedView(wDp, hDp, _squad, _first, _nameOf, Roster.ReadText, () => Clock.Now)
            {
                Rig = this, OnBack = Exit, Sfx = Sfx,
                CountOf = CountOf, OpenOf = OpenOf, Used = Used, LockText = LockText, StockVersion = StockVersion,
            };
            if (FoodName != null) _view.FoodName = FoodName;
            if (MeterOf != null)
            {
                // the house's hunger: what the needs card shows, what WHO'S HUNGRY? sorts by
                _view.MeterLoad = k => MeterOf(k);
                _view.MeterSave = (k, v) => MeterSet?.Invoke(k, v);
            }
            else
            {
                // each creature's meter, kept on the device (read when it's shown, written after a meal)
                _view.MeterLoad = k => PlayerPrefs.HasKey(MeterKey + k) ? PlayerPrefs.GetFloat(MeterKey + k) : (double?)null;
                _view.MeterSave = (k, v) =>
                {
                    double was = PlayerPrefs.HasKey(MeterKey + k) ? PlayerPrefs.GetFloat(MeterKey + k) : FeedView.MeterStart;
                    PlayerPrefs.SetFloat(MeterKey + k, (float)v); PlayerPrefs.Save();
                    MeterChanged?.Invoke(k, v - was);
                };
            }
            // the achievements (2026-12-11): meals, a favourite found, a tummy filled to the top (either meter)
            var keep = _view.MeterSave;
            _view.MeterSave = (k, v) => { keep?.Invoke(k, v); if (v >= 100) SquishSquad.Screens.Achieve.Flag("feed.full"); };
            _view.Ate = lv => { SquishSquad.Screens.Achieve.Add("feed.meals"); if (lv >= 5) SquishSquad.Screens.Achieve.Flag("feed.fav"); };
            FeedHowTo.ReadText ??= Roster.ReadText;   // (HOW TO PLAY's pictures draw the foods' own drawings)
            _flow = new FeedFlowView(wDp, hDp, _squad, _view, () => Clock.Now)
            {
                OnBack = Exit, Sfx = Sfx, NameOf = _nameOf ?? (k => k), Warm = !Up,
                NoHowTo = () => SquishSquad.App.Tutorial.Running,   // (HOW TO PLAY: not by itself under the first-run tutorial)
                Hunger = k => MeterOf != null ? MeterOf(k) : PlayerPrefs.HasKey(MeterKey + k) ? PlayerPrefs.GetFloat(MeterKey + k) : FeedView.MeterStart,
            };
            _flow.Open(FeedFlowView.Page.Games);
            return _flow;
        }

        // ---- (2026-12-01) made behind the kitchen: its pictures (20 plates, 20 foods, the buttons) drawn a few a frame and its
        // creature mounted off the main thread, then up whole
        Camera _cam; PieceStage _stage; int _frames;
        const string BgPath = "Yard/page/bg.jpg";
        readonly List<string> _warm = new List<string>(); int _warmAt, _warmTries;
        // (WHO'S HUNGRY?'s tiles: a few a frame, ~3 ms each, not 11 and the title in one)
        protected override double DrawBudgetMs => _flow != null && _flow.Now == FeedFlowView.Page.Pick ? 6 : double.MaxValue;
        /// <summary>It's up, and the call when it is.</summary>
        public bool Up { get; private set; }
        public Action OnUp;
        protected override bool TakesTouches => Up;
        void LateUpdate()
        {
            // the pictures decoded ahead made into textures, one a frame (the wood first: it's waited for)
            if (_warmAt < _warm.Count && (ScreenHost.Warm(_warm[_warmAt]) || ++_warmTries > 30)) { _warmAt++; _warmTries = 0; }   // (not there: on after 0.5 s)
            if (Up || _stage == null) return;
            bool drawn = _stage.Step() && _warmAt > 0;
            // (the creature only once the game is on: KITCHEN GAMES has none)
            if (++_frames < 3 || ((!drawn || (_flow?.Now == FeedFlowView.Page.Play && !Host.CreatureReady)) && _frames < 240)) return;
            _stage.Close(); _stage = null;
            Up = true;
            if (_flow != null) _flow.Warm = false;
            if (_cam != null) _cam.enabled = true;
            OnUp?.Invoke();
        }

        protected override void Back() { if (_flow != null) _flow.Back(); else Exit(); }

        // ---- IFeedRig: the creature in the screen's slot ----
        NativeRig Rig => Host?.CreatureRig as NativeRig;
        // (PlayMove: native-host.js follows it, so MoveNow tells when it's over; a sequence's parts included)
        public void Play(string move) { var r = Rig; if (r != null) r.PlayMove(move); else Host?.Creature?.Play(move); }
        public string MoveNow() => Rig?.MoveNow() ?? "idle";
        // a meal's mark: its food's level (feed-moves.js ends it by the level, smoothly), a disliked one's reluctant
        // face too (ext adds to the pose); both end with the meal; {} clears them (native-host ext zeroes the last ones first). Once a meal: no per-frame cost.
        static readonly Dictionary<string, double> Meh = new Dictionary<string, double> { ["feedAfter"] = 2, ["frown"] = 0.3, ["smile"] = -0.45, ["hap"] = -0.35 };   // (the eyes left as they are: their whites stay)
        static readonly Dictionary<string, double> Yuck = new Dictionary<string, double> { ["feedAfter"] = 1, ["frown"] = 0.75, ["smile"] = -0.8, ["hap"] = -0.6, ["green"] = 0.12 };
        static readonly Dictionary<string, double>[] Liked =
        {
            new Dictionary<string, double> { ["feedAfter"] = 3 }, new Dictionary<string, double> { ["feedAfter"] = 4 }, new Dictionary<string, double> { ["feedAfter"] = 5 },
        };
        static readonly Dictionary<string, double> NoMark = new Dictionary<string, double>();
        public void Mark(int level) => Rig?.Ext(level == 2 ? Meh : level == 1 ? Yuck : level >= 3 && level <= 5 ? Liked[level - 3] : NoMark);

        bool _gzOn, _gzQueued; double _gzX, _gzY; NativeRig _gzRig;
        Action _gazeNow;
        public void Gaze(bool on, double x, double y)
        {
            _gzOn = on; _gzX = x; _gzY = y; _gzRig = Rig;
            if (_gzRig == null || _gzQueued) return;
            _gzQueued = true;
            NativeRig.AfterStep(_gazeNow ??= GazeNow);
        }
        void GazeNow() { _gzQueued = false; _gzRig?.Gaze(_gzOn, _gzX, _gzY); }

        // ---- sounds ----
        static readonly Dictionary<string, string> SfxPath = new Dictionary<string, string>
        {
            ["pick"] = "feed/pick", ["give"] = "feed/give", ["love"] = "feed/love", ["no"] = "feed/no", ["eat"] = "feed/eat", ["gulp"] = "feed/gulp",
            ["back"] = "feed/back", ["tap"] = "tap", ["tick"] = "feed/platter",   // (tick: a plate going by as the platter turns)
        };
        void Sfx(string n)
        {
            if (!SfxPath.TryGetValue(n, out var name)) return;
            SquishSquad.Audio.Snd.Play(name);
            // (a food given: bitten a moment later, then swallowed)
            if (n == "give" || n == "love") { SquishSquad.Audio.Snd.Play("feed/eat", 520); SquishSquad.Audio.Snd.Play("feed/eat", 1050); SquishSquad.Audio.Snd.Play("feed/gulp", 1650); }
        }

        void OnDisable()
        {
            SquishSquad.Audio.Snd.Shut("feed/");
            // its kitchen picture freed with it (OPTIMIZATION.md: big pictures go when their part is over)
            _stage?.Drop(); _stage = null;
            ScreenHost.ForgetPictures("Feed/");
            ScreenHost.ForgetPictures(FeedFlowView.Poster);
            ScreenHost.ForgetPictures("Characters/still/");
            ScreenHost.ForgetPictures("Yard/page/bg");
        }

        // ---- the first-run tutorial's (App/Tutorial.cs step 5) ----
        /// <summary>The page shown: Games, Pick or Play (null: not made yet).</summary>
        public FeedFlowView.Page? Page => _flow?.Now;
        /// <summary>Where a thing is (dp), FeedFlowView.BoxOf's.</summary>
        public (float x, float y, float w, float h)? BoxOf(string what) => Up ? _flow?.BoxOf(what) : null;
        /// <summary>Meals given since it opened, and one being eaten.</summary>
        public int Given => _view?.Given ?? 0;
        public bool Eating => _view != null && (_view.Busy || _view.Held >= 0);
        /// <summary>Leaves it, as its back orb on KITCHEN GAMES does (the host's OnExit).</summary>
        public void Leave() => Exit();

        /// <summary>Removes the screen and its camera (the host calls it from OnExit).</summary>
        public void Close() { if (_holder != null) Destroy(_holder); }
    }
}
