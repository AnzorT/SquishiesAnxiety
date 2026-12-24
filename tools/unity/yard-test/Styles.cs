// `styles`: the games' styles and run lengths (2026-12-13): with only some of a game's styles owned (YardJs.Locks, as
// HouseYard.StyleLocks hands them over, best first) the intro picks the best one owned and marks the others locked;
// Slide & Splash's run lengths (YardJs.Lens, as HouseYard.Lens: 1,500 m always, 2,300 m with any slide, 3,100 m with the
// Gold or Rainbow slide) are a row of their own, the longest open one picked, and the run is as long as the length picked
// (the distance left, LEN / 14.4 m, on the timer at the start, within the few metres the sled starts behind the line),
// whatever slide's look is picked; Hoop Shot has no picker and is drawn gold. Prints what it sees; exit 1 if any check fails.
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
        string R = Need("Rainbow Wave Slide"), Gd = Need("Gilded Garden Slide"), Wd = Need("Wooden Playground Slide");
        Dictionary<string, string> Sl(string r, string g, string w) => new Dictionary<string, string> { ["rainbow"] = r, ["gold"] = g, ["wood"] = w, ["orange"] = null };
        // the run lengths as HouseYard.Lens gives them: up to 2,300 m (only the Wooden slide owned) or all three
        List<(string, double, string)> Lens(bool long3) => new List<(string, double, string)>
        {
            ("1,500 m", 1500 * 14.4, null), ("2,300 m", 2300 * 14.4, null),
            ("3,100 m", 3100 * 14.4, long3 ? null : "Buy the Gilded Garden Slide (6,800 coins) for a 3,100 m run"),
        };
        // (game, owned styles, the look expected on, its lengths, the length expected on, a length tapped on the sheet or
        // -1, the run expected in metres, ridden to the end)
        var cases = new (string game, Dictionary<string, string> locks, string on, List<(string, double, string)> lens, string lenOn, int tap, double m, bool ride)[]
        {
            ("slide", Sl(R, Gd, null), "Wooden", Lens(false), "2,300 m", -1, 2300, true),
            ("slide", Sl(R, null, null), "Gold", Lens(true), "3,100 m", -1, 3100, true),
            ("slide", Sl(null, Gd, Wd), "Rainbow", Lens(true), "3,100 m", 0, 1500, true),
            ("slide", Sl(R, Gd, null), "Wooden", Lens(false), "2,300 m", 2, 2300, false),     // (3,100 m locked: the tap doesn't pick it here, as YardScreen doesn't pass it on)
            ("slide", Sl(null, null, null), "Rainbow", Lens(true), "3,100 m", 1, 2300, false),
            ("tramp", new Dictionary<string, string> { ["sport"] = Need("Round Sport Trampoline with Safety Pad"), ["old"] = null }, "Old Trampoline", null, null, -1, 0, false),
            ("tramp", new Dictionary<string, string> { ["sport"] = null, ["old"] = null }, "Sport Trampoline", null, null, -1, 0, false),
            ("hoop", null, null, null, null, -1, 0, false),
        };
        foreach (var (game, locks, on, lens, lenOn, tap, m, ride) in cases)
        {
            YardJs.Locks(game, locks); YardJs.Lens(game, lens);
            if (!YardJs.Open(game, "mittens")) { Check(false, game + ": opens"); continue; }
            for (int i = 0; i < 30; i++) RigHost.Frame(16);
            var u = YardJs.Ui();
            var opts = u.IntroSheet?.Opts ?? new List<(string label, bool on, string need)>();
            var ls = u.IntroSheet?.Lens ?? new List<(string label, bool on, string need)>();
            string Row(List<(string label, bool on, string need)> l) => string.Join("  ", l.ConvertAll(o => (o.on ? "*" : "") + o.label + (string.IsNullOrEmpty(o.need) ? "" : " (locked: " + o.need + ")")));
            Console.WriteLine($"{game}: styles [{Row(opts)}]  lengths [{Row(ls)}]");
            if (locks == null) Check(opts.Count == 0 && ls.Count == 0, $"{game}: no picker");
            else
            {
                Check(opts.Find(o => o.on).label == on, $"{game}: {on} picked");
                int locked = 0; foreach (var v in locks.Values) if (v != null) locked++;
                Check(opts.FindAll(o => !string.IsNullOrEmpty(o.need)).Count == locked, $"{game}: {locked} styles locked");
            }
            if (lens != null)
            {
                Check(ls.Count == 3 && ls.Find(o => o.on).label == lenOn, $"{game}: the lengths' row, {lenOn} picked");
                if (tap >= 0 && tap < ls.Count && string.IsNullOrEmpty(ls[tap].need)) { YardJs.PickLen(tap); for (int i = 0; i < 5; i++) RigHost.Frame(16); }
                if (tap >= 0) { var l2 = YardJs.Ui().IntroSheet.Lens; Console.WriteLine($"  tapped {ls[tap].label}: [{Row(l2)}]"); }
                YardJs.Click("play");
                for (int i = 0; i < 90; i++) RigHost.Frame(16);
                var t = YardJs.Ui().Time;
                Console.WriteLine($"  the run: {t} at the start");
                double mm = double.TryParse(t.Replace(" m", ""), out var mv) ? mv : -1;
                Check(Math.Abs(mm - m) < 15, $"slide: {on} look, the run about {m:0} m (the sled starts a little behind the line)");
                if (ride)
                {
                    // ridden to the end with no steering (it hits what's in its lane): reaches the pool and finishes
                    int fr = 90; while (fr < 40000 && YardJs.Ui().Phase != "result") { RigHost.Frame(16); fr++; }
                    Console.WriteLine($"  finished after {fr * 16 / 1000.0:0.0} s of game time, unsteered: {YardJs.Ui().Res?.Sub}");
                    Check(fr < 40000, $"slide: the {m:0} m run finishes");
                }
            }
            if (game == "hoop")
            {
                // the gold hoop: the gold rim (#f2c24e), never the orange one (#f07a2e)
                YardJs.Click("play");
                for (int i = 0; i < 60; i++) RigHost.Frame(16);
                var mk = new System.Text.StringBuilder(); foreach (var el in YardJs.Stage()) if (YardJs.Tag(el) == "svg") mk.Append(YardJs.Markup(el));
                bool g = mk.ToString().Contains("stroke=\"#f2c24e\""), o = mk.ToString().Contains("stroke=\"#f07a2e\"");   // (the ball may carry #f07a2e in a gradient: strokes only)
                Check(g && !o, $"hoop: drawn gold (gold rim {g}, orange rim {o})");
            }
            YardJs.Close();
            for (int i = 0; i < 5; i++) RigHost.Frame(16);
        }
        // Bounce Up's boost by trampoline: a round of perfectly timed taps (each in the middle of the landing) on each; the
        // Sport one's jumps reach higher than the Old one's (the user: the old one a regular boost, the sport a major one)
        var top = new Dictionary<string, double>();
        foreach (var (look, lk) in new[] { ("old", new Dictionary<string, string> { ["sport"] = "x", ["old"] = null }), ("sport", new Dictionary<string, string> { ["sport"] = null, ["old"] = null }) })
        {
            YardJs.Locks("tramp", lk); YardJs.Lens("tramp", null);
            if (!YardJs.Open("tramp", "mittens")) { Check(false, "tramp: opens"); continue; }
            for (int i = 0; i < 30; i++) RigHost.Frame(16);
            YardJs.Click("play");
            var inst = Rt.Get(Rt.Get(Rt.G("YardGames"), "_cur"), "inst");
            double maxH = 0, maxV = 0; bool tapped = false;
            for (int f = 0; f < 15 * 60 && YardJs.Ui().Phase != "result"; f++)
            {
                RigHost.Frame(16);
                var st = Rt.Invoke(inst, "_state");
                double c = Rt.ToNum(Rt.Get(st, "contact"));
                maxH = Math.Max(maxH, Rt.ToNum(Rt.Get(st, "maxH"))); maxV = Math.Max(maxV, Rt.ToNum(Rt.Get(st, "vy")));
                if (c < 0) tapped = false;
                else if (!tapped && c >= 0.095) { Rt.Invoke(inst, "_tap"); tapped = true; }
            }
            Console.WriteLine($"tramp {look}: 15 s of timed taps: highest {maxH:0.0}, top speed {maxV:0.0}");
            top[look] = maxH;
            YardJs.Close();
            for (int i = 0; i < 5; i++) RigHost.Frame(16);
        }
        if (top.Count == 2) Check(top["sport"] > top["old"] * 1.3, $"tramp: the Sport trampoline jumps higher ({top["sport"]:0.0} vs {top["old"]:0.0})");
        YardJs.Locks(null, null); YardJs.Lens(null, null);
        return bad > 0 ? 1 : 0;
    }
}

