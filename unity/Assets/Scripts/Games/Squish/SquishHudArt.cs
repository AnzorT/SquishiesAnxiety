// Squish Time's screen around the stage (src/screens/SquishScreen.js, landscape as the app shows it): where every
// piece goes on a screen of any size (the app's flex layout worked out: the stage area and the boosts' panel side by
// side, the stage centred in its area, the HUD held to its edges), and the pieces Unity makes itself because they
// change (the coin pill's number, the rings), drawn as the UI exporter writes what Chrome paints (UiSvg / UiFont).
// The exported pieces (tools/unity/export-squish.mjs -> Resources/Squish/hud/*.xml, hud.json) are the app's own.
// Plain C#: tools/unity/squish-test composes the screen from it and compares with the app's screenshot.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;

namespace SquishSquad.Games.Squish
{
    public struct HudBox
    {
        public float X, Y, W, H;
        public HudBox(float x, float y, float w, float h) { X = x; Y = y; W = w; H = h; }
        public bool Contains(float px, float py) => px >= X && px < X + W && py >= Y && py < Y + H;
        public HudBox Move(float dx, float dy) => new HudBox(X + dx, Y + dy, W, H);
    }

    /// <summary>The screen's layout in dp for a screen w x h (landscape), from the A15's measured boxes (hud.json).</summary>
    public sealed class SquishLayout
    {
        // (2026-12-15, the user's list #21: no side panel now; the gear at the screen's top right, the boosts in a row at
        // the bottom, the stage centred on the whole width above them)
        public const float GearSize = 42, GearRight = 14, Edge = 14;
        /// <summary>HOW TO PLAY's "?" orb (HowToOverlay.HelpOrb, 62 x 66, drawn as wide as the gear), left of the gear.</summary>
        public const float HelpW = GearSize, HelpH = GearSize * 66f / 62, HelpGap = 14;
        public readonly float W, H, StageSize, StageAreaW;
        /// <summary>Each boost button's width (the three share the screen's width).</summary>
        public readonly float AdButtonW;
        /// <summary>The creature drawn this much of as big as it goes (2026-12-19, the user: "about 10% smaller"), 2D and 3D.</summary>
        public const float CreatureScale = 0.9f;
        public readonly HudBox Stage, Back, Pill, PillCoin, Gear, GearGlyph, GearHalo, SettingsHand, SettingsHint, Settings, Punish, CloseX, AdStrip, Help;
        public readonly HudBox[] HintHands = new HudBox[2], HintLabels = new HudBox[2], HintRings = new HudBox[2];
        /// <summary>The ×2 / ×3 / ×4 boosts' buttons (each its whole picture: face and lip), and their TVs.</summary>
        public readonly HudBox[] Ads = new HudBox[3], AdTvs = new HudBox[3];
        /// <summary>The 2D creature's box (its rig's 0-100 box, on the playroom's floor).</summary>
        public readonly HudBox Creature;
        public readonly Dictionary<string, HudBox> A15 = new Dictionary<string, HudBox>();

        /// <summary>Squish 2D's creature as big as it goes (the user, 2026-12-15: "as big as possible in height, the width
        /// following"): the rig's square box sized so the creature itself (`top`..`bottom` of the box at rest, SquishFit)
        /// runs from CreatureTop under the screen's top to just above the ad row, centred; never wider than the screen.</summary>
        public HudBox CreatureFit(float top, float bottom)
        {
            float room = AdStrip.Y - 4 - CreatureTop, cs = room * 100 / Math.Max(40, bottom - top);
            cs = Math.Min(cs, W - 2 * Edge) * CreatureScale;   // (its feet where they were: on the floor above the row)
            float y = AdStrip.Y - 4 - bottom / 100 * cs;
            return new HudBox((float)Math.Round((W - cs) / 2), y, cs, cs);
        }
        public const float CreatureTop = 8;

