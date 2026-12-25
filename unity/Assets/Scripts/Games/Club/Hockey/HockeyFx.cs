// Air Hockey's arenas (index.html "arenas": the owner, 2026-12-10, "LEDs and stuff, each player has a really cool
// customised arena"): each rival's own lights, escalating with rarity (Mittens cosy bulbs, Bao chasing red/gold LEDs and
// lanterns and steam, Peachy blossoms and sparkle, Ribbit fireflies and mist and comets, Tutti lasers and rainbow
// everything): the LEDs along the rail tops, the far goal's and the strip along our near edge (chasing in the rival's
// pattern, a ripple from where the puck hits, a flash in the scorer's colour after a goal, a shimmer at match point),
// the soft glow under the table, the string lights' twinkle, the signs' flicker, the marquee's name and its chasing
// bulbs, the theme's extras. Ported from fxSetup / ledPaths / ledV / ledAt / arenaLeds / fxRip / fxGoal / fxStep /
// fxBack / rainbowRails: the same maths, drawn as quads into HockeyBatch (the sketch drew the same sprites with
// drawImage; its `lighter` blend is a plain one here, as the gem jar's). Pure C#.
using System;
using static SquishSquad.Games.Club.Hockey.HockeyArt;

namespace SquishSquad.Games.Club.Hockey
{
    public sealed class HockeyFx
    {
        const double W = StageW, R = HockeySim.R, CY = HockeySim.CY, PR = HockeySim.PR, SLOT = HockeySim.SLOT;
        const double MQx = 760, MQy = 29, MQw = 310, MQh = 38;   // (MQy 8 -> 29: the sign on the back orb's line, the user 2026-12-15; moved in the room pictures too)
        static readonly int[] Halo = Cell("halo"), Core = Cell("core"), Soft = Cell("soft"), Star4 = Cell("star4"), Fire = Cell("fire"), Sq = Cell("sq"), Petal = Cell("petal"), Beam = Cell("beam");
        static readonly int[][] Cand = { Cell("cand0"), Cell("cand1"), Cell("cand2"), Cell("cand3") };
        static int[] Cell(string n) => HockeyArtData.Atlas.TryGetValue(n, out var c) ? c : new[] { 0, 0, 1, 1 };
        static readonly byte[] Petals = Hex("#ffb4c8");

        public Rival Rv = RIV[0];
        // S: the clock, the chase's phase, the goal's flash, its colour, the match point's tension, the four ripples
        public double T, Ph, Fl, Tens;
        public bool RainR;
        byte[] _fs;   // the flash's colour (null: none yet)
        public int MqGoal = -1;   // the marquee shows GOAL! (0) / OH NO! (1) during a flash
        readonly double[] _ripC = new double[4], _ripT = { 9, 9, 9, 9 }, _ripA = new double[4];
        int _ri;
        byte[][] _pal;   // the sprites' colours (2, or the rainbow's 12)
        int _ns;
        // the LED paths (ledPaths): the rails, the far goal, our near strip, the marquee's rim
        readonly double[] _lx = new double[80], _ly = new double[80], _lr = new double[80];
        int _n, _nl, _nf, _nr;
        readonly double[] _gx = new double[9], _gy = new double[9], _gr = new double[9];
        readonly double[] _qx = new double[30], _qy = new double[30], _qr = new double[30];
        int _qn;
        readonly double[] _mx = new double[60], _my = new double[60];
        int _mn;
        // the string lights and lanterns (dress: swag / lantern)
        readonly double[] _bx = new double[64], _by = new double[64], _br = new double[64], _ba = new double[64];
        readonly int[] _bk = new int[64]; readonly bool[] _big = new bool[64];
        int _bn;
        // Tutti's rails (railPts): three quads of 4 points
        readonly double[][] _rail = new double[3][];
        static readonly byte[][] Rainbow = MakeRainbow();
        static byte[][] MakeRainbow() { var r = new byte[12][]; for (int i = 0; i < 12; i++) r[i] = Hsl(i * 30, .6); return r; }
        static readonly byte[][] BeamHue = MakeBeams();
        static byte[][] MakeBeams() { var r = new byte[12][]; for (int i = 0; i < 12; i++) r[i] = Hsl(i * 30, .7); return r; }
        static readonly double[] Bxs = { 150, 430, 740, 1020 }, SteamX = { 70, 1100, 590 }, SteamY = { 290, 290, 150 };

