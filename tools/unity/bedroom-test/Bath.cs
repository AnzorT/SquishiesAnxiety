// The bathroom's game ideas (2026-12-01, mock-ups for the user): the rig's own bath moves on the compiled rig, posed in
// a bathroom drawn in the app's style, the HUD in the bedroom game's look (Games/Sleep/SleepArt). `bathmoves <dir>`: the
// rig's bath moves at a few moments; `bathmock <dir>`: the three ideas, one SVG each.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Sleep;
using SquishSquad.Ui;

static partial class Program
{
    static string RigInner(int id, out string vb)
    {
        var creature = RigHost.Svg(id);
        int a0 = creature.IndexOf('>') + 1, b0 = creature.LastIndexOf("</svg>", StringComparison.Ordinal);
        var m = System.Text.RegularExpressions.Regex.Match(creature.Substring(0, a0), "viewBox=\"([^\"]+)\"");
        vb = m.Success ? m.Groups[1].Value : "0 0 100 100";
        return Uniq(creature.Substring(a0, b0 - a0)).Replace("href=\"grain\"", "href=\"grain1024.png\"");
    }
    static string Creature(int id, double x, double y, double s, string extra = "")
    {
        var inner = RigInner(id, out var vb);
        return $"<svg x=\"{F(x)}\" y=\"{F(y)}\" width=\"{F(s)}\" height=\"{F(s)}\" viewBox=\"{vb}\" overflow=\"visible\" {extra}>{inner}</svg>";
    }

    static int BathMoves(string dir)
    {
        BootRig(); Directory.CreateDirectory(dir);
        string[] moves = { "bath_belly", "bath_shampoo", "bath_face", "bath_back", "bath_splash", "bath_duck", "bath_bubbles", "bath_shake", "bath_ears", "bath_soak", "bath_mask", "tub" };
        var ids = new int[moves.Length];
        for (int i = 0; i < moves.Length; i++) { ids[i] = RigHost.Mount("mittens"); for (int f = 0; f < 6; f++) RigHost.Frame(16); RigHost.Native("playMove", ids[i], "mittens", moves[i]); }
        foreach (var t in new[] { 800, 1800, 3000 })
        {
            for (int f = 0; f < (t == 800 ? 24 : t == 1800 ? 30 : 36); f++) RigHost.Frame(33.3);
            var sb = new StringBuilder("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"1200\" height=\"640\" viewBox=\"0 0 1200 640\" style=\"background:#cfe8ee\">");
            for (int i = 0; i < moves.Length; i++)
            {
                double x = (i % 6) * 200, y = (i / 6) * 320;
                sb.Append(Creature(ids[i], x + 20, y + 40, 160));
                var (wd, ww, wh) = SleepArt.Word(moves[i], 16, "#fff");
                sb.Append($"<g transform=\"translate({F(x + 100 - ww / 2)} {F(y + 230)})\">{Uniq(SleepArt.Inner(wd))}</g>");
            }
            sb.Append("</svg>");
            File.WriteAllText(Path.Combine(dir, $"moves-{t}.svg"), sb.ToString());
        }
        return 0;
    }
}
