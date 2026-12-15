// The Catalog's cards and category tabs as pictures (2026-12-08: out of View/HouseShopView, unchanged, so the Kitchen's
// Food section's cards are drawn by the same code as the furniture's, and tools/unity/house-test `foodcat` can draw a
// spread to PNGs off Unity). HouseShopView places them and keeps each by a key (a card is drawn again only when its
// texts change: a buy, a count, a lock).
//   - A card (CardW x CardH frame px, 2 a page side by side: the user, 2026-12-12, "we are showing too many items in 1
//     page in the catalog, please reduce it so that we can also see each item bigger"; the page's were (368 - 14) / 3 x
//     (282 - 7) / 2, two 3 x 2 grids a spread): the cream frame and its dashed inset, the picture (154 x 165, was
//     102 x 64.5), the level badge, the name in up to two balanced lines, the price and its coin, the button (BUY brass,
//     OWNED / IN USE / UNLOCKED green, LV n grey), all bigger with it.
//   - A food's card (HouseFood, the user 2026-12-08: "in the catalog of the kitchen we need to add a section of food"):
//     the same frame, badge and row; the badge says "Pack of 5", the food (Resources/Feed/foods) stands in the picture's
//     box on a soft shadow; under its name "You have N" (green; none: red), or, while its fridge isn't owned, which fridge
//     opens it (HouseFood.FridgeFor, three lines at most), the food washed out under a padlock and the button LOCKED in grey.
//   - The category tabs under the cards (bigger too, 2026-12-12: "increase the size of the filters at the bottom"): 28 px
//     high, 13.5 px letters (were 21 and 10.5); those past the left page go on from the right page's edge.
// Plain C#.
using System;
using System.Collections.Generic;
using System.Globalization;
using SquishSquad.Ui;

namespace SquishSquad.House
{
    public static class HouseShopLook
    {
        public static readonly string[] BRASS = { "#ffe9a0", "#e2b14a", "#b8862a" }, GREYB = { "#e2dacd", "#bdb2a2" }, GREENB = { "#b6dc96", "#86bd68", "#679f4c" };
        public static readonly float[] BRASS_AT = { 0, 0.6f, 1 }, GREENB_AT = { 0, 0.55f, 1 };
        /// <summary>A held control's scale (the menu's Level crest).</summary>
        public const double Shrink = 0.92;

        public static string N(double v) => HouseGeo.N(Math.Round(v * 1000) / 1000);
        public static TextStyle T(string font, float size, string color, float lh = 0, float ls = 0, Shadow[] sh = null) => new TextStyle { Font = font, Size = size, Color = color, LineHeight = lh, LetterSpacing = ls, Shadows = sh };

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
        public static float LineH(TextStyle st) => st.LineHeight > 0 ? st.LineHeight : UiSvg.LineBox(st);
        public static void Lines(UiSvg s, List<string> lines, double x, double top, double w, TextStyle st, double align)
        {
            float lh = LineH(st);
            for (int i = 0; i < lines.Count; i++) { float tw = UiSvg.BoxWidth(lines[i], st); s.Text(lines[i], (float)(x + (w - tw) * align), (float)(top + i * lh), st); }
        }
        /// <summary>A held control inside a drawn picture: a &lt;g&gt;'s attributes scaling what it holds about (cx, cy).</summary>
        public static string PressG(double cx, double cy) => $"transform=\"translate({N(cx)} {N(cy)}) scale({N(Shrink)}) translate({N(-cx)} {N(-cy)})\"";

        // ---- the spread: 2 cards a page side by side (frame px; the page's 6 a page: the user, 2026-12-12), the tabs under them ----
        public const int PerPage = HouseCreatures.PerSpread / 2;
        public const double CardW = (368 - 12) / 2.0, CardH = 274, CardGap = 12, CardTop = 29 + 38, Spine = 416;
        public static double CardX(int i) => 16 + (i < PerPage ? 19 : 413) + (i % PerPage) * (CardW + CardGap);

