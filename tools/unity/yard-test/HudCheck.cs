// `hudcheck <game|made> [frames] [out]` (2026-12-27): what the yard games' HUD draws (YardGameModel.Draw), frame by frame, as
// one line of text a frame (each piece's key, markup, box, place, opacity; the tap regions) to <out>, and what a frame of it
// costs: garbage and time. Two builds' files are the same when a change to the HUD changed nothing that's drawn:
//   a game: opened, PLAY, then tapped at set moments (the realm's own seeded random), its results card too if it gets there
//   made:   made-up states, seeded, most of them kept for some frames as a game's are: pills, buttons, toasts, combos, hearts,
//           chips, a finger held, the intro's sheet and chooser, the results; on two screens
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;
using SquishSquad.Games.Yard.View;

static partial class Program
{
    static int HudCheck(string what, int frames, string outFile)
    {
        SquishSquad.Ui.UiFont.ReadJson = n => File.ReadAllText(Res("Fonts/" + n + ".json"));
        SquishSquad.Ui.UiFont.ParseJson = j => System.Text.Json.JsonSerializer.Deserialize<SquishSquad.Ui.UiFontData>(j, new System.Text.Json.JsonSerializerOptions { IncludeFields = true });
        SquishSquad.Ui.SvgText.Install();
        using var o = outFile != null ? new StreamWriter(outFile) : null;
        long bytes = 0, ticks = 0; int counted = 0, pieces = 0; var phases = new SortedDictionary<string, int>();
        void Frame(YardGameModel gm, YardUi u, double now, bool count)
        {
            long b0 = GC.GetAllocatedBytesForCurrentThread(), t0 = Stopwatch.GetTimestamp();
            var list = gm.Draw(u, now);
            long t1 = Stopwatch.GetTimestamp(), b1 = GC.GetAllocatedBytesForCurrentThread();
            if (count) { bytes += b1 - b0; ticks += t1 - t0; counted++; }
            pieces += list.Count; phases[u.Phase] = phases.TryGetValue(u.Phase, out var pn) ? pn + 1 : 1;
            if (o == null) return;
            string R(double v) => v.ToString("R", CultureInfo.InvariantCulture);
            var sb = new StringBuilder(u.Phase);
            foreach (var d in list)
            {
                ulong h = 14695981039346656037; foreach (char c in d.Svg ?? "") h = (h ^ c) * 1099511628211;
                sb.Append(" [").Append(d.Key.Replace("\n", " ")).Append(' ').Append(d.Svg?.Length ?? -1).Append(':').Append(h.ToString("x16")).Append(' ').Append(R(d.W)).Append(' ').Append(R(d.H)).Append(' ').Append(R(d.Margin)).Append(' ').Append(R(d.Opacity))
                    .Append(' ').Append(R(d.M.A)).Append(' ').Append(R(d.M.B)).Append(' ').Append(R(d.M.C)).Append(' ').Append(R(d.M.D)).Append(' ').Append(R(d.M.E)).Append(' ').Append(R(d.M.F));
                if (d.Sweep != null) sb.Append(" sweep ").Append(R(d.Sweep.X)).Append(' ').Append(R(d.Sweep.Y)).Append(' ').Append(R(d.Sweep.Left));
                sb.Append(']');
            }
            foreach (var h in gm.Hits) sb.Append(" <").Append(h.id).Append(' ').Append(R(h.x)).Append(' ').Append(R(h.y)).Append(' ').Append(R(h.w)).Append(' ').Append(R(h.h)).Append('>');
            o.WriteLine(sb.ToString());
        }
        if (what == "made") Made(frames, Frame);
        else
        {
            if (!YardJs.Open(what, "mittens")) { Console.Error.WriteLine("no game " + what); return 1; }
            var gm = new YardGameModel(832, 384); double now = 0;
            for (int i = 0; i < 60; i++) { RigHost.Frame(16); now += 16; Frame(gm, YardJs.Ui(), now, false); }
            YardJs.Click("play");
            for (int i = 0; i < frames; i++)
            {
                RigHost.Frame(16); now += 16;
                if (i % 90 == 45) { YardJs.Pointer("pointerdown", 390 + i % 200 - 100, 200); gm.Held = i % 180 == 45 ? "back" : "btn:1"; }
                if (i % 90 == 63) { YardJs.Pointer("pointerup", 390 + i % 160 - 80, 120); gm.Held = null; }
                var u = YardJs.Ui();
                Frame(gm, u, now, u.Phase == "play" && i > 60);
            }
        }
        Console.WriteLine($"  {what}: hud {bytes / Math.Max(1, counted) / 1024.0:0.0} KB, {ticks * 1000.0 / Stopwatch.Frequency / Math.Max(1, counted):0.000} ms a frame over {counted} frames; {pieces} pieces; phases {string.Join(", ", System.Linq.Enumerable.Select(phases, p => p.Key + " " + p.Value))}");
        return 0;
    }

