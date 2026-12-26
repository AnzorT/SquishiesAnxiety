// The Shop's Deals, Gems and Coins tabs, landscape (src/screens/ShopDeals.js DealsTab / GemsTab; the buttons are the wood
// look's gold plaques), from config/offers (the design's defaults when it's missing: ShopData):
//   Deals    a row that scrolls sideways (a drag or the wheel), each card in a 330 x 262 column, in config/offers'
//            `order` (the negative ones, then the streak, then the rest): Remove Ads, the 7-day streak, the bundles, each a
//            scene (ShopScenes.cs, 2026-12-26: flat cards before), the gem jar (ShopJar.cs), the season pass (until it
//            ends); a thank-you line once ads are off. A bundle with no scene of its own keeps the plain card here (its
//            pods: mountains of gems and coins, the chest; the burst badge, 60% OFF…). The bundles had a tab of their own, Special offers
//            (DealsTab part 'special', 2026-11-16, the user), until 2026-12-08 (the owner: "maybe we should merge them
//            together because they are the same thing?"): one row again, as before 2026-11-16, so a one-time bundle's
//            window (its "One time only" countdown) now starts the first time Deals shows
//   Gems     the 2X first-buy ribbon, every pack side by side (its gem pile, 2X on its first buy, its price)
//   Coins    the gem → coin swaps, a card each with its heap of coins (a row under the gem packs until 2026-12-25)
// Buying with real money: OnBuyProduct is the hook (the menu sets it to Backend/Billing, Google Play; without it, a note).
// The streak's and the pass's claims are squad moves (streakClaim / passClaim); a chest prize opens in the smash.
using System;
using System.Collections.Generic;
using System.Linq;
using Facebook.Yoga;
using SquishSquad.Anim;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Screens.Kit;
using static SquishSquad.Screens.ShopArt;

namespace SquishSquad.Screens
{
    public sealed partial class ShopView
    {
        const float COL_W = 330, COL_H = 262;
        float _scrollX, _scrollMax;
        // the loops of the Deals cards (rays, shines, twinkles, the TV, the flame, today's day, the bursts)
        readonly Dictionary<string, Loop> _loops = new Dictionary<string, Loop>();
        readonly Dictionary<string, (AnimatedValue v, CompositeAnimation a)> _spins = new Dictionary<string, (AnimatedValue, CompositeAnimation)>();
        int _shown;   // useProgressive: the parts built so far

        void BuildDealsLoops()
        {
            // stop the loops the last build started before dropping them: clearing the dictionaries alone left every
            // loop re-registering on the tick forever, piling up with each tab switch (the gem jar's shine/twinkles too)
            foreach (var l in _loops.Values) l.Stop();
            foreach (var s in _spins.Values) s.a.Stop();
            _loops.Clear();
            _spins.Clear();
            _shown = 1;
            if (Tab != "deals" && Tab != "gems" && Tab != "coins") return;
            // one part more a frame (useProgressive(…, 1, 1)); each part's loops start as it's built
            void Next() { _shown++; _t.RequestAnimationFrame(() => { if (_shown < 12) Next(); }); }
            _t.RequestAnimationFrame(Next);
        }

        Loop L(string id, double ms, double delay = 0) { if (!_loops.TryGetValue(id, out var l)) _loops[id] = l = new Loop(_t, ms, delay); return l; }
        /// <summary>A sequence loop 0 → 1 → 0 (two eased halves of `a` and `b` ms), as Burst runs it.</summary>
        double Swing(string id, double a, double b)
        {
            if (!_spins.TryGetValue(id, out var spin))
            {
                var v = new AnimatedValue(0);
                var anim = Animated.Loop(Animated.Sequence(Motion.Timing(v, 1, a, Easing.InOut(Easing.Sin)), Motion.Timing(v, 0, b, Easing.InOut(Easing.Sin))));
                _spins[id] = spin = (v, anim);
                anim.Start();
            }
            return spin.v.GetValue();
        }
        /// <summary>A linear 0 → 1 loop (RaysSpin, ShineSweep's bezier when `ease`), started after `delay`.</summary>
        double Spin(string id, double ms, double delay = 0, Func<double, double> ease = null)
        {
            if (!_spins.TryGetValue(id, out var spin))
            {
                var v = new AnimatedValue(0);
                var a = Animated.Loop(Motion.Timing(v, 1, ms, ease ?? Motion.Linear));
                _spins[id] = spin = (v, a);
                if (delay > 0) _t.SetTimeout(() => a.Start(), delay); else a.Start();
            }
            return spin.v.GetValue();
        }

        void ScrollDeals(float x) { _scrollX = Math.Max(0, Math.Min(_scrollMax, x)); }

        // the cards' Yoga layouts, kept by what they're laid out from (2026-11-29: laid out again every frame before)
        readonly Dictionary<string, (string key, Dictionary<string, Frame> f)> _flex = new Dictionary<string, (string, Dictionary<string, Frame>)>();
        Dictionary<string, Frame> Flex(string id, string key, Func<Dictionary<string, Frame>> layout)
        {
            if (_flex.TryGetValue(id, out var e) && e.key == key) return e.f;
            var f = layout();
            _flex[id] = (key, f);
            return f;
        }
        static Dictionary<string, Frame> Frames(FlexNode root)
        {
            var f = new Dictionary<string, Frame>();
            root.Walk(n => f[n.Name] = n.Frame);
            return f;
        }

        static float Pseudo(float w, float h, float sx, float sy, float ex, float ey) => (float)(90 + Math.Atan2((ey - sy) * h, (ex - sx) * w) * 180 / Math.PI);

        // ---- shared pieces ------------------------------------------------------------------------------------------------
        /// <summary>The card: its ring (lip 8 under it), the white border, the diagonal gradient; returns the padding box.</summary>
        static Frame Card(UiSvg s, float x, float y, float w, float h, string ring, string[] colors, float[] stops, float sx, float sy, float ex, float ey)
        {
            s.Box(x, y, w, h, new BoxStyle { Radius = 28, Background = ring });
            float fx = x + 2.5f, fy = y + 2.5f, fw = w - 5, fh = h - 2.5f - 8;
            s.Box(fx, fy, fw, fh, new BoxStyle { Radius = 25.5f, Gradient = colors, GradientStops = stops, GradientAngle = Pseudo(fw, fh, sx, sy, ex, ey), BorderWidth = 3, BorderColor = "#ffffff" });
            return new Frame(fx + 3, fy + 3, fw - 6, fh - 6);
        }

        /// <summary>The padding box Card returns, without drawing it.</summary>
        static Frame CardPad(float x, float y, float w, float h)
        {
            float fx = x + 2.5f, fy = y + 2.5f, fw = w - 5, fh = h - 2.5f - 8;
            return new Frame(fx + 3, fy + 3, fw - 6, fh - 6);
        }

        static string ClipTo(UiSvg s, Frame pad, float r = 22.5f)
        {
            var id = s.NewId("cc");
            s.Def($"<clipPath id=\"{id}\"><path d=\"{UiSvg.RRect(pad.X, pad.Y, pad.W, pad.H, new[] { r, r, r, r })}\"/></clipPath>");
            return id;
        }

        /// <summary>candy/Decor.js RaysArt (the wedges, faded by a radial gradient), turned `deg`, its box at (x, y).</summary>
        static void Rays(UiSvg s, float x, float y, float size, string color, float opacity, double deg, float rayDeg = 8, float gapDeg = 14, float fadeStart = 0.15f, float fadeEnd = 0.65f)
        {
            float c = size / 2;
            int n = (int)Math.Round(360 / (rayDeg + gapDeg));
            var id = s.NewId("rf");
            s.Def($"<radialGradient id=\"{id}\" cx=\"{F(c)}\" cy=\"{F(c)}\" r=\"{F(c)}\" gradientUnits=\"userSpaceOnUse\"><stop offset=\"{F(fadeStart)}\" stop-color=\"{color}\" stop-opacity=\"{F(opacity)}\"/><stop offset=\"{F(fadeEnd)}\" stop-color=\"{color}\" stop-opacity=\"0\"/></radialGradient>");
            var d = new System.Text.StringBuilder();
            for (int i = 0; i < n; i++)
            {
                double a0 = i * (360.0 / n), a1 = a0 + rayDeg;
                double r0 = (a0 - 90) * Math.PI / 180, r1 = (a1 - 90) * Math.PI / 180;
                d.Append($"M{F(c)} {F(c)} L{(c + c * Math.Cos(r0)).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)} {(c + c * Math.Sin(r0)).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)} A{F(c)} {F(c)} 0 0 1 {(c + c * Math.Cos(r1)).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)} {(c + c * Math.Sin(r1)).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)} Z ");
            }
            s.Raw($"<g transform=\"translate({F(x + c)} {F(y + c)}) rotate({F(deg)}) translate({F(-c)} {F(-c)})\"><path d=\"{d}\" fill=\"url(#{id})\"/></g>");
        }

