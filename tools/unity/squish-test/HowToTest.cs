// dotnet run -c Release --project tools/unity/squish-test -- howto <out dir>
// Squish Time's HOW TO PLAY (SquishHowTo through Games/Shared/HowToOverlay, as SquishTime shows it) over the screen at
// the Galaxy A15's 796 x 367 dp, drawn with the reference rasteriser at its pixels: <out>/howto-hud.png (the HUD with
// its "?" orb), <out>/howto-3d-<page>.png and howto-2d-<page>.png (each page once it has come in, over the HUD).
// Checks: the orb clear of the rest of the HUD; it opens by itself only the first time; every page fits the screen
// (CardY >= 10, CardY + CardH <= H - 10) with all its pictures drawn; it takes the touches while up; a swipe turns
// the page; GOT IT! closes it and the overlay lets its card go.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using SquishSquad.Anim;
using SquishSquad.Backend;
using SquishSquad.Games.Shared;
using SquishSquad.Games.Squish;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

static class HowToTest
{
    const float W = 796, H = 367;
    static string X(string n) => File.ReadAllText(Program.Res("Squish/hud/" + n + ".xml"));
    static int _bad;
    static void Check(bool ok, string what) { Console.WriteLine($"  {(ok ? "ok  " : "FAIL")} {what}"); if (!ok) _bad++; }

