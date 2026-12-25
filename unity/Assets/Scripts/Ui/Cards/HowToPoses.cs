// Made by tools/unity/howto-poses (poses.mjs): don't edit, run it again.
// HOW TO PLAY's action poses (Resources/HowTo/poses/<name>.png): each one's size and ground, in units of its creature's
// height at rest, and each creature's height / width at rest. HowToArt.Pose stands them where a cut-out would stand.
using System.Collections.Generic;

namespace SquishSquad.Ui.Cards
{
    public static class HowToPoses
    {
        /// <summary>A pose's picture: its width and height over the creature's height at rest, the body's middle across
        /// it (0..1 from the left) and the ground down it (0..1 from the top; over 1: the feet are off it).</summary>
        public readonly struct Pose
        {
            public readonly string Key; public readonly float W, H, Ax, Gy;
            public Pose(string key, float w, float h, float ax, float gy) { Key = key; W = w; H = h; Ax = ax; Gy = gy; }
        }

        /// <summary>Each creature's height / width at rest, as the rig draws it.</summary>
        public static readonly Dictionary<string, float> RestAr = new Dictionary<string, float>
        {
            ["bao"] = 0.8420f,
            ["berri"] = 1.0105f,
            ["biscuit"] = 0.9491f,
            ["choco"] = 1.0254f,
            ["frybo"] = 1.1421f,
            ["mallow"] = 0.7437f,
            ["mittens"] = 1.1385f,
            ["peachy"] = 1.0052f,
            ["pina"] = 1.3512f,
        };

