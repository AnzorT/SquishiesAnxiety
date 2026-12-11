// Drop the Beat's main moments as Unity draws them (852 x 393 dp, the sketch's shots' size), each one SVG (<dir>/<name>.svg)
// for Chrome (shots.mjs): the frame's pieces in order (BeatFlowView.Pieces), the moving pictures' layers between them
// (BeatSprites: an art cell coloured with a colour matrix, added with plus-lighter where Unity adds it; a photo's cell
// shot from the compiled rig as the phone's studio shoots it). The moments are the sketch's tools/shots.cjs ones:
// WHO'S DANCING, the empty build, the build of six clips, PLAY, PLAY at hype 95, the result; and HOW TO PLAY.
//   dotnet run -c Release -- shots <dir>          (then: node shots.mjs <dir> [scale] [playwright's node_modules])
//   dotnet run -c Release -- bake <dir>           the room's two baked pictures' markup (make-art.mjs draws them)
//   dotnet run -c Release -- cells                the atlas's cells and its size
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Club.Beat;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

static partial class Program
{
    public const float SW = 852, SH = 393;
    // the sketch's first 12 of its roster (its "own 12"), their fun as its FUN0 (the rest: its hash)
    static readonly string[] Own12 = { "mittens", "nibbles", "biscuit", "duchess", "bao", "truffle", "quill", "ribbit", "nimbo", "mallow", "poppy", "frybo" };
    static readonly Dictionary<string, double> Fun0 = new Dictionary<string, double> { ["mittens"] = 34, ["nibbles"] = 71, ["biscuit"] = 18, ["duchess"] = 52, ["bao"] = 26, ["truffle"] = 88, ["quill"] = 45, ["ribbit"] = 60 };
    static double FunOf(string k) { if (Fun0.TryGetValue(k, out var f)) return f; int h = 7; foreach (var ch in k) h = (h * 31 + ch) % 9973; return 15 + h % 76; }
    static string Cap(string k) => char.ToUpperInvariant(k[0]) + k.Substring(1);

    // ---- the photos: shot from the rig when a frame is drawn (as many as the frame shows) ----
    sealed class TestPhotos : IBeatPhotos
    {
        public readonly List<(string key, BeatKind kind)> Sheets = new List<(string, BeatKind)>();
        readonly Dictionary<string, int> _ids = new Dictionary<string, int>();
        readonly Dictionary<int, int> _mount = new Dictionary<int, int>();
        readonly Dictionary<long, string> _cells = new Dictionary<long, string>();
        readonly Dictionary<int, double> _foot = new Dictionary<int, double>();
        public int Sheet(string key, BeatKind kind)
        {
            string k = key + "|" + kind;
            if (!_ids.TryGetValue(k, out var id)) { id = Sheets.Count; Sheets.Add((key, kind)); _ids[k] = id; }
            return id;
        }
        public void Keep(HashSet<int> sheets) { }
        public bool Has(int sheet, int cell) => true;
        public double Foot(int sheet)
        {
            if (_foot.TryGetValue(sheet, out var f)) return f;
            int px = BeatStudio.CellPx(Sheets[sheet].kind);
            f = BeatStudio.Foot(SvgScene.Compile(SvgMarkup.Parse(Cell(sheet, 0)), px, px), px);
            _foot[sheet] = f;
            return f;
        }
        public string Cell(int sheet, int cell)
        {
            long k = (long)sheet * 1000 + cell;
            if (_cells.TryGetValue(k, out var m)) return m;
            if (!_mount.TryGetValue(sheet, out var id)) _mount[sheet] = id = BeatStudio.Mount(Sheets[sheet].key);
            m = BeatStudio.Shoot(id, Sheets[sheet].kind, cell) ?? "<svg xmlns=\"http://www.w3.org/2000/svg\"/>";
            _cells[k] = m;
            return m;
        }
    }

