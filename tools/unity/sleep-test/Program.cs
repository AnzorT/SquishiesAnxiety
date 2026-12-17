// Shh! Sleepover's rules off Unity (unity/Assets/Scripts/Games/Sleep/SleepEngine.cs):
//   dotnet run -c Release --project tools/unity/sleep-test -- parity [seeds]   every night, several seeds and
//        players, played here and on the prototype's engine.js (js-run.mjs, node) with the same fingers, line for line:
//        every event (and its fields), a snapshot every 250 steps, the end. Exit 1 on any difference.
//   dotnet run -c Release --project tools/unity/sleep-test -- bots [games]     the prototype's simulated players
//        (tools/bots.mjs) on the C# rules: how hard each level is; and a tired squad's
//   dotnet run -c Release --project tools/unity/sleep-test -- diff [games]     the same players on regular mode's three
//        nights (easy, medium, hard: SleepLevels.Regular), and what each pays (sleep, coins)
//   dotnet run -c Release --project tools/unity/sleep-test -- blitz [runs]     Blitz's run through the nights (the gates):
//        how far each player gets, its score and coins, how long a run lasts
//   dotnet run -c Release --project tools/unity/sleep-test -- squad            dive times by squishy and energy, rewards
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using SquishSquad.Games.Sleep;

static class Program
{
    static string Here([System.Runtime.CompilerServices.CallerFilePath] string f = "") => Path.GetDirectoryName(f);
    static readonly CultureInfo IC = CultureInfo.InvariantCulture;

    static int Main(string[] args)
    {
        var mode = args.Length > 0 ? args[0] : "parity";
        // DEV_GOD=1: Developer mode's god mode on (DevTools.God: a catch costs no heart), as a tester's
        if (Environment.GetEnvironmentVariable("DEV_GOD") == "1") { SquishSquad.DevTools.Tester = true; SquishSquad.DevTools.GodSwitch = true; }
        if (mode == "parity") return Parity(args.Length > 1 ? int.Parse(args[1]) : 4);
        if (mode == "bots") return Bots(args.Length > 1 ? int.Parse(args[1]) : 200);
        if (mode == "diff") return Diff(args.Length > 1 ? int.Parse(args[1]) : 200);
        if (mode == "blitz") return BlitzRuns(args.Length > 1 ? int.Parse(args[1]) : 200);
        if (mode == "squad") return Squad();
        Console.Error.WriteLine("modes: parity [seeds] | bots [games] | diff [games] | blitz [runs] | squad");
        return 2;
    }

    // ---- parity -----------------------------------------------------------------------------------------------------
    sealed class Run { public int level; public double seed; public string policy; public string[] squad; public double[] energy; }

    static string F(double v)
    {
        if (double.IsNaN(v)) return "nan";
        if (double.IsInfinity(v)) return v > 0 ? "inf" : "-inf";
        if (v == 0) v = 0;   // (no "-0.000000": JS's toFixed writes -0 as 0)
        return v.ToString("F6", IC);
    }
    static string Line(int i, SleepGame g, SleepEvent e)
    {
        var sb = new StringBuilder().Append("E|").Append(i).Append('|').Append(F(g.T)).Append('|').Append(e.Type);
        void Add(string s) => sb.Append('|').Append(s);
        switch (e.Type)
        {
            case "paw": Add(F(e.X)); break;
            case "step": Add(F(e.Near)); Add(e.Soft ? "1" : "0"); Add(F(e.X)); break;
            case "handle": Add(F(e.Ms)); break;
            case "perfect": case "close": case "safe": Add(F(e.M)); break;
            case "caught": Add(e.Why ?? ""); Add(e.Key ?? ""); break;
            case "over": Add(e.How ?? ""); break;
            case "fooled": Add(e.Kind ?? ""); break;
        }
        return sb.ToString();
    }
    static string Snap(int i, SleepGame g)
    {
        var V = g.V != null ? string.Join(",", g.V.Kind, g.V.Ph, F(g.V.P), F(g.V.U), F(g.V.Dur)) : "-";
        return string.Join("|", "S", i.ToString(IC), F(g.T), F(g.Party), F(g.Mult), F(g.RelMult), F(g.Feathers), g.Hearts.ToString(IC), F(g.Left), F(g.Next),
            g.Lamp ? "1" : "0", F(g.Ring), F(g.Freeze), F(g.LampAt), F(g.AlarmAt), string.Join(",", g.Sq.Select(q => F(q.C))), V);
    }
    static string Fin(SleepGame g)
    {
        var s = g.St;
        return string.Join("|", "F", g.Over ?? "-", F(g.T), F(g.Party), F(g.Mult), g.Hearts.ToString(IC), g.Stars().ToString(IC), g.Score().ToString(IC),
            string.Join(",", s.Perfect, s.Close, s.Safe, s.Caught, s.Best, s.Checks, s.Fakes, s.Fooled));
    }

