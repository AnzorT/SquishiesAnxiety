// Shh! Sleepover with one squishy (2026-12-28, the user: "the animations are not good ... not realistic enough", "the pillow ...
// can't be on his body. It has to be either in his hands or on the ground", "1 player 1 pillow"):
//   - one pillow, always the same one: under its head in bed, on the mattress beside it, in its paws, or in the air on its way
//     between them (Pil: a picture drawn once, moved; while it's held, the rig's own prop part draws it, under the paws);
//   - it dances its own dance (the rig's "dance": each creature's own, as in the house), its paws free, the pillow lying there;
//   - then it jumps down beside the pillow, the mattress throws it up into its paw, and it throws it from one paw to the other
//     (2026-12-28, the user: "I dont like the arm strech, maybe make it so he throws the pillow from one hand to the other"):
//     two high ones, four quicker ones, a big one with a turn under it; the last throw lands on the mattress;
//   - and it jumps on the pillow as it lies there: a trampoline, and off again (those with no paws to hold it do only this).
// Its arms are as they are everywhere else, never stretched: the body does the reaching. Whatever it's doing it can break off
// at any moment (the finger let go, somebody at the door): the pillow goes on from where it is.
// Nothing made a frame.
using System;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using Ch = SquishSquad.Games.Sleep.SleepLink;

namespace SquishSquad.Games.Sleep
{
    public sealed partial class SleepPlay
    {
        /// <summary>One squishy in the bed tonight.</summary>
        bool Alone => _cr.Count == 1;
        const int ADance = 0, AKick = 1, AThrow = 2, ADrop = 3, AHop = 4;
        static readonly string[] AloneName = { "dance", "kick", "throw", "drop", "hop" };
        static readonly double[] AloneDur = { 4.5, 0.95, 1, 0.8, 2.5 };
        // the throws, paw to paw: seconds from the catch before to its own, in the air for, how high (over its head, never across its face)
        static readonly double[] ThrT = { 1, 1, 0.75, 0.75, 0.75, 0.75, 1.2 }, ThrAir = { 0.62, 0.62, 0.52, 0.52, 0.52, 0.52, 0.7 }, ThrH = { 122, 122, 92, 92, 92, 92, 146 };
        const int ThrTurn = 6;            // (the one it turns round under)
        const double HoldA = 60;          // (the held pillow leans this far out from upright)
        static readonly double[] HopT = { 0.22, 0.68, 1.16, 1.72, 2.2 }, HopH = { 66, 52, 74, 58 };
        const double Beat = 0.5;          // (the dances' own beat, 120 a minute)
        const double PilK = 1.28;         // (the held pillow: this much bigger than the fight's, the size of the one in bed)
        const double Landed = 0.42, KickAir = 0.5, LetFall = 0.34;

        // the loose pillow: where it is, and on its way from where to where
        sealed class Pil
        {
            public ScreenPiece P, Shadow;
            public double X, Y, R, FX, FY, FR, TX, TY, TR, T, Dur, H; public bool Going, Home = true, Held, Air;
            public double Floor;   // (the mattress's height under it: its shadow's)
            public void Go(double x, double y, double r, double dur, double h) { FX = X; FY = Y; FR = R; TX = x; TY = y; TR = r; T = 0; Dur = dur; H = h; Going = true; Held = false; }
        }
        readonly Pil _pil = new Pil(); readonly Spr _pilSq = new Spr(420, 14);   // (its squash under a landing)
        int _aPart, _aN; double _aT, _aBeatT; int _aBeat; double _aD = 1; bool _aSoon, _aDid; string _aRig = "idle";

        double HomeX(Cr c) => c.B0; const double HomeY = 300;
        double SideX(Cr c) => c.F0 + _aD * 116; const double SideY = 377;

        void BeginAlone()
        {
            _pilOnce = false; _aRig = "idle"; _aPart = ADance; _aT = 0; _aD = 1; _aSoon = false; _aN = 0; _pilSq.X = _pilSq.V = 0; _pil.P = null;
            if (!Alone) return;
            var c = _cr[0];
            _pil.P = Drawn("sl pillow 0", $"<g transform=\"scale({SleepArt.F(c.F2 / 100 * PilK)})\">" + SleepArt.HugPillow(c.Pc) + "</g>", -56, -38, 112, 76);
            _pil.Shadow = Pic("sl pillow shadow", "fx-shadow", 104, 24);
            _pil.X = HomeX(c); _pil.Y = HomeY; _pil.R = -3; _pil.Going = _pil.Held = _pil.Air = false; _pil.Home = true; _pil.Floor = HomeY;
        }
        void AloneRig(Cr c, string move) { if (_aRig == move) return; _aRig = move; c.Rig.Play(move); }
        void AlonePart(Cr c, int part) { _aPart = part; _aT = 0; _aDid = false; if (part == ADance) { _aBeatT = 0; _aBeat = 0; } }

