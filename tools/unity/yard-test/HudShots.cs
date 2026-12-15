// dotnet run ... -- hudshots <dir> [game ...]: one picture of each yard game mid-play (after PLAY, ~3.5 s in), so the
// in-game HUD shows (top bar, back orb, score/time pills, the game's own buttons/pads).
using System;
using System.Collections.Generic;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;

static partial class Program
{
    static int HudShots(string dir, string[] games)
    {
        SquishSquad.Ui.UiFont.ReadJson = n => System.IO.File.ReadAllText(Res("Fonts/" + n + ".json"));
        SquishSquad.Ui.UiFont.ParseJson = j => System.Text.Json.JsonSerializer.Deserialize<SquishSquad.Ui.UiFontData>(j, new System.Text.Json.JsonSerializerOptions { IncludeFields = true });
        SquishSquad.Ui.SvgText.Install();
        System.IO.Directory.CreateDirectory(dir);
        int bad = 0;
        foreach (var game in games)
        {
            var model = new SquishSquad.Games.Yard.View.YardGameModel(PW / DPR, PH / DPR);
            double now = 0;
            void Run(double ms) { for (double t = 0; t < ms; t += 16) { RigHost.Frame(16); now += 16; model.Draw(YardJs.Ui(), now); } }
            if (!YardJs.Open(game, "mittens")) { Console.WriteLine($"FAIL {game}: didn't open"); bad++; continue; }
            Run(1500);
            YardJs.Click("play");
            Run(3500);
            var phase = YardJs.Ui().Phase;
            Console.WriteLine($"{game}: phase {phase}, hits {string.Join(",", model.Hits.ConvertAll(h => h.id))}");
            Shot(dir, "yard-" + game, model, now);
            YardJs.Close();
        }
        return bad;
    }

    // dotnet run ... -- climbshots <dir> (2026-12-15): Hoop Climb's start - dribbling, the tap's wind-up, the throw, after it
    static int ClimbShots(string dir)
    {
        SquishSquad.Ui.UiFont.ReadJson = n => System.IO.File.ReadAllText(Res("Fonts/" + n + ".json"));
        SquishSquad.Ui.UiFont.ParseJson = j => System.Text.Json.JsonSerializer.Deserialize<SquishSquad.Ui.UiFontData>(j, new System.Text.Json.JsonSerializerOptions { IncludeFields = true });
        SquishSquad.Ui.SvgText.Install();
        System.IO.Directory.CreateDirectory(dir);
        var model = new SquishSquad.Games.Yard.View.YardGameModel(PW / DPR, PH / DPR);
        double now = 0;
        void Run(double ms) { for (double t = 0; t < ms; t += 16) { RigHost.Frame(16); now += 16; model.Draw(YardJs.Ui(), now); } }
        if (!YardJs.Open("climb", "mittens")) { Console.WriteLine("FAIL climb: didn't open"); return 1; }
        Run(1500);
        YardJs.Click("play");
        Run(3000); Shot(dir, "climb-1-dribble", model, now);
        YardJs.Pointer("pointerdown", 400, 200); YardJs.Pointer("pointerup", 400, 200);
        Run(300); Shot(dir, "climb-2-windup", model, now);
        Run(400); Shot(dir, "climb-3-throw", model, now);
        Run(2000); Shot(dir, "climb-4-after", model, now);
        Console.WriteLine("climb: phase " + YardJs.Ui().Phase);
        YardJs.Close();
        return 0;
    }
}
