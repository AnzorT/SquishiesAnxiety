// dotnet tools/unity/shop-test/bin/Release/net8.0/ShopTest.dll grownfilm <out dir> [every ms] [scale]
//   A player under 16 buys gems, on one clock: the Shop, its Gems tab, a pack tapped, "Ask a grown-up!", the parent's form filled
//   in, Google Play's payment (not drawn: a plain note stands where its own window opens), the pack smashed open, the gems in the
//   pill. Frames f00000.png...; FILM_FROM / FILM_UPTO: only those drawn. A ring shows each tap.
//   FILM_SAY=<words>: a note at the top; FILM_STOP=pay: it ends at the payment.
// ... insidepic <out.png> [scale]
//   An idea shown, not in the game (2027-01-01): the Pet Shop's chests as they are, and under them the same with who's inside
//   told before the price (Brazil, Belgium: nothing random to pay for).
// ... regionfilm <out dir> [every ms] [scale]
//   An idea shown, not in the game (2027-01-01): the Shop where chests can't be sold for gems (Brazil, Belgium). Epic and
//   Legendary chests, the daily deal and the bundles with chests in them taken out of the pictures here, the rest moved up.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using SquishSquad.Anim;
using SquishSquad.Screens;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

static partial class Program
{
    static int GrownFilm(string dir, double every, float scale)
    {
        Directory.CreateDirectory(dir);
        int from = int.TryParse(Environment.GetEnvironmentVariable("FILM_FROM"), out var a0) ? a0 : 0, upto = int.TryParse(Environment.GetEnvironmentVariable("FILM_UPTO"), out var a1) ? a1 : int.MaxValue;
        string say = Environment.GetEnvironmentVariable("FILM_SAY"); bool toPay = Environment.GetEnvironmentVariable("FILM_STOP") == "pay";
        ChestSmashView.LiveHero = _ => false;
        var t = new Ticker(0);
        Ticker.Default = t;
        var player = ShopPlayer(0);
        player["gems"] = 640.0;
        player.Remove("gemFirst");
        var shop = new ShopView(player, null, "chests", W, H, t, () => T0.AddMilliseconds(t.Now));
        var stack = new WithChests(shop);
        string ph = "shop"; double at = 0, payAt = -1;
        void Go(string p) { ph = p; at = t.Now; Console.WriteLine($"{t.Now,7:0} {p}"); }
        var paid = new TaskCompletionSource<IDictionary<string, object>>();
        shop.OnBuyProduct = async key =>
        {
            var said = new TaskCompletionSource<bool>();
            stack.Over = new GrownUpFlow(say == null ? "biscuit" : "frybo", ShopData.NameOf(key), ShopData.FallbackPrice(key), W, H, t) { OnDone = yes => { stack.Over = null; said.TrySetResult(yes); } };
            if (!await said.Task) return null;
            payAt = t.Now;
            return await paid.Task;
        };
        shop.OnOpenChest = req => stack.Opening = new ChestOpening(req, W, H, t, null, new XorShift(7).Next);
        float tx = 0, ty = 0; double tapAt = -1e9;
        void Tap(double x, double y) { tx = (float)x; ty = (float)y; tapAt = t.Now; stack.Pieces(); stack.Down(tx, ty); stack.Up(tx, ty); }
        void TapId(string id)
        {
            var p = stack.Pieces().First(q => q.Id == id);
            var m = p.Transform; double cx = p.W / 2, cy = p.H / 2;
            Tap(m.A * cx + m.C * cy + m.E, m.B * cx + m.D * cy + m.F);
        }
        void TapHit(string hit) { var b = shop.BoxOf(hit).Value; Tap(b.Cx, b.Y + b.H * 0.87); }
        var form = new Queue<(double wait, string id)>(new[] { (1500.0, "gu-key-0"), (380, "gu-key-8"), (380, "gu-key-7"), (380, "gu-key-7"), (900, "gu-tick-0"), (900, "gu-tick-1"), (1300, "gu-go") });
        int frame = 0; double next = 0, end = double.MaxValue, last = 0;
        while (t.Now < end)
        {
            double s = t.Now - at;
            var o = stack.Opening;
            switch (ph)
            {
                case "shop": if (s > 1700) { TapHit("tab-gems"); Go("gems"); } break;
                case "gems": if (s > 2400) { TapHit("pack:1"); Go("ask"); } break;
                case "ask": if (s > 3000) { TapId("gold"); Go("form"); last = t.Now; } break;
                case "form":
                    if (form.Count > 0 && t.Now - last > form.Peek().wait) { last = t.Now; TapId(form.Dequeue().id); if (form.Count == 0) Go("pay"); }
                    break;
                case "pay" when toPay: if (s > 2600) end = t.Now; break;
                case "pay":
                    if (s > 2800)
                    {
                        player = new Dictionary<string, object>(player) { ["gems"] = 1640.0, ["gemFirst"] = new Dictionary<string, object> { ["gems_450"] = true } };
                        payAt = -1;
                        paid.SetResult(new Dictionary<string, object> { ["granted"] = "gems", ["gems"] = 1000.0, ["doubled"] = true });
                        Go("opening");
                    }
                    break;
                case "opening": if (o != null && !o.VaultUp && s > 400) { Go("smash"); last = t.Now + 500; } break;
                case "smash":
                    if (o.Smash.Revealed) Go("revealed");
                    else if (t.Now - last > 260) { last = t.Now; Tap(W / 2, H * 0.55f); }
                    break;
                case "revealed":
                    if (o.Smash.CollectReady && s > 2400) { var b = o.Smash.CollectBox; Tap(b.X + b.W / 2, b.Y + b.H / 2); shop.SetProfile(player); Go("back"); }
                    break;
                case "back": if (s > 3200) end = t.Now; break;
            }
            if (t.Now >= next)
            {
                var list = new List<ScreenPiece>(stack.Pieces());
                if (frame >= from && frame <= upto)
                {
                    if (payAt >= 0)
                    {
                        double u = Math.Min(1, (t.Now - payAt) / 250);
                        list.Add(new ScreenPiece { Id = "pay-dim", Solid = "#000000", W = W, H = H, Margin = 0, Opacity = (float)(0.55 * u) });
                        var c = new UiSvg(430, 110);
                        c.Box(0, 0, 430, 110, new BoxStyle { Radius = 18, Background = "#ffffff" });
                        c.Text("Google Play's payment window opens here", 0, 30, Kit.T(Kit.Heavy, 18, "#333333"), 430, 0.5f);
                        c.Text("The parent pays as usual", 0, 62, Kit.T(Kit.Heavy, 14, "#777777"), 430, 0.5f);
                        list.Add(Kit.Piece("pay-note", c, (W - 430) / 2, (H - 110) / 2, (float)u, null, 4));
                    }
                    if (say != null) { var n = Note(say); if (!list.Any(p => p.Id.EndsWith("pill-gems")) || stack.Over != null) n.Transform = Affine.Translate(W - n.W - 12, 21); list.Add(n); }
                    double since = t.Now - tapAt;
                    if (since < 420)
                    {
                        list.Add(Ring(tx, ty, since));
                    }
                    int w = (int)(W * scale), h = (int)(H * scale);
                    Png.Write(Path.Combine(dir, $"f{frame:00000}.png"), w, h, Draw(Pieces.Compose(list, W, H), w, h));
                }
                frame++; next += every;
                if (frame > upto) break;
            }
            else stack.Pieces();
            t.Tick(Math.Min(t.Now + 16, Math.Max(next, t.Now + 1)));
        }
        Console.WriteLine($"{frame} frames");
        return 0;
    }