        // the held pillow's middle on the stage (where the last step had it)
        void HeldAt(Cr c, out double x, out double y) { if (c.Link.HasG) World(c, c.Link.GcX, c.Link.GcY, out x, out y); else { x = _pil.X; y = _pil.Y; } }
        // out of its paws: the loose one takes over where it was
        void LetGoPillow(Cr c)
        {
            if (!_pil.Held) return;
            HeldAt(c, out _pil.X, out _pil.Y); _pil.R = c.Ga + c.Wr - 90 * Math.Sign(c.Ga == 0 ? 1 : c.Ga); _pil.Held = false; c.Pa = 0; c.HasGa = c.HasGb = false;
        }
        // where the pillow's middle is when the paw on side d has it
        void HoldPlace(Cr c, double d, out double x, out double y)
        {
            double a = HoldA * Math.PI / 180, r = SleepLink.TipC * PilK; var L = c.Link;
            World(c, (d > 0 ? L.RX : L.LX) + d * r * Math.Sin(a), (d > 0 ? L.RY : L.LY) - r * Math.Cos(a), out x, out y);
        }
        // off it goes, `air` seconds, `high`; `over`: a whole turn on the way
        void ThrowPillow(Cr c, double to, double air, double high, bool over)
        {
            if (_pil.Held) LetGoPillow(c);
            double end = (90 - HoldA) * to * -1, r = _pil.R % 360; if (r > 180) r -= 360; else if (r < -180) r += 360;
            _pil.R = r; if (over) end += 360 * to;
            _pil.Go(_pil.X, _pil.Y, end, air / Math.Max(0.5, c.Spd * _oSpeed), high); _pil.Air = true;
        }
        void HoldPillow(Cr c) { _pil.Held = _pilOnce = true; _pil.Going = _pil.Air = false; c.Pa = PilK; c.HasGa = c.HasGb = false; }

        /// <summary>Every frame, before its pose: up or on its way to bed, and the pillow with it.</summary>
        void StepAlone(Cr c, double cov, double dt)
        {
            bool home = !G.Held || _oSlink > 0;
            if (home != _pil.Home)
            {
                LetGoPillow(c); _pil.Home = home; _pil.Air = false;
                if (home) { _pil.Go(HomeX(c), HomeY, -3, 0.42, 46); AloneRig(c, "idle"); }
                else { _pil.Go(SideX(c), SideY, _aD * 5, 0.46, 58); AlonePart(c, ADance); if (_aSoon) _aT = AloneDur[ADance] - 1.5; _aSoon = !_aSoon; }
            }
            if (cov > 0) AloneRig(c, "idle");
            _pilSq.Step(0, dt);
            c.Link.Tip = true;
            var p = _pil;
            if (p.Going)
            {
                p.T += dt; double u = Math.Min(1, p.T / p.Dur);
                // (thrown: it comes down where the paw it's for is by now; turning round under it, where it'll be)
                if (p.Air && c.Link.HasPts && (_aPart != AThrow || _aN != ThrTurn || u > 0.72))
                {
                    double to = _aPart == AThrow ? -_aD : _aD; HoldPlace(c, to, out double wx, out double wy);
                    double k = _aPart == AThrow && _aN == ThrTurn ? 1 - Math.Exp(-16 * dt) : 1; p.TX = Lerp(p.TX, wx, k); p.TY = Lerp(p.TY, wy, k);
                }
                if (p.Air) { p.X = Lerp(p.FX, p.TX, u); p.Y = Lerp(p.FY, p.TY, u) - 4 * u * (1 - u) * p.H; p.R = Lerp(p.FR, p.TR, u); }   // (thrown: a plain fall)
                else
                {
                    // over to its place, down, and one little bounce
                    double a = Math.Min(1, u / 0.72), b = Clamp((u - 0.72) / 0.28, 0, 1);
                    p.X = Lerp(p.FX, p.TX, a + 0); p.Y = Lerp(p.FY, p.TY, a) - 4 * a * (1 - a) * p.H - 4 * b * (1 - b) * p.H * 0.09; p.R = Lerp(p.FR, p.TR, a) + 5 * Math.Sin(Math.PI * b) * (1 - b);
                }
                p.Floor = Lerp(p.Home ? SideY : HomeY, p.TY, u);
                if (u >= 1 && !p.Air) p.Going = false;
            }
        }

