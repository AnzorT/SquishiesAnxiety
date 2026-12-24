// dotnet run -c Release --project tools/unity/stack-test -- twistshots [out dir] [--full]
// The screenshots of Squish Stack's new-difficulty cards (Ui/Cards/TwistShotCard, 2026-12-16): the first level with a
// goal card and the first with a 4th stump (Levels.NewsOf at the middle skill), played from the Unity code (PlayShot: dealt,
// a move or two made), cut to the cards' 832 x 520 px (SHOT_AR) round what's new. Written to
// unity/Assets/Resources/Stack/twists/<key>.png unless another dir is given; --full: the whole screens too, to pick the cuts.
using System;
using System.IO;
using SquishSquad.Games.Stack;
using SquishSquad.Ui.Cards;

static class TwistShots
{
    public static int Run(string dir, bool full, Func<string, string> res)
    {
        dir ??= res("Stack/twists");
        Directory.CreateDirectory(dir);
        StackGame.ShowNews = false;
        StackGame.InGames = InGame.Key;   // (only the groups in the game)
        foreach (var key in Levels.NEWS_KEYS)
        {
            int lv = 1;
            while (lv < Levels.LEVELS && (key == "picture" ? Levels.LevelSpec(lv).Goal != "picture" : Levels.LevelSpec(lv).K < 4)) lv++;
            // the cut: the goal card's, the GOAL card bottom left and the three stumps (the whole height); the 4th stump's,
            // the four stumps and their towers
            var crop = key == "picture" ? (14.0, 0.0, 384 / TwistShotCard.SHOT_AR, 384.0) : (180.0, 96.0, 288 / TwistShotCard.SHOT_AR, 288.0);
            var png = Path.Combine(dir, key + ".png");
            PlayShot.Run(png, lv, res, crop, 832, 520, 1);
            if (full) PlayShot.Run(Path.Combine(dir, key + "-full.png"), lv, res, null, 1664, 768, 1);
            Console.WriteLine($"  {key}: level {lv} -> {png}");
        }
        return 0;
    }
}
