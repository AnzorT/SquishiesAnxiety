// "NEW GAME UNLOCKED!" (unity/Assets/Scripts/Screens/Unlock/UnlockView.cs) outside Unity, from the Unity code itself: the
// reveal's frames drawn with the reference rasteriser (tools/unity/vector-test), or run live in Chrome. Only .NET 10 here:
// build with -p:TargetFramework=net10.0.
//
//   dotnet run -c Release --project tools/unity/unlock-test -p:TargetFramework=net10.0 -- frames <dir> <case> <ms> [ms ...] [later:ms] [play:ms]
//       the reveal for <case> at each moment on its clock (16 ms frames), each to <dir>/unlock-<case>-<ms>.png (832 x 384
//       dp at 2x, over the case's room picture); later:ms / play:ms press LATER / PLAY NOW at ms
//   dotnet run -c Release --project tools/unity/unlock-test -p:TargetFramework=net10.0 -- serve [port]
//       the reveal live in Chrome at http://localhost:8091/ (Serve.cs, web.html)
//   dotnet run -c Release --project tools/unity/unlock-test -p:TargetFramework=net10.0 -- alloc <case>
//       the bytes a frame allocates once it's up (should be 0: OPTIMIZATION.md "Nothing allocated every frame")
// Cases (as the house makes them: House/HouseUnlocks.Info): bed (the first bed: Shh! Sleepover), hoop (the Basketball
// Hoop: Hoop Shot, Bounce Dunk and Hoop Climb), slide (a slide: Slide & Splash), pong (the ping-pong table), noplay
// (one card, no PLAY button), nofly (bed, no button to fly into).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using SquishSquad.Games.Yard.View;
using SquishSquad.Screens;
using SquishSquad.Ui;
using SquishSquad.Vector;

static partial class Program
{
    static string Root => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../../"));
    public static string Res(string p) => Path.Combine(Root, "unity/Assets/Resources", p);
    const float SW = 832, SH = 384;

    static int Main(string[] args)
    {
        var opts = new JsonSerializerOptions { IncludeFields = true };
        UiFont.ReadJson = n => File.ReadAllText(Res("Fonts/" + n + ".json"));
        UiFont.ParseJson = j => JsonSerializer.Deserialize<UiFontData>(j, opts);
        string mode = args.Length > 0 ? args[0] : "serve";
        if (mode == "frames") return Frames(args[1], args[2], args.Skip(3).ToArray());
        if (mode == "seq") return Seq(args[1], args[2], args[3], double.Parse(args[4], CultureInfo.InvariantCulture), double.Parse(args[5], CultureInfo.InvariantCulture), args.Skip(6).ToArray());
        if (mode == "serve") return Serve(args.Length > 1 ? int.Parse(args[1], CultureInfo.InvariantCulture) : 8091);
        if (mode == "designs") return Designs(args[1]);
        if (mode == "alloc") return Alloc(args.Length > 1 ? args[1] : "hoop");
        Console.WriteLine("frames <dir> <case> <ms...> | serve [port] | alloc <case>");
        return 1;
    }

    static YardPageLayout _yard;
    static YardPageLayout Yard => _yard ??= JsonSerializer.Deserialize<YardPageLayout>(File.ReadAllText(Res("Yard/page/yardpage.json")), new JsonSerializerOptions { IncludeFields = true });

