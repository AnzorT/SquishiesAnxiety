// The Game Park's quick games off Unity (Games/Park, 2026-12-12): each one opened (its HOW TO PLAY sheet), played by a
// bot for a while on a made-up clock (60 frames a second), its frames composed as one SVG the size of the A15's screen
// (832 x 384 dp) the way ScreenHost shows the pieces (each piece's box, its transform, its opacity, its clip; a picture
// as the Resources PNG), and checked: the run levels up, its twists come in, hearts go, the results card comes up.
//   dotnet run --project tools/unity/park-games -- shots <out dir> [game ...]    -> <out>/<game>-<moment>.svg
//   node tools/unity/park-games/shots.mjs <out dir>                               -> the .png of each
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using SquishSquad.Games.Park;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;

public static partial class Program
{
    static string Root => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../../"));
    public static string Res(string p) => Path.Combine(Root, "unity/Assets/Resources", p);
    const float W = 832, H = 384;

    public static int Main(string[] args)
    {
        SquishSquad.Games.Park.SqueezeGame.TestRunner = Environment.GetEnvironmentVariable("VRUNNER");
        // (the level's and the twist's cards wait for GOT IT! in the app: here they close by themselves, as they used to)
        ParkGameView.TestAutoCloseMs = 2600;
        // BANNER=1: the banner ad's room kept under the results card (2026-12-16: AdHook.BannerRoom)
        if (Environment.GetEnvironmentVariable("BANNER") == "1") AdHook.BannerAllowed = () => true;
        var opts = new JsonSerializerOptions { IncludeFields = true };
        UiFont.ReadJson = n => File.ReadAllText(Res("Fonts/" + n + ".json"));
        UiFont.ParseJson = j => JsonSerializer.Deserialize<UiFontData>(j, opts);
        ParkRoster.InGames = InGame.Key;   // (the squishies the app has out: config/roster)
        ParkRoster.Ar = ParkRoster.ParseAr(File.ReadAllText(Res("Squishdoku/bodies.json")));
        ParkRoster.Walk = new SquishSquad.House.HouseWalk(File.ReadAllText(Res("House/walk.json"))) { Rand = () => 0.5 };
        string dir = args.Length > 1 ? args[1] : "park-shots";
        if (args.Length > 0 && args[0] == "alloc") { if (args.Length > 2) { foreach (var id in args.Skip(2)) Alloc(id); return 0; } Alloc("null"); foreach (var id in ParkGames.Ids) Alloc(id); return 0; }   // alloc x [game ...]
        // strip <dir> <game> <from frame> <frames> <every>: the world alone, a few frames in a row (to look at motion)
        if (args.Length > 5 && args[0] == "strip") { Directory.CreateDirectory(dir); Strip(args[2], dir, int.Parse(args[3]), int.Parse(args[4]), int.Parse(args[5])); return 0; }
        // video <dir> <game> <seconds>: 30 frames a second of the whole screen (how-to, then a bot playing), for ffmpeg
        if (args.Length > 3 && args[0] == "video") { Directory.CreateDirectory(dir); Video(args[2], dir, double.Parse(args[3], CultureInfo.InvariantCulture)); return 0; }
        if (args.Length > 1 && args[0] == "twists") { Directory.CreateDirectory(dir); Twists(dir); return 0; }
        if (args.Length > 1 && args[0] == "howtos") { Directory.CreateDirectory(dir); HowTos(dir); return 0; }
        if (args.Length > 3 && args[0] == "yhowseq") { Directory.CreateDirectory(dir); YardHowSeq(dir, args[2], double.Parse(args[3], CultureInfo.InvariantCulture)); return 0; }
        if (args.Length > 1 && args[0] == "yhowtos") { Directory.CreateDirectory(dir); HowTos(dir, true); return 0; }
        // outs [game ...]: only the squishies that are out are in the games, and there are enough of them (Outs.cs)
        if (args.Length > 0 && args[0] == "outs") return Outs(args.Skip(1).ToArray());
        if (args.Length > 0 && args[0] == "rigboxes") { RigBoxes(); return 0; }
        if (args.Length > 0 && args[0] == "righeads") { RigHeads(); return 0; }
        if (args.Length > 1 && args[0] == "caps") { Directory.CreateDirectory(dir); Caps(dir); return 0; }
        if (args.Length > 2 && args[0] == "ssidea") { Directory.CreateDirectory(dir); SeesawIdea(dir, args[2]); return 0; }
        if (args.Length > 2 && args[0] == "liftidea") { Directory.CreateDirectory(dir); LiftIdea(dir, args[2]); return 0; }
        if (args.Length > 2 && args[0] == "rigprobe") { Directory.CreateDirectory(dir); RigProbe(dir, args[2]); return 0; }
        if (args.Length > 1 && args[0] == "huds") { Directory.CreateDirectory(dir); Huds(dir, args.Skip(2).ToArray()); return 0; }
        // poster <dir> [id] [seconds] [level] [seed]: the card's scene, the world alone (no meters, plaques, badges), fruit/pet/snack squishies only
        if (args.Length > 1 && args[0] == "poster") { Directory.CreateDirectory(dir); foreach (var id in ParkGames.Ids) if (args.Length < 3 || args[2] == id) Poster(id, dir, args.Length > 3 ? double.Parse(args[3], CultureInfo.InvariantCulture) : -1, args.Length > 4 ? int.Parse(args[4]) : 1, args.Length > 5 ? int.Parse(args[5]) : 777); return 0; }
        if (args.Length > 0 && args[0] == "scenes") { Directory.CreateDirectory(dir); foreach (var id in ParkGames.Ids) Scene(id, dir); return 0; }
        Directory.CreateDirectory(dir);
        var games = args.Length > 2 ? args.Skip(2).ToArray() : ParkGames.Ids;
        int bad = 0;
        foreach (var id in games) bad += Play(id, dir);
        Console.WriteLine(bad == 0 ? "all good" : bad + " problem(s)");
        return bad == 0 ? 0 : 1;
    }

