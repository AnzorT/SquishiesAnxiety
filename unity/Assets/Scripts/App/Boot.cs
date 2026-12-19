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
            // Boehm's free space divisor: the collector starts its next collection after the app allocates ~1/N of its live
            // heap (its default 3). 6 since round 5 (2026-12-18, the 3.7 GB A16): with 1-2 MB of garbage a frame the heap grew
            // to ~3x the live data (census: ~100-130 MB live, 430-680 MB heap) and Hoop / Pong / Slide pushed the phone into
            // swap (kswapd at 25-66% of a core); 6 is 25-220 MB less PSS on every tour, frames missed no worse.
            // PerfLab gcdiv=N to try others (gcdiv=3: as before)
            GcTune.Roomy(false);
            if (PerfLab.Log) Debug.Log("[Perf] gc free space divisor " + (PerfLab.GcDiv > 0 ? PerfLab.GcDiv : 6));
            if (PerfLab.MainNice != 0) { var nl = Cores.Nice(PerfLab.MainNice); if (PerfLab.Log) Debug.Log("[Perf] the main thread: " + nl); }
            MainPriority.Install();
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            // (2026-12-19, the user) one landscape way round only: turning the phone over doesn't flip the game
            // (ProjectSetup sets the same in the player settings; this also holds for a build made before that ran)
            Screen.autorotateToLandscapeRight = false;
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.orientation = ScreenOrientation.LandscapeLeft;
#if UNITY_EDITOR
            // keep playing while another window has focus (else the Game view freezes on the last frame)
            Application.runInBackground = true;
#endif
            // the app's fonts for text drawn in Unity (Resources/Fonts, tools/unity/ui/fonts.py)
            UiFont.ReadJson = name => Resources.Load<TextAsset>("Fonts/" + name)?.text;
            UiFont.ParseJson = json => JsonUtility.FromJson<UiFontData>(json);
            SvgText.Install();   // SVG <text> in the exported art (the park's sign, …) drawn in those fonts
            // the vector shaders' first use, under the launch loading screen (not in the first room or game that needs them)
            SquishSquad.Vector.Gpu.GpuWarm.Begin();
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
            // the device's own saves kept on the account too (2026-12-19: App/SaveSyncHost; AppFlow tells it the player)
            SaveSyncHost.Ensure();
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
        /// <summary>(round 6, 2026-12-19) the divisor for the screen on show: 3 (Boehm's own: collections half as often) while
        /// a game whose garbage comes in bursts plays and the heap is no bigger for it (Hug It Out: missed frames 22 / 31 → 18 /
        /// 20, PSS 1408-1425 MB either way), else 6 (round 5's memory savings). PerfLab gcdiv=N: N everywhere.</summary>
        public static void Roomy(bool on) => FreeSpaceDivisor(PerfLab.GcDiv > 0 ? (int)PerfLab.GcDiv : on ? 3 : 6);
        /// <summary>(2026-12-20) the collector's whole sweep, every 20th collection: with the world stopped it clears every mark
        /// and reclaims the whole heap (600 MB here), 144-350 ms on the Galaxy A16 about once a minute, the other nineteen a few
        /// ms at a time. On: one now, under the loading cover a game opens behind (FullTick sees it done), then none by count
        /// while it plays; the collector still makes one when the heap has really grown. Off: as it was. PerfLab gcfull=1: always
        /// as it was.</summary>
        public static void FullNowThenNot(bool on)
        {
            if (PerfLab.GcFull) return;
            if (on) { _fullAt = System.GC.CollectionCount(0); FullFreq(0); }
            else { _fullAt = -1; FullFreq(19); }
        }
        static int _fullAt = -1;
        public static void FullTick() { if (_fullAt >= 0 && System.GC.CollectionCount(0) > _fullAt) { _fullAt = -1; FullFreq(1000); } }
#if UNITY_ANDROID && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void GC_set_full_freq(int value);
        static void FullFreq(int n) => GC_set_full_freq(n);
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void GC_set_free_space_divisor(System.UIntPtr value);
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern System.UIntPtr GC_get_total_bytes();
        public static void FreeSpaceDivisor(int n) { if (n > 0) GC_set_free_space_divisor((System.UIntPtr)n); }
        /// <summary>Every byte the managed heap ever handed out, all threads (never goes down; to a few KB a thread): what a
        /// window allocated is the difference (PerfLog's "[Perf] gc:" line). -1: not known here.</summary>
        public static long TotalAllocated() => (long)(ulong)GC_get_total_bytes();
#else
        static void FullFreq(int n) { }
        public static void FreeSpaceDivisor(int n) { }
        public static long TotalAllocated() => -1;
#endif
    }
}
