// dotnet run -c Release --project tools/unity/shop-test -- render <out dir> [shot ...]
//   The Shop drawn from the Unity code alone (no app screenshot to compare with, no Expo page): each shot is a tab for
//   Preview.js's "shop" player (src/web/Preview.js shopPlayer), on the virtual clock, at 2x, to <out>/<shot>.png. To look
//   at a change to the Shop's art on the PC without a Unity build (2026-12-05: the gem packs' heaps, the gem jar).
//   Shots: daily, chests, deals, gems, jar-<0..100> (Deals with the gem jar that full) and scroll-<dp> (the Deals row
//   scrolled that far: past the gem jar to the bundles, Special offers' until 2026-12-08; scroll-9999 its end), owned-<dp>
//   (the same for a player with ads off and the Starter pack bought: no Remove Ads card, the thank-you line at the end).
//   streak-<n> and streak-<n>-done: n days in a row (0: the fire's out), today's gift not claimed / claimed.
//   sheet-<size> (a Snack Shack chest's sheet), chests-<group> (a group's page), who-<group>-<size>[-<n>] (who's inside).
//   jarwait (its videos watched: the time to the next ones), jarpour-<from>-<ms> (2026-12-24): a video watched with
//   <from> gems in the jar, <ms> after its gems came: the pop-up; it prints how often its count was drawn and how many pieces it had at most.
//   jardev-<from>-<ms> (2026-12-27): Developer mode's "Fill it up", <ms> into its pop-up, from <from> gems to 1500.
//   jarfill-<from>-<to>-<ms> (2026-12-19): the jar filling from `from` gems (seen last time) to `to` (in it now),
//   drawn at <ms> on the clock, not scrolled (the jar's at the row's right edge); it prints how often the jar's
//   gems changed picture and its count was drawn again on the way.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using SquishSquad.Anim;
using SquishSquad.Backend;
using SquishSquad.Screens;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

static partial class Program
{
    static IDictionary<string, object> ShopPlayer(double totalEarned)
    {
        string day1 = Prof.DayKey(T0.AddDays(-1));
        return Prof.Map(Json.Parse("{\"nickname\":\"Mia\",\"coins\":5200,\"gems\":640,\"ownedIds\":[\"0\",\"1\",\"3\",\"4\",\"5\",\"6\",\"7\",\"12\",\"22\",\"24\"],"
            + "\"copies\":{\"2\":3,\"8\":1,\"9\":6,\"10\":2,\"13\":4},\"chestOpens\":6,\"epic\":6,\"freeAt\":0,\"totalEarned\":" + totalEarned.ToString(System.Globalization.CultureInfo.InvariantCulture)
            + ",\"jarBase\":0,\"gemFirst\":{\"gems_80\":true},\"shopStreak\":{\"count\":2,\"last\":\"" + day1 + "\"},\"passXp\":300,\"pxp\":1600,"
            + "\"levelGot\":{\"1\":true,\"2\":true},\"lobby\":{\"sel\":\"1\"}}"));
    }