        /// <summary>candy/ShineSweep.js at phase `t` (its bezier already applied) over the box.</summary>
        static void Sweep(UiSvg s, Frame pad, double t, float strength)
        {
            double tx = Motion.Lerp(t, new[] { 0, 0.55, 1 }, new[] { -0.7 * pad.W, 1.4 * pad.W, 1.4 * pad.W });
            float sw = pad.W * 0.4f;
            s.Box(pad.X + (float)tx, pad.Y, sw, pad.H, new BoxStyle { Gradient = new[] { "rgba(255,255,255,0)", $"rgba(255,255,255,{F(strength)})", "rgba(255,255,255,0)" }, GradientAngle = Pseudo(sw, pad.H, 0, 0.4f, 1, 0.6f) });
        }

        /// <summary>The royal Btn (a plaque, gold or wood) of ShopDeals' RoyalShop: `content` draws its face.</summary>
        /// <summary>`key`: what `content` draws with (the face is kept while it and the button's size stay the same).</summary>
        void DealBtn(List<ScreenPiece> list, string id, Frame at, float radius, bool wood, Action<UiSvg, float, float> content, string key)
        {
            list.Add(_kept.Piece("btn-" + id, $"{at.W}|{at.H}|{radius}|{wood}|{key}", () =>
            {
                var s = new UiSvg(at.W, at.H);
                Plaque(s, 0, 0, at.W, at.H, wood ? "vel" : "gold", radius);
                content(s, at.W, at.H);
                return s;
            }, at.X, at.Y, 1, Shrink(_pressed == id, at.W / 2, (at.H + 3) / 2), 8));   // (held: 92 %, its 3 dp lip in)
            _hits.Add(id, at.X, at.Y, at.W, at.H);
        }

        static TextStyle BtnLabel(string rim, float size) => T(Kit.Display, size, "#ffffff", 0, 0, Outline3(rim, 2));
        static readonly string GREEN_RIM = "#17652f", GOLD_RIM = "#9c4d06", WOOD_RIM = "#6b4426";

        /// <summary>Twinkle (candy/Sparkles.js): ✦ with its pink glow, as Chrome draws it (Resources/Shop/twinkle-*.png).</summary>
        void Twinkle(List<ScreenPiece> list, string id, float x, float y, float size, string color, double durS, double delayS, float ox, float oy)
        {
            var tw = TwinkleArt.Of(size, color);
            if (tw == null) return;
            var lp = L(id, durS * 1000, delayS * 1000);
            double t = Motion.UpDown(lp.Phase);
            float op = (float)(0.2 + 0.8 * t), sc = (float)(0.6 + 0.5 * t), rot = (float)(20 * t);
            var svg = _kept.Markup(id, tw.Value.href, () =>
            {
                var s = new UiSvg(tw.Value.w, tw.Value.h);
                s.Image(tw.Value.href, tw.Value.px, tw.Value.py, tw.Value.pw, tw.Value.ph);
                return s.Markup;
            });
            var m = Affine.Translate(x + ox, y + oy) * About(tw.Value.w, tw.Value.h, Affine.Rotate(rot) * Affine.ScaleBy(sc, sc));
            list.Add(new ScreenPiece { Id = id, Svg = svg, W = tw.Value.w, H = tw.Value.h, Opacity = op, Margin = 0, Transform = m });
        }

        // ---- Deals ---------------------------------------------------------------------------------------------------------
        /// <summary>DealsTab: every offer shown and the streak, in one row (with the bundles, Special offers' row until
        /// 2026-12-08: DealsTab's two parts in one).</summary>
        void Deals(List<ScreenPiece> list)
        {
            var offers = ShopData.OfferList(_offers);
            double now = NowMs;
            var bought = Prof.Map(Prof.Get(_profile, "offersBought"));
            var seen = Prof.Map(Prof.Get(_profile, "offerSeen"));
            bool adsFree = Prof.Truthy(Prof.Get(_profile, "adsFree"));
            var pass = ShopData.Pass(_offers);
            double passEnds = PassEnds(pass);
            var shown = offers.Where(o => !(Prof.Get(o, "enabled") is bool b && !b))
                .Where(o => !(Prof.Truthy(Prof.Get(o, "once")) && Prof.Truthy(Prof.Get(bought, Prof.Str(o["id"])))))
                .Where(o => !(Prof.Truthy(Prof.Get(o, "once")) && Prof.Truthy(Prof.Get(o, "windowHours")) && Prof.Truthy(Prof.Get(seen, Prof.Str(o["id"]))) && now > Prof.Num(Prof.Get(seen, Prof.Str(o["id"]))) + Prof.Num(Prof.Get(o, "windowHours")) * 3600e3))
                .Where(o => !(Prof.Str(o["kind"]) == "pass" && passEnds > 0 && now > passEnds))
                .Where(o => !LaterOffer(Prof.Str(o["id"])) || Sells == null || Sells("offer:" + Prof.Str(o["id"])))
                .OrderBy(o => Prof.Num(Prof.Get(o, "order"))).ToList();
            // (a one-time bundle's window starts here now: the first time Deals shows, as before Special offers)
            foreach (var o in shown.Where(o => Prof.Truthy(Prof.Get(o, "once")) && Prof.Truthy(Prof.Get(o, "windowHours")) && !Prof.Truthy(Prof.Get(seen, Prof.Str(o["id"])))))
                if (_seenSent.Add(Prof.Str(o["id"]))) OnSeenOffer?.Invoke(Prof.Str(o["id"]), now);
            var first = shown.Where(o => Prof.Num(Prof.Get(o, "order")) < 0).ToList();
            var rest = shown.Where(o => Prof.Num(Prof.Get(o, "order")) >= 0).ToList();
            // the row's parts, built one a frame: (kind, offer, index). A bundle's index is its place among the bundles
            // (0 the first), as it was in Special offers' row: its pieces' ids, its heaps' mix and its shine's delay stay
            // what they were (by its place in the whole row they'd follow the gem jar: 1, 2, 3)
            var parts = new List<(string kind, IDictionary<string, object> o, int i)>();
            int nb = 0;
            foreach (var o in first) parts.Add(("offer", o, Prof.Str(o["kind"]) == "bundle" ? nb++ : 0));
            parts.Add(("streak", null, 0));
            foreach (var o in rest) parts.Add(("offer", o, Prof.Str(o["kind"]) == "bundle" ? nb++ : 0));
            if (adsFree && shown.Any(o => Prof.Str(o["kind"]) == "noads")) parts.Add(("owned", null, 0));
            int total = first.Count + 1 + rest.Count;
            int builtN = Math.Min(_shown, total);
            // widths: a column 330; gap 18; padding 24 each side
            var widths = new List<float>();
            int count = 0;
            var built = new List<(string kind, IDictionary<string, object> o, int i)>();
            foreach (var p in parts)
            {
                if (p.kind != "owned") { if (count >= builtN) break; count++; }
                if (p.kind == "offer" && Prof.Str(p.o["kind"]) == "noads" && adsFree) continue;
                built.Add(p);
                widths.Add(COL_W);
            }
            float content = 48 + widths.Sum() + 18 * Math.Max(0, widths.Count - 1);
            float viewW = SW;
            _scrollMax = Math.Max(0, content - viewW);
            _scrollX = Math.Min(_scrollX, _scrollMax);
            float x0 = Math.Max(0, (viewW - content) / 2) + 24 - _scrollX;
            // the row: from the tabs to the bottom, room over it for the tags (11 up) and under it for the frames' lip (10)
            float y = 118.5f;
            float x = x0;
            for (int k = 0; k < built.Count; k++)
            {
                var p = built[k];
                float w = widths[k];
                if (_jarFind && p.kind == "offer" && Prof.Str(p.o["kind"]) == "jar") ScrollDeals(x + _scrollX - (SW - w) / 2);
                if (x + w > -20 && x < SW + 20)
                {
                    if (p.kind == "streak") Streak(list, x, y);
                    else if (p.kind == "owned") NoAdsOwned(list, x, y);
                    else
                    {
                        var kind = Prof.Str(p.o["kind"]);
                        if (kind == "noads") NoAds(list, p.o, x, y);
                        else if (kind == "jar") Jar(list, p.o, x, y);
                        else if (kind == "bundle") Bundle(list, p.o, p.i, x, y, Prof.Num(Prof.Get(seen, Prof.Str(p.o["id"])), TabAtMs));
                        else if (kind == "pass") PassCard(list, pass, x, y, now, passEnds);
                    }
                }
                x += w + 18;
            }
        }

