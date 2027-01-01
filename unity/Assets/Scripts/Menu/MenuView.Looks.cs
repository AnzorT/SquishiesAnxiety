// The house behind the menu (2026-12-29): the season's and level's exported picture, or the player's HOUSE DESIGN
// (Screens/Common/IslandLook), whose drawing (gzip SVG, ~10 KB) is made into a picture on the device as the Game Park's is
// (MenuView.Park.cs ParkJob: read, parsed and planned on a worker, drawn a few tiles a frame, kept on the device, so from
// the second time on it's only read back). It's the size it's shown at. Asked for ahead (HouseAhead / HouseReady): behind
// the start-up screen (MenuScreen.Opening), before a new level's menu is made (MenuScreen.RebuildSoon), and while a design
// is being chosen (StepLook: the house standing changes in place when its new picture is ready).
using System;
using SquishSquad.App;
using SquishSquad.Screens;
using SquishSquad.Vector;
using UnityEngine;

namespace SquishSquad.Menu
{
    public sealed partial class MenuView
    {
        /// <summary>The house design this menu shows (null: the classic house).</summary>
        public string Look { get; private set; }

        // the house's picture on screen: its texture, and the scene units a px of it is and its top-left is at
        Renderer _scene; Texture _sceneTex;
        float _sceneU, _sceneOx, _sceneOy;
        string _houseKeyHere;          // (a design's: its picture's key)

        // ---- a design's picture, made ahead: one at a time, for whichever menu takes it ----
        static ParkJob _houseJob; static RenderTexture _houseRt; static string _houseKey;

        // the picture reaches over the scene as the exported ones do: 60 units past its sides, 20 past its top and foot
        // (`s` px a unit: the screen's own, at most 1.25 times the A15's)
        static float HouseScale(MenuLayout l, float w, float h) => Mathf.Min(Mathf.Max(w / l.scene.viewBox[2], h / l.scene.viewBox[3]), 1.25f / l.scene.unitsPerPx);
        static string HouseKey(MenuLayout l, string look, string season, int level, float w, float h) =>
            look + "|" + season + "|" + IslandLook.Step(level) + "|" + HouseScale(l, w, h).ToString("0.####", System.Globalization.CultureInfo.InvariantCulture);
        static void HousePads(float s, out int padX, out int padY) { padX = Mathf.CeilToInt(60 * s); padY = Mathf.CeilToInt(20 * s); }

        static ParkJob MakeHouseJob(MenuLayout l, string look, string season, int level, float w, float h)
        {
            var asset = Resources.Load<TextAsset>(IslandLook.Res(look, "house", season, level));
            if (asset == null) return null;
            float s = HouseScale(l, w, h);
            HousePads(s, out int padX, out int padY);
            var j = new ParkJob { Zip = asset.bytes, SW = l.scene.viewBox[2] * s, SH = l.scene.viewBox[3] * s, PadX = padX, PadY = padY };
            j.W = Mathf.CeilToInt(j.SW) + 2 * padX; j.H = Mathf.CeilToInt(j.SH) + 2 * padY;
            Resources.UnloadAsset(asset);
            BakedCache.Init();
            return j;
        }

        static void LetHouseGo()
        {
            _houseJob?.Drop(); _houseJob = null;
            if (_houseRt != null) { _houseRt.Release(); Kill(_houseRt); _houseRt = null; }
            _houseKey = null;
        }

        /// <summary>A frame's step of the making of the design's house for this weather, level and screen; true: it's ready to
        /// be shown (or there's nothing to make: the classic house, or it failed).</summary>
        public static bool HouseReady(MenuLayout l, string look, string season, int level, float w, float h)
        {
            if (look == null) { if (_houseKey != null) LetHouseGo(); return true; }
            var key = HouseKey(l, look, season, level, w, h);
            if (_houseKey != key)
            {
                LetHouseGo();
                _houseKey = key;
                _houseJob = MakeHouseJob(l, look, season, level, w, h);
                if (_houseJob != null) SceneWorkers.Run(_houseJob.Run);
            }
            if (_houseJob == null) return true;
            if (!_houseJob.Step("house design", out var rt)) return false;
            _houseJob = null; _houseRt = rt;
            return true;
        }

        // the design's picture: the one made ahead, else made now
        RenderTexture TakeHouse()
        {
            var key = HouseKey(_layout, Look, Season, Level, _w, _h);
            RenderTexture rt = null;
            if (_houseKey == key && _houseRt != null) { rt = _houseRt; _houseRt = null; _houseKey = null; }
            else
            {
                LetHouseGo();
                var j = MakeHouseJob(_layout, Look, Season, Level, _w, _h);
                if (j != null) { j.Run(); while (!j.Step("house design", out rt)) { } }
            }
            if (rt == null) return null;
            _houseKeyHere = key;
            return rt;
        }

