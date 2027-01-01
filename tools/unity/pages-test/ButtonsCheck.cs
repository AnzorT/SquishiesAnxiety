// -- buttons: the Characters page's line of buttons over the cards (CharactersFilter): everyone first, one button lit at a
// time, each showing its own creatures, all of them tappable on every screen shape (dragged when they don't fit).
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using SquishSquad.Menu;

static partial class Program
{
    static int Buttons()
    {
        int bad = 0;
        void Is(bool ok, string what) { if (!ok) { bad++; Console.WriteLine("  FAIL " + what); } }
        var all = JsonSerializer.Deserialize<CharactersLayout>(File.ReadAllText(Res("Characters/characters.json")), Opts);
        var later = Regex.Matches(Regex.Match(File.ReadAllText(Path.Combine(Root, "functions/squad.js")), @"const LATER = \[([^\]]*)\]").Groups[1].Value, @"\d+").Select(x => x.Value).ToHashSet();
        var launch = all.Only(c => (c.set == "snack" || c.set == "fruit" || c.set == "pet") && !later.Contains(c.appId));
        foreach (var (w, h) in new[] { (2340.0, 1080.0), (1560.0, 720.0), (1280.0, 720.0), (2400.0, 1080.0), (1920.0, 1200.0), (1024.0, 768.0) })
            foreach (var l in new[] { launch, all })
            {
                string at = $"{w}x{h} {(l == launch ? "launch" : "all")}: ";
                var m = new CharactersModel(l, w, h, l.demo.owned, l.demo.sel, 0);
                m.Draw(9000);
                var f = m.Filter;
                int Shown() => f.Sections.Sum(s => s.Cards.Count);
                Is(f.Lit.Key == "all" && Shown() == f.All.Count, at + "everyone at first");
                if (l == launch) Is(string.Join(",", f.Chips.Select(c => c.Key)) == "all,r0,r1,r2,r3,g0,g1,g2" && f.All.Count == 30, at + string.Join(",", f.Chips.Select(c => c.Key)));
                if (l == launch && w / h > 1.6) Is(f.Bar.Max == 0, at + "all the buttons fit");
                double t = 10000;
                foreach (var c in f.Chips.Concat(new[] { f.Chips[0] }))
                {
                    // (dragged to it, when they don't all fit)
                    f.Bar.Value = Math.Max(0, Math.Min(f.Bar.Max, c.X + c.W / 2 - m.G.PgW / 2));
                    double x = c.X + c.W / 2 - f.Bar.Value, y = c.Y + c.H / 2;
                    Is(x > 0 && x < m.G.PgW, at + c.Name + " in reach");
                    Is(m.HitTest(x * m.G.Pu, y * m.G.Pu, out var key) == CharactersModel.HitKind.Filter && key == c.Key, at + c.Name + " takes its tap: " + key);
                    m.TapFilter(key, t); t += 1000; m.Draw(t);
                    Is(f.Lit == c, at + c.Name + " lit");
                    var cards = f.Sections.SelectMany(s => s.Cards).ToList();
                    Is(cards.Count > 0 && cards.All(q => c.Kind == CharactersFilter.ChipKind.All || (c.Kind == CharactersFilter.ChipKind.Rarity ? q.Rar : q.Group) == c.Value), at + c.Name + " shows its own");
                    Is(c.Kind != CharactersFilter.ChipKind.All || cards.Count == f.All.Count, at + "All shows everyone again");
                    m.TapFilter(key, t); Is(f.Lit == c, at + c.Name + " tapped again stays");
                    var k0 = cards[0]; double cx = k0.X - m.Row.Value + k0.W / 2;
                    if (cx > 50) Is(m.HitTest(cx * m.G.Pu, 350 * m.G.Pu, out var ck) == CharactersModel.HitKind.Card && ck == k0.Who.key, at + c.Name + ": its first card takes a tap");
                }
            }
        Console.WriteLine(bad == 0 ? "buttons: all ok" : $"buttons: {bad} failed");
        return bad == 0 ? 0 : 1;
    }
}
