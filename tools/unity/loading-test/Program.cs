// Squish Time's loading beat and sky, from the Unity code, against the app:
//
//   node tools/unity/loading-test/capture.mjs <dir>
//   dotnet run -c Release --project tools/unity/loading-test -- shots <dir>
//       each of capture.mjs's shots (LoadingScreen.js on the virtual clock, SkyBackground.js) drawn from
//       Games/Squish/SquishLoading.cs / SquishSky.cs at the same moment with the reference rasteriser
//       (tools/unity/vector-test) and compared with Chrome's screenshot: the share of pixels that differ visibly (any
//       channel > 24).
//   dotnet run -c Release --project tools/unity/loading-test -- frames <dir> [fps] [key]
//       the beat as Unity plays it, frame by frame (prep: the card comes at 900 ms; then the screen it fades to, the
//       sky): <dir>/frame-NNNN.png, for a video.
//   dotnet run -c Release --project tools/unity/loading-test -- screens <dir>
//       the start-up and Shop loading screens (Ui/Screens/LoadingScreens.cs) at a few moments, on the A15's screen
//       (2340 x 1080) and a 4:3 tablet's: <dir>/launch-*.png, shop-*.png
//   dotnet run -c Release --project tools/unity/loading-test -- video <launch|launch-progress|shop|shop-progress|shop-leave> <dir> [ms] [fps]
//       one of them frame by frame at half the A15's size (1170 x 540): <dir>/frame-NNNN.png, for a video
//   dotnet run -c Release --project tools/unity/loading-test -- alloc
//       the Shop's loading screen's garbage a frame, after its first frames (should be 0)
//   dotnet run -c Release --project tools/unity/loading-test -- bones <dir>
//       the stand-in a game opens under (Games/Shared/ScreenBones.cs on Kit.PageBg / WoodBg, as Menu/MenuScreen.cs shows
//       it) against the app's ScreenBones.js (<dir>/bones-hub-page.png, bones-hub-wood.png); also writes the two
//       backgrounds (<dir>/pagebg.svg, woodbg.svg) for maps-test's `bonesframes`.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using SquishSquad.Games.Squish;
using SquishSquad.Screens;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

static class Program
{
    static string Root => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../../"));
    static string Res(string p) => Path.Combine(Root, "unity/Assets/Resources", p);
    const float W = 832, H = 384;