        // offers whose store products came after the others' (2026-12-26): no card before the store has them
        static bool LaterOffer(string id) => id == "collector_fruit" || id == "collector_pet";

        readonly HashSet<string> _seenSent = new HashSet<string>();
        /// <summary>When the tab was built (its clock time): `seen[id] || now` until the profile has the offer's first
        /// sight (DealsTab's `now`, its render's), and when its Countdowns started ticking.</summary>
        double TabAtMs => NowMs - (_t.Now - _tabAt);
        /// <summary>Countdown's `now`: its clock, moved on a second at a time from when it was built (setInterval 1000).</summary>
        double CountdownNow => TabAtMs + Math.Floor((NowMs - TabAtMs) / 1000) * 1000;

        static double PassEnds(IDictionary<string, object> pass)
        {
            var e = Prof.Str(Prof.Get(pass, "ends"));
            if (e == null) return 0;
            return (DateTime.Parse(e, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.AdjustToUniversal | System.Globalization.DateTimeStyles.AssumeUniversal) - new DateTime(1970, 1, 1)).TotalMilliseconds;
        }

        // (Special offers' "No special offers right now." went with its tab, 2026-12-08: Deals always has the streak)

        /// <summary>A card's rays turning and shine sweeping, clipped to it (a piece of its own: it changes every frame).</summary>
        void Fx(List<ScreenPiece> list, string id, float x, float y, Frame pad, double raysMs, float raysOp, string raysColor, double shineMs, double shineDelay, float strength, bool rays = true)
        {
            var s = new UiSvg(COL_W, COL_H);
            var clip = ClipTo(s, pad);
            s.Open($"clip-path=\"url(#{clip})\"");
            if (rays) Rays(s, pad.X - 150, pad.Y - 150, 340, raysColor, raysOp, 360 * Spin(id + "-rays", raysMs));
            Sweep(s, pad, Spin(id + "-shine", shineMs, shineDelay, Easing.Bezier(0.42, 0, 0.58, 1)), strength);
            s.Close();
            list.Add(Piece(id + "-fx", s, x, y, 1, null, 0));
        }

        // ---- bundles --------------------------------------------------------------------------------------------------------
        static readonly Dictionary<string, (string[] bg, string rim, string glow)> STYLES = new Dictionary<string, (string[], string, string)>
        {
            ["green"] = (new[] { "#b9f7c9", "#4fd47a", "#1f9a48" }, "#17652f", "#eaffd8"),
            ["blue"] = (new[] { "#bfe4ff", "#5aa2ff", "#2f5fd0" }, "#1f3f9a", "#e3f2ff"),
            ["pink"] = (new[] { "#ffd0b8", "#ff6a3d", "#c8361a" }, "#7a1e0c", "#fff0e6"),
            ["gold"] = (new[] { "#fff3b0", "#ffc933", "#f08c00" }, "#a04a00", "#fffbe0"),
        };

