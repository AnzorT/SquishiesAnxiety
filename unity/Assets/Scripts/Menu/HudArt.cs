// The Main Menu's HUD parts that show the player's numbers, drawn from the Unity code so they can change: the coin and
// gem pills (webgame/app/menu.js + main-menu.js: the wood pill, its rim, stripes, shadows and the number with its
// outline; the pill grows with the number and the top row reflows from the right edge) and the level crest's number
// and XP ring (menu.js M.crest). Everything else of the HUD stays the exported pictures (tools/unity/export-menu.mjs:
// the pill's coin / gem picture, the crest without its number). Plain C#, no Unity: MenuView puts the SVGs on screen,
// tools/unity/auth-test checks them against the app's menu with the same numbers.
//
// Units: the HUD's own CSS px (the page scales the whole HUD by k = 384 / 393 on a phone held sideways); the SVGs are
// drawn at that scale so they come out in dp.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SquishSquad.Ui;

namespace SquishSquad.Menu
{
    /// <summary>What the HUD shows of the player (App.js gamePlayer: coins, wallet gems, xpView).</summary>
    public sealed class HudValues
    {
        public double Coins = 100, Gems = 600;
        public int Level = 1;
        public double Into, Need;
        public bool HasXp;              // a signed-in player's profile (the crest shows the XP ring)

        /// <summary>What the exported menu shows (the prototype's demo save, no XP): the offline / signed-out dev menu.</summary>
        public static HudValues Baked => new HudValues();

        public static double XpPerLevel = 100;   // config/levels' xpPerLevel (App/LevelsConfig; default: functions/squad.js DEFAULT_LEVELS)
        public const double StartGems = 600;    // functions/squad.js START.gems: a profile without `gems` yet

        public static double Num(object v) => v is double d && !double.IsNaN(d) && !double.IsInfinity(d) ? d : v is long l ? l : v is int i ? i : 0;

        public static double XpToNext(double L) => XpPerLevel * (Math.Max(1, Math.Floor(L)) + 1);
        public static double XpToReach(double L) => L <= 1 ? 0 : XpPerLevel * (L * (L + 1) - 2) / 2;

        /// <summary>src/playerXp.js pxpOf: `pxp`, or a profile from before player XP: its level's XP plus its Squishdoku XP.</summary>
        public static double PxpOf(IDictionary<string, object> p)
        {
            if (p != null && p.TryGetValue("pxp", out var x) && x is double d) return Math.Max(0, d);
            double level = p != null && p.TryGetValue("level", out var lv) && lv != null ? Num(lv) : 1;
            double sdk = 0;
            if (p != null && p.TryGetValue("sdk", out var s) && s is IDictionary<string, object> sm && sm.TryGetValue("xp", out var sx)) sdk = Num(sx);
            return XpToReach(Math.Max(1, Math.Floor(level))) + Math.Max(0, Math.Floor(sdk));
        }

        /// <summary>functions/squad.js playerLevel: { level, into, need }.</summary>
        public static (int level, double into, double need) PlayerLevel(double pxp)
        {
            double x = Math.Max(0, Math.Floor(double.IsNaN(pxp) || double.IsInfinity(pxp) ? 0 : pxp));
            double L = Math.Max(1, Math.Floor((Math.Sqrt(9 + 8 * x / XpPerLevel) - 1) / 2));
            while (L > 1 && XpToReach(L) > x) L--;
            while (XpToReach(L + 1) <= x) L++;
            return ((int)L, x - XpToReach(L), XpToNext(L));
        }

        public static HudValues FromProfile(IDictionary<string, object> p)
        {
            if (p == null) return Baked;
            var (lv, into, need) = PlayerLevel(PxpOf(p));
            p.TryGetValue("coins", out var c);
            p.TryGetValue("gems", out var g);
            var v = new HudValues { Coins = Num(c), Gems = g == null ? StartGems : Num(g), Level = lv, Into = into, Need = need, HasXp = true };
            return Shown != null ? Shown(p, v) : v;
        }

        /// <summary>What the wallet shows instead (App/Tutorial: 0 coins and 0 gems till the welcome gift is opened); null:
        /// as the profile has it.</summary>
        public static Func<IDictionary<string, object>, HudValues, HudValues> Shown;

        /// <summary>Number(n).toLocaleString('en-US'): 1,234,567 (up to 3 decimals).</summary>
        public static string Fmt(double n)
        {
            var s = Math.Round(n, 3).ToString("#,##0.###", CultureInfo.InvariantCulture);
            return s == "-0" ? "0" : s;
        }