        public SquishLayout(float w, float h, IDictionary<string, object> hudJson)
        {
            W = w; H = h;
            foreach (var kv in (IDictionary<string, object>)hudJson["pieces"])
            {
                var a = (IList<object>)kv.Value;
                A15[kv.Key] = new HudBox(F(a[0]), F(a[1]), F(a[2]), F(a[3]));
            }
            // the bottom row: three boosts side by side on their strip, the strip the screen's width (2026-12-19, the user:
            // "its width match parent"), the three sharing it
            float rowW = w - 2 * SquishPlayArt.StripPad;
            AdButtonW = (float)Math.Floor((rowW - 2 * SquishPlayArt.AdGap) / 3);
            var look = SquishPlayArt.AdLook(SquishPlayArt.AdLabel(0), AdButtonW);
            float bw = look.RingW, bh = look.H;
            rowW = 3 * bw + 2 * SquishPlayArt.AdGap;
            // (the strip sits on the screen's bottom edge, open there: SquishPlayArt.Strip; the buttons StripBottom above the edge)
            float rx = (w - rowW) / 2, ry = h - SquishPlayArt.StripBottom - bh;
            AdStrip = new HudBox(0, ry - SquishPlayArt.StripPadV, w, h - (ry - SquishPlayArt.StripPadV));
            var (tx, ty) = look.IconAt(SquishPlayArt.AdTv);
            for (int i = 0; i < 3; i++)
            {
                Ads[i] = new HudBox(rx + i * (bw + SquishPlayArt.AdGap), ry, bw, bh);
                AdTvs[i] = new HudBox(Ads[i].X + tx, Ads[i].Y + ty, SquishPlayArt.AdTv, SquishPlayArt.AdTv);
            }
            // STAGE_SIZE: from the top to the row's strip, capped for tablets; centred across the screen (the card's feet
            // just above the strip)
            StageSize = (float)Math.Round(Math.Min((float)Math.Round(Math.Min(w, AdStrip.Y - 4)), 420) * CreatureScale);
            StageAreaW = w;
            Stage = new HudBox((float)Math.Round((w - StageSize) / 2), Math.Max(10, (AdStrip.Y + 6 - StageSize) / 2), StageSize, StageSize);
            var s15 = A15["stage"];
            // top left: the back orb and the coins' plaque beside it
            Back = A15["back"];
            Pill = new HudBox(Back.X + Back.W + 8, Back.Y + (Back.H - SquishPlayArt.PillH) / 2 + 1, 100, SquishPlayArt.PillH);
            PillCoin = new HudBox(Pill.X + SquishPlayArt.CoinX, Pill.Y + SquishPlayArt.CoinY, SquishPlayArt.CoinSize, SquishPlayArt.CoinSize);
            // the gear: right 14 of the screen; the halo round it, the settings hint under it
            float dx = w - GearRight - A15["gear"].W - A15["gear"].X;
            Gear = A15["gear"].Move(dx, 0);
            GearGlyph = A15["gearGlyphBox"].Move(dx, 0);
            GearHalo = A15["gearHalo"].Move(dx, 0);
            // (the "?" clear of the gear's halo as it pulses)
            Help = new HudBox(Gear.X - HelpGap - HelpW, Gear.Y, HelpW, HelpH);
            SettingsHand = A15["hand-0"].Move(dx, 0);
            var sh = A15["hint-0"].Move(dx, 0);
            SettingsHint = sh.X + sh.W > w - 6 ? sh.Move(w - 6 - (sh.X + sh.W), 0) : sh;
            // the 2D creature: as tall as the screen allows (CreatureFit), here for a creature of the roster's middle
            Creature = CreatureFit(SquishFit.Default.Top, SquishFit.Default.Bottom);
            // the stage's gesture hints: 4 % in from its sides, at half its height
            for (int i = 0; i < 2; i++)
            {
                bool left = i == 0;
                HudBox Place(HudBox b)
                {
                    float ox = b.X - s15.X, oy = b.Y - s15.Y;
                    float x = left ? 0.04f * StageSize + (ox - 0.04f * s15.W) : StageSize - 0.04f * StageSize - (s15.W - 0.04f * s15.W - ox);
                    return new HudBox(Stage.X + x, Stage.Y + StageSize / 2 + (oy - s15.H / 2), b.W, b.H);
                }
                HintHands[i] = Place(A15["hand-" + (i + 1)]);
                HintLabels[i] = Place(A15["hint-" + (i + 1)]);
                HintRings[i] = Place(A15["ring-" + i]);
            }
            // the settings card: right 14 of the screen, under the gear
            var c15 = A15["settings"];
            Settings = new HudBox(w - (832 - c15.X), c15.Y, c15.W, c15.H);
            CloseX = A15["closeX"].Move(Settings.X - c15.X, 0);
            // the punishment: centred
            var p15 = A15["punish"];
            Punish = new HudBox((w - p15.W) / 2, (h - p15.H) / 2, p15.W, p15.H);
        }

        /// <summary>A piece of the settings card (a toggle, a choice row) on this screen.</summary>
        public HudBox InSettings(string name) => A15[name].Move(Settings.X - A15["settings"].X, Settings.Y - A15["settings"].Y);
        /// <summary>ACCEPT PUNISHMENT's button in the card (read off the app's screenshot).</summary>
        public HudBox PunishButton => new HudBox(Punish.X + 30.5f, Punish.Y + 206.5f, 279, 51);

        static float F(object o) => (float)(double)o;
    }

    public static class SquishHudArt
    {
        /// <summary>Loads an exported piece's SVG (Resources/Squish/hud/<name>.xml).</summary>
        public static Func<string, string> Xml;