        public HockeyFx() { Setup(RIV[0]); }

        /// <summary>fxSetup + ledPaths + the dressing's lights for a rival.</summary>
        public void Setup(Rival rv)
        {
            Rv = rv; T = 0; Ph = 0; Fl = 0; _fs = null; RainR = false; MqGoal = -1;
            _pal = rv.Mode == "rain" ? Rainbow : rv.Pal; _ns = _pal.Length;
            for (int i = 0; i < 4; i++) _ripT[i] = 9;
            Paths();
            _bn = 0;
            if (rv.K == "mittens") Swag(0, W, 62, 13, 4, 34, 2, 10);
            else if (rv.K == "peachy") Swag(0, W, 66, 10, 6, 38, 2, 8);
            else if (rv.K == "bao") { double[,] L = { { 30, 50 }, { 62, 30 }, { 420, 64 }, { 458, 44 }, { 700, 66 }, { 736, 46 }, { 1112, 36 }, { 1146, 58 } }; for (int i = 0; i < 8; i++) Lantern(L[i, 0], L[i, 1], 15); }
            // the rail tops (buildBg0's railPts)
            double RA = -36, RB = R + RW;
            _rail[0] = Quad4(RA, -HALF - RW, RB, -HALF - RW, RB, -HALF, RA, -HALF, RZ);
            _rail[1] = Quad4(RA, HALF + RW, RB, HALF + RW, RB, HALF, RA, HALF, RZ);
            _rail[2] = Quad4(R, -HALF - RW, RB, -HALF - RW, RB, HALF + RW, R, HALF + RW, RZ);
        }
        static double[] Quad4(double a0, double c0, double a1, double c1, double a2, double c2, double a3, double c3, double z) =>
            new[] { PXs(a0, c0), PYs(a0, z), PXs(a1, c1), PYs(a1, z), PXs(a2, c2), PYs(a2, z), PXs(a3, c3), PYs(a3, z) };

        void Swag(double x0, double x1, double y0, double sag, double sw, double gap, int ncol, double r)
        {
            double w = (x1 - x0) / sw; int j = 0;
            for (double x = x0 + gap / 2; x < x1; x += gap, j++)
            {
                if (_bn >= _bx.Length) break;
                double y = y0 + sag * Math.Sin(Math.PI * ((x - x0) % w) / w) + 5;
                _bx[_bn] = x; _by[_bn] = y; _br[_bn] = r; _bk[_bn] = j % ncol; _ba[_bn] = .9; _big[_bn] = false; _bn++;
            }
        }
        void Lantern(double x, double len, double r)
        {
            _bx[_bn] = x; _by[_bn] = len + r; _br[_bn] = r * 2.4; _bk[_bn] = 0; _ba[_bn] = .5; _big[_bn] = true; _bn++;
        }

