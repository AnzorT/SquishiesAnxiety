// Shh! Sleepover off Unity (unity/Assets/Scripts/Games/Sleep): the game and its pages drawn from the Unity code, the
// squishies and Mama Paws on the compiled rig (Creatures/Js: as Unity draws them), each frame's pieces composed as one SVG
// (tools/unity/feed-test's way) for Chrome to draw (frames.mjs).
//   dotnet run -c Release --project tools/unity/bedroom-test -- play <dir> [0 easy | 1 medium | 2 hard | 10 Blitz] [keys,comma] [energy,comma]
//        a night (or a Blitz run, its gates passed at once) played by a careful player (holds, lets go when the handle
//        turns): <dir>/f-NNNN.svg every 33 ms
//   dotnet run -c Release --project tools/unity/bedroom-test -- shots <dir>
//        the flow's pages and moments of the game, one SVG each (<dir>/<name>.svg)
//   dotnet run -c Release --project tools/unity/bedroom-test -- gather <dir>
//        the house's GATHER THE SQUAD page (House/View/HouseGatherView.cs): checked by its taps, and drawn (Gather.cs)
//   dotnet run -c Release --project tools/unity/bedroom-test -- twists <dir> [nights, comma: 1-10]
//        Blitz's twist pictures, three a night: its new thing at its moments in the game, cropped, with signs
//        (<dir>/twist-NN-a|b|c.svg, 704 x 563 px); then `node tools/unity/bedroom-test/twists.mjs <dir>` draws them into
//        Resources/Sleep/twist-NN-a|b|c.jpg
//   node tools/unity/bedroom-test/frames.mjs <dir> [scale]      draws them (PNG) and, for play, makes play.mp4
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Sleep;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

static partial class Program
{
    public static readonly string Repo = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../.."));
    public static string Res => Path.Combine(Repo, "unity/Assets/Resources");
    public const float W = 832, H = 384;