static partial class Program
{
    // `styleshots <dir>`: Slide & Splash's and Bounce Up's how-to sheets with only the cheapest slide / trampoline owned (the
    // others greyed with a padlock; the slide's lengths row with 3,100 m locked), the slide's as a locked length's tap leaves
    // it (the note), and Hoop Shot played (the gold hoop), drawn as Unity draws them
    static int StyleShots(string dir)
    {
        SquishSquad.Ui.UiFont.ReadJson = n => System.IO.File.ReadAllText(Res("Fonts/" + n + ".json"));
        SquishSquad.Ui.UiFont.ParseJson = j => System.Text.Json.JsonSerializer.Deserialize<SquishSquad.Ui.UiFontData>(j, new System.Text.Json.JsonSerializerOptions { IncludeFields = true });
        SquishSquad.Ui.SvgText.Install();
        System.IO.Directory.CreateDirectory(dir);
        foreach (var (game, locks, note) in new[]
        {
            ("slide", new Dictionary<string, string> { ["rainbow"] = "Buy the Rainbow Wave Slide in the Backyard catalog (35,000 coins)", ["gold"] = "Buy the Gilded Garden Slide in the Backyard catalog (6,800 coins)", ["wood"] = null, ["orange"] = null }, "Buy the Gilded Garden Slide (6,800 coins) for a 3,100 m run"),
            ("tramp", new Dictionary<string, string> { ["sport"] = "Buy the Round Sport Trampoline with Safety Pad in the Backyard catalog (1,800 coins)", ["old"] = null }, null),
            ("hoop", null, null),
        })
        {
            var model = new SquishSquad.Games.Yard.View.YardGameModel(PW / DPR, PH / DPR);
            double now = 0;
            YardJs.Locks(game, locks);
            YardJs.Lens(game, game == "slide" ? new List<(string, double, string)> { ("1,500 m", 21600, null), ("2,300 m", 33120, null), ("3,100 m", 44640, "Buy the Gilded Garden Slide (6,800 coins) for a 3,100 m run") } : null);
            if (!YardJs.Open(game, "mittens")) return 1;
            for (double t = 0; t < 3000; t += 16) { RigHost.Frame(16); now += 16; model.Draw(YardJs.Ui(), now); }
            // (2026-12-13) the how-to sheet has no choices on it now; PLAY opens the choosing screen (its tiles and GO)
            if (game != "hoop")
            {
                Shot(dir, game + "-sheet", model, now);
                if (model.Hits.Exists(h => h.id.StartsWith("opt:") || h.id.StartsWith("len:"))) { Console.WriteLine($"  BAD  {game}: choices still on the sheet"); return 1; }
                model.PickWhat = game == "slide" ? "Slide" : "Trampoline"; model.Pick(true, now);
                for (double t = 0; t < 600; t += 16) { RigHost.Frame(16); now += 16; model.Draw(YardJs.Ui(), now); }
                if (note != null) { model.Note(note, now - 600); }
                Shot(dir, game + "-choose", model, now);
                int nOpt = model.Hits.FindAll(h => h.id.StartsWith("opt:")).Count, nLen = model.Hits.FindAll(h => h.id.StartsWith("len:")).Count;
                bool go = model.Hits.Exists(h => h.id == "go"), back = model.Hits.Exists(h => h.id == "pback");
                Console.WriteLine($"  {(nOpt == locks.Count && nLen == (game == "slide" ? 3 : 0) && go && back ? "ok " : "BAD")}  {game} choosing screen: {nOpt} styles, {nLen} lengths, GO {go}, back {back}");
                model.Pick(false, now); model.Draw(YardJs.Ui(), now);
                Console.WriteLine($"  {(model.Hits.Exists(h => h.id == "play") ? "ok " : "BAD")}  {game}: back on the sheet");
            }
            if (game == "hoop") { YardJs.Click("play"); for (double t = 0; t < 2500; t += 16) { RigHost.Frame(16); now += 16; model.Draw(YardJs.Ui(), now); } Shot(dir, "hoop-gold-play", model, now); }
            YardJs.Close();
        }
        YardJs.Locks(null, null); YardJs.Lens(null, null);
        return 0;
    }
}
