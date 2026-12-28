// Dance Machine in Unity (2026-12-11; MachineFlowView: the pages and the game, pure C#): a screen of its own with its own
// camera and world (as Bubble Scrub's), its pieces through ScreenHost (your dancer, and the rival in a battle, each a
// SlotCreature on the native rig; the crowd stills), the song (the sketch's synth rendered once:
// Resources/Audio/club/machine/song) scheduled on the audio clock and the notes judged on it, the hits' sounds made once
// and played the moment a button is pressed, every finger read (the round buttons take several at once) and the keys.
// The dancers' gaze is sent after the rig's step (NativeRig.AfterStep, as the feeding game's). 2026-12-11: the wheels'
// faces (the characters' stills) decoded as they come round, a finger's moves passed on (the wheels follow it), XP out.
//   var s = MachineScreen.Create(parent, squadKeys, nameOf);  s.Played = ...; s.Coins = ...; s.OnExit = () => s.Close();
using System;
using System.Collections.Generic;
using SquishSquad.App;
using SquishSquad.Audio;
using SquishSquad.Creatures;
using SquishSquad.Creatures.Js;
using SquishSquad.Screens;
using SquishSquad.Ui;
using UnityEngine;

namespace SquishSquad.Games.Club.Machine
{
    public sealed class MachineScreen : ScreenViewHost
    {
        public const float Off = 60000;   // (its world, apart from the house's, the menu's and the other games')
        IList<string> _squad; Func<string, string> _nameOf;
        GameObject _holder;
        MachineFlowView _view;

        /// <summary>A song danced to its end: who danced it (the dancer, an owned rival; the house makes them hungrier and
        /// sleepier).</summary>
        public Action<List<string>> Played;
        /// <summary>Coins won (a song danced to its end).</summary>
        public Action<int> Coins;
        /// <summary>XP won (a song danced to its end: the player's level).</summary>
        public Action<int> Xp;

        public static MachineScreen Create(Transform parent, IList<string> squad, Func<string, string> nameOf)
        {
            float w = Screen.width, h = Screen.height;
            var holder = new GameObject("dance machine");
            holder.transform.SetParent(parent, false);
            holder.transform.localPosition = new Vector3(Off, 0, 0);
            var camGo = new GameObject("dance machine camera");
            camGo.transform.SetParent(holder.transform, false);
            camGo.transform.localPosition = new Vector3(w / 2f, -h / 2f, -5f);
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = h / 2f; cam.depth = 20;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color32(0x14, 0x0a, 0x2c, 0xff);   // (the sketch's stage)
            cam.nearClipPlane = -10; cam.farClipPlane = 10;
            cam.allowHDR = false; cam.allowMSAA = false;
            var s = Make<MachineScreen>(holder.transform, "dance machine screen", w, h);
            s._holder = holder; s._squad = squad; s._nameOf = nameOf;
            return s;
        }

        // ---- the song on the audio clock -------------------------------------------------------------------------------------
        AudioSource _songSrc, _fxSrc;
        AudioClip _song;
        readonly List<AudioClip> _made = new List<AudioClip>();
        AudioClip[] _hit; AudioClip _miss, _fever;

        sealed class DspSong : IMachineSong
        {
            readonly MachineScreen _s;
            double _start, _pauseDsp, _last = double.NegativeInfinity, _lastDsp = -1, _rtAtDsp;
            bool _paused, _on;
            public DspSong(MachineScreen s) { _s = s; }
            // AudioSettings.dspTime moves a buffer at a time: smoothed with the real clock between its steps, never backwards
            double Dsp()
            {
                double dsp = AudioSettings.dspTime, rt = UnityEngine.Time.realtimeSinceStartupAsDouble;
                if (dsp != _lastDsp) { _lastDsp = dsp; _rtAtDsp = rt; }
                double est = dsp + Math.Min(0.1, rt - _rtAtDsp);
                if (est < _last) est = _last;
                _last = est;
                return est;
            }
            public void Start(double lead)
            {
                _on = true; _paused = false;
                _start = Dsp() + lead;
                var src = _s._songSrc;
                if (src == null) return;
                src.Stop();
                // (the music switch off: the clock runs, the song stays silent)
                if (Sfx.MusicOn && _s._song != null && _s._song.loadState == AudioDataLoadState.Loaded) { src.clip = _s._song; src.PlayScheduled(_start); }
            }
            public void Pause() { if (!_on || _paused) return; _paused = true; _pauseDsp = Dsp(); _s._songSrc?.Pause(); }
            public void Resume() { if (!_on || !_paused) return; _paused = false; _start += Dsp() - _pauseDsp; _s._songSrc?.UnPause(); }
            public void Stop() { _on = false; _paused = false; _s._songSrc?.Stop(); }
            public double Time => (_paused ? _pauseDsp : Dsp()) - _start;
        }

