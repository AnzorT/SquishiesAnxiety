// A look of its own for every player level (the user, 2026-12-08: "in each level i want there to be a different art
// style"): the level crest of levels 1-50, each with its frame, its medallion (a colour and a pattern), what's on its
// sides (wings, leaves, fins, flames...), what's on top (a star, a crown, a sprout...), what shines behind it and its
// LEVEL ribbon. Level 50's look stays from there on.
//
// All of it is plain SVG in the crest's viewBox, 0 0 120 104 (the menu's exported crest: the medallion's middle at
// 60 58, the XP ring at r 27.2 over the band r 23-31, the ribbon where HudArt.CrestText's ring clip expects it), drawn
// with shapes and gradients only: no filter, mask or group opacity (OPTIMIZATION.md: a picture drawn once, in one pass).
// Plain C#, no Unity: the menu's crest (MenuView.Hud), the LEVEL UP screen (Screens/LevelUp) and tools/unity/levelup-test
// draw the same markup.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SquishSquad.Ui;

namespace SquishSquad.Menu
{
    public static class LevelLooks
    {
        public const int Count = 50;
        public const float BoxW = 120, BoxH = 104, Cx = 60, Cy = 58;

        public enum Frame { Round, Squircle, Scallop, Petal, Flower, Hex, Oct, Shield, Heart, Gear, Cloud, Diamond, Burst, Spiky, Drop, Crystal, Shell }
        public enum Side { None, Wings, Leaves, Laurel, Fins, Flames, Crystals, Clouds, Butterfly, Dragon, Phoenix, Candy, Bubbles, Bug, Streamers }
        public enum Top { None, Star, Crown, BigCrown, Heart, Gem, Sprout, Flame, Moon, Bow, Cherry, Horn, Snowflake, Bolt, Sun, Pearl, Mushroom, Antennae, Starfish, Flower, Planet, Horns, Crest, Halo, Bubble, Sparkle }
        public enum Pattern { None, Dots, Stripes, Swirl, Stars, Hearts, Sprinkles, Waves, Scales, Grain, Crack, Bubbles, Nebula, Rainbow, Facets, Stitch, Honeycomb, Frost, Zigzag, Eye, Prism, SunRays }
        public enum Back { None, Glow, Rays, Stars, RaysGlow }

        /// <summary>One level's look. Colours run light to dark; Frame's and Band's top to bottom.</summary>
        public sealed class Look
        {
            public string Name;
            public Frame Frame; public int N;          // N: bumps, petals, points or teeth (0: the shape's own)
            public Side Side; public Top Top; public Pattern Pattern; public Back Back;
            public string[] Metal;                     // the frame (4)
            public string[] Band;                      // the band round the medallion (3; null: Metal's)
            public string[] Orb;                       // the medallion, middle out (3)
            public string[] SideC;                     // the side pieces (3)
            public string[] TopC;                      // the topper (3)
            public string[] Rib;                       // the ribbon (3) and its tails (Rib[2])
            public string RibText = "#3d1268";
            public string PatternC = "rgba(255,255,255,0.5)";
            public string Ink = "#6b4426";
            public string GlowC;                       // Back's colour
            public int Studs;                          // studs on the band
            public string StudC = "#fff4c8";
            public int Sparkles;
        }

        // ---- the palettes --------------------------------------------------------------------------------------------
        static string[] P(params string[] c) => c;
        static readonly string[] GOLD = P("#fffbe0", "#ffd85a", "#f0a21c", "#b8640a");
        static readonly string[] SILVER = P("#ffffff", "#e2e8f0", "#a8b4c4", "#6a7688");
        static readonly string[] RIB_GOLD = P("#fff6c8", "#ffd85a", "#f7b02e");
        static readonly string[] CREAM = P("#fffaf0", "#fff0d6", "#e8c896");
        static readonly string[] LEAF = P("#d8ffa8", "#8ad04a", "#4a8a1e");
        static readonly string[] RAINBOW_WING = P("#fff4fc", "#ffd8a8", "#b88af0");
        static readonly string[] RAINBOW = P("#ff6b6b", "#ffb347", "#ffe66d", "#7bd88f", "#5ab8ff", "#b18cff");

        static Look L(string name, Frame f, Side side, Top top, Pattern pat, string[] metal, string[] orb, string[] rib, Back back = Back.None, int n = 0) =>
            new Look { Name = name, Frame = f, N = n, Side = side, Top = top, Pattern = pat, Back = back, Metal = metal, Orb = orb, Rib = rib, SideC = CREAM, TopC = P(metal[0], metal[1], metal[2]) };

        static readonly Look[] LOOKS = Build();

