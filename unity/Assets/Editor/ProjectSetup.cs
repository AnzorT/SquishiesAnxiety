// Project settings kept in code, so the project needs no hand-edited settings files: applied whenever the editor loads
// the project (and by CI before a build). Idempotent: it only writes what differs.
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SquishSquad.EditorTools
{
    [InitializeOnLoad]
    public static class ProjectSetup
    {
        public const string MainScene = "Assets/Scenes/Main.unity";
        // its own id, so it installs next to the current app on the same phone for side-by-side testing.
        // (The Firebase config is keyed to com.plushcrush.app; Firebase needs this id added, or the switch, later.)
        public const string AppId = "com.plushcrush.unity";

        static ProjectSetup() => EditorApplication.delayCall += Apply;

        [MenuItem("Squish Squad/Apply project settings")]
        public static void Apply()
        {
            if (PlayerSettings.companyName != "PlushCrush") PlayerSettings.companyName = "PlushCrush";
            if (PlayerSettings.productName != "Squish Squad") PlayerSettings.productName = "Squish Squad";
            foreach (var t in new[] { NamedBuildTarget.Android, NamedBuildTarget.iOS, NamedBuildTarget.Standalone })
                if (PlayerSettings.GetApplicationIdentifier(t) != AppId) PlayerSettings.SetApplicationIdentifier(t, AppId);

            // the web page blends in sRGB ("gamma") space; so must Unity, or every soft edge and shadow comes out different
            if (PlayerSettings.colorSpace != ColorSpace.Gamma) PlayerSettings.colorSpace = ColorSpace.Gamma;

            // (2026-12-19, the user: "i dont want it to flip, i want it to stay in just 1 position of its landscape mode")
            // landscape, one way round only: turning the phone over no longer flips the game
            if (PlayerSettings.defaultInterfaceOrientation != UIOrientation.LandscapeLeft)
                PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

            // Android: 64-bit ARM needs IL2CPP; the current app's minimum is API 23
            if (PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) != ScriptingImplementation.IL2CPP)
                PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            if (PlayerSettings.Android.minSdkVersion < AndroidSdkVersions.AndroidApiLevel23)
                PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
            // (2026-11-27, measured on the A15, UNITY_LEFT.md "Speed on the A15") no engine code stripping: the app makes
            // its objects in code, no scene holds a script, and the stripping dropped MonoScript: an error with a stack
            // trace for every AddComponent and every OnGUI (IMGUI's skin couldn't load), ~125 a second on the menu
            if (PlayerSettings.stripEngineCode) PlayerSettings.stripEngineCode = false;
            // the frame drawn already turned for the sideways game (else Android turns each frame on the GPU)
            if (!PlayerSettings.vulkanEnablePreTransform) PlayerSettings.vulkanEnablePreTransform = true;
            // the CPU / GPU frame times PerfLog's "[Perf]" line reports (App/PerfLog.cs)
            if (!PlayerSettings.enableFrameTimingStats) PlayerSettings.enableFrameTimingStats = true;

            // (2026-11-30, measured on the A15: Squish Hop's rig step 16.7 -> 15.0 ms) Unity compiles Android's IL2CPP code for
            // size (-Os, with stack canaries): for speed instead. Android only: the other platforms' compilers differ.
            var il2cpp = EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android ? "--compiler-flags=-O3 --compiler-flags=-fno-stack-protector --compiler-flags=-mno-outline-atomics" : "";
            if ((PlayerSettings.GetAdditionalIl2CppArgs() ?? "") != il2cpp) PlayerSettings.SetAdditionalIl2CppArgs(il2cpp);

            // (2026-11-29) no "Made with Unity" screen at launch: the app opens straight on its own splash (App/SplashView),
            // as the React Native app does. Unity 6 lets every plan, Personal included, turn it off.
            if (PlayerSettings.SplashScreen.show) PlayerSettings.SplashScreen.show = false;
            if (PlayerSettings.SplashScreen.showUnityLogo) PlayerSettings.SplashScreen.showUnityLogo = false;

            // the menu reads touches through UnityEngine.Input (the Input Manager); takes effect after an editor restart
            SetProjectSetting("activeInputHandler", 0);

            // Preferences > General > Script Changes While Playing: "Recompile After Finished Playing" (1). The editor's
            // default, "Recompile And Continue Playing" (0), swaps the code under the running app and resets every static
            // it set up at launch (the fonts, the screens' layouts): each screen then throws every frame. So 0 always
            // becomes 1; "Stop Playing And Recompile" (2), if chosen in Preferences, stays.
            if (EditorPrefs.GetInt("ScriptCompilationDuringPlay", 0) == 0) EditorPrefs.SetInt("ScriptCompilationDuringPlay", 1);

            AppIcons();
            EnsureMainScene();
        }

        // The app's icon (2026-11-29): the Squish Squad art (Assets/Icons, made from the user's picture). Android 8+ draws
        // the adaptive one: AppIconBack is the art at 80 of its 108 dp, so the 72 dp a launcher shows (a circle or a
        // squircle) holds the title and the squad; AppIconFore is clear. Older phones get the round or the square one.
        public const string IconDir = "Assets/Icons/";

        static void AppIcons()
        {
            var back = AssetDatabase.LoadAssetAtPath<Texture2D>(IconDir + "AppIconBack.png");
            var fore = AssetDatabase.LoadAssetAtPath<Texture2D>(IconDir + "AppIconFore.png");
            var round = AssetDatabase.LoadAssetAtPath<Texture2D>(IconDir + "AppIconRound.png");
            var square = AssetDatabase.LoadAssetAtPath<Texture2D>(IconDir + "AppIcon.png");
            if (back == null || fore == null || round == null || square == null) return;   // (not imported yet: the next Apply)
            // (the kinds by name, AndroidPlatformIconKind's Adaptive / Round / Legacy: no reference to the Android module,
            // so the project still compiles where Android support isn't installed)
            foreach (var kind in PlayerSettings.GetSupportedIconKinds(NamedBuildTarget.Android))
            {
                var name = kind.ToString();
                if (name.IndexOf("Adaptive", System.StringComparison.OrdinalIgnoreCase) >= 0) Icons(kind, back, fore);   // (background, foreground)
                else if (name.IndexOf("Round", System.StringComparison.OrdinalIgnoreCase) >= 0) Icons(kind, round);
                else if (name.IndexOf("Legacy", System.StringComparison.OrdinalIgnoreCase) >= 0) Icons(kind, square);
            }
        }

        static void Icons(PlatformIconKind kind, params Texture2D[] layers)
        {
            var icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
            bool changed = false;
            foreach (var icon in icons)
            {
                var now = icon.GetTextures();
                if (now != null && now.SequenceEqual(layers)) continue;
                icon.SetTextures(layers);
                changed = true;
            }
            if (changed) PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, icons);
        }

        static void SetProjectSetting(string name, int value)
        {
            var asset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset").FirstOrDefault();
            if (asset == null) return;
            var so = new SerializedObject(asset);
            var p = so.FindProperty(name);
            if (p == null || p.intValue == value) return;
            p.intValue = value;
            so.ApplyModifiedProperties();
        }

        // an empty scene: Boot (RuntimeInitializeOnLoadMethod) builds the menu in whatever scene runs
        public static void EnsureMainScene()
        {
            if (!File.Exists(MainScene))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(MainScene));
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                EditorSceneManager.SaveScene(scene, MainScene);
                AssetDatabase.Refresh();
            }
            var list = EditorBuildSettings.scenes;
            if (list.Length != 1 || list[0].path != MainScene || !list[0].enabled)
                EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(MainScene, true) };
        }
    }

    // The menu's (and the Game Park carousel's) pictures go in exactly as exported: no resizing, no compression, no mipmaps (pixel for pixel with the
    // app on the reference screen). The house pictures are JPEG bytes (.bytes), decoded at run time, so they aren't
    // textures here at all.
    public sealed class MenuArtImport : AssetPostprocessor
    {
        // The phone build's art: ASTC 4x4 on Android (8 bits a pixel instead of RGBA32's 32: a quarter of the APK's and
        // the GPU's memory, hardly visible at the A15's density). Standalone and the editor stay exact (RGBA32), so the
        // screenshot comparisons with Chrome are unchanged. false: Android exact too.
        public const bool CompressOnAndroid = true;

        static void PhoneArt(TextureImporter ti)
        {
            if (!CompressOnAndroid) return;
            var s = ti.GetPlatformTextureSettings("Android");
            s.overridden = true;
            s.maxTextureSize = 4096;
            s.format = TextureImporterFormat.ASTC_4x4;
            s.compressionQuality = 100;
            ti.SetPlatformTextureSettings(s);
        }

        void OnPreprocessTexture()
        {
            var ti = (TextureImporter)assetImporter;
            // (2026-12-01: a picture whose .meta has only its guid came in as a cubemap: Resources.Load<Texture2D> gave null, and
            //  it was ten times its size in the APK: the feeding game's kitchen, the start-up screen's 280 frames. 2026-12-08: the
            //  same for Sleepover's 40 pictures, the app icon (ProjectSetup.AppIcons found nothing: no icon on the phone or the PC)
            //  and the yard games' coin. So every picture the app loads or uses as its icon is flat: none is meant as a cubemap)
            if (assetPath.StartsWith("Assets/Resources/") || assetPath.StartsWith(ProjectSetup.IconDir)) ti.textureShape = TextureImporterShape.Texture2D;
            if (assetPath.StartsWith("Assets/Resources/Feed/"))
            {
                // the kitchen feeding game's kitchen (2026-11-30, tools/unity/export-feed.mjs): one whole-screen picture,
                // shown at its own size (no mipmaps, never resized to a power of two); ASTC 4x4 on Android (~2.5 MB on the
                // GPU at 2342 x 1082), freed when the game closes (FeedScreen)
                ti.textureType = TextureImporterType.Default; ti.npotScale = TextureImporterNPOTScale.None; ti.mipmapEnabled = false;
                ti.alphaSource = TextureImporterAlphaSource.None; ti.sRGBTexture = true;
                ti.wrapMode = TextureWrapMode.Clamp; ti.filterMode = FilterMode.Bilinear;
                var a = ti.GetPlatformTextureSettings("Android");
                a.overridden = true; a.maxTextureSize = 4096; a.format = TextureImporterFormat.ASTC_4x4; a.compressionQuality = 100;
                ti.SetPlatformTextureSettings(a);
                return;
            }
            if (assetPath.StartsWith("Assets/Resources/Sleep/"))
            {
                // Shh! Sleepover's bedroom (2026-12-01, cut from prototypes/sleepover at 2x): the room (2340 x 1080) and its
                // parts (door, hall, pillows, clock, string lights' glow), the card's poster, the hub's mode pictures and
                // the twist pictures (twist-01..10-a|b|c, 704 x 563: the next night's loaded ahead, the last gate's freed): shown at
                // about their own size, as the feeding game's kitchen (no mipmaps, never resized to a power of two); ASTC
                // 4x4 on Android; freed when the bedroom's games close (SleepScreen)
                ti.textureType = TextureImporterType.Default; ti.npotScale = TextureImporterNPOTScale.None; ti.mipmapEnabled = false;
                ti.alphaIsTransparency = true; ti.alphaSource = TextureImporterAlphaSource.FromInput; ti.sRGBTexture = true;
                ti.wrapMode = TextureWrapMode.Clamp; ti.filterMode = FilterMode.Bilinear;
                var a = ti.GetPlatformTextureSettings("Android");
                a.overridden = true; a.maxTextureSize = 4096; a.format = TextureImporterFormat.ASTC_4x4; a.compressionQuality = 100;
                ti.SetPlatformTextureSettings(a);
                return;
            }
            if (assetPath.StartsWith("Assets/Resources/Bath/"))
            {
                // Bubble Scrub's bathroom (2026-12-08, cut from prototypes/bubble-scrub: tools/unity/bath-test cut-art.mjs and
                // rooms.mjs): the room at each renovation tier (room-1..5, 2340 x 1080), the tub's back and front per tier, the
                // taps, the shower, the mat and the towel, the card's poster, and the pieces the game moves about (the suds,
                // the dirt, drops, rings, the tools in your hand: cut at 2-3x, drawn about their size or smaller): as the
                // Sleepover's (no mipmaps, never resized to a power of two); ASTC 4x4 on Android; freed when the bathroom's
                // games close (BathScreen)
                ti.textureType = TextureImporterType.Default; ti.npotScale = TextureImporterNPOTScale.None; ti.mipmapEnabled = false;
                ti.alphaIsTransparency = true; ti.alphaSource = TextureImporterAlphaSource.FromInput; ti.sRGBTexture = true;
                ti.wrapMode = TextureWrapMode.Clamp; ti.filterMode = FilterMode.Bilinear;
                var a = ti.GetPlatformTextureSettings("Android");
                a.overridden = true; a.maxTextureSize = 4096; a.format = TextureImporterFormat.ASTC_4x4; a.compressionQuality = 100;
                ti.SetPlatformTextureSettings(a);
                return;
            }
            if (assetPath.StartsWith("Assets/Resources/Club/"))
            {
                // the Dance Club's games (2026-12-11, cut from prototypes/dance-club, dance-machine and air-hockey at 2x): each
                // game's room, its machine, the pieces it moves about and its poster (Club/<game>/), and the CLUB GAMES page's
                // cards: as Bubble Scrub's (no mipmaps, never resized to a power of two); ASTC 4x4 on Android; freed when the
                // game closes
                ti.textureType = TextureImporterType.Default; ti.npotScale = TextureImporterNPOTScale.None; ti.mipmapEnabled = false;
                ti.alphaIsTransparency = true; ti.alphaSource = TextureImporterAlphaSource.FromInput; ti.sRGBTexture = true;
                ti.wrapMode = TextureWrapMode.Clamp; ti.filterMode = FilterMode.Bilinear;
                var a = ti.GetPlatformTextureSettings("Android");
                a.overridden = true; a.maxTextureSize = 4096; a.format = TextureImporterFormat.ASTC_4x4; a.compressionQuality = 100;
                ti.SetPlatformTextureSettings(a);
                return;
            }
            if (assetPath.StartsWith("Assets/Resources/Launch/"))
            {
                // the start-up screen's squishies, frame by frame (2026-11-30): shown at about their own size, as they are
                // (no mipmaps, never resized to a power of two); ASTC 6x6 on Android (~0.45 bytes a px: ~30 MB for the 280
                // frames, freed when the screen ends)
                ti.textureType = TextureImporterType.Default; ti.npotScale = TextureImporterNPOTScale.None; ti.mipmapEnabled = false;
                ti.alphaIsTransparency = true; ti.alphaSource = TextureImporterAlphaSource.FromInput; ti.sRGBTexture = true;
                ti.wrapMode = TextureWrapMode.Clamp; ti.filterMode = FilterMode.Bilinear;
                var a = ti.GetPlatformTextureSettings("Android");
                a.overridden = true; a.maxTextureSize = 1024; a.format = TextureImporterFormat.ASTC_6x6; a.compressionQuality = 100;
                ti.SetPlatformTextureSettings(a);
                return;
            }
            if (assetPath.StartsWith(ProjectSetup.IconDir))
            {
                // the app's icon: kept exact (Unity makes each launcher size from it), never resized to a power of two
                ti.textureType = TextureImporterType.Default; ti.npotScale = TextureImporterNPOTScale.None; ti.mipmapEnabled = false;
                ti.alphaIsTransparency = true; ti.alphaSource = TextureImporterAlphaSource.FromInput; ti.sRGBTexture = true;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                return;
            }
            if (assetPath.StartsWith("Assets/Resources/Creatures/"))
            {
                // the rigs' fabric-grain tile: exact pixels, repeated over the creature
                ti.textureType = TextureImporterType.Default; ti.npotScale = TextureImporterNPOTScale.None; ti.mipmapEnabled = false;
                ti.wrapMode = TextureWrapMode.Repeat; ti.filterMode = FilterMode.Point; ti.sRGBTexture = true; ti.alphaSource = TextureImporterAlphaSource.FromInput;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                return;
            }
            if (assetPath.StartsWith("Assets/Resources/Stack/art/"))
            {
                // the squishies' cut-outs (every game uses them): drawn at many sizes, often well below their own, so
                // mipmapped (trilinear) like Chrome's smooth downscaling; kept exact, never resized to a power of two
                ti.textureType = TextureImporterType.Default; ti.npotScale = TextureImporterNPOTScale.None;
                ti.mipmapEnabled = true; ti.filterMode = FilterMode.Trilinear; ti.wrapMode = TextureWrapMode.Clamp;
                ti.alphaIsTransparency = true; ti.alphaSource = TextureImporterAlphaSource.FromInput; ti.sRGBTexture = true;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                PhoneArt(ti);
                return;
            }
            if (assetPath.StartsWith("Assets/Resources/Shop/") || assetPath.StartsWith("Assets/Resources/Chests/") || assetPath.StartsWith("Assets/Resources/Screens/"))
            {
                // (2026-12-04, the user: the chests looked "as if it's medium settings") The Shop's pictures (the group chests,
                // coins, gems), the chests' (the vault rooms, the reveal's creature stills, card backgrounds and names) and the
                // Screens/ ones (the wood backdrop of every Screens/ screen, the streak's chest) came in with Unity's
                // defaults: resized to a power of two (a 480 x 400 chest to 512 x 512, a 600 x 384 tile squeezed to
                // 512 x 512, the 2340 x 1080 vault rooms and wood to 2048 x 1024, past the 2048 cap), ASTC 6x6 on Android
                // at half quality, and no edge colour under the clear pixels. Now as Stack/art's: kept their own size,
                // mipmapped (trilinear) for the ones drawn smaller than they are, ASTC 4x4 on Android, exact elsewhere.
                // The screen-sized ones (the rooms, the wood, the rays) are drawn at about their size: no mipmaps.
                // (The .meta files say the same, so a change here wants them rewritten too, or only new pictures get it.)
                string p = assetPath;
                bool screenSized = p.StartsWith("Assets/Resources/Chests/vault/") || p.StartsWith("Assets/Resources/Chests/vault-table")
                    || p.StartsWith("Assets/Resources/Shop/deals/") || p.StartsWith("Assets/Resources/Chests/gemcard/")   // (the Deals cards' scenes, the gems' card)
                    || p.StartsWith("Assets/Resources/Screens/img/wood-bg") || p.StartsWith("Assets/Resources/Screens/img/rays");
                ti.textureType = TextureImporterType.Default; ti.npotScale = TextureImporterNPOTScale.None;
                ti.mipmapEnabled = !screenSized; ti.filterMode = screenSized ? FilterMode.Bilinear : FilterMode.Trilinear; ti.wrapMode = TextureWrapMode.Clamp;
                ti.alphaIsTransparency = true; ti.alphaSource = TextureImporterAlphaSource.FromInput; ti.sRGBTexture = true;
                ti.maxTextureSize = 4096;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                PhoneArt(ti);
                return;
            }
            // (Resources/Park: the Game Park's carousel, tools/unity/export-park.mjs; the games' pieces and rooms)
            string[] exact = { "Assets/Resources/Menu/", "Assets/Resources/Park/", "Assets/Resources/Stack/", "Assets/Resources/Sort/", "Assets/Resources/Hop/", "Assets/Resources/Squishdoku/", "Assets/Resources/Cards/", "Assets/Resources/Squish/" };
            bool ours = false;
            foreach (var e in exact) if (assetPath.StartsWith(e)) { ours = true; break; }
            if (!ours) return;
            ti.textureType = TextureImporterType.Default;
            ti.npotScale = TextureImporterNPOTScale.None;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;     // spreads edge colours into transparent pixels: no dark fringes when scaled
            ti.alphaSource = TextureImporterAlphaSource.FromInput;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.filterMode = FilterMode.Bilinear;
            ti.sRGBTexture = true;
            ti.isReadable = false;
            ti.maxTextureSize = 4096;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            foreach (var platform in new[] { "Android", "iPhone", "Standalone" })
            {
                var s = ti.GetPlatformTextureSettings(platform);
                s.overridden = true;
                s.maxTextureSize = 4096;
                s.format = TextureImporterFormat.RGBA32;
                s.textureCompression = TextureImporterCompression.Uncompressed;
                ti.SetPlatformTextureSettings(s);
            }
            PhoneArt(ti);
        }
    }
}
