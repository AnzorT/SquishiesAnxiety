// The kitchen feeding game in Unity (FeedView.cs: the game itself, pure C#): opened from the kitchen's FEED button
// (House/View/HouseScreen OpenFeed), a screen of its own over MY HOUSE with its own camera (the house's switched off
// under it, as under the yard games), its pieces through ScreenHost, the creature in its slot on the native rig.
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
        FeedView _view;
        AudioSource _au; readonly Dictionary<string, AudioClip> _clips = new Dictionary<string, AudioClip>();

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
            var s = Make<FeedScreen>(holder.transform, "feed screen", w, h);
            s._holder = holder; s._squad = squad; s._first = first; s._nameOf = nameOf;
            s._au = holder.AddComponent<AudioSource>(); s._au.playOnAwake = false;
            return s;
        }

        protected override IScreenView Build(float wDp, float hDp)
        {
            _view = new FeedView(wDp, hDp, _squad, _first, _nameOf, Roster.ReadText, () => Clock.Now)
            {
                Rig = this, OnBack = Exit, Sfx = Sfx,
                // each creature's meter, kept on the device (read when it's shown, written after a meal)
                MeterLoad = k => PlayerPrefs.HasKey(MeterKey + k) ? PlayerPrefs.GetFloat(MeterKey + k) : (double?)null,
                MeterSave = (k, v) =>
                {
                    double was = PlayerPrefs.HasKey(MeterKey + k) ? PlayerPrefs.GetFloat(MeterKey + k) : FeedView.MeterStart;
                    PlayerPrefs.SetFloat(MeterKey + k, (float)v); PlayerPrefs.Save();
                    MeterChanged?.Invoke(k, v - was);
                    if (v >= 100) SquishSquad.Screens.Achieve.Flag("feed.full");   // (Full Tummy)
                },
                // the achievements: meals, a favourite found (2026-12-11)
                Ate = lv => { SquishSquad.Screens.Achieve.Add("feed.meals"); if (lv >= 5) SquishSquad.Screens.Achieve.Flag("feed.fav"); },
            };
            return _view;
        }

        protected override void Back() => Exit();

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
            ["pick"] = "Audio/sfx/popOpen", ["give"] = "Audio/pop", ["love"] = "Audio/sfx/sparkle", ["no"] = "Audio/sfx/bonk",
            ["back"] = "Audio/sfx/swoosh", ["tap"] = "Audio/sfx/blip",
        };
        void Sfx(string n)
        {
            if (!SquishSquad.Audio.Sfx.EffectsOn || _au == null || !SfxPath.TryGetValue(n, out var path)) return;
            if (!_clips.TryGetValue(n, out var c)) { c = Resources.Load<AudioClip>(path); _clips[n] = c; }
            if (c != null) _au.PlayOneShot(c, 0.8f);
        }

        void OnDisable()
        {
            // its kitchen picture freed with it (OPTIMIZATION.md: big pictures go when their part is over)
            ScreenHost.ForgetPictures("Feed/");
        }

        /// <summary>Removes the screen and its camera (the host calls it from OnExit).</summary>
        public void Close() { if (_holder != null) Destroy(_holder); }
    }
}
