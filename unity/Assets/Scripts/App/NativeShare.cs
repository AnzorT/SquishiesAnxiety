// The phone's own share sheet for a line of text (Invite friends): Android's ACTION_SEND chooser, called straight from
// C# (no plugin, no permission). Anywhere else (the Editor, a computer, iOS until it has a plugin) the text is copied
// instead. Android doesn't say whether the player really sent anything, so nothing is given for it.
using System;
using UnityEngine;

namespace SquishSquad.App
{
    public static class NativeShare
    {
        /// <summary>Opens the share sheet with `text`; false when it was copied instead.</summary>
        public static bool Text(string text, string title)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using var intents = new AndroidJavaClass("android.content.Intent");
                using var send = new AndroidJavaObject("android.content.Intent", "android.intent.action.SEND");
                using (send.Call<AndroidJavaObject>("setType", "text/plain")) { }
                using (send.Call<AndroidJavaObject>("putExtra", "android.intent.extra.TEXT", text)) { }
                using var chooser = intents.CallStatic<AndroidJavaObject>("createChooser", send, title);
                activity.Call("startActivity", chooser);
                return true;
            }
            catch (Exception e) { Debug.LogWarning("[Share] " + e.Message); }
#endif
            Copy(text);
            return false;
        }

        public static void Copy(string text) => GUIUtility.systemCopyBuffer = text ?? "";
    }
}
