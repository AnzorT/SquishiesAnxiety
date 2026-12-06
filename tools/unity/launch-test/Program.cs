// LaunchTheme and LauncherIcon (unity/Assets/Editor) on sample Gradle projects shaped like Unity's (unityLibrary with
// the activity and its theme, launcher with the application), and AppIcon.androidlib's pictures:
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

            // 5. the icon: the launcher's application names AppIcon.androidlib's, an activity's own icon follows; again: no change
            p = Project(tmp, "five", launcherIcon: true, iconLib: "unityLibrary/" + LauncherIcon.Library, activityIcon: true);
            var launcherManifest = Path.Combine(p, "launcher/src/main/AndroidManifest.xml");
            log = LauncherIcon.Apply(p);
            var app = XDocument.Load(launcherManifest).Root.Element("application");
            Check((string)app.Attribute(XName.Get("icon", A)) == LauncherIcon.Icon, "launcher icon: " + string.Join(" | ", log));
            Check((string)app.Attribute(XName.Get("roundIcon", A)) == LauncherIcon.RoundIcon, "launcher round icon");
            Check((string)app.Attribute(XName.Get("label", A)) == "@string/app_name", "its other attributes kept");
            Check(File.ReadAllText(launcherManifest).Contains("android:icon=\"@mipmap/squish_icon\""), "written with the android: prefix");
            Check(File.ReadAllBytes(launcherManifest)[0] == (byte)'<', "no byte order mark");
            var act = XDocument.Load(Path.Combine(p, "unityLibrary/src/main/AndroidManifest.xml")).Descendants("activity").Single();
            Check((string)act.Attribute(XName.Get("icon", A)) == LauncherIcon.Icon, "the activity's own icon replaced");
            Check(act.Attribute(XName.Get("roundIcon", A)) == null, "no round icon added to the activity");
            var before = File.ReadAllText(launcherManifest);
            log = LauncherIcon.Apply(p);
            Check(log.Count == 0 && File.ReadAllText(launcherManifest) == before, "idempotent: " + string.Join(" | ", log));

            // 6. the library as its own module at the project's root: found too; an activity without an icon gets none
            p = Project(tmp, "six", launcherIcon: false, iconLib: LauncherIcon.Library);
            LauncherIcon.Apply(p);
            app = XDocument.Load(Path.Combine(p, "launcher/src/main/AndroidManifest.xml")).Root.Element("application");
            Check((string)app.Attribute(XName.Get("icon", A)) == LauncherIcon.Icon, "icon added where Unity named none");
            Check(XDocument.Load(Path.Combine(p, "unityLibrary/src/main/AndroidManifest.xml")).Descendants("activity").Single().Attribute(XName.Get("icon", A)) == null, "activity left without one");

            // 7. no AppIcon.androidlib in the project: nothing changes (an icon that isn't there would stop Gradle), logged
            p = Project(tmp, "seven", launcherIcon: true);
            before = File.ReadAllText(Path.Combine(p, "launcher/src/main/AndroidManifest.xml"));
            log = LauncherIcon.Apply(p);
            Check(File.ReadAllText(Path.Combine(p, "launcher/src/main/AndroidManifest.xml")) == before, "untouched without the library");
            Check(log.Any(l => l.Contains(LauncherIcon.Library)), "logged: " + string.Join(" | ", log));

            // 8. the real AppIcon.androidlib: what the manifest names is there, at every density's size
            var lib = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../../unity/Assets/Plugins/Android", LauncherIcon.Library));
            var res = Path.Combine(lib, "src/main/res");
            Check(File.Exists(Path.Combine(lib, "AndroidManifest.xml")) && File.Exists(Path.Combine(lib, "build.gradle")), "the library at " + lib);
            foreach (var n in new[] { "squish_icon", "squish_icon_round" })
            {
                var x = XDocument.Load(Path.Combine(res, "mipmap-anydpi-v26", n + ".xml")).Root;
                Check(x.Name.LocalName == "adaptive-icon", n + ": adaptive");
                Check((string)x.Element("background").Attribute(XName.Get("drawable", A)) == "@mipmap/squish_icon_back", n + ": its picture");
            }
            foreach (var (dpi, k) in new[] { ("mdpi", 1.0), ("hdpi", 1.5), ("xhdpi", 2.0), ("xxhdpi", 3.0), ("xxxhdpi", 4.0) })
                foreach (var (n, dp) in new[] { ("squish_icon_back", 108), ("squish_icon", 48), ("squish_icon_round", 48) })
                {
                    var f = Path.Combine(res, "mipmap-" + dpi, n + ".png");
                    Check(File.Exists(f), f);
                    var px = (int)Math.Round(dp * k);
                    var (w, h) = PngSize(f);
                    Check(w == px && h == px, $"{dpi}/{n}.png: {w}x{h}, not {px}x{px}");
                }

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

    static string Project(string tmp, string name, string activityTheme = "@style/BaseUnityGameActivityTheme",
        bool launcherIcon = false, string iconLib = null, bool activityIcon = false)
    {
        var root = Path.Combine(tmp, name);
        var lib = Path.Combine(root, "unityLibrary/src/main");
        Directory.CreateDirectory(Path.Combine(lib, "res/values"));
        File.WriteAllText(Path.Combine(lib, "AndroidManifest.xml"),
            $"<manifest xmlns:android=\"{A}\"><application><activity android:name=\"com.unity3d.player.UnityPlayerGameActivity\" android:theme=\"{activityTheme}\"{(activityIcon ? " android:icon=\"@mipmap/app_icon\"" : "")}><intent-filter><action android:name=\"android.intent.action.MAIN\"/></intent-filter></activity></application></manifest>");
        File.WriteAllText(Path.Combine(lib, "res/values/styles.xml"),
            "<?xml version=\"1.0\" encoding=\"utf-8\"?><resources xmlns:tools=\"http://schemas.android.com/tools\">"
            + "<style name=\"UnityThemeSelector\" parent=\"BaseUnityTheme\"><item name=\"android:windowBackground\">@android:color/black</item></style>"
            + "<style name=\"BaseUnityTheme\" parent=\"android:Theme.Holo.Light.NoActionBar.Fullscreen\"/>"
            + "<style name=\"BaseUnityGameActivityTheme\" parent=\"Theme.AppCompat.Light.NoActionBar\"><item name=\"android:windowFullscreen\">true</item></style>"
            + "</resources>");
        var launcher = Path.Combine(root, "launcher/src/main");
        Directory.CreateDirectory(launcher);
        File.WriteAllText(Path.Combine(launcher, "AndroidManifest.xml"),
            $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<manifest xmlns:android=\"{A}\">\n  <application android:theme=\"@style/UnityThemeSelector\" android:label=\"@string/app_name\"{(launcherIcon ? " android:icon=\"@mipmap/app_icon\"" : "")}/>\n</manifest>\n");
        if (iconLib != null)
        {
            var adaptive = Path.Combine(root, iconLib, "src/main/res/mipmap-anydpi-v26");
            Directory.CreateDirectory(adaptive);
            File.WriteAllText(Path.Combine(adaptive, "squish_icon.xml"), "<adaptive-icon/>");
        }
        return root;
    }

    static XElement Style(string file, string name) =>
        File.Exists(file) ? XDocument.Load(file).Root.Elements("style").FirstOrDefault(s => (string)s.Attribute("name") == name) : null;

    static string Item(XElement style, string name) => style?.Elements("item").FirstOrDefault(i => (string)i.Attribute("name") == name)?.Value;

    // a PNG's width and height (its IHDR chunk, big-endian, from byte 16)
    static (int w, int h) PngSize(string file)
    {
        var b = File.ReadAllBytes(file);
        int Int(int o) => (b[o] << 24) | (b[o + 1] << 16) | (b[o + 2] << 8) | b[o + 3];
        return (Int(16), Int(20));
    }

    static void Check(bool ok, string what) { if (!ok) throw new Exception(what); }
}
