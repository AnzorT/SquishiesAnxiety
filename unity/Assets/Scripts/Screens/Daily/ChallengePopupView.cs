// The "challenge complete" pop-up (the user's request, 2026-12-15): when playing finishes one of today's daily
// challenges, a banner drops in over the screen: a gold medal with a star pops out of its left end with rays turning
// behind it and confetti bursting, "Challenge Complete!" in gold lettering, the challenge, how many of today's are done
// (a pip each) and its reward (100 coins). It stays ~3 s and goes back up. On the last one ("All Challenges Done!")
// it says to go to Daily Challenges to claim the coins, with a pulsing CLAIM pill when the screen can take the player
// there (OnClaim): a tap on the banner does; it stays longer, and bursts twice. Several at once queue up.
// Pure C# (no UnityEngine, as the other views here): App/DailyPopup shows it over whatever screen is up, with its own
// camera over every screen's, as achievements are shown; there it takes no touches (no OnClaim: the day's last says
// where to go, and the menu opens the sheet the next time it's up). Speed (OPTIMIZATION.md): every part is kept markup that only moves, turns,
// scales or fades; nothing is drawn again while it plays.
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Screens.Kit;

namespace SquishSquad.Screens
{
    /// <summary>The all-done pop-up sent the player to claim (its CLAIM, or all six just finished): the menu opens the
    /// Daily Challenges sheet the next time it's up, once (MenuScreen.OpenDailyIfAsked).</summary>
    public static class DailyNotice
    {
        public static bool ClaimAsked;
    }

    public sealed class ChallengePopupView
    {
        public readonly float W, H;
        /// <summary>The all-done banner tapped: take the player to Daily Challenges (null: the banner only says so).</summary>
        public Action OnClaim;
        public bool Showing => _cur != null;

        readonly Ticker _t;
        readonly Kept _kept = new Kept();
        sealed class Note { public string Title; public double Coins; public int Done, Total; public bool AllDone => Done >= Total; public string Key; }
        readonly Queue<Note> _queue = new Queue<Note>();
        Note _cur;
        double _t0, _leaveAt = double.NaN;

        public ChallengePopupView(float w, float h, Ticker ticker) { W = w; H = h; _t = ticker; }

        /// <summary>A challenge just finished: its title, its reward, how many of today's are finished now, of how many.</summary>
        public void Show(string title, double coins, int done, int total)
        {
            var n = new Note { Title = title, Coins = coins, Done = Math.Min(done, total), Total = total };
            n.Key = (n.AllDone ? "all|" : "one|") + title + "|" + n.Done + "/" + total + "|" + coins + "|" + (OnClaim != null);
            if (_cur == null) Begin(n); else _queue.Enqueue(n);
        }

        void Begin(Note n)
        {
            _cur = n; _t0 = _t.Now; _leaveAt = double.NaN;
            Audio.Snd.Play(n.AllDone ? "sd_levelUp" : "sd_perfect");
            Audio.Snd.Play("sd_confetti", 260);
            Audio.Snd.Haptic("success");
        }

        double Stay => _cur != null && _cur.AllDone ? 6500 : 3300;
        const double IN = 420, OUT = 320;

        // ---- the banner's box --------------------------------------------------------------------------------------------
        float BW => Math.Min(W - 120, 440);
        float BH => 86;
        float BX => (W - BW) / 2 + 22;   // (22: room for the medal sticking out of its left end)
        const float BY = 10;
        const float MEDAL = 64;

        /// <summary>Whether (x, y) is on the banner (the screen under it shouldn't take the tap).</summary>
        public bool Hit(float x, float y)
        {
            if (_cur == null) return false;
            float top = BY + Drop();
            return x >= BX - MEDAL / 2 - 8 && x < BX + BW + 8 && y >= top - 8 && y < top + BH + 10;
        }

        /// <summary>A tap on the banner: the all-done one takes the player to claim; any other goes back up at once.</summary>
        public void Tap()
        {
            if (_cur == null) return;
            if (_cur.AllDone && OnClaim != null) { Audio.Snd.Play("tap"); OnClaim(); }
            Leave();
        }

