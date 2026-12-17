// Shh! Sleepover: the rules, with no drawing (2026-12-01): a port of prototypes/sleepover/src/engine.js, draw for draw
// (the same mulberry32 numbers in the same order, so a seed plays the same game here and on the prototype's page;
// tools/unity/sleep-test parity checks it event by event). Hold: everyone pillow-fights and the party (and the multiplier)
// grows; let go: everyone dives under the quilt, each in its own time. Things walk by the door (Mama Paws, the cat,
// someone walking past, Mama teasing, the clock's chime, the alarm); when the door opens everyone must be covered (and
// no feathers in the air, the lamp off), or it's CAUGHT: a heart lost, the multiplier gone.
//
// New here (not on the page): the squad is the player's own pick (1..5 squishies, SleepGame's `squad`), each with how
// long it needs to get under the quilt (Dive: the page's table, any other squishy a stable time from its key), and a
// tired one (the house's energy need 'e' under 100) slower still (TiredFactor). The modes (2026-12-03, the user):
// regular is one night at EASY, MEDIUM or HARD (SleepLevels.Regular: a difficulty changes a night's warnings,
// SleepLevels.At); Blitz is the ten nights back to back, each passed when its bar fills (AtGate, NextNight), three
// hearts for the run, faster again past night 10 (SleepLevels.BlitzNight). The nights themselves are still the page's,
// number for number (parity); the page's own Blitz (engine.js blitzAt) isn't played here.
//
// Driving it (as the page's view.js does): each frame step it in pieces of at most 8 ms with the finger's state, then
// read Events and clear them (Step only adds to the list; TapLamp / TapAlarm add theirs too, read with the next frame's).
//   var g = new SleepGame(SleepLevels.All[0], seed, squad, energy);
//   while (ms > 0 && g.Over == null) { var d = Math.Min(8, ms); g.Step(d, held); ms -= d; }
//   foreach (var e in g.Events) ...;  g.Events.Clear();
// Times in ms. Pure C#, no UnityEngine; nothing is allocated in Step but a visit's state when something comes to the
// door (every second or two).
using System;
using System.Collections.Generic;

namespace SquishSquad.Games.Sleep
{
    /// <summary>engine.js rngOf: mulberry32, numbers in [0, 1).</summary>
    public sealed class SleepRng
    {
        uint _a;
        /// <summary>`(seed >>> 0) || 1`: the seed as JS's ToUint32 makes it (0 becomes 1).</summary>
        public SleepRng(double seed) { _a = ToUint32(seed); if (_a == 0) _a = 1; }
        public double Next()
        {
            unchecked
            {
                _a += 0x6D2B79F5u;
                uint t = (_a ^ (_a >> 15)) * (1u | _a);
                t = (t + (t ^ (t >> 7)) * (61u | t)) ^ t;
                return (t ^ (t >> 14)) / 4294967296.0;
            }
        }
        /// <summary>JS ToUint32 (a number's integer part, modulo 2^32; NaN and infinities: 0).</summary>
        public static uint ToUint32(double v)
        {
            if (double.IsNaN(v) || double.IsInfinity(v)) return 0;
            double t = Math.Truncate(v), m = t - Math.Floor(t / 4294967296.0) * 4294967296.0;
            return (uint)m;
        }
    }

    /// <summary>What just happened (engine.js emit): Type, and the fields that type has.</summary>
    public struct SleepEvent
    {
        // the types (engine.js's names; compare with these, they're the same strings)
        public const string Hold = "hold", LetGo = "letgo", Step = "step", Paw = "paw", Meow = "meow", CatIn = "catIn",
            Chime = "chime", Stop = "stop", Handle = "handle", Open = "open", Shut = "shut", Leave = "leave", Again = "again",
            Perfect = "perfect", Close = "close", Safe = "safe", Caught = "caught", Fooled = "fooled", LampOn = "lampOn",
            LampOff = "lampOff", Alarm = "alarm", AlarmOff = "alarmOff", AlarmFail = "alarmFail", Over = "over",
            // Blitz: the night's bar is full (SleepGame.AtGate)
            Gate = "gate";
        public string Type;
        /// <summary>perfect / close / safe: how long before the door opened the last one got covered (ms).</summary>
        public double M;
        /// <summary>step / paw: where along the door's wall (-1..1, 0 at the door).</summary>
        public double X;
        /// <summary>step: how near the door the step is (0..1, 1 at it).</summary>
        public double Near;
        /// <summary>handle: how long the handle turns before the door opens (ms).</summary>
        public double Ms;
        /// <summary>step: in slippers (no sound: watch the light under the door).</summary>
        public bool Soft;
        /// <summary>fooled: what it was (cat, walker, tease, chime).</summary>
        public string Kind;
        /// <summary>caught: why ("up": Key was still out; "feathers"; "lamp").</summary>
        public string Why, Key;
        /// <summary>over: how ("full": the party bar filled; "time"; "hearts").</summary>
        public string How;
    }

