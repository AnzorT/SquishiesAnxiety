// Hug It Out (prototypes/park-ideas/hug.html, GAMES.md 1): squishies wander the Crib's living room; now and then one gets
// worried (a grey storm cloud over its head, a shiver). Drag a calm squishy onto a worried one (or the other way): they
// hug, the cloud pops into hearts, both glow happy for a while, and a glowing one walking past a worried one soothes it.
// The worry grows; a squishy whose worry fills up bursts into tears: a heart gone. Two worried ones can't help each other.
// Levels: every 6 hugs. Twists: level 3 rain clouds (past halfway a cloud rains, and a calm squishy who bumps into it
// catches it), level 5 panic (tears make everyone close by worried). Plain C#.
using System;
using System.Collections.Generic;
using SquishSquad.Vector;

namespace SquishSquad.Games.Park
{
    public sealed class HugGame : IParkGame
    {
        static readonly string[] POOL = { "mochi", "boba", "mittens", "teddy", "dunkie", "berri", "pip", "bao", "puddi", "mallow", "floof", "kiwi", "peachy", "sealy", "bunbun", "poppy", "bubbly", "hana", "leo", "duchess", "cakey", "choco", "gumdrop", "drako" };
        const double FX0 = 90, FX1 = 1190, FY0 = 450, FY1 = 700, H0 = 160;
        public const int RainLevel = 3, PanicLevel = 5;

        public string Id => "hug";
        public string Title => "Hug It Out";
        public IList<string> How { get; } = new[]
        {
            "A worried squishy gets a storm cloud over its head.",
            "Drag a calm squishy onto a worried one to hug it better. Huggers glow and soothe others.",
            "Too much worry and they burst into tears: you lose a heart. Quick hugs in a row make combos.",
        };
        public int PerLevel => 6;
        public string Unit => "hugs";
        public IList<ParkTwist> Twists { get; } = new[]
        {
            new ParkTwist(RainLevel, "Rain clouds", "A cloud past halfway starts to rain. Calm friends who bump into it catch the worry!"),
            new ParkTwist(PanicLevel, "Panic!", "Tears spread: everyone standing close to a crying squishy gets worried too."),
        };
        public string OverTitle => "Too much worry!";
        public string Inside => "#f4d9b0";
        public string Hint => _hinted ? null : "Drag a calm squishy onto the worried one!";
        public string Stats => $"{_hugs} hugs · best combo x{Math.Max(1, _bestCombo)}";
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
        }
        ParkRun R;
        readonly List<Sq> _sqs = new List<Sq>();
        int _hugs, _combo, _bestCombo;
        double _lastHug = -99, _nextWorry;
        bool _hinted;
        Sq _drag, _target; double _ddx, _ddy;

        static double Depth(double y) => 0.78 + 0.22 * (y - FY0) / (FY1 - FY0);
        static double HeadY(Sq s) => s.Y - H0 * Depth(s.Y) * 0.9;
        static bool Worried(Sq s) => s.Worry > 0 && s.Mode != "cry";
        static bool Calm(Sq s) => s.Worry == 0 && s.Mode != "cry";

        Sq Make(string key, double x, double y)
        {
            int slot = 0; while (_sqs.Exists(q => q.Slot == slot)) slot++;   // (piece ids reused: a few, not one per squishy ever seen)
            var s = new Sq { Key = key, W = Math.Round(H0 / ParkRoster.HW(key)), X = x, Y = y, Phase = R.Rand(0, 6), Slot = slot };
            PickTarget(s);
            _sqs.Add(s);
            return s;
        }
        void PickTarget(Sq s) { s.Tx = R.Rand(FX0, FX1); s.Ty = R.Rand(FY0, FY1); s.Mode = "walk"; }
        void Bubble(Sq s, string mood) { s.Bub = R.Clock; s.BubMood = mood; }
        /// <summary>A wobble now (+ squashed, − stretched) or a little hop (motion only: ParkArt.Jelly / Hop).</summary>
        void Bump(Sq s, double amp) { s.BumpAt = R.Clock; s.BumpAmp = amp; }
        void HopUp(Sq s) { s.HopAt = R.Clock; }