        void Paths()
        {
            const int nl = 22; double RA = -36, RB = R + RW, Z = RZ;
            _n = 0;
            void Add(double a, double c) { _lx[_n] = PXs(a, c); _ly[_n] = PYs(a, Z); _lr[_n] = 15 * Sc(a); _n++; }
            for (int i = 0; i < nl; i++) Add(RA + 8 + i * (RB - RA - 16) / (nl - 1), -HALF - RW / 2);
            _nl = nl; int n1 = _n;
            for (double c = -HALF - RW / 2; c <= HALF + RW / 2 + 1; c += 48) if (Math.Abs(c) > SLOT + 14) Add(R + RW / 2, c);
            _nf = _n - n1;
            for (int i = 0; i < nl; i++) Add(RB - 8 - i * (RB - RA - 16) / (nl - 1), HALF + RW / 2);
            _nr = nl;
            for (int i = 0; i < 9; i++) { double a = R + 7, c = -SLOT + 18 + i * (2 * SLOT - 36) / 8; _gx[i] = PXs(a, c); _gy[i] = PYs(a, RZ); _gr[i] = 11 * Sc(a); }
            _qn = 0; double yq = PYs(RA, 8) + 15;
            // (none over our own goal's mouth: 2026-12-15, the user)
            double gm = PXs(RA, SLOT) - SX0 + 14;
            for (double x = 22; x < W - 10 && _qn < 30; x += 46) { if (Math.Abs(x - SX0) < gm) continue; _qx[_qn] = x; _qy[_qn] = yq; _qr[_qn] = 17; _qn++; }
            _mn = 0;
            for (double x = MQx + 10; x < MQx + MQw - 6; x += 21) { _mx[_mn] = x; _my[_mn] = MQy - 1; _mn++; }
            for (double y = MQy + 9; y < MQy + MQh - 4; y += 9) { _mx[_mn] = MQx + MQw + 1; _my[_mn] = y; _mn++; }
            for (double x = MQx + MQw - 10; x > MQx + 6; x -= 21) { _mx[_mn] = x; _my[_mn] = MQy + MQh + 1; _mn++; }
            for (double y = MQy + MQh - 9; y > MQy + 4; y -= 9) { _mx[_mn] = MQx - 1; _my[_mn] = y; _mn++; }
        }

        // ---- the chase patterns (ledV): the brightness 0..1.2, the sprite's colour in _k ----
        int _k;
        double LedV(double i, int n, double ph, string m)
        {
            double v;
            if (m == "warm") { v = .5 + .4 * Math.Sin(ph * .4 + i * 1.9); _k = (int)i & 1; }
            else if (m == "two") { double k = ((i - ph) % 8 + 8) % 8; v = k < 3 ? 1 - k * .27 : .3; _k = (int)Math.Floor((i - ph) / 8) & 1; }
            else if (m == "comet") { double d1 = ((ph - i) % n + n) % n, d2 = ((ph + n / 2.0 - i) % n + n) % n, a = Math.Exp(-d1 / 5), b = Math.Exp(-d2 / 5); v = .2 + .8 * Math.Max(a, b); _k = a >= b ? 0 : 1; }
            else { v = .75 + .25 * Math.Sin(ph * .5 - i * .7); _k = (((int)(i * .6 + ph * .3)) % 12 + 12) % 12; }
            return v;
        }
        byte[] Spr(int k) => _pal[k % _ns];

        // a glow (glowSpr: the coloured halo, the white core), its middle at x, y, r its radius
        static void Glow(HockeyBatch b, double x, double y, double r, byte[] col, double a)
        {
            b.Quad(Halo, x - r, y - r, 2 * r, 2 * r, col, a);
            b.Quad(Core, x - r, y - r, 2 * r, 2 * r, HockeyBatch.White, a);
        }

        void LedAt(HockeyBatch b, double x, double y, double r, int i, double v)
        {
            byte[] sp;
            if (Fl > .05)
            {
                // a goal (2026-12-15, the user: "a full leds run ... or flashing really hard"): for 0.5 s every light comes on
                // in a run out from the middle of the table, bigger; then they all strobe hard; then the flash fades as before
                double gt = (GoalFl - Fl) * 1.5, w = Fl > 1 ? 1 : Fl * 2 > 1 ? 1 : Fl * 2;
                if (gt < .5) { double reach = gt / .5 * (W / 2 + 40), d = Math.Abs(x - W / 2); v = d < reach ? 1.2 : v * .25; r *= d < reach && d > reach - 90 ? 1.6 : 1.25; }
                else if (gt < 1.5) { v = Math.Sin(T * 44) > 0 ? 1.2 : .08; r *= 1.3; }
                else v += ((Math.Sin(T * 26 + i * .35) > 0 ? 1.05 : .5) - v) * w;
                sp = RainR ? Rainbow[(i + (int)(T * 18)) % 12] : _fs ?? Spr(_k);
            }
            else sp = Spr(_k);
            if (Tens > .9) v += .12 * Math.Sin(T * 12 + i);
            if (v < .05) return;
            Glow(b, x, y, r, sp, v > 1 ? 1 : v);
        }

