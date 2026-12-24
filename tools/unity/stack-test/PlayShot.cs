// dotnet run -c Release --project tools/unity/stack-test -- playshot <out.png> [level]
// One mid-play frame of a regular level (StackGame.Create on UnityStubs.cs, as Blitz.cs runs it): dealt, two of the
// engine's best moves made, then every UiPiece drawn with the reference rasteriser at the reference phone's size.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SquishSquad.Anim;
using SquishSquad.Games.Stack;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Vector;
using UnityEngine;

static class PlayShot
{
    public static int Run(string outPng, int lv, Func<string, string> res) => Run(outPng, lv, res, null, 2340, 1080, 2);

    /// <summary>(TwistShots) level `lv` after `moves` of the engine's best moves, cut to `crop` (dp; null: the whole
    /// screen), W x H px.</summary>
    public static int Run(string outPng, int lv, Func<string, string> res, (double x, double y, double w, double h)? crop, int W, int H, int moves)
    {
        Fx.LikeWeb = true;
        Card.LoadXml = n => File.ReadAllText(res("Cards/" + n + ".xml"));
        Resources.Loader = (p, t) =>
        {
            if (t == typeof(TextAsset))
            {
                foreach (var ext in new[] { ".xml", ".json", ".txt" }) if (File.Exists(res(p + ext))) return new TextAsset { name = p, text = File.ReadAllText(res(p + ext)) };
                return null;
            }
            if (t == typeof(Texture2D) || t == typeof(Texture)) return File.Exists(res(p + ".png")) ? new Texture2D { name = p } : null;
            return null;
        };
        // the level's forest (a .jpg in Resources as .jpg.bytes): handed over as bytes, the stand-in Texture2D named after
        // it (StackGame names its texture with the path)
        var loader = Resources.Loader;
        Resources.Loader = (p, t) => t == typeof(TextAsset) && p.EndsWith(".jpg") && File.Exists(res(p + ".bytes"))
            ? new TextAsset { name = p, bytes = File.ReadAllBytes(res(p + ".bytes")) } : loader(p, t);
        StackGame.Profile = new Dictionary<string, object>
        {
            ["coins"] = 100.0, ["gems"] = 600.0, ["ownedIds"] = new List<object> { "1" },
            ["stack"] = new Dictionary<string, object> { ["seen"] = true, ["lv"] = (double)lv },
        };
        long seq0 = UiPiece.All.Count == 0 ? -1 : UiPiece.All.Max(p => p.Seq);   // (only this level's pieces: TwistShots runs several)
        var g = StackGame.Create(new GameObject("root").transform, lv, 2340, 1080);
        g.Save = false;
        g.Init(0);
        double now = 0;
        void Run(double ms) { double end = now + ms; while (now < end) { now = Math.Min(now + 16, end); g.Advance(now); } }
        Run(5000);
        Console.WriteLine($"phase {g.Phase} after 5 s");
        var bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        for (int i = 0; i < moves; i++)
        {
            var pos = (int[])typeof(StackGame).GetField("_pos", bf).GetValue(g);
            var pz = (Puzzle)typeof(StackGame).GetField("_puzzle", bf).GetValue(g);
            var m = Engine.BestMove(pz.Sol, pos);
            if (m == null) break;
            g.TapMove(m[1], m[2]);
            Run(1500);
        }
        Console.WriteLine($"phase {g.Phase} at {now} ms");
        var svg = Screen(seq0);
        if (crop is { } c)
        {
            string F(double v) => v.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
            svg = $"<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"{F(c.w)}\" height=\"{F(c.h)}\" viewBox=\"{F(c.x)} {F(c.y)} {F(c.w)} {F(c.h)}\">" + svg.Substring(svg.IndexOf('>') + 1);
        }
        var images = new Dictionary<string, (int, int, float[])>();
        (int, int, float[]) Load(string href)
        {
            if (images.TryGetValue(href, out var c)) return c;
            var f = res(href + ".png");
            if (href.EndsWith(".jpg") && File.Exists(res(href + ".bytes")))
            {
                // (Png reads PNGs only: the forest's JPEG converted once, with Pillow)
                f = Path.Combine(Path.GetTempPath(), "stack-playshot-" + Path.GetFileName(href) + ".png");
                var ps = System.Diagnostics.Process.Start("python3", new[] { "-c", "import sys; from PIL import Image; Image.open(sys.argv[1]).convert('RGBA').save(sys.argv[2])", res(href + ".bytes"), f });
                ps.WaitForExit();
            }
            if (!File.Exists(f)) return (0, 0, null);
            var (w, h, rgba) = Png.Read(f);
            var px = new float[w * h * 4];
            for (int i = 0; i < px.Length; i++) px[i] = rgba[i] / 255f;
            return images[href] = (w, h, px);
        }
        ReferenceRaster.LoadImage = Load;
        var scene = SvgScene.Compile(SvgMarkup.Parse(svg), W, H, Affine.Identity, href => { var i = Load(href); return i.Item3 == null ? ((int, int)?)null : (i.Item1, i.Item2); });
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outPng)));
        Png.Write(outPng, W, H, ReferenceRaster.Resolve(ReferenceRaster.Render(scene, W, H, 2), 2, W, H));
        return 0;
    }

    // as Blitz.cs's Screen: every piece on screen, in sorting order, as UiPiece shows it
    static string Screen(long seq0)
    {
        var sb = new StringBuilder("<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"832\" height=\"384\" viewBox=\"0 0 832 384\">");
        int n = 0;
        foreach (var p in UiPiece.All.Where(p => p.Seq > seq0 && !p.Destroyed && p.Visible && p.Opacity > 0 && (p.Markup != null || p.Picture != null)).OrderBy(p => p.Order).ThenBy(p => p.Seq))
        {
            var m = p.Transform;
            var op = p.Opacity < 1 ? $" opacity=\"{R(p.Opacity)}\"" : "";
            var tr = $"matrix({R(m.A)} {R(m.B)} {R(m.C)} {R(m.D)} {R(m.E)} {R(m.F)})";
            if (p.Picture != null)
            {
                sb.Append($"<g transform=\"{tr}\"{op}><image href=\"{p.Picture}\" x=\"0\" y=\"0\" width=\"{R(p.W)}\" height=\"{R(p.H)}\" preserveAspectRatio=\"none\"/></g>");
                continue;
            }
            var id = "p" + n++ + "-";
            int a = p.Markup.IndexOf('>') + 1;
            var inner = p.Markup.Substring(a, p.Markup.LastIndexOf("</svg>") - a).Replace("id=\"", "id=\"" + id).Replace("href=\"#", "href=\"#" + id).Replace("url(#", "url(#" + id);
            sb.Append($"<defs><clipPath id=\"{id}room\"><rect x=\"{UiSvg.F(-p.Margin)}\" y=\"{UiSvg.F(-p.Margin)}\" width=\"{UiSvg.F(p.W + 2 * p.Margin)}\" height=\"{UiSvg.F(p.H + 2 * p.Margin)}\"/></clipPath></defs>");
            sb.Append($"<g transform=\"{tr}\"{op}><g clip-path=\"url(#{id}room)\">{inner}</g></g>");
        }
        return sb.Append("</svg>").ToString();
    }

    static string R(double v) => v.ToString("R", System.Globalization.CultureInfo.InvariantCulture);
}
