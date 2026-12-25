// `layers <dir> <game..>` (2026-12-19): each game's still stage layers as the yard's renderer gets them (YardJs.Markup), saved as
// <game>-layer<i>.svg once it plays: for house-test's `layerscan <svg> 2280 1059` (a layer's blurs, clips, what a tile draws)
using System;
using System.IO;
using SquishSquad.Creatures;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;

static partial class Program
{
    static int SaveLayers(string dir, string[] games)
    {
        Directory.CreateDirectory(dir);
        foreach (var game in games)
        {
            if (!YardJs.Open(game, "mittens")) { Console.WriteLine(game + ": not opened"); continue; }
            for (int i = 0; i < 60; i++) RigHost.Frame(16);
            YardJs.Click("play");
            for (int i = 0; i < 30; i++) RigHost.Frame(16);
            int n = 0;
            foreach (var el in YardJs.Stage())
            {
                if (YardJs.Tag(el) != "svg") continue;
                var m = YardJs.Markup(el);
                File.WriteAllText(Path.Combine(dir, game + "-layer" + n + ".svg"), m);
                Console.WriteLine($"{game} layer {n++}: {m.Length} ch, {m.Split("<filter").Length - 1} filters, {m.Split("filter=").Length - 1} uses, {m.Split("clip-path=").Length - 1} clips");
            }
            YardJs.Close();
        }
        return 0;
    }
}