    /// <summary>A level (engine.js LEVELS, BLITZ): its name and how it plays.</summary>
    public sealed class SleepLevel
    {
        public string Name, Tier, Tip;
        /// <summary>Its own squad (who's in bed when the player picks nobody).</summary>
        public string[] Squad;
        /// <summary>Seconds on the clock (0: Blitz, no clock).</summary>
        public double Clock;
        /// <summary>Party a second at x1, and the multiplier's top.</summary>
        public double Base, Cap;
        public bool Blitz;
        // gap: quiet time between visits; ev: how often each thing walks by (in this order: the draws follow it);
        // steps: how many steps; walk: ms a step; stop: how long she stands at the door before the handle turns;
        // handle: the last warning; look: how long she looks; back: she may come back; soft: slippers;
        // feathers: feathers count; lamp / alarm: when they go off (null: never); fuse: how long the alarm rings
        public double[] Gap, Steps, Stop, Look, Lamp, Alarm;
        public string[] EvKind;
        public double[] EvW;
        public double Walk, Handle, Back, Soft, Feathers, Fuse;

        /// <summary>A copy the game can change (engine.js Object.assign({}, level)).</summary>
        public SleepLevel Clone()
        {
            var c = (SleepLevel)MemberwiseClone();
            c.Gap = Copy(Gap); c.Steps = Copy(Steps); c.Stop = Copy(Stop); c.Look = Copy(Look); c.Lamp = Copy(Lamp); c.Alarm = Copy(Alarm);
            c.EvKind = EvKind == null ? null : (string[])EvKind.Clone(); c.EvW = Copy(EvW);
            return c;
        }
        static double[] Copy(double[] a) => a == null ? null : (double[])a.Clone();
    }

    /// <summary>Regular mode's difficulty (2026-12-02, the user: easy, medium and hard; the harder, the more sleep a night
    /// gives back, and coins only on medium and hard: SleepRewards), and Blitz's speed steps (SleepLevels.BlitzDiff). A
    /// night at medium is the night as the prototype plays it.</summary>
    public enum SleepDiff { Easy = 0, Medium = 1, Hard = 2 }

    /// <summary>What a difficulty does to a night: Mama's warnings longer or shorter (her steps, how long she stands at the
    /// door, the handle), the quiet between visits, how often she comes back or wears slippers, the alarm clock's fuse,
    /// and the party a second (easy's longer visits leave less time to fight: without more party its stars came harder than
    /// medium's). Factors on the night's own numbers (1: as it is).</summary>
    public sealed class SleepDiffSpec
    {
        public string Name;
        public double Walk = 1, Stop = 1, Handle = 1, Gap = 1, Back = 1, Soft = 1, Fuse = 1, Party = 1;
    }

    /// <summary>The ten nights (engine.js LEVELS), regular mode's three and Blitz's run made from them.</summary>
    public static class SleepLevels
    {
        /// <summary>The difficulties, by SleepDiff (a first tuning, checked with tools/unity/sleep-test `diff`).</summary>
        public static readonly SleepDiffSpec[] Diffs =
        {
            new SleepDiffSpec { Name = "EASY", Walk = 1.2, Stop = 1.35, Handle = 1.35, Gap = 1.1, Back = 0.5, Soft = 0.5, Fuse = 1.3, Party = 1.15 },
            new SleepDiffSpec { Name = "MEDIUM" },
            new SleepDiffSpec { Name = "HARD", Walk = 0.93, Stop = 0.88, Handle = 0.9, Gap = 0.95, Back = 1.25, Soft = 1.25, Fuse = 0.9 },
        };

        /// <summary>Night `i` (0..9) at a difficulty: a copy, its Tier the difficulty's name (what the cards and the HUD
        /// show), its timings changed by the difficulty (Medium: the night as it is).</summary>
        public static SleepLevel At(int i, SleepDiff d)
        {
            var L = All[i].Clone(); var k = Diffs[(int)d];
            L.Tier = k.Name;
            if (d == SleepDiff.Medium) return L;
            L.Walk *= k.Walk; L.Handle *= k.Handle;
            L.Stop[0] *= k.Stop; L.Stop[1] *= k.Stop;
            L.Gap[0] *= k.Gap; L.Gap[1] *= k.Gap;
            L.Back = Math.Min(0.6, L.Back * k.Back); L.Soft = Math.Min(0.85, L.Soft * k.Soft);
            L.Fuse *= k.Fuse; L.Base *= k.Party;
            return L;
        }

