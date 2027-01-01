// dotnet run -c Release --project tools/unity/squish-test -- leave <out dir>
// Stress Squish's way out (SquishLeave: the park's own LEAVE THE GAME? and coins' card) over its screen at the Galaxy A15's
// 796 x 367 dp: <out>/leave-ask.png, leave-coins.png, leave-doubled.png.
// Checks: back asks, back again stays; KEEP PLAYING stays; LEAVE shows the coins won, whole from the start; its x2 pays them
// once more, once; Park games goes out, Play again goes on with nothing left on the screen; every piece's markup is drawn
// once, not every frame.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using SquishSquad.Anim;
using SquishSquad.Backend;
using SquishSquad.Games.Squish;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Ui.Screens;

static class LeaveTest
{
    const float W = 796, H = 367;
    static int _bad;
    static void Check(bool ok, string what) { Console.WriteLine($"  {(ok ? "ok  " : "FAIL")} {what}"); if (!ok) _bad++; }

    public static int Run(string dir)
    {
        dir = Path.GetFullPath(dir); Directory.CreateDirectory(dir);
        var opts = new JsonSerializerOptions { IncludeFields = true };
        UiFont.ReadJson = n => File.ReadAllText(Program.Res("Fonts/" + n + ".json"));
        UiFont.ParseJson = j => JsonSerializer.Deserialize<UiFontData>(j, opts);
        SquishHudArt.Xml = n => File.ReadAllText(Program.Res("Squish/hud/" + n + ".xml"));
        Card.LoadXml = n => File.ReadAllText(Program.Res("Cards/" + n + ".xml"));
        var L = new SquishLayout(W, H, (IDictionary<string, object>)Json.Parse(File.ReadAllText(Program.Res("Squish/hud.json"))));
        string hud = HowToTest.Hud(L, true);
        var tk = new Ticker(0); Ticker.Default = tk;
        int won = 124, outs = 0, again = 0, paid = 0;
        var v = new SquishLeave(W, H) { Won = () => won, Out = () => outs++, Again = () => again++, Doubled = n => paid += n };
        var list = new List<ScreenPiece>(); var was = new Dictionary<string, string>(); int drawn = 0;

        void To(double ms)
        {
            double to = tk.Now + ms;
            while (tk.Now < to)
            {
                tk.Tick(Math.Min(tk.Now + 16, to)); list.Clear(); v.AddPieces(list, tk.Now);
                foreach (var p in list) { var m = p.Svg ?? p.Solid; if (!was.TryGetValue(p.Id, out var o) || o != m) { was[p.Id] = m; drawn++; } }
            }
        }
        void Shot(string name)
        {
            var sb = new StringBuilder(hud); int n = 0;
            foreach (var p in list) HowToTest.Piece(sb, p, ref n);
            HowToTest.Render(sb.Append("</svg>").ToString(), Path.Combine(dir, name + ".png"));
        }
        void Tap(float x, float y) { v.Down(x, y); To(32); v.Lift(x, y); }
        void Press(string id) { var p = v.TestHit(id); Check(p != null, id + " is there"); if (p != null) Tap(p.Value.x, p.Value.y); }

        v.Back(); To(700); Check(v.Asking, "back asks"); v.Back(); To(500); Check(!v.Up && list.Count == 0, "back again: stays, nothing left up");
        v.Back(); To(900); Shot("leave-ask");
        Tap(W / 2, 187); To(500); Check(!v.Up && outs == 0, "KEEP PLAYING stays");
        v.Back(); To(700); Tap(W / 2, 250); To(48);
        Check(v.Result && !v.Asking, "LEAVE: the coins' card");
        To(700); Shot("leave-coins"); drawn = 0; To(600); Check(drawn <= 1, "at rest nothing is drawn again: " + drawn);
        To(300); Press("res:ad"); To(60); To(1200); Shot("leave-doubled"); Check(paid == won, "the x2 pays them once more: " + paid);
        Check(v.TestHit("res:ad") == null, "the x2 is gone");
        Press("res:1"); To(100); Check(again == 1 && !v.Up && list.Count == 0, "Play again: on with it, nothing left up");
        won = 0; v.Back(); To(700); Tap(W / 2, 250); To(1500); Check(v.Result && v.TestHit("res:ad") == null, "nothing won: no x2");
        Press("res:0"); Check(outs == 1, "Park games: out");
        v.Back(); Check(outs == 2, "back on the coins' card: out");
        Console.WriteLine(_bad == 0 ? "leave: all ok" : $"leave: {_bad} failed");
        return _bad == 0 ? 0 : 1;
    }
}