        static AudioClip Clip(string name, float[] pcm)
        {
            var c = AudioClip.Create(name, Math.Max(1, pcm.Length), 1, ChestSounds.Rate, false);
            c.SetData(pcm, 0);
            return c;
        }

        readonly List<AudioClip> _files = new List<AudioClip>();
        AudioClip FileOr(string n, Func<float[]> make)
        {
            var c = Resources.Load<AudioClip>("Audio/club/machine/" + n);
            if (c == null) { c = Clip("dm " + n, make()); _made.Add(c); return c; }
            if (c.loadState == AudioDataLoadState.Unloaded) c.LoadAudioData();
            _files.Add(c); return c;
        }

        void PlaySfx(int kind, int lane)
        {
            if (!Sfx.EffectsOn || _fxSrc == null) return;
            var c = kind == MachineGame.SndHit ? _hit[Mathf.Clamp(lane, 0, 3)] : kind == MachineGame.SndMiss ? _miss : _fever;
            if (c != null) _fxSrc.PlayOneShot(c);
        }

        protected override IScreenView Build(float wDp, float hDp)
        {
            _songSrc = gameObject.AddComponent<AudioSource>(); _songSrc.playOnAwake = false; _songSrc.loop = false; _songSrc.volume = 1;
            _fxSrc = gameObject.AddComponent<AudioSource>(); _fxSrc.playOnAwake = false;
            _song = Resources.Load<AudioClip>("Audio/club/machine/song");
            if (_song != null && _song.loadState == AudioDataLoadState.Unloaded) _song.LoadAudioData();
            // the files (2026-12-28: club/machine/*), read in the background; one that isn't there is made as before
            // the effects made once (a few ms): a hit plays the frame its button goes down, not a worker's frame later
            _hit = new AudioClip[4];
            for (int l = 0; l < 4; l++) _hit[l] = FileOr("hit" + l, () => MachineSounds.Hit(l));
            _miss = FileOr("miss", MachineSounds.Miss);
            _fever = FileOr("fever", MachineSounds.Fever);
            _view = new MachineFlowView(wDp, hDp, _squad, () => Clock.Now)
            {
                OnBack = Exit, NameOf = _nameOf ?? (k => k),
                Played = keys => Played?.Invoke(keys),
                Coins = c => Coins?.Invoke(c),
                Xp = x => Xp?.Invoke(x),
                StillSize = StillSize,
                Want = WantStill,
                Sfx = PlaySfx,
                Synth = render => Snd.Synth(render),
                Song = new DspSong(this),
                Ready = _isReady ??= IsReady,
                Bot = SquishSquad.App.PerfLab.MachineBot,
            };
            _view.Open();
            // the pictures in the background, the club and the cabinet first, then the crowd's frames
            Load(_view.AllPictures());
            return _view;
        }

        /// <summary>The cards and the HUD drawn a few a frame as it opens (new ones hidden till drawn): no long first frame.</summary>
        protected override double DrawBudgetMs => 8;

        // ---- the pictures, loaded off the frame (Resources.LoadAsync); a piece shows one once it's here (as Air Hockey's) ------
        readonly HashSet<string> _ready = new HashSet<string>();
        readonly List<UnityEngine.Object> _held = new List<UnityEngine.Object>();
        Func<string, bool> _isReady;
        bool IsReady(string path) => _ready.Contains(path);
        void Load(IEnumerable<string> paths)
        {
            foreach (var path in paths)
            {
                var p = path;
                var req = Resources.LoadAsync<Texture2D>(p);
                req.completed += _ =>
                {
                    if (this == null || req.asset == null) return;
                    _held.Add(req.asset); _ready.Add(p);   // (ScreenHost's own Resources.Load of it is then only a look-up)
                };
            }
        }

