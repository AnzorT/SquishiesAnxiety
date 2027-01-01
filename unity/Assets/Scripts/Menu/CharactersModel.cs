// The Characters page (webgame/app/menu.js §5 M.characters) and its loading screen (gatherSquad, "Gathering your
// squad"), as plain C#: what the page shows for the player (the creatures owned, the one in use, the one looked at),
// where every piece is and how it moves, as a list of draws (CharactersPageKit.cs). No UnityEngine here:
// tools/unity/pages-test draws the same list outside Unity and compares it with the app's screenshots;
// CharactersPage puts it on screen and saves the choice.
//
// The page (pu): the rays behind the platform turning (60 s a turn, sqSpin); the platform at (326, 190): its gold side,
// its plate turning (12 s a turn) and its 16 lights riding round its rim (bulbRun: 49 keyframes, linear); the creature
// over it at (351, 68) 150 x 150 (CharactersPage draws its live rig over the page; its still when the rig can't run), popping in when another is
// picked (sqPop .55s cubic-bezier(.2,1.4,.4,1)), greyed (.sil) when not owned; its name plate under the platform and
// its rarity under the name, smaller (2026-12-12, the user: "remove [the group], and put the rarity of the character
// below his name and smaller than the size of the name"; the spotlight lifted to make room: Lift); to the
// platform's left the stand (2026-12-28: DrawStand), its front the gold button: GET <NAME> (not owned), that creature's own
// chest standing on it, or CHOOSE <NAME> (owned, not in use); the row of cards at 284 to the bottom
// (rarity by rarity, Common first, since 2026-12-31: the user, "show everyone together", it was group by group; a line
// between two), dragged sideways (dragRow), the arrows at its ends jumping a rarity (380 ms ease-in-out), and over it one
// line of buttons, All, the rarities and the groups, that show one of them (CharactersFilter, 2027-01-01). A tap on a card
// picks it; CHOOSE puts it in front of the house (the app's toast at the bottom right for 2.4 s) and the page stays
// (CharactersPage: the creature cheers, IN USE moves to its card). MOVES at the top right opens the creature's moves
// as a list down the right side (CharactersMoves).
// The loading screen over it while it opens: five of the player's creatures dealt from the deck (one every 200 ms
// from 160 ms, each turned over 300 ms after it lands; the middle card, the one that stays on the deck, dealt last and
// turned over last, once the others have: 2026-12-05, Deal), the deck one card thinner for each card dealt (5, 4, 3, 2,
// 1: the user, 2026-12-12, "it should decrease 1 by 1 and start with 5 cards"), a tip changing every 2.8 s (no progress
// bar since 2026-11-16, the user: "remove the progress bars"); once the page is ready (Unity: at once), 1.9 s have
// passed and the last card has rested face up for 190 ms, the cards fly up and fade, then the screen fades.
using System;
using System.Collections.Generic;
using System.Globalization;
using SquishSquad.Ui;
using SquishSquad.Vector;

namespace SquishSquad.Menu
{
    public sealed class CharactersModel
    {
        public enum HitKind { None, Back, Prev, Next, Act, Card, Moves, Move, Filter }

        public readonly CharactersLayout L;
        public readonly PageGeom G;
        public readonly DragScroll Row = new DragScroll();
        public readonly double OpenedAt;
        readonly HashSet<string> _owned;
        public string InUse { get; private set; }
        public string Pick { get; private set; }
        /// <summary>CHOOSE: the creature to put in front of the house.</summary>
        public Action<string> OnChoose;
        /// <summary>GET &lt;NAME&gt;: to the Shop's chests.</summary>
        public Action OnShop;
        /// <summary>Whether a creature comes from the season's pass and no chest (CharactersPage: the Shop's roster).</summary>
        public Func<string, bool> FromPass;
        /// <summary>When the endless motions count from (the tests hold them where the app's screenshot has them).</summary>
        public double EndlessEpoch;
        double _popAt = double.NegativeInfinity;
        string _toast; double _toastAt = -1;
        int _tip;
        readonly List<CharactersLayout.Creature> _all = new List<CharactersLayout.Creature>();
        readonly Dictionary<string, CharactersLayout.Creature> _byKey = new Dictionary<string, CharactersLayout.Creature>();
        /// <summary>The row's sections (a rarity each) and the buttons over it (CharactersFilter).</summary>
        public readonly CharactersFilter Filter;
        string _pressed; double _pressAt, _releaseAt = double.NegativeInfinity; string _released;

        public CharactersModel(CharactersLayout layout, double screenW, double screenH, IEnumerable<string> owned, string inUse, double now, int tip = 0)
        {
            L = layout;
            G = new PageGeom(layout.reference, screenW, screenH);
            OpenedAt = EndlessEpoch = now;
            _owned = new HashSet<string>(owned ?? new string[0]);
            foreach (var c in layout.roster) { _all.Add(c); _byKey[c.key] = c; }
            InUse = inUse != null && _byKey.ContainsKey(inUse) ? inUse : _all.Count > 0 ? _all[0].key : null;
            Pick = InUse;
            ClientW = Math.Floor(G.PgW + 0.5);
            Filter = new CharactersFilter(layout, G, ClientW, Owns);
            Laid();
            // the picked card in the middle of the row
            CharactersFilter.Card pc = null;
            foreach (var c in Filter.All) if (c.Who.key == Pick) pc = c;
            // (menu.js measures it on screen, k = the row's width / its clientWidth; Chrome keeps whole page px)
            if (pc != null) { Row.Value = Math.Max(0, Math.Floor(pc.X * ClientW / G.PgW - (ClientW - pc.W) / 2 + 0.5)); Row.Clamp(); }
            _tip = Math.Max(0, tip) % Math.Max(1, layout.gs?.tips?.Length ?? 1);
            _deal = DealList();
        }

        public readonly double ClientW;
        public bool Owns(string key) => key != null && _owned.Contains(key);

        /// <summary>The player's creatures changed (the profile): owned and in use.</summary>
        public void SetOwned(IEnumerable<string> owned, string inUse)
        {
            _owned.Clear();
            foreach (var k in owned) _owned.Add(k);
            if (inUse != null && _byKey.ContainsKey(inUse)) InUse = inUse;
            Filter.Recount();
        }