        // ---- regular mode (2026-12-03, the user: EASY / MEDIUM / HARD only, no nights to unlock; the ten nights' twists
        // went to Blitz): one night each, a few of the twists and the difficulty's warnings. Easy: Mama Paws and the cat
        // (night 2's numbers); medium: someone walking past too (night 3, as the prototype plays it); hard: she may open
        // the door again (night 5), with less warning.
        static readonly int[] RegularNight = { 1, 2, 4 };
        static readonly string[] RegularName = { "Lights Out", "Walking By", "She Forgot Something" };
        static readonly string[] RegularTip =
        {
            "Hide before Mama Paws opens the door. Four little shadows are only the cat: keep fighting!",
            "Someone walks past the door too. Big feet that never stop walk right by: wait for the stop.",
            "Less warning, and after the door shuts she may open it again. Stay hidden till she's gone!",
        };
        /// <summary>Regular mode's night at a difficulty (a copy: its Tier the difficulty's name).</summary>
        public static SleepLevel Regular(SleepDiff d)
        {
            int i = Math.Max(0, Math.Min(2, (int)d));
            var L = At(RegularNight[i], d);
            L.Name = RegularName[i]; L.Tip = RegularTip[i];
            return L;
        }

        // ---- Blitz (2026-12-03, the user: the ten nights as gates): one run through the nights, back to back. A night is
        // passed when its bar is full (its three stars); then the next one starts with its new twist (the view shows what
        // it is first: SleepGame.AtGate). The speed steps up: easy for nights 1-3, medium 4-7, hard 8-10; past night 10
        // every night is Pillow Riot a little faster again (BlitzFaster each).
        public const int BlitzHearts = 3;
        public const double BlitzFaster = 0.92;
        /// <summary>The difficulty of Blitz's night n (0-based).</summary>
        public static SleepDiff BlitzDiff(int n) => n < 3 ? SleepDiff.Easy : n < 7 ? SleepDiff.Medium : SleepDiff.Hard;
        /// <summary>Blitz's night n (0-based; 10 and on: Pillow Riot, faster each night).</summary>
        public static SleepLevel BlitzNight(int n)
        {
            n = Math.Max(0, n);
            var L = At(Math.Min(n, All.Length - 1), BlitzDiff(n));
            L.Blitz = true; L.Clock = 0;
            if (n >= All.Length)
            {
                double f = Math.Pow(BlitzFaster, n - All.Length + 1);
                L.Walk = Math.Max(170, L.Walk * f); L.Handle = Math.Max(220, L.Handle * f);
                L.Stop[0] = Math.Max(40, L.Stop[0] * f);
                L.Gap[0] = Math.Max(450, L.Gap[0] * f); L.Gap[1] = Math.Max(800, L.Gap[1] * f);
                L.Fuse = Math.Max(1200, L.Fuse * f);
            }
            return L;
        }

        static readonly string[] A3 = { "mittens", "nibbles", "biscuit" }, A4 = { "duchess", "mittens", "nibbles", "biscuit" }, A5 = { "duchess", "bao", "mittens", "nibbles", "biscuit" };
        static double[] R(double a, double b) => new[] { a, b };
        static SleepLevel L(string name, string tier, string[] squad, double clock, double bas, double cap, double[] gap, string[] evK, double[] evW, double[] steps, double walk, double[] stop, double handle, double[] look, string tip,
            double back = 0, double soft = 0, double feathers = 0, double[] lamp = null, double[] alarm = null, double fuse = 0) =>
            new SleepLevel { Name = name, Tier = tier, Squad = squad, Clock = clock, Base = bas, Cap = cap, Gap = gap, EvKind = evK, EvW = evW, Steps = steps, Walk = walk, Stop = stop, Handle = handle, Look = look, Tip = tip, Back = back, Soft = soft, Feathers = feathers, Lamp = lamp, Alarm = alarm, Fuse = fuse };
        static readonly string[] MC = { "mama", "cat" }, MCW = { "mama", "cat", "walker" }, MCWT = { "mama", "cat", "walker", "tease" }, ALL = { "mama", "cat", "walker", "tease", "chime" };

