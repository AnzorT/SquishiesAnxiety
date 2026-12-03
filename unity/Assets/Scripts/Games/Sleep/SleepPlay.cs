// Shh! Sleepover's game in Unity (2026-12-01, the user: the bedroom game, its squishies "sleepy and stuff", the
// prototype's game): the rules are SleepEngine (prototypes/sleepover/src/engine.js, exactly), this draws them as the
// prototype's view.js does, over its own bedroom picture (Resources/Sleep, cut from the prototype at 2x):
//   - the player's squad (1..5 squishies, picked before; each on its own live rig): holding fights with pillows (they
//     hop about the mattress, their pillows swinging, bursts and feathers where they hit), letting go each one dives back
//     under the quilt in its own time (the rules' cover, so what you see is what Mama sees: a tired one is slower); under
//     the quilt they sleep, eyes shut, z's floating up;
//   - the quilt as five quilted strips that rise as the squishy at each place gets in (prototype: five soft places);
//   - the door: the light under it and the feet (or paws) in it, coming and going, the handle, the door swinging open on
//     the lit hall and Mama Paws in her nightcap with her candle, looking round; caught, she says who;
//   - the night (dark when they're hiding, lit while they fight), the lamp and the alarm clock (tap them), the string
//     lights, the dark at the edges as she comes closer, the heartbeat;
//   - the HUD: the fun bar and its three stars (Blitz: the night's bar to the next night, and the score), the
//     multiplier, the hearts, the clock (not in Blitz), the hold ring.
// Blitz (2026-12-03) is the nights back to back: when a night's bar fills the rules wait (SleepGame.AtGate), this
// cheers for a moment and tells the host (GateReached), and the host shows the next night's twist, then NextNight.
// The pillow fight's choreography is simpler than the prototype's (squad.js's director, its wind-ups and throws): each one
// hops and swings at its neighbour, with the prototype's bursts, thumps and feathers.
// Pure C# (no UnityEngine): the pieces are kept objects in reused lists, their drawings made once (or once per value:
// the bar's step, the clock's second); each frame only places, opacities and the rigs' moves change (OPTIMIZATION.md).
// Stage px (the prototype's 1170 x 540) map to the screen covering it (Stage); the HUD is anchored to the screen's edges.
using System;
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Games.Sleep
{
    public sealed class SleepPlay
    {
        // ---- the host's ----
        /// <summary>Plays a made-up sound (its samples' maker: SleepSounds).</summary>
        public Action<Func<float[]>> Sound;
        public Action<string> Haptic;
        /// <summary>The level is over (its result is ready to show).</summary>
        public Action Finished;
        /// <summary>Back out of the level (the back orb).</summary>
        public Action Quit;
        /// <summary>Blitz: a night's bar is full (after a moment's cheer): show the next night's twist, then NextNight.</summary>
        public Action GateReached;

        public SleepGame G { get; private set; }
        /// <summary>Blitz's run (else regular mode's night at Diff).</summary>
        public bool Blitz { get; private set; }
        /// <summary>The regular night's difficulty (SleepLevels.Regular; in Blitz each night has its own: G.L.Tier).</summary>
        public SleepDiff Diff { get; private set; } = SleepDiff.Medium;
        /// <summary>Whether the player's finger (or the space key) is down on the room.</summary>
        public bool Hold;
        public bool Done { get; private set; }
        /// <summary>Drawn as it stands, the rules not moving (the intro and result cards over the room).</summary>
        public bool Paused;
        /// <summary>The HUD drawn (not under the cards).</summary>
        public bool ShowHud = true;

        readonly float _w, _h;
        readonly double _k, _ox, _oy, _kh;   // stage px -> dp (covering the screen), the HUD's dp per stage px (fitting it)
        readonly Random _r = new Random();
        double _t0 = -1, _last, _t;   // the game's own clock (s)
        readonly List<ScreenPiece> _list = new List<ScreenPiece>(96);

        public SleepPlay(float wDp, float hDp)
        {
            _w = wDp; _h = hDp;
            _k = Math.Max(wDp / SleepArt.StageW, hDp / SleepArt.StageH);
            _ox = (wDp - SleepArt.StageW * _k) / 2; _oy = (hDp - SleepArt.StageH * _k) / 2;
            _kh = Math.Min(wDp / SleepArt.StageW, hDp / SleepArt.StageH);
            Build();
        }

        // stage px -> screen dp
        Affine Stage => Affine.Translate(_ox + _shakeX * _k, _oy) * Affine.ScaleBy(_k, _k);
        Affine At(double x, double y) => Affine.Translate(_ox + (x + _shakeX) * _k, _oy + y * _k);
        // the HUD: a stage px place anchored to the nearer edges (left / right, top / bottom), or the middle
        Affine Hud(double x, double y, bool midX = false)
        {
            double dx = midX ? _w / 2 + (x - SleepArt.StageW / 2) * _kh : x < SleepArt.StageW / 2 ? x * _kh : _w - (SleepArt.StageW - x) * _kh;
            double dy = y < SleepArt.StageH / 2 ? y * _kh : _h - (SleepArt.StageH - y) * _kh;
            return Affine.Translate(dx, dy);
        }

        // ---- the pieces --------------------------------------------------------------------------------------------------
        ScreenPiece _room, _lights, _clock, _lamp, _pillows, _front, _veil, _hallGlow, _hall, _mama, _cap, _candle, _door, _under, _vig, _bubble;
        readonly ScreenPiece[] _strip = new ScreenPiece[5];
        readonly double[] _stripY0 = new double[5], _stripX0 = new double[5];
        readonly ScreenPiece[] _feet = new ScreenPiece[6];
        ScreenPiece _back, _title, _bar, _mult, _hearts, _clockPill, _ring, _feathersPill, _big, _tip, _score;
        readonly RigSlot _mamaRig = new RigSlot { Key = "mamapaws" };

        ScreenPiece Pic(string id, string res, double x, double y, double w, double h) => new ScreenPiece { Id = id, Picture = "Sleep/" + res, W = (float)(w * _k), H = (float)(h * _k), Margin = 0 };
        ScreenPiece Drawn(string id, string inner, double x0, double y0, double w, double h, string defs = "")
        {
            var (svg, sw, sh) = SleepArt.Scaled(inner, x0, y0, w, h, _k, defs);
            return new ScreenPiece { Id = id, Svg = svg, W = sw, H = sh, Margin = 4 };
        }

        void Build()
        {
            _room = Pic("sl room", "room", 0, 0, 1170, 540); _room.Keep = true;
            _lights = Pic("sl lights", "glow", 354, 32, 596, 62);
            _clock = Pic("sl clock", "clock", 331.5, 253.5, 31, 36);
            _lamp = Drawn("sl lamp", SleepArt.LampGlow, 181, 116, 260, 260, SleepArt.LampDefs);
            _pillows = Pic("sl pillows", "pillows", 427.5, 266, 427, 64.5);
            for (int i = 0; i < 5; i++)
            {
                var (inner, x0, y0, w, h) = SleepArt.QuiltStrip(i);
                _strip[i] = Drawn("sl quilt " + i, inner, x0, y0, w, h, SleepArt.QuiltDefs);
                _stripX0[i] = x0; _stripY0[i] = y0;
            }
            { var (inner, x0, y0, w, h) = SleepArt.QuiltFront(); _front = Drawn("sl quilt front", inner, x0, y0, w, h, SleepArt.QuiltFrontDefs); }
            _veil = new ScreenPiece { Id = "sl night", Svg = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"8\" height=\"8\"><rect width=\"8\" height=\"8\" fill=\"#1a1f80\"/></svg>", W = 8, H = 8, Margin = 0 };
            _hallGlow = Drawn("sl hall glow", SleepArt.HallGlow(), 560, 80, 620, 480, SleepArt.HallDefs);
            _hall = Pic("sl hall", "hall", 949.5, 83.5, 151, 214);
            _mama = new ScreenPiece { Id = "sl mama", Slot = true, Rig = _mamaRig, W = (float)(192 * _k), H = (float)(192 * _k) };
            _cap = new ScreenPiece { Id = "sl cap", W = (float)(140 * _k), H = (float)(100 * _k), Margin = 6 };
            _cap.Svg = SleepArt.Scaled(SleepArt.Inner(SleepArt.Nightcap.Replace("<svg viewBox=\"-60 -60 140 100\" width=\"140\" height=\"100\" overflow=\"visible\">", "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"-60 -60 140 100\" width=\"140\" height=\"100\">")), -60, -60, 140, 100, _k).svg;
            _candle = Drawn("sl candle", $"<g transform=\"scale(1.92)\">{SleepArt.Candle}</g>", -42, -82, 84, 98, SleepArt.CandleDefs);
            _door = Pic("sl door", "door", 949.5, 83.5, 151, 214);
            _under = Drawn("sl under", SleepArt.UnderLight(), SleepArt.DX - 32, SleepArt.DY + SleepArt.DH - 8, SleepArt.DW + 64, 76, SleepArt.UnderDefs);
            for (int i = 0; i < _feet.Length; i++) { double fw = i < 2 ? 21 : 6; _feet[i] = Drawn("sl foot " + i, SleepArt.Foot(fw), -6, -8, fw + 12, 76, SleepArt.UnderDefs); }
            _vig = Drawn("sl vignette", SleepArt.Vignette, 0, 0, 1170, 540, SleepArt.VignetteDefs);
            for (int i = 0; i < _fe.Length; i++) _fe[i] = new Feath { P = Drawn("sl feather " + i, SleepArt.Feather, -12, -18, 24, 38) };
            // the HUD (dp at the HUD's scale)
            _back = new ScreenPiece { Id = "sl back", Svg = SleepArt.BackOrb, W = 62, H = 66, Margin = 2 };
            _title = new ScreenPiece { Id = "sl title", Margin = 4 };
            _bar = new ScreenPiece { Id = "sl bar", Margin = 4 };
            _mult = new ScreenPiece { Id = "sl mult", Margin = 4 };
            _hearts = new ScreenPiece { Id = "sl hearts", Margin = 4 };
            _clockPill = new ScreenPiece { Id = "sl clock pill", Margin = 4 };
            _score = new ScreenPiece { Id = "sl score", Margin = 4 };
            _ring = new ScreenPiece { Id = "sl hold", Margin = 4 };
            _feathersPill = new ScreenPiece { Id = "sl feathers", Margin = 4 };
            _big = new ScreenPiece { Id = "sl big", Margin = 6 };
            _tip = new ScreenPiece { Id = "sl tip", Margin = 6 };
            _bubble = new ScreenPiece { Id = "sl bubble", Margin = 6 };
        }

        // ---- the squad ---------------------------------------------------------------------------------------------------
        sealed class Sq
        {
            public string Key; public int Slot; public ScreenPiece P, Pillow, Shake; public RigSlot Rig;
            public double Fx, Fy, Bx, By, Ph;       // where it fights (feet), where it sleeps (feet), its own phase
            public double Swing, Hit;               // the pillow's swing, a hit's jolt (s left)
            public string Hug;                      // its pillow hugged to the mouth (RigHost.Hug's markup, made once)
            public string Mode;                     // "fight", "dive", "sleep", "caught", "scared"
            public bool Culprit;
        }
        readonly List<Sq> _sq = new List<Sq>(5);
        const double FightS = 146, BedS = 136, TrembleW = 0.36 * FightS;
        static readonly Dictionary<string, double> ArmsUp = new Dictionary<string, double> { ["armL"] = 150, ["armR"] = 150, ["smile"] = 0.4 };
        static readonly Dictionary<string, double> Asleep = new Dictionary<string, double> { ["close"] = 1, ["pitch"] = -0.35, ["htilt"] = 6, ["smile"] = 0.2 };
        // feet at the door while they still fight (the prototype's idlePose, scared: "hiding behind it, stiff, when
        // somebody's at the door"; the user, 2026-12-03: "they hold the pillow close to their mouths"): paws up at the
        // mouth hugging the pillow (Hug: the rig draws it there), eyes wide on the door, mouth small, ears up; a little
        // more than the prototype so it reads as scared in a picture: worried lids, teary; shivering and its marks
        // (PlaceSq, PlaceShake)
        static readonly Dictionary<string, double> Scared = new Dictionary<string, double> { ["wide"] = 1, ["open"] = 0.2, ["mw"] = -0.35, ["lx"] = 1, ["turn"] = 0.3, ["earL"] = 10, ["earR"] = 10, ["sl"] = 0.7, ["teary"] = 0.5, ["sq"] = -0.05, ["hLx"] = 9, ["hLy"] = -14, ["hRx"] = -9, ["hRy"] = -14, ["hLz"] = 14, ["hRz"] = 14 };
        // letting go, diving for the quilt (on the "surprised" move, whose own mouth opens 0.7: "open" takes most of it
        // back): wide eyes on the door, worried lids, teary, mouth turned down, arms in, stretched tall
        static readonly Dictionary<string, double> Diving = new Dictionary<string, double> { ["armL"] = 40, ["armR"] = 40, ["lx"] = 1, ["wide"] = 1, ["sl"] = 1, ["open"] = -0.4, ["frown"] = 1, ["teary"] = 0.8, ["sq"] = -0.08 };
        static readonly Dictionary<string, double> Caught = new Dictionary<string, double> { ["armL"] = 170, ["armR"] = 170, ["wide"] = 1, ["open"] = 0.6 };
        static readonly Dictionary<string, double> MamaLook = new Dictionary<string, double> { ["lx"] = -1, ["ly"] = 0.35 };
        static readonly Dictionary<string, double> MamaMad = new Dictionary<string, double> { ["lx"] = -1, ["ly"] = 0.35, ["frown"] = 0.8, ["smile"] = -0.7 };

        /// <summary>Starts regular mode's night at a difficulty, or Blitz's run, with the picked squad and their energies
        /// (the house's 'e'). `night`: a night of its own instead (the tools: Blitz's twist pictures).</summary>
        public void Begin(bool blitz, SleepDiff diff, IList<string> squad, IReadOnlyDictionary<string, double> energy, double seed, SleepLevel night = null)
        {
            Blitz = blitz; Diff = diff;
            var L = night ?? (blitz ? SleepLevels.Blitz : SleepLevels.Regular(diff));
            G = new SleepGame(L, seed, squad != null && squad.Count > 0 ? squad : null, energy);
            Done = false; _t0 = -1; _over = -1; _gateAt = -1; _caughtBy = default; _bigUntil = 0;
            _sq.Clear();
            int n = G.Sq.Length; double sp = n > 1 ? Math.Min(81, 324.0 / (n - 1)) : 0;
            for (int i = 0; i < n; i++)
            {
                double bx = 640 + (i - (n - 1) / 2.0) * sp;
                var s = new Sq { Key = G.Sq[i].Key, Slot = i, Bx = bx, By = SleepArt.QuiltUp + 0.27 * BedS, Fx = bx + (i % 2 == 0 ? -6 : 6), Fy = n == 5 && i == 4 ? 382 : i % 2 == 0 ? 352 : 432, Ph = _r.NextDouble() * 6.28, Mode = "sleep" };
                s.Rig = new RigSlot { Key = s.Key };
                s.Rig.Play("idle"); s.Rig.SetExt(Asleep);
                s.P = new ScreenPiece { Id = "sl cr " + i + " " + s.Key, Slot = true, Rig = s.Rig, W = (float)(FightS * _k), H = (float)(FightS * _k) };
                var (pil, pw, ph) = SleepArt.Scaled(SleepArt.Pillow(i), -30, -20, 60, 40, _k);
                s.Pillow = new ScreenPiece { Id = "sl pillow " + i, Svg = pil, W = pw, H = ph, Margin = 3 };
                s.Hug = SleepArt.HugPillow(i);
                var (tr, tw, th) = SleepArt.Scaled(SleepArt.Tremble(TrembleW), -TrembleW - 16, -18, 2 * TrembleW + 32, 36, _k);
                s.Shake = new ScreenPiece { Id = "sl shake " + i, Svg = tr, W = tw, H = th, Margin = 3 };
                _sq.Add(s);
            }
            _mamaRig.Play("idle"); _mamaRig.SetExt(MamaLook);
            for (int i = 0; i < _fe.Length; i++) _fe[i].On = false;
            _pops.Clear();
            _nightA = 1; _doorA = 0; _doorV = 0; _hallA = 0; _underA = 0; _mamaA = 0; _vigA = 0; _relief = 0; _shake = 0; _lastMult = 1; _ringAt = 0;
            _titleFor = _barFor = _multFor = _heartsFor = _clockFor = _ringFor = _featFor = _scoreFor = -1;
            Big(Blitz ? "NIGHT 1" : "LIGHTS OUT", 1.3, "#ffffff");
        }

        /// <summary>Blitz: on to the next night (after its twist was shown): the rules' NextNight, everyone back in bed,
        /// the HUD drawn for the new night.</summary>
        public void NextNight()
        {
            if (!Blitz || !G.AtGate) return;
            G.NextNight(); _gateAt = -1; _caughtBy = default; Hold = false;
            for (int i = 0; i < _fe.Length; i++) _fe[i].On = false;
            _pops.Clear(); _relief = 0; _shake = 0; _lastMult = 1; _ringAt = 0;
            _titleFor = _barFor = _multFor = _ringFor = _featFor = _scoreFor = -1;
            Big("NIGHT " + (G.Night + 1), 1.3, "#ffffff");
        }

        // ---- every frame -------------------------------------------------------------------------------------------------
        double _nightA = 1, _doorA, _doorV, _hallA, _underA, _mamaA, _vigA, _relief, _shake, _shakeX, _beat, _ringAt, _hitAt, _over = -1, _gateAt = -1, _zAt;
        int _lastMult = 1, _lastHearts, _lastStars;
        SleepEvent _caughtBy;
        readonly List<SleepEvent> _ev = new List<SleepEvent>(16);

        /// <summary>Moves the game to `now` (ms) and gives this frame's pieces (screen dp, in drawing order).</summary>
        public List<ScreenPiece> Frame(double now)
        {
            if (_t0 < 0) { _t0 = now; _last = now; _lastHearts = G.Hearts; }
            double dt = Math.Min(0.05, Math.Max(0, (now - _last) / 1000)); _last = now; _t = (now - _t0) / 1000;
            // the rules, in small steps (view.js: at most 8 ms each)
            if (G.Over == null && !Paused)
            {
                double ms = dt * 1000;
                while (ms > 0 && G.Over == null) { double d = Math.Min(8, ms); G.Step(d, Hold); ms -= d; }
            }
            _ev.Clear(); _ev.AddRange(G.Events); G.Events.Clear();
            foreach (var e in _ev) Handle(e);
            if (_over > 0 && _t >= _over && !Done) { Done = true; Finished?.Invoke(); }
            if (_gateAt > 0 && _t >= _gateAt) { _gateAt = -1; GateReached?.Invoke(); }
            Animate(Paused ? 0 : dt);
            return Compose();
        }

        void Play(Func<float[]> s) => Sound?.Invoke(s);

        void Handle(SleepEvent e)
        {
            switch (e.Type)
            {
                case SleepEvent.Step: { double near = e.Near; bool soft = e.Soft; Play(() => SleepSounds.Step(near, soft)); break; }
                case SleepEvent.Paw: Play(SleepSounds.Paw); break;
                case SleepEvent.Meow: Play(SleepSounds.Meow); break;
                case SleepEvent.Chime: Play(SleepSounds.Chime); Pop("bong…", 250, 130, 22, "#cfd6ff", 1.9); break;
                case SleepEvent.Handle: Play(SleepSounds.Handle); break;
                case SleepEvent.Open: Play(SleepSounds.Open); break;
                case SleepEvent.Shut: Play(SleepSounds.Shut); if (_caughtBy.Type == null) _relief = 1; _doorV -= 4; break;
                case SleepEvent.Alarm: _ringAt = _t; break;
                case SleepEvent.AlarmOff: _ringAt = 0; Play(SleepSounds.Click); break;
                case SleepEvent.AlarmFail: _ringAt = 0; Pop("Who’s awake?!", 900, 70, 24, "#ffb3a8", 1.1); break;
                case SleepEvent.LampOn: Play(SleepSounds.Click); Pop("click", 312, 196, 18, "#ffe9a8", 0.8); break;
                case SleepEvent.LampOff: Play(SleepSounds.Click); break;
                case SleepEvent.Hold: Play(() => SleepSounds.Lights(true)); Play(SleepSounds.Rustle); Haptic?.Invoke("light"); break;
                case SleepEvent.LetGo: Play(() => SleepSounds.Lights(false)); Play(SleepSounds.Rustle); Play(SleepSounds.Giggle); break;
                case SleepEvent.Perfect: Play(() => SleepSounds.Good(4)); Big("PERFECT!", 1.1, "#ffe27a"); Pop("×" + (int)Math.Floor(G.Mult) + "  +5", 640, 150, 28, "#ffe27a", 1.1); Haptic?.Invoke("success"); break;
                case SleepEvent.Close: Play(() => SleepSounds.Good(2)); Pop("CLOSE!  ×" + (int)Math.Floor(G.Mult) + " kept", 640, 134, 30, "#b6f0a0", 1.1); break;
                case SleepEvent.Safe: Play(SleepSounds.Safe); Pop("safe, but early", 640, 126, 22, "#cfd6ff", 1.1); break;
                case SleepEvent.Again: Pop("phew", 640, 126, 22, "#cfd6ff", 1.1); break;
                case SleepEvent.Fooled:
                    Pop(e.Kind == "cat" ? "Only the cat!" : e.Kind == "walker" ? "Just walking by" : e.Kind == "tease" ? "She changed her mind" : e.Kind == "chime" ? "Only the clock!" : "", 640, 126, 22, "#ffd8e6", 1.1); break;
                case SleepEvent.Caught:
                    _ringAt = 0; Play(SleepSounds.Bad); Haptic?.Invoke("error"); _caughtBy = e; _shake = 0.35;
                    foreach (var s in _sq) s.Culprit = e.Why == "up" && CoverOf(s) < 1;
                    Big("CAUGHT!", 1.9, "#ff8a7a"); break;
                case SleepEvent.Gate:
                    Hold = false; _ringAt = 0;
                    Play(() => SleepSounds.Good(4)); Haptic?.Invoke("success");
                    Big("NIGHT " + (G.Night + 1) + " DONE!", 1.6, "#ffe27a"); Feathers(640, 200, 14, 0);
                    _gateAt = _t + 1.3;
                    break;
                case SleepEvent.Over:
                    Hold = false; _ringAt = 0;
                    if (e.How == "full") { Play(() => SleepSounds.Good(4)); Big("ALL THE FUN!", 1.4, "#ffe27a"); Feathers(640, 200, 14, 0); }
                    else if (e.How == "time") Big("SUNRISE!", 1.2, "#ffe9a8");
                    else Big(Blitz ? "GAME OVER" : "GROUNDED!", 1.2, "#ff8a7a");
                    _over = _t + (e.How == "full" ? 0.9 : 0.6);
                    break;
            }
        }

        double CoverOf(Sq s) => G.Sq[s.Slot].C;
        static double Clamp(double v, double a, double b) => Math.Max(a, Math.Min(b, v));
        static double Lerp(double a, double b, double t) => a + (b - a) * t;
        static double Sm(double a, double b, double v) { double x = Clamp((v - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); }

        void Animate(double dt)
        {
            var V = G.V; string ph = V?.Ph ?? "";
            bool frozen = G.Freeze > 0, opening = ph == "open" || frozen, fight = G.Held && !frozen;
            bool scared = fight && (ph == "stop" && (V.Kind == "mama" || V.Kind == "tease") || ph == "handle");
            // the squad's moves (the rig called only when one changes its mode)
            foreach (var s in _sq)
            {
                double c = CoverOf(s);
                string mode = frozen && s.Culprit ? "caught" : c >= 0.98 ? "sleep" : c <= 0.02 ? (scared ? "scared" : "fight") : "dive";
                if (mode != s.Mode)
                {
                    if (mode == "fight") { s.Rig.Play("happy"); s.Rig.SetExt(ArmsUp); }
                    else if (mode == "scared") { s.Rig.Play("idle"); s.Rig.SetExt(Scared); }
                    else if (mode == "sleep") { s.Rig.Play("idle"); s.Rig.SetExt(Asleep); }
                    else if (mode == "caught") { s.Rig.Play("surprised"); s.Rig.SetExt(Caught); }
                    else if (mode == "dive" && s.Mode != "sleep") { s.Rig.Play("surprised"); s.Rig.SetExt(Diving); }   // (back up from sleep: still drowsy)
                    s.Rig.SetHug(mode == "scared" ? s.Hug : null);
                    s.Mode = mode;
                }
                s.Hit = Math.Max(0, s.Hit - dt);
            }
            // the fight's hits: every 0.45-0.85 s one swings at a neighbour (a burst, a thump, feathers)
            if (fight && !scared && _sq.Count > 0 && _t >= _hitAt)
            {
                _hitAt = _t + 0.45 + _r.NextDouble() * 0.4 / (1 + 0.15 * (G.Mult - 1));
                var a = _sq[_r.Next(_sq.Count)];
                Sq b = null; foreach (var s in _sq) if (s != a && CoverOf(s) <= 0.02 && (b == null || Math.Abs(s.Fx - a.Fx) < Math.Abs(b.Fx - a.Fx))) b = s;
                if (CoverOf(a) <= 0.02)
                {
                    double hx = b != null ? (a.Fx + b.Fx) / 2 : a.Fx + 40, hy = (b != null ? Math.Min(a.Fy, b.Fy) : a.Fy) - 0.8 * FightS;
                    a.Hit = 0.25; if (b != null) b.Hit = 0.2;
                    string[] words = { "WHAP!", "BOOF!", "POOF!", "BONK!", "FWUMP!" };
                    PopBurst(words[_r.Next(words.Length)], hx, hy);
                    double v = 0.6 + 0.4 * _r.NextDouble();
                    Play(() => SleepSounds.Thump(v)); if (_r.NextDouble() < 0.4) Play(SleepSounds.Whoosh);
                    Feathers(hx, hy + 20, 3 + _r.Next(3), b != null && b.Fx < a.Fx ? -1 : 1);
                }
            }
            if (!fight) _hitAt = Math.Max(_hitAt, _t + 0.3);
            // the night, the door, the hall, Mama, the light under the door, the dark at the edges
            double nT = fight ? 0 : frozen ? 0.45 : G.Lamp ? 0.62 : 1;
            _nightA += Clamp(nT - _nightA, -dt * 9, dt * 9);
            // the door on a spring (view.js doorS: 230, 19), bouncing a little as it shuts
            double to = opening ? 1 : 0, kk = opening ? 230 : 230 * 1.35 * 1.35;
            _doorV += ((to - _doorA) * kk - _doorV * 19) * dt; _doorA += _doorV * dt;
            if (_doorA < 0) { _doorA = 0; _doorV = Math.Abs(_doorV) * 0.22; }
            _hallA += Clamp((opening ? 1 : 0) - _hallA, -dt * 6, dt * 9);
            _mamaA += Clamp((opening ? 1 : 0) - _mamaA, -dt * 4, dt * 3);
            bool seen = V != null && V.Kind != "chime" && ph != "open";
            _underA += Clamp((seen && !frozen ? 1 : 0) - _underA, -dt * 5, dt * 6);
            double ten = frozen ? 0.55 : ph == "handle" ? 0.95 : ph == "stop" || ph == "linger" ? 0.6 : ph == "open" ? 0.7 : V != null && ph == "walk" && (V.Kind == "mama" || V.Kind == "tease" || V.Kind == "walker") ? 0.3 : 0;
            _vigA += Clamp(ten - _vigA, -dt * 3, dt * 3);
            if (ten >= 0.6 && !frozen) { _beat -= dt; if (_beat <= 0) { _beat = ph == "handle" ? 0.42 : 0.7; Play(SleepSounds.Heart); } } else _beat = 0;
            if (_ringAt > 0 && G.Ring > 0 && _t >= _ringAt) { _ringAt = _t + 0.26; Play(SleepSounds.Ring); }
            // Mama: looking round while the door's open, cross when she caught somebody
            if (frozen && _caughtBy.Type != null) { if (_mamaRig.Ext != MamaMad) _mamaRig.SetExt(MamaMad); }
            else if (_mamaRig.Ext != MamaLook) _mamaRig.SetExt(MamaLook);
            if (!frozen && _caughtBy.Type != null) _caughtBy = default;
            _relief = Math.Max(0, _relief - dt * 1.15); if (G.Held) _relief = 0;
            _shake = Math.Max(0, _shake - dt); _shakeX = _shake > 0 ? (_r.NextDouble() - 0.5) * 16 * _shake : 0;
            // z's over the sleepers
            bool allIn = true; foreach (var s in _sq) if (CoverOf(s) < 1) allIn = false;
            if (allIn && !opening && _relief <= 0 && _t >= _zAt && _sq.Count > 0) { _zAt = _t + 0.5 + _r.NextDouble() * 1.2; var s = _sq[_r.Next(_sq.Count)]; Pop("z", s.Bx + 14 + _r.NextDouble() * 20, s.By - 0.6 * BedS, 16 + _r.NextDouble() * 12, "#ffffff", 1.4, 60, "#3a2a6a"); }
            StepFeathers(dt, fight);
            StepPops(dt, !fight || scared);
            _bigLeft = Math.Max(0, _bigLeft - dt);
        }

        // ---- feathers ----------------------------------------------------------------------------------------------------
        sealed class Feath { public ScreenPiece P; public bool On; public double X, Y, Vx, Vy, R, W, S, Sw, Life, Ld, Floor; }
        readonly Feath[] _fe = new Feath[18];
        void Feathers(double x, double y, int n, int dir)
        {
            for (int i = 0, made = 0; i < _fe.Length && made < n; i++)
            {
                var f = _fe[i]; if (f.On) continue;
                f.On = true; made++; f.X = x; f.Y = y; f.Vx = (_r.NextDouble() - 0.5) * 260 + dir * 120; f.Vy = -60 - _r.NextDouble() * 190;
                f.R = _r.NextDouble() * 6; f.W = (_r.NextDouble() - 0.5) * 8; f.S = 0.56 + _r.NextDouble() * 0.42; f.Sw = _r.NextDouble() * 6; f.Life = 0; f.Ld = 0; f.Floor = 420 + (i % 7) * 14;
            }
        }
        void StepFeathers(double dt, bool hold)
        {
            // (on feather levels they hang in the air as long as the rules say they're up, then land at once)
            bool floaty = G.L.Feathers > 0, hurry = floaty && !G.Held && G.Feathers < 0.02;
            double h = hurry ? 520 : 120;
            foreach (var f in _fe)
            {
                if (!f.On) continue;
                f.Life += dt; f.Sw += dt * 3; f.Vx *= 1 - 1.6 * dt;
                f.Vy = Math.Min(hold ? 46 : 46 + h, f.Vy + (hold ? 240 : 240 + h * 8) * dt);
                if (floaty && !hurry && !hold && G.Feathers > 0.02) f.Vy = Math.Min(f.Vy, 22);
                f.X += (f.Vx + Math.Sin(f.Sw) * 34) * dt; f.Y += f.Vy * dt; f.R += f.W * dt * 0.4;
                if (f.Y > f.Floor) { f.Y = f.Floor; f.Ld += dt; }
                if (f.Ld * 2 >= 1 || f.Life > 6) f.On = false;
            }
        }

        // ---- words that pop ----------------------------------------------------------------------------------------------
        sealed class PopW { public ScreenPiece P; public double X, Y, T, Dur, Rise, Rot; public bool Burst, Hit; public float W, H; }
        readonly List<PopW> _pops = new List<PopW>(12);
        readonly Dictionary<string, (string svg, float w, float h)> _words = new Dictionary<string, (string, float, float)>();
        int _popN;
        (string svg, float w, float h) WordOf(string text, double size, string col, string edge = SleepArt.BR)
        {
            string key = text + "|" + (int)size + "|" + col + "|" + edge;
            if (!_words.TryGetValue(key, out var w)) _words[key] = w = SleepArt.Word(text, (float)(size * _k), col, edge);
            return w;
        }
        void Pop(string text, double x, double y, double size, string col, double dur, double rise = 26, string edge = SleepArt.BR)
        {
            if (string.IsNullOrEmpty(text)) return;
            if (_pops.Count >= 10) _pops.RemoveAt(0);
            var (svg, w, h) = WordOf(text, size, col, edge);
            _pops.Add(new PopW { P = new ScreenPiece { Id = "sl pop " + (_popN++ % 12), Svg = svg, W = w, H = h, Margin = 4 }, X = x, Y = y, Dur = dur, Rise = rise, Rot = (_r.NextDouble() - 0.5) * 0.2, W = w, H = h });
        }
        string _burstSvg;
        void PopBurst(string text, double x, double y)
        {
            if (_pops.Count >= 10) _pops.RemoveAt(0);
            _burstSvg ??= SleepArt.Scaled(SleepArt.Burst, -60, -60, 120, 120, _k).svg;
            float bs = (float)(120 * _k);
            _pops.Add(new PopW { P = new ScreenPiece { Id = "sl pop " + (_popN++ % 12), Svg = _burstSvg, W = bs, H = bs, Margin = 4 }, X = x, Y = y, Dur = 0.45, Rise = 8, Rot = (_r.NextDouble() - 0.5) * 0.5, Burst = true, Hit = true, W = bs, H = bs });
            if (string.IsNullOrEmpty(text)) return;
            Pop(text, x, y + 4, 17, "#c7362a", 0.45, 8, "#fff3b0"); _pops[_pops.Count - 1].Hit = true;
        }
        /// <summary>`hush`: the fight has stopped (let go, or feet at the door): what's left of its hits fades out at once
        /// (a "BONK!" lingering by a frightened face reads wrong).</summary>
        void StepPops(double dt, bool hush)
        {
            for (int i = _pops.Count - 1; i >= 0; i--)
            {
                var p = _pops[i]; p.T += dt;
                if (hush && p.Hit && p.T < 0.75 * p.Dur) p.T = 0.75 * p.Dur;   // straight into its fade (the last quarter)
                if (p.T > p.Dur) _pops.RemoveAt(i);
            }
        }

        string _bigText, _bigCol, _bigColFor; double _bigLeft, _bigUntil;
        void Big(string text, double d, string col) { _bigText = text; _bigCol = col; _bigLeft = d; }

        // ---- drawing -----------------------------------------------------------------------------------------------------
        List<ScreenPiece> Compose()
        {
            var L = _list; L.Clear();
            var V = G.V; string ph = V?.Ph ?? ""; bool frozen = G.Freeze > 0, opening = ph == "open" || frozen;
            Place(_room, 0, 0); L.Add(_room);
            double lit = Clamp((1 - _nightA) * 1.7, 0, 1);
            if (lit > 0.01) { Place(_lights, 354, 32); _lights.Opacity = (float)lit; L.Add(_lights); }
            // the alarm clock shaking while it rings
            double[] cb = { 331.5, 253.5 };
            _clock.Transform = G.Ring > 0 ? At(347, 280) * Affine.ScaleBy(_k, _k) * Affine.Rotate(Math.Sin(_t * 60) * 13) * Affine.ScaleBy(1.35, 1.35) * Affine.ScaleBy(1 / _k, 1 / _k) * Affine.Translate((cb[0] - 347) * _k, (cb[1] - 280) * _k) : At(cb[0], cb[1]);
            L.Add(_clock);
            if (G.Lamp) { Place(_lamp, 181, 116); _lamp.Opacity = (float)(0.85 + 0.15 * Math.Sin(_t * 9)); L.Add(_lamp); }
            // the bed's pillows fade as they're taken up
            double mn = 1; foreach (var s in _sq) mn = Math.Min(mn, Sm(0.42, 0.9, CoverOf(s)));
            Place(_pillows, 427.5, 266); _pillows.Opacity = (float)Math.Max(0.15, mn); L.Add(_pillows);
            // those in bed, the quilt's strips over them, its front, then those up and fighting (and their pillows)
            foreach (var s in _sq) if (CoverOf(s) >= 0.5) { PlaceSq(s); L.Add(s.P); }
            for (int i = 0; i < 5; i++)
            {
                double hgt = StripH(i);
                _strip[i].Transform = At(_stripX0[i], _stripY0[i] + (SleepArt.QuiltDown - SleepArt.QuiltUp) * (1 - hgt) + (hgt > 0.9 ? 1.6 * Math.Sin(_t * (1.5 + i * 0.12) + i) : 0));
                L.Add(_strip[i]);
            }
            Place(_front, 330, 414); L.Add(_front);
            foreach (var s in _sq) if (CoverOf(s) < 0.5) { PlaceSq(s); L.Add(s.P); if (s.Mode == "fight" || s.Mode == "caught") { PlacePillow(s); L.Add(s.Pillow); } else if (s.Mode == "scared") { PlaceShake(s); L.Add(s.Shake); } }
            foreach (var f in _fe) if (f.On && f.Y < 400) { AddFeather(f); L.Add(f.P); }
            // the night (a multiply in the prototype; here a deep blue over the room)
            if (_nightA > 0.01) { _veil.Transform = Affine.ScaleBy(_w / 8.0, _h / 8.0); _veil.Opacity = (float)(0.5 * _nightA); L.Add(_veil); }
            foreach (var f in _fe) if (f.On && f.Y >= 400) { AddFeather(f); L.Add(f.P); }
            // the hall and whoever's in it
            if (_hallA > 0.01) { Place(_hallGlow, 560, 80); _hallGlow.Opacity = (float)(_hallA * (0.35 + 0.65 * _nightA) * (0.96 + 0.04 * Math.Sin(_t * 13))); L.Add(_hallGlow); }
            if (_doorA > 0.03)
            {
                Place(_hall, 949.5, 83.5); L.Add(_hall);
                double mA = Clamp(_mamaA, 0, 1), mx = Lerp(30, -3, mA), my = frozen && _caughtBy.Type != null ? -6 * Math.Abs(Math.Sin(_t * 9)) : -3 * Math.Abs(Math.Sin(_t * 5)) * 0.4, ms = Lerp(0.86, 1, mA);
                double bx = 933 + mx, by = 105 + my, bs = 192 * ms;
                _mama.Transform = At(bx + (192 - bs) / 2, by + (192 - bs) * 0.92) * Affine.ScaleBy(bs * _k / 100, bs * _k / 100);
                _mama.Opacity = (float)Sm(0.05, 0.6, mA);
                L.Add(_mama);
                _cap.Transform = At(bx + 26 * ms + (192 - bs) / 2, by - 42 * ms + (192 - bs) * 0.92) * Affine.ScaleBy(ms, ms); _cap.Opacity = _mama.Opacity; L.Add(_cap);
                if (!(frozen && _caughtBy.Type != null))
                {
                    double fl = 1 + 0.12 * Math.Sin(_t * 17) + 0.07 * Math.Sin(_t * 29);
                    _candle.Transform = At(bx + 76 + (192 - bs) / 2 - 42, by + 132 + (192 - bs) * 0.92 - 82) * Affine.Translate(42 * _k, 82 * _k) * Affine.ScaleBy(ms, ms * (0.98 + 0.02 * fl)) * Affine.Translate(-42 * _k, -82 * _k);
                    _candle.Opacity = _mama.Opacity; L.Add(_candle);
                }
            }
            // the door, swung on its hinge (its right edge); its knob turning shakes it
            {
                double a = Math.Min(1.08, _doorA) * 108 * Math.PI / 180, hinge = SleepArt.DX + SleepArt.DW, cs = Math.Cos(a);
                if (Math.Abs(cs) < 0.03) cs = cs < 0 ? -0.03 : 0.03;
                double jig = ph == "handle" ? Math.Sin(_t * 70) * 0.8 : 0;
                _door.Transform = At(hinge + jig, 0) * Affine.ScaleBy(cs, 1) * Affine.Translate((949.5 - hinge) * _k, 83.5 * _k);
                L.Add(_door);
            }
            if (_underA > 0.01 && _doorA < 0.3)
            {
                Place(_under, SleepArt.DX - 32, SleepArt.DY + SleepArt.DH - 8); _under.Opacity = (float)_underA; L.Add(_under);
                if (V != null && V.Kind != "chime") AddFeet(V, ph);
            }
            if (_vigA > 0.01) { Place(_vig, 0, 0); _vig.Opacity = (float)_vigA; L.Add(_vig); }
            // the words
            foreach (var p in _pops) { PlacePop(p); L.Add(p.P); }
            // Mama's words
            if (frozen && _caughtBy.Type != null) { DrawBubble(); L.Add(_bubble); }
            if (ShowHud) Hud(L, frozen, opening);
            return L;
        }

        double StripH(int i)
        {
            // the squishy nearest this soft place (none within reach: as low as the lowest, view.js mn * 0.9)
            Sq best = null; double d = 1e9, mn = 1;
            foreach (var s in _sq) { mn = Math.Min(mn, Sm(0.42, 0.9, CoverOf(s))); double dd = Math.Abs(s.Bx - SleepArt.QX[i]); if (dd < d) { d = dd; best = s; } }
            double h = best != null && d < 52 ? Sm(0.42, 0.9, CoverOf(best)) : mn * 0.9;
            bool open = G.V?.Ph == "open" && G.Freeze <= 0;
            return Math.Min(1.12, h + (open && h > 0.9 ? 0.06 : 0));
        }

        void Place(ScreenPiece p, double x, double y) => p.Transform = At(x, y);

        void PlaceSq(Sq s)
        {
            double c = CoverOf(s), e = c * c * (3 - 2 * c);
            double size = Lerp(FightS, BedS, e);
            double x = Lerp(s.Fx, s.Bx, e), y = Lerp(s.Fy, s.By, e) - Math.Sin(Math.PI * c) * 46;
            double rot = 0;
            if (s.Mode == "fight")
            {
                double sp = 1 + 0.07 * (G.Mult - 1);
                y -= Math.Abs(Math.Sin(_t * 7.5 * sp + s.Ph)) * 14; x += Math.Sin(_t * 2.3 + s.Ph) * 8;
                rot = Math.Sin(_t * 5 * sp + s.Ph) * 5 + (s.Hit > 0 ? -12 * s.Hit / 0.25 : 0);
            }
            else if (s.Mode == "scared") x += Math.Sin(_t * 52 + s.Ph) * 0.9;   // (the prototype's shiver)
            else if (s.Mode == "caught") y -= 10 + 4 * Math.Sin(_t * 30);
            else if (s.Mode == "sleep") y += 1.2 * Math.Sin(_t * 1.6 + s.Ph);
            double bx = x - size / 2, by = y - 0.93 * size;
            s.P.Transform = At(x, y) * Affine.Rotate(rot) * Affine.Translate((bx - x) * _k, (by - y) * _k) * Affine.ScaleBy(size * _k / 100, size * _k / 100);
            s.P.Opacity = 1;
        }

        // the trembling marks at its head's height, jittering with it
        void PlaceShake(Sq s)
        {
            double j = Math.Sin(_t * 40 + s.Ph);
            s.Shake.Transform = At(s.Fx + Math.Sin(_t * 52 + s.Ph) * 0.9 + 1.5 * j, s.Fy - 0.6 * FightS) * Affine.Translate((-TrembleW - 16) * _k, -18 * _k);
            s.Shake.Opacity = (float)(0.75 + 0.25 * j);
        }

        void PlacePillow(Sq s)
        {
            double c = CoverOf(s), size = FightS;
            double x = s.Fx, y = s.Fy;
            double sp = 1 + 0.07 * (G.Mult - 1);
            if (s.Mode == "fight") { y -= Math.Abs(Math.Sin(_t * 7.5 * sp + s.Ph)) * 14; x += Math.Sin(_t * 2.3 + s.Ph) * 8; }
            double hx = x + (s.Slot % 2 == 0 ? 10 : -10), hy = y - 0.8 * size;
            double ang = s.Mode == "fight" ? Math.Sin(_t * 6 * sp + s.Ph) * 55 + (s.Hit > 0 ? 40 * s.Hit / 0.25 : 0) : s.Mode == "caught" ? 0 : -15;
            s.Pillow.Transform = At(hx, hy) * Affine.Rotate(ang) * Affine.Translate(-30 * _k, -20 * _k);
            s.Pillow.Opacity = (float)(1 - Sm(0.0, 0.3, c));
        }

        void AddFeather(Feath f)
        {
            double a = f.Ld > 0 ? 1 - f.Ld * 2 : 1;
            f.P.Transform = At(f.X, f.Y) * Affine.Rotate((f.R + Math.Sin(f.Sw) * 0.4) * 180 / Math.PI) * Affine.ScaleBy(f.S * (0.55 + 0.45 * Math.Abs(Math.Cos(f.Sw * 0.8))), f.S) * Affine.Translate(-12 * _k, -18 * _k);
            f.P.Opacity = (float)Clamp(a, 0, 1);
        }

        void AddFeet(SleepVisit V, string ph)
        {
            double X = SleepArt.DX + SleepArt.DW / 2 + V.P * 112, y0 = SleepArt.DY + SleepArt.DH;
            void Foot(int i, double x, double w)
            {
                // seen only where it's in the gap under the door
                double over = Math.Max(0, Math.Min(x + w, SleepArt.DX + SleepArt.DW) - Math.Max(x, SleepArt.DX)) / w;
                if (over <= 0) return;
                _feet[i].Transform = At(x - 6, y0 - 8); _feet[i].Opacity = (float)(over * _underA); _list.Add(_feet[i]);
            }
            if (V.Kind == "cat") { double[] o = { -21, -9, 7, 19 }; for (int i = 0; i < 4; i++) Foot(2 + i, X + o[i] + Math.Sin(_t * 26 + i * 1.7) * 3, 6); }
            else { bool st = ph == "walk" || ph == "leave"; double w = Math.Sin(_t * 11); Foot(0, X - 33 + (st ? w * 6 : 0), 21); Foot(1, X + 12 - (st ? w * 6 : 0), 21); }
        }

        void PlacePop(PopW p)
        {
            double k = p.T / p.Dur, sc = p.T < 0.1 ? Lerp(0.4, 1.15, p.T / 0.1) : p.T < 0.18 ? Lerp(1.15, 1, (p.T - 0.1) / 0.08) : 1;
            double y = p.Y - p.Rise * k;
            p.P.Transform = At(p.X, y) * Affine.Rotate(p.Rot * 180 / Math.PI) * Affine.ScaleBy(sc, sc) * Affine.Translate(-p.W / 2, -p.H / 2);
            p.P.Opacity = (float)(k > 0.75 ? (1 - k) * 4 : 1);
        }

        string _bubbleFor;
        void DrawBubble()
        {
            string l1, l2;
            int culprits = 0; Sq one = null; foreach (var s in _sq) if (s.Culprit) { culprits++; one = s; }
            if (_caughtBy.Why == "up") { l1 = culprits > 1 ? "Everybody!" : NameOf(one?.Key ?? _caughtBy.Key) + "!"; l2 = "Bed. Now."; }
            else if (_caughtBy.Why == "lamp") { l1 = "The lamp!"; l2 = "I saw that."; }
            else { l1 = "Feathers?!"; l2 = "In bed. Now."; }
            if (_bubbleFor != l1 + l2)
            {
                _bubbleFor = l1 + l2;
                double k = _k; var s = new UiSvg((float)(200 * k), (float)(110 * k));
                s.Raw($"<g transform=\"scale({SleepArt.F(k)}) translate(100 42)\"><path d=\"M-74-38H58a20 20 0 0 1 20 20V14a20 20 0 0 1-20 20H48l22 22-52-22H-74a20 20 0 0 1-20-20V-18a20 20 0 0 1 20-20Z\" fill=\"#fffaf2\" stroke=\"{SleepArt.BR}\" stroke-width=\"3.4\" stroke-linejoin=\"round\"/></g>");
                var a = new TextStyle { Font = SleepArt.Display, Size = (float)(20 * k), Color = SleepArt.INK };
                var b = new TextStyle { Font = SleepArt.Display, Size = (float)(17 * k), Color = "#d8402f" };
                s.Text(l1, (float)(6 * k), (float)(8 * k), a, (float)(172 * k), 0.5f);
                s.Text(l2, (float)(6 * k), (float)(36 * k), b, (float)(172 * k), 0.5f);
                _bubble.Svg = s.Markup; _bubble.W = s.W; _bubble.H = s.H;
            }
            _bubble.Transform = At(736, 90);
        }

        /// <summary>A squishy's name as the house says it (set by the host).</summary>
        public Func<string, string> NameOf = k => string.IsNullOrEmpty(k) ? k : char.ToUpperInvariant(k[0]) + k.Substring(1);

        // ---- the HUD -----------------------------------------------------------------------------------------------------
        // (what each HUD piece was last drawn for, as numbers: nothing made a frame to compare)
        int _titleFor = -1, _barFor = -1, _multFor = -1, _heartsFor = -1, _clockFor = -1, _ringFor = -1, _featFor = -1, _scoreFor = -1; string _bigFor, _tipFor; double _scoreAt;
        static readonly string[][] RingStates = { new[] { "TOO", "LATE", "#8a3a4a" }, new[] { "LET GO", "first", "#5a62b8" }, new[] { "HOLDING", "let go to hide", "#ff8fb4" }, new[] { "HIDING", "hands off!", "#5a62b8" }, new[] { "HOLD", "anywhere", "#5a62b8" } };
        static Affine S(double k) => Affine.ScaleBy(k, k);

        void Hud(List<ScreenPiece> L, bool frozen, bool opening)
        {
            double kh = _kh;
            // the back orb and the level's name
            _back.Transform = Hud(19, 17) * S(kh); L.Add(_back);
            // (its name; Blitz: NIGHT n and the night's speed, regular: the difficulty)
            int tk = Blitz ? 100 + G.Night : (int)Diff;
            if (_titleFor != tk)
            {
                _titleFor = tk;
                var (wd, ww, wh) = SleepArt.Word(G.L.Name, 28, "#fff0c4", SleepArt.BR, SleepArt.Display, 0.3f);
                string lv = Blitz ? "NIGHT " + (G.Night + 1) : null, tier = G.L.Tier;
                float pw = (lv != null ? SleepArt.TagPillW(lv) + 6 : 0) + SleepArt.TagPillW(tier);
                float w = Math.Max(ww, pw + 2), h = wh + 26;
                var s = new UiSvg(w, h);
                s.Drawing(SleepArt.Inner(wd), 0, 0, ww, wh);
                if (lv != null) SleepArt.TagPill(s, lv, 2, wh + 2, "#ff8a3d");
                SleepArt.TagPill(s, tier, 2 + (lv != null ? SleepArt.TagPillW(lv) + 6 : 0), wh + 2, SleepArt.TierColor.TryGetValue(tier, out var tc) ? tc : "#e0533d");
                _title.Svg = s.Markup; _title.W = w; _title.H = h;
            }
            _title.Transform = Hud(92, 20) * S(kh); L.Add(_title);
            // the fun bar (its fill by steps of 2 %) and its stars (Blitz: to the next night, the moon at its end)
            {
                int step = (int)Math.Round(Clamp(G.Fun, 0, 100) / 2), stars = Blitz ? -1 : G.Stars();
                int key = step * 4 + stars + 1;
                if (_barFor != key) { _barFor = key; var (b, bw, bh) = SleepArt.FunBar(380, step / 50.0, stars); _bar.Svg = b; _bar.W = bw; _bar.H = bh; }
                _bar.Transform = Hud(400, 20, true) * S(kh); L.Add(_bar);
            }
            // Blitz's score, where a night's clock is
            if (Blitz)
            {
                if (_scoreFor < 0 || _t - _scoreAt > 0.15) { int sc = G.Score(); if (sc != _scoreFor) { _scoreFor = sc; var (p, pw, ph) = SleepArt.Pill(sc.ToString(), SleepArt.StarIcon, SleepArt.INK, 130); _score.Svg = p; _score.W = pw; _score.H = ph; } _scoreAt = _t; }
                _score.Transform = Hud(1152 - _score.W, 488) * S(kh); L.Add(_score);
            }
            int m = (int)Math.Floor(G.Mult);
            if (m > _lastMult && G.Held) { int mm = m; Play(() => SleepSounds.Tick(mm)); }
            _lastMult = m;
            int mk = m * 2 + (G.Held ? 1 : 0);
            if (_multFor != mk) { _multFor = mk; var (b, bw, bh) = SleepArt.MultBadge(m, G.Held); _mult.Svg = b; _mult.W = bw; _mult.H = bh; }
            _mult.Transform = Hud(800, 12, true) * S(kh) * Affine.Translate(30, 30) * Affine.Rotate(G.Held ? Math.Sin(_t * 10) * 4 : -6) * Affine.Translate(-30, -30); L.Add(_mult);
            // the hearts
            int max = G.HeartsMax;
            int hk = G.Hearts * 4 + max;
            if (_heartsFor != hk) { _heartsFor = hk; var (b, bw, bh) = SleepArt.Hearts(Math.Max(0, G.Hearts), max); _hearts.Svg = b; _hearts.W = bw; _hearts.H = bh; }
            _hearts.Transform = Hud(1152 - _hearts.W, 16) * S(kh); L.Add(_hearts);
            // the clock (not in Blitz)
            if (!Blitz)
            {
                int sec = (int)Math.Ceiling(Math.Max(0, G.Left) / 1000);
                if (_clockFor != sec) { _clockFor = sec; var (b, bw, bh) = SleepArt.Pill("0:" + Math.Max(0, sec).ToString("00"), SleepArt.ClockIcon, sec <= 10 ? "#e0533d" : SleepArt.INK); _clockPill.Svg = b; _clockPill.W = bw; _clockPill.H = bh; }
                _clockPill.Transform = Hud(1152 - _clockPill.W, 488) * S(kh); L.Add(_clockPill);
            }
            // the feathers in the air (feather levels)
            if (G.L.Feathers > 0)
            {
                int fs = (int)Math.Round(Clamp(G.Feathers / 5, 0, 1) * 10);
                if (_featFor != fs)
                {
                    _featFor = fs;
                    var s = new UiSvg(122, 38);
                    s.Raw($"<rect width=\"122\" height=\"38\" rx=\"19\" fill=\"{SleepArt.BR}\"/><rect x=\"3\" y=\"3\" width=\"116\" height=\"31\" rx=\"15.5\" fill=\"#fff6e4\"/>{SleepArt.FeatherIcon}");
                    s.Raw($"<rect x=\"40\" y=\"14\" width=\"70\" height=\"10\" rx=\"5\" fill=\"#e3d6ee\"/><rect x=\"40\" y=\"14\" width=\"{SleepArt.F(70 * fs / 10.0)}\" height=\"10\" rx=\"5\" fill=\"#8a6fb0\"/>");
                    _feathersPill.Svg = s.Markup; _feathersPill.W = 122; _feathersPill.H = 38;
                }
                _feathersPill.Transform = Hud(250, 488) * S(kh); L.Add(_feathersPill);
            }
            // the hold ring: what your finger is doing
            int rk = frozen ? 0 : G.MustRelease ? 1 : G.Held ? 2 : opening ? 3 : 4;
            var st = RingStates[rk];
            if (_ringFor != rk) { _ringFor = rk; var (b, bw, bh) = SleepArt.HoldRing(st[0], st[1], st[2], rk == 3); _ring.Svg = b; _ring.W = bw; _ring.H = bh; }
            double pulse = G.Held ? 1 + Math.Sin(_t * 8) * 0.04 : 1;
            _ring.Transform = Hud(158, 446) * S(kh) * S(pulse) * Affine.Translate(-70, -70); L.Add(_ring);
            // the big word and the first level's tips
            if (_bigLeft > 0 && _bigText != null)
            {
                if (!ReferenceEquals(_bigFor, _bigText) || _bigColFor != _bigCol) { _bigFor = _bigText; _bigColFor = _bigCol; var (b, bw, bh) = SleepArt.Word(_bigText, 46, _bigCol, SleepArt.BR, SleepArt.Display, 0.26f); _big.Svg = b; _big.W = bw; _big.H = bh; }
                _big.Transform = Hud(_bigText == "CAUGHT!" ? 560 : 585, 92, true) * S(kh) * Affine.Translate(-_big.W / 2, 0);
                _big.Opacity = (float)Clamp(_bigLeft * 4, 0, 1); L.Add(_big);
            }
            string tip = Tip();
            if (!string.IsNullOrEmpty(tip) && _bigLeft <= 0)
            {
                if (!ReferenceEquals(_tipFor, tip)) { _tipFor = tip; var (b, bw, bh) = SleepArt.Word(tip, 21, "#ffffff", SleepArt.BR, SleepArt.Display, 0.26f); _tip.Svg = b; _tip.W = bw; _tip.H = bh; }
                _tip.Transform = Hud(585, 128, true) * S(kh) * Affine.Translate(-_tip.W / 2, 0); L.Add(_tip);
            }
        }

        // view.js: the first level talks you through it (here: easy, and Blitz's first night)
        string Tip()
        {
            var V = G.V; string ph = V?.Ph ?? "";
            if (G.Freeze > 0 || G.Over != null) return null;
            if ((Blitz ? G.Night == 0 : Diff == SleepDiff.Easy) && G.St.Checks < 2)
                return V == null && !G.Held ? "Hold anywhere to start the pillow fight"
                    : ph == "walk" && G.Held ? "Footsteps… keep going"
                    : ph == "stop" && G.Held ? "She’s at the door… wait for the handle"
                    : ph == "handle" && G.Held ? "NOW! Let go!"
                    : ph == "handle" || ph == "open" ? "Shh… don’t move" : null;
            if (ph == "linger") return G.L.Back > 0 ? "She’s still there…" : null;
            return null;
        }

        // ---- taps on the room's things (stage px) ------------------------------------------------------------------------
        /// <summary>What's at a screen point: "back", "lamp", "clock", or null (the room: hold).</summary>
        public string HitTest(double x, double y)
        {
            var b = Hud(19, 17); double kh = _kh;
            if (x >= b.E && x <= b.E + 62 * kh && y >= b.F && y <= b.F + 66 * kh) return "back";
            double sx = (x - _ox) / _k, sy = (y - _oy) / _k;
            if ((G.L.Lamp != null || G.Lamp) && sx >= 284 && sx <= 336 && sy >= 208 && sy <= 290) return "lamp";
            if ((G.L.Alarm != null || G.Ring > 0) && sx >= 326 && sx <= 378 && sy >= 246 && sy <= 296) return "clock";
            return null;
        }
        public bool TapLamp() => G.TapLamp();
        public bool TapAlarm() => G.TapAlarm();
    }
}
