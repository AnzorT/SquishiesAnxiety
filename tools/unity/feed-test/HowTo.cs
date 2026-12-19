// feed-test howto <dir>: HOW TO PLAY (Games/Feed/FeedHowTo on Games/Shared/HowToOverlay) as FeedFlowView shows it, at the
// Galaxy A15's 796 x 367 dp: WHO'S HUNGRY? and the game with their "?" orb, and HOW TO PLAY open over each, every page,
// drawn with the reference rasteriser at the phone's pixels (2.94 a dp) into <dir>/*.png. Checks the card fits (10 dp
// from the top and the bottom), its pictures are drawn, the "?" sits clear of everything, it opens by itself the first
// time the game opens (not under the tutorial, not twice), the "?" opens it, GOT IT! and the back close it, and that it
// takes the touches while it's up.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SquishSquad.Anim;
using SquishSquad.Games.Feed;
using SquishSquad.Games.Shared;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

static partial class Program
{
    static void HowTo(string dir)
    {
        Directory.CreateDirectory(dir);
        const float W = 796, H = 367;
        FeedHowTo.ReadText = ReadText;
        var seen = new HashSet<string>();
        HowToOverlay.WasSeen = k => seen.Contains(k);
        HowToOverlay.MarkSeen = k => seen.Add(k);
        var tk = new Ticker(0); Ticker.Default = tk;
        double now = 0;
        var squad = new[] { "mittens", "peachy", "bao", "mallow", "pip", "choco" };
        var hunger = new Dictionary<string, double>();
        for (int i = 0; i < squad.Length; i++) hunger[squad[i]] = (i * 37 + 12) % 100;
        var rig = new Fake();
        var game = new FeedView(W, H, squad, squad[0], null, ReadText, () => now)
        {
            Rig = rig, CountOf = f => f == "banana" ? 0 : 4, OpenOf = f => f != "sushi", StockVersion = () => 0,
            MeterLoad = k => hunger[k], MeterSave = (k, v) => hunger[k] = v,
        };
        bool tutorial = false;
        var flow = new FeedFlowView(W, H, squad, game, () => now) { Hunger = k => hunger[k], NameOf = k => char.ToUpperInvariant(k[0]) + k.Substring(1), NoHowTo = () => tutorial };
        var ov = flow.HowTo;
        List<ScreenPiece> pieces = null;
        void Run(double ms) { double to = now + ms; while (now < to) { now = Math.Min(now + 16, to); tk.Tick(now); pieces = flow.Pieces(); } }
        void Tap(float x, float y) { flow.Down(x, y); flow.Up(x, y); Run(16); }
        void TapPiece(ScreenPiece p) { var c = p.Transform.Apply(new Vec2(p.W / 2, p.H / 2)); Tap((float)c.X, (float)c.Y); }
        (double x0, double y0, double x1, double y1) Box(ScreenPiece p)
        {
            var a = p.Transform.Apply(new Vec2(0, 0)); var b = p.Transform.Apply(new Vec2(p.W, p.H));
            return (Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Max(a.X, b.X), Math.Max(a.Y, b.Y));
        }
        bool Overlap((double x0, double y0, double x1, double y1) a, (double x0, double y0, double x1, double y1) b) => a.x0 < b.x1 && b.x0 < a.x1 && a.y0 < b.y1 && b.y0 < a.y1;
        ScreenPiece Help() => pieces.FirstOrDefault(p => p.Id == "fdf help");
        bool CardUp() => pieces.Any(p => p.Id.StartsWith("howto feed", StringComparison.Ordinal));
        // the stand-in creature in the game's slot (its cut-out, feet at the box's 93)
        float ar = HowToArt.ArOf("mittens");
        string creature = $"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 100 100\"><image href=\"Stack/art/mittens\" x=\"15\" y=\"{F(93 - 70 * ar)}\" width=\"70\" height=\"{F(70 * ar)}\" preserveAspectRatio=\"none\"/></svg>";
        string kitchen = new Uri(Path.Combine(Res, "Feed/kitchen.png")).AbsoluteUri;
        void Shot(string name)
        {
            var png = Path.Combine(dir, name + ".png");
            RenderPng(Compose(pieces, W, H, flow.Now == FeedFlowView.Page.Play ? creature : null, kitchen, null, null), png, W, H);
            Console.WriteLine("  " + png);
        }
        // the card where it stands: fits, its pages' pictures drawn; each page shot
        void Pages(string name)
        {
            var card = ov.Card; var steps = card.Items.OfType<HowToSteps>().First();
            for (int k = 0; k < steps.Pages; k++)
            {
                if (k > 0) { steps.Turn(1, false); }
                Run(900);
                int drawn = card.Layers().Count(l => l.Name.StartsWith("howto ", StringComparison.Ordinal) && l.Name != "howto dots" && l.Markup != null && l.Visible && l.Opacity > 0);
                bool fits = card.CardY >= 10 - 0.01 && card.CardY + card.CardH <= H - 10 + 0.01;
                Console.WriteLine($"{name} page {k + 1}/{steps.Pages}: card {card.CardW:0} x {card.CardH:0} at {card.CardY:0.#} (bottom {card.CardY + card.CardH:0.#} of {H}), pictures {steps.PictureW:0.#} x {steps.PictureH:0.#}, {drawn} drawn");
                Ok(fits, $"{name} page {k + 1}: the card fits ({card.CardY:0.#} .. {card.CardY + card.CardH:0.#})");
                int want = FeedHowTo.Pages()[k].Length;   // (three a page; the last, the Catalog's page, one)
                Ok(drawn == want, $"{name} page {k + 1}: its {want} picture{(want == 1 ? "" : "s")} drawn ({drawn})");
                Shot($"{name}-{k + 1}");
            }
        }
        void GotIt()
        {
            var got = ov.Card.Buttons.First(b => b.Look != null && b.Look.Label == "GOT IT!");
            var c = got.Face.Transform.Apply(new Vec2(got.W / 2, got.H / 2));
            Tap((float)c.X, (float)c.Y); Run(600);
        }

        // ---- WHO'S HUNGRY?: the "?" at the top right, clear of the title and the cards ----
        flow.Open(FeedFlowView.Page.Games); Run(16);
        Ok(Help() == null, "KITCHEN GAMES has no \"?\"");
        flow.Open(FeedFlowView.Page.Pick); Run(100);
        var help = Help();
        Ok(help != null, "WHO'S HUNGRY? shows the \"?\"");
        if (help != null)
        {
            var hb = Box(help);
            Console.WriteLine($"pick: ? at {hb.x0:0.#},{hb.y0:0.#} .. {hb.x1:0.#},{hb.y1:0.#}");
            Ok(hb.x0 >= 0 && hb.x1 <= W && hb.y0 >= 0, "the \"?\" is on the screen");
            foreach (var p in pieces.Where(p => p.Id.StartsWith("fdf tile", StringComparison.Ordinal) || p.Id.StartsWith("fdf pick", StringComparison.Ordinal) || p.Id == "fdf back"))
                Ok(!Overlap(hb, Box(p)), "the \"?\" clear of " + p.Id);
        }
        Ok(!ov.Open, "WHO'S HUNGRY? doesn't open HOW TO PLAY by itself");
        Shot("pick");
        TapPiece(help);
        Ok(ov.Open, "the \"?\" opens HOW TO PLAY");
        Pages("pick-howto");
        // its touches: a swipe on the card doesn't drag the cards behind
        GotIt();
        Ok(!ov.Open && !CardUp(), "GOT IT! closes it (and its pieces go)");
        Ok(flow.Now == FeedFlowView.Page.Pick, "still on WHO'S HUNGRY?");
        TapPiece(Help()); Run(500);
        flow.Back(); Run(600);
        Ok(!ov.Open && flow.Now == FeedFlowView.Page.Pick, "the back closes it, the page stays");

        // ---- the game: by itself the first time (not under the tutorial), the "?" in the top right ----
        seen.Clear();
        tutorial = true;
        var tile = pieces.First(p => p.Id == "fdf tile mittens");
        TapPiece(tile); Run(100);
        Ok(flow.Now == FeedFlowView.Page.Play && !ov.Open, "under the tutorial the game opens without it");
        flow.Back(); Run(100);
        tutorial = false;
        TapPiece(pieces.First(p => p.Id == "fdf tile mittens")); Run(100);
        Ok(flow.Now == FeedFlowView.Page.Play && ov.Open, "the game's first time opens HOW TO PLAY by itself");
        Ok(seen.Contains("feed"), "and it's marked seen");
        // the touches are the card's: a plate under it isn't picked up
        var (ax, ay) = game.SlotAt(0);
        flow.Down((float)ax, (float)ay); Ok(game.Held < 0, "a touch while it's up doesn't pick up a food"); flow.Up((float)ax, (float)ay);
        Pages("game-howto");
        GotIt();
        Ok(!ov.Open && !CardUp(), "GOT IT! closes it in the game");
        help = Help();
        Ok(help != null, "the game shows the \"?\"");
        if (help != null)
        {
            var hb = Box(help);
            Console.WriteLine($"game: ? at {hb.x0:0.#},{hb.y0:0.#} .. {hb.x1:0.#},{hb.y1:0.#}");
            Ok(hb.x0 >= 0 && hb.x1 <= W && hb.y0 >= 0, "the game's \"?\" is on the screen");
            foreach (var p in pieces.Where(p => p.Id.StartsWith("feed plate", StringComparison.Ordinal) || p.Id.StartsWith("feed count", StringComparison.Ordinal) || p.Id == "feed meter" || p.Id == "feed back" || p.Id == "feed hint"))
                Ok(!Overlap(hb, Box(p)), "the game's \"?\" clear of " + p.Id);
        }
        Shot("game");
        flow.Back(); Run(100);
        TapPiece(pieces.First(p => p.Id == "fdf tile mittens")); Run(100);
        Ok(flow.Now == FeedFlowView.Page.Play && !ov.Open, "the second time it doesn't open by itself");
        TapPiece(Help());
        Ok(ov.Open, "the game's \"?\" opens it");
        flow.Back(); Run(600);
        Ok(!ov.Open && flow.Now == FeedFlowView.Page.Play, "the back closes it, the game stays");
        // a meal under way: the "?" waits (nothing of the meal runs on under the card)
        var (fx, fy) = game.SlotAt(Array.IndexOf(FoodLists.Foods, "carrot"));   // (one of the six in view on the platter)
        double cx = game.BoxX + game.BoxS / 2, cy = game.BoxY + game.BoxS * 0.45;
        flow.Down((float)fx, (float)fy); flow.Move((float)cx, (float)cy); flow.Up((float)cx, (float)cy); rig.Now = "eat_carrot"; Run(200);
        Ok(game.Busy, "a meal under way");
        TapPiece(Help());
        Ok(!ov.Open, "the \"?\" doesn't open during a meal");
        rig.Now = "idle"; Run(2500);
        Ok(!game.Busy, "the meal's over");
        // nothing allocated a frame by the "?" (its card closed)
        for (int i = 0; i < 5; i++) flow.Pieces();
        long b0 = GC.GetAllocatedBytesForCurrentThread(); for (int i = 0; i < 100; i++) flow.Pieces(); long b1 = GC.GetAllocatedBytesForCurrentThread();
        Ok((b1 - b0) / 100 < 64, "the game with its \"?\" allocates " + (b1 - b0) / 100 + " bytes a frame");
        Console.WriteLine("howto: -> " + dir);
    }

