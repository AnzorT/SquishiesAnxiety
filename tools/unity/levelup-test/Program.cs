// The level looks (unity/Assets/Scripts/Menu/LevelLooks.cs) and the LEVEL UP screen (unity/Assets/Scripts/Screens/
// LevelUp/LevelUpView.cs), drawn from the Unity code with the reference rasteriser (tools/unity/vector-test), outside
// Unity. Only .NET 10 here: build with -p:TargetFramework=net10.0.
//
//   dotnet run -c Release --project tools/unity/levelup-test -- crests <out.png> [muted]
//       all 50 crests on one sheet (10 x 5), each with its number and its look's name; `muted`: as a level not reached
//       yet is drawn; the sheet's SVG next to it (<out>.svg, for Chrome)
//   dotnet run -c Release --project tools/unity/levelup-test -- frames <dir> <from> <to> <ms> [ms ...] [drag:ms:dx]
//       the LEVEL UP screen for going from level <from> to <to>, at each moment on its clock (16 ms frames), each to
//       <dir>/levelup-<from>-<to>-<ms>.png (832 x 384 dp at 2x); drag:ms:dx drags its unlocked row dx dp at ms
//   dotnet run -c Release --project tools/unity/levelup-test -- serve [port]
//       the LEVEL UP screen live in Chrome at http://localhost:8090/, run by this code (Serve.cs, web.html)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using SquishSquad.Menu;
using SquishSquad.Screens;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

static partial class Program
{
    static string Root => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../../"));
    public static string Res(string p) => Path.Combine(Root, "unity/Assets/Resources", p);

    static int Main(string[] args)
    {
        var opts = new JsonSerializerOptions { IncludeFields = true };
        UiFont.ReadJson = n => File.ReadAllText(Res("Fonts/" + n + ".json"));
        UiFont.ParseJson = j => JsonSerializer.Deserialize<UiFontData>(j, opts);
        Roster.ReadText = n => File.Exists(Res(n + ".json")) ? File.ReadAllText(Res(n + ".json")) : File.Exists(Res(n + ".xml")) ? File.ReadAllText(Res(n + ".xml")) : null;
        string mode = args.Length > 0 ? args[0] : "crests";
        if (mode == "crests") return Crests(args.Length > 1 ? args[1] : "crests.png", args.Contains("muted"));
        if (mode == "frames") return Frames(args[1], int.Parse(args[2], CultureInfo.InvariantCulture), int.Parse(args[3], CultureInfo.InvariantCulture), args.Skip(4).ToArray());
        if (mode == "cards") return Cards();
        if (mode == "check") return Check();
        if (mode == "parkrow") return ParkRow(args[1], int.Parse(args[2]), args[3]);
        if (mode == "parklock") return ParkLocks(args[1]);
        if (mode == "serve") return Serve(args.Length > 1 ? int.Parse(args[1], CultureInfo.InvariantCulture) : 8090);
        Console.WriteLine("crests <out.png> [muted] | frames <dir> <from> <to> <ms...> | serve [port] | cards | check | parklock <out.png>");
        return 1;
    }

    static int Crests(string outPng, bool muted)
    {
        var svg = CrestSheet(muted);
        File.WriteAllText(Path.ChangeExtension(outPng, ".svg"), svg);
        int W = (int)(1500 * 2), H = (int)(750 * 2);
        Png.Write(outPng, W, H, Draw(svg, W, H));
        Console.WriteLine($"{outPng}: {W} x {H}");
        if (ReferenceRaster.Unsupported.Count > 0) Console.WriteLine("unsupported: " + string.Join(", ", ReferenceRaster.Unsupported));
        return 0;
    }

    /// <summary>All 50 crests on one sheet (10 x 5 cells of 150 dp: 1500 x 750), each with its number and look's name.</summary>
    static string CrestSheet(bool muted)
    {
        const int cols = 10, rows = 5;
        const float cell = 150, k = 1.1f;
        var s = new UiSvg(cols * cell, rows * cell);
        s.Box(0, 0, s.W, s.H, new BoxStyle { Background = "#c98f55" });
        var label = new TextStyle { Font = "Fredoka_600SemiBold", Size = 11, Color = "#fff6e2" };
        for (int lv = 1; lv <= LevelLooks.Count; lv++)
        {
            int i = lv - 1;
            float x = (i % cols) * cell, y = (i / cols) * cell;
            s.Open($"transform=\"translate({UiSvg.F(x + (cell - 120 * k) / 2)} {UiSvg.F(y + 8)}) scale({UiSvg.F(k)})\"");
            LevelLooks.Draw(s, lv, LevelLooks.Parts.All, muted);
            s.Close();
            string name = lv + " " + LevelLooks.Name(lv);
            s.Text(name, x, y + cell - 22, label, cell, 0.5f);
        }
        return s.Markup;
    }

    // ---- drawing (as tools/unity/screens-test) ----------------------------------------------------------------------
    static readonly Dictionary<string, (int, int, float[])> Images = new Dictionary<string, (int, int, float[])>();
    public static (int, int, float[]) LoadImage(string href)
    {
        if (Images.TryGetValue(href, out var c)) return c;
        // a Resources picture: <path>.png, or a picture kept as bytes (<path>.bytes: the path already ends in .png)
        var f = File.Exists(Res(href + ".png")) ? Res(href + ".png") : File.Exists(Res(href + ".bytes")) ? Res(href + ".bytes") : null;
        if (f == null) return (0, 0, null);
        var (w, h, rgba) = Png.Read(f);
        var px = new float[w * h * 4];
        for (int i = 0; i < px.Length; i++) px[i] = rgba[i] / 255f;
        return Images[href] = (w, h, px);
    }

    public static byte[] Draw(string svg, int w, int h)
    {
        ReferenceRaster.LoadImage = LoadImage;
        var scene = SvgScene.Compile(SvgMarkup.Parse(svg), w, h, Affine.Identity, href => { var i = LoadImage(href); return i.Item3 == null ? ((int, int)?)null : (i.Item1, i.Item2); });
        return ReferenceRaster.Resolve(ReferenceRaster.Render(scene, w, h, 2), 2, w, h);
    }
}
