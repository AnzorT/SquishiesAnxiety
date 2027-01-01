// A minute of Drop the Beat as Unity draws it, 30 frames a second (tools/unity/videos/render.mjs): WHO'S DANCING, LET'S
// DANCE, the build (the song list swiped, four pairs dragged into the slots), PLAY, the song to its end, the result, PLAY
// AGAIN; all through the screen's own touches.
//   dotnet run -c Release --project tools/unity/club-beat-test -- video <dir> [seconds]
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using SquishSquad.Games.Club.Beat;

static partial class Program
{
    static int Video(string dir, double seconds)
    {
        BootRig(); Directory.CreateDirectory(dir);
        double now = 1000; string save = ""; int coins = 0; var photos = new TestPhotos();
        var v = new BeatFlowView(SW, SH, Array.ConvertAll(Own12, x => x == "nimbo" ? "peachy" : x), () => now) { NameOf = Cap, Photos = photos, StillSize = StillSizeOf, LoadSave = () => save, SaveSave = s => save = s, Coins = c => coins += c };
        const BindingFlags BF = BindingFlags.NonPublic | BindingFlags.Instance;
        double P(string n) => Convert.ToDouble(typeof(BeatFlowView).GetField(n, BF).GetValue(v));
        double k = P("_k"), ox = P("_ox"), oy = P("_oy");
        var wg = typeof(BeatFlowView).GetField("_wg", BF).GetValue(v); double ListX() => Convert.ToDouble(wg.GetType().GetField("X").GetValue(wg));
        double fx = 0, fy = 0, fo = 0; bool held = false;
        void Down(double x, double y) { fx = ox + x * k; fy = oy + y * k; held = true; v.Down((float)fx, (float)fy); }
        void Move(double x, double y) { fx = ox + x * k; fy = oy + y * k; v.Move((float)fx, (float)fy); }
        void Up() { held = false; v.Up((float)fx, (float)fy); }
        IEnumerable Wait(double ms) { for (double t = 0; t < ms; t += 1000 / 60.0) yield return null; }
        IEnumerable Tap(double x, double y) { Down(x, y); foreach (var _ in Wait(140)) yield return null; Up(); }
        IEnumerable Drag(double x0, double y0, double x1, double y1, double ms, double hold, double arc = 0)
        {
            Down(x0, y0); foreach (var _ in Wait(60)) yield return null;
            int n = (int)(ms * 60 / 1000); for (int i = 1; i <= n; i++) { double u = (double)i / n, e = u * u * (3 - 2 * u); Move(x0 + (x1 - x0) * e, y0 + (y1 - y0) * e - Math.Sin(u * Math.PI) * arc); yield return null; }
            for (double t = 0; t < hold; t += 1000 / 60.0) { Move(x1, y1); yield return null; }
            Up();
        }
        double ly = BeatStage.LstY + 52;
        IEnumerable ListTo(int track)
        {
            for (int i = 0; i < 6 && Math.Abs(ListX() - track * BeatStage.CardP) > 4; i++)
            {
                double by = Math.Max(-190, Math.Min(190, track * BeatStage.CardP - ListX()));
                double a = BeatStage.LstX + (by > 0 ? 202 : 10);
                foreach (var _ in Drag(a, ly, a - by - Math.Sign(by) * 6, ly, 300, 90)) yield return null;
                foreach (var _ in Wait(260)) yield return null;
            }
        }
        IEnumerable Put(int track, int slot)
        {
            double x = BeatStage.LstX + 4 + track * BeatStage.CardP - ListX() + 50;
            foreach (var _ in Drag(x, ly, BeatStage.SlotX(slot) + BeatStage.SlW / 2, BeatStage.SlotY(slot) + BeatStage.SlH / 2, 520, 80, 40)) yield return null;
            foreach (var _ in Wait(300)) yield return null;
        }
        IEnumerable Script()
        {
            foreach (var _ in Wait(2300)) yield return null;
            foreach (var _ in Tap(BeatCards.InX + BeatCards.InW / 2, P("_btnTop") + 31)) yield return null;   // LET'S DANCE
            foreach (var _ in Wait(1000)) yield return null;
            // the whole song, eight parts: each pair's verse, then its chorus
            int slot = 0; foreach (int first in new[] { 0, 4, 2, 6 })
            {
                foreach (var _ in ListTo(first)) yield return null;
                foreach (var _ in Put(first, slot++)) yield return null; foreach (var _ in Put(first + 1, slot++)) yield return null;
            }
            foreach (var _ in Wait(350)) yield return null;
            foreach (var _ in Tap(BeatStage.PlayBox[0] + 48, BeatStage.PlayBox[1] + 37)) yield return null;
            while (true)
            {
                if (v.Now.ToString() == "Result") { foreach (var _ in Wait(6000)) yield return null; foreach (var _ in Tap((701 - ox) / k, (327 - oy) / k)) yield return null; foreach (var _ in Wait(1500)) yield return null; }   // PLAY AGAIN
                yield return null;
            }
        }
        var run = Script().GetEnumerator(); int nf = 0; var last = ""; long bytes = 0;
        for (int f = 0; nf < seconds * 30; f++)
        {
            now += 1000 / 60.0; run.MoveNext(); var l = v.Pieces();
            fo = held ? 1 : Math.Max(0, fo - 0.12);
            if (f % 2 == 0)
            {
                var svg = Compose(v, l, photos);
                if (fo > 0) svg = svg.Substring(0, svg.LastIndexOf("</svg>", StringComparison.Ordinal)) + $"<circle cx=\"{Fs(fx)}\" cy=\"{Fs(fy)}\" r=\"18\" fill=\"#ffffff\" fill-opacity=\"{Fs(0.5 * fo)}\" stroke=\"#3a2a4a\" stroke-opacity=\"{Fs(0.55 * fo)}\" stroke-width=\"2\"/></svg>";
                File.WriteAllText(Path.Combine(dir, $"f{nf++:00000}.svg"), svg); bytes += svg.Length;
            }
            var st = v.Now + " " + save; if (st != last) { Console.WriteLine($"{nf / 30.0:0.0} s: {st}"); last = st; }
        }
        Console.WriteLine($"beat: {nf} frames, {bytes / nf / 1024} KB each, coins {coins}");
        return 0;
    }
}
