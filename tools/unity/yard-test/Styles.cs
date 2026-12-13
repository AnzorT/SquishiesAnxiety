// `styles`: the games' styles (2026-12-13): with only some of a game's styles owned (YardJs.Locks, as HouseYard.StyleLocks
// hands them over, best first), the intro picks the best one owned and marks the others locked; Slide & Splash's run is as
// long as its slide (Rainbow 43,200, Gold 34,000, Wooden and Orange 25,000: the distance left, LEN / 14.4 m, on the timer
// at the start, within the few metres the sled starts behind the line), also when another owned slide is picked on the
// sheet before PLAY; Hoop Shot is drawn gold only in Gold. Prints what it sees; exit 1 if any check fails.
using System;
using System.Collections.Generic;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;

static partial class Program
{
    static int Styles()
    {
        int bad = 0;
        void Check(bool ok, string what) { Console.WriteLine((ok ? "  ok   " : "  FAIL ") + what); if (!ok) bad++; }
        string Need(string n) => "Buy the " + n + " in the Backyard catalog";
        // (game, owned options (best first, as HouseYard.Styles lists them), what's expected on: the best owned; then the
        // option tapped on the sheet before PLAY, or -1)
        string R = Need("Rainbow Wave Slide"), Gd = Need("Gilded Garden Slide"), Wd = Need("Wooden Playground Slide");
        Dictionary<string, string> Sl(string r, string g, string w) => new Dictionary<string, string> { ["rainbow"] = r, ["gold"] = g, ["wood"] = w, ["orange"] = null };
        var cases = new (string game, Dictionary<string, string> locks, string on, int tap, string ride)[]
        {
            ("slide", Sl(R, Gd, null), "Wooden", -1, "Wooden"),
            ("slide", Sl(R, null, null), "Gold", -1, "Gold"),
            ("slide", Sl(null, Gd, Wd), "Rainbow", -1, "Rainbow"),
            ("slide", Sl(R, Gd, null), "Wooden", 0, "Orange"),     // (Orange: free, the sheet's first option)
            ("slide", Sl(R, null, null), "Gold", 3, "Wooden"),     // (Wooden: the sheet's fourth)
            ("slide", Sl(R, null, null), "Gold", 1, "Gold"),       // (Rainbow locked: the tap doesn't pick it here, as YardScreen doesn't pass it on)
            ("tramp", new Dictionary<string, string> { ["sport"] = Need("Round Sport Trampoline with Safety Pad"), ["old"] = null }, "Old Trampoline", -1, null),
            ("tramp", new Dictionary<string, string> { ["sport"] = null, ["old"] = null }, "Sport Trampoline", -1, null),
            ("hoop", new Dictionary<string, string> { ["gold"] = Need("Gilded Driveway Basketball Hoop"), ["classic"] = null }, "Classic", -1, null),
            ("hoop", new Dictionary<string, string> { ["gold"] = null, ["classic"] = Need("Driveway Basketball Hoop") }, "Gold", -1, null),
            ("hoop", new Dictionary<string, string> { ["gold"] = null, ["classic"] = null }, "Gold", -1, null),
        };
        var meters = new Dictionary<string, double> { ["Wooden"] = 25000 / 14.4, ["Orange"] = 25000 / 14.4, ["Gold"] = 34000 / 14.4, ["Rainbow"] = 43200 / 14.4 };
        foreach (var (game, locks, on, tap, ride) in cases)
        {
            YardJs.Locks(game, locks);
            if (!YardJs.Open(game, "mittens")) { Check(false, game + ": opens"); continue; }
            for (int i = 0; i < 30; i++) RigHost.Frame(16);
            var u = YardJs.Ui();
            var opts = u.IntroSheet?.Opts ?? new List<(string label, bool on, string need)>();
            Console.WriteLine($"{game}, owned [{string.Join(", ", Owned(locks))}]: " + string.Join("  ", opts.ConvertAll(o => (o.on ? "*" : "") + o.label + (string.IsNullOrEmpty(o.need) ? "" : " (locked: " + o.need + ")"))));
            var picked = opts.Find(o => o.on);
            Check(picked.label == on, $"{game}: {on} picked");
            int locked = 0; foreach (var v in locks.Values) if (v != null) locked++;
            Check(opts.FindAll(o => !string.IsNullOrEmpty(o.need)).Count == locked, $"{game}: {locked} locked");
            if (game == "slide")
            {
                // a tap on an option: a locked one is YardScreen's (it says what to buy and doesn't pass the tap on)
                if (tap >= 0 && tap < opts.Count && string.IsNullOrEmpty(opts[tap].need)) { YardJs.Click("opt", tap); for (int i = 0; i < 5; i++) RigHost.Frame(16); }
                YardJs.Click("play");
                for (int i = 0; i < 90; i++) RigHost.Frame(16);
                var t = YardJs.Ui().Time;
                Console.WriteLine($"  the run ({ride}): {t} at the start");
                double m = double.TryParse(t.Replace(" m", ""), out var mv) ? mv : -1;
                Check(Math.Abs(m - meters[ride]) < 15, $"slide: {ride} is about {meters[ride]:0} m (LEN {meters[ride] * 14.4:0}; the sled starts a little behind the line)");
                if (tap < 0)
                {
                    // ridden to the end with no steering (it hits what's in its lane): reaches the pool and finishes
                    int fr = 90; while (fr < 40000 && YardJs.Ui().Phase != "result") { RigHost.Frame(16); fr++; }
                    Console.WriteLine($"  finished after {fr * 16 / 1000.0:0.0} s of game time, unsteered: {YardJs.Ui().Res?.Sub}");
                    Check(fr < 40000, $"slide: {ride} run finishes");
                }
            }
            if (game == "hoop")
            {
                // the hoop drawn in the picked style: the gold rim (#f2c24e) only with Gold, the orange one (#f07a2e) only with Classic
                YardJs.Click("play");
                for (int i = 0; i < 60; i++) RigHost.Frame(16);
                var mk = new System.Text.StringBuilder(); foreach (var el in YardJs.Stage()) if (YardJs.Tag(el) == "svg") mk.Append(YardJs.Markup(el));
                bool g = mk.ToString().Contains("stroke=\"#f2c24e\""), o = mk.ToString().Contains("stroke=\"#f07a2e\"");   // (the ball may carry #f07a2e in a gradient: strokes only)
                Check(on == "Gold" ? g && !o : o && !g, $"hoop: drawn {(on == "Gold" ? "gold" : "classic")} (gold rim {g}, orange rim {o})");
            }
            YardJs.Close();
            for (int i = 0; i < 5; i++) RigHost.Frame(16);
        }
        YardJs.Locks(null, null);
        return bad > 0 ? 1 : 0;
    }
    static IEnumerable<string> Owned(Dictionary<string, string> l) { foreach (var kv in l) if (kv.Value == null) yield return kv.Key; }
}

