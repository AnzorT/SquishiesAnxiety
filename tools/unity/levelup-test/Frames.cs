// frames: the LEVEL UP screen at set moments (see Program.cs).
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using SquishSquad.Anim;
using SquishSquad.Screens;
using SquishSquad.Ui.Screens;

static partial class Program
{
    const float SW = 832, SH = 384;

    static int Frames(string dir, int from, int to, string[] moments)
    {
        Directory.CreateDirectory(dir);
        var t = new Ticker(0);
        Ticker.Default = t;
        var layout = System.Text.Json.JsonSerializer.Deserialize<SquishSquad.Menu.LevelPassLayout>(File.ReadAllText(Res("LevelPass/levelpass.json")), new System.Text.Json.JsonSerializerOptions { IncludeFields = true });
        var cards = SquishSquad.Menu.LevelUnlocks.Cards(layout, from, to, "2026-12-08", out bool prize);
        Console.WriteLine($"{cards.Count} cards: " + string.Join(", ", cards.Select(c => c.Picture)));
        var view = new LevelUpView(from, to, cards, prize, SW, SH, t);
        var events = moments.Select(m => m.StartsWith("drag:") ? (ms: double.Parse(m.Split(':')[1], CultureInfo.InvariantCulture), dx: double.Parse(m.Split(':')[2], CultureInfo.InvariantCulture)) : (ms: double.Parse(m, CultureInfo.InvariantCulture), dx: double.NaN))
            .OrderBy(e => e.ms).ToList();
        foreach (var (ms, dx) in events)
        {
            while (t.Now < ms) { t.Tick(Math.Min(t.Now + 16, ms)); view.Pieces(); }
            if (!double.IsNaN(dx))
            {
                float y = view.RowY + 40, x0 = SW / 2;
                view.Down(x0, y);
                for (int i = 1; i <= 8; i++) { t.Tick(t.Now + 16); view.Move(x0 + (float)dx * i / 8, y); }
                view.Up(x0 + (float)dx, y);
                continue;
            }
            var svg = Pieces.Compose(view.Pieces(), SW, SH);
            var png = Path.Combine(dir, $"levelup-{from}-{to}-{ms}.png");
            File.WriteAllText(Path.ChangeExtension(png, ".svg"), svg);
            Png.Write(png, (int)SW * 2, (int)SH * 2, Draw(svg, (int)SW * 2, (int)SH * 2));
            Console.WriteLine(png);
        }
        return 0;
    }
}
