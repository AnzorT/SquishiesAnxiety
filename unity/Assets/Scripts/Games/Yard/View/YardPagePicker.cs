// Who plays the yard games (2026-12-24, the user: a character picker on the page): a pill top right with the player's
// picture and name; tapped, a panel over the page with every owned creature as a card, dragged sideways: the player
// first, then the ones ready to play, then the ones too worn out (HouseNeeds.CantPlay: grey, "Too hungry"), whose tap
// says what helps. A ready one's tap makes it the player. Tapping beside the panel, its X or Android's back closes it.
// OPTIMIZATION.md: a card's SVG is made once (PageDraw.Keyed) and moved; only the cards in view are drawn, at most two
// new ones a frame; its pictures are freed as it closes (YardScreen). Plain C# (tools/unity/pages-test `pick`).
using System;
using System.Collections.Generic;
using System.Linq;
using SquishSquad.Menu;
using SquishSquad.Ui;
using SquishSquad.Vector;

namespace SquishSquad.Games.Yard.View
{
    public sealed partial class YardPageModel
    {
        /// <summary>A creature that can be picked: Word why it can't play ("hungry"; null: ready), Text what helps.</summary>
        public sealed class Pick { public string Key, Name, Word, Text; public PagePic Still; }
        /// <summary>The player's own (null: no pill, as the app's page).</summary>
        public Pick Player;
        /// <summary>Everyone to pick from, asked as the panel opens.</summary>
        public Func<List<Pick>> Picks;
        public Action<Pick> OnPick;
        /// <summary>The pictures' names start with this (YardScreen's ResolveRes: Characters/).</summary>
        public const string StillRes = "@";
        public const string CardKey = PageDraw.Keyed + "pick:";

        public bool Picking => _picks != null;
        List<Pick> _picks; double _pickS, _pickAt;
        readonly Dictionary<string, PageDraw> _cards = new Dictionary<string, PageDraw>();
        string _pDownOn; double _px0, _ps0, _pVel, _pLx, _pLt, _pGlide; bool _pDown, _pDrag;

        const double TW = 88, TH = 108, TG = 9, PY = 62, PH = 282;
        double PX => 34; double PW => G.PgW - 2 * PX;
        double RowY => PY + 46;
        double PickMax => Math.Max(0, (_picks.Count + 1) / 2 * (TW + TG) - TG + 28 - PW);
        (double x, double y) CardAt(int i) => (PX + 14 + i / 2 * (TW + TG) - _pickS, RowY + i % 2 * (TH + TG));
        double[] PlayerBox => new[] { G.PgW - 172, 14, 156, 40.0 };
        double[] CloseBox => new[] { PX + PW - 44, PY + 8, 32, 32.0 };

        public void OpenPicker(double now)
        {
            var all = Picks?.Invoke(); if (all == null || all.Count == 0) return;
            _picks = all.OrderBy(p => p.Key == Player?.Key ? 0 : p.Word == null ? 1 : 2).ToList();
            _pickS = 0; _pGlide = 0; _pickAt = now; _pDown = false; _pDownOn = null; _cards.Clear();
        }
        public void ClosePicker() { _picks = null; _cards.Clear(); _pDown = false; _pDownOn = null; }

        void DrawPlayer(List<PageDraw> d)
        {
            if (Player == null) return;
            var b = PlayerBox; int c0 = d.Count; string name = Player.Name;
            d.Add(G.Svg("who:" + name, b[0], b[1], b[2], b[3], (s, x, y) =>
            {
                float w = (float)b[2], h = (float)b[3];
                s.Box(x, y, w, h, new BoxStyle { Gradient = new[] { "#fff3b8", "#ffd45a", "#f0a828" }, Radius = 999, BorderWidth = 2.5f, BorderColor = PageText.Ink, Shadows = new[] { new Shadow(PageText.Ink, 0, 3, 0) } });
                Fit(s, name, x + 42, y + 5, w - 56, PageText.OnGold(13));
                Fit(s, "CHANGE", x + 42, y + 21, w - 56, new TextStyle { Font = "Nunito_800ExtraBold", Size = 9, Color = "#8a5a12", LetterSpacing = 0.8f });
            }, 6));
            Still(d, Player, b[0] + 23, b[1] + 35, 32, 30);
            if (Held == Hit.Player) G.Shrink(d, c0, b[0] + b[2] / 2, b[1] + b[3] / 2);
        }