    static ScreenPiece Ring(float x, float y, double since) => new ScreenPiece { Id = "tap", W = 80, H = 80, Margin = 0, Opacity = (float)(1 - since / 420), Transform = Affine.Translate(x - 40, y - 40), Svg = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"80\" height=\"80\" viewBox=\"0 0 80 80\"><circle cx=\"40\" cy=\"40\" r=\"{F4(14 + 16 * since / 420)}\" fill=\"#ffffff\" fill-opacity=\"0.45\" stroke=\"#ff3d7f\" stroke-width=\"4\"/></svg>" };

    /// <summary>A film's own note, at the top: not the game's.</summary>
    static ScreenPiece Note(string say, string color = "#3b2a86")
    {
        var f = Kit.T(Kit.Heavy, 14, "#ffffff");
        float w = Kit.W(say, f) + 32;
        var s = new UiSvg(w, 28);
        s.Box(0, 0, w, 28, new BoxStyle { Radius = 14, Background = color });
        s.Text(say, 16, (28 - Kit.LH(f)) / 2, f);
        return Kit.Piece("film-say", s, (W - w) / 2 - 20, 21, 1, null, 2);
    }

    static int RegionFilm(string dir, double every, float scale)
    {
        Directory.CreateDirectory(dir);
        int from = int.TryParse(Environment.GetEnvironmentVariable("FILM_FROM"), out var a0) ? a0 : 0, upto = int.TryParse(Environment.GetEnvironmentVariable("FILM_UPTO"), out var a1) ? a1 : int.MaxValue;
        var t = new Ticker(0);
        Ticker.Default = t;
        IDictionary<string, object> less = new Dictionary<string, object>(ShopData.DefaultOffers) { ["offers"] = ((IList<object>)ShopData.DefaultOffers["offers"]).Where(o => Prof.Str(Prof.Get(Prof.Map(o), "kind")) != "bundle").ToList() };
        ShopView Make(IDictionary<string, object> offers) => new ShopView(ShopPlayer(0), offers, "chests", W, H, t, () => T0.AddMilliseconds(t.Now));
        var shop = Make(null);
        bool there = false; float tx = 0, ty = 0; double tapAt = -1e9;
        void Tap(string hit) { shop.Pieces(); var b = shop.BoxOf(hit).Value; tx = b.Cx; ty = b.Cy; tapAt = t.Now; shop.Down(tx, ty); shop.Up(tx, ty); }
        void Scroll(float dx) { shop.Down(600, 250); for (int i = 1; i <= 12; i++) { shop.Move(600 + dx * i / 12, 250); } shop.Up(600 + dx, 250); }
        var steps = new Queue<(double at, Action go)>(new (double, Action)[]
        {
            (3000, () => { shop = Make(less); there = true; }),
            (6600, () => Tap("arrow-right")), (9000, () => Tap("tab-daily")), (12000, () => Tap("tab-deals")),
        });
        int frame = 0; double next = 0;
        while (t.Now < 15500)
        {
            while (steps.Count > 0 && t.Now >= steps.Peek().at) steps.Dequeue().go();
            if (t.Now >= next)
            {
                var list = new List<ScreenPiece>();
                foreach (var p in shop.Pieces())
                {
                    if (!there) { list.Add(p); continue; }
                    string id = p.Id;
                    if (shop.Tab == "chests")
                    {
                        if (id.EndsWith(":epic") || id.EndsWith(":legendary") || id.EndsWith("-epic") || id.EndsWith("-legendary")) continue;
                        if (id.EndsWith("-common") || id.EndsWith("-rare") || id.EndsWith(":common") || id.EndsWith(":rare")) { list.Add(Moved(p, 172)); continue; }
                    }
                    if (shop.Tab == "daily")
                    {
                        if (id == "deal" || id.StartsWith("deal-") || id == "btn-deal") continue;
                        if (id.StartsWith("tile-") || id == "btn-free" || id == "btn-ad" || id == "glow-free" || id == "free-wait" || id.Contains("free") || id.EndsWith("-ad")) { list.Add(Moved(p, 106)); continue; }
                    }
                    list.Add(p);
                }
                if (frame >= from && frame <= upto)
                {
                    list.Add(there ? Note("Brazil and Belgium", "#1f7a3a") : Note("Everywhere else"));
                    if (t.Now - tapAt < 420) list.Add(Ring(tx, ty, t.Now - tapAt));
                    int w = (int)(W * scale), h = (int)(H * scale);
                    Png.Write(Path.Combine(dir, $"f{frame:00000}.png"), w, h, Draw(Pieces.Compose(list, W, H), w, h));
                }
                frame++; next += every;
                if (frame > upto) break;
            }
            else shop.Pieces();
            t.Tick(Math.Min(t.Now + 16, Math.Max(next, t.Now + 1)));
        }
        Console.WriteLine($"{frame} frames; pieces: " + string.Join(" ", shop.Pieces().Select(p => p.Id)));
        return 0;
    }
    static ScreenPiece Moved(ScreenPiece p, float dx) => new ScreenPiece { Id = p.Id, Svg = p.Svg, Picture = p.Picture, Solid = p.Solid, W = p.W, H = p.H, Margin = p.Margin, Opacity = p.Opacity, Transform = Affine.Translate(dx, 0) * p.Transform };