    static readonly HashSet<string> Startle = new HashSet<string> { "step", "stop", "handle", "catIn", "chime", "caught", "paw" };
    static void Play(Run run, List<string> o)
    {
        var level = run.level < 0 ? SleepLevels.Blitz : SleepLevels.All[run.level];
        Dictionary<string, double> energy = null;
        if (run.squad != null && run.energy != null) { energy = new Dictionary<string, double>(); for (int j = 0; j < run.squad.Length; j++) energy[run.squad[j]] = run.energy[j]; }
        var g = new SleepGame(level, run.seed, run.squad, energy);
        o.Add($"R|{run.level}|{run.seed.ToString(IC)}|{run.policy}" + (run.squad != null ? "|" + string.Join(",", run.squad) : ""));
        var r = new SleepRng(run.seed * 7 + 13);
        bool hold = false; int until = 0, lampTap = -1, alarmTap = -1;
        int max = level.Blitz ? int.MaxValue : 24000;
        for (int i = 0; i < max && g.Over == null && !(level.Blitz && g.T >= 90000); i++)
        {
            switch (run.policy)
            {
                case "cycle": hold = ((i * 16) % 2100) < 1200; if (g.Lamp && i % 40 == 0) g.TapLamp(); if (g.Ring != 0 && i % 50 == 0) g.TapAlarm(); break;
                case "cautious": if (!hold && i >= until && (g.V == null || g.V.Ph == "leave") && g.Freeze == 0) hold = true; if (i == lampTap) g.TapLamp(); if (i == alarmTap) g.TapAlarm(); break;
                case "random": if (r.Next() < 0.04) hold = !hold; if (g.Lamp && r.Next() < 0.02) g.TapLamp(); if (g.Ring != 0 && r.Next() < 0.03) g.TapAlarm(); break;
                case "masher": hold = true; break;
                case "smart":
                    {
                        var V = g.V;
                        if (g.Freeze == 0 && (V == null || V.Ph == "leave" || (V.Ph == "walk" && (V.Kind == "cat" || V.Kind == "walker" || V.Kind == "chime")))) hold = true;
                        if (g.Lamp) g.TapLamp(); if (g.Ring != 0) g.TapAlarm();
                        break;
                    }
            }
            g.Step(16, hold);
            foreach (var e in g.Events)
            {
                o.Add(Line(i, g, e));
                if (run.policy == "cautious")
                {
                    if (Startle.Contains(e.Type)) { hold = false; until = i + 45; }
                    if (e.Type == "lampOn") lampTap = i + 30;
                    if (e.Type == "alarm") alarmTap = i + 35;
                }
                if (run.policy == "smart" && (e.Type == "stop" || e.Type == "handle" || e.Type == "caught")) hold = false;
            }
            g.Events.Clear();
            if (i % 250 == 0) o.Add(Snap(i, g));
        }
        o.Add(Fin(g));
    }

