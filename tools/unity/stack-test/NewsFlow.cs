// dotnet run -c Release --project tools/unity/stack-test -- newsflow
// A level that brings something new (Levels.NewsOf: the goal card at 11, a 4th stump at 22) opens its card
// (Ui/Cards/TwistShotCard, 2026-12-16) once the stumps are dealt: play waits under it; GOT IT! saves it (stack.news.<key>)
// and play starts; the same level again, or an older save past it, has no card. Played through StackGame on UnityStubs.cs
// (no pictures).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SquishSquad.Anim;
using SquishSquad.Games.Stack;
using SquishSquad.Ui.Cards;
using UnityEngine;

static class NewsFlow
{
    static bool _ok = true;
    static void Check(bool c, string what) { Console.WriteLine($"  {(c ? "ok  " : "FAIL")} {what}"); _ok &= c; }

    public static int Run(Func<string, string> res)
    {
        Fx.LikeWeb = true;
        Card.LoadXml = n => File.ReadAllText(res("Cards/" + n + ".xml"));
        Resources.Loader = (p, t) =>
        {
            if (t == typeof(TextAsset))
            {
                foreach (var ext in new[] { ".xml", ".json", ".txt" }) if (File.Exists(res(p + ext))) return new TextAsset { name = p, text = File.ReadAllText(res(p + ext)) };
                if (p.EndsWith(".jpg") && File.Exists(res(p + ".bytes"))) return new TextAsset { name = p, bytes = File.ReadAllBytes(res(p + ".bytes")) };
                return null;
            }
            if (t == typeof(Texture2D) || t == typeof(Texture)) return File.Exists(res(p + ".png")) ? new Texture2D { name = p } : null;
            return null;
        };
        StackGame.ShowNews = true;
        var bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        StackGame Level(int lv, out Action<double> run)
        {
            var g = StackGame.Create(new GameObject("root").transform, lv, 2340, 1080);
            g.Save = false;
            g.Init(0);
            double now = 0;
            run = ms => { double end = now + ms; while (now < end) { now = Math.Min(now + 16, end); g.Advance(now); } };
            return g;
        }
        bool Press(StackGame g, string label)
        {
            var cards = (IEnumerable<Card>)typeof(StackGame).GetProperty("Cards", bf).GetValue(g);
            foreach (var c in cards.Reverse()) foreach (var b in c.Buttons) if (b.Look != null && b.Look.Label.StartsWith(label)) { b.OnPress(); return true; }
            return false;
        }
        Dictionary<string, object> Player(double lv) => new Dictionary<string, object>
        {
            ["coins"] = 100.0, ["gems"] = 600.0, ["ownedIds"] = new List<object> { "1" },
            ["stack"] = new Dictionary<string, object> { ["seen"] = true, ["lv"] = lv },
        };

        Console.WriteLine("Squish Stack: a new difficulty's card");
        StackGame.Profile = Player(11);
        var a = Level(11, out var runA);
        runA(5000);
        Check(a.NewsUp && a.Phase != "play", $"level 11: GOAL CARD!'s card once the stumps are dealt, play waiting ({a.Phase})");
        Check(Press(a, "GOT IT"), "GOT IT!");
        runA(800);
        Check(!a.NewsUp && a.Phase == "play" && Levels.NewsMet(StackGame.Profile, "picture"), "it goes, it's saved (stack.news.picture), play starts");
        var b = Level(11, out var runB);
        runB(5000);
        Check(!b.NewsUp && b.Phase == "play", "level 11 again: no card (once)");

        StackGame.Profile = Player(22);
        var c22 = Level(22, out var run22);
        run22(5000);
        Check(c22.NewsUp && Levels.NewsOf(Levels.LevelSpec(22, Levels.Record(StackGame.Profile).Skill), StackGame.Profile) == "cushion", "level 22: A 4TH STUMP!'s card");
        StackGame.Profile = Player(30);
        var old = Level(22, out var runOld);
        runOld(5000);
        Check(!old.NewsUp && old.Phase == "play", "an older save past level 22: no card");
        for (int lv = 1; lv < 11; lv++)
            if (Levels.NewsOf(Levels.LevelSpec(lv, Levels.Record(Player(lv)).Skill), Player(lv)) != null) Check(false, $"level {lv} brings no card");
        Console.WriteLine(_ok ? "newsflow: all ok" : "newsflow: FAILED");
        return _ok ? 0 : 1;
    }
}