    public static int Run(string dir)
    {
        dir = Path.GetFullPath(dir);
        Directory.CreateDirectory(dir);
        var opts = new JsonSerializerOptions { IncludeFields = true };
        UiFont.ReadJson = n => File.ReadAllText(Program.Res("Fonts/" + n + ".json"));
        UiFont.ParseJson = j => JsonSerializer.Deserialize<UiFontData>(j, opts);
        SquishHudArt.Xml = X;
        Card.LoadXml = n => File.ReadAllText(Program.Res("Cards/" + n + ".xml"));
        var L = new SquishLayout(W, H, (IDictionary<string, object>)Json.Parse(File.ReadAllText(Program.Res("Squish/hud.json"))));

        // ---- the HUD with its "?" ----
        string hud3 = Hud(L, false), hud2 = Hud(L, true);
        Render(hud3 + "</svg>", Path.Combine(dir, "howto-hud.png"));
        var help = L.Help;
        Console.WriteLine($"the ? orb: {help.X:0.#},{help.Y:0.#} {help.W:0.#} x {help.H:0.#} dp (the gear at {L.Gear.X:0.#})");
        bool Apart(HudBox a, HudBox b) => a.X + a.W <= b.X || b.X + b.W <= a.X || a.Y + a.H <= b.Y || b.Y + b.H <= a.Y;
        // (the gear's halo at its biggest: 1.28 x)
        var g = L.GearHalo; float gr = g.W * 1.28f;
        var halo = new HudBox(g.X + g.W / 2 - gr / 2, g.Y + g.H / 2 - gr / 2, gr, gr);
        Check(Apart(help, L.Gear) && Apart(help, halo), "clear of the gear and its pulsing halo");
        Check(Apart(help, L.Back) && Apart(help, new HudBox(L.Pill.X, L.Pill.Y, 160, L.Pill.H)), "clear of back and the coins' plaque (even at 160 dp)");
        Check(Apart(help, L.Stage) && Apart(help, L.AdColumn) && Apart(help, L.SettingsHint) && Apart(help, L.SettingsHand), "clear of the stage, the boosts, the settings hint");
        Check(Apart(help, L.CreatureFit(SquishFit.Default.Top, SquishFit.Default.Bottom)), "clear of the 2D creature's box");
        foreach (var (w, h) in new[] { (832f, 384f), (640f, 360f), (700f, 340f), (960f, 600f), (1000f, 400f) })
        {
            var l = new SquishLayout(w, h, (IDictionary<string, object>)Json.Parse(File.ReadAllText(Program.Res("Squish/hud.json"))));
            var c = l.CreatureFit(SquishFit.Default.Top, SquishFit.Default.Bottom);
            Check(Apart(l.AdColumn, l.Gear) && Apart(l.AdColumn, l.Timer) && l.Ads[0].Y + l.Ads[0].H <= l.Ads[1].Y && l.AdColumn.Y + l.AdColumn.H <= h && c.Y + c.H * SquishFit.Default.Top / 100 >= 0 && c.Y + c.H * SquishFit.Default.Bottom / 100 <= h,
                $"{w} x {h}: the boosts' column clear of the gear and the plaque, on the screen; the creature on its floor (to {l.AdColumn.X - (c.X + c.W):0} dp from the column)");
        }
        Check(help.X >= 0 && help.Y >= 0 && help.X + help.W <= W, "on the screen");

        foreach (bool twoD in new[] { false, true })
        {
            string tag = twoD ? "2d" : "3d";
            Console.WriteLine($"HOW TO PLAY, {tag}:");
            var seen = new HashSet<string>();
            HowToOverlay.WasSeen = seen.Contains;
            HowToOverlay.MarkSeen = k => seen.Add(k);
            var tk = new Ticker(0);
            Ticker.Default = tk;
            var pages = SquishHowTo.Pages(twoD);
            var o = new HowToOverlay("squish", W, H, () => pages);
            bool closed = false;
            o.OnClose = () => closed = true;
            var pieces = new List<ScreenPiece>();
            void Run(double ms) { double to = tk.Now + ms; while (tk.Now < to) { tk.Tick(Math.Min(tk.Now + 16, to)); pieces.Clear(); o.AddPieces(pieces); } }
            Check(o.FirstTime() && o.Open, "opens by itself the first time");
            var card = o.Card;
            var steps = card.Items.OfType<HowToSteps>().First();
            for (int k = 0; k < pages.Length; k++)
            {
                if (k > 0) steps.Turn(1, false);
                Run(900);
                var sb = new StringBuilder(twoD ? hud2 : hud3);
                int n = 0, tiles = 0;
                foreach (var l in card.Layers())
                {
                    if (l.Name.StartsWith("howto ") && l.Name != "howto dots" && l.Markup != null && l.Visible && l.Opacity > 0) tiles++;
                    Layer(sb, l, ref n);
                }
                var svg = sb.Append("</svg>").ToString();
                var png = Path.Combine(dir, $"howto-{tag}-{k + 1}.png");
                File.WriteAllText(Path.ChangeExtension(png, ".svg"), svg);
                Render(svg, png);
                bool fits = card.CardY >= 10 - 0.01 && card.CardY + card.CardH <= H - 10 + 0.01;
                Check(fits && tiles == pages[k].Length, $"page {k + 1}/{pages.Length}: card {card.CardW:0} x {card.CardH:0} at y {card.CardY:0.#} (bottom {card.CardY + card.CardH:0.#} of {H}), pictures {steps.PictureW:0.#} x {steps.PictureH:0.#}, {tiles} drawn");
                foreach (var st in pages[k]) if (st.Text.Length > 32) Check(false, $"\"{st.Text}\" is {st.Text.Length} chars");
            }
            // the touches: all of it while it's up (a press on the stage too), a swipe right turns back, GOT IT! closes it
            Check(o.Down(L.Stage.X + L.Stage.W / 2, L.Stage.Y + L.Stage.H / 2) && o.Up(L.Stage.X + L.Stage.W / 2, L.Stage.Y + L.Stage.H / 2), "takes a press on the stage while it's up");
            Run(400);
            if (pages.Length > 1)
            {
                int before = steps.Page;
                o.Down(W / 2 - 60, H / 2); o.Move(W / 2, H / 2); o.Up(W / 2 + 60, H / 2); Run(400);
                Check(steps.Page == before - 1, $"a swipe to the right turns back (page {before + 1} -> {steps.Page + 1})");
            }
            var got = card.Buttons.First(b => b.Look != null && b.Look.Label == "GOT IT!");
            var p = got.Face.Transform.Apply(new Vec2(got.W / 2, got.H / 2));
            Console.WriteLine($"  GOT IT! at {p.X:0},{p.Y:0} dp");
            o.Down((float)p.X, (float)p.Y); o.Up((float)p.X, (float)p.Y);
            Check(closed && !o.Open, "GOT IT! closes it");
            Run(400);
            Check(o.Card == null && pieces.Count == 0, "gone once closed (the card let go)");
            Check(!o.Down(100, 100), "the touches go back to the screen");
            Check(!o.FirstTime(), "doesn't open by itself again");
            o.Show(); Run(600);
            Check(o.Open && pieces.Count > 0, "the ? opens it again");
        }
        Console.WriteLine(_bad == 0 ? "howto: all ok" : $"howto: {_bad} failed");
        return _bad == 0 ? 0 : 1;
    }

