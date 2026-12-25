// Dance Machine off Unity (unity/Assets/Scripts/Games/Club/Machine; everything but MachineScreen.cs):
//   DOTNET_ROLL_FORWARD=Major dotnet run -c Release --project tools/unity/club-machine-test -- rules [playwright's node_modules]
//        the rules and the dancers against the sketch's own JS (js-run.mjs: demo.html in Chrome on a faked clock): the same
//        chart, presses, bot and battle switches give the same judgements, banners, moves, scores, hype and FEVER, and the
//        same rig channels frame for frame
//   ... -- howto <dir>            HOW TO PLAY over the screen at the A15's 796 x 367 dp, checked and drawn (HowTo.cs)
//   ... -- shots <dir>            the main frames as Unity draws them, one SVG each (Shots.cs); then
//        node tools/unity/club-machine-test/shots.mjs <dir>   draws them (PNG), and the sketch's shots of the same moments
//   node tools/unity/club-machine-test/cut-art.mjs            the game's pictures (Resources/Club/Machine), from the sketch
//   node tools/unity/club-machine-test/song.mjs               the song (Resources/Audio/club/machine/song.wav), from the sketch's synth
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Club.Machine;
using SquishSquad.Ui;

static partial class Program
{
    public static readonly string Repo = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../.."));
    public static string Res => Path.Combine(Repo, "unity/Assets/Resources");
    static string Pw = Environment.GetEnvironmentVariable("PW");

