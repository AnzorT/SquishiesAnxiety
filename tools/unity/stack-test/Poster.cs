// dotnet run -c Release --project tools/unity/stack-test -- poster <out.png> [options]
//   --level N         the level (default 16: five squishies on three stumps)
//   --seed S          the puzzle's draw (Engine.MakePuzzle with a seeded random; default 3)
//   --moves N         how many of the engine's best moves are made first (default 3)
//   --drop MS         then the next best move is tapped and the picture taken this long after (default 330: the squishy
//                     coming down onto its stump; 0: none)
//   --lift MS         with --drop 0: the next best move's squishy lifted (a tap on its stump) and held this long
//   --cast a,b,...    the squishies, smallest first (default berri,dunkie,peachy,biscuit,bunbun)
//   --zoom Z          the cut's width over the screen's (default 1.15)
//   --full            the whole screen with the HUD on, to compare
// Squish Stack's Game Park card picture: a real level played from the Unity code (StackGame on UnityStubs.cs, as
// PlayShot.cs plays it) on a 16:9 phone (832 x 468 dp): the forest of its stretch of the map's road, the tree stumps, the
// squishies dealt and stacked, a few of the engine's best moves made and the next one played, its squishy caught on its
// way down onto its stump (or held up, lifted). No HUD: only the forest, its veil, the stumps, the squishies
// and their dust (no back orb, level, MOVES | PAR, goal card, HINT, star badges, the stumps' glows or the column glow,
// banner, cards). Cut to the Game Park card's window round the stumps, from the bottom, and written at its size x 2:
// 2536 x 1430 px, with the reference rasteriser.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using SquishSquad.Games.Stack;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Vector;
using UnityEngine;

static class StackPoster
{
    const int OUT_W = 2536, OUT_H = 1430;