        public bool SameAs(HudValues o) => o != null && o.Coins == Coins && o.Gems == Gems && o.Level == Level && o.Into == Into && o.Need == Need && o.HasXp == HasXp;
    }

    public static class HudArt
    {
        public const float K = 384f / 393f;      // the HUD's scale on a 384 dp tall screen (main-menu.js layout(): H / 393)
        const string Ink = "#6b4426";

        // ---- the pills (.mm-pill.mm-p.v-vel, REDESIGN_V8 wood) ------------------------------------------------------
        public const float PillH = 32, PillBorder = 2, PadL = 32, PadR = 14;
        public static readonly TextStyle PillText = new TextStyle
        {
            Font = "Fredoka_700Bold", Size = 14, LetterSpacing = 0.6f, Color = "#fff6e2",
            // .tx-w: text-shadow 0 1.6px 0, 1.2px 0 0, -1.2px 0 0, 0 -1.2px 0, 1px 1px 0, -1px 1px 0 (the ink)
            Shadows = new[] { new Shadow(Ink, 0, 1.6f, 0), new Shadow(Ink, 1.2f, 0, 0), new Shadow(Ink, -1.2f, 0, 0), new Shadow(Ink, 0, -1.2f, 0), new Shadow(Ink, 1, 1, 0), new Shadow(Ink, -1, 1, 0) },
        };

        /// <summary>A pill's width (HUD px) for this number.</summary>
        public static float PillWidth(string text) => PillBorder * 2 + PadL + PadR + UiSvg.BoxWidth(text, PillText);

        /// <summary>The top row's pills (HUD px, from the HUD's left; the HUD is `hudW` px wide): the gear RowEdge from the
        /// right, the daily challenges' and the trophy orbs (40 wide), then the gem pill and the coin pill, RowGap between
        /// each and the next (a pill's coin / gem picture counts: it reaches PillIconOut left of its pill). (The daily
        /// challenges' orb, the user, 2026-12-12: between the gear and the trophy. The edges and the even gaps, the user,
        /// 2026-12-19; it was .mm-top's right 30, gaps 7 plus their margins 10, 14, 26.)</summary>
        public static (float coinsX, float coinsW, float gemsX, float gemsW, float y) PillRow(float hudW, string coins, string gems)
        {
            float right = hudW - RowEdge - OrbD - RowGap - OrbD - RowGap - OrbD - RowGap;
            float gw = PillWidth(gems), cw = PillWidth(coins);
            float gx = right - gw, cx = gx - PillIconOut - RowGap - cw;
            return (cx, cw, gx, gw, 9 + (40 - PillH) / 2);
        }

        /// <summary>The top row (the user, 2026-12-19: "put the settings button more to the right side and the cribfluf
        /// button more to the left side top both, and then also move the rest so that the padding between each buttons are
        /// the same"): CRIBFLUF RowEdge from the left and the gear RowEdge from the right (were 22 and 30), and RowGap
        /// between every button and the next, the tabs' row and the pills and orbs' row alike (were 12 between the tabs,
        /// 17-21 between the orbs and pills). HUD px.</summary>
        public const float RowEdge = 12, RowGap = 14, PillIconOut = 14;

        static string F(double v) => UiSvg.F(v);

        /// <summary>The pill (its box, shadows reaching out round it) and its number, as SVG `w` x PillH HUD px drawn at
        /// `scale` (K: dp).</summary>
        public static UiSvg Pill(string text, float scale = K)
        {
            float w = PillWidth(text), h = PillH;
            var s = new UiSvg(w * scale, h * scale);
            s.Open($"transform=\"scale({F(scale)})\"");
            PillBox(s, w, h);
            PillNumber(s, text, h);
            s.Close();
            return s;
        }

        /// <summary>The pill without its number, `w` HUD px wide (PillWidth of the widest number it will show), drawn at
        /// `scale`: a counter that counts drawn once, its number over it (PillDigits; the Daily Spin's prize counting in).</summary>
        public static UiSvg PillBody(float w, float scale = K)
        {
            var s = new UiSvg(w * scale, PillH * scale);
            s.Open($"transform=\"scale({F(scale)})\"");
            PillBox(s, w, PillH);
            s.Close();
            return s;
        }

        /// <summary>The pill's number alone, where Pill draws it, in a `w` x PillH HUD px box drawn at `scale` (over a
        /// PillBody of the same width).</summary>
        public static UiSvg PillDigits(string text, float w, float scale = K)
        {
            var s = new UiSvg(w * scale, PillH * scale);
            s.Open($"transform=\"scale({F(scale)})\"");
            PillNumber(s, text, PillH);
            s.Close();
            return s;
        }