    static double _now;
    static AllocSampler _sampler;

    // (GOODS=n: the bot plays well for n seconds, not 5 minutes)
    static readonly int GoodS = int.TryParse(Environment.GetEnvironmentVariable("GOODS"), out int gs) ? gs : 300;
    static int Play(string id, string dir)
    {
        int bad = 0;
        _now = 1000;
        var game = ParkGames.Make(id);
        // (an ad that's loaded and watched at once: the ×2 on the results)
        int doubled = 0;
        var v = new ParkGameView(game, W, H, () => _now) { Seed = () => 12345, AdReady = () => true, ShowAd = back => back(), Doubled = n => doubled += n };
        long bestScore = 0; int bestLv = 0, coins = 0;
        v.Best = () => (bestScore, bestLv);
        v.Finished = (s, l, c, x) => { bestScore = s; bestLv = l; coins = c; };
        _tk = new SquishSquad.Anim.Ticker(_now); SquishSquad.Anim.Ticker.Default = _tk;
        v.Open();
        // every picture a game names must be there
        foreach (var p in game.Pictures) if (Pic(p) == null) { Console.WriteLine($"  {id}: missing picture {p}"); bad++; }
        Frames(v, 20);
        Shot(v, dir, id + "-intro");
        // (2026-12-20) HOW TO PLAY's pictures up by themselves over the game, no sheet; GOT IT! starts the run
        Frames(v, 50); Shot(v, dir, id + "-howto");
        if (v.Phase != "intro") { Console.WriteLine($"  {id}: opened in {v.Phase}, not on HOW TO PLAY"); bad++; }
        v.Play();
        if (v.Phase != "play") { Console.WriteLine($"  {id}: GOT IT! left it in {v.Phase}"); bad++; }
        var rng = new Random(3);
        var seen = new HashSet<int>(); int frames = 0, comboAt = -1; bool twistShot = false, lv2 = false;
        double maxMs = 0;
        var sw = new System.Diagnostics.Stopwatch();
        int stores = 0; if (Environment.GetEnvironmentVariable("SLOW") == "1") ParkCanvas.DebugStore = k => { if (++stores % 1500 == 0) Console.WriteLine($"  {stores} drawings made (frame {frames})"); };
        // the bot plays well for a while (the levels and their twists), then stops (the hearts go)
        while (v.Phase != "result" && frames < 60 * 60 * 8)
        {
            bool good = frames < 60 * GoodS;
            if (v.Phase == "play" && !v.TwistUp) Bot(id, game, v, rng, frames, good);
            if (v.TwistUp && !twistShot && v.Run.Level >= 2) { Frames(v, 30); Shot(v, dir, id + "-twist"); twistShot = true; }
            sw.Restart(); Frames(v, 1); sw.Stop(); if (sw.Elapsed.TotalMilliseconds > 30 && Environment.GetEnvironmentVariable("SLOW") == "1") Console.WriteLine($"  slow frame {frames}: {sw.Elapsed.TotalMilliseconds:0} ms, level {v.Run.Level}, twist card {v.TwistUp}"); maxMs = Math.Max(maxMs, sw.Elapsed.TotalMilliseconds);
            frames++;
            seen.Add(v.Run.Level);
            // (the combo's second win, its coins on their way to the counter)
            if (v.Run.Combo != null && v.Run.Combo.Id == 2 && comboAt < 0) comboAt = frames;
            if (comboAt > 0 && frames == comboAt + 22) Shot(v, dir, id + "-combo");
            if (frames == 60 * 12) { Shot(v, dir, id + "-play"); v.Back(); Frames(v, 40); Shot(v, dir, id + "-leave"); v.Back(); Frames(v, 30); }
            if (!lv2 && v.Run.Level >= 3 && !v.TwistUp) { Frames(v, 90); Shot(v, dir, id + "-level3"); lv2 = true; }
        }
        Frames(v, 40);
        Shot(v, dir, id + "-result");
        // (RESVID=1: the card's next 8 s as frames in <dir>/rv, 30 a second: the ×2's border running out, the card narrowing;
        //  RESVID=2: its ad watched 2 s in)
        var rv = Environment.GetEnvironmentVariable("RESVID");
        if (!string.IsNullOrEmpty(rv))
        {
            var rd = Path.Combine(dir, "rv"); Directory.CreateDirectory(rd);
            for (int f = 0; f < 240; f++) { if (rv == "2" && f == 60) v.TestDouble(); Frames(v, 2); Shot(v, rd, $"f{f:00000}"); }
        }
        // the ×2: its ad watched, the coins paid again (once) and shown doubled
        v.TestDouble(); v.TestDouble(); Frames(v, 10);
        Shot(v, dir, id + "-result-x2");
        if (doubled != coins) { Console.WriteLine($"  {id}: the ×2 paid {doubled}, not {coins}"); bad++; }
        Console.WriteLine($"{id}: {frames / 60.0:0}s, level {v.Run.Level}, score {v.Run.Score}, hearts {v.Run.Hearts}, coins {coins}, slowest frame {maxMs:0.0} ms (off the phone)");
        // (2026-12-23) the card's lines, with the combo's, add up to the coins paid
        if (game is IParkCounted pcl)
        {
            int sum = v.Run.Combo?.Coins ?? 0; var ls = new List<string>(); foreach (var (label, n) in pcl.CardLines()) { sum += n; ls.Add(label + " = " + n); }
            Console.WriteLine($"  {id}: {pcl.CardCount} | {string.Join(", ", ls)}, combo {v.Run.Combo?.Coins ?? 0}: {sum}");
            if (sum != coins) { Console.WriteLine($"  {id}: its lines say {sum}, it paid {coins}"); bad++; }
        }
        if (v.Phase != "result") { Console.WriteLine($"  {id}: no results card"); bad++; }
        if (v.Run.Level < 3) { Console.WriteLine($"  {id}: the bot didn't reach level 3"); bad++; }
        return bad;
    }

