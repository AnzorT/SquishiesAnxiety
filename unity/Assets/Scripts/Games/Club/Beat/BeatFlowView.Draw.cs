// Drop the Beat's frame (2026-12-11, the sketch's game.js frame / lights / photos): the pieces in the sketch's order (the
// room under the camera's zoom, the lights, the crowd, the speaker stacks, the squad, the lasers and the confetti; then
// the booth, the orbs, the cards) with the moving pictures' layers between them (BeatSprites). Each piece is made once
// and kept: only its transform and opacity change, its picture only when what it shows does.
using System;
using System.Collections.Generic;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Games.Club.Beat
{
    public sealed partial class BeatFlowView
    {
        public readonly BeatSprites Sprites;
        // the art cells
        int _cTile0, _cTrim, _cEdge, _cPool, _cBeam, _cSpot, _cLaser, _cWhite, _cGlint;
        readonly int[] _cSpk = new int[4], _cCone = new int[2];
        BeatLayer _lEdge, _lTiles, _lGlints, _lCrowd, _lWash, _lSpk, _lDancers, _lLasers, _lFx;
        void RegisterArt()
        {
            _cTile0 = Sprites.Cells.Count;
            for (int r = 0; r < BeatStage.DfTileRows; r++) for (int c = 0; c < BeatStage.DfCols; c++) Sprites.Add(BeatArt.Tile(c, r));
            _cTrim = Sprites.Add(BeatArt.Trim()); _cEdge = Sprites.Add(BeatArt.Edge()); _cPool = Sprites.Add(BeatArt.Pool()); _cBeam = Sprites.Add(BeatArt.Beam());
            _cSpot = Sprites.Add(BeatArt.BeamSpot()); _cLaser = Sprites.Add(BeatArt.Laser()); _cWhite = Sprites.Add(BeatArt.White()); _cGlint = Sprites.Add(BeatArt.Glint());
            // (the right stack is the left one mirrored: its cells are the left's, drawn flipped)
            string[] parts = { "body", "rims", "lite", "glow" };
            for (int p = 0; p < 4; p++) _cSpk[p] = Sprites.Add(BeatArt.Speaker("L", parts[p]));
            for (int w = 0; w < 2; w++) _cCone[w] = Sprites.Add(BeatArt.SpeakerCone("L", w));
            _lEdge = Sprites.Layer("edge"); _lTiles = Sprites.Layer("tiles"); _lGlints = Sprites.Layer("glints"); _lCrowd = Sprites.Layer("crowd");
            _lWash = Sprites.Layer("wash"); _lSpk = Sprites.Layer("speakers"); _lDancers = Sprites.Layer("dancers"); _lLasers = Sprites.Layer("lasers"); _lFx = Sprites.Layer("fx");
        }

        // ---- the pieces, made once each (nothing made in a frame that shows nothing new: OPTIMIZATION.md) ----
        readonly Dictionary<string, ScreenPiece> _p = new Dictionary<string, ScreenPiece>();
        readonly List<ScreenPiece> _list = new List<ScreenPiece>(128);
        ScreenPiece P(string id) { if (!_p.TryGetValue(id, out var p)) _p[id] = p = new ScreenPiece { Id = "db " + id, Margin = 2 }; return p; }
        static void Set(ScreenPiece p, BeatPic pic) { p.Svg = pic.Svg; p.W = pic.W; p.H = pic.H; p.Picture = null; }
        /// <summary>A drawing's piece at its stage box under `layer` (stage px -> screen dp), `local` in the layer's px.</summary>
        void Add(ScreenPiece p, in BeatPic pic, Affine layer, double opacity = 1) => Add(p, pic, layer, Affine.Identity, opacity);
        void Add(ScreenPiece p, in BeatPic pic, Affine layer, Affine local, double opacity = 1)
        {
            p.Clip = null;
            if (opacity <= 0.003 || p.Svg == null) return;
            p.Transform = layer * local * Affine.Translate(pic.X, pic.Y) * Affine.ScaleBy(1 / pic.K, 1 / pic.K);
            p.Opacity = (float)opacity;
            _list.Add(p);
        }
        // each piece's drawing, kept with what it was made from (a word, a number): `Need(id, s, d) ? Keep(id, Make(..), s, d) : Got(id)`
        sealed class Kept { public BeatPic Pic; public string S; public double D; public bool Made; }
        readonly Dictionary<string, Kept> _kept = new Dictionary<string, Kept>();
        Kept KeptOf(string id) { if (!_kept.TryGetValue(id, out var k)) _kept[id] = k = new Kept(); return k; }
        bool Need(string id, string s = null, double d = 0) { var k = KeptOf(id); return !(k.Made && k.D == d && string.Equals(k.S, s)); }
        BeatPic Keep(string id, BeatPic pic, string s = null, double d = 0) { var k = KeptOf(id); k.Pic = pic; k.S = s; k.D = d; k.Made = true; Set(P(id), pic); return pic; }
        BeatPic Got(string id) => _kept[id].Pic;
        void Stale(string id) { if (_kept.TryGetValue(id, out var k)) k.Made = false; }
        // the ids of the numbered pieces, made once
        static string[] Ids(string p, int n) { var a = new string[n]; for (int i = 0; i < n; i++) a[i] = p + i; return a; }
        static readonly string[] RingId = Ids("ring ", 6), FootId = Ids("foot ", 6), ProgId = Ids("progress ", 8), CardId = Ids("card ", 10), OrbId = Ids("orb ", 4),
            WordId = Ids("word ", 8), StarId = Ids("star ", 3), MeterId = Ids("meter ", 6), BeforeId = Ids("before ", 6);
        static readonly string[][] HowId = { Ids("how 0 ", 8), Ids("how 1 ", 8), Ids("how 2 ", 8), Ids("how 3 ", 8) };
        // a squishy's: its tile, its still, its badge, its still's picture
        readonly Dictionary<string, string[]> _keyIds = new Dictionary<string, string[]>();
        string[] KeyIds(string k) { if (!_keyIds.TryGetValue(k, out var a)) _keyIds[k] = a = new[] { "tile " + k, "still " + k, "badge " + k, StillOf?.Invoke(k) }; return a; }

        // ---- the layers' maps ----
        Affine Stage => Affine.Translate(_ox, _oy) * Affine.ScaleBy(_k, _k);
        Affine Cam(double aside) => Stage * Affine.Translate(BeatStage.ZoomX + BeatStage.Aside * aside, BeatStage.ZoomY) * Affine.ScaleBy(BeatStage.Zoom, BeatStage.Zoom) * Affine.Translate(-BeatStage.ZoomX, -BeatStage.ZoomY);
        double Kc => _k * BeatStage.Zoom;
        /// <summary>Cuts a piece to a rounded box in `layer`'s px (screen dp: its own array, filled again each frame).</summary>
        readonly Dictionary<ScreenPiece, float[]> _clipOf = new Dictionary<ScreenPiece, float[]>();
        void ClipTo(ScreenPiece p, Affine layer, double x, double y, double w, double h, double r)
        {
            if (!_clipOf.TryGetValue(p, out var c)) _clipOf[p] = c = new float[5];
            var a = layer.Apply(new Vec2(x, y)); var b = layer.Apply(new Vec2(x + w, y + h)); double s = layer.Scale;
            c[0] = (float)Math.Min(a.X, b.X); c[1] = (float)Math.Min(a.Y, b.Y); c[2] = (float)Math.Abs(b.X - a.X); c[3] = (float)Math.Abs(b.Y - a.Y); c[4] = (float)(r * s);
            p.Clip = c;
        }
        void ClipTo(ScreenPiece p, float[] box)
        {
            if (!_clipOf.TryGetValue(p, out var c)) _clipOf[p] = c = new float[5];
            Array.Copy(box, c, 5); p.Clip = c;
        }
        readonly float[] _box = new float[5];
        float[] Box(Affine layer, double x, double y, double w, double h, double r)
        {
            var a = layer.Apply(new Vec2(x, y)); var b = layer.Apply(new Vec2(x + w, y + h)); double s = layer.Scale;
            _box[0] = (float)Math.Min(a.X, b.X); _box[1] = (float)Math.Min(a.Y, b.Y); _box[2] = (float)Math.Abs(b.X - a.X); _box[3] = (float)Math.Abs(b.Y - a.Y); _box[4] = (float)(r * s);
            return _box;
        }

        bool _tilesDirty = true, _slotsDirty = true, _keysDirty = true, _listDirty = true, _npDirty = true, _resultDirty = true, _soundDirty = true;
        int _framesShown, _shadowSeq = -1;
        bool _coverGone; double _coverFade = -1;
        double _btnTop = 401.5, _noteTop = 473.5, _gridTop = 137, _gridH = 210;
        double _rulesT0;

        public List<ScreenPiece> Pieces()
        {
            if (!_opened) Open();
            Step();
            _list.Clear(); Sprites.Clear();
            double now = _now();
            // the first frame: the cover alone (its picture made before anything under it)
            if (_framesShown++ == 0) { CoverPieces(1); return _list; }
            double aside = CamAt(now), away = BoothAt(now);
            var cam = Cam(aside);
            Room(cam); Floor(cam); Lights(cam);
            Booth(Stage * Affine.Translate(0, BeatStage.BoothAway * away));
            Orbs();
            Cards(now);
            Letterbox();
            // the cover: up until the moving pictures' atlas is drawn and the room is in, then it fades
            if (!_coverGone)
            {
                if (_coverFade < 0 && _framesShown > 3 && (ArtReady == null || ArtReady())) _coverFade = now;
                double o = _coverFade < 0 ? 1 : 1 - (now - _coverFade) / 300;
                if (o <= 0) _coverGone = true; else CoverPieces(o);
            }
            return _list;
        }

        void CoverPieces(double o)
        {
            var c = P("cover");
            if (c.Svg == null) { c.Svg = BeatCards.Bar(8, 8).Replace("#0b0618", "#140b28"); c.W = 8; c.H = 8; c.Margin = 0; }
            c.Transform = Affine.ScaleBy(Wdp / 8.0, Hdp / 8.0); c.Opacity = (float)o; c.Clip = null; _list.Add(c);
            var t = Need("cover title") ? Keep("cover title", BeatCards.Title(_k)) : Got("cover title");
            Add(P("cover title"), t, Stage * Affine.Translate(585 - 300, 270 - 100), o);
        }

        // ================================================================================================================
        // the room: the baked picture (dark before PLAY), its lit twin faded in with the hype
        // ================================================================================================================
        bool Lit => _started || _energyShown > 0.3;
        public const string RoomPic = "Club/Beat/room", RoomLitPic = "Club/Beat/room-lit";
        void Room(Affine cam)
        {
            var room = P("room"); room.Picture = RoomPic; room.Svg = null; room.W = (float)BeatStage.W; room.H = (float)BeatStage.H; room.Margin = 0;
            room.Transform = cam; room.Opacity = 1; room.Clip = null;
            if (PictureReady == null || PictureReady(RoomPic)) _list.Add(room);
            bool lights = Lit;
            if (lights && (PictureReady == null || PictureReady(RoomLitPic)))
            {
                // (the dark is multiplied: linear in its strength, so the two pictures' mix is the sketch's dark at any hype)
                double dim = 0.8 - 0.2 * _lvl - (_band == "wild" ? 0.03 * _pulse : 0), lit = Clamp((0.8 - dim) / 0.2, 0, 1);
                var rl = P("room lit"); rl.Picture = RoomLitPic; rl.Svg = null; rl.W = (float)BeatStage.W; rl.H = (float)BeatStage.H; rl.Margin = 0;
                rl.Transform = cam; rl.Opacity = (float)lit; rl.Clip = null;
                if (lit > 0.003) _list.Add(rl);
            }
            // the floor's glowing back edge (screen)
            _lEdge.After = _list.Count - 1;
            if (lights) BeatSprites.Art(_lEdge, _cEdge, cam, Rgb.Of(_cols[(int)Math.Floor(_beat / 4) % 3]), 0.1 + 0.35 * _lvl + 0.12 * _pulse * _lvl, add: true);
            // the dance floor: its tiles light up in the club's colours, a wave a beat (dim before PLAY: baked)
            if (!lights) return;
            var bp = Need("dance base") ? Keep("dance base", BeatArt.DanceBase(Kc)) : Got("dance base");
            Add(P("dance base"), bp, cam);
            _lTiles.After = _list.Count - 1;
            int b = (int)Math.Floor(_beat);
            for (int r = 0; r < BeatStage.DfTileRows; r++)
                for (int c = 0; c < BeatStage.DfCols; c++)
                {
                    var col = _cols[(c + r + b) % 3];
                    double a = (((c * 2 + r * 3 + b) % 5 == 0) ? 1 : ((c + r + b) % 2 != 0) ? 0.5 : 0.28) * (0.3 + 0.7 * _lvl) + 0.22 * _pulse * _lvl;
                    double op = Clamp(0.2 + 0.8 * a, 0.2, 1);
                    BeatSprites.Art(_lTiles, _cTile0 + r * BeatStage.DfCols + c, cam, Rgb.Of(col), op);
                }
            BeatSprites.Art(_lTiles, _cTrim, cam, Rgb.Of(_cols[b % 3]), 0.5 + 0.4 * _lvl);
            // the disco ball turns: its mirror tiles slide under it, it glints
            var row = Need("ball row") ? Keep("ball row", BeatArt.BallRowPic(Kc)) : Got("ball row");
            var rp = P("ball row"); double dx = (_T * 14) % BeatStage.BallT, r0 = BeatStage.BallR;
            Add(rp, row, cam, Affine.Translate(dx, 0));
            ClipTo(rp, cam, BeatStage.BallX - r0, BeatStage.BallY - r0, 2 * r0, 2 * r0, r0);
            var sh = Need("ball shade") ? Keep("ball shade", BeatArt.BallShadePic(Kc)) : Got("ball shade");
            Add(P("ball shade"), sh, cam);
            _lGlints.After = _list.Count - 1;
            for (int i = 0; i < BeatArt.Glints.Length; i++)
            {
                double o = Math.Max(0, Math.Sin(_T * 3.1 + i * 1.7) * (0.5 + 0.5 * _lvl) + 0.35 * _pulse);
                var (u, v) = BeatArt.Glints[i];
                BeatSprites.Art(_lGlints, _cGlint, cam * Affine.Translate(BeatStage.BallX + u * r0, BeatStage.BallY + v * r0), Rgb.White, o);
            }
        }

        // ================================================================================================================
        // the floor's people: the crowd (their shadows, their photos)
        // ================================================================================================================
        void Floor(Affine cam)
        {
            if (_shadowSeq != _floorSeq) { _shadowSeq = _floorSeq; var sp = BeatArt.CrowdShadows(_crowdSpots, Kc); if (sp.Svg != null) Keep("crowd shadows", sp); else Stale("crowd shadows"); }
            if (_crowd.Count > 0 && _kept.TryGetValue("crowd shadows", out var cs) && cs.Made) Add(P("crowd shadows"), cs.Pic, cam);
            _lCrowd.After = _list.Count - 1;
            int nq = (int)Math.Floor(_beat * 4), n = BeatStudio.CheerA.Length;
            foreach (var c in _crowdByY)
            {
                int cell = _started ? 1 + ((nq + c.Off) % n + n) % n : 0;
                PhotoQuad(_lCrowd, c, cell, cam, BeatStage.RowLight[Math.Min(2, c.Row)]);
            }
        }
        void PhotoQuad(BeatLayer l, Member m, int cell, Affine cam, double bright)
        {
            if (Photos == null || m.Sheet < 0) return;
            if (!Photos.Has(m.Sheet, cell)) { cell = 0; if (!Photos.Has(m.Sheet, 0)) return; }
            double k = m.S / 100, foot = Photos.Foot(m.Sheet);
            BeatSprites.Photo(l, m.Sheet, cell, cam * Affine.Translate(m.X - 65 * k, m.Y - foot * BeatStage.Cell * k) * Affine.ScaleBy(k, k), bright);
        }

        // ================================================================================================================
        // the lights' wash, the speaker stacks, the squad, the lasers, the confetti, words and banners
        // ================================================================================================================
        static readonly Affine Mirror = Affine.Translate(150, 0) * Affine.ScaleBy(-1, 1);
        static readonly Affine[] ConeL = { BeatArt.ConeAt("L", 0), BeatArt.ConeAt("L", 1) }, ConeR = { BeatArt.ConeAt("R", 0), BeatArt.ConeAt("R", 1) };
        static readonly Rgb Pink = Rgb.Of("#ff3fb0");
        void Lights(Affine cam)
        {
            bool lights = Lit;
            // the pools and beams (screen: added over the walls, the floor and the crowd)
            _lWash.After = _list.Count - 1;
            if (lights)
            {
                int b8 = (int)Math.Floor(_beat / 8), b2 = (int)Math.Floor(_beat / 2);
                for (int i = 0; i < 5; i++)
                {
                    var col = Rgb.Of(_cols[(i + b8) % 3]);
                    double x = 585 + Math.Sin(_T * 0.5 + i * 1.9 + b2 * 0.7) * 420, y = Math.Min(410, BeatStage.FloorY(x) + 110 + Math.Cos(_T * 0.7 + i) * 50);
                    BeatSprites.Art(_lWash, _cPool, cam * Affine.Translate(x, y), col, 0.04 + 0.2 * _lvl * (0.5 + 0.5 * _pulse), add: true);
                }
                int nb = _band == "low" ? 1 : _band == "groove" ? 3 : 5;
                for (int i = 0; i < 5; i++)
                {
                    if (Array.IndexOf(BeatStage.BeamOrder, i) >= nb) continue;
                    double a = Math.Sin(_T * (0.5 + _lvl * 1.2) + i * 1.7) * (18 + 14 * _lvl), o = 0.08 + 0.2 * _lvl;
                    var m = cam * Affine.Translate(BeatStage.BeamX[i], -12) * Affine.Rotate(a);
                    var col = Rgb.Of(_cols[(i + b8) % 3]);
                    BeatSprites.Art(_lWash, _cBeam, m, col, o, add: true);
                    BeatSprites.Art(_lWash, _cSpot, m, col, o, add: true);
                }
            }
            // the speaker stacks (behind the squad, in front of the crowd): black cabinets; in the song the stage lights wash
            // them, their rims glow in the club's colours and the stack and its cones thump on the beat
            _lSpk.After = _list.Count - 1;
            for (int s = 0; s < 2; s++)
            {
                var (left, top, kk) = BeatStage.Speaker(s);
                double sc = lights ? 1 + 0.035 * _pulse * (0.5 + _lvl) : 1, ox = left + 75 * kk, oy = top + 230.4 * kk;
                var stack = cam * Affine.Translate(ox, oy) * Affine.ScaleBy(sc, sc) * Affine.Translate(-ox, -oy) * Affine.Translate(left, top + 16 * kk) * Affine.ScaleBy(kk, kk);
                double bright = lights ? 0.86 + 0.32 * _lvl : 0.8;
                var c = lights ? Rgb.Of(_cols[(s + 1) % 3]) : Pink;
                var drawn = s == 1 ? stack * Mirror : stack;
                if (lights) BeatSprites.Art(_lSpk, _cSpk[3], drawn, c, 0.1 + 0.4 * _lvl);
                BeatSprites.Art(_lSpk, _cSpk[0], drawn, bright, bright, bright, 1);
                if (lights)
                {
                    BeatSprites.Art(_lSpk, _cSpk[1], drawn, c.Times(bright), 0.35 + 0.55 * _lvl + 0.1 * _pulse);
                    double cs = 1 + 0.14 * _pulse * (0.6 + 0.4 * _lvl);
                    for (int w = 0; w < 2; w++) BeatSprites.Art(_lSpk, _cCone[w], stack * (s == 1 ? ConeR[w] : ConeL[w]) * Affine.ScaleBy(cs, cs), bright, bright, bright, 1);
                    BeatSprites.Art(_lSpk, _cSpk[2], drawn, c.Times(bright), 0.04 + 0.16 * _lvl + 0.05 * _pulse, add: true);
                }
            }
            // the squad's rings and footprints, then the squad
            foreach (var d in _dancers)
            {
                int i = d.Slot;
                string rid = RingId[i];
                var ring = Need(rid, null, d.S) ? Keep(rid, BeatArt.Ring(i, d.S, Kc), null, d.S) : Got(rid);
                double rs = _started ? 1 + 0.12 * _pulse * _lvl : 1;
                Add(P(rid), ring, cam, Affine.Translate(d.X, d.Y + 2) * Affine.ScaleBy(rs, rs), _started ? 0.38 + 0.32 * _lvl : 0.5);
                if (_started && _footsOn)
                {
                    string fid = FootId[i];
                    var fp = Need(fid, null, d.S) ? Keep(fid, BeatArt.Foot(i, d.S, Kc), null, d.S) : Got(fid);
                    Add(P(fid), fp, cam, Affine.Translate(d.X + _footSide * d.S * 0.16, d.Y + 3), 0.5);
                }
            }
            _lDancers.After = _list.Count - 1;
            int nd = (int)Math.Floor(Math.Max(0, _gt) * BeatStudio.DanceFps);
            foreach (var d in _dancersByY) PhotoQuad(_lDancers, d, _started ? 1 + nd % BeatStudio.DanceN : 0, cam, 1);
            // lasers and the strobe (screen)
            _lLasers.After = _list.Count - 1;
            if (lights)
            {
                int nl = _band == "wild" ? 6 : _band == "hype" ? 3 : 0;
                for (int i = 0; i < 12; i++)
                {
                    int side = i % 2, k = i / 2; if (k >= nl) continue;
                    double x = side == 1 ? 1150 : 20, bs = side == 1 ? 145 : 35;
                    double a = bs + (side == 1 ? -1 : 1) * (k * 9 + Math.Sin(_T * (1.1 + k * 0.3) + k) * 16 * (_band == "wild" ? 1.4 : 1));
                    BeatSprites.Art(_lLasers, _cLaser, cam * Affine.Translate(x, 18) * Affine.Rotate(a) * Affine.ScaleBy(5, 1), Rgb.Of(_cols[(k + side) % 3]), (_band == "wild" ? 0.36 : 0.28) + 0.2 * _pulse, add: true);
                }
                double so = _strobeT * 0.16 + (_band == "wild" ? _pulse * 0.02 : 0);
                BeatSprites.Art(_lLasers, _cWhite, cam * Affine.ScaleBy(BeatStage.W / 8, BeatStage.H / 8), Rgb.White, so);
            }
            // confetti, words, the banner
            _lFx.After = _list.Count - 1;
            foreach (var p in _parts)
            {
                double a = 1 - p.T / p.Life, r = p.R;
                var m = cam * Affine.Translate(p.X, p.Y) * Affine.Rotate(Math.Round(p.Rot)) * Affine.Translate(-r / 2, -r / 4) * Affine.ScaleBy(r / 8, r / 16);
                BeatSprites.Art(_lFx, _cWhite, m, Rgb.Of(_confCols[p.Col]), Math.Min(1, a * 3));
            }
            for (int wi = 0; wi < _words.Count && wi < WordId.Length; wi++)
            {
                var w = _words[wi]; string id = WordId[wi];
                var wp = Need(id, w.Text, w.Size) ? Keep(id, BeatArt.Word(w.Text, w.Col, w.Size, Kc), w.Text, w.Size) : Got(id);
                double u = w.T / 0.75, sc = w.T < 0.1 ? 0.6 + 4 * w.T : 1;
                Add(P(id), wp, cam, Affine.Translate(w.X, w.Y - 30 * u) * Affine.ScaleBy(sc, sc), 1 - u * u);
            }
            if (_ban)
            {
                double key = _banSub == null ? 0 : 1;
                var bp = Need("banner", _banText, key) ? Keep("banner", BeatArt.Banner(_banText, _banSub, Kc), _banText, key) : Got("banner");
                double u = _banT / _banDur, sc = _banT < 0.15 ? 0.7 + 2 * _banT : 1, op = u > 0.8 ? (1 - u) * 5 : 1;
                Add(P("banner"), bp, cam, Affine.Translate(585, 92) * Affine.ScaleBy(sc, sc), op);
            }
        }

        // ================================================================================================================
        // the DJ booth (slid down under a card)
        // ================================================================================================================
        void Booth(Affine bo)
        {
            bool play = Now == Page.Play, build = Now == Page.Build;
            Add(P("booth"), Need("booth") ? Keep("booth", BeatArt.Booth(_k)) : Got("booth"), bo);
            // the slots and their links
            if (_slotsDirty) { _slotsDirty = false; Stale("slots"); }
            var plan = _plan ?? BeatRules.Plan(_slots);
            int hi = build && _dragT >= 0 ? _hi : -1;
            Add(P("slots"), Need("slots", null, hi) ? Keep("slots", BeatArt.Slots(_slots, plan, hi, play, _k), null, hi) : Got("slots"), bo);
            if (play && _started)
            {
                var pr = Need("progress") ? Keep("progress", BeatArt.Progress(_k)) : Got("progress");
                var cl = BeatRules.ClipAt(_plan, Math.Min(_gt, _plan.Length - 1e-3));
                foreach (var c in _plan.Clips)
                {
                    double f = c == cl ? Clamp((_gt - c.Start) / c.Dur, 0, 1) : c.Start < cl.Start ? 1 : 0;
                    if (f <= 0) continue;
                    var p = P(ProgId[c.Slot]); if (!ReferenceEquals(p.Svg, pr.Svg)) Set(p, pr);
                    double x = BeatStage.SlotX(c.Slot) + 6, y = BeatStage.SlotY(c.Slot) + BeatStage.SlH - 9;
                    Add(p, pr, bo, Affine.Translate(x, y), c == cl ? 1 : 0.4);
                    ClipTo(p, bo, x, y - 1, (BeatStage.SlW - 12) * f, 6, 2);
                }
            }
            // the right wing: the bar, PLAY, STOP
            if (_keysDirty) { _keysDirty = false; Stale("key label"); Stale("key play"); Stale("key stop"); }
            bool canPlay = build && plan.Clips.Count > 0;
            Add(P("key label"), Need("key label") ? Keep("key label", BeatArt.KeyLabel(play, _k)) : Got("key label"), bo);
            if (_barF > 0.004)
            {
                var bf = Need("bar fill", _barCol) ? Keep("bar fill", BeatArt.BarFill(_barCol, _k), _barCol) : Got("bar fill");
                var p = P("bar fill"); Add(p, bf, bo);
                ClipTo(p, bo, 1018, 427, 104 * _barF, 11, 5.5);
            }
            if (_barTxt.Length > 0) Add(P("bar text"), Need("bar text", _barTxt) ? Keep("bar text", BeatArt.BarText(_barTxt, _k), _barTxt) : Got("bar text"), bo);
            AddPressed(P("key play"), Need("key play") ? Keep("key play", BeatArt.KeyPlay(play, canPlay, _k)) : Got("key play"), bo, "play", BeatStage.PlayBox);
            AddPressed(P("key stop"), Need("key stop") ? Keep("key stop", BeatArt.KeyStop(play, _k)) : Got("key stop"), bo, "stop", BeatStage.StopBox);
            // the left wing: the song list (or, in the song, the clip playing)
            if (play)
            {
                var cl = _plan != null && _plan.Clips.Count > 0 && _started ? BeatRules.ClipAt(_plan, Math.Min(_gt, _plan.Length - 1e-3)) : null;
                string key = cl?.T.Id;
                var np = Need("now playing", key) ? Keep("now playing", BeatArt.NowPlaying(cl?.T, _k), key) : Got("now playing");
                Add(P("now playing"), np, bo, Affine.Translate(BeatStage.LstX + 4, BeatStage.LstY + 4));
            }
            else
            {
                var lclip = Box(bo, BeatStage.LstX, BeatStage.LstY, BeatStage.LstW, BeatStage.LstH, 12);
                if (_listDirty) { _listDirty = false; foreach (var id in CardId) Stale(id); }
                for (int t = 0; t < BeatRules.Tracks.Length && t < CardId.Length; t++)
                {
                    double x = BeatStage.LstX + 4 + t * BeatStage.CardP - _wg.X;
                    if (x > BeatStage.LstX + BeatStage.LstW || x + 100 < BeatStage.LstX) continue;
                    string id = CardId[t]; double on = _previewing == t ? 1 : 0;
                    var cp = Need(id, null, on) ? Keep(id, BeatArt.SongCard(t, on > 0, _k), null, on) : Got(id);
                    var p = P(id); Add(p, cp, bo, Affine.Translate(x, BeatStage.LstY + 4)); ClipTo(p, lclip);
                }
                double max = WgMax;
                if (max > 0)
                {
                    if (_wg.X > 3) Add(P("fade l"), Need("fade l") ? Keep("fade l", BeatArt.Fade(false, _k)) : Got("fade l"), bo, Affine.Translate(BeatStage.LstX, BeatStage.LstY));
                    if (_wg.X < max - 3) Add(P("fade r"), Need("fade r") ? Keep("fade r", BeatArt.Fade(true, _k)) : Got("fade r"), bo, Affine.Translate(BeatStage.LstX + BeatStage.LstW - 30, BeatStage.LstY));
                    double tw = (BeatStage.LstW - 12) * BeatStage.LstW / (BeatStage.LstW + max);
                    var sb = Need("scroll bar", null, tw) ? Keep("scroll bar", BeatArt.ScrollBar(tw, _k), null, tw) : Got("scroll bar");
                    Add(P("scroll bar"), sb, bo, Affine.Translate(12 + Clamp(_wg.X / max, 0, 1) * (BeatStage.LstW - 12 - tw), 518));
                }
            }
            // the song being dragged
            if (_dragT >= 0 && _gMoved)
            {
                double key = _dragT * 2 + (_dragDel ? 1 : 0);
                var g = Need("ghost", null, key) ? Keep("ghost", BeatArt.Ghost(_dragT, _dragDel, _k), null, key) : Got("ghost");
                Add(P("ghost"), g, Stage, Affine.Translate(_dragX - 34, _dragY - 62), _dragDel ? 0.5 : 0.92);
            }
        }
        void AddPressed(ScreenPiece p, BeatPic pic, Affine layer, string id, double[] box)
        {
            if (_press == id) { double cx = box[0] + box[2] / 2, cy = box[1] + box[3] / 2; Add(p, pic, layer, Affine.Translate(cx, cy) * Affine.ScaleBy(_pressK, _pressK) * Affine.Translate(-cx, -cy)); }
            else Add(p, pic, layer);
        }

        // ---- the orbs: back, sound; in the build, clear and how to play; the hint ----
        static readonly double[] OrbX = { 16, 84, 146, 204 };
        static readonly string[] OrbPress = { "orb back", "orb sound", "orb clear", "orb help" };
        void Orbs()
        {
            var st = Stage;
            bool muted = Music != null && Music.Muted;
            for (int i = 0; i < 4; i++)
            {
                if (i >= 2 && Now != Page.Build) continue;
                string id = OrbId[i]; double key = i == 1 && muted ? 1 : 0;
                var pic = Need(id, null, key) ? Keep(id, BeatArt.Orb(i == 0 ? BeatArt.OrbBack : i == 1 ? BeatArt.OrbSound(muted) : i == 2 ? BeatArt.OrbClear : "", _k, i == 3), null, key) : Got(id);
                double s = i == 0 ? 1 : 0.8, pk = _press == OrbPress[i] ? _pressK : 1;
                Add(P(id), pic, st, Affine.Translate(OrbX[i] + 31 * s, 14 + 33 * s) * Affine.ScaleBy(s * pk, s * pk) * Affine.Translate(-31, -33));
            }
            if (Now == Page.Build && _hint.Length > 0) Add(P("hint"), Need("hint", _hint) ? Keep("hint", BeatArt.Hint(_hint, _k), _hint) : Got("hint"), st);
        }

        // ================================================================================================================
        // the cards
        // ================================================================================================================
        void Cards(double now)
        {
            if (!_card) return;
            var st = Stage;
            double wide = _wide ? 1 : 0;
            // (the veil drawn small and stretched: a gradient across, no detail to lose)
            Add(P("veil"), Need("veil", null, wide) ? Keep("veil", BeatCards.Veil(_wide, _k / 10), null, wide) : Got("veil"), st);
            // (the title a little smaller, right of the back and sound orbs: the sketch has no orbs, where it stands they'd be under it)
            if (Now == Page.Pick) { Add(P("title"), Need("title") ? Keep("title", BeatCards.Title(_k)) : Got("title"), st * Affine.Translate(106, -9) * Affine.ScaleBy(0.85, 0.85)); PickPieces(st); }
            else if (Now == Page.Rules) RulesPieces(st, now);
            else if (Now == Page.Result) ResultPieces(st, now);
        }

        void PickPieces(Affine st)
        {
            Add(P("card"), Need("card") ? Keep("card", BeatCards.Card(BeatCards.PickX, BeatCards.PickW, _k)) : Got("card"), st);
            var g = BeatCards.GridOf(_owned.Count);
            int rows = (_owned.Count + g.Cols - 1) / g.Cols;
            double natural = rows * g.H + Math.Max(0, rows - 1) * (g.PitchY - g.H) + (g.Many ? 4 : 0);
            // the grid scrolls past 12 (CSS .squad.scroll: at most 250 high)
            bool scroll = _owned.Count > 12;
            _gridTop = 137; _gridH = scroll ? Math.Min(250, natural) : natural;
            _scrollMax = Math.Max(0, natural - _gridH);
            _scrollY = Clamp(_scrollY, 0, _scrollMax);
            _btnTop = 401.5; _noteTop = 473.5;
            Add(P("pick head"), Need("pick head") ? Keep("pick head", BeatCards.PickHead(_noteTop, _k)) : Got("pick head"), st);
            var clip = Box(st, BeatCards.InX - 4, _gridTop, BeatCards.InW + 8, _gridH, 0);
            if (_tilesDirty) { _tilesDirty = false; foreach (var k in _owned) Stale(KeyIds(k)[0]); }
            var (px, py, ps) = BeatCards.PortraitBox(g);
            for (int i = 0; i < _owned.Count; i++)
            {
                double tx = g.X0 + (i % g.Cols) * g.Pitch, ty = g.Y0 + (i / g.Cols) * g.PitchY - _scrollY;
                if (ty + g.H < _gridTop - 4 || ty > _gridTop + _gridH + 4) continue;
                string k = _owned[i]; var ids = KeyIds(k);
                int pick = _picks.IndexOf(k); if (pick >= 6) pick = -1;
                double fun = FunOf(k), key = pick * 1000 + Math.Round(fun);
                var tp = Need(ids[0], null, key) ? Keep(ids[0], BeatCards.Tile(g, NameOf?.Invoke(k) ?? k, fun, pick, _k), null, key) : Got(ids[0]);
                var p = P(ids[0]); Add(p, tp, st, Affine.Translate(tx, ty)); if (scroll) ClipTo(p, clip);
                // the portrait: the squishy's still, fitted in the rig's box of the tile
                var (sw, sh) = StillSize != null ? StillSize(k) : (300, 330);
                double f = Math.Min(ps / sw, ps / sh), w = sw * f, h = sh * f;
                var still = P(ids[1]); still.Picture = ids[3]; still.Svg = null; still.W = (float)(w * _k); still.H = (float)(h * _k); still.Margin = 0; still.Clip = null;
                if (still.Picture != null)
                {
                    still.Transform = st * Affine.Translate(tx + px + (ps - w) / 2, ty + py + ps - h) * Affine.ScaleBy(1 / _k, 1 / _k);
                    still.Opacity = 1; if (scroll) ClipTo(still, clip); _list.Add(still);
                }
                // its badge over it
                if (pick >= 0)
                {
                    var bp = Need(ids[2], null, pick) ? Keep(ids[2], BeatCards.Badge(g, pick, _k), null, pick) : Got(ids[2]);
                    var b = P(ids[2]); Add(b, bp, st, Affine.Translate(tx, ty)); if (scroll) ClipTo(b, clip);
                }
            }
            bool off = _picks.Count == 0; double ok = off ? 1 : 0;
            var bt = Need("go", null, ok) ? Keep("go", BeatCards.Button(off ? "PICK SOMEONE" : "LET’S DANCE", BeatCards.InW, false, off, _k), null, ok) : Got("go");
            AddButton(P("go"), bt, st, "go", BeatCards.InX, _btnTop, BeatCards.InW);
        }
        void AddButton(ScreenPiece p, BeatPic pic, Affine st, string id, double x, double y, double w)
        {
            double s = _press == id ? _pressK : 1, cx = x + w / 2, cy = y + 31;
            Add(p, pic, st, Affine.Translate(cx, cy) * Affine.ScaleBy(s, s) * Affine.Translate(-cx, -cy) * Affine.Translate(x, y));
        }

        void RulesPieces(Affine st, double now)
        {
            Add(P("card wide"), Need("card wide") ? Keep("card wide", BeatCards.Card(BeatCards.RulesX, BeatCards.RulesW, _k)) : Got("card wide"), st);
            Add(P("rules head"), Need("rules head") ? Keep("rules head", BeatCards.RulesHead(_k)) : Got("rules head"), st);
            double t = (now - _rulesT0) / 1000;
            for (int i = 0; i < 4; i++)
            {
                var movers = HowCache(i);
                double x0 = BeatCards.HowX(i);
                var base0 = st * Affine.Translate(x0, BeatCards.HowY) * Affine.ScaleBy(BeatCards.HowK, BeatCards.HowK);
                var frame = Box(st, x0 + 3, BeatCards.HowY + 3, BeatCards.HowW - 6, BeatCards.HowH - 6, 13);
                for (int j = 0; j < movers.Count && j < 8; j++)
                {
                    var m = movers[j]; string id = HowId[i][j];
                    var pic = Need(id) ? Keep(id, BeatCards.HowPart(m, _k * BeatCards.HowK)) : Got(id);
                    Affine local;
                    if (m.Kind == 'f')
                    {
                        double u = (t % 2.4) / 2.4, f = u < 0.12 ? 0 : u < 0.45 ? BeatEase.InOut((u - 0.12) / 0.33) : u < 0.6 ? 1 : 1 - BeatEase.InOut((u - 0.6) / 0.4);
                        local = Affine.Translate(m.Dx * f, m.Dy * f);
                    }
                    else if (m.Kind == 'p')
                    {
                        double u = (t % 1.2) / 1.2, s = 1 + 0.12 * (u < 0.5 ? BeatEase.InOut(u / 0.5) : 1 - BeatEase.InOut((u - 0.5) / 0.5));
                        local = Affine.Translate(m.Cx, m.Cy) * Affine.ScaleBy(s, s) * Affine.Translate(-m.Cx, -m.Cy);
                    }
                    else
                    {
                        double u = ((t - m.Delay) % 1.2 + 1.2) % 1.2 / 0.6, f = u < 1 ? BeatEase.InOut(u) : 1 - BeatEase.InOut(u - 1);
                        local = Affine.Translate(0, -5 * f);
                    }
                    var p = P(id); Add(p, pic, base0, local); ClipTo(p, frame);
                }
            }
            AddButton(P("got it"), Need("got it") ? Keep("got it", BeatCards.Button("GOT IT", 796, false, false, _k)) : Got("got it"), st, "got it", 187, 429, 796);
        }
        readonly List<BeatCards.Mover>[] _how = new List<BeatCards.Mover>[4];
        List<BeatCards.Mover> HowCache(int i) => _how[i] ??= BeatCards.How(i).movers;

        void ResultPieces(Affine st, double now)
        {
            if (_res == null) return;
            Add(P("card"), Need("card") ? Keep("card", BeatCards.Card(BeatCards.PickX, BeatCards.PickW, _k)) : Got("card"), st);
            if (_resultDirty) { _resultDirty = false; Stale("result head"); }
            Add(P("result head"), Need("result head") ? Keep("result head", BeatCards.ResultHead(_res, _k)) : Got("result head"), st);
            double t = (now - _resT0) / 1000, sy = BeatCards.StarsY(_res.Rows.Count) + 23;
            for (int i = 0; i < 3; i++)
            {
                bool on = i < _res.Stars; double cx = 781 + 23 + i * 56, key = on ? 1 : 0;
                var sp = Need(StarId[i], null, key) ? Keep(StarId[i], BeatCards.Star(on, _k), null, key) : Got(StarId[i]);
                double s = 1, rot = 0;
                if (on) { double u = Clamp((t - 0.2 - i * 0.25) / 0.5, 0, 1), e = BeatEase.Ease(u); s = e; rot = -40 * (1 - e); }
                if (s > 0.01) Add(P(StarId[i]), sp, st, Affine.Translate(cx, sy) * Affine.Rotate(rot) * Affine.ScaleBy(s, s));
            }
            double my = BeatCards.MetersY(_res.Rows.Count);
            for (int i = 0; i < _res.Rows.Count && i < MeterId.Length; i++)
            {
                var (_, a, b) = _res.Rows[i];
                double ua = Clamp(a, 0, 100), ub = Clamp(b, 0, 100), u = BeatEase.Out(Clamp((t - 0.3) / 1.1, 0, 1)), w = 324 * (ua + (ub - ua) * u) / 100;
                double y = my + i * 22 + 0.5;
                string mc = BeatCards.MeterCol(ub);
                var fp = Need(MeterId[i], mc) ? Keep(MeterId[i], BeatCards.MeterFill(ub, _k), mc) : Got(MeterId[i]);
                var p = P(MeterId[i]); Add(p, fp, st, Affine.Translate(715, y)); ClipTo(p, st, 715, y, w, 16, 8);
                double ra = Math.Round(ua);
                var bp = Need(BeforeId[i], null, ra) ? Keep(BeforeId[i], BeatCards.MeterBefore(ua, _k), null, ra) : Got(BeforeId[i]);
                Add(P(BeforeId[i]), bp, st, Affine.Translate(715, y));
            }
            AddButton(P("edit"), Need("edit") ? Keep("edit", BeatCards.Button("EDIT SONG", 242, true, false, _k)) : Got("edit"), st, "edit", 611, 429, 242);
            AddButton(P("again"), Need("again") ? Keep("again", BeatCards.Button("PLAY AGAIN", 242, false, false, _k)) : Got("again"), st, "again", 867, 429, 242);
        }

        // ---- the screen's edges past the stage ----
        void Letterbox()
        {
            if (_ox > 0.5)
            {
                var l = P("bar l"); if (l.Svg == null) { l.Svg = BeatCards.Bar(8, 8); l.W = 8; l.H = 8; l.Margin = 0; }
                l.Transform = Affine.ScaleBy(_ox / 8 + 0.01, Hdp / 8.0); l.Opacity = 1; l.Clip = null; _list.Add(l);
                var r = P("bar r"); if (r.Svg == null) { r.Svg = l.Svg; r.W = 8; r.H = 8; r.Margin = 0; }
                r.Transform = Affine.Translate(Wdp - _ox - 0.1, 0) * Affine.ScaleBy(_ox / 8 + 0.02, Hdp / 8.0); r.Opacity = 1; r.Clip = null; _list.Add(r);
            }
            if (_oy > 0.5)
            {
                var t = P("bar t"); if (t.Svg == null) { t.Svg = BeatCards.Bar(8, 8); t.W = 8; t.H = 8; t.Margin = 0; }
                t.Transform = Affine.ScaleBy(Wdp / 8.0, _oy / 8 + 0.01); t.Opacity = 1; t.Clip = null; _list.Add(t);
                var b = P("bar b"); if (b.Svg == null) { b.Svg = t.Svg; b.W = 8; b.H = 8; b.Margin = 0; }
                b.Transform = Affine.Translate(0, Hdp - _oy - 0.1) * Affine.ScaleBy(Wdp / 8.0, _oy / 8 + 0.02); b.Opacity = 1; b.Clip = null; _list.Add(b);
            }
        }
    }
}
