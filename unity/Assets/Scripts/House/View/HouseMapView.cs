// The house map's UI (HOUSE_PORT_PLAN.md stage 8), as Squad House v6.dc.html draws it while state.map: the sea, the
// map's picture (House/HouseMap.cs: the page's template with the page's mapVals) scaled 0.92 -> 1 as it opens and
// zoomed 2.6x into a picked room (0.6 s cubic-bezier(.45,0,.3,1)) as the page fades to cream (0.3 s after 0.3 s), each
// room's label at its spot (You're here, its name, the padlock and level, its chip, the friends in it), the Back button
// and weather chip (the page's, export-map.mjs; developers only, 2026-12-12), the hint and the level chip; and the
// room's House map button (top-left in a room). The faces in the labels: the creatures' pictures cropped as the page
// does (export-faces.mjs).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using SquishSquad.Anim;
using IslandLook = SquishSquad.Screens.IslandLook;
using SquishSquad.Ui;
using SquishSquad.Vector;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SquishSquad.House.View
{
    public sealed class HouseMapView
    {
        readonly HouseCreatures _sim;
        readonly Transform _parent;
        readonly float _k;
        readonly JObj _P;
        readonly List<object> _bits;
        readonly string _tpl;
        readonly Dictionary<string, UiPiece> _p = new Dictionary<string, UiPiece>();
        readonly Dictionary<string, string> _drawn = new Dictionary<string, string>();
        readonly HashSet<string> _used = new HashSet<string>();
        // (sortingOrder is 16 bits: 33000 wrapped to -32536 and the whole map was drawn under the room, 2026-11-27; the
        // Catalog is 32000-32014 and never open with it, the toast 32600 and the veil 32700 over it: HouseScreen)
        const int O = 32100, BtnOrder = 31000;
        static readonly Func<double, double> Move = Easing.Bezier(0.45, 0, 0.3, 1), Ease = Easing.Bezier(0.25, 0.1, 0.25, 1);
        double _sc = 0.92, _scFrom = 0.92, _scTo = 0.92, _scT0, _op, _opFrom, _opTo, _opT0, _fade, _fadeT0 = -1;
        double _ox = 426, _oy = 196.5; string _mapO;
        bool _wasMap;
        public Action<string> Toast;
        /// <summary>The map's GATHER button (2026-12-22): who lives here and sending them to a room (HouseGatherScreen).</summary>
        public Action OnGather;
        // (under the level chip, at the frame's right)
        const float GW = 96, GH = 30;
        public static double[] GatherBox => new[] { 852 + HouseFrame.MX - 16 - GW, 50 - HouseFrame.MY, GW, GH };
        // the button's two looks, each drawn once (kept functions: nothing made a frame)
        static readonly Func<(string, float, float)> GatherOn = () =>
        {
            var gst = new TextStyle { Font = "Fredoka_700Bold", Size = 14, Color = "#6b3b12", LineHeight = 17, LetterSpacing = 0.8f };
            var u = new UiSvg(GW, GH).Box(0, 0, GW, GH, new BoxStyle { Gradient = new[] { "#fff1b0", "#ffd650", "#f6a524", "#ffc84a" }, GradientStops = new[] { 0f, 0.4f, 0.76f, 1f }, Radius = 999, BorderWidth = 2.5f, BorderColor = "#8a4a06", Shadows = new[] { new Shadow("rgba(138,74,6,0.45)", 0, 3, 5) } });
            u.Text("GATHER", 0, (GH - 17) / 2, gst, GW, 0.5f); return (u.Markup, GW, GH);
        }, GatherOff = () =>
        {
            var st = new TextStyle { Font = "Fredoka_700Bold", Size = 12, Color = "#5a4a3a", LineHeight = 15 };
            var u = new UiSvg(GW, GH).Box(0, 0, GW, GH, new BoxStyle { Gradient = HouseShopLook.GREYB, Radius = 999, BorderWidth = 2.5f, BorderColor = "#7a6a58", Shadows = new[] { new Shadow("rgba(74,46,26,0.35)", 0, 3, 5) } });
            u.Text("Gather \u00b7 " + Screens.Unlocks.Label(Screens.Unlocks.Gather), 0, (GH - 15) / 2, st, GW, 0.5f); return (u.Markup, GW, GH);
        };
        bool GatherOpen => _sim.S.Level >= Screens.Unlocks.Gather;
        static bool OnGatherBtn(double fx, double fy) { var b = GatherBox; return fx >= b[0] && fx <= b[0] + b[2] && fy >= b[1] - 4 && fy <= b[1] + b[3] + 6; }

        public HouseMapView(Transform parent, HouseCreatures sim, float screenK, string mapJson, string bitsJson, string template)
        {
            var go = new GameObject("house map"); go.transform.SetParent(parent, false);
            _parent = go.transform; _sim = sim; _k = screenK; _P = ((JObj)HouseJson.Parse(mapJson)).Obj("pieces"); _bits = ((JObj)HouseJson.Parse(bitsJson)).Arr("svgs"); _tpl = template;
        }

        Affine Frame => Affine.ScaleBy(_k / UiPiece.PxPerDp, _k / UiPiece.PxPerDp);
        // (the room's map button, the map's Back and weather chip keep to the frame's top-left: patches.mjs houseBox)
        double[] R(string id) { var a = _P.Arr(id); return a == null ? null : new[] { (double)a[0] - HouseFrame.MX, (double)a[1] - HouseFrame.MY, (double)a[2], (double)a[3] }; }
        // the whole frame (room px): the sea, the cream fade
        static double FX0 => -HouseFrame.MX; static double FY0 => -HouseFrame.MY; static float FW => (float)(852 + 2 * HouseFrame.MX); static float FH => (float)(393 + 2 * HouseFrame.MY);
        static string N(double v) => HouseGeo.N(Math.Round(v * 1000) / 1000);

        UiPiece Piece(string id, int order) { if (!_p.TryGetValue(id, out var p)) { p = UiPiece.Create(_parent, "map " + id, order); _p[id] = p; } p.Visible = true; p.Opacity = 1; p.Order = order; _used.Add(id); return p; }
        UiPiece Fixed(string id, int order)
        {
            var r = R(id); if (r == null) return null; bool fresh = !_p.ContainsKey(id); var p = Piece(id, order);
            if (fresh) p.SetSvg(HouseRoomView.Res("map/" + id), (float)r[2], (float)r[3], 12);
            p.Transform = Frame * Affine.Translate(r[0], r[1]); return p;
        }
        UiPiece Drawn(string id, string key, Func<(string svg, float w, float h)> draw, int order, float margin = 16)
        {
            var p = Piece(id, order);
            if (!_drawn.TryGetValue(id, out var k0) || k0 != key) { var d = draw(); p.SetSvg(d.svg, d.w, d.h, margin); _drawn[id] = key; }
            return p;
        }

        /// <summary>The room's House map button (top-left: the map and the room's name), shown in the room.</summary>
        public void RoomButton(bool show)
        {
            if (!show) return;
            var p = Fixed("btn-" + _sim.S.Cur, BtnOrder);
            if (p != null && Held == "btn") p.Transform = p.Transform * Shrunk("btn-" + _sim.S.Cur);
        }
        // a held Fixed piece: 92 % about its own centre (like the menu's Level crest)
        Affine Shrunk(string id) { var r = R(id); double w = r[2], h = r[3]; return Affine.Translate(w / 2, h / 2) * Affine.ScaleBy(0.92, 0.92) * Affine.Translate(-w / 2, -h / 2); }

        // ---- the press: what's under the finger shrinks to 92 % while it stays there (the room's map button, Back, a room) ----
        string _downId;
        public string Held { get; private set; }
        string HitId(double fx, double fy, double now)
        {
            if (!_sim.Map) return OnRoomButton(fx, fy) ? "btn" : null;
            if (!_up) return null;   // (still coming up)
            var b = R("back"); if (b != null && fx >= b[0] && fx <= b[0] + b[2] && fy >= b[1] && fy <= b[1] + b[3]) return "back";
            if (_sim.MapGo != null) return null;
            if (OnGatherBtn(fx, fy)) return "gather";
            double s = Sc(now), mx = _ox + (fx - _ox) / s, my = _oy + (fy - _oy) / s;
            var rk = RoomAt(mx, my);
            return rk != null ? "room:" + rk : null;
        }
        // the room at a point of the map, as the page's own taps: the labels lie over the rooms' outlines (the last one of each
        // on top), and an outline is its shape. (2026-12-01: an outline was the box round all the numbers of its path, H and V
        // read as x, y pairs, and the first room's box won over the others' labels: Kitchen opened the Living Room.)
        string RoomAt(double x, double y)
        {
            for (int i = _tiles.Count - 1; i >= 0; i--) { var t = _tiles[i]; if (x >= t.x0 && x <= t.x1 && y >= t.y0 && y <= t.y1) return t.rk; }
            for (int i = _sils.Count - 1; i >= 0; i--) if (Inside(_sils[i].shape, x, y)) return _sils[i].rk;
            return null;
        }
        static bool Inside(Polyline shape, double x, double y)
        {
            bool inside = false;
            foreach (var c in shape.Contours)
                for (int i = 0, j = c.Count - 1; i < c.Count; j = i++)
                    if ((c[i].Y > y) != (c[j].Y > y) && x < (c[j].X - c[i].X) * (y - c[i].Y) / (c[j].Y - c[i].Y) + c[i].X) inside = !inside;
            return inside;
        }
        readonly List<(string rk, Polyline shape)> _sils = new List<(string rk, Polyline shape)>();
        /// <summary>A press began at a frame point (the map's taps, or the room's map button): what it's on is held.</summary>
        public void PressDown(double fx, double fy, double now) => _downId = Held = HitId(fx, fy, now);
        /// <summary>The finger moved: held only while it's still on what the press began on.</summary>
        public void PressMove(double fx, double fy, double now) => Held = _downId != null && HitId(fx, fy, now) == _downId ? _downId : null;
        public void PressUp() => _downId = Held = null;
        public bool OnRoomButton(double fx, double fy) { var r = R("btn-" + _sim.S.Cur); return r != null && fx >= r[0] && fx <= r[0] + r[2] && fy >= r[1] && fy <= r[1] + r[3]; }

        JObj _picFor; string _picSeason, _picKey;
        JObj _vals; List<(string rk, double x0, double y0, double x1, double y1)> _tiles = new List<(string, double, double, double, double)>();

        public void Update(double now, bool roomButton)
        {
            _used.Clear();
            if (roomButton && !_sim.Map) RoomButton(true);
            if (!_sim.Map) { _wasMap = false; _up = false; if (_stage != null) LetGo(); foreach (var kv in _p) if (!_used.Contains(kv.Key)) kv.Value.Visible = false; return; }
            if (!_up && !Opens(now, roomButton)) return;
            _sim.MapTick(now);
            if (!_sim.Map) { if (_stage != null) LetGo(); _up = false; foreach (var p in _p.Values) p.Visible = false; return; }
            _vals = Ahead ? _sim.MapValsSoon(HouseRoomView.Work) : _sim.MapVals();
            Draw(now);
            _stage?.Step();
        }

        // ---- (2026-11-30) the map comes up once it's drawn: its values worked out on another thread, its picture (~0.9 s of the
        // A15's GPU drawn in one go) and its labels drawn over a few frames behind the room (PieceStage); from then on it's
        // there at once. It was two frames of ~300 and ~600 ms.
        static bool Ahead => Application.isPlaying && SquishSquad.App.PerfLab.StagedOpen;
        bool _up; volatile bool _working;
        PieceStage _stage;
        /// <summary>The rooms' colours are being read on another thread: the save and the simulation must stand (HouseScreen).</summary>
        public bool Working => _working;
        string _svgKey, _svg; volatile bool _svgBusy;
        bool Opens(double now, bool roomButton)
        {
            if (!Ahead) { _up = true; return true; }
            if (roomButton) RoomButton(true);   // (held as it was pressed, till the map is there)
            foreach (var kv in _p) if (!_used.Contains(kv.Key)) kv.Value.Visible = false;
            if (!_sim.MapRoomsKnown)
            {
                if (_working) return false;
                _working = true;
                HouseRoomView.Work(() => { try { _sim.MapRooms(); } catch (Exception) { } finally { _working = false; } });
                return false;
            }
            _vals = _sim.MapValsSoon(HouseRoomView.Work);
            if (_vals == null) { if (_sim.MapFailed) { _up = true; return true; } return false; }
            string season = _sim.SeasonNow(), key = PicKey(season);
            if (!(_drawn.TryGetValue("pic", out var k0) && k0 == key) && _svgKey != key)
            {
                if (_svgBusy) return false;
                _svgBusy = true; var vals = _vals; var zip = LookZip(season);
                HouseRoomView.Work(() => { try { var m = PicSvg(zip, vals); _svg = m; _svgKey = key; } catch (Exception) { _svg = null; _svgKey = key; } finally { _svgBusy = false; } });
                return false;
            }
            if (_stage == null)
            {
                _stage = new PieceStage(_parent);
                Draw(now);
                foreach (var p in _p.Values) p.Visible = false;
                _used.Clear(); if (roomButton) RoomButton(true);
            }
            if (!_stage.Step()) return false;
            _wasMap = false; _used.Clear();   // (the stage stays: a label that changes is drawn a frame or two later)
            return _up = true;
        }
        // closed with pictures still to draw: those pieces are made again the next time
        void LetGo()
        {
            List<string> gone = null;
            foreach (var kv in _p) if (kv.Value != null && kv.Value.Waiting) (gone ??= new List<string>()).Add(kv.Key);
            _stage.Drop(); _stage = null;
            if (gone == null) return;
            foreach (var id in gone) { Object.Destroy(_p[id].gameObject); _p.Remove(id); _drawn.Remove(id); }
        }
        string PicKeyNow(string season) => HouseJson.Stringify(_vals.Arr("mapTiles")?.ConvertAll(t => (object)((t as JObj)?.Num("glow") ?? 0))) + _vals.Obj("mx").Str("grass") + _vals.Obj("mx").Str("label") + season + (IslandLook.Current == null ? "" : IslandLook.Current + IslandLook.Step(_sim.S.Level));
        // (2026-12-29) the island in the player's HOUSE DESIGN (Screens/Common/IslandLook): its own drawing for the weather and
        // the rooms open at their level, in the page's place (the sea, the labels, the taps are the same); null: the classic
        byte[] LookZip(string season)
        {
            if (IslandLook.Current == null) return null;
            var t = Resources.Load<TextAsset>(IslandLook.Res(IslandLook.Current, "map", season, _sim.S.Level));
            if (t == null) return null;
            var b = t.bytes; Resources.UnloadAsset(t); return b;
        }
        string PicSvg(byte[] zip, JObj vals) => zip != null ? IslandLook.Unzip(zip) : HouseCreatures.MapSvg(_tpl, vals);
        string PicKey(string season)
        {
            if (_picFor != _vals || _picSeason != season) { _picFor = _vals; _picSeason = season; _picKey = PicKeyNow(season); }
            return _picKey;
        }

        void Draw(double now)
        {
            if (_vals == null) { Toast?.Invoke("The map needs the drawing engine"); _sim.CloseMap(); return; }
            if (!_wasMap) { _wasMap = true; _sc = _scFrom = _scTo = 0.92; _op = _opFrom = _opTo = 0; _fade = 0; _fadeT0 = -1; }
            // the zoom: scale(0.92) -> scale(1) as it shows; scale(2.6) about the picked room
            var mx = _vals.Obj("mx"); var go = _sim.MapGo;
            double sc = go != null ? 2.6 : _sim.MapIn ? 1 : 0.92, op = _sim.MapIn || go != null ? 1 : 0;
            if (sc != _scTo) { _scFrom = Sc(now); _scTo = sc; _scT0 = now; }
            if (op != _opTo) { _opFrom = Op(now); _opTo = op; _opT0 = now; }
            if (go != null && _fadeT0 < 0) _fadeT0 = now + 300;
            var mo = _vals.Str("mapO") ?? "";
            if (mo != _mapO)   // (round 6: read when it changes, not every frame)
            {
                _mapO = mo; var mm = Regex.Match(mo, "(-?[\\d.]+)px (-?[\\d.]+)px"); if (mm.Success) { _ox = double.Parse(mm.Groups[1].Value, CultureInfo.InvariantCulture); _oy = double.Parse(mm.Groups[2].Value, CultureInfo.InvariantCulture); } else { _ox = 426; _oy = 196.5; }
            }
            double s = Sc(now); float o = (float)Op(now);
            var zoom = Affine.Translate(_ox, _oy) * Affine.ScaleBy(s, s) * Affine.Translate(-_ox, -_oy);
            // the sea behind, the picture
            // (patches.mjs: the sea round the map is its gradient carried on, sea0 at the map's top and sea1 at its bottom)
            string s0 = mx.Str("sea0") ?? mx.Str("seaBg") ?? "#4d8ea9", s1 = mx.Str("sea1") ?? s0, seaKey = s0 + s1 + FW + "x" + FH;
            // (a gradient texture stretched over the frame, not a whole-screen SVG drawn through a 4x MSAA target)
            var bg = Piece("sea", O);
            if (!_drawn.TryGetValue("sea", out var sk) || sk != seaKey) { bg.SetVGradient(new[] { s0, s0, s1, s1 }, new[] { 0f, (float)(HouseFrame.MY / FH), (float)((393 + HouseFrame.MY) / FH), 1f }, FW, FH); _drawn["sea"] = seaKey; }
            bg.Transform = Frame * Affine.Translate(FX0, FY0);
            // ((2026-11-29) the picture's key made again only for new values or another season, not every frame)
            string season = _sim.SeasonNow();
            string svg = null; string key = PicKey(season);
            var pic = Drawn("pic", key, () => { svg ??= _svgKey == key && _svg != null ? _svg : PicSvg(LookZip(season), _vals); _svg = null; _svgKey = null; return (svg, 852, 393); }, O + 1, 0);
            pic.Transform = Frame * zoom; pic.Opacity = o;
            Labels(zoom, o);
            // the cream fade as the room is entered
            double ft = _fadeT0 < 0 ? 0 : Math.Max(0, Math.Min(1, Ease(Math.Max(0, Math.Min(1, (now - _fadeT0) / 300)))));
            if (ft > 0)
            {
                var fd = Piece("fade", O + 40); string fk = "f" + FW + "x" + FH;
                if (!_drawn.TryGetValue("fade", out var f0) || f0 != fk) { fd.SetColor("#fff6e2", FW, FH); _drawn["fade"] = fk; }
                fd.Transform = Frame * Affine.Translate(FX0, FY0); fd.Opacity = (float)ft;
            }
            // Back, the weather, the hint, the level chip
            var bk = Fixed("back", O + 50); if (bk != null && Held == "back") bk.Transform = bk.Transform * Shrunk("back");
            // (the weather's chip, "Sunny" / "Rainy" / "Snowy", for developers only: the Editor and debug builds; the user,
            // 2026-12-12: "in the map it says 'sunny' or rainy, please make this hidden and only visible to developer mode")
            if (SquishSquad.Screens.SettingsScreen.Dev) Fixed("weather-" + _sim.SeasonNow(), O + 50);
            var hst = new TextStyle { Font = "Fredoka_600SemiBold", Size = 12.5f, Color = "#6b4426", LineHeight = 18 }; string hint = _sim.MapHint;
            float hw = UiSvg.BoxWidth(hint, hst) + 20, hh = 22;
            var hp = Drawn("hint", hint, () => { var u = new UiSvg(hw, hh); u.Box(0, 0, hw, hh, new BoxStyle { Background = "#fff6e2", Radius = 6, Shadows = new[] { new Shadow("#6b4426", 0, 0, 0, 2), new Shadow("rgba(107,68,38,0.35)", 0, 2, 0, 2) } }); u.Text(hint, 10, 2, hst); return (u.Markup, hw, hh); }, O + 50);
            hp.Transform = Frame * Affine.Translate(14 - HouseFrame.MX + hw / 2, 393 + HouseFrame.MY - 12 - hh / 2) * Affine.Rotate(-1.5) * Affine.Translate(-hw / 2, -hh / 2);
            var lst = new TextStyle { Font = "Fredoka_700Bold", Size = 13, Color = "#5b3418" }; string lt = "Lv " + _sim.S.Level + " · " + mx.Str("label");
            float lw = 2 + 6 + 16 + 5 + UiSvg.BoxWidth(lt, lst) + 11 + 2;
            var lp = Drawn("lvchip", lt, () =>
            {
                var u = new UiSvg(lw, 28); u.Box(0, 0, lw, 28, new BoxStyle { Gradient = new[] { "#ffe9a0", "#e2b14a", "#b8862a" }, GradientStops = new[] { 0f, 0.6f, 1f }, Radius = 7, BorderWidth = 2, BorderColor = "#6b4426", Shadows = new[] { new Shadow("#6b4426", 0, 2.5f, 0) } });
                u.Raw("<g transform=\"translate(8 6)\">" + Regex.Replace((string)_bits[4], "^<svg[^>]*>|</svg>$", "") + "</g>");
                u.Text(lt, 2 + 6 + 16 + 5, (28 - UiSvg.LineBox(lst)) / 2, lst); return (u.Markup, lw, 28);
            }, O + 50);
            lp.Transform = Frame * Affine.Translate(852 + HouseFrame.MX - 16 - lw, 12 - HouseFrame.MY);
            // (2027-01-01: grey with the level it opens at, till then)
            bool gOpen = GatherOpen;
            var gp = Drawn("gather", gOpen ? "g" : "lock", gOpen ? GatherOn : GatherOff, O + 50, 12);
            var gb = GatherBox; double gs = Held == "gather" ? 0.92 : 1;
            gp.Transform = Frame * Affine.Translate(gb[0] + GW / 2, gb[1] + GH / 2) * Affine.ScaleBy(gs, gs) * Affine.Translate(-GW / 2, -GH / 2);
            foreach (var kv in _p) if (!_used.Contains(kv.Key)) kv.Value.Visible = false;
        }
        double Sc(double now) { double t = (now - _scT0) / 600; return t >= 1 ? _scTo : t <= 0 ? _scFrom : _scFrom + (_scTo - _scFrom) * Move(t); }
        double Op(double now) { double t = (now - _opT0) / 350; return t >= 1 ? _opTo : t <= 0 ? _opFrom : _opFrom + (_opTo - _opFrom) * Ease(t); }

        // the creatures with a face picture (Resources/House/faces.json)
        static HashSet<string> _faces;
        static bool HasFace(string key)
        {
            if (key == null) return false;
            if (_faces == null)
            {
                _faces = new HashSet<string>();
                var j = Resources.Load<TextAsset>("House/faces");
                if (j != null && HouseJson.Parse(j.text) is JObj o && o.Arr("keys") is List<object> l) foreach (var k in l) if (k is string ks) _faces.Add(ks);
            }
            return _faces.Contains(key);
        }

        // each room's label: translate(-50%, -50%) scale(sc) at (lx, ly), under the map's zoom
        void Labels(Affine zoom, float op)
        {
            _tiles.Clear(); _sils.Clear();
            var tiles = _vals.Arr("mapTiles"); if (tiles == null) return;
            // (2026-11-29) each label's layout (its texts measured, its key, its silhouette's box) kept for the map's values:
            // a tile's values are the same object until the values change, and the label is drawn again only then
            if (_labsFor != _vals) { _labs.Clear(); _labsFor = _vals; }
            for (int i = 0; i < tiles.Count; i++)
            {
                var m = (JObj)tiles[i]; string rk = m.Str("id");
                while (_labIds.Count <= i) _labIds.Add("lab" + _labIds.Count);
                string lid = _labIds[i]; UiPiece p;
                if (_labs.TryGetValue(m, out var L) && _drawn.TryGetValue(lid, out var lk) && lk == L.Key) p = Piece(lid, O + 5);
                else { L = Lab(lid, m, rk); _labs[m] = L; p = _p[lid]; }
                float cw = L.Cw, ch = L.Ch; double Hl = L.Hl, canvasTop = L.Top;
                double lx = m.Num("lx"), ly = m.Num("ly"), sc = m.Num("sc", 1), ps = Held == L.HeldId ? 0.92 : 1;   // (held: 92 % about the label's centre)
                p.Transform = Frame * zoom * Affine.Translate(lx, ly) * Affine.ScaleBy(sc * ps, sc * ps) * Affine.Translate(-cw / 2, -Hl / 2 + canvasTop);
                p.Opacity = op;
                // where a tap picks this room: its label, and its outline
                _tiles.Add((rk, lx - cw / 2 * sc, ly + (-Hl / 2 + canvasTop) * sc, lx + cw / 2 * sc, ly + (-Hl / 2 + canvasTop + ch) * sc));
                if (L.Sil != null) _sils.Add((rk, L.Sil));
            }
        }
        sealed class LabAt { public string Key, HeldId; public float Cw, Ch; public double Hl, Top; public Polyline Sil; }
        readonly Dictionary<JObj, LabAt> _labs = new Dictionary<JObj, LabAt>(); JObj _labsFor;
        readonly List<string> _labIds = new List<string>();

        // a room's label laid out and drawn (when its key changed)
        LabAt Lab(string lid, JObj m, string rk)
        {
            var nst = new TextStyle { Font = "Fredoka_700Bold", Size = 13, Color = "#5b3418", LineHeight = 18 };
            bool lockIc = m.Truthy("lockIc"), chip = m.Truthy("chip"), here = m.Truthy("here");
            string name = m.Str("name") ?? "", lockTxt = m.Str("lockTxt") ?? "", chipTxt = m.Str("chipTxt") ?? "";
            var faces = m.Arr("faces") ?? new List<object>(); bool more = m.Truthy("more");
            var ltS = new TextStyle { Font = "Fredoka_700Bold", Size = 11.5f, Color = "#b23a2e", LineHeight = 18 }; var chS = new TextStyle { Font = "Fredoka_700Bold", Size = 11, Color = m.Str("chipCol") ?? "#5b3418", LineHeight = 16 };
            var nS = new TextStyle { Font = nst.Font, Size = nst.Size, Color = m.Str("nameCol") ?? "#5b3418", LineHeight = 18 };
            double pillW = 2 * 10 + (lockIc ? 12 + 5 : 0) + UiSvg.BoxWidth(name, nS) + (lockIc ? 5 + UiSvg.BoxWidth(lockTxt, ltS) : 0) + (chip ? 5 + UiSvg.BoxWidth(chipTxt, chS) + 14 : 0), pillH = 22;
            var moS = new TextStyle { Font = "Fredoka_700Bold", Size = 11, Color = "#5b3418" }; double moreW = more ? Math.Max(24, UiSvg.BoxWidth(m.Str("moreN") ?? "", moS) + 8) : 0;
            double rowW = pillW + faces.Count * (24 + 4) + (more ? 4 + moreW : 0), rowH = Math.Max(pillH, faces.Count > 0 || more ? 24 : 0);
            var hereS = new TextStyle { Font = "Fredoka_700Bold", Size = 10.5f, Color = "#b23a2e", LineHeight = 16 }; double hereW = here ? 20 + 3 + UiSvg.BoxWidth("You're here", hereS) + 12 : 0, hereH = here ? 27 : 0;
            // the column's layout height (the pin's row has margin-top -30: it sits up over the label) and where the
            // canvas (4 px margin round what's drawn) starts in the column's box
            double W = Math.Max(rowW, hereW), Hl = here ? hereH - 30 + 2 + rowH : rowH, canvasTop = here ? -30 - 4 : -4;
            string key = HouseJson.Stringify(m.Obj("faces") ?? (object)faces) + name + lockTxt + chipTxt + here + m.Str("sbg") + m.Str("nameCol");
            float cw = (float)W + 8, ch = (float)(rowH + (here ? hereH : 0)) + 8;
            Drawn(lid, key, () =>
            {
                var u = new UiSvg(cw, ch); double y = 4;
                if (here)
                {
                    double hx = 4 + (W - hereW) / 2;
                    u.Raw($"<g transform=\"translate({N(hx)} {N(y)})\">" + Regex.Replace((string)_bits[0], "^<svg[^>]*>|</svg>$", m2 => m2.Value.StartsWith("<svg") ? "<svg width=\"20\" height=\"27\" viewBox=\"0 0 22 30\">" : m2.Value) + "</g>");
                    float tw = UiSvg.BoxWidth("You're here", hereS) + 12;
                    u.Box((float)(hx + 23), (float)(y + 27 - 5 - 16), tw, 16, new BoxStyle { Background = "#fff6e2", Radius = 4, Shadows = new[] { new Shadow("#4a2e1a", 0, 0, 0, 1.5f) } });
                    u.Text("You're here", (float)(hx + 23 + 6), (float)(y + 27 - 5 - 16), hereS);
                    y = 4 + hereH + 2;   // (the label row below the pin's)
                }
                double x = 4 + (W - rowW) / 2;
                u.Box((float)x, (float)y, (float)pillW, (float)pillH, new BoxStyle { Background = m.Str("sbg") ?? "#fff6e2", Radius = 7, Shadows = new[] { new Shadow("#4a2e1a", 0, 0, 0, 2), new Shadow("rgba(74,46,26,0.35)", 0, 3, 0, 2) } });
                double tx = x + 10;
                if (lockIc) { u.Raw($"<g transform=\"translate({N(tx)} {N(y + 5)})\">" + Regex.Replace((string)_bits[1], "^<svg[^>]*>|</svg>$", m2 => m2.Value.StartsWith("<svg") ? "<svg width=\"12\" height=\"12\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"#b23a2e\" stroke-width=\"3\" stroke-linecap=\"round\">" : m2.Value) + "</g>"); tx += 12 + 5; }
                u.Text(name, (float)tx, (float)y + 2, nS); tx += UiSvg.BoxWidth(name, nS);
                if (lockIc) { tx += 5; u.Text(lockTxt, (float)tx, (float)y + 2, ltS); tx += UiSvg.BoxWidth(lockTxt, ltS); }
                if (chip) { tx += 5; float cw2 = UiSvg.BoxWidth(chipTxt, chS) + 14; u.Box((float)tx, (float)y + 3, cw2, 16, new BoxStyle { Background = m.Str("chipBg") ?? "#fff6e2", Radius = 8 }); u.Text(chipTxt, (float)tx + 7, (float)y + 3, chS); }
                double fx = x + pillW + 4, fy = y + (pillH - 24) / 2;
                foreach (JObj f in faces)
                {
                    u.Box((float)fx, (float)fy, 24, 24, new BoxStyle { Background = "#fff6e2", Radius = 12, BorderWidth = 2, BorderColor = "#fff6e2", Shadows = new[] { new Shadow("#4a2e1a", 0, 0, 0, 1.5f), new Shadow("rgba(74,46,26,0.3)", 0, 2, 0, 1.5f) } });
                    // its face: the creature's picture as the page crops it (SquishSquad.src at 140 %, 50 % 20 %), inside the
                    // 2 px border (Resources/House/faces, tools/unity/house/export-faces.mjs; none: the cream circle)
                    if (HasFace(f.Str("id"))) u.Raw("<image href=\"House/faces/" + f.Str("id") + "\" x=\"" + (fx + 2).ToString(CultureInfo.InvariantCulture) + "\" y=\"" + (fy + 2).ToString(CultureInfo.InvariantCulture) + "\" width=\"20\" height=\"20\" preserveAspectRatio=\"none\"/>");
                    if (f.Truthy("low")) u.Box((float)fx + 16, (float)fy + 16, 10, 10, new BoxStyle { Background = f.Str("lc") ?? "#f28a1e", Radius = 5, BorderWidth = 1.5f, BorderColor = "#4a2e1a" });
                    fx += 28;
                }
                if (more) { u.Box((float)fx, (float)fy, (float)moreW, 24, new BoxStyle { Background = "#fff6e2", Radius = 12, Shadows = new[] { new Shadow("#4a2e1a", 0, 0, 0, 1.5f) } }); u.Text(m.Str("moreN"), (float)(fx + (moreW - UiSvg.BoxWidth(m.Str("moreN"), moS)) / 2), (float)(fy + (24 - UiSvg.LineBox(moS)) / 2), moS); }
                return (u.Markup, cw, ch);
            }, O + 5);
            Polyline sil = null;
            if (!string.IsNullOrEmpty(m.Str("sil")))
            {
                var node = new SvgNode { Tag = "path" }; node.Attrs.Add(new KeyValuePair<string, string>("d", m.Str("sil")));
                sil = Geometry.Flatten(node, Affine.Identity, 0.5, out _);
            }
            return new LabAt { Key = key, HeldId = "room:" + rk, Cw = cw, Ch = ch, Hl = Hl, Top = canvasTop, Sil = sil };
        }


        /// <summary>A tap while the map is open (it takes every tap).</summary>
        /// <summary>Fully up (drawn, at its size): the tutorial lights its rooms then.</summary>
        public bool Up(double now) => _sim.Map && _up && Math.Abs(Sc(now) - 1) < 0.001 && _sim.MapGo == null;
        /// <summary>A room's label on the map, in frame px (as Tap reads them), or null (the tutorial's: App/Tutorial.cs).</summary>
        public double[] TileBox(string rk, double now)
        {
            if (!_up) return null;
            double s = Sc(now);
            foreach (var t in _tiles) if (t.rk == rk) return new[] { _ox + (t.x0 - _ox) * s, _oy + (t.y0 - _oy) * s, (t.x1 - t.x0) * s, (t.y1 - t.y0) * s };
            return null;
        }
        /// <summary>The map's room button (the room you're in), in frame px.</summary>
        public double[] ButtonBox() => R("btn-" + _sim.S.Cur);

        public void Tap(double fx, double fy, double now)
        {
            var b = R("back"); if (b != null && fx >= b[0] && fx <= b[0] + b[2] && fy >= b[1] && fy <= b[1] + b[3]) { _sim.CloseMap(); return; }
            if (_sim.MapGo != null || !_up) return;
            if (OnGatherBtn(fx, fy)) { if (GatherOpen) OnGather?.Invoke(); else Toast?.Invoke(Screens.Unlocks.Words("Gathering the squad", Screens.Unlocks.Gather)); return; }
            // the map's point under the tap (its zoom undone)
            double s = Sc(now), mx = _ox + (fx - _ox) / s, my = _oy + (fy - _oy) / s;
            var rk = RoomAt(mx, my);
            if (rk != null) _sim.MapPick(rk, now);
        }

        public void Destroy() { foreach (var p in _p.Values) if (p != null) Object.Destroy(p.gameObject); _p.Clear(); }
    }
}
