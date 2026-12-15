// Dance Machine's rules (2026-12-11: the owner's approved sketch prototypes/dance-machine/demo.html, its "the song, the
// chart" and "the game" parts): the chart (seven 8-step patterns, a 20-bar sequence whose bar 0 is the count-in; one note
// per filled step, 2 steps a beat at 120 BPM), the judging on the song's clock (PERFECT within 60 ms, GREAT 105, OK 160; a
// press with no note near is a ghost: the dancer still dances, nothing is lost), the score (300 / 200 / 100 times
// 1 + combo/50 up to 50, doubled in FEVER), the crowd's hype (up on hits, down on misses; full: FEVER for 11 s), a special
// move every 10 combo, the sketch's test bot (?bot=1). What the sketch does about the hits (the dancers' moves, the pops,
// the bursts, the lights, the sounds, the crowd's moods) goes to an IMachineStage, in the sketch's order.
// 2026-12-11 (the owner's second round): three charts (EASY: the notes on the beat only, falling slower; MEDIUM: the
// sketch's; HARD: the off-beats filled, falling faster), and 1 VS 1: one cabinet, two mats, the rival dancing the same
// chart at the same time (no turns), as well as its rung of the ladder lets it (MachineRivals: how often it hits, how close).
// One pass of the song, then the result (Finished: the stars by accuracy; in 1 VS 1 the higher score wins).
// Pure C# (tools/unity/club-machine-test checks MEDIUM against the sketch's own JS: same chart and presses, same judgements).
using System;
using System.Collections.Generic;

namespace SquishSquad.Games.Club.Machine
{
    /// <summary>What the rules ask of the stage (the sketch's calls from press / miss / game, in its order).</summary>
    public interface IMachineStage
    {
        /// <summary>A dancer (0: yours, 1: the rival) is in a special move it shouldn't be cut out of (Dancer.busy).</summary>
        bool Busy(int who);
        void Play(int who, string move);
        /// <summary>A little bounce instead of a new move (Dancer.pulse = 1).</summary>
        void Pulse(int who);
        /// <summary>The judgement's pop: 0 PERFECT, 1 GREAT, 2 OK, 3 MISS, on that lane's side.</summary>
        void Judge(int j, int lane);
        /// <summary>The banner's pop (MachineGame.Ban*).</summary>
        void Banner(int kind);
        /// <summary>A pad panel lit (pad 0: your mat, 1: the rival's).</summary>
        void Light(int pad, int lane, double v);
        /// <summary>A burst of stars and confetti (MachineGame.Burst*), for a lane where it has one.</summary>
        void Burst(int kind, int lane);
        /// <summary>A sound (MachineGame.Snd*).</summary>
        void Sound(int kind, int lane);
        /// <summary>The crowd cheers until `ms` from now at least / goes "aww" for `ms`.</summary>
        void Cheer(double ms, bool atLeast);
        void Aww(double ms);
        void Fever(bool on);
    }

    /// <summary>The 1 VS 1 ladder (Air Hockey's five rivals, one a rarity, each harder than the one before): how often each
    /// hits a note, how far off its presses are (a normal spread, ms), which chart it dances.</summary>
    public static class MachineRivals
    {
        public static readonly string[] Keys = { "mittens", "bao", "peachy", "ribbit", "tutti" };
        public static readonly string[] Names = { "Mittens", "Bao", "Peachy", "Ribbit", "Tutti" };
        public static readonly string[] Rarity = { "COMMON", "RARE", "EPIC", "LEGENDARY", "RAINBOW" };
        public static readonly string[] RarityCol = { "#9bb59a", "#4d96ff", "#b565ff", "#ffae1a", "#ff5fa2" };
        public static readonly double[] Hit = { 0.70, 0.80, 0.88, 0.94, 0.985 }, SpreadMs = { 80, 62, 50, 40, 30 };
        public static readonly int[] Chart = { MachineGame.Easy, MachineGame.Medium, MachineGame.Medium, MachineGame.Hard, MachineGame.Hard };
        public static int Count => Keys.Length;
    }