    // ---- the reference rasteriser (tools/unity/vector-test), its pictures: Resources paths, file:// and data: URIs ----
    static readonly Dictionary<string, (int, int, float[])> Pics = new Dictionary<string, (int, int, float[])>();
    static (int, int, float[]) LoadPic(string href)
    {
        if (Pics.TryGetValue(href, out var c)) return c;
        string f;
        if (href.StartsWith("file://", StringComparison.Ordinal)) f = new Uri(href).LocalPath;
        else if (href.StartsWith("data:image/png;base64,", StringComparison.Ordinal))
        {
            f = Path.Combine(Path.GetTempPath(), "feed-test-" + (uint)href.GetHashCode() + ".png");
            if (!File.Exists(f)) File.WriteAllBytes(f, Convert.FromBase64String(href.Substring(href.IndexOf(',') + 1)));
        }
        else f = Path.Combine(Res, href + ".png");
        if (!File.Exists(f)) { Console.WriteLine("  missing picture: " + (href.Length > 80 ? href.Substring(0, 80) : href)); return Pics[href] = (0, 0, null); }
        var (w, h, rgba) = Png.Read(f);
        var px = new float[w * h * 4];
        for (int i = 0; i < px.Length; i++) px[i] = rgba[i] / 255f;
        return Pics[href] = (w, h, px);
    }

    static void RenderPng(string svg, string outPng, float W, float H)
    {
        double k = 1080.0 / 367;
        int pw = (int)Math.Round(W * k), ph = (int)Math.Round(H * k);
        ReferenceRaster.LoadImage = LoadPic;
        var scene = SvgScene.Compile(SvgMarkup.Parse(svg), pw, ph, Affine.Identity, href => { var i = LoadPic(href); return i.Item3 == null ? ((int, int)?)null : (i.Item1, i.Item2); });
        Png.Write(outPng, pw, ph, ReferenceRaster.Resolve(ReferenceRaster.Render(scene, pw, ph, 2), 2, pw, ph));
    }
}
