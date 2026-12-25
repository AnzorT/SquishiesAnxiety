// The squad drawn in the house (HOUSE_PORT_PLAN.md stage 3), as the page's `crs` markup: each creature's 120 x 120 box
// at translate(x - 60 + ox, y - 108 - lift + oy) rotate(rot) scale(sAt(y)) about (60, 108), scaled again by CRDEF, its
// two floor shadows and the selection ring, the rig (CreatureView: live with the walk's ext channels, else its
// recording; without either, its cut-out picture), the name tag when selected and the speech bubble; sorted with the
// room's pieces by z-index (HouseRoomView.OrderOf); and the particles (spawn's keyframes). Positions follow the camera.
using System;
using System.Collections.Generic;
using SquishSquad.Creatures;
using SquishSquad.Ui;
using SquishSquad.Vector;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SquishSquad.House.View
{
    public sealed class HouseSquadView
    {
        sealed class One
        {
            public HouseCreature C;
            public GameObject Root;
            /// <summary>The flat pieces' parent (his cut-out, shadows and ring, name tag, speech bubble, beach gear): under Root,
            /// holding still where Root's parent is. Their transforms are already the screen's; as Root's own children they
            /// were moved by Root's place and size a second time, off the screen, with a live rig (2026-11-23..12-08).</summary>
            public Transform Flat;
            public CreatureView Rig;
            public IHouseRig Live;
            public NativeRig Native;   // (its moves list: the rooms' moves, HouseRoomActs)
            public UiPiece Still, Floor, Tag, Say, Board, Rod, Ring;
            public string TagFor, SayFor;
            public float K0, StillW, StillH;
            // (2026-11-29) kept, not looked up or built again every frame: the rig's renderer, the tag's and bubble's
            // sizes by their text, the floor's picture by the selection, what was last sent to the rig
            public MeshRenderer RigMr;
            public string TagText, SayText; public float TagW, SayW;
            public int FloorSel = -1;
            public double SelAt = -1e9;   // (when he was picked: the ring's pop)
            public int FidgetsSent = -1;
            // (2026-12-22) a crowd's picture: its cut-out (its own texture, freed with it), when it last had its move ended
            // for it, and until when it stays up over a rig that's just been made
            public Texture2D Tex; public float StillX, StillY; public double StillAt = double.NegativeInfinity, CoverTo = double.NegativeInfinity;
            public Dictionary<string, double> ExtNow; public bool Free, InFidget;
            public readonly Dictionary<string, double> ExtSent = new Dictionary<string, double>(); public bool ExtAny;
        }

        const string RingSvg = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"76\" height=\"16\" viewBox=\"0 0 76 16\"><defs><radialGradient id=\"bw\"><stop offset=\"0\" stop-color=\"rgb(150,225,245)\" stop-opacity=\"0.6\"/><stop offset=\"1\" stop-color=\"rgb(150,225,245)\" stop-opacity=\"0.12\"/></radialGradient></defs><ellipse cx=\"38\" cy=\"8\" rx=\"36.75\" ry=\"6.75\" fill=\"url(#bw)\" stroke=\"rgba(255,255,255,0.9)\" stroke-width=\"2.5\"/></svg>";
        static UiPiece Gear(One o, UiPiece p, string what, bool on, int order, Affine box)
        {
            if (!on) { if (p != null) p.Visible = false; return p; }
            var svg = HouseBeachView.Data?.Str(what); if (svg == null) return p;
            if (p == null) { p = UiPiece.Create(o.Flat, what, order); p.SetSvg(svg.Replace("<svg ", "<svg xmlns=\"http://www.w3.org/2000/svg\" "), 120, 120, 30); }
            p.Visible = true; p.Order = order; p.Transform = box; return p;
        }
        readonly Transform _parent;
        readonly HouseCreatures _sim;
        readonly Dictionary<HouseCreature, One> _all = new Dictionary<HouseCreature, One>();
        readonly List<UiPiece> _fx = new List<UiPiece>();
        float _k;   // screen px per frame px
        /// <summary>The trip in (app/menu.js houseDrawn, fillEnd): the creatures' boxes fade with the furniture layer
        /// (.sq-items), and only the first Mounted creatures have their rig up (the page mounts one every 0.22 s).</summary>
        public float Fade = 1; public int Mounted = int.MaxValue;
        /// <summary>The house standing still under its Catalog or map (the page's sq-hfz: creatures included): each rig held
        /// (CreatureView disabled: IRigHold), its last frame left on screen. Before, they stepped and drew every frame under
        /// the book (the A15: ~7 ms of the rig's step, ~7 ms of shape work and ~2 ms of draws a frame).</summary>
        public void Freeze(bool on)
        {
            if (on == _frozen) return;
            _frozen = on;
            foreach (var o in _all.Values) if (o.Rig != null) o.Rig.enabled = !on;
        }
        bool _frozen;

        public HouseSquadView(Transform parent, HouseCreatures sim, float screenK)
        {
            _parent = parent; _sim = sim; _k = screenK;
            sim.Fidg = c => _all.TryGetValue(c, out var o) && o.InFidget;   // (as last asked: RigCalls)
            sim.PlayIdle = c => { if (_all.TryGetValue(c, out var o)) o.Rig?.Play("idle"); };
            sim.Play = (c, n) => { if (_all.TryGetValue(c, out var o)) o.Rig?.Play(n); };
            // (2026-12-12) the rooms' moves between walks (HouseRoomActs): the moves its rig has, the foods it likes
            sim.HasMove = (c, m) => _all.TryGetValue(c, out var o) && o.Native != null && MovesOf(c.Key, o.Native).Contains(m);
            sim.FoodLevel = SquishSquad.Games.Feed.FoodLists.Level;
        }

        // a creature's moves (NativeRig.MoveList's "M\t<move>\t<name>" lines), read from its rig the first time a room's
        // move is picked for it (one call into the rig a creature for the session), kept by its key
        static readonly Dictionary<string, HashSet<string>> _moves = new Dictionary<string, HashSet<string>>();
        static HashSet<string> MovesOf(string key, NativeRig rig)
        {
            if (_moves.TryGetValue(key, out var set)) return set;
            set = new HashSet<string>();
            foreach (var line in (rig.MoveList() ?? "").Split('\n'))
                if (line.StartsWith("M\t", StringComparison.Ordinal)) { int e = line.IndexOf('\t', 2); set.Add(e > 2 ? line.Substring(2, e - 2) : line.Substring(2)); }
            _moves[key] = set;   // (kept even empty: the rig couldn't say, so no room moves for it, not asked again)
            return set;
        }

        static readonly TextStyle TagStyle = new TextStyle { Font = "Fredoka_700Bold", Size = 16, Color = "#5b3418" };
        static readonly TextStyle SayStyle = new TextStyle { Font = "Fredoka_700Bold", Size = 17, Color = "#5b3418" };

        /// <summary>The room changed: the creatures in it (Vis) get their views, the others' go.</summary>
        public void Rebuild()
        {
            DropNext();
            foreach (var o in _all.Values) Kill(o);
            _all.Clear();
            _live.Clear(); _wantAt = 0;
            // (a crowd: the live ones now, the pictures a few a frame in Update, each a PNG to decode)
            _sim.LiveOnes(LiveMax, _live, _want);
            _live.AddRange(_want);
            foreach (var c in _live) _all[c] = Make(c, Rigs.For(c.Key));
        }

        // ---- a crowd (2026-12-22, HouseGather.cs: up to 30 in a room). A live rig costs the A15 ~3-5 ms of its step each, so
        // at most LiveMax are live; the others are their cut-outs (the Characters page's, the same rig drawn once), placed as
        // the rig is and hopping along as they walk: a texture and a quad each. Who's live is looked at 5 times a second, one
        // rig made at a time, on the rig's thread (Ask). ----
        public static int LiveMax => Math.Max(1, SquishSquad.App.PerfLab.HouseLive);
        const int StillsAFrame = 2;
        readonly List<HouseCreature> _live = new List<HouseCreature>(), _want = new List<HouseCreature>();
        double _wantAt;
        Predicate<HouseCreature> _goneFromRoom;

        void Crowd(double now)
        {
            int made = 0; bool crowd = _sim.Vis.Count > LiveMax;
            for (int i = 0; i < _sim.Vis.Count; i++)
            {
                var c = _sim.Vis[i];
                if (_all.ContainsKey(c)) continue;
                if (!crowd) { if (!_live.Contains(c)) _live.Add(c); Ask(c); }
                else if (made < StillsAFrame) { _all[c] = Make(c, null); made++; }
            }
            if (made > 0 || now < _wantAt) return;
            _wantAt = now + 200;
            _live.RemoveAll(_goneFromRoom ??= c => !_sim.Vis.Contains(c));
            if (_live.Count >= _sim.Vis.Count || _asked.Count > 0) return;
            _sim.LiveOnes(LiveMax, _live, _want);
            HouseCreature add = null, drop = null;
            foreach (var c in _want) if (!_live.Contains(c)) { add = c; break; }
            if (add == null) return;
            if (_live.Count >= LiveMax) foreach (var c in _live) if (!_want.Contains(c)) { drop = c; break; }
            if (drop != null) { _live.Remove(drop); if (_all.TryGetValue(drop, out var d)) ToStill(d); }
            _live.Add(add); Ask(add);
        }

        void ToStill(One o)
        {
            if (o.Rig != null) Object.Destroy(o.Rig.gameObject);
            o.Rig = null; o.Live = null; o.Native = null; o.RigMr = null; o.ExtNow = null; o.Free = o.InFidget = false;
            o.FidgetsSent = -1; o.ExtAny = false; o.ExtSent.Clear(); o.CoverTo = double.NegativeInfinity;
            // (the flat pieces are placed on the screen itself: no rig's place to undo)
            foreach (var t in new[] { o.Root.transform, o.Flat }) { t.localPosition = Vector3.zero; t.localRotation = Quaternion.identity; t.localScale = Vector3.one; }
            if (o.Still == null) MakeStill(o);
        }

        // its cut-out where the rig draws it: characters.json has each still's place in the rig's box (px at the page's
        // scale); none there: standing on the floor in the middle
        void MakeStill(One o)
        {
            var tex = UiPiece.LoadPicture("still:" + o.C.Key);
            bool own = tex != null;
            if (tex == null) tex = Resources.Load<Texture2D>("Stack/art/" + o.C.Key);
            if (tex == null) return;
            if (own) o.Tex = tex;
            o.Still = UiPiece.Create(o.Flat, "still", 0);
            var l = SquishSquad.Menu.LevelPassPage.Roster;
            var pic = own && l?.stills != null ? Array.Find(l.stills, q => q.key == o.C.Key)?.still : null;
            float px = pic != null && pic.box != null && l.reference != null ? pic.box[2] * l.reference.u : 0;
            if (px > 0)
            {
                float f = 120 / px;
                o.StillW = pic.size[0] * f; o.StillH = pic.size[1] * f; o.StillX = pic.at[0] * f; o.StillY = pic.at[1] * f;
            }
            else
            {
                float ar = (float)tex.width / tex.height;
                o.StillH = ar >= 1 ? 92 / ar : 92; o.StillW = o.StillH * ar; o.StillX = 60 - o.StillW / 2; o.StillY = 108 - o.StillH;
            }
            o.Still.SetPicture(tex, o.StillW, o.StillH);
        }

        // how a picture moves in his box, about his feet: hopping and rocking along as he walks (his own step: Ph, Wk),
        // bouncing at a dance, else breathing; turned the way he goes
        static Affine StillMove(HouseCreature c, double now)
        {
            double w = c.Wk, hop = Math.Abs(Math.Sin(c.Ph)) * 7 * w, rock = Math.Sin(c.Ph) * 4 * w;
            double t = now / 1000 + c.I * 0.37, br = 1 + 0.012 * Math.Sin(t * 2.4);
            if (c.Mode == "dance") { double b = Math.Abs(Math.Sin(t * 5.2)); hop += 11 * b; rock += 8 * Math.Sin(t * 5.2); br = 1 - 0.05 * (1 - b); }
            return Affine.Translate(60, 108 - hop) * Affine.Rotate(rock) * Affine.ScaleBy(Math.Sin(c.Spin * Math.PI / 180) < -0.3 ? -1 : 1, br) * Affine.Translate(-60, -108);
        }

        // ---- (2026-11-30) the squad made while the frames go on: a rig's mount is 20-60 ms of the A15, a room's 100-240 ms in
        // one frame. Each is mounted as a long call on the rig's thread (NativeRig.CreateLater), one after another, its view
        // and first picture made as it comes.
        Dictionary<HouseCreature, One> _next;   // (a room being entered: its squad, hidden, till Put)
        int _nextN, _seq;
        readonly HashSet<HouseCreature> _asked = new HashSet<HouseCreature>();
        /// <summary>Makes the views of the creatures in the room now (Vis), beside the ones on screen: Ready, then Put.</summary>
        public void Begin()
        {
            DropNext();
            // (a crowd: the ones to be live; the others' pictures come once it's put, Crowd)
            var live = new List<HouseCreature>(); _sim.LiveOnes(LiveMax, live, live);
            var next = _next = new Dictionary<HouseCreature, One>(); _nextN = live.Count;
            int seq = _seq;
            foreach (var c0 in live)
            {
                var c = c0;
                NativeRig.CreateLater(c.Key, rig =>
                {
                    if (seq != _seq || _gone) { rig?.Dispose(); return; }
                    var o = Make(c, rig ?? (IRigFrames)RecordedRig.Load(c.Key));
                    o.Rig?.RenderAt(0);
                    o.Root.SetActive(false);
                    (rig as IRigHold)?.Hold(true);
                    next[c] = o;
                });
            }
        }
        public bool Ready => _next != null && _next.Count >= _nextN;
        /// <summary>The views made since Begin take the place of those on screen.</summary>
        public void Put()
        {
            if (!Ready) { Rebuild(); return; }
            foreach (var o in _all.Values) Kill(o);
            _all.Clear();
            foreach (var kv in _next) { if (_frozen && kv.Value.Rig != null) kv.Value.Rig.enabled = false; kv.Value.Root.SetActive(true); _all[kv.Key] = kv.Value; }
            _live.Clear(); _live.AddRange(_next.Keys); _wantAt = 0;
            _next = null;
        }
        void DropNext() { _seq++; _asked.Clear(); if (_next != null) foreach (var o in _next.Values) Kill(o); _next = null; }
        // one who came into the room (or the trip in's: mounted one at a time): there when his rig is; or one of a crowd to be
        // live now: its picture stays up till the rig has drawn
        void Ask(HouseCreature c)
        {
            if (!_asked.Add(c)) return;
            int seq = _seq;
            NativeRig.CreateLater(c.Key, rig =>
            {
                if (seq != _seq || _gone) { rig?.Dispose(); return; }
                _asked.Remove(c);
                if (_all.TryGetValue(c, out var had))
                {
                    if (had.Rig != null || !_live.Contains(c)) { rig?.Dispose(); return; }   // (no longer the one to be live)
                    PutRig(had, rig ?? (IRigFrames)RecordedRig.Load(c.Key));
                    if (had.Rig == null) return;
                    had.Rig.RenderAt(0);
                    had.CoverTo = _now + 60;
                    _sim.OnRig(c, "idle", _now);   // (what it's doing played on its new rig: a seat, a nap)
                    return;
                }
                var o = Make(c, rig ?? (IRigFrames)RecordedRig.Load(c.Key));
                o.Rig?.RenderAt(0);
                if (o.Rig != null) o.RigMr.enabled = false;   // (placed at the next Update)
                _all[c] = o;
            });
        }
        bool _gone;

        One Make(HouseCreature c, IRigFrames rig)
        {
            var o = new One { C = c, Root = new GameObject("creature " + c.Key) };
            o.Root.transform.SetParent(_parent, false);
            o.Flat = new GameObject("flat").transform; o.Flat.SetParent(o.Root.transform, false);
            // texture resolution: his biggest size on screen (front of the floor, camK 1)
            o.K0 = (float)(_k * _sim.S.Geo.SAt(_sim.S.Geo.FY1) * HouseCreatures.CRDEF);
            PutRig(o, rig);
            if (o.Rig == null) MakeStill(o);   // (one of a crowd, or no rig here, the live one off, no recording: his cut-out)
            o.Floor = UiPiece.Create(o.Flat, "floor", 0);
            return o;
        }

        void PutRig(One o, IRigFrames rig)
        {
            if (rig == null) return;
            o.Rig = CreatureView.Create(o.Root.transform, rig, new Rect(-60 * o.K0, -108 * o.K0, 120 * o.K0, 120 * o.K0), 0);
            o.RigMr = o.Rig.GetComponent<MeshRenderer>();
            o.Live = rig as IHouseRig;
            o.Native = rig as NativeRig;
            if (_frozen) o.Rig.enabled = false;
        }

        static void Kill(One o)
        {
            if (o.Rig != null) Object.Destroy(o.Rig.gameObject);
            if (o.Root != null) Object.Destroy(o.Root);
            if (o.Tex != null) Object.Destroy(o.Tex);
        }

        // the page's two shadows under him and, selected, the ring round his feet (the 120 x 120 box's own px); made once
        // each. (2026-12-08, the user: "when you press a character i want below the character to be a ring where we know
        // that now we are with this character": the squad's care starts with the one picked. Bolder than the page's thin
        // gold line, which was hard to see on the light floors: a soft gold glow and fill, a brown rim, the gold, a light
        // line along its top.)
        static readonly string FloorOff = FloorSvg(false), FloorOn = FloorSvg(true);
        static string FloorSvg(bool sel)
        {
            var s = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"120\" height=\"120\" viewBox=\"0 0 120 120\" overflow=\"visible\"><defs>" +
                    "<radialGradient id=\"s1\"><stop offset=\"0\" stop-color=\"rgb(48,26,10)\" stop-opacity=\"0.3\"/><stop offset=\"1\" stop-color=\"rgb(48,26,10)\" stop-opacity=\"0\"/></radialGradient>" +
                    "<radialGradient id=\"s2\"><stop offset=\"0\" stop-color=\"rgb(36,18,6)\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"rgb(36,18,6)\" stop-opacity=\"0\"/></radialGradient>" +
                    (sel ? "<filter id=\"g\" x=\"-25%\" y=\"-80%\" width=\"150%\" height=\"260%\"><feGaussianBlur stdDeviation=\"3.5\"/></filter>" : "") + "</defs>";
            if (sel) s += "<ellipse cx=\"60\" cy=\"108\" rx=\"43\" ry=\"13.5\" fill=\"rgba(255,214,107,0.2)\"/>";
            s += "<ellipse cx=\"60\" cy=\"108\" rx=\"38\" ry=\"10\" fill=\"url(#s1)\"/><ellipse cx=\"60\" cy=\"107.5\" rx=\"22\" ry=\"4.5\" fill=\"url(#s2)\"/>";
            if (sel) s += "<ellipse cx=\"60\" cy=\"108\" rx=\"43\" ry=\"13.5\" fill=\"none\" stroke=\"rgba(255,196,60,0.85)\" stroke-width=\"8\" filter=\"url(#g)\"/>" +
                          "<ellipse cx=\"60\" cy=\"108\" rx=\"43\" ry=\"13.5\" fill=\"none\" stroke=\"#8a4a06\" stroke-width=\"5.5\"/>" +
                          "<ellipse cx=\"60\" cy=\"108\" rx=\"43\" ry=\"13.5\" fill=\"none\" stroke=\"#ffd650\" stroke-width=\"3\"/>" +
                          "<ellipse cx=\"60\" cy=\"107.4\" rx=\"43\" ry=\"13\" fill=\"none\" stroke=\"#fff3b8\" stroke-width=\"1\" opacity=\"0.9\"/>";
            return s + "</svg>";
        }
        // the ring's beat (frame px about his feet, the box's (60, 108)): it pops in when he's picked (0.8 -> 1, a little
        // past, 0.26 s), then breathes 1 -> 1.04 every 1.6 s. Only the piece's transform moves: drawn once (OPTIMIZATION.md)
        static double RingScale(double since)
        {
            double pop = since >= 260 ? 1 : 0.8 + 0.2 * BackOut(Math.Max(0, since) / 260);
            double ph = since % 1600 / 1600;
            return pop * (1 + 0.04 * (0.5 - 0.5 * Math.Cos(2 * Math.PI * ph)));
        }
        static double BackOut(double t) { const double c = 1.70158; t -= 1; return 1 + (c + 1) * t * t * t + c * t * t; }

        // a bubble / tag: cream, rounded, a brown ring (the page's box-shadow 0 0 0 2.5px #6b4426 and its drop)
        static (string svg, float w, float h) Bubble(string text, TextStyle st, float padH, float padV, float radius, bool say)
        {
            float tw = UiSvg.BoxWidth(text, st), lh = UiSvg.LineBox(st), w = tw + 2 * padH, h = lh + 2 * padV;
            var shadows = say
                ? new[] { new Shadow("#6b4426", 0, 0, 0, 2.5f), new Shadow("rgba(107,68,38,0.3)", 0, 3, 0, 2.5f), new Shadow("rgba(60,35,15,0.2)", 0, 6, 10, 0) }
                : new[] { new Shadow("#6b4426", 0, 0, 0, 2.5f), new Shadow("rgba(107,68,38,0.35)", 0, 3, 0, 2.5f) };
            var s = new UiSvg(w, h).Box(0, 0, w, h, new BoxStyle { Background = "#fff6e2", Radius = radius, Shadows = shadows });
            s.Text(text, padH, padV, st);
            return (s.Markup, w, h);
        }

        /// <summary>Each frame, after the simulation's tick: everyone where the page puts them, at the camera's k.</summary>
        public void Update(double camK, double now)
        {
            _now = now;
            Crowd(now);
            float pk = UiPiece.PxPerDp;
            for (int i = 0; i < _sim.Vis.Count; i++)
            {
                var c = _sim.Vis[i];
                if (!_all.TryGetValue(c, out var o)) continue;   // (still to come: Crowd)
                var (tx, ty, rot, s, z) = _sim.Transform(c);
                // the box's origin point (60, 108) in the frame at the camera's k
                double bx = tx + 60, by = ty + 108;
                double fx = 426 + camK * (bx - 426), fy = 393 + camK * (by + HouseFrame.BoxTop - 393);
                double scale = camK * s * HouseCreatures.CRDEF;   // frame px per box px
                // UiPiece (dp, y down): the box's own px -> screen
                Affine Box(double sub = 1) => Affine.ScaleBy(1 / pk, 1 / pk) * Affine.Translate(fx * _k, fy * _k) * Affine.ScaleBy(_k * scale, _k * scale) * Affine.Rotate(rot) * Affine.Translate(-60, -108);
                int order = HouseRoomView.OrderOf(z);
                bool sel = _sim.SelC == c;
                if (o.FloorSel != (sel ? 1 : 0)) { if (sel) o.SelAt = now; o.FloorSel = sel ? 1 : 0; o.Floor.SetSvg(sel ? FloorOn : FloorOff, 120, 120, 30); }
                if (sel) { double rs = RingScale(now - o.SelAt); o.Floor.Transform = Box() * Affine.Translate(60, 108) * Affine.ScaleBy(rs, rs) * Affine.Translate(-60, -108); }
                else o.Floor.Transform = Box();
                o.Floor.Order = order + 1;
                // the beach (bWet, bGear): wading cuts him off at the water line (20 + 18 x depth px of his box) with a
                // ring of water there and no shadow; the board under him, the rod in front
                bool wet = c.Wet && !c.Rsw; double ins = wet ? Math.Round(20 + 18 * c.Wd) : 0;
                o.Rig?.ClipBottom(wet ? (float)((120 - ins) / 120) : -1);
                o.Floor.Opacity = (wet ? 0 : 1) * Fade;
                bool up = i < Mounted;
                if (o.Rig != null) o.RigMr.enabled = up;
                if (o.Still != null) o.Still.Visible = up && (o.Rig == null || now < o.CoverTo);
                if (wet)
                {
                    if (o.Ring == null) { o.Ring = UiPiece.Create(o.Flat, "ring", 0); o.Ring.SetSvg(RingSvg, 76, 16, 4); }
                    double ru = now % 2200 / 1100, re = ru > 1 ? 2 - ru : ru; re = re * re * (3 - 2 * re);
                    o.Ring.Visible = true; o.Ring.Order = order + 3;
                    o.Ring.Transform = Box() * Affine.Translate(60, 120 - ins) * Affine.ScaleBy(0.94 + 0.12 * re, 0.88 + 0.22 * re) * Affine.Translate(-38, -8);
                }
                else if (o.Ring != null) o.Ring.Visible = false;
                o.Board = Gear(o, o.Board, "board", c.Gear == "board", order + 1, Box());
                o.Rod = Gear(o, o.Rod, "rod", c.Gear == "rod", order + 3, Box());
                if (o.Rig != null)
                {
                    var t = o.Root.transform;
                    t.localPosition = new Vector3((float)(fx * _k), (float)(-fy * _k), 0);
                    t.localRotation = Quaternion.Euler(0, 0, (float)-rot);
                    float sc = (float)(_k * scale / o.K0);
                    t.localScale = new Vector3(sc, sc, 1);
                    // (the flat pieces' parent undoes it: Root's parent's place again)
                    var back = Quaternion.Inverse(t.localRotation); float inv = 1f / Mathf.Max(1e-6f, sc);
                    o.Flat.localRotation = back; o.Flat.localScale = new Vector3(inv, inv, 1); o.Flat.localPosition = back * -t.localPosition * inv;
                    o.RigMr.sortingOrder = order + 2;
                    // (2026-11-30: the rigs' calls all together once the step running now is done: RigCalls)
                    o.ExtNow = c.Ext; o.Free = !c.Moving && c.Mode == "free";
                }
                if (o.Still != null && o.Still.Visible)
                {
                    o.Still.Transform = Box() * StillMove(c, now) * Affine.Translate(o.StillX, o.StillY);
                    o.Still.Order = order + 2; o.Still.Opacity = Fade;
                    // (no rig to say its move ended: said for it, so a meal or a dance ends)
                    if (o.Rig == null && now - o.StillAt > HouseCreatures.StillMoveMs) { bool first = double.IsNegativeInfinity(o.StillAt); o.StillAt = now; if (!first && c.Mode != "free") _sim.OnRig(c, "idle", now); }
                }
                // the name tag (selected) and the speech bubble: unscaled by his size, at the page's tagT / sayT
                double tagT = HouseCreatures.TagT, sayT = sel ? tagT - 76 : tagT - 28;
                Affine Above(double top, float w) => Affine.ScaleBy(1 / pk, 1 / pk) * Affine.Translate(fx * _k, fy * _k) * Affine.ScaleBy(_k * camK * s, _k * camK * s) * Affine.Rotate(rot) * Affine.Translate(-w / 2, top - 108);
                if (sel)
                {
                    o.Tag ??= UiPiece.Create(o.Flat, "tag", 0);
                    string tt = c.Name ?? c.Key;
                    if (o.TagFor != c.Name || o.TagText != tt)
                    {
                        var b = Bubble(tt, TagStyle, 10, 1, 6, false); o.TagText = tt; o.TagW = b.w;
                        if (o.TagFor != c.Name) { o.Tag.SetSvg(b.svg, b.w, b.h, 8); o.TagFor = c.Name; }
                    }
                    o.Tag.Transform = Above(tagT, o.TagW); o.Tag.Order = order + 3; o.Tag.Opacity = Fade;
                }
                else if (o.Tag != null) o.Tag.Opacity = 0;
                double since = now - c.SayAt;
                if (c.SayText != null && since < HouseCreatures.SayMs + 250)
                {
                    o.Say ??= UiPiece.Create(o.Flat, "say", 0);
                    if (o.SayFor != c.SayText || o.SayText != c.SayText)
                    {
                        var b = Bubble(c.SayText, SayStyle, 12, 3, 12, true); o.SayText = c.SayText; o.SayW = b.w;
                        if (o.SayFor != c.SayText) { o.Say.SetSvg(b.svg, b.w, b.h, 14); o.SayFor = c.SayText; }
                    }
                    // opacity / translateY ease in over 0.25 s, out 0.25 s after 1.6 s (CSS transitions)
                    double inT = Math.Min(1, since / 250), outT = since > HouseCreatures.SayMs ? Math.Min(1, (since - HouseCreatures.SayMs) / 250) : 0;
                    double op = Ease(inT) * (1 - Ease(outT)), dy = -8 * op;
                    o.Say.Transform = Above(sayT + dy, o.SayW); o.Say.Order = order + 3; o.Say.Opacity = (float)op * Fade;
                }
                else if (o.Say != null) o.Say.Opacity = 0;
            }
            DrawFx(camK, now);
            NativeRig.AfterStep(_rigCalls ??= RigCalls);
        }

        // what's told to the rigs and asked of them this frame, once the step is done (NativeRig.AfterStep): asked in Update, each
        // waited for it, up to 40 ms of the A15's frame in a busy room. (2026-11-29) The ext channels and the fidgets go only when
        // they changed (the rig keeps both: native-host.js ext, live-host.js fidgets), the events every frame
        Action _rigCalls; double _now;
        /// <summary>The simulation must stand now (the room's values are being read on another thread): its rigs' events wait.</summary>
        public Func<bool> Stands;
        void RigCalls()
        {
            if (_gone || _frozen) return;
            bool stands = Stands != null && Stands();
            foreach (var kv in _all)
            {
                var o = kv.Value; var c = kv.Key;
                if (o.Live == null || o.ExtNow == null) continue;
                if (ExtChanged(o, o.ExtNow)) o.Live.Ext(o.ExtNow);
                int fid = o.Free ? 1 : 0;
                if (fid != o.FidgetsSent) { o.FidgetsSent = fid; o.Live.Fidgets(fid == 1); }
                if (o.Free) o.InFidget = o.Live.InFidget(); else o.InFidget = false;
                if (stands) continue;
                var ev = o.Live.Events();
                for (int i = 0; i < ev.Length; i++) _sim.OnRig(c, ev[i], _now);
            }
        }

        static double Ease(double t) => SayEase(Math.Max(0, Math.Min(1, t)));
        static readonly Func<double, double> SayEase = SquishSquad.Anim.Easing.Bezier(0.25, 0.1, 0.25, 1), FxEase = SquishSquad.Anim.Easing.Bezier(0, 0, 0.58, 1);

        // the ext channels differ from the ones last sent (and keeps these)
        static bool ExtChanged(One o, Dictionary<string, double> e)
        {
            bool same = o.ExtAny && o.ExtSent.Count == e.Count;
            if (same) foreach (var kv in e) if (!o.ExtSent.TryGetValue(kv.Key, out var v) || BitConverter.DoubleToInt64Bits(v) != BitConverter.DoubleToInt64Bits(kv.Value)) { same = false; break; }
            if (same) return false;
            o.ExtSent.Clear(); foreach (var kv in e) o.ExtSent[kv.Key] = kv.Value; o.ExtAny = true;
            return true;
        }

        // ---- the particles: spawn's elements and their Web Animations keyframes ----
        static readonly Dictionary<string, string> FxSvg = new Dictionary<string, string>();

        static string ParticleSvg(HouseParticle p, out float w, out float h)
        {
            switch (p.Type)
            {
                case "bubble":
                    w = h = (float)p.Size;
                    return $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{w}\" height=\"{h}\" viewBox=\"0 0 {w} {h}\"><defs><radialGradient id=\"b\" cx=\"32%\" cy=\"30%\" r=\"80%\"><stop offset=\"0\" stop-color=\"#fff\" stop-opacity=\"0.95\"/><stop offset=\"0.6\" stop-color=\"rgb(180,225,250)\" stop-opacity=\"0.3\"/></radialGradient></defs><circle cx=\"{w / 2}\" cy=\"{h / 2}\" r=\"{w / 2 - 1}\" fill=\"url(#b)\" stroke=\"rgba(255,255,255,0.95)\" stroke-width=\"2\"/></svg>";
                case "steam":
                    w = h = 18;
                    return "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"18\" height=\"18\" viewBox=\"0 0 18 18\" overflow=\"visible\"><defs><filter id=\"f\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"3\"/></filter></defs><circle cx=\"9\" cy=\"9\" r=\"9\" fill=\"rgba(255,255,255,0.75)\" filter=\"url(#f)\"/></svg>";
                case "note":
                    var st = new TextStyle { Font = "Fredoka_700Bold", Size = 20, Color = p.Color, Shadows = new[] { new Shadow("#45189a", 0, 1.5f, 0) } };
                    w = Math.Max(8, UiSvg.BoxWidth(p.Glyph, st)); h = UiSvg.LineBox(st);
                    return new UiSvg(w, h).Text(p.Glyph, 0, 0, st).Markup;
                case "drop":
                    w = 7; h = 10;
                    return "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"7\" height=\"10\" viewBox=\"0 0 7 10\"><ellipse cx=\"3.5\" cy=\"5\" rx=\"3.5\" ry=\"5\" fill=\"#5cc8f0\"/><path d=\"M1 7 Q3.5 10 6 7\" fill=\"none\" stroke=\"#1e8fc4\" stroke-width=\"1\"/></svg>";
                case "sand":
                    w = h = 6;
                    return "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"6\" height=\"6\" viewBox=\"0 0 6 6\"><circle cx=\"3\" cy=\"3\" r=\"3\" fill=\"#e2c27a\"/></svg>";
                default:
                    w = h = 10;
                    return "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"10\" height=\"10\" viewBox=\"0 0 10 10\"><polygon points=\"5,0 6.2,3.8 10,5 6.2,6.2 5,10 3.8,6.2 0,5 3.8,3.8\" fill=\"#ffd66b\"/></svg>";
            }
        }

        // spawn's keyframes: (offset, tx, ty, scale, rot, opacity); bubble / steam / note / spark ease-out, drop / sand linear.
        // (2026-11-29) the tables made once: tx is its sx factor (sx itself where the page has sx; NaN: a plain 0, not sx x 0)
        static readonly (double o, double tx, double ty, double sc, double rot, double op)[]
            KBubble = { (0.0, double.NaN, 0.0, 0.3, 0.0, 0.0), (0.2, 0.4, -16.0, 1.0, 0.0, 1.0), (1.0, 1, -66.0, 1.1, 0.0, 0.0) },
            KSteam = { (0.0, double.NaN, 0.0, 0.6, 0.0, 0.0), (0.2, 0.3, -14.0, 1.0, 0.0, 0.9), (1.0, 0.8, -60.0, 2.2, 0.0, 0.0) },
            KNote = { (0.0, double.NaN, 0.0, 0.5, -10.0, 0.0), (0.25, 0.3, -14.0, 1.0, 6.0, 1.0), (1.0, 1, -56.0, 1.0, -8.0, 0.0) },
            KDrop = { (0.0, double.NaN, 0.0, 1.0, 0.0, 1.0), (0.45, 0.5, -34.0, 1.0, 0.0, 1.0), (1.0, 1, 12.0, 1.0, 0.0, 0.0) },
            KSand = { (0.0, double.NaN, 0.0, 1.0, 0.0, 1.0), (0.45, 0.6, -26.0, 1.0, 0.0, 1.0), (1.0, 1.2, 8.0, 1.0, 0.0, 0.0) },
            KSpark = { (0.0, double.NaN, 0.0, 0.2, 0.0, 0.0), (0.4, double.NaN, 0.0, 1.3, 45.0, 1.0), (1.0, double.NaN, -24.0, 0.4, 90.0, 0.0) };
        static (double tx, double ty, double sc, double rot, double op) Key(HouseParticle p, double t)
        {
            double sx = p.Sx;
            var k = p.Type switch { "bubble" => KBubble, "steam" => KSteam, "note" => KNote, "drop" => KDrop, "sand" => KSand, _ => KSpark };
            bool lin = p.Type == "drop" || p.Type == "sand";
            double e = lin ? t : FxEase(t);   // (the easing is over the whole animation)
            int i = e < k[1].o ? 0 : 1;
            double u = (e - k[i].o) / (k[i + 1].o - k[i].o);
            // (sx x 1 is sx exactly, as the page's plain sx)
            double Tx(double f) => double.IsNaN(f) ? 0.0 : f == 1 ? sx : sx * f;
            double L(double a, double b) => a + (b - a) * u;
            return (L(Tx(k[i].tx), Tx(k[i + 1].tx)), L(k[i].ty, k[i + 1].ty), L(k[i].sc, k[i + 1].sc), L(k[i].rot, k[i + 1].rot), L(k[i].op, k[i + 1].op));
        }

        // (2026-11-29) each slot's particle and its picture's size: its markup is made when the slot gets another particle
        // (a particle's look is fixed at its spawn), not every frame
        readonly List<(HouseParticle p, float w, float h)> _fxFor = new List<(HouseParticle, float, float)>();
        void DrawFx(double camK, double now)
        {
            float pk = UiPiece.PxPerDp;
            var list = _sim.Particles;
            while (_fx.Count < list.Count) _fx.Add(UiPiece.Create(_parent, "fx", HouseRoomView.OrderOf(820)));
            while (_fxFor.Count < _fx.Count) _fxFor.Add((null, 0, 0));
            for (int i = 0; i < _fx.Count; i++)
            {
                if (i >= list.Count) { _fx[i].Opacity = 0; continue; }
                var p = list[i];
                float w, h;
                if (_fxFor[i].p == p) { w = _fxFor[i].w; h = _fxFor[i].h; }
                else { string svg = ParticleSvg(p, out w, out h); _fx[i].SetSvg(svg, w, h, 6); _fxFor[i] = (p, w, h); }
                var (tx, ty, sc, rot, op) = Key(p, Math.Min(1, (now - p.Born) / p.Ms));
                double fx = 426 + camK * (p.X - 426), fy = 393 + camK * (p.Y + HouseFrame.BoxTop - 393);
                _fx[i].Transform = Affine.ScaleBy(1 / pk, 1 / pk) * Affine.Translate(fx * _k, fy * _k) * Affine.ScaleBy(_k * camK, _k * camK) * Affine.Translate(tx, ty) * Affine.Rotate(rot) * Affine.ScaleBy(sc, sc) * Affine.Translate(-w / 2, -h / 2);
                _fx[i].Opacity = (float)op;
            }
        }

        /// <summary>The creature under a frame point (the topmost by z-index), as Vis's index, or -1.</summary>
        /// <summary>The frame box a creature's taps land in (HitCreature's, unturned): [x, y, w, h], or null.</summary>
        public double[] CreatureBox(int i, double camK)
        {
            if (i < 0 || i >= _sim.Vis.Count) return null;
            var (tx, ty, _, s, _) = _sim.Transform(_sim.Vis[i]);
            double sc = s * HouseCreatures.CRDEF;
            double X(double ux) => ((ux - 60) * sc + tx + 60 - 426) * camK + 426;
            double Y(double uy) => ((uy - 108) * sc + ty + 108 + HouseFrame.BoxTop - 393) * camK + 393;
            double x0 = X(0), y0 = Y(0);
            return new[] { x0, y0, X(120) - x0, Y(120) - y0 };
        }
        public int HitCreature(double fx, double fy, double camK)
        {
            int best = -1, bestZ = int.MinValue;
            for (int i = 0; i < _sim.Vis.Count; i++)
            {
                var c = _sim.Vis[i];
                var (tx, ty, rot, s, z) = _sim.Transform(c);
                // the frame point back into his box's own px
                double bx = (fx - 426) / camK + 426 - (tx + 60), by = (fy - 393) / camK + 393 - HouseFrame.BoxTop - (ty + 108);
                double r = -rot * Math.PI / 180, ux = bx * Math.Cos(r) - by * Math.Sin(r), uy = bx * Math.Sin(r) + by * Math.Cos(r);
                double sc = s * HouseCreatures.CRDEF; ux = ux / sc + 60; uy = uy / sc + 108;
                if (ux >= 0 && ux <= 120 && uy >= 0 && uy <= 120 && z > bestZ) { best = i; bestZ = z; }
            }
            return best;
        }

        public void Destroy()
        {
            _gone = true; DropNext();
            foreach (var o in _all.Values) Kill(o);
            _all.Clear();
            foreach (var f in _fx) if (f != null) Object.Destroy(f.gameObject);
            _fx.Clear(); _fxFor.Clear();
        }
    }
}
