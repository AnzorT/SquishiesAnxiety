// reno-draw.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_draw_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        static System.Text.RegularExpressions.Regex RX1;
        static System.Text.RegularExpressions.Regex RX2;
        static System.Text.RegularExpressions.Regex RX3;
        static System.Text.RegularExpressions.Regex RX4;
        static System.Text.RegularExpressions.Regex RX5;
        static System.Text.RegularExpressions.Regex RX6;
        static System.Text.RegularExpressions.Regex RX7;
        static System.Text.RegularExpressions.Regex RX8;
        static System.Text.RegularExpressions.Regex RX9;
        static System.Text.RegularExpressions.Regex RX10;
        static System.Text.RegularExpressions.Regex RX11;
        static System.Text.RegularExpressions.Regex RX12;
        static System.Text.RegularExpressions.Regex RX13;
        static System.Text.RegularExpressions.Regex RX14;
        static System.Text.RegularExpressions.Regex RX15;
        static System.Text.RegularExpressions.Regex RX16;
        static System.Text.RegularExpressions.Regex RX17;
        static System.Text.RegularExpressions.Regex RX18;
        static System.Text.RegularExpressions.Regex RX19;
        static System.Text.RegularExpressions.Regex RX20;
        static System.Text.RegularExpressions.Regex RX21;
        static System.Text.RegularExpressions.Regex RX22;
        static System.Text.RegularExpressions.Regex RX23;
        static System.Text.RegularExpressions.Regex RX24;
        static System.Text.RegularExpressions.Regex RX25;
        static System.Text.RegularExpressions.Regex RX26;
        static System.Text.RegularExpressions.Regex RX27;
        static System.Text.RegularExpressions.Regex RX28;
        static System.Text.RegularExpressions.Regex RX29;
        static System.Text.RegularExpressions.Regex RX30;
        static System.Text.RegularExpressions.Regex RX31;
        static System.Text.RegularExpressions.Regex RX32;
        static System.Text.RegularExpressions.Regex RX33;
        static System.Text.RegularExpressions.Regex RX34;
        static System.Text.RegularExpressions.Regex RX35;
        static System.Text.RegularExpressions.Regex RX36;
        static System.Text.RegularExpressions.Regex RX37;
        static System.Text.RegularExpressions.Regex RX38;
        static System.Text.RegularExpressions.Regex RX39;
        static System.Text.RegularExpressions.Regex RX40;
        static System.Text.RegularExpressions.Regex RX41;
        static System.Text.RegularExpressions.Regex RX42;
        static System.Text.RegularExpressions.Regex RX43;
        static System.Text.RegularExpressions.Regex RX44;
        static System.Text.RegularExpressions.Regex RX45;
        static System.Text.RegularExpressions.Regex RX46;
        static System.Text.RegularExpressions.Regex RX47;
        static System.Text.RegularExpressions.Regex RX48;
        static System.Text.RegularExpressions.Regex RX49;
        static System.Text.RegularExpressions.Regex RX50;
        static System.Text.RegularExpressions.Regex RX51;
        static System.Text.RegularExpressions.Regex RX52;
        static System.Text.RegularExpressions.Regex RX53;
        static System.Text.RegularExpressions.Regex RX54;
        static System.Text.RegularExpressions.Regex RX55;
        static System.Text.RegularExpressions.Regex RX56;
        static System.Text.RegularExpressions.Regex RX57;
        static System.Text.RegularExpressions.Regex RX58;
        static System.Text.RegularExpressions.Regex RX59;
        static System.Text.RegularExpressions.Regex RX60;
        static System.Text.RegularExpressions.Regex RX61;
        static System.Text.RegularExpressions.Regex RX62;
        static System.Text.RegularExpressions.Regex RX63;
        static System.Text.RegularExpressions.Regex RX64;
        static System.Text.RegularExpressions.Regex RX65;
        static System.Text.RegularExpressions.Regex RX66;
        static System.Text.RegularExpressions.Regex RX67;
        static System.Text.RegularExpressions.Regex RX68;
        static System.Text.RegularExpressions.Regex RX69;
        static System.Text.RegularExpressions.Regex RX70;
        static System.Text.RegularExpressions.Regex RX71;
        static System.Text.RegularExpressions.Regex RX72;
        static System.Text.RegularExpressions.Regex RX73;
        static System.Text.RegularExpressions.Regex RX74;
        static System.Text.RegularExpressions.Regex RX75;
        static System.Text.RegularExpressions.Regex RX76;
        static System.Text.RegularExpressions.Regex RX77;
        static System.Text.RegularExpressions.Regex RX78;
        static System.Text.RegularExpressions.Regex RX79;
        static System.Text.RegularExpressions.Regex RX80;
        static System.Text.RegularExpressions.Regex RX81;
        static System.Text.RegularExpressions.Regex RX82;
        static System.Text.RegularExpressions.Regex RX83;
        static System.Text.RegularExpressions.Regex RX84;
        static System.Text.RegularExpressions.Regex RX85;
        static System.Text.RegularExpressions.Regex RX86;
        static System.Text.RegularExpressions.Regex RX87;
        static System.Text.RegularExpressions.Regex RX88;
        static System.Text.RegularExpressions.Regex RX89;
        static System.Text.RegularExpressions.Regex RX90;
        static System.Text.RegularExpressions.Regex RX91;
        static System.Text.RegularExpressions.Regex RX92;
        static System.Text.RegularExpressions.Regex RX93;
        static System.Text.RegularExpressions.Regex RX94;
        static System.Text.RegularExpressions.Regex RX95;
        static System.Text.RegularExpressions.Regex RX96;
        static System.Text.RegularExpressions.Regex RX97;
        static System.Text.RegularExpressions.Regex RX98;
        static System.Text.RegularExpressions.Regex RX99;
        static System.Text.RegularExpressions.Regex RX100;
        static System.Text.RegularExpressions.Regex RX101;
        static System.Text.RegularExpressions.Regex RX102;
        static System.Text.RegularExpressions.Regex RX103;
        static System.Text.RegularExpressions.Regex RX104;
        static System.Text.RegularExpressions.Regex RX105;
        static System.Text.RegularExpressions.Regex RX106;
        static System.Text.RegularExpressions.Regex RX107;
        static System.Text.RegularExpressions.Regex RX108;
        static System.Text.RegularExpressions.Regex RX109;
        static System.Text.RegularExpressions.Regex RX110;
        static System.Text.RegularExpressions.Regex RX111;
        static System.Text.RegularExpressions.Regex RX112;
        static System.Text.RegularExpressions.Regex RX113;
        static System.Text.RegularExpressions.Regex RX114;
        static System.Text.RegularExpressions.Regex RX115;
        static System.Text.RegularExpressions.Regex RX116;
        static System.Text.RegularExpressions.Regex RX117;
        static System.Text.RegularExpressions.Regex RX118;
        static System.Text.RegularExpressions.Regex RX119;
        static System.Text.RegularExpressions.Regex RX120;
        static System.Text.RegularExpressions.Regex RX121;
        static System.Text.RegularExpressions.Regex RX122;
        static System.Text.RegularExpressions.Regex RX123;
        static System.Text.RegularExpressions.Regex RX124;
        static System.Text.RegularExpressions.Regex RX125;
        static System.Text.RegularExpressions.Regex RX126;
        static System.Text.RegularExpressions.Regex RX127;
        static System.Text.RegularExpressions.Regex RX128;
        static System.Text.RegularExpressions.Regex RX129;
        static System.Text.RegularExpressions.Regex RX130;
        static System.Text.RegularExpressions.Regex RX131;
        static System.Text.RegularExpressions.Regex RX132;
        static System.Text.RegularExpressions.Regex RX133;
        static System.Text.RegularExpressions.Regex RX134;
        static System.Text.RegularExpressions.Regex RX135;
        static System.Text.RegularExpressions.Regex RX136;
        static System.Text.RegularExpressions.Regex RX137;
        static System.Text.RegularExpressions.Regex RX138;
        static System.Text.RegularExpressions.Regex RX139;
        static System.Text.RegularExpressions.Regex RX140;
        static System.Text.RegularExpressions.Regex RX141;
        static System.Text.RegularExpressions.Regex RX142;
        static System.Text.RegularExpressions.Regex RX143;
        static System.Text.RegularExpressions.Regex RX144;
        static System.Text.RegularExpressions.Regex RX145;
        static System.Text.RegularExpressions.Regex RX146;
        static System.Text.RegularExpressions.Regex RX147;
        static System.Text.RegularExpressions.Regex RX148;
        static System.Text.RegularExpressions.Regex RX149;
        static System.Text.RegularExpressions.Regex RX150;
        static System.Text.RegularExpressions.Regex RX151;
        static System.Text.RegularExpressions.Regex RX152;
        static System.Text.RegularExpressions.Regex RX153;
        static System.Text.RegularExpressions.Regex RX154;
        static System.Text.RegularExpressions.Regex RX155;
        static System.Text.RegularExpressions.Regex RX156;
        static System.Text.RegularExpressions.Regex RX157;
        static System.Text.RegularExpressions.Regex RX158;
        static System.Text.RegularExpressions.Regex RX159;
        static System.Text.RegularExpressions.Regex RX160;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("s$", "");
RX1 = JsRegExp.Compile("^([^.@*+]+)(.*)$", "");
RX2 = JsRegExp.Compile("([.@*+])(\\w+(?:\\.\\d+)?)", "g");
RX3 = JsRegExp.Compile("foam|egg-carton", "");
RX4 = JsRegExp.Compile("black", "");
RX5 = JsRegExp.Compile("wainscot", "");
RX6 = JsRegExp.Compile("egg-carton|pyramid|foam", "");
RX7 = JsRegExp.Compile("drape|velvet|silk-woven|curtain", "");
RX8 = JsRegExp.Compile("slat|panel+ing|paneling|shiplap|hinoki|cedar accent", "");
RX9 = JsRegExp.Compile("brick|cinderblock", "");
RX10 = JsRegExp.Compile("subway|tile|backsplash|zellige", "");
RX11 = JsRegExp.Compile("hex", "");
RX12 = JsRegExp.Compile("mildew|cracked", "");
RX13 = JsRegExp.Compile("cracked", "");
RX14 = JsRegExp.Compile("herringbone", "");
RX15 = JsRegExp.Compile("marble|onyx|quartzite|calacatta|stone|slate|basalt|tadelakt|limewash|plaster|venetian|travertine", "");
RX16 = JsRegExp.Compile("brass|gold", "");
RX17 = JsRegExp.Compile("slab|slate", "");
RX18 = JsRegExp.Compile("backlit|translucent", "");
RX19 = JsRegExp.Compile("wallpaper", "");
RX20 = JsRegExp.Compile("chinoiserie|botanical", "");
RX21 = JsRegExp.Compile("graffiti", "");
RX22 = JsRegExp.Compile("mirror-tile|geometric mirror|led matrix|visualizer|plasma|starlight|holographic|liquid-light", "");
RX23 = JsRegExp.Compile("mirror", "");
RX24 = JsRegExp.Compile("plasma|liquid|visualizer", "");
RX25 = JsRegExp.Compile("copper", "");
RX26 = JsRegExp.Compile("neon", "");
RX27 = JsRegExp.Compile("neon tube|neon accent", "");
RX28 = JsRegExp.Compile("peeling|stain|water-|scuffed|grease|tack|mildew", "");
RX29 = JsRegExp.Compile("peel", "");
RX30 = JsRegExp.Compile("tack", "");
RX31 = JsRegExp.Compile("grease", "");
RX32 = JsRegExp.Compile("foil", "");
RX33 = JsRegExp.Compile("hinoki|cedar accent|walnut paneling", "");
RX34 = JsRegExp.Compile("mirror-polished|pristine", "");
RX35 = JsRegExp.Compile("concrete", "");
RX36 = JsRegExp.Compile("dirt|mud", "");
RX37 = JsRegExp.Compile("lawn|turf|grass|clover|moss lawn|star-moss", "");
RX38 = JsRegExp.Compile("star|bioluminescent", "");
RX39 = JsRegExp.Compile("carpet|pile|cushion", "");
RX40 = JsRegExp.Compile("checker|checkerboard|vinyl tile|moss-inlaid", "");
RX41 = JsRegExp.Compile("moss", "");
RX42 = JsRegExp.Compile("peeling", "");
RX43 = JsRegExp.Compile("light-up|disco squares|rgb matrix|interactive|haptic|levitation|glass flooring|led guides|footstep glow", "");
RX44 = JsRegExp.Compile("guides|footstep", "");
RX45 = JsRegExp.Compile("guides", "");
RX46 = JsRegExp.Compile("herringbone|chevron|parquet", "");
RX47 = JsRegExp.Compile("plank|oak|teak|hardwood|subfloor|laminate|ash|wood|duckboard", "");
RX48 = JsRegExp.Compile("splintery|cold", "");
RX49 = JsRegExp.Compile("plush perimeter", "");
RX50 = JsRegExp.Compile("pebble", "");
RX51 = JsRegExp.Compile("hex|porcelain|terrazzo|quarry|tile|linoleum|vinyl", "");
RX52 = JsRegExp.Compile("terrazzo", "");
RX53 = JsRegExp.Compile("cracked|curled|scuffed", "");
RX54 = JsRegExp.Compile("marble|stone|basalt|onyx|quartz|slab|travertine|paver|flagstone", "");
RX55 = JsRegExp.Compile("gold", "");
RX56 = JsRegExp.Compile("gold vein|illumination", "");
RX57 = JsRegExp.Compile("drain", "");
RX58 = JsRegExp.Compile("carpet|pile|loop", "");
RX59 = JsRegExp.Compile("aisle", "");
RX60 = JsRegExp.Compile("tiles", "");
RX61 = JsRegExp.Compile("cardboard", "");
RX62 = JsRegExp.Compile("duct-tape|cables", "");
RX63 = JsRegExp.Compile("lawn|turf|grass|clover|ryegrass", "");
RX64 = JsRegExp.Compile("clover", "");
RX65 = JsRegExp.Compile("stepping|flagstone", "");
RX66 = JsRegExp.Compile("puddle|patchy|crabgrass", "");
RX67 = JsRegExp.Compile("star-moss|bioluminescent", "");
RX68 = JsRegExp.Compile("porcelain patio|heated porcelain", "");
RX69 = JsRegExp.Compile("pipes|rafters|basement", "");
RX70 = JsRegExp.Compile("black painted|night sky|space|dome|vault|immersion|aurora", "");
RX71 = JsRegExp.Compile("glass atrium|steam-dome", "");
RX72 = JsRegExp.Compile("beam|rafter|coffer|shiplap", "");
RX73 = JsRegExp.Compile("dark wood|cedar|beam", "");
RX74 = JsRegExp.Compile("coffer|beam", "");
RX75 = JsRegExp.Compile("coffer|mirror", "");
RX76 = JsRegExp.Compile("pipes", "");
RX77 = JsRegExp.Compile("cobweb", "");
RX78 = JsRegExp.Compile("popcorn|stucco|water-spotted|stained|peeling", "");
RX79 = JsRegExp.Compile("acoustic|drop-tile|pvc|foam", "");
RX80 = JsRegExp.Compile("star|night sky|fiber-optic|space|nebula|aurora|immersion|halo rig|laser", "");
RX81 = JsRegExp.Compile("aurora|nebula", "");
RX82 = JsRegExp.Compile("laser|halo", "");
RX83 = JsRegExp.Compile("fan", "");
RX84 = JsRegExp.Compile("exhaust|vent|hood|fan", "");
RX85 = JsRegExp.Compile("paddle", "");
RX86 = JsRegExp.Compile("range hood|chimney|canopy range|hood", "");
RX87 = JsRegExp.Compile("plaster", "");
RX88 = JsRegExp.Compile("brass", "");
RX89 = JsRegExp.Compile("pot lights|recessed|cove|tray|led vent|chromotherapy", "");
RX90 = JsRegExp.Compile("cove|tray", "");
RX91 = JsRegExp.Compile("chromo", "");
RX92 = JsRegExp.Compile("skylight|atrium|glass|sky-vault", "");
RX93 = JsRegExp.Compile("medallion|crown|molding|cove molding", "");
RX94 = JsRegExp.Compile("steam-dome|rain-cloud|mist", "");
RX95 = JsRegExp.Compile("truss", "");
RX96 = JsRegExp.Compile("christmas|kinetic triangle|led ceiling", "");
RX97 = JsRegExp.Compile("disco", "");
RX98 = JsRegExp.Compile("triangle", "");
RX99 = JsRegExp.Compile("chain-link", "");
RX100 = JsRegExp.Compile("limestone|stone", "");
RX101 = JsRegExp.Compile("living|rainforest|force-field", "");
RX102 = JsRegExp.Compile("horizontal|slat", "");
RX103 = JsRegExp.Compile("beaded|plastic curtain", "");
RX104 = JsRegExp.Compile("shower curtain", "");
RX105 = JsRegExp.Compile("stanchion|rope", "");
RX106 = JsRegExp.Compile("curtain|beaded", "");
RX107 = JsRegExp.Compile("squeaky|hollow|basement", "");
RX108 = JsRegExp.Compile("airlock|portal|biometric|hologram|neon tunnel", "");
RX109 = JsRegExp.Compile("padded|studio|speakeasy|steel", "");
RX110 = JsRegExp.Compile("double|mahogany|palace|brass vip", "");
RX111 = JsRegExp.Compile("mahogany", "");
RX112 = JsRegExp.Compile("leather|padded", "");
RX113 = JsRegExp.Compile("panoram|floor-to-ceiling|bay|wall|pass-through|skyline|glass wall", "");
RX114 = JsRegExp.Compile("french|balcony|arch", "");
RX115 = JsRegExp.Compile("herb|greenhouse|box window|hydroponic|window seat", "");
RX116 = JsRegExp.Compile("lace|sheer", "");
RX117 = JsRegExp.Compile("crack|hopper|rust screen|drafty", "");
RX118 = JsRegExp.Compile("steel|smart", "");
RX119 = JsRegExp.Compile("holo|skyline", "");
RX120 = JsRegExp.Compile("shutter", "");
RX121 = JsRegExp.Compile("accordion|paper", "");
RX122 = JsRegExp.Compile("blinds|plastic", "");
RX123 = JsRegExp.Compile("blackout", "");
RX124 = JsRegExp.Compile("linen|roman|cotton", "");
RX125 = JsRegExp.Compile("gingham|cafe", "");
RX126 = JsRegExp.Compile("silk|drape", "");
RX127 = JsRegExp.Compile("halo|herb", "");
RX128 = JsRegExp.Compile("bulb|fluorescent|strip|dome|pull-chain|party bulb", "");
RX129 = JsRegExp.Compile("track|spotlight|truss", "");
RX130 = JsRegExp.Compile("sputnik|globe|pendant|flush-mount|deco", "");
RX131 = JsRegExp.Compile("rattan|wicker|woven|bamboo|barn|enamel|paper|origami|drum", "");
RX132 = JsRegExp.Compile("chandelier|murano|capiz|tiered", "");
RX133 = JsRegExp.Compile("constellation|kinetic|floating|halo|aurora|herb-halo|feather|bioluminescent|hologram|plasma", "");
RX134 = JsRegExp.Compile("laser|beam spot|moving-head|strobe", "");
RX135 = JsRegExp.Compile("disco|mirror sphere|mirror ball|tin-foil ball", "");
RX136 = JsRegExp.Compile("edison|bistro|festoon", "");
RX137 = JsRegExp.Compile("paper lantern", "");
RX138 = JsRegExp.Compile("[\\s,]+", "");
RX139 = JsRegExp.Compile("matrix\\(|\\)", "g");
RX140 = JsRegExp.Compile("\\s+", "");
RX141 = JsRegExp.Compile("[^a-z0-9\\-\u00e9 ]+", "g");
RX142 = JsRegExp.Compile("marble|stone", "");
RX143 = JsRegExp.Compile("box", "");
RX144 = JsRegExp.Compile("red", "");
RX145 = JsRegExp.Compile("neon|sticker", "");
RX146 = JsRegExp.Compile("galvanized|watering|rusty", "");
RX147 = JsRegExp.Compile("cobalt|ceramic|barrel", "");
RX148 = JsRegExp.Compile("ceramic|barrel|cobalt", "");
RX149 = JsRegExp.Compile("watering", "");
RX150 = JsRegExp.Compile("knit", "");
RX151 = JsRegExp.Compile("gild|brass|gold", "");
RX152 = JsRegExp.Compile("bubble", "");
RX153 = JsRegExp.Compile("mascot|dancer|idol", "");
RX154 = JsRegExp.Compile("arena|sport", "");
RX155 = JsRegExp.Compile("\\bretro\\b|diner|70s|jukebox|vintage red|cola|neon pinball|'now showing'", "i");
RX156 = JsRegExp.Compile("levitat|floating|hover|zero-g|anti-grav|suspended magnetic|magnetic cloud", "i");
RX157 = JsRegExp.Compile("holo|hologra|bioluminescent|plasma|quantum|aurora|nebula", "i");
RX158 = JsRegExp.Compile("\"", "g");
RX159 = JsRegExp.Compile("&", "g");
RX160 = JsRegExp.Compile("^(table|coffee|bistro|counter|diningTable|luxCounter|nightstand|#spoolTable|cart|bar|desk|dresser)$", "");
_ic = NewIC(436);
_mc = NewMC(465);
_sh = new Shape[451];
_ln = new string[][] {
new string[] { "a", "b", "w", "m", "anyA" },
new string[] { "base", "v", "band", "zs", "flags" },
new string[] { "vb", "polys" },
new string[] { "vb", "polys" },
new string[] { "vb", "polys" },
new string[] { "vb", "polys" },
new string[] { "vb", "polys" },
new string[] { "vb", "polys" },
new string[] { "vb", "polys" },
new string[] { "vb", "polys" },
new string[] { "vb", "polys" },
new string[] { "vb", "polys" },
new string[] { "k", "c", "cl" },
new string[] { "k", "fr", "cu" },
new string[] { "k" },
new string[] { "k" },
new string[] { "vb", "polys" },
new string[] { "float", "holo", "surf", "err" },
new string[] { "svg", "src", "w", "h", "surf", "vb", "kind" },
new string[] { "k", "v", "nm", "st", "txt", "ex", "ci", "pal", "row" },
new string[] { "a", "b", "w", "m" },
new string[] { "w" },
new string[] { "d", "f", "s", "w", "o" },
new string[] { "p", "S", "P", "band", "k" },
new string[] { "w", "d", "zs", "cols", "build" },
new string[] { "seats", "act" },
new string[] { "L", "R2" },
new string[] { "L", "sb", "md" },
new string[] { "length" },
new string[] { "svg", "src", "w", "h", "vb", "bb", "squish", "roam", "mount", "foot" },
new string[] { "w", "h", "m" },
new string[] { "x", "y" },
new string[] { "x", "y", "w" },
new string[] { "id", "room", "roomName", "lv", "tier", "tierName", "rarity", "slot", "cat", "slotName", "name", "cost", "stat", "bonus" },
new string[] { "emit", "noOut" },
new string[] { "walnut", "teak", "oak", "pine", "cedar", "hinoki", "cypress", "mahogany", "rosewood", "redwood", "birch", "bamboo", "burl", "plywood", "particleboard", "ash", "wooden", "wood", "butcher", "timber", "driftwood", "2x4" },
new string[] { "brass", "gold", "golden", "24k", "gilded", "bronze", "copper", "chrome", "stainless", "steel", "iron", "cast-iron", "wrought-iron", "aluminum", "aluminium", "metal" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r", "soft", "mat", "scr" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "w", "d", "mount", "build" },
new string[] { "y", "r", "c" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "rg", "op" },
new string[] { "op" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r", "bev" },
new string[] { "r" },
new string[] { "r" },
new string[] { "w", "d", "glow", "build" },
new string[] { "y", "r" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "sy", "k", "n" },
new string[] { "r", "bev" },
new string[] { "r" },
new string[] { "n" },
new string[] { "r", "op", "mat" },
new string[] { "k", "n" },
new string[] { "r" },
new string[] { "n", "top" },
new string[] { "r" },
new string[] { "r" },
new string[] { "w", "d", "glow", "build" },
new string[] { "r", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "w", "d", "build" },
new string[] { "y", "r", "c" },
new string[] { "r", "bev" },
new string[] { "r", "op" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "sz", "k" },
new string[] { "w", "d", "glow", "build" },
new string[] { "r" },
new string[] { "r" },
new string[] { "sy", "k", "n" },
new string[] { "r" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "rings" },
new string[] { "n" },
new string[] { "n", "op" },
new string[] { "sy", "op" },
new string[] { "w", "d", "build" },
new string[] { "y", "r", "c" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "mat" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "op" },
new string[] { "n", "op" },
new string[] { "w", "d", "round", "glow", "build" },
new string[] { "rz", "n", "rg", "mat" },
new string[] { "n", "soft" },
new string[] { "k", "n", "sy" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r", "soft" },
new string[] { "sx", "sy", "op" },
new string[] { "k" },
new string[] { "w", "d", "round", "build" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "yaw" },
new string[] { "r" },
new string[] { "r" },
new string[] { "w", "d", "build" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "w", "d", "build" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "mat" },
new string[] { "r" },
new string[] { "r", "bev" },
new string[] { "r", "mat" },
new string[] { "k", "n" },
new string[] { "r" },
new string[] { "n" },
new string[] { "r" },
new string[] { "w", "d", "build" },
new string[] { "r", "soft" },
new string[] { "n", "mat" },
new string[] { "r", "soft" },
new string[] { "k" },
new string[] { "n" },
new string[] { "w", "d", "build" },
new string[] { "y", "r" },
new string[] { "r" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "op", "mat" },
new string[] { "op", "rg" },
new string[] { "r", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "k" },
new string[] { "r" },
new string[] { "n", "yaw" },
new string[] { "r" },
new string[] { "n" },
new string[] { "w", "d", "glow", "fx", "build" },
new string[] { "r" },
new string[] { "r", "op", "rb" },
new string[] { "r", "op" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "op", "rb" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "op", "noOut" },
new string[] { "r", "op", "rb" },
new string[] { "r" },
new string[] { "w", "d", "build" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "r", "op", "mat" },
new string[] { "r", "rings" },
new string[] { "op", "r" },
new string[] { "sy", "op", "k" },
new string[] { "sy", "op", "k" },
new string[] { "sy", "op", "k" },
new string[] { "w", "d", "build" },
new string[] { "rz", "n", "rg", "mat" },
new string[] { "rz", "n", "rg", "mat" },
new string[] { "rz", "n" },
new string[] { "rz", "n", "noOut" },
new string[] { "n" },
new string[] { "r", "mat" },
new string[] { "n" },
new string[] { "k" },
new string[] { "r", "op" },
new string[] { "r", "rb" },
new string[] { "r" },
new string[] { "r", "bev", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "rings" },
new string[] { "k" },
new string[] { "sx", "sy", "op" },
new string[] { "r" },
new string[] { "w", "d", "build" },
new string[] { "y", "r", "c" },
new string[] { "sy", "op", "k" },
new string[] { "n", "rg", "mat" },
new string[] { "n" },
new string[] { "n", "noOut" },
new string[] { "n" },
new string[] { "r", "soft", "mat" },
new string[] { "r" },
new string[] { "sz", "k" },
new string[] { "r" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "sx", "sz", "sy", "k", "n", "mat" },
new string[] { "sx", "sy", "sz", "op" },
new string[] { "rz", "n" },
new string[] { "w", "d", "glow", "build" },
new string[] { "r", "rb" },
new string[] { "sz", "k", "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "w", "d", "build" },
new string[] { "r", "bev" },
new string[] { "r" },
new string[] { "op" },
new string[] { "sz", "k", "op" },
new string[] { "w", "d", "build" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "w", "d", "build" },
new string[] { "rz", "n", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "bev" },
new string[] { "r", "op" },
new string[] { "r" },
new string[] { "r", "bev" },
new string[] { "r", "emit" },
new string[] { "r" },
new string[] { "r" },
new string[] { "sy" },
new string[] { "w", "d", "build" },
new string[] { "r", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "k" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "r", "op" },
new string[] { "n" },
new string[] { "n", "op" },
new string[] { "r" },
new string[] { "k" },
new string[] { "w", "d", "build" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n", "op" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "op", "mat" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "op" },
new string[] { "w", "d", "build" },
new string[] { "n" },
new string[] { "ax", "sh", "c", "a", "b", "r", "rings", "col", "mat", "soft" },
new string[] { "r", "soft" },
new string[] { "n" },
new string[] { "n" },
new string[] { "ax", "sh", "c", "a", "b", "th", "a0", "a1", "n", "rings", "col", "cv", "mat" },
new string[] { "sy", "k", "n", "op", "mat" },
new string[] { "n" },
new string[] { "ax", "sh", "c", "a", "b", "th", "a0", "a1", "n", "rings", "col", "cv" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "sy", "k", "n" },
new string[] { "r", "soft" },
new string[] { "r", "soft" },
new string[] { "w", "d", "build" },
new string[] { "y", "r" },
new string[] { "r", "yaw" },
new string[] { "n" },
new string[] { "n", "rg", "mat" },
new string[] { "n", "rg" },
new string[] { "n", "rg" },
new string[] { "r" },
new string[] { "n" },
new string[] { "r", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "mat" },
new string[] { "n", "op" },
new string[] { "w", "d", "round", "glow", "fx", "build" },
new string[] { "r", "mat" },
new string[] { "r" },
new string[] { "sy" },
new string[] { "sy" },
new string[] { "r", "op" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "ax", "sh", "c", "a", "b", "r", "rb", "rings", "col" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "r", "mat" },
new string[] { "r" },
new string[] { "sy", "sz", "k", "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "n" },
new string[] { "n" },
new string[] { "sx" },
new string[] { "r", "op" },
new string[] { "w", "d", "fx", "build" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "yaw" },
new string[] { "r" },
new string[] { "w", "d", "round", "build" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n", "noOut" },
new string[] { "n", "noOut" },
new string[] { "sy", "k" },
new string[] { "w", "d", "round", "build" },
new string[] { "n" },
new string[] { "n" },
new string[] { "sy", "k", "n" },
new string[] { "k" },
new string[] { "w", "d", "round", "build" },
new string[] { "n", "rz" },
new string[] { "r" },
new string[] { "sx", "sy", "op" },
new string[] { "w", "d", "build" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r", "soft", "mat" },
new string[] { "n" },
new string[] { "w", "d", "build" },
new string[] { "r", "rb" },
new string[] { "r", "rb", "mat" },
new string[] { "r", "op", "noOut" },
new string[] { "r", "rb", "op" },
new string[] { "r", "rb", "op" },
new string[] { "n" },
new string[] { "w", "d", "build" },
new string[] { "y", "r", "c" },
new string[] { "r" },
new string[] { "n" },
new string[] { "r", "emit" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "r", "op" },
new string[] { "w", "d", "glow", "build" },
new string[] { "n" },
new string[] { "n" },
new string[] { "op" },
new string[] { "r" },
new string[] { "op", "k" },
new string[] { "w", "d", "build" },
new string[] { "noOut" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "w", "d", "build" },
new string[] { "y", "r", "c" },
new string[] { "rg", "op" },
new string[] { "n" },
new string[] { "n" },
new string[] { "op" },
new string[] { "op" },
new string[] { "op" },
new string[] { "n" },
new string[] { "n", "yaw" },
new string[] { "op" },
new string[] { "op", "r" },
new string[] { "w", "d", "round", "glow", "build" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n", "rg", "yaw" },
new string[] { "r" },
new string[] { "w", "d", "build" },
new string[] { "n", "rg" },
new string[] { "r", "yaw" },
new string[] { "k", "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "w", "d", "round", "build" },
new string[] { "r" },
new string[] { "over" },
new string[] { "MOV", "LIV", "BTH", "KIT", "YRD", "BED", "CLB" },
new string[] { "d", "f", "s", "w", "o" },
new string[] { "arch" },
new string[] { "draw", "parseCSV", "MAP", "N", "H", "projOf", "svgDoc", "pstr", "colorsOf", "MEMO", "rr" }
};
Call(Named(boot_1204 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic1199 = _ic;
V X_8 = default;
V K_9 = default;
V solid_10 = default;
V box_11 = default;
V cush_12 = default;
V cyl_13 = default;
V ball_14 = default;
V slab_15 = default;
V slabX_16 = default;
V arcW_17 = default;
V disc_18 = default;
V pillowY_19 = default;
V pillowZ_20 = default;
V prism_21 = default;
V prismZ_22 = default;
V shade_23 = default;
V mix_24 = default;
V f1_25 = default;
V NE_26 = default;
V GOLD_27 = default;
V CH_28 = default;
V CR_29 = default;
V WH_30 = default;
V DK_31 = default;
V GL_32 = default;
double PI_33 = 0;
V em_34 = default;
V TB_35 = default;
V CA_36 = default;
V CW_37 = default;
V CM_38 = default;
V words_39 = default;
V colorsOf_40 = default;
V legs4_41 = default;
V metalOf_42 = default;
V holoBase_43 = default;
V N_44 = default;
V patch_45 = default;
V H_46 = default;
V M_47 = default;
V RETRO_48 = default;
V FLOAT_49 = default;
V HOLO_50 = default;
V parseSpec_51 = default;
V specFor_52 = default;
V pd_53 = default;
V rr_54 = default;
V circ_55 = default;
V ell_56 = default;
V has_57 = default;
V rnd_58 = default;
V wallPolys_59 = default;
V floorPolys_60 = default;
V ceilPolys_61 = default;
V fencePolys_62 = default;
V doorCurtain_63 = default;
V swPolys_64 = default;
V surface_65 = default;
V SD_66 = default;
V esc_67 = default;
V svgOf_68 = default;
V pstr_69 = default;
V svgDoc_70 = default;
V projOf_71 = default;
V HOSTB_72 = default;
V MEMO_73 = default;
V draw_74 = default;
V parseCSV_75 = default;
if (_self1.IsNullish) _self1 = GlobalV;
colorsOf_40 = Fn((V _self76, int _argc77, V name_83, V band_84, V _a81, V _a82, V[] _rest78) => {
MC[] _mc103 = _mc;
IC[] _ic102 = _ic;
V B_85 = default;
V W_86 = default;
V cs_87 = default;
V ms_88 = default;
V ws_89 = default;
V a_90 = default;
V b_91 = default;
V w_92 = default;
if (_self76.IsNullish) _self76 = GlobalV;
B_85 = GetI(GetC((InvokeC(GetC(X_8, "BANDS", ref _ic102[1]), "find", ref _mc103[0], Fn((V _arrowThis100, int _argc93, V b_99, V _a96, V _a97, V _a98, V[] _rest94) => {
IC[] _ic101 = _ic;
return (SEq(GetC(b_99, "k", ref _ic101[0]), band_84) ? V.True : V.False);
}, 1, "", true)) is var _t104 && Truthy(_t104) ? _t104 : GetI(GetC(X_8, "BANDS", ref _ic102[2]), 0)), "cols", ref _ic102[3]), 0);
W_86 = Call(words_39, V.Undef, name_83);
cs_87 = Arr();
ms_88 = Arr();
ws_89 = Arr();
InvokeC(W_86, "forEach", ref _mc103[5], Fn((V _arrowThis112, int _argc105, V w_111, V _a108, V _a109, V _a110, V[] _rest106) => {
MC[] _mc114 = _mc;
V s_113 = default;
s_113 = InvokeC(w_111, "replace", ref _mc114[1], NewRegExp(RX0, "s$", ""), ((V)("")));
if (Truthy((GetK(CA_36, w_111) is var _t115 && Truthy(_t115) ? _t115 : GetK(CA_36, s_113)))) {
PushC(cs_87, ref _mc114[2], (GetK(CA_36, w_111) is var _t116 && Truthy(_t116) ? _t116 : GetK(CA_36, s_113)));
} else {
if (Truthy((GetK(CM_38, w_111) is var _t117 && Truthy(_t117) ? _t117 : GetK(CM_38, s_113)))) {
PushC(ms_88, ref _mc114[3], (GetK(CM_38, w_111) is var _t118 && Truthy(_t118) ? _t118 : GetK(CM_38, s_113)));
} else {
if (Truthy((GetK(CW_37, w_111) is var _t119 && Truthy(_t119) ? _t119 : GetK(CW_37, s_113)))) {
PushC(ws_89, ref _mc114[4], (GetK(CW_37, w_111) is var _t120 && Truthy(_t120) ? _t120 : GetK(CW_37, s_113)));
}
}
}
return default;
}, 1, "", true));
a_90 = (((GetI(cs_87, 0) is var _t121 && Truthy(_t121) ? _t121 : GetI(ms_88, 0)) is var _t122 && Truthy(_t122) ? _t122 : GetI(ws_89, 0)) is var _t123 && Truthy(_t123) ? _t123 : GetC(B_85, "a", ref _ic102[4]));
b_91 = (((Truthy((GetI(cs_87, 0) is var _t124 && Truthy(_t124) ? _t124 : GetI(ws_89, 0))) ? GetI(ms_88, 0) : GetI(ms_88, 1)) is var _t125 && Truthy(_t125) ? _t125 : GetI(cs_87, 1)) is var _t126 && Truthy(_t126) ? _t126 : GetC(B_85, "b", ref _ic102[5]));
w_92 = (GetI(ws_89, 0) is var _t127 && Truthy(_t127) ? _t127 : GetC(B_85, "w", ref _ic102[6]));
return Lit(ref _sh[0], _ln[0], a_90, b_91, w_92, (GetI(ms_88, 0) is var _t128 && Truthy(_t128) ? _t128 : ((V)("#d5dde2"))), (!(!(Truthy(((GetI(cs_87, 0) is var _t129 && Truthy(_t129) ? _t129 : GetI(ms_88, 0)) is var _t130 && Truthy(_t130) ? _t130 : GetI(ws_89, 0))))) ? V.True : V.False));
return default;
}, 2, "colorsOf", false);
parseSpec_51 = Fn((V _self131, int _argc132, V s_138, V _a135, V _a136, V _a137, V[] _rest133) => {
MC[] _mc141 = _mc;
IC[] _ic144 = _ic;
V m_139 = default;
V o_140 = default;
if (_self131.IsNullish) _self131 = GlobalV;
m_139 = InvokeC(s_138, "match", ref _mc141[6], NewRegExp(RX1, "^([^.@*+]+)(.*)$", ""));
o_140 = Lit(ref _sh[1], _ln[1], GetI(m_139, 1), ((V)("")), ((V)("")), ((V)(1D)), Arr());
{
foreach (V _k142 in new JsIter(InvokeC(GetI(m_139, 2), "matchAll", ref _mc141[7], NewRegExp(RX2, "([.@*+])(\\w+(?:\\.\\d+)?)", "g")))) {
V t_143 = default;
t_143 = _k142;
if (SEqS(GetI(t_143, 1), ".")) {
SetC(o_140, "v", GetI(t_143, 2), ref _ic144[7]);
} else {
if (SEqS(GetI(t_143, 1), "@")) {
SetC(o_140, "band", GetI(t_143, 2), ref _ic144[8]);
} else {
if (SEqS(GetI(t_143, 1), "*")) {
SetC(o_140, "zs", ((V)(ToNum(GetI(t_143, 2)))), ref _ic144[9]);
} else {
PushC(GetC(o_140, "flags", ref _ic144[10]), ref _mc141[8], GetI(t_143, 2));
}
}
}
}
}
return o_140;
return default;
}, 1, "parseSpec", false);
wallPolys_59 = Fn((V _self145, int _argc146, V n_152, V C_153, V tier_154, V _a151, V[] _rest147) => {
MC[] _mc161 = _mc;
IC[] _ic162 = _ic;
V o_155 = default;
V L_156 = default;
V R_157 = default;
V b0_158 = default;
V dk_159 = default;
V lt_160 = default;
if (_self145.IsNullish) _self145 = GlobalV;
o_155 = Arr();
L_156 = InvokeC(n_152, "toLowerCase", ref _mc161[9]);
R_157 = Call(rnd_58, V.Undef, n_152);
b0_158 = (Truthy(GetC(C_153, "anyA", ref _ic162[12])) ? GetC(C_153, "a", ref _ic162[11]) : GetIdx(Arr(((V)("#d9c9ae")), ((V)("#e8dcc8")), ((V)("#ece6da")), ((V)("#e2d0b0")), ((V)("#3a3448"))), (ToNum(tier_154) - 1D)));
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX3, "foam|egg-carton", "")))) {
b0_158 = ((V)((Truthy(InvokeC(NewRegExp(RX4, "black", ""), "test", ref _mc161[10], L_156)) ? "#34343a" : "#8a8f94")));
}
PushC(o_155, ref _mc161[11], Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(80D)), ((V)(56D)), ((V)(4D))), b0_158));
dk_159 = Call(shade_23, V.Undef, b0_158, ((V)(0.82)));
lt_160 = Call(mix_24, V.Undef, b0_158, ((V)("#ffffff")), ((V)(0.3)));
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX5, "wainscot", "")))) {
InvokeC(o_155, "push", ref _mc161[12], Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(80D)), ((V)(26D)), ((V)(0D))), ((V)((GeN(tier_154, 3D) ? "#2f4870" : "#f4f1ea")))), Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)(0D)), ((V)(28D)), ((V)(80D)), ((V)(3D)), ((V)(0D))), ((V)("#fffaf1"))));
InvokeC(Arr(((V)(6D)), ((V)(26D)), ((V)(46D)), ((V)(66D))), "forEach", ref _mc161[14], Fn((V _arrowThis170, int _argc163, V x_169, V _a166, V _a167, V _a168, V[] _rest164) => {
MC[] _mc171 = _mc;
return PushC(o_155, ref _mc171[13], Call(pd_53, V.Undef, Call(rr_54, V.Undef, x_169, ((V)(34D)), ((V)(12D)), ((V)(18D)), ((V)(1D))), ((V)("none")), Call(shade_23, V.Undef, ((V)((GeN(tier_154, 3D) ? "#2f4870" : "#f4f1ea"))), ((V)(0.85))), ((V)(1D))));
}, 1, "", true));
}
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX6, "egg-carton|pyramid|foam", "")))) {
{
double y_172 = 0;
y_172 = 0D;
while (true) {
if (!((y_172 < 5D))) break;
{
double x_174 = 0;
x_174 = 0D;
while (true) {
if (!((x_174 < 7D))) break;
double cx_176 = 0;
double cy_177 = 0;
cx_176 = (6D + (x_174 * 11.5));
cy_177 = (6D + (y_172 * 11D));
InvokeC(o_155, "push", ref _mc161[15], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((cx_176 - 5D)).S(" ").N((cy_177 + 5D)).S("L").N(cx_176).S(" ").N((cy_177 - 5D)).S("L").N((cx_176 + 5D)).S(" ").N((cy_177 + 5D)).S("Z").End())), lt_160, ((V)(0D)), ((V)(0D)), ((V)(0.5))), Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").N(cx_176).S(" ").N((cy_177 - 5D)).S("L").N((cx_176 + 5D)).S(" ").N((cy_177 + 5D)).S("L").N(cx_176).S(" ").N((cy_177 + 2D)).S("Z").End())), dk_159, ((V)(0D)), ((V)(0D)), ((V)(0.7))));
x_174++;
}
}
y_172++;
}
}
} else {
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX7, "drape|velvet|silk-woven|curtain", "")))) {
{
double i_178 = 0;
i_178 = 0D;
while (true) {
if (!((i_178 < 8D))) break;
PushC(o_155, ref _mc161[16], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").N(((i_178 * 10D) + 2D)).S(" 0Q").N(((i_178 * 10D) + 6D)).S(" 28 ").N(((i_178 * 10D) + 2D)).S(" 56H").N(((i_178 * 10D) + 6D)).S("Q").N(((i_178 * 10D) + 9D)).S(" 28 ").N(((i_178 * 10D) + 6D)).S(" 0Z").End())), dk_159, ((V)(0D)), ((V)(0D)), ((V)(0.6))));
i_178++;
}
}
} else {
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX8, "slat|panel+ing|paneling|shiplap|hinoki|cedar accent", "")))) {
{
double i_180 = 0;
i_180 = 0D;
while (true) {
if (!((i_180 < 11D))) break;
PushC(o_155, ref _mc161[17], Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)(((i_180 * 7.4) + 1D))), ((V)(0D)), ((V)(5D)), ((V)(56D)), ((V)(1D))), (NumTruthy((i_180 % 2D)) ? lt_160 : dk_159), ((V)(0D)), ((V)(0D)), ((V)(0.5))));
i_180++;
}
}
} else {
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX9, "brick|cinderblock", "")))) {
{
double y_182 = 0;
y_182 = 0D;
while (true) {
if (!((y_182 < 8D))) break;
{
double x_184 = 0;
x_184 = 0D;
while (true) {
if (!((x_184 < 5D))) break;
PushC(o_155, ref _mc161[18], Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)(((x_184 * 17D) - ((y_182 % 2D) * 8D)))), ((V)((y_182 * 7D))), ((V)(16D)), ((V)(6D)), ((V)(1D))), (NumTruthy((y_182 % 3D)) ? b0_158 : dk_159), Call(shade_23, V.Undef, b0_158, ((V)(0.7))), ((V)(0.6))));
x_184++;
}
}
y_182++;
}
}
} else {
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX10, "subway|tile|backsplash|zellige", "")))) {
V hex_186 = default;
hex_186 = InvokeC(NewRegExp(RX11, "hex", ""), "test", ref _mc161[19], L_156);
{
double y_187 = 0;
y_187 = 0D;
while (true) {
if (!((y_187 < 9D))) break;
{
double x_189 = 0;
x_189 = 0D;
while (true) {
if (!((x_189 < 6D))) break;
PushC(o_155, ref _mc161[20], Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)(((x_189 * 14D) - ((y_187 % 2D) * 7D)))), ((V)((y_187 * 6.4))), ((V)(13D)), ((V)(5.6)), ((V)((Truthy(hex_186) ? 2.5 : 1D)))), (NumTruthy(((double)(ToInt32(((y_187 * 7D) + (x_189 * 3D))) & ToInt32(1D)))) ? b0_158 : lt_160), ((V)((Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX12, "mildew|cracked", ""))) ? "#8a8a70" : "#ffffff"))), ((V)(0.7))));
x_189++;
}
}
y_187++;
}
}
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX13, "cracked", "")))) {
PushC(o_155, ref _mc161[21], Call(pd_53, V.Undef, ((V)("M30 4L36 18L32 26L40 40")), ((V)("none")), ((V)("#6a6a5a")), ((V)(1D))));
}
} else {
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX14, "herringbone", "")))) {
{
double y_191 = 0;
y_191 = 0D;
while (true) {
if (!((y_191 < 6D))) break;
PushC(o_155, ref _mc161[22], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M0 ").N(((y_191 * 10D) + 5D)).S("l10 -8l10 8l10 -8l10 8l10 -8l10 8l10 -8l10 8").End())), ((V)("none")), dk_159, ((V)(1.6)), ((V)(0.7))));
y_191++;
}
}
} else {
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX15, "marble|onyx|quartzite|calacatta|stone|slate|basalt|tadelakt|limewash|plaster|venetian|travertine", "")))) {
InvokeC(o_155, "push", ref _mc161[23], Call(pd_53, V.Undef, ((V)("M0 18Q20 10 34 22T80 14")), ((V)("none")), dk_159, ((V)(1D)), ((V)(0.7))), Call(pd_53, V.Undef, ((V)("M8 56Q22 36 46 40T80 30")), ((V)("none")), dk_159, ((V)(0.8)), ((V)(0.6))), Call(pd_53, V.Undef, ((V)("M40 0Q48 14 62 18")), ((V)("none")), lt_160, ((V)(1.2)), ((V)(0.7))));
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX16, "brass|gold", "")))) {
PushC(o_155, ref _mc161[24], Call(pd_53, V.Undef, ((V)("M0 28H80")), ((V)("none")), GOLD_27, ((V)(1.6))));
}
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX17, "slab|slate", "")))) {
PushC(o_155, ref _mc161[25], Call(pd_53, V.Undef, ((V)("M0 28H80M40 0V28M20 28V56M60 28V56")), ((V)("none")), dk_159, ((V)(1D))));
}
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX18, "backlit|translucent", "")))) {
PushC(o_155, ref _mc161[26], Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(80D)), ((V)(56D)), ((V)(4D))), ((V)("#ffe9a0")), ((V)(0D)), ((V)(0D)), ((V)(0.25))));
}
} else {
if (Truthy((Call(has_57, V.Undef, L_156, NewRegExp(RX19, "wallpaper", "")) is var _t193 && !Truthy(_t193) ? _t193 : (!(Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX20, "chinoiserie|botanical", "")))) ? V.True : V.False)))) {
{
double i_194 = 0;
i_194 = 0D;
while (true) {
if (!((i_194 < 5D))) break;
PushC(o_155, ref _mc161[27], Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)((4D + (i_194 * 16D)))), ((V)(0D)), ((V)(7D)), ((V)(56D)), ((V)(0D))), lt_160, ((V)(0D)), ((V)(0D)), ((V)(0.45))));
i_194++;
}
}
} else {
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX20, "chinoiserie|botanical", "")))) {
InvokeC(Arr(Arr(((V)(14D)), ((V)(12D))), Arr(((V)(48D)), ((V)(8D))), Arr(((V)(30D)), ((V)(30D))), Arr(((V)(64D)), ((V)(32D))), Arr(((V)(10D)), ((V)(46D))), Arr(((V)(50D)), ((V)(50D)))), "forEach", ref _mc161[29], Fn((V _arrowThis208, int _argc196, V _a198, V i_202, V _a200, V _a201, V[] _rest197) => {
MC[] _mc209 = _mc;
V x_205 = default;
V y_207 = default;
{ V _t203 = ListOf(_a198);
{ V _t204 = GetIdx(_t203, 0D);
x_205 = _t204; }
{ V _t206 = GetIdx(_t203, 1D);
y_207 = _t206; }
}
InvokeC(o_155, "push", ref _mc209[28], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_205).S(" ").V(y_207).S("q6 -8 12 -2q-6 8 -12 2Z").End())), ((V)((NumTruthy((ToNum(i_202) % 2D)) ? "#6aa65a" : "#9fb58c"))), ((V)(0D)), ((V)(0D)), ((V)(0.8))), Call(pd_53, V.Undef, Call(circ_55, V.Undef, Add(x_205, ((V)(3D))), Add(y_207, ((V)(4D))), ((V)(2D))), ((V)("#e3946a")), ((V)(0D)), ((V)(0D)), ((V)(0.8))));
return default;
}, 2, "", true));
} else {
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX21, "graffiti", "")))) {
InvokeC(o_155, "push", ref _mc161[30], Call(pd_53, V.Undef, ((V)("M8 30q8 -16 16 0t16 0")), ((V)("none")), ((V)("#e2554a")), ((V)(3D))), Call(pd_53, V.Undef, ((V)("M44 18q6 10 14 -2t12 6")), ((V)("none")), ((V)("#4fe0d0")), ((V)(3D))), Call(pd_53, V.Undef, ((V)("M14 46l10 -6l8 8l12 -10")), ((V)("none")), ((V)("#ffd66b")), ((V)(2.4))));
{
double i_210 = 0;
i_210 = 0D;
while (true) {
if (!((i_210 < 8D))) break;
PushC(o_155, ref _mc161[31], Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)((ToNum(Call(R_157, V.Undef)) * 70D))), ((V)((ToNum(Call(R_157, V.Undef)) * 50D))), ((V)(8D)), ((V)(6D)), ((V)(0D))), ((V)("#d5dde2")), ((V)(0D)), ((V)(0D)), ((V)(0.5))));
i_210++;
}
}
{
double y_212 = 0;
y_212 = 0D;
while (true) {
if (!((y_212 < 8D))) break;
PushC(o_155, ref _mc161[32], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M0 ").N((y_212 * 7D)).S("H80").End())), ((V)("none")), dk_159, ((V)(0.5)), ((V)(0.4))));
y_212++;
}
}
} else {
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX22, "mirror-tile|geometric mirror|led matrix|visualizer|plasma|starlight|holographic|liquid-light", "")))) {
SetIdx(o_155, 0D, Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(80D)), ((V)(56D)), ((V)(4D))), ((V)((Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX23, "mirror", ""))) ? "#5a6a7a" : "#1e1a30")))));
{
double i_214 = 0;
i_214 = 0D;
while (true) {
if (!((i_214 < 26D))) break;
PushC(o_155, ref _mc161[33], Call(pd_53, V.Undef, Call(circ_55, V.Undef, ((V)((ToNum(Call(R_157, V.Undef)) * 80D))), ((V)((ToNum(Call(R_157, V.Undef)) * 56D))), ((V)((0.8 + (ToNum(Call(R_157, V.Undef)) * 1.4))))), GetIdx(NE_26, (i_214 % 6D)), ((V)(0D)), ((V)(0D)), ((V)(0.9))));
i_214++;
}
}
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX24, "plasma|liquid|visualizer", "")))) {
InvokeC(o_155, "push", ref _mc161[34], Call(pd_53, V.Undef, ((V)("M0 40Q20 10 40 30T80 20")), ((V)("none")), ((V)("#8f7bff")), ((V)(4D)), ((V)(0.6))), Call(pd_53, V.Undef, ((V)("M0 20Q24 44 50 24T80 40")), ((V)("none")), ((V)("#4fe0d0")), ((V)(3D)), ((V)(0.6))));
}
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX23, "mirror", "")))) {
{
double x_216 = 0;
x_216 = 0D;
while (true) {
if (!((x_216 < 6D))) break;
PushC(o_155, ref _mc161[35], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((x_216 * 14D)).S(" 0L").N(((x_216 * 14D) + 7D)).S(" 28L").N((x_216 * 14D)).S(" 56").End())), ((V)("none")), ((V)("#c9d8e4")), ((V)(0.8)), ((V)(0.8))));
x_216++;
}
}
}
} else {
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX25, "copper", "")))) {
{
double i_218 = 0;
i_218 = 0D;
while (true) {
if (!((i_218 < 30D))) break;
PushC(o_155, ref _mc161[36], Call(pd_53, V.Undef, Call(circ_55, V.Undef, ((V)((ToNum(Call(R_157, V.Undef)) * 80D))), ((V)((ToNum(Call(R_157, V.Undef)) * 56D))), ((V)(2.6))), ((V)("#c87a46")), ((V)("#a8643a")), ((V)(0.5)), ((V)(0.6))));
i_218++;
}
}
} else {
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX26, "neon", "")))) {

}
}
}
}
}
}
}
}
}
}
}
}
}
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX27, "neon tube|neon accent", "")))) {
InvokeC(o_155, "push", ref _mc161[37], Call(pd_53, V.Undef, ((V)("M0 14H80")), ((V)("none")), ((V)("#ff6ad5")), ((V)(2.4))), Call(pd_53, V.Undef, ((V)("M0 14H80")), ((V)("none")), ((V)("#ffffff")), ((V)(0.8))), Call(pd_53, V.Undef, ((V)("M0 44H80")), ((V)("none")), ((V)("#4fe0d0")), ((V)(2.4))));
}
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX28, "peeling|stain|water-|scuffed|grease|tack|mildew", "")))) {
InvokeC(o_155, "push", ref _mc161[38], Call(pd_53, V.Undef, Call(ell_56, V.Undef, ((V)(22D)), ((V)(18D)), ((V)(11D)), ((V)(7D))), ((V)("#8a6a48")), ((V)(0D)), ((V)(0D)), ((V)(0.18))), Call(pd_53, V.Undef, Call(ell_56, V.Undef, ((V)(56D)), ((V)(34D)), ((V)(8D)), ((V)(12D))), ((V)("#8a6a48")), ((V)(0D)), ((V)(0D)), ((V)(0.12))));
if (Truthy(InvokeC(NewRegExp(RX29, "peel", ""), "test", ref _mc161[39], L_156))) {
PushC(o_155, ref _mc161[40], Call(pd_53, V.Undef, ((V)("M62 4Q70 8 66 20L74 22L72 2Z")), ((V)("#f1e8d6")), dk_159, ((V)(1D))));
}
if (Truthy(InvokeC(NewRegExp(RX30, "tack", ""), "test", ref _mc161[41], L_156))) {
InvokeC(Arr(Arr(((V)(16D)), ((V)(10D))), Arr(((V)(38D)), ((V)(12D))), Arr(((V)(60D)), ((V)(8D))), Arr(((V)(24D)), ((V)(30D)))), "forEach", ref _mc161[43], Fn((V _arrowThis231, int _argc220, V _a222, V _a223, V _a224, V _a225, V[] _rest221) => {
MC[] _mc232 = _mc;
V x_228 = default;
V y_230 = default;
{ V _t226 = ListOf(_a222);
{ V _t227 = GetIdx(_t226, 0D);
x_228 = _t227; }
{ V _t229 = GetIdx(_t226, 1D);
y_230 = _t229; }
}
return PushC(o_155, ref _mc232[42], Call(pd_53, V.Undef, Call(circ_55, V.Undef, x_228, y_230, ((V)(1.6))), ((V)("#6b5a40")), ((V)(0D)), ((V)(0D)), ((V)(0.5))));
}, 1, "", true));
}
if (Truthy(InvokeC(NewRegExp(RX31, "grease", ""), "test", ref _mc161[44], L_156))) {
InvokeC(Arr(Arr(((V)(30D)), ((V)(40D))), Arr(((V)(36D)), ((V)(44D))), Arr(((V)(44D)), ((V)(38D)))), "forEach", ref _mc161[46], Fn((V _arrowThis244, int _argc233, V _a235, V _a236, V _a237, V _a238, V[] _rest234) => {
MC[] _mc245 = _mc;
V x_241 = default;
V y_243 = default;
{ V _t239 = ListOf(_a235);
{ V _t240 = GetIdx(_t239, 0D);
x_241 = _t240; }
{ V _t242 = GetIdx(_t239, 1D);
y_243 = _t242; }
}
return PushC(o_155, ref _mc245[45], Call(pd_53, V.Undef, Call(circ_55, V.Undef, x_241, y_243, ((V)(3D))), ((V)("#a08040")), ((V)(0D)), ((V)(0D)), ((V)(0.25))));
}, 1, "", true));
}
}
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX32, "foil", "")))) {
PushC(o_155, ref _mc161[47], Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)(46D)), ((V)(6D)), ((V)(26D)), ((V)(20D)), ((V)(1D))), ((V)("#d5dde2")), ((V)("#9aa1a6")), ((V)(0.6))));
}
if (Truthy(Call(has_57, V.Undef, L_156, NewRegExp(RX33, "hinoki|cedar accent|walnut paneling", "")))) {
InvokeSpread(o_155, "push", new ArrBuilder().Add(Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)(52D)), ((V)(0D)), ((V)(28D)), ((V)(56D)), ((V)(0D))), GetC(C_153, "w", ref _ic162[13]), ((V)(0D)), ((V)(0D)), ((V)(0.9)))).Spread(InvokeC(Arr(((V)(56D)), ((V)(62D)), ((V)(68D)), ((V)(74D))), "map", ref _mc161[48], Fn((V _arrowThis253, int _argc246, V x_252, V _a249, V _a250, V _a251, V[] _rest247) => {
IC[] _ic254 = _ic;
return Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_252).S(" 0V56").End())), ((V)("none")), Call(shade_23, V.Undef, GetC(C_153, "w", ref _ic254[14]), ((V)(0.8))), ((V)(0.8)));
}, 1, "", true))).V);
}
PushC(o_155, ref _mc161[49], Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(80D)), ((V)(56D)), ((V)(4D))), ((V)("none")), Call(shade_23, V.Undef, b0_158, ((V)(0.6))), ((V)(1.2))));
return Lit(ref _sh[2], _ln[2], ((V)("0 0 80 56")), o_155);
return default;
}, 3, "wallPolys", false);
floorPolys_60 = Fn((V _self255, int _argc256, V n_262, V C_263, V tier_264, V ground_265, V[] _rest257) => {
MC[] _mc276 = _mc;
IC[] _ic330 = _ic;
V o_266 = default;
V L_267 = default;
V R_268 = default;
V T_269 = default;
V px_270 = default;
V P_271 = default;
V f_272 = default;
V dk_273 = default;
V lt_274 = default;
V line_275 = default;
if (_self255.IsNullish) _self255 = GlobalV;
o_266 = Arr();
L_267 = InvokeC(n_262, "toLowerCase", ref _mc276[50]);
R_268 = Call(rnd_58, V.Undef, n_262);
T_269 = ((V)("M14 0H66L80 56H0Z"));
px_270 = FnTup((V _arrowThis285, int _argc277, V u_283, V v_284, V _a281, V _a282, V[] _rest278) => {
return new Tup(((V)(((14D - (14D * ToNum(v_284))) + ((52D + (28D * ToNum(v_284))) * ToNum(u_283))))), ((V)((ToNum(v_284) * 56D))));
}, 2, "", true);
P_271 = Fn((V _arrowThis294, int _argc286, V u_292, V v_293, V _a290, V _a291, V[] _rest287) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_25, V.Undef, CallT(px_270, V.Undef, u_292, v_293).Get(0))).S(" ").V(Call(f1_25, V.Undef, CallT(px_270, V.Undef, u_292, v_293).Get(1))).End()));
}, 2, "", true);
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX34, "mirror-polished|pristine", "")))) {
V q_295 = default;
V ln_296 = default;
q_295 = Arr(Call(pd_53, V.Undef, T_269, ((V)("#f7f4ef"))));
ln_296 = Fn((V _arrowThis310, int _argc297, V u0_303, V v0_304, V u1_305, V v1_306, V[] _rest298) => {
MC[] _mc311 = _mc;
V c_307 = default;
V w_308 = default;
V op_309 = default;
c_307 = (_argc297 > 4 ? _rest298[0] : V.Undef);
w_308 = (_argc297 > 5 ? _rest298[1] : V.Undef);
op_309 = (_argc297 > 6 ? _rest298[2] : V.Undef);
return PushC(q_295, ref _mc311[51], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(P_271, V.Undef, u0_303, v0_304)).S("L").V(Call(P_271, V.Undef, u1_305, v1_306)).End())), ((V)("none")), c_307, w_308, op_309));
}, 7, "", true);
{
double u_312 = 0;
u_312 = 1D;
while (true) {
if (!((u_312 < 4D))) break;
Call(ln_296, V.Undef, ((V)((u_312 / 4D))), ((V)(0D)), ((V)((u_312 / 4D))), ((V)(1D)), ((V)("#e6dfd2")), ((V)(0.8)), ((V)(1D)));
u_312++;
}
}
{
double v_314 = 0;
v_314 = 1D;
while (true) {
if (!((v_314 < 3D))) break;
Call(ln_296, V.Undef, ((V)(0D)), ((V)((v_314 / 3D))), ((V)(1D)), ((V)((v_314 / 3D))), ((V)("#e6dfd2")), ((V)(0.8)), ((V)(1D)));
v_314++;
}
}
Call(ln_296, V.Undef, ((V)(0.5)), ((V)(0D)), ((V)(0.5)), ((V)(1D)), GOLD_27, ((V)(1.4)), ((V)(1D)));
Call(ln_296, V.Undef, ((V)(0D)), ((V)(0.5)), ((V)(1D)), ((V)(0.5)), GOLD_27, ((V)(1.4)), ((V)(1D)));
PushC(q_295, ref _mc276[52], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(P_271, V.Undef, ((V)(0.42)), ((V)(0.42)))).S("L").V(Call(P_271, V.Undef, ((V)(0.58)), ((V)(0.42)))).S("L").V(Call(P_271, V.Undef, ((V)(0.58)), ((V)(0.58)))).S("L").V(Call(P_271, V.Undef, ((V)(0.42)), ((V)(0.58)))).S("Z").End())), ((V)("none")), GOLD_27, ((V)(1.2))));
InvokeC(Arr(Arr(((V)(0.18)), ((V)(0.2))), Arr(((V)(0.7)), ((V)(0.3))), Arr(((V)(0.32)), ((V)(0.75))), Arr(((V)(0.82)), ((V)(0.8)))), "forEach", ref _mc276[54], Fn((V _arrowThis327, int _argc316, V _a318, V _a319, V _a320, V _a321, V[] _rest317) => {
MC[] _mc329 = _mc;
Tup a_328 = default;
V u_324 = default;
V v_326 = default;
{ V _t322 = ListOf(_a318);
{ V _t323 = GetIdx(_t322, 0D);
u_324 = _t323; }
{ V _t325 = GetIdx(_t322, 1D);
v_326 = _t325; }
}
a_328 = CallT(px_270, V.Undef, u_324, v_326);
PushC(q_295, ref _mc329[53], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_25, V.Undef, ((V)((ToNum(a_328.Get(0)) - 3D))))).S(" ").V(Call(f1_25, V.Undef, Add(a_328.Get(1), ((V)(6D))))).S("l6 -12l2 0l-6 12Z").End())), ((V)("#ffffff")), ((V)(0D)), ((V)(0D)), ((V)(0.7))));
return default;
}, 1, "", true));
PushC(q_295, ref _mc276[55], Call(pd_53, V.Undef, T_269, ((V)("none")), ((V)("#c9bfae")), ((V)(1.2))));
return Lit(ref _sh[3], _ln[3], ((V)("0 0 80 56")), q_295);
}
f_272 = (Truthy(GetC(C_263, "anyA", ref _ic330[16])) ? GetC(C_263, "a", ref _ic330[15]) : (Truthy(ground_265) ? ((V)("#93cf70")) : GetIdx(Arr(((V)("#a9a8a2")), ((V)("#d4a56a")), ((V)("#e0c49a")), ((V)("#d8cbb4")), ((V)("#2a2630"))), (ToNum(tier_264) - 1D))));
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX35, "concrete", "")))) {
f_272 = ((V)("#a9a8a2"));
}
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX36, "dirt|mud", "")))) {
f_272 = ((V)("#a88a5c"));
}
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX37, "lawn|turf|grass|clover|moss lawn|star-moss", "")))) {
f_272 = ((V)((Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX38, "star|bioluminescent", ""))) ? "#2a3a40" : "#8fcf6a")));
}
if (Truthy((Call(has_57, V.Undef, L_267, NewRegExp(RX39, "carpet|pile|cushion", "")) is var _t331 && !Truthy(_t331) ? _t331 : (!(Truthy(GetC(C_263, "anyA", ref _ic330[17]))) ? V.True : V.False)))) {
f_272 = ((V)("#b9ab9a"));
}
PushC(o_266, ref _mc276[56], Call(pd_53, V.Undef, T_269, f_272));
dk_273 = Call(shade_23, V.Undef, f_272, ((V)(0.8)));
lt_274 = Call(mix_24, V.Undef, f_272, ((V)("#ffffff")), ((V)(0.3)));
line_275 = Fn((V _arrowThis345, int _argc332, V u0_338, V v0_339, V u1_340, V v1_341, V[] _rest333) => {
MC[] _mc346 = _mc;
V c_342 = default;
V w_343 = default;
V op_344 = default;
c_342 = (_argc332 > 4 ? _rest333[0] : V.Undef);
w_343 = (_argc332 > 5 ? _rest333[1] : V.Undef);
op_344 = (_argc332 > 6 ? _rest333[2] : V.Undef);
return PushC(o_266, ref _mc346[57], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(P_271, V.Undef, u0_338, v0_339)).S("L").V(Call(P_271, V.Undef, u1_340, v1_341)).End())), ((V)("none")), c_342, w_343, op_344));
}, 7, "", true);
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX40, "checker|checkerboard|vinyl tile|moss-inlaid", "")))) {
{
double v_347 = 0;
v_347 = 0D;
while (true) {
if (!((v_347 < 5D))) break;
{
double u_349 = 0;
u_349 = 0D;
while (true) {
if (!((u_349 < 6D))) break;
if (NumTruthy(((u_349 + v_347) % 2D))) {
PushC(o_266, ref _mc276[58], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(P_271, V.Undef, ((V)((u_349 / 6D))), ((V)((v_347 / 5D))))).S("L").V(Call(P_271, V.Undef, ((V)(((u_349 + 1D) / 6D))), ((V)((v_347 / 5D))))).S("L").V(Call(P_271, V.Undef, ((V)(((u_349 + 1D) / 6D))), ((V)(((v_347 + 1D) / 5D))))).S("L").V(Call(P_271, V.Undef, ((V)((u_349 / 6D))), ((V)(((v_347 + 1D) / 5D))))).S("Z").End())), (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX41, "moss", ""))) ? ((V)("#6f8f4a")) : (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX4, "black", ""))) ? ((V)("#2c2d31")) : dk_273)), ((V)(0D)), ((V)(0D)), ((V)(0.9))));
}
u_349++;
}
}
v_347++;
}
}
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX42, "peeling", "")))) {
PushC(o_266, ref _mc276[59], Call(pd_53, V.Undef, Call(ell_56, V.Undef, ((V)(54D)), ((V)(40D)), ((V)(7D)), ((V)(3D))), ((V)("#c9c2b2")), ((V)(0D)), ((V)(0D)), ((V)(0.9))));
}
} else {
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX43, "light-up|disco squares|rgb matrix|interactive|haptic|levitation|glass flooring|led guides|footstep glow", "")))) {
{
double v_351 = 0;
v_351 = 0D;
while (true) {
if (!((v_351 < 4D))) break;
{
double u_353 = 0;
u_353 = 0D;
while (true) {
if (!((u_353 < 5D))) break;
PushC(o_266, ref _mc276[60], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(P_271, V.Undef, ((V)(((u_353 / 5D) + 0.01))), ((V)(((v_351 / 4D) + 0.02))))).S("L").V(Call(P_271, V.Undef, ((V)((((u_353 + 1D) / 5D) - 0.01))), ((V)(((v_351 / 4D) + 0.02))))).S("L").V(Call(P_271, V.Undef, ((V)((((u_353 + 1D) / 5D) - 0.01))), ((V)((((v_351 + 1D) / 4D) - 0.02))))).S("L").V(Call(P_271, V.Undef, ((V)(((u_353 / 5D) + 0.01))), ((V)((((v_351 + 1D) / 4D) - 0.02))))).S("Z").End())), GetIdx(NE_26, (((u_353 * 3D) + (v_351 * 2D)) % 6D)), ((V)(0D)), ((V)(0D)), ((V)((Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX44, "guides|footstep", ""))) ? 0.12 : 0.75)))));
u_353++;
}
}
v_351++;
}
}
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX45, "guides", "")))) {
InvokeC(Arr(((V)(0.2)), ((V)(0.8))), "forEach", ref _mc276[61], Fn((V _arrowThis362, int _argc355, V u_361, V _a358, V _a359, V _a360, V[] _rest356) => {
return Call(line_275, V.Undef, u_361, ((V)(0D)), u_361, ((V)(1D)), ((V)("#ffe9a0")), ((V)(1.6)), ((V)(0.9)));
}, 1, "", true));
}
} else {
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX46, "herringbone|chevron|parquet", "")))) {
{
double v_363 = 0;
v_363 = 0D;
while (true) {
if (!((v_363 < 6D))) break;
JsStrBuf d_365 = null;
d_365 = JsStrBuf.Local("");
{
double u_366 = 0;
u_366 = 0D;
while (true) {
if (!((u_366 <= 8D))) break;
d_365.S((NumTruthy(u_366) ? "L" : "M")).V(Call(P_271, V.Undef, ((V)((u_366 / 8D))), ((V)(((v_363 + ((u_366 % 2D) * 0.7)) / 6D)))));
u_366++;
}
}
PushC(o_266, ref _mc276[62], Call(pd_53, V.Undef, ((V)(d_365.Str)), ((V)("none")), dk_273, ((V)(1.4)), ((V)(0.8))));
v_363++;
}
}
} else {
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX47, "plank|oak|teak|hardwood|subfloor|laminate|ash|wood|duckboard", "")))) {
{
double u_368 = 0;
u_368 = 1D;
while (true) {
if (!((u_368 < 7D))) break;
Call(line_275, V.Undef, ((V)((u_368 / 7D))), ((V)(0D)), ((V)((u_368 / 7D))), ((V)(1D)), dk_273, ((V)(1.1)), ((V)(0.8)));
u_368++;
}
}
{
double i_370 = 0;
i_370 = 0D;
while (true) {
if (!((i_370 < 6D))) break;
double u_372 = 0;
V v_373 = default;
u_372 = ((i_370 + 0.5) / 7D);
v_373 = Call(R_268, V.Undef);
Call(line_275, V.Undef, ((V)((u_372 - 0.07))), v_373, ((V)((u_372 + 0.07))), v_373, dk_273, ((V)(0.8)), ((V)(0.6)));
i_370++;
}
}
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX48, "splintery|cold", "")))) {
PushC(o_266, ref _mc276[63], Call(pd_53, V.Undef, Call(ell_56, V.Undef, ((V)(50D)), ((V)(30D)), ((V)(6D)), ((V)(2D))), ((V)("#8a6a48")), ((V)(0D)), ((V)(0D)), ((V)(0.3))));
}
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX49, "plush perimeter", "")))) {
PushC(o_266, ref _mc276[64], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(P_271, V.Undef, ((V)(0D)), ((V)(0.75)))).S("L").V(Call(P_271, V.Undef, ((V)(1D)), ((V)(0.75)))).S("L").V(Call(P_271, V.Undef, ((V)(1D)), ((V)(1D)))).S("L").V(Call(P_271, V.Undef, ((V)(0D)), ((V)(1D)))).S("Z").End())), ((V)("#e8dcc8")), ((V)(0D)), ((V)(0D)), ((V)(0.9))));
}
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX50, "pebble", "")))) {

}
} else {
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX51, "hex|porcelain|terrazzo|quarry|tile|linoleum|vinyl", "")))) {
{
double u_374 = 0;
u_374 = 1D;
while (true) {
if (!((u_374 < 6D))) break;
Call(line_275, V.Undef, ((V)((u_374 / 6D))), ((V)(0D)), ((V)((u_374 / 6D))), ((V)(1D)), dk_273, ((V)(0.9)), ((V)(0.7)));
u_374++;
}
}
{
double v_376 = 0;
v_376 = 1D;
while (true) {
if (!((v_376 < 5D))) break;
Call(line_275, V.Undef, ((V)(0D)), ((V)((v_376 / 5D))), ((V)(1D)), ((V)((v_376 / 5D))), dk_273, ((V)(0.9)), ((V)(0.7)));
v_376++;
}
}
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX52, "terrazzo", "")))) {
{
double i_378 = 0;
i_378 = 0D;
while (true) {
if (!((i_378 < 24D))) break;
Tup q_380 = default;
q_380 = CallT(px_270, V.Undef, Call(R_268, V.Undef), Call(R_268, V.Undef));
PushC(o_266, ref _mc276[65], Call(pd_53, V.Undef, Call(circ_55, V.Undef, q_380.Get(0), q_380.Get(1), ((V)(1.2))), GetIdx(NE_26, (i_378 % 6D)), ((V)(0D)), ((V)(0D)), ((V)(0.5))));
i_378++;
}
}
}
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX53, "cracked|curled|scuffed", "")))) {
InvokeC(o_266, "push", ref _mc276[66], Call(pd_53, V.Undef, ((V)("M20 20L30 30L26 40")), ((V)("none")), ((V)("#6a6a5a")), ((V)(1D))), Call(pd_53, V.Undef, ((V)("M66 4L72 10L64 12Z")), ((V)("#c9c2b2"))));
}
} else {
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX50, "pebble", "")))) {
{
double i_381 = 0;
i_381 = 0D;
while (true) {
if (!((i_381 < 30D))) break;
Tup q_383 = default;
q_383 = CallT(px_270, V.Undef, Call(R_268, V.Undef), Call(R_268, V.Undef));
PushC(o_266, ref _mc276[67], Call(pd_53, V.Undef, Call(ell_56, V.Undef, q_383.Get(0), q_383.Get(1), ((V)(3D)), ((V)(1.8))), ((V)((NumTruthy((i_381 % 2D)) ? "#c9c2b6" : "#9a948a"))), ((V)(0D)), ((V)(0D)), ((V)(0.9))));
i_381++;
}
}
} else {
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX54, "marble|stone|basalt|onyx|quartz|slab|travertine|paver|flagstone", "")))) {
Call(line_275, V.Undef, ((V)(0.5)), ((V)(0D)), ((V)(0.5)), ((V)(1D)), dk_273, ((V)(1.2)), ((V)(0.7)));
Call(line_275, V.Undef, ((V)(0D)), ((V)(0.45)), ((V)(1D)), ((V)(0.45)), dk_273, ((V)(1.2)), ((V)(0.7)));
PushC(o_266, ref _mc276[68], Call(pd_53, V.Undef, ((V)("M10 40Q24 32 38 42")), ((V)("none")), (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX55, "gold", ""))) ? GOLD_27 : lt_274), ((V)(1.4)), ((V)(0.8))));
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX56, "gold vein|illumination", "")))) {
PushC(o_266, ref _mc276[69], Call(pd_53, V.Undef, ((V)("M44 10Q56 20 70 16")), ((V)("none")), GOLD_27, ((V)(1.4))));
}
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX57, "drain", "")))) {
Call(line_275, V.Undef, ((V)(0.1)), ((V)(0.8)), ((V)(0.9)), ((V)(0.8)), GOLD_27, ((V)(2D)), ((V)(1D)));
}
} else {
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX58, "carpet|pile|loop", "")))) {
{
double i_384 = 0;
i_384 = 0D;
while (true) {
if (!((i_384 < 70D))) break;
Tup q_386 = default;
q_386 = CallT(px_270, V.Undef, Call(R_268, V.Undef), Call(R_268, V.Undef));
PushC(o_266, ref _mc276[70], Call(pd_53, V.Undef, Call(circ_55, V.Undef, q_386.Get(0), q_386.Get(1), ((V)(0.8))), (NumTruthy((i_384 % 2D)) ? dk_273 : lt_274), ((V)(0D)), ((V)(0D)), ((V)(0.6))));
i_384++;
}
}
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX59, "aisle", "")))) {
InvokeC(Arr(((V)(0.25)), ((V)(0.75))), "forEach", ref _mc276[71], Fn((V _arrowThis394, int _argc387, V u_393, V _a390, V _a391, V _a392, V[] _rest388) => {
return Call(line_275, V.Undef, u_393, ((V)(0D)), u_393, ((V)(1D)), ((V)("#e2b14a")), ((V)(1.6)), ((V)(0.9)));
}, 1, "", true));
}
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX60, "tiles", "")))) {
Call(line_275, V.Undef, ((V)(0.5)), ((V)(0D)), ((V)(0.5)), ((V)(1D)), dk_273, ((V)(0.8)), ((V)(0.6)));
Call(line_275, V.Undef, ((V)(0D)), ((V)(0.5)), ((V)(1D)), ((V)(0.5)), dk_273, ((V)(0.8)), ((V)(0.6)));
}
} else {
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX61, "cardboard", "")))) {
InvokeC(o_266, "push", ref _mc276[72], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(P_271, V.Undef, ((V)(0.2)), ((V)(0.2)))).S("L").V(Call(P_271, V.Undef, ((V)(0.8)), ((V)(0.2)))).S("L").V(Call(P_271, V.Undef, ((V)(0.8)), ((V)(0.85)))).S("L").V(Call(P_271, V.Undef, ((V)(0.2)), ((V)(0.85)))).S("Z").End())), ((V)("#c49a62")), ((V)("#8a6a42")), ((V)(0.8))), Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(P_271, V.Undef, ((V)(0.2)), ((V)(0.5)))).S("L").V(Call(P_271, V.Undef, ((V)(0.8)), ((V)(0.5)))).End())), ((V)("none")), ((V)("#d8c8a0")), ((V)(3D))));
}
}
}
}
}
}
}
}
}
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX35, "concrete", "")))) {
{
double i_395 = 0;
i_395 = 0D;
while (true) {
if (!((i_395 < 20D))) break;
Tup q_397 = default;
q_397 = CallT(px_270, V.Undef, Call(R_268, V.Undef), Call(R_268, V.Undef));
PushC(o_266, ref _mc276[73], Call(pd_53, V.Undef, Call(circ_55, V.Undef, q_397.Get(0), q_397.Get(1), ((V)(0.7))), dk_273, ((V)(0D)), ((V)(0D)), ((V)(0.6))));
i_395++;
}
}
PushC(o_266, ref _mc276[74], Call(pd_53, V.Undef, ((V)("M30 10L36 24L32 34L40 50")), ((V)("none")), Call(shade_23, V.Undef, f_272, ((V)(0.6))), ((V)(1D))));
}
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX62, "duct-tape|cables", "")))) {
InvokeC(o_266, "push", ref _mc276[75], Call(pd_53, V.Undef, ((V)("M4 40Q30 30 50 44T80 36")), ((V)("none")), ((V)("#2c2d31")), ((V)(1.6))), Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)(30D)), ((V)(32D)), ((V)(10D)), ((V)(4D)), ((V)(1D))), ((V)("#b9bcbf"))));
}
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX63, "lawn|turf|grass|clover|ryegrass", "")))) {
{
double i_398 = 0;
i_398 = 0D;
while (true) {
if (!((i_398 < 22D))) break;
Tup q_400 = default;
q_400 = CallT(px_270, V.Undef, Call(R_268, V.Undef), Call(R_268, V.Undef));
PushC(o_266, ref _mc276[76], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_25, V.Undef, q_400.Get(0))).S(" ").V(Call(f1_25, V.Undef, q_400.Get(1))).S("l-1.4 -4M").V(Call(f1_25, V.Undef, Add(q_400.Get(0), ((V)(2D))))).S(" ").V(Call(f1_25, V.Undef, q_400.Get(1))).S("l1 -4.4").End())), ((V)("none")), dk_273, ((V)(1D)), ((V)(0.8))));
i_398++;
}
}
}
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX64, "clover", "")))) {
InvokeC(Arr(Arr(((V)(30D)), ((V)(30D))), Arr(((V)(52D)), ((V)(44D))), Arr(((V)(20D)), ((V)(46D)))), "forEach", ref _mc276[78], Fn((V _arrowThis412, int _argc401, V _a403, V _a404, V _a405, V _a406, V[] _rest402) => {
MC[] _mc413 = _mc;
V x_409 = default;
V y_411 = default;
{ V _t407 = ListOf(_a403);
{ V _t408 = GetIdx(_t407, 0D);
x_409 = _t408; }
{ V _t410 = GetIdx(_t407, 1D);
y_411 = _t410; }
}
return InvokeC(o_266, "push", ref _mc413[77], Call(pd_53, V.Undef, Call(circ_55, V.Undef, x_409, y_411, ((V)(2D))), ((V)("#fffaf1"))), Call(pd_53, V.Undef, Call(circ_55, V.Undef, Add(x_409, ((V)(3D))), y_411, ((V)(2D))), ((V)("#fffaf1"))));
}, 1, "", true));
}
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX65, "stepping|flagstone", "")))) {
InvokeC(Arr(Arr(((V)(0.4)), ((V)(0.15))), Arr(((V)(0.55)), ((V)(0.45))), Arr(((V)(0.4)), ((V)(0.8)))), "forEach", ref _mc276[80], Fn((V _arrowThis425, int _argc414, V _a416, V _a417, V _a418, V _a419, V[] _rest415) => {
MC[] _mc427 = _mc;
Tup q_426 = default;
V u_422 = default;
V v_424 = default;
{ V _t420 = ListOf(_a416);
{ V _t421 = GetIdx(_t420, 0D);
u_422 = _t421; }
{ V _t423 = GetIdx(_t420, 1D);
v_424 = _t423; }
}
q_426 = CallT(px_270, V.Undef, u_422, v_424);
PushC(o_266, ref _mc427[79], Call(pd_53, V.Undef, Call(ell_56, V.Undef, q_426.Get(0), q_426.Get(1), ((V)((8D + (ToNum(v_424) * 4D)))), ((V)((3D + (ToNum(v_424) * 2D))))), ((V)("#c9c2b6")), ((V)("#9a948a")), ((V)(0.8))));
return default;
}, 1, "", true));
}
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX66, "puddle|patchy|crabgrass", "")))) {
InvokeC(o_266, "push", ref _mc276[81], Call(pd_53, V.Undef, Call(ell_56, V.Undef, ((V)(48D)), ((V)(38D)), ((V)(12D)), ((V)(4D))), ((V)("#8fb8c8")), ((V)(0D)), ((V)(0D)), ((V)(0.8))), Call(pd_53, V.Undef, Call(ell_56, V.Undef, ((V)(24D)), ((V)(20D)), ((V)(9D)), ((V)(4D))), ((V)("#93b86a")), ((V)(0D)), ((V)(0D)), ((V)(0.9))));
}
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX67, "star-moss|bioluminescent", "")))) {
{
double i_428 = 0;
i_428 = 0D;
while (true) {
if (!((i_428 < 26D))) break;
Tup q_430 = default;
q_430 = CallT(px_270, V.Undef, Call(R_268, V.Undef), Call(R_268, V.Undef));
PushC(o_266, ref _mc276[82], Call(pd_53, V.Undef, Call(circ_55, V.Undef, q_430.Get(0), q_430.Get(1), Add(((V)(1D)), Call(R_268, V.Undef))), ((V)((NumTruthy((i_428 % 2D)) ? "#7af0d0" : "#ffe9a0"))), ((V)(0D)), ((V)(0D)), ((V)(0.9))));
i_428++;
}
}
}
if (Truthy(Call(has_57, V.Undef, L_267, NewRegExp(RX68, "porcelain patio|heated porcelain", "")))) {
PushC(o_266, ref _mc276[83], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(P_271, V.Undef, ((V)(0.55)), ((V)(0D)))).S("L").V(Call(P_271, V.Undef, ((V)(1D)), ((V)(0D)))).S("L").V(Call(P_271, V.Undef, ((V)(1D)), ((V)(1D)))).S("L").V(Call(P_271, V.Undef, ((V)(0.6)), ((V)(1D)))).S("Z").End())), ((V)("#e6e1d6")), ((V)(0D)), ((V)(0D)), ((V)(0.95))));
}
PushC(o_266, ref _mc276[84], Call(pd_53, V.Undef, T_269, ((V)("none")), Call(shade_23, V.Undef, f_272, ((V)(0.6))), ((V)(1.2))));
return Lit(ref _sh[4], _ln[4], ((V)("0 0 80 56")), o_266);
return default;
}, 4, "floorPolys", false);
ceilPolys_61 = Fn((V _self431, int _argc432, V n_438, V C_439, V tier_440, V _a437, V[] _rest433) => {
MC[] _mc450 = _mc;
IC[] _ic451 = _ic;
V o_441 = default;
V L_442 = default;
V R_443 = default;
V c_444 = default;
V top_445 = default;
V wl_446 = default;
V dk_447 = default;
V lt_448 = default;
V L0_449 = default;
if (_self431.IsNullish) _self431 = GlobalV;
o_441 = Arr();
L_442 = InvokeC(n_438, "toLowerCase", ref _mc450[85]);
R_443 = Call(rnd_58, V.Undef, n_438);
c_444 = (Truthy(GetC(C_439, "anyA", ref _ic451[19])) ? GetC(C_439, "a", ref _ic451[18]) : GetIdx(Arr(((V)("#d8d0c0")), ((V)("#f4f1ea")), ((V)("#c99a6a")), ((V)("#f4efe2")), ((V)("#1e1a30"))), (ToNum(tier_440) - 1D)));
if (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX69, "pipes|rafters|basement", "")))) {
c_444 = ((V)("#8a7a66"));
}
if (Truthy((Call(has_57, V.Undef, L_442, NewRegExp(RX70, "black painted|night sky|space|dome|vault|immersion|aurora", "")) is var _t452 && !Truthy(_t452) ? _t452 : (!(Truthy(InvokeC(NewRegExp(RX71, "glass atrium|steam-dome", ""), "test", ref _mc450[86], L_442))) ? V.True : V.False)))) {
c_444 = ((V)("#1e1a30"));
}
top_445 = ((V)("M0 0H80L64 26H16Z"));
wl_446 = Call(mix_24, V.Undef, c_444, ((V)("#e8e0d0")), ((V)(0.6)));
InvokeC(o_441, "push", ref _mc450[87], Call(pd_53, V.Undef, ((V)("M16 26H64V56H16Z")), wl_446), Call(pd_53, V.Undef, ((V)("M0 0L16 26V56H0Z")), Call(shade_23, V.Undef, wl_446, ((V)(0.9)))), Call(pd_53, V.Undef, ((V)("M80 0L64 26V56H80Z")), Call(shade_23, V.Undef, wl_446, ((V)(0.85)))), Call(pd_53, V.Undef, top_445, c_444));
dk_447 = Call(shade_23, V.Undef, c_444, ((V)(0.75)));
lt_448 = Call(mix_24, V.Undef, c_444, ((V)("#ffffff")), ((V)(0.35)));
L0_449 = Fn((V _arrowThis463, int _argc453, V d_459, V col_460, V w_461, V op_462, V[] _rest454) => {
MC[] _mc464 = _mc;
return PushC(o_441, ref _mc464[88], Call(pd_53, V.Undef, d_459, ((V)("none")), col_460, w_461, op_462));
}, 4, "", true);
if (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX72, "beam|rafter|coffer|shiplap", "")))) {
InvokeC(Arr(((V)(0.2)), ((V)(0.4)), ((V)(0.6)), ((V)(0.8))), "forEach", ref _mc450[90], Fn((V _arrowThis472, int _argc465, V t_471, V _a468, V _a469, V _a470, V[] _rest466) => {
MC[] _mc473 = _mc;
return PushC(o_441, ref _mc473[89], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_25, V.Undef, ((V)((ToNum(t_471) * 80D))))).S(" 0L").V(Call(f1_25, V.Undef, ((V)((16D + (ToNum(t_471) * 48D)))))).S(" 26").End())), ((V)("none")), (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX73, "dark wood|cedar|beam", ""))) ? ((V)("#7a4a28")) : dk_447), ((V)((Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX74, "coffer|beam", ""))) ? 3.6 : 1.4)))));
}, 1, "", true));
if (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX75, "coffer|mirror", "")))) {
InvokeC(Arr(((V)(8D)), ((V)(17D))), "forEach", ref _mc450[91], Fn((V _arrowThis481, int _argc474, V y_480, V _a477, V _a478, V _a479, V[] _rest475) => {
return Call(L0_449, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_25, V.Undef, ((V)(((16D * ToNum(y_480)) / 26D))))).S(" ").V(y_480).S("H").V(Call(f1_25, V.Undef, ((V)((80D - ((16D * ToNum(y_480)) / 26D)))))).End())), dk_447, ((V)(3D)));
}, 1, "", true));
}
}
if (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX76, "pipes", "")))) {
Call(L0_449, V.Undef, ((V)("M0 6H80")), ((V)("#9aa1a6")), ((V)(3.4)));
Call(L0_449, V.Undef, ((V)("M0 14H80")), ((V)("#b07a50")), ((V)(2.6)));
Call(L0_449, V.Undef, ((V)("M40 6V22")), ((V)("#9aa1a6")), ((V)(2D)));
}
if (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX77, "cobweb", "")))) {
InvokeC(o_441, "push", ref _mc450[92], Call(pd_53, V.Undef, ((V)("M0 0L12 0Q8 6 0 10Z")), ((V)("none")), ((V)("#fffaf1")), ((V)(0.6))), Call(pd_53, V.Undef, ((V)("M2 0L6 8M0 4L10 3")), ((V)("none")), ((V)("#fffaf1")), ((V)(0.5))));
}
if (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX78, "popcorn|stucco|water-spotted|stained|peeling", "")))) {
{
double i_482 = 0;
i_482 = 0D;
while (true) {
if (!((i_482 < 40D))) break;
double x_484 = 0;
double y_485 = 0;
x_484 = (6D + (ToNum(Call(R_443, V.Undef)) * 68D));
y_485 = (ToNum(Call(R_443, V.Undef)) * 24D);
if (((x_484 > (((16D * y_485) / 26D) + 2D)) && (x_484 < ((80D - ((16D * y_485) / 26D)) - 2D)))) {
PushC(o_441, ref _mc450[93], Call(pd_53, V.Undef, Call(circ_55, V.Undef, ((V)(x_484)), ((V)(y_485)), ((V)(0.7))), dk_447, ((V)(0D)), ((V)(0D)), ((V)(0.6))));
}
i_482++;
}
}
PushC(o_441, ref _mc450[94], Call(pd_53, V.Undef, Call(ell_56, V.Undef, ((V)(54D)), ((V)(10D)), ((V)(8D)), ((V)(3D))), ((V)("#a08a60")), ((V)(0D)), ((V)(0D)), ((V)(0.3))));
}
if (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX79, "acoustic|drop-tile|pvc|foam", "")))) {
InvokeC(Arr(((V)(0.25)), ((V)(0.5)), ((V)(0.75))), "forEach", ref _mc450[95], Fn((V _arrowThis493, int _argc486, V t_492, V _a489, V _a490, V _a491, V[] _rest487) => {
return Call(L0_449, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_25, V.Undef, ((V)((ToNum(t_492) * 80D))))).S(" 0L").V(Call(f1_25, V.Undef, ((V)((16D + (ToNum(t_492) * 48D)))))).S(" 26").End())), dk_447, ((V)(0.8)));
}, 1, "", true));
InvokeC(Arr(((V)(9D)), ((V)(18D))), "forEach", ref _mc450[96], Fn((V _arrowThis501, int _argc494, V y_500, V _a497, V _a498, V _a499, V[] _rest495) => {
return Call(L0_449, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(Call(f1_25, V.Undef, ((V)(((16D * ToNum(y_500)) / 26D))))).S(" ").V(y_500).S("H").V(Call(f1_25, V.Undef, ((V)((80D - ((16D * ToNum(y_500)) / 26D)))))).End())), dk_447, ((V)(0.8)));
}, 1, "", true));
}
if (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX80, "star|night sky|fiber-optic|space|nebula|aurora|immersion|halo rig|laser", "")))) {
{
double i_502 = 0;
i_502 = 0D;
while (true) {
if (!((i_502 < 26D))) break;
double y_504 = 0;
double x_505 = 0;
y_504 = (ToNum(Call(R_443, V.Undef)) * 24D);
x_505 = (((16D * y_504) / 26D) + (ToNum(Call(R_443, V.Undef)) * (80D - ((32D * y_504) / 26D))));
PushC(o_441, ref _mc450[97], Call(pd_53, V.Undef, Call(circ_55, V.Undef, ((V)(x_505)), ((V)(y_504)), ((V)((0.6 + (ToNum(Call(R_443, V.Undef)) * 0.9))))), (NumTruthy((i_502 % 5D)) ? ((V)("#fffbe0")) : GetIdx(NE_26, (i_502 % 6D))), ((V)(0D)), ((V)(0D)), ((V)(0.95))));
i_502++;
}
}
if (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX81, "aurora|nebula", "")))) {
Call(L0_449, V.Undef, ((V)("M6 6Q30 20 50 8T76 10")), ((V)("#7ae8c8")), ((V)(4D)), ((V)(0.55)));
Call(L0_449, V.Undef, ((V)("M10 14Q34 4 60 16")), ((V)("#b48cff")), ((V)(3D)), ((V)(0.5)));
}
if (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX82, "laser|halo", "")))) {
InvokeC(o_441, "push", ref _mc450[98], Call(pd_53, V.Undef, Call(ell_56, V.Undef, ((V)(40D)), ((V)(13D)), ((V)(16D)), ((V)(4D))), ((V)("none")), ((V)("#ff6ad5")), ((V)(1.4))), Call(pd_53, V.Undef, Call(ell_56, V.Undef, ((V)(40D)), ((V)(13D)), ((V)(10D)), ((V)(2.4))), ((V)("none")), ((V)("#4fe0d0")), ((V)(1.2))));
}
}
if (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX83, "fan", "")))) {
PushC(o_441, ref _mc450[99], Call(pd_53, V.Undef, Call(circ_55, V.Undef, ((V)(40D)), ((V)(14D)), ((V)(2.4))), ((V)("#9aa1a6"))));
InvokeC(Arr(Arr(((V)((-16D))), ((V)((-2D)))), Arr(((V)(12D)), ((V)((-4D)))), Arr(((V)(4D)), ((V)(6D)))), "forEach", ref _mc450[101], Fn((V _arrowThis517, int _argc506, V _a508, V _a509, V _a510, V _a511, V[] _rest507) => {
MC[] _mc518 = _mc;
V dx_514 = default;
V dy_516 = default;
{ V _t512 = ListOf(_a508);
{ V _t513 = GetIdx(_t512, 0D);
dx_514 = _t513; }
{ V _t515 = GetIdx(_t512, 1D);
dy_516 = _t515; }
}
return PushC(o_441, ref _mc518[100], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M40 14L").V(Add(((V)(40D)), dx_514)).S(" ").V(Add(((V)(14D)), dy_516)).S("l3 3Z").End())), ((V)("#d4a56a")), ((V)("#a87a48")), ((V)(0.6))));
}, 1, "", true));
}
if (Truthy((Call(has_57, V.Undef, L_442, NewRegExp(RX84, "exhaust|vent|hood|fan", "")) is var _t519 && !Truthy(_t519) ? _t519 : (!(Truthy(InvokeC(NewRegExp(RX85, "paddle", ""), "test", ref _mc450[102], L_442))) ? V.True : V.False)))) {
InvokeC(o_441, "push", ref _mc450[103], Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)(32D)), ((V)(6D)), ((V)(16D)), ((V)(10D)), ((V)(1D))), ((V)("#c9d3d8")), ((V)("#8a949a")), ((V)(0.8))), Call(pd_53, V.Undef, ((V)("M34 9H46M34 12H46")), ((V)("none")), ((V)("#8a949a")), ((V)(0.8))));
}
if (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX86, "range hood|chimney|canopy range|hood", "")))) {
InvokeC(o_441, "push", ref _mc450[104], Call(pd_53, V.Undef, ((V)("M30 26L34 34H46L50 26Z")), ((V)((Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX88, "brass", ""))) ? "#d4a548" : (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX87, "plaster", ""))) ? "#ece2d0" : "#c9d3d8")))), ((V)("#8a949a")), ((V)(0.8))), Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)(37D)), ((V)(18D)), ((V)(6D)), ((V)(9D)), ((V)(0D))), ((V)((Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX88, "brass", ""))) ? "#d4a548" : "#c9d3d8")))));
}
if (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX89, "pot lights|recessed|cove|tray|led vent|chromotherapy", "")))) {
InvokeC(Arr(Arr(((V)(26D)), ((V)(8D))), Arr(((V)(40D)), ((V)(8D))), Arr(((V)(54D)), ((V)(8D))), Arr(((V)(32D)), ((V)(18D))), Arr(((V)(48D)), ((V)(18D)))), "forEach", ref _mc450[106], Fn((V _arrowThis531, int _argc520, V _a522, V _a523, V _a524, V _a525, V[] _rest521) => {
MC[] _mc532 = _mc;
V x_528 = default;
V y_530 = default;
{ V _t526 = ListOf(_a522);
{ V _t527 = GetIdx(_t526, 0D);
x_528 = _t527; }
{ V _t529 = GetIdx(_t526, 1D);
y_530 = _t529; }
}
return PushC(o_441, ref _mc532[105], Call(pd_53, V.Undef, Call(ell_56, V.Undef, x_528, y_530, ((V)(2.6)), ((V)(1.2))), ((V)("#fff2b0"))));
}, 1, "", true));
if (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX90, "cove|tray", "")))) {
PushC(o_441, ref _mc450[107], Call(pd_53, V.Undef, ((V)("M10 4H70L58 22H22Z")), ((V)("none")), ((V)("#ffd88a")), ((V)(1.6)), ((V)(0.8))));
}
if (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX91, "chromo", "")))) {
PushC(o_441, ref _mc450[108], Call(pd_53, V.Undef, Call(ell_56, V.Undef, ((V)(40D)), ((V)(13D)), ((V)(14D)), ((V)(4D))), ((V)("none")), ((V)("#8f7bff")), ((V)(2D))));
}
}
if (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX92, "skylight|atrium|glass|sky-vault", "")))) {
InvokeC(o_441, "push", ref _mc450[109], Call(pd_53, V.Undef, ((V)("M24 4H56L50 18H30Z")), ((V)("url(#hsSky)")), ((V)("#c9d3d8")), ((V)(1D))), Call(pd_53, V.Undef, ((V)("M40 4V18M27 11H53")), ((V)("none")), ((V)("#c9d3d8")), ((V)(1D))));
}
if (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX93, "medallion|crown|molding|cove molding", "")))) {
InvokeC(o_441, "push", ref _mc450[110], Call(pd_53, V.Undef, ((V)("M0 0H80L77 4H3Z")), ((V)("#fffaf1")), ((V)("#d8cbb4")), ((V)(0.6))), Call(pd_53, V.Undef, Call(circ_55, V.Undef, ((V)(40D)), ((V)(13D)), ((V)(6D))), ((V)("#fffaf1")), ((V)("#d8cbb4")), ((V)(0.8))), Call(pd_53, V.Undef, Call(circ_55, V.Undef, ((V)(40D)), ((V)(13D)), ((V)(3D))), ((V)("none")), ((V)("#d8cbb4")), ((V)(0.8))));
}
if (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX94, "steam-dome|rain-cloud|mist", "")))) {
InvokeC(o_441, "push", ref _mc450[111], Call(pd_53, V.Undef, Call(ell_56, V.Undef, ((V)(30D)), ((V)(12D)), ((V)(12D)), ((V)(5D))), ((V)("#ffffff")), ((V)(0D)), ((V)(0D)), ((V)(0.9))), Call(pd_53, V.Undef, Call(ell_56, V.Undef, ((V)(50D)), ((V)(10D)), ((V)(14D)), ((V)(6D))), ((V)("#f4f8fb")), ((V)(0D)), ((V)(0D)), ((V)(0.9))), Call(pd_53, V.Undef, ((V)("M30 18v6M40 20v6M50 18v6")), ((V)("none")), ((V)("#9fd2f2")), ((V)(1D)), ((V)(0.8))));
}
if (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX95, "truss", "")))) {
Call(L0_449, V.Undef, ((V)("M8 8H72")), ((V)("#9aa1a6")), ((V)(2D)));
Call(L0_449, V.Undef, ((V)("M10 12H70")), ((V)("#9aa1a6")), ((V)(2D)));
{
double x_533 = 0;
x_533 = 10D;
while (true) {
if (!((x_533 < 70D))) break;
Call(L0_449, V.Undef, ((V)(JsStrBuf.Begin().S("M").N(x_533).S(" 8L").N((x_533 + 3D)).S(" 12").End())), ((V)("#9aa1a6")), ((V)(1D)));
x_533 = (x_533 + 6D);
}
}
}
if (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX96, "christmas|kinetic triangle|led ceiling", "")))) {
{
double i_535 = 0;
i_535 = 0D;
while (true) {
if (!((i_535 < 10D))) break;
PushC(o_441, ref _mc450[112], Call(pd_53, V.Undef, Call(circ_55, V.Undef, ((V)((10D + (i_535 * 6.6)))), ((V)((6D + (FdLibm.Sin(i_535) * 2D)))), ((V)(1.6))), GetIdx(NE_26, (i_535 % 6D))));
i_535++;
}
}
}
if (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX97, "disco", "")))) {
InvokeC(Arr(Arr(((V)(30D)), ((V)(14D))), Arr(((V)(52D)), ((V)(12D)))), "forEach", ref _mc450[114], Fn((V _arrowThis548, int _argc537, V _a539, V _a540, V _a541, V _a542, V[] _rest538) => {
MC[] _mc549 = _mc;
V x_545 = default;
V y_547 = default;
{ V _t543 = ListOf(_a539);
{ V _t544 = GetIdx(_t543, 0D);
x_545 = _t544; }
{ V _t546 = GetIdx(_t543, 1D);
y_547 = _t546; }
}
return InvokeC(o_441, "push", ref _mc549[113], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").V(x_545).S(" 0V").N((ToNum(y_547) - 4D)).End())), ((V)("none")), ((V)("#9aa1a6")), ((V)(0.6))), Call(pd_53, V.Undef, Call(circ_55, V.Undef, x_545, y_547, ((V)(4.4))), ((V)("url(#dBall)")), ((V)("#6c72a8")), ((V)(0.6))));
}, 1, "", true));
}
if (Truthy(Call(has_57, V.Undef, L_442, NewRegExp(RX98, "triangle", "")))) {
{
double i_550 = 0;
i_550 = 0D;
while (true) {
if (!((i_550 < 6D))) break;
PushC(o_441, ref _mc450[115], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").N((12D + (i_550 * 10D))).S(" 4l5 8h-10Z").End())), GetIdx(NE_26, (i_550 % 6D)), ((V)(0D)), ((V)(0D)), ((V)(0.7))));
i_550++;
}
}
}
InvokeC(o_441, "push", ref _mc450[116], Call(pd_53, V.Undef, top_445, ((V)("none")), Call(shade_23, V.Undef, c_444, ((V)(0.6))), ((V)(1D))), Call(pd_53, V.Undef, ((V)("M16 26H64V56H16Z")), ((V)("none")), Call(shade_23, V.Undef, wl_446, ((V)(0.7))), ((V)(0.8))));
return Lit(ref _sh[5], _ln[5], ((V)("0 0 80 56")), o_441);
return default;
}, 3, "ceilPolys", false);
fencePolys_62 = Fn((V _self552, int _argc553, V n_559, V C_560, V tier_561, V _a558, V[] _rest554) => {
MC[] _mc564 = _mc;
IC[] _ic599 = _ic;
V o_562 = default;
V L_563 = default;
if (_self552.IsNullish) _self552 = GlobalV;
o_562 = Arr();
L_563 = InvokeC(n_559, "toLowerCase", ref _mc564[117]);
if (Truthy(Call(has_57, V.Undef, L_563, NewRegExp(RX99, "chain-link", "")))) {
JsStrBuf d_565 = null;
InvokeC(Arr(((V)(4D)), ((V)(40D)), ((V)(76D))), "forEach", ref _mc564[119], Fn((V _arrowThis573, int _argc566, V x_572, V _a569, V _a570, V _a571, V[] _rest567) => {
MC[] _mc574 = _mc;
return PushC(o_562, ref _mc574[118], Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)((ToNum(x_572) - 1.6))), ((V)(4D)), ((V)(3.2)), ((V)(52D)), ((V)(1D))), ((V)("#8a8f94"))));
}, 1, "", true));
PushC(o_562, ref _mc564[120], Call(pd_53, V.Undef, ((V)("M4 8H76")), ((V)("none")), ((V)("#8a8f94")), ((V)(1.6))));
d_565 = JsStrBuf.Local("");
{
double x_575 = 0;
x_575 = (-40D);
while (true) {
if (!((x_575 < 80D))) break;
d_565.S("M").N(x_575).S(" 56L").N((x_575 + 48D)).S(" 8M").N((x_575 + 48D)).S(" 56L").N(x_575).S(" 8");
x_575 = (x_575 + 6D);
}
}
InvokeC(o_562, "push", ref _mc564[121], Call(pd_53, V.Undef, ((V)(d_565.Str)), ((V)("none")), ((V)("#a0603a")), ((V)(0.6)), ((V)(0.8))), Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)(50D)), ((V)(20D)), ((V)(14D)), ((V)(18D)), ((V)(0D))), ((V)("#93cf70")), ((V)(0D)), ((V)(0D)), ((V)(0.5))));
return Lit(ref _sh[6], _ln[6], ((V)("0 0 80 56")), o_562);
}
if (Truthy(Call(has_57, V.Undef, L_563, NewRegExp(RX100, "limestone|stone", "")))) {
PushC(o_562, ref _mc564[122], Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(80D)), ((V)(42D)), ((V)(1D))), ((V)("#e3d8c0")), ((V)("#b9ab92")), ((V)(1D))));
{
double y_577 = 0;
y_577 = 0D;
while (true) {
if (!((y_577 < 5D))) break;
{
double x_579 = 0;
x_579 = 0D;
while (true) {
if (!((x_579 < 5D))) break;
PushC(o_562, ref _mc564[123], Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)(((x_579 * 17D) - ((y_577 % 2D) * 8D)))), ((V)((14D + (y_577 * 8.4)))), ((V)(16D)), ((V)(7.6)), ((V)(1D))), ((V)("#e3d8c0")), ((V)("#b9ab92")), ((V)(0.6))));
x_579++;
}
}
y_577++;
}
}
PushC(o_562, ref _mc564[124], Call(pd_53, V.Undef, ((V)("M0 16H80")), ((V)("none")), ((V)("#3a3a3e")), ((V)(1.4))));
{
double x_581 = 0;
x_581 = 4D;
while (true) {
if (!((x_581 < 80D))) break;
PushC(o_562, ref _mc564[125], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").N(x_581).S(" 16V9").End())), ((V)("none")), ((V)("#3a3a3e")), ((V)(1D))));
x_581 = (x_581 + 8D);
}
}
{
double i_583 = 0;
i_583 = 0D;
while (true) {
if (!((i_583 < 9D))) break;
PushC(o_562, ref _mc564[126], Call(pd_53, V.Undef, Call(ell_56, V.Undef, ((V)((6D + (i_583 * 9D)))), ((V)((14D + ((i_583 % 3D) * 3D)))), ((V)(5D)), ((V)(3D))), ((V)((NumTruthy((i_583 % 2D)) ? "#5fa84a" : "#4f9a3e")))));
i_583++;
}
}
return Lit(ref _sh[7], _ln[7], ((V)("0 0 80 56")), o_562);
}
if (Truthy(Call(has_57, V.Undef, L_563, NewRegExp(RX101, "living|rainforest|force-field", "")))) {
PushC(o_562, ref _mc564[127], Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(80D)), ((V)(56D)), ((V)(3D))), ((V)("#2f6a3c"))));
{
double i_585 = 0;
i_585 = 0D;
while (true) {
if (!((i_585 < 40D))) break;
PushC(o_562, ref _mc564[128], Call(pd_53, V.Undef, Call(ell_56, V.Undef, ((V)(((i_585 * 23D) % 80D))), ((V)(((i_585 * 37D) % 56D))), ((V)(6D)), ((V)(4D))), GetIdx(Arr(((V)("#5fa84a")), ((V)("#6fbf54")), ((V)("#4f9a3e")), ((V)("#7ac860"))), (i_585 % 4D))));
i_585++;
}
}
InvokeC(o_562, "push", ref _mc564[129], Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(80D)), ((V)(56D)), ((V)(3D))), ((V)("#8fe8ff")), ((V)(0D)), ((V)(0D)), ((V)(0.18))), Call(pd_53, V.Undef, ((V)("M0 6H80")), ((V)("none")), ((V)("#8fe8ff")), ((V)(1.6)), ((V)(0.8))));
return Lit(ref _sh[8], _ln[8], ((V)("0 0 80 56")), o_562);
}
if (Truthy(Call(has_57, V.Undef, L_563, NewRegExp(RX102, "horizontal|slat", "")))) {
InvokeC(Arr(((V)(4D)), ((V)(76D))), "forEach", ref _mc564[131], Fn((V _arrowThis594, int _argc587, V x_593, V _a590, V _a591, V _a592, V[] _rest588) => {
MC[] _mc596 = _mc;
IC[] _ic595 = _ic;
return PushC(o_562, ref _mc596[130], Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)((ToNum(x_593) - 2D))), ((V)(4D)), ((V)(4D)), ((V)(52D)), ((V)(1D))), Call(shade_23, V.Undef, GetC(C_560, "w", ref _ic595[20]), ((V)(0.8)))));
}, 1, "", true));
{
double i_597 = 0;
i_597 = 0D;
while (true) {
if (!((i_597 < 8D))) break;
PushC(o_562, ref _mc564[132], Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)(0D)), ((V)((6D + (i_597 * 6.2)))), ((V)(80D)), ((V)(5D)), ((V)(1D))), (NumTruthy((i_597 % 2D)) ? GetC(C_560, "w", ref _ic599[21]) : Call(shade_23, V.Undef, GetC(C_560, "w", ref _ic599[22]), ((V)(1.1)))), Call(shade_23, V.Undef, GetC(C_560, "w", ref _ic599[23]), ((V)(0.7))), ((V)(0.6))));
i_597++;
}
}
return Lit(ref _sh[9], _ln[9], ((V)("0 0 80 56")), o_562);
}
{
double i_600 = 0;
i_600 = 0D;
while (true) {
if (!((i_600 < 6D))) break;
double x_602 = 0;
x_602 = (2D + (i_600 * 13.4));
PushC(o_562, ref _mc564[133], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").N(x_602).S(" 56V18L").N((x_602 + 5D)).S(" 11L").N((x_602 + 10D)).S(" 18V56Z").End())), ((V)("#fffaf1")), ((V)("#d8cbb4")), ((V)(1.2))));
i_600++;
}
}
InvokeC(o_562, "push", ref _mc564[134], Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(80D)), ((V)(4D)), ((V)(1D))), ((V)("#f4efe6")), ((V)("#d8cbb4")), ((V)(0.8))), Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)(0D)), ((V)(44D)), ((V)(80D)), ((V)(4D)), ((V)(1D))), ((V)("#f4efe6")), ((V)("#d8cbb4")), ((V)(0.8))));
return Lit(ref _sh[10], _ln[10], ((V)("0 0 80 56")), o_562);
return default;
}, 3, "fencePolys", false);
doorCurtain_63 = Fn((V _self603, int _argc604, V n_610, V C_611, V _a608, V _a609, V[] _rest605) => {
MC[] _mc614 = _mc;
V o_612 = default;
V L_613 = default;
if (_self603.IsNullish) _self603 = GlobalV;
o_612 = Arr();
L_613 = InvokeC(n_610, "toLowerCase", ref _mc614[135]);
InvokeC(o_612, "push", ref _mc614[136], Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)((-34D))), ((V)(16D)), ((V)(68D)), ((V)(86D)), ((V)(3D))), ((V)("#d8cbb4"))), Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)((-26D))), ((V)(22D)), ((V)(52D)), ((V)(80D)), ((V)(2D))), ((V)("#2c2830"))));
if (Truthy(Call(has_57, V.Undef, L_613, NewRegExp(RX103, "beaded|plastic curtain", "")))) {
{
double i_615 = 0;
i_615 = 0D;
while (true) {
if (!((i_615 < 10D))) break;
{
double j_617 = 0;
j_617 = 0D;
while (true) {
if (!((j_617 < 12D))) break;
PushC(o_612, ref _mc614[137], Call(pd_53, V.Undef, Call(circ_55, V.Undef, ((V)(((-23D) + (i_615 * 5.2)))), ((V)((26D + (j_617 * 6.4)))), ((V)(1.6))), GetIdx(NE_26, ((i_615 + j_617) % 6D))));
j_617++;
}
}
i_615++;
}
}
} else {
if (Truthy(Call(has_57, V.Undef, L_613, NewRegExp(RX104, "shower curtain", "")))) {
PushC(o_612, ref _mc614[138], Call(pd_53, V.Undef, ((V)("M-30 22H30")), ((V)("none")), ((V)("#9aa1a6")), ((V)(2D))));
{
double i_619 = 0;
i_619 = 0D;
while (true) {
if (!((i_619 < 6D))) break;
PushC(o_612, ref _mc614[139], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").N(((-26D) + (i_619 * 9D))).S(" 22Q").N(((-22D) + (i_619 * 9D))).S(" 60 ").N((((-26D) + (i_619 * 9D)) + ((i_619 == 4D) ? 6D : 0D))).S(" 100H").N(((-17D) + (i_619 * 9D))).S("Q").N(((-20D) + (i_619 * 9D))).S(" 60 ").N(((-17D) + (i_619 * 9D))).S(" 22Z").End())), ((V)((NumTruthy((i_619 % 2D)) ? "#cfe8f2" : "#bfe0ee"))), ((V)(0D)), ((V)(0D)), ((V)(0.9))));
i_619++;
}
}
PushC(o_612, ref _mc614[140], Call(pd_53, V.Undef, ((V)("M8 40L14 52L10 60")), ((V)("none")), ((V)("#2c2830")), ((V)(1D))));
} else {
{
double i_621 = 0;
i_621 = 0D;
while (true) {
if (!((i_621 < 6D))) break;
PushC(o_612, ref _mc614[141], Call(pd_53, V.Undef, ((V)(JsStrBuf.Begin().S("M").N(((-26D) + (i_621 * 9D))).S(" 22Q").N(((-22D) + (i_621 * 9D))).S(" 60 ").N(((-26D) + (i_621 * 9D))).S(" 102H").N(((-17D) + (i_621 * 9D))).S("Q").N(((-20D) + (i_621 * 9D))).S(" 60 ").N(((-17D) + (i_621 * 9D))).S(" 22Z").End())), ((V)((NumTruthy((i_621 % 2D)) ? "#2c2d31" : "#3a3a40")))));
i_621++;
}
}
PushC(o_612, ref _mc614[142], Call(pd_53, V.Undef, ((V)("M-30 22H30")), ((V)("none")), ((V)("#9aa1a6")), ((V)(2.4))));
if (Truthy(Call(has_57, V.Undef, L_613, NewRegExp(RX105, "stanchion|rope", "")))) {
InvokeC(o_612, "push", ref _mc614[143], Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)((-40D))), ((V)(80D)), ((V)(3D)), ((V)(22D)), ((V)(1D))), GOLD_27), Call(pd_53, V.Undef, Call(rr_54, V.Undef, ((V)(37D)), ((V)(80D)), ((V)(3D)), ((V)(22D)), ((V)(1D))), GOLD_27), Call(pd_53, V.Undef, ((V)("M-38 82Q0 96 38 82")), ((V)("none")), ((V)("#a8243a")), ((V)(2.4))));
}
}
}
return Lit(ref _sh[11], _ln[11], ((V)("-40 16 80 86")), o_612);
return default;
}, 2, "doorCurtain", false);
surface_65 = Fn((V _self623, int _argc624, V r_630, V kind_631, V C_632, V _a629, V[] _rest625) => {
MC[] _mc638 = _mc;
IC[] _ic637 = _ic;
V n_633 = default;
V L_634 = default;
V t_635 = default;
V id_636 = default;
if (_self623.IsNullish) _self623 = GlobalV;
n_633 = GetC(r_630, "name", ref _ic637[24]);
L_634 = InvokeC(n_633, "toLowerCase", ref _mc638[144]);
t_635 = GetC(r_630, "tier", ref _ic637[25]);
id_636 = ((V)(JsStrBuf.Begin().S("rv_").V(GetC(r_630, "id", ref _ic637[26])).End()));
if (SEqS(kind_631, "wall")) {
return Call(wallPolys_59, V.Undef, n_633, C_632, t_635);
}
if (SEqS(kind_631, "floor")) {
return Call(floorPolys_60, V.Undef, n_633, C_632, t_635, (false ? V.True : V.False));
}
if (SEqS(kind_631, "ground")) {
return Call(floorPolys_60, V.Undef, n_633, C_632, t_635, (true ? V.True : V.False));
}
if (SEqS(kind_631, "ceil")) {
return Call(ceilPolys_61, V.Undef, n_633, C_632, t_635);
}
if (SEqS(kind_631, "fence")) {
return Call(fencePolys_62, V.Undef, n_633, C_632, t_635);
}
if (SEqS(kind_631, "door")) {
V k_639 = default;
V c_640 = default;
if (Truthy(Call(has_57, V.Undef, L_634, NewRegExp(RX106, "curtain|beaded", "")))) {
return Call(doorCurtain_63, V.Undef, n_633, C_632);
}
k_639 = ((V)((Truthy(Call(has_57, V.Undef, L_634, NewRegExp(RX110, "double|mahogany|palace|brass vip", ""))) ? "palace" : (Truthy(Call(has_57, V.Undef, L_634, NewRegExp(RX109, "padded|studio|speakeasy|steel", ""))) ? "flush" : (Truthy(Call(has_57, V.Undef, L_634, NewRegExp(RX108, "airlock|portal|biometric|hologram|neon tunnel", ""))) ? "jet" : (Truthy(Call(has_57, V.Undef, L_634, NewRegExp(RX107, "squeaky|hollow|basement", ""))) ? "scuff" : "plank"))))));
c_640 = (SEqS(k_639, "palace") ? ((V)((Truthy(InvokeC(NewRegExp(RX111, "mahogany", ""), "test", ref _mc638[145], L_634)) ? "#6a2a1c" : "#f3ead6"))) : (SEqS(k_639, "flush") ? ((V)((Truthy(InvokeC(NewRegExp(RX112, "leather|padded", ""), "test", ref _mc638[146], L_634)) ? "#3e3438" : "#7a8086"))) : (SEqS(k_639, "jet") ? ((V)((Truthy(InvokeC(NewRegExp(RX26, "neon", ""), "test", ref _mc638[147], L_634)) ? "#8f7bff" : "#2a2630"))) : (SEqS(k_639, "scuff") ? ((V)("#a89478")) : GetC(C_632, "w", ref _ic637[27])))));
return Call(swPolys_64, V.Undef, id_636, Lit(ref _sh[12], _ln[12], k_639, c_640, (SEqS(k_639, "palace") ? GOLD_27 : (SEqS(k_639, "jet") ? ((V)("#8fe8ff")) : Call(shade_23, V.Undef, c_640, ((V)(1.2)))))), ((V)("door")));
}
if (SEqS(kind_631, "win")) {
V k_641 = default;
V fr_642 = default;
V cu_643 = default;
k_641 = ((V)((Truthy(Call(has_57, V.Undef, L_634, NewRegExp(RX117, "crack|hopper|rust screen|drafty", ""))) ? "crack" : (Truthy(Call(has_57, V.Undef, L_634, NewRegExp(RX116, "lace|sheer", ""))) ? "lace" : (Truthy(Call(has_57, V.Undef, L_634, NewRegExp(RX115, "herb|greenhouse|box window|hydroponic|window seat", ""))) ? "flower" : (Truthy(Call(has_57, V.Undef, L_634, NewRegExp(RX114, "french|balcony|arch", ""))) ? "arch" : (Truthy(Call(has_57, V.Undef, L_634, NewRegExp(RX113, "panoram|floor-to-ceiling|bay|wall|pass-through|skyline|glass wall", ""))) ? "big" : "curt")))))));
fr_642 = (SEqS(k_641, "big") ? ((V)((Truthy(InvokeC(NewRegExp(RX119, "holo|skyline", ""), "test", ref _mc638[149], L_634)) ? "#8f7bff" : (Truthy(InvokeC(NewRegExp(RX118, "steel|smart", ""), "test", ref _mc638[148], L_634)) ? "#3e4046" : "#f4f1ea")))) : (SEqS(k_641, "arch") ? GOLD_27 : ((V)((SEqS(k_641, "crack") ? "#cbbfa6" : "#fffaf1")))));
cu_643 = ((V)((Truthy(InvokeC(NewRegExp(RX125, "gingham|cafe", ""), "test", ref _mc638[155], L_634)) ? "#e3946a" : (Truthy(InvokeC(NewRegExp(RX124, "linen|roman|cotton", ""), "test", ref _mc638[154], L_634)) ? "#e9dfcc" : (Truthy(InvokeC(NewRegExp(RX123, "blackout", ""), "test", ref _mc638[153], L_634)) ? "#2f4870" : (Truthy(InvokeC(NewRegExp(RX122, "blinds|plastic", ""), "test", ref _mc638[152], L_634)) ? "#e8e2d4" : (Truthy(InvokeC(NewRegExp(RX121, "accordion|paper", ""), "test", ref _mc638[151], L_634)) ? "#efe6d4" : (Truthy(InvokeC(NewRegExp(RX120, "shutter", ""), "test", ref _mc638[150], L_634)) ? "#9fb58c" : "#c9a85a"))))))));
return Call(swPolys_64, V.Undef, id_636, Lit(ref _sh[13], _ln[13], k_641, fr_642, (SEqS(k_641, "arch") ? ((V)((Truthy(InvokeC(NewRegExp(RX126, "silk|drape", ""), "test", ref _mc638[156], L_634)) ? "#7f2030" : "#f3ead6"))) : cu_643)), ((V)("win")));
}
if (SEqS(kind_631, "light")) {
V k_644 = default;
k_644 = ((V)((Truthy(Call(has_57, V.Undef, L_634, NewRegExp(RX135, "disco|mirror sphere|mirror ball|tin-foil ball", ""))) ? "disco" : (Truthy(Call(has_57, V.Undef, L_634, NewRegExp(RX134, "laser|beam spot|moving-head|strobe", ""))) ? "laser" : (Truthy(Call(has_57, V.Undef, L_634, NewRegExp(RX26, "neon", ""))) ? "neon" : (Truthy(Call(has_57, V.Undef, L_634, NewRegExp(RX133, "constellation|kinetic|floating|halo|aurora|herb-halo|feather|bioluminescent|hologram|plasma", ""))) ? (Truthy(Call(has_57, V.Undef, L_634, NewRegExp(RX127, "halo|herb", ""))) ? "halo" : "crys") : (Truthy(Call(has_57, V.Undef, L_634, NewRegExp(RX132, "chandelier|murano|capiz|tiered", ""))) ? "chand" : (Truthy(Call(has_57, V.Undef, L_634, NewRegExp(RX131, "rattan|wicker|woven|bamboo|barn|enamel|paper|origami|drum", ""))) ? "wicker" : (Truthy(Call(has_57, V.Undef, L_634, NewRegExp(RX130, "sputnik|globe|pendant|flush-mount|deco", ""))) ? "globe" : (Truthy(Call(has_57, V.Undef, L_634, NewRegExp(RX129, "track|spotlight|truss", ""))) ? "truss" : (Truthy(Call(has_57, V.Undef, L_634, NewRegExp(RX128, "bulb|fluorescent|strip|dome|pull-chain|party bulb", ""))) ? "bulb" : "globe")))))))))));
return Call(swPolys_64, V.Undef, id_636, Lit(ref _sh[14], _ln[14], k_644), ((V)("light")));
}
if (SEqS(kind_631, "ylight")) {
return Call(swPolys_64, V.Undef, id_636, Lit(ref _sh[15], _ln[15], ((V)((Truthy(Call(has_57, V.Undef, L_634, NewRegExp(RX137, "paper lantern", ""))) ? "lantern" : (Truthy(Call(has_57, V.Undef, L_634, NewRegExp(RX136, "edison|bistro|festoon", ""))) ? "festoon" : "string"))))), ((V)("ylight")));
}
return Lit(ref _sh[16], _ln[16], ((V)("0 0 80 56")), Arr());
return default;
}, 3, "surface", false);
draw_74 = Fn((V _self645, int _argc646, V r_652, V o_653, V _a650, V _a651, V[] _rest647) => {
MC[] _mc675 = _mc;
IC[] _ic668 = _ic;
V X_654 = default;
double ci_655 = 0;
V st_656 = default;
V txt_657 = default;
V ex_658 = default;
double ra_659 = 0;
V RA_660 = default;
V key_661 = default;
V sp_662 = default;
V nm_663 = default;
V band_664 = default;
V cv_665 = default;
V C_666 = default;
V res_667 = default;
if (_self645.IsNullish) _self645 = GlobalV;
X_654 = GetC(GV("window", ref _ic668[28]), "House3D", ref _ic668[29]);
o_653 = (o_653 is var _t669 && Truthy(_t669) ? _t669 : NewObj(0).V);
ci_655 = ((double)(ToInt32(ToNum(GetC(o_653, "ci", ref _ic668[30]))) | ToInt32(0D)));
st_656 = (GetC(o_653, "st", ref _ic668[31]) is var _t670 && Truthy(_t670) ? _t670 : ((V)("")));
txt_657 = (GetC(o_653, "txt", ref _ic668[32]) is var _t671 && Truthy(_t671) ? _t671 : ((V)("")));
ex_658 = (GetC(o_653, "ex", ref _ic668[33]) is var _t672 && Truthy(_t672) ? _t672 : ((V)("")));
ra_659 = (GetC(o_653, "rot", ref _ic668[35]).IsNullish ? (-30D) : (((ToNum((((V)(ToNum(GetC(o_653, "rot", ref _ic668[34])))) is var _t673 && Truthy(_t673) ? _t673 : ((V)(0D)))) % 360D) + 360D) % 360D));
if ((ra_659 == 330D)) {
ra_659 = (-30D);
}
RA_660 = ((V)(JsStrBuf.Begin().S("|").N(ra_659).S("|").End()));
key_661 = ((V)(JsStrBuf.Begin().V(GetC(r_652, "id", ref _ic668[36])).S("|").V(GetC(r_652, "name", ref _ic668[37])).S("|").V(GetC(r_652, "tier", ref _ic668[38])).S("|").N(ci_655).S("|").V(st_656).S("|").V(txt_657).S("|").V(ex_658).S("|").V((GetC(r_652, "spec", ref _ic668[39]) is var _t674 && Truthy(_t674) ? _t674 : ((V)("")))).V(((ra_659 == (-30D)) ? ((V)("")) : RA_660)).End()));
if (Truthy(InvokeC(MEMO_73, "has", ref _mc675[157], key_661))) {
return InvokeC(MEMO_73, "get", ref _mc675[158], key_661);
}
sp_662 = (Truthy(GetC(r_652, "spec", ref _ic668[41])) ? Call(parseSpec_51, V.Undef, GetC(r_652, "spec", ref _ic668[40])) : Call(specFor_52, V.Undef, r_652));
nm_663 = InvokeC(GetC(r_652, "name", ref _ic668[42]), "toLowerCase", ref _mc675[159]);
band_664 = (GetC(sp_662, "band", ref _ic668[43]) is var _t676 && Truthy(_t676) ? _t676 : GetIdx(TB_35, (ToNum(GetC(r_652, "tier", ref _ic668[44])) - 1D)));
if (Truthy((((!(Truthy(GetC(sp_662, "band", ref _ic668[45]))) && LeN(GetC(r_652, "tier", ref _ic668[46]), 3D)) ? V.True : V.False) is var _t677 && !Truthy(_t677) ? _t677 : InvokeC(RETRO_48, "test", ref _mc675[160], GetC(r_652, "name", ref _ic668[47]))))) {
band_664 = ((V)("retro"));
}
cv_665 = (GetC(r_652, "colors", ref _ic668[48]) is var _t678 && !Truthy(_t678) ? _t678 : GetIdx(GetC(r_652, "colors", ref _ic668[49]), ci_655));
C_666 = Call(colorsOf_40, V.Undef, GetC(r_652, "name", ref _ic668[50]), band_664);
if (Truthy(cv_665)) {
SetC(C_666, "a", (GetC(cv_665, "c", ref _ic668[53]).IsArr ? GetI(GetC(cv_665, "c", ref _ic668[51]), 0) : GetC(cv_665, "c", ref _ic668[52])), ref _ic668[54]);
SetC(C_666, "anyA", (true ? V.True : V.False), ref _ic668[55]);
}
res_667 = Lit(ref _sh[17], _ln[17], ((GeN(GetC(r_652, "tier", ref _ic668[56]), 4D) ? V.True : V.False) is var _t679 && !Truthy(_t679) ? _t679 : InvokeC(FLOAT_49, "test", ref _mc675[161], GetC(r_652, "name", ref _ic668[57]))), InvokeC(HOLO_50, "test", ref _mc675[162], GetC(r_652, "name", ref _ic668[58])), (false ? V.True : V.False), ((V)("")));
try {
if (Truthy(InvokeC(GetC(sp_662, "base", ref _ic668[59]), "startsWith", ref _mc675[163], ((V)("s:"))))) {
V s_680 = default;
V svg_681 = default;
s_680 = Call(surface_65, V.Undef, r_652, InvokeC(GetC(sp_662, "base", ref _ic668[60]), "slice", ref _mc675[164], ((V)(2D))), C_666);
svg_681 = Call(svgDoc_70, V.Undef, GetC(s_680, "vb", ref _ic668[61]), Arr(), Call(pstr_69, V.Undef, GetC(s_680, "polys", ref _ic668[62])));
Object_assign(res_667, Lit(ref _sh[18], _ln[18], svg_681, ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic668[63]), V.Undef, svg_681)).End())), ((V)(0D)), ((V)(0D)), (true ? V.True : V.False), GetC(s_680, "vb", ref _ic668[64]), InvokeC(GetC(sp_662, "base", ref _ic668[65]), "slice", ref _mc675[165], ((V)(2D)))));
} else {
V id_682 = default;
V D_683 = default;
V S_684 = default;
V @base_685 = default;
V R_686 = default;
V polys_687 = default;
V gids_688 = default;
double x0_689 = 0;
double y0_690 = 0;
V x1_691 = default;
V y1_692 = default;
V grow_693 = default;
V p_694 = default;
V ctx_695 = default;
JsStrBuf back_696 = null;
JsStrBuf front_697 = null;
JsStrBuf frontS_698 = null;
V LY_699 = default;
V dsort_700 = default;
double tr0_701 = 0;
double c0_702 = 0;
double s0_703 = 0;
V LR_704 = default;
V before_705 = default;
V F_706 = default;
V mk_707 = default;
V all_708 = default;
V spl_709 = default;
V pd2_710 = default;
V vb_711 = default;
V svg_712 = default;
id_682 = ((V)(JsStrBuf.Begin().S("rv_").V(GetC(r_652, "id", ref _ic668[66])).S("_").V(GetC(r_652, "tier", ref _ic668[67])).S("_").N(ci_655).S("_").V(st_656).End()));
D_683 = V.Undef;
S_684 = Object_assign(Lit(ref _sh[19], _ln[19], band_664, GetC(sp_662, "v", ref _ic668[68]), nm_663, st_656, txt_657, ex_658, ((V)(ci_655)), (Truthy((cv_665 is var _t713 && !Truthy(_t713) ? _t713 : (GetC(cv_665, "c", ref _ic668[70]).IsArr ? V.True : V.False))) ? GetC(cv_665, "c", ref _ic668[69]) : V.Null), r_652), (GetC(r_652, "sx", ref _ic668[71]) is var _t714 && Truthy(_t714) ? _t714 : NewObj(0).V));
InvokeC(GetC(sp_662, "flags", ref _ic668[72]), "forEach", ref _mc675[166], Fn((V _arrowThis722, int _argc715, V f_721, V _a718, V _a719, V _a720, V[] _rest716) => {
return SetK(S_684, f_721, ((V)(1D)));
}, 1, "", true));
if (Truthy(InvokeC(GetC(sp_662, "base", ref _ic668[73]), "startsWith", ref _mc675[167], ((V)("#"))))) {
V D0_723 = default;
D0_723 = GetK(GetC(X_654, "CAT", ref _ic668[74]), InvokeC(GetC(sp_662, "base", ref _ic668[75]), "slice", ref _mc675[168], ((V)(1D))));
D_683 = Object_assign(NewObj(0).V, D0_723);
} else {
V fn_724 = default;
fn_724 = ((GetK(N_44, GetC(sp_662, "base", ref _ic668[76])) is var _t725 && Truthy(_t725) ? _t725 : GetK(GetC(X_654, "ARCH", ref _ic668[77]), GetC(sp_662, "base", ref _ic668[78]))) is var _t726 && Truthy(_t726) ? _t726 : GetC(GetC(X_654, "ARCH", ref _ic668[79]), "coffee", ref _ic668[80]));
D_683 = Call(fn_724, V.Undef, S_684);
}
@base_685 = GetC((InvokeC(GetC(X_654, "BANDS", ref _ic668[82]), "find", ref _mc675[169], Fn((V _arrowThis734, int _argc727, V b_733, V _a730, V _a731, V _a732, V[] _rest728) => {
IC[] _ic735 = _ic;
return (SEq(GetC(b_733, "k", ref _ic735[81]), band_664) ? V.True : V.False);
}, 1, "", true)) is var _t736 && Truthy(_t736) ? _t736 : GetI(GetC(X_654, "BANDS", ref _ic668[83]), 0)), "cols", ref _ic668[84]);
SetC(D_683, "cols", (Truthy(GetC(C_666, "anyA", ref _ic668[93])) ? Arr(Lit(ref _sh[20], _ln[20], GetC(C_666, "a", ref _ic668[85]), GetC(C_666, "b", ref _ic668[86]), GetC(C_666, "w", ref _ic668[87]), GetC(C_666, "m", ref _ic668[88]))) : Arr(Object_assign(NewObj(0).V, GetI(@base_685, 0), Lit(ref _sh[21], _ln[21], (!SEq(GetC(C_666, "w", ref _ic668[91]), GetC(GetI(@base_685, 0), "w", ref _ic668[92])) ? GetC(C_666, "w", ref _ic668[89]) : GetC(GetI(@base_685, 0), "w", ref _ic668[90])))))), ref _ic668[94]);
SetC(D_683, "zs", ((V)((ToNum((GetC(D_683, "zs", ref _ic668[95]) is var _t737 && Truthy(_t737) ? _t737 : ((V)(1D)))) * ToNum(GetC(sp_662, "zs", ref _ic668[96]))))), ref _ic668[97]);
SetK(GetC(GetC(GV("window", ref _ic668[98]), "House3D", ref _ic668[99]), "CAT", ref _ic668[100]), id_682, D_683);
InvokeC(GetC(X_654, "CACHE", ref _ic668[102]), "delete", ref _mc675[170], ((V)(JsStrBuf.Begin().V(Add(Add(id_682, RA_660), ((V)(0D)))).S("|").V((GetC(D_683, "v0", ref _ic668[101]) is var _t738 && Truthy(_t738) ? _t738 : ((V)("")))).End())));
R_686 = InvokeC(X_654, "render", ref _mc675[171], id_682, ((V)(ra_659)), ((V)(0D)), (GetC(D_683, "v0", ref _ic668[103]) is var _t739 && Truthy(_t739) ? _t739 : ((V)(""))));
polys_687 = InvokeC(GetC(R_686, "back", ref _ic668[106]), "concat", ref _mc675[172], GetC(R_686, "part", ref _ic668[104]), GetC(R_686, "front", ref _ic668[105]));
gids_688 = InvokeC(GetC(R_686, "gids", ref _ic668[107]), "slice", ref _mc675[173]);
if (Truthy(GetC(R_686, "glow", ref _ic668[108]))) {
InvokeC(polys_687, "unshift", ref _mc675[174], Lit(ref _sh[22], _ln[22], GetC(GetC(R_686, "glow", ref _ic668[109]), "d", ref _ic668[110]), GetC(GetC(R_686, "glow", ref _ic668[111]), "f", ref _ic668[112]), ((V)("none")), ((V)(0D)), ((V)(1D))));
}
x0_689 = ToNum(GetC(GetC(R_686, "bb", ref _ic668[113]), "x", ref _ic668[114]));
y0_690 = ToNum(GetC(GetC(R_686, "bb", ref _ic668[115]), "y", ref _ic668[116]));
x1_691 = ((V)((x0_689 + ToNum(GetC(GetC(R_686, "bb", ref _ic668[117]), "w", ref _ic668[118])))));
y1_692 = ((V)((y0_690 + ToNum(GetC(GetC(R_686, "bb", ref _ic668[119]), "h", ref _ic668[120])))));
grow_693 = Fn((V _arrowThis747, int _argc740, V b_746, V _a743, V _a744, V _a745, V[] _rest741) => {
if (!(Truthy(b_746))) {
return default;
}
x0_689 = Min(x0_689, ToNum(GetI(b_746, 0)));
y0_690 = Min(y0_690, ToNum(GetI(b_746, 1)));
x1_691 = ((V)(Max(ToNum(x1_691), ToNum(GetI(b_746, 2)))));
y1_692 = ((V)(Max(ToNum(y1_692), ToNum(GetI(b_746, 3)))));
return default;
}, 1, "", true);
p_694 = Call(projOf_71, V.Undef, (GetC(D_683, "zs", ref _ic668[121]) is var _t748 && Truthy(_t748) ? _t748 : ((V)(1D))), ((V)(ra_659)));
ctx_695 = Lit(ref _sh[23], _ln[23], p_694, S_684, InvokeC(X_654, "pal", ref _mc675[175], D_683, ((V)(0D))), band_664, ((V)((ToNum(GetC(X_654, "FS", ref _ic668[122])) * ToNum((GetC(D_683, "zs", ref _ic668[123]) is var _t749 && Truthy(_t749) ? _t749 : ((V)(1D))))))));
back_696 = new JsStrBuf("");
front_697 = new JsStrBuf("");
frontS_698 = new JsStrBuf("");
LY_699 = (GetC(D_683, "layers", ref _ic668[124]) is var _t750 && Truthy(_t750) ? _t750 : Arr());
dsort_700 = (((GtN(GetLen(LY_699), 0D) && !(!(Truthy((GetC(D_683, "seats", ref _ic668[125]) is var _t751 && !Truthy(_t751) ? _t751 : GetLen(GetC(D_683, "seats", ref _ic668[126]))))))) ? V.True : V.False) is var _t761 && !Truthy(_t761) ? _t761 : InvokeC(LY_699, "some", ref _mc675[176], Fn((V _arrowThis759, int _argc752, V L_758, V _a755, V _a756, V _a757, V[] _rest753) => {
IC[] _ic760 = _ic;
return GetC(L_758, "back", ref _ic760[127]);
}, 1, "", true)));
tr0_701 = ((ra_659 * PI_33) / 180D);
c0_702 = FdLibm.Cos(tr0_701);
s0_703 = FdLibm.Sin(tr0_701);
LR_704 = InvokeC(LY_699, "map", ref _mc675[181], Fn((V _arrowThis770, int _argc762, V L_768, V i_769, V _a766, V _a767, V[] _rest763) => {
MC[] _mc774 = _mc;
IC[] _ic773 = _ic;
V lid_771 = default;
V R2_772 = default;
lid_771 = ((V)(JsStrBuf.Begin().V(id_682).S("_L").V(i_769).End()));
SetK(GetC(GetC(GV("window", ref _ic773[135]), "House3D", ref _ic773[136]), "CAT", ref _ic773[137]), lid_771, Object_assign(Lit(ref _sh[24], _ln[24], GetC(D_683, "w", ref _ic773[128]), GetC(D_683, "d", ref _ic773[129]), GetC(D_683, "zs", ref _ic773[130]), GetC(D_683, "cols", ref _ic773[131]), GetC(L_768, "build", ref _ic773[132])), (Truthy(dsort_700) ? Lit(ref _sh[25], _ln[25], GetC(D_683, "seats", ref _ic773[133]), GetC(D_683, "act", ref _ic773[134])) : NewObj(0).V)));
InvokeC(GetC(X_654, "CACHE", ref _ic773[138]), "delete", ref _mc774[177], ((V)(JsStrBuf.Begin().V(Add(lid_771, RA_660)).S("0|").End())));
R2_772 = InvokeC(X_654, "render", ref _mc774[178], lid_771, ((V)(ra_659)), ((V)(0D)), ((V)("")));
InvokeC(GetC(R2_772, "gids", ref _ic773[139]), "forEach", ref _mc774[180], Fn((V _arrowThis782, int _argc775, V g_781, V _a778, V _a779, V _a780, V[] _rest776) => {
MC[] _mc783 = _mc;
return PushC(gids_688, ref _mc783[179], g_781);
}, 1, "", true));
Call(grow_693, V.Undef, Arr(((V)(ToNum(GetC(GetC(R2_772, "bb", ref _ic773[140]), "x", ref _ic773[141])))), ((V)(ToNum(GetC(GetC(R2_772, "bb", ref _ic773[142]), "y", ref _ic773[143])))), ((V)((ToNum(GetC(GetC(R2_772, "bb", ref _ic773[144]), "x", ref _ic773[145])) + ToNum(GetC(GetC(R2_772, "bb", ref _ic773[146]), "w", ref _ic773[147]))))), ((V)((ToNum(GetC(GetC(R2_772, "bb", ref _ic773[148]), "y", ref _ic773[149])) + ToNum(GetC(GetC(R2_772, "bb", ref _ic773[150]), "h", ref _ic773[151])))))));
return Lit(ref _sh[26], _ln[26], L_768, R2_772);
return default;
}, 2, "", true));
before_705 = V.Null;
if (Truthy(dsort_700)) {
V SA_784 = default;
V CA_785 = default;
double wx_786 = 0;
double wz_787 = 0;
V bnd1_788 = default;
V sols_789 = default;
V G_790 = default;
V pr_791 = default;
V n_792 = default;
V aft_793 = default;
V ind_794 = default;
V WB_795 = default;
V dn_796 = default;
V ord_797 = default;
V bi_798 = default;
V rk_799 = default;
SA_784 = GetC(X_654, "SA", ref _ic668[152]);
CA_785 = GetC(X_654, "CA", ref _ic668[153]);
wx_786 = (-s0_703);
wz_787 = c0_702;
bnd1_788 = Fn((V _arrowThis807, int _argc800, V S0_806, V _a803, V _a804, V _a805, V[] _rest801) => {
MC[] _mc826 = _mc;
IC[] _ic825 = _ic;
V L0_808 = default;
V sb_809 = default;
double md_810 = 0;
L0_808 = Arr(((V)(1000000000D)), ((V)((-1000000000D))), ((V)(1000000000D)), ((V)((-1000000000D))), ((V)(1000000000D)), ((V)((-1000000000D))));
sb_809 = Arr(((V)(1000000000D)), ((V)((-1000000000D))), ((V)(1000000000D)), ((V)((-1000000000D))));
md_810 = (-1000000000D);
InvokeC(GetC(S0_806, "pts", ref _ic825[154]), "forEach", ref _mc826[182], Fn((V _arrowThis818, int _argc811, V q_817, V _a814, V _a815, V _a816, V[] _rest812) => {
double x1_819 = 0;
double z1_820 = 0;
double sy_821 = 0;
double dd_822 = 0;
{
double k_823 = 0;
k_823 = 0D;
while (true) {
if (!((k_823 < 3D))) break;
if (Lt(GetIdx(q_817, k_823), GetIdx(L0_808, (k_823 * 2D)))) {
SetIdx(L0_808, (k_823 * 2D), GetIdx(q_817, k_823));
}
if (Gt(GetIdx(q_817, k_823), GetIdx(L0_808, ((k_823 * 2D) + 1D)))) {
SetIdx(L0_808, ((k_823 * 2D) + 1D), GetIdx(q_817, k_823));
}
k_823++;
}
}
x1_819 = ((ToNum(GetI(q_817, 0)) * c0_702) + (ToNum(GetI(q_817, 2)) * s0_703));
z1_820 = (((-ToNum(GetI(q_817, 0))) * s0_703) + (ToNum(GetI(q_817, 2)) * c0_702));
sy_821 = ((z1_820 * ToNum(SA_784)) - (ToNum(GetI(q_817, 1)) * ToNum(CA_785)));
dd_822 = ((ToNum(GetI(q_817, 1)) * ToNum(SA_784)) + (z1_820 * ToNum(CA_785)));
if (Lt(((V)(x1_819)), GetI(sb_809, 0))) {
SetIdx(sb_809, 0D, ((V)(x1_819)));
}
if (Gt(((V)(x1_819)), GetI(sb_809, 1))) {
SetIdx(sb_809, 1D, ((V)(x1_819)));
}
if (Lt(((V)(sy_821)), GetI(sb_809, 2))) {
SetIdx(sb_809, 2D, ((V)(sy_821)));
}
if (Gt(((V)(sy_821)), GetI(sb_809, 3))) {
SetIdx(sb_809, 3D, ((V)(sy_821)));
}
if ((dd_822 > md_810)) {
md_810 = dd_822;
}
return default;
}, 1, "", true));
return Lit(ref _sh[27], _ln[27], L0_808, sb_809, ((V)(md_810)));
return default;
}, 1, "", true);
sols_789 = Fn((V _arrowThis834, int _argc827, V f_833, V _a830, V _a831, V _a832, V[] _rest828) => {
MC[] _mc847 = _mc;
try {
return InvokeC(InvokeC((Call(f_833, V.Undef) is var _t846 && Truthy(_t846) ? _t846 : Arr()), "filter", ref _mc847[183], Fn((V _arrowThis842, int _argc835, V S0_841, V _a838, V _a839, V _a840, V[] _rest836) => {
IC[] _ic843 = _ic;
return ((S0_841 is var _t844 && !Truthy(_t844) ? _t844 : GetC(S0_841, "pts", ref _ic843[155])) is var _t845 && !Truthy(_t845) ? _t845 : GetLen(GetC(S0_841, "pts", ref _ic843[156])));
}, 1, "", true)), "map", ref _mc847[184], bnd1_788);
} catch (System.Exception _ex848) {
V e_849 = default;
e_849 = Caught(_ex848);
return Arr();
}
return default;
}, 1, "", true);
G_790 = InvokeC(Arr(Call(sols_789, V.Undef, Fn((V _arrowThis873, int _argc867, V _a869, V _a870, V _a871, V _a872, V[] _rest868) => {
MC[] _mc874 = _mc;
IC[] _ic875 = _ic;
return InvokeC(D_683, "build", ref _mc874[189], InvokeC(X_654, "pal", ref _mc874[188], D_683, ((V)(0D))), (GetC(D_683, "v0", ref _ic875[158]) is var _t876 && Truthy(_t876) ? _t876 : ((V)(""))));
}, 0, "", true))), "concat", ref _mc675[190], InvokeC(LR_704, "map", ref _mc675[187], Fn((V _arrowThis857, int _argc850, V o_856, V _a853, V _a854, V _a855, V[] _rest851) => {
return Call(sols_789, V.Undef, Fn((V _arrowThis864, int _argc858, V _a860, V _a861, V _a862, V _a863, V[] _rest859) => {
MC[] _mc865 = _mc;
IC[] _ic866 = _ic;
return InvokeC(GetC(o_856, "L", ref _ic866[157]), "build", ref _mc865[186], InvokeC(X_654, "pal", ref _mc865[185], D_683, ((V)(0D))), ((V)("")));
}, 0, "", true));
}, 1, "", true)));
pr_791 = Fn((V _arrowThis885, int _argc877, V A0_883, V B0_884, V _a881, V _a882, V[] _rest878) => {
MC[] _mc895 = _mc;
IC[] _ic894 = _ic;
V P_886 = default;
V Q_887 = default;
double ox_888 = 0;
double oy_889 = 0;
V a_890 = default;
V b_891 = default;
V ax_892 = default;
V f_893 = default;
P_886 = GetC(A0_883, "sb", ref _ic894[159]);
Q_887 = GetC(B0_884, "sb", ref _ic894[160]);
ox_888 = (Min(ToNum(GetI(P_886, 1)), ToNum(GetI(Q_887, 1))) - Max(ToNum(GetI(P_886, 0)), ToNum(GetI(Q_887, 0))));
oy_889 = (Min(ToNum(GetI(P_886, 3)), ToNum(GetI(Q_887, 3))) - Max(ToNum(GetI(P_886, 2)), ToNum(GetI(Q_887, 2))));
if (((ox_888 <= 0.5) || (oy_889 <= 0.5))) {
return ((V)(0D));
}
a_890 = GetC(A0_883, "L", ref _ic894[161]);
b_891 = GetC(B0_884, "L", ref _ic894[162]);
ax_892 = Arr(Arr(((V)(Max((ToNum(GetI(a_890, 2)) - ToNum(GetI(b_891, 3))), (ToNum(GetI(b_891, 2)) - ToNum(GetI(a_890, 3)))))), ((V)((Gt(GetI(a_890, 2), GetI(b_891, 2)) ? 1D : (-1D))))));
if ((System.Math.Abs(wx_786) > 0.15)) {
PushC(ax_892, ref _mc895[191], Arr(((V)(Max((ToNum(GetI(a_890, 0)) - ToNum(GetI(b_891, 1))), (ToNum(GetI(b_891, 0)) - ToNum(GetI(a_890, 1)))))), ((V)(((Gt(GetI(a_890, 0), GetI(b_891, 0)) ? 1D : (-1D)) * Sign(wx_786))))));
}
if ((System.Math.Abs(wz_787) > 0.15)) {
PushC(ax_892, ref _mc895[192], Arr(((V)(Max((ToNum(GetI(a_890, 4)) - ToNum(GetI(b_891, 5))), (ToNum(GetI(b_891, 4)) - ToNum(GetI(a_890, 5)))))), ((V)(((Gt(GetI(a_890, 4), GetI(b_891, 4)) ? 1D : (-1D)) * Sign(wz_787))))));
}
if (Truthy((InvokeC(ax_892, "some", ref _mc895[193], Fn((V _arrowThis903, int _argc896, V u_902, V _a899, V _a900, V _a901, V[] _rest897) => {
return ((GtN(GetI(u_902, 0), 0D) && SEqN(GetI(u_902, 1), 1D)) ? V.True : V.False);
}, 1, "", true)) is var _t912 && !Truthy(_t912) ? _t912 : InvokeC(ax_892, "some", ref _mc895[194], Fn((V _arrowThis911, int _argc904, V u_910, V _a907, V _a908, V _a909, V[] _rest905) => {
return ((GtN(GetI(u_910, 0), 0D) && SEqN(GetI(u_910, 1), (-1D))) ? V.True : V.False);
}, 1, "", true))))) {
return ((V)(0D));
}
InvokeC(ax_892, "sort", ref _mc895[195], Fn((V _arrowThis921, int _argc913, V u_919, V v_920, V _a917, V _a918, V[] _rest914) => {
return ((V)((ToNum(GetI(v_920, 0)) - ToNum(GetI(u_919, 0)))));
}, 2, "", true));
f_893 = (GtN(GetI(GetI(ax_892, 0), 0), (-4D)) ? GetI(GetI(ax_892, 0), 1) : ((V)(0D)));
if ((!(Truthy(f_893)) && (System.Math.Abs((ToNum(GetC(A0_883, "md", ref _ic894[163])) - ToNum(GetC(B0_884, "md", ref _ic894[164])))) > 1D))) {
f_893 = ((V)((Gt(GetC(A0_883, "md", ref _ic894[165]), GetC(B0_884, "md", ref _ic894[166])) ? 1D : (-1D))));
}
return ((V)(((ToNum(f_893) * ox_888) * oy_889)));
return default;
}, 2, "", true);
n_792 = GetLen(G_790);
aft_793 = Array_from(Lit(ref _sh[28], _ln[28], n_792), Fn((V _arrowThis928, int _argc922, V _a924, V _a925, V _a926, V _a927, V[] _rest923) => {
return Arr();
}, 0, "", true));
ind_794 = InvokeC(New(GV("Array", ref _ic668[167]), n_792), "fill", ref _mc675[196], ((V)(0D)));
WB_795 = InvokeC(G_790, "map", ref _mc675[198], Fn((V _arrowThis937, int _argc929, V g_935, V i_936, V _a933, V _a934, V[] _rest930) => {
MC[] _mc950 = _mc;
IC[] _ic940 = _ic;
double a_938 = 0;
double b_939 = 0;
if (((!(Truthy(i_936)) || !(Truthy(GetC(GetC(GetIdx(LR_704, (ToNum(i_936) - 1D)), "L", ref _ic940[168]), "back", ref _ic940[169])))) || (c0_702 <= 0.2))) {
return (false ? V.True : V.False);
}
a_938 = 1000000000D;
b_939 = (-1000000000D);
InvokeC(g_935, "forEach", ref _mc950[197], Fn((V _arrowThis948, int _argc941, V o_947, V _a944, V _a945, V _a946, V[] _rest942) => {
IC[] _ic949 = _ic;
a_938 = Min(a_938, ToNum(GetI(GetC(o_947, "L", ref _ic949[170]), 0)));
b_939 = Max(b_939, ToNum(GetI(GetC(o_947, "L", ref _ic949[171]), 1)));
return default;
}, 1, "", true));
return (((b_939 - a_938) > (ToNum((GetC(D_683, "w", ref _ic940[172]) is var _t951 && Truthy(_t951) ? _t951 : ((V)(0D)))) * 0.6)) ? V.True : V.False);
return default;
}, 2, "", true));
{
double i_952 = 0;
i_952 = 0D;
while (true) {
if (!(Lt(((V)(i_952)), n_792))) break;
{
V j_954 = default;
j_954 = ((V)((i_952 + 1D)));
while (true) {
V j_954_it = j_954;
if (!(Lt(j_954_it, n_792))) break;
V v_956 = default;
double f_957 = 0;
v_956 = ((V)(0D));
f_957 = 0D;
if (Truthy((GetK(WB_795, j_954_it) is var _t959 && !Truthy(_t959) ? _t959 : (((i_952 == 0D) ? V.True : V.False) is var _t958 && Truthy(_t958) ? _t958 : GetIdx(WB_795, i_952))))) {
f_957 = ((i_952 == 0D) ? 1D : (-1D));
} else {
InvokeC(GetIdx(G_790, i_952), "forEach", ref _mc675[200], Fn((V _arrowThis967, int _argc960, V A0_966, V _a963, V _a964, V _a965, V[] _rest961) => {
MC[] _mc976 = _mc;
return InvokeC(GetK(G_790, j_954_it), "forEach", ref _mc976[199], Fn((V _arrowThis975, int _argc968, V B0_974, V _a971, V _a972, V _a973, V[] _rest969) => {
v_956 = Add(v_956, Call(pr_791, V.Undef, A0_966, B0_974));
return default;
}, 1, "", true));
}, 1, "", true));
f_957 = (GtN(v_956, 0D) ? 1D : (LtN(v_956, 0D) ? (-1D) : 0D));
}
if ((f_957 == 1D)) {
PushC(GetK(aft_793, j_954_it), ref _mc675[201], ((V)(i_952)));
IncK(ind_794, ((V)(i_952)), 1D, false);
} else {
if ((f_957 == (-1D))) {
PushC(GetIdx(aft_793, i_952), ref _mc675[202], j_954_it);
IncK(ind_794, j_954_it, 1D, false);
}
}
j_954 = j_954_it;
PostInc(ref j_954, 1D);
}
}
i_952++;
}
}
dn_796 = InvokeC(New(GV("Array", ref _ic668[173]), n_792), "fill", ref _mc675[203], (false ? V.True : V.False));
ord_797 = Arr();
{
double k_977 = 0;
k_977 = 0D;
while (true) {
if (!(Lt(((V)(k_977)), n_792))) break;
double pk_979 = 0;
pk_979 = (-1D);
{
double i_980 = 0;
i_980 = 0D;
while (true) {
if (!(Lt(((V)(i_980)), n_792))) break;
if ((!(Truthy(GetIdx(dn_796, i_980))) && SEqN(GetIdx(ind_794, i_980), 0D))) {
pk_979 = i_980;
break;
}
i_980++;
}
}
if ((pk_979 < 0D)) {
{
double i_982 = 0;
i_982 = 0D;
while (true) {
if (!(Lt(((V)(i_982)), n_792))) break;
if (!(Truthy(GetIdx(dn_796, i_982)))) {
pk_979 = i_982;
break;
}
i_982++;
}
}
}
SetIdx(dn_796, pk_979, (true ? V.True : V.False));
PushC(ord_797, ref _mc675[204], ((V)(pk_979)));
InvokeC(GetIdx(aft_793, pk_979), "forEach", ref _mc675[205], Fn((V _arrowThis991, int _argc984, V q_990, V _a987, V _a988, V _a989, V[] _rest985) => {
return ((V)(IncK(ind_794, q_990, -1D, false)));
}, 1, "", true));
k_977++;
}
}
bi_798 = InvokeC(ord_797, "indexOf", ref _mc675[206], ((V)(0D)));
before_705 = New(GV("Set", ref _ic668[174]), InvokeC(InvokeC(ord_797, "slice", ref _mc675[207], ((V)(0D)), bi_798), "map", ref _mc675[208], Fn((V _arrowThis999, int _argc992, V i_998, V _a995, V _a996, V _a997, V[] _rest993) => {
return ((V)((ToNum(i_998) - 1D)));
}, 1, "", true)));
rk_799 = New(GV("Map", ref _ic668[175]), InvokeC(ord_797, "map", ref _mc675[209], FnTup((V _arrowThis1008, int _argc1000, V g_1006, V i_1007, V _a1004, V _a1005, V[] _rest1001) => {
return new Tup(((V)((ToNum(g_1006) - 1D))), i_1007);
}, 2, "", true)));
InvokeC(LR_704, "forEach", ref _mc675[210], Fn((V _arrowThis1017, int _argc1009, V o_1015, V i_1016, V _a1013, V _a1014, V[] _rest1010) => {
IC[] _ic1018 = _ic;
return SetC(o_1015, "i", i_1016, ref _ic1018[176]);
}, 2, "", true));
InvokeC(LR_704, "sort", ref _mc675[213], Fn((V _arrowThis1027, int _argc1019, V u_1025, V v_1026, V _a1023, V _a1024, V[] _rest1020) => {
MC[] _mc1029 = _mc;
IC[] _ic1028 = _ic;
return ((V)((ToNum(InvokeC(rk_799, "get", ref _mc1029[211], GetC(u_1025, "i", ref _ic1028[177]))) - ToNum(InvokeC(rk_799, "get", ref _mc1029[212], GetC(v_1026, "i", ref _ic1028[178]))))));
}, 2, "", true));
}
InvokeC(LR_704, "forEach", ref _mc675[217], Fn((V _arrowThis1037, int _argc1030, V o_1036, V _a1033, V _a1034, V _a1035, V[] _rest1031) => {
MC[] _mc1047 = _mc;
IC[] _ic1046 = _ic;
V L_1038 = default;
V R2_1039 = default;
V all2_1040 = default;
V m_1041 = default;
V nB_1042 = default;
{ V _t1043 = o_1036;
if (_t1043.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1043));
{ V _t1044 = Get(_t1043, "L");
L_1038 = _t1044; }
{ V _t1045 = Get(_t1043, "R2");
R2_1039 = _t1045; } }
all2_1040 = InvokeC(GetC(R2_1039, "back", ref _ic1046[181]), "concat", ref _mc1047[214], GetC(R2_1039, "part", ref _ic1046[179]), GetC(R2_1039, "front", ref _ic1046[180]));
m_1041 = (Truthy(GetC(L_1038, "wrap", ref _ic1046[183])) ? InvokeC(L_1038, "wrap", ref _mc1047[215], p_694, Call(pstr_69, V.Undef, all2_1040)) : ((V)(JsStrBuf.Begin().S("<g>").V((GetC(L_1038, "anim", ref _ic1046[182]) is var _t1048 && Truthy(_t1048) ? _t1048 : ((V)("")))).V(Call(pstr_69, V.Undef, all2_1040)).S("</g>").End())));
if (!(Truthy(dsort_700))) {
if (Truthy(GetC(L_1038, "back", ref _ic1046[184]))) {
back_696.V(m_1041);
} else {
front_697.V(m_1041);
}
return default;
}
nB_1042 = Add(GetLen(GetC(R2_1039, "back", ref _ic1046[185])), GetLen(GetC(R2_1039, "part", ref _ic1046[186])));
if (Truthy((GetLen(GetC(R2_1039, "front", ref _ic1046[187])) is var _t1049 && !Truthy(_t1049) ? _t1049 : (Ge(GetLen(GetC(R2_1039, "front", ref _ic1046[188])), nB_1042) ? V.True : V.False)))) {
frontS_698.V(m_1041);
} else {
if (Truthy(InvokeC(before_705, "has", ref _mc1047[216], GetC(o_1036, "i", ref _ic1046[189])))) {
back_696.V(m_1041);
} else {
front_697.V(m_1041);
}
}
return default;
}, 1, "", true));
F_706 = (Truthy(GetC(D_683, "fx", ref _ic668[190])) ? (InvokeC(D_683, "fx", ref _mc675[218], ctx_695) is var _t1050 && Truthy(_t1050) ? _t1050 : NewObj(0).V) : NewObj(0).V);
if (Truthy(GetC(F_706, "bb", ref _ic668[191]))) {
Call(grow_693, V.Undef, GetC(F_706, "bb", ref _ic668[192]));
}
mk_707 = Fn((V _arrowThis1060, int _argc1051, V PL_1057, V bare_1058, V noS_1059, V _a1056, V[] _rest1052) => {
MC[] _mc1065 = _mc;
IC[] _ic1062 = _ic;
V a_1061 = default;
a_1061 = ((V)((Truthy(bare_1058) ? JsStrBuf.Begin().V(Call(pstr_69, V.Undef, PL_1057)).S(frontS_698.Str).End() : JsStrBuf.Begin().V((GetC(F_706, "back", ref _ic1062[193]) is var _t1063 && Truthy(_t1063) ? _t1063 : ((V)("")))).S(back_696.Str).V(Call(pstr_69, V.Undef, PL_1057)).S(front_697.Str).S((Truthy(noS_1059) ? "" : frontS_698.Str)).V((GetC(F_706, "front", ref _ic1062[194]) is var _t1064 && Truthy(_t1064) ? _t1064 : ((V)("")))).End())));
if (Truthy(GetC(D_683, "wrap", ref _ic1062[195]))) {
a_1061 = InvokeC(D_683, "wrap", ref _mc1065[219], p_694, a_1061);
} else {
if (Truthy(GetC(D_683, "anim", ref _ic1062[196]))) {
a_1061 = ((V)(JsStrBuf.Begin().S("<g>").V((string.Equals(Typeof(GetC(D_683, "anim", ref _ic1062[198])), "function") ? InvokeC(D_683, "anim", ref _mc1065[220], p_694) : GetC(D_683, "anim", ref _ic1062[197]))).V(a_1061).S("</g>").End()));
}
}
return (Truthy(bare_1058) ? a_1061 : Add(Add((GetC(F_706, "under", ref _ic1062[199]) is var _t1066 && Truthy(_t1066) ? _t1066 : ((V)(""))), a_1061), (GetC(F_706, "over", ref _ic1062[200]) is var _t1067 && Truthy(_t1067) ? _t1067 : ((V)("")))));
return default;
}, 3, "", true);
all_708 = Call(mk_707, V.Undef, polys_687);
spl_709 = (((GtN(GetLen(GetC(R_686, "front", ref _ic668[201])), 0D) || !(!(((frontS_698.Str).Length != 0)))) && !(Truthy(GetC(D_683, "roam", ref _ic668[202])))) ? V.True : V.False);
pd2_710 = (GetC(D_683, "pad", ref _ic668[203]) is var _t1068 && Truthy(_t1068) ? _t1068 : Arr(((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
x0_689 = (x0_689 - ToNum(GetI(pd2_710, 0)));
y0_690 = (y0_690 - ToNum(GetI(pd2_710, 1)));
x1_691 = Add(x1_691, GetI(pd2_710, 2));
y1_692 = Add(y1_692, GetI(pd2_710, 3));
vb_711 = ((V)(JsStrBuf.Begin().V(Call(f1_25, V.Undef, ((V)(x0_689)))).S(" ").V(Call(f1_25, V.Undef, ((V)(y0_690)))).S(" ").V(Call(f1_25, V.Undef, ((V)((ToNum(x1_691) - x0_689))))).S(" ").V(Call(f1_25, V.Undef, ((V)((ToNum(y1_692) - y0_690))))).End()));
svg_712 = Call(svgDoc_70, V.Undef, vb_711, gids_688, ((V)(JsStrBuf.Begin().S((Truthy(GetC(F_706, "defs", ref _ic668[205])) ? JsStrBuf.Begin().S("<defs>").V(GetC(F_706, "defs", ref _ic668[204])).S("</defs>").End() : "")).V(all_708).End())));
if (Truthy(spl_709)) {
V DF_1069 = default;
V FF_1070 = default;
JsStrBuf FB_1071 = null;
V FS_1072 = default;
DF_1069 = ((V)((Truthy(GetC(F_706, "defs", ref _ic668[207])) ? JsStrBuf.Begin().S("<defs>").V(GetC(F_706, "defs", ref _ic668[206])).S("</defs>").End() : "")));
FF_1070 = (Truthy(GetC(D_683, "fxF", ref _ic668[209])) ? (GetC(F_706, "front", ref _ic668[208]) is var _t1073 && Truthy(_t1073) ? _t1073 : ((V)(""))) : ((V)("")));
if (Truthy(GetC(D_683, "fxF", ref _ic668[210]))) {
SetC(F_706, "front", ((V)("")), ref _ic668[211]);
}
FB_1071 = JsStrBuf.Local("");
FS_1072 = Add(Call(mk_707, V.Undef, GetC(R_686, "front", ref _ic668[212]), ((V)(1D))), FF_1070);
if (Truthy(GetC(D_683, "cutF", ref _ic668[213]))) {
Tup q_1074 = default;
V cy_1075 = default;
V W2_1076 = default;
V WW_1077 = default;
V CD_1078 = default;
q_1074 = CallT(p_694, V.Undef, GetI(GetC(D_683, "cutF", ref _ic668[214]), 0), GetI(GetC(D_683, "cutF", ref _ic668[215]), 1), GetI(GetC(D_683, "cutF", ref _ic668[216]), 2));
cy_1075 = Call(f1_25, V.Undef, q_1074.Get(1));
W2_1076 = Call(f1_25, V.Undef, ((V)((x0_689 - 50D))));
WW_1077 = Call(f1_25, V.Undef, ((V)(((ToNum(x1_691) - x0_689) + 100D))));
FB_1071.Set(JsStrBuf.Begin().S("<clipPath id=\"cfB\"><rect x=\"").V(W2_1076).S("\" y=\"").V(Call(f1_25, V.Undef, ((V)((y0_690 - 200D))))).S("\" width=\"").V(WW_1077).S("\" height=\"").V(Call(f1_25, V.Undef, ((V)(((ToNum(q_1074.Get(1)) - y0_690) + 200D))))).S("\"/></clipPath><clipPath id=\"cfF\"><rect x=\"").V(W2_1076).S("\" y=\"").V(cy_1075).S("\" width=\"").V(WW_1077).S("\" height=\"").V(Call(f1_25, V.Undef, ((V)(((ToNum(y1_692) - ToNum(q_1074.Get(1))) + 200D))))).S("\"/></clipPath>").End());
CD_1078 = ((V)(string.Concat("<defs>", FB_1071.Str, "</defs>")));
FB_1071.Set(JsStrBuf.Begin().V(CD_1078).S("<g clip-path=\"url(#cfB)\">").V(FS_1072).S("</g>").End());
FS_1072 = ((V)(JsStrBuf.Begin().V(CD_1078).S("<g clip-path=\"url(#cfF)\">").V(FS_1072).S("</g>").End()));
}
SetC(res_667, "srcB", ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic668[219]), V.Undef, Call(svgDoc_70, V.Undef, vb_711, gids_688, ((V)(JsStrBuf.Begin().V(Add(DF_1069, Call(mk_707, V.Undef, InvokeC(polys_687, "filter", ref _mc675[224], Fn((V _arrowThis1095, int _argc1089, V q_1085, V _a1092, V _a1093, V _a1094, V[] _rest1090) => {
MC[] _mc1097 = _mc;
IC[] _ic1096 = _ic;
return (!(Truthy(InvokeC(GetC(R_686, "front", ref _ic1096[218]), "includes", ref _mc1097[223], q_1085))) ? V.True : V.False);
}, 1, "", true)), (false ? V.True : V.False), (true ? V.True : V.False)))).S(FB_1071.Str).End()))))).End())), ref _ic668[220]);
SetC(res_667, "srcF", ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic668[221]), V.Undef, Call(svgDoc_70, V.Undef, vb_711, gids_688, Add(DF_1069, FS_1072)))).End())), ref _ic668[222]);
if (Truthy(GetC(D_683, "fxF", ref _ic668[223]))) {
SetC(F_706, "front", FF_1070, ref _ic668[224]);
}
}
Object_assign(res_667, Lit(ref _sh[29], _ln[29], svg_712, ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic668[225]), V.Undef, svg_712)).End())), ((V)((ToNum(x1_691) - x0_689))), ((V)((ToNum(y1_692) - y0_690))), vb_711, Arr(((V)(x0_689)), ((V)(y0_690)), ((V)((ToNum(x1_691) - x0_689))), ((V)((ToNum(y1_692) - y0_690)))), (!(!(Truthy(GetC(D_683, "squish", ref _ic668[226])))) ? V.True : V.False), (!(!(Truthy(GetC(D_683, "roam", ref _ic668[227])))) ? V.True : V.False), (GetC(D_683, "mount", ref _ic668[228]) is var _t1098 && Truthy(_t1098) ? _t1098 : ((V)(""))), Call(p_694, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)))));
{
V SC_1099 = default;
SC_1099 = GetC(R_686, "screen", ref _ic668[229]);
if ((!(Truthy(SC_1099)) && (SEqS(GetC(D_683, "anim", ref _ic668[230]), "tv") || SEqS(GetC(D_683, "act", ref _ic668[231]), "watch")))) {
try {
InvokeC(GetC(X_654, "CACHE", ref _ic668[232]), "delete", ref _mc675[225], ((V)(JsStrBuf.Begin().V(Add(id_682, RA_660)).S("0|on").End())));
SC_1099 = GetC(InvokeC(X_654, "render", ref _mc675[226], id_682, ((V)(ra_659)), ((V)(0D)), ((V)("on"))), "screen", ref _ic668[233]);
} catch (System.Exception _ex1100) {
V e_1101 = default;
e_1101 = Caught(_ex1100);

}
}
if (Truthy(SC_1099)) {
SetC(res_667, "screen", Lit(ref _sh[30], _ln[30], ((V)(ToNum(GetC(SC_1099, "w", ref _ic668[234])))), ((V)(ToNum(GetC(SC_1099, "h", ref _ic668[235])))), InvokeC(InvokeC(InvokeC(InvokeC(((V)(ToStrS(GetC(SC_1099, "m", ref _ic668[237])))), "replace", ref _mc675[227], NewRegExp(RX139, "matrix\\(|\\)", "g"), ((V)(""))), "trim", ref _mc675[228]), "split", ref _mc675[229], NewRegExp(RX138, "[\\s,]+", "")), "map", ref _mc675[230], GV("Number", ref _ic668[236]))), ref _ic668[238]);
}
}
if (Truthy((GetC(D_683, "seats", ref _ic668[239]) is var _t1102 && !Truthy(_t1102) ? _t1102 : GetLen(GetC(D_683, "seats", ref _ic668[240]))))) {
SetC(res_667, "seats", InvokeC(GetC(D_683, "seats", ref _ic668[244]), "map", ref _mc675[231], Fn((V _arrowThis1110, int _argc1103, V s_1109, V _a1106, V _a1107, V _a1108, V[] _rest1104) => {
IC[] _ic1112 = _ic;
Tup q_1111 = default;
q_1111 = CallT(p_694, V.Undef, GetC(s_1109, "x", ref _ic1112[241]), GetC(s_1109, "h", ref _ic1112[242]), GetC(s_1109, "z", ref _ic1112[243]));
return Lit(ref _sh[31], _ln[31], q_1111.Get(0), q_1111.Get(1));
return default;
}, 1, "", true)), ref _ic668[245]);
}
if (Truthy((GetC(D_683, "topH", ref _ic668[246]) is var _t1113 && Truthy(_t1113) ? _t1113 : InvokeC(HOSTB_72, "test", ref _mc675[232], GetC(sp_662, "base", ref _ic668[247]))))) {
V th_1114 = default;
Tup q_1115 = default;
th_1114 = GetC(D_683, "topH", ref _ic668[248]);
if (!(Truthy(th_1114))) {
th_1114 = ((V)(0D));
InvokeC(InvokeC(D_683, "build", ref _mc675[235], InvokeC(X_654, "pal", ref _mc675[234], D_683, ((V)(0D))), ((V)(""))), "forEach", ref _mc675[236], Fn((V _arrowThis1123, int _argc1116, V s0_1122, V _a1119, V _a1120, V _a1121, V[] _rest1117) => {
MC[] _mc1134 = _mc;
IC[] _ic1133 = _ic;
return InvokeC(GetC(s0_1122, "pts", ref _ic1133[250]), "forEach", ref _mc1134[233], Fn((V _arrowThis1131, int _argc1124, V q_1130, V _a1127, V _a1128, V _a1129, V[] _rest1125) => {
IC[] _ic1132 = _ic;
if ((Gt(GetI(q_1130, 1), th_1114) && (System.Math.Abs(ToNum(GetI(q_1130, 0))) < (ToNum(GetC(D_683, "w", ref _ic1132[249])) * 0.45)))) {
th_1114 = GetI(q_1130, 1);
}
return default;
}, 1, "", true));
}, 1, "", true));
}
q_1115 = CallT(p_694, V.Undef, ((V)(0D)), th_1114, (GetC(D_683, "topZ", ref _ic668[251]) is var _t1135 && Truthy(_t1135) ? _t1135 : ((V)(0D))));
SetC(res_667, "top", Lit(ref _sh[32], _ln[32], q_1115.Get(0), q_1115.Get(1), (GetC(D_683, "topW", ref _ic668[252]) is var _t1136 && Truthy(_t1136) ? _t1136 : ((V)((ToNum(GetC(D_683, "w", ref _ic668[253])) * 0.6))))), ref _ic668[254]);
}
}
} catch (System.Exception _ex1137) {
V e_1138 = default;
e_1138 = Caught(_ex1137);
SetC(res_667, "err", ((V)(ToStrS(((e_1138 is var _t1139 && !Truthy(_t1139) ? _t1139 : GetC(e_1138, "message", ref _ic668[255])) is var _t1140 && Truthy(_t1140) ? _t1140 : e_1138)))), ref _ic668[256]);
SetC(res_667, "src", ((V)("")), ref _ic668[257]);
InvokeC(GV("console", ref _ic668[259]), "warn", ref _mc675[237], ((V)("reno draw")), GetC(r_652, "id", ref _ic668[258]), e_1138);
}
SetC(res_667, "arch", ((V)(JsStrBuf.Begin().V(GetC(sp_662, "base", ref _ic668[260])).S((Truthy(GetC(sp_662, "v", ref _ic668[262])) ? JsStrBuf.Begin().S(".").V(GetC(sp_662, "v", ref _ic668[261])).End() : "")).End())), ref _ic668[263]);
SetC(res_667, "band", band_664, ref _ic668[264]);
InvokeC(MEMO_73, "set", ref _mc675[238], key_661, res_667);
return res_667;
return default;
}, 2, "draw", false);
parseCSV_75 = Fn((V _self1141, int _argc1142, V t_1148, V _a1145, V _a1146, V _a1147, V[] _rest1143) => {
MC[] _mc1157 = _mc;
V rows_1149 = default;
V row_1150 = default;
JsStrBuf cur_1151 = null;
V q_1152 = default;
V H_1153 = default;
if (_self1141.IsNullish) _self1141 = GlobalV;
rows_1149 = Arr();
row_1150 = Arr();
cur_1151 = JsStrBuf.Local("");
q_1152 = (false ? V.True : V.False);
{
double i_1154 = 0;
i_1154 = 0D;
while (true) {
if (!(Lt(((V)(i_1154)), GetLen(t_1148)))) break;
V ch_1156 = default;
ch_1156 = GetIdx(t_1148, i_1154);
if (Truthy(q_1152)) {
if (SEqS(ch_1156, "\"")) {
if (SEqS(GetIdx(t_1148, (i_1154 + 1D)), "\"")) {
cur_1151.S("\"");
i_1154++;
} else {
q_1152 = (false ? V.True : V.False);
}
} else {
cur_1151.V(ch_1156);
}
} else {
if (SEqS(ch_1156, "\"")) {
q_1152 = (true ? V.True : V.False);
} else {
if (SEqS(ch_1156, ",")) {
PushC(row_1150, ref _mc1157[239], ((V)(cur_1151.Str)));
cur_1151.Set("");
} else {
if ((SEqS(ch_1156, "\n") || SEqS(ch_1156, "\r"))) {
if ((SEqS(ch_1156, "\r") && SEqS(GetIdx(t_1148, (i_1154 + 1D)), "\n"))) {
i_1154++;
}
PushC(row_1150, ref _mc1157[240], ((V)(cur_1151.Str)));
cur_1151.Set("");
if (GtN(GetLen(row_1150), 1D)) {
PushC(rows_1149, ref _mc1157[241], row_1150);
}
row_1150 = Arr();
} else {
cur_1151.V(ch_1156);
}
}
}
}
i_1154++;
}
}
if (Truthy((((V)(cur_1151.Str)) is var _t1158 && Truthy(_t1158) ? _t1158 : GetLen(row_1150)))) {
PushC(row_1150, ref _mc1157[242], ((V)(cur_1151.Str)));
if (GtN(GetLen(row_1150), 1D)) {
PushC(rows_1149, ref _mc1157[243], row_1150);
}
}
H_1153 = InvokeC(InvokeC(rows_1149, "shift", ref _mc1157[245]), "map", ref _mc1157[246], Fn((V _arrowThis1166, int _argc1159, V h_1165, V _a1162, V _a1163, V _a1164, V[] _rest1160) => {
MC[] _mc1167 = _mc;
return InvokeC(h_1165, "trim", ref _mc1167[244]);
}, 1, "", true));
return InvokeC(InvokeC(rows_1149, "map", ref _mc1157[249], Fn((V _arrowThis1184, int _argc1177, V r_1183, V _a1180, V _a1181, V _a1182, V[] _rest1178) => {
MC[] _mc1197 = _mc;
IC[] _ic1198 = _ic;
V o_1185 = default;
o_1185 = NewObj(0).V;
InvokeC(H_1153, "forEach", ref _mc1197[248], Fn((V _arrowThis1194, int _argc1186, V h_1192, V i_1193, V _a1190, V _a1191, V[] _rest1187) => {
MC[] _mc1196 = _mc;
return SetK(o_1185, h_1192, InvokeC((GetK(r_1183, i_1193) is var _t1195 && Truthy(_t1195) ? _t1195 : ((V)(""))), "trim", ref _mc1196[247]));
}, 2, "", true));
return Lit(ref _sh[33], _ln[33], GetC(o_1185, "item_id", ref _ic1198[266]), GetC(o_1185, "room_code", ref _ic1198[267]), GetC(o_1185, "room_name", ref _ic1198[268]), ((V)(ToNum(GetC(o_1185, "unlock_level", ref _ic1198[269])))), ((V)(ToNum(GetC(o_1185, "tier", ref _ic1198[270])))), GetC(o_1185, "tier_name", ref _ic1198[271]), GetC(o_1185, "rarity", ref _ic1198[272]), ((V)(ToNum(GetC(o_1185, "slot_index", ref _ic1198[273])))), GetC(o_1185, "category", ref _ic1198[274]), GetC(o_1185, "slot_name", ref _ic1198[275]), GetC(o_1185, "item_name", ref _ic1198[276]), ((V)(ToNum(GetC(o_1185, "cost_coins", ref _ic1198[277])))), GetC(o_1185, "stat_type", ref _ic1198[278]), GetC(o_1185, "stat_bonus_display", ref _ic1198[279]));
return default;
}, 1, "", true)), "filter", ref _mc1157[250], Fn((V _arrowThis1175, int _argc1168, V r_1174, V _a1171, V _a1172, V _a1173, V[] _rest1169) => {
IC[] _ic1176 = _ic;
return GetC(r_1174, "id", ref _ic1176[265]);
}, 1, "", true));
return default;
}, 1, "parseCSV", false);
X_8 = GetC(GV("window", ref _ic1199[280]), "House3D", ref _ic1199[281]);
if (!(Truthy(((((X_8 is var _t1200 && !Truthy(_t1200) ? _t1200 : GetC(X_8, "EXT2", ref _ic1199[282])) is var _t1201 && !Truthy(_t1201) ? _t1201 : GetC(X_8, "swatch", ref _ic1199[283])) is var _t1202 && !Truthy(_t1202) ? _t1202 : GetC(X_8, "ARCH", ref _ic1199[284])) is var _t1203 && !Truthy(_t1203) ? _t1203 : GetC(X_8, "SPEC", ref _ic1199[285]))))) {
Call(GV("setTimeout", ref _ic1199[286]), V.Undef, boot_1204.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(GV("window", ref _ic1199[287]), "RenoDraw", ref _ic1199[288]))) {
return default;
}
K_9 = GetC(X_8, "K", ref _ic1199[289]);
{ V _t1205 = K_9;
if (_t1205.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1205));
{ V _t1206 = Get(_t1205, "solid");
solid_10 = _t1206; }
{ V _t1207 = Get(_t1205, "box");
box_11 = _t1207; }
{ V _t1208 = Get(_t1205, "cush");
cush_12 = _t1208; }
{ V _t1209 = Get(_t1205, "cyl");
cyl_13 = _t1209; }
{ V _t1210 = Get(_t1205, "ball");
ball_14 = _t1210; }
{ V _t1211 = Get(_t1205, "slab");
slab_15 = _t1211; }
{ V _t1212 = Get(_t1205, "slabX");
slabX_16 = _t1212; }
{ V _t1213 = Get(_t1205, "arcW");
arcW_17 = _t1213; }
{ V _t1214 = Get(_t1205, "disc");
disc_18 = _t1214; }
{ V _t1215 = Get(_t1205, "pillowY");
pillowY_19 = _t1215; }
{ V _t1216 = Get(_t1205, "pillowZ");
pillowZ_20 = _t1216; }
{ V _t1217 = Get(_t1205, "prism");
prism_21 = _t1217; }
{ V _t1218 = Get(_t1205, "prismZ");
prismZ_22 = _t1218; }
{ V _t1219 = Get(_t1205, "shade");
shade_23 = _t1219; }
{ V _t1220 = Get(_t1205, "mix");
mix_24 = _t1220; }
{ V _t1221 = Get(_t1205, "f1");
f1_25 = _t1221; } }
NE_26 = GetC(K_9, "NEON", ref _ic1199[290]);
GOLD_27 = ((V)("#e2b14a"));
CH_28 = ((V)("#d5dde2"));
CR_29 = ((V)("#fffaf1"));
WH_30 = ((V)("#ffffff"));
DK_31 = ((V)("#36373c"));
GL_32 = ((V)("#cfe8f2"));
PI_33 = System.Math.PI;
em_34 = Fn((V _arrowThis1229, int _argc1222, V o_1228, V _a1225, V _a1226, V _a1227, V[] _rest1223) => {
return Object_assign(Lit(ref _sh[34], _ln[34], ((V)(1D)), ((V)(1D))), (o_1228 is var _t1230 && Truthy(_t1230) ? _t1230 : NewObj(0).V));
}, 1, "", true);
TB_35 = Arr(((V)("junk")), ((V)("cot")), ((V)("mod")), ((V)("royal")), ((V)("candy")));
CA_36 = NewObj(120).Put("burgundy", ((V)("#7f2030"))).Put("crimson", ((V)("#a8243a"))).Put("red", ((V)("#d9483b"))).Put("cherry", ((V)("#c23a3a"))).Put("cognac", ((V)("#a8592b"))).Put("leather", ((V)("#8a4f2c"))).Put("mustard", ((V)("#d8a531"))).Put("yellow", ((V)("#f2c94c"))).Put("yellowed", ((V)("#e8d79a"))).Put("orange", ((V)("#e88a3a"))).Put("terracotta", ((V)("#c8693f"))).Put("coral", ((V)("#ef8f7f"))).Put("pink", ((V)("#f0948e"))).Put("lavender", ((V)("#b9a6e0"))).Put("purple", ((V)("#7a4fb0"))).Put("plum", ((V)("#5b2a63"))).Put("navy", ((V)("#2f4870"))).Put("blue", ((V)("#5b8fd0"))).Put("cobalt", ((V)("#2f5fb0"))).Put("teal", ((V)("#3aa6a0"))).Put("mint", ((V)("#9fdcc4"))).Put("sage", ((V)("#9fb58c"))).Put("green", ((V)("#6aa65a"))).Put("emerald", ((V)("#1f6a4c"))).Put("olive", ((V)("#8a8f4a"))).Put("moss", ((V)("#6f8f4a"))).Put("eucalyptus", ((V)("#8fb39a"))).Put("jade", ((V)("#5fae8a"))).Put("charcoal", ((V)("#3e4046"))).Put("black", ((V)("#2c2d31"))).Put("obsidian", ((V)("#2a2630"))).Put("onyx", ((V)("#3a3438"))).Put("basalt", ((V)("#3c3c40"))).Put("slate", ((V)("#5c6670"))).Put("gray", ((V)("#9a9ea3"))).Put("grey", ((V)("#9a9ea3"))).Put("silver", ((V)("#c9d0d6"))).Put("platinum", ((V)("#e5e7ea"))).Put("white", ((V)("#f4f1ea"))).Put("cream", ((V)("#f3ead6"))).Put("ivory", ((V)("#f3ead6"))).Put("beige", ((V)("#d9c7a6"))).Put("eggshell", ((V)("#efe7d6"))).Put("off-white", ((V)("#ece4d2"))).Put("boucl\u00e9", ((V)("#efe8dc"))).Put("boucle", ((V)("#efe8dc"))).Put("linen", ((V)("#e9dfcc"))).Put("flax", ((V)("#e3d6bc"))).Put("cashmere", ((V)("#e8dcc8"))).Put("shearling", ((V)("#efe6d6"))).Put("sheepskin", ((V)("#f1ead8"))).Put("cotton", ((V)("#f4efe6"))).Put("silk", ((V)("#f2e6e0"))).Put("faux-fur", ((V)("#efe6da"))).Put("berber", ((V)("#efe6d4"))).Put("marble", ((V)("#efebe5"))).Put("calacatta", ((V)("#f2efea"))).Put("alabaster", ((V)("#f2ece2"))).Put("travertine", ((V)("#e1cfae"))).Put("limestone", ((V)("#e3d8c0"))).Put("terrazzo", ((V)("#e6ded2"))).Put("quartz", ((V)("#ece8e2"))).Put("quartzite", ((V)("#e8e2d8"))).Put("soapstone", ((V)("#7d8584"))).Put("stone", ((V)("#b9b4aa"))).Put("concrete", ((V)("#a9a8a2"))).Put("cinderblock", ((V)("#a7a6a0"))).Put("brick", ((V)("#b8664a"))).Put("pebble", ((V)("#b8b2a6"))).Put("tadelakt", ((V)("#e8d2b4"))).Put("plaster", ((V)("#ece2d0"))).Put("terra", ((V)("#c8693f"))).Put("jute", ((V)("#c9a873"))).Put("seagrass", ((V)("#b8a46a"))).Put("rattan", ((V)("#c99a5a"))).Put("wicker", ((V)("#c99a5a"))).Put("cane", ((V)("#d8b278"))).Put("coir", ((V)("#a9804c"))).Put("cardboard", ((V)("#c49a62"))).Put("rust", ((V)("#a0603a"))).Put("rusty", ((V)("#a0603a"))).Put("rusted", ((V)("#a0603a"))).Put("corrugated", ((V)("#a9b0b4"))).Put("tin", ((V)("#a9b0b4"))).Put("galvanized", ((V)("#b5bcc0"))).Put("foil", ((V)("#d5dde2"))).Put("plaid", ((V)("#b8714a"))).Put("gingham", ((V)("#e3946a"))).Put("leopard", ((V)("#c99a4a"))).Put("neon", ((V)("#4fe0d0"))).Put("rgb", ((V)("#6ac8ff"))).Put("led", ((V)("#6ac8ff"))).Put("uv", ((V)("#8f7bff"))).Put("holographic", ((V)("#8fe8ff"))).Put("hologram", ((V)("#8fe8ff"))).Put("holo", ((V)("#8fe8ff"))).Put("bioluminescent", ((V)("#7af0d0"))).Put("aurora", ((V)("#7ae8c8"))).Put("nebula", ((V)("#8f7bff"))).Put("plasma", ((V)("#b48cff"))).Put("crystal", ((V)("#d8f0ff"))).Put("glass", ((V)("#cfe8f2"))).Put("acrylic", ((V)("#d8eef5"))).Put("mirror", ((V)("#cfe8f2"))).Put("mirror-chrome", ((V)("#d5dde2"))).Put("liquid-metal", ((V)("#c9d0d6"))).Put("carbon-fiber", ((V)("#3a3c42"))).Put("foam", ((V)("#3a3a40"))).Put("lucite", ((V)("#d8eef5"))).Put("lacquered", ((V)("#2c2d31"))).Put("shagreen", ((V)("#9fbfb0"))).Put("murano", ((V)("#6b6f7a"))).Put("capiz", ((V)("#f4eee2"))).Put("porcelain", ((V)("#f4f2ee"))).Put("ceramic", ((V)("#efe8dc"))).Put("enamel", ((V)("#f1ece2"))).Put("fireclay", ((V)("#f4f1ea"))).Put("vinyl", ((V)("#d9483b"))).Put("felt", ((V)("#b9a088"))).Put("denim", ((V)("#4a6890"))).V;
CW_37 = Lit(ref _sh[35], _ln[35], ((V)("#6b4226")), ((V)("#a86b36")), ((V)("#d4a56a")), ((V)("#e6c48e")), ((V)("#b8693f")), ((V)("#e8cf9c")), ((V)("#d9b98a")), ((V)("#6a2a1c")), ((V)("#6e2d24")), ((V)("#9a4a2e")), ((V)("#ead9b8")), ((V)("#d8c27a")), ((V)("#9a5a32")), ((V)("#d2b07a")), ((V)("#c9ab7a")), ((V)("#d8c4a2")), ((V)("#b98a58")), ((V)("#b98a58")), ((V)("#d0a066")), ((V)("#a87a48")), ((V)("#b9ab96")), ((V)("#d8b886")));
CM_38 = Lit(ref _sh[36], _ln[36], ((V)("#d4a548")), ((V)("#e2b14a")), ((V)("#e2b14a")), ((V)("#e2b14a")), ((V)("#e2b14a")), ((V)("#a8743a")), ((V)("#c87a46")), ((V)("#d5dde2")), ((V)("#c9d3d8")), ((V)("#9aa3a8")), ((V)("#4a4a4e")), ((V)("#3e3e42")), ((V)("#3a3a3e")), ((V)("#c9cfd3")), ((V)("#c9cfd3")), ((V)("#a9b0b4")));
words_39 = Fn((V _arrowThis1238, int _argc1231, V n_1237, V _a1234, V _a1235, V _a1236, V[] _rest1232) => {
MC[] _mc1240 = _mc;
IC[] _ic1239 = _ic;
return InvokeC(InvokeC(InvokeC(InvokeC(n_1237, "toLowerCase", ref _mc1240[251]), "replace", ref _mc1240[252], NewRegExp(RX141, "[^a-z0-9\\-\u00e9 ]+", "g"), ((V)(" "))), "split", ref _mc1240[253], NewRegExp(RX140, "\\s+", "")), "filter", ref _mc1240[254], GV("Boolean", ref _ic1239[291]));
}, 1, "", true);
legs4_41 = Fn((V _arrowThis1253, int _argc1241, V x_1247, V z_1248, V h_1249, V col_1250, V[] _rest1242) => {
MC[] _mc1266 = _mc;
V r_1252 = default;
{ V _t1251 = (_argc1241 > 4 ? _rest1242[0] : V.Undef); if (_t1251.IsUndef) _t1251 = ((V)(3D));
r_1252 = _t1251; }
return InvokeC(Arr(Arr(((V)((-ToNum(x_1247)))), ((V)((-ToNum(z_1248))))), Arr(x_1247, ((V)((-ToNum(z_1248))))), Arr(((V)((-ToNum(x_1247)))), z_1248), Arr(x_1247, z_1248)), "map", ref _mc1266[255], Fn((V _arrowThis1265, int _argc1254, V _a1256, V _a1257, V _a1258, V _a1259, V[] _rest1255) => {
V a_1262 = default;
V b_1264 = default;
{ V _t1260 = ListOf(_a1256);
{ V _t1261 = GetIdx(_t1260, 0D);
a_1262 = _t1261; }
{ V _t1263 = GetIdx(_t1260, 1D);
b_1264 = _t1263; }
}
return Call(cyl_13, V.Undef, a_1262, ((V)(0D)), b_1264, r_1252, h_1249, col_1250, Lit(ref _sh[37], _ln[37], ((V)(8D))));
}, 1, "", true));
}, 5, "", true);
metalOf_42 = Fn((V _arrowThis1274, int _argc1267, V k_1273, V _a1270, V _a1271, V _a1272, V[] _rest1268) => {
return (SEqS(k_1273, "royal") ? GOLD_27 : (SEqS(k_1273, "candy") ? ((V)("#fff1a0")) : (SEqS(k_1273, "junk") ? ((V)("#9aa1a6")) : (SEqS(k_1273, "mod") ? DK_31 : CH_28))));
}, 1, "", true);
holoBase_43 = Fn((V _arrowThis1284, int _argc1275, V o_1281, V y_1282, V r_1283, V _a1280, V[] _rest1276) => {
MC[] _mc1285 = _mc;
InvokeC(o_1281, "push", ref _mc1285[256], Call(cyl_13, V.Undef, ((V)(0D)), y_1282, ((V)(0D)), r_1283, ((V)(4D)), ((V)("#3a3c48")), Lit(ref _sh[38], _ln[38], ((V)(18D)))), Call(cyl_13, V.Undef, ((V)(0D)), Add(y_1282, ((V)(4D))), ((V)(0D)), ((V)((ToNum(r_1283) * 0.75))), ((V)(2D)), ((V)("#8fe8ff")), Call(em_34, V.Undef, Lit(ref _sh[39], _ln[39], ((V)(18D))))));
return default;
}, 3, "", true);
N_44 = NewObj(38).Put("sheet", Fn((V _arrowThis1293, int _argc1286, V S_1292, V _a1289, V _a1290, V _a1291, V[] _rest1287) => {
return Lit(ref _sh[48], _ln[48], ((V)(150D)), ((V)(8D)), ((V)("wall")), Fn((V _arrowThis1301, int _argc1294, V P_1300, V _a1297, V _a1298, V _a1299, V[] _rest1295) => {
return Arr(Call(slab_15, V.Undef, ((V)(0D)), ((V)(46D)), ((V)((-2D))), ((V)(150D)), ((V)(96D)), ((V)(2D)), ((V)("#f4efe4")), Lit(ref _sh[41], _ln[41], ((V)(2D)), ((V)(1D)), ((V)("fab")), Lit(ref _sh[40], _ln[40], ((V)(2D))))), Call(slab_15, V.Undef, ((V)((-30D))), ((V)(60D)), ((V)((-0.6))), ((V)(2D)), ((V)(70D)), ((V)(0.6)), ((V)("#d8cfbe")), Lit(ref _sh[42], _ln[42], ((V)(1D)), ((V)(1D)))), Call(slab_15, V.Undef, ((V)(34D)), ((V)(52D)), ((V)((-0.6))), ((V)(2D)), ((V)(80D)), ((V)(0.6)), ((V)("#d8cfbe")), Lit(ref _sh[43], _ln[43], ((V)(1D)), ((V)(1D)))), Call(ball_14, V.Undef, ((V)((-73D))), ((V)(139D)), ((V)(0D)), ((V)(2.6)), ((V)("#d9483b")), Lit(ref _sh[44], _ln[44], ((V)(3D)), ((V)(8D)))), Call(ball_14, V.Undef, ((V)(73D)), ((V)(139D)), ((V)(0D)), ((V)(2.6)), ((V)("#5b8fd0")), Lit(ref _sh[45], _ln[45], ((V)(3D)), ((V)(8D)))), Call(ball_14, V.Undef, ((V)((-73D))), ((V)(46D)), ((V)(0D)), ((V)(2.6)), ((V)("#f2c94c")), Lit(ref _sh[46], _ln[46], ((V)(3D)), ((V)(8D)))), Call(ball_14, V.Undef, ((V)(73D)), ((V)(46D)), ((V)(0D)), ((V)(2.6)), ((V)("#6aa65a")), Lit(ref _sh[47], _ln[47], ((V)(3D)), ((V)(8D)))));
}, 1, "build", true));
}, 1, "sheet", true)).Put("projDev", Fn((V _arrowThis1309, int _argc1302, V S_1308, V _a1305, V _a1306, V _a1307, V[] _rest1303) => {
return Lit(ref _sh[61], _ln[61], ((V)(60D)), ((V)(50D)), Fn((V _arrowThis1316, int _argc1310, V _a1312, V _a1313, V _a1314, V _a1315, V[] _rest1311) => {
IC[] _ic1317 = _ic;
return (SEqS(GetC(S_1308, "k", ref _ic1317[292]), "candy") ? Lit(ref _sh[49], _ln[49], ((V)(60D)), ((V)(60D)), ((V)("url(#gNeon)"))) : V.Null);
}, 0, "glow", true), Fn((V _arrowThis1325, int _argc1318, V P_1324, V _a1321, V _a1322, V _a1323, V[] _rest1319) => {
MC[] _mc1330 = _mc;
IC[] _ic1329 = _ic;
V k_1326 = default;
V o_1327 = default;
V c_1328 = default;
k_1326 = GetC(S_1308, "k", ref _ic1329[293]);
o_1327 = Arr();
if (SEqS(k_1326, "junk")) {
InvokeSpread(o_1327, "push", new ArrBuilder().Spread(Call(legs4_41, V.Undef, ((V)(16D)), ((V)(14D)), ((V)(34D)), ((V)("#9a7550")), ((V)(2.6)))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(34D)), ((V)(0D)), ((V)(44D)), ((V)(4D)), ((V)(38D)), ((V)("#b08a5e")), Lit(ref _sh[50], _ln[50], ((V)(2D))))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(38D)), ((V)(2D)), ((V)(40D)), ((V)(10D)), ((V)(30D)), ((V)("#3a3a3e")), Lit(ref _sh[51], _ln[51], ((V)(2D))))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(17.4)), ((V)(22D)), ((V)(3D)), ((V)(1D)), ((V)("#1d1d20")), Lit(ref _sh[52], _ln[52], ((V)(0.5))))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(48D)), ((V)(0D)), ((V)(30D)), ((V)(18D)), ((V)(26D)), ((V)("#d6d0c4")), Lit(ref _sh[53], _ln[53], ((V)(4D))))).Add(Call(disc_18, V.Undef, ((V)((-4D))), ((V)(57D)), ((V)(13D)), ((V)(7D)), ((V)(4D)), ((V)("#2c2d31")))).Add(Call(disc_18, V.Undef, ((V)((-4D))), ((V)(57D)), ((V)(17D)), ((V)(4.6)), ((V)(0.8)), ((V)("#8fd0ff")), Call(em_34, V.Undef))).V);
return o_1327;
}
if (SEqS(k_1326, "candy")) {
Call(holoBase_43, V.Undef, o_1327, ((V)(0D)), ((V)(24D)));
InvokeC(o_1327, "push", ref _mc1330[257], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(10D)), ((V)(70D)), ((V)("#8fe8ff")), Call(em_34, V.Undef, Lit(ref _sh[54], _ln[54], Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.4))), Arr(((V)(70D)), ((V)(0D)), ((V)(2.2)))), ((V)(0.28))))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(50D)), ((V)(0D)), ((V)(10D)), ((V)("#c9f4ff")), Call(em_34, V.Undef, Lit(ref _sh[55], _ln[55], ((V)(0.7))))), Call(ball_14, V.Undef, ((V)((-14D))), ((V)(66D)), ((V)(6D)), ((V)(4D)), ((V)("#ffd66b")), Call(em_34, V.Undef)), Call(ball_14, V.Undef, ((V)(14D)), ((V)(60D)), ((V)((-4D))), ((V)(3D)), ((V)("#a6f06a")), Call(em_34, V.Undef)));
return o_1327;
}
c_1328 = (SEqS(k_1326, "royal") ? ((V)("#2c2d31")) : (SEqS(k_1326, "mod") ? ((V)("#f1eee8")) : GetC(P_1324, "a", ref _ic1329[294])));
if (!SEqS(k_1326, "cot")) {
InvokeC(o_1327, "push", ref _mc1330[258], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(52D)), ((V)((-4D))), ((V)(2.4)), ((V)(40D)), Call(metalOf_42, V.Undef, k_1326), Lit(ref _sh[56], _ln[56], ((V)(8D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(90D)), ((V)((-4D))), ((V)(24D)), ((V)(4D)), ((V)(14D)), Call(metalOf_42, V.Undef, k_1326), Lit(ref _sh[57], _ln[57], ((V)(2D)))));
}
InvokeC(o_1327, "push", ref _mc1330[259], Call(box_11, V.Undef, ((V)(0D)), ((V)((SEqS(k_1326, "cot") ? 0D : 28D))), ((V)(0D)), ((V)(50D)), ((V)(22D)), ((V)(42D)), c_1328, Lit(ref _sh[58], _ln[58], ((V)(8D)), ((V)(3D)))), Call(disc_18, V.Undef, ((V)((-10D))), ((V)(((SEqS(k_1326, "cot") ? 0D : 28D) + 11D))), ((V)(21D)), ((V)(8D)), ((V)(4D)), ((V)("#2c2d31"))), Call(disc_18, V.Undef, ((V)((-10D))), ((V)(((SEqS(k_1326, "cot") ? 0D : 28D) + 11D))), ((V)(25D)), ((V)(5D)), ((V)(0.8)), ((V)("#8fd0ff")), Call(em_34, V.Undef)), Call(box_11, V.Undef, ((V)(14D)), ((V)(((SEqS(k_1326, "cot") ? 0D : 28D) + 22D))), ((V)(4D)), ((V)(12D)), ((V)(1.2)), ((V)(10D)), Call(shade_23, V.Undef, c_1328, ((V)(0.85))), Lit(ref _sh[59], _ln[59], ((V)(2D)))));
if (SEqS(k_1326, "royal")) {
InvokeC(o_1327, "push", ref _mc1330[260], Call(disc_18, V.Undef, ((V)(14D)), ((V)(39D)), ((V)(21D)), ((V)(7D)), ((V)(4D)), ((V)("#2c2d31"))), Call(disc_18, V.Undef, ((V)(14D)), ((V)(39D)), ((V)(25D)), ((V)(4.6)), ((V)(0.8)), ((V)("#8fd0ff")), Call(em_34, V.Undef)), Call(box_11, V.Undef, ((V)(0D)), ((V)(28D)), ((V)(0D)), ((V)(52D)), ((V)(2D)), ((V)(44D)), GOLD_27, Lit(ref _sh[60], _ln[60], ((V)(8D)))));
}
return o_1327;
return default;
}, 1, "build", true));
}, 1, "projDev", true)).Put("popcorn", Fn((V _arrowThis1338, int _argc1331, V S_1337, V _a1334, V _a1335, V _a1336, V[] _rest1332) => {
return Lit(ref _sh[77], _ln[77], ((V)(70D)), ((V)(54D)), Fn((V _arrowThis1345, int _argc1339, V _a1341, V _a1342, V _a1343, V _a1344, V[] _rest1340) => {
IC[] _ic1346 = _ic;
return (SEqS(GetC(S_1337, "k", ref _ic1346[295]), "junk") ? V.Null : Lit(ref _sh[62], _ln[62], ((V)(80D)), ((V)(50D))));
}, 0, "glow", true), Fn((V _arrowThis1354, int _argc1347, V P_1353, V _a1350, V _a1351, V _a1352, V[] _rest1348) => {
MC[] _mc1361 = _mc;
IC[] _ic1360 = _ic;
V k_1355 = default;
V o_1356 = default;
V r_1357 = default;
V trim_1358 = default;
double y0_1359 = 0;
k_1355 = GetC(S_1337, "k", ref _ic1360[296]);
o_1356 = Arr();
if (SEqS(k_1355, "junk")) {
InvokeSpread(o_1356, "push", new ArrBuilder().Spread(Call(legs4_41, V.Undef, ((V)(13D)), ((V)(13D)), ((V)(38D)), ((V)("#8a8f94")), ((V)(2.4)))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(38D)), ((V)(0D)), ((V)(20D)), ((V)(3D)), ((V)("#9aa1a6")), Lit(ref _sh[63], _ln[63], ((V)(14D))))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(41D)), ((V)(0D)), ((V)(48D)), ((V)(26D)), ((V)(34D)), ((V)("#efe9dc")), Lit(ref _sh[64], _ln[64], ((V)(4D))))).Add(Call(slab_15, V.Undef, ((V)((-4D))), ((V)(45D)), ((V)(17.4)), ((V)(30D)), ((V)(18D)), ((V)(1D)), ((V)("#3a3a3e")), Lit(ref _sh[65], _ln[65], ((V)(2D))))).Add(Call(box_11, V.Undef, ((V)(16D)), ((V)(48D)), ((V)(17.6)), ((V)(6D)), ((V)(14D)), ((V)(1D)), ((V)("#c9c2b2")), Lit(ref _sh[66], _ln[66], ((V)(1D))))).Add(Call(ball_14, V.Undef, ((V)((-4D))), ((V)(46D)), ((V)(18.4)), ((V)(5D)), ((V)("#f4e2b8")), Lit(ref _sh[67], _ln[67], ((V)(0.7)), ((V)(3D)), ((V)(8D))))).V);
return o_1356;
}
r_1357 = (SEqS(k_1355, "royal") ? ((V)("#7f2030")) : (SEqS(k_1355, "candy") ? ((V)("#bfe4ff")) : (SEqS(k_1355, "mod") ? ((V)("#d9483b")) : GetC(P_1353, "a", ref _ic1360[297]))));
trim_1358 = (SEqS(k_1355, "royal") ? GOLD_27 : ((V)((SEqS(k_1355, "candy") ? "#fff1a0" : "#f2c94c"))));
InvokeC(o_1356, "push", ref _mc1361[261], Call(box_11, V.Undef, ((V)(0D)), ((V)((SEqS(k_1355, "cot") ? 0D : 10D))), ((V)(0D)), ((V)(56D)), ((V)(36D)), ((V)(40D)), r_1357, Lit(ref _sh[68], _ln[68], ((V)(4D)), ((V)(2D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(((SEqS(k_1355, "cot") ? 0D : 10D) + 36D))), ((V)(0D)), ((V)(58D)), ((V)(3D)), ((V)(42D)), trim_1358, Lit(ref _sh[69], _ln[69], ((V)(3D)))));
if (!SEqS(k_1355, "cot")) {
InvokeSpread(o_1356, "push", new ArrBuilder().Spread(InvokeC(Arr(Arr(((V)((-22D))), ((V)(16D))), Arr(((V)(22D)), ((V)(16D))), Arr(((V)((-22D))), ((V)((-16D)))), Arr(((V)(22D)), ((V)((-16D))))), "map", ref _mc1361[262], Fn((V _arrowThis1373, int _argc1362, V _a1364, V _a1365, V _a1366, V _a1367, V[] _rest1363) => {
V x_1370 = default;
V z_1372 = default;
{ V _t1368 = ListOf(_a1364);
{ V _t1369 = GetIdx(_t1368, 0D);
x_1370 = _t1369; }
{ V _t1371 = GetIdx(_t1368, 1D);
z_1372 = _t1371; }
}
return Call(cyl_13, V.Undef, x_1370, ((V)(0D)), z_1372, ((V)(5D)), ((V)(10D)), ((V)("#2c2d31")), Lit(ref _sh[70], _ln[70], ((V)(10D))));
}, 1, "", true))).V);
}
y0_1359 = ((SEqS(k_1355, "cot") ? 0D : 10D) + 39D);
PushC(o_1356, ref _mc1361[263], Call(box_11, V.Undef, ((V)(0D)), ((V)(y0_1359)), ((V)(0D)), ((V)(50D)), ((V)(40D)), ((V)(34D)), GL_32, Lit(ref _sh[71], _ln[71], ((V)(2D)), ((V)(0.45)), ((V)("cer")))));
{
double i_1374 = 0;
i_1374 = 0D;
while (true) {
if (!((i_1374 < 16D))) break;
PushC(o_1356, ref _mc1361[264], Call(ball_14, V.Undef, ((V)(((-18D) + ((i_1374 % 6D) * 7D)))), ((V)((y0_1359 + (System.Math.Floor((i_1374 / 6D)) * 5D)))), ((V)(((-10D) + ((i_1374 * 7D) % 20D)))), ((V)(3.4)), ((V)((NumTruthy((i_1374 % 3D)) ? "#fff4d0" : "#f2d27a"))), Lit(ref _sh[72], _ln[72], ((V)(3D)), ((V)(8D)))));
i_1374++;
}
}
InvokeC(o_1356, "push", ref _mc1361[265], Call(box_11, V.Undef, ((V)(0D)), ((V)((y0_1359 + 40D))), ((V)(0D)), ((V)(56D)), ((V)(6D)), ((V)(40D)), r_1357, Lit(ref _sh[73], _ln[73], ((V)(5D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)((y0_1359 + 46D))), ((V)(0D)), ((V)(12D)), ((V)(6D)), trim_1358, Lit(ref _sh[74], _ln[74], ((V)(12D)), ((V)(6D)))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(((SEqS(k_1355, "cot") ? 0D : 10D) + 12D))), ((V)(20.4)), ((V)(40D)), ((V)(12D)), ((V)(0.8)), WH_30, Lit(ref _sh[75], _ln[75], ((V)(2D)))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(((SEqS(k_1355, "cot") ? 0D : 10D) + 15D))), ((V)(21D)), ((V)(30D)), ((V)(6D)), ((V)(0.6)), r_1357, Lit(ref _sh[76], _ln[76], ((V)(1D)))));
return o_1356;
return default;
}, 1, "build", true));
}, 1, "popcorn", true)).Put("icechest", Fn((V _arrowThis1383, int _argc1376, V S_1382, V _a1379, V _a1380, V _a1381, V[] _rest1377) => {
return Lit(ref _sh[84], _ln[84], ((V)(70D)), ((V)(44D)), Fn((V _arrowThis1391, int _argc1384, V P_1390, V _a1387, V _a1388, V _a1389, V[] _rest1385) => {
MC[] _mc1397 = _mc;
IC[] _ic1396 = _ic;
V k_1392 = default;
V c_1393 = default;
V l_1394 = default;
V o_1395 = default;
k_1392 = GetC(S_1382, "k", ref _ic1396[298]);
c_1393 = (SEqS(k_1392, "junk") ? ((V)("#f2efe6")) : GetC(P_1390, "a", ref _ic1396[299]));
l_1394 = (SEqS(k_1392, "junk") ? ((V)("#ebe6da")) : Call(shade_23, V.Undef, GetC(P_1390, "a", ref _ic1396[300]), ((V)(1.15))));
o_1395 = Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(66D)), ((V)(34D)), ((V)(40D)), c_1393, Lit(ref _sh[78], _ln[78], ((V)(5D)), (SEqS(k_1392, "junk") ? ((V)("cer")) : V.Undef))), Call(box_11, V.Undef, ((V)(0D)), ((V)(34D)), ((V)(0D)), ((V)(68D)), ((V)(7D)), ((V)(42D)), l_1394, Lit(ref _sh[79], _ln[79], ((V)(6D)))));
if (SEqS(k_1392, "junk")) {
InvokeC(o_1395, "push", ref _mc1397[266], Call(box_11, V.Undef, ((V)(18D)), ((V)(41D)), ((V)(0D)), ((V)(20D)), ((V)(2D)), ((V)(16D)), ((V)("#9fd2f2")), Lit(ref _sh[80], _ln[80], ((V)(3D)))), Call(patch_45, V.Undef, ((V)((-16D))), ((V)(14D)), ((V)(20.6)), ((V)(16D)), ((V)(8D)), ((V)("#c9c2b2"))));
} else {
InvokeC(o_1395, "push", ref _mc1397[267], Call(slabX_16, V.Undef, ((V)(0D)), ((V)(42D)), ((V)(0D)), ((V)(40D)), ((V)(4D)), ((V)(4D)), ((V)("#3a3a3e")), Lit(ref _sh[81], _ln[81], ((V)(2D)))), Call(cyl_13, V.Undef, ((V)((-26D))), ((V)(41D)), ((V)(0D)), ((V)(2D)), ((V)(4D)), ((V)("#3a3a3e")), Lit(ref _sh[82], _ln[82], ((V)(6D)))), Call(cyl_13, V.Undef, ((V)(26D)), ((V)(41D)), ((V)(0D)), ((V)(2D)), ((V)(4D)), ((V)("#3a3a3e")), Lit(ref _sh[83], _ln[83], ((V)(6D)))));
}
return o_1395;
return default;
}, 1, "build", true));
}, 1, "icechest", true)).Put("minifridge", Fn((V _arrowThis1405, int _argc1398, V S_1404, V _a1401, V _a1402, V _a1403, V[] _rest1399) => {
return Lit(ref _sh[94], _ln[94], ((V)(56D)), ((V)(50D)), Fn((V _arrowThis1412, int _argc1406, V _a1408, V _a1409, V _a1410, V _a1411, V[] _rest1407) => {
IC[] _ic1413 = _ic;
return (Truthy(GetC(S_1404, "glass", ref _ic1413[301])) ? Lit(ref _sh[85], _ln[85], ((V)(30D)), ((V)(40D)), ((V)("url(#gNeon)"))) : V.Null);
}, 0, "glow", true), Fn((V _arrowThis1421, int _argc1414, V P_1420, V _a1417, V _a1418, V _a1419, V[] _rest1415) => {
MC[] _mc1428 = _mc;
IC[] _ic1425 = _ic;
V k_1422 = default;
V c_1423 = default;
V o_1424 = default;
k_1422 = GetC(S_1404, "k", ref _ic1425[302]);
c_1423 = (SEqS(k_1422, "junk") ? ((V)("#d8d2c6")) : (SEqS(k_1422, "royal") ? ((V)("#2c2d31")) : GetC(P_1420, "a", ref _ic1425[303])));
o_1424 = Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(54D)), ((V)(70D)), ((V)(46D)), c_1423, Lit(ref _sh[86], _ln[86], ((V)(6D)), ((V)(2D)))));
if (Truthy(((GetC(S_1404, "glass", ref _ic1425[304]) is var _t1426 && Truthy(_t1426) ? _t1426 : (SEqS(k_1422, "royal") ? V.True : V.False)) is var _t1427 && Truthy(_t1427) ? _t1427 : (SEqS(k_1422, "candy") ? V.True : V.False)))) {
PushC(o_1424, ref _mc1428[268], Call(slab_15, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(23.4)), ((V)(44D)), ((V)(56D)), ((V)(1D)), ((V)("#c9eef8")), Lit(ref _sh[87], _ln[87], ((V)(3D)), ((V)(0.75)))));
InvokeC(Arr(((V)(16D)), ((V)(32D)), ((V)(48D))), "forEach", ref _mc1428[271], Fn((V _arrowThis1437, int _argc1429, V y_1435, V i_1436, V _a1433, V _a1434, V[] _rest1430) => {
MC[] _mc1448 = _mc;
return InvokeC(Arr(((V)((-14D))), ((V)((-4D))), ((V)(6D)), ((V)(16D))), "forEach", ref _mc1448[270], Fn((V _arrowThis1446, int _argc1438, V x_1444, V j_1445, V _a1442, V _a1443, V[] _rest1439) => {
MC[] _mc1447 = _mc;
return PushC(o_1424, ref _mc1447[269], Call(cyl_13, V.Undef, x_1444, ((V)((ToNum(y_1435) - 4D))), ((V)(18D)), ((V)(3.2)), ((V)(9D)), GetIdx(NE_26, (ToNum(Add(i_1436, j_1445)) % 6D)), Lit(ref _sh[88], _ln[88], ((V)(8D)))));
}, 2, "", true));
}, 2, "", true));
PushC(o_1424, ref _mc1428[272], Call(slab_15, V.Undef, ((V)(0D)), ((V)(64D)), ((V)(23.8)), ((V)(44D)), ((V)(4D)), ((V)(0.8)), (SEqS(k_1422, "royal") ? GOLD_27 : ((V)("#d9483b"))), Lit(ref _sh[89], _ln[89], ((V)(1D)))));
} else {
InvokeC(o_1424, "push", ref _mc1428[273], Call(slab_15, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(23.6)), ((V)(50D)), ((V)(62D)), ((V)(1.2)), Call(shade_23, V.Undef, c_1423, ((V)(1.06))), Lit(ref _sh[90], _ln[90], ((V)(4D)))), Call(box_11, V.Undef, ((V)(20D)), ((V)(26D)), ((V)(25D)), ((V)(3D)), ((V)(18D)), ((V)(3D)), CH_28, Lit(ref _sh[91], _ln[91], ((V)(1.5)))));
if (SEqS(k_1422, "junk")) {
InvokeC(o_1424, "push", ref _mc1428[274], Call(box_11, V.Undef, ((V)((-8D))), ((V)(40D)), ((V)(24.4)), ((V)(12D)), ((V)(10D)), ((V)(1D)), ((V)("#a0603a")), Lit(ref _sh[92], _ln[92], ((V)(4D)), ((V)(0.5)))), Call(ball_14, V.Undef, ((V)((-16D))), ((V)(54D)), ((V)(24.6)), ((V)(4D)), ((V)("#e2554a")), Lit(ref _sh[93], _ln[93], ((V)(0.3)), ((V)(3D)))));
}
}
return o_1424;
return default;
}, 1, "build", true));
}, 1, "minifridge", true)).Put("tray", Fn((V _arrowThis1456, int _argc1449, V S_1455, V _a1452, V _a1453, V _a1454, V[] _rest1450) => {
return Lit(ref _sh[106], _ln[106], ((V)(52D)), ((V)(40D)), Fn((V _arrowThis1464, int _argc1457, V P_1463, V _a1460, V _a1461, V _a1462, V[] _rest1458) => {
MC[] _mc1477 = _mc;
IC[] _ic1467 = _ic;
V k_1465 = default;
V o_1466 = default;
k_1465 = GetC(S_1455, "k", ref _ic1467[305]);
o_1466 = Arr();
if (SEqS(k_1465, "junk")) {
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1477[276], Fn((V _arrowThis1475, int _argc1468, V s_1474, V _a1471, V _a1472, V _a1473, V[] _rest1469) => {
MC[] _mc1476 = _mc;
InvokeC(o_1466, "push", ref _mc1476[275], Call(prism_21, V.Undef, ((V)(((ToNum(s_1474) * 18D) - 1D))), ((V)(((ToNum(s_1474) * 18D) + 1D))), Arr(Arr(((V)((-14D))), ((V)(0D))), Arr(((V)((-12D))), ((V)(0D))), Arr(((V)(12D)), ((V)(40D))), Arr(((V)(14D)), ((V)(40D)))), ((V)("#9aa1a6"))), Call(prism_21, V.Undef, ((V)(((ToNum(s_1474) * 18D) - 1D))), ((V)(((ToNum(s_1474) * 18D) + 1D))), Arr(Arr(((V)(12D)), ((V)(0D))), Arr(((V)(14D)), ((V)(0D))), Arr(((V)((-12D))), ((V)(40D))), Arr(((V)((-14D))), ((V)(40D)))), ((V)("#9aa1a6"))));
return default;
}, 1, "", true));
InvokeC(o_1466, "push", ref _mc1477[277], Call(box_11, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(0D)), ((V)(50D)), ((V)(3D)), ((V)(36D)), ((V)("#d9483b")), Lit(ref _sh[95], _ln[95], ((V)(3D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(43D)), ((V)(0D)), ((V)(36D)), ((V)(1D)), ((V)(24D)), ((V)("#e8d79a")), Lit(ref _sh[96], _ln[96], ((V)(2D)))), Call(ball_14, V.Undef, ((V)(8D)), ((V)(43D)), ((V)(2D)), ((V)(5D)), ((V)("#c49a62")), Lit(ref _sh[97], _ln[97], ((V)(0.5)), ((V)(3D)), ((V)(8D)))));
return o_1466;
}
if (SEqS(k_1465, "cot")) {
Invoke(o_1466, "push", Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(52D)), ((V)(3D)), ((V)(30D)), GetC(P_1463, "w", ref _ic1467[306]), Lit(ref _sh[98], _ln[98], ((V)(3D)))), Call(box_11, V.Undef, ((V)((-24D))), ((V)(3D)), ((V)(0D)), ((V)(3D)), ((V)(6D)), ((V)(30D)), GetC(P_1463, "wD", ref _ic1467[307])), Call(box_11, V.Undef, ((V)(24D)), ((V)(3D)), ((V)(0D)), ((V)(3D)), ((V)(6D)), ((V)(30D)), GetC(P_1463, "wD", ref _ic1467[308])), Call(cyl_13, V.Undef, ((V)((-8D))), ((V)(3D)), ((V)(0D)), ((V)(5D)), ((V)(8D)), CR_29, Lit(ref _sh[99], _ln[99], ((V)(10D)))), Call(box_11, V.Undef, ((V)(12D)), ((V)(3D)), ((V)(2D)), ((V)(14D)), ((V)(2D)), ((V)(12D)), ((V)("#e3946a")), Lit(ref _sh[100], _ln[100], ((V)(1D)))));
return o_1466;
}
InvokeC(o_1466, "push", ref _mc1477[278], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(50D)), ((V)(3D)), ((V)(34D)), (SEqS(k_1465, "candy") ? ((V)("#bfe4ff")) : GetC(P_1463, "w", ref _ic1467[309])), Lit(ref _sh[101], _ln[101], ((V)(6D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(50D)), ((V)(4D)), ((V)(34D)), (SEqS(k_1465, "royal") ? GOLD_27 : Call(shade_23, V.Undef, GetC(P_1463, "w", ref _ic1467[310]), ((V)(0.85)))), Lit(ref _sh[102], _ln[102], ((V)(6D)), Arr(Arr(((V)(3D)), ((V)(0D))), Arr(((V)(7D)), ((V)(0D)))))), Call(cyl_13, V.Undef, ((V)((-10D))), ((V)(3D)), ((V)(0D)), ((V)(5D)), ((V)(10D)), (SEqS(k_1465, "candy") ? ((V)("#ffd66b")) : CR_29), Lit(ref _sh[103], _ln[103], ((V)(10D)))), Call(cyl_13, V.Undef, ((V)(10D)), ((V)(3D)), ((V)(4D)), ((V)(4D)), ((V)(12D)), ((V)("#a6d8ff")), Lit(ref _sh[104], _ln[104], ((V)(10D)), ((V)(0.8)))));
if (SEqS(k_1465, "candy")) {
PushC(o_1466, ref _mc1477[279], Call(ball_14, V.Undef, ((V)(0D)), ((V)((-14D))), ((V)(0D)), ((V)(8D)), ((V)("#8fe8ff")), Call(em_34, V.Undef, Lit(ref _sh[105], _ln[105], ((V)(0.4)), ((V)(0.5))))));
}
return o_1466;
return default;
}, 1, "build", true));
}, 1, "tray", true)).Put("bistro", Fn((V _arrowThis1485, int _argc1478, V S_1484, V _a1481, V _a1482, V _a1483, V[] _rest1479) => {
return Lit(ref _sh[115], _ln[115], ((V)(50D)), ((V)(50D)), ((V)(1D)), Fn((V _arrowThis1492, int _argc1486, V _a1488, V _a1489, V _a1490, V _a1491, V[] _rest1487) => {
IC[] _ic1493 = _ic;
return (SEqS(GetC(S_1484, "k", ref _ic1493[311]), "candy") ? Lit(ref _sh[107], _ln[107], ((V)(40D)), ((V)(40D)), ((V)("url(#gNeon)"))) : V.Null);
}, 0, "glow", true), Fn((V _arrowThis1501, int _argc1494, V P_1500, V _a1497, V _a1498, V _a1499, V[] _rest1495) => {
MC[] _mc1508 = _mc;
IC[] _ic1507 = _ic;
V k_1502 = default;
V top_1503 = default;
V m_1504 = default;
double h_1505 = 0;
V o_1506 = default;
k_1502 = GetC(S_1484, "k", ref _ic1507[312]);
top_1503 = (SEqS(k_1502, "candy") ? ((V)("#bfe4ff")) : (SEqS(k_1502, "royal") ? GetC(P_1500, "a", ref _ic1507[313]) : (SEqS(k_1502, "mod") ? GetC(P_1500, "a", ref _ic1507[314]) : GetC(P_1500, "w", ref _ic1507[315]))));
m_1504 = Call(metalOf_42, V.Undef, k_1502);
h_1505 = (Truthy(GetC(S_1484, "tall", ref _ic1507[316])) ? 78D : 48D);
o_1506 = Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(18D)), ((V)(3D)), m_1504, Lit(ref _sh[108], _ln[108], ((V)(16D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(3D)), ((V)((h_1505 - 6D))), m_1504, Lit(ref _sh[109], _ln[109], ((V)(8D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)((h_1505 - 3D))), ((V)(0D)), ((V)(24D)), ((V)(4D)), top_1503, Lit(ref _sh[110], _ln[110], ((V)(18D)), (Truthy(InvokeC(NewRegExp(RX142, "marble|stone", ""), "test", ref _mc1508[280], GetC(S_1484, "nm", ref _ic1507[317]))) ? ((V)("cer")) : V.Undef))));
if (SEqS(k_1502, "royal")) {
InvokeC(o_1506, "push", ref _mc1508[281], Call(cyl_13, V.Undef, ((V)(0D)), ((V)((h_1505 - 4D))), ((V)(0D)), ((V)(25D)), ((V)(1.4)), GOLD_27, Lit(ref _sh[111], _ln[111], ((V)(18D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)((h_1505 * 0.45))), ((V)(0D)), ((V)(5D)), ((V)(10D)), GOLD_27, Lit(ref _sh[112], _ln[112], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(5D)), ((V)(0D)), ((V)(1.2))), Arr(((V)(10D)), ((V)(0D)), ((V)(0.6)))))));
}
if (SEqS(k_1502, "candy")) {
PushC(o_1506, ref _mc1508[282], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(10D)), ((V)((h_1505 - 12D))), ((V)("#8fe8ff")), Call(em_34, V.Undef, Lit(ref _sh[113], _ln[113], ((V)(0.35))))));
}
PushC(o_1506, ref _mc1508[283], Call(cyl_13, V.Undef, ((V)((-6D))), ((V)((h_1505 + 1D))), ((V)(3D)), ((V)(3.4)), ((V)(9D)), (SEqS(k_1502, "royal") ? GOLD_27 : ((V)("#a6d8ff"))), Lit(ref _sh[114], _ln[114], ((V)(10D)), ((V)(0.85)))));
return o_1506;
return default;
}, 1, "build", true));
}, 1, "bistro", true)).Put("petbed", Fn((V _arrowThis1516, int _argc1509, V S_1515, V _a1512, V _a1513, V _a1514, V[] _rest1510) => {
return Lit(ref _sh[124], _ln[124], ((V)(70D)), ((V)(60D)), ((V)(1D)), Fn((V _arrowThis1524, int _argc1517, V P_1523, V _a1520, V _a1521, V _a1522, V[] _rest1518) => {
MC[] _mc1529 = _mc;
IC[] _ic1528 = _ic;
V k_1525 = default;
V a_1526 = default;
V o_1527 = default;
k_1525 = GetC(S_1515, "k", ref _ic1528[318]);
a_1526 = GetC(P_1523, "a", ref _ic1528[319]);
o_1527 = Arr();
if (SEqS(k_1525, "junk")) {
if (Truthy(InvokeC(NewRegExp(RX143, "box", ""), "test", ref _mc1529[284], GetC(S_1515, "nm", ref _ic1528[320])))) {
return InvokeC(InvokeC(InvokeC(N_44, "cardbox", ref _mc1529[285], S_1515), "build", ref _mc1529[286], P_1523), "concat", ref _mc1529[287], Arr(Call(cush_12, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(0D)), ((V)(40D)), ((V)(6D)), ((V)(28D)), ((V)("#e8dcc0")))));
}
InvokeC(o_1527, "push", ref _mc1529[288], Call(cush_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(60D)), ((V)(7D)), ((V)(46D)), a_1526), Call(cush_12, V.Undef, ((V)((-6D))), ((V)(7D)), ((V)((-2D))), ((V)(46D)), ((V)(6D)), ((V)(30D)), Call(shade_23, V.Undef, a_1526, ((V)(1.1)))), Call(cush_12, V.Undef, ((V)(4D)), ((V)(13D)), ((V)((-4D))), ((V)(30D)), ((V)(5D)), ((V)(20D)), Call(shade_23, V.Undef, a_1526, ((V)(0.95)))));
return o_1527;
}
if (SEqS(k_1525, "cot")) {
PushC(o_1527, ref _mc1529[289], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(34D)), ((V)(18D)), GetC(P_1523, "w", ref _ic1528[321]), Lit(ref _sh[116], _ln[116], ((V)(28D)), ((V)(20D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(18D)), ((V)(0D)), ((V)(1D)))), ((V)("wood")))));
}
InvokeC(o_1527, "push", ref _mc1529[290], Call(arcW_17, V.Undef, ((V)(0D)), ((V)((SEqS(k_1525, "cot") ? 8D : 0D))), ((V)(0D)), ((V)(32D)), ((V)(26D)), ((V)(12D)), ((V)(14D)), ((V)(0D)), ((V)((PI_33 * 2D))), (SEqS(k_1525, "cot") ? ((V)("#f4efe6")) : a_1526), Lit(ref _sh[117], _ln[117], ((V)(16D)), ((V)(1D)))), Call(cush_12, V.Undef, ((V)(0D)), ((V)((SEqS(k_1525, "cot") ? 8D : 0D))), ((V)(0D)), ((V)(44D)), ((V)(10D)), ((V)(34D)), Call(shade_23, V.Undef, a_1526, ((V)(1.12)))));
if (SEqS(k_1525, "cot")) {
{
double i_1530 = 0;
i_1530 = 0D;
while (true) {
if (!((i_1530 < 5D))) break;
PushC(o_1527, ref _mc1529[291], Call(ball_14, V.Undef, ((V)(((-12D) + (i_1530 * 6D)))), ((V)(18D)), ((V)(((-4D) + ((i_1530 % 2D) * 8D)))), ((V)(1.8)), ((V)("#d9483b")), Lit(ref _sh[118], _ln[118], ((V)(3D)), ((V)(6D)), ((V)(0.4)))));
i_1530++;
}
}
}
if (SEqS(k_1525, "royal")) {
InvokeC(Arr(Arr(((V)((-30D))), ((V)((-24D)))), Arr(((V)(30D)), ((V)((-24D)))), Arr(((V)((-30D))), ((V)(24D))), Arr(((V)(30D)), ((V)(24D)))), "forEach", ref _mc1529[293], Fn((V _arrowThis1543, int _argc1532, V _a1534, V _a1535, V _a1536, V _a1537, V[] _rest1533) => {
MC[] _mc1544 = _mc;
V x_1540 = default;
V z_1542 = default;
{ V _t1538 = ListOf(_a1534);
{ V _t1539 = GetIdx(_t1538, 0D);
x_1540 = _t1539; }
{ V _t1541 = GetIdx(_t1538, 1D);
z_1542 = _t1541; }
}
return PushC(o_1527, ref _mc1544[292], Call(cyl_13, V.Undef, x_1540, ((V)(0D)), z_1542, ((V)(2D)), ((V)(64D)), GOLD_27, Lit(ref _sh[119], _ln[119], ((V)(8D)))));
}, 1, "", true));
InvokeC(o_1527, "push", ref _mc1529[294], Call(box_11, V.Undef, ((V)(0D)), ((V)(64D)), ((V)(0D)), ((V)(66D)), ((V)(3D)), ((V)(54D)), GOLD_27, Lit(ref _sh[120], _ln[120], ((V)(3D)))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(40D)), ((V)((-24D))), ((V)(60D)), ((V)(24D)), ((V)(1D)), GetC(P_1523, "a", ref _ic1528[322]), Lit(ref _sh[121], _ln[121], ((V)(2D)), ((V)(1D)))));
}
if (SEqS(k_1525, "candy")) {
PushC(o_1527, ref _mc1529[295], Call(ball_14, V.Undef, ((V)(0D)), ((V)((-16D))), ((V)(0D)), ((V)(14D)), ((V)("#8fe8ff")), Call(em_34, V.Undef, Lit(ref _sh[122], _ln[122], ((V)(2D)), ((V)(0.3)), ((V)(0.35))))));
}
if (SEqS(k_1525, "mod")) {
PushC(o_1527, ref _mc1529[296], Call(ball_14, V.Undef, ((V)(10D)), ((V)(10D)), ((V)((-6D))), ((V)(6D)), GetC(P_1523, "b", ref _ic1528[323]), Lit(ref _sh[123], _ln[123], ((V)(4D)))));
}
return o_1527;
return default;
}, 1, "build", true));
}, 1, "petbed", true)).Put("cardbox", Fn((V _arrowThis1552, int _argc1545, V S_1551, V _a1548, V _a1549, V _a1550, V[] _rest1546) => {
return Lit(ref _sh[130], _ln[130], ((V)(60D)), ((V)(46D)), Fn((V _arrowThis1560, int _argc1553, V P_1559, V _a1556, V _a1557, V _a1558, V[] _rest1554) => {
return Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(56D)), ((V)(30D)), ((V)(42D)), ((V)("#c49a62")), Lit(ref _sh[125], _ln[125], ((V)(1D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(29.5)), ((V)(0D)), ((V)(50D)), ((V)(0.6)), ((V)(36D)), ((V)("#8a6a42")), Lit(ref _sh[126], _ln[126], ((V)(1D)))), Call(prism_21, V.Undef, ((V)((-28D))), ((V)((-27D))), Arr(Arr(((V)((-21D))), ((V)(30D))), Arr(((V)(21D)), ((V)(30D))), Arr(((V)(21D)), ((V)(40D))), Arr(((V)((-21D))), ((V)(34D)))), ((V)("#d2aa70"))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(21D)), ((V)(56D)), ((V)(6D)), ((V)(1D)), ((V)("#d2aa70")), Lit(ref _sh[127], _ln[127], ((V)(0D)), ((V)(0D)))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(21.4)), ((V)(56D)), ((V)(5D)), ((V)(0.6)), ((V)("#d8c8a0")), Lit(ref _sh[128], _ln[128], ((V)(0D)))), Call(box_11, V.Undef, ((V)(28D)), ((V)(30D)), ((V)(0D)), ((V)(1D)), ((V)(12D)), ((V)(40D)), ((V)("#d2aa70")), Lit(ref _sh[129], _ln[129], ((V)(0D)))));
}, 1, "build", true));
}, 1, "cardbox", true)).Put("crate", Fn((V _arrowThis1568, int _argc1561, V S_1567, V _a1564, V _a1565, V _a1566, V[] _rest1562) => {
return Lit(ref _sh[136], _ln[136], ((V)(46D)), ((V)(46D)), Fn((V _arrowThis1576, int _argc1569, V P_1575, V _a1572, V _a1573, V _a1574, V[] _rest1570) => {
MC[] _mc1580 = _mc;
IC[] _ic1579 = _ic;
V c_1577 = default;
V o_1578 = default;
c_1577 = (SEqS(GetC(S_1567, "k", ref _ic1579[326]), "junk") ? ((V)((Truthy(InvokeC(NewRegExp(RX144, "red", ""), "test", ref _mc1580[297], GetC(S_1567, "nm", ref _ic1579[324]))) ? "#d9483b" : "#3f7fbf"))) : GetC(P_1575, "a", ref _ic1579[325]));
o_1578 = Arr();
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1580[299], Fn((V _arrowThis1588, int _argc1581, V s_1587, V _a1584, V _a1585, V _a1586, V[] _rest1582) => {
MC[] _mc1589 = _mc;
InvokeC(o_1578, "push", ref _mc1589[298], Call(box_11, V.Undef, ((V)((ToNum(s_1587) * 20D))), ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(40D)), ((V)(42D)), c_1577, Lit(ref _sh[131], _ln[131], ((V)(1D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((ToNum(s_1587) * 20D))), ((V)(42D)), ((V)(40D)), ((V)(4D)), c_1577, Lit(ref _sh[132], _ln[132], ((V)(1D)))));
return default;
}, 1, "", true));
InvokeC(o_1578, "push", ref _mc1580[300], Call(box_11, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(0D)), ((V)(44D)), ((V)(4D)), ((V)(44D)), Call(shade_23, V.Undef, c_1577, ((V)(1.08))), Lit(ref _sh[133], _ln[133], ((V)(2D)))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(22.4)), ((V)(26D)), ((V)(6D)), ((V)(0.6)), Call(shade_23, V.Undef, c_1577, ((V)(0.6))), Lit(ref _sh[134], _ln[134], ((V)(3D)))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(22.4)), ((V)(26D)), ((V)(6D)), ((V)(0.6)), Call(shade_23, V.Undef, c_1577, ((V)(0.6))), Lit(ref _sh[135], _ln[135], ((V)(3D)))));
if (Truthy(InvokeC(NewRegExp(RX145, "neon|sticker", ""), "test", ref _mc1580[301], GetC(S_1567, "nm", ref _ic1579[327])))) {
InvokeC(o_1578, "push", ref _mc1580[302], Call(disc_18, V.Undef, ((V)((-8D))), ((V)(18D)), ((V)(22.6)), ((V)(4D)), ((V)(0.5)), GetI(NE_26, 0), Call(em_34, V.Undef)), Call(disc_18, V.Undef, ((V)(8D)), ((V)(28D)), ((V)(22.6)), ((V)(3D)), ((V)(0.5)), GetI(NE_26, 2), Call(em_34, V.Undef)));
}
return o_1578;
return default;
}, 1, "build", true));
}, 1, "crate", true)).Put("console", Fn((V _arrowThis1597, int _argc1590, V S_1596, V _a1593, V _a1594, V _a1595, V[] _rest1591) => {
return Lit(ref _sh[147], _ln[147], ((V)(150D)), ((V)(40D)), Fn((V _arrowThis1605, int _argc1598, V P_1604, V _a1601, V _a1602, V _a1603, V[] _rest1599) => {
MC[] _mc1620 = _mc;
IC[] _ic1610 = _ic;
V k_1606 = default;
V top_1607 = default;
V m_1608 = default;
V o_1609 = default;
k_1606 = GetC(S_1596, "k", ref _ic1610[328]);
top_1607 = (SEqS(k_1606, "mod") ? GL_32 : (SEqS(k_1606, "royal") ? GetC(P_1604, "w", ref _ic1610[329]) : (SEqS(k_1606, "candy") ? GetC(P_1604, "a", ref _ic1610[330]) : GetC(P_1604, "w", ref _ic1610[331]))));
m_1608 = Call(metalOf_42, V.Undef, k_1606);
o_1609 = Arr();
if (SEqS(k_1606, "junk")) {
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1620[304], Fn((V _arrowThis1618, int _argc1611, V s_1617, V _a1614, V _a1615, V _a1616, V[] _rest1612) => {
MC[] _mc1619 = _mc;
return PushC(o_1609, ref _mc1619[303], Call(prism_21, V.Undef, ((V)(((ToNum(s_1617) * 60D) - 2D))), ((V)(((ToNum(s_1617) * 60D) + 2D))), Arr(Arr(((V)((-16D))), ((V)(0D))), Arr(((V)((-12D))), ((V)(0D))), Arr(((V)(0D)), ((V)(56D))), Arr(((V)(12D)), ((V)(0D))), Arr(((V)(16D)), ((V)(0D))), Arr(((V)(2D)), ((V)(62D))), Arr(((V)((-2D))), ((V)(62D)))), ((V)("#c9a46a"))));
}, 1, "", true));
InvokeC(o_1609, "push", ref _mc1620[305], Call(box_11, V.Undef, ((V)(0D)), ((V)(60D)), ((V)(0D)), ((V)(150D)), ((V)(4D)), ((V)(36D)), ((V)("#d2b07a")), Lit(ref _sh[137], _ln[137], ((V)(1D)))), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D)), ((V)(120D)), ((V)(4D)), ((V)(4D)), ((V)("#b89058"))));
return o_1609;
}
if (SEqS(k_1606, "mod")) {
InvokeSpread(o_1609, "push", new ArrBuilder().Spread(Call(legs4_41, V.Undef, ((V)(68D)), ((V)(14D)), ((V)(62D)), m_1608, ((V)(1.6)))).Add(Call(slabX_16, V.Undef, ((V)(0D)), ((V)(10D)), ((V)((-14D))), ((V)(136D)), ((V)(2D)), ((V)(2D)), m_1608)).Add(Call(slabX_16, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(14D)), ((V)(136D)), ((V)(2D)), ((V)(2D)), m_1608)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(62D)), ((V)(0D)), ((V)(150D)), ((V)(2.4)), ((V)(38D)), top_1607, Lit(ref _sh[138], _ln[138], ((V)(2D)), ((V)(0.7))))).V);
return o_1609;
}
if (SEqS(k_1606, "candy")) {
InvokeC(o_1609, "push", ref _mc1620[306], Call(prismZ_22, V.Undef, ((V)((-16D))), ((V)(16D)), Arr(Arr(((V)((-70D))), ((V)(0D))), Arr(((V)((-40D))), ((V)(0D))), Arr(((V)(0D)), ((V)(44D))), Arr(((V)(40D)), ((V)(0D))), Arr(((V)(70D)), ((V)(0D))), Arr(((V)(74D)), ((V)(62D))), Arr(((V)((-74D))), ((V)(62D)))), ((V)("#c9d0d6")), Lit(ref _sh[139], _ln[139], ((V)("metal")))), Call(box_11, V.Undef, ((V)(0D)), ((V)(62D)), ((V)(0D)), ((V)(152D)), ((V)(4D)), ((V)(38D)), ((V)("#d5dde2")), Lit(ref _sh[140], _ln[140], ((V)(18D)))));
return o_1609;
}
PushC(o_1609, ref _mc1620[307], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(146D)), ((V)(58D)), ((V)(36D)), (SEqS(k_1606, "royal") ? GetC(P_1604, "w", ref _ic1610[332]) : GetC(P_1604, "w", ref _ic1610[333])), Lit(ref _sh[141], _ln[141], ((V)(3D)), ((V)(2D)))));
InvokeC(Arr(((V)((-48D))), ((V)(0D)), ((V)(48D))), "forEach", ref _mc1620[309], Fn((V _arrowThis1629, int _argc1621, V x_1627, V i_1628, V _a1625, V _a1626, V[] _rest1622) => {
MC[] _mc1631 = _mc;
IC[] _ic1630 = _ic;
return InvokeC(o_1609, "push", ref _mc1631[308], Call(slab_15, V.Undef, x_1627, ((V)(6D)), ((V)(18.4)), ((V)(44D)), ((V)(46D)), ((V)(1D)), (SEqS(k_1606, "cot") ? ((V)("#e6d2a8")) : Call(shade_23, V.Undef, GetC(P_1604, "w", ref _ic1630[334]), ((V)(1.08)))), Lit(ref _sh[142], _ln[142], ((V)(2D)), (SEqS(k_1606, "cot") ? ((V)("fab")) : V.Undef))), Call(ball_14, V.Undef, Add(x_1627, ((V)((SEqN(i_1628, 1D) ? 0D : 0D)))), ((V)(30D)), ((V)(19.5)), ((V)(2.2)), (SEqS(k_1606, "royal") ? GOLD_27 : ((V)("#3a3a3e"))), Lit(ref _sh[143], _ln[143], ((V)(3D)), ((V)(8D)))));
}, 2, "", true));
if (SEqS(k_1606, "royal")) {
InvokeSpread(o_1609, "push", new ArrBuilder().Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(58D)), ((V)(0D)), ((V)(150D)), ((V)(3D)), ((V)(38D)), GOLD_27, Lit(ref _sh[144], _ln[144], ((V)(3D))))).Spread(InvokeC(Arr(((V)((-66D))), ((V)(66D))), "map", ref _mc1620[310], Fn((V _arrowThis1639, int _argc1632, V x_1638, V _a1635, V _a1636, V _a1637, V[] _rest1633) => {
return Call(cyl_13, V.Undef, x_1638, ((V)((-6D))), ((V)(14D)), ((V)(3D)), ((V)(6D)), GOLD_27, Lit(ref _sh[145], _ln[145], ((V)(8D))));
}, 1, "", true))).V);
}
PushC(o_1609, ref _mc1620[311], Call(box_11, V.Undef, ((V)(0D)), ((V)(58D)), ((V)(0D)), ((V)(148D)), ((V)(3D)), ((V)(37D)), Call(shade_23, V.Undef, GetC(P_1604, "w", ref _ic1610[335]), ((V)(0.9))), Lit(ref _sh[146], _ln[146], ((V)(3D)))));
return o_1609;
return default;
}, 1, "build", true));
}, 1, "console", true)).Put("cattree", Fn((V _arrowThis1647, int _argc1640, V S_1646, V _a1643, V _a1644, V _a1645, V[] _rest1641) => {
return Lit(ref _sh[153], _ln[153], ((V)(70D)), ((V)(60D)), Fn((V _arrowThis1655, int _argc1648, V P_1654, V _a1651, V _a1652, V _a1653, V[] _rest1649) => {
MC[] _mc1675 = _mc;
IC[] _ic1659 = _ic;
V c_1656 = default;
V w_1657 = default;
V o_1658 = default;
c_1656 = GetC(P_1654, "a", ref _ic1659[336]);
w_1657 = ((V)("#e6d4b0"));
o_1658 = Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(66D)), ((V)(6D)), ((V)(56D)), c_1656, Lit(ref _sh[148], _ln[148], ((V)(6D)), ((V)(1D)))));
InvokeC(Arr(Arr(((V)((-18D))), ((V)(0D)), ((V)(70D))), Arr(((V)(16D)), ((V)((-8D))), ((V)(110D)))), "forEach", ref _mc1675[313], Fn((V _arrowThis1673, int _argc1660, V _a1662, V _a1663, V _a1664, V _a1665, V[] _rest1661) => {
MC[] _mc1674 = _mc;
V x_1668 = default;
V z_1670 = default;
V h_1672 = default;
{ V _t1666 = ListOf(_a1662);
{ V _t1667 = GetIdx(_t1666, 0D);
x_1668 = _t1667; }
{ V _t1669 = GetIdx(_t1666, 1D);
z_1670 = _t1669; }
{ V _t1671 = GetIdx(_t1666, 2D);
h_1672 = _t1671; }
}
return PushC(o_1658, ref _mc1674[312], Call(cyl_13, V.Undef, x_1668, ((V)(6D)), z_1670, ((V)(6D)), h_1672, w_1657, Lit(ref _sh[149], _ln[149], ((V)(12D)), ((V)("wood")))));
}, 1, "", true));
Invoke(o_1658, "push", Call(cush_12, V.Undef, ((V)((-18D))), ((V)(76D)), ((V)(0D)), ((V)(40D)), ((V)(6D)), ((V)(36D)), c_1656), Call(cush_12, V.Undef, ((V)(16D)), ((V)(116D)), ((V)((-8D))), ((V)(36D)), ((V)(6D)), ((V)(32D)), Call(shade_23, V.Undef, c_1656, ((V)(1.1)))), Call(box_11, V.Undef, ((V)((-18D))), ((V)(40D)), ((V)(14D)), ((V)(30D)), ((V)(22D)), ((V)(24D)), Call(shade_23, V.Undef, c_1656, ((V)(0.9))), Lit(ref _sh[150], _ln[150], ((V)(8D)), ((V)(1D)))), Call(disc_18, V.Undef, ((V)((-18D))), ((V)(50D)), ((V)(26.2)), ((V)(7D)), ((V)(0.6)), ((V)("#3a2a20"))), Call(ball_14, V.Undef, ((V)(28D)), ((V)(80D)), ((V)(6D)), ((V)(4D)), ((V)("#f2c94c")), Lit(ref _sh[151], _ln[151], ((V)(3D)))), Call(cyl_13, V.Undef, ((V)(28D)), ((V)(84D)), ((V)(6D)), ((V)(0.6)), ((V)(30D)), ((V)("#8a6a48")), Lit(ref _sh[152], _ln[152], ((V)(4D)))));
return o_1658;
return default;
}, 1, "build", true));
}, 1, "cattree", true)).Put("hearth", Fn((V _arrowThis1683, int _argc1676, V S_1682, V _a1679, V _a1680, V _a1681, V[] _rest1677) => {
return Lit(ref _sh[173], _ln[173], ((V)(130D)), ((V)(46D)), Fn((V _arrowThis1690, int _argc1684, V _a1686, V _a1687, V _a1688, V _a1689, V[] _rest1685) => {
return Lit(ref _sh[154], _ln[154], ((V)(30D)), ((V)(70D)));
}, 0, "glow", true), Fn((V _arrowThis1698, int _argc1691, V c_1697, V _a1694, V _a1695, V _a1696, V[] _rest1692) => {
MC[] _mc1700 = _mc;
IC[] _ic1699 = _ic;
return InvokeC(H_46, "fire", ref _mc1700[314], c_1697, GetC(S_1682, "_fl", ref _ic1699[337]), (SEqS(GetC(S_1682, "k", ref _ic1699[338]), "junk") ? V.True : V.False));
}, 1, "fx", true), Fn((V _arrowThis1708, int _argc1701, V P_1707, V _a1704, V _a1705, V _a1706, V[] _rest1702) => {
MC[] _mc1728 = _mc;
IC[] _ic1715 = _ic;
V k_1709 = default;
V o_1710 = default;
V FL_1711 = default;
V fl_1712 = default;
V br_1713 = default;
V mt_1714 = default;
k_1709 = GetC(S_1682, "k", ref _ic1715[339]);
o_1710 = Arr();
FL_1711 = SetC(S_1682, "_fl", Arr(), ref _ic1715[340]);
fl_1712 = Fn((V _arrowThis1726, int _argc1716, V x_1722, V y_1723, V z_1724, V s_1725, V[] _rest1717) => {
MC[] _mc1727 = _mc;
return PushC(FL_1711, ref _mc1727[315], Arr(x_1722, y_1723, z_1724, s_1725));
}, 4, "", true);
if (SEqS(k_1709, "mod")) {
InvokeC(o_1710, "push", ref _mc1728[316], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(80D)), ((V)(6D)), ((V)(50D)), ((V)("#3e4046")), Lit(ref _sh[155], _ln[155], ((V)(4D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(30D)), ((V)(46D)), ((V)("#2c2d31")), Lit(ref _sh[156], _ln[156], ((V)(18D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(30D)), ((V)(0D)), ((V)(1.05))), Arr(((V)(46D)), ((V)(0D)), ((V)(0.3)))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(52D)), ((V)(0D)), ((V)(7D)), ((V)(90D)), ((V)("#2c2d31")), Lit(ref _sh[157], _ln[157], ((V)(10D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(16D)), ((V)(34D)), ((V)(20D)), ((V)(14D)), ((V)("#1d1d20")), Lit(ref _sh[158], _ln[158], ((V)(10D)))));
Call(fl_1712, V.Undef, ((V)((-4D))), ((V)(13D)), ((V)(22D)), ((V)(0.9)));
Call(fl_1712, V.Undef, ((V)(7D)), ((V)(13D)), ((V)(21D)), ((V)(0.7)));
return o_1710;
}
if (SEqS(k_1709, "candy")) {
InvokeC(o_1710, "push", ref _mc1728[317], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(60D)), ((V)(8D)), ((V)(44D)), ((V)("#2a2630")), Lit(ref _sh[159], _ln[159], ((V)(4D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(20D)), ((V)(100D)), ((V)("#cfe8f2")), Lit(ref _sh[160], _ln[160], ((V)(16D)), ((V)(0.35)), ((V)("cer")))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(6D)), ((V)(70D)), ((V)("#8fe8ff")), Call(em_34, V.Undef, Lit(ref _sh[161], _ln[161], ((V)(0.4)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(70D)), ((V)(0D)), ((V)(2D))))))));
Call(fl_1712, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)(1.3)));
Call(fl_1712, V.Undef, ((V)((-6D))), ((V)(22D)), ((V)(4D)), ((V)(0.9)));
Call(fl_1712, V.Undef, ((V)(6D)), ((V)(30D)), ((V)((-2D))), ((V)(0.8)));
return o_1710;
}
br_1713 = ((V)((SEqS(k_1709, "junk") ? "#b8664a" : (SEqS(k_1709, "royal") ? "#f3ead6" : "#f4f1ea"))));
mt_1714 = ((V)((SEqS(k_1709, "royal") ? "#efebe5" : (SEqS(k_1709, "cot") ? "#3e3e42" : "#a87a58"))));
InvokeC(o_1710, "push", ref _mc1728[318], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(126D)), ((V)(96D)), ((V)(40D)), br_1713, Lit(ref _sh[162], _ln[162], ((V)(2D)), ((V)((SEqS(k_1709, "junk") ? "paint" : "cer"))))), Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(20.5)), ((V)(70D)), ((V)(56D)), ((V)(1D)), ((V)("#2c1c14")), Lit(ref _sh[163], _ln[163], ((V)(6D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(96D)), ((V)(2D)), ((V)(134D)), ((V)(6D)), ((V)(46D)), mt_1714, Lit(ref _sh[164], _ln[164], ((V)(2D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(10D)), ((V)(140D)), ((V)(6D)), ((V)(62D)), Call(shade_23, V.Undef, br_1713, ((V)(0.85))), Lit(ref _sh[165], _ln[165], ((V)(2D)))));
if (SEqS(k_1709, "junk")) {
{
double r_1729 = 0;
r_1729 = 0D;
while (true) {
if (!((r_1729 < 6D))) break;
PushC(o_1710, ref _mc1728[319], Call(slab_15, V.Undef, ((V)(0D)), ((V)((8D + (r_1729 * 15D)))), ((V)(20.2)), ((V)(126D)), ((V)(1D)), ((V)(0.4)), ((V)("#e6d0b8")), Lit(ref _sh[166], _ln[166], ((V)(0D)), ((V)(1D)))));
r_1729++;
}
}
InvokeC(o_1710, "push", ref _mc1728[320], Call(box_11, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(24D)), ((V)(30D)), ((V)(24D)), ((V)(10D)), ((V)("#d5dde2")), Lit(ref _sh[167], _ln[167], ((V)(3D)))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(29.2)), ((V)(22D)), ((V)(16D)), ((V)(0.6)), ((V)("#ff8a3a")), Call(em_34, V.Undef)), Call(ball_14, V.Undef, ((V)(30D)), ((V)(102D)), ((V)(4D)), ((V)(6D)), ((V)("#a9b0b4")), Lit(ref _sh[168], _ln[168], ((V)(3D)))));
} else {
if (SEqS(k_1709, "cot")) {
PushC(o_1710, ref _mc1728[321], Call(box_11, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(22D)), ((V)(64D)), ((V)(44D)), ((V)(2D)), ((V)("#2c2c30")), Lit(ref _sh[169], _ln[169], ((V)(8D)))));
}
InvokeC(o_1710, "push", ref _mc1728[322], Call(cyl_13, V.Undef, ((V)((-14D))), ((V)(4D)), ((V)(28D)), ((V)(4D)), ((V)(30D)), ((V)("#8a5a34")), Lit(ref _sh[170], _ln[170], ((V)(8D)), ((V)(0D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(30D)), ((V)(44D)), ((V)(7D)), ((V)(10D)), ((V)("#8a5a34")), Lit(ref _sh[171], _ln[171], ((V)(3D)))));
Call(fl_1712, V.Undef, ((V)((-8D))), ((V)(10D)), ((V)(30D)), ((V)(1D)));
Call(fl_1712, V.Undef, ((V)(8D)), ((V)(10D)), ((V)(29D)), ((V)(0.8)));
if (SEqS(k_1709, "royal")) {
InvokeSpread(o_1710, "push", new ArrBuilder().Spread(InvokeC(Arr(((V)((-50D))), ((V)(50D))), "map", ref _mc1728[323], Fn((V _arrowThis1738, int _argc1731, V x_1737, V _a1734, V _a1735, V _a1736, V[] _rest1732) => {
return Call(cyl_13, V.Undef, x_1737, ((V)(0D)), ((V)(21D)), ((V)(5D)), ((V)(96D)), GOLD_27, Lit(ref _sh[172], _ln[172], ((V)(10D))));
}, 1, "", true))).Add(Call(ball_14, V.Undef, ((V)(0D)), ((V)(102D)), ((V)(10D)), ((V)(7D)), GOLD_27)).V);
}
}
return o_1710;
return default;
}, 1, "build", true));
}, 1, "hearth", true)).Put("divider", Fn((V _arrowThis1746, int _argc1739, V S_1745, V _a1742, V _a1743, V _a1744, V[] _rest1740) => {
return Lit(ref _sh[187], _ln[187], ((V)(110D)), ((V)(20D)), Fn((V _arrowThis1754, int _argc1747, V P_1753, V _a1750, V _a1751, V _a1752, V[] _rest1748) => {
MC[] _mc1760 = _mc;
IC[] _ic1759 = _ic;
V k_1755 = default;
V o_1756 = default;
V m_1757 = default;
V fr_1758 = default;
k_1755 = GetC(S_1745, "k", ref _ic1759[341]);
o_1756 = Arr();
m_1757 = Call(metalOf_42, V.Undef, k_1755);
if (SEqS(k_1755, "junk")) {
PushC(o_1756, ref _mc1760[324], Call(slabX_16, V.Undef, ((V)(0D)), ((V)(150D)), ((V)(0D)), ((V)(112D)), ((V)(2.4)), ((V)(2.4)), ((V)("#9aa1a6")), Lit(ref _sh[174], _ln[174], ((V)(1D)))));
{
double i_1761 = 0;
i_1761 = 0D;
while (true) {
if (!((i_1761 < 6D))) break;
PushC(o_1756, ref _mc1760[325], Call(slab_15, V.Undef, ((V)(((-46D) + (i_1761 * 18D)))), ((V)(4D)), ((V)((((i_1761 % 2D) * 3D) - 1.5))), ((V)(20D)), ((V)(144D)), ((V)(1.2)), ((V)("#cfe8f2")), Lit(ref _sh[175], _ln[175], ((V)(2D)), ((V)(0.8)), ((V)(0D)))));
i_1761++;
}
}
PushC(o_1756, ref _mc1760[326], Call(slab_15, V.Undef, ((V)(30D)), ((V)(30D)), ((V)(3D)), ((V)(20D)), ((V)(40D)), ((V)(1.4)), ((V)("#b9ab92")), Lit(ref _sh[176], _ln[176], ((V)(6D)), ((V)(0.5)))));
return o_1756;
}
fr_1758 = ((V)((SEqS(k_1755, "royal") ? "#b8693f" : (SEqS(k_1755, "mod") ? "#c9d3d8" : (SEqS(k_1755, "candy") ? "#8fe8ff" : "#e6e6e2")))));
Invoke(o_1756, "push", Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(110D)), ((V)(4D)), ((V)(18D)), fr_1758, Lit(ref _sh[177], _ln[177], ((V)(2D)))), Call(box_11, V.Undef, ((V)((-54D))), ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(154D)), ((V)(6D)), fr_1758, Lit(ref _sh[178], _ln[178], ((V)(1D)))), Call(box_11, V.Undef, ((V)(54D)), ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(154D)), ((V)(6D)), fr_1758, Lit(ref _sh[179], _ln[179], ((V)(1D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(150D)), ((V)(0D)), ((V)(112D)), ((V)(4D)), ((V)(6D)), fr_1758, Lit(ref _sh[180], _ln[180], ((V)(1D)))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(104D)), ((V)(146D)), ((V)(1.4)), ((V)((SEqS(k_1755, "royal") ? "#f6efe0" : (SEqS(k_1755, "cot") ? "#e8eef0" : "#d8f0f8")))), Lit(ref _sh[181], _ln[181], ((V)(1D)), ((V)((SEqS(k_1755, "royal") ? 0.95 : 0.55))), ((V)(1D)))));
if (SEqS(k_1755, "royal")) {
InvokeC(Arr(((V)((-26D))), ((V)(0D)), ((V)(26D))), "forEach", ref _mc1760[328], Fn((V _arrowThis1770, int _argc1763, V x_1769, V _a1766, V _a1767, V _a1768, V[] _rest1764) => {
MC[] _mc1771 = _mc;
return PushC(o_1756, ref _mc1771[327], Call(box_11, V.Undef, x_1769, ((V)(4D)), ((V)(1.4)), ((V)(2D)), ((V)(146D)), ((V)(1.2)), ((V)("#b8693f")), Lit(ref _sh[182], _ln[182], ((V)(0D)))));
}, 1, "", true));
InvokeC(Arr(((V)(40D)), ((V)(80D)), ((V)(120D))), "forEach", ref _mc1760[330], Fn((V _arrowThis1779, int _argc1772, V y_1778, V _a1775, V _a1776, V _a1777, V[] _rest1773) => {
MC[] _mc1780 = _mc;
return PushC(o_1756, ref _mc1780[329], Call(slabX_16, V.Undef, ((V)(0D)), y_1778, ((V)(1.4)), ((V)(104D)), ((V)(2D)), ((V)(1.2)), ((V)("#b8693f")), Lit(ref _sh[183], _ln[183], ((V)(0D)))));
}, 1, "", true));
}
if ((SEqS(k_1755, "mod") || SEqS(k_1755, "candy"))) {
PushC(o_1756, ref _mc1760[331], Call(slab_15, V.Undef, ((V)((-30D))), ((V)(60D)), ((V)(1.2)), ((V)(4D)), ((V)(70D)), ((V)(0.4)), WH_30, Lit(ref _sh[184], _ln[184], ((V)(1D)), ((V)(0.6)), ((V)(1D)))));
}
if (SEqS(k_1755, "candy")) {
PushC(o_1756, ref _mc1760[332], Call(slab_15, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0.8)), ((V)(104D)), ((V)(146D)), ((V)(0.5)), ((V)("#8fe8ff")), Call(em_34, V.Undef, Lit(ref _sh[185], _ln[185], ((V)(1D)), ((V)(0.25)), ((V)(1D))))));
}
if (SEqS(k_1755, "cot")) {
PushC(o_1756, ref _mc1760[333], Call(box_11, V.Undef, ((V)(40D)), ((V)(60D)), ((V)(4D)), ((V)(3D)), ((V)(20D)), ((V)(3D)), m_1757, Lit(ref _sh[186], _ln[186], ((V)(1.5)))));
}
return o_1756;
return default;
}, 1, "build", true));
}, 1, "divider", true)).Put("onsen", Fn((V _arrowThis1788, int _argc1781, V S_1787, V _a1784, V _a1785, V _a1786, V[] _rest1782) => {
return Lit(ref _sh[198], _ln[198], ((V)(150D)), ((V)(110D)), Fn((V _arrowThis1796, int _argc1789, V P_1795, V _a1792, V _a1793, V _a1794, V[] _rest1790) => {
MC[] _mc1810 = _mc;
IC[] _ic1800 = _ic;
V k_1797 = default;
V wd_1798 = default;
V o_1799 = default;
k_1797 = GetC(S_1787, "k", ref _ic1800[342]);
wd_1798 = (SEqS(k_1797, "candy") ? ((V)("#ece8e2")) : GetC(P_1795, "w", ref _ic1800[343]));
o_1799 = Arr();
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1810[335], Fn((V _arrowThis1808, int _argc1801, V s_1807, V _a1804, V _a1805, V _a1806, V[] _rest1802) => {
MC[] _mc1809 = _mc;
InvokeC(o_1799, "push", ref _mc1809[334], Call(box_11, V.Undef, ((V)((ToNum(s_1807) * 71D))), ((V)(0D)), ((V)(0D)), ((V)(8D)), ((V)(54D)), ((V)(110D)), wd_1798, Lit(ref _sh[188], _ln[188], ((V)(1D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((ToNum(s_1807) * 51D))), ((V)(150D)), ((V)(54D)), ((V)(8D)), wd_1798, Lit(ref _sh[189], _ln[189], ((V)(1D)))));
return default;
}, 1, "", true));
InvokeC(o_1799, "push", ref _mc1810[336], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(136D)), ((V)(42D)), ((V)(96D)), wd_1798, Lit(ref _sh[190], _ln[190], ((V)(1D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(42D)), ((V)(0D)), ((V)(136D)), ((V)(6D)), ((V)(96D)), ((V)((SEqS(k_1797, "candy") ? "#7ad8ff" : "#9fd8ee"))), (SEqS(k_1797, "candy") ? Call(em_34, V.Undef, Lit(ref _sh[191], _ln[191], ((V)(1D)), ((V)(0.9)))) : Lit(ref _sh[192], _ln[192], ((V)(1D)), ((V)(0.85)), ((V)("gloss"))))), Call(box_11, V.Undef, ((V)(0D)), ((V)(54D)), ((V)(0D)), ((V)(154D)), ((V)(3D)), ((V)(114D)), Call(shade_23, V.Undef, wd_1798, ((V)(1.12))), Lit(ref _sh[193], _ln[193], ((V)(2D)), Arr(Arr(((V)(54D)), ((V)(0D))), Arr(((V)(57D)), ((V)(0D)))))));
if (SEqS(k_1797, "candy")) {
InvokeC(o_1799, "push", ref _mc1810[337], Call(slab_15, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(55.4)), ((V)(150D)), ((V)(54D)), ((V)(1D)), ((V)("#8fe8ff")), Call(em_34, V.Undef, Lit(ref _sh[194], _ln[194], ((V)(0.35)), ((V)(0D))))), Call(ball_14, V.Undef, ((V)((-40D))), ((V)(46D)), ((V)((-20D))), ((V)(8D)), WH_30, Lit(ref _sh[195], _ln[195], ((V)(0.5)), ((V)(0.8)), ((V)(3D)))), Call(ball_14, V.Undef, ((V)(30D)), ((V)(46D)), ((V)(10D)), ((V)(10D)), WH_30, Lit(ref _sh[196], _ln[196], ((V)(0.4)), ((V)(0.7)), ((V)(3D)))));
} else {
InvokeSpread(o_1799, "push", new ArrBuilder().Spread(InvokeC(Arr(Arr(((V)((-40D))), ((V)((-20D)))), Arr(((V)(30D)), ((V)(14D)))), "map", ref _mc1810[338], Fn((V _arrowThis1822, int _argc1811, V _a1813, V _a1814, V _a1815, V _a1816, V[] _rest1812) => {
V x_1819 = default;
V z_1821 = default;
{ V _t1817 = ListOf(_a1813);
{ V _t1818 = GetIdx(_t1817, 0D);
x_1819 = _t1818; }
{ V _t1820 = GetIdx(_t1817, 1D);
z_1821 = _t1820; }
}
return Call(ball_14, V.Undef, x_1819, ((V)(48D)), z_1821, ((V)(9D)), WH_30, Call(em_34, V.Undef, Lit(ref _sh[197], _ln[197], ((V)(1.6)), ((V)(0.35)), ((V)(4D)))));
}, 1, "", true))).Add(Call(slabX_16, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(55.2)), ((V)(150D)), ((V)(3D)), ((V)(1D)), Call(shade_23, V.Undef, wd_1798, ((V)(0.7))))).Add(Call(slabX_16, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(55.2)), ((V)(150D)), ((V)(3D)), ((V)(1D)), Call(shade_23, V.Undef, wd_1798, ((V)(0.7))))).V);
}
return o_1799;
return default;
}, 1, "build", true));
}, 1, "onsen", true)).Put("toilet", Fn((V _arrowThis1830, int _argc1823, V S_1829, V _a1826, V _a1827, V _a1828, V[] _rest1824) => {
return Lit(ref _sh[217], _ln[217], ((V)(56D)), ((V)(70D)), Fn((V _arrowThis1838, int _argc1831, V P_1837, V _a1834, V _a1835, V _a1836, V[] _rest1832) => {
MC[] _mc1844 = _mc;
IC[] _ic1843 = _ic;
V k_1839 = default;
V c_1840 = default;
V o_1841 = default;
double @base_1842 = 0;
k_1839 = GetC(S_1829, "k", ref _ic1843[344]);
c_1840 = ((V)((SEqS(k_1839, "royal") ? "#f4f2ee" : (SEqS(k_1839, "candy") ? "#f4f2ee" : "#f4f2ee"))));
o_1841 = Arr();
@base_1842 = ((SEqS(k_1839, "mod") || SEqS(k_1839, "candy")) ? 14D : 0D);
if (!(NumTruthy(@base_1842))) {
PushC(o_1841, ref _mc1844[339], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(8D)), ((V)(12D)), ((V)(24D)), c_1840, Lit(ref _sh[199], _ln[199], ((V)(14D)), ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.1))), Arr(((V)(24D)), ((V)(0D)), ((V)(0.8)))), ((V)("cer")))));
}
InvokeC(o_1841, "push", ref _mc1844[340], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(24D)), ((V)(10D)), ((V)(22D)), ((V)(14D)), c_1840, Lit(ref _sh[200], _ln[200], ((V)(26D)), ((V)(18D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.75))), Arr(((V)(14D)), ((V)(0D)), ((V)(1D)))), ((V)("cer")))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(38D)), ((V)(10D)), ((V)(22D)), ((V)(3D)), (SEqS(k_1839, "junk") ? ((V)("#c9a46a")) : (SEqS(k_1839, "royal") ? ((V)("#f6efe0")) : WH_30)), Lit(ref _sh[201], _ln[201], ((V)(26D)), ((V)(18D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(38.4)), ((V)(10D)), ((V)(15D)), ((V)(0.8)), ((V)("#9fd2f2")), Lit(ref _sh[202], _ln[202], ((V)(18D)), ((V)(16D)), ((V)(1D)))));
if (SEqS(k_1839, "junk")) {
Invoke(o_1841, "push", Call(cyl_13, V.Undef, ((V)(0D)), ((V)(24D)), ((V)((-22D))), ((V)(6D)), ((V)(100D)), ((V)("#9aa1a6")), Lit(ref _sh[203], _ln[203], ((V)(8D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(120D)), ((V)((-24D))), ((V)(46D)), ((V)(24D)), ((V)(18D)), c_1840, Lit(ref _sh[204], _ln[204], ((V)(3D)), ((V)("cer")))), Call(cyl_13, V.Undef, ((V)(18D)), ((V)(80D)), ((V)((-14D))), ((V)(0.6)), ((V)(40D)), ((V)("#8a8f94")), Lit(ref _sh[205], _ln[205], ((V)(4D)))), Call(ball_14, V.Undef, ((V)(18D)), ((V)(76D)), ((V)((-14D))), ((V)(2.4)), ((V)("#3a3a3e")), Lit(ref _sh[206], _ln[206], ((V)(3D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(24D)), ((V)((-22D))), ((V)(36D)), ((V)(4D)), ((V)(6D)), ((V)("#a0603a")), Lit(ref _sh[207], _ln[207], ((V)(1D)), ((V)(0.6)))));
return o_1841;
}
if (SEqS(k_1839, "mod")) {
InvokeC(o_1841, "push", ref _mc1844[341], Call(slab_15, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-30D))), ((V)(54D)), ((V)(110D)), ((V)(6D)), ((V)("#3e4046")), Lit(ref _sh[208], _ln[208], ((V)(3D)), ((V)(3D)))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(76D)), ((V)((-26.6))), ((V)(20D)), ((V)(12D)), ((V)(1D)), ((V)("#d5dde2")), Lit(ref _sh[209], _ln[209], ((V)(3D)))));
return o_1841;
}
InvokeC(o_1841, "push", ref _mc1844[342], Call(box_11, V.Undef, ((V)(0D)), ((V)(26D)), ((V)((-22D))), ((V)(46D)), ((V)((SEqS(k_1839, "candy") ? 40D : 46D))), ((V)(18D)), c_1840, Lit(ref _sh[210], _ln[210], ((V)(6D)), ((V)(2D)), ((V)("cer")))), Call(box_11, V.Undef, ((V)(0D)), ((V)((SEqS(k_1839, "candy") ? 66D : 72D))), ((V)((-22D))), ((V)(48D)), ((V)(4D)), ((V)(20D)), (SEqS(k_1839, "royal") ? GOLD_27 : c_1840), Lit(ref _sh[211], _ln[211], ((V)(6D)))));
if (SEqS(k_1839, "royal")) {
InvokeC(o_1841, "push", ref _mc1844[343], Call(box_11, V.Undef, ((V)(22D)), ((V)(44D)), ((V)((-2D))), ((V)(5D)), ((V)(6D)), ((V)(16D)), ((V)("#3e4046")), Lit(ref _sh[212], _ln[212], ((V)(2D)))), Call(disc_18, V.Undef, ((V)(22D)), ((V)(47D)), ((V)(6D)), ((V)(1.4)), ((V)(0.6)), ((V)("#6ac8ff")), Call(em_34, V.Undef)), Call(box_11, V.Undef, ((V)(0D)), ((V)(38D)), ((V)(10D)), ((V)(44D)), ((V)(1D)), ((V)(44D)), GOLD_27, Lit(ref _sh[213], _ln[213], ((V)(18D)), Arr(Arr(((V)(38D)), ((V)(0D))), Arr(((V)(39.2)), ((V)(0D)))))));
}
if (SEqS(k_1839, "cot")) {
PushC(o_1841, ref _mc1844[344], Call(ball_14, V.Undef, ((V)(20D)), ((V)(64D)), ((V)((-12D))), ((V)(2.6)), CH_28, Lit(ref _sh[214], _ln[214], ((V)(3D)))));
}
if (SEqS(k_1839, "candy")) {
InvokeC(o_1841, "push", ref _mc1844[345], Call(ball_14, V.Undef, ((V)(0D)), ((V)((-8D))), ((V)(0D)), ((V)(20D)), ((V)("#8fe8ff")), Call(em_34, V.Undef, Lit(ref _sh[215], _ln[215], ((V)(1.4)), ((V)(0.25)), ((V)(0.4))))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(50D)), ((V)((-12.6))), ((V)(30D)), ((V)(6D)), ((V)(0.6)), ((V)("#8f7bff")), Call(em_34, V.Undef, Lit(ref _sh[216], _ln[216], ((V)(3D))))));
}
return o_1841;
return default;
}, 1, "build", true));
}, 1, "toilet", true)).Put("sauna", Fn((V _arrowThis1852, int _argc1845, V S_1851, V _a1848, V _a1849, V _a1850, V[] _rest1846) => {
return Lit(ref _sh[241], _ln[241], ((V)(130D)), ((V)(110D)), Fn((V _arrowThis1859, int _argc1853, V _a1855, V _a1856, V _a1857, V _a1858, V[] _rest1854) => {
IC[] _ic1860 = _ic;
return (SEqS(GetC(S_1851, "k", ref _ic1860[345]), "candy") ? Lit(ref _sh[218], _ln[218], ((V)(50D)), ((V)(80D)), ((V)("url(#gNeon)"))) : V.Null);
}, 0, "glow", true), Fn((V _arrowThis1868, int _argc1861, V P_1867, V _a1864, V _a1865, V _a1866, V[] _rest1862) => {
MC[] _mc1885 = _mc;
IC[] _ic1872 = _ic;
V k_1869 = default;
V o_1870 = default;
V st_1871 = default;
k_1869 = GetC(S_1851, "k", ref _ic1872[346]);
o_1870 = Arr();
st_1871 = Fn((V _arrowThis1883, int _argc1873, V x_1879, V y_1880, V z_1881, V s_1882, V[] _rest1874) => {
MC[] _mc1884 = _mc;
return PushC(o_1870, ref _mc1884[346], Call(ball_14, V.Undef, x_1879, y_1880, z_1881, ((V)((10D * ToNum(s_1882)))), WH_30, Call(em_34, V.Undef, Lit(ref _sh[219], _ln[219], ((V)(1.3)), ((V)(0.35)), ((V)(4D))))));
}, 4, "", true);
if (SEqS(k_1869, "junk")) {
InvokeC(o_1870, "push", ref _mc1885[347], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(20D)), ((V)(30D)), ((V)("#9aa1a6")), Lit(ref _sh[220], _ln[220], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.85))), Arr(((V)(30D)), ((V)(0D)), ((V)(1D)))), ((V)("metal")))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)(20D)), ((V)(2D)), ((V)("#b5bcc0")), Lit(ref _sh[221], _ln[221], ((V)(14D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(0D)), ((V)(17D)), ((V)(1D)), ((V)("#9fd2f2")), Lit(ref _sh[222], _ln[222], ((V)(14D)), ((V)(1D)))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)(20D)), ((V)(20D)), ((V)(1.2)), ((V)(1.2)), ((V)(PI_33)), ((V)((PI_33 * 2D))), ((V)("#6b6f74")), Lit(ref _sh[223], _ln[223], ((V)(8D)))));
Call(st_1871, V.Undef, ((V)((-4D))), ((V)(34D)), ((V)(0D)), ((V)(0.8)));
Call(st_1871, V.Undef, ((V)(6D)), ((V)(50D)), ((V)((-4D))), ((V)(0.9)));
return o_1870;
}
if (SEqS(k_1869, "cot")) {
InvokeC(o_1870, "push", ref _mc1885[348], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(74D)), ((V)(104D)), ((V)(74D)), ((V)("#9fb58c")), Lit(ref _sh[224], _ln[224], ((V)(16D)), ((V)(1D)), ((V)("fab")))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(70D)), ((V)(37.6)), ((V)(30D)), ((V)(30D)), ((V)(1D)), ((V)("#2c2d31")), Lit(ref _sh[225], _ln[225], ((V)(14D)))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(76D)), ((V)(36D)), ((V)(12D)), ((V)("#f2d0b0")), Lit(ref _sh[226], _ln[226], ((V)(0.6)), ((V)(4D)))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(37.4)), ((V)(1.4)), ((V)(64D)), ((V)(0.6)), ((V)("#d5dde2")), Lit(ref _sh[227], _ln[227], ((V)(0D)))));
Call(st_1871, V.Undef, ((V)((-16D))), ((V)(110D)), ((V)(0D)), ((V)(0.8)));
return o_1870;
}
if (SEqS(k_1869, "mod")) {
V sl_1886 = default;
sl_1886 = Arr();
{
double i_1887 = 0;
i_1887 = 0D;
while (true) {
if (!((i_1887 < 10D))) break;
double a_1889 = 0;
a_1889 = ((PI_33 * i_1887) / 9D);
PushC(sl_1886, ref _mc1885[349], Call(solid_10, V.Undef, Lit(ref _sh[228], _ln[228], ((V)("x")), ((V)("el")), Arr(((V)(0D)), ((V)(60D))), ((V)(56D)), ((V)(56D)), ((V)(20D)), Arr(Arr(((V)((-60D))), ((V)(0D))), Arr(((V)(60D)), ((V)(0D)))), GetC(P_1867, "w", ref _ic1872[347]))));
break;
i_1887++;
}
}
InvokeSpread(o_1870, "push", new ArrBuilder().Spread(sl_1886).Spread(InvokeC(Arr(((V)((-60D))), ((V)(60D))), "map", ref _mc1885[350], Fn((V _arrowThis1897, int _argc1890, V x_1896, V _a1893, V _a1894, V _a1895, V[] _rest1891) => {
IC[] _ic1898 = _ic;
return Call(slabX_16, V.Undef, x_1896, ((V)(2D)), ((V)(0D)), ((V)(6D)), ((V)(116D)), ((V)(116D)), Call(shade_23, V.Undef, GetC(P_1867, "w", ref _ic1898[348]), ((V)(0.8))), Lit(ref _sh[229], _ln[229], ((V)(56D))));
}, 1, "", true))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(100D)), ((V)(8D)), ((V)(60D)), Call(shade_23, V.Undef, GetC(P_1867, "w", ref _ic1872[349]), ((V)(0.7))), Lit(ref _sh[230], _ln[230], ((V)(2D))))).V);
InvokeC(Arr(((V)((-30D))), ((V)(0D)), ((V)(30D))), "forEach", ref _mc1885[352], Fn((V _arrowThis1906, int _argc1899, V x_1905, V _a1902, V _a1903, V _a1904, V[] _rest1900) => {
MC[] _mc1908 = _mc;
IC[] _ic1907 = _ic;
return PushC(o_1870, ref _mc1908[351], Call(slabX_16, V.Undef, x_1905, ((V)(2D)), ((V)(0D)), ((V)(2.4)), ((V)(118D)), ((V)(118D)), Call(shade_23, V.Undef, GetC(P_1867, "w", ref _ic1907[350]), ((V)(0.62))), Lit(ref _sh[231], _ln[231], ((V)(58D)))));
}, 1, "", true));
return o_1870;
}
if (SEqS(k_1869, "royal")) {
Invoke(o_1870, "push", Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(126D)), ((V)(150D)), ((V)(100D)), GetC(P_1867, "w", ref _ic1872[351]), Lit(ref _sh[232], _ln[232], ((V)(3D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(150D)), ((V)(0D)), ((V)(132D)), ((V)(6D)), ((V)(106D)), Call(shade_23, V.Undef, GetC(P_1867, "w", ref _ic1872[352]), ((V)(0.8))), Lit(ref _sh[233], _ln[233], ((V)(3D)))), Call(slab_15, V.Undef, ((V)((-14D))), ((V)(10D)), ((V)(50.4)), ((V)(70D)), ((V)(130D)), ((V)(1.2)), ((V)("#f2b866")), Lit(ref _sh[234], _ln[234], ((V)(2D)), ((V)(0.6)))), Call(slab_15, V.Undef, ((V)((-14D))), ((V)(30D)), ((V)(49D)), ((V)(64D)), ((V)(18D)), ((V)(12D)), Call(shade_23, V.Undef, GetC(P_1867, "w", ref _ic1872[353]), ((V)(0.85))), Lit(ref _sh[235], _ln[235], ((V)(2D)))), Call(box_11, V.Undef, ((V)(40D)), ((V)(70D)), ((V)(51D)), ((V)(4D)), ((V)(26D)), ((V)(3D)), GOLD_27, Lit(ref _sh[236], _ln[236], ((V)(2D)))), Call(slab_15, V.Undef, ((V)((-14D))), ((V)(110D)), ((V)(50.8)), ((V)(50D)), ((V)(18D)), ((V)(0.6)), ((V)("#e8a080")), Call(em_34, V.Undef, Lit(ref _sh[237], _ln[237], ((V)(4D)), ((V)(0.45))))));
Call(st_1871, V.Undef, ((V)((-30D))), ((V)(60D)), ((V)(40D)), ((V)(0.9)));
return o_1870;
}
InvokeC(o_1870, "push", ref _mc1885[353], Call(ball_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(44D)), ((V)("#f1eee8")), Lit(ref _sh[238], _ln[238], ((V)(0.8)), ((V)(1.3)), ((V)(1.1)), ((V)(7D)), ((V)(18D)), ((V)("cer")))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(22D)), ((V)(32D)), ((V)("#8fe8ff")), Call(em_34, V.Undef, Lit(ref _sh[239], _ln[239], ((V)(0.6)), ((V)(0.7)), ((V)(0.4)), ((V)(0.55))))), Call(ball_14, V.Undef, ((V)((-10D))), ((V)(40D)), ((V)(34D)), ((V)(6D)), ((V)("#c9f4ff")), Call(em_34, V.Undef)), Call(cyl_13, V.Undef, ((V)(0D)), ((V)((-6D))), ((V)(0D)), ((V)(30D)), ((V)(6D)), ((V)("#3a3c48")), Lit(ref _sh[240], _ln[240], ((V)(50D)), ((V)(18D)))));
return o_1870;
return default;
}, 1, "build", true));
}, 1, "sauna", true)).Put("greenwall", Fn((V _arrowThis1916, int _argc1909, V S_1915, V _a1912, V _a1913, V _a1914, V[] _rest1910) => {
return Lit(ref _sh[248], _ln[248], ((V)(120D)), ((V)(14D)), Fn((V _arrowThis1924, int _argc1917, V P_1923, V _a1920, V _a1921, V _a1922, V[] _rest1918) => {
MC[] _mc1930 = _mc;
IC[] _ic1927 = _ic;
V k_1925 = default;
V o_1926 = default;
k_1925 = GetC(S_1915, "k", ref _ic1927[354]);
o_1926 = Arr(Call(slab_15, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-4D))), ((V)(120D)), ((V)(120D)), ((V)(6D)), ((V)("#8a5a34")), Lit(ref _sh[242], _ln[242], ((V)(3D)), ((V)(3D)))));
{
double i_1928 = 0;
i_1928 = 0D;
while (true) {
if (!((i_1928 < 26D))) break;
PushC(o_1926, ref _mc1930[354], Call(ball_14, V.Undef, ((V)(((-50D) + ((i_1928 * 23D) % 100D)))), ((V)((8D + ((i_1928 * 37D) % 104D)))), ((V)(0D)), ((V)((7D + ((i_1928 % 3D) * 2D)))), GetIdx(Arr(((V)("#5fa84a")), ((V)("#6fbf54")), ((V)("#4f9a3e")), ((V)("#7ac860"))), (i_1928 % 4D)), Lit(ref _sh[243], _ln[243], ((V)(0.5)), ((V)(3D)), ((V)(10D)))));
i_1928++;
}
}
if (!SEqS(k_1925, "junk")) {
InvokeC(o_1926, "push", ref _mc1930[355], Call(cyl_13, V.Undef, ((V)(40D)), ((V)(90D)), ((V)(6D)), ((V)(2D)), ((V)(30D)), ((V)("#d8c27a")), Lit(ref _sh[244], _ln[244], ((V)(6D)))), Call(cyl_13, V.Undef, ((V)(40D)), ((V)(88D)), ((V)(9D)), ((V)(1.4)), ((V)(1D)), ((V)("#9fd2f2")), Lit(ref _sh[245], _ln[245], ((V)(6D)))), Call(box_11, V.Undef, ((V)(30D)), ((V)(0D)), ((V)(8D)), ((V)(40D)), ((V)(14D)), ((V)(20D)), ((V)("#b9b4aa")), Lit(ref _sh[246], _ln[246], ((V)(4D)))), Call(box_11, V.Undef, ((V)(30D)), ((V)(14D)), ((V)(8D)), ((V)(36D)), ((V)(1D)), ((V)(16D)), ((V)("#9fd8ee")), Lit(ref _sh[247], _ln[247], ((V)(3D)))));
}
return o_1926;
return default;
}, 1, "build", true));
}, 1, "greenwall", true)).Put("washer", Fn((V _arrowThis1938, int _argc1931, V S_1937, V _a1934, V _a1935, V _a1936, V[] _rest1932) => {
return Lit(ref _sh[253], _ln[253], ((V)(66D)), ((V)(60D)), Fn((V _arrowThis1946, int _argc1939, V P_1945, V _a1942, V _a1943, V _a1944, V[] _rest1940) => {
IC[] _ic1949 = _ic;
V k_1947 = default;
V c_1948 = default;
k_1947 = GetC(S_1937, "k", ref _ic1949[355]);
c_1948 = (SEqS(k_1947, "royal") ? GetC(P_1945, "w", ref _ic1949[356]) : ((V)("#f1eee8")));
return Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(62D)), ((V)(84D)), ((V)(56D)), c_1948, Lit(ref _sh[249], _ln[249], ((V)(4D)), ((V)(2D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(70D)), ((V)(28.4)), ((V)(58D)), ((V)(12D)), ((V)(1D)), (SEqS(k_1947, "royal") ? Call(shade_23, V.Undef, c_1948, ((V)(0.85))) : ((V)("#d5dde2"))), Lit(ref _sh[250], _ln[250], ((V)(2D)))), Call(disc_18, V.Undef, ((V)(16D)), ((V)(76D)), ((V)(28.8)), ((V)(3D)), ((V)(1D)), ((V)("#3e4046"))), Call(disc_18, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(28D)), ((V)(22D)), ((V)(2D)), (SEqS(k_1947, "royal") ? GOLD_27 : ((V)("#c9d3d8")))), Call(disc_18, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(30D)), ((V)(16D)), ((V)(1D)), ((V)("#7aa6c2")), Lit(ref _sh[251], _ln[251], ((V)(0.85)))), Call(ball_14, V.Undef, ((V)((-6D))), ((V)(34D)), ((V)(30D)), ((V)(7D)), WH_30, Lit(ref _sh[252], _ln[252], ((V)(0.3)), ((V)(3D)), ((V)(0.6)))));
return default;
}, 1, "build", true));
}, 1, "washer", true)).Put("hotplate", Fn((V _arrowThis1957, int _argc1950, V S_1956, V _a1953, V _a1954, V _a1955, V[] _rest1951) => {
return Lit(ref _sh[259], _ln[259], ((V)(44D)), ((V)(40D)), Fn((V _arrowThis1965, int _argc1958, V P_1964, V _a1961, V _a1962, V _a1963, V[] _rest1959) => {
return Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(40D)), ((V)(9D)), ((V)(36D)), ((V)("#d8d2c6")), Lit(ref _sh[254], _ln[254], ((V)(3D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(9D)), ((V)((-2D))), ((V)(13D)), ((V)(1.6)), ((V)("#3a3a3e")), Lit(ref _sh[255], _ln[255], ((V)(16D)))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(10.6)), ((V)((-2D))), ((V)(10D)), ((V)(10D)), ((V)(1.4)), ((V)(0.8)), ((V)(0D)), ((V)((PI_33 * 2D))), ((V)("#e2554a")), Lit(ref _sh[256], _ln[256], ((V)(14D)))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(10.6)), ((V)((-2D))), ((V)(5.5)), ((V)(5.5)), ((V)(1.4)), ((V)(0.8)), ((V)(0D)), ((V)((PI_33 * 2D))), ((V)("#e2554a")), Lit(ref _sh[257], _ln[257], ((V)(12D)))), Call(disc_18, V.Undef, ((V)(12D)), ((V)(4D)), ((V)(18D)), ((V)(2.4)), ((V)(1.4)), ((V)("#2c2d31"))), Call(cyl_13, V.Undef, ((V)((-14D))), ((V)(0D)), ((V)((-16D))), ((V)(0.8)), ((V)(1D)), ((V)("#3a3a3e")), Lit(ref _sh[258], _ln[258], ((V)(4D)))));
}, 1, "build", true));
}, 1, "hotplate", true)).Put("dishwasher", Fn((V _arrowThis1973, int _argc1966, V S_1972, V _a1969, V _a1970, V _a1971, V[] _rest1967) => {
return Lit(ref _sh[271], _ln[271], ((V)(64D)), ((V)(56D)), Fn((V _arrowThis1981, int _argc1974, V P_1980, V _a1977, V _a1978, V _a1979, V[] _rest1975) => {
MC[] _mc1986 = _mc;
IC[] _ic1985 = _ic;
V k_1982 = default;
V o_1983 = default;
V c_1984 = default;
k_1982 = GetC(S_1972, "k", ref _ic1985[357]);
o_1983 = Arr();
if (SEqS(k_1982, "junk")) {
InvokeC(o_1983, "push", ref _mc1986[356], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(14D)), ((V)("#7fb8d8")), Lit(ref _sh[260], _ln[260], ((V)(20D)), ((V)(18D)), ((V)("paint")))), Call(box_11, V.Undef, ((V)(0D)), ((V)(14D)), ((V)((-6D))), ((V)(60D)), ((V)(2D)), ((V)(30D)), ((V)("#d8d2c6")), Lit(ref _sh[261], _ln[261], ((V)(2D)))));
InvokeC(Arr(((V)((-20D))), ((V)((-10D))), ((V)(0D)), ((V)(10D)), ((V)(20D))), "forEach", ref _mc1986[358], Fn((V _arrowThis1995, int _argc1987, V x_1993, V i_1994, V _a1991, V _a1992, V[] _rest1988) => {
MC[] _mc1996 = _mc;
return PushC(o_1983, ref _mc1996[357], Call(disc_18, V.Undef, x_1993, ((V)(34D)), ((V)(((-6D) + ((ToNum(i_1994) % 2D) * 2D)))), ((V)(13D)), ((V)(1.6)), (NumTruthy((ToNum(i_1994) % 2D)) ? WH_30 : ((V)("#f2d27a")))));
}, 2, "", true));
{
double i_1997 = 0;
i_1997 = 0D;
while (true) {
if (!((i_1997 < 6D))) break;
PushC(o_1983, ref _mc1986[359], Call(slabX_16, V.Undef, ((V)(0D)), ((V)((16D + (i_1997 * 1D)))), ((V)(((-20D) + (i_1997 * 6D)))), ((V)(58D)), ((V)(1D)), ((V)(1D)), ((V)("#d8d2c6")), Lit(ref _sh[262], _ln[262], ((V)(0D)))));
i_1997++;
}
}
return o_1983;
}
if (SEqS(k_1982, "cot")) {
InvokeC(o_1983, "push", ref _mc1986[360], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(50D)), ((V)(40D)), ((V)(44D)), ((V)("#f1eee8")), Lit(ref _sh[263], _ln[263], ((V)(6D)), ((V)(2D)))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(22.4)), ((V)(42D)), ((V)(26D)), ((V)(1D)), ((V)("#bfe4ff")), Lit(ref _sh[264], _ln[264], ((V)(4D)), ((V)(0.7)))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(32D)), ((V)(22.6)), ((V)(42D)), ((V)(5D)), ((V)(0.6)), ((V)("#3e4046")), Lit(ref _sh[265], _ln[265], ((V)(2D)))));
return o_1983;
}
c_1984 = (SEqS(k_1982, "royal") ? GetC(P_1980, "w", ref _ic1985[358]) : ((V)((SEqS(k_1982, "candy") ? "#2a2630" : "#c9d3d8"))));
InvokeC(o_1983, "push", ref _mc1986[361], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(62D)), ((V)(78D)), ((V)(54D)), c_1984, Lit(ref _sh[266], _ln[266], ((V)(3D)), ((V)(2D)))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(70D)), ((V)(27.4)), ((V)(60D)), ((V)(6D)), ((V)(0.8)), ((V)((SEqS(k_1982, "candy") ? "#8fe8ff" : "#3e4046"))), Lit(ref _sh[267], _ln[267], ((V)(1D)), ((V)((SEqS(k_1982, "candy") ? 1D : 0D))))), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(62D)), ((V)(30D)), ((V)(44D)), ((V)(3D)), ((V)(3D)), (SEqS(k_1982, "royal") ? GOLD_27 : CH_28), Lit(ref _sh[268], _ln[268], ((V)(1.5)))));
if (SEqS(k_1982, "royal")) {
InvokeC(o_1983, "push", ref _mc1986[362], Call(slabX_16, V.Undef, ((V)(0D)), ((V)(34D)), ((V)(27.6)), ((V)(58D)), ((V)(1.4)), ((V)(0.8)), Call(shade_23, V.Undef, c_1984, ((V)(0.7)))), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(28D)), ((V)(30D)), ((V)(30D)), ((V)(3D)), ((V)(3D)), GOLD_27, Lit(ref _sh[269], _ln[269], ((V)(1.5)))));
}
if (SEqS(k_1982, "candy")) {
PushC(o_1983, ref _mc1986[363], Call(ball_14, V.Undef, ((V)(0D)), ((V)(80D)), ((V)(0D)), ((V)(8D)), ((V)("#8fe8ff")), Call(em_34, V.Undef, Lit(ref _sh[270], _ln[270], ((V)(0.5))))));
{
double i_1999 = 0;
i_1999 = 0D;
while (true) {
if (!((i_1999 < 4D))) break;
PushC(o_1983, ref _mc1986[364], Call(disc_18, V.Undef, ((V)(((-18D) + (i_1999 * 12D)))), ((V)(84D)), ((V)((-14D))), ((V)(8D)), ((V)(1.4)), ((V)("#f4f2ee"))));
i_1999++;
}
}
}
return o_1983;
return default;
}, 1, "build", true));
}, 1, "dishwasher", true)).Put("cart", Fn((V _arrowThis2008, int _argc2001, V S_2007, V _a2004, V _a2005, V _a2006, V[] _rest2002) => {
return Lit(ref _sh[285], _ln[285], ((V)(60D)), ((V)(42D)), Fn((V _arrowThis2016, int _argc2009, V P_2015, V _a2012, V _a2013, V _a2014, V[] _rest2010) => {
MC[] _mc2034 = _mc;
IC[] _ic2021 = _ic;
V k_2017 = default;
V m_2018 = default;
V top_2019 = default;
V o_2020 = default;
k_2017 = GetC(S_2007, "k", ref _ic2021[359]);
m_2018 = (SEqS(k_2017, "junk") ? ((V)("#d8d2c6")) : (SEqS(k_2017, "cot") ? GetC(P_2015, "w", ref _ic2021[360]) : (SEqS(k_2017, "mod") ? GOLD_27 : ((V)((SEqS(k_2017, "royal") ? "#c87a46" : "#d5dde2"))))));
top_2019 = (SEqS(k_2017, "royal") ? ((V)("#efebe5")) : (SEqS(k_2017, "mod") ? GL_32 : m_2018));
o_2020 = Arr();
if (SEqS(k_2017, "candy")) {
InvokeSpread(o_2020, "push", new ArrBuilder().Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)(50D)), ((V)(44D)), ((V)(36D)), ((V)("#f1eee8")), Lit(ref _sh[272], _ln[272], ((V)(12D)), ((V)("cer"))))).Add(Call(slab_15, V.Undef, ((V)(0D)), ((V)(34D)), ((V)(18.6)), ((V)(30D)), ((V)(12D)), ((V)(1D)), ((V)("#2a2630")), Lit(ref _sh[273], _ln[273], ((V)(5D))))).Add(Call(disc_18, V.Undef, ((V)((-6D))), ((V)(40D)), ((V)(19.8)), ((V)(2.2)), ((V)(0.6)), ((V)("#8fe8ff")), Call(em_34, V.Undef))).Add(Call(disc_18, V.Undef, ((V)(6D)), ((V)(40D)), ((V)(19.8)), ((V)(2.2)), ((V)(0.6)), ((V)("#8fe8ff")), Call(em_34, V.Undef))).Add(Call(slabX_16, V.Undef, ((V)(0D)), ((V)(48D)), ((V)(0D)), ((V)(70D)), ((V)(4D)), ((V)(4D)), ((V)("#c9d0d6")), Lit(ref _sh[274], _ln[274], ((V)(2D))))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(54D)), ((V)(0D)), ((V)(46D)), ((V)(3D)), ((V)(32D)), ((V)("#d5dde2")), Lit(ref _sh[275], _ln[275], ((V)(4D))))).Add(Call(cyl_13, V.Undef, ((V)((-8D))), ((V)(57D)), ((V)(0D)), ((V)(5D)), ((V)(12D)), ((V)("#f2c94c")), Lit(ref _sh[276], _ln[276], ((V)(10D))))).Spread(InvokeC(Arr(Arr(((V)((-18D))), ((V)(12D))), Arr(((V)(18D)), ((V)(12D))), Arr(((V)((-18D))), ((V)((-12D)))), Arr(((V)(18D)), ((V)((-12D))))), "map", ref _mc2034[365], Fn((V _arrowThis2033, int _argc2022, V _a2024, V _a2025, V _a2026, V _a2027, V[] _rest2023) => {
V x_2030 = default;
V z_2032 = default;
{ V _t2028 = ListOf(_a2024);
{ V _t2029 = GetIdx(_t2028, 0D);
x_2030 = _t2029; }
{ V _t2031 = GetIdx(_t2028, 1D);
z_2032 = _t2031; }
}
return Call(ball_14, V.Undef, x_2030, ((V)(0D)), z_2032, ((V)(5D)), ((V)("#3a3c48")), Lit(ref _sh[277], _ln[277], ((V)(3D))));
}, 1, "", true))).V);
return o_2020;
}
InvokeC(Arr(Arr(((V)((-26D))), ((V)((-18D)))), Arr(((V)(26D)), ((V)((-18D)))), Arr(((V)((-26D))), ((V)(18D))), Arr(((V)(26D)), ((V)(18D)))), "forEach", ref _mc2034[367], Fn((V _arrowThis2046, int _argc2035, V _a2037, V _a2038, V _a2039, V _a2040, V[] _rest2036) => {
MC[] _mc2047 = _mc;
V x_2043 = default;
V z_2045 = default;
{ V _t2041 = ListOf(_a2037);
{ V _t2042 = GetIdx(_t2041, 0D);
x_2043 = _t2042; }
{ V _t2044 = GetIdx(_t2041, 1D);
z_2045 = _t2044; }
}
return InvokeC(o_2020, "push", ref _mc2047[366], Call(cyl_13, V.Undef, x_2043, ((V)(6D)), z_2045, ((V)(1.8)), ((V)(74D)), m_2018, Lit(ref _sh[278], _ln[278], ((V)(8D)))), Call(ball_14, V.Undef, x_2043, ((V)(0D)), z_2045, ((V)(3.4)), ((V)("#3a3a3e")), Lit(ref _sh[279], _ln[279], ((V)(3D)), ((V)(8D)))));
}, 1, "", true));
InvokeC(Arr(((V)(10D)), ((V)(40D)), ((V)(76D))), "forEach", ref _mc2034[369], Fn((V _arrowThis2056, int _argc2048, V y_2054, V i_2055, V _a2052, V _a2053, V[] _rest2049) => {
MC[] _mc2057 = _mc;
return PushC(o_2020, ref _mc2057[368], Call(box_11, V.Undef, ((V)(0D)), y_2054, ((V)(0D)), ((V)(56D)), ((V)(3D)), ((V)(40D)), (SEqN(i_2055, 2D) ? top_2019 : m_2018), Lit(ref _sh[280], _ln[280], ((V)(2D)), ((V)(((SEqS(k_2017, "mod") && SEqN(i_2055, 2D)) ? 0.7 : 1D))))));
}, 2, "", true));
if (SEqS(k_2017, "royal")) {
InvokeC(Arr(Arr(((V)((-10D))), ((V)(0D))), Arr(((V)(10D)), ((V)(0D)))), "forEach", ref _mc2034[371], Fn((V _arrowThis2067, int _argc2058, V _a2060, V _a2061, V _a2062, V _a2063, V[] _rest2059) => {
MC[] _mc2068 = _mc;
V x_2066 = default;
{ V _t2064 = ListOf(_a2060);
{ V _t2065 = GetIdx(_t2064, 0D);
x_2066 = _t2065; }
}
return InvokeC(o_2020, "push", ref _mc2068[370], Call(cyl_13, V.Undef, x_2066, ((V)(92D)), ((V)((-14D))), ((V)(9D)), ((V)(5D)), ((V)("#c87a46")), Lit(ref _sh[281], _ln[281], ((V)(12D)))), Call(cyl_13, V.Undef, x_2066, ((V)(116D)), ((V)((-14D))), ((V)(0.8)), ((V)(1D)), ((V)("#c87a46"))));
}, 1, "", true));
PushC(o_2020, ref _mc2034[372], Call(slabX_16, V.Undef, ((V)(0D)), ((V)(110D)), ((V)((-18D))), ((V)(60D)), ((V)(2D)), ((V)(2D)), ((V)("#c87a46"))));
}
InvokeC(o_2020, "push", ref _mc2034[373], Call(cyl_13, V.Undef, ((V)((-12D))), ((V)(79D)), ((V)(0D)), ((V)(4D)), ((V)(10D)), ((V)((SEqS(k_2017, "mod") ? "#d9483b" : "#a6d8ff"))), Lit(ref _sh[282], _ln[282], ((V)(10D)), ((V)(0.9)))), Call(box_11, V.Undef, ((V)(10D)), ((V)(43D)), ((V)(0D)), ((V)(22D)), ((V)(10D)), ((V)(18D)), ((V)((SEqS(k_2017, "cot") ? "#f1eee8" : "#e3946a"))), Lit(ref _sh[283], _ln[283], ((V)(2D)))), Call(ball_14, V.Undef, ((V)(14D)), ((V)(79D)), ((V)(4D)), ((V)(5D)), ((V)("#f2c94c")), Lit(ref _sh[284], _ln[284], ((V)(3D)))));
return o_2020;
return default;
}, 1, "build", true));
}, 1, "cart", true)).Put("coffeeMk", Fn((V _arrowThis2076, int _argc2069, V S_2075, V _a2072, V _a2073, V _a2074, V[] _rest2070) => {
return Lit(ref _sh[300], _ln[300], ((V)(40D)), ((V)(34D)), Fn((V _arrowThis2084, int _argc2077, V P_2083, V _a2080, V _a2081, V _a2082, V[] _rest2078) => {
MC[] _mc2089 = _mc;
IC[] _ic2088 = _ic;
V k_2085 = default;
V c_2086 = default;
V o_2087 = default;
k_2085 = GetC(S_2075, "k", ref _ic2088[361]);
c_2086 = (SEqS(k_2085, "junk") ? ((V)("#3a3a3e")) : (SEqS(k_2085, "royal") ? ((V)("#2c2d31")) : (SEqS(k_2085, "candy") ? ((V)("#f1eee8")) : GetC(P_2083, "a", ref _ic2088[362]))));
o_2087 = Arr();
if ((SEqS(k_2085, "mod") || SEqS(k_2085, "royal"))) {
Invoke(o_2087, "push", Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(44D)), ((V)(38D)), ((V)(30D)), (SEqS(k_2085, "mod") ? CH_28 : c_2086), Lit(ref _sh[286], _ln[286], ((V)(3D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(38D)), ((V)(0D)), ((V)(44D)), ((V)(4D)), ((V)(30D)), (SEqS(k_2085, "royal") ? GOLD_27 : ((V)("#9aa3a8"))), Lit(ref _sh[287], _ln[287], ((V)(3D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(12D)), ((V)(30D)), ((V)(8D)), ((V)(10D)), ((V)("#9aa3a8")), Lit(ref _sh[288], _ln[288], ((V)(2D)))), Call(cyl_13, V.Undef, ((V)((-6D))), ((V)(4D)), ((V)(12D)), ((V)(3D)), ((V)(8D)), CR_29, Lit(ref _sh[289], _ln[289], ((V)(8D)))), Call(cyl_13, V.Undef, ((V)(6D)), ((V)(4D)), ((V)(12D)), ((V)(3D)), ((V)(8D)), CR_29, Lit(ref _sh[290], _ln[290], ((V)(8D)))), Call(disc_18, V.Undef, ((V)((-10D))), ((V)(32D)), ((V)(15.2)), ((V)(3D)), ((V)(1D)), ((V)("#3e4046"))), Call(disc_18, V.Undef, ((V)(10D)), ((V)(32D)), ((V)(15.2)), ((V)(3D)), ((V)(1D)), ((V)("#3e4046"))), Call(cyl_13, V.Undef, ((V)(26D)), ((V)(0D)), ((V)(0D)), ((V)(7D)), ((V)(30D)), ((V)("#3e4046")), Lit(ref _sh[291], _ln[291], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(20D)), ((V)(0D)), ((V)(1D))), Arr(((V)(30D)), ((V)(0D)), ((V)(1.3)))))), Call(cyl_13, V.Undef, ((V)(26D)), ((V)(30D)), ((V)(0D)), ((V)(7D)), ((V)(12D)), ((V)("#c49a62")), Lit(ref _sh[292], _ln[292], ((V)(10D)), ((V)(0.8)))));
return o_2087;
}
Invoke(o_2087, "push", Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-4D))), ((V)(30D)), ((V)(44D)), ((V)(22D)), c_2086, Lit(ref _sh[293], _ln[293], ((V)(4D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(44D)), ((V)(2D)), ((V)(30D)), ((V)(6D)), ((V)(30D)), c_2086, Lit(ref _sh[294], _ln[294], ((V)(4D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(8D)), ((V)(9D)), ((V)(18D)), ((V)("#cfe8f2")), Lit(ref _sh[295], _ln[295], ((V)(12D)), ((V)(0.6)), ((V)("cer")))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(8D)), ((V)(8.6)), ((V)(9D)), ((V)("#5a3a20")), Lit(ref _sh[296], _ln[296], ((V)(12D)))), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(8D)), ((V)(22D)), ((V)(2D)), ((V)(18D)), c_2086, Lit(ref _sh[297], _ln[297], ((V)(1D)))));
if (SEqS(k_2085, "junk")) {
PushC(o_2087, ref _mc2089[374], Call(slab_15, V.Undef, ((V)(4D)), ((V)(8D)), ((V)(17.2)), ((V)(1D)), ((V)(12D)), ((V)(0.4)), WH_30, Lit(ref _sh[298], _ln[298], ((V)(0D)), ((V)(1D)))));
}
if (SEqS(k_2085, "candy")) {
InvokeC(o_2087, "push", ref _mc2089[375], Call(ball_14, V.Undef, ((V)(0D)), ((V)(52D)), ((V)(2D)), ((V)(8D)), ((V)("#8fe8ff")), Call(em_34, V.Undef, Lit(ref _sh[299], _ln[299], ((V)(0.6))))), Call(disc_18, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(7.4)), ((V)(3D)), ((V)(0.6)), ((V)("#8f7bff")), Call(em_34, V.Undef)));
}
return o_2087;
return default;
}, 1, "build", true));
}, 1, "coffeeMk", true)).Put("pergola", Fn((V _arrowThis2097, int _argc2090, V S_2096, V _a2093, V _a2094, V _a2095, V[] _rest2091) => {
return Lit(ref _sh[316], _ln[316], ((V)(170D)), ((V)(130D)), Fn((V _arrowThis2105, int _argc2098, V P_2104, V _a2101, V _a2102, V _a2103, V[] _rest2099) => {
MC[] _mc2124 = _mc;
IC[] _ic2109 = _ic;
V k_2106 = default;
V o_2107 = default;
V c_2108 = default;
k_2106 = GetC(S_2096, "k", ref _ic2109[363]);
o_2107 = Arr();
if (SEqS(k_2106, "junk")) {
InvokeC(Arr(Arr(((V)((-70D))), ((V)((-50D)))), Arr(((V)(70D)), ((V)((-50D)))), Arr(((V)((-60D))), ((V)(50D))), Arr(((V)(64D)), ((V)(50D)))), "forEach", ref _mc2124[377], Fn((V _arrowThis2122, int _argc2110, V _a2112, V i_2116, V _a2114, V _a2115, V[] _rest2111) => {
MC[] _mc2123 = _mc;
V x_2119 = default;
V z_2121 = default;
{ V _t2117 = ListOf(_a2112);
{ V _t2118 = GetIdx(_t2117, 0D);
x_2119 = _t2118; }
{ V _t2120 = GetIdx(_t2117, 1D);
z_2121 = _t2120; }
}
return PushC(o_2107, ref _mc2123[376], Call(cyl_13, V.Undef, x_2119, ((V)(0D)), z_2121, ((V)(2D)), ((V)((90D + ((ToNum(i_2116) % 2D) * 8D)))), ((V)("#c9a46a")), Lit(ref _sh[301], _ln[301], ((V)(6D)))));
}, 2, "", true));
InvokeC(o_2107, "push", ref _mc2124[378], Call(solid_10, V.Undef, Lit(ref _sh[302], _ln[302], ((V)("y")), ((V)("rr")), Arr(((V)(0D)), ((V)(0D))), ((V)(78D)), ((V)(58D)), ((V)(4D)), Arr(Arr(((V)(92D)), ((V)(0D))), Arr(((V)(96D)), ((V)((-6D))))), ((V)("#3f7fbf")), ((V)("fab")), ((V)(1D)))), Call(slab_15, V.Undef, ((V)((-50D))), ((V)(70D)), ((V)(58D)), ((V)(30D)), ((V)(26D)), ((V)(1D)), ((V)("#3f7fbf")), Lit(ref _sh[303], _ln[303], ((V)(4D)), ((V)(1D)))));
return o_2107;
}
if (SEqS(k_2106, "cot")) {
V C_2125 = default;
InvokeC(o_2107, "push", ref _mc2124[379], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(6D)), ((V)("#3e3e42")), Lit(ref _sh[304], _ln[304], ((V)(12D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(2.4)), ((V)(120D)), ((V)("#f4efe6")), Lit(ref _sh[305], _ln[305], ((V)(8D)))));
C_2125 = Arr(((V)("#5b8fd0")), WH_30);
{
double i_2126 = 0;
i_2126 = 0D;
while (true) {
if (!((i_2126 < 8D))) break;
double a0_2128 = 0;
double a1_2129 = 0;
a0_2128 = (((i_2126 / 8D) * PI_33) * 2D);
a1_2129 = ((((i_2126 + 1D) / 8D) * PI_33) * 2D);
PushC(o_2107, ref _mc2124[380], Call(solid_10, V.Undef, Lit(ref _sh[306], _ln[306], ((V)("y")), ((V)("arc")), Arr(((V)(0D)), ((V)(0D))), ((V)(82D)), ((V)(82D)), ((V)(80D)), ((V)(a0_2128)), ((V)(a1_2129)), ((V)(3D)), Arr(Arr(((V)(100D)), ((V)(0D)), ((V)(1D))), Arr(((V)(128D)), ((V)(0D)), ((V)(0.04)))), GetIdx(C_2125, (i_2126 % 2D)), ((V)(0D)), ((V)("fab")))));
i_2126++;
}
}
return o_2107;
}
if (SEqS(k_2106, "candy")) {
InvokeC(o_2107, "push", ref _mc2124[381], Call(ball_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(80D)), ((V)("#cfe8f2")), Lit(ref _sh[307], _ln[307], ((V)(1D)), ((V)(7D)), ((V)(20D)), ((V)(0.32)), ((V)("cer")))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(80D)), ((V)(80D)), ((V)(3D)), ((V)(4D)), ((V)(0D)), ((V)((PI_33 * 2D))), ((V)("#d5dde2")), Lit(ref _sh[308], _ln[308], ((V)(20D)))));
{
double i_2130 = 0;
i_2130 = 0D;
while (true) {
if (!((i_2130 < 4D))) break;
PushC(o_2107, ref _mc2124[382], Call(solid_10, V.Undef, Lit(ref _sh[309], _ln[309], ((V)("y")), ((V)("arc")), Arr(((V)(0D)), ((V)(0D))), ((V)(80D)), ((V)(80D)), ((V)(2D)), ((V)(((i_2130 * PI_33) / 2D))), ((V)((((i_2130 * PI_33) / 2D) + 0.06))), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(80D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(140D)), ((V)(0D)), ((V)(0.05)))), ((V)("#d5dde2")), ((V)(0D)))));
i_2130++;
}
}
return o_2107;
}
c_2108 = (SEqS(k_2106, "royal") ? ((V)("#c9cfd3")) : GetC(P_2104, "w", ref _ic2109[364]));
InvokeC(Arr(Arr(((V)((-74D))), ((V)((-54D)))), Arr(((V)(74D)), ((V)((-54D)))), Arr(((V)((-74D))), ((V)(54D))), Arr(((V)(74D)), ((V)(54D)))), "forEach", ref _mc2124[384], Fn((V _arrowThis2143, int _argc2132, V _a2134, V _a2135, V _a2136, V _a2137, V[] _rest2133) => {
MC[] _mc2144 = _mc;
V x_2140 = default;
V z_2142 = default;
{ V _t2138 = ListOf(_a2134);
{ V _t2139 = GetIdx(_t2138, 0D);
x_2140 = _t2139; }
{ V _t2141 = GetIdx(_t2138, 1D);
z_2142 = _t2141; }
}
return PushC(o_2107, ref _mc2144[383], Call(box_11, V.Undef, x_2140, ((V)(0D)), z_2142, ((V)(9D)), ((V)(134D)), ((V)(9D)), c_2108, Lit(ref _sh[310], _ln[310], ((V)(1D)))));
}, 1, "", true));
InvokeC(Arr(((V)((-60D))), ((V)(60D))), "forEach", ref _mc2124[386], Fn((V _arrowThis2152, int _argc2145, V z_2151, V _a2148, V _a2149, V _a2150, V[] _rest2146) => {
MC[] _mc2153 = _mc;
return PushC(o_2107, ref _mc2153[385], Call(slabX_16, V.Undef, ((V)(0D)), ((V)(128D)), z_2151, ((V)(166D)), ((V)(8D)), ((V)(6D)), c_2108, Lit(ref _sh[311], _ln[311], ((V)(1D)))));
}, 1, "", true));
{
double i_2154 = 0;
i_2154 = 0D;
while (true) {
if (!((i_2154 < 8D))) break;
PushC(o_2107, ref _mc2124[387], Call(box_11, V.Undef, ((V)(((-70D) + (i_2154 * 20D)))), ((V)(136D)), ((V)(0D)), ((V)((SEqS(k_2106, "royal") ? 14D : 5D))), ((V)(4D)), ((V)(132D)), Call(shade_23, V.Undef, c_2108, ((V)(1.06))), Lit(ref _sh[312], _ln[312], ((V)(1D)))));
i_2154++;
}
}
if (SEqS(k_2106, "mod")) {
{
double i_2156 = 0;
i_2156 = 0D;
while (true) {
if (!((i_2156 < 14D))) break;
PushC(o_2107, ref _mc2124[388], Call(ball_14, V.Undef, ((V)(((-70D) + ((i_2156 * 37D) % 140D)))), ((V)((108D + ((i_2156 % 3D) * 8D)))), ((V)(((-54D) + ((i_2156 * 53D) % 108D)))), ((V)(6D)), ((V)((NumTruthy((i_2156 % 2D)) ? "#b9a6e0" : "#9a86d0"))), Lit(ref _sh[313], _ln[313], ((V)(1.6)), ((V)(3D)), ((V)(8D)))));
i_2156++;
}
}
}
if (SEqS(k_2106, "royal")) {
InvokeC(o_2107, "push", ref _mc2124[389], Call(slab_15, V.Undef, ((V)((-74D))), ((V)(20D)), ((V)(56D)), ((V)(14D)), ((V)(108D)), ((V)(2D)), ((V)("#f4efe6")), Lit(ref _sh[314], _ln[314], ((V)(3D)), ((V)(1D)))), Call(slab_15, V.Undef, ((V)(74D)), ((V)(20D)), ((V)(56D)), ((V)(14D)), ((V)(108D)), ((V)(2D)), ((V)("#f4efe6")), Lit(ref _sh[315], _ln[315], ((V)(3D)), ((V)(1D)))));
}
return o_2107;
return default;
}, 1, "build", true));
}, 1, "pergola", true)).Put("firepit", Fn((V _arrowThis2165, int _argc2158, V S_2164, V _a2161, V _a2162, V _a2163, V[] _rest2159) => {
return Lit(ref _sh[330], _ln[330], ((V)(90D)), ((V)(90D)), ((V)(1D)), Fn((V _arrowThis2172, int _argc2166, V _a2168, V _a2169, V _a2170, V _a2171, V[] _rest2167) => {
return Lit(ref _sh[317], _ln[317], ((V)(26D)), ((V)(60D)));
}, 0, "glow", true), Fn((V _arrowThis2180, int _argc2173, V c_2179, V _a2176, V _a2177, V _a2178, V[] _rest2174) => {
MC[] _mc2182 = _mc;
IC[] _ic2181 = _ic;
return InvokeC(H_46, "fire", ref _mc2182[390], c_2179, GetC(S_2164, "_fl", ref _ic2181[365]));
}, 1, "fx", true), Fn((V _arrowThis2190, int _argc2183, V P_2189, V _a2186, V _a2187, V _a2188, V[] _rest2184) => {
MC[] _mc2211 = _mc;
IC[] _ic2195 = _ic;
V k_2191 = default;
V o_2192 = default;
V FL_2193 = default;
V fl_2194 = default;
k_2191 = GetC(S_2164, "k", ref _ic2195[366]);
o_2192 = Arr();
FL_2193 = SetC(S_2164, "_fl", Arr(), ref _ic2195[367]);
fl_2194 = Fn((V _arrowThis2206, int _argc2196, V x_2202, V y_2203, V z_2204, V s_2205, V[] _rest2197) => {
MC[] _mc2207 = _mc;
return PushC(FL_2193, ref _mc2207[391], Arr(x_2202, y_2203, z_2204, s_2205));
}, 4, "", true);
if (SEqS(k_2191, "junk")) {
{
double i_2208 = 0;
i_2208 = 0D;
while (true) {
if (!((i_2208 < 10D))) break;
double a_2210 = 0;
a_2210 = (((i_2208 / 10D) * PI_33) * 2D);
PushC(o_2192, ref _mc2211[392], Call(box_11, V.Undef, ((V)((FdLibm.Cos(a_2210) * 32D))), ((V)(0D)), ((V)((FdLibm.Sin(a_2210) * 26D))), ((V)(18D)), ((V)(9D)), ((V)(10D)), ((V)((NumTruthy((i_2208 % 3D)) ? "#b8664a" : "#a85a40"))), Lit(ref _sh[318], _ln[318], ((V)(1D)), ((V)((-a_2210))))));
i_2208++;
}
}
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _mc2211[394], Fn((V _arrowThis2219, int _argc2212, V i_2218, V _a2215, V _a2216, V _a2217, V[] _rest2213) => {
MC[] _mc2220 = _mc;
return PushC(o_2192, ref _mc2220[393], Call(cyl_13, V.Undef, ((V)(((-8D) + (ToNum(i_2218) * 8D)))), ((V)(0D)), ((V)(0D)), ((V)(2D)), ((V)(22D)), ((V)("#8a5a34")), Lit(ref _sh[319], _ln[319], ((V)(6D)))));
}, 1, "", true));
Call(fl_2194, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(0D)), ((V)(1D)));
return o_2192;
}
if (SEqS(k_2191, "cot")) {
InvokeSpread(o_2192, "push", new ArrBuilder().Spread(Call(legs4_41, V.Undef, ((V)(26D)), ((V)(26D)), ((V)(14D)), ((V)("#3e3e42")), ((V)(2D)))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(0D)), ((V)(40D)), ((V)(16D)), ((V)("#3e3e42")), Lit(ref _sh[320], _ln[320], ((V)(20D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.5))), Arr(((V)(16D)), ((V)(0D)), ((V)(1D)))), ((V)("metal"))))).V);
Call(fl_2194, V.Undef, ((V)((-6D))), ((V)(24D)), ((V)(0D)), ((V)(1.1)));
Call(fl_2194, V.Undef, ((V)(8D)), ((V)(24D)), ((V)(4D)), ((V)(0.8)));
return o_2192;
}
if (SEqS(k_2191, "mod")) {
InvokeC(o_2192, "push", ref _mc2211[395], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(28D)), ((V)(30D)), ((V)("#c8693f")), Lit(ref _sh[321], _ln[321], ((V)(16D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(18D)), ((V)(0D)), ((V)(1D))), Arr(((V)(30D)), ((V)(0D)), ((V)(0.55)))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)(11D)), ((V)(60D)), ((V)("#c8693f")), Lit(ref _sh[322], _ln[322], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(60D)), ((V)(0D)), ((V)(0.7)))))), Call(box_11, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(22D)), ((V)(26D)), ((V)(18D)), ((V)(8D)), ((V)("#2c1c14")), Lit(ref _sh[323], _ln[323], ((V)(9D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)((-2D))), ((V)(0D)), ((V)(30D)), ((V)(4D)), ((V)("#3e3e42")), Lit(ref _sh[324], _ln[324], ((V)(16D)))));
Call(fl_2194, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(24D)), ((V)(0.7)));
return o_2192;
}
if (SEqS(k_2191, "royal")) {
InvokeC(o_2192, "push", ref _mc2211[396], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(110D)), ((V)(36D)), ((V)(60D)), ((V)("#a9a8a2")), Lit(ref _sh[325], _ln[325], ((V)(3D)), ((V)("cer")))), Call(box_11, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(0D)), ((V)(116D)), ((V)(4D)), ((V)(66D)), ((V)("#3e4046")), Lit(ref _sh[326], _ln[326], ((V)(3D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(0D)), ((V)(80D)), ((V)(3D)), ((V)(14D)), ((V)("#2c2d31")), Lit(ref _sh[327], _ln[327], ((V)(2D)))));
InvokeC(Arr(((V)((-30D))), ((V)((-10D))), ((V)(10D)), ((V)(30D))), "forEach", ref _mc2211[397], Fn((V _arrowThis2229, int _argc2221, V x_2227, V i_2228, V _a2225, V _a2226, V[] _rest2222) => {
return Call(fl_2194, V.Undef, x_2227, ((V)(42D)), ((V)(0D)), ((V)((0.8 + ((ToNum(i_2228) % 2D) * 0.2)))));
}, 2, "", true));
return o_2192;
}
InvokeC(o_2192, "push", ref _mc2211[398], Call(prismZ_22, V.Undef, ((V)((-10D))), ((V)(10D)), Arr(Arr(((V)((-12D))), ((V)(0D))), Arr(((V)(12D)), ((V)(0D))), Arr(((V)(6D)), ((V)(120D))), Arr(((V)((-6D))), ((V)(120D)))), ((V)("#2a2630")), Lit(ref _sh[328], _ln[328], ((V)("gloss")))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(40D)), ((V)(4D)), ((V)("#7ad8ff")), Lit(ref _sh[329], _ln[329], ((V)(18D)), ((V)(0.6)))));
Call(fl_2194, V.Undef, ((V)(0D)), ((V)(120D)), ((V)(0D)), ((V)(1.2)));
Call(fl_2194, V.Undef, ((V)(0D)), ((V)(128D)), ((V)(0D)), ((V)(0.8)));
return o_2192;
return default;
}, 1, "build", true));
}, 1, "firepit", true)).Put("bbq", Fn((V _arrowThis2237, int _argc2230, V S_2236, V _a2233, V _a2234, V _a2235, V[] _rest2231) => {
return Lit(ref _sh[357], _ln[357], ((V)(110D)), ((V)(60D)), Fn((V _arrowThis2245, int _argc2238, V c_2244, V _a2241, V _a2242, V _a2243, V[] _rest2239) => {
MC[] _mc2247 = _mc;
IC[] _ic2246 = _ic;
return InvokeC(H_46, "fire", ref _mc2247[399], c_2244, GetC(S_2236, "_fl", ref _ic2246[368]));
}, 1, "fx", true), Fn((V _arrowThis2255, int _argc2248, V P_2254, V _a2251, V _a2252, V _a2253, V[] _rest2249) => {
MC[] _mc2281 = _mc;
IC[] _ic2260 = _ic;
V k_2256 = default;
V o_2257 = default;
V FL_2258 = default;
V fl_2259 = default;
k_2256 = GetC(S_2236, "k", ref _ic2260[369]);
o_2257 = Arr();
FL_2258 = SetC(S_2236, "_fl", Arr(), ref _ic2260[370]);
fl_2259 = Fn((V _arrowThis2271, int _argc2261, V x_2267, V y_2268, V z_2269, V s_2270, V[] _rest2262) => {
MC[] _mc2272 = _mc;
return PushC(FL_2258, ref _mc2272[400], Arr(x_2267, y_2268, z_2269, ((V)((ToNum(s_2270) * 0.85)))));
}, 4, "", true);
if (SEqS(k_2256, "junk")) {
InvokeSpread(o_2257, "push", new ArrBuilder().Spread(Call(legs4_41, V.Undef, ((V)(16D)), ((V)(10D)), ((V)(8D)), ((V)("#6b6f74")), ((V)(2D)))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(50D)), ((V)(18D)), ((V)(30D)), ((V)("#7a6a5a")), Lit(ref _sh[331], _ln[331], ((V)(2D)), ((V)("metal"))))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(0D)), ((V)(52D)), ((V)(1.4)), ((V)(32D)), ((V)("#3a3a3e")), Lit(ref _sh[332], _ln[332], ((V)(1D))))).Add(Call(ball_14, V.Undef, ((V)((-10D))), ((V)(26D)), ((V)(0D)), ((V)(5D)), ((V)("#a0603a")), Lit(ref _sh[333], _ln[333], ((V)(0.5))))).Add(Call(ball_14, V.Undef, ((V)(8D)), ((V)(26D)), ((V)(4D)), ((V)(5D)), ((V)("#c08050")), Lit(ref _sh[334], _ln[334], ((V)(0.5))))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(15.4)), ((V)(30D)), ((V)(6D)), ((V)(1D)), ((V)("#ff8a3a")), Call(em_34, V.Undef, Lit(ref _sh[335], _ln[335], ((V)(2D)), ((V)(0.6)))))).V);
return o_2257;
}
if (SEqS(k_2256, "mod")) {
InvokeSpread(o_2257, "push", new ArrBuilder().Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(104D)), ((V)(56D)), ((V)(54D)), ((V)("#c9d3d8")), Lit(ref _sh[336], _ln[336], ((V)(3D))))).Spread(InvokeC(Arr(((V)((-34D))), ((V)(0D)), ((V)(34D))), "map", ref _mc2281[401], Fn((V _arrowThis2280, int _argc2273, V x_2279, V _a2276, V _a2277, V _a2278, V[] _rest2274) => {
return Call(slab_15, V.Undef, x_2279, ((V)(6D)), ((V)(27.4)), ((V)(30D)), ((V)(40D)), ((V)(1D)), ((V)("#d5dde2")), Lit(ref _sh[337], _ln[337], ((V)(2D))));
}, 1, "", true))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(56D)), ((V)(0D)), ((V)(70D)), ((V)(4D)), ((V)(54D)), ((V)("#9aa3a8")), Lit(ref _sh[338], _ln[338], ((V)(2D))))).Add(Call(solid_10, V.Undef, Lit(ref _sh[339], _ln[339], ((V)("x")), ((V)("rr")), Arr(((V)((-4D))), ((V)(70D))), ((V)(26D)), ((V)(14D)), ((V)(12D)), ((V)(0D)), Arr(Arr(((V)((-34D))), ((V)(0D))), Arr(((V)(34D)), ((V)(0D)))), ((V)("#c9d3d8"))))).Add(Call(slabX_16, V.Undef, ((V)(0D)), ((V)(72D)), ((V)(26D)), ((V)(50D)), ((V)(3D)), ((V)(3D)), ((V)("#3e4046")), Lit(ref _sh[340], _ln[340], ((V)(1.5))))).Add(Call(box_11, V.Undef, ((V)((-46D))), ((V)(56D)), ((V)(0D)), ((V)(22D)), ((V)(2D)), ((V)(50D)), ((V)("#9aa3a8")), Lit(ref _sh[341], _ln[341], ((V)(2D))))).Add(Call(box_11, V.Undef, ((V)(46D)), ((V)(56D)), ((V)(0D)), ((V)(22D)), ((V)(2D)), ((V)(50D)), ((V)("#9aa3a8")), Lit(ref _sh[342], _ln[342], ((V)(2D))))).Add(Call(cyl_13, V.Undef, ((V)((-50D))), ((V)(60D)), ((V)(34D)), ((V)(4D)), ((V)(3D)), ((V)("#3e4046")), Lit(ref _sh[343], _ln[343], ((V)(8D))))).V);
return o_2257;
}
if (SEqS(k_2256, "royal")) {
InvokeSpread(o_2257, "push", new ArrBuilder().Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(120D)), ((V)(60D)), ((V)(60D)), ((V)("#b9b4aa")), Lit(ref _sh[344], _ln[344], ((V)(3D)), ((V)("cer"))))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(60D)), ((V)(0D)), ((V)(124D)), ((V)(5D)), ((V)(64D)), ((V)("#3c3c40")), Lit(ref _sh[345], _ln[345], ((V)(3D))))).Add(Call(ball_14, V.Undef, ((V)(30D)), ((V)(65D)), ((V)((-6D))), ((V)(26D)), ((V)("#b8664a")), Lit(ref _sh[346], _ln[346], ((V)(1D)), ((V)(0.9)), ((V)(6D)), ((V)(16D))))).Add(Call(box_11, V.Undef, ((V)(30D)), ((V)(66D)), ((V)(18D)), ((V)(20D)), ((V)(14D)), ((V)(6D)), ((V)("#2c1c14")), Lit(ref _sh[347], _ln[347], ((V)(7D))))).Add(Call(box_11, V.Undef, ((V)((-30D))), ((V)(65D)), ((V)(0D)), ((V)(44D)), ((V)(2D)), ((V)(40D)), ((V)("#3a3a3e")), Lit(ref _sh[348], _ln[348], ((V)(2D))))).Spread(InvokeC(Arr(((V)((-48D))), ((V)((-30D))), ((V)((-12D)))), "map", ref _mc2281[402], Fn((V _arrowThis2289, int _argc2282, V x_2288, V _a2285, V _a2286, V _a2287, V[] _rest2283) => {
IC[] _ic2290 = _ic;
return Call(slab_15, V.Undef, x_2288, ((V)(10D)), ((V)(30.4)), ((V)(14D)), ((V)(40D)), ((V)(1D)), GetC(P_2254, "w", ref _ic2290[371]), Lit(ref _sh[349], _ln[349], ((V)(2D))));
}, 1, "", true))).V);
Call(fl_2259, V.Undef, ((V)(30D)), ((V)(66D)), ((V)(22D)), ((V)(0.7)));
return o_2257;
}
Invoke(o_2257, "push", Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(120D)), ((V)(60D)), ((V)(60D)), ((V)("#f1eee8")), Lit(ref _sh[350], _ln[350], ((V)(8D)), ((V)("cer")))), Call(box_11, V.Undef, ((V)(0D)), ((V)(60D)), ((V)(0D)), ((V)(124D)), ((V)(4D)), ((V)(64D)), ((V)("#2a2630")), Lit(ref _sh[351], _ln[351], ((V)(8D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(64D)), ((V)((-20D))), ((V)(100D)), ((V)(60D)), ((V)(4D)), ((V)("#cfe8f2")), Lit(ref _sh[352], _ln[352], ((V)(4D)), ((V)(0.4)))), Call(cyl_13, V.Undef, ((V)((-30D))), ((V)(64D)), ((V)(0D)), ((V)(14D)), ((V)(2D)), ((V)("#3a3c48")), Lit(ref _sh[353], _ln[353], ((V)(16D)))), Call(cyl_13, V.Undef, ((V)(20D)), ((V)(64D)), ((V)(0D)), ((V)(3D)), ((V)(40D)), ((V)("#c9d0d6")), Lit(ref _sh[354], _ln[354], ((V)(8D)))), Call(slabX_16, V.Undef, ((V)(20D)), ((V)(100D)), ((V)(0D)), ((V)(44D)), ((V)(3D)), ((V)(3D)), ((V)("#c9d0d6"))), Call(ball_14, V.Undef, ((V)(20D)), ((V)(92D)), ((V)(0D)), ((V)(8D)), ((V)("#c08050")), Lit(ref _sh[355], _ln[355], ((V)(1.6)))), Call(slab_15, V.Undef, ((V)((-30D))), ((V)(20D)), ((V)(30.4)), ((V)(40D)), ((V)(30D)), ((V)(1D)), ((V)("#8fe8ff")), Call(em_34, V.Undef, Lit(ref _sh[356], _ln[356], ((V)(4D)), ((V)(0.5))))));
return o_2257;
return default;
}, 1, "build", true));
}, 1, "bbq", true)).Put("bucket", Fn((V _arrowThis2298, int _argc2291, V S_2297, V _a2294, V _a2295, V _a2296, V[] _rest2292) => {
return Lit(ref _sh[366], _ln[366], ((V)(40D)), ((V)(40D)), ((V)(1D)), Fn((V _arrowThis2306, int _argc2299, V P_2305, V _a2302, V _a2303, V _a2304, V[] _rest2300) => {
MC[] _mc2311 = _mc;
IC[] _ic2310 = _ic;
V k_2307 = default;
V c_2308 = default;
V o_2309 = default;
k_2307 = GetC(S_2297, "k", ref _ic2310[372]);
c_2308 = (Truthy(InvokeC(NewRegExp(RX147, "cobalt|ceramic|barrel", ""), "test", ref _mc2311[404], GetC(S_2297, "nm", ref _ic2310[375]))) ? ((V)("#2f5fb0")) : (Truthy(InvokeC(NewRegExp(RX146, "galvanized|watering|rusty", ""), "test", ref _mc2311[403], GetC(S_2297, "nm", ref _ic2310[374]))) ? ((V)("#a9b0b4")) : (SEqS(k_2307, "junk") ? ((V)("#f1eee8")) : GetC(P_2305, "a", ref _ic2310[373]))));
o_2309 = Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(16D)), ((V)(34D)), c_2308, Lit(ref _sh[358], _ln[358], ((V)(16D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.85))), Arr(((V)(34D)), ((V)(0D)), ((V)(1D)))))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(34D)), ((V)(0D)), ((V)(17D)), ((V)(17D)), ((V)(2D)), ((V)(2D)), ((V)(0D)), ((V)((PI_33 * 2D))), Call(shade_23, V.Undef, c_2308, ((V)(1.1))), Lit(ref _sh[359], _ln[359], ((V)(16D)))));
if (Truthy(InvokeC(NewRegExp(RX148, "ceramic|barrel|cobalt", ""), "test", ref _mc2311[405], GetC(S_2297, "nm", ref _ic2310[376])))) {
InvokeC(o_2309, "push", ref _mc2311[406], Call(arcW_17, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)(16D)), ((V)(16D)), ((V)(1D)), ((V)(3D)), ((V)(0D)), ((V)((PI_33 * 2D))), WH_30, Lit(ref _sh[360], _ln[360], ((V)(16D)))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(24D)), ((V)(0D)), ((V)(17D)), ((V)(17D)), ((V)(1D)), ((V)(3D)), ((V)(0D)), ((V)((PI_33 * 2D))), WH_30, Lit(ref _sh[361], _ln[361], ((V)(16D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(34D)), ((V)(0D)), ((V)(16D)), ((V)(2D)), c_2308, Lit(ref _sh[362], _ln[362], ((V)(16D)))));
} else {
PushC(o_2309, ref _mc2311[407], Call(arcW_17, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)(18D)), ((V)(18D)), ((V)(0.8)), ((V)(0.8)), ((V)(PI_33)), ((V)((PI_33 * 2D))), ((V)("#6b6f74")), Lit(ref _sh[363], _ln[363], ((V)(8D)))));
}
if (Truthy(InvokeC(NewRegExp(RX149, "watering", ""), "test", ref _mc2311[408], GetC(S_2297, "nm", ref _ic2310[377])))) {
InvokeC(o_2309, "push", ref _mc2311[409], Call(cyl_13, V.Undef, ((V)(20D)), ((V)(6D)), ((V)(0D)), ((V)(2.4)), ((V)(30D)), c_2308, Lit(ref _sh[364], _ln[364], ((V)(6D)), ((V)(0D)))), Call(box_11, V.Undef, ((V)(26D)), ((V)(30D)), ((V)(0D)), ((V)(8D)), ((V)(4D)), ((V)(8D)), c_2308, Lit(ref _sh[365], _ln[365], ((V)(2D)))));
}
return o_2309;
return default;
}, 1, "build", true));
}, 1, "bucket", true)).Put("stump", Fn((V _arrowThis2319, int _argc2312, V S_2318, V _a2315, V _a2316, V _a2317, V[] _rest2313) => {
return Lit(ref _sh[372], _ln[372], ((V)(46D)), ((V)(46D)), ((V)(1D)), Fn((V _arrowThis2327, int _argc2320, V P_2326, V _a2323, V _a2324, V _a2325, V[] _rest2321) => {
return Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(20D)), ((V)(36D)), ((V)("#8a5a34")), Lit(ref _sh[367], _ln[367], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.25))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))), Arr(((V)(36D)), ((V)(0D)), ((V)(1D)))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(0D)), ((V)(20D)), ((V)(1D)), ((V)("#e6c48e")), Lit(ref _sh[368], _ln[368], ((V)(14D)))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(36.6)), ((V)(0D)), ((V)(12D)), ((V)(12D)), ((V)(1D)), ((V)(0.6)), ((V)(0D)), ((V)((PI_33 * 2D))), ((V)("#b8864e")), Lit(ref _sh[369], _ln[369], ((V)(12D)), ((V)(1D)))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(36.6)), ((V)(0D)), ((V)(6D)), ((V)(6D)), ((V)(1D)), ((V)(0.6)), ((V)(0D)), ((V)((PI_33 * 2D))), ((V)("#b8864e")), Lit(ref _sh[370], _ln[370], ((V)(10D)), ((V)(1D)))), Call(ball_14, V.Undef, ((V)(10D)), ((V)(34D)), ((V)(14D)), ((V)(4D)), ((V)("#6fbf54")), Lit(ref _sh[371], _ln[371], ((V)(0.5)), ((V)(3D)))));
}, 1, "build", true));
}, 1, "stump", true)).Put("tirebed", Fn((V _arrowThis2335, int _argc2328, V S_2334, V _a2331, V _a2332, V _a2333, V[] _rest2329) => {
return Lit(ref _sh[377], _ln[377], ((V)(60D)), ((V)(60D)), ((V)(1D)), Fn((V _arrowThis2343, int _argc2336, V P_2342, V _a2339, V _a2340, V _a2341, V[] _rest2337) => {
MC[] _mc2357 = _mc;
return new ArrBuilder().Add(Call(arcW_17, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(28D)), ((V)(28D)), ((V)(12D)), ((V)(14D)), ((V)(0D)), ((V)((PI_33 * 2D))), ((V)("#2c2d31")), Lit(ref _sh[373], _ln[373], ((V)(18D))))).Add(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(17D)), ((V)(12D)), ((V)("#5a3a20")), Lit(ref _sh[374], _ln[374], ((V)(14D))))).Spread(InvokeC(Arr(Arr(((V)((-6D))), ((V)(0D))), Arr(((V)(6D)), ((V)(4D))), Arr(((V)(0D)), ((V)((-6D))))), "map", ref _mc2357[410], Fn((V _arrowThis2356, int _argc2344, V _a2346, V i_2350, V _a2348, V _a2349, V[] _rest2345) => {
V x_2353 = default;
V z_2355 = default;
{ V _t2351 = ListOf(_a2346);
{ V _t2352 = GetIdx(_t2351, 0D);
x_2353 = _t2352; }
{ V _t2354 = GetIdx(_t2351, 1D);
z_2355 = _t2354; }
}
return Call(ball_14, V.Undef, x_2353, ((V)(12D)), z_2355, ((V)(6D)), GetK(Arr(((V)("#5fa84a")), ((V)("#6fbf54")), ((V)("#4f9a3e"))), i_2350), Lit(ref _sh[375], _ln[375], ((V)(1.4)), ((V)(3D)), ((V)(8D))));
}, 2, "", true))).Add(Call(ball_14, V.Undef, ((V)(8D)), ((V)(18D)), ((V)((-2D))), ((V)(3D)), ((V)("#f2c94c")), Lit(ref _sh[376], _ln[376], ((V)(3D))))).V;
}, 1, "build", true));
}, 1, "tirebed", true)).Put("linens", Fn((V _arrowThis2365, int _argc2358, V S_2364, V _a2361, V _a2362, V _a2363, V[] _rest2359) => {
return Lit(ref _sh[381], _ln[381], ((V)(90D)), ((V)(60D)), Fn((V _arrowThis2373, int _argc2366, V P_2372, V _a2369, V _a2370, V _a2371, V[] _rest2367) => {
MC[] _mc2379 = _mc;
IC[] _ic2378 = _ic;
V k_2374 = default;
V a_2375 = default;
V b_2376 = default;
V o_2377 = default;
k_2374 = GetC(S_2364, "k", ref _ic2378[378]);
a_2375 = GetC(P_2372, "a", ref _ic2378[379]);
b_2376 = GetC(P_2372, "b", ref _ic2378[380]);
o_2377 = Arr(Call(cush_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(90D)), ((V)(10D)), ((V)(56D)), a_2375), Call(cush_12, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)(86D)), ((V)(10D)), ((V)(52D)), Call(shade_23, V.Undef, a_2375, ((V)(1.08)))), Call(cush_12, V.Undef, ((V)(0D)), ((V)(20D)), ((V)(2D)), ((V)(80D)), ((V)(8D)), ((V)(46D)), b_2376));
InvokeC(o_2377, "push", ref _mc2379[411], Call(pillowZ_20, V.Undef, ((V)((-18D))), ((V)(28D)), ((V)((-6D))), ((V)(40D)), ((V)(26D)), ((V)(14D)), (SEqS(k_2374, "junk") ? ((V)("#e8e2d4")) : WH_30)), Call(pillowZ_20, V.Undef, ((V)(20D)), ((V)(28D)), ((V)((-4D))), ((V)(40D)), ((V)(26D)), ((V)(14D)), (SEqS(k_2374, "junk") ? ((V)("#d8d2c4")) : Call(shade_23, V.Undef, b_2376, ((V)(1.15))))));
if (Truthy(((SEqS(k_2374, "mod") ? V.True : V.False) is var _t2380 && Truthy(_t2380) ? _t2380 : InvokeC(NewRegExp(RX150, "knit", ""), "test", ref _mc2379[412], GetC(S_2364, "nm", ref _ic2378[381]))))) {
{
double i_2381 = 0;
i_2381 = 0D;
while (true) {
if (!((i_2381 < 4D))) break;
PushC(o_2377, ref _mc2379[413], Call(cyl_13, V.Undef, ((V)(((-30D) + (i_2381 * 20D)))), ((V)(20D)), ((V)(24D)), ((V)(4D)), ((V)(2D)), Call(shade_23, V.Undef, b_2376, ((V)(0.9))), Lit(ref _sh[378], _ln[378], ((V)(8D)), ((V)(3D)))));
i_2381++;
}
}
}
if (SEqS(k_2374, "royal")) {
PushC(o_2377, ref _mc2379[414], Call(box_11, V.Undef, ((V)(0D)), ((V)(26D)), ((V)(24D)), ((V)(82D)), ((V)(1.4)), ((V)(2D)), GOLD_27, Lit(ref _sh[379], _ln[379], ((V)(0.6)))));
}
if (SEqS(k_2374, "candy")) {
PushC(o_2377, ref _mc2379[415], Call(ball_14, V.Undef, ((V)(0D)), ((V)((-12D))), ((V)(0D)), ((V)(18D)), ((V)("#8fe8ff")), Call(em_34, V.Undef, Lit(ref _sh[380], _ln[380], ((V)(2D)), ((V)(0.3)), ((V)(0.35))))));
}
return o_2377;
return default;
}, 1, "build", true));
}, 1, "linens", true)).Put("garmrack", Fn((V _arrowThis2390, int _argc2383, V S_2389, V _a2386, V _a2387, V _a2388, V[] _rest2384) => {
return Lit(ref _sh[388], _ln[388], ((V)(110D)), ((V)(46D)), Fn((V _arrowThis2398, int _argc2391, V P_2397, V _a2394, V _a2395, V _a2396, V[] _rest2392) => {
MC[] _mc2410 = _mc;
V o_2399 = default;
o_2399 = Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(100D)), ((V)(3D)), ((V)(40D)), ((V)("#6b6f74")), Lit(ref _sh[382], _ln[382], ((V)(2D)))), Call(cyl_13, V.Undef, ((V)((-48D))), ((V)(3D)), ((V)(0D)), ((V)(1.8)), ((V)(130D)), ((V)("#9aa1a6")), Lit(ref _sh[383], _ln[383], ((V)(6D)))), Call(cyl_13, V.Undef, ((V)(48D)), ((V)(3D)), ((V)(0D)), ((V)(1.8)), ((V)(130D)), ((V)("#9aa1a6")), Lit(ref _sh[384], _ln[384], ((V)(6D)))), Call(slabX_16, V.Undef, ((V)(0D)), ((V)(132D)), ((V)(0D)), ((V)(100D)), ((V)(2.4)), ((V)(2.4)), ((V)("#9aa1a6")), Lit(ref _sh[385], _ln[385], ((V)(1D)))));
InvokeC(Arr(((V)("#5b8fd0")), ((V)("#e3946a")), ((V)("#9fb58c")), ((V)("#f2c94c"))), "forEach", ref _mc2410[417], Fn((V _arrowThis2408, int _argc2400, V c_2406, V i_2407, V _a2404, V _a2405, V[] _rest2401) => {
MC[] _mc2409 = _mc;
return InvokeC(o_2399, "push", ref _mc2409[416], Call(slab_15, V.Undef, ((V)(((-30D) + (ToNum(i_2407) * 20D)))), ((V)(70D)), ((V)(((ToNum(i_2407) % 2D) * 2D))), ((V)(18D)), ((V)(56D)), ((V)(4D)), c_2406, Lit(ref _sh[386], _ln[386], ((V)(4D)), ((V)(1D)), ((V)("fab")))), Call(cyl_13, V.Undef, ((V)(((-30D) + (ToNum(i_2407) * 20D)))), ((V)(126D)), ((V)(0D)), ((V)(0.6)), ((V)(6D)), ((V)("#6b6f74")), Lit(ref _sh[387], _ln[387], ((V)(4D)))));
}, 2, "", true));
return o_2399;
return default;
}, 1, "build", true));
}, 1, "garmrack", true)).Put("cheval", Fn((V _arrowThis2418, int _argc2411, V S_2417, V _a2414, V _a2415, V _a2416, V[] _rest2412) => {
return Lit(ref _sh[395], _ln[395], ((V)(70D)), ((V)(40D)), Fn((V _arrowThis2426, int _argc2419, V P_2425, V _a2422, V _a2423, V _a2424, V[] _rest2420) => {
MC[] _mc2431 = _mc;
IC[] _ic2430 = _ic;
V k_2427 = default;
V fr_2428 = default;
V o_2429 = default;
k_2427 = GetC(S_2417, "k", ref _ic2430[382]);
fr_2428 = (Truthy(((SEqS(k_2427, "royal") ? V.True : V.False) is var _t2432 && Truthy(_t2432) ? _t2432 : InvokeC(NewRegExp(RX151, "gild|brass|gold", ""), "test", ref _mc2431[418], GetC(S_2417, "nm", ref _ic2430[384])))) ? GOLD_27 : (SEqS(k_2427, "candy") ? ((V)("#d5dde2")) : GetC(P_2425, "w", ref _ic2430[383])));
o_2429 = Arr();
if (!SEqS(k_2427, "candy")) {
InvokeC(o_2429, "push", ref _mc2431[419], Call(prism_21, V.Undef, ((V)((-28D))), ((V)((-24D))), Arr(Arr(((V)((-16D))), ((V)(0D))), Arr(((V)((-12D))), ((V)(0D))), Arr(((V)(0D)), ((V)(130D))), Arr(((V)((-4D))), ((V)(130D)))), fr_2428), Call(prism_21, V.Undef, ((V)(24D)), ((V)(28D)), Arr(Arr(((V)((-16D))), ((V)(0D))), Arr(((V)((-12D))), ((V)(0D))), Arr(((V)(0D)), ((V)(130D))), Arr(((V)((-4D))), ((V)(130D)))), fr_2428));
}
InvokeC(o_2429, "push", ref _mc2431[420], Call(slab_15, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(2D)), ((V)(50D)), ((V)(140D)), ((V)(5D)), fr_2428, Lit(ref _sh[389], _ln[389], ((V)(((SEqS(k_2427, "mod") || SEqS(k_2427, "royal")) ? 25D : 6D))), ((V)(6D)))), Call(slab_15, V.Undef, ((V)(0D)), ((V)(18D)), ((V)(4.8)), ((V)(42D)), ((V)(132D)), ((V)(0.8)), ((V)("#cfe8f2")), Lit(ref _sh[390], _ln[390], ((V)(((SEqS(k_2427, "mod") || SEqS(k_2427, "royal")) ? 21D : 4D))), ((V)(4D)), ((V)("gloss")))), Call(slab_15, V.Undef, ((V)((-10D))), ((V)(60D)), ((V)(5.4)), ((V)(8D)), ((V)(60D)), ((V)(0.4)), WH_30, Lit(ref _sh[391], _ln[391], ((V)(3D)), ((V)(0.6)), ((V)(1D)))));
if (SEqS(k_2427, "royal")) {
InvokeC(o_2429, "push", ref _mc2431[421], Call(ball_14, V.Undef, ((V)(0D)), ((V)(152D)), ((V)(2D)), ((V)(7D)), GOLD_27), Call(slab_15, V.Undef, ((V)(0D)), ((V)(18D)), ((V)(5.2)), ((V)(42D)), ((V)(132D)), ((V)(0.4)), ((V)("#ffe9a0")), Call(em_34, V.Undef, Lit(ref _sh[392], _ln[392], ((V)(21D)), ((V)(4D)), ((V)(0.15))))));
}
if (SEqS(k_2427, "candy")) {
InvokeC(o_2429, "push", ref _mc2431[422], Call(slab_15, V.Undef, ((V)(0D)), ((V)(18D)), ((V)(5.6)), ((V)(42D)), ((V)(132D)), ((V)(0.4)), ((V)("#8fe8ff")), Call(em_34, V.Undef, Lit(ref _sh[393], _ln[393], ((V)(4D)), ((V)(4D)), ((V)(0.3))))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(2D)), ((V)(22D)), ((V)(4D)), ((V)("#3a3c48")), Lit(ref _sh[394], _ln[394], ((V)(16D)))));
}
return o_2429;
return default;
}, 1, "build", true));
}, 1, "cheval", true)).Put("decks", Fn((V _arrowThis2440, int _argc2433, V S_2439, V _a2436, V _a2437, V _a2438, V[] _rest2434) => {
return Lit(ref _sh[409], _ln[409], ((V)(110D)), ((V)(56D)), Fn((V _arrowThis2447, int _argc2441, V _a2443, V _a2444, V _a2445, V _a2446, V[] _rest2442) => {
IC[] _ic2448 = _ic;
return (SEqS(GetC(S_2439, "k", ref _ic2448[385]), "candy") ? Lit(ref _sh[396], _ln[396], ((V)(60D)), ((V)(70D)), ((V)("url(#gNeon)"))) : V.Null);
}, 0, "glow", true), Fn((V _arrowThis2456, int _argc2449, V P_2455, V _a2452, V _a2453, V _a2454, V[] _rest2450) => {
MC[] _mc2471 = _mc;
IC[] _ic2462 = _ic;
V k_2457 = default;
V c_2458 = default;
V o_2459 = default;
double n_2460 = 0;
V xs_2461 = default;
k_2457 = GetC(S_2439, "k", ref _ic2462[386]);
c_2458 = ((V)((SEqS(k_2457, "royal") ? "#2c2d31" : (SEqS(k_2457, "cot") ? "#3e4046" : "#2c2d31"))));
o_2459 = Arr();
if (SEqS(k_2457, "cot")) {
InvokeSpread(o_2459, "push", new ArrBuilder().Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(70D)), ((V)(5D)), ((V)(40D)), c_2458, Lit(ref _sh[397], _ln[397], ((V)(4D))))).Spread(InvokeC(Arr(((V)((-22D))), ((V)(22D))), "map", ref _mc2471[423], Fn((V _arrowThis2470, int _argc2463, V x_2469, V _a2466, V _a2467, V _a2468, V[] _rest2464) => {
return Call(cyl_13, V.Undef, x_2469, ((V)(5D)), ((V)((-2D))), ((V)(11D)), ((V)(1.6)), ((V)("#555860")), Lit(ref _sh[398], _ln[398], ((V)(16D))));
}, 1, "", true))).Spread(InvokeC(Arr(((V)((-12D))), ((V)((-4D))), ((V)(4D)), ((V)(12D))), "map", ref _mc2471[424], Fn((V _arrowThis2479, int _argc2472, V x_2478, V _a2475, V _a2476, V _a2477, V[] _rest2473) => {
return Call(slab_15, V.Undef, x_2478, ((V)(5D)), ((V)(10D)), ((V)(4D)), ((V)(6D)), ((V)(4D)), GetIdx(NE_26, ((ToNum(Add(x_2478, ((V)(12D)))) / 8D) % 6D)), Lit(ref _sh[399], _ln[399], ((V)(1D)), ((V)(1D))));
}, 1, "", true))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(5D)), ((V)((-16D))), ((V)(50D)), ((V)(1D)), ((V)(8D)), ((V)("#6b6f74")), Lit(ref _sh[400], _ln[400], ((V)(1D))))).V);
return o_2459;
}
InvokeC(o_2459, "push", ref _mc2471[425], Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(110D)), ((V)(40D)), ((V)(54D)), ((V)((SEqS(k_2457, "royal") ? "#3e4046" : "#555860"))), Lit(ref _sh[401], _ln[401], ((V)(3D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(0D)), ((V)(112D)), ((V)(6D)), ((V)(56D)), c_2458, Lit(ref _sh[402], _ln[402], ((V)(4D)))));
n_2460 = (SEqS(k_2457, "royal") ? 4D : 2D);
xs_2461 = ((n_2460 == 4D) ? Arr(((V)((-42D))), ((V)((-18D))), ((V)(18D)), ((V)(42D))) : Arr(((V)((-30D))), ((V)(30D))));
InvokeC(xs_2461, "forEach", ref _mc2471[427], Fn((V _arrowThis2487, int _argc2480, V x_2486, V _a2483, V _a2484, V _a2485, V[] _rest2481) => {
MC[] _mc2488 = _mc;
return InvokeC(o_2459, "push", ref _mc2488[426], Call(cyl_13, V.Undef, x_2486, ((V)(46D)), ((V)(0D)), ((V)(((n_2460 == 4D) ? 10D : 15D))), ((V)(2D)), ((V)("#1d1d20")), Lit(ref _sh[403], _ln[403], ((V)(16D)))), Call(cyl_13, V.Undef, x_2486, ((V)(48D)), ((V)(0D)), ((V)(3D)), ((V)(0.6)), (SEqS(k_2457, "royal") ? GOLD_27 : ((V)("#d9483b"))), Lit(ref _sh[404], _ln[404], ((V)(8D)))));
}, 1, "", true));
InvokeSpread(o_2459, "push", new ArrBuilder().Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(46D)), ((V)(0D)), ((V)(((n_2460 == 4D) ? 14D : 22D))), ((V)(3D)), ((V)(40D)), (SEqS(k_2457, "royal") ? GOLD_27 : ((V)("#3e4046"))), Lit(ref _sh[405], _ln[405], ((V)(2D))))).Spread(InvokeC(Arr(((V)((-6D))), ((V)(0D)), ((V)(6D))), "map", ref _mc2471[428], Fn((V _arrowThis2496, int _argc2489, V x_2495, V _a2492, V _a2493, V _a2494, V[] _rest2490) => {
return Call(slab_15, V.Undef, x_2495, ((V)(46D)), ((V)(14D)), ((V)(2D)), ((V)(6D)), ((V)(2D)), ((V)("#d5dde2")), Lit(ref _sh[406], _ln[406], ((V)(1D))));
}, 1, "", true))).V);
if (SEqS(k_2457, "candy")) {
InvokeSpread(o_2459, "push", new ArrBuilder().Spread(InvokeC(Arr(((V)((-30D))), ((V)(0D)), ((V)(30D))), "map", ref _mc2471[429], Fn((V _arrowThis2505, int _argc2497, V x_2503, V i_2504, V _a2501, V _a2502, V[] _rest2498) => {
return Call(slab_15, V.Undef, x_2503, ((V)(56D)), ((V)((-10D))), ((V)(26D)), ((V)(30D)), ((V)(0.6)), GetIdx(NE_26, (ToNum(i_2504) * 2D)), Call(em_34, V.Undef, Lit(ref _sh[407], _ln[407], ((V)(3D)), ((V)(0.6)))));
}, 2, "", true))).V);
}
if (SEqS(k_2457, "mod")) {
PushC(o_2459, ref _mc2471[430], Call(slab_15, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(27.4)), ((V)(100D)), ((V)(30D)), ((V)(1D)), ((V)("#8f7bff")), Call(em_34, V.Undef, Lit(ref _sh[408], _ln[408], ((V)(3D)), ((V)(0.5))))));
}
return o_2459;
return default;
}, 1, "build", true));
}, 1, "decks", true)).Put("fan", Fn((V _arrowThis2513, int _argc2506, V S_2512, V _a2509, V _a2510, V _a2511, V[] _rest2507) => {
return Lit(ref _sh[415], _ln[415], ((V)(50D)), ((V)(40D)), Fn((V _arrowThis2521, int _argc2514, V P_2520, V _a2517, V _a2518, V _a2519, V[] _rest2515) => {
MC[] _mc2525 = _mc;
IC[] _ic2526 = _ic;
V o_2522 = default;
o_2522 = Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(16D)), ((V)(4D)), ((V)("#d8d2c6")), Lit(ref _sh[410], _ln[410], ((V)(14D)))), Call(cyl_13, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(2.4)), ((V)(70D)), ((V)("#d8d2c6")), Lit(ref _sh[411], _ln[411], ((V)(8D)))), Call(disc_18, V.Undef, ((V)(0D)), ((V)(86D)), ((V)((-4D))), ((V)(18D)), ((V)(8D)), ((V)("#d8d2c6")), Lit(ref _sh[412], _ln[412], ((V)(0.5)))), Call(disc_18, V.Undef, ((V)(0D)), ((V)(86D)), ((V)(4D)), ((V)(5D)), ((V)(3D)), ((V)("#9aa1a6"))));
{
double i_2523 = 0;
i_2523 = 0D;
while (true) {
if (!((i_2523 < 4D))) break;
PushC(o_2522, ref _mc2525[431], Call(slab_15, V.Undef, ((V)((FdLibm.Cos((((i_2523 * PI_33) / 2D) + 0.4)) * 9D))), ((V)(((86D + (FdLibm.Sin((((i_2523 * PI_33) / 2D) + 0.4)) * 9D)) - 3D))), ((V)(2D)), ((V)(10D)), ((V)(6D)), ((V)(0.6)), ((V)("#9fd2f2")), Lit(ref _sh[413], _ln[413], ((V)(3D)))));
i_2523++;
}
}
if (Truthy(InvokeC(NewRegExp(RX152, "bubble", ""), "test", ref _mc2525[432], GetC(S_2512, "nm", ref _ic2526[387])))) {
InvokeC(Arr(Arr(((V)((-24D))), ((V)(100D)), ((V)(10D)), ((V)(7D))), Arr(((V)((-36D))), ((V)(116D)), ((V)(4D)), ((V)(5D))), Arr(((V)((-20D))), ((V)(124D)), ((V)(0D)), ((V)(4D)))), "forEach", ref _mc2525[434], Fn((V _arrowThis2542, int _argc2527, V _a2529, V _a2530, V _a2531, V _a2532, V[] _rest2528) => {
MC[] _mc2543 = _mc;
V x_2535 = default;
V y_2537 = default;
V z_2539 = default;
V r_2541 = default;
{ V _t2533 = ListOf(_a2529);
{ V _t2534 = GetIdx(_t2533, 0D);
x_2535 = _t2534; }
{ V _t2536 = GetIdx(_t2533, 1D);
y_2537 = _t2536; }
{ V _t2538 = GetIdx(_t2533, 2D);
z_2539 = _t2538; }
{ V _t2540 = GetIdx(_t2533, 3D);
r_2541 = _t2540; }
}
return PushC(o_2522, ref _mc2543[433], Call(ball_14, V.Undef, x_2535, y_2537, z_2539, r_2541, ((V)("#cfe8f2")), Lit(ref _sh[414], _ln[414], ((V)(0.55)), ((V)(4D)))));
}, 1, "", true));
}
return o_2522;
return default;
}, 1, "build", true));
}, 1, "fan", true)).Put("dart", Fn((V _arrowThis2551, int _argc2544, V S_2550, V _a2547, V _a2548, V _a2549, V[] _rest2545) => {
return Lit(ref _sh[419], _ln[419], ((V)(60D)), ((V)(8D)), Fn((V _arrowThis2559, int _argc2552, V P_2558, V _a2555, V _a2556, V _a2557, V[] _rest2553) => {
MC[] _mc2568 = _mc;
return new ArrBuilder().Add(Call(disc_18, V.Undef, ((V)(0D)), ((V)(70D)), ((V)((-4D))), ((V)(30D)), ((V)(4D)), ((V)("#2c2d31")))).Add(Call(disc_18, V.Undef, ((V)(0D)), ((V)(70D)), ((V)(0D)), ((V)(24D)), ((V)(0.6)), ((V)("#f2e6c8")))).Spread(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D)), ((V)(5D))), "map", ref _mc2568[435], Fn((V _arrowThis2567, int _argc2560, V i_2566, V _a2563, V _a2564, V _a2565, V[] _rest2561) => {
return Call(disc_18, V.Undef, ((V)(0D)), ((V)(70D)), ((V)((0.6 + (ToNum(i_2566) * 0.2)))), ((V)((24D - (ToNum(i_2566) * 4D)))), ((V)(0.2)), ((V)((NumTruthy((ToNum(i_2566) % 2D)) ? "#d9483b" : "#2f6a4c"))), Lit(ref _sh[416], _ln[416], ((V)(1D))));
}, 1, "", true))).Add(Call(disc_18, V.Undef, ((V)(0D)), ((V)(70D)), ((V)(1.8)), ((V)(2D)), ((V)(0.4)), ((V)("#d9483b")))).Add(Call(cyl_13, V.Undef, ((V)(8D)), ((V)(74D)), ((V)(4D)), ((V)(0.8)), ((V)(1D)), ((V)("#f2c94c")))).Add(Call(slab_15, V.Undef, ((V)(8D)), ((V)(72D)), ((V)(3D)), ((V)(1D)), ((V)(10D)), ((V)(6D)), ((V)("#f2c94c")), Lit(ref _sh[417], _ln[417], ((V)(0D))))).Add(Call(slab_15, V.Undef, ((V)(20D)), ((V)(60D)), ((V)((-3.6))), ((V)(16D)), ((V)(10D)), ((V)(0.4)), ((V)("#a0603a")), Lit(ref _sh[418], _ln[418], ((V)(2D)), ((V)(0.4))))).V;
}, 1, "build", true));
}, 1, "dart", true)).Put("holo", Fn((V _arrowThis2576, int _argc2569, V S_2575, V _a2572, V _a2573, V _a2574, V[] _rest2570) => {
return Lit(ref _sh[431], _ln[431], ((V)(70D)), ((V)(70D)), ((V)(1D)), Fn((V _arrowThis2583, int _argc2577, V _a2579, V _a2580, V _a2581, V _a2582, V[] _rest2578) => {
return Lit(ref _sh[420], _ln[420], ((V)(50D)), ((V)(70D)), ((V)("url(#gNeon)")));
}, 0, "glow", true), Fn((V _arrowThis2591, int _argc2584, V P_2590, V _a2587, V _a2588, V _a2589, V[] _rest2585) => {
MC[] _mc2593 = _mc;
IC[] _ic2594 = _ic;
V o_2592 = default;
o_2592 = Arr();
Call(holoBase_43, V.Undef, o_2592, ((V)(0D)), ((V)(28D)));
InvokeC(o_2592, "push", ref _mc2593[436], Call(cyl_13, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(22D)), ((V)(80D)), ((V)("#8fe8ff")), Call(em_34, V.Undef, Lit(ref _sh[421], _ln[421], Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(80D)), ((V)(0D)), ((V)(1.4)))), ((V)(0.2))))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)(26D)), ((V)(26D)), ((V)(1D)), ((V)(1.4)), ((V)(0D)), ((V)((PI_33 * 2D))), ((V)("#8fe8ff")), Call(em_34, V.Undef, Lit(ref _sh[422], _ln[422], ((V)(18D))))), Call(arcW_17, V.Undef, ((V)(0D)), ((V)(60D)), ((V)(0D)), ((V)(30D)), ((V)(30D)), ((V)(1D)), ((V)(1.4)), ((V)(0D)), ((V)((PI_33 * 2D))), ((V)("#b48cff")), Call(em_34, V.Undef, Lit(ref _sh[423], _ln[423], ((V)(18D))))));
if (Truthy(InvokeC(NewRegExp(RX153, "mascot|dancer|idol", ""), "test", ref _mc2593[437], GetC(S_2575, "nm", ref _ic2594[388])))) {
InvokeC(o_2592, "push", ref _mc2593[438], Call(ball_14, V.Undef, ((V)(0D)), ((V)(28D)), ((V)(0D)), ((V)(16D)), ((V)("#b48cff")), Call(em_34, V.Undef, Lit(ref _sh[424], _ln[424], ((V)(0.6))))), Call(ball_14, V.Undef, ((V)(0D)), ((V)(56D)), ((V)(0D)), ((V)(11D)), ((V)("#c9f4ff")), Call(em_34, V.Undef, Lit(ref _sh[425], _ln[425], ((V)(0.7))))));
} else {
if (Truthy(InvokeC(NewRegExp(RX154, "arena|sport", ""), "test", ref _mc2593[439], GetC(S_2575, "nm", ref _ic2594[389])))) {
InvokeC(o_2592, "push", ref _mc2593[440], Call(ball_14, V.Undef, ((V)(0D)), ((V)(34D)), ((V)(0D)), ((V)(10D)), ((V)("#ffd66b")), Call(em_34, V.Undef, Lit(ref _sh[426], _ln[426], ((V)(0.8))))), Call(cyl_13, V.Undef, ((V)(30D)), ((V)(0D)), ((V)((-20D))), ((V)(3D)), ((V)(70D)), ((V)("#c9d0d6")), Lit(ref _sh[427], _ln[427], ((V)(8D)))), Call(cyl_13, V.Undef, ((V)(30D)), ((V)(70D)), ((V)((-20D))), ((V)(6D)), ((V)(20D)), ((V)("#3e4046")), Lit(ref _sh[428], _ln[428], ((V)(10D)), ((V)(0D)))));
} else {
InvokeC(o_2592, "push", ref _mc2593[441], Call(ball_14, V.Undef, ((V)((-8D))), ((V)(30D)), ((V)(0D)), ((V)(9D)), ((V)("#c9f4ff")), Call(em_34, V.Undef, Lit(ref _sh[429], _ln[429], ((V)(0.7))))), Call(box_11, V.Undef, ((V)(8D)), ((V)(26D)), ((V)(4D)), ((V)(14D)), ((V)(22D)), ((V)(14D)), ((V)("#8f7bff")), Call(em_34, V.Undef, Lit(ref _sh[430], _ln[430], ((V)(0.5)), ((V)(2D))))), Call(ball_14, V.Undef, ((V)(4D)), ((V)(62D)), ((V)((-4D))), ((V)(6D)), ((V)("#ffd66b")), Call(em_34, V.Undef)));
}
}
return o_2592;
return default;
}, 1, "build", true));
}, 1, "holo", true)).Put("cups", Fn((V _arrowThis2602, int _argc2595, V S_2601, V _a2598, V _a2599, V _a2600, V[] _rest2596) => {
return Lit(ref _sh[438], _ln[438], ((V)(50D)), ((V)(40D)), Fn((V _arrowThis2610, int _argc2603, V P_2609, V _a2606, V _a2607, V _a2608, V[] _rest2604) => {
MC[] _mc2625 = _mc;
return new ArrBuilder().Add(Call(cyl_13, V.Undef, ((V)((-10D))), ((V)(0D)), ((V)(0D)), ((V)(6D)), ((V)(16D)), ((V)("#d9483b")), Lit(ref _sh[432], _ln[432], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.75))), Arr(((V)(16D)), ((V)(0D)), ((V)(1D))))))).Add(Call(cyl_13, V.Undef, ((V)((-10D))), ((V)(16D)), ((V)(0D)), ((V)(6D)), ((V)(1.4)), WH_30, Lit(ref _sh[433], _ln[433], ((V)(12D))))).Add(Call(cyl_13, V.Undef, ((V)(6D)), ((V)(0D)), ((V)(6D)), ((V)(6D)), ((V)(16D)), ((V)("#d9483b")), Lit(ref _sh[434], _ln[434], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.75))), Arr(((V)(16D)), ((V)(0D)), ((V)(1D))))))).Add(Call(cyl_13, V.Undef, ((V)(6D)), ((V)(16D)), ((V)(6D)), ((V)(6D)), ((V)(1.4)), WH_30, Lit(ref _sh[435], _ln[435], ((V)(12D))))).Add(Call(cyl_13, V.Undef, ((V)(8D)), ((V)(0D)), ((V)((-10D))), ((V)(6D)), ((V)(16D)), ((V)("#d9483b")), Lit(ref _sh[436], _ln[436], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.75))), Arr(((V)(16D)), ((V)(0D)), ((V)(1D)))), ((V)(0D))))).Spread(InvokeC(Arr(Arr(((V)(18D)), ((V)(4D)), ((V)("#a6f06a"))), Arr(((V)(22D)), ((V)(2D)), ((V)("#4fe0d0"))), Arr(((V)((-22D))), ((V)(6D)), ((V)("#ffd66b")))), "map", ref _mc2625[442], Fn((V _arrowThis2624, int _argc2611, V _a2613, V _a2614, V _a2615, V _a2616, V[] _rest2612) => {
V x_2619 = default;
V z_2621 = default;
V c_2623 = default;
{ V _t2617 = ListOf(_a2613);
{ V _t2618 = GetIdx(_t2617, 0D);
x_2619 = _t2618; }
{ V _t2620 = GetIdx(_t2617, 1D);
z_2621 = _t2620; }
{ V _t2622 = GetIdx(_t2617, 2D);
c_2623 = _t2622; }
}
return Call(box_11, V.Undef, x_2619, ((V)(0D)), z_2621, ((V)(3D)), ((V)(2D)), ((V)(22D)), c_2623, Call(em_34, V.Undef, Lit(ref _sh[437], _ln[437], ((V)(1.5)))));
}, 1, "", true))).V;
}, 1, "build", true));
}, 1, "cups", true)).Put("popbucket", Fn((V _arrowThis2633, int _argc2626, V S_2632, V _a2629, V _a2630, V _a2631, V[] _rest2627) => {
return Lit(ref _sh[444], _ln[444], ((V)(36D)), ((V)(36D)), ((V)(1D)), Fn((V _arrowThis2641, int _argc2634, V P_2640, V _a2637, V _a2638, V _a2639, V[] _rest2635) => {
MC[] _mc2645 = _mc;
V o_2642 = default;
o_2642 = Arr(Call(cyl_13, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(12D)), ((V)(26D)), WH_30, Lit(ref _sh[439], _ln[439], ((V)(16D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.75))), Arr(((V)(26D)), ((V)(0D)), ((V)(1D)))))));
{
double i_2643 = 0;
i_2643 = 0D;
while (true) {
if (!((i_2643 < 4D))) break;
PushC(o_2642, ref _mc2645[443], Call(slab_15, V.Undef, ((V)((FdLibm.Cos(((i_2643 * 0.5) - 0.8)) * 10.5))), ((V)(1D)), ((V)(((FdLibm.Sin(((i_2643 * 0.5) - 0.8)) * 10.5) + 0D))), ((V)(3.6)), ((V)(24D)), ((V)(0.4)), ((V)("#d9483b")), Lit(ref _sh[440], _ln[440], ((V)(0D)), ((V)(0D)))));
i_2643++;
}
}
{
double i_2646 = 0;
i_2646 = 0D;
while (true) {
if (!((i_2646 < 9D))) break;
PushC(o_2642, ref _mc2645[444], Call(ball_14, V.Undef, ((V)(((-8D) + ((i_2646 % 4D) * 5D)))), ((V)((25D + (System.Math.Floor((i_2646 / 4D)) * 3D)))), ((V)(((-4D) + ((i_2646 * 3D) % 9D)))), ((V)(3D)), ((V)((NumTruthy((i_2646 % 3D)) ? "#fff4d0" : "#f2d27a"))), Lit(ref _sh[441], _ln[441], ((V)(3D)), ((V)(8D)))));
i_2646++;
}
}
InvokeC(o_2642, "push", ref _mc2645[445], Call(box_11, V.Undef, ((V)(18D)), ((V)(0D)), ((V)(6D)), ((V)(14D)), ((V)(1D)), ((V)(8D)), ((V)("#f2c94c")), Lit(ref _sh[442], _ln[442], ((V)(1D)))), Call(box_11, V.Undef, ((V)(20D)), ((V)(1D)), ((V)(10D)), ((V)(14D)), ((V)(1D)), ((V)(8D)), ((V)("#e88a3a")), Lit(ref _sh[443], _ln[443], ((V)(1D)))));
return o_2642;
return default;
}, 1, "build", true));
}, 1, "popbucket", true)).V;
patch_45 = Fn((V _arrowThis2660, int _argc2648, V x_2654, V y_2655, V z_2656, V w_2657, V[] _rest2649) => {
V h_2658 = default;
V col_2659 = default;
h_2658 = (_argc2648 > 4 ? _rest2649[0] : V.Undef);
col_2659 = (_argc2648 > 5 ? _rest2649[1] : V.Undef);
return Call(box_11, V.Undef, x_2654, y_2655, z_2656, w_2657, h_2658, ((V)(1.2)), col_2659, Lit(ref _sh[445], _ln[445], ((V)(2D))));
}, 6, "", true);
H_46 = NewObj(6).Put("em", em_34).Put("patch", patch_45).Put("legs4", legs4_41).Put("metalOf", metalOf_42).Put("holoBase", holoBase_43).Put("fire", Fn((V _self2661, int _argc2662, V c_2668, V L_2669, V heater_2670, V _a2667, V[] _rest2663) => {
MC[] _mc2707 = _mc;
IC[] _ic2710 = _ic;
JsStrBuf f_2671 = null;
V OUT_2672 = default;
V MID_2673 = default;
V INN_2674 = default;
if (_self2661.IsNullish) _self2661 = GlobalV;
f_2671 = new JsStrBuf("");
OUT_2672 = ((V)("M-7 0C-9 -6 -6 -11 -3 -15C-3 -10 -1 -9 0 -13C1 -18 0 -21 -1 -25C4 -21 7 -15 5 -10C7 -11 8 -13 8 -15C10 -9 9 -3 7 0Z"));
MID_2673 = ((V)("M-5 0C-6 -5 -4 -8 -2 -11C-1 -8 0 -8 1 -11C4 -8 5 -4 4 0Z"));
INN_2674 = ((V)("M-3 0C-3.5 -3 -2 -5 -0.5 -7C0.5 -5 2 -4 2.4 0Z"));
InvokeC((L_2669 is var _t2706 && Truthy(_t2706) ? _t2706 : Arr()), "forEach", ref _mc2707[451], Fn((V _arrowThis2691, int _argc2675, V _a2677, V i_2681, V _a2679, V _a2680, V[] _rest2676) => {
MC[] _mc2696 = _mc;
IC[] _ic2697 = _ic;
V q_2692 = default;
double u_2693 = 0;
V d_2694 = default;
V b_2695 = default;
V x_2684 = default;
V y_2686 = default;
V z_2688 = default;
V s_2690 = default;
{ V _t2682 = ListOf(_a2677);
{ V _t2683 = GetIdx(_t2682, 0D);
x_2684 = _t2683; }
{ V _t2685 = GetIdx(_t2682, 1D);
y_2686 = _t2685; }
{ V _t2687 = GetIdx(_t2682, 2D);
z_2688 = _t2687; }
{ V _t2689 = GetIdx(_t2682, 3D);
s_2690 = _t2689; }
}
q_2692 = InvokeC(c_2668, "p", ref _mc2696[446], x_2684, y_2686, z_2688);
u_2693 = ((ToNum(GetC(c_2668, "k", ref _ic2697[390])) * ToNum(s_2690)) * 0.95);
d_2694 = InvokeC(((V)((0.5 + ((ToNum(i_2681) % 3D) * 0.14)))), "toFixed", ref _mc2696[447], ((V)(2D)));
b_2695 = InvokeC(((V)(((-ToNum(i_2681)) * 0.23))), "toFixed", ref _mc2696[448], ((V)(2D)));
f_2671.S("<g transform=\"translate(").V(Call(f1_25, V.Undef, GetI(q_2692, 0))).S(" ").V(Call(f1_25, V.Undef, GetI(q_2692, 1))).S(") scale(").V(Call(f1_25, V.Undef, ((V)(u_2693)))).S(")\"><ellipse cx=\"0\" cy=\"-9\" rx=\"15\" ry=\"13\" fill=\"#ffb347\" opacity=\"0.25\"><animate attributeName=\"opacity\" values=\"0.16;0.34;0.2;0.3;0.16\" dur=\"1.4s\" begin=\"").V(b_2695).S("s\" repeatCount=\"indefinite\"/></ellipse>").S("<g><animateTransform attributeName=\"transform\" type=\"scale\" values=\"1 1;0.9 1.16;1.07 0.9;0.96 1.1;1 1\" dur=\"").V(d_2694).S("s\" begin=\"").V(b_2695).S("s\" repeatCount=\"indefinite\"/><path d=\"").V(OUT_2672).S("\" fill=\"#ff7a22\"/><path d=\"").V(MID_2673).S("\" fill=\"#ffb53a\"/><path d=\"").V(INN_2674).S("\" fill=\"#fff1b0\"/></g>").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2696[449], Fn((V _arrowThis2705, int _argc2698, V j_2704, V _a2701, V _a2702, V _a2703, V[] _rest2699) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").N(((ToNum(j_2704) * 3D) - 3D)).S("\" cy=\"-14\" r=\"0.9\" fill=\"#ffd66b\"><animate attributeName=\"cy\" values=\"-12;-40\" dur=\"").N((1.4 + (ToNum(j_2704) * 0.3))).S("s\" begin=\"").N((((-ToNum(j_2704)) * 0.5) + ToNum(b_2695))).S("s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"1;0\" dur=\"").N((1.4 + (ToNum(j_2704) * 0.3))).S("s\" begin=\"").N((((-ToNum(j_2704)) * 0.5) + ToNum(b_2695))).S("s\" repeatCount=\"indefinite\"/></circle>").End()));
}, 1, "", true)), "join", ref _mc2696[450], ((V)("")))).S("</g>");
return default;
}, 2, "", true));
if (Truthy(heater_2670)) {
V q_2708 = default;
V u_2709 = default;
q_2708 = InvokeC(c_2668, "p", ref _mc2707[452], ((V)(0D)), ((V)(18D)), ((V)(29.4)));
u_2709 = GetC(c_2668, "k", ref _ic2710[391]);
f_2671.S("<rect x=\"").V(Call(f1_25, V.Undef, ((V)((ToNum(GetI(q_2708, 0)) - (10D * ToNum(u_2709))))))).S("\" y=\"").V(Call(f1_25, V.Undef, ((V)((ToNum(GetI(q_2708, 1)) - (7D * ToNum(u_2709))))))).S("\" width=\"").V(Call(f1_25, V.Undef, ((V)((20D * ToNum(u_2709)))))).S("\" height=\"").V(Call(f1_25, V.Undef, ((V)((13D * ToNum(u_2709)))))).S("\" rx=\"").V(Call(f1_25, V.Undef, ((V)((2D * ToNum(u_2709)))))).S("\" fill=\"#ff6a2a\"><animate attributeName=\"opacity\" values=\"0.35;0.85;0.5;0.8;0.35\" dur=\"2.2s\" repeatCount=\"indefinite\"/></rect>");
}
return Lit(ref _sh[446], _ln[446], ((V)(f_2671.Str)));
return default;
}, 3, "fire", false)).V;
M_47 = Lit(ref _sh[447], _ln[447], Arr(((V)("s:wall")), ((V)("s:floor")), ((V)("s:ceil")), ((V)("s:door")), ((V)("s:light")), Arr(((V)("s:ylight")), ((V)("neonSign@retro")), ((V)("sconce")), ((V)("sconce")), ((V)("crystal"))), Arr(((V)("sheet")), ((V)("wallTV")), ((V)("wallTV")), ((V)("projector")), ((V)("projector"))), ((V)("projDev")), Arr(((V)("speaker*0.7")), ((V)("sub")), ((V)("speaker")), ((V)("spkTower")), ((V)("speaker"))), Arr(((V)("chaise")), ((V)("sofa")), ((V)("sofa")), ((V)("longSofa")), ((V)("pit"))), Arr(((V)("chair")), ((V)("pouf")), ((V)("armchair")), ((V)("armchair")), ((V)("armchair"))), ((V)("petbed")), ((V)("coffee")), Arr(((V)("tray")), ((V)("tray")), ((V)("bistro")), ((V)("bistro")), ((V)("cart"))), ((V)("popcorn")), Arr(((V)("icechest")), ((V)("minifridge")), ((V)("minifridge+glass@retro")), ((V)("minifridge+glass")), ((V)("minifridge+glass"))), Arr(((V)("shelf")), ((V)("bookcase")), ((V)("tvstand")), ((V)("bookcase")), ((V)("holo"))), Arr(((V)("rug2.oval")), ((V)("rug2.runner")), ((V)("rug2.shag")), ((V)("rug2")), ((V)("rug2.spiral"))), Arr(((V)("poster.movie")), ((V)("gallery")), ((V)("poster.movie")), ((V)("gallery")), ((V)("gallery"))), Arr(((V)("tbBox")), ((V)("popbucket")), ((V)("tbBooks")), ((V)("tbTrophy")), ((V)("holo*0.45")))), Arr(((V)("s:wall")), ((V)("s:floor")), ((V)("s:ceil")), ((V)("s:win")), ((V)("hearth")), ((V)("s:light")), ((V)("lamp")), Arr(((V)("sofa")), ((V)("sofa")), ((V)("lsofa")), ((V)("pit")), ((V)("sofa"))), Arr(((V)("chair")), ((V)("armchair")), ((V)("armchair")), ((V)("armchair")), ((V)("armchair"))), Arr(((V)("cardbox*0.7")), ((V)("pouf")), ((V)("pouf")), ((V)("pouf")), ((V)("pouf"))), Arr(((V)("#spoolTable")), ((V)("coffee")), ((V)("coffee")), ((V)("coffee")), ((V)("coffee"))), Arr(((V)("crate")), ((V)("bistro")), ((V)("nightstand")), ((V)("bistro")), ((V)("bistro"))), ((V)("console")), Arr(((V)("shelf")), ((V)("bookcase")), ((V)("bookcase")), ((V)("bookcase")), ((V)("bookcase"))), Arr(((V)("miniTV")), ((V)("wallTV")), ((V)("#radio")), ((V)("tvstand")), ((V)("holo"))), Arr(((V)("petbed")), ((V)("petbed")), ((V)("cattree")), ((V)("petbed")), ((V)("petbed"))), Arr(((V)("mat")), ((V)("rug2.hex")), ((V)("rug2")), ((V)("rug2.zig")), ((V)("rug2.spiral"))), Arr(((V)("plant")), ((V)("plant")), ((V)("monstera")), ((V)("bonsai")), ((V)("bonsai"))), Arr(((V)("poster")), ((V)("mirror")), ((V)("gallery")), ((V)("mirror")), ((V)("poster.sunset"))), Arr(((V)("tbBooks")), ((V)("tbCandles")), ((V)("tbBooks")), ((V)("tbVase")), ((V)("tbGlobe")))), Arr(((V)("s:wall")), ((V)("s:floor")), ((V)("s:ceil")), ((V)("divider")), Arr(((V)("tub")), ((V)("tub")), ((V)("tub")), ((V)("onsen")), ((V)("onsen"))), ((V)("shower")), ((V)("toilet")), ((V)("bsink")), ((V)("mirror")), Arr(((V)("sconce")), ((V)("sconce")), ((V)("lantern*0.7")), ((V)("sconce")), ((V)("sconce"))), Arr(((V)("stool")), ((V)("stool")), ((V)("stool")), ((V)("bench")), ((V)("chaise"))), Arr(((V)("tbSoap")), ((V)("tray")), ((V)("bistro")), ((V)("cart")), ((V)("tray"))), Arr(((V)("rack")), ((V)("rack")), ((V)("rack")), ((V)("washer")), ((V)("wardrobe*0.8"))), ((V)("sauna")), Arr(((V)("tub*0.5")), ((V)("tub*0.5")), ((V)("onsen*0.45")), ((V)("sauna*0.55")), ((V)("onsen*0.5"))), Arr(((V)("mat")), ((V)("rug2.oval")), ((V)("mat")), ((V)("rug2.runner")), ((V)("rug2.shag"))), Arr(((V)("plant*0.7")), ((V)("plant")), ((V)("plant")), ((V)("greenwall")), ((V)("bonsai"))), Arr(((V)("basket")), ((V)("basket")), ((V)("dresser*0.7")), ((V)("washer")), ((V)("wardrobe"))), Arr(((V)("poster")), ((V)("gallery")), ((V)("poster")), ((V)("poster")), ((V)("poster.sunset"))), Arr(((V)("tbSoap")), ((V)("tbCup")), ((V)("tbCandles")), ((V)("tbPerfume")), ((V)("tbPerfume")))), Arr(((V)("s:wall")), ((V)("s:floor")), ((V)("s:ceil")), ((V)("s:win")), Arr(((V)("minifridge")), ((V)("fridge")), ((V)("fridge")), ((V)("fridge")), ((V)("fridge"))), Arr(((V)("hotplate")), ((V)("stove")), ((V)("stove")), ((V)("stove")), ((V)("stove"))), ((V)("counter+sink")), ((V)("dishwasher")), ((V)("counter")), Arr(((V)("table")), ((V)("cart")), ((V)("table")), ((V)("counter")), ((V)("counter"))), Arr(((V)("stool")), ((V)("chair")), ((V)("chair")), ((V)("chair")), ((V)("chair"))), ((V)("stool")), ((V)("cart")), ((V)("coffeeMk")), Arr(((V)("tbToaster")), ((V)("tbMixer")), ((V)("tbToaster")), ((V)("tbMixer")), ((V)("holo*0.45"))), Arr(((V)("wallShelf")), ((V)("wallShelf")), ((V)("hutch")), ((V)("hutch")), ((V)("hutch"))), ((V)("s:light")), ((V)("bowl")), Arr(((V)("poster")), ((V)("poster.fruit")), ((V)("wallShelf")), ((V)("gallery")), ((V)("poster.stars"))), Arr(((V)("tbJar")), ((V)("tbFruit")), ((V)("tbTeapot")), ((V)("tbJar")), ((V)("tbGlobe")))), Arr(((V)("s:fence")), ((V)("s:ground")), ((V)("pergola")), Arr(((V)("house")), ((V)("house")), ((V)("house")), ((V)("house")), ((V)("pergola@royal"))), Arr(((V)("pool")), ((V)("pool")), ((V)("fountain")), ((V)("pool")), ((V)("pool"))), ((V)("firepit")), Arr(((V)("bbq")), ((V)("#kettleGrill")), ((V)("bbq")), ((V)("bbq")), ((V)("bbq"))), Arr(((V)("chair")), ((V)("chair")), ((V)("lsofa")), ((V)("chaise")), ((V)("chaise"))), Arr(((V)("hammock")), ((V)("hammock")), ((V)("swing")), ((V)("swing")), ((V)("hammock"))), ((V)("bench")), Arr(((V)("table")), ((V)("table")), ((V)("bistro")), ((V)("table")), ((V)("table"))), Arr(((V)("bucket")), ((V)("stump")), ((V)("bucket")), ((V)("bistro")), ((V)("bistro"))), Arr(((V)("lantern")), ((V)("solar")), ((V)("s:ylight")), ((V)("solar")), ((V)("lantern"))), Arr(((V)("tirebed")), ((V)("flowerBed")), ((V)("flowerPot")), ((V)("flowerBed")), ((V)("bonsai"))), ((V)("tree")), Arr(((V)("cardbox*0.7")), ((V)("house*0.5")), ((V)("seesaw*0.6")), ((V)("house*0.6")), ((V)("dome*0.6"))), Arr(((V)("ringToss")), ((V)("toss")), ((V)("pong")), ((V)("golf")), ((V)("holo"))), Arr(((V)("mat")), ((V)("rug2.stripe")), ((V)("rug2.zig")), ((V)("rug2")), ((V)("rug2.rainbow"))), Arr(((V)("gnome")), ((V)("spinner")), ((V)("birdbath")), ((V)("urn")), ((V)("spinner"))), Arr(((V)("bucket*0.6")), ((V)("bucket*0.6")), ((V)("tiki*0.6")), ((V)("tbTeapot")), ((V)("tbGlobe")))), Arr(((V)("s:wall")), ((V)("s:floor")), ((V)("s:ceil")), ((V)("s:win")), ((V)("bed")), ((V)("linens")), Arr(((V)("cardbox*0.7")), ((V)("nightstand")), ((V)("nightstand")), ((V)("nightstand")), ((V)("nightstand"))), Arr(((V)("tableLamp")), ((V)("tableLamp")), ((V)("sconce")), ((V)("tableLamp")), ((V)("tableLamp"))), ((V)("s:light")), Arr(((V)("garmrack")), ((V)("wardrobe")), ((V)("wardrobe")), ((V)("wardrobe")), ((V)("wardrobe"))), Arr(((V)("dresser*0.8")), ((V)("dresser")), ((V)("dresser")), ((V)("dresser")), ((V)("dresser"))), Arr(((V)("tray")), ((V)("desk")), ((V)("desk")), ((V)("desk")), ((V)("desk"))), Arr(((V)("stool")), ((V)("pouf")), ((V)("armchair")), ((V)("armchair")), ((V)("armchair"))), Arr(((V)("chest")), ((V)("bench")), ((V)("bench")), ((V)("bench")), ((V)("bench"))), Arr(((V)("mirror")), ((V)("cheval")), ((V)("cheval")), ((V)("cheval")), ((V)("cheval"))), ((V)("petbed")), Arr(((V)("mat")), ((V)("rug2.shag")), ((V)("rug2.runner")), ((V)("rug2")), ((V)("rug2.oval"))), Arr(((V)("tbClock")), ((V)("tbRadio")), ((V)("tbClock")), ((V)("projDev")), ((V)("holo*0.45"))), Arr(((V)("poster.stars")), ((V)("gallery")), ((V)("gallery")), ((V)("poster")), ((V)("poster.sunset"))), Arr(((V)("tbCup")), ((V)("tbPerfume")), ((V)("tbBooks")), ((V)("tbCandles")), ((V)("tbSnow")))), Arr(((V)("s:wall")), ((V)("s:floor")), ((V)("s:ceil")), ((V)("s:door")), ((V)("dj")), Arr(((V)("speaker@junk")), ((V)("decks")), ((V)("decks")), ((V)("decks")), ((V)("holo"))), Arr(((V)("speaker")), ((V)("speaker")), ((V)("spkWall")), ((V)("spkTower")), ((V)("sub"))), Arr(((V)("s:light")), ((V)("s:light")), ((V)("spot")), ((V)("laser")), ((V)("crystal"))), Arr(((V)("fan")), ((V)("smokeSpk")), ((V)("smokeSpk")), ((V)("smokeSpk")), ((V)("smokeSpk"))), Arr(((V)("icechest")), ((V)("bar")), ((V)("bar")), ((V)("bar")), ((V)("bar"))), Arr(((V)("sofa@retro")), ((V)("lsofa")), ((V)("usofa")), ((V)("usofa")), ((V)("pit"))), Arr(((V)("crate")), ((V)("stool@retro")), ((V)("gcube")), ((V)("stool")), ((V)("gcube"))), Arr(((V)("#spoolTable")), ((V)("bistro+tall")), ((V)("coffee")), ((V)("coffee")), ((V)("coffee"))), Arr(((V)("stool")), ((V)("bistro")), ((V)("bistro+tall")), ((V)("bistro")), ((V)("bistro"))), Arr(((V)("dart")), ((V)("pinball")), ((V)("arcade")), ((V)("pong")), ((V)("holo"))), Arr(((V)("cardbox*0.6")), ((V)("stage*0.45")), ((V)("decks*0.5")), ((V)("pouf")), ((V)("stage*0.45"))), Arr(((V)("mat")), ((V)("rug2.runner")), ((V)("rug2")), ((V)("rug2.runner")), ((V)("rug2.rainbow"))), Arr(((V)("beanpile")), ((V)("lamp@retro")), ((V)("gcube")), ((V)("chaise")), ((V)("chaise"))), Arr(((V)("poster.stars")), ((V)("neonSign")), ((V)("gallery")), ((V)("ledWall")), ((V)("infinity"))), Arr(((V)("cups")), ((V)("tbJar")), ((V)("tbCandles")), ((V)("tbTrophy")), ((V)("tbGlobe")))));
RETRO_48 = NewRegExp(RX155, "\\bretro\\b|diner|70s|jukebox|vintage red|cola|neon pinball|'now showing'", "i");
FLOAT_49 = NewRegExp(RX156, "levitat|floating|hover|zero-g|anti-grav|suspended magnetic|magnetic cloud", "i");
HOLO_50 = NewRegExp(RX157, "holo|hologra|bioluminescent|plasma|quantum|aurora|nebula", "i");
specFor_52 = Fn((V _arrowThis2718, int _argc2711, V r_2717, V _a2714, V _a2715, V _a2716, V[] _rest2712) => {
IC[] _ic2720 = _ic;
V e_2719 = default;
e_2719 = (GetK(M_47, GetC(r_2717, "room", ref _ic2720[392])) is var _t2721 && !Truthy(_t2721) ? _t2721 : GetIdx(GetK(M_47, GetC(r_2717, "room", ref _ic2720[393])), (ToNum(GetC(r_2717, "slot", ref _ic2720[394])) - 1D)));
if (!(Truthy(e_2719))) {
return Call(parseSpec_51, V.Undef, ((V)("box")));
}
return Call(parseSpec_51, V.Undef, (e_2719.IsArr ? GetIdx(e_2719, (ToNum(GetC(r_2717, "tier", ref _ic2720[395])) - 1D)) : e_2719));
return default;
}, 1, "", true);
pd_53 = Fn((V _arrowThis2733, int _argc2722, V d_2728, V f_2729, V s_2730, V w_2731, V[] _rest2723) => {
V o_2732 = default;
o_2732 = (_argc2722 > 4 ? _rest2723[0] : V.Undef);
return Lit(ref _sh[448], _ln[448], d_2728, f_2729, (s_2730 is var _t2734 && Truthy(_t2734) ? _t2734 : ((V)("none"))), (w_2731 is var _t2735 && Truthy(_t2735) ? _t2735 : ((V)(0D))), (o_2732.IsNullish ? ((V)(1D)) : o_2732));
}, 5, "", true);
rr_54 = Fn((V _arrowThis2747, int _argc2736, V x_2742, V y_2743, V w_2744, V h_2745, V[] _rest2737) => {
V r_2746 = default;
r_2746 = (_argc2736 > 4 ? _rest2737[0] : V.Undef);
r_2746 = ((V)(Min(ToNum(r_2746), (ToNum(w_2744) / 2D), (ToNum(h_2745) / 2D))));
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_25, V.Undef, Add(x_2742, r_2746))).S(" ").V(Call(f1_25, V.Undef, y_2743)).S("H").V(Call(f1_25, V.Undef, ((V)((ToNum(Add(x_2742, w_2744)) - ToNum(r_2746)))))).S("A").V(r_2746).S(" ").V(r_2746).S(" 0 0 1 ").V(Call(f1_25, V.Undef, Add(x_2742, w_2744))).S(" ").V(Call(f1_25, V.Undef, Add(y_2743, r_2746))).S("V").V(Call(f1_25, V.Undef, ((V)((ToNum(Add(y_2743, h_2745)) - ToNum(r_2746)))))).S("A").V(r_2746).S(" ").V(r_2746).S(" 0 0 1 ").V(Call(f1_25, V.Undef, ((V)((ToNum(Add(x_2742, w_2744)) - ToNum(r_2746)))))).S(" ").V(Call(f1_25, V.Undef, Add(y_2743, h_2745))).S("H").V(Call(f1_25, V.Undef, Add(x_2742, r_2746))).S("A").V(r_2746).S(" ").V(r_2746).S(" 0 0 1 ").V(Call(f1_25, V.Undef, x_2742)).S(" ").V(Call(f1_25, V.Undef, ((V)((ToNum(Add(y_2743, h_2745)) - ToNum(r_2746)))))).S("V").V(Call(f1_25, V.Undef, Add(y_2743, r_2746))).S("A").V(r_2746).S(" ").V(r_2746).S(" 0 0 1 ").V(Call(f1_25, V.Undef, Add(x_2742, r_2746))).S(" ").V(Call(f1_25, V.Undef, y_2743)).S("Z").End()));
return default;
}, 5, "", true);
circ_55 = GetC(K_9, "circ", ref _ic1199[396]);
ell_56 = GetC(K_9, "ell", ref _ic1199[397]);
has_57 = Fn((V _arrowThis2756, int _argc2748, V n_2754, V re_2755, V _a2752, V _a2753, V[] _rest2749) => {
MC[] _mc2757 = _mc;
return InvokeC(re_2755, "test", ref _mc2757[453], n_2754);
}, 2, "", true);
rnd_58 = Fn((V _arrowThis2765, int _argc2758, V s_2764, V _a2761, V _a2762, V _a2763, V[] _rest2759) => {
MC[] _mc2769 = _mc;
double h_2766 = 0;
h_2766 = 0D;
{
foreach (V _k2767 in new JsIter(s_2764)) {
V c_2768 = default;
c_2768 = _k2767;
h_2766 = ((double)(ToInt32(ToNum(Add(((V)((h_2766 * 31D))), InvokeC(c_2768, "charCodeAt", ref _mc2769[454], ((V)(0D)))))) | ToInt32(0D)));
}
}
return Fn((V _arrowThis2776, int _argc2770, V _a2772, V _a2773, V _a2774, V _a2775, V[] _rest2771) => {
h_2766 = ((double)(ToInt32(((h_2766 * 1103515245D) + 12345D)) | ToInt32(0D)));
return ((V)((((double)(ToInt32(((double)(ToUint32(h_2766) >> (int)(ToUint32(8D) & 31)))) & ToInt32(65535D))) / 65536D)));
return default;
}, 0, "", true);
return default;
}, 1, "", true);
swPolys_64 = Fn((V _arrowThis2786, int _argc2777, V id_2783, V spec_2784, V arch_2785, V _a2782, V[] _rest2778) => {
MC[] _mc2788 = _mc;
IC[] _ic2787 = _ic;
SetK(GetC(X_8, "SURF", ref _ic2787[398]), id_2783, Lit(ref _sh[449], _ln[449], arch_2785));
SetK(GetC(X_8, "SPEC", ref _ic2787[399]), id_2783, spec_2784);
return InvokeC(X_8, "swatch", ref _mc2788[455], id_2783);
return default;
}, 3, "", true);
SD_66 = ((V)("<radialGradient id=\"hiW\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff\" stop-opacity=\"0.85\"/><stop offset=\"1\" stop-color=\"#fff\" stop-opacity=\"0\"/></radialGradient><radialGradient id=\"gWarm\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff2b0\" stop-opacity=\"0.6\"/><stop offset=\"1\" stop-color=\"#fff2b0\" stop-opacity=\"0\"/></radialGradient><radialGradient id=\"gNeon\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#ffe9a0\" stop-opacity=\"0.75\"/><stop offset=\"1\" stop-color=\"#ffe9a0\" stop-opacity=\"0\"/></radialGradient><linearGradient id=\"hsSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9fd2f2\"/><stop offset=\"1\" stop-color=\"#e6f4fb\"/></linearGradient><linearGradient id=\"hsWood\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#e2ad74\"/><stop offset=\"1\" stop-color=\"#b97a42\"/></linearGradient><radialGradient id=\"bMirror\" cx=\"35%\" cy=\"30%\" r=\"80%\"><stop offset=\"0\" stop-color=\"#f4fbfd\"/><stop offset=\"1\" stop-color=\"#a9d3e3\"/></radialGradient><radialGradient id=\"dBall\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#fff\"/><stop offset=\"0.5\" stop-color=\"#c9cde8\"/><stop offset=\"1\" stop-color=\"#6c72a8\"/></radialGradient><radialGradient id=\"hsGold\" cx=\"35%\" cy=\"30%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#fff6c8\"/><stop offset=\"0.5\" stop-color=\"#ffd66b\"/><stop offset=\"1\" stop-color=\"#d99a20\"/></radialGradient><radialGradient id=\"hsClock\" cx=\"38%\" cy=\"32%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#fffdf7\"/><stop offset=\"1\" stop-color=\"#efe2cc\"/></radialGradient>"));
esc_67 = Fn((V _arrowThis2796, int _argc2789, V s_2795, V _a2792, V _a2793, V _a2794, V[] _rest2790) => {
MC[] _mc2797 = _mc;
return InvokeC(InvokeC(((V)(ToStrS(s_2795))), "replace", ref _mc2797[456], NewRegExp(RX159, "&", "g"), ((V)("&amp;"))), "replace", ref _mc2797[457], NewRegExp(RX158, "\"", "g"), ((V)("&quot;")));
}, 1, "", true);
svgOf_68 = Fn((V _arrowThis2807, int _argc2798, V vb_2804, V polys_2805, V gids_2806, V _a2803, V[] _rest2799) => {
MC[] _mc2811 = _mc;
IC[] _ic2812 = _ic;
V G_2808 = default;
V d_2809 = default;
G_2808 = InvokeC(X_8, "grads", ref _mc2811[458], (gids_2806 is var _t2810 && Truthy(_t2810) ? _t2810 : Arr()));
d_2809 = Add(SD_66, (GetC(X_8, "MDEFS", ref _ic2812[400]) is var _t2813 && Truthy(_t2813) ? _t2813 : ((V)(""))));
InvokeC(GetC(G_2808, "lin", ref _ic2812[406]), "forEach", ref _mc2811[459], Fn((V _arrowThis2821, int _argc2814, V g_2820, V _a2817, V _a2818, V _a2819, V[] _rest2815) => {
IC[] _ic2822 = _ic;
return (d_2809 = ((V)(JsStrBuf.Begin().V(d_2809).S("<linearGradient id=\"").V(GetC(g_2820, "id", ref _ic2822[401])).S("\" x1=\"0\" y1=\"0\" x2=\"").V(GetC(g_2820, "x2", ref _ic2822[402])).S("\" y2=\"").V(GetC(g_2820, "y2", ref _ic2822[403])).S("\"><stop offset=\"0\" stop-color=\"").V(GetC(g_2820, "c0", ref _ic2822[404])).S("\"/><stop offset=\"1\" stop-color=\"").V(GetC(g_2820, "c1", ref _ic2822[405])).S("\"/></linearGradient>").End())));
}, 1, "", true));
InvokeC(GetC(G_2808, "rad", ref _ic2812[410]), "forEach", ref _mc2811[460], Fn((V _arrowThis2830, int _argc2823, V g_2829, V _a2826, V _a2827, V _a2828, V[] _rest2824) => {
IC[] _ic2831 = _ic;
return (d_2809 = ((V)(JsStrBuf.Begin().V(d_2809).S("<radialGradient id=\"").V(GetC(g_2829, "id", ref _ic2831[407])).S("\" cx=\"36%\" cy=\"30%\" r=\"78%\"><stop offset=\"0\" stop-color=\"").V(GetC(g_2829, "c0", ref _ic2831[408])).S("\"/><stop offset=\"1\" stop-color=\"").V(GetC(g_2829, "c1", ref _ic2831[409])).S("\"/></radialGradient>").End())));
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic2812[411]), V.Undef, ((V)(JsStrBuf.Begin().S("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"").V(vb_2804).S("\"><defs>").V(d_2809).S("</defs>").V(Call(pstr_69, V.Undef, polys_2805)).S("</svg>").End())))).End()));
return default;
}, 3, "", true);
pstr_69 = Fn((V _arrowThis2839, int _argc2832, V polys_2838, V _a2835, V _a2836, V _a2837, V[] _rest2833) => {
MC[] _mc2850 = _mc;
JsStrBuf b_2840 = null;
b_2840 = new JsStrBuf("");
InvokeC(polys_2838, "forEach", ref _mc2850[461], Fn((V _arrowThis2848, int _argc2841, V p_2847, V _a2844, V _a2845, V _a2846, V[] _rest2842) => {
IC[] _ic2849 = _ic;
return ((V)(b_2840.V((!GetC(p_2847, "raw", ref _ic2849[418]).IsNullish ? GetC(p_2847, "raw", ref _ic2849[412]) : ((V)(JsStrBuf.Begin().S("<path d=\"").V(GetC(p_2847, "d", ref _ic2849[413])).S("\" fill=\"").V(Call(esc_67, V.Undef, GetC(p_2847, "f", ref _ic2849[414]))).S("\" stroke=\"").V(Call(esc_67, V.Undef, GetC(p_2847, "s", ref _ic2849[415]))).S("\" stroke-width=\"").V(GetC(p_2847, "w", ref _ic2849[416])).S("\" opacity=\"").V(GetC(p_2847, "o", ref _ic2849[417])).S("\" stroke-linejoin=\"round\" stroke-linecap=\"round\"/>").End())))).Str));
}, 1, "", true));
return ((V)(b_2840.Str));
return default;
}, 1, "", true);
svgDoc_70 = Fn((V _arrowThis2860, int _argc2851, V vb_2857, V gids_2858, V body_2859, V _a2856, V[] _rest2852) => {
MC[] _mc2864 = _mc;
IC[] _ic2865 = _ic;
V G_2861 = default;
V d_2862 = default;
G_2861 = InvokeC(X_8, "grads", ref _mc2864[462], (gids_2858 is var _t2863 && Truthy(_t2863) ? _t2863 : Arr()));
d_2862 = Add(SD_66, (GetC(X_8, "MDEFS", ref _ic2865[419]) is var _t2866 && Truthy(_t2866) ? _t2866 : ((V)(""))));
InvokeC(GetC(G_2861, "lin", ref _ic2865[425]), "forEach", ref _mc2864[463], Fn((V _arrowThis2874, int _argc2867, V g_2873, V _a2870, V _a2871, V _a2872, V[] _rest2868) => {
IC[] _ic2875 = _ic;
return (d_2862 = ((V)(JsStrBuf.Begin().V(d_2862).S("<linearGradient id=\"").V(GetC(g_2873, "id", ref _ic2875[420])).S("\" x1=\"0\" y1=\"0\" x2=\"").V(GetC(g_2873, "x2", ref _ic2875[421])).S("\" y2=\"").V(GetC(g_2873, "y2", ref _ic2875[422])).S("\"><stop offset=\"0\" stop-color=\"").V(GetC(g_2873, "c0", ref _ic2875[423])).S("\"/><stop offset=\"1\" stop-color=\"").V(GetC(g_2873, "c1", ref _ic2875[424])).S("\"/></linearGradient>").End())));
}, 1, "", true));
InvokeC(GetC(G_2861, "rad", ref _ic2865[429]), "forEach", ref _mc2864[464], Fn((V _arrowThis2883, int _argc2876, V g_2882, V _a2879, V _a2880, V _a2881, V[] _rest2877) => {
IC[] _ic2884 = _ic;
return (d_2862 = ((V)(JsStrBuf.Begin().V(d_2862).S("<radialGradient id=\"").V(GetC(g_2882, "id", ref _ic2884[426])).S("\" cx=\"36%\" cy=\"30%\" r=\"78%\"><stop offset=\"0\" stop-color=\"").V(GetC(g_2882, "c0", ref _ic2884[427])).S("\"/><stop offset=\"1\" stop-color=\"").V(GetC(g_2882, "c1", ref _ic2884[428])).S("\"/></radialGradient>").End())));
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"").V(vb_2857).S("\"><defs>").V(d_2862).S("</defs>").V(body_2859).S("</svg>").End()));
return default;
}, 3, "", true);
projOf_71 = Fn((V _arrowThis2893, int _argc2885, V Z_2891, V ra_2892, V _a2889, V _a2890, V[] _rest2886) => {
IC[] _ic2898 = _ic;
double t_2894 = 0;
double c_2895 = 0;
double s_2896 = 0;
double k_2897 = 0;
t_2894 = ((ToNum((ra_2892.IsNullish ? ((V)((-30D))) : ra_2892)) * PI_33) / 180D);
c_2895 = FdLibm.Cos(t_2894);
s_2896 = FdLibm.Sin(t_2894);
k_2897 = (ToNum(GetC(X_8, "FS", ref _ic2898[430])) * ToNum(Z_2891));
return FnTup((V _arrowThis2908, int _argc2899, V x_2905, V y_2906, V z_2907, V _a2904, V[] _rest2900) => {
IC[] _ic2909 = _ic;
return new Tup(((V)((((ToNum(x_2905) * c_2895) + (ToNum(z_2907) * s_2896)) * k_2897))), ((V)(((((((-ToNum(x_2905)) * s_2896) + (ToNum(z_2907) * c_2895)) * k_2897) * ToNum(GetC(X_8, "SA", ref _ic2909[431]))) - ((ToNum(y_2906) * k_2897) * ToNum(GetC(X_8, "CA", ref _ic2909[432])))))));
}, 3, "", true);
return default;
}, 2, "", true);
HOSTB_72 = NewRegExp(RX160, "^(table|coffee|bistro|counter|diningTable|luxCounter|nightstand|#spoolTable|cart|bar|desk|dresser)$", "");
MEMO_73 = New(GV("Map", ref _ic1199[433]));
SetC(GV("window", ref _ic1199[434]), "RenoDraw", Lit(ref _sh[450], _ln[450], draw_74, parseCSV_75, M_47, N_44, H_46, projOf_71, svgDoc_70, pstr_69, colorsOf_40, MEMO_73, rr_54), ref _ic1199[435]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
