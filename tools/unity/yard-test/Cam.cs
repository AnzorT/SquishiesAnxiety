// dotnet run ... -- camtime [lite|full]: Hoop Shot v5's walk (yg-hoop.js: the yard drawn again from the camera every frame, the class
// yg-cam on its <svg> meanwhile), what each of its frames costs Unity's side here: the realm's frame (the game's update, its drawCourt
// included), the yard's markup read whole (YardScreen.CamLayer), its parse and its scene made (UiPiece's work, on another thread on the
// phone) at the A15's px for the stage (half of it with lite, as YardScreen draws it), and how many fills and layers the scene has.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;
using SquishSquad.Vector;

static partial class Program
{
    static int CamTime(bool lite)
    {
        YardJs.CamLite = lite;
        if (!YardJs.Open("hoop", "mittens")) return 1;
        for (int i = 0; i < 60; i++) RigHost.Frame(16);
        YardJs.Click("play");
        for (int i = 0; i < 60; i++) RigHost.Frame(16);
        Rt.Invoke(Rt.Get(Rt.Get(Rt.G("YardGames"), "_cur"), "inst"), "_walk");
        double k = lite ? 0.5 : 1, pw = 2190 * k, ph = 2190 * k * 360 / 780;   // (the stage on the A15: ~2190 px across)
        var fr = new List<double>(); var mk = new List<double>(); var pa = new List<double>(); var co = new List<double>(); int frames = 0, cam = 0, fills = 0, layers = 0, chars = 0;
        for (int f = 0; f < 110; f++)
        {
            var sw = Stopwatch.StartNew(); RigHost.Frame(16); fr.Add(sw.Elapsed.TotalMilliseconds); frames++;
            foreach (var el in YardJs.Stage())
            {
                if (YardJs.Tag(el) != "svg" || !YardJs.Has(el, "yg-cam")) continue;
                cam++;
                sw.Restart(); var m = YardJs.Markup(el); mk.Add(sw.Elapsed.TotalMilliseconds);
                int a = m.IndexOf('>') + 1, b = m.LastIndexOf("</svg>", StringComparison.Ordinal); var inner = m.Substring(a, b - a);
                var svg = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{pw:0}\" height=\"{ph:0}\" viewBox=\"0 0 780 360\" preserveAspectRatio=\"none\">{inner}</svg>";
                sw.Restart(); var root = SvgMarkup.Parse(svg); pa.Add(sw.Elapsed.TotalMilliseconds);
                sw.Restart(); var scene = SvgScene.Compile(root, pw, ph); co.Add(sw.Elapsed.TotalMilliseconds);
                int fl = 0, ly = 0; void Count(LayerNode n) { ly++; foreach (var c in n.Children) if (c is LayerNode l) Count(l); else fl++; }
                Count(scene.Root); fills = fl; layers = ly - 1; chars = svg.Length;
                if (cam == 30 && Environment.GetEnvironmentVariable("CAM_PNG") is string png)
                {
                    // (the picture as Unity's renderer would draw it: the reference rasteriser, 2x supersampled)
                    var buf = ReferenceRaster.Render(scene, (int)pw, (int)ph, 2);
                    Png.Write(png, (int)pw, (int)ph, ReferenceRaster.Resolve(buf, 2, (int)pw, (int)ph));
                }
                if (cam == 30) { var names = new List<string>(); void Names(LayerNode n) { foreach (var c in n.Children) if (c is LayerNode l) { names.Add(l.Name + (l.Opacity < 1 ? " op" + l.Opacity : "") + (l.Clip != null ? " clip" : "") + (l.Filter != null ? " filter" : "") + "[" + l.Children.Count + "]"); Names(l); } } Names(scene.Root); Console.WriteLine("  layers: " + string.Join(", ", names)); }
            }
        }
        double Med(List<double> v) { if (v.Count == 0) return 0; var s = new List<double>(v); s.Sort(); return s[s.Count / 2]; }
        double Max(List<double> v) { double x = 0; foreach (var d in v) x = Math.Max(x, d); return x; }
        Console.WriteLine($"{(lite ? "lite" : "full")}: {cam} of {frames} frames moving; the yard {chars} chars, {fills} fills, {layers} layers, {pw:0} x {ph:0} px");
        Console.WriteLine($"  realm frame (game update + drawCourt): median {Med(fr):0.00} ms, max {Max(fr):0.00}");
        Console.WriteLine($"  markup read: median {Med(mk):0.00} ms; parse {Med(pa):0.00} ms; scene {Med(co):0.00} ms (max {Max(co):0.00})");
        return 0;
    }
}
