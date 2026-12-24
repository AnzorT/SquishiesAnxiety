// HOW TO PLAY's creatures in action (the user, 2026-12-17: "almost all the how to play popup images are lacking
// animations on the characters, for example the dance machine, you don't see the character dancing, he is simply
// standing"): each picture's squishy is a still of the rig the app runs (the compiled one, Creatures/Js), caught in the
// middle of the move it's doing there (a dance step, a hop in the air, a bite, a cheer), not its standing cut-out.
//   dotnet run -c Release --project tools/unity/howto-poses -- <svg dir> [name ...]
//   node tools/unity/howto-poses/poses.mjs <svg dir>
// The first writes <svg dir>/<name>.svg for every pose in POSES (its creature facing you, fidgets off), <key>-rest.svg
// (where its feet are at rest) and keys.json; poses.mjs then draws them in Chromium into Resources/HowTo/poses/<name>.png
// and writes Ui/Cards/HowToPoses.cs (each picture's size and ground, for HowToArt.Pose).
// To pick a pose's moment: `-- <svg dir> --sweep <key> <move|M:machine move> <to ms> <step>` writes the move every step,
// and `poses.mjs <svg dir> --out <dir> --sheet <png>` lays them side by side (not into the app).
// A pose: a rig move (the rig's own: dance, hop, happy, surprised, cry, eat_<food>, the bath's and feed's moves ...)
// `ms` after it starts; or Dance Machine's (MachineMoves: LEFT, SPIN, STAR ...) played on the rig's channels as the game
// plays them. Not part of the app: it only makes pictures.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Club.Machine;

static class Program
{
    static string Here([System.Runtime.CompilerServices.CallerFilePath] string f = "") => Path.GetDirectoryName(f);
    static readonly string Repo = Path.GetFullPath(Path.Combine(Here(), "../../.."));
    static readonly string Res = Path.Combine(Repo, "unity/Assets/Resources");

    public sealed class Pose { public string Name, Key, Move, Machine; public double Ms; public double Yaw; public Dictionary<string, double> Ext; }
    static Pose P(string name, string key, string move, double ms, double yaw = 0) => new Pose { Name = name, Key = key, Move = move, Ms = ms, Yaw = yaw };
    // a face and arms on the rig's ext channels (as the park games drive them: frown, smile, hap, teary, wide, open, armL,
    // armR ...), over a move or none
    static Pose X(string name, string key, string move, double ms, params (string k, double v)[] ext) =>
        new Pose { Name = name, Key = key, Move = move, Ms = ms, Ext = ext.ToDictionary(e => e.k, e => e.v) };
    static Pose M(string name, string key, string move, double ms) => new Pose { Name = name, Key = key, Machine = move, Ms = ms };

    // ---- the poses ---------------------------------------------------------------------------------------------------
    public static Pose[] POSES =
    {
        // Dance Machine: its own moves on the rig's channels, as the game plays them
        M("mittens-step", "mittens", "LEFT", 200), M("mittens-spin", "mittens", "SPIN", 520), M("mittens-starjump", "mittens", "STAR", 300),
        M("mittens-fever", "mittens", "FEVER", 150), M("bao-shimmy", "bao", "SHIMMY", 300), P("mittens-dance", "mittens", "dance", 500),
        // Squish Hop / Stack / Sort / joy: up in the air, landing
        P("mittens-hop", "mittens", "hop", 600), P("mittens-land", "mittens", "hop", 800), P("mittens-happy", "mittens", "happy", 400),
        P("peachy-happy", "peachy", "happy", 400), P("bao-happy", "bao", "happy", 300), P("berri-happy", "berri", "happy", 400),
        P("berri-lifted", "berri", "surprised", 600), P("mallow-happy", "mallow", "happy", 400), P("choco-happy", "choco", "happy", 400),
        P("pina-happy", "pina", "happy", 300), P("frybo-surprised", "frybo", "surprised", 500), P("choco-surprised", "choco", "surprised", 600),
        P("mallow-surprised", "mallow", "surprised", 600), P("pina-surprised", "pina", "surprised", 600),
        // Feed Squad
        P("mittens-want", "mittens", "feed_want5", 600), P("mittens-eat", "mittens", "eat_noodles", 450), P("mittens-joy", "mittens", "feed_joy", 900),
        P("mittens-yuck", "mittens", "feed_yuck", 900),
        // Bubble Scrub
        P("biscuit-scrub", "biscuit", "bath_face", 1000), P("mittens-shampoo", "mittens", "bath_shampoo", 1400), P("bao-rinse", "bao", "bath_splash", 400),
        P("biscuit-shiver", "biscuit", "bath_shake", 1400),
        // Squish Time
        P("mittens-squish", "mittens", "squish", 650), P("mittens-press", "mittens", "squish", 400), P("mittens-turn", "mittens", "spin", 400),
        // the Game Park's quick games (2026-12-19, the user: "popup with images of character poses from the animations ...
        // sad when losing a heart, happy when finishing"): the Pet Shop's, the Snack Shack's and the fruits
        X("peachy-worried", "peachy", null, 0, ("frown", 0.9), ("smile", -0.9), ("hap", -0.3), ("teary", 0.7)),
        X("bao-worried", "bao", null, 0, ("frown", 0.9), ("smile", -0.9), ("hap", -0.3), ("teary", 0.5)),
        X("mittens-hug", "mittens", "park_hug", 400, ("hap", 1), ("smile", 1), ("armR", 110), ("armL", 10)),
        X("peachy-hug", "peachy", "park_hug", 400, ("hap", 1), ("smile", 1), ("armL", 110), ("armR", 10)),
        P("choco-sob", "choco", "sob", 900), P("pina-cry", "pina", "cry", 900), P("biscuit-sob", "biscuit", "sob", 900),
        P("frybo-cry", "frybo", "cry", 900), P("mallow-cry", "mallow", "cry", 900),
        P("biscuit-happy", "biscuit", "happy", 400), P("frybo-happy", "frybo", "happy", 400),
        P("biscuit-sleep", "biscuit", "sleep", 1600), P("mallow-sleep", "mallow", "sleep", 1600), P("peachy-sleep", "peachy", "sleep", 1600),
        P("pina-hop", "pina", "hop", 600), P("bao-hop", "bao", "hop", 600), P("frybo-hop", "frybo", "hop", 600),
        X("choco-cross", "choco", null, 0, ("frown", 1), ("smile", -0.9), ("hap", -0.5)),
        P("bao-surprised", "bao", "surprised", 600), P("peachy-surprised", "peachy", "surprised", 600),
    };

