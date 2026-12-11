// Drop the Beat's rules (2026-12-11, the sketch's prototypes/dance-club/src/engine.js, line for line; no drawing, no sound):
// the 10 clips (5 pairs, A the verse ending in a build, B the chorus: the drop), the build (8 slots, 2 rows of 4, played
// 1..8, empty ones skipped) as the song's timeline (Plan), how good the song is (BuildScore 0..100: clips used 5 each, pairs
// joined 12 each up to 4 and 12 more for the first, minus 4 a clash), the crowd's hype while it plays (Hype: it starts at
// 55 % of the score and sags back to it, each clip that begins bumps it: a pair joined most, a clash none), the stars and
// the rewards (Shh! Sleepover's SleepRewards at the MEDIUM rates: fun +10 / +30 / +55 / +75 x 1.15, coins 0 / 10 / 15 / 20).
// Also the song's sound cues (Cues: which clip starts when, the boom on a joined drop, the rough transition before a clash,
// the end's crash), what music.js schedules on the audio clock. tools/unity/club-beat-test checks all of it against
// engine.js run in node. Pure C#.
using System;
using System.Collections.Generic;

namespace SquishSquad.Games.Club.Beat
{
    public enum Join { None, Joined, Same, Clash }

    public sealed class BeatPair
    {
        public string Name, Style; public double Bpm; public string[] Cols;
    }

    public sealed class BeatTrack
    {
        public string Id; public int Pair; public char Side; public string Name, Part, Style, Color; public string[] Cols; public double Bpm; public int Bars;
        /// <summary>Its sections: name and bars (A: intro 1, groove 2, build 1; B: drop 6).</summary>
        public (string name, int bars)[] Form;
    }

    public sealed class BeatClip
    {
        public int Slot, Track; public BeatTrack T;
        public double Start, Dur, End, Spb, Bpm; public int Beats, Beat0; public Join Join;
    }

    public sealed class BeatPlan
    {
        public readonly List<BeatClip> Clips = new List<BeatClip>(8);
        public double Length; public int Beats;
    }

    public struct BeatScore { public int Total, Fill, Joins, Clashes; }

    public static class BeatRules
    {
        public const int Slots = 8, PerRow = 4;

        public static readonly BeatPair[] Pairs =
        {
            new BeatPair { Name = "Bubblegum Bounce", Style = "happy pop", Bpm = 100, Cols = new[] { "#ff5fa8", "#ffd84a", "#4fe3ff" } },
            new BeatPair { Name = "Neon Paws", Style = "synthwave", Bpm = 108, Cols = new[] { "#3fe0ff", "#ff3fd0", "#9b6bff" } },
            new BeatPair { Name = "Jelly Jam", Style = "disco funk", Bpm = 116, Cols = new[] { "#ffa53d", "#5dff8a", "#ff5f7e" } },
            new BeatPair { Name = "Laser Kitty", Style = "rave", Bpm = 124, Cols = new[] { "#5dff8a", "#b06bff", "#3fe0ff" } },
            new BeatPair { Name = "Moon Mochi", Style = "lo-fi", Bpm = 92, Cols = new[] { "#b06bff", "#ff9ad0", "#6bd5ff" } },
        };
        static readonly (string, int)[] FormA = { ("intro", 1), ("groove", 2), ("build", 1) }, FormB = { ("drop", 6) };
        public static readonly BeatTrack[] Tracks = MakeTracks();
        static BeatTrack[] MakeTracks()
        {
            var o = new List<BeatTrack>();
            for (int p = 0; p < Pairs.Length; p++)
                foreach (char side in new[] { 'A', 'B' })
                {
                    var P = Pairs[p]; var form = side == 'A' ? FormA : FormB; int bars = 0; foreach (var s in form) bars += s.Item2;
                    o.Add(new BeatTrack { Id = (p + 1) + side.ToString(), Pair = p, Side = side, Name = P.Name, Part = side == 'A' ? "verse" : "chorus", Style = P.Style, Color = P.Cols[0], Cols = P.Cols, Bpm = P.Bpm, Bars = bars, Form = form });
                }
            return o.ToArray();
        }

