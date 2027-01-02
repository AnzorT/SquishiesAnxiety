// dotnet run -c Release --project tools/unity/squish-test -- playshot <out.png>
// One mid-play frame: the HUD as it is after the first touch (hints gone, coins earned) composed like HudTest, with the
// stage's toy (Mittens, mid-squish) drawn by the CPU reference (SquishShade.Render) into the stage's box. The toy is
// drawn over black and over white to recover its coverage, then laid over the HUD.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using SquishSquad.Backend;
using SquishSquad.Games.Squish;
using SquishSquad.Ui;
using SquishSquad.Vector;

static class PlayShot
{
    static string X(string n) => File.ReadAllText(Program.Res("Squish/hud/" + n + ".xml"));
    static readonly Dictionary<string, (int, int, float[])> Images = new Dictionary<string, (int, int, float[])>();
    static (int, int, float[]) Load(string href)
    {
        if (Images.TryGetValue(href, out var c)) return c;
        var f = Program.Res(href + ".png");
        if (!File.Exists(f)) return (0, 0, null);
        var (w, h, rgba) = Png.Read(f);
        var px = new float[w * h * 4];
        for (int i = 0; i < px.Length; i++) px[i] = rgba[i] / 255f;
        return Images[href] = (w, h, px);
    }

    /// <summary>The HUD over the stage (2026-12-15): back, the coins' plaque, the gear, the boosts' column (none at level 1: `boosts` false), the running one's plaque.</summary>
    public static void Hud(StringBuilder sb, SquishLayout L, bool twoD, double coins, int boostOn = -1, bool boosts = true)
    {
        string N(string svg, HudBox b) => SquishHudArt.Nest(svg, b.X, b.Y, "");
        sb.Append(N(X("back"), L.Back));
        sb.Append(N(SquishPlayArt.Pill(coins, out _), L.Pill));
        sb.Append(N(SquishPlayArt.Coin(SquishPlayArt.CoinSize), L.PillCoin));
        sb.Append(N(X("gear"), L.Gear));
        sb.Append(N(X("gear-glyph"), L.GearGlyph));
        if (!boosts) return;
        for (int i = 0; i < 3; i++)
        {
            sb.Append($"<g opacity=\"{(boostOn >= 0 && i != boostOn ? "0.55" : "1")}\">");
            const float gp = SquishPlayArt.GlowPad; var ab = L.Ads[i];
            if (i == boostOn) sb.Append(N(SquishPlayArt.AdGlow(ab.W, ab.H), new HudBox(ab.X - gp, ab.Y - gp, 0, 0)));
            sb.Append(N(SquishPlayArt.AdButton(SquishPlayArt.AdLook(SquishPlayArt.AdLabel(i))), ab));
            var t = L.AdTvs[i];
            sb.Append($"<g transform=\"rotate({(i - 1) * 7} {t.X + t.W / 2} {t.Y + t.H / 2})\">" + N(SquishPlayArt.Tv(t.W), t) + "</g></g>");
        }
        if (boostOn < 0) return;
        sb.Append(N(SquishPlayArt.Timer(boostOn), L.Timer));
        sb.Append(N(SquishPlayArt.Time(47), L.TimerLeft));
    }

    public static int Run(string outPng)
    {
        var opts = new JsonSerializerOptions { IncludeFields = true };
        UiFont.ReadJson = n => File.ReadAllText(Program.Res("Fonts/" + n + ".json"));
        UiFont.ParseJson = j => JsonSerializer.Deserialize<UiFontData>(j, opts);
        SquishHudArt.Xml = X;
        var hud = (IDictionary<string, object>)Json.Parse(File.ReadAllText(Program.Res("Squish/hud.json")));
        var L = new SquishLayout(832, 384, hud);
        string N(string svg, HudBox b) => SquishHudArt.Nest(svg, b.X, b.Y, "");
        var sb = new StringBuilder("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"832\" height=\"384\" viewBox=\"0 0 832 384\">");
        sb.Append(N(X("sky"), new HudBox(0, 0, 832, 384)));
        Hud(sb, L, false, 1252);
        sb.Append("</svg>");
        const int W = 2340, H = 1080;
        ReferenceRaster.LoadImage = Load;
        var scene = SvgScene.Compile(SvgMarkup.Parse(sb.ToString()), W, H, Affine.Identity, href => { var i = Load(href); return i.Item3 == null ? ((int, int)?)null : (i.Item1, i.Item2); });
        var screen = ReferenceRaster.Resolve(ReferenceRaster.Render(scene, W, H, 2), 2, W, H);

        // the toy: Mittens on the middle stage, pressed and held for a moment
        var moves = ToyTest.Moves();
        var toy = SquishToy.MakeCard(moves.TryGetValue("1", out var cd) ? cd : null, 1, 0.37, 0.2);
        var (tw, th, trgba) = Png.Read(Program.Res("Squish/cards/mittens.png.bytes"));
        var tex = new SquishShade.Tex { W = tw, H = th, Rgba = trgba };
        double dt = 1000.0 / 60, now = 0;
        for (int f = 0; f < 60; f++) { now += dt; toy.Tick(f == 0 ? 0 : dt / 1000, now); }
        toy.PointerDown(0.12, 0.05);
        for (int f = 0; f < 24; f++) { now += dt; toy.Tick(dt / 1000, now); }
        double k = W / 832.0;
        int sp = (int)Math.Round(L.Stage.W * k), sx0 = (int)Math.Round(L.Stage.X * k), sy0 = (int)Math.Round(L.Stage.Y * k);
        var onBlack = SquishShade.Render(toy, tex, sp, 2, new byte[] { 0, 0, 0 });
        var onWhite = SquishShade.Render(toy, tex, sp, 2, new byte[] { 255, 255, 255 });
        for (int y = 0; y < sp; y++)
            for (int x = 0; x < sp; x++)
            {
                int X0 = sx0 + x, Y0 = sy0 + y;
                if (X0 < 0 || Y0 < 0 || X0 >= W || Y0 >= H) continue;
                int i = (y * sp + x) * 4, o = (Y0 * W + X0) * 4;
                double a = 1 - ((onWhite[i] - onBlack[i]) + (onWhite[i + 1] - onBlack[i + 1]) + (onWhite[i + 2] - onBlack[i + 2])) / (3 * 255.0);
                a = Math.Max(0, Math.Min(1, a));
                for (int c = 0; c < 3; c++) screen[o + c] = (byte)Math.Max(0, Math.Min(255, Math.Round(onBlack[i + c] + (1 - a) * screen[o + c])));
            }
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outPng)));
        Png.Write(outPng, W, H, screen);
        Console.WriteLine($"stage {sp}px at {sx0},{sy0}; presses {toy.UniformCount}");
        return 0;
    }
}
