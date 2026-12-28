// dotnet run ... -- stills <dir> <game> [seconds]: a yard game played by a simple script of its own inputs (taps, pull-back
// drags, a finger slid sideways, its own buttons), its stage alone (no HUD, no frame) as SVG frames <dir>/s0000.svg...
// every 100 ms, 780 x 360 stage units drawn 2340 x 1080 px. The stills HOW TO PLAY's pictures are cut from
// (unity/Assets/Resources/Yard/howto, YardHowTo, 2026-12-22, the user: "use images from the games themselves").
using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Collections.Generic;
using SquishSquad.Games.Yard;
using SquishSquad.Ui;
using SquishSquad.Creatures.Js;

static partial class Program
{
    static int Stills(string dir, string game, double seconds)
    {
        UiFont.ReadJson = n => File.ReadAllText(Res("Fonts/" + n + ".json"));
        UiFont.ParseJson = j => JsonSerializer.Deserialize<UiFontData>(j, new JsonSerializerOptions { IncludeFields = true });
        SvgText.Install();
        Directory.CreateDirectory(dir);
        if (!YardJs.Open(game, "mittens")) return 1;
        double now = 0; int n = 0;
        void Step() { RigHost.Frame(1000.0 / 60); now += 1000.0 / 60; }
        for (int i = 0; i < 60; i++) Step();
        YardJs.Click("play");
        V Inst() => Rt.Get(Rt.Get(Rt.G("YardGames"), "_cur"), "inst");
        // (SLIDELOOK=orange|rainbow|gold|wood: Slide & Splash's slide)
        if (game == "slide" && Environment.GetEnvironmentVariable("SLIDELOOK") is string look) Rt.Invoke(Inst(), "option", look);
        var rnd = new Random(7);
        double boosts = 0, stillMs = double.TryParse(Environment.GetEnvironmentVariable("STILLMS"), out var sm) ? sm : 100;   // (STILLMS: a still every ms)
        double next = 0, act = 400, againAt = -1, playAt = -1; int k = 0; string lastPh = null;
        // a drag over `ms`, from (x0, y0) to (x1, y1), its moves each frame
        var drag = new Queue<Action>();
        void Drag(double x0, double y0, double x1, double y1, int frames)
        {
            drag.Enqueue(() => YardJs.Pointer("pointerdown", x0, y0));
            for (int i = 1; i <= frames; i++) { double t = i / (double)frames; drag.Enqueue(() => YardJs.Pointer("pointermove", x0 + (x1 - x0) * t, y0 + (y1 - y0) * t)); }
            for (int i = 0; i < 6; i++) drag.Enqueue(() => { });
            drag.Enqueue(() => YardJs.Pointer("pointerup", x1, y1));
        }
        while (now < seconds * 1000)
        {
            // (SLIDEKMH=n: Slide & Splash's ride held at n km/h, to reach the pool sooner)
            if (game == "slide" && double.TryParse(Environment.GetEnvironmentVariable("SLIDEKMH"), out var kmh)) YardJs.HoldSpeed(kmh);
            if (drag.Count > 0) drag.Dequeue()();
            else if (now >= act)
            {
                k++;
                switch (game)
                {
                    case "soccer": Drag(390, 250, 390 + rnd.Next(-60, 61), 330 + rnd.Next(-10, 25), 20); act = now + 2600; break;
                    case "corn": Drag(390, 230, 390 + rnd.Next(-30, 31), 300 + rnd.Next(0, 40), 20); act = now + 2600; break;
                    case "pong":
                        { double x = 200 + rnd.Next(0, 380); drag.Enqueue(() => YardJs.Pointer("pointerdown", 390, 300)); for (int i = 1; i <= 25; i++) { double t = i / 25.0; drag.Enqueue(() => YardJs.Pointer("pointermove", 390 + (x - 390) * t, 300)); } drag.Enqueue(() => YardJs.Pointer("pointerup", x, 300)); act = now + 900; }
                        break;
                    case "hop": YardJs.Press(rnd.Next(0, 3)); act = now + 500 + rnd.Next(0, 400); break;
                    // (SLIDEBOT=1: the game's own bot rides, which goes for the boosters; each booster hit is said)
                    case "slide" when Environment.GetEnvironmentVariable("SLIDEBOT") == "1": Rt.Invoke(Inst(), "_bot", 1.0); act = 1e9; break;
                    case "slide": YardJs.Press(rnd.Next(0, 2)); act = now + 900 + rnd.Next(0, 900); break;
                    case "dunk": YardJs.Pointer("pointerdown", 390, 200); YardJs.Pointer("pointerup", 390, 200); act = now + 380 + rnd.Next(0, 500); break;
                    case "tramp": YardJs.Pointer("pointerdown", 390, 200); YardJs.Pointer("pointerup", 390, 200); act = now + 300 + rnd.Next(0, 700); break;
                    // (STILLTAP=ms: a tap every ms, e.g. Hoop Shot shot after shot)
                    default: YardJs.Pointer("pointerdown", 390, 200); YardJs.Pointer("pointerup", 390, 200); act = now + (double.TryParse(Environment.GetEnvironmentVariable("STILLTAP"), out var tap) ? tap : 700 + rnd.Next(0, 1200)); break;
                }
            }
            Step();
            var u = YardJs.Ui();
            if (u.Phase != lastPh) { Console.WriteLine($"{now:0} {u.Phase} stage {YardJs.Stage().Count} closed {YardJs.Closed}"); lastPh = u.Phase; }
            if (u.Phase == "result" && againAt < 0) { againAt = now + 300; if (k < 3) Console.WriteLine("result buttons: " + string.Join(" | ", u.Res.Buttons)); }
            if (againAt >= 0 && now >= againAt) { int ai = u.Res != null ? Math.Max(0, u.Res.Buttons.FindIndex(b => b.ToLowerInvariant().Contains("again"))) : 0; try { YardJs.Click("res", ai); } catch (Exception) { } againAt = -1; playAt = now + 300; }
            if (playAt >= 0 && now >= playAt) { if (YardJs.Ui().Phase == "intro") YardJs.Click("play"); if (YardJs.Ui().Phase != "intro") playAt = -1; else playAt = now + 200; }
            if (game == "slide" && act == 1e9 && n > 0)
            {
                var st = Rt.Invoke(Inst(), "_state"); double at = Rt.ToNum(Rt.Get(st, "s")), b = Rt.ToNum(Rt.Get(st, "boosts"));
                if (b != boosts) { Console.WriteLine($"booster {b:0} at still {n}, s {at:0}, {Rt.ToStr(Rt.Get(st, "v"))} km/h"); boosts = b; }
            }
            if (now >= next) { File.WriteAllText(Path.Combine(dir, $"s{n++:0000}.svg"), StageSvg()); next += stillMs; }
        }
        Console.WriteLine($"{game}: {n} stills");
        return 0;
    }

