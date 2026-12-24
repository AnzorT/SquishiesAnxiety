// The Yard Games page (unity/Assets/Scripts/Games/Yard/View/YardPageModel.cs) at the moments
// tools/unity/house/export-yardpage.mjs screenshotted it in the app: hoop and tramp bought (tramp's best 240), the row
// at its start, scrolled and at its end. The posters' creatures are left out on both sides (the app's were not drawn:
// YardGames.posterRig off; Unity's are the live rigs, not run here).
//   dotnet run -c Release --project tools/unity/pages-test -- yd
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using SquishSquad.Games.Yard.View;
using SquishSquad.Menu;

static partial class Program
{
    static IEnumerable<object> YardScenes()
    {
        var text = File.ReadAllText(Res("Yard/page/yardpage.json"));
        var L = JsonSerializer.Deserialize<YardPageLayout>(text, Opts);
        var doc = JsonDocument.Parse(text).RootElement;
        double W = L.reference.px[0], H = L.reference.px[1];
        foreach (var s in doc.GetProperty("shots").EnumerateArray())
        {
            var owned = new HashSet<string>(); foreach (var o in s.GetProperty("owned").EnumerateArray()) owned.Add(o.GetString());
            var best = new Dictionary<string, int>(); foreach (var b in s.GetProperty("best").EnumerateObject()) best[b.Name] = b.Value.GetInt32();
            var m = new YardPageModel(L, W, H) { Open = owned.Contains, Best = id => best.TryGetValue(id, out var v) ? v : 0, Scroll = s.GetProperty("scroll").GetDouble() };
            Console.WriteLine($"{s.GetProperty("name").GetString()}: scroll {m.Scroll} of {m.ScrollMax:0.##} (app {L.scrollMax})");
            yield return Scene(s.GetProperty("name").GetString(), s.GetProperty("file").GetString(), null, "Yard/page", m.Draw(5000), new[] { W, H });
        }
    }

    // The creature too worn out to play (HouseNeeds.CantPlay) and the picker: their taps checked, their moments drawn (no
    // screenshots of the app to compare with), at the A15's shape and a 16:9 one.
    //   dotnet run -c Release --project tools/unity/pages-test -- pick
    static IEnumerable<object> PickScenes()
    {
        var L = JsonSerializer.Deserialize<YardPageLayout>(File.ReadAllText(Res("Yard/page/yardpage.json")), Opts);
        var C = JsonSerializer.Deserialize<CharactersLayout>(File.ReadAllText(Res("Characters/characters.json")), Opts);
        void Check(bool ok, string what) { Console.WriteLine((ok ? "  ok  " : "  BAD ") + what); if (!ok) Environment.ExitCode = 1; }
        var all = new List<YardPageModel.Pick>();
        for (int i = 0; i < 40; i++)
        {
            var c = C.roster[i]; string word = i % 5 == 3 ? "hungry" : i % 7 == 5 ? "sleepy" : null;
            all.Add(new YardPageModel.Pick { Key = c.key, Name = c.name, Word = word, Text = word == null ? null : c.name + " is too " + word + " to play. Feed them in the Kitchen!", Still = Array.Find(C.stills, s => s.key == c.key).still });
        }
        foreach (double W in new[] { 2340.0, 1920.0 })
        {
            const double H = 1080; double now = 5000; string shape = W > 2000 ? "a15" : "16x9"; int asked = 0; string got = null;
            var me = all[3];
            var m = new YardPageModel(L, W, H) { Open = id => id != "soccer", Player = me, LowWord = me.Word, LowText = me.Text, Picks = () => { asked++; return all; } };
            m.OnPick = p => { got = p.Key; m.LowWord = p.Word; };
            double pu = m.G.Pu;
            PageDraw Run(int f) { PageDraw d = default; for (int i = 0; i < f; i++) { now += 16.7; d = m.Draw(now); } return d; }
            bool Tap(double x, double y) { m.PickDown(x * pu, y * pu, now); Run(2); return m.PickUp(x * pu, y * pu, now); }
            m.Toast(me.Text, now); yield return Scene("low-" + shape, null, null, "Yard/page", Run(30), new[] { W, H });
            Check(m.HitTest(W - 90 * pu, 34 * pu, out _) == YardPageModel.Hit.Player, shape + ": the pill top right");
            now += 3000; m.OpenPicker(now); int first = m.Draw(now).Layer.Count(d => d.Key != null && d.Key.StartsWith("still:")); Check(m.Picking && asked == 1 && first <= 3, $"  opens, {first - 1} cards the first frame");
            yield return Scene("pick-" + shape, null, null, "Yard/page", Run(40), new[] { W, H });
            Check(!Tap(34 + 14 + 40, 108 + 50) && m.Picking && m.ToastText == me.Text, "  the player, worn out, tapped: says what helps");
            now += 3000;
            m.PickDown(600 * pu, 200 * pu, now); for (int i = 1; i <= 10; i++) { now += 16.7; m.PickMove((600 - i * 40) * pu, now); m.Draw(now); }
            Check(!m.PickUp(200 * pu, 200 * pu, now) && m.Picking && got == null, "  dragged: nobody picked"); m.PickWheel(5000); 
            m.Toast(all[8].Text, now); yield return Scene("pick-end-" + shape, null, null, "Yard/page", Run(40), new[] { W, H });
            m.PickWheel(-9000); Run(5);
            Check(Tap(34 + 14 + 40, 108 + 117 + 50) && got == all[0].Key && !m.Picking && m.Player == all[0] && m.ToastText == null, "  a ready one tapped: it plays (" + got + ")"); yield return Scene("picked-" + shape, null, null, "Yard/page", Run(5), new[] { W, H });
            got = null; m.OpenPicker(now); Check(Tap(34 + 14 + 40, 108 + 50) && !m.Picking && got == null, "  the player's own card: closes, nothing changes");
            m.OpenPicker(now); Check(Tap(W / pu - 10, 200) && !m.Picking, "  beside the panel: closes");
            m.OpenPicker(now); Check(Tap(W / pu - 34 - 28, 62 + 24) && !m.Picking, "  the X: closes");
        }
    }
}