    static int Render(string dir, string[] only)
    {
        Directory.CreateDirectory(dir);
        var shots = only.Length > 0 ? only : new[] { "daily", "chests", "deals", "scroll-1050", "scroll-9999", "gems", "coins", "jar-0", "jar-10", "jar-40", "jar-75", "jar-100" };
        foreach (var name in shots)
        {
            bool owned = name.StartsWith("owned-"), scrolled = name.StartsWith("scroll-") || owned, fill = name.StartsWith("jarfill-");
            bool jarShot = name.StartsWith("jar-") || name == "jarwait" || name.StartsWith("jarpour-"), dev = name.StartsWith("jardev-");
            string tab = jarShot || dev || scrolled || fill ? "deals" : name.StartsWith("sheet-") || name.StartsWith("chests-") || name.StartsWith("who-") ? "chests" : name;
            var t = new Ticker(0);
            Ticker.Default = t;
            var player = ShopPlayer(20000);
            // (SALE=1: the birthday present's half price on, 2027-01-01)
            if (Environment.GetEnvironmentVariable("SALE") == "1") player["bday"] = new Dictionary<string, object> { ["y"] = 2026.0, ["until"] = (T0 - new DateTime(1970, 1, 1)).TotalMilliseconds + 3 * 86400e3 };
            // the jar: its gems, and one video of this window watched (jarwait: all three)
            double nowMs = (T0 - new DateTime(1970, 1, 1)).TotalMilliseconds;
            void InJar(double g, double n) => player["gemJar"] = new Dictionary<string, object> { ["gems"] = g, ["at"] = nowMs - 3600e3, ["n"] = n };
            if (name.StartsWith("jar-")) InJar(Math.Round(GemJar.Max * double.Parse(name.Substring(4)) / 100), 1);
            if (name == "jarwait") InJar(600, 3);
            if (dev) InJar(1500, 1);
            if (name.StartsWith("jarpour-")) { JarFrom = double.Parse(name.Split('-')[1]); InJar(JarFrom, 0); }
            if (fill)
            {
                var a = name.Split('-');
                double from = double.Parse(a[1]), to = double.Parse(a[2]), at = double.Parse(a[3]);
                InJar(to, 1);
                var fv = new ShopView(player, null, "deals", W, H, t, () => T0.AddMilliseconds(t.Now)) { JarSeen = () => from };
                double saw = -1; fv.JarSaw = n => saw = n;
                string lastArt = null, lastMeter = null; int arts = 0, meters = 0;
                while (t.Now < at)
                {
                    t.Tick(t.Now + 16);
                    foreach (var pc in fv.Pieces())
                    {
                        if (pc.Id == "jar-art" && pc.Picture != lastArt) { lastArt = pc.Picture; arts++; }
                        if (pc.Id == "jar-meter" && !ReferenceEquals(pc.Svg, lastMeter)) { lastMeter = pc.Svg; meters++; }
                    }
                }
                var fpath = Path.Combine(dir, name + ".png");
                Png.Write(fpath, (int)(W * 2), (int)(H * 2), Draw(Pieces.Compose(fv.Pieces(), W, H), (int)(W * 2), (int)(H * 2)));
                Console.WriteLine($"{fpath}: the jar's gems shown in {arts} pictures, its count drawn {meters}x; seen saved: {(saw < 0 ? "not yet" : saw.ToString())}");
                continue;
            }
            // streak-<count>[-done]: that many days in a row (0: the fire's out), today's claimed or not
            if (name.StartsWith("streak-"))
            {
                tab = "deals";
                player["shopStreak"] = new Dictionary<string, object> { ["count"] = double.Parse(name.Split('-')[1]), ["last"] = Prof.DayKey(name.EndsWith("-done") ? T0 : T0.AddDays(-1)) };
            }
            // gems-tut: the Gems page as a new player sees it in the tutorial (step 3's picture: 300 coins, 600 gems)
            if (name == "gems-tut") { tab = "gems"; player["coins"] = 300.0; player["gems"] = 600.0; player.Remove("gemFirst"); }
            // gems-bought: every pack bought once (no 2X, no bonus line)
            if (name == "gems-bought") { tab = "gems"; player["gemFirst"] = ShopData.Packs(null).ToDictionary(x => (string)x["product"], x => (object)true); }
            if (owned) { player["adsFree"] = true; player["offersBought"] = new Dictionary<string, object> { ["starter"] = true }; }
            if (name.StartsWith("who-") && name.Split('-').Length > 3) ManyInside(int.Parse(name.Split('-')[3]));
            var view = new ShopView(player, null, tab, W, H, t, () => T0.AddMilliseconds(t.Now));
            view.ShowAd = () => Task.FromResult(true);
            view.OnSquad = (m, a) => Task.FromResult(FakeSquad(m, a, T0));
            while (t.Now < 2500) { t.Tick(t.Now + 16); Frame(view); }
            // the jar's card is the Deals row's third: scrolled to it (scroll-<dp>: as far as asked)
            if ((jarShot || scrolled) && view is IWheel wv)
            {
                view.Pieces(); wv.Wheel(416, 250, scrolled ? float.Parse(name.Substring(name.IndexOf('-') + 1), System.Globalization.CultureInfo.InvariantCulture) : 700);
                double end = t.Now + 1000;
                while (t.Now < end) { t.Tick(t.Now + 16); Frame(view); }
            }
            if (dev)
            {
                var a = name.Split('-');
                view.JarWaits(double.Parse(a[1]));
                double end = t.Now + 500;
                while (t.Now < end) { t.Tick(t.Now + 16); view.Pieces(); }
                view.ShowJarFill(double.Parse(a[1]), 1500);
                end = t.Now + double.Parse(a[2]);
                while (t.Now < end) { t.Tick(Math.Min(end, t.Now + 16)); view.Pieces(); }
            }
            if (name.StartsWith("jarpour-"))
            {
                view.Pieces();
                var b = view.BoxOf("jar-add").Value;
                view.Down(b.X + b.W / 2, b.Y + b.H / 2); view.Up(b.X + b.W / 2, b.Y + b.H / 2);
                double end = t.Now + double.Parse(name.Split('-')[2]);
                string lastMeter = null; int meters = 0, most = 0;
                while (t.Now < end)
                {
                    t.Tick(Math.Min(end, t.Now + 16));
                    int n = 0;
                    foreach (var pc in view.Pieces())
                    {
                        if (pc.Id.StartsWith("pour-")) n++;
                        if (pc.Id == "pour-meter" && !ReferenceEquals(pc.Svg, lastMeter)) { lastMeter = pc.Svg; meters++; }
                    }
                    most = Math.Max(most, n);
                }
                Console.WriteLine($"{name}: the pop-up's count drawn {meters}x, {most} pieces at most");
            }
            // chests-<group>: that group's page; who-<group>-<size>[-<n>]: its chest's window of who's inside (n: with that many in
            // Snack Shack's Common)
            if (name.StartsWith("chests-")) { view.ShowGroup(name.Substring(7)); for (int i = 0; i < 10; i++) { t.Tick(t.Now + 16); Frame(view); } }
            if (name.StartsWith("who-"))
            {
                var a = name.Split('-');
                view.ShowGroup(a[1]);
                for (int i = 0; i < 10; i++) { t.Tick(t.Now + 16); Frame(view); }
                var b = view.BoxOf($"who:{a[1]}:{a[2]}").Value;
                view.Down(b.Cx, b.Cy); view.Up(b.Cx, b.Cy);
                for (int i = 0; i < 70; i++) { t.Tick(t.Now + 16); Frame(view); }
            }
            // sheet-<size>: a Snack Shack chest's sheet
            if (name.StartsWith("sheet-"))
            {
                view.ShowGroup("snack");
                void Run(double ms) { double end = t.Now + ms; while (t.Now < end) { t.Tick(t.Now + 16); Frame(view); } }
                Run(100);
                var b = view.BoxOf("art:snack:" + name.Substring(6)).Value;
                view.Down(b.Cx, b.Cy); view.Up(b.Cx, b.Cy);
                Run(1000);
            }
            var svg = Pieces.Compose(view.Pieces(), W, H);
            int w = (int)(W * 2), h = (int)(H * 2);
            var px = Draw(svg, w, h);
            var path = Path.Combine(dir, name + ".png");
            Png.Write(path, w, h, px);
            Console.WriteLine(path);
        }
        if (ReferenceRaster.Unsupported.Count > 0) Console.WriteLine("unsupported: " + string.Join(", ", ReferenceRaster.Unsupported));
        return 0;
    }
}
