// dotnet build tools/unity/hop-poster -c Release
// dotnet run --no-build -c Release --project tools/unity/hop-poster -- <out.png> [options]
//   --level N         the level (default 85: the Dance Room, the night club, a 6 x 6 floor with three friends)
//   --hops N          how many hops of the level's own solution are made first (default 3)
//   --into MS         how far into the next hop the picture is taken (default 150: the hopper in the air; 0: standing)
//   --cast a,b,c,...  the hopper, then the friends on the board's friend cells in reading order (default
//                     mittens,pina,pip,boba: mittens the hopper, pip the one from outside the three groups)
//   --zoom Z          the cut's width over the screen's (default 1.1: the floor a little closer, from the bottom)
//   --look N          the creatures' border look (Creatures/Js/RigLooks; default: the app's default)
//   --full            the whole screen with the HUD on, to compare
// Squish Hop's Game Park card picture: a real level played from the Unity code (Games/Hop/HopLevel, as hop-test builds it)
// on a 16:9 phone (832 x 469 dp, a little wider so the board's area is in the middle of the cut), its characters the app's
// live rigs (tools/rig/hop.html in the rig's realm, Creatures/RigStage; both clocks stepped together 16 ms at a time, as
// HopGame does and stage-test's HopLevelCheck checks), the hopper part way along the level's solution and in the air on
// the next hop. No HUD: only the room, the dance floor and the squishies (the HUD columns, the buttons, the banner and
// the effects over it, the hint's glow and the friends' order chips are left out). Written at the Game Park card's
// window (1268 x 715) x 2 = 2536 x 1430 px with the reference rasteriser: the room's layers as one SVG, then each rig's
// frame (StageRig's tree) and the page's floor shadows over it in the page's z order, as Creatures/StageView draws them.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using SquishSquad.Anim;
using SquishSquad.Creatures;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Hop;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Vector;

static class HopPoster
{
    // the card's window (Game Park's 1268 x 715), drawn at twice its size
    const int OUT_W = 2536, OUT_H = 1430;
    const int SS = 2;

    static int Main(string[] args) => RigThread.Run(() => Run(args));

