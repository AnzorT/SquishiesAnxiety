// The bathroom's three game ideas as mock-ups (2026-12-01, the user: "show me images of each game how it would look
// like"): an eye-level bathroom drawn in the app's style (its tiles, mirror and sink, towels, shelf, a clawfoot tub),
// the squishies on the compiled rig in their own bath moves, and each idea's HUD in the bedroom game's look.
//   1. Bubble Scrub: one squishy in the tub, mud where it isn't clean yet; pick the tool, rub, rinse; the next ones wait
//   2. Just Right: three in the tub, each wanting its water hotter or colder; the hot and cold taps, the water's level
//   3. Duck Splash: rubber ducks pop up between the splashing squishies; tap them, don't splash a squishy
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Sleep;
using SquishSquad.Ui;

static partial class Program
{
    const string BR = "#4a2a18";

    // ---- the room -----------------------------------------------------------------------------------------------------
    static string BathDefs() =>
        "<pattern id=\"tiles\" width=\"38\" height=\"38\" patternUnits=\"userSpaceOnUse\" x=\"0\" y=\"152\"><rect width=\"38\" height=\"38\" fill=\"#f4fbfa\"/><rect x=\"2\" y=\"2\" width=\"34\" height=\"34\" rx=\"3\" fill=\"#e4f4f1\"/><path d=\"M6 7h14\" stroke=\"#fff\" stroke-width=\"3\" stroke-linecap=\"round\" opacity=\".8\"/><path d=\"M0 0.5H38M0.5 0V38\" stroke=\"#a9d3cc\" stroke-width=\"2\"/></pattern>"
        + "<pattern id=\"paper\" width=\"40\" height=\"40\" patternUnits=\"userSpaceOnUse\"><rect width=\"40\" height=\"40\" fill=\"#cfeee8\"/><rect width=\"20\" height=\"40\" fill=\"#c6e9e2\"/><circle cx=\"10\" cy=\"10\" r=\"2.2\" fill=\"#fff\" opacity=\".7\"/><circle cx=\"30\" cy=\"30\" r=\"2.2\" fill=\"#fff\" opacity=\".7\"/></pattern>"
        + "<linearGradient id=\"floor\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#e9d6bd\"/><stop offset=\"1\" stop-color=\"#f6e8d4\"/></linearGradient>"
        + "<linearGradient id=\"enamel\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\".7\" stop-color=\"#eef5f8\"/><stop offset=\"1\" stop-color=\"#d4e2ea\"/></linearGradient>"
        + "<linearGradient id=\"water\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#bfe9fa\"/><stop offset=\"1\" stop-color=\"#7cc8ec\"/></linearGradient>"
        + "<linearGradient id=\"gold\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffe39a\"/><stop offset=\"1\" stop-color=\"#d99a2b\"/></linearGradient>"
        + "<linearGradient id=\"chrome\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\".5\" stop-color=\"#c9d6dd\"/><stop offset=\"1\" stop-color=\"#8fa3ad\"/></linearGradient>"
        + "<linearGradient id=\"warmcool\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffb08a\"/><stop offset=\".45\" stop-color=\"#c9e6f4\"/><stop offset=\"1\" stop-color=\"#7fb9f0\"/></linearGradient>"
        + "<radialGradient id=\"win\"><stop offset=\"0\" stop-color=\"#fffbe8\"/><stop offset=\"1\" stop-color=\"#cfe9ff\"/></radialGradient>"
        + "<radialGradient id=\"steam\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\".75\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></radialGradient>"
        + "<filter id=\"blue\"><feColorMatrix type=\"matrix\" values=\"0.55 0.1 0.1 0 0  0.15 0.7 0.2 0 0.03  0.25 0.35 0.9 0 0.12  0 0 0 1 0\"/></filter>"
        + "<filter id=\"red\"><feColorMatrix type=\"matrix\" values=\"1.05 0.15 0.1 0 0.06  0.05 0.72 0.05 0 0  0.05 0.05 0.65 0 0  0 0 0 1 0\"/></filter>"
        + "<filter id=\"mud\"><feColorMatrix type=\"matrix\" values=\"0.62 0.22 0.06 0 0.04  0.45 0.4 0.06 0 0.02  0.3 0.25 0.15 0 0  0 0 0 1 0\"/></filter>";