    static int Main(string[] args)
    {
        var opts = new JsonSerializerOptions { IncludeFields = true };
        UiFont.ReadJson = n => File.ReadAllText(Res("Fonts/" + n + ".json"));
        UiFont.ParseJson = j => JsonSerializer.Deserialize<UiFontData>(j, opts);
        Roster.ReadText = n => File.Exists(Res(n + ".json")) ? File.ReadAllText(Res(n + ".json")) : null;
        string mode = args.Length > 0 ? args[0] : "shots";
        if (mode == "bones") return BonesShots(args[1]);
        if (mode == "screens") return LoadingScreenShots(args[1]);
        if (mode == "svg") { int sw = int.Parse(args[3]), sh = int.Parse(args[4]); Png.Write(args[2], sw, sh, Draw(File.ReadAllText(args[1]), sw, sh)); return 0; }
        if (mode == "launch-stills")
        {
            // the start-up screen at given moments (ms), on the A15's screen
            Directory.CreateDirectory(args[1]);
            const int pw = 2340, ph = 1080;
            float lh = 384, lw = lh * pw / ph;
            var l = new LaunchLoading(lw, lh, 0);
            foreach (var a in args.Skip(2)) { double t = double.Parse(a); Png.Write(Path.Combine(args[1], $"launch-{t:0000}.png"), pw, ph, Draw(Pieces.Compose(l.Pieces(t), lw, lh), pw, ph)); }
            return 0;
        }
        if (mode == "alloc")
        {
            // the Shop's loading screen's garbage a frame (OPTIMIZATION.md: nothing new each frame), after its warm-up
            var shop = new ShopLoading(832, 384, 0);
            for (int f = 0; f < 1200; f++) { shop.Progress(Math.Min(1, f / 40.0), f * 16.7); shop.Pieces(f * 16.7); }   // (20 s: every tip made once)
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int f = 1200; f < 1500; f++) { shop.Progress(1, f * 16.7); shop.Pieces(f * 16.7); }
            Console.WriteLine($"shop loading: {(GC.GetAllocatedBytesForCurrentThread() - before) / 300.0:0} bytes a frame over 300 frames");
            // ... and leaving it (its first 20 s: every tip and the CLOSED sign made; then 300 frames)
            var leave = new ShopLoading(832, 384, 0, leaving: true);
            for (int f = 0; f < 1200; f++) leave.Pieces(f * 16.7);
            before = GC.GetAllocatedBytesForCurrentThread();
            for (int f = 1200; f < 1500; f++) { leave.Pieces(f * 16.7); leave.Covered(f * 16.7); ((IExitCover)leave).Over(f * 16.7); }
            Console.WriteLine($"shop leaving: {(GC.GetAllocatedBytesForCurrentThread() - before) / 300.0:0} bytes a frame over 300 frames");
            var start = new LaunchLoading(832, 384, 0);
            for (int f = 0; f < 1200; f++) { start.Progress(Math.Min(1, f / 60.0), f * 16.7); start.Pieces(f * 16.7); }
            before = GC.GetAllocatedBytesForCurrentThread();
            for (int f = 1200; f < 1500; f++) { start.Progress(1, f * 16.7); start.Pieces(f * 16.7); }
            Console.WriteLine($"start-up: {(GC.GetAllocatedBytesForCurrentThread() - before) / 300.0:0} bytes a frame over 300 frames");
            return 0;
        }
        if (mode == "video") return LoadingScreenFrames(args[1], args[2], args.Length > 3 ? double.Parse(args[3]) : 7000, args.Length > 4 ? int.Parse(args[4]) : 25);
        if (mode == "frames") return Frames(args[1], args.Length > 2 ? int.Parse(args[2]) : 30, args.Length > 3 ? args[3] : "mittens");
        return Shots(args.Length > 1 ? args[1] : "loading-shots");
    }

    // the beat at `ms` after it came up (prep: the card in at `cardAt`)
    static string Beat(string key, bool quick, double cardAt, double ms, out float opacity)
    {
        var b = new SquishLoading(key, W, H, quick, 0);
        // (ticked in frames as the app's: the card's arrival is seen on the next one)
        for (double t = 0; ; t = Math.Min(ms, t + 16))
        {
            if (!quick && t >= cardAt) b.ModelReady();
            b.Tick(t);
            if (t >= ms) break;
        }
        opacity = b.Opacity;
        return Pieces.Compose(b.Pieces(), W, H);
    }

    static int Shots(string dir)
    {
        var shots = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "shots.json"))).RootElement.EnumerateArray().ToList();
        double sum = 0; int n = 0;
        foreach (var s in shots)
        {
            string name = s.GetProperty("file").GetString().Replace(".png", "");
            // (the page's beat starts two frames after its mount, and fades over the black box it's mounted in)
            string svg = s.GetProperty("sky").GetBoolean()
                ? SquishSky.Svg(W, H)
                : OverBlack(Beat(s.GetProperty("key").GetString(), s.GetProperty("quick").GetBoolean(), s.GetProperty("cardAt").GetDouble(), Math.Max(0, s.GetProperty("ms").GetDouble() - 32), out _));
            var (pct, _) = Compare(svg, Path.Combine(dir, name + ".png"), Path.Combine(dir, name + ".unity.png"), Path.Combine(dir, name + ".diff.png"));
            Console.WriteLine($"{name,-24} {pct,6:0.00} % of pixels differ visibly");
            sum += pct; n++;
        }
        Console.WriteLine($"mean {sum / Math.Max(1, n):0.00} % over {n} shots");
        return 0;
    }

    static int LoadingScreenShots(string dir)
    {
        Directory.CreateDirectory(dir);
        foreach (var (name, pw, ph) in new[] { ("a15", 2340, 1080), ("tablet", 2048, 1536) })
        {
            float h = 384, w = h * pw / ph;
            foreach (var ms in new[] { 0.0, 1200, 3150 })
            {
                var launch = new LaunchLoading(w, h, 0);
                Png.Write(Path.Combine(dir, $"launch-{name}-{ms:0}.png"), pw, ph, Draw(Pieces.Compose(launch.Pieces(ms), w, h), pw, ph));
                var shop = new ShopLoading(w, h, 0);
                Png.Write(Path.Combine(dir, $"shop-{name}-{ms:0}.png"), pw, ph, Draw(Pieces.Compose(shop.Pieces(ms), w, h), pw, ph));
                Console.WriteLine($"{name} {ms} ms");
            }
        }
        return 0;
    }

    static int LoadingScreenFrames(string which, string dir, double ms, int fps)
    {
        Directory.CreateDirectory(dir);
        File.Delete(Path.Combine(dir, "progress.txt"));
        const int pw = 1170, ph = 540;
        float h = 384, w = h * pw / ph;
        var launch = new LaunchLoading(w, h, 0) { FadeInPieces = which != "launch-progress" };
        double shown = 0;
        bool under = false;
        // (the sounds the screens play, for the video's soundtrack: sounds.txt, each one's time, name, rate)
        var sounds = new List<string>();
        double now = 0;
        SquishSquad.Audio.Snd.PlayFn = (name, delay, rate, vol) => sounds.Add($"{now + delay:0} {name} {(rate ?? 1):0.000}");
        // (its fade is the video maker's: the picture drawn whole, then laid over the Shop at progress.txt's 4th column)
        var shop = new ShopLoading(w, h, 0, leaving: which == "shop-leave") { FadeInPieces = which != "shop-progress" && which != "shop-leave" };
        // shop-progress: as over the Shop (ScreenViewHost): told how much of the Shop is drawn, a made-up load of 46
        // pictures drawn unevenly over ~1.8 s; the video ends once the cover has faded out
        var rnd = new Random(7);
        var doneAt = new List<double>();
        for (double at = 120; doneAt.Count < 46; at += 10 + rnd.NextDouble() * 60) doneAt.Add(at);
        int n = (int)(ms / 1000 * fps);
        for (int i = 0; i < n; i++)
        {
            double t = i * 1000.0 / fps;
            now = t;
            if (which == "launch-progress")
            {
                // as App/SplashView drives it: sign-in known at 300 ms, the profile here at 1800 ms (made-up, typical)
                double cap = t < 300 ? 0.2 : t < 1800 ? 0.9 : 1;   // (t: the frame's time)
                shown = Math.Max(shown, Math.Min(cap, t / 2200));
                if (cap >= 1) shown = 1;
                launch.Progress(shown, t);
                // (as App/SplashView: ready to go, the next screen goes up under it and it fades away over it 80 ms on)
                if (launch.ReadyToGo(t)) { launch.LeaveAt(t + 80); under = true; }
                File.AppendAllText(Path.Combine(dir, "progress.txt"), $"{i} {shown:0.000} {launch.In(t)} {launch.Shown(t):0.000} {(under ? 1 : 0)}\n");
                if (launch.Over(t)) { n = i; break; }
            }
            if (which == "shop-leave")
            {
                // (leaving: progress.txt's columns: frame, the cover's opacity, whether the Shop is still under it)
                File.AppendAllText(Path.Combine(dir, "progress.txt"), $"{i} {shop.LeaveShown(t):0.000} {(shop.Covered(t) ? 0 : 1)}\n");
                if (((IExitCover)shop).Over(t)) { n = i; break; }
            }
            if (which == "shop-progress")
            {
                double done = doneAt.Count(a => a <= t) / (double)doneAt.Count;
                shop.Progress(done, t);
                File.AppendAllText(Path.Combine(dir, "progress.txt"), $"{i} {done:0.000} {shop.ChestsIn(t)} {shop.Shown(t):0.000}\n");
                if (shop.Over(t)) { n = i; break; }
            }
            var pieces = which.StartsWith("launch") ? launch.Pieces(t) : shop.Pieces(t);
            Png.Write(Path.Combine(dir, $"frame-{i:0000}.png"), pw, ph, Draw(Pieces.Compose(pieces, w, h), pw, ph));
        }
        File.WriteAllLines(Path.Combine(dir, "sounds.txt"), sounds);
        SquishSquad.Audio.Snd.PlayFn = null;
        Console.WriteLine($"{which}: {n} frames" + (which == "shop-progress" ? $" (the load ends at {doneAt[^1]:0} ms)" : ""));
        return 0;
    }

    static int BonesShots(string dir)
    {
        var tk = new SquishSquad.Anim.Ticker(0);
        SquishSquad.Anim.Ticker.Default = tk;
        SquishSquad.Games.Shared.Bones.Mount();
        foreach (var bg in new[] { "page", "wood" })
        {
            string bgSvg = bg == "wood" ? Kit.WoodBg(W, H) : Kit.PageBg(W, H);
            File.WriteAllText(Path.Combine(dir, bg + "bg.svg"), bgSvg);
            var b = new SquishSquad.Games.Shared.ScreenBones("hub", bgSvg, W, H);
            var pieces = b.Pieces(0).ConvertAll(p => new ScreenPiece { Id = p.Id, Svg = p.Svg, W = p.W, H = p.H, Margin = 0, Opacity = p.Opacity, Transform = p.Transform });
            var app = Path.Combine(dir, $"bones-hub-{bg}.png");
            if (!File.Exists(app)) { Console.WriteLine($"no {app}"); continue; }
            var (pct, _) = Compare(Pieces.Compose(pieces, W, H), app, Path.Combine(dir, $"bones-hub-{bg}.unity.png"), Path.Combine(dir, $"bones-hub-{bg}.diff.png"));
            Console.WriteLine($"stand-in on the {bg}: {pct:0.00} % of pixels differ visibly");
        }
        return 0;
    }

    static int Frames(string dir, int fps, string key)
    {
        Directory.CreateDirectory(dir);
        const float k = 1.25f;   // (frames at 1040 x 480 px: small enough to draw quickly)
        int w = (int)(W * k), h = (int)(H * k), f = 0;
        string sky = SquishSky.Svg(W, H);
        double step = 1000.0 / fps;
        // the "prep" beat (the card arriving at 900 ms), then 0.8 s of the sky it fades to
        for (double ms = 0; ; ms += step)
        {
            var beat = Beat(key, false, 900, ms, out float op);
            string frame = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{W}\" height=\"{H}\" viewBox=\"0 0 {W} {H}\">"
                + Inner(sky) + (op > 0 ? $"<g opacity=\"{op:0.###}\">{Inner(beat)}</g>" : "") + "</svg>";
            Png.Write(Path.Combine(dir, $"frame-{f++:0000}.png"), w, h, Draw(frame, w, h));
            if (op <= 0 && ms > 2600) break;
        }
        Console.WriteLine($"{f} frames at {fps} fps in {dir}");
        return 0;
    }

    static string OverBlack(string svg) => $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{W}\" height=\"{H}\" viewBox=\"0 0 {W} {H}\"><rect width=\"{W}\" height=\"{H}\" fill=\"#000\"/>{Inner(svg)}</svg>";

    // an SVG's content without its root element (for nesting), ids prefixed
    static int _pre;
    static string Inner(string svg)
    {
        int a = svg.IndexOf('>') + 1, b = svg.LastIndexOf("</svg>");
        var p = "n" + (_pre++) + "-";
        return svg.Substring(a, b - a).Replace("id=\"", "id=\"" + p).Replace("href=\"#", "href=\"#" + p).Replace("url(#", "url(#" + p);
    }

    // ---- drawing and comparing ---------------------------------------------------------------------------------------
    static readonly Dictionary<string, (int, int, float[])> Images = new Dictionary<string, (int, int, float[])>();
    static (int, int, float[]) LoadImage(string href)
    {
        if (Images.TryGetValue(href, out var c)) return c;
        var f = Res(href + ".png");
        if (!File.Exists(f) && File.Exists(Res(href + ".jpg")))
        {
            f = Path.Combine(Path.GetTempPath(), "loading-test-" + href.Replace('/', '_') + ".png");
            if (!File.Exists(f))
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("python3", $"-c \"from PIL import Image; Image.open('{Res(href + ".jpg")}').convert('RGBA').save('{f}')\"") { UseShellExecute = false })!.WaitForExit();
        }
        if (!File.Exists(f)) return (0, 0, null);
        var (w, h, rgba) = Png.Read(f);
        var px = new float[w * h * 4];
        for (int i = 0; i < px.Length; i++) px[i] = rgba[i] / 255f;
        return Images[href] = (w, h, px);
    }

    static byte[] Draw(string svg, int w, int h)
    {
        ReferenceRaster.LoadImage = LoadImage;
        var scene = SvgScene.Compile(SvgMarkup.Parse(svg), w, h, Affine.Identity, href => { var i = LoadImage(href); return i.Item3 == null ? ((int, int)?)null : (i.Item1, i.Item2); });
        return ReferenceRaster.Resolve(ReferenceRaster.Render(scene, w, h, 2), 2, w, h);
    }

    static (double pct, int n) Compare(string svg, string appPng, string outPng, string diffPng)
    {
        var (w, h, reference) = Png.Read(appPng);
        var ours = Draw(svg, w, h);
        Png.Write(outPng, w, h, ours);
        int visible = 0;
        var diff = new byte[w * h * 4];
        for (int i = 0; i < w * h * 4; i += 4)
        {
            int d = Math.Max(Math.Abs(reference[i] - ours[i]), Math.Max(Math.Abs(reference[i + 1] - ours[i + 1]), Math.Abs(reference[i + 2] - ours[i + 2])));
            bool bad = d > 24;
            if (bad) visible++;
            byte g = (byte)(reference[i] * 0.3 + 150);
            diff[i] = bad ? (byte)255 : g; diff[i + 1] = bad ? (byte)0 : g; diff[i + 2] = bad ? (byte)60 : g; diff[i + 3] = 255;
        }
        Png.Write(diffPng, w, h, diff);
        return (100.0 * visible / (w * h), visible);
    }
}
