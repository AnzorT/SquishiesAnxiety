// "NEW GAME UNLOCKED!" over whatever screen is up (the user, 2026-12-08: after buying a bed, show that the game was
// unlocked, "something dynamic so that we can use it in the other rooms as well and not just something custom"): it plays
// for any UnlockInfo (Screens/Unlock/UnlockInfo.cs: one card or several, each a name and a poster), the same way every
// time. Pure C# (no UnityEngine): tools/unity/unlock-test draws it frame by frame and runs it in Chrome.
//
// On its clock (ms from its start; a tap skips ahead):
//   0      the screen dims (a purple vignette)
//   120    the cards come in one after another (from a little low, popping to size), locked: the poster greyed and
//          shaded, a gold padlock on it; the Because line over them ("Starry Bed bought!")
//   650    the padlocks rattle, harder and harder, a glow grows behind each card (sd_locked)
//   1450   the first card's padlock bursts (the next ones 280 ms apart): its shackle springs up, the lock tumbles away, a
//          white flash on the poster, a shock ring and a burst of stars and confetti, the poster lights up in colour, a
//          NEW! chip pops on its corner, rays start turning behind the row (sd_unlock, sd_confetti)
//   +120   "NEW GAME UNLOCKED!" pops in over the cards (the Because line goes)    +500  the Where line ("Play it in
//          BEDROOM GAMES")    +680  PLAY NOW and LATER
// PLAY NOW: it fades (OnDone(true): the host opens the games). LATER or Android's back: the words and buttons fade and the
// cards fly into the button that has them now (UnlockInfo.TargetX/Y; none: they shrink where they are), then OnDone(false).
// The pieces: each drawn once and moved, scaled and faded each frame (OPTIMIZATION.md), brought in two a frame from the
// first frames on (a piece at opacity 0 isn't drawn by the GPU), so no frame draws many; the posters are pictures shown as
// they are (their host decodes them ahead), cut to their window with a clip; the same objects every frame (no garbage).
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
    public sealed class UnlockView : IScreenView
    {
        public readonly UnlockInfo Info;
        public readonly float W, H;
        /// <summary>It's gone, faded out (true: PLAY NOW; false: LATER or Android's back).</summary>
        public Action<bool> OnDone;

        // ---- the clock (ms) ----
        public const double FADE_MS = 260, CARD_AT = 120, CARD_MS = 440, CARD_STEP = 110, BECAUSE_AT = 260, CHARGE_AT = 650, BURST = 1450,
            BURST_STEP = 280, OPEN_MS = 320, FLY_MS = 680, FLY_STEP = 70, LAND_MS = 360, PLAY_OUT = 260, WORDS_OUT = 200;
        double BurstAt(int i) => BURST + i * BURST_STEP;
        double TitleAt => BurstAt(N - 1) + 120;
        double WhereAt => TitleAt + 380;
        double ButtonsAt => WhereAt + 180;
        bool Ready => T >= ButtonsAt + 150;
        /// <summary>How long the buttons have been up (ms; negative before).</summary>
        public double ShownFor => T - ButtonsAt;

        readonly Ticker _t;
        readonly double _t0;
        double _skip;
        double T => _t.Now - _t0 + _skip;
        int N => _cards.Count;

        static readonly Func<double, double> OutBack = Easing.Out(Easing.Back(1.7)), OutBack2 = Easing.Out(Easing.Back(2.4)), OutCubic = Easing.Out(Easing.Cubic),
            InOutCubic = Easing.InOut(Easing.Cubic), OutQuad = Easing.Out(Easing.Quad);

        // ---- layout (dp) ----
        const float EDGE = 20, GAP = 18, P = 9, NAME_H = 28, R_CARD = 16, R_WIN = 10, BTN_GAP = 18, MAX_PW = 300;
        const float GLOW = 120, RAYS = 200, RING = 120;
        readonly float _pw, _ph, _cw, _ch, _rowY, _titleY, _titleS, _whereY, _btnY;
        float _titleW, _titleH;

        sealed class Card
        {
            public UnlockCard Src;
            public float Sp;                       // the poster's dp per picture px
            public ScreenPiece Glow, Frame, Locked, Open, Tint, Flash, Rim, Ring, Shackle, Body, Chip;
            public readonly List<ScreenPiece> LockedOvers = new List<ScreenPiece>(), Overs = new List<ScreenPiece>();
            public readonly List<UnlockPoster.Over> LockedOverSrc = new List<UnlockPoster.Over>(), OverSrc = new List<UnlockPoster.Over>();
            public readonly List<Particle> Parts = new List<Particle>();
            public readonly float[] Clip = new float[5];
            public float Side;                     // which way its lock tumbles
        }
        sealed class Particle { public ScreenPiece P; public double Ang, Speed, Spin, Life, Delay; public float S; }

        readonly List<Card> _cards = new List<Card>();
        ScreenPiece _scrim, _rays, _because, _title, _where, _playLip, _playFace, _laterLip, _laterFace, _land;
        readonly CardArt.ButtonLook _play, _later;
        readonly List<ScreenPiece> _order = new List<ScreenPiece>();   // the order they're brought in (two a frame)
        readonly HashSet<ScreenPiece> _in = new HashSet<ScreenPiece>();
        readonly List<ScreenPiece> _list = new List<ScreenPiece>();
        readonly (double at, string name)[] _sounds;
        int _sound;

        public UnlockView(UnlockInfo info, float w, float h, Ticker ticker)
        {
            Info = info ?? new UnlockInfo(); W = w; H = h; _t = ticker; _t0 = ticker.Now;
            foreach (var c in Info.Cards) if (c?.Poster != null) _cards.Add(new Card { Src = c });
            int n = Math.Max(1, N);
            // the words and buttons first: the cards get the height that's left
            _play = Info.Play != null ? new CardArt.ButtonLook("gold", Info.Play, 18, 22, 8) : null;
            _later = new CardArt.ButtonLook(Info.Play != null ? "white" : "gold", Info.Later ?? "OK!", 18, 22, 8);
            float btnH = Math.Max(_play?.H ?? 0, _later.H);
            _titleS = n > 1 ? 30 : 34;
            (_titleW, _titleH) = LetteringSize(Info.TitleText, _titleS);
            while (_titleW > W - 2 * EDGE && _titleS > 18) { _titleS -= 2; (_titleW, _titleH) = LetteringSize(Info.TitleText, _titleS); }
            float whereH = Info.Where != null ? LH(Halo(14)) : 0;
            float fixedH = _titleH + 4 + 8 + whereH + 8 + btnH;
            // the poster's shape: the first card's window (the poster cards' windows: 1268 x 715, 1.77 : 1)
            var p0 = N > 0 ? _cards[0].Src.Poster : null;
            float aspect = p0 != null && p0.WinH > 0 ? p0.WinW / p0.WinH : 2.015f;
            float byW = (W - 2 * EDGE - (n - 1) * GAP) / n - 2 * P;
            float byH = (H - 24 - fixedH - 2 * P - 4 - NAME_H) * aspect;
            _pw = Math.Max(60, Math.Min(MAX_PW, Math.Min(byW, byH)));
            _ph = _pw / aspect;
            _cw = _pw + 2 * P; _ch = P + _ph + 4 + NAME_H + P;
            // stacked in the middle: the title, the cards, the Where line, the buttons
            float total = _titleH + 4 + _ch + 8 + whereH + 8 + btnH;
            _titleY = Math.Max(8, (H - total) / 2);
            _rowY = _titleY + _titleH + 4;
            _whereY = _rowY + _ch + 8;
            _btnY = _whereY + whereH + 8;
            Buttons();
            Build();
            // the sounds, each once, in order
            var s = new List<(double, string)> { (CARD_AT, "swoosh"), (CHARGE_AT, "sd_locked") };
            for (int i = 0; i < N; i++) { s.Add((BurstAt(i), i == 0 ? "sd_unlock" : "popOpen")); if (i == 0) s.Add((BurstAt(0) + 40, "sd_confetti")); }
            s.Add((TitleAt, "sparkle"));
            _sounds = s.ToArray();
        }

        static ScreenPiece Make(string id, string svg, float w, float h, float margin = 2) => new ScreenPiece { Id = id, Svg = svg, W = w, H = h, Margin = margin };

        void Build()
        {
            // the dim: LEVEL UP's purple vignette, small and stretched over the screen
            var v = new UiSvg(64, 32);
            v.Def("<radialGradient id=\"vg\" cx=\"0.5\" cy=\"0.45\" r=\"0.75\"><stop offset=\"0\" stop-color=\"#3a1e5c\" stop-opacity=\"0.66\"/><stop offset=\"0.6\" stop-color=\"#1e0c34\" stop-opacity=\"0.8\"/><stop offset=\"1\" stop-color=\"#0e0418\" stop-opacity=\"0.9\"/></radialGradient>");
            v.Raw("<rect x=\"0\" y=\"0\" width=\"64\" height=\"32\" fill=\"url(#vg)\"/>");
            _scrim = Make("u-scrim", v.Markup, 64, 32, 0);
            // the rays behind the row (drawn small, scaled up: they're soft)
            var r = new UiSvg(RAYS, RAYS);
            r.Def("<radialGradient id=\"ry\" cx=\"0.5\" cy=\"0.5\" r=\"0.5\"><stop offset=\"0.15\" stop-color=\"#fffbe6\" stop-opacity=\"0.9\"/><stop offset=\"0.5\" stop-color=\"#ffd66e\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"#ffd66e\" stop-opacity=\"0\"/></radialGradient>");
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < 16; i++)
            {
                double a0 = (i * 22.5 - 5) * Math.PI / 180, a1 = (i * 22.5 + 5) * Math.PI / 180, c = RAYS / 2, R = RAYS / 2;
                sb.Append($"M{F(c)} {F(c)}L{F(c + R * Math.Sin(a0))} {F(c - R * Math.Cos(a0))}L{F(c + R * Math.Sin(a1))} {F(c - R * Math.Cos(a1))}Z");
            }
            r.Raw($"<path d=\"{sb}\" fill=\"url(#ry)\"/>");
            _rays = Make("u-rays", r.Markup, RAYS, RAYS, 0);
            // the pieces every card has the same of: drawn once, each card its own copy (a piece is one place on screen)
            string glow = GlowSvg(), tint = WindowSvg("rgba(26,12,44,0.42)"), flash = WindowSvg("#fffdf4"), rim = RimSvg(), ring = RingSvg(),
                shackle = ShackleSvg(), body = BodySvg(), chip = ChipSvg(out float chipW, out float chipH);
            _chipW = chipW; _chipH = chipH;
            string[] conf = { "#ff6b8a", "#ffd84a", "#6ad8ff", "#7ee07a", "#c896ff", "#ff9a3a" };
            for (int ci = 0; ci < N; ci++)
            {
                var c = _cards[ci]; var po = c.Src.Poster; string k = "u" + ci + "-";
                c.Sp = po.WinW > 0 ? _pw / po.WinW : 1;
                c.Side = ci % 2 == 0 ? 1 : -1;
                c.Glow = Make(k + "glow", glow, GLOW, GLOW, 0);
                c.Frame = Make(k + "frame", FrameSvg(c.Src.Name), _cw, _ch, 8);
                c.Locked = po.Locked != null ? new ScreenPiece { Id = k + "locked", Picture = po.Locked, W = po.PicW * c.Sp, H = po.PicH * c.Sp, Margin = 0 } : null;
                c.Open = new ScreenPiece { Id = k + "open", Picture = po.Open, W = po.PicW * c.Sp, H = po.PicH * c.Sp, Margin = 0 };
                for (int i = 0; i < po.LockedOvers.Count; i++) { var o = po.LockedOvers[i]; c.LockedOverSrc.Add(o); c.LockedOvers.Add(new ScreenPiece { Id = k + "lover" + i, Picture = o.Picture, W = o.W * c.Sp, H = o.H * c.Sp, Margin = 0 }); }
                for (int i = 0; i < po.Overs.Count; i++) { var o = po.Overs[i]; c.OverSrc.Add(o); c.Overs.Add(new ScreenPiece { Id = k + "over" + i, Picture = o.Picture, W = o.W * c.Sp, H = o.H * c.Sp, Margin = 0 }); }
                c.Tint = Make(k + "tint", tint, _pw, _ph, 0);
                c.Flash = Make(k + "flash", flash, _pw, _ph, 0);
                c.Rim = Make(k + "rim", rim, _pw + 6, _ph + 6, 1);
                c.Ring = Make(k + "ring", ring, RING, RING, 0);
                c.Shackle = Make(k + "shackle", shackle, SHACKLE_W, SHACKLE_H, 3);
                c.Body = Make(k + "body", body, BODY_W, BODY_H, 4);
                c.Chip = Make(k + "chip", chip, chipW, chipH, 4);
                // the burst: stars, sparkles and confetti (LEVEL UP's)
                var rnd = new Random(ci * 7919 + 17);
                for (int i = 0; i < 14; i++)
                {
                    string svg; float s;
                    if (i % 3 == 0) { s = 16; svg = LevelUpView.Star(s, i % 2 == 0 ? "#ffd84a" : "#fffbe6"); }
                    else if (i % 3 == 1) { s = 14; svg = new UiSvg(s, s).Box(2, 4.5f, 10, 5, new BoxStyle { Background = conf[(i + ci) % conf.Length], Radius = 1.5f }).Markup; }
                    else { s = 12; svg = LevelUpView.Spark(s, i % 2 == 0 ? "#ffffff" : conf[(i + 2 + ci) % conf.Length]); }
                    c.Parts.Add(new Particle
                    {
                        P = Make(k + "p" + i, svg, s, s, 1), S = s,
                        Ang = i * 360.0 / 14 + rnd.NextDouble() * 14, Speed = 0.16 + rnd.NextDouble() * 0.22, Spin = (rnd.NextDouble() - 0.5) * 0.9,
                        Life = 900 + rnd.NextDouble() * 500, Delay = rnd.NextDouble() * 50,
                    });
                }
            }
            // the words
            if (Info.Because != null) { var bs = TextBox(Info.Because, Halo(15)); _because = Make("u-because", bs.Markup, bs.W, bs.H, 4); }
            var ts = new UiSvg(_titleW, _titleH);
            Lettering(ts, Info.TitleText, "gold", _titleS, 0, 0);
            _title = Make("u-title", ts.Markup, _titleW, _titleH, 8);
            if (Info.Where != null) { var ws = TextBox(Info.Where, Halo(14)); _where = Make("u-where", ws.Markup, ws.W, ws.H, 4); }
            // the buttons
            if (_play != null) { _playLip = Make("u-play-lip", _play.LipMarkup(), _play.RingW, _play.RingH, 2); _playFace = Make("u-play", _play.FaceMarkup(), _play.RingW, _play.RingH, 2); }
            _laterLip = Make("u-later-lip", _later.LipMarkup(), _later.RingW, _later.RingH, 2); _laterFace = Make("u-later", _later.FaceMarkup(), _later.RingW, _later.RingH, 2);
            // the ring where the cards land (LATER)
            var lr = new UiSvg(RING, RING);
            lr.Raw($"<circle cx=\"{RING / 2}\" cy=\"{RING / 2}\" r=\"{RING / 2 - 5}\" fill=\"none\" stroke=\"#ffd84a\" stroke-width=\"7\"/>");
            _land = Make("u-land", lr.Markup, RING, RING, 0);

            // brought in two a frame: what's seen first, first (the dim, the frames and the locks), the burst's well before it
            _order.Add(_scrim);
            foreach (var c in _cards) { _order.Add(c.Frame); if (c.Locked != null) _order.Add(c.Locked); _order.AddRange(c.LockedOvers); _order.Add(c.Tint); _order.Add(c.Rim); _order.Add(c.Shackle); _order.Add(c.Body); }
            if (_because != null) _order.Add(_because);
            foreach (var c in _cards) { _order.Add(c.Glow); _order.Add(c.Open); _order.AddRange(c.Overs); _order.Add(c.Flash); _order.Add(c.Ring); _order.Add(c.Chip); }
            _order.Add(_rays);
            foreach (var c in _cards) foreach (var q in c.Parts) _order.Add(q.P);
            _order.Add(_title);
            if (_where != null) _order.Add(_where);
            if (_play != null) { _order.Add(_playLip); _order.Add(_playFace); }
            _order.Add(_laterLip); _order.Add(_laterFace);
            if (Flies) _order.Add(_land);
            // (the dim and the first card's frame the first frame)
            _in.Add(_scrim); if (N > 0) _in.Add(_cards[0].Frame);
        }

        // ---- the drawings ------------------------------------------------------------------------------------------
        const float BODY_W = 46, BODY_H = 38, SHACKLE_W = 34, SHACKLE_H = 34;
        float _chipW, _chipH;

        static string GlowSvg()
        {
            var g = new UiSvg(GLOW, GLOW);
            g.Def("<radialGradient id=\"gl\"><stop offset=\"0\" stop-color=\"#fffbe6\"/><stop offset=\"0.4\" stop-color=\"#ffd66e\" stop-opacity=\"0.75\"/><stop offset=\"1\" stop-color=\"#ffb02e\" stop-opacity=\"0\"/></radialGradient>");
            g.Raw($"<circle cx=\"{GLOW / 2}\" cy=\"{GLOW / 2}\" r=\"{GLOW / 2}\" fill=\"url(#gl)\"/>");
            return g.Markup;
        }

        // the card: a wood plaque (the yard cards' look), the window's dark bed under the poster, the name under it
        string FrameSvg(string name)
        {
            var s = new UiSvg(_cw, _ch);
            Plaque(s, 0, 0, _cw, _ch, "wood", R_CARD, 3, 2, 4);
            s.Box(P - 2, P - 2, _pw + 4, _ph + 4, new BoxStyle { Background = "#4a260c", Radius = R_WIN + 2 });
            var t = Ink(17);
            float tw = Kit.W(name ?? "", t);
            float size = tw > _cw - 16 ? Math.Max(11, 17 * (_cw - 16) / tw) : 17;
            if (size < 17) t = Ink(size);
            s.Text(name ?? "", 0, P + _ph + 4 + (NAME_H - LH(t)) / 2, t, _cw, 0.5f);
            return s.Markup;
        }

        string WindowSvg(string fill) => new UiSvg(_pw, _ph).Box(0, 0, _pw, _ph, new BoxStyle { Background = fill, Radius = R_WIN }).Markup;

        // the window's gold ring, over the poster's edge
        string RimSvg()
        {
            var s = new UiSvg(_pw + 6, _ph + 6);
            s.Raw($"<rect x=\"1.5\" y=\"1.5\" width=\"{F(_pw + 3)}\" height=\"{F(_ph + 3)}\" rx=\"{F(R_WIN + 1.5f)}\" fill=\"none\" stroke=\"#5a3010\" stroke-width=\"3\"/>");
            s.Raw($"<rect x=\"3\" y=\"3\" width=\"{F(_pw)}\" height=\"{F(_ph)}\" rx=\"{F(R_WIN)}\" fill=\"none\" stroke=\"#ffd474\" stroke-width=\"2.2\"/>");
            return s.Markup;
        }

        static string RingSvg()
        {
            var s = new UiSvg(RING, RING);
            s.Raw($"<circle cx=\"{RING / 2}\" cy=\"{RING / 2}\" r=\"{RING / 2 - 4}\" fill=\"none\" stroke=\"#fffbe6\" stroke-width=\"5\"/>");
            return s.Markup;
        }

        // the padlock: its shackle (a steel U) and its gold body with a keyhole, two pieces so the shackle can spring up
        static string ShackleSvg()
        {
            var s = new UiSvg(SHACKLE_W, SHACKLE_H);
            const string d = "M7 34V16a10 10 0 0 1 20 0V34";
            s.Raw($"<path d=\"{d}\" fill=\"none\" stroke=\"#5a3010\" stroke-width=\"10\" stroke-linecap=\"round\"/>");
            s.Raw($"<path d=\"{d}\" fill=\"none\" stroke=\"#c9d3df\" stroke-width=\"5.6\" stroke-linecap=\"round\"/>");
            s.Raw("<path d=\"M9.4 22V16a7.6 7.6 0 0 1 9-7.5\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.6\" stroke-linecap=\"round\" opacity=\"0.8\"/>");
            return s.Markup;
        }

        static string BodySvg()
        {
            var s = new UiSvg(BODY_W, BODY_H);
            s.Box(0, 2, BODY_W, BODY_H - 2, new BoxStyle { Background = "#5a3010", Radius = 10 });
            s.Box(0, 0, BODY_W, BODY_H - 3, new BoxStyle { Background = "#5a3010", Radius = 10 });
            s.Box(2.5f, 2.5f, BODY_W - 5, BODY_H - 8, new BoxStyle { Gradient = new[] { "#fff1b0", "#ffd650", "#f6a524", "#e08a12" }, GradientStops = new[] { 0f, 0.35f, 0.75f, 1 }, Radius = 8 });
            s.Box(6, 4.5f, BODY_W - 12, 6, new BoxStyle { Background = "rgba(255,255,255,0.55)", Radius = 3 });
            float cx = BODY_W / 2;
            s.Raw($"<circle cx=\"{F(cx)}\" cy=\"16.5\" r=\"4.6\" fill=\"#5a3010\"/><path d=\"M{F(cx - 2.6f)} 18.5L{F(cx - 3.6f)} 27H{F(cx + 3.6f)}L{F(cx + 2.6f)} 18.5Z\" fill=\"#5a3010\"/>");
            return s.Markup;
        }

        // the NEW! chip (the house's NEW badge's colours)
        static string ChipSvg(out float w, out float h)
        {
            var st = new TextStyle { Font = Display, Size = 13, Color = "#ffffff", LetterSpacing = 0.6f, Shadows = new[] { new Shadow("#8e1030", 0, 1.4f, 0) } };
            w = Kit.W("NEW!", st) + 20; h = LH(st) + 8;
            var s = new UiSvg(w, h);
            s.Box(0, 2, w, h - 2, new BoxStyle { Background = "#8e1030", Radius = 999 });
            s.Box(0, 0, w, h - 2, new BoxStyle { Gradient = new[] { "#ff8a9e", "#ff3d64" }, Radius = 999, BorderWidth = 2, BorderColor = "#ffffff" });
            s.Text("NEW!", 0, 3, st, w, 0.5f);
            return s.Markup;
        }

        // ---- the pointer ------------------------------------------------------------------------------------------
        string _pressed;
        // (each button's box and its ring's size, worked out once: ButtonLook measures its words on every W, H, RingW...)
        (float x, float y, float w, float h, float rw, float rh) PlayBox, LaterBox;

        void Buttons()
        {
            float lw = _later.W, pw = _play?.W ?? 0, total = lw + (_play != null ? BTN_GAP + pw : 0);
            float x0 = W / 2 - total / 2;
            LaterBox = (x0, _btnY, lw, _later.H, _later.RingW, _later.RingH);
            PlayBox = _play != null ? (x0 + lw + BTN_GAP, _btnY, pw, _play.H, _play.RingW, _play.RingH) : default;
        }
        static bool In((float x, float y, float w, float h, float rw, float rh) b, float x, float y) => b.w > 0 && x >= b.x - 6 && x < b.x + b.w + 6 && y >= b.y - 6 && y < b.y + b.h + 6;
        string HitButton(float x, float y)
        {
            if (_play != null && In(PlayBox, x, y)) return "play";
            if (In(LaterBox, x, y)) return "later";
            return null;
        }
        /// <summary>A button's box (dp) once it can be pressed, else null: "play" or "later" (the first-run tutorial lights it).</summary>
        public (float x, float y, float w, float h)? ButtonBox(string which)
        {
            if (!Ready || _end != null) return null;
            var b = which == "play" ? PlayBox : LaterBox;
            return b.w > 0 ? (b.x, b.y, b.w, b.h) : ((float, float, float, float)?)null;
        }
        /// <summary>A button's middle once it's up (dp: a test's tap): "play" or "later".</summary>
        public (float x, float y) ButtonMid(string which)
        {
            var b = which == "play" ? PlayBox : LaterBox;
            return (b.x + b.w / 2, b.y + b.h / 2);
        }

        public void Down(float x, float y)
        {
            _pressed = null;
            if (_end != null) return;
            if (Ready) _pressed = HitButton(x, y);
        }

        public void Move(float x, float y)
        {
            if (_pressed != null && HitButton(x, y) != _pressed) _pressed = null;
        }

        public void Up(float x, float y)
        {
            if (_end != null) { _pressed = null; return; }
            if (_pressed != null && HitButton(x, y) == _pressed)
            {
                var which = _pressed; _pressed = null;
                Audio.Snd.Play("tap");
                if (which == "play") Play(); else Later();
                return;
            }
            _pressed = null;
            // a tap while it plays: on to the next part (the first burst, then the end)
            double t = T;
            if (t < BURST - 80) _skip += BURST - 80 - t;
            else if (t < ButtonsAt) _skip += ButtonsAt - t;
        }

        /// <summary>Android's back: as LATER (once it's up; before that, on to the end first).</summary>
        public void Back()
        {
            if (_end != null) return;
            if (T < ButtonsAt) { _skip += ButtonsAt - T; return; }
            Later();
        }

        // ---- the end ----------------------------------------------------------------------------------------------
        // _end: null (playing / the buttons up), "play" (fading out), "later" (the cards flying into their button)
        string _end;
        double _endAt;
        bool _closed;

        /// <summary>PLAY NOW: it all fades, then OnDone(true).</summary>
        public void Play() { if (_end != null) return; _end = "play"; _endAt = _t.Now; }

        /// <summary>LATER: the words go, the cards fly into their button (or shrink), then OnDone(false).</summary>
        public void Later()
        {
            if (_end != null) return;
            if (T < ButtonsAt) _skip += ButtonsAt - T;   // (the bursts are over before anything flies)
            _end = "later"; _endAt = _t.Now;
            Audio.Snd.Play("whoosh");
        }
        bool Flies => !float.IsNaN(Info.TargetX) && !float.IsNaN(Info.TargetY);
        // (the last card reaching the button: the gold ring springs out of it, and the screen goes once it's done)
        double LandAt => FLY_MS * 0.86 + Math.Max(0, N - 1) * FLY_STEP;
        double LaterMs => Flies ? LandAt + LAND_MS : 320;

        // ---- each frame -------------------------------------------------------------------------------------------
        static double Clamp01(double v) => v < 0 ? 0 : v > 1 ? 1 : v;
        static double Lerp(double a, double b, double p) => a + (b - a) * p;
        double _all = 1, _words = 1;

        float CardX(int i) => W / 2 + (float)((i - (N - 1) / 2.0) * (_cw + GAP));
        float CardY => _rowY + _ch / 2;

        public List<ScreenPiece> Pieces()
        {
            double t = T, now = _t.Now;
            Sounds(t);
            // bring in the next pieces (two a frame)
            int brought = 0;
            foreach (var p in _order) if (!_in.Contains(p)) { _in.Add(p); if (++brought == 2) break; }
            _list.Clear();
            double e = _end == null ? 0 : now - _endAt;
            // the fades: PLAY: all of it; LATER: the words and buttons at once, the dim at the end of the flight
            _words = _end == null ? 1 : 1 - Clamp01(e / WORDS_OUT);
            _all = _end == "play" ? 1 - OutQuad(Clamp01(e / PLAY_OUT)) : _end == "later" ? 1 - Clamp01((e - (LaterMs - 300)) / 300) : 1;

            // the dim
            Put(_scrim, Affine.Translate(-10, -10) * Affine.ScaleBy((W + 20) / 64.0, (H + 20) / 32.0), OutQuad(Clamp01(t / FADE_MS)) * _all);

            // the rays, behind the row from the first burst on
            {
                double after = t - BurstAt(0);
                double op = after < 0 ? 0 : OutQuad(Clamp01(after / 400)) * 0.85 * _words;
                float rk = (float)((Math.Max(_ch * 2.4f, N > 1 ? _cw * 1.6f : 0) / RAYS) * (1 + (after < 0 ? 0 : 0.12 * OutBack(Clamp01(after / 600)))));
                Put(_rays, Affine.Translate(W / 2, CardY) * Affine.Rotate(t * 0.012) * Affine.ScaleBy(rk, rk) * Affine.Translate(-RAYS / 2, -RAYS / 2), op * _all);
            }

            for (int i = 0; i < N; i++) CardPieces(i, t, e);

            // the Because line (as the cards come; it goes as the title comes)
            if (_because != null)
            {
                double op = Clamp01((t - BECAUSE_AT) / 250) * (1 - Clamp01((t - TitleAt) / 200));
                Put(_because, Affine.Translate(W / 2 - _because.W / 2, _titleY + (_titleH - _because.H) / 2 + (float)((1 - OutCubic(Clamp01((t - BECAUSE_AT) / 300))) * 6)), op * _words);
            }
            // NEW GAME UNLOCKED!
            {
                double p = Clamp01((t - TitleAt) / 420);
                double s = t < TitleAt ? 0.3 : Lerp(0.3, 1, OutBack2(p));
                Put(_title, Affine.Translate(W / 2, _titleY + _titleH / 2) * Affine.ScaleBy(s, s) * Affine.Translate(-_titleW / 2, -_titleH / 2), Clamp01((t - TitleAt) / 140) * _words * _all);
            }
            // where to find them
            if (_where != null)
            {
                double p = Clamp01((t - WhereAt) / 300);
                Put(_where, Affine.Translate(W / 2 - _where.W / 2, _whereY + (float)((1 - OutCubic(p)) * 8)), p * _words * _all);
            }
            // the buttons
            if (_play != null) Button(_playLip, _playFace, PlayBox, ButtonsAt + 80, _pressed == "play" || _end == "play", t);
            Button(_laterLip, _laterFace, LaterBox, ButtonsAt, _pressed == "later", t);

            // the cards landing in their button: a gold ring springs out of it
            if (_end == "later" && Flies)
            {
                double u = e - LandAt;
                if (u >= 0 && u < LAND_MS) { double p = OutCubic(u / LAND_MS), s = (0.25 + 0.75 * p) * 70 / RING; Put(_land, Affine.Translate(Info.TargetX, Info.TargetY) * Affine.ScaleBy(s, s) * Affine.Translate(-RING / 2, -RING / 2), 0.95 * (1 - p)); }
                else Put(_land, Affine.Translate(Info.TargetX, Info.TargetY), 0);
            }
            // gone: OnDone on the next frame's clock, before it's drawn (the host takes the screen away)
            if (_end != null && !_closed && e >= (_end == "play" ? PLAY_OUT : LaterMs))
            {
                _closed = true;
                _t.SetTimeout(_fireDone ??= FireDone, 0);
            }
            return _list;
        }

        // (a method, not a lambda in Pieces: a lambda's captured locals would cost Pieces an object every frame)
        Action _fireDone;
        void FireDone() => OnDone?.Invoke(_end == "play");

        void Button(ScreenPiece lip, ScreenPiece face, (float x, float y, float w, float h, float rw, float rh) box, double at, bool held, double t)
        {
            double p = Clamp01((t - at) / 380);
            double s = t < at ? 0.4 : Lerp(0.4, 1, OutBack2(p));
            const float L = CardArt.ButtonLook.Lip;
            float rw = box.rw, bh = box.rh;
            var pop = Affine.Translate(box.x + rw / 2, box.y + bh / 2) * Affine.ScaleBy(s, s) * Affine.Translate(-rw / 2, -bh / 2);
            var press = held ? Affine.Translate(rw / 2, bh / 2) * Affine.ScaleBy(0.92, 0.92) * Affine.Translate(-rw / 2, -bh / 2) : Affine.Identity;
            double op = p * (_end == "play" ? _all : _words);
            Put(lip, pop * press * Affine.Translate(0, L), op);
            Put(face, pop * press, op);
        }

        void CardPieces(int i, double t, double e)
        {
            var c = _cards[i];
            double at = CARD_AT + i * CARD_STEP, burst = BurstAt(i), u = t - burst;
            // in: from a little low, popping to size
            double pin = Clamp01((t - at) / CARD_MS);
            double k = t < at ? 0.55 : Lerp(0.55, 1, OutBack(pin));
            float cx = CardX(i), cy = CardY + (float)((1 - OutCubic(pin)) * 34);
            double op = Clamp01((t - at) / 150);
            // open: a gentle bob
            if (u > 700) cy += (float)(Math.Sin((u - 700) / 420) * 1.6);
            // the lock's rattle (the whole card shivers a little with it)
            double charge = Clamp01((t - CHARGE_AT) / (BURST - CHARGE_AT)), a = u < 0 ? charge * charge : 0;
            if (a > 0) { cx += (float)(Math.Sin(t * 0.11 + i) * 1.4 * a); cy += (float)(Math.Cos(t * 0.09 + i) * 1.0 * a); }
            // the end: PLAY swells a little as it fades; LATER flies into the button (an arc), or shrinks where it is
            if (_end == "play") k *= 1 + 0.05 * OutQuad(Clamp01(e / PLAY_OUT));
            else if (_end == "later")
            {
                if (Flies)
                {
                    // a little dip first, then into the button on a curve (across first, up after), shrinking as it goes
                    double f = Clamp01((e - i * FLY_STEP) / FLY_MS);
                    double kEnd = Math.Max(0.06, 30.0 / _ch);
                    double dip = f < 0.18 ? Math.Sin(f / 0.18 * Math.PI) * 7 : 0, g = Clamp01((f - 0.12) / 0.88);
                    cx = (float)Lerp(cx, Info.TargetX, OutQuad(g));
                    cy = (float)(Lerp(cy, Info.TargetY, Easing.Quad(g)) + dip);
                    k *= f < 0.12 ? Lerp(1, 0.92, f / 0.12) : Lerp(0.92, kEnd, OutCubic(g));
                    op *= 1 - Clamp01((f - 0.85) / 0.15);
                }
                else { double f = OutQuad(Clamp01(e / 320)); k *= Lerp(1, 0.7, f); op *= 1 - f; }
            }
            op *= _all;
            var M = Affine.Translate(cx, cy) * Affine.ScaleBy(k, k) * Affine.Translate(-_cw / 2, -_ch / 2);
            float kk = (float)k, wx = cx + (P - _cw / 2) * kk, wy = cy + (P - _ch / 2) * kk;   // the window's top-left (screen dp)
            c.Clip[0] = wx; c.Clip[1] = wy; c.Clip[2] = _pw * kk; c.Clip[3] = _ph * kk; c.Clip[4] = R_WIN * kk;
            float wcx = wx + _pw * kk / 2, wcy = wy + _ph * kk / 2;   // the window's middle (screen dp)

            // the glow behind it: grows as the lock rattles, flares at the burst, then breathes
            {
                double g = u < 0 ? 0.2 + 0.8 * a : Math.Max(0.6, 1 - u / 900) + 0.08 * Math.Sin(u / 380);
                float gs = (float)((u < 0 ? 1.6 + 0.5 * a : 2.2 + 0.1 * Math.Sin(u / 420)) * _cw / GLOW * k);
                Put(c.Glow, Affine.Translate(cx, cy) * Affine.ScaleBy(gs, gs) * Affine.Translate(-GLOW / 2, -GLOW / 2), g * op * Clamp01((t - at) / 300) * (_end == "later" ? _words : 1));
            }
            Put(c.Frame, M, op);
            // the poster: locked, then lit up
            double lit = u < 0 ? 0 : OutQuad(Clamp01(u / OPEN_MS));
            var win = M * Affine.Translate(P, P);
            var po = c.Src.Poster;
            if (lit < 1)
            {
                // (a shorter locked window: stretched to the same window)
                var lw = po.LockedWinH > 0 ? win * Affine.ScaleBy(1, po.WinH / po.LockedWinH) : win;
                if (c.Locked != null) PutPic(c.Locked, lw * Affine.Translate(-po.WinX * c.Sp, -po.WinY * c.Sp), op, c.Clip);
                for (int j = 0; j < c.LockedOvers.Count; j++) PutPic(c.LockedOvers[j], lw * Affine.Translate(c.LockedOverSrc[j].X * c.Sp, c.LockedOverSrc[j].Y * c.Sp), op, c.Clip);
            }
            // (no locked picture: the open one, greyed by the tint only)
            double openOp = c.Locked != null ? lit : 1;
            PutPic(c.Open, win * Affine.Translate(-po.WinX * c.Sp, -po.WinY * c.Sp), openOp * op, c.Clip);
            for (int j = 0; j < c.Overs.Count; j++) PutPic(c.Overs[j], win * Affine.Translate(c.OverSrc[j].X * c.Sp, c.OverSrc[j].Y * c.Sp), (c.LockedOvers.Count > 0 ? lit : 1) * op, c.Clip);
            Put(c.Tint, win, (1 - lit) * op);
            // the flash
            {
                double f = u < -60 ? 0 : u < 0 ? (u + 60) / 60 * 0.85 : 0.85 * (1 - OutQuad(Clamp01(u / 420)));
                Put(c.Flash, win, f * op);
            }
            Put(c.Rim, M * Affine.Translate(P - 3, P - 3), op);
            // the padlock: on the poster's middle; it rattles, its shackle springs up, it tumbles away and is gone
            {
                float lx = P + _pw / 2, ly = P + _ph / 2 + 7;   // the body's middle (card dp)
                double rot = 0, dx = 0, dy = 0, ls = 1, lop = op, lift = 0;
                if (u < 0)
                {
                    rot = Math.Sin(t * 0.09 + i) * 13 * a + Math.Sin(t * 0.037) * 3 * a;
                    dx = Math.Sin(t * 0.13 + i) * 2.2 * a;
                    ls = 1 + 0.08 * a;
                }
                else
                {
                    lift = 9 * OutBack(Clamp01(u / 140));
                    double w = Math.Max(0, u - 120);
                    dx = c.Side * w * 0.06; dy = -0.2 * w + 0.0011 * w * w; rot = c.Side * w * 0.32; ls = 1 + 0.18 * OutQuad(Clamp01(u / 120)) - 0.25 * Clamp01(w / 700);
                    lop *= 1 - Clamp01((w - 250) / 450);
                }
                if (_end != null) lop *= _words;
                var L = M * Affine.Translate(lx + dx, ly + dy) * Affine.Rotate(rot) * Affine.ScaleBy(ls, ls);
                Put(c.Shackle, L * Affine.Translate(-SHACKLE_W / 2, -BODY_H / 2 - SHACKLE_H + 11 - lift), lop);
                Put(c.Body, L * Affine.Translate(-BODY_W / 2, -BODY_H / 2), lop);
            }
            // the shock ring
            if (u >= 0 && u < 600)
            {
                double p = OutCubic(u / 600), s = (0.5 + 2.6 * p) * k;
                Put(c.Ring, Affine.Translate(wcx, wcy) * Affine.ScaleBy(s, s) * Affine.Translate(-RING / 2, -RING / 2), 0.85 * (1 - p) * op);
            }
            // NEW! on its top-right corner
            if (u >= 160)
            {
                double p = Clamp01((u - 160) / 360);
                double s = Lerp(0.3, 1, OutBack2(p)) * (u > 900 ? 1 + 0.06 * (0.5 - 0.5 * Math.Cos((u - 900) / 1400.0 * 2 * Math.PI)) : 1);
                Put(c.Chip, M * Affine.Translate(_cw - 14, 10) * Affine.Rotate(8) * Affine.ScaleBy(s, s) * Affine.Translate(-_chipW / 2, -_chipH / 2), Clamp01((u - 160) / 120) * op);
            }
            // the burst, from the window's middle
            foreach (var q in c.Parts)
            {
                double w = u - q.Delay;
                if (w < 0 || w > q.Life || _end != null) { Put(q.P, Affine.Translate(wcx, wcy), 0); continue; }
                double ang = q.Ang * Math.PI / 180;
                double px = wcx + Math.Sin(ang) * q.Speed * w * 1.1, py = wcy - Math.Cos(ang) * q.Speed * w - 0.06 * w + 0.00042 * w * w;
                double qo = w < q.Life * 0.65 ? 1 : 1 - (w - q.Life * 0.65) / (q.Life * 0.35);
                double sc = 1.1 - 0.35 * (w / q.Life);
                Put(q.P, Affine.Translate(px, py) * Affine.Rotate(q.Spin * w) * Affine.ScaleBy(sc, sc) * Affine.Translate(-q.S / 2, -q.S / 2), qo);
            }
        }

        void Put(ScreenPiece p, Affine m, double opacity)
        {
            if (p == null || !_in.Contains(p)) return;
            p.Transform = m;
            p.Opacity = (float)Math.Max(0, Math.Min(1, opacity));
            _list.Add(p);
        }

        void PutPic(ScreenPiece p, Affine m, double opacity, float[] clip)
        {
            if (p == null || !_in.Contains(p)) return;
            p.Clip = clip;
            Put(p, m, opacity);
        }

        void Sounds(double t)
        {
            while (_sound < _sounds.Length && t >= _sounds[_sound].at)
            {
                // (a skip past several plays only the last of them)
                if (_sound + 1 >= _sounds.Length || t < _sounds[_sound + 1].at) Audio.Snd.Play(_sounds[_sound].name);
                _sound++;
            }
        }
    }
}
