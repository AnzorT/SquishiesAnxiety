// The flow's pages and the game's moments, each one SVG (<dir>/<name>.svg), as Unity draws them: the Bedroom Games
// page (open and locked), WHO'S SLEEPING OVER with the squad's sleep meters, the hub, PICK A DIFFICULTY, the night's
// card on each difficulty, the game (the fight, everyone hidden with Mama at the door, caught), the results on each
// difficulty, and Blitz: its first night's card, two gates' pop-ups (the next night's twist), the run's result, a run
// stopped at a gate.
// TwistShots: Blitz's twist pictures (each night's new thing at its moment in the game).
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using SquishSquad.Anim;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Shared;
using SquishSquad.Games.Sleep;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Ui.Screens;

static partial class Program
{
    static partial void Setup()
    {
        Card.LoadXml = n => File.ReadAllText(Path.Combine(Res, "Cards", n + ".xml"));
        HubsData.LoadXml = n => File.ReadAllText(Path.Combine(Res, n + ".xml"));
        HubsData.Current = JsonSerializer.Deserialize<HubsData>(File.ReadAllText(Path.Combine(Res, "Hubs/hubs.json")), new JsonSerializerOptions { IncludeFields = true });
    }

    // a squad of eight owned, their energies as the house would have them
    static readonly string[] Owned = { "mittens", "nibbles", "biscuit", "duchess", "bao", "pip", "mallow", "nimbo" };
    static readonly Dictionary<string, double> En = new Dictionary<string, double> { ["mittens"] = 22, ["nibbles"] = 64, ["biscuit"] = 18, ["duchess"] = 91, ["bao"] = 41, ["pip"] = 75, ["mallow"] = 12, ["nimbo"] = 55 };