        // ---- a card ----
        // (kept: Layout runs for every card every frame, for its hits)
        static readonly TextStyle PriceSt = T("Fredoka_700Bold", 14, "#5b3418"), BtnLock = T("Fredoka_700Bold", 12.5f, "#5a4a3a", 0, 0.5f), BtnOwn = T("Fredoka_700Bold", 12.5f, "#ffffff", 0, 0.5f), BtnBuy = T("Fredoka_700Bold", 12.5f, "#5b3418", 0, 0.5f);
        static readonly TextStyle NameSt = T("Fredoka_700Bold", 13.5f, "#5b3418", (float)NameLH), TierSt = T("Fredoka_700Bold", 11, "#ffffff", 16);
        static TextStyle BtnSt(string look) => look == "lock" ? BtnLock : look == "own" ? BtnOwn : BtnBuy;

        /// <summary>Where a card's parts go (card px): the picture's box, the name's top, the price row's (price at Rx, the
        /// button Bw x BtnH at Bx).</summary>
        public struct CardBox { public double PicX, Iw, Ih, PicY, NameTop, RowTop, Rx, Bx, BtnH; public float Pw, Bw; }

        // the picture's box under the badge (the rest under it: the name's two lines, the row), a name's line, the row's height
        const double PicX0 = 12, PicY0 = 30, NameLH = 15.5, BtnH0 = 26;
        // a food's picture box (the foods are about square: drawn at most FoodMax), the room under it for the name and
        // "You have N" or the lines of the fridge it needs
        const double FoodPicY = 34, FoodPicH = 136, FoodMax = 116;

        public static CardBox Layout(ShopCard c, double w, double h)
        {
            double iw = w - 2 * PicX0, ih = h - PicY0 - 4 - 2 * NameLH - 6 - BtnH0 - 12, nameTop = PicY0 + ih + 4, rowTop = nameTop + 2 * NameLH + 6;
            // (a yard game's unlocked toy: no price, its button alone in the row; patches.mjs pD)
            float pw = UiSvg.BoxWidth(c.Price, PriceSt), bw = UiSvg.BoxWidth(c.BTxt, BtnSt(c.Look)) + 28, rowW = c.NoPrice ? bw : pw + 4 + 16 + 8 + bw;
            double rx = (w - rowW) / 2, bx = c.NoPrice ? rx : rx + pw + 4 + 16 + 8;
            var b = new CardBox { PicX = PicX0, Iw = iw, Ih = ih, PicY = PicY0, NameTop = nameTop, RowTop = rowTop, Rx = rx, Bx = bx, BtnH = BtnH0, Pw = pw, Bw = bw };
            if (c.Food != null) { b.PicY = FoodPicY; b.Ih = FoodPicH; b.NameTop = FoodPicY + FoodPicH + 4; }
            return b;
        }

        /// <summary>A catalog row's card: `pic` its furniture's drawing, placed (L.PicX, L.PicY, L.Iw x L.Ih), or "".</summary>
        public static UiSvg Card(ShopCard c, int i, double w, double h, CardBox L, string pic, bool btnHeld)
        {
            var s = new UiSvg((float)w, (float)h);
            Frame(s, w, h);
            if (pic != "") s.Raw(c.Locked ? "<g opacity=\"0.55\">" + pic + "</g>" : pic);
            Badge(s, c.Tier, c.Locked);
            // (the name in the middle of its two lines' room)
            var nl = Wrap(c.Name, NameSt, w - 20, true); if (nl.Count > 2) { nl = nl.GetRange(0, 2); nl[1] += "…"; }
            Lines(s, nl, 10, L.NameTop + (2 - nl.Count) * NameLH / 2, w - 20, NameSt, 0.5);
            Row(s, c, i, L, btnHeld);
            return s;
        }