    static int InsidePic(string path, float scale)
    {
        var who = new Dictionary<string, (string key, string name)> { ["common"] = ("biscuit", "Biscuit"), ["rare"] = ("quill", "Quill"), ["epic"] = ("poppy", "Poppy"), ["legendary"] = ("waffles", "Waffles") };
        var t = new Ticker(0);
        Ticker.Default = t;
        var shop = new ShopView(ShopPlayer(0), null, "chests", W, H, t, () => T0.AddMilliseconds(t.Now));
        shop.ShowGroup("pet");
        for (int i = 0; i < 40; i++) { t.Tick(t.Now + 16); shop.Pieces(); }
        int w = (int)(W * scale), h = (int)(H * scale);
        for (int k = 0; k < 2; k++)
        {
            var list = new List<ScreenPiece>();
            foreach (var p in shop.Pieces())
            {
                string size = p.Id.Substring(p.Id.LastIndexOf('-') + 1);
                if (k == 0 || !who.TryGetValue(size, out var c)) { list.Add(p); continue; }
                if (p.Id == "art-pet-" + size)
                {
                    // the chest behind, its pal in front of it, the pal's name under them
                    var a = new UiSvg(144, 112);
                    ShopArt.Contain(a, ShopArt.Chest("pet", size + "-grow"), 2, 14, 80, 72);
                    ShopView.CreaturePicPublic(a, c.key, 56, 6, 84);
                    string say = c.name + " is inside!";
                    var f = Kit.T(Kit.Display, 12.5f, "#ffffff");
                    float tw = Kit.W(say, f) + 20;
                    a.Box((144 - tw) / 2, 87, tw, 20, new BoxStyle { Radius = 10, Background = "#3b2a86", BorderWidth = 1.5f, BorderColor = "#ffffff" });
                    a.Text(say, (144 - tw) / 2 + 10, 87 + (20 - Kit.LH(f)) / 2, f);
                    var card = shop.BoxOf("art:pet:" + size).Value;
                    list.Add(Kit.Piece(p.Id, a, card.X, card.Y, 1, null, 2));
                }
                else list.Add(p);
            }
            list.Add(k == 0 ? Note("Now: you don't know who") : Note("Idea: you see who's inside", "#1f7a3a"));
            Png.Write(path.Replace(".png", $"-{k + 1}.png"), w, h, Draw(Pieces.Compose(list, W, H), w, h));
        }
        return 0;
    }
}
