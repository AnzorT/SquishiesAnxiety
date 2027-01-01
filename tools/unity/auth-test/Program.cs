// The Unity port's start-up flow, checked two ways:
//
//   dotnet run -c Release --project tools/unity/auth-test -- shots <dir>
//       <dir> from capture.mjs (the app's splash, log in / register states and verify screen): each state rebuilt from
//       the Unity code (Ui/Screens: the same model values, laid out by Yoga, drawn as SVG), drawn with the reference
//       rasteriser and compared with the app's screenshot; the share of pixels that differ visibly (any channel > 24),
//       outside Mittens' box (a live rig in both, not frozen at the same frame).
//   dotnet run -c Release --project tools/unity/auth-test -- menu <dir>
//       <dir> from menu.mjs: the menu's coin / gem pills and the crest's number / XP ring for several profiles, drawn
//       from Menu/HudArt.cs over the app's menu with those parts hidden, against the app's menu with them.
//   dotnet run --project tools/unity/auth-test -- emu
//       the screens' sign-in logic (AuthModel, VerifyModel) and the profile -> HUD values against the Firebase Local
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
        if (mode == "forgot") return ForgotShots(args.Length > 1 ? args[1] : "auth-shots");
        if (mode == "menu") return MenuShots.Run(args[1]);
        if (mode == "intro") return IntroShots.Run(args[1]);
        if (mode == "leap") return IntroShots.Leap(args[1]);
        if (mode == "toprow") return TopRow.Run(args[1]);
        if (mode == "tapcap") return IntroShots.TapCap(args[1], args.Skip(2).ToArray());
        if (mode == "rainframes") return IntroShots.RainFrames(args[1], args[2], args.Length > 3 ? int.Parse(args[3]) : 30, args.Length > 4 ? double.Parse(args[4], System.Globalization.CultureInfo.InvariantCulture) : 3000);
        if (mode == "rain") return IntroShots.Rain(args[1], args.Length > 2 ? double.Parse(args[2], System.Globalization.CultureInfo.InvariantCulture) : 1234);
        return Shots(args.Length > 1 ? args[1] : "auth-shots", args.Skip(2).ToArray());
    }

    // ---- the start-up screens ----------------------------------------------------------------------------------------
    const float W = 832, H = 384;

    static int Shots(string dir, string[] only)
    {
        var states = new (string name, Func<(List<ScreenPiece> pieces, Frame? mask)> build)[]
        {
            ("login", () => Auth(m => { })),
            ("login-error", () => Auth(m => m.Error = "Enter your email and password.")),
            ("login-filled", () => Auth(m => { m.Error = "Enter your email and password."; m.Email = "mia.squish@example.com"; m.Password = "secret12"; })),
            ("login-shown", () => Auth(m => { m.Error = "Enter your email and password."; m.Email = "mia.squish@example.com"; m.Password = "secret12"; m.ShowPass = true; })),
            ("register", () => Auth(m => { Typed(m); m.Register = true; })),
            ("register-blocked", () => Auth(m => { m.Register = true; m.Blocked = true; })),
            ("register-error", () => Auth(m => { Typed(m); m.Register = true; m.Nickname = "Captain"; m.Error = "Enter your age."; })),   // (capture.mjs typed it before the age)
            ("verify", Verify),
        };
        Console.WriteLine($"Yoga rounding: {(FlexNode.PointScale > 0 ? FlexNode.PointScale + " px per dp" : "off")}");
        int worst = 0;
        foreach (var (name, build) in states)
        {
            if (only.Length > 0 && !only.Contains(name)) continue;
            var app = Path.Combine(dir, name + ".png");
            if (!File.Exists(app)) { Console.WriteLine($"{name}: no {app} (run capture.mjs)"); continue; }
            var (pieces, mask) = build();
            var svg = Pieces.Compose(pieces, W, H);
            File.WriteAllText(Path.Combine(dir, name + ".unity.svg"), svg);
            var (pct, _) = Compare(svg, app, Path.Combine(dir, name + ".unity.png"), Path.Combine(dir, name + ".diff.png"), mask);
            Console.WriteLine($"{name,-18} {pct,6:0.00} % of pixels differ visibly{(mask.HasValue ? " (outside Mittens' box)" : "")}");
            worst = Math.Max(worst, (int)Math.Ceiling(pct));
        }
        return 0;
    }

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

    // "Forgot password?" (2026-12-28): the log in screen with its link, the panel asking the email, an error, the link sent, and
    // sent again: no app picture to compare with (the React Native app has no such screen), to look at; and that everything
    // stays inside the screen and every button is hit
    static int ForgotShots(string dir)
    {
        Directory.CreateDirectory(dir);
        int bad = 0;
        const string Long = "maximiliana.the.squishiest@longmailaddress.com";
        foreach (var (size, w, h) in new[] { ("a15", 2340, 1080), ("2048x1536", 2048, 1536), ("small", 1280, 720) })
            foreach (var (name, set, hits) in new (string, Action<AuthModel>, string[])[]
            {
                ("login", m => { }, new[] { "forgot", "keep", "submit" }),
                ("login-error", m => { m.Email = "mia@example.com"; m.Error = "Incorrect email or password."; }, new[] { "forgot", "keep", "submit" }),
                ("ask", m => { m.Email = "mia@example.com"; m.OpenForgot(); }, new[] { "email", "submit", "back" }),
                ("ask-error", m => { m.OpenForgot(); m.Error = "No account found with that email."; }, new[] { "email", "submit", "back" }),
                ("ask-busy", m => { m.Email = "mia@example.com"; m.OpenForgot(); m.Submitting = true; }, new string[0]),
                ("sent", m => { m.OpenForgot(); m.LinkSent = true; m.SentTo = "mia@example.com"; }, new[] { "submit", "again", "other" }),
                ("sent-again", m => { m.OpenForgot(); m.LinkSent = m.SentAgain = true; m.SentTo = Long; }, new[] { "submit", "again", "other" }),
            })
            {
                float dw = w / (h / 384f);
                var m = new AuthModel(); set(m);
                var ui = new AuthUi { CaretOn = false, GlintMs = 900 };
                var art = new AuthArt(dw, 384);
                var f = art.Layout(m, out _);
                var file = Path.Combine(dir, $"forgot-{size}-{name}.png");
                Png.Write(file, w, h, Draw(Pieces.Compose(art.Pieces(m, ui, f), dw, 384), w, h));
                var c = f["card"];
                bool ok = c.Y >= f["header"].Y + f["header"].H - 1 && c.Y + c.H <= 384;
                foreach (var id in hits)
                {
                    var r = f[id == "submit" ? "submit-ring" : id == "email" ? "f-email-input" : id];
                    if (art.HitTest(f, ui, r.X + r.W / 2, r.Y + r.H / 2) != id) { ok = false; Console.WriteLine($"  {size} {name}: a tap on {id} misses"); }
                }
                foreach (var kv in f) if (kv.Key != "root" && (kv.Value.X < -0.5 || kv.Value.X + kv.Value.W > dw + 0.5)) { ok = false; Console.WriteLine($"  {size} {name}: {kv.Key} leaves the screen"); }
                if (!ok) bad++;
                Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {file} (panel {c.Y:0.0} to {c.Y + c.H:0.0} of 384)");
            }
        return bad == 0 ? 0 : 1;
    }

    // what capture.mjs typed before it went to Register (the form keeps it)
    static void Typed(AuthModel m) { m.Email = "mia.squish@example.com"; m.Password = "secret12"; m.ShowPass = true; }

    static (List<ScreenPiece>, Frame?) Auth(Action<AuthModel> set)
    {
        var m = new AuthModel();
        set(m);
        var ui = new AuthUi { PillX = m.Register ? 1 : 0, KeepShow = m.Register ? 0 : 1, CaretOn = false };   // (settled: the switch and Keep me signed in, AuthView's animations done)
        // Chrome paints a ScrollView's content (a composited scroller) about a device pixel lower than its layout box
        // says; SCROLL_SNAP_PX shifts the card column the same way to see what's left once that's accounted for
        if (Environment.GetEnvironmentVariable("SCROLL_SNAP_PX") is string snap) ui.ScrollY = -float.Parse(snap, System.Globalization.CultureInfo.InvariantCulture) / 2.8125f;
        var art = new AuthArt(W, H);
        var f = art.Layout(m, out _);
        var mf = f["mittens"];
        return (art.Pieces(m, ui, f), mf.Inset(30));
    }

    static (List<ScreenPiece>, Frame?) Verify()
    {
        var m = new VerifyModel { Email = "new.player@example.com" };
        var art = new VerifyArt(W, H);
        var f = art.Layout(m);
        return (art.Pieces(m, new VerifyUi(), f), f["mittens"].Inset(30));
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