    static int Shots(string dir)
    {
        BootRig();
        Directory.CreateDirectory(dir);
        double now = 1000; var tk = new Ticker(now); Ticker.Default = tk;
        string rec = "r=3,2,0;d=1;b=1450;n=6;p=";
        SleepFlowView New(bool open)
        {
            ResetRigs();
            var v = new SleepFlowView(W, H, Owned, () => now) { Energy = k => En.TryGetValue(k, out var e) ? e : 70, Unlocked = open, LoadRecord = () => rec, SaveRecord = s => rec = s, NeedText = "Buy a bed in the Bedroom catalog (from 240 coins)" };
            v.Open(SleepFlowView.Page.Games);
            return v;
        }
        void Shot(string name, SleepFlowView v, double ms = 0)
        {
            for (double t = 0; t <= ms; t += 33.3) { now += 33.3; tk.Tick(now); var p0 = v.Pieces(); SyncRigs(p0); RigHost.Frame(33.3); }
            now += 16; tk.Tick(now);
            var pieces = v.Pieces(); SyncRigs(pieces); RigHost.Frame(16);
            File.WriteAllText(Path.Combine(dir, name + ".svg"), Compose(pieces, W, H));
            Console.WriteLine("shot " + name + ": " + pieces.Count + " pieces");
        }
        // plays on while the game's page is up (`hold`: the player's finger, from the frame's number)
        void PlayOn(SleepFlowView v, int frames, Func<int, bool> hold)
        {
            for (int f = 0; f < frames && v.Now == SleepFlowView.Page.Play; f++) { v.Game.Hold = hold(f); now += 33.3; tk.Tick(now); var p = v.Pieces(); SyncRigs(p); RigHost.Frame(33.3); }
        }
        // 1. the games' page, locked and open
        var lk = New(false); Shot("1-games-locked", lk);
        var v1 = New(true); Shot("2-games", v1);
        // 2. the squad (the sleepiest five picked)
        v1.TestGo(SleepFlowView.Page.Pick); Shot("3-pick", v1);
        // 3. the hub, 4. the difficulties
        v1.TestGo(SleepFlowView.Page.Hub); Shot("4-hub", v1, 1400);
        v1.TestGo(SleepFlowView.Page.Levels); Shot("5-difficulty", v1);
        // 5. the night's card on easy and hard, then on medium the game: the fight, hiding with Mama at the door
        v1.TestRegular(SleepDiff.Easy); Shot("6-night-easy", v1, 300);
        v1.TestRegular(SleepDiff.Hard); Shot("6b-night-hard", v1, 300);
        v1.TestRegular(SleepDiff.Medium); Shot("6c-night-medium", v1, 300);
        v1.TestPlay();
        var g = v1.Game;
        bool fought = false, door = false, caught = false;
        for (int f = 0; f < 30 * 45 && !(fought && door); f++)
        {
            var G = g.G;
            g.Hold = Careful(g);
            now += 33.3; tk.Tick(now);
            var p = v1.Pieces(); SyncRigs(p); RigHost.Frame(33.3);
            if (!fought && G.Held && G.T > 2500 && G.Mult >= 2) { File.WriteAllText(Path.Combine(dir, "7-fight.svg"), Compose(p, W, H)); fought = true; Console.WriteLine("shot 7-fight"); }
            if (!door && G.V != null && G.V.Ph == "open" && G.V.U > 260 && G.Freeze <= 0) { File.WriteAllText(Path.Combine(dir, "8-hidden-mama.svg"), Compose(p, W, H)); door = true; Console.WriteLine("shot 8-hidden-mama"); }
        }
        // caught: a player who doesn't let go
        v1.TestRegular(SleepDiff.Easy); v1.TestPlay(); g = v1.Game;
        for (int f = 0; f < 30 * 40 && !caught; f++)
        {
            g.Hold = g.G.Freeze <= 0;
            now += 33.3; tk.Tick(now);
            var p = v1.Pieces(); SyncRigs(p); RigHost.Frame(33.3);
            if (g.G.Freeze > 0 && g.G.Freeze < 1500) { File.WriteAllText(Path.Combine(dir, "9-caught.svg"), Compose(p, W, H)); caught = true; Console.WriteLine("shot 9-caught"); }
        }
        // the results: each difficulty played to the end by the careful player (more sleep and coins the harder)
        foreach (var (d, nm) in new[] { (SleepDiff.Medium, "10-result"), (SleepDiff.Hard, "10b-result-hard"), (SleepDiff.Easy, "10c-result-easy") })
        {
            v1.TestRegular(d); v1.TestPlay(); g = v1.Game;
            PlayOn(v1, 30 * 60, f => Careful(v1.Game));
            Shot(nm, v1, 400);
        }
        // 6. Blitz: its first night's card, then the gates (the pop-up after night 1, after night 3: medium from
        // night 4), then a player who stops letting go
        v1.TestBlitz(); Shot("11-blitz-night1", v1, 300);
        v1.TestPlay();
        for (int night = 1; night <= 3; night++)
        {
            PlayOn(v1, 30 * 120, f => Careful(v1.Game));
            if (v1.Now != SleepFlowView.Page.Gate) { Console.WriteLine("no gate after night " + night + ": " + v1.Now + ", fun " + v1.Game.G.Fun); break; }
            if (night == 1 || night == 3) Shot("12-gate-night" + (night + 1), v1, 300);
            v1.TestGateGo();
        }
        // (it lets go when the ring says LET GO first, as a player would, or it never fights again)
        PlayOn(v1, 30 * 120, f => f < 30 * 10 ? Careful(v1.Game) : v1.Game.G.Freeze <= 0 && !v1.Game.G.MustRelease);
        Shot("13-blitz-result", v1, 400);
        // a run stopped at its first gate (Back): its points paid
        v1.TestBlitz(); v1.TestPlay();
        PlayOn(v1, 30 * 120, f => Careful(v1.Game));
        if (v1.Now == SleepFlowView.Page.Gate) { v1.Back(); Shot("13b-blitz-stopped", v1, 400); } else Console.WriteLine("no gate: " + v1.Now);
        Console.WriteLine("record: " + rec);
        return 0;
    }
}

