// Every achievement's own picture (by its key, AchievementList), in a 100 x 100 box: what the achievement is about,
// drawn with the badges' props (BadgeArt.Things.cs) and the squishies' faces (Pen.Blob). No two alike.
using System;

namespace SquishSquad.Screens
{
    public static partial class BadgeArt
    {
        /// <summary>The key has a picture of its own (not the stand-in star): the checks (screens-test achcheck).</summary>
        public static bool HasPicture(string key) => Picture(new Pen(new SquishSquad.Ui.UiSvg(100, 100)), key);

        static bool Picture(Pen p, string key)
        {
            switch (key)
            {
                // ---- Squish Time ---------------------------------------------------------------------------------------
                case "sq1":
                    p.Blob(48, 64, 50, 42, PINK, Mood.Wow);
                    Finger(p, 63, 38, 38);
                    p.Sparkles((74, 30, 5), (54, 26, 4));
                    break;
                case "sq25":
                    p.Blob(50, 70, 68, 26, PEACH, Mood.Joy);
                    Finger(p, 50, 52, 0);
                    p.Line("M12 62 l-6 -3 M12 72 l-7 0 M88 62 l6 -3 M88 72 l7 0", "#ffffff", 3f);
                    break;
                case "sq100":
                    p.Blob(50, 54, 36, 54, MINT, Mood.Wow);
                    Mitt(p, 18, 56, 22, 90);
                    Mitt(p, 82, 56, 22, -90);
                    p.Path("M67 22 q3 -6 0 -10 q-3 4 0 10 Z", "#bff0ff", INK, 1.8f);
                    break;
                case "sq500":
                    p.Line("M22 46 Q50 -4 78 46", "rgba(255,255,255,0.9)", 2.6f);
                    p.Blob(22, 44, 18, 16, SKY, Mood.Happy);
                    p.Blob(50, 20, 18, 16, LEMON, Mood.Wink);
                    p.Blob(78, 44, 18, 16, LILAC, Mood.Happy);
                    Tube(p, "M34 72 Q24 62 22 54", SKIN, 6); Tube(p, "M66 72 Q76 62 78 54", SKIN, 6);
                    p.Blob(50, 76, 40, 30, PINK, Mood.Joy);
                    break;
                case "sq2500":
                    p.Rect(14, 18, 10, 66, 3, p.Lin("#eef3f8", "#9aa7b8")); p.Rect(76, 18, 10, 66, 3, p.Lin("#eef3f8", "#9aa7b8"));
                    p.Rect(10, 12, 80, 12, 4, p.Lin("#ffb066", "#e07a2a"));
                    p.Rect(44, 22, 12, 16, 2, "#cfd8e4");
                    p.Rect(28, 36, 44, 10, 4, p.Lin("#ff9a8a", "#ff4f4f"));
                    p.Blob(50, 66, 54, 30, LEMON, Mood.Dizzy);
                    Gear(p, 82, 16, 10);
                    p.Rect(8, 82, 84, 8, 3, "#8a97a8");
                    break;
                case "sq10k":
                    p.Laurel(50, 52, 42);
                    Pedestal(p, 50, 70, 40, 18);
                    p.Blob(50, 56, 34, 30, PINK, Mood.Proud);
                    p.Crown(50, 34, 26);
                    p.Sparkles((22, 24, 5), (80, 22, 4));
                    break;
                case "hold3":
                    p.Heart(30, 22, 7); p.Heart(70, 18, 9);
                    p.Blob(50, 60, 50, 44, PINK, Mood.Love);
                    Tube(p, "M14 50 Q20 78 46 72", SKIN, 9); Tube(p, "M86 50 Q80 78 54 72", SKIN, 9);
                    break;
                case "hold10":
                    p.Blob(36, 60, 42, 40, "#c8925a", Mood.Love, "bear");
                    p.Blob(62, 64, 38, 34, PINK, Mood.Joy, null, 8);
                    Tube(p, "M24 62 Q30 80 58 76", "#c8925a", 8);
                    Stopwatch(p, 80, 26, 13, "10");
                    break;
                case "hold30":
                    p.Line("M50 54 Q44 64 52 72", INK, 2.4f);
                    p.Heart(50, 30, 22, p.Lin("#ffb3cf", "#ff3f7f"));
                    p.Blob(50, 78, 30, 24, MINT, Mood.Love);
                    Hourglass(p, 84, 64, 16);
                    break;
                case "speed60":
                    Bolt(p, 66, 40, 32);
                    p.Line("M8 46 h18 M4 58 h22 M10 70 h16", "#ffffff", 3.4f);
                    p.Blob(48, 60, 44, 40, ORANGE, Mood.Cool, null, 12);
                    break;
                case "pals3":
                    p.Blob(22, 60, 30, 30, PINK, Mood.Joy, "cat");
                    p.Blob(78, 60, 30, 30, PEACH, Mood.Joy, "bear");
                    p.Blob(50, 62, 34, 34, MINT, Mood.Happy, "bunny");
                    break;
                case "pals10":
                    p.Rect(10, 14, 80, 70, 6, p.Lin("#fffaf2", "#ffe2b8"));
                    p.Rect(16, 20, 68, 58, 4, p.Lin("#bff0ff", "#8fd0ff"), INK, 2.4f);
                    p.Blob(30, 44, 16, 14, LEMON, Mood.Happy); p.Blob(50, 40, 16, 14, LILAC, Mood.Wink); p.Blob(70, 44, 16, 14, PEACH, Mood.Happy);
                    p.Blob(24, 64, 18, 16, PINK, Mood.Joy, "cat"); p.Blob(42, 66, 18, 16, MINT, Mood.Joy); p.Blob(60, 66, 18, 16, SKY, Mood.Joy, "bunny"); p.Blob(77, 64, 16, 15, RED, Mood.Joy);
                    p.Heart(84, 18, 7);
                    break;

                // ---- My Squad --------------------------------------------------------------------------------------------
                case "own5":
                    { var c = new[] { PINK, LEMON, MINT, SKY, LILAC }; for (int i = 0; i < 5; i++) { double a = (200 + i * 35) * Math.PI / 180; p.Blob(50 + Math.Cos(a) * 32, 62 + Math.Sin(a) * 30, 24, 22, c[i], i == 2 ? Mood.Joy : Mood.Happy); } }
                    break;
                case "own15":
                    Couch(p, 50, 64, 80, "#ff8fb8");
                    p.Blob(28, 52, 22, 20, LEMON, Mood.Happy, "cat"); p.Blob(50, 50, 22, 20, MINT, Mood.Joy); p.Blob(72, 52, 22, 20, SKY, Mood.Wink, "bunny");
                    break;
                case "own30":
                    p.Blob(32, 46, 34, 34, LILAC, Mood.Happy, "bear"); p.Blob(68, 46, 34, 34, PEACH, Mood.Happy, "cat");
                    p.Blob(24, 72, 20, 18, PINK, Mood.Joy); p.Blob(50, 74, 20, 18, MINT, Mood.Joy, "sprout"); p.Blob(76, 72, 20, 18, LEMON, Mood.Joy);
                    break;
                case "own60":
                    p.Rect(8, 34, 84, 12, 3, WOOD); p.Rect(8, 56, 84, 12, 3, WOOD); p.Rect(8, 78, 84, 12, 3, WOOD);
                    { var c = new[] { PINK, LEMON, MINT, SKY, LILAC, PEACH, RED }; int k = 0; for (int r = 0; r < 3; r++) for (int i = 0; i < 5 - (r == 0 ? 1 : 0); i++) { double x = 18 + i * 16 + (r == 0 ? 8 : r == 1 ? 0 : 0) + (r == 2 ? 0 : 0); p.Blob(r == 0 ? x : 18 + i * 16, 26 + r * 22, 14, 12, c[k++ % c.Length], (k % 3) == 0 ? Mood.Joy : Mood.Happy); } }
                    break;
                case "ownAll":
                    p.Trophy(50, 58, 54);
                    p.Blob(50, 22, 22, 18, PINK, Mood.Stars);
                    p.Crown(50, 9, 14);
                    p.Sparkles((16, 30, 5), (84, 34, 5), (20, 76, 4));
                    break;
                case "rare1":
                    p.Blob(44, 52, 40, 36, "#7fb2ff", Mood.Wow, null, 0, "#e0f0ff", "#3a6ad0");
                    p.Sparkles((22, 30, 5), (68, 26, 4));
                    Magnifier(p, 62, 58, 17);
                    break;
                case "epic1":
                    Cape(p, 50, 40, 52, 44, "#ff4f6b");
                    p.Blob(50, 52, 42, 40, "#b48cff", Mood.Proud, null, 0, "#efe2ff", "#6a3fc0");
                    p.Star(50, 66, 7, "#ffe45c");
                    p.Sparkles((18, 24, 5), (84, 28, 5));
                    break;
                case "legend1":
                    for (int i = 0; i < 10; i++) { double a = i * Math.PI / 5; p.Path($"M50 54 L{F(50 + Math.Cos(a) * 48)} {F(54 + Math.Sin(a) * 48)} L{F(50 + Math.Cos(a + 0.25) * 48)} {F(54 + Math.Sin(a + 0.25) * 48)} Z", "rgba(255,240,160,0.75)", null); }
                    p.Blob(50, 60, 46, 40, GOLD, Mood.Stars, null, 0, "#fff8c8", "#d89a00");
                    p.Crown(50, 34, 26);
                    break;
                case "legend5":
                    for (int i = 0; i < 5; i++) { double a = (200 + i * 35) * Math.PI / 180; p.Star(50 + Math.Cos(a) * 40, 60 + Math.Sin(a) * 40, i == 2 ? 10 : 8); }
                    p.Blob(50, 66, 42, 36, GOLD, Mood.Joy, null, 0, "#fff8c8", "#d89a00");
                    p.Crown(50, 44, 20);
                    break;
                case "rainbow1":
                    RainbowArc(p, 50, 62, 44, 18);
                    Cloud(p, 26, 70, 18); Cloud(p, 76, 72, 16);
                    p.Blob(28, 56, 22, 20, PINK, Mood.Joy);
                    break;
                case "rainbow3":
                    p.Path("M14 60 Q12 30 32 34", "none", INK, 0);
                    p.Blob(50, 60, 54, 46, "#ffb3cf", Mood.Love, null, 0, "#ffffff", "#a98bff");
                    p.Raw($"<path d=\"M24 74 Q50 86 76 74\" fill=\"none\" stroke=\"{p.Rainbow(90)}\" stroke-width=\"4\" stroke-linecap=\"round\"/>");
                    p.Crown(50, 32, 24);
                    p.Sparkles((14, 30, 6), (86, 26, 5), (84, 74, 4), (14, 78, 4));
                    break;
                case "set_snack":
                    // fries in their box, a burger
                    for (int i = 0; i < 6; i++) p.Rect(16 + i * 5, 18 + (i % 2) * 6, 5, 30, 2, "#ffd84a", INK, 1.8f);
                    p.Path("M12 40 H48 L44 80 H16 Z", p.Lin("#ff8a8a", "#e0404a"));
                    p.Face(30, 58, 0.55, Mood.Happy);
                    p.Path("M54 56 Q54 38 74 38 Q94 38 94 56 Z", p.Lin("#ffd08a", "#e8a040"));
                    p.Rect(52, 56, 44, 7, 3, "#6fd04a"); p.Rect(54, 62, 40, 8, 3, "#8a4a22"); p.Rect(52, 69, 44, 6, 3, "#ffd84a");
                    p.Path("M54 75 H94 Q94 84 74 84 Q54 84 54 75 Z", p.Lin("#ffd08a", "#e8a040"));
                    p.Circle(66, 46, 1.2, "#fff8e0", null); p.Circle(76, 44, 1.2, "#fff8e0", null); p.Circle(84, 48, 1.2, "#fff8e0", null);
                    break;
                case "set_fruit":
                    p.Path("M66 20 C80 14 96 40 84 56 C74 70 56 72 48 80 C50 64 60 56 62 42 C64 32 60 24 66 20 Z", p.Lin("#fff3a0", "#ffd23f"));
                    p.Line("M66 20 l-3 -6", INK, 3f);
                    p.Path("M28 30 C44 26 52 40 46 54 C42 64 32 72 26 72 C20 72 10 64 8 52 C6 40 14 32 28 30 Z", p.Ball("#ffb0b8", "#ff4f6b", "#c02a3a"));
                    p.Path("M18 28 Q28 18 38 28 Q28 34 18 28 Z", "#6fd04a", INK, 2.2f);
                    foreach (var (x, y) in new[] { (20.0, 44.0), (32.0, 42.0), (26.0, 54.0), (38.0, 54.0), (18.0, 58.0), (30.0, 64.0) }) p.Ellipse(x, y, 1.4, 2, "#fff3a0", null);
                    p.Circle(68, 76, 14, "#ffb066"); p.Circle(68, 76, 10, "#ffe0b0", "#ff9a3a", 1.6f);
                    for (int i = 0; i < 6; i++) { double a = i * Math.PI / 3; p.Line($"M68 76 L{F(68 + Math.Cos(a) * 9)} {F(76 + Math.Sin(a) * 9)}", "#ff9a3a", 1.4f); }
                    break;
                case "set_ocean":
                    Bubbles(p, (24, 22, 6), (34, 12, 4), (80, 20, 5));
                    Fish(p, 40, 46, 24, "#ffb066");
                    Fish(p, 72, 36, 16, "#ff9cc2", 0);
                    Starfish(p, 70, 74, 14, 15);
                    p.Path("M14 92 Q14 70 22 60 Q20 76 26 92 Z M26 92 Q28 74 36 66 Q32 80 34 92 Z", p.Lin("#9be07a", "#3e9b3a"), INK, 2.2f);
                    break;
                case "set_pet":
                    p.Blob(32, 50, 42, 38, "#ffc08a", Mood.Happy, "cat");
                    p.Ellipse(72, 34, 7, 14, "#a0663a", INK, Pen.SW, 20); p.Ellipse(96, 34, 7, 14, "#a0663a", INK, Pen.SW, -20);
                    p.Blob(84, 54, 32, 30, "#e8c8a0", Mood.Joy);
                    p.Ellipse(84, 58, 4, 3, INK, null);
                    p.Paw(50, 84, 14, "#ff8fb8");
                    break;
                case "set_forest":
                    Tree(p, 30, 84, 56);
                    Mushroom(p, 72, 62, 34);
                    p.Ellipse(58, 86, 10, 5, p.Lin("#b6f08a", "#4cbf4a"), INK, 2, -20);
                    p.Ellipse(86, 86, 8, 4, p.Lin("#ffd08a", "#e8a040"), INK, 2, 25);
                    break;
                case "set_sky":
                    Sun(p, 66, 34, 16);
                    Cloud(p, 38, 60, 22);
                    p.Star(20, 22, 8, "#ffe45c");
                    p.Twinkle(86, 70, 6, "#ffffff");
                    break;
                case "set_dream":
                    Moon(p, 46, 40, 26);
                    p.Path("M30 22 Q46 2 66 16 L72 34 Q56 22 36 34 Z", p.Lin("#c7a8ff", "#8a6ad0"));
                    p.Circle(76, 36, 4.5, "#ffffff", INK, 2);
                    p.Star(80, 64, 7, "#ffe45c"); p.Star(18, 62, 5, "#ffe45c");
                    Pillow(p, 50, 80, 50, 16, "#c7d8ff");
                    break;
                case "set_bakery":
                    Cupcake(p, 32, 54, 40);
                    p.Path("M58 70 C54 56 64 46 76 46 C88 46 98 56 94 70 C90 76 62 76 58 70 Z", p.Lin("#ffd08a", "#d0802a"));
                    p.Line("M66 50 Q70 62 66 72 M76 47 Q80 60 76 74 M86 50 Q90 62 86 72", "#a85a20", 1.8f);
                    p.Gloss(68, 54, 4, 2.4, -20, 0.7);
                    break;
                case "setsAll":
                    p.Path("M50 28 Q30 18 10 24 V82 Q30 76 50 86 Q70 76 90 82 V24 Q70 18 50 28 Z", p.Lin("#fffaf2", "#ffe2b8"));
                    p.Line("M50 28 V86", INK, 2.4f);
                    p.Blob(24, 46, 16, 14, PINK, Mood.Happy); p.Star(38, 66, 7, "#8fd0ff"); p.Heart(22, 66, 6);
                    p.Blob(64, 44, 14, 13, MINT, Mood.Joy); p.Blob(80, 48, 14, 13, LEMON, Mood.Wink); p.Star(72, 68, 8);
                    p.Star(50, 14, 10);
                    break;

                // ---- Treasure --------------------------------------------------------------------------------------------
                case "chest1":
                    p.Chest(50, 64, 62, false);
                    p.Path("M24 42 Q50 30 76 42 L76 46 Q50 36 24 46 Z", "#3a2a40", null);
                    p.Circle(42, 42, 3.2, "#ffffff", null); p.Circle(58, 42, 3.2, "#ffffff", null);
                    p.Circle(43, 42.5, 1.6, INK, null); p.Circle(59, 42.5, 1.6, INK, null);
                    p.Text("?", 78, 18, 22, "#ffffff", INK);
                    break;
                case "chest10":
                    p.Chest(50, 66, 70, true);
                    p.Sparkles((16, 28, 6), (86, 30, 5));
                    break;
                case "chest50":
                    p.Chest(30, 78, 40, false, "#b46a34"); p.Chest(70, 78, 40, false, "#c97a3c");
                    p.Chest(50, 46, 40, false, "#d98a4a");
                    p.Sparkles((14, 30, 5), (86, 28, 5));
                    break;
                case "chest200":
                    p.Chest(50, 68, 78, true);
                    p.CoinStack(14, 90, 9, 3); p.CoinStack(86, 90, 9, 4);
                    p.Crown(50, 18, 26);
                    break;
                case "pullEpic":
                    p.Path("M30 58 L14 6 H86 L70 58 Z", "rgba(200,150,255,0.65)", null);
                    p.Chest(50, 72, 58, true, "#9a6ad8", "#ffe45c");
                    p.Gem(50, 30, 16, "#f0e0ff", "#b48cff", "#6a3fc0");
                    break;
                case "pullLegend":
                    p.Path("M30 58 L14 6 H86 L70 58 Z", "rgba(255,230,120,0.75)", null);
                    p.Chest(50, 72, 58, true, "#e0a030", "#fff6c2");
                    p.Star(50, 30, 16);
                    break;
                case "pullRainbow":
                    RainbowArc(p, 50, 56, 44, 16);
                    p.Chest(50, 72, 58, true, "#5cc4ff", "#ffe45c");
                    break;
                case "coins1k":
                    p.Path("M30 72 H70 L66 92 H34 Z", p.Lin("#ff9a7a", "#d0604a"));
                    p.Rect(26, 66, 48, 9, 3, "#e8805a");
                    p.Line("M50 66 Q48 50 50 36", "#3e9b3a", 3.2f);
                    p.Ellipse(36, 48, 10, 6, p.Lin("#b6f08a", "#4cbf4a"), INK, 2.2f, 25);
                    p.Coin(64, 40, 11, 2.6f); p.Coin(46, 24, 10, 2.6f);
                    break;
                case "coins10k":
                    p.Coin(54, 18, 11, 2.6f);
                    Piggy(p, 48, 62, 60);
                    p.Sparkles((84, 30, 5), (14, 40, 4));
                    break;
                case "coins100k":
                    p.CoinStack(30, 90, 14, 4); p.CoinStack(58, 90, 14, 6);
                    p.Coin(80, 72, 12, 2.6f);
                    Pickaxe(p, 72, 32, 30, 30);
                    break;
                case "coins1m":
                    p.Path("M6 90 L34 40 L46 56 L62 24 L94 90 Z", p.Lin("#fff2a6", "#f0a21c"));
                    foreach (var (x, y) in new[] { (30.0, 70.0), (50.0, 62.0), (64.0, 46.0), (74.0, 72.0), (42.0, 80.0), (20.0, 84.0), (58.0, 82.0), (82.0, 84.0) }) p.Circle(x, y, 5, p.Lin("#fff6c2", "#ffc21a"), INK, 1.8f);
                    p.Line("M62 24 V4", INK, 2.6f);
                    p.Path("M62 4 L80 9 L62 14 Z", "#ff5f6b", INK, 2.2f);
                    break;
                case "spin1":
                    Wheel(p, 50, 54, 38);
                    break;
                case "spin10":
                    p.Line("M8 40 Q4 54 10 68 M92 40 Q96 54 90 68", "#ffffff", 3.4f);
                    Wheel(p, 50, 54, 36, 22);
                    p.Sparkles((14, 20, 5), (86, 20, 5));
                    break;
                case "spin30":
                    Wheel(p, 50, 60, 34, 12);
                    p.Blob(50, 24, 26, 22, MINT, Mood.Dizzy);
                    p.Line("M30 14 q-6 -4 -2 -10 M70 14 q6 -4 2 -10", "#ffffff", 2.4f);
                    break;
                case "jackpot":
                    for (int i = 0; i < 8; i++) { double a = i * Math.PI / 4; p.Line($"M{F(50 + Math.Cos(a) * 30)} {F(50 + Math.Sin(a) * 30)} L{F(50 + Math.Cos(a) * 44)} {F(50 + Math.Sin(a) * 44)}", i % 2 == 0 ? "#ffe45c" : "#ff8fb8", 4f); }
                    p.Gem(50, 46, 30);
                    p.Tag(50, 82, "50", "#ffffff", "#c23a68", 16, p.Lin("#ffd0e4", "#ff5f9e"));
                    break;

                // ---- Star Player -----------------------------------------------------------------------------------------
                case "lv5":
                    p.Line("M50 82 V60", "#ffffff", 4f); p.Line("M38 86 L44 66 M62 86 L56 66", "rgba(255,255,255,0.7)", 3f);
                    Cloud(p, 50, 84, 22);
                    p.Star(50, 38, 22);
                    p.Face(50, 41, 0.55, Mood.Happy);
                    break;
                case "lv10":
                    p.Path("M14 80 Q40 62 58 44 L64 52 Q44 70 18 86 Z", "rgba(255,255,255,0.8)", null);
                    p.Path("M20 66 Q38 54 52 42 L56 48 Q40 62 22 72 Z", "rgba(255,240,160,0.9)", null);
                    p.Star(66, 36, 22, null, 15);
                    p.Face(66, 39, 0.55, Mood.Joy);
                    break;
                case "lv20":
                    Ladder(p, 30, 94, 56, 34, 4);
                    p.Star(66, 24, 20);
                    p.Blob(36, 72, 22, 20, PINK, Mood.Happy);
                    break;
                case "lv30":
                    p.Star(50, 52, 40, null, 0, 5, 0.52);
                    p.Face(50, 56, 1.0, Mood.Cool);
                    p.Sparkles((12, 22, 6), (88, 22, 6), (86, 80, 4));
                    break;
                case "lv50":
                    Planet(p, 50, 52, 24);
                    p.Star(16, 18, 7); p.Star(86, 80, 6); p.Twinkle(84, 18, 5); p.Twinkle(14, 82, 4);
                    break;
                case "pass1":
                    p.Path("M50 50 L26 18 L36 16 L50 40 L64 16 L74 18 Z", "rgba(255,245,180,0.9)", null);
                    Gift(p, 50, 66, 56, true);
                    p.Star(50, 26, 10);
                    break;
                case "pass20":
                    p.Path("M10 30 H90 V42 Q82 46 90 50 V74 H10 V50 Q18 46 10 42 Z", p.Lin("#fff4c0", "#ffc83a"));
                    p.Line("M30 32 V72", INK, 1.8f);
                    p.Star(20, 52, 7, "#ff8fb8");
                    p.Text("PASS", 60, 46, 15, "#ffffff", "#c88a00");
                    p.Star(48, 64, 5); p.Star(60, 64, 5); p.Star(72, 64, 5);
                    break;

                // ---- Squish Hop ----------------------------------------------------------------------------------------
                case "hop1":
                    p.Line("M16 70 Q34 6 62 40", "rgba(255,255,255,0.95)", 3f);
                    Cushion(p, 28, 80, 34, 16, "#ff9cc2"); Cushion(p, 74, 80, 34, 16, "#8ee6bf");
                    p.Blob(58, 40, 30, 28, LEMON, Mood.Joy, null, 15);
                    break;
                case "hop10":
                    Cushion(p, 18, 78, 24, 12, "#ff9cc2"); Cushion(p, 50, 78, 24, 12, "#8fd0ff"); Cushion(p, 82, 78, 24, 12, "#ffe27a");
                    p.Line("M18 70 Q34 40 50 70 M50 70 Q66 40 82 70", "rgba(255,255,255,0.95)", 2.6f);
                    p.Blob(50, 40, 26, 24, MINT, Mood.Happy);
                    p.Star(84, 30, 9);
                    break;
                case "hop50":
                    Cape(p, 44, 30, 44, 38, "#ff4f6b");
                    p.Blob(50, 42, 40, 36, SKY, Mood.Proud, null, -10);
                    Cushion(p, 50, 84, 50, 14, "#ffb066");
                    p.Line("M24 70 l-8 6 M76 70 l8 6", "#ffffff", 3f);
                    break;
                case "hop100":
                    Cushion(p, 50, 80, 60, 18, "#ff9cc2");
                    p.Line("M76 70 V18", INK, 2.8f);
                    p.Path("M76 18 L96 24 L76 32 Z", p.Lin("#fff4a8", "#ffb81c"));
                    p.Blob(44, 58, 36, 32, LEMON, Mood.Stars);
                    p.Crown(44, 36, 18);
                    break;
                case "hopStars":
                    Cushion(p, 50, 76, 64, 22, "#8fd0ff");
                    p.Star(24, 40, 12); p.Star(50, 28, 16); p.Star(76, 40, 12);
                    break;
                case "hopBlitz":
                    Bolt(p, 78, 30, 26);
                    p.Blob(44, 60, 42, 38, PINK, Mood.Cool, "bunny");
                    Stopwatch(p, 80, 72, 12);
                    break;

                // ---- Squish Sort -----------------------------------------------------------------------------------------
                case "sort1":
                    Fridge(p, 18, 12, 48, 78, true);
                    p.Blob(42, 38, 22, 18, PINK, Mood.Joy);
                    p.Rect(28, 56, 10, 12, 3, "#ffe27a", INK, 2); p.Rect(44, 58, 10, 10, 3, "#8ee6bf", INK, 2);
                    p.Ellipse(36, 82, 7, 4, "#ff7f7f", INK, 2);
                    break;
                case "sort10":
                    p.Rect(10, 14, 80, 76, 6, p.Lin("#ffffff", "#dff6ff"));
                    for (int r = 0; r < 3; r++)
                    {
                        string[] c = { RED, LEMON, MINT, SKY };
                        p.Line($"M14 {F(40 + r * 24)} H86", "#9fd8ee", 3f);
                        for (int i = 0; i < 4; i++) p.Rect(18 + i * 17, 22 + r * 24, 12, 17, 4, p.Lin(Pen.Lighten(c[r == 1 ? (i + 1) % 4 : i], 0.4), c[r == 1 ? (i + 1) % 4 : i]), INK, 2);
                    }
                    break;
                case "sort25":
                    p.Circle(30, 72, 4, "#ffffff", INK, 2); p.Circle(38, 62, 6, "#ffffff", INK, 2);
                    Cloud(p, 62, 32, 28);
                    p.Line("M44 34 H80", "#9fd8ee", 2.4f);
                    p.Rect(46, 20, 8, 12, 2.5, "#ff7f7f", INK, 1.8f); p.Rect(58, 22, 8, 10, 2.5, "#ffe27a", INK, 1.8f); p.Rect(70, 20, 8, 12, 2.5, "#8ee6bf", INK, 1.8f);
                    p.Blob(26, 82, 32, 26, LILAC, Mood.Wink);
                    break;
                case "sort50":
                    Fridge(p, 26, 30, 48, 62, false, "#c8f0ff");
                    p.Crown(50, 20, 30);
                    p.Circle(40, 52, 4, "#ff7f7f", INK, 1.8f); p.Rect(46, 62, 8, 8, 2, "#ffe27a", INK, 1.8f);
                    p.Sparkles((14, 40, 6), (86, 46, 5));
                    break;
                case "sortStars":
                    p.Group("rotate(-8 50 50)", q =>
                    {
                        q.Rect(18, 14, 64, 72, 4, "#ffffff");
                        q.Rect(24, 20, 52, 46, 2, q.Lin("#dff6ff", "#9fd8ee"), INK, 2);
                        q.Line("M24 44 H76", "#ffffff", 2.4f);
                        q.Rect(30, 28, 8, 14, 2.5, "#ff7f7f", INK, 1.8f); q.Rect(44, 30, 8, 12, 2.5, "#ffe27a", INK, 1.8f); q.Rect(58, 28, 8, 14, 2.5, "#8ee6bf", INK, 1.8f);
                        q.Star(34, 76, 6); q.Star(50, 76, 6); q.Star(66, 76, 6);
                    });
                    p.Circle(50, 12, 5, "#ff5f6b", INK, 2);
                    break;
                case "sortBlitz":
                    Fridge(p, 16, 18, 46, 72, false, "#c8f0ff");
                    Bolt(p, 74, 32, 26);
                    Stopwatch(p, 74, 74, 13);
                    break;

                // ---- Squish Stack ----------------------------------------------------------------------------------------
                case "stack1":
                    Cushion(p, 50, 80, 64, 18, "#ff9f45"); Cushion(p, 50, 62, 48, 16, "#ffe27a"); Cushion(p, 50, 45, 32, 14, "#ff9cc2");
                    p.Sparkles((80, 30, 5));
                    break;
                case "stack10":
                    { string[] c = { "#ff9f45", "#ffe27a", "#8ee6bf", "#8fd0ff", "#ff9cc2" }; for (int i = 0; i < 5; i++) Cushion(p, 50, 86 - i * 14, 64 - i * 10, 13, c[i]); }
                    p.Star(50, 12, 8);
                    break;
                case "stack25":
                    { string[] c = { "#ff9f45", "#8ee6bf", "#8fd0ff", "#ff9cc2" }; for (int i = 0; i < 4; i++) Cushion(p, 50 + (i % 2 == 0 ? 0 : 2), 86 - i * 14, 56 - i * 8, 13, c[i]); }
                    Tube(p, "M30 26 L16 20", SKIN, 5); Tube(p, "M70 26 L84 20", SKIN, 5);
                    p.Blob(50, 26, 32, 26, LEMON, Mood.Wow, null, -8);
                    break;
                case "stack50":
                    { string[] c = { "#ff9f45", "#ffe27a", "#8ee6bf", "#8fd0ff" }; for (int i = 0; i < 4; i++) Cushion(p, 50, 86 - i * 15, 64 - i * 12, 14, c[i]); }
                    p.Crown(50, 28, 26);
                    p.Sparkles((16, 30, 5), (84, 30, 5));
                    break;
                case "stackStars":
                    p.Rect(10, 80, 80, 8, 3, WOOD);
                    for (int i = 0; i < 3; i++) p.Rect(20 + i * 28, 46, 5, 36, 2, BROWN);
                    Cushion(p, 22.5, 74, 22, 9, "#ff9f45"); Cushion(p, 22.5, 64, 16, 9, "#ff9cc2");
                    Cushion(p, 78.5, 74, 22, 9, "#8fd0ff");
                    p.Star(24, 26, 9); p.Star(50, 20, 12); p.Star(76, 26, 9);
                    break;
                case "stackBlitz":
                    { string[] c = { "#ff9f45", "#ffe27a", "#ff9cc2" }; for (int i = 0; i < 3; i++) Cushion(p, 40, 84 - i * 15, 52 - i * 12, 14, c[i]); }
                    Bolt(p, 74, 34, 30);
                    p.Line("M8 50 h10 M6 62 h12", "#ffffff", 3f);
                    break;

                // ---- Squishdoku -----------------------------------------------------------------------------------------
                case "sdk1":
                    Grid(p, 18, 20, 64, 3, (0, 0, PINK), (1, 1, MINT), (2, 2, SKY));
                    p.Circle(76, 76, 14, p.Lin("#b6f08a", "#3eb84a"));
                    p.Line("M69 76 L74 81 L83 70", "#ffffff", 4f);
                    break;
                case "sdk25":
                    Grid(p, 14, 14, 72, 4);
                    p.Blob(23, 24, 13, 12, PINK, Mood.Happy); p.Blob(59, 42, 13, 12, MINT, Mood.Joy); p.Blob(41, 60, 13, 12, SKY, Mood.Wink); p.Blob(77, 78, 13, 12, LEMON, Mood.Happy);
                    break;
                case "sdk100":
                    Grid(p, 30, 42, 52, 4, (0, 0, LILAC), (2, 1, PINK), (1, 3, MINT), (3, 2, SKY));
                    p.Blob(28, 44, 32, 28, PEACH, Mood.Proud);
                    GradCap(p, 28, 28, 30);
                    break;
                case "sdk300":
                    Grid(p, 12, 40, 50, 3, (0, 0, LEMON), (1, 2, LILAC));
                    Bulb(p, 72, 36, 16);
                    break;
                case "sdk600":
                    Grid(p, 18, 52, 64, 4, (0, 0, LILAC), (1, 1, PINK), (2, 2, MINT), (3, 3, SKY));
                    p.Blob(50, 36, 40, 34, "#c8a0e8", Mood.Happy, "bear");
                    Glasses(p, 50, 35, 26);
                    p.Crown(50, 15, 20);
                    break;
                case "sdkPerfect10":
                    Grid(p, 16, 24, 54, 3, (0, 0, MINT), (1, 1, MINT), (2, 2, MINT));
                    p.Path("M74 44 L90 50 V64 Q90 78 74 86 Q58 78 58 64 V50 Z", p.Lin("#bff0ff", "#4a9dff"));
                    p.Line("M67 64 L72 70 L81 58", "#ffffff", 3.6f);
                    p.Sparkles((20, 14, 5), (86, 24, 4));
                    break;
                case "sdkPerfect100":
                    Grid(p, 10, 46, 46, 3, (1, 1, LILAC));
                    p.Gem(64, 40, 28, "#f2e6ff", "#c7a8ff", "#7a4ad0");
                    p.Sparkles((20, 24, 6), (90, 72, 5), (86, 14, 4));
                    break;
                case "sdkBlitz":
                    Grid(p, 12, 26, 56, 3, (0, 2, PINK), (2, 0, SKY));
                    Bolt(p, 78, 34, 28);
                    Stopwatch(p, 76, 78, 13);
                    break;

                // ---- Shh! Sleepover --------------------------------------------------------------------------------------
                case "sleepBed":
                    Bed(p, 50, 60, 42, "#8fb8ff");
                    p.Star(80, 22, 7); Moon(p, 22, 22, 11);
                    break;
                case "sleep1":
                    Moon(p, 74, 24, 14);
                    p.Blob(40, 60, 40, 36, PINK, Mood.Sleepy);
                    p.Path("M20 38 Q36 18 58 34 L56 44 Q40 32 24 46 Z", p.Lin("#8fb8ff", "#4a6ad0"));
                    p.Circle(62, 42, 4.5, "#ffffff", INK, 2);
                    p.Path("M6 70 Q40 58 94 66 L94 92 L6 92 Z", p.Lin("#c7d8ff", "#7f9ae8"));
                    p.Line("M30 64 V92 M58 64 V92", "#6a84d8", 1.6f);
                    break;
                case "sleepHard":
                    Pillow(p, 30, 38, 36, 22, "#c7d8ff", -20); Pillow(p, 70, 52, 36, 22, "#ffd0e4", 18);
                    Feather(p, 54, 20, 9, 30); Feather(p, 16, 66, 8, -40); Feather(p, 86, 22, 7, 70);
                    p.Text("!", 50, 42, 22, "#ffffff", INK);
                    p.Tag(50, 82, "HARD", "#ffffff", INK, 14, p.Lin("#ff8a8a", "#e0444e"));
                    break;
                case "sleepStars":
                    p.Rect(54, 10, 36, 74, 3, p.Lin("#c98a52", "#8a5a30"));
                    p.Circle(60, 50, 2.5, "#ffd23f", INK, 1.6f);
                    p.Path("M54 84 H90 L96 92 H50 Z", "rgba(255,240,150,0.9)", null);
                    p.Path("M6 64 Q24 46 46 58 L48 90 H6 Z", p.Lin("#c7d8ff", "#7f9ae8"));
                    p.Ellipse(26, 52, 9, 5, "#3a3448", null);
                    p.Circle(22, 52, 1.6, "#ffffff", null); p.Circle(30, 52, 1.6, "#ffffff", null);
                    p.Star(16, 22, 7); p.Star(30, 14, 8); p.Star(44, 22, 7);
                    break;
                case "sleepPerfect":
                    p.Path("M10 72 Q18 38 50 40 Q82 38 90 72 L90 88 H10 Z", p.Lin("#d0c0ff", "#8a6ad0"));
                    p.Path("M24 56 Q50 46 76 56", "none", "#7a5ac0", 2f);
                    p.Path("M10 88 H90", "none", INK, 0);
                    p.Text("Z", 62, 26, 16, "#ffffff", NAVY); p.Text("z", 76, 14, 12, "#ffffff", NAVY);
                    p.Sparkles((24, 30, 6), (14, 18, 4));
                    break;
                case "sleepBlitz10":
                    Sun(p, 50, 64, 20);
                    p.Blob(28, 70, 26, 22, LILAC, Mood.Sleepy); p.Blob(72, 70, 26, 22, PINK, Mood.Sleepy);
                    p.Path("M4 72 Q28 60 50 70 Q72 60 96 72 L96 96 H4 Z", p.Lin("#c7d8ff", "#7f9ae8"));
                    p.Line("M30 74 V96 M70 74 V96", "#6a84d8", 1.6f);
                    Moon(p, 18, 20, 9); p.Star(84, 16, 5); p.Twinkle(66, 12, 4);
                    break;
                case "sleepBlitz":
                    Moon(p, 52, 46, 36, p.Lin("#fff6c2", "#ffcc33"));
                    p.Blob(40, 60, 30, 28, "#b48cff", Mood.Wow, "cat");
                    Stopwatch(p, 80, 76, 12);
                    p.Star(86, 20, 6); p.Twinkle(16, 20, 5);
                    break;

                // ---- Feeding Time ----------------------------------------------------------------------------------------
                case "feed1":
                    p.Blob(38, 60, 46, 42, MINT, Mood.Yum);
                    Apple(p, 76, 52, 15, true);
                    break;
                case "feed50":
                    Plate(p, 50, 74, 40);
                    Apple(p, 34, 60, 11); Cupcake(p, 62, 62, 22);
                    p.Path("M42 72 L54 50 Q58 48 60 52 L48 74 Z", p.Lin("#ffb066", "#ff8a2a"), INK, 2.2f);
                    p.Path("M54 50 l2 -7 M57 50 l5 -5", "#4cbf4a", INK, 2f);
                    break;
                case "feed250":
                    p.Blob(36, 62, 40, 36, MILK, Mood.Joy);
                    ChefHat(p, 36, 38, 30);
                    p.Path("M58 80 Q58 54 78 54 Q98 54 98 80 Z", p.Lin("#ffffff", "#c9d3df"));
                    p.Circle(78, 52, 3.5, "#cfd8e4", INK, 2);
                    p.Rect(54, 78, 48, 6, 3, "#c9d3df");
                    break;
                case "feedFav":
                    p.Heart(80, 22, 8); p.Heart(18, 28, 6);
                    p.Blob(44, 62, 46, 42, PINK, Mood.Love);
                    Cupcake(p, 76, 64, 26);
                    break;
                case "feedFull":
                    p.Blob(50, 54, 64, 56, PEACH, Mood.Joy);
                    p.Ellipse(50, 70, 14, 9, "rgba(255,255,255,0.5)", null);
                    p.Rect(18, 84, 64, 10, 5, "#ffffff");
                    p.Rect(20, 86, 60, 6, 3, p.Lin("#ff9cc2", "#ff5f9e", 90), null);
                    p.Heart(16, 89, 7);
                    break;

                // ---- Bubble Scrub -----------------------------------------------------------------------------------------
                case "scrub1":
                    p.Blob(42, 60, 50, 44, MINT, Mood.Joy);
                    Cloud(p, 34, 36, 13); Cloud(p, 54, 40, 9);
                    p.At(76, 66, 1, q =>
                    {
                        q.Rect(-13, -9, 26, 18, 5, q.Lin("#fff59a", "#ffc83a"));
                        q.Circle(-6, -2, 2.2, "#e0a800", null); q.Circle(3, 3, 2.6, "#e0a800", null); q.Circle(7, -4, 1.8, "#e0a800", null);
                    }, -25);
                    Bubbles(p, (84, 40, 6), (90, 26, 4), (16, 80, 5));
                    break;
                case "scrub10":
                    p.Blob(50, 54, 40, 36, PINK, Mood.Wow);
                    p.Circle(50, 50, 33, "rgba(220,245,255,0.3)", "#7fb8e0", 2.6f);
                    p.Path("M28 30 Q36 20 48 19", "none", "#ffffff", 3.4f);
                    Bubbles(p, (86, 76, 7), (14, 78, 5), (84, 20, 5), (18, 16, 3.5));
                    break;
                case "scrub50":
                    p.Blob(50, 62, 54, 46, PEACH, Mood.Sleepy);
                    p.Path("M24 44 Q22 20 50 18 Q78 20 76 44 Q62 36 50 38 Q38 36 24 44 Z", p.Lin("#ffffff", "#ffd0e4"));
                    p.Path("M50 18 Q64 8 72 16 Q62 18 58 26 Z", p.Lin("#ffffff", "#ffd0e4"));
                    p.Line("M34 30 Q50 24 66 30", "#ff9cc2", 2f);
                    p.Circle(14, 82, 8, "#b8ec8a", "#4f9a3a", 2.2f); p.Circle(14, 82, 4.5, "#e8ffd0", null);
                    p.Circle(86, 82, 8, "#b8ec8a", "#4f9a3a", 2.2f); p.Circle(86, 82, 4.5, "#e8ffd0", null);
                    p.Sparkles((86, 34, 5), (14, 40, 4));
                    break;
                case "scrubFive":
                    p.Blob(30, 50, 24, 22, PINK, Mood.Joy); p.Blob(50, 44, 26, 24, SKY, Mood.Wow); p.Blob(70, 50, 24, 22, LEMON, Mood.Joy);
                    p.Blob(14, 82, 18, 16, LILAC, Mood.Happy); p.Blob(86, 82, 18, 16, MINT, Mood.Happy);
                    Tub(p, 50, 66, 66);
                    Bubbles(p, (24, 58, 5), (42, 58, 4), (60, 57, 5), (78, 58, 4));
                    Duck(p, 80, 30, 14);
                    break;
                case "scrubSquad":
                    p.Blob(22, 64, 30, 28, PINK, Mood.Proud); p.Blob(50, 58, 34, 32, SKY, Mood.Proud); p.Blob(78, 64, 30, 28, MINT, Mood.Proud);
                    p.Rect(10, 80, 80, 10, 5, p.Lin("#ffffff", "#ffd0e4"));
                    p.Twinkle(36, 30, 6); p.Twinkle(66, 26, 5); p.Twinkle(88, 40, 4); p.Twinkle(12, 40, 4);
                    p.Gloss(44, 46, 5, 3); p.Gloss(16, 54, 4, 2.5); p.Gloss(72, 54, 4, 2.5);
                    break;

                // ---- Yard Games -------------------------------------------------------------------------------------------
                case "y_hoop":
                    p.Rect(54, 8, 36, 28, 3, "#ffffff"); p.Rect(64, 16, 16, 12, 1, "none", "#ff5f6b", 2.2f);
                    p.Path("M58 34 L62 52 H82 L86 34", "none", "#ffffff", 2.4f);
                    p.Line("M62 40 L82 40 M64 46 H80 M66 34 L70 52 M78 34 L74 52", "#ffffff", 1.4f);
                    p.Ellipse(72, 34, 15, 4, "none", "#ff6b2a", 3.4f);
                    p.Line("M14 76 Q30 30 62 26", "rgba(255,255,255,0.9)", 2.4f);
                    Ball(p, 30, 72, 13, "basket");
                    break;
                case "y_dunk":
                    p.Rect(80, 8, 9, 46, 2, "#ffffff"); p.Line("M80 40 H72", INK, 3f);
                    p.Path("M42 44 L46 62 H66 L70 44", "none", "#ffffff", 2.4f);
                    p.Line("M46 50 H66 M48 56 H64 M50 44 L54 62 M62 44 L58 62", "#ffffff", 1.4f);
                    Ball(p, 56, 26, 12, "basket");
                    p.Ellipse(56, 44, 15, 4, "none", "#ff6b2a", 3.4f);
                    p.Line("M38 10 V22 M74 4 V14", "rgba(255,255,255,0.9)", 2.4f);
                    p.Coin(22, 70, 9); p.Coin(36, 84, 7);
                    p.Text("x2", 76, 80, 16, "#ffe27a", INK);
                    break;
                case "y_climb":
                    {
                        (double x, double y, double k)[] hoops = { (28, 82, 1), (70, 56, 0.82), (34, 30, 0.66) };
                        foreach (var (x, y, k) in hoops)
                        {
                            p.Rect(x - 12 * k, y - 22 * k, 24 * k, 15 * k, 2, "#ffffff", INK, 2.4f);
                            p.Path($"M{F(x - 11 * k)} {F(y)} L{F(x - 7 * k)} {F(y + 11 * k)} H{F(x + 7 * k)} L{F(x + 11 * k)} {F(y)}", "none", "#ffffff", 2f);
                            p.Ellipse(x, y, 12 * k, 3.4 * k, "none", "#ff6b2a", 3f);
                        }
                    }
                    p.Path("M30 70 Q42 34 66 46", "none", "rgba(255,255,255,0.9)", 2.2f, " stroke-dasharray=\"4 4\"");
                    Ball(p, 72, 18, 9, "basket");
                    p.Path("M84 52 V30 M78 36 L84 28 L90 36", "none", "#ffffff", 3f);
                    break;
                case "y_soccer":
                    p.Path("M8 24 H92 V88 H8 Z", "rgba(255,255,255,0.3)", "#ffffff", 4f);
                    for (int i = 1; i < 6; i++) p.Line($"M{F(8 + i * 14)} 24 V88", "rgba(255,255,255,0.6)", 1.4f);
                    for (int i = 1; i < 4; i++) p.Line($"M8 {F(24 + i * 16)} H92", "rgba(255,255,255,0.6)", 1.4f);
                    Ball(p, 76, 38, 13, "soccer");
                    p.Line("M24 80 Q44 60 60 46", "rgba(255,255,255,0.95)", 2.4f);
                    break;
                case "y_hop":
                    {
                        (double x, double y, string t)[] sq = { (38, 78, "1"), (38, 58, "2"), (26, 38, "3"), (50, 38, "4"), (38, 18, "5") };
                        foreach (var (x, y, t) in sq) { p.Rect(x - 11, y - 10, 22, 20, 3, "#fffaf2", "#ff8fb8", 2.6f); p.Text(t, x, y, 12, "#ff5f9e", null); }
                    }
                    p.Blob(74, 56, 30, 28, LEMON, Mood.Joy, null, 10);
                    p.Line("M66 78 l-4 6 M82 78 l4 6", INK, 2.6f);
                    break;
                case "y_tramp":
                    p.Ellipse(50, 80, 38, 9, "#3a3448");
                    p.Ellipse(50, 78, 38, 9, "none", "#4a9dff", 4f);
                    p.Line("M18 82 L14 92 M82 82 L86 92 M50 88 V94", INK, 3f);
                    p.Line("M42 68 L38 58 M58 68 L62 58", "#ffffff", 2.4f);
                    p.Blob(50, 30, 32, 30, SKY, Mood.Joy);
                    p.Sparkles((18, 20, 5), (84, 26, 5));
                    break;
                case "y_slide":
                    p.Rect(10, 18, 6, 56, 2, "#ff7f7f"); p.Rect(22, 18, 6, 56, 2, "#ff7f7f");
                    for (int i = 0; i < 4; i++) p.Line($"M12 {F(26 + i * 12)} H26", INK, 2.2f);
                    p.Path("M16 18 Q50 22 66 66 L58 70 Q44 32 16 28 Z", p.Lin("#fff3a0", "#ffc83a"));
                    p.Ellipse(74, 78, 24, 9, p.Lin("#bff0ff", "#5cc4ff"));
                    p.Path("M62 72 Q60 56 66 50 Q68 62 72 70 Z M80 70 Q86 58 92 56 Q88 66 84 74 Z", "#bff0ff", INK, 2f);
                    Bubbles(p, (66, 44, 3), (90, 48, 3));
                    break;
                case "y_corn":
                    p.Path("M16 84 L32 30 H68 L84 84 Z", p.Lin("#ffd08a", "#d0802a"));
                    p.Ellipse(50, 44, 9, 5, "#3a2a20", INK, 2.2f);
                    p.Line("M20 76 H80", "#ff5f6b", 3f);
                    p.Rect(60, 64, 18, 14, 4, "#5cc4ff", INK, 2.4f);
                    p.Rect(38, 12, 18, 14, 4, "#ff5f6b", INK, 2.4f);
                    p.Line("M47 26 Q48 34 50 40", "rgba(255,255,255,0.9)", 2f);
                    break;
                case "y_pong":
                    p.Rect(8, 64, 84, 10, 3, "#3eb88a");
                    p.Line("M50 60 V74", "#ffffff", 3f);
                    Paddle(p, 22, 40, 22, -30, "#ff5f6b"); Paddle(p, 80, 38, 22, 30, "#4a9dff");
                    Ball(p, 52, 30, 6, "pong");
                    p.Line("M34 36 Q44 22 46 30", "rgba(255,255,255,0.9)", 2f);
                    break;
                case "yardAll":
                    p.Rect(46, 20, 8, 72, 2, p.Lin("#c98a52", "#8a5a30"));
                    Sign(p, 54, 28, 36, 14, "#ff9cc2"); Sign(p, 46, 48, 36, 14, "#8fd0ff", 0, true); Sign(p, 54, 68, 34, 14, "#ffe27a");
                    p.Ellipse(50, 92, 18, 4, "#6cc94f");
                    break;
                case "yardToys":
                    p.Rect(14, 50, 72, 40, 6, p.Lin("#ff9cc2", "#e0608e"));
                    p.Rect(10, 44, 80, 12, 5, p.Lin("#ffc0d8", "#ff8fb8"));
                    Ball(p, 30, 38, 12, "basket"); Paddle(p, 54, 32, 16, 15, "#4a9dff"); Ball(p, 74, 40, 11, "soccer");
                    p.Star(50, 72, 9);
                    break;

                // ---- My House: the rooms ---------------------------------------------------------------------------------
                case "v_kitchen":
                    p.Rect(14, 52, 72, 40, 4, p.Lin("#ffffff", "#e0e8f2"));
                    p.Rect(20, 62, 60, 22, 3, "#3a3448"); p.Rect(24, 66, 52, 14, 2, "rgba(255,160,80,0.5)", null);
                    p.Rect(10, 46, 80, 8, 3, "#cfd8e4");
                    p.Path("M30 46 V30 Q30 24 36 24 H64 Q70 24 70 30 V46 Z", p.Lin("#ff9a8a", "#e0404a"));
                    p.Rect(26, 22, 48, 6, 3, "#ff7f7f"); p.Rect(46, 16, 8, 6, 3, "#ff7f7f");
                    Steam(p, 50, 12, 6);
                    break;
                case "v_bathroom":
                    Bubbles(p, (20, 60, 9), (80, 56, 11), (30, 30, 6), (72, 24, 5), (50, 82, 7));
                    Duck(p, 50, 56, 50);
                    break;
                case "v_bedroom":
                    Lamp(p, 76, 88, 50, "#ffd0e4");
                    p.Path("M6 70 Q8 56 22 58 L40 62 Q46 64 44 72 Q42 78 34 76 L14 78 Q6 78 6 70 Z", p.Lin("#ffffff", "#ffc0d8"));
                    p.Ellipse(14, 58, 4, 9, "#ffc0d8", INK, 2.4f, -20); p.Ellipse(22, 56, 4, 9, "#ffc0d8", INK, 2.4f, 10);
                    p.Circle(18, 66, 1.6, INK, null); p.Circle(24, 66, 1.6, INK, null);
                    p.Path("M20 90 Q22 78 36 80 L54 84 Q60 86 58 92 H24 Q20 92 20 90 Z", p.Lin("#ffffff", "#c0d8ff"));
                    p.Star(52, 22, 7); Moon(p, 32, 26, 10);
                    break;
                case "v_backyard":
                    Tree(p, 38, 92, 72);
                    p.Line("M52 46 V68 M64 46 V68", INK, 2f);
                    p.Ellipse(58, 74, 10, 6, "#3a3448", INK, 2.2f);
                    p.Ellipse(58, 74, 5, 3, "#6cc94f", null);
                    Sun(p, 82, 18, 9);
                    break;
                case "v_dance":
                    for (int i = 0; i < 6; i++) { double a = (40 + i * 20) * Math.PI / 180; p.Path($"M50 40 L{F(50 + Math.Cos(a) * 60)} {F(40 + Math.Sin(a) * 60)} L{F(50 + Math.Cos(a + 0.12) * 60)} {F(40 + Math.Sin(a + 0.12) * 60)} Z", i % 2 == 0 ? "rgba(255,150,220,0.5)" : "rgba(140,220,255,0.5)", null); }
                    DiscoBall(p, 50, 40, 24);
                    p.Twinkle(18, 24, 6); p.Twinkle(84, 20, 5); p.Twinkle(82, 70, 5);
                    break;
                case "v_movie":
                    Clapper(p, 50, 52, 68);
                    p.Star(84, 18, 7);
                    break;
                case "v_beach":
                    Sun(p, 78, 22, 11);
                    Umbrella(p, 40, 40, 38);
                    p.Path("M4 84 Q50 70 96 84 V96 H4 Z", p.Lin("#fff0c0", "#f0c870"));
                    Wave(p, 4, 96, 80, 6, "#5cc4ff");
                    p.Path("M4 86 Q50 74 96 86 V96 H4 Z", p.Lin("#fff0c0", "#f0c870"));
                    Starfish(p, 70, 88, 6, 10);
                    break;

                // ---- My House: the Catalog -------------------------------------------------------------------------------
                case "buy1":
                    p.Path("M36 34 Q36 18 50 18 Q64 18 64 34", "none", INK, 3.4f);
                    p.Path("M24 34 H76 L80 88 H20 Z", p.Lin("#ffb0d0", "#ff5f9e"));
                    p.Heart(50, 60, 12, p.Lin("#ffffff", "#ffe0ee"));
                    p.Sparkles((14, 26, 5), (86, 30, 5));
                    break;
                case "buy10":
                    p.Path("M22 84 V46 Q22 30 40 30 H60 Q78 30 78 46 V84 Z", p.Lin("#c7e8ff", "#5cc4ff"));
                    p.Rect(14, 54, 16, 30, 6, "#4a9dff"); p.Rect(70, 54, 16, 30, 6, "#4a9dff");
                    p.Rect(26, 62, 48, 16, 5, "#8fd0ff");
                    p.Rect(20, 84, 6, 8, 2, BROWN); p.Rect(74, 84, 6, 8, 2, BROWN);
                    Lamp(p, 88, 54, 30, "#ffe27a");
                    break;
                case "buy50":
                    p.Path("M50 14 C80 14 94 36 88 56 C84 70 70 66 66 74 C62 84 70 90 56 90 C28 90 8 70 10 48 C12 28 28 14 50 14 Z", p.Lin("#ffe8c8", "#e8b880"));
                    p.Circle(30, 40, 7, "#ff5f6b", INK, 2); p.Circle(48, 28, 7, "#ffe45c", INK, 2); p.Circle(68, 32, 7, "#6fe0a0", INK, 2); p.Circle(76, 50, 7, "#5cc4ff", INK, 2); p.Circle(28, 62, 7, "#b98cff", INK, 2);
                    p.Ellipse(54, 70, 6, 5, "#e8b880", INK, 2);
                    break;
                case "buy150":
                    House(p, 50, 56, 62, "#fff4e6", "#ff7f9f");
                    p.Rect(20, 50, 14, 34, 3, p.Lin("#ffffff", "#ffe8c8")); p.Rect(66, 50, 14, 34, 3, p.Lin("#ffffff", "#ffe8c8"));
                    p.Heart(18, 22, 7); p.Heart(84, 20, 8);
                    p.Ellipse(50, 90, 40, 5, "#6cc94f");
                    break;
                case "buyLegend":
                    p.Line("M50 6 V22", INK, 2.6f);
                    p.Ellipse(50, 30, 30, 9, p.Lin("#fff6c2", "#ffb81c"));
                    for (int i = -2; i <= 2; i++) { p.Line($"M{F(50 + i * 13)} 36 Q{F(50 + i * 13)} 52 {F(50 + i * 9)} 58", "#ffcc33", 2.4f); p.Path($"M{F(50 + i * 9)} 58 l-3 6 l3 6 l3 -6 Z", "#bff0ff", INK, 1.6f); }
                    for (int i = -2; i <= 2; i++) { p.Rect(50 + i * 13 - 2.5, 16, 5, 12, 2, "#fff8f0", INK, 1.8f); p.Path($"M{F(50 + i * 13)} 9 q3 4 0 7 q-3 -3 0 -7 Z", "#ffb81c", null); }
                    p.Sparkles((14, 50, 6), (86, 48, 6), (20, 80, 4), (80, 82, 4));
                    break;
                case "buyRooms":
                    p.Rect(10, 16, 80, 70, 4, "#fffaf2");
                    {
                        string[] c = { "#ffd0e4", "#fff0b0", "#c8f0ff", "#e0d0ff", "#c8f5d8", "#ffd8b8", "#d0e0ff", "#fff4c0" };
                        for (int i = 0; i < 8; i++) { double x = 10 + (i % 4) * 20, y = 16 + (i / 4) * 35; p.Rect(x + 2, y + 2, 16, 31, 2, c[i], INK, 1.8f); p.Path($"M{F(x + 5)} {F(y + 20)} l4 4 l7 -9", "none", "#3eb84a", 2.4f); }
                    }
                    p.Rect(10, 16, 80, 70, 4, "none");
                    break;
                case "reno1":
                    p.Rect(8, 14, 84, 74, 4, "#fff4e6");
                    p.Path("M8 30 H64 V48 H8 Z", "#ff9cc2", null);
                    p.Rect(8, 14, 84, 74, 4, "none");
                    Roller(p, 72, 36, 40, "#ff9cc2");
                    p.Path("M30 48 q2 6 0 10 q-2 -4 0 -10 Z", "#ff9cc2", INK, 1.6f);
                    break;
                case "reno25":
                    p.Blob(46, 64, 46, 40, PEACH, Mood.Proud);
                    p.Path("M24 46 Q24 22 46 22 Q68 22 68 46 Z", p.Lin("#fff3a0", "#ffc21a"));
                    p.Rect(18, 44, 58, 7, 3, "#ffc21a");
                    p.Rect(42, 20, 8, 16, 3, "#ffe27a", INK, 2);
                    Hammer(p, 80, 58, 30, 30);
                    break;

                // ---- My House: things to do -----------------------------------------------------------------------------
                case "bath":
                    p.Blob(50, 46, 40, 36, PINK, Mood.Joy);
                    Tub(p, 50, 64, 62);
                    Bubbles(p, (26, 52, 7), (38, 48, 5), (70, 50, 7), (80, 42, 5), (60, 26, 4));
                    p.Line("M86 34 V20 Q86 14 80 14 H72", INK, 3f);
                    break;
                case "nap":
                    Pillow(p, 46, 66, 70, 30, "#c7d8ff");
                    p.Blob(44, 54, 44, 34, LILAC, Mood.Sleepy, null, -6);
                    p.Text("Z", 76, 30, 16, "#ffffff", NAVY); p.Text("z", 88, 16, 11, "#ffffff", NAVY);
                    break;
                case "cook":
                    Steam(p, 46, 28, 6);
                    Pan(p, 40, 56, 50);
                    p.Path("M16 78 Q30 74 44 80", "none", "#ffffff", 0);
                    p.Sparkles((84, 70, 5));
                    break;
                case "dance":
                    Note(p, 20, 34, 10); Note(p, 80, 24, 9, "#5cc4ff");
                    Tube(p, "M34 54 L18 44", SKIN, 6); Tube(p, "M66 54 L82 66", SKIN, 6);
                    p.Blob(50, 58, 40, 38, LEMON, Mood.Joy, null, -12);
                    p.Line("M38 78 L34 90 M60 78 L68 88", INK, 3f);
                    break;
                case "movie":
                    Popcorn(p, 36, 56, 44);
                    Glasses3D(p, 70, 72, 34);
                    p.Star(82, 26, 8);
                    break;
                case "tv":
                    Tv(p, 50, 56, 66);
                    p.Path("M26 48 L34 42 L34 56 Z", "#ffffff", null);
                    p.Blob(40, 52, 18, 16, PINK, Mood.Happy);
                    break;
                case "vac":
                    p.Ellipse(50, 74, 40, 12, "#3a3448");
                    p.Ellipse(50, 68, 40, 14, p.Lin("#f2f6fb", "#aebccd"));
                    p.Circle(50, 66, 5, "#5cc4ff", INK, 2);
                    p.Line("M20 80 l-8 4 M80 80 l8 4", "#ffffff", 2.4f);
                    p.Blob(50, 46, 34, 30, MINT, Mood.Cool);
                    break;
                case "kick":
                    p.Blob(34, 58, 42, 40, ORANGE, Mood.Proud, null, -8);
                    Tube(p, "M48 76 L60 80", ORANGE, 7);
                    Ball(p, 76, 66, 13, "beach");
                    p.Line("M90 54 l6 -4 M92 66 h7 M90 78 l6 4", "#ffffff", 3f);
                    break;
                case "shell":
                    p.Path("M4 76 Q50 64 96 76 V96 H4 Z", p.Lin("#fff0c0", "#f0c870"));
                    Shell(p, 36, 48, 22, "#ffc4b8");
                    Starfish(p, 72, 58, 16, 10);
                    Shell(p, 18, 82, 8, "#c8e8ff"); Shell(p, 86, 84, 7, "#ffe8a0");
                    break;
                case "fish":
                    p.Line("M14 88 L68 14", INK, 5f); p.Line("M14 88 L68 14", "#a0663a", 2.6f);
                    p.Line("M68 14 Q80 30 76 54", INK, 1.4f);
                    Fish(p, 74, 68, 20, "#5cc4ff", -70);
                    Wave(p, 4, 96, 90, 6, "#8fd0ff");
                    break;
                case "surf":
                    Wave(p, 4, 96, 74, 24, "#5cc4ff");
                    p.Group("rotate(-16 50 54)", q => { q.Ellipse(50, 60, 34, 7, q.Lin("#fff3a0", "#ff9f45", 90)); q.Line("M20 60 H80", "#ff5f6b", 2f); });
                    p.Blob(50, 42, 30, 28, PINK, Mood.Joy, null, -10);
                    break;
                case "water":
                    Flower(p, 30, 46, 14, "#ff9cc2");
                    p.Line("M30 60 V84", "#3e9b3a", 3.4f);
                    p.Ellipse(22, 72, 7, 4, p.Lin("#b6f08a", "#4cbf4a"), INK, 2, -30);
                    p.Path("M16 84 H44 L41 94 H19 Z", "#e8805a");
                    Can(p, 66, 40, 40);
                    p.Line("M86 30 l-4 8 M92 38 l-5 8", "#5cc4ff", 2.6f);
                    break;
                case "dj":
                    Speaker(p, 36, 56, 52);
                    p.Line("M66 40 Q74 56 66 72 M76 32 Q88 56 76 80", "#ffffff", 3.4f);
                    Note(p, 84, 30, 9);
                    break;
                case "game":
                    Dice(p, 34, 56, 30, 5, -14, "#ffe0ee"); Dice(p, 66, 64, 26, 3, 12, "#dff6ff");
                    p.Star(70, 26, 9); p.Twinkle(22, 24, 5);
                    break;
                case "happy":
                    p.Blob(24, 46, 26, 24, PINK, Mood.Joy); p.Blob(76, 46, 26, 24, SKY, Mood.Joy);
                    p.Blob(38, 70, 28, 26, LEMON, Mood.Love); p.Blob(64, 70, 28, 26, MINT, Mood.Joy);
                    p.Heart(50, 20, 12);
                    break;

                default:
                    p.Star(50, 50, 30);
                    return false;
            }
            return true;
        }
    }
}