    static int Run(string[] args)
    {
        var a = args.ToList();
        string Opt(string name, string def) { int i = a.IndexOf(name); if (i < 0 || i + 1 >= a.Count) return def; var v = a[i + 1]; a.RemoveRange(i, 2); return v; }
        bool full = a.Remove("--full");
        int lv = int.Parse(Opt("--level", "85"));
        int hops = int.Parse(Opt("--hops", "3"));
        double into = double.Parse(Opt("--into", "150"), CultureInfo.InvariantCulture);
        double zoom = double.Parse(Opt("--zoom", "1.1"), CultureInfo.InvariantCulture);
        string lookArg = Opt("--look", null);
        var keys = Opt("--cast", "mittens,pina,pip,boba").Split(',');
        string outPng = a.Count > 0 ? a[0] : "hop.png";

        var opts = new JsonSerializerOptions { IncludeFields = true };
        UiFont.ReadJson = n => File.ReadAllText(Program.Res("Fonts/" + n + ".json"));
        UiFont.ParseJson = j => JsonSerializer.Deserialize<UiFontData>(j, opts);
        HopLevel.LoadXml = n => File.ReadAllText(Program.Res("Hop/" + n + ".xml"));
        Card.LoadXml = n => File.ReadAllText(Program.Res("Cards/" + n + ".xml"));
        Fx.LikeWeb = true;
        HopLevel.PixelSnap = 0;   // (no phone's pixels to snap the room's pictures to)
        HopArt.HasStill = k => File.Exists(Program.Res("Characters/still/" + k + ".png.bytes"));
        Program.OutDir = Path.Combine(Path.GetTempPath(), "hop-poster-planes");
        Directory.CreateDirectory(Program.OutDir);

        // the rig, booted from the app's bundle (Resources/Rig/files.bytes) as the park games' tests do; the border looks
        // as the app gives them (Screens/Common/RosterConfig: only the creatures with look pictures)
        var lookKeys = JsonDocument.Parse(File.ReadAllText(Program.Res("Chests/looks.json"))).RootElement.GetProperty("looks").EnumerateArray().Select(e => e.GetString()).ToList();
        RigLooks.KeysOf = () => lookKeys;
        RigLooks.Set(lookArg != null ? int.Parse(lookArg) : RigLooks.Default, null);
        using (var gz = new System.IO.Compression.GZipStream(File.OpenRead(Program.Res("Rig/files.bytes")), System.IO.Compression.CompressionMode.Decompress))
        {
            var bundle = System.Text.Json.Nodes.JsonNode.Parse(gz).AsObject();
            if (!RigHost.Boot(p => bundle.TryGetPropertyValue(p, out var v) && v != null ? v.GetValue<string>() : null)) { Console.Error.WriteLine(string.Join("\n", RigHost.BootErrors)); return 2; }
        }
        RigHost.Unguard();

        // the screen: a 16:9 phone, as wide again as the HUD's left column is wider than its right, so that the board's
        // area is the middle of the cut
        var spec = Levels.LevelSpec(lv);
        float leftW = HopHud.LeftW(false, spec.Beats, spec.Board.Friends.Length), rightW = 138;
        float SH = 832f * OUT_H / OUT_W, SW = 832 + Math.Max(0, leftW - rightW);
        var stage = new RigStage("hop");
        for (int i = 0; i < 600 && !stage.Ready; i++) RigHost.Frame(16);
        if (!stage.Ready) { Console.Error.WriteLine("the hop page never came up"); return 2; }
        stage.Messages();
        stage.Size(SW, SH);

        // the cast: the hopper and the friends, dealt so that friend k stands on the k-th friend cell (FriendsOf shuffles
        // the player's own by the level's seed: the same shuffle undone here)
        var all = Program.LoadCast();
        HopSquishy Get(string k) => all.FirstOrDefault(c => c.Key == k) ?? throw new ArgumentException("no " + k + " in Hop's cast");
        int nf = spec.Board.Friends.Length;
        var want = keys.Skip(1).Select(Get).ToList();
        if (want.Count < nf) throw new ArgumentException($"level {lv} has {nf} friends: give {nf} after the hopper");
        var dummies = Enumerable.Range(0, nf).Select(i => new HopSquishy { Id = "d" + i, Key = "d" + i, Mine = true }).ToList();
        var dealt = HopRoster.FriendsOf(dummies, null, nf, lv);
        var arranged = new HopSquishy[nf];
        for (int k = 0; k < nf; k++) arranged[int.Parse(dealt[k].Id.Substring(1))] = want[k];
        var cast = new List<HopSquishy> { Get(keys[0]) };
        cast.AddRange(arranged);

        // the player: owns the cast (FriendsOf takes the player's own first), the hopper on the Lobby, every twist's intro
        // met and the levels before this one won (no intro card, no star gate)
        var best = new Dictionary<string, object>();
        for (int i = 1; i < lv; i++) best[i.ToString()] = 3.0;
        var intro = new Dictionary<string, object>();
        foreach (var t in Levels.TWIST_LIST) intro[t.Key] = true;
        var profile = new Dictionary<string, object>
        {
            ["coins"] = 100.0, ["gems"] = 600.0, ["ownedIds"] = cast.Select(c => (object)c.Id).ToList(),
            ["lobby"] = new Dictionary<string, object> { ["sel"] = cast[0].Id },
            ["hop"] = new Dictionary<string, object> { ["seen"] = true, ["lv"] = (double)lv, ["best"] = best, ["intro"] = intro },
        };
        var tk = new Ticker(0);
        Ticker.Default = tk;
        var level = new HopLevel(SW, SH, lv, cast, profile, tk, false, null, (fn, args2) => { if (!stage.Call(fn, args2)) Console.WriteLine($"  (no call {fn})"); });
        level.Update();
        void Step(double ms)
        {
            double until = tk.Now + ms;
            while (tk.Now < until)
            {
                tk.Tick(Math.Min(tk.Now + 16, until));
                RigHost.Frame(16);
                foreach (var m in stage.Messages())
                {
                    var type = m["type"] as string;
                    if (type == "ready") level.RigReady();
                    else if (type == "cast") level.RigCast(m.TryGetValue("tag", out var t) ? t as string : null, m.TryGetValue("ok", out var o) && o is bool b && b);
                    else if (type == "error") Console.Error.WriteLine("  rig page: " + (m.TryGetValue("message", out var msg) ? msg : "?"));
                }
                level.Update();
            }
        }
        Step(2500);
        Console.WriteLine($"level {lv} ({spec.Room}, {spec.Board.W} x {spec.Board.H}, {nf} friends), phase {level.Phase}, rigs {(level.RigsOn ? "on" : "off")}, intro card {(level.IntroUp ? "up" : "down")}");
        var sol = spec.Sol;
        for (int i = 0; i < Math.Min(hops, sol.Length); i++) { level.HopDir(sol[i]); Step(900); }
        if (hops < sol.Length && into > 0) { level.HopDir(sol[hops]); Step(into); }
        level.Update();
        Console.WriteLine($"after {hops} hops (+{into} ms): phase {level.Phase}, on cell {level.HopperCell}, rigs {(level.RigsOn ? "on" : "off")}");

        // no HUD: everything from the rigs' order up (the banner, the effects, the order chips, the HUD columns, the
        // buttons, the cards, the room switch's flash), the hint's glow; the ★ without its count of cushions left (its chip:
        // HopArt.GoalStar's drawing without it, the ★ still shut)
        if (!full)
            foreach (var l in level.Layers)
            {
                if (l.Order >= level.RigOrder || l.Name.StartsWith("glow ") || l.Name.StartsWith("order chip ")) l.Visible = false;
                if (l.Name == "goal star" && l.Markup != null) l.Svg(new UiSvg(l.W, l.H).Raw(HopArt.StarAt(0, 0, l.W, true)).Markup, l.W, l.H, l.Margin);
            }
        string svg = Program.Screen(level);

        // the cut: the card's shape, `zoom` of the screen's width, round the board's area, from the bottom
        double cw = (SW - Math.Max(0, leftW - rightW)) / zoom, ch = cw * OUT_H / OUT_W;
        double cx = level.LeftW + level.AreaW / 2 - cw / 2, cy = SH - ch;
        int W = OUT_W, H = OUT_H;
        if (full) { cx = 0; cy = 0; cw = SW; ch = SH; W = (int)Math.Round(SW * 3); H = (int)Math.Round(SH * 3); }
        var view = Affine.ScaleBy(W / cw, H / ch) * Affine.Translate(-cx, -cy);
        int a0 = svg.IndexOf('>');
        string screenHead = "width=\"832\" height=\"384\" viewBox=\"0 0 832 384\"";
        svg = svg.Substring(0, a0).Replace(screenHead, $"width=\"{W}\" height=\"{H}\" viewBox=\"{F(cx)} {F(cy)} {F(cw)} {F(ch)}\"") + svg.Substring(a0);
        File.WriteAllText(Path.ChangeExtension(outPng, ".svg"), svg);

        ReferenceRaster.LoadImage = Load;
        var canvas = ReferenceRaster.Render(SvgScene.Compile(SvgMarkup.Parse(svg), W, H, Affine.Identity, Size), W, H, SS);

        // the squishies over it, as StageView draws them: by z, then the page's order, each one's floor shadow before it
        var items = stage.Read();
        var draw = new List<(double z, int dom, RigStage.Item it, bool shadow)>();
        foreach (var it in items) { draw.Add((it.Z, it.Index * 2 + 1, it, false)); if (it.HasShadow) draw.Add((it.ShadowZ, it.Index * 2, it, true)); }
        draw.Sort((p, q) => p.z != q.z ? p.z.CompareTo(q.z) : p.dom.CompareTo(q.dom));
        foreach (var it in items) Console.WriteLine($"  {it.Id} {it.Key}: opacity {it.Opacity:0.##}, z {it.Z}, feet ({F(it.Box.Apply(new Vec2(50, 100)).X)}, {F(it.Box.Apply(new Vec2(50, 100)).Y)}) dp");
        foreach (var (_, _, it, shadow) in draw)
        {
            if (shadow) { Over(canvas, W, H, SvgMarkup.Parse(SHADOW), view * it.ShadowBox, it.ShadowOpacity); continue; }
            var tree = new StageRig(it.Host, 0).TreeAt(0);
            if (tree == null) { Console.WriteLine($"  ({it.Key}: no frame)"); continue; }
            Over(canvas, W, H, tree, view * it.Box, it.Opacity);
        }
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outPng)));
        Png.Write(outPng, W, H, ReferenceRaster.Resolve(canvas, SS, W, H));
        Console.WriteLine($"-> {outPng} ({W} x {H} px: {F(cx)}, {F(cy)}, {F(cw)} x {F(ch)} dp of the {F(SW)} x {F(SH)} dp screen)");
        return 0;
    }

    // one rig (or shadow) in its 0-100 box placed by `m`, drawn over the canvas: only the part of the screen round its box
    // (a stretch or raised arms reach past it: StageView's room above and at the sides)
    static void Over(ReferenceRaster.Buffer canvas, int W, int H, SvgNode tree, Affine m, double opacity)
    {
        if (opacity <= 0) return;
        double x0 = double.MaxValue, y0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue;
        foreach (var (u, v) in new[] { (-40.0, -60.0), (140.0, -60.0), (-40.0, 140.0), (140.0, 140.0) })
        {
            var p = m.Apply(new Vec2(u, v));
            x0 = Math.Min(x0, p.X); y0 = Math.Min(y0, p.Y); x1 = Math.Max(x1, p.X); y1 = Math.Max(y1, p.Y);
        }
        int bx = Math.Max(0, (int)Math.Floor(x0)), by = Math.Max(0, (int)Math.Floor(y0));
        int bw = Math.Min(W, (int)Math.Ceiling(x1)) - bx, bh = Math.Min(H, (int)Math.Ceiling(y1)) - by;
        if (bw <= 0 || bh <= 0) return;
        var sc = SvgScene.Compile(tree, 100, 100, Affine.Translate(-bx, -by) * m, Size);
        var b = ReferenceRaster.Render(sc, bw, bh, SS);
        float o = (float)opacity;
        int cw = W * SS;
        for (int y = 0; y < bh * SS; y++)
            for (int x = 0; x < bw * SS; x++)
            {
                int i = (y * bw * SS + x) * 4;
                float sa = b.P[i + 3] * o; if (sa <= 0) continue;
                int j = ((by * SS + y) * cw + bx * SS + x) * 4;
                float k = 1 - sa;
                canvas.P[j] = b.P[i] * o + canvas.P[j] * k; canvas.P[j + 1] = b.P[i + 1] * o + canvas.P[j + 1] * k;
                canvas.P[j + 2] = b.P[i + 2] * o + canvas.P[j + 2] * k; canvas.P[j + 3] = sa + canvas.P[j + 3] * k;
            }
    }

    // hop-test's pictures, and the rigs' fabric tile ("grain": CreatureView's 128 px tile over the 1024 px pattern)
    static readonly Dictionary<string, (int, int, float[])> Images = new Dictionary<string, (int, int, float[])>();
    static (int, int, float[]) Load(string href)
    {
        if (Images.TryGetValue(href, out var c)) return c;
        var f = href == "grain" ? Program.Res("Creatures/grain-tile.png")
            : href.StartsWith("still:") ? Program.Res("Characters/still/" + href.Substring(6) + ".png.bytes") : href.StartsWith("/") ? href + ".png" : Program.Res(href + ".png");
        if (!File.Exists(f)) { Console.WriteLine($"  (no picture {href})"); return Images[href] = (0, 0, null); }
        var (w, h, rgba) = Png.Read(f);
        var px = new float[w * h * 4];
        for (int i = 0; i < px.Length; i++) px[i] = rgba[i] / 255f;
        return Images[href] = (w, h, px);
    }
    static (int, int)? Size(string href) { var i = Load(href); return i.Item3 == null ? ((int, int)?)null : (i.Item1, i.Item2); }

    static string F(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);

    const string SHADOW = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\" viewBox=\"0 0 100 100\"><defs><radialGradient id=\"sh\" cx=\"50\" cy=\"50\" r=\"50\" gradientUnits=\"userSpaceOnUse\"><stop offset=\"0\" stop-color=\"#6a1b9a\" stop-opacity=\"0.34\"/><stop offset=\"0.55\" stop-color=\"#6a1b9a\" stop-opacity=\"0.2\"/><stop offset=\"1\" stop-color=\"#6a1b9a\" stop-opacity=\"0\"/></radialGradient></defs><circle cx=\"50\" cy=\"50\" r=\"50\" fill=\"url(#sh)\"/></svg>";
}