        public static readonly SleepLevel[] All =
        {
            L("Lights Out", "EASY", A3, 42, 2, 4, R(1500, 2800), new[] { "mama" }, new[] { 1.0 }, R(4, 5), 480, R(650, 950), 900, R(1100, 1500),
                "Hold to pillow fight. Let go and everybody hides. Be under the quilt when the door opens."),
            L("Just the Cat", "EASY", A3, 42, 1.75, 4, R(1200, 2300), MC, new[] { 3.0, 2 }, R(3, 5), 440, R(500, 950), 720, R(1000, 1500),
                "Four little shadows are only the cat. Hiding for nothing costs your multiplier."),
            L("Walking By", "MEDIUM", A4, 42, 1.5, 5, R(1000, 2000), MCW, new[] { 3.0, 1, 2 }, R(3, 4), 390, R(450, 900), 600, R(1000, 1500),
                "Big feet that never stop walk right past. Wait for the stop."),
            L("Slow Bao", "MEDIUM", A5, 44, 1.5, 5, R(950, 1900), MCW, new[] { 3.0, 1, 2 }, R(3, 4), 380, R(420, 900), 610, R(900, 1500),
                "Bao needs the longest to get under the quilt. Let go for him."),
            L("She Forgot Something", "MEDIUM", A5, 44, 1.5, 5, R(900, 1800), MCWT, new[] { 3.0, 1, 1.5, 1 }, R(3, 4), 350, R(350, 900), 560, R(800, 1400),
                "Shadows still there after the door shuts? She opens it again.", back: 0.35),
            L("Feathers", "HARD", A5, 44, 1.42, 5, R(900, 1700), MCWT, new[] { 3.0, 1, 1.5, 1 }, R(3, 4), 340, R(290, 900), 510, R(800, 1400),
                "Feathers in the air give you away. The longer you fight, the longer they take to land.", back: 0.25, feathers: 1),
            L("The Lamp", "HARD", A5, 46, 1.42, 6, R(900, 1700), MCWT, new[] { 3.0, 1, 1.5, 1 }, R(3, 4), 330, R(250, 900), 490, R(800, 1400),
                "Somebody keeps knocking the lamp on. Tap it off before the door opens.", back: 0.25, lamp: R(5500, 9500)),
            L("Alarm Clock", "HARD", A5, 46, 1.42, 6, R(850, 1600), ALL, new[] { 3.0, 1, 1.5, 1, 0.7 }, R(3, 4), 320, R(220, 900), 460, R(800, 1400),
                "Tap the alarm clock when it rings, or Mama Paws comes running.", back: 0.25, alarm: R(8500, 13500), fuse: 2000),
            L("Slippers", "EXPERT", A5, 48, 1.4, 6, R(800, 1500), ALL, new[] { 3.0, 1, 1.5, 1.2, 0.5 }, R(2, 4), 300, R(190, 900), 430, R(800, 1500),
                "In slippers she makes no sound. Watch the light under the door.", soft: 0.55, back: 0.3, feathers: 1),
            L("Pillow Riot", "EXPERT", A5, 50, 1.4, 6, R(750, 1400), ALL, new[] { 3.0, 1, 1.5, 1.3, 0.5 }, R(2, 4), 290, R(160, 900), 400, R(800, 1600),
                "Everything at once.", soft: 0.4, back: 0.35, feathers: 1, lamp: R(8000, 13000), alarm: R(12000, 18000), fuse: 1900),
        };

        /// <summary>Blitz as it starts (its first night: BlitzNight(0)). The prototype's own Blitz (engine.js blitzAt: one
        /// heart, its twists coming in unseen over the first minute) isn't played in the app any more.</summary>
        public static SleepLevel Blitz => BlitzNight(0);
    }

    /// <summary>One of the squad in bed: C is how covered it is (0 up and fighting, 1 under the quilt): exactly what
    /// Mama sees, so draw it from this.</summary>
    public sealed class SleepSquishy
    {
        public string Key;
        /// <summary>ms it needs to get all the way under the quilt.</summary>
        public double Dive;
        public double C = 1;
    }

    /// <summary>Whatever's at the door now (engine.js V). Kind: mama, cat, walker, tease, chime, alarm; Ph: walk, stop,
    /// handle, open, linger, leave; P: where it is along the wall (-1..1, 0 the door; the chime: 9); U ms into the phase
    /// of Dur ms. A new one is made for each visit.</summary>
    public sealed class SleepVisit
    {
        public string Kind, Ph;
        public double Side, N, P, I, U, Dur, OpenAt;
        public bool Soft, Back, HoldAt, Fooled, Judged, Again;
    }

    public sealed class SleepStats
    {
        public int Perfect, Close, Safe, Caught, Best = 1, Checks, Fakes, Fooled;
    }

    /// <summary>Who or what would be seen now (Why null: nothing).</summary>
    public struct SleepOut
    {
        public string Why, Key;
        public bool Any => Why != null;
    }

