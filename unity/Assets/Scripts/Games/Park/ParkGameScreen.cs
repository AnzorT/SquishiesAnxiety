// A Game Park quick game in Unity (2026-12-12): ParkGameView on screen under the menu (as Squish Sort's screen: no
// camera of its own), its pictures loaded ahead, the keys (1-5, the arrows, space) passed on, the bests kept on the
// device (PlayerPrefs "parkgames.v1.<id>"), the coins and XP handed to the menu, its pictures let go when it closes.
//   var s = ParkGameScreen.Create(parent, "hug"); s.Earn = ...; s.EarnXp = ...; s.OnExit = ...;
using System;
using System.Collections.Generic;
using SquishSquad.App;
using SquishSquad.Screens;
using UnityEngine;

namespace SquishSquad.Games.Park
{
    public sealed class ParkGameScreen : ScreenViewHost, SquishSquad.Games.Shared.IStagedScreen, SquishSquad.Audio.IMenuMusicPlace
    {
        string _id;
        ParkGameView _view;
        /// <summary>The menu's music plays on its HOW TO PLAY sheet (the game's menu), not in a run (MenuScreen.FollowMusic).</summary>
        public bool MenuMusic => _view == null || _view.Phase == "intro";

        // (round 5, 2026-12-18) its pictures drawn a few a frame under the menu's stand-in (Ui/PieceStage, as Squishdoku's hub):
        // drawn all in the first frame they were 100-170 ms of the A16's GPU (Hug It Out's and Who's Squished?'s openings,
        // 200-333 ms). The menu keeps its stand-in up while Staging.
        SquishSquad.Ui.PieceStage _stage;
        int _stageIdle, _stageFrames;
        bool _built;
        public bool Staging => !_built || _stage != null;

        /// <summary>Under the menu's loading screen (MenuScreen.OpenCovered): no touches reach it.</summary>
        public bool UnderCover;
        protected override bool TakesTouches => !UnderCover;

        /// <summary>Coins won (a run's end).</summary>
        public Action<int> Earn;
        /// <summary>XP won (a run's end).</summary>
        public Action<int> EarnXp;

        public static ParkGameScreen Create(Transform parent, string id, float screenW = 0, float screenH = 0)
        {
            var s = Make<ParkGameScreen>(parent, "park game " + id, screenW, screenH);
            s._id = id;
            return s;
        }

        static bool _arLoaded;
        static void LoadAr()
        {
            if (_arLoaded) return;
            _arLoaded = true;
            var ta = Resources.Load<TextAsset>("Squishdoku/bodies");
            if (ta != null) { ParkRoster.Ar = ParkRoster.ParseAr(ta.text); Resources.UnloadAsset(ta); }
            // the Crib's gaits, for the games whose squishies are live creatures (Hug It Out)
            var wj = Resources.Load<TextAsset>("House/walk");
            if (wj != null) { ParkRoster.Walk = new SquishSquad.House.HouseWalk(wj.text); Resources.UnloadAsset(wj); }
        }

        // (a counted game keeps its best count apart from the old points: Hug It Out from 2026-12-13)
        bool _counted;
        string BestKey => KeyOf(_id, _counted);
        static string KeyOf(string id, bool counted) => "parkgames.v1." + id + (counted ? ".count" : "");
        (long, int) LoadBest() => Load(BestKey);
        static (long, int) Load(string key)
        {
            var s = PlayerPrefs.GetString(key, "");
            var p = s.Split('|');
            long sc = p.Length > 0 && long.TryParse(p[0], out var a) ? a : 0;
            int lv = p.Length > 1 && int.TryParse(p[1], out var b) ? b : 0;
            return (sc, lv);
        }

        /// <summary>A park game's best score saved on this device (0: none yet; the Game Park card's sign shows it).</summary>
        public static long SavedBest(string id)
        {
            if (Array.IndexOf(ParkGames.Ids, id) < 0) return 0;
            return Load(KeyOf(id, ParkGames.Make(id) is IParkCounted)).Item1;
        }

