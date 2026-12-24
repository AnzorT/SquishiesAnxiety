// The start of a Game Park game's video: the park's carousel at rest, the finger on the middle card, its pop
// (Menu/ParkModel.cs), then what the menu puts up while the game is built (MenuScreen.OpenCovered: LaunchLoading;
// OpenUnder: ScreenBones), 30 frames a second, 832 x 384 dp, one SVG each. 1 s before the press, the press at 1.0 s.
//   dotnet run -c Release --project tools/unity/videos -- <game id> <cover|page|wood|none> <out dir>
// -> <out>/p00000.svg ... and <out>/pre.json { frames, gameFrom }: from gameFrom on, p*.svg is see-through and goes over
// the game's own frames, whose first is shown at gameFrom (render.mjs puts them together).
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using SquishSquad.Games.Shared;
using SquishSquad.Menu;
using SquishSquad.Screens;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

static class Program
{
    static string Root => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../../"));
    static string Res(string p) => Path.Combine(Root, "unity/Assets/Resources", p);
    const float W = 832, H = 384;
    static string F(double v) => UiSvg.F(v);
    static string M(Affine m) => $"matrix({F6(m.A)} {F6(m.B)} {F6(m.C)} {F6(m.D)} {F(m.E)} {F(m.F)})";
    static string F6(double v) => v.ToString("0.######", System.Globalization.CultureInfo.InvariantCulture);
    static int _n;
    static string Own(string body) { string p = "p" + (_n++) + "-"; return body.Replace("id=\"", "id=\"" + p).Replace("href=\"#", "href=\"#" + p).Replace("url(#", "url(#" + p); }

