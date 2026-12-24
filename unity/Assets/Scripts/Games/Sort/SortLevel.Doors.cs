// Squish Sort's doors as slabs with bins that are spots (2026-12-08, the user: "the fridge's door looks like a piece of
// paper (all the fridge doors look like that), i also want the fridge door to be part of the game so that we will be
// able to put the characters there as well"). Each door is SortGeometry.DoorPoint's slab: its front, its inside (sunk
// a thickness behind it), its free edge along that thickness, and on its inside the bins: each a back, a floor, a
// clear front lip standing out of it and an end at its free side. Every face is drawn once a deal and projected with
// the door (SortDoorPiece's grid; no drawing a frame), shown only while it faces the player.
// What stands in a bin (the clutter, a squishy) is a flat picture between the bin's back and its lip, placed where it
// stands with the doors open at rest and moved with its door from there (BinRide: the door's turn, its perspective,
// the container's shake), so it goes with the door as it shuts and opens and is hidden once the door's inside no
// longer shows; a squishy is never left in the air.
// The rig page draws the squishies in play over everything, so one that has come to rest in a bin is drawn here as its
// still, behind the lip, with its rig hidden (BinSettle); picked up (or moved by the level) its rig is shown again first
// (BinLift). tools/rig/sort.html is unchanged.
using System;
using SquishSquad.Vector;
using static SquishSquad.Games.Sort.SortGeometry;

namespace SquishSquad.Games.Sort
{
    public sealed partial class SortLevel
    {
        // one door: its box in the body, and its faces (posed each frame, made once a deal: no garbage a frame)
        sealed class DoorFaces
        {
            public float Dx, Dy, Dw, Dh, Sign;
            public string Hinge;
            public readonly DoorView Pose = new DoorView();
            public DoorView Front, Inside, Edge, Lips, Ends, Hover;
            public string FrontXml, InsideXml, EdgeXml, LipsXml, EndsXml, HoverXml;
            public string NFront, NInside, NEdge, NLips, NEnds, NHover;
            public float HoverW, HoverH;
            public bool FrontShows, InsideShows, EdgeShows, EndsShows;
        }
        DoorFaces[] _doors = new DoorFaces[0];
        // each door spot (by its place in _g.DoorSpots) this frame: how a picture standing in it at rest moves with its
        // door (screen dp), and whether it shows; the clutter standing in it (its kind, its drawing, its layer's name)
        Affine[] _binR = new Affine[0];
        bool[] _binShows = new bool[0];
        int[] _binFoodKind = new int[0];
        string[] _binFoodXml = new string[0], _binFoodName = new string[0];
        // each piece: at rest in a door bin, drawn as its still behind the lip (its rig hidden); while the deal's squishies
        // are inside, which spot it's in and until when it's hopping to or from a bin (drawn over the doors meanwhile)
        bool[] _binStill = new bool[0];
        int[] _inSlot = new int[0];
        double[] _hopUntil = new double[0];
        string[] _insideName = new string[0], _binStillName = new string[0];
        // the deal's squishies (Board.Start's, in its order: walked a frame without a SortedDictionary's enumerator)
        int[] _startPieces = new int[0];
        int _hoverSpot = -1;

        bool IsDoorSpot(Place p) => p != null && p.IsSlot && _g.IsDoor(p.I);
        float InsideScale(int slot) => _g.IsDoor(slot) ? _g.Door(slot).Scale : 1;
        bool Hopping(int k) => k < _hopUntil.Length && _hopUntil[k] > _tk.Now;

