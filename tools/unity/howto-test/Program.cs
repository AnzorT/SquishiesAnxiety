// dotnet run -c Release --project tools/unity/howto-test -- <out dir> [game ...] [--screen W H] [--at MS]
// Draws each game's HOW TO PLAY (Ui/Cards/HowToCard on the game's *HowTo.cs pictures) from the Unity code, every page
// as it stands once it has come in (or `--at` ms after it was turned), over a plain page the size of the Galaxy A15's
// screen in dp (796 x 367; `--screen` for another), with the reference rasteriser: <out>/<game>-<page>.png at the
// phone's pixels (2.94 px a dp). Also checks that every page fits the screen and its pictures were drawn.
// `twists` in place of the games: every new difficulty's card (Ui/Cards/TwistShotCard) instead, <out>/twist-<game>-<key>.png.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using SquishSquad.Anim;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Vector;

static class Program
{
    static string Root => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../../"));
    public static string Res(string p) => Path.Combine(Root, "unity/Assets/Resources", p);

    static readonly string[] Games = { "hop", "stack", "sort", "squishdoku", "bath", "feed", "machine", "squish" };

    static HowToStep[][] PagesOf(string game) => game switch
    {
        "hop" => SquishSquad.Games.Hop.HopHowTo.Pages(),
        "stack" => SquishSquad.Games.Stack.StackHowTo.Pages(),
        "sort" => SquishSquad.Games.Sort.SortHowTo.Pages(),
        "squishdoku" => SquishSquad.Games.Squishdoku.SdHowTo.Pages(),
        // the house's games (2026-12-16; each also has its own check: bath-test, feed-test, club-machine-test, squish-test
        // howto, over the game's screen)
        "bath" => SquishSquad.Games.Bath.BathHowTo.Pages(),
        "feed" => SquishSquad.Games.Feed.FeedHowTo.Pages(),
        "machine" => SquishSquad.Games.Club.Machine.MachineHowTo.Pages(),
        "squish" => SquishSquad.Games.Squish.SquishHowTo.Pages(),
        _ => throw new ArgumentException("no HOW TO PLAY for " + game),
    };

    static int Main(string[] args)
    {
        var opts = new JsonSerializerOptions { IncludeFields = true };
        UiFont.ReadJson = n => File.ReadAllText(Res("Fonts/" + n + ".json"));
        UiFont.ParseJson = j => JsonSerializer.Deserialize<UiFontData>(j, opts);
        Card.LoadXml = n => File.ReadAllText(Res("Cards/" + n + ".xml"));
        SquishSquad.Games.Sort.SortHowTo.LoadProps = () =>
            JsonDocument.Parse(File.ReadAllText(Res("Sort/props.json"))).RootElement.GetProperty("fridge").EnumerateArray().Select(e => e.GetString()).ToList();
        // (Feed Squad's foods: their drawings, as Roster.ReadText reads them)
        SquishSquad.Games.Feed.FeedHowTo.ReadText = p => new[] { ".json", ".xml", ".txt", "" }.Select(e => Res(p + e)).Where(File.Exists).Select(File.ReadAllText).FirstOrDefault();
        var dir = Path.GetFullPath(args[0]);
        Directory.CreateDirectory(dir);
        float W = 796, H = 367;
        double at = 900;
        var games = new List<string>();
        for (int i = 1; i < args.Length; i++)
        {
            if (args[i] == "--screen") { W = float.Parse(args[++i]); H = float.Parse(args[++i]); }
            else if (args[i] == "--at") at = double.Parse(args[++i]);
            else games.Add(args[i]);
        }
        if (games.Count == 0) games.AddRange(Games);
        if (games.Contains("twists")) return Twists(dir, W, H);
        int bad = 0;
        foreach (var game in games)
        {
            HowToStep[][] pages;
            try { pages = PagesOf(game); } catch (ArgumentException e) { Console.WriteLine(e.Message); continue; }
            var tk = new Ticker(0);
            Ticker.Default = tk;
            var card = HowToCard.Build(W, H, pages, () => { });
            var steps = card.Items.OfType<HowToSteps>().First();
            card.Show();
            void Run(double ms) { double to = tk.Now + ms; while (tk.Now < to) { tk.Tick(Math.Min(tk.Now + 16, to)); card.Update(); } }
            for (int k = 0; k < pages.Length; k++)
            {
                if (k > 0) steps.Turn(1, false);
                Run(at);
                var sb = new StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{W}\" height=\"{H}\" viewBox=\"0 0 {W} {H}\">");
                // the page behind: the games' wood
                sb.Append($"<rect width=\"{W}\" height=\"{H}\" fill=\"#c98d55\"/>");
                int n = 0, tiles = 0;
                foreach (var l in card.Layers())
                {
                    if (l.Name.StartsWith("howto ") && l.Name != "howto dots" && l.Markup != null) tiles++;
                    Layer(sb, l, ref n);
                }
                var svg = sb.Append("</svg>").ToString();
                var png = Path.Combine(dir, $"{game}-{k + 1}.png");
                File.WriteAllText(Path.ChangeExtension(png, ".svg"), svg);
                Render(svg, png, W, H);
                bool fits = card.CardY >= 10 - 0.01 && card.CardY + card.CardH <= H - 10 + 0.01;
                Console.WriteLine($"{game} page {k + 1}/{pages.Length}: card {card.CardW:0} x {card.CardH:0} at {card.CardY:0.#}, pictures {steps.PictureW:0.#} x {steps.PictureH:0.#}, {tiles} drawn{(fits ? "" : "  ** DOESN'T FIT **")}");
                if (!fits || tiles != pages[k].Length) bad++;
            }
            if (!Touch(game, pages, W, H)) bad++;
        }
        return bad == 0 ? 0 : 1;
    }

