// dotnet run ... -- pays <game> (2026-12-23, the user: "2 coins for each game"): a yard game played by a bot for up to 170 s of its
// time; every "+2 coins" / "+4 coins" it shows, added up, is what its card pays (YardGames.pay, yard-host.js), line by line.
// Cornhole's bags can be knocked on or off after their words: its card counts them as they lie at the end.
using System;
using System.Collections.Generic;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;
using V = SquishSquad.Creatures.Js.V;

static partial class Program
{
    static int Pays(string id)
    {
        var rng = new Random(4); var seen = new HashSet<int>(); int said = 0, words = 0; double nextTap = 0, now = 0; YardUi u = null;
        V Inst() => CurOf("inst");
        double Num(V o, string k) => Rt.ToNum(Rt.Get(o, k));
        void Step()
        {
            RigHost.Frame(1000.0 / 60); now += 1000.0 / 60; u = YardJs.Ui();
            foreach (var t in u.Toasts) if (seen.Add(t.Id) && t.Text.StartsWith("+") && t.Text.EndsWith(" coins")) { said += YardUi.Result.CoinsOf(t.Text); words++; }
        }
        if (!YardJs.Open(id, "mittens")) return 1;
        for (int i = 0; i < 40; i++) Step();
        YardJs.Click("play"); Step();
        for (int f = 0; f < 60 * 170 && u.Phase != "result"; f++)
        {
            Step();
            bool stop = f > 60 * 45;   // (then it plays badly, for the card)
            switch (id)
            {
                case "hoop": if (Rt.Truthy(Rt.Invoke(Inst(), "_ready")) && (Rt.Truthy(Rt.Get(Rt.Invoke(Inst(), "_tg"), "ok")) != stop)) Tap(); break;
                case "soccer": Rt.Invoke(Inst(), "_skill", stop ? 1.0 : 0.0); if (Rt.ToStr(Rt.Get(Rt.Invoke(Inst(), "_state"), "phase")) == "aim" && now > nextTap) { Rt.Invoke(Inst(), "_shoot", 0.3 + 0.35 * rng.NextDouble(), -1 + 2 * rng.NextDouble()); nextTap = now + 1500; } break;
                case "corn": if (now > nextTap && Rt.ToStr(Rt.Get(Rt.Invoke(Inst(), "_state"), "phase")) == "aim") { Rt.Invoke(Inst(), "_toss", 0.0, 60 + 60 * rng.NextDouble()); nextTap = now + 1500; } break;
                case "pong": if (f % 60 == 0 && Rt.ToStr(Rt.Get(Rt.Invoke(Inst(), "_state"), "phase")) == "serve") Tap(); if (!stop) Rt.Invoke(Inst(), "_aimAt"); break;
                case "climb":
                {
                    var st = Rt.Invoke(Inst(), "_st"); var o = Rt.Get(st, "o"); var mk = Rt.Get(st, "mk");
                    if (Rt.Truthy(o) && !Rt.Truthy(Rt.Get(mk, "stop")) && !Rt.Truthy(Rt.Get(st, "fly")) && now > nextTap && (stop || Math.Abs(Num(mk, "x") - Num(o, "x")) < 3)) { Rt.Invoke(Inst(), "_tap"); nextTap = now + 500; }
                    break;
                }
                case "dunk":
                {
                    // (up to four taps tried ahead in the game's own physics, the ones that go in taken)
                    if (now < nextTap) break;
                    var st = Rt.Invoke(Inst(), "_st"); if (!Rt.Truthy(st)) break;
                    if (f < 2 || Rt.ToStr(Rt.Get(st, "phase")) == "dribble") { Rt.Invoke(Inst(), "_tap"); nextTap = now + 700; break; }
                    if (!stop) DunkBot(rng, ref nextTap, now);
                    break;
                }
            }
        }
        for (int i = 0; i < 30; i++) Step();
        if (u.Phase != "result") { Console.WriteLine($"FAIL {id}: no card after 170 s, {words} words, {said} coins said"); YardJs.Close(); return 1; }
        int own = YardUi.Result.CoinsOf(u.Res.Coins); string l = Lines(u.Res);
        bool ok = !l.Contains("DON'T") && words > 0 && (own == said || id == "corn");
        Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {id}: {now / 1000:0}s, {words} words saying {said} coins; the card {u.Res.Score} | {u.Res.Sub} | {l}");
        YardJs.Close(); return ok ? 0 : 1;
    }
    static void DunkBot(Random rng, ref double nextTap, double now)
    {
        var inst = CurOf("inst"); string best = null; double score = 0, first = 0;
        for (int n = 0; n < 24 && score < 2; n++)
        {
            double t = 0; var ts = new List<string>(); int k = rng.Next(0, 4);
            for (int i = 0; i < k; i++) { t += (i == 0 ? 0.35 : 0.5) * rng.NextDouble() + (i == 0 ? 0 : 0.08); ts.Add(t.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture)); }
            double r = Rt.ToNum(Rt.Invoke(inst, "_plan", Rt.Invoke(Rt.G("JSON"), "parse", "[" + string.Join(",", ts) + "]"), 2.2));
            if (r > score) { score = r; best = string.Join(",", ts); first = ts.Count > 0 ? double.Parse(ts[0], System.Globalization.CultureInfo.InvariantCulture) : 9; }
        }
        // (a way in: its first tap when it's due; none found: up again, to try from there)
        if (score == 0) { if (Rt.ToNum(Rt.Get(Rt.Get(Rt.Invoke(inst, "_st"), "b"), "vy")) > 0) { Rt.Invoke(inst, "_tap"); nextTap = now + 120; } }
        else if (first < 0.03) { Rt.Invoke(inst, "_tap"); nextTap = now + 30; }
    }
    static void Tap() { YardJs.Pointer("pointerdown", 390, 200); YardJs.Pointer("pointerup", 390, 200); }
}
