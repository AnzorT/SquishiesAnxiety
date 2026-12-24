// Hug It Out (prototypes/park-ideas/hug.html, GAMES.md 1): squishies wander the Crib's living room; now and then one gets
// worried (a grey storm cloud over its head, a shiver). Drag a calm squishy onto a worried one (or the other way): they
// hug, the cloud pops into hearts, both glow happy for a while, and a glowing one walking past a worried one soothes it.
// The worry grows; a squishy whose worry fills up bursts into tears: a heart gone. Two worried ones can't help each other.
// Levels: every 5 hugs, 7 from level 10, 9 from level 20 (PerLevelAt). Twists: level 3 rain clouds (past halfway a cloud
// rains, and a calm squishy who bumps into it catches it), level 5 picky friends (some want one friend only), level 8
// panic (tears make everyone close by worried).
// The squishies are the Crib's live creatures (RigSlot pieces, 2026-12-13, the user: "walk animations like the Crib's";
// in a hug "their faces happy, and those with arms raise them to the right or left, toward whoever they hug"): they
// walk on the Crib's own gaits (House/HouseWalk) turned the way they go, their faces (worried, teary, happy, startled)
// and arms are the rig's ext channels, sent only when the rounded numbers change; a hug is the rig's park_hug move (its
// arms free to reach: rive-rig.js) turned to the partner, the arm on the partner's side up high. 4 in the room at
// levels 1-2, one more every 2 levels, at most 20 (from level 33; each live creature costs the rig's step: OPTIMIZATION.md).
// The score is the hugs (the top counter; 2 coins each: IParkCounted); 40 levels, the pace eased over them (Pace). Plain C#.
using System;
using System.Collections.Generic;
using SquishSquad.Games.Yard;
using SquishSquad.House;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Games.Park
{
    public sealed class HugGame : IParkGame, IParkCounted, IParkCounter, IParkLevelNews, IParkLevelSize
    {
        static readonly string[] ALL = { "mochi", "boba", "mittens", "teddy", "dunkie", "berri", "pip", "bao", "puddi", "mallow", "floof", "kiwi", "peachy", "sealy", "bunbun", "poppy", "bubbly", "hana", "leo", "duchess", "cakey", "choco", "gumdrop", "drako",
            "avo", "biscuit", "frybo", "lemmy", "mamapaws", "melo", "pina", "pitaya", "quill", "scoop", "tutti", "waffles" };   // (2026-12-24: 24 that are out, a room has up to 20 different ones)
        static string[] POOL => ParkRoster.Out(ALL);   // (config/roster: only the ones that are out)
        const double FX0 = 30, FX1 = 1250, FY0 = 450, FY1 = 700, H0 = 160;
        /// <summary>(2026-12-23) A hug is quick while the worry is under this (its cloud not yet half full, no sweat or rain): quick hugs
        /// in a row are the combo, a late one or tears end it. (It was hugs under 3 s apart, but worries come 5 s apart at first.)</summary>
        const double QuickWorry = 0.5;
        public const int RainLevel = 3, PickyLevel = 5, PanicLevel = 8, Levels = 40;
        // (the user, 2026-12-13) the counter is the hugs, each pays 2 coins; 40 levels, a friend more every 2 levels; at level
        // 5 picky ones who only take a hug from one friend (its face in a bubble by the cloud, a heart over that friend)
        public string CountUnit => "hugs";
        public string CardCount => _hugs == 1 ? "1 hug" : _hugs + " hugs";
        public List<(string, int)> CardLines() => YardUi.Lines((_hugs, "hug", "hugs", 2));
        // (the user, 2026-12-15: the counter is the hugs given, with a hug's icon)
        public long Counter => _hugs;
        public string CounterIcon => "hug";
        public int CoinsFor(long count) => (int)Math.Min(int.MaxValue, 2 * count);
        public int MaxLevel => Levels;

        public string Id => "hug";
        public string Title => "Hug It Out";
        public IList<string> How { get; } = new[]
        {
            "A worried squishy gets a storm cloud over its head.",
            "Drag a calm squishy onto a worried one to hug it better. Huggers glow and soothe others.",
            "Too much worry and they burst into tears: you lose a heart. Quick hugs in a row win extra coins.",
        };
        public int PerLevel => 5;
        /// <summary>(2026-12-20, the user) 5 hugs a level, 7 from level 10, 9 from level 20.</summary>
        public int PerLevelAt(int level) => level >= 20 ? 9 : level >= 10 ? 7 : 5;
        public string Unit => "hugs";
        public IList<ParkTwist> Twists { get; } = new[]
        {
            new ParkTwist(RainLevel, "Rain clouds", "A cloud past halfway starts to rain. Calm friends who bump into it catch the worry!"),
            new ParkTwist(PickyLevel, "Picky friends", "Some worried squishies want one friend only: its face shows by the cloud, and a heart floats over that friend. Bring that friend for the hug!"),
            new ParkTwist(PanicLevel, "Panic!", "Tears spread: everyone standing close to a crying squishy gets worried too."),
        };
        public string OverTitle => "Too much worry!";
        public string Inside => "#f4d9b0";
        /// <summary>The level's news: a friend more in the room (every other level to MaxSq), worries sooner and quicker.</summary>
        public IList<string> LevelNews(int level)
        {
            var o = new List<string>();
            int now = Friends(level), before = Friends(level - 1);
            // (words, no numbers: the user, 2026-12-20)
            if (now > before) o.Add("A new friend joins the room!");
            if (level > 1 && PerLevelAt(level) > PerLevelAt(level - 1)) o.Add("Each level needs more hugs now.");
            o.Add(level >= Levels ? "The last level: worries at their fastest!" : "Worries come sooner and grow faster.");
            return o;
        }
        static int Friends(int level) => Math.Min(MaxSq, 4 + (Math.Max(1, level) - 1) / 2);

        public string Hint => _hinted ? null : "Drag a calm squishy onto the worried one!";
        public string Stats => $"{_hugs} hugs · best combo x{Math.Max(1, R?.Combo?.Best ?? 1)}";
        public IEnumerable<string> Pictures
        {
            get
            {
                yield return ParkRoster.Room("living-base"); yield return ParkRoster.Room("living-over-day");
                foreach (var k in POOL) { yield return ParkRoster.Body(k); yield return ParkRoster.Body(k, "sad"); yield return ParkRoster.Body(k, "happy"); }
            }
        }

        sealed class Sq
        {
            public string Key; public double W, X, Y, Tx, Ty, Wait, Worry, Glow, CatchT, Phase, HugT, HugDir = 1, CryT, Bub = -9, BumpAt = -9, BumpAmp, HopAt = -9; public string Mode = "walk", BubMood;
            public int Slot;
            // motion: which way it last went (Face: -1 / 1), the swing while carried,
            // the fall when dropped, the leap into a hug, the cloud's pop-in, the little things it does standing about
            public double Face = 1, PrevX, Swing, SwingV, DropAt = -9, LeapAt = -9, LeapX, LeapY, CloudAt = -9, StartleAt = -9, FidAt = -9, FidNext = 2, FxT;
            public int FidKind;
            // its live creature: the slot, the channels made this frame (E) and the ones last sent (Sent), the gait's
            // state, which way it's turned (degrees: 0 at you, + to its right), how much it's walking, the gait's speed
            public RigSlot Rig; public string Mv = "idle"; public double MvAt;
            public readonly Dictionary<string, double> E = new Dictionary<string, double>(), Sent = new Dictionary<string, double>();
            public readonly HouseWalk.State Gs = new HouseWalk.State();
            public double Spin, Wk, Gv = 1;
            // a picky one (from PickyLevel): the only friend whose hug helps (its key; null: anyone calm); Wanted: some
            // picky one is waiting for this one
            public string Needs; public bool Wanted;
        }
        // little things flying about (hearts, tears, sweat, cloud puffs, sparkles): a ring of slots, nothing made a frame
        struct Fx { public int Kind; public double X, Y, Vx, Vy, G, T0, Dur, Size, Rot, Vr; }
        const int FxN = 64, FxHeart = 1, FxTear = 2, FxSweat = 3, FxPuff = 4, FxSpark = 5;
        readonly Fx[] _fx = new Fx[FxN]; int _fxI;
        void Spawn(int kind, double x, double y, double vx, double vy, double g, double dur, double size, double vr = 0) =>
            _fx[_fxI++ % FxN] = new Fx { Kind = kind, X = x, Y = y, Vx = vx, Vy = vy, G = g, T0 = R.Clock, Dur = dur, Size = size, Rot = R.Rand(-20, 20), Vr = vr };
        // where its cloud is and how big (for the pop when a hug clears it)
        (double x, double y, double k) CloudPlace(Sq s)
        {
            double k = Depth(s.Y), bh = H0 * k, w = Math.Max(0.2, s.Worry);
            return (s.X, s.Y - bh * 0.96 - 40 * k, (0.85 + 0.5 * w) * k);
        }
        ParkRun R;
        readonly List<Sq> _sqs = new List<Sq>();
        int _hugs;
        double _nextWorry, _enterIn;
        bool _hinted;
        Sq _drag, _target; double _ddx, _ddy;

        const double HugDur = 1.5, Leap = 0.28, Drop = 0.17;
        // a crier sobs again this often (s): the rig's sob is a move that ends
        const double SobAgain = 2.6;
        // a creature's box (world units at the front: its body ~170 tall), the most turned to the side it walks (the
        // face still seen), the most in the room
        const double BX = 205, SideMax = 64;
        const int MaxSq = 20;   // (the user, 2026-12-13: up to 20 in the room)
        // the pace: easy at level 1 to hard at level 20, evenly, moving with the level bar between levels
        double Pace(double easy, double hard) => easy + (hard - easy) * Math.Min(1, (R.Level - 1 + Math.Min(1, (double)R.Progress / Math.Max(1, R.PerLevel))) / (Levels - 1));
        static double Depth(double y) => 0.78 + 0.22 * (y - FY0) / (FY1 - FY0);
        static double HeadY(Sq s) => s.Y - H0 * Depth(s.Y) * 0.9;
        static bool Worried(Sq s) => s.Worry > 0 && s.Mode != "cry";
        static bool Calm(Sq s) => s.Worry == 0 && s.Mode != "cry";

        Sq Make(string key, double x, double y)
        {
            int slot = 0; while (_sqs.Exists(q => q.Slot == slot)) slot++;   // (piece ids reused: a few, not one per squishy ever seen)
            var s = new Sq { Key = key, W = Math.Round(H0 / ParkRoster.HW(key)), X = x, Y = y, Phase = R.Rand(0, 6), Slot = slot, Rig = new RigSlot { Key = key, Later = true } };
            s.Rig.SetExt(s.Sent);
            PickTarget(s);
            _sqs.Add(s);
            return s;
        }
        // where to wander: the roomiest of a few spots across the whole floor (farthest from where the others stand and
        // are heading), so they spread out instead of all milling about the middle (the user, 2026-12-13)
        void PickTarget(Sq s)
        {
            double bx = 0, by = 0, best = -1;
            for (int i = 0; i < 6; i++)
            {
                double x = R.Rand(FX0, FX1), y = R.Rand(FY0, FY1), near = 1e9;
                foreach (var o in _sqs)
                {
                    if (o == s) continue;
                    double d1 = (o.X - x) * (o.X - x) + (o.Y - y) * (o.Y - y) * 2.5, d2 = (o.Tx - x) * (o.Tx - x) + (o.Ty - y) * (o.Ty - y) * 2.5;
                    near = Math.Min(near, Math.Min(d1, d2));
                }
                if (near > best) { best = near; bx = x; by = y; }
            }
            s.Tx = bx; s.Ty = by; s.Mode = "walk";
        }
        void Bubble(Sq s, string mood) { s.Bub = R.Clock; s.BubMood = mood; }
        /// <summary>A wobble now (+ squashed, − stretched) or a little hop (motion only: ParkArt.Jelly / Hop).</summary>
        void Bump(Sq s, double amp) { s.BumpAt = R.Clock; s.BumpAmp = amp; }
        void HopUp(Sq s) { s.HopAt = R.Clock; }

        public void Demo(ParkRun run)
        {
            R = run; _sqs.Clear(); Array.Clear(_fx, 0, FxN);
            for (int i = 0; i < 5; i++) { var s = Make(POOL[i], 240 + i * 200, 560 + (i % 2) * 70); s.Mode = "idle"; s.Wait = 99; }
            _sqs[1].Worry = 0.55; _sqs[3].Worry = 0.2;
        }

        public void Begin(ParkRun run)
        {
            R = run; _sqs.Clear(); Array.Clear(_fx, 0, FxN);
            R.Combo = new ParkCombo(); _hugs = 0; _nextWorry = 1.6; _enterIn = 0; _drag = null; _target = null; _hinted = false;
            IList<string> keys = (IList<string>)_only ?? R.Shuffle(POOL);
            for (int i = 0; i < 4; i++) { var s = Make(keys[i], 170 + i * 310 + R.Rand(-40, 40), R.Rand(FY0 + 20, FY1 - 20)); s.Mode = "idle"; s.Wait = R.Rand(0.2, 1.5); }
        }

        // ---- the rules
        void StartWorry()
        {
            var c = _sqs.FindAll(s => Calm(s) && s.Glow <= 0 && s.Mode != "hug" && s.Mode != "enter" && s != _drag);
            if (c.Count == 0) return;
            var w = R.Pick(c); w.Worry = 0.04; w.CloudAt = R.Clock; w.StartleAt = R.Clock; Bump(w, -0.16);   // a startle: a jump, the cloud pops in
            w.Needs = null;
            if (R.Level >= PickyLevel && R.Chance(0.4))
            {
                // picky: one friend only (any other in the room, not one already waited for)
                var f = _sqs.FindAll(o => o != w && o.Mode != "enter" && !o.Wanted && o.Needs == null);
                if (f.Count > 0) { var fr = R.Pick(f); w.Needs = fr.Key; fr.Wanted = true; }
            }
            R.Sfx("blip", 0.7);
        }

        void BurstTears(Sq s)
        {
            s.Mode = "cry"; s.CryT = 2.4; s.Worry = 0; s.Needs = null; Bump(s, 0.26);
            // a splash of tears
            double hk = Depth(s.Y), ey = s.Y - H0 * hk * 0.62;
            for (int i = 0; i < 10; i++) { int sd = i % 2 == 0 ? -1 : 1; Spawn(FxTear, s.X + sd * s.W * hk * 0.25, ey, sd * R.Rand(60, 200), -R.Rand(120, 300), 900, R.Rand(0.6, 0.9), R.Rand(0.8, 1.2), sd * 90); }
            Bubble(s, "sad");
            R.Hurt();
            R.Sfx("st_ouch"); R.Sfx("fail");
            R.Combo?.Miss();
            if (R.Level >= PanicLevel)
                foreach (var o in _sqs)
                    if (o != s && Calm(o) && o.Glow <= 0 && Dist(o, s) < 190 && o.Mode != "hug") o.Worry = Math.Max(o.Worry, 0.22);
        }
        static double Dist(Sq a, Sq b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

        void Hug(Sq a, Sq b)
        {
            double w = Math.Max(a.Worry, b.Worry);
            // the worried one's cloud bursts into puffs
            var wr = a.Worry > b.Worry ? a : b; var cp = CloudPlace(wr);
            for (int i = 0; i < 7; i++) { double an = i / 7.0 * Math.PI * 2; Spawn(FxPuff, cp.x + Math.Cos(an) * 30 * cp.k, cp.y + Math.Sin(an) * 18 * cp.k, Math.Cos(an) * R.Rand(60, 120), Math.Sin(an) * R.Rand(30, 70) - 30, -40, R.Rand(0.45, 0.7), R.Rand(1.1, 1.6) * cp.k); }
            // the hugger leaps from where it was dropped
            a.LeapX = a.X; a.LeapY = a.Y; a.LeapAt = R.Clock;
            a.HugDir = a.X < b.X ? -1 : 1;
            a.X = ParkRun.Clamp(b.X + a.HugDir * (b.W * Depth(b.Y) * 0.52 + a.W * Depth(b.Y) * 0.32), FX0 - 40, FX1 + 40); a.Y = b.Y + 2;
            b.HugDir = -a.HugDir;
            a.Face = -a.HugDir; b.Face = -b.HugDir;   // they turn to each other
            a.Mode = b.Mode = "hug"; a.HugT = b.HugT = HugDur; a.Worry = b.Worry = 0; a.CatchT = b.CatchT = 0; a.Needs = b.Needs = null;
            double mx = (a.X + b.X) / 2, my = Math.Min(HeadY(a), HeadY(b));
            R.Burst("heart", mx, my + 30, 6, 110, 28);
            R.Sfx("sd_squeak"); R.Sfx("fs_heart");
            _hugs++;
            bool late = w > 0.75;
            R.AddRaw(1);   // the score is the hugs
            R.Float("+2 coins", mx, my - 10, late ? "#d1307a" : "#c02bd9");
            if (late) R.Float("Just in time!", mx, my - 70, "#8e1580");
            // (2026-12-23, the user: as Hoop Shot) quick hugs in a row: the counter by the top pill, and coins; it was a "COMBO x3" that paid nothing
            if (w > QuickWorry) R.Combo.Miss(); else R.ComboHit(mx, my, CoinsFor(R.Score));
            if (R.Combo.N >= 2) R.Sfx("sd_star1", 1 + Math.Min(R.Combo.N, 12) * 0.08);
            Bubble(a, "happy"); Bubble(b, "happy");
            _hinted = true;
            R.Success();
        }

        void HugHearts(Sq a)
        {
            double k = Depth(a.Y), mx = a.X + a.W * k * 0.45, my = a.Y - H0 * k * 0.7;
            Spawn(FxHeart, mx + R.Rand(-18, 18), my, R.Rand(-30, 30), -R.Rand(70, 110), -20, R.Rand(0.8, 1.1), R.Rand(0.75, 1.15), R.Rand(-60, 60));
        }

        // ---- touches
        Sq HitSq(double x, double y)
        {
            Sq best = null;
            foreach (var s in _sqs)
            {
                if (s.Mode == "cry" || s.Mode == "hug" || s.Mode == "enter") continue;
                double k = Depth(s.Y), w = s.W * k, h = H0 * k;
                if (x > s.X - w / 2 - 10 && x < s.X + w / 2 + 10 && y > s.Y - h && y < s.Y + 12 && (best == null || s.Y > best.Y)) best = s;
            }
            return best;
        }
        Sq DropTarget(Sq s)
        {
            Sq best = null; double bd = 120;
            foreach (var o in _sqs)
            {
                if (o == s || o.Mode == "cry" || o.Mode == "hug" || o.Mode == "enter") continue;
                double d = Math.Sqrt((o.X - s.X) * (o.X - s.X) + (o.Y - s.Y) * (o.Y - s.Y) * 1.96);
                if (d < bd) { bd = d; best = o; }
            }
            return best;
        }
        public void Down(double x, double y)
        {
            if (R.Over) return;
            var s = HitSq(x, y); if (s == null) return;
            _drag = s; _ddx = s.X - x; _ddy = s.Y - y; _target = null;
            s.Mode = "drag"; Bump(s, -0.16);
            R.Sfx("st_lift");
        }
        public void Move(double x, double y)
        {
            if (_drag == null) return;
            _drag.X = ParkRun.Clamp(x + _ddx, FX0 - 30, FX1 + 30); _drag.Y = ParkRun.Clamp(y + _ddy, FY0, FY1);
            _target = DropTarget(_drag);
        }
        public void Up(double x, double y)
        {
            var s = _drag; if (s == null) return;
            var o = _target; _drag = null; _target = null;
            s.Mode = "idle"; s.Wait = R.Rand(0.6, 1.4); s.DropAt = R.Clock; s.BumpAt = R.Clock + Drop; s.BumpAmp = 0.24;   // falls, then splats
            if (o == null) { R.Sfx("st_land"); return; }
            if (Worried(s) && Worried(o))
            {
                R.Float("They need a calm friend!", (s.X + o.X) / 2, HeadY(o) - 20, "#5a6f9a");
                R.Sfx("sd_wrong");
                s.X += s.X < o.X ? -60 : 60;
            }
            else if (Worried(s) || Worried(o))
            {
                var wr = Worried(s) ? s : o; var other = wr == s ? o : s;
                if (wr.Needs != null && other.Key != wr.Needs)
                {
                    // picky: not this friend
                    R.Float("Only " + ParkRoster.Name(wr.Needs) + "!", wr.X, HeadY(wr) - 20, "#5a6f9a");
                    R.Sfx("sd_wrong"); Bump(wr, 0.12); wr.StartleAt = R.Clock;
                    s.X += s.X < o.X ? -60 : 60;
                }
                else Hug(s, o);
            }
            else { R.Sfx("st_bounce"); s.X += s.X < o.X ? -50 : 50; s.BumpAt = R.Clock + Drop; s.BumpAmp = 0.3; Bump(o, 0.12); }
        }
        public void Key(string k) { }

        // ---- each frame
        public void Step(double dt)
        {
            if (R.Over) { foreach (var s in _sqs) s.Phase += dt; return; }
            int want = Friends(R.Level);   // 4 at levels 1-2, a friend more every 2 levels, 20 from level 33
            _enterIn -= dt;
            if (_sqs.Count < want && _enterIn <= 0)
            {
                _enterIn = 0.7;   // (one at a time walking in)
                var used = new HashSet<string>(); foreach (var q in _sqs) used.Add(q.Key);
                var free = new List<string>(); foreach (var p in _only ?? POOL) if (!used.Contains(p)) free.Add(p);
                if (free.Count == 0) foreach (var p in POOL) if (!used.Contains(p)) free.Add(p);
                if (free.Count == 0) free.AddRange(POOL);   // (more places than squishies that are out: one twice)
                bool left = R.Chance(0.5);
                var s = Make(R.Pick(free), left ? -80 : 1360, R.Rand(FY0 + 40, FY1));
                s.Mode = "enter"; s.Tx = left ? R.Rand(180, 500) : R.Rand(780, 1100); s.Ty = s.Y;
                R.Sfx("sd_hop");
            }
            _nextWorry -= dt;
            if (_nextWorry <= 0) { StartWorry(); _nextWorry = Pace(5.5, 1.3) * R.Rand(0.75, 1.25); }
            double grow = 1 / Pace(13, 5);
            foreach (var s in _sqs)
            {
                s.Phase += dt;
                if (s.Glow > 0) s.Glow -= dt;
                if (Worried(s)) { s.Worry += grow * dt * (s.Mode == "drag" ? 0.6 : 1); if (s.Worry >= 1) BurstTears(s); }
                // (2026-12-19, the user: "the characters that burst into tears should stay crying": for the rest of the run)
                if (s.Mode == "cry") s.CryT += dt;
                if (s.Mode == "hug") { s.HugT -= dt; if (s.HugT <= 0) { s.Mode = "idle"; s.Wait = R.Rand(0.3, 1); s.Glow = 8; HopUp(s); } else if (s.HugDir < 0 && HugDur - s.HugT > 0.35 && (s.FxT -= dt) <= 0) { s.FxT = 0.13; HugHearts(s); } }
                if (s.Mode == "walk" || s.Mode == "enter")
                {
                    // it walks on its own gait (the Crib's: the rig's channels, Pose), at the gait's speed this moment (Gv:
                    // a hopper moves in its hops), slower when worried
                    double dx = s.Tx - s.X, dy = s.Ty - s.Y, d = Math.Sqrt(dx * dx + dy * dy);
                    double sp = (s.Mode == "enter" ? 150 : 85) * (1 - 0.4 * s.Worry) * s.Gv * Depth(s.Y);
                    if (Math.Abs(dx) > 3) s.Face = Math.Sign(dx);
                    if (d <= sp * dt || d < 2) { s.X = s.Tx; s.Y = s.Ty; if (s.Mode == "enter") HopUp(s); s.Mode = "idle"; s.Wait = R.Rand(0.6, 2.6); }
                    else { s.X += dx / d * sp * dt; s.Y += dy / d * sp * dt; }
                }
                else if (s.Mode == "idle")
                {
                    s.Wait -= dt; if (s.Wait <= 0) PickTarget(s);
                    // now and then: a little bounce, a look round, a wiggle
                    if (s.Worry == 0 && (s.FidNext -= dt) <= 0)
                    {
                        s.FidNext = R.Rand(2.2, 4.5); s.FidAt = R.Clock; s.FidKind = R.RandI(0, 2);
                        if (s.FidKind == 0) HopUp(s); else if (s.FidKind == 1) s.Face = -s.Face;
                    }
                }
                // swinging while carried (a spring that lags behind the finger)
                double vx = dt > 0 ? (s.X - s.PrevX) / dt : 0; s.PrevX = s.X;
                double swingTo = s.Mode == "drag" ? ParkRun.Clamp(-vx * 0.045, -30, 30) : 0;
                s.SwingV += (140 * (swingTo - s.Swing) - 9 * s.SwingV) * dt; s.Swing += s.SwingV * dt;
                // sweat when very worried, tears while crying, sparkles round a glowing friend
                if ((s.FxT -= dt) <= 0 && s.Mode != "hug")
                {
                    double hk = Depth(s.Y), bh = H0 * hk;
                    if (Worried(s) && s.Worry > 0.5) { int sd = R.Chance(0.5) ? -1 : 1; Spawn(FxSweat, s.X + sd * s.W * hk * 0.38, s.Y - bh * 0.82, sd * R.Rand(40, 90), -R.Rand(60, 120), 600, 0.55, 0.9); s.FxT = R.Rand(0.2, 0.45) * (1.6 - s.Worry); }
                    else if (s.Mode == "cry") { for (int sd = -1; sd <= 1; sd += 2) Spawn(FxTear, s.X + sd * s.W * hk * 0.22, s.Y - bh * 0.6, sd * R.Rand(50, 130), -R.Rand(80, 170), 800, 0.6, 0.85, sd * 60); s.FxT = 0.12; }
                    else if (s.Glow > 0) { Spawn(FxSpark, s.X + R.Rand(-0.6, 0.6) * s.W * hk, s.Y - bh * R.Rand(0.2, 0.95), 0, -R.Rand(20, 45), 0, R.Rand(0.7, 1.1), R.Rand(0.5, 0.9)); s.FxT = R.Rand(0.25, 0.5); }
                    else s.FxT = 0.2;
                }
            }
            // no standing inside each other
            for (int i = 0; i < _sqs.Count; i++)
                for (int j = i + 1; j < _sqs.Count; j++)
                {
                    Sq a = _sqs[i], b = _sqs[j];
                    if (a.Mode == "hug" || b.Mode == "hug" || a.Mode == "drag" || b.Mode == "drag" || a.Mode == "enter" || b.Mode == "enter") continue;
                    double dx = b.X - a.X, dy = (b.Y - a.Y) * 1.6, d = Math.Sqrt(dx * dx + dy * dy); if (d == 0) d = 1;
                    if (d < 70) { double push = (70 - d) * 0.5 * Math.Min(1, dt * 8), ux = dx / d, uy = dy / d / 1.6; a.X -= ux * push; a.Y -= uy * push; b.X += ux * push; b.Y += uy * push; }
                }
            foreach (var s in _sqs) if (s.Mode != "enter") { s.X = ParkRun.Clamp(s.X, FX0 - 40, FX1 + 40); s.Y = ParkRun.Clamp(s.Y, FY0, FY1); }
            // who's waited for by a picky one
            foreach (var q in _sqs) q.Wanted = false;
            foreach (var q in _sqs) if (q.Needs != null && Worried(q)) foreach (var o in _sqs) if (o.Key == q.Needs) o.Wanted = true;
            // worry spreads by touch (rain clouds); a glowing friend soothes
            foreach (var c in _sqs)
            {
                if (c.Mode == "cry") continue;
                if (Worried(c))
                {
                    foreach (var g in _sqs)
                        if (g.Glow > 0 && g != c && Dist(g, c) < 120 && (c.Needs == null || g.Key == c.Needs))
                        {
                            c.Worry -= 0.22 * dt;
                            if (c.Worry <= 0.02) { c.Worry = 0; c.Needs = null; Bubble(c, "happy"); HopUp(c); R.Sfx("fs_heart"); R.Float("Calm!", c.X, HeadY(c), "#c02bd9"); }
                            break;
                        }
                    continue;
                }
                if (R.Level < RainLevel || c.Glow > 0 || c.Mode == "hug" || c.Mode == "drag" || c.Mode == "enter") { c.CatchT = 0; continue; }
                bool near = false;
                foreach (var o in _sqs) if (o != c && Worried(o) && o.Worry > 0.5 && Dist(o, c) < 100) { near = true; break; }
                c.CatchT = near ? c.CatchT + dt : 0;
                if (c.CatchT > 0.6) { c.CatchT = 0; c.Worry = 0.12; Bump(c, -0.14); R.Sfx("blip", 0.6); }
            }
        }

        // ---- drawing
        public void Draw(ParkCanvas c)
        {
            c.Img("room0", ParkRoster.Room("living-base"), 1562, 720, ParkCanvas.At(-141, 0));
            c.Img("room1", ParkRoster.Room("living-over-day"), 1562, 720, ParkCanvas.At(-141, 0));
            // back to front
            var order = new List<Sq>(_sqs);
            order.Sort((a, b) => (a.Y + (a.Mode == "drag" ? 1000 : 0)).CompareTo(b.Y + (b.Mode == "drag" ? 1000 : 0)));
            double t = R.Clock, dtp = Math.Max(0, Math.Min(0.1, t - _poseT)); _poseT = t;
            foreach (var s in order) { Pose(s, t, dtp); DrawSq(c, s, t); }
            DrawFx(c, t);
            // the calm meter (bottom left)
            if (ParkCanvas.Poster) return;
            int calmN = 0; foreach (var s in _sqs) if (s.Worry == 0 && s.Mode != "cry") calmN++;
            int n = _sqs.Count;
            c.Ui("calm", ParkCanvas.K("calm", calmN, n), 250, 46, s =>
            {
                // (2026-12-14, the user: its background "match the style of what we have today": the hub's wooden plaque,
                // brown words, the bar in a dark groove ringed like Squishdoku's clock)
                SquishSquad.Games.Yard.View.YardGameModel.WoodPlaque(s, 0, 0, 250, 43, 21.5f);
                s.Text("CALM", 16, 13.5f, ParkArt.Text(16, "#7a4a22", ParkArt.Nun));
                s.Text(calmN + "/" + n, 66, 11.5f, ParkArt.Text(20, "#5b3418"));
                s.Box(122.5f, 13, 113, 17, new SquishSquad.Ui.BoxStyle { Background = "#ffffff", Radius = 999, BorderWidth = 1.5f, BorderColor = "#6b4426" });
                s.Box(124, 14.5f, 110, 14, new SquishSquad.Ui.BoxStyle { Gradient = new[] { "rgb(84,50,26)", "rgb(122,78,44)" }, Radius = 999 });
                if (calmN > 0) s.Box(124, 14.5f, (float)Math.Max(14, 110.0 * calmN / Math.Max(1, n)), 14, new SquishSquad.Ui.BoxStyle { Gradient = new[] { "#8fd0ff", "#ff9ad8" }, GradientAngle = 90, Radius = 999 });
                return s;
            }, ParkCanvas.At(-112, 654), 1, 4);   // (at the room's left edge: the user, 2026-12-14, "more to the left")
        }

        // ---- its live creature: which way it's turned, its gait, its face and arms (the rig's ext channels), its move
        double _poseT;
        readonly List<string> _keys = new List<string>();
        void Pose(Sq s, double t, double dt)
        {
            var E = s.E;
            _keys.Clear(); _keys.AddRange(E.Keys); for (int i = 0; i < _keys.Count; i++) E[_keys[i]] = 0;
            bool moving = s.Mode == "walk" || s.Mode == "enter", hug = s.Mode == "hug", drag = s.Mode == "drag", cry = s.Mode == "cry";
            double w = s.Worry;
            // turned the way it goes (the Crib's facing; never quite side-on, so its face is seen), to its partner in a
            // hug, a little toward where it last went standing about, round to look about (the fidget)
            double tgt;
            if (moving)
            {
                tgt = Math.Atan2(s.Tx - s.X, (s.Ty - s.Y) * 1.4) * 180 / Math.PI;
                double a = Math.Abs(tgt), sg = tgt < 0 ? -1 : 1; tgt = sg * (a <= 90 ? Math.Min(a, SideMax) : Math.Max(a, 180 - SideMax));
            }
            else if (hug) tgt = -s.HugDir * 6;   // (faces to you, only a hint turned: the user, 2026-12-13)
            else if (cry) tgt = 0;
            else if (drag) tgt = s.Face * 22;
            else tgt = s.Face * (s.FidKind == 1 && t - s.FidAt < 1.3 ? 58 : 14);
            double dd = ((tgt - s.Spin) % 360 + 540) % 360 - 180; s.Spin += dd * Math.Min(1, dt * (hug ? 10 : 7));
            s.Wk += ((moving ? 1 : 0) - s.Wk) * Math.Min(1, dt * 8);
            var walk = ParkRoster.Walk;
            if (walk != null) { var g = walk.Step(s.Key, s.Gs, E, s.Wk, dt, moving ? (s.Mode == "enter" ? 1.35 : 1 - 0.3 * w) : 0, s.Spin); s.Gv = 1 + (g.V - 1) * s.Wk; }
            E["spin"] = s.Spin;
            if (hug)
            {
                // happy all over, its face to you; the arm on the partner's side reaches out to it (armR is the one on
                // your right), the other kept in, squeezing
                double into = HugDur - s.HugT, q = Math.Min(1, into / 0.25) * (s.HugT < 0.25 ? s.HugT / 0.25 : 1);
                double sq = into > 0.4 && into < 1.25 ? Math.Pow(Math.Sin((into - 0.4) / 0.85 * Math.PI * 3), 2) : 0;
                Add(E, "hap", q); Add(E, "smile", q); Add(E, "close", 0.35 * sq);
                Add(E, s.HugDir < 0 ? "armR" : "armL", (100 + 14 * sq) * q); Add(E, s.HugDir < 0 ? "armL" : "armR", (8 + 6 * sq) * q);
            }
            else if (drag)
            {
                // carried: wide-eyed, paws flailing (calm: a happy surprise)
                Add(E, "wide", 0.8); Add(E, "open", 0.45);
                Add(E, "armL", 115 + 30 * Math.Sin(t * 13)); Add(E, "armR", 115 - 30 * Math.Sin(t * 13));
                if (w > 0) { Add(E, "frown", 0.3 + 0.5 * w); Add(E, "smile", -0.4 * w); } else Add(E, "smile", 0.4);
            }
            else if (!cry)
            {
                if (w > 0)
                {
                    // worried: a frown, the mouth turned down, teary near the end, startled when the cloud comes
                    Add(E, "frown", 0.3 + 0.6 * w); Add(E, "smile", -(0.25 + 0.65 * w)); Add(E, "hap", -0.3 * w);
                    if (w > 0.55) Add(E, "teary", Math.Min(1, (w - 0.55) / 0.3));
                    double st = t - s.StartleAt; if (st >= 0 && st < 0.6) { double k = 1 - st / 0.6; Add(E, "wide", k); Add(E, "open", 0.5 * k); Add(E, "armL", 70 * k); Add(E, "armR", 70 * k); }
                }
                else if (s.Glow > 0 || t - s.HopAt < 0.8)
                {
                    // glowing after a hug: beaming, paws up on the happy hop
                    double hk = Math.Max(0, 1 - (t - s.HopAt) / 0.8);
                    Add(E, "hap", 0.9); Add(E, "smile", 0.85); Add(E, "armL", 120 * hk); Add(E, "armR", 120 * hk);
                }
                else Add(E, "smile", 0.25);
            }
            // its move: sobbing, standing in a hug or carried (the arms free to reach), or just standing
            string mv = cry ? "sob" : hug || drag ? "park_hug" : "idle";
            if (mv != s.Mv) { s.Mv = mv; s.MvAt = t; s.Rig.Play(mv); }
            else if (cry && t - s.MvAt > SobAgain) { s.MvAt = t; s.Rig.Play(mv); }   // (still crying: the sob again)
            // to the rig only what changed (rounded: not a trip a frame for nothing)
            bool ch = false;
            foreach (var kv in E)
            {
                double v = Math.Round(kv.Value * 100) / 100;
                if (!s.Sent.TryGetValue(kv.Key, out var o) || Math.Abs(v - o) > 0.0049) { _keys.Clear(); ch = true; break; }
            }
            if (ch) { _keys.AddRange(E.Keys); foreach (var k in _keys) s.Sent[k] = Math.Round(E[k] * 100) / 100; s.Rig.SetExt(s.Sent); }
        }
        static void Add(Dictionary<string, double> e, string k, double v) => e[k] = (e.TryGetValue(k, out var o) ? o : 0) + v;

        static readonly string[] FxIds = MakeFxIds();
        static string[] MakeFxIds() { var a = new string[FxN]; for (int i = 0; i < FxN; i++) a[i] = "fx" + i; return a; }
        const string Sweat = "<path d=\"M7 0 C10 6 13 10 13 13 A6 6 0 0 1 1 13 C1 10 4 6 7 0z\" fill=\"#bfe6ff\" stroke=\"#fff\" stroke-width=\"1.5\"/>";
        const string Puff = "<circle cx=\"20\" cy=\"20\" r=\"18\" fill=\"#f4f6fb\" stroke=\"#fff\" stroke-width=\"3\"/><circle cx=\"14\" cy=\"14\" r=\"5\" fill=\"#fff\"/>";
        void DrawFx(ParkCanvas c, double t)
        {
            for (int i = 0; i < FxN; i++)
            {
                ref var f = ref _fx[i];
                if (f.Kind == 0) continue;
                double a = t - f.T0;
                if (a < 0 || a >= f.Dur) { f.Kind = 0; continue; }
                double x = f.X + f.Vx * a, y = f.Y + f.Vy * a + f.G * a * a / 2, u = a / f.Dur;
                double k = f.Size * Math.Min(1, a / 0.08) * (f.Kind == FxPuff ? 0.6 + 0.6 * u : 1), op = u < 0.65 ? 1 : 1 - (u - 0.65) / 0.35, rot = f.Rot + f.Vr * a;
                if (f.Kind == FxSpark) { k *= Math.Sin(u * Math.PI); op = 1; }
                switch (f.Kind)
                {
                    case FxHeart: c.Svg(FxIds[i], "fxheart", 24, 24, ParkIcons.Heart, ParkCanvas.Mid(x, y, 24, 24, k, rot), op, 2); break;
                    case FxTear: c.Svg(FxIds[i], "tear", 14, 21, Tear, ParkCanvas.Mid(x, y, 14, 21, k, rot), op, 2); break;
                    case FxSweat: c.Svg(FxIds[i], "fxsweat", 14, 20, Sweat, ParkCanvas.Mid(x, y, 14, 20, k, rot), op, 2); break;
                    case FxPuff: c.Svg(FxIds[i], "fxpuff", 40, 40, Puff, ParkCanvas.Mid(x, y, 40, 40, k), op * 0.95, 3); break;
                    case FxSpark: c.Svg(FxIds[i], "fxspark", 24, 24, ParkIcons.Spark, ParkCanvas.Mid(x, y, 24, 24, k, rot), op, 1); break;
                }
            }
        }

        static string CloudSvg(int shade)
        {
            double cc = 225 - 125 * shade / 8.0;
            string cf = $"rgb({(int)cc},{(int)(cc + 6)},{(int)Math.Min(255, cc + 22)})";
            return "<g fill=\"#fff\"><circle cx=\"36\" cy=\"44\" r=\"21\"/><circle cx=\"62\" cy=\"34\" r=\"27\"/><circle cx=\"87\" cy=\"46\" r=\"19\"/><rect x=\"26\" y=\"44\" width=\"72\" height=\"24\" rx=\"12\"/></g>"
                + $"<g fill=\"{cf}\"><circle cx=\"36\" cy=\"44\" r=\"17\"/><circle cx=\"62\" cy=\"34\" r=\"23\"/><circle cx=\"87\" cy=\"46\" r=\"15\"/><rect x=\"30\" y=\"46\" width=\"64\" height=\"18\" rx=\"9\"/></g>"
                + "<ellipse cx=\"54\" cy=\"26\" rx=\"10\" ry=\"5\" fill=\"#fff\" fill-opacity=\".35\"/>";
        }
        const string Drops = "<g stroke=\"#7fb8ff\" stroke-width=\"4\" stroke-linecap=\"round\"><line x1=\"40\" y1=\"0\" x2=\"37\" y2=\"10\"/><line x1=\"56\" y1=\"6\" x2=\"53\" y2=\"16\"/><line x1=\"72\" y1=\"0\" x2=\"69\" y2=\"10\"/><line x1=\"86\" y1=\"4\" x2=\"83\" y2=\"14\"/></g>";
        const string Bolt = "<path d=\"M18 0 6 18h10l-6 14 16-20H16l6-12z\" fill=\"#ffd23a\" stroke=\"#fff\" stroke-width=\"2\" stroke-linejoin=\"round\"/>";
        const string Tear = "<path d=\"M7 0 C11 7 14 11 14 14 A7 7 0 0 1 0 14 C0 11 3 7 7 0z\" fill=\"#8fd0ff\" stroke=\"#fff\" stroke-width=\"2\"/>";

        void DrawSq(ParkCanvas c, Sq s, double t)
        {
            string id = ParkCanvas.N("s", s.Slot);
            double k = Depth(s.Y), w = s.Worry, ph = s.Phase;
            double lift = 0, sx = 1, sy = 1, rot = 0, tx = 0, x = s.X, y = s.Y;
            // (walking: its gait is the rig's own; standing: the rig breathes)
            // standing about: a wiggle
            double fa = t - s.FidAt;
            if (s.FidKind == 2 && fa >= 0 && fa < 0.7 && s.Mode == "idle") rot += Math.Sin(fa * 22) * 7 * (1 - fa / 0.7);
            if (s.Mode == "drag")
            {
                // carried: up and stretched, swinging behind the finger
                lift = 30 + Math.Sin(ph * 9) * 3; sx = 0.92; sy = 1.1;
            }
            rot += s.Swing;
            // dropped: it falls the last bit, then splats (the Jelly below, set to start as it lands)
            double du = (t - s.DropAt) / Drop;
            if (du >= 0 && du < 1 && s.Mode != "drag") { lift += 30 * (1 - du * du); sx = 0.94; sy = 1.08; }
            if (s.Mode == "hug")
            {
                double into = HugDur - s.HugT;
                // the hugger's leap in, from where it was let go
                double lu = (t - s.LeapAt) / Leap;
                if (lu >= 0 && lu < 1) { double e = lu * lu * (3 - 2 * lu); x = s.LeapX + (s.X - s.LeapX) * e; y = s.LeapY + (s.Y - s.LeapY) * e; lift += Math.Sin(lu * Math.PI) * 46 + 30 * (1 - lu); sx = 0.9; sy = 1.12; }
                else
                {
                    // lean in, three squeezes, ease back
                    double q = Math.Sin(Math.Min(1, Math.Max(0, into - 0.2) / 0.2) * Math.PI / 2) * (s.HugT < 0.22 ? s.HugT / 0.22 : 1);
                    double sq = into > 0.4 && into < 1.25 ? Math.Pow(Math.Sin((into - 0.4) / 0.85 * Math.PI * 3), 2) * 0.07 : 0;
                    sx = 1 + 0.1 * q + sq; sy = 1 - 0.08 * q - sq; rot = s.HugDir * -(10 + 60 * sq) * q; tx = s.HugDir * -(12 + 40 * sq) * q; lift = sq * 50;
                }
            }
            if (s.Mode == "cry") { double b = Math.Abs(Math.Sin(ph * 9)); sy = 1 - 0.05 * b; sx = 1 + 0.04 * b; }   // sobbing (with the rig's sob)
            if (w > 0 && s.Mode != "hug")
            {
                // worried: hunched down, trembling harder as it grows
                sy *= 1 - 0.08 * w; sx *= 1 + 0.05 * w;
                tx += Math.Sin(ph * 55) * (1 + 5 * w);
            }
            // the startle, the wobble after a bump, the happy hop
            var stl = ParkArt.Hop((t - s.StartleAt) / 0.38, 26);
            double j = ParkArt.Jelly(t - s.BumpAt, s.BumpAmp);
            var hop = ParkArt.Hop((t - s.HopAt) / 0.55, 38);
            j += hop.sq + stl.sq; lift += hop.lift + stl.lift;
            sx *= 1 + j; sy *= 1 - j;   // (turning is the rig's own: Pose's spin)
            double bw = s.W * k, bh = H0 * k;
            // the shadow (pink and glowing under a drop target)
            bool tgt = _target == s;
            c.Svg(ParkCanvas.N(id, "sh"), tgt ? "hugsh|t" : "hugsh", 120, 30, () => ParkArt.Shadow(120, 30, tgt ? "rgba(255,92,198,0.75)" : "rgba(91,58,41,0.30)", tgt ? "sht" : "sh"),
                ParkCanvas.Mid(x, y + 2, 120, 30) * Affine.Translate(60, 15) * Affine.ScaleBy(bw * (tgt ? 1.3 : 0.72) * (s.Mode == "drag" ? 1 : 1 - Math.Min(0.4, lift / 90)) / 120, s.Mode == "drag" ? 0.7 * k : k) * Affine.Translate(-60, -15), s.Mode == "drag" ? 0.6 : 1, 4);
            // the glow behind a happy hugger
            if (s.Glow > 0 || s.Mode == "hug")
            {
                double ga = s.Mode == "hug" ? 1 : Math.Min(1, s.Glow / 1.5) * (0.75 + 0.25 * Math.Sin(t * 5));
                c.Svg(ParkCanvas.N(id, "gl"), "huggl", 100, 100, () => "<defs><radialGradient id=\"g\"><stop offset=\"0\" stop-color=\"#fff6a8\" stop-opacity=\".95\"/><stop offset=\".5\" stop-color=\"#ffa8e4\" stop-opacity=\".55\"/><stop offset=\"1\" stop-color=\"#ffa8e4\" stop-opacity=\"0\"/></radialGradient></defs><circle cx=\"50\" cy=\"50\" r=\"50\" fill=\"url(#g)\"/>",
                    ParkCanvas.Mid(x + tx, y - bh * 0.5 - lift, 100, 100, bh * 1.35 / 100), ga, 0);
            }
            c.Rig(ParkCanvas.N("r", s.Key), s.Rig, BX, ParkCanvas.RigFeet(x, y, BX * k, sx, sy, rot, lift, tx));
            // tears
            if (s.Mode == "cry")
                for (int i = 0; i < 2; i++)
                {
                    double u = ((t + i * 0.35) % 0.7) / 0.7;
                    c.Svg(ParkCanvas.N(ParkCanvas.N(id, "t"), i), "tear", 14, 21, () => Tear, ParkCanvas.Mid(s.X + (i == 0 ? -1 : 1) * bw * 0.28, s.Y - bh * 0.6 + u * 50, 14, 21, 0.6 + 0.4 * u), 1 - u, 2);
                }
            // the worry cloud: greyer and bigger as it grows; rain past halfway (from the rain level), a bolt near the end
            if (w > 0 && s.Mode != "cry" && s.Mode != "hug")
            {
                int shade = (int)Math.Round(Math.Min(1, w) * 8);
                // it pops in (overshooting), bobs over the head, and throbs when it's about to burst
                double pin = ParkArt.Back(Math.Min(1, (t - s.CloudAt) / 0.4)), throb = w > 0.8 ? 1 + 0.05 * Math.Sin(t * 14) : 1;
                double ck = (0.85 + 0.5 * w) * pin * throb, cx = x + tx * 0.5, cy = y - bh * 0.96 - lift * 0.8 + Math.Sin(t * 2.6 + s.Slot) * 4;
                var cm = Affine.Translate(cx, cy) * Affine.Rotate(Math.Sin(ph * 3) * 5) * Affine.ScaleBy(ck * k, ck * k) * Affine.Translate(-60, -83);
                bool rain = w > 0.5 && R.Level >= RainLevel;
                if (rain)
                    for (int i = 0; i < 2; i++)
                    {
                        double u = ((t + i * 0.27) % 0.55) / 0.55;
                        c.Svg(ParkCanvas.N(ParkCanvas.N(id, "dr"), i), "hugdrops", 120, 16, () => Drops, cm * Affine.Translate(0, 66 + u * 22), 1 - u, 2);
                    }
                c.Svg(ParkCanvas.N(id, "cl"), ParkCanvas.K("hugcloud", shade), 120, 92, () => CloudSvg(shade), cm, 1, 4);
                if (s.Needs != null && !ParkCanvas.Poster)
                {
                    // picky: the one friend it wants, in a little bubble by the cloud
                    double nk = k * 0.62 * Math.Min(1, pin), nx = cx + 70 * k, ny = cy - 34 * k + Math.Sin(t * 3.1) * 3;
                    c.Svg(ParkCanvas.N(id, "nb"), "hugneedbub", 86, 100, () => ParkArt.Bubble("#ff5cc6"), ParkCanvas.Mid(nx, ny, 86, 100, nk), 1, 4);
                    double fw = 58 / Math.Max(1, ParkRoster.HW(s.Needs)), fh = 58;
                    if (fw > 60) { fh *= 60 / fw; fw = 60; }
                    c.Img(ParkCanvas.N(id, "nf"), ParkRoster.Body(s.Needs, "happy"), fw, fh, Affine.Translate(nx, ny - 5 * nk) * Affine.ScaleBy(nk, nk) * Affine.Translate(-fw / 2, -fh / 2 + 3));
                }
                if (w > 0.8)
                {
                    double b = (t % 0.9) / 0.9; bool on = (b > 0.61 && b < 0.76) || (b > 0.85 && b < 0.93);
                    if (on) c.Svg(ParkCanvas.N(id, "bo"), "hugbolt", 28, 34, () => Bolt, cm * Affine.Translate(48, 58), 1, 2);
                }
            }
            // waited for by a picky one: a heart bobbing over its head
            if (s.Wanted && s.Mode != "hug" && !ParkCanvas.Poster)
            {
                double hb = 1 + 0.12 * Math.Sin(t * 8);
                c.Svg(ParkCanvas.N(id, "wh"), "fxheart", 24, 24, ParkIcons.Heart, ParkCanvas.Mid(x + tx, HeadY(s) - lift - 26 + Math.Sin(t * 4) * 5, 24, 24, 1.5 * k * hb), 1, 2);
            }
            // a face bubble over the head (happy after a hug, sad when crying)
            double ba = R.Clock - s.Bub;
            if (ba >= 0 && ba < 1.4 && !ParkCanvas.Poster)
            {
                double u = ba / 1.4, sc = u < 0.15 ? 1.12 * u / 0.15 : u < 0.25 ? 1.12 - 0.12 * (u - 0.15) / 0.1 : u < 0.8 ? 1 : 1 - 0.15 * (u - 0.8) / 0.2;
                double op = u < 0.15 ? u / 0.15 : u < 0.8 ? 1 : 1 - (u - 0.8) / 0.2, by = HeadY(s) - 60 - (u > 0.8 ? 14 * (u - 0.8) / 0.2 : 0);
                string ring = s.BubMood == "sad" ? "#6f8fc0" : "#ff5cc6";
                c.Svg(ParkCanvas.N(id, "bb"), ParkCanvas.K("hugbub", ring), 86, 100, () => ParkArt.Bubble(ring), ParkCanvas.Mid(s.X, by, 86, 100, sc), op, 4);
                double fw = 58 / Math.Max(1, ParkRoster.HW(s.Key)), fh = 58;
                if (fw > 60) { fh *= 60 / fw; fw = 60; }
                c.Img(ParkCanvas.N(id, "bf"), ParkRoster.Body(s.Key, s.BubMood), fw, fh, Affine.Translate(s.X, by - 5) * Affine.ScaleBy(sc, sc) * Affine.Translate(-fw / 2, -fh / 2 + 3), op);
            }
        }

        static bool Free(Sq s) => !Worried(s) && s.Mode != "hug" && s.Mode != "cry" && s.Mode != "enter" && s.Mode != "drag";
        bool Helpable(Sq w) { if (w.Needs == null) return true; foreach (var s in _sqs) if (s.Key == w.Needs && s != w && Free(s)) return true; return false; }

        string[] _only;
        /// <summary>(tools/unity/park-games poster) The squishies a run starts with, in this order, and the ones that come
        /// in after (instead of the pool's).</summary>
        public void TestOnly(params string[] keys) => _only = keys;

        /// <summary>(tests) the room's squishies: worry one now.</summary>
        public void Worry(int i, double w) { if (i < _sqs.Count) _sqs[i].Worry = w; }
        public int Count => _sqs.Count;
        public (double x, double y) Where(int i) => (_sqs[i].X, _sqs[i].Y - 60);

        /// <summary>(tests) A player's move: the most worried one hugged by the nearest calm one.</summary>
        public void BotStep()
        {
            if (!BotPlan(out double x0, out double y0, out double x1, out double y1)) return;
            Down(x0, y0); if (_drag == null) return;
            Move(x1, y1); Up(x1, y1);
        }
        /// <summary>(tests) Where a player would grab (x0, y0) and drop (x1, y1) for the next hug; false if no one needs one.</summary>
        public bool BotPlan(out double x0, out double y0, out double x1, out double y1)
        {
            x0 = y0 = x1 = y1 = 0;
            Sq w = null, c = null;
            foreach (var s in _sqs) if (Worried(s) && s.Mode != "hug" && s.Mode != "enter" && Helpable(s) && (w == null || s.Worry > w.Worry)) w = s;
            if (w == null) return false;
            foreach (var s in _sqs) if (Free(s) && (w.Needs == null || s.Key == w.Needs) && (c == null || Dist(s, w) < Dist(c, w))) c = s;
            if (c == null) return false;
            x0 = c.X; y0 = c.Y - 40; x1 = w.X + (c.X < w.X ? -10 : 10); y1 = w.Y - 40;
            return true;
        }
    }
}
