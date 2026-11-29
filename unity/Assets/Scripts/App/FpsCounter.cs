// The FPS counter (Settings → FPS counter; the Squish screen's own FPS switch too): the frame rate over the last half
// second in the screen's top right corner (inside the safe area, under the corner's buttons), over every screen. Kept in PlayerPrefs
// squishsquad.fps, off by default. Off, its component is disabled: no Update, no OnGUI, nothing drawn. On: IMGUI draws
// one rounded box and the number at Repaint only, with no layout pass; the text is made only when the number changes
// (at most every 0.5 s), the styles once per screen size (OPTIMIZATION.md: nothing allocated per frame).
// It draws no touch target: taps go through to the screen under it.
using UnityEngine;

namespace SquishSquad.App
{
    public sealed class FpsCounter : MonoBehaviour
    {
        const string Key = "squishsquad.fps";
        static FpsCounter _it;
        static int _on = -1;

        /// <summary>Whether the counter shows (kept for the next launch).</summary>
        public static bool On
        {
            get { if (_on < 0) _on = PlayerPrefs.GetInt(Key, 0) == 1 ? 1 : 0; return _on == 1; }
            set
            {
                if (value == On) return;
                _on = value ? 1 : 0;
                PlayerPrefs.SetInt(Key, _on);
                PlayerPrefs.Save();
                Sync();
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Init() => Sync();

        static void Sync()
        {
            if (_it == null)
            {
                if (!On) return;
                var go = new GameObject("FpsCounter");
                DontDestroyOnLoad(go);
                _it = go.AddComponent<FpsCounter>();
            }
            if (On) _it.Restart();
            _it.enabled = On;
        }

        static readonly Color Bg = new Color(0.17f, 0.09f, 0.03f, 0.72f);
        static readonly Color Good = new Color(0.55f, 1f, 0.45f), Fair = new Color(1f, 0.82f, 0.3f), Poor = new Color(1f, 0.42f, 0.36f);

        int _frames, _shown = -1;
        float _time;
        string _text = "-- FPS";
        GUIStyle _style;
        int _styleW, _styleH;
        Rect _box;

        void Awake() => useGUILayout = false;

        void Restart() { _frames = 0; _time = 0; _shown = -1; _text = "-- FPS"; }

        void Update()
        {
            _frames++;
            _time += Time.unscaledDeltaTime;
            if (_time < 0.5f) return;
            int f = Mathf.RoundToInt(_frames / _time);
            _frames = 0; _time = 0;
            if (f == _shown || _style == null) { _shown = f; return; }
            _shown = f;
            _text = f + " FPS";
            _style.normal.textColor = f >= 55 ? Good : f >= 40 ? Fair : Poor;
        }

        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;
            if (_style == null || _styleW != Screen.width || _styleH != Screen.height)
            {
                _styleW = Screen.width; _styleH = Screen.height;
                float u = Mathf.Min(Screen.width, Screen.height) / 384f;   // one dp of the screens' layout
                _style = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(12 * u), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, clipping = TextClipping.Overflow };
                _style.normal.textColor = _shown < 0 || _shown >= 55 ? Good : _shown >= 40 ? Fair : Poor;
                if (_shown >= 0) _text = _shown + " FPS";
                // the top right corner, inside the safe area (IMGUI's y runs down; safeArea's up), just under the row of
                // round buttons the screens keep there (the menu's gear fills the corner itself: 15..51 dp down)
                var safe = Screen.safeArea;
                float w = 62 * u, h = 20 * u;
                _box = new Rect(safe.xMax - w - 10 * u, Screen.height - safe.yMax + 56 * u, w, h);
            }
            GUI.depth = -1000;   // over the screens' own IMGUI (the menu's dev pill, toasts)
            GUI.DrawTexture(_box, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, Bg, 0, _box.height / 2);
            GUI.Label(_box, _text, _style);
        }

        void OnDestroy() { if (_it == this) _it = null; }
    }
}