    // ---- garbage a frame (OPTIMIZATION.md: nothing allocated every frame), 10 s into a good run, over 10 s
    static void Alloc(string id)
    {
        _now = 1000;
        var inner = id == "null" ? new NullGame() : ParkGames.Make(id);
        var game = new Measured(inner);
        var v = new ParkGameView(game, W, H, () => _now) { Seed = () => 99 };
        v.Open(); v.Play();
        var rng = new Random(5);
        for (int f = 0; f < 600; f++) { if (!v.TwistUp) Bot(id, inner, v, rng, f, true); Frames(v, 1); }
        _sampler ??= new AllocSampler(); game.StepBytes = game.DrawBytes = 0;
        long a0 = GC.GetAllocatedBytesForCurrentThread();
        bool onlyDraw = Environment.GetEnvironmentVariable("DRAWONLY") == "1";
        if (onlyDraw) Measured.Sample = on => _sampler.On = on; else _sampler.On = true;
        var each = new List<long>(600);
        for (int f = 0; f < 600; f++) { if (!v.TwistUp) Bot(id, inner, v, rng, f, true); long f0 = GC.GetAllocatedBytesForCurrentThread(); Frames(v, 1); each.Add(GC.GetAllocatedBytesForCurrentThread() - f0); }
        _sampler.On = false;
        long a1 = GC.GetAllocatedBytesForCurrentThread();
        Console.WriteLine($"{id}: {(a1 - a0) / 600.0 / 1024:0.0} KB of garbage a frame (its step {game.StepBytes / 600.0 / 1024:0.0}, its draw {game.DrawBytes / 600.0 / 1024:0.0}); a usual frame {each.OrderBy(x => x).ElementAt(300) / 1024.0:0.0}, the biggest {each.Max() / 1024.0:0}");
        if (Environment.GetEnvironmentVariable("TYPES") == "1") _sampler.Print();
        if (Environment.GetEnvironmentVariable("STORES") == "1")
        {
            var seen = new Dictionary<string, int>();
            ParkCanvas.DebugStore = k => { var n = k.Split('|')[0]; seen[n] = seen.TryGetValue(n, out var c) ? c + 1 : 1; };
            for (int f = 0; f < 600; f++) { if (!v.TwistUp) Bot(id, inner, v, rng, f, true); Frames(v, 1); }
            ParkCanvas.DebugStore = null;
            foreach (var kv in seen.OrderByDescending(x => x.Value).Take(8)) Console.WriteLine($"   new markup {kv.Value,4} {kv.Key}");
        }
    }

    // ---- a poster's scene (make-cards.py): the game's world alone, 1560 x 720 units, a few seconds into a good run
    static readonly Dictionary<string, int> SceneAt = new Dictionary<string, int> { ["hug"] = 60 * 9, ["guess"] = 60 * 7 + 20, ["seesaw"] = 60 * 14, ["lift"] = 60 * 9, ["squeeze"] = 60 * 7 + 36 };
    static void Scene(string id, string dir)
    {
        _now = 1000;
        var game = ParkGames.Make(id);
        var v = new ParkGameView(game, W, H, () => _now) { Seed = () => 777 };
        v.Open(); v.Play();
        var rng = new Random(5);
        for (int f = 0; f < SceneAt[id]; f++) { if (!v.TwistUp) Bot(id, game, v, rng, f, true); Frames(v, 1); }
        var c = new ParkCanvas(); var list = new List<ScreenPiece>();
        c.Begin(list, SquishSquad.Vector.Affine.Translate(140, 0), 1, null);
        game.Draw(c); if (Rigs) SyncRigs(list);
        var sb = new StringBuilder("<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"1560\" height=\"720\" viewBox=\"0 0 1560 720\">");
        Append(sb, list);
        sb.Append("</svg>");
        File.WriteAllText(Path.Combine(dir, id + ".svg"), sb.ToString());
    }

