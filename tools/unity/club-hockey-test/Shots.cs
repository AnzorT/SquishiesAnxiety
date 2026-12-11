// Air Hockey's cards and its match's moments, each one SVG (<dir>/<name>.svg), as Unity draws them (852 x 393 dp: the
// A15): the first card, HOW TO PLAY, the 3-2-1, a rally, a goal (ours, theirs), the pause card, the result; a rally
// against Tutti (its rainbow rails) and Ribbit (its fireflies). The match is played by the same scripted finger and the
// same random numbers as sketch-shots.mjs plays the sketch, frame for frame, so the two sets show the same moments.
// The arena's lights (HockeyBatch: Unity's meshes) are drawn as the atlas's cells, tinted, between the pieces.
//   dotnet run -c Release --project tools/unity/club-hockey-test -- shots <dir>
//   node tools/unity/club-hockey-test/shots.mjs <dir> [scale]          draws them (PNG)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Club.Hockey;
using SquishSquad.Ui.Screens;

static partial class Program
{
    public const float W = 852, H = 393;

    // the rigs the pieces ask for (by the piece's id), as ScreenHost does in Unity: mounted once, their ext given once
    sealed class Mounted { public int Id; public string Key; public int Ext = -1; }
    static readonly Dictionary<string, Mounted> Rigs = new Dictionary<string, Mounted>();
    static void SyncRigs(List<ScreenPiece> pieces)
    {
        foreach (var p in pieces)
        {
            if (p.Rig == null) continue;
            if (!Rigs.TryGetValue(p.Id, out var m) || m.Key != p.Rig.Key)
            {
                m = new Mounted { Id = RigHost.Mount(p.Rig.Key), Key = p.Rig.Key };
                Rigs[p.Id] = m;
                RigHost.Fidgets(m.Id, false);
                for (int i = 0; i < 4; i++) RigHost.Frame(16);
            }
            p.Rig.Mounted = m.Id;
            if (m.Ext != p.Rig.ExtSeq) { m.Ext = p.Rig.ExtSeq; RigHost.Ext(m.Id, p.Rig.Ext); }
        }
    }

