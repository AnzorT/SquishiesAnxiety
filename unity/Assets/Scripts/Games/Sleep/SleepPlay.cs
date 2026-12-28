// Shh! Sleepover's game in Unity (2026-12-01, the user: the bedroom game, its squishies "sleepy and stuff", the
// prototype's game): the rules are SleepEngine (prototypes/sleepover/src/engine.js, exactly), this draws them as the
// prototype's view.js does, over its own bedroom picture (Resources/Sleep, cut from the prototype at 2x):
//   - the player's squad (1..5 squishies, picked before; each on its own live rig) moved the prototype's way
//     (SleepSquad.cs, squad.js line by line, 2026-12-08): the fight's director, wind-ups, strikes, hits with a hit-stop,
//     the reactions, thrown pillows, the floppy pillow held at its end in the rig's own paws (SleepLink), swooshes, each
//     one's own dive into bed (the rules' cover), sleeping with its own quirks, peeking, the relief;
//   - the quilt (squad.js drawQuilt): its top line through its five soft places on the prototype's springs (rising,
//     flapping over somebody sliding in, rippling), drawn once as ten pieces sheared onto that line, the turned-down
//     sheet with them, the front under the hem fixed, the sides stretched; the paws on its edge, the bed's pillows
//     going as they're taken;
//   - the door (view.js): the light under it and the feet in it, the knob tried, the door swung open in perspective (its
//     picture in strips), the lit hall and Mama Paws in her nightcap with her candle looking round (her looks, her steps,
//     cross when she caught somebody, stamping, steam), the camera closing in the nearer she is;
//   - the night (dark when they're hiding, lit while they fight), the lamp and the alarm clock (tap them), the string
//     lights, the dark at the edges, the heartbeat;
//   - the HUD: the party bar and its three stars (Blitz: the night's bar to the next night, and the score), the
//     multiplier, the hearts, the clock (not in Blitz), the hold ring.
// Blitz (2026-12-03) is the nights back to back: when a night's bar fills the rules wait (SleepGame.AtGate), this
// cheers for a moment and tells the host (GateReached), and the host shows the next night's twist, then NextNight.
// Pure C# (no UnityEngine): the pieces are kept objects in reused lists, their drawings made once (pictures, or SVG once
// per value: the bar's step, the clock's second); each frame only places, opacities, the rigs' channels (one trip to the
// rig's realm for the whole squad: Realm) and the pillows' bend states change (OPTIMIZATION.md). The rigs are mounted
// one a frame from Begin on (under the night's card), not all in one frame.
// Stage px (the prototype's 1170 x 540) map to the screen covering it, through the prototype's camera (_M); the HUD is
// anchored to the screen's edges.
using System;
using System.Collections.Generic;
using System.Linq;
using SquishSquad.Creatures.Js;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using Ch = SquishSquad.Games.Sleep.SleepLink;

namespace SquishSquad.Games.Sleep
{
    public sealed partial class SleepPlay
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
        /// <summary>Runs the squad's numbers into the rigs' realm when no step is running (Unity: NativeRig.AfterStep, set by
        /// SleepScreen; the tools: at once, on the rig's thread).</summary>
        public static Action<Action> Realm = a => a();

        public SleepGame G { get; private set; }
        /// <summary>Blitz's run (else regular mode's night at Diff).</summary>
        public bool Blitz { get; private set; }
        /// <summary>The regular night's difficulty (SleepLevels.Regular; in Blitz each night has its own: G.L.Tier).</summary>
        public SleepDiff Diff { get; private set; } = SleepDiff.Medium;
        /// <summary>Whether the player's finger (or the space key) is down on the room.</summary>
        public bool Hold;
        public bool Done { get; private set; }
        /// <summary>The rules not moving (the intro and result cards over the room); the room still lives.</summary>
        public bool Paused;
        /// <summary>The HUD drawn (not under the cards).</summary>
        public bool ShowHud = true;
        /// <summary>The tools: the rules never stepped (the moment set by hand: covers, G.Held, G.V, G.Freeze).</summary>
        public bool RulesOff;
        /// <summary>The tools: the drawing's own dice.</summary>
        public void Seed(int seed) => _r = new Random(seed);

        readonly float _w, _h;
        readonly double _k, _ox, _oy, _kh;   // stage px -> dp (covering the screen), the HUD's dp per stage px (fitting it)
        readonly Affine _ik, _M0;            // dp -> stage px; stage px -> screen dp without the camera
        Affine _M;                           // stage px -> screen dp through the camera (view.js CAM)
        Random _r = new Random();
        double _t0 = -1, _last, _t;   // the game's own clock (s)
        readonly List<ScreenPiece> _list = new List<ScreenPiece>(192);
        readonly Action _commit;
        bool _mute;
        int _frameN, _mountN;

        public SleepPlay(float wDp, float hDp)
        {
            _w = wDp; _h = hDp;
            _k = Math.Max(wDp / SleepArt.StageW, hDp / SleepArt.StageH);
            _ox = (wDp - SleepArt.StageW * _k) / 2; _oy = (hDp - SleepArt.StageH * _k) / 2;
            _kh = Math.Min(wDp / SleepArt.StageW, hDp / SleepArt.StageH);
            _ik = Affine.ScaleBy(1 / _k, 1 / _k);
            _M0 = _M = Affine.Translate(_ox, _oy) * Affine.ScaleBy(_k, _k);
            Action body = () => SleepLink.Commit(_links);
            _commit = () => RigThread.Run(body);
            Build();
        }

        // a piece in dp with its top-left at stage px (x, y); a place on the stage (stage px)
        Affine At(double x, double y) => (_zone ? Mz * Affine.Translate(x, y) : _M * Affine.Translate(BX(x), y)) * _ik;
        Affine St(double x, double y) => _zone ? Mz * Affine.Translate(x, y) : _M * Affine.Translate(BX(x), y);
        Affine AtRaw(double x, double y) => _M * Affine.Translate(x, y) * _ik;
        // the bigger bed (2026-12-13, the user: "increase the size of the bed to fit 6 players"): a night of six is played
        // on the room with its bed 13% wider (Sleep/room6.jpg: room.jpg with x 340..937 stretched to 310..987, what's left
        // of it moved 30 left, what's right of it, the door, 50 right). The game still works in the room's own stage px:
        // a place is moved by BX (pieces keep their size: the squishies, the feathers, the door), the bed's own pieces
        // (the quilt, the pillows, the lights over it: _zone) are stretched with it (Mz), the door's by Md.
        bool _wide, _zone;
        const double WK = 677.0 / 597.0;
        double BX(double x) => !_wide ? x : x < 340 ? x - 30 : x <= 937 ? 310 + (x - 340) * WK : x + 50;
        Affine Mz => _wide ? _M * Affine.Translate(310, 0) * Affine.ScaleBy(WK, 1) * Affine.Translate(-340, 0) : _M;
        Affine Md => _wide ? _M * Affine.Translate(50, 0) : _M;
        // the HUD: a stage px place anchored to the nearer edges (left / right, top / bottom), or the middle
        Affine Hud(double x, double y, bool midX = false)
        {
            double dx = midX ? _w / 2 + (x - SleepArt.StageW / 2) * _kh : x < SleepArt.StageW / 2 ? x * _kh : _w - (SleepArt.StageW - x) * _kh;
            double dy = y < SleepArt.StageH / 2 ? y * _kh : _h - (SleepArt.StageH - y) * _kh;
            return Affine.Translate(dx, dy);
        }

        // ---- the pieces --------------------------------------------------------------------------------------------------
        /// <summary>The pictures a night shows (Resources/Sleep): the host loads them in the background as the games' page
        /// opens (SleepScreen), so the night's first frame, under its card, doesn't read them all at once.</summary>
        public static string[] Pictures => _pictures ??= Night.Concat(DoorStrips().SelectMany(v => v)).ToArray();
        static string[] _pictures;
        static readonly string[] Night = {
            "Sleep/room", "Sleep/room6", "Sleep/glow", "Sleep/clock", "Sleep/hall", "Sleep/door", "Sleep/door-nosign",
            "Sleep/door-noknob", "Sleep/knob", "Sleep/frame", "Sleep/fx-feather", "Sleep/fx-tri", "Sleep/fx-shadow", "Sleep/fx-bubble",
            "Sleep/fx-puff", "Sleep/fx-hit-b0", "Sleep/fx-hit-s0", "Sleep/fx-hit-b1", "Sleep/fx-hit-s1", "Sleep/fx-hit-b2",
            "Sleep/fx-hit-s2", "Sleep/fx-pillow-0", "Sleep/fx-pillow-1", "Sleep/fx-pillow-2", "Sleep/fx-pillow-3",
            "Sleep/fx-pillow-4", "Sleep/fx-pillow-5", "Sleep/quilt-0", "Sleep/quilt-1", "Sleep/quilt-2", "Sleep/quilt-3", "Sleep/quilt-4",
            "Sleep/quilt-5", "Sleep/quilt-6", "Sleep/quilt-7", "Sleep/quilt-8", "Sleep/quilt-9", "Sleep/quilt-front",
            "Sleep/quilt-side", "Sleep/quilt-side-sheet", "Sleep/quilt-bar", "Sleep/quilt-bump" };