    static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture; CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        var opts = new System.Text.Json.JsonSerializerOptions { IncludeFields = true };
        UiFont.ReadJson = n => File.ReadAllText(Path.Combine(Res, "Fonts", n + ".json"));
        UiFont.ParseJson = j => System.Text.Json.JsonSerializer.Deserialize<UiFontData>(j, opts);
        Setup();
        string cmd = args.Length > 0 ? args[0] : "shots";
        switch (cmd)
        {
            case "play":
                return RigThread.Run(() => PlayVideo(args[1], args.Length > 2 ? int.Parse(args[2]) : 0, args.Length > 3 ? args[3].Split(',') : null, args.Length > 4 ? args[4].Split(',').Select(double.Parse).ToArray() : null));
            case "shots":
                return RigThread.Run(() => Shots(args.Length > 1 ? args[1] : Path.Combine(Repo, "webgame/test/out/bedroom")));
            case "twists":
                return RigThread.Run(() => TwistShots(args.Length > 1 ? args[1] : Path.Combine(Repo, "webgame/test/out/bedroom-twists"), args.Length > 2 ? args[2].Split(',').Select(t => int.Parse(t) - 1).ToArray() : null));
            case "scenes": return RigThread.Run(() => Scenes(args[1], args.Length > 2 ? args[2].Split(',') : null));
            case "button": return ButtonShots(args[1], args[2]);
            case "needs": return RigThread.Run(() => NeedShots(args[1], args[2]));
            case "bathmoves": return RigThread.Run(() => BathMoves(args[1]));
            case "bathmock": return RigThread.Run(() => BathMock(args[1]));
            case "gather": return GatherShots(args[1]);
            case "bathart": return BathArt(args[1]);
            case "minute": return RigThread.Run(() => Minute(args[1], args.Length > 2 ? double.Parse(args[2], CultureInfo.InvariantCulture) : 60));   // (Video.cs)
            case "beds": return RigThread.Run(() => Beds(args[1], args.Length > 2 ? args[2].Split(',') : null));
            case "solo": return RigThread.Run(() => SoloNight(args[1], args.Length > 2 ? args[2] : "mittens", args.Length > 3 ? double.Parse(args[3], CultureInfo.InvariantCulture) : 14));
            case "moves": return RigThread.Run(() => PartyMoves(args[1], args.Length > 2 ? args[2] : "mittens"));
            case "pillow": return RigThread.Run(() => PillowOne(args.Length > 1 ? args[1] : null));
            case "counts": return RigThread.Run(() => Counts(args[1], args[2]));
            case "breaks": return RigThread.Run(() => Breaks(args[1], args.Length > 2 ? args[2] : "mittens"));
            case "fight": return RigThread.Run(() => Fight(args[1], args.Length > 2 ? args[2] : "bao"));
            case "squad": return RigThread.Run(() => Squad(args[1], args.Length > 2 ? int.Parse(args[2]) : 7));
            case "party": return RigThread.Run(() => Party(args[1], args[2], args.Length > 3 ? double.Parse(args[3], CultureInfo.InvariantCulture) : 12));
            case "tutvideo": return RigThread.Run(() => TutVideo(args[1]));
            default: Console.WriteLine("play <dir> [level] [keys] | shots <dir> | twists <dir> | button <room.png> <dir>"); return 2;
        }
    }

    static partial void Setup();

    // ---- the compiled rig ----------------------------------------------------------------------------------------------
    static bool _booted;
    public static void BootRig()
    {
        if (_booted) return;
        using (var gz = new System.IO.Compression.GZipStream(File.OpenRead(Path.Combine(Res, "Rig/files.bytes")), System.IO.Compression.CompressionMode.Decompress))
        {
            var bundle = System.Text.Json.Nodes.JsonNode.Parse(gz).AsObject();
            if (!RigHost.Boot(p => bundle.TryGetPropertyValue(p, out var v) && v != null ? v.GetValue<string>() : null)) throw new Exception(string.Join("\n", RigHost.BootErrors));
        }
        RigHost.Unguard();
        _booted = true;
    }

    // the rigs the pieces ask for (by the piece's id), as ScreenHost does in Unity: mounted once, their move, ext and
    // hugged pillow given whenever the piece's numbers change
    sealed class Mounted { public int Id; public string Key; public int Move = -1, Ext = -1, Hug; }
    static readonly Dictionary<string, Mounted> Rigs = new Dictionary<string, Mounted>();
    public static void SyncRigs(List<ScreenPiece> pieces)
    {
        foreach (var p in pieces)
        {
            if (p.Rig == null) continue;
            if (!Rigs.TryGetValue(p.Id, out var m) || m.Key != p.Rig.Key)
            {
                m = new Mounted { Id = RigHost.Mount(p.Rig.Key), Key = p.Rig.Key };
                Rigs[p.Id] = m;
                RigHost.Fidgets(m.Id, false);   // (SlotCreature's: the screen decides)
                for (int i = 0; i < 10; i++) RigHost.Frame(16);
            }
            if (m.Move != p.Rig.MoveSeq) { m.Move = p.Rig.MoveSeq; RigHost.Native("playMove", m.Id, m.Key, p.Rig.Move); }
            if (m.Ext != p.Rig.ExtSeq) { m.Ext = p.Rig.ExtSeq; RigHost.Ext(m.Id, p.Rig.Ext); }
            if (m.Hug != p.Rig.HugSeq) { m.Hug = p.Rig.HugSeq; RigHost.Hug(m.Id, p.Rig.Hug); }
        }
    }
    public static void ResetRigs() => Rigs.Clear();

    // ---- one SVG a frame -----------------------------------------------------------------------------------------------
    static string F(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
    static string PicFile(string res)
    {
        foreach (var ext in new[] { ".png", ".jpg", ".png.bytes", ".jpg.bytes", ".bytes", "" })
        {
            var f = Path.Combine(Res, res + ext);
            if (File.Exists(f))
            {
                if (f.EndsWith(".bytes"))
                {
                    // (Chrome needs the real extension)
                    var tmp = Path.Combine(Path.GetTempPath(), "bedroom-test-" + res.Replace('/', '_').Replace(".png", "").Replace(".jpg", "") + (f.Contains(".jpg") ? ".jpg" : ".png"));
                    if (!File.Exists(tmp)) File.Copy(f, tmp);
                    return new Uri(tmp).AbsoluteUri;
                }
                return new Uri(f).AbsoluteUri;
            }
        }
        return null;
    }
    static int _n;
    public static string Compose(List<ScreenPiece> pieces, float w, float h, string bg = "#2b1a3a")
    {
        var sb = new StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"{F(w)}\" height=\"{F(h)}\" viewBox=\"0 0 {F(w)} {F(h)}\" style=\"background:{bg}\">");
        foreach (var p in pieces)
        {
            if (p.Opacity <= 0) continue;
            var m = p.Transform;
            string mat = $"matrix({F(m.A)} {F(m.B)} {F(m.C)} {F(m.D)} {F(m.E)} {F(m.F)})";
            // its cut (ScreenPiece.Clip: screen dp), as UiPiece.ClipDp
            if (p.Clip != null)
            {
                var cid = "clip" + (_n++);
                sb.Append($"<clipPath id=\"{cid}\"><rect x=\"{F(p.Clip[0])}\" y=\"{F(p.Clip[1])}\" width=\"{F(p.Clip[2])}\" height=\"{F(p.Clip[3])}\" rx=\"{F(p.Clip[4])}\"/></clipPath><g clip-path=\"url(#{cid})\">");
            }
            if (p.Rig != null)
            {
                if (!Rigs.TryGetValue(p.Id, out var r)) { if (p.Clip != null) sb.Append("</g>"); continue; }
                var creature = RigHost.Svg(r.Id);
                int a0 = creature.IndexOf('>') + 1, b0 = creature.LastIndexOf("</svg>", StringComparison.Ordinal);
                var head = creature.Substring(0, a0);
                var vbm = Regex.Match(head, "viewBox=\"([^\"]+)\"");
                string vb = vbm.Success ? vbm.Groups[1].Value : "0 0 100 100";
                var inner = Uniq(creature.Substring(a0, b0 - a0)).Replace("href=\"grain\"", "href=\"grain1024.png\"");
                sb.Append($"<g transform=\"{mat}\"{(p.Opacity < 1 ? $" opacity=\"{F(p.Opacity)}\"" : "")}><svg x=\"0\" y=\"0\" width=\"100\" height=\"100\" viewBox=\"{vb}\" overflow=\"visible\">{inner}</svg></g>");
                if (p.Clip != null) sb.Append("</g>");
                continue;
            }
            string svg = p.Picture != null
                ? $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(p.W)}\" height=\"{F(p.H)}\"><image href=\"{PicFile(p.Picture)}\" x=\"0\" y=\"0\" width=\"{F(p.W)}\" height=\"{F(p.H)}\" preserveAspectRatio=\"none\"/></svg>"
                : p.Svg;
            if (string.IsNullOrEmpty(svg)) { if (p.Clip != null) sb.Append("</g>"); continue; }
            int a = svg.IndexOf('>') + 1, b = svg.LastIndexOf("</svg>", StringComparison.Ordinal);
            var body = Uniq(svg.Substring(a, b - a));
            sb.Append($"<g transform=\"{mat}\"");
            if (p.Opacity < 1) sb.Append($" opacity=\"{F(p.Opacity)}\"");
            sb.Append('>').Append(body).Append("</g>");
            if (p.Clip != null) sb.Append("</g>");
        }
        sb.Append("</svg>");
        return sb.ToString();
    }
    static string Uniq(string body)
    {
        var pre = "q" + (_n++) + "-";
        body = body.Replace("id=\"", "id=\"" + pre).Replace("href=\"#", "href=\"#" + pre).Replace("url(#", "url(#" + pre);
        // pictures named by their Resources path (the hub's plaques: href="Sleep/mode-regular"): their files
        return Regex.Replace(body, "href=\"([A-Z][A-Za-z]+/[^\"#:]+)\"", m => { var f = PicFile(m.Groups[1].Value); return f != null ? "href=\"" + f + "\"" : m.Value; });
    }

    // ---- a level played -----------------------------------------------------------------------------------------------
    /// <summary>A careful player: holds as soon as it can, lets go when Mama's at the door (her stop) or the handle turns,
    /// taps the lamp and the clock.</summary>
    public static bool Careful(SleepPlay g)
    {
        var G = g.G; var V = G.V;
        if (G.Lamp) g.TapLamp();
        if (G.Ring > 0) g.TapAlarm();
        if (G.Freeze > 0) return false;
        if (V == null) return true;
        if (V.Kind == "mama" || V.Kind == "tease" || V.Kind == "alarm") return !(V.Ph == "handle" || V.Ph == "open" || V.Ph == "linger" || (V.Ph == "stop" && V.U > 200));
        return true;
    }

    static int PlayVideo(string dir, int level, string[] keys, double[] energy)
    {
        BootRig();
        Directory.CreateDirectory(dir);
        foreach (var f in Directory.GetFiles(dir, "f-*.svg")) File.Delete(f);
        var g = new SleepPlay(W, H);
        IReadOnlyDictionary<string, double> en = null;
        if (keys != null && energy != null) { var d = new Dictionary<string, double>(); for (int i = 0; i < keys.Length && i < energy.Length; i++) d[keys[i]] = energy[i]; en = d; }
        g.Begin(level >= 10, (SleepDiff)Math.Max(0, Math.Min(2, level)), keys, en, 12345);
        g.GateReached = () => g.NextNight();
        double now = 1000; int frame = 0; const double Dt = 33.3;
        for (; frame < 30 * 60 && !g.Done; frame++, now += Dt)
        {
            g.Hold = now > 2200 && Careful(g);
            var pieces = g.Frame(now);
            SyncRigs(pieces);
            RigHost.Frame(Dt);
            File.WriteAllText(Path.Combine(dir, $"f-{frame:0000}.svg"), Compose(pieces, W, H));
        }
        Console.WriteLine($"play: {(g.Blitz ? "Blitz, reached night " + (g.G.Night + 1) : g.G.L.Tier)}, {frame} frames, over: {g.G.Over}, party {g.G.Party:0.#}, stars {g.G.Stars()}, score {g.G.Score()}, caught {g.G.St.Caught}");
        return 0;
    }
}