        // a table at u, 0 to 1. (SleepSquad's K, as the prototype's kv, is for tables in milliseconds: over shorter gaps than 1 it creeps,
        // then jumps to the next key.)
        static double Ku(double[] T, double u)
        {
            int n = T.Length / 4; if (u <= T[0]) return T[1];
            for (int i = 1; i < n; i++) { double b = T[i * 4]; if (u <= b) { double a = T[i * 4 - 4], v = T[i * 4 - 3]; return v + (T[i * 4 + 1] - v) * Ez((int)T[i * 4 + 3], (u - a) / Math.Max(1e-6, b - a)); } }
            return T[n * 4 - 3];
        }
        // a paw's place, outwards and down from where it rests: the one on the pillow's side, the other
        void Near(Pose P, double x, double y, double z = 14) { if (_aD > 0) { P.E[Ch.HRx] = x; P.E[Ch.HRy] = y; P.E[Ch.HRz] = z; } else { P.E[Ch.HLx] = -x; P.E[Ch.HLy] = y; P.E[Ch.HLz] = z; } }
        void Far(Pose P, double x, double y, double z = 14) { if (_aD > 0) { P.E[Ch.HLx] = -x; P.E[Ch.HLy] = y; P.E[Ch.HLz] = z; } else { P.E[Ch.HRx] = x; P.E[Ch.HRy] = y; P.E[Ch.HRz] = z; } }

        static readonly double[]
            KiDx = Kt("[[0, 0], [0.12, -4], [0.42, 34, 'io'], [0.6, 32], [1, 14, 'io']]"), KiUp = Kt("[[0, 0], [0.12, 0], [0.28, 34, 'o'], [0.42, 0, 'i']]"),
            KiSq = Kt("[[0, 0], [0.12, 0.16, 'io'], [0.26, -0.13, 'o'], [0.4, -0.05], [0.47, 0.22, 'o'], [0.64, -0.07, 'io'], [0.8, 0], [1, 0]]"),
            KiRot = Kt("[[0, 0], [0.12, -5], [0.3, 7, 'io'], [0.44, 10], [0.7, -3, 'io'], [1, 4, 'io']]"),
            DrSq = Kt("[[0, 0], [0.2, 0.15, 'io'], [0.36, -0.1, 'o'], [0.55, 0.04], [1, 0]]");

