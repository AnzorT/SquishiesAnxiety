// dotnet run -c Release --project tools/unity/hop-test -- twistshots [dir] [--full]
// The pictures on Squish Hop's NEW IN THE <ROOM> cards (Ui/Cards/TwistShotCard): each twist's first level (LevelData's
// News), its board as it's dealt (1.5 s in, the intro card already met so it stays down), a SHOT_AR crop around the board
// (without the HUD's goal card)
// written at 832 x 520 to Resources/Hop/twists/<twist>.png. --full writes the whole 832 x 384 frame (to choose the crop).
// Not bubbles or piles: their cards have HOW TO PLAY's drawing instead (HopHowTo.TwistCard, 2026-12-17).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SquishSquad.Anim;
using SquishSquad.Games.Hop;
using SquishSquad.Ui.Cards;

static class HopTwistShots
{
    // the crop, in the 832 x 384 frame: x, y and width (the height is width * SHOT_AR)
    static readonly Dictionary<string, (float x, float y, float w)> CROPS = new Dictionary<string, (float, float, float)>();
    static readonly (float x, float y, float w) CROP = (170, 59, 520);   // the board, between the arrows and HINT, to the bottom

    public static int Run(List<HopSquishy> cast, string dir, bool full)
    {
        dir ??= Program.Res("Hop/twists");
        Directory.CreateDirectory(dir);
        Program.OutDir = Path.Combine(Path.GetTempPath(), "hop-twistshots-planes");
        Directory.CreateDirectory(Program.OutDir);
        foreach (var tw in Levels.TWIST_LIST)
        {
            if (tw.Key == "bubbles" || tw.Key == "piles") continue;
            int lv = 0;
            for (int i = 1; i <= Levels.LEVELS; i++) if (Levels.LevelSpec(i).News == tw.Key) { lv = i; break; }
            if (lv == 0) { Console.WriteLine($"{tw.Key}: no level brings it in"); continue; }
            var best = new Dictionary<string, object>();
            for (int i = 1; i < lv; i++) best[i.ToString()] = 3.0;
            var intro = new Dictionary<string, object>();
            foreach (var t in Levels.TWIST_LIST) intro[t.Key] = true;
            var profile = Program.Player();
            profile["hop"] = new Dictionary<string, object> { ["seen"] = true, ["lv"] = (double)lv, ["best"] = best, ["intro"] = intro };
            var tk = new Ticker(0);
            Ticker.Default = tk;
            var g = new HopLevel(832, 384, lv, cast, profile, tk);
            double to = tk.Now + 1500;
            while (tk.Now < to) { tk.Tick(Math.Min(tk.Now + 16, to)); g.Update(); }
            g.Update();
            Console.WriteLine($"{tw.Key}: level {lv}, phase {g.Phase}, intro up {g.IntroUp}");
            // (the HUD's goal card, its friend slots and the BEAT pill off: the crop's corners would cut them)
            if (!full) foreach (var l in g.Layers) if (l.Name == "goal card" || l.Name == "beat pill" || l.Name.StartsWith("slot ")) l.Visible = false;
            string svg = Program.Screen(g), png = Path.Combine(dir, tw.Key + ".png");
            if (full) { Program.Render(svg, png); continue; }
            var (x, y, w) = CROPS.TryGetValue(tw.Key, out var c) ? c : CROP;
            float h = w * TwistShotCard.SHOT_AR;
            int a = svg.IndexOf('>');
            string head = svg.Substring(0, a)
                .Replace("width=\"832\" height=\"384\" viewBox=\"0 0 832 384\"", $"width=\"{w}\" height=\"{h}\" viewBox=\"{x} {y} {w} {h}\"");
            Program.Render(head + svg.Substring(a), png, 832, 520);
        }
        return 0;
    }
}
