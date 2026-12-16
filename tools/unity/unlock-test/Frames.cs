// frames and alloc (see Program.cs).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using SquishSquad.Anim;
using SquishSquad.Screens;
using SquishSquad.Ui.Screens;

static partial class Program
{
    static int Frames(string dir, string name, string[] moments)
    {
        Directory.CreateDirectory(dir);
        var t = new Ticker(0);
        Ticker.Default = t;
        var view = new UnlockView(Case(name, SW, SH), SW, SH, t);
        string done = null;
        view.OnDone = play => done = play ? "play" : "later";
        var events = moments.Select(m => m.Contains(':') ? (ms: double.Parse(m.Split(':')[1], CultureInfo.InvariantCulture), act: m.Split(':')[0]) : (ms: double.Parse(m, CultureInfo.InvariantCulture), act: (string)null))
            .OrderBy(e => e.ms).ToList();
        foreach (var (ms, act) in events)
        {
            while (t.Now < ms) { t.Tick(Math.Min(t.Now + 16, ms)); view.Pieces(); }
            if (act != null)
            {
                var (x, y) = view.ButtonMid(act);
                view.Down(x, y); t.Tick(t.Now + 16); view.Pieces(); view.Up(x, y);
                continue;
            }
            var svg = Compose(view.Pieces(), SW, SH, false);
            var png = Path.Combine(dir, $"unlock-{name}-{ms}.png");
            File.WriteAllText(Path.ChangeExtension(png, ".svg"), svg);
            Png.Write(png, (int)SW * 2, (int)SH * 2, Draw(svg, (int)SW * 2, (int)SH * 2));
            Console.WriteLine(png + (done != null ? "  (done: " + done + ")" : ""));
        }
        return 0;
    }

    /// <summary>seq: the reveal as a film's frames, <dir>/u-NNNN.png every <every> ms up to <endMs> (2x), over a picture
    /// (<bg>: a PNG's path without ".png", drawn to the screen's size; "-": the wood); later:ms / play:ms press LATER /
    /// PLAY NOW then. Says when LATER's box is first up and where (dp).</summary>
    static int Seq(string dir, string name, string bg, double endMs, double every, string[] presses)
    {
        Directory.CreateDirectory(dir);
        foreach (var f in Directory.GetFiles(dir, "u-*.png")) File.Delete(f);
        var t = new Ticker(0);
        Ticker.Default = t;
        var view = new UnlockView(Case(name, SW, SH), SW, SH, t);
        string done = null; bool said = false;
        view.OnDone = play => { done = play ? "play" : "later"; Console.WriteLine($"done ({done}) at {t.Now:0}"); };
        var acts = presses.Select(m => (ms: double.Parse(m.Split(':')[1], CultureInfo.InvariantCulture), act: m.Split(':')[0])).OrderBy(e => e.ms).ToList();
        string back = bg == "-" ? null : $"<image href=\"{bg}\" x=\"0\" y=\"0\" width=\"{F(SW)}\" height=\"{F(SH)}\" preserveAspectRatio=\"none\"/>";
        int n = 0;
        for (double ms = 0; ms <= endMs; ms += every, n++)
        {
            while (t.Now < ms)
            {
                t.Tick(Math.Min(t.Now + 16, ms)); view.Pieces();
                if (!said && view.ButtonBox("later") is { } lb) { said = true; Console.WriteLine($"later up at {t.Now:0}: {F(lb.x)},{F(lb.y)},{F(lb.w)},{F(lb.h)}"); }
                while (acts.Count > 0 && t.Now >= acts[0].ms)
                {
                    var (x, y) = view.ButtonMid(acts[0].act); acts.RemoveAt(0);
                    view.Down(x, y); t.Tick(t.Now + 16); view.Pieces(); view.Up(x, y);
                }
            }
            var svg = Compose(view.Pieces(), SW, SH, false);
            if (back != null) { int a = svg.IndexOf("<rect"), b = svg.IndexOf("/>", a) + 2; svg = svg.Substring(0, a) + back + svg.Substring(b); }
            Png.Write(Path.Combine(dir, $"u-{n:0000}.png"), (int)SW * 2, (int)SH * 2, Draw(svg, (int)SW * 2, (int)SH * 2));
        }
        Console.WriteLine($"{n} frames -> {dir}");
        return 0;
    }

