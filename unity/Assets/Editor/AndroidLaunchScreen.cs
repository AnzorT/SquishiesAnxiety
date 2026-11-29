// Runs LaunchTheme on the Gradle project Unity generates for Android (2026-11-29): Android 12+'s launch screen shows no
// icon, only the game's launch colour. (UNITY_ANDROID: the Android module's interface is there only when Android is
// the build target, as it is for every build of this app.)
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
            foreach (var line in LaunchTheme.Apply(Path.GetDirectoryName(Path.GetFullPath(path).TrimEnd('/', '\\'))))
                Debug.Log("[LaunchTheme] " + line);
        }
    }
}
#endif