        // a new deal: the doors' faces and the bins' bookkeeping
        void SetupDoors()
        {
            // (a board dealt with no door spots, a capture of the app's: the bins are only drawn)
            int nd = Math.Max(0, Board.DoorSpots);
            if (nd < _g.DoorSpots.Length) _g.DoorSpots = nd == 0 ? new DoorSpot[0] : _g.DoorSpots[..nd];
            _doors = new DoorFaces[_m.Doors];
            float T = _g.T, Bd = _g.Bd;
            for (int i = 0; i < _m.Doors; i++)
            {
                var (dx, dy, dw, dh, hinge) = DoorBox(_m, _g, i);
                var bins = BinsOf(_g, dw, dh, i);
                bool left = hinge == "left";
                var d = new DoorFaces
                {
                    Dx = dx, Dy = dy, Dw = dw, Dh = dh, Hinge = hinge, Sign = left ? -1 : 1,
                    Front = new DoorView(), Inside = new DoorView { Depth = T },
                    Edge = new DoorView { Side = true, At = left ? dw : 0, GridX = 2 },
                    Lips = new DoorView { Depth = T + Bd },
                    Ends = new DoorView { Side = true, At = bins.Length > 0 ? (left ? bins[0].U1 : bins[0].U0) : 0, Depth = T, GridX = 2 },
                    Hover = new DoorView { Depth = T + Bd, GridX = 8, GridY = 8 },
                    NFront = "door front " + i, NInside = "door inside " + i, NEdge = "door edge " + i, NLips = "door lips " + i, NEnds = "door ends " + i, NHover = "door hover " + i,
                };
                d.FrontXml = SortArt.DoorFront(_m, i, hinge, dw, dh);
                d.InsideXml = SortArt.DoorInside(_m, _g, dw, dh, hinge);
                d.EdgeXml = SortArt.DoorEdge(_m, T, dh);
                d.LipsXml = SortArt.DoorLips(_m, _g, dw, dh);
                d.EndsXml = SortArt.DoorBinEnds(_m, _g, dw, dh);
                if (bins.Length > 0)
                {
                    var b = bins[0];
                    d.HoverW = b.U1 - b.U0 + 6; d.HoverH = b.Floor - b.Top + 9;
                    d.HoverXml = SortArt.BinHover(d.HoverW, d.HoverH);
                }
                _doors[i] = d;
            }
            int ns = _g.DoorSpots.Length;
            _binR = new Affine[ns]; _binShows = new bool[ns];
            _binFoodKind = new int[ns]; _binFoodXml = new string[ns]; _binFoodName = new string[ns];
            for (int j = 0; j < ns; j++) { _binR[j] = Affine.Identity; _binFoodKind[j] = -1; _binFoodName[j] = "door food " + (_g.Shelf + j); }
            int n = Board.Pieces.Count;
            _binStill = new bool[n]; _inSlot = new int[n]; _hopUntil = new double[n]; _insideName = new string[n]; _binStillName = new string[n];
            for (int k = 0; k < n; k++) { _inSlot[k] = -1; _insideName[k] = "inside " + k; _binStillName[k] = "squishy " + k; }
            _startPieces = new int[Board.Start.Count];
            int si = 0;
            foreach (var kv in Board.Start) { _inSlot[kv.Value] = kv.Key; _startPieces[si++] = kv.Value; }
            _hoverSpot = -1;
        }

        // the doors turned `door` of the way open (1: as far as they open; past it as they fly open), on the shaking
        // container `wrap`: every face's pose and what shows, and how each bin's pictures move from their rest
        void PoseDoors(Affine area, Affine wrap, double door)
        {
            float T = _g.T, Bd = _g.Bd;
            for (int i = 0; i < _doors.Length; i++)
            {
                var d = _doors[i];
                var P = d.Pose;
                P.W = d.Dw; P.H = d.Dh; P.Sign = d.Sign; P.Persp = _g.Persp; P.T = T;
                P.Deg = door * d.Sign * _g.Deg;
                P.Post = wrap * Affine.Translate(d.Dx, d.Dy);
                d.Front.Pose(P); d.Inside.Pose(P); d.Edge.Pose(P); d.Lips.Pose(P); d.Ends.Pose(P); d.Hover.Pose(P);
                d.FrontShows = P.FrontShows;
                d.InsideShows = P.InsideShows;
                d.EdgeShows = P.EndShows(d.Edge.At, T / 2.0);
                d.EndsShows = d.InsideShows && P.EndShows(d.Ends.At, T + Bd / 2.0);
            }
            // a picture standing in a bin: its feet go where the bin's floor is now, turned and shaken with the container,
            // squeezed across as the bin turns away and scaled with the perspective there
            var lin = new Affine(wrap.A, wrap.B, wrap.C, wrap.D, 0, 0);
            for (int j = 0; j < _g.DoorSpots.Length; j++)
            {
                var s = _g.DoorSpots[j];
                var P = _doors[s.Door].Pose;
                _binShows[j] = _doors[s.Door].InsideShows;
                double uc = (s.U0 + s.U1) / 2.0;
                var a = DoorPoint(P.W, P.H, P.T, P.Sign, P.Persp, P.Deg, uc, s.Floor, T + Bd * 0.55);
                var l0 = DoorPoint(P.W, P.H, P.T, P.Sign, P.Persp, P.Deg, s.U0, s.Floor, T + Bd);
                var l1 = DoorPoint(P.W, P.H, P.T, P.Sign, P.Persp, P.Deg, s.U1, s.Floor, T + Bd);
                double sx = Math.Abs(l1.x - l0.x) / Math.Max(1e-6, s.LipW), sy = a.k / Math.Max(1e-6, s.K);
                var now = P.Post.Apply(new Vec2(a.x, a.y));
                var rest = area.Apply(new Vec2(s.Ax, s.Ay));
                _binR[j] = Affine.Translate(now.X, now.Y) * lin * Affine.ScaleBy(sx, sy) * Affine.Translate(-rest.X, -rest.Y);
            }
        }

