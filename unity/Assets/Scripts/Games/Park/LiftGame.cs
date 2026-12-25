// Squish Elevator (prototypes/park-ideas/lift.html, GAMES.md 4): you run the lift in the squishies' five-floor building
// (living room, kitchen, bathroom, bedroom, dance club). Squishies turn up on the floors with a bubble: the floor they
// want, ringed by their patience. Tap a floor (its plaque, or keys 1-5) to send the lift; with the doors open, riders for
// this floor hop out and a tap hops a waiting one in. The lift holds 6 (they weigh 1-3). Patience gone: it stomps off
// grumpy, a heart. Coins, no points (the user, 2026-12-13; the counter is the coins): a delivery pays 2, 4 for a quick
// trip (Speedy!); deliveries < 3.2 s apart are the combo, with coins of its own (ParkCombo).
// Levels: every 6 deliveries. Twists: level 3 heavy squishies (weight 3), level 5 in a hurry (some come with half the
// patience, a lightning bolt on their bubble). The building (sky, floors, shaft) is one picture made ahead
// (Park/games/lift-bg, tools/unity/park-games); the lift, its cables, the plaques and the squishies move on it.
// The squishies are the Crib's live creatures (2026-12-13): walking in and off on the Crib's gaits, turned the way they
// go; waiting, a little turned to the lift and crosser as their patience runs down (a frown, a tapping foot, teary at
// the end); paws up as they hop in; "whee" as the lift moves and startled when it stops; happy hopping out; stomping off
// in tears when their patience is gone. At most MaxPax about at once (they're rigs now). Plain C#.
using System;
using System.Collections.Generic;
using SquishSquad.Games.Yard;
using SquishSquad.House;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Games.Park
{
    public sealed class LiftGame : IParkGame, IParkZoomed, IParkCounted, IParkCounter, IParkLevelNews
    {
        const int FL = 5, CAP = 6, MaxPax = 16;
        const double FH = 123, BOT = 715, CAR_X = 552, CAR_W = 176, CAR_H = 108;
        static readonly double[] SIZE = { 0, 54, 66, 80 };
        static readonly double[] SL = { 492, 426, 360, 294 }, SR = { 788, 854, 920, 986 };
        const double EDGE_L = 130, EDGE_R = 1180;
        public static readonly string[] COLORS = { "#ff5cc6", "#ff9c0a", "#3aa0ff", "#8f3cf2", "#16a86a" };
        public static readonly string[] NAMES = { "Living Room", "Kitchen", "Bathroom", "Bedroom", "Dance Club" };
        public const int HeavyLevel = 3, HurryLevel = 5;
        // the harder levels (the user, 2026-12-13, picked 2 of the 5 ideas shown as videos): pairs who ride together, a
        // floor closed for cleaning
        public const int PairLevel = 6, ClosedLevel = 7;
        static double FeetY(double i) => BOT - 14 - FH * i;
        static double CarTop(double f) => FeetY(f) - CAR_H + 4;

        // 10% closer in (the user, 2026-12-13: the rooms looked long and the lift and squishies small), about a point
        // that keeps the floor plaques on the left and the ground floor in the frame
        public Affine View { get; } = Affine.Translate(126, 715) * Affine.ScaleBy(1.1, 1.1) * Affine.Translate(-126, -715);
        public string Id => "lift";
        public string Title => "Squish Elevator";
        public IList<string> How { get; } = new[]
        {
            "Tap a floor's number to send the lift there.",
            "Doors open: tap squishies to hop them in. The lift holds 6 (big ones weigh more).",
            "Drop each one at the floor in its bubble: 2 coins, 4 for a speedy ride, and close together they win extra coins. Patience gone: they stomp off, a heart.",
        };
        public string CountUnit => "coins";
        int _speedy;
        public string CardCount => _delivered == 1 ? "1 ride" : _delivered + " rides";
        public List<(string, int)> CardLines() => YardUi.Lines((_delivered - _speedy, "ride", "rides", 2), (_speedy, "speedy ride", "speedy rides", 4));
        public long Counter => _delivered;
        public string CounterIcon => "helped";
        public int CoinsFor(long count) => (int)Math.Min(int.MaxValue, count);
        public int MaxLevel => 0;
        public int PerLevel => 6;

        // what a level up changes, in words (no numbers: the user, 2026-12-20; the twists have their own cards)
        public IList<string> LevelNews(int level)
        {
            var o = new List<string>();
            o.Add("Squishies come more often and lose patience faster.");
            return o;
        }
        public string Unit => "deliveries";
        public IList<ParkTwist> Twists { get; } = new[]
        {
            new ParkTwist(HeavyLevel, "Heavy squishies", "Big ones weigh 3 now: the lift fills up fast!"),
            new ParkTwist(HurryLevel, "In a hurry!", "Squishies with a lightning bolt have only half the patience. Take them first!"),
            new ParkTwist(PairLevel, "Best friends", "Friends holding hands ride together: tap one and both hop in, if there's room for two."),
            new ParkTwist(ClosedLevel, "Closed for cleaning", "Now and then a floor closes for a few seconds: the lift can't stop there."),
        };
        public string OverTitle => "Lift closed!";
        public string Inside => "#8fd3ff";
        public string Hint => _delivered == 0 && _boarded == 0 ? "Tap a floor's number to send the lift. Then tap squishies to hop them in!" : null;
        public string Stats => $"{_delivered} delivered · best combo x{Math.Max(1, R?.Combo?.Best ?? 1)}";
        static readonly string[] ALL = { "mochi", "boba", "mittens", "teddy", "dunkie", "berri", "pip", "bao", "puddi", "mallow", "floof", "kiwi", "peachy", "sealy", "bunbun", "poppy", "bubbly", "hana", "leo", "duchess", "cakey", "choco", "gumdrop", "drako", "lemmy", "nimbo", "biscuit", "octo",
            "avo", "frybo", "mamapaws", "melo", "pina", "pitaya", "quill", "scoop", "tutti", "waffles" };
        public static string[] POOL => ParkRoster.Out(ALL);   // (config/roster: only the ones that are out)
        public IEnumerable<string> Pictures
        {
            get { yield return "Park/games/lift-bg"; foreach (var k in POOL) { yield return ParkRoster.Body(k); yield return ParkRoster.Body(k, "happy"); yield return ParkRoster.Body(k, "sad"); } }
        }

        sealed class Pax
        {
            public string Key, Mode = "walk"; public int W, Floor, Dest, Slot, Piece; public bool Left, Flip, Local, Hurry; public Pax Pal;
            public double H, X, Y, Pat = 1, Pd, Age, Rx, ShakeAt = -9, LandAt = -9, Ph;
            // its tween: a hop or a walk
            public bool Tw; public double X0, Y0, X1, Y1, Dur, Tt, Arc; public Action Then;
            // its live creature: the rig, its body box and scale, the channels made this frame and the ones last sent,
            // the gait's state, which way it's turned (degrees, + to its right), how much it's walking, its move
            public RigSlot Rig; public (double x, double y, double w, double h) Bx; public double Rk, Spin, Wk, MovedAt = -9; public string Mv = "idle";
            public readonly Dictionary<string, double> E = new Dictionary<string, double>(), Sent = new Dictionary<string, double>();
            public readonly HouseWalk.State Gs = new HouseWalk.State();
        }
        sealed class Later { public double At; public Action Do; }

        ParkRun R;
        readonly List<Pax> _pax = new List<Pax>(), _riders = new List<Pax>();
        readonly List<Later> _later = new List<Later>();
        double _t, _f, _from, _to, _mt, _md, _door = 1, _next, _busy, _lastDel = -9, _bounceAt = -9;
        // the closed floor (-1: none) till when, and the next closing; _hold: nothing turns up by itself (tests)
        int _closed = -1; double _closedTill, _closedAt = -9, _closeIn = 14; bool _hold;
        string _state = "open";
        int _queued = -1, _delivered, _boarded;

        public void Demo(ParkRun run)
        {
            R = run; Reset();
            Spawn(0, 2, 2, true, true); Spawn(3, 0, 1, false, true); Spawn(2, 4, 3, true, true);
        }
        public void Begin(ParkRun run)
        {
            R = run; Reset();
            Spawn(0, 2, 2, true); Spawn(3, 0, 1, false);
        }
        void Reset()
        {
            _pax.Clear(); _riders.Clear(); _later.Clear();
            _t = 0; _f = 0; _from = 0; _to = 0; _state = "open"; _door = 1; _next = 1.2; _busy = 0; _queued = -1;
            _delivered = 0; _speedy = 0; R.Combo = new ParkCombo(); _boarded = 0; _lastDel = -9;
            _closed = -1; _closeIn = 14; _hold = false;
        }

        // ---- passengers
        Pax Spawn(int floor = -1, int dest = -1, int w = 0, bool? left = null, bool settled = false, string kind = null)
        {
            int alive = 0; foreach (var q in _pax) if (q.Mode != "gone") alive++;
            if (alive >= MaxPax) return null;
            if (floor < 0)
            {
                var free = new List<int>();
                for (int i = 0; i < FL; i++) if (_pax.FindAll(p => p.Floor == i && p.Mode != "gone" && p.Mode != "ride").Count < 8) free.Add(i);
                if (free.Count == 0) return null;
                floor = R.Pick(free);
            }
            if (dest < 0) do dest = R.RandI(0, FL - 1); while (dest == floor);
            if (w == 0) w = R.Pick(R.Level >= HeavyLevel ? new[] { 1, 1, 2, 2, 2, 3 } : new[] { 1, 1, 2, 2, 2 });
            int sl = FreeSlot(floor, true), sr = FreeSlot(floor, false);
            if (sl < 0 && sr < 0) return null;
            bool L = left ?? (sl >= 0 && sr >= 0 ? R.Chance(0.5) : sl >= 0);
            if (L && sl < 0) L = false; if (!L && sr < 0) L = true;
            var keys = new List<string>(); foreach (var k in _only ?? POOL) if (!_pax.Exists(p => p.Key == k && p.Mode != "gone")) keys.Add(k);
            if (keys.Count == 0) return null;
            int piece = 0; while (_pax.Exists(q => q.Piece == piece)) piece++;
            // the kind it is: one of a pair (from PairLevel), or in a hurry (from HurryLevel)
            if (kind == null && !settled)
            {
                if (R.Level >= PairLevel && R.Chance(0.15) && alive + 2 <= MaxPax) kind = "pair";
            }
            bool hurry = kind != "pair" && kind != "mate" && R.Level >= HurryLevel && !settled && R.Chance(0.3);
            var np = new Pax { Key = R.Pick(keys), W = w, H = SIZE[w], Floor = floor, Dest = dest, Left = L, Slot = L ? sl : sr, Piece = piece, Hurry = hurry, Ph = R.Rand(0, 3) };
            np.Pd = R.At(28, 11) * (hurry ? 0.55 : 1);
            np.Bx = ParkRigBoxes.Of(np.Key); np.Rk = np.H / np.Bx.h;
            np.Rig = new RigSlot { Key = np.Key, Later = true }; np.Rig.SetExt(np.Sent);
            np.X = L ? EDGE_L : EDGE_R; np.Y = FeetY(floor); np.Flip = !L; np.Spin = L ? 60 : -60;
            _pax.Add(np);
            double tx = L ? SL[np.Slot] : SR[np.Slot];
            if (settled) { np.X = tx; np.Mode = "wait"; np.Flip = false; }
            else { Tween(np, tx, np.Y, 0.9 + Math.Abs(tx - np.X) / 500, 0, () => { np.Mode = "wait"; np.Flip = false; }); R.Sfx("fs_pop", 1.3, 0.25); }
            // a pair: a friend comes with it, the same way, holding its hand, for the same floor and as patient
            if (kind == "pair")
            {
                var mate = Spawn(floor, dest, 1, L, settled, "mate");
                if (mate != null) { mate.Pal = np; np.Pal = mate; mate.Pd = np.Pd; if (!settled) { mate.X = np.X + (L ? -50 : 50); mate.Tw = false; Tween(mate, L ? SL[mate.Slot] : SR[mate.Slot], mate.Y, np.Dur + 0.15, 0, () => { mate.Mode = "wait"; }); } }
            }
            return np;
        }
        int FreeSlot(int floor, bool left)
        {
            for (int k = 0; k < 4; k++) if (!_pax.Exists(p => p.Floor == floor && p.Left == left && p.Slot == k && p.Mode != "gone" && p.Mode != "ride" && p.Mode != "out" && p.Mode != "grump")) return k;
            return -1;
        }
        static void Tween(Pax p, double x, double y, double dur, double arc, Action then)
        {
            p.Tw = true; p.X0 = p.X; p.Y0 = p.Y; p.X1 = x; p.Y1 = y; p.Dur = dur; p.Tt = 0; p.Arc = arc; p.Then = then;
        }
        void After(double s, Action a) => _later.Add(new Later { At = _t + s, Do = a });

        // ---- the lift
        void Send(int f)
        {
            if (f < 0 || f >= FL) return;
            if (f == _closed) { R.Sfx("sd_wrong", 1, 0.5); R.Float("Closed!", 150, FeetY(f) - 70, "#d9364a"); if (_queued == f) _queued = -1; return; }
            if (_state == "moving" && (int)_to == f) return;
            if (_state == "open" && Math.Abs(_f - f) < 0.05) return;
            if (_state == "opening" || _state == "closing" || _state == "moving" || _busy > 0) { _queued = f; return; }
            _queued = -1; _to = f;
            if (_state == "open") { _state = "closing"; R.Sfx("fs_doorClose", 1, 0.4); }
        }
        int Load() { int s = 0; foreach (var p in _riders) s += p.W; return s; }
        void Layout()
        {
            int n = _riders.Count; double sp = n > 1 ? Math.Min(34, 130.0 / (n - 1)) : 0;
            for (int i = 0; i < n; i++)
            {
                var p = _riders[i]; p.Rx = CAR_X + CAR_W / 2 + (i - (n - 1) / 2.0) * sp;
                if (!p.Tw) p.X = p.Rx - CAR_X;
            }
        }
        void Board(Pax p)
        {
            // a pair hops in together, or not at all
            var mate = p.Pal != null && p.Pal.Mode == "wait" && p.Pal.Floor == p.Floor ? p.Pal : null;
            if (Load() + p.W + (mate?.W ?? 0) > CAP)
            {
                R.Sfx("st_bounce"); R.Sfx("sd_wrong", 1, 0.4);
                _bounceAt = R.Clock; p.ShakeAt = R.Clock; if (mate != null) mate.ShakeAt = R.Clock;
                R.Float(mate != null ? "Room for 2!" : "Too heavy!", p.X, p.Y - p.H - 40, "#d9364a");
                return;
            }
            BoardOne(p);
            if (mate != null) BoardOne(mate);
        }
        void BoardOne(Pax p)
        {
            // into the car's own units first, then the riders' places: Layout puts a rider that isn't hopping straight on
            // its place, so done the other way round the new one started its hop from far off to the left (the user,
            // 2026-12-13)
            double cy = CarTop(_f);
            p.X -= CAR_X; p.Y -= cy; p.Local = true; p.Flip = false; p.Tw = true;
            p.Mode = "ride"; _riders.Add(p); _boarded++;
            Layout();
            Tween(p, p.Rx - CAR_X, CAR_H - 10, 0.38, 50, null);
            R.Sfx("sd_hop", 1 + (3 - p.W) * 0.12);
            _busy = 0.25;
        }
        void Arrive()
        {
            int f = (int)Math.Round(_to);
            R.Sfx("boxBell", 1, 0.5); _bounceAt = R.Clock;   // the car settles on its cables
            _state = "opening"; R.Sfx("fs_doorOpen", 1, 0.4);
            var outs = _riders.FindAll(p => p.Dest == f);
            _busy = 0.35 + outs.Count * 0.22;
            for (int i = 0; i < outs.Count; i++) { var p = outs[i]; After(0.33 + i * 0.22, () => Deliver(p, f)); }
        }
        void Deliver(Pax p, int f)
        {
            if (R.Over || p.Mode != "ride") return;
            _riders.Remove(p);
            double cy = CarTop(_f);
            p.X += CAR_X; p.Y += cy; p.Local = false; p.Mode = "out"; p.Tw = false;
            Layout();
            bool L = R.Chance(0.5); p.Flip = L;
            double fy = FeetY(f);
            Tween(p, L ? 470 : 810, fy, 0.35, 46, () => Tween(p, (L ? EDGE_L - 60 : EDGE_R + 60), fy, 1.2, 0, () => p.Mode = "gone"));
            double quick = Math.Max(0, Math.Round(20 - p.Age * 0.8));
            // (2026-12-23, the user: 2 coins each, 4 for a special one) a speedy ride pays 4; the rides close together are the combo, with its
            // counter by the top pill and coins of its own (it was +1 a ride and a "COMBO x3")
            if (_t - _lastDel >= 3.2) R.Combo.Miss(); _lastDel = _t;
            if (quick >= 14) _speedy++;
            int got = quick >= 14 ? 4 : 2;
            R.AddRaw(got);
            _delivered++;
            R.Float($"+{got} coins", p.X + (L ? -60 : 60), fy - p.H - 30, "#c27a00");
            R.Burst("heart", p.X, fy - p.H * 0.6, 6, 70, 22);
            R.Sfx("coin", 1, 0.5); R.Sfx("sd_squeak", 1.1 + R.Rand(0, 0.3), 0.5);
            R.ComboHit(p.X, fy - p.H * 0.6, (int)R.Score);
            if (quick >= 14) R.Float("Speedy!", 640, fy - 205, "#16a86a");
            R.Success();
        }
        void Grump(Pax p, bool hurt = true)
        {
            bool riding = p.Mode == "ride";
            if (riding) { _riders.Remove(p); p.X += CAR_X; p.Y += CarTop(_f); p.Local = false; p.Tw = false; Layout(); }
            p.Mode = "grump";
            bool L = riding ? R.Chance(0.5) : p.Left; p.Flip = L;
            R.Sfx("st_ouch"); R.Sfx("fail", 1, 0.5);
            R.Float(riding ? "Let me out!" : "Hmph!", p.X, p.Y - p.H - 60, "#d9364a");
            double fy = riding ? FeetY(Math.Round(_f)) : p.Y;
            if (riding) Tween(p, L ? 470 : 810, fy, 0.35, 50, () => Tween(p, L ? EDGE_L - 60 : EDGE_R + 60, fy, 1.0, 0, () => p.Mode = "gone"));
            else After(0.5, () => Tween(p, L ? EDGE_L - 60 : EDGE_R + 60, fy, 1.0, 0, () => p.Mode = "gone"));
            R.Combo.Miss();
            if (hurt) R.Hurt();
            // its friend goes with it (one heart for the pair)
            if (p.Pal != null && (p.Pal.Mode == "wait" || p.Pal.Mode == "walk" || p.Pal.Mode == "ride")) Grump(p.Pal, false);
        }

        // ---- the frame
        public void Step(double dt)
        {
            _t += dt;
            for (int i = 0; i < _later.Count; i++) if (_later[i].At <= _t) { var a = _later[i].Do; _later.RemoveAt(i--); a(); }
            _next -= dt;
            if (_next <= 0 && !R.Over && !_hold) { Spawn(); _next = R.At(3.4, 0.95) * R.Rand(0.75, 1.25); }
            if (!_hold && !R.Over)
            {
                if (R.Level >= ClosedLevel && _closed < 0) { _closeIn -= dt; if (_closeIn <= 0) { _closeIn = R.Rand(12, 18); var fs = new List<int>(); for (int i = 0; i < FL; i++) if (i != (int)Math.Round(_to) && i != (int)Math.Round(_f)) fs.Add(i); Close(R.Pick(fs), 6); } }
            }
            if (_closed >= 0 && _t >= _closedTill) { _closed = -1; R.Sfx("boxBell", 1.3, 0.4); }
            if (_busy > 0) _busy -= dt;
            if (_state == "closing") { _door -= dt / 0.25; if (_door <= 0) { _door = 0; _state = "moving"; _from = _f; _mt = 0; _md = 0.35 + 0.28 * Math.Abs(_to - _f); R.Sfx("whoosh", 0.8, 0.25); } }
            else if (_state == "moving")
            {
                _mt += dt; double k = ParkRun.Clamp(_mt / _md, 0, 1), e = k < 0.5 ? 2 * k * k : 1 - Math.Pow(-2 * k + 2, 2) / 2;
                _f = _from + (_to - _from) * e;
                if (k >= 1) { _f = _to; Arrive(); }
            }
            else if (_state == "opening") { _door += dt / 0.25; if (_door >= 1) { _door = 1; _state = "open"; } }
            if (_state == "open" && _queued >= 0 && !(_busy > 0)) { int q = _queued; _queued = -1; Send(q); }
            for (int i = 0; i < _pax.Count; i++)
            {
                var p = _pax[i];
                if (p.Mode == "wait" || p.Mode == "walk" || p.Mode == "ride")
                {
                    p.Age += dt;
                    p.Pat -= dt / p.Pd * (p.Mode == "ride" ? 0.5 : 1);
                    if (p.Pat <= 0 && p.Mode != "walk" && !R.Over) Grump(p);
                }
            }
            // tweens
            for (int i = 0; i < _pax.Count; i++)
            {
                var p = _pax[i]; if (!p.Tw) continue;
                p.Tt += dt; double k = ParkRun.Clamp(p.Tt / p.Dur, 0, 1);
                p.X = p.X0 + (p.X1 - p.X0) * k; p.Y = p.Y0 + (p.Y1 - p.Y0) * k - Math.Sin(k * Math.PI) * p.Arc;
                if (k >= 1) { p.Tw = false; if (p.Arc > 0) p.LandAt = R.Clock; var then = p.Then; p.Then = null; then?.Invoke(); }
            }
            foreach (var p in _riders) if (!p.Tw) { p.X = p.Rx - CAR_X; p.Y = CAR_H - 10; }
            _pax.RemoveAll(p => p.Mode == "gone");
        }

        // ---- the harder levels' happenings
        void Close(int f, double dur)
        {
            _closed = f; _closedTill = _t + dur; _closedAt = _t;
            R.Sfx("sd_wrong", 0.7, 0.4); R.Float("Floor " + (f + 1) + " closed!", 360, FeetY(f) - 60, "#8e1580", true);
        }

        // ---- touches: a plaque sends the lift; on the lift's floor with the doors open a squishy boards; anywhere else
        // sends the lift to that floor
        public void Down(double x, double y)
        {
            if (R.Over) return;
            for (int i = 0; i < FL; i++)
            {
                double cy = FeetY(i) - 76 + 30;
                if ((x - 64) * (x - 64) + (y - cy) * (y - cy) < 42 * 42) { R.Sfx("sd_select", 1, 0.4); Send(i); return; }
            }
            int f = (int)ParkRun.Clamp(Math.Floor((BOT - y) / FH), 0, FL - 1);
            bool here = _state == "open" && Math.Abs(_f - f) < 0.05;
            if (here)
            {
                Pax hit = null;
                foreach (var p in _pax)
                    if (p.Floor == f && p.Mode == "wait" && Math.Abs(p.X - x) < p.H * 0.5 + 10 && y < p.Y + 10 && y > p.Y - p.H - 60 && (hit == null || Math.Abs(p.X - x) < Math.Abs(hit.X - x))) hit = p;
                if (hit != null) { if (!(_busy > 0)) Board(hit); return; }
            }
            if (y > 98) { R.Sfx("sd_select", 1, 0.4); Send(f); }
        }
        public void Move(double x, double y) { }
        public void Up(double x, double y) { }
        public void Key(string k)
        {
            if (k.Length == 1 && k[0] >= '1' && k[0] <= '5') { Send(k[0] - '1'); return; }
            if (k == "space" && _state == "open")
            {
                // a computer's way to board: the one waiting longest on this floor
                int f = (int)Math.Round(_f); Pax best = null;
                foreach (var p in _pax) if (p.Floor == f && p.Mode == "wait" && (best == null || p.Pat < best.Pat)) best = p;
                if (best != null && !(_busy > 0)) Board(best);
            }
        }

        // ---- drawing
        static string PatColor(double p) => p > 0.55 ? "#3ddc97" : p > 0.28 ? "#ffc21a" : "#ff4d5e";
        const string Brown = "#5b3a29";

        public void Draw(ParkCanvas c)
        {
            double t = R.Clock;
            _pdt = Math.Max(0, Math.Min(0.1, t - _poseT)); _poseT = t;
            c.Img("bg", "Park/games/lift-bg", 1560, 720, ParkCanvas.At(-140, 0));
            // (no floor names over the rooms: the user, 2026-12-19; the rooms show what they are)
            // the cables and the counterweight
            double ct = CarTop(_f), cwTop = 104 + (BOT - 104 - 60) * (_f / (FL - 1)) * 0.9 + 10;
            const string cable = "<rect width=\"3\" height=\"100\" fill=\"#c8c0d0\"/>";
            double ch = Math.Max(0, ct - 104);
            if (ch > 1) { c.Svg("cab1", "lcable", 3, 100, () => cable, Affine.Translate(620, 104) * Affine.ScaleBy(1, ch / 100), 1, 0); c.Svg("cab2", "lcable", 3, 100, () => cable, Affine.Translate(658, 104) * Affine.ScaleBy(1, ch / 100), 1, 0); }
            c.Svg("cab3", "lcable", 3, 100, () => cable, Affine.Translate(717, 104) * Affine.ScaleBy(1, Math.Max(0.01, (cwTop - 104) / 100)), 1, 0);
            c.Svg("cw", "lcw", 24, 64, () => "<rect x=\"1\" y=\"1\" width=\"22\" height=\"62\" rx=\"4\" fill=\"#5a5a70\" stroke=\"#2a1a30\" stroke-width=\"2\"/>" + Stripes(), ParkCanvas.At(707, cwTop - 1), 1, 1);
            c.Svg("wheel", "lwheel", 60, 22, () => "<rect x=\"2\" y=\"4\" width=\"56\" height=\"12\" rx=\"6\" fill=\"#5b3a29\"/><circle cx=\"14\" cy=\"10\" r=\"9\" fill=\"#c8c0d0\" stroke=\"#5b3a29\" stroke-width=\"3\"/><circle cx=\"46\" cy=\"10\" r=\"9\" fill=\"#c8c0d0\" stroke=\"#5b3a29\" stroke-width=\"3\"/>", ParkCanvas.At(610, 100), 1, 2);
            // the car
            double bu = (t - _bounceAt) / 0.45, by = 0, bsy = 1;
            if (bu >= 0 && bu < 1) { by = bu < 0.2 ? 9 * bu / 0.2 : bu < 0.45 ? ParkRun.Lerp(9, -5, (bu - 0.2) / 0.25) : bu < 0.7 ? ParkRun.Lerp(-5, 3, (bu - 0.45) / 0.25) : ParkRun.Lerp(3, 0, (bu - 0.7) / 0.3); bsy = bu < 0.2 ? 1 - 0.06 * bu / 0.2 : bu < 0.45 ? ParkRun.Lerp(0.94, 1, (bu - 0.2) / 0.25) : 1; }
            var car = Affine.Translate(CAR_X, ct + by) * Affine.Translate(0, CAR_H) * Affine.ScaleBy(1, bsy) * Affine.Translate(0, -CAR_H);
            c.Svg("car", "lcar", CAR_W, CAR_H, () => "<defs><linearGradient id=\"s\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffe6f4\"/><stop offset=\"1\" stop-color=\"#ffc2e2\"/></linearGradient><linearGradient id=\"i\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff6d8\"/><stop offset=\"1\" stop-color=\"#ffe0a8\"/></linearGradient></defs>" +
                "<path d=\"M2 16 Q2 2 16 2 H160 Q174 2 174 16 V100 Q174 106 168 106 H8 Q2 106 2 100 Z\" fill=\"url(#s)\" stroke=\"#5b3a29\" stroke-width=\"4\"/><rect x=\"4\" y=\"94\" width=\"168\" height=\"10\" fill=\"#8c285a\" fill-opacity=\".18\"/><rect x=\"14\" y=\"28\" width=\"148\" height=\"72\" rx=\"8\" fill=\"url(#i)\"/>", car, 1, 4);
            foreach (var p in _riders) DrawPax(c, p, t, car);
            // the doors slide open
            const string door = "<defs><linearGradient id=\"d\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\".55\"><stop offset=\"0\" stop-color=\"#bee6ff\" stop-opacity=\".38\"/><stop offset=\".3\" stop-color=\"#bee6ff\" stop-opacity=\".38\"/><stop offset=\".32\" stop-color=\"#fff\" stop-opacity=\".65\"/><stop offset=\".38\" stop-color=\"#fff\" stop-opacity=\".65\"/><stop offset=\".4\" stop-color=\"#bee6ff\" stop-opacity=\".38\"/></linearGradient></defs><rect x=\"1.5\" y=\"1.5\" width=\"75\" height=\"73\" rx=\"5\" fill=\"url(#d)\" stroke=\"#b0789a\" stroke-width=\"3\"/>";
            double dx = _door * 70, dop = 1 - _door * 0.85;
            c.Svg("dl", "ldoor", 78, 76, () => door, car * Affine.Translate(14 - dx, 28), dop, 2);
            c.Svg("dr", "ldoor", 78, 76, () => door, car * Affine.Translate(CAR_W - 14 - 78 + dx, 28), dop, 2);
            int load = Load();
            if (!ParkCanvas.Poster) c.Ui("meter", ParkCanvas.K("lmeter", load), 112, 26, load, (s, load) =>
            {
                s.Box(0, 0, 112, 26, new BoxStyle { Background = Brown, Radius = 999, BorderWidth = 2.5f, BorderColor = "#ffffff" });
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i < CAP; i++) sb.Append($"<rect x=\"{10 + i * 12}\" y=\"7\" width=\"9\" height=\"12\" rx=\"3\" fill=\"{(i < load ? (load >= CAP ? "#ff9c0a" : "#3ddc97") : "rgba(255,255,255,0.25)")}\"/>");
                s.Raw(sb.ToString());
                s.Text(load + "/" + CAP, 84, 5, ParkArt.Text(15, "#ffffff"));
                return s;
            }, car * Affine.Translate(CAR_W / 2 - 56, -15), 1, 3);
            // the plaques: who's waiting, where the lift is, riders' floors
            for (int i = 0; i < FL && !ParkCanvas.Poster; i++)
            {
                bool wait = false, dest = false;
                foreach (var p in _pax) if (p.Floor == i && p.Mode == "wait") { wait = true; break; }
                foreach (var p in _riders) if (p.Dest == i) { dest = true; break; }
                bool here = Math.Abs(_f - i) < 0.05 && _state == "open";
                double k = here ? 1.08 : 1, cx = 64, cy = FeetY(i) - 76 + 30;
                if (wait) { double g = 0.5 - 0.5 * Math.Cos(t * Math.PI * 2); c.Svg(ParkCanvas.N("pg", i), ParkCanvas.K("lglow", i), 120, 120, i, i => $"<defs><radialGradient id=\"g\"><stop offset=\".45\" stop-color=\"{COLORS[i]}\" stop-opacity=\".9\"/><stop offset=\"1\" stop-color=\"{COLORS[i]}\" stop-opacity=\"0\"/></radialGradient></defs><circle cx=\"60\" cy=\"60\" r=\"60\" fill=\"url(#g)\"/>", ParkCanvas.Mid(cx, cy, 120, 120, 0.8 + 0.2 * g), g, 0); }
                int n = i + 1; string col = COLORS[i];
                c.Ui(ParkCanvas.N("pl", i), ParkCanvas.K("lplaque", n, dest), 76, 84, (n, col, dest), (s, st) =>
                {
                    var (n, col, dest) = st;
                    s.Raw($"<circle cx=\"38\" cy=\"43\" r=\"38\" fill=\"{Brown}\"/><circle cx=\"38\" cy=\"38\" r=\"38\" fill=\"{Brown}\"/><circle cx=\"38\" cy=\"38\" r=\"32\" fill=\"#fff\"/><circle cx=\"38\" cy=\"38\" r=\"28\" fill=\"{col}\"/>");
                    var tt = ParkArt.Text(32, "#ffffff"); tt.Shadows = new[] { new Shadow("rgba(0,0,0,0.25)", 0, 2, 0) };
                    s.Text(n.ToString(), 0, 19, tt, 76, 0.5f);
                    if (dest) s.Raw($"<circle cx=\"68\" cy=\"8\" r=\"11\" fill=\"#fff\" stroke=\"{Brown}\" stroke-width=\"3\"/>");
                    return s;
                }, ParkCanvas.Mid(cx, cy + 4, 76, 84, k), 1, 4);
            }
            // friends holding hands: a heart between them
            foreach (var p in _pax)
                if (p.Pal != null && p.Piece < p.Pal.Piece && p.Mode == "wait" && p.Pal.Mode == "wait")
                {
                    var q = p.Pal; double hk = 1 + 0.12 * Math.Sin(t * 6);
                    c.Svg(ParkCanvas.N("ph", p.Piece), "lpairh", 26, 24, () => "<path d=\"M13 22 C2 14 1 8 4 5 C7 1 12 3 13 7 C14 3 19 1 22 5 C25 8 24 14 13 22 Z\" fill=\"#ff5c8a\" stroke=\"#fff\" stroke-width=\"2.5\"/>", ParkCanvas.Mid((p.X + q.X) / 2, p.Y - Math.Min(p.H, q.H) * 0.55, 26, 24, hk), 1, 5);
                }
            if (_closed >= 0) DrawCleaning(c, t);
            foreach (var p in _pax) if (p.Mode != "ride") DrawPax(c, p, t, Affine.Identity);
            // a floor closed for cleaning: striped tape across its lift door and a sign; its plaque greyed
            if (_closed >= 0)
            {
                double left = _closedTill - _t, fy = FeetY(_closed), op = left < 1 ? 0.5 + 0.5 * Math.Sin(t * 20) : 1;
                c.Svg("cltape", "lcltape", 210, 70, () => "<defs><pattern id=\"s\" width=\"28\" height=\"28\" patternUnits=\"userSpaceOnUse\" patternTransform=\"rotate(45)\"><rect width=\"14\" height=\"28\" fill=\"#ffd23a\"/><rect x=\"14\" width=\"14\" height=\"28\" fill=\"#2a1a30\"/></pattern></defs><rect x=\"0\" y=\"4\" width=\"210\" height=\"20\" rx=\"4\" fill=\"url(#s)\" stroke=\"#2a1a30\" stroke-width=\"2\" transform=\"rotate(-6 105 14)\"/><rect x=\"0\" y=\"44\" width=\"210\" height=\"20\" rx=\"4\" fill=\"url(#s)\" stroke=\"#2a1a30\" stroke-width=\"2\" transform=\"rotate(5 105 54)\"/>", ParkCanvas.At(CAR_X - 17, fy - 92), op, 4);
                c.Ui("clsign", "lclsign", 150, 40, s0 =>
                {
                    s0.Box(0, 0, 150, 40, new BoxStyle { Background = "#ffd23a", Radius = 10, BorderWidth = 3, BorderColor = "#2a1a30" });
                    s0.Text("CLEANING", 0, 9, ParkArt.Text(19, "#2a1a30"), 150, 0.5f); return s0;
                }, ParkCanvas.At(CAR_X + CAR_W / 2 - 75, fy - 124), op, 4);
                c.Svg("clplq", "lclplq", 80, 80, () => "<circle cx=\"40\" cy=\"40\" r=\"38\" fill=\"#6a6a80\" fill-opacity=\".72\"/><path d=\"M24 24 L56 56 M56 24 L24 56\" stroke=\"#fff\" stroke-width=\"8\" stroke-linecap=\"round\"/>", ParkCanvas.Mid(64, FeetY(_closed) - 76 + 30, 80, 80), op, 5);
            }
        }
        // the closed floor being cleaned (the user, 2026-12-13): a mop sweeping to and fro by the lift with a wet shine
        // behind it and soap bubbles rising off it, a bucket of suds, a "wet floor" sign, sparkles where it's clean
        void DrawCleaning(ParkCanvas c, double t)
        {
            double fy = FeetY(_closed), left = _closedTill - _t;
            double op = Math.Min(1, (_t - _closedAt) / 0.3) * Math.Min(1, left / 0.4);
            if (op <= 0.01) return;
            double sw = Math.Sin(t * 3.2), mx = 430 + 70 * sw, tilt = -18 * Math.Cos(t * 3.2);
            // the wet shine it leaves
            c.Svg("clshine", "lclshine", 200, 16, () => "<defs><radialGradient id=\"w\"><stop offset=\"0\" stop-color=\"#bfe8ff\" stop-opacity=\".8\"/><stop offset=\"1\" stop-color=\"#bfe8ff\" stop-opacity=\"0\"/></radialGradient></defs><ellipse cx=\"100\" cy=\"8\" rx=\"100\" ry=\"8\" fill=\"url(#w)\"/><path d=\"M40 6 H90 M110 9 H150\" stroke=\"#fff\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-opacity=\".9\"/>", ParkCanvas.At(330, fy - 9), op * 0.9, 1);
            // the bucket of suds
            c.Svg("clbucket", "lclbucket", 56, 54, () => "<ellipse cx=\"28\" cy=\"14\" rx=\"24\" ry=\"9\" fill=\"#fff\"/><circle cx=\"14\" cy=\"10\" r=\"8\" fill=\"#fff\"/><circle cx=\"28\" cy=\"6\" r=\"9\" fill=\"#fff\"/><circle cx=\"42\" cy=\"10\" r=\"8\" fill=\"#fff\"/><path d=\"M4 16 H52 L46 52 H10 Z\" fill=\"#3aa0ff\" stroke=\"#1f5fa8\" stroke-width=\"3\" stroke-linejoin=\"round\"/><rect x=\"8\" y=\"24\" width=\"40\" height=\"5\" fill=\"#fff\" fill-opacity=\".35\"/><path d=\"M8 18 Q28 -8 48 18\" fill=\"none\" stroke=\"#5b3a29\" stroke-width=\"3\"/>", ParkCanvas.At(296, fy - 54), op, 2);
            // the mop, sweeping
            c.Svg("clmop", "lclmop", 60, 120, () => "<rect x=\"27\" y=\"0\" width=\"6\" height=\"96\" rx=\"3\" fill=\"#c98a55\" stroke=\"#5b3a29\" stroke-width=\"2\"/><rect x=\"16\" y=\"92\" width=\"28\" height=\"8\" rx=\"3\" fill=\"#8f3cf2\"/><path d=\"M14 100 Q10 112 6 118 M20 100 Q18 112 16 119 M26 100 Q26 112 24 120 M32 100 Q34 112 34 120 M38 100 Q42 112 44 119 M44 100 Q50 110 54 117\" stroke=\"#fff6e0\" stroke-width=\"6\" stroke-linecap=\"round\" fill=\"none\"/>",
                Affine.Translate(mx, fy - 2) * Affine.Rotate(tilt) * Affine.Translate(-30, -120), op, 3);
            // soap bubbles off the mop
            for (int i = 0; i < 5; i++)
            {
                double u = (t * 0.7 + i / 5.0) % 1, bx = 430 + 70 * Math.Sin((t - u * 1.4) * 3.2) + 14 * Math.Sin(u * 9 + i), by = fy - 8 - 90 * u, r = 0.6 + 0.6 * u;
                c.Svg(ParkCanvas.N("clb", i), "lclbub", 20, 20, () => "<circle cx=\"10\" cy=\"10\" r=\"8\" fill=\"#e8f6ff\" fill-opacity=\".35\" stroke=\"#fff\" stroke-width=\"2\"/><circle cx=\"7\" cy=\"7\" r=\"2\" fill=\"#fff\"/>", ParkCanvas.Mid(bx, by, 20, 20, r), op * Math.Sin(Math.PI * u), 4);
            }
            // sparkles where it's clean
            for (int i = 0; i < 3; i++)
            {
                double u = (t * 0.9 + i / 3.0) % 1, k = Math.Sin(Math.PI * u);
                c.Svg(ParkCanvas.N("cls", i), "lclspark", 24, 24, () => "<path d=\"M12 0 L14.5 9.5 L24 12 L14.5 14.5 L12 24 L9.5 14.5 L0 12 L9.5 9.5 Z\" fill=\"#fff\"/>", ParkCanvas.Mid(330 + 70 * i + 20 * Math.Sin(i * 2.1), fy - 14 - 10 * i, 24, 24, 0.5 + 0.6 * k), op * k, 4);
            }
            // a "wet floor" sign on the other side of the lift
            c.Svg("clcone", "lclcone", 44, 58, () => "<path d=\"M22 2 L42 54 H2 Z\" fill=\"#ffd23a\" stroke=\"#5b3a29\" stroke-width=\"3\" stroke-linejoin=\"round\"/><circle cx=\"22\" cy=\"26\" r=\"5\" fill=\"#5b3a29\"/><path d=\"M22 31 L20 42 M22 33 L28 38 M18 44 L26 44\" stroke=\"#5b3a29\" stroke-width=\"3\" stroke-linecap=\"round\"/><path d=\"M30 46 Q34 50 38 46\" stroke=\"#3aa0ff\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\"/>", ParkCanvas.At(752, fy - 58), op, 2);
        }
        static string Stripes()
        {
            var sb = new System.Text.StringBuilder();
            for (int y = 2; y < 62; y += 12) sb.Append($"<rect x=\"2\" y=\"{y}\" width=\"20\" height=\"9\" fill=\"#8a8aa0\"/>");
            return sb.ToString();
        }

        void DrawPax(ParkCanvas c, Pax p, double t, Affine car)
        {
            string id = ParkCanvas.N("p", p.Piece);
            bool ride = p.Mode == "ride";
            double sc = ride ? 0.8 : 1, h = p.H * sc;
            double bob = 0, rot = 0, sx = 1, sy = 1, dx = 0;
            // (walking: the rig's own gait steps and bobs; stomping off: a cross wobble on top)
            if (p.Mode == "grump" && p.Tw) { double v = 0.5 - 0.5 * Math.Cos(t * Math.PI / 0.2 + p.Ph); rot = -4 + 8 * v; }
            double su = (t - p.ShakeAt) / 0.4; if (su >= 0 && su < 1) dx = Math.Sin(su * 40) * 7 * (1 - su);
            // stretched in a hop's air, a wobble when it lands; riders jiggle when the car stops
            double j = ParkArt.Jelly(t - p.LandAt, 0.2);
            if (p.Tw && p.Arc > 0) j += ParkArt.Hop(0.2 + 0.6 * Math.Min(1, p.Tt / p.Dur), 0).sq;
            if (ride) j += ParkArt.Jelly(t - _bounceAt - 0.05, 0.12, 18);
            sx *= 1 + j; sy *= 1 - j;
            var at = car * Affine.Translate(p.X + dx, p.Y);
            Pose(p, t);
            double k = p.Rk * sc;
            c.Rig(id, p.Rig, 100 * k * 1.15, at * Affine.Translate(0, bob) * Affine.Rotate(rot) * Affine.ScaleBy(sx * k, sy * k) * Affine.Translate(-(p.Bx.x + p.Bx.w / 2), -(p.Bx.y + p.Bx.h)));
            if (p.Mode == "out" || p.Mode == "grump" || ParkCanvas.Poster) return;
            // its bubble: the floor it wants, ringed by its patience
            bool small = ride;
            double s = small ? 28 : 44;
            int step = (int)Math.Round(ParkRun.Clamp(p.Pat, 0, 1) * 24);
            string col = COLORS[p.Dest], pc = PatColor(p.Pat); int n = p.Dest + 1; bool hurry = p.Hurry;
            double bx = small ? -s / 2 : -p.H * 0.42 + 4, byy = -h - s + (small ? -2 : 8);
            c.Ui(ParkCanvas.N(id, "b"), ParkCanvas.K("lbub", n, step, pc, small, hurry), s, s, (n, step, pc, small, hurry, col), (u, st) =>
            {
                var (n, step, pc, small, hurry, col) = st; double s = small ? 28 : 44;
                double r = s / 2, R0 = small ? 13 : 24, circ = 2 * Math.PI * R0;
                var sb = new System.Text.StringBuilder();
                if (!small) sb.Append($"<path d=\"M4 {ParkCanvas.F(s - 14)} L{ParkCanvas.F(2)} {ParkCanvas.F(s + 4)} L16 {ParkCanvas.F(s - 4)} Z\" fill=\"#fff\"/>");
                sb.Append($"<circle cx=\"{ParkCanvas.F(r)}\" cy=\"{ParkCanvas.F(r + 2)}\" r=\"{ParkCanvas.F(r)}\" fill=\"#5b3a29\" fill-opacity=\".35\"/><circle cx=\"{ParkCanvas.F(r)}\" cy=\"{ParkCanvas.F(r)}\" r=\"{ParkCanvas.F(r)}\" fill=\"#fff\"/>");
                double sw = small ? 3.5 : 5;
                sb.Append($"<circle cx=\"{ParkCanvas.F(r)}\" cy=\"{ParkCanvas.F(r)}\" r=\"{ParkCanvas.F(R0)}\" fill=\"none\" stroke=\"#5b3a29\" stroke-opacity=\".18\" stroke-width=\"{ParkCanvas.F(sw)}\"/>");
                if (step > 0) sb.Append($"<circle cx=\"{ParkCanvas.F(r)}\" cy=\"{ParkCanvas.F(r)}\" r=\"{ParkCanvas.F(R0)}\" fill=\"none\" stroke=\"{pc}\" stroke-width=\"{ParkCanvas.F(sw)}\" stroke-linecap=\"round\" stroke-dasharray=\"{ParkCanvas.F(circ * step / 24)} {ParkCanvas.F(circ)}\" transform=\"rotate(-90 {ParkCanvas.F(r)} {ParkCanvas.F(r)})\"/>");
                u.Raw(sb.ToString());
                double fs = small ? 17 : 26;
                u.Text(n.ToString(), 0, (float)(r - fs * 0.62), ParkArt.Text(fs, col), (float)s, 0.5f);
                if (hurry) u.Raw($"<g transform=\"translate({ParkCanvas.F(s - (small ? 8 : 10))} {ParkCanvas.F(small ? -6 : -8)}) scale({(small ? 0.6 : 0.85)})\"><path d=\"M13 1 L3 14 H10 L7 24 L19 9 H12 Z\" fill=\"#ffd23a\" stroke=\"#5b3a29\" stroke-width=\"2.5\" stroke-linejoin=\"round\"/></g>");
                return u;
            }, at * Affine.Translate(bx, byy), 1, 8);
        }

        // ---- its live creature: which way it's turned, its gait, its face and arms (the rig's ext channels), its move
        double _poseT, _pdt;
        readonly List<string> _keys = new List<string>();
        void Pose(Pax p, double t)
        {
            var E = p.E;
            _keys.Clear(); _keys.AddRange(E.Keys); for (int i = 0; i < _keys.Count; i++) E[_keys[i]] = 0;
            double dt = _pdt;
            bool hop = p.Tw && p.Arc > 0, walking = p.Tw && p.Arc == 0, ride = p.Mode == "ride";
            double dir = p.Tw ? Math.Sign(p.X1 - p.X0) : 0;
            // turned the way it goes (never quite side-on, so its face shows), a little to the lift while it waits
            double tgt = walking ? dir * 62 : hop ? dir * 28 : p.Mode == "wait" ? (p.Left ? 16 : -16) : 0;
            double dd = ((tgt - p.Spin) % 360 + 540) % 360 - 180; p.Spin += dd * Math.Min(1, dt * 8);
            p.Wk += ((walking ? 1 : 0) - p.Wk) * Math.Min(1, dt * 8);
            var walk = ParkRoster.Walk;
            if (walk != null) walk.Step(p.Key, p.Gs, E, p.Wk, dt, walking ? (p.Mode == "grump" ? 1.4 : 1) : 0, p.Spin);
            E["spin"] = p.Spin;
            string mv = "idle";
            double impatient = ParkRun.Clamp((0.55 - p.Pat) / 0.55, 0, 1);
            double shake = (t - p.ShakeAt) / 0.6;
            if (p.Mode == "grump")
            {
                // patience gone: crying, then stomping off in tears
                Add(E, "frown", 0.8); Add(E, "smile", -0.7); Add(E, "teary", 1);
                if (!p.Tw) mv = "sob";
            }
            else if (p.Mode == "out")
            {
                // home: beaming, paws up on the hop out, then off it goes happy
                Add(E, "hap", 1); Add(E, "smile", 1);
                if (hop) { Add(E, "armL", 130); Add(E, "armR", 130); }
            }
            else if (ride)
            {
                if (hop) { Add(E, "wide", 0.6); Add(E, "hap", 0.6); Add(E, "smile", 0.6); Add(E, "armL", 130); Add(E, "armR", 130); }
                else
                {
                    // riding: pleased, "whee" with paws up as the lift moves, startled as it stops
                    Add(E, "smile", 0.5 - impatient); Add(E, "hap", 0.4 * (1 - impatient)); Add(E, "frown", 0.7 * impatient);
                    if (_state == "moving") { Add(E, "wide", 0.5); Add(E, "open", 0.4); Add(E, "armL", 75); Add(E, "armR", 75); }
                    double bu = t - _bounceAt; if (bu >= 0 && bu < 0.5) { double q = 1 - bu / 0.5; Add(E, "wide", q); Add(E, "open", 0.5 * q); }
                }
            }
            else
            {
                // walking in or waiting: crosser as its patience runs down: a frown, a tapping foot, teary at the end;
                // in a hurry it can't keep still
                Add(E, "frown", 0.85 * impatient); Add(E, "smile", 0.25 - 0.8 * impatient);
                if (p.Mode == "wait" && impatient > 0.2) Add(E, p.Left ? "footR" : "footL", 1.6 * Math.Max(0, Math.Sin(t * 10 + p.Ph)));
                if (p.Pat < 0.28) { Add(E, "teary", Math.Min(1, (0.28 - p.Pat) / 0.15)); Add(E, "htilt", 3 * Math.Sin(t * 8 + p.Ph)); }
                if (p.Hurry && p.Mode == "wait") { Add(E, "wide", 0.35); Add(E, "tilt", 2 * Math.Sin(t * 14 + p.Ph)); }
            }
            if (shake >= 0 && shake < 1) { Add(E, "frown", 0.6 * (1 - shake)); Add(E, "wide", 0.5 * (1 - shake)); }
            // holding its friend's hand: the paw on its side reaching to it (armR: the one on your right)
            if (p.Pal != null && p.Mode == "wait" && p.Pal.Mode == "wait") Add(E, p.Pal.X > p.X ? "armR" : "armL", 70);
            if (mv != p.Mv) { p.Mv = mv; p.Rig.Play(mv); }
            bool ch = false;
            foreach (var kv in E)
            {
                double v = Math.Round(kv.Value * 100) / 100;
                if (!p.Sent.TryGetValue(kv.Key, out var o) || Math.Abs(v - o) > 0.0049) { ch = true; break; }
            }
            if (ch) { _keys.Clear(); _keys.AddRange(E.Keys); foreach (var key in _keys) p.Sent[key] = Math.Round(E[key] * 100) / 100; p.Rig.SetExt(p.Sent); }
        }
        static void Add(Dictionary<string, double> e, string k, double v) => e[k] = (e.TryGetValue(k, out var o) ? o : 0) + v;

        /// <summary>(tests) The ideas' videos: a level with nothing turning up by itself, squishies put down by hand, the lift
        /// sent, the one waiting longest here boarded, a floor closed.</summary>
        public void TestSetup(int level) { Reset(); R.Level = level; _hold = true; }
        string[] _only;
        /// <summary>(tools/unity/park-games poster) The squishies that come to ride (instead of the pool's).</summary>
        public void TestOnly(params string[] keys) => _only = keys;
        public void TestSpawn(int floor, int dest, int w, bool left, string kind) => Spawn(floor, dest, w, left, true, kind);
        public void TestSend(int f) => Send(f);
        public void TestBoard() => Key("space");
        public void TestClose(int f, double dur) => Close(f, dur);

        /// <summary>(tests) A player's move: board who fits here, then take the riders home, else fetch the most impatient.</summary>
        public void BotStep()
        {
            if (_state != "open" || _busy > 0) return;
            int f = (int)Math.Round(_f);
            foreach (var p in _pax) if (p.Floor == f && p.Mode == "wait" && Load() + p.W <= CAP) { Board(p); return; }
            if (_riders.Count > 0) { Send(_riders[0].Dest); return; }
            Pax w = null; foreach (var p in _pax) if (p.Mode == "wait" && (w == null || p.Pat < w.Pat)) w = p;
            if (w != null) Send(w.Floor);
        }
    }
}