        // the wheels' faces (the characters' stills, .png.bytes): decoded off the main thread as they come round, once each
        readonly HashSet<string> _wanted = new HashSet<string>();
        readonly string[] _one = new string[1];
        void WantStill(string path)
        {
            if (path == null || !_wanted.Add(path)) return;
            _one[0] = path; ScreenHost.DecodeAhead(_one);
        }
        // a still's size (its PNG's header: the face keeps its shape), once a squishy (as Air Hockey's)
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

        protected override void Back() => _view?.Back();
        // (every finger is read here, Frame: the round buttons take several at once)
        protected override bool TakesTouches => false;

        static readonly KeyCode[][] Keys =
        {
            new[] { KeyCode.LeftArrow, KeyCode.A, KeyCode.D }, new[] { KeyCode.DownArrow, KeyCode.S, KeyCode.F },
            new[] { KeyCode.UpArrow, KeyCode.W, KeyCode.J }, new[] { KeyCode.RightArrow, KeyCode.K, KeyCode.L },
        };
        bool _mouseDown;
        protected override void Frame()
        {
            if (_view == null) return;
            float k = UiPiece.PxPerDp, sh = Screen.height;
            for (int d = 0; d < 4; d++)
                foreach (var kc in Keys[d])
                {
                    if (Input.GetKeyDown(kc)) _view.Key(d, true);
                    if (Input.GetKeyUp(kc)) _view.Key(d, false);
                }
            int n = Input.touchCount;
            if (n > 0)
                for (int i = 0; i < n; i++)
                {
                    var t = Input.GetTouch(i);
                    if (t.phase == TouchPhase.Began) _view.Touch(t.fingerId, t.position.x / k, (sh - t.position.y) / k, true);
                    else if (t.phase == TouchPhase.Moved) _view.TouchMove(t.fingerId, t.position.x / k, (sh - t.position.y) / k);
                    else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) _view.Touch(t.fingerId, t.position.x / k, (sh - t.position.y) / k, false);
                }
            else
            {
                var p = Input.mousePosition;
                if (Input.GetMouseButtonDown(0)) { _mouseDown = true; _view.Touch(-1, p.x / k, (sh - p.y) / k, true); }
                else if (_mouseDown && Input.GetMouseButtonUp(0)) { _mouseDown = false; _view.Touch(-1, p.x / k, (sh - p.y) / k, false); }
                else if (_mouseDown) _view.TouchMove(-1, p.x / k, (sh - p.y) / k);
            }
            if (!_gazeQueued) { _gazeQueued = true; NativeRig.AfterStep(_gazeNow ??= GazeNow); }
        }

        // the dancers' eyes (the moves' gx / gy: the rig's pointer), sent when they move
        bool _gazeQueued; Action _gazeNow;
        readonly double[] _gx = { double.NaN, double.NaN }, _gy = { double.NaN, double.NaN };
        readonly int[] _gzRig = { -1, -1 };
        void GazeNow()
        {
            _gazeQueued = false;
            if (_view == null) return;
            for (int i = 0; i < 2; i++)
            {
                var r = _view.DancerRig(i);
                if (r == null || r.Mounted < 0) continue;
                double x = _view.GazeX(i), y = _view.GazeY(i);
                if (r.Mounted == _gzRig[i] && Math.Abs(x - _gx[i]) < 0.3 && Math.Abs(y - _gy[i]) < 0.3) continue;
                _gzRig[i] = r.Mounted; _gx[i] = x; _gy[i] = y;
                try { RigHost.Gaze(r.Mounted, true, x, y); } catch (Exception) { }
            }
        }

        void OnDisable()
        {
            _view?.Song?.Stop();
            // its pictures and sounds freed with it (OPTIMIZATION.md: big pictures go when their part is over)
            ScreenHost.ForgetPictures(MachineFlowView.Res);
            // (and the faces the wheels decoded: a long spin through the squad could keep dozens)
            foreach (var p in _wanted) ScreenHost.ForgetPictures(p);
            _wanted.Clear();
            _held.Clear(); _ready.Clear();
            foreach (var c in _made) if (c != null) Destroy(c);
            _made.Clear();
            foreach (var c in _files) if (c != null) { c.UnloadAudioData(); Resources.UnloadAsset(c); }
            _files.Clear();
            if (_song != null) { _song.UnloadAudioData(); Resources.UnloadAsset(_song); _song = null; }
        }

        /// <summary>Removes the screen and its camera (the host calls it from OnExit).</summary>
        public void Close() { if (_holder != null) Destroy(_holder); }
    }
}