        void Bundle(List<ScreenPiece> list, IDictionary<string, object> o, int index, float x, float y, double seenAt)
        {
            // (its scene: ShopScenes.cs; the plain card below is an offer's that has none)
            var scene = SceneFor(o);
            if (scene != null) { SceneBundle(list, scene, o, x, y, seenAt); return; }
            var look = STYLES.TryGetValue(Prof.Str(Prof.Get(o, "style")) ?? "", out var lk) ? lk : STYLES["pink"];
            var chests = (Prof.List(Prof.Get(o, "chests")) ?? new List<object>()).Select(c => (string)c).ToList();
            double gems = Prof.Num(Prof.Get(o, "gems")), coins = Prof.Num(Prof.Get(o, "coins"));
            string tag = Prof.Str(Prof.Get(o, "tag"));
            double timer = Prof.Truthy(Prof.Get(o, "once")) && Prof.Truthy(Prof.Get(o, "windowHours")) ? seenAt + Prof.Num(Prof.Get(o, "windowHours")) * 3600e3 : 0;
            var off = (Prof.Str(Prof.Get(o, "off")) ?? "").Split(' ');
            var hot = ShopData.Lineup(_day, _hidden);
            var nameT = T(Kit.Display, 23, "#ffffff", 0, 27, Outline3(look.rim, 2.5f));
            var timerT = T(Black, 10.5f, look.rim);
            var podT = T(Kit.Display, 15, "#000");
            var plusT = T(Kit.Display, 20, "#ffffff", 0, 0, new[] { new Shadow("rgba(40,0,70,0.45)", 0, 1.5f, 1) });
            string name = Prof.Str(Prof.Get(o, "name")) ?? "";
            string timerText = timer > 0 ? "One time only · " + ShopData.Hms(timer - CountdownNow) : null;
            // the gems and the coins as mountains (`rows`; 2026-11-16, the user: "add mountains of golds and gems" to the special
            // offers), the chest as its picture
            var podList = new List<(string id, string img, float iw, float ih, string amt, string ink, bool wide, int rows, int start, string twinkle)>();
            if (gems > 0) podList.Add(("gems", null, 0, 0, Prof.Fmt(gems), "#5a22c8", false, gems >= 2000 ? 4 : 3, index + 1, "#d9c4ff"));
            if (coins > 0) podList.Add(("coins", null, 0, 0, Prof.Fmt(coins), "#b86200", false, coins >= 20000 ? 4 : 3, index + 2, "#fff3a0"));
            if (chests.Count > 0)
            {
                string sz = ShopData.ShownSize(chests[0]);
                podList.Add(("chest", Chest(hot[0], sz + "-grow"), 76, 62, $"{(chests.Count > 1 ? $"{chests.Count}× " : "")}{ShopData.SIZE_NAME[ShopData.SizeI(sz)]} chest{(chests.Count > 1 ? "s" : "")}", "#45107a", true, 0, 0, null));
            }
            // the card's natural height (not stretched to the column); its layout and drawing kept while what they're
            // made from (the offer, its place, its countdown, today's group) stays the same
            string oid = Prof.Str(o["id"]);
            string bkey = $"{oid}|{index}|{timerText}|{hot[0]}";
            var f = Flex("bundle-" + index, bkey, () =>
            {
                var root = new FlexNode("card").Width(COL_W - 11).Padding(14).Gap(12);
                if (tag != null) root.Padding(YGEdge.Top, 20);
                var headN = root.Add(new FlexNode("head").Row().AlignItems(YGAlign.FlexStart).Padding(YGEdge.Right, 64).MinH(30));
                var hc = headN.Add(new FlexNode("headCol").Flex(1).MinW(0));
                hc.Add(FlexX.Txt("name", name, nameT));
                if (timerText != null) hc.Add(new FlexNode("timer").Row().AlignItems(YGAlign.Center).Gap(4).Margin(YGEdge.Top, 4).PadH(8).PadV(2).AlignSelf(YGAlign.FlexStart)).With(FlexX.Box("clock", 12, 12), FlexX.Txt("timerText", timerText, timerT));
                var pods = root.Add(new FlexNode("pods").Row().AlignItems(YGAlign.Center).Gap(2));
                for (int i = 0; i < podList.Count; i++)
                {
                    if (i > 0) pods.Add(FlexX.Txt("plus" + i, "+", plusT));
                    var p = podList[i];
                    var pn = pods.Add(new FlexNode("pod-" + p.id).Flex(p.wide ? 1.35f : 1).MinW(0).AlignItems(YGAlign.Center).Gap(2).Padding(YGEdge.Top, 6).Padding(YGEdge.Bottom, 7).PadH(3).Border(2));
                    // (podArtTall: a mountain's as tall as the chest pod's picture and two-line name, so the row doesn't grow)
                    pn.Add(new FlexNode("podArt-" + p.id).Height(p.rows > 0 ? 70 : 56).AlignSelf(YGAlign.Stretch));
                    pn.Add(FlexX.Para("podAmt-" + p.id, new TextFlow(p.amt, T(Kit.Display, 15, p.ink), 0.5f)));
                }
                root.Add(new FlexNode("btn").Height(50));
                root.Layout(COL_W - 11, float.NaN);
                return Frames(root);
            });
            float cardH = f["card"].H + 6 + 10.5f;
            var pad = CardPad(0, 0, COL_W, cardH);
            float ox = pad.X, oy = pad.Y;
            var mountains = new List<(string id, bool gems, int rows, int start, string twinkle, float cx, float bottom)>();
            foreach (var p in podList)
            {
                if (p.rows <= 0) continue;
                var af = f["podArt-" + p.id];
                mountains.Add((p.id, p.id == "gems", p.rows, p.start, p.twinkle, ox + af.X + af.W / 2, oy + af.Y + af.H));
            }
            float ty = 0;   // (the tag sits over the card's top edge)
            list.Add(_kept.Piece("bundle-" + index, bkey, () =>
            {
                var s = new UiSvg(COL_W, cardH);
                Card(s, 0, 0, COL_W, cardH, look.rim, look.bg, new[] { 0f, 0.5f, 1 }, 0.1f, 0, 0.9f, 1);
                var clip = ClipTo(s, pad);
                s.Open($"clip-path=\"url(#{clip})\"");
                s.Box(pad.Right + 60 - 220, pad.Y - 80, 220, 220, new BoxStyle { Radius = 110, Background = "rgba(255,255,255,0.14)" });
                s.Box(pad.X - 40, pad.Bottom + 70 - 160, 160, 160, new BoxStyle { Radius = 80, Background = "rgba(255,255,255,0.1)" });
                s.Close();
                s.Text(name, ox + f["name"].X, oy + f["name"].Y, nameT);
                if (timerText != null)
                {
                    var tf = f["timer"];
                    s.Box(ox + tf.X, oy + tf.Y, tf.W, tf.H, new BoxStyle { Radius = 999, Background = "#ffffff" });
                    var cf = f["clock"];
                    s.Drawing($"<circle cx=\"12\" cy=\"13\" r=\"9\" fill=\"none\" stroke=\"{look.rim}\" stroke-width=\"3\"/><path d=\"M12 8 V13 L15 15\" stroke=\"{look.rim}\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\"/>", ox + cf.X, oy + cf.Y, 12, 12, "0 0 24 24");
                    s.Text(timerText, ox + f["timerText"].X, oy + f["timerText"].Y, timerT);
                }
                for (int i = 0; i < podList.Count; i++)
                {
                    var p = podList[i];
                    if (i > 0) s.Text("+", ox + f["plus" + i].X, oy + f["plus" + i].Y, plusT);
                    var pf = f["pod-" + p.id];
                    s.Box(ox + pf.X, oy + pf.Y, pf.W, pf.H, new BoxStyle { Radius = 18, Background = "rgba(255,255,255,0.92)", BorderWidth = 2, BorderColor = "#ffffff" });
                    var af = f["podArt-" + p.id];
                    // the glow (a mountain's 90, its top 10 over the art's: centred on the 70 tall art all the same)
                    float gs = p.rows > 0 ? 90 : p.wide ? 96 : 70, acx = ox + af.X + af.W / 2, acy = oy + af.Y + af.H / 2;
                    var gid = s.NewId("pg");
                    s.Def($"<radialGradient id=\"{gid}\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff6c4\" stop-opacity=\"0.9\"/><stop offset=\"0.55\" stop-color=\"#fff6c4\" stop-opacity=\"0.36\"/><stop offset=\"1\" stop-color=\"#fff6c4\" stop-opacity=\"0\"/></radialGradient>");
                    s.Raw($"<circle cx=\"{F(acx)}\" cy=\"{F(acy)}\" r=\"{F(gs / 2)}\" fill=\"url(#{gid})\"/>");
                    if (p.rows <= 0) Contain(s, p.img, acx - p.iw / 2, acy - p.ih / 2, p.iw, p.ih);
                    var at = f["podAmt-" + p.id];
                    new TextFlow(p.amt, T(Kit.Display, 15, p.ink), 0.5f).Draw(s, ox + at.X, oy + at.Y, at.W);
                }
                // the mountains, at the foot of their art, centred
                foreach (var m in mountains)
                {
                    var (mw, mh) = MountainSize(m.rows);
                    Mountain(s, m.gems, m.rows, m.start, m.cx - mw / 2, m.bottom - mh);
                }
                return s;
            }, x, y + ty, 1, null, 8));
            foreach (var m in mountains)
            {
                var (mw, mh) = MountainSize(m.rows);
                float mx = x + m.cx - mw / 2, my = y + ty + m.bottom - mh;
                float size = m.rows >= 4 ? 24 : 26, h = (float)Math.Round(size * 0.64), v = (float)Math.Round(size * 0.52);
                Twinkle(list, $"bundle-{index}-{m.id}-tw1", mx + mw / 2 + h * 0.7f, my - 4, 11, m.twinkle, 1.8, 0, 0, 0);
                Twinkle(list, $"bundle-{index}-{m.id}-tw2", mx + 1, my + v * (m.rows - 2), 8, "#ffffff", 2.4, 0.7, 0, 0);
            }
            Fx(list, "bundle-" + index, x, y + ty, pad, 0, 0, "#ffffff", 3600, index * 500, 0.35f, false);
            var bf = f["btn"];
            string was = Prof.Str(Prof.Get(o, "was"));
            string price = PriceLabel("offer:" + Prof.Str(o["id"]));
            DealBtn(list, "bundle:" + Prof.Str(o["id"]), new Frame(x + ox + bf.X, y + ty + oy + bf.Y, bf.W, bf.H), 18, false, (b, w, h) =>
            {
                var lt = BtnLabel(GREEN_RIM, 22);
                var wt = T(Black, 13, "#1d6a3a");
                float rw = (was != null ? W(was, wt) + 8 : 0) + W(price, lt), bx = (w - rw) / 2;
                if (was != null) { Strike(b, was, bx, (h - LH(wt)) / 2, wt); bx += W(was, wt) + 8; }
                b.Text(price, bx, (h - LH(lt)) / 2, lt);
            }, was + "|" + price);
            if (tag != null)
            {
                var tt = T(Black, 11, "#7a3d00", 0.8f);
                string text = $"★ {tag} ★";
                float tw = W(text, tt) + 24 + 2 * Bw(2.5f), th = LH(tt) + 6 + 2 * Bw(2.5f);
                list.Add(_kept.Piece("tag-" + index, text, () =>
                {
                    var tg = new UiSvg(tw, th);
                    tg.Box(0, 0, tw, th, new BoxStyle { Radius = 999, Gradient = new[] { "#ffe14d", "#ffb000" }, BorderWidth = Bw(2.5f), BorderColor = "#ffffff" });
                    tg.Text(text, 12 + Bw(2.5f), 3 + Bw(2.5f), tt);
                    return tg;
                }, x + (COL_W - tw) / 2, y + ty - 12, 1, null, 4));
            }
            if (off.Length > 0 && off[0] != "") Burst(list, "burst-" + index, x + COL_W + 8 - 74, y + ty - 14, 74, off[0], off.Length > 1 ? off[1] : null, new[] { "#fff36b", "#ffb000" }, "#a3001f");
        }

        // Mountain: a mountain of coins or gems, rows of pieces heaped into a peak, one more piece in each row down, every
        // piece a little turned (TILT), the rows above the base drooping at their ends so the heap is a rounded mound; the
        // front row drawn last (nearest). `start`: where the six coins or gems start mixing through the heap.
        static readonly float[] TILT = { -14, 9, -5, 12, -9, 4, 15, -11, 6, -3 };
        static (float w, float h) MountainSize(int rows)
        {
            float size = rows >= 4 ? 24 : 26, h = (float)Math.Round(size * 0.64), v = (float)Math.Round(size * 0.52);
            return ((rows - 1) * h + size, (rows - 1) * v + size + 4);
        }
        static void Mountain(UiSvg s, bool gems, int rows, int start, float x, float y)
        {
            float size = rows >= 4 ? 24 : 26, h = (float)Math.Round(size * 0.64), v = (float)Math.Round(size * 0.52);
            float w = MountainSize(rows).w;
            int n = 0;
            for (int r = 0; r < rows; r++)
                for (int c = 0; c <= r; c++)
                {
                    float ps = (float)Math.Round(size * (0.86 + 0.14 * r / Math.Max(1, rows - 1)));
                    float off = (c - r / 2f) / Math.Max(1, (rows - 1) / 2f);
                    float droop = r < rows - 1 ? off * off * v * 0.6f : 0;
                    float px = x + w / 2 + (c - r / 2f) * h - ps / 2, py = y + r * v + (size - ps) + droop;
                    s.Open($"transform=\"translate({F(px + ps / 2)} {F(py + ps / 2)}) rotate({F(TILT[n % TILT.Length])}) translate({F(-ps / 2)} {F(-ps / 2)})\"");
                    s.Image(gems ? Gem(start + n) : Coin(start + n), 0, 0, ps, ps);
                    s.Close();
                    n++;
                }
        }