    // ---- a card's scene (park cards): the game's world alone, only the fruit, pet and snack squishies (one other here and there: the easter egg)
    static readonly string[] FPS = { "mittens", "bao", "peachy", "choco", "biscuit", "kiwi", "boba", "lemmy", "mallow", "poppy", "berri", "dunkie", "bunbun", "duchess", "avo", "melo", "nibbles", "pina", "prickle", "quill", "scoop", "waffles", "frybo", "chefbun", "tutti", "pitaya", "shelly", "mamapaws" };
    static void Poster(string id, string dir, double secs, int level, int seed)
    {
        _now = 1000;
        ParkCanvas.Poster = true;
        var game = ParkGames.Make(id);
        switch (game)
        {
            case HugGame hg: hg.TestOnly("peachy", "mittens", "pip", "bao", "kiwi", "choco", "poppy", "dunkie", "berri", "mallow", "bunbun", "duchess", "boba"); break;
            case GuessGame gg: gg.TestOnly(FPS); break;
            case SeesawGame sg: sg.TestOnly("mittens", "bao", "peachy", "choco", "biscuit", "kiwi", "boba", "lemmy", "mallow", "poppy", "berri", "dunkie", "bunbun"); break;
            case LiftGame lg: lg.TestOnly("mittens", "bao", "peachy", "choco", "biscuit", "kiwi", "boba", "lemmy", "mallow", "poppy", "berri", "dunkie", "bunbun", "duchess"); break;
            case SqueezeGame _: SqueezeGame.TestRunner = "mittens"; break;
        }
        var v = new ParkGameView(game, W, H, () => _now) { Seed = () => seed };
        v.Open(); v.Play();
        if (level > 1) v.Run.Level = level;
        var rng = new Random(5);
        int frames = secs > 0 ? (int)(secs * 60) : SceneAt[id];
        // POSTER_EVERY=n: also a picture every n frames on the way (<id>-<frame>.svg), to choose the moment
        int every = int.TryParse(Environment.GetEnvironmentVariable("POSTER_EVERY"), out int pe) ? pe : 0;
        void Out(string name)
        {
            var c = new ParkCanvas(); var list = new List<ScreenPiece>();
            c.Begin(list, SquishSquad.Vector.Affine.Translate(140, 0), 1, null);
            game.Draw(c); if (Rigs) SyncRigs(list);
            var sb = new StringBuilder("<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"1560\" height=\"720\" viewBox=\"0 0 1560 720\">");
            Append(sb, list);
            sb.Append("</svg>");
            File.WriteAllText(Path.Combine(dir, name + ".svg"), sb.ToString());
        }
        // Squish Elevator: a full building (more squishies waiting on every floor, the teddy among them: the easter egg)
        string[] liftKeys = { "mittens", "bao", "peachy", "choco", "biscuit", "kiwi", "boba", "lemmy", "mallow", "poppy", "berri", "dunkie", "bunbun", "duchess" };
        void Fill(LiftGame lg)
        {
            lg.TestOnly("teddy"); lg.TestSpawn(2, 0, 1, true, null);
            lg.TestOnly(liftKeys);
            lg.TestSpawn(0, 3, 2, false, null); lg.TestSpawn(1, 4, 1, true, null); lg.TestSpawn(1, 0, 2, false, null); lg.TestSpawn(3, 1, 1, true, null);
            lg.TestSpawn(3, 0, 2, false, null); lg.TestSpawn(4, 2, 1, true, null); lg.TestSpawn(4, 1, 1, false, null); lg.TestSpawn(0, 2, 1, true, null); lg.TestSpawn(2, 4, 2, false, null);
        }
        for (int f = 0; f < frames; f++) { if (f == 150 && game is LiftGame lg0) Fill(lg0); if (!v.TwistUp) Bot(id, game, v, rng, f, true); Frames(v, 1); if (every > 0 && f % every == 0 && f > 0) Out(id + "-" + f.ToString("00000")); }
        Out(id);
        ParkCanvas.Poster = false; SqueezeGame.TestRunner = null;
    }

    /// <summary>Seesaw Snooze's sleepers in rows of 8 on a level plank (their caps), weight 2, and a row of heavy ones.</summary>
    static void Caps(string dir)
    {
        var pool = SquishSquad.Games.Park.SeesawGame.POOL;
        for (int g = 0; g * 8 < pool.Length + 8; g++)
        {
            _now = 1000;
            var game = (SquishSquad.Games.Park.SeesawGame)ParkGames.Make("seesaw");
            var v = new ParkGameView(game, W, H, () => _now) { Seed = () => 777 };
            v.Open(); v.Play(); Frames(v, 200);
            bool heavy = g * 8 >= pool.Length;
            var keys = heavy ? new[] { "mallow", "teddy", "bao", "sealy", "nimbo", "boba", "bunbun", "dunkie" } : pool.Skip(g * 8).Take(8).ToArray();
            game.TestLineup(v.Run, keys, heavy ? 3 : 2);
            Frames(v, 90);
            Shot(v, dir, "caps" + g);
        }
    }

