// HOUSE DESIGN (2026-12-29: Common/IslandLook): the orb under the menu's gear opens it over the menu. A card for the classic
// house and one for each group's: its picture, its name, and under it IN USE, USE, or how many of the group's characters
// the player has, under a padlock. USE puts it on: the house behind is painted again as soon as its picture is drawn (the
// menu's StepLook), then the screen goes and shows it. Pure C#: tools/unity/unlock-test draws it (frames, case "designs").
// Each piece is drawn once and only moved, scaled and faded after that; two are brought in a frame; the same objects every
// frame (OPTIMIZATION.md).
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Screens.Kit;

namespace SquishSquad.Screens
{
    public sealed class LookPickerView : IScreenView
    {
        public readonly float W, H;
        public Action OnClose;
        /// <summary>USE pressed (null: the classic house).</summary>
        public Action<string> OnPick;
        /// <summary>A locked card pressed (developer mode: its unlock is played); null: it only rattles.</summary>
        public Action<string> OnLocked;
        /// <summary>The house behind shows the design picked: the screen may go.</summary>
        public Func<bool> Painted;

        const float EDGE = 24, GAP = 14, P = 9, NAME_H = 28, FOOT = 48, R_CARD = 16, R_WIN = 10, MAX_CW = 215, TITLE = 34;
        const double IN_MS = 320, STEP = 55, OUT_MS = 220, SEEN_MS = 650, WAIT_MS = 5000, RATTLE = 420;

        sealed class Card
        {
            public string Id; public bool Mine;
            public ScreenPiece Frame, Pic, Rim, Tint, Shackle, Body, Count, Used, Lip, Face;
            public readonly float[] Clip = new float[5];
            public float X;
            public double RattleAt = -1e9;
        }
        readonly List<Card> _cards = new List<Card>();
        readonly CardArt.ButtonLook _use = new CardArt.ButtonLook("green", "USE", 16, 26, 4);
        readonly float _useW, _useH, _useRw, _useRh;   // (worked out once: ButtonLook measures its word on each read)
        ScreenPiece _scrim, _title, _hint, _close;
        readonly List<ScreenPiece> _order = new List<ScreenPiece>(), _list = new List<ScreenPiece>();
        readonly HashSet<ScreenPiece> _in = new HashSet<ScreenPiece>();
        readonly float _cw, _ch, _pw, _ph, _titleY, _rowY, _hintY, _closeX;
        const float CloseY = 10;

        readonly Ticker _t;
        readonly double _t0;
        string _using;
        double _pickedAt = -1, _outAt = -1;
        bool _closed;
        int _press = -1; bool _pressClose;