    public sealed class SleepGame
    {
        /// <summary>How long each squishy needs to get under the quilt (engine.js DIVE).</summary>
        public static readonly IReadOnlyDictionary<string, double> DIVE = new Dictionary<string, double> { ["mittens"] = 240, ["nibbles"] = 320, ["biscuit"] = 380, ["duchess"] = 460, ["bao"] = 640 };
        /// <summary>ms to jump back out; the last one covered this long before the door opens is PERFECT / CLOSE; covered
        /// this late after it opens still counts (GRACE).</summary>
        public const double POP = 170, PERFECT = 200, CLOSE = 480, GRACE = 50;
        /// <summary>A tired squishy's dive: x (1 + TiredFactor * (1 - energy / 100)): at no energy 1.6 times as long.</summary>
        public const double TiredFactor = 0.6;
        /// <summary>Any other squishy's dive: DiveMin .. DiveMin + DiveSpread ms, from its key.</summary>
        public const double DiveMin = 260, DiveSpread = 300;
        public const int MaxSquad = 6;   // (2026-12-13: the biggest bed holds six; the bed owned caps it, SleepFlowView.Cap)

        /// <summary>A squishy's dive (ms) at full energy: the page's table, or a stable time from its key (FNV-1a of its
        /// letters, 260..560).</summary>
        public static double BaseDive(string key)
        {
            if (key != null && DIVE.TryGetValue(key, out var d)) return d;
            uint h = 2166136261u;
            if (key != null) foreach (char ch in key) unchecked { h = (h ^ ch) * 16777619u; }
            return DiveMin + h % (uint)(DiveSpread + 1);
        }
        /// <summary>Its dive at this energy (0..100, the house's 'e'; 100 or more: rested).</summary>
        public static double Dive(string key, double energy = 100)
        {
            double b = BaseDive(key);
            if (double.IsNaN(energy) || energy >= 100) return b;
            double e = Math.Max(0, energy);
            return b * (1 + TiredFactor * (1 - e / 100));
        }

        /// <summary>The night as it plays (a copy; Blitz: the night the run is on, NextNight's).</summary>
        public SleepLevel L { get; private set; }
        readonly SleepRng _rnd;
        /// <summary>ms played (stands still while caught).</summary>
        public double T;
        /// <summary>ms left on the clock (Blitz: 0, no clock).</summary>
        public double Left;
        public double Party, Mult = 1, RelMult = 1;
        public int Hearts;
        public readonly SleepSquishy[] Sq;
        /// <summary>The finger as the rules last took it (false all through a CAUGHT).</summary>
        public bool Held;
        /// <summary>Feathers in the air (0..5); they give you away over 0.02.</summary>
        public double Feathers;
        public bool Lamp;
        /// <summary>The alarm clock ringing: ms left before Mama comes (0: not ringing).</summary>
        public double Ring;
        /// <summary>What happened since the caller last cleared it.</summary>
        public readonly List<SleepEvent> Events = new List<SleepEvent>(16);
        /// <summary>null while it plays; then "full", "time" or "hearts".</summary>
        public string Over;
        /// <summary>Blitz: the night the run is on (0-based), the party of the nights passed (each 100), and whether this
        /// night's bar is full and the game waits for NextNight (the view shows the next night's twist meanwhile).</summary>
        public int Night;
        public double Banked;
        public bool AtGate;
        /// <summary>Hearts at the start (Blitz: SleepLevels.BlitzHearts for the whole run).</summary>
        public int HeartsMax => L.Blitz ? SleepLevels.BlitzHearts : 3;
        /// <summary>CAUGHT: ms everything stands still before they're all put back to bed (0: not caught).</summary>
        public double Freeze;
        public SleepVisit V;
        /// <summary>ms until the next visit (while nobody's at the door).</summary>
        public double Next;
        public double CoveredAt;
        bool _wasOut, _mustRelease;
        /// <summary>A finger still down from before a catch: it must let go before the next fight starts (view.js "LET GO
        /// first").</summary>
        public bool MustRelease => _mustRelease;
        double _lampAt, _alarmAt;
        int _run;
        public readonly SleepStats St = new SleepStats();

        /// <summary>The level, the seed (the same seed plays the same game), the player's squad (1..6 keys, in bed left
        /// to right; null: the level's own) and their energy (the house's 'e', 0..100; missing: rested).</summary>
        public SleepGame(SleepLevel level, double seed, IList<string> squad = null, IReadOnlyDictionary<string, double> energy = null)
        {
            L = level.Clone();
            _rnd = new SleepRng(seed);
            T = 0; Left = L.Clock * 1000; Party = 0; Mult = 1; RelMult = 1; Hearts = HeartsMax;
            if (squad != null && squad.Count > 0)
            {
                int n = Math.Min(MaxSquad, squad.Count);
                Sq = new SleepSquishy[n];
                for (int i = 0; i < n; i++)
                {
                    var key = squad[i];
                    double e = energy != null && key != null && energy.TryGetValue(key, out var ev) ? ev : 100;
                    Sq[i] = new SleepSquishy { Key = key, Dive = Dive(key, e), C = 1 };
                }
            }
            else
            {
                Sq = new SleepSquishy[L.Squad.Length];
                for (int i = 0; i < Sq.Length; i++) Sq[i] = new SleepSquishy { Key = L.Squad[i], Dive = DIVE[L.Squad[i]], C = 1 };
            }
            Held = false; Feathers = 0; Lamp = false; Ring = 0; Over = null; Freeze = 0;
            V = null; Next = Between(L.Gap) + 900; CoveredAt = 0; _wasOut = false;
            _lampAt = L.Lamp != null ? Between(L.Lamp) : double.PositiveInfinity;
            _alarmAt = L.Alarm != null ? Between(L.Alarm) : double.PositiveInfinity;
        }

