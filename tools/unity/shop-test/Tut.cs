// dotnet tools/unity/shop-test/bin/Release/net8.0/ShopTest.dll tut <out dir> [every ms] [scale]
//   The first-run tutorial's step 2 (App/Tutorial.cs) offline, on one clock: the menu's SHOP lit (over the A15's menu
//   screenshot), the Shop on the Snack Shack's page, its chests and their rarities, OPEN on the Common, the vault, the
//   smash (tapped till it opens), the card and its copies' bar, COLLECT, the Shop's back, then Characters lit on the menu.
//   The taps come as a player's would, a moment after each line; the "server" answers as functions/squad.js's
//   tutorialPick does (a Snack Shack common the player hasn't got: 1 of 5). Frames every `every` ms (default 100) to
//   <dir>/f00000.png..., and a still a moment into each part to <dir>/<part>.png. Mittens's still stands in for his rig.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using SquishSquad.Anim;
using SquishSquad.Backend;
using SquishSquad.Menu;
using SquishSquad.Screens;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

static partial class Program
{
    static readonly string TutRigLog = Environment.GetEnvironmentVariable("TUT_RIGLOG"), TutLayer = Environment.GetEnvironmentVariable("TUT_LAYER");
    static readonly int TutFrom = int.TryParse(Environment.GetEnvironmentVariable("TUT_FROM"), out var f0) ? f0 : 0, TutUpto = int.TryParse(Environment.GetEnvironmentVariable("TUT_UPTO"), out var f1) ? f1 : int.MaxValue;
    static string F4(double v) => v.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture);

    static int TutShop(string dir, double every, float scale)
    {
        Directory.CreateDirectory(dir);
        var t = new Ticker(0);
        Ticker.Default = t;
        Func<DateTime> now = () => T0.AddMilliseconds(t.Now);
        var profile = Prof.Map(Json.Parse("{\"nickname\":\"Mia\",\"coins\":300,\"gems\":600,\"ownedIds\":[\"1\"],\"chestOpens\":1,\"tut\":\"2\",\"tutPaid\":{\"gift\":true},\"lobby\":{\"sel\":\"1\"}}"));
        var shop = new ShopView(profile, null, "daily", W, H, t, now);
        var stack = new WithChests(shop);
        // the tutorial's chest: a Snack Shack common the player hasn't got
        var pick = ShopData.All.First(c => c.Set == "snack" && c.Rar == 0 && !c.Reward && !c.Pass);
        shop.OnSquad = (move, args) =>
        {
            var tcs = new TaskCompletionSource<IDictionary<string, object>>();
            t.SetTimeout(() => tcs.SetResult(new Dictionary<string, object> { ["group"] = "snack", ["size"] = "common", ["final"] = "common", ["upgraded"] = false, ["id"] = pick.Id, ["rar"] = 0.0, ["isNew"] = false, ["copies"] = 1.0, ["need"] = 5.0, ["coins"] = 0.0, ["dupeCoins"] = 0.0, ["setBonus"] = 0.0, ["luck"] = false }), 600);
            return tcs.Task;
        };
        shop.OnOpenChest = req => stack.Opening = new ChestOpening(req, W, H, t, null, new XorShift(7).Next);

        var v = new TutorialView(W, H, t);
        const float K = 2.8125f;
        var shopBtn = new TutBox(808.8f / K, 38.47f / K, 232.94f / K, 82.44f / K);
        var charsBtn = new TutBox(403.2f / K, 38.47f / K, 372.62f / K, 82.44f / K);
        string bg = "menu";   // menu | shop
        string ph = null; double at = 0;
        var stills = new HashSet<string>();
        void Go(string p) { ph = p; at = t.Now; Console.WriteLine($"{t.Now,7:0} {p}"); }
        void Tap(float x, float y) { stack.Pieces(); stack.Down(x, y); stack.Up(x, y); }
        TutBox? Box(string hit) => shop.BoxOf(hit);
        TutBox? FrameBox(Frame f) => f.W > 0 ? new TutBox(f.X, f.Y, f.W, f.H) : (TutBox?)null;
        TutBox? Row()
        {
            TutBox? u = null;
            foreach (var size in new[] { "common", "rare", "epic", "legendary" })
                foreach (var hit in new[] { "art:snack:" + size, "buy:snack:" + size })
                {
                    var b = Box(hit);
                    if (!b.HasValue) continue;
                    if (!u.HasValue) { u = b; continue; }
                    float x0 = Math.Min(u.Value.X, b.Value.X), y0 = Math.Min(u.Value.Y, b.Value.Y);
                    float x1 = Math.Max(u.Value.X + u.Value.W, b.Value.X + b.Value.W), y1 = Math.Max(u.Value.Y + u.Value.H, b.Value.Y + b.Value.H);
                    u = new TutBox(x0, y0, x1 - x0, y1 - y0);
                }
            return u?.Grow(6);
        }

        // as App/Tutorial's Enter and Step for step 2, with a player's taps
        v.Dim(true); v.Light(shopBtn); v.ShowGuide(true, false); v.Hand(shopBtn.Cx, shopBtn.Cy);
        v.Say("Great job! Now let's spend your coins in the *Shop*. Tap it!", false);
        Go("shop");
        double end = double.MaxValue;
        int frame = 0;
        double nextFrame = 0;
        var o0 = (ChestOpening)null;
        while (t.Now < end)
        {
            double s = t.Now - at;
            var o = stack.Opening;
            switch (ph)
            {
                case "shop":
                    if (s > 3200) { bg = "shop"; shop.ShowGroup("snack"); v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true); Go("shop-in"); }
                    break;
                case "shop-in":
                    if (s > 900 && shop.Still && Box("buy:snack:common").HasValue)
                    {
                        v.Dim(true); v.Light(Row()); v.ShowGuide(true, true);
                        v.Say("These are *chests*! Every group, like the *Snack Shack*, has its own squishies inside.");
                        Go("groups");
                    }
                    break;
                case "groups":
                    if (s > 4200) { v.Light(Row()); v.Say("Each chest holds one rarity: *Common*, *Rare*, *Epic* or *Legendary*. The rarer, the harder to find!"); Go("rarities"); }
                    break;
                case "rarities":
                    if (s > 4600)
                    {
                        var b = Box("buy:snack:common").Value;
                        v.Light(b); v.Hand(b.Cx, b.Cy);
                        v.Say("Let's open a *Snack Shack Common* chest for *300 coins*!", false);
                        Go("buy");
                    }
                    break;
                case "buy":
                    if (s > 2800) { var b = Box("buy:snack:common").Value; Tap(b.Cx, b.Cy); v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true); Go("opening"); }
                    break;
                case "opening":
                    if (o != null && !o.VaultUp && s > 400) { o0 = o; Go("smash"); }
                    break;
                case "smash":
                    if (o.Smash.Revealed) { v.Say(null); v.ShowGuide(false, false); Go("revealing"); }
                    else if (s > 1800 && ((int)(s / 16)) % 22 == 0) Tap(W / 2, H * 0.55f);
                    break;
                case "revealing":
                    if (o.Smash.CollectReady && s > 1400)
                    {
                        var r = o.Smash.Result;
                        v.Dim(true); v.Light(FrameBox(o.Smash.CardBox)); v.ShowGuide(true, true);
                        v.Say($"You found a *{r.Name}* card! {r.Name} is a *Snack Shack* squishy.", true, true);
                        Go("card");
                    }
                    break;
                case "card":
                    if (s > 3600)
                    {
                        var r = o.Smash.Result;
                        v.Light(FrameBox(o.Smash.SideBox));
                        v.Say($"Collect *{(int)r.Need} cards* to unlock {r.Name}! *Common* squishies need 5 cards, *Rare* 10, *Epic* 12 and *Legendary* 14.", true, true);
                        Go("bar");
                    }
                    break;
                case "bar":
                    if (s > 5600)
                    {
                        var b = FrameBox(o.Smash.CollectBox).Value;
                        v.Light(b); v.ShowGuide(true, false); v.Hand(b.Cx, b.Cy);
                        v.Say("Tap *COLLECT* to keep it!", false);
                        Go("collect");
                    }
                    break;
                case "collect":
                    if (s > 2600) { var b = o0.Smash.CollectBox; Tap(b.X + b.W / 2, b.Y + b.H / 2); Go("collected"); }
                    break;
                case "collected":
                    if (stack.Opening == null && s > 300)
                    {
                        var b = Box("back");
                        v.Dim(true); v.Light(b); v.ShowGuide(true, true);
                        if (b.HasValue) v.Hand(b.Value.Cx, b.Value.Cy);
                        v.Say("Now tap the *back* button to go home.", false);
                        Go("shop-back");
                    }
                    break;
                case "shop-back":
                    if (s > 2800) { v.Dim(false); v.Light(null); v.Hand(null, null); v.Say(null); v.ShowGuide(false, true); Go("shop-out"); }
                    break;
                case "shop-out":
                    if (s > 500) bg = "menu";
                    if (s > 1100)
                    {
                        v.Dim(true); v.Light(charsBtn); v.ShowGuide(true, false); v.Hand(charsBtn.Cx, charsBtn.Cy);
                        v.Say("The squishies you unlock live in *Characters*. Collect cards to unlock more!");
                        Go("chars");
                    }
                    break;
                case "chars":
                    if (s > 4000) end = t.Now;
                    break;
            }
            s = t.Now - at;   // (the part may have changed)
            if (t.Now >= nextFrame || (TutLayer == null && s > 2600 && stills.Add(ph)))
            {
                // TUT_LAYER (as screens-test's TutPreview): "under" (the screen and the tutorial's pieces before the guide),
                // "over" (those after him, on TUT_OVERBG): the live rig goes between them; TUT_RIGLOG: his place and ext
                var list = new List<ScreenPiece>();
                if (TutLayer != "over")
                {
                    if (bg == "menu")
                    {
                        list.Add(new ScreenPiece { Id = "bg", Picture = "../../Reference/menu-a15", W = W, H = H });
                        MenuWallet(list, "300", "600");
                    }
                    else list.AddRange(stack.Pieces());
                }
                else
                {
                    if (bg == "shop") stack.Pieces();
                    list.Add(new ScreenPiece { Id = "bg", Solid = Environment.GetEnvironmentVariable("TUT_OVERBG") ?? "#ffffff", W = W, H = H, Margin = 0 });
                }
                bool after = false;
                foreach (var p in v.Pieces())
                {
                    if (!p.Slot && TutLayer != null && (TutLayer == "over") != after) continue;
                    if (!p.Slot) { list.Add(p); continue; }
                    after = true;
                    if (TutRigLog != null && t.Now >= nextFrame)
                    {
                        var m = p.Transform; var e = p.Rig?.Ext;
                        var ext = e == null ? "" : string.Join(",", e.Select(kv => $"\"{kv.Key}\":{F4(kv.Value)}"));
                        File.AppendAllText(TutRigLog, $"{{\"t\":{F4(frame * every)},\"m\":[{F4(m.A)},{F4(m.B)},{F4(m.C)},{F4(m.D)},{F4(m.E)},{F4(m.F)}],\"o\":{F4(p.Opacity)},\"ext\":{{{ext}}}}}\n");
                    }
                    if (TutLayer != null) continue;
                    list.Add(new ScreenPiece { Id = "guide", Picture = "Menu/hud/creature", W = 70, H = 70 * 445f / 348, Transform = p.Transform * Affine.Translate(15, 95 - 70 * 445f / 348), Opacity = p.Opacity });
                }
                // TUT_FROM / TUT_UPTO: draw only those frames (the clock and the rig log still run through all of them)
                bool draw = !(t.Now >= nextFrame) || (frame >= TutFrom && frame <= TutUpto);
                if (!draw) { frame++; nextFrame += every; t.Tick(Math.Min(t.Now + 16, Math.Max(nextFrame, t.Now + 1))); continue; }
                var svg = Pieces.Compose(list, W, H);
                int w = (int)(W * scale), h = (int)(H * scale);
                var px = Draw(svg, w, h);
                if (t.Now >= nextFrame) { Png.Write(Path.Combine(dir, $"f{frame++:00000}.png"), w, h, px); nextFrame += every; }
                if (TutLayer == null && s > 2600 && !File.Exists(Path.Combine(dir, ph + ".png"))) Png.Write(Path.Combine(dir, ph + ".png"), w, h, px);
            }
            else if (bg == "shop") stack.Pieces();
            t.Tick(Math.Min(t.Now + 16, Math.Max(nextFrame, t.Now + 1)));
        }
        if (ReferenceRaster.Unsupported.Count > 0) Console.WriteLine("unsupported: " + string.Join(", ", ReferenceRaster.Unsupported));
        return 0;
    }

    // the menu screenshot's coin and gem pills, as the menu draws them (HudArt) over its own
    static void MenuWallet(List<ScreenPiece> l, string coins, string gems)
    {
        const float CoinsX = 511, GemsX = 616, PillY = 12.5f;
        foreach (var (id, x, text, gem) in new[] { ("coins", CoinsX, coins, false), ("gems", GemsX, gems, true) })
        {
            float bw = Math.Max(HudArt.PillWidth("100"), HudArt.PillWidth(text));
            l.Add(Kit.Piece("w-" + id, HudArt.PillBody(bw), x, PillY, 1, null, 12));
            l.Add(Kit.Piece("w-" + id + "-n", HudArt.PillDigits(text, bw), x, PillY, 1, null, 4));
            var ic = gem ? (x: -11.16f, y: -5.24f, w: 41.24f, h: 46.22f) : (x: -16.09f, y: -8.08f, w: 50.49f, h: 50.84f);
            l.Add(new ScreenPiece { Id = "w-" + id + "-i", Picture = gem ? "Menu/hud/pill-gems" : "Menu/hud/pill-coins", W = ic.w, H = ic.h, Transform = Affine.Translate(x + ic.x, PillY + ic.y), Margin = 0 });
        }
    }
}