    /// <summary>Seesaw Snooze's harder-level ideas, one scripted scene each, as frames (30 a second): light, grumpy, long.</summary>
    static void SeesawIdea(string dir, string idea)
    {
        _now = 1000;
        var game = (SquishSquad.Games.Park.SeesawGame)ParkGames.Make("seesaw");
        var v = new ParkGameView(game, W, H, () => _now) { Seed = () => 4242 };
        v.Open(); v.Play(); Frames(v, 200);
        var run = v.Run;
        int secs = 7; var acts = new Dictionary<int, Action>();
        void Lv(int l) { run.Level = l; game.TestLineup(run, new string[0], 1); }
        switch (idea)
        {
            case "light":
                Lv(6); game.TestPut("puddi", 1, -2, "light"); game.TestPut("teddy", 1, -1, ""); game.TestPut("boba", 1, 3, "");
                acts[60] = () => game.TestTap(-2); acts[190] = () => game.TestTap(2); secs = 6; break;
            case "grumpy":
                Lv(7); game.TestPut("mallow", 2, -2, "grumpy"); game.TestPut("pip", 1, -3, ""); game.TestPut("kiwi", 1, 3, ""); game.TestPut("berri", 2, 2, "");
                acts[110] = () => game.TestTap(-3); acts[230] = () => game.TestPut("boba", 1, -1, ""); secs = 8; break;
            case "long":
                run.Level = 8; game.TestLineup(run, SquishSquad.Games.Park.SeesawGame.POOL, 1); game.TestLineup(run, new string[0], 1); game.TestPool(); game.TestDropIn(0.3); secs = 12; break;
        }
        game.TestSettle();
        var rng = new Random(9); int n = 0;
        for (int f = 0; f < secs * 60; f++)
        {
            if (acts.TryGetValue(f, out var a)) a();
            if (idea == "long") Bot("seesaw", game, v, rng, f, true);
            Frames(v, 1); if (Environment.GetEnvironmentVariable("NOSHOT") == null && f % 2 == 0) Shot(v, dir, $"f{n++:00000}");
        }
    }

    /// <summary>Squish Elevator's harder-level ideas, one scripted scene each, as frames (30 a second): pair, closed.</summary>
    static void LiftIdea(string dir, string idea)
    {
        _now = 1000;
        var game = (SquishSquad.Games.Park.LiftGame)ParkGames.Make("lift");
        var v = new ParkGameView(game, W, H, () => _now) { Seed = () => 4242 };
        v.Open(); v.Play(); Frames(v, 200);
        int secs = 7, botFrom = 99999; var acts = new Dictionary<int, Action>();
        switch (idea)
        {
            case "pair":
                game.TestSetup(6); game.TestSpawn(0, 3, 2, true, "pair"); game.TestSpawn(0, 2, 1, false, null);
                acts[50] = game.TestBoard; acts[140] = () => game.TestSend(3); secs = 6; break;
            case "closed":
                game.TestSetup(7); game.TestSpawn(1, 3, 2, true, null);
                acts[20] = () => game.TestSend(1); acts[100] = game.TestBoard; acts[140] = () => game.TestClose(3, 4.5); acts[190] = () => game.TestSend(3); acts[430] = () => game.TestSend(3); secs = 9; break;
        }
        int n = 0;
        for (int f = 0; f < secs * 60; f++)
        {
            if (acts.TryGetValue(f, out var a)) a();
            if (f >= botFrom && f % 6 == 0) game.BotStep();
            Frames(v, 1); if (f % 2 == 0) Shot(v, dir, $"f{n++:00000}");
        }
    }

