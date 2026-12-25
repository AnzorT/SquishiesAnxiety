// Closes the app for good (the "Update needed" pop-up, App/UpdateView.cs): on Android the activity is finished and
// taken out of the recent apps, then the process ends, so nothing of the old version keeps running in the background
// (Application.Quit alone can leave the process alive). In the editor, play mode stops.
using UnityEngine;

namespace SquishSquad.App
{
    public static class AppQuit
    {
        public static void Kill()
        {
            Debug.Log("[AppQuit] closing the app");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_ANDROID
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                activity.Call("runOnUiThread", new AndroidJavaRunnable(() =>
                {
                    try { activity.Call("finishAndRemoveTask"); } catch (System.Exception) { }
                    using var proc = new AndroidJavaClass("android.os.Process");
                    proc.CallStatic("killProcess", proc.CallStatic<int>("myPid"));
                }));
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[AppQuit] " + e.Message);
                Application.Quit();
            }
#else
            Application.Quit();
#endif
        }
    }
}