        // a creature's picture, unstretched, its feet at (cx, bottom) pu
        void Still(List<PageDraw> d, Pick p, double cx, double bottom, double w, double h, bool faint = false)
        {
            var s = p.Still; if (s?.size == null || s.size.Length < 2 || s.size[0] <= 0 || s.size[1] <= 0) return;
            double k = Math.Min(w / s.size[0], h / s.size[1]);
            d.Add(new PageDraw
            {
                Key = "still:" + p.Key, Res = StillRes + s.res, W = s.size[0], H = s.size[1], U0 = 0, V0 = 0, U1 = 1, V1 = 1, Opacity = faint ? 0.55 : 1,
                M = Affine.Translate((cx - s.size[0] * k / 2) * G.Pu, (bottom - s.size[1] * k) * G.Pu) * Affine.ScaleBy(k * G.Pu, k * G.Pu),
            });
        }
        static void Fit(UiSvg s, string text, float x, float y, float w, TextStyle st)
        {
            float line = UiSvg.LineBox(st), tw = UiSvg.BoxWidth(text, st); if (tw > w) st.Size *= w / tw;
            s.Text(text, x, y + (line - UiSvg.LineBox(st)) / 2, st, w, 0.5f);
        }

        void DrawPicker(List<PageDraw> d, double now)
        {
            if (_picks == null) return;
            if (!_pDown && Math.Abs(_pGlide) > 0.2) { _pickS = Math.Max(0, Math.Min(PickMax, _pickS + _pGlide)); _pGlide *= 0.93; }
            double op = Math.Max(0, Math.Min(1, (now - _pickAt) / 140)); int from = d.Count;
            // (the dim: a few px stretched, not a whole-screen drawing)
            d.Add(new PageDraw { Key = CardKey + "dim", Svg = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"8\" height=\"8\"><rect width=\"8\" height=\"8\" fill=\"#2a1206\" fill-opacity=\"0.6\"/></svg>", SvgScale = 1, W = 8, H = 8, U0 = 0, V0 = 0, U1 = 1, V1 = 1, Opacity = 1, M = Affine.Translate(-G.W * 0.2, -G.H * 0.2) * Affine.ScaleBy(G.W * 1.4 / 8, G.H * 1.4 / 8) });
            d.Add(At("panel", PX, PY, PW, PH, 6, (s, x, y) =>
            {
                s.Box(x, y, (float)PW, (float)PH, new BoxStyle { Gradient = new[] { "#fff6e4", "#f1d9b2" }, Radius = 20, BorderWidth = 3.5f, BorderColor = PageText.Ink, Shadows = new[] { new Shadow(PageText.Ink, 0, 4, 0) } });
                Fit(s, "Who's playing?", x + 60, y + 10, (float)PW - 120, PageText.OnGold(19));
            }));
            int c0 = d.Count; var cb = CloseBox;
            d.Add(At("x", cb[0], cb[1], 32, 32, 3, (s, x, y) =>
            {
                s.Box(x, y, 32, 32, new BoxStyle { Gradient = new[] { "#ff9d6b", "#e8623a" }, Radius = 16, BorderWidth = 2.5f, BorderColor = PageText.Ink });
                s.Raw($"<path d=\"M{UiSvg.F(x + 11)} {UiSvg.F(y + 11)}l10 10m0 -10l-10 10\" stroke=\"#fff6e2\" stroke-width=\"3.4\" stroke-linecap=\"round\" fill=\"none\"/>");
            }));
            if (_pDown && !_pDrag && _pDownOn == "x") G.Shrink(d, c0, cb[0] + 16, cb[1] + 16);
            int row = d.Count, made = 0;
            for (int i = 0; i < _picks.Count; i++)
            {
                var (x, y) = CardAt(i); if (x > PX + PW || x + TW < PX) continue;
                var p = _picks[i]; bool me = p.Key == Player?.Key;
                if (!_cards.ContainsKey(p.Key) && ++made > 2) continue;
                int c1 = d.Count;
                d.Add(At(p.Key, x, y, TW, TH, 2, (s, sx, sy) => Card(s, sx, sy, p, me)));
                Still(d, p, x + TW / 2, y + 66, 68, 56, p.Word != null);
                if (_pDown && !_pDrag && _pDownOn == p.Key) G.Shrink(d, c1, x + TW / 2, y + TH / 2);
            }
            G.ClipTo(d, row, PX + 5, RowY - 4, PW - 10, PH - 48);
            if (op < 1) for (int i = from; i < d.Count; i++) { var q = d[i]; q.Opacity *= op; d[i] = q; }
        }