        void Leave() { if (double.IsNaN(_leaveAt)) _leaveAt = Math.Max(_t.Now, _t0 + IN); }

        // how far above its place the banner is now (dp): dropping in, then (leaving) back up
        float Drop()
        {
            double a = _t.Now - _t0;
            float off = BH + BY + 24;
            if (a < IN) return (float)(-off * (1 - BackOut(a / IN, 1.4)));
            double leave = double.IsNaN(_leaveAt) ? _t0 + Stay : _leaveAt;
            double b = (_t.Now - leave) / OUT;
            if (b <= 0) return 0;
            return (float)(-off * Math.Min(1, b * b));
        }

        static double BackOut(double t, double s = 1.70158) { t = Math.Min(1, Math.Max(0, t)) - 1; return t * t * ((s + 1) * t + s) + 1; }

        // ---- the pieces --------------------------------------------------------------------------------------------------
        public List<ScreenPiece> Pieces()
        {
            var list = new List<ScreenPiece>();
            if (_cur == null) return list;
            double now = _t.Now, a = now - _t0;
            double leave = double.IsNaN(_leaveAt) ? _t0 + Stay : _leaveAt;
            if (now >= leave + OUT)
            {
                _cur = null;
                if (_queue.Count > 0) Begin(_queue.Dequeue());
                return list;
            }
            var n = _cur;
            float dy = Drop();
            float top = BY + dy;
            float mx = BX - MEDAL / 2 + 6, my = top + (BH - MEDAL) / 2 - 2;
            // the rays turning behind the medal
            float rayOp = (float)(Math.Min(1, Math.Max(0, (a - 160) / 300)) * 0.9);
            if (rayOp > 0) list.Add(_kept.Piece("pp-rays", "1", Rays, mx + MEDAL / 2 - 70, my + MEDAL / 2 - 70, rayOp, About(140, 140, Affine.Rotate(a * 0.05)), 0));
            // the banner (it drops in with a little squash as it lands)
            double land = a - IN * 0.55;
            double squash = land > 0 && land < 260 ? Math.Sin(land / 260 * Math.PI) * 0.05 * (1 - land / 260) : 0;
            list.Add(_kept.Piece("pp-banner", n.Key, () => Banner(n), BX, top, 1, Affine.Translate(BW / 2, BH) * Affine.ScaleBy(1 + squash, 1 - squash) * Affine.Translate(-BW / 2, -BH), 8));
            // the reward, or the CLAIM pill, popping in and breathing
            var (chip, cw, ch) = _kept.Get("pp-chip", n.Key, () => Chip(n));
            double cp = (a - 380) / 300;
            if (cp > 0)
            {
                double k = cp < 1 ? BackOut(cp, 2.4) : 1 + (n.AllDone && OnClaim != null ? 0.06 : 0.03) * Math.Sin((a - 680) / 260);
                list.Add(Piece("pp-chip", chip, cw, ch, BX + BW - 14 - cw, top + (BH - ch) / 2, (float)Math.Min(1, cp * 2), About(cw, ch, Affine.ScaleBy(k, k)), 8));
            }
            // the medal popping out, a wobble after
            double mp = (a - 180) / 360;
            if (mp > 0)
            {
                double k = mp < 1 ? BackOut(mp, 2.6) : 1;
                double rot = mp < 1 ? 0 : 6 * Math.Sin((a - 540) / 180) * Math.Exp(-(a - 540) / 700);
                list.Add(_kept.Piece("pp-medal", n.AllDone ? "all" : "one", () => Medal(n.AllDone), mx, my, 1, About(MEDAL, MEDAL, Affine.Rotate(rot) * Affine.ScaleBy(k, k)), 6));
            }
            // the confetti: out of the medal (and, all done, out of the CLAIM pill too)
            Confetti(list, a - 260, mx + MEDAL / 2, my + MEDAL / 2, 0);
            if (n.AllDone) Confetti(list, a - 900, BX + BW - 14 - cw / 2, top + BH / 2, 1);
            return list;
        }

