// Android 12+'s own launch screen (the system draws it before the app's first frame: the app icon on a plain colour, and
// no app can turn it off) made invisible (2026-11-29, the user's request): no icon, and the game's launch colour
// (App/SplashView LaunchBg: the start-up loading screen's purple since 2026-11-30), so it reads as its start.
//
// The colours live in the activity's theme, which Unity writes into the Gradle project it generates. Apply() is run on
// that project by AndroidLaunchScreen (IPostGenerateGradleAndroidProject): for every theme the manifests name, its
// API 31+ definitions get the splash items (added to each values-vNN, NN >= 31, that defines it; and unless values-v31
// does, a copy of the base definition with them goes in values-v31/squish_launch.xml). No UnityEditor here, so tools/unity/launch-test checks it.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace SquishSquad.EditorTools
{
    public static class LaunchTheme
    {
        public const string Background = "#7c32b1";   // SplashView.LaunchBg (the start-up loading screen's purple, 2026-11-30)
        public const string FileName = "squish_launch.xml";

        static readonly XNamespace Android = "http://schemas.android.com/apk/res/android";

        public static (string name, string value)[] Items => new[]
        {
            ("android:windowSplashScreenBackground", Background),
            ("android:windowSplashScreenAnimatedIcon", "@android:color/transparent"),
            ("android:windowSplashScreenIconBackgroundColor", Background),
        };

        /// <summary>Changes the generated project under `root` (the folder with unityLibrary/ and launcher/); returns
        /// what it did, one line each (for the build log).</summary>
        public static List<string> Apply(string root)
        {
            var log = new List<string>();
            var modules = new[] { "unityLibrary", "launcher" }.Select(m => Path.Combine(root, m, "src", "main")).Where(Directory.Exists).ToList();
            var themes = new HashSet<string>();
            foreach (var m in modules)
            {
                var manifest = Path.Combine(m, "AndroidManifest.xml");
                if (!File.Exists(manifest)) continue;
                foreach (var e in XDocument.Load(manifest).Descendants().Where(e => e.Name.LocalName == "activity" || e.Name.LocalName == "application"))
                {
                    var t = (string)e.Attribute(Android + "theme");
                    if (t != null && t.StartsWith("@style/")) themes.Add(t.Substring(7));
                }
            }
            if (themes.Count == 0) log.Add("no theme named in the manifests");
            foreach (var theme in themes)
            {
                bool done = false;
                (string file, XDocument doc, XElement style)? baseDef = null;
                foreach (var m in modules)
                {
                    var res = Path.Combine(m, "res");
                    if (!Directory.Exists(res)) continue;
                    foreach (var dir in Directory.GetDirectories(res, "values*").OrderBy(d => d, StringComparer.Ordinal))
                    {
                        int api = Api(Path.GetFileName(dir));
                        foreach (var file in Directory.GetFiles(dir, "*.xml"))
                        {
                            XDocument doc;
                            try { doc = XDocument.Load(file); } catch { continue; }
                            var style = doc.Root?.Elements("style").FirstOrDefault(s => (string)s.Attribute("name") == theme);
                            if (style == null) continue;
                            if (api >= 31)
                            {
                                AddItems(style);
                                doc.Save(file);
                                log.Add($"{theme}: splash items in {Rel(root, file)}");
                                if (Path.GetFileName(dir) == "values-v31") done = true;   // (else API 31 still needs its own)
                            }
                            else if (Path.GetFileName(dir) == "values") baseDef = (file, doc, style);
                        }
                    }
                }
                if (done) continue;
                if (baseDef == null) { log.Add($"{theme}: not defined in the project (a library's): left as it is"); continue; }
                var copy = new XElement(baseDef.Value.style);
                AddItems(copy);
                var v31 = Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(baseDef.Value.file)), "values-v31");
                Directory.CreateDirectory(v31);
                var outFile = Path.Combine(v31, FileName);
                var outDoc = File.Exists(outFile) ? XDocument.Load(outFile) : new XDocument(new XElement("resources"));
                outDoc.Root.Elements("style").Where(s => (string)s.Attribute("name") == theme).Remove();
                // (the base file's namespace declarations, for any prefixed values in the copy)
                foreach (var ns in baseDef.Value.doc.Root.Attributes().Where(a => a.IsNamespaceDeclaration))
                    if (outDoc.Root.Attribute(ns.Name) == null) outDoc.Root.Add(new XAttribute(ns));
                outDoc.Root.Add(copy);
                outDoc.Save(outFile);
                log.Add($"{theme}: copied with the splash items into {Rel(root, outFile)}");
            }
            return log;
        }

        static void AddItems(XElement style)
        {
            foreach (var (name, value) in Items)
            {
                style.Elements("item").Where(i => (string)i.Attribute("name") == name).Remove();
                style.Add(new XElement("item", new XAttribute("name", name), value));
            }
        }

        // "values-v31" -> 31, "values-night-v33" -> 33, "values" -> 0
        static int Api(string dir)
        {
            foreach (var part in dir.Split('-'))
                if (part.Length > 1 && part[0] == 'v' && int.TryParse(part.Substring(1), out int v)) return v;
            return 0;
        }

        static string Rel(string root, string file) => file.StartsWith(root) ? file.Substring(root.Length).TrimStart('/', '\\') : file;
    }
}