        public static readonly Dictionary<string, Pose> All = new Dictionary<string, Pose>
        {
            ["bao-happy"] = new Pose("bao", 1.0290f, 1.2108f, 0.5000f, 1.0623f),
            ["bao-hop"] = new Pose("bao", 1.0890f, 1.1741f, 0.5009f, 1.2488f),
            ["bao-rinse"] = new Pose("bao", 1.2650f, 1.0677f, 0.5000f, 1.0181f),
            ["bao-shimmy"] = new Pose("bao", 1.2089f, 1.1393f, 0.4256f, 0.8964f),
            ["bao-surprised"] = new Pose("bao", 1.4139f, 1.3636f, 0.5007f, 1.0028f),
            ["bao-worried"] = new Pose("bao", 1.1857f, 1.0155f, 0.5008f, 0.9962f),
            ["berri-happy"] = new Pose("berri", 0.9896f, 1.0864f, 0.5000f, 1.0715f),
            ["berri-lifted"] = new Pose("berri", 1.0207f, 1.1537f, 0.5000f, 0.9970f),
            ["biscuit-happy"] = new Pose("biscuit", 0.9445f, 1.1270f, 0.5009f, 1.0921f),
            ["biscuit-scrub"] = new Pose("biscuit", 1.0626f, 1.0429f, 0.4992f, 0.9966f),
            ["biscuit-shiver"] = new Pose("biscuit", 1.1753f, 0.9481f, 0.4893f, 1.0113f),
            ["biscuit-sleep"] = new Pose("biscuit", 1.1789f, 0.9463f, 0.5076f, 0.9962f),
            ["biscuit-sob"] = new Pose("biscuit", 1.3381f, 0.9249f, 0.5047f, 0.9961f),
            ["choco-cross"] = new Pose("choco", 0.9752f, 1.0132f, 0.5017f, 0.9951f),
            ["choco-happy"] = new Pose("choco", 0.8083f, 1.1967f, 0.5010f, 1.0345f),
            ["choco-sob"] = new Pose("choco", 0.9521f, 1.0446f, 0.5052f, 0.9968f),
            ["choco-surprised"] = new Pose("choco", 0.9074f, 1.2331f, 0.5009f, 1.0147f),
            ["frybo-cry"] = new Pose("frybo", 0.9043f, 0.9458f, 0.5018f, 0.9966f),
            ["frybo-happy"] = new Pose("frybo", 0.9203f, 1.0797f, 0.5000f, 1.0561f),
            ["frybo-hop"] = new Pose("frybo", 0.8612f, 1.1372f, 0.4991f, 1.1417f),
            ["frybo-surprised"] = new Pose("frybo", 0.7927f, 1.2839f, 0.5000f, 1.0335f),
            ["mallow-cry"] = new Pose("mallow", 1.4392f, 0.9685f, 0.5016f, 0.9953f),
            ["mallow-happy"] = new Pose("mallow", 1.2432f, 1.1757f, 0.4991f, 1.0230f),
            ["mallow-sleep"] = new Pose("mallow", 1.4392f, 0.9505f, 0.5047f, 0.9953f),
            ["mallow-surprised"] = new Pose("mallow", 1.1284f, 1.4459f, 0.5000f, 1.0389f),
            ["mittens-dance"] = new Pose("mittens", 0.8600f, 1.0950f, 0.5766f, 1.0137f),
            ["mittens-eat"] = new Pose("mittens", 0.8950f, 0.9583f, 0.4832f, 0.9965f),
            ["mittens-fever"] = new Pose("mittens", 0.7967f, 1.1333f, 0.5345f, 1.1103f),
            ["mittens-happy"] = new Pose("mittens", 0.8133f, 1.2300f, 0.5584f, 1.1070f),
            ["mittens-hop"] = new Pose("mittens", 0.8150f, 1.1683f, 0.5266f, 1.1712f),
            ["mittens-hug"] = new Pose("mittens", 0.8850f, 1.0083f, 0.5000f, 0.9967f),
            ["mittens-joy"] = new Pose("mittens", 0.8317f, 1.0733f, 0.5481f, 1.0342f),
            ["mittens-land"] = new Pose("mittens", 0.9717f, 0.9233f, 0.4708f, 1.0415f),
            ["mittens-press"] = new Pose("mittens", 1.1500f, 0.7033f, 0.4877f, 0.9953f),
            ["mittens-shampoo"] = new Pose("mittens", 0.8667f, 1.0233f, 0.5240f, 0.9967f),
            ["mittens-spin"] = new Pose("mittens", 0.6883f, 1.2133f, 0.5363f, 1.0948f),
            ["mittens-squish"] = new Pose("mittens", 1.2083f, 0.6183f, 0.4890f, 0.9946f),
            ["mittens-starjump"] = new Pose("mittens", 0.6950f, 1.3867f, 0.5216f, 1.0000f),
            ["mittens-step"] = new Pose("mittens", 0.9867f, 0.9483f, 0.5785f, 1.0650f),
            ["mittens-turn"] = new Pose("mittens", 0.9450f, 0.9067f, 0.5141f, 0.9890f),
            ["mittens-want"] = new Pose("mittens", 0.7617f, 1.0817f, 0.5350f, 1.0385f),
            ["mittens-yuck"] = new Pose("mittens", 0.9250f, 0.9550f, 0.4964f, 0.9965f),
            ["peachy-happy"] = new Pose("peachy", 1.0035f, 1.0087f, 0.4991f, 0.9966f),
            ["peachy-hug"] = new Pose("peachy", 1.0295f, 1.0191f, 0.4933f, 0.9966f),
            ["peachy-sleep"] = new Pose("peachy", 1.0573f, 0.9583f, 0.5049f, 0.9982f),
            ["peachy-surprised"] = new Pose("peachy", 0.8420f, 1.1979f, 0.5000f, 0.9971f),
            ["peachy-worried"] = new Pose("peachy", 0.9965f, 1.0156f, 0.5009f, 0.9966f),
            ["pina-cry"] = new Pose("pina", 0.7682f, 0.9371f, 0.5032f, 0.9965f),
            ["pina-happy"] = new Pose("pina", 0.8013f, 0.9983f, 0.5217f, 0.9851f),
            ["pina-hop"] = new Pose("pina", 0.6755f, 1.1573f, 0.5012f, 1.1903f),
            ["pina-surprised"] = new Pose("pina", 0.7682f, 1.1474f, 0.4989f, 0.9971f),
        };
    }
}