        /// <summary>The wood pill's box (.mm-p.tip.v-vel: its rim, panel, stripes, shadows), `w` x `h` HUD px at the
        /// group's own scale: the pills', and the intro's captions drawn in the app (MenuView.Intro TapCaption).</summary>
        public static void WoodPill(UiSvg s, float w, float h) => PillBox(s, w, h);

        static void PillBox(UiSvg s, float w, float h) =>
            Body(s, w, h, PillBorder, 999, 22, "rgba(107,68,38,0.09)",
                new[] { "#e6b47c", "#cf955a", "#b47a42" }, new[] { 0f, 0.55f, 1f },
                new[] { "#f8dcae", "#d9a066", "#a86e3a" }, new[] { 0f, 0.5f, 1f });

        static void PillNumber(UiSvg s, string text, float h) =>
            s.Text(text, PillBorder + PadL, PillBorder + (h - 2 * PillBorder - UiSvg.LineBox(PillText)) / 2, PillText);

        /// <summary>A .mm-p wood box: box-shadows (the ink ring and lip, a soft drop), the rim gradient in the border, the
        /// panel gradient and its stripes in the padding box, and the two inset shadows (a light top edge, a dark bottom).</summary>
        static void Body(UiSvg s, float w, float h, float bw, float radius, float stripe, string stripeColor, string[] panel, float[] panelStops, string[] rim, float[] rimStops)
        {
            float R = Math.Min(radius, Math.Min(w, h) / 2);
            float[] Rs(float r) => new[] { r, r, r, r };
            // outer shadows, the last listed at the bottom
            s.Box(0, 0, w, h, new BoxStyle
            {
                Radius = R,
                Shadows = new[] { new Shadow(Ink, 0, 0, 0, 1.6f), new Shadow(Ink, 0, 3, 0, 1.6f), new Shadow("rgba(20,0,50,0.38)", 0, 6, 12) },
            });
            // the rim: a gradient over the border box
            s.Box(0, 0, w, h, new BoxStyle { Radius = R, Gradient = rim, GradientStops = rimStops });
            // the panel and the stripes, in the padding box
            float px = bw, py = bw, pw = w - 2 * bw, ph = h - 2 * bw, pr = Math.Max(0, R - bw);
            s.Box(px, py, pw, ph, new BoxStyle { Radius = pr, Gradient = panel, GradientStops = panelStops });
            var clip = s.NewId("pc");
            s.Def($"<clipPath id=\"{clip}\"><path d=\"{UiSvg.RRect(px, py, pw, ph, Rs(pr))}\"/></clipPath>");
            var sb = new StringBuilder();
            for (float x = 0; x < pw; x += stripe) sb.Append($"M{F(px + x)} {F(py)}h2v{F(ph)}h-2Z");
            s.Raw($"<g clip-path=\"url(#{clip})\"><path d=\"{sb}\" fill=\"{stripeColor}\"/>");
            // inset shadows: inside the padding box, around it shifted by the offset
            string hole(float dx, float dy) => UiSvg.RRect(px + dx, py + dy, pw, ph, Rs(pr));
            string big = $"M{F(px - 50)} {F(py - 50)}H{F(px + pw + 50)}V{F(py + ph + 50)}H{F(px - 50)}Z";
            s.Raw($"<path fill-rule=\"evenodd\" d=\"{big} {hole(0, 1.5f)}\" fill=\"rgba(255,255,255,0.55)\"/>");
            var blur = s.NewId("ib");
            s.Def($"<filter id=\"{blur}\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"3\"/></filter>");
            s.Raw($"<path fill-rule=\"evenodd\" d=\"{big} {hole(0, -3)}\" fill=\"rgba(20,0,60,0.35)\" filter=\"url(#{blur})\"/></g>");
        }