        public LookPickerView(IDictionary<string, object> profile, string current, float w, float h, Ticker ticker)
        {
            W = w; H = h; _t = ticker; _t0 = ticker.Now; _using = current;
            _useW = _use.W; _useH = _use.H; _useRw = _use.RingW; _useRh = _use.RingH;
            var have = new List<(string id, bool mine, int n, int all)> { (null, true, 0, 0) };
            foreach (var id in IslandLook.Ids)
            {
                var (n, all) = IslandLook.Count(profile, id);
                bool mine = IslandLook.Mine(profile, id);
                if (mine || all > 0) have.Add((id, mine, n, all));   // (not a group that isn't out)
            }
            int c = have.Count;
            _cw = Math.Min(MAX_CW, (W - 2 * EDGE - (c - 1) * GAP) / c);
            _pw = _cw - 2 * P; _ph = _pw * 508 / 900;
            _ch = P + _ph + 4 + NAME_H + FOOT + P - 3;
            var (tw, th) = LetteringSize("HOUSE DESIGN", TITLE);
            var hint = TextBox(Array.Exists(IslandLook.Ids, id => IslandLook.Rainbow(id) != null) ? "Collect a whole group, rainbow character too, to get its design!" : "Collect a whole group to get its design!", Halo(14));
            float total = th + 8 + _ch + 10 + hint.H;
            _titleY = Math.Max(8, (H - total) / 2); _rowY = _titleY + th + 8; _hintY = _rowY + _ch + 10;
            _closeX = W - 52;   // (over the menu's gear)

            _scrim = new ScreenPiece { Id = "l-scrim", Solid = "rgba(40,18,4,0.6)", W = W, H = H, Margin = 0 };
            var ts = new UiSvg(tw, th); Lettering(ts, "HOUSE DESIGN", "gold", TITLE, 0, 0);
            _title = Make("l-title", ts.Markup, tw, th, 8);
            _hint = Make("l-hint", hint.Markup, hint.W, hint.H, 4);
            _close = Make("l-close", Xml("round-close"), 36, 40, 12);
            string rim = Rim(), tint = new UiSvg(_pw, _ph).Box(0, 0, _pw, _ph, new BoxStyle { Background = "rgba(26,12,44,0.5)", Radius = R_WIN }).Markup,
                shackle = LockShackle(), body = LockBody(), lip = _use.LipMarkup(), face = _use.FaceMarkup();
            var used = Used();
            for (int i = 0; i < c; i++)
            {
                var (id, mine, n, all) = have[i]; string k = "l" + i + "-";
                var card = new Card { Id = id, Mine = mine, X = W / 2 + (i - (c - 1) / 2f) * (_cw + GAP) };
                card.Frame = Make(k + "frame", Frame(IslandLook.Name(id)), _cw, _ch, 8);
                card.Pic = new ScreenPiece { Id = k + "pic", Picture = IslandLook.Card(id), W = _pw, H = _ph, Margin = 0, Clip = card.Clip };
                card.Rim = Make(k + "rim", rim, _pw + 6, _ph + 6, 1);
                if (mine)
                {
                    card.Used = Make(k + "used", used.Markup, used.W, used.H, 4);
                    card.Lip = Make(k + "lip", lip, _useRw, _useRh, 2); card.Face = Make(k + "use", face, _useRw, _useRh, 2);
                }
                else
                {
                    card.Tint = Make(k + "tint", tint, _pw, _ph, 0);
                    card.Shackle = Make(k + "shackle", shackle, SHACKLE, SHACKLE, 3); card.Body = Make(k + "body", body, LOCK_W, LOCK_H, 4);
                    var s = Progress(n, all); card.Count = Make(k + "count", s.Markup, s.W, s.H, 4);
                }
                _cards.Add(card);
            }
            _order.Add(_scrim); _order.Add(_title); _order.Add(_close);
            foreach (var a in _cards)
                foreach (var p in new[] { a.Frame, a.Pic, a.Rim, a.Tint, a.Shackle, a.Body, a.Count, a.Used, a.Lip, a.Face }) if (p != null) _order.Add(p);
            _order.Add(_hint);
            Audio.Snd.Play("popOpen");
        }

        static ScreenPiece Make(string id, string svg, float w, float h, float margin) => new ScreenPiece { Id = id, Svg = svg, W = w, H = h, Margin = margin };