        // ---- taps ------------------------------------------------------------------------------------------------------
        public HitKind HitTest(double xPx, double yPx, out string key)
        {
            key = null;
            double x = xPx / G.Pu, y = yPx / G.Pu;
            if (Loading(_lastNow)) return HitKind.None;   // (the loading screen covers the page, its back orb too)
            if (PageGeom.In(Arr(L.back), x, y)) return HitKind.Back;
            if ((CanMove || Moves != null) && PageGeom.In(MovesBox, x, y)) return HitKind.Moves;
            // (MOVES' list over the page's right side takes what's under it)
            if (Moves != null && Moves.In(x, y))
            {
                key = Moves.HitTest(x, y);
                return key != null ? HitKind.Move : HitKind.None;
            }
            if (In(10, 330, 34, 34, x, y)) return HitKind.Prev;
            if (In(G.PgW - 10 - 34, 330, 34, 34, x, y)) return HitKind.Next;
            // (what stands on it is part of the button)
            if (HasStand && (In(StandX, StandTop, StandW, StandH, x, y) || In(StandX + StandW / 2 - 60, StandTop - ChestH * 0.8, 120, ChestH * 0.8, x, y))) return HitKind.Act;
            key = Filter.HitTest(x, y);
            if (key != null) return HitKind.Filter;
            if (y >= 284)
            {
                foreach (var s in Filter.Sections)
                    foreach (var c in s.Cards)
                        if (In(c.X - Row.Value, 284 + c.Y, c.W, c.H, x, y)) { key = c.Who.key; return HitKind.Card; }
                return HitKind.None;
            }
            return HitKind.None;
        }

        static bool In(double bx, double by, double w, double h, double x, double y) => x >= bx && y >= by && x < bx + w && y < by + h;
        static double[] Arr(float[] f) => Array.ConvertAll(f, v => (double)v);

        public void Press(string key, double now) { _pressed = key; _pressAt = now; }
        /// <summary>The button held down (the back orb, an arrow, the stand): it shrinks while held (PageGeom.Shrink).</summary>
        public HitKind Held;
        /// <summary>The filter chip held down (Held: Filter).</summary>
        public string HeldChip;
        public void Release(double now) { if (_pressed != null) { _released = _pressed; _releaseAt = now; } _pressed = null; }

        /// <summary>A card tapped: it's the one looked at (popping in if it's another).</summary>
        public void Choose(string key, double now)
        {
            if (!_byKey.ContainsKey(key)) return;
            bool changed = key != Pick;
            Pick = key;
            if (changed) _popAt = now;
        }

        /// <summary>CHOOSE: the one looked at goes in front of the house.</summary>
        public void Confirm(double now)
        {
            if (!Owns(Pick) || Pick == InUse) return;
            InUse = Pick;
            OnChoose?.Invoke(Pick);
            _toast = _byKey[Pick].name + " is in front of your house!"; _toastAt = now;
        }

        public void Act(double now)
        {
            if (!Owns(Pick)) { OnShop?.Invoke(); return; }
            Confirm(now);
        }

        /// <summary>A button over the row tapped: the row shows what it says from its start, fading in (RowIn).</summary>
        public void TapFilter(string key, double now)
        {
            if (!Filter.Tap(key, now)) return;
            Row.StopGlide();
            Row.Value = 0;
            Laid();
            _rowAt = now;
        }
        double _rowAt = double.NegativeInfinity;
        double RowIn(double now) => now - _rowAt >= 220 ? 1 : Ease(Math.Max(0, now - _rowAt) / 220);

        // the row laid out again: how far it scrolls, and where the arrows stop
        void Laid()
        {
            Row.Max = Math.Max(0, Filter.ContentW - ClientW);
            _starts = new double[Filter.Sections.Count];
            for (int i = 0; i < _starts.Length; i++) _starts[i] = Filter.Sections[i].X - 44;
        }

        // the arrows: the previous / next rarity
        double[] _starts;
        int GroupAt() { double x0 = Row.Value + 8; int i = 0; for (int j = 0; j < _starts.Length; j++) if (_starts[j] <= x0) i = j; return i; }
        public bool PrevOff => GroupAt() == 0 && Row.Value < 8;
        public bool NextOff => Row.Value >= Row.Max - 4;

        // ---- MOVES (CharactersMoves): the creature's animations, a list down the page's right side ---------------------
        /// <summary>The list of moves while MOVES is open, else null.</summary>
        public CharactersMoves Moves { get; private set; }
        /// <summary>Whether the creature on the platform is live (its rig runs): MOVES shows only then.</summary>
        public bool CanMove;
        double _movesBtnAt = double.NegativeInfinity;

        /// <summary>Opens MOVES with the rig's list (NativeRig.MoveList), the playing move `now` lit and in view.</summary>
        public void OpenMoves(string list, string now, double at)
        {
            var mb = MovesBox;
            Moves = new CharactersMoves(list, G, at, mb[1] + mb[3] + 9) { Now = now };
            Moves.Reveal(Moves.Lit);
        }

        public void CloseMoves() { Moves = null; }

        /// <summary>The MOVES button: at the page's top right, level with the back orb (2026-12-12, the user: "the moves
        /// button, put it at the top right of the screen"; it was CHOOSE's box mirrored, left of the platform). Its list
        /// opens under it (CharactersMoves.PanelBox).</summary>
        public double[] MovesBox => _movesBox ??= new double[] { G.PgW - CharactersMoves.Edge - MovesW, L.back[1] + L.back[3] / 2 - MovesH / 2, MovesW, MovesH };
        double[] _movesBox;
        public const double MovesW = 150, MovesH = 42;

        PageDraw _movesBtn, _doneBtn;
        bool _btnMade;

        // the button, made once (MOVES on wood; DONE on gold while the row is open), the page's ink and cream text
        PageDraw MovesButton(bool open)
        {
            if (!_btnMade)
            {
                _btnMade = true;
                _movesBtn = Button("MOVES", false);
                _doneBtn = Button("DONE", true);
            }
            return open ? _doneBtn : _movesBtn;
        }