        // ---- confetti --------------------------------------------------------------------------------------------------
        const int BITS = 18;
        static readonly string[] BitColors = { "#ffd23a", "#ff7aac", "#4cc6f6", "#80d850", "#a982ff", "#ff9a4a" };
        static readonly string[][] BitIds = { MakeIds("pp-c0-"), MakeIds("pp-c1-") };
        static string[] MakeIds(string pre) { var a = new string[BITS]; for (int i = 0; i < BITS; i++) a[i] = pre + i; return a; }

        void Confetti(List<ScreenPiece> list, double a, float cx, float cy, int burst)
        {
            const double LIFE = 1400;
            // (before the burst: its bits drawn ahead, unseen, one or two a frame; OPTIMIZATION.md: not 18 new pictures
            // in one frame)
            if (a < 0 && a > -260)
            {
                int n = Math.Min(BITS, (int)((a + 260) / 12) + 1);
                for (int i = 0; i < n; i++)
                {
                    int c = (i + burst * 3) % BitColors.Length;
                    bool star = i % 3 == 0;
                    list.Add(_kept.Piece(BitIds[burst][i], (star ? "s" : "r") + c, () => Bit(BitColors[c], star), -100, -100, 0));
                }
                return;
            }
            if (a < 0 || a > LIFE) return;
            for (int i = 0; i < BITS; i++)
            {
                // each bit its own angle and speed (fixed by its number), thrown out and falling
                double ang = i * (Math.PI * 2 / BITS) + Math.Sin(i * 7.31 + burst) * 0.3;
                double sp = 0.16 + 0.1 * ((i * 37 + burst * 11) % 7) / 6.0;
                double t = a;
                double x = cx + Math.Cos(ang) * sp * t * (1 - t / (LIFE * 2.2));
                double y = cy + Math.Sin(ang) * sp * t * 0.75 + 0.00016 * t * t;
                float op = (float)(t < LIFE - 450 ? 1 : (LIFE - t) / 450);
                int c = (i + burst * 3) % BitColors.Length;
                bool star = i % 3 == 0;
                string key = (star ? "s" : "r") + c;
                double spin = t * (0.3 + (i % 4) * 0.12) * (i % 2 == 0 ? 1 : -1);
                list.Add(_kept.Piece(BitIds[burst][i], key, () => Bit(BitColors[c], star), (float)x - 5, (float)y - 5, op, About(10, 10, Affine.Rotate(spin)), 2));
            }
        }

        static UiSvg Bit(string color, bool star)
        {
            var s = new UiSvg(10, 10);
            if (star) s.Raw($"<path d=\"M5 0 L6.3 3.4 L10 3.7 L7.1 6 L8.1 9.6 L5 7.6 L1.9 9.6 L2.9 6 L0 3.7 L3.7 3.4 Z\" fill=\"{color}\" stroke=\"rgba(90,40,0,0.35)\" stroke-width=\"0.6\"/>");
            else s.Box(1, 3, 8, 4.5f, new BoxStyle { Radius = 1.2f, Background = color });
            return s;
        }

        // ---- the drawings --------------------------------------------------------------------------------------------
        static readonly TextStyle Sub = T(Heavy, 13, "#5b3418", 0, 16);
        static readonly TextStyle Hint = T(Heavy, 12, "#8a4a10", 0, 15);
        static readonly TextStyle Count = T(Black, 10, "#a0703e", 0.4f);
        static readonly TextStyle ChipText = T(Kit.Display, 17, "#b35a00");
        static readonly TextStyle ClaimText = T(Kit.Display, 15, "#ffffff", 1, 0, Outline3("#9c4d06"));