    public sealed class MachineGame
    {
        // ---- the song and the chart (demo.html: BEAT, STEP, BARS, LEAD, PAT, SEQ) -----------------------------------------
        public const double Beat = 0.5, Step = 0.25;
        public const int Bars = 20;
        public const int Easy = 0, Medium = 1, Hard = 2;
        /// <summary>How long an arrow takes to come (s) by chart: EASY slower, HARD faster (MEDIUM: the sketch's LEAD).</summary>
        public static readonly double[] Leads = { 1.75, 1.35, 1.1 };
        /// <summary>The arrows' time on screen now (the chart's).</summary>
        public double Lead => Leads[Chart];
        /// <summary>One pass of the song: its 20 bars (40 s); the result comes up a second after (the last kick rung out).</summary>
        public const double SongEnd = Bars * 2.0, FinishAt = SongEnd + 1.0;
        public static readonly int[][] Pat =
        {
            new[] { 0, -1, 3, -1, 1, -1, 2, -1 }, new[] { 0, -1, 1, -1, 2, -1, 3, -1 }, new[] { 3, -1, 2, -1, 1, -1, 0, -1 },
            new[] { 0, 3, -1, 1, 2, -1, 3, -1 }, new[] { 1, -1, 1, 2, -1, 2, 0, 3 }, new[] { 0, -1, 0, 3, -1, 3, 1, 2 }, new[] { 2, 1, -1, 2, 3, 0, -1, 1 },
        };
        /// <summary>The bars' patterns ('-': none; bar 0 is the count-in).</summary>
        public const string Seq = "-ABCABDCEDEFGGFEDEFB";
        public static readonly string[] Dn = { "LEFT", "DOWN", "UP", "RIGHT" };
        public static readonly string[] Specials = { "SPIN", "STAR", "SHIMMY" };

        // the judgements (JD): window, points, hype
        public static readonly double[] JudgeW = { 0.06, 0.105, 0.16 }, JudgePts = { 300, 200, 100 }, JudgeHype = { 5, 3, 1.5 };
        public const int JPerfect = 0, JGreat = 1, JOk = 2, JMiss = 3;
        public const int BanSpin = 0, BanStar = 1, BanShimmy = 2, BanFever = 3;
        public const int BurstStreak = 0, BurstSpecial = 1, BurstPerfect = 2, BurstFever = 3, BurstRivalSpecial = 4, BurstRivalStep = 5;
        public const int SndHit = 0, SndMiss = 1, SndFever = 2;

        /// <summary>A note: its time, lane, bar; J yours (0 to come, 1 hit / done, 2 missed), R the rival's (0 to come, 1 hit,
        /// 2 missed).</summary>
        public sealed class Note { public double T; public int L, Bar, J, R; public bool Bot; }
        public readonly List<Note> Notes = new List<Note>(256);
        int _genBar, _lastLane;

        // ---- the state (G) ---------------------------------------------------------------------------------------------
        public bool Playing, Versus, Fever;
        /// <summary>The chart (Easy / Medium / Hard) and, in 1 VS 1, the rival's rung (MachineRivals).</summary>
        public int Chart = Medium, Tier;
        public int Score, Rival, Combo, MaxCombo, Streak, RivalN, RivalCombo, Pj = 0;
        public double Hype;
        /// <summary>Your judgements: PERFECT, GREAT, OK, MISS (and the rival's).</summary>
        public readonly int[] Hits = new int[4], RivalHits = new int[4];
        public bool BotOn;
        public bool Finished;
        int _rivalPtr;
        // a rival's special held back while the player's dancer is in one (-1: none): two at once, the A15 drew 1 VS 1 at
        // 43-47 fps (both dancers reach combo 10 / 20 / 30 on the same notes), one at a time 59-60
        int _rivalSpecialDue = -1;

        readonly IMachineStage _s;
        public MachineGame(IMachineStage stage) { _s = stage; }

        /// <summary>The notes up to `upToT` + 4 s (genNotes), one pass of the song, in the chart's density.</summary>
        public void GenNotes(double upToT)
        {
            while (_genBar < Bars && _genBar * 2 <= upToT + 4)
            {
                int b = _genBar++;
                char c = Seq[b % Bars];
                if (c == '-') continue;
                var p = Pat[c - 'A'];
                for (int s = 0; s < p.Length; s++)
                {
                    int l = p[s];
                    if (Chart == Easy && (s & 1) == 1) continue;   // (the beat only)
                    if (l < 0)
                    {
                        // HARD: the off-beats filled, a step across from the last arrow (never the next one's lane)
                        if (Chart != Hard || (s & 1) == 0) continue;
                        int next = s + 1 < p.Length ? p[s + 1] : -1;
                        l = (_lastLane + 1 + (b & 1)) & 3;
                        if (l == next || l == _lastLane) l = (l + 1) & 3;
                        if (l == next) l = (l + 1) & 3;
                    }
                    _lastLane = l;
                    Notes.Add(new Note { T = (b * 8 + s) * Step, L = l, Bar = b });
                }
            }
        }