        // ---- CRIBFLUF before it opens ------------------------------------------------------------------------------------
        static readonly TextStyle LockedName = new TextStyle { Font = "Fredoka_700Bold", Size = 11.5f, LetterSpacing = 0.5f, Color = "#cbb9a6" };
        static readonly TextStyle LockedLevel = new TextStyle { Font = "Fredoka_700Bold", Size = 10.5f, LetterSpacing = 0.3f, Color = "#ffd75e" };
        /// <summary>A tab that isn't open yet (2027-01-02, the user: "before they reach level 2, I want it to be locked. Make
        /// sure it's locked"; it was hidden): a dark wooden button the tab's size (`w` x `h` HUD px) with a padlock, its name
        /// and the level, drawn once.</summary>
        public static UiSvg LockedTab(string name, int level, float w, float h, float scale = K)
        {
            var s = new UiSvg(w * scale, h * scale);
            s.Open($"transform=\"scale({F(scale)})\"");
            Body(s, w, h, PillBorder, 999, 22, "rgba(20,10,4,0.16)",
                new[] { "#7d6350", "#634c3c", "#4c392c" }, new[] { 0f, 0.55f, 1f },
                new[] { "#a78d78", "#80654f", "#5a4434" }, new[] { 0f, 0.5f, 1f });
            string lv = Screens.Unlocks.Label(level);
            const float lockW = 16, gap = 6;
            float tw = Math.Max(UiSvg.BoxWidth(name, LockedName), UiSvg.BoxWidth(lv, LockedLevel)), x = (w - lockW - gap - tw) / 2;
            s.Raw(ParkLock.Padlock(x + lockW / 2, h / 2 + 1.5, lockW / 58.0));
            float lh = UiSvg.LineBox(LockedName), y = (h - 2 * lh * 0.84f) / 2 - lh * 0.06f;
            s.Text(name, x + lockW + gap, y, LockedName, tw, 0.5f);
            s.Text(lv, x + lockW + gap, y + lh * 0.84f, LockedLevel, tw, 0.5f);
            s.Close();
            return s;
        }

        // ---- the orb buttons (.mm-orb.mm-p, REDESIGN_V8 wood) ------------------------------------------------------------
        // 40 across: the ink ring and lip and the soft drop (the pills' box-shadows), the rim gradient in a 3 px border,
        // the knob radial-gradient(circle at 34% 28%, ...) in the padding box; its icon 26 x 26 in the middle (as the
        // exported trophy orb, hud/orb-trophy, measured: the same place to the pixel). Drawn here, not exported, for the
        // gear (the user, 2026-12-12: "alter the appearance of the settings icon i want it to fit the game textures + the
        // circle inside the widget wheel isn't exactly in the middle": the white line gear's hole sat 1 unit left of its
        // teeth, main-menu.js ICON.gear) and the daily challenges' orb (the user, 2026-12-12: "just like the achievements,
        // add an icon for daily challenges ... between the settings icon and the achievements").
        public const float OrbD = 40, OrbRim = 3, OrbIcon = 26;
        /// <summary>One orb to the next in the top row (40 and the row's gap), HUD px.</summary>
        public const float OrbPitch = OrbD + RowGap;
        /// <summary>How far the orb's picture reaches round its 40 x 40 box (the drop shadow: 6 down, 12 blur), HUD px.</summary>
        public const float OrbPad = 20;
        static readonly string[] OrbRimColors = { "#f8dcae", "#d9a066", "#a86e3a" };
        static readonly float[] OrbRimStops = { 0, 0.5f, 1 };
        static readonly (float off, string color)[] OrbKnob = { (0, "#fff6e2"), (0.07f, "#fff6e2"), (0.16f, "#f2cc94"), (0.38f, "#dba468"), (0.7f, "#b47a42"), (1, "#7f4c24") };

        /// <summary>An orb with `icon` (OrbIcons: an SVG in a 32 x 32 viewBox) in its middle, as SVG OrbD x OrbD HUD px
        /// drawn at `scale` (K: dp); its shadows reach OrbPad round it.</summary>
        public static UiSvg Orb(string icon, float scale = K)
        {
            var s = new UiSvg(OrbD * scale, OrbD * scale);
            s.Open($"transform=\"scale({F(scale)})\"");
            float R = OrbD / 2;
            s.Box(0, 0, OrbD, OrbD, new BoxStyle
            {
                Radius = R,
                Shadows = new[] { new Shadow(Ink, 0, 0, 0, 1.6f), new Shadow(Ink, 0, 3, 0, 1.6f), new Shadow("rgba(20,0,50,0.38)", 0, 6, 12) },
            });
            s.Box(0, 0, OrbD, OrbD, new BoxStyle { Radius = R, Gradient = OrbRimColors, GradientStops = OrbRimStops });
            // the knob: circle at 34% 28% of the padding box, to its farthest corner
            float pw = OrbD - 2 * OrbRim, gx = OrbRim + 0.34f * pw, gy = OrbRim + 0.28f * pw;
            double gr = Math.Sqrt(Math.Pow(0.66 * pw, 2) + Math.Pow(0.72 * pw, 2));
            var id = s.NewId("ok");
            var g = new StringBuilder($"<radialGradient id=\"{id}\" gradientUnits=\"userSpaceOnUse\" cx=\"{F(gx)}\" cy=\"{F(gy)}\" r=\"{F(gr)}\">");
            foreach (var (off, c) in OrbKnob) g.Append($"<stop offset=\"{F(off)}\" stop-color=\"{c}\"/>");
            s.Def(g.Append("</radialGradient>").ToString());
            s.Raw($"<circle cx=\"{F(R)}\" cy=\"{F(R)}\" r=\"{F(R - OrbRim)}\" fill=\"url(#{id})\"/>");
            float io = (OrbD - OrbIcon) / 2;
            s.Raw($"<g transform=\"translate({F(io)} {F(io)}) scale({F(OrbIcon / 32)})\">{icon}</g>");
            s.Close();
            return s;
        }

