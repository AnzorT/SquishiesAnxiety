// Drop the Beat's rules as the port has them, for rules.mjs to check against the sketch's engine.js: random builds (and a
// few made by hand), each one's plan (every clip's start, length, beats and join), its score, the hype played through it
// at the game's steps, its stars, the rewards, the clean/save round trip, the previews and the sound cues.
//   dotnet run -c Release -- rules > out/rules.json && node rules.mjs out/rules.json
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SquishSquad.Games.Club.Beat;

static partial class Program
{
    static string N(double v) => v.ToString("R", CultureInfo.InvariantCulture);
    static string J(Join j) => j == Join.None ? "null" : "\"" + (j == Join.Joined ? "joined" : j == Join.Same ? "same" : "clash") + "\"";
    static int Rules()
    {
        var rnd = new Random(7);
        var songs = new List<int[]>
        {
            BeatRules.EmptySong(),
            new[] { 0, 1, -1, -1, -1, -1, -1, -1 },
            new[] { 0, 1, 4, 5, 6, 7, -1, -1 },
            new[] { 0, 1, 2, 3, 4, 5, 6, 7 },
            new[] { 1, 0, 1, 0, 9, 8, 9, 8 },
            new[] { -1, 3, -1, 2, -1, 0, 1, -1 },
        };
        for (int i = 0; i < 300; i++) { var s = new int[8]; for (int j = 0; j < 8; j++) s[j] = rnd.NextDouble() < 0.25 ? -1 : rnd.Next(BeatRules.Tracks.Length); songs.Add(s); }
        var o = new StringBuilder("{\"songs\":[");
        bool first = true;
        foreach (var s in songs)
        {
            if (!first) o.Append(','); first = false;
            var p = BeatRules.Plan(s); var sc = BeatRules.Score(p);
            o.Append("{\"slots\":[").Append(string.Join(",", Array.ConvertAll(s, x => x.ToString()))).Append("],\"save\":\"").Append(BeatRules.Save(s)).Append("\",\"clean\":[").Append(string.Join(",", Array.ConvertAll(BeatRules.Clean(BeatRules.Save(s)), x => x.ToString()))).Append("]");
            o.Append(",\"clips\":[");
            for (int i = 0; i < p.Clips.Count; i++) { var c = p.Clips[i]; if (i > 0) o.Append(','); o.Append($"{{\"slot\":{c.Slot},\"track\":{c.Track},\"start\":{N(c.Start)},\"dur\":{N(c.Dur)},\"beats\":{c.Beats},\"beat0\":{c.Beat0},\"join\":{J(c.Join)}}}"); }
            o.Append($"],\"length\":{N(p.Length)},\"beats\":{p.Beats},\"score\":{{\"total\":{sc.Total},\"fill\":{sc.Fill},\"joins\":{sc.Joins},\"clashes\":{sc.Clashes}}}");
            // the hype through the song at the game's 50 ms steps (step, then the clip that began)
            if (p.Clips.Count > 0)
            {
                var hy = new BeatRules.Hype(sc.Total); int ci = -1; var bands = new StringBuilder();
                for (double t = 0; t <= p.Length + 1e-9; t += 0.05)
                {
                    var b = hy.Step(t); if (b != null) bands.Append(b[0]);
                    int k = BeatRules.ClipIndexAt(p, t); if (k != ci) { ci = k; hy.Clip(p.Clips[k].Join); }
                }
                int st = BeatRules.Stars(sc.Total, hy.Avg);
                o.Append($",\"hype\":{{\"h\":{N(hy.H)},\"avg\":{N(hy.Avg)},\"bands\":\"{bands}\"}},\"stars\":{st},\"coins\":{BeatRules.Coins(st)},\"funGain\":{N(BeatRules.FunGain(st))},\"funAfter\":[{N(BeatRules.FunAfter(0, st))},{N(BeatRules.FunAfter(37.5, st))},{N(BeatRules.FunAfter(95, st))}]");
                o.Append(",\"beatAt\":[");
                for (int i = 0; i < 6; i++) { if (i > 0) o.Append(','); o.Append(N(BeatRules.BeatAt(p, p.Length * i / 5.0))); }
                o.Append("],\"cues\":[");
                var cues = BeatRules.Cues(p);
                for (int i = 0; i < cues.Count; i++) { if (i > 0) o.Append(','); o.Append($"[\"{cues[i].Kind}\",{N(cues[i].T)},{cues[i].Track}]"); }
                o.Append(']');
            }
            o.Append('}');
        }
        o.Append("],\"tracks\":[");
        for (int t = 0; t < BeatRules.Tracks.Length; t++) { var T = BeatRules.Tracks[t]; var (f, l) = BeatRules.Preview(t); if (t > 0) o.Append(','); o.Append($"{{\"id\":\"{T.Id}\",\"pair\":{T.Pair},\"side\":\"{T.Side}\",\"bpm\":{N(T.Bpm)},\"bars\":{T.Bars},\"name\":\"{T.Name}\",\"part\":\"{T.Part}\",\"cols\":[\"{string.Join("\",\"", T.Cols)}\"],\"pv\":[{N(f)},{N(l)}]}}"); }
        o.Append("],\"stars\":[");
        double[][] sh = { new[] { 0.0, 0 }, new[] { 50.0, 30 }, new[] { 70.0, 70 }, new[] { 100.0, 100 }, new[] { 45.0, 45 }, new[] { 60, 37.5 } };
        for (int i = 0; i < sh.Length; i++) { if (i > 0) o.Append(','); o.Append(BeatRules.Stars(sh[i][0], sh[i][1])); }
        o.Append("]}");
        Console.WriteLine(o.ToString());
        return 0;
    }
}