        /// <summary>startSong's rules: everything back to nought, the chart, solo or 1 VS 1 (against rung `tier`), the first notes.</summary>
        public void Start(int chart, bool versus = false, int tier = 0)
        {
            Notes.Clear(); _genBar = 0; _lastLane = 0;
            Chart = Math.Max(Easy, Math.Min(Hard, chart)); Versus = versus; Tier = Math.Max(0, Math.Min(MachineRivals.Count - 1, tier));
            Playing = true; Finished = false; Maxed = false; Score = 0; Rival = 0; Combo = 0; MaxCombo = 0; Hype = 0; Pj = 0; Streak = 0; RivalN = 0; RivalCombo = 0;
            Array.Clear(Hits, 0, 4); Array.Clear(RivalHits, 0, 4); _rivalPtr = 0; _rivalSpecialDue = -1;
            EndFever();
            GenNotes(8);
        }

        public void Stop() { Playing = false; EndFever(); }

        /// <summary>The score's top (2026-12-15, the user: it counts up from 0 "until it reaches 999999"; then the screen cracks,
        /// the arrows stop coming and the song plays on): Maxed from then on.</summary>
        public const int MaxScore = 999999;
        public bool Maxed;

        /// <summary>press(d) while the song plays: the nearest note of that lane within 160 ms, judged; none: a ghost (the
        /// dancer dances anyway). `t`: the song's time of the press.</summary>
        public void Press(int d, double t)
        {
            Note best = null; double bd = 9;
            for (int i = Pj; i < Notes.Count; i++)
            {
                var n = Notes[i];
                if (n.T > t + 0.17) break;
                if (n.J != 0 || n.L != d) continue;
                double dt = Math.Abs(n.T - t);
                if (dt < bd && dt <= 0.16) { bd = dt; best = n; }
            }
            if (best == null) { if (!_s.Busy(0)) _s.Play(0, Dn[d]); else _s.Pulse(0); return; }
            best.J = 1;
            int j = bd <= JudgeW[0] ? JPerfect : bd <= JudgeW[1] ? JGreat : JOk;
            Combo++; MaxCombo = Math.Max(MaxCombo, Combo);
            Score += JsRound(JudgePts[j] * (1 + Math.Min(Combo, 50) / 50.0) * (Fever ? 2 : 1));
            if (Score >= MaxScore) { Score = MaxScore; Maxed = true; }
            Hits[j]++;
            if (!Fever) Hype = Math.Min(100, Hype + JudgeHype[j] + Math.Min(Combo, 30) * 0.05);
            _s.Judge(j, d); _s.Sound(SndHit, d);
            if (j == JPerfect) { Streak++; if (Streak % 8 == 0) { _s.Cheer(1400, false); _s.Burst(BurstStreak, d); } }
            else Streak = 0;
            if (Combo % 10 == 0)
            {
                int sp = (Combo / 10 - 1) % 3;
                _s.Play(0, Specials[sp]); _s.Banner(sp); _s.Cheer(2000, false); _s.Burst(BurstSpecial, d);
            }
            else if (!_s.Busy(0)) _s.Play(0, Dn[d]);
            else _s.Pulse(0);
            if (j == JPerfect) _s.Burst(BurstPerfect, d);
            if (!Fever && Hype >= 100) StartFever();
        }

        void StartFever() { Fever = true; _s.Fever(true); _s.Play(0, "FEVER"); _s.Banner(BanFever); _s.Sound(SndFever, 0); _s.Cheer(2500, false); _s.Burst(BurstFever, 0); }
        void EndFever() { if (!Fever) { Fever = false; return; } Fever = false; _s.Fever(false); }

        void Miss(int lane)
        {
            Combo = 0; Streak = 0; Hype = Math.Max(0, Hype - (Fever ? 5 : 14)); Hits[JMiss]++;
            _s.Judge(JMiss, lane); _s.Sound(SndMiss, 0);
            if (_s.Busy(0)) _s.Pulse(0); else _s.Play(0, "MISS");
            _s.Aww(1100);
        }