        /// <summary>The orbs' icons, each an SVG in a 32 x 32 viewBox in the trophy's style (menu.js M.trophy: the
        /// crest's gold, #6b4426 outlines 1.6-1.8 wide, a white shine; the trophy itself stays its exported picture).</summary>
        public static class OrbIcons
        {
            // the trophy's gold (menu.js M.trophy, the crest's)
            static string Gold(string id) => $"<linearGradient id=\"{id}\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fffbe0\"/><stop offset=\".4\" stop-color=\"#ffd85a\"/><stop offset=\".8\" stop-color=\"#f0a21c\"/><stop offset=\"1\" stop-color=\"#b8640a\"/></linearGradient>";

            /// <summary>A gold gear, its hub and hole exactly in its middle (16, 16): eight teeth, the trophy's gold and
            /// outline, a wood hole with an ink rim, the shine on its upper left.</summary>
            public static string Gear(string id)
            {
                // the outline: each tooth a trapezoid from the root circle (r0) to the tip (r1), the gaps along r0
                const int N = 8;
                const double c = 16, r0 = 9.9, r1 = 13.6, root = 13.5, tip = 8.5;   // (half-widths of a tooth, degrees)
                (double, double) P(double r, double deg) { double a = deg * Math.PI / 180; return (c + r * Math.Sin(a), c - r * Math.Cos(a)); }
                var d = new StringBuilder();
                for (int i = 0; i < N; i++)
                {
                    double a = i * 360.0 / N;
                    var (x0, y0) = P(r0, a - root); var (x1, y1) = P(r1, a - tip); var (x2, y2) = P(r1, a + tip); var (x3, y3) = P(r0, a + root);
                    var (x4, y4) = P(r0, a + 360.0 / N - root);
                    d.Append(i == 0 ? $"M{F(x0)} {F(y0)}" : "").Append($"L{F(x1)} {F(y1)}A{F(r1)} {F(r1)} 0 0 1 {F(x2)} {F(y2)}L{F(x3)} {F(y3)}A{F(r0)} {F(r0)} 0 0 1 {F(x4)} {F(y4)}");
                }
                d.Append('Z');
                string gear = d.ToString();
                return $"<defs>{Gold(id)}<radialGradient id=\"{id}h\" cx=\"0.4\" cy=\"0.35\" r=\"0.7\"><stop offset=\"0\" stop-color=\"#8a5530\"/><stop offset=\"1\" stop-color=\"#5a3418\"/></radialGradient></defs>"
                    // the ink drop under it (the HUD's icons sit 1.4 px over their ink), then the gear, its ring, its hole
                    + $"<path d=\"{gear}\" fill=\"#6b4426\" stroke=\"#6b4426\" stroke-width=\"1.8\" stroke-linejoin=\"round\" transform=\"translate(0 1.4)\"/>"
                    + $"<path d=\"{gear}\" fill=\"url(#{id})\" stroke=\"#6b4426\" stroke-width=\"1.8\" stroke-linejoin=\"round\"/>"
                    + "<circle cx=\"16\" cy=\"16\" r=\"7.4\" fill=\"none\" stroke=\"#b8640a\" stroke-width=\"1\" opacity=\".55\"/>"
                    + $"<circle cx=\"16\" cy=\"16\" r=\"4.3\" fill=\"url(#{id}h)\" stroke=\"#6b4426\" stroke-width=\"1.6\"/>"
                    + "<path d=\"M14.2 14.6 A2.4 2.4 0 0 1 16.6 13.7\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1\" stroke-linecap=\"round\" opacity=\".45\"/>"
                    + "<path d=\"M8.6 9.4 A9.6 9.6 0 0 1 12.2 6.8\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.4\" stroke-linecap=\"round\" opacity=\".75\"/>";
            }

