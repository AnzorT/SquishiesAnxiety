// dotnet run -c Release --project tools/unity/sort-test -- newsflow
// A twist's first level (Levels.FirstWith) opens its card (Ui/Cards/TwistShotCard since 2026-12-16: the screenshot) before
// the deal; GOT IT! saves it (sort.twists.<twist>) and the level goes on; the level again has no card. Played through
// SortLevel (no pictures).
using System;
using System.Collections.Generic;
using System.Linq;
using SquishSquad.Anim;
using SquishSquad.Games.Sort;

static class NewsFlow
{
    static bool _ok = true;
    static void Check(bool c, string what) { Console.WriteLine($"  {(c ? "ok  " : "FAIL")} {what}"); _ok &= c; }

    public static int Run()
    {
        Console.WriteLine("Squish Sort: a twist's card");
        var profile = new Dictionary<string, object> { ["coins"] = 100.0, ["gems"] = 600.0, ["sort"] = new Dictionary<string, object> { ["seen"] = true } };
        foreach (var twist in new[] { "food", "decoys", "swaps", "mixed" })
        {
            int lv = Levels.FirstWith(twist);
            ((Dictionary<string, object>)profile["sort"])["fridge"] = new Dictionary<string, object> { ["lv"] = (double)lv };
            var tk = new Ticker(0);
            Ticker.Default = tk;
            var level = new SortLevel("fridge", lv, 832, 384, Program.Data(), profile) { Rescue = false, ShowBlitzRules = false };
            void Run(double ms) { double end = tk.Now + ms; while (tk.Now < end) { tk.Tick(tk.Now + 16); level.Update(); } }
            level.Start(); level.Update();
            Run(1500);
            Check(level.TwistUp, $"level {lv}: {SortRules.TWISTS[twist].name}'s card ({level.Phase})");
            var b = level.Cards.Reverse().SelectMany(c => c.Buttons).FirstOrDefault(x => x.Look != null && x.Look.Label.StartsWith("GOT IT"));
            Check(b != null, "GOT IT!");
            b?.OnPress();
            Run(4000);
            Check(!level.TwistUp && Levels.TwistMet(profile, twist) && level.Phase != "intro", $"it goes, it's saved (sort.twists.{twist}), the level goes on ({level.Phase})");
            var again = new SortLevel("fridge", lv, 832, 384, Program.Data(), profile) { Rescue = false, ShowBlitzRules = false };
            again.Start(); again.Update();
            for (int i = 0; i < 90; i++) { tk.Tick(tk.Now + 16); again.Update(); }
            Check(!again.TwistUp, $"level {lv} again: no card");
        }
        Console.WriteLine(_ok ? "newsflow: all ok" : "newsflow: FAILED");
        return _ok ? 0 : 1;
    }
}
