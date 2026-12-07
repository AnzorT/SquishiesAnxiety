// dotnet run -c Release --project tools/unity/shop-test -- render <out dir> [shot ...]
//   The Shop drawn from the Unity code alone (no app screenshot to compare with, no Expo page): each shot is a tab for
//   Preview.js's "shop" player (src/web/Preview.js shopPlayer), on the virtual clock, at 2x, to <out>/<shot>.png. To look
//   at a change to the Shop's art on the PC without a Unity build (2026-12-05: the gem packs' heaps, the gem jar).
//   Shots: daily, chests, deals, special, gems, and jar-<0..100> (Deals with the gem jar that full).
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
        var shots = only.Length > 0 ? only : new[] { "daily", "chests", "deals", "special", "gems", "jar-0", "jar-10", "jar-40", "jar-75", "jar-100" };
        foreach (var name in shots)
        {
            string tab = name.StartsWith("jar-") ? "deals" : name;
            // the jar: 25 coins a gem, 1500 gems full
            double earned = name.StartsWith("jar-") ? 1500 * 25 * double.Parse(name.Substring(4)) / 100 : 20000;
            var t = new Ticker(0);
            Ticker.Default = t;
            var view = new ShopView(ShopPlayer(earned), null, tab, W, H, t, () => T0.AddMilliseconds(t.Now));
            while (t.Now < 2500) { t.Tick(t.Now + 16); Frame(view); }
            // the jar's card is the Deals row's third: scrolled to it
            if (name.StartsWith("jar-") && view is IWheel wv)
            {
                view.Pieces(); wv.Wheel(416, 250, 700);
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