        ScreenPiece _room, _lights, _clock, _lamp, _veil, _hallGlow, _hall, _mama, _cap, _cGlow, _cBody, _cFlame, _door, _doorShade, _frame, _frameShade, _knob, _under, _vig, _bubble, _snore;
        // the quilt's pieces (Resources/Sleep quilt-*, cut-art.mjs): its 10 stretches of top line (canonical widths QW, the
        // picture from x QX0), the front under the hem, the sides (purple, the sheet's corner, the outline), the highlights
        readonly ScreenPiece[] _qSeg = new ScreenPiece[12], _qBump = new ScreenPiece[6];
        // (six places: 12 stretches, the five's pictures again, a place's two halves kept in turn: QPic; _qPk: tonight's)
        readonly int[] _qPk = new int[12];
        static int QPic(int k, int np) => k == 0 ? 0 : k == 2 * np - 1 ? 9 : 1 + (k - 1) % 8;
        ScreenPiece _qFront, _qSideL, _qSideR, _qSheetL, _qSheetR, _qBarL, _qBarR;
        readonly float[] _qClip = new float[5];
        static readonly double[] QW = { 120, 41, 41, 41, 41, 40, 40, 40, 40, 120 }, QBoxW = { 121, 44, 44, 44, 44, 43, 43, 43, 43, 122 };
        readonly ScreenPiece[] _feet = new ScreenPiece[6];
        // the open door's strips: their edges in the door picture's 2x px (cut-art.mjs cuts each, top and bottom half)
        const int DoorN = 12;
        static readonly int[] DoorCut = { 0, 25, 50, 76, 101, 126, 151, 176, 201, 227, 252, 277, 302 };
        readonly ScreenPiece[] _doorT = new ScreenPiece[DoorN], _doorB = new ScreenPiece[DoorN];
        ScreenPiece _doorShT, _doorShB;
        readonly float[] _doorShClipT = new float[5], _doorShClipB = new float[5];
        static readonly string[][] DoorPics = DoorStrips();
        static string[][] DoorStrips()
        {
            var p = new string[4][];   // door top, door bottom, without the sign top, bottom
            for (int v = 0; v < 4; v++) { p[v] = new string[DoorN]; for (int i = 0; i < DoorN; i++) p[v][i] = "Sleep/door" + (v < 2 ? "" : "-nosign") + "-s" + i + (v % 2 == 0 ? "t" : "b"); }
            return p;
        }
        readonly float[] _mamaClip = new float[5];
        readonly ScreenPiece[] _tri = new ScreenPiece[48];
        readonly ScreenPiece[] _burstP = new ScreenPiece[2];
        readonly Dictionary<string, ScreenPiece> _burstWord = new Dictionary<string, ScreenPiece>();
        int _burstN;
        ScreenPiece _back, _title, _bar, _mult, _hearts, _clockPill, _ring, _feathersPill, _big, _tip, _score;
        readonly RigSlot _mamaRig = new RigSlot { Key = "mamapaws" };
        SleepLink _mamaLink; Dictionary<string, double> _mamaTag; int _mamaTagWait;

        // a picture (Resources/Sleep, w x h stage px), a drawing (stage px box x0, y0, w, h, drawn at the screen's scale)
        ScreenPiece Pic(string id, string res, double w, double h) => new ScreenPiece { Id = id, Picture = "Sleep/" + res, W = (float)(w * _k), H = (float)(h * _k), Margin = 0 };
        ScreenPiece Drawn(string id, string inner, double x0, double y0, double w, double h, string defs = "")
        {
            var (svg, sw, sh) = SleepArt.Scaled(inner, x0, y0, w, h, _k, defs);
            return new ScreenPiece { Id = id, Svg = svg, W = sw, H = sh, Margin = 4 };
        }
        // the door's dark (view.js: brightness(1 - .42 night) on the door): black over it
        const string DarkSvg = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"8\" height=\"8\"><rect width=\"8\" height=\"8\" fill=\"#000\"/></svg>";
        const string VeilSvg = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"8\" height=\"8\"><rect width=\"8\" height=\"8\" fill=\"#1a1f80\"/></svg>";
        static ScreenPiece Shade(string id, string svg = VeilSvg) => new ScreenPiece { Id = id, Svg = svg, W = 8, H = 8, Margin = 0 };