        /// <summary>An empty build: 8 slots, each -1 (empty) or a clip's index.</summary>
        public static int[] EmptySong() { var s = new int[Slots]; for (int i = 0; i < Slots; i++) s[i] = -1; return s; }

        /// <summary>A build read back from the device ("1A,-,..." or the indexes): only what's valid.</summary>
        public static int[] Clean(string saved)
        {
            var o = EmptySong();
            if (string.IsNullOrEmpty(saved)) return o;
            var parts = saved.Split(',');
            for (int i = 0; i < Slots && i < parts.Length; i++)
                if (int.TryParse(parts[i], System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out int t) && t >= 0 && t < Tracks.Length) o[i] = t;
            return o;
        }
        public static string Save(int[] slots)
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < Slots; i++) { if (i > 0) sb.Append(','); sb.Append(slots[i] >= 0 ? slots[i].ToString(System.Globalization.CultureInfo.InvariantCulture) : "-"); }
            return sb.ToString();
        }

        // how a clip meets the one before it (engine.js meet)
        static Join Meet(BeatTrack a, BeatTrack b) => a == null ? Join.None : a.Pair != b.Pair ? Join.Clash : a.Side == 'A' && b.Side == 'B' ? Join.Joined : Join.Same;

        /// <summary>The build as the song's timeline (engine.js plan).</summary>
        public static BeatPlan Plan(int[] slots)
        {
            var p = new BeatPlan(); double t = 0; int beat0 = 0; BeatClip prev = null;
            for (int i = 0; i < slots.Length; i++)
            {
                int s = slots[i]; if (s < 0) continue;
                var T = Tracks[s]; double spb = 60 / T.Bpm; int beats = T.Bars * 4; double dur = beats * spb;
                var c = new BeatClip { Slot = i, Track = s, T = T, Start = t, Dur = dur, End = t + dur, Spb = spb, Bpm = T.Bpm, Beats = beats, Beat0 = beat0, Join = Meet(prev?.T, T) };
                p.Clips.Add(c); prev = c; t += dur; beat0 += beats;
            }
            p.Length = t; p.Beats = beat0;
            return p;
        }
        /// <summary>The clip playing at song time t (the first before the song starts).</summary>
        public static BeatClip ClipAt(BeatPlan p, double t)
        {
            BeatClip c = p.Clips.Count > 0 ? p.Clips[0] : null;
            for (int i = 0; i < p.Clips.Count; i++) if (t >= p.Clips[i].Start) c = p.Clips[i];
            return c;
        }
        public static int ClipIndexAt(BeatPlan p, double t)
        {
            int c = p.Clips.Count > 0 ? 0 : -1;
            for (int i = 0; i < p.Clips.Count; i++) if (t >= p.Clips[i].Start) c = i;
            return c;
        }
        /// <summary>The song's beat at t, counted across the whole song.</summary>
        public static double BeatAt(BeatPlan p, double t) { var c = ClipAt(p, Math.Max(0, t)); return c != null ? c.Beat0 + (t - c.Start) / c.Spb : 0; }

        /// <summary>How good the song is (engine.js buildScore).</summary>
        public static BeatScore Score(BeatPlan p)
        {
            int n = p.Clips.Count;
            if (n == 0) return new BeatScore();
            int joins = 0, clashes = 0;
            foreach (var c in p.Clips) { if (c.Join == Join.Joined) joins++; else if (c.Join == Join.Clash) clashes++; }
            double raw = 40.0 * n / Slots + 12 * Math.Min(4, joins) + 12 * (joins >= 1 ? 1 : 0) - 4 * clashes;
            int total = (int)Math.Max(0, Math.Min(100, JsRound(raw)));
            return new BeatScore { Total = total, Fill = n, Joins = joins, Clashes = clashes };
        }
        /// <summary>JS Math.round (halves up).</summary>
        public static double JsRound(double v) => Math.Floor(v + 0.5);

        // ---- the hype ----
        public static readonly (double from, string name)[] Bands = { (0, "low"), (25, "groove"), (50, "hype"), (80, "wild") };
        public static string BandOf(double e) { string b = "low"; foreach (var (v, n) in Bands) if (e >= v) b = n; return b; }

        public sealed class Hype
        {
            public readonly double Floor; public double H, T, Sum; public int ClipN; public string Band;
            public Hype(double build) { Floor = 0.55 * build; H = Floor; Band = BandOf(H); }
            /// <summary>A clip began.</summary>
            public void Clip(Join j) { ClipN++; H = Math.Min(100, H + (j == Join.Joined ? 22 : j == Join.Clash ? 0 : 8)); }
            /// <summary>The song moved on to t: the hype sags to its floor. The new band when it changed, else null.</summary>
            public string Step(double t)
            {
                double dt = Math.Max(0, Math.Min(0.1, t - T)); T = t;
                H = Floor + (H - Floor) * Math.Exp(-0.25 * dt); Sum += H * dt;
                var b = BandOf(H); bool changed = b != Band; Band = b; return changed ? b : null;
            }
            public double Avg => T > 0 ? Sum / T : Floor;
        }

        public const double Star2 = 45, Star3 = 70;
        public static double Final(double build, double hype) => 0.6 * build + 0.4 * hype;
        public static int Stars(double build, double hype) { double f = Final(build, hype); return 1 + (f >= Star2 ? 1 : 0) + (f >= Star3 ? 1 : 0); }

        // ---- the rewards (SleepRewards at MEDIUM; the fun need 'f') ----
        public static readonly int[] FunByStars = { 10, 30, 55, 75 };
        public const double FunBoost = 1.15, SetCoinBase = 10;
        public static readonly double[] CoinStar = { 0, 1, 1.5, 2 };
        static int St(int s) => Math.Max(0, Math.Min(3, s));
        public static double FunGain(int stars) => Math.Min(100, Math.Round(FunByStars[St(stars)] * FunBoost, MidpointRounding.AwayFromZero));
        public static double FunAfter(double f, int stars) => Math.Min(100, Math.Max(0, double.IsNaN(f) ? 0 : f) + FunGain(stars));
        public static int Coins(int stars) => (int)Math.Round(SetCoinBase * CoinStar[St(stars)], MidpointRounding.AwayFromZero);

        // ---- the song's sound cues (music.js start / tick: what's scheduled when, in song seconds) ----
        public enum CueKind { Clip, Boom, Rough, End }
        public struct Cue { public CueKind Kind; public double T; public int Track; public double Dur; }

        /// <summary>What music.js plays for a plan, in order of time: each clip from its start for its length (its sound
        /// rendered as the synth plays it: Resources/Audio/club/beat/&lt;id&gt;.wav), the boom on a drop its partner led into (the
        /// first beat of a joined B), the rough transition 0.33 s before a clash (a filter closing over the clip before and a
        /// record stopping), the crash and kick 0.01 s before the end.</summary>
        public static List<Cue> Cues(BeatPlan p)
        {
            var o = new List<Cue>();
            foreach (var c in p.Clips)
            {
                if (c.Join == Join.Clash) o.Add(new Cue { Kind = CueKind.Rough, T = c.Start - 0.33, Track = c.Track, Dur = 0.33 });
                o.Add(new Cue { Kind = CueKind.Clip, T = c.Start, Track = c.Track, Dur = c.Dur });
                if (c.Join == Join.Joined && c.T.Side == 'B') o.Add(new Cue { Kind = CueKind.Boom, T = c.Start, Track = c.Track });
            }
            if (p.Clips.Count > 0) o.Add(new Cue { Kind = CueKind.End, T = p.Length - 0.01, Track = -1 });
            o.Sort((a, b) => a.T.CompareTo(b.T));
            return o;
        }

        /// <summary>A clip's tap preview (music.js preview): its two best bars, twice (A: bars 2-3, the groove; B: bars 1-2 of the
        /// drop): where in its rendered sound they start and how long they are (s).</summary>
        public static (double from, double len) Preview(int track)
        {
            var T = Tracks[track]; double bar = 4 * 60 / T.Bpm;
            return (T.Side == 'A' ? bar : 0, 2 * bar);
        }
    }
}
