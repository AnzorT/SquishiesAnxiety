// The Game Park's quick games (2026-12-12, the user: "add these games to the game park ... these games will not have
// blitz mode and regular mode. for each game there will be like a level counter and after x amount of level we will add
// something that makes it difficult"; the ideas: prototypes/park-ideas, GAMES.md). One run with three hearts. Each game's
// successes (a hug, a right guess, a finished nap, a delivery, a wall passed) fill the LEVEL bar; every PerLevel of them
// the level goes up, everything gets a little faster (P, the pace GAMES.md's speed-up eased by level instead of time) and
// at set levels a new twist comes in (the game's Twists, shown on a banner while the run goes on). The score multiplier is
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

    /// <summary>(2026-12-23, the user: the park's streaks "like we did in hoop shot") a run's combo: successes in a row, with a
    /// counter of its own by the top pill (YardGameArt.Combo) and coins of its own (Hoop Shot's: 2 at 3 in a row, 4 more at 6, 8 more at 10
    /// and every 5 after); all together never more than the run's own coins. As tools/unity/rig/yard-host.js YardGames.combo.</summary>
    public sealed class ParkCombo
    {
        static readonly int[] At0 = { 3, 6, 10 }, Pay0 = { 2, 4, 8 };
        readonly int[] At, Pay; readonly int Every, Last;
        /// <summary>`at`: the streaks that pay, `pay` what each does, then the last one's again every `every` (null: Hoop Shot's).</summary>
        public ParkCombo(int[] at = null, int[] pay = null, int every = 5) { At = at ?? At0; Pay = pay ?? Pay0; Every = every; Last = At[At.Length - 1]; }
        /// <summary>In a row now, the run's longest, the coins won, the last win's number and coins, and where it was (world).</summary>
        public int N, Best, Coins, Id, Won; public double X, Y;
        /// <summary>The streak that pays next, and the one before it (the counter's bar runs between them).</summary>
        public int To { get { foreach (int a in At) if (N < a) return a; return Last + Every * ((N - Last) / Every + 1); } }
        public int From { get { if (N >= Last) return Last + Every * ((N - Last) / Every); int p = 0; foreach (int a in At) if (N >= a) p = a; return p; } }
        int Pays(int n)
        {
            for (int i = 0; i < At.Length; i++) if (n == At[i]) return Pay[i];
            return n > Last && (n - Last) % Every == 0 ? Pay[Pay.Length - 1] : 0;
        }
        /// <summary>One more in a row at (x, y); `own`: the run's own coins so far. The coins it won (0: none this time).</summary>
        public int Hit(double x, double y, int own)
        {
            N++; if (N > Best) Best = N;
            int won = Math.Max(0, Math.Min(Pays(N), own - Coins));
            if (won > 0) { Coins += won; Won = won; Id++; X = x; Y = y; }
            return won;
        }
        public void Miss() => N = 0;
    }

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
        /// <summary>The game's combo (its Begin makes it), or null for a game without one.</summary>
        public ParkCombo Combo;
        /// <summary>One more in the combo at (x, y): "Combo! +N" and its sound when it won coins.</summary>
        public void ComboHit(double x, double y, int own)
        {
            int won = Combo.Hit(x, y, own);
            if (won > 0) { Float("Combo! +" + won, 1108, 194, "#ffd84a"); Sfx("park/pk_combo"); }
        }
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
        /// <summary>A sound that goes on while a game sets it (the lift's motor): ParkGameView loops it, null stops it.</summary>
        public string Hum;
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