    static void Made(int frames, Action<YardGameModel, YardUi, double, bool> frame)
    {
        var r = new Random(20261227);
        string Pick(params string[] a) => a[r.Next(a.Length)];
        string New(string s) => s == null ? null : new string(s.ToCharArray());   // (a state's texts are new strings each frame, as parsed from JSON)
        var sizes = new[] { new YardGameModel(832, 384), new YardGameModel(683, 411) };
        double now = 0; int id = 1; var gm = sizes[0];
        for (int f = 0; f < frames;)
        {
            gm = sizes[r.Next(4) == 0 ? 1 : 0];
            gm.Popup = r.Next(3) > 0; gm.Pictures = r.Next(2) == 0; gm.Behind = r.Next(12) == 0; gm.Held = r.Next(3) == 0 ? Pick("back", "btn:0", "pad:1", "go") : null;
            if (r.Next(6) == 0) gm.Pick(r.Next(2) == 0, now);
            if (r.Next(10) == 0) gm.Note(Pick("Buy the gold hoop", "Get a slide first"), now);
            string phase = r.Next(6) == 0 ? "intro" : r.Next(8) == 0 ? "result" : "play", title = Pick("Hoop Shot", "Slide & Splash", "Hopscotch", "", "A very long name of a game that has to shrink"), score = Pick("", "0", "7", "128", "4,210"), time = Pick("", "0:45", "0:07", "12", "9"),
                hint = Pick("", "Tap to throw", "Hold and let go when the ring is green, then do it all again without a miss", "Swipe"), chip = r.Next(5) == 0 ? Pick("LEVEL 3", "EASY") : "", icon = Pick("", "hoop", "goal", "nothing"), chipCol = Pick("#e8681c", "#26a94e");
            bool hurry = r.Next(3) == 0; int hearts = r.Next(5) - 1, combo = r.Next(3) == 0 ? r.Next(9) : -1, won = r.Next(6), coins = combo >= 0 ? r.Next(40) : 0, cid = combo >= 0 ? r.Next(5) : 0, from = r.Next(4), to = from + r.Next(5);
            int nPills = r.Next(4) == 0 ? 1 + r.Next(2) : 0, nBar = r.Next(5) == 0 ? 1 + r.Next(4) : 0, nPad = r.Next(5) == 0 ? 2 : 0, nToast = r.Next(3) == 0 ? 1 + r.Next(3) : 0, spans = r.Next(4);
            string css = Pick("top: 14%; left: 50%; transform: translateX(-50%)", "right: 3%; top: 20%; font-size: 15px; padding: 4px 9px; display: flex; gap: 6px", "left:4%;top:30%;padding:5px", "right:auto;left:10%"), pill = Pick("3 / 5", "WIND 12", "");
            int t0 = id; id += nToast; bool big = r.Next(2) == 0, opts = r.Next(2) == 0; string tt = Pick("Swish!", "+2", "Oh no"), tc = Pick("#ffffff", "#ffd84a");
            for (int k = 0, n = 1 + r.Next(30); k < n && f < frames; k++, f++)
            {
                now += 16 + r.Next(3);
                var u = new YardUi { Phase = phase, Title = New(title), Score = New(score), Time = New(time), Hint = New(hint), Chip = New(chip), ChipColor = chipCol, Hurry = hurry, Hearts = hearts, TimeIcon = New(icon), ComboN = combo, ComboCoins = coins, ComboId = cid, ComboWon = won, ComboFrom = from, ComboTo = to, ComboX = 400, ComboY = 90 };
                for (int i = 0; i < nPills; i++) { var p = new YardUi.Pill { Css = New(css), Text = New(pill) + i }; for (int s = 0; s < spans; s++) p.Spans.Add((New("o") + s + (k > 12 ? "x" : ""), s == 1 ? "" : New(tc))); u.Pills.Add(p); }
                if (nBar > 0) { u.Bar = new YardUi.Buttons { Css = "" }; for (int i = 0; i < nBar; i++) u.Bar.List.Add(new YardUi.Button { Label = New("Hop" + i), Color = New("#e8681c"), Css = "", Icon = i % 2 == 0 ? New("<svg viewBox=\"0 0 24 24\"><path d=\"M4 4 L20 20\" stroke=\"currentColor\"/></svg>") : "" }); }
                for (int i = 0; i < nPad; i++) u.Pad.Add((i == 1, ""));
                if (k < 20) for (int i = 0; i < nToast; i++) u.Toasts.Add(new YardUi.Toast { Id = t0 + i, Text = New(tt), Color = New(tc), X = 40 + i * 9 + k * 0.25, Y = 50, Big = big });
                if (phase == "intro")
                {
                    u.IntroSheet = new YardUi.Intro { Best = "12", Color = "#ff9a3c" }; u.IntroSheet.How.Add(New("Tap to throw the ball")); u.IntroSheet.How.Add(New("Three misses and the game is over"));
                    if (opts) { u.IntroSheet.Opts.Add((New("Wood"), true, "")); u.IntroSheet.Opts.Add((New("Gold"), false, New("Gold hoop"))); u.IntroSheet.Lens.Add((New("Short"), k < 9, "")); u.IntroSheet.Lens.Add((New("Long"), k >= 9, "")); }
                }
                if (phase == "result") { u.Res = new YardUi.Result { Title = New("Well done"), Score = New(score), Sub = New("Best 12"), Coins = New("+12 coins"), Best = 4, Stars = r.Next(4) }; u.Res.Buttons.Add("again"); u.Res.Buttons.Add("back"); if (k > 3) u.Res.Paid(12, k > 15, k > 6, coins); }
                frame(gm, u, now, phase == "play");
            }
        }
    }
}
