// LaunchTheme (unity/Assets/Editor/LaunchTheme.cs) on sample Gradle projects shaped like Unity's (unityLibrary with
// the activity and its theme, launcher with the application):
//   dotnet run -c Release --project tools/unity/launch-test
// Prints "launch-test: all passed" or the first check that failed.
using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using SquishSquad.EditorTools;

static class Program
{
    const string A = "http://schemas.android.com/apk/res/android";

    static int Main()
    {
        var tmp = Path.Combine(Path.GetTempPath(), "launch-test-" + Guid.NewGuid().ToString("N"));
        try
        {
            // 1. the theme only in values/: a values-v31 copy with the items; the base file untouched
            var p = Project(tmp, "one");
            var baseBefore = File.ReadAllText(Path.Combine(p, "unityLibrary/src/main/res/values/styles.xml"));
            var log = LaunchTheme.Apply(p);
            var v31 = Path.Combine(p, "unityLibrary/src/main/res/values-v31", LaunchTheme.FileName);
            Check(File.Exists(v31), "values-v31 copy made: " + string.Join(" | ", log));
            var st = Style(v31, "BaseUnityGameActivityTheme");
            Check((string)st.Attribute("parent") == "Theme.AppCompat.Light.NoActionBar", "parent kept");
            Check(Item(st, "android:windowFullscreen") == "true", "its own items kept");
            Check(Item(st, "android:windowSplashScreenBackground") == LaunchTheme.Background, "background");
            Check(Item(st, "android:windowSplashScreenAnimatedIcon") == "@android:color/transparent", "no icon");
            Check(Style(v31, "UnityThemeSelector") != null, "the application's theme too");
            Check(File.ReadAllText(Path.Combine(p, "unityLibrary/src/main/res/values/styles.xml")) == baseBefore, "base untouched");
            // again: the same (no duplicated items)
            LaunchTheme.Apply(p);
            st = Style(v31, "BaseUnityGameActivityTheme");
            Check(st.Elements("item").Count(i => (string)i.Attribute("name") == "android:windowSplashScreenBackground") == 1, "idempotent");
            Check(XDocument.Load(v31).Root.Elements("style").Count(s => (string)s.Attribute("name") == "BaseUnityGameActivityTheme") == 1, "one copy");

            // 2. a values-v31 definition already there: the items go into it, no copy
            p = Project(tmp, "two");
            var own = Path.Combine(p, "unityLibrary/src/main/res/values-v31/styles.xml");
            Directory.CreateDirectory(Path.GetDirectoryName(own));
            File.WriteAllText(own, "<resources><style name=\"BaseUnityGameActivityTheme\" parent=\"Theme.AppCompat.Light.NoActionBar\"><item name=\"android:windowLayoutInDisplayCutoutMode\">shortEdges</item><item name=\"android:windowSplashScreenBackground\">#000000</item></style></resources>");
            LaunchTheme.Apply(p);
            st = Style(own, "BaseUnityGameActivityTheme");
            Check(Item(st, "android:windowSplashScreenBackground") == LaunchTheme.Background, "replaced in place");
            Check(Item(st, "android:windowLayoutInDisplayCutoutMode") == "shortEdges", "other items kept");
            Check(Style(Path.Combine(p, "unityLibrary/src/main/res/values-v31", LaunchTheme.FileName), "BaseUnityGameActivityTheme") == null, "no copy then");

            // 3. only values-v33: changed there, and API 31-32 still get a copy
            p = Project(tmp, "three");
            var v33 = Path.Combine(p, "unityLibrary/src/main/res/values-v33/styles.xml");
            Directory.CreateDirectory(Path.GetDirectoryName(v33));
            File.WriteAllText(v33, "<resources><style name=\"BaseUnityGameActivityTheme\" parent=\"Theme.AppCompat.Light.NoActionBar\"/></resources>");
            LaunchTheme.Apply(p);
            Check(Item(Style(v33, "BaseUnityGameActivityTheme"), "android:windowSplashScreenAnimatedIcon") == "@android:color/transparent", "v33 changed");
            Check(Style(Path.Combine(p, "unityLibrary/src/main/res/values-v31", LaunchTheme.FileName), "BaseUnityGameActivityTheme") != null, "v31 copy too");

            // 4. a theme from a library (not in the project): left alone, said in the log
            p = Project(tmp, "four", "@style/Theme.SomeLibrary");
            log = LaunchTheme.Apply(p);
            Check(log.Any(l => l.Contains("Theme.SomeLibrary") && l.Contains("left as it is")), "library theme logged: " + string.Join(" | ", log));

            Console.WriteLine("launch-test: all passed");
            return 0;
        }
        catch (Exception e)
        {
            Console.WriteLine("launch-test: FAILED: " + e.Message);
            return 1;
        }
        finally { try { Directory.Delete(tmp, true); } catch { } }
    }

    static string Project(string tmp, string name, string activityTheme = "@style/BaseUnityGameActivityTheme")
    {
        var root = Path.Combine(tmp, name);
        var lib = Path.Combine(root, "unityLibrary/src/main");
        Directory.CreateDirectory(Path.Combine(lib, "res/values"));
        File.WriteAllText(Path.Combine(lib, "AndroidManifest.xml"),
            $"<manifest xmlns:android=\"{A}\"><application><activity android:name=\"com.unity3d.player.UnityPlayerGameActivity\" android:theme=\"{activityTheme}\"><intent-filter><action android:name=\"android.intent.action.MAIN\"/></intent-filter></activity></application></manifest>");
        File.WriteAllText(Path.Combine(lib, "res/values/styles.xml"),
            "<?xml version=\"1.0\" encoding=\"utf-8\"?><resources xmlns:tools=\"http://schemas.android.com/tools\">"
            + "<style name=\"UnityThemeSelector\" parent=\"BaseUnityTheme\"><item name=\"android:windowBackground\">@android:color/black</item></style>"
            + "<style name=\"BaseUnityTheme\" parent=\"android:Theme.Holo.Light.NoActionBar.Fullscreen\"/>"
            + "<style name=\"BaseUnityGameActivityTheme\" parent=\"Theme.AppCompat.Light.NoActionBar\"><item name=\"android:windowFullscreen\">true</item></style>"
            + "</resources>");
        var launcher = Path.Combine(root, "launcher/src/main");
        Directory.CreateDirectory(launcher);
        File.WriteAllText(Path.Combine(launcher, "AndroidManifest.xml"),
            $"<manifest xmlns:android=\"{A}\"><application android:theme=\"@style/UnityThemeSelector\" android:label=\"@string/app_name\"/></manifest>");
        return root;
    }

    static XElement Style(string file, string name) =>
        File.Exists(file) ? XDocument.Load(file).Root.Elements("style").FirstOrDefault(s => (string)s.Attribute("name") == name) : null;

    static string Item(XElement style, string name) => style?.Elements("item").FirstOrDefault(i => (string)i.Attribute("name") == name)?.Value;

    static void Check(bool ok, string what) { if (!ok) throw new Exception(what); }
}