        // ---- the drawings ------------------------------------------------------------------------------------------
        string Frame(string name)
        {
            var s = new UiSvg(_cw, _ch);
            Plaque(s, 0, 0, _cw, _ch, "wood", R_CARD, 3, 2, 4);
            s.Box(P - 2, P - 2, _pw + 4, _ph + 4, new BoxStyle { Background = "#4a260c", Radius = R_WIN + 2 });
            var t = Ink(18);
            s.Text(name, 0, P + _ph + 5 + (NAME_H - LH(t)) / 2, t, _cw, 0.5f);
            return s.Markup;
        }
        string Rim()
        {
            var s = new UiSvg(_pw + 6, _ph + 6);
            s.Raw($"<rect x=\"1.5\" y=\"1.5\" width=\"{F(_pw + 3)}\" height=\"{F(_ph + 3)}\" rx=\"{F(R_WIN + 1.5f)}\" fill=\"none\" stroke=\"#5a3010\" stroke-width=\"3\"/>");
            s.Raw($"<rect x=\"3\" y=\"3\" width=\"{F(_pw)}\" height=\"{F(_ph)}\" rx=\"{F(R_WIN)}\" fill=\"none\" stroke=\"#ffd474\" stroke-width=\"2.2\"/>");
            return s.Markup;
        }
        // a green tick and IN USE
        static UiSvg Used()
        {
            var t = Ink(17); float w = Kit.W("IN USE", t), h = Math.Max(24, LH(t));
            var s = new UiSvg(24 + 7 + w, h);
            float y = h / 2;
            s.Raw($"<circle cx=\"12\" cy=\"{F(y)}\" r=\"10.6\" fill=\"#3ddc97\" stroke=\"#0d5a38\" stroke-width=\"2.2\"/><path d=\"M7.2 {F(y + 0.4f)} L10.8 {F(y + 4)} L17 {F(y - 3.4f)}\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"3.2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
            s.Text("IN USE", 31, (h - LH(t)) / 2, t);
            return s;
        }
        // how many of the group's characters: a gold bar with "12 / 19" on it
        UiSvg Progress(int n, int all)
        {
            float w = _pw - 12; const float h = 22;
            var s = new UiSvg(w, h);
            s.Box(0, 0, w, h, new BoxStyle { Background = "#4a260c", Radius = 999 });
            s.Box(2, 2, w - 4, h - 4, new BoxStyle { Background = "#8a5a32", Radius = 999 });
            float f = all > 0 ? Math.Min(1, n / (float)all) * (w - 4) : 0;
            if (n > 0) s.Box(2, 2, Math.Max(h - 4, f), h - 4, new BoxStyle { Gradient = new[] { "#fff1b0", "#ffd650", "#f6a524" }, GradientStops = new[] { 0f, 0.45f, 1 }, Radius = 999 });
            var t = Ink(15);
            s.Text(n + " / " + all, 0, (h - LH(t)) / 2, t, w, 0.5f);
            return s;
        }

        // ---- the pointer ------------------------------------------------------------------------------------------
        bool Up => _outAt < 0 && _pickedAt < 0 && _t.Now - _t0 > 200;
        bool OnClosePad(float x, float y) => x >= _closeX - 10 && x < _closeX + 46 && y >= CloseY - 10 && y < CloseY + 50;
        int Hit(float x, float y)
        {
            if (y < _rowY || y >= _rowY + _ch) return -1;
            for (int i = 0; i < _cards.Count; i++) if (Math.Abs(x - _cards[i].X) <= _cw / 2) return i;
            return -1;
        }
        public void Down(float x, float y)
        {
            _press = -1; _pressClose = false;
            if (!Up) return;
            _pressClose = OnClosePad(x, y);
            if (!_pressClose) _press = Hit(x, y);
            _downOut = !_pressClose && _press < 0;
        }
        bool _downOut;
        public void Move(float x, float y)
        {
            if (_press >= 0 && Hit(x, y) != _press) _press = -1;
            if (_pressClose && !OnClosePad(x, y)) _pressClose = false;
        }
        void IScreenView.Up(float x, float y)
        {
            int p = _press; bool close = _pressClose || (_downOut && Hit(x, y) < 0);
            _press = -1; _pressClose = _downOut = false;
            if (!Up) return;
            if (close) { Audio.Snd.Play("sfx/back"); Close(); return; }
            if (p < 0) return;
            var c = _cards[p];
            if (!c.Mine)
            {
                Audio.Snd.Play("sd_locked"); c.RattleAt = _t.Now;
                OnLocked?.Invoke(c.Id);
                return;
            }
            if (c.Id == _using) { Audio.Snd.Play("tap"); return; }
            Audio.Snd.Play("sparkle");
            _using = c.Id; _pickedAt = _t.Now;
            OnPick?.Invoke(c.Id);
        }
        /// <summary>A card's middle (dp: a test's tap).</summary>
        public (float x, float y) CardMid(int i) => (_cards[i].X, _rowY + _ch / 2);

        public void Close() { if (_outAt < 0) _outAt = _t.Now; }

        // ---- each frame -------------------------------------------------------------------------------------------
        static double Clamp01(double v) => v < 0 ? 0 : v > 1 ? 1 : v;
        static readonly Func<double, double> OutBack = Easing.Out(Easing.Back(1.5)), OutQuad = Easing.Out(Easing.Quad);
        Action _fireDone;
        void FireDone() => OnClose?.Invoke();

        void Put(ScreenPiece p, Affine m, double op) { p.Transform = m; p.Opacity = _in.Contains(p) ? (float)op : 0; _list.Add(p); }

        public List<ScreenPiece> Pieces()
        {
            double now = _t.Now, t = now - _t0;
            int brought = 0;
            foreach (var p in _order) if (!_in.Contains(p)) { _in.Add(p); if (++brought == 2) break; }
            _list.Clear();
            // picked: it's seen on its card, and gone once the house behind has it (or never comes)
            if (_pickedAt >= 0 && _outAt < 0 && now - _pickedAt >= SEEN_MS && (Painted == null || Painted() || now - _pickedAt > WAIT_MS)) _outAt = now;
            double all = _outAt < 0 ? 1 : 1 - Clamp01((now - _outAt) / OUT_MS);
            if (_outAt >= 0 && !_closed && now - _outAt >= OUT_MS) { _closed = true; _t.SetTimeout(_fireDone ??= FireDone, 0); }

            Put(_scrim, Affine.Identity, OutQuad(Clamp01(t / 220)) * all);
            Put(_title, Affine.Translate(W / 2 - _title.W / 2, _titleY), Clamp01(t / 180) * all);
            Put(_close, Affine.Translate(_closeX, CloseY) * Shrink(_pressClose, 36, 40), Clamp01(t / 180) * all);
            for (int i = 0; i < _cards.Count; i++) CardPieces(i, t, now, all);
            Put(_hint, Affine.Translate(W / 2 - _hint.W / 2, _hintY), Clamp01((t - 300) / 200) * all);
            return _list;
        }

        static Affine Shrink(bool held, float w, float h) => held ? About(w, h, Affine.ScaleBy(0.92, 0.92)) : Affine.Identity;

        void CardPieces(int i, double t, double now, double all)
        {
            var c = _cards[i];
            double at = 60 + i * STEP, p = Clamp01((t - at) / IN_MS), k = t < at ? 0.7 : 0.7 + 0.3 * OutBack(p), op = Clamp01((t - at) / 140) * all;
            bool held = _press == i, inUse = c.Mine && c.Id == _using;
            if (held) k *= 0.96;
            // just put on: a hop
            if (inUse && _pickedAt >= 0) k *= 1 + 0.06 * Math.Sin(Math.PI * Clamp01((now - _pickedAt) / 300));
            var M = Affine.Translate(c.X, _rowY + _ch / 2) * Affine.ScaleBy(k, k) * Affine.Translate(-_cw / 2, -_ch / 2);
            float kk = (float)k;
            c.Clip[0] = c.X + (P - _cw / 2) * kk; c.Clip[1] = _rowY + _ch / 2 + (P - _ch / 2) * kk; c.Clip[2] = _pw * kk; c.Clip[3] = _ph * kk; c.Clip[4] = R_WIN * kk;
            Put(c.Frame, M, op);
            Put(c.Pic, M * Affine.Translate(P, P), op);
            if (c.Tint != null) Put(c.Tint, M * Affine.Translate(P, P), op);
            Put(c.Rim, M * Affine.Translate(P - 3, P - 3), op);
            float fy = P + _ph + 5 + NAME_H;   // the foot
            if (!c.Mine)
            {
                double r = now - c.RattleAt, a = r < RATTLE ? 1 - r / RATTLE : 0;
                var L = M * Affine.Translate(P + _pw / 2, P + _ph / 2 + 8) * Affine.Rotate(Math.Sin(r * 0.05) * 14 * a) * Affine.ScaleBy(0.9, 0.9);
                Put(c.Shackle, L * Affine.Translate(-SHACKLE / 2, -LOCK_H / 2 - SHACKLE + 11), op);
                Put(c.Body, L * Affine.Translate(-LOCK_W / 2, -LOCK_H / 2), op);
                Put(c.Count, M * Affine.Translate(_cw / 2 - c.Count.W / 2, fy + (FOOT - c.Count.H) / 2 - 3), op);
                return;
            }
            Put(c.Used, M * Affine.Translate(_cw / 2 - c.Used.W / 2, fy + (FOOT - c.Used.H) / 2 - 3), inUse ? op : 0);
            var B = M * Affine.Translate(_cw / 2 - _useW / 2, fy + (FOOT - _useH) / 2) * Shrink(held, _useRw, _useRh);
            Put(c.Lip, B * Affine.Translate(0, CardArt.ButtonLook.Lip), inUse ? 0 : op);
            Put(c.Face, B, inUse ? 0 : op);
        }
    }
}