        PageDraw Button(string text, bool gold)
        {
            var b = MovesBox;
            double w = b[2], h = b[3];
            var ts = PageText.White(21);
            return G.Svg(PageDraw.Keyed + "mbtn|" + text, 0, 0, w, h + 5, (sv, ox, oy) =>
            {
                float W = (float)w, H = (float)h;
                sv.Box(ox, oy, W, H, new BoxStyle
                {
                    Gradient = gold ? new[] { "#fff09a", "#ffc93c", "#f5a01e" } : new[] { "#f2c28c", "#dc9a5c", "#c27c40" },
                    Radius = 16, BorderWidth = 3, BorderColor = "#5e3a1e",
                    Shadows = new[] { new Shadow("#5e3a1e", 0, 5, 0) },
                });
                sv.Raw($"<path d=\"M{UiSvg.F(ox + 12)} {UiSvg.F(oy + 8)}h{UiSvg.F(W - 24)}\" stroke=\"#ffffff\" stroke-opacity=\"0.55\" stroke-width=\"3\" stroke-linecap=\"round\" fill=\"none\"/>");
                float tw = (float)PageText.Width(text, ts), iw = 17, gap = 9, x0 = ox + (W - (iw + gap + tw)) / 2, cy = oy + H / 2;
                if (gold)   // a tick
                    sv.Raw($"<path d=\"M{UiSvg.F(x0 + 1)} {UiSvg.F(cy)}l5.5 5.5l10-11\" fill=\"none\" stroke=\"#6b4426\" stroke-width=\"7\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M{UiSvg.F(x0 + 1)} {UiSvg.F(cy)}l5.5 5.5l10-11\" fill=\"none\" stroke=\"#fff6e2\" stroke-width=\"3.4\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
                else        // a play mark
                    sv.Raw($"<path d=\"M{UiSvg.F(x0 + 2)} {UiSvg.F(cy - 8)}L{UiSvg.F(x0 + iw)} {UiSvg.F(cy)}L{UiSvg.F(x0 + 2)} {UiSvg.F(cy + 8)}Z\" fill=\"#fff6e2\" stroke=\"#6b4426\" stroke-width=\"3\" stroke-linejoin=\"round\"/>");
                sv.Text(text, x0 + iw + gap, oy + (H - (float)PageText.Line(ts)) / 2 - 1, ts);
            });
        }
        static readonly Func<double, double> EIO = t => t < 0.5 ? 2 * t * t : 1 - Math.Pow(-2 * t + 2, 2) / 2;

        public void Jump(int dir, double now)
        {
            var s = _starts;
            if (s.Length == 0) return;
            if (dir < 0) dir = Row.Value > s[GroupAt()] + 8 ? 0 : -1;
            int i = Math.Max(0, Math.Min(s.Length - 1, GroupAt() + dir));
            // (past the last rarity's start: to the row's end)
            double to = dir > 0 && GroupAt() == s.Length - 1 ? Row.Max : s[i];
            Row.TweenTo(Math.Max(0, Math.Min(Row.Max, to)), now, 380, EIO);
        }

        // ---- the loading screen's timeline (gatherSquad) -----------------------------------------------------------------
        const double MIN = 1900;
        readonly List<string> _deal;
        /// <summary>When the loading screen's cards fly off (null: from its own rule: the page ready at once, then the
        /// first frame 1.9 s in, or after the last card's turn and its rest: Away). The tests give the app's own moment.</summary>
        public double? AwayAt;
        double _lastNow;

        List<string> DealList()
        {
            // (the roster's own order, not the row's)
            var byId = new List<CharactersLayout.Creature>(_all);
            byId.Sort((a, b) => a.id.CompareTo(b.id));
            var own = new List<string>();
            if (InUse != null && Owns(InUse)) own.Add(InUse);
            foreach (var c in byId) if (Owns(c.key) && c.key != InUse) own.Add(c.key);
            if (own.Count == 0) foreach (var c in byId) { own.Add(c.key); if (own.Count == 5) break; }
            return own.Count > 15 ? own.GetRange(0, 15) : own;
        }

        double Away()
        {
            if (AwayAt.HasValue) return AwayAt.Value;
            // the first frame at or after MIN from the deal's start (develop: sinceShown >= MIN, shownAt the steady moment;
            // the page is ready at once), and never before the last card has turned over and rested REST ms
            double fr = 1000 / 60.0;
            int n = Math.Min(5, _deal.Count);
            double end = n == 0 ? 0 : Deal(MidCard(n), n).upAt + 450 + REST;
            return Math.Ceiling((DealDelay + Math.Max(MIN, end)) / fr) * fr;
        }

        // The deal (2026-12-05, the user: "the last card (the card that stays in the middle) flips before the other cards
        // finish to go left right and flip … the last card should flip last"): the outer cards are dealt left to right, one
        // every 200 ms from 160 ms, each turned over 300 ms after it's dealt; the middle one (n odd: the card that stays on
        // the deck) is the deck's last card, dealt after them, and turns over once every other card has finished turning.
        const double REST = 190;   // (the cards rest face up before they go: 1710 -> 1900 ms, as before)
        static int MidCard(int n) => n % 2 == 1 && n > 1 ? (n - 1) / 2 : -1;
        static (double dealtAt, double upAt) Deal(int i, int n)
        {
            int mid = MidCard(n);
            if (i < 0) i = n - 1;   // (no middle card: the last one dealt)
            int seq = mid < 0 || i < mid ? i : i == mid ? n - 1 : i - 1;
            double dealtAt = 160 + seq * 200, upAt = dealtAt + 300;
            if (i == mid) upAt = Math.Max(upAt, Deal(n - 1, n).upAt + 450);   // (the last outer card's turn over)
            return (dealtAt, upAt);
        }

        public bool Loading(double now) => now - OpenedAt < Away() + 900;

        // ---- drawing ---------------------------------------------------------------------------------------------------
        static readonly Func<double, double> Ease = CssEase.Ease, EaseIn = CssEase.EaseIn, PopCurve = CssEase.Bezier(.2, 1.4, .4, 1),
            DealCurve = CssEase.Bezier(.2, .9, .3, 1.05);

        public PageDraw Draw(double now)
        {
            _lastNow = now;
            Row.Tick(now);
            var g = G;
            var d = new List<PageDraw>();
            double t = now - OpenedAt, te = now - EndlessEpoch;
            d.Add(g.Screen("bg", L.bg));
            g.Header(d, g.At("head", L.head), L.head, L.back, Held == HitKind.Back);
            // the rays (sqSpin 60 s linear) about their middle, at the page's middle (left: 50%, since 2026-11-20)
            double rw = L.rays.box[2], rh = L.rays.box[3], sh = Mid;
            d.Add(g.Pic("rays", L.rays, G.PgW / 2 - rw / 2, 170 - Lift - rh / 2, 1, PageGeom.About(rw / 2, rh / 2, Affine.Rotate(360 * Frac(te / 60000)))));
            // the platform: its side's drop, the plate's glow and rim, its side (PlatformSide), the plate turning, its
            // middle's light
            d.Add(PlatformSide(true));
            d.Add(Shifted("glow", L.glow, sh));
            d.Add(PlatformSide(false));
            double deg = 360 * Frac(te / 12000) % 30;
            var stripe = L.stripes[(int)Math.Round(deg / 0.5) % L.stripes.Length];
            d.Add(Shifted("stripes", stripe, sh));
            d.Add(Shifted("centre", L.centre, sh));
            double rx = L.ring[0] + sh, ry = L.ring[1] - Lift;
            for (int i = 0; i < 16; i++)
            {
                double p = Frac((te + i * 750) / 12000);
                var (x, y, s) = Bulb(p);
                var pic = i % 2 == 1 ? L.bulbW : L.bulb;
                d.Add(g.Pic("bulb" + i, pic, rx + x - 7, ry + y - 7, 1, PageGeom.About(7, 7, Affine.ScaleBy(s, s))));
            }
            // the creature on it (its still, unless CharactersPage draws its rig live over the page)
            var st = Array.Find(L.stills, q => q.key == Pick);
            if (st != null && LiveKey != Pick)
            {
                var (sc, ty, op) = PopAt(now);
                var css = sc == 1 && ty == 0 ? Affine.Identity : PageGeom.About(75, 75, Affine.ScaleBy(sc, sc) * Affine.Translate(0, ty));
                d.Add(g.Pic("rig", Owns(Pick) ? st.still : st.sil, L.rig[0] + sh, L.rig[1] - Lift, op, css));
            }
            // its name plate, and its rarity under it, smaller (the group's tag that was right of the name is gone:
            // the user, 2026-12-12); both centred under the platform
            var c = _byKey.TryGetValue(Pick ?? "", out var cc) ? cc : null;
            if (c != null)
            {
                var pl = Array.Find(L.plates, q => q.key == c.key);
                if (pl != null) d.Add(g.Pic("plate", pl, G.PgW / 2 - pl.box[2] / 2, PlateY));
                d.Add(RarTag(Math.Max(0, Math.Min(4, c.rar))));
            }
            DrawStand(d, now);
            // MOVES (fading in .25s once the creature is live)
            bool showBtn = CanMove || Moves != null;
            if (showBtn && double.IsNegativeInfinity(_movesBtnAt)) _movesBtnAt = now;
            if (!showBtn) _movesBtnAt = double.NegativeInfinity;
            if (showBtn)
            {
                var mb = MovesBox;
                var bp = MovesButton(Moves != null);
                bp.M = Affine.Translate(Math.Floor(mb[0] * G.Pu + 0.5), Math.Floor(mb[1] * G.Pu + 0.5)) * bp.M;
                bp.Opacity = Ease(Math.Min(1, (now - _movesBtnAt) / 250));
                d.Add(bp);
                if (Held == HitKind.Moves) G.Shrink(d, d.Count - 1, mb[0] + mb[2] / 2, mb[1] + mb[3] / 2);
            }

            Filter.Draw(d, Held == HitKind.Filter ? HeldChip : null, now);

            // the row
            int from = d.Count;
            {
                // (a filter just tapped: its cards fade in, sliding the last bit from the right)
                double kin = RowIn(now), sx = -Row.Value + 18 * (1 - kin), top = 284;
                PageDraw? meTag = null;
                var secs = Filter.Sections;
                for (int si = 0; si < secs.Count; si++)
                {
                    var sec = secs[si];
                    if (sec.X + sec.W + sx < -20 || sec.X + sx > G.PgW + 20) continue;
                    if (si > 0) d.Add(g.Pic("sep", L.sep, sx + sec.X, top + L.groups[0].box[1], kin));
                    for (int i = 0; i < sec.Cards.Count; i++)
                    {
                        var c1 = sec.Cards[i];
                        double cx = c1.X + sx, cy = top + c1.Y, cw = c1.W, ch = c1.H;
                        if (cx + cw < -20 || cx > G.PgW + 20 || c1.Set == null) continue;
                        string ck = c1.Who.key;
                        // :active scale(.95), transition .15s
                        double ps = PressScale(ck, now);
                        var css = ps == 1 ? Affine.Identity : PageGeom.About(cw / 2, ch / 2, Affine.ScaleBy(ps, ps));
                        if (ck == Pick && L.pv != null) d.Add(g.Pic("pv", L.pv, cx, cy, kin, css));
                        d.Add(g.Pic(c1.DrawKey, Owns(ck) ? c1.Set.card : c1.Set.locked, cx, cy, kin, css));
                        if (ck == InUse && L.me != null)   // (MeDrop lower than the app's, clear of the buttons)
                            meTag = g.Pic("me", L.me, cx, cy + MeDrop, kin, ps == 1 ? Affine.Identity : PageGeom.About(cw / 2, ch / 2 - MeDrop, Affine.ScaleBy(ps, ps)));
                    }
                }
                if (meTag.HasValue) d.Add(meTag.Value);
                g.ClipTo(d, from, 0, 284, G.PgW, 393 - 284);
            }
            d.Add(g.Pic("prev", L.prev, 10, 330, PrevOff ? 0.4 : 1));
            if (Held == HitKind.Prev) g.Shrink(d, d.Count - 1, 10 + 17, 330 + 17);
            d.Add(g.Pic("next", L.next, G.PgW - 10 - 34, 330, NextOff ? 0.4 : 1));
            if (Held == HitKind.Next) g.Shrink(d, d.Count - 1, G.PgW - 10 - 17, 330 + 17);
            // MOVES' list, down the right side over the page
            Moves?.Draw(d, now);
            // CHOOSE's toast (.sq-toast.r: at the bottom right, no motion, 2.4 s)
            if (_toast != null && now - _toastAt < 2400)
            {
                var ts = PageText.OnGold(13);
                double tw = PageText.Width(_toast, ts), w = tw + 40, x = G.PgW - 18 - w, y = 393 - 20 - 30;
                g.Slice(d, "toast", L.toast, x, y, w, 16, 16);
                string text = _toast;
                d.Add(g.Svg("toast-text", x + 20, y + 2 + (26 - PageText.Line(ts)) / 2, tw, PageText.Line(ts), (s, ox, oy) => s.Text(text, ox, oy, ts)));
            }
            else _toast = null;
            // the loading screen over it
            if (L.gs != null && t < Away() + 900) d.Add(Loader(t));
            return PageMotion.Layer(g, d, t);
        }

        /// <summary>The creature drawn live over the page (CharactersPage, the app's rig on the platform): its still isn't
        /// drawn. Null: the still.</summary>
        public string LiveKey;

        /// <summary>The creature's box on the platform (.rig: 150 x 150 pu, at the page's middle), pu.</summary>
        public double[] RigBox => new double[] { L.rig[0] + Mid, L.rig[1] - Lift, L.rig[2], L.rig[3] };

        /// <summary>How far the spotlight (the rays, the platform, the creature) is drawn above the app's place,
        /// pu: room under the name plate for the rarity (the user, 2026-12-12), and air between the rarity and the row's
        /// buttons (36 since 2027-01-01, 30 before them). The name plate's and the rarity's tops (pu).</summary>
        public const double Lift = 36, PlateY = 210, RarY = 244;

        // the rarity under the name, in its card's own colours (each drawn once)
        readonly PageDraw?[] _rarTags = new PageDraw?[5];
        PageDraw RarTag(int r)
        {
            if (_rarTags[r].HasValue) return _rarTags[r].Value;
            string name = L.rar[r].label; var (w, h) = CharactersButtons.TagSize(name);
            var p = G.Svg(PageDraw.Keyed + "rartag|" + r, G.PgW / 2 - w / 2, RarY, w, h, (s, ox, oy) => CharactersButtons.DrawTag(s, ox, oy, r, name));
            _rarTags[r] = p;
            return p;
        }

        /// <summary>IN USE this much lower over its card's top edge than the app's (pu): clear of the buttons.</summary>
        public const double MeDrop = 5;

        // The platform's side (its gold thickness under the plate: .ring .side, the app's ellipse 224 x 44 pu 7 pu under
        // the plate with a 2.5 pu ink outline and a soft drop), drawn as a disc's side: from the rim's front edge straight
        // down at its ends, then round its front. The app's ellipse came out 2.5 pu past the rim at both ends and crossed
        // it, and the plate's glow (drawn over it) greyed its ink: the ring's outline showed doubled and blurred (the
        // user, 2026-12-12: "the ring circle still isn't perfect"). Now its drop goes under the glow, as the app's did,
        // and the side over it, sharp, meeting the rim's edge; one outline round the whole platform. Each drawn once,
        // kept by its key (CharactersPageView), moved with the page.
        // (the rim's outer edge: the plate, 200 x 40 = scaleY .2 of a 200 circle, and its 12 px ring squashed with it)
        const float RimR = 112, RimRy = 22.4f, SideT = 7, SideInk = 2.5f;
        PageDraw? _side, _sideDrop;
        PageDraw PlatformSide(bool drop)
        {
            var have = drop ? _sideDrop : _side;
            if (have.HasValue) return have.Value;
            const float R = RimR, Ry = RimRy, T = SideT;
            double x0 = L.ring[0] + Mid + 100 - R, y0 = L.ring[1] - Lift + 20 - Ry;
            var p = G.Svg(PageDraw.Keyed + (drop ? "pldrop" : "plside"), x0, y0, 2 * R, 2 * Ry + T + 16, (sv, ox, oy) =>
            {
                float cx = ox + R, cy = oy + Ry;   // the plate's middle
                // the side: below the rim's front edge, down T at its ends (r: in from the rim's ends, its ink inside it)
                string Side(float r, float ry, float dy)
                {
                    float yr = (float)(Ry * Math.Sqrt(Math.Max(0, 1 - (r / R) * (r / R))));   // (where x = r meets the rim)
                    return $"M{UiSvg.F(cx - r)} {UiSvg.F(cy + yr + dy)}A{UiSvg.F(R)} {UiSvg.F(Ry)} 0 0 0 {UiSvg.F(cx + r)} {UiSvg.F(cy + yr + dy)}"
                        + $"V{UiSvg.F(cy + T + dy)}A{UiSvg.F(r)} {UiSvg.F(ry)} 0 0 1 {UiSvg.F(cx - r)} {UiSvg.F(cy + T + dy)}Z";
                }
                if (drop)   // (box-shadow 0 6px 14px rgba(107,50,10,.45))
                    sv.Def("<filter id=\"pls\" x=\"-20%\" y=\"-60%\" width=\"140%\" height=\"260%\"><feGaussianBlur stdDeviation=\"7\"/></filter>")
                      .Raw($"<path d=\"{Side(R, Ry, 6)}\" fill=\"#6b320a\" fill-opacity=\"0.45\" filter=\"url(#pls)\"/>");
                else
                    sv.Def($"<linearGradient id=\"plg\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" y1=\"{UiSvg.F(cy)}\" x2=\"0\" y2=\"{UiSvg.F(cy + T + Ry)}\"><stop offset=\"0\" stop-color=\"#d98a24\"/><stop offset=\"1\" stop-color=\"#a85a12\"/></linearGradient>")
                      .Raw($"<path d=\"{Side(R, Ry, 0)}\" fill=\"#6b4426\"/><path d=\"{Side(R - SideInk, Ry - SideInk, 0)}\" fill=\"url(#plg)\"/>");
            }, 22);
            if (drop) _sideDrop = p; else _side = p;
            return p;
        }

        /// <summary>The creature popping in when another is picked (sqPop .55s cubic-bezier(.2,1.4,.4,1)): its scale about
        /// the box's middle after a move `ty` pu down, and its opacity (1, 0, 1 once it's in).</summary>
        public (double scale, double ty, double opacity) PopAt(double now)
        {
            double pt = now - _popAt;
            if (pt >= 550) return (1, 0, 1);
            double k = PopCurve(Math.Max(0, pt) / 550);
            return (.55 + (1 - .55) * k, 20 * (1 - k), Math.Max(0, Math.Min(1, k)));   // (opacity 0 -> 1 along the same curve, clamped)
        }

        /// <summary>The loading screen's opacity over the page (Loader: 1 until 420 ms after its cards go, then .45s ease
        /// to 0). The app's rig is hidden under it until it starts leaving and is then covered by it as it fades.</summary>
        public double LoaderOpacity(double now)
        {
            double t = now - OpenedAt, away = Away();
            if (L.gs == null || t >= away + 900) return 0;
            return t < away + 420 ? 1 : 1 - Ease(Math.Min(1, (t - away - 420) / 450));
        }

        /// <summary>The row's left edge for a sticky label (pu, from the row's scroll position): measured from the app.</summary>
        public double StickyEdge = 54;
        /// <summary>When the loading screen starts dealing: develop (PERF 2026-11-20) deals once frames reach the screen at a
        /// normal pace (SquishPerf.steady: three frames in a row under 34 ms after its first, at 60 Hz the fourth frame,
        /// 64 ms after it's made); it was its first frame (16 ms).</summary>
        public double DealDelay = 64;

        double PressScale(string key, double now)
        {
            if (key == _pressed) return 1 - 0.05 * Ease(Math.Min(1, (now - _pressAt) / 150));
            if (key == _released && now - _releaseAt < 150) return 0.95 + 0.05 * Ease((now - _releaseAt) / 150);
            return 1;
        }

        /// <summary>The spotlight (rays, platform, creature) stands at the page's middle (webgame/app/menu.js .sq-c2
        /// .rig left: calc(50% - 75px) and the others, since 2026-11-20: the user, "the character in the spotlight
        /// wouldn't be in the middle of the screen"): its pieces were cut on the reference page, so they move by the
        /// difference between this page's middle and the reference's.</summary>
        double Mid => L.reference != null && L.reference.pgW > 0 ? G.PgW / 2 - L.reference.pgW / 2 : 0;
        PageDraw Shifted(string key, PagePic p, double dx) => G.Pic(key, p, p.box[0] + dx, p.box[1] - Lift);

        // ---- the stand (2026-12-28, the user: the "Find it in chests" button "feels like someone just threw it there ... remodel
        // it and also change its location on the screen and also its text") ------------------------------------------------
        // To the platform's left, level with it, clear of MOVES and its list: a wooden stand whose front is one big gold button.
        // A creature not owned: GET <NAME>, and which chest it's in; that chest (its group's, of its rarity: a chest holds
        // only its own rarity) stands on it, as large as the creature. One owned but not in use: CHOOSE <NAME>, a crown on the
        // stand. The one in use: nothing. The stand is drawn once per creature looked at; the chest and the crown are the Shop's own pictures.
        public const double StandTop = 175, StandH = 76, StandGap = 10, ChestH = 130;
        bool HasStand => Pick != null && _byKey.ContainsKey(Pick) && (!Owns(Pick) || Pick != InUse);
        // (between the page's left edge and the platform: 236 wide where there's room, less on a squarer screen)
        double StandRoom => G.PgW / 2 - RimR - 10 - StandGap;
        double StandW => Math.Min(236, StandRoom - 4);
        double StandX => StandGap + (StandRoom - StandW) / 2;
        static readonly string[] Sizes = { "common", "rare", "epic", "legendary", "set" }, SizeNames = { "Common", "Rare", "Epic", "Legendary", "Rainbow" };

        /// <summary>What the button says: its big line and its small one.</summary>
        public (string big, string small) StandText()
        {
            var c = _byKey[Pick];
            if (Owns(Pick)) return ("CHOOSE " + c.name.ToUpperInvariant(), "to lead your squad");
            string set = Array.Find(L.sets, q => q.key == c.set)?.name ?? "";
            if (FromPass != null && FromPass(c.key)) return ("GET " + c.name.ToUpperInvariant(), "in the season pass");
            return ("GET " + c.name.ToUpperInvariant(), $"in the {set} {SizeNames[Math.Max(0, Math.Min(4, c.rar))]} chest");
        }

        string _standFor; bool _standOwn; PageDraw _stand; string _chestRes;
        void DrawStand(List<PageDraw> d, double now)
        {
            if (!HasStand) return;
            double x = StandX, w = StandW;
            bool own = Owns(Pick);
            if (_standFor != Pick || _standOwn != own)
            {
                _standFor = Pick; _standOwn = own;
                _stand = StandPic(x, w);
                var c = _byKey[Pick];
                _chestRes = own ? "Shop/img/crown" : "Shop/img/gc/" + c.set + "-" + Sizes[Math.Max(0, Math.Min(4, c.rar))] + "-grow";
            }
            int from = d.Count;
            d.Add(_stand);
            // popping in with its creature, about its base: the chest (480 x 400, its base 9 above the picture's bottom edge),
            // or the crown (256 x 192, its base 13 above)
            double pw = own ? 256 : 480, ph = own ? 192 : 400, foot = own ? 180 : 391, s = own ? 0.36 : Math.Min(ChestH / 400, w * 0.92 / 410);   // (410: the widest chest's own width)
            var (sc, _, op) = PopAt(now);
            var m = Affine.Translate((x + w / 2) * G.Pu, (StandTop + 5) * G.Pu) * Affine.ScaleBy(s * sc * G.Pu, s * sc * G.Pu) * Affine.Translate(-pw / 2, -foot);
            d.Add(new PageDraw { Key = "onstand", Res = _chestRes, M = m, W = (int)pw, H = (int)ph, U0 = 0, V0 = 0, U1 = 1, V1 = 1, Opacity = op });
            if (Held == HitKind.Act) G.Shrink(d, from, x + w / 2, StandTop + StandH / 2);
        }

        PageDraw StandPic(double x, double w)
        {
            var (big, small) = StandText();
            return G.Svg(PageDraw.Keyed + "stand|" + big + "|" + small, x, StandTop, w, StandH, (sv, ox, oy) =>
            {
                float W = (float)w, H = (float)StandH;
                const string ink = "#5e3a1e";
                // the stand's floor shadow, its two feet, its top board
                sv.Def("<radialGradient id=\"stsh\"><stop offset=\"0\" stop-color=\"#5a2e0c\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#5a2e0c\" stop-opacity=\"0\"/></radialGradient>")
                  .Raw($"<ellipse cx=\"{UiSvg.F(ox + W / 2)}\" cy=\"{UiSvg.F(oy + H)}\" rx=\"{UiSvg.F(W / 2)}\" ry=\"9\" fill=\"url(#stsh)\"/>");
                foreach (float fx in new[] { ox + 18, ox + W - 18 - 26 })
                    sv.Box(fx, oy + H - 12, 26, 11, new BoxStyle { Gradient = new[] { "#b9793f", "#8a5426" }, Radius = 4, BorderWidth = 2.5f, BorderColor = ink });
                // the button: the stand's gold front
                sv.Box(ox + 7, oy + 8, W - 14, H - 17, new BoxStyle
                {
                    Gradient = new[] { "#fff09a", "#ffc93c", "#f5a01e" }, Radius = 15, BorderWidth = 3, BorderColor = ink,
                    Shadows = new[] { new Shadow(ink, 0, 4, 0) },
                });
                sv.Box(ox, oy, W, 15, new BoxStyle { Gradient = new[] { "#f6cc98", "#dc9a5c", "#b9793f" }, Radius = 7, BorderWidth = 3, BorderColor = ink });
                var ts = PageText.White(24);
                double max = W - (W < 200 ? 26 : 44), bw = PageText.Width(big, ts);
                if (bw > max) { ts = PageText.White((float)Math.Max(12, 24 * max / bw)); bw = PageText.Width(big, ts); }
                var ss = new TextStyle { Font = "Nunito_800ExtraBold", Size = 12.5f, LetterSpacing = 0.2f, Color = PageText.Ink };
                // (one line where it fits; on a squarer screen two, broken before the chest's rarity)
                var lines = new[] { small };
                double sw = PageText.Width(small, ss);
                int cut = small.EndsWith(" chest", StringComparison.Ordinal) ? small.LastIndexOf(' ', small.Length - 7) : -1;
                if (sw > max * 1.15 && cut > 0) { lines = new[] { small.Substring(0, cut), small.Substring(cut + 1) }; ss.Size = 10.5f; sw = Math.Max(PageText.Width(lines[0], ss), PageText.Width(lines[1], ss)); }
                if (sw > max) ss.Size = (float)Math.Max(7, ss.Size * max / sw);
                double bh = PageText.Line(ts), sh = PageText.Line(ss) - (lines.Length > 1 ? 2 : 0), top = oy + 15 + (H - 9 - 3 - 15 - (bh + sh * lines.Length - 3)) / 2;
                sv.Text(big, ox + (W - (float)bw) / 2, (float)top, ts);
                for (int i = 0; i < lines.Length; i++) sv.Text(lines[i], ox + (W - (float)PageText.Width(lines[i], ss)) / 2, (float)(top + bh - 3 + i * sh), ss);
            }, 14);
        }

        static double Frac(double v) => v - Math.Floor(v);

        // bulbRun: 49 points the same distance apart round the plate's rim (an ellipse 100 x 20), linear between them
        static (double at, double x, double y, double s)[] _bulbKf;
        static (double x, double y, double s) Bulb(double p)
        {
            if (_bulbKf == null)
            {
                const int N = 720, K = 48;
                var pts = new (double x, double y)[N + 1];
                var len = new double[N + 1];
                for (int i = 0; i <= N; i++)
                {
                    double a = (double)i / N * 2 * Math.PI;
                    pts[i] = (100 * Math.Cos(a), 20 * Math.Sin(a));
                    if (i > 0) len[i] = len[i - 1] + Math.Sqrt(Math.Pow(pts[i].x - pts[i - 1].x, 2) + Math.Pow(pts[i].y - pts[i - 1].y, 2));
                }
                double Lt = len[N];
                int j = 0;
                _bulbKf = new (double, double, double, double)[K + 1];
                for (int k = 0; k <= K; k++)
                {
                    double s = (double)k / K * Lt;
                    while (j < N - 1 && len[j + 1] < s) j++;
                    double den = len[j + 1] - len[j];
                    double f = (s - len[j]) / (den == 0 ? 1 : den), x = pts[j].x + (pts[j + 1].x - pts[j].x) * f, y = pts[j].y + (pts[j + 1].y - pts[j].y) * f;
                    _bulbKf[k] = (R((double)k / K * 100, 3) / 100, R(x + 100, 1), R(y + 20, 1), R(0.95 + 0.11 * y / 20, 3));
                }
            }
            var kf = _bulbKf;
            for (int i = 1; i < kf.Length; i++)
                if (p <= kf[i].at)
                {
                    double u = (p - kf[i - 1].at) / Math.Max(1e-9, kf[i].at - kf[i - 1].at);
                    return (kf[i - 1].x + (kf[i].x - kf[i - 1].x) * u, kf[i - 1].y + (kf[i].y - kf[i - 1].y) * u, kf[i - 1].s + (kf[i].s - kf[i - 1].s) * u);
                }
            return (kf[0].x, kf[0].y, kf[0].s);
        }

        static double R(double v, int digits) => Math.Round(v, digits, MidpointRounding.AwayFromZero);

        // ---- the loading screen ------------------------------------------------------------------------------------------
        // the deck's cards from the bottom one to the top one: each a little left, down and turned from the one over it
        // (the app's two under the top: translate(-2px,2px) rotate(-1.5deg) and translate(-5px,4px) rotate(-4deg))
        static readonly (double x, double y, double deg)[] DeckFan = { (-11, 8, -8.5), (-8, 6, -6.25), (-5, 4, -4), (-2, 2, -1.5), (0, 0, 0) };
        static readonly string[] DeckKeys = { "deck0", "deck1", "deck2", "deck3", "deck4" };

        PageDraw Loader(double t)
        {
            var gs = L.gs;
            var g = G;
            var d = new List<PageDraw>();
            double dx = (G.PgW - L.reference.pgW) / 2;   // (what's centred on the page)
            d.Add(g.Screen("gs-bg", gs.bg));
            d.Add(g.Pic("gs-rays", gs.rays, gs.rays.box[0] + dx, gs.rays.box[1], 1, PageGeom.About(gs.rays.box[2] / 2, gs.rays.box[3] / 2, Affine.Rotate(360 * Frac(t / 60000)))));
            d.Add(g.Pic("gs-title", gs.title, gs.title.box[0] + dx, gs.title.box[1]));
            int owned = 0; foreach (var c in _all) if (Owns(c.key)) owned++;
            if (owned >= 1 && owned <= gs.counts.Length) { var cp = gs.counts[owned - 1]; d.Add(g.Pic("gs-count", cp, cp.box[0] + dx, cp.box[1])); }
            // the table: the deck, then the cards
            int n = Math.Min(5, _deal.Count);
            double away = Away();
            t -= DealDelay;   // (the deal starts at the loading screen's first frame)
            int dealtNow = 0, mid = MidCard(n);
            for (int i = 0; i < n; i++) if (t >= Deal(i, n).dealtAt) dealtNow++;
            away -= DealDelay;
            int left = n - dealtNow;
            // the deck: a card back for each card still in it, so it starts with all five and goes one thinner with each
            // card dealt, 5, 4, 3, 2, 1 (2026-12-12, the user: "it should decrease 1 by 1 and start with 5 cards in the
            // stack"; the exported deck-0..2 pictures each held the whole deck of three, so it stayed three until the
            // last went). The top card is always the one dealt from; the bottom one goes. The last is the middle card
            // itself (n odd: Deal); with no middle card it fades and shrinks away as its card leaves (.deck.gone: .3s
            // ease, scale .85).
            var deckBox = gs.deck;
            double cx0 = deckBox[2] / 2, cy0 = deckBox[3] / 2, lastAt = 160 + (n - 1) * 200;
            int inDeck = n == 0 ? 0 : Math.Max(left, mid < 0 && t >= lastAt && t < lastAt + 300 ? 1 : 0);
            for (int j = Math.Max(0, DeckFan.Length - inDeck); j < DeckFan.Length; j++)
            {
                var (fx0, fy0, fr0) = DeckFan[j];
                double op = 1, s = 1;
                if (left == 0) { double e = Ease(Math.Min(1, (t - lastAt) / 300)); op = 1 - e; s = 1 - 0.15 * e; }
                d.Add(g.Pic(DeckKeys[j], gs.bk, deckBox[0] + dx, deckBox[1], op,
                    PageGeom.About(cx0, cy0, Affine.Translate(fx0, fy0) * Affine.Rotate(fr0) * Affine.ScaleBy(s, s))));
            }
            for (int i = 0; i < n; i++)
            {
                var (dealtAt, upAt) = Deal(i, n);
                if (t < dealtAt) continue;
                // its place in the fan, left to right (each place's own tilt, as the app's); the middle one, dealt last, is
                // the deck's top card, the same picture in the same box: whole at once, no fade in (Deal)
                double k = (i - (n - 1) / 2.0);
                double fx = Math.Round(k * 122), fy = i % 2 == 1 ? 6 : -2, fr = i % 2 == 1 ? 4 : -4;
                double pm = DealCurve(Math.Min(1, (t - dealtAt) / 450)), po = i == mid ? 1 : Ease(Math.Min(1, (t - dealtAt) / 200));
                double tx = fx * pm, ty = fy * pm, rot = fr * pm, op = po;
                if (t >= away)
                {
                    double a = EaseIn(Math.Min(1, (t - away) / 450));
                    ty = fy + (-46) * a; tx = fx; rot = fr;
                    op = 1 - Ease(Math.Min(1, (t - away) / 400));
                }
                // turned over: rotateY 180 -> 0 (.45s ease), drawn as its width (the page's perspective left out)
                double flip = t < upAt ? 180 : 180 * (1 - Ease(Math.Min(1, (t - upAt) / 450)));
                double sxF = Math.Abs(Math.Cos(flip * Math.PI / 180));
                var cw = gs.deck;   // (a card's box before it's dealt: the deck's)
                var css = PageGeom.About(cw[2] / 2, cw[3] / 2, Affine.Translate(tx, ty) * Affine.Rotate(rot) * Affine.ScaleBy(sxF, 1));
                PagePic pic = flip > 90 ? gs.bk : (PagePic)Array.Find(gs.cards, q => q.key == _deal[i]);
                if (pic == null) continue;
                d.Add(g.Pic("gs-card" + i, pic, cw[0] + dx, cw[1], op, css * Affine.Translate(pic.box[0] - cw[0], pic.box[1] - cw[1])));
            }
            t += DealDelay; away += DealDelay;
            // the band (only the tip in it)
            g.Slice(d, "gs-band", gs.band, 0, gs.band.box[1], G.PgW, 0, 0);
            // the tip: another every 2.8 s (out .25s, swapped 260 ms later, back in .25s)
            int tipN = gs.tips.Length;
            if (tipN > 0)
            {
                int cycles = (int)Math.Floor(t / 2800);
                double into = t - cycles * 2800;
                int idx = (_tip + cycles) % tipN;
                double op = 1;
                if (cycles > 0 && into < 260 + 250)
                {
                    if (into < 260) { idx = (idx - 1 + tipN) % tipN; op = 1 - Ease(Math.Min(1, into / 250)); }
                    else op = Ease(Math.Min(1, (into - 260) / 250));
                }
                var tp = gs.tips[idx];
                d.Add(g.Pic("gs-tip", tp, tp.box[0] + dx, tp.box[1], op));
            }
            // the screen fades out 420 ms after the cards go (.45s ease)
            double o = t < away + 420 ? 1 : 1 - Ease(Math.Min(1, (t - away - 420) / 450));
            return new PageDraw { Key = "loader", Layer = d, W = (int)Math.Ceiling(G.W), H = (int)Math.Ceiling(G.H), M = Affine.Identity, U0 = 0, V0 = 0, U1 = 1, V1 = 1, Opacity = o };
        }
    }
}