        public void Demo(ParkRun run)
        {
            R = run; _sqs.Clear();
            for (int i = 0; i < 5; i++) { var s = Make(POOL[i], 240 + i * 200, 560 + (i % 2) * 70); s.Mode = "idle"; s.Wait = 99; }
            _sqs[1].Worry = 0.55; _sqs[3].Worry = 0.2;
        }

        public void Begin(ParkRun run)
        {
            R = run; _sqs.Clear();
            _hugs = 0; _combo = 0; _bestCombo = 0; _lastHug = -99; _nextWorry = 1.6; _drag = null; _target = null; _hinted = false;
            var keys = R.Shuffle(POOL);
            for (int i = 0; i < 5; i++) { var s = Make(keys[i], 220 + i * 210 + R.Rand(-40, 40), R.Rand(FY0 + 20, FY1 - 20)); s.Mode = "idle"; s.Wait = R.Rand(0.2, 1.5); }
        }

        // ---- the rules
        void StartWorry()
        {
            var c = _sqs.FindAll(s => Calm(s) && s.Glow <= 0 && s.Mode != "hug" && s.Mode != "enter" && s != _drag);
            if (c.Count == 0) return;
            var w = R.Pick(c); w.Worry = 0.04; Bump(w, -0.14);   // a startle
            R.Sfx("blip", 0.7);
        }

