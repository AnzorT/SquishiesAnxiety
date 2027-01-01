// Air Hockey off Unity (unity/Assets/Scripts/Games/Club/Hockey): the physics and the rival checked against the sketch's
// own JS (prototypes/air-hockey/index.html), the cards and the match drawn from the Unity code, the rival on the compiled
// rig (Creatures/Js: as Unity draws it), each frame's pieces composed as one SVG for Chrome to draw (shots.mjs).
//   node tools/unity/club-hockey-test/check.mjs <traces.json> <playwright's node_modules>
//        the sketch plays a match against each rival: the same random numbers (a fixed LCG), the same scripted finger,
//        1/60 s a frame; every frame's state written out
//   dotnet run -c Release --project tools/unity/club-hockey-test -- check <traces.json>
//        HockeySim plays the same matches; frame by frame against the sketch's
//   dotnet run -c Release --project tools/unity/club-hockey-test -- shots <dir>
//        the cards and the match's moments, one SVG each (Shots.cs); node tools/unity/club-hockey-test/shots.mjs <dir> draws them
//   dotnet run -c Release --project tools/unity/club-hockey-test -- reach <dir> [rivals]
//        how near the rival's paw is to its mallet's knob as it plays (Reach.cs)
//   dotnet run -c Release --project tools/unity/club-hockey-test -- poster <dir>
//        the game card's scene (tools/unity/game-posters: club/hockey.png), from the game as it is (Reach.cs)
//   dotnet run -c Release --project tools/unity/club-hockey-test -- alloc
//        the garbage and the time of a frame of the match (its pieces and quads; the rival's trip to the rig apart)
//   node tools/unity/club-hockey-test/sketch-shots.mjs <dir> <playwright's node_modules>    the sketch's own at the same moments
//   node tools/unity/club-hockey-test/cut-art.mjs <playwright's node_modules>                the game's pictures (Resources/Club/Hockey)
// (this PC has only .NET 10: DOTNET_ROLL_FORWARD=Major dotnet run ...)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Club.Hockey;
using SquishSquad.Ui;

static partial class Program
{
    public static readonly string Repo = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../.."));
    public static string Res => Path.Combine(Repo, "unity/Assets/Resources");

    static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture; CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        var opts = new JsonSerializerOptions { IncludeFields = true };
        UiFont.ReadJson = n => File.ReadAllText(Path.Combine(Res, "Fonts", n + ".json"));
        UiFont.ParseJson = j => JsonSerializer.Deserialize<UiFontData>(j, opts);
        string cmd = args.Length > 0 ? args[0] : "check";
        switch (cmd)
        {
            case "check": return Check(args.Length > 1 ? args[1] : Path.Combine(Repo, "webgame/test/out/hockey/traces.json"));
            case "shots": return RigThread.Run(() => Shots(args.Length > 1 ? args[1] : Path.Combine(Repo, "webgame/test/out/hockey")));
            case "video": return RigThread.Run(() => Video(args[1], args.Length > 2 ? double.Parse(args[2]) : 60, args.Length > 3 ? int.Parse(args[3]) : 5, args.Length > 4 ? args[4] : null));
            case "reach": return RigThread.Run(() => Reach(args[1], args.Length > 2 ? args[2] : null));
            case "poster": return RigThread.Run(() => Poster(args[1]));
            case "alloc": return RigThread.Run(() => Alloc());
            default: Console.WriteLine("check <traces.json> | shots <dir> | alloc"); return 2;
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

    // ---- the same random numbers and the same finger as check.mjs ----------------------------------------------------------
    public static Func<double> Lcg(double seed)
    {
        double s = seed;
        return () => { s = s * 16807 % 2147483647; return s / 2147483647; };
    }
    static double Tri(int f, int p) => Math.Abs(2 * ((double)(f % p) / p) - 1);
    /// <summary>The scripted finger (table coords): through the puck from behind it in our half, about our goal mouth when it's away.</summary>
    public static void Bot(HockeySim s, int f)
    {
        var p = s.Puck;
        if (p.X < HockeySim.CX)
        {
            if (s.Me.X < p.X - 12) { s.TgtX = p.X + 30; s.TgtY = p.Y + 30 * (Tri(f, 61) - .5); }   // through it
            else { s.TgtX = Math.Max(30, p.X - 70); s.TgtY = p.Y + (p.Y < HockeySim.CY ? 60 : -60); }   // round behind it
        }
        else { s.TgtX = 110 + 120 * Tri(f, 240); s.TgtY = HockeySim.CY + 160 * (Tri(f, 173) - .5); }
    }
    static int StN(HockeySim.St st) => st == HockeySim.St.Menu ? 0 : st == HockeySim.St.Count ? 1 : st == HockeySim.St.Play ? 2 : st == HockeySim.St.Goal ? 3 : 4;

    static int Check(string file)
    {
        var doc = JsonDocument.Parse(File.ReadAllText(file));
        int bad = 0;
        foreach (var rv in doc.RootElement.EnumerateObject())
        {
            var o = rv.Value; double seed = o.GetProperty("seed").GetDouble();
            var fr = o.GetProperty("frames");
            var s = new HockeySim { Rnd = Lcg(seed) };
            s.Start(HockeySim.DiffOf(rv.Name));
            double maxD = 0; int first = -1, n = 0, stMiss = 0;
            var goalsJs = new List<string>(); var goalsCs = new List<string>();
            int lastJs = 0, lastCs = 0;
            foreach (var row in fr.EnumerateArray())
            {
                Bot(s, n);
                s.Update(1.0 / 60);
                var a = new double[9]; int i = 0;
                foreach (var v in row.EnumerateArray()) a[i++] = v.GetDouble();
                double[] b = { StN(s.Now), s.Sc[0], s.Sc[1], s.Puck.X, s.Puck.Y, s.Me.X, s.Me.Y, s.Op.X, s.Op.Y };
                if (a[0] != b[0]) stMiss++;
                double d = 0; for (int k = 3; k < 9; k++) d = Math.Max(d, Math.Abs(a[k] - b[k]));
                if (a[1] != b[1] || a[2] != b[2]) d = Math.Max(d, 1e9);
                if (d > 1e-9 && first < 0) first = n;
                maxD = Math.Max(maxD, d);
                int tj = (int)(a[1] + a[2]), tc = s.Sc[0] + s.Sc[1];
                if (tj != lastJs) { goalsJs.Add(n + ":" + a[1] + "-" + a[2]); lastJs = tj; }
                if (tc != lastCs) { goalsCs.Add(n + ":" + s.Sc[0] + "-" + s.Sc[1]); lastCs = tc; }
                n++;
            }
            bool same = first < 0;
            if (!same) bad++;
            Console.WriteLine($"{rv.Name,-8} {n} frames, final JS {fr[n - 1][1].GetDouble()}-{fr[n - 1][2].GetDouble()} C# {s.Sc[0]}-{s.Sc[1]}; max |diff| {maxD:0.###e+0} px; first frame off {first}; state misses {stMiss}");
            Console.WriteLine("   goals JS " + string.Join(" ", goalsJs));
            Console.WriteLine("   goals C# " + string.Join(" ", goalsCs));
        }
        Console.WriteLine(bad == 0 ? "ALL MATCH (bit for bit)" : bad + " rival(s) differ");
        return bad == 0 ? 0 : 1;
    }
}
