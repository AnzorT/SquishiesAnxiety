// Starts the app in any scene: frame rate, the fonts, then the app's start-up flow (AppFlow: splash, sign-in, the menu).
using SquishSquad.Menu;
using SquishSquad.Ui;
using UnityEngine;

namespace SquishSquad.App
{
    public static class Boot
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Start()
        {
            // Unity runs phones at 30 fps unless told otherwise. A steady 60, as the React Native app asks for (2026-11-27:
            // 120 had the A15 drawing at its screen's 90 Hz, a third less GPU time per frame than 60 gives, and every
            // frame that missed showed; PerfLab fps=N to try others)
            Application.targetFrameRate = PerfLab.Fps > 0 ? PerfLab.Fps : 60;
            QualitySettings.vSyncCount = 0;
            // the incremental garbage collector's work a frame: 1 ms (Unity's default 3; 2026-11-27, Squish Hop on the A15:
            // the rig makes ~600 KB of garbage a frame and a collection was nearly always under way, its 3 ms slices on
            // the main thread every frame; 1 ms: +1-2 fps, the heap no bigger. PerfLab gcslice=N to try others)
            UnityEngine.Scripting.GarbageCollector.incrementalTimeSliceNanoseconds = (ulong)((PerfLab.GcSlice > 0 ? PerfLab.GcSlice : 1) * 1000000);
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
#if UNITY_EDITOR
            // keep playing while another window has focus (else the Game view freezes on the last frame)
            Application.runInBackground = true;
#endif
            // the app's fonts for text drawn in Unity (Resources/Fonts, tools/unity/ui/fonts.py)
            UiFont.ReadJson = name => Resources.Load<TextAsset>("Fonts/" + name)?.text;
            UiFont.ParseJson = json => JsonUtility.FromJson<UiFontData>(json);
            SvgText.Install();   // SVG <text> in the exported art (the park's sign, …) drawn in those fonts
            // the ears: without an AudioListener nothing is heard (the cameras the screens make don't carry one)
            if (Object.FindAnyObjectByType<AudioListener>() == null)
            {
                var ears = new GameObject("AudioListener");
                ears.AddComponent<AudioListener>();
                Object.DontDestroyOnLoad(ears);
            }
            // the "achievement unlocked!" moment over every screen (2026-12-11); AppFlow tells it the player (a scene with
            // its own menu and no AppFlow: offline)
            SquishSquad.Screens.AchievementUnlockHost.Ensure();
            if (Object.FindAnyObjectByType<MenuScreen>() == null && Object.FindAnyObjectByType<AppFlow>() == null) new GameObject("App").AddComponent<AppFlow>();
            else if (Object.FindAnyObjectByType<AppFlow>() == null) SquishSquad.Screens.AchievementUnlockHost.Player(null, null, true);
        }
    }
}