        // the doors, each from the back: its inside, its edge, what's in its bins, the bins' lips and ends, the bin under a
        // dragged squishy, its front
        void DrawDoors(Affine area, Affine inside, bool inPlay)
        {
            var food = _foodMoved ? Board.FoodAfter : Board.FoodBefore;
            float q = _Q;
            var props = _data.Props[_theme];
            var insideRest = area * Affine.Translate(_g.Ix, _g.Iy);
            for (int i = 0; i < _doors.Length; i++)
            {
                var d = _doors[i];
                var back = L(d.NInside); back.Set(d.InsideXml, d.Dw, d.Dh, 2); back.Door = d.Inside; back.Visible = d.InsideShows; back.Opacity = 1;
                var edge = L(d.NEdge); edge.Set(d.EdgeXml, _g.T, d.Dh, 2); edge.Door = d.Edge; edge.Visible = d.EdgeShows; edge.Opacity = 1;
                // what's standing in its bins: the clutter, then the squishies (the deal's while they're inside; from the
                // tumble on, those at rest in one)
                for (int j = 0; j < _g.DoorSpots.Length; j++)
                {
                    var s = _g.DoorSpots[j];
                    if (s.Door != i) continue;
                    int spot = _g.Shelf + j;
                    if (food.TryGetValue(spot, out var kind))
                    {
                        float fq = q * s.Scale;
                        if (_binFoodKind[j] != kind || _binFoodXml[j] == null) { _binFoodKind[j] = kind; _binFoodXml[j] = SortArt.DoorFood(props[kind % props.Count], fq, spot); }
                        var fl = L(_binFoodName[j]); fl.Set(_binFoodXml[j], fq, fq, 2);
                        fl.Transform = _binR[j] * area * Affine.Translate(s.Ax - fq / 2, s.Ay - fq * 0.94);
                        fl.Opacity = (float)_clutterIn.GetValue(); fl.Visible = _binShows[j];
                    }
                }
                if (_showInside || _winning)
                    foreach (int k in _startPieces)
                    {
                        int slot = _inSlot[k];
                        if (!_g.IsDoor(slot) || _g.Door(slot).Door != i || Hopping(k)) continue;
                        int j = slot - _g.Shelf;
                        DrawInside(k, _binR[j] * insideRest, _binShows[j]);
                    }
                if (inPlay)
                    for (int k = 0; k < _binStill.Length; k++)
                    {
                        if (!_binStill[k] || _play.Gone.Contains(k)) continue;
                        var at = _play.At[k];
                        if (!IsDoorSpot(at) || _g.Door(at.I).Door != i) continue;
                        int j = at.I - _g.Shelf;
                        DrawPiece(k, area, "bin", _binR[j], _binShows[j]);
                    }
                var lips = L(d.NLips); lips.Set(d.LipsXml, d.Dw, d.Dh, 2); lips.Door = d.Lips; lips.Visible = d.InsideShows; lips.Opacity = 1;
                var ends = L(d.NEnds); ends.Set(d.EndsXml, _g.Bd, d.Dh, 2); ends.Door = d.Ends; ends.Visible = d.EndsShows; ends.Opacity = 1;
                // the bin under a dragged squishy, lit
                if (d.HoverXml != null)
                {
                    var hv = L(d.NHover); hv.Set(d.HoverXml, d.HoverW, d.HoverH, 2); hv.Door = d.Hover;
                    bool on = _g.IsDoor(_hoverSpot) && _g.Door(_hoverSpot).Door == i && d.InsideShows;
                    if (on) { var s = _g.Door(_hoverSpot); d.Hover.U0 = s.U0 - 3; d.Hover.V0 = s.Top - 5; }
                    hv.Opacity = (float)_hoverO.GetValue(); hv.Visible = on && hv.Opacity > 0;
                }
                var fr = L(d.NFront); fr.Set(d.FrontXml, d.Dw, d.Dh, 2); fr.Door = d.Front; fr.Visible = d.FrontShows; fr.Opacity = 1;
            }
            // a squishy hopping into or out of a bin in a sneaky swap: over the doors until it's down
            if (_showInside || _winning)
                foreach (int k in _startPieces) if (Hopping(k)) DrawInside(k, inside, true);
        }

        // ---- a squishy at rest in a bin: its still, behind the lip ---------------------------------------------------
        /// <summary>Piece k has come to rest where it is: in a door bin its still takes over, behind the bin's lip, and
        /// its rig is hidden.</summary>
        void BinSettle(int k)
        {
            if (k < 0 || k >= _binStill.Length || _binStill[k]) return;
            if (!(Phase == "place" || Phase == "lost") || _play.Gone.Contains(k) || k == _selected || k == _dragK) return;
            var at = _play.At[k];
            if (!IsDoorSpot(at)) return;
            _binStill[k] = true;
            if (_rigLive) R("place", Rid(k), Spot(SpotOf(at), 0.0));
        }

        /// <summary>Piece k is about to move: out of its bin's still, its rig shown where it stands.</summary>
        void BinLift(int k)
        {
            if (k < 0 || k >= _binStill.Length || !_binStill[k]) return;
            _binStill[k] = false;
            if (_rigLive) R("place", Rid(k), Spot(SpotOf(_play.At[k]), 1.0));
        }

        /// <summary>Settles piece k `ms` from now, if it hasn't been moved again by then.</summary>
        void SettleLater(int k, double ms) => LaterFor(k, ms, () => BinSettle(k));
    }
}