        /// <summary>The banner: the ink outline and lip, a gold rim, the cream face with its shine and a ribbon tail at
        /// each end; the lettering, the challenge and the pips (or, all done, the line saying where to claim).</summary>
        UiSvg Banner(Note n)
        {
            float w = BW, h = BH;
            var s = new UiSvg(w, h);
            // the ribbon's tails behind the card
            foreach (var right in new[] { false, true })
            {
                string tail = right
                    ? $"M{F(w - 10)} {F(h * 0.28f)} L{F(w + 22)} {F(h * 0.28f)} L{F(w + 12)} {F(h * 0.55f)} L{F(w + 22)} {F(h * 0.82f)} L{F(w - 10)} {F(h * 0.82f)} Z"
                    : $"M10 {F(h * 0.28f)} L-22 {F(h * 0.28f)} L-12 {F(h * 0.55f)} L-22 {F(h * 0.82f)} L10 {F(h * 0.82f)} Z";
                s.Raw($"<path d=\"{tail}\" fill=\"#c4580e\" stroke=\"{INK}\" stroke-width=\"2.2\" stroke-linejoin=\"round\"/>");
            }
            s.Box(0, 4, w, h - 4, new BoxStyle { Radius = 22, Background = INK });
            s.Box(0, 0, w, h - 4, new BoxStyle { Radius = 22, Background = INK });
            s.Box(2.2f, 2.2f, w - 4.4f, h - 8.4f, new BoxStyle { Radius = 20, Gradient = new[] { "#fffbe8", "#ffd96a", "#e9a530" }, GradientStops = new[] { 0f, 0.5f, 1 } });
            s.Box(6, 6, w - 12, h - 16, new BoxStyle { Radius = 16, Gradient = n.AllDone ? new[] { "#fffdf2", "#fff0c4" } : new[] { "#fffdf6", "#fff4dc" } });
            s.Box(18, 8, w - 36, 4, new BoxStyle { Radius = 2, Background = "rgba(255,255,255,0.95)" });
            // the words, from just right of the medal to the chip
            float x0 = MEDAL / 2 + 12;
            string head = n.AllDone ? "All Challenges Done!" : "Challenge Complete!";
            var (lw, lh) = LetteringSize(head, 20);
            // (the words' block centred on the face: the lettering, then a line, then the pips)
            float ly = n.AllDone ? 14 : 9;
            Lettering(s, head, "gold", 20, x0 - 4, ly);
            float y1 = ly + lh - 4;
            if (n.AllDone)
            {
                new TextFlow("Go to Daily Challenges to claim your coins!", Hint).Draw(s, x0, y1, w - x0 - 120);
            }
            else
            {
                s.Text(Ellipsize(n.Title, Sub, w - x0 - 120), x0, y1, Sub);
                // a pip for each of today's challenges, gold for the finished ones
                float py = y1 + 20;
                for (int i = 0; i < n.Total; i++)
                {
                    float px = x0 + i * 15;
                    if (i < n.Done) s.Box(px, py, 11, 11, new BoxStyle { Radius = 5.5f, Gradient = new[] { "#fff3b0", "#ffc63a", "#ef9512" }, BorderWidth = 1.2f, BorderColor = "#b8680c" });
                    else s.Box(px, py, 11, 11, new BoxStyle { Radius = 5.5f, Background = "#f3e3cb", BorderWidth = 1.2f, BorderColor = "#e2c49c" });
                }
                s.Text($"{n.Done} OF {n.Total} DONE", x0 + n.Total * 15 + 4, py - 1, Count);
            }
            return s;
        }

        /// <summary>The reward chip (a coin and the amount), or, all done with somewhere to go, the CLAIM pill.</summary>
        UiSvg Chip(Note n)
        {
            if (n.AllDone && OnClaim != null)
            {
                float w = W("CLAIM!", ClaimText) + 34, h = 36;
                var s = new UiSvg(w, h);
                CandyBtnBody(s, 0, 0, w, h, "gold", 3);
                s.Text("CLAIM!", 0, (h - 3 - LH(ClaimText)) / 2, ClaimText, w, 0.5f);
                return s;
            }
            string txt = "+" + Prof.JsStr(n.AllDone ? Progression.CHEST_COINS : n.Coins);   // (all done: the chest's)
            float cw = W(txt, ChipText) + 40, chh = 32;
            var c = new UiSvg(cw, chh);
            c.Box(0, 2.5f, cw, chh - 2.5f, new BoxStyle { Radius = 999, Background = "#c47a12" });
            c.Box(0, 0, cw, chh - 2.5f, new BoxStyle { Radius = 999, Gradient = new[] { "#fffbe0", "#ffe08a" }, BorderWidth = 2, BorderColor = "#e9a530" });
            c.Image(DailySheetView.CoinPic, 4, (chh - 2.5f - 24) / 2, 24, 24);
            c.Text(txt, 31, (chh - 2.5f - LH(ChipText)) / 2, ChipText);
            return c;
        }

