// dotnet tools/unity/shop-test/bin/Release/net8.0/ShopTest.dll grownfilm <out dir> [every ms] [scale]
//   A player under 13 buys gems, on one clock: the Shop, its Gems tab, a pack tapped, "Ask a grown-up!", the parent's form filled
//   in, Google Play's payment (not drawn: a plain note stands where its own window opens), the pack smashed open, the gems in the
//   pill. Frames f00000.png...; FILM_FROM / FILM_UPTO: only those drawn. A ring shows each tap.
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
            stack.Over = new GrownUpFlow("biscuit", ShopData.NameOf(key), ShopData.FallbackPrice(key), W, H, t) { OnDone = yes => { stack.Over = null; said.TrySetResult(yes); } };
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
                    double since = t.Now - tapAt;
                    if (since < 420)
                    {
                        double r = 14 + 16 * since / 420;
                        list.Add(new ScreenPiece { Id = "tap", W = 80, H = 80, Margin = 0, Opacity = (float)(1 - since / 420), Transform = Affine.Translate(tx - 40, ty - 40), Svg = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"80\" height=\"80\" viewBox=\"0 0 80 80\"><circle cx=\"40\" cy=\"40\" r=\"{F4(r)}\" fill=\"#ffffff\" fill-opacity=\"0.45\" stroke=\"#ff3d7f\" stroke-width=\"4\"/></svg>" });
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
}