static partial class Program
{
    // `styleshots <dir>`: Slide & Splash's, Bounce Up's and Hoop Shot's how-to sheets with only the cheapest style owned (the
    // others greyed with a padlock), the slide's as a locked style's tap leaves it (the note), and Hoop Shot played in Gold,
    // drawn as Unity draws them
    static int StyleShots(string dir)
    {
        SquishSquad.Ui.UiFont.ReadJson = n => System.IO.File.ReadAllText(Res("Fonts/" + n + ".json"));
        SquishSquad.Ui.UiFont.ParseJson = j => System.Text.Json.JsonSerializer.Deserialize<SquishSquad.Ui.UiFontData>(j, new System.Text.Json.JsonSerializerOptions { IncludeFields = true });
        SquishSquad.Ui.SvgText.Install();
        System.IO.Directory.CreateDirectory(dir);
        foreach (var (game, locks, note) in new[]
        {
            ("slide", new Dictionary<string, string> { ["rainbow"] = "Buy the Rainbow Wave Slide in the Backyard catalog (35,000 coins)", ["gold"] = "Buy the Gilded Garden Slide in the Backyard catalog (6,800 coins)", ["wood"] = null, ["orange"] = null }, "Buy the Gilded Garden Slide in the Backyard catalog (6,800 coins)"),
            ("tramp", new Dictionary<string, string> { ["sport"] = "Buy the Round Sport Trampoline with Safety Pad in the Backyard catalog (1,800 coins)", ["old"] = null }, null),
            ("hoop", new Dictionary<string, string> { ["gold"] = "Buy the Gilded Driveway Basketball Hoop in the Backyard catalog (6,800 coins)", ["classic"] = null }, null),
            ("hoop", new Dictionary<string, string> { ["gold"] = null, ["classic"] = null }, null),
        })
        {
            var model = new SquishSquad.Games.Yard.View.YardGameModel(PW / DPR, PH / DPR);
            double now = 0;
            YardJs.Locks(game, locks);
            if (!YardJs.Open(game, "mittens")) return 1;
            for (double t = 0; t < 3000; t += 16) { RigHost.Frame(16); now += 16; model.Draw(YardJs.Ui(), now); }
            if (note != null) { model.Note(note, now - 600); }
            Shot(dir, game + (game == "hoop" && locks["gold"] == null ? "-gold" : "") + "-styles", model, now);
            if (game == "hoop" && locks["gold"] == null) { YardJs.Click("play"); for (double t = 0; t < 2500; t += 16) { RigHost.Frame(16); now += 16; model.Draw(YardJs.Ui(), now); } Shot(dir, "hoop-gold-play", model, now); }
            YardJs.Close();
        }
        YardJs.Locks(null, null);
        return 0;
    }
}