        /// <summary>A food's card: `vbInner` its picture (FoodPic), or null.</summary>
        public static UiSvg FoodCard(ShopCard c, int i, double w, double h, CardBox L, string vbInner, bool btnHeld)
        {
            var nst = NameSt;
            var s = new UiSvg((float)w, (float)h);
            Frame(s, w, h);
            var f = FoodFit(vbInner, L.PicX, L.PicY, L.Iw, L.Ih, FoodMax);
            if (f.inner != null)
            {
                // a soft shadow it stands on, the food; locked: washed out (one shape over it, no layer) and a padlock at its
                // bottom right
                s.Raw($"<ellipse cx=\"{N(f.x + f.w / 2)}\" cy=\"{N(f.y + f.h - 2)}\" rx=\"{N(f.w * 0.42)}\" ry=\"6\" fill=\"#6b4426\" opacity=\"0.14\"/>");
                s.Drawing(f.inner, (float)f.x, (float)f.y, (float)f.w, (float)f.h, f.vb);
                if (c.Locked)
                {
                    s.Raw($"<rect x=\"{N(f.x - 3)}\" y=\"{N(f.y - 3)}\" width=\"{N(f.w + 6)}\" height=\"{N(f.h + 6)}\" fill=\"#f8ebcd\" opacity=\"0.5\"/>");
                    Padlock(s, f.x + f.w - 8, f.y + f.h - 12, 15);
                }
            }
            Badge(s, c.Tier, c.Locked);
            var nl = Wrap(c.Name, nst, w - 20, true); if (nl.Count > 2) { nl = nl.GetRange(0, 2); nl[1] += "…"; }
            Lines(s, nl, 10, L.NameTop, w - 20, nst, 0.5);
            double sub = L.NameTop + nl.Count * NameLH + 2;
            if (c.Locked)
            {
                // which fridge opens it, in the lines there's room for over the row
                var lst = T("Nunito_800ExtraBold", 11, "#8a6a4a", 13);
                int room = Math.Max(1, (int)((L.RowTop - 2 - sub) / 13));
                var ll = Wrap(c.Need ?? "", lst, w - 20, true); if (ll.Count > room) { ll = ll.GetRange(0, room); ll[room - 1] += "…"; }
                Lines(s, ll, 10, sub, w - 20, lst, 0.5);
            }
            else
            {
                var hst = T("Nunito_800ExtraBold", 12, c.Have > 0 ? "#2f7a42" : "#c0563b", 14);
                Lines(s, new List<string> { "You have " + c.Have }, 10, sub, w - 20, hst, 0.5);
            }
            Row(s, c, i, L, btnHeld);
            return s;
        }

        // the card's cream frame and its dashed inset
        static void Frame(UiSvg s, double w, double h)
        {
            s.Box(0, 0, (float)w, (float)h, new BoxStyle { Gradient = new[] { "#fbefd2", "#f4e2bc" }, Radius = 12, BorderWidth = 2, BorderColor = "#d4b685", Shadows = new[] { new Shadow("rgba(107,68,38,0.18)", 0, 2, 0) } });
            s.Box(3 + 2, 3 + 2, (float)w - 10, (float)h - 10, new BoxStyle { Radius = 8, BorderWidth = 1.5f, BorderColor = "rgba(107,68,38,0.22)", Dashed = true });
        }
        // the badge top left (the level; a food's pack)
        static void Badge(UiSvg s, string text, bool locked)
        {
            var tst = TierSt;
            float tw = UiSvg.BoxWidth(text, tst) + 10;
            s.Box(11, 10, tw, 16, new BoxStyle { Background = locked ? "#9a8f80" : "#c98d52", Radius = 5, Shadows = new[] { new Shadow("#6b4426", 0, 0, 0, 1.5f) } });
            s.Text(text, 16, 10, tst);
        }
        // the price, its coin and the button
        static void Row(UiSvg s, ShopCard c, int i, CardBox L, bool btnHeld)
        {
            var pst = PriceSt; var bst = BtnSt(c.Look);
            double rx = L.Rx, bx = L.Bx, rowTop = L.RowTop, bh = L.BtnH; float pw = L.Pw, bw = L.Bw;
            if (!c.NoPrice) s.Text(c.Price, (float)rx, (float)(rowTop + (bh - UiSvg.LineBox(pst)) / 2), pst);
            if (!c.NoPrice) s.Raw($"<defs><radialGradient id=\"cg{i}\" cx=\"0.35\" cy=\"0.3\" r=\"0.75\"><stop offset=\"0\" stop-color=\"#fff3c4\"/><stop offset=\"0.45\" stop-color=\"#f2c255\"/><stop offset=\"1\" stop-color=\"#b8862a\"/></radialGradient></defs><circle cx=\"{N(rx + pw + 4 + 8)}\" cy=\"{N(rowTop + bh / 2)}\" r=\"8.6\" fill=\"#6b4426\"/><circle cx=\"{N(rx + pw + 4 + 8)}\" cy=\"{N(rowTop + bh / 2)}\" r=\"7.6\" fill=\"url(#cg{i})\"/>");
            var bs = new BoxStyle { Radius = 7, BorderWidth = 2, BorderColor = c.Look == "lock" ? "#7a6a58" : "#6b4426", Shadows = new[] { new Shadow(c.Look == "lock" ? "#7a6a58" : "#6b4426", 0, 2, 0) } };
            if (c.Look == "lock") bs.Gradient = GREYB; else if (c.Look == "own") { bs.Gradient = GREENB; bs.GradientStops = GREENB_AT; } else { bs.Gradient = BRASS; bs.GradientStops = BRASS_AT; }
            if (btnHeld) s.Open(PressG(bx + bw / 2, rowTop + bh / 2));
            s.Box((float)bx, (float)rowTop, bw, (float)bh, bs);
            s.Text(c.BTxt, (float)bx + 14, (float)(rowTop + (bh - UiSvg.LineBox(bst)) / 2), bst);
            if (btnHeld) s.Close();
        }
        // a padlock on a cream disc (the detail's lock icon: Resources/House/shop/lock-icon), centred on (cx, cy)
        static void Padlock(UiSvg s, double cx, double cy, double r)
        {
            double k = r * 1.25 / 24, ox = cx - 12 * k, oy = cy - 12.5 * k;
            s.Raw($"<circle cx=\"{N(cx)}\" cy=\"{N(cy)}\" r=\"{N(r)}\" fill=\"#fff6e2\" stroke=\"#7a6a58\" stroke-width=\"1.5\"/>"
                + $"<g transform=\"translate({N(ox)} {N(oy)}) scale({N(k)})\" fill=\"none\" stroke=\"#5a4a3a\" stroke-width=\"3\" stroke-linecap=\"round\"><rect x=\"5\" y=\"11\" width=\"14\" height=\"10\" rx=\"2\"/><path d=\"M8 11V8a4 4 0 0 1 8 0v3\"/></g>");
        }

