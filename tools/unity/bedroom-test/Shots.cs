// The flow's pages and the game's moments, each one SVG (<dir>/<name>.svg), as Unity draws them: the Bedroom Games
// page (open and locked), WHO'S SLEEPING OVER with the squad's sleep meters, the hub, PICK A DIFFICULTY, the night's
// card on each difficulty, the game (the fight, everyone hidden with Mama at the door, caught), the results on each
// difficulty, and Blitz: its first night's card, two gates' pop-ups (the next night's twist), the run's result, a run
// stopped at a gate.
// TwistShots: Blitz's twist pictures (each night's new thing at its moment in the game).
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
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
        v1.TestGo(SleepFlowView.Page.Rules); Shot("4b-how-to-play", v1);
        { var nx = (x: W / 2 + 93f, y: H - 32f); for (int i = 0; i < 3; i++) { v1.Down(nx.x, nx.y); v1.Up(nx.x, nx.y); } Shot("4c-how-to-play-night4", v1); for (int i = 0; i < 6; i++) { v1.Down(nx.x, nx.y); v1.Up(nx.x, nx.y); } Shot("4d-how-to-play-night10", v1); v1.Down(W / 2, H - 32f); v1.Up(W / 2, H - 32f); if (v1.Now != SleepFlowView.Page.Hub) Console.WriteLine("GOT IT! left HOW TO PLAY in " + v1.Now); }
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
        // the party bar filled: WHAT A PARTY! (a night held near full by the careful player until it fills)
        v1.TestRegular(SleepDiff.Easy); v1.TestPlay(); g = v1.Game;
        for (int f = 0; f < 30 * 30 && g.G.Over == null; f++)
        {
            g.G.Party = Math.Max(g.G.Party, 97);
            g.Hold = Careful(g);
            now += 33.3; tk.Tick(now);
            var p = v1.Pieces(); SyncRigs(p); RigHost.Frame(33.3);
        }
        if (g.G.Over == "full") Shot("9b-full", v1, 250); else Console.WriteLine("no full night: " + g.G.Over);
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
        for (int night = 1; night <= 9; night++)
        {
            for (int f = 0; f < 30 * 120 && v1.Now == SleepFlowView.Page.Play && v1.Game.G.Night < night; f++) PlayOn(v1, 1, _ => Careful(v1.Game));
            if (v1.Now != SleepFlowView.Page.Play) { Console.WriteLine("the run ended in night " + (v1.Game.G.Night + 1) + ": " + v1.Now); break; }
            PlayOn(v1, 24, _ => Careful(v1.Game)); Shot("12-night" + (night + 1), v1, 1);
        }
        // (it lets go when the ring says LET GO first, as a player would, or it never fights again)
        PlayOn(v1, 30 * 120, f => f < 30 * 10 ? Careful(v1.Game) : v1.Game.G.Freeze <= 0 && !v1.Game.G.MustRelease);
        Shot("13-blitz-result", v1, 400);
        // a run left in its second night (Back): its points paid, once
        v1.TestBlitz(); v1.TestPlay();
        for (int f = 0; f < 30 * 120 && v1.Now == SleepFlowView.Page.Play && v1.Game.G.Night < 1; f++) PlayOn(v1, 1, _ => Careful(v1.Game));
        PlayOn(v1, 60, _ => Careful(v1.Game)); v1.Back(); Shot("13b-blitz-left", v1, 400);
        if (v1.Now != SleepFlowView.Page.Result) Console.WriteLine("left in night 2, no result: " + v1.Now);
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
    // ---- Blitz's twist pictures --------------------------------------------------------------------------------------
    // the pictures' signs, in stage px (a finger's tip, a badge's middle at x, y)
    const string HandPath = "<path d=\"M22 10Q22 0 30 0Q38 0 38 10L38 48Q38 42 46 42Q54 42 54 50L54 54Q54 48 62 48Q70 48 70 56L70 60Q70 54 77 54Q84 54 84 62L84 84Q84 112 58 113L44 113Q30 113 22 101L5 74Q1 66 9 63Q16 60 21 68L22 72Z\" fill=\"#fff\" stroke=\"#4a2a18\" stroke-width=\"4.5\" stroke-linejoin=\"round\"/>";
    static string Sign(string kind, double x, double y, double k = 1)
    {
        string inner = kind switch
        {
            // hold: the finger down, its press rings
            "hold" => "<circle r=\"34\" fill=\"none\" stroke=\"#ff6f91\" stroke-width=\"5\" opacity=\".6\"/><circle r=\"20\" fill=\"#ff6f91\" fill-opacity=\".35\" stroke=\"#ff6f91\" stroke-width=\"5\"/><g transform=\"translate(-30 2)\">" + HandPath + "</g>",
            // let go: the finger up off its place, an arrow up
            "up" => "<circle r=\"20\" fill=\"none\" stroke=\"#fff\" stroke-width=\"4\" stroke-dasharray=\"7 6\"/><g transform=\"translate(-22 28)\">" + HandPath + "</g><path d=\"M-44 30l18-24l18 24h-11v22h-14v-22z\" fill=\"#8fd0f2\" stroke=\"#4a2a18\" stroke-width=\"4\" stroke-linejoin=\"round\"/>",
            // tap: the finger on it, a burst
            "tap" => "<path d=\"M-30-30l-12-12M0-38v-16M30-30l12-12M-38 0h-16M38 0h16\" stroke=\"#4a2a18\" stroke-width=\"10\" stroke-linecap=\"round\"/><path d=\"M-30-30l-12-12M0-38v-16M30-30l12-12M-38 0h-16M38 0h16\" stroke=\"#ffe066\" stroke-width=\"5\" stroke-linecap=\"round\"/><g transform=\"translate(-30 2)\">" + HandPath + "</g>",
            "yes" => "<circle r=\"34\" fill=\"#4cc36b\" stroke=\"#fff\" stroke-width=\"6\"/><path d=\"M-16 1l11 11l21-22\" fill=\"none\" stroke=\"#fff\" stroke-width=\"9\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>",
            "no" => "<circle r=\"34\" fill=\"#ff6b6b\" stroke=\"#fff\" stroke-width=\"6\"/><path d=\"M-13-13l26 26M13-13l-26 26\" stroke=\"#fff\" stroke-width=\"9\" stroke-linecap=\"round\"/>",
            "zz" => "<circle r=\"30\" fill=\"#5a62b8\" stroke=\"#fff\" stroke-width=\"5\"/><path d=\"M-18-11h15l-15 17h15M3-2h12l-12 13h12\" fill=\"none\" stroke=\"#fff\" stroke-width=\"5\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>",
            "mute" => "<circle r=\"34\" fill=\"#5a62b8\" stroke=\"#fff\" stroke-width=\"5\"/><path d=\"M-20-8h9l12-11v38l-12-11h-9z\" fill=\"#fff\" stroke=\"#fff\" stroke-width=\"3\" stroke-linejoin=\"round\"/><path d=\"M8-9l14 18M22-9l-14 18\" stroke=\"#ff8fa0\" stroke-width=\"5\" stroke-linecap=\"round\"/>",
            "eye" => "<circle r=\"34\" fill=\"#5a62b8\" stroke=\"#fff\" stroke-width=\"5\"/><path d=\"M-22 0Q0-22 22 0Q0 22-22 0Z\" fill=\"#fff\" stroke=\"#fff\" stroke-width=\"2\"/><circle r=\"8\" fill=\"#2b1a3a\"/><circle cx=\"3\" cy=\"-3\" r=\"2.5\" fill=\"#fff\"/>",
            _ => throw new ArgumentException(kind),
        };
        return $"<g transform=\"translate({F(x)} {F(y)}) scale({F(k)})\">{inner}</g>";
    }

    /// <summary>One of a night's three pictures: the night, how the player plays it, the moment, its crop (stage px:
    /// x, y, width; the height: width / 1.25) and its signs (Zz: over that squishy).</summary>
    sealed class Shot3
    {
        public int Night; public string Play = "careful"; public Func<SleepGame, TwistCtx, bool> At;
        public double X, Y, W; public (string kind, double x, double y)[] Signs = Array.Empty<(string, double, double)>();
        public string Zz;
        /// <summary>The moment is a catch (taken while the game stands still).</summary>
        public bool Caught;
        /// <summary>Staged: a squad of its own (rested), and the air full of feathers whenever they fight (a long fight's).</summary>
        public string[] Squad; public bool FullFeathers;
    }
    sealed class TwistCtx { public int LampOn, Ringing; public bool Tapped; }

    /// <summary>`twists <dir> [nights]`: Blitz's twist pictures (SleepFlowView.TwistPic, the pop-ups' three pictures a
    /// night, also regular mode's cards and How to Play): each night played until its moment shows (Mama at the door, the
    /// cat's paws, the walker's feet, the lamp on, ...), cropped to it, with a sign or two (a finger holding, letting go,
    /// tapping; right or wrong; Zz; no sound; watch): <dir>/twist-NN-a|b|c.svg at 704 x 563 px (shown ~250 dp wide, the
    /// A15's ~2.8 px a dp).</summary>
    static int TwistShots(string dir, int[] only = null)
    {
        BootRig();
        Directory.CreateDirectory(dir);
        const double SW = SleepArt.StageW, SH = SleepArt.StageH, Aspect = 1.25;
        const int PW = 704, PH = 563;
        string[] squad = { "mittens", "biscuit", "bao", "mallow", "duchess" };
        // rested (night 4: Bao worn out, the sleepiest by far)
        var rested = new Dictionary<string, double> { ["mittens"] = 88, ["biscuit"] = 80, ["bao"] = 90, ["mallow"] = 90, ["duchess"] = 95 };
        var tired = new Dictionary<string, double>(rested) { ["bao"] = 4 };
        static SleepSquishy Sleepiest(SleepGame G) { SleepSquishy w = null; foreach (var q in G.Sq) if (w == null || q.Dive > w.Dive) w = q; return w; }
        static bool Is(SleepGame G, string kind, string ph) => G.V != null && G.V.Kind == kind && (ph == null || G.V.Ph == ph);
        static double K(SleepGame G) => G.V == null ? 0 : G.V.U / G.V.Dur;
        // nobody stopped at the door: they fight, not hug their pillows scared (SleepPlay.Animate's "scared")
        static bool Calm(SleepGame G) => G.V == null || !(G.V.Ph == "handle" || G.V.Ph == "stop" && (G.V.Kind == "mama" || G.V.Kind == "tease"));
        static bool AllHidden(SleepGame G, double c = 0.97) { foreach (var q in G.Sq) if (q.C < c) return false; return true; }
        static double MeanC(SleepGame G) { double s = 0; foreach (var q in G.Sq) s += q.C; return s / G.Sq.Length; }
        // the crops: the bed, the door, the two, the lamp, the clock, wide
        (double, double, double) Bed = (380, 40, 560), Door = (850, 90, 320), DoorBed = (540, 30, 630), Open = (520, 20, 650), Wide = (495, 0, 675), DoorNear = (700, 30, 470), Scared = (400, 0, 675);
        Shot3 P(int night, Func<SleepGame, TwistCtx, bool> at, (double x, double y, double w) crop, string play = "careful", params (string, double, double)[] signs) =>
            new Shot3 { Night = night, At = at, X = crop.x, Y = crop.y, W = crop.w, Play = play, Signs = signs };
        var shots = new[]
        {
            // 1 Lights Out: hold to fight; feet at the door (they hug their pillows, scared): let go; hidden in time
            P(0, (G, c) => G.Held && G.Mult >= 2 && G.V == null, Bed, "careful", ("hold", 840, 330)),
            P(0, (G, c) => Is(G, "mama", "stop") && G.Held && G.V.U > 450, Scared, "late", ("up", 960, 375)),
            P(0, (G, c) => Is(G, "mama", "open") && G.V.U > 300, Open, "perfect", ("yes", 665, 90)),
            // 2 Just the Cat: little paws; hiding for it (no); fighting on (yes)
            P(1, (G, c) => Is(G, "cat", "walk") && K(G) > 0.42, Door),
            P(1, (G, c) => Is(G, "cat", "walk") && K(G) > 0.5 && AllHidden(G), Wide, "hideAll", ("no", 635, 70)),
            P(1, (G, c) => Is(G, "cat", "walk") && K(G) > 0.45 && G.Held && G.Mult >= 2, Wide, "careful", ("yes", 635, 70)),
            // 3 Walking By: big feet; walking by, fight on; they stop (scared): hide
            P(2, (G, c) => Is(G, "walker", "walk") && K(G) > 0.25 && K(G) < 0.45, Door),
            P(2, (G, c) => Is(G, "walker", "walk") && K(G) > 0.55 && G.Held, Wide, "careful", ("yes", 635, 70)),
            P(2, (G, c) => Is(G, "mama", "stop") && G.Held && G.V.U > 450, Scared, "late", ("up", 960, 375)),
            // 4 The Sleepy One: the sleepy one; still diving; let go early, all hidden
            new Shot3 { Night = 3, At = (G, c) => G.Held && G.Mult >= 2 && G.V == null, X = 386, Y = 116, W = 530, Zz = "bao" },
            new Shot3 { Night = 3, At = (G, c) => { if (G.Held || G.V == null) return false; var s = Sleepiest(G); if (s.C < 0.55 || s.C > 0.8) return false; foreach (var q in G.Sq) if (q != s && q.C < 1) return false; return true; }, X = 386, Y = 116, W = 530, Zz = "bao" },
            P(3, (G, c) => Is(G, "mama", "open") && G.V.U > 200 && AllHidden(G, 1), Open, "early", ("yes", 665, 90)),
            // 5 She Forgot Something: she looks; the door shuts (she's still there); she looks again
            P(4, (G, c) => Is(G, "mama", "open") && !G.V.Again && G.V.Back && G.V.U > 300, DoorNear),
            P(4, (G, c) => Is(G, "mama", "linger") && G.V.U > 150, DoorNear),
            P(4, (G, c) => Is(G, "mama", "open") && G.V.Again && G.V.U > 200, DoorNear, "careful", ("yes", 835, 85)),
            // 6 Feathers: they fly; still in the air when she looks: caught; landed before she looks
            P(5, (G, c) => G.Held && G.Feathers > 2.2 && Calm(G), (380, 10, 600), "careful", ("hold", 880, 330)),
            new Shot3 { Night = 5, Play = "late", Caught = true, Squad = new[] { "mittens", "nibbles", "biscuit", "duchess" }, FullFeathers = true, At = (G, c) => G.Freeze > 0 && G.Freeze < 1900 && G.Feathers > 0.3 && AllHidden(G, 1) && G.V != null && G.V.Ph == "open", X = 520, Y = 20, W = 650, Signs = new[] { ("no", 665.0, 90.0) } },
            P(5, (G, c) => Is(G, "mama", "open") && G.V.U > 200 && G.Feathers == 0, Open, "careful", ("yes", 665, 90)),
            // 7 The Lamp: on; tap it off; hidden with it off
            P(6, (G, c) => G.Lamp && c.LampOn >= 8 && c.LampOn <= 14, (150, 92, 440)),
            P(6, (G, c) => G.Lamp && c.LampOn == 14, (150, 92, 440), "tapLamp", ("tap", 310, 236)),
            P(6, (G, c) => c.Tapped && Is(G, "mama", "open") && G.V.U > 200 && !G.Lamp, (220, 0, 675), "tapLamp", ("yes", 360, 65)),
            // 8 Alarm Clock: ringing; tap it quiet; or Mama comes running
            P(7, (G, c) => G.Ring > 0 && c.Ringing >= 8 && c.Ringing <= 14, (170, 120, 400)),
            P(7, (G, c) => G.Ring > 0 && c.Ringing == 14, (170, 120, 400), "tapClock", ("tap", 352, 268)),
            P(7, (G, c) => Is(G, "alarm", "open") && G.V.U > 150, DoorNear, "careful", ("no", 835, 85)),
            // 9 Slippers: no sound; watch the door; hidden
            P(8, (G, c) => G.V != null && G.V.Soft && G.V.Ph == "walk" && K(G) > 0.5, Door, "careful", ("mute", 1120, 140)),
            P(8, (G, c) => G.V != null && G.V.Soft && G.V.Ph == "stop" && G.V.U > 60, Door, "careful", ("eye", 1120, 140)),
            P(8, (G, c) => G.V != null && G.V.Soft && G.V.Ph == "open" && G.V.U > 200, Open, "careful", ("yes", 665, 90)),
            // 10 Pillow Riot: everything at once
            P(9, (G, c) => G.Held && G.Feathers > 1.5 && G.Lamp && c.LampOn > 12 && Calm(G), (260, 0, 675)),
            P(9, (G, c) => G.Ring > 0 && c.Ringing > 10 && G.Lamp, (150, 60, 560)),
            P(9, (G, c) => Is(G, "mama", "open") && G.V.U > 200, Open, "tapBoth", ("yes", 665, 90)),
        };
        // shot i with this seed, the rigs moving from frame `rigsFrom` on: the frame its moment comes (-1: never);
        // `shoot`: that frame's crop written
        int Run(int i, int seed, int rigsFrom, bool shoot)
        {
            var sh = shots[i]; int n = sh.Night;
            ResetRigs();
            var g = new SleepPlay((float)SW, (float)SH) { ShowHud = false };
            g.Begin(false, SleepDiff.Medium, sh.Squad ?? squad, sh.Squad != null ? null : n == 3 ? tired : rested, 777 + 31 * seed, SleepLevels.At(n, SleepDiff.Medium));
            double now = 1000; var c = new TwistCtx();
            for (int f = 0; f < 30 * 90; f++, now += 33.3)
            {
                var G = g.G;
                G.Hearts = 3; G.Left = Math.Max(G.Left, 30000); G.Party = Math.Min(G.Party, 70);   // (the night never ends)
                if (sh.FullFeathers && G.Held) G.Feathers = 5;
                c.LampOn = G.Lamp ? c.LampOn + 1 : 0; c.Ringing = G.Ring > 0 ? c.Ringing + 1 : 0;
                var V = G.V;
                // the player: fights, hides from Mama (careful: once she's stopped a moment; early: as she stops;
                // perfect: just before the door opens; late: as the handle turns; hideAll: from anything at the door),
                // taps if it's told to
                bool mama = V != null && (V.Kind == "mama" || V.Kind == "tease" || V.Kind == "alarm"), hide = sh.Play switch
                {
                    "early" => mama && V.Ph != "walk" && V.Ph != "leave",
                    "perfect" => mama && (V.Ph == "open" || V.Ph == "linger" || (V.Ph == "handle" && V.U > 120)),
                    "late" => mama && (V.Ph == "open" || V.Ph == "linger" || V.Ph == "handle"),
                    "hideAll" => V != null && V.Ph != "leave",
                    _ => mama && (V.Ph == "handle" || V.Ph == "open" || V.Ph == "linger" || (V.Ph == "stop" && V.U > 200)),
                };
                if ((sh.Play == "tapLamp" || sh.Play == "tapBoth") && c.LampOn >= 15 && g.TapLamp()) c.Tapped = true;
                if ((sh.Play == "tapClock" || sh.Play == "tapBoth") && c.Ringing >= 15 && g.TapAlarm()) c.Tapped = true;
                g.Hold = now > 2200 && G.Freeze <= 0 && !hide && !G.MustRelease;
                var pieces = g.Frame(now);
                if (f >= rigsFrom) { SyncRigs(pieces); RigHost.Frame(33.3); }
                if (now > 3000 && (sh.Caught || G.Freeze <= 0) && sh.At(G, c))
                {
                    if (!shoot) return f;
                    double ch = sh.W / Aspect, x = Math.Max(0, Math.Min(SW - sh.W, sh.X)), y = Math.Max(0, Math.Min(SH - ch, sh.Y));
                    var signs = new StringBuilder();
                    foreach (var (kind, sx, sy) in sh.Signs) signs.Append(Sign(kind, sx, sy));
                    if (sh.Zz != null)
                        foreach (var pc in pieces)
                            if (pc.Rig != null && pc.Rig.Key == sh.Zz) { var m = pc.Transform; signs.Append(Sign("zz", m.A * 80 + m.C * 4 + m.E, m.B * 80 + m.D * 4 + m.F, 0.85)); break; }
                    var svg = Compose(pieces, (float)SW, (float)SH);
                    svg = svg.Substring(0, svg.Length - "</svg>".Length) + signs + "</svg>";
                    string head = $"width=\"{F(SW)}\" height=\"{F(SH)}\" viewBox=\"0 0 {F(SW)} {F(SH)}\"";
                    if (!svg.Contains(head)) throw new Exception("compose's head changed");
                    svg = svg.Replace(head, $"width=\"{PW}\" height=\"{PH}\" viewBox=\"{F(x)} {F(y)} {F(sh.W)} {F(ch)}\" preserveAspectRatio=\"xMidYMid slice\"");
                    string name = TwistName(i);
                    File.WriteAllText(Path.Combine(dir, name + ".svg"), svg);
                    Console.WriteLine($"{name}: {G.L.Name}, seed {seed}, {G.T / 1000:0.0} s in");
                    return f;
                }
            }
            return -1;
        }
        for (int i = 0; i < shots.Length; i++)
        {
            if (only != null && Array.IndexOf(only, shots[i].Night) < 0) continue;
            // found with the rules alone (quick), then played again with the rigs for its last two seconds
            int seed = 1, hit = -1;
            for (; seed <= 60 && hit < 0; seed++) hit = Run(i, seed, int.MaxValue, false);
            if (hit < 0) { Console.WriteLine(TwistName(i) + ": its moment never came"); return 1; }
            Run(i, seed - 1, Math.Max(0, hit - 60), true);
        }
        return 0;
    }
    static string TwistName(int i) => "twist-" + (i / 3 + 1).ToString("00") + "-" + (char)('a' + i % 3);
}
