// The Deals tab's gem jar (2026-12-24, the user: no real money for it any more, 3 videos every 5 hours, 100 gems each,
// 1500 gems and they're the player's). The rules and the counts are the server's (functions/squad.js jarVideo, jarClaim);
// Backend/GemJar reads them.
//   the card    the crystal cave (2026-12-26, the user's pick): the jar on its gems, a still arc of gems from the genie into
//               it, the count on the jar, the sign (what a video adds, a play disc each, faded once watched) and the button:
//               WATCH VIDEO, LOADING AD…, the time to the next videos, or GET GEMS once it's full (the jar smashed in the
//               cave, its gems burst out, Screens/Chests). Remove Ads players watch the videos too: a video is what pays
//               for the gems.
//   the pop-up  once a video's gems are the server's (2026-12-26, "like in the achievement unlocked", no turning light behind
//               it): over black, the jar in the middle, its lid off, the gems raining straight down into it, the count going
//               up, the lid back on with confetti, and it's gone; a tap closes it
// OPTIMIZATION.md: every layer is a picture made ahead (tools/shop-cards/bake.cjs) and only moved: the cave, the jar's gems (a
// picture a video), the arc, the glass; the pop-up's jar, its heap in strips of 20 gems, the rain (100 gems in the pieces of
// 44, the most in the air at once), the lid, the confetti, whose pieces are made once and kept. Drawn: the words (once), the
// count (20 times in 2.6 s, its own small box). The bar is a picture cut by its quad's clip; the dim a solid.
using System;
using System.Collections.Generic;
using System.Linq;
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
        // out (2026-12-19): its count, and its gems' picture every 100.

        /// <summary>The gems the jar showed last time (the screen keeps it on the device); null: no filling, the gems at once.</summary>
        public Func<double> JarSeen;
        /// <summary>The gems the jar has shown, once it's done filling.</summary>
        public Action<double> JarSaw;
        double _jarFrom, _jarTo = -1, _jarAt;
        bool _jarSaid;
        // the pieces' keys, made when what they show changes (Pieces() runs every frame: no strings made there)
        double _jarKeyGems = -1, _jarKeyLeft = -1, _jarWaitS = -1;
        string _jarMeterKey, _jarVideosKey, _jarWaitText;
        static readonly string[] JarFills = Enumerable.Range(0, JAR_STEPS + 1).Select(i => DealsDir + "jar-" + i).ToArray();
        const int JAR_STEPS = 15;   // (the pictures of its gems: one a hundred)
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
            if (gems != _jarKeyGems) { _jarKeyGems = gems; _jarMeterKey = Prof.Fmt(gems) + " / " + Prof.Fmt(max); }
            double left = full ? -1 : j.Left * 1e6 + j.Videos * 1e4 + j.Add;
            if (left != _jarKeyLeft) { _jarKeyLeft = left; _jarVideosKey = left.ToString(); }

            Scene(list, "jar", DealsDir + "jar", x, y);
            int step = full ? JAR_STEPS : gems <= 0 ? 0 : Math.Max(1, Math.Min(JAR_STEPS - 1, (int)Math.Floor(JAR_STEPS * gems / max + 1e-6)));
            list.Add(Pic("jar-art", JarFills[step], 114, 122, Affine.Translate(x + 40, y + 86)));
            if (!full) list.Add(Pic("jar-arc", DealsDir + "jar-arc", 170, 104, Affine.Translate(x + 78, y + 6)));
            list.Add(Pic("jar-front", DealsDir + "jar-front", SCENE_W, SCENE_H, Affine.Translate(x + SX, y + SY)));
            OnScene(list, "jar-meter", _jarMeterKey, x, y, 48, 178, 84, 26, s =>
            {
                s.Open("transform=\"rotate(-3 90 190)\"");
                Big(s, _jarMeterKey, 90, 195.3f, 12, "#5a14b8", null, 0);
                s.Close();
            });
            OnScene(list, "jar-sign", _jarVideosKey, x, y, 172, 118, 136, 62, s => JarSign(s, full, max, j.Left, j.Videos, j.Add));
            Twinkle(list, "jar-tw", x + 134, y + 92, 12, "#ffffff", 1.6, 0, 0, 0);
            Twinkle(list, "jar-tw2", x + 210, y + 42, 10, "#ffd6ff", 2.3, 0.6, 0, 0);

            var at = WideBtn(x, y);
            if (full)
            {
                SceneTag(list, "jar-tag", "FULL!", true, x, y);
                JarBtn(list, "jar-open", "GET GEMS", at, GREEN_RIM, false);
                return;
            }
            if (j.Left == 0 && !_jarOwed && _jarHold < 0)
            {
                double sec = Math.Floor(Math.Max(0, j.ResetAt - NowMs) / 1000);
                if (sec != _jarWaitS) { _jarWaitS = sec; _jarWaitText = "More in " + ShopData.Hms(sec * 1000); }
                WaitPlaque(list, "jar-wait", _jarWaitText, 13, at.X + at.W / 2, at.Y + 7);
                return;
            }
            bool loading = !_jarSending && !_jarOwed && AdReady != null && !AdReady();
            JarBtn(list, "jar-add", _jarSending ? "ADDING…" : _jarOwed ? "ADD GEMS" : loading ? "LOADING AD…" : "WATCH VIDEO", at, GOLD_RIM, !_jarSending && !_jarOwed && !loading);
        }

        void JarBtn(List<ScreenPiece> list, string id, string label, Frame at, string rim, bool play) =>
            DealBtn(list, id, at, 17, false, (b, w, h) =>
            {
                float tw = BigW(label, 20), bx = (w - tw - (play ? 28 : 0)) / 2;
                if (play)
                {
                    float cx = bx + 10, cy = h / 2 - 1.5f;
                    b.Raw($"<circle cx=\"{F(cx)}\" cy=\"{F(cy)}\" r=\"10\" fill=\"#ffffff\" stroke=\"{rim}\" stroke-width=\"2\"/><path d=\"M{F(cx - 3)} {F(cy - 5)}L{F(cx + 5)} {F(cy)}L{F(cx - 3)} {F(cy + 5)}Z\" fill=\"{rim}\"/>");
                    bx += 28;
                }
                Big(b, label, bx, 27.5f, 20, "#ffffff", rim, 5, 0);
            }, label);

        /// <summary>The sign by the jar: what a video adds and a play disc each (the watched ones faded); once it's full, that.</summary>
        static void JarSign(UiSvg s, bool full, double max, int left, int videos, double add)
        {
            const string O = "#4a2208", CREAM = "#fff6dc", GOLD = "#ffe27a";
            s.Open("transform=\"rotate(2 239 180)\"");
            if (full)
            {
                Big(s, "It's full!", 239, 139, 18, GOLD, O, 3.4f);
                Big(s, $"All {Prof.Fmt(max)} gems", 239, 155, 11, CREAM, O, 2.4f, 0.5f, Black);
                Big(s, "are yours!", 239, 169, 11, CREAM, O, 2.4f, 0.5f, Black);
            }
            else
            {
                Big(s, $"Each video = {Prof.Fmt(add)} gems", 239, 133, 11, CREAM, O, 2.4f, 0.5f, Black);
                Big(s, "Fill it, keep them all!", 239, 146.5f, 11, GOLD, O, 2.4f, 0.5f, Black);
                string words = left == 0 ? "All watched" : left == 1 ? "1 video left" : left + " videos left";
                float x = 239 - (videos * 19 - 1 + BigW(words, 10.6f, Black)) / 2 + 7.6f;
                for (int i = 0; i < videos; i++, x += 19)
                {
                    bool on = i < left;
                    if (!on) s.Open("opacity=\"0.4\"");
                    s.Raw($"<circle cx=\"{F(x)}\" cy=\"164\" r=\"7.6\" fill=\"{(on ? "#ffc93a" : "#8a5a2a")}\" stroke=\"{O}\" stroke-width=\"1.8\"/><path d=\"M{F(x - 2.4f)} 160.4L{F(x + 4)} 164L{F(x - 2.4f)} 167.6Z\" fill=\"{O}\"/>");
                    if (!on) s.Close();
                }
                Big(s, words, x - 7.6f, 168, 10.6f, CREAM, O, 2.4f, 0, Black);
            }
            s.Close();
        }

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
                Preload?.Invoke(PopPictures());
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

        // ---- filled in Developer mode (2026-12-27; ShopScreen.FillJar) ----
        bool _jarFind;   // the row scrolls to the jar (Deals)
        /// <summary>Deals' row keeps this card in the middle (a guide's: "jar", "streak"; null: none), and where it stands, dp.</summary>
        public string Find;
        public TutBox? FindBox { get; private set; }
        /// <summary>The jar is about to be seen filling from `from`: it stands with that in it, in the middle of the row, its
        /// pop-up's pictures on their way.</summary>
        public void JarWaits(double from)
        {
            if (_jarFind) return;
            _jarFind = true;
            _jarHeldAt = JarHas(); _jarHold = from;
            Preload?.Invoke(PopPictures());
        }
        /// <summary>The pop-up, from `from` to `to`: the gems are the server's already.</summary>
        public void ShowJarFill(double from, double to)
        {
            JarWaits(from);
            _jarHeldAt = JarHas(); _jarHold = to;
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
            // to the crystal cave, the jar smashed there, its gems burst out (granted already: the toast when it's collected,
            // Collected); with no opening to show it in, the toast now
            if (OnOpenChest != null) OnOpenChest(new ChestRequest { Group = "jar", Size = "common", JarGems = Prof.Num(Prof.Get(r, "gems")), Grant = r });
            else Collected(r);
        }

        double JarHas()
        {
            foreach (var o in ShopData.OfferList(_offers)) if (Prof.Str(Prof.Get(o, "kind")) == "jar") return GemJar.Of(_profile, o, NowMs).Gems;
            return 0;
        }

        // ---- the pop-up ----------------------------------------------------------------------------------------------------------
        sealed class Pour
        {
            public double From, To, Ms;
            public int Landed, Step = -1;
            public string Count, WordA, WordB, IdA = "pour-worda", IdB = "pour-wordb";
            public float WA, WB, WH, CA, CB;   // the two halves of the words: their boxes, and their middles from the line's
            public bool Full, LidDown;
        }
        Pour _pour;
        readonly AnimatedValue _pourT = new AnimatedValue(0);
        // seconds: the lid off, the first gem let go, over how long they all are, one's fall, the lid on, shut, the end after it
        const int RAIN = 100, AIR = 44, HEAP_STRIP = 20, COUNTS = 20, CONFETTI = 26;
        const double T_LID = 0.75, T_RAIN = 1.1, T_RAINING = 2.6, T_FALL = 1.0, T_LIDON = T_RAIN + T_RAINING + T_FALL + 0.12, T_SHUT = T_LIDON + 0.24, T_AFTER = 1.75;
        // the jar's size (its drawing is 89 x 113), its foot, the half of its height
        const float JAR_K = 1.62f, JAR_FOOT = 300, JAR_HALF = 55.5f * JAR_K, WORDS = 38;

        // the jar's gems, from the bottom up: x, y, size, turn, which gem (Resources/Shop/deals/heap.json, tools/shop-cards/bake.cjs),
        // the box of each 20 of them's picture, and the rain: when it's let go, where over the mouth, size, turn
        static float[][] _heap, _strips;
        static double[] _rainAt;
        static float[] _rainX, _rainS, _rainR, _heapTop;
        static double[][] _bits;
        static string[] _popGems, _heapIds, _gemIds, _trailIds, _ringIds, _bitIds, _bitPics, _starIds, _stripIds, _stripPics;

        static void PourData()
        {
            if (_heap != null) return;
            var m = Prof.Map(Backend.Json.Parse(Roster.ReadText?.Invoke("Shop/deals/heap") ?? "{}"));
            float[][] Rows(string k) => (Prof.List(Prof.Get(m, k)) ?? new List<object>()).Select(r => Prof.List(r).Select(v => (float)Prof.Num(v)).ToArray()).ToArray();
            _strips = Rows("strips");
            _heap = Rows("slots");
            _heapTop = new float[_heap.Length + 1];
            _heapTop[0] = 108;
            for (int i = 0; i < _heap.Length; i++) _heapTop[i + 1] = Math.Min(_heapTop[i], _heap[i][1]);
            var rnd = new Random(77);
            float R(double a, double b) => (float)(a + rnd.NextDouble() * (b - a));
            _rainAt = new double[RAIN]; _rainX = new float[RAIN]; _rainS = new float[RAIN]; _rainR = new float[RAIN];
            for (int i = 0; i < RAIN; i++)
            {
                _rainAt[i] = T_RAIN + T_RAINING * (i + R(-0.35, 0.35)) / RAIN;
                _rainX[i] = 44.5f - 17.5f + 35 * (float)((i * 0.618034 + 0.2) % 1);
                _rainS[i] = R(13, 17); _rainR[i] = R(-60, 60);
            }
            _bits = new double[CONFETTI][];
            for (int i = 0; i < CONFETTI; i++)
            {
                double a = i * Math.PI * 2 / CONFETTI + R(-0.15, 0.15), v = R(230, 380);
                _bits[i] = new[] { Math.Cos(a) * v * 1.25, Math.Sin(a) * v - 120, R(-450, 450), R(0, 360) };
            }
            string[] Ids(string p, int n) => Enumerable.Range(0, n).Select(i => p + i).ToArray();
            _popGems = Enumerable.Range(0, GEMS).Select(Gem).ToArray();
            _heapIds = Ids("pour-heapgem", HEAP_STRIP); _gemIds = Ids("pour-gem-", AIR); _trailIds = Ids("pour-trail", AIR); _ringIds = Ids("pour-ring", 8);
            _bitIds = Ids("pour-bit", CONFETTI); _bitPics = Ids(DealsDir + "pop-bit-", 7); _starIds = Ids("pour-star", 6); _stripIds = Ids("pour-heap", _strips.Length); _stripPics = Ids(DealsDir + "pop-heap-", _strips.Length);
        }

        static IEnumerable<string> PopPictures()
        {
            PourData();
            return new[] { "pop-jar", "pop-glass", "pop-lid", "pop-shape", "pop-plaque", "pop-bar", "pop-star", "pop-ring", "pop-trail" }.Select(n => DealsDir + n).Concat(_stripPics).Concat(_bitPics).Concat(_popGems);
        }

        // the pop-up's pictures' pieces, made once by id: a frame only moves them
        readonly Dictionary<string, ScreenPiece> _pop = new Dictionary<string, ScreenPiece>();
        void Pop(List<ScreenPiece> list, string id, string path, float w, float h, Affine m, float opacity, float[] clip = null)
        {
            if (!_pop.TryGetValue(id, out var p)) _pop[id] = p = new ScreenPiece { Id = id, Margin = 0 };
            p.Picture = path; p.W = w * K; p.H = h * K; p.Transform = m; p.Opacity = opacity; p.Clip = clip;
            list.Add(p);
        }
        readonly float[] _barClip = new float[5];

        void StartPour(double from, double to)
        {
            PourData();
            JarNow(to);
            var p = _pour = new Pour { From = from, To = to, Full = to >= GemJar.Max };
            p.Ms = (T_SHUT + (p.Full ? T_AFTER + 0.75 : T_AFTER)) * 1000;
            PourWords(p, "+" + Prof.Fmt(to - from), "GEMS!");
            _pourT.StopAnimation();
            _pourT.SetValue(0);
            Audio.Snd.Play("meta/jarTap"); Audio.Snd.Play("meta/gemPour", 250);
            Motion.Timing(_pourT, p.Ms, p.Ms, Motion.Linear).Start(r => { if (_pour == p && r.Finished) ClosePour(); });
        }

        void ClosePour()
        {
            _pour = null;
            _jarFind = false;
            _pourT.StopAnimation();
        }

        // the words in two halves: apart while the gems fall between them
        static void PourWords(Pour p, string a, string b)
        {
            const float pad = 8;
            string Draw(string t, out float w)
            {
                w = BigW(t, WORDS) + 2 * pad; p.WH = WORDS * 1.3f + 2 * pad;
                var s = new UiSvg(w, p.WH);
                Big(s, t, pad, pad + WORDS, WORDS, "#4a2208", "#4a2208", 10, 0);
                Big(s, t, pad, pad + WORDS - 3, WORDS, null, "#4a2208", 9, 0, Kit.Display, WORDS_FILL);
                return s.Markup;
            }
            p.WordA = Draw(a, out p.WA); p.WordB = Draw(b, out p.WB);
            float all = BigW(a + " " + b, WORDS);
            p.CA = -all / 2 - pad + p.WA / 2; p.CB = all / 2 + pad - p.WB / 2;
        }
        static readonly string[] WORDS_FILL = { "#fff6b8", "#ffd53a", "#ff9a12" };

        static double Smooth(double v) { v = Clamp01(v); return v * v * (3 - 2 * v); }
        static double OutQ(double v) { v = 1 - Clamp01(v); return 1 - v * v; }

        void PourPieces(List<ScreenPiece> list)
        {
            var p = _pour;
            if (p == null) return;
            double t = _pourT.GetValue() / 1000, end = p.Ms / 1000;
            int landed = p.Landed;
            while (landed < RAIN && t >= _rainAt[landed] + T_FALL) landed++;   // (let go one after another, so they land so)
            if (landed != p.Landed)
            {
                if (landed == RAIN) { Audio.Snd.Play("sparkle"); Audio.Snd.Win(); }
                else if (landed / 8 != p.Landed / 8) { Audio.Snd.Play("coin"); Audio.Snd.Tick(); }
                p.Landed = landed;
            }
            if (t >= T_SHUT && !p.LidDown)
            {
                p.LidDown = true;
                Audio.Snd.Play(p.Full ? "win" : "popOpen");
                if (p.Full) { PourWords(p, "JAR", "FULL!"); p.IdA = "pour-fulla"; p.IdB = "pour-fullb"; }
            }
            double ex = Clamp01((t - (end - 0.4)) / 0.4), pop = Clamp01((t - 0.12) / 0.52);
            float keep = (float)(1 - OutQ(ex)), cx = SW / 2, up = (float)(-22 * OutQ(ex));
            list.Add(new ScreenPiece { Id = "pour-dim", Solid = "#07040c", W = W, H = H, Opacity = 0.93f * (float)OutQ(t / 0.3) * keep, Margin = 0 });
            _hits.Add("jar-pour", 0, 0, SW, SH);
            if (pop <= 0) return;

            // the jar turning up into its place, breathing, trembling as the gems land, squashed by its lid
            double since = t - T_SHUT, hit = since >= 0 && since < 0.3 ? Math.Sin(since / 0.3 * Math.PI) * (1 - since / 0.3) : 0;
            double jig = landed > 0 && landed < RAIN ? 0.012 * Math.Sin(t * 46) : 0;
            double size = BackOut(pop, 2.6) * (1 + 0.012 * Math.Sin(Math.Max(0, t - 0.64) / 0.32)) * (1 - 0.35 * OutQ(ex)) * JAR_K, turn = -28 * Math.Pow(1 - pop, 3);
            var jar = Affine.Translate(cx, JAR_FOOT - JAR_HALF + up) * Affine.Rotate(turn) * Affine.Translate(0, JAR_HALF) * Affine.ScaleBy(size * (1 + 0.09 * hit - jig), size * (1 - 0.09 * hit + jig)) * Affine.Translate(-44.5, -111);
            Pop(list, "pour-jar", DealsDir + "pop-jar", 99, 120, jar * Affine.Translate(-5, -1), keep);

            // its gems: every whole 20 a picture, the rest one by one
            double now = p.From + (p.To - p.From) * landed / RAIN;
            int gems = _heap.Length == 0 ? 0 : (int)Math.Max(0, Math.Min(_heap.Length, Math.Floor(_heap.Length * now / GemJar.Max + 1e-6))), whole = gems / HEAP_STRIP;
            for (int i = 0; i < whole; i++) Pop(list, _stripIds[i], _stripPics[i], 89, _strips[i][1] - _strips[i][0], jar * Affine.Translate(0, _strips[i][0]), keep);
            for (int i = whole * HEAP_STRIP; i < gems; i++)
            {
                var g = _heap[i];
                PopGem(list, _heapIds[i % HEAP_STRIP], (int)g[4], g[0], g[1], g[2], g[3], jar, keep);
            }
            float top = _heapTop.Length == 0 ? 100 : _heapTop[gems] - 3;

            // the rain, straight down over the mouth, each with its trail; a ring where one has just landed
            const float y0 = -90;
            float y1 = top + 2;
            for (int i = Math.Max(0, landed - 8); i < RAIN; i++)
            {
                double e = (t - _rainAt[i]) / T_FALL;
                if (e <= 0) break;
                if (e >= 1)
                {
                    double q = (t - _rainAt[i] - T_FALL) / 0.16;
                    if (q >= 1) continue;
                    double rs = (2 + q * 6.7) / 8.7;
                    Pop(list, _ringIds[i % 8], DealsDir + "pop-ring", 20, 20, jar * Affine.Translate(_rainX[i], top + 3) * Affine.ScaleBy(rs, rs) * Affine.Translate(-10, -10), (float)(0.8 * (1 - q)) * keep);
                    continue;
                }
                float y = (float)(y0 + (y1 - y0) * (0.35 * e + 0.65 * e * e));
                if (y < 10) Pop(list, _trailIds[i % AIR], DealsDir + "pop-trail", 4, 24, jar * Affine.Translate(_rainX[i], y - 13 - 4 * e) * Affine.ScaleBy(1, (12 + 8 * e) / 20) * Affine.Translate(-2, -12), keep);
                PopGem(list, _gemIds[i % AIR], i % AIR, _rainX[i], y, _rainS[i], (float)(_rainR[i] * (1 - e)), jar, keep);
            }

            Pop(list, "pour-glass", DealsDir + "pop-glass", 99, 120, jar * Affine.Translate(-5, -1), keep);
            // the lid: off to the right, tilted, and back on once the last gem's in
            double off = t < T_LID ? 0 : t < T_LIDON ? BackOut(Clamp01((t - T_LID) / 0.28), 1.4) : 1 - Smooth((t - T_LIDON) / 0.24);
            Pop(list, "pour-lid", DealsDir + "pop-lid", 69, 21, jar * Affine.Translate(84 * off, 34 * off - 50 * off * (1 - off)) * Affine.Translate(44, 9) * Affine.Rotate(26 * off) * Affine.Translate(-34, -11), keep);

            // the white ring of its shape: as it lands, and again as the lid shuts
            PopShape(list, "pour-flash0", (t - 0.38) / 0.46, cx, keep);
            PopShape(list, "pour-flash1", since / 0.46, cx, keep);
            if (since > 0 && since < 2)
                for (int i = 0; i < CONFETTI; i++)
                {
                    var b = _bits[i];
                    double e = 1 - Math.Exp(-2.1 * since), a = 1 - Clamp01((since - 1.4) / 0.6), bs = BackOut(Clamp01(since / 0.18), 2);
                    if (a <= 0) break;
                    Pop(list, _bitIds[i], _bitPics[i % 7], 18, 18, Affine.Translate(cx + b[0] * e / 2.1, JAR_FOOT - 110 + (b[1] - 200) * e / 2.1 + 200 * since) * Affine.Rotate(b[3] + b[2] * since) * Affine.ScaleBy(bs, bs) * Affine.Translate(-9, -9), (float)a * keep);
                }
            for (int i = 0; i < 6; i++)
            {
                double tt = (t - 0.6 - i * 0.09) / 0.7;
                if (tt <= 0) continue;
                double a = -Math.PI / 2 + (i + 0.5) * Math.PI / 3, q = 128 + i % 2 * 14, b = 0.5 + 0.5 * Math.Sin(tt * Math.PI * 2 - Math.PI / 2), ss = (5 + 7 * b) / 12;
                Pop(list, _starIds[i], DealsDir + "pop-star", 26, 26, Affine.Translate(cx + Math.Cos(a) * q * 1.2, JAR_FOOT - 112 + Math.Sin(a) * q * 0.72) * Affine.ScaleBy(ss, ss) * Affine.Translate(-13, -13), (float)(0.35 + 0.65 * b) * keep);
            }

            // the words over it, apart while it rains (the last half of them clear of the gems by the jar's mouth)
            double hd = p.IdA == "pour-fulla" ? Clamp01(since / 0.42) : Clamp01((t - 0.45) / 0.42);
            if (hd > 0)
            {
                double gap = Smooth((t - 0.95) / 0.28) - Smooth((t - T_LIDON) / 0.24), ws = 0.3 + 0.7 * BackOut(hd, 2.2);
                double ca = p.CA + gap * Math.Min(0, -50 - p.WA / 2 - p.CA), cb = p.CB + gap * Math.Max(0, 53 + p.WB / 2 - p.CB);
                var line = Affine.Translate(cx, 44 + 14 * (1 - OutQ(hd)) - 10 * OutQ(ex)) * Affine.ScaleBy(ws, ws);
                float o = (float)OutQ(hd * 2) * keep;
                list.Add(Piece(p.IdA, p.WordA, p.WA, p.WH, 0, 0, o, line * Affine.Translate(ca - p.WA / 2, -p.WH / 2), 0));
                list.Add(Piece(p.IdB, p.WordB, p.WB, p.WH, 0, 0, o, line * Affine.Translate(cb - p.WB / 2, -p.WH / 2), 0));
            }

            // the count on its wood plaque under it
            double pl = Clamp01((t - 0.65) / 0.38);
            if (pl <= 0) return;
            float px = cx - 130, py = (float)(316 + 26 * (1 - BackOut(pl, 1.6)) + 16 * OutQ(ex)), po = (float)OutQ(pl) * keep, bar = 222 * (float)Clamp01(now / GemJar.Max);
            Pop(list, "pour-plaque", DealsDir + "pop-plaque", 264, 60, Affine.Translate(px - 2, py - 2), po);
            _barClip[0] = (px + 19) * K; _barClip[1] = (py + 15) * K; _barClip[2] = bar * K; _barClip[3] = 22 * K; _barClip[4] = Math.Min(11, bar / 2) * K;
            if (bar > 1) Pop(list, "pour-bar", DealsDir + "pop-bar", 222, 22, Affine.Translate(px + 19, py + 15), po, _barClip);
            int step = landed * COUNTS / RAIN;
            if (step != p.Step)
            {
                p.Step = step;
                var s = new UiSvg(170, 28);
                Big(s, Prof.Fmt(Math.Round(p.From + (p.To - p.From) * step / COUNTS)) + " / " + Prof.Fmt(GemJar.Max), 85, 20.5f, 17, "#ffffff", "#45189a", 4);
                p.Count = s.Markup;
            }
            list.Add(Piece("pour-meter", p.Count, 170, 28, cx - 85, py + 12, po, null, 0));
        }

        void PopGem(List<ScreenPiece> list, string id, int gem, float x, float y, float size, float rot, Affine jar, float opacity) =>
            Pop(list, id, _popGems[gem % GEMS], 20, 20, jar * Affine.Translate(x, y) * Affine.Rotate(rot) * Affine.ScaleBy(size / 20, size / 20) * Affine.Translate(-10, -10), opacity);

        void PopShape(List<ScreenPiece> list, string id, double f, float cx, float keep)
        {
            if (f <= 0 || f >= 1) return;
            double k = JAR_K * (1 + 0.5 * OutQ(f));
            Pop(list, id, DealsDir + "pop-shape", 95, 101, Affine.Translate(cx, JAR_FOOT - JAR_HALF) * Affine.ScaleBy(k, k) * Affine.Translate(-47.5, -41.5), (float)(0.85 * (1 - f)) * keep);
        }

        static double Clamp01(double v) => v < 0 ? 0 : v > 1 ? 1 : v;
        // 0 to 1, past it and back by `s` (Easing.Out(Easing.Back(s)), with no function made each frame)
        static double BackOut(double k, double s) { k = 1 - k; return 1 - k * k * ((s + 1) * k - s); }
    }
}