    // ---- every new difficulty's card (Ui/Cards/TwistShotCard): Squishdoku's bigger boards, Stack's goal card and 4th
    // stump, Sort's twists, Hop's; each must fit the screen, show its screenshot, and GOT IT! close it and let it go --------
    static int Twists(string dir, float W, float H)
    {
        var cards = new List<(string name, Func<Action, Card> make)>();
        foreach (var (lv, key) in SquishSquad.Games.Squishdoku.Levels.SIZE_NEWS)
        {
            var (t, l) = SquishSquad.Games.Squishdoku.Levels.NewsText(key);
            cards.Add(("squishdoku-" + key, a => TwistShotCard.Build(W, H, TwistShotCard.NewAt(lv), t, "Squishdoku/twists/" + key, l, a)));
        }
        foreach (var key in SquishSquad.Games.Stack.Levels.NEWS_KEYS)
        {
            var (t, l) = SquishSquad.Games.Stack.Levels.NewsText(key);
            cards.Add(("stack-" + key, a => TwistShotCard.Build(W, H, TwistShotCard.NewAt(key == "picture" ? 11 : 22), t, "Stack/twists/" + key, l, a)));
        }
        foreach (var kv in SquishSquad.Games.Sort.SortRules.TWISTS)
        {
            var (t, _, l) = kv.Value; string key = kv.Key;
            cards.Add(("sort-" + key, a => TwistShotCard.Build(W, H, TwistShotCard.NewAt(SquishSquad.Games.Sort.Levels.FirstWith(key)), t, "Sort/twists/" + key, l, a)));
        }
        foreach (var tw in SquishSquad.Games.Hop.Levels.TWIST_LIST)
            cards.Add(("hop-" + tw.Key, a => SquishSquad.Games.Hop.HopHowTo.TwistCard(W, H, tw, "Living Room", a)));
        int bad = 0;
        foreach (var (name, make) in cards)
        {
            var tk = new Ticker(0);
            Ticker.Default = tk;
            bool closed = false; string forgot = null; var forgotAll = new HashSet<string>();
            TwistShotCard.Forget = h => { forgot = h; forgotAll.Add(h); };
            var card = make(() => closed = true);
            card.Show();
            void Run(double ms) { double to = tk.Now + ms; while (tk.Now < to) { tk.Tick(Math.Min(tk.Now + 16, to)); card.Update(); } }
            Run(900);
            var sb = new StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{W}\" height=\"{H}\" viewBox=\"0 0 {W} {H}\"><rect width=\"{W}\" height=\"{H}\" fill=\"#c98d55\"/>");
            int n = 0;
            string shot = null;
            bool drawn = false;   // (a drawing in the tile instead: Hop's bubbles and piles)
            foreach (var l in card.Layers())
            {
                if (l.Name == "twist shot" && l.Markup != null)
                {
                    // (a drawing's own pictures, the squishies' cut-outs, aren't the screenshot)
                    drawn = l.Markup.Contains("\"tp-");
                    int i = drawn ? -1 : l.Markup.IndexOf("href=\"");
                    if (i >= 0) shot = l.Markup.Substring(i + 6, l.Markup.IndexOf('"', i + 6) - i - 6);
                }
                Layer(sb, l, ref n);
            }
            var svg = sb.Append("</svg>").ToString();
            Render(svg, Path.Combine(dir, $"twist-{name}.png"), W, H);
            bool fits = card.CardY >= 10 - 0.01 && card.CardY + card.CardH <= H - 10 + 0.01;
            bool has = shot != null ? File.Exists(Res(shot + ".png")) : drawn;
            var got = card.Buttons.First(b => b.Look != null && b.Look.Label == "GOT IT!");
            var p = got.Face.Transform.Apply(new Vec2(got.W / 2, got.H / 2));
            card.Down((float)p.X, (float)p.Y); card.Up((float)p.X, (float)p.Y); Run(400);
            // (a drawing lets go of the poses it drew: HowToArt.ForgetPoses)
            var posesIn = new HashSet<string>();
            foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(svg, "href=\"(HowTo/poses/[^\"]+)\"")) posesIn.Add(m.Groups[1].Value);
            bool letGo = shot != null ? forgot == shot : posesIn.All(forgotAll.Contains);
            bool ok = fits && has && closed && letGo;
            Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {name}: card {card.CardW:0} x {card.CardH:0} at {card.CardY:0.#}{(fits ? "" : " ** DOESN'T FIT **")}, {(shot != null ? "shot " + shot : "drawing")}{(has ? "" : " ** MISSING **")}, GOT IT! {(closed ? "closes" : "** doesn't close **")}{(letGo ? ", lets it go" : " ** keeps it **")}{(posesIn.Count > 0 ? $" ({posesIn.Count} poses)" : "")}");
            if (!ok) { bad++; foreach (var it in card.Items) Console.WriteLine($"     {it.GetType().Name}: {it.MarginTop} + {it.H} + {it.MarginBottom}, w {it.W}"); }
        }
        return bad == 0 ? 0 : 1;
    }

    // ---- the arrows, a swipe and GOT IT! as a finger would use them -----------------------------------------------------
    static bool Touch(string game, HowToStep[][] pages, float W, float H)
    {
        var tk = new Ticker(0);
        Ticker.Default = tk;
        bool closed = false;
        var card = HowToCard.Build(W, H, pages, () => closed = true);
        var steps = card.Items.OfType<HowToSteps>().First();
        card.Show();
        void Run(double ms) { double to = tk.Now + ms; while (tk.Now < to) { tk.Tick(Math.Min(tk.Now + 16, to)); card.Update(); card.Layers(); } }
        void Tap(CardButton b) { var p = b.Face.Transform.Apply(new Vec2(b.W / 2, b.H / 2)); card.Down((float)p.X, (float)p.Y); card.Up((float)p.X, (float)p.Y); Run(400); }
        void Swipe(float dx) { card.Down(W / 2 + 0.5f * -dx, H / 2); card.Up(W / 2 + 0.5f * dx, H / 2); Run(400); }
        bool ok = true;
        void Check(bool c, string what) { Console.WriteLine($"  {(c ? "ok  " : "FAIL")} {game}: {what}"); ok &= c; }
        Run(900);
        var arrows = steps.Buttons.ToList();
        int n = pages.Length;
        // where a finger goes on the phone (its px: 2.94 a dp), for tools/unity/perf tours
        string Px(CardButton b) { var p = b.Face.Transform.Apply(new Vec2(b.W / 2, b.H / 2)); return $"{Math.Round(p.X * 1080 / 367)},{Math.Round(p.Y * 1080 / 367)}"; }
        var gotIt = card.Buttons.First(b => b.Look != null && b.Look.Label == "GOT IT!");
        Console.WriteLine($"  {game}: at {W} x {H} dp the phone's px: {(n > 1 ? $"‹ {Px(arrows[0])}  › {Px(arrows[1])}  " : "")}GOT IT! {Px(gotIt)}");
        if (n > 1)
        {
            Tap(arrows[0]);
            Check(steps.Page == 0, "‹ on the first page does nothing");
            Tap(arrows[1]);
            Check(steps.Page == 1, "› turns to page 2");
            Swipe(-120);
            Check(steps.Page == Math.Min(2, n - 1), "a swipe to the left turns on (or stays on the last page)");
            Swipe(120);
            Check(steps.Page == Math.Min(2, n - 1) - 1, "a swipe to the right turns back");
            Tap(arrows[0]);
            Check(steps.Page == Math.Max(0, Math.Min(2, n - 1) - 2), "‹ turns back");
        }
        var got = card.Buttons.First(b => b.Look != null && b.Look.Label == "GOT IT!");
        Tap(got);
        Check(closed, "GOT IT! closes it");
        return ok;
    }

    // ---- the screen as one SVG, every card layer as Unity shows it ------------------------------------------------------
    static void Layer(StringBuilder sb, CardLayer l, ref int n)
    {
        if (!l.Visible || l.Opacity <= 0 || l.Markup == null) return;
        var p = "c" + n++ + "-";
        sb.Append($"<defs><clipPath id=\"{p}room\"><rect x=\"{UiSvg.F(-l.Margin)}\" y=\"{UiSvg.F(-l.Margin)}\" width=\"{UiSvg.F(l.W + 2 * l.Margin)}\" height=\"{UiSvg.F(l.H + 2 * l.Margin)}\"/></clipPath></defs>");
        sb.Append($"<g transform=\"{M(l.Transform)}\"{(l.Opacity < 1 ? $" opacity=\"{R(Math.Max(0, l.Opacity))}\"" : "")}><g clip-path=\"url(#{p}room)\">{Nest(l.Markup, p)}</g></g>");
    }

    static string M(Affine m) => $"matrix({R(m.A)} {R(m.B)} {R(m.C)} {R(m.D)} {R(m.E)} {R(m.F)})";
    static string R(double v) => v.ToString("R", System.Globalization.CultureInfo.InvariantCulture);

    static string Nest(string svg, string p)
    {
        int a = svg.IndexOf('>') + 1;
        var inner = svg.Substring(a, svg.LastIndexOf("</svg>") - a);
        return inner.Replace("id=\"", "id=\"" + p).Replace("href=\"#", "href=\"#" + p).Replace("url(#", "url(#" + p);
    }

    static readonly Dictionary<string, (int, int, float[])> Images = new Dictionary<string, (int, int, float[])>();
    static (int, int, float[]) Load(string href)
    {
        if (Images.TryGetValue(href, out var c)) return c;
        var f = href.StartsWith("/") ? href + ".png" : Res(href + ".png");
        if (!File.Exists(f)) { Console.WriteLine("  missing picture: " + href); return Images[href] = (0, 0, null); }
        var (w, h, rgba) = Png.Read(f);
        var px = new float[w * h * 4];
        for (int i = 0; i < px.Length; i++) px[i] = rgba[i] / 255f;
        return Images[href] = (w, h, px);
    }

    /// <summary>Draws `svg` (W x H dp) at the A15's pixels (2.94 a dp) into `outPng`.</summary>
    static void Render(string svg, string outPng, float W, float H)
    {
        double k = 1080.0 / 367;
        int pw = (int)Math.Round(W * k), ph = (int)Math.Round(H * k);
        ReferenceRaster.LoadImage = Load;
        var scene = SvgScene.Compile(SvgMarkup.Parse(svg), pw, ph, Affine.Identity, href => { var i = Load(href); return i.Item3 == null ? ((int, int)?)null : (i.Item1, i.Item2); });
        Png.Write(outPng, pw, ph, ReferenceRaster.Resolve(ReferenceRaster.Render(scene, pw, ph, 2), 2, pw, ph));
    }
}