    /// <summary>The stage alone (its layers and creatures), 780 x 360 units as 2340 x 1080 px.</summary>
    static string StageSvg()
    {
        var sb = new StringBuilder("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"2340\" height=\"1080\" viewBox=\"0 0 780 360\">");
        foreach (var el in YardJs.Stage())
        {
            if (YardJs.Tag(el) == "svg") { sb.Append(Nest(YardJs.Markup(el), "x=\"0\" y=\"0\" width=\"780\" height=\"360\" preserveAspectRatio=\"none\" overflow=\"visible\"", false)); continue; }
            if (!YardJs.Has(el, "yg-crl")) continue;
            var hosts = YardJs.Children(el);
            var order = new List<(double z, int i)>(); for (int i = 0; i < hosts.Count; i++) order.Add((YardJs.Box(hosts[i])[7], i));
            order.Sort((a, b) => a.z != b.z ? a.z.CompareTo(b.z) : a.i.CompareTo(b.i));
            foreach (var (_, i) in order)
            {
                var b = YardJs.Box(hosts[i]); if (b[8] > 0 || b[9] > 0) continue;
                var svg = YardJs.FirstSvg(hosts[i]); if (svg.IsNullish) continue;
                double x = 780 * b[0] / 100, y = 360 * b[1] / 100, w = 780 * b[2] / 100, h = 360 * b[3] / 100, ox = x + w * b[5] / 100, oy = y + h * b[6] / 100;
                var markup = YardJs.Markup(svg).Replace("href=\"shim-canvas:", "data-x=\"");
                sb.Append($"<g transform=\"rotate({F(b[4])} {F(ox)} {F(oy)})\">{Nest(markup, $"x=\"{F(x)}\" y=\"{F(y)}\" width=\"{F(w)}\" height=\"{F(h)}\" overflow=\"visible\"")}</g>");
            }
        }
        sb.Append("</svg>");
        return sb.ToString();
    }
}
