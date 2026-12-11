// Air Hockey's cards over the table (2026-12-11, the owner's approved sketch prototypes/air-hockey: its cards as they
// are, cream with a brown rim and gold buttons, over the table):
//   1. the first card: "Air Hockey", your mallet's colour (six), the rival (five, one per rarity: Mittens, Bao, Peachy,
//      Ribbit, Tutti, each harder), your best stars against it, PLAY and HOW TO PLAY; the app's back orb (not in the
//      sketch: the house's way out) top left;
//   2. HOW TO PLAY (the sketch's, its keyboard paragraph left out: a phone has none);
//   3. the match (HockeyPlay), its pause button top right and the pause card (RESUME, MENU);
//   4. the result: "You win!" / "So close!", the score, the stars, the best, what it earned (not in the sketch: the house's
//      rewards, HockeyRewards), PLAY AGAIN and MENU.
// Android's back: the first card out, HOW TO PLAY and the result to the first card, a match paused, the pause card on.
// Pure C# (IScreenView; HockeyScreen shows it in Unity, tools/unity/club-hockey-test draws it off Unity). Sizes in dp:
// the cards are the sketch's stage px fitted to the screen (`_kh` dp a px), the table covers it (HockeyPlay).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SquishSquad.Games.Sleep;
using SquishSquad.Screens;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Games.Club.Hockey.HockeyArt;

namespace SquishSquad.Games.Club.Hockey
{
    public sealed class HockeyFlowView : IScreenView
    {
        public enum Page { Start, How, Play, End }

        // ---- the host's ----
        public Action OnBack;
        public Action<Func<float[]>> Sound;
        public Action<string> Haptic;
        /// <summary>Raise a squishy's fun (the house's 'f') by this much; coins won.</summary>
        public Action<string, double> RaiseFun;
        public Action<int> Coins;
        public Func<string, string> NameOf = k => string.IsNullOrEmpty(k) ? k : char.ToUpperInvariant(k[0]) + k.Substring(1);
        /// <summary>A squishy's still picture (a Resources path) and its size in px.</summary>
        public Func<string, string> StillOf = k => "Characters/still/" + k + ".png";
        public Func<string, (int w, int h)> StillSize = _ => (300, 330);
        /// <summary>The best stars against each rival as kept on the device (airhockey.best), and keeping them.</summary>
        public Func<string> LoadRecord = () => null;
        public Action<string> SaveRecord;

        readonly float _w, _h;
        readonly double _kh, _x0, _y0;
        readonly Func<double> _now;
        readonly List<string> _squad;
        readonly HockeyPlay _play;
        public Page Now { get; private set; } = Page.Start;
        readonly List<ScreenPiece> _list = new List<ScreenPiece>(128);

        public HockeyFlowView(float wDp, float hDp, IList<string> squad, Func<double> now)
        {
            _w = wDp; _h = hDp; _now = now;
            _kh = Math.Min(wDp / StageW, hDp / StageH);
            _x0 = (wDp - StageW * _kh) / 2; _y0 = (hDp - StageH * _kh) / 2;
            _squad = squad != null ? new List<string>(squad) : new List<string>();
            _play = new HockeyPlay(wDp, hDp) { Sound = s => Sound?.Invoke(s), Haptic = h => Haptic?.Invoke(h), Over = OnOver };
        }

        public HockeyPlay Play => _play;

