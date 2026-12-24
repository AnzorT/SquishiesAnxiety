// dotnet tools/unity/shop-test/bin/Release/net8.0/ShopTest.dll card <base.png> <out.png> <title> <desc>
//   A Level Pass reward card's words (Resources/LevelPass/card, 540 x 497 px: the page's .sq-it at 2.748 px a pu): its
//   title in the page's white lettering (ft(title, 'white', 15): Kit.Lettering, RoyalLettering's port) and its line (.d:
//   Nunito 700 11 pu, #fff6e2, its 1 pu brown shadow), drawn on white (<out>-w.png) and on black (<out>-b.png): their
//   difference gives the words' alpha, to lay them on a picture of the card's panel, tag and art (`base`, for its size).
//   For a card the web page doesn't have (2026-12-16: Cribfluf, level 2's, for the first-run tutorial).
using System;
using System.IO;
using SquishSquad.Screens;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;

static partial class Program
{
    static int Card(string basePng, string outPng, string title, string desc)
    {
        const float K = 1080f / 393, CW = 540, CH = 497;
        var (bw, bh, _) = Png.Read(basePng);
        foreach (var bg in new[] { "w", "b" })
        {
        var s = new UiSvg(CW, CH);
        if (bg == "b") s.Raw($"<rect x=\"0\" y=\"0\" width=\"{CW}\" height=\"{CH}\" fill=\"#000000\"/>");
        float size = 15 * K;
        var (lw, lh) = Kit.LetteringSize(title, size);
        Kit.Lettering(s, title, "white", size, (CW - lw) / 2, 312);
        var st = Kit.T(Kit.Body, 11 * K, "#fff6e2", 0.5f * K, 11 * 1.25f * K, new[] { new Shadow("#6b4426", 0, K, 0) });
        var flow = new TextFlow(desc, st, 0.5f);
        float maxW = (196 - 16 - 16) * K;
        var (dw, dh) = flow.Measure(maxW);
        flow.Draw(s, (CW - dw) / 2, 312 + lh + 5, dw);
        var px = Draw(s.Markup, (int)CW, (int)CH);
        var path = outPng.Substring(0, outPng.Length - 4) + "-" + bg + ".png";
        Png.Write(path, (int)CW, (int)CH, px);
        Console.WriteLine($"{path} (base {bw} x {bh}; title {lw} x {lh}; line {dw} x {dh})");
        }
        return 0;
    }
}
