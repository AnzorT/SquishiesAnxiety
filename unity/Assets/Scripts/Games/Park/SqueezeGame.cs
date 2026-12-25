// Squeeze Through (prototypes/park-ideas/squeeze.html, GAMES.md 5): a squishy runs across the yard and walls with holes
// keep coming. Swipe up: stretch tall (the blue arched hole); swipe down: squash flat (the pink low wide one); tap: shrink
// tiny (the little gold round one). After each wall it springs back, so every wall needs a move. The wrong shape: bonk,
// a heart. 10 a wall, +2 a wall in a row (up to +20), +5 for a last-moment change, x3 on a golden wall.
// Levels: every 8 walls. Twists: level 3 double walls (two close together), level 5 fake-outs (the hole wobbles and
// turns into another shape on the way in), level 7 curtains (the hole hidden until the wall is close), level 9 late
// switches (a fake-out switches later), and (the user, 2026-12-14: "i want to have more difficulties added") level 11
// rushers (a wall coming in 1.6 times as fast, speed lines behind it), 13 double switches (a fake-out switching twice),
// 15 wall trains (three in a row, close), 17 sneaky walls (one stops short, shivering, then dashes in). Its own pace
// (2026-12-14, the user unsure of its difficulty): the speed and the gap between walls change evenly over levels 1-11
// (340 -> 780 px/s; 2.4 -> 1.2 s), then the speed on to 900 by level 19 (the shared curve had it near its fastest by
// level 5 and nothing new after). Walls never close up on one another (one held back keeps those behind it back). The walls (hedges, fences, pillow forts, with their holes cut out) and the
// lawn are pictures made ahead (Park/games/walls, Park/games/lawn: tools/unity/park-games), not masks drawn on the phone;
// the hole's coloured rim and its badge are drawn on top. Plain C#.
using System;
using System.Collections.Generic;
using SquishSquad.Games.Yard;
using SquishSquad.House;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Games.Park
{
    public sealed class SqueezeGame : IParkGame, IParkEnding, IParkCounted, IParkCounter, IParkLevelNews
    {
        // (2026-12-23, the user: no numbers that aren't the coins) no points: the run counts its walls, each pays 2 coins, a golden
        // one 4 (they were points, 150 of them a coin); the walls in a row are the combo, with its own coins
        public string CountUnit => "walls";
        public int CoinsFor(long count) => _coins;
        public int MaxLevel => 0;
        const int WallCoins = 2;
        int _coins, _gold;
        public string CardCount => R == null ? "" : R.Score == 1 ? "1 wall" : R.Score + " walls";
        public List<(string, int)> CardLines() => YardUi.Lines(((int)(R?.Score ?? 0) - _gold, "wall", "walls", 2), (_gold, "golden wall", "golden walls", 4));
        /// <summary>How long a move holds its shape (s).</summary>
        public const double HoldS = 1.0;
        const double GY = 600, RX = 300, PW = 340, TOPY = 118, WH = GY - TOPY, Gy = GY - TOPY, LAWN_Y = 392, STRIPE = 293.2;
        // (2026-12-24, the user: the gates and the character "suddenly pop out of nowhere") a wall starts just past the screen's
        // right edge, its picture and shadow too (it started at SEEN, 120 units of it on screen at once); what it does on the
        // way (a sneak's stop, a fake-out) waits till it's at SEEN, so nothing of it happens out of sight
        const double SPAWN_X = ParkCanvas.X1 + PW / 2 + 24, SEEN = 1470, FIRST = 1.4 - (SPAWN_X - SEEN) / 340;
        // the runner comes running in from past the left edge as a run starts, to its place at RX (_in: 0 .. 1), once its live
        // rig is there (0.5 s at the most)
        const double InS = 1.2, InFrom = 570;
        double _in = 1;
        double Rx => RX - InFrom * (1 - _in) * (1 - _in);
        public const int PairLevel = 3, FakeLevel = 5, CurtainLevel = 7, LateLevel = 9, RushLevel = 11, TwiceLevel = 13, TrainLevel = 15, SneakLevel = 17;
        public static readonly string[] SHAPES = { "tall", "flat", "tiny" }, STYLES = { "hedge", "fence", "pillow" };
        static (double sx, double sy) Shape(string s) => s == "tall" ? (0.55, 1.55) : s == "flat" ? (1.6, 0.5) : s == "tiny" ? (0.5, 0.5) : (1, 1);
        static string Col(string s) => s == "tall" ? "#2f8ff0" : s == "flat" ? "#ff4fa8" : "#ffb300";
        static string Ink(string s) => s == "tall" ? "#1d5fa8" : s == "flat" ? "#a8186a" : "#9c5a00";
        /// <summary>The holes in a wall's own units (its middle at 170, the ground at Gy - the wall's foot: a hole is cut right
        /// through it, nothing under the doorway, so the runner stands on the ground in it; the user, 2026-12-14). Open at
        /// the bottom: the rim has no line along the ground.</summary>
        public static string Hole(string s) =>
            s == "tall" ? $"M116 {Gy} V{Gy - 246} A54 54 0 0 1 224 {Gy - 246} V{Gy}" :
            s == "flat" ? $"M44 {Gy} V{Gy - 80} Q44 {Gy - 116} 80 {Gy - 116} H260 Q296 {Gy - 116} 296 {Gy - 80} V{Gy}" :
                          $"M110 {Gy} V{Gy - 58} A60 60 0 0 1 230 {Gy - 58} V{Gy}";
        static double HoleW(string s) => s == "tall" ? 108 : s == "flat" ? 252 : 120;
        static double HoleTop(string s) => s == "tall" ? Gy - 300 : s == "flat" ? Gy - 116 : Gy - 118;
        static string Glyph(string s, string c) =>
            s == "tall" ? $"<path d=\"M12 4v16M5 10l7-7 7 7\" fill=\"none\" stroke=\"{c}\" stroke-width=\"3.6\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>" :
            s == "flat" ? $"<path d=\"M12 4v16M5 14l7 7 7-7\" fill=\"none\" stroke=\"{c}\" stroke-width=\"3.6\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>" :
                          $"<circle cx=\"12\" cy=\"12\" r=\"4.5\" fill=\"{c}\"/><circle cx=\"12\" cy=\"12\" r=\"9\" fill=\"none\" stroke=\"{c}\" stroke-width=\"2.4\" stroke-dasharray=\"3 3\"/>";
        public static string WallPic(string style, string shape, bool gold) => "Park/games/walls/" + style + "-" + shape + (gold ? "-gold" : "");

        public string Id => "squeeze";
        public string Title => "Squeeze Through";
        public IList<string> How { get; } = new[]
        {
            "Walls are coming! Squish into the shape of the hole to get through. A shape only lasts a moment: time it!",
            "Swipe up: tall and thin (blue). Swipe down: flat and wide (pink). Tap: tiny (gold).",
            "Wrong shape? Bonk! That's a heart. Every wall pays a coin, a golden one 3, and walls in a row win extra coins.",
        };
        public int PerLevel => 8;

        // what a level up changes, in words (no numbers: the user, 2026-12-20; the twists have their own cards)
        public IList<string> LevelNews(int level)
        {
            var o = new List<string>();
            // (its pace: speed and gap over levels 1-11, then the speed alone to level 19: Pace, _speed)
            if (level <= 11) o.Add("Walls come faster and closer together.");
            else if (level < 19) o.Add("Walls come even faster.");
            else if (level == 19) o.Add("Walls are at top speed now!");
            else o.Add("Tricky walls come more often.");
            if (level > FakeLevel && level <= 11) o.Add("More holes change shape on the way in.");
            return o;
        }
        public string Unit => "walls";
        public IList<ParkTwist> Twists { get; } = new[]
        {
            new ParkTwist(PairLevel, "Double walls", "Sometimes two walls come close together. Be quick!"),
            new ParkTwist(FakeLevel, "Fake-outs", "A wobbling hole is a trick: it turns into another shape on the way in!"),
            new ParkTwist(CurtainLevel, "Curtains", "Some holes hide behind a curtain. It lifts when the wall gets close: watch!"),
            new ParkTwist(LateLevel, "Late switches", "Fake-outs wait longer before they switch. Stay sharp!"),
            new ParkTwist(RushLevel, "Rushers", "Walls with speed lines come in much faster. React quick!"),
            new ParkTwist(TwiceLevel, "Double switches", "Some fake-outs switch twice! Only the last shape counts."),
            new ParkTwist(TrainLevel, "Wall trains", "Three walls in a row, close together. Keep changing!"),
            new ParkTwist(SneakLevel, "Sneaky walls", "A wall may stop short, shiver... then dash in. Don't move too early!"),
        };
        public string OverTitle => "Bonk!";
        public string Inside => "#5aa83f";
        public string Hint => null;
        public string Stats => $"best streak {R?.Combo?.Best ?? 0}";
        public IEnumerable<string> Pictures
        {
            get
            {
                yield return "Park/games/squeeze-sky"; yield return "Park/games/squeeze-clouds"; yield return "Park/games/squeeze-far"; yield return "Park/games/squeeze-trees"; yield return "Park/games/squeeze-fence"; yield return "Park/games/lawn";
                foreach (var st in STYLES) foreach (var sh in SHAPES) { yield return WallPic(st, sh, false); yield return WallPic(st, sh, true); }
            }
        }

        sealed class Wall { public double X; public string Shape, Style; public bool Gold, Done, Curtain, Twice; public int Piece, Fake = -1, Sneak; public string FakeTo; public double ShakeAt = -9, SwitchAt = -9, OpenAt = -9, Speed = 1, Hold; }
        sealed class Tuft { public double X, Y, K, H; public bool Front; public string Fl; }

        ParkRun R;
        readonly List<Wall> _walls = new List<Wall>();
        readonly List<Tuft> _tufts = new List<Tuft>();
        string _runner = "mittens", _shape = "normal", _lastShape;
        int _trainLeft; double _t, _speed = 340, _spawnIn, _pairNext, _shapeT = -9, _resolveT = -9, _sx = 1, _sy = 1, _vx, _vy, _freeze, _bonkSquash, _scroll, _run, _dizzyAt = -9, _crashAt = -1;
        Wall _popWall, _blinkWall;
        int _passed, _spawned;
        // (the user, 2026-12-15: the counter is the gates squeezed through, with a gate's icon)
        public long Counter => _passed;
        public string CounterIcon => "gate";
        bool _behind; double _depth = 1;
        // the runner: a live creature (the user, 2026-12-14: "the animations are not good"): its own running gait (HouseWalk,
        // run mode), posed for each shape through the rig's ext channels, sized to RunH by its body box (ParkRigBoxes)
        const double RunH = 140;
        RigSlot _rig; (double x, double y, double w, double h) _bx = (0, 0, 100, 100); double _rk = 1.4, _spin = 50, _wk;
        readonly HouseWalk.State _gs = new HouseWalk.State { Run = true };
        readonly Dictionary<string, double> _E = new Dictionary<string, double>(), _sent = new Dictionary<string, double>();
        readonly List<string> _keys = new List<string>();
        string _mv = "idle"; double _pdt;   // (1 out front; a little smaller while it's in a hole: further away)
        // the swipe
        bool _down; double _dx0, _dy0; bool _swiped;

        public SqueezeGame()
        {
            var r = new Random(7);
            for (int i = 0; i < 16; i++)
            {
                bool front = i < 7;
                _tufts.Add(new Tuft
                {
                    Front = front, H = front ? 28 + r.NextDouble() * 12 : 14 + r.NextDouble() * 8, X = r.NextDouble() * 1560 - 140,
                    Y = front ? 650 + r.NextDouble() * 50 : 420 + r.NextDouble() * 140, K = front ? 1.15 : 0.55,
                    Fl = r.NextDouble() < 0.4 ? new[] { "#ff8fbf", "#fff07a", "#ffffff", "#b9a2ff" }[r.Next(4)] : null,
                });
            }
        }

        public void Demo(ParkRun run) { R = run; Reset(); Runner("mittens"); var w = Spawn("tall", "hedge", false); w.X = 900; }
        /// <summary>(tests) the runner every run (null: a random upright one).</summary>
        public static string TestRunner;
        void Runner(string key)
        {
            _runner = key; _bx = ParkRigBoxes.Of(key); _rk = RunH / _bx.h;
            _rig = new RigSlot { Key = key, Later = true }; _sent.Clear(); _E.Clear(); _mv = "idle"; _rig.SetExt(_sent);
        }
        public void Begin(ParkRun run)
        {
            R = run; Reset();
            // an upright squishy runs best
            var up = new List<string>(); foreach (var k in ParkRoster.Keys) { var b = ParkRigBoxes.Of(k); double hw = b.h / Math.Max(1, b.w); if (hw > 0.9 && hw < 1.6) up.Add(k); }
            Runner(TestRunner ?? (up.Count > 0 ? R.Pick(up) : "mittens"));
            _in = 0;
        }
        void Reset()
        {
            _walls.Clear(); _t = 0; _speed = 340; _spawnIn = FIRST; _in = 1; _pairNext = 0; _trainLeft = 0; _passed = 0; _spawned = 0; _coins = 0; _gold = 0; R.Combo = new ParkCombo(new[] { 5, 10, 20 }, new[] { 2, 4, 8 }, 10);   // (walls come quicker than hugs or guesses)
            _shape = "normal"; _lastShape = null; _shapeT = -9; _resolveT = -9; _sx = 1; _sy = 1; _vx = 0; _vy = 0; _freeze = 0; _crashAt = -1; _peeled = false; _landed = false;
            _popWall = null; _blinkWall = null; _behind = false; _depth = 1; _bonkSquash = 0; _scroll = 0; _run = 0;
        }

        // ---- moves
        void SetShape(string s)
        {
            if (R.Over || _freeze > 0 || !R.Playing) return;
            // (the same move again: held a while longer)
            if (_shape == s && s != "normal") { _vx -= 1.5; _vy += 1.5; _shapeT = _t; return; }
            _shape = s; _shapeT = _t;
            // a little anticipation: a squash the other way before it springs into shape
            var (tx, ty) = Shape(s); _vx += (tx - _sx) * -4; _vy += (ty - _sy) * -4;
            if (s != "normal") R.Burst("dot", Rx, GY - 60, 7, 80, 16, Col(s), 20);   // (a puff in the hole's colour)
            R.Sfx(s == "tall" ? "swipe" : s == "flat" ? "sd_squeak" : "fs_pop", s == "tall" ? 1.2 : s == "flat" ? 0.8 : 1.3, 0.6);
        }

        Wall Spawn(string shape = null, string style = null, bool? gold = null, bool? fake = null)
        {
            int n = _spawned++;
            if (shape == null)
            {
                var opts = new List<string>(); foreach (var s in SHAPES) if (_lastShape == null || s != _lastShape || R.Chance(0.35)) opts.Add(s);
                shape = R.Pick(opts);
            }
            _lastShape = shape;
            style ??= STYLES[n % 3 == 0 ? R.RandI(0, 2) : (n + R.RandI(0, 1)) % 3];
            bool g = gold ?? (n >= 8 && R.Chance(0.13));
            int piece = 0; while (_walls.Exists(q => q.Piece == piece)) piece++;
            var w = new Wall { X = SPAWN_X, Shape = shape, Style = style, Gold = g, Piece = piece };
            bool fk = fake ?? (R.Level >= FakeLevel && R.Chance(R.At(0.15, 0.45)));
            if (fk) { w.Fake = 0; var o = new List<string>(SHAPES); o.Remove(shape); w.FakeTo = R.Pick(o); w.Twice = R.Level >= TwiceLevel && R.Chance(0.4); }
            else if (R.Level >= CurtainLevel && R.Chance(Pace(0.25, 0.45, 6))) w.Curtain = true;
            else if (R.Level >= SneakLevel && R.Chance(0.2)) w.Sneak = 1;
            else if (R.Level >= RushLevel && _trainLeft == 0 && R.Chance(0.35)) { w.Speed = 1.6; R.Sfx("swipe", 0.6, 0.6); }
            _walls.Add(w);
            return w;
        }

        void Resolve(Wall w)
        {
            w.Done = true; _resolveT = _t;
            bool ok = _shape == w.Shape;
            double headY = GY - 170 * Shape(_shape).sy - 10;
            if (ok)
            {
                _passed++;
                bool late = _t - _shapeT < 0.4;
                int got = w.Gold ? 2 * WallCoins : WallCoins; if (w.Gold) _gold++;
                _coins += got; R.AddRaw(1);   // (the score is the walls)
                R.Sfx("st_cushion", R.Rand(0.95, 1.15));
                // (2026-12-14, the user: "it doesn't go through the doors") it steps into the hole now, framed by it, and stays
                // behind that wall until the wall has gone by: seen through the hole, then hidden by the fence, then out the
                // other side (it was behind it only a moment at the wall's middle, in front of the fence before and after)
                _behind = true; _vx -= 2.2; _vy -= 2.2;
                _popWall = w;
                R.Float(w.Gold ? GotGold : Got, RX, headY - 20, w.Gold ? "#b86200" : Ink(w.Shape));
                if (w.Gold) { R.Float("GOLDEN!", 640, 250, "#b86200", true); R.Sfx("coin"); R.Burst("star", RX, GY - 120, 10, 120); }
                else if (late) R.Float("Close one!", RX + 60, headY - 92, "#45107a");
                R.ComboHit(RX, headY, _coins);
                R.Success();
            }
            else
            {
                R.Combo.Miss();
                R.Sfx("bonk"); R.Sfx("st_ouch", 1, 0.6);
                _freeze = 0.8; _vx += 9; _vy -= 7; _shape = "normal"; _shapeT = _t; _bonkSquash = 0.55;
                R.Burst("star", RX + 40, GY - 90, 6, 90);
                R.Float("BONK!", RX + 20, GY - 220, "#c0392b", true);
                w.ShakeAt = R.Clock; _dizzyAt = R.Clock;
                _blinkWall = w;
                R.Hurt();
                // the last heart (the user, 2026-12-14): it smashes into the wall instead, flat against it, then peels
                // off and sits there dizzy, a halo of stars round its head (Crash; the results card waits: EndMs)
                if (R.Over)
                {
                    _crashAt = _t; _spin = 180; _freeze = 0; _bonkSquash = 0; _vx = -6; _vy = 6; _dizzyAt = -9; _blinkWall = null;
                    R.Floats.RemoveAt(R.Floats.Count - 1);
                    R.Float("SPLAT!", RX + 30, GY - 250, "#c0392b", true);
                    R.Sfx("sd_squeak", 0.6, 0.8);
                }
            }
        }

        static readonly string Got = "+" + WallCoins + " coins", GotGold = "+" + 2 * WallCoins + " coins";
        /// <summary>The last wall was passed (it hops and smiles).</summary>
        bool Clean => R?.Combo != null && R.Combo.N > 0;

        /// <summary>The last bonk: flat against the wall this long (s), then it peels off and sits dizzy.</summary>
        const double SplatS = 0.95;
        bool _peeled, _landed;
        // the peel off the wall: how long its hop back takes, and how far back it lands (px, in front of the wall's hole)
        // (the rig's box reaches a little below its feet: drawn this much lower, its feet are on the ground - level with
        // the walls' feet, on its shadow)
        const double FootDrop = 8;
        const double PeelS = 0.6, LandX = -215;
        public double EndMs => 2900;

        public void Step(double dt)
        {
            _t += dt;
            double move = 0;
            if (_freeze > 0) _freeze -= dt; else move = _speed * dt;
            if (_crashAt >= 0) move = 0;   // (the world stops on the last bonk)
            if (R.Playing && !R.Over && _freeze <= 0)
            {
                _spawnIn -= dt;
                if (_spawnIn <= 0)
                {
                    Spawn();
                    double gap = Pace(2.4, 1.2), close = Math.Max(0.9, (PW + 60) / _speed + 0.45);
                    // a wall train: three close together (level 15), then a breather
                    if (_trainLeft > 0) { _trainLeft--; _spawnIn = _trainLeft > 0 ? close : gap + 0.4; }
                    else if (R.Level >= TrainLevel && _pairNext == 0 && R.Chance(0.18)) { _trainLeft = 2; _spawnIn = close; }
                    else if (R.Level >= PairLevel && _pairNext == 0 && R.Chance(R.At(0.15, 0.5))) { _spawnIn = close; _pairNext = gap; }
                    else if (_pairNext > 0) { _spawnIn = _pairNext; _pairNext = 0; }
                    else _spawnIn = gap;
                }
            }
            _scroll += move;
            if (_in < 1 && (_rig == null || _rig.Mounted >= 0 || _t > 0.5)) _in = Math.Min(1, _in + dt / InS);
            Wall ahead = null;
            foreach (var w in _walls)
            {
                // its own speed: a rusher's 1.6; a sneaky wall stops short (shivering), then dashes in
                double k = w.Speed;
                if (w.Hold > 0 && move > 0) { w.Hold -= dt; k = 0; if (w.Hold <= 0) { w.Speed = 1.5; R.Sfx("swipe", 0.7, 0.6); } }
                w.X -= move * k;
                // (never closer than a gap to the wall in front: one held back keeps the next back too)
                if (ahead != null && w.X < ahead.X + PW + 50) w.X = ahead.X + PW + 50;
                ahead = w;
                double tta = (w.X - RX) / (_speed * Math.Max(1, w.Speed));
                if (w.Sneak == 1 && !w.Done && w.X <= SEEN && tta < 1.7) { w.Sneak = 2; w.Hold = 0.65; w.ShakeAt = R.Clock; R.Sfx("sd_count", 0.9, 0.5); R.Float("Wait for it...", w.X, TOPY + 60, "#45107a"); }
                if (w.Curtain && !w.Done && w.OpenAt < 0 && tta < 1.2) { w.OpenAt = R.Clock; R.Sfx("swipe", 0.8, 0.5); }
                if (w.Fake >= 0 && !w.Done && w.X <= SEEN)
                {
                    // (a double switch: its first at 1.6 s, then a fake-out again, its last as any)
                    double sw = w.Twice ? 1.6 : R.Level >= LateLevel ? 0.9 : 1.15;
                    if (w.Fake == 0 && tta < sw + 0.3) { w.Fake = 1; R.Sfx("sd_count", 1.4, 0.5); }
                    else if (w.Fake == 1 && tta < sw)
                    {
                        w.Fake = 2; w.Shape = w.FakeTo; w.SwitchAt = R.Clock;
                        R.Sfx("fs_pop"); R.Burst("dot", w.X, GY - 80, 10, 80, 22, Col(w.Shape));
                        R.Float(w.Twice ? "Switch..." : "Switch!", w.X, TOPY + 60, "#45107a");
                        if (w.Twice) { w.Twice = false; w.Fake = 0; var o = new List<string>(SHAPES); o.Remove(w.Shape); w.FakeTo = R.Pick(o); }
                    }
                }
                // (met when the hole's left edge reaches the runner's: it's framed by the hole then, so it steps in unseen)
                if (!w.Done && w.X <= RX + HoleW(w.Shape) / 2 - BodyW() * Shape(w.Shape).sx / 2 - 4 && !R.Over) Resolve(w);
            }
            _walls.RemoveAll(w => w.X < -PW - 140);
            if (_blinkWall != null && _blinkWall.X + PW / 2 < RX - 80) _blinkWall = null;
            if (_popWall != null)
            {
                // out the other side once the wall's right edge is past it
                if (_popWall.X + PW / 2 < RX - BodyW() * _sx / 2 - 6)
                {
                    _behind = false; _popWall = null;
                    if (_shapeT <= _resolveT) _shape = "normal";
                    _vx += 3; _vy += 3;
                    R.Burst("spark", RX - 20, GY - 80, 7, 80);
                }
            }
            if (_freeze > 0 && _freeze < 0.25 && _shapeT <= _resolveT) _shape = "normal";
            // (the user, 2026-12-14) a move holds only HoldS, then it springs back to its own size (not while it's in a
            // hole: it keeps the shape until it's out the other side), so a move must be timed to the wall
            if (_shape != "normal" && _popWall == null && _freeze <= 0 && _t - _shapeT > HoldS)
            {
                _shape = "normal"; _vx += 2; _vy += 2;
                R.Sfx("fs_pop", 0.8, 0.4);
            }
            _speed = Pace(340, 780) + 120 * Math.Max(0, Math.Min(1, (R.Level - 11 + Math.Min(1, (double)R.Progress / PerLevel)) / 8));
            foreach (var tf in _tufts) { tf.X -= move * tf.K; if (tf.X < -200) tf.X += 1620; }
            // the runner: a spring toward its shape
            var (tx, ty) = Shape(_shape);
            if (_bonkSquash > 0) { tx = 1.45; ty = 0.62; _bonkSquash -= dt; }
            if (_crashAt >= 0)
            {
                double cu = _t - _crashAt;
                // flat against the wall, then peeling off (a pop), back to itself
                if (cu < SplatS) { tx = 1.85; ty = 0.62; }   // (smeared flat on the wall, face and body pressed into it: seen from behind)
                else if (_peeled == false) { _peeled = true; _vx += 4; _vy -= 6; R.Sfx("fs_pop", 0.7, 0.7); R.Burst("dot", RX + 20, GY - 90, 8, 70, 14, "#ffffff", 10); }
                // it lands on the grass in front of the wall: a thump, a squash, a puff of dust (the user: "he does not land on
                // the ground after he stops being stuck in the wall")
                if (cu >= SplatS + PeelS && !_landed) { _landed = true; _vx += 5; _vy -= 7; R.Sfx("sd_hop", 0.6, 0.8); R.Burst("dot", RX + LandX, GY - 6, 10, 90, 16, "#efe3c4", 18); }
            }
            const double K = 320, D = 15;
            double st = Math.Min(dt, 1 / 30.0);
            for (double left = dt; left > 1e-6; left -= st)
            {
                double h = Math.Min(st, left);
                _vx += (K * (tx - _sx) - D * _vx) * h; _vy += (K * (ty - _sy) - D * _vy) * h;
                _sx += _vx * h; _sy += _vy * h;
            }
            _run += dt * (_freeze > 0 ? 0 : 6 + _speed / 90);
            _depth += ((_behind ? 0.92 : 1) - _depth) * Math.Min(1, dt * 14);
            _pdt = dt;
        }

        // ---- touches: swipe up / down, tap
        public void Down(double x, double y) { _down = true; _swiped = false; _dx0 = x; _dy0 = y; }
        public void Move(double x, double y)
        {
            if (!_down || _swiped) return;
            double dy = y - _dy0;
            if (Math.Abs(dy) > 40 && Math.Abs(dy) > Math.Abs(x - _dx0) * 0.7) { _swiped = true; SetShape(dy < 0 ? "tall" : "flat"); }
        }
        public void Up(double x, double y)
        {
            if (!_down) return;
            _down = false;
            if (_swiped) return;
            double dy = y - _dy0;
            if (Math.Abs(dy) > 40) SetShape(dy < 0 ? "tall" : "flat"); else SetShape("tiny");
        }
        public void Key(string k)
        {
            if (k == "up") SetShape("tall"); else if (k == "down") SetShape("flat"); else if (k == "space" || k == "right") SetShape("tiny");
        }

        // ---- drawing
        static string TuftSvg(bool front, string fl)
        {
            string c1 = front ? "#7cc25a" : "#86c766";
            return $"<path d=\"M2 20 Q6 8 4 2 Q9 10 10 20 M9 20 Q13 4 14 0 Q16 8 17 20 M16 20 Q20 9 25 4 Q22 12 23 20\" fill=\"{c1}\" stroke=\"#4f9a3a\" stroke-width=\"1.2\" stroke-linejoin=\"round\"/>" + (fl != null ? $"<circle cx=\"14\" cy=\"2\" r=\"3.4\" fill=\"{fl}\" stroke=\"#fff\" stroke-width=\"1\"/>" : "");
        }

        public void Draw(ParkCanvas c)
        {
            double t = R.Clock;
            // the yard behind: Squish Stack's look (2026-12-14, YARD_SCENERY.md: the yard games' YG.yard), in layers that slide
            // past at their own speeds, the further the slower (2026-12-24, the user: "the trees and fence in the background are
            // not moving at all, neither are the clouds"): pictures drawn ahead (squeeze-yard.mjs), only moved here. The clouds
            // drift on their own too
            c.Img("sky", "Park/games/squeeze-sky", 1561, 400, ParkCanvas.At(-140, 0));
            Strip(c, "clouds", "Park/games/squeeze-clouds", 0, 180, _scroll * 0.05 + t * 14);
            Strip(c, "far", "Park/games/squeeze-far", 220, 180, _scroll * 0.16);
            Strip(c, "trees", "Park/games/squeeze-trees", 80, 320, _scroll * 0.4);
            Strip(c, "fence", "Park/games/squeeze-fence", 280, 120, _scroll * 0.6);
            c.Img("lawn", "Park/games/lawn", 1880, 328, ParkCanvas.At(-140 - (_scroll % STRIPE), LAWN_Y));
            for (int i = 0; i < _tufts.Count; i++) { var tf = _tufts[i]; if (!tf.Front) DrawTuft(c, i, tf); }
            // in a hole: behind that wall, in front of the others
            foreach (var w in _walls) if (w != _popWall) DrawWall(c, w, t);
            DrawRunner(c, t);
            if (_popWall != null) DrawWall(c, _popWall, t);
            for (int i = 0; i < _tufts.Count; i++) { var tf = _tufts[i]; if (tf.Front) DrawTuft(c, i, tf); }
            // how to move
            if (ParkCanvas.Poster) return;
            double lx = 1258;
            for (int i = 2; i >= 0; i--)
            {
                string sh = SHAPES[i], word = sh == "tall" ? "Swipe up" : sh == "flat" ? "Swipe down" : "Tap";
                double w = 50 + ParkArt.Width(word, 15, ParkArt.Nun);
                lx -= w;
                c.Ui(ParkCanvas.N("lg", i), ParkCanvas.K("sqlegend", sh), w, 40, (sh, word, w), (s, st) =>
                {
                    var (sh, word, w) = st;
                    s.Box(0, 0, (float)w, 40, new Ui.BoxStyle { Background = "rgba(255,255,255,0.88)", Radius = 999, BorderWidth = 3, BorderColor = Col(sh) });
                    s.Raw($"<g transform=\"translate(7 7) scale(1.08)\">{Glyph(sh, Ink(sh))}</g>");
                    s.Text(word, 38, 11, ParkArt.Text(15, ParkArt.Ink, ParkArt.Nun));
                    return s;
                }, ParkCanvas.At(lx, 660), 1, 3);
                lx -= 8;
            }
        }
        // a layer of the yard, `off` units along: its picture comes round every REPEAT units and is 4 longer (squeeze-yard.mjs),
        // a second one after it as the first runs out
        const double REPEAT = 1620;
        static void Strip(ParkCanvas c, string id, string pic, double y, double h, double off)
        {
            double x = ParkCanvas.X0 - off % REPEAT;
            c.Img(id, pic, REPEAT + 4, h, ParkCanvas.At(x, y));
            if (x + REPEAT < ParkCanvas.X1) c.Img(ParkCanvas.N(id, 2), pic, REPEAT + 4, h, ParkCanvas.At(x + REPEAT, y));
        }

        void DrawTuft(ParkCanvas c, int i, Tuft tf)
        {
            string key = ParkCanvas.K("sqtuft", tf.Front, tf.Fl ?? "");
            c.Svg(ParkCanvas.N("tf", i), key, 28, 20, tf, f => TuftSvg(f.Front, f.Fl), Affine.Translate(tf.X, tf.Y - tf.H) * Affine.ScaleBy(tf.H / 20, tf.H / 20), 1, 2);
        }

        void DrawWall(ParkCanvas c, Wall w, double t)
        {
            string id = ParkCanvas.N("w", w.Piece);
            double su = (t - w.ShakeAt) / 0.35, sh = su >= 0 && su < 1 ? Math.Sin(su * Math.PI * 4) * 8 * (1 - su) : 0;
            if (w.Hold > 0) sh += Math.Sin(t * 70) * 4;   // (a sneaky wall shivers while it waits)
            var at = Affine.Translate(w.X - PW / 2 + sh, TOPY);
            // a rusher's speed lines, trailing behind it
            if (w.Speed > 1.55 && !w.Done)
                c.Svg(ParkCanvas.N(id, "sp"), "sqspeed", 120, 300, () => "<g stroke-linecap=\"round\"><g stroke=\"#5a3a18\" stroke-opacity=\".45\" stroke-width=\"14\"><path d=\"M10 40 H110\"/><path d=\"M30 120 H120\"/><path d=\"M0 200 H90\"/><path d=\"M40 270 H110\"/></g><g stroke=\"#ffffff\" stroke-width=\"8\"><path d=\"M10 40 H110\"/><path d=\"M30 120 H120\"/><path d=\"M0 200 H90\"/><path d=\"M40 270 H110\"/></g></g>",
                    at * Affine.Translate(PW + 6 + 10 * Math.Sin(t * 30 + w.Piece), 40), 0.9, 6);
            // the wall picture keeps its first hole: a fake-out's switch swaps the picture
            c.Img(id, WallPic(w.Style, w.Shape, w.Gold), PW + 40, WH + 50, at * Affine.Translate(-20, -20));
            if (w.Gold)
            {
                double u = (t * 0.7 + w.Piece * 0.3) % 1, sx = -60 + u * 400;
                if (sx > 0 && sx < PW - 70) c.Svg(ParkCanvas.N(id, "sh"), "sqshine", 70, WH, "<path d=\"M30 0 H70 L40 " + WH + " H0 Z\" fill=\"#fff\" fill-opacity=\".4\"/>", at * Affine.Translate(sx, 0), Math.Min(1, Math.Min(sx / 60, (PW - 70 - sx) / 60)), 0);
            }
            // a curtain over a hidden hole (level 7): the hole's whole area, the same for every shape so it gives nothing away;
            // it rolls up when the wall is close (0.35 s) and the rim and the badge show then
            double cu = w.Curtain ? (w.OpenAt < 0 ? 0 : (t - w.OpenAt) / 0.35) : 1, show = ParkRun.Clamp(cu, 0, 1);
            if (cu < 1)
            {
                double e = cu * cu * (3 - 2 * cu), wob = cu <= 0 ? Math.Sin(t * 5 + w.Piece) * 0.015 : 0;
                c.Svg(ParkCanvas.N(id, "cu"), "sqcurtain", 284, 318, CurtainSvg, at * Affine.Translate(28, Gy - 316) * Affine.ScaleBy(1 + wob, Math.Max(0.04, 1 - e)), 1, 4);
                if (cu <= 0 && ParkCanvas.Poster) return;
                if (cu <= 0)
                {
                    double qk = 1 + 0.1 * (0.5 - 0.5 * Math.Cos(t * Math.PI * 2));
                    c.Ui(ParkCanvas.N(id, "q"), "sqquest", 70, 70, 0, (sv, _) =>
                    {
                        sv.Raw("<circle cx=\"35\" cy=\"35\" r=\"30\" fill=\"#fff\" stroke=\"#7a3fc4\" stroke-width=\"5\"/>");
                        sv.Text("?", (float)(35 - ParkArt.Width("?", 40) / 2), 15, ParkArt.Text(40, "#5a2a9a"));
                        return sv;
                    }, at * ParkCanvas.Mid(170, Gy - 360, 70, 70, qk), 1, 4);
                    return;
                }
            }
            // the rim, coloured by the move it needs (wobbling on a fake-out)
            string shape = w.Shape;
            var rim = Affine.Identity;
            if (w.Fake == 1) { double v = Math.Sin(t * Math.PI * 2 / 0.12); rim = Affine.Translate(170, Gy) * Affine.Rotate(4 * v) * Affine.ScaleBy(1 + 0.06 * v, 1 - 0.06 * v) * Affine.Translate(-170, -Gy); }
            double pu = (t - w.SwitchAt) / 0.3; if (pu >= 0 && pu < 1) { double k = 1 + 0.25 * Math.Sin(pu * Math.PI); rim = Affine.Translate(170, Gy) * Affine.ScaleBy(k, k) * Affine.Translate(-170, -Gy); }
            c.Svg(ParkCanvas.N(id, "r"), ParkCanvas.K("sqrim", shape), PW, WH, shape, shape => $"<path d=\"{Hole(shape)}\" fill=\"none\" stroke=\"#1e140a\" stroke-opacity=\".28\" stroke-width=\"14\"/><path d=\"{Hole(shape)}\" fill=\"none\" stroke=\"{Col(shape)}\" stroke-width=\"6\" stroke-linejoin=\"round\"/><path d=\"{Hole(shape)}\" fill=\"none\" stroke=\"#fff\" stroke-width=\"2\" stroke-dasharray=\"7 7\" stroke-opacity=\".9\"/>", at * rim, show, 10);
            double bk = 1 + 0.12 * (0.5 - 0.5 * Math.Cos(t * Math.PI * 2));
            if (!ParkCanvas.Poster) c.Svg(ParkCanvas.N(id, "b"), ParkCanvas.K("sqbadge", shape), 70, 70, shape, shape => $"<circle cx=\"35\" cy=\"35\" r=\"30\" fill=\"#fff\" stroke=\"{Col(shape)}\" stroke-width=\"5\"/><g transform=\"translate(19 19) scale(1.333)\">{Glyph(shape, Ink(shape))}</g>", at * ParkCanvas.Mid(170, HoleTop(shape) - 44, 70, 70, bk * (0.6 + 0.4 * show)), show, 4);
        }
        // a theatre curtain: a gold rod, purple drapes in folds, a scalloped hem, a tie of gold rope (284 x 318)
        static string CurtainSvg()
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("<defs><linearGradient id=\"cuf\" x1=\"0\" x2=\"1\"><stop offset=\"0\" stop-color=\"#6b2fb0\"/><stop offset=\".25\" stop-color=\"#9a5ce0\"/><stop offset=\".5\" stop-color=\"#6b2fb0\"/><stop offset=\".75\" stop-color=\"#9a5ce0\"/><stop offset=\"1\" stop-color=\"#6b2fb0\"/></linearGradient></defs>");
            // the drapes: eight folds, each a gradient strip, the hem scalloped
            var d = new System.Text.StringBuilder("M8 14 H276 V300");
            for (int i = 8; i > 0; i--) { double x1 = 8 + 33.5 * i, x0 = x1 - 33.5; d.Append($" Q{x1 - 16.75:0.##} 320 {x0:0.##} 300"); }
            d.Append(" Z");
            sb.Append($"<path d=\"{d}\" fill=\"#7a3fc4\" stroke=\"#3d1670\" stroke-width=\"4\" stroke-linejoin=\"round\"/>");
            for (int i = 0; i < 8; i++) sb.Append($"<rect x=\"{10 + 33.5 * i:0.##}\" y=\"16\" width=\"31\" height=\"284\" fill=\"url(#cuf)\" opacity=\".85\"/>");
            sb.Append("<path d=\"M8 30 H276\" stroke=\"#3d1670\" stroke-opacity=\".35\" stroke-width=\"3\"/>");
            // the valance and the rod
            sb.Append("<path d=\"M4 10 H280 V40 Q262 54 244 40 Q226 54 208 40 Q190 54 172 40 Q154 54 136 40 Q118 54 100 40 Q82 54 64 40 Q46 54 28 40 Q16 50 4 40 Z\" fill=\"#5a2a9a\" stroke=\"#3d1670\" stroke-width=\"3\" stroke-linejoin=\"round\"/>");
            sb.Append("<rect x=\"0\" y=\"2\" width=\"284\" height=\"12\" rx=\"6\" fill=\"#f2c14e\" stroke=\"#9c6a00\" stroke-width=\"3\"/>");
            sb.Append("<path d=\"M8 42 Q142 62 276 42\" fill=\"none\" stroke=\"#f2c14e\" stroke-width=\"3\" stroke-dasharray=\"2 5\" stroke-linecap=\"round\"/>");
            return sb.ToString();
        }

        void DrawRunner(ParkCanvas c, double t)
        {
            bool frozen = _freeze > 0; double rx = Rx;
            double lean = frozen ? 0 : 4, kb = 0, lift = 0, sx = _sx, sy = _sy;
            // a happy hop through each hole; knocked back, tilting, after a bonk
            if (!frozen && _popWall == null && Clean) { var hp = ParkArt.Hop((_t - _resolveT) / 0.42, 22); lift += hp.lift; sx *= 1 + hp.sq; sy *= 1 - hp.sq; }
            if (frozen) { double q = _freeze / 0.8; kb = -26 * q * q; lean = -16 * q + Math.Sin((1 - q) * 18) * 5 * q; }
            if (_crashAt >= 0)
            {
                // the last bonk: a shove into the wall, stuck there (a jiggle), peeled off with a little hop back, then
                // swaying where it sat down, dizzy
                double cu = _t - _crashAt;
                lean = 0;
                // (stuck up on the wall where it hit, not sliding: the user, "he is dripping down")
                if (cu < 0.12) { kb = 14 * cu / 0.12; lift = 50 * cu / 0.12; }
                else if (cu < SplatS) { kb = 14 + Math.Sin(cu * 40) * 2 * (1 - cu / SplatS); lift = 50; }
                else
                {
                    // (a hop back off the wall that comes down on the ground: lift reaches 0 as it lands, well clear of the hole)
                    double pu = Math.Min(1, (cu - SplatS) / PeelS), e = 1 - (1 - pu) * (1 - pu);
                    kb = 14 + (LandX - 14) * e; lift = 50 * (1 - pu) + 4 * 45 * pu * (1 - pu);
                    lean = -10 * Math.Sin(pu * Math.PI) + (pu >= 1 ? 7 * Math.Sin((cu - SplatS - PeelS) * 3.2) : 0);
                }
            }
            // (its shadow after the crash moves it: it follows it back and the squishy comes down on it)
            c.Svg("rsh", "sqrsh", 120, 22, () => ParkArt.Shadow(120, 22, "rgba(40,80,20,0.30)"), ParkCanvas.Mid(rx + kb, GY + 10 - 11 + 11, 120, 22) * Affine.Translate(60, 11) * Affine.ScaleBy(Math.Max(0.35, _sx) * Math.Max(0.3, 1 - lift / 60), 1) * Affine.Translate(-60, -11), 1, 0);
            // its smear on the wall where it hit, fading once it's peeled off
            if (_crashAt >= 0)
            {
                double cu = _t - _crashAt, grow = Math.Min(1, cu / 0.12);
                double fade = cu < SplatS + 0.3 ? 1 : Math.Max(0.35, 1 - (cu - SplatS - 0.3) / 1.2);
                double sw = _bx.w * _rk * 1.7, top = GY - 50 - _bx.h * _rk * 0.62 / 2 - 60;   // (its middle where the body hit)
                c.Svg("smear", "sqsmear", 200, 200, () => "<g fill=\"#5a3a18\" fill-opacity=\".22\"><ellipse cx=\"100\" cy=\"60\" rx=\"92\" ry=\"52\"/><circle cx=\"14\" cy=\"30\" r=\"9\"/><circle cx=\"186\" cy=\"44\" r=\"7\"/><circle cx=\"40\" cy=\"4\" r=\"5\"/><circle cx=\"168\" cy=\"6\" r=\"6\"/></g>",
                    Affine.Translate(rx + 14, top) * Affine.ScaleBy(sw / 200 * grow, 1) * Affine.Translate(-100, 0), 0.9 * fade, 4);
            }
            bool blink = _blinkWall != null && ((int)(t / 0.07) % 2 == 1);
            // how long the shape still holds: a little bar in its colour under it, emptying (20 steps)
            if (_shape != "normal" && _popWall == null && !frozen && !ParkCanvas.Poster)
            {
                double left = ParkRun.Clamp(1 - (_t - _shapeT) / HoldS, 0, 1);
                int st = (int)Math.Ceiling(left * 20);
                string col = Col(_shape);
                c.Svg("hold", ParkCanvas.K("sqhold", _shape, st), 84, 14, (st, col), q => $"<rect x=\"1\" y=\"1\" width=\"82\" height=\"12\" rx=\"6\" fill=\"#ffffff\" fill-opacity=\".85\" stroke=\"#1e140a\" stroke-opacity=\".25\" stroke-width=\"2\"/><rect x=\"3\" y=\"3\" width=\"{q.st * 3.9:0.#}\" height=\"8\" rx=\"4\" fill=\"{q.col}\"/>", ParkCanvas.At(rx - 42, GY + 26), 1, 2);
            }
            Pose(t, frozen);
            double k = _rk * _depth;
            if (_rig != null)
                c.Rig("run", _rig, 100 * _rk * 1.15, Affine.Translate(rx + kb, GY + FootDrop - lift) * Affine.Rotate(lean) * Affine.ScaleBy(sx * k, sy * k) * Affine.Translate(-(_bx.x + _bx.w / 2), -(_bx.y + _bx.h)), blink ? 0.35 : 1);
            // the last bonk's halo: a gold ring over its head and four stars going round it
            if (_crashAt >= 0 && _t - _crashAt > SplatS + 0.25)
            {
                double hu = Math.Min(1, (_t - _crashAt - SplatS - 0.25) / 0.3);
                double hx = rx + kb + Math.Sin(lean * Math.PI / 180) * _bx.h * k * sy, hy = GY + FootDrop - lift - _bx.h * k * sy - 14;
                c.Svg("halo", "sqhalo", 110, 34, () => "<ellipse cx=\"55\" cy=\"17\" rx=\"48\" ry=\"12\" fill=\"none\" stroke=\"#b86200\" stroke-opacity=\".35\" stroke-width=\"9\"/><ellipse cx=\"55\" cy=\"17\" rx=\"48\" ry=\"12\" fill=\"none\" stroke=\"#ffd23a\" stroke-width=\"5\"/>", ParkCanvas.Mid(hx, hy, 110, 34, 0.6 + 0.4 * hu), hu, 2);
                for (int i = 0; i < 4; i++)
                {
                    double a = t * 3.4 + i * Math.PI / 2, d = 0.75 + 0.25 * Math.Sin(a);
                    c.Svg(ParkCanvas.N("hs", i), "sqstar", 30, 30, () => "<g transform=\"scale(1.25)\">" + ParkIcons.Star + "</g>", ParkCanvas.Mid(hx + Math.Cos(a) * 48, hy + Math.Sin(a) * 12, 30, 30, d), hu, 2);
                }
            }
            // dizzy stars round its head after a bonk
            double du = (t - _dizzyAt) / 1.1;
            if (du >= 0 && du < 1)
                for (int i = 0; i < 3; i++)
                {
                    double a = (t / 0.9 + i / 3.0) * Math.PI * 2;
                    c.Svg(ParkCanvas.N("dz", i), "sqstar", 30, 30, () => "<g transform=\"scale(1.25)\">" + ParkIcons.Star + "</g>", ParkCanvas.Mid(rx + Math.Cos(a) * 46, GY - RunH - 10 + Math.Sin(a) * 14, 30, 30), du > 0.8 ? (1 - du) / 0.2 : 1, 2);
                }
        }

        // ---- its live creature's pose: running (its own gait, in run mode), and each shape: tall on tiptoe with its paws
        // up and its eyes wide, flat squashed with its paws out, squinting, its mouth wide, tiny curled up with its eyes
        // shut; beaming through a hole, a shock and a frown on a bonk, teary after
        void Pose(double t, bool frozen)
        {
            if (_rig == null) return;
            var E = _E; double dt = _pdt;
            _keys.Clear(); _keys.AddRange(E.Keys); for (int i = 0; i < _keys.Count; i++) E[_keys[i]] = 0;
            bool running = !frozen && R != null && R.Playing && !R.Over;
            // its legs go as long as it moves; slower and shorter in a shape (tiptoes, a shuffle), none curled up
            double gw = !running ? 0 : _shape == "normal" ? 1 : _shape == "tall" ? 0.55 : _shape == "flat" ? 0.35 : 0.25;
            _wk += (gw - _wk) * Math.Min(1, dt * 10);
            // (turned the way it runs, its face still showing; nearly facing you in a shape, so its pose shows)
            double tgt = _crashAt >= 0 ? (_t - _crashAt < SplatS ? 180 : 16) : frozen ? 20 : _shape == "normal" ? 50 : 14;
            _spin += (tgt - _spin) * Math.Min(1, dt * 8);
            ParkRoster.Walk?.Step(_runner, _gs, E, _wk, dt, running ? 0.8 + _speed / 500 : 0, _spin);
            E["spin"] = _spin;
            // running: its paws pump with its steps, in the gait's own rhythm (the walk's swing is a stroll's ±12°; the user,
            // 2026-12-14: "their hands are static"), less as it goes into a shape
            if (_wk > 0.01) { double sw = Math.Sin(_gs.Ph), pump = _wk * (_shape == "normal" ? 1 : 0.4); Add(E, "armL", pump * (28 + 62 * sw)); Add(E, "armR", pump * (28 - 62 * sw)); }
            // the shape's pose, eased in with the spring's progress toward it
            var (tx, ty) = Shape(_shape);
            double into = _shape == "normal" ? 0 : ParkRun.Clamp(1 - (Math.Abs(_sx - tx) + Math.Abs(_sy - ty)) / 1.2, 0, 1);
            into = 0.35 + 0.65 * into;
            if (_shape == "tall") { Add(E, "armL", 150 * into); Add(E, "armR", 150 * into); Add(E, "wide", 0.5 * into); Add(E, "smile", 0.4); Add(E, "pitch", -0.15 * into); Add(E, "earL", -8 * into); Add(E, "earR", 8 * into); }
            else if (_shape == "flat") { Add(E, "armL", 75 * into); Add(E, "armR", 75 * into); Add(E, "close", 0.55 * into); Add(E, "mw", 0.6 * into); Add(E, "open", 0.25 * into); Add(E, "earL", 14 * into); Add(E, "earR", -14 * into); }
            else if (_shape == "tiny") { Add(E, "curl", 0.9 * into); Add(E, "close", 0.85 * into); Add(E, "armL", -20 * into); Add(E, "armR", -20 * into); Add(E, "smile", 0.2); }
            // (its own move: the rig keeps the paws by the shoulders in "idle", so the pump and the shapes' paws showed little)
            string mv = "park_run";
            if (_crashAt >= 0)
            {
                // squashed against the wall: eyes screwed shut, mouth squished; then dizzy: eyes open and rolling, a wobbly frown
                // (arms and legs flung out like a starfish, so they show round the pancake - the user, "his arms and legs streched abit
                // out so we can see thme". Mittens' short paws, on its own hand frame, also need its hands pulled out; the same pull
                // on the others (scaled by how wide their paws sit) made bunbun's arms noodles across the screen)
                if (_t - _crashAt < SplatS) { Add(E, "close", 0.9); Add(E, "mw", 0.5); Add(E, "open", 0.35); Add(E, "frown", 0.7); Add(E, "armL", 100); Add(E, "armR", 100); Add(E, "sit", 1); Add(E, "footL", -6); Add(E, "footR", -6); if (_runner == "mittens") { Add(E, "hLx", -14); Add(E, "hRx", 14); Add(E, "hLz", -10); Add(E, "hRz", -10); } }
                // (dizzy with its eyes open, the pupils rolling round: the user, "their eyes need to be open")
                else { Add(E, "wide", 0.35); Add(E, "lx", 0.9 * Math.Sin(t * 5)); Add(E, "ly", 0.7 * Math.Cos(t * 5)); Add(E, "open", 0.3); Add(E, "frown", 0.5); Add(E, "smile", -0.3); Add(E, "htilt", 8 * Math.Sin(t * 3.2)); }
            }
            else if (frozen)
            {
                // bonk: a shock, a frown, then teary
                double q = _freeze / 0.8;
                Add(E, "wide", q); Add(E, "open", 0.6 * q); Add(E, "frown", 0.9); Add(E, "smile", -0.6); Add(E, "teary", 1 - q);
            }
            else if (_t - _resolveT < 0.5 && Clean && _popWall == null) { Add(E, "hap", 1); Add(E, "smile", 0.8); }
            if (mv != _mv) { _mv = mv; _rig.Play(mv); }
            bool ch = false;
            foreach (var kv in E) { double v = Math.Round(kv.Value * 100) / 100; if (!_sent.TryGetValue(kv.Key, out var o) || Math.Abs(v - o) > 0.0049) { ch = true; break; } }
            if (ch) { _keys.Clear(); _keys.AddRange(E.Keys); foreach (var key in _keys) _sent[key] = Math.Round(E[key] * 100) / 100; _rig.SetExt(_sent); }
        }
        static void Add(Dictionary<string, double> e, string k, double v) => e[k] = (e.TryGetValue(k, out var o) ? o : 0) + v;

        // the runner's width (its body box at RunH high)
        double BodyW() => _bx.w * _rk;

        /// <summary>(tests) the walls' shapes and where they are.</summary>
        /// <summary>Its own pace: from easy to hard evenly over `over` levels (the level's walls easing it in, as ParkRun's).</summary>
        double Pace(double easy, double hard, double over = 10) => easy + (hard - easy) * Math.Min(1, ((R.Level - 1) + Math.Min(1, (double)R.Progress / PerLevel)) / over);
        public string Next { get { foreach (var w in _walls) if (!w.Done) return (w.Curtain && w.OpenAt < 0) || (w.X - RX) / (_speed * Math.Max(1, w.Speed)) > 0.75 ? null : w.Shape; return null; } }   // (the test player: as a wall comes close, a shape lasting HoldS)
    }
}