        static Look[] Build()
        {
            var a = new List<Look>();
            // 1-5: humble beginnings
            a.Add(With(L("Cardboard", Frame.Squircle, Side.None, Top.None, Pattern.Stripes, P("#f2d3a2", "#ddb27a", "#bf8c50", "#8a5a2a"), P("#f6dfb4", "#d9b07a", "#a87a44"), P("#fbeccc", "#e6c38e", "#b98a52")), l => { l.PatternC = "rgba(138,90,42,0.22)"; l.RibText = "#6b4426"; }));
            a.Add(With(L("Twig", Frame.Round, Side.Leaves, Top.Sprout, Pattern.Grain, P("#f0c48a", "#c98c50", "#9e6634", "#6a4020"), P("#f6d6a4", "#d8a468", "#a06c38"), P("#e6ffc0", "#9ad85c", "#5a9a2a")), l => { l.SideC = LEAF; l.TopC = LEAF; l.PatternC = "rgba(106,64,32,0.35)"; l.RibText = "#2e5a10"; }));
            a.Add(With(L("Felt", Frame.Scallop, Side.None, Top.Heart, Pattern.Stitch, P("#ffe0ea", "#f9b4c8", "#e8849f", "#b5536f"), P("#fffaf2", "#fbe8d4", "#e8c8a8"), P("#ffe6ee", "#f9a8c0", "#d8708e"), n: 12), l => { l.TopC = P("#ffb0b8", "#ff5a6a", "#c82a3c"); l.PatternC = "#c86a88"; l.Studs = 4; l.StudC = "#ffffff"; l.RibText = "#7a2040"; }));
            a.Add(With(L("Pebble", Frame.Hex, Side.None, Top.None, Pattern.Crack, P("#eeeeea", "#cdcbc4", "#a29f96", "#6d6a62"), P("#d8eab8", "#98ba72", "#5d7d3e"), P("#f2f2ee", "#cfcdc6", "#9a978e")), l => { l.PatternC = "rgba(40,60,20,0.35)"; l.Studs = 6; l.StudC = "#e8e6e0"; l.RibText = "#3e3c36"; }));
            a.Add(With(L("Copper", Frame.Round, Side.Wings, Top.Star, Pattern.Dots, P("#ffd9b8", "#ec9a62", "#bc6630", "#7a3a14"), P("#d2f6ea", "#62c8aa", "#2a7d68"), P("#ffe2c8", "#f0a470", "#c06a34")), l => { l.SideC = P("#fff4e4", "#f6d2a8", "#d69a62"); l.Studs = 8; l.StudC = "#ffe2c4"; l.RibText = "#5a2a0a"; }));
            // 6-10: the garden
            a.Add(With(L("Sprout", Frame.Petal, Side.Leaves, Top.Sprout, Pattern.Dots, P("#ecffc4", "#ade462", "#6cb32e", "#3e7a18"), P("#fffbd0", "#ffd84a", "#e0a416"), P("#eaffc8", "#a6e060", "#62a82c"), n: 8), l => { l.SideC = LEAF; l.TopC = LEAF; l.PatternC = "rgba(160,96,10,0.45)"; l.RibText = "#2e5a10"; }));
            a.Add(With(L("Blossom", Frame.Flower, Side.Leaves, Top.Flower, Pattern.Dots, P("#fff2f8", "#ffbad6", "#f27aa8", "#c24a7c"), P("#fffbd8", "#ffe066", "#f2b21e"), P("#ffeef6", "#ffb0d0", "#e2709e"), n: 6), l => { l.SideC = LEAF; l.TopC = P("#ffe8f2", "#ff9cc6", "#e0609a"); l.PatternC = "rgba(190,110,10,0.5)"; l.RibText = "#8a1e50"; }));
            a.Add(With(L("Toadstool", Frame.Round, Side.None, Top.Mushroom, Pattern.Dots, P("#ffbcae", "#f45c42", "#c43220", "#8a1a0e"), P("#fffcf2", "#f6e8cc", "#dac69c"), P("#fff6e6", "#f3dfb8", "#d2b47e")), l => { l.TopC = P("#ffb0a0", "#f2563c", "#b82a18"); l.PatternC = "rgba(244,92,66,0.75)"; l.Studs = 8; l.StudC = "#ffffff"; l.RibText = "#8a1a0e"; }));
            a.Add(With(L("Honeybee", Frame.Hex, Side.Bug, Top.Antennae, Pattern.Honeycomb, P("#fff4b0", "#ffd23e", "#eaa214", "#a86a06"), P("#fff3b8", "#ffbc28", "#c97a06"), P("#4a3416", "#2e2010", "#1a1206")), l => { l.SideC = P("#ffffff", "#e6f6ff", "#a8c8de"); l.TopC = P("#5a4020", "#3a2a12", "#1a1206"); l.PatternC = "rgba(150,80,0,0.45)"; l.RibText = "#ffd23e"; }));
            a.Add(With(L("Bronze Badge", Frame.Shield, Side.Laurel, Top.Star, Pattern.None, P("#ffdcae", "#da9e5e", "#aa6a2e", "#6a3c12"), P("#ffc0a8", "#d8482c", "#8a1a0e"), P("#ffe0b8", "#e0a464", "#b0702e"), Back.Rays), l => { l.SideC = P("#ffe8c8", "#d89e60", "#9a6028"); l.Studs = 8; l.StudC = "#ffe0bc"; l.GlowC = "#ffcf8a"; l.Sparkles = 2; l.RibText = "#5a2a0a"; }));
            // 11-15: sweets
            a.Add(With(L("Bubblegum", Frame.Round, Side.None, Top.Bubble, Pattern.Dots, P("#ffe4f2", "#ffa2d0", "#ff62aa", "#c8327a"), P("#fff0f8", "#ffc4e2", "#ff8ac2"), P("#ffe8f4", "#ff9ccc", "#e05a9a")), l => { l.TopC = P("#ffe6f4", "#ffa8d4", "#f070b0"); l.PatternC = "rgba(255,255,255,0.7)"; l.Sparkles = 2; l.RibText = "#8a1450"; }));
            a.Add(With(L("Candy Cane", Frame.Scallop, Side.Candy, Top.Bow, Pattern.Stripes, P("#ffbcbc", "#ff5050", "#d01c2c", "#8a0a18"), P("#ffffff", "#fff4f4", "#f0d8d8"), P("#d8ffd0", "#5ccc5a", "#2a8a2a"), n: 10), l => { l.SideC = P("#ffffff", "#ffe0e0", "#ff7a7a"); l.TopC = P("#c8ffc0", "#46c046", "#1e7a1e"); l.PatternC = "rgba(230,40,50,0.85)"; l.RibText = "#ffffff"; }));
            a.Add(With(L("Cupcake", Frame.Cloud, Side.None, Top.Cherry, Pattern.Sprinkles, P("#fff8fc", "#ffdcee", "#f5a8cc", "#c86e98"), P("#eeb890", "#b06a3c", "#6e3a1a"), P("#ffe6f0", "#ffb0d0", "#d87aa4")), l => { l.TopC = P("#ff9a9a", "#e8202a", "#8a0a12"); l.Sparkles = 2; l.RibText = "#6e3a1a"; }));
            a.Add(With(L("Lollipop", Frame.Round, Side.Candy, Top.Bow, Pattern.Swirl, P("#f6e0ff", "#cc92ff", "#9a4ee8", "#5e1ea8"), P("#ffffff", "#ffe0f2", "#ffa6d6"), P("#f6e0ff", "#c88cff", "#8a40d8")), l => { l.SideC = P("#ffffff", "#f0e4ff", "#c8a8f0"); l.TopC = P("#ffe0f0", "#ff8cc8", "#d0408a"); l.PatternC = "rgba(255,80,160,0.8)"; l.RibText = "#ffffff"; }));
            a.Add(With(L("Chocolate", Frame.Squircle, Side.Leaves, Top.Heart, Pattern.Zigzag, P("#e0ac84", "#9e5e36", "#6a3818", "#3e1e0a"), P("#ffe8b4", "#f2b454", "#b8701c"), P("#ffe6f0", "#ffa6c8", "#d86a98")), l => { l.SideC = P("#e0fff0", "#6ae0a8", "#22a068"); l.TopC = P("#ffd0dc", "#ff7a9c", "#d83a64"); l.PatternC = "rgba(110,56,24,0.55)"; l.Ink = "#3e1e0a"; l.RibText = "#6a1838"; }));
            // 16-20: the sea
            a.Add(With(L("Seashell", Frame.Shell, Side.None, Top.Pearl, Pattern.None, P("#fff2e4", "#ffcaa6", "#f09464", "#b85a30"), P("#ffffff", "#eaf6ff", "#aecdea"), P("#d4fbf4", "#62d8c4", "#249a88"), n: 14), l => { l.TopC = P("#ffffff", "#f4eefc", "#c8bce0"); l.RibText = "#0e5a50"; l.Sparkles = 2; }));
            a.Add(With(L("Coral Reef", Frame.Petal, Side.Fins, Top.Starfish, Pattern.Bubbles, P("#ffd6ce", "#ff806e", "#e04a3c", "#9a2418"), P("#bcf2ff", "#40c2ea", "#0a7aa8"), P("#d4fbf4", "#62d8c4", "#249a88"), n: 10), l => { l.SideC = P("#ffe8c0", "#ffb048", "#e0700e"); l.TopC = P("#ffd8a0", "#ff9a3a", "#d0600e"); l.PatternC = "rgba(255,255,255,0.75)"; l.RibText = "#0e5a50"; }));
            a.Add(With(L("Aqua Drop", Frame.Drop, Side.Fins, Top.None, Pattern.Waves, P("#e8fdff", "#90eaf8", "#2ec0e0", "#0a7898"), P("#a4e8ff", "#1e8ed8", "#0a3a8a"), P("#e0f6ff", "#7ccaff", "#2a86d8")), l => { l.SideC = P("#eafcff", "#8ce0f4", "#3aa8cc"); l.PatternC = "rgba(255,255,255,0.45)"; l.Sparkles = 3; l.Ink = "#0a3a5a"; l.RibText = "#0a3a6a"; }));
            a.Add(With(L("Pearl", Frame.Scallop, Side.Bubbles, Top.Pearl, Pattern.None, P("#ffffff", "#f6f2ff", "#dad2f2", "#a898c8"), P("#fff2fa", "#f8cae2", "#d290ba"), P("#f6eeff", "#d8c4f6", "#a890d8"), n: 14), l => { l.SideC = P("#ffffff", "#eef6ff", "#b8cce8"); l.TopC = P("#fff4fa", "#f6d2e6", "#d09ab8"); l.Studs = 10; l.StudC = "#ffffff"; l.RibText = "#4a2a7a"; l.Sparkles = 3; }));
            a.Add(With(L("Silver Wing", Frame.Shield, Side.Wings, Top.Star, Pattern.None, SILVER, P("#cce6ff", "#3a8af0", "#163e9a"), P("#e0f0ff", "#7ab4f4", "#3a6ac8"), Back.Rays), l => { l.SideC = P("#ffffff", "#eef2f8", "#b4c0d0"); l.TopC = P("#ffffff", "#dde4ee", "#98a4b8"); l.Studs = 8; l.StudC = "#ffffff"; l.GlowC = "#d8ecff"; l.Sparkles = 3; l.RibText = "#163e7a"; }));
            // 21-25: the sky
            a.Add(With(L("Cloud Puff", Frame.Cloud, Side.Clouds, Top.Sun, Pattern.Dots, P("#ffffff", "#f2f9ff", "#cae2f8", "#88a8d0"), P("#dcf6ff", "#80caff", "#2a88e0"), P("#ffffff", "#d8ecff", "#8ab8e8")), l => { l.SideC = P("#ffffff", "#f2f8ff", "#bcd4ee"); l.TopC = P("#fffbc8", "#ffd83a", "#f0a010"); l.PatternC = "rgba(255,255,255,0.65)"; l.Ink = "#3a5a8a"; l.RibText = "#2a5a9a"; }));
            a.Add(With(L("Rainbow", Frame.Round, Side.Clouds, Top.Star, Pattern.Rainbow, RAINBOW, P("#ffffff", "#f4fbff", "#d8ecff"), RIB_GOLD), l => { l.SideC = P("#ffffff", "#f2f8ff", "#bcd4ee"); l.TopC = P("#fffbe0", "#ffd85a", "#f0a21c"); l.Sparkles = 3; }));
            a.Add(With(L("Sunshine", Frame.Burst, Side.None, Top.None, Pattern.SunRays, P("#fffac8", "#ffdc3e", "#ffa818", "#d06a08"), P("#fffbe0", "#ffe466", "#ffb31a"), P("#fff0c8", "#ffb84a", "#f08018"), Back.Rays, 16), l => { l.GlowC = "#ffe066"; l.PatternC = "rgba(255,255,255,0.55)"; l.Sparkles = 3; l.RibText = "#7a3a06"; }));
            a.Add(With(L("Moonlight", Frame.Round, Side.Wings, Top.Moon, Pattern.Stars, P("#d0d6ff", "#7280ec", "#3a3aa8", "#1a1660"), P("#6070e0", "#2a2a8a", "#0e0a3a"), P("#3a3a9a", "#262670", "#14124a")), l => { l.SideC = P("#eef0ff", "#b8bef6", "#6a70c8"); l.TopC = P("#fffbe0", "#ffd85a", "#e09a14"); l.PatternC = "#fff4b0"; l.Studs = 8; l.StudC = "#fff4b0"; l.Ink = "#14123e"; l.RibText = "#ffe27a"; l.Sparkles = 3; }));
            a.Add(With(L("Golden Wings", Frame.Round, Side.Wings, Top.Star, Pattern.None, GOLD, P("#ffd9c4", "#ff7a4c", "#cc3a1c"), RIB_GOLD, Back.Glow), l => { l.SideC = P("#fffaf0", "#fff0d6", "#e2bc80"); l.TopC = P("#fffbe0", "#ffd85a", "#f0a21c"); l.Studs = 8; l.GlowC = "#ffd66e"; l.Sparkles = 4; }));
            // 26-30: the elements
            a.Add(With(L("Ember", Frame.Burst, Side.Flames, Top.Flame, Pattern.Crack, P("#fff2a4", "#ffb420", "#f06010", "#a02a06"), P("#fff2a4", "#ff8c1a", "#d0300a"), P("#ffb48a", "#e0482a", "#9a1a0a"), Back.Glow, 12), l => { l.SideC = P("#fff4a8", "#ffa020", "#e0400a"); l.TopC = P("#fff4a8", "#ffa020", "#e0400a"); l.PatternC = "rgba(120,20,0,0.5)"; l.Ink = "#4a1406"; l.GlowC = "#ff8a3a"; l.RibText = "#fff0c0"; }));
            a.Add(With(L("Frost", Frame.Crystal, Side.Crystals, Top.Snowflake, Pattern.Frost, P("#ffffff", "#dcf8ff", "#8edaf8", "#3a98c8"), P("#ffffff", "#c4ecff", "#5ab8e8"), P("#f0fbff", "#a8e2fa", "#4ab0e0")), l => { l.SideC = P("#ffffff", "#c8f0ff", "#58b4e0"); l.TopC = P("#ffffff", "#e0f8ff", "#7ac8ee"); l.PatternC = "rgba(255,255,255,0.85)"; l.Ink = "#1a4a7a"; l.RibText = "#1a4a7a"; l.Sparkles = 3; }));
            a.Add(With(L("Thunder", Frame.Spiky, Side.None, Top.Bolt, Pattern.Zigzag, P("#fffcc4", "#ffe43e", "#f0b010", "#a86a00"), P("#ccaeff", "#6c3cd2", "#2a0e70"), P("#e6d6ff", "#9a6af0", "#5a2ab8"), Back.Rays, 10), l => { l.TopC = P("#fffcc4", "#ffe43e", "#f0a800"); l.PatternC = "rgba(255,228,62,0.75)"; l.GlowC = "#b48cff"; l.Ink = "#2a0e50"; l.RibText = "#ffffff"; l.Sparkles = 2; }));
            a.Add(With(L("Emerald Grove", Frame.Oct, Side.Laurel, Top.Gem, Pattern.Facets, P("#e4ffea", "#5ee08e", "#1aa050", "#0a5a28"), P("#ccffdc", "#2ad070", "#0a6a30"), P("#e4ffea", "#6ae098", "#22a05a")), l => { l.SideC = P("#fffbe0", "#ffd85a", "#c8840e"); l.TopC = P("#d8ffe4", "#3ad87a", "#0a7a38"); l.Studs = 8; l.StudC = "#ffe680"; l.PatternC = "rgba(255,255,255,0.4)"; l.Ink = "#0a3a1a"; l.RibText = "#0a3a1a"; l.Sparkles = 2; }));
            a.Add(With(L("Platinum", Frame.Shield, Side.Wings, Top.Crown, Pattern.Facets, P("#ffffff", "#f0f4fa", "#c6cedb", "#8a94a8"), P("#ecdcff", "#9c6cf2", "#4a1ab0"), P("#ffffff", "#e0e6f0", "#a0acc0"), Back.Rays), l => { l.SideC = P("#ffffff", "#f2f5fa", "#b8c2d2"); l.TopC = P("#ffffff", "#e4e9f2", "#9aa6ba"); l.Studs = 8; l.StudC = "#ffffff"; l.GlowC = "#f0f4ff"; l.PatternC = "rgba(255,255,255,0.4)"; l.Sparkles = 4; l.RibText = "#3a2a6a"; }));
            // 31-35: gems
            a.Add(With(L("Ruby", Frame.Oct, Side.Laurel, Top.Gem, Pattern.Facets, GOLD, P("#ffd0d6", "#f2304c", "#8a0a1e"), P("#ffc8cc", "#e8384a", "#9a0a1c"), Back.Glow), l => { l.SideC = P("#fffbe0", "#ffd85a", "#c8840e"); l.TopC = P("#ffd0d6", "#f2304c", "#8a0a1e"); l.Studs = 8; l.GlowC = "#ff6a7a"; l.PatternC = "rgba(255,255,255,0.4)"; l.RibText = "#ffffff"; l.Sparkles = 3; }));
            a.Add(With(L("Sapphire", Frame.Diamond, Side.Crystals, Top.Gem, Pattern.Facets, SILVER, P("#d0e2ff", "#2a62f0", "#0a1e8a"), P("#d8e8ff", "#4a7af0", "#163aa8")), l => { l.SideC = P("#e4eeff", "#5a8af6", "#1a3aa8"); l.TopC = P("#d0e2ff", "#2a62f0", "#0a1e8a"); l.Studs = 8; l.StudC = "#ffffff"; l.PatternC = "rgba(255,255,255,0.4)"; l.Ink = "#0e1a4a"; l.RibText = "#ffffff"; l.Sparkles = 3; }));
            a.Add(With(L("Amethyst", Frame.Hex, Side.Crystals, Top.Gem, Pattern.Facets, GOLD, P("#f0dcff", "#a456f0", "#4e1690"), P("#f0dcff", "#b47af4", "#6a2ab8"), Back.Glow), l => { l.SideC = P("#f4e6ff", "#b67af4", "#5a1aa0"); l.TopC = P("#f0dcff", "#a456f0", "#4e1690"); l.Studs = 6; l.GlowC = "#c896ff"; l.PatternC = "rgba(255,255,255,0.4)"; l.RibText = "#ffffff"; l.Sparkles = 3; }));
            a.Add(With(L("Topaz", Frame.Scallop, Side.Wings, Top.Gem, Pattern.Facets, GOLD, P("#ffe6b8", "#ff9a1e", "#b85006"), RIB_GOLD, Back.Glow, 16), l => { l.SideC = P("#fffbe8", "#ffe29a", "#e0a63a"); l.TopC = P("#ffe6b8", "#ff9a1e", "#b85006"); l.Studs = 8; l.GlowC = "#ffb84a"; l.PatternC = "rgba(255,255,255,0.4)"; l.Sparkles = 3; }));
            a.Add(With(L("Jade", Frame.Round, Side.Streamers, Top.Flower, Pattern.Swirl, P("#ecfff4", "#7edaaa", "#2a9a6a", "#0e5a3a"), P("#dcffea", "#5ec890", "#1a7a4e"), P("#ffd0c8", "#e8463a", "#a01a12")), l => { l.SideC = P("#ffc8c0", "#ee4a3a", "#a01a12"); l.TopC = P("#fff0f6", "#ffb0d0", "#e070a0"); l.PatternC = "rgba(255,255,255,0.45)"; l.Studs = 8; l.StudC = "#ffe680"; l.Ink = "#0a3a24"; l.RibText = "#ffe680"; l.Sparkles = 2; }));
            // 36-40: magic
            a.Add(With(L("Fairy", Frame.Flower, Side.Butterfly, Top.Sparkle, Pattern.Stars, P("#fff2ff", "#ffccf8", "#e292ea", "#a050b8"), P("#fff8ff", "#ecd4ff", "#b890f0"), P("#fff0ff", "#f4b8f4", "#c070d0"), Back.Glow, 6), l => { l.SideC = P("#e8f8ff", "#a8d8ff", "#c090f0"); l.TopC = P("#fffbe0", "#ffe066", "#f0b21e"); l.GlowC = "#ffb8f4"; l.PatternC = "rgba(255,255,255,0.85)"; l.RibText = "#7a2a8a"; l.Sparkles = 4; }));
            a.Add(With(L("Starry Night", Frame.Round, Side.Wings, Top.Star, Pattern.Stars, P("#c8d4ff", "#4a5ad8", "#1e2a8a", "#0a0e48"), P("#3a4ab8", "#1a1e70", "#080a30"), P("#2a3a9a", "#1a2470", "#0a1048")), l => { l.SideC = P("#c8d4ff", "#5a6ad8", "#1e2a8a"); l.TopC = P("#fffbe0", "#ffd85a", "#f0a21c"); l.PatternC = "#fff4b0"; l.Studs = 8; l.StudC = "#ffe27a"; l.Ink = "#080a30"; l.RibText = "#ffe27a"; l.Sparkles = 4; }));
            a.Add(With(L("Galaxy", Frame.Round, Side.None, Top.Planet, Pattern.Nebula, P("#e0c8ff", "#7c4ce2", "#3a1a8a", "#1a0a48"), P("#2a1a6a", "#140a40", "#06021a"), P("#c8a8ff", "#7a4ae0", "#3a1a8a"), Back.Stars), l => { l.TopC = P("#ffe6c8", "#ff9a5a", "#c8501a"); l.GlowC = "#a070ff"; l.Ink = "#14062e"; l.RibText = "#ffffff"; l.Studs = 8; l.StudC = "#e8d8ff"; l.Sparkles = 4; }));
            a.Add(With(L("Unicorn", Frame.Scallop, Side.Wings, Top.Horn, Pattern.Rainbow, P("#ffffff", "#ffe6fa", "#dccaff", "#a8b4f0"), P("#ffffff", "#fff6fc", "#ffe0f4"), P("#fff0fa", "#ffc4ec", "#e08ad0"), Back.Glow, 12), l => { l.SideC = P("#ffffff", "#fff0fa", "#e8b8e0"); l.TopC = P("#fffbe0", "#ffd85a", "#e09a14"); l.GlowC = "#ffc4f0"; l.Ink = "#6a3a8a"; l.RibText = "#8a2a7a"; l.Sparkles = 5; }));
            a.Add(With(L("Diamond", Frame.Diamond, Side.Crystals, Top.Gem, Pattern.Facets, P("#ffffff", "#e8fbff", "#aaeaff", "#58a8d8"), P("#ffffff", "#dcf8ff", "#8ad2f2"), P("#f4fcff", "#b8eaff", "#6ac0ea"), Back.Rays), l => { l.SideC = P("#ffffff", "#d8f6ff", "#78c8ec"); l.TopC = P("#ffffff", "#dcf8ff", "#7ac8ee"); l.GlowC = "#c8f4ff"; l.PatternC = "rgba(255,255,255,0.7)"; l.Ink = "#1a4a7a"; l.RibText = "#1a4a7a"; l.Sparkles = 5; }));
            // 41-45: legends
            a.Add(With(L("Royal", Frame.Shield, Side.Laurel, Top.Crown, Pattern.Dots, GOLD, P("#e8c8ff", "#9a4ad8", "#4a1288"), P("#ffc0c0", "#e02a3a", "#8a0a1a"), Back.Glow), l => { l.SideC = P("#fffbe0", "#ffd85a", "#c8840e"); l.TopC = P("#fffbe0", "#ffd85a", "#d08a10"); l.Studs = 8; l.GlowC = "#ffd66e"; l.PatternC = "rgba(255,216,90,0.55)"; l.RibText = "#ffe27a"; l.Sparkles = 4; }));
            a.Add(With(L("Dragon", Frame.Shield, Side.Dragon, Top.Horns, Pattern.Eye, P("#d0f4a8", "#5eac3e", "#2a6a1a", "#123a0a"), P("#fff4a8", "#f2b414", "#a85a00"), P("#c8f0a0", "#4e9a32", "#1e5a12")), l => { l.SideC = P("#c8f0a0", "#5aa83a", "#1e5a12"); l.TopC = P("#fff6e0", "#eadcb4", "#a8946a"); l.PatternC = "#1a0a00"; l.Studs = 6; l.StudC = "#d8f4b8"; l.Ink = "#0e2a06"; l.RibText = "#fff4a8"; l.Sparkles = 2; }));
            a.Add(With(L("Phoenix", Frame.Burst, Side.Phoenix, Top.Crest, Pattern.Swirl, P("#fff4b0", "#ffbe2a", "#f06a14", "#a8280a"), P("#fff6b4", "#ffa420", "#e03a10"), P("#ffd0a0", "#f05a2a", "#a8200a"), Back.RaysGlow, 14), l => { l.SideC = P("#fff4a8", "#ff8a1e", "#d8200a"); l.TopC = P("#fff4a8", "#ff8a1e", "#d8200a"); l.PatternC = "rgba(255,255,220,0.5)"; l.GlowC = "#ff9a3a"; l.Ink = "#4a1406"; l.RibText = "#fff4c0"; l.Sparkles = 4; }));
            a.Add(With(L("Prism", Frame.Crystal, Side.Crystals, Top.Gem, Pattern.Prism, P("#ffffff", "#e4f2ff", "#f2dcff", "#a0a8e8"), P("#ffffff", "#f0f6ff", "#d8e4ff"), P("#ffffff", "#e8eeff", "#b8c4f0"), Back.Rays), l => { l.SideC = P("#fff0fa", "#c8e8ff", "#b89af0"); l.TopC = P("#ffffff", "#e8f2ff", "#a8b8f0"); l.GlowC = "#e8e0ff"; l.Ink = "#3a3a7a"; l.RibText = "#3a3a7a"; l.Sparkles = 5; }));
            a.Add(With(L("Cosmic", Frame.Gear, Side.Wings, Top.Star, Pattern.Nebula, P("#d2bcff", "#6e44d2", "#30108a", "#120440"), P("#3a1a7a", "#180a48", "#06021a"), P("#d0b8ff", "#7048d8", "#341092"), Back.Stars, 12), l => { l.SideC = P("#d8c8ff", "#6a4ad0", "#2a0e7a"); l.TopC = P("#fffbe0", "#ffd85a", "#f0a21c"); l.GlowC = "#8a5aff"; l.Ink = "#0e0424"; l.RibText = "#ffffff"; l.Sparkles = 5; }));
            // 46-50: myths
            a.Add(With(L("Aurora", Frame.Round, Side.Wings, Top.Snowflake, Pattern.Waves, P("#c8fff0", "#4ae0b8", "#3a7ae0", "#5a2aa8"), P("#2a4a8a", "#142a5a", "#060e2a"), P("#c8fff0", "#5ad8c8", "#3a78d8"), Back.Glow), l => { l.SideC = P("#d8fff4", "#6ae8c8", "#7a5ae8"); l.TopC = P("#ffffff", "#d8fff4", "#6ad8c8"); l.PatternC = "rgba(120,255,200,0.55)"; l.GlowC = "#6affd0"; l.Studs = 8; l.StudC = "#d8fff4"; l.Ink = "#0a1a3a"; l.RibText = "#0a1a4a"; l.Sparkles = 5; }));
            a.Add(With(L("Celestial", Frame.Burst, Side.Wings, Top.Halo, Pattern.SunRays, GOLD, P("#ffffff", "#fff6cc", "#ffd760"), RIB_GOLD, Back.RaysGlow, 24), l => { l.SideC = P("#ffffff", "#fff8e0", "#f0cc80"); l.TopC = P("#fffbe0", "#ffe066", "#f0a21c"); l.GlowC = "#fff0a0"; l.PatternC = "rgba(255,190,40,0.4)"; l.Sparkles = 6; }));
            a.Add(With(L("Neon", Frame.Round, Side.Wings, Top.Bolt, Pattern.Stripes, P("#5a5a8a", "#34345a", "#1e1e38", "#0e0e1e"), P("#2a1a4a", "#160c2e", "#080414"), P("#ff7ae0", "#e030c0", "#8a0a7a"), Back.Glow), l => { l.SideC = P("#c8fffc", "#2ae8f0", "#0a8aa8"); l.TopC = P("#fffcb0", "#f8f040", "#c8b800"); l.PatternC = "rgba(255,90,220,0.6)"; l.GlowC = "#40f0ff"; l.Studs = 10; l.StudC = "#40f0ff"; l.Ink = "#050510"; l.RibText = "#ffffff"; l.Sparkles = 4; }));
            a.Add(With(L("Rainbow Diamond", Frame.Diamond, Side.Crystals, Top.Gem, Pattern.Prism, RAINBOW, P("#ffffff", "#f6f8ff", "#e0e8ff"), RIB_GOLD, Back.RaysGlow), l => { l.SideC = P("#fff0fa", "#b8e0ff", "#c08af0"); l.TopC = P("#ffffff", "#ffe0f4", "#b8a8f0"); l.GlowC = "#ffe8ff"; l.Ink = "#3a2a6a"; l.Sparkles = 6; }));
            a.Add(With(L("Legend", Frame.Shield, Side.Wings, Top.BigCrown, Pattern.Prism, GOLD, P("#ffffff", "#fff0fa", "#e8dcff"), P("#ffc0c0", "#e02a3a", "#8a0a1a"), Back.RaysGlow), l => { l.SideC = RAINBOW_WING; l.TopC = P("#fffbe0", "#ffd85a", "#d08a10"); l.Studs = 10; l.GlowC = "#ffe066"; l.RibText = "#ffe27a"; l.Sparkles = 8; }));
            return a.ToArray();
        }
        static Look With(Look l, Action<Look> f) { f(l); return l; }

