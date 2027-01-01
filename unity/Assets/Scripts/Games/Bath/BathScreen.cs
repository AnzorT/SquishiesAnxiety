// The bathroom's games in Unity (2026-12-08; BathFlowView.cs: the pages and the game, pure C#): opened from the
// bathroom's BATHROOM GAMES button (House/View/HouseScreen OpenBath), a screen of its own over MY HOUSE with its own
// camera (the house's switched off under it, as under the Sleepover and the feeding game), its pieces through ScreenHost
// (the squad each a SlotCreature on the native rig, mounted on the rig's thread one after another: RigSlot.Later), its
// sounds made as the sketch makes them (BathSounds on Snd.Synth: the effects switch included). The squishy in the tub's
// face is read after the rig's step (NativeRig.AfterStep, one cached call: the frame never waits for it).
//   var s = BathScreen.Create(parent, ownedKeys, nameOf);  s.Clean = ...; s.SetClean = ...; s.Tier = ...; s.OnExit = ...;
using System;
using System.Collections.Generic;
using SquishSquad.App;
using SquishSquad.Creatures;
using SquishSquad.Screens;
using UnityEngine;

namespace SquishSquad.Games.Bath
{
    public sealed class BathScreen : ScreenViewHost
    {
        const float Off = 34000;   // (its world, apart from the house's, the menu's, the Sleepover's and the feeding game's)
        const string RecordKey = "bubblescrub.v1";
        IList<string> _owned; Func<string, string> _nameOf;
        GameObject _holder;
        BathFlowView _view;

        /// <summary>A squishy's clean meter (the house's 'c', 0..100), and setting it (0..100).</summary>
        public Func<string, double> Clean = _ => 50;
        public Action<string, double> SetClean;
        /// <summary>The bathroom's renovation tier (1-5: its wall's catalog number).</summary>
        public int Tier = 2;
        /// <summary>The tub (1..6: HouseBath.TubOf, the best Primary Tub owned) and the next one up (null: none).</summary>
        public int Tub = 3;
        public string MoreText;

        public static BathScreen Create(Transform parent, IList<string> owned, Func<string, string> nameOf)
        {
            float w = Screen.width, h = Screen.height;
            var holder = new GameObject("bubble scrub");
            holder.transform.SetParent(parent, false);
            holder.transform.localPosition = new Vector3(Off, 0, 0);
            var camGo = new GameObject("bubble scrub camera");
            camGo.transform.SetParent(holder.transform, false);
            camGo.transform.localPosition = new Vector3(w / 2f, -h / 2f, -5f);
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = h / 2f; cam.depth = 20;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color32(0xcf, 0xee, 0xe8, 0xff);   // (the sketch's stage: under the room moved aside)
            cam.nearClipPlane = -10; cam.farClipPlane = 10;
            cam.allowHDR = false; cam.allowMSAA = false;   // (as the menu's and the Sleepover's: no float or multisampled screen)
            var s = Make<BathScreen>(holder.transform, "bubble scrub screen", w, h);
            s._holder = holder; s._owned = owned; s._nameOf = nameOf;
            return s;
        }

        protected override IScreenView Build(float wDp, float hDp)
        {
            SquishSquad.Audio.Snd.Open("bath/");   // (its own sounds, loaded ahead; let go in OnDisable)
            // the games page's poster card decoded off the main thread (1508 x 946 PNG bytes; its piece shows once it's in)
            if (Application.isPlaying) ScreenHost.DecodeAhead(new[] { BathFlowView.Poster });
            _view = new BathFlowView(wDp, hDp, _owned, () => Clock.Now)
            {
                OnBack = Exit, NameOf = _nameOf ?? (k => k), Tier = Tier, Tub = Tub, MoreText = MoreText,
                Clean = k => Clean != null ? Clean(k) : 50,
                SetClean = (k, v) => SetClean?.Invoke(k, v),
                Sound = render => SquishSquad.Audio.Snd.Synth(render),
                Haptic = SquishSquad.Audio.Snd.Haptic,
                StillSize = StillSize,
                LoadRecord = () => PlayerPrefs.GetString(RecordKey, ""),
                SaveRecord = r => { PlayerPrefs.SetString(RecordKey, r); PlayerPrefs.Save(); SquishSquad.Screens.Achieve.Poke(); },
                // (the achievements: the most bathed at once; the baths and who had one are the record's, Achieve.Local)
                Bathed = n => SquishSquad.Screens.Achieve.Max("scrub.most", n),
                // (HOW TO PLAY doesn't open by itself over the first-run tutorial's bath)
                NoHelpYet = () => Tutorial.Running,
            };
            _view.Open(BathFlowView.Page.Games);
            return _view;
        }

        protected override void Back() => _view?.Back();

        // the squishies' faces read once the rig's step is done (queued once a frame, while the room is up)
        bool _readQueued;
        Action _readNow;
        Func<int, double[], bool> _read, _rest;
        Func<int, bool> _noShadow;
        protected override void Frame()
        {
            if (_view == null || _view.Now == BathFlowView.Page.Games || _readQueued) return;
            _readQueued = true;
            NativeRig.AfterStep(_readNow ??= ReadNow);
        }
        void ReadNow()
        {
            _readQueued = false;
            _view?.Play.ReadPoints(_read ??= BathRigPoints.Read, _rest ??= BathRigPoints.Rest, _noShadow ??= BathRigPoints.HideShadow);
        }

        // a still's size (its PNG's header: the tile keeps its shape), once a squishy
        readonly Dictionary<string, (int, int)> _stillSize = new Dictionary<string, (int, int)>();
        (int w, int h) StillSize(string key)
        {
            if (_stillSize.TryGetValue(key, out var s)) return s;
            s = (300, 330);
            var ta = Resources.Load<TextAsset>("Characters/still/" + key + ".png");
            if (ta != null)
            {
                var b = ta.bytes;
                if (b.Length > 24) s = ((b[16] << 24) | (b[17] << 16) | (b[18] << 8) | b[19], (b[20] << 24) | (b[21] << 16) | (b[22] << 8) | b[23]);
            }
            _stillSize[key] = s;
            return s;
        }

        void OnDisable()
        {
            SquishSquad.Audio.Snd.Shut("bath/");
            // its pictures freed with it (OPTIMIZATION.md: big pictures go when their part is over)
            ScreenHost.ForgetPictures("Bath/");
            ScreenHost.ForgetPictures(BathFlowView.Poster);
            ScreenHost.ForgetPictures("Characters/still/");
            ScreenHost.ForgetPictures("Yard/page/bg");
        }

        // ---- the first-run tutorial's (App/Tutorial.cs step 6) ----
        /// <summary>The page shown (null: not made yet), where a thing is (dp, BathFlowView.BoxOf's; null till it's in),
        /// who's picked.</summary>
        public BathFlowView.Page? Page => _view?.Now;
        public (float x, float y, float w, float h)? BoxOf(string what) => Settled ? _view?.BoxOf(what) : null;
        public bool Picked(string key) => _view != null && _view.Picked(key);
        /// <summary>Leaves it, as its back orb on BATHROOM GAMES does (the host's OnExit).</summary>
        public void Leave() => Exit();

        /// <summary>Removes the screen and its camera (the host calls it from OnExit).</summary>
        public void Close() { if (_holder != null) Destroy(_holder); }
    }
}
