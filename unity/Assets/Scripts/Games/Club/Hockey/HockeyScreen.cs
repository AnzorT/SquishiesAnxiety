// Air Hockey in Unity (2026-12-11; HockeyFlowView.cs: the cards and the game, pure C#): played on the Dance Club's LED
// glow air hockey table, a screen of its own with its own camera and world (as Bubble Scrub's), its pieces through
// ScreenHost, the rival a SlotCreature on the native rig (two mounts: whole, and its arms over the table), its sounds
// made as the sketch makes them (HockeySounds on Snd.Synth). Thin: the pictures loaded in the background (the room of the
// rival picked, the rest once), the arena's lights drawn as four meshes, the rival's trip to the rig after its step.
//   var s = HockeyScreen.Create(parent, squadKeys, nameOf);  s.Played = ...; s.Coins = ...; s.OnExit = () => s.Close();
using System;
using System.Collections.Generic;
using SquishSquad.App;
using SquishSquad.Creatures;
using SquishSquad.Screens;
using SquishSquad.Ui;
using UnityEngine;

namespace SquishSquad.Games.Club.Hockey
{
    public sealed class HockeyScreen : ScreenViewHost
    {
        public const float Off = 64000;   // (its world, apart from the house's and the other games')
        const string RecordKey = "airhockey.best";
        IList<string> _squad; Func<string, string> _nameOf;
        GameObject _holder;
        Camera _cam;
        HockeyFlowView _view;

        /// <summary>A finished match: who played it (the rival, when it's the player's own; the house makes it hungrier and
        /// sleepier).</summary>
        public Action<List<string>> Played;
        /// <summary>Coins won (a finished match).</summary>
        public Action<int> Coins;

        public static HockeyScreen Create(Transform parent, IList<string> squad, Func<string, string> nameOf)
        {
            float w = Screen.width, h = Screen.height;
            var holder = new GameObject("air hockey");
            holder.transform.SetParent(parent, false);
            holder.transform.localPosition = new Vector3(Off, 0, 0);
            var camGo = new GameObject("air hockey camera");
            camGo.transform.SetParent(holder.transform, false);
            camGo.transform.localPosition = new Vector3(w / 2f, -h / 2f, -5f);
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = h / 2f; cam.depth = 20;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color32(0x14, 0x0b, 0x28, 0xff);   // (the sketch's #s)
            cam.nearClipPlane = -10; cam.farClipPlane = 10;
            cam.allowHDR = false; cam.allowMSAA = false;
            var s = Make<HockeyScreen>(holder.transform, "air hockey screen", w, h);
            s._holder = holder; s._squad = squad; s._nameOf = nameOf; s._cam = cam;
            return s;
        }

        protected override IScreenView Build(float wDp, float hDp)
        {
            SquishSquad.Audio.Snd.Open("club/hockey/");   // (its own sounds, loaded ahead; let go in OnDisable)
            _view = new HockeyFlowView(wDp, hDp, _squad, () => Clock.Now)
            {
                OnBack = Exit, NameOf = _nameOf ?? (k => k),
                Played = keys => Played?.Invoke(keys),
                Coins = c => Coins?.Invoke(c),
                Sound = render => SquishSquad.Audio.Snd.Synth(render),
                Haptic = SquishSquad.Audio.Snd.Haptic,
                StillSize = StillSize,
                LoadRecord = () => PlayerPrefs.GetString(RecordKey, ""),
                SaveRecord = r => { PlayerPrefs.SetString(RecordKey, r); PlayerPrefs.Save(); },
            };
            _view.Play.Ready = _isReady ??= IsReady;
            // the pictures, in the background: the first rival's room first, then the rest (the fans, the mallets, the puck)
            Load(HockeyPlay.RoomPictures(_view.Play.RivalKey));
            Load(HockeyPlay.CommonPictures());
            _roomAsked = _view.Play.RivalKey;
            ScreenHost.DecodeAhead(_view.Stills());
            LoadAtlas();
            return _view;
        }

        protected override void Back() => _view?.Back();
        /// <summary>The cards and the scoreboard drawn a few a frame (new ones hidden till drawn): the opening never one long frame.</summary>
        protected override double DrawBudgetMs => 8;

        // ---- the pictures, loaded off the frame (Resources.LoadAsync); a piece shows one once it's here --------------------
        readonly HashSet<string> _ready = new HashSet<string>();
        readonly HashSet<string> _asked = new HashSet<string>();
        readonly List<UnityEngine.Object> _held = new List<UnityEngine.Object>();
        Func<string, bool> _isReady;
        string _roomAsked;
        bool IsReady(string path) => _ready.Contains(path);
        void Load(IEnumerable<string> paths)
        {
            foreach (var path in paths)
            {
                if (!_asked.Add(path)) continue;
                var p = path;
                var req = Resources.LoadAsync<Texture2D>(p);
                req.completed += _ =>
                {
                    if (this == null || req.asset == null) return;
                    _held.Add(req.asset); _ready.Add(p);   // (ScreenHost's own Resources.Load of it is then only a look-up)
                };
            }
        }

