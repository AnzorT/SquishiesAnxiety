// The Game Park's quick games (2026-12-12, the user: "add these games to the game park ... these games will not have
// blitz mode and regular mode. for each game there will be like a level counter and after x amount of level we will add
// something that makes it difficult"; the ideas: prototypes/park-ideas, GAMES.md). One run with three hearts. Each game's
// successes (a hug, a right guess, a finished nap, a delivery, a wall passed) fill the LEVEL bar; every PerLevel of them
// the level goes up, everything gets a little faster (P, the pace GAMES.md's speed-up eased by level instead of time) and
// at set levels a new twist comes in (the game's Twists, shown on a card that pauses the run). The score multiplier is
// the level (x1 .. x10). Plain C#: no UnityEngine.
using System;
using System.Collections.Generic;

namespace SquishSquad.Games.Park
{
    /// <summary>A twist the run brings in at a level: its name and one line on what changes.</summary>
    public readonly struct ParkTwist
    {
        public readonly int Level; public readonly string Name, Text;
        public ParkTwist(int level, string name, string text) { Level = level; Name = name; Text = text; }
    }

    /// <summary>A pop-up word over the game (a yard toast): world units, colour, big (a banner).</summary>
    public struct ParkFloat { public string Text, Color; public double X, Y; public bool Big; }

    /// <summary>A burst of little things flying out (hearts, stars, sparks, dots): world units.</summary>
    public struct ParkBurst { public string Kind, Color; public double X, Y, Spread, Size, Up; public int N; }

    public sealed class ParkRun
    {
        public readonly Random Rng;
        public ParkRun(int seed) { Rng = new Random(seed); }

        /// <summary>Successes a level.</summary>
        public int PerLevel = 6;
        /// <summary>The bar's size at a level (IParkLevelSize); null: PerLevel at every level.</summary>
        public Func<int, int> PerLevelAt;
        public int Hearts = 3, MaxHearts = 3, Level = 1, Progress;
        /// <summary>The last level (0: none): there the bar stays full and the run goes on.</summary>
        public int MaxLevel;
        public long Score;
        /// <summary>Seconds played (not counting the twist cards' pauses).</summary>
        public double T;
        /// <summary>An animation clock that runs in every phase (bobbing, blinking): seconds.</summary>
        public double Clock;
        public bool Playing, Over;
        /// <summary>Successes in all (hugs, right answers, naps, deliveries, walls).</summary>
        public int Count;

        // the pace: 0 at level 1, toward 1 (GAMES.md's top speed) as levels go by; between levels it moves with the bar,
        // so a level's speed-up comes in gradually. Level 3 ~ 0.47, 5 ~ 0.70, 8 ~ 0.86, 12 ~ 0.95.
        public const double Tau = 3.3;
        public double P => 1 - Math.Exp(-((Level - 1) + Math.Min(1, (double)Progress / Math.Max(1, PerLevel)) * 0.6) / Tau);
        public double At(double easy, double hard) => easy + (hard - easy) * P;
        public int Mult => Math.Min(10, Level);

        public readonly List<ParkFloat> Floats = new List<ParkFloat>();
        public readonly List<ParkBurst> Bursts = new List<ParkBurst>();
        public readonly List<(string name, double rate, double vol)> Sounds = new List<(string, double, double)>();
        /// <summary>Levels reached since the view last looked.</summary>
        public readonly List<int> LevelUps = new List<int>();
        /// <summary>A heart lost since the view last looked (the hearts shake).</summary>
        public bool HeartHit;

        /// <summary>Adds `pts` times the level's multiplier; returns what was added.</summary>
        public long Add(double pts)
        {
            long n = (long)Math.Round(pts * Mult);
            if (n > 0) Score += n;
            return n;
        }
        /// <summary>Adds `pts` as they are (a point a second for a level seesaw).</summary>
        public void AddRaw(long pts) { if (pts > 0) Score += pts; }

        /// <summary>A success: the level bar fills; a full bar is the next level.</summary>
        public void Success(int n = 1)
        {
            if (Over) return;
            Count += n; Progress += n;
            while (Progress >= PerLevel)
            {
                if (MaxLevel > 0 && Level >= MaxLevel) { Progress = PerLevel; break; }
                Progress -= PerLevel; Level++; LevelUps.Add(Level);
                if (PerLevelAt != null) PerLevel = Math.Max(1, PerLevelAt(Level));
            }
        }

        /// <summary>A heart lost; the run is over at none.</summary>
        public void Hurt()
        {
            if (Over || DevTools.God) return;   // (Developer mode's god mode: nothing lost)
            Hearts = Math.Max(0, Hearts - 1); HeartHit = true;
            if (Hearts <= 0) Over = true;
        }

        public void Float(string text, double x, double y, string color, bool big = false) => Floats.Add(new ParkFloat { Text = text, X = x, Y = y, Color = color, Big = big });
        /// <summary>"+N" with the multiplier already in N.</summary>
        public void Points(long n, double x, double y, string color) { if (n > 0) Float("+" + n, x, y, color); }
        public void Burst(string kind, double x, double y, int n, double spread = 120, double size = 26, string color = null, double up = 30) =>
            Bursts.Add(new ParkBurst { Kind = kind, X = x, Y = y, N = n, Spread = spread, Size = size, Color = color, Up = up });
        public void Sfx(string name, double rate = 1, double vol = 1) => Sounds.Add((name, rate, vol));

        // ---- helpers
        public double Rand(double a, double b) => a + Rng.NextDouble() * (b - a);
        public int RandI(int a, int b) => a + Rng.Next(b - a + 1);
        public bool Chance(double p) => Rng.NextDouble() < p;
        public T Pick<T>(IList<T> a) => a[Rng.Next(a.Count)];
        public List<T> Shuffle<T>(IEnumerable<T> src)
        {
            var a = new List<T>(src);
            for (int i = a.Count - 1; i > 0; i--) { int j = Rng.Next(i + 1); var t = a[i]; a[i] = a[j]; a[j] = t; }
            return a;
        }
        public static double Clamp(double v, double a, double b) => v < a ? a : v > b ? b : v;
        public static double Lerp(double a, double b, double t) => a + (b - a) * t;
    }
}