    static string Room()
    {
        var s = new StringBuilder();
        s.Append("<rect width=\"1170\" height=\"152\" fill=\"url(#paper)\"/><rect y=\"152\" width=\"1170\" height=\"228\" fill=\"url(#tiles)\"/>");
        s.Append($"<rect y=\"144\" width=\"1170\" height=\"11\" fill=\"#8fcfc4\" stroke=\"{BR}\" stroke-width=\"2\"/><rect y=\"145.5\" width=\"1170\" height=\"3\" fill=\"#c4ece4\"/>");
        // the floor: tiles in perspective
        s.Append($"<rect y=\"380\" width=\"1170\" height=\"160\" fill=\"url(#floor)\"/>");
        var g = new StringBuilder();
        double[] rows = { 392, 410, 434, 466, 506 };
        foreach (var y in rows) g.Append($"M0 {F(y)}H1170");
        for (int i = -14; i <= 14; i++) { double xb = 585 + i * 64; double xt = 585 + i * 64 * 0.32; g.Append($"M{F(xt)} 380L{F(585 + (xb - 585) * 1.45)} 540"); }
        s.Append($"<path d=\"{g}\" stroke=\"#d6bd9c\" stroke-width=\"2\" fill=\"none\"/>");
        s.Append($"<rect y=\"374\" width=\"1170\" height=\"9\" fill=\"#fffaf3\" stroke=\"{BR}\" stroke-width=\"2\"/>");
        // a round window, its light
        s.Append($"<circle cx=\"872\" cy=\"100\" r=\"52\" fill=\"{BR}\"/><circle cx=\"872\" cy=\"100\" r=\"47\" fill=\"#fffaf0\"/><circle cx=\"872\" cy=\"100\" r=\"39\" fill=\"url(#win)\"/><path d=\"M872 61V139M833 100H911\" stroke=\"#fffaf0\" stroke-width=\"6\"/><path d=\"M843 80q10-12 22-14\" stroke=\"#fff\" stroke-width=\"5\" fill=\"none\" stroke-linecap=\"round\" opacity=\".8\"/>");
        // the mirror and the sink (left)
        s.Append($"<ellipse cx=\"150\" cy=\"128\" rx=\"52\" ry=\"62\" fill=\"url(#gold)\" stroke=\"{BR}\" stroke-width=\"3\"/><ellipse cx=\"150\" cy=\"128\" rx=\"42\" ry=\"52\" fill=\"#d9f1fb\"/><path d=\"M124 104l26-20M126 126l40-32\" stroke=\"#fff\" stroke-width=\"6\" stroke-linecap=\"round\" opacity=\".75\"/>");
        s.Append($"<path d=\"M138 270h24l6 108h-36z\" fill=\"url(#enamel)\" stroke=\"{BR}\" stroke-width=\"3\" stroke-linejoin=\"round\"/><path d=\"M84 228h132q0 46-66 50q-66-4-66-50z\" fill=\"url(#enamel)\" stroke=\"{BR}\" stroke-width=\"3.4\" stroke-linejoin=\"round\"/><rect x=\"80\" y=\"220\" width=\"140\" height=\"13\" rx=\"6\" fill=\"#fff\" stroke=\"{BR}\" stroke-width=\"3\"/>");
        s.Append($"<path d=\"M150 220v-18q0-8 8-8h12\" stroke=\"url(#chrome)\" stroke-width=\"7\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M150 220v-18q0-8 8-8h12\" stroke=\"{BR}\" stroke-width=\"1.5\" fill=\"none\" opacity=\".5\"/>");
        s.Append($"<rect x=\"98\" y=\"196\" width=\"16\" height=\"24\" rx=\"3\" fill=\"#ffb3c8\" stroke=\"{BR}\" stroke-width=\"2\"/><path d=\"M103 196v-16M109 196v-12\" stroke=\"#7fc9f0\" stroke-width=\"3\" stroke-linecap=\"round\"/><circle cx=\"103\" cy=\"178\" r=\"3\" fill=\"#fff\" stroke=\"{BR}\" stroke-width=\"1.5\"/>");
        // the shelf and its bottles, the towels (right)
        s.Append($"<rect x=\"940\" y=\"96\" width=\"190\" height=\"10\" rx=\"3\" fill=\"#d9a06a\" stroke=\"{BR}\" stroke-width=\"2.6\"/>");
        s.Append($"<rect x=\"956\" y=\"60\" width=\"22\" height=\"36\" rx=\"6\" fill=\"#ff9ec4\" stroke=\"{BR}\" stroke-width=\"2.4\"/><rect x=\"962\" y=\"50\" width=\"10\" height=\"11\" rx=\"2\" fill=\"#fff\" stroke=\"{BR}\" stroke-width=\"2\"/>");
        s.Append($"<rect x=\"988\" y=\"70\" width=\"24\" height=\"26\" rx=\"5\" fill=\"#9fd8f0\" stroke=\"{BR}\" stroke-width=\"2.4\"/><rect x=\"994\" y=\"62\" width=\"12\" height=\"9\" rx=\"2\" fill=\"#5ab0d8\" stroke=\"{BR}\" stroke-width=\"2\"/>");
        s.Append($"<path d=\"M1030 96q-2-22 14-26q16 4 14 26z\" fill=\"#fff6c9\" stroke=\"{BR}\" stroke-width=\"2.4\"/><path d=\"M1080 96h34l-4-18h-26z\" fill=\"#e8a36b\" stroke=\"{BR}\" stroke-width=\"2.4\" stroke-linejoin=\"round\"/><path d=\"M1097 78q-16-22-4-34q10 10 4 34M1097 78q14-20 22-14q-4 14-22 14\" fill=\"#7fcf7a\" stroke=\"{BR}\" stroke-width=\"2\"/>");
        s.Append($"<rect x=\"952\" y=\"190\" width=\"164\" height=\"9\" rx=\"4.5\" fill=\"url(#chrome)\" stroke=\"{BR}\" stroke-width=\"2\"/>");
        s.Append($"<path d=\"M962 196h64v112q-32 10-64 0z\" fill=\"#ffc2d6\" stroke=\"{BR}\" stroke-width=\"3\" stroke-linejoin=\"round\"/><path d=\"M962 280q32 10 64 0M962 290q32 10 64 0\" stroke=\"#fff\" stroke-width=\"4\" fill=\"none\"/>");
        s.Append($"<path d=\"M1040 196h68v136q-34 10-68 0z\" fill=\"#a8dcf2\" stroke=\"{BR}\" stroke-width=\"3\" stroke-linejoin=\"round\"/><path d=\"M1040 300q34 10 68 0M1040 310q34 10 68 0\" stroke=\"#fff\" stroke-width=\"4\" fill=\"none\"/>");
        // a bath mat on the floor
        s.Append($"<ellipse cx=\"1010\" cy=\"468\" rx=\"112\" ry=\"30\" fill=\"#ffd6e4\" stroke=\"{BR}\" stroke-width=\"3\"/><ellipse cx=\"1010\" cy=\"468\" rx=\"92\" ry=\"21\" fill=\"none\" stroke=\"#fff\" stroke-width=\"3\" stroke-dasharray=\"8 7\"/>");
        return s.ToString();
    }

