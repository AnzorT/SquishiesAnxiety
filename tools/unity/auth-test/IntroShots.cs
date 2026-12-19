// The game intro's box (Menu/IntroArt.cs) over the intro's night picture (Resources/Intro/sunny/night.jpg), against the
// app's frame from capture-intro.mjs (the box landed and still, the ring, caption and Skip hidden).
//   dotnet run -c Release --project tools/unity/auth-test -- intro <dir>
//   dotnet run -c Release --project tools/unity/auth-test -- rain <dir> [ms]
//       the same on a rainy and a snowy day (capture-intro.mjs with WEATHER=rainy / snowy) with the rain or snow over it
//       (Menu/IntroRain.cs, its layers at `ms` into their loops: capture-intro.mjs's RAIN_MS)
//   dotnet run -c Release --project tools/unity/auth-test -- rainframes <dir> <rainy|snowy> [fps] [ms]
//       that night with its rain or snow falling, frame by frame (<dir>/frame-NNNN.png at 1040 x 480 px), for a video
//   dotnet run -c Release --project tools/unity/auth-test -- leap <dir>
//       the creature's way out of the box (IntroArt.Leap, 2026-12-08) as frames over the night: the box where it stands
//       (IntroArt.SY / D) with its flaps as MenuView.Intro draws them, and the menu's still of Mittens (Menu/hud/creature,
//       in place of the live rig, at the menu's creature rect) moved and sized about his feet, behind the box's front
//       while he's inside it. <dir>/leap-<ms>.png, 600 x 480 px of the scene round the box (needs Pillow for the JPEG)
using System;
using System.IO;
using SquishSquad.Menu;
using SquishSquad.Ui;

static class IntroShots
{
    public static int Run(string dir) => Shot(dir, "sunny", -1);