        double Between(double[] r) => r[0] + (r[1] - r[0]) * _rnd.Next();
        void Emit(string type) => Events.Add(new SleepEvent { Type = type });
        void Emit(SleepEvent e) => Events.Add(e);
        /// <summary>JS Math.round (ties up).</summary>
        static double Round(double x) { double f = Math.Floor(x); return x - f >= 0.5 ? f + 1 : f; }

        /// <summary>0..3 (Blitz: 0): the party bar at 40, 70, 100.</summary>
        public int Stars() => L.Blitz ? 0 : Party >= 100 ? 3 : Party >= 70 ? 2 : Party >= 40 ? 1 : 0;
        /// <summary>Blitz's score: ten points a point of the party bar, every night's (the nights passed and this one's).</summary>
        public int Score() => (int)Round((Banked + Party) * 10);

        /// <summary>Blitz, at a gate: on to the next night (its own numbers, BlitzNight): everyone back in bed, the door
        /// shut, the multiplier and the feathers gone, the lamp and the alarm clock off, the hearts as they were; a finger
        /// still down must let go before the next fight.</summary>
        public void NextNight()
        {
            if (!L.Blitz || !AtGate) return;
            AtGate = false; Banked += Party; Party = 0; Night++;
            L = SleepLevels.BlitzNight(Night);
            foreach (var q in Sq) q.C = 1;
            Mult = 1; RelMult = 1; Feathers = 0; Lamp = false; Ring = 0; Freeze = 0; V = null; _run = 0;
            _wasOut = false; _mustRelease = Held; Held = false;
            Next = Between(L.Gap) + 900;
            _lampAt = L.Lamp != null ? T + Between(L.Lamp) : double.PositiveInfinity;
            _alarmAt = L.Alarm != null ? T + Between(L.Alarm) : double.PositiveInfinity;
        }

        /// <summary>Who or what would be seen now: the one least under the quilt, else the feathers, else the lamp.</summary>
        public SleepOut Out()
        {
            SleepSquishy s = null;
            foreach (var q in Sq) if (q.C < 1 && (s == null || q.C < s.C)) s = q;
            if (s != null) return new SleepOut { Why = "up", Key = s.Key };
            if (Feathers > 0.02) return new SleepOut { Why = "feathers" };
            if (Lamp) return new SleepOut { Why = "lamp" };
            return default;
        }

        /// <summary>The lamp tapped: off if it was on.</summary>
        public bool TapLamp()
        {
            if (!Lamp) return false;
            Lamp = false; _lampAt = L.Lamp != null ? T + Between(L.Lamp) : double.PositiveInfinity; Emit(SleepEvent.LampOff);
            return true;
        }
        /// <summary>The alarm clock tapped: quiet if it was ringing.</summary>
        public bool TapAlarm()
        {
            if (Ring == 0) return false;
            Ring = 0; _alarmAt = L.Alarm != null ? T + Between(L.Alarm) : double.PositiveInfinity; Emit(SleepEvent.AlarmOff);
            return true;
        }