    // the clawfoot tub: its back (inside, the water's far side), then the squishies, then its front
    const double TL = 292, TR = 878, TY = 330, TRY = 30;
    static string TubBack(string waterTop = "url(#water)", double level = 0)
    {
        var s = new StringBuilder();
        s.Append($"<ellipse cx=\"585\" cy=\"{F(TY)}\" rx=\"{F((TR - TL) / 2)}\" ry=\"{F(TRY)}\" fill=\"url(#enamel)\" stroke=\"{BR}\" stroke-width=\"4\"/>");
        s.Append($"<ellipse cx=\"585\" cy=\"{F(TY + 2)}\" rx=\"{F((TR - TL) / 2 - 16)}\" ry=\"{F(TRY - 9)}\" fill=\"#cfe3ec\"/>");
        s.Append($"<ellipse cx=\"585\" cy=\"{F(TY + 8 - level)}\" rx=\"{F((TR - TL) / 2 - 22)}\" ry=\"{F(TRY - 14)}\" fill=\"{waterTop}\"/>");
        return s.ToString();
    }
    static string TubFront(string stripe = "#ffb3c8", double level = 0, bool foam = true)
    {
        var s = new StringBuilder();
        // the water's near half, over the squishies' waists, and the foam on it
        s.Append($"<path d=\"M{F(TL + 22)} {F(TY + 8 - level)} A{F((TR - TL) / 2 - 22)} {F(TRY - 14)} 0 0 0 {F(TR - 22)} {F(TY + 8 - level)} L{F(TR - 22)} {F(TY + 40)} L{F(TL + 22)} {F(TY + 40)} Z\" fill=\"#8fd2f0\" opacity=\".78\"/>");
        if (foam)
        {
            var rnd = new Random(7);
            for (int i = 0; i < 46; i++)
            {
                double a = Math.PI * (0.06 + 0.88 * i / 45.0), x = 585 - Math.Cos(a) * ((TR - TL) / 2 - 30), y = TY + 8 - level + Math.Sin(a) * (TRY - 16) + rnd.NextDouble() * 4;
                double r = 7 + rnd.NextDouble() * 9;
                s.Append($"<circle cx=\"{F(x)}\" cy=\"{F(y - 2)}\" r=\"{F(r)}\" fill=\"#fff\" stroke=\"#bfe3f2\" stroke-width=\"1.6\"/>");
            }
        }
        // the enamel front, the rim's near edge, a stripe, the gold feet
        s.Append($"<path d=\"M{F(TL)} {F(TY)} A{F((TR - TL) / 2)} {F(TRY)} 0 0 0 {F(TR)} {F(TY)} L{F(TR - 10)} {F(TY + 56)} Q{F(TR - 26)} {F(TY + 136)} {F(TR - 120)} {F(TY + 142)} L{F(TL + 120)} {F(TY + 142)} Q{F(TL + 26)} {F(TY + 136)} {F(TL + 10)} {F(TY + 56)} Z\" fill=\"url(#enamel)\" stroke=\"{BR}\" stroke-width=\"4\" stroke-linejoin=\"round\"/>");
        s.Append($"<path d=\"M{F(TL + 10)} {F(TY + 8)} A{F((TR - TL) / 2 - 10)} {F(TRY - 4)} 0 0 0 {F(TR - 10)} {F(TY + 8)}\" stroke=\"#fff\" stroke-width=\"6\" fill=\"none\"/>");
        s.Append($"<path d=\"M{F(TL + 24)} {F(TY + 74)} Q585 {F(TY + 104)} {F(TR - 24)} {F(TY + 74)}\" stroke=\"{stripe}\" stroke-width=\"9\" fill=\"none\" stroke-linecap=\"round\"/>");
        foreach (var fx in new[] { TL + 108, TR - 108 })
            s.Append($"<path d=\"M{F(fx - 18)} {F(TY + 138)}q4 22-8 30h44q-12-8-8-30z\" fill=\"url(#gold)\" stroke=\"{BR}\" stroke-width=\"3\" stroke-linejoin=\"round\"/>");
        s.Append($"<ellipse cx=\"585\" cy=\"{F(TY + 176)}\" rx=\"260\" ry=\"12\" fill=\"{BR}\" opacity=\".12\"/>");
        return s.ToString();
    }
    // the taps at the tub's left end and the shower's hose
    static string Taps(bool big)
    {
        var s = new StringBuilder();
        double x = TL + 62, y = TY - 22;
        s.Append($"<path d=\"M{F(x)} {F(y + 16)}v-36q0-16 16-16h26q12 0 12 12v6\" stroke=\"url(#chrome)\" stroke-width=\"11\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M{F(x)} {F(y + 16)}v-36q0-16 16-16h26q12 0 12 12v6\" stroke=\"{BR}\" stroke-width=\"1.6\" fill=\"none\" opacity=\".45\"/>");
        double k = big ? 1.35 : 1;
        foreach (var (dx, col, lab) in new[] { (-34.0, "#ff6b6b", "H"), (34.0, "#5aa9ff", "C") })
        {
            double cx = x + dx * k, cy = y + 6;
            s.Append($"<g transform=\"translate({F(cx)} {F(cy)}) scale({F(k)})\"><rect x=\"-4\" y=\"0\" width=\"8\" height=\"16\" fill=\"url(#chrome)\" stroke=\"{BR}\" stroke-width=\"1.6\"/><path d=\"M-16 0l16-6l16 6l-16 6z\" fill=\"url(#chrome)\" stroke=\"{BR}\" stroke-width=\"2\" stroke-linejoin=\"round\"/><circle r=\"8\" cy=\"-3\" fill=\"{col}\" stroke=\"{BR}\" stroke-width=\"2\"/><text x=\"0\" y=\"0.5\" font-family=\"Fredoka,sans-serif\" font-weight=\"700\" font-size=\"9\" fill=\"#fff\" text-anchor=\"middle\">{lab}</text></g>");
        }
        return s.ToString();
    }