        // ---- a food's picture (Resources/Feed/foods/<food>.xml, as Games/Feed/FeedView reads it) ----
        /// <summary>A food's SVG as "viewBox|inside", or null.</summary>
        public static string FoodPic(string xml)
        {
            if (string.IsNullOrEmpty(xml)) return null;
            int a = xml.IndexOf("viewBox=\"", StringComparison.Ordinal), b = a < 0 ? -1 : xml.IndexOf('"', a + 9);
            int open = xml.IndexOf('>'), close = xml.LastIndexOf("</svg>", StringComparison.Ordinal);
            if (a < 0 || b < 0 || open < 0 || close < open) return null;
            return xml.Substring(a + 9, b - a - 9) + "|" + xml.Substring(open + 1, close - open - 1);
        }
        /// <summary>A food's picture fitted (at most `max` px either way) and centred in a box: its place and its parts.</summary>
        public static (double x, double y, double w, double h, string vb, string inner) FoodFit(string vbInner, double x, double y, double w, double h, double max)
        {
            int bar = vbInner?.IndexOf('|') ?? -1; if (bar < 0) return (x, y, w, h, null, null);
            string vb = vbInner.Substring(0, bar); var p = vb.Split(' ');
            double vw = 1, vh = 1;
            if (p.Length == 4) { double.TryParse(p[2], NumberStyles.Float, CultureInfo.InvariantCulture, out vw); double.TryParse(p[3], NumberStyles.Float, CultureInfo.InvariantCulture, out vh); }
            if (vw <= 0 || vh <= 0) { vw = vh = 1; }
            double k = Math.Min(Math.Min(w / vw, h / vh), max / Math.Max(vw, vh)), dw = vw * k, dh = vh * k;
            return (x + (w - dw) / 2, y + (h - dh) / 2, dw, dh, vb, vbInner.Substring(bar + 1));
        }
        /// <summary>A food's picture as part of another picture (the detail card's), fitted in a box.</summary>
        public static string FoodPicIn(string vbInner, double x, double y, double w, double h, double max)
        {
            var f = FoodFit(vbInner, x, y, w, h, max); if (f.inner == null) return "";
            return $"<svg x=\"{N(f.x)}\" y=\"{N(f.y)}\" width=\"{N(f.w)}\" height=\"{N(f.h)}\" viewBox=\"{f.vb}\" overflow=\"visible\">{f.inner}</svg>";
        }