    static string Json(Run r)
    {
        var sb = new StringBuilder("{");
        sb.Append("\"level\":").Append(r.level).Append(",\"seed\":").Append(r.seed.ToString(IC)).Append(",\"policy\":\"").Append(r.policy).Append('"');
        if (r.squad != null) sb.Append(",\"squad\":[").Append(string.Join(",", r.squad.Select(k => "\"" + k + "\""))).Append(']');
        if (r.energy != null) sb.Append(",\"energy\":[").Append(string.Join(",", r.energy.Select(e => e.ToString(IC)))).Append(']');
        return sb.Append('}').ToString();
    }

    static int Parity(int seeds)
    {
        var runs = new List<Run>();
        string[] pols = { "cycle", "cautious", "random", "masher", "smart" };
        // (the nights only: the app's Blitz is the nights back to back, not engine.js's blitzAt)
        for (int lv = 0; lv < SleepLevels.All.Length; lv++)
            for (int s = 0; s < seeds; s++)
                foreach (var p in pols) runs.Add(new Run { level = lv, seed = 1000 * (lv + 2) + 17 * s + 1, policy = p });
        // the player's own squads: other squishies (their dive from the key), tired ones (slower)
        string[][] squads = { new[] { "pip", "mittens", "sealy" }, new[] { "nimbo", "ribbit", "bao", "frybo", "poppy" }, new[] { "mallow" } };
        double[][] energies = { new double[] { 20, 100, 55 }, new double[] { 0, 35, 70, 100, 12.5 }, new double[] { 45 } };
        for (int j = 0; j < squads.Length; j++)
            foreach (var lv in new[] { 0, 4, 9 })
                foreach (var p in new[] { "cautious", "random", "smart" }) runs.Add(new Run { level = lv, seed = 777 + 31 * j + lv, policy = p, squad = squads[j], energy = energies[j] });

        var dir = Path.Combine(Path.GetTempPath(), "sleep-test"); Directory.CreateDirectory(dir);
        var spec = Path.Combine(dir, "runs.json");
        File.WriteAllText(spec, "[" + string.Join(",\n", runs.Select(Json)) + "]");
        var sw = Stopwatch.StartNew();
        var cs = new List<string>(); foreach (var r in runs) Play(r, cs);
        double csMs = sw.Elapsed.TotalMilliseconds;
        File.WriteAllLines(Path.Combine(dir, "cs.txt"), cs);
        var psi = new ProcessStartInfo("node", $"\"{Path.Combine(Here(), "js-run.mjs")}\" \"{spec}\"") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        var proc = Process.Start(psi);
        var jsText = proc.StandardOutput.ReadToEnd(); var err = proc.StandardError.ReadToEnd(); proc.WaitForExit();
        if (proc.ExitCode != 0) { Console.Error.WriteLine("node failed: " + err); return 2; }
        var js = jsText.TrimEnd('\n').Split('\n');
        File.WriteAllLines(Path.Combine(dir, "js.txt"), js);

        int events = cs.Count(l => l.StartsWith("E|")), snaps = cs.Count(l => l.StartsWith("S|"));
        int bad = 0, n = Math.Max(cs.Count, js.Length); string run = "";
        for (int i = 0; i < n; i++)
        {
            string a = i < cs.Count ? cs[i] : "<none>", b = i < js.Length ? js[i] : "<none>";
            if (a.StartsWith("R|")) run = a;
            if (a == b) continue;
            Console.WriteLine($"DIFFERENT at line {i + 1} (run {run}):\n  C#: {a}\n  JS: {b}");
            if (++bad >= 3) break;
            // (to the next run: one difference makes the rest of a run differ)
            while (i + 1 < n && i + 1 < cs.Count && !cs[i + 1].StartsWith("R|")) i++;
        }
        var ends = cs.Where(l => l.StartsWith("F|")).GroupBy(l => l.Split('|')[1]).Select(gp => gp.Key + " " + gp.Count());
        Console.WriteLine($"{runs.Count} runs ({SleepLevels.All.Length} nights x {seeds} seeds x {pols.Length} players, + {squads.Length * 9} with the player's own squads), {events} events, {snaps} snapshots: " +
            (bad == 0 ? "C# and engine.js the same, line for line" : bad + "+ runs differ") + $" (C# played them in {csMs:0} ms; ends: {string.Join(", ", ends)}; lines in {dir})");
        return bad == 0 ? 0 : 1;
    }