        // a drawing of the panel made once, then only placed (on whole px)
        PageDraw At(string id, double x, double y, double w, double h, double margin, Action<UiSvg, float, float> draw)
        {
            if (!_cards.TryGetValue(id, out var c)) _cards[id] = c = G.Svg(CardKey + id, margin, margin, w, h, draw, margin);
            c.M = Affine.Translate(Math.Round((x - margin) * G.Pu), Math.Round((y - margin) * G.Pu));
            return c;
        }

        static void Card(UiSvg s, float x, float y, Pick p, bool me)
        {
            float w = (float)TW, h = (float)TH - 3; bool ok = p.Word == null;
            s.Box(x, y + 3, w, h, new BoxStyle { Background = me ? "#a5540c" : PageText.Ink, Radius = 14 });
            s.Box(x, y, w, h, new BoxStyle { Gradient = ok ? new[] { "#fffaf0", "#f6e3c4" } : new[] { "#e6dfd8", "#c9beb3" }, Radius = 14, BorderWidth = me ? 4 : 2.5f, BorderColor = me ? "#ffb01f" : PageText.Ink });
            s.Box(x + 7, y + 7, w - 14, 61, new BoxStyle { Gradient = ok ? new[] { "#dff3d2", "#b5dba0" } : new[] { "#d5ccc4", "#b5aaa0" }, Radius = 10 });
            Fit(s, p.Name, x + 6, y + 70, w - 12, new TextStyle { Font = "Fredoka_700Bold", Size = 12, Color = "#4a2a18" });
            Fit(s, ok ? me ? "Playing" : "Ready!" : "Too " + p.Word, x + 6, y + 86, w - 12, new TextStyle { Font = "Nunito_800ExtraBold", Size = 10, Color = ok ? "#33701f" : "#a5341c" });
        }

        // ---- its touches: true when the tap did something to hear ----
        string PickHit(double px, double py)
        {
            double x = px / G.Pu, y = py / G.Pu;
            if (PageGeom.In(CloseBox, x, y)) return "x";
            if (x < PX || x > PX + PW || y < PY || y > PY + PH) return "out";
            if (y >= RowY - 4 && y <= PY + PH - 6) for (int i = 0; i < _picks.Count; i++) { var (cx, cy) = CardAt(i); if (x >= cx && x < cx + TW && y >= cy && y < cy + TH) return _picks[i].Key; }
            return "";
        }
        public void PickDown(double px, double py, double now) { _pDown = true; _pDrag = false; _pDownOn = PickHit(px, py); _px0 = _pLx = px; _pLt = now; _ps0 = _pickS; _pVel = _pGlide = 0; }
        public void PickMove(double px, double now)
        {
            if (!_pDown) return;
            if (!_pDrag && Math.Abs(px - _px0) > 8 * G.Pu / 2) _pDrag = true;
            if (!_pDrag) return;
            _pickS = Math.Max(0, Math.Min(PickMax, _ps0 - (px - _px0) / G.Pu));
            _pVel = (px - _pLx) / Math.Max(1, now - _pLt) / G.Pu; _pLx = px; _pLt = now;
        }
        public bool PickUp(double px, double py, double now)
        {
            if (!_pDown) return false;
            _pDown = false;
            if (_pDrag) { _pGlide = -_pVel * 16; return false; }
            string on = PickHit(px, py); if (on != _pDownOn || on == "") return false;
            if (on == "x" || on == "out") { ClosePicker(); return true; }
            var p = _picks.Find(q => q.Key == on);
            if (p.Word != null) { Toast(p.Text, now); return false; }
            bool same = p.Key == Player?.Key; ClosePicker(); ToastText = null; if (!same) { Player = p; OnPick?.Invoke(p); }
            return true;
        }
        public void PickWheel(double v) { if (_picks != null) { _pGlide = 0; _pickS = Math.Max(0, Math.Min(PickMax, _pickS + v)); } }
    }
}