        void Spawn()
        {
            double sum = 0; for (int j = 0; j < L.EvW.Length; j++) sum += L.EvW[j];
            double r = _rnd.Next() * sum; string kind = "mama";
            for (int j = 0; j < L.EvW.Length; j++) { r -= L.EvW[j]; if (r <= 0) { kind = L.EvKind[j]; break; } }
            // never three fakes in a row, and the first one is always real
            if (kind != "mama") { _run++; if (_run > 2 || St.Checks == 0) kind = "mama"; }
            if (kind == "mama") _run = 0;
            double n = Round(Between(L.Steps)), side = _rnd.Next() < 0.5 ? -1 : 1;
            var v = V = new SleepVisit { Kind = kind, Side = side, N = n, P = 0, I = 0, Ph = "walk", U = 0 };
            v.Soft = (kind == "mama" || kind == "tease") && _rnd.Next() < L.Soft;
            v.Back = kind == "mama" && _rnd.Next() < L.Back;
            if (kind == "cat") { v.Dur = Between(CatDur); Emit(SleepEvent.CatIn); }
            else if (kind == "walker") v.Dur = (n * 2 - 1) * L.Walk;
            else if (kind == "chime") { v.Dur = 2100; Emit(SleepEvent.Chime); }
            else v.Dur = n * L.Walk;
            if (kind != "mama") St.Fakes++;
            v.HoldAt = Held;
        }
        static readonly double[] CatDur = { 1300, 1800 }, LingerMs = { 520, 950 };
        void Phase(string ph, double dur) { V.Ph = ph; V.U = 0; V.Dur = dur; }
        void EndVisit()
        {
            var v = V;
            if (v != null && v.Kind != "mama" && v.Kind != "alarm" && v.Fooled) { St.Fooled++; Emit(new SleepEvent { Type = SleepEvent.Fooled, Kind = v.Kind }); }
            V = null; Next = Between(L.Gap) * (v != null && v.Kind == "chime" ? 0.45 : 1);
        }
        void Visit(double dt)
        {
            var v = V; v.U += dt;
            if (v.Kind != "mama" && v.Kind != "alarm" && !Held && v.HoldAt) v.Fooled = true;
            double k = Math.Min(1, v.U / v.Dur);
            switch (v.Ph)
            {
                case "walk":
                    if (v.Kind == "cat")
                    {
                        double i = Math.Floor(k * 9);
                        if (i > v.I) { v.I = i; Emit(new SleepEvent { Type = SleepEvent.Paw, X = v.Side * (1 - 2 * k) }); if (i == 5) Emit(SleepEvent.Meow); }
                        v.P = v.Side * (1 - 2 * k);
                    }
                    else if (v.Kind == "chime") v.P = 9;
                    else
                    {
                        bool wk = v.Kind == "walker";
                        double tot = wk ? v.N * 2 - 1 : v.N, s = k * tot, i = Math.Floor(s);
                        if (i >= v.I && i < tot)
                        {
                            v.I = i + 1;
                            Emit(new SleepEvent { Type = SleepEvent.Step, Near = wk ? 1 - Math.Abs(1 - (2 * (i + 1)) / tot) : (i + 1) / tot, Soft = v.Soft, X = v.Side * (1 - (wk ? 2 : 1) * (i / tot)) });
                        }
                        double e = i + Math.Min(1, (s - i) / 0.6);
                        v.P = v.Side * (1 - (wk ? 2 : 1) * Math.Min(1, e / tot));
                    }
                    if (k >= 1)
                    {
                        if (v.Kind == "mama" || v.Kind == "tease") { Emit(SleepEvent.Stop); Phase("stop", Between(L.Stop)); v.P = 0; }
                        else EndVisit();
                    }
                    break;
                case "stop":
                    if (k >= 1)
                    {
                        if (v.Kind == "tease") { Emit(SleepEvent.Leave); Phase("leave", L.Walk * 2.4); }
                        else { Emit(new SleepEvent { Type = SleepEvent.Handle, Ms = L.Handle }); Phase("handle", v.Kind == "alarm" ? Math.Max(L.Handle, 520) : L.Handle); }
                    }
                    break;
                case "handle":
                    if (k >= 1) Open(Between(L.Look));
                    break;
                case "open":
                    if (!v.Judged && v.U >= GRACE) { v.Judged = true; Judge(); if (Freeze != 0) return; }
                    if (v.Judged) { var o = Out(); if (o.Any) { Caught(o); return; } }
                    if (k >= 1)
                    {
                        Emit(SleepEvent.Shut);
                        if (v.Back) { v.Back = false; Phase("linger", Between(LingerMs)); }
                        else { Phase("leave", L.Walk * 2.2); Emit(SleepEvent.Leave); }
                    }
                    break;
                case "linger":
                    if (k >= 1) { v.Again = true; Open(Between(L.Look) * 0.65); }
                    break;
                case "leave":
                    v.P = -v.Side * k * 1.1;
                    if (k >= 1) EndVisit();
                    break;
            }
        }
        void Open(double ms) { Phase("open", ms); V.Judged = false; V.OpenAt = T; Emit(SleepEvent.Open); }
        void Judge()
        {
            var o = Out(); if (o.Any) { Caught(o); return; }
            if (V.Again) { Emit(SleepEvent.Again); return; }
            St.Checks++;
            double m = V.OpenAt - CoveredAt;
            if (m <= PERFECT) { Mult = Math.Min(L.Cap, RelMult + 1); Party += 5; St.Perfect++; Emit(new SleepEvent { Type = SleepEvent.Perfect, M = m }); }
            else if (m <= CLOSE) { Mult = Math.Max(Mult, RelMult); Party += 2; St.Close++; Emit(new SleepEvent { Type = SleepEvent.Close, M = m }); }
            else { St.Safe++; Emit(new SleepEvent { Type = SleepEvent.Safe, M = m }); }
        }
        void Caught(SleepOut o)
        {
            if (!DevTools.God) Hearts--;   // (Developer mode's god mode: caught, but no heart goes)
            St.Caught++; Party = Math.Max(0, Party - 12); Mult = 1; RelMult = 1; Freeze = 2100; Ring = 0; St.Checks++;
            if (L.Lamp != null) _lampAt = T + Between(L.Lamp);
            if (L.Alarm != null) _alarmAt = T + Between(L.Alarm);
            Emit(new SleepEvent { Type = SleepEvent.Caught, Why = o.Why, Key = o.Key });
        }
        void End(string how) { Over = how; Emit(new SleepEvent { Type = SleepEvent.Over, How = how }); }