static partial class Program
{
    /// <summary>The bedroom's BEDROOM GAMES button as House/View/HouseScreen.DrawSleepBtn draws it (the Yard Games
    /// button's place and height, hud.json's 142.672 x 34 frame px), open or locked: (markup, w, h).</summary>
    public static (string svg, float w, float h) SleepButton(bool open)
    {
        float h = 34;
        var st = new TextStyle { Font = "Fredoka_700Bold", Size = 15, Color = open ? "#6b3b12" : "#5d5560", LineHeight = 19, LetterSpacing = 0.6f };
        float tw = UiSvg.BoxWidth("BEDROOM GAMES", st), pad = open ? 14 : 30, w = Math.Max(142.672f, tw + 2 * pad);
        var u = new UiSvg(w, h).Box(0, 0, w, h, new BoxStyle
        {
            Gradient = open ? new[] { "#fff1b0", "#ffd650", "#f6a524", "#ffc84a" } : new[] { "#f4f1f2", "#d8d2d6", "#b9b1b6", "#cbc4c8" }, GradientStops = new[] { 0f, 0.4f, 0.76f, 1f }, Radius = 999,
            BorderWidth = 2.5f, BorderColor = open ? "#8a4a06" : "#6f666c", Shadows = new[] { new Shadow(open ? "rgba(138,74,6,0.45)" : "rgba(60,50,58,0.45)", 0, 3, 5) },
        });
        if (!open) u.Raw($"<g transform=\"translate(9 {UiSvg.F(h / 2 - 9)}) scale(.75)\"><rect x=\"5\" y=\"11\" width=\"14\" height=\"10\" rx=\"2.5\" fill=\"#5d5560\"/><path d=\"M8 11V8a4 4 0 0 1 8 0v3\" fill=\"none\" stroke=\"#5d5560\" stroke-width=\"2.6\" stroke-linecap=\"round\"/></g>");
        u.Text("BEDROOM GAMES", open ? 0 : 10, (h - 19) / 2, st, w, 0.5f);
        return (u.Markup, w, h);
    }

    /// <summary>`button <room.png> <dir>`: the bedroom (house-test roompics) with its button over it, locked and open
    /// (NEW on it), at the picture's scale (its width / 852 frame px).</summary>
    static int ButtonShots(string room, string dir)
    {
        Directory.CreateDirectory(dir);
        var png = File.ReadAllBytes(room);
        int pw = png[16] << 24 | png[17] << 16 | png[18] << 8 | png[19], ph = png[20] << 24 | png[21] << 16 | png[22] << 8 | png[23];
        double k = pw / 852.0;
        string bg = new Uri(Path.GetFullPath(room)).AbsoluteUri;
        string badge = File.ReadAllText(Path.Combine(Res, "House/hud/yard-new.xml"));
        foreach (var open in new[] { false, true })
        {
            var (svg, w, h) = SleepButton(open);
            double x = 852 - 22 - w, y = 14;
            var sb = new System.Text.StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{pw}\" height=\"{ph}\" viewBox=\"0 0 {pw} {ph}\"><image href=\"{bg}\" width=\"{pw}\" height=\"{ph}\"/>");
            sb.Append($"<g transform=\"scale({F(k)}) translate({F(x)} {F(y)})\">{Uniq(svg.Substring(svg.IndexOf('>') + 1, svg.LastIndexOf("</svg>", StringComparison.Ordinal) - svg.IndexOf('>') - 1))}</g>");
            if (open) sb.Append($"<g transform=\"scale({F(k)}) translate({F(x + w + 10 - 22)} {F(y - 11)})\">{Uniq(badge.Substring(badge.IndexOf('>') + 1, badge.LastIndexOf("</svg>", StringComparison.Ordinal) - badge.IndexOf('>') - 1))}</g>");
            sb.Append("</svg>");
            File.WriteAllText(Path.Combine(dir, open ? "0b-bedroom-button-new.svg" : "0a-bedroom-button-locked.svg"), sb.ToString());
        }
        return 0;
    }
}