        protected override IScreenView Build(float wDp, float hDp)
        {
            LoadAr();
            SquishSquad.Audio.Snd.Open("park/pk_"); SquishSquad.Audio.Snd.Open(SfxOf(_id));   // (its own sounds, loaded ahead; let go in OnDisable)
            _amb = SquishSquad.Audio.Snd.Loop("amb/park");
            var game = ParkGames.Make(_id);
            _counted = game is IParkCounted;
            // (round 6) Hug It Out's live squishies: the collector's divisor 3 while it plays (GcTune.Roomy), 6 again after
            if (game is HugGame) { _roomy = true; SquishSquad.App.GcTune.Roomy(true); }
            _view = new ParkGameView(game, wDp, hDp, () => Clock.Now)
            {
                OnBack = Exit,
                Best = LoadBest,
                AdsFree = SquishSquad.Ui.AdHook.AdsFree(SquishSquad.Menu.CharactersPageLink.Get()?.Profile),   // (the ×2's ad: free with Remove Ads)
                Doubled = n => Earn?.Invoke(n),
                Finished = (score, level, coins, xp) =>
                {
                    var (bs, bl) = LoadBest();
                    PlayerPrefs.SetString(BestKey, Math.Max(bs, score) + "|" + Math.Max(bl, level));
                    PlayerPrefs.Save();
                    if (coins > 0) Earn?.Invoke(coins);
                    if (xp > 0) EarnXp?.Invoke(xp);
                },
            };
            ScreenHost.PreloadPictures(game.Pictures);
            _view.Open();
            if (Application.isPlaying && PerfLab.StagedOpen) { _stage?.Drop(); _stage = new SquishSquad.Ui.PieceStage(transform); _stageIdle = _stageFrames = 0; }
            _built = true;
            return _view;
        }

        protected override void Back() => _view?.Back();

        // a keyboard (the Editor, a Chromebook): 1-5, the arrows, space
        protected override void Frame()
        {
            if (_view == null) return;
            if (_stage != null)
            {
                _stageFrames++;
                if (_stage.Step()) _stageIdle++; else _stageIdle = 0;
                if (_stageIdle >= 2 || _stageFrames > 120) { _stage.Close(); _stage = null; }
            }
            for (int i = 0; i < 5; i++) if (Input.GetKeyDown(KeyCode.Alpha1 + i) || Input.GetKeyDown(KeyCode.Keypad1 + i)) _view.Key((i + 1).ToString());
            if (Input.GetKeyDown(KeyCode.UpArrow)) _view.Key("up");
            if (Input.GetKeyDown(KeyCode.DownArrow)) _view.Key("down");
            if (Input.GetKeyDown(KeyCode.LeftArrow)) _view.Key("left");
            if (Input.GetKeyDown(KeyCode.RightArrow)) _view.Key("right");
            if (Input.GetKeyDown(KeyCode.Space)) _view.Key("space");
        }

        bool _roomy;
        SquishSquad.Audio.ISndLoop _amb;
        static string SfxOf(string id) => id == "hug" ? "park/hg_" : id == "guess" ? "park/gs_" : id == "seesaw" ? "park/ss_" : id == "lift" ? "park/lf_" : "park/sq_";
        void OnDisable()
        {
            _amb?.Stop(); _amb = null; _view?.Quiet();
            SquishSquad.Audio.Snd.Shut("park/");
            _stage?.Drop(); _stage = null;
            if (_roomy) { _roomy = false; SquishSquad.App.GcTune.Roomy(false); }
            // its pictures freed with it (OPTIMIZATION.md: big pictures go when their part is over)
            ScreenHost.ForgetPictures("Park/games/");
            ScreenHost.ForgetPictures("Squishdoku/rooms/");
            ScreenHost.ForgetPictures("Squishdoku/bodies/");
            ScreenHost.ForgetPictures("Squishdoku/heads/");
        }

        /// <summary>Removes the screen (the host calls it from OnExit).</summary>
        public void Close() { if (this != null) Destroy(gameObject); }
    }
}
