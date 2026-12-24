// The Deals tab's gem jar (2026-12-24, the user: no real money for it any more, 3 videos every 5 hours, 100 gems each,
// 1500 gems and it's unlocked for free, "a nice animation that displays the gems being added to the jar and the jar
// getting filled"). The rules and the counts are the server's (functions/squad.js jarVideo, jarClaim); Backend/GemJar
// reads them.
//   the card   the jar with its gems, the meter, the window's videos (a play disc each, faded once watched) and the
//              button: WATCH, LOADING AD…, the time to the next videos, or UNLOCK FREE once it's full (the gem vault: the
//              jar smashed there, its gems burst out, Screens/Chests). Remove Ads players watch the videos too: a video
//              is what pays for the gems.
//   the pour   once a video's gems are the server's: over a dim, the jar twice its size, its lid lifted off, ten gems
//              dropping in, the heap, the meter and the count going up as they land, the lid back on; a tap closes it
// OPTIMIZATION.md: what only moves is drawn once and moved (the rays, the lid, the ten gems, the words); the jar is drawn
// again when another gem shows on its heap (4 a video), the meter once a landed gem, both only their own box; the dim is
// a solid (ScreenPiece.Solid). The pour's markup is kept in fields: a frame of it makes no strings.
using System;
using System.Collections.Generic;
using System.Linq;
using Facebook.Yoga;
using SquishSquad.Anim;
using SquishSquad.Backend;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Screens.Kit;
using static SquishSquad.Screens.ShopArt;

namespace SquishSquad.Screens
{
    public sealed partial class ShopView
    {
        // ---- the card ----------------------------------------------------------------------------------------------------------
        // It fills from what it showed last time (JarSeen, kept on the device) up to the gems in it now, after a beat, easing
        // out (2026-12-19). Its pictures (OPTIMIZATION.md, "a bar filling": what changes apart from what doesn't): the card,
        // the jar's glass with its gems, the meter, the videos' discs.

        /// <summary>The gems the jar showed last time (the screen keeps it on the device); null: no filling, the gems at once.</summary>
        public Func<double> JarSeen;
        /// <summary>The gems the jar has shown, once it's done filling.</summary>
        public Action<double> JarSaw;
        double _jarFrom, _jarTo = -1, _jarAt;
        bool _jarSaid;
        // the pieces' keys, made when what they show changes (Pieces() runs every frame: no strings made there)
        double _jarKeyGems = -1, _jarKeyLeft = -1, _jarWaitS = -1;
        string _jarMeterKey, _jarVideosKey, _jarCardKey = "", _jarKeyName, _jarWaitText;
        static readonly string[] JarNKeys = Enumerable.Range(0, 61).Select(i => i.ToString()).ToArray();
        const double JarWaitMs = 450;
        // a move on its way, or its answer in before the profile's: what the card shows until the profile has moved on from
        // `_jarHeldAt` (-1: nothing held)
        double _jarHold = -1, _jarHeldAt;
        bool _jarSending;
        // a video was watched and its gems didn't get to the server (no connection): the button sends them, no new video
        bool _jarOwed;

        /// <summary>The gems to show now: from the last ones seen up to `gems`.</summary>
        double JarShown(double gems)
        {
            double now = _t.Now;
            if (gems != _jarTo)
            {
                double from = _jarTo < 0 ? (JarSeen?.Invoke() ?? gems) : JarAt(now);
                if (double.IsNaN(from) || from < 0 || from > gems) from = gems;   // (unlocked: empty at once)
                _jarFrom = from; _jarTo = gems; _jarAt = now + JarWaitMs; _jarSaid = false;
            }
            double v = JarAt(now);
            if (v >= _jarTo && !_jarSaid) { _jarSaid = true; JarSaw?.Invoke(_jarTo); }
            return v;
        }

        // 0.7 s for a few gems, up to 1.6 s for a lot
        double JarAt(double now)
        {
            if (_jarFrom >= _jarTo) return _jarTo;
            double ms = 700 + 900 * Math.Min(1, (_jarTo - _jarFrom) / 750);
            double k = Math.Max(0, Math.Min(1, (now - _jarAt) / ms));
            k = 1 - (1 - k) * (1 - k) * (1 - k);
            return Math.Floor(_jarFrom + (_jarTo - _jarFrom) * k + 1e-9);
        }