        void Burst(List<ScreenPiece> list, string id, float x, float y, float size, string top, string bottom, string[] colors, string ink)
        {
            var svg = _kept.Markup(id, $"{size}|{top}|{bottom}|{colors[0]}|{colors[1]}|{ink}", () => BurstSvg(size, top, bottom, colors, ink));
            double t = Swing(id, 1100, 1100);
            var m = Affine.Translate(x, y) * About(size, size, Affine.Rotate(-10 + 18 * t) * Affine.ScaleBy(1 + 0.06 * t, 1 + 0.06 * t));
            list.Add(new ScreenPiece { Id = id, Svg = svg, W = size, H = size, Margin = 6, Transform = m });
        }

        static string BurstSvg(float size, string top, string bottom, string[] colors, string ink)
        {
            var pts = new List<string>();
            for (int i = 0; i < 28; i++)
            {
                double r = i % 2 == 1 ? 0.8 : 1, a = Math.PI * i / 14;
                pts.Add($"{(50 + 48 * r * Math.Sin(a)).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)},{(50 - 48 * r * Math.Cos(a)).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)}");
            }
            string d = "M" + string.Join(" L", pts) + " Z";
            var s = new UiSvg(size, size);
            var gid = s.NewId("bf");
            s.Def($"<radialGradient id=\"{gid}\" cx=\"40%\" cy=\"35%\" r=\"70%\"><stop offset=\"0\" stop-color=\"{colors[0]}\"/><stop offset=\"1\" stop-color=\"{colors[1]}\"/></radialGradient>");
            s.Drawing($"<path d=\"{d}\" fill=\"{ink}\" transform=\"translate(0 4)\"/><path d=\"{d}\" fill=\"#ffffff\"/><path d=\"{d}\" fill=\"url(#{gid})\" transform=\"translate(50 50) scale(0.88) translate(-50 -50)\"/>", 0, 0, size, size, "0 0 100 100");
            float k = size / 100;
            float fs = top != null && top.Length > 3 ? 23 : 28;
            s.Glyphs(top, 50 * k - W(top, T(Black, fs * k, ink)) / 2, (bottom != null ? 50 : 60) * k, Black, fs * k, 0, ink);
            if (bottom != null) s.Glyphs(bottom, 50 * k - W(bottom, T(Black, 16 * k, ink)) / 2, 70 * k, Black, 16 * k, 0, ink);
            return s.Markup;
        }

        void NoAdsOwned(List<ScreenPiece> list, float x, float y)
        {
            list.Add(_kept.Piece("noads-owned", "", () =>
            {
                var t1 = T(Kit.Display, 16, "#17803a"); var t2 = T(Body, 11.5f, "#6a4a9a");
                // (owned: padding 12 and a 2 border round the row; at the top of its column, as every card)
                float h = Math.Max(26, LH(t1) + LH(t2)) + 28;
                var s = new UiSvg(COL_W, h);
                s.Box(0, 0, COL_W, h, new BoxStyle { Radius = 20, Background = "rgba(255,255,255,0.88)", BorderWidth = 2, BorderColor = "#ffffff" });
                Check(s, 14, (h - 26) / 2, 26);
                float ty = (h - LH(t1) - LH(t2)) / 2;
                s.Text("Ads are off", 14 + 26 + 10, ty, t1);
                s.Text("Thanks for supporting the squad!", 14 + 26 + 10, ty + LH(t1), t2);
                return s;
            }, x, y, 1, null, 4));
        }

        void PassCard(List<ScreenPiece> list, IDictionary<string, object> pass, float x, float y, double now, double ends)
        {
            // (the default pass ended on 2026-10-31: it shows only for a config/offers pass still running; drawn plainly)
            var nodes = Prof.List(pass["nodes"]).Select(Prof.Map).ToList();
            string season = Prof.Str(Prof.Get(pass, "season"));
            double xp = Prof.Num(Prof.Get(_profile, "passXp"));
            bool prem = Prof.Truthy(Prof.Get(Prof.Map(Prof.Get(_profile, "passPrem")), season));
            var got = Prof.Map(Prof.Get(Prof.Map(Prof.Get(_profile, "passGot")), season));
            double max = Prof.Num(nodes[nodes.Count - 1]["xp"]); if (max == 0) max = 1;
            var s = new UiSvg(COL_W, COL_H);
            var pad = Card(s, 0, 0, COL_W, COL_H, "#2a0a4a", new[] { "#4a1a7a", "#6a22b0", "#c2410c" }, new[] { 0f, 0.55f, 1 }, 0, 0, 1, 1);
            var st = T(Black, 9.5f, "#ffc27a", 1);
            s.Image("Shop/img/crown", pad.X + 14, pad.Y + 14, 40, 34, "xMidYMid meet");
            s.Text(((Prof.Str(Prof.Get(pass, "name")) ?? "Season pass").ToUpperInvariant()), pad.X + 60, pad.Y + 12, st);
            s.Text("Season pass", pad.X + 60, pad.Y + 12 + LH(st), T(Kit.Display, 23, "#ffffff", 0, 27, Outline3("#2a0a4a", 2.5f)));
            if (ends > 0)
            {
                int days = (int)Math.Max(0, Math.Ceiling((ends - now) / 864e5));
                var lt = T(Black, 9.5f, "#ffffff", 0.5f); string l = $"{days} DAY{(days == 1 ? "" : "S")} LEFT";
                float lw = W(l, lt) + 20;
                s.Box(pad.Right - 14 - lw, pad.Y + 18, lw, LH(lt) + 10, new BoxStyle { Radius = 999, Background = "#ff8a3d", BorderWidth = 2, BorderColor = "#ffffff" });
                s.Text(l, pad.Right - 14 - lw + 10, pad.Y + 23, lt);
            }
            float by = pad.Y + 62, bw = pad.W - 28;
            Bar(s, pad.X + 14, by, bw, 22, (float)Math.Max(3, Math.Min(100, Math.Round(xp / max * 100))), "rgba(0,0,0,0.3)", 2.5f, "#ffffff", 11, new[] { "#ffd84a", "#ff8a3d", "#ff5cc6" });
            TxtC(s, $"{Prof.Fmt(xp)} / {Prof.Fmt(max)} PASS XP", pad.X + pad.W / 2, by + 3, T(Kit.Display, 12, "#ffffff", 0, 0, new[] { new Shadow("#2a0a4a", 0, 1.2f, 1) }));
            float nx = pad.X + 14, ny = by + 34;
            for (int i = 0; i < nodes.Count && nx < pad.Right; i++)
            {
                var r = nodes[i];
                bool claimed = Prof.Truthy(Prof.Get(got, i.ToString())), reach = xp >= Prof.Num(r["xp"]), lockd = Prof.Truthy(Prof.Get(r, "prem")) && !prem, can = reach && !claimed && !lockd;
                bool nodeHeld = _pressed == "pass:" + i;
                if (nodeHeld) s.Open(ShrinkAttr(nx + 39, ny + 43.5));   // (held: the node shrinks to 92 %)
                s.Box(nx, ny, 78, 87, new BoxStyle { Radius = 20, Background = can ? "#b86200" : Prof.Truthy(Prof.Get(r, "prem")) ? "#c47a00" : "#6a3aa8" });
                s.Box(nx + 2, ny + 2, 74, 80, new BoxStyle { Radius = 18, Gradient = can ? new[] { "#fff6c4", "#ffd84a" } : Prof.Truthy(Prof.Get(r, "prem")) ? new[] { "#fff3d0", "#ffd98a" } : new[] { "#f6efff", "#dcc6ff" }, BorderWidth = Bw(2.5f), BorderColor = "#ffffff", Opacity = claimed ? 0.55f : 1 });
                TxtC(s, RewardText(r), nx + 39, ny + 60, T(Kit.Display, 12.5f, Prof.Truthy(Prof.Get(r, "prem")) ? "#7a3d00" : "#45107a"));
                if (nodeHeld) s.Close();
                _hits.Add("pass:" + i, x + nx, y + ny, 78, 87);
                nx += 88;
            }
            list.Add(Piece("pass", s, x, y, 1, null, 8));
        }