        // ---- the arena's lights: four meshes on the atlas, between the pieces (HockeyBatch.At) ---------------------------
        Texture2D _atlas;
        Material _mat;
        readonly MeshFilter[] _mf = new MeshFilter[4];
        readonly MeshRenderer[] _mr = new MeshRenderer[4];
        Vector3[] _v; Vector2[] _uv; Color32[] _c; int[] _tri;
        void LoadAtlas()
        {
            var req = Resources.LoadAsync<Texture2D>(HockeyArt.Dir + "atlas");
            req.completed += _ => { if (this != null) _atlas = req.asset as Texture2D; };
        }
        void EnsureMeshes()
        {
            if (_mat != null || _atlas == null) return;
            _mat = new Material(Shader.Find("Sprites/Default")) { mainTexture = _atlas };
            int n = HockeyBatch.Max;
            _v = new Vector3[n * 4]; _uv = new Vector2[n * 4]; _c = new Color32[n * 4]; _tri = new int[n * 6];
            for (int i = 0; i < _mf.Length; i++)
            {
                var go = new GameObject("air hockey lights " + i);
                go.transform.SetParent(transform, false);
                var mesh = new Mesh { name = "air hockey lights " + i }; mesh.MarkDynamic();
                _mf[i] = go.AddComponent<MeshFilter>(); _mf[i].sharedMesh = mesh;
                _mr[i] = go.AddComponent<MeshRenderer>(); _mr[i].sharedMaterial = _mat;
            }
        }
        void DrawBatches()
        {
            EnsureMeshes();
            if (_mat == null || _view == null) return;
            var b = _view.Play.Batches;
            float k = UiPiece.PxPerDp, iw = 1f / HockeyBatch.AtlasW, ih = 1f / HockeyBatch.AtlasH;
            for (int i = 0; i < b.Length; i++)
            {
                var q = b[i]; var mesh = _mf[i].sharedMesh;
                int n = q.N;
                _mr[i].sortingOrder = 2 * q.At;   // (between piece At - 1 and piece At: ScreenHost's orders are 1 + 2i)
                mesh.Clear();
                if (n == 0) { _mr[i].enabled = false; continue; }
                _mr[i].enabled = true;
                for (int j = 0; j < n * 4; j++)
                {
                    _v[j] = new Vector3(q.Xy[2 * j] * k, -q.Xy[2 * j + 1] * k, 0);
                    _uv[j] = new Vector2(q.Uv[2 * j] * iw, 1 - q.Uv[2 * j + 1] * ih);
                    int o = 4 * j; _c[j] = new Color32(q.Rgba[o], q.Rgba[o + 1], q.Rgba[o + 2], q.Rgba[o + 3]);
                }
                for (int j = 0; j < n; j++) { int t = 6 * j, v = 4 * j; _tri[t] = v; _tri[t + 1] = v + 1; _tri[t + 2] = v + 2; _tri[t + 3] = v; _tri[t + 4] = v + 2; _tri[t + 5] = v + 3; }
                mesh.SetVertices(_v, 0, n * 4); mesh.SetUVs(0, _uv, 0, n * 4); mesh.SetColors(_c, 0, n * 4); mesh.SetTriangles(_tri, 0, n * 6, 0, false);
                mesh.bounds = new Bounds(new Vector3(Screen.width / 2f, -Screen.height / 2f, 0), new Vector3(Screen.width * 2f, Screen.height * 2f, 1));
            }
        }

        // ---- each frame ------------------------------------------------------------------------------------------------------
        bool _rigQueued;
        Action _rigNow;
        protected override void Frame()
        {
            if (_view == null) return;
            var play = _view.Play;
            // a rival picked: its room's pictures (the others' stay till the game closes: a few MB each)
            if (_roomAsked != play.RivalKey) { _roomAsked = play.RivalKey; Load(HockeyPlay.RoomPictures(_roomAsked)); }
            // the rival's trip to the rig, after its step (its paws and head read, its channels and gaze written)
            if (!_rigQueued && play.RigA >= 0) { _rigQueued = true; NativeRig.AfterStep(_rigNow ??= RigNow); }
        }
        void RigNow()
        {
            _rigQueued = false;
            if (_view == null) return;
            var play = _view.Play;
            play.AfterStep();
            Host.MoveRig(play.RivalPiece); Host.MoveRig(play.ArmsPiece);
        }

        void LateUpdate() => DrawBatches();   // (the frame's quads: the pieces were taken in Update)

        void OnApplicationPause(bool paused) { if (paused) _view?.Suspend(); }
        void OnApplicationFocus(bool focus) { if (!focus) _view?.Suspend(); }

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
            SquishSquad.Audio.Snd.Shut("club/hockey/");
            { var rig = _view?.Play.Rig; if (rig != null) NativeRig.AfterStep(rig.Release); }
            // its pictures freed with it (OPTIMIZATION.md: big pictures go when their part is over)
            ScreenHost.ForgetPictures(HockeyArt.Dir);
            foreach (var t in _held) if (t != null) Resources.UnloadAsset(t);   // (a rival's room loaded but never shown)
            _held.Clear(); _ready.Clear(); _asked.Clear();
            ScreenHost.ForgetPictures("Characters/still/");
            if (_atlas != null) { Resources.UnloadAsset(_atlas); _atlas = null; }
            if (_mat != null) { Destroy(_mat); _mat = null; }
            foreach (var f in _mf) if (f != null && f.sharedMesh != null) Destroy(f.sharedMesh);
        }

        /// <summary>Removes the screen, its camera, its pictures and sounds (the host calls it from OnExit).</summary>
        public void Close() { if (_holder != null) Destroy(_holder); }
    }
}
