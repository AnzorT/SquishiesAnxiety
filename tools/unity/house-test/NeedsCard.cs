// `needscard` (2026-12-08): the picked squishy's needs card (House/HouseNeedsCard.cs) drawn to PNGs on the crib's floor
// colour, at the A15's scale (2.75 px a frame px), for a look before a build: full, mixed, low, empty, a long name.
//   dotnet run -c Release --project tools/unity/house-test -- needscard [outDir]
using System;
using System.IO;
using SquishSquad.House;
using SquishSquad.Ui;
using SquishSquad.Vector;

static partial class Program
{
    static int NeedsCardShots(string outDir)
    {
        var opts = new System.Text.Json.JsonSerializerOptions { IncludeFields = true };
        UiFont.ReadJson = n => File.ReadAllText(Path.Combine(Repo, "unity/Assets/Resources/Fonts", n + ".json"));
        UiFont.ParseJson = j => System.Text.Json.JsonSerializer.Deserialize<UiFontData>(j, opts);
        SvgText.Install();
        Directory.CreateDirectory(outDir);
        var cases = new (string file, string name, int h, int c, int e)[]
        {
            ("full", "Bao", 100, 100, 100), ("mixed", "Mittens", 72, 45, 18), ("low", "Frybo", 12, 28, 5),
            ("empty", "Bubbles", 0, 0, 0), ("long", "Duchess Fluffington the Third", 61, 30, 29),
        };
        const double k = 2.75; float m = HouseNeedsCard.Margin + 6, W = HouseNeedsCard.W, H = HouseNeedsCard.H;
        foreach (var (file, name, h, c, e) in cases)
        {
            string card = HouseNeedsCard.Svg(name, h, c, e);
            int open = card.IndexOf('>'), close = card.LastIndexOf("</svg>", StringComparison.Ordinal);
            string page = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{UiSvg.F(W + 2 * m)}\" height=\"{UiSvg.F(H + 2 * m)}\" viewBox=\"{UiSvg.F(-m)} {UiSvg.F(-m)} {UiSvg.F(W + 2 * m)} {UiSvg.F(H + 2 * m)}\">"
                + $"<rect x=\"{UiSvg.F(-m)}\" y=\"{UiSvg.F(-m)}\" width=\"{UiSvg.F(W + 2 * m)}\" height=\"{UiSvg.F(H + 2 * m)}\" fill=\"#f3ebdd\"/>"
                + card.Substring(open + 1, close - open - 1) + "</svg>";
            int pw = (int)Math.Ceiling((W + 2 * m) * k), ph = (int)Math.Ceiling((H + 2 * m) * k);
            var scene = SvgScene.Compile(SvgMarkup.Parse(page), pw, ph);
            string png = Path.Combine(outDir, "needscard-" + file + ".png");
            Png.Write(png, pw, ph, ReferenceRaster.Resolve(ReferenceRaster.Render(scene, pw, ph, 2), 2, pw, ph));
            Console.WriteLine("drawn " + png + " (" + card.Length + " chars)");
        }
        return 0;
    }
}
