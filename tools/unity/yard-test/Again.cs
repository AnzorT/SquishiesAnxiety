// dotnet run -c Release --project tools/unity/yard-test -- again [game]: the yard games' flow since 2026-12-19 (the user:
// "once user finishes with how to play we launch him in the game"): a game opens on its how-to (GOT IT!, no best on
// it), GOT IT! starts it, and PLAY AGAIN on the results starts the next game at once, with no how-to; the best is
// kept (the Yard Games page shows it under the card).
using System;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;

static partial class Program
{
    static int Again(string game)
    {
        int fail = 0;
        void Ok(bool c, string what) { Console.WriteLine((c ? "ok   " : "FAIL ") + what); if (!c) fail++; }
        void Run(int frames) { for (int i = 0; i < frames; i++) RigHost.Frame(16); }
        if (!YardJs.Open(game, "mittens")) return 1;
        Run(60);
        var u = YardJs.Ui();
        Ok(u.Phase == "intro", game + ": opens on how to play (" + u.Phase + ")");
        Ok(u.IntroSheet != null && u.IntroSheet.Best == "" && u.IntroSheet.How.Count > 0, "the sheet: the rules, no best");
        Ok(Rt.ToStr(Rt.Get(Rt.Invoke(Rt.G("__yard"), "el", "play"), "textContent")) == "Got it!", "its button: Got it!");
        YardJs.Click("play"); Run(30);
        Ok(YardJs.Ui().Phase == "play", "GOT IT! starts the game");
        // a score, then the end
        Rt.Invoke(Rt.Get(Rt.Get(Rt.G("YardGames"), "_cur"), "ctx"), "setScore", 7);
        Rt.Invoke(Rt.Get(Rt.Get(Rt.G("YardGames"), "_cur"), "ctx"), "finish", Rt.Invoke(Rt.G("JSON"), "parse", "{\"delay\":0}"));
        Run(60);
        u = YardJs.Ui();
        Ok(u.Phase == "result" && u.Res != null && u.Res.Buttons.Count == 2, "the results (" + u.Phase + ")");
        var saved = YardSave.Parse(YardJs.Saved());
        Ok(saved.Best.TryGetValue(game, out var b) && b == 7 && saved.Plays[game] == 1, "the best kept: 7, one play");
        YardJs.Click("res", 1); Run(30);
        u = YardJs.Ui();
        Ok(u.Phase == "play" && u.IntroSheet == null, "PLAY AGAIN: straight into the game (" + u.Phase + ")");
        Ok(!YardJs.Closed, "still in the game");
        YardJs.Close();
        Ok(YardJs.Open(game, "mittens"), "opened again from its card");
        Run(30);
        Ok(YardJs.Ui().Phase == "intro", "from the card: how to play again");
        YardJs.Close();
        Console.WriteLine(fail == 0 ? "again: all passed" : "again: " + fail + " failed");
        return fail == 0 ? 0 : 1;
    }
}
