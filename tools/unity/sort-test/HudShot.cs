// dotnet run -c Release --project tools/unity/sort-test -- hud <out.png>
// One mid-play frame of level 12 (the fridge) with its HUD: run until the board is in play (Phase "place"), then 1.5 s.
using System;
using System.Collections.Generic;
using System.IO;
using SquishSquad.Anim;
using SquishSquad.Games.Sort;

static class HudShot
{
    public static int Run(string outPng)
    {
        string bg = File.ReadAllText(Program.Res("Sort/bg.xml"));
        var profile = new Dictionary<string, object> { ["coins"] = 100.0, ["gems"] = 600.0, ["sort"] = new Dictionary<string, object> { ["seen"] = true, ["lv"] = 12.0 } };
        var tk = new Ticker(0);
        Ticker.Default = tk;
        var level = new SortLevel("fridge", 12, 832, 384, Program.Data(), profile);
        level.ShowTwists = false; level.ShowBlitzRules = false; level.Rescue = false;
        level.Start();
        level.Update();
        double end = double.MaxValue;
        while (tk.Now < end && tk.Now < 60000)
        {
            tk.Tick(tk.Now + 16); level.Update();
            if (end == double.MaxValue && level.Phase == "place") end = tk.Now + 1500;
        }
        Console.WriteLine($"phase {level.Phase} at {tk.Now} ms");
        if (Environment.GetEnvironmentVariable("SORT_HINT") == "1")
        {
            // HINT: the first for the ad (Remove Ads here), one squishy goes home; the button turns to the gems'
            level.AdsFree = true; level.Update(); level.TapHint();
            for (int i = 0; i < 60; i++) { tk.Tick(tk.Now + 16); level.Update(); }
        }
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outPng)));
        Png.Write(outPng, 2340, 1080, Render.Draw(bg, level.Layers, new SquishSquad.Ui.Blitz.ICardView[0], 2340, 1080));
        return 0;
    }
}