    // ---- the leap out of the box ----------------------------------------------------------------------------------------
    public static int Leap(string dir)
    {
        Directory.CreateDirectory(dir);
        string F(double v) => UiSvg.F(v);
        // the reference screen (2340 x 1080 layout px) and the scene on it: xMidYMax slice of 1000 x 460
        const double LW = 2340, LH = 1080, k = LH / 460, ox = (LW - 1000 * k) / 2;
        double U(double px) => (px - ox) / k; double V(double py) => py / k;
        // the night picture (intro.json canvas: 2630 x 1174 device px, the frame at 145, 47)
        var png = Path.Combine(dir, "night-sunny.png");
        if (!File.Exists(png)) System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("python", $"-c \"from PIL import Image; Image.open('{Program.Res("Intro/sunny/night.jpg.bytes").Replace('\\', '/')}').convert('RGBA').save('{png.Replace('\\', '/')}')\"") { UseShellExecute = false })!.WaitForExit();
        var (pw, ph, _) = Program.LoadImage(png.Substring(0, png.Length - 4));
        string night = $"<image href=\"{png.Substring(0, png.Length - 4)}\" x=\"{F(U(-145))}\" y=\"{F(V(-47))}\" width=\"{F(pw / k)}\" height=\"{F(ph / k)}\"/>";
        // the menu's creature: its still's rect and the hit square (MenuView: feet at 96 % of the hit's height)
        double[] rect = { 1027, 564, 348, 445 }, hit = { 932.39, 534.59, 475.18, 475.18 };
        double feetX = U(hit[0] + hit[2] / 2), feetY = V(hit[1] + hit[3] * 0.96);
        string still = $"<image href=\"Menu/hud/creature\" x=\"{F(U(rect[0]))}\" y=\"{F(V(rect[1]))}\" width=\"{F(rect[2] / k)}\" height=\"{F(rect[3] / k)}\"/>";
        // the box where it stands (MenuView.DrawBox): translate(BX, SY) scale(D) translate(-BX, -BY)
        string Box(string art) => $"<g transform=\"translate({F(IntroArt.BX)} {F(IntroArt.SY)}) scale({F(IntroArt.D)}) translate({F(-IntroArt.BX)} {F(-IntroArt.BY)})\">{art}</g>";
        string shadow = $"<ellipse cx=\"{F(IntroArt.BX)}\" cy=\"{F(IntroArt.SY + 1)}\" rx=\"{F(IntroArt.BW * 0.6 * IntroArt.D)}\" ry=\"{F(9 * IntroArt.D)}\" fill=\"#0c0820\" opacity=\"0.42\"/>";
        static double BackOut(double t) { const double c = 1.9; return 1 + (c + 1) * Math.Pow(t - 1, 3) + c * Math.Pow(t - 1, 2); }
        const double X0 = 200, Y0 = 40, VW = 600, VH = 480;   // the scene round the box, 1 px a unit
        foreach (var u in new double[] { -1, 300, 420, 560, 680, 760, 840, 920, 1000, 1100, 1190, 2500 })
        {
            double flaps = u < 0 ? 0 : BackOut(Math.Max(0, Math.Min(1, (u - 300) / 420)));
            string back = Box(IntroArt.BoxBack(flaps)), front = Box(IntroArt.BoxFront()), me = "";
            bool inBox = true;
            if (u >= IntroArt.RiseAt)
            {
                var (dy, s, ib) = IntroArt.Leap(u, feetY);
                inBox = ib;
                me = $"<g transform=\"translate(0 {F(dy)}) translate({F(feetX)} {F(feetY)}) scale({F(s)}) translate({F(-feetX)} {F(-feetY)})\">{still}</g>";
            }
            string svg = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(VW)}\" height=\"{F(VH)}\" viewBox=\"{F(X0)} {F(Y0)} {F(VW)} {F(VH)}\">{night}{shadow}"
                + (inBox ? back + me + front : back + front + me) + "</svg>";
            string name = u < 0 ? "leap-box" : $"leap-{u:0000}";
            Png.Write(Path.Combine(dir, name + ".png"), (int)VW, (int)VH, Program.Draw(svg, (int)VW, (int)VH));
            Console.WriteLine($"{name}: " + (u < IntroArt.RiseAt ? "the box, shut" : $"{(inBox ? "in the box" : "out")}"));
        }
        // the morning (after the dawn): the box in its own colours over the morning picture, him in front
        var mpng = Path.Combine(dir, "morning-sunny.png");
        if (!File.Exists(mpng)) System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("python", $"-c \"from PIL import Image; Image.open('{Program.Res("Intro/sunny/morning.jpg.bytes").Replace('\\', '/')}').convert('RGBA').save('{mpng.Replace('\\', '/')}')\"") { UseShellExecute = false })!.WaitForExit();
        string morning = $"<image href=\"{mpng.Substring(0, mpng.Length - 4)}\" x=\"{F(U(-145))}\" y=\"{F(V(-47))}\" width=\"{F(pw / k)}\" height=\"{F(ph / k)}\"/>";
        string msvg = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(VW)}\" height=\"{F(VH)}\" viewBox=\"{F(X0)} {F(Y0)} {F(VW)} {F(VH)}\">{morning}{shadow}"
            + Box(IntroArt.BoxBack(1, night: false)) + Box(IntroArt.BoxFront(night: false)) + still + "</svg>";
        Png.Write(Path.Combine(dir, "leap-morning.png"), (int)VW, (int)VH, Program.Draw(msvg, (int)VW, (int)VH));
        Console.WriteLine("leap-morning: the box in its own colours");
        Console.WriteLine($"feet at {feetY:0.0}, the box's floor {IntroArt.Sy(IntroArt.BY - 6):0.0}, its edge {IntroArt.Sy(IntroArt.FTOP):0.0}, its bottom {IntroArt.SY}");
        return 0;
    }

    public static int Rain(string dir, double ms) { Shot(dir, "rainy", ms); Shot(dir, "snowy", ms); return 0; }

    public static int RainFrames(string dir, string weather, int fps, double ms)
    {
        Directory.CreateDirectory(dir);
        int f = 0;
        for (double t = 0; t < ms; t += 1000.0 / fps)
        {
            var svg = Scene(dir, weather, t);
            Png.Write(Path.Combine(dir, $"frame-{f++:0000}.png"), 1040, 480, Program.Draw(svg, 1040, 480));
        }
        Console.WriteLine($"{f} frames at {fps} fps in {dir}");
        return 0;
    }

    // the day's night picture, the box landed and still, its rain or snow at `rainMs` (none if < 0)
    static string Scene(string dir, string weather, double rainMs)
    {
        const float W = 832, H = 384, P = 2.8125f;
        // the night picture (a JPEG in the app: made a PNG with Pillow for the reference rasteriser)
        var png = Path.Combine(dir, $"night-{weather}.png");
        if (!File.Exists(png)) System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("python3", $"-c \"from PIL import Image; Image.open('{Program.Res($"Intro/{weather}/night.jpg.bytes")}').convert('RGBA').save('{png}')\"") { UseShellExecute = false })!.WaitForExit();
        var (pw, ph, _) = Program.LoadImage(png.Substring(0, png.Length - 4));
        // the canvas's frame at (145, 47) device px (intro.json canvas.frameAt)
        float s0 = Math.Max(W / 1000f, H / 460f), ox = (W - 1000 * s0) / 2, oy = H - 460 * s0;
        string F(double v) => UiSvg.F(v);
        var svg = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(W)}\" height=\"{F(H)}\" viewBox=\"0 0 {F(W)} {F(H)}\">"
            + $"<image href=\"{png.Substring(0, png.Length - 4)}\" x=\"{F(-145 / P)}\" y=\"{F(-47 / P)}\" width=\"{F(pw / P)}\" height=\"{F(ph / P)}\"/>"
            + $"<g transform=\"translate({F(ox)} {F(oy)}) scale({F(s0)})\">"
            + $"<ellipse cx=\"{F(IntroArt.BX)}\" cy=\"{F(IntroArt.BY + 1)}\" rx=\"{F(IntroArt.BW * 0.6)}\" ry=\"9\" fill=\"#0c0820\" opacity=\"0.42\"/>"
            + IntroArt.BoxBack(0) + IntroArt.BoxFront() + "</g>";
        // the rain or snow: on the frame, in front of the house
        int ri = 0;
        foreach (var l in IntroRain.Layers(W, H, weather))
        {
            var (x, y) = l.At(rainMs);
            int a = l.Svg.IndexOf('>') + 1, b = l.Svg.LastIndexOf("</svg>");
            svg += $"<g transform=\"translate({F(x)} {F(y)})\" id=\"rain{ri++}\">{l.Svg.Substring(a, b - a)}</g>";
        }
        svg += "</svg>";
        return svg;
    }

    // ---- the first caption with the player's creature's name (IntroArt.TapCaption, 2026-12-19) over the night ----------
    //   dotnet run -c Release --project tools/unity/auth-test -- tapcap <dir> [names...]: <dir>/tapcap-<name>.png at 2x,
    //   832 x 384 dp, the caption where MenuView puts it (the top's middle, the overlay's 393 units the screen's height)
    public static int TapCap(string dir, string[] names)
    {
        Directory.CreateDirectory(dir);
        const float W = 832, H = 384;
        string scene = Scene(dir, "sunny", -1);
        float k = H / 393f;
        foreach (var name in names.Length > 0 ? names : new[] { "Mittens", "Biscuit", "Pina" })
        {
            var cap = IntroArt.TapCaption(name, k);
            float x = (W - cap.W) / 2, y = (14 + IntroArt.CapH / 2) * k - cap.H / 2;
            string svg = scene.Substring(0, scene.LastIndexOf("</svg>", StringComparison.Ordinal))
                + $"<g transform=\"translate({UiSvg.F(x)} {UiSvg.F(y)})\">{cap.Markup.Replace("id=\"", "id=\"cap-").Replace("href=\"#", "href=\"#cap-").Replace("url(#", "url(#cap-")}</g></svg>";
            Png.Write(Path.Combine(dir, $"tapcap-{name}.png"), (int)(W * 2), (int)(H * 2), Program.Draw(svg.Replace($"width=\"{UiSvg.F(W)}\" height=\"{UiSvg.F(H)}\"", $"width=\"{UiSvg.F(W * 2)}\" height=\"{UiSvg.F(H * 2)}\""), (int)(W * 2), (int)(H * 2)));
            Console.WriteLine($"tapcap-{name}.png: \"Tap {name} to wake up the house!\"");
        }
        return 0;
    }

    static int Shot(string dir, string weather, double rainMs)
    {
        var svg = Scene(dir, weather, rainMs);
        const float W = 832, H = 384;
        float s0 = Math.Max(W / 1000f, H / 460f), ox = (W - 1000 * s0) / 2, oy = H - 460 * s0;
        string name = weather == "sunny" ? "box" : "box-" + weather;
        File.WriteAllText(Path.Combine(dir, name + ".unity.svg"), svg);
        var (pct, _) = Program.Compare(svg, Path.Combine(dir, name + ".png"), Path.Combine(dir, name + ".unity.png"), Path.Combine(dir, name + ".diff.png"), null);
        if (weather != "sunny")
        {
            Console.WriteLine($"intro {weather}: {pct:0.00} % of pixels differ visibly (the box, the house and the {(weather == "snowy" ? "snow" : "rain")})");
            return 0;
        }
        // and the box alone (its box in dp, a little room round it)
        var only = new SquishSquad.Ui.Screens.Frame(ox + (IntroArt.FX0 - 20) * s0, oy + (IntroArt.FTOP - 30) * s0, (IntroArt.BW + 40) * s0, (IntroArt.BH + 45) * s0);
        var (pb, _) = Program.Compare(svg, Path.Combine(dir, name + ".png"), Path.Combine(dir, name + ".unity.png"), Path.Combine(dir, "box-only.diff.png"), null, only);
        Console.WriteLine($"intro box: {pct:0.00} % of pixels differ visibly ({pb:0.00} % round the box)");
        return 0;
    }
}
