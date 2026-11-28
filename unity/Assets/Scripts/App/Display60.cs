// Asks the phone's display for 60 Hz, as the React Native app's MainActivity.preferSixtyHz (2026-11-20). The game asks
// for 60 fps (Boot.cs), but on a 90 Hz screen (the A15) a frame can only last a whole number of 11.1 ms vsyncs: 60 fps
// isn't one of them, so Unity's frame pacing settled on 2 vsyncs, 45 fps, with time to spare (measured 2026-11-27: the
// intro's box at 45 fps with the GPU busy 13 ms of its 22). With the display at 60 Hz every frame gets 16.7 ms.
//   - preferredRefreshRate: the system picks its own mode for it (Samsung shows apps only the phone's top mode, so an app
//     can't always name the 60 Hz one); preferredDisplayModeId too where the phone lists a 60 Hz mode of the same size
//   - asked again whenever the app comes back to the front (set once it didn't stick in the React Native app)
//   - Android 15+: a touch doesn't push the screen back up to its top rate (setFrameRateBoostOnTouchEnabled)
//   - PerfLab fps=N (App/PerfLog.cs) other than 60 leaves the display alone
using System;
using UnityEngine;

namespace SquishSquad.App
{
    public sealed class Display60 : MonoBehaviour
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            if (PerfLab.Fps > 0 && PerfLab.Fps != 60) return;
            var go = new GameObject("Display60") { hideFlags = HideFlags.HideInHierarchy };
            DontDestroyOnLoad(go);
            go.AddComponent<Display60>();
        }

        void OnEnable() => Ask();
        void OnApplicationFocus(bool focused) { if (focused) Ask(); }
        void OnApplicationPause(bool paused) { if (!paused) Ask(); }

        static void Ask()
        {
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                if (activity == null) return;
                // (window attributes belong to the UI thread)
                activity.Call("runOnUiThread", new AndroidJavaRunnable(() => OnUiThread(activity)));
            }
            catch (Exception e) { Debug.LogWarning("[Display60] " + e.Message); }
        }

        static void OnUiThread(AndroidJavaObject activity)
        {
            try
            {
                using var window = activity.Call<AndroidJavaObject>("getWindow");
                using var attrs = window.Call<AndroidJavaObject>("getAttributes");
                bool changed = false;
                if (attrs.Get<float>("preferredRefreshRate") != 60f) { attrs.Set("preferredRefreshRate", 60f); changed = true; }
                using var wm = activity.Call<AndroidJavaObject>("getWindowManager");
                using var display = wm.Call<AndroidJavaObject>("getDefaultDisplay");
                if (display != null)
                {
                    using var cur = display.Call<AndroidJavaObject>("getMode");
                    int cw = cur.Call<int>("getPhysicalWidth"), ch = cur.Call<int>("getPhysicalHeight");
                    int best = -1;
                    float bestD = float.MaxValue;
                    foreach (var m in display.Call<AndroidJavaObject[]>("getSupportedModes"))
                        using (m)
                        {
                            if (m.Call<int>("getPhysicalWidth") != cw || m.Call<int>("getPhysicalHeight") != ch) continue;
                            float d = Mathf.Abs(m.Call<float>("getRefreshRate") - 60f);
                            if (d < bestD) { bestD = d; best = m.Call<int>("getModeId"); }
                        }
                    if (best >= 0 && bestD <= 1f && attrs.Get<int>("preferredDisplayModeId") != best) { attrs.Set("preferredDisplayModeId", best); changed = true; }
                }
                if (changed)
                {
                    window.Call("setAttributes", attrs);
                    Debug.Log($"[Display60] 60 Hz asked (mode {attrs.Get<int>("preferredDisplayModeId")}, rate {attrs.Get<float>("preferredRefreshRate")})");
                }
                using var version = new AndroidJavaClass("android.os.Build$VERSION");
                if (version.GetStatic<int>("SDK_INT") >= 35)
                    try { window.Call("setFrameRateBoostOnTouchEnabled", false); } catch (Exception) { }
            }
            catch (Exception e) { Debug.LogWarning("[Display60] " + e.Message); }
        }
#endif
    }
}
