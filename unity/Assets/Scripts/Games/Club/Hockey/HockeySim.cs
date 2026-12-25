// Air Hockey's match (2026-12-11, the owner's approved sketch prototypes/air-hockey/index.html, ported line for line):
// the puck, the two mallets, the rival's AI and the match's flow (the 3-2-1 countdown, play, a goal's 1.9 s, the next
// serve, first to 7). The physics is flat: x along the table (0 = our goal, R = the far goal), y across (CY the middle).
// Its step is fixed (1/480 s, the sketch's substep at 60 fps: a frame runs as many as its time holds, the rest carried
// to the next), so it doesn't change with the frame rate; the mallet reaches the finger within the frame (its speed is
// the gap over the frame's time, the sketch's 2026-12-10 rule). Randomness comes from Rnd (the sketch's Math.random) and
// Math.hypot / Math.exp are V8's (Rt.Hypot, FdLibm.Exp), so the same start, inputs and random numbers give the sketch's
// puck path and score to the bit (tools/unity/club-hockey-test check). Sounds and effects go out by the events.
// Pure C# (no UnityEngine).
using System;
using SquishSquad.Creatures.Js;

namespace SquishSquad.Games.Club.Hockey
{
    /// <summary>A rival's play (index.html DIFF): sp max mallet speed (px/s), rt reaction delay (s), err aim error (px),
    /// pred wall-bounce prediction 0..1, home how far from its goal it waits, atk how far past the centre line it dares
    /// to go for a slow puck, bank the chance of a bank shot, pw shot power, slip the chance a second of a small mistake.</summary>
    public sealed class HockeyDiff
    {
        public double Sp, Rt, Err, Pred, Home, Atk, Bank, Pw, Slip;
    }

    public sealed class HockeySim
    {
        public const double L = 0, R = 1000, T = 0, B = 600, CX = 500, CY = 300, PR = 22, MR = 25, SLOT = 100;
        public const int WIN = 7;
        /// <summary>The fixed step (s).</summary>
        public const double Step = 1.0 / 480;

        public static readonly HockeyDiff Mittens = new HockeyDiff { Sp = 430, Rt = .32, Err = 70, Pred = 0, Home = 95, Atk = 0, Bank = 0, Pw = 1.15, Slip = 0 };
        public static readonly HockeyDiff Bao = new HockeyDiff { Sp = 720, Rt = .17, Err = 32, Pred = .5, Home = 80, Atk = 25, Bank = 0, Pw = 1.15, Slip = 0 };
        public static readonly HockeyDiff Peachy = new HockeyDiff { Sp = 1100, Rt = .06, Err = 10, Pred = 1, Home = 70, Atk = 60, Bank = .12, Pw = 1.2, Slip = 0 };
        public static readonly HockeyDiff Ribbit = new HockeyDiff { Sp = 1400, Rt = .03, Err = 5, Pred = 1, Home = 62, Atk = 110, Bank = .3, Pw = 1.3, Slip = .04 };
        public static readonly HockeyDiff Tutti = new HockeyDiff { Sp = 1800, Rt = .004, Err = 1.5, Pred = 1, Home = 55, Atk = 170, Bank = .5, Pw = 1.45, Slip = .1 };
        public static HockeyDiff DiffOf(string k) => k == "bao" ? Bao : k == "peachy" ? Peachy : k == "ribbit" ? Ribbit : k == "tutti" ? Tutti : Mittens;

        public sealed class Body { public double X, Y, Vx, Vy; }
        public sealed class Puff { public double X, Y, T; }

        public enum St { Menu, Count, Play, Goal, Over }

        // ---- the state (the sketch's globals) ----
        public readonly Body Puck = new Body { X = CX, Y = CY }, Me = new Body { X = L + 90, Y = CY }, Op = new Body { X = R - 90, Y = CY };
        public bool PuckShow = true; public double PuckFade = 1;
        /// <summary>Where the finger wants our mallet (table px).</summary>
        public double TgtX = L + 90, TgtY = CY;
        public St Now = St.Menu;
        public readonly int[] Sc = new int[2];
        public double Cd, Gt, GoT;
        public readonly double[] CheerT = new double[2];
        public int LastScorer, LastCount = 4;
        public HockeyDiff D = Mittens;
        /// <summary>Math.random: a number in [0, 1).</summary>
        public Func<double> Rnd;
        readonly Random _r = new Random();

        // the AI's picture of the puck, and its timers (aiThink)
        double _seenX = CX, _seenY = CY, _seenVx, _seenVy, _seenT, _aimErr, _aiX = R - 90, _aiY = CY, _aiS;
        double _blunT, _bankT, _bankW, _stuckT, _acc;
        /// <summary>The puffs where the stuck puck left and reappeared (unstick), at most 8 at a time.</summary>
        public readonly Puff[] Puffs = { new Puff { T = 9 }, new Puff { T = 9 }, new Puff { T = 9 }, new Puff { T = 9 }, new Puff { T = 9 }, new Puff { T = 9 }, new Puff { T = 9 }, new Puff { T = 9 } };

