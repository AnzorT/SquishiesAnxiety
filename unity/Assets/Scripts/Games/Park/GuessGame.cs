// Who's Squished? (prototypes/park-ideas/guess.html, GAMES.md 2): a squishy is stuck under the Squish-O-Matic's glass
// plate in the Crib's kitchen, dimmed under a spotlight, squashed out of shape. Tap its face among the four below (keys
// 1-4) before the glass lifts: the sooner, the more points. The glass lifts slowly and it puffs back into shape, so it
// gets easier to tell. A wrong guess, or the glass all the way up (TOO SLOW!), costs a heart.
// Levels: every 5 right answers. The twists come in one a level, as GAMES.md's start does: level 2 squeezed sideways,
// 3 spinning, 4 only its shadow, 5 peeking out from behind the curtains, 6 look-alike wrong answers; each new twist is
// the next squishy's, then they're mixed.
// The squished one is its live creature (the Crib's rig, 2026-12-13): startled as the glass comes down, squeezing its
// eyes shut and wriggling under it, spinning in 3D (the rig's own turn) on the spin twist, a black silhouette (its tint)
// for the shadow twist, beaming and jumping (the rig's happy move) when you get it, glum when you don't. The next
// round's creature is mounted ahead, hidden, in a second slot, so it's there the moment the glass falls. Plain C#.
using System;
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Games.Park
{
    public sealed class GuessGame : IParkGame, IParkCounted, IParkCounter, IParkLevelNews
    {
        const double BASE_Y = 460, H0 = 300;
        static readonly Dictionary<string, (string label, double mult, int level)> V = new Dictionary<string, (string, double, int)>
        {
            ["flat"] = ("Squashed flat!", 1, 1), ["side"] = ("Squeezed sideways!", 1.2, 2), ["spin"] = ("Spinning!", 1.4, 3),
            ["shadow"] = ("Only its shadow!", 1.5, 4), ["sliver"] = ("Peeking out!", 1.5, 5),
        };
        static readonly string[] ORDER = { "flat", "side", "spin", "shadow", "sliver" };
        public const int AlikeLevel = 6;

        public string Id => "guess";
        /// <summary>The guess's time left, 0..1 (1 between guesses): the top pill's bar.</summary>
        public double TimeLeft => _phase == "guess" && _cur != null && _cur.Opts.Length > 0 ? 1 - Math.Min(1, _t / _cur.Dur) : 1;
        public string Title => "Who's Squished?";
        public IList<string> How { get; } = new[]
        {
            "Someone is squashed under the glass. Who is it?",
            "Tap their face before the glass lifts. Each right guess wins 2 coins, 4 behind the curtains!",
            "A wrong guess or running out of time costs a heart. You have three.",
        };
        // (the user, 2026-12-13) no points: the counter is the coins won, 2 a right guess, 4 behind the curtains
        public string CountUnit => "coins";
        public long Counter => _right;
        public string CounterIcon => "right";
        public int CoinsFor(long count) => (int)Math.Min(int.MaxValue, count);
        public int MaxLevel => 0;
        public int PerLevel => 5;

        // what a level up changes, in words (no numbers: the user, 2026-12-20; the twists have their own cards)
        public IList<string> LevelNews(int level)
        {
            var o = new List<string>();
            o.Add("The glass lifts sooner: guess faster!");
            if (level > AlikeLevel) o.Add("More of the wrong faces look alike.");
            return o;
        }
        public string Unit => "right answers";
        public IList<ParkTwist> Twists { get; } = new[]
        {
            new ParkTwist(2, "Squeezed sideways", "The glass squeezes from the sides now: a tall, thin squishy!"),
            new ParkTwist(3, "Spinning!", "The squished one spins round and round under the glass."),
            new ParkTwist(4, "Only its shadow", "Lights off! All you see is its shadow."),
            new ParkTwist(5, "Peeking out", "The curtains are closed: only a sliver of it peeks out."),
            new ParkTwist(AlikeLevel, "Look-alikes", "The wrong answers look alike now: squishies of a similar colour."),
            new ParkTwist(FlatLevel, "Flatter!", "Squashed flatter than ever, and the glass waits longer before it lifts."),
            new ParkTwist(ComboLevel, "Double trouble", "Two twists at once: a spinning shadow, a sideways squeeze behind the curtains..."),
            new ParkTwist(ShuffleLevel, "Shuffle!", "The faces swap places while you choose. Keep your eye on yours!"),
            new ParkTwist(SixLevel, "Six faces", "Six faces to pick from now (keys 1-6)."),
        };
        public string OverTitle => "Game over";
        public string Inside => "#3a1a5a";
        public string Hint => null;
        public string Stats => $"{_right} right · best streak {_bestStreak}";
        public IEnumerable<string> Pictures
        {
            get { yield return ParkRoster.Room("kitchen-base"); yield return ParkRoster.Room("kitchen-over-day"); }
        }

        // a round: who, its twist (and a second one from ComboLevel), look-alikes, squashed flatter with the glass slower
        // to lift (from FlatLevel), the faces shuffling (from ShuffleLevel), the faces to pick from (4, or 6 from SixLevel)
        sealed class Round { public string Key, Variant, Extra, Label; public bool Alike, Flat, Shuffle; public string[] Opts; public double Dur; public bool Has(string v) => Variant == v || Extra == v; }
        public const int FlatLevel = 7, ComboLevel = 8, ShuffleLevel = 9, SixLevel = 10;
        static readonly (string a, string b)[] COMBOS = { ("shadow", "spin"), ("sliver", "side"), ("shadow", "sliver"), ("spin", "side"), ("shadow", "side") };
        bool _comboMet;
        ParkRun R;
        Round _cur;
        string _phase = "idle";     // slam | guess | reveal | wait
        double _t, _ang, _liftFrom, _sliverOff, _waitT, _ansAt = -9;
        int _round, _right, _streak, _bestStreak, _picked = -1, _shown = -1;
        bool _late, _wasRight;
        readonly List<string> _recent = new List<string>();
        int _introduced = 1;        // the newest variant the player has met (1: flat)
        // the live creatures: this round's and the next one's (mounted ahead, unseen), their channels and moves
        readonly RigSlot[] _slot = new RigSlot[2];
        readonly Dictionary<string, double>[] _sent = { new Dictionary<string, double>(), new Dictionary<string, double>() };
        readonly Dictionary<string, double> _e = new Dictionary<string, double>();
        readonly string[] _mv = new string[2];
        int _cs;
        string _nextKey;
        static readonly string[] SlotIds = { "sqA", "sqB" };
        void Slot(int i, string key)
        {
            if (_slot[i] != null && _slot[i].Key == key) return;
            _slot[i] = new RigSlot { Key = key, Later = true };
            _sent[i].Clear(); _slot[i].SetExt(_sent[i]); _mv[i] = "idle";
        }

        public void Demo(ParkRun run)
        {
            R = run;
            _cur = new Round { Key = "mochi", Variant = "flat", Dur = 6, Opts = new string[0] };
            Slot(_cs, "mochi");
            _phase = "guess"; _t = 0.9; _round = 0; _streak = 0; _right = 0;
        }

        public void Begin(ParkRun run)
        {
            R = run; _round = 0; _right = 0; _streak = 0; _bestStreak = 0; _introduced = 1; _recent.Clear(); _nextKey = null; _comboMet = false;
            Next();
        }

        // ---- the rounds
        string ChooseVariant()
        {
            // a twist just come in is the next squishy's; then they're mixed, the newer ones a little more often
            int lv = Math.Min(5, R.Level);
            if (lv > _introduced) { _introduced = lv; return ORDER[lv - 1]; }
            var bag = new List<string>();
            for (int i = 0; i < lv; i++) for (int n = 0; n < (i == 0 ? 1 : 2); n++) bag.Add(ORDER[i]);
            return R.Pick(bag);
        }
        static double Cd(int a, int b) { int dr = (a >> 16) - (b >> 16), dg = ((a >> 8) & 255) - ((b >> 8) & 255), db = (a & 255) - (b & 255); return dr * dr + dg * dg + db * db; }
        List<string> LookAlikes(string k, int n)
        {
            var others = new List<string>(); foreach (var o in _only ?? ParkRoster.Keys) if (o != k && Colors.ContainsKey(o)) others.Add(o);
            if (!Colors.TryGetValue(k, out var c)) return R.Shuffle(others).GetRange(0, n);
            others.Sort((a, b) => Cd(Colors[a], c).CompareTo(Cd(Colors[b], c)));
            return R.Shuffle(others.GetRange(0, n * 2)).GetRange(0, n);
        }

        void Next()
        {
            if (R.Over) return;
            _round++;
            var pool = new List<string>(); foreach (var k in _only ?? ParkRoster.Keys) if (!_recent.Contains(k)) pool.Add(k);
            var key = _nextKey ?? R.Pick(pool);
            _recent.Add(key); if (_recent.Count > 24) _recent.RemoveAt(0);
            pool.Remove(key); _nextKey = R.Pick(pool);
            // this round's creature in the slot that had it ready; the other starts on the next one's
            _cs ^= 1; Slot(_cs, key); Slot(_cs ^ 1, _nextKey);
            bool alike = _forceAlike ?? (R.Level >= AlikeLevel && R.Chance(R.At(0.3, 0.9)));
            int n = (_forceSix ?? R.Level >= SixLevel) ? 6 : 4;
            var wrong = alike ? LookAlikes(key, n - 1) : R.Shuffle(Without(key)).GetRange(0, n - 1);
            var opts = R.Shuffle(new List<string>(wrong) { key }).ToArray();
            string v1 = _forceVar ?? ChooseVariant(), v2 = _forceExtra;
            if (_forceVar == null && R.Level >= ComboLevel && (!_comboMet || R.Chance(0.5))) { var cb = R.Pick(COMBOS); v1 = cb.a; v2 = cb.b; _comboMet = true; }
            _cur = new Round { Key = key, Variant = v1, Extra = v2, Alike = alike, Opts = opts, Dur = R.At(6, 2.6),
                Flat = _forceFlat ?? R.Level >= FlatLevel, Shuffle = _forceShuffle ?? (R.Level >= ShuffleLevel && R.Chance(0.6)) };
            _cur.Label = v2 != null ? Short(v1) + " + " + Short(v2) + "!" : V[v1].label;   // (made once a round)
            for (int i = 0; i < 6; i++) { _pos[i] = i; _from[i] = i; }
            _swapAt = -9; _swaps = 0;
            _phase = "slam"; _t = 0; _ang = 0; _picked = -1; _shown = -1; _sliverOff = R.Rand(-40, 40); _ansAt = R.Clock;
            R.Sfx("boxThump"); R.Sfx("st_cushion", 0.9);
            if (_cur.Variant != "flat" || alike) R.Sfx("st_news");
        }
        List<string> Without(string k) { var l = new List<string>(_only ?? ParkRoster.Keys); l.Remove(k); return l; }
        string[] _only;
        /// <summary>(tools/unity/park-games poster) The squishies its rounds use (the one squished and the faces).</summary>
        public void TestOnly(params string[] keys) => _only = keys;

        double Lift()
        {
            if (_phase == "slam") { double u = Math.Min(1, _t / 0.3); return 1 - u * u; }   // the press falls, faster and faster
            if (_phase == "guess") { double p = Math.Min(1, _t / _cur.Dur), w0 = _cur.Flat ? 0.4 : 0.2; return p < w0 ? 0 : 0.85 * Math.Pow((p - w0) / (1 - w0), _cur.Flat ? 1.8 : 1.4); }
            return _liftFrom + (1 - _liftFrom) * ParkArt.EaseOut(Math.Min(1, _t / 0.45));
        }

        void Pick(int i)
        {
            if (_phase != "guess" || _picked >= 0 || R.Over || _cur.Opts.Length == 0) return;
            _picked = i; _liftFrom = Lift();
            double p = Math.Min(1, _t / _cur.Dur);
            int ri = Array.IndexOf(_cur.Opts, _cur.Key);
            _phase = "reveal"; _t = 0;
            if (i == ri)
            {
                _wasRight = true; _right++; _streak++; _bestStreak = Math.Max(_bestStreak, _streak);
                int got = _cur.Has("sliver") ? 4 : 2;   // the coins: 2, 4 behind the curtains
                R.AddRaw(got);
                R.Sfx("sd_nodePop"); R.Sfx("sd_star1"); R.Sfx("coin");
                R.Burst("star", 640, 300, 12, 180);
                R.Float($"+{got} coins", 640, 230, "#c27a00");
                if (p < 0.3) R.Float("SUPER QUICK!", 640, 330, "#c02bd9", true);
                else if (_streak >= 3 && _streak % 3 == 0) R.Float("STREAK x" + _streak, 640, 330, "#c02bd9", true);
                _waitT = R.At(0.95, 0.55);
                R.Success();
            }
            else Miss(i);
        }
        void Miss(int i)
        {
            _wasRight = false; _streak = 0;
            R.Hurt();
            if (i >= 0) R.Sfx("sd_wrong"); else { R.Float("TOO SLOW!", 640, 330, "#8e1550", true); R.Sfx("sd_timeUp"); }
            _late = true; _shown = -1;
            _waitT = 1.5;
        }

        public void Step(double dt)
        {
            if (_cur == null) return;
            _t += dt;
            if (_phase == "slam" && _t >= 0.3)
            {
                _phase = "guess"; _t = 0;
                // the glass lands: a puff, and there it is, squashed
                R.Burst("dot", 640, BASE_Y - 24, 12, 230, 34, "#ffffff", 14);
                R.Burst("spark", 640, BASE_Y - 40, 5, 200, 22, null, 40);
            }
            if (_phase == "guess" && _picked < 0 && _t >= _cur.Dur && _cur.Opts.Length > 0) { _picked = -2; _liftFrom = Lift(); _phase = "reveal"; _t = 0; Miss(-1); }
            if (_phase == "reveal")
            {
                if (!_wasRight && _shown < 0 && _t > 0.35) { _shown = Array.IndexOf(_cur.Opts, _cur.Key); R.Sfx("sd_nodePop", 0.8); R.Float("It's " + ParkRoster.Name(_cur.Key) + "!", 640, 210, "#45189a"); }
                if (_t >= _waitT && !R.Over) Next();
            }
            double spinLift = Lift();
            // the faces swap places (the shuffle twist): at a third and two thirds of the time, two of them
            if (_cur.Shuffle && _phase == "guess" && _picked < 0 && _swaps < 2 && _t / _cur.Dur > (_swaps == 0 ? 0.28 : 0.58)) Swap();
            if (_cur.Has("spin") && _phase != "reveal") _ang += dt * (_phase == "slam" ? 4 : 9 * (1 - spinLift * 0.6));
        }

        // ---- the faces' places: _pos[option] is where it stands (0 left); a swap glides two of them past each other
        readonly int[] _pos = new int[6], _from = new int[6];
        double _swapAt = -9; int _swaps;
        const double SwapDur = 0.42;
        void Swap()
        {
            _swaps++; _swapAt = R.Clock;
            int n = _cur.Opts.Length, a = R.RandI(0, n - 1), b = (a + R.RandI(1, n - 1)) % n;
            for (int i = 0; i < n; i++) _from[i] = _pos[i];
            int ia = Array.IndexOf(_pos, a, 0, n), ib = Array.IndexOf(_pos, b, 0, n);
            _pos[ia] = b; _pos[ib] = a;
            R.Sfx("sd_hop", 1.1); R.Float("SHUFFLE!", 1010, 430, "#c02bd9", true);
        }
        int OptAt(int place) { for (int i = 0; i < _cur.Opts.Length; i++) if (_pos[i] == place) return i; return -1; }

        // ---- touches: the faces (keys 1-4, or 1-6), by where they stand
        const double AW = 206, AY = 530;
        double CardW => _cur != null && _cur.Opts.Length > 4 ? 172 : AW;
        double CardG => _cur != null && _cur.Opts.Length > 4 ? 14 : 28;
        double AX(int place) { int n = _cur?.Opts.Length ?? 4; return 640 - (n * CardW + (n - 1) * CardG) / 2 + place * (CardW + CardG); }
        public void Down(double x, double y)
        {
            if (_cur == null || _cur.Opts.Length == 0) return;
            for (int p = 0; p < _cur.Opts.Length; p++) if (x >= AX(p) && x <= AX(p) + CardW && y >= AY - 10 && y <= 720) { Pick(OptAt(p)); return; }
        }
        public void Move(double x, double y) { }
        public void Up(double x, double y) { }
        public void Key(string k) { if (_cur != null && k.Length == 1 && k[0] >= '1' && k[0] - '1' < _cur.Opts.Length) Pick(OptAt(k[0] - '1')); }

        // ---- drawing
        public void Draw(ParkCanvas c)
        {
            double t = R.Clock;
            c.Img("room0", ParkRoster.Room("kitchen-base"), 1562, 720, ParkCanvas.At(-141, 0));
            c.Img("room1", ParkRoster.Room("kitchen-over-day"), 1562, 720, ParkCanvas.At(-141, 0));
            // the dim with the spotlight's hole, the light's cone and its pool
            c.Svg("dim", "gdim", 1562, 720, () => "<defs><radialGradient id=\"d\" gradientUnits=\"userSpaceOnUse\" cx=\"781\" cy=\"330\" r=\"430\"><stop offset=\"0\" stop-color=\"#fff0c8\" stop-opacity=\".05\"/><stop offset=\".6\" stop-color=\"#280850\" stop-opacity=\".35\"/><stop offset=\"1\" stop-color=\"#1e063c\" stop-opacity=\".72\"/></radialGradient></defs><rect width=\"1562\" height=\"720\" fill=\"url(#d)\"/>", ParkCanvas.At(-141, 0), 1, 0);
            c.Svg("cone", "gcone", 600, 480, () => "<defs><linearGradient id=\"c\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff6c8\" stop-opacity=\".30\"/><stop offset=\"1\" stop-color=\"#fff6c8\" stop-opacity=\".05\"/></linearGradient></defs><path d=\"M240 0 H360 L600 480 H0 Z\" fill=\"url(#c)\"/>", ParkCanvas.At(340, 0), 1, 0);
            c.Svg("pool", "gpool", 400, 90, () => "<defs><radialGradient id=\"p\"><stop offset=\"0\" stop-color=\"#fff6c8\" stop-opacity=\".55\"/><stop offset=\".7\" stop-color=\"#fff6c8\" stop-opacity=\"0\"/></radialGradient></defs><ellipse cx=\"200\" cy=\"45\" rx=\"200\" ry=\"45\" fill=\"url(#p)\"/>", ParkCanvas.At(440, 400), 1, 0);
            // the press's posts and its cushion
            const string post = "<defs><linearGradient id=\"q\" x1=\"0\" x2=\"1\"><stop offset=\"0\" stop-color=\"#8f3cf2\"/><stop offset=\".4\" stop-color=\"#c9a6ff\"/><stop offset=\".6\" stop-color=\"#b48bff\"/><stop offset=\"1\" stop-color=\"#7a2fd6\"/></linearGradient></defs><rect x=\"2\" y=\"2\" width=\"30\" height=\"338\" rx=\"12\" fill=\"url(#q)\" stroke=\"#45189a\" stroke-width=\"4\"/><rect x=\"6\" y=\"6\" width=\"22\" height=\"330\" rx=\"9\" fill=\"none\" stroke=\"#fff\" stroke-opacity=\".25\" stroke-width=\"3\"/>";
            c.Svg("postL", "gpost", 34, 342, () => post, ParkCanvas.At(436, 118), 1, 2);
            c.Svg("postR", "gpost", 34, 342, () => post, ParkCanvas.At(810, 118), 1, 2);
            c.Svg("cush", "gcush", 380, 66, () => "<defs><radialGradient id=\"k\" cx=\".5\" cy=\".35\" r=\".6\"><stop offset=\"0\" stop-color=\"#ffe3f6\"/><stop offset=\".6\" stop-color=\"#ff8ad6\"/><stop offset=\"1\" stop-color=\"#e05cc0\"/></radialGradient></defs><ellipse cx=\"190\" cy=\"36\" rx=\"188\" ry=\"28\" fill=\"#8e1580\"/><ellipse cx=\"190\" cy=\"28\" rx=\"188\" ry=\"28\" fill=\"url(#k)\" stroke=\"#8e1580\" stroke-width=\"4\"/><ellipse cx=\"190\" cy=\"28\" rx=\"158\" ry=\"18\" fill=\"none\" stroke=\"#fff\" stroke-opacity=\".8\" stroke-width=\"2.5\" stroke-dasharray=\"8 6\"/>", ParkCanvas.At(450, 432), 1, 2);
            if (_cur != null) DrawPress(c, t);
            // the beam on top (its bulbs blink in turn)
            int bl = (int)(t * 2) % 2;
            c.Svg("beam", ParkCanvas.K("gbeam", bl), 480, 76, bl, b => Beam(b), ParkCanvas.At(400, 96), 1, 4);
            DrawChips(c);
            if (_cur != null && _cur.Opts.Length > 0) DrawAnswers(c, t);
        }

        static string Beam(int phase)
        {
            var s = new UiSvg(480, 76);
            s.Box(0, 6, 480, 70, new BoxStyle { Background = "#45189a", Radius = 22 });
            s.Box(0, 0, 480, 70, new BoxStyle { Gradient = new[] { "#ffd6f4", "#ff5cc6", "#c02bd9" }, GradientStops = new[] { 0f, 0.55f, 1f }, Radius = 22, BorderWidth = 4, BorderColor = "#45189a" });
            var tt = ParkArt.Text(32, "#ffffff"); tt.LetterSpacing = 0.5f;
            float a = 3.2f; tt.Shadows = new[] { new Shadow("#8e1580", -a, 0, 0), new Shadow("#8e1580", a, 0, 0), new Shadow("#8e1580", 0, -a, 0), new Shadow("#8e1580", 0, a, 0), new Shadow("#8e1580", -a * .7f, -a * .7f, 0), new Shadow("#8e1580", a * .7f, a * .7f, 0), new Shadow("#8e1580", -a * .7f, a * .7f, 0), new Shadow("#8e1580", a * .7f, -a * .7f, 0) };
            s.Text("SQUISH-O-MATIC", 0, 19, tt, 480, 0.5f);
            var sb = new System.Text.StringBuilder(ParkCanvas.Inner(s.Markup));
            for (int row = 0; row < 2; row++)
                for (int i = 0; i < 12; i++)
                {
                    bool on = ((i + row) % 2) == phase;
                    double x = 18 + 4.5 + i * (480 - 36 - 9) / 11.0, y = row == 0 ? 10.5 : 59.5;
                    sb.Append($"<circle cx=\"{ParkCanvas.F(x)}\" cy=\"{ParkCanvas.F(y)}\" r=\"4.5\" fill=\"{(on ? "#fff6a8" : "#ffb3e6")}\"/>");
                    if (on) sb.Append($"<circle cx=\"{ParkCanvas.F(x)}\" cy=\"{ParkCanvas.F(y)}\" r=\"8\" fill=\"#ffe25c\" fill-opacity=\".35\"/>");
                }
            return sb.ToString();
        }

        void DrawPress(ParkCanvas c, double t)
        {
            double lift = _phase == "idle" ? 0.1 : Lift();
            // its shape: already squashed while the glass comes down (it's hidden then, and shows up squashed in a puff
            // as the glass lands: never seen in its own shape first, the user 2026-12-13)
            double ls = _phase == "slam" ? 0 : lift;
            bool showAll = _phase == "reveal";
            // the creature's own body box (ParkRigBoxes): its height H0 (no wider than 340), standing on the cushion
            var bx = ParkRigBoxes.Of(_cur.Key); double rk = Math.Min(H0 / bx.h, 340 / bx.w), w = bx.w * rk, hh = bx.h * rk;
            double sx = 1, sy = 1;
            // its shape: squeezed sideways, or squashed flat (a shadow less so); flatter
            // still from FlatLevel
            bool fl = _cur.Flat;
            if (_cur.Has("side")) { double s0 = fl ? 0.16 : 0.24; sx = s0 + (1 - s0) * ls; sy = Math.Min(1.1, 1 + (1 / sx - 1) * 0.18); }
            // (behind the curtains it's squashed flat too: the user, 2026-12-13)
            else { double s0 = _cur.Has("shadow") ? (fl ? 0.3 : 0.42) : (fl ? 0.12 : 0.2); sy = s0 + (1 - s0) * ls; sx = Math.Min(1.5, Math.Min(360 / w, 1 + (1 / sy - 1) * 0.3)); }
            double wob = _phase == "guess" ? Math.Sin(t * 7) * 0.015 : 0;
            // the hit's wobble; on the reveal it springs back past its shape, then a happy hop or a droop
            double j = _phase == "guess" ? ParkArt.Jelly(_t, 0.09, 20) : 0, hopY = 0;
            if (_phase == "reveal")
            {
                j = ParkArt.Jelly(_t - 0.3, -0.13);
                // (right: the rig's happy move jumps; wrong: a droop)
                if (!_wasRight) j +=0.05 * Math.Min(1, Math.Max(0, (_t - 0.4) / 0.4));
            }
            sx *= 1 + j; sy *= 1 - j;
            bool hidden = _phase == "slam";
            bool dark = _cur.Has("shadow");   // (pitch black the whole round, the reveal too: the user, 2026-12-13)
            Pose(t, Math.Max(0, Math.Min(0.1, t - _poseT)), lift, dark); _poseT = t;
            var cm = Affine.Translate(640, BASE_Y - hopY) * Affine.ScaleBy((sx + wob) * rk, (sy - wob) * rk) * Affine.Translate(-(bx.x + bx.w / 2), -(bx.y + bx.h));
            c.Rig(SlotIds[_cs], _slot[_cs], 100 * rk * 1.15, cm, hidden ? 0 : 1);
            // the next round's, mounted ahead and not seen
            if (_slot[_cs ^ 1] != null) c.Rig(SlotIds[_cs ^ 1], _slot[_cs ^ 1], 100 * rk * 1.15, cm, 0);
            double top = BASE_Y - hopY - hh * sy;
            bool vert = _cur.Has("side"), plateOn = !vert;
            double plateY = plateOn ? (_phase == "slam" ? 168 + (top - 26 - 168) * (1 - lift) : Math.Min(top - 26, BASE_Y - 26)) : 168;
            double gy = Math.Max(168, plateY);
            const string glassH = "<defs><linearGradient id=\"g\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#dcf4ff\" stop-opacity=\".8\"/><stop offset=\"1\" stop-color=\"#a0d7ff\" stop-opacity=\".55\"/></linearGradient></defs><rect x=\"1.5\" y=\"1.5\" width=\"337\" height=\"23\" rx=\"10\" fill=\"url(#g)\" stroke=\"#fff\" stroke-width=\"3\"/><rect x=\"34\" y=\"5\" width=\"102\" height=\"4\" rx=\"2\" fill=\"#fff\" fill-opacity=\".9\"/><rect x=\"0\" y=\"26\" width=\"340\" height=\"6\" rx=\"3\" fill=\"#1e063c\" fill-opacity=\".25\"/>";
            const string rodV = "<defs><linearGradient id=\"r\" x1=\"0\" x2=\"1\"><stop offset=\"0\" stop-color=\"#9aa3b8\"/><stop offset=\".45\" stop-color=\"#f1f4fa\"/><stop offset=\"1\" stop-color=\"#aab2c4\"/></linearGradient></defs><rect x=\"1.5\" y=\"0\" width=\"33\" height=\"100\" rx=\"5\" fill=\"url(#r)\" stroke=\"#45189a\" stroke-width=\"3\"/>";
            if (!vert)
            {
                double rh = Math.Max(0, gy - 158);
                if (rh > 1) c.Svg("rod", "grodv", 36, 100, () => rodV, Affine.Translate(622, 160) * Affine.ScaleBy(1, rh / 100), 1, 3);
                c.Svg("glass", "gglass", 340, 26, () => glassH, ParkCanvas.At(470, gy), 1, 6);
            }
            else
            {
                double half = Math.Abs(w * sx) / 2 + 4, gx = _phase == "slam" ? 165 - (165 - half) * (1 - lift) : half;
                const string glassV = "<defs><linearGradient id=\"g\" x1=\"0\" x2=\"1\"><stop offset=\"0\" stop-color=\"#dcf4ff\" stop-opacity=\".8\"/><stop offset=\"1\" stop-color=\"#a0d7ff\" stop-opacity=\".55\"/></linearGradient></defs><rect x=\"1.5\" y=\"1.5\" width=\"21\" height=\"259\" rx=\"10\" fill=\"url(#g)\" stroke=\"#fff\" stroke-width=\"3\"/><rect x=\"5\" y=\"26\" width=\"4\" height=\"78\" rx=\"2\" fill=\"#fff\" fill-opacity=\".9\"/>";
                const string rodH = "<defs><linearGradient id=\"r\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9aa3b8\"/><stop offset=\".45\" stop-color=\"#f1f4fa\"/><stop offset=\"1\" stop-color=\"#aab2c4\"/></linearGradient></defs><rect x=\"0\" y=\"1.5\" width=\"100\" height=\"23\" rx=\"5\" fill=\"url(#r)\" stroke=\"#45189a\" stroke-width=\"3\"/>";
                c.Svg("gL", "gglassv", 24, 262, () => glassV, ParkCanvas.At(640 - gx - 24, 190), 1, 4);
                c.Svg("gR", "gglassv", 24, 262, () => glassV, ParkCanvas.At(640 + gx, 190), 1, 4);
                double wl = Math.Max(0, 640 - gx - 24 - 466), wr = Math.Max(0, 810 - (640 + gx + 20));
                if (wl > 1) c.Svg("rodL", "grodh", 100, 26, () => rodH, Affine.Translate(470, 305) * Affine.ScaleBy(wl / 100, 1), 1, 3);
                if (wr > 1) c.Svg("rodR", "grodh", 100, 26, () => rodH, Affine.Translate(640 + gx + 20, 305) * Affine.ScaleBy(wr / 100, 1), 1, 3);
            }
            if (_cur.Has("sliver"))
            {
                // the curtains, bunched toward the posts as the gap opens
                double gap = showAll ? 480 : 16, off = _sliverOff;   // (the curtains stay as they are till the reveal: the user, 2026-12-13)
                double wl = Math.Max(0, 206 - gap / 2 + off), wr = Math.Max(0, 206 - gap / 2 - off);
                const string cur = "<rect width=\"206\" height=\"300\" fill=\"#d62a6b\"/>" + "<g fill=\"#b3124f\"><rect x=\"0\" width=\"18\" height=\"300\"/><rect x=\"40\" width=\"18\" height=\"300\"/><rect x=\"80\" width=\"18\" height=\"300\"/><rect x=\"120\" width=\"18\" height=\"300\"/><rect x=\"160\" width=\"18\" height=\"300\"/><rect x=\"200\" width=\"6\" height=\"300\"/></g><g fill=\"#9a0d42\"><rect x=\"30\" width=\"10\" height=\"300\"/><rect x=\"70\" width=\"10\" height=\"300\"/><rect x=\"110\" width=\"10\" height=\"300\"/><rect x=\"150\" width=\"10\" height=\"300\"/><rect x=\"190\" width=\"10\" height=\"300\"/></g><rect y=\"290\" width=\"206\" height=\"10\" fill=\"#ffd23a\"/>";
                if (wl > 1) c.Svg("curL", "gcur", 206, 300, () => cur + "<rect x=\"202\" width=\"4\" height=\"300\" fill=\"#7a0a35\"/>", Affine.Translate(434, 166) * Affine.ScaleBy(wl / 206, 1), 1, 4);
                if (wr > 1) c.Svg("curR", "gcurr", 206, 300, () => cur + "<rect x=\"0\" width=\"4\" height=\"300\" fill=\"#7a0a35\"/>", Affine.Translate(846 - wr, 166) * Affine.ScaleBy(wr / 206, 1), 1, 4);
            }
            // (the guess's timer is in the top pill since 2026-12-14, the user: "instead of the progress bar of the level, have
            // the progress bar for the time instead of being below the character": TimeLeft)
            // the happy face pops up beside the press when it's right
            if (_phase == "reveal" && _wasRight)
            {
                double u = Math.Min(1, Math.Max(0, (_t - 0.15) / 0.35)), k = 0.3 + 0.7 * ParkArt.Back(u);
                c.Svg("hap", "ghap", 176, 170, () => "<path d=\"M14 118 L0 124 L14 102 Z\" fill=\"#3ddc97\"/><circle cx=\"90\" cy=\"88\" r=\"75\" fill=\"#0d7a4a\"/><circle cx=\"90\" cy=\"80\" r=\"75\" fill=\"#fff\" stroke=\"#3ddc97\" stroke-width=\"5\"/>", ParkCanvas.Mid(905, 325, 176, 170, k), u, 4);
                double fw = 120 / Math.Max(1, ParkRoster.HW(_cur.Key)), fh = 120; if (fw > 125) { fh *= 125 / fw; fw = 125; }
                c.Img("hapf", ParkRoster.Body(_cur.Key, "happy"), fw, fh, Affine.Translate(905 + 4, 318) * Affine.ScaleBy(k, k) * Affine.Translate(-fw / 2, -fh / 2), u);
            }
        }

        // ---- the live creature's face, arms, turn and move this frame (the rig's ext channels, sent when they change)
        double _poseT, _spinNow;
        readonly List<string> _keys = new List<string>();
        void Pose(double t, double dt, double lift, bool dark)
        {
            var rig = _slot[_cs]; if (rig == null) return;
            var E = _e; E.Clear();
            string mv = "idle";
            double free = Math.Min(1, lift / 0.85);   // how far the glass is up (0: pressed, 1: off)
            if (_phase == "slam" || (_phase == "guess" && _t < 0.25))
            {
                // the glass comes down: uh-oh! wide eyes, paws up
                E["wide"] = 1; E["open"] = 0.6; E["armL"] = 150; E["armR"] = 150; E["frown"] = 0.3;
            }
            else if (_phase == "guess" || _phase == "idle")
            {
                // squeezed under it: eyes screwed shut, cheeks puffed, paws pinned out and wriggling; it eases as the glass lifts
                double sq = 1 - free, wr = Math.Sin(t * 11);
                E["close"] = 0.85 * sq; E["frown"] = 0.25 + 0.35 * sq; E["smile"] = -0.35 * sq; E["mw"] = 0.3 * sq;
                E["armL"] = 70 + 18 * wr + 40 * free; E["armR"] = 70 - 18 * wr + 40 * free;
                E["tilt"] = 3 * Math.Sin(t * 6.5) * sq; E["footL"] = 1.5 * Math.Max(0, wr) * sq; E["footR"] = 1.5 * Math.Max(0, -wr) * sq;
            }
            else if (_phase == "reveal")
            {
                if (_wasRight) { if (_t > 0.3) { mv = "happy"; E["hap"] = 1; E["smile"] = 1; } else { E["wide"] = 1; E["open"] = 0.5; } }
                else
                {
                    // glum: a frown, a sigh, a slow head-shake
                    E["frown"] = 0.6; E["smile"] = -0.55; E["hap"] = -0.3; E["teary"] = 0.5;
                    E["htilt"] = 6 * Math.Sin(_t * 5) * Math.Max(0, 1 - _t / 1.4);
                }
            }
            // the spin twist: the rig turns round and round itself (3D), and settles facing you on the reveal
            if (_cur.Has("spin") && _phase != "reveal") _spinNow = _ang * 180 / Math.PI;
            else if (_spinNow != 0)
            {
                double tg = Math.Round(_spinNow / 360) * 360;
                _spinNow += (tg - _spinNow) * Math.Min(1, dt * 9);
                if (Math.Abs(tg - _spinNow) < 0.5) _spinNow = 0;
            }
            E["spin"] = _spinNow;
            rig.Tint = dark ? 0f : 1f;
            if (mv != _mv[_cs]) { _mv[_cs] = mv; rig.Play(mv); }
            // to the rig only what changed (rounded); channels it had and has no more go back to 0
            var sent = _sent[_cs]; bool ch = false;
            _keys.Clear(); _keys.AddRange(sent.Keys);
            foreach (var k in _keys) if (!E.ContainsKey(k) && sent[k] != 0) { sent[k] = 0; ch = true; }
            foreach (var kv in E)
            {
                double v = Math.Round(kv.Value * 100) / 100;
                if (!sent.TryGetValue(kv.Key, out var o) || Math.Abs(v - o) > 0.0049) { sent[kv.Key] = v; ch = true; }
            }
            if (ch) rig.SetExt(sent);
        }

        void DrawChips(ParkCanvas c)
        {
            int streak = _streak;
            // (2026-12-14, the user: their textures the HUD's and "below the squish-o-matic machine": the hub's wooden
            // plaque, one line each ("FOUND 3"), side by side under the machine's base, where its timer bar was)
            const double CW = 146, CH = 36, CY = 483;
            // (their colours the machine's, the user's pick, 2026-12-14: FOUND its pink sign, STREAK its purple posts; a dark lip,
            // a white ring, white words)
            Func<UiSvg, string, int, string[], string, UiSvg> wood = (s, label, n, cols, lip) =>
            {
                float h = (float)CH - 3, r = h / 2;
                s.Box(0, 3, (float)CW, h, new BoxStyle { Background = lip, Radius = r });
                s.Box(0, 0, (float)CW, h, new BoxStyle { Gradient = cols, GradientStops = new[] { 0f, 0.55f, 1f }, Radius = r, BorderWidth = 2.5f, BorderColor = "#ffffff" });
                s.Box(r * 0.8f, 4, (float)CW - r * 1.6f, 3, new BoxStyle { Background = "rgba(255,255,255,0.45)", Radius = 2 });
                var lt = ParkArt.Text(13, "#ffffff", ParkArt.Nun); lt.LetterSpacing = 0.6f; lt.Opacity = 0.92f;
                var nt = ParkArt.Text(19, "#ffffff"); nt.Shadows = new[] { new Shadow(lip, 0, 1.2f, 0) };
                string v = n.ToString();
                float lw = UiSvg.BoxWidth(label, lt), vw = UiSvg.BoxWidth(v, nt), x0 = (float)(CW - lw - 8 - vw) / 2;
                s.Text(label, x0, (h - UiSvg.LineBox(lt)) / 2 + 1, lt); s.Text(v, x0 + lw + 8, (h - UiSvg.LineBox(nt)) / 2, nt);
                return s;
            };
            // (2026-12-19, the user: no FOUND; the STREAK alone, in the middle of the machine)
            if (ParkCanvas.Poster) return;
            c.Ui("streak", ParkCanvas.K("gstreak", streak), CW, CH, streak, (s, n) => wood(s, "STREAK", n, new[] { "#d2a8ff", "#9a4ce8", "#6f2bc0" }, "#3f1680"), ParkCanvas.At(640 - CW / 2, CY), 1, 4);
            if (_cur != null && _cur.Opts.Length > 0 && (_cur.Variant != "flat" || _cur.Extra != null || _cur.Alike || _cur.Shuffle))
            {
                string label = _cur.Label;
                string sub = _cur.Alike && _cur.Shuffle ? "+ LOOK-ALIKES + SHUFFLE" : _cur.Alike ? "+ LOOK-ALIKES" : _cur.Shuffle ? "+ SHUFFLE" : null;
                double h = sub != null ? 70 : 48;
                c.Ui("tag", ParkCanvas.K("gtag", label, sub ?? ""), 240, h, (label, sub), (s, st) =>
                {
                    var (label, sub) = st; float h = sub != null ? 70 : 48;
                    s.Box(0, 0, 240, h, new BoxStyle { Background = "rgba(255,210,58,0.95)", Radius = 24, BorderWidth = 3, BorderColor = "#ffffff" });
                    s.Text(label, 0, 13, ParkArt.Text(19, "#8a3d00"), 240, 0.5f);
                    if (sub != null) { var lt = ParkArt.Text(12, "#c02bd9", ParkArt.Nun); lt.LetterSpacing = 0.6f; s.Text(sub, 0, 42, lt, 240, 0.5f); }
                    return s;
                }, ParkCanvas.At(150, 270), 1, 4);
            }
        }

        static string Short(string v) => v == "side" ? "Sideways" : v == "spin" ? "Spinning" : v == "shadow" ? "Shadow" : v == "sliver" ? "Peeking" : "Flat";

        void DrawAnswers(ParkCanvas c, double t)
        {
            int ri = Array.IndexOf(_cur.Opts, _cur.Key);
            bool locked = _phase == "reveal";
            double cs = CardW / AW;   // (6 faces: each a little smaller)
            double su = Math.Min(1, Math.Max(0, (R.Clock - _swapAt) / SwapDur)), se = su * su * (3 - 2 * su);
            for (int i = 0; i < _cur.Opts.Length; i++)
            {
                string k = _cur.Opts[i];
                string state = !locked ? "" : (_wasRight && i == _picked) ? "right" : (!_wasRight && i == _picked) ? "wrong" : (!_wasRight && i == ri && _shown >= 0) ? "show" : "off";
                double inU = Math.Min(1, Math.Max(0, (R.Clock - _ansAt - i * 0.05) / 0.35)), e = ParkArt.Back(inU);
                // they bob while you choose; the wrong pick shakes its head
                // where it stands: gliding to its new place in a swap (one over the top, the other underneath)
                bool moving = su < 1 && _from[i] != _pos[i];
                double px = moving ? AX(_from[i]) + (AX(_pos[i]) - AX(_from[i])) * se : AX(_pos[i]);
                double arc = moving ? (_pos[i] > _from[i] ? -1 : 1) * 46 * Math.Sin(su * Math.PI) : 0;
                double x = px + (state == "wrong" ? ParkArt.Shake(_t, 10, 0.5) : 0), y = AY + arc + 60 * (1 - e) + (locked ? 0 : Math.Sin(t * 2.6 + i * 1.3) * 3 * inU);
                double k0 = (0.7 + 0.3 * e) * (state == "right" ? 1.1 : 1) * (state == "show" ? 1 + 0.06 * Math.Max(0, Math.Sin((_t - 0.35) * 12)) : 1);
                if (state == "right") k0 *= 1 - ParkArt.Jelly(_t, 0.14);
                double op = (state == "off" ? 0.45 : 1) * inU;
                string ring = state == "right" ? "#3ddc97" : state == "show" ? "#ffd23a" : state == "wrong" ? "#ff5c8a" : "#ffffff";
                string edge = state == "right" ? "#0d7a4a" : state == "show" ? "#9c4d06" : state == "wrong" ? "#8e1550" : "#45189a";
                // (the card drawn in its own 206-wide box: placed at (x, y), scaled cs, and k0 about its face)
                var m = Affine.Translate(x, y) * Affine.ScaleBy(cs, cs) * Affine.Translate(AW / 2, 75) * Affine.ScaleBy(k0, k0) * Affine.Translate(-AW / 2, -75);
                string nm = ParkRoster.Name(k), num = ParkCanvas.N("", _pos[i] + 1);
                bool glow = state == "right" || state == "show";
                // the ring (one drawing per state) and the name pill with its number (one per squishy): kept apart so a
                // state change or a new round redraws neither's text
                c.Svg(ParkCanvas.N("a", i), ParkCanvas.K("gring", state), AW, 190, (ring, edge, glow), st =>
                {
                    var (ring, edge, glow) = st; double cx = AW / 2;
                    return (glow ? $"<circle cx=\"{cx}\" cy=\"75\" r=\"92\" fill=\"{ring}\" fill-opacity=\".35\"/>" : "") +
                        $"<circle cx=\"{cx}\" cy=\"81\" r=\"73\" fill=\"{edge}\"/><circle cx=\"{cx}\" cy=\"75\" r=\"73\" fill=\"{edge}\"/><circle cx=\"{cx}\" cy=\"75\" r=\"69\" fill=\"{ring}\"/><circle cx=\"{cx}\" cy=\"75\" r=\"61\" fill=\"#f6efff\"/>";
                }, m, op, 30);
                c.Ui(ParkCanvas.N("an", i), ParkCanvas.K("gname", nm, num), AW, 190, (nm, num), (s, st) =>
                {
                    var (nm, num) = st; double cx = AW / 2;
                    var nt = ParkArt.Text(21, "#ffffff"); double tw = Math.Min(AW, UiSvg.BoxWidth(nm, nt) + 34);
                    s.Box((float)(cx - tw / 2), 154, (float)tw, 34, new BoxStyle { Background = "#45189a", Radius = 999, BorderWidth = 3, BorderColor = "#ffffff" });
                    s.Text(nm, (float)(cx - tw / 2), 160, nt, (float)tw, 0.5f);
                    if (ParkCanvas.Poster) return s;
                    s.Box(22, -4, 34, 34, new BoxStyle { Background = "#ffd23a", Radius = 999, BorderWidth = 3, BorderColor = "#ffffff", Shadows = new[] { new Shadow("#9c4d06", 0, 3, 0) } });
                    s.Text(num, 22, 4, ParkArt.Text(19, "#8a3d00"), 34, 0.5f);
                    return s;
                }, m, op, 8);
                // the face: the Squishdoku head; the body's happy / sad when it's told
                string face = state == "right" ? ParkRoster.Body(k, "happy") : state == "wrong" ? ParkRoster.Body(k, "sad") : ParkRoster.Head(k);
                double fw = 112, fh = 112;
                if (state == "right" || state == "wrong") { double hw = ParkRoster.HW(k); fw = 104 / Math.Max(1, hw); fh = fw * hw; }
                c.Img(ParkCanvas.N("af", i), face, fw, fh, m * Affine.Translate(AW / 2 - fw / 2, 75 - fh / 2), op);
            }
        }

        string _forceVar, _forceExtra; bool? _forceAlike, _forceFlat, _forceShuffle, _forceSix;
        /// <summary>(tests) Starts a round now with this twist (and a second one), look-alikes, flatter, shuffling, six faces.</summary>
        public void TestRound(string variant, bool alike, string extra = null, bool flat = false, bool shuffle = false, bool six = false)
        {
            _forceVar = variant; _forceExtra = extra; _forceAlike = alike; _forceFlat = flat; _forceShuffle = shuffle; _forceSix = six;
            Next();
            _forceVar = _forceExtra = null; _forceAlike = _forceFlat = _forceShuffle = _forceSix = null;
        }
        /// <summary>(tests) where the right answer stands (its key: 1 + this).</summary>
        public int Answer => _cur == null ? -1 : (Array.IndexOf(_cur.Opts, _cur.Key) is int ri && ri >= 0 ? _pos[ri] : -1);
        public string Variant => _cur?.Variant;

        /// <summary>Each squishy's face's average colour (Squishdoku/heads, worked out once), for look-alike answers.</summary>
        static readonly Dictionary<string, int> Colors = new Dictionary<string, int>
        {
            ["acorn"] = 0xbf8553, ["aurora"] = 0xbab4e9, ["avo"] = 0x8cab64, ["bao"] = 0xe7dcd0, ["batty"] = 0xb093d4, ["berri"] = 0xdc6671, ["biscuit"] = 0xd4a87d, ["boba"] = 0xbfad9e, ["boo"] = 0xded9e9, ["breeze"] = 0xd3e3e0, ["bubbly"] = 0xd2dede, ["bunbun"] = 0xbd8d4f, ["cakey"] = 0xdfc3c8, ["chefbun"] = 0xe7ddd9, ["chip"] = 0xc6955e, ["choco"] = 0xa35c40, ["countsquishula"] = 0xad94b1, ["crois"] = 0xd18e48, ["cuppy"] = 0xccb2c2, ["drako"] = 0x88c991, ["duchess"] = 0xe3d7e2, ["dunkie"] = 0xd9908c, ["dusty"] = 0xdac9d3, ["ember"] = 0xe8a962, ["fawn"] = 0xd7ab8c, ["finn"] = 0xadcce5, ["floof"] = 0xccd4e6, ["frybo"] = 0xe58a5c, ["gourdy"] = 0xe28e40, ["gumdrop"] = 0xe26b7e, ["hana"] = 0xe0cfd6, ["hexie"] = 0x9172b6, ["hocus"] = 0xa091c3, ["hoot"] = 0xba9c82, ["jelli"] = 0xc2aae3, ["jinni"] = 0x879bbd, ["kernel"] = 0xebbd74, ["kiko"] = 0xe9c891, ["kiwi"] = 0xa58a60, ["lemmy"] = 0xe5d05d, ["leo"] = 0xdba158, ["lumi"] = 0xe0d5de, ["maca"] = 0xa5d6bc, ["mallow"] = 0xe5cbd6, ["mamapaws"] = 0xbf936e, ["marina"] = 0xbec5b7, ["melo"] = 0xdd828b, ["mittens"] = 0xe2b38c, ["mochi"] = 0xe8d3d6, ["moss"] = 0xdb8878, ["mumbles"] = 0xdacfc1, ["nibbles"] = 0xe4bb93, ["nimbo"] = 0xd8dbe7, ["octo"] = 0xe68eb5, ["panko"] = 0xb9b6bd, ["peachy"] = 0xe7a68b, ["pearl"] = 0xbdcee6, ["pina"] = 0xc6a444, ["pip"] = 0xa3a7b8, ["pitaya"] = 0xd26e9f, ["pixie"] = 0xe1b5bd, ["plip"] = 0x8bc3e7, ["poppy"] = 0xe0ccb7, ["prickle"] = 0xbea5dc, ["puddi"] = 0xe0bd7f, ["puff"] = 0xe5c272, ["quill"] = 0xa6876d, ["scoop"] = 0xdea3ad, ["sealy"] = 0xd6d7de, ["shelly"] = 0x8ed0ac, ["sprout"] = 0xc1a87c, ["sugarplum"] = 0xcfa7b5, ["teddy"] = 0xc3966c, ["tutti"] = 0xd3ad8a, ["twinkle"] = 0xe1c56c, ["twisty"] = 0xc08853, ["unibun"] = 0xdecfe0, ["waffles"] = 0xd9a26c, ["zappi"] = 0xeacf5c,
        };
    }
}
