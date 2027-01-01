// The Unity port's start-up flow, checked two ways (its questions: tools/unity/screens-test -- start):
//
//   dotnet run -c Release --project tools/unity/auth-test -- menu <dir>
//       <dir> from menu.mjs: the menu's coin / gem pills and the crest's number / XP ring for several profiles, drawn
//       from Menu/HudArt.cs over the app's menu with those parts hidden, against the app's menu with them.
//   dotnet run --project tools/unity/auth-test -- emu
//       the start (nobody logs in: a guest, the server's startGame, Google Play Games' answers) and the profile -> HUD
//       values against the Firebase Local
//       Emulator Suite (tools/unity/backend/start-emulators.sh; demo-squish; every request to 127.0.0.1 only).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using SquishSquad.Anim;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

static partial class Program
{
    static string Root => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../../"));
    public static string Res(string p) => Path.Combine(Root, "unity/Assets/Resources", p);

    static async Task<int> Main(string[] args)
    {
        var opts = new JsonSerializerOptions { IncludeFields = true };
        UiFont.ReadJson = n => File.ReadAllText(Res("Fonts/" + n + ".json"));
        UiFont.ParseJson = j => JsonSerializer.Deserialize<UiFontData>(j, opts);
        if (Environment.GetEnvironmentVariable("YOGA_ROUND") is string r) FlexNode.PointScale = float.Parse(r, System.Globalization.CultureInfo.InvariantCulture);
        string mode = args.Length > 0 ? args[0] : "shots";
        if (mode == "emu") return await Emu.Run();
        if (mode == "update") return UpdateShot(args.Length > 1 ? args[1] : "auth-shots");
        if (mode == "menu") return MenuShots.Run(args[1]);
        if (mode == "intro") return IntroShots.Run(args[1]);
        if (mode == "leap") return IntroShots.Leap(args[1]);
        if (mode == "toprow") return TopRow.Run(args[1]);
        if (mode == "tapcap") return IntroShots.TapCap(args[1], args.Skip(2).ToArray());
        if (mode == "rainframes") return IntroShots.RainFrames(args[1], args[2], args.Length > 3 ? int.Parse(args[3]) : 30, args.Length > 4 ? double.Parse(args[4], System.Globalization.CultureInfo.InvariantCulture) : 3000);
        if (mode == "rain") return IntroShots.Rain(args[1], args.Length > 2 ? double.Parse(args[2], System.Globalization.CultureInfo.InvariantCulture) : 1234);
        return UpdateShot("auth-shots");
    }

    // ---- the start-up screens ----------------------------------------------------------------------------------------
    const float W = 832, H = 384;

    // the "Update needed" pop-up (Ui/Screens/UpdateArt), drawn at the A15's size and a tablet's, pressed and not: no app
    // picture to compare with (the React Native app has no such screen), to look at
    static int UpdateShot(string dir)
    {
        Directory.CreateDirectory(dir);
        foreach (var (name, w, h) in new[] { ("a15", 2340, 1080), ("2048x1536", 2048, 1536) })
            foreach (var pressed in new string[] { null, "close", "x" })
            {
                float dw = w / (h / 384f);
                var art = new UpdateArt(dw, 384);
                var f = art.Layout("1.0.0", "1.0.1");
                var svg = Pieces.Compose(art.Pieces("1.0.0", "1.0.1", new UpdateUi { Pressed = pressed, GlintMs = 900 }, f), dw, 384);
                var file = Path.Combine(dir, $"update-{name}{(pressed != null ? "-" + pressed : "")}.png");
                Png.Write(file, w, h, Draw(svg, w, h));
                Console.WriteLine(file);
                if (pressed == null && (art.HitTest(f, f["x"].X + 20, f["x"].Y + 20) != "x" || art.HitTest(f, f["btn-ring"].X + 30, f["btn-ring"].Y + 20) != "close" || art.HitTest(f, f["text"].X + 10, f["text"].Y + 10) != null))
                { Console.WriteLine("  FAIL the buttons' hit areas"); return 1; }
            }
        return 0;
    }