        // ---- what it tells the game (sounds, lights) ----
        /// <summary>The puck off a wall (its speed in): thud + the rail lights' ripple.</summary>
        public Action<double> Thud;
        /// <summary>The puck off a mallet (the speed into it).</summary>
        public Action<double> Clack;
        /// <summary>A ripple along the rail lights from where the puck is (fxRip).</summary>
        public Action<double, double> Rip;
        public Action<int> Beep;   // 660: a count, 990: GO
        public Action<int> Scored; // who: 0 us, 1 the rival
        public Action Finished;

        public HockeySim() { Rnd = () => _r.NextDouble(); }

        static double Cl(double v, double a, double b) => Math.Max(a, Math.Min(b, v));
        static double Hy(double a, double b) => Rt.Hypot(a, b);

        // ---- physics (index.html wallClamp, hit, puckStep, drive) ----------------------------------------------------------
        void WallClamp(Body p)
        {
            double s = 0;
            if (p.Y < T + PR) { p.Y = T + PR; if (p.Vy < 0) { s = -p.Vy; p.Vy = -p.Vy * .93; } }
            else if (p.Y > B - PR) { p.Y = B - PR; if (p.Vy > 0) { s = p.Vy; p.Vy = -p.Vy * .93; } }
            if (Math.Abs(p.Y - CY) >= SLOT - PR * .35)
            {
                if (p.X < L + PR) { p.X = L + PR; if (p.Vx < 0) { s = Math.Max(s, -p.Vx); p.Vx = -p.Vx * .93; } }
                else if (p.X > R - PR) { p.X = R - PR; if (p.Vx > 0) { s = Math.Max(s, p.Vx); p.Vx = -p.Vx * .93; } }
            }
            if (s > 40) { Thud?.Invoke(s); Rip?.Invoke(p.X, p.Y); }
        }

        void Hit(Body m)
        {
            var p = Puck;
            double dx = p.X - m.X, dy = p.Y - m.Y, d = Hy(dx, dy), md = PR + MR;
            if (d < md && d > .001)
            {
                double nx = dx / d, ny = dy / d;
                p.X = m.X + nx * md; p.Y = m.Y + ny * md;
                double vn = (p.Vx - m.Vx) * nx + (p.Vy - m.Vy) * ny;
                if (vn < 0) { p.Vx -= 1.65 * vn * nx; p.Vy -= 1.65 * vn * ny; Clack?.Invoke(-vn); Rip?.Invoke(p.X, p.Y); }
                WallClamp(p);
            }
        }

        int PuckStep(double h)
        {
            var p = Puck;
            p.X += p.Vx * h; p.Y += p.Vy * h;
            double f = FdLibm.Exp(-.3 * h);
            p.Vx *= f; p.Vy *= f;
            WallClamp(p); Hit(Me); Hit(Op);
            double sp = Hy(p.Vx, p.Vy);
            if (sp > 1450) { p.Vx *= 1450 / sp; p.Vy *= 1450 / sp; }
            if (Math.Abs(p.Y - CY) < SLOT - PR * .35) { if (p.X < L - 12) return 1; if (p.X > R + 12) return 0; }
            return -1;
        }

        static void Drive(Body m, double tx, double ty, double sp, double h)
        {
            double dx = tx - m.X, dy = ty - m.Y, d = Hy(dx, dy), mx = sp * h;
            if (d > mx) { dx *= mx / d; dy *= mx / d; }
            m.Vx = dx / h; m.Vy = dy / h; m.X += dx; m.Y += dy;
        }

        // the puck sat still 3 s: it pops back to the middle of its half (unstick)
        void Unstick(double dt)
        {
            var p = Puck;
            if (Now != St.Play || !PuckShow) { _stuckT = 0; return; }
            _stuckT = Hy(p.Vx, p.Vy) < 30 ? _stuckT + dt : 0;
            if (_stuckT < 3) return;
            _stuckT = 0;
            double nx = p.X < CX ? 250 : 750;
            if (Hy(p.X - nx, p.Y - CY) < 60) return;
            AddPuff(p.X, p.Y); AddPuff(nx, CY);
            p.X = nx; p.Y = CY; p.Vx = p.Vy = 0; PuckFade = 0;
        }
        void AddPuff(double x, double y)
        {
            Puff best = Puffs[0];
            foreach (var f in Puffs) if (f.T > best.T) best = f;
            best.X = x; best.Y = y; best.T = 0;
        }