        void Build()
        {
            _room = Pic("sl room", "room", 1170, 540); _room.Keep = true;
            _lights = Pic("sl lights", "glow", 596, 62);
            _clock = Pic("sl clock", "clock", 31, 36);
            _lamp = Drawn("sl lamp", SleepArt.LampGlow, 181, 116, 260, 260, SleepArt.LampDefs);
            for (int k = 0; k < 12; k++) { int pk = QPic(k, k < 10 ? 5 : 6); _qPk[k] = pk; _qSeg[k] = Pic("sl quilt " + k, "quilt-" + pk, QBoxW[pk], 143); _qSeg[k].Clip = _qClip; }
            _qFront = Pic("sl quilt front", "quilt-front", 632, 68);
            _qSideL = Pic("sl quilt side l", "quilt-side", 33, 32); _qSideR = Pic("sl quilt side r", "quilt-side", 33, 32);
            _qSheetL = Pic("sl quilt sheet l", "quilt-side-sheet", 33, 34); _qSheetR = Pic("sl quilt sheet r", "quilt-side-sheet", 33, 34);
            _qBarL = Pic("sl quilt edge l", "quilt-bar", 64, 4); _qBarR = Pic("sl quilt edge r", "quilt-bar", 64, 4);
            for (int i = 0; i < 6; i++) _qBump[i] = Pic("sl quilt puff " + i, "quilt-bump", 58, 18);
            _veil = Shade("sl night");
            _hallGlow = Drawn("sl hall glow", SleepArt.HallGlow(), 560, 80, 620, 480, SleepArt.HallDefs);
            _hall = Pic("sl hall", "hall", 151, 214);
            _mama = new ScreenPiece { Id = "sl mama", Slot = true, Rig = _mamaRig, W = (float)(192 * _k * 1.12), H = (float)(192 * _k * 1.12) };
            _cap = new ScreenPiece { Id = "sl cap", W = (float)(140 * _k), H = (float)(100 * _k), Margin = 6, Clip = _mamaClip };
            _cap.Svg = SleepArt.Scaled(SleepArt.Inner(SleepArt.Nightcap.Replace("<svg viewBox=\"-60 -60 140 100\" width=\"140\" height=\"100\" overflow=\"visible\">", "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"-60 -60 140 100\" width=\"140\" height=\"100\">")), -60, -60, 140, 100, _k).svg;
            _cGlow = Drawn("sl candle glow", $"<g transform=\"scale(1.92)\">{SleepArt.CandleGlow}</g>", -40, -72, 80, 80, SleepArt.CandleDefs); _cGlow.Clip = _mamaClip;
            _cBody = Drawn("sl candle", $"<g transform=\"scale(1.92)\">{SleepArt.CandleBody}</g>", -20, -26, 48, 40); _cBody.Clip = _mamaClip;
            _cFlame = Drawn("sl candle flame", $"<g transform=\"scale(1.92)\">{SleepArt.CandleFlame}</g>", -10, -46, 20, 24); _cFlame.Clip = _mamaClip;
            _door = Pic("sl door", "door", 151, 214);
            _doorShade = Shade("sl door shade", DarkSvg);
            _doorShT = Shade("sl door shade t", DarkSvg); _doorShT.Clip = _doorShClipT; _doorShB = Shade("sl door shade b", DarkSvg); _doorShB.Clip = _doorShClipB;
            _frame = Pic("sl door frame", "frame", 176, 226); _frameShade = Shade("sl door frame shade", DarkSvg);
            for (int i = 0; i < DoorN; i++)
            {
                double sw = (DoorCut[i + 1] - DoorCut[i]) / 2.0;
                _doorT[i] = Pic("sl door " + i + "t", "door-s" + i + "t", sw, 109); _doorB[i] = Pic("sl door " + i + "b", "door-s" + i + "b", sw, 109);
            }
            _knob = Pic("sl knob", "knob", 40, 20);
            _under = Drawn("sl under", SleepArt.UnderLight(), SleepArt.DX - 32, SleepArt.DY + SleepArt.DH - 8, SleepArt.DW + 64, 76, SleepArt.UnderDefs);
            for (int i = 0; i < _feet.Length; i++) { double fw = i < 2 ? 21 : 6; _feet[i] = Drawn("sl foot " + i, SleepArt.Foot(fw), -6, -8, fw + 12, 76, SleepArt.UnderDefs); }
            _vig = Drawn("sl vignette", SleepArt.Vignette, 0, 0, 1170, 540, SleepArt.VignetteDefs);
            for (int i = 0; i < _fe.Length; i++) _fe[i] = new Feath { P = Pic("sl feather " + i, "fx-feather", 24, 40) };
            for (int i = 0; i < _tri.Length; i++) _tri[i] = Pic("sl swoosh " + i, "fx-tri", 32, 32);
            for (int i = 0; i < _tr.Length; i++) _tr[i] = new Tr();
            for (int i = 0; i < _hits.Length; i++) _hits[i] = new HitL { P = Pic("sl hit " + i, "fx-hit-b0", 100, 100) };
            for (int i = 0; i < _prj.Length; i++) _prj[i] = new Prj { P = Pic("sl thrown " + i, "fx-pillow-0", 52, 72) };
            for (int i = 0; i < _puff.Length; i++) _puff[i] = Pic("sl puff " + i, "fx-puff", 32, 32);
            for (int i = 0; i < _note.Length; i++) _note[i] = Drawn("sl note " + i, SleepArt.PartyBit(i), -20, -20, 40, 40);
            _snore = Pic("sl snore", "fx-bubble", 34, 34);
            var (bsvg, bw, bh) = SleepArt.Scaled(SleepArt.Burst, -60, -60, 120, 120, _k);
            for (int i = 0; i < _burstP.Length; i++) _burstP[i] = new ScreenPiece { Id = "sl burst " + i, Svg = bsvg, W = bw, H = bh, Margin = 4 };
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

        // ---- the night ---------------------------------------------------------------------------------------------------
        /// <summary>Starts regular mode's night at a difficulty, or Blitz's run, with the picked squad and their energies
        /// (the house's 'e'). `night`: a night of its own instead (the tools: Blitz's twist pictures).</summary>
        public void Begin(bool blitz, SleepDiff diff, IList<string> squad, IReadOnlyDictionary<string, double> energy, double seed, SleepLevel night = null)
        {
            Blitz = blitz; Diff = diff;
            var L = night ?? (blitz ? SleepLevels.Blitz : SleepLevels.Regular(diff));
            G = new SleepGame(L, seed, squad != null && squad.Count > 0 ? squad : null, energy);
            Done = false; _t0 = -1; _over = -1; _gateAt = -1; _caughtBy = default; _bigUntil = 0; _mountN = 0;
            SleepLink.ForgetAll();
            _cr.Clear(); _links.Clear();
            int n = G.Sq.Length;
            // (a squad of six: the bigger beds' six places, SleepSquad QX6; the quilt's stretches to match)
            bool six = n >= 6; _np = six ? 6 : 5; _qx = six ? QX6 : SleepArt.QX;
            for (int k = 0; k < 2 * _np; k++) { int pk = QPic(k, _np); if (pk != _qPk[k]) { _qPk[k] = pk; _qSeg[k].Picture = "Sleep/quilt-" + pk; _qSeg[k].W = (float)(QBoxW[pk] * _k); } }
            _wide = six; _room.Picture = six ? "Sleep/room6" : "Sleep/room";
            for (int i = 0; i < n; i++)
            {
                int q = six ? i : SpotOf(i, n), spot = six ? Sty6[q] : q; string key = G.Sq[i].Key;
                var F = six ? SpotF6[q] : SpotF[q]; var B = six ? SpotB6[q] : SpotB[q];
                var c = new Cr
                {
                    I = i, Spot = spot, Q = q, Key = key, Bao = key == "bao", Pc = six ? Pc6[q] : SpotPc[spot], St = spot,
                    F0 = F[0], F1 = F[1], F2 = F[2], B0 = B[0], B1 = B[1], B2 = B[2],
                    Hop = _r.NextDouble(), Wait = _r.NextDouble(), C = G.Sq[i].C,
                };
                c.FromX = c.F0; c.FromY = c.F1; c.FromS = c.F2;
                c.Link = new SleepLink(SleepLink.NewTag(), false, c.Pc, c.Bao && n > 1); SleepLink.Expect(c.Link); _links.Add(c.Link);
                c.TagExt = new Dictionary<string, double> { ["slpTag"] = c.Link.Tag };
                c.Rig = new RigSlot { Key = key }; c.Rig.SetExt(c.TagExt); c.TagWait = 10;
                c.Piece = new ScreenPiece { Id = "sl cr " + i + " " + key, Slot = true, Rig = c.Rig, W = (float)(c.F2 * _k * 1.12), H = (float)(c.F2 * _k * 1.12) };
                c.Shadow = Pic("sl shadow " + i, "fx-shadow", 104, 24);
                // (2026-12-28, the user: "pillows according to the amount of players": each its own, at its place; on its own: SleepAlone)
                if (n > 1) c.Bed = Drawn("sl pillow " + i, SleepArt.Pillow(c.Pc, six ? 84 : 98, 52), -58, -36, 116, 72);
                _cr.Add(c);
            }
            BeginAlone();
            _mamaLink = new SleepLink(SleepLink.NewTag(), true, 0, false); SleepLink.Expect(_mamaLink); _links.Add(_mamaLink);
            _mamaTag = new Dictionary<string, double> { ["slpTag"] = _mamaLink.Tag };
            _mamaRig.Play("idle"); _mamaRig.SetExt(_mamaTag); _mamaTagWait = 10;
            ResetFx();
            _nightA = 1; _doorA = 0; _doorS.X = _doorS.V = 0; _mamaS.X = _mamaS.V = 0; _mamaA = 0; _hallA = 0; _underA = 0; _vigA = 0; _relief = 0; _shake = 0; _lastMult = 1; _ringAt = 0; _bedX = _bedV = 0;
            for (int i = 0; i < _qs.Length; i++) { _qs[i].X = 1; _qs[i].V = 0; }
            _titleFor = _barFor = _multFor = _heartsFor = _clockFor = _ringFor = _featFor = _scoreFor = -1;
            Big(Blitz ? "NIGHT 1" : "LIGHTS OUT", 1.3, "#ffffff");
        }

        void ResetFx()
        {
            foreach (var f in _fe) f.On = false;
            foreach (var p in _prj) p.On = false;
            foreach (var t in _tr) t.On = false;
            foreach (var h in _hits) h.On = false;
            foreach (var c in _cr) { c.M = false; c.Culprit = false; c.Stop = 0; }
            _pops.Clear();
        }

        /// <summary>Blitz: on to the next night (after its twist was shown): the rules' NextNight, everyone back in bed,
        /// the HUD drawn for the new night.</summary>
        public void NextNight()
        {
            if (!Blitz || !G.AtGate) return;
            G.NextNight(); _gateAt = -1; _caughtBy = default; Hold = false;
            ResetFx(); _relief = 0; _shake = 0; _lastMult = 1; _ringAt = 0;
            _titleFor = _barFor = _multFor = _ringFor = _featFor = _scoreFor = -1;
            Big("NIGHT " + (G.Night + 1), 1.3, "#ffffff");
        }

        /// <summary>The tools: squishy i's cover (the rules' and the drawing's), where it is in its hop, its move dropped.</summary>
        public void TestPose(int i, double cover, double hop)
        {
            if (i < 0 || i >= _cr.Count) return;
            var c = _cr[i]; G.Sq[i].C = cover; c.C = cover; c.M = false; c.Stop = 0; if (!double.IsNaN(hop)) c.Hop = hop; c.Wait = 0;
            c.FromX = c.F0; c.FromY = c.F1; c.FromS = c.F2; c.Pa = cover > 0 ? 0 : 1;
        }

        // ---- every frame -------------------------------------------------------------------------------------------------
        double _nightA = 1, _doorA, _hallA, _underA, _mamaA, _vigA, _relief, _shake, _shakeX, _beat, _ringAt, _over = -1, _gateAt = -1, _steam;
        int _lastMult = 1, _lastHearts, _lastStars;
        readonly Spr _doorS = new Spr(230, 19), _mamaS = new Spr(130, 17), _vigS = new Spr(90, 18), _camK = new Spr(150, 20, 1), _camFx = new Spr(120, 18, 585), _camFy = new Spr(120, 18, 270);
        SleepEvent _caughtBy;
        readonly List<SleepEvent> _ev = new List<SleepEvent>(16);

        /// <summary>Moves the game to `now` (ms) and gives this frame's pieces (screen dp, in drawing order).</summary>
        public List<ScreenPiece> Frame(double now)
        {
            if (_t0 < 0) { _t0 = now; _last = now; _lastHearts = G.Hearts; }
            double dt = Math.Min(0.05, Math.Max(0, (now - _last) / 1000)); _last = now; _t = (now - _t0) / 1000;
            // the rules, in small steps (view.js: at most 8 ms each)
            if (G.Over == null && !Paused && !RulesOff)
            {
                double ms = dt * 1000;
                while (ms > 0 && G.Over == null) { double d = Math.Min(8, ms); G.Step(d, Hold); ms -= d; }
            }
            _ev.Clear(); _ev.AddRange(G.Events); G.Events.Clear();
            foreach (var e in _ev) Handle(e);
            if (_over > 0 && _t >= _over && !Done) { Done = true; Finished?.Invoke(); }
            if (_gateAt > 0 && _t >= _gateAt) { _gateAt = -1; GateReached?.Invoke(); }
            Animate(dt);
            // the rigs: one more mounted a frame (the squad, then Mama), each told which link is its own until it's heard
            _frameN++;
            if (_mountN <= _cr.Count) _mountN++;
            bool any = false;
            foreach (var c in _cr)
            {
                if (c.Link.Ready) { any = true; continue; }
                if (c.I < _mountN && --c.TagWait <= 0) { c.TagWait = 10; c.Rig.SetExt(c.TagExt); }
            }
            if (_mamaLink.Ready) any = true; else if (_mountN > _cr.Count && --_mamaTagWait <= 0) { _mamaTagWait = 10; _mamaRig.SetExt(_mamaTag); }
            var list = Compose();
            if (any || _frameN % 10 == 1) Realm(_commit);
            return list;
        }

        void Play(Func<float[]> s) { if (!_mute) Sound?.Invoke(s); }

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
                case SleepEvent.Shut: Play(SleepSounds.Shut); if (_caughtBy.Type == null) _relief = 1; _doorS.V -= 4; break;
                case SleepEvent.Alarm: _ringAt = _t; break;
                case SleepEvent.AlarmOff: _ringAt = 0; Play(SleepSounds.Click); break;
                case SleepEvent.AlarmFail: _ringAt = 0; Pop("Who’s awake?!", 900, 70, 24, "#ffb3a8", 1.1); break;
                case SleepEvent.LampOn: Play(SleepSounds.Click); Pop("click", 312, 196, 18, "#ffe9a8", 0.8); break;
                case SleepEvent.LampOff: Play(SleepSounds.Click); break;
                case SleepEvent.Hold:
                    Play(() => SleepSounds.Lights(true)); Play(SleepSounds.Rustle); Haptic?.Invoke("light");
                    foreach (var p in _pops) if (p.Z) p.Dur = 0;
                    break;
                case SleepEvent.LetGo:
                    Play(() => SleepSounds.Lights(false)); Play(SleepSounds.Rustle); Play(SleepSounds.Giggle);
                    foreach (var p in _pops) if (p.Burst) p.Dur = Math.Min(p.Dur, p.T + 0.08);
                    break;
                case SleepEvent.Perfect: Play(() => SleepSounds.Good(4)); Big("PERFECT!", 1.1, "#ffe27a"); Pop("×" + (int)Math.Floor(G.Mult) + "  +5", 640, 150, 28, "#ffe27a", 1.1); Haptic?.Invoke("success"); break;
                case SleepEvent.Close: Play(() => SleepSounds.Good(2)); Pop("CLOSE!  ×" + (int)Math.Floor(G.Mult) + " kept", 640, 134, 30, "#b6f0a0", 1.1); break;
                case SleepEvent.Safe: Play(SleepSounds.Safe); Pop("safe, but early", 640, 126, 22, "#cfd6ff", 1.1); break;
                case SleepEvent.Again: Pop("phew", 640, 126, 22, "#cfd6ff", 1.1); break;
                case SleepEvent.Fooled:
                    Pop(e.Kind == "cat" ? "Only the cat!" : e.Kind == "walker" ? "Just walking by" : e.Kind == "tease" ? "She changed her mind" : e.Kind == "chime" ? "Only the clock!" : "", 640, 126, 22, "#ffd8e6", 1.1); break;
                case SleepEvent.Caught:
                    _ringAt = 0; Play(SleepSounds.Bad); Haptic?.Invoke("error"); _caughtBy = e; _shake = 0.35;
                    foreach (var c in _cr) c.Culprit = e.Why == "up" && c.C < 1;
                    foreach (var p in _pops) if (p.Burst) p.Dur = 0;
                    Big("CAUGHT!", 1.9, "#ff8a7a"); break;
                case SleepEvent.Gate:
                    Hold = false; _ringAt = 0;
                    Play(() => SleepSounds.Good(4)); Haptic?.Invoke("success");
                    Big("NIGHT " + (G.Night + 1) + " DONE!", 1.6, "#ffe27a"); Feathers(640, 200, 14, 0);
                    _gateAt = _t + 1.3;
                    break;
                case SleepEvent.Over:
                    Hold = false; _ringAt = 0;
                    if (e.How == "full") { Play(() => SleepSounds.Good(4)); Big("WHAT A PARTY!", 1.4, "#ffe27a"); Feathers(640, 200, 30, 0); }
                    else if (e.How == "time") Big("SUNRISE!", 1.2, "#ffe9a8");
                    else Big(Blitz ? "GAME OVER" : "GROUNDED!", 1.2, "#ff8a7a");
                    _over = _t + (e.How == "full" ? 0.9 : 0.6);
                    break;
            }
        }

        static double Clamp(double v, double a, double b) => Math.Max(a, Math.Min(b, v));
        static double Lerp(double a, double b, double t) => a + (b - a) * t;
        static double Sm(double a, double b, double v) { double x = Clamp((v - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); }

        // view.js frameF, after the rules: everything that moves
        void Animate(double dt)
        {
            _mute = Paused || G.Over != null;
            var V = G.V; string ph = V?.Ph ?? "";
            bool frozen = G.Freeze > 0, opening = ph == "open" || frozen, fight = G.Held && !frozen;
            bool scared = fight && (ph == "stop" && (V.Kind == "mama" || V.Kind == "tease") || ph == "handle");
            double speed = 1 + 0.07 * (G.Mult - 1), fz = G.Freeze;
            _oScared = scared; _oFrozen = frozen; _oOpen = opening; _oSpeed = speed;
            _oSlinkT = frozen ? 1 - fz / 2100 : 0; _oSlink = frozen ? Clamp(1 - fz / 620, 0, 1) : 0;
            if (fight && !scared && !DirectorOff) Direct(dt, speed);
            _relief = Math.Max(0, _relief - dt * 1.15); if (G.Held) _relief = 0;
            _bedV += (-_bedX * 560 - _bedV * 15) * dt; _bedX += _bedV * dt;
            foreach (var c in _cr) StepSquish(c, _t, dt);
            StepPillows(dt); StepThrown(dt);
            StepQuilt(dt, _t, opening && !frozen);
            // the night
            double nT = fight ? 0 : frozen ? 0.45 : G.Lamp ? 0.62 : 1;
            _nightA += Clamp(nT - _nightA, -dt * 9, dt * 9);
            // the door (view.js doorS), the hall's light, Mama coming out (mamaS)
            _doorA = _doorS.Step(opening ? 1 : 0, opening ? dt : dt * 1.35);
            if (_doorA < 0) { _doorS.X = _doorA = 0; _doorS.V = Math.Abs(_doorS.V) * 0.22; }
            _hallA += Clamp((opening ? 1 : 0) - _hallA, -dt * 6, dt * 9);
            _mamaA = Clamp(_mamaS.Step(opening ? 1 : 0, opening ? dt : dt * 1.8), 0, 1.15);
            if (_doorA > 0.03) MamaPose(V, ph, frozen, dt);
            // the camera and the dark at the edges: closer the nearer she is
            double ten = frozen ? 0.55 : ph == "handle" ? 0.95 : ph == "stop" || ph == "linger" ? 0.6 : ph == "open" ? 0.7 : V != null && ph == "walk" && (V.Kind == "mama" || V.Kind == "tease" || V.Kind == "walker") ? 0.3 : 0;
            _vigA = Clamp(_vigS.Step(ten, dt), 0, 1);
            if (ten >= 0.6 && !frozen) { _beat -= dt; if (_beat <= 0) { _beat = ph == "handle" ? 0.42 : 0.7; Play(SleepSounds.Heart); } } else _beat = 0;
            double ck = _camK.Step(1 + (frozen ? 0.1 : ph == "handle" ? 0.035 : ph == "stop" ? 0.018 : 0), dt), fx0 = _camFx.Step(frozen ? BX(800) : ten > 0 ? BX(760) : 585, dt), fy0 = _camFy.Step(frozen ? 250 : 270, dt);
            ck = Math.Max(1, ck);   // (the stage covers the screen: never smaller than it)
            _M = _M0 * Affine.Translate((1 - ck) * fx0, (1 - ck) * fy0) * Affine.ScaleBy(ck, ck);
            // the hall's light under the door, and what walks in it
            bool seen = V != null && V.Kind != "chime" && ph != "open";
            _underA += Clamp((seen && !frozen ? 1 : 0) - _underA, -dt * 5, dt * 6);
            if (_ringAt > 0 && G.Ring > 0 && _t >= _ringAt) { _ringAt = _t + 0.26; Play(SleepSounds.Ring); }
            if (!frozen && _caughtBy.Type != null) _caughtBy = default;
            _shake = Math.Max(0, _shake - dt); _shakeX = _shake > 0 ? (_r.NextDouble() - 0.5) * 16 * _shake : 0;
            // feathers and words; z's over the sleepers (view.js: anywhere over the bed, all of them in)
            StepFeathers(dt, fight);
            StepPops(dt);
            if (!fight && _r.NextDouble() < dt * 1.2 && !frozen && !opening && _relief <= 0 && _quiltMin > 0.9)
            { var p = Pop("z", 520 + _r.NextDouble() * 300, 300, 16 + _r.NextDouble() * 12, "#ffffff", 1.4, 60, "#3a2a6a"); if (p != null) p.Z = true; }
            StepFx(dt);
            _bigLeft = Math.Max(0, _bigLeft - dt);
            _mute = false;
        }

        // ---- Mama Paws (view.js): looking round while the door's open, cross when she caught somebody ----------------------------
        static readonly double[]
            MTurn = Kt("[[0, -0.1], [0.18, -0.5, 'io'], [0.4, -0.5], [0.56, 0.16, 'io'], [0.68, 0.16], [0.82, -0.42, 'io'], [0.9, -0.36], [1, 0]]"),
            MLx = Kt("[[0, 0], [0.16, -1, 'io'], [0.4, -1], [0.54, 0.8, 'io'], [0.68, 0.8], [0.8, -1, 'io'], [0.9, -0.6], [1, 0]]"),
            MTilt = Kt("[[0, 0], [0.2, -7, 'io'], [0.4, -5], [0.58, 6, 'io'], [0.82, -5, 'io'], [1, 0]]"),
            MClose = Kt("[[0, 0], [0.2, 0.4, 'io'], [0.5, 0.35], [0.64, 0.1], [0.82, 0.4], [0.9, 0]]"),
            MPitch = Kt("[[0, 0], [0.86, 0], [0.93, -0.5, 'io'], [1, 0.1]]"),
            MEarL = Kt("[[0, 0], [0.3, 9, 'o'], [0.7, 4], [1, 0]]"),
            MEarR = Kt("[[0, 0], [0.6, 9, 'o'], [0.8, 2], [1, 0]]"),
            MRot = Kt("[[0, 0], [0.2, -7, 'io'], [0.42, -6], [0.6, 2, 'io'], [0.82, -5, 'io'], [1, 0]]"),
            MX = Kt("[[0, 0], [0.2, -12, 'io'], [0.42, -10], [0.6, 3, 'io'], [0.82, -8, 'io'], [1, 6]]");
        double _mx, _my, _ms = 1, _mr; bool _mad;
        void MamaPose(SleepVisit V, string ph, bool frozen, double dt)
        {
            _mad = frozen && _caughtBy.Type != null;
            double u = V != null && ph == "open" ? Clamp(V.U / V.Dur, 0, 1) : 1, mA = _mamaA;
            var m = _mamaLink.Ext; Array.Clear(m, 0, m.Length);
            _mx = Lerp(30, -3, mA); _my = 0; _ms = Lerp(0.86, 1, mA); _mr = 0;
            if (_mad)
            {
                double f = _oSlinkT * 2.1; bool tap = f > 0.45;
                _my = f < 0.3 ? -16 * Math.Sin(f / 0.3 * Math.PI) : 0;
                m[Ch.Turn] = -0.32 + (tap ? 0.13 * Math.Sin(f * 11) * (f < 1.3 ? 1 : 0) : 0); m[Ch.Lx] = -1; m[Ch.Ly] = 0.35; m[Ch.Wide] = f < 0.35 ? 1 : 0;
                m[Ch.Open] = f < 0.35 ? 0.7 : f < 1.2 ? 0.35 + 0.3 * Math.Sin(f * 24) : 0; m[Ch.Frown] = f > 0.3 ? 1 : 0; m[Ch.Smile] = -0.6; m[Ch.Sq] = f < 0.3 ? -0.16 : 0.03;
                m[Ch.FootR] = tap ? 5 * Math.Max(0, Math.Sin(f * 17)) : 0; m[Ch.HLx] = 6; m[Ch.HRx] = -6; m[Ch.HLy] = -2; m[Ch.HRy] = -2; m[Ch.ArmL] = 26; m[Ch.ArmR] = 26;
                m[Ch.EarL] = m[Ch.EarR] = f < 0.35 ? 14 : -4;
                _ms *= 1 + 0.05 * Sm(0, 0.4, f); _mx -= 8 * Sm(0, 0.4, f);
                _steam -= dt;
                if (tap && _steam <= 0) { _steam = 0.28; Puff(SleepArt.DX + SleepArt.DW / 2 - 52, SleepArt.DY + 40); Puff(SleepArt.DX + SleepArt.DW / 2 + 52, SleepArt.DY + 40); }
            }
            else
            {
                m[Ch.Turn] = K(MTurn, u); m[Ch.Lx] = K(MLx, u); m[Ch.Ly] = 0.4; m[Ch.Htilt] = K(MTilt, u); m[Ch.Close] = K(MClose, u); m[Ch.Smile] = u > 0.86 ? 1 : 0.1; m[Ch.Hap] = u > 0.88 ? 1 : 0;
                m[Ch.Pitch] = K(MPitch, u); m[Ch.EarL] = K(MEarL, u); m[Ch.EarR] = K(MEarR, u); m[Ch.HLx] = -4; m[Ch.HLy] = -11; m[Ch.Sq] = 0.015 * Math.Sin(_t * 5);
                _mr = K(MRot, u); _mx += K(MX, u); _my = -3 * Math.Abs(Math.Sin(_t * 5)) * (u < 0.15 || u > 0.9 ? 1 : 0.2);
            }
            // (the prototype cuts her to the doorway, a box opening as she comes (out2), so her ear past the door's right side
            // isn't seen while she slides in from the right; a rig isn't cut here: she's kept inside that box's right side (her
            // drawing is 70 % of her box's width, ~68 x ms each side of the middle: 72 with a margin), which only moves her
            // left in her first moments (23 px at most, still well inside the doorway's left side); past them the door's leaf,
            // swung past its hinge, is over that side)
            _mx = Math.Min(_mx, 1098 + 26 * Sm(0.55, 1, mA) - 1029 - 72 * _ms);
        }

        // ---- feathers ----------------------------------------------------------------------------------------------------
        // (view.js: 28 % of them in front of everything, the rest just over the quilt, behind those fighting; 44 at most)
        sealed class Feath { public ScreenPiece P; public bool On, Fr; public double X, Y, Vx, Vy, R, W, S, Sw, Life, Ld, Floor; }
        readonly Feath[] _fe = new Feath[44];
        void Feathers(double x, double y, int n, double dir)
        {
            for (int i = 0, made = 0; i < _fe.Length && made < n; i++)
            {
                var f = _fe[i]; if (f.On) continue;
                f.On = true; made++; f.X = x; f.Y = y; f.Vx = (_r.NextDouble() - 0.5) * 260 + dir * 120; f.Vy = -60 - _r.NextDouble() * 190;
                f.R = _r.NextDouble() * 6; f.W = (_r.NextDouble() - 0.5) * 8; f.S = 0.56 + _r.NextDouble() * 0.42; f.Sw = _r.NextDouble() * 6; f.Life = 0; f.Ld = 0; f.Floor = 420 + (i % 7) * 14;
                f.Fr = _r.NextDouble() < 0.28;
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

        // ---- words that pop, the bursts, Mama's steam --------------------------------------------------------------------
        sealed class PopW { public ScreenPiece P; public double X, Y, T, Dur, Rise, Rot, Size; public bool Burst, Z, Puff; public float W, H; }
        readonly List<PopW> _pops = new List<PopW>(16);
        readonly Dictionary<string, (string svg, float w, float h)> _words = new Dictionary<string, (string, float, float)>();
        readonly ScreenPiece[] _puff = new ScreenPiece[4];
        int _popN, _puffN;
        (string svg, float w, float h) WordOf(string text, double size, string col, string edge = SleepArt.BR)
        {
            string key = text + "|" + (int)size + "|" + col + "|" + edge;
            if (!_words.TryGetValue(key, out var w)) _words[key] = w = SleepArt.Word(text, (float)(size * _k), col, edge);
            return w;
        }
        PopW Pop(string text, double x, double y, double size, string col, double dur, double rise = 26, string edge = SleepArt.BR)
        {
            if (string.IsNullOrEmpty(text)) return null;
            if (_pops.Count >= 12) _pops.RemoveAt(0);
            var (svg, w, h) = WordOf(text, size, col, edge);
            var p = new PopW { P = new ScreenPiece { Id = "sl pop " + (_popN++ % 14), Svg = svg, W = w, H = h, Margin = 4 }, X = x, Y = y, Dur = dur, Rise = rise, Rot = (_r.NextDouble() - 0.5) * 0.2, W = w, H = h };
            _pops.Add(p);
            return p;
        }
        // a hit's burst (squad.js land: the star and its word together, 0.5 s)
        void PopBurst(string text, double x, double y)
        {
            if (_pops.Count >= 11) _pops.RemoveAt(0);
            double rot = (_r.NextDouble() - 0.5) * 0.2;
            var star = _burstP[_burstN++ % _burstP.Length];
            _pops.Add(new PopW { P = star, X = x, Y = y, Dur = 0.5, Rise = 8, Rot = rot, Burst = true, W = star.W, H = star.H });
            if (!_burstWord.TryGetValue(text, out var wp))
            {
                var (svg, w, h) = WordOf(text, 16, "#ff6a3d", "#fff");
                _burstWord[text] = wp = new ScreenPiece { Id = "sl burst " + text, Svg = svg, W = w, H = h, Margin = 4 };
            }
            _pops.Add(new PopW { P = wp, X = x, Y = y, Dur = 0.5, Rise = 8, Rot = rot, Burst = true, W = wp.W, H = wp.H });
        }
        void Puff(double x, double y)
        {
            if (_pops.Count >= 12) _pops.RemoveAt(0);
            var pc = _puff[_puffN++ % _puff.Length];
            _pops.Add(new PopW { P = pc, X = x, Y = y, Dur = 0.42, Rise = 34, Rot = 0, Puff = true });
        }
        // a night on its own: a note floating up, each a picture drawn once
        readonly ScreenPiece[] _note = new ScreenPiece[6];
        int _noteN;
        void Note(double x, double y)
        {
            if (_pops.Count >= 12) return;
            var pc = _note[_noteN++ % 6];
            foreach (var q in _pops) if (q.P == pc) return;
            _pops.Add(new PopW { P = pc, X = x, Y = y, Dur = 1.15, Rise = 58, Rot = (_r.NextDouble() - 0.5) * 0.5, W = pc.W, H = pc.H });
        }
        void StepPops(double dt)
        {
            for (int i = _pops.Count - 1; i >= 0; i--)
            {
                var p = _pops[i]; p.T += dt;
                if (p.T > p.Dur) _pops.RemoveAt(i);
            }
        }

        string _bigText, _bigCol, _bigColFor; double _bigLeft, _bigUntil;
        void Big(string text, double d, string col) { _bigText = text; _bigCol = col; _bigLeft = d; }

        // ---- drawing (view.js's layers, in its order) ----------------------------------------------------------------------
        // (where each one's pillow is in bed, how it lies: view.js bedPil)
        static readonly double[] BedPX = { 482, 564, 644, 724, 800 }, BedPR = { -4, 3, -2, 4, -3, 3 };
        List<ScreenPiece> Compose()
        {
            var L = _list; L.Clear();
            var V = G.V; string ph = V?.Ph ?? ""; bool frozen = G.Freeze > 0, opening = ph == "open" || frozen;
            // the room (only it shakes when she catches you), the string lights, the clock, the lamp
            _room.Transform = AtRaw(_shakeX, 0); L.Add(_room);
            double lit = Clamp((1 - _nightA) * 1.7, 0, 1);
            if (lit > 0.01) { _zone = true; _lights.Transform = At(354, 32); _zone = false; _lights.Opacity = (float)lit; L.Add(_lights); }
            _clock.Transform = G.Ring > 0 ? St(347, 280) * Affine.Rotate(Math.Sin(_t * 60) * 13) * Affine.ScaleBy(1.35, 1.35) * Affine.Translate(331.5 - 347, 253.5 - 280) * _ik : At(331.5, 253.5);
            L.Add(_clock);
            if (G.Lamp) { _lamp.Transform = At(181, 116); _lamp.Opacity = (float)(0.85 + 0.15 * Math.Sin(_t * 9)); L.Add(_lamp); }
            // the bed's pillows (going as they're taken up), the shadows on the mattress, pillows dropped on the way to bed
            foreach (var c in _cr)
            {
                if (c.Bed == null) { if (!_pil.Air) AddPillow(L); continue; }
                double h = _qH[c.Q]; if (h <= 0.005) continue;
                c.Bed.Transform = St(_np == 6 ? 479 + 64.6 * c.Q : BedPX[c.Q], 298 + _bedX * 0.6) * Affine.Rotate(BedPR[c.Q]) * Affine.Translate(-58, -36) * _ik; c.Bed.Opacity = (float)Math.Min(1, h); L.Add(c.Bed);
            }
            foreach (var c in _cr)
                if (c.HasP && c.ShA > 0.005)
                {
                    c.Shadow.Transform = St(c.ShX, c.ShY) * Affine.ScaleBy(c.ShRx / 50, c.ShRy / 10) * Affine.Translate(-52, -12) * _ik;
                    c.Shadow.Opacity = (float)c.ShA; L.Add(c.Shadow);
                }
            foreach (var p in _prj) if (p.On && !p.Front) AddPrj(L, p);
            // those in bed, the quilt over them (its five soft places, its hem, the paws on its edge)
            foreach (var c in _cr) if (c.CovNow > 0.5) AddSq(L, c);
            AddQuilt(L);
            bool qOpen = opening && !frozen;
            foreach (var c in _cr)
            {
                // (everyone's: a pair in its own colour, drawn once as its rig is linked; its own arms are off while they show)
                if (c.Paws == null && c.Link.Ready) c.Paws = Drawn("sl paws " + c.I, SleepArt.Paws(c.Link.PawFill, c.Link.PawLine), -33, -14, 66, 28);
                double v = Sm(InBed, 1, c.C); if (c.Paws == null || v <= 0.02) continue;
                c.Paws.Transform = St(_qx[c.Q], _qY[c.Q] + 10 + 14 * (1 - v) + (qOpen ? Math.Sin(_t * 58 + c.Spot) * 0.9 : 0)) * Affine.ScaleBy(v * 0.92, v * 0.92) * Affine.Translate(-33, -14) * _ik;
                L.Add(c.Paws);
            }
            // feathers behind those fighting, those fighting (the back row, then the front), pillows flying
            foreach (var f in _fe) if (f.On && !f.Fr) AddFeather(L, f);
            foreach (var c in _cr) if (c.CovNow <= 0.5 && c.F1 <= 400) AddSq(L, c);
            foreach (var c in _cr) if (c.CovNow <= 0.5 && c.F1 > 400) AddSq(L, c);
            foreach (var p in _prj) if (p.On && p.Front) AddPrj(L, p);
            if (Alone && _pil.Air) AddPillow(L);
            // the night (a multiply in the prototype; here a deep blue over the room), the hall's light, the dark at the edges
            if (_nightA > 0.01) { _veil.Transform = Affine.ScaleBy(_w / 8.0, _h / 8.0); _veil.Opacity = (float)(0.5 * _nightA); L.Add(_veil); }
            if (_hallA > 0.01) { _hallGlow.Transform = At(560, 80); _hallGlow.Opacity = (float)(_hallA * (0.35 + 0.65 * _nightA) * (0.96 + 0.04 * Math.Sin(_t * 13))); L.Add(_hallGlow); }
            if (_vigA > 0.01) { _vig.Transform = AtRaw(0, 0); _vig.Opacity = (float)_vigA; L.Add(_vig); }
            // the door's frame over the night, darkened as the door is (view.js frame: brightness, not the night's blue)
            _frame.Transform = At(937, 71); L.Add(_frame);
            if (_nightA > 0.01) { _frameShade.Transform = St(939, 73) * Affine.ScaleBy(172 / 8.0, 222 / 8.0); _frameShade.Opacity = (float)(0.42 * _nightA); L.Add(_frameShade); }
            // the hall and Mama in it (her rig mounted early and kept hidden while the door's shut)
            bool mamaUp = _mountN > _cr.Count;
            if (_doorA > 0.03)
            {
                _hall.Transform = At(949.5, 83.5); L.Add(_hall);
                var MB = St(1029 + _mx, 281.64 + _my) * Affine.Rotate(_mr) * Affine.ScaleBy(_ms, _ms) * Affine.Translate(-96, -176.64);
                if (mamaUp) { _mama.Transform = MB * Affine.ScaleBy(1.92, 1.92); _mama.Opacity = 1; L.Add(_mama); }
                // (her box's cut: the doorway while she's coming, wider as she steps out; the rig itself isn't cut: the door
                // covers it)
                double o2 = Sm(0.55, 1, _mamaA);
                SetClip(_mamaClip, 922 + Lerp(30, 0, o2), 52 + Lerp(34, 0, o2), 1128 - Lerp(30, 4, o2), 321 - Lerp(26, 0, o2));
                _cap.Transform = MB * Affine.Translate(26, -42) * _ik; L.Add(_cap);
                if (!_mad && _mamaLink.HasPaw)
                {
                    var CN = MB * Affine.Translate(1.92 * (_mamaLink.PawX - 1), 1.92 * (_mamaLink.PawY - 2)) * Affine.Rotate(-_mr);
                    double fl = 1 + 0.12 * Math.Sin(_t * 17) + 0.07 * Math.Sin(_t * 29), g = 19 * fl / 20;
                    _cGlow.Transform = CN * Affine.Translate(0, -32.64) * Affine.ScaleBy(g, g) * Affine.Translate(-40, 32.64 - 72) * _ik; L.Add(_cGlow);
                    _cBody.Transform = CN * Affine.Translate(-20, -26) * _ik; L.Add(_cBody);
                    _cFlame.Transform = CN * Affine.Translate(0, -24.192) * Affine.ScaleBy(2 - fl, fl) * Affine.Translate(-10, 24.192 - 46) * _ik; L.Add(_cFlame);
                }
            }
            else if (mamaUp) { _mama.Opacity = 0; L.Add(_mama); }
            AddDoor(L, ph);
            if (_underA > 0.01 && _doorA < 0.3)
            {
                _under.Transform = At(SleepArt.DX - 32, SleepArt.DY + SleepArt.DH - 8); _under.Opacity = (float)_underA; L.Add(_under);
                if (V != null && V.Kind != "chime") AddFeet(V, ph);
            }
            // the front (view.js's canvas over everything): swooshes, hits, feathers in front, the words, the snorer's bubble
            AddSwooshes(L);
            foreach (var h in _hits)
            {
                if (!h.On) continue;
                double u = h.T / 0.2, sc = 0.35 + 0.65 * u, pad = h.Big ? 50 : 36;
                h.P.Picture = HitPics[(h.Big ? 0 : 3) + Math.Min(2, (int)(u * 3))]; h.P.W = h.P.H = (float)(2 * pad * _k);
                h.P.Transform = St(h.X, h.Y) * Affine.ScaleBy(sc, sc) * Affine.Translate(-pad, -pad) * _ik; h.P.Opacity = (float)(1 - u); L.Add(h.P);
            }
            foreach (var f in _fe) if (f.On && f.Fr) AddFeather(L, f);
            foreach (var p in _pops) { PlacePop(p); L.Add(p.P); }
            foreach (var c in _cr)
                if (c.Spot == 4 && c.C >= 1 && !opening && _relief <= 0)
                {
                    double bb = Math.Sin(_t * (1.5 + c.Spot * 0.12) + c.Spot), R = 6 + 9 * Math.Max(0, bb);
                    _snore.Transform = St(c.B0 + 24 + R * 0.8, c.B1 - 34 - R * 0.8) * Affine.ScaleBy(R / 15, R / 15) * Affine.Translate(-17, -17) * _ik; _snore.Opacity = 0.9f; L.Add(_snore);
                }
            // Mama's words (over the room, not moved by the camera)
            if (frozen && _caughtBy.Type != null) { DrawBubble(); L.Add(_bubble); }
            if (ShowHud) Hud(L, frozen, opening);
            return L;
        }
        static readonly string[] HitPics = { "Sleep/fx-hit-b0", "Sleep/fx-hit-b1", "Sleep/fx-hit-b2", "Sleep/fx-hit-s0", "Sleep/fx-hit-s1", "Sleep/fx-hit-s2" };

        // the quilt (squad.js drawQuilt, its points from StepQuilt): the sides' purple, the 10 stretches of its top line
        // (each sheared from its two points, cut at the hem's top), the sheet's corners, the front, the sides' outline, the
        // puffs' highlights over the places somebody's in
        void AddQuilt(List<ScreenPiece> L)
        {
            SetClip(_qClip, 300, -400, 1000, 472);
            _zone = true;
            double x0 = _tx[0], e0 = _ty[0], x1 = _tx[2 * _np], e1 = _ty[2 * _np], dl = Math.Max(1, 446 - e0), dr = Math.Max(1, 446 - e1);
            _qSideL.Transform = St(x0, e0) * Affine.ScaleBy((x0 - 346) / 32, dl / 32) * Affine.Translate(-32, 0) * _ik; L.Add(_qSideL);
            _qSideR.Transform = St(x1, e1) * Affine.ScaleBy(-(936 - x1) / 32, dr / 32) * Affine.Translate(-32, 0) * _ik; L.Add(_qSideR);
            for (int k = 0; k < 2 * _np; k++)
            {
                double xa = _tx[k], ya = _ty[k], w = _tx[k + 1] - xa, s = w / QW[_qPk[k]], m = (_ty[k + 1] - ya) / w;
                _qSeg[k].Transform = Mz * new Affine(s, m * s, 0, 1, xa, ya) * Affine.Translate(k == 0 ? 0 : -2, -3) * _ik;
                L.Add(_qSeg[k]);
            }
            _qSheetL.Transform = St(x0, e0) * Affine.ScaleBy(23 * (x0 - 346) / dl / 32, 23 / 32.0) * Affine.Translate(-32, 0) * _ik; L.Add(_qSheetL);
            _qSheetR.Transform = St(x1, e1) * Affine.ScaleBy(-23 * (936 - x1) / dr / 32, 23 / 32.0) * Affine.Translate(-32, 0) * _ik; L.Add(_qSheetR);
            _qFront.Transform = At(326, 425); L.Add(_qFront);
            void Edge(ScreenPiece p, double xa, double ya, double xb, double yb)
            {
                double dx = xb - xa, dy = yb - ya, len = Math.Sqrt(dx * dx + dy * dy);
                p.Transform = St(xa, ya) * Affine.Rotate(Math.Atan2(dy, dx) * 180 / Math.PI) * Affine.ScaleBy(len / 64, 1) * Affine.Translate(0, -2) * _ik; L.Add(p);
            }
            Edge(_qBarL, x0, e0, 346, 446); Edge(_qBarR, x1, e1, 936, 446);
            for (int i = 0; i < _np; i++)
            {
                if (!_qOn[i] || _qH[i] <= 0.9) continue;
                double sn = Math.Sin(_t * (1.5 + i * 0.12) + i), w = 26 + 2 * sn, y = 424 - 5 * _qs[i].X - 2 * sn;
                _qBump[i].Transform = St(_qx[i], y) * Affine.ScaleBy(w / 26, 1) * Affine.Translate(-29, -15) * _ik;
                _qBump[i].Opacity = 0.75f; L.Add(_qBump[i]);
            }
            _zone = false;
        }

        // a stage box (x0, y0)-(x1, y1) as a screen cut (the camera only moves and scales)
        void SetClip(float[] c, double x0, double y0, double x1, double y1)
        {
            x0 = BX(x0); x1 = BX(x1);
            c[0] = (float)(_M.A * x0 + _M.E); c[1] = (float)(_M.D * y0 + _M.F); c[2] = (float)(_M.A * (x1 - x0)); c[3] = (float)(_M.D * (y1 - y0)); c[4] = 0;
        }

        void AddSq(List<ScreenPiece> L, Cr c)
        {
            if (!c.HasP || c.I >= _mountN) return;
            c.Piece.Transform = St(c.Wx, c.Wy - (96 - c.Wpv) * c.Ws + c.Lift) * Affine.Rotate(c.Wr) * Affine.ScaleBy(c.Ws, c.Ws) * Affine.Translate(-50, -c.Wpv);
            c.Piece.Opacity = 1; L.Add(c.Piece);
        }

        void AddPrj(List<ScreenPiece> L, Prj p)
        {
            double s = p.S * p.Size / 146;
            p.P.Transform = St(p.Px, p.Py) * Affine.Rotate(p.R) * Affine.ScaleBy(s, s) * Affine.Translate(-26, -36) * _ik;
            p.P.Opacity = (float)Clamp(p.A, 0, 1); L.Add(p.P);
        }

        void AddFeather(List<ScreenPiece> L, Feath f)
        {
            double a = f.Ld > 0 ? 1 - f.Ld * 2 : 1;
            f.P.Transform = St(f.X, f.Y) * Affine.Rotate((f.R + Math.Sin(f.Sw) * 0.4) * 180 / Math.PI) * Affine.ScaleBy(f.S * (0.55 + 0.45 * Math.Abs(Math.Cos(f.Sw * 0.8))), f.S) * Affine.Translate(-12, -19) * _ik;
            f.P.Opacity = (float)Clamp(a, 0, 1); L.Add(f.P);
        }

        // the swoosh behind a swung pillow (squad.js drawSwoosh): each sample joined to the one before it (the same swing)
        // by a quad, two triangles of one white triangle picture
        void AddSwooshes(List<ScreenPiece> L)
        {
            int k = 0;
            foreach (var b in _tr)
            {
                if (!b.On) continue;
                Tr a = null; foreach (var q in _tr) if (q.On && q.Id == b.Id && q.N < b.N && (a == null || q.N > a.N)) a = q;
                if (a == null || k + 2 > _tri.Length) continue;
                float op = (float)(0.5 * (1 - b.T / 0.13));
                Tri(L, _tri[k++], a.X, a.Y, b.X, b.Y, a.X0, a.Y0, op);
                Tri(L, _tri[k++], b.X0, b.Y0, a.X0, a.Y0, b.X, b.Y, op);
            }
        }
        void Tri(List<ScreenPiece> L, ScreenPiece p, double x0, double y0, double x1, double y1, double x2, double y2, float op)
        {
            double s = 32 * _k;
            x0 = BX(x0); x1 = BX(x1); x2 = BX(x2);
            p.Transform = _M * new Affine((x1 - x0) / s, (y1 - y0) / s, (x2 - x0) / s, (y2 - y0) / s, x0, y0);
            p.Opacity = op; L.Add(p);
        }

        // the door (view.js: rotateY(dA x 108°) on its hinge, perspective 900 from the doorway's middle): its picture in
        // vertical strips (each its own small picture), each placed where its part of the door is seen; a dark over it as the night
        // has (the door's drawn over Mama, after the night); the knob tried on its own while it's shut
        double DoorXp(double x, double cs, double sn)
        {
            double xr = x - SleepArt.DW, X = SleepArt.DW + xr * cs, Z = -xr * sn, f = 900 / (900 - Z);
            return SleepArt.DW / 2 + (X - SleepArt.DW / 2) * f;
        }
        void AddDoor(List<ScreenPiece> L, string ph)
        {
            bool handle = ph == "handle";
            double jig = handle ? Math.Sin(_t * 70) * 0.8 : 0, dA = _doorA;
            float shade = (float)(0.42 * _nightA);
            string pic = dA > 0.8 ? "Sleep/door-nosign" : handle && dA < 0.002 ? "Sleep/door-noknob" : "Sleep/door";
            if (dA < 0.002)
            {
                _door.Picture = pic; _door.Transform = At(949.5 + jig, 83.5); L.Add(_door);
                if (handle) { _knob.Transform = St(SleepArt.DX + 16 + jig, SleepArt.DY + 106) * Affine.Rotate(22 + 15 * Math.Sin(_t * 24)) * Affine.Translate(-10, -10) * _ik; L.Add(_knob); }
                if (shade > 0.005) { _doorShade.Transform = St(949.5 + jig, 83.5) * Affine.ScaleBy(151 / 8.0, 214 / 8.0); _doorShade.Opacity = shade; L.Add(_doorShade); }
                return;
            }
            // each strip where perspective puts its two edges, in two halves: the top half sheared so the door's top edge is
            // the straight line it is, the bottom half so its bottom edge is (they overlap 2 px at the middle); the dark over
            // it after
            double th = dA * 108 * Math.PI / 180, cs = Math.Cos(th), sn = Math.Sin(th), cy = SleepArt.DH / 2, DW = SleepArt.DW;
            var pics = DoorPics; int set = dA > 0.8 ? 2 : 0;
            for (int i = 0; i < DoorN; i++)
            {
                double xa = DoorCut[i] / 2.0 - 2.5, xb = DoorCut[i + 1] / 2.0 - 2.5, w = xb - xa, xm = (xa + xb) / 2;
                // (each a third of a px wider on both sides than its place: no crack between two strips)
                double pa = DoorXp(xa, cs, sn), pb = DoorXp(xb, cs, sn), e = pb >= pa ? 0.35 : -0.35, sx = (pb - pa + 2 * e) / w;
                double fa = 900 / (900 + (xa - DW) * sn), fb = 900 / (900 + (xb - DW) * sn), fm = (fa + fb) / 2, df = (fb - fa) / w;
                double ex = SleepArt.DX + jig + pa - e - xa * sx, ey = SleepArt.DY + cy - cy * fm;
                double bt = -cy * df, bb = (SleepArt.DH - cy) * df;
                var t = _doorT[i]; t.Picture = pics[set][i]; t.Transform = Md * new Affine(sx, bt, 0, fm, ex, ey - bt * xm) * Affine.Translate(xa, -2.5) * _ik; L.Add(t);
                var b = _doorB[i]; b.Picture = pics[set + 1][i]; b.Transform = Md * new Affine(sx, bb, 0, fm, ex, ey - bb * xm) * Affine.Translate(xa, cy - 2) * _ik; L.Add(b);
            }
            if (shade <= 0.005) return;
            // (the dark: the door's top half and bottom half, each one piece sheared to its edge and cut at the middle line)
            SetClip(_doorShClipT, -2000, -2000, 4000, SleepArt.DY + cy); SetClip(_doorShClipB, -2000, SleepArt.DY + cy, 4000, 2000);
            double xl = SleepArt.DX + jig + DoorXp(-2.5, cs, sn), xr = SleepArt.DX + jig + DoorXp(148.5, cs, sn), dx = xr - xl;
            double fl = 900 / (900 + (-2.5 - DW) * sn), fr = 900 / (900 + (148.5 - DW) * sn), mid = SleepArt.DY + cy;
            double ytl = mid - (cy + 2.5) * fl, ytr = mid - (cy + 2.5) * fr, ybl = mid + (SleepArt.DH - cy + 2.5) * fl, ybr = mid + (SleepArt.DH - cy + 2.5) * fr;
            double ht = mid - Math.Min(ytl, ytr) + 4, hb = Math.Max(ybl, ybr) - mid + 4;
            _doorShT.Transform = Md * new Affine(dx / 8, (ytr - ytl) / 8, 0, ht / 8, xl, ytl); _doorShT.Opacity = shade; L.Add(_doorShT);
            _doorShB.Transform = Md * new Affine(dx / 8, (ybr - ybl) / 8, 0, hb / 8, xl, ybl - hb); _doorShB.Opacity = shade; L.Add(_doorShB);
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
            double y = p.Y - p.Rise * k, a = k > 0.75 ? (1 - k) * 4 : 1;
            if (p.Puff)
            {
                double R = 5 + 9 * k;
                p.P.Transform = St(p.X, y) * Affine.ScaleBy(sc * R / 14, sc * R / 14) * Affine.Translate(-16, -16) * _ik;
                p.P.Opacity = (float)Clamp(a * 0.85, 0, 1);
                return;
            }
            p.P.Transform = At(p.X, y) * Affine.Rotate(p.Rot * 180 / Math.PI) * Affine.ScaleBy(sc, sc) * Affine.Translate(-p.W / 2, -p.H / 2);
            p.P.Opacity = (float)Clamp(a, 0, 1);
        }

        string _bubbleFor;
        void DrawBubble()
        {
            string l1, l2;
            int culprits = 0; Cr one = null; foreach (var c in _cr) if (c.Culprit) { culprits++; one = c; }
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
            _bubble.Transform = _M0 * Affine.Translate(736, 90) * _ik;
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
            // the party bar (its fill by steps of 2 %) and its stars (Blitz: to the next night, the moon at its end)
            {
                int step = (int)Math.Round(Clamp(G.Party, 0, 100) / 2), stars = Blitz ? -1 : G.Stars();
                int key = step * 4 + stars + 1;
                if (_barFor != key) { _barFor = key; var (b, bw, bh) = SleepArt.PartyBar(380, step / 50.0, stars); _bar.Svg = b; _bar.W = bw; _bar.H = bh; }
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
            // (no clock: 2026-12-15, the user: "there will be no timer")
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