    static void Video(string id, string dir, double seconds)
    {
        _now = 1000;
        var game = ParkGames.Make(id);
        var v = new ParkGameView(game, W, H, () => _now) { Seed = () => 2024, AdReady = () => true, ShowAd = back => back() };
        // (the HOW TO PLAY card's motions run on Ticker.Default, as Play's do: without it the card never came in)
        _tk = new SquishSquad.Anim.Ticker(_now); SquishSquad.Anim.Ticker.Default = _tk;
        v.Open();
        int n = 0;
        void Out() { Shot(v, dir, $"f{n++:00000}"); }
        // the how-to sheet for 2.5 s, then PLAY
        int every0 = int.TryParse(Environment.GetEnvironmentVariable("VEVERY"), out int ve0) ? ve0 : 2;
        for (int f = 0; f < 240; f++) { Frames(v, 1); if (f % every0 == 0) Out(); }
        v.Play();
        // VLEVEL: start the run at that level (to show a later level's pace); VPAUSE=a-b: the bot stops helping from
        // second a to b (to show worry growing, sweat, tears)
        if (int.TryParse(Environment.GetEnvironmentVariable("VLEVEL"), out int vl) && vl > 1) v.Run.Level = vl;
        double pa = -1, pb = -1; var vp = Environment.GetEnvironmentVariable("VPAUSE");
        if (vp != null) { var ab = vp.Split('-'); pa = double.Parse(ab[0], CultureInfo.InvariantCulture) * 60; pb = double.Parse(ab[1], CultureInfo.InvariantCulture) * 60; }
        var rng = new Random(3);
        int total = (int)(seconds * 60), drag = -1; double x0 = 0, y0 = 0, x1 = 0, y1 = 0;
        // VUNTIL=n (2026-12-21): the level and twist cards wait for GOT IT! as in the app, pressed 2.5 s after each comes
        // up; the video ends 3 s after level n's card is closed. VEVERY: a frame kept every that many (2: 30 a second)
        int until = int.TryParse(Environment.GetEnvironmentVariable("VUNTIL"), out int vu) ? vu : 0, every = int.TryParse(Environment.GetEnvironmentVariable("VEVERY"), out int ve) ? ve : 2;
        if (until > 0) ParkGameView.TestAutoCloseMs = 0;
        int cardFor = 0, endAt = -1;
        for (int f = 0; f < total; f++)
        {
            if (until > 0 && (v.TwistUp || v.LevelCardUp > 0))
            {
                if (drag >= 0 && game is HugGame hg0) { hg0.Up(x1, y1); drag = -1; }
                cardFor++;
                var b = v.TestCardButton;
                if (cardFor == 150) v.Down(b.x, b.y);
                if (cardFor == 160) { v.Up(b.x, b.y); cardFor = 0; if (v.Run.Level >= until) endAt = f + 180; }
                Frames(v, 1); if (f % every == 0) Out();
                continue;
            }
            if (endAt > 0 && f >= endAt) break;
            if (v.Phase == "play" && !v.TwistUp && !(f >= pa && f < pb))
            {
                if (game is HugGame hg)
                {
                    // a hand-paced drag: grab, carry for half a second, drop
                    if (drag < 0 && f % 50 == 0 && hg.BotPlan(out x0, out y0, out x1, out y1)) { hg.Down(x0, y0); drag = 0; }
                    else if (drag >= 0)
                    {
                        drag++; double u = Math.Min(1, drag / 30.0), e = u * u * (3 - 2 * u);
                        hg.Move(x0 + (x1 - x0) * e, y0 + (y1 - y0) * e - Math.Sin(u * Math.PI) * 40);
                        if (drag >= 34) { hg.Up(x1, y1); drag = -1; }
                    }
                }
                else Bot(id, game, v, rng, f, true);
            }
            Frames(v, 1);
            if (f % every == 0) Out();
            if (v.Phase == "result") break;
        }
        // VEND=1: then the results card, 2.5 s of it, its ×2's ad watched, 3.5 s more
        if (Environment.GetEnvironmentVariable("VEND") == "1" && v.Phase == "result")
            for (int f = 0; f < 360; f++) { if (f == 150) v.TestDouble(); Frames(v, 1); if (f % every == 0) Out(); }
        Console.WriteLine($"{id}: {n} frames, level {v.Run.Level}, score {v.Run.Score}");
    }

    static void Strip(string id, string dir, int from, int n, int every)
    {
        _now = 1000;
        var game = ParkGames.Make(id);
        var v = new ParkGameView(game, W, H, () => _now) { Seed = () => 777 };
        v.Open(); v.Play();
        var rng = new Random(5);
        for (int f = 0; f < from + n * every; f++)
        {
            if (!v.TwistUp) Bot(id, game, v, rng, f, true);
            Frames(v, 1);
            if (f < from || (f - from) % every != 0) continue;
            if (Environment.GetEnvironmentVariable("PHASE") == "1" && game is GuessGame) { var ty = typeof(GuessGame); var bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; Console.WriteLine($"{f}: {ty.GetField("_phase", bf).GetValue(game)} t={ty.GetField("_t", bf).GetValue(game):0.00} lift-ish"); }
            var c = new ParkCanvas(); var list = new List<ScreenPiece>();
            c.Begin(list, SquishSquad.Vector.Affine.Translate(140, 0), 1, null);
            game.Draw(c); if (Rigs) SyncRigs(list);
            var sb = new StringBuilder("<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"1560\" height=\"720\" viewBox=\"0 0 1560 720\">");
            Append(sb, list);
            sb.Append("</svg>");
            File.WriteAllText(Path.Combine(dir, $"{id}-{(f - from) / every:00}.svg"), sb.ToString());
        }
    }