        // ---- the rival (aiThink) ------------------------------------------------------------------------------------------
        void AiThink(double dt, bool active)
        {
            var D = this.D;
            _seenT -= dt; _blunT -= dt; _bankT -= dt;
            // a small mistake now and then (the two top rivals): it keeps looking at a stale picture of the puck for a moment
            if (active && D.Slip != 0 && _blunT <= -.5 && Rnd() < D.Slip * dt) _blunT = .3 + Rnd() * .2;
            if (_seenT <= 0 && _blunT <= 0) { _seenT = D.Rt; _seenX = Puck.X; _seenY = Puck.Y; _seenVx = Puck.Vx; _seenVy = Puck.Vy; _aimErr = (Rnd() * 2 - 1) * D.Err; }
            if (_bankT <= 0) { _bankT = .7; _bankW = Rnd() < D.Bank ? (_seenY < CY ? -1 : 1) : 0; }
            double px = _seenX, py = _seenY, pvx = _seenVx, pvy = _seenVy, ar = PR + MR;
            double tx = R - D.Home, ty = CY, speed = D.Sp * (_blunT > 0 ? .6 : 1);
            var op = Op;
            if (active && PuckShow)
            {
                double ln = CX - 20 - D.Atk;
                bool slow = Hy(pvx, pvy) < 260 || pvx > 0;
                if (px > CX - 20 || (D.Atk != 0 && px > ln && slow && px <= CX + 30))
                {
                    double gx = L - 30, gy = CY + _aimErr;
                    if (_bankW != 0 && px > CX - 20) gy = _bankW < 0 ? T - (gy - T) + (0) : B + (B - gy);
                    double ddx = gx - px, ddy = gy - py, d = Or1(Hy(ddx, ddy)), ux = ddx / d, uy = ddy / d;
                    double wx = px > R - PR - 75 ? 1 : 0, wy = Math.Abs(py - CY) > CY - PR - 75 ? Math.Sign(py - CY) : 0;
                    if ((wx != 0 || wy != 0) && Hy(pvx, pvy) < 180 && px > CX - 20)
                    {
                        // puck on a wall / in a corner: come in from the inside and knock it out along the wall's diagonal
                        double cn = Hy(wx, wy), cx = wx / cn, cy = wy / cn, rx = op.X - px, ry = op.Y - py;
                        bool inside = rx * cx + ry * cy < 0 && Hy(rx, ry) < ar + 55;
                        if (inside) { tx = px + cx * 45; ty = py + cy * 45; speed = Math.Max(speed, 500) * D.Pw; }
                        else { tx = px - cx * (ar + 30); ty = py - cy * (ar + 30); }
                    }
                    else if (px <= op.X + 10)
                    {
                        double mx = px - op.X, my = py - op.Y, md = Or1(Hy(mx, my)), al = (mx * ux + my * uy) / md;
                        if (al > .8) { tx = px + ux * 26; ty = py + uy * 26; speed *= D.Pw; }
                        else { tx = px - ux * (ar + 28); ty = py - uy * (ar + 28); }
                    }
                    else { tx = px + ar * .4; ty = py + (py < CY ? ar + 14 : -(ar + 14)); }
                }
                else
                {
                    double yy = py;
                    if (pvx > 60)
                    {
                        yy = py + pvy * (tx - px) / pvx;
                        const double WD = B - T;
                        yy = ((yy - T) % (2 * WD) + 2 * WD) % (2 * WD);
                        if (yy > WD) yy = 2 * WD - yy;
                        yy += T;
                    }
                    ty = CY + ((py - CY) * .6) * (1 - D.Pred) + (Cl(yy, T, B) - CY) * D.Pred;
                    ty = Cl(ty, CY - 170, CY + 170);
                }
            }
            _aiX = Cl(tx, CX + MR + 3, R - MR); _aiY = Cl(ty, T + MR, B - MR); _aiS = speed;
        }
        // (JS: `x || 1`, NaN and 0 both 1)
        static double Or1(double v) => v == 0 || double.IsNaN(v) ? 1 : v;

        // the frame's steps: our mallet to the finger, the rival's to its target, the puck (live); -1 or who scored
        int Sim(double dt, bool live)
        {
            _acc += dt;
            int n = (int)Math.Floor(_acc / Step + 1e-6);
            _acc -= n * Step;
            if (_acc < 0) _acc = 0;
            int r = -1;
            double mx = Cl(TgtX, L + MR, CX - MR - 3), my = Cl(TgtY, T + MR, B - MR);
            // Dec 10 (owner: 'my mallet moves way slower than my hand'): it reaches the finger within this frame (speed = gap /
            // frame time, spread over the steps so its velocity is the hand's real speed: a gentle push still hits gently),
            // capped only against teleporting
            double msp = Math.Min(9000, Hy(mx - Me.X, my - Me.Y) / Math.Max(dt, 1.0 / 240));
            for (int i = 0; i < n; i++)
            {
                Drive(Me, mx, my, msp, Step);
                Drive(Op, _aiX, _aiY, _aiS != 0 ? _aiS : 600, Step);
                if (live && r < 0) r = PuckStep(Step);
            }
            return r;
        }