        // ---- a card's detail (the book's tilted card): its body, W x Hh; `picIn` gives the picture placed in a box (x, y, w, h) ----
        public static UiSvg DetailBody(HouseCreatures.ShopDet d, double W, double Hh, string held, double lockIconW, Func<double, double, double, double, string> picIn)
        {
            bool fx = d.What != "";
            var wst = T("Fredoka_600SemiBold", 11, "#16668f", 13.42f); var sst = T("Fredoka_700Bold", 11, "#9a6a12", 13.42f); var lst = T("Nunito_900Black", 9, "#1e8fc4", 0, 0.81f);
            var wl = fx ? Wrap(d.What, wst, 184) : new List<string>(); var sl = fx && d.Sec != "" ? Wrap("\u2605 Secret: " + d.Sec, sst, 184) : new List<string>();
            double fxH = fx ? 5 + UiSvg.LineBox(lst) + 3 + wl.Count * 13.42 + (sl.Count > 0 ? 3 + sl.Count * 13.42 : 0) + 5 : 0, imgH = fx ? 122 : 170;
            double colH = Hh - 28, contH = imgH + (fx ? 8 + fxH : 0), cy = 14 + (colH - contH) / 2;
            var s = new UiSvg((float)W, (float)Hh);
            // the left column: the picture, then what it does
            var pic = picIn(14 + 12, cy, 196, imgH) ?? ""; if (pic != "") s.Raw(pic);
            if (fx)
            {
                double fy = cy + imgH + 8;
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
            foreach (var (kind, by) in DetButtons(d, Hh))
            {
                bool pr = kind == held; if (pr) s.Open(PressG(rx + rw / 2, by + 18));
                if (kind == "lock")
                {
                    s.Box((float)rx, (float)by, (float)rw, 36, new BoxStyle { Gradient = GREYB, Radius = 8, BorderWidth = 2, BorderColor = "#7a6a58" });
                    var ls = T("Fredoka_700Bold", 14, "#5a4a3a"); double liw = lockIconW; float tw = UiSvg.BoxWidth(d.LockTxt, ls);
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
        }
        /// <summary>The buttons at the bottom of the detail's right column (top to bottom: locked, buy, place), each 36 high, gap 7.</summary>
        public static List<(string kind, double y)> DetButtons(HouseCreatures.ShopDet d, double H)
        {
            var ks = new List<string>(); if (d.Locked) ks.Add("lock"); if (d.CanBuy) ks.Add("buy"); if (d.HasPlace) ks.Add("place");
            double y = H - 14 - (ks.Count * 36 + Math.Max(0, ks.Count - 1) * 7); var o = new List<(string, double)>();
            foreach (var k in ks) { o.Add((k, y)); y += 36 + 7; }
            return o;
        }

        // ---- a category's tab (under the cards, from the left page's left; 2026-12-12 the user: "increase the size of the
        // filters at the bottom": 28 high, 13.5 px letters, were 21 and 10.5) ----
        static readonly TextStyle TabSt = T("Fredoka_700Bold", 13.5f, "#5b3418", 13.5f);
        public const float TabH = 28, TabPad = 12, TabGap = 6;
        public const double TabsX = 16 + 20, TabsY = CardTop + CardH + 6;
        public static float TabW(string label) => UiSvg.BoxWidth(label, TabSt) + 2 * TabPad;
        /// <summary>Where a tab `w` wide goes when the last one ended at `x` (+ TabGap): one that would cross the spine goes on
        /// from the right page's edge.</summary>
        public static double TabAt(double x, float w) => x < Spine && x + w > Spine - 10 ? Spine + 13 : x;
        public static UiSvg Tab(string label, bool on, bool any)
        {
            var st = TabSt; float w = TabW(label);
            var s = new UiSvg(w, TabH); var bs = new BoxStyle { Radius = 8, BorderWidth = 2, BorderColor = "#6b4426", Shadows = new[] { new Shadow(on ? "#6b4426" : "rgba(107,68,38,0.35)", 0, 2.5f, 0) }, Opacity = any ? 1 : 0.45f };
            if (on) { bs.Gradient = BRASS; bs.GradientStops = BRASS_AT; } else bs.Background = "#fff6e2";
            s.Box(0, 0, w, TabH, bs); var t2 = T(st.Font, st.Size, st.Color, st.LineHeight); t2.Opacity = any ? 1 : 0.45f; s.Text(label, TabPad, (TabH - 13.5f) / 2, t2); return s;
        }
    }
}