        /// <summary>The lights along the rails, the far goal and our near edge (arenaLeds), on the table.</summary>
        public void Leds(HockeyBatch b)
        {
            if (_n == 0) return;
            for (int i = 0; i < _n; i++)
            {
                double v = LedV(i, _n, Ph, Rv.Mode);
                for (int k = 0; k < 4; k++) if (_ripT[k] < .8) { double d = Math.Abs(i - _ripC[k]) - _ripT[k] * 28; v += Math.Exp(-d * d / 5) * (1 - _ripT[k] / .8) * _ripA[k]; }
                LedAt(b, _lx[i], _ly[i], _lr[i], i, v);
            }
            for (int i = 0; i < 9; i++) { double v = LedV(i, 9, -Ph * .6, "two"); LedAt(b, _gx[i], _gy[i], _gr[i], i + 3, .35 + v * .65); }
            for (int i = 0; i < _qn; i++) LedAt(b, _qx[i], _qy[i], _qr[i], i + 5, .12 + LedV(i, _qn, Ph * .8, Rv.Mode) * .55);
        }

        /// <summary>Tutti's rails: a slow rainbow sliding along the rail tops (rainbowRails: the gradient across the screen
        /// from SX0 - 420 to SX0 + 420, cut into slices whose corners carry its colours), and a faint glow on the playfield's
        /// edge.</summary>
        public void RainbowRails(HockeyBatch b, double time)
        {
            double h0 = time * 40;
            for (int r = 0; r < 3; r++)
            {
                var P = _rail[r];
                // (the side rails run along their length; the far one across)
                const int n = 14;
                for (int s = 0; s < n; s++)
                {
                    double u0 = (double)s / n, u1 = (double)(s + 1) / n;
                    double ax = Lerp(P[0], P[2], u0), ay = Lerp(P[1], P[3], u0), bx = Lerp(P[0], P[2], u1), by = Lerp(P[1], P[3], u1);
                    double cx = Lerp(P[6], P[4], u1), cy = Lerp(P[7], P[5], u1), dx = Lerp(P[6], P[4], u0), dy = Lerp(P[7], P[5], u0);
                    b.Four(Sq, ax, ay, bx, by, cx, cy, dx, dy, RailHue(ax, h0), RailHue(bx, h0), RailHue(cx, h0), RailHue(dx, h0), .8);
                }
            }
            // (the playfield's two edges under the side rails, faint: 7 px wide)
            for (int r = 0; r < 2; r++)
            {
                var P = _rail[r];
                double x0 = P[6], y0 = P[7], x1 = P[4], y1 = P[5], len = Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0)), nx = -(y1 - y0) / len * 3.5, ny = (x1 - x0) / len * 3.5;
                const int n = 10;
                for (int s = 0; s < n; s++)
                {
                    double u0 = (double)s / n, u1 = (double)(s + 1) / n, ax = Lerp(x0, x1, u0), ay = Lerp(y0, y1, u0), bx = Lerp(x0, x1, u1), by = Lerp(y0, y1, u1);
                    b.Four(Sq, ax - nx, ay - ny, bx - nx, by - ny, bx + nx, by + ny, ax + nx, ay + ny, RailHue(ax, h0), RailHue(bx, h0), RailHue(bx, h0), RailHue(ax, h0), .28);
                }
            }
        }
        static double Lerp(double a, double b, double t) => a + (b - a) * t;
        readonly byte[][] _hueCache = new byte[64][];
        byte[] RailHue(double x, double h0)
        {
            // (the gradient's 7 stops, hsl(h0 + i 60, 90 %, 68 %), between them in rgb as the canvas does; colours cached by
            // the hue rounded to 6 degrees and the stop: a frame makes none)
            double u = Math.Max(0, Math.Min(1, (x - (SX0 - 420)) / 840)) * 6;
            int i = Math.Min(5, (int)u); double f = u - i;
            var c0 = HueAt(h0 + i * 60); var c1 = HueAt(h0 + (i + 1) * 60);
            int slot = (int)Math.Round(f * 3);
            return Mix(c0, c1, slot / 3.0, i * 4 + slot);
        }
        readonly byte[][] _hues = new byte[60][];
        byte[] HueAt(double h)
        {
            int k = ((int)Math.Round(h / 6) % 60 + 60) % 60;
            return _hues[k] ?? (_hues[k] = Hsl(k * 6, .68, .9));
        }
        readonly byte[][] _mix = new byte[32][];
        byte[] Mix(byte[] a, byte[] b, double t, int slot)
        {
            var m = _mix[slot] ?? (_mix[slot] = new byte[3]);
            for (int j = 0; j < 3; j++) m[j] = (byte)Math.Round(a[j] + (b[j] - a[j]) * t);
            return m;
        }

        /// <summary>A ripple along the rail lights from where the puck is (fxRip).</summary>
        public void Rip(double px, double py)
        {
            if (_n == 0) return;
            int r = _ri = (_ri + 1) & 3; double RA = -36, RB = R + RW, c;
            if (px > R - PR * 2.5) c = _nl + _nf * (.5 + (py - CY) / (2 * (HALF + RW)));
            else if (py < CY) c = Math.Max(0, Math.Min(1, (px - RA) / (RB - RA))) * (_nl - 1);
            else c = _nl + _nf + (1 - Math.Max(0, Math.Min(1, (px - RA) / (RB - RA)))) * (_nr - 1);
            _ripC[r] = c; _ripT[r] = 0; _ripA[r] = .9;
        }

        /// <summary>A goal (fxGoal): the lights flash in the scorer's colour (ours: our mallet's; theirs: the lamp's; Tutti's
        /// goal: the rainbow), the marquee says GOAL! or OH NO!.</summary>
        public void Goal(int who, byte[] ours)
        {
            Fl = GoalFl; RainR = Rv.K == "tutti" && who == 1;
            _fs = who == 0 ? ours : Rv.Lamp; MqGoal = who;
        }
        public byte[] FlashColour => _fs;
        const double GoalFl = 1.4;

        /// <summary>fxStep: the clock, the chase (faster near match point), the flash fading, the ripples.</summary>
        public void Step(double dt, int sc0, int sc1)
        {
            int m = Math.Max(sc0, sc1);
            Tens = m >= HockeySim.WIN - 1 ? 1 : (double)m / HockeySim.WIN * .6;
            T += dt; Ph += dt * Rv.Spd * (1 + 2 * Tens);
            Fl = Math.Max(0, Fl - dt / 1.5);
            for (int i = 0; i < 4; i++) _ripT[i] += dt;
        }

        // ---- the back layer (fxBack), under the fans and the rival ----
        /// <summary>The marquee now: which picture (-1: the name, 0 GOAL!, 1 OH NO!, Tutti's name: 100 + its hue) and its
        /// opacity.</summary>
        public (int which, double a) Marquee()
        {
            bool sh = Fl > .25 && _fs != null;
            if (sh) return (MqGoal, Math.Sin(T * 30) > 0 ? 1 : .55);
            double a = Rv.Mode == "warm" ? .9 : .8 + .2 * Math.Sin(T * 5);
            return (Rv.Mode == "rain" ? 100 + ((int)(T * 3)) % 12 : -1, a);
        }
        /// <summary>A sign's opacity (the two neon signs flicker over their dim copies in the backdrop).</summary>
        public double SignA(int i)
        {
            bool dr = (Rv.K == "ribbit" || Rv.K == "tutti") && ((int)(T * 6 + i * 5)) % 13 == 0;
            return Math.Min(1, (dr ? .25 : .62 + .15 * Math.Sin(T * 2.1 + i)) + Fl * .3);
        }

        /// <summary>The first part of fxBack: the glow under the table, the goal's flash, the string lights, the theme's
        /// beams, stars and fireflies.</summary>
        public void Back1(HockeyBatch b)
        {
            double t = T, fl = Fl, tn = Tens;
            int ci = Rv.Mode == "rain" ? ((int)(t * 1.2)) % 12 : ((int)Math.Floor(t * .35)) % _ns;
            double pu = .5 + .5 * Math.Sin(t * (2 + 3 * tn));
            b.Quad(Soft, 90, 150, 990, 90, _pal[ci], .22 + .18 * pu);
            var c2 = _pal[(ci + 1) % _ns];
            b.Quad(Soft, -110, 200, 300, 260, c2, .16 + .16 * pu); b.Quad(Soft, 980, 200, 300, 260, c2, .16 + .16 * pu);
            if (fl > .02 && _fs != null) { b.Quad(Soft, -250, -120, 1670, 420, _fs, Math.Min(1, fl) * .42); b.Quad(Soft, 60, 120, 1050, 160, _fs, Math.Min(1, fl) * .3); }
            for (int i = 0; i < _bn; i++)
            {
                double tw = .62 + .38 * Math.Sin(t * (_big[i] ? 1.3 : 3.4) + i * 2.3), a = Math.Min(1, _ba[i] * tw * (1 + fl * .7));
                var col = _pal[_bk[i] % _ns];
                if (_big[i]) b.Quad(Soft, _bx[i] - _br[i], _by[i] - _br[i], _br[i] * 2, _br[i] * 2, col, a);
                else Glow(b, _bx[i], _by[i], _br[i], col, a);
            }
            if (Rv.K == "tutti")
            {
                for (int i = 0; i < 4; i++)
                {
                    double ang = Math.Sin(t * (.8 + tn * .8) + i * 1.7) * .55 + (i < 2 ? .25 : -.25);
                    b.Turned(Beam, Bxs[i], -6, ang, -9, 0, 18, 330, BeamHue[(i * 3 + (int)(t * 2)) % 12], .34 + .2 * fl);
                }
                for (int i = 0; i < 10; i++) { double x = (i * 121 + 40) % 1170, y = 22 + (i * 53) % 150, s = .5 + .5 * Math.Sin(t * 3 + i * 1.9); b.Quad(Star4, x - 9, y - 9, 18, 18, HockeyBatch.White, s * .85); }
            }
            else if (Rv.K == "peachy")
            {
                for (int i = 0; i < 14; i++) { double x = (i * 173 + 60) % 1170, y = 14 + (i * 67) % 170, s = Math.Max(0, Math.Sin(t * 2.2 + i * 2.7)), z = 8 + s * 7; b.Quad(Star4, x - z, y - z, z * 2, z * 2, HockeyBatch.White, s * .9); }
            }
            else if (Rv.K == "ribbit")
            {
                for (int i = 0; i < 14; i++)
                {
                    double x = (i * 89 + 30) % 1170 + Math.Sin(t * .45 + i) * 30, y = 96 + (i * 37) % 92 + Math.Cos(t * .37 + i * 2) * 12, a = Math.Max(0, Math.Sin(t * 1.3 + i * 1.7));
                    b.Quad(Fire, x - 9, y - 9, 18, 18, HockeyBatch.White, a * a * .95);
                }
            }
        }

        /// <summary>The second part: the marquee's chasing bulbs, then the theme's steam, mist, petals, rainbow arcs and
        /// candies.</summary>
        public void Back2(HockeyBatch b)
        {
            double t = T, fl = Fl;
            for (int i = 0; i < _mn; i++)
            {
                double v = LedV(i, _mn, Ph * .6, Rv.Mode);
                if (fl > .05) v = Math.Sin(t * 26 + i * .35) > 0 ? 1 : .5;
                var col = fl > .05 && !RainR && _fs != null ? _fs : Spr(_k);
                Glow(b, _mx[i], _my[i], 6, col, Math.Min(1, v));
            }
            if (Rv.K == "bao")
            {
                for (int i = 0; i < 9; i++)
                {
                    int sp = i % 3; double age = (t * .3 + i / 9.0) % 1, x = (sp != 0 ? SteamX[sp - 1] : 60) + Math.Sin(age * 6 + i) * 8, y = (sp != 0 ? SteamY[sp - 1] : 290) - age * 80, z = 16 + age * 30;
                    b.Quad(Soft, x - z, y - z, z * 2, z * 2, HockeyBatch.White, .3 * Math.Sin(Math.PI * age));
                }
            }
            else if (Rv.K == "ribbit")
            {
                for (int i = 0; i < 3; i++) { double x = ((t * 9 + i * 420) % 1700) - 300; b.Quad(Soft, x, 128 + i * 14, 520, 70, HockeyBatch.White, .16); }
            }
            else if (Rv.K == "peachy")
            {
                for (int i = 0; i < 10; i++)
                {
                    double age = (t * .07 + i * .1) % 1, x = (i * 131 + 20) % 1170 + Math.Sin(t * .9 + i) * 34, y = age * 200;
                    b.Turned(Petal, x, y, t * 1.3 + i, -6, -3.4, 12, 6.8, Petals, .8 * Math.Sin(Math.PI * age));
                }
            }
            else if (Rv.K == "tutti")
            {
                // seven rainbow arcs over the far end (stroked 8 px, .55), each a run of short slices
                for (int i = 0; i < 7; i++)
                {
                    var col = HueAt((i * 50 + t * 60) % 360 * 1.0, .62);
                    double r = 262 + i * 8, a0 = Math.PI * 1.02, a1 = Math.PI * 1.98;
                    const int n = 28;
                    for (int s = 0; s < n; s++)
                    {
                        double u0 = a0 + (a1 - a0) * s / n, u1 = a0 + (a1 - a0) * (s + 1) / n;
                        double ix0 = 585 + Math.Cos(u0) * (r - 4), iy0 = 238 + Math.Sin(u0) * (r - 4), ox0 = 585 + Math.Cos(u0) * (r + 4), oy0 = 238 + Math.Sin(u0) * (r + 4);
                        double ix1 = 585 + Math.Cos(u1) * (r - 4), iy1 = 238 + Math.Sin(u1) * (r - 4), ox1 = 585 + Math.Cos(u1) * (r + 4), oy1 = 238 + Math.Sin(u1) * (r + 4);
                        b.Four(Sq, ox0, oy0, ox1, oy1, ix1, iy1, ix0, iy0, col, col, col, col, .55);
                    }
                }
                for (int i = 0; i < 12; i++)
                {
                    double x = ((i * 97 + t * (16 + i % 3 * 6)) % 1250) - 40, y = 34 + (i * 61) % 130 + Math.Sin(t * 1.2 + i) * 14, rr = t * (i % 2 != 0 ? 1 : -1) * .8 + i;
                    b.Turned(Cand[i % 4], x, y, rr, -16, -16, 32, 32, HockeyBatch.White, .9);
                }
            }
        }
        // hsl(h, 100 %, l) cached by the hue rounded to 6 degrees (the arcs' colours: a frame makes none)
        readonly byte[][] _arcHues = new byte[60][];
        byte[] HueAt(double h, double l)
        {
            int k = ((int)Math.Round(h / 6) % 60 + 60) % 60;
            return _arcHues[k] ?? (_arcHues[k] = Hsl(k * 6, l));
        }
    }
}