        // ---- the match's flow (serve, start, scored, update) ---------------------------------------------------------------
        void Serve(int conceder)
        {
            Puck.X = conceder == 0 ? CX - 190 : CX + 190;
            Puck.Y = CY + (Rnd() - .5) * 140;
            Puck.Vx = Puck.Vy = 0; PuckShow = true;
        }

        /// <summary>A new match against this rival: the 3-2-1 first.</summary>
        public void Start(HockeyDiff d)
        {
            D = d ?? Mittens;
            Sc[0] = Sc[1] = 0; CheerT[0] = CheerT[1] = 0; _stuckT = 0;
            foreach (var f in Puffs) f.T = 9;
            PuckFade = 1;
            Me.X = L + 90; Me.Y = CY; Me.Vx = Me.Vy = 0; Op.X = R - 90; Op.Y = CY; Op.Vx = Op.Vy = 0;
            TgtX = Me.X; TgtY = Me.Y; _aiX = Op.X; _aiY = Op.Y;
            Serve(0);
            Now = St.Count; Cd = 3; LastCount = 4; GoT = 0; _acc = 0;
        }

        /// <summary>Back to the first card (the menu's table at rest).</summary>
        public void ToMenu() { Now = St.Menu; PuckShow = true; }

        void Goal(int who)
        {
            Sc[who]++; LastScorer = who; Now = St.Goal; Gt = 1.9; PuckShow = false; CheerT[who] = 1.9;
            Scored?.Invoke(who);
        }

        /// <summary>One frame of `dt` seconds (the sketch's update; not while paused).</summary>
        public void Update(double dt)
        {
            if (Now == St.Count)
            {
                int k = (int)Math.Ceiling(Cd);
                if (k < LastCount) { LastCount = k; Beep?.Invoke(660); }
                Cd -= dt; AiThink(dt, false); Sim(dt, false);
                if (Cd <= 0) { Now = St.Play; GoT = .7; Beep?.Invoke(990); }
            }
            else if (Now == St.Play)
            {
                Unstick(dt); AiThink(dt, true);
                int r = Sim(dt, true);
                if (r >= 0) Goal(r);
            }
            else if (Now == St.Goal)
            {
                Gt -= dt; AiThink(dt, false); Sim(dt, false);
                if (Gt <= 0)
                {
                    if (Sc[0] >= WIN || Sc[1] >= WIN) { Now = St.Over; Finished?.Invoke(); }
                    else { Serve(1 - LastScorer); Now = St.Play; }
                }
            }
            foreach (var f in Puffs) if (f.T < 9) f.T += dt;
            if (PuckFade < 1) PuckFade = Math.Min(1, PuckFade + dt * 4);
            if (GoT > 0) GoT -= dt;
            CheerT[0] = Math.Max(0, CheerT[0] - dt); CheerT[1] = Math.Max(0, CheerT[1] - dt);
        }

        /// <summary>The puck rushing at OUR goal (fast, in our half) or its path heading into our slot: the crowd's
        /// "excited" (rushing).</summary>
        public bool Rushing()
        {
            if (Now != St.Play || !PuckShow) return false;
            var p = Puck;
            if (p.Vx > -120 || p.X > CX + 160) return false;
            if (p.X < CX && p.Vx < -420) return true;
            double t = p.X / -p.Vx;
            if (t > 1.5) return false;
            const double WD = B - T;
            double y = p.Y + p.Vy * t;
            y = ((y - T) % (2 * WD) + 2 * WD) % (2 * WD);
            if (y > WD) y = 2 * WD - y;
            y += T;
            return Math.Abs(y - CY) < SLOT;
        }

        /// <summary>The finger at stage px (sx, sy) on the 1170 x 540 stage, back through the camera onto the table (ptr).</summary>
        public void Finger(double sx, double sy)
        {
            double d = HockeyArt.F * HockeyArt.CH / Math.Max(30, sy - HockeyArt.Y0);
            TgtX = d - HockeyArt.CB; TgtY = CY + (sx - HockeyArt.SX0) * d / HockeyArt.F;
        }

        /// <summary>The match's stars: a win by 1-2 one, by 3-4 two, by 5 or more three; a loss none.</summary>
        public int Stars => Sc[0] > Sc[1] ? (Sc[0] - Sc[1] >= 5 ? 3 : Sc[0] - Sc[1] >= 3 ? 2 : 1) : 0;
        public bool Won => Sc[0] > Sc[1];
    }
}