        /// <summary>The medal: gold, a white star (all done: a trophy cup), ink ring and lip.</summary>
        static UiSvg Medal(bool all)
        {
            var s = new UiSvg(MEDAL, MEDAL);
            float r = MEDAL / 2;
            s.Box(0, 3.5f, MEDAL, MEDAL - 1, new BoxStyle { Radius = r, Background = INK });
            s.Box(0, 0, MEDAL, MEDAL, new BoxStyle { Radius = r, Background = INK });
            s.Box(2.4f, 2.4f, MEDAL - 4.8f, MEDAL - 4.8f, new BoxStyle { Radius = r - 2.4f, Background = "#ffffff" });
            s.Box(5, 5, MEDAL - 10, MEDAL - 10, new BoxStyle { Radius = r - 5, Gradient = all ? new[] { "#d8fff0", "#4ee0b0", "#14a67c" } : new[] { "#fff6b8", "#ffd23a", "#f08c10" }, GradientStops = new[] { 0f, 0.5f, 1 } });
            s.Box(14, 8, MEDAL - 28, 10, new BoxStyle { Radius = 999, Background = "rgba(255,255,255,0.55)" });
            string d = all
                ? "M8 4h8v5a4 4 0 0 1-8 0Z M8 6H5a3 3 0 0 0 3 4 M16 6h3a3 3 0 0 1-3 4 M12 13v4 M8.5 20h7 M10 17h4v3h-4Z"
                : "M12 3.2l2.6 5.5 6 .8-4.4 4.1 1.1 5.9L12 16.6l-5.3 2.9 1.1-5.9-4.4-4.1 6-.8Z";
            var ink = all ? "#0d6a4c" : "#a04a00";
            s.Drawing($"<path d=\"{d}\" fill=\"{(all ? "none" : "#ffffff")}\" stroke=\"{ink}\" stroke-width=\"{(all ? 2.6 : 1.6)}\" stroke-linejoin=\"round\" stroke-linecap=\"round\" transform=\"translate(0 1.2)\"/>"
                + $"<path d=\"{d}\" fill=\"{(all ? "none" : "#ffffff")}\" stroke=\"{(all ? "#ffffff" : ink)}\" stroke-width=\"{(all ? 2.6 : 1.2)}\" stroke-linejoin=\"round\" stroke-linecap=\"round\"/>", 14, 14, MEDAL - 28, MEDAL - 28, "0 0 24 24");
            return s;
        }

        /// <summary>The rays behind the medal: soft gold spokes fading out (140 x 140).</summary>
        static UiSvg Rays()
        {
            var s = new UiSvg(140, 140);
            var g = s.NewId("rg");
            s.Def($"<radialGradient id=\"{g}\" cx=\"70\" cy=\"70\" r=\"70\" gradientUnits=\"userSpaceOnUse\"><stop offset=\"0.25\" stop-color=\"#fff3b0\" stop-opacity=\"0.95\"/><stop offset=\"1\" stop-color=\"#ffd23a\" stop-opacity=\"0\"/></radialGradient>");
            var d = new System.Text.StringBuilder();
            for (int i = 0; i < 10; i++)
            {
                double a0 = i * Math.PI / 5 - 0.16, a1 = i * Math.PI / 5 + 0.16;
                d.Append($"M70 70 L{F(70 + Math.Cos(a0) * 70)} {F(70 + Math.Sin(a0) * 70)} L{F(70 + Math.Cos(a1) * 70)} {F(70 + Math.Sin(a1) * 70)} Z ");
            }
            s.Raw($"<path d=\"{d}\" fill=\"url(#{g})\"/>");
            return s;
        }
    }
}
