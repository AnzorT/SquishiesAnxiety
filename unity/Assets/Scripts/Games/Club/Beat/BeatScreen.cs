// Drop the Beat in Unity (2026-12-11; BeatFlowView: the cards, the booth and the song, pure C#): the Dance Club's DJ game,
// a screen of its own with its own camera and world (as Bubble Scrub's), its pieces through ScreenHost. Thin: what's here
// is what needs Unity: the moving pictures' quads drawn as meshes between the pieces (BeatScreen.Sprites.cs), the squad's
// and the crowd's photos made from their rigs while the screen runs (BeatScreen.Photos.cs), the song's clips played on
// the audio clock (BeatScreen.Music.cs), the room's pictures loaded in the background, the effects (BeatSounds on
// Snd.Synth), the save. The screen opens on its own first card (WHO'S DANCING, the game's title) under its own cover
// (the flow's first frame: the title on the club's dark), which fades once the room and the lights' atlas are in.
//   var s = BeatScreen.Create(parent, squadKeys, nameOf);  s.Fun = ...; s.RaiseFun = ...; s.Coins = ...; s.OnExit = () => s.Close();
using System;
using System.Collections.Generic;
using SquishSquad.App;
using SquishSquad.Screens;
using UnityEngine;

namespace SquishSquad.Games.Club.Beat
{
    public sealed partial class BeatScreen : ScreenViewHost
    {
        public const float Off = 56000;   // (its world, apart from the house's and the other games')
        const string SaveKey = "dropbeat.v1";
        const string Room = BeatFlowView.RoomPic, RoomLit = BeatFlowView.RoomLitPic;
        IList<string> _squad; Func<string, string> _nameOf;
        GameObject _holder;
        BeatFlowView _view;
        double _openedAt;

        /// <summary>A squishy's fun (the house's 'f' need, 0..100).</summary>
        public Func<string, double> Fun = _ => 70;
        /// <summary>Raise that squishy's fun by this much (a finished song: each dancer).</summary>
        public Action<string, double> RaiseFun;
        /// <summary>Coins won (a finished song).</summary>
        public Action<int> Coins;

        public static BeatScreen Create(Transform parent, IList<string> squad, Func<string, string> nameOf)
        {
            float w = Screen.width, h = Screen.height;
            var holder = new GameObject("drop the beat");
            holder.transform.SetParent(parent, false);
            holder.transform.localPosition = new Vector3(Off, 0, 0);
            var camGo = new GameObject("drop the beat camera");
            camGo.transform.SetParent(holder.transform, false);
            camGo.transform.localPosition = new Vector3(w / 2f, -h / 2f, -5f);
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = h / 2f; cam.depth = 20;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color32(0x0b, 0x06, 0x18, 0xff);   // (the sketch's page round the stage)
            cam.nearClipPlane = -10; cam.farClipPlane = 10;
            cam.allowHDR = false; cam.allowMSAA = false;
            var s = Make<BeatScreen>(holder.transform, "drop the beat screen", w, h);
            s._holder = holder; s._squad = OnFloor(squad); s._nameOf = nameOf;
            return s;
        }

        /// <summary>The squad minus those the sketch leaves out (its README: their rigs make a negative or NaN ellipse on some
        /// moves; Dunkie's photos came out jagged on the A15): they don't dance or cheer here.</summary>
        static readonly HashSet<string> Left = new HashSet<string> { "kiko", "teddy", "hoot", "leo", "panko", "acorn", "fawn", "moss", "sprout", "dunkie" };
        static IList<string> OnFloor(IList<string> squad)
        {
            var o = new List<string>(); if (squad == null) return o;
            foreach (var k in squad) if (!Left.Contains(k)) o.Add(k);
            return o;
        }

        protected override IScreenView Build(float wDp, float hDp)
        {
            _music = new BeatMusic(this);
            _photos = new BeatPhotos(this);
            _view = new BeatFlowView(wDp, hDp, _squad, () => Clock.Now)
            {
                OnBack = Exit, NameOf = _nameOf ?? (k => k),
                Fun = k => Fun != null ? Fun(k) : 70,
                RaiseFun = (k, v) => RaiseFun?.Invoke(k, v),
                Coins = c => Coins?.Invoke(c),
                Sound = render => SquishSquad.Audio.Snd.Synth(render),
                Haptic = SquishSquad.Audio.Snd.Haptic,
                LoadSave = () => PlayerPrefs.GetString(SaveKey, ""),
                SaveSave = r => { PlayerPrefs.SetString(SaveKey, r); PlayerPrefs.Save(); },
                Music = _music, Photos = _photos,
                StillSize = StillSize, ArtReady = ArtReady, PictureReady = p => _ready.Contains(p),
            };
            _openedAt = Clock.Now;
            // the room's two pictures in the background; the squad's stills decoded off the main thread
            Load(Room); Load(RoomLit);
            var stills = new List<string>();
            if (_squad != null) foreach (var k in _squad) if (!string.IsNullOrEmpty(k)) stills.Add("Characters/still/" + k + ".png");
            ScreenHost.DecodeAhead(stills);
            StartAtlas();
            _view.Open();
            return _view;
        }

        protected override void Back() => _view?.BackKey();
        /// <summary>The cards' pictures drawn a few a frame (new ones hidden till drawn): the opening never one long frame.</summary>
        protected override double DrawBudgetMs => 8;

        // the cover goes once the room is in, the lights' atlas drawn and the squad's rest photos made (or 4 s: the floor
        // fills in under the card meanwhile)
        bool ArtReady() => _ready.Contains(Room) && _atlasDone && (_photos.DancersReady || Clock.Now - _openedAt > 4000);

        // ---- the room's pictures, loaded off the frame (Resources.LoadAsync); ScreenHost's own load of them is then a look-up
        readonly HashSet<string> _ready = new HashSet<string>();
        readonly List<UnityEngine.Object> _held = new List<UnityEngine.Object>();
        void Load(string path)
        {
            var req = Resources.LoadAsync<Texture2D>(path);
            req.completed += _ =>
            {
                if (this == null || req.asset == null) return;
                _held.Add(req.asset); _ready.Add(path);
            };
        }

        protected override void Frame()
        {
            if (_view == null) return;
            _music.Step();
            StepAtlas();
            _photos.Step();
        }
        void LateUpdate() => DrawSprites();   // (the frame's quads: the pieces were taken in Update)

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
                Resources.UnloadAsset(ta);
            }
            _stillSize[key] = s;
            return s;
        }

        void OnDisable()
        {
            // its pictures, photos and sounds freed with it (OPTIMIZATION.md: big pictures go when their part is over)
            _music?.Dispose();
            _photos?.Dispose();
            FreeSprites();
            ScreenHost.ForgetPictures("Club/Beat/");
            ScreenHost.ForgetPictures("Characters/still/");
            foreach (var t in _held) if (t != null) Resources.UnloadAsset(t);
            _held.Clear(); _ready.Clear();
        }

        /// <summary>Removes the screen, its camera, its pictures and sounds (the host calls it from OnExit).</summary>
        public void Close() { if (_holder != null) Destroy(_holder); }
    }
}
