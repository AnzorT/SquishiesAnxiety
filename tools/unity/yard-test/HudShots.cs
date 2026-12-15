// dotnet run ... -- hudshots <dir> [game ...]: one picture of each yard game mid-play (after PLAY, ~3.5 s in), so the
// in-game HUD shows (top bar, back orb, score/time pills, the game's own buttons/pads).
using System;
using System.Collections.Generic;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;
using V = SquishSquad.Creatures.Js.V;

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
    // dotnet run ... -- soccershots <dir> [skill] [k] [a] [step ms] [n] (2026-12-15): Penalty Kick's kick filmed - the
    // aim, then a frame every `step` ms from letting go (the run-up, the kick, the ball's flight, the keeper's dive)
    static int SoccerShots(string dir, string[] a)
    {
        SquishSquad.Ui.UiFont.ReadJson = n => System.IO.File.ReadAllText(Res("Fonts/" + n + ".json"));
        SquishSquad.Ui.UiFont.ParseJson = j => System.Text.Json.JsonSerializer.Deserialize<SquishSquad.Ui.UiFontData>(j, new System.Text.Json.JsonSerializerOptions { IncludeFields = true });
        SquishSquad.Ui.SvgText.Install();
        System.IO.Directory.CreateDirectory(dir);
        double D(int i, double d) => a.Length > i ? double.Parse(a[i], System.Globalization.CultureInfo.InvariantCulture) : d;
        double skill = D(0, 1), k = D(1, 0.35), aim = D(2, 0.7), step = D(3, 100); int n = (int)D(4, 16);
        var model = new SquishSquad.Games.Yard.View.YardGameModel(PW / DPR, PH / DPR);
        double now = 0;
        void Run(double ms) { for (double t = 0; t < ms; t += 16) { RigHost.Frame(16); now += 16; model.Draw(YardJs.Ui(), now); } }
        if (!YardJs.Open("soccer", "mittens")) { Console.WriteLine("FAIL soccer: didn't open"); return 1; }
        Run(1500);
        YardJs.Click("play");
        Run(2500);
        var inst = Rt.Get(Rt.Get(Rt.G("YardGames"), "_cur"), "inst");
        Rt.Invoke(inst, "_skill", (V)skill);
        Rt.Invoke(inst, "_aim", (V)k, (V)aim); Run(400); Shot(dir, "soccer-00-aim", model, now);
        Rt.Invoke(inst, "_shoot", (V)k, (V)aim);
        double t0 = now;
        for (int i = 1; i <= n; i++)
        {
            Run(step);
            var st = Rt.Invoke(Rt.G("JSON"), "stringify", Rt.Invoke(inst, "_state"));
            Console.WriteLine($"{now - t0,6:0} ms {Rt.ToStr(st)}");
            Shot(dir, $"soccer-{i:00}-{now - t0:0000}", model, now);
        }
        YardJs.Close();
        return 0;
    }
    // dotnet run ... -- hopshots <dir> [step ms] [n] [miss every] (2026-12-15): Hopscotch played - the right move pressed on each
    // beat (every `miss`th one wrong), a frame every `step` ms
    static int HopShots(string dir, string[] a)
    {
        SquishSquad.Ui.UiFont.ReadJson = n => System.IO.File.ReadAllText(Res("Fonts/" + n + ".json"));
        SquishSquad.Ui.UiFont.ParseJson = j => System.Text.Json.JsonSerializer.Deserialize<SquishSquad.Ui.UiFontData>(j, new System.Text.Json.JsonSerializerOptions { IncludeFields = true });
        SquishSquad.Ui.SvgText.Install();
        System.IO.Directory.CreateDirectory(dir);
        double D(int i, double d) => a.Length > i ? double.Parse(a[i], System.Globalization.CultureInfo.InvariantCulture) : d;
        double step = D(0, 33); int n = (int)D(1, 150), miss = (int)D(2, 0);
        var model = new SquishSquad.Games.Yard.View.YardGameModel(PW / DPR, PH / DPR);
        double now = 0; int pressed = 0;
        V inst = V.Null;
        void Run(double ms)
        {
            for (double t = 0; t < ms; t += 16)
            {
                RigHost.Frame(16); now += 16;
                if (!inst.IsNullish)
                {
                    var st = Rt.Invoke(inst, "_state");
                    var due = Rt.Get(st, "due");
                    if (Rt.ToStr(Rt.Get(st, "phase")) == "run" && !due.IsNullish && Rt.ToNum(due) <= 8)
                    {
                        pressed++; string act = Rt.ToStr(Rt.Get(st, "act"));
                        if (miss > 0 && pressed % miss == 0) act = act == "hop" ? "split" : "hop";
                        Rt.Invoke(inst, "_press", (V)act);
                    }
                }
                model.Draw(YardJs.Ui(), now);
            }
        }
        if (!YardJs.Open("hop", "mittens")) { Console.WriteLine("FAIL hop: didn't open"); return 1; }
        Run(1500);
        YardJs.Click("play");
        inst = Rt.Get(Rt.Get(Rt.G("YardGames"), "_cur"), "inst");
        for (int i = 0; i < n; i++)
        {
            Run(step);
            if (i % 10 == 0) Console.WriteLine($"{now,7:0} {Rt.ToStr(Rt.Invoke(Rt.G("JSON"), "stringify", Rt.Invoke(inst, "_state")))}");
            Shot(dir, $"hop-{i:000}", model, now);
        }
        YardJs.Close();
        return 0;
    }
}