        void BurstTears(Sq s)
        {
            s.Mode = "cry"; s.CryT = 2.4; s.Worry = 0; Bump(s, 0.24);
            Bubble(s, "sad");
            R.Hurt();
            R.Sfx("st_ouch"); R.Sfx("fail");
            _combo = 0;
            if (R.Level >= PanicLevel)
                foreach (var o in _sqs)
                    if (o != s && Calm(o) && o.Glow <= 0 && Dist(o, s) < 190 && o.Mode != "hug") o.Worry = Math.Max(o.Worry, 0.22);
        }
        static double Dist(Sq a, Sq b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

        void Hug(Sq a, Sq b)
        {
            double w = Math.Max(a.Worry, b.Worry);
            a.HugDir = a.X < b.X ? -1 : 1;
            a.X = ParkRun.Clamp(b.X + a.HugDir * (b.W * Depth(b.Y) * 0.52 + a.W * Depth(b.Y) * 0.32), FX0 - 40, FX1 + 40); a.Y = b.Y + 2;
            b.HugDir = -a.HugDir;
            a.Mode = b.Mode = "hug"; a.HugT = b.HugT = 1.1; a.Worry = b.Worry = 0; a.CatchT = b.CatchT = 0;
            double mx = (a.X + b.X) / 2, my = Math.Min(HeadY(a), HeadY(b));
            R.Burst("heart", mx, my + 30, 12, 130, 30);
            R.Sfx("sd_squeak"); R.Sfx("fs_heart");
            _combo = R.T - _lastHug < 3 ? _combo + 1 : 1; _lastHug = R.T; _bestCombo = Math.Max(_bestCombo, _combo); _hugs++;
            bool late = w > 0.75;
            long pts = R.Add((10 + Math.Round(w * 30) + (late ? 25 : 0)) * _combo);
            R.Points(pts, mx, my - 10, late ? "#d1307a" : "#c02bd9");
            if (late) R.Float("Just in time!", mx, my - 70, "#8e1580");
            if (_combo >= 2) { R.Float("COMBO x" + _combo, 640, 250, "#c02bd9", true); R.Sfx("sd_star1", 1 + _combo * 0.08); }
            Bubble(a, "happy"); Bubble(b, "happy");
            _hinted = true;
            R.Success();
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
            s.Mode = "idle"; s.Wait = R.Rand(0.6, 1.4); Bump(s, 0.22);
            if (o == null) { R.Sfx("st_land"); return; }
            if (Worried(s) && Worried(o))
            {
                R.Float("They need a calm friend!", (s.X + o.X) / 2, HeadY(o) - 20, "#5a6f9a");
                R.Sfx("sd_wrong");
                s.X += s.X < o.X ? -60 : 60;
            }
            else if (Worried(s) || Worried(o)) Hug(s, o);
            else { R.Sfx("st_bounce"); s.X += s.X < o.X ? -50 : 50; Bump(s, 0.26); Bump(o, 0.12); }
        }
        public void Key(string k) { }

        // ---- each frame
        public void Step(double dt)
        {
            if (R.Over) { foreach (var s in _sqs) s.Phase += dt; return; }
            int want = (int)Math.Round(R.At(5, 10.4));
            if (_sqs.Count < want)
            {
                var used = new HashSet<string>(); foreach (var q in _sqs) used.Add(q.Key);
                var free = new List<string>(); foreach (var p in POOL) if (!used.Contains(p)) free.Add(p);
                bool left = R.Chance(0.5);
                var s = Make(R.Pick(free), left ? -80 : 1360, R.Rand(FY0 + 40, FY1));
                s.Mode = "enter"; s.Tx = left ? R.Rand(180, 500) : R.Rand(780, 1100); s.Ty = s.Y;
                R.Sfx("sd_hop");
            }
            _nextWorry -= dt;
            if (_nextWorry <= 0) { StartWorry(); _nextWorry = R.At(5.5, 1.1) * R.Rand(0.75, 1.25); }
            double grow = 1 / R.At(13, 4.8);
            foreach (var s in _sqs)
            {
                s.Phase += dt;
                if (s.Glow > 0) s.Glow -= dt;
                if (Worried(s)) { s.Worry += grow * dt * (s.Mode == "drag" ? 0.6 : 1); if (s.Worry >= 1) BurstTears(s); }
                if (s.Mode == "cry") { s.CryT -= dt; if (s.CryT <= 0) { s.Mode = "idle"; s.Wait = 0.5; } }
                if (s.Mode == "hug") { s.HugT -= dt; if (s.HugT <= 0) { s.Mode = "idle"; s.Wait = R.Rand(0.3, 1); s.Glow = 8; HopUp(s); } }
                if (s.Mode == "walk" || s.Mode == "enter")
                {
                    double dx = s.Tx - s.X, dy = s.Ty - s.Y, d = Math.Sqrt(dx * dx + dy * dy);
                    double sp = (s.Mode == "enter" ? 150 : 70) * (1 - 0.45 * s.Worry);
                    if (d < 4) { if (s.Mode == "enter") HopUp(s); else Bump(s, 0.08); s.Mode = "idle"; s.Wait = R.Rand(0.6, 2.6); }
                    else { s.X += dx / d * Math.Min(d, sp * dt); s.Y += dy / d * Math.Min(d, sp * dt); }
                }
                else if (s.Mode == "idle") { s.Wait -= dt; if (s.Wait <= 0) PickTarget(s); }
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
            // worry spreads by touch (rain clouds); a glowing friend soothes
            foreach (var c in _sqs)
            {
                if (c.Mode == "cry") continue;
                if (Worried(c))
                {
                    foreach (var g in _sqs)
                        if (g.Glow > 0 && g != c && Dist(g, c) < 120)
                        {
                            c.Worry -= 0.22 * dt;
                            if (c.Worry <= 0.02) { c.Worry = 0; Bubble(c, "happy"); HopUp(c); R.Sfx("fs_heart"); long p = R.Add(5); R.Points(p, c.X, HeadY(c), "#c02bd9"); }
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
            double t = R.Clock;
            foreach (var s in order) DrawSq(c, s, t);
            // the calm meter (bottom left)
            int calmN = 0; foreach (var s in _sqs) if (s.Worry == 0 && s.Mode != "cry") calmN++;
            int n = _sqs.Count;
            c.Ui("calm", ParkCanvas.K("calm", calmN, n), 250, 46, s =>
            {
                s.Box(0, 0, 250, 46, new SquishSquad.Ui.BoxStyle { Background = ParkArt.Glass, Radius = 999, BorderWidth = 3, BorderColor = "rgba(255,255,255,0.92)" });
                s.Text("CALM", 16, 15, ParkArt.Text(16, "#ffffff", ParkArt.Nun));
                s.Text(calmN + "/" + n, 66, 13, ParkArt.Text(20, "#ffffff"));
                s.Box(108, 16, 126, 14, new SquishSquad.Ui.BoxStyle { Background = "rgba(255,255,255,0.25)", Radius = 6 });
                if (calmN > 0) s.Box(108, 16, (float)(126.0 * calmN / Math.Max(1, n)), 14, new SquishSquad.Ui.BoxStyle { Gradient = new[] { "#8fd0ff", "#ff9ad8" }, GradientAngle = 90, Radius = 6 });
                return s;
            }, ParkCanvas.At(22, 654), 1, 4);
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
            double lift = 0, sx = 1, sy = 1, rot = 0, tx = 0;
            if (s.Mode == "walk" || s.Mode == "enter")
            {
                // footfalls: up and stretched mid-stride, squashed as it lands, leaning the way it goes
                var st = ParkArt.Step(ph * 9 * (s.Mode == "enter" ? 1.3 : 1) * (1 - 0.3 * w), 10);
                lift = st.lift; sx = 1 + st.sq; sy = 1 - st.sq;
                rot = Math.Sin(ph * 9) * 3 + Math.Sign(s.Tx - s.X) * 4;
            }
            else { double b = Math.Sin(ph * 2.4) * 0.025; sx = 1 + b; sy = 1 - b; }   // breathing
            if (s.Mode == "drag")
            {
                // dangling: stretched, swinging a little, its feet trailing
                lift = 26 + Math.Sin(ph * 10) * 3; sx = 0.93; sy = 1.09; rot = Math.Sin(ph * 6) * 6;
            }
            if (s.Mode == "hug")
            {
                // lean in and squeeze, a squeeze-squeeze in the middle, ease back out
                double into = 1.1 - s.HugT, q = Math.Sin(Math.Min(1, into / 0.22) * Math.PI / 2) * (s.HugT < 0.2 ? s.HugT / 0.2 : 1);
                double pulse = into > 0.3 && into < 0.9 ? Math.Sin((into - 0.3) / 0.6 * Math.PI * 2) * 0.05 : 0;
                sx = 1 + 0.12 * q + pulse; sy = 1 - 0.1 * q - pulse; rot = s.HugDir * -10 * q; tx = s.HugDir * -12 * q;
            }
            // the wobble after a bump, the happy hop
            double j = ParkArt.Jelly(t - s.BumpAt, s.BumpAmp);
            var hop = ParkArt.Hop((t - s.HopAt) / 0.55, 38);
            j += hop.sq; lift += hop.lift;
            sx *= 1 + j; sy *= 1 - j;
            if (s.Mode == "cry") { double b = Math.Abs(Math.Sin(ph * 14)); sy = 1 - 0.06 * b; sx = 1 + 0.05 * b; }
            if (w > 0 && s.Mode != "hug") tx += Math.Sin(ph * 55) * (1 + 4 * w);
            double bw = s.W * k, bh = H0 * k;
            // the shadow (pink and glowing under a drop target)
            bool tgt = _target == s;
            c.Svg(ParkCanvas.N(id, "sh"), tgt ? "hugsh|t" : "hugsh", 120, 30, () => ParkArt.Shadow(120, 30, tgt ? "rgba(255,92,198,0.75)" : "rgba(91,58,41,0.30)", tgt ? "sht" : "sh"),
                ParkCanvas.Mid(s.X, s.Y + 2, 120, 30) * Affine.Translate(60, 15) * Affine.ScaleBy(bw * (tgt ? 1.3 : 0.72) * (s.Mode == "drag" ? 1 : 1 - Math.Min(0.4, lift / 90)) / 120, s.Mode == "drag" ? 0.7 * k : k) * Affine.Translate(-60, -15), s.Mode == "drag" ? 0.6 : 1, 4);
            // the glow behind a happy hugger
            if (s.Glow > 0 || s.Mode == "hug")
            {
                double ga = s.Mode == "hug" ? 1 : Math.Min(1, s.Glow / 1.5) * (0.75 + 0.25 * Math.Sin(t * 5));
                c.Svg(ParkCanvas.N(id, "gl"), "huggl", 100, 100, () => "<defs><radialGradient id=\"g\"><stop offset=\"0\" stop-color=\"#fff6a8\" stop-opacity=\".95\"/><stop offset=\".5\" stop-color=\"#ffa8e4\" stop-opacity=\".55\"/><stop offset=\"1\" stop-color=\"#ffa8e4\" stop-opacity=\"0\"/></radialGradient></defs><circle cx=\"50\" cy=\"50\" r=\"50\" fill=\"url(#g)\"/>",
                    ParkCanvas.Mid(s.X + tx, s.Y - bh * 0.5 - lift, 100, 100, bh * 1.35 / 100), ga, 0);
            }
            string mood = s.Mode == "cry" || (w > 0.35 && s.Mode != "hug") ? "sad" : (s.Mode == "hug" || s.Glow > 0) ? "happy" : "idle";
            c.Img(id, ParkRoster.Body(s.Key, mood), bw, bh, ParkCanvas.Feet(s.X, s.Y, bw, bh, sx, sy, rot, lift, tx));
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
                double ck = 0.55 + 0.6 * w, cx = s.X + tx, cy = s.Y - bh * 0.96 - lift * 0.8;
                var cm = Affine.Translate(cx, cy) * Affine.Rotate(Math.Sin(ph * 3) * 4) * Affine.ScaleBy(ck * k, ck * k) * Affine.Translate(-60, -83);
                bool rain = w > 0.5 && R.Level >= RainLevel;
                if (rain)
                    for (int i = 0; i < 2; i++)
                    {
                        double u = ((t + i * 0.27) % 0.55) / 0.55;
                        c.Svg(ParkCanvas.N(ParkCanvas.N(id, "dr"), i), "hugdrops", 120, 16, () => Drops, cm * Affine.Translate(0, 66 + u * 22), 1 - u, 2);
                    }
                c.Svg(ParkCanvas.N(id, "cl"), ParkCanvas.K("hugcloud", shade), 120, 92, () => CloudSvg(shade), cm, 1, 4);
                if (w > 0.8)
                {
                    double b = (t % 0.9) / 0.9; bool on = (b > 0.61 && b < 0.76) || (b > 0.85 && b < 0.93);
                    if (on) c.Svg(ParkCanvas.N(id, "bo"), "hugbolt", 28, 34, () => Bolt, cm * Affine.Translate(48, 58), 1, 2);
                }
            }
            // a face bubble over the head (happy after a hug, sad when crying)
            double ba = R.Clock - s.Bub;
            if (ba >= 0 && ba < 1.4)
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
            foreach (var s in _sqs) if (Worried(s) && s.Mode != "hug" && s.Mode != "enter" && (w == null || s.Worry > w.Worry)) w = s;
            if (w == null) return false;
            foreach (var s in _sqs) if (!Worried(s) && s.Mode != "hug" && s.Mode != "cry" && s.Mode != "enter" && s.Mode != "drag" && (c == null || Dist(s, w) < Dist(c, w))) c = s;
            if (c == null) return false;
            x0 = c.X; y0 = c.Y - 40; x1 = w.X + (c.X < w.X ? -10 : 10); y1 = w.Y - 40;
            return true;
        }
    }
}