    // ---- bots (prototypes/sleepover/tools/bots.mjs, its players, on the C# rules) -------------------------------------
    sealed class Pol { public double Rt, Sd, Slip; }
    static readonly (string name, Pol p)[] Pols =
    {
        ("masher", new Pol()), ("jumpy", new Pol { Rt = 270, Sd = 50 }), ("handle", new Pol { Rt = 260, Sd = 45 }),
        ("reader", new Pol { Rt = 265, Sd = 50, Slip = 0.06 }), ("expert", new Pol { Rt = 215, Sd = 30, Slip = 0.02 }),
    };
    static double Gauss(SleepRng r) => Math.Sqrt(-2 * Math.Log(1 - r.Next())) * Math.Cos(2 * Math.PI * r.Next());

    static SleepGame BotPlay(SleepLevel level, string policy, Pol b, double seed, IList<string> squad = null, IReadOnlyDictionary<string, double> energy = null)
    {
        const double DT = 1000.0 / 60;
        var g = new SleepGame(level, seed, squad, energy); var r = new SleepRng(seed * 7 + 13);
        double Rt() => Math.Max(150, b.Rt + Gauss(r) * b.Sd);
        bool hold = false, want = false; double at = double.PositiveInfinity, lampTap = double.PositiveInfinity, alarmTap = double.PositiveInfinity, slow = 0;
        void Set(bool w, double delay) { if (w != want) { want = w; at = g.T + delay; } }
        Set(true, 300);
        int steps = level.Blitz ? 60 * 1800 : 60 * 400;
        for (int i = 0; i < steps && g.Over == null; i++)
        {
            g.Events.Clear();
            if (g.AtGate) { g.NextNight(); want = false; hold = false; at = double.PositiveInfinity; lampTap = alarmTap = double.PositiveInfinity; }
            if (g.T >= at && hold != want) { hold = want; at = double.PositiveInfinity; }
            if (g.T >= lampTap) { g.TapLamp(); lampTap = double.PositiveInfinity; }
            if (g.T >= alarmTap) { g.TapAlarm(); alarmTap = double.PositiveInfinity; }
            g.Step(DT, hold);
            double need = g.Feathers * 125; foreach (var q in g.Sq) need = Math.Max(need, q.Dive); need += 20;
            foreach (var e in g.Events)
            {
                if (e.Type == "lampOn") lampTap = policy == "masher" ? double.PositiveInfinity : g.T + Rt() + 380 + r.Next() * 300;
                if (e.Type == "alarm") alarmTap = policy == "masher" ? double.PositiveInfinity : g.T + Rt() + 420 + r.Next() * 350;
                if (e.Type == "caught") { want = false; hold = false; at = double.PositiveInfinity; }
                if (policy == "masher") continue;
                if (policy == "jumpy" && (e.Type == "step" || e.Type == "catIn" || e.Type == "chime")) Set(false, Rt());
                if (e.Type == "handle") Set(false, Rt());
                if (policy == "reader" || policy == "expert")
                {
                    if ((e.Type == "catIn" || e.Type == "chime") && r.Next() < b.Slip) Set(false, Rt());
                    if (e.Type == "stop")
                    {
                        double spare = g.L.Handle - need - b.Rt - 40;
                        if (policy == "reader") { if (spare < 0) Set(false, Rt()); else if (r.Next() < b.Slip) Set(false, Rt()); }
                        else { double wait = g.L.Stop[0] + g.L.Handle - need - 130 + Gauss(r) * 45; if (spare < 30) Set(false, Math.Max(b.Rt, wait)); }
                    }
                    if (e.Type == "step" && g.V != null && g.V.Kind == "walker" && e.Near > 0.9 && r.Next() < b.Slip * 2) Set(false, Rt());
                }
            }
            if (policy == "masher") { if (g.Freeze == 0) Set(true, 120); continue; }
            var v = g.V;
            bool quiet = v == null || v.Ph == "leave" || (policy != "jumpy" && v.Ph == "walk" && (v.Kind == "cat" || v.Kind == "walker" || v.Kind == "chime" || v.U < v.Dur * 0.5));
            if (g.Freeze == 0 && !want && quiet && !(g.Lamp && !double.IsPositiveInfinity(lampTap))) { if (slow == 0) slow = g.T + Rt() + 80; if (g.T >= slow) { Set(true, 0); slow = 0; } } else slow = 0;
        }
        return g;
    }

