// Seesaw Snooze (prototypes/park-ideas/seesaw.html, GAMES.md 3): sleepy squishies in nightcaps drift down onto a giant
// cushioned seesaw in the Crib's bedroom at night. Tap a sleeper to hop it to the same spot on the other side; keep the
// plank level. Tilted past 10 degrees for 1.4 s and the low side slides off, waking up crying: a heart. A finished nap
// pays the sleeper's weight in coins (the user, 2026-12-13: coins, no points; the counter is the coins).
// Levels: every 5 finished naps. Twists: level 3 heavy sleepers (weight 3), level 4 rolling over (sleepers roll one
// step further out now and then).
// The sleepers are the Crib's live creatures (2026-12-13): the rig move park_sleep (eyes shut, head dropped, a slow
// deep breath), uneasy in their sleep when their side is about to tip, half-waking and flailing as they're hopped
// over, a big yawn and stretch on waking, the happy move as they go and sobbing as they slide off. Plain C#.
using System;
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Games.Park
{
    public sealed class SeesawGame : IParkGame, IParkCounted
    {
        const double PX = 640, PY = 520, GAP = 100, MAXA = 18, DANGER = 10, K = 1.15, BASEY = -22;
        const int SLOTS = 5;
        static double Size(int w) => w == 1 ? 104 : w == 2 ? 128 : 154;
        public const int HeavyLevel = 3, RollLevel = 4;
        // the harder levels (shown to the user, 2026-12-13): light sleepers, grumpy ones, sleepwalkers, gusts of wind, longer naps
        public const int LightLevel = 6, GrumpyLevel = 7, WalkLevel = 8, WindLevel = 9, LongLevel = 10;
        /// <summary>The sleepers (their eyes-closed pictures are made ahead for these).</summary>
        public static readonly string[] POOL = { "mochi", "teddy", "puddi", "mallow", "floof", "boba", "mittens", "dunkie", "berri", "pip", "bao", "kiwi", "peachy", "sealy", "bunbun", "poppy", "hana", "leo", "cakey", "choco", "gumdrop", "nimbo", "biscuit", "lemmy" };

        public string Id => "seesaw";
        public string Title => "Seesaw Snooze";
        public IList<string> How { get; } = new[]
        {
            "Sleepy squishies drift down where the arrow shows. Bigger ones are heavier: 1 or 2.",
            "Tap a sleeper to hop it to the other side. Keep the ball in the green.",
            "Tilted too long and the low side slides off: a heart. After a nap they leave happy: a coin for each weight!",
        };
        public string CountUnit => "coins";
        public int CoinsFor(long count) => (int)Math.Min(int.MaxValue, count);
        public int MaxLevel => 0;
        public int PerLevel => 5;
        public string Unit => "naps";
        public IList<ParkTwist> Twists { get; } = new[]
        {
            new ParkTwist(HeavyLevel, "Heavy sleepers", "The big ones are coming: weight 3. One of them tips the plank a lot!"),
            new ParkTwist(RollLevel, "Rolling over", "Sleepers roll over in their sleep and move one step further out."),
            new ParkTwist(LightLevel, "Light sleepers", "Yellow caps sleep lightly: hop them once and they're fine, twice and they wake up crying!"),
            new ParkTwist(GrumpyLevel, "Grumpy sleepers", "Red caps want room: keep their neighbours away or they stomp off in a huff."),
            new ParkTwist(WalkLevel, "Sleepwalkers", "Green caps sleepwalk up and down the plank. Keep the balance as they go!"),
            new ParkTwist(WindLevel, "Windy night", "Gusts of wind push one side of the seesaw down. Watch the window!"),
            new ParkTwist(LongLevel, "Long naps", "Everyone naps half as long again: the plank fills up!"),
        };
        public string OverTitle => "Everyone's awake!";
        public string Inside => "#1d1240";
        public string Hint => _hops == 0 && _sl.Count > 0 ? "Tap a sleeper to hop it to the other side!" : null;
        public string Stats => $"{_naps} naps · {(int)(_t / 60)}:{((int)(_t % 60)).ToString("00")}";
        public IEnumerable<string> Pictures
        {
            get
            {
                yield return ParkRoster.Room("bed-base"); yield return ParkRoster.Room("bed-over-night");
                foreach (var k in POOL) { yield return ParkRoster.Body(k, "happy"); yield return ParkRoster.Body(k, "sad"); }
            }
        }

        sealed class Sl
        {
            public string Key, State; public int W, Slot, ToSlot, Piece; public double H, Wd, X, Y, Rot, Fall, FallDur, Nap, RollIn, Roll = -1, RollFrom, Hop, From, WakeT, Lt, Sx, Sy, Dir, Rot0, Bd, LandAt = -9, YawnAt = -9, ShakeAt = -9;
            public bool Down;
            // the harder levels: light / grumpy / walk (its cap's colour), hops taken, how cross it is, its sleepwalk
            public string Trait = ""; public int Hops, WalkDir; public double Grr, WalkIn, GrrAt = -9;
            // its live creature: the rig, its size (its rest body box, scaled to H tall), its channels and move
            public RigSlot Rig; public (double x, double y, double w, double h) Bx; public (double x, double y, double w, double a) Hd; public double Rk, CapW; public string Mv;
            public readonly Dictionary<string, double> E = new Dictionary<string, double>(), Sent = new Dictionary<string, double>();
        }
        sealed class Bub { public string Key, Mood; public double X, Y, At; }
        sealed class Tear { public double X, Y, Tx, At; }

        ParkRun R;
        readonly List<Sl> _sl = new List<Sl>();
        readonly List<Bub> _bubs = new List<Bub>();
        readonly List<Tear> _tears = new List<Tear>();
        double _t, _ang, _vel, _danger, _creak, _next, _gustIn = 12, _gustT = -1, _gustF; int _gustDir;
        int _naps, _hops;
        List<string> _pool;

        public void Demo(ParkRun run)
        {
            R = run; Clear();
            _pool = new List<string> { "mochi", "teddy", "puddi", "mallow", "floof" };
            Put("mochi", 2, -3); Put("teddy", 1, 2); Put("puddi", 1, 4);
            _ang = Target(); _hops = 1;
        }
        /// <summary>(tests) Sleepers in a row on a level plank, to look at their caps.</summary>
        public void TestLineup(ParkRun run, IList<string> keys, int w)
        {
            R = run; Clear(); _pool = new List<string>(keys);
            int[] slots = keys.Count <= 8 ? new[] { -4, -3, -2, -1, 1, 2, 3, 4 } : new[] { -5, -4, -3, -2, -1, 1, 2, 3, 4, 5 };
            for (int i = 0; i < keys.Count && i < slots.Length; i++) Put(keys[i], w, slots[i]);
            _ang = 0; _vel = 0; _hops = 1; _next = 999;
        }
        /// <summary>(tests) A sleeper put down by hand, with its trait (the ideas' videos).</summary>
        public void TestPut(string key, int w, int slot, string trait) { var z = Make(key, w); z.Slot = slot; z.Trait = trait ?? ""; z.WalkDir = Math.Sign(slot); Land(z, true); _sl.Add(z); }
        /// <summary>(tests) Taps the sleeper on `slot`; starts a gust (`dir`); holds back the next drop.</summary>
        public void TestTap(int slot) { foreach (var z in _sl) if (z.Slot == slot && z.State == "sleep") { Tap(z); return; } }
        public void TestGust(int dir) { _gustT = 0; _gustDir = dir; R.Sfx("swoosh", 0.7, 0.5); R.Float("Windy!", 640 + dir * 400, 200, "#45189a", true); }
        public void TestDropIn(double s) { _next = s; }
        public void TestSettle() { _ang = Target(); _vel = 0; }
        public void TestPool() { _pool = R.Shuffle(POOL); }
        public string TestState => $"ang {_ang:0.0} gust {_gustF:0.0} torque {Torque()} gustT {_gustT:0.00}";
        void Put(string key, int w, int slot)
        {
            var z = Make(key, w); z.Slot = slot; Land(z, true); _sl.Add(z);
        }

        public void Begin(ParkRun run)
        {
            R = run; Clear();
            _pool = R.Shuffle(POOL);
            _next = 0.8; _hops = 0;
        }
        void Clear() { _sl.Clear(); _bubs.Clear(); _tears.Clear(); _t = 0; _ang = 0; _vel = 0; _danger = 0; _creak = 0; _naps = 0; _gustIn = 12; _gustT = -1; _gustF = 0; }

        Sl Make(string key, int w)
        {
            var bx = ParkRigBoxes.Of(key);
            double h = Size(w), rk = h / bx.h, wd = Math.Round(bx.w * rk);
            int piece = 0; while (_sl.Exists(q => q.Piece == piece)) piece++;
            var z = new Sl { Key = key, W = w, H = h, Wd = wd, State = "fall", Bd = R.Rand(0, 3.2), Piece = piece, Bx = bx, Rk = rk, Mv = "park_sleep" };
            z.Hd = ParkRigHeads.Of(key); z.CapW = z.Hd.w * rk * 1.12;
            z.Rig = new RigSlot { Key = key, Later = true }; z.Rig.Play("park_sleep"); z.Rig.SetExt(z.Sent);
            return z;
        }
        Vec2 OnPlank(double x, double y = BASEY)
        {
            double c = Math.Cos(_ang * Math.PI / 180), s = Math.Sin(_ang * Math.PI / 180);
            return new Vec2(PX + x * c - y * s, PY + x * s + y * c);
        }
        bool Taken(int slot) => _sl.Exists(z => z.Slot == slot && z.State != "gone" && z.State != "slide" && z.State != "leave");
        double Torque() { double t = 0; foreach (var z in _sl) if (z.State == "sleep" || z.State == "wake") t += z.W * z.Slot; return t; }
        double Target() => ParkRun.Clamp(Torque() * K + _gustF, -MAXA, MAXA);

        // ---- dropping in
        void Drop()
        {
            var free = new List<int>();
            for (int s = 1; s <= SLOTS; s++) { if (!Taken(-s)) free.Add(-s); if (!Taken(s)) free.Add(s); }
            if (free.Count == 0) return;
            int slot = R.Pick(free);
            double p3 = R.Level >= HeavyLevel ? R.At(0.12, 0.48) : 0, p2 = 0.36, r = R.Rng.NextDouble();
            int w = r < p3 ? 3 : r < p3 + p2 ? 2 : 1;
            var key = R.Pick(_pool);
            var z = Make(key, w);
            int lv = R.Level;
            if (lv >= LightLevel && R.Chance(0.22)) z.Trait = "light";
            else if (lv >= GrumpyLevel && R.Chance(0.18)) z.Trait = "grumpy";
            else if (lv >= WalkLevel && R.Chance(0.18)) z.Trait = "walk";
            z.Slot = slot; z.Fall = 0; z.FallDur = R.At(1.7, 1.0);
            _sl.Add(z);
            R.Sfx("swoosh", 1.3, 0.25);
        }
        void Land(Sl z, bool quiet = false)
        {
            z.State = "sleep"; z.X = z.Slot * GAP; z.Y = 0; z.Rot = 0;
            z.Nap = R.Rand(12, 20) * (R.Level >= LongLevel ? 1.5 : 1); z.RollIn = R.Rand(6, 12); z.Roll = -1;
            z.WalkIn = R.Rand(1.5, 2.5); if (z.WalkDir == 0) z.WalkDir = Math.Sign(z.Slot);
            if (quiet) return;
            z.LandAt = R.Clock;
            _vel += z.W * Math.Sign(z.Slot) * 9;
            var p = OnPlank(z.X, -10); R.Burst("dot", p.X, p.Y, 8, 70, 18, "#ffffff", 10);
            R.Sfx("st_cushion", 1.25 - z.W * 0.12, 0.6);
        }

        // ---- tapping: hop over to the same spot on the other side
        void Tap(Sl z)
        {
            if (z.State != "sleep") return;
            if (z.Trait == "light" && z.Hops >= 1)
            {
                // a light sleeper hopped a second time: wide awake and in tears, off it goes (a heart)
                var q = OnPlank(z.X, -z.H - 30); R.Float("Too much!", q.X, q.Y, "#8e1580", true);
                Leave(z, true); R.Hurt(); R.Sfx("st_ouch"); return;
            }
            int side = -Math.Sign(z.Slot), want = Math.Abs(z.Slot), to = 0;
            for (int d = 0; d < SLOTS && to == 0; d++)
                foreach (int s in new[] { want - d, want + d }) if (s >= 1 && s <= SLOTS && !Taken(side * s)) { to = side * s; break; }
            if (to == 0) { R.Sfx("sd_wrong", 1, 0.5); z.ShakeAt = R.Clock; var q = OnPlank(z.X, -z.H - 20); R.Float("No room!", q.X, q.Y, "#8e1580"); return; }
            z.Hops++;
            z.State = "hop"; z.From = z.X; z.ToSlot = to; z.Slot = to; z.Hop = 0; z.Roll = -1; z.Rot = 0; _hops++;
            R.Sfx("sd_hop", 1.3 - z.W * 0.12);
        }

        void Wake(Sl z) { z.State = "wake"; z.WakeT = 0; z.YawnAt = R.Clock; R.Sfx("sd_squeak", 0.8, 0.5); }
        void Leave(Sl z, bool sad)
        {
            var p = OnPlank(z.X, BASEY + z.Y);
            z.Sx = p.X; z.Sy = p.Y; z.State = sad ? "slide" : "leave"; z.Lt = 0; z.Dir = Math.Sign(z.Slot) == 0 ? 1 : Math.Sign(z.Slot);
            if (!sad)
            {
                R.AddRaw(z.W); _naps++;   // its weight in coins
                R.Float(z.W == 1 ? "+1 coin" : $"+{z.W} coins", p.X, p.Y - z.H - 30, "#c27a00");
                _bubs.Add(new Bub { Key = z.Key, Mood = "happy", X = p.X, Y = p.Y - z.H - 60, At = R.Clock });
                R.Burst("heart", p.X, p.Y - z.H / 2, 6, 80);
                R.Sfx("fs_heart"); R.Sfx("coin", 1, 0.5);
                R.Success();
            }
            else { z.Rot0 = _ang; z.Down = false; }
        }
        void SlideOff(int side)
        {
            foreach (var z in _sl) if ((z.State == "sleep" || z.State == "wake") && Math.Sign(z.Slot) == side) Leave(z, true);
            R.Hurt();
            R.Sfx("fs_tumble"); R.Sfx("st_ouch");
            R.Float("Whoops!", 640, 250, "#8e1580", true);
            _danger = 0;
        }

        // ---- the frame
        public void Step(double dt)
        {
            _t += dt;
            double target = Target();
            _vel += ((target - _ang) * 34 - _vel * 6.2) * dt;
            _ang = ParkRun.Clamp(_ang + _vel * dt, -MAXA - 3, MAXA + 3);
            bool danger = Math.Abs(_ang) > DANGER;
            if (danger)
            {
                _danger += dt; _creak -= dt;
                if (_creak <= 0) { R.Sfx("fs_rattle", 0.55, 0.35); _creak = 0.55; }
            }
            else { _danger = Math.Max(0, _danger - dt * 2); _creak = 0; }
            if (_danger > 1.4 && R.Hearts > 0) SlideOff(Math.Sign(_ang));
            _next -= dt;
            if (_next <= 0 && R.Hearts > 0) { Drop(); _next = R.At(4.2, 1.25) * R.Rand(0.85, 1.15); }
            bool rolls = R.Level >= RollLevel;
            // a windy night: a warning at the window, then a gust that pushes one side down
            if (R.Level >= WindLevel && R.Hearts > 0)
            {
                if (_gustT < 0) { _gustIn -= dt; if (_gustIn <= 0) { _gustT = 0; _gustDir = R.Chance(0.5) ? 1 : -1; R.Sfx("swoosh", 0.7, 0.5); R.Float("Windy!", 640 + _gustDir * 400, 200, "#45189a", true); } }
                else
                {
                    _gustT += dt;
                    double g = _gustT < GustWarn ? 0 : _gustT < GustWarn + 0.3 ? (_gustT - GustWarn) / 0.3 : _gustT < GustWarn + 1.6 ? 1 : 1 - (_gustT - GustWarn - 1.6) / 0.5;
                    _gustF = _gustDir * 12 * Math.Max(0, g);
                    if (_gustT >= GustWarn + 2.1) { _gustT = -1; _gustF = 0; _gustIn = R.Rand(9, 14); }
                }
            }
            foreach (var z in _sl)
            {
                switch (z.State)
                {
                    case "fall":
                        z.Fall += dt; if (z.Fall >= z.FallDur) Land(z);
                        break;
                    case "hop":
                        z.Hop += dt; { double u = Math.Min(1, z.Hop / 0.5); z.X = ParkRun.Lerp(z.From, z.ToSlot * GAP, u); z.Y = -Math.Sin(Math.PI * u) * (150 + z.W * 10); }
                        if (z.Hop >= 0.5) { z.State = "sleep"; z.Y = 0; z.LandAt = R.Clock; _vel += z.W * Math.Sign(z.Slot) * 7; R.Sfx("st_cushion", 1.2, 0.5); }
                        break;
                    case "sleep":
                        z.Nap -= dt;
                        if (z.Roll >= 0)
                        {
                            z.Roll += dt; double u = Math.Min(1, z.Roll / 0.7);
                            z.X = ParkRun.Lerp(z.RollFrom, z.Slot * GAP, u); z.Rot = z.Trait == "walk" ? 0 : Math.Sin(Math.PI * u) * 28 * Math.Sign(z.Slot);
                            if (z.Trait == "walk") z.Y = -Math.Sin(Math.PI * u) * 16;
                            if (u >= 1) { z.Roll = -1; z.Rot = 0; z.Y = 0; if (z.Trait == "walk") _vel += z.W * z.WalkDir * 3; }
                        }
                        else if (rolls && z.Trait != "walk")
                        {
                            z.RollIn -= dt;
                            int o = z.Slot + Math.Sign(z.Slot);
                            if (z.RollIn <= 0)
                            {
                                z.RollIn = R.Rand(7, 13) * R.At(1.25, 0.5);
                                if (Math.Abs(o) <= SLOTS && !Taken(o)) { z.RollFrom = z.X; z.Slot = o; z.Roll = 0; R.Sfx("st_bounce", 1.4, 0.35); var p = OnPlank(z.X, -z.H - 10); R.Float("roll…", p.X, p.Y, "#45189a"); }
                            }
                        }
                        if (z.Trait == "grumpy")
                        {
                            // grumpy: someone right next to it on the plank and it gets crosser; three seconds of it and off it stomps
                            bool near = false;
                            foreach (var o in _sl) if (o != z && (o.State == "sleep" || o.State == "wake") && Math.Sign(o.Slot) == Math.Sign(z.Slot) && Math.Abs(o.Slot - z.Slot) == 1) near = true;
                            if (near && z.Grr == 0) { z.GrrAt = R.Clock; R.Sfx("sd_wrong", 0.6, 0.35); }
                            z.Grr = near ? Math.Min(1, z.Grr + dt / 3) : Math.Max(0, z.Grr - dt / 1.2);
                            if (z.Grr >= 1) { var q = OnPlank(z.X, -z.H - 30); R.Float("Hmph!", q.X, q.Y, "#c0392b", true); Leave(z, true); R.Hurt(); R.Sfx("fs_tumble"); break; }
                        }
                        if (z.Trait == "walk" && z.Roll < 0)
                        {
                            // sleepwalking: a step along the plank every couple of seconds, turning back at the end or at someone
                            z.WalkIn -= dt;
                            if (z.WalkIn <= 0)
                            {
                                z.WalkIn = R.Rand(1.1, 1.6);
                                int o = z.Slot + z.WalkDir;
                                if (Math.Abs(o) > SLOTS || o == 0 || Math.Sign(o) != Math.Sign(z.Slot) || Taken(o)) { z.WalkDir = -z.WalkDir; o = z.Slot + z.WalkDir; }
                                if (Math.Abs(o) <= SLOTS && o != 0 && Math.Sign(o) == Math.Sign(z.Slot) && !Taken(o)) { z.RollFrom = z.X; z.Slot = o; z.Roll = 0; R.Sfx("sd_hop", 1.5, 0.25); }
                            }
                        }
                        if (z.Nap <= 0 && z.Roll < 0) Wake(z);
                        break;
                    case "wake":
                        z.WakeT += dt; if (z.WakeT > 0.9) Leave(z, false);
                        break;
                    case "leave":
                        z.Lt += dt; if (z.Lt >= 0.9) z.State = "gone";
                        break;
                    case "slide":
                        z.Lt += dt;
                        if (z.Lt > 0.45 && !z.Down)
                        {
                            var q = SlidePos(z);
                            if (q.y >= 712)
                            {
                                z.Down = true; R.Sfx("boxThump", 1, 0.6);
                                _bubs.Add(new Bub { Key = z.Key, Mood = "sad", X = q.x, Y = q.y - z.H - 70, At = R.Clock });
                                for (int i = 0; i < 6; i++) _tears.Add(new Tear { X = q.x + R.Rand(-20, 20), Y = q.y - z.H * 0.55, Tx = R.Rand(-40, 40), At = R.Clock + i * 0.14 });
                            }
                        }
                        if (z.Lt > 2.6) z.State = "gone";
                        break;
                }
            }
            _sl.RemoveAll(z => z.State == "gone");
            _bubs.RemoveAll(b => R.Clock - b.At > 1.7);
            _tears.RemoveAll(t => R.Clock - t.At > 0.8);
        }

        (double x, double y, double r) SlidePos(Sl z)
        {
            double ca = Math.Cos(z.Rot0 * Math.PI / 180), sa = Math.Sin(z.Rot0 * Math.PI / 180);
            if (z.Lt < 0.45) { double s = z.Lt * z.Lt * 1300; return (z.Sx + ca * s * z.Dir, z.Sy + Math.Abs(sa) * s, z.Rot0); }
            double s0 = 0.45 * 0.45 * 1300, fx0 = z.Sx + ca * s0 * z.Dir, fy0 = z.Sy + Math.Abs(sa) * s0, tt = z.Lt - 0.45;
            return (fx0 + z.Dir * tt * 260, Math.Min(712, fy0 + tt * tt * 1800), z.Rot0 + z.Dir * Math.Min(1, tt * 2.5) * 70);
        }

        // ---- touches: the sleeper under the finger (the front-most)
        public void Down(double x, double y)
        {
            Affine arm = Arm();
            for (int i = _sl.Count - 1; i >= 0; i--)
            {
                var z = _sl[i]; if (z.State != "sleep") continue;
                var p = (arm * Affine.Translate(z.X, BASEY + z.Y)).Inverse().Apply(new Vec2(x, y));
                if (p.X >= -z.Wd / 2 - 14 && p.X <= z.Wd / 2 + 14 && p.Y >= -z.H - 24 && p.Y <= 12) { Tap(z); return; }
            }
        }
        public void Move(double x, double y) { }
        public void Up(double x, double y) { }
        public void Key(string k)
        {
            // keys: left / right hop the sleeper nearest the low side's end over (a computer's way in)
            if (k != "left" && k != "right" && k != "space") return;
            int side = k == "left" ? -1 : k == "right" ? 1 : Math.Sign(_ang);
            Sl best = null;
            foreach (var z in _sl) if (z.State == "sleep" && Math.Sign(z.Slot) == side && (best == null || Math.Abs(z.Slot) * z.W > Math.Abs(best.Slot) * best.W)) best = z;
            if (best != null) Tap(best);
        }

        const double GustWarn = 1.3;
        // the gust: first a warning (wind curls at that end and a big arrow pressing it down), then streaks blowing
        // down across that half of the seesaw
        void DrawGust(ParkCanvas c, double t, Affine arm)
        {
            double warn = _gustT < GustWarn ? 1 : Math.Max(0, 1 - (_gustT - GustWarn) / 0.4);
            double blow = _gustT < GustWarn ? Math.Min(1, (_gustT - GustWarn + 0.3) / 0.3) : _gustT < GustWarn + 1.6 ? 1 : Math.Max(0, 1 - (_gustT - GustWarn - 1.6) / 0.5);
            double ex = _gustDir * 470;
            if (warn > 0.01)
            {
                double bob = 10 * Math.Abs(Math.Sin(t * 7)), pk = 0.9 + 0.15 * Math.Sin(t * 14);
                c.Svg("gwarn", "ssgarrow", 70, 86, () => "<path d=\"M22 4 H48 V44 H66 L35 82 L4 44 H22 Z\" fill=\"#45107a\" transform=\"translate(0 4)\"/><path d=\"M22 4 H48 V44 H66 L35 82 L4 44 H22 Z\" fill=\"#e8f4ff\" stroke=\"#45107a\" stroke-width=\"4\" stroke-linejoin=\"round\"/>",
                    arm * Affine.Translate(ex, -230 + bob) * Affine.ScaleBy(pk, pk) * Affine.Translate(-35, -43), warn, 4);
            }
            if (blow > 0.01)
                for (int i = 0; i < 6; i++)
                {
                    double u = ((t * 1.6 + i / 6.0) % 1), x = 640 + _gustDir * (120 + 70 * i) - _gustDir * 80 * u, y = 120 + 60 * (i % 3) + 300 * u;
                    double o = blow * Math.Sin(Math.PI * u);
                    c.Svg(ParkCanvas.N("gs", i), "ssgust", 180, 40, () => "<path d=\"M4 30 C40 10 80 36 120 18 C140 10 160 12 172 22\" fill=\"none\" stroke=\"#fff\" stroke-width=\"6\" stroke-linecap=\"round\" stroke-opacity=\".8\"/><path d=\"M30 38 C60 28 90 36 110 30\" fill=\"none\" stroke=\"#e0ecff\" stroke-width=\"4\" stroke-linecap=\"round\" stroke-opacity=\".6\"/>",
                        Affine.Translate(x, y) * Affine.Rotate(_gustDir * 35) * Affine.ScaleBy(-_gustDir, 1) * Affine.Translate(-90, -20), o, 4);
                }
        }
        Affine Arm() => Affine.Translate(PX, PY) * Affine.Rotate(_ang);

        // ---- drawing
        static string CapOf(string trait) => trait == "light" ? CapIn("#ffc93a", "#ffe58a") : trait == "grumpy" ? CapIn("#ff5c6c", "#ff9aa4") : trait == "walk" ? CapIn("#3ccf8e", "#9ff0c8") : Cap;
        static string CapIn(string a, string b) => Cap.Replace("#6f8cff", a).Replace("#9fb4ff", b);
        const string Cap = "<path d=\"M10 58 C20 22 46 4 72 8 C88 10 96 26 92 40 C86 30 76 24 66 28 C74 38 80 48 88 58 Z\" fill=\"#6f8cff\"/><path d=\"M10 58 C20 22 46 4 72 8\" fill=\"none\" stroke=\"#9fb4ff\" stroke-width=\"5\" stroke-linecap=\"round\"/><circle cx=\"40\" cy=\"30\" r=\"3\" fill=\"#fff6a8\"/><circle cx=\"60\" cy=\"20\" r=\"2.5\" fill=\"#fff6a8\"/><circle cx=\"56\" cy=\"42\" r=\"3\" fill=\"#fff6a8\"/><circle cx=\"93\" cy=\"44\" r=\"9\" fill=\"#fff\"/><rect x=\"4\" y=\"52\" width=\"88\" height=\"16\" rx=\"8\" fill=\"#fff\"/>";
        const string Cloud = "<path d=\"M14 34 C2 34 2 18 16 18 C16 6 34 4 40 12 C46 0 70 0 74 12 C84 4 102 8 100 20 C116 18 118 34 104 34 Z\" fill=\"#fff\" stroke=\"#c9b0ff\" stroke-width=\"3\"/>";
        const string TearSvg = "<path d=\"M7 1 C11 6 13 9 13 12 A6 6 0 0 1 1 12 C1 9 3 6 7 1 Z\" fill=\"#8fd0ff\" stroke=\"#fff\" stroke-width=\"2\"/>";

        public void Draw(ParkCanvas c)
        {
            double t = R.Clock;
            c.Img("room0", ParkRoster.Room("bed-base"), 1562, 720, ParkCanvas.At(-141, 0));
            c.Img("room1", ParkRoster.Room("bed-over-night"), 1562, 720, ParkCanvas.At(-141, 0));
            c.Svg("night", "ssnight", 1562, 720, () => "<defs><radialGradient id=\"n\" gradientUnits=\"userSpaceOnUse\" cx=\"781\" cy=\"504\" r=\"760\" gradientTransform=\"translate(781 504) scale(1 0.55) translate(-781 -504)\"><stop offset=\"0\" stop-color=\"#ffd696\" stop-opacity=\".2\"/><stop offset=\".7\" stop-color=\"#ffd696\" stop-opacity=\"0\"/></radialGradient></defs><rect width=\"1562\" height=\"720\" fill=\"#160c4a\" fill-opacity=\".3\"/><rect width=\"1562\" height=\"720\" fill=\"url(#n)\"/>", ParkCanvas.At(-141, 0), 1, 0);
            c.Svg("fsh", "ssfloor", 640, 40, () => ParkArt.Shadow(640, 40, "rgba(40,16,60,0.30)"), ParkCanvas.At(320, 688), 1, 0);
            c.Svg("stand", "ssstand", 200, 190, () => "<path d=\"M100 16 L188 184 Q192 192 182 192 L18 192 Q8 192 12 184 Z\" fill=\"#a5673a\" stroke=\"#5b3a29\" stroke-width=\"5\" stroke-linejoin=\"round\"/><path d=\"M100 36 L160 170 L40 170 Z\" fill=\"#c98a55\"/><circle cx=\"100\" cy=\"22\" r=\"16\" fill=\"#ffd23a\" stroke=\"#5b3a29\" stroke-width=\"5\"/><circle cx=\"100\" cy=\"22\" r=\"5\" fill=\"#9c4d06\"/>", ParkCanvas.At(540, 520), 1, 6);
            var arm = Arm();
            // the low side glows red when it's about to tip
            double g = ParkRun.Clamp(_danger / 1.4, 0, 1) * (0.6 + 0.4 * Math.Sin(t * 18));
            string glow = "<defs><radialGradient id=\"g\"><stop offset=\"0\" stop-color=\"#ff3c5a\" stop-opacity=\".75\"/><stop offset=\"1\" stop-color=\"#ff3c5a\" stop-opacity=\"0\"/></radialGradient></defs><ellipse cx=\"150\" cy=\"55\" rx=\"150\" ry=\"55\" fill=\"url(#g)\"/>";
            if (g > 0.01) c.Svg("glow", "ssglow", 300, 110, () => glow, arm * Affine.Translate(_ang < 0 ? -660 : 360, -60), g, 0);
            c.Svg("plank", "ssplank", 1112, 50, () =>
                "<defs><linearGradient id=\"b\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#c98a55\"/><stop offset=\".6\" stop-color=\"#a5673a\"/><stop offset=\"1\" stop-color=\"#7d4a28\"/></linearGradient><linearGradient id=\"p\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#f3e6ff\"/><stop offset=\".55\" stop-color=\"#c9b0ff\"/><stop offset=\"1\" stop-color=\"#9f7ef0\"/></linearGradient></defs>" +
                "<rect x=\"0\" y=\"31\" width=\"1112\" height=\"20\" rx=\"10\" fill=\"#5b3a29\"/><rect x=\"0\" y=\"28\" width=\"1112\" height=\"20\" rx=\"10\" fill=\"url(#b)\"/><rect x=\"10\" y=\"30\" width=\"1092\" height=\"2\" rx=\"1\" fill=\"#fff\" fill-opacity=\".35\"/>" +
                "<rect x=\"12.5\" y=\"1.5\" width=\"1087\" height=\"31\" rx=\"15.5\" fill=\"url(#p)\" stroke=\"#fff\" stroke-width=\"3\"/><rect x=\"14\" y=\"25\" width=\"1084\" height=\"4\" rx=\"2\" fill=\"#5028a0\" fill-opacity=\".18\"/><rect x=\"23\" y=\"6\" width=\"1066\" height=\"20\" rx=\"10\" fill=\"none\" stroke=\"#fff\" stroke-opacity=\".75\" stroke-width=\"2\" stroke-dasharray=\"8 6\"/><rect x=\"43\" y=\"4\" width=\"1026\" height=\"8\" rx=\"4\" fill=\"#fff\" fill-opacity=\".45\"/>",
                arm * Affine.Translate(-556, -26), 1, 4);
            // where the next ones land
            foreach (var z in _sl)
            {
                if (z.State != "fall") continue;
                double k = 1 + 0.12 * (0.5 + 0.5 * Math.Sin(t * Math.PI * 2));
                c.Svg(ParkCanvas.N("mk", z.Piece), "ssmark", 96, 26, () => "<ellipse cx=\"48\" cy=\"13\" rx=\"46.5\" ry=\"11.5\" fill=\"#fff\" fill-opacity=\".22\" stroke=\"#fff\" stroke-width=\"3\" stroke-dasharray=\"7 5\"/>", arm * ParkCanvas.Mid(z.Slot * GAP, -23, 96, 26, k), 1, 2);
                double ay = 4 * (0.5 + 0.5 * Math.Sin(t * Math.PI * 2));
                c.Svg(ParkCanvas.N("mka", z.Piece), "ssarrow", 24, 20, () => "<path d=\"M1 1 H23 L12 17 Z\" fill=\"#45107a\" transform=\"translate(0 2)\"/><path d=\"M1 1 H23 L12 17 Z\" fill=\"#fff\"/>", arm * Affine.Translate(z.Slot * GAP - 12, -82 + ay), 1, 3);
            }
            foreach (var z in _sl) DrawSleeper(c, z, t, arm);
            if (_gustT >= 0) DrawGust(c, t, arm);
            foreach (var b in _bubs)
            {
                double u = (t - b.At) / 1.7, k = u < 0.14 ? 1.15 * u / 0.14 : u < 0.22 ? 1.15 - 0.15 * (u - 0.14) / 0.08 : 1;
                double op = u > 0.85 ? 1 - (u - 0.85) / 0.15 : 1, dy = u > 0.22 ? -20 * (u - 0.22) / 0.78 : 0;
                c.Svg(ParkCanvas.N("bb", _bubs.IndexOf(b)), "ssbub", 92, 106, () => "<path d=\"M37 90 L46 106 L55 90 Z\" fill=\"#45189a\"/><circle cx=\"46\" cy=\"50\" r=\"44\" fill=\"#45189a\" fill-opacity=\".35\"/><circle cx=\"46\" cy=\"46\" r=\"44\" fill=\"#45189a\"/><circle cx=\"46\" cy=\"46\" r=\"40\" fill=\"#fff\"/>", ParkCanvas.Mid(b.X, b.Y + dy + 7, 92, 106, k), op, 4);
                double hw = ParkRoster.HW(b.Key), fw = 72 / Math.Max(1, hw), fh = fw * hw; if (fh > 74) { fw *= 74 / fh; fh = 74; }
                c.Img(ParkCanvas.N("bf", _bubs.IndexOf(b)), ParkRoster.Body(b.Key, b.Mood), fw, fh, ParkCanvas.Mid(b.X, b.Y + dy, fw, fh, k), op);
            }
            for (int i = 0; i < _tears.Count; i++)
            {
                var tr = _tears[i]; double u = (t - tr.At) / 0.8; if (u < 0) continue;
                double e = u * u;
                c.Svg(ParkCanvas.N("tr", i), "sstear", 14, 18, () => TearSvg, ParkCanvas.At(tr.X + tr.Tx * e - 7, tr.Y + 70 * e), 1 - u, 2);
            }
            // the level: a ball in a tube, green in the middle
            double ball = 146 + ParkRun.Clamp(_ang / MAXA, -1, 1) * 146;
            bool warn = Math.Abs(_ang) > DANGER;
            int wph = warn ? ((int)(t / 0.35) % 2) : 0;
            c.Svg("lvl", ParkCanvas.K("sslevel", ((warn ? wph + 1 : 0))), 340, 54, () =>
                $"<defs><linearGradient id=\"t\" x1=\"0\" x2=\"1\"><stop offset=\"0\" stop-color=\"#ff6b8a\"/><stop offset=\".18\" stop-color=\"#ffb36b\"/><stop offset=\".36\" stop-color=\"#9df0c4\"/><stop offset=\".5\" stop-color=\"#6be3a6\"/><stop offset=\".64\" stop-color=\"#9df0c4\"/><stop offset=\".82\" stop-color=\"#ffb36b\"/><stop offset=\"1\" stop-color=\"#ff6b8a\"/></linearGradient></defs>" +
                (wph == 1 ? "<rect x=\"-8\" y=\"-8\" width=\"356\" height=\"70\" rx=\"35\" fill=\"#ff5c8a\" fill-opacity=\".35\"/>" : "") +
                $"<rect x=\"1.5\" y=\"1.5\" width=\"337\" height=\"51\" rx=\"25.5\" fill=\"rgba(91,58,41,0.82)\" stroke=\"{(wph == 1 ? "#ff5c8a" : "rgba(255,255,255,0.92)")}\" stroke-width=\"3\"/>" +
                "<rect x=\"13\" y=\"10\" width=\"314\" height=\"34\" rx=\"17\" fill=\"url(#t)\"/><rect x=\"13\" y=\"10\" width=\"314\" height=\"5\" rx=\"2.5\" fill=\"#000\" fill-opacity=\".18\"/>" +
                "<rect x=\"130\" y=\"14\" width=\"3\" height=\"26\" rx=\"1.5\" fill=\"#fff\" fill-opacity=\".8\"/><rect x=\"207\" y=\"14\" width=\"3\" height=\"26\" rx=\"1.5\" fill=\"#fff\" fill-opacity=\".8\"/>", ParkCanvas.At(470, 18), 1, 10);
            c.Svg("ball", "ssball", 28, 28, () => "<defs><radialGradient id=\"b\" cx=\".35\" cy=\".3\" r=\".75\"><stop offset=\"0\" stop-color=\"#fff\"/><stop offset=\".45\" stop-color=\"#e8f4ff\"/><stop offset=\"1\" stop-color=\"#a8c8ff\"/></radialGradient></defs><circle cx=\"14\" cy=\"16\" r=\"13\" fill=\"#000\" fill-opacity=\".25\"/><circle cx=\"14\" cy=\"14\" r=\"13\" fill=\"url(#b)\" stroke=\"#fff\" stroke-width=\"2\"/>", ParkCanvas.At(470 + 13 + ball * (314 - 28) / 292, 21), 1, 3);
        }

        void DrawSleeper(ParkCanvas c, Sl z, double t, Affine arm)
        {
            string id = ParkCanvas.N("z", z.Piece);
            Affine m; double op = 1;
            if (z.State == "fall")
            {
                double u = Math.Min(1, z.Fall / z.FallDur), e = 1 - Math.Pow(1 - u, 2.2);
                var p = OnPlank(z.Slot * GAP);
                double y = ParkRun.Lerp(-120, p.Y, e), x = p.X + Math.Sin(z.Fall * 5) * 26 * (1 - u);
                m = Affine.Translate(x, y) * Affine.Rotate(Math.Sin(z.Fall * 4) * 10 * (1 - u) + _ang * u);
            }
            else if (z.State == "leave")
            {
                double u = Math.Min(1, z.Lt / 0.9);
                double x = z.Sx + z.Dir * u * 520, y = ParkRun.Lerp(z.Sy, 705, u) - Math.Sin(Math.PI * Math.Min(1, u * 1.4)) * 140;
                m = Affine.Translate(x, y); op = 1 - Math.Max(0, u - 0.7) / 0.3;
            }
            else if (z.State == "slide")
            {
                var q = SlidePos(z); m = Affine.Translate(q.x, q.y) * Affine.Rotate(q.r);
                if (z.Lt > 2.2) op = Math.Max(0, 1 - (z.Lt - 2.2) / 0.4);
            }
            else m = arm * Affine.Translate(z.X, BASEY + z.Y) * Affine.Rotate(z.Rot);
            // breathing, the landing squash, the yawn, the "no room" shake
            double sx = 1, sy = 1, rot = 0, dx = 0;
            if (z.State == "sleep" || z.State == "hop") { double b = 0.5 - 0.5 * Math.Cos((t + z.Bd) * Math.PI * 2 / 3.2); sx = 1 + 0.045 * b; sy = 1 - 0.045 * b; }
            // the landing: flattened, then jelly-wobbling back; stretched while falling, hopping and leaving
            double j = ParkArt.Jelly(t - z.LandAt, 0.26, 15, 5);
            if (z.State == "fall") j -= 0.14 * Math.Min(1, z.Fall / z.FallDur);
            else if (z.State == "hop") j += ParkArt.Hop(0.2 + 0.6 * Math.Min(1, z.Hop / 0.5), 0).sq;
            else if (z.State == "leave") { double u = z.Lt / 0.9; j += u < 0.12 ? 0.14 * Math.Sin(u / 0.12 * Math.PI) : -0.12 * Math.Max(0, 1 - (u - 0.12) / 0.5); }
            sx *= 1 + j; sy *= 1 - j;
            double yu = (t - z.YawnAt) / 0.9;
            if (yu >= 0 && yu < 1) { double v = Math.Sin(Math.PI * yu); sx = 1 - 0.08 * v; sy = 1 + 0.15 * v; rot = 4 * Math.Sin(yu * Math.PI * 2) * -1; }
            double su = (t - z.ShakeAt) / 0.4; if (su >= 0 && su < 1) dx = Math.Sin(su * 40) * 8 * (1 - su);
            var body = m * Affine.Translate(dx, 0) * Affine.Rotate(rot) * Affine.ScaleBy(sx, sy);
            if (z.State == "fall") c.Svg(ParkCanvas.N(id, "cl"), "sscloud", 120, 40, () => Cloud, body * Affine.Translate(-z.Wd * 0.62, 14 - 40) * Affine.ScaleBy(z.Wd * 1.24 / 120, 1), op, 3);
            Pose(z, t);
            c.Rig(id, z.Rig, 100 * z.Rk * 1.15, body * Affine.ScaleBy(z.Rk, z.Rk) * Affine.Translate(-(z.Bx.x + z.Bx.w / 2), -(z.Bx.y + z.Bx.h)), op);
            if (z.State != "slide")
            {
                // its nightcap: sized to its own head and sitting straight on it, the brim over the top of the head
                // (ParkRigHeads: the rig's head asleep; the user, 2026-12-13); it pops off as the sleeper leaves
                double cu = z.State == "leave" ? Math.Min(1, z.Lt / 0.35) : 0, cop = op * (1 - cu);
                if (z.Grr > 0.01 && z.State == "sleep")
                {
                    // grumpy: a storm cloud gathers over its head, shaking harder and harder
                    double gk = Math.Min(1, z.Grr * 3), sh = Math.Sin(t * 40) * 4 * z.Grr, fl = (int)(t * 6) % 3 == 0 && z.Grr > 0.5 ? 1 : 0;
                    c.Svg(ParkCanvas.N(id, "grr"), ParkCanvas.K("ssgrr", (int)fl), 80, 64, () => "<path d=\"M14 40 C2 40 2 22 16 22 C16 8 36 4 42 14 C48 2 72 4 72 18 C82 18 84 40 70 40 Z\" fill=\"#4a4a6a\" stroke=\"#2a2a40\" stroke-width=\"3\"/>" + (fl > 0 ? "<path d=\"M42 38 L34 52 L42 52 L36 64 L52 46 L44 46 L50 38 Z\" fill=\"#ffd23a\" stroke=\"#c27a00\" stroke-width=\"2\"/>" : ""),
                        body * CapAt(z) * Affine.Translate(sh, -z.CapW * 0.95 - 40 * z.Grr) * Affine.ScaleBy(0.7 + 0.5 * z.Grr, 0.7 + 0.5 * z.Grr) * Affine.Translate(-40, -32), gk, 4);
                }
                if (cop > 0.01) c.Svg(ParkCanvas.N(id, "cap"), "sscap" + z.Trait, 100, 70, () => CapOf(z.Trait), body * CapAt(z) * Affine.Translate(0, -70 * cu) * Affine.ScaleBy(z.CapW / 88, z.CapW / 88) * Affine.Translate(-48, -60), cop, 3);
            }
            if (z.State != "leave" && z.State != "slide")
            {
                int w = z.W;
                c.Ui(ParkCanvas.N(id, "bd"), ParkCanvas.K("ssbd", w), 34, 36, s =>
                {
                    s.Raw($"<circle cx=\"17\" cy=\"19\" r=\"15.5\" fill=\"#000\" fill-opacity=\".25\"/><circle cx=\"17\" cy=\"17\" r=\"15.5\" fill=\"{(w == 1 ? "#3ddc97" : w == 2 ? "#ffb000" : "#ff5c8a")}\" stroke=\"#fff\" stroke-width=\"3\"/>");
                    var tt = ParkArt.Text(19, "#ffffff"); tt.Shadows = new[] { new Shadow("rgba(0,0,0,0.35)", 0, 1.5f, 0) };
                    s.Text(w.ToString(), 0, 6, tt, 34, 0.5f);
                    return s;
                }, body * Affine.Translate(z.Wd / 2 + 4 - 34, -2 - 34), op, 4);
            }
            if (z.State == "sleep" || z.State == "hop")
            {
                // z z Z float up from the cap's side
                for (int i = 0; i < 3; i++)
                {
                    double u = ((t + z.Bd - i * 0.9) / 2.7) % 1; if (u < 0) u += 1;
                    double zo = u < 0.15 ? u / 0.15 : u < 0.8 ? 1 - 0.1 * (u - 0.15) / 0.65 : 0.9 * (1 - (u - 0.8) / 0.2);
                    int size = 26 + i * 6; string ch = i == 2 ? "Z" : "z";
                    c.Ui(ParkCanvas.N(ParkCanvas.N(id, "zz"), i), ParkCanvas.K("sszz", size, ch), 30, 40, s =>
                    {
                        var tt = ParkArt.Text(size, "#dfe6ff"); float a = 2.5f;
                        tt.Shadows = new[] { new Shadow("#3b2a8a", -a, 0, 0), new Shadow("#3b2a8a", a, 0, 0), new Shadow("#3b2a8a", 0, -a, 0), new Shadow("#3b2a8a", 0, a, 0), new Shadow("#3b2a8a", -a * .7f, -a * .7f, 0), new Shadow("#3b2a8a", a * .7f, a * .7f, 0), new Shadow("#3b2a8a", -a * .7f, a * .7f, 0), new Shadow("#3b2a8a", a * .7f, -a * .7f, 0) };
                        s.Text(ch, 0, 0, tt, 30, 0);
                        return s;
                    }, m * Affine.Translate(-z.Wd / 2 + z.Wd * 0.62 + 40 * u, -z.H - z.H * 0.02 - 70 * u - size) * Affine.Rotate(-10 + 22 * u), zo, 6);
                }
            }
        }

        // ---- its live creature: its face and arms (the rig's ext channels) and its move, for what it's doing
        // where its cap goes, in its body's units (feet at 0, 0): the top of its head, tipped as its head is, the brim a
        // fifth of the cap's width down over it
        Affine CapAt(Sl z) => Affine.Translate((z.Hd.x - (z.Bx.x + z.Bx.w / 2)) * z.Rk, (z.Hd.y - (z.Bx.y + z.Bx.h)) * z.Rk) * Affine.Rotate(z.Hd.a) * Affine.Translate(0, z.CapW * 0.2);

        void Pose(Sl z, double t)
        {
            var E = z.E;
            _keys.Clear(); _keys.AddRange(E.Keys); for (int i = 0; i < _keys.Count; i++) E[_keys[i]] = 0;
            string mv = "park_sleep";
            switch (z.State)
            {
                case "fall":
                    // drifting down on its cloud, still asleep, the paws floating up a little
                    Add(E, "armL", 26 + 10 * Math.Sin(z.Fall * 3)); Add(E, "armR", 26 - 10 * Math.Sin(z.Fall * 3));
                    break;
                case "sleep":
                {
                    // asleep; uneasy when its side is about to go (a frown, a twitch), tipped by the plank and a roll
                    bool low = Math.Abs(_ang) > DANGER && Math.Sign(_ang) == Math.Sign(z.Slot);
                    double un = low ? Math.Min(1, _danger / 0.6) : 0;
                    if (un > 0) { Add(E, "frown", 0.6 * un); Add(E, "smile", -0.6 * un); Add(E, "tilt", 2.5 * Math.Sin(t * 22) * un); Add(E, "armL", 30 * un); Add(E, "armR", 30 * un); }
                    if (z.Trait == "grumpy" && z.Grr > 0) { Add(E, "frown", z.Grr); Add(E, "smile", -0.8 * z.Grr); Add(E, "tilt", 2 * Math.Sin(t * 30) * z.Grr); }
                    if (z.Trait == "light" && z.Hops >= 1) { Add(E, "close", -0.35); Add(E, "frown", 0.35); Add(E, "smile", -0.3); }
                    if (z.Trait == "walk")
                    {
                        // sleepwalking: eyes shut, paws held out in front, turned the way it goes, a step bob
                        Add(E, "armL", 85); Add(E, "armR", 85); Add(E, "spin", z.WalkDir * 38); Add(E, "pitch", 0.3);
                        if (z.Roll >= 0) { double u = Math.Min(1, z.Roll / 0.7); Add(E, "footL", 2 * Math.Max(0, Math.Sin(Math.PI * 2 * u))); Add(E, "footR", 2 * Math.Max(0, -Math.Sin(Math.PI * 2 * u))); }
                    }
                    else if (z.Roll >= 0) { double u = Math.Min(1, z.Roll / 0.7); Add(E, "htilt", 10 * Math.Sign(z.Slot) * Math.Sin(Math.PI * u)); Add(E, "close", -0.3 * Math.Sin(Math.PI * u)); }
                    break;
                }
                case "hop":
                {
                    // half woken, paws flung up as it flies over, back asleep as it lands
                    double u = Math.Min(1, z.Hop / 0.5), k = Math.Sin(Math.PI * u);
                    Add(E, "close", -0.55 * k); Add(E, "open", 0.35 * k); Add(E, "smile", -0.3 * k);
                    Add(E, "armL", 120 * k); Add(E, "armR", 120 * k);
                    break;
                }
                case "wake":
                {
                    // a big yawn and a stretch, paws right up, then eyes open
                    double u = Math.Min(1, z.WakeT / 0.9), y = Math.Sin(Math.PI * Math.Min(1, u / 0.8));
                    Add(E, "close", -Math.Min(1, u * 1.6) + 0.4 * y); Add(E, "open", 0.9 * y); Add(E, "mw", -0.3 * y);
                    Add(E, "armL", 150 * y); Add(E, "armR", 150 * y); Add(E, "pitch", 0.35 * Math.Min(1, u * 2));
                    Add(E, "htilt", -6 * Math.Min(1, u * 2));
                    break;
                }
                case "leave":
                    mv = "happy"; Add(E, "hap", 1); Add(E, "smile", 1);
                    break;
                case "slide":
                    if (z.Lt < 0.6) { Add(E, "wide", 1); Add(E, "open", 0.6); Add(E, "armL", 150); Add(E, "armR", 150); }
                    else { mv = "sob"; Add(E, "frown", 0.6); Add(E, "teary", 1); }
                    break;
            }
            if (mv != z.Mv) { z.Mv = mv; z.Rig.Play(mv); }
            // to the rig only what changed (rounded)
            bool ch = false;
            foreach (var kv in E)
            {
                double v = Math.Round(kv.Value * 100) / 100;
                if (!z.Sent.TryGetValue(kv.Key, out var o) || Math.Abs(v - o) > 0.0049) { ch = true; break; }
            }
            if (ch) { _keys.Clear(); _keys.AddRange(E.Keys); foreach (var k in _keys) z.Sent[k] = Math.Round(E[k] * 100) / 100; z.Rig.SetExt(z.Sent); }
        }
        readonly List<string> _keys = new List<string>();
        static void Add(Dictionary<string, double> e, string k, double v) => e[k] = (e.TryGetValue(k, out var o) ? o : 0) + v;

        /// <summary>(tests) A player's move: the low side's heaviest far sleeper hops over.</summary>
        public void BotStep() { if (Math.Abs(Target()) > 3) Key(Target() > 0 ? "right" : "left"); }
    }
}
