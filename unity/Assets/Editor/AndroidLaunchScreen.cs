// Runs on the Gradle project Unity generates for Android: LaunchTheme (2026-11-29: Android 12+'s launch screen shows no
// icon, only the game's launch colour) and LauncherIcon (2026-12-06: the app's icon is the Squish Squad picture).
// (UNITY_ANDROID: the Android module's interface is there only when Android is the build target, as it is for every
// build of this app.)
#if UNITY_ANDROID
using System.IO;
using UnityEditor.Android;
using UnityEngine;

namespace SquishSquad.EditorTools
{
    public sealed class AndroidLaunchScreen : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 0;

        // `path`: the unityLibrary module's folder
        public void OnPostGenerateGradleAndroidProject(string path)
        {
            var root = Path.GetDirectoryName(Path.GetFullPath(path).TrimEnd('/', '\\'));
            foreach (var line in LaunchTheme.Apply(root))
                Debug.Log("[LaunchTheme] " + line);
            foreach (var line in LauncherIcon.Apply(root))
                Debug.Log("[LauncherIcon] " + line);
        }
    }
}
#endif