            /// <summary>Invite friends: a present (the calendar's cream box and ruby lid, the trophy's gold ribbon and
            /// bow).</summary>
            public static string Gift(string id) =>
                $"<defs>{Gold(id)}"
                + $"<linearGradient id=\"{id}p\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fffdf4\"/><stop offset=\".55\" stop-color=\"#fff0cf\"/><stop offset=\"1\" stop-color=\"#f2cf96\"/></linearGradient>"
                + $"<linearGradient id=\"{id}r\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ff9a72\"/><stop offset=\".6\" stop-color=\"#e2482a\"/><stop offset=\"1\" stop-color=\"#b02c14\"/></linearGradient></defs>"
                // the box (its ink drop under it), its ribbon
                + "<rect x=\"6\" y=\"15\" width=\"20\" height=\"13\" rx=\"2.6\" fill=\"#6b4426\" transform=\"translate(0 1.4)\"/>"
                + $"<rect x=\"6\" y=\"15\" width=\"20\" height=\"13\" rx=\"2.6\" fill=\"url(#{id}p)\" stroke=\"#6b4426\" stroke-width=\"1.8\"/>"
                + $"<rect x=\"13.6\" y=\"15\" width=\"4.8\" height=\"13\" fill=\"url(#{id})\" stroke=\"#6b4426\" stroke-width=\"1.2\"/>"
                // the lid and its ribbon
                + $"<rect x=\"4\" y=\"10.6\" width=\"24\" height=\"6.2\" rx=\"2.2\" fill=\"url(#{id}r)\" stroke=\"#6b4426\" stroke-width=\"1.8\"/>"
                + $"<rect x=\"13.2\" y=\"10.6\" width=\"5.6\" height=\"6.2\" fill=\"url(#{id})\" stroke=\"#6b4426\" stroke-width=\"1.2\"/>"
                // the bow
                + $"<path d=\"M16 10.4C12.4 10.6 8.4 9.2 8.8 6.2C9.2 3.4 14 3.8 16 10.4Z M16 10.4C19.6 10.6 23.6 9.2 23.2 6.2C22.8 3.4 18 3.8 16 10.4Z\" fill=\"url(#{id})\" stroke=\"#6b4426\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/>"
                + "<path d=\"M6.6 12.8H11\" stroke=\"#ffffff\" stroke-width=\"1.3\" stroke-linecap=\"round\" opacity=\".65\"/>";

            /// <summary>HOUSE DESIGN: a little house (cream walls, a gold door) whose ruby roof a paint roller is turning gold.</summary>
            public static string Design(string id)
            {
                const string ink = "stroke=\"#6b4426\" stroke-width=\"1.8\" stroke-linejoin=\"round\" stroke-linecap=\"round\"";
                const string roof = "M3.6 16.6 L14 6.4 L24.4 16.6 Z", walls = "M6.4 16.4 H21.6 V27.4 H6.4 Z";
                return $"<defs>{Gold(id)}"
                    + $"<linearGradient id=\"{id}w\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fffdf4\"/><stop offset=\"1\" stop-color=\"#f2cf96\"/></linearGradient>"
                    + $"<linearGradient id=\"{id}r\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ff9a72\"/><stop offset=\"1\" stop-color=\"#d23a20\"/></linearGradient></defs>"
                    + $"<path d=\"{walls} {roof}\" fill=\"#6b4426\" {ink} transform=\"translate(0 1.4)\"/>"
                    + $"<path d=\"{walls}\" fill=\"url(#{id}w)\" {ink}/><path d=\"{roof}\" fill=\"url(#{id}r)\" {ink}/>"
                    // its painted side
                    + $"<path d=\"M14 7.6 L23 16 H14 Z\" fill=\"url(#{id})\"/>"
                    + $"<path d=\"M11.2 27 V22.4 A2.8 2.8 0 0 1 16.8 22.4 V27 Z\" fill=\"url(#{id})\" stroke=\"#6b4426\" stroke-width=\"1.4\"/>"
                    // the roller: its handle, its arm, the roll
                    + "<path d=\"M25.6 23.4 V28.2\" fill=\"none\" stroke=\"#6b4426\" stroke-width=\"4.6\" stroke-linecap=\"round\"/><path d=\"M25.6 23.6 V28\" fill=\"none\" stroke=\"#5ec8f2\" stroke-width=\"2.2\" stroke-linecap=\"round\"/>"
                    + "<path d=\"M25.6 22.6 V19.4 H29.4 V13.2 H27.4\" fill=\"none\" stroke=\"#6b4426\" stroke-width=\"1.7\" stroke-linejoin=\"round\" stroke-linecap=\"round\"/>"
                    + $"<rect x=\"16.6\" y=\"9.9\" width=\"11\" height=\"6.4\" rx=\"2.4\" fill=\"url(#{id})\" {ink} transform=\"rotate(0 22 13)\"/>"
                    + "<path d=\"M19 12 H24.6\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.2\" stroke-linecap=\"round\" opacity=\".8\"/>";
            }