    // ---- bits ---------------------------------------------------------------------------------------------------------
    static string Mud(double x, double y, double r, int seed)
    {
        var rnd = new Random(seed); var p = new StringBuilder();
        for (int i = 0; i <= 10; i++) { double a = i / 10.0 * Math.PI * 2, rr = r * (0.75 + 0.45 * rnd.NextDouble()); p.Append(i == 0 ? "M" : "L").Append($"{F(x + Math.Cos(a) * rr)} {F(y + Math.Sin(a) * rr * 0.8)}"); }
        return $"<path d=\"{p}Z\" fill=\"#8b5a2b\" opacity=\".88\" stroke=\"#6b3f18\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/><circle cx=\"{F(x - r * 0.3)}\" cy=\"{F(y - r * 0.2)}\" r=\"{F(r * 0.22)}\" fill=\"#a8743f\"/><circle cx=\"{F(x + r * 0.35)}\" cy=\"{F(y + r * 0.25)}\" r=\"{F(r * 0.15)}\" fill=\"#6b3f18\"/>";
    }
    static string Stink(double x, double y) =>
        $"<path d=\"M{F(x)} {F(y)}q-6-8 0-16q6-8 0-16M{F(x + 12)} {F(y - 4)}q-6-8 0-16q6-8 0-16\" stroke=\"#8bc34a\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\" opacity=\".85\"/><circle cx=\"{F(x + 26)}\" cy=\"{F(y - 30)}\" r=\"3\" fill=\"{BR}\"/><path d=\"M{F(x + 22)} {F(y - 34)}l-5-3M{F(x + 30)} {F(y - 34)}l5-3\" stroke=\"#9fd8f0\" stroke-width=\"2\"/>";
    static string Suds(double x, double y, double r, int n, int seed)
    {
        var rnd = new Random(seed); var s = new StringBuilder();
        for (int i = 0; i < n; i++) { double a = rnd.NextDouble() * Math.PI * 2, d = rnd.NextDouble() * r; double rr = 5 + rnd.NextDouble() * 9; s.Append($"<circle cx=\"{F(x + Math.Cos(a) * d)}\" cy=\"{F(y + Math.Sin(a) * d * 0.7)}\" r=\"{F(rr)}\" fill=\"#fff\" stroke=\"#bfe3f2\" stroke-width=\"1.5\"/><circle cx=\"{F(x + Math.Cos(a) * d - rr * 0.3)}\" cy=\"{F(y + Math.Sin(a) * d * 0.7 - rr * 0.3)}\" r=\"{F(rr * 0.25)}\" fill=\"#e8f7ff\"/>"); }
        return s.ToString();
    }
    static string Bubble(double x, double y, double r) => $"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r)}\" fill=\"#e8f7ff\" fill-opacity=\".35\" stroke=\"#9fd8f0\" stroke-width=\"2\"/><path d=\"M{F(x - r * 0.5)} {F(y - r * 0.2)}a{F(r * 0.5)} {F(r * 0.5)} 0 0 1 {F(r * 0.4)} {F(-r * 0.35)}\" stroke=\"#fff\" stroke-width=\"2\" fill=\"none\" stroke-linecap=\"round\"/>";
    static string Sparkle(double x, double y, double r, string c = "#fff6b0") => $"<path d=\"M{F(x)} {F(y - r)}Q{F(x + r * 0.18)} {F(y - r * 0.18)} {F(x + r)} {F(y)}Q{F(x + r * 0.18)} {F(y + r * 0.18)} {F(x)} {F(y + r)}Q{F(x - r * 0.18)} {F(y + r * 0.18)} {F(x - r)} {F(y)}Q{F(x - r * 0.18)} {F(y - r * 0.18)} {F(x)} {F(y - r)}Z\" fill=\"{c}\" stroke=\"{BR}\" stroke-width=\"1.4\"/>";
    static string Duck(double x, double y, double k, bool gold = false, double rot = 0)
    {
        string body = gold ? "url(#gold)" : "#ffe14d", wing = gold ? "#c77a12" : "#f6c42a";
        return $"<g transform=\"translate({F(x)} {F(y)}) rotate({F(rot)}) scale({F(k)})\"><path d=\"M-22 4q0 16 22 16h14q20 0 22-18q-10 4-16 0q4-16-10-22q-14-6-22 6q-6 10 2 16q-12 0-12 2z\" fill=\"{body}\" stroke=\"{BR}\" stroke-width=\"2.6\" stroke-linejoin=\"round\"/><path d=\"M-12 6q8 8 20 2\" stroke=\"{wing}\" stroke-width=\"4\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"-2\" cy=\"-10\" r=\"2.6\" fill=\"{BR}\"/><path d=\"M-16 -6q-10 0-12 4q6 4 14 0z\" fill=\"#ff8a3d\" stroke=\"{BR}\" stroke-width=\"2\" stroke-linejoin=\"round\"/>{(gold ? Sparkle(20, -24, 10) + Sparkle(-28, -26, 7) + Sparkle(26, 8, 6) + $"<path d=\"M-10 -24l4-10 6 7 6-7 4 10z\" fill=\"url(#gold)\" stroke=\"{BR}\" stroke-width=\"2\" stroke-linejoin=\"round\"/>" : "")}</g>";
    }
    static string Ripple(double x, double y, double r) => $"<ellipse cx=\"{F(x)}\" cy=\"{F(y)}\" rx=\"{F(r)}\" ry=\"{F(r * 0.3)}\" fill=\"none\" stroke=\"#fff\" stroke-width=\"3\" opacity=\".8\"/><ellipse cx=\"{F(x)}\" cy=\"{F(y)}\" rx=\"{F(r * 1.5)}\" ry=\"{F(r * 0.45)}\" fill=\"none\" stroke=\"#fff\" stroke-width=\"2\" opacity=\".45\"/>";
    static string Drops(double x, double y, int n, int seed)
    {
        var rnd = new Random(seed); var s = new StringBuilder();
        for (int i = 0; i < n; i++) { double a = -Math.PI * (0.15 + 0.7 * rnd.NextDouble()), d = 20 + rnd.NextDouble() * 46; double dx = x + Math.Cos(a) * d, dy = y + Math.Sin(a) * d; s.Append($"<path transform=\"translate({F(dx)} {F(dy)}) rotate({F(a * 180 / Math.PI + 90)})\" d=\"M0-7q6 8 0 12q-6-4 0-12z\" fill=\"#bfe9fa\" stroke=\"#4aa3d0\" stroke-width=\"1.4\"/>"); }
        return s.ToString();
    }
    static string WD(string text, double x, double y, double size, string fill, string edge = BR, double rot = 0, bool center = true)
    {
        var (svg, w, h) = SleepArt.Word(text, (float)size, fill, edge);
        return $"<g transform=\"translate({F(x)} {F(y)}) rotate({F(rot)}) translate({F(center ? -w / 2 : 0)} {F(-h / 2)})\">{Uniq(SleepArt.Inner(svg))}</g>";
    }
    static string Svg((string svg, float w, float h) d, double x, double y, double k = 1) => $"<g transform=\"translate({F(x)} {F(y)}) scale({F(k)})\">{Uniq(SleepArt.Inner(d.svg))}</g>";
    static string Title(string name, string pill1, string pill2, string tier)
    {
        var u = new UiSvg(420, 70);
        var (wd, ww, wh) = SleepArt.Word(name, 28, "#fff0c4", BR, SleepArt.Display, 0.3f);
        u.Drawing(SleepArt.Inner(wd), 0, 0, ww, wh);
        SleepArt.TagPill(u, pill1, 2, wh + 2, "#ff8a3d");
        SleepArt.TagPill(u, pill2, 2 + SleepArt.TagPillW(pill1) + 6, wh + 2, SleepArt.TierColor[tier]);
        return Svg((SleepArt.BackOrb, 62, 66), 19, 17) + Svg((u.Markup, 420, 70), 92, 20);
    }
    // a meter in the HUD's look (the party bar's frame), its fill's colours, its label left of it, its three stars
    static string Bar(string label, double x, double y, double w, double f, string c0, string c1, int stars)
    {
        var s = new StringBuilder();
        s.Append(WD(label, x - 8, y + 16, 20, "#ffe27a", BR, 0, false).Replace("translate(0 ", "translate(" + F(-SleepArt.Word(label, 20, "#fff").w) + " "));
        s.Append($"<rect x=\"{F(x)}\" y=\"{F(y)}\" width=\"{F(w)}\" height=\"30\" rx=\"15\" fill=\"{BR}\"/><rect x=\"{F(x + 2.5)}\" y=\"{F(y + 2.5)}\" width=\"{F(w - 5)}\" height=\"24\" rx=\"12\" fill=\"#8a5530\"/><rect x=\"{F(x + 10)}\" y=\"{F(y + 7)}\" width=\"{F(w - 20)}\" height=\"15\" rx=\"7.5\" fill=\"{BR}\"/>");
        s.Append($"<linearGradient id=\"bf{label}\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"{c0}\"/><stop offset=\"1\" stop-color=\"{c1}\"/></linearGradient>");
        s.Append($"<rect x=\"{F(x + 11.5)}\" y=\"{F(y + 8.5)}\" width=\"{F((w - 23) * f)}\" height=\"12\" rx=\"6\" fill=\"url(#bf{label})\"/><rect x=\"{F(x + 16)}\" y=\"{F(y + 10)}\" width=\"{F((w - 23) * f - 12)}\" height=\"3\" rx=\"1.5\" fill=\"#fff\" opacity=\".55\"/>");
        double[] at = { 0.4, 0.7, 1 };
        for (int i = 0; i < 3; i++) s.Append($"<path transform=\"translate({F(x + 10 + (w - 20) * at[i] - (i == 2 ? 10 : 0))} {F(y + 14.5)}) scale(.95)\" d=\"M0-12l3.7 7.6 8.3 1.2-6 5.9 1.4 8.3L0 7.1l-7.4 3.9 1.4-8.3-6-5.9 8.3-1.2z\" fill=\"{(i < stars ? "#ffd23d" : "#9f8fb8")}\" stroke=\"{BR}\" stroke-width=\"2.4\" stroke-linejoin=\"round\"/>");
        return s.ToString();
    }
    static string Caption(string text, string sub)
    {
        var s = new StringBuilder();
        s.Append($"<rect x=\"0\" y=\"0\" width=\"1170\" height=\"540\" fill=\"none\"/>");
        return s.ToString();
    }

    static int BathMock(string dir)
    {
        BootRig(); Directory.CreateDirectory(dir);
        int Mount(string key, string move, double ms)
        {
            int id = RigHost.Mount(key); for (int f = 0; f < 6; f++) RigHost.Frame(16);
            RigHost.Native("playMove", id, key, move);
            return id;
        }
        void Run(double ms) { for (double t = 0; t < ms; t += 33.3) RigHost.Frame(33.3); }
        string Open() => $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"1170\" height=\"540\" viewBox=\"0 0 1170 540\"><defs>{BathDefs()}</defs>";

        // ---- 1. Bubble Scrub ----
        {
            int hero = Mount("mittens", "bath_belly", 0);
            int q1 = Mount("biscuit", "idle", 0), q2 = Mount("nibbles", "idle", 0), q3 = Mount("bao", "idle", 0);
            Run(1700);
            var s = new StringBuilder(Open());
            s.Append(Room());
            // the shower's head on its hose, hanging on the tub's right end
            s.Append($"<path d=\"M845 300q40-60 20-150\" stroke=\"url(#chrome)\" stroke-width=\"8\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M845 300q40-60 20-150\" stroke=\"{BR}\" stroke-width=\"1.5\" fill=\"none\" opacity=\".5\"/><g transform=\"translate(866 150) rotate(-25)\"><rect x=\"-6\" y=\"-6\" width=\"12\" height=\"30\" rx=\"5\" fill=\"url(#chrome)\" stroke=\"{BR}\" stroke-width=\"2.4\"/><ellipse cx=\"0\" cy=\"-10\" rx=\"20\" ry=\"9\" fill=\"url(#chrome)\" stroke=\"{BR}\" stroke-width=\"2.6\"/></g>");
            s.Append(TubBack());
            s.Append(Taps(false));
            // the squishy being washed, mud where it isn't clean yet
            double hx = 585, hs = 300, hy = TY + 64 - hs * 0.93;
            s.Append(Creature(hero, hx - hs / 2, hy, hs));
            s.Append(Mud(hx - 70, hy + 70, 24, 3) + Mud(hx + 64, hy + 112, 19, 5) + Mud(hx + 92, hy + 58, 14, 9) + Stink(hx + 96, hy + 30));
            s.Append(Suds(hx + 96, hy + 150, 34, 14, 4));
            // the sponge in the finger's circles, the suds it leaves, sparkles where it's clean
            s.Append($"<path d=\"M{F(hx + 50)} {F(hy + 160)}a52 20 0 1 0 104 -8a44 16 0 1 0 -88 6\" stroke=\"#fff\" stroke-width=\"4\" fill=\"none\" stroke-dasharray=\"10 8\" opacity=\".9\"/>");
            s.Append($"<g transform=\"translate({F(hx + 128)} {F(hy + 168)}) rotate(-14)\"><rect x=\"-30\" y=\"-18\" width=\"60\" height=\"36\" rx=\"10\" fill=\"#ffe36e\" stroke=\"{BR}\" stroke-width=\"3\"/><rect x=\"-30\" y=\"6\" width=\"60\" height=\"12\" rx=\"5\" fill=\"#7fcf7a\" stroke=\"{BR}\" stroke-width=\"2.4\"/>");
            foreach (var (px, py) in new[] { (-16.0, -8.0), (-2.0, -10.0), (12.0, -6.0), (-8.0, 0.0), (6.0, -1.0), (20.0, -9.0) }) s.Append($"<circle cx=\"{F(px)}\" cy=\"{F(py)}\" r=\"2.6\" fill=\"#e0b53a\"/>");
            s.Append($"<path d=\"M14 24q14 6 24 22\" stroke=\"#fff\" stroke-width=\"18\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M14 24q14 6 24 22\" stroke=\"{BR}\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\" opacity=\".0\"/></g>");
            s.Append(Sparkle(hx - 34, hy + 150, 12) + Sparkle(hx + 4, hy + 128, 8) + Sparkle(hx - 66, hy + 186, 7));
            s.Append(TubFront());
            // what each dirty spot needs (the tool's little sign), "Ticklish!"
            s.Append($"<g transform=\"translate({F(hx - 118)} {F(hy + 40)})\"><circle r=\"20\" fill=\"#fff\" stroke=\"{BR}\" stroke-width=\"2.6\"/><rect x=\"-7\" y=\"-11\" width=\"14\" height=\"20\" rx=\"4\" fill=\"#ff9ec4\" stroke=\"{BR}\" stroke-width=\"2\"/><rect x=\"-3\" y=\"-15\" width=\"6\" height=\"5\" fill=\"#fff\" stroke=\"{BR}\" stroke-width=\"1.5\"/></g>");
            s.Append($"<g transform=\"translate({F(hx + 140)} {F(hy + 70)})\"><circle r=\"20\" fill=\"#fff\" stroke=\"{BR}\" stroke-width=\"2.6\"/><path d=\"M-10 8L10 -8\" stroke=\"#fff\" stroke-width=\"4\" stroke-linecap=\"round\"/><path d=\"M-10 8L10 -8\" stroke=\"{BR}\" stroke-width=\"1\"/><ellipse cx=\"-10\" cy=\"8\" rx=\"5\" ry=\"4\" fill=\"#fff\" stroke=\"{BR}\" stroke-width=\"1.8\"/><ellipse cx=\"10\" cy=\"-8\" rx=\"5\" ry=\"4\" fill=\"#fff\" stroke=\"{BR}\" stroke-width=\"1.8\"/></g>");
            s.Append(WD("Ticklish!", hx + 200, hy + 110, 22, "#ffd6e4", BR, 8));
            // the HUD: the title, CLEAN, the water cooling, the clock, the line waiting
            s.Append(Title("Bubble Scrub", "BATH 4", "MEDIUM", "MEDIUM"));
            s.Append(Bar("CLEAN", 470, 20, 300, 0.58, "#c9f3ff", "#3fb4e8", 1));
            s.Append($"<g transform=\"translate(36 270)\"><rect x=\"-14\" y=\"-70\" width=\"28\" height=\"118\" rx=\"14\" fill=\"{BR}\"/><rect x=\"-10\" y=\"-66\" width=\"20\" height=\"110\" rx=\"10\" fill=\"#fff6e4\"/><rect x=\"-5\" y=\"-20\" width=\"10\" height=\"56\" rx=\"5\" fill=\"#ff8a3d\"/><circle cy=\"40\" r=\"16\" fill=\"#ff8a3d\" stroke=\"{BR}\" stroke-width=\"3\"/></g>");
            s.Append(WD("WARM", 36, 344, 15, "#ffd2a8"));
            s.Append(Svg(SleepArt.Pill("0:32", SleepArt.ClockIcon), 1046, 488));
            // the next ones, muddy, on the mat
            s.Append($"<rect x=\"920\" y=\"360\" width=\"200\" height=\"34\" rx=\"17\" fill=\"{BR}\" opacity=\".0\"/>");
            s.Append(WD("NEXT", 1010, 376, 18, "#ffe27a"));
            double[] qx = { 945, 1012, 1079 };
            int[] qs = { q1, q2, q3 };
            for (int i = 0; i < 3; i++) { s.Append($"<g filter=\"url(#mud)\">{Creature(qs[i], qx[i] - 42, 395, 84)}</g>"); s.Append(Mud(qx[i] - 8, 430, 9, 20 + i)); }
            // the tools, in a wooden tray at the bottom
            s.Append($"<rect x=\"330\" y=\"470\" width=\"510\" height=\"64\" rx=\"32\" fill=\"{BR}\"/><rect x=\"334\" y=\"472\" width=\"502\" height=\"56\" rx=\"28\" fill=\"#c98850\"/><rect x=\"340\" y=\"476\" width=\"490\" height=\"10\" rx=\"5\" fill=\"#e0a66e\"/>");
            string[] tools =
            {
                $"<rect x=\"-15\" y=\"-10\" width=\"30\" height=\"20\" rx=\"6\" fill=\"#ffe36e\" stroke=\"{BR}\" stroke-width=\"2.4\"/><rect x=\"-15\" y=\"4\" width=\"30\" height=\"6\" rx=\"3\" fill=\"#7fcf7a\" stroke=\"{BR}\" stroke-width=\"2\"/>",
                $"<rect x=\"-9\" y=\"-12\" width=\"18\" height=\"24\" rx=\"5\" fill=\"#ff9ec4\" stroke=\"{BR}\" stroke-width=\"2.4\"/><rect x=\"-4\" y=\"-18\" width=\"8\" height=\"7\" fill=\"#fff\" stroke=\"{BR}\" stroke-width=\"2\"/><circle cx=\"8\" cy=\"-16\" r=\"4\" fill=\"#fff\" stroke=\"#9fd8f0\" stroke-width=\"1.5\"/>",
                $"<path d=\"M-12 10L12 -10\" stroke=\"#fff\" stroke-width=\"5\" stroke-linecap=\"round\"/><path d=\"M-12 10L12 -10\" stroke=\"{BR}\" stroke-width=\"1.4\"/><ellipse cx=\"-12\" cy=\"10\" rx=\"6\" ry=\"5\" fill=\"#fff\" stroke=\"{BR}\" stroke-width=\"2\"/><ellipse cx=\"12\" cy=\"-10\" rx=\"6\" ry=\"5\" fill=\"#fff\" stroke=\"{BR}\" stroke-width=\"2\"/>",
                $"<rect x=\"-13\" y=\"-6\" width=\"26\" height=\"18\" rx=\"5\" fill=\"#9be09a\" stroke=\"{BR}\" stroke-width=\"2.4\"/><rect x=\"-15\" y=\"-12\" width=\"30\" height=\"8\" rx=\"3\" fill=\"#fff\" stroke=\"{BR}\" stroke-width=\"2.2\"/>",
                $"<g transform=\"rotate(-30)\"><rect x=\"-4\" y=\"0\" width=\"8\" height=\"18\" rx=\"3\" fill=\"url(#chrome)\" stroke=\"{BR}\" stroke-width=\"2\"/><ellipse cy=\"-2\" rx=\"14\" ry=\"7\" fill=\"url(#chrome)\" stroke=\"{BR}\" stroke-width=\"2.2\"/></g><path d=\"M4 10v6M10 8v6M-2 12v6\" stroke=\"#5ab0d8\" stroke-width=\"2.6\" stroke-linecap=\"round\"/>",
            };
            string[] names = { "SPONGE", "SHAMPOO", "EARS", "MASK", "RINSE" };
            for (int i = 0; i < 5; i++)
            {
                double cx = 392 + i * 96, cy = 470;
                bool sel = i == 0;
                s.Append($"<circle cx=\"{F(cx)}\" cy=\"{F(cy)}\" r=\"{(sel ? 34 : 29)}\" fill=\"{(sel ? "#ffd23d" : BR)}\"/><circle cx=\"{F(cx)}\" cy=\"{F(cy)}\" r=\"{(sel ? 29 : 26)}\" fill=\"#fff6e4\"/>");
                s.Append($"<g transform=\"translate({F(cx)} {F(cy)}) scale({(sel ? 1.35 : 1.15)})\">{tools[i]}</g>");
                s.Append(WD(names[i], cx, cy + (sel ? 44 : 40), sel ? 13 : 11.5, sel ? "#ffe27a" : "#fff6e4"));
            }
            s.Append("</svg>");
            File.WriteAllText(Path.Combine(dir, "1-bubble-scrub.svg"), s.ToString());
        }

        // ---- 2. Just Right (the water's temperature) ----
        {
            int a = Mount("duchess", "bath_soak", 0), b = Mount("mittens", "bath_bubbles", 0), c = Mount("nibbles", "bath_shake", 0);
            Run(1900);
            var s = new StringBuilder(Open());
            s.Append(Room());
            s.Append(TubBack("url(#warmcool)", 6));
            // steam from the hot end, the water running from the tap
            s.Append($"<path d=\"M{F(TL + 62)} {F(TY - 2)}q-3 20 0 34\" stroke=\"#9fd8f0\" stroke-width=\"9\" fill=\"none\" stroke-linecap=\"round\" opacity=\".85\"/>");
            double[] xs = { 448, 585, 722 }; int[] ids = { a, b, c }; string[] filters = { "url(#red)", "", "url(#blue)" };
            for (int i = 0; i < 3; i++) { double sz = 210, x = xs[i], y = TY + 56 - sz * 0.93; s.Append(filters[i] == "" ? Creature(ids[i], x - sz / 2, y, sz) : $"<g filter=\"{filters[i]}\">{Creature(ids[i], x - sz / 2, y, sz)}</g>"); }
            s.Append($"<circle cx=\"420\" cy=\"190\" r=\"60\" fill=\"url(#steam)\"/><circle cx=\"470\" cy=\"150\" r=\"44\" fill=\"url(#steam)\"/><path d=\"M396 200q-10-16 0-30q10-14 0-28M424 186q-10-16 0-30q10-14 0-28\" stroke=\"#fff\" stroke-width=\"5\" fill=\"none\" stroke-linecap=\"round\" opacity=\".8\"/>");
            s.Append($"<path d=\"M700 210l-8 10 8 10-8 10M748 214l8 10-8 10 8 10\" stroke=\"#bfe9fa\" stroke-width=\"4\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M700 170l-6-14M714 166l0-15M728 170l6-14\" stroke=\"#bfe9fa\" stroke-width=\"3\" stroke-linecap=\"round\"/>");
            s.Append(TubFront("#9fd8f0", 6));
            s.Append(Taps(true));
            // each one's own "just right": a little thermometer over it, the band it likes, where the water is for it
            string[] faces = { "TOO HOT!", "AHHH...", "BRRR!" }; string[] cols = { "#ff8a7a", "#b6f0a0", "#9fd8f0" };
            double[] like = { 0.35, 0.55, 0.78 }; double[] nows = { 0.88, 0.56, 0.22 };
            for (int i = 0; i < 3; i++)
            {
                double now = nows[i];
                double x = xs[i] + 80, y = 236;
                s.Append($"<g transform=\"translate({F(x)} {F(y)}) scale(.8)\"><rect x=\"-11\" y=\"-50\" width=\"22\" height=\"92\" rx=\"11\" fill=\"{BR}\"/><rect x=\"-7.5\" y=\"-46\" width=\"15\" height=\"85\" rx=\"7.5\" fill=\"#fff6e4\"/>");
                double band = like[i]; s.Append($"<rect x=\"-7.5\" y=\"{F(-46 + 85 * (1 - band) - 10)}\" width=\"15\" height=\"20\" fill=\"#b6f0a0\" opacity=\".9\"/>");
                s.Append($"<rect x=\"-3.5\" y=\"{F(-46 + 85 * (1 - now))}\" width=\"7\" height=\"{F(85 * now)}\" rx=\"3.5\" fill=\"#ff6b6b\"/><circle cy=\"46\" r=\"12\" fill=\"#ff6b6b\" stroke=\"{BR}\" stroke-width=\"2.6\"/>");
                s.Append($"<path d=\"M-16 {F(-46 + 85 * (1 - now))}h-6M16 {F(-46 + 85 * (1 - now))}h6\" stroke=\"{BR}\" stroke-width=\"3\" stroke-linecap=\"round\"/></g>");
                s.Append(WD(faces[i], xs[i], 168, 21, cols[i], BR, i == 0 ? -6 : i == 2 ? 6 : 0));
            }
            // the taps' turning rings (hot being turned down), the water's level with its overflow line, bubbles
            double tx = TL + 62, ty = TY - 16;
            s.Append($"<circle cx=\"{F(tx - 46)}\" cy=\"{F(ty)}\" r=\"30\" fill=\"none\" stroke=\"#ff6b6b\" stroke-width=\"5\" stroke-dasharray=\"30 12\" opacity=\".9\"/><path d=\"M{F(tx - 46 - 30)} {F(ty - 8)}l-6 12 12 0z\" fill=\"#ff6b6b\"/>");
            s.Append($"<circle cx=\"{F(tx + 46)}\" cy=\"{F(ty)}\" r=\"30\" fill=\"none\" stroke=\"#5aa9ff\" stroke-width=\"3\" stroke-dasharray=\"6 10\" opacity=\".6\"/>");
            s.Append($"<g transform=\"translate(912 300)\"><rect x=\"-15\" y=\"-80\" width=\"30\" height=\"160\" rx=\"15\" fill=\"{BR}\"/><rect x=\"-11\" y=\"-76\" width=\"22\" height=\"152\" rx=\"11\" fill=\"#fff6e4\"/><rect x=\"-7\" y=\"-10\" width=\"14\" height=\"82\" rx=\"7\" fill=\"#7cc8ec\"/><path d=\"M-19 -50h38\" stroke=\"#e0533d\" stroke-width=\"4\" stroke-dasharray=\"6 4\"/></g>");
            s.Append(WD("FULL", 912, 206, 13, "#ffb3a8") + WD("WATER", 912, 396, 13, "#bfe9fa"));
            s.Append($"<g transform=\"translate(1010 470)\"><circle r=\"32\" fill=\"{BR}\"/><circle r=\"28\" fill=\"#fff6e4\"/><rect x=\"-10\" y=\"-12\" width=\"20\" height=\"26\" rx=\"5\" fill=\"#c9a2ff\" stroke=\"{BR}\" stroke-width=\"2.4\"/><rect x=\"-5\" y=\"-18\" width=\"10\" height=\"7\" fill=\"#fff\" stroke=\"{BR}\" stroke-width=\"2\"/></g>" + Bubble(1036, 430, 10) + Bubble(1050, 410, 6));
            s.Append(WD("BUBBLES", 1010, 516, 12, "#fff6e4"));
            s.Append(Title("Just Right", "BATH 7", "HARD", "HARD"));
            s.Append(Bar("COMFY", 480, 20, 300, 0.71, "#d6ffc4", "#4cae5c", 2));
            s.Append(Svg(SleepArt.Pill("0:21", SleepArt.ClockIcon), 1046, 20));
            s.Append($"<path d=\"M470 140Q585 96 700 140\" stroke=\"#fff\" stroke-width=\"6\" fill=\"none\" stroke-linecap=\"round\" stroke-dasharray=\"2 12\"/><path d=\"M700 140l-16 -2 8 -12z\" fill=\"#fff\"/><path d=\"M470 140l16 -2 -8 -12z\" fill=\"#fff\"/>");
            s.Append(WD("SWAP!", 585, 108, 18, "#ffe27a"));
            s.Append(WD("The tap end is hot, the far end cool: swap them, and mind the taps", 585, 520, 16, "#ffffff"));
            s.Append("</svg>");
            File.WriteAllText(Path.Combine(dir, "2-just-right.svg"), s.ToString());
        }

        // ---- 3. Duck Splash (Blitz-style) ----
        {
            int a = Mount("bao", "bath_splash", 0), b = Mount("biscuit", "bath_duck", 0), c = Mount("mittens", "bath_splash", 0), d = Mount("nibbles", "bath_bubbles", 0);
            Run(1500);
            var s = new StringBuilder(Open());
            s.Append(Room());
            s.Append(TubBack());
            double[] xs = { 400, 530, 660, 780 }; int[] ids = { a, b, c, d }; double[] sz = { 190, 200, 190, 170 };
            // (two ducks far back, behind the squishies)
            s.Append(Ripple(468, 322, 14) + Duck(468, 314, 0.7, false, 6) + Ripple(722, 322, 14) + Duck(722, 314, 0.72, false, -8));
            for (int i = 0; i < 4; i++) s.Append(Creature(ids[i], xs[i] - sz[i] / 2, TY + 34 - sz[i] * 0.93, sz[i]));
            s.Append(TubFront("#ffd23d"));
            // the ducks bobbing up in the water (one tapped, one golden), ripples, splashes
            s.Append(Ripple(474, 356, 22) + Duck(474, 342, 1.1));
            s.Append(Ripple(604, 362, 26) + Duck(604, 348, 1.4, true, -6));
            s.Append(Ripple(842, 352, 18) + Duck(842, 342, 0.95, false, 10));
            foreach (var (sx, sy) in new[] { (318.0, 322.0), (735.0, 320.0) })
                s.Append($"<path d=\"M{F(sx - 46)} {F(sy + 14)}q10-26 18-6q4-34 16-8q10-30 18 2q10-22 14 10q8-16 12 8z\" fill=\"#d6f2fc\" stroke=\"#4aa3d0\" stroke-width=\"2.4\" stroke-linejoin=\"round\" opacity=\".95\"/>");
            s.Append($"<circle cx=\"604\" cy=\"346\" r=\"40\" fill=\"none\" stroke=\"#fff\" stroke-width=\"5\"/><circle cx=\"604\" cy=\"346\" r=\"52\" fill=\"none\" stroke=\"#ffd23d\" stroke-width=\"3\" opacity=\".8\"/>");
            s.Append(Drops(604, 330, 9, 3) + Drops(410, 270, 7, 5) + Drops(660, 250, 6, 8));
            s.Append(WD("+150", 604, 282, 30, "#ffe27a"));
            s.Append(WD("GOLDEN DUCK!", 604, 246, 18, "#ffffff"));
            s.Append(WD("x5 COMBO!", 900, 240, 34, "#ff9ec4", BR, 8));
            // a finger's tap and a "don't splash a squishy" warning
            s.Append($"<g transform=\"translate(396 172)\"><circle r=\"22\" fill=\"#ff6b6b\" opacity=\".9\" stroke=\"#fff\" stroke-width=\"3\"/><path d=\"M-8-8l16 16M8-8l-16 16\" stroke=\"#fff\" stroke-width=\"4\" stroke-linecap=\"round\"/></g>");
            s.Append(WD("not Bao!", 396, 210, 15, "#ffb3a8"));
            s.Append(Title("Duck Splash", "BLITZ", "ENDLESS", "ENDLESS"));
            s.Append(Svg(SleepArt.Pill("2,350", SleepArt.StarIcon, SleepArt.INK, 130), 520, 22));
            s.Append(Svg(SleepArt.MultBadge(5, true), 664, 14));
            s.Append(Svg(SleepArt.Hearts(2, 3), 1036, 16));
            s.Append(Svg(SleepArt.Pill("0:48", SleepArt.ClockIcon), 1046, 488));
            s.Append(WD("Tap the ducks, never the squishies", 585, 520, 16, "#ffffff"));
            s.Append("</svg>");
            File.WriteAllText(Path.Combine(dir, "3-duck-splash.svg"), s.ToString());
        }
        return 0;
    }
}

static partial class Program
{
    /// <summary>`bathart <dir>`: the mock-ups' tub and shower as the web prototype's layers (prototypes/bubble-scrub/src/art):
    /// the tub's back and front, the taps, the shower; each a 1170 x 540 SVG with the shared defs. (The room itself is the
    /// player's bathroom at its tier: house-test kitchenbg, prototypes/bubble-scrub/src/rooms.)</summary>
    static int BathArt(string dir)
    {
        Directory.CreateDirectory(dir);
        string Doc(string body, string id) => $"<svg xmlns=\"http://www.w3.org/2000/svg\" id=\"{id}\" viewBox=\"0 0 1170 540\" width=\"1170\" height=\"540\"><defs>{BathDefs()}</defs>{body}</svg>";
        File.WriteAllText(Path.Combine(dir, "tub-back.svg"), Doc(TubBack(), "artTubBack"));
        File.WriteAllText(Path.Combine(dir, "tub-front.svg"), Doc(TubFront(), "artTubFront"));
        File.WriteAllText(Path.Combine(dir, "taps.svg"), Doc(Taps(false), "artTaps"));
        string shower = $"<path d=\"M845 300q40-60 20-150\" stroke=\"url(#chrome)\" stroke-width=\"8\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M845 300q40-60 20-150\" stroke=\"{BR}\" stroke-width=\"1.5\" fill=\"none\" opacity=\".5\"/><g id=\"showerHead\" transform=\"translate(866 150) rotate(-25)\"><rect x=\"-6\" y=\"-6\" width=\"12\" height=\"30\" rx=\"5\" fill=\"url(#chrome)\" stroke=\"{BR}\" stroke-width=\"2.4\"/><ellipse cx=\"0\" cy=\"-10\" rx=\"20\" ry=\"9\" fill=\"url(#chrome)\" stroke=\"{BR}\" stroke-width=\"2.6\"/></g>";
        File.WriteAllText(Path.Combine(dir, "shower.svg"), Doc(shower, "artShower"));
        Console.WriteLine("bath art -> " + dir);
        return 0;
    }
}