    static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture; CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        var opts = new JsonSerializerOptions { IncludeFields = true };
        UiFont.ReadJson = n => File.ReadAllText(Path.Combine(Res, "Fonts", n + ".json"));
        UiFont.ParseJson = j => JsonSerializer.Deserialize<UiFontData>(j, opts);
        string cmd = args.Length > 0 ? args[0] : "rules";
        if (args.Length > 1 && cmd == "rules") Pw = args[1];
        switch (cmd)
        {
            case "rules": return Rules();
            case "shots": return RigThread.Run(() => Shots(args.Length > 1 ? args[1] : Path.Combine(Repo, "webgame/test/out/club-machine")));
            case "video": return RigThread.Run(() => Video(args[1], args.Length > 2 ? double.Parse(args[2]) : 60));
            case "sounds": return SoundsOut(args.Length > 1 ? args[1] : Path.Combine(Repo, "webgame/test/out/club-machine"));
            case "howto": return RigThread.Run(() => HowTo(args.Length > 1 ? args[1] : Path.Combine(Repo, "webgame/test/out/club-machine-howto")));
            default: Console.WriteLine("rules [pw] | shots <dir> | sounds <dir> | howto <dir>"); return 2;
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

    // ================================================================================================================
    // the rules against the sketch
    // ================================================================================================================
    sealed class Scenario { public string name; public bool battle, bot; public int frames, sample; public List<int[]> presses = new List<int[]>(); public List<object[]> toggles = new List<object[]>(); }

    // the sketch's calls logged as js-run.mjs logs them
    sealed class LogStage : IMachineStage
    {
        public readonly MachineDancer[] D = { new MachineDancer { Xs = 0.8 }, new MachineDancer { Hs = 0.3, Xs = 0.3 } };
        public double Now, T;
        public readonly List<string> Log = new List<string>();
        static readonly string[] Jt = { "PERFECT!", "GREAT!", "OK!", "MISS" };
        static readonly string[] Bt = { "SPIN!", "STAR JUMP!", "SHIMMY!", "FEVER!!", "BAO'S TURN!", "YOUR TURN!" };
        string Tt => T.ToString("0.####", CultureInfo.InvariantCulture);
        public bool Busy(int who) => D[who].Busy(Now);
        public void Play(int who, string move) { Log.Add("play " + Tt + " " + who + " " + move); D[who].Play(move, Now); }
        public void Pulse(int who) => D[who].Pulse = 1;
        public void Judge(int j, int lane) => Log.Add("pop " + Tt + " judge " + Jt[j]);
        public void Banner(int kind) => Log.Add("pop " + Tt + " ban " + Bt[kind]);
        public void Light(int pad, int lane, double v) { }
        public void Burst(int kind, int lane) { }
        public void Sound(int kind, int lane) { }
        public void Cheer(double ms, bool atLeast) { }
        public void Aww(double ms) { }
        public void Fever(bool on) => D[0].Fever = on;
    }

    static int Rules()
    {
        var sc = new List<Scenario>
        {
            new Scenario { name = "solo, the bot", bot = true, frames = 2400, sample = 7 },
        };
        // a human-ish player: each note pressed a little early or late (up to 190 ms: some OKs, some misses), now and then the
        // wrong lane, a ghost press, a note left (2026-12-11: the sketch's turn-based battle is gone: 1 VS 1 dances at once,
        // checked by the shots; MEDIUM is the sketch's chart)
        {
            var g = new MachineGame(new LogStage()); g.Start(MachineGame.Medium); g.GenNotes(60);
            var rnd = new Random(12345);
            var s = new Scenario { name = "solo, a human", frames = 2400, sample = 5 };
            foreach (var n in g.Notes)
            {
                double r = rnd.NextDouble();
                if (r < 0.06) continue;   // left
                double off = (rnd.NextDouble() * 2 - 1) * (r < 0.2 ? 0.19 : 0.09);
                int lane = r > 0.95 ? (n.L + 1) % 4 : n.L;
                int f = (int)Math.Round((n.T + off + 0.15) * 60) - 1;
                s.presses.Add(new[] { f, lane });
                if (rnd.NextDouble() < 0.05) s.presses.Add(new[] { f + 9, rnd.Next(4) });   // a ghost
            }
            sc.Add(s);
        }
        string dir = Path.Combine(Repo, "webgame/test/out/club-machine"); Directory.CreateDirectory(dir);
        string sf = Path.Combine(dir, "scenarios.json"), of = Path.Combine(dir, "js.json");
        File.WriteAllText(sf, JsonSerializer.Serialize(sc, new JsonSerializerOptions { IncludeFields = true }));
        var psi = new ProcessStartInfo("node", $"\"{Path.Combine(Repo, "tools/unity/club-machine-test/js-run.mjs")}\" \"{sf}\" \"{of}\"" + (Pw != null ? $" \"{Pw}\"" : "")) { UseShellExecute = false };
        using (var p = Process.Start(psi)) { p.WaitForExit(); if (p.ExitCode != 0) { Console.WriteLine("js-run failed"); return 1; } }
        var js = JsonDocument.Parse(File.ReadAllText(of)).RootElement;
        int bad = 0;
        for (int i = 0; i < sc.Count; i++) bad += Compare(sc[i], js[i]);
        Console.WriteLine(bad == 0 ? "RULES: all " + sc.Count + " scenarios the same as the sketch" : "RULES: " + bad + " differences");
        return bad == 0 ? 0 : 1;
    }

    static int Compare(Scenario s, JsonElement js)
    {
        var st = new LogStage();
        var g = new MachineGame(st) { BotOn = s.bot };
        double now = 1000; st.Now = now; st.T = 0;
        if (s.battle) st.D[0].Xs = 0.3;
        g.Start(MachineGame.Medium);
        double t0 = now + 150;
        var presses = new Dictionary<int, List<int>>(); foreach (var p in s.presses) { if (!presses.TryGetValue(p[0], out var l)) presses[p[0]] = l = new List<int>(); l.Add(p[1]); }
        var tog = new Dictionary<int, bool>(); foreach (var t in s.toggles) tog[Convert.ToInt32(t[0].ToString())] = t[1].ToString() == "True";
        var ch = new List<(int f, double[] a, double[] b)>();
        string Tt(double t) => t.ToString("0.####", CultureInfo.InvariantCulture);
        for (int f = 0; f < s.frames; f++)
        {
            now = 1000 + (f + 1) * (1000.0 / 60); double T = (now - t0) / 1000;
            st.Now = now; st.T = T;
            if (presses.TryGetValue(f, out var pl)) foreach (var l in pl) { st.Log.Add("press " + Tt(T) + " " + l); if (g.Playing) g.Press(l, T); }
            g.Frame(T, 1.0 / 60);
            double bt = T / MachineGame.Beat;
            st.D[0].Update(now, bt); st.D[1].Update(now, bt + 0.5);
            if (s.sample > 0 && f % s.sample == 0)
            {
                var a = new double[MachineMoves.NR + 3]; var b = new double[MachineMoves.NR];
                for (int i = 0; i < MachineMoves.NR; i++) { a[i] = st.D[0].Ext[MachineMoves.RC[i]]; b[i] = st.D[1].Ext[MachineMoves.RC[i]]; }
                a[MachineMoves.NR] = st.D[0].Bx; a[MachineMoves.NR + 1] = st.D[0].GazeX; a[MachineMoves.NR + 2] = st.D[0].GazeY;
                ch.Add((f, a, b));
            }
            if (f % 60 == 59) st.Log.Add($"state {Tt(T)} {g.Score} {g.Rival} {g.Combo} {g.MaxCombo} {Tt(Math.Round(g.Hype, 4))} {(g.Fever ? 1 : 0)}");
        }
        // the sketch's log, as strings
        var jl = new List<string>();
        foreach (var e in js.GetProperty("log").EnumerateArray())
        {
            var k = e[0].GetString();
            string T = Tt(e[1].GetDouble());
            if (k == "pop") jl.Add("pop " + T + " " + e[2].GetString() + " " + e[3].GetString());
            else if (k == "play") jl.Add("play " + T + " " + e[2].GetInt32() + " " + e[3].GetString());
            else if (k == "press") jl.Add("press " + T + " " + e[2].GetInt32());
            else if (k == "battle") jl.Add("battle " + T + " " + (e[2].GetBoolean() ? "true" : "false"));
            else if (k == "state") jl.Add($"state {T} {e[2].GetInt32()} {e[3].GetInt32()} {e[4].GetInt32()} {e[5].GetInt32()} {Tt(e[6].GetDouble())} {e[7].GetInt32()}");
        }
        // the pops' text: ours draws the rival's name; the sketch's rival is Bao
        int bad = 0, shown = 0;
        int n = Math.Max(jl.Count, st.Log.Count);
        for (int i = 0; i < n; i++)
        {
            string a = i < st.Log.Count ? st.Log[i] : "(none)", b = i < jl.Count ? jl[i] : "(none)";
            if (a == b) continue;
            bad++; if (shown++ < 8) Console.WriteLine($"  [{s.name}] #{i}: ours '{a}'  sketch '{b}'");
        }
        // the dancers' channels
        int cbad = 0; double worst = 0;
        var jch = js.GetProperty("ch");
        for (int i = 0; i < ch.Count && i < jch.GetArrayLength(); i++)
        {
            var ja = jch[i][1]; var jb = jch[i][2];
            for (int c = 0; c < ch[i].a.Length; c++)
            {
                double d = Math.Abs(ch[i].a[c] - ja[c].GetDouble()); worst = Math.Max(worst, d);
                if (d > 2e-3) { if (cbad++ < 6) Console.WriteLine($"  [{s.name}] frame {ch[i].f} yours {(c < MachineMoves.NR ? MachineMoves.RC[c] : c == MachineMoves.NR ? "bx" : c == MachineMoves.NR + 1 ? "gazeX" : "gazeY")}: ours {ch[i].a[c]:0.#####} sketch {ja[c].GetDouble():0.#####}"); }
            }
            for (int c = 0; c < ch[i].b.Length; c++)
            {
                double d = Math.Abs(ch[i].b[c] - jb[c].GetDouble()); worst = Math.Max(worst, d);
                if (d > 2e-3) { if (cbad++ < 6) Console.WriteLine($"  [{s.name}] frame {ch[i].f} rival {MachineMoves.RC[c]}: ours {ch[i].b[c]:0.#####} sketch {jb[c].GetDouble():0.#####}"); }
            }
        }
        var hits = js.GetProperty("hits");
        Console.WriteLine($"{s.name}: {st.Log.Count} events (sketch {jl.Count}), {bad} differ; {ch.Count} channel samples x {MachineMoves.NR * 2 + 3}, {cbad} differ (worst {worst:0.######}); "
            + $"score {g.Score} rival {g.Rival} max combo {g.MaxCombo}; hits P/G/OK {g.Hits[0]}/{g.Hits[1]}/{g.Hits[2]} (sketch {hits[0]}/{hits[1]}/{hits[2]}), misses {g.Hits[3]}; accuracy {g.Accuracy:0.###} = {g.Stars} stars");
        return bad + cbad;
    }
}