    // twists <dir>: Who's Squished? with each twist and look-alike answers, mid-guess (glass still down) and a little
    // later; then the harder ideas: flatter, two twists at once, the faces shuffling, six faces
    static void Twists(string dir)
    {
        void One(string name, string vr, string extra, bool flat, bool shuffle, bool six, int a, int b)
        {
            _now = 1000;
            var game = (GuessGame)ParkGames.Make("guess");
            var v = new ParkGameView(game, W, H, () => _now) { Seed = () => (name == "flatter" ? "plain" : name).GetHashCode() & 0xffff };
            v.Open(); v.Play(); v.Run.Level = 6;
            Frames(v, 30);
            while (v.TwistUp) Frames(v, 10);
            game.TestRound(vr, true, extra, flat, shuffle, six);
            Frames(v, a); Shot(v, dir, name + "-a");
            Frames(v, b); Shot(v, dir, name + "-b");
            if (shuffle) { Frames(v, 20); Shot(v, dir, name + "-c"); }
        }
        if (Environment.GetEnvironmentVariable("ONLY") is string only) { foreach (var vr in only.Split(',')) One(vr, vr, null, false, false, false, 50, 150); return; }
        if (Environment.GetEnvironmentVariable("HARD") != "1")
            foreach (var vr in new[] { "side", "spin", "shadow", "sliver" }) One(vr, vr, null, false, false, false, 50, 70);
        // flatter: the same squishy plain and flatter, at the same moment
        One("plain", "flat", null, false, false, false, 90, 1);
        One("flatter", "flat", null, true, false, false, 90, 1);
        One("combo-shadow-spin", "shadow", "spin", false, false, false, 60, 40);
        One("combo-sliver-side", "sliver", "side", false, false, false, 60, 40);
        // shuffle: just before, in the middle of, and after a swap (at 28% of the time)
        One("shuffle", "flat", null, false, true, false, 70, 9);
        One("six", "flat", null, false, false, true, 60, 30);
    }

    static SquishSquad.Anim.Ticker _tk;
    static void Frames(ParkGameView v, int n) { for (int i = 0; i < n; i++) { _now += 1000.0 / 60; _tk?.Tick(_now); var ps = v.Pieces(); if (Rigs) { SyncRigs(ps); RigFrames(1000.0 / 60); } } }
    /// <summary>Live creatures drawn (RIGS=0: left out, faster runs).</summary>
    static bool Rigs => Environment.GetEnvironmentVariable("RIGS") != "0";

    // ---- the bots: a reasonable player (good) or one that's stopped trying
    static int _next;
    static void Bot(string id, IParkGame g, ParkGameView v, Random rng, int f, bool good)
    {
        if (!good) return;
        switch (g)
        {
            case GuessGame gg:
                if (gg.Answer >= 0 && f % 50 == 25) v.Key((gg.Answer + 1).ToString(CultureInfo.InvariantCulture));
                break;
            case SqueezeGame sq:
                if (f % 12 == 0 && sq.Next is string s) v.Key(s == "tall" ? "up" : s == "flat" ? "down" : "space");
                break;
            case SeesawGame ss:
                if (f % 20 == 0) ss.BotStep();
                break;
            case LiftGame lg:
                if (f % 15 == 0) lg.BotStep();
                break;
            case HugGame hg:
                if (f % 20 == 0) hg.BotStep();
                break;
        }
    }

