// Entry points for CI (.github/workflows/unity.yml), also usable from the editor's "Squish Squad" menu.
//   -executeMethod SquishSquad.EditorTools.CiBuild.CaptureMenu   screenshots of the Main Menu, Squish Stack and the
//                                                                start-up screens (splash, log in, verify) -> CiOut/*.png
//   -executeMethod SquishSquad.EditorTools.CiBuild.BuildAndroid  the APK -> Builds/Android/SquishSquad.apk (or -customBuildPath)
//                                                                a release build; DEV_BUILD=1 (or -devBuild) makes a debug one
//   -executeMethod SquishSquad.EditorTools.CiBuild.BuildPlay     the Google Play bundle -> Builds/Android/SquishSquad.aab
//   -executeMethod SquishSquad.EditorTools.CiBuild.BuildMac      a Mac app to try the game on (-buildTarget OSXUniversal)
//                                                                -> Builds/Mac/SquishSquad.app
//
// Release vs debug (the user, 2026-12-13):
//   release (the default; what players get, and what tools/unity/perf/lab.sh measures): a new email account must confirm
//     its address (the verify screen), real ads, no dev tools
//   debug (DEV_BUILD=1, or the editor's "Build Android APK (debug)"): a new account plays at once, no email
//     (AppFlow: Debug.isDebugBuild), Google's test ads (App/Ads.cs), the "Dev" button and Settings' DEVELOPER section;
//     the version check (config/version: an older app stops at "Update needed");
//     a Development Build (slower: never measure speed on it). The file is SquishSquad-debug.apk.
using System;
using System.IO;
using SquishSquad.Menu;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SquishSquad.EditorTools
{
    public static class CiBuild
    {
        // the reference phone first (compared with unity/Reference/menu-a15.png), then other screen shapes to look at
        static readonly (string name, int w, int h)[] Screens =
        {
            ("menu-a15", 2340, 1080),       // Galaxy A15 landscape
            ("menu-2400x1080", 2400, 1080), // a 20:9 phone
            ("menu-1920x1080", 1920, 1080), // 16:9
            ("menu-2048x1536", 2048, 1536), // a 4:3 tablet
        };

        [MenuItem("Squish Squad/Capture menu screenshots")]
        public static void CaptureMenu()
        {
            try
            {
                ProjectSetup.Apply();
                SquishSquad.Ui.UiFont.ReadJson ??= n => Resources.Load<TextAsset>("Fonts/" + n)?.text;
                SquishSquad.Ui.UiFont.ParseJson ??= j => JsonUtility.FromJson<SquishSquad.Ui.UiFontData>(j);
                SquishSquad.Ui.SvgText.Install();   // (the park's sign is SVG <text>)
                var layout = MenuLayout.Load();
                var outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "CiOut"));
                Directory.CreateDirectory(outDir);
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                // menu-a15.png (compared with the app's screenshot) shows the creature's still, as the reference does;
                // menu-a15-live.png and the others show it drawn live from its recorded rig frames (frame 0)
                foreach (var (name, w, h) in Screens) Shot(layout, outDir, name, w, h, name != "menu-a15");
                Shot(layout, outDir, "menu-a15-live", 2340, 1080, true);
                Shot(layout, outDir, "menu-a15-park", 2340, 1080, true, 3200f);   // after PLAY's walk to the Game Park
                // the games carousel at rest, 1.5 s after the walk ends (3060 ms), Squish Time in the middle (compare with
                // unity/Reference/park-a15.png around the creature, which is drawn live here), and on other screen shapes
                Shot(layout, outDir, "park-a15", 2340, 1080, true, 4560f);
                Shot(layout, outDir, "park-2400x1080", 2400, 1080, true, 4560f);
                Shot(layout, outDir, "park-2048x1536", 2048, 1536, true, 4560f);
                // Squish Stack, level 12: the intro banner, the deal, playing (compare with unity/Reference/stack-level-12.png:
                // the squishies are picked at random, so only the screen around them matches), and a move
                StackShots(outDir, 2340, 1080, "stack-a15", new[] { (600.0, "intro"), (2200.0, "deal"), (6500.0, "play"), (8000.0, "moved") });
                StackShots(outDir, 2400, 1080, "stack-2400x1080", new[] { (6500.0, "play") });
                StackShots(outDir, 2048, 1536, "stack-2048x1536", new[] { (6500.0, "play") });
                // its cards, opened at 6.5 s and settled 7.2 s later (compare with tools/unity/stack-test cards.mjs's pictures,
                // stack-result-7200.png and so on: the same sample result; the page behind is the level here)
                foreach (var card in new[] { "result", "fail", "pause", "hint" }) StackShots(outDir, 2340, 1080, "stack-a15", new[] { (6500.0, "card-" + card) });
                // the start-up screens (compare with tools/unity/auth-test capture.mjs's pictures of the same states)
                StartupShots(outDir, 2340, 1080, "a15");
                StartupShots(outDir, 2048, 1536, "2048x1536");
                PageShots(outDir);   // (the Characters page and the Level Pass)
                Exit(0);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                Exit(1);
            }
        }

        static void Shot(MenuLayout layout, string outDir, string name, int w, int h, bool live, float parkMs = -1)
        {
            var root = new GameObject("Capture").transform;
            var cam = MenuScreen.CreateCamera(root);
            MenuScreen.FitCamera(cam, w, h);
            var view = new MenuView(layout, root, w, h, layout.reference.level, layout.reference.season, "mittens", live);
            view.ParkStartGame = "squish";   // (not the editor's remembered game: the same picture every run)
            view.Tick(0f);
            if (parkMs >= 0)
            {
                view.EnterPark(0f);
                view.Tick(parkMs);
            }
            if (view.Creature != null) view.Creature.RenderAt(parkMs >= 0 ? parkMs / 1000f : 0f);
            var png = Render(cam, w, h);
            File.WriteAllBytes(Path.Combine(outDir, name + ".png"), png);
            Debug.Log($"[CiBuild] {name}.png {w}x{h}{(view.Creature != null ? " (live creature)" : "")}");
            view.Dispose();
            UnityEngine.Object.DestroyImmediate(root.gameObject);
        }

        static void StackShots(string outDir, int w, int h, string name, (double ms, string label)[] times)
        {
            var root = new GameObject("Capture").transform;
            var cam = MenuScreen.CreateCamera(root);
            MenuScreen.FitCamera(cam, w, h);
            SquishSquad.Ui.UiPiece.PxPerDp = h / 384f;
            var game = SquishSquad.Games.Stack.StackGame.Create(root, 12, w, h);
            game.Init(0);
            double t = 0;
            foreach (var (ms, label) in times)
            {
                // (the move at 7 s: the first cushion's top squishy onto the next cushion)
                if (label == "moved") { for (; t <= 7000; t += 1000.0 / 60) game.Advance(t); game.TapMove(0, 1); }
                var at = ms;
                if (label.StartsWith("card-")) { for (; t <= ms; t += 1000.0 / 60) game.Advance(t); game.ShowCard(label.Substring(5)); at = ms + 7200; }
                for (; t <= at; t += 1000.0 / 60) game.Advance(t);   // every frame, as the springs need
                File.WriteAllBytes(Path.Combine(outDir, $"{name}-{label}.png"), Render(cam, w, h));
                Debug.Log($"[CiBuild] {name}-{label}.png {w}x{h}");
            }
            UnityEngine.Object.DestroyImmediate(root.gameObject);
        }

        // the splash settled (7 s in, the app not ready: 90 %), log in, register, an error, and the verify screen
        static void StartupShots(string outDir, int w, int h, string size)
        {
            SquishSquad.Ui.UiFont.ReadJson = n => Resources.Load<TextAsset>("Fonts/" + n)?.text;
            SquishSquad.Ui.UiFont.ParseJson = j => JsonUtility.FromJson<SquishSquad.Ui.UiFontData>(j);
            SquishSquad.Ui.UiPiece.PxPerDp = h / 384f;
            float W = w / SquishSquad.Ui.UiPiece.PxPerDp, H = 384;
            var shots = new (string name, Func<System.Collections.Generic.List<SquishSquad.Ui.Screens.ScreenPiece>> pieces)[]
            {
                ("splash", () =>
                {
                    var ticker = new SquishSquad.Anim.Ticker(0);
                    var m = new SquishSquad.Ui.Screens.SplashModel(ticker);
                    for (double t = 16; t <= 7000; t += 16) ticker.Tick(t);
                    return new SquishSquad.Ui.Screens.SplashArt(W, H).Pieces(m);
                }),
                ("login", () => Auth(W, H, m => { })),
                ("login-error", () => Auth(W, H, m => m.Error = "Enter your email and password.")),
                ("register", () => Auth(W, H, m => m.Register = true)),
                ("register-error", () => Auth(W, H, m => { m.Register = true; m.Error = "Enter your age."; })),
                ("verify", () =>
                {
                    var m = new SquishSquad.Ui.Screens.VerifyModel { Email = "new.player@example.com" };
                    var art = new SquishSquad.Ui.Screens.VerifyArt(W, H);
                    return art.Pieces(m, new SquishSquad.Ui.Screens.VerifyUi(), art.Layout(m));
                }),
            };
            foreach (var (name, pieces) in shots)
            {
                var root = new GameObject("Capture").transform;
                var cam = MenuScreen.CreateCamera(root);
                MenuScreen.FitCamera(cam, w, h);
                var host = new SquishSquad.App.ScreenHost(root, name);
                host.Show(pieces());
                if (host.Creature != null) host.Creature.RenderAt(0f);
                File.WriteAllBytes(Path.Combine(outDir, $"start-{name}-{size}.png"), Render(cam, w, h));
                Debug.Log($"[CiBuild] start-{name}-{size}.png {w}x{h}");
                host.Dispose();
                UnityEngine.Object.DestroyImmediate(root.gameObject);
            }
        }

        static System.Collections.Generic.List<SquishSquad.Ui.Screens.ScreenPiece> Auth(float w, float h, Action<SquishSquad.Ui.Screens.AuthModel> set)
        {
            var m = new SquishSquad.Ui.Screens.AuthModel();
            set(m);
            var art = new SquishSquad.Ui.Screens.AuthArt(w, h);
            var f = art.Layout(m, out _);
            return art.Pieces(m, new SquishSquad.Ui.Screens.AuthUi { PillX = m.Register ? 1 : 0, CaretOn = false }, f);
        }

        static byte[] Render(Camera cam, int w, int h)
        {
            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 1 };
            var prev = RenderTexture.active;
            cam.targetTexture = rt;
            cam.aspect = (float)w / h;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;
            cam.targetTexture = null;
            var png = tex.EncodeToPNG();
            UnityEngine.Object.DestroyImmediate(tex);
            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);
            return png;
        }

        [MenuItem("Squish Squad/Build Android APK (debug)")]
        public static void BuildAndroidDebug() => Build(true);

        [MenuItem("Squish Squad/Build Android APK")]
        public static void BuildAndroid() =>
            Build(Environment.GetEnvironmentVariable("DEV_BUILD") == "1" || Array.IndexOf(Environment.GetCommandLineArgs(), "-devBuild") >= 0);

        // (not an overload of BuildAndroid: -executeMethod finds its method by name alone)
        static void Build(bool dev)
        {
            ProjectSetup.Apply();
            string file = dev ? "SquishSquad-debug.apk" : "SquishSquad.apk";
            var path = Arg("-customBuildPath") ?? "Builds/Android/" + file;
            if (Directory.Exists(path) || !path.EndsWith(".apk")) path = Path.Combine(path, file);
            else if (dev) path = Path.Combine(Path.GetDirectoryName(path), file);
            Debug.Log("[CiBuild] " + (dev ? "debug (Development Build)" : "release"));
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
            EditorUserBuildSettings.buildAppBundle = false;
            PlayerSettings.Android.splitApplicationBinary = false;   // one APK, no asset pack (BuildPlay splits)
            // (speed experiments) IL2CPP_CONFIG=Debug|Release|Master: the C++ compiler configuration for this build
            // (Master: link-time optimisation, so the rig's small runtime helpers can be inlined across files)
            var il2cppConfig = Environment.GetEnvironmentVariable("IL2CPP_CONFIG");
            if (!string.IsNullOrEmpty(il2cppConfig))
            {
                PlayerSettings.SetIl2CppCompilerConfiguration(UnityEditor.Build.NamedBuildTarget.Android, (Il2CppCompilerConfiguration)Enum.Parse(typeof(Il2CppCompilerConfiguration), il2cppConfig));
                Debug.Log("[CiBuild] IL2CPP C++ configuration: " + il2cppConfig);
            }
            // (speed experiments) IL2CPP_ARGS: more arguments for il2cpp for this build (e.g. --compiler-flags=-O3)
            var il2cppArgs = Environment.GetEnvironmentVariable("IL2CPP_ARGS");
            if (!string.IsNullOrEmpty(il2cppArgs)) { PlayerSettings.SetAdditionalIl2CppArgs(il2cppArgs); Debug.Log("[CiBuild] IL2CPP arguments: " + il2cppArgs); }
            // (speed experiments) PROFILEABLE=1: the app profileable from adb's shell (<profileable android:shell="true"/>),
            // so simpleperf can sample its native code (the IL2CPP C++) on a phone; a library made for this build only
            string prof = Environment.GetEnvironmentVariable("PROFILEABLE") == "1" ? "Assets/Plugins/Android/Profileable.androidlib" : null;
            if (prof != null)
            {
                Directory.CreateDirectory(prof);
                File.WriteAllText(Path.Combine(prof, "AndroidManifest.xml"), "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<manifest xmlns:android=\"http://schemas.android.com/apk/res/android\" xmlns:tools=\"http://schemas.android.com/tools\">\n    <application>\n        <profileable android:shell=\"true\" tools:targetApi=\"29\" />\n    </application>\n</manifest>\n");
                File.WriteAllText(Path.Combine(prof, "build.gradle"), "apply plugin: 'com.android.library'\nandroid {\n    namespace 'com.plushcrush.unity.profileable'\n    sourceSets { main { manifest.srcFile 'AndroidManifest.xml' } }\n    compileSdkVersion 35\n    buildToolsVersion '36.0.0'\n    defaultConfig { minSdkVersion 23 }\n}\n");
                File.WriteAllText(Path.Combine(prof, "project.properties"), "android.library=true\n");
                AssetDatabase.Refresh();
                Debug.Log("[CiBuild] profileable");
            }
            UnityEditor.Build.Reporting.BuildReport report;
            try
            {
                report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { ProjectSetup.MainScene },
                    locationPathName = path,
                    target = BuildTarget.Android,
                    options = dev ? BuildOptions.Development : BuildOptions.None,
                });
            }
            finally
            {
                if (prof != null) { AssetDatabase.DeleteAsset(prof); AssetDatabase.Refresh(); }
            }
            Debug.Log($"[CiBuild] Android build: {report.summary.result}, {report.summary.totalSize / 1048576f:0.0} MB, {report.summary.totalErrors} errors -> {path}");
            Exit(report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1);
        }

        // The Google Play build (2026-12-17): an Android App Bundle (.aab), Play's only format for new apps. Play takes at
        // most 200 MB (compressed) in the base module, and the art alone is ~400 MB, so "Split Application Binary" is on:
        // the base keeps the code, the plug-ins and the first scene (Main.unity, empty), and Unity puts the rest
        // (Resources, StreamingAssets) in UnityDataAssetPack, an install-time asset pack (up to 1.5 GB) that Play
        // installs with the app, so Resources.Load and the movies work as before. Targets API 36 (Play's requirement
        // from 2026-08-31). The APK above (side-by-side testing, tools/unity/perf/lab.sh) is unchanged: one file, no pack.
        //   -executeMethod SquishSquad.EditorTools.CiBuild.BuildPlay  -> Builds/Android/SquishSquad.aab (or -customBuildPath)
        // From the environment or the command line, as game-ci/unity-builder passes them (never committed):
        // ANDROID_VERSION_CODE / -androidVersionCode (must go up with every upload), and the upload key:
        // ANDROID_KEYSTORE_NAME / -androidKeystoreName (the .keystore's path, from the project folder),
        // ANDROID_KEYSTORE_PASS / -androidKeystorePass, ANDROID_KEYALIAS_NAME / -androidKeyaliasName,
        // ANDROID_KEYALIAS_PASS / -androidKeyaliasPass. Without the key the bundle is signed with the debug key, and
        // Play refuses it. The sizes of its parts: unity/ci/bundle-size.sh (CI's play-bundle job runs it).
        [MenuItem("Squish Squad/Build for Google Play (AAB)")]
        public static void BuildPlay()
        {
            ProjectSetup.Apply();
            var path = Arg("-customBuildPath") ?? "Builds/Android/SquishSquad.aab";
            if (Directory.Exists(path) || !path.EndsWith(".aab")) path = Path.Combine(path, "SquishSquad.aab");
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));

            // what this build changes, put back afterwards so the project's settings (and the APK build) stay as they were
            bool wasBundle = EditorUserBuildSettings.buildAppBundle, wasSplit = PlayerSettings.Android.splitApplicationBinary;
            var wasTarget = PlayerSettings.Android.targetSdkVersion;
            int wasCode = PlayerSettings.Android.bundleVersionCode;
            bool wasCustomKey = PlayerSettings.Android.useCustomKeystore;
            string wasKeystore = PlayerSettings.Android.keystoreName, wasAlias = PlayerSettings.Android.keyaliasName;

            EditorUserBuildSettings.buildAppBundle = true;
            PlayerSettings.Android.splitApplicationBinary = true;
            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)36;
            string Setting(string env, string arg) { var v = Environment.GetEnvironmentVariable(env); return string.IsNullOrEmpty(v) ? Arg(arg) : v; }
            if (int.TryParse(Setting("ANDROID_VERSION_CODE", "-androidVersionCode"), out var c) && c > 0) PlayerSettings.Android.bundleVersionCode = c;
            var keystore = Setting("ANDROID_KEYSTORE_NAME", "-androidKeystoreName");
            if (!string.IsNullOrEmpty(keystore) && File.Exists(keystore))
            {
                PlayerSettings.Android.useCustomKeystore = true;
                PlayerSettings.Android.keystoreName = Path.GetFullPath(keystore);
                PlayerSettings.Android.keystorePass = Setting("ANDROID_KEYSTORE_PASS", "-androidKeystorePass") ?? "";
                PlayerSettings.Android.keyaliasName = Setting("ANDROID_KEYALIAS_NAME", "-androidKeyaliasName") ?? "";
                PlayerSettings.Android.keyaliasPass = Setting("ANDROID_KEYALIAS_PASS", "-androidKeyaliasPass") ?? "";
            }
            else Debug.LogWarning("[CiBuild] no upload key (ANDROID_KEYSTORE_NAME): signed with the debug key, Google Play will refuse this bundle");
            Debug.Log($"[CiBuild] Google Play bundle: version code {PlayerSettings.Android.bundleVersionCode}, target API 36, split binary");

            UnityEditor.Build.Reporting.BuildReport report;
            try
            {
                report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { ProjectSetup.MainScene },
                    locationPathName = path,
                    target = BuildTarget.Android,
                    options = BuildOptions.None,
                });
            }
            finally
            {
                EditorUserBuildSettings.buildAppBundle = wasBundle;
                PlayerSettings.Android.splitApplicationBinary = wasSplit;
                PlayerSettings.Android.targetSdkVersion = wasTarget;
                PlayerSettings.Android.bundleVersionCode = wasCode;
                PlayerSettings.Android.useCustomKeystore = wasCustomKey;
                PlayerSettings.Android.keystoreName = wasKeystore;
                PlayerSettings.Android.keyaliasName = wasAlias;
                PlayerSettings.Android.keystorePass = "";
                PlayerSettings.Android.keyaliasPass = "";
            }
            Debug.Log($"[CiBuild] Google Play bundle: {report.summary.result}, {report.summary.totalSize / 1048576f:0.0} MB, {report.summary.totalErrors} errors -> {path}");
            Debug.Log("[CiBuild] each part's download size: unity/ci/bundle-size.sh " + path + " <bundletool.jar> (or Play Console > App bundle explorer)");
            Exit(report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1);
        }

        // A Mac app for trying the game on the desktop (2026-12-19): the mouse stands in for a finger (every screen reads
        // the mouse when there are no touches), and the Android-only parts (ads, billing, haptics, reminders) are left
        // out by their UNITY_ANDROID guards. A window the A15's shape (19.5:9, landscape) that can be resized. Mono, as
        // this editor has no IL2CPP for the Mac: never measure speed on it (tools/unity/perf/lab.sh measures the APK).
        // Release by default, as the APK; DEV_BUILD=1 (or -devBuild) makes a Development Build, with the dev tools.
        //   -buildTarget OSXUniversal -executeMethod SquishSquad.EditorTools.CiBuild.BuildMac
        //     -> Builds/Mac/SquishSquad.app (or -customBuildPath)
        [MenuItem("Squish Squad/Build Mac app")]
        public static void BuildMac()
        {
            ProjectSetup.Apply();
            bool dev = Environment.GetEnvironmentVariable("DEV_BUILD") == "1" || Array.IndexOf(Environment.GetCommandLineArgs(), "-devBuild") >= 0;
            string file = dev ? "SquishSquad-debug.app" : "SquishSquad.app";
            var path = Arg("-customBuildPath") ?? "Builds/Mac/" + file;
            if (!path.EndsWith(".app")) path = Path.Combine(path, file);
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
            Debug.Log("[CiBuild] Mac " + (dev ? "debug (Development Build)" : "release"));

            // what this build changes, put back afterwards so the project's settings stay as they were
            var standalone = UnityEditor.Build.NamedBuildTarget.Standalone;
            var wasBackend = PlayerSettings.GetScriptingBackend(standalone);
            var wasMode = PlayerSettings.fullScreenMode;
            int wasW = PlayerSettings.defaultScreenWidth, wasH = PlayerSettings.defaultScreenHeight;
            bool wasResizable = PlayerSettings.resizableWindow;

            PlayerSettings.SetScriptingBackend(standalone, ScriptingImplementation.Mono2x);
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1560;   // 2340 x 1080 at two thirds
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.resizableWindow = true;

            UnityEditor.Build.Reporting.BuildReport report;
            try
            {
                report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { ProjectSetup.MainScene },
                    locationPathName = path,
                    target = BuildTarget.StandaloneOSX,
                    options = dev ? BuildOptions.Development : BuildOptions.None,
                });
            }
            finally
            {
                PlayerSettings.SetScriptingBackend(standalone, wasBackend);
                PlayerSettings.fullScreenMode = wasMode;
                PlayerSettings.defaultScreenWidth = wasW;
                PlayerSettings.defaultScreenHeight = wasH;
                PlayerSettings.resizableWindow = wasResizable;
            }
            Debug.Log($"[CiBuild] Mac build: {report.summary.result}, {report.summary.totalSize / 1048576f:0.0} MB, {report.summary.totalErrors} errors -> {path}");
            Exit(report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1);
        }

        // The Characters page and the Level Pass at rest, offline (the exported demo save: Mittens in use, level and coins
        // the exported menu's), on the reference screen and a tablet. Compare with tools/unity/pages-test's pictures
        // (webgame/test/out/unity-pages/unity/ch-top.png; the Level Pass there is the test player's, level 7).
        static void PageShots(string outDir)
        {
            SquishSquad.Ui.UiFont.ReadJson = n => Resources.Load<TextAsset>("Fonts/" + n)?.text;
            SquishSquad.Ui.UiFont.ParseJson = j => JsonUtility.FromJson<SquishSquad.Ui.UiFontData>(j);
            foreach (var (size, w, h) in new[] { ("a15", 2340, 1080), ("2048x1536", 2048, 1536) })
                foreach (var lp in new[] { true, false })
                {
                    var root = new GameObject("Capture").transform;
                    var cam = MenuScreen.CreateCamera(root);
                    MenuScreen.FitCamera(cam, w, h);
                    IMenuPage page = lp ? (IMenuPage)LevelPassPage.Open(root, w, h, 0, 1000) : CharactersPage.Open(root, w, h, 0, 1000);
                    var name = (lp ? "levelpass-" : "characters-") + size;
                    if (page != null)
                    {
                        for (float t = 0; t <= 4000; t += 1000f / 30) page.Tick(t);   // (the Characters page's loading screen over by then)
                        File.WriteAllBytes(Path.Combine(outDir, name + ".png"), Render(cam, w, h));
                        Debug.Log($"[CiBuild] {name}.png {w}x{h}");
                        page.Dispose();
                    }
                    else Debug.LogWarning($"[CiBuild] {name}: the page isn't exported (tools/unity/export-pages.mjs)");
                    UnityEngine.Object.DestroyImmediate(root.gameObject);
                }
        }

        static string Arg(string name)
        {
            var a = Environment.GetCommandLineArgs();
            for (int i = 0; i < a.Length - 1; i++) if (a[i] == name) return a[i + 1];
            return null;
        }

        static void Exit(int code)
        {
            if (Application.isBatchMode) EditorApplication.Exit(code);
        }
    }
}
