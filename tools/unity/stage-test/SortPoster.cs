// The Game Park card's scene for Squish Sort with the app's live rigs (2026-12-19): sort-test's `poster` (Poster.cs,
// PosterScene: the level played to its moment, its HUD left out, cut to the card's shape) with the level's rig calls
// going to the compiled sort page (Creatures/RigStage) on the rig's clock, as SortGame does in Unity (SortLevelCheck.cs),
// the rigs drawn over the scene as Creatures/StageView draws them, in the border look the app gives them (config/roster's
// look 3 since 2026-11-26, Creatures/Js/RigLooks, on the creatures with look pictures: Resources/Chests/looks.json). The
// rig is booted from the app's own bundle (Resources/Rig/files.bytes, as App/RigBoot and park-games' RigSupport).
//   dotnet run -c Release --project tools/unity/stage-test -- sortposter <out.png> [lv=10 seed=1 home=2 fresh=1 drag=0.7 ...]
//   (the options: sort-test/Poster.cs PosterScene.Opts)
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using SquishSquad.Anim;
using SquishSquad.Creatures;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Sort;
using SquishSquad.Ui;
using SquishSquad.Vector;

static class SortPoster
{
    const int SS = 2;

    static void Boot()
    {
        using (var gz = new System.IO.Compression.GZipStream(File.OpenRead(Program.Res("Rig/files.bytes")), System.IO.Compression.CompressionMode.Decompress))
        {
            var bundle = System.Text.Json.Nodes.JsonNode.Parse(gz).AsObject();
            if (!RigHost.Boot(p => bundle.TryGetPropertyValue(p, out var v) && v != null ? v.GetValue<string>() : null)) throw new Exception(string.Join("\n", RigHost.BootErrors));
        }
    }