        /// <summary>Up, on its own: what it's doing now.</summary>
        void AlonePose(Cr c, double t, double dt, Pose P)
        {
            Base(P, null); var e = P.E; double d = _aD;
            if (_oFrozen || _oScared)
            {
                // somebody's there: stock still, all eyes, whatever it was at (the pillow where it is: in its paws or on the bed)
                AloneRig(c, "idle"); Array.Clear(e, 0, e.Length);
                e[Ch.Wide] = 1; e[Ch.Open] = _oFrozen ? 0.5 : 0.2; e[Ch.Mw] = -0.38; e[Ch.Lx] = 1; e[Ch.Turn] = 0.25; e[Ch.EarL] = e[Ch.EarR] = 8; e[Ch.Teary] = _oFrozen && _oSlinkT > 0.9 ? 1 : 0; e[Ch.Frown] = _oFrozen ? 0.5 : 0;
                P.Sq = -0.05 + 0.012 * Math.Sin(t * 50); P.Dx = Math.Sin(t * 55) * 0.8; P.Rate = 26;
                if (_pil.Air) { _pil.Air = false; _pil.Go(SideX(c), SideY, d * 5, 0.4, 20); }
                if (_pil.Held) { Near(P, 9, -9); Far(P, -9, -12); Grip(P, d * HoldA, 1); P.Dx += 14 * d; if (_aPart == ADrop) AlonePart(c, AThrow); _aT = 0; }
                else { Near(P, -9, -12); Far(P, -9, -12); if (_aPart != ADance) AlonePart(c, ADance); }
                return;
            }
            double spd = c.Spd * _oSpeed, dur = _aPart == AThrow ? ThrT[_aN] : AloneDur[_aPart], u0 = _aT / dur; _aT += dt * (_aPart == ADance ? 1 : spd); double u = Math.Min(1, _aT / dur);
            bool At(double a) => u0 < a && u >= a;
            // the beat: a little tune, the mattress giving with it
            if (_aPart == ADance || _aPart == AThrow)
            {
                _aBeatT -= dt;
                if (_aBeatT <= 0) { _aBeatT += Beat; int b = _aBeat++; Play(() => SleepSounds.Tune(b)); _bedV += 12; if (_aPart != ADance && b % 2 == 0) Note(c.Wx - d * c.F2 * 0.5, c.Wy - c.F2 * 0.8); }
            }
            switch (_aPart)
            {
                case ADance:
                    // (the rig's own: nothing of the game's on it)
                    Array.Clear(e, 0, e.Length); P.Rate = 14; AloneRig(c, "dance");
                    if (u >= 1) { if (!_pil.Going) { AloneRig(c, "idle"); AlonePart(c, Handy(c) ? AKick : AHop); } }
                    return;
                case AKick: // a jump down beside it: up it flies off the mattress, and into the paw
                {
                    P.Dx = d * Ku(KiDx, u); P.Up = Ku(KiUp, u); P.Rot = d * Ku(KiRot, u); P.Sq = Ku(KiSq, u); P.Rate = 40;
                    double air = 4 * Clamp((u - 0.12) / 0.3, 0, 1) * (1 - Clamp((u - 0.12) / 0.3, 0, 1)), f = Sm(Landed, 0.7, u);
                    e[Ch.Lx] = d; e[Ch.Ly] = u < 0.5 ? 0.7 : -0.7; e[Ch.Turn] = d * 0.3 * Sm(0, 0.2, u); e[Ch.Open] = u < 0.4 ? 0.35 : 0.85; e[Ch.EarL] = e[Ch.EarR] = -12 * air; e[Ch.FootL] = e[Ch.FootR] = 5 * air;
                    Near(P, 9 * Math.Max(air, f), -8 * air - 9 * f); Far(P, 7 * air, -7 * air - 3 * f);
                    if (!_aDid && u >= Landed)
                    {
                        _aDid = true; ThrowPillow(c, d, KickAir, 78, true); _pil.TX = c.F0 + d * 84; _pil.TY = 290;
                        _bedV += 95; double v = 0.8; Play(() => SleepSounds.Thump(v)); Play(SleepSounds.Whoosh);
                    }
                    if (_aDid && _pil.T >= _pil.Dur) { Catch(c, 0.35); Grip(P, d * HoldA, 1); AlonePart(c, AThrow); _aN = 0; _aBeatT = Beat; _aBeat = 0; return; }
                    if (u >= 1) return;   // (its pillow is on its way down)
                    break;
                }
                case AThrow: // caught, the paw gives with it, and over it goes to the other paw; the body goes with it
                {
                    double air = ThrAir[_aN], r = 1 - air / dur, big = Clamp(ThrH[_aN] / 120, 0.7, 1.2); bool turn = _aN == ThrTurn;
                    double h = Clamp(u / r, 0, 1), give = Math.Sin(Math.PI * Math.Min(1, h / 0.85)), a = Clamp((u - r) / (1 - r), 0, 1), up = Math.Sin(Math.PI * Clamp((u - r * 0.86) / (1 - r * 0.86) / 0.7, 0, 1));
                    P.Dx = 14 * d * (1 - 2 * Sm(0.02, 0.9, a)); P.Rot = d * (4 + 5 * give * big) * (1 - 2 * Sm(0.02, 0.9, a)); P.Rate = 46;
                    P.Sq = (0.13 * give - 0.11 * up) * big; P.Up = (turn ? 26 : 7) * up * big;
                    e[Ch.Hap] = big > 0.9 && a > 0 ? 0 : 1; e[Ch.Open] = 0.45 + 0.4 * up; e[Ch.Lx] = d * (1 - 2 * a); e[Ch.Ly] = -0.9 * Math.Sin(Math.PI * a) * big; e[Ch.Pitch] = -0.2 * Math.Sin(Math.PI * a) * big;
                    e[Ch.Turn] = 0.22 * d * (1 - 2 * a); e[Ch.Htilt] = -4 * d * (1 - 2 * a); e[Ch.EarL] = e[Ch.EarR] = -9 * up * big + 7 * give * big; e[Ch.Wag] = 10 * d * (1 - 2 * a);
                    e[d > 0 ? Ch.FootL : Ch.FootR] = 6 * give * big;
                    if (turn) e[Ch.Spin] = -d * 360 * EzS.At(Clamp(a / 0.68, 0, 1));
                    Near(P, 9, -9 + 13 * give * big - 7 * up * (1 - a)); Far(P, 3 + 6 * Sm(0, 0.5, a), -2 - 7 * Sm(0, 0.6, a));
                    if (!_aDid && u >= r)
                    {
                        _aDid = true; double sx = c.Wx; ThrowPillow(c, -d, air, ThrH[_aN], big > 0.9); _pil.TX = 2 * sx - _pil.X - 14 * d; _pil.TY = _pil.Y;
                        if (big > 0.9) Play(SleepSounds.Whoosh);
                    }
                    if (_aDid && _pil.T >= _pil.Dur)
                    {
                        // (in the other paw: it's the near one now)
                        Catch(c, 0.2 + 0.15 * big); _aD = -d; bool last = _aN >= ThrT.Length - 1; AlonePart(c, last ? ADrop : AThrow); _aN = last ? 0 : _aN + 1;
                        Near(P, 9, -9); Far(P, 3, -2); Grip(P, _aD * HoldA, 1); return;
                    }
                    if (_pil.Held) Grip(P, d * HoldA, 1);
                    if (u >= 1) return;
                    break;
                }
                case ADrop: // and an easy one out to its side, onto the mattress
                {
                    double f = Sm(LetFall, 0.6, u); P.Sq = Ku(DrSq, u); P.Dx = 14 * d * (1 - Sm(0.5, 1, u)); P.Rot = d * (4 + 5 * Sm(0, 0.36, u)) * (1 - Sm(0.5, 1, u)); P.Rate = 40;
                    Near(P, 9 * (1 - Sm(0.6, 1, u)), (-9 + 11 * Math.Sin(Math.PI * Clamp(u / LetFall, 0, 1)) - 4 * Math.Sin(Math.PI * f)) * (1 - Sm(0.6, 1, u))); Far(P, 3 * (1 - u), -2 * (1 - u));
                    e[Ch.Lx] = d; e[Ch.Ly] = u < 0.5 ? -0.4 : 0.8; e[Ch.Turn] = 0.25 * d; e[Ch.Hap] = u > 0.8 ? 1 : 0; e[Ch.Open] = 0.7;
                    if (!_aDid && u >= LetFall) { _aDid = true; LetGoPillow(c); double r = _pil.R % 360; _pil.R = r > 180 ? r - 360 : r < -180 ? r + 360 : r; _pil.Go(SideX(c), SideY, d * 5, 0.5, 46); }
                    if (_pil.Held) Grip(P, d * HoldA, 1);
                    if (At(0.8)) { double v = 0.45; Play(() => SleepSounds.Thump(v)); Feathers(SideX(c), SideY + 4, 3, 0); }
                    break;
                }
                case AHop: // up on the pillow, a bounce, a bounce right round, and off
                {
                    // (each jump: from, to, how high, when it leaves and lands, in the part's own seconds)
                    double T = _aT; int j = T < HopT[1] ? 0 : T < HopT[2] ? 1 : T < HopT[3] ? 2 : 3; double a = HopT[j], b = HopT[j + 1], v = Clamp((T - a) / (b - a), 0, 1), air = 4 * v * (1 - v), on = 116 * d;
                    double x0 = j == 0 ? 0 : on, x1 = j == 3 ? 0 : on, g0 = j == 0 ? 0 : -11, g1 = j == 3 ? 0 : -11;
                    if (T < a) { v = 0; air = 0; }
                    P.Dx = Lerp(x0, x1, v); P.Up = Lerp(g0, g1, v) + HopH[j] * air - 7 * Math.Max(0, _pilSq.X) * (Math.Abs(P.Dx) > 90 ? 1 : 0);
                    double land = double.PositiveInfinity; for (int i = 1; i <= 4; i++) if (T >= HopT[i]) land = T - HopT[i];
                    double sit = land < 0.16 ? Math.Sin(Math.PI * land / 0.16) : 0;
                    P.Sq = T < a ? 0.2 * Math.Sin(Math.PI / 2 * T / a) : 0.2 * sit - 0.13 * air * (v < 0.5 ? 1 : 0.6);
                    P.Rot = (j == 0 ? 9 : j == 3 ? -9 : 0) * d * Math.Sin(Math.PI * 2 * v) * 0.8; e[Ch.Spin] = j == 2 ? d * 360 * EzS.At(v) : 0;
                    e[Ch.Lx] = j == 0 ? d : j == 3 ? -d : 0; e[Ch.Turn] = (j == 0 ? 0.3 : j == 3 ? -0.3 : 0) * d * (T < HopT[4] ? 1 : 0); e[Ch.Ly] = j == 0 && v < 0.5 ? 0.5 : 0;
                    e[Ch.ArmL] = e[Ch.ArmR] = 78 * air; e[Ch.HLy] = e[Ch.HRy] = -7 * air; e[Ch.FootL] = e[Ch.FootR] = 5 * air; e[Ch.EarL] = e[Ch.EarR] = v < 0.5 ? -13 * air : 13 * air; e[Ch.Open] = 0.35 + 0.6 * air; e[Ch.Hap] = j > 0 ? 1 : 0; P.Rate = 48;
                    double T0 = u0 * dur;
                    for (int i = 0; i < 4; i++)
                    {
                        if (T0 < HopT[i] && T >= HopT[i] && i == 0) Play(SleepSounds.Whoosh);
                        if (T0 < HopT[i + 1] && T >= HopT[i + 1])
                        {
                            double loud = i < 3 ? 0.75 : 0.5; Play(() => SleepSounds.Thump(loud)); _bedV += 80;
                            if (i < 3) { _pilSq.V = 9; Feathers(c.F0 + on, SideY + 4, i == 2 ? 5 : 3, 0); Note(c.F0 + on + (i % 2 == 0 ? 60 : -60), c.F1 - 100); }
                        }
                    }
                    if (At(0.8)) Play(SleepSounds.Giggle);
                    break;
                }
            }
            if (u >= 1) AlonePart(c, _aPart == ADrop ? AHop : ADance);
        }
        void Catch(Cr c, double loud) { HoldPillow(c); _bedV += 60 * loud; Play(() => SleepSounds.Thump(loud)); }
        // (these have no paws to take a pillow with: they jump on it)
        static bool Handy(Cr c) => !(c.Key is "bubbly" or "jelli" or "octo" or "twinkle" or "wishling");