            /// <summary>The daily challenges: a calendar page (cream, its ruby top with two gold rings) with the trophy's
            /// gold star on it.</summary>
            public static string Daily(string id)
            {
                // (the star: five points about (16, 20), outer 6.4, inner 2.9)
                var star = new StringBuilder();
                for (int i = 0; i < 10; i++)
                {
                    double r = i % 2 == 0 ? 6.4 : 2.9, a = i * Math.PI / 5;
                    star.Append(i == 0 ? "M" : "L").Append($"{F(16 + r * Math.Sin(a))} {F(20.2 - r * Math.Cos(a))}");
                }
                star.Append('Z');
                return $"<defs>{Gold(id)}"
                    + $"<linearGradient id=\"{id}p\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fffdf4\"/><stop offset=\".55\" stop-color=\"#fff0cf\"/><stop offset=\"1\" stop-color=\"#f2cf96\"/></linearGradient>"
                    + $"<linearGradient id=\"{id}r\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ff9a72\"/><stop offset=\".6\" stop-color=\"#e2482a\"/><stop offset=\"1\" stop-color=\"#b02c14\"/></linearGradient></defs>"
                    // the page (its ink drop under it), its ruby top, the rings
                    + "<rect x=\"4.5\" y=\"6.5\" width=\"23\" height=\"21.5\" rx=\"3.6\" fill=\"#6b4426\" transform=\"translate(0 1.4)\"/>"
                    + $"<rect x=\"4.5\" y=\"6.5\" width=\"23\" height=\"21.5\" rx=\"3.6\" fill=\"url(#{id}p)\" stroke=\"#6b4426\" stroke-width=\"1.8\"/>"
                    + $"<path d=\"M4.5 12.6 V10.1 Q4.5 6.5 8.1 6.5 H23.9 Q27.5 6.5 27.5 10.1 V12.6 Z\" fill=\"url(#{id}r)\" stroke=\"#6b4426\" stroke-width=\"1.8\" stroke-linejoin=\"round\"/>"
                    + $"<rect x=\"9.2\" y=\"3.6\" width=\"2.8\" height=\"5.6\" rx=\"1.4\" fill=\"url(#{id})\" stroke=\"#6b4426\" stroke-width=\"1.2\"/>"
                    + $"<rect x=\"20\" y=\"3.6\" width=\"2.8\" height=\"5.6\" rx=\"1.4\" fill=\"url(#{id})\" stroke=\"#6b4426\" stroke-width=\"1.2\"/>"
                    // the star
                    + $"<path d=\"{star}\" fill=\"url(#{id})\" stroke=\"#6b4426\" stroke-width=\"1.4\" stroke-linejoin=\"round\"/>"
                    + "<path d=\"M14.6 17.6 L15.6 15.6\" stroke=\"#ffffff\" stroke-width=\"1\" stroke-linecap=\"round\" opacity=\".8\"/>"
                    // the shine on the page's top
                    + "<path d=\"M7.4 8.4 H11.2\" stroke=\"#ffffff\" stroke-width=\"1.2\" stroke-linecap=\"round\" opacity=\".6\"/>";
            }
        }

        // ---- the crest's number and XP ring (in the crest's viewBox, 0 0 120 104) -------------------------------------
        public sealed class CrestNumber
        {
            public float Y;          // the baseline
            public string Fill;      // a colour, or "gradient"
            public string Stroke;
            public float StrokeWidth;
        }

        /// <summary>M.crest's two number texts: the dark copy 1.5 lower (stroke 6), then the gold one (stroke 3).</summary>
        public static readonly CrestNumber[] Numbers =
        {
            new CrestNumber { Y = 67.5f, Fill = "#3d1268", Stroke = "#3d1268", StrokeWidth = 6 },
            new CrestNumber { Y = 66f, Fill = "gradient", Stroke = "#3d1268", StrokeWidth = 3 },
        };
        // the crest's gold (main-menu.js crest(): `g`)
        static readonly (float off, string color)[] Gold = { (0, "#fffbe0"), (0.35f, "#ffd85a"), (0.7f, "#f0a21c"), (1, "#b8640a") };

        /// <summary>The XP ring's arc after `ms` of its first showing (its SMIL animation: 0 -> f in 1.4 s from 0.3 s,
        /// spline .2 .9 .25 1); `animate` false: at once.</summary>
        public static double RingAt(double f, double ms, bool animate)
        {
            if (!animate) return f;
            double t = (ms - 300) / 1400;
            if (t <= 0) return 0;
            if (t >= 1) return f;
            return f * Anim.Easing.Bezier(0.2, 0.9, 0.25, 1)(t);
        }