        // ---- Gems ----------------------------------------------------------------------------------------------------------
        static readonly (string[] bg, string rim, string glow)[] PACK_LOOK =
        {
            (new[] { "#f0f9ff", "#c7e9ff" }, "#2f7fd6", "#ffffff"), (new[] { "#ecfffb", "#b6f0e6" }, "#14917e", "#ffffff"), (new[] { "#fff3ea", "#ffd0b0" }, "#d0561c", "#ffffff"),
            (new[] { "#ecfff5", "#b3f0d2" }, "#16a86a", "#ffffff"), (new[] { "#fffbe6", "#ffdc8a" }, "#c46a00", "#fff6c4"), (new[] { "#fff6e2", "#ffe0a8", "#ffc98a" }, "#a04a00", "#fff6c4"),
        };
        // A pack's heap of gems, back to front: (centre from the pack's middle, bottom raised over the pile's foot, size,
        // turn). Up to three in front, two over them, one on top, all inside the card's 109 (2026-12-05, the user: the
        // bigger packs' side gems were cut off: the design's row of up to five 43-55 wide gems ran past the card).
        // A pack shows max(its `icons`, its place + 1): 1, 2, 3, 4, 5, 6 for the default packs.
        static readonly (float dx, float up, float size, float rot)[] FRONT3 = { (-29, 0, 42, -10), (29, 0, 42, 10), (0, 3, 47, 0) };
        static readonly (float dx, float up, float size, float rot)[][] HEAP =
        {
            new[] { (0f, 3f, 56f, 0f) },
            new[] { (-18f, 2f, 47f, -8f), (18f, 2f, 47f, 8f) },
            FRONT3,
            new[] { (0f, 21f, 42f, 0f) }.Concat(FRONT3).ToArray(),
            new[] { (-15f, 19f, 40f, -6f), (15f, 19f, 40f, 6f) }.Concat(FRONT3).ToArray(),
            new[] { (0f, 36f, 36f, 0f), (-15f, 19f, 40f, -6f), (15f, 19f, 40f, 6f) }.Concat(FRONT3).ToArray(),
        };
        // which gems (ShopArt.Gem: 0 Mittens, 1 Dunkie, 2 Prickle, 3 Frybo, 4 Waffles, 5 Boba, 6 Biscuit, 7 Scoop) in each
        // place of the heap, back to front: chosen, not cycled, so Dunkie (a ring when half hidden) is only ever in front
        static readonly int[][] HEAP_GEMS =
        {
            new[] { 0 }, new[] { 1, 4 }, new[] { 2, 5, 0 }, new[] { 6, 3, 7, 1 }, new[] { 5, 4, 2, 7, 0 }, new[] { 7, 6, 5, 2, 3, 4 },
        };
        // Jinni peeking out from behind the top gem (the last pack's Easter egg)
        static readonly (float dx, float up, float size, float rot) EGG = (21, 38, 30, 16);

        void Gems(List<ScreenPiece> list)
        {
            var packs = ShopData.Packs(_offers);
            var first = Prof.Map(Prof.Get(_profile, "gemFirst"));
            bool anyDouble = packs.Any(p => !Prof.Truthy(Prof.Get(first, Prof.Str(p["product"]))));
            int packsShown = Math.Min(_shown, packs.Count);
            float y = 108 + 2 + 16;
            if (anyDouble)
            {
                var (rsvg, rw, rh) = _kept.Get("gem-ribbon", "", () =>
                {
                    var a = T(Kit.Display, 15, "#e0123f"); var b = T(Black, 11.5f, "#7a3a00");
                    string t2 = "FIRST BUY BONUS · every pack gives double gems the first time you buy it";
                    float w0 = 14 + W("2X", a) + 8 + W(t2, b) + 14 + 4;
                    var s = new UiSvg(w0, 26);
                    s.Box(0, 0, w0, 26, new BoxStyle { Radius = 999, Gradient = new[] { "#fffbe0", "#ffe27a", "#ffb000" }, GradientAngle = 90, BorderWidth = 2, BorderColor = "#a04a00" });
                    s.Text("2X", 16, (26 - LH(a)) / 2, a);
                    s.Text(t2, 16 + W("2X", a) + 8, (26 - LH(b)) / 2, b);
                    return s;
                });
                list.Add(Piece("gem-ribbon", rsvg, rw, rh, (SW - rw) / 2, y, 1, null, 4));
                y += 26 + 10;
            }
            // the packs: a row (paddingTop 10), bottoms aligned (alignItems flex-end)
            var packH = new List<float>();
            var packSvgs = new List<string>();
            for (int pi = 0; pi < packsShown; pi++) { var (s, h) = PackKept(packs[pi], pi, !Prof.Truthy(Prof.Get(first, Prof.Str(packs[pi]["product"]))), pi == packs.Count - 1); packSvgs.Add(s); packH.Add(h); }
            int n = packs.Count;
            float rowW = n * 120 + (n - 1) * 10, x0 = (SW - rowW) / 2, rowH = packH.Count > 0 ? packH.Max() : 0;
            float py = y + 10;
            for (int pi = 0; pi < packSvgs.Count; pi++)
            {
                float px = x0 + pi * 130, ty = py + rowH - packH[pi];
                list.Add(Piece("pack-" + pi, packSvgs[pi], 120, packH[pi], px, ty, 1, Shrink(_pressed == "pack:" + pi, 120 / 2f, packH[pi] / 2), 16));
                var p = packs[pi];
                _hits.Add("pack:" + pi, px, ty, 120, packH[pi]);
            }
        }

        // ---- Coins ---------------------------------------------------------------------------------------------------------
        // the gem → coin swaps, a card each (2026-12-25, the user: "give them a section of their own in the shop not under
        // them", "also give it the images"): the gem packs' card, bigger, with a heap of the game's coins and its price in
        // gems. Nothing on the page moves: each card is drawn once.
        const float COIN_W = 190, COIN_GAP = 16, COIN_PILE = 88;
        static readonly (string name, string[] bg, string rim)[] COIN_LOOK =
        {
            ("HANDFUL", new[] { "#fff8ec", "#ffdfb4" }, "#c46a1c"), ("SACK", new[] { "#ecfff5", "#b3f0d2" }, "#16a86a"), ("TREASURE", new[] { "#f6efff", "#d9c4ff" }, "#6a3aa8"),
        };
        // each card's heap, back to front, as HEAP's: (centre from the card's middle, bottom raised over the pile's foot,
        // size, turn, which coin: ShopArt.Coin, 0 Mittens … 5 the jellyfish)
        static readonly (float dx, float up, float size, float rot, int coin)[][] COIN_HEAP =
        {
            new[] { (-27f, 2f, 58f, -10f, 2), (27f, 4f, 62f, 8f, 0) },
            new[] { (-23f, 32f, 50f, -8f, 5), (23f, 32f, 50f, 8f, 4), (-48f, 0f, 52f, -10f, 3), (48f, 0f, 52f, 10f, 2), (0f, 3f, 60f, 0f, 1) },
            new[] { (0f, 46f, 42f, 0f, 3), (-32f, 34f, 44f, -10f, 2), (32f, 34f, 44f, 10f, 5), (-61f, 0f, 42f, -14f, 4), (61f, 0f, 42f, 14f, 1), (-35f, 1f, 52f, -6f, 1), (35f, 1f, 52f, 6f, 4), (0f, 4f, 60f, 0f, 0) },
        };

