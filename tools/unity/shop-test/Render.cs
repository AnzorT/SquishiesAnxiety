// dotnet run -c Release --project tools/unity/shop-test -- render <out dir> [shot ...]
//   The Shop drawn from the Unity code alone (no app screenshot to compare with, no Expo page): each shot is a tab for
//   Preview.js's "shop" player (src/web/Preview.js shopPlayer), on the virtual clock, at 2x, to <out>/<shot>.png. To look
//   at a change to the Shop's art on the PC without a Unity build (2026-12-05: the gem packs' heaps, the gem jar).
//   Shots: daily, chests, deals, gems, jar-<0..100> (Deals with the gem jar that full) and scroll-<dp> (the Deals row
//   scrolled that far: past the gem jar to the bundles, Special offers' until 2026-12-08; scroll-9999 its end), owned-<dp>
//   (the same for a player with ads off and the Starter pack bought: no Remove Ads card, the thank-you line at the end).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
        var shots = only.Length > 0 ? only : new[] { "daily", "chests", "deals", "scroll-1050", "scroll-9999", "gems", "jar-0", "jar-10", "jar-40", "jar-75", "jar-100" };
        foreach (var name in shots)
        {
            bool owned = name.StartsWith("owned-"), scrolled = name.StartsWith("scroll-") || owned;
            string tab = name.StartsWith("jar-") || scrolled ? "deals" : name;
            // the jar: 25 coins a gem, 1500 gems full
            double earned = name.StartsWith("jar-") ? 1500 * 25 * double.Parse(name.Substring(4)) / 100 : 20000;
            var t = new Ticker(0);
            Ticker.Default = t;
            var player = ShopPlayer(earned);
            // gems-tut: the Gems page as a new player sees it in the tutorial (step 3's picture: 300 coins, 600 gems)
            if (name == "gems-tut") { tab = "gems"; player["coins"] = 300.0; player["gems"] = 600.0; player.Remove("gemFirst"); }
            if (owned) { player["adsFree"] = true; player["offersBought"] = new Dictionary<string, object> { ["starter"] = true }; }
            var view = new ShopView(player, null, tab, W, H, t, () => T0.AddMilliseconds(t.Now));
            while (t.Now < 2500) { t.Tick(t.Now + 16); Frame(view); }
            // the jar's card is the Deals row's third: scrolled to it (scroll-<dp>: as far as asked)
            if ((name.StartsWith("jar-") || scrolled) && view is IWheel wv)
            {
                view.Pieces(); wv.Wheel(416, 250, scrolled ? float.Parse(name.Substring(name.IndexOf('-') + 1), System.Globalization.CultureInfo.InvariantCulture) : 700);
                double end = t.Now + 1000;
                while (t.Now < end) { t.Tick(t.Now + 16); Frame(view); }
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