    static int Main(string[] a)
    {
        var opts = new JsonSerializerOptions { IncludeFields = true };
        UiFont.ReadJson = n => File.ReadAllText(Res("Fonts/" + n + ".json"));
        UiFont.ParseJson = j => JsonSerializer.Deserialize<UiFontData>(j, opts);
        string id = a[0], kind = a[1], dir = a[2];
        Directory.CreateDirectory(dir);
        var layout = JsonSerializer.Deserialize<ParkLayout>(File.ReadAllText(Res("Park/park.json")), opts);
        int cur = Array.FindIndex(layout.games, g => g.id == id);
        if (cur < 0) { Console.Error.WriteLine("no game " + id); return 1; }
        // the backdrop as Unity places it (MenuView.Build / WithoutSeam)
        string svg;
        using (var gz = new GZipStream(File.OpenRead(Res("Menu/park/sunny-5.svg.bytes")), CompressionMode.Decompress))
        using (var r = new StreamReader(gz)) svg = r.ReadToEnd();
        int seam = svg.LastIndexOf("<g transform=\"translate(1002 396) scale(1.6)\">", StringComparison.Ordinal);
        if (seam > 0) svg = svg.Substring(0, seam) + "</svg>";
        svg = Regex.Replace(svg, "^<svg[^>]*>", $"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 1000 460\" preserveAspectRatio=\"xMidYMax slice\" width=\"{W}\" height=\"{H}\">");
        File.WriteAllText(Path.Combine(dir, "backdrop.svg"), svg);

        const double Dt = 1000.0 / 30, Down = 850, Tap = 1000, Open = Tap + 420;
        double PX = 2340, PY = 1080, k = W / PX;
        var m = new ParkModel(layout, PX, PY, cur, -20000, true);
        var cb = m.CardBounds(); double fx = (cb.x + cb.w / 2) * k, fy = (cb.y + cb.h * 0.62) * k;
        LaunchLoading cover = null; ScreenBones bones = null; bool left = false; double shown = 0;
        int gameFrom = -1, f = 0;
        for (; f < 400; f++)
        {
            double t = f * Dt, c = t - Open;
            _n = 0;
            m.Pressed = t >= Down && t < Tap ? ParkModel.Hit.Play : ParkModel.Hit.None;
            if (t >= Tap && !m.Starting) m.Play(t);
            m.TakePlay(t);
            var sb = new StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{W}\" height=\"{H}\" viewBox=\"0 0 {W} {H}\">");
            bool park = gameFrom < 0 && (c < 0 || (kind == "cover" && c < LaunchLoading.FadeInMs));
            if (park)
            {
                sb.Append($"<image href=\"file://{Path.GetFullPath(Path.Combine(dir, "backdrop.png"))}\" width=\"{W}\" height=\"{H}\"/>");
                sb.Append($"<g transform=\"scale({F6(k)})\">"); Draw(sb, m.Draws(t)); sb.Append("</g>");
                if (t >= Down - 180 && t < Tap + 160)
                {
                    double o = t < Down ? (t - Down + 180) / 180 : t < Tap ? 1 : 1 - (t - Tap) / 160, r = t < Down ? 26 - 8 * o : t < Tap ? 18 : 18 + 14 * (1 - o);
                    sb.Append($"<circle cx=\"{F(fx)}\" cy=\"{F(fy)}\" r=\"{F(r)}\" fill=\"#ffffff\" fill-opacity=\"{F(0.55 * o)}\" stroke=\"#3a2a4a\" stroke-opacity=\"{F(0.55 * o)}\" stroke-width=\"2\"/>");
                }
            }
            if (c >= 0 && kind == "none" && gameFrom < 0) gameFrom = f;
            if (c >= 0 && kind == "cover")
            {
                cover ??= new LaunchLoading(W, H, cur);
                bool ready = c >= 1100;
                shown = ready ? 1 : Math.Max(shown, Math.Min(0.95, c / 1600));
                if (!left) cover.Progress(shown, c);
                if (ready && !left) { left = true; cover.LeaveAt(c); gameFrom = f; }
                foreach (var p in cover.Pieces(c)) Piece(sb, p.Svg, p.Picture, p.W, p.H, p.Opacity, p.Transform, p.Clip);
                if (left && cover.Over(c)) break;
            }
            if (c >= 0 && (kind == "page" || kind == "wood"))
            {
                bones ??= new ScreenBones("hub", kind == "wood" ? Kit.WoodBg(W, H) : Kit.PageBg(W, H), W, H);
                if (c >= 350 && !left) { left = true; bones.Reveal(c); gameFrom = f; }
                if (left && bones.Done(c)) break;
                foreach (var p in bones.Pieces(c)) Piece(sb, p.Svg, null, p.W, p.H, p.Opacity, p.Transform, p.Clip);
            }
            sb.Append("</svg>");
            if (kind == "none" && gameFrom >= 0) break;
            File.WriteAllText(Path.Combine(dir, $"p{f:00000}.svg"), sb.ToString());
        }
        File.WriteAllText(Path.Combine(dir, "pre.json"), $"{{\"frames\":{f},\"gameFrom\":{gameFrom}}}");
        Console.WriteLine($"{id}: {f} frames, the game from {gameFrom}");
        return 0;
    }

    static string Pic(string p) { foreach (var e in new[] { ".png", ".jpg" }) if (File.Exists(Res(p + e))) return "file://" + Res(p + e); return null; }

    static void Piece(StringBuilder sb, string svg, string pic, float w, float h, float op, Affine m, float[] clip)
    {
        if (op <= 0 || (svg == null && pic == null)) return;
        string body = pic != null ? $"<image href=\"{Pic(pic)}\" width=\"{F(w)}\" height=\"{F(h)}\" preserveAspectRatio=\"none\"/>" : Regex.Replace(Own(svg), "href=\"(?!#|file:|data:|http)([^\"]+)\"", mm => Pic(mm.Groups[1].Value) is string q ? $"href=\"{q}\"" : mm.Value);
        string c0 = "", c1 = "";
        if (clip != null) { string cid = "pc" + (_n++); c0 = $"<clipPath id=\"{cid}\"><rect x=\"{F(clip[0])}\" y=\"{F(clip[1])}\" width=\"{F(clip[2])}\" height=\"{F(clip[3])}\" rx=\"{F(clip.Length > 4 ? clip[4] : 0)}\"/></clipPath><g clip-path=\"url(#{cid})\">"; c1 = "</g>"; }
        sb.Append(c0).Append($"<g transform=\"{M(m)}\"{(op < 1 ? $" opacity=\"{F(op)}\"" : "")}>{body}</g>").Append(c1);
    }

    // the carousel's draws (ParkCarousel): pictures of Resources/Park, a card its own layer
    static void Draw(StringBuilder sb, List<ParkModel.Draw> ds)
    {
        foreach (var d in ds)
        {
            if (d.Opacity <= 0 || d.Res.StartsWith("clip:")) continue;
            string style = d.Bright != 1 ? $" style=\"filter:brightness({F(d.Bright)})\"" : "";
            sb.Append($"<g transform=\"{M(d.M)}\" opacity=\"{F(d.Opacity)}\"{style}>");
            if (d.Children != null) Draw(sb, d.Children);
            else
            {
                string img = $"<image href=\"file://{Res("Park/" + d.Res + ".png")}\" width=\"{d.W}\" height=\"{d.H}\" preserveAspectRatio=\"none\"/>";
                if (d.U0 > 0 || d.U1 < 1 || d.V0 > 0 || d.V1 < 1)
                {
                    string cid = "uv" + (_n++);
                    sb.Append($"<clipPath id=\"{cid}\"><rect x=\"{F(d.U0 * d.W)}\" y=\"{F(d.V0 * d.H)}\" width=\"{F((d.U1 - d.U0) * d.W)}\" height=\"{F((d.V1 - d.V0) * d.H)}\"/></clipPath><g clip-path=\"url(#{cid})\">{img}</g>");
                }
                else sb.Append(img);
            }
            sb.Append("</g>");
        }
    }
}
