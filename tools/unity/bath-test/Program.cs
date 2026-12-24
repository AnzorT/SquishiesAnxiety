// Bubble Scrub off Unity (unity/Assets/Scripts/Games/Bath): the game and its pages drawn from the Unity code, the
// squishies on the compiled rig (Creatures/Js: as Unity draws them), each frame's pieces composed as one SVG
// (tools/unity/bedroom-test's way) for Chrome to draw (shots.mjs).
//   dotnet run -c Release --project tools/unity/bath-test -- probe
//        the rig's bath moves' lengths and the squad's points (eyes, nose, ears...) at rest and in a shake
//   dotnet run -c Release --project tools/unity/bath-test -- shots <dir> [tier 1-5]
//        the pages and the game's moments, one SVG each (Shots.cs); node tools/unity/bath-test/shots.mjs <dir> draws them
//   dotnet run -c Release --project tools/unity/bath-test -- tubs <dir> [tier 1-5]
//        the six tubs (1..6 in the bath), one SVG each, checking each takes as many as it holds
//   dotnet run -c Release --project tools/unity/bath-test -- howto <dir>
//        HOW TO PLAY over the screen at the A15's 796 x 367 dp: by itself the first time, the "?" orb, its pages, GOT IT!,
//        Android's back, the bath's clock stopped while it's up (HowToShots.cs); shots.mjs draws them
//   dotnet run -c Release --project tools/unity/bath-test -- wash | washall <keys, by commas> | washstrip <dir> [squishy] [tub]
//        picking one in the tub, SCRUB, SHAMPOO, the rinse by hand: its rules checked; every shape bathed; pictures (Wash.cs)
//   node tools/unity/bath-test/tubs.mjs <playwright's node_modules>        the six tubs' pictures
//   node tools/unity/bath-test/cut-art.mjs <playwright's node_modules>     the game's pictures (Resources/Bath)
//   node tools/unity/bath-test/wash-art.mjs [playwright's node_modules]    your hands, the glow, the arrow (Resources/Bath)
//   node tools/unity/bath-test/rooms.mjs <playwright's node_modules>       the bathroom at each tier (Resources/Bath/room-N)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Bath;
using SquishSquad.Ui;

static partial class Program
{
    public static readonly string Repo = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../.."));
    public static string Res => Path.Combine(Repo, "unity/Assets/Resources");

    static double D(string s) => double.Parse(s, CultureInfo.InvariantCulture);
    static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture; CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        var opts = new System.Text.Json.JsonSerializerOptions { IncludeFields = true };
        UiFont.ReadJson = n => File.ReadAllText(Path.Combine(Res, "Fonts", n + ".json"));
        UiFont.ParseJson = j => System.Text.Json.JsonSerializer.Deserialize<UiFontData>(j, opts);
        string cmd = args.Length > 0 ? args[0] : "probe";
        switch (cmd)
        {
            case "probe": return RigThread.Run(() => Probe());
            case "tubs": return RigThread.Run(() => TubShots(args[1], args.Length > 2 ? int.Parse(args[2]) : 3));
            case "shots": return RigThread.Run(() => Shots(args.Length > 1 ? args[1] : Path.Combine(Repo, "webgame/test/out/bath"), args.Length > 2 ? int.Parse(args[2]) : 2));
            case "minute": return RigThread.Run(() => Minute(args[1], args.Length > 2 ? double.Parse(args[2], CultureInfo.InvariantCulture) : 60));   // (Video.cs)
            case "tutvideo": return RigThread.Run(() => TutVideo(args[1]));
            case "wash": return RigThread.Run(() => WashTest());   // (Wash.cs)
            case "washalloc": return RigThread.Run(() => WashAlloc());
            case "card": return RigThread.Run(() => WashCard(args[1], args.Length > 2 ? D(args[2]) : 6.95, args.Length > 3 ? D(args[3]) : 4.4, args.Length > 4 ? D(args[4]) : 4.95));   // (the game card's scene)
            case "washcold": return RigThread.Run(() => WashCold(args[1], args.Length > 2 ? int.Parse(args[2]) : 3));
            case "washcrowd": return RigThread.Run(() => WashCrowd(args[1]));
            case "washall": return RigThread.Run(() => WashAll(args[1].Split(',')));
            case "washstrip": return RigThread.Run(() => WashStrip(args[1], args.Length > 2 ? args[2] : "mittens", args.Length > 3 ? int.Parse(args[3]) : 3));
            case "howto": return RigThread.Run(() => HowToShots(args[1]));
            default: Console.WriteLine("probe | shots <dir> [tier 1-5] | tubs <dir> [tier] | tutvideo <dir> | howto <dir>"); return 2;
        }
    }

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

    static int Probe()
    {
        BootRig();
        var pts = new double[BathRigPoints.Count * 2]; var rest = new double[4];
        var st = Rt.Get(Rt.G("RiveRig"), "STATES");
        foreach (var m in new[] { "bath_belly", "bath_shampoo", "bath_face", "bath_back", "bath_splash", "bath_duck", "bath_bubbles", "bath_shake", "bath_ears", "bath_soak", "bath_mask", "tub", "idle_waveR", "idle", "happy" })
        { var o = st.IsNullish ? default : Rt.Get(st, m); Console.WriteLine("dur " + m + " = " + (o.IsNullish ? "none" : Rt.ToStr(Rt.Get(o, "dur")) + " loop " + Rt.ToStr(Rt.Get(o, "loop")))); }
        foreach (var k in new[] { "mittens", "bao", "duchess", "biscuit", "nibbles" })
        {
            int id = RigHost.Mount(k); for (int i = 0; i < 10; i++) RigHost.Frame(16);
            var svg = RigHost.Svg(id); Console.WriteLine(k + " head: " + svg.Substring(0, Math.Min(160, svg.IndexOf('>') + 1)));
            BathRigPoints.Rest(id, rest); Console.WriteLine("  rest " + string.Join(",", rest));
            BathRigPoints.Read(id, pts); Console.WriteLine("  W " + Show(pts));
            RigHost.Native("playMove", id, k, "bath_shake");
            for (int f = 0; f < 4; f++) { for (int i = 0; i < 6; i++) RigHost.Frame(33); BathRigPoints.Read(id, pts); Console.WriteLine("  shake " + Show(pts)); }
        }
        return 0;
    }
    static string Show(double[] p)
    {
        var sb = new StringBuilder();
        for (int i = 0; i < BathRigPoints.Count; i++) sb.Append(BathRigPoints.Names[i]).Append('=').Append(p[2 * i].ToString("0.#")).Append(',').Append(p[2 * i + 1].ToString("0.#")).Append(' ');
        return sb.ToString();
    }
}
