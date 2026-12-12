// The Catalog's UI (HOUSE_PORT_PLAN.md stage 7), as Squad House v6.dc.html draws it while state.shop: the dimmed house,
// the room's tab, the header (House level, the coins, close), the open book with the room's header, the level range,
// 2 + 2 cards (picture, level badge, name in up to two balanced lines, price and coin, BUY / OWNED / IN USE / LV n; the
// page's 6 + 6, the user, 2026-12-12: fewer and bigger), the category buttons (bigger, 2026-12-12), the paging and the
// page turning over (2026-12-12); and a card's detail (its picture, what it does and its secret, level, name, room
// and slot, note, what you own, Buy · price, Place it / Put it up). The fixed pieces are the page's own
// (tools/unity/house/export-catalog.mjs); the rest is drawn here from the page's styles. Logic: House/HouseShop.cs.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using SquishSquad.Ui;
using SquishSquad.Vector;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SquishSquad.House.View
{
    public sealed class HouseShopView
    {
        readonly HouseCreatures _sim;
        readonly Transform _parent;
        readonly float _k;
        readonly JObj _E;
        readonly Dictionary<string, UiPiece> _p = new Dictionary<string, UiPiece>();
        readonly Dictionary<string, string> _drawn = new Dictionary<string, string>();
        readonly HashSet<string> _used = new HashSet<string>();
        public Func<string, string> Pic;
        const int O = 32000;
        // (over a turning page, O + 4..7: the page's heading, the level range, the category buttons and the paging)
        const int OTop = O + 8;
        static readonly string[] BRASS = { "#ffe9a0", "#e2b14a", "#b8862a" }, GREYB = { "#e2dacd", "#bdb2a2" }, GREENB = { "#b6dc96", "#86bd68", "#679f4c" };
        static readonly float[] BRASS_AT = { 0, 0.6f, 1 }, GREENB_AT = { 0, 0.55f, 1 };

        public HouseShopView(Transform parent, HouseCreatures sim, float screenK, string shopJson)
        {
            _parent = parent; _sim = sim; _k = screenK; _E = (JObj)HouseJson.Parse(shopJson);
        }

        Affine Frame => Affine.ScaleBy(_k / UiPiece.PxPerDp, _k / UiPiece.PxPerDp);
        double[] R(string id) { var a = _E.Obj("pieces").Arr(id); return a == null ? null : new[] { (double)a[0], (double)a[1], (double)a[2], (double)a[3] }; }

        UiPiece Fixed(string id, double x, double y, int order, Affine? around = null)
        {
            var r = R(id); if (r == null) return null;
            if (!_p.TryGetValue(id, out var p)) { p = UiPiece.Create(_parent, "shop " + id, order); p.SetSvg(HouseRoomView.Res("shop/" + id), (float)r[2], (float)r[3], 16); _p[id] = p; }
            p.Visible = true; p.Opacity = 1; p.Order = order;
            p.Transform = Frame * (around ?? Affine.Identity) * Affine.Translate(x, y); _used.Add(id);
            return p;
        }
        UiPiece Drawn(string id, string key, Func<UiSvg> draw, double x, double y, int order, Affine? around = null)
        {
            if (!_p.TryGetValue(id, out var p)) { p = UiPiece.Create(_parent, "shop " + id, order); p.Visible = false; _p[id] = p; }
            if (!_drawn.TryGetValue(id, out var k0) || k0 != key)
            {
                long pd = SquishSquad.App.PerfLog.Mark();
                var s = draw();
                SquishSquad.App.PerfLog.Add("shop: piece markup", pd);
                p.SetSvg(s.Markup, s.W, s.H, 18); _drawn[id] = key;
            }
            p.Visible = true; p.Opacity = 1; p.Order = order; p.Transform = Frame * (around ?? Affine.Identity) * Affine.Translate(x, y); _used.Add(id);
            return p;
        }

        // ---- opening at once (2026-11-27: the Catalog's first frame drew the book and all 12 cards, each card its
        // furniture's whole drawing (50-150 ms of the A15's CPU each), and the house froze for 2 s before it showed).
        // Now the book, header, tabs and paging come the frame it opens, then one card a frame, each fading in.
        bool _cardDrawn, _wasOn; double _now;

        // a dim over the whole frame: one colour on a 1 x 1 texture (as an SVG it went through a whole-screen 4x MSAA
        // target: ~70 ms of the A15's GPU as the Catalog opened)
        void Dim(string id, string css, int order)
        {
            if (!_p.TryGetValue(id, out var p)) { p = UiPiece.Create(_parent, "shop " + id, order); _p[id] = p; }
            float w = (float)(852 + 2 * HouseFrame.MX), h = (float)(393 + 2 * HouseFrame.MY); string key = css + w + "x" + h;
            if (!_drawn.TryGetValue(id, out var k0) || k0 != key) { p.SetColor(css, w, h); _drawn[id] = key; }
            p.Visible = true; p.Opacity = 1; p.Order = order; p.Transform = Frame * Affine.Translate(-HouseFrame.MX, -HouseFrame.MY); _used.Add(id);
        }

        static string N(double v) => HouseGeo.N(Math.Round(v * 1000) / 1000);
        static TextStyle T(string font, float size, string color, float lh = 0, float ls = 0, Shadow[] sh = null) => new TextStyle { Font = font, Size = size, Color = color, LineHeight = lh, LetterSpacing = ls, Shadows = sh };

        // ---- text: wrapped to a width (greedy), or balanced over its lines (text-wrap: balance) ----
        public static List<string> Wrap(string text, TextStyle st, double width, bool balance = false)
        {
            var words = (text ?? "").Split(' '); var lines = new List<string>(); string cur = "";
            foreach (var w in words) { var t = cur == "" ? w : cur + " " + w; if (cur != "" && UiSvg.BoxWidth(t, st) > width) { lines.Add(cur); cur = w; } else cur = t; }
            if (cur != "") lines.Add(cur);
            if (!balance || lines.Count < 2) return lines;
            // balance: the narrowest width that still gives the same number of lines
            double lo = 0, hi = width;
            for (int i = 0; i < 14; i++) { double mid = (lo + hi) / 2; if (Wrap(text, st, mid).Count <= lines.Count) hi = mid; else lo = mid; }
            return Wrap(text, st, hi + 0.01);
        }
        static float LineH(TextStyle st) => st.LineHeight > 0 ? st.LineHeight : UiSvg.LineBox(st);
        static void Lines(UiSvg s, List<string> lines, double x, double top, double w, TextStyle st, double align)
        {
            float lh = LineH(st);
            for (int i = 0; i < lines.Count; i++) { float tw = UiSvg.BoxWidth(lines[i], st); s.Text(lines[i], (float)(x + (w - tw) * align), (float)(top + i * lh), st); }
        }

        // a picture (a row's drawing) contained in a box; align 1: at the bottom
        static int _picN;
        string PicInBox(string rowId, double x, double y, double w, double h, string par)
        {
            long perf = SquishSquad.App.PerfLog.Mark();
            try { return PicInBoxHere(rowId, x, y, w, h, par); } finally { SquishSquad.App.PerfLog.Add("shop: card picture markup", perf); }
        }
        string PicInBoxHere(string rowId, double x, double y, double w, double h, string par)
        {
            long pv = SquishSquad.App.PerfLog.Mark();
            var S = _sim.S; var v = S.D.Variants.Obj(rowId + "|||-30") ?? HouseDraw.Variant(rowId, null, "", null, S.Cur);
            SquishSquad.App.PerfLog.Add("shop: card variant", pv);
            var name = v?.Str("whole"); var svg = string.IsNullOrEmpty(name) ? null : Pic?.Invoke(name);
            if (svg == null) return "";
            svg = new RoomCompose().InlineImages(svg, 0);
            var pre = "s" + (_picN++) + "_";
            svg = Regex.Replace(svg, "\\bid=\"([^\"]+)\"", m => "id=\"" + pre + m.Groups[1].Value + "\"").Replace("url(#", "url(#" + pre).Replace("href=\"#", "href=\"#" + pre);
            var m0 = Regex.Match(svg, "<svg\\b[^>]*>"); if (!m0.Success) return "";
            var vb = Regex.Match(m0.Value, "viewBox=\"([^\"]+)\"").Groups[1].Value;
            return $"<svg x=\"{N(x)}\" y=\"{N(y)}\" width=\"{N(w)}\" height=\"{N(h)}\" viewBox=\"{vb}\" preserveAspectRatio=\"{par}\">" + svg.Substring(m0.Index + m0.Length);
        }

        // ---- per frame ----
        List<(string id, double x, double y, double w, double h, string act)> _hits = new List<(string, double, double, double, double, string)>();
        public bool On => _sim.Shop;

        // ---- the press (the menu's Level crest): the control a press began on shrinks to 92 % about its centre while
        // the finger is on it. A control is its hit's "id|act" (the hits are rebuilt each Update; the key stays the same).
        // Its hit rect never changes, so Tap is unchanged.
        const double Shrink = 0.92;
        string _held; bool _heldOn;
        bool Held(string key) => _heldOn && _held == key;
        // a held control placed at (x, y), w x h (frame px): scaled about its centre, under `around`
        Affine? Press(string key, double x, double y, double w, double h, Affine? around = null)
        {
            if (!Held(key)) return around;
            double cx = x + w / 2, cy = y + h / 2;
            return (around ?? Affine.Identity) * Affine.Translate(cx, cy) * Affine.ScaleBy(Shrink, Shrink) * Affine.Translate(-cx, -cy);
        }
        // the same inside a drawn picture: a <g>'s attributes scaling what it holds about (cx, cy)
        static string PressG(double cx, double cy) => $"transform=\"translate({N(cx)} {N(cy)}) scale({N(Shrink)}) translate({N(-cx)} {N(-cy)})\"";
        static bool IsDet(string id) => id == "dclose" || id == "buy" || id == "place" || id == "dcard" || id == "dout";
        // the control a tap at (fx, fy) would act on (Tap's walk), or null (the detail card's body, outside it)
        string Under(double fx, double fy)
        {
            var detOpen = _sim.Det != null;
            foreach (var h in _hits)
            {
                if (detOpen != IsDet(h.id)) continue;
                if (fx < h.x || fx > h.x + h.w || fy < h.y || fy > h.y + h.h) continue;
                return h.id == "dcard" || h.id == "dout" ? null : h.id + "|" + h.act;
            }
            return null;
        }
        /// <summary>A press began at (fx, fy) (frame px: the same coordinates Tap gets): the control under it (the one Tap would act on) is held.</summary>
        public void PressDown(double fx, double fy, double now) { _held = Under(fx, fy); _heldOn = _held != null; }
        /// <summary>The finger moved: the control is drawn held only while the finger is still on it.</summary>
        public void PressMove(double fx, double fy) { if (_held != null) _heldOn = Under(fx, fy) == _held; }
        /// <summary>Released or cancelled (a drag): nothing is held.</summary>
        public void PressUp() { _held = null; _heldOn = false; }

        (List<ShopCard> cards, int pi, int np, List<(string id, string label, bool on, bool any)> cats, string tierTxt, bool open, string prevC, string nextC) _rc;
        bool _rcOk; int _rcBumps, _rcPg, _rcLv; string _rcRm, _rcCt, _rcSpread;
        public void Update(double now)
        {
            _used.Clear(); _hits.Clear();
            if (!_sim.Shop) { foreach (var p in _p.Values) p.Visible = false; HideCards(); _wasOn = false; _rcOk = false; return; }
            // (the frame the Catalog opens draws no card: the book shows at once; the cards follow, one a frame)
            _now = now; _cardDrawn = !_wasOn; bool opening = !_wasOn; _wasOn = true;
            // (2026-11-29) the cards' model (the room's rows found, sorted, each card's texts) made again only after a change
            // (Bump: a buy, a category, a page) or for another room, category, page or level, not every frame
            var S = _sim.S; string rm = _sim.CRm ?? "LIV";
            if (!_rcOk || _rcBumps != _sim.Bumps || _rcRm != _sim.CRm || _rcCt != _sim.CCt || _rcPg != _sim.CPg || _rcLv != S.Level)
            { _rc = _sim.Rc(); _rcOk = true; _rcBumps = _sim.Bumps; _rcRm = _sim.CRm; _rcCt = _sim.CCt; _rcPg = _sim.CPg; _rcLv = S.Level; _rcSpread = rm + "|" + _sim.CurCat() + "|" + _rc.pi; }
            var v = _rc;
            // another spread: the arrows turn the page over (2026-12-12); a category, another room or the Catalog opening
            // just shows it
            if (_rcSpread != _spread)
            {
                if (_spread != null && !opening && _tapDir != 0) StartTurn(_tapDir, now); else EndTurn();
                _spread = _rcSpread;
            }
            _tapDir = 0;
            Dim("dim", "rgba(40,22,10,0.55)", O);   // (its dimmed backdrop fills the frame: patches.mjs)
            var bk = R("book"); Fixed("book", bk[0], bk[1], O + 1);
            string lk = v.open ? "" : "-lock";
            var rt = R("room-" + rm + lk) != null ? "room-" + rm + lk : "room-" + rm; var rr = R(rt); if (rr != null) Fixed(rt, rr[0], rr[1], O + 1);
            // (the page's heading, the level range, the tabs and the paging over a turning page: OTop)
            var ht = R("head-" + rm + lk) != null ? "head-" + rm + lk : "head-" + rm; var hr = R(ht); if (hr != null) Fixed(ht, hr[0], hr[1], OTop);
            Header();
            // the level range (right-aligned, the right page's top line)
            var tst = T("Fredoka_600SemiBold", 12, "#8a6a4a");
            Drawn("tier", v.tierTxt, () => { var s = new UiSvg(362, 22); float tw = UiSvg.BoxWidth(v.tierTxt, tst); s.Text(v.tierTxt, 362 - tw, 0, tst); return s; }, 16 + 416, 29 + 14, OTop);
            // the cards: 2 a page side by side, each 170 x 274 (the page's 3 x 2 of 118 x 137.5; the user, 2026-12-12)
            Cards(v.cards);
            Cats(v.cats);
            Paging(v.pi, v.np, v.prevC != null, v.nextC != null);
            if (v.cards.Count == 0)
            {
                var est = T("Fredoka_600SemiBold", 14, "#5b3418"); float ew = UiSvg.BoxWidth("Nothing here yet", est) + 32, eh = UiSvg.LineBox(est) + 16;
                Drawn("empty", "e", () => { var s = new UiSvg(ew, eh); s.Box(0, 0, ew, eh, new BoxStyle { Background = "#fff6e2", Radius = 8, Shadows = new[] { new Shadow("#6b4426", 0, 0, 0, 2), new Shadow("rgba(107,68,38,0.35)", 0, 3, 0, 2) } }); s.Text("Nothing here yet", 16, 8, est); return s; },
                    0, 0, O + 3, Affine.Translate(426, 29 + 150 + eh / 2) * Affine.Rotate(-2) * Affine.Translate(-ew / 2, -eh / 2));
            }
            Detail();
            foreach (var kv in _p) if (!_used.Contains(kv.Key)) kv.Value.Visible = false;
        }

        // the header's right group (right 38, top 1, height 28, gap 6): House level, the coins, close
        void Header()
        {
            var lst = T("Fredoka_700Bold", 13, "#5b3418");
            var li = R("lv-icon"); var ci = R("coin-icon"); var cl = R("close");
            string lvT = "Lv " + _sim.S.Level, coT = _sim.Coins().ToString("#,0", CultureInfo.InvariantCulture);
            double lvW = 2 + 5 + li[2] + 4 + UiSvg.BoxWidth(lvT, lst) + 8 + 2, coW = 2 + 4 + ci[2] + 4 + UiSvg.BoxWidth(coT, lst) + 9 + 2;
            double xc = 852 - 38 - cl[2], xco = xc - 6 - coW, xlv = xco - 6 - lvW, y = 1 + (28 - 25) / 2.0;
            Fixed("close", xc, y, O + 2, Press("close|closeshop", xc, y, cl[2], cl[3])); _hits.Add(("close", xc, y, cl[2], 25, "closeshop"));
            Drawn("lv", lvT, () => { var s = new UiSvg((float)lvW, 25); s.Box(0, 0, (float)lvW, 25, new BoxStyle { Gradient = BRASS, GradientStops = BRASS_AT, Radius = 7, BorderWidth = 2, BorderColor = "#6b4426", Shadows = new[] { new Shadow("#6b4426", 0, 2, 0) } }); s.Text(lvT, (float)(2 + 5 + li[2] + 4), (25 - UiSvg.LineBox(lst)) / 2, lst); return s; }, xlv, y, O + 2);
            Fixed("lv-icon", xlv + 2 + 5, y + (25 - li[3]) / 2, O + 3);
            Drawn("coins", coT, () => { var s = new UiSvg((float)coW, 25); s.Box(0, 0, (float)coW, 25, new BoxStyle { Background = "#fff6e2", Radius = 7, BorderWidth = 2, BorderColor = "#6b4426", Shadows = new[] { new Shadow("#6b4426", 0, 2, 0) } }); s.Text(coT, (float)(2 + 4 + ci[2] + 4), (25 - UiSvg.LineBox(lst)) / 2, lst); return s; }, xco, y, O + 2);
            Fixed("coin-icon", xco + 2 + 4, y + (25 - ci[3]) / 2, O + 3);
        }

        // ---- the cards (2026-12-12, the user: "we are showing too many items in 1 page in the catalog, please reduce it
        // so that we can also see each item bigger"): 2 a page, side by side, 178 x 274 (the page's 3 x 2 a page of 118 x
        // 137.5): the picture 154 x 165 (was 102 x 64.5), the name, price and button bigger with it
        const int Spread = HouseCreatures.PerSpread, PerPage = Spread / 2;
        const double CW = (368 - 12) / 2.0, CH = 274, CGap = 12, CTop = 29 + 38;
        static double CardX(int i) => 16 + (i < PerPage ? 19 : 413) + (i % PerPage) * (CW + CGap);
        static readonly TextStyle NameSt = T("Fredoka_700Bold", 13.5f, "#5b3418", 15.5f), PriceSt = T("Fredoka_700Bold", 14, "#5b3418"), TierSt = T("Fredoka_700Bold", 11, "#ffffff", 16);
        static readonly TextStyle[] BtnSt = { T("Fredoka_700Bold", 12.5f, "#5a4a3a", 0, 0.5f), T("Fredoka_700Bold", 12.5f, "#ffffff", 0, 0.5f), T("Fredoka_700Bold", 12.5f, "#5b3418", 0, 0.5f) };
        static TextStyle BtnOf(ShopCard c) => BtnSt[c.Look == "lock" ? 0 : c.Look == "own" ? 1 : 2];
        // a card's parts (card px): the picture's box, the name's top, the price and button row (its top, the price's x,
        // the button's x and width)
        const double PicX = 12, PicY = 30, PicW = CW - 24, NameH = 2 * 15.5, BtnH = 26, PicH = CH - PicY - 4 - NameH - 6 - BtnH - 12;
        const double NameTop = PicY + PicH + 4, RowTop = NameTop + NameH + 6;
        static (double rx, double bx, float pw, float bw) Row(ShopCard c)
        {
            // (a yard game's unlocked toy: no price, its button alone in the row; patches.mjs pD)
            float pw = UiSvg.BoxWidth(c.Price, PriceSt), bw = UiSvg.BoxWidth(c.BTxt, BtnOf(c)) + 28, rowW = c.NoPrice ? bw : pw + 4 + 16 + 8 + bw;
            double rx = (CW - rowW) / 2; return (rx, c.NoPrice ? rx : rx + pw + 4 + 16 + 8, pw, bw);
        }
        static string CardKey(ShopCard c, bool held) => c.Id + c.BTxt + c.Cnt + c.HasCnt + c.Look + c.NoPrice + (held ? "|held" : "");

        UiSvg CardSvg(ShopCard c, bool btnHeld)
        {
            double w = CW, h = CH; var (rx, bx, pw, bw) = Row(c); var bst = BtnOf(c);
            var s = new UiSvg((float)w, (float)h);
            s.Box(0, 0, (float)w, (float)h, new BoxStyle { Gradient = new[] { "#fbefd2", "#f4e2bc" }, Radius = 12, BorderWidth = 2, BorderColor = "#d4b685", Shadows = new[] { new Shadow("rgba(107,68,38,0.18)", 0, 2, 0) } });
            s.Box(5, 5, (float)w - 10, (float)h - 10, new BoxStyle { Radius = 8, BorderWidth = 1.5f, BorderColor = "rgba(107,68,38,0.22)", Dashed = true });
            var pic = PicInBox(c.Id, PicX, PicY, PicW, PicH, "xMidYMid meet");   // (in the middle of the taller box: the page's at its bottom)
            if (pic != "") s.Raw(c.Locked ? "<g opacity=\"0.55\">" + pic + "</g>" : pic);
            float tw = UiSvg.BoxWidth(c.Tier, TierSt) + 10;
            s.Box(11, 10, tw, 16, new BoxStyle { Background = c.Locked ? "#9a8f80" : "#c98d52", Radius = 5, Shadows = new[] { new Shadow("#6b4426", 0, 0, 0, 1.5f) } });
            s.Text(c.Tier, 16, 10, TierSt);
            var nl = Wrap(c.Name, NameSt, w - 20, true); if (nl.Count > 2) { nl = nl.GetRange(0, 2); nl[1] += "…"; }
            Lines(s, nl, 10, NameTop + (2 - nl.Count) * 15.5 / 2, w - 20, NameSt, 0.5);
            if (!c.NoPrice)
            {
                s.Text(c.Price, (float)rx, (float)(RowTop + (BtnH - UiSvg.LineBox(PriceSt)) / 2), PriceSt);
                s.Raw($"<defs><radialGradient id=\"cg\" cx=\"0.35\" cy=\"0.3\" r=\"0.75\"><stop offset=\"0\" stop-color=\"#fff3c4\"/><stop offset=\"0.45\" stop-color=\"#f2c255\"/><stop offset=\"1\" stop-color=\"#b8862a\"/></radialGradient></defs><circle cx=\"{N(rx + pw + 4 + 8)}\" cy=\"{N(RowTop + BtnH / 2)}\" r=\"8.6\" fill=\"#6b4426\"/><circle cx=\"{N(rx + pw + 4 + 8)}\" cy=\"{N(RowTop + BtnH / 2)}\" r=\"7.6\" fill=\"url(#cg)\"/>");
            }
            var bs = new BoxStyle { Radius = 7, BorderWidth = 2, BorderColor = c.Look == "lock" ? "#7a6a58" : "#6b4426", Shadows = new[] { new Shadow(c.Look == "lock" ? "#7a6a58" : "#6b4426", 0, 2, 0) } };
            if (c.Look == "lock") bs.Gradient = GREYB; else if (c.Look == "own") { bs.Gradient = GREENB; bs.GradientStops = GREENB_AT; } else { bs.Gradient = BRASS; bs.GradientStops = BRASS_AT; }
            if (btnHeld) s.Open(PressG(bx + bw / 2, RowTop + BtnH / 2));
            s.Box((float)bx, (float)RowTop, bw, (float)BtnH, bs);
            s.Text(c.BTxt, (float)bx + 14, (float)(RowTop + (BtnH - UiSvg.LineBox(bst)) / 2), bst);
            if (btnHeld) s.Close();
            return s;
        }

        // ---- the cards' pieces: two banks, the spread shown and the one turned away or drawn ahead ----
        // A page turn (the user, 2026-12-12: "when we move to the next page please add a flip through animation") only
        // moves pictures already drawn (OPTIMIZATION.md: the Catalog's cards are 50-150 ms of the A15's CPU each): the
        // turning page's cards fold about the spine on a page-coloured leaf (a 1 x 256 gradient), then the next spread's
        // page unfolds on its back, shaded as it tilts, its shadow on the page under it. The spread a turn would show next
        // is drawn ahead into the other bank, a card a frame once the shown one is complete, so the page turns with its
        // cards there (a turn the other way draws them as it goes, the turning side's first).
        sealed class Slot { public UiPiece P; public string Key, Id; public double InAt = -1e9; }
        readonly Slot[][] _bank = { new Slot[Spread], new Slot[Spread] };
        int _cur, _from = -1, _turnDir, _tapDir, _aheadDir = 1; double _turnT0;
        string _spread;   // the spread shown (room | category | page)
        List<ShopCard> _ahead, _fromCards; int _aheadBumps = -1, _aheadOfDir; string _aheadOf;
        const double TurnMs = 620, Spine = 416, PageTop = 29 + 8, PageH = 344, PageW = 388, Lift = 0.06;
        UiPiece _leaf, _shade, _shadow;

        Slot SlotOf(int b, int i) => _bank[b][i] ??= new Slot { P = UiPiece.Create(_parent, "shop card " + b + "." + i, O + 3) };

        // bank b's slot i made to show card c (drawn now if no card has been drawn this frame); whether it shows c (its
        // last picture meanwhile if it's c in another state: BUY -> OWNED, held)
        bool Ensure(int b, int i, ShopCard c, bool held)
        {
            var s = SlotOf(b, i); string key = CardKey(c, held);
            if (s.Key == key) return true;
            if (_cardDrawn) return s.Id == c.Id && s.Key != null;
            long pd = SquishSquad.App.PerfLog.Mark();
            var svg = CardSvg(c, held);
            SquishSquad.App.PerfLog.Add("shop: piece markup", pd);
            s.P.SetSvg(svg.Markup, svg.W, svg.H, 6);
            if (s.Id != c.Id) s.InAt = _now;   // (a card coming in fades in over 140 ms, ease-out)
            s.Key = key; s.Id = c.Id; _cardDrawn = true;
            return true;
        }

        void StartTurn(int dir, double now)
        {
            if (_from >= 0) EndTurn();   // (a page still turning: it lands at once)
            _fromCards = _shown; _from = _cur; _cur = 1 - _cur; _turnDir = dir; _turnT0 = now; _aheadDir = dir;
        }
        void EndTurn()
        {
            if (_from >= 0) foreach (var s in _bank[_from]) if (s != null) s.P.Visible = false;
            _from = -1; _fromCards = null;
            if (_leaf != null) { _leaf.Visible = false; _shade.Visible = false; _shadow.Visible = false; }
        }
        void HideCards() { EndTurn(); foreach (var b in _bank) foreach (var s in b) if (s != null) s.P.Visible = false; _spread = null; }

        // the leaf's turn about the spine: x from the spine times |cos|, the free edge lifted (a skew) as it rises
        static Affine LeafAt(double cos, double sin, int side) =>
            Affine.Translate(Spine, 0) * new Affine(Math.Abs(cos), (side == 1 ? -Lift : Lift) * sin, 0, 1, 0, 0) * Affine.Translate(-Spine, 0);
        // a page's box (frame px) from a vertical gradient's quad (PageH x PageW, its stop 0 at the top): its outer edge
        // at stop 0, the spine at stop 1
        static Affine PageMap(int side) => side == 1 ? new Affine(0, 1, -1, 0, Spine + 3 + PageW, PageTop) : new Affine(0, 1, 1, 0, Spine - 3 - PageW, PageTop);

        List<ShopCard> _shown;
        void Cards(List<ShopCard> cards)
        {
            _shown = cards;
            double p = _from < 0 ? 1 : (_now - _turnT0) / TurnMs;
            if (_from >= 0 && p >= 1) EndTurn();
            bool turning = _from >= 0;
            double e = p <= 0 ? 0 : p >= 1 ? 1 : p * p * (3 - 2 * p), th = Math.PI * e, cos = Math.Cos(th), sin = Math.Sin(th);
            int T = _turnDir > 0 ? 1 : 0, U = 1 - T;           // the turning page (the right one forwards), the other
            bool back = turning && cos < 0;                     // the leaf past upright: its back, the new spread's page U
            int leafSide = back ? U : T;
            var leaf = turning ? LeafAt(cos, sin, leafSide) : Affine.Identity;
            // the spread shown, its turning side first while a page turns (it shows first, under the leaf)
            for (int k = 0; k < Spread; k++)
            {
                int i = turning ? (k < PerPage ? T * PerPage + k : U * PerPage + k - PerPage) : k;
                var s = _bank[_cur][i];
                if (i >= cards.Count) { if (s != null) s.P.Visible = false; continue; }
                var c = cards[i]; int side = i / PerPage;
                bool held = !turning && Held(c.HeldKey);
                bool ok = Ensure(_cur, i, c, held); s = _bank[_cur][i];
                bool show = ok && (!turning || side == T || back);
                s.P.Visible = show; if (!show) continue;
                double x = CardX(i), fade = Math.Min(1, (_now - s.InAt) / 140);
                s.P.Opacity = (float)(1 - (1 - fade) * (1 - fade));
                bool onLeaf = turning && side == U;
                s.P.Order = onLeaf ? O + 6 : O + 3;
                s.P.Transform = Frame * (onLeaf ? leaf : (_heldOn && _held != null && _held.StartsWith("card-img|") ? Press("card-img|" + c.DetKey, x, CTop, CW, CH) : null) ?? Affine.Identity) * Affine.Translate(x, CTop);
                if (!turning)
                {
                    var (_, bx, _, bw) = Row(c);
                    _hits.Add(("card-img", x + PicX, CTop + PicY, PicW, PicH, c.DetKey));
                    _hits.Add(("card-btn", x + bx, CTop + RowTop, bw, BtnH, c.ActKey));
                }
            }
            // the spread turned away: its other page under the leaf, its turning page on the leaf until it's upright
            if (turning)
                for (int i = 0; i < Spread; i++)
                {
                    var s = _bank[_from][i]; if (s == null) continue;
                    int side = i / PerPage; bool show = _fromCards != null && i < _fromCards.Count && s.Id == _fromCards[i].Id && (side == U || !back);
                    s.P.Visible = show; if (!show) continue;
                    s.P.Opacity = 1; s.P.Order = side == T ? O + 6 : O + 3;
                    s.P.Transform = Frame * (side == T ? leaf : Affine.Identity) * Affine.Translate(CardX(i), CTop);
                }
            // the leaf: the page's paper (its colours as the book's pages: #fff6e2, darker by the spine), the shade over it
            // as it tilts, and its shadow on the page under its free edge
            if (turning)
            {
                if (_leaf == null)
                {
                    _leaf = UiPiece.Create(_parent, "shop leaf", O + 5); _leaf.SetVGradient(new[] { "#fff6e2", "#fff6e2", "#efdcb6" }, new[] { 0f, 0.86f, 1f }, (float)PageH, (float)PageW);
                    _shade = UiPiece.Create(_parent, "shop leaf shade", O + 7); _shade.SetColor("#3a2410", (float)PageH, (float)PageW);
                    _shadow = UiPiece.Create(_parent, "shop leaf shadow", O + 4); _shadow.SetVGradient(new[] { "rgba(58,36,16,0.4)", "rgba(58,36,16,0)" }, new[] { 0f, 1f }, (float)PageH, 1);
                }
                var page = Frame * leaf * PageMap(leafSide);
                _leaf.Visible = true; _leaf.Transform = page;
                _shade.Visible = true; _shade.Transform = page; _shade.Opacity = (float)(0.28 * sin);
                double edge = Spine + (leafSide == 1 ? 3 + PageW : -3 - PageW) * Math.Abs(cos), sw = 46 * sin;
                _shadow.Visible = true; _shadow.Opacity = (float)sin;
                _shadow.Transform = Frame * new Affine(0, 1, leafSide == 1 ? sw : -sw, 0, edge, PageTop);
            }
            // then, idle: the spread a turn would show next, drawn ahead into the other bank, one card a frame
            if (turning || _cardDrawn) return;
            if (_aheadBumps != _sim.Bumps || _aheadOf != _spread || _aheadOfDir != _aheadDir) { _ahead = _sim.TurnCards(_aheadDir); _aheadBumps = _sim.Bumps; _aheadOf = _spread; _aheadOfDir = _aheadDir; }
            if (_ahead == null) return;
            for (int i = 0; i < _ahead.Count && !_cardDrawn; i++) { Ensure(1 - _cur, i, _ahead[i], false); _bank[1 - _cur][i].P.Visible = false; }
        }

        // the category buttons (2026-12-12, the user: "increase the size of the filters at the bottom"): 28 px high, 13.5 px
        // letters (were 21 and 10.5); those past the left page go on from the right page's edge, before the paging
        void Cats(List<(string id, string label, bool on, bool any)> cats)
        {
            var st = T("Fredoka_700Bold", 13.5f, "#5b3418", 13.5f); const float H = 28, Pad = 12;
            double x = 16 + 20, y = CTop + CH + 6;
            for (int i = 0; i < cats.Count; i++)
            {
                var c = cats[i]; float w = UiSvg.BoxWidth(c.label, st) + 2 * Pad;
                if (x < Spine && x + w > Spine - 10) x = Spine + 13;   // (over the spine: on the right page)
                Drawn("cat" + i, c.label + c.on + c.any, () =>
                {
                    var s = new UiSvg(w, H); var bs = new BoxStyle { Radius = 8, BorderWidth = 2, BorderColor = "#6b4426", Shadows = new[] { new Shadow(c.on ? "#6b4426" : "rgba(107,68,38,0.35)", 0, 2.5f, 0) }, Opacity = c.any ? 1 : 0.45f };
                    if (c.on) { bs.Gradient = BRASS; bs.GradientStops = BRASS_AT; } else bs.Background = "#fff6e2";
                    s.Box(0, 0, w, H, bs); var t2 = T(st.Font, st.Size, st.Color, st.LineHeight); t2.Opacity = c.any ? 1 : 0.45f; s.Text(c.label, Pad, (H - 13.5f) / 2, t2); return s;
                }, x, y, OTop, Press("cat|cat:" + c.id, x, y, w, H));
                _hits.Add(("cat", x, y, w, H, "cat:" + c.id));
                x += w + 6;
            }
        }

        void Paging(int pi, int np, bool prevC, bool nextC)
        {
            var st = T("Fredoka_600SemiBold", 12.5f, "#8a6a4a"); string txt = "Page " + (pi + 1) + " of " + np; float tw = UiSvg.BoxWidth(txt, st);
            double right = 16 + 414 + 366, y = CTop + CH + 6 + (28 - 24) / 2.0, nx = right - 24, tx = nx - 8 - tw, px = tx - 8 - 24;
            var pp = Fixed("prev", px, y, OTop, Press("prev|prev", px, y, 24, 24)); pp.Opacity = pi > 0 || prevC ? 1 : 0.4f; _hits.Add(("prev", px - 4, y - 4, 32, 32, "prev"));
            var np2 = Fixed("next", nx, y, OTop, Press("next|next", nx, y, 24, 24)); np2.Opacity = pi < np - 1 || nextC ? 1 : 0.4f; _hits.Add(("next", nx - 4, y - 4, 32, 32, "next"));
            Drawn("page", txt, () => { var s = new UiSvg(tw, 24); s.Text(txt, 0, (24 - UiSvg.LineBox(st)) / 2, st); return s; }, tx, y, OTop);
        }

        // ---- the detail card ----
        void Detail()
        {
            var d = _sim.Rd(); if (d == null) return;
            Dim("ddim", "rgba(40,22,10,0.4)", O + 10);
            var r = R("det"); double x0 = r[0], y0 = r[1], W = r[2], Hh = r[3];
            var around = Affine.Translate(x0 + W / 2, y0 + Hh / 2) * Affine.Rotate(-0.6) * Affine.Translate(-(x0 + W / 2), -(y0 + Hh / 2));
            Fixed("det", x0, y0, O + 11, around);
            var dc = R("det-close"); Fixed("det-close", dc[0], dc[1], O + 14, Press("dclose|close", dc[0], dc[1], dc[2], dc[3], around)); _hits.Add(("dclose", dc[0], dc[1], dc[2], dc[3], "close"));
            bool fx = d.What != "";
            var wst = T("Fredoka_600SemiBold", 11, "#16668f", 13.42f); var sst = T("Fredoka_700Bold", 11, "#9a6a12", 13.42f); var lst = T("Nunito_900Black", 9, "#1e8fc4", 0, 0.81f);
            var wl = fx ? Wrap(d.What, wst, 184) : new List<string>(); var sl = fx && d.Sec != "" ? Wrap("\u2605 Secret: " + d.Sec, sst, 184) : new List<string>();
            double fxH = fx ? 5 + UiSvg.LineBox(lst) + 3 + wl.Count * 13.42 + (sl.Count > 0 ? 3 + sl.Count * 13.42 : 0) + 5 : 0, imgH = fx ? 122 : 170;
            double colH = Hh - 28, contH = imgH + (fx ? 8 + fxH : 0), cy = y0 + 14 + (colH - contH) / 2;
            // held: Buy or Place is redrawn shrunk about its centre (the locked bar takes no tap)
            string held = Held("buy|buy:" + d.Id) ? "buy" : Held("place|place:" + d.Id) ? "place" : "";
            string key = d.Id + d.Own + d.CanBuy + d.HasPlace + d.Locked + d.CanAfford + "|" + held;
            Drawn("dbody", key, () =>
            {
                var s = new UiSvg((float)W, (float)Hh);
                // the left column: the picture, then what it does
                var pic = PicInBox(d.Id, 14 + 12, cy - y0, 196, imgH, "xMidYMid meet"); if (pic != "") s.Raw(pic);
                if (fx)
                {
                    double fy = cy - y0 + imgH + 8;
                    s.Box(14 + 10, (float)fy, 200, (float)fxH, new BoxStyle { Background = "#e6f7ff", Radius = 7, Shadows = new[] { new Shadow("#1e8fc4", 0, 0, 0, 1.5f) } });
                    s.Text("WHAT IT DOES", 14 + 18, (float)fy + 5, lst);
                    double ty = fy + 5 + UiSvg.LineBox(lst) + 3; Lines(s, wl, 14 + 18, ty, 184, wst, 0); ty += wl.Count * 13.42;
                    if (sl.Count > 0) Lines(s, sl, 14 + 18, ty + 3, 184, sst, 0);
                }
                // the right column (x 248, 258 wide): level, name, room, note, owned; the buttons at the bottom
                double rx = 14 + 220 + 14, rw = W - 14 - rx, yy = 14 + 4;
                var lvs = T("Fredoka_700Bold", 11, "#fff6e2", 0, 0, new[] { new Shadow("#6b4426", 0, 1, 0) }); float lw = UiSvg.BoxWidth(d.LvTxt, lvs) + 22;
                s.Box((float)rx, (float)yy, lw, 20, new BoxStyle { Background = d.LvLock ? "#9a8f80" : "#c98d52", Radius = 5, BorderWidth = 2, BorderColor = "#6b4426" });
                s.Text(d.LvTxt, (float)rx + 11, (float)(yy + (20 - UiSvg.LineBox(lvs)) / 2), lvs); yy += 20 + 5;
                var nst = T("Fredoka_700Bold", 19, "#5b3418", 21.28f); var nl = Wrap(d.Name, nst, rw, true); Lines(s, nl, rx, yy, rw, nst, 0); yy += nl.Count * 21.28 + 5;
                var rst = T("Nunito_800ExtraBold", 11, "#8a6a4a"); s.Text(d.Room, (float)rx, (float)yy, rst); yy += UiSvg.LineBox(rst) + 5;
                if (d.Desc != "") { var dst = T("Nunito_700Bold", 11.5f, "#7a5a3a", 14.95f); var dl = Wrap(d.Desc, dst, rw); Lines(s, dl, rx, yy, rw, dst, 0); yy += dl.Count * 14.95 + 5; }
                var ost = T("Nunito_800ExtraBold", 11, "#2f7a42"); if (d.Own != "") s.Text(d.Own, (float)rx, (float)yy, ost);
                foreach (var (kind, by) in Buttons(d, Hh))
                {
                    bool pr = kind == held; if (pr) s.Open(PressG(rx + rw / 2, by + 18));
                    if (kind == "lock")
                    {
                        s.Box((float)rx, (float)by, (float)rw, 36, new BoxStyle { Gradient = GREYB, Radius = 8, BorderWidth = 2, BorderColor = "#7a6a58" });
                        var ls = T("Fredoka_700Bold", 14, "#5a4a3a"); var li = R("lock-icon"); double liw = li != null ? li[2] : 0; float tw = UiSvg.BoxWidth(d.LockTxt, ls);
                        s.Text(d.LockTxt, (float)(rx + (rw - (liw + 6 + tw)) / 2 + liw + 6), (float)(by + (36 - UiSvg.LineBox(ls)) / 2), ls);
                    }
                    else if (kind == "buy")
                    {
                        var bs = new BoxStyle { Radius = 8, BorderWidth = 2.5f, BorderColor = "#6b4426", Shadows = new[] { new Shadow("#6b4426", 0, 3, 0) } };
                        if (d.CanAfford) { bs.Gradient = BRASS; bs.GradientStops = BRASS_AT; } else bs.Gradient = GREYB;
                        s.Box((float)rx, (float)by, (float)rw, 36, bs);
                        var bt = T("Fredoka_700Bold", 15, "#5b3418"); string txt = "Buy \u00b7 " + d.Price; float tw = UiSvg.BoxWidth(txt, bt), cx = (float)(rx + (rw - (16 + 7 + tw)) / 2);
                        s.Raw($"<defs><radialGradient id=\"bcg\" cx=\"0.35\" cy=\"0.3\" r=\"0.75\"><stop offset=\"0\" stop-color=\"#fff3c4\"/><stop offset=\"0.45\" stop-color=\"#f2c255\"/><stop offset=\"1\" stop-color=\"#b8862a\"/></radialGradient></defs><circle cx=\"{N(cx + 8)}\" cy=\"{N(by + 18)}\" r=\"8.75\" fill=\"#6b4426\"/><circle cx=\"{N(cx + 8)}\" cy=\"{N(by + 18)}\" r=\"8\" fill=\"url(#bcg)\"/>");
                        s.Text(txt, cx + 23, (float)(by + (36 - UiSvg.LineBox(bt)) / 2), bt);
                    }
                    else
                    {
                        s.Box((float)rx, (float)by, (float)rw, 36, new BoxStyle { Gradient = GREENB, GradientStops = GREENB_AT, Radius = 8, BorderWidth = 2.5f, BorderColor = "#6b4426", Shadows = new[] { new Shadow("#6b4426", 0, 3, 0) } });
                        var pt = T("Fredoka_700Bold", 15, "#fff6e2", 0, 0, new[] { new Shadow("#6b4426", 0, 1.5f, 0), new Shadow("#6b4426", 1, 0, 0), new Shadow("#6b4426", -1, 0, 0) }); float tw = UiSvg.BoxWidth(d.PlaceTxt, pt);
                        s.Text(d.PlaceTxt, (float)(rx + (rw - tw) / 2), (float)(by + (36 - UiSvg.LineBox(pt)) / 2), pt);
                    }
                    if (pr) s.Close();
                }
                return s;
            }, x0, y0, O + 12, around);
            foreach (var (kind, by) in Buttons(d, Hh))
            {
                double rx = x0 + 14 + 220 + 14, rw = W - 14 - (14 + 220 + 14);
                if (kind == "lock") { var li = R("lock-icon"); if (li != null) { var ls = T("Fredoka_700Bold", 14, "#5a4a3a"); float tw = UiSvg.BoxWidth(d.LockTxt, ls); Fixed("lock-icon", rx + (rw - (li[2] + 6 + tw)) / 2, y0 + by + (36 - li[3]) / 2, O + 13, around); } }
                else _hits.Add((kind, rx, y0 + by, rw, 36, kind == "buy" ? "buy:" + d.Id : "place:" + d.Id));
            }
            _hits.Add(("dcard", x0, y0, W, Hh, "stop"));
            _hits.Add(("dout", 0, 0, 852, 393, "close"));
        }

        // the buttons at the bottom of the detail's right column (top to bottom: locked, buy, place), each 36 high, gap 7
        static List<(string kind, double y)> Buttons(HouseCreatures.ShopDet d, double H)
        {
            var ks = new List<string>(); if (d.Locked) ks.Add("lock"); if (d.CanBuy) ks.Add("buy"); if (d.HasPlace) ks.Add("place");
            double y = H - 14 - (ks.Count * 36 + Math.Max(0, ks.Count - 1) * 7); var o = new List<(string, double)>();
            foreach (var k in ks) { o.Add((k, y)); y += 36 + 7; }
            return o;
        }

        /// <summary>A tap at a frame point while the Catalog is open (it takes every tap).</summary>
        public void Tap(double fx, double fy, double now)
        {
            // the detail first (z 5 over the book), the topmost hit last added among the detail's, else the book's
            var detOpen = _sim.Det != null;
            for (int i = 0; i < _hits.Count; i++)
            {
                var h = _hits[i]; bool det = h.id == "dclose" || h.id == "buy" || h.id == "place" || h.id == "dcard" || h.id == "dout";
                if (detOpen != det) continue;
                if (fx < h.x || fx > h.x + h.w || fy < h.y || fy > h.y + h.h) continue;
                var a = h.act;
                if (a == "stop") return;
                if (a == "close") { _sim.CloseDet(); return; }
                if (a == "closeshop") { _sim.CloseShop(); return; }
                if (a == "prev") { _tapDir = -1; _sim.PrevPage(); return; }
                if (a == "next") { _tapDir = 1; _sim.NextPage(); return; }
                if (a.StartsWith("cat:")) { _sim.SetCat(a.Substring(4)); return; }
                if (a.StartsWith("det:")) { _sim.OpenDet(a.Substring(4)); return; }
                if (a.StartsWith("act:")) { _sim.CardAct(a.Substring(4)); return; }
                if (a.StartsWith("buy:")) { _sim.BuyR(a.Substring(4)); return; }
                if (a.StartsWith("place:")) { _sim.PlaceR(a.Substring(6)); return; }
            }
        }

        public void Destroy()
        {
            foreach (var p in _p.Values) if (p != null) Object.Destroy(p.gameObject); _p.Clear();
            foreach (var b in _bank) for (int i = 0; i < b.Length; i++) { if (b[i]?.P != null) Object.Destroy(b[i].P.gameObject); b[i] = null; }
            foreach (var p in new[] { _leaf, _shade, _shadow }) if (p != null) Object.Destroy(p.gameObject);
            _leaf = _shade = _shadow = null;
        }
    }
}