        /// <summary>The number (and the ring under it: the dark track and the gold arc, `ringF` of the way round) as SVG
        /// in the crest's viewBox units, `w` x `h` of them, drawn at `scale` dp per unit.</summary>
        public static UiSvg CrestText(int level, bool ring, double ringF, float scale)
        {
            var s = new UiSvg(120 * scale, 104 * scale);
            s.Open($"transform=\"scale({F(scale)})\"");
            if (ring)
            {
                double C = 2 * Math.PI * 27.2, a = C * Math.Max(0, Math.Min(1, ringF));
                var id = s.NewId("cr");
                // the ring lies under the LEVEL ribbon (drawn after it in the crest): clipped out where the ribbon (and its
                // 2-wide outline) covers it
                var clip = s.NewId("rb");
                s.Def($"<clipPath id=\"{clip}\"><path clip-rule=\"evenodd\" d=\"M-10 -10H130V114H-10Z M32 82.4 Q60 76.9 88 82.4 L88 98.1 Q60 92.6 32 98.1Z\"/></clipPath>");
                s.Open($"clip-path=\"url(#{clip})\"");
                s.Def($"<linearGradient id=\"{id}\" x1=\"1\" y1=\"0\" x2=\"0\" y2=\"0\"><stop offset=\"0\" stop-color=\"#fffae5\"/><stop offset=\".5\" stop-color=\"#fff0b7\"/><stop offset=\"1\" stop-color=\"#ffe079\"/></linearGradient>");
                s.Raw("<circle cx=\"60\" cy=\"58\" r=\"27.2\" fill=\"none\" stroke=\"#6b4426\" stroke-opacity=\".55\" stroke-width=\"4.4\"/>");
                string da = a.ToString("0.0", CultureInfo.InvariantCulture);
                // a dash of length 0 is still its round cap in Chrome: a dot at the top
                if (da == "0.0") s.Raw("<circle cx=\"60\" cy=\"30.8\" r=\"2.2\" fill=\"#fffae5\"/>");
                else s.Raw($"<circle cx=\"60\" cy=\"58\" r=\"27.2\" fill=\"none\" stroke=\"url(#{id})\" stroke-width=\"4.4\" stroke-linecap=\"round\" transform=\"rotate(-90 60 58)\" stroke-dasharray=\"{da} {C.ToString("0.0", CultureInfo.InvariantCulture)}\"/>");
                s.Close();
            }
            string t = level.ToString(CultureInfo.InvariantCulture);
            float size = level > 9 ? 24 : 27;
            var font = UiFont.Get("Fredoka_700Bold");
            font.Layout(t, size, 0, out float adv);
            float x = 60 - adv / 2;
            float k = size / font.UnitsPerEm;
            foreach (var n in Numbers)
            {
                string fill = n.Fill;
                if (fill == "gradient")
                {
                    // objectBoundingBox of SVG text: its glyph cells, the font's ascent to descent. In the glyphs' own space
                    // (each glyph is a <use> scaled by k and flipped), so the same for every glyph
                    var id = s.NewId("cg");
                    var sb = new StringBuilder($"<linearGradient id=\"{id}\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" y1=\"{F(font.Ascender)}\" x2=\"0\" y2=\"{F(font.Descender)}\">");
                    foreach (var (off, c) in Gold) sb.Append($"<stop offset=\"{F(off)}\" stop-color=\"{c}\"/>");
                    s.Def(sb.Append("</linearGradient>").ToString());
                    fill = $"url(#{id})";
                }
                // paint-order stroke: the outline under the fill (stroke widths in the glyphs' units)
                s.Glyphs(t, x, n.Y, "Fredoka_700Bold", size, 0, "none", $"stroke=\"{n.Stroke}\" stroke-width=\"{F(n.StrokeWidth / k)}\" stroke-linejoin=\"round\"");
                s.Glyphs(t, x, n.Y, "Fredoka_700Bold", size, 0, fill);
            }
            s.Close();
            return s;
        }

        /// <summary>.sq-cin's flourish (sqFloat, 0.9 s ease-in-out): up 4 px and 1.05x at 40 %, about 50 % 62 % of its box.
        /// Returns (dy px, scale) at `t` ms into it.</summary>
        public static (float dy, float scale) Float(double t)
        {
            if (t < 0 || t >= 900) return (0, 1);
            var ease = Anim.Easing.Bezier(0.42, 0, 0.58, 1);
            double p = t / 900, v = p < 0.4 ? ease(p / 0.4) : 1 - ease((p - 0.4) / 0.6);
            return ((float)(-4 * v), (float)(1 + 0.05 * v));
        }
    }
}