        void Coins(List<ScreenPiece> list)
        {
            PageHead(list, "coins-head", 108 + 2, null, null, "Swap gems for coins", null, HeadTimer, false);
            int n = ShopData.Swaps.Count;
            float x0 = (SW - (n * COIN_W + (n - 1) * COIN_GAP)) / 2, y = 108 + 2 + 32 + 16;
            for (int i = 0; i < Math.Min(_shown, n); i++)
            {
                int at = i;
                var (svg, _, h) = _kept.Get("swap-" + i, "", () => CoinCard(at));
                float x = x0 + i * (COIN_W + COIN_GAP);
                list.Add(Piece("swap-" + i, svg, COIN_W, h, x, y, 1, Shrink(_pressed == "swap:" + i, COIN_W / 2, h / 2), 16));
                _hits.Add("swap:" + i, x, y, COIN_W, h);
            }
        }

        static UiSvg CoinCard(int i)
        {
            var (coins, gems) = ShopData.Swaps[i];
            var look = COIN_LOOK[Math.Min(i, COIN_LOOK.Length - 1)];
            var amtT = T(Kit.Display, 28, "#ffffff", 0, 33, Outline3(look.rim, 2.5f));
            var nameT = T(Black, 11, look.rim, 1);
            // paddingTop 16, the pile, 4, the amount, the name, 6, the price 40, paddingBottom 10
            float faceH = 16 + COIN_PILE + 4 + LH(amtT) + LH(nameT) + 6 + 40 + 10, h = faceH + 2.5f + 7, mid = COIN_W / 2;
            var s = new UiSvg(COIN_W, h);
            s.Box(0, 0, COIN_W, h, new BoxStyle { Radius = 28, Background = look.rim });
            s.Box(2.5f, 2.5f, COIN_W - 5, faceH, new BoxStyle { Radius = 25.5f, Gradient = look.bg, BorderWidth = 3, BorderColor = "#ffffff" });
            float cy = 2.5f + 16;
            var gid = s.NewId("cg");
            s.Def($"<radialGradient id=\"{gid}\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.95\"/><stop offset=\"0.55\" stop-color=\"#ffffff\" stop-opacity=\"0.4\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></radialGradient>");
            s.Raw($"<ellipse cx=\"{F(mid)}\" cy=\"{F(cy + COIN_PILE / 2)}\" rx=\"86\" ry=\"58\" fill=\"url(#{gid})\"/>");
            foreach (var c in COIN_HEAP[Math.Min(i, COIN_HEAP.Length - 1)])
            {
                s.Open($"transform=\"translate({F(mid + c.dx)} {F(cy + COIN_PILE - c.up - c.size / 2)}) rotate({F(c.rot)})\"");
                s.Image(Coin(c.coin), -c.size / 2, -c.size / 2, c.size, c.size);
                s.Close();
            }
            cy += COIN_PILE + 4;
            TxtC(s, Prof.Fmt(coins), mid, cy, amtT); cy += LH(amtT);
            TxtC(s, look.name, mid, cy, nameT); cy += LH(nameT) + 6;
            // the price: a gem and how many, on the packs' gold plaque
            Plaque(s, 14, cy, COIN_W - 28, 38, "gold", 15);
            string price = Prof.Fmt(gems);
            var (pw, ph) = LetteringSize(price, 19);
            float px = mid - (26 + 5 + pw) / 2;
            Contain(s, Gem(0), px, cy + 6, 26, 26);
            Lettering(s, price, "whiteB", 19, px + 31, cy + (38 - ph) / 2);
            // how many more coins a gem buys than on the first card
            var (c0, g0) = ShopData.Swaps[0];
            int more = (int)Math.Floor((coins / gems / (c0 / g0) - 1) * 100 + 1e-6);
            if (more > 0)
            {
                string tag = $"+{more}% COINS";
                var tt = T(Black, 10.5f, "#ffffff", 0.6f);
                float tw = W(tag, tt) + 26, th = LH(tt) + 8;
                s.Box(mid - tw / 2, -11, tw, th, new BoxStyle { Radius = 999, Gradient = i == ShopData.Swaps.Count - 1 ? new[] { "#7be884", "#26a94e" } : new[] { "#ffb347", "#ff7a1e" }, BorderWidth = 2, BorderColor = "#ffffff" });
                s.Text(tag, mid - tw / 2 + 13, -11 + 4, tt);
            }
            return s;
        }

        /// <summary>A pack's markup and height: kept while its double and its price stay the same, unless it turns its rays
        /// (a tagged pack: drawn every frame). `egg`: the last (dearest) pack, with Jinni hiding in its heap.</summary>
        (string, float) PackKept(IDictionary<string, object> p, int pi, bool dbl, bool egg)
        {
            if (Prof.Truthy(Prof.Get(p, "tag"))) { var (s, h) = Pack(p, pi, dbl, egg); return (s.Markup, h); }
            string key = ShopData.ProductKey(Prof.Str(p["product"]));
            var (svg, _, hh) = _kept.Get("pack-" + pi, $"{dbl}|{egg}|{(key != null ? PriceLabel(key) : "")}", () => Pack(p, pi, dbl, egg).Item1);
            return (svg, hh);
        }

        (UiSvg, float) Pack(IDictionary<string, object> p, int pi, bool dbl, bool egg)
        {
            var look = PACK_LOOK[Math.Min(pi, PACK_LOOK.Length - 1)];
            var heap = HEAP[Math.Min(HEAP.Length - 1, Math.Max(0, Math.Max((int)Prof.Num(Prof.Get(p, "icons"), pi + 1), pi + 1) - 1))];
            double gems = Prof.Num(p["gems"]);
            var amtT = T(Kit.Display, 21, "#ffffff", 0, 25, Outline3(look.rim, 2));
            var wasT = T(Black, 11, "#a898c8"); var nameT = T(Black, 10, look.rim, 1);
            string name = (Prof.Str(Prof.Get(p, "name")) ?? "").ToUpperInvariant();
            // pack: paddingTop 12, padH 7, paddingBottom 8; gap 2: pile 64, the amount, the name row, the button (marginTop 4, 32)
            float rowH = Math.Max(dbl ? LH(wasT) : 0, LH(nameT));
            float innerH = 12 + 64 + 2 + LH(amtT) + 2 + rowH + 2 + 4 + 32 + 8;
            float faceH = innerH + 6, h = faceH + 2.5f + 7;
            var s = new UiSvg(120, h);
            s.Box(0, 0, 120, h, new BoxStyle { Radius = 26, Background = look.rim });
            s.Box(2.5f, 2.5f, 115, faceH, new BoxStyle { Radius = 23.5f, Gradient = look.bg, BorderWidth = 3, BorderColor = "#ffffff" });
            var clip = s.NewId("pk");
            s.Def($"<clipPath id=\"{clip}\"><path d=\"{UiSvg.RRect(5.5f, 5.5f, 109, faceH - 6, new[] { 20.5f, 20.5f, 20.5f, 20.5f })}\"/></clipPath>");
            s.Open($"clip-path=\"url(#{clip})\"");
            float cy = 5.5f + 12;
            // RaysSpin 200 behind the pile (top -60), turning
            if (Prof.Truthy(Prof.Get(p, "tag"))) Rays(s, 60 - 100, 5.5f - 60, 200, "#ffffff", 0.55f, 360 * Spin("pack-rays-" + pi, 18000));
            // the glow and the pile
            var gid = s.NewId("pg");
            s.Def($"<radialGradient id=\"{gid}\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"{look.glow}\" stop-opacity=\"0.95\"/><stop offset=\"0.55\" stop-color=\"{look.glow}\" stop-opacity=\"0.38\"/><stop offset=\"1\" stop-color=\"{look.glow}\" stop-opacity=\"0\"/></radialGradient>");
            s.Raw($"<circle cx=\"60\" cy=\"{F(cy - 22 + 60)}\" r=\"60\" fill=\"url(#{gid})\"/>");
            void PileGem(string href, (float dx, float up, float size, float rot) g)
            {
                float gx = 60 + g.dx, gy = cy + 64 - g.up - g.size / 2;
                s.Open($"transform=\"translate({F(gx)} {F(gy)}) rotate({F(g.rot)})\"");
                s.Image(href, -g.size / 2, -g.size / 2, g.size, g.size);
                s.Close();
            }
            if (egg) PileGem(GemEgg, EGG);
            var which = HEAP_GEMS[Array.IndexOf(HEAP, heap)];
            for (int i = 0; i < heap.Length; i++) PileGem(Gem(which[i]), heap[i]);
            cy += 64 + 2;
            string amt = Prof.Fmt(dbl ? gems * 2 : gems);
            TxtC(s, amt, 60, cy, amtT);
            cy += LH(amtT) + 2;
            float rw = (dbl ? W(Prof.Fmt(gems), wasT) + 4 : 0) + W(name, nameT), rx = 60 - rw / 2;
            if (dbl) { Strike(s, Prof.Fmt(gems), rx, cy + (rowH - LH(wasT)) / 2, wasT); rx += W(Prof.Fmt(gems), wasT) + 4; }
            s.Text(name, rx, cy + (rowH - LH(nameT)) / 2, nameT);
            cy += rowH + 2 + 4;
            // the price (a royal gold plaque), radius 13
            Plaque(s, 5.5f + 7, cy, 109 - 14, 32, "gold", 13);
            string key = ShopData.ProductKey(Prof.Str(p["product"]));
            string price = key != null ? PriceLabel(key) : "";
            var lt = BtnLabel(GREEN_RIM, 15);
            TxtC(s, price, 60, cy + (32 - LH(lt)) / 2, lt);
            if (dbl)
            {
                var xt = T(Kit.Display, 13, "#ffffff");
                float xw = W("2X", xt) + 12 + 4, xh = LH(xt) + 4;
                s.Open($"transform=\"translate({F(5.5f + 8 + xw / 2)} {F(5.5f + 8 + xh / 2)}) rotate(-8) translate({F(-xw / 2)} {F(-xh / 2)})\"");
                s.Box(0, 0, xw, xh, new BoxStyle { Radius = 8, Background = "#e01e4a", BorderWidth = 2, BorderColor = "#ffffff" });
                s.Text("2X", 8, 2, xt);
                s.Close();
            }
            s.Close();
            string tag = Prof.Str(Prof.Get(p, "tag"));
            if (tag != null)
            {
                var tt = T(Black, 9.5f, "#ffffff", 0.6f);
                float tw = W(tag, tt) + 24, th = LH(tt) + 8;
                s.Box(60 - tw / 2, -11, tw, th, new BoxStyle { Radius = 999, Gradient = tag == "BEST VALUE" ? new[] { "#7be884", "#26a94e" } : new[] { "#ffb347", "#ff7a1e" }, BorderWidth = 2, BorderColor = "#ffffff" });
                s.Text(tag, 60 - tw / 2 + 12, -11 + 4, tt);
            }
            return (s, h);
        }