        /// <summary>Moves the game on dt ms (at most 8 at a time, as the page does) with the finger down (`hold`) or not.</summary>
        public void Step(double dt, bool hold)
        {
            if (Over != null || AtGate) return;
            // caught: everything stands still, then they're all put to bed
            if (Freeze != 0)
            {
                Freeze = Math.Max(0, Freeze - dt); Held = false;
                if (Freeze == 0)
                {
                    foreach (var q in Sq) q.C = 1;
                    Feathers = 0; Lamp = false; _wasOut = false; Emit(SleepEvent.Shut); V = null; Next = Between(L.Gap) + 500; _mustRelease = hold;
                    if (Hearts <= 0) End("hearts");
                }
                return;
            }
            if (_mustRelease) { if (!hold) _mustRelease = false; hold = false; }   // (a finger still down from before doesn't start the next fight)
            T += dt; double s = dt / 1000;
            if (!L.Blitz) Left -= dt;
            if (Held && !hold) { RelMult = Mult; Emit(SleepEvent.LetGo); } else if (!Held && hold) Emit(SleepEvent.Hold);
            Held = hold;
            double up = 0;
            foreach (var q in Sq) { q.C = hold ? Math.Max(0, q.C - dt / POP) : Math.Min(1, q.C + dt / q.Dive); up += 1 - q.C; }
            up /= Sq.Length;
            if (hold) { Mult = Math.Min(L.Cap, Mult + 0.42 * s * up); Party += L.Base * Math.Floor(Mult) * up * s; if (L.Feathers != 0) Feathers = Math.Min(5, Feathers + 0.85 * s); }
            else { Mult = Math.Max(1, Mult - 3 * s); Feathers = Math.Max(0, Feathers - dt / 125); }
            St.Best = Math.Max(St.Best, (int)Math.Floor(Mult));
            bool o = Out().Any; if (_wasOut && !o) CoveredAt = T; _wasOut = o;
            // the lamp and the alarm clock
            if (hold && !Lamp && T >= _lampAt) { Lamp = true; Emit(SleepEvent.LampOn); }
            if (L.Lamp == null) _lampAt = double.PositiveInfinity; else if (double.IsPositiveInfinity(_lampAt)) _lampAt = T + Between(L.Lamp);
            if (L.Alarm == null) _alarmAt = double.PositiveInfinity; else if (double.IsPositiveInfinity(_alarmAt)) _alarmAt = T + Between(L.Alarm);
            if (Ring == 0 && T >= _alarmAt) { Ring = L.Fuse; Emit(SleepEvent.Alarm); }
            if (Ring != 0)
            {
                Ring -= dt;
                if (Ring <= 0)
                {
                    Ring = 0; _alarmAt = T + Between(L.Alarm); Emit(SleepEvent.AlarmFail);
                    if (V == null || !(V.Ph == "handle" || V.Ph == "open" || V.Ph == "linger"))
                    {
                        V = new SleepVisit { Kind = "alarm", Side = 1, N = 1, P = 0, I = 0, Ph = "handle", U = 0, Dur = Math.Max(L.Handle, 520) };
                        Emit(new SleepEvent { Type = SleepEvent.Handle, Ms = V.Dur });
                    }
                }
            }
            if (V != null) Visit(dt); else { Next -= dt; if (Next <= 0) Spawn(); }
            if (Freeze != 0 || Over != null) return;
            if (!L.Blitz) { if (Party >= 100) { Party = 100; End("full"); } }   // (no clock: the night ends full or out of hearts; the user, 2026-12-15)
            else if (Party >= 100) { Party = 100; AtGate = true; Emit(SleepEvent.Gate); }
        }

        /// <summary>The lamp's and the alarm's next times (for a view's hints; Infinity: not coming).</summary>
        public double LampAt => _lampAt;
        public double AlarmAt => _alarmAt;
    }
}