    /// <summary>The pieces as one SVG with their clips (a rounded box in screen dp), over a wood backdrop (`web`: the
    /// pictures' hrefs to this server's /res/, no backdrop: the page has the room's picture under it).</summary>
    public static string Compose(IEnumerable<ScreenPiece> pieces, float w, float h, bool web)
    {
        var sb = new StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(w)}\" height=\"{F(h)}\" viewBox=\"0 0 {F(w)} {F(h)}\">");
        if (!web) sb.Append($"<rect width=\"{F(w)}\" height=\"{F(h)}\" fill=\"#c98f55\"/>");
        int n = 0;
        foreach (var p in pieces)
        {
            if (p.Slot || (string.IsNullOrEmpty(p.Svg) && p.Picture == null) || p.Opacity <= 0) continue;
            var pre = "q" + (n++) + "-";
            var svg = p.Picture != null ? $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(p.W)}\" height=\"{F(p.H)}\"><image href=\"{p.Picture}\" x=\"0\" y=\"0\" width=\"{F(p.W)}\" height=\"{F(p.H)}\" preserveAspectRatio=\"none\"/></svg>" : p.Svg;
            int a = svg.IndexOf('>') + 1, b = svg.LastIndexOf("</svg>");
            var inner = svg.Substring(a, b - a).Replace("id=\"", "id=\"" + pre).Replace("href=\"#", "href=\"#" + pre).Replace("url(#", "url(#" + pre);
            var k = p.Clip;
            if (k != null)
                sb.Append($"<clipPath id=\"{pre}clip\"><rect x=\"{F(k[0])}\" y=\"{F(k[1])}\" width=\"{F(k[2])}\" height=\"{F(k[3])}\" rx=\"{F(k[4])}\"/></clipPath><g clip-path=\"url(#{pre}clip)\">");
            var m = p.Transform;
            sb.Append($"<g transform=\"matrix({F(m.A)} {F(m.B)} {F(m.C)} {F(m.D)} {F(m.E)} {F(m.F)})\"");
            if (p.Opacity < 1) sb.Append($" opacity=\"{F(p.Opacity)}\"");
            sb.Append('>').Append(inner).Append("</g>");
            if (k != null) sb.Append("</g>");
        }
        sb.Append("</svg>");
        var s = sb.ToString();
        return web ? System.Text.RegularExpressions.Regex.Replace(s, @"(\shref="")(?!#|data:|http|/res/)", "$1/res/") : s;
    }

    static string F(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);

    /// <summary>The bytes the view allocates a frame once all its pieces are in and it's playing (the frames 2-4 s in:
    /// the bursts, the title, the buttons) and once it's up and still (4-6 s).</summary>
    static int Alloc(string name)
    {
        var t = new Ticker(0);
        Ticker.Default = t;
        var view = new UnlockView(Case(name, SW, SH), SW, SH, t);
        while (t.Now < 2000) { t.Tick(t.Now + 16); view.Pieces(); }
        // (the reveal, then the cards flying off after LATER at 6 s: 6-6.9 s)
        foreach (var (a, b) in new[] { (2000.0, 4000.0), (4000.0, 6000.0), (6000.0, 6900.0) })
        {
            if (a == 6000) view.Later();
            long tick = 0, pieces = 0; int frames = 0;
            while (t.Now < b)
            {
                long b0 = GC.GetAllocatedBytesForCurrentThread(); t.Tick(t.Now + 16);
                long b1 = GC.GetAllocatedBytesForCurrentThread(); view.Pieces();
                long b2 = GC.GetAllocatedBytesForCurrentThread();
                tick += b1 - b0; pieces += b2 - b1; frames++;
            }
            Console.WriteLine($"{name} {a / 1000}-{b / 1000} s: {frames} frames, the clock {tick / Math.Max(1, frames)} bytes a frame, the view {pieces / Math.Max(1, frames)}");
        }
        return 0;
    }
}
