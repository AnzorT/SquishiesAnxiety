// Renovate's UI (HOUSE_PORT_PLAN.md stage 6), as Squad House v6.dc.html draws it while state.edit: the Done and House
// shop buttons (bottom right), the toolbox (its tab, the wood box with the label card, the tray of what's in storage or
// owned for the tab, the tab buttons; sliding up and down: translateY 0 / 134 px, 0.75 s cubic-bezier(.25,1.15,.4,1)), the
// toolbar for the selected piece or the ceiling light (its tab; the direction label, Confirm, the rotation slider or
// Rotate, the size buttons and label, the sign's Aa, the light's name, swap and middle buttons, Put away; at left 14,
// bottom 6 or 140 px, sliding 0.75 s, its height 64 / 0 over 0.45 s) and the ceiling light's handle in the room
// (highlighted as the pieces are, picked or not: 2026-12-12).
// The fixed pieces are the page's own (tools/unity/house/export-edit.mjs); what changes with the piece (the toolbar's
// box and labels, the slider's track and fill, the tray's cards) is drawn here from the page's styles. Logic:
// House/HouseEdit.cs. The sign editor (Aa: the page's sgx panel, under the top in the middle): WRITE YOUR SIGN and the
// sign's name, the text (typed with the phone's keyboard, or the computer's in the Editor), its presets, Done.
using System;
using System.Collections.Generic;
using System.Text;
using SquishSquad.Anim;
using SquishSquad.Ui;
using SquishSquad.Vector;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SquishSquad.House.View
{
    public sealed class HouseEditView
    {
        sealed class Tw
        {
            double _from, _to, _t0; readonly double _ms; readonly Func<double, double> _e;
            public Tw(double v, double ms, Func<double, double> e) { _from = _to = v; _ms = ms; _e = e; }
            public double At(double now) { double t = (now - _t0) / _ms; return t >= 1 ? _to : t <= 0 ? _from : _from + (_to - _from) * _e(t); }
            public void Set(double v, double now) { if (v == _to) return; _from = At(now); _to = v; _t0 = now; }
        }
        static readonly Func<double, double> Spring = Easing.Bezier(0.25, 1.15, 0.4, 1), Ease = Easing.Bezier(0.25, 0.1, 0.25, 1);

        readonly HouseCreatures _sim;
        readonly Transform _parent;
        readonly float _k;
        readonly JObj _E;
        readonly Dictionary<string, UiPiece> _p = new Dictionary<string, UiPiece>();
        readonly Dictionary<string, string> _drawn = new Dictionary<string, string>();
        readonly Tw _rvTy = new Tw(134, 750, Spring), _rvTab = new Tw(0, 300, Ease), _rvRot = new Tw(0, 250, Ease), _tbBot = new Tw(6, 750, Spring), _tbCh = new Tw(0, 450, Spring), _tbRot = new Tw(0, 250, Ease);
        double _scroll, _scrollMax;
        const int O = 31010;
        public Func<string, string> Pic;   // a picture's SVG by name
        public Action<string> Toast;

        public HouseEditView(Transform parent, HouseCreatures sim, float screenK, string editJson)
        {
            var go = new GameObject("house renovate"); go.transform.SetParent(parent, false);
            _parent = go.transform; _sim = sim; _k = screenK; _E = (JObj)HouseJson.Parse(editJson);
        }

        /// <summary>Its fixed pictures' texts (HouseRoomView.Res names).</summary>
        public IEnumerable<string> Texts() { var P = _E.Obj("pieces"); foreach (var id in P.Keys) yield return "edit/" + id; }

        Affine Frame => Affine.ScaleBy(_k / UiPiece.PxPerDp, _k / UiPiece.PxPerDp);
        double[] Raw(string id) { var a = _E.Obj("pieces").Arr(id); return a == null ? null : new[] { (double)a[0], (double)a[1], (double)a[2], (double)a[3] }; }
        // a piece's rect in the frame as the page's CSS anchors it (the export's are on the 852 x 393 box): the page's
        // Renovate UI sits on the frame's edges (patches.mjs: the frame is the screen at the design's scale, menu.js
        // houseBox), so on a wider or taller screen the Done / shop buttons go with its right edge, the toolbox (left 14,
        // right 82, bottom 0: its wood box and tray's well stretch) and the toolbar (left 14) with its left and bottom
        double[] R(string id)
        {
            var r = Raw(id); if (r == null) return null;
            double mx = HouseFrame.MX, my = HouseFrame.MY;
            if (id == "done" || id == "shop") { r[0] += mx; r[1] += my; }
            else if (id == "rv-box" || id == "rv-well") { r[0] -= mx; r[2] += 2 * mx; r[1] += my; }
            else if (id.StartsWith("label-")) { r[0] -= mx; r[1] += my; }
            else if (id.StartsWith("rv-")) r[1] += my;
            return r;
        }
        static double TbL => 14 - HouseFrame.MX;   // the toolbar's left (left 14 of the frame)
        static double Bottom => 393 + HouseFrame.MY;   // the frame's bottom

        // a fixed piece by id (its SVG from Resources/House/edit), placed at frame (x, y), optionally turned about its centre
        // (`around`: a frame transform over it, a held button's shrink)
        UiPiece Fixed(string id, double x, double y, int order, double deg = 0, float op = 1, Affine? around = null)
        {
            var r = Raw(id); if (r == null) return null;
            if (!_p.TryGetValue(id, out var p)) { p = UiPiece.Create(_parent, "edit " + id, order); p.SetSvg(HouseRoomView.Res("edit/" + id), (float)r[2], (float)r[3], 14); _p[id] = p; }
            p.Visible = true; p.Opacity = op;
            p.Transform = Frame * (around ?? Affine.Identity) * Affine.Translate(x + r[2] / 2, y + r[3] / 2) * Affine.Rotate(deg) * Affine.Translate(-r[2] / 2, -r[3] / 2);
            _used.Add(id);
            return p;
        }
        // a fixed piece drawn `extra` px wider (the toolbox's wood box and well on a wider frame): its left half, copies of
        // the 26 px before its middle (the planks' period) and its right half moved over
        UiPiece Stretched(string id, double x, double y, double extra, int order)
        {
            if (extra < 0.5) { _drawn.Remove(id + "+"); return Fixed(id, x, y, order); }
            var r = Raw(id); if (r == null) return null;
            string key = Math.Round(extra * 10).ToString(System.Globalization.CultureInfo.InvariantCulture);
            if (!_p.TryGetValue(id, out var p)) { p = UiPiece.Create(_parent, "edit " + id, order); _p[id] = p; }
            if (!_drawn.TryGetValue(id + "+", out var k0) || k0 != key)
            {
                string orig = HouseRoomView.Res("edit/" + id); double w = r[2], h = r[3], cx = Math.Round(w / 2), P = 26, W2 = w + extra;
                var sb = new StringBuilder();
                sb.Append($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{N(W2)}\" height=\"{N(h)}\" viewBox=\"0 0 {N(W2)} {N(h)}\" overflow=\"visible\"><defs>");
                sb.Append($"<clipPath id=\"stL\"><rect x=\"-60\" y=\"-60\" width=\"{N(cx + 60)}\" height=\"{N(h + 120)}\"/></clipPath>");
                sb.Append($"<clipPath id=\"stM\"><rect x=\"{N(cx - P)}\" y=\"-60\" width=\"{N(P)}\" height=\"{N(h + 120)}\"/></clipPath>");
                sb.Append($"<clipPath id=\"stR\"><rect x=\"{N(cx)}\" y=\"-60\" width=\"{N(w - cx + 60)}\" height=\"{N(h + 120)}\"/></clipPath></defs>");
                string inner = $"<svg x=\"0\" y=\"0\" width=\"{N(w)}\" height=\"{N(h)}\" overflow=\"visible\"" + orig.Substring(orig.IndexOf("<svg", StringComparison.Ordinal) + 4);
                sb.Append("<g clip-path=\"url(#stL)\">").Append(inner).Append("</g>");
                for (double o = P; o < extra + P; o += P) sb.Append($"<g transform=\"translate({N(Math.Min(o, extra))} 0)\"><g clip-path=\"url(#stM)\">").Append(inner).Append("</g></g>");
                sb.Append($"<g transform=\"translate({N(extra)} 0)\"><g clip-path=\"url(#stR)\">").Append(inner).Append("</g></g></svg>");
                p.SetSvg(sb.ToString(), (float)W2, (float)h, 14); _drawn[id + "+"] = key;
            }
            p.Visible = true; p.Opacity = 1; p.Transform = Frame * Affine.Translate(x, y); _used.Add(id);
            return p;
        }
        // a piece drawn here (UiSvg markup), redrawn when its key changes
        UiPiece Drawn(string id, string key, Func<UiSvg> draw, double x, double y, int order, float op = 1)
        {
            if (!_p.TryGetValue(id, out var p)) { p = UiPiece.Create(_parent, "edit " + id, order); _p[id] = p; }
            if (!_drawn.TryGetValue(id, out var k0) || k0 != key) { var s = draw(); p.SetSvg(s.Markup, s.W, s.H, 16); _drawn[id] = key; }
            p.Visible = true; p.Opacity = op; p.Transform = Frame * Affine.Translate(x, y); _used.Add(id);
            return p;
        }
        readonly HashSet<string> _used = new HashSet<string>();

        // ---- the toolbar's layout (frame px): each element's id, x, width; the box ----
        sealed class Tb { public bool On, Lt, Turn, Spin, Rsz, Free, Sign; public string Dir, SzTxt, WTxt, HTxt, LtName; public double Deg, DnOp = 1, UpOp = 1, WDnOp = 1, WUpOp = 1, HDnOp = 1, HUpOp = 1, MidOp = 1; public List<(string id, double x, double w)> Els = new List<(string, double, double)>(); public double W; }
        static readonly TextStyle LabelSt = new TextStyle { Font = "Fredoka_700Bold", Size = 13, Color = "#5b3418" };
        static readonly TextStyle LetterSt = new TextStyle { Font = "Fredoka_700Bold", Size = 13, Color = "#fff6e2", Shadows = new[] { new Shadow("#6b4426", 0, 1.3f, 0) } };

        Tb Toolbar()
        {
            var tb = new Tb(); var S = _sim.S; string cur = S.Cur;
            var es = _sim.Edit ? _sim.ESelItem : null;
            if (es != null)
            {
                var D = S.D.CatOf(es.Str("t")); double r = es.Num("r"), m = ((r % 360) + 360) % 360, shown = r == 360 ? 360 : m;
                bool rz = S.CanSize(es), zf = rz && S.SzFree(es), wl = D.Truthy("mount"), sp = S.CanSpin(es);
                double zv = S.SzOf(es); var zq = S.SzXY(es); var zL = rz ? S.SzLim(es) : new double[] { 3, 3 }; double mn = S.SzMin(es);
                tb.On = true; tb.Spin = sp; tb.Turn = !sp && !wl; tb.Rsz = rz; tb.Free = zf; tb.Sign = D.Truthy("sign") || (S.RowOf(D)?["texts"] != null);
                tb.Dir = HouseCreatures.DIRN[(int)Math.Round(m / 45, MidpointRounding.AwayFromZero) % 8] + (sp ? " " + Math.Round(shown, MidpointRounding.AwayFromZero) + "\u00b0" : "");
                tb.Deg = Math.Round(shown, MidpointRounding.AwayFromZero);
                tb.SzTxt = Math.Round(zv * 100, MidpointRounding.AwayFromZero) + "%"; tb.WTxt = Math.Round(zq[0] * 100, MidpointRounding.AwayFromZero) + "%"; tb.HTxt = Math.Round(zq[1] * 100, MidpointRounding.AwayFromZero) + "%";
                tb.DnOp = zv <= mn + 0.004 ? 0.45 : 1; tb.UpOp = zv >= Math.Min(zL[0], zL[1]) - 0.004 ? 0.45 : 1;
                tb.WDnOp = zq[0] <= mn + 0.004 ? 0.45 : 1; tb.WUpOp = zq[0] >= zL[0] - 0.004 ? 0.45 : 1; tb.HDnOp = zq[1] <= mn + 0.004 ? 0.45 : 1; tb.HUpOp = zq[1] >= zL[1] - 0.004 ? 0.45 : 1;
            }
            else if (_sim.Edit && _sim.ESel == "__light")
            {
                var lid = S.H.Obj("surf")?.Obj(cur)?.Str("light");
                string ln = lid != null && lid.StartsWith("rv_") ? S.D.Row(lid.Substring(3))?.Str("name") : lid != null ? S.D.SurfName(lid) : null;
                double lz = _sim.LzOf(cur);
                tb.On = true; tb.Lt = true; tb.Rsz = true; tb.SzTxt = Math.Round(lz * 100, MidpointRounding.AwayFromZero) + "%"; tb.DnOp = lz <= 0.5 ? 0.45 : 1; tb.UpOp = lz >= 2 ? 0.45 : 1;
                tb.LtName = string.IsNullOrEmpty(ln) ? "Ceiling light" : ln; tb.MidOp = S.H.Obj("lx")?[cur] != null ? 1 : 0.45;
            }
            if (!tb.On) return tb;
            // the row: padding 5 8 inside a 2.5 border, gap 7 (4 inside the size groups)
            double x = TbL + 2.5 + 8; bool firstEl = true;
            void Add(string id, double w) { if (!firstEl) x += 7; firstEl = false; tb.Els.Add((id, x, w)); x += w; }
            void Sub(string id, double w) { tb.Els.Add((id, x, w)); x += w; }
            if (tb.Turn) Add("dir", 82);
            Add("tb-confirm-placement", 36);
            if (tb.Spin) Add("slider", 136);
            if (tb.Turn) Add("tb-rotate", 36);
            if (tb.Rsz && !tb.Free) { Add("tb-make-smaller", 36); x += 4; Sub("sz", 50); x += 4; Sub("tb-make-bigger", 36); }
            if (tb.Free)
            {
                double lw = UiSvg.BoxWidth("W", LetterSt) + 2, lh = UiSvg.BoxWidth("H", LetterSt) + 2;
                Add("W", lw); x += 4; Sub("tb-width-smaller", 36); x += 4; Sub("wl", 50); x += 4; Sub("tb-width-bigger", 36);
                Add("H", lh); x += 4; Sub("tb-height-smaller", 36); x += 4; Sub("hl", 50); x += 4; Sub("tb-height-bigger", 36);
            }
            if (tb.Sign) Add("tb-write-on-the-sign", 36);
            if (tb.Lt) { Add("ltname", UiSvg.BoxWidth(tb.LtName, LabelSt) + 24); Add("tb-change-the-light", 36); Add("tb-move-the-light-back-to-the-middle", 36); }
            Add("tb-put-away-in-storage", 36);
            tb.W = x + 8 + 2.5 - TbL;
            return tb;
        }

        // ---- per frame ----
        Tb _tb; int _tbBumps; string _tbSel, _tbRoom;
        double _tbTop;     // the toolbar box's top (frame px) now
        public void Update(double now)
        {
            _used.Clear(); _now = now;
            var S = _sim.S; string cur = S.Cur;
            if (!_sim.Edit) { Hide(); _up = false; if (_stage != null) { LetGo(); _stage = null; } return; }
            if (_stage == null && Application.isPlaying && SquishSquad.App.PerfLab.StagedOpen) _stage = new PieceStage(_parent);
            bool open = _sim.ROpen != false;
            // ((2026-11-29) the toolbar's layout worked out again only after a change (Bump: a turn, a size, the light) or
            // for another selection or room, not every frame while Renovate is open)
            if (_tb == null || _tbBumps != _sim.Bumps || _tbSel != _sim.ESel || _tbRoom != cur) { _tb = Toolbar(); _tbBumps = _sim.Bumps; _tbSel = _sim.ESel; _tbRoom = cur; }
            bool tOpen = _tb.On && _sim.ROpen == false && _sim.TbC != _sim.ESel;
            double tbShift = tOpen ? Math.Max(0, Math.Min(330, 14 + _tb.W + 12 - 356)) : 0;
            _rvTy.Set(open ? 0 : 134, now); _rvTab.Set(_tb.On ? tbShift : 0, now); _rvRot.Set(open ? 180 : 0, now);
            double ty = _rvTy.At(now);
            // the Done and House shop buttons
            var d = R("done"); Fixed("done", d[0], d[1], O + 9, 0, 1, HeldShrink("done", d[0], d[1], d[2], d[3])); var sh = R("shop"); Fixed("shop", sh[0], sh[1], O + 9, 0, 1, HeldShrink("shop", sh[0], sh[1], sh[2], sh[3]));
            // the toolbox
            var tab = R("rv-tab"); double tx = tab[0] + _rvTab.At(now); var tk = HeldShrink("rv-tab", tx, tab[1] + ty, tab[2], tab[3]);   // (held: the tab and its arrow shrink about the tab's centre)
            Fixed("rv-tab", tx, tab[1] + ty, O + 2, 0, 1, tk);
            var ar = R("rv-arrow"); Fixed("rv-arrow", ar[0] + (tx - tab[0]), ar[1] + ty, O + 3, _rvRot.At(now), 1, tk);
            var box = R("rv-box"); Stretched("rv-box", box[0], box[1] + ty, 2 * HouseFrame.MX, O);
            var well = R("rv-well"); Stretched("rv-well", well[0], well[1] + ty, 2 * HouseFrame.MX, O + 1);
            int h = _sim.ESel == null ? 0 : _sim.ESel == "__light" ? 2 : 1;
            var lb = R($"label-{cur}-{h}") != null ? $"label-{cur}-{h}" : $"label-{cur}-0";
            if (R(lb) != null) { var lr = R(lb); Fixed(lb, lr[0], lr[1] + ty, O + 2); }
            var tabs = _E.Obj("tabs").Arr(cur); string ct = _sim.CurTab();
            if (tabs != null) foreach (List<object> t in tabs)
                {
                    string k = (string)t[0], id = $"tab-{k}{(cur == "beach" ? "-b" : "")}-{(k == ct ? "on" : "off")}";
                    var tr = R(id); double tX = (double)t[1] - HouseFrame.MX, tY = (double)t[2] + HouseFrame.MY + ty;
                    Fixed(id, tX, tY, k == ct ? O + 4 : O + 3, 0, 1, tr == null ? null : HeldShrink("tab:" + k, tX, tY, tr[2], tr[3]));
                }
            DrawTray(well[0], well[1] + ty, well[2], well[3]);
            DrawToolbar(now, tOpen, open);
            DrawLightHandle();
            DrawSign(now);
            foreach (var kv in _p) if (!_used.Contains(kv.Key)) kv.Value.Visible = false;
            // (2026-11-30) its pictures over a few frames (PieceStage): Renovate's come up together once they're drawn (one frame of
            // ~110 ms of the A15); a change after that shows a frame or two later
            bool drawn = _stage == null || _stage.Step();
            if (_up) return;
            if (drawn) { _up = true; return; }
            Hide();
        }
        PieceStage _stage; bool _up;
        /// <summary>Renovate is on and its pictures are up.</summary>
        public bool Up => _up;

        // closed with pictures still to draw: those pieces are made again the next time
        void LetGo()
        {
            List<string> gone = null;
            foreach (var kv in _p) if (kv.Value != null && kv.Value.Waiting) (gone ??= new List<string>()).Add(kv.Key);
            _stage.Drop();
            if (gone == null) return;
            foreach (var id in gone) { UnityEngine.Object.Destroy(_p[id].gameObject); _p.Remove(id); _drawn.Remove(id); _drawn.Remove(id + "+"); }
        }

        void Hide() { foreach (var p in _p.Values) p.Visible = false; }

        // ---- the tray: cards 78 x 72, gap 9, from 10 px in, 8 px down; scrolled; clipped to the well ----
        List<(string id, string name, string n, bool hasN, bool on, bool isPiece)> _tray;
        int _trayBumps; string _trayRoom, _trayTab, _trayKey;
        void DrawTray(double wx, double wy, double ww, double wh)
        {
            // (2026-11-29) the tray's cards (the owned pieces counted against the rooms', sorted) and their part of the key
            // made again only after a change (Bump: a piece out or away, a surface up, a tab) or in another room or tab,
            // not every frame while Renovate is open
            string tabNow = _sim.CurTab();
            if (_tray == null || _trayBumps != _sim.Bumps || _trayRoom != _sim.S.Cur || _trayTab != tabNow)
            {
                _tray = _sim.Tray(); _trayBumps = _sim.Bumps; _trayRoom = _sim.S.Cur; _trayTab = tabNow;
                var sb = new StringBuilder(); foreach (var c in _tray) sb.Append(c.id).Append(c.n).Append(c.on).Append('|'); _trayKey = sb.ToString();
            }
            _scrollMax = Math.Max(0, 10 + _tray.Count * 87 - 9 + 10 - ww);
            _scroll = Math.Max(0, Math.Min(_scrollMax, _scroll));
            string held = _held != null && _held.StartsWith("card:") ? _held.Substring(5) : null;   // (the held card is drawn shrunk)
            string key = _trayKey + "@" + Math.Round(_scroll) + "#" + tabNow + "^" + held;
            Drawn("tray", key, () =>
            {
                var s = new UiSvg((float)ww, (float)wh);
                string clip = s.NewId("tc");
                s.Def($"<clipPath id=\"{clip}\"><rect x=\"0\" y=\"0\" width=\"{N(ww)}\" height=\"{N(wh)}\" rx=\"10\"/></clipPath>");
                s.Open($"clip-path=\"url(#{clip})\"");
                if (_tray.Count == 0)
                {
                    string tab = _sim.CurTab(), lab = _sim.S.Cur == "beach" && HouseCreatures.BTABL.TryGetValue(tab, out var bl) ? bl : HouseCreatures.RTABL[tab];
                    string empty = tab == "furn" ? "Nothing left for this room. Get more in the Catalog." : "No " + lab.ToLowerInvariant() + " yet. Find some in the Catalog.";
                    var st = new TextStyle { Font = "Fredoka_600SemiBold", Size = 12.5f, Color = "#8a6a4a" };
                    s.Text(empty, 16, (float)(8 + (wh - 8 - UiSvg.LineBox(st)) / 2), st);
                }
                // (only the cards the well shows: each is its furniture's whole drawing, and the ones scrolled past its
                // clip were drawn too, on opening Renovate and again on every step of a drag, 2026-11-27)
                for (int i = 0; i < _tray.Count; i++)
                {
                    double cx = 10 + i * 87 - _scroll;
                    if (cx + 78 + 4 < 0 || cx - 4 > ww) continue;
                    Card(s, _tray[i], cx, 8, ((i * 37) % 5 - 2) * 0.7, i, _tray[i].id == held ? Shrink : 1);
                }
                s.Close();
                return s;
            }, wx, wy, O + 2);   // (over the well: both at O + 1 tied, and the A15 drew the opaque well over the cards, an empty-looking tray, 2026-11-27)
        }

        static string N(double v) => HouseGeo.N(Math.Round(v * 1000) / 1000);

        void Card(UiSvg s, (string id, string name, string n, bool hasN, bool on, bool isPiece) c, double x, double y, double rot, int i, double press = 1)
        {
            double W = 78, H = 72;
            s.Open($"transform=\"translate({N(x + W / 2)} {N(y + H / 2)}) rotate({N(rot)}){(press != 1 ? $" scale({N(press)})" : "")} translate({N(-W / 2)} {N(-H / 2)})\"");
            s.Box(0, 0, (float)W, (float)H, new BoxStyle { Background = c.on ? "#eef6df" : "#fff6e2", Radius = 6, Shadows = new[] { new Shadow("#6b4426", 0, 0, 0, 1.5f), new Shadow("rgba(107,68,38,0.35)", 0, 2.5f, 0, 1.5f) } });
            s.Box(35.5f, 3, 7, 7, new BoxStyle { Background = "#f1dcb4", Radius = 3.5f, Shadows = new[] { new Shadow("#b8862a", 0, 0, 0, 1.5f) } });
            // the picture: contained in 64 x 42 at (7, 10)
            var pic = CardPic(c);
            if (pic != null)
            {
                var svg = new RoomCompose().InlineImages(pic, 0);
                var pre = "c" + i + "_";
                svg = System.Text.RegularExpressions.Regex.Replace(svg, "\\bid=\"([^\"]+)\"", m => "id=\"" + pre + m.Groups[1].Value + "\"");
                svg = svg.Replace("url(#", "url(#" + pre).Replace("href=\"#", "href=\"#" + pre);
                var m0 = System.Text.RegularExpressions.Regex.Match(svg, "<svg\\b[^>]*>");
                var vb = System.Text.RegularExpressions.Regex.Match(m0.Value, "viewBox=\"([^\"]+)\"").Groups[1].Value;
                if (m0.Success) s.Raw($"<svg x=\"7\" y=\"10\" width=\"64\" height=\"42\" viewBox=\"{vb}\" preserveAspectRatio=\"xMidYMid meet\">" + svg.Substring(m0.Index + m0.Length));
            }
            var nst = new TextStyle { Font = "Fredoka_600SemiBold", Size = 10, Color = "#5b3418" };
            string name = c.name; while (name.Length > 1 && UiSvg.BoxWidth(name, nst) > 72) name = name.Substring(0, name.Length - 2) + "\u2026";
            float nw = UiSvg.BoxWidth(name, nst); s.Text(name, (float)(W - nw) / 2, (float)(H - 4 - UiSvg.LineBox(nst)), nst);
            if (c.hasN)
            {
                string sc = c.isPiece ? "#c4651f" : "#2f7a42";
                var bst = new TextStyle { Font = "Fredoka_700Bold", Size = 10.5f, Color = sc, LineHeight = 15 };
                float bw = UiSvg.BoxWidth(c.n, bst) + 10 + 4, bh = 15 + 4;
                s.Open($"transform=\"translate({N(W + 6 - bw / 2)} {N(-7 + bh / 2)}) rotate(9) translate({N(-bw / 2)} {N(-bh / 2)})\"");
                s.Box(0, 0, bw, bh, new BoxStyle { Background = "#fff6e2", Radius = 4, BorderWidth = 2, BorderColor = sc });
                s.Text(c.n, 7, 2, bst);
                s.Close();
            }
            s.Close();
        }

        readonly Dictionary<string, string> _cardPic = new Dictionary<string, string>();
        string CardPic((string id, string name, string n, bool hasN, bool on, bool isPiece) c)
        {
            if (_cardPic.TryGetValue(c.id, out var p)) return p;
            var S = _sim.S; string rid = c.isPiece ? S.D.CatOf(c.id)?.Str("reno") : c.id.StartsWith("stock_") ? null : c.id;
            string svg = null;
            if (rid != null)
            {
                var v = S.D.Variants.Obj(rid + "|||-30") ?? HouseDraw.Variant(rid, null, "", null, S.Cur);
                var name = v?.Str("whole"); if (!string.IsNullOrEmpty(name)) svg = Pic?.Invoke(name);
            }
            _cardPic[c.id] = svg;
            return svg;
        }

        // ---- the toolbar ----
        void DrawToolbar(double now, bool tOpen, bool rvOpen)
        {
            var tb = _tb;
            _tbBot.Set(tOpen ? 6 : (rvOpen ? 140 : 6), now); _tbCh.Set(tOpen ? 64 : 0, now); _tbRot.Set(tOpen ? 180 : 0, now);
            if (!tb.On) return;
            double line = Bottom - _tbBot.At(now), ch = _tbCh.At(now);
            // the tab (margin-left 44) sits on the clip box; the box shows while the clip box has any height
            var t = R("tb-tab"); double tabY = line - ch - t[3] + 2.5; var tk = HeldShrink("tb-tab", TbL + 44, tabY, t[2], t[3]);   // (held: the tab and its arrow shrink about the tab's centre)
            Fixed("tb-tab", TbL + 44, tabY, O + 21, 0, 1, tk); var ta = R("tb-arrow"); Fixed("tb-arrow", TbL + 44 + (t[2] - ta[2]) / 2, tabY + (t[3] - 2.5 - ta[3]) / 2, O + 22, _tbRot.At(now), 1, tk);
            if (ch < 1) { _tbTop = -1e9; return; }
            double top = line - ch; _tbTop = top;
            double bw = tb.W, bh = 51;
            Drawn("tb-box", "box" + Math.Round(bw * 10), () =>
            {
                var s = new UiSvg((float)bw, (float)bh);
                s.Box(0, 0, (float)bw, (float)bh, new BoxStyle { Gradient = new[] { "#ffe9a0", "#e2b14a", "#b8862a" }, GradientStops = new[] { 0f, 0.55f, 1f }, Radius = 12, BorderWidth = 2.5f, BorderColor = "#6b4426", Shadows = new[] { new Shadow("#6b4426", 0, 3, 0), new Shadow("rgba(60,30,10,0.3)", 0, 8, 14) } });
                // the inset top light (box-shadow: inset 0 1.5px 0 rgba(255,255,255,.6)): the padding box (radius 12 - 2.5)
                // less itself moved down 1.5 px, a band along the top that follows the rounded corners down
                string RR(double x, double y, double w, double h, double r) { string N(double v) => HouseGeo.N(Math.Round(v * 100) / 100); return $"M{N(x + r)} {N(y)}H{N(x + w - r)}A{N(r)} {N(r)} 0 0 1 {N(x + w)} {N(y + r)}V{N(y + h - r)}A{N(r)} {N(r)} 0 0 1 {N(x + w - r)} {N(y + h)}H{N(x + r)}A{N(r)} {N(r)} 0 0 1 {N(x)} {N(y + h - r)}V{N(y + r)}A{N(r)} {N(r)} 0 0 1 {N(x + r)} {N(y)}Z"; }
                double px0 = 2.5, pw = bw - 5, ph = bh - 5, pr = 12 - 2.5;
                s.Raw($"<defs><clipPath id=\"tbin\"><path d=\"{RR(px0, px0, pw, ph, pr)}\"/></clipPath></defs><path clip-path=\"url(#tbin)\" fill-rule=\"evenodd\" fill=\"#ffffff\" fill-opacity=\"0.6\" d=\"M{HouseGeo.N(px0)} 0H{HouseGeo.N(px0 + pw)}V{HouseGeo.N(bh)}H{HouseGeo.N(px0)}Z{RR(px0, px0 + 1.5, pw, ph, pr)}\"/>");
                return s;
            }, TbL, top, O + 20);
            double y0 = top + 2.5 + 5;
            foreach (var (id, x, w) in tb.Els)
            {
                switch (id)
                {
                    case "dir": Label("tb-dir", tb.Dir, x, y0, 82); break;
                    case "sz": Label("tb-sz", tb.SzTxt, x, y0, 50); break;
                    case "wl": Label("tb-wl", tb.WTxt, x, y0, 50); break;
                    case "hl": Label("tb-hl", tb.HTxt, x, y0, 50); break;
                    case "ltname": Label("tb-ltname", tb.LtName, x, y0, w); break;
                    case "W": case "H": Drawn("tb-" + id, id, () => { var s = new UiSvg((float)w, 36); s.Text(id, 0, (36 - UiSvg.LineBox(LetterSt)) / 2, LetterSt); return s; }, x, y0, O + 23); break;
                    case "slider": Slider(x, y0, tb.Deg); break;
                    default:
                        double op = id == "tb-make-smaller" ? tb.DnOp : id == "tb-make-bigger" ? tb.UpOp : id == "tb-width-smaller" ? tb.WDnOp : id == "tb-width-bigger" ? tb.WUpOp : id == "tb-height-smaller" ? tb.HDnOp : id == "tb-height-bigger" ? tb.HUpOp : id == "tb-move-the-light-back-to-the-middle" ? tb.MidOp : 1;
                        var er = R(id); Fixed(id, x, y0, O + 23, 0, (float)op, er == null ? null : HeldShrink("el:" + id, x, y0, er[2], er[3])); break;
                }
            }
        }

        void Label(string id, string text, double x, double y, double w)
        {
            Drawn(id, text + "|" + w, () =>
            {
                var s = new UiSvg((float)w, 36);
                s.Box(0, 0, (float)w, 36, new BoxStyle { Background = "#fff6e2", Radius = 9, BorderWidth = 2, BorderColor = "#6b4426", Shadows = new[] { new Shadow("#6b4426", 0, 2, 0) } });
                float tw = UiSvg.BoxWidth(text, LabelSt); s.Text(text, (float)(w - tw) / 2, (36 - UiSvg.LineBox(LabelSt)) / 2, LabelSt);
                return s;
            }, x, y, O + 23);
        }

        double _slX = -1e9;
        void Slider(double x, double y, double deg)
        {
            _slX = x;
            double fillW = Math.Round(Math.Max(10, deg / 360 * 116 + 6) * 10) / 10, kx = Math.Round((10 + deg / 360 * 116) * 10) / 10;
            Drawn("tb-track", "t" + fillW, () =>
            {
                var s = new UiSvg(136, 36);
                s.Box(10, 13, 116, 10, new BoxStyle { Background = "#fff6e2", Radius = 5, BorderWidth = 2, BorderColor = "#6b4426", Shadows = new[] { new Shadow("#6b4426", 0, 2, 0) } });
                s.Box(10, 13, (float)fillW, 10, new BoxStyle { Gradient = new[] { "#f3cc98", "#d39a5e", "#ad723c" }, GradientStops = new[] { 0f, 0.6f, 1f }, Radius = 5, BorderWidth = 2, BorderColor = "#6b4426" });
                for (int i = 0; i < 5; i++) s.Box(10 + i * (116 - 2) / 4f, 26, 2, i % 2 == 0 ? 5 : 4, new BoxStyle { Background = "#6b4426", Radius = 1, Opacity = i % 2 == 0 ? 1 : 0.6f });
                return s;
            }, x, y, O + 23);
            Fixed("tb-knob", x + kx - 13, y + 5, O + 24);
        }

        // ---- the ceiling light's handle (z-index 880 in the room box: scaled with the camera) ----
        double _camK = 1;
        public void SetCamera(double k) => _camK = k;
        // The ceiling light highlighted all the while Renovate is open, as the room's pieces are (room-template.html's f.hl:
        // #ffd66b, filled at .16, .34 once picked, a 3.5 edge dashed 9 6), so it reads as one more piece to put away (the
        // user, 2026-12-12: "when pressing renovate, the default lamp in the ceiling isn't highlighted in most of the rooms
        // as a removal item and it should be"; it showed only once picked, as a white dashed box). Its box and keys worked
        // out again only after a change (Bump: moved, sized, swapped, put away) or in another room, not every frame.
        (bool on, double x, double w, double h) _lh; int _lhBumps = -1; string _lhRoom, _lhKey, _lhKeySel;
        void DrawLightHandle()
        {
            if (_lhBumps != _sim.Bumps || _lhRoom != _sim.S.Cur)
            {
                _lh = new RoomModel(_sim.S).LightHandle(_sim.S.Cur, _sim.Edit); _lhBumps = _sim.Bumps; _lhRoom = _sim.S.Cur;
                _lhKey = N(_lh.w) + "|" + N(_lh.h); _lhKeySel = _lhKey + "|sel";
            }
            var lh = _lh;
            if (!lh.on) return;
            double w = lh.w;
            var p = Drawn("lh", _sim.ESel == "__light" ? _lhKeySel : _lhKey, _lhSvg ??= LightSvg, 0, 0, 2000 + 880 * 4);   // (one delegate, kept: none made a frame)
            var f = HouseCamera.ToFrame(lh.x - w / 2, -6, _camK);
            p.Transform = Frame * Affine.Translate(f.x, f.y) * Affine.ScaleBy(_camK, _camK);
        }
        Func<UiSvg> _lhSvg;
        UiSvg LightSvg()
        {
            double w = _lh.w, hh = _lh.h; var s = new UiSvg((float)w, (float)hh);
            s.Raw("<rect x=\"1.75\" y=\"1.75\" width=\"" + N(w - 3.5) + "\" height=\"" + N(hh - 3.5) + "\" rx=\"22.25\" fill=\"#ffd66b\" fill-opacity=\"" + (_sim.ESel == "__light" ? "0.34" : "0.16") + "\" stroke=\"#ffd66b\" stroke-width=\"3.5\" stroke-dasharray=\"9 6\"/>");
            return s;
        }
        /// <summary>Whether a room point (box px) is on the light's handle.</summary>
        public bool OnLight(double bx, double by)
        {
            var lh = new RoomModel(_sim.S).LightHandle(_sim.S.Cur, _sim.Edit);
            return lh.on && bx >= lh.x - lh.w / 2 && bx <= lh.x + lh.w / 2 && by >= -6 && by <= -6 + lh.h;
        }

        // ---- taps and drags (frame px) ----
        /// <summary>What a press at a frame point lands on: "ui" (handled on release by Tap), "slider", "tray", or null (the room).</summary>
        public string Press(double fx, double fy, double now)
        {
            if (!_sim.Edit) return null;
            bool In(double[] r, double dy = 0) => r != null && fx >= r[0] && fx <= r[0] + r[2] && fy >= r[1] + dy && fy <= r[1] + dy + r[3];
            if (SignHit(fx, fy) != null) return "ui";
            if (In(R("done")) || In(R("shop"))) return "ui";
            double ty = _rvTy.At(now);
            var tab = R("rv-tab"); if (tab != null && fx >= tab[0] + _rvTab.At(now) && fx <= tab[0] + _rvTab.At(now) + tab[2] && fy >= tab[1] + ty && fy <= tab[1] + ty + tab[3]) return "ui";
            var tabs = _E.Obj("tabs").Arr(_sim.S.Cur);
            if (tabs != null) foreach (List<object> t in tabs) { double x = (double)t[1] - HouseFrame.MX, y = (double)t[2] + HouseFrame.MY + ty, w = (double)t[3]; if (fx >= x && fx <= x + w && fy >= y && fy <= y + 29) return "ui"; }
            if (In(R("rv-well"), ty)) return "tray";
            if (In(R("rv-box"), ty)) return "ui";
            if (_tb != null && _tb.On)
            {
                var t = R("tb-tab"); double line = Bottom - _tbBot.At(now), ch = _tbCh.At(now), tabY = line - ch - t[3] + 2.5;
                if (fx >= TbL + 44 && fx <= TbL + 44 + t[2] && fy >= tabY && fy <= tabY + t[3]) return "ui";
                if (_tbTop > -1e8 && fy >= _tbTop && fy <= _tbTop + 51 && fx >= TbL && fx <= TbL + _tb.W)
                    return _slX > -1e8 && _tb.Spin && fx >= _slX && fx <= _slX + 136 ? "slider" : "ui";
            }
            return null;
        }

        // what a tap at a frame point acts on, in Tap's order: "done", "shop", "rv-tab" (the toolbox's tab), "tab:<key>" (a
        // category tab), "tb-tab" (the toolbar's tab), "el:<id>" (the first toolbar element across fx: a label does nothing), or null
        string UiHit(double fx, double fy, double now)
        {
            bool In(double[] r) => r != null && fx >= r[0] && fx <= r[0] + r[2] && fy >= r[1] && fy <= r[1] + r[3];
            var sg = SignHit(fx, fy); if (sg != null) return sg;
            if (In(R("done"))) return "done";
            if (In(R("shop"))) return "shop";
            double ty = _rvTy.At(now);
            var tab = R("rv-tab"); double tx = tab[0] + _rvTab.At(now);
            if (fx >= tx && fx <= tx + tab[2] && fy >= tab[1] + ty && fy <= tab[1] + ty + tab[3]) return "rv-tab";
            var tabs = _E.Obj("tabs").Arr(_sim.S.Cur);
            if (tabs != null) foreach (List<object> t in tabs) { double x = (double)t[1] - HouseFrame.MX, y = (double)t[2] + HouseFrame.MY + ty, w = (double)t[3]; if (fx >= x && fx <= x + w && fy >= y && fy <= y + 29) return "tab:" + (string)t[0]; }
            if (_tb == null || !_tb.On) return null;
            var tt = R("tb-tab"); double line = Bottom - _tbBot.At(now), ch = _tbCh.At(now), tabY = line - ch - tt[3] + 2.5;
            if (fx >= TbL + 44 && fx <= TbL + 44 + tt[2] && fy >= tabY && fy <= tabY + tt[3]) return "tb-tab";
            if (_tbTop < -1e8 || fy < _tbTop || fy > _tbTop + 51) return null;
            foreach (var (id, x, w) in _tb.Els) if (fx >= x && fx <= x + w) return "el:" + id;
            return null;
        }

        /// <summary>A tap (press and release on the UI): the button under it does its thing.</summary>
        public void Tap(double fx, double fy, double now)
        {
            string hit = UiHit(fx, fy, now);
            if (hit == null) return;
            if (hit.StartsWith("sg"))
            {
                if (hit == "sg-input") StartTyping();
                else if (hit == "sg-done") { StopTyping(); _sim.SignDone(); }
                else if (hit.StartsWith("sg-pre:")) { var ed = _sim.Sign(); int i = int.Parse(hit.Substring(7)); if (ed != null && i < ed.Presets.Count) { _sim.SignSet(ed.Presets[i]); if (_kb != null) _kb.text = ed.Presets[i]; } }
                return;   // (the panel's own background does nothing)
            }
            if (hit == "done") { StopTyping(); _sim.DoneEdit(now); return; }
            if (hit == "shop") { _sim.OpenCat(); return; }
            if (hit == "rv-tab") { bool open = _sim.ROpen != false; _sim.ROpen = !open; _sim.Bumped(); return; }
            if (hit.StartsWith("tab:")) { _sim.RTab = hit.Substring(4); _sim.ROpen = true; _scroll = 0; _sim.Bumped(); return; }
            if (hit == "tb-tab") { bool tOpen = _sim.ROpen == false && _sim.TbC != _sim.ESel; if (tOpen) _sim.TbC = _sim.ESel; else { _sim.TbC = null; _sim.ROpen = false; } _sim.Bumped(); return; }
            switch (hit.Substring(3))
            {
                case "tb-confirm-placement": _sim.ESel = null; _sim.TxE = null; StopTyping(); _sim.Bumped(); break;
                case "tb-rotate": _sim.EditRot(now); break;
                case "tb-make-smaller": if (_tb.Lt) _sim.LightSize(-1); else _sim.EditSize(-1); break;
                case "tb-make-bigger": if (_tb.Lt) _sim.LightSize(1); else _sim.EditSize(1); break;
                case "tb-width-smaller": _sim.EditSize(-1, "sw"); break;
                case "tb-width-bigger": _sim.EditSize(1, "sw"); break;
                case "tb-height-smaller": _sim.EditSize(-1, "sh"); break;
                case "tb-height-bigger": _sim.EditSize(1, "sh"); break;
                case "tb-write-on-the-sign": _sim.SignToggle(); if (_sim.TxE == null) StopTyping(); break;
                case "tb-change-the-light": _sim.RTab = "light"; _sim.ROpen = true; _sim.Bumped(); break;
                case "tb-move-the-light-back-to-the-middle": _sim.LightMid(); break;
                case "tb-put-away-in-storage": _sim.TxE = null; StopTyping(); if (_tb.Lt) _sim.LightStore(); else _sim.EditStore(now); break;
            }
        }

        // ---- the sign editor (House/SignPanel.cs: the page's sgx panel) ----
        static double SgX => SignPanel.X;
        const double SgW = SignPanel.W, SgY = SignPanel.Y;
        List<(string id, double x, double y, double w, double h)> _sgEls = new List<(string, double, double, double, double)>();
        double _sgH = -1;
        bool _typing; TouchScreenKeyboard _kb;

        void DrawSign(double now)
        {
            var ed = _sim.Sign();
            if (ed == null) { _sgH = -1; if (_typing) StopTyping(); return; }
            // what was typed since the last frame
            if (_typing)
            {
                if (_kb != null)
                {
                    if (_kb.text != ed.Val) { _sim.SignSet(_kb.text); ed = _sim.Sign(); if (ed == null) return; }
                    if (_kb.status != TouchScreenKeyboard.Status.Visible) StopTyping();
                }
                else
                {
                    string v = ed.Val;
                    foreach (char c in Input.inputString)
                    {
                        if (c == '\b') { if (v.Length > 0) v = v.Substring(0, v.Length - 1); }
                        else if (c == '\n' || c == '\r') { StopTyping(); break; }
                        else if (!char.IsControl(c)) v += c;
                    }
                    if (v != ed.Val) { _sim.SignSet(v); ed = _sim.Sign(); if (ed == null) return; }
                }
            }
            (_sgEls, _sgH) = SignPanel.Layout(ed);
            bool caret = _typing && _kb == null && ((long)(now / 530)) % 2 == 0;
            string held = _held != null && _held.StartsWith("sg") ? _held : null;
            var key = ed.Val + "|" + ed.Style + "|" + string.Join("/", ed.Presets) + "|" + caret + "|" + held + "|" + _typing;
            var p = Drawn("sign", key, () => SignPanel.Draw(ed, _typing, caret, held), SgX, SgY, O + 40);
            // tilted -1° about its centre
            p.Transform = Frame * Affine.Translate(SgX + SgW / 2, SgY + _sgH / 2) * Affine.Rotate(-1) * Affine.Translate(-SgW / 2, -_sgH / 2);
        }

        // what a point (frame px) on the panel is: "sg-input", "sg-pre:<i>", "sg-done", "sg" (the panel), or null
        string SignHit(double fx, double fy)
        {
            if (_sgH < 0 || _sim.Sign() == null) return null;
            double x = fx - SgX, y = fy - SgY;
            if (x < -3 || x > SgW + 3 || y < -3 || y > _sgH + 3) return null;
            foreach (var (id, ex, ey, w, h) in _sgEls) if (x >= ex - 2 && x <= ex + w + 2 && y >= ey - 2 && y <= ey + h + 2) return id;
            return "sg";
        }

        void StartTyping()
        {
            var ed = _sim.Sign(); if (ed == null) return;
            _typing = true;
            if (TouchScreenKeyboard.isSupported)
            {
                _kb = TouchScreenKeyboard.Open(ed.Val, TouchScreenKeyboardType.Default, false, false, false, false, "Type a message", ed.Max);
                if (_kb != null) _kb.characterLimit = ed.Max;
            }
        }
        void StopTyping() { _typing = false; if (_kb != null) { _kb.active = false; _kb = null; } }

        // ---- held controls (like the menu's Level crest): the held one is drawn shrunk to 92 % about its centre ----
        string _down, _held;   // the control the press began on (UiHit's id, or "card:<tray id>"); it while the finger is still on it
        double _now;
        // a held control placed at frame (x, y), w x h: shrunk to 92 % about its centre (like the menu's Level crest), or null
        const double Shrink = 0.92;
        Affine? HeldShrink(string id, double x, double y, double w, double h)
        {
            if (_held != id) return null;
            double cx = x + w / 2, cy = y + h / 2;
            return Affine.Translate(cx, cy) * Affine.ScaleBy(Shrink, Shrink) * Affine.Translate(-cx, -cy);
        }
        // the control Tap or TrayTap would act on for a press at a frame point (through Press: the UI or the tray)
        string HeldAt(double fx, double fy, double now)
        {
            switch (Press(fx, fy, now))
            {
                case "ui": return UiHit(fx, fy, now);
                case "tray": { int i = TrayIndex(fx); return i < 0 ? null : "card:" + _tray[i].id; }
                default: return null;
            }
        }
        /// <summary>A press began at (fx, fy) (frame px: the same coordinates Tap / TrayTap get) on the edit UI or the tray: the control under it (the one Tap or TrayTap would act on) is held.</summary>
        public void PressDown(double fx, double fy, double now) { _now = now; _down = _held = HeldAt(fx, fy, now); }
        /// <summary>The finger moved: the control is drawn held only while the finger is still on it.</summary>
        public void PressMove(double fx, double fy) { if (_down == null) return; _held = HeldAt(fx, fy, _now) == _down ? _down : null; }
        /// <summary>Released or cancelled (a drag): nothing is held.</summary>
        public void PressUp() { _down = _held = null; }

        /// <summary>The rotation slider pressed or dragged at frame x (slDown's at()).</summary>
        public void SliderAt(double fx, double now) { var it = _sim.ESelItem; if (it == null || _slX < -1e8) return; _sim.RotSet(it, (fx - _slX - 10) / 116 * 360, now); }

        /// <summary>The tray dragged by dx frame px (its scroll), or tapped at frame x: the card under it.</summary>
        public void TrayScroll(double dx) { _scroll = Math.Max(0, Math.Min(_scrollMax, _scroll - dx)); }
        public void TrayTap(double fx) { int i = TrayIndex(fx); if (i >= 0) _sim.TrayGo(_tray[i].id); }
        // the tray card at frame x (cards 78 wide, 87 apart, from 10 px in, scrolled), or -1 (a gap, past the last)
        int TrayIndex(double fx)
        {
            var well = R("rv-well"); double x = fx - well[0] - 10 + _scroll; if (x < 0 || _tray == null) return -1;
            int i = (int)Math.Floor(x / 87); if (i >= _tray.Count || x - i * 87 > 78) return -1;
            return i;
        }

        public void Destroy() { foreach (var p in _p.Values) if (p != null) Object.Destroy(p.gameObject); _p.Clear(); }
    }
}