        /// <summary>The tools: where the pillow is.</summary>
        public (bool, double, double, bool, double, double, bool) TestPillow() { var c = _cr[0]; HeldAt(c, out double x, out double y); return (_pilDrawn, _pil.X, _pil.Y, c.Link.HasG, x, y, _pil.Held); }
        bool _pilDrawn, _pilOnce;
        /// <summary>The loose pillow's piece (its shadow under it on the mattress).</summary>
        void AddPillow(System.Collections.Generic.List<ScreenPiece> L)
        {
            _pilDrawn = false; var p = _pil; if (p.P == null) return;
            if (p.Held && !_pilOnce) return;   // (just taken: both this once, in the same place, so it's never missing while the rig's step catches up)
            _pilOnce = false;
            _pilDrawn = true;
            if (!p.Home || p.Going)
            {
                double up = Math.Max(0, p.Floor - p.Y);
                double sh = 0.24 * (1 - Clamp(up / 130, 0, 0.8)) * (p.Home ? 1 - Clamp(p.T / p.Dur, 0, 1) : p.Going && !p.Air ? Clamp(p.T / p.Dur, 0, 1) : 1);
                if (sh > 0.005) { p.Shadow.Transform = St(p.X, (p.Air ? SideY : p.Floor) + 24) * Affine.ScaleBy(0.86, 0.6) * Affine.Translate(-52, -12) * _ik; p.Shadow.Opacity = (float)sh; L.Add(p.Shadow); }
            }
            p.P.Transform = St(p.X, p.Y + _bedX * 0.6) * Affine.Translate(0, 24 * _pilSq.X) * Affine.ScaleBy(1 + 0.35 * _pilSq.X, 1 - _pilSq.X) * Affine.Rotate(p.R) * Affine.Translate(-56, -38) * _ik; L.Add(p.P);
        }
    }
}