    public static int Run(List<string> a, Func<string, string> res)
    {
        string Opt(string name, string def) { int i = a.IndexOf(name); if (i < 0 || i + 1 >= a.Count) return def; var v = a[i + 1]; a.RemoveRange(i, 2); return v; }
        bool full = a.Remove("--full");
        int lv = int.Parse(Opt("--level", "16"));
        int seed = int.Parse(Opt("--seed", "3"));
        int moves = int.Parse(Opt("--moves", "3"));
        double lift = double.Parse(Opt("--lift", "0"), CultureInfo.InvariantCulture);
        double drop = double.Parse(Opt("--drop", "330"), CultureInfo.InvariantCulture);
        double zoom = double.Parse(Opt("--zoom", "1.15"), CultureInfo.InvariantCulture);
        var keys = Opt("--cast", "berri,dunkie,peachy,biscuit,bunbun").Split(',');
        string outPng = a.Count > 0 ? a[0] : "stack.png";

        // the pictures as PlayShot hands them over (the forest's JPEG as bytes)
        Fx.LikeWeb = true;
        Card.LoadXml = n => File.ReadAllText(res("Cards/" + n + ".xml"));
        Resources.Loader = (p, t) =>
        {
            if (t == typeof(TextAsset))
            {
                if (p.EndsWith(".jpg") && File.Exists(res(p + ".bytes"))) return new TextAsset { name = p, bytes = File.ReadAllBytes(res(p + ".bytes")) };
                foreach (var ext in new[] { ".xml", ".json", ".txt" }) if (File.Exists(res(p + ext))) return new TextAsset { name = p, text = File.ReadAllText(res(p + ext)) };
                return null;
            }
            if (t == typeof(Texture2D) || t == typeof(Texture)) return File.Exists(res(p + ".png")) ? new Texture2D { name = p } : null;
            return null;
        };
        StackGame.ShowNews = false;
        StackGame.Profile = new Dictionary<string, object>
        {
            ["coins"] = 100.0, ["gems"] = 600.0, ["ownedIds"] = new List<object> { "1" },
            ["stack"] = new Dictionary<string, object> { ["seen"] = true, ["lv"] = (double)lv },
        };

        // the cast: Stack's own cut-outs (Resources/Stack/art, stack.json), smallest first (a squishy's size is its rank)
        var art = JsonDocument.Parse(File.ReadAllText(res("Stack/stack.json"))).RootElement.GetProperty("art");
        var who = keys.Select(k => art.TryGetProperty(k, out var e)
            ? new Squishy { Key = k, Picture = "Stack/art/" + e.GetProperty("file").GetString(), Ar = (float)e.GetProperty("ar").GetDouble() }
            : throw new ArgumentException("no " + k + " in Stack's cast")).ToArray();

        // a 16:9 phone: 2340 x 1316 px (832 x 468 dp at the reference phone's 2.8125 px a dp)
        int pxW = 2340, pxH = (int)Math.Round(2340.0 * OUT_H / OUT_W);
        float SW = pxW / UiPiece.PxPerDp, SH = pxH / UiPiece.PxPerDp;
        long seq0 = UiPiece.All.Count == 0 ? -1 : UiPiece.All.Max(p => p.Seq);
        var g = StackGame.Create(new GameObject("root").transform, lv, pxW, pxH);
        g.Save = false;
        g.PuzzleSource = spec => Engine.MakePuzzle(spec, new System.Random(seed).NextDouble);
        g.CastSource = n => n == who.Length ? who : throw new ArgumentException($"level {lv} has {n} squishies: give {n}");
        g.Init(0);
        double now = 0;
        void Run(double ms) { double end = now + ms; while (now < end) { now = Math.Min(now + 16, end); g.Advance(now); } }
        Run(5000);
        var bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        int[] Pos() => (int[])typeof(StackGame).GetField("_pos", bf).GetValue(g);
        var pz = (Puzzle)typeof(StackGame).GetField("_puzzle", bf).GetValue(g);
        Console.WriteLine($"level {lv}: {who.Length} squishies, phase {g.Phase}; start {string.Join(" ", pz.Start)}, goal {string.Join(" ", pz.Goal)}, par {pz.Par}");
        for (int i = 0; i < moves; i++)
        {
            var m = Engine.BestMove(pz.Sol, Pos());
            if (m == null) break;
            g.TapMove(m[1], m[2]);
            Run(1500);
        }
        if (drop > 0 && Engine.BestMove(pz.Sol, Pos()) is int[] mv)
        {
            // the next move tapped (lifted and let go over its stump at once), caught `drop` ms in: on its way down
            int r = Engine.TopOf(Pos(), mv[1]);
            g.TapMove(mv[1], mv[2]);
            var piece = UiPiece.All.Last(p => p.Seq > seq0 && !p.Destroyed && p.name == "squishy " + who[r].Key);
            for (double t = 0; t < drop; t += 16) { Run(Math.Min(16, drop - t)); if ((int)t % 48 == 0) Console.WriteLine($"    {t + 16,4} ms: {who[r].Key}'s box at ({F(piece.Transform.E)}, {F(piece.Transform.F)}) dp"); }
            Console.WriteLine($"  moved {who[r].Key} from stump {mv[1]} to {mv[2]}, {drop} ms in");
        }
        else if (lift > 0 && Engine.BestMove(pz.Sol, Pos()) is int[] next)
        {
            // the next move's squishy lifted as a tap on its stump lifts it (StackGame.PickUp), and held
            int r = Engine.TopOf(Pos(), next[1]);
            typeof(StackGame).GetMethod("PickUp", bf).Invoke(g, new object[] { r, next[1] });
            Run(lift);
            Console.WriteLine($"  lifted {who[r].Key} off stump {next[1]} (it goes to {next[2]}), held {lift} ms");
        }
        var pos = Pos();
        for (int p = 0; p < 4; p++) { var st = Engine.StackOf(pos, p); if (st.Length > 0) Console.WriteLine($"  stump {p}: {string.Join(", ", st.Select(r => who[r].Key))} (bottom up)"); }
        Console.WriteLine($"phase {g.Phase} at {now} ms");

        // the pieces: the world only (the forest, its veil, the stumps, the squishies, their dust)
        bool World(string n) => n == "bg" || n == "veil" || n.StartsWith("stump ") || n.StartsWith("squishy ") || n.StartsWith("fx ");
        var shown = UiPiece.All.Where(p => p.Seq > seq0 && !p.Destroyed && p.Visible && p.Opacity > 0 && (p.Markup != null || p.Picture != null)).ToList();
        foreach (var p in shown) if (!World(p.name)) Console.WriteLine($"  left out: {p.name}");
        if (!full) shown = shown.Where(p => World(p.name)).ToList();
        var svg = new System.Text.StringBuilder();
        int n = 0;
        foreach (var p in shown.OrderBy(p => p.Order).ThenBy(p => p.Seq))
        {
            var m = p.Transform;
            var op = p.Opacity < 1 ? $" opacity=\"{R(p.Opacity)}\"" : "";
            var tr = $"matrix({R(m.A)} {R(m.B)} {R(m.C)} {R(m.D)} {R(m.E)} {R(m.F)})";
            if (p.Picture != null) { svg.Append($"<g transform=\"{tr}\"{op}><image href=\"{p.Picture}\" x=\"0\" y=\"0\" width=\"{R(p.W)}\" height=\"{R(p.H)}\" preserveAspectRatio=\"none\"/></g>"); continue; }
            var id = "p" + n++ + "-";
            int a0 = p.Markup.IndexOf('>') + 1;
            var inner = p.Markup.Substring(a0, p.Markup.LastIndexOf("</svg>") - a0).Replace("id=\"", "id=\"" + id).Replace("href=\"#", "href=\"#" + id).Replace("url(#", "url(#" + id);
            svg.Append($"<defs><clipPath id=\"{id}room\"><rect x=\"{UiSvg.F(-p.Margin)}\" y=\"{UiSvg.F(-p.Margin)}\" width=\"{UiSvg.F(p.W + 2 * p.Margin)}\" height=\"{UiSvg.F(p.H + 2 * p.Margin)}\"/></clipPath></defs>");
            svg.Append($"<g transform=\"{tr}\"{op}><g clip-path=\"url(#{id}room)\">{inner}</g></g>");
        }

        // the cut: the card's shape, `zoom` of the screen's width, round the stumps (the middle), from the bottom
        double cw = SW / zoom, ch = cw * OUT_H / OUT_W, cx = (SW - cw) / 2, cy = SH - ch;
        int W = OUT_W, H = OUT_H;
        if (full) { cx = 0; cy = 0; cw = SW; ch = SH; }
        var doc = $"<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"{W}\" height=\"{H}\" viewBox=\"{F(cx)} {F(cy)} {F(cw)} {F(ch)}\">{svg}</svg>";
        File.WriteAllText(Path.ChangeExtension(outPng, ".svg"), doc);

        var images = new Dictionary<string, (int, int, float[])>();
        (int, int, float[]) Load(string href)
        {
            if (images.TryGetValue(href, out var c)) return c;
            var f = res(href + ".png");
            if (href.EndsWith(".jpg") && File.Exists(res(href + ".bytes")))
            {
                // (Png reads PNGs only: the forest's JPEG converted once, with Pillow, as PlayShot does)
                f = Path.Combine(Path.GetTempPath(), "stack-poster-" + Path.GetFileName(href) + ".png");
                var ps = System.Diagnostics.Process.Start("python3", new[] { "-c", "import sys; from PIL import Image; Image.open(sys.argv[1]).convert('RGBA').save(sys.argv[2])", res(href + ".bytes"), f });
                ps.WaitForExit();
            }
            if (!File.Exists(f)) return images[href] = (0, 0, null);
            var (w, h, rgba) = Png.Read(f);
            var px = new float[w * h * 4];
            for (int i = 0; i < px.Length; i++) px[i] = rgba[i] / 255f;
            return images[href] = (w, h, px);
        }
        ReferenceRaster.LoadImage = Load;
        var scene = SvgScene.Compile(SvgMarkup.Parse(doc), W, H, Affine.Identity, href => { var i = Load(href); return i.Item3 == null ? ((int, int)?)null : (i.Item1, i.Item2); });
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outPng)));
        Png.Write(outPng, W, H, ReferenceRaster.Resolve(ReferenceRaster.Render(scene, W, H, 2), 2, W, H));
        Console.WriteLine($"-> {outPng} ({W} x {H} px: {F(cx)}, {F(cy)}, {F(cw)} x {F(ch)} dp of the {F(SW)} x {F(SH)} dp screen)");
        return 0;
    }

    static string R(double v) => v.ToString("R", CultureInfo.InvariantCulture);
    static string F(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
}