    static (List<ScreenPiece>, Frame?) Splash()
    {
        // settled: 7 s in, the app not ready yet (the bar at 90 %)
        var ticker = new Ticker(0);
        var m = new SplashModel(ticker);
        for (double t = 16; t <= 7000; t += 16) ticker.Tick(t);
        return (new SplashArt(W, H).Pieces(m), null);
    }

    // ---- drawing and comparing ---------------------------------------------------------------------------------------
    static readonly Dictionary<string, (int, int, float[])> Images = new Dictionary<string, (int, int, float[])>();
    public static (int, int, float[]) LoadImage(string href)
    {
        if (Images.TryGetValue(href, out var c)) return c;
        var f = Res(href + ".png");
        if (!File.Exists(f) && File.Exists(Res(href + ".jpg")))
        {
            // (a JPEG, as the sign-in screens' house: made a PNG once with Pillow, the reference rasteriser reads PNGs)
            f = Path.Combine(Path.GetTempPath(), "auth-test-" + href.Replace('/', '_') + ".png");
            if (!File.Exists(f))
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("python3", $"-c \"from PIL import Image; Image.open('{Res(href + ".jpg")}').convert('RGBA').save('{f}')\"") { UseShellExecute = false })!.WaitForExit();
        }
        if (!File.Exists(f)) return (0, 0, null);
        var (w, h, rgba) = Png.Read(f);
        var px = new float[w * h * 4];
        for (int i = 0; i < px.Length; i++) px[i] = rgba[i] / 255f;
        return Images[href] = (w, h, px);
    }

    public static byte[] Draw(string svg, int w, int h)
    {
        ReferenceRaster.LoadImage = LoadImage;
        var scene = SvgScene.Compile(SvgMarkup.Parse(svg), w, h, Affine.Identity, href => { var i = LoadImage(href); return i.Item3 == null ? ((int, int)?)null : (i.Item1, i.Item2); });
        return ReferenceRaster.Resolve(ReferenceRaster.Render(scene, w, h, 2), 2, w, h);
    }

    /// <summary>Draws `svg` at the screenshot's size, writes it and a picture of the pixels that differ visibly
    /// (outside `maskDp`), returns their share.</summary>
    public static (double pct, int n) Compare(string svg, string appPng, string outPng, string diffPng, Frame? maskDp, Frame? onlyDp = null)
    {
        var (w, h, reference) = Png.Read(appPng);
        var ours = Draw(svg, w, h);
        Png.Write(outPng, w, h, ours);
        return Diff(reference, ours, w, h, diffPng, maskDp, onlyDp);
    }

    public static (double pct, int n) Diff(byte[] reference, byte[] ours, int w, int h, string diffPng, Frame? maskDp, Frame? onlyDp = null)
    {
        double k = w / 832.0;
        int visible = 0, counted = 0;
        var diff = new byte[w * h * 4];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int i = (y * w + x) * 4;
                bool skip = (maskDp.HasValue && maskDp.Value.Contains((float)(x / k), (float)(y / k))) || (onlyDp.HasValue && !onlyDp.Value.Contains((float)(x / k), (float)(y / k)));
                int d = Math.Max(Math.Abs(reference[i] - ours[i]), Math.Max(Math.Abs(reference[i + 1] - ours[i + 1]), Math.Abs(reference[i + 2] - ours[i + 2])));
                bool bad = !skip && d > 24;
                if (!skip) { counted++; if (bad) visible++; }
                byte g = (byte)(reference[i] * 0.3 + (skip ? 60 : 150));
                diff[i] = bad ? (byte)255 : g; diff[i + 1] = bad ? (byte)0 : g; diff[i + 2] = bad ? (byte)60 : g; diff[i + 3] = 255;
            }
        Png.Write(diffPng, w, h, diff);
        return (100.0 * visible / Math.Max(1, counted), visible);
    }
}