        // ---- the record (airhockey.best: "mittens=2;bao=1") ---------------------------------------------------------------
        readonly Dictionary<string, int> _best = new Dictionary<string, int>();
        bool _recLoaded;
        void LoadRec()
        {
            if (_recLoaded) return;
            _recLoaded = true;
            var s = LoadRecord?.Invoke();
            if (string.IsNullOrEmpty(s)) return;
            foreach (var part in s.Split(';'))
            {
                int i = part.IndexOf('=');
                if (i > 0 && int.TryParse(part.Substring(i + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out var n)) _best[part.Substring(0, i)] = Math.Max(0, Math.Min(3, n));
            }
        }
        int Best(string k) => _best.TryGetValue(k, out var n) ? n : 0;
        void SaveBest(string k, int stars)
        {
            if (Best(k) >= stars) return;
            _best[k] = stars;
            var sb = new StringBuilder();
            foreach (var kv in _best) { if (sb.Length > 0) sb.Append(';'); sb.Append(kv.Key).Append('=').Append(kv.Value.ToString(CultureInfo.InvariantCulture)); }
            SaveRecord?.Invoke(sb.ToString());
        }

        // ---- stage px of the cards -> dp ------------------------------------------------------------------------------------
        double X(double sx) => _x0 + sx * _kh;
        double Y(double sy) => _y0 + sy * _kh;
        float K => (float)_kh;
        // a press held: 92 % about its middle
        static Affine Held(bool on, double x, double y, double w, double h) => on ? Affine.Translate(x + w / 2, y + h / 2) * Affine.ScaleBy(0.92, 0.92) * Affine.Translate(-(x + w / 2), -(y + h / 2)) : Affine.Identity;
        static bool In(double x, double y, double w, double h, float px, float py) => px >= x && px <= x + w && py >= y && py <= y + h;
        bool InStage(double sx, double sy, double sw, double sh, float px, float py) => In(X(sx), Y(sy), sw * _kh, sh * _kh, px, py);

        void Snd(Func<float[]> s) => Sound?.Invoke(s);
        void Tap() => Snd(HockeySounds.TapF);

        // a line of text: its line box (CSS line-height) `lh` stage px tall from `top`, centred on `cx` (dp in the piece)
        static void Text(UiSvg s, string text, float cx, float top, float lh, float size, float k, string font = Font, float spacing = 0, float opacity = 1, string color = BR, Shadow[] shadows = null)
        {
            var st = new TextStyle { Font = font, Size = size * k, Color = color, LetterSpacing = spacing * k, Opacity = opacity, Shadows = shadows };
            float tw = UiSvg.BoxWidth(text, st) - spacing * k;   // (CSS letter-spacing trails the last letter)
            s.Text(text, cx - tw / 2, top * k + (lh * k - UiSvg.LineBox(st)) / 2, st);
        }
        static ScreenPiece Pc(string id, float margin) => new ScreenPiece { Id = "hkf " + id, Margin = margin };

        // ---- the buttons (a piece each: pressed, it shrinks) ------------------------------------------------------------------
        readonly Dictionary<string, ScreenPiece> _btn = new Dictionary<string, ScreenPiece>();
        ScreenPiece Btn(string label, bool gold, double w, double h)
        {
            if (_btn.TryGetValue(label, out var p)) return p;
            string id = "btn " + label;
            float k = K, lip = (gold ? 5 : 4) * k;
            var s = new UiSvg((float)(w * k), (float)(h * k) + lip);
            HockeyArt.Button(s, label, 0, 0, (float)(w * k), (float)(h * k), gold, k);
            p = Pc(id, 4 * k); p.Svg = s.Markup; p.W = s.W; p.H = s.H;
            _btn[label] = p;
            return p;
        }
        void AddBtn(string label, bool gold, double sx, double sy, double w, double h, string press)
        {
            var p = Btn(label, gold, w, h);
            double x = X(sx), y = Y(sy);
            p.Transform = Held(_press == press, x, y, w * _kh, h * _kh) * Affine.Translate(x, y); p.Opacity = 1;
            _list.Add(p);
        }

        // ================================================================================================================
        // 1. the first card (#cStart: 640 x 423 at 265, 58)
        // ================================================================================================================
        ScreenPiece _start, _back;
        readonly ScreenPiece[,] _sw = new ScreenPiece[6, 2], _tile = new ScreenPiece[5, 2];
        readonly ScreenPiece[] _still = new ScreenPiece[5];
        readonly Dictionary<string, ScreenPiece> _bestLine = new Dictionary<string, ScreenPiece>();
        const double SX = 265, SY = 58, SW = 640, SH = 423;
        static readonly string[] SwPress = { "sw0", "sw1", "sw2", "sw3", "sw4", "sw5" }, RvPress = { "rv0", "rv1", "rv2", "rv3", "rv4" };
        string _blFor, _blText; int _blBest = -1;

        void StartPieces()
        {
            float k = K;
            if (_start == null)
            {
                var s = new UiSvg((float)(SW * k), (float)(SH * k));
                Card(s, 0, 0, s.W, s.H, k);
                float cx = s.W / 2;
                Text(s, "Air Hockey", cx, 75 - (float)SY, 42, 40, k, spacing: .5f);
                Text(s, "Dance Club games table", cx, 119 - (float)SY, 24.3f, 18, k);
                Text(s, "YOUR MALLET", cx, 152 - (float)SY, 20.25f, 15, k, spacing: 2, opacity: .75f);
                Text(s, "RIVAL", cx, 234 - (float)SY, 20.25f, 15, k, spacing: 2, opacity: .75f);
                _start = Pc("start", 60 * k); _start.Svg = s.Markup; _start.W = s.W; _start.H = s.H;
                _back = new ScreenPiece { Id = "hkf back", Svg = SleepArt.BackOrb, W = 62, H = 66, Margin = 2 };
            }
            _start.Transform = Affine.Translate(X(SX), Y(SY)); _list.Add(_start);
            // your mallet's colour
            for (int i = 0; i < COLS.Length; i++)
            {
                bool on = _play.Colour == i;
                var p = Swatch(i, on);
                double x = X(405 + 62 * i), y = Y(176);
                p.Transform = Held(_press == SwPress[i], x, y, 50 * _kh, 50 * _kh) * Affine.Translate(x - 12 * _kh, y - 12 * _kh); _list.Add(p);
            }
            // the rivals
            for (int i = 0; i < RIV.Length; i++)
            {
                var rv = RIV[i]; bool on = _play.RivalKey == rv.K;
                double x = X(309 + 112 * i), y = Y(258 - (on ? 2 : 0));
                var held = Held(_press == RvPress[i], x, y, 104 * _kh, 110 * _kh);
                var p = Tile(i, on);
                p.Transform = held * Affine.Translate(x - 8 * _kh, y - 8 * _kh); _list.Add(p);
                // its still in the tile's picture box (64 x 60 at 20, 8: the sketch's img 64 x 64 at 1.25 x, 3 px down; kept in shape)
                var st = Still(i);
                double bx = x + 20 * _kh, by = y + 8 * _kh, bw = 64 * _kh, bh = 60 * _kh;
                double sc = Math.Min(80 * _kh / st.W, 80 * _kh / st.H);
                double cx = bx + 32 * _kh, cy = by + 35 * _kh;
                st.Transform = held * Affine.Translate(cx - st.W * sc / 2, cy - st.H * sc / 2) * Affine.ScaleBy(sc, sc);
                var c = held.Apply(new Vec2(bx, by)); var c2 = held.Apply(new Vec2(bx + bw, by + bh));
                var clip = st.Clip ?? (st.Clip = new float[5]);   // (one array, set in place: no garbage a frame)
                clip[0] = (float)c.X; clip[1] = (float)c.Y; clip[2] = (float)(c2.X - c.X); clip[3] = (float)(c2.Y - c.Y); clip[4] = (float)(12 * _kh * (c2.X - c.X) / bw);
                _list.Add(st);
            }
            // the best against the rival picked
            var rk = _play.RivalKey; int best = Best(rk);
            if (_blFor != rk || _blBest != best) { _blFor = rk; _blBest = best; _blText = "Best vs " + RivalOf(rk).N + ": " + StarStr(best); }
            string line = _blText;
            if (!_bestLine.TryGetValue(line, out var bl))
            {
                var s = new UiSvg((float)(SW * k), 22 * k);
                Text(s, line, s.W / 2, 0, 21.6f, 16, k);
                bl = Pc("best " + line, 4 * k); bl.Svg = s.Markup; bl.W = s.W; bl.H = s.H;
                _bestLine[line] = bl;
            }
            bl.Transform = Affine.Translate(X(SX), Y(372)); _list.Add(bl);
            AddBtn("PLAY", true, 423, 404, 134, 53, "play");
            AddBtn("HOW TO PLAY", false, 569, 404, 178, 53, "how");
            Orb();
        }
        // the app's back orb (the house's way out: the sketch has none), as Bubble Scrub's over its room
        void Orb()
        {
            double x = X(19), y = Y(17), s = _kh;
            _back.Transform = Held(_press == "back", x, y, 62 * s, 66 * s) * Affine.Translate(x, y) * Affine.ScaleBy(s, s); _back.Opacity = 1; _list.Add(_back);
        }
        bool OnOrb(float x, float y) => x <= X(19 + 62 + 8) && y <= Y(17 + 66 + 8);

        // .sw: a 50 px disc of the colour in a white ring, a brown rim and lip; .on: a gold ring and glow (12 px round it)
        ScreenPiece Swatch(int i, bool on)
        {
            var p = _sw[i, on ? 1 : 0];
            if (p != null) return p;
            float k = K, o = 12 * k, d = 50 * k;
            var s = new UiSvg(d + 2 * o, d + 2 * o);
            var sh = on ? new[] { new Shadow("#f2aa1c", 0, 0, 0, 5 * k), new Shadow("#ffd75e", 0, 0, 14 * k, 6 * k) }
                        : new[] { new Shadow(BR2, 0, 0, 0, 3 * k), new Shadow(BR2, 0, 4 * k, 0, 3 * k) };
            s.Box(o, o, d, d, new BoxStyle { Background = COLS[i], Radius = d / 2, BorderWidth = 4 * k, BorderColor = "#ffffff", Shadows = sh });
            p = Pc("sw " + i + (on ? " on" : ""), 12 * k); p.Svg = s.Markup; p.W = s.W; p.H = s.H;
            return _sw[i, on ? 1 : 0] = p;
        }

        // .rc: a white tile in the rarity's colour (Tutti's rim a rainbow), the picture box, the name, the rarity; .on: cream, a gold ring
        ScreenPiece Tile(int i, bool on)
        {
            var p = _tile[i, on ? 1 : 0];
            if (p != null) return p;
            var rv = RIV[i]; float k = K, o = 8 * k, w = 104 * k, h = 110 * k;
            var s = new UiSvg(w + 2 * o, h + 2 * o);
            bool rb = rv.K == "tutti";
            string fill = on ? "#fff4c8" : "#ffffff";
            var sh = on ? new[] { new Shadow("#f2aa1c", 0, 0, 0, 4 * k), new Shadow("#b9770e", 0, 4 * k, 0, 4 * k) }
                        : new[] { new Shadow(rb ? "#a65cff" : rv.Rc, 0, 4 * k, 0) };
            if (rb)
            {
                s.Box(o, o, w, h, new BoxStyle { Gradient = Rainbow, GradientAngle = 90, Radius = 18 * k, Shadows = sh });
                s.Box(o + 3 * k, o + 3 * k, w - 6 * k, h - 6 * k, new BoxStyle { Background = fill, Radius = 15 * k });
            }
            else s.Box(o, o, w, h, new BoxStyle { Background = fill, Radius = 18 * k, BorderWidth = 3 * k, BorderColor = rv.Rc, Shadows = sh });
            // the picture box: white to a tint of the rarity's colour (radial at 50 % 40 %)
            var rc = Hex(rv.Rc);
            string tint = Css(new[] { Mix(rc[0], .22), Mix(rc[1], .22), Mix(rc[2], .22) });
            string gid = "pg" + i;
            s.Def($"<radialGradient id=\"{gid}\" cx=\"50%\" cy=\"40%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"1\" stop-color=\"{tint}\"/></radialGradient>");
            s.Raw($"<rect x=\"{Fm(o + 20 * k)}\" y=\"{Fm(o + 8 * k)}\" width=\"{Fm(64 * k)}\" height=\"{Fm(60 * k)}\" rx=\"{Fm(12 * k)}\" fill=\"url(#{gid})\"/>");
            float cx = o + w / 2;
            Text(s, rv.N, cx, (o / k) + 68, 18.7f, 17, k);
            string ra = rv.R.ToUpperInvariant();
            if (rb)
            {
                s.Def($"<linearGradient id=\"rbt\" x1=\"{Fm(cx - 34 * k)}\" y1=\"0\" x2=\"{Fm(cx + 34 * k)}\" y2=\"0\" gradientUnits=\"userSpaceOnUse\">{Stops(Rainbow)}</linearGradient>");
                Text(s, ra, cx, (o / k) + 87, 14.3f, 13, k, spacing: .5f, color: "url(#rbt)");
            }
            else Text(s, ra, cx, (o / k) + 87, 14.3f, 13, k, spacing: .5f, color: Css(new[] { Dim(rc[0]), Dim(rc[1]), Dim(rc[2]) }));
            p = Pc("tile " + rv.K + (on ? " on" : ""), 8 * k); p.Svg = s.Markup; p.W = s.W; p.H = s.H;
            return _tile[i, on ? 1 : 0] = p;
        }
        static readonly string[] Rainbow = { "#ff3b6b", "#ffb020", "#35d07f", "#2aa8ff", "#a65cff", "#ff3b6b" };
        static string Stops(string[] c) { var sb = new StringBuilder(); for (int i = 0; i < c.Length; i++) sb.Append($"<stop offset=\"{Fm((double)i / (c.Length - 1))}\" stop-color=\"{c[i]}\"/>"); return sb.ToString(); }
        static byte Mix(byte c, double a) => (byte)Math.Round(255 + (c - 255) * a);
        static byte Dim(byte c) => (byte)Math.Round(c * .82);

        ScreenPiece Still(int i)
        {
            var p = _still[i];
            if (p != null) return p;
            var k = RIV[i].K; var (sw, sh) = StillSize(k);
            p = new ScreenPiece { Id = "hkf still " + k, Picture = StillOf(k), W = sw, H = sh, Margin = 0 };
            return _still[i] = p;
        }
        /// <summary>The rivals' stills (the host decodes them ahead).</summary>
        public IEnumerable<string> Stills() { foreach (var r in RIV) yield return StillOf(r.K); }

        // ================================================================================================================
        // 2. HOW TO PLAY (#cHow: 580 wide)
        // ================================================================================================================
        ScreenPiece _how; double _howY, _howH;
        static readonly string[] HowText =
        {
            "You look down the table from your end. Drag anywhere and your mallet follows on your half, the near side. Smack the puck into the slot under your rival at the far end.",
            "First to 7 goals wins. Win by 1-2 for one star, by 3-4 for two, by 5 or more for three.",
        };
        void HowPieces()
        {
            float k = K;
            if (_how == null)
            {
                // the height first (the paragraphs' lines), then the card
                var st = new TextStyle { Font = Body, Size = 19 * k, Color = BR };
                float lh = 25.65f * k, y = 71 * k;
                var probe = new UiSvg(1, 1);
                for (int i = 0; i < HowText.Length; i++) { if (i > 0) y += 6 * k; y = SleepArt.Wrap(probe, HowText[i], 33 * k, y, 514 * k, st, 0, lh); }
                _howH = y / k + 8 + 53 + 31;
                _howY = (StageH - _howH) / 2;
                var s = new UiSvg(580 * k, (float)(_howH * k));
                Card(s, 0, 0, s.W, s.H, k);
                Text(s, "How to play", s.W / 2, 23, 42, 40, k, spacing: .5f);
                y = 71 * k;
                for (int i = 0; i < HowText.Length; i++) { if (i > 0) y += 6 * k; y = SleepArt.Wrap(s, HowText[i], 33 * k, y + (lh - UiSvg.LineBox(st)) / 2, 514 * k, st, 0, lh) - (lh - UiSvg.LineBox(st)) / 2; }
                _how = Pc("how", 60 * k); _how.Svg = s.Markup; _how.W = s.W; _how.H = s.H;
            }
            _how.Transform = Affine.Translate(X(295), Y(_howY)); _list.Add(_how);
            AddBtn("GOT IT", true, 508, _howY + _howH - 31 - 53, 154, 53, "got");
        }

        // ================================================================================================================
        // 3. the match: the pause button (#pb, 52 px, right 16, top 12) and the pause card (#cPause: 580 x 163 at 295, 188)
        // ================================================================================================================
        ScreenPiece _pb, _pause;
        double PbX => _w - (16 + 52) * _kh;   // (to the screen's right edge, as the sketch's to its stage's)
        double PbY => Y(12);
        bool OnPb(float x, float y) => In(PbX - 10 * _kh, PbY - 6 * _kh, 72 * _kh, 72 * _kh, x, y);
        void PlayPieces()
        {
            foreach (var p in _play.Frame(_now())) _list.Add(p);
            float k = K;
            if (_play.Paused)
            {
                if (_pause == null)
                {
                    var s = new UiSvg(580 * k, 163 * k);
                    Card(s, 0, 0, s.W, s.H, k);
                    Text(s, "Paused", s.W / 2, 23, 42, 40, k, spacing: .5f);
                    _pause = Pc("pause", 60 * k); _pause.Svg = s.Markup; _pause.W = s.W; _pause.H = s.H;
                }
                _pause.Transform = Affine.Translate(X(295), Y(188)); _list.Add(_pause);
                AddBtn("RESUME", true, 443, 267, 172, 53, "resume");
                AddBtn("MENU", false, 627, 267, 101, 53, "quit");
                return;
            }
            if (!_play.Playing) return;
            if (_pb == null)
            {
                float d = 52 * k;
                var s = new UiSvg(d, d + 4 * k);
                s.Box(0, 4 * k, d, d, new BoxStyle { Background = "#b9770e", Radius = d / 2 });
                s.Box(0, 0, d, d, new BoxStyle { Gradient = new[] { "#ffe27a", "#f2aa1c" }, Radius = d / 2, BorderWidth = 3 * k, BorderColor = "#b9770e" });
                // ❚❚ (22 px)
                s.Box(d / 2 - 7.5f * k, d / 2 - 8 * k, 5.5f * k, 16 * k, new BoxStyle { Background = BR, Radius = 1.5f * k });
                s.Box(d / 2 + 2 * k, d / 2 - 8 * k, 5.5f * k, 16 * k, new BoxStyle { Background = BR, Radius = 1.5f * k });
                _pb = Pc("pause button", 4 * k); _pb.Svg = s.Markup; _pb.W = s.W; _pb.H = s.H;
            }
            _pb.Transform = Held(_press == "pb", PbX, PbY, 52 * _kh, 52 * _kh) * Affine.Translate(PbX, PbY); _list.Add(_pb);
        }

        // ================================================================================================================
        // 4. the result (#cEnd: 580 wide; a line of rewards under the best, so 22 px taller than the sketch's 321)
        // ================================================================================================================
        ScreenPiece _end; int _stars, _coins; double _fun; int _funN;
        const double EndH = 343, EndY = (540 - EndH) / 2;
        void OnOver()
        {
            var rk = _play.RivalKey;
            _stars = _play.Sim.Stars;
            if (_play.Sim.Won) SaveBest(rk, _stars);
            // the house's rewards: fun to each of the player's own at the table, coins by the stars
            _coins = HockeyRewards.Coins(_stars);
            _fun = HockeyRewards.FunGain(_stars);
            var at = HockeyRewards.AtTable(rk, _squad);
            _funN = at.Count;
            foreach (var k in at) RaiseFun?.Invoke(k, _fun);
            if (_coins > 0) Coins?.Invoke(_coins);
            _end = null;
            Now = Page.End;
        }
        void EndPieces()
        {
            foreach (var p in _play.Frame(_now())) _list.Add(p);
            float k = K;
            if (_end == null)
            {
                var sim = _play.Sim; var rk = _play.RivalKey;
                var s = new UiSvg(580 * k, (float)(EndH * k));
                Card(s, 0, 0, s.W, s.H, k);
                float cx = s.W / 2;
                Text(s, sim.Won ? "You win!" : "So close!", cx, 23, 42, 40, k, spacing: .5f);
                Text(s, sim.Sc[0].ToString(CultureInfo.InvariantCulture) + " – " + sim.Sc[1].ToString(CultureInfo.InvariantCulture), cx, 67, 59.4f, 44, k);
                Text(s, StarStr(_stars), cx, 128, 72.9f, 54, k, spacing: 6, color: "#f2aa1c", shadows: new[] { new Shadow("#b9770e", 0, 3 * k, 0) });
                Text(s, "Best vs " + RivalOf(rk).N + ": " + StarStr(Best(rk)), cx, 207, 21.6f, 16, k);
                Text(s, RewardLine(), cx, 229, 21.6f, 16, k, color: "#2f7a3a");
                _end = Pc("end " + sim.Sc[0] + "-" + sim.Sc[1] + " " + rk, 60 * k); _end.Svg = s.Markup; _end.W = s.W; _end.H = s.H;
            }
            _end.Transform = Affine.Translate(X(295), Y(EndY)); _list.Add(_end);
            AddBtn("PLAY AGAIN", true, 414, EndY + 258, 229, 53, "again");
            AddBtn("MENU", false, 655, EndY + 258, 101, 53, "menu");
        }
        string RewardLine()
        {
            string fun = _funN > 0 ? "fun +" + _fun.ToString(CultureInfo.InvariantCulture) + (_funN == 1 ? " for the squishy at the table" : " for " + _funN + " at the table") : null;
            string coins = _coins > 0 ? "+" + _coins.ToString(CultureInfo.InvariantCulture) + " coins" : null;
            if (coins != null && fun != null) return coins + " · " + fun;
            return coins ?? fun ?? "Win to earn coins";
        }

        // ---- going between pages ---------------------------------------------------------------------------------------------
        void Go(Page p) { Now = p; }
        void PlayNow() { _play.Start(); Go(Page.Play); }
        void Menu() { _play.ToMenu(); Go(Page.Start); }

        // ---- IScreenView ----------------------------------------------------------------------------------------------------
        public List<ScreenPiece> Pieces()
        {
            LoadRec();
            _list.Clear();
            switch (Now)
            {
                case Page.Start: foreach (var p in _play.Frame(_now())) _list.Add(p); StartPieces(); break;
                case Page.How: foreach (var p in _play.Frame(_now())) _list.Add(p); HowPieces(); break;
                case Page.Play: PlayPieces(); break;
                case Page.End: EndPieces(); break;
            }
            return _list;
        }

        string _press;
        public void Down(float x, float y)
        {
            _press = null;
            switch (Now)
            {
                case Page.Start:
                    if (OnOrb(x, y)) { _press = "back"; break; }
                    for (int i = 0; i < COLS.Length; i++) if (InStage(405 + 62 * i - 6, 170, 62, 62, x, y)) _press = SwPress[i];
                    for (int i = 0; i < RIV.Length; i++) if (InStage(309 + 112 * i - 4, 254, 112, 118, x, y)) _press = RvPress[i];
                    if (InStage(423, 404, 134, 58, x, y)) _press = "play";
                    else if (InStage(569, 404, 178, 58, x, y)) _press = "how";
                    break;
                case Page.How:
                    if (InStage(508, _howY + _howH - 84, 154, 58, x, y)) _press = "got";
                    break;
                case Page.Play:
                    if (_play.Paused)
                    {
                        if (InStage(443, 267, 172, 58, x, y)) _press = "resume";
                        else if (InStage(627, 267, 101, 58, x, y)) _press = "quit";
                    }
                    else if (_play.Playing && OnPb(x, y)) _press = "pb";
                    else _play.Finger(x, y);
                    break;
                case Page.End:
                    if (InStage(414, EndY + 258, 229, 58, x, y)) _press = "again";
                    else if (InStage(655, EndY + 258, 101, 58, x, y)) _press = "menu";
                    break;
            }
        }

        public void Move(float x, float y)
        {
            if (Now == Page.Play && _press == null) _play.Finger(x, y);
        }

        public void Up(float x, float y)
        {
            var pr = _press; _press = null;
            if (pr == null) return;
            switch (Now)
            {
                case Page.Start:
                    if (pr == "back" && OnOrb(x, y)) { Tap(); OnBack?.Invoke(); }
                    else if (pr == "play" && InStage(423, 404, 134, 58, x, y)) { Tap(); PlayNow(); }
                    else if (pr == "how" && InStage(569, 404, 178, 58, x, y)) { Tap(); Go(Page.How); }
                    else if (pr.StartsWith("sw", StringComparison.Ordinal)) { int i = pr[2] - '0'; if (InStage(405 + 62 * i - 6, 170, 62, 62, x, y)) { Tap(); _play.PickColour(i); } }
                    else if (pr.StartsWith("rv", StringComparison.Ordinal)) { int i = pr[2] - '0'; if (InStage(309 + 112 * i - 4, 254, 112, 118, x, y)) { Tap(); _play.PickRival(RIV[i].K); } }
                    break;
                case Page.How:
                    if (InStage(508, _howY + _howH - 84, 154, 58, x, y)) { Tap(); Go(Page.Start); }
                    break;
                case Page.Play:
                    if (pr == "pb" && OnPb(x, y)) { Tap(); _play.Pause(); }
                    else if (pr == "resume" && InStage(443, 267, 172, 58, x, y)) { Tap(); _play.Resume(); }
                    else if (pr == "quit" && InStage(627, 267, 101, 58, x, y)) { Tap(); Menu(); }
                    break;
                case Page.End:
                    if (pr == "again" && InStage(414, EndY + 258, 229, 58, x, y)) { Tap(); PlayNow(); }
                    else if (pr == "menu" && InStage(655, EndY + 258, 101, 58, x, y)) { Tap(); Menu(); }
                    break;
            }
        }

        /// <summary>Android's back: out from the first card; to it from HOW TO PLAY and the result; a match paused / resumed.</summary>
        public void Back()
        {
            switch (Now)
            {
                case Page.Start: OnBack?.Invoke(); break;
                case Page.How: Go(Page.Start); break;
                case Page.Play: if (_play.Paused) _play.Resume(); else _play.Pause(); break;
                case Page.End: Menu(); break;
            }
        }
        /// <summary>The app left (or the phone locked): a match pauses (the sketch's blur / visibilitychange).</summary>
        public void Suspend() { if (Now == Page.Play) _play.Pause(); }

        // ---- for the tests ----
        public void TestGo(Page p) => Go(p);
        public void TestPlay() => PlayNow();
        public void TestOver() => OnOver();
    }
}