        /// <summary>The jar shows `gems` at once, no filling (the pour has shown it).</summary>
        void JarNow(double gems) { _jarFrom = _jarTo = gems; _jarSaid = true; JarSaw?.Invoke(gems); }

        void Jar(List<ScreenPiece> list, IDictionary<string, object> o, float x, float y)
        {
            var j = GemJar.Of(_profile, o, NowMs);
            if (_jarHold >= 0 && !_jarSending && _pour == null && j.Gems != _jarHeldAt) _jarHold = -1;
            double gems = JarShown(_jarHold >= 0 ? _jarHold : j.Gems);
            const double max = GemJar.Max;
            bool full = gems >= max;
            var titleT = T(Kit.Display, 20, "#ffffff", 0, 0, Outline3("#45189a", 2));
            var noteT = T(Heavy, 11.5f, "#45107a", 0, 15);
            var fullT = T(Black, 10, "#ffffff");
            string name = Prof.Str(Prof.Get(o, "name")) ?? "Gem jar";
            if (gems != _jarKeyGems) { _jarKeyGems = gems; _jarMeterKey = Prof.Fmt(gems) + " / " + Prof.Fmt(max); }
            if (j.Left * 100 + j.Videos != _jarKeyLeft) { _jarKeyLeft = j.Left * 100 + j.Videos; _jarVideosKey = j.Left + "/" + j.Videos; }
            string cardKey = full ? "full" : "filling";
            if (!ReferenceEquals(name, _jarKeyName) || !_jarCardKey.EndsWith(cardKey, StringComparison.Ordinal)) { _jarKeyName = name; _jarCardKey = name + "|" + j.Add + "|" + cardKey; }
            string note = full ? JarFullNote : _kept.Markup("jar-note", _jarCardKey, () => $"Each video adds {Prof.Fmt(j.Add)} gems. Fill the jar and they're all yours, free!");
            var f = Flex("jar", _jarCardKey, () =>
            {
                var root = new FlexNode("card").Padding(10).Gap(6).Justify(YGJustify.SpaceBetween).Row().AlignItems(YGAlign.Center);
                root.Add(FlexX.Box("jar", 84 + 5, 104 + 2.5f + 7));
                var col = root.Add(new FlexNode("text").Flex(1).MinW(0).Gap(7));
                var head = col.Add(new FlexNode("head").Row().AlignItems(YGAlign.Center).Gap(6));
                head.Add(FlexX.Txt("title", name, titleT));
                if (full) head.Add(new FlexNode("full").PadH(7).PadV(1).Border(2)).Add(FlexX.Txt("fullText", "FULL!", fullT));
                col.Add(FlexX.Para("note", new TextFlow(note, noteT)));
                col.Add(new FlexNode("meter").Height(20));
                if (!full) col.Add(new FlexNode("videos").Height(22));
                col.Add(new FlexNode("btn").Height(38));
                float iw = COL_W - 11, ih = COL_H - 16.5f;
                root.Width(iw).Height(ih);
                root.Layout(iw, ih);
                return Frames(root);
            });
            var pad = CardPad(0, 0, COL_W, COL_H);
            float ox = pad.X, oy = pad.Y;
            var jf = f["jar"];
            float jx = ox + jf.X, jy = oy + jf.Y;
            list.Add(_kept.Piece("jar", _jarCardKey, () =>
            {
                var s = new UiSvg(COL_W, COL_H);
                Card(s, 0, 0, COL_W, COL_H, "#14917e", new[] { "#effffb", "#bff2e8", "#6fd6c4" }, new[] { 0f, 0.6f, 1 }, 0, 0, 1, 1);
                s.Text(name, ox + f["title"].X, oy + f["title"].Y, titleT);
                if (full)
                {
                    var ff = f["full"];
                    s.Box(ox + ff.X, oy + ff.Y, ff.W, ff.H, new BoxStyle { Radius = 999, Background = "#e01e4a", BorderWidth = 2, BorderColor = "#ffffff" });
                    s.Text("FULL!", ox + f["fullText"].X, oy + f["fullText"].Y, fullT);
                }
                new TextFlow(note, noteT).Draw(s, ox + f["note"].X, oy + f["note"].Y, f["note"].W);
                return s;
            }, x, y, 1, null, 8));
            // the jar: its own box (the stroke and the shadow spill a few px), redrawn when another gem shows
            int jn = JarGemsShown(gems);
            list.Add(_kept.Piece("jar-art", JarNKeys[jn], () =>
            {
                var s = new UiSvg(JarBoxW, JarBoxH);
                JarArt(s, JarPad, JarPad, jn);
                JarLid(s, JarPad, JarPad);
                return s;
            }, x + jx - JarPad, y + jy - JarPad));
            // the meter, cut to its own box: redrawn when its number changes
            var mf = f["meter"];
            float mw = mf.W;
            list.Add(_kept.Piece("jar-meter", _jarMeterKey, () => JarMeter(mw, 20, gems / max, _jarMeterKey, 11.5f), x + ox + mf.X, y + oy + mf.Y));
            Twinkle(list, "jar-tw", x + jx + 89 + 4, y + jy + 12, 12, "#ffffff", 1.6, 0, -TwinkleW(12, "#ffffff"), 0);

            var bf = f["btn"];
            var at = new Frame(x + ox + bf.X, y + oy + bf.Y, bf.W, bf.H);
            if (full) { JarBtn(list, "jar-open", "UNLOCK FREE", at, GREEN_RIM); return; }
            // the window's videos
            var vf = f["videos"];
            list.Add(_kept.Piece("jar-videos", _jarVideosKey, () => JarVideos(vf.W, j.Left, j.Videos), x + ox + vf.X, y + oy + vf.Y, 1, null, 2));
            if (j.Left == 0 && !_jarOwed && _jarHold < 0)
            {
                double sec = Math.Floor(Math.Max(0, j.ResetAt - NowMs) / 1000);
                if (sec != _jarWaitS) { _jarWaitS = sec; _jarWaitText = "More in " + ShopData.Hms(sec * 1000); }
                WaitPlaque(list, "jar-wait", _jarWaitText, 13, at.X + at.W / 2, at.Y + 2);
                return;
            }
            JarBtn(list, "jar-add", _jarSending ? "ADDING…" : _jarOwed ? "ADD GEMS" : AdReady != null && !AdReady() ? "LOADING AD…" : "WATCH VIDEO", at, PINK_RIM);
        }