static partial class Program
{
    /// <summary>`needs <room.png> <dir>`: the crib's moves for a low need (HouseCreatures: clean -> stinky, hunger ->
    /// feed_want5, energy -> idle_yawn), three squishies over the bedroom, at three moments of their moves.</summary>
    static int NeedShots(string room, string dir)
    {
        BootRig();
        Directory.CreateDirectory(dir);
        string bg = new Uri(Path.GetFullPath(room)).AbsoluteUri;
        var who = new[] { ("mittens", "stinky", "Smelly: needs a bath"), ("biscuit", "feed_want5", "Hungry"), ("nibbles", "idle_yawn", "Sleepy") };
        var ids = new int[3];
        for (int i = 0; i < 3; i++) { ids[i] = RigHost.Mount(who[i].Item1); for (int f = 0; f < 10; f++) RigHost.Frame(16); RigHost.Native("playMove", ids[i], who[i].Item1, who[i].Item2); }
        double[] at = { 900, 1700, 2600 };
        double t = 0; int shot = 0;
        foreach (var target in at)
        {
            while (t < target) { RigHost.Frame(33.3); t += 33.3; }
            var sb = new System.Text.StringBuilder("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"1040\" height=\"480\" viewBox=\"0 0 1040 480\">");
            sb.Append($"<image href=\"{bg}\" width=\"1040\" height=\"480\"/>");
            for (int i = 0; i < 3; i++)
            {
                var creature = RigHost.Svg(ids[i]);
                int a0 = creature.IndexOf('>') + 1, b0 = creature.LastIndexOf("</svg>", StringComparison.Ordinal);
                var vbm = System.Text.RegularExpressions.Regex.Match(creature.Substring(0, a0), "viewBox=\"([^\"]+)\"");
                string vb = vbm.Success ? vbm.Groups[1].Value : "0 0 100 100";
                double x = 190 + i * 250, y = 170, s = 190;
                sb.Append($"<svg x=\"{F(x)}\" y=\"{F(y)}\" width=\"{F(s)}\" height=\"{F(s)}\" viewBox=\"{vb}\" overflow=\"visible\">{Uniq(creature.Substring(a0, b0 - a0)).Replace("href=\"grain\"", "href=\"grain1024.png\"")}</svg>");
                var (wd, ww, wh) = SleepArt.Word(who[i].Item3, 20, "#fff", "#4a2a18");
                sb.Append($"<g transform=\"translate({F(x + s / 2 - ww / 2)} {F(y + s + 6)})\">{Uniq(wd.Substring(wd.IndexOf('>') + 1, wd.LastIndexOf("</svg>", StringComparison.Ordinal) - wd.IndexOf('>') - 1))}</g>");
            }
            sb.Append("</svg>");
            File.WriteAllText(Path.Combine(dir, $"needs-{shot++}.svg"), sb.ToString());
        }
        return 0;
    }
}

