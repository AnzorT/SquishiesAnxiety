// The app's launcher icon on the phone (2026-12-06): the Squish Squad picture from Plugins/Android/AppIcon.androidlib
// (mipmap-*/squish_icon, squish_icon_round: plain Android resources), named as the app's icon in the Gradle project Unity
// generates. The user's build still showed Unity's own icon with the icon set only through Player Settings
// (ProjectSetup.AppIcons), so the phone's icon no longer depends on those.
//
// Apply() is run on that project by AndroidLaunchScreen (IPostGenerateGradleAndroidProject): the launcher's <application>
// gets android:icon / android:roundIcon, and any other application or activity in the two modules' manifests that names
// an icon gets the same one (different values would stop the manifest merger). Only once the androidlib is found in the
// project: an icon that isn't there would stop Gradle instead. No UnityEditor here, so tools/unity/launch-test checks it.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace SquishSquad.EditorTools
{
    public static class LauncherIcon
    {
        public const string Icon = "@mipmap/squish_icon";
        public const string RoundIcon = "@mipmap/squish_icon_round";
        public const string Library = "AppIcon.androidlib";

        static readonly XNamespace Android = "http://schemas.android.com/apk/res/android";

        /// <summary>Changes the generated project under `root` (the folder with unityLibrary/ and launcher/); returns
        /// what it did, one line each (for the build log).</summary>
        public static List<string> Apply(string root)
        {
            var log = new List<string>();
            if (!HasLibrary(root))
            {
                log.Add($"{Library} not in the project: the icon left as Unity made it");
                return log;
            }
            bool launcher = false;
            foreach (var m in new[] { "unityLibrary", "launcher" })
            {
                var manifest = Path.Combine(root, m, "src", "main", "AndroidManifest.xml");
                if (!File.Exists(manifest)) continue;
                var doc = XDocument.Load(manifest, LoadOptions.PreserveWhitespace);
                var changed = new List<string>();
                foreach (var e in doc.Descendants().Where(e => e.Name.LocalName == "application" || e.Name.LocalName == "activity" || e.Name.LocalName == "activity-alias"))
                {
                    bool app = m == "launcher" && e.Name.LocalName == "application";
                    if (app) launcher = true;
                    foreach (var (attr, value) in new[] { ("icon", Icon), ("roundIcon", RoundIcon) })
                    {
                        var a = e.Attribute(Android + attr);
                        if (a == null ? !app : a.Value == value) continue;
                        changed.Add($"{e.Name.LocalName} {attr}: {(a == null ? "(none)" : a.Value)} -> {value}");
                        e.SetAttributeValue(Android + attr, value);
                    }
                }
                if (changed.Count == 0) continue;
                // (UTF-8 without a byte order mark, as Unity writes it)
                using (var w = XmlWriter.Create(manifest, new XmlWriterSettings { Encoding = new UTF8Encoding(false) }))
                    doc.Save(w);
                foreach (var c in changed) log.Add($"{m}/src/main/AndroidManifest.xml: {c}");
            }
            if (!launcher) log.Add("no <application> in launcher/src/main/AndroidManifest.xml: the icon left as Unity made it");
            return log;
        }

        // the androidlib as Unity copies it into the project (a folder or two down: its own module, or under unityLibrary)
        static bool HasLibrary(string root)
        {
            IEnumerable<string> Dirs(string d) => Directory.Exists(d) ? Directory.EnumerateDirectories(d) : Enumerable.Empty<string>();
            return Dirs(root).Concat(Dirs(root).SelectMany(Dirs))
                .Where(d => Path.GetFileName(d) == Library)
                .Any(d => File.Exists(Path.Combine(d, "src", "main", "res", "mipmap-anydpi-v26", "squish_icon.xml")));
        }
    }
}