    /// <summary>The reveal for a case, as House/HouseUnlocks.Info makes it (its names and lines), the cards flying into the
    /// room's games button (top right: where the house draws BEDROOM GAMES / YARD GAMES on the A15).</summary>
    public static UnlockInfo Case(string name, float w, float h)
    {
        UnlockCard C(string key, string title) => new UnlockCard { Name = title, Poster = UnlockPosters.For(key, Yard) };
        var i = new UnlockInfo();
        switch (name)
        {
            case "hoop":
                i.Cards.Add(C("hoop", "Hoop Shot")); i.Cards.Add(C("dunk", "Bounce Dunk")); i.Cards.Add(C("climb", "Hoop Climb"));
                i.Because = "You bought the Basketball Hoop!"; i.Where = "Play them in YARD GAMES"; break;
            case "slide": i.Cards.Add(C("slide", "Slide & Splash")); i.Because = "You bought the Wooden Slide!"; i.Where = "Play it in YARD GAMES"; break;
            case "pong": i.Cards.Add(C("pong", "Ping-Pong")); i.Because = "You bought the Ping-Pong Table!"; i.Where = "Play it in YARD GAMES"; break;
            // (tutorial step 5: the fridge bought; the skip's gifts, a tub and a bed: HouseScreen.RevealGame's Why)
            case "fridge": i.Cards.Add(C("feed", "Feed the Squad")); i.Because = "You bought the Mini Fridge!"; i.Where = "Play it in FEED SQUAD"; break;
            case "tub": i.Cards.Add(C("bath", "Bubble Scrub")); i.Because = "You bought the Clawfoot Tub!"; i.Where = "Play it in BATHROOM GAMES"; break;
            case "tubgift": i.Cards.Add(C("bath", "Bubble Scrub")); i.Because = "A gift: a bathtub for your bathroom!"; i.Where = "Play it in BATHROOM GAMES"; break;
            case "bed": i.Cards.Add(C("sleepover", "Shh! Sleepover")); i.Because = "You bought the Foam Mattress!"; i.Where = "Play it in BEDROOM GAMES"; break;
            case "bedgift": i.Cards.Add(C("sleepover", "Shh! Sleepover")); i.Because = "A gift: a bed for your bedroom!"; i.Where = "Play it in BEDROOM GAMES"; break;
            case "noplay": i.Cards.Add(C("sleepover", "Shh! Sleepover")); i.Play = null; i.Later = "OK!"; i.Where = "Play it in BEDROOM GAMES"; break;
            default: i.Cards.Add(C("sleepover", "Shh! Sleepover")); i.Because = "You bought the Starry Bunk Bed!"; i.Where = "Play it in BEDROOM GAMES"; break;
        }
        if (name != "nofly") { i.TargetX = w - 22 - 60; i.TargetY = 14 + 15; }   // (the games button's middle, ~120 x 30 dp at the top right)
        return i;
    }

    /// <summary>The room picture under a case (what the house shows there).</summary>
    public static string Backdrop(string name) => name == "hoop" || name == "slide" || name == "pong" ? "Yard/page/bg.jpg" : "Sleep/room";

    // ---- drawing (as tools/unity/levelup-test) ----------------------------------------------------------------------
    static readonly Dictionary<string, (int, int, float[])> Images = new Dictionary<string, (int, int, float[])>();
    public static (int, int, float[]) LoadImage(string href)
    {
        if (Images.TryGetValue(href, out var c)) return c;
        // (only where Resources.Load<Texture2D> / <TextAsset>(href) finds it in Unity: a picture asset, or one kept as .bytes;
        //  2026-12-08: this also tried href + ".png.bytes", and the yard posters showed here while Unity found nothing)
        var f = new[] { Res(href + ".png"), Res(href + ".bytes") }.FirstOrDefault(p => File.Exists(p) && IsPng(p));
        if (f == null) { Console.Error.WriteLine("MISSING picture (Unity would find nothing either): " + href); return Images[href] = (0, 0, null); }
        var (w, h, rgba) = Png.Read(f);
        var px = new float[w * h * 4];
        for (int i = 0; i < px.Length; i++) px[i] = rgba[i] / 255f;
        return Images[href] = (w, h, px);
    }

    // (a JPEG isn't drawn here: the reference rasteriser reads PNGs only)
    static bool IsPng(string f) { using var s = File.OpenRead(f); var b = new byte[4]; return s.Read(b, 0, 4) == 4 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47; }

    public static byte[] Draw(string svg, int w, int h)
    {
        ReferenceRaster.LoadImage = LoadImage;
        var scene = SvgScene.Compile(SvgMarkup.Parse(svg), w, h, Affine.Identity, href => { var i = LoadImage(href); return i.Item3 == null ? ((int, int)?)null : (i.Item1, i.Item2); });
        return ReferenceRaster.Resolve(ReferenceRaster.Render(scene, w, h, 2), 2, w, h);
    }
}