    // ---- HOW TO PLAY's pictures (ParkHowTo), every page's, one sheet a game: <dir>/<id>-pics.svg
    // (yard: the backyard games' pictures, SquishSquad.Games.Yard.YardHowTo)
    static void HowTos(string dir, bool yard = false)
    {
        const float PW = 260, PH = 170;
        foreach (var id in yard ? new[] { "hoop", "dunk", "climb", "soccer", "hop", "tramp", "slide", "corn", "pong" } : ParkGames.Ids)
        {
            var pages = yard ? SquishSquad.Games.Yard.YardHowTo.Pages(id) : ParkHowTo.Pages(id); if (pages == null) continue;
            var list = new List<ScreenPiece>(); int i = 0;
            foreach (var page in pages) foreach (var st in page)
            {
                list.Add(new ScreenPiece { Id = "p" + i, Svg = st.Picture(PW, PH), W = PW, H = PH, Margin = 0, Transform = SquishSquad.Vector.Affine.Translate(10 + (i % 3) * (PW + 10), 10 + (i / 3) * (PH + 10)) });
                i++;
            }
            var sb = new StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"{F(3 * (PW + 10) + 10)}\" height=\"{F(((i + 2) / 3) * (PH + 10) + 10)}\">");
            Append(sb, list);
            sb.Append("</svg>");
            File.WriteAllText(Path.Combine(dir, id + "-pics.svg"), sb.ToString());
        }
    }

    // ---- a yard game's HOW TO PLAY pictures as the yard screen shows them (YardScreen.HowToFrame), alone on a clear frame
    // the yard flow's size (2340 x 1080 px, 2.8125 px a dp), 15 a second: in, page 1, a swipe to page 2 halfway through
    // `howMs`, GOT IT! at `howMs` and out. <dir>/h0000.svg..., laid over yard-test's flow frames by the caller.
    static void YardHowSeq(string dir, string game, double howMs)
    {
        const double DPR = 2.8125; const int PXW = 2340, PXH = 1080;
        var tk = new SquishSquad.Anim.Ticker(0); SquishSquad.Anim.Ticker.Default = tk;
        var ov = new SquishSquad.Games.Shared.HowToOverlay("yard." + game, (float)(PXW / DPR), (float)(PXH / DPR), () => SquishSquad.Games.Yard.YardHowTo.Pages(game));
        double now = 0, next = 1000.0 / 60; int n = 0; bool turned = false, closed = false;
        var list = new List<ScreenPiece>();
        ov.Show();
        while (now < howMs + 600)
        {
            now += 1000.0 / 60; tk.Tick(now);
            if (!turned && now >= howMs * 0.5) { turned = true; ov.Card.OnSwipe?.Invoke(1); }
            if (!closed && now >= howMs) { closed = true; ov.Close(); }
            list.Clear(); ov.AddPieces(list);
            if (now < next) continue;
            next += 1000.0 / 15;
            var sb = new StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"{PXW}\" height=\"{PXH}\" viewBox=\"0 0 {PXW} {PXH}\"><g transform=\"scale({F(DPR)})\">");
            Append(sb, list);
            sb.Append("</g></svg>");
            File.WriteAllText(Path.Combine(dir, $"h{n++:0000}.svg"), sb.ToString());
        }
        Console.WriteLine($"{game}: {n} frames");
    }

    // ---- composing a frame as Unity shows it
    static void Shot(ParkGameView v, string dir, string name)
    {
        var pieces = v.Pieces();
        var sb = new StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"{F(W)}\" height=\"{F(H)}\" viewBox=\"0 0 {F(W)} {F(H)}\">");
        Append(sb, pieces);
        sb.Append("</svg>");
        File.WriteAllText(Path.Combine(dir, name + ".svg"), sb.ToString());
    }

    static void Append(StringBuilder sb, List<ScreenPiece> pieces)
    {
        int n = 0;
        foreach (var p in pieces)
        {
            if (p.Slot && p.Rig != null && Rigs && p.Opacity > 0)
            {
                var rb = RigBody(p); if (rb == null) continue;
                string rp = "q" + (n++) + "-";
                rb = rb.Replace("id=\"", "id=\"" + rp).Replace("href=\"#", "href=\"#" + rp).Replace("url(#", "url(#" + rp);
                if (p.Rig.Tint < 1)
                {
                    // the rig's tint (SlotCreature: its colour times Tint): a filter here
                    string tv = F(p.Rig.Tint);
                    rb = $"<filter id=\"{rp}tint\"><feColorMatrix type=\"matrix\" values=\"{tv} 0 0 0 0 0 {tv} 0 0 0 0 0 {tv} 0 0 0 0 0 1 0\"/></filter><g filter=\"url(#{rp}tint)\">{rb}</g>";
                }
                var rm = p.Transform;
                sb.Append($"<g transform=\"matrix({F(rm.A)} {F(rm.B)} {F(rm.C)} {F(rm.D)} {F(rm.E)} {F(rm.F)})\"{(p.Opacity < 1 ? $" opacity=\"{F(p.Opacity)}\"" : "")}>{rb}</g>");
                continue;
            }
            // a solid colour stretched over its box (ScreenHost: UiPiece.SetColor; the cards' dims)
            if (!p.Slot && p.Solid != null && p.Opacity > 0)
            {
                var sm = p.Transform;
                sb.Append($"<rect width=\"{F(p.W)}\" height=\"{F(p.H)}\" fill=\"{p.Solid}\" transform=\"matrix({F(sm.A)} {F(sm.B)} {F(sm.C)} {F(sm.D)} {F(sm.E)} {F(sm.F)})\"{(p.Opacity < 1 ? $" opacity=\"{F(p.Opacity)}\"" : "")}/>");
                continue;
            }
            if (p.Slot || (string.IsNullOrEmpty(p.Svg) && p.Picture == null) || p.Opacity <= 0) continue;
            string pre = "q" + (n++) + "-";
            string body;
            if (p.Picture != null)
            {
                var f = Pic(p.Picture);
                body = f == null ? $"<rect width=\"{F(p.W)}\" height=\"{F(p.H)}\" fill=\"#f0f\"/>" : $"<image href=\"file://{f}\" width=\"{F(p.W)}\" height=\"{F(p.H)}\" preserveAspectRatio=\"none\"/>";
            }
            else body = (p.Sweep?.Now(p.W, p.H) ?? p.Svg).Replace("id=\"", "id=\"" + pre).Replace("href=\"#", "href=\"#" + pre).Replace("url(#", "url(#" + pre);
            // a picture named inside markup (the yard model's coin, rays): the app finds it in Resources
            if (p.Picture == null) body = System.Text.RegularExpressions.Regex.Replace(body, "href=\"(?!#|file:|data:|http)([^\"]+)\"", mm => Pic(mm.Groups[1].Value) is string f2 ? $"href=\"file://{f2}\"" : mm.Value);
            if (p.Clip != null)
            {
                var c = p.Clip;
                sb.Append($"<clipPath id=\"{pre}clip\"><rect x=\"{F(c[0])}\" y=\"{F(c[1])}\" width=\"{F(c[2])}\" height=\"{F(c[3])}\" rx=\"{F(c[4])}\"/></clipPath><g clip-path=\"url(#{pre}clip)\">");
            }
            var m = p.Transform;
            sb.Append($"<g transform=\"matrix({F(m.A)} {F(m.B)} {F(m.C)} {F(m.D)} {F(m.E)} {F(m.F)})\"{(p.Opacity < 1 ? $" opacity=\"{F(p.Opacity)}\"" : "")}>{body}</g>");
            if (p.Clip != null) sb.Append("</g>");
        }
    }

    static string Pic(string p)
    {
        foreach (var ext in new[] { ".png", ".jpg" }) { var f = Res(p + ext); if (File.Exists(f)) return f; }
        return null;
    }
    static string F(double v) => Math.Round(v, 3).ToString("0.###", CultureInfo.InvariantCulture);
}