        // src/format.js fmtNum
        public static string FmtNum(double n)
        {
            double v = Math.Floor(n + 0.5);
            string s = Math.Abs(v).ToString("0", CultureInfo.InvariantCulture);
            s = Regex.Replace(s, @"\B(?=(\d{3})+(?!\d))", ",");
            return v < 0 ? "-" + s : s;
        }

        static readonly TextStyle PillText = new TextStyle { Font = "Nunito_800ExtraBold", Size = 13, Color = "#ffffff", Shadows = new[] { new Shadow("#6b4426", 0, 1, 1) } };
        static readonly TextStyle PillEarned = new TextStyle { Font = "Nunito_800ExtraBold", Size = 9, Color = "#ffe9a8", LetterSpacing = 0.8f, Shadows = new[] { new Shadow("#6b4426", 0, 1, 1) } };

        /// <summary>CoinCounter: "+N EARNED" in its pill (row: coin 17, gap 6, padding 12 / 5, border 2), w x h dp.</summary>
        public static string Pill(double value, out float w, out float h)
        {
            string t = "+" + FmtNum(value);
            float tw = UiSvg.BoxWidth(t, PillText), ew = UiSvg.BoxWidth("EARNED", PillEarned);
            float line = Math.Max(17, Math.Max(UiSvg.LineBox(PillText), UiSvg.LineBox(PillEarned)));
            w = 2 + 12 + 17 + 6 + tw + 6 + ew + 12 + 2;
            h = 2 + 5 + line + 5 + 2;
            var s = new UiSvg(w, h);
            s.Box(0, 0, w, h, new BoxStyle { Radius = h / 2, Background = "rgba(90,50,20,0.42)", BorderWidth = 2, BorderColor = "rgba(255,255,255,0.9)" });
            float x = 14, top = 7;
            s.Raw(Nest(Xml("coin"), x, top + (line - 17) / 2));
            x += 17 + 6;
            s.Text(t, x, top + (line - UiSvg.LineBox(PillText)) / 2, PillText);
            x += tw + 6;
            s.Text("EARNED", x, top + (line - UiSvg.LineBox(PillEarned)) / 2, PillEarned);
            return s.Markup;
        }

        /// <summary>A circle's border (TouchRing 26 / 2.5 #ff6fbd, the gear's halo 52 / 3 #ff8a3d, the touch ripple
        /// 180 / 3 rgba(255,111,189,0.7)).</summary>
        public static string Ring(float size, float border, string color)
        {
            var s = new UiSvg(size, size);
            s.Box(0, 0, size, size, new BoxStyle { Radius = size / 2, BorderWidth = border, BorderColor = color });
            return s.Markup;
        }

        /// <summary>FloatingCoin's sticker: OutlinedTitle `+N`, gold, 26, outline 2.5, letterSpacing 0.</summary>
        public static CardArt.Title Sticker(int n) => new CardArt.Title("+" + n, 26, "gold") { Outline = 2.5f, LetterSpacing = 0 };

        /// <summary>The punishment's title: OutlinedTitle "WHOA THERE!" in PUNISH_FILL (red), 30.</summary>
        public static CardArt.Title PunishTitle()
        {
            CardArt.TITLE_FILLS["squish-punish"] = (new[] { "#ffe0e6", "#ff5c7a", "#d3173d" }, new[] { 0f, 0.5f, 1 });
            return new CardArt.Title("WHOA THERE!", 30, "squish-punish");
        }

        /// <summary>FloatingCoin's row (coin 30, gap 2, the sticker; centred on each other): the coin's and the sticker's
        /// top-left in the row, and the row's size.</summary>
        public static void FloatRow(CardArt.Title sticker, out float coinY, out float stickerX, out float stickerY, out float w, out float h)
        {
            h = Math.Max(30, sticker.H);
            w = 30 + 2 + sticker.W;
            coinY = (h - 30) / 2;
            stickerX = 32;
            stickerY = (h - sticker.H) / 2;
        }

        public static string Dim(float w, float h, string color)
        {
            var s = new UiSvg(w, h);
            s.Box(0, 0, w, h, new BoxStyle { Background = color });
            return s.Markup;
        }

        static int _nests;
        /// <summary>An SVG piece inside another at (x, y) (its ids prefixed so they don't clash).</summary>
        public static string Nest(string svg, double x, double y, string extra = "")
        {
            var p = "n" + (_nests++) + "-";
            int a = svg.IndexOf('>') + 1;
            var inner = svg.Substring(a, svg.LastIndexOf("</svg>", StringComparison.Ordinal) - a);
            inner = inner.Replace("id=\"", "id=\"" + p).Replace("href=\"#", "href=\"#" + p).Replace("url(#", "url(#" + p);
            return $"<g transform=\"translate({UiSvg.F(x)} {UiSvg.F(y)}){extra}\">{inner}</g>";
        }
    }
}
