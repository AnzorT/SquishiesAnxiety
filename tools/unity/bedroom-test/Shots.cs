// The flow's pages and the game's moments, each one SVG (<dir>/<name>.svg), as Unity draws them: the Bedroom Games
// page (open and locked), WHO'S SLEEPING OVER with the squad's sleep meters, the hub, the nights, a night's card, the
// game (the fight, everyone hidden with Mama at the door, caught), and the results (a night, a Blitz run); the nights on
// easy and hard, a hard night's card and the results on hard (more sleep and coins) and easy (no coins).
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
        string rec = "s=3,2,0,0,0,0,0,0,0,0;b=1450;p=";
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
        // 1. the games' page, locked and open
        var lk = New(false); Shot("1-games-locked", lk);
        var v1 = New(true); Shot("2-games", v1);
        // 2. the squad (the sleepiest five picked)
        v1.TestGo(SleepFlowView.Page.Pick); Shot("3-pick", v1);
        // 3. the hub, 4. the nights
        v1.TestGo(SleepFlowView.Page.Hub); Shot("4-hub", v1, 1400);
        v1.TestGo(SleepFlowView.Page.Levels); Shot("5-nights", v1);
        // the nights on easy and hard (each its own stars), then back to medium
        v1.TestDiff(SleepDiff.Easy); Shot("5b-nights-easy", v1);
        v1.TestDiff(SleepDiff.Hard); Shot("5c-nights-hard", v1);
        v1.TestDiff(SleepDiff.Medium);
        // 5. a night's card, then the game: the fight, hiding with Mama at the door
        v1.TestIntro(2); Shot("6-night-card", v1, 300);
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
        v1.TestIntro(0); v1.TestPlay(); g = v1.Game;
        for (int f = 0; f < 30 * 40 && !caught; f++)
        {
            g.Hold = g.G.Freeze <= 0;
            now += 33.3; tk.Tick(now);
            var p = v1.Pieces(); SyncRigs(p); RigHost.Frame(33.3);
            if (g.G.Freeze > 0 && g.G.Freeze < 1500) { File.WriteAllText(Path.Combine(dir, "9-caught.svg"), Compose(p, W, H)); caught = true; Console.WriteLine("shot 9-caught"); }
        }
        // the results: a night played to the end by the careful player, then a Blitz run
        v1.TestIntro(1); v1.TestPlay(); g = v1.Game;
        for (int f = 0; f < 30 * 60 && v1.Now == SleepFlowView.Page.Play; f++) { g.Hold = Careful(g); now += 33.3; tk.Tick(now); var p = v1.Pieces(); SyncRigs(p); RigHost.Frame(33.3); }
        Shot("10-result", v1, 400);
        // the same night on hard (more sleep, more coins) and on easy (no coins)
        foreach (var (d, nm) in new[] { (SleepDiff.Hard, "10b-result-hard"), (SleepDiff.Easy, "10c-result-easy") })
        {
            v1.TestDiff(d); v1.TestIntro(1); if (d == SleepDiff.Hard) Shot("6b-night-card-hard", v1, 300); v1.TestPlay(); g = v1.Game;
            for (int f = 0; f < 30 * 60 && v1.Now == SleepFlowView.Page.Play; f++) { g.Hold = Careful(g); now += 33.3; tk.Tick(now); var p = v1.Pieces(); SyncRigs(p); RigHost.Frame(33.3); }
            Shot(nm, v1, 400);
        }
        v1.TestDiff(SleepDiff.Medium);
        v1.TestIntro(10); v1.TestPlay(); g = v1.Game;
        for (int f = 0; f < 30 * 80 && v1.Now == SleepFlowView.Page.Play; f++) { g.Hold = f < 30 * 25 ? Careful(g) : g.G.Freeze <= 0; now += 33.3; tk.Tick(now); var p = v1.Pieces(); SyncRigs(p); RigHost.Frame(33.3); }
        Shot("11-blitz-result", v1, 400);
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
