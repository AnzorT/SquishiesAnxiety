// dotnet run ... -- counts [dir] (2026-12-23): the yard games' cards say what was done, not points, and the streaks pay:
//  1. each game's result line (its finish's own words) as the card shows it (YardGames.count), its best kept, a lower round after it
//  2. Hopscotch and Bounce Up played well by a bot, then badly: the combo's coins are what its steps say, never more than the
//     round's own, and end up on the card. With a dir: the game at a high streak and its card, as SVG (shots by park-games/shots.mjs)
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;
using SquishSquad.Games.Yard.View;
using SquishSquad.Ui;
using V = SquishSquad.Creatures.Js.V;

static partial class Program
{
    static V CurOf(string k) => Rt.Get(Rt.Get(Rt.G("YardGames"), "_cur"), k);

    static int Counts(string dir)
    {
        UiFont.ReadJson = n => File.ReadAllText(Res("Fonts/" + n + ".json"));
        UiFont.ParseJson = j => JsonSerializer.Deserialize<UiFontData>(j, new JsonSerializerOptions { IncludeFields = true });
        SvgText.Install();
        if (Environment.GetEnvironmentVariable("BANNER") == "1") AdHook.BannerAllowed = () => true;   // (the card kept clear of the banner ad)
        if (dir != null) Directory.CreateDirectory(dir);
        int bad = 0;
        // (the words are the games' own: a game that changes its line must change yard-host.js COUNTS too)
        var lines = new (string id, string sub, string text, string rest, int n)[]
        {
            ("hoop", "12 baskets", "12 baskets", "", 12), ("climb", "1 hoop", "1 hoop", "", 1), ("soccer", "5 goals vs Peachy", "5 goals", "vs Peachy", 5),
            ("hop", "3 laps · 17 perfect", "3 laps", "", 3), ("tramp", "Highest 4.2 m · 31 bounces · 5 twirls", "31 bounces", "Highest 4.2 m", 31),
            ("corn", "3 in the hole · 2 on the board", "3 in the hole", "", 3), ("slide", "Hit the pool at 88 km/h · top 95 · 4 boosts", "88 km/h", "Top speed 95 · 4 boosts", 88),
            ("pong", "You 7 – 4 · best rally 9", "7 – 4", "Longest rally 9", 9), ("dunk", "8 hoops · best run 5", "8 hoops", "", 100),
        };
        foreach (var l in lines)
        {
            string Round(string sub)
            {
                YardJs.Open(l.id, "mittens"); for (int i = 0; i < 20; i++) RigHost.Frame(16);
                YardJs.Click("play"); for (int i = 0; i < 20; i++) RigHost.Frame(16);
                Rt.Invoke(CurOf("ctx"), "setScore", 100.0);
                // (what paid: two of the first kind, one of the second, as the game itself says them: 2 coins, 4 a special one)
                var pay = Rt.Get(Rt.G("YardGames"), "pay"); Rt.Invoke(pay, "hit", 0.0); Rt.Invoke(pay, "hit", 0.0); if (l.id != "hoop" && l.id != "climb") Rt.Invoke(pay, "hit", 1.0);
                Rt.Invoke(CurOf("ctx"), "finish", Rt.Invoke(Rt.G("JSON"), "parse", "{\"delay\":0,\"sub\":\"" + sub + "\"}"));
                for (int i = 0; i < 60; i++) RigHost.Frame(16);
                var u = YardJs.Ui(); string o = u.Res == null ? "no card" : u.Res.Score + " | " + u.Res.Sub; _lines = Lines(u.Res); if (l.id != "slide" && !_lines.EndsWith(l.id == "hoop" || l.id == "climb" ? "= 4" : "= 8")) { bad++; Console.WriteLine("  FAIL its coins: " + _lines); } YardJs.Close(); return o;
            }
            string a = Round(l.sub), got = _lines; string b = Round(l.sub.Replace(l.n + "", "0"));
            string dot = string.IsNullOrEmpty(l.rest) ? "" : l.rest + " · ";
            var save = YardSave.Parse(YardJs.Saved());
            bool ok = a == l.text + " | " + dot + "New best!" && (b.EndsWith("Best " + l.n) || l.id == "dunk" && b.EndsWith("Best 100 coins")) && save.BestOf(l.id) == l.n && save.Best[l.id] == 100;
            if (!ok) bad++;
            Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {l.id}: {a}   then   {b}   (sign {save.BestOf(l.id)}, the achievements' {save.Best[l.id]}); {got}");
        }
        // Hoop Climb's old best (its coins, 2 a hoop), and a points best from before: not shown
        var old = YardSave.Parse("{\"best\":{\"climb\":14,\"hoop\":260,\"dunk\":44},\"plays\":{\"hoop\":3}}");
        bool okOld = old.BestOf("climb") == 7 && old.BestOf("hoop") == 0 && old.BestOf("dunk") == 44;
        if (!okOld) bad++;
        Console.WriteLine($"{(okOld ? "ok  " : "FAIL")} an old save: climb {old.BestOf("climb")}, hoop {old.BestOf("hoop")}, dunk {old.BestOf("dunk")}");
        bad += Streak("hop", dir, new[] { (5, 4), (10, 6), (15, 8) }, 24);
        bad += Streak("tramp", dir, new[] { (3, 2), (6, 4), (10, 8) }, 17);
        Console.WriteLine(bad == 0 ? "all good" : bad + " wrong");
        return bad == 0 ? 0 : 1;
    }

    static string _lines = "";
    // the card's lines, and the coins it pays: they must add up
    static string Lines(YardUi.Result r)
    {
        int sum = 0; var o = new List<string>(); foreach (var (label, c) in r.Lines) { sum += c; o.Add(label + " = " + c); }
        int own = YardUi.Result.CoinsOf(r.Coins);
        return string.Join(", ", o) + (sum == own ? "" : " DON'T ADD UP") + " = " + own;
    }

    static int Streak(string id, string dir, (int at, int pay)[] steps, int upTo)
    {
        int bad = 0; double now = 0; YardUi u = null; int lastId = 0, sum = 0, best = 0;
        var toasts = new HashSet<string>();
        var model = new YardGameModel(PW / DPR, PH / DPR) { Popup = true, Pictures = true };
        void Step()
        {
            RigHost.Frame(1000.0 / 60); now += 1000.0 / 60; u = YardJs.Ui(); model.Draw(u, now);
            foreach (var t in u.Toasts) toasts.Add(t.Text);
            best = Math.Max(best, u.ComboN);
            if (u.ComboId == lastId) return;
            lastId = u.ComboId; int want = 0, last = steps[^1].at;
            foreach (var (at, pay) in steps) if (u.ComboN == at) want = pay;
            if (u.ComboN > last && (u.ComboN - last) % 5 == 0) want = steps[^1].pay;
            sum += u.ComboWon;
            Console.WriteLine($"  {id} {now / 1000:0.0}s ×{u.ComboN}: won {u.ComboWon} (its step {want}), {u.ComboCoins} in all");
            if (u.ComboWon > want || u.ComboWon < 1 || u.ComboCoins != sum) { bad++; Console.WriteLine("  FAIL"); }
        }
        void Save(string name) { if (dir != null) File.WriteAllText(Path.Combine(dir, name + ".svg"), Compose(model, u, now)); }
        if (!YardJs.Open(id, "mittens")) return 1;
        for (int i = 0; i < 40; i++) RigHost.Frame(1000.0 / 60);
        YardJs.Click("play"); Step();
        bool shot = false; double wonAt = -1;
        for (int f = 0; f < 60 * 240 && u.Phase != "result"; f++)
        {
            Step();
            if (id == "hop")
            {
                var st = Rt.Invoke(CurOf("inst"), "_state");
                if (best < upTo && Rt.ToStr(Rt.Get(st, "phase")) == "run" && Rt.Truthy(Rt.Get(st, "act")) && Rt.ToNum(Rt.Get(st, "due")) <= 15) Rt.Invoke(CurOf("inst"), "_press", Rt.Get(st, "act"));
            }
            else if (best < upTo) TrampBot();
            if (u.ComboN >= steps[^1].at && u.ComboWon == steps[^1].pay && wonAt < 0) wonAt = now;
            if (!shot && wonAt > 0 && now - wonAt > 330) { shot = true; Save(id + "-streak"); }
        }
        for (int i = 0; i < 50; i++) Step();
        int own = YardUi.Result.CoinsOf(u.Res.Coins); u.Res.Paid(own, false, true, u.ComboCoins); model.Draw(u, now); Save(id + "-card");
        if (Lines(u.Res).Contains("DON'T")) bad++;
        Console.WriteLine("  " + Lines(u.Res));
        if (best < steps[^1].at || u.ComboCoins > own || lastId < 3 || u.Res.Best != best) bad++;
        foreach (var t in toasts) if (System.Text.RegularExpressions.Regex.IsMatch(t, @"x\d|^\+(?![24] coins$)|Twirl! \+")) { bad++; Console.WriteLine("  FAIL: still says " + t); }
        Console.WriteLine($"{(bad == 0 ? "ok  " : "FAIL")} {id}: \"{u.Res.Score}\" \"{u.Res.Sub}\" +{own}, combo ×{u.Res.Best} +{u.ComboCoins}; words: {string.Join(", ", toasts)}");
        YardJs.Close();
        return bad;
    }

    // Bounce Up: a tap as it's low on the mat, a twirl now and then
    static bool _low, _air; static int _bn;
    static void TrampBot()
    {
        var st = Rt.Invoke(CurOf("inst"), "_state");
        bool low = Rt.ToNum(Rt.Get(st, "contact")) >= 0.08;
        if (low && !_low) { YardJs.Pointer("pointerdown", 390, 200); YardJs.Pointer("pointerup", 390, 200); }
        // (up in the air: every third bounce a twirl, for its word)
        bool air = Rt.ToNum(Rt.Get(st, "contact")) < 0 && Rt.ToNum(Rt.Get(st, "vy")) > 3;
        if (air && !_air && ++_bn % 3 == 0) { YardJs.Pointer("pointerdown", 390, 200); YardJs.Pointer("pointerup", 390, 200); }
        _low = low; _air = air;
    }
}
