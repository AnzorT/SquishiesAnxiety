// The Dance Club's games page off Unity (Games/Club/ClubGamesView, 2026-12-11): the page in its states drawn from the
// Unity code, each one SVG for Chrome to draw (bath-test's shots.mjs). The cards are poster cards (Games/Shared/PosterCard:
// Resources/Posters/club-<game>(-lock).png.bytes, put in the SVG as data: PNGs).
//   DOTNET_ROLL_FORWARD=Major dotnet run -c Release --project tools/unity/club-page-test -- <dir>
//   node tools/unity/bath-test/shots.mjs <dir> 2 <playwright's node_modules>
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using SquishSquad.Games.Club;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;

static partial class Program
{
    static readonly string Repo = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../.."));
    static string Res => Path.Combine(Repo, "unity/Assets/Resources");
    const float W = 832, H = 384;

    static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture; CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        var opts = new System.Text.Json.JsonSerializerOptions { IncludeFields = true };
        UiFont.ReadJson = n => File.ReadAllText(Path.Combine(Res, "Fonts", n + ".json"));
        UiFont.ParseJson = j => System.Text.Json.JsonSerializer.Deserialize<UiFontData>(j, opts);
        if (args.Length > 2 && args[0] == "video") return Video(args[1], args[2]);
        string dir = args.Length > 0 ? args[0] : Path.Combine(Repo, "webgame/test/out/club-page");
        Directory.CreateDirectory(dir);
        int bad = 0;
        void Shot(string name, List<ClubCard> cards, Action<ClubGamesView> act = null)
        {
            double now = 1000;
            var v = new ClubGamesView(W, H, cards, () => now);
            string played = null; bool back = false; v.OnPlay = g => played = g; v.OnBack = () => back = true;
            act?.Invoke(v);
            now += 400;
            File.WriteAllText(Path.Combine(dir, name + ".svg"), Compose(v.Pieces()));
            // taps: a card's middle plays an open game, a locked one doesn't; the orb goes back
            float cy = H * 0.5f;
            for (int i = 0; i < cards.Count; i++)
            {
                played = null; float cx; (cx, cy) = v.TestCardMiddle(i);
                v.Down(cx, cy); v.Up(cx, cy);
                bool ok = cards[i].Open ? played == cards[i].Game : played == null;
                if (!ok) { bad++; Console.WriteLine("  BAD " + name + ": tap on " + cards[i].Game + " -> " + played); }
            }
            v.Down(20, 20); v.Up(20, 20);
            if (!back) { bad++; Console.WriteLine("  BAD " + name + ": the orb didn't go back"); }
            Console.WriteLine("  ok  " + name);
        }
        List<ClubCard> Cards(bool b, bool m, bool h, string nw = null)
        {
            ClubCard C(string g, string dirName, string n, string where, string need, bool open) => new ClubCard { Game = g, Name = n, Where = where, Need = need, Open = open, New = nw == g, Poster = SquishSquad.Games.Shared.PosterCard.Picture("club-" + g), PosterLock = SquishSquad.Games.Shared.PosterCard.Picture("club-" + g, true) };
            return new List<ClubCard>
            {
                C("beat", "Beat", "Drop the Beat", "DJ decks", "Buy DJ decks (160 coins)", b),
                C("machine", "Machine", "Dance Machine", "the dance-mat arcade", "Buy the Dance-Mat Arcade at level 15", m),
                C("hockey", "Hockey", "Air Hockey", "the air hockey table", "Buy the Air Hockey Table at level 21", h),
            };
        }
        Shot("1-new-club", Cards(false, false, false));
        Shot("2-beat-new", Cards(true, false, false, "beat"));
        // (2027-01-01) two games whose level isn't reached: dark, boarded up (Screens/Common/Unlocks)
        SquishSquad.Screens.Unlocks.Level = () => 30;
        Shot("2b-level-locked", Cards(false, false, true));
        SquishSquad.Screens.Unlocks.Level = () => 50;
        Shot("3-all-open", Cards(true, true, true));
        Shot("4-two-shown", new List<ClubCard>(Cards(true, false, true)).GetRange(0, 2), v => v.TestToast("Buy the Dance-Mat Arcade at level 15"));
        // the banner ad's room (2026-12-16): the cards above it, and the page asks for the ad (the ad drawn as a grey box)
        SquishSquad.Ui.AdHook.BannerAllowed = () => true; _adBox = true; SquishSquad.Ui.AdHook.BannerAsked = false;
        Shot("5-banner", Cards(true, true, true));
        if (!SquishSquad.Ui.AdHook.BannerAsked) { bad++; Console.WriteLine("  BAD 5-banner: the page didn't ask for the banner"); }
        SquishSquad.Ui.AdHook.BannerAllowed = () => false; _adBox = false;
        Console.WriteLine(bad == 0 ? "club-page: all ok" : "club-page: " + bad + " failed");
        return bad;
    }

    static string F(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
    static string PicFile(string res)
    {
        var bytes = Path.Combine(Res, res + ".bytes");   // (a poster card: a PNG kept as a TextAsset)
        if (File.Exists(bytes)) return "data:image/png;base64," + Convert.ToBase64String(File.ReadAllBytes(bytes));
        foreach (var ext in new[] { ".png", ".jpg", "" })
        {
            var f = Path.Combine(Res, res + ext);
            if (File.Exists(f) && !f.EndsWith(".jpg.jpg")) return new Uri(f).AbsoluteUri;
        }
        Console.WriteLine("  (no picture " + res + ")");
        return null;
    }
    static int _n;
    static bool _adBox;
    static string Compose(List<ScreenPiece> pieces)
    {
        var sb = new StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(W)}\" height=\"{F(H)}\" viewBox=\"0 0 {F(W)} {F(H)}\" style=\"background:#5a341c\">");
        foreach (var p in pieces)
        {
            if (p.Opacity <= 0) continue;
            var m = p.Transform;
            string svg = p.Picture != null
                ? $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(p.W)}\" height=\"{F(p.H)}\"><image href=\"{PicFile(p.Picture)}\" x=\"0\" y=\"0\" width=\"{F(p.W)}\" height=\"{F(p.H)}\" preserveAspectRatio=\"none\"/></svg>"
                : p.Svg;
            if (string.IsNullOrEmpty(svg)) continue;
            int a = svg.IndexOf('>') + 1, b = svg.LastIndexOf("</svg>", StringComparison.Ordinal);
            var pre = "q" + (_n++) + "-";
            var body = svg.Substring(a, b - a).Replace("id=\"", "id=\"" + pre).Replace("href=\"#", "href=\"#" + pre).Replace("url(#", "url(#" + pre);
            sb.Append($"<g transform=\"matrix({F(m.A)} {F(m.B)} {F(m.C)} {F(m.D)} {F(m.E)} {F(m.F)})\"");
            if (p.Opacity < 1) sb.Append($" opacity=\"{F(p.Opacity)}\"");
            sb.Append('>').Append(body).Append("</g>");
        }
        if (_adBox) sb.Append($"<rect x=\"{F((W - 320) / 2)}\" y=\"{F(H - 50)}\" width=\"320\" height=\"50\" fill=\"#eeeeee\" stroke=\"#999\"/><text x=\"{F(W / 2)}\" y=\"{F(H - 20)}\" text-anchor=\"middle\" font-family=\"sans-serif\" font-size=\"14\" fill=\"#666\">banner ad 320 x 50</text>");
        return sb.Append("</svg>").ToString();
    }
}