        /// <summary>Level `level`'s look (50's past 50, 1's below 1).</summary>
        public static Look For(int level) => LOOKS[Math.Max(1, Math.Min(Count, level)) - 1];
        public static string Name(int level) => For(level).Name;

        // ---- drawing -----------------------------------------------------------------------------------------------
        [Flags]
        public enum Parts { Back = 1, Sides = 2, Body = 4, Number = 8, Art = Back | Sides | Body, All = Art | Number }

        /// <summary>Level `level`'s crest: 120 x 104 viewBox units drawn at `scale` (dp per unit) in a UiSvg of that
        /// size. `muted`: its colours greyed (a level not reached yet).</summary>
        public static UiSvg Crest(int level, float scale, Parts parts = Parts.Art, bool muted = false)
        {
            var s = new UiSvg(BoxW * scale, BoxH * scale);
            s.Open($"transform=\"scale({F(scale)})\"");
            Draw(s, level, parts, muted);
            s.Close();
            return s;
        }

        /// <summary>The crest's markup into `s`, in viewBox units.</summary>
        public static void Draw(UiSvg s, int level, Parts parts, bool muted = false)
        {
            var l = For(level);
            var p = new Pen(s, l, muted);
            if ((parts & Parts.Back) != 0) p.DrawBack();
            if ((parts & Parts.Sides) != 0) p.DrawSides();
            if ((parts & Parts.Body) != 0) { p.DrawTopper(); p.DrawFrame(); p.DrawBand(); p.DrawOrb(); p.DrawRibbon(); p.DrawSparkles(); }
            if ((parts & Parts.Number) != 0) p.DrawNumber(level);
        }