static partial class Program
{
    /// <summary>`twists <dir>`: Blitz's twist pictures (SleepFlowView.TwistPic, the gates' pop-ups): night n played until
    /// its new thing shows (the cat's paws under the door, the walker's feet, the lamp on...), then cropped to it:
    /// <dir>/twist-NN.svg at 600 x 429 px (the pop-up's 200 x 143 dp window at the phone's ~2.8 px a dp).</summary>
    static int TwistShots(string dir, int[] only = null)
    {
        BootRig();
        Directory.CreateDirectory(dir);
        const double SW = SleepArt.StageW, SH = SleepArt.StageH, Aspect = 200.0 / 143;
        string[] squad = { "mittens", "biscuit", "bao", "mallow", "duchess" };
        // rested (night 4: Bao worn out, the sleepiest by far)
        var rested = new Dictionary<string, double> { ["mittens"] = 88, ["biscuit"] = 80, ["bao"] = 90, ["mallow"] = 90, ["duchess"] = 95 };
        var tired = new Dictionary<string, double>(rested) { ["bao"] = 4 };
        static SleepSquishy Sleepiest(SleepGame G) { SleepSquishy w = null; foreach (var q in G.Sq) if (w == null || q.Dive > w.Dive) w = q; return w; }
        static bool Visiting(SleepGame G, string kind, string ph) => G.V != null && G.V.Kind == kind && (ph == null || G.V.Ph == ph);
        // each night: when to take it, and its crop in stage px (x, y, width; the height: width / Aspect)
        var nights = new (Func<SleepGame, int, bool> at, double x, double y, double w)[]
        {
            // 1 Lights Out: everybody under the quilt, Mama Paws at the door
            ((G, _) => Visiting(G, "mama", "open") && G.V.U > 320 && G.Freeze <= 0, 400, 4, 754),
            // 2 Just the Cat: four little paws under the door
            ((G, _) => Visiting(G, "cat", "walk") && G.V.U > G.V.Dur * 0.42, 822, 82, 348),
            // 3 Walking By: the big feet going past
            ((G, _) => Visiting(G, "walker", "walk") && G.V.U > G.V.Dur * 0.46, 822, 82, 348),
            // 4 The Sleepy One: the others hidden, the sleepiest still diving
            ((G, _) =>
            {
                if (G.Held || G.V == null || G.Freeze > 0) return false;
                var s = Sleepiest(G); if (s.C < 0.55 || s.C > 0.8) return false;
                foreach (var q in G.Sq) if (q != s && q.C < 1) return false;
                return true;
            }, 386, 150, 530),
            // 5 She Forgot Something: the door open again
            ((G, _) => G.V != null && G.V.Again && G.V.Ph == "open" && G.V.U > 240 && G.Freeze <= 0, 772, 40, 398),
            // 6 Feathers: a long fight, the air full of them
            ((G, _) => G.Held && G.Feathers > 2.2, 380, 10, 600),
            // 7 The Lamp: knocked on
            ((G, f) => G.Lamp && f > 12, 150, 92, 440),
            // 8 Alarm Clock: ringing
            ((G, _) => G.Ring > 0 && G.Ring < G.L.Fuse - 450, 170, 120, 400),
            // 9 Slippers: no steps, only the light under the door
            ((G, _) => G.V != null && G.V.Soft && G.V.Ph == "stop" && G.V.U > 60, 772, 40, 398),
            // 10 Pillow Riot: the fight, feathers and the lamp all at once
            ((G, f) => G.Held && G.Feathers > 1.5 && G.Lamp && f > 12, 260, 0, 754),
        };
        // night n with this seed, the rigs moving from frame `rigsFrom` on: the frame its moment comes (-1: never);
        // `shoot`: that frame's crop written
        int Run(int n, int seed, int rigsFrom, bool shoot)
        {
            var (at, cx, cy, cw) = nights[n];
            ResetRigs();
            var g = new SleepPlay((float)SW, (float)SH) { ShowHud = false };
            g.Begin(false, SleepDiff.Medium, squad, n == 3 ? tired : rested, 777 + 31 * seed, SleepLevels.At(n, SleepDiff.Medium));
            double now = 1000; int lampOn = 0;
            for (int f = 0; f < 30 * 90; f++, now += 33.3)
            {
                var G = g.G;
                G.Hearts = 3; G.Left = Math.Max(G.Left, 30000); G.Fun = Math.Min(G.Fun, 70);   // (the night never ends)
                lampOn = G.Lamp ? lampOn + 1 : 0;
                var V = G.V;
                // the player: fights, lets go when the door's about to open; leaves the lamp and the clock alone
                bool hide = V != null && (V.Kind == "mama" || V.Kind == "tease" || V.Kind == "alarm") && (V.Ph == "handle" || V.Ph == "open" || V.Ph == "linger" || (V.Ph == "stop" && V.U > 200));
                // (night 1's: hidden just in time, PERFECT)
                if (n == 0 && V != null && V.Ph == "stop") hide = false;
                if (n == 0 && V != null && V.Ph == "handle") hide = V.U > 120;
                g.Hold = now > 2200 && G.Freeze <= 0 && !hide;
                var pieces = g.Frame(now);
                if (f >= rigsFrom) { SyncRigs(pieces); RigHost.Frame(33.3); }
                if (now > 3000 && at(G, lampOn))
                {
                    if (!shoot) return f;
                    double ch = cw / Aspect;
                    double x = Math.Max(0, Math.Min(SW - cw, cx)), y = Math.Max(0, Math.Min(SH - ch, cy));
                    var svg = Compose(pieces, (float)SW, (float)SH);
                    string head = $"width=\"{F(SW)}\" height=\"{F(SH)}\" viewBox=\"0 0 {F(SW)} {F(SH)}\"";
                    if (!svg.Contains(head)) throw new Exception("compose's head changed");
                    svg = svg.Replace(head, $"width=\"600\" height=\"429\" viewBox=\"{F(x)} {F(y)} {F(cw)} {F(ch)}\" preserveAspectRatio=\"xMidYMid slice\"");
                    string name = "twist-" + (n + 1).ToString("00");
                    File.WriteAllText(Path.Combine(dir, name + ".svg"), svg);
                    Console.WriteLine($"{name}: {G.L.Name}, seed {seed}, {G.T / 1000:0.0} s in");
                    return f;
                }
            }
            return -1;
        }
        foreach (int n in only ?? new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 })
        {
            // found with the rules alone (quick), then played again with the rigs for its last two seconds
            int seed = 1, hit = -1;
            for (; seed <= 40 && hit < 0; seed++) hit = Run(n, seed, int.MaxValue, false);
            if (hit < 0) { Console.WriteLine("twist-" + (n + 1).ToString("00") + ": its moment never came"); return 1; }
            Run(n, seed - 1, Math.Max(0, hit - 60), true);
        }
        return 0;
    }
}
