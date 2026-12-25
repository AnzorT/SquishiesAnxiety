// dotnet run -c Release --project tools/unity/maps-test -- heads <out dir>
// Each game's level map (Squish Stack, Sort, Hop: GameScreen with its GameDef) as Unity draws it, the made-up player on
// level 12 with stars on the levels before, written to <out dir>/map-<game>.png (2x): to look at the top bars side by
// side (squishdoku-test's `mapshot` draws Squishdoku's).
using System;
using System.Collections.Generic;
using System.IO;
using SquishSquad.Anim;
using SquishSquad.Games.Shared;

static partial class Program
{
    static int Heads(string dir)
    {
        Directory.CreateDirectory(dir);
        string bg = File.ReadAllText(Res("Stack/bg.xml"));
        foreach (var game in new[] { "stack", "sort", "hop" })
        {
            var tk = new Ticker(0);
            Ticker.Default = tk;
            var profile = Player();
            var best = new Dictionary<string, object>();
            for (int i = 1; i <= 11; i++) best[i.ToString()] = (double)(1 + i % 3);
            // (Sort's record is the fridge's: sort.fridge.lv / best)
            var rec = (Dictionary<string, object>)profile[game];
            if (game == "sort")
            {
                var fridge = new Dictionary<string, object> { ["lv"] = 12.0 };
                rec["fridge"] = fridge;
                rec = fridge;
            }
            rec["best"] = best;
            GameDef def = game == "stack" ? new SquishSquad.Games.Stack.StackDef(profile) { Walker = "mittens" }
                : game == "sort" ? new SquishSquad.Games.Sort.SortDef(profile)
                : (GameDef)new SquishSquad.Games.Hop.HopDef(profile);
            var screen = new GameScreen(def, 832, 384) { Season = "sunny" };
            screen.Start();
            void RunTo(double ms) { while (tk.Now < ms) { tk.Tick(Math.Min(tk.Now + 16, ms)); screen.Update(); } }
            RunTo(1500);
            screen.Go("map");
            RunTo(5000);
            var png = Render.Draw(bg, screen.Frame.List, screen.Cards, 1664, 768);
            var file = Path.Combine(dir, $"map-{game}.png");
            global::Png.Write(file, 1664, 768, png);
            Console.WriteLine($"{game,-6} {screen.View}: top bar {screen.ViewTop:0.#} dp, \"{def.Title}\" / \"{def.Sub}\" / ★ {def.Stars} -> {file}");
        }
        return 0;
    }
}
