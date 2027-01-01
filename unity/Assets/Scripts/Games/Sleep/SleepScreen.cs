// The bedroom's games in Unity (2026-12-01; SleepFlowView.cs: the pages and the game, pure C#): opened from the
// bedroom's BEDROOM GAMES button (House/View/HouseScreen OpenSleep), a screen of its own over MY HOUSE with its own
// camera (the house's switched off under it, as under the feeding game and the yard games), its pieces through
// ScreenHost (the squad and Mama Paws each a SlotCreature on the native rig), its sounds made as the prototype makes
// them (SleepSounds on Snd.Synth: the effects switch included).
//   var s = SleepScreen.Create(parent, ownedKeys, nameOf);  s.Energy = ...; s.Rested = ...; s.Coins = ...; s.OnExit = ...;
using System;
using System.Collections.Generic;
using SquishSquad.App;
using SquishSquad.Screens;
using SquishSquad.Ui;
using UnityEngine;

namespace SquishSquad.Games.Sleep
{
    public sealed class SleepScreen : ScreenViewHost
    {
        const float Off = 32000;   // (its world, apart from the house's, the menu's and the feeding game's)
        const string RecordKey = "sleepover.v1";
        IList<string> _owned; Func<string, string> _nameOf;
        GameObject _holder;
        SleepFlowView _view;

        /// <summary>A squishy's energy (the house's 'e'), the squad slept (their keys, the energy each gets back), coins won.</summary>
        public Func<string, double> Energy = _ => 70;
        public Action<IList<string>, double> Rested;
        public Action<int> Coins;
        /// <summary>Is Shh! Sleepover open (a bed bought), and what its card says to buy when it isn't.</summary>
        public bool Unlocked = true;
        public string NeedText;
        /// <summary>How many the bed owned holds (HouseBedroom.MaxPlayers: 1..6).</summary>
        public int Cap = SleepGame.MaxSquad;
        /// <summary>The next bed up, what it costs, how many it holds (null at the biggest).</summary>
        public string MoreText;

        public static SleepScreen Create(Transform parent, IList<string> owned, Func<string, string> nameOf)
        {
            float w = Screen.width, h = Screen.height;
            var holder = new GameObject("sleepover");
            holder.transform.SetParent(parent, false);
            holder.transform.localPosition = new Vector3(Off, 0, 0);
            var camGo = new GameObject("sleepover camera");
            camGo.transform.SetParent(holder.transform, false);
            camGo.transform.localPosition = new Vector3(w / 2f, -h / 2f, -5f);
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = h / 2f; cam.depth = 20;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color32(0x2b, 0x1a, 0x3a, 0xff);
            cam.nearClipPlane = -10; cam.farClipPlane = 10;
            cam.allowHDR = false; cam.allowMSAA = false;   // (as the menu's and the yard games': no float or multisampled screen)
            var s = Make<SleepScreen>(holder.transform, "sleepover screen", w, h);
            s._holder = holder; s._owned = owned; s._nameOf = nameOf;
            return s;
        }

        protected override IScreenView Build(float wDp, float hDp)
        {
            SquishSquad.Audio.Snd.Open("sleep/");   // (its own sounds, loaded ahead; let go in OnDisable)
            // the squad's channels and pillows go into the rigs' realm once a frame, when no step is running (SleepLink)
            SleepPlay.Realm = a => SquishSquad.Creatures.NativeRig.AfterStep(a);
            // the night's pictures read in the background now, not all in its first frame (under the night's card)
            ScreenHost.PreloadPictures(SleepPlay.Pictures);
            // the games page's poster card decoded off the main thread (1508 x 946 PNG bytes; its piece shows once it's in)
            if (Application.isPlaying) ScreenHost.DecodeAhead(new[] { Unlocked ? SleepFlowView.Poster : SleepFlowView.PosterLock });
            SquishSquad.Games.Shared.HubsData.LoadXml ??= path => Resources.Load<TextAsset>(path)?.text;
            SquishSquad.Ui.Cards.Card.LoadXml ??= n => Resources.Load<TextAsset>("Cards/" + n)?.text;
            if (SquishSquad.Games.Shared.HubsData.Current == null)
            {
                var t = Resources.Load<TextAsset>("Hubs/hubs");
                if (t != null) SquishSquad.Games.Shared.HubsData.Current = JsonUtility.FromJson<SquishSquad.Games.Shared.HubsData>(t.text);
            }
            _view = new SleepFlowView(wDp, hDp, _owned, () => Clock.Now)
            {
                OnBack = Exit, NameOf = _nameOf ?? (k => k), Energy = Energy, Unlocked = Unlocked, Cap = Cap, MoreText = MoreText,
                Sound = render => SquishSquad.Audio.Snd.Synth(render),
                Haptic = SquishSquad.Audio.Snd.Haptic,
                Rested = (keys, gain) => Rested?.Invoke(keys, gain),
                Coins = n => Coins?.Invoke(n),
                // Blitz's twist pictures: the next one loaded in the background while a night plays, an old one freed
                Preload = path => ScreenHost.PreloadPictures(new[] { path }),
                Forget = path => ScreenHost.ForgetPictures(path),
                LoadRecord = () => PlayerPrefs.GetString(RecordKey, ""),
                SaveRecord = r => { PlayerPrefs.SetString(RecordKey, r); PlayerPrefs.Save(); },
                // the achievements (2026-12-11): the PERFECT hides counted, the record read again
                Finished = perfect => { SquishSquad.Screens.Achieve.Add("sleep.perfect", perfect); SquishSquad.Screens.Achieve.Poke(); },
            };
            if (!string.IsNullOrEmpty(NeedText)) _view.NeedText = NeedText;
            _view.Open(SleepFlowView.Page.Games);
            return _view;
        }

        protected override void Back() => _view?.Back();

        // the space key holds too (the Editor, a keyboard)
        protected override void Frame()
        {
            if (_view?.Now == SleepFlowView.Page.Play && _view.Game != null)
            {
                if (Input.GetKeyDown(KeyCode.Space)) _view.Game.Hold = true;
                if (Input.GetKeyUp(KeyCode.Space)) _view.Game.Hold = false;
            }
        }

        void OnApplicationPause(bool paused) { if (paused && _view?.Game != null) _view.Game.Hold = false; }

        void OnDisable()
        {
            SquishSquad.Audio.Snd.Shut("sleep/");
            // its pictures freed with it (OPTIMIZATION.md: big pictures go when their part is over)
            ScreenHost.ForgetPictures("Sleep/");
            ScreenHost.ForgetPictures("Posters/sleepover");
            ScreenHost.ForgetPictures("Characters/still/");
            ScreenHost.ForgetPictures("Yard/page/bg");
        }

        // ---- the first-run tutorial's (App/Tutorial.cs step 7) ----
        /// <summary>The page shown (null: not made yet), where a thing is (dp, SleepFlowView.BoxOf's; null till it's in),
        /// who's picked, the night's stars.</summary>
        public SleepFlowView.Page? Page => _view?.Now;
        public (float x, float y, float w, float h)? BoxOf(string what) => Settled ? _view?.BoxOf(what) : null;
        public bool Picked(string key) => _view != null && _view.Picked.Contains(key);
        public int Stars => _view?.Stars ?? 0;
        /// <summary>Leaves it, as its back orb on BEDROOM GAMES does (the host's OnExit).</summary>
        public void Leave() => Exit();

        /// <summary>Removes the screen and its camera (the host calls it from OnExit).</summary>
        public void Close() { if (_holder != null) Destroy(_holder); }
    }
}