        const string JarFullNote = "It's full! Unlock it and keep every gem, free.";

        void JarBtn(List<ScreenPiece> list, string id, string label, Frame at, string rim) =>
            DealBtn(list, id, at, 13, false, (b, w, h) =>
            {
                var lt = BtnLabel(rim, 16);
                TxtC(b, label, w / 2, (h - LH(lt)) / 2, lt);
            }, label);

        /// <summary>A play disc for each video of the window (the watched ones faded) and how many are left.</summary>
        static UiSvg JarVideos(float w, int left, int videos)
        {
            var s = new UiSvg(w, 22);
            float x = 1;
            for (int i = 0; i < videos; i++, x += 26)
            {
                bool gone = i >= left;
                s.Box(x, 1, 20, 20, new BoxStyle { Radius = 10, Background = gone ? "rgba(69,24,154,0.22)" : "#6a22d6", BorderWidth = 2, BorderColor = gone ? "rgba(255,255,255,0.6)" : "#ffffff" });
                s.Raw($"<path d=\"M{F(x + 7.6f)} 6.6 L{F(x + 14.6f)} 11 L{F(x + 7.6f)} 15.4 Z\" fill=\"{(gone ? "rgba(255,255,255,0.6)" : "#ffffff")}\"/>");
            }
            var t = T(Black, 11, "#45107a");
            s.Text(left == 0 ? "All watched" : left == 1 ? "1 video left" : left + " videos left", x + 2, (22 - LH(t)) / 2, t);
            return s;
        }

        static UiSvg JarMeter(float w, float h, double k, string text, float size)
        {
            var s = new UiSvg(w, h);
            float r = h / 2;
            s.Box(0, 0, w, h, new BoxStyle { Radius = r, Background = "rgba(69,24,154,0.35)" });
            var mc = s.NewId("mt");
            s.Def($"<clipPath id=\"{mc}\"><path d=\"{UiSvg.RRect(2, 2, w - 4, h - 4, new[] { r - 2, r - 2, r - 2, r - 2 })}\"/></clipPath>");
            s.Open($"clip-path=\"url(#{mc})\"");
            s.Box(2, 2, (w - 4) * (float)Math.Max(0.04, Math.Min(1, k)), h - 4, new BoxStyle { Radius = r, Gradient = new[] { "#b9e6ff", "#8a5cff" }, GradientAngle = 90 });
            s.Close();
            s.Box(0, 0, w, h, new BoxStyle { Radius = r, BorderWidth = 2, BorderColor = "#ffffff" });
            var mt = T(Kit.Display, size, "#ffffff", 0, 0, new[] { new Shadow("#45189a", 0, 1.2f, 1) });
            TxtC(s, text, w / 2, (h - LH(mt)) / 2, mt);
            return s;
        }

        // ---- the jar's picture ---------------------------------------------------------------------------------------------------
        // its 89 x 114.5 drawing (the lid at 0, the shadow's foot at 114.5) and the stroke's spill
        const float JarW = 89, JarH = 115, JarPad = 4, JarBoxW = JarW + 2 * JarPad, JarBoxH = JarH + 2 * JarPad;

        // The jar's gems, bottom row first: 10 rows of 6 (x, y: the gem's centre in the jar's 89 x 113.5 box), staggered,
        // each a little turned: one for every 25 gems in it, 4 a video (2026-12-24; 24 bigger ones before, so a video
        // hardly showed; 2026-12-05, the user: "there should be more gems inside it").
        static readonly (float x, float y, float size, float rot)[] JAR_GEMS = MakeJarGems();
        static (float, float, float, float)[] MakeJarGems()
        {
            var l = new List<(float, float, float, float)>();
            uint seed = 7;
            float Rnd() { seed = seed * 1664525 + 1013904223; return (seed >> 8) / 16777216f; }
            for (int row = 0; row < 10; row++)
            {
                // (the shoulders: the top rows are a little narrower)
                float y = 100 - row * 7.6f, x0 = row % 2 == 0 ? 11 : 16.5f, step = 12.4f;
                if (row >= 8) { x0 += 3; step = 11.2f; }
                var cells = new List<(float, float, float, float)>();
                for (int c = 0; c < 6; c++)
                    cells.Add((x0 + c * step + (Rnd() - 0.5f) * 3, y + (Rnd() - 0.5f) * 2.5f, 18 + Rnd() * 4, (Rnd() - 0.5f) * 50));
                // a row fills in no particular order
                l.AddRange(cells.OrderBy(_ => Rnd()));
            }
            return l.ToArray();
        }

        /// <summary>The gems its picture shows for `gems` in it: at least one once there's any, all of them only when full.</summary>
        static int JarGemsShown(double gems) =>
            gems <= 0 ? 0 : Math.Max(1, Math.Min(JAR_GEMS.Length, (int)Math.Floor(JAR_GEMS.Length * gems / GemJar.Max + 1e-6)));

        /// <summary>The gem jar without its lid (89 x 113.5 at jx, jy): the glass lip, the jar's shoulders and round body in
        /// a dark ring and a white rim, its first `n` gems, the glass's shine. Clip paths only, no layers.</summary>
        static void JarArt(UiSvg s, float jx, float jy, int n)
        {
            string P(float x, float y) => $"{F(jx + x)} {F(jy + y)}";
            // the body: the neck (19..70) out to the shoulders and down to the round bottom
            string body = $"M{P(19, 19)} C{P(19, 31)} {P(2, 27)} {P(2, 46)} L{P(2, 96)} Q{P(2, 111)} {P(17, 111)} L{P(72, 111)} Q{P(87, 111)} {P(87, 96)} L{P(87, 46)} C{P(87, 27)} {P(70, 31)} {P(70, 19)} Z";
            s.Raw($"<ellipse cx=\"{F(jx + 44.5f)}\" cy=\"{F(jy + 111)}\" rx=\"40\" ry=\"3.5\" fill=\"rgba(10,80,70,0.22)\"/>");
            s.Raw($"<path d=\"{body}\" fill=\"#45189a\" stroke=\"#45189a\" stroke-width=\"6\" stroke-linejoin=\"round\"/>");
            var gl = s.NewId("jg");
            s.Def($"<linearGradient id=\"{gl}\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#d9ecff\"/><stop offset=\"0.45\" stop-color=\"#f4fbff\"/><stop offset=\"1\" stop-color=\"#c7dcff\"/></linearGradient>");
            s.Raw($"<path d=\"{body}\" fill=\"url(#{gl})\"/>");
            var jc = s.NewId("jc");
            s.Def($"<clipPath id=\"{jc}\"><path d=\"{body}\"/></clipPath>");
            s.Open($"clip-path=\"url(#{jc})\"");
            if (n > 0)
            {
                // a purple glow behind the gems, fading in from the top of the pile down
                float top = JarTop(n);
                var fg = s.NewId("jf");
                s.Def($"<linearGradient id=\"{fg}\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#b9a4ff\" stop-opacity=\"0\"/><stop offset=\"0.3\" stop-color=\"#a58aff\" stop-opacity=\"0.3\"/><stop offset=\"1\" stop-color=\"#6a22d6\" stop-opacity=\"0.55\"/></linearGradient>");
                s.Box(jx, jy + top, 89, 111 - top, new BoxStyle { Background = $"url(#{fg})" });
                for (int i = 0; i < n; i++)
                {
                    var g = JAR_GEMS[i];
                    s.Open($"transform=\"translate({F(jx + g.x)} {F(jy + g.y)}) rotate({F(g.rot)})\"");
                    s.Image(Gem(i * 3 + i / 4), -g.size / 2, -g.size / 2, g.size, g.size);
                    s.Close();
                }
            }
            // the glass in front: a pale tint, a long shine down the left, a short one on the right, the shoulder's glint
            s.Raw($"<path d=\"{body}\" fill=\"rgba(225,242,255,0.16)\"/>");
            s.Box(jx + 9, jy + 44, 7, 50, new BoxStyle { Radius = 3.5f, Background = "rgba(255,255,255,0.7)" });
            s.Box(jx + 10, jy + 98, 5, 5, new BoxStyle { Radius = 2.5f, Background = "rgba(255,255,255,0.6)" });
            s.Box(jx + 76, jy + 52, 4, 30, new BoxStyle { Radius = 2, Background = "rgba(255,255,255,0.45)" });
            s.Raw($"<path d=\"M{P(13, 37)} C{P(16, 31)} {P(21, 29)} {P(26, 28)}\" stroke=\"rgba(255,255,255,0.8)\" stroke-width=\"3.5\" stroke-linecap=\"round\" fill=\"none\"/>");
            s.Close();
            s.Raw($"<path d=\"{body}\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.5\" stroke-linejoin=\"round\"/>");
            // the lip the lid sits on
            s.Box(jx + 16, jy + 14, 57, 9, new BoxStyle { Radius = 3, Background = "#e8f4ff", BorderWidth = 2.5f, BorderColor = "#45189a" });
            s.Box(jx + 19, jy + 17, 51, 2.5f, new BoxStyle { Radius = 1.25f, Background = "rgba(255,255,255,0.9)" });
        }

        /// <summary>The top of a heap of `n` gems, in the jar's 113.5.</summary>
        static float JarTop(int n)
        {
            float top = 104;
            for (int i = 0; i < n; i++) top = Math.Min(top, JAR_GEMS[i].y - JAR_GEMS[i].size / 2);
            return top;
        }

        /// <summary>Its gold screw lid (65 x 17, 12 in from the jar's left): the ridges and its top's glint.</summary>
        static void JarLid(UiSvg s, float jx, float jy)
        {
            s.Box(jx + 12, jy, 65, 17, new BoxStyle { Radius = 6, Gradient = new[] { "#fff3b0", "#ffc933", "#f08c00" }, BorderWidth = 2.5f, BorderColor = "#a04a00" });
            for (float rx = 19; rx <= 70; rx += 5.5f)
                s.Raw($"<path d=\"M{F(jx + rx)} {F(jy + 5)} L{F(jx + rx)} {F(jy + 13)}\" stroke=\"rgba(160,74,0,0.45)\" stroke-width=\"1.6\" stroke-linecap=\"round\"/>");
            s.Box(jx + 17, jy + 3, 55, 3, new BoxStyle { Radius = 1.5f, Background = "rgba(255,255,255,0.65)" });
        }

        static float TwinkleW(float size, string color) => TwinkleArt.Of(size, color)?.w ?? size;

        // ---- its moves -----------------------------------------------------------------------------------------------------------
        void TapJar(string h)
        {
            if (h == "jar-pour") { ClosePour(); return; }
            if (_jarSending) return;
            if (h == "jar-open") { UnlockJar(); return; }
            WatchForJar();
        }

        async void WatchForJar()
        {
            if (!_jarOwed)
            {
                if (ShowAd == null || AdReady != null && !AdReady()) { Flash("No video right now. Try again in a moment"); return; }
                if (!await ShowAd()) return;
                _jarOwed = true;
            }
            if (_jarSending) return;
            _jarHeldAt = _jarHold = JarHas();
            _jarSending = true;
            _runError = null;
            var r = await Run("jarVideo", null);
            _jarSending = false;
            // (a rule said no: nothing's owed. Anything else, like no connection: the next tap sends it again)
            if (r != null || _runError != null && ERRORS.ContainsKey(_runError)) _jarOwed = false;
            if (r == null) { _jarHold = -1; return; }
            double from = Prof.Num(Prof.Get(r, "from")), to = Prof.Num(Prof.Get(r, "gems"));
            _jarHeldAt = from; _jarHold = to;
            StartPour(from, to);
        }

        async void UnlockJar()
        {
            _jarHeldAt = _jarHold = JarHas();
            _jarSending = true;
            var r = await Run("jarClaim", null);
            _jarSending = false;
            if (r == null) { _jarHold = -1; return; }
            _jarHold = 0;
            // to the gem vault, the jar smashed there, its gems burst out (granted already: the toast when it's collected,
            // Collected); with no opening to show it in, the toast now
            if (OnOpenChest != null) OnOpenChest(new ChestRequest { Group = "jar", Size = "common", JarGems = Prof.Num(Prof.Get(r, "gems")), Grant = r });
            else Collected(r);
        }

        double JarHas()
        {
            foreach (var o in ShopData.OfferList(_offers)) if (Prof.Str(Prof.Get(o, "kind")) == "jar") return GemJar.Of(_profile, o, NowMs).Gems;
            return 0;
        }

        // ---- the pour ------------------------------------------------------------------------------------------------------------
        sealed class Pour
        {
            public double From, To, Ms;
            public int Landed = -1;
            public string Jar, Meter, Words, WordsId;
            public float WordsW, WordsH, HeapY;
            public bool Full, LidDown;
        }
        Pour _pour;
        readonly AnimatedValue _pourT = new AnimatedValue(0);
        const int POUR_N = 10;
        // ms: the lid off, the first gem let go, one every, its fall, the lid down after the last
        const double POUR_LID = 260, POUR_AT = 620, POUR_EVERY = 150, POUR_FALL = 520, POUR_SHUT = 200, POUR_SHUT_MS = 240, POUR_IN = 240, POUR_OUT = 220;
        const double POUR_LAST = POUR_AT + (POUR_N - 1) * POUR_EVERY + POUR_FALL, POUR_CLOSED = POUR_LAST + POUR_SHUT + POUR_SHUT_MS;
        const float POUR_K = 2, POUR_G = 40, POUR_RAYS = 390, POUR_METER_W = 230, POUR_METER_H = 28;
        static readonly string[] PourIds = Enumerable.Range(0, POUR_N).Select(i => "pour-gem-" + i).ToArray();
        // the pour's pictures that never change, drawn the first time
        static string _pourRays, _pourLid;
        static string[] _pourGems;

        static void PourPictures()
        {
            if (_pourGems != null) return;
            var r = new UiSvg(POUR_RAYS, POUR_RAYS);
            Rays(r, 0, 0, POUR_RAYS, "#ffe9a8", 0.55f, 0);
            _pourRays = r.Markup;
            var l = new UiSvg(65 * POUR_K, 17 * POUR_K);
            l.Open($"transform=\"scale({F(POUR_K)})\"");
            JarLid(l, -12, 0);
            l.Close();
            _pourLid = l.Markup;
            _pourGems = Enumerable.Range(0, GEMS).Select(i => { var g = new UiSvg(POUR_G, POUR_G); g.Image(Gem(i), 0, 0, POUR_G, POUR_G); return g.Markup; }).ToArray();
        }

        void StartPour(double from, double to)
        {
            PourPictures();
            JarNow(to);
            var p = _pour = new Pour { From = from, To = to, Full = to >= GemJar.Max };
            p.Ms = POUR_CLOSED + (p.Full ? 1900 : 1000);
            PourWords(p, "+" + Prof.Fmt(to - from) + " GEMS", "pour-words");
            _pourT.StopAnimation();
            _pourT.SetValue(0);
            Audio.Snd.Play("popOpen");
            Motion.Timing(_pourT, p.Ms, p.Ms, Motion.Linear).Start(r => { if (_pour == p && r.Finished) ClosePour(); });
        }

        void ClosePour()
        {
            _pour = null;
            _pourT.StopAnimation();
        }

        static void PourWords(Pour p, string words, string id)
        {
            var (w, h) = LetteringSize(words, 38);
            var s = new UiSvg(w, h);
            Lettering(s, words, "gold", 38, 0, 0);
            p.Words = s.Markup; p.WordsW = w; p.WordsH = h; p.WordsId = id;
        }

        // `landed` gems are in: the heap's picture (when another gem shows on it) and the meter's
        static void PourLand(Pour p, int landed)
        {
            double gems = Math.Round(p.From + (p.To - p.From) * landed / POUR_N);
            int n = JarGemsShown(gems);
            if (p.Landed < 0 || n != JarGemsShown(Math.Round(p.From + (p.To - p.From) * p.Landed / POUR_N)))
            {
                var s = new UiSvg(JarW * POUR_K, JarH * POUR_K);
                s.Open($"transform=\"scale({F(POUR_K)})\"");
                JarArt(s, 0, 0, n);
                s.Close();
                p.Jar = s.Markup;
                p.HeapY = Math.Max(34, JarTop(n)) * POUR_K;
            }
            p.Meter = JarMeter(POUR_METER_W, POUR_METER_H, gems / GemJar.Max, Prof.Fmt(gems) + " / " + Prof.Fmt(GemJar.Max), 16).Markup;
            p.Landed = landed;
        }

        void PourPieces(List<ScreenPiece> list)
        {
            var p = _pour;
            if (p == null) return;
            double t = _pourT.GetValue();
            int landed = 0;
            while (landed < POUR_N && t >= POUR_AT + landed * POUR_EVERY + POUR_FALL) landed++;
            if (landed != p.Landed)
            {
                PourLand(p, landed);
                if (landed == POUR_N) { Audio.Snd.Play("sparkle"); Audio.Snd.Win(); }
                else if (landed > 0) { Audio.Snd.Play("coin"); Audio.Snd.Tick(); }
            }
            if (t >= POUR_CLOSED && !p.LidDown)
            {
                p.LidDown = true;
                Audio.Snd.Play(p.Full ? "win" : "popOpen");
                if (p.Full) PourWords(p, "JAR FULL!", "pour-full");
            }
            float shown = (float)Math.Max(0, Math.Min(1, Math.Min(t / POUR_IN, (p.Ms - t) / POUR_OUT)));
            const float jw = JarW * POUR_K, jh = JarH * POUR_K, jy = 96;
            float cx = SW / 2;

            list.Add(new ScreenPiece { Id = "pour-dim", Solid = "#1e003c", W = W, H = H, Opacity = 0.72f * shown, Margin = 0 });
            _hits.Add("jar-pour", 0, 0, SW, SH);
            // the rays behind it, turning
            list.Add(Piece("pour-rays", _pourRays, POUR_RAYS, POUR_RAYS, cx - POUR_RAYS / 2, jy + jh / 2 - POUR_RAYS / 2, shown, About(POUR_RAYS, POUR_RAYS, Affine.Rotate(t * 0.02)), 0));

            // the jar popping in, then squashed a little by each gem that lands and by the lid
            double since = t >= POUR_CLOSED ? t - POUR_CLOSED : landed > 0 ? t - (POUR_AT + (landed - 1) * POUR_EVERY + POUR_FALL) : 1e9;
            double hit = since < 260 ? Math.Sin(since / 260 * Math.PI) * (1 - since / 260) : 0;
            double grow = 0.7 + 0.3 * BackOut(Math.Min(1, t / 340), 1.7);
            var squash = Affine.ScaleBy(grow * (1 + 0.07 * hit), grow * (1 - 0.07 * hit));
            list.Add(Piece("pour-jar", p.Jar, jw, jh, cx - jw / 2, jy, shown, Affine.Translate(jw / 2, jh) * squash * Affine.Translate(-jw / 2, -jh), 8));

            // the words over it (the gems fall in front of them)
            double ws = BackOut(Clamp01((p.LidDown && p.Full ? t - POUR_CLOSED : t - 120) / 320), 2.2);
            if (ws > 0.01) list.Add(Piece(p.WordsId, p.Words, p.WordsW, p.WordsH, cx - p.WordsW / 2, 22, shown, About(p.WordsW, p.WordsH, Affine.ScaleBy(ws, ws)), 8));

            // the gems: let go above, over the mouth, turning, down onto the heap
            for (int i = landed; i < POUR_N; i++)
            {
                double u = (t - POUR_AT - i * POUR_EVERY) / POUR_FALL;
                if (u <= 0) break;
                float ex = cx + ((i * 3) % 5 - 2) * 13, sx = ex - 70 + (i * 7 % POUR_N) * 9;
                double q = Math.Min(1, u / 0.6); q = 1 - (1 - q) * (1 - q);
                float px = (float)(sx + (ex - sx) * q), py = (float)(-30 + (jy + p.HeapY + 30) * u * u);
                list.Add(Piece(PourIds[i], _pourGems[i % GEMS], POUR_G, POUR_G, px - POUR_G / 2, py - POUR_G / 2, shown, About(POUR_G, POUR_G, Affine.Rotate((i % 2 == 0 ? 220 : -220) * (1 - u))), 0));
            }

            // the lid: off to the right, tilted, and back on once the last gem's in
            double off = BackOut(Clamp01((t - POUR_LID) / 280), 1.4) * (1 - Clamp01((t - POUR_LAST - POUR_SHUT) / POUR_SHUT_MS));
            float lw = 65 * POUR_K, lh = 17 * POUR_K;
            // (in the jar's own space while it's on, so it grows and squashes with it)
            var on = Affine.Translate(cx, jy + jh) * squash * Affine.Translate(-jw / 2 + 12 * POUR_K, -jh);
            list.Add(Piece("pour-lid", _pourLid, lw, lh, 0, 0, shown, Affine.Translate(146 * off, -12 * off - 60 * off * (1 - off)) * on * About(lw, lh, Affine.Rotate(28 * off)), 4));

            // the count under it
            list.Add(Piece("pour-meter", p.Meter, POUR_METER_W, POUR_METER_H, cx - POUR_METER_W / 2, jy + jh + 14, shown, null, 4));
        }

        static double Clamp01(double v) => v < 0 ? 0 : v > 1 ? 1 : v;
        // 0 to 1, past it and back by `s` (Easing.Out(Easing.Back(s)), with no function made each frame)
        static double BackOut(double k, double s) { k = 1 - k; return 1 - k * k * ((s + 1) * k - s); }
    }
}