        // ---- the rival (1 VS 1): each note decided once, the same way every time (a hash of the note and the rung) -----------
        static double Hash(double a, double b) { double v = Math.Sin(a * 12.9898 + b * 78.233) * 43758.5453; return v - Math.Floor(v); }
        /// <summary>The rival's press of note `n`: when (s after the note; NaN: it misses it).</summary>
        double RivalOffset(Note n)
        {
            if (Hash(n.T * 3.1 + Tier, n.L + 0.5) >= MachineRivals.Hit[Tier]) return double.NaN;
            // (a normal spread: Box-Muller on two more hashes)
            double u1 = Math.Max(1e-6, Hash(n.T + 7.7, Tier + 1.3)), u2 = Hash(n.L + 3.3, n.T * 1.7 + Tier);
            double g = Math.Sqrt(-2 * Math.Log(u1)) * Math.Cos(2 * Math.PI * u2);
            return Math.Max(-0.15, Math.Min(0.15, g * MachineRivals.SpreadMs[Tier] / 1000));
        }
        void RivalStep(double t)
        {
            for (; _rivalPtr < Notes.Count; _rivalPtr++)
            {
                var n = Notes[_rivalPtr];
                double off = RivalOffset(n);
                double at = double.IsNaN(off) ? n.T + 0.16 : n.T + Math.Max(0, off);
                if (t < at) break;
                if (double.IsNaN(off))
                {
                    n.R = 2; RivalCombo = 0; RivalHits[JMiss]++;
                    if (!_s.Busy(1)) _s.Play(1, "MISS");
                    continue;
                }
                double dt = Math.Abs(off);
                int j = dt <= JudgeW[0] ? JPerfect : dt <= JudgeW[1] ? JGreat : JOk;
                n.R = 1; RivalN++; RivalCombo++; RivalHits[j]++;
                Rival += JsRound(JudgePts[j] * (1 + Math.Min(RivalCombo, 50) / 50.0));
                _s.Light(1, n.L, 1);
                if (RivalCombo % 10 == 0) _rivalSpecialDue = (RivalCombo / 10 - 1) % 3;
                if (_rivalSpecialDue >= 0 && !_s.Busy(0) && !_s.Busy(1)) { _s.Play(1, Specials[_rivalSpecialDue]); _s.Burst(BurstRivalSpecial, n.L); _rivalSpecialDue = -1; }
                else if (!_s.Busy(1)) _s.Play(1, Dn[n.L]);
                else _s.Pulse(1);
                _s.Burst(BurstRivalStep, n.L);
            }
        }

        /// <summary>The sketch's game(now, dt), each frame: the misses judged, the rival's notes danced, the bot, FEVER running
        /// down; the song over: Finished. `t`: the song's time, `dt`: the frame's seconds (at most 0.05).</summary>
        public void Frame(double t, double dt)
        {
            if (!Playing) return;
            // maxed out: no more arrows (the ones on their way gone, not missed); the song plays to its end
            if (Maxed) { for (int i = Pj; i < Notes.Count; i++) if (Notes[i].J == 0) Notes[i].J = 3; Pj = Notes.Count; }
            else GenNotes(t + Lead);
            while (Pj < Notes.Count && Notes[Pj].T < t - 0.16)
            {
                var n = Notes[Pj];
                if (n.J == 0) { n.J = 2; Miss(n.L); }
                Pj++;
            }
            if (Versus) RivalStep(t);
            if (BotOn)
                for (int i = Pj; i < Notes.Count; i++)
                {
                    var n = Notes[i];
                    if (n.T > t + 0.05) break;
                    if (n.J == 0 && !n.Bot && t >= n.T + (Frac(n.T * 7) - 0.5) * 0.1)
                    {
                        n.Bot = true;
                        if (Frac(n.T * 13) > 0.07 || Combo < 9) { _s.Light(0, n.L, 1); Press(n.L, t); }
                    }
                }
            if (Fever) { Hype -= dt * 100 / 11; if (Hype <= 0) { Hype = 0; EndFever(); } }
            if (t >= FinishAt && !Finished) { Finished = true; Playing = false; EndFever(); }
        }

        // ---- the result (not in the sketch, which loops: the old index.html's stars, by accuracy) ------------------------
        /// <summary>The share of your notes hit, weighted (index.html: PERFECT 1, GREAT 0.8, OK 0.5).</summary>
        public double Accuracy
        {
            get
            {
                int n = Hits[0] + Hits[1] + Hits[2] + Hits[3];
                return n == 0 ? 0 : (Hits[0] + Hits[1] * 0.8 + Hits[2] * 0.5) / n;
            }
        }
        /// <summary>0..3 stars: 88 % three, 70 % two, 30 % one (index.html's 1 for finishing, 0 below 30 %).</summary>
        public static int StarsFor(double acc) => acc >= 0.88 ? 3 : acc >= 0.7 ? 2 : acc >= 0.3 ? 1 : 0;
        public int Stars => StarsFor(Accuracy);
        /// <summary>1 VS 1's outcome: 1 you won, 0 a draw, -1 the rival won.</summary>
        public int Outcome => Score > Rival ? 1 : Score == Rival ? 0 : -1;

        static double Frac(double v) => v % 1;
        /// <summary>JavaScript's Math.round (halves up), not C#'s banker's rounding.</summary>
        public static int JsRound(double v) => (int)Math.Floor(v + 0.5);
    }
}