    static string Pct(double x) => ((int)Math.Round(100 * x)).ToString().PadLeft(3) + "%";
    static void Table(string title, string policy, Pol b, int N, IList<string> squad = null, IReadOnlyDictionary<string, double> energy = null, SleepDiff d = SleepDiff.Medium, bool blitz = true)
    {
        Console.WriteLine(title);
        double sleep = 0, coins0 = 0;
        for (int i = 0; i < SleepLevels.All.Length; i++)
        {
            var L = SleepLevels.At(i, d); var s = new int[4]; double party = 0, c = 0, dead = 0;
            for (int k = 0; k < N; k++) { var g = BotPlay(L, policy, b, 1000 * (i + 1) + k, squad, energy); int st = g.Over == "hearts" ? 0 : g.Stars(); s[st]++; party += g.Party; c += g.St.Caught; dead += g.Over == "hearts" ? 1 : 0; sleep += SleepRewards.EnergyGain(st, d); coins0 += SleepRewards.NightCoins(st, d); }
            Console.WriteLine($"  {(i + 1).ToString().PadLeft(2)} {L.Name.PadRight(21)} fail {Pct((double)s[0] / N)}  1* {Pct((double)s[1] / N)}  2* {Pct((double)s[2] / N)}  3* {Pct((double)s[3] / N)}   party {Math.Round(party / N)}  caught {(c / N).ToString("0.0", IC)}  out of hearts {Pct(dead / N)}");
        }
        Console.WriteLine($"  a night on average: +{(sleep / (N * 10.0)).ToString("0", IC)} sleep each, {(coins0 / (N * 10.0)).ToString("0.0", IC)} coins");
        if (!blitz) { Console.WriteLine(); return; }
        BlitzLine(policy, b, N, squad, energy);
        Console.WriteLine();
    }

    // Blitz: the run through the nights, as far as each run gets (night reached, score, coins, time)
    static void BlitzLine(string policy, Pol b, int N, IList<string> squad = null, IReadOnlyDictionary<string, double> energy = null)
    {
        var sc = new List<int>(); var coins = new List<int>(); var nights = new List<int>(); var secs = new List<double>();
        var reached = new int[16];
        for (int k = 0; k < N; k++)
        {
            var g = BotPlay(SleepLevels.Blitz, policy, b, 90000 + k, squad, energy);
            sc.Add(g.Score()); coins.Add(SleepRewards.Coins(g.Score())); nights.Add(g.Night + 1); secs.Add(g.T / 1000);
            for (int n = 0; n <= Math.Min(15, g.Night); n++) reached[n]++;
        }
        sc.Sort(); coins.Sort(); nights.Sort(); secs.Sort();
        int Q(List<int> l, double q) => l[Math.Min(l.Count - 1, (int)(l.Count * q))];
        Console.WriteLine($"  BLITZ night reached: median {Q(nights, 0.5)}, best 10% {Q(nights, 0.9)}, best {nights[^1]}; points median {Q(sc, 0.5)} ({Q(coins, 0.5)} coins), best 10% {Q(sc, 0.9)} ({Q(coins, 0.9)} coins); a run {secs[N / 2]:0} s (median)");
        Console.WriteLine("        got to night: " + string.Join("  ", Enumerable.Range(1, 12).Select(n => n + ":" + Pct((double)reached[n - 1] / N).Trim())));
    }