    // ---- one SVG a frame -----------------------------------------------------------------------------------------------
    static string F(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
    static string PicFile(string res)
    {
        foreach (var ext in new[] { ".png", ".jpg", ".png.bytes", ".jpg.bytes", ".bytes", "" })
        {
            var f = Path.Combine(Res, res + ext);
            if (!File.Exists(f)) continue;
            if (f.EndsWith(".bytes"))
            {
                var tmp = Path.Combine(Path.GetTempPath(), "hockey-test-" + res.Replace('/', '_').Replace(".png", "").Replace(".jpg", "") + (f.Contains(".jpg") ? ".jpg" : ".png"));
                if (!File.Exists(tmp)) File.Copy(f, tmp);
                return new Uri(tmp).AbsoluteUri;
            }
            return new Uri(f).AbsoluteUri;
        }
        return null;
    }
    static int _n;
    static string Compose(List<ScreenPiece> pieces, HockeyBatch[] batches, float w, float h, string bg = "#140b28")
    {
        var sb = new StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"{F(w)}\" height=\"{F(h)}\" viewBox=\"0 0 {F(w)} {F(h)}\" style=\"background:{bg}\">");
        var tints = new Dictionary<string, string>();
        var defs = new StringBuilder();
        string atlas = PicFile(HockeyArt.Dir + "atlas");
        void Batch(HockeyBatch q)
        {
            for (int i = 0; i < q.N; i++)
            {
                int v = i * 8, o = i * 16;
                double u0 = q.Uv[v], v0 = q.Uv[v + 1], cw = q.Uv[v + 2] - u0, ch = q.Uv[v + 7] - v0;
                if (cw <= 0 || ch <= 0) continue;
                double x0 = q.Xy[v], y0 = q.Xy[v + 1], x1 = q.Xy[v + 2], y1 = q.Xy[v + 3], x3 = q.Xy[v + 6], y3 = q.Xy[v + 7];
                double A = (x1 - x0) / cw, B = (y1 - y0) / cw, C = (x3 - x0) / ch, D = (y3 - y0) / ch;
                // (a four-coloured quad: its colours' average)
                int r = (q.Rgba[o] + q.Rgba[o + 4] + q.Rgba[o + 8] + q.Rgba[o + 12]) / 4, g = (q.Rgba[o + 1] + q.Rgba[o + 5] + q.Rgba[o + 9] + q.Rgba[o + 13]) / 4, b = (q.Rgba[o + 2] + q.Rgba[o + 6] + q.Rgba[o + 10] + q.Rgba[o + 14]) / 4;
                double a = q.Rgba[o + 3] / 255.0;
                string key = r + "," + g + "," + b;
                if (!tints.TryGetValue(key, out var fid))
                {
                    fid = "t" + tints.Count; tints[key] = fid;
                    defs.Append($"<filter id=\"{fid}\" color-interpolation-filters=\"sRGB\"><feColorMatrix type=\"matrix\" values=\"{F(r / 255.0)} 0 0 0 0 0 {F(g / 255.0)} 0 0 0 0 0 {F(b / 255.0)} 0 0 0 0 0 1 0\"/></filter>");
                }
                string cid = "c" + (_n++);
                defs.Append($"<clipPath id=\"{cid}\"><rect x=\"{F(u0)}\" y=\"{F(v0)}\" width=\"{F(cw)}\" height=\"{F(ch)}\"/></clipPath>");
                sb.Append($"<g transform=\"matrix({F(A)} {F(B)} {F(C)} {F(D)} {F(x0)} {F(y0)}) translate({F(-u0)} {F(-v0)})\" opacity=\"{F(a)}\"><image href=\"{atlas}\" width=\"{HockeyBatch.AtlasW}\" height=\"{HockeyBatch.AtlasH}\" clip-path=\"url(#{cid})\" filter=\"url(#{fid})\"/></g>");
            }
        }
        for (int i = 0; i <= pieces.Count; i++)
        {
            if (batches != null) foreach (var q in batches) if (q.At == i) Batch(q);
            if (i == pieces.Count) break;
            var p = pieces[i];
            if (p.Opacity <= 0) continue;
            var m = p.Transform;
            string mat = $"matrix({F(m.A)} {F(m.B)} {F(m.C)} {F(m.D)} {F(m.E)} {F(m.F)})";
            string clip = "";
            if (p.Clip != null)
            {
                string id = "clip" + (_n++);
                sb.Append($"<clipPath id=\"{id}\"><rect x=\"{F(p.Clip[0])}\" y=\"{F(p.Clip[1])}\" width=\"{F(p.Clip[2])}\" height=\"{F(p.Clip[3])}\" rx=\"{F(p.Clip[4])}\"/></clipPath>");
                clip = $"<g clip-path=\"url(#{id})\">";
            }
            if (p.Rig != null)
            {
                if (!Rigs.TryGetValue(p.Id, out var rr)) continue;
                var creature = RigHost.Svg(rr.Id);
                int a0 = creature.IndexOf('>') + 1, b0 = creature.LastIndexOf("</svg>", StringComparison.Ordinal);
                var head = creature.Substring(0, a0);
                var vbm = Regex.Match(head, "viewBox=\"([^\"]+)\"");
                string vb = vbm.Success ? vbm.Groups[1].Value : "0 0 100 100";
                var inner = Uniq(creature.Substring(a0, b0 - a0)).Replace("href=\"grain\"", "href=\"grain1024.png\"");
                sb.Append(clip).Append($"<g transform=\"{mat}\"{(p.Opacity < 1 ? $" opacity=\"{F(p.Opacity)}\"" : "")}><svg x=\"0\" y=\"0\" width=\"100\" height=\"100\" viewBox=\"{vb}\" overflow=\"visible\">{inner}</svg></g>");
                if (clip.Length > 0) sb.Append("</g>");
                continue;
            }
            string svg = p.Picture != null
                ? $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(p.W)}\" height=\"{F(p.H)}\"><image href=\"{PicFile(p.Picture)}\" x=\"0\" y=\"0\" width=\"{F(p.W)}\" height=\"{F(p.H)}\" preserveAspectRatio=\"none\"/></svg>"
                : p.Svg;
            if (string.IsNullOrEmpty(svg)) continue;
            int a = svg.IndexOf('>') + 1, b = svg.LastIndexOf("</svg>", StringComparison.Ordinal);
            var body = Uniq(svg.Substring(a, b - a));
            sb.Append(clip).Append($"<g transform=\"{mat}\"");
            if (p.Opacity < 1) sb.Append($" opacity=\"{F(p.Opacity)}\"");
            sb.Append('>').Append(body).Append("</g>");
            if (clip.Length > 0) sb.Append("</g>");
        }
        sb.Append("<defs>").Append(defs).Append("</defs></svg>");
        return sb.ToString();
    }
    static string Uniq(string body)
    {
        var pre = "q" + (_n++) + "-";
        body = body.Replace("id=\"", "id=\"" + pre).Replace("href=\"#", "href=\"#" + pre).Replace("url(#", "url(#" + pre);
        return Regex.Replace(body, "href=\"([A-Z][A-Za-z]+/[^\"#:]+)\"", m => { var f = PicFile(m.Groups[1].Value); return f != null ? "href=\"" + f + "\"" : m.Value; });
    }

    static (int, int) StillSizeOf(string key)
    {
        var f = Path.Combine(Res, "Characters/still/" + key + ".png.bytes");
        if (!File.Exists(f)) return (300, 330);
        var b = new byte[24]; using (var s = File.OpenRead(f)) s.Read(b, 0, 24);
        return ((b[16] << 24) | (b[17] << 16) | (b[18] << 8) | b[19], (b[20] << 24) | (b[21] << 16) | (b[22] << 8) | b[23]);
    }

    // ---- a frame's garbage and time (after the pieces are all made: a match well under way) ---------------------------------
    static int Alloc()
    {
        BootRig();
        double now = 1000;
        var v = new HockeyFlowView(W, H, new[] { "mittens" }, () => now) { StillSize = StillSizeOf };
        var g = v.Play; var sim = g.Sim; g.TestDt = 1.0 / 60;
        foreach (var rv in new[] { "mittens", "tutti" })
        {
            v.TestGo(HockeyFlowView.Page.Start); g.ToMenu(); g.PickRival(rv);
            for (int i = 0; i < 10; i++) { now += 16.7; SyncRigs(v.Pieces()); }
            sim.Rnd = Lcg(7); v.TestPlay();
            int f = 0;
            void Frames(int n, bool rig)
            {
                for (int i = 0; i < n; i++)
                {
                    Bot(sim, f++); now += 1000.0 / 60;
                    var p = v.Pieces();
                    if (rig) { SyncRigs(p); RigHost.Frame(1000.0 / 60); g.Rig.Frame(g.RigA, g.RigB); }
                }
            }
            Frames(60 * 40, true);   // (40 s: goals, the crowd's moods, the marquee's words all drawn once)
            long a0 = GC.GetAllocatedBytesForCurrentThread();
            var sw = System.Diagnostics.Stopwatch.StartNew();
            Frames(60 * 20, false);
            sw.Stop();
            long a1 = GC.GetAllocatedBytesForCurrentThread();
            Frames(60 * 2, true);
            long r0 = GC.GetAllocatedBytesForCurrentThread(); var sw2 = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < 600; i++) g.Rig.Frame(g.RigA, g.RigB);
            sw2.Stop(); long r1 = GC.GetAllocatedBytesForCurrentThread();
            Console.WriteLine($"{rv}: {sim.Sc[0]}-{sim.Sc[1]}; pieces + quads: {(a1 - a0) / 1200.0:0.#} bytes a frame (a goal redraws the scoreboard: a few KB each), {sw.Elapsed.TotalMilliseconds / 1200:0.###} ms a frame (PC); " +
                $"the rival's trip (HockeyRig.Frame, no rig step): {(r1 - r0) / 600.0:0.#} bytes, {sw2.Elapsed.TotalMilliseconds / 600:0.###} ms; quads {g.Back1.N}+{g.Back2.N}+{g.Conf.N}+{g.Leds.N}");
        }
        return 0;
    }

    // ---- the shots -------------------------------------------------------------------------------------------------------
    static int Shots(string dir)
    {
        BootRig();
        Directory.CreateDirectory(dir);
        double now = 1000;
        string rec = "";
        var fun = new Dictionary<string, double>(); int coins = 0;
        var squad = new[] { "mittens", "pina", "frybo", "kiwi", "bao" };
        var v = new HockeyFlowView(W, H, squad, () => now)
        {
            StillSize = StillSizeOf, LoadRecord = () => rec, SaveRecord = s => rec = s,
            RaiseFun = (k, d) => fun[k] = (fun.TryGetValue(k, out var f) ? f : 0) + d, Coins = c => coins += c,
        };
        var g = v.Play; var sim = g.Sim;
        g.TestDt = 1.0 / 60;   // (exactly the sketch's frame, as sketch-shots.mjs plays it)
        int frame = 0; bool bot = false;
        void Step()
        {
            if (bot && sim.Now != HockeySim.St.Menu) { Bot(sim, frame); frame++; }
            now += 1000.0 / 60;
            var p = v.Pieces(); SyncRigs(p); RigHost.Frame(1000.0 / 60);
            g.Rig.Frame(g.RigA, g.RigB);
        }
        void Run(double ms) { for (double t = 0; t < ms; t += 1000.0 / 60) Step(); }
        void Shot(string name, double ms = 0)
        {
            Run(ms);
            now += 1000.0 / 60;
            if (bot && sim.Now != HockeySim.St.Menu) { Bot(sim, frame); frame++; }
            var pieces = v.Pieces(); SyncRigs(pieces);
            File.WriteAllText(Path.Combine(dir, name + ".svg"), Compose(pieces, g.Batches, W, H));
            RigHost.Frame(1000.0 / 60); g.Rig.Frame(g.RigA, g.RigB);
            Console.WriteLine($"shot {name}: {pieces.Count} pieces, quads {g.Back1.N}+{g.Back2.N}+{g.Conf.N}+{g.Leds.N}, {sim.Now} {sim.Sc[0]}-{sim.Sc[1]}, frame {frame}, paw W {(g.Rig.HasW ? F(g.Rig.W[2]) + "," + F(g.Rig.W[3]) : "none")}, arms stripped {g.Rig.Stripped}");
        }
        void Match(string rival, double seed)
        {
            v.TestGo(HockeyFlowView.Page.Start); g.ToMenu();   // (MENU: the last match left)
            g.PickRival(rival); Run(100);
            sim.Rnd = Lcg(seed); frame = 0; bot = true;
            v.TestPlay();
        }
        bool Until(Func<bool> c, int max = 60 * 600) { for (int i = 0; i < max; i++) { if (c()) return true; Step(); } return false; }

        // 1. the first card; HOW TO PLAY
        Shot("01-start", 1500);
        v.TestGo(HockeyFlowView.Page.How); Shot("02-how", 100);
        // 2. a match against Mittens (the seed and finger as sketch-shots.mjs): the 3-2-1, a rally, the first goal, the pause card
        Match("mittens", 11);
        Shot("03-count", 1200);
        Shot("04-rally", 2400);
        Until(() => sim.Now == HockeySim.St.Goal);
        Shot("05-goal", 300);
        Until(() => sim.Now == HockeySim.St.Play);
        Until(() => sim.Now == HockeySim.St.Goal && sim.LastScorer == 1);
        Shot("06-their-goal", 500);
        g.Pause(); Shot("07-pause"); g.Resume();
        // 3. to the end: the result
        Until(() => v.Now == HockeyFlowView.Page.End);
        Shot("08-result", 400);
        // 4. Tutti and Ribbit, a rally each
        Match("tutti", 53); Shot("09-tutti", 5500);
        Match("ribbit", 41); Shot("10-ribbit", 5500);
        Match("peachy", 37); Shot("11-peachy", 5500);
        Match("bao", 23); Shot("12-bao", 5500);
        Console.WriteLine("record: " + rec + "; coins " + coins + "; fun " + string.Join(", ", fun));
        return 0;
    }
}
