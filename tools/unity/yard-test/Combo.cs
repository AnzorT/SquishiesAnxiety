// dotnet run ... -- combo <dir> [baskets] (2026-12-22): Hoop Shot played well, to see its combo: PLAY, a throw each time the
// target is green till `baskets` in a row (8), a miss, 4 more, then misses to the end, its card and the ×2, as SVG frames
// <dir>/f0000.svg... at 15 a second (Flow's composition). Checks the coins: what the steps say, never more than the round's.
using System;
using System.IO;
using SquishSquad.Games.Yard;
using SquishSquad.Games.Yard.View;
using SquishSquad.Ui;
using System.Text.Json;
using SquishSquad.Creatures.Js;
using V = SquishSquad.Creatures.Js.V;

static partial class Program
{
    static int Combo(string dir, int baskets)
    {
        UiFont.ReadJson = n => File.ReadAllText(Res("Fonts/" + n + ".json"));
        UiFont.ParseJson = j => JsonSerializer.Deserialize<UiFontData>(j, new JsonSerializerOptions { IncludeFields = true });
        SvgText.Install();
        Directory.CreateDirectory(dir);
        var model = new YardGameModel(PW / DPR, PH / DPR) { Popup = true, Pictures = true };
        double now = 0, nextShot = 0; int n = 0, own = -1, bonus = 0, lastId = 0, lastN = 0, bad = 0; bool doubled = false;
        V Inst() => Rt.Get(Rt.Get(Rt.G("YardGames"), "_cur"), "inst");
        YardUi u = null;
        void Step()
        {
            RigHost.Frame(1000.0 / 60); now += 1000.0 / 60;
            u = YardJs.Ui();
            if (u.ComboN != lastN) { Console.WriteLine($"{now:0} combo x{u.ComboN} ({u.ComboFrom}..{u.ComboTo}) coins {u.ComboCoins}"); lastN = u.ComboN; }
            if (u.ComboId != lastId) { Console.WriteLine($"{now:0}   won {u.ComboWon} -> {u.ComboCoins}"); lastId = u.ComboId; }
            if (u.Phase == "result")
            {
                if (own < 0) { own = YardUi.Result.CoinsOf(u.Res.Coins); bonus = u.ComboCoins; Console.WriteLine($"{now:0} result: score {u.Res.Score}, coins {own}, combo +{bonus}, best x{u.Res.Best}"); if (bonus > own) { bad++; Console.WriteLine("FAIL: the combo paid more than the round"); } }
                u.Res.Paid(own, doubled, true, bonus);
            }
            if (now >= nextShot) { File.WriteAllText(Path.Combine(dir, $"f{n++:0000}.svg"), Compose(model, u, now)); nextShot += 1000.0 / 15; }
            else model.Draw(u, now);
        }
        void Run(double ms) { for (double t = 0; t < ms; t += 1000.0 / 60) Step(); }
        if (!YardJs.Open("hoop", "mittens")) return 1;
        for (int i = 0; i < 40; i++) { RigHost.Frame(1000.0 / 60); now += 1000.0 / 60; } nextShot = now;
        YardJs.Click("play");
        // throws while the target is `green` (or well off it) till the combo is at `to` (or, missing, the hearts at `hearts`)
        void Throw(bool green, int count)
        {
            int thrown = 0; double t0 = now;
            while (thrown < count && now - t0 < 60000 && u?.Phase != "result")
            {
                Step();
                var tg = Rt.Invoke(Inst(), "_tg");
                bool ok = Rt.Truthy(Rt.Get(tg, "ok")), ready = Rt.Truthy(Rt.Invoke(Inst(), "_ready"));
                if (ready && (green ? ok : Math.Abs(Rt.ToNum(Rt.Get(tg, "d"))) > 0.5)) { YardJs.Pointer("pointerdown", 390, 200); YardJs.Pointer("pointerup", 390, 200); thrown++; }
            }
        }
        Throw(true, baskets); Run(1700);
        Throw(false, 1); Run(1700);
        Throw(true, 4); Run(1700);
        Throw(false, 2);
        for (int i = 0; i < 600 && u.Phase != "result"; i++) Step();
        // (2026-12-22, the user: "the user already has double coins even before he watched the ad") the x2 as the player gets it:
        // not tappable while the card pops in (a tap meant for the game), then tapped, its ad, and only then the coins doubled
        double cardAt = now, live = -1; var (ax, ay) = (0.0, 0.0);
        (double, double)? AdAt() { for (double y = 0; y < PH / DPR; y += 4) for (double x = 0; x < PW / DPR; x += 4) if (model.Hit(x, y) == "res:ad") return (x, y); return null; }
        while (now - cardAt < 2200) { Step(); if (live < 0 && AdAt() is (double, double) at) { live = now - cardAt; (ax, ay) = at; } }
        Console.WriteLine($"x2: tappable {live:0} ms after the card comes up, at {ax:0},{ay:0} dp of {PW / DPR:0} x {PH / DPR:0}; the card says {u.Res.Own} + {u.Res.Bonus}{(u.Res.Doubled ? ", doubled" : "")}");
        if (live < YardGameModel.AdTapMs - 40 || u.Res.Own != own || u.Res.Doubled) { bad++; Console.WriteLine("BAD: the x2 too early, or the coins doubled before it"); }
        model.Held = "res:ad"; Run(250); model.Held = null;
        string shot = Compose(model, u, now), head = shot.Substring(0, shot.IndexOf('>', shot.IndexOf("<svg", StringComparison.Ordinal)) + 1);
        for (int i = 0; i < 24; i++) File.WriteAllText(Path.Combine(dir, $"f{n++:0000}.svg"), head + "<rect width=\"100%\" height=\"100%\" fill=\"#16161c\"/><text x=\"50%\" y=\"52%\" text-anchor=\"middle\" font-family=\"sans-serif\" font-size=\"5%\" style=\"font-size:44px\" fill=\"#ffffff\">(the ad plays here)</text></svg>");
        doubled = true; Run(1800); if (!u.Res.Doubled) { bad++; Console.WriteLine("BAD: not doubled after the ad"); }
        Console.WriteLine($"combo: {n} frames, {(bad == 0 ? "ok" : "BAD")}");
        return bad;
    }
}