    public static int Run(string[] all)
    {
        string outPng = all[1];
        var o = PosterScene.Opts.Parse(all.Skip(2));
        UiFont.ReadJson = n => File.ReadAllText(Program.Res("Fonts/" + n + ".json"));
        UiFont.ParseJson = j => JsonSerializer.Deserialize<UiFontData>(j, new JsonSerializerOptions { IncludeFields = true });
        var errors = new List<string>();
        Rt.OnHostError = e => { if (errors.Count < 20) errors.Add(e.ToString()); };
        // the app's border look: config/roster's (3), on the creatures that have look pictures
        var looks = JsonDocument.Parse(File.ReadAllText(Program.Res("Chests/looks.json"))).RootElement.GetProperty("looks").EnumerateArray().Select(e => e.GetString()).ToList();
        RigLooks.KeysOf = () => looks;
        RigLooks.Set(3, null);
        Boot();
        var stage = new RigStage("sort");
        for (int i = 0; i < 600 && !stage.Ready; i++) RigHost.Frame(16);
        if (!stage.Ready) { Console.WriteLine("the sort page never came up"); return 2; }
        stage.Messages();

        var (level, tk) = PosterScene.Make(o, PosterScene.Only(PosterScene.Data(), o.Keys));
        stage.Size(level.StageW, level.StageH);
        level.Rig = (fn, args) => { if (!stage.Call(fn, args)) Console.WriteLine($"  (no call {fn})"); };
        level.Start();
        level.Update();
        bool cast = false;
        void Step(double to)
        {
            while (tk.Now < to)
            {
                tk.Tick(Math.Min(tk.Now + 16, to));
                RigHost.Frame(16);
                foreach (var m in stage.Messages())
                {
                    var type = m["type"] as string;
                    if (type == "ready") level.RigReady();
                    else if (type == "cast") { bool ok = m.TryGetValue("ok", out var ov) && ov is bool b && b; cast |= ok; level.RigCast(m.TryGetValue("tag", out var tg) ? tg as string : null, ok); }
                }
                level.Update();
            }
        }
        if (!PosterScene.Play(level, tk, o, Step)) return 1;
        Console.WriteLine($"lv {o.Lv}: {level.Spec.Rows}x{level.Spec.Cols}; phase {level.Phase}, rigs {(level.RigLive ? "live" : cast ? "cast but not live" : "not drawn")} at {tk.Now:0} ms");
        foreach (var e in errors) Console.Error.WriteLine("[host error] " + e);

        var view = PosterScene.View(o, level);
        int W = PosterScene.OutW, H = PosterScene.OutH;
        string bg = File.ReadAllText(Program.Res("Sort/bg.xml"));
        var px = Render.Draw(bg, PosterScene.Scene(level), new SquishSquad.Ui.Blitz.ICardView[0], W, H, view: view);
        // the rigs over it, as StageView draws them (bottom to top by z, each one's floor shadow before it), cut to the
        // board's clip
        double k = W / view.w;
        var area = Affine.ScaleBy(k, k) * Affine.Translate(-view.x, -view.y) * Affine.Translate(SortLevel.AreaX, 0);
        var (items, clip) = stage.ReadWithClip();
        double cl = clip == null ? double.NegativeInfinity : area.Apply(new Vec2(clip.Value.left, 0)).X, cr = clip == null ? double.PositiveInfinity : area.Apply(new Vec2(clip.Value.right, 0)).X;
        var draw = new List<(double z, int dom, RigStage.Item it, bool shadow)>();
        foreach (var it in items) { draw.Add((it.Z, it.Index * 2 + 1, it, false)); if (it.HasShadow) draw.Add((it.ShadowZ, it.Index * 2, it, true)); }
        draw.Sort((p, q) => p.z != q.z ? p.z.CompareTo(q.z) : p.dom.CompareTo(q.dom));
        // (the rigs' fabric grain: Creatures/grain-tile, 128 px, 8 x 8 over the pattern's 1024 px, as Unity's CreatureView
        // fills it)
        var load = ReferenceRaster.LoadImage;
        var tile = load("Creatures/grain-tile");
        float[] grain = null;
        if (tile.Item3 != null)
        {
            grain = new float[1024 * 1024 * 4];
            for (int y = 0; y < 1024; y++) for (int x = 0; x < 1024; x++) for (int c = 0; c < 4; c++) grain[(y * 1024 + x) * 4 + c] = tile.Item3[((y % tile.Item2) * tile.Item1 + x % tile.Item1) * 4 + c];
        }
        ReferenceRaster.LoadImage = href => href == "grain" ? (grain != null ? (1024, 1024, grain) : (0, 0, null)) : load(href);
        int drawn = 0;
        foreach (var (_, _, it, shadow) in draw)
        {
            double op = shadow ? it.ShadowOpacity : it.Opacity;
            if (op <= 0) continue;
            SvgScene scene;
            if (shadow) scene = SvgScene.Compile(SvgMarkup.Parse(Program.SHADOW), 100, 100, area * it.ShadowBox);
            else
            {
                var tree = new StageRig(it.Host, 0).TreeAt(0);
                if (tree == null) continue;
                scene = SvgScene.Compile(tree, 100, 100, area * it.Box, href => { var i = ReferenceRaster.LoadImage(href); return i.Item3 == null ? ((int, int)?)null : (i.Item1, i.Item2); });
                drawn++;
            }
            var b = ReferenceRaster.Render(scene, W, H, SS);
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    if (x + 0.5 < cl || x + 0.5 > cr) continue;
                    float r = 0, gg = 0, bl = 0, al = 0;
                    for (int sy = 0; sy < SS; sy++)
                        for (int sx = 0; sx < SS; sx++) { int i = ((y * SS + sy) * W * SS + x * SS + sx) * 4; r += b.P[i]; gg += b.P[i + 1]; bl += b.P[i + 2]; al += b.P[i + 3]; }
                    float f = (float)op / (SS * SS); al *= f; if (al <= 0) continue;
                    int q = (y * W + x) * 4;
                    px[q] = (byte)Math.Round(Math.Min(255, r * f * 255 + px[q] * (1 - al)));
                    px[q + 1] = (byte)Math.Round(Math.Min(255, gg * f * 255 + px[q + 1] * (1 - al)));
                    px[q + 2] = (byte)Math.Round(Math.Min(255, bl * f * 255 + px[q + 2] * (1 - al)));
                }
        }
        ReferenceRaster.LoadImage = load;
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outPng)));
        Png.Write(outPng, W, H, px);
        Console.WriteLine($"  {drawn} rigs; view {view.x:0.#},{view.y:0.#} {view.w:0.#} dp -> {outPng}");
        return 0;
    }
}
