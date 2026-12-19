// Scenes for the games' cards drawn from the game itself (2026-12-19, the user: the cards made from AI pictures remade
// from the actual in-game look, no HUD): the game's own background and layout, its creature drawn by the compiled rig
// (Creatures/Js) driven as the game drives it, written as one SVG; render.mjs draws it at the card's size. Not part of
// the app: it only makes pictures.
//   dotnet run -c Release --project tools/unity/card-scenes -- squish <dir> [key] [x,y] [ms,ms...] [tip x,y]
//   node tools/unity/card-scenes/render.mjs <dir>/squish-<ms>.svg <out.png> --size 2536,1430
// The Game Park's Stress Squish card (its defaults): squish <dir>, then render.mjs <dir>/squish-1000.svg.
//
// squish: Stress Squish's 2D mode (Games/Squish/SquishTime.cs) on a screen of the card's shape (681 x 384 dp, the
// window's 1268 x 715): the cozy playroom as it draws it (BuildHud's 2D "sky": Squishdoku's Rooms.Svg living / day,
// full), the creature's rig mounted, told to follow the finger and to play "happy" (MountRig), then a finger put down
// on it at x, y of its 0-100 box and held still (CreatureTouch.Down: the rig's pointerdown, no moves while it stays put;
// held 170 ms it plays that spot's hold & squish, the dent under the finger): default the top of the head, 1000 ms in
// (hold_head: squashed flat, eyes squeezed shut, the paws up pushing at the finger). HOW TO PLAY's finger
// (HowToArt.Hand, as SquishHowTo draws it, as big to the creature as there) with its tip at `tip` on the box (default
// the spot; the head's default 50,40: the finger stays where it went down and the head squashes down away from it, so
// the tip is drawn on the head where it is in that frame), pointing down at it (HAND_DEG, default 195). No HUD: no
// plaque, back orb, gear, "?", boosts, ripples or coins. The creature is the game's CreatureFit box moved and scaled so
// the card's title (its top ~22 %) stays clear: its rest top at TOP_AT of the height (default 0.2), its feet at FEET_AT
// (0.955), on the playroom's floor. <dir>/squish-<ms>.svg for each `ms` after the finger went down.
// Switches (environment): TOP_AT, FEET_AT, ACROSS_AT (its middle across, 0.5), HAND (the finger's size to the
// creature's width, 30/70), HAND_DEG, HAND_TAP=1 (the finger's tap rings), IDLE_MS (from the mount to the press, 3500),
// ROOM_W (the room as a screen that wide draws it, its middle shown: 856 = the team's phone, the picture filling it).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using SquishSquad.Backend;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Squish;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;

static class Program
{
    static string Here([System.Runtime.CompilerServices.CallerFilePath] string f = "") => Path.GetDirectoryName(f);
    static readonly string Repo = Path.GetFullPath(Path.Combine(Here(), "../../.."));
    static string Res(string p) => Path.Combine(Repo, "unity/Assets/Resources", p);
    static string F(double v) => UiSvg.F(v);
    static double Env(string name, double dflt) => double.TryParse(Environment.GetEnvironmentVariable(name), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : dflt;

    static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture; CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        var opts = new System.Text.Json.JsonSerializerOptions { IncludeFields = true };
        UiFont.ReadJson = n => File.ReadAllText(Res("Fonts/" + n + ".json"));
        UiFont.ParseJson = j => System.Text.Json.JsonSerializer.Deserialize<UiFontData>(j, opts);
        switch (args.Length > 0 ? args[0] : "")
        {
            case "squish":
            {
                var spot = args.Length > 3 ? Pair(args[3]) : (50, 22);
                var tip = args.Length > 5 ? Pair(args[5]) : args.Length > 3 ? spot : (50, 40);
                return RigThread.Run(() => Squish(args[1], args.Length > 2 ? args[2] : "mittens", spot,
                    args.Length > 4 ? Array.ConvertAll(args[4].Split(','), s => double.Parse(s, CultureInfo.InvariantCulture)) : new[] { 1000.0 }, tip));
            }
        }
        Console.WriteLine("usage: squish <dir> [key] [x,y] [ms,ms...] [tip x,y]");
        return 2;
    }

    static (double, double) Pair(string s) { var a = s.Split(','); return (double.Parse(a[0], CultureInfo.InvariantCulture), double.Parse(a[1], CultureInfo.InvariantCulture)); }

    static void BootRig()
    {
        using (var gz = new System.IO.Compression.GZipStream(File.OpenRead(Res("Rig/files.bytes")), System.IO.Compression.CompressionMode.Decompress))
        {
            var bundle = System.Text.Json.Nodes.JsonNode.Parse(gz).AsObject();
            if (!RigHost.Boot(p => bundle.TryGetPropertyValue(p, out var v) && v != null ? v.GetValue<string>() : null)) throw new Exception(string.Join("\n", RigHost.BootErrors));
        }
        RigHost.Unguard();   // (as NativeRig.Boot: Unity holds rigs itself)
    }

    // the one clock, as NativeRig steps it at 60 fps
    const double Step = 1000.0 / 60;
    static void Run(double ms) { for (double t = 0; t < ms - 1e-6; t += Step) RigHost.Frame(Math.Min(Step, ms - t)); }

