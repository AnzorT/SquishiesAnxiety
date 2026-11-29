// `open [games...]`: a yard game's opening, timed (YardJs.Open, its first frames): what its how-to sheet's first frame
// waits for on the phone (yard game update 0.8-3 s on the A15)
using System;
using System.Diagnostics;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;

static partial class Program
{
    static int OpenTime(string[] games)
    {
        foreach (var g in games)
        {
            var sw = Stopwatch.StartNew();
            bool ok = YardJs.Open(g, "mittens");
            double open = sw.Elapsed.TotalMilliseconds;
            sw.Restart(); RigHost.Frame(16); double f1 = sw.Elapsed.TotalMilliseconds;
            sw.Restart(); YardJs.Ui(); double ui = sw.Elapsed.TotalMilliseconds;
            sw.Restart(); foreach (var el in YardJs.Stage()) if (YardJs.Tag(el) == "svg") YardJs.Markup(el); double mk = sw.Elapsed.TotalMilliseconds;
            sw.Restart(); for (int i = 0; i < 10; i++) RigHost.Frame(16); double f10 = sw.Elapsed.TotalMilliseconds / 10;
            sw.Restart(); YardJs.Click("play"); RigHost.Frame(16); double play = sw.Elapsed.TotalMilliseconds;
            Console.WriteLine($"  {g}: open {open:0} ms (ok {ok}), first frame {f1:0}, ui {ui:0}, layers' markup {mk:0}, then {f10:0.0} ms a frame; play + frame {play:0}");
        }
        return 0;
    }
}

static partial class Program
{
    // `openparts [game] [n]`: the open's parts as yard-host.js does them (mount the yard app, pick the player, play)
    static int OpenParts(string game, int n)
    {
        var Y = Rt.G("YardGames"); var doc = Rt.G("document");
        V g = default; var games = Rt.Get(Y, "GAMES");
        if (games.O is JsArray ga) for (int i = 0; i < ga.Len; i++) if (Rt.ToStr(Rt.Get(ga.At(i), "id")) == game) g = ga.At(i);
        for (int r = 0; r < n; r++)
        {
            var sw = Stopwatch.StartNew();
            var root = Rt.Invoke(doc, "createElement", "div"); Rt.Invoke(Rt.Get(doc, "body"), "appendChild", root);
            var app = Rt.Invoke(Y, "mount", root); double mount = sw.Elapsed.TotalMilliseconds;
            sw.Restart(); Rt.Invoke(app, "play", g); double play = sw.Elapsed.TotalMilliseconds;
            sw.Restart(); RigHost.Frame(16); double f1 = sw.Elapsed.TotalMilliseconds;
            Console.WriteLine($"  {game} #{r}: mount {mount:0.0} ms, play {play:0.0} ms, first frame {f1:0.0} ms");
            Rt.Invoke(Rt.Get(doc, "body"), "removeChild", root);
        }
        return 0;
    }
}