        static string F(double v) => UiSvg.F(v);

        // a point on a circle round (cx, cy) at `deg` (0: straight up, clockwise)
        static (double x, double y) Pol(double cx, double cy, double r, double deg)
        {
            double a = deg * Math.PI / 180;
            return (cx + r * Math.Sin(a), cy - r * Math.Cos(a));
        }

        sealed class Pen
        {
            readonly UiSvg _s;
            readonly Look _l;
            readonly bool _muted;
            public Pen(UiSvg s, Look l, bool muted) { _s = s; _l = l; _muted = muted; }

            // ---- colours (greyed for a locked level) ----
            string C(string c) => _muted ? Mute(c) : c;
            string Ink => C(_l.Ink);

            static string Mute(string c)
            {
                if (c == null || c == "none") return c;
                double r, g, b, a = 1;
                if (c.StartsWith("#") && c.Length == 7)
                {
                    r = Convert.ToInt32(c.Substring(1, 2), 16); g = Convert.ToInt32(c.Substring(3, 2), 16); b = Convert.ToInt32(c.Substring(5, 2), 16);
                }
                else if (c.StartsWith("rgba("))
                {
                    var v = c.Substring(5, c.Length - 6).Split(',');
                    r = double.Parse(v[0], CultureInfo.InvariantCulture); g = double.Parse(v[1], CultureInfo.InvariantCulture); b = double.Parse(v[2], CultureInfo.InvariantCulture); a = double.Parse(v[3], CultureInfo.InvariantCulture);
                }
                else return c;
                // greyed and lifted toward the page's light brown
                double y = 0.3 * r + 0.59 * g + 0.11 * b;
                double m(double ch, double tint) => Math.Round(Math.Min(255, (y * 0.75 + ch * 0.1 + tint * 0.15) * 0.92 + 30));
                int R = (int)m(r, 214), G = (int)m(g, 186), B = (int)m(b, 150);
                return a >= 1 ? $"#{R:x2}{G:x2}{B:x2}" : $"rgba({R},{G},{B},{a.ToString("0.###", CultureInfo.InvariantCulture)})";
            }

            // a top-to-bottom gradient over the shape's box
            string Lin(string[] c, float[] stops = null, bool horizontal = false)
            {
                var id = _s.NewId("lk");
                var sb = new StringBuilder($"<linearGradient id=\"{id}\" x1=\"0\" y1=\"0\" x2=\"{(horizontal ? 1 : 0)}\" y2=\"{(horizontal ? 0 : 1)}\">");
                for (int i = 0; i < c.Length; i++)
                    sb.Append($"<stop offset=\"{F(stops != null ? stops[i] : (double)i / Math.Max(1, c.Length - 1))}\" stop-color=\"{C(c[i])}\"/>");
                _s.Def(sb.Append("</linearGradient>").ToString());
                return $"url(#{id})";
            }

            // a radial gradient, light at (fx, fy) of the shape's box
            string Rad(string[] c, double fx = 0.38, double fy = 0.32, double r = 0.62, float[] stops = null, string lastOpacity = null)
            {
                var id = _s.NewId("rk");
                var sb = new StringBuilder($"<radialGradient id=\"{id}\" cx=\"{F(fx)}\" cy=\"{F(fy)}\" r=\"{F(r)}\" fx=\"{F(fx)}\" fy=\"{F(fy)}\">");
                for (int i = 0; i < c.Length; i++)
                {
                    sb.Append($"<stop offset=\"{F(stops != null ? stops[i] : (double)i / Math.Max(1, c.Length - 1))}\" stop-color=\"{C(c[i])}\"");
                    if (lastOpacity != null && i == c.Length - 1) sb.Append($" stop-opacity=\"{lastOpacity}\"");
                    sb.Append("/>");
                }
                _s.Def(sb.Append("</radialGradient>").ToString());
                return $"url(#{id})";
            }

            void Path(string d, string fill, double stroke = 0, string strokeC = null, string extra = "") =>
                _s.Raw($"<path d=\"{d}\" fill=\"{fill}\"{(stroke > 0 ? $" stroke=\"{strokeC ?? Ink}\" stroke-width=\"{F(stroke)}\" stroke-linejoin=\"round\" stroke-linecap=\"round\"" : "")}{extra}/>");
            void Circle(double cx, double cy, double r, string fill, double stroke = 0, string strokeC = null, string extra = "") =>
                _s.Raw($"<circle cx=\"{F(cx)}\" cy=\"{F(cy)}\" r=\"{F(r)}\" fill=\"{fill}\"{(stroke > 0 ? $" stroke=\"{strokeC ?? Ink}\" stroke-width=\"{F(stroke)}\"" : "")}{extra}/>");
            void Line(string d, string c, double w, string extra = "") =>
                _s.Raw($"<path d=\"{d}\" fill=\"none\" stroke=\"{c}\" stroke-width=\"{F(w)}\" stroke-linecap=\"round\" stroke-linejoin=\"round\"{extra}/>");