    // the screen under it as SquishTime draws it once the hints are gone: the sky (or the playroom's stand-in), the HUD,
    // the "?" orb; left open (the caller closes the <svg>)
    internal static string Hud(SquishLayout L, bool twoD)
    {
        var sb = new StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{W}\" height=\"{H}\" viewBox=\"0 0 {W} {H}\">");
        sb.Append(SquishHudArt.Nest(twoD ? "<svg xmlns=\"http://www.w3.org/2000/svg\"><rect width=\"796\" height=\"367\" fill=\"#e9c79b\"/></svg>" : SquishSky.Svg(W, H), 0, 0));
        PlayShot.Hud(sb, L, twoD, 1252);
        sb.Append(SquishHudArt.Nest(SquishHowTo.Orb(L.Help.W, L.Help.H), L.Help.X, L.Help.Y));
        return sb.ToString();
    }

    // ---- every card layer as Unity shows it (as tools/unity/howto-test) ----------------------------------------------------
    internal static void Layer(StringBuilder sb, CardLayer l, ref int n)
    {
        if (!l.Visible || l.Opacity <= 0 || l.Markup == null) return;
        var p = "c" + n++ + "-";
        sb.Append($"<defs><clipPath id=\"{p}room\"><rect x=\"{UiSvg.F(-l.Margin)}\" y=\"{UiSvg.F(-l.Margin)}\" width=\"{UiSvg.F(l.W + 2 * l.Margin)}\" height=\"{UiSvg.F(l.H + 2 * l.Margin)}\"/></clipPath></defs>");
        sb.Append($"<g transform=\"{M(l.Transform)}\"{(l.Opacity < 1 ? $" opacity=\"{R(Math.Max(0, l.Opacity))}\"" : "")}><g clip-path=\"url(#{p}room)\">{Nest(l.Markup, p)}</g></g>");
    }

    /// <summary>A ScreenPiece as Unity shows it (SquishLeave's), its pictures from Resources.</summary>
    internal static void Piece(StringBuilder sb, SquishSquad.Ui.Screens.ScreenPiece q, ref int n)
    {
        var p = "p" + n++ + "-";
        string body = q.Solid != null ? $"<rect width=\"{UiSvg.F(q.W)}\" height=\"{UiSvg.F(q.H)}\" fill=\"{q.Solid}\"/>" : Nest(q.Svg, p);
        if (q.Svg != null)
        {
            // (its viewBox stretched to the piece's box, as Unity shows it: the park's cards are drawn in their own units)
            var w = System.Text.RegularExpressions.Regex.Match(q.Svg.Substring(0, q.Svg.IndexOf('>')), " viewBox=\"0 0 ([0-9.]+) "); double k = w.Success ? q.W / double.Parse(w.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture) : 1;
            if (Math.Abs(k - 1) > 1e-4) body = $"<g transform=\"scale({R(k)})\">{body}</g>";
        }
        sb.Append($"<g transform=\"{M(q.Transform)}\" opacity=\"{R(Math.Max(0, q.Opacity))}\">{body}</g>");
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
        var f = Program.Res(href + ".png");
        if (!File.Exists(f)) { Console.WriteLine("  missing picture: " + href); return Images[href] = (0, 0, null); }
        var (w, h, rgba) = Png.Read(f);
        var px = new float[w * h * 4];
        for (int i = 0; i < px.Length; i++) px[i] = rgba[i] / 255f;
        return Images[href] = (w, h, px);
    }

    /// <summary>Draws `svg` (W x H dp) at the A15's pixels (2.94 a dp) into `outPng`.</summary>
    internal static void Render(string svg, string outPng)
    {
        double k = 1080.0 / 367;
        int pw = (int)Math.Round(W * k), ph = (int)Math.Round(H * k);
        ReferenceRaster.LoadImage = Load;
        var scene = SvgScene.Compile(SvgMarkup.Parse(svg), pw, ph, Affine.Identity, href => { var i = Load(href); return i.Item3 == null ? ((int, int)?)null : (i.Item1, i.Item2); });
        Png.Write(outPng, pw, ph, ReferenceRaster.Resolve(ReferenceRaster.Render(scene, pw, ph, 2), 2, pw, ph));
    }
}
