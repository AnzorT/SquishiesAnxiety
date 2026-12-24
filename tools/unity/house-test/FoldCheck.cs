// `foldcheck <svg file> <w> <h> [out dir]` (2026-12-05): a picture (after the house's PatternExpand) compiled with
// SvgScene.FoldOpacity off and on, both drawn by the reference rasteriser (4 x 4 samples a px): the layers each makes
// and how far apart the pixels come out (0..255 a channel, premultiplied). A fold that is right changes no pixel past
// rounding. `foldcheck all [out dir]`: every Resources/House/pics/*.xml at its viewBox's size x 2.66 (the living room's).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using SquishSquad.House;
using SquishSquad.Vector;

static class FoldCheck
{
    public static int Run(string[] args)
    {
        string outDir = null;
        var files = new List<(string f, double w, double h)>();
        if (args[1] == "all")
        {
            outDir = args.Length > 2 ? args[2] : null;
            foreach (var f in Directory.GetFiles(Path.Combine(Program.Repo, "unity/Assets/Resources/House/pics"), "*.xml").OrderBy(x => x))
            {
                var vb = System.Text.RegularExpressions.Regex.Match(File.ReadAllText(f), "viewBox=\"([^\"]*)\"");
                if (!vb.Success) continue;
                var v = vb.Groups[1].Value.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries).Select(x => double.Parse(x, CultureInfo.InvariantCulture)).ToArray();
                if (v.Length != 4) continue;
                files.Add((f, Math.Ceiling(v[2] * 2.66), Math.Ceiling(v[3] * 2.66)));
            }
        }
        else
        {
            files.Add((args[1], double.Parse(args[2], CultureInfo.InvariantCulture), double.Parse(args[3], CultureInfo.InvariantCulture)));
            outDir = args.Length > 4 ? args[4] : null;
        }
        if (outDir != null) Directory.CreateDirectory(outDir);
        int bad = 0;
        foreach (var (file, w, h) in files)
        {
            var root = SvgMarkup.Parse(File.ReadAllText(file));
            PatternExpand.Expand(root);
            var r = new ReferenceRaster.Buffer[2]; var layers = new int[2]; var fills = new int[2];
            var scenes = new SvgScene[2];
            for (int k = 0; k < 2; k++)
            {
                SvgScene.FoldOpacity = k == 1;
                scenes[k] = SvgScene.Compile(root, w, h);
                Count(scenes[k].Root.Children, ref layers[k], ref fills[k]);
            }
            SvgScene.FoldOpacity = true;
            if (layers[0] == layers[1] && files.Count > 1) continue;   // (all: only the pictures the fold changes are drawn)
            for (int k = 0; k < 2; k++) r[k] = ReferenceRaster.Render(scenes[k], (int)w, (int)h, 4);
            int worst = 0, over1 = 0, over8 = 0;
            var a = r[0].P; var b = r[1].P;
            for (int i = 0; i < a.Length; i += 4)
            {
                int d = 0;
                for (int c = 0; c < 4; c++) d = Math.Max(d, (int)Math.Round(Math.Abs(a[i + c] - b[i + c]) * 255));
                worst = Math.Max(worst, d); if (d > 1) over1++; if (d > 8) over8++;
            }
            if (over8 > 0) bad++;
            Console.WriteLine($"{Path.GetFileName(file)} {w}x{h}: layers {layers[0]} -> {layers[1]}, fills {fills[0]} -> {fills[1]}; px off by > 1: {over1}, > 8: {over8}, worst {worst}");
            if (outDir != null)
            {
                string n = Path.GetFileNameWithoutExtension(file);
                Png.Write(Path.Combine(outDir, n + "-layers.png"), (int)w, (int)h, Bytes(r[0]));
                Png.Write(Path.Combine(outDir, n + "-fold.png"), (int)w, (int)h, Bytes(r[1]));
            }
        }
        Console.WriteLine(bad == 0 ? "foldcheck: no picture off by more than 8" : $"foldcheck: {bad} picture(s) off by more than 8");
        return bad == 0 ? 0 : 1;
    }

    static void Count(List<RenderNode> nodes, ref int layers, ref int fills)
    {
        foreach (var x in nodes)
        {
            if (x is FillNode) fills++;
            else if (x is LayerNode l) { layers++; Count(l.Children, ref layers, ref fills); }
        }
    }

    // premultiplied floats -> straight RGBA bytes
    static byte[] Bytes(ReferenceRaster.Buffer b)
    {
        var o = new byte[b.W * b.H * 4];
        for (int i = 0; i < o.Length; i += 4)
        {
            float al = b.P[i + 3];
            for (int c = 0; c < 3; c++) o[i + c] = (byte)Math.Round(Math.Clamp(al > 0 ? b.P[i + c] / al : 0, 0, 1) * 255);
            o[i + 3] = (byte)Math.Round(Math.Clamp(al, 0, 1) * 255);
        }
        return o;
    }
}