        bool TapDeals(string h)
        {
            if (h == "noads") { BuyProduct("removeAds"); return true; }
            if (h.StartsWith("jar-")) { TapJar(h); return true; }
            if (h.StartsWith("bundle:")) { BuyProduct("offer:" + h.Substring(7)); return true; }
            if (h.StartsWith("pack:"))
            {
                var p = ShopData.Packs(_offers)[int.Parse(h.Substring(5))];
                var key = ShopData.ProductKey(Prof.Str(p["product"]));
                if (key != null) BuyProduct(key);
                return true;
            }
            if (h.StartsWith("swap:")) { Swap(int.Parse(h.Substring(5))); return true; }
            if (h == "streak-claim") { ClaimReward("streakClaim", null); return true; }
            if (h.StartsWith("day:"))
            {
                var streak = ShopData.Streak(_offers);
                var (cnt, idx, doneToday) = StreakState(streak);
                int i = int.Parse(h.Substring(4));
                bool done = doneToday ? i <= idx : i < idx, today = !doneToday && i == idx;
                if (today) ClaimReward("streakClaim", null);
                else Flash(done ? "Already claimed" : $"Come back on day {i + 1}");
                return true;
            }
            if (h.StartsWith("pass:"))
            {
                int i = int.Parse(h.Substring(5));
                var pass = ShopData.Pass(_offers);
                var r = Prof.Map(Prof.List(pass["nodes"])[i]);
                string season = Prof.Str(Prof.Get(pass, "season"));
                bool claimed = Prof.Truthy(Prof.Get(Prof.Map(Prof.Get(Prof.Map(Prof.Get(_profile, "passGot")), season)), i.ToString()));
                if (claimed) return true;
                if (Prof.Num(Prof.Get(_profile, "passXp")) < Prof.Num(r["xp"])) { Flash($"Open more chests to reach {Prof.JsStr(Prof.Num(r["xp"]))} pass XP"); return true; }
                if (Prof.Truthy(Prof.Get(r, "prem")) && !Prof.Truthy(Prof.Get(Prof.Map(Prof.Get(_profile, "passPrem")), season))) { Flash("This reward needs the season pass"); return true; }
                ClaimReward("passClaim", new Dictionary<string, object> { ["i"] = (double)i });
                return true;
            }
            return false;
        }

        async void BuyProduct(string key)
        {
            if (key == "removeAds" && Prof.Truthy(Prof.Get(_profile, "adsFree"))) { Flash("Ads are already off"); return; }
            if (OnBuyProduct == null) { Flash("Purchases aren't in the Unity version yet"); return; }
            IDictionary<string, object> r;
            try { r = await OnBuyProduct(key); }
            catch (Exception e)
            {
                // (Backend.BillingException: its words for the player; a cancel says nothing)
                if (e.GetType().Name != "BillingException" || (string)e.GetType().GetField("Code")?.GetValue(e) != "cancelled") Flash(e.Message);
                return;
            }
            if (r == null) return;
            if (Prof.Truthy(Prof.Get(r, "pending"))) { Flash("Payment pending: it'll be added once Google Play clears it"); return; }
            if (Prof.Str(Prof.Get(r, "granted")) == "restored") { Flash("Restored your earlier purchase"); return; }
            string g = Prof.Str(Prof.Get(r, "granted"));
            if (g == "bundle")
            {
                var chests = (Prof.List(Prof.Get(r, "chests")) ?? new List<object>()).Select(Prof.Map).Where(c => c != null).ToList();
                if (chests.Count > 0) OnOpenChest?.Invoke(new ChestRequest { Group = Prof.Str(chests[0]["group"]), Size = Prof.Str(chests[0]["size"]), Rolled = chests });
            }
            else if (g == "pass") Flash("Season pass unlocked!");
        }

        async void Swap(int i)
        {
            var w = Wallet;
            var r = await Run("swap", new Dictionary<string, object> { ["i"] = (double)i }, _ => ShopData.Swaps[i].gems - w.gems);
            if (r != null) Flash($"+{Prof.Fmt(Prof.Num(Prof.Get(r, "coins")))} coins");
        }

        /// <summary>The streak's or a pass's claim: coins or gems (the pills count up as the profile brings them), or a chest
        /// (the smash).</summary>
        async void ClaimReward(string move, Dictionary<string, object> args)
        {
            var r = await Run(move, args);
            if (r == null) return;
            if (Prof.Str(Prof.Get(r, "kind")) != "chest") Audio.Snd.Play("coinShower");
            if (Prof.Str(Prof.Get(r, "kind")) == "chest")
            {
                var c = Prof.Map(Prof.Get(r, "chest"));
                if (c != null) OnOpenChest?.Invoke(new ChestRequest { Group = Prof.Str(c["group"]), Size = Prof.Str(c["size"]), Rolled = new List<IDictionary<string, object>> { c } });
            }
        }
    }

    /// <summary>Twinkle's ✦ as Chrome draws it (Resources/Shop/twinkle.json, tools/unity/export-shop.mjs): per size and
    /// colour, the picture (with its glow) and the glyph's box.</summary>
    public static class TwinkleArt
    {
        static Dictionary<string, (string href, float w, float h, float px, float py, float pw, float ph)> _all;
        public static (string href, float w, float h, float px, float py, float pw, float ph)? Of(float size, string color)
        {
            if (_all == null)
            {
                _all = new Dictionary<string, (string, float, float, float, float, float, float)>();
                var t = Roster.ReadText?.Invoke("Shop/twinkle");
                if (t != null)
                    foreach (var kv in Prof.Map(Backend.Json.Parse(t)))
                    {
                        var m = Prof.Map(kv.Value);
                        _all[kv.Key] = ("Shop/img/" + (string)m["file"], (float)Prof.Num(m["w"]), (float)Prof.Num(m["h"]), (float)Prof.Num(m["px"]), (float)Prof.Num(m["py"]), (float)Prof.Num(m["pw"]), (float)Prof.Num(m["ph"]));
                    }
            }
            return _all.TryGetValue(Prof.JsStr(size) + color, out var v) ? v : ((string, float, float, float, float, float, float)?)null;
        }
    }
}