            static string Poly(IList<(double x, double y)> pts)
            {
                var sb = new StringBuilder();
                for (int i = 0; i < pts.Count; i++) sb.Append(i == 0 ? "M" : "L").Append(F(pts[i].x)).Append(' ').Append(F(pts[i].y));
                return sb.Append('Z').ToString();
            }

            // a polygon with its corners rounded (each cut `r` along its two edges, a quadratic through the corner)
            static string Rounded(IList<(double x, double y)> pts, double r)
            {
                var sb = new StringBuilder();
                int n = pts.Count;
                for (int i = 0; i < n; i++)
                {
                    var p0 = pts[(i - 1 + n) % n]; var p1 = pts[i]; var p2 = pts[(i + 1) % n];
                    double d1 = Math.Sqrt((p1.x - p0.x) * (p1.x - p0.x) + (p1.y - p0.y) * (p1.y - p0.y)), d2 = Math.Sqrt((p2.x - p1.x) * (p2.x - p1.x) + (p2.y - p1.y) * (p2.y - p1.y));
                    double k1 = Math.Min(r, d1 / 2) / d1, k2 = Math.Min(r, d2 / 2) / d2;
                    double ax = p1.x + (p0.x - p1.x) * k1, ay = p1.y + (p0.y - p1.y) * k1, bx = p1.x + (p2.x - p1.x) * k2, by = p1.y + (p2.y - p1.y) * k2;
                    sb.Append(i == 0 ? "M" : "L").Append(F(ax)).Append(' ').Append(F(ay));
                    sb.Append('Q').Append(F(p1.x)).Append(' ').Append(F(p1.y)).Append(' ').Append(F(bx)).Append(' ').Append(F(by));
                }
                return sb.Append('Z').ToString();
            }

            static List<(double x, double y)> Ring(int n, double r, double start = 0, double r2 = -1, double cx = Cx, double cy = Cy)
            {
                var l = new List<(double, double)>();
                for (int i = 0; i < n * (r2 > 0 ? 2 : 1); i++)
                {
                    double rr = r2 > 0 && i % 2 == 1 ? r2 : r;
                    l.Add(Pol(cx, cy, rr, start + 360.0 * i / (n * (r2 > 0 ? 2 : 1))));
                }
                return l;
            }

            // bumps round a circle: n arcs from point to point, each standing `q` x its half chord out of the chord (1: a
            // half circle, more: past it)
            static string Bumps(int n, double r, double q, double start = 0, double cx = Cx, double cy = Cy)
            {
                var pts = Ring(n, r, start, -1, cx, cy);
                var sb = new StringBuilder();
                sb.Append('M').Append(F(pts[0].x)).Append(' ').Append(F(pts[0].y));
                for (int i = 1; i <= n; i++)
                {
                    var a = pts[i - 1]; var b = pts[i % n];
                    double h = Math.Sqrt((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y)) / 2, sag = h * q;
                    double rad = (h * h + sag * sag) / (2 * sag);
                    sb.Append('A').Append(F(rad)).Append(' ').Append(F(rad)).Append(" 0 ").Append(q > 1 ? "1" : "0").Append(" 1 ").Append(F(b.x)).Append(' ').Append(F(b.y));
                }
                return sb.Append('Z').ToString();
            }

            // ---- behind it all ----
            public void DrawBack()
            {
                var b = _l.Back;
                string g = _l.GlowC ?? _l.Metal[1];
                if (b == LevelLooks.Back.Glow || b == LevelLooks.Back.RaysGlow || b == LevelLooks.Back.Stars)
                    Circle(Cx, Cy - 2, 54, Rad(new[] { g, g, g }, 0.5, 0.5, 0.5, new[] { 0f, 0.45f, 1f }, "0"), 0, null, " opacity=\"0.75\"");
                if (b == LevelLooks.Back.Rays || b == LevelLooks.Back.RaysGlow)
                {
                    var sb = new StringBuilder();
                    for (int i = 0; i < 16; i++)
                    {
                        var (ax, ay) = Pol(Cx, Cy, 30, i * 22.5 - 4.5); var (tx, ty) = Pol(Cx, Cy, i % 2 == 0 ? 60 : 50, i * 22.5); var (bx, by) = Pol(Cx, Cy, 30, i * 22.5 + 4.5);
                        sb.Append($"M{F(ax)} {F(ay)}L{F(tx)} {F(ty)}L{F(bx)} {F(by)}Z");
                    }
                    Path(sb.ToString(), Rad(new[] { g, g }, 0.5, 0.5, 0.5, new[] { 0.3f, 1f }, "0"), 0, null, " opacity=\"0.85\"");
                }
                if (b == LevelLooks.Back.Stars)
                    foreach (var (x, y, r) in new[] { (8.0, 24.0, 2.6), (112.0, 30.0, 2.2), (14.0, 76.0, 1.8), (106.0, 74.0, 2.4), (30.0, 8.0, 1.6), (92.0, 10.0, 2.0) })
                        Spark(x, y, r, "#ffffff");
            }

            // ---- the sides: the left one drawn, mirrored for the right ----
            public void DrawSides()
            {
                if (_l.Side == Side.None) return;
                for (int k = 0; k < 2; k++)
                {
                    if (k == 1) _s.Open("transform=\"matrix(-1 0 0 1 120 0)\"");
                    SideLeft();
                    if (k == 1) _s.Close();
                }
            }

            void SideLeft()
            {
                var c = _l.SideC;
                string fill = Lin(c, null, true), dark = C(c[2]), light = C(c[0]);
                switch (_l.Side)
                {
                    case Side.Wings:
                        // three rows of feathers from the shoulder, the long one on top
                        Path("M34 60 C24 66 12 68 4 64 C8 60 12 58 16 56 C8 56 3 52 1 46 C8 47 14 46 20 44 C11 42 5 36 3 26 C14 32 26 36 36 44 Z", fill, 2.2);
                        Line("M30 50 C22 46 14 42 7 33 M28 55 C20 54 12 52 6 48 M30 59 C22 62 14 63 9 63", dark, 1.1, " opacity=\"0.55\"");
                        Line("M10 31 C16 37 24 41 32 45", light, 1.2, " opacity=\"0.8\"");
                        break;
                    case Side.Leaves:
                        Path("M30 52 C22 42 12 38 2 40 C6 50 16 56 30 56 Z", fill, 2);
                        Line("M28 54 C20 50 12 46 5 42", dark, 1, " opacity=\"0.6\"");
                        Path("M31 66 C22 70 14 78 10 86 C20 86 28 80 32 72 Z", fill, 2);
                        Line("M31 69 C24 74 18 80 13 84", dark, 1, " opacity=\"0.6\"");
                        break;
                    case Side.Laurel:
                        {
                            Line("M44 92 C30 84 22 66 24 40", Ink, 3.2);
                            Line("M44 92 C30 84 22 66 24 40", C(c[1]), 1.6);
                            var leaves = new[] { (40.0, 88.0, 220.0), (33.0, 81.0, 230.0), (28.0, 72.0, 245.0), (25.0, 62.0, 255.0), (24.0, 51.0, 265.0), (25.0, 41.0, 285.0) };
                            int i = 0;
                            foreach (var (x, y, a) in leaves)
                            {
                                double ang = a + (i++ % 2 == 0 ? -28 : 28);
                                _s.Raw($"<ellipse cx=\"0\" cy=\"-6\" rx=\"3.4\" ry=\"6.6\" transform=\"translate({F(x)} {F(y)}) rotate({F(ang)})\" fill=\"{fill}\" stroke=\"{Ink}\" stroke-width=\"1.4\"/>");
                            }
                            break;
                        }
                    case Side.Fins:
                        Path("M32 46 C22 38 10 34 2 30 C6 42 8 52 3 64 C14 62 24 60 32 58 Z", fill, 2.2);
                        Line("M28 48 C20 44 12 40 6 36 M28 53 C20 52 12 51 6 50 M28 57 C20 58 12 60 6 61", dark, 1.1, " opacity=\"0.6\"");
                        break;
                    case Side.Flames:
                        Path("M34 70 C20 70 8 60 8 46 C12 52 16 54 19 52 C14 44 16 32 24 22 C24 32 28 38 32 40 C30 32 32 26 36 22 C36 34 40 44 38 56 Z", fill, 2.2);
                        Path("M32 64 C24 62 18 56 18 48 C22 52 25 52 26 50 C24 44 26 38 30 34 C30 42 34 48 33 56 Z", Lin(new[] { "#fffbe0", c[0], c[1] }), 0);
                        break;
                    case Side.Crystals:
                        Path("M30 44 L6 30 L12 46 Z", fill, 2);
                        Path("M30 56 L2 56 L8 64 L30 62 Z", fill, 2);
                        Path("M32 68 L14 84 L28 80 Z", fill, 2);
                        Line("M27 45 L11 38 M28 58 L8 59", light, 1, " opacity=\"0.85\"");
                        break;
                    case Side.Clouds:
                        // the outline first (each puff stroked), then the puffs again over it: one cloud
                        foreach (var pass in new[] { 0, 1 })
                            foreach (var (x, y, r) in new[] { (22.0, 66.0, 10.0), (11.0, 60.0, 8.0), (15.0, 50.0, 7.0), (26.0, 52.0, 8.0) })
                                if (pass == 0) Circle(x, y, r, Ink, 0, null, $" stroke=\"{Ink}\" stroke-width=\"4.4\"");
                                else Circle(x, y, r, fill);
                        Line("M8 58 C10 54 14 52 16 52", light, 1.4, " opacity=\"0.9\"");
                        break;
                    case Side.Butterfly:
                        Path("M34 52 C26 36 14 26 4 28 C0 38 6 50 34 56 Z", Rad(new[] { c[0], c[1], c[2] }, 0.3, 0.4, 0.8), 2);
                        Path("M34 58 C22 58 10 64 10 74 C14 82 26 78 34 64 Z", Rad(new[] { c[0], c[2], c[1] }, 0.6, 0.3, 0.8), 2);
                        Circle(14, 38, 3, C("#ffffff"), 0, null, " opacity=\"0.8\"");
                        Circle(20, 70, 2.4, C("#ffffff"), 0, null, " opacity=\"0.8\"");
                        break;
                    case Side.Dragon:
                        Path("M34 48 L8 18 C10 28 8 34 4 38 C10 40 12 44 8 50 C14 50 18 54 14 62 C20 60 26 62 26 68 C30 62 32 58 34 58 Z", fill, 2.2);
                        Line("M32 50 L10 22 M30 54 L8 40 M30 56 L12 52 M30 58 L18 62", dark, 1.2, " opacity=\"0.65\"");
                        break;
                    case Side.Phoenix:
                        Path("M34 62 C20 60 6 50 0 34 C8 40 14 42 18 42 C10 34 6 24 6 12 C14 24 22 32 30 36 C26 28 26 20 28 12 C32 26 38 38 38 52 Z", fill, 2.2);
                        Line("M30 54 C20 48 12 42 6 34 M32 46 C24 38 16 28 12 18", C("#fff6c8"), 1.2, " opacity=\"0.8\"");
                        break;
                    case Side.Candy:
                        Path("M30 58 L6 42 C9 52 9 64 6 74 Z", fill, 2.2);
                        Line("M26 56 L10 47 M26 60 L9 59 M26 62 L10 70", dark, 1.1, " opacity=\"0.55\"");
                        break;
                    case Side.Bubbles:
                        foreach (var (x, y, r) in new[] { (16.0, 40.0, 7.0), (8.0, 58.0, 4.6), (18.0, 72.0, 5.6), (24.0, 26.0, 3.6) })
                        {
                            Circle(x, y, r, Rad(new[] { "#ffffff", c[1], c[2] }, 0.35, 0.3, 0.75), 1.6);
                            _s.Raw($"<ellipse cx=\"{F(x - r * 0.35)}\" cy=\"{F(y - r * 0.4)}\" rx=\"{F(r * 0.3)}\" ry=\"{F(r * 0.2)}\" fill=\"#ffffff\" opacity=\"0.9\"/>");
                        }
                        break;
                    case Side.Bug:
                        Path("M34 50 C26 34 12 28 6 36 C2 44 14 52 34 54 Z", Rad(new[] { "#ffffff", c[1], c[2] }, 0.4, 0.4, 0.8), 1.8);
                        Path("M34 58 C24 60 14 66 16 74 C22 78 30 70 34 62 Z", Rad(new[] { "#ffffff", c[1], c[2] }, 0.4, 0.4, 0.8), 1.8);
                        Line("M30 51 C22 46 14 42 9 40", dark, 0.9, " opacity=\"0.5\"");
                        break;
                    case Side.Streamers:
                        Path("M30 50 C18 50 12 60 6 72 L13 74 C17 64 22 58 30 58 Z", fill, 2);
                        Path("M30 62 C22 66 20 76 18 88 L25 87 C26 78 28 70 32 68 Z", fill, 2);
                        break;
                }
            }