    static string Fs(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
    static string PicFile(string res)
    {
        foreach (var ext in new[] { ".jpg", ".png", ".png.bytes", ".jpg.bytes", ".bytes", "" })
        {
            var f = Path.Combine(Res, res + ext);
            if (!File.Exists(f)) continue;
            if (f.EndsWith(".bytes"))
            {
                var tmp = Path.Combine(Path.GetTempPath(), "club-beat-" + res.Replace('/', '_').Replace(".png", "") + ".png");
                if (!File.Exists(tmp)) File.Copy(f, tmp);
                return new Uri(tmp).AbsoluteUri;
            }
            return new Uri(f).AbsoluteUri;
        }
        return null;
    }
    static int _n;
    static string Uniq(string body)
    {
        var pre = "q" + (_n++) + "-";
        return body.Replace("id=\"", "id=\"" + pre).Replace("href=\"#", "href=\"#" + pre).Replace("url(#", "url(#" + pre).Replace("href=\"grain\"", "href=\"grain1024.png\"");
    }
    static string Inner(string svg) { int a = svg.IndexOf('>') + 1, b = svg.LastIndexOf("</svg>", StringComparison.Ordinal); return svg.Substring(a, b - a); }
    static string Mat(Affine m) => $"matrix({Fs(m.A)} {Fs(m.B)} {Fs(m.C)} {Fs(m.D)} {Fs(m.E)} {Fs(m.F)})";

    static string Compose(BeatFlowView v, List<ScreenPiece> pieces, TestPhotos photos)
    {
        var defs = new StringBuilder();
        var sb = new StringBuilder();
        var cellDef = new HashSet<int>(); var photoDef = new HashSet<long>();
        var layers = v.Sprites.Layers;
        void Layers(int after)
        {
            foreach (var l in layers)
            {
                if (l.After != after) continue;
                foreach (var q in l.Quads)
                {
                    string use;
                    if (q.Tex < 0)
                    {
                        if (cellDef.Add(q.Cell)) defs.Append($"<g id=\"cell{q.Cell}\">{Uniq(Inner(v.Sprites.Cells[q.Cell].Markup))}</g>");
                        use = $"<use href=\"#cell{q.Cell}\"/>";
                    }
                    else
                    {
                        long k = (long)q.Tex * 1000 + q.Cell;
                        if (photoDef.Add(k)) defs.Append($"<g id=\"ph{k}\"><svg x=\"0\" y=\"0\" width=\"130\" height=\"130\" viewBox=\"-15 -20 130 130\" overflow=\"visible\">{Uniq(Inner(photos.Cell(q.Tex, q.Cell)))}</svg></g>");
                        use = $"<use href=\"#ph{k}\"/>";
                    }
                    string fid = "t" + (_n++);
                    defs.Append($"<filter id=\"{fid}\" filterUnits=\"userSpaceOnUse\" x=\"-2000\" y=\"-2000\" width=\"4000\" height=\"4000\" color-interpolation-filters=\"sRGB\"><feColorMatrix type=\"matrix\" values=\"{Fs(q.R)} 0 0 0 0 0 {Fs(q.G)} 0 0 0 0 0 {Fs(q.B)} 0 0 0 0 0 1 0\"/></filter>");
                    sb.Append($"<g transform=\"{Mat(q.M)}\" opacity=\"{Fs(q.A)}\"{(q.Add ? " style=\"mix-blend-mode:plus-lighter\"" : "")}><g filter=\"url(#{fid})\">{use}</g></g>");
                }
            }
        }
        Layers(-1);
        for (int i = 0; i < pieces.Count; i++)
        {
            var p = pieces[i];
            if (p.Opacity > 0)
            {
                string clip = "";
                if (p.Clip != null)
                {
                    string id = "clip" + (_n++);
                    defs.Append($"<clipPath id=\"{id}\"><rect x=\"{Fs(p.Clip[0])}\" y=\"{Fs(p.Clip[1])}\" width=\"{Fs(p.Clip[2])}\" height=\"{Fs(p.Clip[3])}\" rx=\"{Fs(p.Clip[4])}\"/></clipPath>");
                    clip = $"<g clip-path=\"url(#{id})\">";
                }
                string body = p.Picture != null
                    ? $"<image href=\"{PicFile(p.Picture)}\" x=\"0\" y=\"0\" width=\"{Fs(p.W)}\" height=\"{Fs(p.H)}\" preserveAspectRatio=\"none\"/>"
                    : p.Svg != null ? Uniq(Inner(p.Svg)) : "";
                sb.Append(clip).Append($"<g transform=\"{Mat(p.Transform)}\"");
                if (p.Opacity < 1) sb.Append($" opacity=\"{Fs(p.Opacity)}\"");
                sb.Append('>').Append(body).Append("</g>");
                if (clip.Length > 0) sb.Append("</g>");
            }
            Layers(i);
        }
        return $"<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"{Fs(SW)}\" height=\"{Fs(SH)}\" viewBox=\"0 0 {Fs(SW)} {Fs(SH)}\" style=\"background:#140b28\"><defs>{defs}</defs>{sb}</svg>";
    }

    static readonly Dictionary<string, (int, int)> StillSizes = new Dictionary<string, (int, int)>();
    static (int, int) StillSizeOf(string key) { if (!StillSizes.TryGetValue(key, out var s)) StillSizes[key] = s = ReadStillSize(key); return s; }
    static (int, int) ReadStillSize(string key)
    {
        var f = Path.Combine(Res, "Characters/still/" + key + ".png.bytes");
        if (!File.Exists(f)) return (300, 330);
        var b = new byte[24]; using (var s = File.OpenRead(f)) s.Read(b, 0, 24);
        return ((b[16] << 24) | (b[17] << 16) | (b[18] << 8) | b[19], (b[20] << 24) | (b[21] << 16) | (b[22] << 8) | b[23]);
    }

    static int Shots(string dir)
    {
        BootRig();
        Directory.CreateDirectory(dir);
        double now = 1000;
        string save = "";
        var photos = new TestPhotos();
        var fun = new Dictionary<string, double>(); foreach (var k in Own12) fun[k] = FunOf(k);
        var v = new BeatFlowView(SW, SH, Own12, () => now)
        {
            NameOf = Cap, Fun = k => fun.TryGetValue(k, out var f) ? f : 50, RaiseFun = (k, d) => fun[k] = Math.Min(100, fun[k] + d),
            Photos = photos, StillSize = StillSizeOf, LoadSave = () => save, SaveSave = s => save = s,
        };
        var sw = System.Diagnostics.Stopwatch.StartNew();
        double worst = 0; int frames = 0;
        List<ScreenPiece> Frame() { sw.Restart(); var l = v.Pieces(); double ms = sw.Elapsed.TotalMilliseconds; if (frames++ > 3) worst = Math.Max(worst, ms); return l; }
        void Run(double ms) { for (double t = 0; t < ms; t += 50) { now += 50; Frame(); } }
        // what a frame allocates once nothing new is shown (the frame's pieces and quads only: Unity's own side not counted)
        void Alloc(string what)
        {
            Run(500);
            long a0 = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 100; i++) { now += 16; v.Pieces(); }
            Console.WriteLine($"  {what}: {(GC.GetAllocatedBytesForCurrentThread() - a0) / 100.0:0} bytes a frame (100 frames of 16 ms)");
        }
        void Shot(string name)
        {
            var l = Frame();
            File.WriteAllText(Path.Combine(dir, name + ".svg"), Compose(v, l, photos));
            int quads = 0; foreach (var la in v.Sprites.Layers) quads += la.Quads.Count;
            Console.WriteLine($"  {name}: {l.Count} pieces, {quads} quads, page {v.Now}");
        }
        Frame(); Run(800);
        Shot("01-whos-dancing"); Alloc("WHO'S DANCING");
        v.TestRules(); Run(1200); Shot("01b-how-to-play"); Alloc("HOW TO PLAY");
        v.TestBuild(); Run(700); Shot("02-build-empty");
        var s = BeatRules.EmptySong(); int[] clips = { 0, 1, 4, 5, 6, 7 }; for (int i = 0; i < clips.Length; i++) s[i] = clips[i];
        v.TestSetSong(s); Run(300); Shot("03-build"); Alloc("the build");
        v.TestBegin(); Run(4000); Shot("04-play"); Alloc("PLAY");
        v.TestHype(95); Run(700); Shot("05-play-wild"); v.TestHype(95); Alloc("PLAY, wild");
        v.TestBuild(); var one = BeatRules.EmptySong(); one[0] = 1; v.TestSetSong(one); Run(300);
        v.TestBegin();
        for (int i = 0; i < 1000 && v.Now != BeatFlowView.Page.Result; i++) Run(50);
        Run(1800); Shot("06-result");
        Console.WriteLine($"Pieces() worst {worst:0.0} ms over {frames} frames (PC, pictures' markup made when they change)");
        return 0;
    }

    static int Bake(string dir)
    {
        Directory.CreateDirectory(dir);
        foreach (var lit in new[] { false, true })
            File.WriteAllText(Path.Combine(dir, lit ? "room-lit.svg" : "room.svg"), BeatArt.Bake("room-base.png", lit, 2340, 1080));
        Console.WriteLine("baked markup in " + dir);
        return 0;
    }

    static int Cells()
    {
        var v = new BeatFlowView(SW, SH, Own12, () => 0);
        var sp = v.Sprites; sp.Pack();
        long area = 0;
        for (int i = 0; i < sp.Cells.Count; i++) { var c = sp.Cells[i]; area += (long)BeatSprites.PxW(c) * BeatSprites.PxH(c); }
        for (int i = 0; i < sp.Cells.Count; i++) { var c = sp.Cells[i]; if (i < 2 || i >= 48) Console.WriteLine($"  {c.Name}: {BeatSprites.PxW(c)} x {BeatSprites.PxH(c)} px (K {c.K})"); }
        Console.WriteLine($"{sp.Cells.Count} cells, {area / 1000} k px; atlas {sp.AtlasW} x {sp.AtlasH} ({sp.AtlasW * (long)sp.AtlasH * 4 / 1048576.0:0.0} MB)");
        return 0;
    }
}
