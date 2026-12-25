// dotnet run ... -- flow <dir> <game> [play s]: a yard game's opening as the player sees it (2026-12-21: no poster, the
// game behind the HOW TO PLAY card, GOT IT! held and let go, the choosing screen on a game with choices and its GO, then
// the game played a few seconds with a tap in the middle now and then), as SVG frames <dir>/f0000.svg... at 15 a second
// (Shots' composition; drawn to pictures by tools/unity/park-games/shots.mjs-like rendering of the caller's).
using System;
using System.IO;
using SquishSquad.Games.Yard;
using SquishSquad.Games.Yard.View;
using SquishSquad.Ui;
using System.Text.Json;
using SquishSquad.Creatures.Js;

static partial class Program
{
    static int Flow(string dir, string game, double playS)
    {
        UiFont.ReadJson = n => File.ReadAllText(Res("Fonts/" + n + ".json"));
        UiFont.ParseJson = j => JsonSerializer.Deserialize<UiFontData>(j, new JsonSerializerOptions { IncludeFields = true });
        SvgText.Install();
        Directory.CreateDirectory(dir);
        // (FLOWPICS=1: HOW TO PLAY is the picture pages, YardHowTo: no text sheet here; park-games yhowseq draws the card)
        var model = new YardGameModel(PW / DPR, PH / DPR) { Popup = true, Pictures = Environment.GetEnvironmentVariable("FLOWPICS") == "1" };
        double now = 0, nextShot = 0; int n = 0;
        void Run(double ms, Action<double> each = null)
        {
            for (double t = 0; t < ms; t += 1000.0 / 60)
            {
                each?.Invoke(t);
                RigHost.Frame(1000.0 / 60); now += 1000.0 / 60;
                var u = YardJs.Ui();
                if (now >= nextShot) { File.WriteAllText(Path.Combine(dir, $"f{n++:0000}.svg"), Compose(model, u, now)); nextShot += 1000.0 / 15; }
                else model.Draw(u, now);
            }
        }
        if (!YardJs.Open(game, "mittens")) return 1;
        // (FLOWHOW=ms: how long HOW TO PLAY stays up before GOT IT!)
        Run(double.TryParse(Environment.GetEnvironmentVariable("FLOWHOW"), out var how) ? how : 3000);
        model.Held = "play"; Run(250); model.Held = null;
        if (YardGameModel.HasChoices(YardJs.Ui()))
        {
            model.PickWhat = game == "slide" ? "Slide" : game == "tramp" ? "Trampoline" : "Style";
            model.Pick(true, now); Run(2000);
            model.Held = "go"; Run(250); model.Held = null;
        }
        YardJs.Click("play");
        double last = -1e9;
        Run(playS * 1000, t =>
        {
            if (t - last < 1300) return;
            last = t; YardJs.Pointer("pointerdown", 390, 200); YardJs.Pointer("pointerup", 390, 200);
        });
        Console.WriteLine($"{game}: {n} frames, phase {YardJs.Ui().Phase}");
        return 0;
    }
}
