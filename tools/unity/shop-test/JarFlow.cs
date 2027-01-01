// dotnet run -c Release --project tools/unity/shop-test -- jarflow
//   The gem jar's taps against a made-up server (2026-12-24): a video's gems asked for once however often WATCH is
//   tapped, a failed call sent again with no new video, no video shown with none left, the pour over the Shop and closed
//   by a tap, the full jar's unlock handed to the vault. Exit code 1 when one is wrong.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SquishSquad.Anim;
using SquishSquad.Backend;
using SquishSquad.Screens;

static partial class Program
{
    static int JarFlow()
    {
        int bad = 0;
        void Is(string what, object got, object want)
        {
            bool ok = Equals(got, want);
            if (!ok) bad++;
            Console.WriteLine($"{(ok ? "ok  " : "BAD ")} {what}{(ok ? "" : $": {Short(got)}, not {Short(want)}")}");
        }
        string Short(object o) { var x = o?.ToString() ?? "null"; return x.Length > 300 ? x.Substring(0, 300) + "…" : x; }
        double nowMs = (T0 - new DateTime(1970, 1, 1)).TotalMilliseconds;
        IDictionary<string, object> Jar(double gems, double n) => new Dictionary<string, object> { ["gems"] = gems, ["at"] = nowMs, ["n"] = n };
        var t = new Ticker(0);
        Ticker.Default = t;
        var player = ShopPlayer(20000);
        player["gemJar"] = Jar(1300, 0);
        var v = new ShopView(player, null, "deals", W, H, t, () => T0.AddMilliseconds(t.Now));
        int ads = 0; var moves = new List<string>(); ChestRequest opened = null;
        TaskCompletionSource<IDictionary<string, object>> call = null;
        v.AdReady = () => true;
        v.ShowAd = () => { ads++; return Task.FromResult(true); };
        v.OnSquad = (m, a) => { moves.Add(m); call = new TaskCompletionSource<IDictionary<string, object>>(); return call.Task; };
        v.OnOpenChest = r => opened = r;
        void Run(double ms) { double end = t.Now + ms; while (t.Now < end) { t.Tick(t.Now + 16); v.Pieces(); } }
        bool Has(string id) => v.Pieces().Any(p => p.Id == id);
        bool Tap(string id) { v.Pieces(); var b = v.BoxOf(id); if (b == null) return false; v.Down(b.Value.Cx, b.Value.Cy); v.Up(b.Value.Cx, b.Value.Cy); return true; }
        IDictionary<string, object> Got(double from, double to) => new Dictionary<string, object> { ["from"] = from, ["gems"] = to, ["max"] = 1500.0, ["left"] = 2.0, ["full"] = to >= 1500 };
        Run(2500); v.Wheel(416, 250, 700); Run(200);
        // (a text is drawn as its glyphs, so the meter is compared with the one a Shop opened with those gems draws)
        string Meter(ShopView of) => of.Pieces().FirstOrDefault(p => p.Id == "jar-meter")?.Svg;
        string MeterAt(double gems)
        {
            var o = ShopPlayer(20000); o["gemJar"] = Jar(gems, 0);
            var ov = new ShopView(o, null, "deals", W, H, t, () => T0.AddMilliseconds(t.Now));
            double end = t.Now + 1200; while (t.Now < end) { t.Tick(t.Now + 16); ov.Pieces(); }
            ov.Wheel(416, 250, 700); return Meter(ov);
        }

        Is("WATCH is there", Tap("jar-add"), true);
        Is("a video, then the server", (ads, string.Join(",", moves)), (1, "jarVideo"));
        Tap("jar-add");
        Is("tapped again meanwhile: nothing", (ads, moves.Count), (1, 1));
        call.SetException(new Exception("no connection")); Run(100);
        Is("it failed: no pour", Has("pour-jar"), false);
        Tap("jar-add");
        Is("the next tap sends it with no new video", (ads, moves.Count), (1, 2));
        call.SetResult(Got(1300, 1400)); Run(300);
        Is("the pour is up", Has("pour-jar"), true);
        Is("a tap closes it", (Tap("jar-pour"), Has("pour-jar")), (true, false));
        Is("the card shows the new gems before the profile does", Meter(v), MeterAt(1400));
        player["gemJar"] = Jar(1400, 1); v.SetProfile(player); Run(100);
        Tap("jar-add"); call.SetException(new SquadError("jar_wait")); Run(100);
        Tap("jar-add");
        Is("a rule said no: a new video next time", (ads, moves.Count), (3, 4));
        call.SetResult(Got(1400, 1500)); Run(300);
        Is("the last one's pour is up", Has("pour-jar"), true);
        Run(7700);
        Is("it closes by itself", Has("pour-jar"), false);
        player["gemJar"] = Jar(1500, 2); v.SetProfile(player); Run(100);
        Is("full: GET GEMS, no WATCH", (v.BoxOf("jar-open") != null, v.BoxOf("jar-add") != null), (true, false));
        Tap("jar-open"); call.SetResult(FakeSquad("jarClaim", null, T0)); Run(50);
        Is("the claim, then the vault with 1500", (moves.Last(), opened?.Group, opened?.JarGems), ("jarClaim", "jar", (double?)1500));
        Is("the card's empty at once", (Meter(v) == MeterAt(0), v.BoxOf("jar-open") != null), (true, false));
        player["gemJar"] = Jar(0, 3); v.SetProfile(player); Run(100);
        Is("no videos left: the time, no button", (Has("jar-wait"), v.BoxOf("jar-add") != null, ads), (true, false, 3));
        t.Tick(t.Now + 5 * 3600e3); Run(100);
        Is("5 hours on: WATCH again", v.BoxOf("jar-add") != null, true);

        // Developer mode's "Fill it up": the Shop opened on it (ShopScreen.FillJar), the profile already full
        player["gemJar"] = Jar(1500, 1);
        v = new ShopView(player, null, "deals", W, H, t, () => T0.AddMilliseconds(t.Now));
        v.OnSquad = (m, a) => { moves.Add(m); call = new TaskCompletionSource<IDictionary<string, object>>(); return call.Task; };
        v.OnOpenChest = r => opened = r;
        v.JarWaits(600); Run(1500);
        Is("filled by a developer: it stands with what it had", (Meter(v) == MeterAt(600), v.BoxOf("jar-open") != null), (true, false));
        v.ShowJarFill(600, 1500); Run(300);
        Is("... it's seen filling", Has("pour-jar"), true);
        Run(8000);
        var jb = v.BoxOf("jar-open");
        Is("... and it's full, in the middle, to open", (Has("pour-jar"), Meter(v) == MeterAt(1500), jb != null && Math.Abs(jb.Value.Cx * 1.0 - W / 2) < 20), (false, true, true));
        opened = null;
        Tap("jar-open"); call.SetResult(FakeSquad("jarClaim", null, T0)); Run(50);
        Is("... opened, it's empty", (opened?.JarGems, Meter(v) == MeterAt(0)), ((double?)1500, true));
        Console.WriteLine(bad == 0 ? "jarflow: all right" : $"jarflow: {bad} wrong");
        return bad == 0 ? 0 : 1;
    }
}