    static int Bots(int N)
    {
        Console.WriteLine($"C# rules, {N} games a level each (the prototype's bots.mjs players). fail / 1 / 2 / 3 stars\n");
        foreach (var (name, p) in Pols) if (name == "reader" || name == "expert" || name == "handle") Table(name.ToUpperInvariant(), name, p, N);
        // the same careful player with a squad of its own, rested and then tired
        var squad = new[] { "pip", "mittens", "sealy", "nimbo", "ribbit" };
        Table("READER, own squad (pip, mittens, sealy, nimbo, ribbit), rested", "reader", Pols[3].p, N, squad);
        var tired = squad.ToDictionary(k => k, k => 15.0);
        Table("READER, the same squad, tired (energy 15)", "reader", Pols[3].p, N, squad, tired);
        // the prototype's own table for comparison (all its players)
        var psi = new ProcessStartInfo("node", $"\"{Path.Combine(Here(), "../../../prototypes/sleepover/tools/bots.mjs")}\" {N}") { RedirectStandardOutput = true, UseShellExecute = false };
        var proc = Process.Start(psi); var text = proc.StandardOutput.ReadToEnd(); proc.WaitForExit();
        Console.WriteLine("engine.js (node prototypes/sleepover/tools/bots.mjs " + N + "):\n" + text);
        return 0;
    }

