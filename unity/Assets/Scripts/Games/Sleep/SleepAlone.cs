// Shh! Sleepover with one squishy (2026-12-28, the user: "the animations are not good ... not realistic enough", "the pillow ...
// can't be on his body. It has to be either in his hands or on the ground", "1 player 1 pillow"):
//   - one pillow, always the same one: under its head in bed, on the mattress beside it, in its paws, or in the air on its way
//     between them (Pil: a picture drawn once, moved; while it's held, the rig's own prop part draws it, under the paws);
//   - it dances its own dance (the rig's "dance": each creature's own, as in the house), its paws free, the pillow lying there;
//   - then it bends for the pillow, takes it by its end, swings it up over its head, both paws on it, steps from side to side
//     under it, throws it up and catches it, and swings it down on the mattress, where it stays; and it dances again;
//   - or it jumps on the pillow as it lies there: a trampoline, and off again (all those whose paws don't get over their head).
// Whatever it's doing it can break off at any moment (the finger let go, somebody at the door): the pillow goes on from where
// it is. The arms' extension (RiveRig.setArmExt) is on only while it handles the pillow: the dance is as it is elsewhere.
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
        const int ADance = 0, AGrab = 1, ALift = 2, ASway = 3, AToss = 4, ASway2 = 5, ASmash = 6, AHop = 7;
        static readonly string[] AloneName = { "dance", "grab", "lift", "sway", "toss", "sway", "smash", "hop" };
        static readonly double[] AloneDur = { 4.5, 0.72, 0.55, 2, 1.3, 1, 1.05, 2.5 };
        static readonly double[] HopT = { 0.22, 0.68, 1.16, 1.72, 2.2 }, HopH = { 66, 52, 74, 58 };
        const double Beat = 0.5;          // (the dances' own beat, 120 a minute)
        const double PilK = 1.28;         // (the held pillow: this much bigger than the fight's, the size of the one in bed)
        const double Grabbed = 0.72, Thrown = 0.39, Caught = 0.76, Struck = 0.5, Dropped = 0.56;

        // the loose pillow: where it is, and on its way from where to where
        sealed class Pil
        {
            public ScreenPiece P, Shadow;
            public double X, Y, R, FX, FY, FR, TX, TY, TR, T, Dur, H; public bool Going, Home = true, Held, Air;
            public double Floor;   // (the mattress's height under it: its shadow's)
            public void Go(double x, double y, double r, double dur, double h) { FX = X; FY = Y; FR = R; TX = x; TY = y; TR = r; T = 0; Dur = dur; H = h; Going = true; Held = false; }
        }
        readonly Pil _pil = new Pil(); readonly Spr _pilSq = new Spr(420, 14);   // (its squash under a landing)
        int _aPart; double _aT, _aBeatT; int _aBeat; double _aD = 1; bool _aSoon, _aHopNext, _aDid, _aDid2; string _aRig = "idle";

        double HomeX(Cr c) => c.B0; const double HomeY = 300;
        double SideX(Cr c) => c.F0 + _aD * 116; const double SideY = 377;

        void BeginAlone()
        {
            SleepLink.Reach = false; _pilOnce = false; _aRig = "idle"; _aPart = ADance; _aT = 0; _aD = 1; _aSoon = _aHopNext = false; _restIn = false; _calLx = _calLy = _calRx = _calRy = 0; _pilSq.X = _pilSq.V = 0; _pil.P = null;
            if (!Alone) return;
            var c = _cr[0];
            _pil.P = Drawn("sl pillow 0", $"<g transform=\"scale({SleepArt.F(c.F2 / 100 * PilK)})\">" + SleepArt.HugPillow(c.Pc) + "</g>", -56, -38, 112, 76);
            _pil.Shadow = Pic("sl pillow shadow", "fx-shadow", 104, 24);
            _pil.X = HomeX(c); _pil.Y = HomeY; _pil.R = -3; _pil.Going = _pil.Held = _pil.Air = false; _pil.Home = true; _pil.Floor = HomeY;
        }
        void AloneRig(Cr c, string move) { if (_aRig == move) return; _aRig = move; c.Rig.Play(move); }
        void AlonePart(Cr c, int part) { _aPart = part; _aT = 0; _aDid = _aDid2 = false; if (part == ADance) { _aBeatT = 0; _aBeat = 0; } }

        // the held pillow's middle on the stage (where the last step had it)
        void HeldAt(Cr c, out double x, out double y) { if (c.Link.HasG) World(c, c.Link.GcX, c.Link.GcY, out x, out y); else { x = _pil.X; y = _pil.Y; } }
        // out of its paws: the loose one takes over where it was
        void LetGoPillow(Cr c)
        {
            if (!_pil.Held) return;
            HeldAt(c, out _pil.X, out _pil.Y); _pil.R = c.Ga + c.Wr - 90 * Math.Sign(c.Ga == 0 ? 1 : c.Ga); _pil.Held = false; c.Pa = 0; c.HasGa = c.HasGb = false;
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
            // where its paws and its head's top are at rest, read as it sleeps
            var L = c.Link;
            if (cov >= 1 && L.HasPts && !_oOpen && Math.Abs(c.Ch[Ch.Turn]) < 0.02) { _restIn = true; _r0x = L.LX; _r0y = L.LY; _r1x = L.RX; _r1y = L.RY; _rtx = L.TX; _rty = L.TY; }
            SleepLink.Reach = cov <= 0 && _aPart != ADance && _aPart != AHop;
            c.Link.Over = _pil.Held && _aPart != AGrab && _aPart != ASmash && !(_aPart == ALift && _aT < AloneDur[ALift] * 0.62);
            var p = _pil;
            if (p.Going)
            {
                p.T += dt; double u = Math.Min(1, p.T / p.Dur);
                // (thrown: it comes down where the paws are by now)
                if (p.Air && c.Link.HasPts) World(c, (c.Link.LX + c.Link.RX) / 2, (c.Link.LY + c.Link.RY) / 2 - 10, out p.TX, out p.TY);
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

        // both paws up at the pillow's lower edge, just over its head: how far that is from where each rests (read as it slept),
        // put right by what the rig then made of it (a turned head, a paw that goes its own way)
        bool _restIn; double _r0x = 30, _r0y = 66, _r1x = 70, _r1y = 66, _rtx = 50, _rty = 18, _calLx, _calLy, _calRx, _calRy;
        const double Apart = 22, OverTop = 12;
        void Up2(Cr c, Pose P, double k, double dx, double dyL, double dyR, double dt, bool fix)
        {
            var L = c.Link; double tx = L.HasPts ? L.TX : _rtx, ty = L.HasPts ? L.TY : _rty;
            if (fix && L.HasPts && dt > 0)
            {
                double g = 1 - Math.Exp(-9 * dt);
                _calLx = Clamp(_calLx + (tx - Apart + dx - L.LX) * g, -26, 26); _calLy = Clamp(_calLy + (ty - OverTop + dyL - L.LY) * g, -34, 26);
                _calRx = Clamp(_calRx + (tx + Apart + dx - L.RX) * g, -26, 26); _calRy = Clamp(_calRy + (ty - OverTop + dyR - L.RY) * g, -34, 26);
            }
            _uLx = tx - Apart + dx - _r0x + _calLx; _uLy = ty - OverTop + dyL - _r0y + _calLy; _uRx = tx + Apart + dx - _r1x + _calRx; _uRy = ty - OverTop + dyR - _r1y + _calRy;
            if (k <= 0) return;
            var e = P.E; e[Ch.HLx] = Lerp(e[Ch.HLx], _uLx, k); e[Ch.HLy] = Lerp(e[Ch.HLy], _uLy, k); e[Ch.HRx] = Lerp(e[Ch.HRx], _uRx, k); e[Ch.HRy] = Lerp(e[Ch.HRy], _uRy, k); e[Ch.HLz] = e[Ch.HRz] = 14;
        }
        double _uLx, _uLy, _uRx, _uRy;
        // the near / far paw alone towards its place up there
        void UpNear(Pose P, double k) { var e = P.E; if (_aD > 0) { e[Ch.HRx] = Lerp(e[Ch.HRx], _uRx, k); e[Ch.HRy] = Lerp(e[Ch.HRy], _uRy, k); } else { e[Ch.HLx] = Lerp(e[Ch.HLx], _uLx, k); e[Ch.HLy] = Lerp(e[Ch.HLy], _uLy, k); } }
        void UpFar(Pose P, double k) { _aD = -_aD; UpNear(P, k); _aD = -_aD; }

        static readonly double[]
            GrDx = Kt("[[0, 0], [0.4, 30, 'io'], [1, 32]]"), GrUp = Kt("[[0, 0], [0.18, 9, 'o'], [0.38, 0, 'i']]"),
            GrRot = Kt("[[0, 0], [0.2, -4], [0.58, 21, 'io'], [0.7, 22], [1, 14, 'io']]"), GrSq = Kt("[[0, 0.06], [0.2, -0.05], [0.58, 0.17, 'io'], [0.72, 0.17], [1, 0.05]]"),
            GrX = Kt("[[0, 0], [0.16, 3], [0.5, 15, 'io'], [1, 14]]"), GrY = Kt("[[0, 0], [0.16, -6], [0.5, 15, 'io'], [0.8, 15], [1, 8]]"),
            LiDx = Kt("[[0, 32], [1, 0, 'io']]"), LiRot = Kt("[[0, 14], [0.3, 6], [0.62, -7, 'io'], [1, 0]]"), LiSq = Kt("[[0, 0.05], [0.3, 0.13], [0.62, -0.13, 'o'], [0.84, 0.07], [1, 0]]"),
            LiX = Kt("[[0, 14], [0.4, 19, 'io'], [1, 12]]"), LiY = Kt("[[0, 8], [0.4, -16, 'io'], [1, -40]]"),
            LiAng = Kt("[[0, 98], [0.4, 72, 'io'], [0.68, 60], [1, 90, 'io']]"),
            ToY = Kt("[[0, 0], [0.2, 5, 'io'], [0.33, -7, 'i'], [0.46, 3, 'io'], [0.7, -5], [0.79, -5], [0.89, 4, 'io'], [1, 0, 'io']]"),
            ToS = Kt("[[0, 0], [0.2, 0.19, 'io'], [0.34, -0.16, 'i'], [0.46, 0.05], [0.72, -0.03], [0.79, -0.03], [0.89, 0.14, 'io'], [1, 0]]"),
            ToJ = Kt("[[0, 0], [0.25, 0], [0.35, 14, 'o'], [0.45, 0, 'i']]"),
            SmRot = Kt("[[0, 0], [0.32, -13, 'io'], [0.4, -12], [0.5, 22, 'i'], [0.66, 15, 'o'], [1, 0, 'io']]"),
            SmDx = Kt("[[0, 0], [0.32, -14, 'io'], [0.5, 32, 'i'], [0.66, 30], [1, 0, 'io']]"), SmUp = Kt("[[0, 0], [0.26, 0], [0.4, 20, 'o'], [0.5, 0, 'i']]"),
            SmSq = Kt("[[0, 0], [0.24, 0.15, 'io'], [0.4, -0.15, 'o'], [0.52, 0.2, 'i'], [0.72, -0.04], [1, 0]]"),
            SmX = Kt("[[0, 14], [0.4, 14], [0.45, 24, 'l'], [0.5, 17, 'l'], [0.6, 14], [1, 0, 'io']]"),
            SmY = Kt("[[0, -40], [0.4, -40], [0.45, -16, 'l'], [0.5, 13, 'l'], [0.6, 10], [1, 0, 'io']]"),
            SmAng = Kt("[[0, 90], [0.34, 46, 'io'], [0.4, 40], [0.45, 70, 'l'], [0.5, 100, 'l'], [1, 100]]");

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
                if (_pil.Held) { Up2(c, P, 1, 0, 2, 2, dt, false); Grip(P, d * 90, 0); }
                else { Near(P, -9, -12); Far(P, -9, -12); if (_aPart != ADance) AlonePart(c, ADance); }
                if (_pil.Held && _aPart != ASway) AlonePart(c, ASway);
                if (_aPart == AHop) AlonePart(c, ADance);
                return;
            }
            double dur = AloneDur[_aPart], u0 = _aT / dur; _aT += dt * (_aPart == ADance ? 1 : c.Spd * _oSpeed); double u = Math.Min(1, _aT / dur);
            bool At(double a) => u0 < a && u >= a;
            // the beat: a little tune, the mattress giving with it
            if (_aPart == ADance || _aPart == ASway || _aPart == ASway2)
            {
                _aBeatT -= dt;
                if (_aBeatT <= 0) { _aBeatT += Beat; int b = _aBeat++; Play(() => SleepSounds.Tune(b)); _bedV += 12; if (_aPart != ADance && b % 2 == 0) Note(c.Wx - d * c.F2 * 0.5, c.Wy - c.F2 * 0.8); }
            }
            switch (_aPart)
            {
                case ADance:
                    // (the rig's own: nothing of the game's on it)
                    Array.Clear(e, 0, e.Length); P.Rate = 14; AloneRig(c, "dance");
                    if (u >= 1) { if (!_pil.Going) { AloneRig(c, "idle"); bool hop = _aHopNext || !Handy(c); _aHopNext = !hop; AlonePart(c, hop ? AHop : AGrab); } }
                    return;
                case AGrab: // a step over, down to it, its end in the paw
                {
                    P.Dx = d * Ku(GrDx, u); P.Up = Ku(GrUp, u); P.Rot = d * Ku(GrRot, u); P.Sq = Ku(GrSq, u);
                    e[Ch.Lx] = d; e[Ch.Ly] = 0.8; e[Ch.Turn] = d * 0.4 * Sm(0, 0.3, u); e[Ch.Pitch] = 0.25 * Sm(0.2, 0.55, u); e[Ch.Open] = 0.4; e[Ch.EarL] = e[Ch.EarR] = -8 * Sm(0.1, 0.5, u);
                    e[d > 0 ? Ch.FootR : Ch.FootL] = 6 * Math.Sin(Math.PI * Clamp(u / 0.38, 0, 1));
                    Near(P, Ku(GrX, u), Ku(GrY, u)); Far(P, 5 * Sm(0.2, 0.6, u), -7 * Sm(0.2, 0.6, u), 4); P.Rate = 34;
                    if (!_pil.Held && u >= Grabbed) { HoldPillow(c); Play(SleepSounds.Rustle); }
                    if (_pil.Held) Grip(P, d * (96 - Ku(GrRot, u)), 1);
                    else if (c.Link.HasPts && u > 0.62)
                    {
                        // (its end to the paw as the paw closes on it)
                        double k = Sm(0.62, Grabbed, u); World(c, (d > 0 ? c.Link.RX : c.Link.LX) + d * 8.5 * PilK, d > 0 ? c.Link.RY : c.Link.LY, out double wx, out double wy);
                        _pil.X = Lerp(SideX(c), wx, k); _pil.Y = Lerp(SideY, wy, k); _pil.R = d * 5;
                    }
                    break;
                }
                case ALift: // up in an arc at its side, over its head, the other paw to it
                {
                    P.Dx = d * Ku(LiDx, u); P.Rot = d * Ku(LiRot, u); P.Sq = Ku(LiSq, u); P.Up = 9 * Math.Sin(Math.PI * Clamp((u - 0.4) / 0.4, 0, 1));
                    double f = Sm(0.45, 0.9, u); Near(P, Ku(LiX, u), Ku(LiY, u)); Far(P, 5, -7, Lerp(4, 14, f));
                    Up2(c, P, 0, 0, 0, 0, dt, false); UpNear(P, Sm(0.36, 0.8, u)); UpFar(P, f);
                    e[Ch.Ly] = -0.8 * f; e[Ch.Lx] = d * (1 - f); e[Ch.Turn] = d * 0.4 * (1 - f); e[Ch.Pitch] = Lerp(0.1, -0.15, f); e[Ch.Open] = 0.8; e[Ch.Hap] = u > 0.7 ? 1 : 0;
                    Grip(P, d * (Ku(LiAng, u) - Math.Max(0, Ku(LiRot, u))), 1 - Sm(0.66, 1, u)); P.Rate = 40; break;
                }
                case ASway: case ASway2: // from foot to foot under it, the pillow a moment behind
                {
                    double w = _aT / Beat * Math.PI / 2, k = Sm(0, 0.12, u) * (1 - Sm(0.86, 1, u)), s = Math.Sin(w), l = Math.Sin(w - 0.7);
                    P.Dx = 20 * s * k; P.Up = 6 * Math.Abs(Math.Cos(w)) * k; P.Rot = 7 * s * k; P.Sq = 0.05 * Math.Cos(w * 2 + Math.PI) * k;
                    e[Ch.Htilt] = -5 * s * k; e[Ch.Hap] = 1; e[Ch.Open] = 0.55 + 0.2 * Math.Abs(s); e[Ch.Turn] = 0.16 * s * k; e[Ch.FootL] = 6 * Math.Max(0, Math.Cos(w)) * Math.Max(0, s) * 2 * k; e[Ch.FootR] = 6 * Math.Max(0, Math.Cos(w)) * Math.Max(0, -s) * 2 * k;
                    e[Ch.EarL] = e[Ch.EarR] = 7 * Math.Cos(w * 2) * k; e[Ch.Wag] = 12 * s;
                    double lift = 3 * Math.Cos(w * 2) * k;
                    Up2(c, P, 1, 3 * l * k, lift + 4 * l * k, lift - 4 * l * k, dt, true);
                    Grip(P, d * 90 - 9 * l * k, 0); P.Rate = 30; break;
                }
                case AToss: // down, and up it goes; eyes on it; caught
                {
                    P.Sq = Ku(ToS, u); P.Up = Ku(ToJ, u); double y = Ku(ToY, u), up = Sm(0.26, 0.36, u) * (1 - Sm(0.7, 0.8, u));
                    Up2(c, P, 1, 0, y, y, dt, false); e[Ch.Ly] = -1; e[Ch.Pitch] = -0.3 * Sm(0.2, 0.34, u) * (1 - Sm(0.76, 0.9, u)); e[Ch.Open] = u < 0.2 ? 0.2 : 0.9; e[Ch.Hap] = u > 0.76 ? 1 : 0; e[Ch.EarL] = e[Ch.EarR] = -10 * up; P.Rate = 44;
                    if (!_aDid && u >= Thrown)
                    {
                        _aDid = true; LetGoPillow(c); double sx = _pil.X, sy = _pil.Y;
                        _pil.Go(sx, sy, _pil.R + d * 360, (Caught - Thrown) * dur / Math.Max(0.5, c.Spd * _oSpeed), 92); _pil.Air = true; Play(SleepSounds.Whoosh);
                    }
                    if (!_aDid2 && _aDid && (_pil.T >= _pil.Dur || u >= 1)) { _aDid2 = true; HoldPillow(c); _bedV += 30; double v = 0.4; Play(() => SleepSounds.Thump(v)); }
                    if (_pil.Held) Grip(P, d * 90, 0);
                    break;
                }
                case ASmash: // back over its shoulder and down on the mattress: feathers; it stays there
                {
                    P.Dx = d * Ku(SmDx, u); P.Up = Ku(SmUp, u); P.Rot = d * Ku(SmRot, u); P.Sq = Ku(SmSq, u);
                    double f = Sm(0, 0.3, u), end = 1 - Sm(0.7, 1, u); Near(P, Ku(SmX, u), Ku(SmY, u)); Far(P, 5 * end, -8 * end);
                    Up2(c, P, 0, 0, -3, -3, dt, false); UpNear(P, 1 - Sm(0.38, 0.45, u)); UpFar(P, 1 - f);
                    e[Ch.Open] = u < 0.38 ? 0.3 : 1; e[Ch.Hap] = u > 0.5 ? 1 : 0; e[Ch.Turn] = d * (u < 0.4 ? -0.25 : 0.4) * (1 - Sm(0.75, 1, u)); e[Ch.Lx] = d; e[Ch.EarL] = e[Ch.EarR] = u < 0.5 ? 10 : -10 * (1 - Sm(0.6, 0.9, u));
                    P.Rate = u > 0.38 && u < 0.56 ? 70 : 34; P.Trail = u > 0.4 && u < 0.5;
                    if (_pil.Held) Grip(P, d * (Ku(SmAng, u) - Math.Max(0, Ku(SmRot, u))), Sm(0.02, 0.24, u));
                    if (At(0.4)) Play(SleepSounds.Whoosh);
                    if (At(Struck)) { Feathers(SideX(c), SideY + 4, 6, d * 0.4); _bedV += 90; double v = 1; Play(() => SleepSounds.Thump(v)); c.Stop = 0.05; }
                    if (!_aDid && u >= Dropped) { _aDid = true; LetGoPillow(c); _pil.Go(SideX(c), SideY, d * 5, 0.3, 12); }
                    if (At(0.7)) Play(SleepSounds.Giggle);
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
            if (u >= 1) AlonePart(c, _aPart >= ASmash ? ADance : _aPart + 1);
        }
        // (these have no paws to take a pillow with, or wings, flippers and little arms that don't get over their head: measured,
        // bedroom-test pawsup. They never hold it: they jump on it)
        static bool Handy(Cr c) => !(c.Key is "bubbly" or "jelli" or "octo" or "twinkle" or "wishling" or "tilly" or "batty" or "pearl" or "puddles" or "melo" or "pico" or "pip" or "seaturtle" or "shelly");

        /// <summary>The tools: a part of its night begun by name; how far its paws are from their place over its head (its own box).</summary>
        public void TestPart(string part) { var c = _cr[0]; int n = Array.IndexOf(AloneName, part); if (n >= ALift && n <= ASmash) HoldPillow(c); AloneRig(c, part == "dance" ? "dance" : "idle"); AlonePart(c, n); }
        public (double, double, double, double, bool) TestPaws() { var L = _cr[0].Link; return (L.LX - L.TX, L.LY - L.TY, L.RX - L.TX, L.RY - L.TY, L.HasPts); }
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