    static void Clear(string dir) { foreach (var f in Directory.GetFiles(dir, "*.svg")) File.Delete(f); }

    static int Main(string[] args) => RigThread.Run(() => Run(args));

    static int Run(string[] args)
    {
        string dir = Path.GetFullPath(args.Length > 0 ? args[0] : Path.Combine(Path.GetTempPath(), "howto-poses"));
        Directory.CreateDirectory(dir);
        var only = new HashSet<string>(args.Skip(1));
        if (args.Length > 1 && args[1] == "--sweep")   // --sweep <key> <move|M:machine> <to ms> <step>: a pose every step
        {
            Clear(dir);
            var list = new List<Pose>();
            for (double t = 0; t <= double.Parse(args[4]); t += double.Parse(args[5]))
                list.Add(args[3].StartsWith("M:") ? M($"{args[3].Substring(2)}-{t}", args[2], args[3].Substring(2), t) : P($"{args[3]}-{t}", args[2], args[3], t));
            POSES = list.ToArray(); only.Clear();
        }
        using (var gz = new System.IO.Compression.GZipStream(File.OpenRead(Path.Combine(Res, "Rig/files.bytes")), System.IO.Compression.CompressionMode.Decompress))
        {
            var bundle = System.Text.Json.Nodes.JsonNode.Parse(gz).AsObject();
            if (!RigHost.Boot(p => bundle.TryGetPropertyValue(p, out var v) && v != null ? v.GetValue<string>() : null)) { Console.Error.WriteLine(string.Join("\n", RigHost.BootErrors)); return 2; }
        }
        RigHost.Unguard();
        var rests = new HashSet<string>();
        int n = 0;
        foreach (var p in POSES)
        {
            if (only.Count > 0 && !only.Contains(p.Name) && !only.Contains(p.Key)) continue;
            if (rests.Add(p.Key)) File.WriteAllText(Path.Combine(dir, p.Key + "-rest.svg"), Shot(p.Key, null, null, 0, 0));
            var svg = Shot(p.Key, p.Move, p.Machine, p.Ms, p.Yaw, p.Ext);
            File.WriteAllText(Path.Combine(dir, p.Name + ".svg"), svg);
            Console.WriteLine($"{p.Name,-28} {p.Key,-10} {(p.Move ?? "machine " + p.Machine),-22} {p.Ms,6} ms  {svg.Length} chars");
            n++;
        }
        var keys = new Dictionary<string, string>();
        foreach (var p in POSES) keys[p.Name] = p.Key;
        File.WriteAllText(Path.Combine(dir, "keys.json"), System.Text.Json.JsonSerializer.Serialize(keys));
        Console.WriteLine($"{n} poses -> {dir}");
        return 0;
    }

    /// <summary>The creature's markup `ms` into `move` (a rig move) or `machine` (a Dance Machine move on its channels);
    /// both null: at rest.</summary>
    static string Shot(string key, string move, string machine, double ms, double yaw, Dictionary<string, double> ext = null)
    {
        int id = RigHost.Mount(key);
        RigHost.Fidgets(id, false);
        for (int i = 0; i < 20; i++) RigHost.Frame(16);
        if (yaw != 0) RigHost.Yaw(id, yaw);
        if (ext != null) { RigHost.Ext(id, ext); if (move == null) for (int i = 0; i < 30; i++) RigHost.Frame(16); }
        if (move != null) RigHost.Native("playMove", (V)id, (V)key, (V)move);
        MachineDancer d = null;
        if (machine != null) { d = new MachineDancer(); d.Play(machine, 0); }
        for (double t = 0; t < ms; t += 16)
        {
            if (d != null) { d.Update(t, t / 500); RigHost.Ext(id, d.Ext); }
            RigHost.Frame(Math.Min(16, ms - t));
        }
        if (d != null) { d.Update(ms, ms / 500); RigHost.Ext(id, d.Ext); RigHost.Frame(0.01); }
        var svg = RigHost.Svg(id);
        RigHost.Unmount(id);
        return svg;
    }
}
