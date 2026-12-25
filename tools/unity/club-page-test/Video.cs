// The start of a Dance Club game's video (tools/unity/videos/render.mjs --pre): the club's games page at rest, the finger on
// a game's card at 0.85 s, let go at 1.0 s (ClubGamesView hands the game over: OnPlay), 30 frames a second. The game's own
// frames are shown from pre.json's gameFrom on.
//   dotnet run -c Release --project tools/unity/club-page-test -- video <beat|machine|hockey> <dir>
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using SquishSquad.Games.Club;

static partial class Program
{
    static int Video(string game, string dir)
    {
        Directory.CreateDirectory(dir);
        double now = 0;
        ClubCard C(string g, string n, string where) => new ClubCard { Game = g, Name = n, Where = where, Open = true, Poster = SquishSquad.Games.Shared.PosterCard.Picture("club-" + g), PosterLock = SquishSquad.Games.Shared.PosterCard.Picture("club-" + g, true) };
        var cards = new List<ClubCard> { C("beat", "Drop the Beat", "DJ decks"), C("machine", "Dance Machine", "the dance-mat arcade"), C("hockey", "Air Hockey", "the air hockey table") };
        var v = new ClubGamesView(W, H, cards, () => now);
        string played = null; v.OnPlay = g => played = g;
        var (x, y) = v.TestCardMiddle(cards.FindIndex(c => c.Game == game));
        // (the posters as files, not data: URIs, so every frame shares one decoded picture)
        var files = new Dictionary<string, string>();
        string Files(string svg) => Regex.Replace(svg, "data:image/png;base64,([A-Za-z0-9+/=]+)", m =>
        {
            string k = m.Groups[1].Value.Length + "-" + m.Groups[1].Value.Substring(m.Groups[1].Value.Length / 2, 24).Replace('/', '_').Replace('+', '-');
            if (!files.TryGetValue(k, out var f)) { f = Path.GetFullPath(Path.Combine(dir, "poster-" + files.Count + ".png")); File.WriteAllBytes(f, Convert.FromBase64String(m.Groups[1].Value)); files[k] = f; }
            return "file://" + f;
        });
        string Finger(double t)
        {
            const double Down = 850, Tap = 1000;
            if (t < Down - 180 || t >= Tap + 160) return "";
            double o = t < Down ? (t - Down + 180) / 180 : t < Tap ? 1 : 1 - (t - Tap) / 160, r = t < Down ? 26 - 8 * o : t < Tap ? 18 : 18 + 14 * (1 - o);
            return $"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r)}\" fill=\"#ffffff\" fill-opacity=\"{F(0.55 * o)}\" stroke=\"#3a2a4a\" stroke-opacity=\"{F(0.55 * o)}\" stroke-width=\"2\"/>";
        }
        int f0 = 0; bool down = false;
        for (; f0 < 35; f0++)
        {
            double t = f0 * 1000.0 / 30; now = t;
            if (t >= 850 && !down) { down = true; v.Down(x, y); }
            if (f0 == 30) { v.Up(x, y); if (played != game) { Console.WriteLine("the card didn't open " + game + ": " + played); return 1; } }
            string svg = f0 < 30 ? Files(Compose(v.Pieces())) : $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(W)}\" height=\"{F(H)}\" viewBox=\"0 0 {F(W)} {F(H)}\"></svg>";
            File.WriteAllText(Path.Combine(dir, $"p{f0:00000}.svg"), svg.Substring(0, svg.Length - 6) + Finger(t) + "</svg>");
        }
        File.WriteAllText(Path.Combine(dir, "pre.json"), $"{{\"frames\":{f0},\"gameFrom\":30}}");
        Console.WriteLine($"{game}: {f0} frames, the game from 30");
        return 0;
    }
}