            // ---- on top (drawn before the frame: the frame covers its foot) ----
            public void DrawTopper()
            {
                var c = _l.TopC;
                string fill = Lin(c), dark = C(c[2]), light = C(c[0]);
                switch (_l.Top)
                {
                    case Top.Star: Path(Star5(60, 15, 13, 6), fill, 2.2); Line("M60 6 L60 11", light, 1.2, " opacity=\"0.9\""); break;
                    case Top.Sparkle: Path(Spark4(60, 13, 11, 3.6), fill, 2); break;
                    case Top.Crown:
                        Path("M42 27 L40 9 L50 17 L60 5 L70 17 L80 9 L78 27 Z", fill, 2.2);
                        Circle(60, 18, 3, C("#e8384a"), 1.2); Circle(49, 21, 2.2, C("#3a7af0"), 1); Circle(71, 21, 2.2, C("#3ad07a"), 1);
                        break;
                    case Top.BigCrown:
                        Path("M38 28 L34 4 L46 14 L52 0 L60 10 L68 0 L74 14 L86 4 L82 28 Z", fill, 2.4);
                        Circle(60, 18, 3.6, C("#e8384a"), 1.2); Circle(46, 21, 2.6, C("#3a7af0"), 1); Circle(74, 21, 2.6, C("#3ad07a"), 1);
                        Circle(34, 4, 2.2, fill, 1.2); Circle(86, 4, 2.2, fill, 1.2); Circle(52, 0.5, 2, fill, 1.2); Circle(68, 0.5, 2, fill, 1.2);
                        break;
                    case Top.Heart: Path(Heart(60, 15, 12), fill, 2.2); Circle(55.5, 11, 2, light, 0, null, " opacity=\"0.85\""); break;
                    case Top.Gem:
                        Path("M48 14 L54 7 L66 7 L72 14 L60 28 Z", fill, 2.2);
                        Line("M48 14 L72 14 M54 7 L57 14 L60 28 M66 7 L63 14 L60 28", dark, 0.9, " opacity=\"0.7\"");
                        Path("M54 8.5 L57 13 L51 13 Z", light, 0, null, " opacity=\"0.9\"");
                        break;
                    case Top.Sprout:
                        Line("M60 26 C60 20 60 16 60 12", Ink, 3.6); Line("M60 26 C60 20 60 16 60 12", C(c[1]), 1.8);
                        Path("M60 14 C54 6 46 6 42 9 C46 16 54 17 60 14 Z", fill, 2);
                        Path("M60 12 C64 4 72 2 78 4 C76 12 68 15 60 12 Z", fill, 2);
                        break;
                    case Top.Flame:
                        Path("M60 2 C66 10 72 14 70 22 C69 27 64 29 60 29 C55 29 50 26 50 20 C50 14 54 12 56 8 C57 13 59 14 60 14 C60 10 59 6 60 2 Z", fill, 2.2);
                        Path("M60 13 C63 17 65 19 64 23 C63 26 57 26 56 23 C55 20 58 18 60 13 Z", C("#fffbe0"));
                        break;
                    case Top.Moon: Path("M64 2 A13 13 0 1 0 72 25 A10 10 0 1 1 64 2 Z", fill, 2.2); break;
                    case Top.Bow:
                        Path("M60 17 C52 8 42 8 42 16 C42 24 52 24 60 19 Z", fill, 2.2);
                        Path("M60 17 C68 8 78 8 78 16 C78 24 68 24 60 19 Z", fill, 2.2);
                        Path("M56 24 L52 30 M64 24 L68 30", "none", 3, C(c[1]));
                        Circle(60, 18, 4, fill, 2);
                        break;
                    case Top.Cherry:
                        Line("M54 20 C55 12 58 8 64 4 M66 20 C66 13 65 8 64 4", C("#5a8a2a"), 2);
                        Path("M64 4 C70 2 74 4 76 8 C70 9 66 8 64 4 Z", C("#7ad04a"), 1.4);
                        Circle(53, 21, 6.4, Rad(c), 2); Circle(67, 21, 6.4, Rad(c), 2);
                        Circle(51, 19, 1.6, "#ffffff", 0, null, " opacity=\"0.85\""); Circle(65, 19, 1.6, "#ffffff", 0, null, " opacity=\"0.85\"");
                        break;
                    case Top.Horn:
                        Path("M54 28 L60 -2 L66 28 Z", fill, 2.2);
                        Line("M55.5 21 L64.5 23 M56.8 14 L63.2 16 M58 7.5 L62 9", dark, 1.2, " opacity=\"0.7\"");
                        break;
                    case Top.Snowflake:
                        {
                            var sb = new StringBuilder();
                            for (int i = 0; i < 6; i++)
                            {
                                var (x, y) = Pol(60, 15, 12, i * 60); var (mx, my) = Pol(60, 15, 7, i * 60);
                                var (a1x, a1y) = Pol(mx, my, 4, i * 60 + 45); var (a2x, a2y) = Pol(mx, my, 4, i * 60 - 45);
                                sb.Append($"M60 15L{F(x)} {F(y)}M{F(mx)} {F(my)}L{F(a1x)} {F(a1y)}M{F(mx)} {F(my)}L{F(a2x)} {F(a2y)}");
                            }
                            Line(sb.ToString(), Ink, 4.6); Line(sb.ToString(), light, 2.2);
                            break;
                        }
                    case Top.Bolt: Path("M64 0 L48 17 L58 17 L52 30 L72 11 L62 11 L68 0 Z", fill, 2.2); break;
                    case Top.Sun:
                        {
                            var sb = new StringBuilder();
                            for (int i = 0; i < 8; i++) { var (a, b) = Pol(60, 15, 8, i * 45 - 12); var (t, u) = Pol(60, 15, 14, i * 45); var (d, e) = Pol(60, 15, 8, i * 45 + 12); sb.Append($"M{F(a)} {F(b)}L{F(t)} {F(u)}L{F(d)} {F(e)}Z"); }
                            Path(sb.ToString(), fill, 1.8);
                            Circle(60, 15, 8, Rad(c), 2);
                            break;
                        }
                    case Top.Pearl:
                        Circle(60, 16, 9, Rad(new[] { "#ffffff", c[1], c[2] }, 0.35, 0.3, 0.75), 2.2);
                        _s.Raw("<ellipse cx=\"56.5\" cy=\"12.5\" rx=\"3\" ry=\"2\" fill=\"#ffffff\" opacity=\"0.9\"/>");
                        break;
                    case Top.Mushroom:
                        Path("M38 28 C38 12 48 4 60 4 C72 4 82 12 82 28 Z", fill, 2.4);
                        Circle(50, 14, 3.2, C("#ffffff")); Circle(66, 10, 2.6, C("#ffffff")); Circle(72, 20, 2.4, C("#ffffff")); Circle(58, 22, 2, C("#ffffff"));
                        break;
                    case Top.Antennae:
                        Line("M54 26 C52 18 48 12 44 8 M66 26 C68 18 72 12 76 8", Ink, 2.2);
                        Circle(44, 8, 4, fill, 1.8); Circle(76, 8, 4, fill, 1.8);
                        break;
                    case Top.Starfish:
                        Path(Rounded(Ring(5, 15, 0, 7, 60, 16), 2.6), fill, 2.2);
                        foreach (var (x, y) in Ring(5, 8, 0, -1, 60, 16)) Circle(x, y, 1.1, light);
                        break;
                    case Top.Flower:
                        for (int i = 0; i < 5; i++) { var (x, y) = Pol(60, 15, 7, i * 72); Circle(x, y, 5.6, fill, 1.8); }
                        Circle(60, 15, 4.2, C("#ffd84a"), 1.6);
                        break;
                    case Top.Planet:
                        Circle(60, 14, 10, Rad(c), 2.2);
                        _s.Raw($"<ellipse cx=\"60\" cy=\"15\" rx=\"18\" ry=\"4.6\" fill=\"none\" stroke=\"{Ink}\" stroke-width=\"3.6\" transform=\"rotate(-14 60 15)\"/>");
                        _s.Raw($"<ellipse cx=\"60\" cy=\"15\" rx=\"18\" ry=\"4.6\" fill=\"none\" stroke=\"{C("#fff4c8")}\" stroke-width=\"1.6\" transform=\"rotate(-14 60 15)\"/>");
                        break;
                    case Top.Horns:
                        Path("M44 28 C38 20 36 12 40 2 C42 12 46 18 52 22 Z", fill, 2.2);
                        Path("M76 28 C82 20 84 12 80 2 C78 12 74 18 68 22 Z", fill, 2.2);
                        break;
                    case Top.Crest:
                        Path("M60 28 C54 20 50 10 52 0 C56 8 58 12 60 14 C60 8 62 2 66 -2 C66 8 66 14 64 18 C68 12 74 8 80 8 C74 14 68 22 66 28 Z", fill, 2.2);
                        break;
                    case Top.Halo:
                        _s.Raw($"<ellipse cx=\"60\" cy=\"12\" rx=\"20\" ry=\"6\" fill=\"none\" stroke=\"{Ink}\" stroke-width=\"6\"/>");
                        _s.Raw($"<ellipse cx=\"60\" cy=\"12\" rx=\"20\" ry=\"6\" fill=\"none\" stroke=\"{fill}\" stroke-width=\"3.4\"/>");
                        break;
                    case Top.Bubble:
                        Circle(60, 14, 11, Rad(new[] { "#ffffff", c[1], c[2] }, 0.35, 0.3, 0.8), 2.2);
                        _s.Raw("<ellipse cx=\"55.5\" cy=\"9.5\" rx=\"3.4\" ry=\"2.2\" fill=\"#ffffff\" opacity=\"0.9\" transform=\"rotate(-30 55.5 9.5)\"/>");
                        break;
                }
            }

            static string Star5(double cx, double cy, double R, double r) => Rounded(Ring(5, R, 0, r, cx, cy), 1.6);
            static string Spark4(double cx, double cy, double R, double r) =>
                $"M{F(cx)} {F(cy - R)}Q{F(cx + r * 0.35)} {F(cy - r * 0.35)} {F(cx + R)} {F(cy)}Q{F(cx + r * 0.35)} {F(cy + r * 0.35)} {F(cx)} {F(cy + R)}Q{F(cx - r * 0.35)} {F(cy + r * 0.35)} {F(cx - R)} {F(cy)}Q{F(cx - r * 0.35)} {F(cy - r * 0.35)} {F(cx)} {F(cy - R)}Z";
            static string Heart(double cx, double cy, double s)
            {
                double k = s / 12;
                string P(double x, double y) => F(cx + x * k) + " " + F(cy + y * k);
                return $"M{P(0, 11)}C{P(-14, 2)} {P(-12, -11)} {P(-5, -10)}C{P(-2, -10)} {P(0, -7)} {P(0, -5)}C{P(0, -7)} {P(2, -10)} {P(5, -10)}C{P(12, -11)} {P(14, 2)} {P(0, 11)}Z";
            }

            // ---- the frame ----
            string FrameD()
            {
                int n = _l.N;
                switch (_l.Frame)
                {
                    case Frame.Squircle: return UiSvg.RRect(25, 22, 70, 72, new[] { 18f, 18, 18, 18 });
                    case Frame.Scallop: return Bumps(n > 0 ? n : 12, 33, 0.8, 180.0 / (n > 0 ? n : 12));
                    case Frame.Petal: return Bumps(n > 0 ? n : 8, 31, 0.95, 180.0 / (n > 0 ? n : 8));
                    case Frame.Flower: return Bumps(n > 0 ? n : 6, 28, 1.1, 0);
                    case Frame.Shell: return Bumps(n > 0 ? n : 14, 34, 0.6, 180.0 / (n > 0 ? n : 14));
                    case Frame.Cloud: return Bumps(9, 31, 0.9, 20);
                    case Frame.Hex: return Rounded(Ring(6, 38, 0), 6);
                    case Frame.Oct: return Rounded(Ring(8, 37, 22.5), 5);
                    case Frame.Diamond: return Rounded(new List<(double, double)> { (60, 16), (102, 58), (60, 100), (18, 58) }, 8);
                    case Frame.Crystal: return Rounded(new List<(double, double)> { (60, 16), (93, 32), (98, 68), (60, 98), (22, 68), (27, 32) }, 4);
                    case Frame.Shield: return "M24 28 Q42 20 60 18 Q78 20 96 28 L96 56 Q96 84 60 100 Q24 84 24 56 Z";
                    case Frame.Heart: return Heart(60, 60, 40);
                    case Frame.Burst: return Rounded(Ring(n > 0 ? n : 16, 39, 0, 33), 1.2);
                    case Frame.Spiky: return Rounded(Ring(n > 0 ? n : 10, 41, 0, 32), 1.4);
                    case Frame.Drop: return "M60 12 C66 24 96 36 94 62 A34 34 0 0 1 26 62 C24 36 54 24 60 12 Z";
                    case Frame.Gear:
                        {
                            int t = n > 0 ? n : 12;
                            var pts = new List<(double, double)>();
                            for (int i = 0; i < t; i++)
                            {
                                double a = 360.0 * i / t, w = 360.0 / t;
                                pts.Add(Pol(Cx, Cy, 33, a - w * 0.5)); pts.Add(Pol(Cx, Cy, 38, a - w * 0.28)); pts.Add(Pol(Cx, Cy, 38, a + w * 0.28)); pts.Add(Pol(Cx, Cy, 33, a + w * 0.5));
                            }
                            return Rounded(pts, 1.2);
                        }
                    default: return "M60 24 A34 34 0 1 1 59.99 24 Z";
                }
            }

            public void DrawFrame()
            {
                string d = FrameD();
                // a drop under it (a darker copy 2.5 lower), then the frame with its ink outline and a light inner edge
                Path(d, Ink, 3, Ink, " transform=\"translate(0 2.5)\"");
                Path(d, Lin(_l.Metal, _l.Metal.Length == 4 ? new[] { 0f, 0.35f, 0.7f, 1f } : null), 2.6);
                Path(d, "none", 1.2, C("#ffffff"), " opacity=\"0.45\" transform=\"translate(60 58) scale(0.93) translate(-60 -58)\"");
            }

            // ---- the band (the XP ring lies over it) and the medallion ----
            public void DrawBand()
            {
                var b = _l.Band ?? new[] { _l.Metal[0], _l.Metal[1], _l.Metal[_l.Metal.Length - 1] };
                Circle(Cx, Cy, 31, Lin(b), 2.2);
                if (_l.Studs > 0)
                    foreach (var (x, y) in Ring(_l.Studs, 27.2, 180.0 / _l.Studs))
                        Circle(x, y, 1.7, C(_l.StudC), 0.7);
            }

            public void DrawOrb()
            {
                Circle(Cx, Cy, 23.4, Rad(_l.Orb, 0.4, 0.3, 0.75), 1.8);
                if (_l.Pattern != Pattern.None)
                {
                    var clip = _s.NewId("oc");
                    _s.Def($"<clipPath id=\"{clip}\"><circle cx=\"60\" cy=\"58\" r=\"22.4\"/></clipPath>");
                    _s.Open($"clip-path=\"url(#{clip})\"");
                    DrawPattern();
                    _s.Close();
                }
                // the gloss over its top
                _s.Raw($"<path d=\"M44 50 C46 40 54 36 62 36 C70 36 76 40 77 46 C70 42 54 42 44 50 Z\" fill=\"#ffffff\" opacity=\"0.42\"/>");
            }

            void DrawPattern()
            {
                string pc = C(_l.PatternC);
                switch (_l.Pattern)
                {
                    case LevelLooks.Pattern.Dots:
                        for (int y = 38; y <= 80; y += 8) for (int x = 38 + (y / 8 % 2) * 4; x <= 84; x += 8) Circle(x, y, 1.6, pc);
                        break;
                    case LevelLooks.Pattern.Stripes:
                        {
                            var sb = new StringBuilder();
                            for (int i = -6; i <= 6; i++) { double x = 60 + i * 9; sb.Append($"M{F(x - 30)} 90L{F(x + 4)} 30L{F(x + 8.5)} 30L{F(x - 25.5)} 90Z"); }
                            Path(sb.ToString(), pc);
                            break;
                        }
                    case LevelLooks.Pattern.Zigzag:
                        {
                            var sb = new StringBuilder();
                            for (int row = 0; row < 6; row++)
                            {
                                double y = 40 + row * 8;
                                sb.Append($"M30 {F(y)}");
                                for (int i = 0; i < 10; i++) sb.Append($"L{F(34 + i * 6)} {F(y + (i % 2 == 0 ? -3 : 3))}");
                            }
                            Line(sb.ToString(), pc, 1.6);
                            break;
                        }
                    case LevelLooks.Pattern.Swirl:
                        {
                            var sb = new StringBuilder("M60 58");
                            for (int i = 1; i <= 80; i++) { double a = i * 0.25, r = i * 0.34; sb.Append($"L{F(60 + r * Math.Cos(a))} {F(58 + r * Math.Sin(a))}"); }
                            Line(sb.ToString(), pc, 4.2);
                            break;
                        }
                    case LevelLooks.Pattern.Stars:
                        foreach (var (x, y, r) in new[] { (50.0, 46.0, 3.2), (70.0, 50.0, 2.4), (46.0, 66.0, 2.2), (68.0, 70.0, 3.0), (60.0, 60.0, 1.8), (76.0, 62.0, 1.6), (42.0, 56.0, 1.6) })
                            Path(Spark4(x, y, r, r * 0.35), pc);
                        break;
                    case LevelLooks.Pattern.Hearts:
                        foreach (var (x, y) in new[] { (50.0, 48.0), (70.0, 52.0), (48.0, 68.0), (68.0, 70.0) }) Path(Heart(x, y, 4), pc);
                        break;
                    case LevelLooks.Pattern.Sprinkles:
                        {
                            string[] cols = { "#ff6b8a", "#ffe066", "#7bd8f8", "#9af07a", "#ffffff", "#c89aff" };
                            int i = 0;
                            for (int y = 40; y <= 78; y += 7) for (int x = 40 + (y % 2) * 3; x <= 82; x += 9)
                                {
                                    double a = (x * 37 + y * 53) % 180;
                                    _s.Raw($"<rect x=\"-2.6\" y=\"-0.9\" width=\"5.2\" height=\"1.8\" rx=\"0.9\" fill=\"{C(cols[i++ % cols.Length])}\" transform=\"translate({x} {y}) rotate({F(a)})\"/>");
                                }
                            break;
                        }
                    case LevelLooks.Pattern.Waves:
                        {
                            var sb = new StringBuilder();
                            for (int row = 0; row < 6; row++)
                            {
                                double y = 40 + row * 8;
                                sb.Append($"M34 {F(y)}");
                                for (int i = 0; i < 6; i++) sb.Append($"q{F(4.5)} {F(-3.5)} 9 0");
                            }
                            Line(sb.ToString(), pc, 1.8);
                            break;
                        }
                    case LevelLooks.Pattern.Scales:
                        for (int row = 0; row < 7; row++)
                            for (int i = 0; i < 7; i++) { double x = 34 + i * 8 + (row % 2) * 4, y = 38 + row * 6; Line($"M{F(x - 4)} {F(y)}A4 4 0 0 0 {F(x + 4)} {F(y)}", pc, 1.2); }
                        break;
                    case LevelLooks.Pattern.Grain:
                        for (int i = 1; i <= 5; i++) _s.Raw($"<ellipse cx=\"66\" cy=\"62\" rx=\"{F(i * 5.5)}\" ry=\"{F(i * 4)}\" fill=\"none\" stroke=\"{pc}\" stroke-width=\"1.1\"/>");
                        break;
                    case LevelLooks.Pattern.Crack:
                        Line("M42 44 L50 52 L47 60 L56 66 L54 76 M50 52 L60 50 L68 44 M56 66 L66 68 L74 64 M60 50 L64 58 L72 60", pc, 1.4);
                        break;
                    case LevelLooks.Pattern.Bubbles:
                        foreach (var (x, y, r) in new[] { (48.0, 66.0, 3.4), (56.0, 50.0, 2.2), (70.0, 62.0, 4.0), (64.0, 74.0, 2.0), (74.0, 46.0, 2.6), (44.0, 50.0, 1.6) })
                            Circle(x, y, r, "none", 1.2, pc);
                        break;
                    case LevelLooks.Pattern.Nebula:
                        Circle(52, 52, 14, Rad(new[] { "#ff6ad8", "#ff6ad8" }, 0.5, 0.5, 0.5, new[] { 0f, 1f }, "0"), 0, null, " opacity=\"0.8\"");
                        Circle(68, 64, 14, Rad(new[] { "#5ac8ff", "#5ac8ff" }, 0.5, 0.5, 0.5, new[] { 0f, 1f }, "0"), 0, null, " opacity=\"0.8\"");
                        foreach (var (x, y, r) in new[] { (48.0, 44.0, 1.0), (72.0, 48.0, 1.4), (56.0, 72.0, 1.0), (66.0, 56.0, 0.8), (44.0, 62.0, 1.2), (76.0, 68.0, 0.9) }) Circle(x, y, r, C("#ffffff"));
                        break;
                    case LevelLooks.Pattern.Rainbow:
                        for (int i = 0; i < RAINBOW.Length; i++) Circle(60, 84, 34 - i * 4, "none", 4, C(RAINBOW[i]), " opacity=\"0.85\"");
                        break;
                    case LevelLooks.Pattern.Facets:
                        {
                            var pts = Ring(8, 23, 22.5);
                            var sb = new StringBuilder("M50 50L70 50L70 66L50 66Z");
                            foreach (var (x, y) in pts) sb.Append($"M60 58L{F(x)} {F(y)}");
                            Line(sb.ToString(), pc, 1, "");
                            Path("M50 50 L60 38 L70 50 Z", C("#ffffff"), 0, null, " opacity=\"0.3\"");
                            break;
                        }
                    case LevelLooks.Pattern.Prism:
                        for (int i = 0; i < 6; i++)
                        {
                            var (ax, ay) = Pol(Cx, Cy, 30, i * 60); var (bx, by) = Pol(Cx, Cy, 30, i * 60 + 60);
                            Path($"M60 58L{F(ax)} {F(ay)}L{F(bx)} {F(by)}Z", C(RAINBOW[i]), 0, null, " opacity=\"0.55\"");
                        }
                        Line("M60 34L60 82M39 46L81 70M39 70L81 46", C("#ffffff"), 1, " opacity=\"0.7\"");
                        break;
                    case LevelLooks.Pattern.Stitch:
                        Circle(Cx, Cy, 18, "none", 1.4, pc, " stroke-dasharray=\"3 2.4\"");
                        break;
                    case LevelLooks.Pattern.Honeycomb:
                        for (int row = -2; row <= 2; row++)
                            for (int col = -2; col <= 2; col++)
                            {
                                double x = 60 + col * 10.4 + (Math.Abs(row) % 2) * 5.2, y = 58 + row * 9;
                                Path(Poly(Ring(6, 6, 0, -1, x, y)), "none", 1.2, pc);
                            }
                        break;
                    case LevelLooks.Pattern.Frost:
                        {
                            var sb = new StringBuilder();
                            foreach (var (x, y, r) in new[] { (50.0, 48.0, 7.0), (70.0, 64.0, 8.0), (66.0, 44.0, 4.0), (48.0, 70.0, 4.6) })
                                for (int i = 0; i < 6; i++) { var (px, py) = Pol(x, y, r, i * 60); sb.Append($"M{F(x)} {F(y)}L{F(px)} {F(py)}"); }
                            Line(sb.ToString(), pc, 1.2);
                            break;
                        }
                    case LevelLooks.Pattern.Eye:
                        _s.Raw($"<ellipse cx=\"60\" cy=\"58\" rx=\"4.6\" ry=\"17\" fill=\"{pc}\"/>");
                        Line("M38 58 C46 52 52 50 60 50 C68 50 74 52 82 58", C("rgba(120,60,0,0.35)"), 1);
                        break;
                    case LevelLooks.Pattern.SunRays:
                        {
                            var sb = new StringBuilder();
                            for (int i = 0; i < 12; i++) { var (ax, ay) = Pol(Cx, Cy, 30, i * 30 - 6); var (bx, by) = Pol(Cx, Cy, 30, i * 30 + 6); sb.Append($"M60 58L{F(ax)} {F(ay)}L{F(bx)} {F(by)}Z"); }
                            Path(sb.ToString(), pc);
                            break;
                        }
                }
            }

            // ---- the LEVEL ribbon (where HudArt.CrestText's ring clip expects it) ----
            public void DrawRibbon()
            {
                var r = _l.Rib;
                Path("M36 86 L21 87.5 L26.5 92.5 L21 98 L36 96.5Z M84 86 L99 87.5 L93.5 92.5 L99 98 L84 96.5Z", C(r[2]), 1.8);
                Path("M33 83.5 Q60 78 87 83.5 L87 97 Q60 91.5 33 97Z", Lin(r), 2);
                Line("M35.5 84.6 Q60 79.6 84.5 84.6", C("#fffbe8"), 0.9, " opacity=\"0.85\"");
                const string t = "LEVEL";
                const float size = 8.6f, ls = 1.1f;
                var font = UiFont.Get("Fredoka_700Bold");
                font.Layout(t, size, ls, out float adv);
                _s.Glyphs(t, 60 - (adv - ls) / 2, 92.2f, "Fredoka_700Bold", size, ls, C(_l.RibText));
            }

            public void DrawSparkles()
            {
                var at = new[] { (14.0, 16.0, 4.2), (104.0, 22.0, 3.6), (10.0, 82.0, 3.0), (110.0, 80.0, 3.4), (30.0, 6.0, 2.6), (92.0, 6.0, 3.0), (2.0, 50.0, 2.6), (118.0, 48.0, 2.8) };
                for (int i = 0; i < Math.Min(_l.Sparkles, at.Length); i++) Spark(at[i].Item1, at[i].Item2, at[i].Item3, "#fffbe6");
            }

            void Spark(double x, double y, double r, string c) => Path(Spark4(x, y, r, r * 0.3), C(c), 0.8, C(_l.Ink == "#6b4426" ? "#c88a2a" : _l.Ink), " opacity=\"0.95\"");

            // ---- the number (as HudArt.CrestText's: the dark copy 1.5 lower, then the gold) ----
            public void DrawNumber(int level)
            {
                string t = level.ToString(CultureInfo.InvariantCulture);
                float size = level > 99 ? 20 : level > 9 ? 24 : 27;
                var font = UiFont.Get("Fredoka_700Bold");
                font.Layout(t, size, 0, out float adv);
                float x = 60 - adv / 2, k = size / font.UnitsPerEm;
                var id = _s.NewId("ng");
                _s.Def($"<linearGradient id=\"{id}\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" y1=\"{F(font.Ascender)}\" x2=\"0\" y2=\"{F(font.Descender)}\"><stop offset=\"0\" stop-color=\"{C("#fffbe0")}\"/><stop offset=\"0.35\" stop-color=\"{C("#ffd85a")}\"/><stop offset=\"0.7\" stop-color=\"{C("#f0a21c")}\"/><stop offset=\"1\" stop-color=\"{C("#b8640a")}\"/></linearGradient>");
                string ink = C("#3d1268");
                _s.Glyphs(t, x, 67.5f, "Fredoka_700Bold", size, 0, "none", $"stroke=\"{ink}\" stroke-width=\"{F(6 / k)}\" stroke-linejoin=\"round\"");
                _s.Glyphs(t, x, 67.5f, "Fredoka_700Bold", size, 0, ink);
                _s.Glyphs(t, x, 66f, "Fredoka_700Bold", size, 0, "none", $"stroke=\"{ink}\" stroke-width=\"{F(3 / k)}\" stroke-linejoin=\"round\"");
                _s.Glyphs(t, x, 66f, "Fredoka_700Bold", size, 0, $"url(#{id})");
            }
        }
    }
}
