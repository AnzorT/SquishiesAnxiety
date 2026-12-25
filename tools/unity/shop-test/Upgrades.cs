// dotnet run -c Release --project tools/unity/shop-test -- upgrades [dir]
//   The first tap's upgrade (2026-12-24, the user: straight to the chest it becomes, no Rare on the way to an Epic):
//   every one the server can roll, played on a virtual clock: which chests it shows, in order, and how long it takes.
//   With `dir`, a Common becoming a Legendary as pictures. Exit code 1 when a chest shows in between.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SquishSquad.Anim;
using SquishSquad.Screens;
using SquishSquad.Ui.Screens;

static partial class Program
{
    static int Upgrades(string dir)
    {
        ChestSmashView.LiveHero = _ => false;
        int bad = 0;
        foreach (var (from, to) in ShopData.Upgrade.SelectMany(kv => kv.Value.Select(u => (kv.Key, u.size))))
        {
            var t = new Ticker(0);
            Ticker.Default = t;
            var rolled = new Dictionary<string, object> { ["group"] = "snack", ["size"] = from, ["final"] = to, ["id"] = "4", ["rar"] = 0.0, ["isNew"] = false, ["copies"] = 3.0, ["need"] = 5.0, ["coins"] = 0.0, ["dupeCoins"] = 0.0 };
            var o = new ChestOpening(new ChestRequest { Group = "snack", Size = from, Rolled = new List<IDictionary<string, object>> { rolled } }, W, H, t, null, new XorShift(7).Next);
            double now = 0, tapped = -1, done = -1;
            var shown = new List<int>();
            var at = dir != null && to == "legendary" && from == "common" ? new Queue<double>(new[] { 300.0, 1700, 2100, 3000 }) : new Queue<double>();
            while (now < 15000 && (done < 0 || now < done + 300))
            {
                now += 16; t.Tick(now);
                var pieces = o.Pieces();
                if (o.VaultUp) continue;
                var e = o.Smash.S;
                if (shown.Count == 0 || shown[shown.Count - 1] != e.Tier) shown.Add(e.Tier);
                if (tapped < 0) { if (o.Smash.S.Ch != null) { o.Down((float)e.Gx, (float)(e.Gy - 90 * e.S)); o.Up((float)e.Gx, (float)(e.Gy - 90 * e.S)); if (e.Busy) tapped = now; } }
                else if (done < 0 && !e.Busy) done = now;
                if (tapped >= 0 && at.Count > 0 && now >= tapped + at.Peek())
                {
                    Directory.CreateDirectory(dir);
                    Png.Write(Path.Combine(dir, $"up-{at.Dequeue():0000}.png"), (int)W, (int)H, Draw(Pieces.Compose(pieces, W, H), (int)W, (int)H));
                }
            }
            var names = string.Join(" > ", shown.Select(i => ShopData.SIZE_NAME[i]));
            bool ok = done > 0 && shown.SequenceEqual(new[] { ShopData.SizeI(from), ShopData.SizeI(to) });
            if (!ok) bad++;
            Console.WriteLine($"{(ok ? "ok  " : "BAD ")} {from} to {to}: {names}, {(done - tapped) / 1000:0.0} s");
        }
        // the tutorial's Common: bought with the 300 coins its players had before a Common was 500; nobody else's
        foreach (var (coins, tut, paid, want) in new[] { (500, "done", false, true), (300, "2", false, true), (299, "2", false, false), (300, "2", true, false), (300, "done", false, false) })
        {
            var t = new Ticker(0);
            Ticker.Default = t;
            var p = ShopPlayer(0); p["coins"] = (double)coins; p["tut"] = tut; p["tutPaid"] = new Dictionary<string, object> { ["chest"] = paid };
            bool asked = false;
            var v = new ShopView(p, null, "chests", W, H, t, () => T0.AddMilliseconds(t.Now)) { OnSquad = (m, a) => { asked = m == "groupChest"; return System.Threading.Tasks.Task.FromResult(FakeSquad(m, a, T0)); } };
            while (t.Now < 500) { t.Tick(t.Now + 16); v.Pieces(); }
            v.ShowGroup("snack"); v.Pieces();
            var b = v.BoxOf("buy:snack:common").Value;
            v.Down(b.Cx, b.Cy); v.Up(b.Cx, b.Cy);
            if (asked != want) bad++;
            Console.WriteLine($"{(asked == want ? "ok  " : "BAD ")} a Common with {coins} coins, tutorial {tut}{(paid ? ", its chest bought" : "")}: {(asked ? "bought" : "not enough")}");
        }
        return bad == 0 ? 0 : 1;
    }
}
