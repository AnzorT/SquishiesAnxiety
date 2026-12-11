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
            QualitySettings.vSyncCount = PerfLab.VSync;
            // the incremental garbage collector's work a frame: 1 ms (Unity's default 3; 2026-11-27, Squish Hop on the A15:
            // the rig makes ~600 KB of garbage a frame and a collection was nearly always under way, its 3 ms slices on
            // the main thread every frame; 1 ms: +1-2 fps, the heap no bigger. PerfLab gcslice=N to try others)
            UnityEngine.Scripting.GarbageCollector.incrementalTimeSliceNanoseconds = (ulong)((PerfLab.GcSlice > 0 ? PerfLab.GcSlice : 1) * 1000000);
            // (measuring, 2026-12-04) PerfLab gcdiv=N: the collector starts its next collection after the app allocates ~1/N of
            // its live heap (Boehm's free space divisor, its default 3: on the A15 a collection every ~2 s at ~0.9 MB of
            // garbage a frame); 1 or 2 collect less often on a bigger heap
            if (PerfLab.GcDiv > 0) { GcTune.FreeSpaceDivisor((int)PerfLab.GcDiv); if (PerfLab.Log) Debug.Log("[Perf] gc free space divisor " + PerfLab.GcDiv); }
            if (PerfLab.MainNice != 0) { var nl = Cores.Nice(PerfLab.MainNice); if (PerfLab.Log) Debug.Log("[Perf] the main thread: " + nl); }
            MainPriority.Install();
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

    /// <summary>Keeps the main thread at PerfLab.MainNice (2026-11-30): set at the start, it's found back at 0 a little later
    /// (on the A15, after the app's window first has the focus), and the frames waited behind other threads again. Looked
    /// at once a second: two system calls.</summary>
    sealed class MainPriority : MonoBehaviour
    {
        internal static void Install()
        {
            if (PerfLab.MainNice == 0 || Cores.NiceNow() == int.MinValue) return;
            var go = new GameObject("MainPriority") { hideFlags = HideFlags.HideInHierarchy };
            Object.DontDestroyOnLoad(go);
            go.AddComponent<MainPriority>();
        }
        int _n; bool _said;
        void Update()
        {
            if (++_n % 60 != 0) return;
            int now = Cores.NiceNow();
            if (now == PerfLab.MainNice) return;
            var line = Cores.Nice(PerfLab.MainNice);
            if (PerfLab.Log && !_said) { _said = true; Debug.Log("[Perf] the main thread was at nice " + now + ": " + line); }
        }
    }

    /// <summary>The IL2CPP collector's own settings (bdwgc, linked into the player: called directly, "__Internal").</summary>
    public static class GcTune
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void GC_set_free_space_divisor(System.UIntPtr value);
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern System.UIntPtr GC_get_total_bytes();
        public static void FreeSpaceDivisor(int n) { if (n > 0) GC_set_free_space_divisor((System.UIntPtr)n); }
        /// <summary>Every byte the managed heap ever handed out, all threads (never goes down; to a few KB a thread): what a
        /// window allocated is the difference (PerfLog's "[Perf] gc:" line). -1: not known here.</summary>
        public static long TotalAllocated() => (long)(ulong)GC_get_total_bytes();
#else
        public static void FreeSpaceDivisor(int n) { }
        public static long TotalAllocated() => -1;
#endif
    }
}
