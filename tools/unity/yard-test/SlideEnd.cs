// dotnet run -c Release --project tools/unity/yard-test -- slideend <km/h> [dir]: Slide & Splash's ending as Unity runs it.
// The ride is pushed to the lip at that speed (the game's _setV / _ff hooks, as webgame tests do), then the ending plays
// frame by frame (16 ms): the phases with their times, the toasts, the sounds asked for (Unity plays its own clips by
// name), what the stage holds (Unity draws only <svg> layers and .yg-crl creature layers), the cost of a frame in the
// realm (the ride's too), the result card. With [dir], a picture every half second (YARD_SHOTMS),
// drawn as Unity draws it (unity-slide<kmh>-<n>.png).
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;
using SquishSquad.Games.Yard.View;
using SquishSquad.Ui;

static partial class Program
{
    static int SlideEnd(double kmh, string dir)
    {
        YardGameModel model = null;
        if (dir != null)
        {
            UiFont.ReadJson = n => File.ReadAllText(Res("Fonts/" + n + ".json"));
            UiFont.ParseJson = j => JsonSerializer.Deserialize<UiFontData>(j, new JsonSerializerOptions { IncludeFields = true });
            SvgText.Install();
            Directory.CreateDirectory(dir);
            model = new YardGameModel(PW / DPR, PH / DPR);
        }
        // (YARD_WARM=1: one ride played and closed first, so .NET's first-call compiling, which the phone's IL2CPP build
        // doesn't have, is out of the numbers)
        if (Environment.GetEnvironmentVariable("YARD_WARM") == "1")
        {
            if (!YardJs.Open("slide", "mittens")) return 1;
            for (int i = 0; i < 60; i++) RigHost.Frame(16);
            YardJs.Click("play");
            for (int i = 0; i < 400; i++) RigHost.Frame(16);
            YardJs.Close();
            for (int i = 0; i < 10; i++) RigHost.Frame(16);
        }
        if (!YardJs.Open("slide", "mittens")) { Console.Error.WriteLine("no slide game"); return 1; }
        double now = 0;
        for (int i = 0; i < 60; i++) { RigHost.Frame(16); now += 16; }
        YardJs.Click("play");
        for (int i = 0; i < 60; i++) { RigHost.Frame(16); now += 16; }
        // the ride itself, 5 s of it, left to ride on its own
        var ride = new List<double>(); var rsw = new Stopwatch();
        int worst = 0;
        for (int i = 0; i < 300; i++) { rsw.Restart(); RigHost.Frame(16); ride.Add(rsw.Elapsed.TotalMilliseconds); now += 16; if (ride[i] > ride[worst]) worst = i; }
        Console.WriteLine($"ride: the slowest frame is the {worst + 1}th");
        ride.Sort(); double ravg = 0; foreach (var t in ride) ravg += t; ravg /= ride.Count;
        Console.WriteLine($"ride frame: avg {ravg:0.00} ms, p95 {ride[(int)(ride.Count * 0.95)]:0.00} ms, max {ride[ride.Count - 1]:0.00} ms");
        var inst = Rt.Get(Rt.Get(Rt.G("YardGames"), "_cur"), "inst");
        string Phase(V s) => Rt.ToStr(Rt.Get(s, "phase"));
        // the lane arrows (Unity draws them, YardGameArt.Pad): there while you ride, each press a lane toward its edge
        {
            double Lane() => Rt.ToNum(Rt.Get(Rt.Invoke(inst, "_state"), "l"));
            var pu = YardJs.Ui(); var sides = new List<string>(); foreach (var (right, icon) in pu.Pad) sides.Add((right ? "right" : "left") + (icon.Contains("<path") ? " (arrow)" : " (no arrow)"));
            double l0 = Lane(); YardJs.PadPress(1); for (int i = 0; i < 30; i++) { RigHost.Frame(16); now += 16; }
            double l1 = Lane(); YardJs.PadPress(0); for (int i = 0; i < 30; i++) { RigHost.Frame(16); now += 16; }
            double l2 = Lane(); YardJs.PadPress(0); for (int i = 0; i < 30; i++) { RigHost.Frame(16); now += 16; }
            double l3 = Lane();
            Console.WriteLine($"lane arrows: {pu.Pad.Count} [{string.Join(", ", sides)}]; lane {l0} -> right arrow {l1} -> left {l2} -> left {l3}");
            if (model != null) { model.Draw(YardJs.Ui(), now); Shot(dir, $"slide{kmh}-ride", model, now); }
        }
        var st = Rt.Invoke(inst, "_state");
        for (int k = 0; k < 6000; k++)
        {
            Rt.Invoke(inst, "_setV", kmh);
            st = Rt.Invoke(inst, "_ff", 0.01);
            string ph = Phase(st);
            if (ph != "ride" && ph != "ramp") break;
        }
        YardJs.Sfx();
        Console.WriteLine($"at the lip: {Rt.ToNum(Rt.Get(st, "lip"))} km/h, phase {Phase(st)}");
        var phases = new List<string>(); var toasts = new List<string>(); var seenToast = new HashSet<int>(); var sfx = new List<string>();
        var times = new List<double>(); int maxCreatures = 0, maxSvg = 0; var ignored = new HashSet<string>();
        var sw = new Stopwatch(); string last = null, result = null; int shot = 0;
        int every = int.TryParse(Environment.GetEnvironmentVariable("YARD_SHOTMS"), out var sms) && sms >= 16 ? sms / 16 : 31;   // a picture every ~0.5 s
        for (int f = 0; f < 14000 / 16; f++)
        {
            sw.Restart(); RigHost.Frame(16); times.Add(sw.Elapsed.TotalMilliseconds); now += 16;
            string ph = Phase(Rt.Invoke(inst, "_state"));
            if (ph != last) { phases.Add($"{f * 16 / 1000.0:0.00}s {ph}"); last = ph; }
            foreach (var s in YardJs.Sfx()) sfx.Add($"{f * 16 / 1000.0:0.0}s {s}");
            var u = YardJs.Ui();
            foreach (var t in u.Toasts) if (seenToast.Add(t.Id)) toasts.Add(t.Text);
            int svgs = 0, crs = 0;
            foreach (var el in YardJs.Stage())
            {
                if (YardJs.Tag(el) == "svg") svgs++;
                else if (YardJs.Has(el, "yg-crl")) crs += YardJs.Children(el).Count;
                else ignored.Add(YardJs.Tag(el) + "." + YardJs.Class(el));
            }
            maxSvg = Math.Max(maxSvg, svgs); maxCreatures = Math.Max(maxCreatures, crs);
            if (model != null) model.Draw(u, now);
            if (model != null && f % every == 0 && u.Phase == "play") Shot(dir, $"slide{kmh}-{shot++:00}", model, now);
            if (u.Phase == "result" && u.Res != null) { result = $"{u.Res.Title} | {u.Res.Score} | {u.Res.Sub}"; if (model != null) Shot(dir, $"slide{kmh}-result", model, now); break; }
        }
        times.Sort();
        double avg = 0; foreach (var t in times) avg += t; avg /= Math.Max(1, times.Count);
        Console.WriteLine("phases: " + string.Join(", ", phases));
        Console.WriteLine("toasts: " + string.Join(" / ", toasts));
        Console.WriteLine("sounds: " + string.Join(", ", sfx));
        Console.WriteLine($"stage: up to {maxSvg} svg layers, up to {maxCreatures} creatures; not drawn by Unity: {(ignored.Count == 0 ? "none" : string.Join(", ", ignored))}");
        Console.WriteLine($"realm frame: avg {avg:0.00} ms, p95 {times[(int)(times.Count * 0.95)]:0.00} ms, max {times[times.Count - 1]:0.00} ms ({times.Count} frames)");
        Console.WriteLine("result: " + (result ?? "none (no card within 14 s)"));
        return result == null ? 3 : 0;
    }
}
