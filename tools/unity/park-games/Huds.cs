// huds <dir> [seconds] [game ...]: each park game opened, PLAY pressed, a bot playing well for a few seconds (default 5;
// a twist card that comes up is waited out), then one shot of the whole screen mid-play (its HUD up): <dir>/<game>-hud.svg
using System;
using System.IO;
using System.Linq;
using System.Globalization;
using SquishSquad.Games.Park;

public static partial class Program
{
    static void Huds(string dir, string[] rest)
    {
        double secs = rest.Length > 0 && double.TryParse(rest[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var s) ? s : 5;
        var ids = rest.Length > 1 ? rest.Skip(1).ToArray() : ParkGames.Ids;
        foreach (var id in ids)
        {
            _now = 1000;
            var game = ParkGames.Make(id);
            var v = new ParkGameView(game, W, H, () => _now) { Seed = () => 12345 };
            v.Open(); Frames(v, 20); v.Play();
            var rng = new Random(3);
            int f = 0;
            for (; f < secs * 60 && v.Phase != "result"; f++) { if (v.Phase == "play" && !v.TwistUp) Bot(id, game, v, rng, f, true); Frames(v, 1); }
            for (int g = 0; (v.TwistUp || v.Phase != "play") && g < 600 && v.Phase != "result"; g++, f++) Frames(v, 1);
            Shot(v, dir, id + "-hud");
            Console.WriteLine($"{id}: {f / 60.0:0.0}s, phase {v.Phase}, level {v.Run.Level}, score {v.Run.Score}, hearts {v.Run.Hearts}");
        }
    }
}