    // ---- difficulty: the same players on easy, medium and hard ---------------------------------------------------------
    static int Diff(int N)
    {
        Console.WriteLine($"C# rules by difficulty, {N} games a night each. fail / 1 / 2 / 3 stars\n");
        foreach (var d in new[] { SleepDiff.Easy, SleepDiff.Medium, SleepDiff.Hard })
        {
            var k = SleepLevels.Diffs[(int)d];
            Console.WriteLine($"==== {k.Name}: walk x{k.Walk.ToString(IC)}, stop x{k.Stop.ToString(IC)}, handle x{k.Handle.ToString(IC)}, gap x{k.Gap.ToString(IC)}, back x{k.Back.ToString(IC)}, slippers x{k.Soft.ToString(IC)}, alarm fuse x{k.Fuse.ToString(IC)}, party x{k.Party.ToString(IC)}");
            Console.WriteLine("     sleep by stars: " + string.Join(" / ", Enumerable.Range(0, 4).Select(s => "+" + SleepRewards.EnergyGain(s, d))) + "   coins by stars: " + string.Join(" / ", Enumerable.Range(0, 4).Select(s => SleepRewards.NightCoins(s, d).ToString(IC))) + "\n");
            var L = SleepLevels.Regular(d);
            Console.WriteLine($"     regular mode's night: {L.Name} (things at the door: {string.Join(", ", L.EvKind)}; comes back {L.Back.ToString("0.##", IC)})");
            var tired = new[] { "pip", "mittens", "sealy", "nimbo", "ribbit" };
            foreach (var (name, p) in Pols)
            {
                if (name != "handle" && name != "reader" && name != "expert") continue;
                RegularLine(name.ToUpperInvariant(), L, name, p, N, d);
            }
            RegularLine("READER, own squad of 5, tired (energy 15)", L, "reader", Pols[3].p, N, d, tired, tired.ToDictionary(x => x, x => 15.0));
            Console.WriteLine();
        }
        return 0;
    }

    static void RegularLine(string title, SleepLevel L, string policy, Pol b, int N, SleepDiff d, IList<string> squad = null, IReadOnlyDictionary<string, double> energy = null)
    {
        var s = new int[4]; double party = 0, c = 0, dead = 0, sleep = 0, coins = 0;
        for (int k = 0; k < N; k++)
        {
            var g = BotPlay(L, policy, b, 5000 + k, squad, energy); int st = g.Over == "hearts" ? 0 : g.Stars(); s[st]++;
            party += g.Party; c += g.St.Caught; dead += g.Over == "hearts" ? 1 : 0; sleep += SleepRewards.EnergyGain(st, d); coins += SleepRewards.NightCoins(st, d);
        }
        Console.WriteLine($"  {title.PadRight(42)} fail {Pct((double)s[0] / N)}  1* {Pct((double)s[1] / N)}  2* {Pct((double)s[2] / N)}  3* {Pct((double)s[3] / N)}   caught {(c / N).ToString("0.0", IC)}  out of hearts {Pct(dead / N)}   +{(sleep / N).ToString("0", IC)} sleep, {(coins / N).ToString("0.0", IC)} coins");
    }

    // ---- Blitz: the run through the nights ---------------------------------------------------------------------------
    static int BlitzRuns(int N)
    {
        Console.WriteLine($"Blitz, {N} runs a player: the ten nights back to back (easy 1-3, medium 4-7, hard 8-10, then faster), {SleepLevels.BlitzHearts} hearts; a coin per {SleepRewards.CoinPer} points\n");
        foreach (var (name, p) in Pols) { if (name == "masher" || name == "jumpy") continue; Console.WriteLine(name.ToUpperInvariant()); BlitzLine(name, p, N); }
        var squad = new[] { "pip", "mittens", "sealy", "nimbo", "ribbit" };
        Console.WriteLine("READER, own squad of 5, rested"); BlitzLine("reader", Pols[3].p, N, squad);
        Console.WriteLine("READER, own squad of 5, tired (energy 15)"); BlitzLine("reader", Pols[3].p, N, squad, squad.ToDictionary(x => x, x => 15.0));
        Console.WriteLine("READER, one squishy (mittens)"); BlitzLine("reader", Pols[3].p, N, new[] { "mittens" });
        return 0;
    }

    // ---- squad ------------------------------------------------------------------------------------------------------
    static int Squad()
    {
        string[] keys = { "mittens", "nibbles", "biscuit", "duchess", "bao", "pip", "mallow", "nimbo", "ribbit", "sealy", "frybo", "poppy" };
        double[] es = { 100, 75, 50, 25, 0 };
        Console.WriteLine("dive (ms) by energy: " + string.Join("  ", es.Select(e => ("e" + e).PadLeft(6))));
        foreach (var k in keys) Console.WriteLine("  " + k.PadRight(9) + string.Join("  ", es.Select(e => SleepGame.Dive(k, e).ToString("0", IC).PadLeft(6))));
        foreach (var d in new[] { SleepDiff.Easy, SleepDiff.Medium, SleepDiff.Hard })
            Console.WriteLine($"\nregular night, {d}: energy back by stars: " + string.Join(", ", Enumerable.Range(0, 4).Select(s => s + "* +" + SleepRewards.EnergyGain(s, d))) +
                "; coins: " + string.Join(", ", Enumerable.Range(0, 4).Select(s => s + "* " + SleepRewards.NightCoins(s, d))) + $"; e.g. energy 40 after 2 stars: {SleepRewards.EnergyAfter(40, 2, d)}");
        Console.WriteLine("blitz coins: " + string.Join(", ", new[] { 0, 30, 100, 600, 2000, 5000, 20000 }.Select(s => $"{s} pts {SleepRewards.Coins(s)}")));
        return 0;
    }
}