        // (Dispose) the picture on screen is kept for the menu made next, when it's the same one: a new creature or number
        // doesn't draw the house again. The next menu, or HouseReady, lets it go otherwise.
        void GiveHouse()
        {
            if (_houseKeyHere == null || !(_sceneTex is RenderTexture rt)) return;
            _made.Remove(rt);
            LetHouseGo();
            _houseRt = rt; _houseKey = _houseKeyHere; _houseKeyHere = null;
        }

        void BuildScene()
        {
            var sc = _layout.scene;
            if (Look == null) LetHouseGo();
            var rt = Look != null ? TakeHouse() : null;
            if (rt != null)
            {
                float s = HouseScale(_layout, _w, _h);
                HousePads(s, out int padX, out int padY);
                _sceneU = 1 / s; _sceneOx = -padX / s; _sceneOy = -padY / s;
                float k = _k / s;   // (screen px a px of it: 1, but on a very large screen)
                _made.Add(rt);
                var go = new GameObject("scene");
                go.transform.SetParent(_world, false);
                go.transform.localPosition = World(Snap(new Vector2(_ox + _sceneOx * _k, _oy + _sceneOy * _k), k));
                go.transform.localScale = new Vector3(k, k, 1);
                float tw = rt.width, th = rt.height;
                var mesh = new Mesh { name = "scene quad" };
                mesh.SetVertices(new[] { new Vector3(0, 0, 0), new Vector3(tw, 0, 0), new Vector3(tw, -th, 0), new Vector3(0, -th, 0) });
                mesh.SetUVs(0, new[] { new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0), new Vector2(0, 0) });
                mesh.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0);
                _made.Add(mesh);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var mat = new Material(Resources.Load<Shader>("VectorShaders/VectorShow")) { mainTexture = rt };
                _made.Add(mat);
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = mat;
                mr.sortingOrder = SceneOrder - 1;   // (under the intro's pictures, which fade off it)
                _scene = mr; _sceneTex = rt;
                return;
            }
            Look = null;   // (the classic house, also when a design's drawing failed)
            var st = _layout.SceneFor(Season, Level);
            if (st == null) return;
            var tex = LoadJpeg(st.res);
            _sceneU = sc.unitsPerPx; _sceneOx = sc.originUnits[0]; _sceneOy = sc.originUnits[1];
            float ks = _k * _sceneU;
            _scene = Picture("scene", _world, tex, Snap(new Vector2(_ox + _sceneOx * _k, _oy + _sceneOy * _k), ks), ks, SceneOrder);
            _sceneTex = tex;
        }

        string ParkRes
        {
            get
            {
                if (Look != null) return IslandLook.Res(Look, "park", Season, Level);
                var st = _layout.ParkFor(Season, Level);
                return st == null ? null : MenuLayout.Root + st.res;
            }
        }

        string _lookFailed;   // (a design whose drawing couldn't be made isn't tried again by this menu)
        /// <summary>The player chose another design: a frame's step towards it, the house standing as it is till the new one is
        /// ready, then changed in place (the park and the door with it). Only at home, with the intro over.</summary>
        public void StepLook(string look)
        {
            if (look == Look || IntroOn || Where != Place.Home || (look != null && look == _lookFailed)) return;
            string jpeg = null;
            if (look == null)
            {
                var st = _layout.SceneFor(Season, Level);
                if (st == null) return;
                jpeg = MenuLayout.Root + st.res;
                if (!_taken.ContainsKey(jpeg)) { Ahead(jpeg); TakeAhead(out _); if (!_taken.ContainsKey(jpeg)) return; }
            }
            else if (!HouseReady(_layout, look, Season, Level, _w, _h)) return;
            // the old house, its park and its door go
            if (_scene != null)
            {
                Kill(_scene.gameObject);
                if (_sceneTex != null) { _made.Remove(_sceneTex); if (_sceneTex is RenderTexture r) r.Release(); Kill(_sceneTex); }
                _scene = null; _sceneTex = null; _houseKeyHere = null;
            }
            DropPark();
            if (_parkGo != null) { Kill(_parkGo); _parkGo = null; }
            if (_parkTex != null) { _made.Remove(_parkTex); _parkTex.Release(); Kill(_parkTex); _parkTex = null; }
            Door(0); _doorDrawn = -1;
            Look = look;
            BuildScene();
            if (look != null && Look == null) _lookFailed = look;
        }
    }
}