    // ---- Stress Squish (2D) ------------------------------------------------------------------------------------------------
    static int Squish(string dir, string key, (double x, double y) spot, double[] times, (double x, double y) tip)
    {
        Directory.CreateDirectory(dir);
        float H = 384, W = (float)Math.Round(H * 1268.0 / 715);   // (the card window's shape, at the app's 384 dp height)
        var L = new SquishLayout(W, H, (IDictionary<string, object>)Json.Parse(File.ReadAllText(Res("Squish/hud.json"))));
        var fit = SquishFit.Of(key);
        var game = L.CreatureFit(fit.Top, fit.Bottom);   // (the game's box: MountRig)
        // the card's: the creature from TopAt to FeetAt of the height (its rest top and bottom), centred across at AcrossAt
        double topAt = Env("TOP_AT", 0.2), feetAt = Env("FEET_AT", 0.955), across = Env("ACROSS_AT", 0.5);
        double cs = (feetAt - topAt) * H * 100 / (fit.Bottom - fit.Top);
        double bx = W * across - cs / 2, by = feetAt * H - fit.Bottom / 100 * cs;
        Console.WriteLine($"screen {W} x {H} dp; the game's creature box {F(game.X)},{F(game.Y)} {F(game.W)} (its top {F(game.Y + fit.Top / 100 * game.W)}, feet {F(game.Y + fit.Bottom / 100 * game.W)}); the card's {F(bx)},{F(by)} {F(cs)} ({F(cs / game.W)} x)");

        // HOW TO PLAY's finger as big to the creature as there (SquishHowTo's RubPic: 30 to a squishy 70 wide)
        float hand = (float)(Env("HAND", 30.0 / 70) * cs * (fit.Bottom - fit.Top) / 100 / HowToArt.ArOf(key));

        BootRig();
        int id = RigHost.Mount(key);
        RigHost.Native("follow", id, true);   // (rig.Follow(true): the squish follows the hand, no spinning)
        RigHost.Play(id, "happy");            // (_live.Play("happy") as it's mounted)
        Run(Env("IDLE_MS", 3500));            // (he's done his happy hop, standing: the player's finger comes)
        RigHost.Native("pointer", id, "pointerdown", spot.x, spot.y);   // (CreatureTouch.Down; a finger held still sends no moves)
        double at = 0;
        Array.Sort(times);
        foreach (var t in times)
        {
            Run(t - at); at = t;
            string state = Rt.ToStr(RigHost.Native("state", id));
            int hold = RigHost.HoldState(id);
            var svg = Scene(W, H, RigHost.Svg(id), bx, by, cs, tip, hand);
            var f = Path.Combine(dir, $"squish-{t:0}.svg");
            File.WriteAllText(f, svg);
            Console.WriteLine($"{t,6:0} ms: {state} (hold {hold}) -> {f}");
        }
        return 0;
    }

    // the playroom, the creature in its box, the finger's tip at the spot (on the box)
    static string Scene(float W, float H, string creature, double bx, double by, double cs, (double x, double y) tip, float size)
    {
        var sb = new StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"{F(W)}\" height=\"{F(H)}\" viewBox=\"0 0 {F(W)} {F(H)}\">");
        // the playroom (BuildHud's "sky" in 2D: Rooms.Svg("living", "day", w, h, true)), its pictures from Resources
        // (ROOM_W: the room as a screen that wide draws it, its middle W shown: 856, the team's phone held sideways, draws
        // it filling the screen; at the card's 681 it's drawn from the top with its floor repeated below)
        double rw = Env("ROOM_W", W);
        var room = SquishSquad.Games.Squishdoku.Rooms.Svg("living", "day", rw, H, true);
        room = Regex.Replace(room, "href=\"(Squishdoku/rooms/[^\"]+)\"", m => $"href=\"{new Uri(Res(m.Groups[1].Value + ".png")).AbsoluteUri}\"");
        sb.Append(Nest(room, "room-", (W - rw) / 2, 0));
        // the creature: its 0-100 box at (bx, by), cs across (CreatureView: the box given to Create)
        int a0 = creature.IndexOf('>') + 1, b0 = creature.LastIndexOf("</svg>", StringComparison.Ordinal);
        var vbm = Regex.Match(creature.Substring(0, a0), "viewBox=\"([^\"]+)\"");
        var inner = creature.Substring(a0, b0 - a0).Replace("href=\"grain\"", "href=\"grain1024.png\"");
        sb.Append($"<svg x=\"{F(bx)}\" y=\"{F(by)}\" width=\"{F(cs)}\" height=\"{F(cs)}\" viewBox=\"{(vbm.Success ? vbm.Groups[1].Value : "0 0 100 100")}\" overflow=\"visible\">{inner}</svg>");
        // HOW TO PLAY's finger (SquishHowTo's RubPic: HowToArt.Hand), its tip at `tip` on the box, pointing down at it
        double fx = bx + tip.x / 100 * cs, fy = by + tip.y / 100 * cs;
        float deg = (float)Env("HAND_DEG", 195);
        var hand = new UiSvg(W, H);
        HowToArt.Hand(hand, (float)fx, (float)fy, size, deg, Environment.GetEnvironmentVariable("HAND_TAP") == "1");
        sb.Append(Nest(hand.Markup, "hand-", 0, 0));
        return sb.Append("</svg>").ToString();
    }

    static string Nest(string svg, string prefix, double x, double y)
    {
        int a = svg.IndexOf('>') + 1;
        var inner = svg.Substring(a, svg.LastIndexOf("</svg>", StringComparison.Ordinal) - a);
        inner = inner.Replace("id=\"", "id=\"" + prefix).Replace("href=\"#", "href=\"#" + prefix).Replace("url(#", "url(#" + prefix);
        return $"<g transform=\"translate({F(x)} {F(y)})\">{inner}</g>";
    }
}
